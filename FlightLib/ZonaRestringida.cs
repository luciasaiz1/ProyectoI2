using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FlightLib
{
    public class ZonaRestringida
    {
        private string nombre;
        private double centroX;
        private double centroY;
        private double radio;
        private double margenSeguridad;
        private double flightLevelMinimo;
        private double flightLevelMaximo;

        public ZonaRestringida(string nombre, double centroX, double centroY, double radio, double margenSeguridad)
            : this(nombre, centroX, centroY, radio, margenSeguridad, 0.0, 600.0)
        {
        }

        public ZonaRestringida(string nombre, double centroX, double centroY, double radio, double margenSeguridad, double flightLevelMinimo, double flightLevelMaximo)
        {
            this.nombre = nombre;
            this.centroX = centroX;
            this.centroY = centroY;
            this.radio = radio;
            this.margenSeguridad = margenSeguridad;
            this.flightLevelMinimo = flightLevelMinimo;
            this.flightLevelMaximo = flightLevelMaximo;
        }

        public string GetNombre()
        {
            return nombre;
        }

        public double GetCentroX()
        {
            return centroX;
        }

        public double GetCentroY()
        {
            return centroY;
        }

        public double GetRadio()
        {
            return radio;
        }

        public double GetRadioEfectivo()
        {
            return radio + margenSeguridad;
        }

        public double GetFlightLevelMinimo()
        {
            return flightLevelMinimo;
        }

        public double GetFlightLevelMaximo()
        {
            return flightLevelMaximo;
        }
        public double GetMargenSeguridad()
        {
            return margenSeguridad;
        }
        public bool AfectaFlightLevel(double flightLevel)
        {
            return flightLevel >= flightLevelMinimo && flightLevel <= flightLevelMaximo;
        }

        public bool ContienePunto(double x, double y, bool usarMargen)
        {
            // Calcular la distancia entre el punto (x, y) y el centro de la zona restringida
            double dx = x - centroX;
            double dy = y - centroY;
            double distancia = Math.Sqrt(dx * dx + dy * dy);

            double limite;
            if (usarMargen)
            {
                limite = GetRadioEfectivo();
            }
            else
            {
                limite = GetRadio();
            }
            //Retorna true si la distancia es menor o igual al radio (o radio efectivo) de la zona restringida (tendrá que desviarse entonces)
            return distancia <= limite;
        }

        public bool InterceptaSegmento(double x1, double y1, double x2, double y2)
        {
            return InterceptaSegmento(x1, y1, x2, y2, 0.0);
        }

        public bool InterceptaSegmento(double x1, double y1, double x2, double y2, double margenAdicional)
        {
            // Verificar si alguno de los extremos del segmento está dentro de la zona restringida
            if (ContienePuntoConMargen(x1, y1, margenAdicional) || ContienePuntoConMargen(x2, y2, margenAdicional))
            {
                return true;
            }

            double dx = x2 - x1;
            double dy = y2 - y1;
            double longitudCuadrada = dx * dx + dy * dy;

            // Evitar división por cero si los puntos son iguales
            if (longitudCuadrada == 0)
            {
                return ContienePuntoConMargen(x1, y1, margenAdicional);
            }

            // Busca el punto del segmento que está más cerca del centro de la zona.
            double t = ((centroX - x1) * dx + (centroY - y1) * dy) / longitudCuadrada;

            // Limitar t al rango [0, 1] para encontrar el punto más cercano en el segmento
            if (t < 0.0)
            {
                t = 0.0;
            }
            else if (t > 1.0)
            {
                t = 1.0;
            }

            double closestX = x1 + t * dx;
            double closestY = y1 + t * dy;

            return ContienePuntoConMargen(closestX, closestY, margenAdicional);
        }

        private bool ContienePuntoConMargen(double x, double y, double margenAdicional)
        {
            double dx = x - centroX;
            double dy = y - centroY;
            double distancia = Math.Sqrt(dx * dx + dy * dy);
            return distancia <= GetRadioEfectivo() + margenAdicional;
        }

        // Método auxiliar para verificar si un punto está dentro de alguna zona restringida de una lista
        private bool EstaEnAlgunaZona(double x, double y, List<ZonaRestringida> zonas)
        {
            if (zonas == null)
            {
                return false;
            }

            int i = 0;
            while (i < zonas.Count)
            {
                if (zonas[i].ContienePunto(x, y, true))
                {
                    return true;
                }
                i = i + 1;
            }

            return false;
        }
        // ¿La zona afecta a algún nivel entre flightLevelA y flightLevelB?
        public bool AfectaRangoFlightLevel(double flightLevelA, double flightLevelB)
        {
            double minimo = Math.Min(flightLevelA, flightLevelB);
            double maximo = Math.Max(flightLevelA, flightLevelB);
            return maximo >= flightLevelMinimo && minimo <= flightLevelMaximo;
        }
        // Waypoint como esquina entre la tangente desde el origen y la tangente desde el destino a un círculo de seguridad.
        // Devuelve null si no se puede (origen o destino casi dentro del círculo) y se usa el cálculo antiguo.
        private Position CalcularPuntoPorTangentes(double origenX, double origenY, double destinoX, double destinoY, List<ZonaRestringida> zonas, double margenAdicional)
        {
            double R = GetRadioEfectivo() + margenAdicional + 3.0;

            double d1 = DistanciaEntre(origenX, origenY, centroX, centroY);
            double d2 = DistanciaEntre(destinoX, destinoY, centroX, centroY);

            if (d1 <= R + 0.5 || d2 <= R + 0.5)
            {
                return null;
            }

            double u1x = (centroX - origenX) / d1;
            double u1y = (centroY - origenY) / d1;
            double u2x = (centroX - destinoX) / d2;
            double u2y = (centroY - destinoY) / d2;
            double a1 = Math.Asin(R / d1);
            double a2 = Math.Asin(R / d2);

            Position mejor = null;
            bool mejorValido = false;
            double mejorLongitud = double.MaxValue;

            int lado = 1;
            while (lado >= -1)
            {
                double dir1x, dir1y, dir2x, dir2y;
                Rotar(u1x, u1y, lado * a1, out dir1x, out dir1y);
                Rotar(u2x, u2y, -lado * a2, out dir2x, out dir2y);

                // Intersección de las dos rectas: origen + t*dir1 = destino + s*dir2
                double cruce = dir1x * dir2y - dir1y * dir2x;
                if (Math.Abs(cruce) > 0.000000001)
                {
                    double wx = destinoX - origenX;
                    double wy = destinoY - origenY;
                    double t = (wx * dir2y - wy * dir2x) / cruce;
                    double s = (wx * dir1y - wy * dir1x) / cruce;

                    if (t > 0 && s > 0)
                    {
                        double px = origenX + t * dir1x;
                        double py = origenY + t * dir1y;

                        bool valido = RutaValida(origenX, origenY, px, py, destinoX, destinoY, zonas, margenAdicional);
                        double longitud = DistanciaEntre(origenX, origenY, px, py) + DistanciaEntre(px, py, destinoX, destinoY);

                        if (mejor == null || (valido && !mejorValido) || (valido == mejorValido && longitud < mejorLongitud))
                        {
                            mejor = new Position(px, py);
                            mejorValido = valido;
                            mejorLongitud = longitud;
                        }
                    }
                }
                lado = lado - 2;
            }

            return mejor;
        }

        private void Rotar(double x, double y, double angulo, out double rx, out double ry)
        {
            double c = Math.Cos(angulo);
            double s = Math.Sin(angulo);
            rx = x * c - y * s;
            ry = x * s + y * c;
        }

        private double DistanciaEntre(double x1, double y1, double x2, double y2)
        {
            return Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
        }
        public Position CalcularPuntoVectoring(double origenX, double origenY, double destinoX, double destinoY, List<ZonaRestringida> todasLasZonas, double margenAdicional)
        {
            Position porTangentes = CalcularPuntoPorTangentes(origenX, origenY, destinoX, destinoY, todasLasZonas, margenAdicional);
            if (porTangentes != null)
            {
                return porTangentes;
            }
            // ... el resto del método tal como lo tienes (queda como respaldo)
            // Calcular el vector de dirección del segmento
            double dirX = destinoX - origenX;
            double dirY = destinoY - origenY;
            double longDir = Math.Sqrt(dirX * dirX + dirY * dirY);

            if (longDir < 0.0001)
            {
                dirX = 1.0;
                dirY = 0.0;
                longDir = 1.0;
            }

            // Genera DOS PUNTOS CANDIDATOS DE DESVÍO, uno a cada lado de la zona restringida, y elige el más cercano al origen del vuelo.

            // Vector unitario con la dirección del vuelo (origen -> destino).
            double ux = dirX / longDir;
            double uy = dirY / longDir;

            // Vectores perpendiculares a la dirección, uno hacia cada lado de la zona.
            double perp1X = -uy;
            double perp1Y = ux;
            double perp2X = uy;
            double perp2Y = -ux;

            // Punto de partida del desvío: un poco por delante del centro de la zona.
            double baseX = centroX + ux * (GetRadioEfectivo() * 0.85);
            double baseY = centroY + uy * (GetRadioEfectivo() * 0.85);
            double offsetLateral = GetRadioEfectivo() + 18.0;

            //Dos puntos candidatos
            double cand1X = baseX + perp1X * offsetLateral;
            double cand1Y = baseY + perp1Y * offsetLateral;

            double cand2X = baseX + perp2X * offsetLateral;
            double cand2Y = baseY + perp2Y * offsetLateral;

            bool cand1Valido = RutaValida(origenX, origenY, cand1X, cand1Y, destinoX, destinoY, todasLasZonas, margenAdicional);
            bool cand2Valido = RutaValida(origenX, origenY, cand2X, cand2Y, destinoX, destinoY, todasLasZonas, margenAdicional);

            double dist1 = Math.Sqrt((cand1X - origenX) * (cand1X - origenX) + (cand1Y - origenY) * (cand1Y - origenY));
            double dist2 = Math.Sqrt((cand2X - origenX) * (cand2X - origenX) + (cand2Y - origenY) * (cand2Y - origenY));

            if (cand1Valido && !cand2Valido)
            {
                return new Position(cand1X, cand1Y);
            }
            else if (cand2Valido && !cand1Valido)
            {
                return new Position(cand2X, cand2Y);
            }
            else if (dist1 <= dist2)
            {
                return new Position(cand1X, cand1Y);
            }
            else
            {
                return new Position(cand2X, cand2Y);
            }
        }

        private bool RutaValida(double origenX, double origenY, double waypointX, double waypointY, double destinoX, double destinoY, List<ZonaRestringida> todasLasZonas, double margenAdicional)
        {
            int i = 0;
            while (i < todasLasZonas.Count)
            {
                ZonaRestringida zona = todasLasZonas[i];
                if (zona.InterceptaSegmento(origenX, origenY, waypointX, waypointY, margenAdicional) ||
                    zona.InterceptaSegmento(waypointX, waypointY, destinoX, destinoY, margenAdicional))
                {
                    return false;
                }
                i = i + 1;
            }
            return true;
        }

    }
}