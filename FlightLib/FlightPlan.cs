using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class FlightPlan
    {
        public double separacion = 1000;

        // ATRIBUTOS
        Position initialPosition;
        Position currentPosition;
        Position finalPosition;
        double velocidad;
        double initialvelocidad;
        string company;
        string id;
        private bool tieneWaypoint = false;
        private Position destinoFinalOriginal = null;
        private List<Position> rutaRecorrida = new List<Position>();
        private double GRADIENTE_ASCENSO = 300.0;    // ≈ 2,8º
        private double GRADIENTE_DESCENSO = 320.0;   // ≈ 3º
        private double flObjetivo;
        private double velocidadReal;                  
        private double ACELERACION = 30.0;    
        private double DECELERACION = 45.0;

        // CONSTRUCTOR
        public FlightPlan(string id, double cpx, double cpy, double fpx, double fpy, double velocidad, string company)
            : this(id, cpx, cpy, fpx, fpy, 200.0, velocidad, company)
        {
        }

        public FlightPlan(string id, double cpx, double cpy, double fpx, double fpy, double flightLevel, double velocidad, string company)
        {
            this.id = id;
            double z = flightLevel * 100.0;
            this.initialPosition = new Position(cpx, cpy, z);
            this.currentPosition = new Position(cpx, cpy, z);
            this.finalPosition = new Position(fpx, fpy, z);
            this.velocidad = velocidad;
            this.velocidadReal = velocidad;
            this.initialvelocidad = velocidad;
            this.company = company;
            this.flObjetivo = flightLevel;
        }

        // MÉTODOS
        // Getters y Setters
        public void SetId(string id)
        {
            this.id = id;
        }

        public string GetId()
        {
            return this.id;
        }

        public void SetInitialPosition(Position initialPosition)
        {
            this.initialPosition = initialPosition;
        }

        public Position GetInitialPosition()
        {
            return this.initialPosition;
        }

        public void SetCurrentPosition(Position currentPosition)
        {
            this.currentPosition = currentPosition;
        }

        public Position GetCurrentPosition()
        {
            return this.currentPosition;
        }

        public void SetFinalPosition(Position finalPosition)
        {
            this.finalPosition = finalPosition;
        }

        public Position GetFinalPosition()
        {
            return this.finalPosition;
        }

        public void SetVelocidad(double velocidad)
        {
            this.velocidad = velocidad;
        }

        public double GetVelocidad()
        {
            return this.velocidad;
        }
        // Cambio de nivel pedido desde fuera (ventana de información del vuelo, radio ATC): ahora es gradual

        public double GetFlightLevel()
        {
            return this.currentPosition.GetFlightLevel();
        }
        public void SetFL(double nuevoFL)
        {
            this.flObjetivo = nuevoFL;
        }

        public double GetZ()
        {
            return this.currentPosition.GetZ();
        }
        public double GetVelocidadReal()
        {
            return this.velocidadReal;
        }

        public bool CambiandoVelocidad()
        {
            return Math.Abs(this.velocidad - this.velocidadReal) > 0.01;
        }

        // Acerca la velocidad real a la pedida según el tiempo transcurrido.
        // Devuelve la velocidad media durante ese intervalo (para calcular la distancia recorrida).
        private double ActualizarVelocidad(double tiempo)
        {
            double inicial = this.velocidadReal;
            double diferencia = this.velocidad - inicial;

            if (Math.Abs(diferencia) < 0.0001)
            {
                this.velocidadReal = this.velocidad;
                return this.velocidadReal;
            }

            double ritmo = diferencia > 0 ? ACELERACION : DECELERACION;   // kt/min
            double cambioMaximo = ritmo * tiempo;

            if (cambioMaximo >= Math.Abs(diferencia))
            {
                this.velocidadReal = this.velocidad;
            }
            else if (diferencia > 0)
            {
                this.velocidadReal = inicial + cambioMaximo;
            }
            else
            {
                this.velocidadReal = inicial - cambioMaximo;
            }

            return (inicial + this.velocidadReal) / 2.0;
        }
        public void SetCompany(string company)
        {
            this.company = company;
        }
        public string GetCompany()
        {
            return this.company;
        }
        // Fija el nivel de golpe, solo para preparar un vuelo antes de simular
        public void FijarNivelInstantaneo(double nuevoFL)
        {
            this.currentPosition.SetFL(nuevoFL);
            this.flObjetivo = nuevoFL;
        }

        public double GetFlightLevelObjetivo()
        {
            return this.flObjetivo;
        }

        public bool CambiandoNivel()
        {
            return Math.Abs(this.flObjetivo - this.GetFlightLevel()) > 0.001;
        }

        // Rango de niveles que recorrerá el vuelo (para decidir si le afecta una zona)
        public double GetFlightLevelMinimoPrevisto()
        {
            return Math.Min(this.GetFlightLevel(), this.flObjetivo);
        }

        public double GetFlightLevelMaximoPrevisto()
        {
            return Math.Max(this.GetFlightLevel(), this.flObjetivo);
        }

        // Sube o baja el vuelo según la distancia horizontal recorrida en este movimiento
        private void ActualizarNivel(double recorrido)
        {
            double flActual = this.currentPosition.GetFlightLevel();
            double diferencia = this.flObjetivo - flActual;

            if (Math.Abs(diferencia) < 0.0001)
            {
                return;
            }

            double gradiente = diferencia > 0 ? GRADIENTE_ASCENSO : GRADIENTE_DESCENSO;   // ft/NM
            double cambioFL = gradiente * recorrido / 100.0;                               // FL = pies / 100

            if (cambioFL >= Math.Abs(diferencia))
            {
                this.currentPosition.SetFL(this.flObjetivo);
            }
            else if (diferencia > 0)
            {
                this.currentPosition.SetFL(flActual + cambioFL);
            }
            else
            {
                this.currentPosition.SetFL(flActual - cambioFL);
            }
        }
        public bool TieneWaypoint()
        {
            return tieneWaypoint;
        }
        public Position GetDestinoFinalOriginal()
        {
            if (destinoFinalOriginal != null)
            {
                return destinoFinalOriginal;
            }
            return GetFinalPosition();
        }

        // Mueve el vuelo durante el tiempo indicado en minutos simulados.
        // Las posiciones están en millas náuticas (NM) y la velocidad en nudos (kt = NM/h).
        public void Move(double tiempo)
        {
            if (this.HasArrived())
            {
                return;
            }

            double dx = finalPosition.GetX() - currentPosition.GetX();
            double dy = finalPosition.GetY() - currentPosition.GetY();
            double hipotenusa = Math.Sqrt(dx * dx + dy * dy);

            if (hipotenusa < 0.0001)
            {
                currentPosition = new Position(finalPosition.GetX(), finalPosition.GetY(), currentPosition.GetZ());
                return;
            }

            // La velocidad real se va acercando a la pedida; usamos la media del intervalo
            double velocidadMedia = ActualizarVelocidad(tiempo);

            double distancia = tiempo * velocidadMedia / 60.0; // NM = min * kt / 60
            double coseno = dx / hipotenusa;
            double seno = dy / hipotenusa;

            double x = currentPosition.GetX() + distancia * coseno;
            double y = currentPosition.GetY() + distancia * seno;

            Position nextPosition = new Position(x, y, currentPosition.GetZ());
            double recorrido;

            if (currentPosition.Distancia(nextPosition) < hipotenusa)
            {
                currentPosition = nextPosition;
                recorrido = distancia;
            }
            else
            {
                currentPosition = new Position(finalPosition.GetX(), finalPosition.GetY(), currentPosition.GetZ());
                recorrido = hipotenusa;
            }

            ActualizarNivel(recorrido);
        }
        // Si ha llegado al destino devuelve true, si no, devuelve false
        public bool HasArrived()
        {
            return this.currentPosition.Distancia(this.finalPosition) < 0.0001;
        }
        // Reinicia el vuelo a su posición inicial y velocidad inicial
        public void Restart()
        {
            this.currentPosition = new Position(this.initialPosition.GetX(), this.initialPosition.GetY(), this.initialPosition.GetZ());
            if (this.destinoFinalOriginal != null)
            {
                this.finalPosition = new Position(this.destinoFinalOriginal.GetX(), this.destinoFinalOriginal.GetY(), this.destinoFinalOriginal.GetZ());
            }
            this.velocidad = this.initialvelocidad;
            this.velocidadReal = this.initialvelocidad;
            this.tieneWaypoint = false;
            this.flObjetivo = this.initialPosition.GetFlightLevel();
        }
        // Distancia horizontal entre dos vuelos, expresada en millas náuticas (NM).
        public double Distance(FlightPlan plan)
        {
            double distance = this.currentPosition.Distancia(plan.GetCurrentPosition());
            return distance;
        }

        // Muestra por consola los datos del vuelo (debuggig en SimulatorConsole)
        public void EscribeConsola()
        {
            Console.WriteLine("Datos del vuelo: ");
            Console.WriteLine("Identificador: {0}", id);
            Console.WriteLine("Velocidad: {0:F2}", velocidad);
            Console.WriteLine("Posición actual: ({0:F2},{1:F2})", currentPosition.GetX(), currentPosition.GetY());
            if (this.HasArrived())
            {
                Console.WriteLine("Ha llegado al destino");
            }
        }
        // Devuelve una copia del vuelo (para poder modificarlo sin afectar al original)
        public FlightPlan Clone()
        {
            Position destinoParaCopia;

            if (this.tieneWaypoint && this.destinoFinalOriginal != null)
            {
                destinoParaCopia = new Position(
                    this.destinoFinalOriginal.GetX(),
                    this.destinoFinalOriginal.GetY(),
                    this.destinoFinalOriginal.GetZ());
            }
            else
            {
                destinoParaCopia = new Position(
                    this.finalPosition.GetX(),
                    this.finalPosition.GetY(),
                    this.finalPosition.GetZ());
            }

            FlightPlan copia = new FlightPlan(
                this.id,
                this.initialPosition.GetX(),
                this.initialPosition.GetY(),
                destinoParaCopia.GetX(),
                destinoParaCopia.GetY(),
                this.initialPosition.GetFlightLevel(),
                this.velocidad,
                this.company);

            copia.SetCurrentPosition(new Position(
                this.currentPosition.GetX(),
                this.currentPosition.GetY(),
                this.currentPosition.GetZ()));

            if (this.tieneWaypoint)
            {
                copia.AsignarVectoring(new Position(
                    this.finalPosition.GetX(),
                    this.finalPosition.GetY(),
                    this.finalPosition.GetZ()));
            }

            foreach (Position posicion in this.rutaRecorrida)
            {
                copia.rutaRecorrida.Add(new Position(posicion.GetX(), posicion.GetY(), posicion.GetZ()));
            }

            copia.flObjetivo = this.flObjetivo;
            copia.velocidadReal = this.velocidadReal;
            return copia;
        }

        // Conflictos y anticipación de conflictos
        // Devuelve true si la distancia entre dos vuelos es menor que la distancia de seguridad
        public bool Conflicto(FlightPlan b, double DistanciaSeguridad)
        {
            bool conflicto = false;
            if (this.currentPosition.DiferenciaVertical(b.currentPosition) < separacion &&
                this.currentPosition.Distancia(b.currentPosition) < DistanciaSeguridad)
            {
                conflicto = true;
            }
            return conflicto;
        }
        // Calcula el tiempo que queda para llegar en minutos.
        private double TiempoHastaDestino()
        {
            if (this.HasArrived() || this.velocidad <= 0)
            {
                return 0;
            }
            double distanciaRestante = this.currentPosition.Distancia(this.finalPosition);
            double velocidadPorUnidadTiempo = this.velocidad / 60;
            return distanciaRestante / velocidadPorUnidadTiempo;
        }
        // Velocidad en X en millas náuticas por minuto (NM/min).
        private double VelocidadX()
        {
            if (this.TiempoHastaDestino() == 0)
            {
                return 0;
            }

            double distanciasRestante = this.currentPosition.Distancia(this.finalPosition);
            double coseno = (this.finalPosition.GetX() - this.currentPosition.GetX()) / distanciasRestante;
            return (this.velocidad / 60) * coseno;
        }

        // Velocidad en Y en millas náuticas por minuto (NM/min).
        private double VelocidadY()
        {
            if (this.TiempoHastaDestino() == 0)
            {
                return 0;
            }

            double distanciasRestante = this.currentPosition.Distancia(this.finalPosition);
            double seno = (this.finalPosition.GetY() - this.currentPosition.GetY()) / distanciasRestante;
            return (this.velocidad / 60) * seno;
        }
        // Devuelve la menor distancia alcanzada durante la duración del vuelo
        private double DistanciaMinimaEnIntervalo(double d0x, double d0y, double wx, double wy, double duracion)
        {
            // (d0x, d0y) = posicion relativa al principio del intervalo (B-A)
            // (wx,wy) = velocidad relativa

            double w2 = wx * wx + wy * wy;
            double t = 0;

            if (w2 > 0) // Si la velocidad relativa es cero, la distancia no cambia
            {
                t = -(d0x * wx + d0y * wy) / w2; // Instante de mínima distancia (hecho con la derivada temporal)

                if (t < 0)
                {
                    t = 0;
                }
                if (t > duracion)
                {
                    t = duracion;
                }
            }

            double dx = d0x + wx * t;
            double dy = d0y + wy * t;
            return Math.Sqrt(dx * dx + dy * dy);
        }
        // Distancia mínima entre un vuelo y otro
        public double DistanciaMinima(FlightPlan b, double horizonte)
        {
            // Datos de cada avión
            double vax = this.VelocidadX();
            double vay = this.VelocidadY();
            double vbx = b.VelocidadX();
            double vby = b.VelocidadY();
            double tA = this.TiempoHastaDestino();
            double tB = b.TiempoHastaDestino();

            double T = Math.Min(tA, tB);
            if (T > horizonte)
            {
                T = horizonte;
            }

            double d0x = b.currentPosition.GetX() - this.currentPosition.GetX();
            double d0y = b.currentPosition.GetY() - this.currentPosition.GetY();

            double minimo = DistanciaMinimaEnIntervalo(d0x, d0y, vbx - vax, vby - vay, T);

            // El primero ya ha llegado y el otro sigue volando
            double duracion2 = Math.Max(tA, tB) - T;
            if (T + duracion2 > horizonte)
            {
                duracion2 = horizonte - T;
            }
            if (duracion2 > 0)
            {
                // Posiciones de los dos aviones en el instante T
                double ax = this.currentPosition.GetX() + vax * T;
                double ay = this.currentPosition.GetY() + vay * T;
                double bx = b.currentPosition.GetX() + vbx * T;
                double by = b.currentPosition.GetY() + vby * T;

                double wx, wy;
                if (tA > tB)
                {
                    wx = -vax; // Se mueve A, B esta quieto -> velocidad relativa = 0 - va
                    wy = -vay;
                }
                else
                {
                    wx = vbx; // Se mueve B, A esta quieto -> velocidad relativa = vb - 0
                    wy = vby;

                }

                double minimo2 = DistanciaMinimaEnIntervalo(bx - ax, by - ay, wx, wy, duracion2);
                if (minimo2 < minimo)
                {
                    minimo = minimo2;
                }
            }
            return minimo;
        }
        // Coprueba si dos vuelos entrarán en conflicto durante la simulación
        public bool AnticiparConflicto(FlightPlan b, double distanciaSeguridad, double tiempoCiclo)
        {
            double distanciaMinima = this.DistanciaMinima(b, double.PositiveInfinity);
            return distanciaMinima < distanciaSeguridad;
        }
        // Intenta evitar el conflicto reduciendo progresivamente la velocidad de un vuelo un 10% (máximo 20 iteraciones)
        public bool ResolverConflicto(FlightPlan b, double distanciaSeguridad, double tiempoCiclo)
        {
            double velocidadOriginal = this.velocidad;  // La guardamos por si no se puede resolver
            int intentos = 0;
            bool conflicto = this.AnticiparConflicto(b, distanciaSeguridad, tiempoCiclo);

            while (conflicto && intentos < 20)
            {
                this.velocidad = this.velocidad * 0.9;
                conflicto = this.AnticiparConflicto(b, distanciaSeguridad, tiempoCiclo);
                intentos++;
            }
            if (conflicto)
            {
                this.velocidad = velocidadOriginal; // No se ha podido: dejamos la velocidad original
                return false;
            }
            return true;
        }

        //Calcula la distancia mínima entre dos vuelos teniendo en cuenta un posible waypoint (punto intermedio) como destino temporal para desviar la aeronave alrededor de una zona restringida. Si no hay waypoint, se comporta como DistanciaMinima.
        public double DistanciaMinimaTotal(FlightPlan b)
        {
            if (!this.CambiandoNivel() && !b.CambiandoNivel() && this.currentPosition.DiferenciaVertical(b.currentPosition) >= separacion)
            {
                return double.PositiveInfinity;
            }

            // Cada vuelo se divide en sus tramos reales: posición actual -> waypoint -> destino.
            // Así se pueden comparar correctamente dos vuelos que tienen waypoint.
            Position[] inicioA = new Position[3];
            Position[] finA = new Position[3];
            double[] comienzoA = new double[3];
            double[] duracionA = new double[3];
            int tramosA = 1;

            inicioA[0] = this.currentPosition;
            finA[0] = this.finalPosition;
            if (this.tieneWaypoint && this.destinoFinalOriginal != null)
            {
                tramosA = 2;
                inicioA[1] = this.finalPosition;
                finA[1] = this.destinoFinalOriginal;
            }

            Position[] inicioB = new Position[3];
            Position[] finB = new Position[3];
            double[] comienzoB = new double[3];
            double[] duracionB = new double[3];
            int tramosB = 1;

            inicioB[0] = b.currentPosition;
            finB[0] = b.finalPosition;
            if (b.tieneWaypoint && b.destinoFinalOriginal != null)
            {
                tramosB = 2;
                inicioB[1] = b.finalPosition;
                finB[1] = b.destinoFinalOriginal;
            }

            double velocidadA = this.velocidad / 60.0;
            double velocidadB = b.velocidad / 60.0;
            double tiempoA = 0.0;
            double tiempoB = 0.0;

            int i = 0;
            while (i < tramosA)
            {
                comienzoA[i] = tiempoA;
                double distancia = inicioA[i].Distancia(finA[i]);
                duracionA[i] = velocidadA > 0.0001 ? distancia / velocidadA : 0.0;
                tiempoA = tiempoA + duracionA[i];
                i = i + 1;
            }

            i = 0;
            while (i < tramosB)
            {
                comienzoB[i] = tiempoB;
                double distancia = inicioB[i].Distancia(finB[i]);
                duracionB[i] = velocidadB > 0.0001 ? distancia / velocidadB : 0.0;
                tiempoB = tiempoB + duracionB[i];
                i = i + 1;
            }

            // Después de llegar, cada vuelo permanece fijo en su destino.
            // Esto también cubre el caso en que llega durante la trayectoria calculada.
            double tiempoFinal = Math.Max(tiempoA, tiempoB);

            inicioA[tramosA] = finA[tramosA - 1];
            finA[tramosA] = finA[tramosA - 1];
            comienzoA[tramosA] = tiempoA;
            duracionA[tramosA] = tiempoFinal - tiempoA;
            tramosA = tramosA + 1;

            inicioB[tramosB] = finB[tramosB - 1];
            finB[tramosB] = finB[tramosB - 1];
            comienzoB[tramosB] = tiempoB;
            duracionB[tramosB] = tiempoFinal - tiempoB;
            tramosB = tramosB + 1;

            double minimo = double.PositiveInfinity;
            i = 0;
            while (i < tramosA)
            {
                int j = 0;
                while (j < tramosB)
                {
                    double inicioIntervalo = Math.Max(comienzoA[i], comienzoB[j]);
                    double finIntervalo = Math.Min(comienzoA[i] + duracionA[i], comienzoB[j] + duracionB[j]);

                    if (finIntervalo >= inicioIntervalo)
                    {
                        double duracion = finIntervalo - inicioIntervalo;
                        double vax = 0.0;
                        double vay = 0.0;
                        double vbx = 0.0;
                        double vby = 0.0;

                        if (duracionA[i] > 0.0001)
                        {
                            vax = (finA[i].GetX() - inicioA[i].GetX()) / duracionA[i];
                            vay = (finA[i].GetY() - inicioA[i].GetY()) / duracionA[i];
                        }
                        if (duracionB[j] > 0.0001)
                        {
                            vbx = (finB[j].GetX() - inicioB[j].GetX()) / duracionB[j];
                            vby = (finB[j].GetY() - inicioB[j].GetY()) / duracionB[j];
                        }

                        double ax = inicioA[i].GetX() + vax * (inicioIntervalo - comienzoA[i]);
                        double ay = inicioA[i].GetY() + vay * (inicioIntervalo - comienzoA[i]);
                        double bx = inicioB[j].GetX() + vbx * (inicioIntervalo - comienzoB[j]);
                        double by = inicioB[j].GetY() + vby * (inicioIntervalo - comienzoB[j]);

                        double distancia = DistanciaMinimaConSeparacionVertical(b, tiempoA, tiempoB, inicioIntervalo, finIntervalo, ax, ay, bx, by, vax, vay, vbx, vby);
                        if (distancia < minimo)
                        {
                            minimo = distancia;
                        }
                    }
                    j = j + 1;
                }
                i = i + 1;
            }

            return minimo;
        }
        // Altitud (en pies) dentro de 't' minutos si mantiene velocidad y rumbo. Tras llegar ya no sube ni baja.
        private double AltitudEnTiempo(double t, double tiempoTotal)
        {
            double zActual = this.currentPosition.GetZ();
            double zObjetivo = this.flObjetivo * 100.0;
            double diferencia = zObjetivo - zActual;

            if (Math.Abs(diferencia) < 0.0001)
            {
                return zActual;
            }

            double tt = Math.Min(t, tiempoTotal);
            double gradiente = diferencia > 0 ? GRADIENTE_ASCENSO : GRADIENTE_DESCENSO;
            double cambio = gradiente * (this.velocidad / 60.0) * tt;

            if (cambio >= Math.Abs(diferencia))
            {
                return zObjetivo;
            }
            return diferencia > 0 ? zActual + cambio : zActual - cambio;
        }

        // Minutos que tardará en terminar el ascenso/descenso (-1 si no está cambiando de nivel)
        private double TiempoFinCambioNivel()
        {
            double diferencia = Math.Abs(this.flObjetivo * 100.0 - this.currentPosition.GetZ());
            if (diferencia < 0.0001 || this.velocidad <= 0.0001)
            {
                return -1.0;
            }
            double gradiente = (this.flObjetivo * 100.0 > this.currentPosition.GetZ()) ? GRADIENTE_ASCENSO : GRADIENTE_DESCENSO;
            return diferencia / (gradiente * (this.velocidad / 60.0));
        }

        // Menor distancia horizontal entre este vuelo y 'b' en el intervalo [t0, t1],
        // contando solo los instantes en que la separación vertical es menor que 'separacion'
        private double DistanciaMinimaConSeparacionVertical(FlightPlan b, double tiempoA, double tiempoB, double t0, double t1,
            double ax0, double ay0, double bx0, double by0, double vax, double vay, double vbx, double vby)
        {
            List<double> cortes = new List<double>();
            cortes.Add(t0);
            cortes.Add(t1);

            double[] candidatos = new double[] { this.TiempoFinCambioNivel(), b.TiempoFinCambioNivel(), tiempoA, tiempoB };
            for (int c = 0; c < candidatos.Length; c++)
            {
                if (candidatos[c] > t0 && candidatos[c] < t1)
                {
                    cortes.Add(candidatos[c]);
                }
            }
            cortes.Sort();

            double minimo = double.PositiveInfinity;

            for (int k = 0; k < cortes.Count - 1; k++)
            {
                double u = cortes[k];
                double w = cortes[k + 1];
                if (w - u < 0.000000001)
                {
                    continue;
                }

                // En cada tramo la diferencia de altitud varía linealmente
                double dU = this.AltitudEnTiempo(u, tiempoA) - b.AltitudEnTiempo(u, tiempoB);
                double dW = this.AltitudEnTiempo(w, tiempoA) - b.AltitudEnTiempo(w, tiempoB);

                double lo = 0.0;
                double hi = w - u;
                double pendiente = (dW - dU) / (w - u);

                if (Math.Abs(pendiente) < 0.000000000001)
                {
                    if (Math.Abs(dU) >= separacion)
                    {
                        continue;
                    }
                }
                else
                {
                    double corte1 = (-separacion - dU) / pendiente;
                    double corte2 = (separacion - dU) / pendiente;
                    lo = Math.Max(lo, Math.Min(corte1, corte2));
                    hi = Math.Min(hi, Math.Max(corte1, corte2));
                    if (hi <= lo)
                    {
                        continue;
                    }
                }

                double desplazamiento = (u + lo) - t0;
                double ax = ax0 + vax * desplazamiento;
                double ay = ay0 + vay * desplazamiento;
                double bx = bx0 + vbx * desplazamiento;
                double by = by0 + vby * desplazamiento;

                double d = DistanciaMinimaEnIntervalo(bx - ax, by - ay, vbx - vax, vby - vay, hi - lo);
                if (d < minimo)
                {
                    minimo = d;
                }
            }

            return minimo;
        }

        //Comprueba si habrá conflicto entre dos vuelos teniendo en cuenta un posible waypoint (punto intermedio) como destino temporal para desviar la aeronave alrededor de una zona restringida. Si no hay waypoint, se comporta como AnticiparConflicto.
        public bool AnticiparConflictoConWaypoint(FlightPlan b, double distanciaSeguridad)
        {
            double dMin1 = this.DistanciaMinimaTotal(b);
            double dMin2 = b.DistanciaMinimaTotal(this);

            double menor = dMin1;
            if (dMin2 < menor)
            {
                menor = dMin2;
            }

            return menor < distanciaSeguridad;
        }

        //Reduce progresivamente la velocidad de este vuelo (un 10% por intento) hasta evitar el conflicto con otro vuelo teniendo en cuenta un posible waypoint (punto intermedio) como destino temporal para desviar la aeronave alrededor de una zona restringida. Si no hay waypoint, se comporta como ResolverConflicto.
        public bool ResolverConflictoConWaypoint(FlightPlan b, double distanciaSeguridad)
        {
            double velocidadOriginal = this.velocidad;
            int intentos = 0;
            bool conflicto = this.AnticiparConflictoConWaypoint(b, distanciaSeguridad);

            while (conflicto && intentos < 20)
            {
                this.velocidad = this.velocidad * 0.9;
                conflicto = this.AnticiparConflictoConWaypoint(b, distanciaSeguridad);
                intentos = intentos + 1;
            }

            if (conflicto)
            {
                this.velocidad = velocidadOriginal;
                return false;
            }

            return true;
        }

        //Asigna un punto intermedio(waypoint) como destino temporal para desviar la aeronave alrededor de una zona restringida. Guarda el destino final original la primera vez para poder restaurarlo después.
        public void AsignarVectoring(Position puntoIntermedio)
        {
            if (this.destinoFinalOriginal == null)
            {
                this.destinoFinalOriginal = new Position(this.finalPosition.GetX(), this.finalPosition.GetY(), this.finalPosition.GetZ());
            }
            this.tieneWaypoint = true;
            SetFinalPosition(puntoIntermedio);
        }

        // Comprueba si la aeronave ya ha llegado al waypoint de desvío (a 6 unidades o menos). Si es así, elimina el waypoint y restaura el destino final original.
        // Comprueba si la aeronave ya ha llegado al waypoint de desvío (a 6 unidades o menos). Si es así, elimina el waypoint y restaura el destino final original.
        public void ComprobarYActualizarVectoring()
        {
            if (!tieneWaypoint || destinoFinalOriginal == null)
            {
                return;
            }

            Position actual = GetCurrentPosition();
            Position wp = GetFinalPosition();
            double dx = wp.GetX() - actual.GetX();
            double dy = wp.GetY() - actual.GetY();
            double dist = Math.Sqrt(dx * dx + dy * dy);

            // 6.0: radio de tolerancia para considerar que se ha alcanzado el waypoint.
            if (dist <= 6.0)
            {
                tieneWaypoint = false;
                SetFinalPosition(new Position(destinoFinalOriginal.GetX(), destinoFinalOriginal.GetY(), destinoFinalOriginal.GetZ()));
                SetFL(destinoFinalOriginal.GetFlightLevel()); 
            }
        }

        // Registra la posición actual del vuelo en la lista de posiciones recorridas, si se ha movido al menos 1.5 unidades desde la última posición registrada.
        public void RegistrarPosicionActual()
        {
            Position act = GetCurrentPosition();
            if (act != null)
            {
                if (rutaRecorrida.Count == 0)
                {
                    rutaRecorrida.Add(new Position(act.GetX(), act.GetY(), act.GetZ()));
                }
                else
                {
                    Position ultima = rutaRecorrida[rutaRecorrida.Count - 1];
                    double dx = act.GetX() - ultima.GetX();
                    double dy = act.GetY() - ultima.GetY();
                    double dist = Math.Sqrt(dx * dx + dy * dy);
                    if (dist >= 1.5)
                    {
                        rutaRecorrida.Add(new Position(act.GetX(), act.GetY(), act.GetZ()));
                    }
                }
            }
        }

        // Reinicia la lista de posiciones recorridas, dejando solo la posición actual del vuelo.
        public void ReiniciarRutaRecorrida()
        {
            rutaRecorrida.Clear();
            Position act = GetCurrentPosition();
            if (act != null)
            {
                rutaRecorrida.Add(new Position(act.GetX(), act.GetY(), act.GetZ()));
            }
        }

        public List<Position> GetRutaRecorrida()
        {
            return rutaRecorrida;
        }

        public void RestaurarRutaRecorrida(List<Position> ruta)
        {
            rutaRecorrida.Clear();
            foreach (Position posicion in ruta)
            {
                rutaRecorrida.Add(new Position(posicion.GetX(), posicion.GetY(), posicion.GetZ()));
            }
        }
        // Restaura el estado del desvío (waypoint) a partir de una copia guardada
        public void RestaurarVectoringDe(FlightPlan guardado)
        {
            this.tieneWaypoint = guardado.tieneWaypoint;
            this.finalPosition = new Position(guardado.finalPosition.GetX(), guardado.finalPosition.GetY(), guardado.finalPosition.GetZ());

            if (guardado.destinoFinalOriginal != null)
            {
                this.destinoFinalOriginal = new Position(guardado.destinoFinalOriginal.GetX(), guardado.destinoFinalOriginal.GetY(), guardado.destinoFinalOriginal.GetZ());
            }
            else
            {
                this.destinoFinalOriginal = null;
            }

            this.flObjetivo = guardado.flObjetivo;
            this.velocidadReal = guardado.velocidadReal;
        }
    }
}
