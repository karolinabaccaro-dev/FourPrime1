using System;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;


namespace FourStore.Ul
{
    public partial class Form1 : Form
    {
        private string ConnectionString =
       ConfigurationManager.ConnectionStrings["ConexaoBD"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmEsqueceuSenha frm = new FrmEsqueceuSenha();
            frm.Show();
            this.Hide();
        }

        private void pictureboxlogo_Click(object sender, EventArgs e)
        {

        }

        private void PanelLogin_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LabelTitulo_Click(object sender, EventArgs e)
        {

        }





        private void linkCriarConta_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmUsuario cadastro = new FrmUsuario();
            cadastro.Show();
            this.Hide();
        }
        

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Conectado!");
        }

        private void BtnLogin_Click_1(object sender, EventArgs e)
        {
             using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"SELECT COUNT(*)
                       FROM Usuarios
                       WHERE Usuario = @usuario
                       AND Senha = @senha";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@usuario", txtNomeUsuario.Text);
                cmd.Parameters.AddWithValue("@senha", txtSenha.Text);

                int existe = (int)cmd.ExecuteScalar();

                if (existe > 0)
                {
                    FrmDashboard dash = new FrmDashboard();
                    dash.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuário ou senha inválidos");
                }
            }
        }
    }
}

