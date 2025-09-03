
using MySql.Data.MySqlClient;
using System.Data;

namespace TelasIntegradasBancoDeDados
{
    partial class frmMusicas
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
            btn_selecaoMusicas = new Button();
            dGV_musicas = new DataGridView();
            btn_voltar = new Button();
            ((System.ComponentModel.ISupportInitialize)dGV_musicas).BeginInit();
            SuspendLayout();
            // 
            // btn_selecaoMusicas
            // 
            btn_selecaoMusicas.Font = new Font("Segoe UI", 14F);
            btn_selecaoMusicas.Location = new Point(195, 234);
            btn_selecaoMusicas.Name = "btn_selecaoMusicas";
            btn_selecaoMusicas.Size = new Size(419, 88);
            btn_selecaoMusicas.TabIndex = 0;
            btn_selecaoMusicas.Text = "Selecionar Músicas";
            btn_selecaoMusicas.UseVisualStyleBackColor = true;
            btn_selecaoMusicas.Click += btn_selecaoMusicas_Click;
            // 
            // dGV_musicas
            // 
            dGV_musicas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dGV_musicas.Location = new Point(195, 33);
            dGV_musicas.Name = "dGV_musicas";
            dGV_musicas.RowHeadersWidth = 51;
            dGV_musicas.Size = new Size(419, 184);
            dGV_musicas.TabIndex = 1;
            // 
            // btn_voltar
            // 
            btn_voltar.Font = new Font("Segoe UI", 14F);
            btn_voltar.Location = new Point(195, 342);
            btn_voltar.Name = "btn_voltar";
            btn_voltar.Size = new Size(419, 88);
            btn_voltar.TabIndex = 2;
            btn_voltar.Text = "Voltar";
            btn_voltar.UseVisualStyleBackColor = true;
            btn_voltar.Click += btn_voltar_Click;
            // 
            // frmMusicas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_voltar);
            Controls.Add(dGV_musicas);
            Controls.Add(btn_selecaoMusicas);
            Name = "frmMusicas";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dGV_musicas).EndInit();
            ResumeLayout(false);
        }

        private void btn_selecaoMusicas_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost;Database=bd_musica; Uid=root; Pwd=root";
            string query = "Select cd_musica, nm_musica from musica";

            using (MySqlConnection con = new MySqlConnection(conexao))
            {
                try
                {
                    con.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dGV_musicas.DataSource = dt;
                }
                catch (Exception ex)
                {
                    {
                        MessageBox.Show("Erro: " + ex.Message);
                    }
                }

            }
        }

        #endregion

        private Button btn_selecaoMusicas;
        private DataGridView dGV_musicas;
        private Button btn_voltar;
    }
}