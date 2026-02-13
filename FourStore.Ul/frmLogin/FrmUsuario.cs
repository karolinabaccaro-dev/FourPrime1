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
    public partial class FrmUsuario : Form
    {
        private string connectionString;

        public FrmUsuario()
        {
            InitializeComponent();
        }

        private void FrmUsuario_Load(object sender, EventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "" || txtInserirSenha.Text == "" || txtConfirmarSenha.Text == "")
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            if (txtInserirSenha.Text != txtConfirmarSenha.Text)
            {
                MessageBox.Show("As senhas não coincidem!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // 🔍 Verificar se usuário já existe
                string verificaSql = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @usuario";
                SqlCommand verificaCmd = new SqlCommand(verificaSql, conn);
                verificaCmd.Parameters.AddWithValue("@usuario", txtUsuario.Text);

                int existe = (int)verificaCmd.ExecuteScalar();

                if (existe > 0)
                {
                    MessageBox.Show("Este usuário já existe!");
                    return;
                }

                // ✅ Inserir novo usuário
                string insertSql = @"INSERT INTO Usuarios (Usuario, Senha)
                             VALUES (@usuario, @senha)";

                SqlCommand insertCmd = new SqlCommand(insertSql, conn);
                insertCmd.Parameters.AddWithValue("@usuario", txtUsuario.Text);
                insertCmd.Parameters.AddWithValue("@senha", txtInserirSenha.Text);

                insertCmd.ExecuteNonQuery();
            }

            MessageBox.Show("Usuário cadastrado com sucesso!");

            Form1 login = new Form1();
            login.Show();
            this.Close();
        }
        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtConfirmarSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }

    }
}

