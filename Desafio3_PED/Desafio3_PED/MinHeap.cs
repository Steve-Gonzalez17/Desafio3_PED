using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio3_PED
{
    internal class MinHeap
    {
        private PriorityQueue<string, int> heap = new PriorityQueue<string, int>();

        public void Insertar(string edificio, int distancia)
        {
            heap.Enqueue(edificio, distancia);
        }

        public string ExtraerMinimo()
        {
            if (heap.Count == 0)
                return "Heap vacío";

            heap.TryDequeue(
                out string edificio,
                out int distancia
            );

            return edificio + " -> " +
                   distancia + " metros";
        }

        public bool EstaVacio()
        {
            return heap.Count == 0;
        }

        public string MostrarRutasOrdenadas()
        {
            if (heap.Count == 0)
                return "Heap vacío";

            string resultado =
                "=== RUTAS ORDENADAS (MIN HEAP) ===\n\n";

            int posicion = 1;

            PriorityQueue<string, int> copia =
                new PriorityQueue<string, int>();

            foreach (var item in heap.UnorderedItems)
            {
                copia.Enqueue(item.Element, item.Priority);
            }

            while (copia.Count > 0)
            {
                copia.TryDequeue(
                    out string edificio,
                    out int distancia
                );

                resultado +=
                    posicion + "° " +
                    edificio +
                    " -> " +
                    distancia +
                    " metros\n";

                posicion++;
            }

            return resultado;
        }
    }
}
