namespace Windows
{
    partial class SelectorEstilo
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
            this.label_titulo = new System.Windows.Forms.Label();
            this.panel_tarjetas = new System.Windows.Forms.FlowLayoutPanel();
            this.panel_claro = new System.Windows.Forms.Panel();
            this.panel_oscuro = new System.Windows.Forms.Panel();
            this.panel_rosa = new System.Windows.Forms.Panel();
            this.panel_cielo = new System.Windows.Forms.Panel();
            this.panel_radar = new System.Windows.Forms.Panel();
            this.button_aplicar = new System.Windows.Forms.Button();
            this.button_cancelar = new System.Windows.Forms.Button();
            this.panel_tarjetas.SuspendLayout();
            this.SuspendLayout();
            // 
            // label_titulo
            // 
            this.label_titulo.AutoSize = true;
            this.label_titulo.BackColor = System.Drawing.Color.Transparent;
            this.label_titulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label_titulo.Location = new System.Drawing.Point(20, 15);
            this.label_titulo.Name = "label_titulo";
            this.label_titulo.Size = new System.Drawing.Size(330, 32);
            this.label_titulo.TabIndex = 0;
            this.label_titulo.Text = "Elige el estilo de la aplicación:";
            // 
            // panel_tarjetas
            // 
            this.panel_tarjetas.BackColor = System.Drawing.Color.Transparent;
            this.panel_tarjetas.Controls.Add(this.panel_claro);
            this.panel_tarjetas.Controls.Add(this.panel_oscuro);
            this.panel_tarjetas.Controls.Add(this.panel_rosa);
            this.panel_tarjetas.Controls.Add(this.panel_cielo);
            this.panel_tarjetas.Controls.Add(this.panel_radar);
            this.panel_tarjetas.Location = new System.Drawing.Point(15, 60);
            this.panel_tarjetas.Name = "panel_tarjetas";
            this.panel_tarjetas.Size = new System.Drawing.Size(850, 190);
            this.panel_tarjetas.TabIndex = 1;
            // 
            // panel_claro
            // 
            this.panel_claro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panel_claro.Location = new System.Drawing.Point(6, 6);
            this.panel_claro.Margin = new System.Windows.Forms.Padding(6);
            this.panel_claro.Name = "panel_claro";
            this.panel_claro.Size = new System.Drawing.Size(155, 175);
            this.panel_claro.TabIndex = 0;
            this.panel_claro.Tag = "Claro";
            this.panel_claro.Click += new System.EventHandler(this.tarjeta_Click);
            this.panel_claro.Paint += new System.Windows.Forms.PaintEventHandler(this.tarjeta_Paint);
            // 
            // panel_oscuro
            // 
            this.panel_oscuro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panel_oscuro.Location = new System.Drawing.Point(173, 6);
            this.panel_oscuro.Margin = new System.Windows.Forms.Padding(6);
            this.panel_oscuro.Name = "panel_oscuro";
            this.panel_oscuro.Size = new System.Drawing.Size(155, 175);
            this.panel_oscuro.TabIndex = 1;
            this.panel_oscuro.Tag = "Oscuro";
            this.panel_oscuro.Click += new System.EventHandler(this.tarjeta_Click);
            this.panel_oscuro.Paint += new System.Windows.Forms.PaintEventHandler(this.tarjeta_Paint);
            // 
            // panel_rosa
            // 
            this.panel_rosa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panel_rosa.Location = new System.Drawing.Point(340, 6);
            this.panel_rosa.Margin = new System.Windows.Forms.Padding(6);
            this.panel_rosa.Name = "panel_rosa";
            this.panel_rosa.Size = new System.Drawing.Size(155, 175);
            this.panel_rosa.TabIndex = 2;
            this.panel_rosa.Tag = "Degradado rosa";
            this.panel_rosa.Click += new System.EventHandler(this.tarjeta_Click);
            this.panel_rosa.Paint += new System.Windows.Forms.PaintEventHandler(this.tarjeta_Paint);
            // 
            // panel_cielo
            // 
            this.panel_cielo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panel_cielo.Location = new System.Drawing.Point(507, 6);
            this.panel_cielo.Margin = new System.Windows.Forms.Padding(6);
            this.panel_cielo.Name = "panel_cielo";
            this.panel_cielo.Size = new System.Drawing.Size(155, 175);
            this.panel_cielo.TabIndex = 3;
            this.panel_cielo.Tag = "Cielo";
            this.panel_cielo.Click += new System.EventHandler(this.tarjeta_Click);
            this.panel_cielo.Paint += new System.Windows.Forms.PaintEventHandler(this.tarjeta_Paint);
            // 
            // panel_radar
            // 
            this.panel_radar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panel_radar.Location = new System.Drawing.Point(674, 6);
            this.panel_radar.Margin = new System.Windows.Forms.Padding(6);
            this.panel_radar.Name = "panel_radar";
            this.panel_radar.Size = new System.Drawing.Size(155, 175);
            this.panel_radar.TabIndex = 4;
            this.panel_radar.Tag = "Radar";
            this.panel_radar.Click += new System.EventHandler(this.tarjeta_Click);
            this.panel_radar.Paint += new System.Windows.Forms.PaintEventHandler(this.tarjeta_Paint);
            // 
            // button_aplicar
            // 
            this.button_aplicar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.button_aplicar.ForeColor = System.Drawing.Color.White;
            this.button_aplicar.Location = new System.Drawing.Point(560, 270);
            this.button_aplicar.Name = "button_aplicar";
            this.button_aplicar.Size = new System.Drawing.Size(140, 40);
            this.button_aplicar.TabIndex = 2;
            this.button_aplicar.Text = "Aplicar";
            this.button_aplicar.UseVisualStyleBackColor = false;
            this.button_aplicar.Click += new System.EventHandler(this.button_aplicar_Click);
            // 
            // button_cancelar
            // 
            this.button_cancelar.BackColor = System.Drawing.Color.White;
            this.button_cancelar.Location = new System.Drawing.Point(715, 270);
            this.button_cancelar.Name = "button_cancelar";
            this.button_cancelar.Size = new System.Drawing.Size(140, 40);
            this.button_cancelar.TabIndex = 3;
            this.button_cancelar.Text = "Cancelar";
            this.button_cancelar.UseVisualStyleBackColor = false;
            this.button_cancelar.Click += new System.EventHandler(this.button_cancelar_Click);
            // 
            // SelectorEstilo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(880, 330);
            this.Controls.Add(this.label_titulo);
            this.Controls.Add(this.panel_tarjetas);
            this.Controls.Add(this.button_aplicar);
            this.Controls.Add(this.button_cancelar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SelectorEstilo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Personalizar estilo";
            this.panel_tarjetas.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_titulo;
        private System.Windows.Forms.FlowLayoutPanel panel_tarjetas;
        private System.Windows.Forms.Panel panel_claro;
        private System.Windows.Forms.Panel panel_oscuro;
        private System.Windows.Forms.Panel panel_rosa;
        private System.Windows.Forms.Panel panel_cielo;
        private System.Windows.Forms.Panel panel_radar;
        private System.Windows.Forms.Button button_aplicar;
        private System.Windows.Forms.Button button_cancelar;
    }
}
