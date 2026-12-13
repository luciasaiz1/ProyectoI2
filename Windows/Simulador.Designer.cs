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
            this.reloj = new System.Windows.Forms.Timer(this.components);
            this.button_conflicto = new System.Windows.Forms.Button();
            this.button_datos = new System.Windows.Forms.Button();
            this.button_reset = new System.Windows.Forms.Button();
            this.button_estadoActual = new System.Windows.Forms.Button();
            this.Label_Clue = new System.Windows.Forms.Label();
            this.button_volver = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button_IDs = new System.Windows.Forms.Button();
            this.button_FL = new System.Windows.Forms.Button();
            this.button_compañias = new System.Windows.Forms.Button();
            this.button_exportarCambios = new System.Windows.Forms.Button();
            this.tableLayoutPanel_principal = new System.Windows.Forms.TableLayoutPanel();
            this.panel_izquierdo = new System.Windows.Forms.Panel();
            this.tableLayoutPanel_izquierdo = new System.Windows.Forms.TableLayoutPanel();
            this.panel_alertas = new System.Windows.Forms.Panel();
            this.tableLayoutPanel_alertas = new System.Windows.Forms.TableLayoutPanel();
            this.panel_misDatos = new System.Windows.Forms.Panel();
            this.label_datos = new System.Windows.Forms.Label();
            this.label_tituloMisDatos = new System.Windows.Forms.Label();
            this.panel_conflictos = new System.Windows.Forms.Panel();
            this.label_conflictos = new System.Windows.Forms.Label();
            this.label_tituloConflictos = new System.Windows.Forms.Label();
            this.panel_zonas = new System.Windows.Forms.Panel();
            this.label_zonas = new System.Windows.Forms.Label();
            this.label_tituloZonas = new System.Windows.Forms.Label();
            this.dataGridView_vuelos = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.compañíasBDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.radioATCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cambiarParámetrosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.compañíaBDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel_central = new System.Windows.Forms.Panel();
            this.button_cambiarVista = new System.Windows.Forms.Button();
            this.panel_derecho = new System.Windows.Forms.Panel();
            this.button_zonas = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.button_lento = new System.Windows.Forms.Button();
            this.button_rapido = new System.Windows.Forms.Button();
            this.pictureBox_espacioAereo = new System.Windows.Forms.PictureBox();
            this.button_auto = new System.Windows.Forms.Button();
            this.button_mover = new System.Windows.Forms.Button();
            this.button_deshacer = new System.Windows.Forms.Button();
            this.tableLayoutPanel_principal.SuspendLayout();
            this.panel_izquierdo.SuspendLayout();
            this.tableLayoutPanel_izquierdo.SuspendLayout();
            this.panel_alertas.SuspendLayout();
            this.tableLayoutPanel_alertas.SuspendLayout();
            this.panel_misDatos.SuspendLayout();
            this.panel_conflictos.SuspendLayout();
            this.panel_zonas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_vuelos)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.panel_central.SuspendLayout();
            this.panel_derecho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_espacioAereo)).BeginInit();
            this.SuspendLayout();
            // 
            // button_mover
            // 
            this.button_mover.AutoSize = true;
            this.button_mover.BackColor = System.Drawing.Color.Transparent;
            this.button_mover.BackgroundImage = global::Windows.Properties.Resources.mover;
            this.button_mover.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button_mover.FlatAppearance.BorderSize = 0;
            this.button_mover.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_mover.Location = new System.Drawing.Point(71, 25);
            this.button_mover.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_mover.Name = "button_mover";
            this.button_mover.Size = new System.Drawing.Size(53, 33);
            this.button_mover.TabIndex = 4;
            this.button_mover.UseVisualStyleBackColor = false;
            this.button_mover.Click += new System.EventHandler(this.button_mover_Click);
            // 
            // button_auto
            // 
            this.button_auto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_auto.AutoSize = true;
            this.button_auto.BackColor = System.Drawing.Color.Transparent;
            this.button_auto.BackgroundImage = global::Windows.Properties.Resources.play;
            this.button_auto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button_auto.FlatAppearance.BorderSize = 0;
            this.button_auto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_auto.Location = new System.Drawing.Point(670, 25);
            this.button_auto.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_auto.Name = "button_auto";
            this.button_auto.Size = new System.Drawing.Size(28, 33);
            this.button_auto.TabIndex = 5;
            this.button_auto.UseVisualStyleBackColor = false;
            this.button_auto.Click += new System.EventHandler(this.button_auto_Click);
            // 
            // reloj
            // 
            this.reloj.Tick += new System.EventHandler(this.reloj_Tick);
            // 
            // button_conflicto
            // 
            this.button_conflicto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_conflicto.Location = new System.Drawing.Point(42, 81);
            this.button_conflicto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_conflicto.Name = "button_conflicto";
            this.button_conflicto.Size = new System.Drawing.Size(309, 52);
            this.button_conflicto.TabIndex = 6;
            this.button_conflicto.Text = "Resolución de conflictos";
            this.button_conflicto.UseVisualStyleBackColor = true;
            this.button_conflicto.Click += new System.EventHandler(this.button_conflicto_Click);
            // 
            // button_datos
            // 
            this.button_datos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_datos.Location = new System.Drawing.Point(42, 139);
            this.button_datos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_datos.Name = "button_datos";
            this.button_datos.Size = new System.Drawing.Size(309, 49);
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
            this.button_reset.Location = new System.Drawing.Point(42, 652);
            this.button_reset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_reset.Name = "button_reset";
            this.button_reset.Size = new System.Drawing.Size(309, 49);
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
            this.button_estadoActual.Location = new System.Drawing.Point(42, 705);
            this.button_estadoActual.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_estadoActual.Name = "button_estadoActual";
            this.button_estadoActual.Size = new System.Drawing.Size(309, 49);
            this.button_estadoActual.TabIndex = 9;
            this.button_estadoActual.Text = "Guardar estado actual";
            this.button_estadoActual.UseVisualStyleBackColor = false;
            this.button_estadoActual.Click += new System.EventHandler(this.button_estadoActual_Click);
            // 
            // Label_Clue
            // 
            this.Label_Clue.AllowDrop = true;
            this.Label_Clue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Label_Clue.BackColor = System.Drawing.Color.Transparent;
            this.Label_Clue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Clue.ForeColor = System.Drawing.Color.Black;
            this.Label_Clue.Location = new System.Drawing.Point(43, 265);
            this.Label_Clue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label_Clue.Name = "Label_Clue";
            this.Label_Clue.Size = new System.Drawing.Size(338, 20);
            this.Label_Clue.TabIndex = 10;
            this.Label_Clue.Text = "Cambiar velocidades y flight levels:";
            this.Label_Clue.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // button_volver
            // 
            this.button_volver.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_volver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.button_volver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_volver.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button_volver.Location = new System.Drawing.Point(42, 775);
            this.button_volver.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_volver.Name = "button_volver";
            this.button_volver.Size = new System.Drawing.Size(309, 53);
            this.button_volver.TabIndex = 11;
            this.button_volver.Text = "Volver al menú";
            this.button_volver.UseVisualStyleBackColor = false;
            this.button_volver.Click += new System.EventHandler(this.button_volver_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(59, 294);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(250, 16);
            this.label1.TabIndex = 13;
            this.label1.Text = "• Haz click sobre un avión ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(59, 310);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(282, 16);
            this.label2.TabIndex = 14;
            this.label2.Text = "• Escribe los nuevos valores";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(59, 326);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(218, 16);
            this.label3.TabIndex = 15;
            this.label3.Text = "• Haz click al botón \"Aplicar\"";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button_IDs
            // 
            this.button_IDs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button_IDs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.button_IDs.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_IDs.Location = new System.Drawing.Point(16, 802);
            this.button_IDs.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_IDs.Name = "button_IDs";
            this.button_IDs.Size = new System.Drawing.Size(149, 36);
            this.button_IDs.TabIndex = 16;
            this.button_IDs.Text = "Mostrar IDs";
            this.button_IDs.UseVisualStyleBackColor = false;
            this.button_IDs.Click += new System.EventHandler(this.button_IDs_Click);
            // 
            // button_FL
            // 
            this.button_FL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button_FL.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.button_FL.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_FL.Location = new System.Drawing.Point(171, 802);
            this.button_FL.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_FL.Name = "button_FL";
            this.button_FL.Size = new System.Drawing.Size(149, 36);
            this.button_FL.TabIndex = 19;
            this.button_FL.Text = "Mostrar FL";
            this.button_FL.UseVisualStyleBackColor = false;
            this.button_FL.Click += new System.EventHandler(this.button_FL_Click);
            // 
            // button_compañias
            // 
            this.button_compañias.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_compañias.Location = new System.Drawing.Point(42, 193);
            this.button_compañias.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_compañias.Name = "button_compañias";
            this.button_compañias.Size = new System.Drawing.Size(309, 49);
            this.button_compañias.TabIndex = 17;
            this.button_compañias.Text = "Datos de las compañías";
            this.button_compañias.UseVisualStyleBackColor = true;
            this.button_compañias.Click += new System.EventHandler(this.button_compañias_Click);
            // 
            // button_exportarCambios
            // 
            this.button_exportarCambios.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_exportarCambios.Location = new System.Drawing.Point(42, 367);
            this.button_exportarCambios.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_exportarCambios.Name = "button_exportarCambios";
            this.button_exportarCambios.Size = new System.Drawing.Size(309, 49);
            this.button_exportarCambios.TabIndex = 18;
            this.button_exportarCambios.Text = "Exportar cambios velocidad por conflicto";
            this.button_exportarCambios.UseVisualStyleBackColor = true;
            this.button_exportarCambios.Click += new System.EventHandler(this.button_exportarCambios_Click);
            // 
            // tableLayoutPanel_principal
            // 
            this.tableLayoutPanel_principal.ColumnCount = 3;
            this.tableLayoutPanel_principal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 400F));
            this.tableLayoutPanel_principal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_principal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 400F));
            this.tableLayoutPanel_principal.Controls.Add(this.panel_izquierdo, 0, 0);
            this.tableLayoutPanel_principal.Controls.Add(this.panel_central, 1, 0);
            this.tableLayoutPanel_principal.Controls.Add(this.panel_derecho, 2, 0);
            this.tableLayoutPanel_principal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_principal.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel_principal.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel_principal.Name = "tableLayoutPanel_principal";
            this.tableLayoutPanel_principal.RowCount = 1;
            this.tableLayoutPanel_principal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_principal.Size = new System.Drawing.Size(1581, 853);
            this.tableLayoutPanel_principal.TabIndex = 20;
            // 
            // panel_izquierdo
            // 
            this.panel_izquierdo.Controls.Add(this.tableLayoutPanel_izquierdo);
            this.panel_izquierdo.Controls.Add(this.menuStrip1);
            this.panel_izquierdo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_izquierdo.Location = new System.Drawing.Point(3, 2);
            this.panel_izquierdo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel_izquierdo.Name = "panel_izquierdo";
            this.panel_izquierdo.Size = new System.Drawing.Size(394, 849);
            this.panel_izquierdo.TabIndex = 0;
            // 
            // tableLayoutPanel_izquierdo
            // 
            this.tableLayoutPanel_izquierdo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.tableLayoutPanel_izquierdo.ColumnCount = 1;
            this.tableLayoutPanel_izquierdo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_izquierdo.Controls.Add(this.panel_alertas, 0, 1);
            this.tableLayoutPanel_izquierdo.Controls.Add(this.dataGridView_vuelos, 0, 0);
            this.tableLayoutPanel_izquierdo.Location = new System.Drawing.Point(21, 71);
            this.tableLayoutPanel_izquierdo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel_izquierdo.Name = "tableLayoutPanel_izquierdo";
            this.tableLayoutPanel_izquierdo.RowCount = 2;
            this.tableLayoutPanel_izquierdo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel_izquierdo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel_izquierdo.Size = new System.Drawing.Size(373, 728);
            this.tableLayoutPanel_izquierdo.TabIndex = 0;
            // 
            // panel_alertas
            // 
            this.panel_alertas.Controls.Add(this.tableLayoutPanel_alertas);
            this.panel_alertas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_alertas.Location = new System.Drawing.Point(3, 438);
            this.panel_alertas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel_alertas.Name = "panel_alertas";
            this.panel_alertas.Size = new System.Drawing.Size(367, 288);
            this.panel_alertas.TabIndex = 1;
            // 
            // tableLayoutPanel_alertas
            // 
            this.tableLayoutPanel_alertas.ColumnCount = 1;
            this.tableLayoutPanel_alertas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_alertas.Controls.Add(this.panel_misDatos, 0, 0);
            this.tableLayoutPanel_alertas.Controls.Add(this.panel_conflictos, 0, 1);
            this.tableLayoutPanel_alertas.Controls.Add(this.panel_zonas, 0, 2);
            this.tableLayoutPanel_alertas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_alertas.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel_alertas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel_alertas.Name = "tableLayoutPanel_alertas";
            this.tableLayoutPanel_alertas.RowCount = 3;
            this.tableLayoutPanel_alertas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 24.27184F));
            this.tableLayoutPanel_alertas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 43.68932F));
            this.tableLayoutPanel_alertas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 32.03883F));
            this.tableLayoutPanel_alertas.Size = new System.Drawing.Size(367, 288);
            this.tableLayoutPanel_alertas.TabIndex = 0;
            // 
            // panel_misDatos
            // 
            this.panel_misDatos.Controls.Add(this.label_datos);
            this.panel_misDatos.Controls.Add(this.label_tituloMisDatos);
            this.panel_misDatos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_misDatos.Location = new System.Drawing.Point(3, 2);
            this.panel_misDatos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel_misDatos.Name = "panel_misDatos";
            this.panel_misDatos.Size = new System.Drawing.Size(361, 65);
            this.panel_misDatos.TabIndex = 0;
            // 
            // label_datos
            // 
            this.label_datos.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.label_datos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_datos.Location = new System.Drawing.Point(0, 16);
            this.label_datos.Name = "label_datos";
            this.label_datos.Size = new System.Drawing.Size(361, 49);
            this.label_datos.TabIndex = 1;
            this.label_datos.Text = "label4";
            // 
            // label_tituloMisDatos
            // 
            this.label_tituloMisDatos.AutoSize = true;
            this.label_tituloMisDatos.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_tituloMisDatos.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_tituloMisDatos.Location = new System.Drawing.Point(0, 0);
            this.label_tituloMisDatos.Name = "label_tituloMisDatos";
            this.label_tituloMisDatos.Size = new System.Drawing.Size(89, 16);
            this.label_tituloMisDatos.TabIndex = 0;
            this.label_tituloMisDatos.Text = "MIS DATOS";
            // 
            // panel_conflictos
            // 
            this.panel_conflictos.Controls.Add(this.label_conflictos);
            this.panel_conflictos.Controls.Add(this.label_tituloConflictos);
            this.panel_conflictos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_conflictos.Location = new System.Drawing.Point(3, 71);
            this.panel_conflictos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel_conflictos.Name = "panel_conflictos";
            this.panel_conflictos.Size = new System.Drawing.Size(361, 121);
            this.panel_conflictos.TabIndex = 1;
            // 
            // label_conflictos
            // 
            this.label_conflictos.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.label_conflictos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_conflictos.Location = new System.Drawing.Point(0, 16);
            this.label_conflictos.Name = "label_conflictos";
            this.label_conflictos.Size = new System.Drawing.Size(361, 105);
            this.label_conflictos.TabIndex = 1;
            this.label_conflictos.Text = "No hay conflictos";
            // 
            // label_tituloConflictos
            // 
            this.label_tituloConflictos.AutoSize = true;
            this.label_tituloConflictos.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_tituloConflictos.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_tituloConflictos.Location = new System.Drawing.Point(0, 0);
            this.label_tituloConflictos.Name = "label_tituloConflictos";
            this.label_tituloConflictos.Size = new System.Drawing.Size(101, 16);
            this.label_tituloConflictos.TabIndex = 0;
            this.label_tituloConflictos.Text = "CONFLICTOS";
            // 
            // panel_zonas
            // 
            this.panel_zonas.Controls.Add(this.label_zonas);
            this.panel_zonas.Controls.Add(this.label_tituloZonas);
            this.panel_zonas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_zonas.Location = new System.Drawing.Point(3, 196);
            this.panel_zonas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel_zonas.Name = "panel_zonas";
            this.panel_zonas.Size = new System.Drawing.Size(361, 90);
            this.panel_zonas.TabIndex = 2;
            // 
            // label_zonas
            // 
            this.label_zonas.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.label_zonas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_zonas.Location = new System.Drawing.Point(0, 16);
            this.label_zonas.Name = "label_zonas";
            this.label_zonas.Size = new System.Drawing.Size(361, 74);
            this.label_zonas.TabIndex = 1;
            this.label_zonas.Text = "label6";
            // 
            // label_tituloZonas
            // 
            this.label_tituloZonas.AutoSize = true;
            this.label_tituloZonas.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_tituloZonas.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_tituloZonas.Location = new System.Drawing.Point(0, 0);
            this.label_tituloZonas.Name = "label_tituloZonas";
            this.label_tituloZonas.Size = new System.Drawing.Size(175, 16);
            this.label_tituloZonas.TabIndex = 0;
            this.label_tituloZonas.Text = "ZONAS RESTRINGIDAS";
            // 
            // dataGridView_vuelos
            // 
            this.dataGridView_vuelos.AllowUserToAddRows = false;
            this.dataGridView_vuelos.AllowUserToDeleteRows = false;
            this.dataGridView_vuelos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_vuelos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.dataGridView_vuelos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_vuelos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_vuelos.Location = new System.Drawing.Point(3, 2);
            this.dataGridView_vuelos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView_vuelos.Name = "dataGridView_vuelos";
            this.dataGridView_vuelos.ReadOnly = true;
            this.dataGridView_vuelos.RowHeadersVisible = false;
            this.dataGridView_vuelos.RowHeadersWidth = 51;
            this.dataGridView_vuelos.RowTemplate.Height = 24;
            this.dataGridView_vuelos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_vuelos.Size = new System.Drawing.Size(367, 432);
            this.dataGridView_vuelos.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Transparent;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.compañíasBDToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(394, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // compañíasBDToolStripMenuItem
            // 
            this.compañíasBDToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.compañíasBDToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.radioATCToolStripMenuItem,
            this.cambiarParámetrosToolStripMenuItem,
            this.compañíaBDToolStripMenuItem});
            this.compañíasBDToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.compañíasBDToolStripMenuItem.Name = "compañíasBDToolStripMenuItem";
            this.compañíasBDToolStripMenuItem.Size = new System.Drawing.Size(85, 24);
            this.compañíasBDToolStripMenuItem.Text = "Opciones";
            // 
            // radioATCToolStripMenuItem
            // 
            this.radioATCToolStripMenuItem.Name = "radioATCToolStripMenuItem";
            this.radioATCToolStripMenuItem.Size = new System.Drawing.Size(255, 26);
            this.radioATCToolStripMenuItem.Text = "Radio ATC";
            this.radioATCToolStripMenuItem.Click += new System.EventHandler(this.radioATCToolStripMenuItem_Click);
            // 
            // cambiarParámetrosToolStripMenuItem
            // 
            this.cambiarParámetrosToolStripMenuItem.Name = "cambiarParámetrosToolStripMenuItem";
            this.cambiarParámetrosToolStripMenuItem.Size = new System.Drawing.Size(255, 26);
            this.cambiarParámetrosToolStripMenuItem.Text = "Cambiar parámetros";
            this.cambiarParámetrosToolStripMenuItem.Click += new System.EventHandler(this.cambiarParámetrosToolStripMenuItem_Click);
            // 
            // compañíaBDToolStripMenuItem
            // 
            this.compañíaBDToolStripMenuItem.Name = "compañíaBDToolStripMenuItem";
            this.compañíaBDToolStripMenuItem.Size = new System.Drawing.Size(255, 26);
            this.compañíaBDToolStripMenuItem.Text = "Gestionar compañías BD";
            this.compañíaBDToolStripMenuItem.Click += new System.EventHandler(this.compañíaBDToolStripMenuItem_Click);
            // 
            // panel_central
            // 
            this.panel_central.Controls.Add(this.button_cambiarVista);
            this.panel_central.Controls.Add(this.button_lento);
            this.panel_central.Controls.Add(this.button_rapido);
            this.panel_central.Controls.Add(this.pictureBox_espacioAereo);
            this.panel_central.Controls.Add(this.button_IDs);
            this.panel_central.Controls.Add(this.button_FL);
            this.panel_central.Controls.Add(this.button_auto);
            this.panel_central.Controls.Add(this.button_mover);
            this.panel_central.Controls.Add(this.button_deshacer);
            this.panel_central.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_central.Location = new System.Drawing.Point(403, 2);
            this.panel_central.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel_central.Name = "panel_central";
            this.panel_central.Size = new System.Drawing.Size(775, 849);
            this.panel_central.TabIndex = 1;
            // 
            // button_cambiarVista
            // 
            this.button_cambiarVista.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_cambiarVista.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.button_cambiarVista.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_cambiarVista.Location = new System.Drawing.Point(609, 803);
            this.button_cambiarVista.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_cambiarVista.Name = "button_cambiarVista";
            this.button_cambiarVista.Size = new System.Drawing.Size(149, 36);
            this.button_cambiarVista.TabIndex = 23;
            this.button_cambiarVista.Text = "Cambiar Vista";
            this.button_cambiarVista.UseVisualStyleBackColor = false;
            this.button_cambiarVista.Click += new System.EventHandler(this.button_cambiarVista_Click);
            // 
            // button_lento
            // 
            this.button_lento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_lento.AutoSize = true;
            this.button_lento.BackColor = System.Drawing.Color.Transparent;
            this.button_lento.BackgroundImage = global::Windows.Properties.Resources.lento;
            this.button_lento.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button_lento.FlatAppearance.BorderSize = 0;
            this.button_lento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_lento.Location = new System.Drawing.Point(604, 25);
            this.button_lento.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_lento.Name = "button_lento";
            this.button_lento.Size = new System.Drawing.Size(41, 33);
            this.button_lento.TabIndex = 21;
            this.button_lento.UseVisualStyleBackColor = false;
            this.button_lento.Click += new System.EventHandler(this.button_lento_Click);
            // 
            // button_rapido
            // 
            this.button_rapido.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_rapido.AutoSize = true;
            this.button_rapido.BackColor = System.Drawing.Color.Transparent;
            this.button_rapido.BackgroundImage = global::Windows.Properties.Resources.rápido;
            this.button_rapido.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button_rapido.FlatAppearance.BorderSize = 0;
            this.button_rapido.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_rapido.Location = new System.Drawing.Point(716, 25);
            this.button_rapido.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_rapido.Name = "button_rapido";
            this.button_rapido.Size = new System.Drawing.Size(41, 33);
            this.button_rapido.TabIndex = 20;
            this.button_rapido.UseVisualStyleBackColor = false;
            this.button_rapido.Click += new System.EventHandler(this.button_rapido_Click);
            // 
            // pictureBox_espacioAereo
            // 
            this.pictureBox_espacioAereo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox_espacioAereo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(44)))));
            this.pictureBox_espacioAereo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_espacioAereo.Image = global::Windows.Properties.Resources.FondoSimulador1;
            this.pictureBox_espacioAereo.Location = new System.Drawing.Point(16, 74);
            this.pictureBox_espacioAereo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox_espacioAereo.Name = "pictureBox_espacioAereo";
            this.pictureBox_espacioAereo.Size = new System.Drawing.Size(998, 724);
            this.pictureBox_espacioAereo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_espacioAereo.TabIndex = 0;
            this.pictureBox_espacioAereo.TabStop = false;
            // 
            // button_deshacer
            // 
            this.button_deshacer.AutoSize = true;
            this.button_deshacer.BackColor = System.Drawing.Color.Transparent;
            this.button_deshacer.BackgroundImage = global::Windows.Properties.Resources.deshacer;
            this.button_deshacer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button_deshacer.FlatAppearance.BorderSize = 0;
            this.button_deshacer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_deshacer.ForeColor = System.Drawing.Color.Transparent;
            this.button_deshacer.Location = new System.Drawing.Point(16, 25);
            this.button_deshacer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_deshacer.Name = "button_deshacer";
            this.button_deshacer.Size = new System.Drawing.Size(48, 33);
            this.button_deshacer.TabIndex = 12;
            this.button_deshacer.UseVisualStyleBackColor = false;
            this.button_deshacer.Click += new System.EventHandler(this.button_deshacer_Click);
            // 
            // panel_derecho
            // 
            this.panel_derecho.Controls.Add(this.button_zonas);
            this.panel_derecho.Controls.Add(this.label5);
            this.panel_derecho.Controls.Add(this.label6);
            this.panel_derecho.Controls.Add(this.label7);
            this.panel_derecho.Controls.Add(this.button_exportarCambios);
            this.panel_derecho.Controls.Add(this.button_compañias);
            this.panel_derecho.Controls.Add(this.label3);
            this.panel_derecho.Controls.Add(this.label2);
            this.panel_derecho.Controls.Add(this.label1);
            this.panel_derecho.Controls.Add(this.button_volver);
            this.panel_derecho.Controls.Add(this.Label_Clue);
            this.panel_derecho.Controls.Add(this.button_estadoActual);
            this.panel_derecho.Controls.Add(this.button_reset);
            this.panel_derecho.Controls.Add(this.button_datos);
            this.panel_derecho.Controls.Add(this.button_conflicto);
            this.panel_derecho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_derecho.Location = new System.Drawing.Point(1184, 2);
            this.panel_derecho.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel_derecho.Name = "panel_derecho";
            this.panel_derecho.Size = new System.Drawing.Size(394, 849);
            this.panel_derecho.TabIndex = 2;
            // 
            // button_zonas
            // 
            this.button_zonas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_zonas.Location = new System.Drawing.Point(42, 548);
            this.button_zonas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_zonas.Name = "button_zonas";
            this.button_zonas.Size = new System.Drawing.Size(309, 49);
            this.button_zonas.TabIndex = 23;
            this.button_zonas.Text = "Zonas restringidas";
            this.button_zonas.UseVisualStyleBackColor = true;
            this.button_zonas.Click += new System.EventHandler(this.button_zonas_Click);
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(59, 482);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(266, 46);
            this.label5.TabIndex = 22;
            this.label5.Text = "• Cambia cualquier parámetro o borrar la     zona";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Location = new System.Drawing.Point(59, 466);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(250, 16);
            this.label6.TabIndex = 21;
            this.label6.Text = "• Haz click sobre una zona";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.AllowDrop = true;
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(43, 437);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(338, 20);
            this.label7.TabIndex = 20;
            this.label7.Text = "Cambiar valores de las zonas restringidas:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // button_lento
            // 
            this.button_lento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_lento.AutoSize = true;
            this.button_lento.BackColor = System.Drawing.Color.Transparent;
            this.button_lento.BackgroundImage = global::Windows.Properties.Resources.lento;
            this.button_lento.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button_lento.FlatAppearance.BorderSize = 0;
            this.button_lento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_lento.Location = new System.Drawing.Point(454, 20);
            this.button_lento.Margin = new System.Windows.Forms.Padding(2);
            this.button_lento.Name = "button_lento";
            this.button_lento.Size = new System.Drawing.Size(31, 27);
            this.button_lento.TabIndex = 21;
            this.button_lento.UseVisualStyleBackColor = false;
            this.button_lento.Click += new System.EventHandler(this.button_lento_Click);
            // 
            // button_rapido
            // 
            this.button_rapido.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_rapido.AutoSize = true;
            this.button_rapido.BackColor = System.Drawing.Color.Transparent;
            this.button_rapido.BackgroundImage = global::Windows.Properties.Resources.rápido;
            this.button_rapido.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button_rapido.FlatAppearance.BorderSize = 0;
            this.button_rapido.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_rapido.Location = new System.Drawing.Point(538, 20);
            this.button_rapido.Margin = new System.Windows.Forms.Padding(2);
            this.button_rapido.Name = "button_rapido";
            this.button_rapido.Size = new System.Drawing.Size(31, 27);
            this.button_rapido.TabIndex = 20;
            this.button_rapido.UseVisualStyleBackColor = false;
            this.button_rapido.Click += new System.EventHandler(this.button_rapido_Click);
            // 
            // pictureBox_espacioAereo
            // 
            this.pictureBox_espacioAereo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox_espacioAereo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(44)))));
            this.pictureBox_espacioAereo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_espacioAereo.Image = global::Windows.Properties.Resources.FondoSimulador1;
            this.pictureBox_espacioAereo.Location = new System.Drawing.Point(12, 60);
            this.pictureBox_espacioAereo.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox_espacioAereo.Name = "pictureBox_espacioAereo";
            this.pictureBox_espacioAereo.Size = new System.Drawing.Size(750, 588);
            this.pictureBox_espacioAereo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_espacioAereo.TabIndex = 0;
            this.pictureBox_espacioAereo.TabStop = false;
            // 
            // button_auto
            // 
            this.button_auto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_auto.AutoSize = true;
            this.button_auto.BackColor = System.Drawing.Color.Transparent;
            this.button_auto.BackgroundImage = global::Windows.Properties.Resources.play;
            this.button_auto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button_auto.FlatAppearance.BorderSize = 0;
            this.button_auto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_auto.Location = new System.Drawing.Point(503, 20);
            this.button_auto.Margin = new System.Windows.Forms.Padding(2);
            this.button_auto.Name = "button_auto";
            this.button_auto.Size = new System.Drawing.Size(21, 27);
            this.button_auto.TabIndex = 5;
            this.button_auto.UseVisualStyleBackColor = false;
            this.button_auto.Click += new System.EventHandler(this.button_auto_Click);
            // 
            // button_mover
            // 
            this.button_mover.AutoSize = true;
            this.button_mover.BackColor = System.Drawing.Color.Transparent;
            this.button_mover.BackgroundImage = global::Windows.Properties.Resources.mover;
            this.button_mover.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button_mover.FlatAppearance.BorderSize = 0;
            this.button_mover.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_mover.Location = new System.Drawing.Point(53, 20);
            this.button_mover.Name = "button_mover";
            this.button_mover.Size = new System.Drawing.Size(40, 27);
            this.button_mover.TabIndex = 4;
            this.button_mover.UseVisualStyleBackColor = false;
            this.button_mover.Click += new System.EventHandler(this.button_mover_Click);
            // 
            // button_deshacer
            // 
            this.button_deshacer.AutoSize = true;
            this.button_deshacer.BackColor = System.Drawing.Color.Transparent;
            this.button_deshacer.BackgroundImage = global::Windows.Properties.Resources.deshacer;
            this.button_deshacer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button_deshacer.FlatAppearance.BorderSize = 0;
            this.button_deshacer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_deshacer.ForeColor = System.Drawing.Color.Transparent;
            this.button_deshacer.Location = new System.Drawing.Point(12, 20);
            this.button_deshacer.Margin = new System.Windows.Forms.Padding(2);
            this.button_deshacer.Name = "button_deshacer";
            this.button_deshacer.Size = new System.Drawing.Size(36, 27);
            this.button_deshacer.TabIndex = 12;
            this.button_deshacer.UseVisualStyleBackColor = false;
            this.button_deshacer.Click += new System.EventHandler(this.button_deshacer_Click);
            // 
            // Simulador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1581, 853);
            this.Controls.Add(this.tableLayoutPanel_principal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Simulador";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Simulador_Paint);
            this.Resize += new System.EventHandler(this.Simulador_Resize);
            this.tableLayoutPanel_principal.ResumeLayout(false);
            this.panel_izquierdo.ResumeLayout(false);
            this.panel_izquierdo.PerformLayout();
            this.tableLayoutPanel_izquierdo.ResumeLayout(false);
            this.panel_alertas.ResumeLayout(false);
            this.tableLayoutPanel_alertas.ResumeLayout(false);
            this.panel_misDatos.ResumeLayout(false);
            this.panel_misDatos.PerformLayout();
            this.panel_conflictos.ResumeLayout(false);
            this.panel_conflictos.PerformLayout();
            this.panel_zonas.ResumeLayout(false);
            this.panel_zonas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_vuelos)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel_central.ResumeLayout(false);
            this.panel_central.PerformLayout();
            this.panel_derecho.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_espacioAereo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox_espacioAereo;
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
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_principal;
        private System.Windows.Forms.Panel panel_izquierdo;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_izquierdo;
        private System.Windows.Forms.Panel panel_central;
        private System.Windows.Forms.Panel panel_derecho;
        private System.Windows.Forms.DataGridView dataGridView_vuelos;
        private System.Windows.Forms.Panel panel_alertas;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_alertas;
        private System.Windows.Forms.Panel panel_misDatos;
        private System.Windows.Forms.Panel panel_conflictos;
        private System.Windows.Forms.Panel panel_zonas;
        private System.Windows.Forms.Label label_tituloMisDatos;
        private System.Windows.Forms.Label label_tituloConflictos;
        private System.Windows.Forms.Label label_tituloZonas;
        private System.Windows.Forms.Label label_datos;
        private System.Windows.Forms.Label label_conflictos;
        private System.Windows.Forms.Label label_zonas;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem compañíasBDToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cambiarParámetrosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem compañíaBDToolStripMenuItem;
        private System.Windows.Forms.Button button_lento;
        private System.Windows.Forms.Button button_rapido;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ToolStripMenuItem radioATCToolStripMenuItem;
        private System.Windows.Forms.Button button_cambiarVista;
        private System.Windows.Forms.Button button_zonas;
    }
}