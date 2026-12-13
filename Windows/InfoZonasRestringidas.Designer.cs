namespace Windows
{
    partial class InfoZonasRestringidas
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
            this.dataGridViewZonas = new System.Windows.Forms.DataGridView();
            this.buttonAnadir = new System.Windows.Forms.Button();
            this.buttonCerrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewZonas)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewZonas
            // 
            this.dataGridViewZonas.AllowUserToAddRows = false;
            this.dataGridViewZonas.AllowUserToDeleteRows = false;
            this.dataGridViewZonas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewZonas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewZonas.Location = new System.Drawing.Point(12, 12);
            this.dataGridViewZonas.Name = "dataGridViewZonas";
            this.dataGridViewZonas.ReadOnly = true;
            this.dataGridViewZonas.Size = new System.Drawing.Size(753, 150);
            this.dataGridViewZonas.TabIndex = 0;
            // 
            // buttonAnadir
            // 
            this.buttonAnadir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonAnadir.Location = new System.Drawing.Point(12, 180);
            this.buttonAnadir.Name = "buttonAnadir";
            this.buttonAnadir.Size = new System.Drawing.Size(115, 25);
            this.buttonAnadir.TabIndex = 5;
            this.buttonAnadir.Text = "Nueva zona";
            this.buttonAnadir.UseVisualStyleBackColor = true;
            // 
            // buttonCerrar
            // 
            this.buttonCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCerrar.Location = new System.Drawing.Point(650, 180);
            this.buttonCerrar.Name = "buttonCerrar";
            this.buttonCerrar.Size = new System.Drawing.Size(115, 25);
            this.buttonCerrar.TabIndex = 6;
            this.buttonCerrar.Text = "Añadir cambios";
            this.buttonCerrar.UseVisualStyleBackColor = true;
            this.buttonCerrar.Click += new System.EventHandler(this.buttonCerrar_Click);
            // 
            // InfoZonasRestringidas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(777, 217);
            this.Controls.Add(this.buttonCerrar);
            this.Controls.Add(this.buttonAnadir);
            this.Controls.Add(this.dataGridViewZonas);
            this.Name = "InfoZonasRestringidas";
            this.Text = "InfoZonasRestringidas";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewZonas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewZonas;
        private System.Windows.Forms.Button buttonAnadir;
        private System.Windows.Forms.Button buttonCerrar;
    }
}