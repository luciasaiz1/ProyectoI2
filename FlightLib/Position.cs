using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class Position
    {
        // ATRIBUTOS
        double x; 
        double y;
        double z;

        // CONSTRUCTOR
        public Position(double x, double y)
            : this(x, y, 20000.0)
        {
        }

        public Position(double x, double y, double z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        // MÉTODOS
        // Getters y Setters
        public double GetX()
        { 
            return x;
        }

        public double GetY()
        { 
            return y;
        }

        public double GetZ()
        {
            return z;
        }

        public double GetFlightLevel()
        {
            return z / 100.0;
        }

        public void SetFlightLevel(double nuevoFL)
        {
            this.z = nuevoFL * 100.0;
        }

        public double DiferenciaVertical(Position b)
        {
            return Math.Abs(z - b.z);
        }

        // Retorna la distancia entre las posición que llama al método y la posición que se pasa como parámetro
        public double Distancia(Position b)
        {
            double resultado = Math.Sqrt((x - b.x) * (x - b.x) + (y - b.y) * (y - b.y));
            return Math.Round(resultado, 2);
        }


    }
}
