using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_3_Regresión_Lineal_y_Correlación.Models
{
    internal class ParDatos
    {
        public double X { get; set; }
        public double Y { get; set; }
        public ParDatos Siguiente { get; set; }

        public ParDatos(double x, double y)
        {
            X = x;
            Y = y;
            Siguiente = null;
        }
    }
}