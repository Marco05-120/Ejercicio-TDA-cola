using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp2
{
    internal class Cola
    {
        private string[] elementos;
        private int frente;
        private int fin;
        private int max;

        public Cola(int tamaño)
        {
            max = tamaño;
            elementos = new string[max];
            frente = 0;
            fin = -1;
        }

        // Ver si la cola está vacía
        public bool EstaVacia()
        {
            return frente > fin;
        }

        // Ver si la cola está llena
        public bool EstaLlena()
        {
            return fin == max - 1;
        }

        // Insertar (Encolar)
        public void Encolar(string valor)
        {
            if (EstaLlena())
                throw new InvalidOperationException("La cola está llena.");

            fin++;
            elementos[fin] = valor;
        }

        // Eliminar (Desencolar)
        public string Desencolar()
        {
            if (EstaVacia())
                throw new InvalidOperationException("La cola está vacía.");

            string valor = elementos[frente];
            frente++;
            return valor;
        }

        // Consultar primer elemento
        public string Peek()
        {
            if (EstaVacia())
                throw new InvalidOperationException("La cola está vacía.");

            return elementos[frente];
        }

        // Mostrar todos los elementos de la cola
        public string MostrarCola()
        {
            if (EstaVacia())
                return "Cola vacía";

            string resultado = "";
            for (int i = frente; i <= fin; i++)
            {
                resultado += elementos[i] + " ";
            }
            return resultado.Trim();
        }
    }
}
