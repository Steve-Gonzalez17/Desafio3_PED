using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio3_PED
{
    internal class TablaHash
    {
        Dictionary<string, int> visitados = new Dictionary<string, int>();

        public void RegistrarVisita(string edificio)
        {
            if(visitados.ContainsKey(edificio))
            {
                visitados[edificio]++;
            }
            else
            {
                visitados[edificio] = 1;
            }
        }

        

        public string MostrarEstadisticas()
        {
            if (visitados.Count == 0)
                return "No hay visitas registradas.";

            string resultado = "=== ESTADÍSTICAS ===\n\n";

            foreach (var edificio in visitados
                .OrderByDescending(x => x.Value))
            {
                resultado += $"{edificio.Key} : {edificio.Value} visitas\n";
            }

            return resultado;
        }

        public string EdificioMasVisitado()
        {
            if (visitados.Count == 0)
                return "No hay datos.";

            int maxVisitas = visitados.Max(x => x.Value);

            var edificios = visitados
                .Where(x => x.Value == maxVisitas)
                .Select(x => x.Key);

            return string.Join(", ", edificios)
                + $" con {maxVisitas} visitas";
        }
    }
}
