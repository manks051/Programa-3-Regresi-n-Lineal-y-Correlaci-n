using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_3_Regresión_Lineal_y_Correlación.Models
{
    internal class ResultadoRegresion
    {
        public int CantidadPares { get; set; }
        public double Beta0 { get; set; }
        public double Beta1 { get; set; }
        public double CorrelacionR { get; set; }
        public double DeterminacionR2 { get; set; }
        public double Xk { get; set; }
        public double Yk { get; set; }
    }
}