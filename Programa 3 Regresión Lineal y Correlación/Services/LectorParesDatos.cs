using Programa_3_Regresión_Lineal_y_Correlación.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Programa_3_Regresión_Lineal_y_Correlación.Services
{
    internal class LectorParesDatos
    {
        public ListaEnlazadaPares LeerDesdeTeclado()
        {
            var lista = new ListaEnlazadaPares();
            Console.WriteLine("\n--- INGRESO DE PARES (X, Y) POR TECLADO ---");
            Console.WriteLine("Ingrese los pares separados por coma, espacio o punto y coma (ej: 130, 186).");
            Console.WriteLine("Escriba 'fin' para terminar:");

            while (true)
            {
                Console.Write($"Par #{lista.Cantidad + 1} (X, Y): ");
                string entrada = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(entrada) || entrada.Trim().Equals("fin", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                if (IntentarParsearPar(entrada, out double x, out double y))
                {
                    lista.Agregar(x, y);
                }
                else
                {
                    Console.WriteLine("Formato no válido. Ingrese dos números reales (ej: 130, 186) o 'fin'.");
                }
            }

            return lista;
        }

        public ListaEnlazadaPares LeerDesdeArchivo(string rutaArchivo)
        {
            var lista = new ListaEnlazadaPares();

            if (string.IsNullOrWhiteSpace(rutaArchivo))
            {
                Console.WriteLine("La ruta del archivo está vacía.");
                return lista;
            }

            string rutaLimpia = rutaArchivo.Trim().Trim('"', '\'');

            if (!File.Exists(rutaLimpia))
            {
                Console.WriteLine($"El archivo especificado no existe: {rutaLimpia}");
                return lista;
            }

            try
            {
                string[] lineas = File.ReadAllLines(rutaLimpia);
                foreach (string linea in lineas)
                {
                    if (string.IsNullOrWhiteSpace(linea))
                    {
                        continue;
                    }

                    if (IntentarParsearPar(linea, out double x, out double y))
                    {
                        lista.Agregar(x, y);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer el archivo: {ex.Message}");
            }

            return lista;
        }

        private bool IntentarParsearPar(string texto, out double x, out double y)
        {
            x = 0;
            y = 0;

            string[] partes = texto.Trim().Split(new[] { ',', ';', '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length < 2)
            {
                return false;
            }

            string tokenX = partes[0].Replace(',', '.');
            string tokenY = partes[1].Replace(',', '.');

            bool okX = double.TryParse(tokenX, NumberStyles.Any, CultureInfo.InvariantCulture, out x);
            bool okY = double.TryParse(tokenY, NumberStyles.Any, CultureInfo.InvariantCulture, out y);

            return okX && okY;
        }
    }
}