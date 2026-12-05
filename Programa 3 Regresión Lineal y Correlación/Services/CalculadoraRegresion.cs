using Programa_3_Regresión_Lineal_y_Correlación.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_3_Regresión_Lineal_y_Correlación.Services
{
    internal class CalculadoraRegresion
    {
        public ResultadoRegresion Calcular(ListaEnlazadaPares listaPares, double xk)
        {
            if (listaPares == null || listaPares.Cantidad < 2)
            {
                throw new InvalidOperationException("Se requieren al menos 2 pares de datos (x, y) para calcular la regresión.");
            }

            int n = listaPares.Cantidad;
            double sumaX = 0;
            double sumaY = 0;
            double sumaX2 = 0;
            double sumaY2 = 0;
            double sumaXY = 0;

            ParDatos actual = listaPares.Cabeza;
            while (actual != null)
            {
                double x = actual.X;
                double y = actual.Y;

                sumaX += x;
                sumaY += y;
                sumaX2 += x * x;
                sumaY2 += y * y;
                sumaXY += x * y;

                actual = actual.Siguiente;
            }

            double promedioX = sumaX / n;
            double promedioY = sumaY / n;

            double denominadorBeta1 = sumaX2 - (n * promedioX * promedioX);
            if (Math.Abs(denominadorBeta1) < 1e-12)
            {
                throw new InvalidOperationException("No es posible calcular β1: la varianza de X es cero (división por cero).");
            }

            double beta1 = (sumaXY - (n * promedioX * promedioY)) / denominadorBeta1;
            double beta0 = promedioY - (beta1 * promedioX);

            double terminoX = (n * sumaX2) - (sumaX * sumaX);
            double terminoY = (n * sumaY2) - (sumaY * sumaY);
            double productoTerminos = terminoX * terminoY;

            if (productoTerminos <= 0)
            {
                throw new InvalidOperationException("No es posible calcular el coeficiente de correlación r (denominador nulo o negativo).");
            }

            double denominadorR = Math.Sqrt(productoTerminos);
            double r = ((n * sumaXY) - (sumaX * sumaY)) / denominadorR;
            double r2 = r * r;
            double yk = beta0 + (beta1 * xk);

            return new ResultadoRegresion
            {
                CantidadPares = n,
                Beta0 = beta0,
                Beta1 = beta1,
                CorrelacionR = r,
                DeterminacionR2 = r2,
                Xk = xk,
                Yk = yk
            };
        }
    }
}