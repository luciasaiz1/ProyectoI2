using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class FlightPlanList
    {
        // ATRIBUTOS
        private List<FlightPlan> llistaVuelos = new List<FlightPlan>();
        private List<ZonaRestringida> zonas = new List<ZonaRestringida>();
        private string erroresLectura = "";

        // CONSTRUCTOR
        public FlightPlan GetFlightPlan(int i)
        {
            if (i < 0 || i >= llistaVuelos.Count)
                return null;
            else
                return llistaVuelos[i];
        }

        // MÉTODOS
        // Getters y Setters
        public int GetCount()
        {
            return llistaVuelos.Count;
        }
        public List<FlightPlan> GetVuelos()
        {
            return llistaVuelos;
        }
        public string GetErroresLectura()
        {
            return erroresLectura;
        }
        public List<ZonaRestringida> GetZonas()
        {
            return zonas;
        }
        private bool EsFlightLevelNumerico(string texto)
        {
            int i = 0;
            while (i < texto.Length)
            {
                if (!char.IsDigit(texto[i]))
                {
                    return false;
                }
                i = i + 1;
            }
            return true;
        }

        // Añade el FlightPlan del parámetro p a la lista, devolviendo si se añadió correctamente 
        public int AddFlightPlan(FlightPlan p)
        {
            if (p != null)
            {
                llistaVuelos.Add(p);
                return 0;
            }
            return -1;
        }
        // Devuelve una copia de la lista de vuelos
        public FlightPlanList Clone()
        {
            FlightPlanList copia = new FlightPlanList();

            foreach (FlightPlan vuelo in llistaVuelos)
            {
                copia.AddFlightPlan(vuelo.Clone());
            }

            return copia;
        }
        // Restaura el estado de los vuelos de la lista al estado del parámetro
        public void RestoreFrom(FlightPlanList estado)
        {
            for (int i = 0; i < llistaVuelos.Count; i++)
            {
                FlightPlan actual = llistaVuelos[i];
                FlightPlan guardado = estado.GetFlightPlan(i);
                actual.SetCurrentPosition(new Position(guardado.GetCurrentPosition().GetX(),guardado.GetCurrentPosition().GetY(), guardado.GetCurrentPosition().GetZ()));
                actual.SetVelocidad(guardado.GetVelocidad());
                actual.RestaurarRutaRecorrida(guardado.GetRutaRecorrida());
                actual.RestaurarVectoringDe(guardado);
            }
        }
        // Elimina todos los vuelos de la lista
        public void Clear()
        {
            llistaVuelos.Clear();
        }
        // Escribe en la consola los datos de todos los vuelos de la lista
        public void EscribeConsola()
        {
            foreach (FlightPlan vol in llistaVuelos)
            {
                vol.EscribeConsola();
            }
        }
        // Mueve todos los vuelos de la lista el tiempo indicado en el parámetro
        public void Move(double tiempo)
        {
            foreach (FlightPlan vol in llistaVuelos)
            {
                vol.Move(tiempo);
            }
        }
        // Reinicia todos los vuelos de la lista a su posición y velocidad originales
        public void RestartAll() 
        {
            foreach (FlightPlan vol in llistaVuelos)
            {
                vol.Restart();
            }
        }

        // Conflictos
        // Devuelve una matriz de booleanos indicando si hay conflicto entre cada par de vuelos de la lista
        public bool[,] ObtenerMatrizConflictos(double distanciaSeguridad, double horizonte)
        {
            int cantidadVuelos = llistaVuelos.Count;
            bool[,] matriz =
                new bool[cantidadVuelos, cantidadVuelos];

            for (int i = 0; i < cantidadVuelos; i++)
            {
                for (int j = i + 1; j < cantidadVuelos; j++)
                {
                    double distanciaPrimerVuelo =
                        llistaVuelos[i].DistanciaMinimaTotal(llistaVuelos[j]);

                    double distanciaSegundoVuelo =
                        llistaVuelos[j].DistanciaMinimaTotal(llistaVuelos[i]);

                    double distanciaMinima =
                        Math.Min(distanciaPrimerVuelo,distanciaSegundoVuelo);

                    bool conflicto =
                        distanciaMinima < distanciaSeguridad ||
                        llistaVuelos[i].Conflicto(llistaVuelos[j], distanciaSeguridad);

                    matriz[i, j] = conflicto;
                    matriz[j, i] = conflicto;
                }
            }
                return matriz;
        }
        // Resuelve los conflictos entre los vuelos de la lista, devolviendo si se han resuelto todos correctamente
        public bool ResolverConflictos(double distanciaSeguridad, double tiempoCiclo)
        {
            int maxPasadas = llistaVuelos.Count * llistaVuelos.Count;
            bool huboCambios = true;
            int pasada = 0;

            while (huboCambios && pasada < maxPasadas)
            {
                huboCambios = false;
                bool[,] matriz = ObtenerMatrizConflictos(distanciaSeguridad, double.PositiveInfinity);

                for (int i = 0; i < llistaVuelos.Count; i++)
                {
                    for (int j = i + 1; j < llistaVuelos.Count; j++)
                    {
                        if (!matriz[i, j])
                        {
                            continue;
                        }

                        FlightPlan primero = llistaVuelos[i];
                        FlightPlan segundo = llistaVuelos[j];
                        double velocidadSegundo = segundo.GetVelocidad();

                        segundo.ResolverConflictoConWaypoint(primero,distanciaSeguridad);
                        if (Math.Abs(segundo.GetVelocidad() - velocidadSegundo) > 0.000001)
                        {
                            huboCambios = true;
                            continue;
                        }

                        double velocidadPrimero = primero.GetVelocidad();
                        primero.ResolverConflictoConWaypoint(segundo, distanciaSeguridad);
                        if (Math.Abs(primero.GetVelocidad() - velocidadPrimero) > 0.000001)
                        {
                            huboCambios = true;
                        }
                    }
                }

                pasada++;
            }

            bool[,] conflictosFinales = ObtenerMatrizConflictos(distanciaSeguridad, double.PositiveInfinity);
            for (int i = 0; i < llistaVuelos.Count; i++)
            {
                for (int j = i + 1; j < llistaVuelos.Count; j++)
                {
                    if (conflictosFinales[i, j])
                    {
                        return false;
                    }

                    if (llistaVuelos[i].Conflicto(llistaVuelos[j], distanciaSeguridad))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
        // Lee los vuelos de un fichero de texto, devolviendo si se han leído correctamente 
        public bool LeerDelFichero(string nombreFichero)
        {
            llistaVuelos.Clear();
            zonas.Clear(); 
            erroresLectura = "";

            int numLinea = 0;

            try
            {
                using (StreamReader r = new StreamReader(nombreFichero))
                {
                    string linia = r.ReadLine();
                    while (linia != null)
                    {
                        numLinea++;
                        if (linia.Trim() != "") // Solo si la línea no está vacía la procesamos
                        {
                            string[] trozos = linia.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                            if (string.Equals(trozos[0], "ZONA", StringComparison.OrdinalIgnoreCase))  
                            {
                                LeerLineaZona(trozos, numLinea);
                            }
                            else if (trozos.Length != 7 && trozos.Length != 8)
                            {
                                erroresLectura = erroresLectura + "Linea " + numLinea + ": tiene " + trozos.Length + " datos en vez de 7 u 8.\n";
                            }
                            else
                            {
                                try
                                {
                                    string id = trozos[0];
                                    double cpx = Convert.ToDouble(trozos[1]);
                                    double cpy = Convert.ToDouble(trozos[2]);
                                    double fpx = Convert.ToDouble(trozos[3]);
                                    double fpy = Convert.ToDouble(trozos[4]);
                                    string flightLevelTexto = trozos.Length == 8 ? trozos[5] : "200";
                                    double flightLevel = Convert.ToDouble(flightLevelTexto);
                                    double velocidad = Convert.ToDouble(trozos[trozos.Length == 8 ? 6 : 5]); // kt (NM/h)
                                    string company = trozos[trozos.Length == 8 ? 7 : 6];

                                    if (trozos.Length == 8 && (flightLevelTexto.Length != 3 || !EsFlightLevelNumerico(flightLevelTexto)))
                                    {
                                        erroresLectura = erroresLectura + "Linea " + numLinea + ": el Flight Level debe tener exactamente 3 digitos.\n";
                                    }
                                    else if (string.IsNullOrWhiteSpace(company))
                                    {
                                        erroresLectura = erroresLectura + "Linea " + numLinea + ": falta el nombre de la compañia.\n";
                                    }
                                    else if (flightLevel < 0 || flightLevel > 600)
                                    {
                                        erroresLectura = erroresLectura + "Linea " + numLinea + ": el Flight Level debe estar entre 0 y 600.\n";
                                    }
                                    else if (velocidad <= 0 || velocidad > 1000)
                                    {
                                        erroresLectura = erroresLectura + "Linea " + numLinea + ": la velocidad debe estar entre 0 y 1000.\n";
                                    }
                                    else if (cpx == fpx && cpy == fpy)
                                    {
                                        erroresLectura = erroresLectura + "Linea " + numLinea + ": el origen y el destino son el mismo punto.\n";
                                    }
                                    else
                                    {
                                        llistaVuelos.Add(new FlightPlan(id, cpx, cpy, fpx, fpy, flightLevel, velocidad, company));
                                    }
                                }
                                catch (FormatException)
                                {
                                    erroresLectura = erroresLectura + "Linea" + numLinea + ": hay texto donde deberia haber un numero.\n";
                                }
                            }
                        }
                        linia = r.ReadLine();
                    }
                }
            }
            catch (FileNotFoundException)
            {
                erroresLectura = "No se encuentra el fichero " + nombreFichero;
            }
            catch (Exception)
            {
                erroresLectura = "No se puede leer el fichero " + nombreFichero;
            }

            if (erroresLectura != "")
            {
                llistaVuelos.Clear();
                zonas.Clear(); 
                return false;
            }
            return true;
        }
        // Formato: ZONA centroX centroY radio margen FLmin FLmax nombre (el nombre puede tener espacios)
        private void LeerLineaZona(string[] trozos, int numLinea)
        {
            if (trozos.Length < 8)
            {
                erroresLectura = erroresLectura + "Linea " + numLinea + ": una zona necesita ZONA, 6 numeros y un nombre.\n";
                return;
            }

            try
            {
                double centroX = Convert.ToDouble(trozos[1]);
                double centroY = Convert.ToDouble(trozos[2]);
                double radio = Convert.ToDouble(trozos[3]);
                double margen = Convert.ToDouble(trozos[4]);
                double flMinimo = Convert.ToDouble(trozos[5]);
                double flMaximo = Convert.ToDouble(trozos[6]);
                string nombre = string.Join(" ", trozos, 7, trozos.Length - 7);

                if (radio <= 0)
                {
                    erroresLectura = erroresLectura + "Linea " + numLinea + ": el radio de la zona debe ser mayor que 0.\n";
                }
                else if (margen < 0)
                {
                    erroresLectura = erroresLectura + "Linea " + numLinea + ": el margen de la zona no puede ser negativo.\n";
                }
                else if (flMinimo < 0 || flMaximo > 600 || flMinimo > flMaximo)
                {
                    erroresLectura = erroresLectura + "Linea " + numLinea + ": los Flight Levels de la zona deben estar entre 0 y 600 y el minimo no puede superar al maximo.\n";
                }
                else
                {
                    zonas.Add(new ZonaRestringida(nombre, centroX, centroY, radio, margen, flMinimo, flMaximo));
                }
            }
            catch (FormatException)
            {
                erroresLectura = erroresLectura + "Linea " + numLinea + ": hay texto donde deberia haber un numero en la zona.\n";
            }
        }
        // Guarda los vuelos de la lista en un fichero de texto
        public void GuardarEnFichero(string nombreFichero, List<ZonaRestringida> zonasAGuardar)
        {
            using (StreamWriter W = new StreamWriter(nombreFichero))
            {
                foreach (FlightPlan vol in llistaVuelos)
                {
                    // Formato: ID PosXIni(NM) PosYIni(NM) PosXFin(NM) PosYFin(NM) FL Velocidad(kt) Compañia
                    string linia = vol.GetId() + " " + vol.GetInitialPosition().GetX() + " " + vol.GetInitialPosition().GetY() + " " + vol.GetFinalPosition().GetX() + " " + vol.GetFinalPosition().GetY() + " " + ((int)vol.GetFlightLevel()).ToString("D3") + " " + vol.GetVelocidad() + " " + vol.GetCompany();
                    W.WriteLine(linia);
                }

                if (zonasAGuardar != null)
                {
                    foreach (ZonaRestringida zona in zonasAGuardar)
                    {
                        string nombre = zona.GetNombre();
                        if (string.IsNullOrWhiteSpace(nombre))
                        {
                            nombre = "ZONA-SIN-NOMBRE";   // sin nombre el fichero no se podría volver a leer
                        }

                        // Formato: ZONA CentroX CentroY Radio Margen FLmin FLmax Nombre
                        string linia = "ZONA " + zona.GetCentroX() + " " + zona.GetCentroY() + " " + zona.GetRadio() + " " + zona.GetMargenSeguridad() + " " + zona.GetFlightLevelMinimo() + " " + zona.GetFlightLevelMaximo() + " " + nombre.Trim();
                        W.WriteLine(linia);
                    }
                }
            }
        }
        public void GuardarEnFichero(string nombreFichero)
        {
            GuardarEnFichero(nombreFichero, null);
        }

        public void ObtenerContactoCompañia(string nombreCompañia, out string telefono, out string correo)
        {
            telefono = "No disponible";
            correo = "No disponible";

            if (nombreCompañia != "")
            {
                string dataSource = "Data Source=..\\..\\companias_info.db";
                SQLiteConnection cnx = new SQLiteConnection(dataSource);
                cnx.Open();

                DataTable dt = new DataTable();
                string sql = "SELECT * FROM compañias WHERE nombre = '" + nombreCompañia + "'";
                SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
                adp.Fill(dt);

                int i = 0;
                while (i < dt.Rows.Count)
                {
                    string telBD = dt.Rows[i]["telefono"].ToString();
                    string mailBD = dt.Rows[i]["correo"].ToString();

                    if (telBD != "")
                    {
                        telefono = telBD;
                    }
                    if (mailBD != "")
                    {
                        correo = mailBD;
                    }
                    i = i + 1;
                }

                cnx.Close();
            }

        }
        public string GetTelefonoCompañia(string nombreCompañia)
        {
            string telefono = "No disponible";

            if (nombreCompañia != "" && nombreCompañia != null)
            {
                string dataSource = "Data Source=..\\..\\companias_info.db";
                SQLiteConnection cnx = new SQLiteConnection(dataSource);
                cnx.Open();

                DataTable dt = new DataTable();
                string sql = "SELECT * FROM compañias WHERE nombre = '" + nombreCompañia + "'";
                SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
                adp.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["telefono"].ToString() != "")
                    {
                        telefono = dt.Rows[0]["telefono"].ToString();
                    }
                }

                cnx.Close();
            }

            return telefono;
        }

        public string GetCorreoCompañia(string nombreCompañia)
        {
            string correo = "No disponible";

            if (nombreCompañia != "" && nombreCompañia != null)
            {
                string dataSource = "Data Source=..\\..\\companias_info.db";
                SQLiteConnection cnx = new SQLiteConnection(dataSource);
                cnx.Open();

                DataTable dt = new DataTable();
                string sql = "SELECT * FROM compañias WHERE nombre = '" + nombreCompañia + "'";
                SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
                adp.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["correo"].ToString() != "")
                    {
                        correo = dt.Rows[0]["correo"].ToString();
                    }
                }

                cnx.Close();
            }

            return correo;
        }
    }
}

