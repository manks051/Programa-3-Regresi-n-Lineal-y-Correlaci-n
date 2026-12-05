using Programa_3_Regresión_Lineal_y_Correlación.Models;
using Programa_3_Regresión_Lineal_y_Correlación.Services;
using System;
using System.Globalization;

namespace Programa_3_Regresion_Lineal_y_Correlacion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var lector = new LectorParesDatos();
            var calculadora = new CalculadoraRegresion();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("==========================================================");
                Console.WriteLine("   REGRESIÓN LINEAL Y CORRELACIÓN — PROGRAMA 3 (PSP1)   ");
                Console.WriteLine("==========================================================");
                Console.WriteLine("1. Ingresar pares (X, Y) por teclado");
                Console.WriteLine("2. Cargar pares (X, Y) desde archivo (.txt / .csv)");
                Console.WriteLine("3. Salir");
                Console.Write("\nSeleccione una opción: ");

                string opcion = Console.ReadLine()?.Trim();

                if (opcion == "3")
                {
                    break;
                }

                if (opcion != "1" && opcion != "2")
                {
                    Console.WriteLine("\nOpción no válida.");
                    Console.ReadKey();
                    continue;
                }

                ListaEnlazadaPares pares = opcion == "1"
                    ? lector.LeerDesdeTeclado()
                    : SolicitarYLeerArchivo(lector);

                if (pares.Cantidad < 2)
                {
                    Console.WriteLine("\nSe necesitan al menos 2 pares válidos para realizar el cálculo.");
                    Console.ReadKey();
                    continue;
                }

                double xk = SolicitarXk(386);

                try
                {
                    ResultadoRegresion resultado = calculadora.Calcular(pares, xk);
                    MostrarResultados(resultado);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError en el cálculo: {ex.Message}");
                }

                Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }

        private static ListaEnlazadaPares SolicitarYLeerArchivo(LectorParesDatos lector)
        {
            Console.Write("\nIngrese la ruta del archivo de pares (X, Y): ");
            string ruta = Console.ReadLine();
            return lector.LeerDesdeArchivo(ruta);
        }

        private static double SolicitarXk(double valorPorDefecto)
        {
            Console.Write($"\nIngrese el valor estimado xk [Enter para usar {valorPorDefecto.ToString(CultureInfo.InvariantCulture)}]: ");
            string entrada = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                return valorPorDefecto;
            }

            string limpio = entrada.Trim().Replace(',', '.');
            if (double.TryParse(limpio, NumberStyles.Any, CultureInfo.InvariantCulture, out double xk))
            {
                return xk;
            }

            Console.WriteLine($"Entrada no válida, se usará xk = {valorPorDefecto.ToString(CultureInfo.InvariantCulture)}.");
            return valorPorDefecto;
        }

        private static void MostrarResultados(ResultadoRegresion res)
        {
            Console.WriteLine("\n==========================================================");
            Console.WriteLine("                  RESULTADOS DEL MODELO                   ");
            Console.WriteLine("==========================================================");
            Console.WriteLine($"Cantidad de pares (n)         : {res.CantidadPares}");
            Console.WriteLine($"Parámetro β0 (Intercepto)     : {res.Beta0.ToString("F6", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Parámetro β1 (Pendiente)      : {res.Beta1.ToString("F6", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Coeficiente correlación (r)   : {res.CorrelacionR.ToString("F6", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Coeficiente determinación (r²) : {res.DeterminacionR2.ToString("F6", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Valor estimado (xk)           : {res.Xk.ToString("F4", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Predicción (yk = β0 + β1·xk)  : {res.Yk.ToString("F6", CultureInfo.InvariantCulture)}");
            Console.WriteLine("==========================================================");
        }
    }
}