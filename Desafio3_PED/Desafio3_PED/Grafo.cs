using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio3_PED
{
    internal class Grafo
    {
        private Dictionary<string, List<(string destino, int distancia)>> grafo = new Dictionary<string, List<(string, int)>>();


        public void AgregarEdificio(string nodo)
        {
            if (!grafo.ContainsKey(nodo))
                grafo[nodo] = new List<(string, int)>();
        }

        public void AgregarCamino(string origen, string destino, int distancia)
        {
            grafo[origen].Add((destino, distancia));
            grafo[destino].Add((origen, distancia));
        }

        public string MostrarGrafo()
        {
            Dictionary<string, string> nombres =
                new Dictionary<string, string>();

            nombres["A"] = "Biblioteca";
            nombres["B"] = "Cafetería";
            nombres["C"] = "Laboratorio";
            nombres["D"] = "Rectoria";
            nombres["E"] = "Gimnasio";
            nombres["F"] = "Aulas";
            nombres["G"] = "Estacionamiento";

            string resultado = "=== MAPA DEL CAMPUS ===\n\n";

            foreach (var nodo in grafo)
            {
                resultado +=
                    nombres[nodo.Key] +
                    " (" +
                    nodo.Key +
                    "): ";

                foreach (var vecino in nodo.Value)
                {
                    resultado +=
                        "-> " +
                        nombres[vecino.destino] +
                        " (" +
                        vecino.destino +
                        ") [" +
                        vecino.distancia +
                        "m] ";
                }

                resultado += "\n";
            }

            return resultado;
        }

        public string BFS(string inicio)
        {
            Dictionary<string, string> nombres =
                new Dictionary<string, string>();

            nombres["A"] = "Biblioteca Central";
            nombres["B"] = "Cafetería";
            nombres["C"] = "Laboratorio";
            nombres["D"] = "Rectoría";
            nombres["E"] = "Gimnasio";
            nombres["F"] = "Aulas";
            nombres["G"] = "Estacionamiento";

            Queue<string> cola = new Queue<string>();

            HashSet<string> visitados =
                new HashSet<string>();

            string resultado =
                "=== RECORRIDO BFS desde: " +
                nombres[inicio] +
                " (" + inicio + ") ===\n";

            cola.Enqueue(inicio);

            visitados.Add(inicio);

            int nivel = 0;

            while (cola.Count > 0)
            {
                int cantidadNivel = cola.Count;

                resultado += "Nivel " + nivel + ": ";

                for (int i = 0; i < cantidadNivel; i++)
                {
                    string nodo = cola.Dequeue();

                    resultado +=
                        nombres[nodo] +
                        " (" + nodo + ")";

                    if (i < cantidadNivel - 1)
                        resultado += " | ";

                    foreach (var vecino in grafo[nodo])
                    {
                        if (!visitados.Contains(vecino.destino))
                        {
                            cola.Enqueue(vecino.destino);

                            visitados.Add(vecino.destino);
                        }
                    }
                }

                resultado += "\n";

                nivel++;
            }

            resultado +=
                "Total de edificios visitados: " +
                visitados.Count;

            return resultado;
        }
        public List<string> RecorridoDFS(string inicio, string destino)
        {
            Stack<string> stack = new Stack<string>();
            Dictionary<string, string> padre = new Dictionary<string, string>();
            HashSet<string> visitados = new HashSet<string>();

            stack.Push(inicio);
            visitados.Add(inicio);
            padre[inicio] = null;

            while (stack.Count > 0)
            {
                string actual = stack.Pop();

                if (actual == destino)
                    break;

                foreach (var vecino in grafo[actual])
                {
                    if (!visitados.Contains(vecino.destino))
                    {
                        visitados.Add(vecino.destino);
                        stack.Push(vecino.destino);
                        padre[vecino.destino] = actual;
                    }
                }
            }

            List<string> camino = new List<string>();
            string temp = destino;

            while (temp != null)
            {
                camino.Add(temp);
                temp = padre.ContainsKey(temp) ? padre[temp] : null;
            }

            camino.Reverse();
            return camino;
        }

        



    }
}
