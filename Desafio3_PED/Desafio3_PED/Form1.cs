using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;


namespace Desafio3_PED
{
    public partial class Form1 : Form
    {
        Dictionary<string, Point> posiciones = new Dictionary<string, Point>();
        Dictionary<string, string> nombres = new Dictionary<string, string>();
        List<string> nodosVisitados = new List<string>();

        TablaHash tablaHash = new TablaHash();
        Grafo grafo = new Grafo();
        MinHeap minHeap = new MinHeap();
        bool mostrarGrafo = false;
        public Form1()
        {
            InitializeComponent();

            nombres["A"] = "Biblioteca";
            nombres["B"] = "Cafeteria";
            nombres["C"] = "Laboratorio";
            nombres["D"] = "Rectoría";
            nombres["E"] = "Gimnasio";
            nombres["F"] = "Aulas";
            nombres["G"] = "Estacionamiento";

            grafo.AgregarEdificio("A");
            grafo.AgregarEdificio("B");
            grafo.AgregarEdificio("C");
            grafo.AgregarEdificio("D");
            grafo.AgregarEdificio("E");
            grafo.AgregarEdificio("F");
            grafo.AgregarEdificio("G");

            grafo.AgregarCamino("A", "B", 120);
            grafo.AgregarCamino("A", "C", 200);
            grafo.AgregarCamino("B", "D", 150);
            grafo.AgregarCamino("B", "E", 300);
            grafo.AgregarCamino("C", "F", 100);
            grafo.AgregarCamino("D", "F", 80);
            grafo.AgregarCamino("E", "G", 250);
            grafo.AgregarCamino("F", "G", 180);

            posiciones["A"] = new Point(250, 210);
            posiciones["B"] = new Point(380, 210);
            posiciones["C"] = new Point(250, 110); 
            posiciones["D"] = new Point(500, 210);
            posiciones["E"] = new Point(380, 300);
            posiciones["F"] = new Point(500, 110);
            posiciones["G"] = new Point(640, 200);

            cmbInicio.Items.Add("A - Biblioteca");
            cmbInicio.Items.Add("B - Cafetería");
            cmbInicio.Items.Add("C - Laboratorio");
            cmbInicio.Items.Add("D - Rectoría");
            cmbInicio.Items.Add("E - Gimnasio");
            cmbInicio.Items.Add("F - Aulas");
            cmbInicio.Items.Add("G - Estacionamiento");

            cmbFin.Items.Add("A - Biblioteca");
            cmbFin.Items.Add("B - Cafetería");
            cmbFin.Items.Add("C - Laboratorio");
            cmbFin.Items.Add("D - Rectoría");
            cmbFin.Items.Add("E - Gimnasio");
            cmbFin.Items.Add("F - Aulas");
            cmbFin.Items.Add("G - Estacionamiento");

            minHeap.Insertar("Biblioteca - Cafetería", 120);
            minHeap.Insertar("Biblioteca - Laboratorio", 200);
            minHeap.Insertar("Cafetería - Rectoría", 150);
            minHeap.Insertar("Cafetería - Gimnasio", 300);
            minHeap.Insertar("Laboratorio - Aulas", 100);
            minHeap.Insertar("Rectoría - Aulas", 80);
            minHeap.Insertar("Gimnasio - Estacionamiento", 250);
            minHeap.Insertar("Aulas - Estacionamiento", 180);
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            panel1.Invalidate();
            mostrarGrafo = true;
            richResultados.Text = grafo.MostrarGrafo();

        }

        private void DibujarLinea(
                Graphics g,
                string origen,
                string destino,
                string distancia
            )
        {
            Point p1 = new Point(
                posiciones[origen].X + 20,
                posiciones[origen].Y + 20
            );

            Point p2 = new Point(
                posiciones[destino].X + 20,
                posiciones[destino].Y + 20
            );

            g.DrawLine(Pens.Black, p1, p2);

            int xTexto = (p1.X + p2.X) / 2;
            int yTexto = (p1.Y + p2.Y) / 2;

            g.FillRectangle(
                Brushes.White,
                xTexto - 100,
                yTexto - 80,
                20,
                20
            );

            g.DrawString(
                distancia,
                this.Font,
                Brushes.Red,
                xTexto,
                yTexto
            );
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            if (!mostrarGrafo)
                return;
            Graphics g = e.Graphics;

            g.Clear(Color.White);

            DibujarLinea(g, "A", "B", "120");
            DibujarLinea(g, "A", "C", "200");

            DibujarLinea(g, "B", "D", "150");
            DibujarLinea(g, "B", "E", "300");

            DibujarLinea(g, "C", "F", "100");

            DibujarLinea(g, "D", "F", "80");

            DibujarLinea(g, "E", "G", "250");

            DibujarLinea(g, "F", "G", "180");

            foreach (var nodo in posiciones)
            {
                int x = nodo.Value.X;
                int y = nodo.Value.Y;

                if (nodosVisitados.Contains(nodo.Key))
                {
                    g.FillEllipse(Brushes.Yellow, x, y, 40, 40);
                }
                else
                {
                    g.FillEllipse(Brushes.LightBlue, x, y, 40, 40);
                }

                g.DrawEllipse(Pens.Black, x, y, 40, 40);

                g.DrawString(
                    nodo.Key,
                    new Font("Arial", 10, FontStyle.Bold),
                    Brushes.Black,
                    x + 12,
                    y + 10
                );

                g.DrawString(
                    nombres[nodo.Key],
                    new Font("Arial", 8),
                    Brushes.Black,
                    x - 30,
                    y + 45
                );
            }

        }

        private async void btnRecorridoBFT_Click(object sender, EventArgs e)
        {
            richResultados.Text = grafo.BFS("A");

            nodosVisitados.Clear();

            mostrarGrafo = true;

            string[] recorrido =
            {
                "A",
                "B",
                "C",
                "D",
                "E",
                "F",
                "G"
            };

            foreach (string nodo in recorrido)
            {
                nodosVisitados.Add(nodo);

                panel1.Invalidate();

                await Task.Delay(1000);
                tablaHash.RegistrarVisita(nodo);
            }


        }

        private async void btnRecorridoDFS_Click(object sender, EventArgs e)
        {
            if (cmbInicio.SelectedItem == null ||
                cmbFin.SelectedItem == null)
            {
                MessageBox.Show("Seleccione inicio y destino");
                return;
            }

            string inicio = cmbInicio.SelectedItem.ToString().Split('-')[0].Trim();

            string destino = cmbFin.SelectedItem.ToString().Split('-')[0].Trim();

            List<string> recorrido =
                grafo.RecorridoDFS(inicio, destino);

            richResultados.Clear();

            richResultados.AppendText(
                "=== RECORRIDO DFS ===\n\n"
            );

            foreach (string nodo in recorrido)
            {
                richResultados.AppendText(
                    "Visitando: " +
                    nombres[nodo] +
                    " (" + nodo + ")\n"
                );
                tablaHash.RegistrarVisita(nodo);
            }

            richResultados.AppendText(
                "\nDESTINO ENCONTRADO"
            );

            nodosVisitados.Clear();

            mostrarGrafo = true;

            foreach (string nodo in recorrido)
            {
                nodosVisitados.Add(nodo);

                panel1.Invalidate();

                await Task.Delay(700);
            }

            

        }
        private bool ObtenerRecorridoDFS(
            string actual,
            string destino,
            HashSet<string> visitados,
            List<string> recorrido)
        {
            visitados.Add(actual);

            recorrido.Add(actual);

            if (actual == destino)
            {
                return true;
            }

            Dictionary<string, List<string>> conexiones =
                new Dictionary<string, List<string>>()
            {
            { "A", new List<string>{ "B", "C" } },
            { "B", new List<string>{ "A", "D", "E" } },
            { "C", new List<string>{ "A", "F" } },
            { "D", new List<string>{ "B", "F" } },
            { "E", new List<string>{ "B", "G" } },
            { "F", new List<string>{ "C", "D", "G" } },
            { "G", new List<string>{ "E", "F" } }
            };

            foreach (string vecino in conexiones[actual])
            {
                if (!visitados.Contains(vecino))
                {
                    bool encontrado = ObtenerRecorridoDFS(
                        vecino,
                        destino,
                        visitados,
                        recorrido
                    );

                    if (encontrado)
                    {
                        return true;
                    }
                }

            }

            return false;
        }

        private void btnTabla_Click(object sender, EventArgs e)
        {
            richResultados.Text =  tablaHash.MostrarEstadisticas() + "\n\n " + tablaHash.EdificioMasVisitado();
        }

        private void btnMin_Click(object sender, EventArgs e)
        {
            richResultados.Text = minHeap.MostrarRutasOrdenadas();
        }
    }
}