namespace Desafio3_PED
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnMin = new System.Windows.Forms.Button();
            this.btnRecorridoDFS = new System.Windows.Forms.Button();
            this.btnTabla = new System.Windows.Forms.Button();
            this.btnRecorridoBFT = new System.Windows.Forms.Button();
            this.btnMostrar = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbFin = new System.Windows.Forms.ComboBox();
            this.cmbInicio = new System.Windows.Forms.ComboBox();
            this.richResultados = new System.Windows.Forms.RichTextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(23, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(285, 28);
            this.label1.TabIndex = 2;
            this.label1.Text = "Mapa del Campus Universitario";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(860, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 28);
            this.label2.TabIndex = 3;
            this.label2.Text = "Resultados";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnMin);
            this.groupBox1.Controls.Add(this.btnRecorridoDFS);
            this.groupBox1.Controls.Add(this.btnTabla);
            this.groupBox1.Controls.Add(this.btnRecorridoBFT);
            this.groupBox1.Controls.Add(this.btnMostrar);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBox1.Location = new System.Drawing.Point(23, 604);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(791, 178);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Operaciones";
            // 
            // btnMin
            // 
            this.btnMin.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnMin.Location = new System.Drawing.Point(630, 73);
            this.btnMin.Margin = new System.Windows.Forms.Padding(6);
            this.btnMin.Name = "btnMin";
            this.btnMin.Size = new System.Drawing.Size(141, 48);
            this.btnMin.TabIndex = 9;
            this.btnMin.Text = "Min-Heap";
            this.btnMin.UseVisualStyleBackColor = true;
            this.btnMin.Click += new System.EventHandler(this.btnMin_Click);
            // 
            // btnRecorridoDFS
            // 
            this.btnRecorridoDFS.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnRecorridoDFS.Location = new System.Drawing.Point(324, 73);
            this.btnRecorridoDFS.Margin = new System.Windows.Forms.Padding(6);
            this.btnRecorridoDFS.Name = "btnRecorridoDFS";
            this.btnRecorridoDFS.Size = new System.Drawing.Size(141, 48);
            this.btnRecorridoDFS.TabIndex = 8;
            this.btnRecorridoDFS.Text = "Recorrido DFS";
            this.btnRecorridoDFS.UseVisualStyleBackColor = true;
            this.btnRecorridoDFS.Click += new System.EventHandler(this.btnRecorridoDFS_Click);
            // 
            // btnTabla
            // 
            this.btnTabla.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnTabla.Location = new System.Drawing.Point(477, 73);
            this.btnTabla.Margin = new System.Windows.Forms.Padding(6);
            this.btnTabla.Name = "btnTabla";
            this.btnTabla.Size = new System.Drawing.Size(141, 48);
            this.btnTabla.TabIndex = 7;
            this.btnTabla.Text = "Tablas Hash";
            this.btnTabla.UseVisualStyleBackColor = true;
            this.btnTabla.Click += new System.EventHandler(this.btnTabla_Click);
            // 
            // btnRecorridoBFT
            // 
            this.btnRecorridoBFT.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnRecorridoBFT.Location = new System.Drawing.Point(171, 73);
            this.btnRecorridoBFT.Margin = new System.Windows.Forms.Padding(6);
            this.btnRecorridoBFT.Name = "btnRecorridoBFT";
            this.btnRecorridoBFT.Size = new System.Drawing.Size(141, 48);
            this.btnRecorridoBFT.TabIndex = 6;
            this.btnRecorridoBFT.Text = "Recorrido BFS";
            this.btnRecorridoBFT.UseVisualStyleBackColor = true;
            this.btnRecorridoBFT.Click += new System.EventHandler(this.btnRecorridoBFT_Click);
            // 
            // btnMostrar
            // 
            this.btnMostrar.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnMostrar.Location = new System.Drawing.Point(18, 73);
            this.btnMostrar.Margin = new System.Windows.Forms.Padding(6);
            this.btnMostrar.Name = "btnMostrar";
            this.btnMostrar.Size = new System.Drawing.Size(141, 48);
            this.btnMostrar.TabIndex = 5;
            this.btnMostrar.Text = "Mostrar Grafo";
            this.btnMostrar.UseVisualStyleBackColor = true;
            this.btnMostrar.Click += new System.EventHandler(this.btnMostrar_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.cmbFin);
            this.groupBox2.Controls.Add(this.cmbInicio);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBox2.Location = new System.Drawing.Point(860, 604);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(464, 178);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Selección de destinos(DFS)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(271, 47);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 28);
            this.label4.TabIndex = 14;
            this.label4.Text = "Destino";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(27, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 28);
            this.label3.TabIndex = 13;
            this.label3.Text = "Inicio";
            // 
            // cmbFin
            // 
            this.cmbFin.FormattingEnabled = true;
            this.cmbFin.Location = new System.Drawing.Point(271, 90);
            this.cmbFin.Name = "cmbFin";
            this.cmbFin.Size = new System.Drawing.Size(171, 31);
            this.cmbFin.TabIndex = 8;
            // 
            // cmbInicio
            // 
            this.cmbInicio.FormattingEnabled = true;
            this.cmbInicio.Location = new System.Drawing.Point(27, 90);
            this.cmbInicio.Name = "cmbInicio";
            this.cmbInicio.Size = new System.Drawing.Size(171, 31);
            this.cmbInicio.TabIndex = 7;
            // 
            // richResultados
            // 
            this.richResultados.Location = new System.Drawing.Point(860, 65);
            this.richResultados.Name = "richResultados";
            this.richResultados.Size = new System.Drawing.Size(558, 511);
            this.richResultados.TabIndex = 11;
            this.richResultados.Text = "";
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(23, 76);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(791, 491);
            this.panel1.TabIndex = 12;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1430, 843);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.richResultados);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Sistema de Navegación del Campus Universitario (SNCU)";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Label label1;
        private Label label2;
        private GroupBox groupBox1;
        private Button btnMin;
        private Button btnRecorridoDFS;
        private Button btnTabla;
        private Button btnRecorridoBFT;
        private Button btnMostrar;
        private GroupBox groupBox2;
        private ComboBox cmbFin;
        private ComboBox cmbInicio;
        private GroupBox groupBox3;
        private Label label6;
        private Label label5;
        private ComboBox cmbDestino;
        private ComboBox cmbOrigen;
        private GroupBox groupBox4;
        private Button btnHeap;
        private Button btnDFS;
        private Button btnHash;
        private Button btnBFS;
        private Button btnMotrar;
        private Label label3;
        private Label label4;
        private Panel panelMapa;
        private RichTextBox richResultados;
        private Panel panel1;
    }
}