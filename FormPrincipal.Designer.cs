namespace PASO_PEATONAL
{
    partial class FormPrincipal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            
            // Paneles de Áreas Verdes (4)
            this.pan_verde_sup_izq = new System.Windows.Forms.Panel();
            this.pan_verde_sup_der = new System.Windows.Forms.Panel();
            this.pan_verde_inf_izq = new System.Windows.Forms.Panel();
            this.pan_verde_inf_der = new System.Windows.Forms.Panel();

            // Paneles de Aceras (4)
            this.pan_acera_sup = new System.Windows.Forms.Panel();
            this.pan_acera_inf = new System.Windows.Forms.Panel();
            this.pan_acera_izq = new System.Windows.Forms.Panel();
            this.pan_acera_der = new System.Windows.Forms.Panel();

            // Paneles de Líneas de Carretera (2)
            this.pan_linea_amarilla_horiz = new System.Windows.Forms.Panel();
            this.pan_linea_amarilla_vert = new System.Windows.Forms.Panel();

            // Paneles de Paso Peatonal (Zebra) (6)
            this.pan_cebra_1 = new System.Windows.Forms.Panel();
            this.pan_cebra_2 = new System.Windows.Forms.Panel();
            this.pan_cebra_3 = new System.Windows.Forms.Panel();
            this.pan_cebra_4 = new System.Windows.Forms.Panel();
            this.pan_cebra_5 = new System.Windows.Forms.Panel();
            this.pan_cebra_6 = new System.Windows.Forms.Panel();

            // PictureBoxes (4)
            this.pic_carro = new System.Windows.Forms.PictureBox();
            this.pic_bus = new System.Windows.Forms.PictureBox();
            this.pic_persona = new System.Windows.Forms.PictureBox();
            this.pic_accidente = new System.Windows.Forms.PictureBox();

            // Labels para Contadores (2)
            this.lb_carro = new System.Windows.Forms.Label();
            this.lb_bus = new System.Windows.Forms.Label();

            // Botón de Inicio
            this.btnIniciar = new System.Windows.Forms.Button();

            // Timers (3)
            this.timer_carro = new System.Windows.Forms.Timer(this.components);
            this.timer_bus = new System.Windows.Forms.Timer(this.components);
            this.timer_persona = new System.Windows.Forms.Timer(this.components);

            // Adornos del Panel de Control (Etiquetas decorativas)
            this.lbl_carro_titulo = new System.Windows.Forms.Label();
            this.lbl_bus_titulo = new System.Windows.Forms.Label();
            this.lbl_panel_titulo = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.pic_carro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_bus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_persona)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_accidente)).BeginInit();
            this.SuspendLayout();

            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(50, 50, 50); // Carretera gris oscuro (sin casts unbalanced)
            this.ClientSize = new System.Drawing.Size(834, 611); // Tamaño cliente neto
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SIMULACIÓN PASO PEATONAL";
            this.Load += new System.EventHandler(this.FormPrincipal_Load);

            // 
            // pan_verde_sup_izq
            // 
            this.pan_verde_sup_izq.BackColor = System.Drawing.Color.FromArgb(34, 120, 34);
            this.pan_verde_sup_izq.Controls.Add(this.lbl_panel_titulo);
            this.pan_verde_sup_izq.Controls.Add(this.lbl_carro_titulo);
            this.pan_verde_sup_izq.Controls.Add(this.lb_carro);
            this.pan_verde_sup_izq.Controls.Add(this.lbl_bus_titulo);
            this.pan_verde_sup_izq.Controls.Add(this.lb_bus);
            this.pan_verde_sup_izq.Controls.Add(this.btnIniciar);
            this.pan_verde_sup_izq.Location = new System.Drawing.Point(0, 0);
            this.pan_verde_sup_izq.Size = new System.Drawing.Size(340, 210);
            this.pan_verde_sup_izq.TabIndex = 0;

            // 
            // pan_verde_sup_der
            // 
            this.pan_verde_sup_der.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.pan_verde_sup_der.Location = new System.Drawing.Point(510, 0);
            this.pan_verde_sup_der.Size = new System.Drawing.Size(340, 210);
            this.pan_verde_sup_der.TabIndex = 1;

            // 
            // pan_verde_inf_izq
            // 
            this.pan_verde_inf_izq.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.pan_verde_inf_izq.Location = new System.Drawing.Point(0, 380);
            this.pan_verde_inf_izq.Size = new System.Drawing.Size(340, 270);
            this.pan_verde_inf_izq.TabIndex = 2;

            // 
            // pan_verde_inf_der
            // 
            this.pan_verde_inf_der.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.pan_verde_inf_der.Location = new System.Drawing.Point(510, 380);
            this.pan_verde_inf_der.Size = new System.Drawing.Size(340, 270);
            this.pan_verde_inf_der.TabIndex = 3;

            // 
            // pan_acera_sup
            // 
            this.pan_acera_sup.BackColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.pan_acera_sup.Location = new System.Drawing.Point(0, 210);
            this.pan_acera_sup.Size = new System.Drawing.Size(850, 10);
            this.pan_acera_sup.TabIndex = 4;

            // 
            // pan_acera_inf
            // 
            this.pan_acera_inf.BackColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.pan_acera_inf.Location = new System.Drawing.Point(0, 370);
            this.pan_acera_inf.Size = new System.Drawing.Size(850, 10);
            this.pan_acera_inf.TabIndex = 5;

            // 
            // pan_acera_izq
            // 
            this.pan_acera_izq.BackColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.pan_acera_izq.Location = new System.Drawing.Point(340, 0);
            this.pan_acera_izq.Size = new System.Drawing.Size(10, 650);
            this.pan_acera_izq.TabIndex = 6;

            // 
            // pan_acera_der
            // 
            this.pan_acera_der.BackColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.pan_acera_der.Location = new System.Drawing.Point(500, 0);
            this.pan_acera_der.Size = new System.Drawing.Size(10, 650);
            this.pan_acera_der.TabIndex = 7;

            // 
            // pan_linea_amarilla_horiz
            // 
            this.pan_linea_amarilla_horiz.BackColor = System.Drawing.Color.Yellow;
            this.pan_linea_amarilla_horiz.Location = new System.Drawing.Point(0, 293);
            this.pan_linea_amarilla_horiz.Size = new System.Drawing.Size(850, 4);
            this.pan_linea_amarilla_horiz.TabIndex = 8;

            // 
            // pan_linea_amarilla_vert
            // 
            this.pan_linea_amarilla_vert.BackColor = System.Drawing.Color.Yellow;
            this.pan_linea_amarilla_vert.Location = new System.Drawing.Point(423, 0);
            this.pan_linea_amarilla_vert.Size = new System.Drawing.Size(4, 650);
            this.pan_linea_amarilla_vert.TabIndex = 9;

            // 
            // pan_cebra_1
            // 
            this.pan_cebra_1.BackColor = System.Drawing.Color.White;
            this.pan_cebra_1.Location = new System.Drawing.Point(360, 235);
            this.pan_cebra_1.Size = new System.Drawing.Size(55, 10);
            this.pan_cebra_1.TabIndex = 10;

            // 
            // pan_cebra_2
            // 
            this.pan_cebra_2.BackColor = System.Drawing.Color.White;
            this.pan_cebra_2.Location = new System.Drawing.Point(360, 260);
            this.pan_cebra_2.Size = new System.Drawing.Size(55, 10);
            this.pan_cebra_2.TabIndex = 11;

            // 
            // pan_cebra_3
            // 
            this.pan_cebra_3.BackColor = System.Drawing.Color.White;
            this.pan_cebra_3.Location = new System.Drawing.Point(360, 285);
            this.pan_cebra_3.Size = new System.Drawing.Size(55, 10);
            this.pan_cebra_3.TabIndex = 12;

            // 
            // pan_cebra_4
            // 
            this.pan_cebra_4.BackColor = System.Drawing.Color.White;
            this.pan_cebra_4.Location = new System.Drawing.Point(360, 310);
            this.pan_cebra_4.Size = new System.Drawing.Size(55, 10);
            this.pan_cebra_4.TabIndex = 13;

            // 
            // pan_cebra_5
            // 
            this.pan_cebra_5.BackColor = System.Drawing.Color.White;
            this.pan_cebra_5.Location = new System.Drawing.Point(360, 335);
            this.pan_cebra_5.Size = new System.Drawing.Size(55, 10);
            this.pan_cebra_5.TabIndex = 14;

            // 
            // pan_cebra_6
            // 
            this.pan_cebra_6.BackColor = System.Drawing.Color.White;
            this.pan_cebra_6.Location = new System.Drawing.Point(360, 360);
            this.pan_cebra_6.Size = new System.Drawing.Size(55, 10);
            this.pan_cebra_6.TabIndex = 15;

            // 
            // lbl_panel_titulo
            // 
            this.lbl_panel_titulo.AutoSize = true;
            this.lbl_panel_titulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_panel_titulo.ForeColor = System.Drawing.Color.White;
            this.lbl_panel_titulo.Location = new System.Drawing.Point(15, 15);
            this.lbl_panel_titulo.Name = "lbl_panel_titulo";
            this.lbl_panel_titulo.Size = new System.Drawing.Size(188, 21);
            this.lbl_panel_titulo.Text = "CONTROL DE RECORRIDO";

            // 
            // lbl_carro_titulo
            // 
            this.lbl_carro_titulo.AutoSize = true;
            this.lbl_carro_titulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_carro_titulo.ForeColor = System.Drawing.Color.White;
            this.lbl_carro_titulo.Location = new System.Drawing.Point(15, 55);
            this.lbl_carro_titulo.Name = "lbl_carro_titulo";
            this.lbl_carro_titulo.Size = new System.Drawing.Size(123, 19);
            this.lbl_carro_titulo.Text = "Recorrido Carro:";

            // 
            // lb_carro
            // 
            this.lb_carro.AutoSize = true;
            this.lb_carro.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lb_carro.ForeColor = System.Drawing.Color.Yellow;
            this.lb_carro.Location = new System.Drawing.Point(160, 55);
            this.lb_carro.Name = "lb_carro";
            this.lb_carro.Size = new System.Drawing.Size(17, 20);
            this.lb_carro.TabIndex = 16;
            this.lb_carro.Text = "0";

            // 
            // lbl_bus_titulo
            // 
            this.lbl_bus_titulo.AutoSize = true;
            this.lbl_bus_titulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_bus_titulo.ForeColor = System.Drawing.Color.White;
            this.lbl_bus_titulo.Location = new System.Drawing.Point(15, 90);
            this.lbl_bus_titulo.Name = "lbl_bus_titulo";
            this.lbl_bus_titulo.Size = new System.Drawing.Size(109, 19);
            this.lbl_bus_titulo.Text = "Recorrido Bus:";

            // 
            // lb_bus
            // 
            this.lb_bus.AutoSize = true;
            this.lb_bus.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lb_bus.ForeColor = System.Drawing.Color.Yellow;
            this.lb_bus.Location = new System.Drawing.Point(160, 90);
            this.lb_bus.Name = "lb_bus";
            this.lb_bus.Size = new System.Drawing.Size(17, 20);
            this.lb_bus.TabIndex = 17;
            this.lb_bus.Text = "0";

            // 
            // btnIniciar
            // 
            this.btnIniciar.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnIniciar.FlatAppearance.BorderSize = 0;
            this.btnIniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIniciar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnIniciar.ForeColor = System.Drawing.Color.White;
            this.btnIniciar.Location = new System.Drawing.Point(15, 135);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(180, 45);
            this.btnIniciar.TabIndex = 18;
            this.btnIniciar.Text = "INICIAR SIMULACIÓN";
            this.btnIniciar.UseVisualStyleBackColor = false;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);

            // 
            // pic_carro
            // 
            this.pic_carro.BackColor = System.Drawing.Color.Transparent;
            this.pic_carro.Location = new System.Drawing.Point(440, 520);
            this.pic_carro.Size = new System.Drawing.Size(50, 90);
            this.pic_carro.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_carro.TabIndex = 19;
            this.pic_carro.TabStop = false;

            // 
            // pic_bus
            // 
            this.pic_bus.BackColor = System.Drawing.Color.Transparent;
            this.pic_bus.Location = new System.Drawing.Point(10, 305);
            this.pic_bus.Size = new System.Drawing.Size(120, 55);
            this.pic_bus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_bus.TabIndex = 20;
            this.pic_bus.TabStop = false;

            // 
            // pic_persona
            // 
            this.pic_persona.BackColor = System.Drawing.Color.Transparent;
            this.pic_persona.Location = new System.Drawing.Point(372, 150);
            this.pic_persona.Size = new System.Drawing.Size(30, 50);
            this.pic_persona.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_persona.TabIndex = 21;
            this.pic_persona.TabStop = false;

            // 
            // pic_accidente
            // 
            this.pic_accidente.BackColor = System.Drawing.Color.Transparent;
            this.pic_accidente.Location = new System.Drawing.Point(400, 270);
            this.pic_accidente.Size = new System.Drawing.Size(100, 100);
            this.pic_accidente.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_accidente.TabIndex = 22;
            this.pic_accidente.TabStop = false;
            this.pic_accidente.Visible = false;

            // 
            // timer_carro
            // 
            this.timer_carro.Interval = 20;
            this.timer_carro.Tick += new System.EventHandler(this.timer_carro_Tick);

            // 
            // timer_bus
            // 
            this.timer_bus.Interval = 20;
            this.timer_bus.Tick += new System.EventHandler(this.timer_bus_Tick);

            // 
            // timer_persona
            // 
            this.timer_persona.Interval = 30;
            this.timer_persona.Tick += new System.EventHandler(this.timer_persona_Tick);

            // 
            // Agregar controles al formulario
            // 
            this.Controls.Add(this.pic_accidente);
            this.Controls.Add(this.pic_persona);
            this.Controls.Add(this.pic_bus);
            this.Controls.Add(this.pic_carro);
            
            // Zebra crossings (6)
            this.Controls.Add(this.pan_cebra_1);
            this.Controls.Add(this.pan_cebra_2);
            this.Controls.Add(this.pan_cebra_3);
            this.Controls.Add(this.pan_cebra_4);
            this.Controls.Add(this.pan_cebra_5);
            this.Controls.Add(this.pan_cebra_6);

            // Líneas amarillas (2)
            this.Controls.Add(this.pan_linea_amarilla_vert);
            this.Controls.Add(this.pan_linea_amarilla_horiz);

            // Aceras (4)
            this.Controls.Add(this.pan_acera_der);
            this.Controls.Add(this.pan_acera_izq);
            this.Controls.Add(this.pan_acera_inf);
            this.Controls.Add(this.pan_acera_sup);

            // Áreas verdes (4)
            this.Controls.Add(this.pan_verde_sup_izq);
            this.Controls.Add(this.pan_verde_sup_der);
            this.Controls.Add(this.pan_verde_inf_izq);
            this.Controls.Add(this.pan_verde_inf_der);

            ((System.ComponentModel.ISupportInitialize)(this.pic_carro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_bus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_persona)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_accidente)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        // 16 Panels
        private System.Windows.Forms.Panel pan_verde_sup_izq;
        private System.Windows.Forms.Panel pan_verde_sup_der;
        private System.Windows.Forms.Panel pan_verde_inf_izq;
        private System.Windows.Forms.Panel pan_verde_inf_der;
        private System.Windows.Forms.Panel pan_acera_sup;
        private System.Windows.Forms.Panel pan_acera_inf;
        private System.Windows.Forms.Panel pan_acera_izq;
        private System.Windows.Forms.Panel pan_acera_der;
        private System.Windows.Forms.Panel pan_linea_amarilla_horiz;
        private System.Windows.Forms.Panel pan_linea_amarilla_vert;
        private System.Windows.Forms.Panel pan_cebra_1;
        private System.Windows.Forms.Panel pan_cebra_2;
        private System.Windows.Forms.Panel pan_cebra_3;
        private System.Windows.Forms.Panel pan_cebra_4;
        private System.Windows.Forms.Panel pan_cebra_5;
        private System.Windows.Forms.Panel pan_cebra_6;

        // 4 PictureBoxes
        private System.Windows.Forms.PictureBox pic_carro;
        private System.Windows.Forms.PictureBox pic_bus;
        private System.Windows.Forms.PictureBox pic_persona;
        private System.Windows.Forms.PictureBox pic_accidente;

        // 2 Labels
        private System.Windows.Forms.Label lb_carro;
        private System.Windows.Forms.Label lb_bus;

        // 1 Button
        private System.Windows.Forms.Button btnIniciar;

        // 3 Timers
        private System.Windows.Forms.Timer timer_carro;
        private System.Windows.Forms.Timer timer_bus;
        private System.Windows.Forms.Timer timer_persona;

        // Decoraciones del Panel
        private System.Windows.Forms.Label lbl_carro_titulo;
        private System.Windows.Forms.Label lbl_bus_titulo;
        private System.Windows.Forms.Label lbl_panel_titulo;
    }
}
