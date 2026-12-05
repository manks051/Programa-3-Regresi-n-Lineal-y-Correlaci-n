using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_3_Regresión_Lineal_y_Correlación.Models
{
    internal class ListaEnlazadaPares
    {
        public ParDatos Cabeza { get; private set; }
        public ParDatos Cola { get; private set; }
        public int Cantidad { get; private set; }

        public ListaEnlazadaPares()
        {
            Cabeza = null;
            Cola = null;
            Cantidad = 0;
        }

        public void Agregar(double x, double y)
        {
            var nuevoNodo = new ParDatos(x, y);

            if (Cabeza == null)
            {
                Cabeza = nuevoNodo;
                Cola = nuevoNodo;
            }
            else
            {
                Cola.Siguiente = nuevoNodo;
                Cola = nuevoNodo;
            }

            Cantidad++;
        }
    }
}