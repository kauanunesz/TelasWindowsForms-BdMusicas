namespace TelasIntegradasBancoDeDados
{
    partial class frmAlbuns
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
            dVG_exibeAlbuns = new DataGridView();
            btn_exibeAlbuns = new Button();
            btn_voltar = new Button();
            ((System.ComponentModel.ISupportInitialize)dVG_exibeAlbuns).BeginInit();
            SuspendLayout();
            // 
            // dVG_exibeAlbuns
            // 
            dVG_exibeAlbuns.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dVG_exibeAlbuns.Location = new Point(129, 22);
            dVG_exibeAlbuns.Name = "dVG_exibeAlbuns";
            dVG_exibeAlbuns.RowHeadersWidth = 51;
            dVG_exibeAlbuns.Size = new Size(519, 205);
            dVG_exibeAlbuns.TabIndex = 0;
            // 
            // btn_exibeAlbuns
            // 
            btn_exibeAlbuns.Font = new Font("Segoe UI", 14F);
            btn_exibeAlbuns.Location = new Point(170, 241);
            btn_exibeAlbuns.Name = "btn_exibeAlbuns";
            btn_exibeAlbuns.Size = new Size(432, 82);
            btn_exibeAlbuns.TabIndex = 1;
            btn_exibeAlbuns.Text = "Exibir Álbuns";
            btn_exibeAlbuns.UseVisualStyleBackColor = true;
            btn_exibeAlbuns.Click += btn_exibeAlbuns_Click;
            // 
            // btn_voltar
            // 
            btn_voltar.Font = new Font("Segoe UI", 14F);
            btn_voltar.Location = new Point(170, 336);
            btn_voltar.Name = "btn_voltar";
            btn_voltar.Size = new Size(432, 82);
            btn_voltar.TabIndex = 2;
            btn_voltar.Text = "Voltar";
            btn_voltar.UseVisualStyleBackColor = true;
            btn_voltar.Click += btn_voltar_Click;
            // 
            // frmAlbuns
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_voltar);
            Controls.Add(btn_exibeAlbuns);
            Controls.Add(dVG_exibeAlbuns);
            Name = "frmAlbuns";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dVG_exibeAlbuns).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dVG_exibeAlbuns;
        private Button btn_exibeAlbuns;
        private Button btn_voltar;
    }
}