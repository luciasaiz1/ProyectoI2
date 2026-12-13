namespace Windows
{
    partial class GestiónCompañías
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
            this.dataGridView_compañías = new System.Windows.Forms.DataGridView();
            this.textBox_nombre = new System.Windows.Forms.TextBox();
            this.textBox_telefono = new System.Windows.Forms.TextBox();
            this.textBox_correo = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_nombre2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button1_insertar = new System.Windows.Forms.Button();
            this.button_borrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_compañías)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView_compañías
            // 
            this.dataGridView_compañías.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_compañías.Location = new System.Drawing.Point(12, 12);
            this.dataGridView_compañías.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView_compañías.Name = "dataGridView_compañías";
            this.dataGridView_compañías.RowHeadersWidth = 51;
            this.dataGridView_compañías.RowTemplate.Height = 24;
            this.dataGridView_compañías.Size = new System.Drawing.Size(684, 420);
            this.dataGridView_compañías.TabIndex = 0;
            // 
            // textBox_nombre
            // 
            this.textBox_nombre.Location = new System.Drawing.Point(873, 80);
            this.textBox_nombre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_nombre.Name = "textBox_nombre";
            this.textBox_nombre.Size = new System.Drawing.Size(156, 22);
            this.textBox_nombre.TabIndex = 1;
            // 
            // textBox_telefono
            // 
            this.textBox_telefono.Location = new System.Drawing.Point(873, 111);
            this.textBox_telefono.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_telefono.Name = "textBox_telefono";
            this.textBox_telefono.Size = new System.Drawing.Size(156, 22);
            this.textBox_telefono.TabIndex = 2;
            // 
            // textBox_correo
            // 
            this.textBox_correo.Location = new System.Drawing.Point(873, 145);
            this.textBox_correo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_correo.Name = "textBox_correo";
            this.textBox_correo.Size = new System.Drawing.Size(156, 22);
            this.textBox_correo.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Location = new System.Drawing.Point(781, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 18);
            this.label1.TabIndex = 6;
            this.label1.Text = "Compañía";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Location = new System.Drawing.Point(781, 114);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 18);
            this.label2.TabIndex = 7;
            this.label2.Text = "Teléfono";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label3.Location = new System.Drawing.Point(781, 145);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 18);
            this.label3.TabIndex = 8;
            this.label3.Text = "Correo";
            // 
            // textBox_nombre2
            // 
            this.textBox_nombre2.Location = new System.Drawing.Point(731, 341);
            this.textBox_nombre2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox_nombre2.Name = "textBox_nombre2";
            this.textBox_nombre2.Size = new System.Drawing.Size(140, 22);
            this.textBox_nombre2.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(727, 46);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "Para insertar rellena:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(727, 304);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(285, 16);
            this.label5.TabIndex = 11;
            this.label5.Text = "Introduce el nombre de la compañía a eliminar:";
            // 
            // button1_insertar
            // 
            this.button1_insertar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button1_insertar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.button1_insertar.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button1_insertar.Location = new System.Drawing.Point(831, 188);
            this.button1_insertar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1_insertar.Name = "button1_insertar";
            this.button1_insertar.Size = new System.Drawing.Size(153, 36);
            this.button1_insertar.TabIndex = 24;
            this.button1_insertar.Text = "Insertar compañía";
            this.button1_insertar.UseVisualStyleBackColor = false;
            this.button1_insertar.Click += new System.EventHandler(this.button1_insertar_Click);
            // 
            // button_borrar
            // 
            this.button_borrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button_borrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.button_borrar.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_borrar.Location = new System.Drawing.Point(889, 335);
            this.button_borrar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button_borrar.Name = "button_borrar";
            this.button_borrar.Size = new System.Drawing.Size(153, 36);
            this.button_borrar.TabIndex = 25;
            this.button_borrar.Text = "Eliminar compañía";
            this.button_borrar.UseVisualStyleBackColor = false;
            this.button_borrar.Click += new System.EventHandler(this.button_borrar_Click);
            // 
            // GestiónCompañías
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1091, 444);
            this.Controls.Add(this.button_borrar);
            this.Controls.Add(this.button1_insertar);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox_nombre2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox_correo);
            this.Controls.Add(this.textBox_telefono);
            this.Controls.Add(this.textBox_nombre);
            this.Controls.Add(this.dataGridView_compañías);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "GestiónCompañías";
            this.Text = "GestiónCompañíasForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_compañías)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView_compañías;
        private System.Windows.Forms.TextBox textBox_nombre;
        private System.Windows.Forms.TextBox textBox_telefono;
        private System.Windows.Forms.TextBox textBox_correo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_nombre2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button1_insertar;
        private System.Windows.Forms.Button button_borrar;
    }
}