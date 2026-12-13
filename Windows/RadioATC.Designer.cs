namespace Windows
{
    partial class RadioATC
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
            this.panel_superior = new System.Windows.Forms.Panel();
            this.label_ayuda = new System.Windows.Forms.Label();
            this.button_ayuda = new System.Windows.Forms.Button();
            this.listBox_registro = new System.Windows.Forms.ListBox();
            this.tabla_inferior = new System.Windows.Forms.TableLayoutPanel();
            this.fila_rapida = new System.Windows.Forms.FlowLayoutPanel();
            this.label_orden = new System.Windows.Forms.Label();
            this.comboBox_vuelo = new System.Windows.Forms.ComboBox();
            this.comboBox_accion = new System.Windows.Forms.ComboBox();
            this.numericUpDown_valor = new System.Windows.Forms.NumericUpDown();
            this.button_ordenRapida = new System.Windows.Forms.Button();
            this.fila_texto = new System.Windows.Forms.Panel();
            this.textBox_comando = new System.Windows.Forms.TextBox();
            this.checkBox_voz = new System.Windows.Forms.CheckBox();
            this.button_enviar = new System.Windows.Forms.Button();
            this.panel_superior.SuspendLayout();
            this.tabla_inferior.SuspendLayout();
            this.fila_rapida.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_valor)).BeginInit();
            this.fila_texto.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_superior
            // 
            this.panel_superior.Controls.Add(this.label_ayuda);
            this.panel_superior.Controls.Add(this.button_ayuda);
            this.panel_superior.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_superior.Location = new System.Drawing.Point(0, 0);
            this.panel_superior.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel_superior.Name = "panel_superior";
            this.panel_superior.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel_superior.Size = new System.Drawing.Size(468, 37);
            this.panel_superior.TabIndex = 2;
            // 
            // label_ayuda
            // 
            this.label_ayuda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_ayuda.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label_ayuda.ForeColor = System.Drawing.Color.White;
            this.label_ayuda.Location = new System.Drawing.Point(4, 3);
            this.label_ayuda.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_ayuda.Name = "label_ayuda";
            this.label_ayuda.Size = new System.Drawing.Size(392, 31);
            this.label_ayuda.TabIndex = 0;
            this.label_ayuda.Text = "Tú eres el controlador aéreo. La radio te avisa de los conflictos\r\ny tú das órden" +
    "es a los aviones para separarlos.";
            // 
            // button_ayuda
            // 
            this.button_ayuda.BackColor = System.Drawing.Color.SteelBlue;
            this.button_ayuda.Dock = System.Windows.Forms.DockStyle.Right;
            this.button_ayuda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_ayuda.ForeColor = System.Drawing.Color.White;
            this.button_ayuda.Location = new System.Drawing.Point(396, 3);
            this.button_ayuda.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button_ayuda.Name = "button_ayuda";
            this.button_ayuda.Size = new System.Drawing.Size(68, 31);
            this.button_ayuda.TabIndex = 1;
            this.button_ayuda.Text = "? Cómo se usa";
            this.button_ayuda.UseVisualStyleBackColor = false;
            this.button_ayuda.Click += new System.EventHandler(this.button_ayuda_Click);
            // 
            // listBox_registro
            // 
            this.listBox_registro.BackColor = System.Drawing.Color.Black;
            this.listBox_registro.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listBox_registro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox_registro.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listBox_registro.Font = new System.Drawing.Font("Consolas", 10F);
            this.listBox_registro.HorizontalScrollbar = true;
            this.listBox_registro.ItemHeight = 18;
            this.listBox_registro.Location = new System.Drawing.Point(0, 37);
            this.listBox_registro.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.listBox_registro.Name = "listBox_registro";
            this.listBox_registro.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.listBox_registro.Size = new System.Drawing.Size(468, 268);
            this.listBox_registro.TabIndex = 0;
            this.listBox_registro.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listBox_registro_DrawItem);
            // 
            // tabla_inferior
            // 
            this.tabla_inferior.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(48)))));
            this.tabla_inferior.ColumnCount = 1;
            this.tabla_inferior.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabla_inferior.Controls.Add(this.fila_rapida, 0, 0);
            this.tabla_inferior.Controls.Add(this.fila_texto, 0, 1);
            this.tabla_inferior.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tabla_inferior.Location = new System.Drawing.Point(0, 305);
            this.tabla_inferior.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabla_inferior.Name = "tabla_inferior";
            this.tabla_inferior.RowCount = 2;
            this.tabla_inferior.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tabla_inferior.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tabla_inferior.Size = new System.Drawing.Size(468, 70);
            this.tabla_inferior.TabIndex = 1;
            // 
            // fila_rapida
            // 
            this.fila_rapida.Controls.Add(this.label_orden);
            this.fila_rapida.Controls.Add(this.comboBox_vuelo);
            this.fila_rapida.Controls.Add(this.comboBox_accion);
            this.fila_rapida.Controls.Add(this.numericUpDown_valor);
            this.fila_rapida.Controls.Add(this.button_ordenRapida);
            this.fila_rapida.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fila_rapida.Location = new System.Drawing.Point(2, 2);
            this.fila_rapida.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.fila_rapida.Name = "fila_rapida";
            this.fila_rapida.Padding = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.fila_rapida.Size = new System.Drawing.Size(464, 32);
            this.fila_rapida.TabIndex = 0;
            this.fila_rapida.WrapContents = false;
            // 
            // label_orden
            // 
            this.label_orden.AutoSize = true;
            this.label_orden.ForeColor = System.Drawing.Color.White;
            this.label_orden.Location = new System.Drawing.Point(5, 11);
            this.label_orden.Margin = new System.Windows.Forms.Padding(2, 6, 2, 0);
            this.label_orden.Name = "label_orden";
            this.label_orden.Size = new System.Drawing.Size(71, 13);
            this.label_orden.TabIndex = 0;
            this.label_orden.Text = "Orden rápida:";
            // 
            // comboBox_vuelo
            // 
            this.comboBox_vuelo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_vuelo.Location = new System.Drawing.Point(80, 7);
            this.comboBox_vuelo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboBox_vuelo.Name = "comboBox_vuelo";
            this.comboBox_vuelo.Size = new System.Drawing.Size(72, 21);
            this.comboBox_vuelo.TabIndex = 1;
            this.comboBox_vuelo.DropDown += new System.EventHandler(this.comboBox_vuelo_DropDown);
            this.comboBox_vuelo.SelectedIndexChanged += new System.EventHandler(this.comboBox_vuelo_SelectedIndexChanged);
            // 
            // comboBox_accion
            // 
            this.comboBox_accion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_accion.Items.AddRange(new object[] {
            "Cambiar velocidad (kt)",
            "Cambiar nivel (FL)"});
            this.comboBox_accion.Location = new System.Drawing.Point(156, 7);
            this.comboBox_accion.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboBox_accion.Name = "comboBox_accion";
            this.comboBox_accion.Size = new System.Drawing.Size(114, 21);
            this.comboBox_accion.TabIndex = 2;
            this.comboBox_accion.SelectedIndexChanged += new System.EventHandler(this.comboBox_accion_SelectedIndexChanged);
            // 
            // numericUpDown_valor
            // 
            this.numericUpDown_valor.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDown_valor.Location = new System.Drawing.Point(274, 7);
            this.numericUpDown_valor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numericUpDown_valor.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDown_valor.Name = "numericUpDown_valor";
            this.numericUpDown_valor.Size = new System.Drawing.Size(56, 20);
            this.numericUpDown_valor.TabIndex = 3;
            // 
            // button_ordenRapida
            // 
            this.button_ordenRapida.BackColor = System.Drawing.Color.SeaGreen;
            this.button_ordenRapida.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_ordenRapida.ForeColor = System.Drawing.Color.White;
            this.button_ordenRapida.Location = new System.Drawing.Point(334, 7);
            this.button_ordenRapida.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button_ordenRapida.Name = "button_ordenRapida";
            this.button_ordenRapida.Size = new System.Drawing.Size(75, 22);
            this.button_ordenRapida.TabIndex = 4;
            this.button_ordenRapida.Text = "Enviar orden";
            this.button_ordenRapida.UseVisualStyleBackColor = false;
            this.button_ordenRapida.Click += new System.EventHandler(this.button_ordenRapida_Click);
            // 
            // fila_texto
            // 
            this.fila_texto.Controls.Add(this.textBox_comando);
            this.fila_texto.Controls.Add(this.checkBox_voz);
            this.fila_texto.Controls.Add(this.button_enviar);
            this.fila_texto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fila_texto.Location = new System.Drawing.Point(2, 38);
            this.fila_texto.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.fila_texto.Name = "fila_texto";
            this.fila_texto.Padding = new System.Windows.Forms.Padding(4, 3, 4, 5);
            this.fila_texto.Size = new System.Drawing.Size(464, 30);
            this.fila_texto.TabIndex = 1;
            // 
            // textBox_comando
            // 
            this.textBox_comando.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.textBox_comando.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_comando.Font = new System.Drawing.Font("Consolas", 11F);
            this.textBox_comando.Location = new System.Drawing.Point(4, 3);
            this.textBox_comando.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBox_comando.Name = "textBox_comando";
            this.textBox_comando.Size = new System.Drawing.Size(343, 25);
            this.textBox_comando.TabIndex = 0;
            this.textBox_comando.Enter += new System.EventHandler(this.textBox_comando_Enter);
            this.textBox_comando.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox_comando_KeyDown);
            this.textBox_comando.Leave += new System.EventHandler(this.textBox_comando_Leave);
            // 
            // checkBox_voz
            // 
            this.checkBox_voz.Checked = true;
            this.checkBox_voz.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_voz.Dock = System.Windows.Forms.DockStyle.Right;
            this.checkBox_voz.ForeColor = System.Drawing.Color.White;
            this.checkBox_voz.Location = new System.Drawing.Point(347, 3);
            this.checkBox_voz.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.checkBox_voz.Name = "checkBox_voz";
            this.checkBox_voz.Size = new System.Drawing.Size(45, 22);
            this.checkBox_voz.TabIndex = 1;
            this.checkBox_voz.Text = "Voz";
            this.checkBox_voz.CheckedChanged += new System.EventHandler(this.checkBox_voz_CheckedChanged);
            // 
            // button_enviar
            // 
            this.button_enviar.BackColor = System.Drawing.Color.IndianRed;
            this.button_enviar.Dock = System.Windows.Forms.DockStyle.Right;
            this.button_enviar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_enviar.ForeColor = System.Drawing.Color.White;
            this.button_enviar.Location = new System.Drawing.Point(392, 3);
            this.button_enviar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button_enviar.Name = "button_enviar";
            this.button_enviar.Size = new System.Drawing.Size(68, 22);
            this.button_enviar.TabIndex = 2;
            this.button_enviar.Text = "Transmitir";
            this.button_enviar.UseVisualStyleBackColor = false;
            this.button_enviar.Click += new System.EventHandler(this.button_enviar_Click);
            // 
            // RadioATC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(468, 375);
            this.Controls.Add(this.listBox_registro);
            this.Controls.Add(this.tabla_inferior);
            this.Controls.Add(this.panel_superior);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MinimumSize = new System.Drawing.Size(424, 316);
            this.Name = "RadioATC";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Radio ATC - Frecuencia de control";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RadioATC_FormClosing);
            this.panel_superior.ResumeLayout(false);
            this.tabla_inferior.ResumeLayout(false);
            this.fila_rapida.ResumeLayout(false);
            this.fila_rapida.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_valor)).EndInit();
            this.fila_texto.ResumeLayout(false);
            this.fila_texto.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_superior;
        private System.Windows.Forms.Label label_ayuda;
        private System.Windows.Forms.Button button_ayuda;
        private System.Windows.Forms.ListBox listBox_registro;
        private System.Windows.Forms.TableLayoutPanel tabla_inferior;
        private System.Windows.Forms.FlowLayoutPanel fila_rapida;
        private System.Windows.Forms.Label label_orden;
        private System.Windows.Forms.ComboBox comboBox_vuelo;
        private System.Windows.Forms.ComboBox comboBox_accion;
        private System.Windows.Forms.NumericUpDown numericUpDown_valor;
        private System.Windows.Forms.Button button_ordenRapida;
        private System.Windows.Forms.Panel fila_texto;
        private System.Windows.Forms.TextBox textBox_comando;
        private System.Windows.Forms.CheckBox checkBox_voz;
        private System.Windows.Forms.Button button_enviar;
    }
}
