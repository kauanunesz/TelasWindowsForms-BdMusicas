namespace TelasIntegradasBancoDeDados
{
    partial class frmArtistas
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
            btn_exibeArtistas = new Button();
            btn_voltar = new Button();
            dVG_exibeArtistas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dVG_exibeArtistas).BeginInit();
            SuspendLayout();
            // 
            // btn_exibeArtistas
            // 
            btn_exibeArtistas.Font = new Font("Segoe UI", 14F);
            btn_exibeArtistas.Location = new Point(232, 260);
            btn_exibeArtistas.Name = "btn_exibeArtistas";
            btn_exibeArtistas.Size = new Size(315, 71);
            btn_exibeArtistas.TabIndex = 0;
            btn_exibeArtistas.Text = "Exibir Artistas";
            btn_exibeArtistas.UseVisualStyleBackColor = true;
            btn_exibeArtistas.Click += btn_exibeArtistas_Click;
            // 
            // btn_voltar
            // 
            btn_voltar.Font = new Font("Segoe UI", 14F);
            btn_voltar.Location = new Point(232, 354);
            btn_voltar.Name = "btn_voltar";
            btn_voltar.Size = new Size(315, 71);
            btn_voltar.TabIndex = 1;
            btn_voltar.Text = "Voltar";
            btn_voltar.UseVisualStyleBackColor = true;
            btn_voltar.Click += btn_voltar_Click;
            // 
            // dVG_exibeArtistas
            // 
            dVG_exibeArtistas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dVG_exibeArtistas.Location = new Point(157, 12);
            dVG_exibeArtistas.Name = "dVG_exibeArtistas";
            dVG_exibeArtistas.RowHeadersWidth = 51;
            dVG_exibeArtistas.Size = new Size(481, 188);
            dVG_exibeArtistas.TabIndex = 2;
            // 
            // frmArtistas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dVG_exibeArtistas);
            Controls.Add(btn_voltar);
            Controls.Add(btn_exibeArtistas);
            Name = "frmArtistas";
            Text = "frmArtistas";
            ((System.ComponentModel.ISupportInitialize)dVG_exibeArtistas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btn_exibeArtistas;
        private Button btn_voltar;
        private DataGridView dVG_exibeArtistas;
    }
}