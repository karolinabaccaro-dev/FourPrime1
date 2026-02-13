using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FourStore.Ul
{
    public partial class FrmEsqueceuSenha : Form
    {
        private string connectionString;

        public FrmEsqueceuSenha()
        {
            InitializeComponent();
        }

        private void txtConfirmarSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void linkVoltar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }

        private void btnAlterarSenha_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "" || txtNovaSenha.Text == "" || txtConfirmarSenha.Text == "")
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            if (txtNovaSenha.Text != txtConfirmarSenha.Text)
            {
                MessageBox.Show("As senhas não coincidem!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string verificaSql = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @usuario";
                SqlCommand verificaCmd = new SqlCommand(verificaSql, conn);
                verificaCmd.Parameters.AddWithValue("@usuario", txtUsuario.Text);

                int existe = (int)verificaCmd.ExecuteScalar();

                if (existe == 0)
                {
                    MessageBox.Show("Usuário não encontrado!");
                    return;
                }

                string updateSql = "UPDATE Usuarios SET Senha = @senha WHERE Usuario = @usuario";
                SqlCommand updateCmd = new SqlCommand(updateSql, conn);
                updateCmd.Parameters.AddWithValue("@senha", txtNovaSenha.Text);
                updateCmd.Parameters.AddWithValue("@usuario", txtUsuario.Text);

                updateCmd.ExecuteNonQuery();
            }

            MessageBox.Show("Senha alterada com sucesso!");

            Form1 login = new Form1();
            login.Show();
            this.Close();
        }

    }
}
