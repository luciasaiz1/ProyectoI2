namespace Windows
{
    partial class Simulador
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Label_Info = new System.Windows.Forms.Label();
            this.Label_Conflicto = new System.Windows.Forms.Label();
            this.button_mover = new System.Windows.Forms.Button();
            this.button_auto = new System.Windows.Forms.Button();
            this.reloj = new System.Windows.Forms.Timer(this.components);
            this.button_conflicto = new System.Windows.Forms.Button();
            this.button_datos = new System.Windows.Forms.Button();
            this.button_reset = new System.Windows.Forms.Button();
            this.button_estadoActual = new System.Windows.Forms.Button();
            this.Label_Clue = new System.Windows.Forms.Label();
            this.button_volver = new System.Windows.Forms.Button();
            this.button_deshacer = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox_espacioAereo = new System.Windows.Forms.PictureBox();
            this.button_IDs = new System.Windows.Forms.Button();
            this.button_FL = new System.Windows.Forms.Button();
            this.button_compañias = new System.Windows.Forms.Button();
            this.button_exportarCambios = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_espacioAereo)).BeginInit();
            this.SuspendLayout();
            // 
            // Label_Info
            // 
            this.Label_Info.AutoSize = true;
            this.Label_Info.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.Label_Info.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Label_Info.ForeColor = System.Drawing.Color.White;
            this.Label_Info.Location = new System.Drawing.Point(33, 69);
            this.Label_Info.Name = "Label_Info";
            this.Label_Info.Size = new System.Drawing.Size(46, 18);
            this.Label_Info.TabIndex = 1;
            this.Label_Info.Text = "label1";
            this.Label_Info.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label_Conflicto
            // 
            this.Label_Conflicto.AutoSize = true;
            this.Label_Conflicto.BackColor = System.Drawing.Color.Transparent;
            this.Label_Conflicto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Conflicto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(44)))));
            this.Label_Conflicto.Location = new System.Drawing.Point(29, 26);
            this.Label_Conflicto.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label_Conflicto.Name = "Label_Conflicto";
            this.Label_Conflicto.Size = new System.Drawing.Size(367, 23);
            this.Label_Conflicto.TabIndex = 3;
            this.Label_Conflicto.Text = "Pulsa \"Mover\" o \"Automático\" para empezar";
            // 
            // button_mover
            // 
            this.button_mover.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_mover.Location = new System.Drawing.Point(985, 74);
            this.button_mover.Margin = new System.Windows.Forms.Padding(4);
            this.button_mover.Name = "button_mover";
            this.button_mover.Size = new System.Drawing.Size(267, 49);
            this.button_mover.TabIndex = 4;
            this.button_mover.Text = "Mover";
            this.button_mover.UseVisualStyleBackColor = true;
            this.button_mover.Click += new System.EventHandler(this.button_mover_Click);
            // 
            // button_auto
            // 
            this.button_auto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_auto.Location = new System.Drawing.Point(987, 182);
            this.button_auto.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_auto.Name = "button_auto";
            this.button_auto.Size = new System.Drawing.Size(267, 49);
            this.button_auto.TabIndex = 5;
            this.button_auto.Text = "Automático";
            this.button_auto.UseVisualStyleBackColor = true;
            this.button_auto.Click += new System.EventHandler(this.button_auto_Click);
            // 
            // reloj
            // 
            this.reloj.Tick += new System.EventHandler(this.reloj_Tick);
            // 
            // button_conflicto
            // 
            this.button_conflicto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_conflicto.Location = new System.Drawing.Point(987, 263);
            this.button_conflicto.Margin = new System.Windows.Forms.Padding(4);
            this.button_conflicto.Name = "button_conflicto";
            this.button_conflicto.Size = new System.Drawing.Size(267, 52);
            this.button_conflicto.TabIndex = 6;
            this.button_conflicto.Text = "Resolución de conflictos";
            this.button_conflicto.UseVisualStyleBackColor = true;
            this.button_conflicto.Click += new System.EventHandler(this.button_conflicto_Click);
            // 
            // button_datos
            // 
            this.button_datos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_datos.Location = new System.Drawing.Point(986, 321);
            this.button_datos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_datos.Name = "button_datos";
            this.button_datos.Size = new System.Drawing.Size(267, 49);
            this.button_datos.TabIndex = 7;
            this.button_datos.Text = "Datos de los vuelos";
            this.button_datos.UseVisualStyleBackColor = true;
            this.button_datos.Click += new System.EventHandler(this.button_datos_Click);
            // 
            // button_reset
            // 
            this.button_reset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_reset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.button_reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_reset.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button_reset.Location = new System.Drawing.Point(985, 697);
            this.button_reset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_reset.Name = "button_reset";
            this.button_reset.Size = new System.Drawing.Size(267, 49);
            this.button_reset.TabIndex = 8;
            this.button_reset.Text = "Reset";
            this.button_reset.UseVisualStyleBackColor = false;
            this.button_reset.Click += new System.EventHandler(this.button_reset_Click);
            // 
            // button_estadoActual
            // 
            this.button_estadoActual.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_estadoActual.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.button_estadoActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_estadoActual.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button_estadoActual.Location = new System.Drawing.Point(987, 631);
            this.button_estadoActual.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_estadoActual.Name = "button_estadoActual";
            this.button_estadoActual.Size = new System.Drawing.Size(267, 49);
            this.button_estadoActual.TabIndex = 9;
            this.button_estadoActual.Text = "Guardar estado actual";
            this.button_estadoActual.UseVisualStyleBackColor = false;
            this.button_estadoActual.Click += new System.EventHandler(this.button_estadoActual_Click);
            // 
            // Label_Clue
            // 
            this.Label_Clue.AllowDrop = true;
            this.Label_Clue.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.Label_Clue.AutoSize = true;
            this.Label_Clue.BackColor = System.Drawing.Color.Transparent;
            this.Label_Clue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Clue.ForeColor = System.Drawing.Color.Black;
            this.Label_Clue.Location = new System.Drawing.Point(981, 518);
            this.Label_Clue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label_Clue.Name = "Label_Clue";
            this.Label_Clue.Size = new System.Drawing.Size(271, 20);
            this.Label_Clue.TabIndex = 10;
            this.Label_Clue.Text = "Cambiar las velocidades de los aviones:";
            this.Label_Clue.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // button_volver
            // 
            this.button_volver.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_volver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.button_volver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_volver.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button_volver.Location = new System.Drawing.Point(985, 767);
            this.button_volver.Margin = new System.Windows.Forms.Padding(4);
            this.button_volver.Name = "button_volver";
            this.button_volver.Size = new System.Drawing.Size(267, 53);
            this.button_volver.TabIndex = 11;
            this.button_volver.Text = "Volver al menú";
            this.button_volver.UseVisualStyleBackColor = false;
            this.button_volver.Click += new System.EventHandler(this.button_volver_Click);
            // 
            // button_deshacer
            // 
            this.button_deshacer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_deshacer.Location = new System.Drawing.Point(987, 129);
            this.button_deshacer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_deshacer.Name = "button_deshacer";
            this.button_deshacer.Size = new System.Drawing.Size(267, 49);
            this.button_deshacer.TabIndex = 12;
            this.button_deshacer.Text = "Deshacer";
            this.button_deshacer.UseVisualStyleBackColor = true;
            this.button_deshacer.Click += new System.EventHandler(this.button_deshacer_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(983, 549);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 16);
            this.label1.TabIndex = 13;
            this.label1.Text = "• Haz click sobre un avión ";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(983, 565);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(180, 16);
            this.label2.TabIndex = 14;
            this.label2.Text = "• Escribe la nueva velocidad";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(983, 581);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(177, 16);
            this.label3.TabIndex = 15;
            this.label3.Text = "• Haz click al botón \"Aplicar\"";
            // 
            // pictureBox_espacioAereo
            // 
            this.pictureBox_espacioAereo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox_espacioAereo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(44)))));
            this.pictureBox_espacioAereo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_espacioAereo.Location = new System.Drawing.Point(27, 74);
            this.pictureBox_espacioAereo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox_espacioAereo.Name = "pictureBox_espacioAereo";
            this.pictureBox_espacioAereo.Size = new System.Drawing.Size(931, 745);
            this.pictureBox_espacioAereo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_espacioAereo.TabIndex = 0;
            this.pictureBox_espacioAereo.TabStop = false;
            // 
            // button_IDs
            // 
            this.button_IDs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button_IDs.Location = new System.Drawing.Point(27, 828);
            this.button_IDs.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_IDs.Name = "button_IDs";
            this.button_IDs.Size = new System.Drawing.Size(149, 36);
            this.button_IDs.TabIndex = 16;
            this.button_IDs.Text = "Mostrar IDs";
            this.button_IDs.UseVisualStyleBackColor = true;
            this.button_IDs.Click += new System.EventHandler(this.button_IDs_Click);
            // 
            // button_FL
            // 
            this.button_FL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button_FL.Location = new System.Drawing.Point(182, 828);
            this.button_FL.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_FL.Name = "button_FL";
            this.button_FL.Size = new System.Drawing.Size(149, 36);
            this.button_FL.TabIndex = 19;
            this.button_FL.Text = "Mostrar FL";
            this.button_FL.UseVisualStyleBackColor = true;
            this.button_FL.Click += new System.EventHandler(this.button_FL_Click);
            // 
            // button_compañias
            // 
            this.button_compañias.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_compañias.Location = new System.Drawing.Point(987, 374);
            this.button_compañias.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_compañias.Name = "button_compañias";
            this.button_compañias.Size = new System.Drawing.Size(267, 49);
            this.button_compañias.TabIndex = 17;
            this.button_compañias.Text = "Datos de las compañías";
            this.button_compañias.UseVisualStyleBackColor = true;
            this.button_compañias.Click += new System.EventHandler(this.button_compañias_Click);
            // 
            // button_exportarCambios
            // 
            this.button_exportarCambios.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_exportarCambios.Location = new System.Drawing.Point(987, 448);
            this.button_exportarCambios.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_exportarCambios.Name = "button_exportarCambios";
            this.button_exportarCambios.Size = new System.Drawing.Size(267, 49);
            this.button_exportarCambios.TabIndex = 18;
            this.button_exportarCambios.Text = "Exportar cambios velocidad";
            this.button_exportarCambios.UseVisualStyleBackColor = true;
            this.button_exportarCambios.Click += new System.EventHandler(this.button_exportarCambios_Click);
            // 
            // Simulador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1284, 875);
            this.Controls.Add(this.button_exportarCambios);
            this.Controls.Add(this.button_compañias);
            this.Controls.Add(this.button_IDs);
            this.Controls.Add(this.button_FL);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_deshacer);
            this.Controls.Add(this.button_volver);
            this.Controls.Add(this.Label_Clue);
            this.Controls.Add(this.button_estadoActual);
            this.Controls.Add(this.button_reset);
            this.Controls.Add(this.button_datos);
            this.Controls.Add(this.button_conflicto);
            this.Controls.Add(this.button_auto);
            this.Controls.Add(this.button_mover);
            this.Controls.Add(this.Label_Conflicto);
            this.Controls.Add(this.Label_Info);
            this.Controls.Add(this.pictureBox_espacioAereo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Simulador";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Simulador_Paint);
            this.Resize += new System.EventHandler(this.Simulador_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_espacioAereo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox_espacioAereo;
        private System.Windows.Forms.Label Label_Info;
        private System.Windows.Forms.Label Label_Conflicto;
        private System.Windows.Forms.Button button_mover;
        private System.Windows.Forms.Button button_auto;
        private System.Windows.Forms.Timer reloj;
        private System.Windows.Forms.Button button_conflicto;
        private System.Windows.Forms.Button button_datos;
        private System.Windows.Forms.Button button_reset;
        private System.Windows.Forms.Button button_estadoActual;
        private System.Windows.Forms.Label Label_Clue;
        private System.Windows.Forms.Button button_volver;
        private System.Windows.Forms.Button button_deshacer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button_IDs;
        private System.Windows.Forms.Button button_FL;
        private System.Windows.Forms.Button button_compañias;
        private System.Windows.Forms.Button button_exportarCambios;
    }
}