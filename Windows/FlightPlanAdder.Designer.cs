namespace Windows
{
    partial class FlightPlanAdder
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
            this.button_añadir = new System.Windows.Forms.Button();
            this.label_Id = new System.Windows.Forms.Label();
            this.label_currentPositionX = new System.Windows.Forms.Label();
            this.label_finalPositionX = new System.Windows.Forms.Label();
            this.label_velocidad = new System.Windows.Forms.Label();
            this.textBox_Id = new System.Windows.Forms.TextBox();
            this.textBox_currentPositionX = new System.Windows.Forms.TextBox();
            this.textBox_finalPositionX = new System.Windows.Forms.TextBox();
            this.textBox_velocidad = new System.Windows.Forms.TextBox();
            this.label_currentPositionY = new System.Windows.Forms.Label();
            this.textBox_currentPositionY = new System.Windows.Forms.TextBox();
            this.textBox_finalPositionY = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.name_company = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button_predeterminados = new System.Windows.Forms.Button();
            this.button_salir = new System.Windows.Forms.Button();
            this.textBox_FL = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button_añadir
            // 
            this.button_añadir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.button_añadir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_añadir.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_añadir.ForeColor = System.Drawing.Color.Snow;
            this.button_añadir.Location = new System.Drawing.Point(59, 296);
            this.button_añadir.Margin = new System.Windows.Forms.Padding(2);
            this.button_añadir.Name = "button_añadir";
            this.button_añadir.Size = new System.Drawing.Size(206, 25);
            this.button_añadir.TabIndex = 0;
            this.button_añadir.Text = "Añadir vuelo";
            this.button_añadir.UseVisualStyleBackColor = false;
            this.button_añadir.Click += new System.EventHandler(this.button_añadir_Click);
            // 
            // label_Id
            // 
            this.label_Id.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_Id.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Id.Location = new System.Drawing.Point(40, 22);
            this.label_Id.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_Id.Name = "label_Id";
            this.label_Id.Size = new System.Drawing.Size(120, 21);
            this.label_Id.TabIndex = 1;
            this.label_Id.Text = "Identificador";
            this.label_Id.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_currentPositionX
            // 
            this.label_currentPositionX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_currentPositionX.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label_currentPositionX.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_currentPositionX.Location = new System.Drawing.Point(40, 58);
            this.label_currentPositionX.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_currentPositionX.Name = "label_currentPositionX";
            this.label_currentPositionX.Size = new System.Drawing.Size(120, 21);
            this.label_currentPositionX.TabIndex = 2;
            this.label_currentPositionX.Text = "Posición actual (x)";
            this.label_currentPositionX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_finalPositionX
            // 
            this.label_finalPositionX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_finalPositionX.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_finalPositionX.Location = new System.Drawing.Point(40, 121);
            this.label_finalPositionX.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_finalPositionX.Name = "label_finalPositionX";
            this.label_finalPositionX.Size = new System.Drawing.Size(120, 21);
            this.label_finalPositionX.TabIndex = 3;
            this.label_finalPositionX.Text = "Posición final (x)";
            this.label_finalPositionX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_velocidad
            // 
            this.label_velocidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_velocidad.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_velocidad.Location = new System.Drawing.Point(40, 220);
            this.label_velocidad.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_velocidad.Name = "label_velocidad";
            this.label_velocidad.Size = new System.Drawing.Size(120, 21);
            this.label_velocidad.TabIndex = 4;
            this.label_velocidad.Text = "Velocidad (kts)";
            this.label_velocidad.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBox_Id
            // 
            this.textBox_Id.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Id.Location = new System.Drawing.Point(188, 22);
            this.textBox_Id.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_Id.Name = "textBox_Id";
            this.textBox_Id.Size = new System.Drawing.Size(102, 22);
            this.textBox_Id.TabIndex = 5;
            // 
            // textBox_currentPositionX
            // 
            this.textBox_currentPositionX.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_currentPositionX.Location = new System.Drawing.Point(188, 59);
            this.textBox_currentPositionX.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_currentPositionX.Name = "textBox_currentPositionX";
            this.textBox_currentPositionX.Size = new System.Drawing.Size(102, 22);
            this.textBox_currentPositionX.TabIndex = 6;
            // 
            // textBox_finalPositionX
            // 
            this.textBox_finalPositionX.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_finalPositionX.Location = new System.Drawing.Point(188, 122);
            this.textBox_finalPositionX.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_finalPositionX.Name = "textBox_finalPositionX";
            this.textBox_finalPositionX.Size = new System.Drawing.Size(102, 22);
            this.textBox_finalPositionX.TabIndex = 7;
            // 
            // textBox_velocidad
            // 
            this.textBox_velocidad.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_velocidad.Location = new System.Drawing.Point(188, 221);
            this.textBox_velocidad.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_velocidad.Name = "textBox_velocidad";
            this.textBox_velocidad.Size = new System.Drawing.Size(102, 22);
            this.textBox_velocidad.TabIndex = 8;
            // 
            // label_currentPositionY
            // 
            this.label_currentPositionY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_currentPositionY.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_currentPositionY.Location = new System.Drawing.Point(40, 84);
            this.label_currentPositionY.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_currentPositionY.Name = "label_currentPositionY";
            this.label_currentPositionY.Size = new System.Drawing.Size(120, 21);
            this.label_currentPositionY.TabIndex = 9;
            this.label_currentPositionY.Text = "Posición actual (y)";
            this.label_currentPositionY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBox_currentPositionY
            // 
            this.textBox_currentPositionY.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_currentPositionY.Location = new System.Drawing.Point(188, 85);
            this.textBox_currentPositionY.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_currentPositionY.Name = "textBox_currentPositionY";
            this.textBox_currentPositionY.Size = new System.Drawing.Size(102, 22);
            this.textBox_currentPositionY.TabIndex = 10;
            // 
            // textBox_finalPositionY
            // 
            this.textBox_finalPositionY.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_finalPositionY.Location = new System.Drawing.Point(188, 148);
            this.textBox_finalPositionY.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_finalPositionY.Name = "textBox_finalPositionY";
            this.textBox_finalPositionY.Size = new System.Drawing.Size(102, 22);
            this.textBox_finalPositionY.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(40, 147);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 21);
            this.label1.TabIndex = 12;
            this.label1.Text = "Posición final (y)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // name_company
            // 
            this.name_company.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name_company.Location = new System.Drawing.Point(188, 255);
            this.name_company.Name = "name_company";
            this.name_company.Size = new System.Drawing.Size(102, 22);
            this.name_company.TabIndex = 14;
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(40, 256);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 21);
            this.label3.TabIndex = 15;
            this.label3.Text = "Compañía";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button_predeterminados
            // 
            this.button_predeterminados.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.button_predeterminados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_predeterminados.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_predeterminados.ForeColor = System.Drawing.Color.Snow;
            this.button_predeterminados.Location = new System.Drawing.Point(58, 393);
            this.button_predeterminados.Margin = new System.Windows.Forms.Padding(2);
            this.button_predeterminados.Name = "button_predeterminados";
            this.button_predeterminados.Size = new System.Drawing.Size(206, 25);
            this.button_predeterminados.TabIndex = 16;
            this.button_predeterminados.Text = "2 vuelos predeterminados";
            this.button_predeterminados.UseVisualStyleBackColor = false;
            this.button_predeterminados.Click += new System.EventHandler(this.button_predeterminados_Click);
            // 
            // button_salir
            // 
            this.button_salir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.button_salir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_salir.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_salir.ForeColor = System.Drawing.Color.Snow;
            this.button_salir.Location = new System.Drawing.Point(59, 333);
            this.button_salir.Margin = new System.Windows.Forms.Padding(2);
            this.button_salir.Name = "button_salir";
            this.button_salir.Size = new System.Drawing.Size(206, 25);
            this.button_salir.TabIndex = 17;
            this.button_salir.Text = "Salir";
            this.button_salir.UseVisualStyleBackColor = false;
            this.button_salir.Click += new System.EventHandler(this.button_salir_Click);
            // 
            // textBox_FL
            // 
            this.textBox_FL.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_FL.Location = new System.Drawing.Point(188, 186);
            this.textBox_FL.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_FL.Name = "textBox_FL";
            this.textBox_FL.Size = new System.Drawing.Size(102, 22);
            this.textBox_FL.TabIndex = 19;
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(40, 185);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 21);
            this.label2.TabIndex = 18;
            this.label2.Text = "Flight Level";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FlightPlanAdder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(335, 426);
            this.Controls.Add(this.textBox_FL);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button_salir);
            this.Controls.Add(this.button_predeterminados);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.name_company);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox_finalPositionY);
            this.Controls.Add(this.textBox_currentPositionY);
            this.Controls.Add(this.label_currentPositionY);
            this.Controls.Add(this.textBox_velocidad);
            this.Controls.Add(this.textBox_finalPositionX);
            this.Controls.Add(this.textBox_currentPositionX);
            this.Controls.Add(this.textBox_Id);
            this.Controls.Add(this.label_velocidad);
            this.Controls.Add(this.label_finalPositionX);
            this.Controls.Add(this.label_currentPositionX);
            this.Controls.Add(this.label_Id);
            this.Controls.Add(this.button_añadir);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FlightPlanAdder";
            this.Text = "FlightPlanAdder";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_añadir;
        private System.Windows.Forms.Label label_Id;
        private System.Windows.Forms.Label label_currentPositionX;
        private System.Windows.Forms.Label label_finalPositionX;
        private System.Windows.Forms.Label label_velocidad;
        private System.Windows.Forms.TextBox textBox_Id;
        private System.Windows.Forms.TextBox textBox_currentPositionX;
        private System.Windows.Forms.TextBox textBox_finalPositionX;
        private System.Windows.Forms.TextBox textBox_velocidad;
        private System.Windows.Forms.Label label_currentPositionY;
        private System.Windows.Forms.TextBox textBox_currentPositionY;
        private System.Windows.Forms.TextBox textBox_finalPositionY;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox name_company;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button_predeterminados;
        private System.Windows.Forms.Button button_salir;
        private System.Windows.Forms.TextBox textBox_FL;
        private System.Windows.Forms.Label label2;
    }
}