namespace TelasIntegradasBancoDeDados
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btn_telaArtistas = new Button();
            btn_telaAlbuns = new Button();
            btn_telaMusicas = new Button();
            SuspendLayout();
            // 
            // btn_telaArtistas
            // 
            btn_telaArtistas.Font = new Font("Segoe UI", 15F);
            btn_telaArtistas.Location = new Point(194, 52);
            btn_telaArtistas.Name = "btn_telaArtistas";
            btn_telaArtistas.Size = new Size(402, 73);
            btn_telaArtistas.TabIndex = 0;
            btn_telaArtistas.Text = "Selecionar Artistas";
            btn_telaArtistas.UseVisualStyleBackColor = true;
            btn_telaArtistas.Click += button1_Click;
            // 
            // btn_telaAlbuns
            // 
            btn_telaAlbuns.Font = new Font("Segoe UI", 15F);
            btn_telaAlbuns.Location = new Point(199, 189);
            btn_telaAlbuns.Name = "btn_telaAlbuns";
            btn_telaAlbuns.Size = new Size(402, 73);
            btn_telaAlbuns.TabIndex = 1;
            btn_telaAlbuns.Text = "Selecionar Álbuns";
            btn_telaAlbuns.UseVisualStyleBackColor = true;
            btn_telaAlbuns.Click += btn_telaAlbuns_Click;
            // 
            // btn_telaMusicas
            // 
            btn_telaMusicas.Font = new Font("Segoe UI", 15F);
            btn_telaMusicas.Location = new Point(194, 318);
            btn_telaMusicas.Name = "btn_telaMusicas";
            btn_telaMusicas.Size = new Size(402, 73);
            btn_telaMusicas.TabIndex = 2;
            btn_telaMusicas.Text = "Selecionar Músicas";
            btn_telaMusicas.UseVisualStyleBackColor = true;
            btn_telaMusicas.Click += btn_telaMusicas_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_telaMusicas);
            Controls.Add(btn_telaAlbuns);
            Controls.Add(btn_telaArtistas);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_telaArtistas;
        private Button btn_telaAlbuns;
        private Button btn_telaMusicas;
    }
}
