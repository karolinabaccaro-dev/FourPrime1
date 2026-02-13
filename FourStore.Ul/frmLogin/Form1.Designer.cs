
using System.Data.SqlClient;
using System.Configuration;


namespace FourStore.Ul
{
    partial class Form1 : Form
    {

        private string connectionString =
          ConfigurationManager.ConnectionStrings["ConexaoBD"].ConnectionString;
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
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            PanelLogin = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            linkLabel1 = new LinkLabel();
            linkCriarConta = new LinkLabel();
            linkEsquecerSenha = new LinkLabel();
            BtnLogin = new Guna.UI2.WinForms.Guna2GradientTileButton();
            txtNomeUsuario = new Guna.UI2.WinForms.Guna2TextBox();
            txtSenha = new Guna.UI2.WinForms.Guna2TextBox();
            LabelTitulo = new Label();
            lblNaoMembro = new Label();
            pictureboxlogo = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            PanelLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureboxlogo).BeginInit();
            SuspendLayout();
            // 
            // PanelLogin
            // 
            PanelLogin.BorderColor = Color.DarkRed;
            PanelLogin.BorderRadius = 18;
            PanelLogin.BorderThickness = 1;
            PanelLogin.Controls.Add(linkLabel1);
            PanelLogin.Controls.Add(linkCriarConta);
            PanelLogin.Controls.Add(linkEsquecerSenha);
            PanelLogin.Controls.Add(BtnLogin);
            PanelLogin.Controls.Add(txtNomeUsuario);
            PanelLogin.Controls.Add(txtSenha);
            PanelLogin.Controls.Add(LabelTitulo);
            PanelLogin.Controls.Add(lblNaoMembro);
            PanelLogin.Controls.Add(pictureboxlogo);
            PanelLogin.CustomizableEdges = customizableEdges8;
            PanelLogin.FillColor = Color.DarkRed;
            PanelLogin.FillColor2 = Color.Black;
            PanelLogin.FillColor3 = Color.DarkRed;
            PanelLogin.FillColor4 = Color.Black;
            PanelLogin.Location = new Point(-1, -3);
            PanelLogin.Name = "PanelLogin";
            PanelLogin.ShadowDecoration.CustomizableEdges = customizableEdges9;
            PanelLogin.Size = new Size(438, 523);
            PanelLogin.TabIndex = 2;
            PanelLogin.Paint += PanelLogin_Paint;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(368, 72);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(0, 15);
            linkLabel1.TabIndex = 12;
            // 
            // linkCriarConta
            // 
            linkCriarConta.ActiveLinkColor = Color.Maroon;
            linkCriarConta.AutoSize = true;
            linkCriarConta.BackColor = Color.Transparent;
            linkCriarConta.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkCriarConta.ForeColor = Color.White;
            linkCriarConta.LinkColor = Color.White;
            linkCriarConta.Location = new Point(151, 417);
            linkCriarConta.Name = "linkCriarConta";
            linkCriarConta.Size = new Size(125, 21);
            linkCriarConta.TabIndex = 10;
            linkCriarConta.TabStop = true;
            linkCriarConta.Text = "Crie uma conta";
            linkCriarConta.VisitedLinkColor = Color.FromArgb(192, 0, 0);
            linkCriarConta.LinkClicked += linkCriarConta_LinkClicked;
            // 
            // linkEsquecerSenha
            // 
            linkEsquecerSenha.AutoSize = true;
            linkEsquecerSenha.BackColor = Color.Transparent;
            linkEsquecerSenha.DisabledLinkColor = Color.Transparent;
            linkEsquecerSenha.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkEsquecerSenha.LinkColor = Color.White;
            linkEsquecerSenha.Location = new Point(165, 293);
            linkEsquecerSenha.Name = "linkEsquecerSenha";
            linkEsquecerSenha.Size = new Size(106, 15);
            linkEsquecerSenha.TabIndex = 9;
            linkEsquecerSenha.TabStop = true;
            linkEsquecerSenha.Text = "Esqueceu  a senha";
            linkEsquecerSenha.VisitedLinkColor = Color.Gray;
            linkEsquecerSenha.LinkClicked += linkLabel1_LinkClicked;
            // 
            // BtnLogin
            // 
            BtnLogin.BackColor = Color.Transparent;
            BtnLogin.BorderRadius = 10;
            BtnLogin.CustomBorderColor = Color.Transparent;
            BtnLogin.CustomizableEdges = customizableEdges1;
            BtnLogin.DisabledState.BorderColor = Color.DarkGray;
            BtnLogin.DisabledState.CustomBorderColor = Color.DarkGray;
            BtnLogin.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            BtnLogin.DisabledState.FillColor2 = Color.FromArgb(169, 169, 169);
            BtnLogin.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            BtnLogin.FillColor = Color.Red;
            BtnLogin.FillColor2 = Color.Maroon;
            BtnLogin.Font = new Font("Segoe UI", 9F);
            BtnLogin.ForeColor = Color.White;
            BtnLogin.Location = new Point(110, 320);
            BtnLogin.Name = "BtnLogin";
            BtnLogin.ShadowDecoration.CustomizableEdges = customizableEdges2;
            BtnLogin.Size = new Size(220, 39);
            BtnLogin.TabIndex = 6;
            BtnLogin.Text = "Login";
            BtnLogin.Visible = false;
            BtnLogin.Click += BtnLogin_Click_1;
            // 
            // txtNomeUsuario
            // 
            txtNomeUsuario.BackColor = Color.Transparent;
            txtNomeUsuario.BorderColor = Color.White;
            txtNomeUsuario.BorderRadius = 7;
            txtNomeUsuario.CustomizableEdges = customizableEdges3;
            txtNomeUsuario.DefaultText = "";
            txtNomeUsuario.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtNomeUsuario.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtNomeUsuario.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtNomeUsuario.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtNomeUsuario.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtNomeUsuario.Font = new Font("Segoe UI", 9F);
            txtNomeUsuario.ForeColor = Color.Black;
            txtNomeUsuario.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtNomeUsuario.Location = new Point(110, 204);
            txtNomeUsuario.Name = "txtNomeUsuario";
            txtNomeUsuario.PlaceholderText = "Nome de Usuario";
            txtNomeUsuario.SelectedText = "";
            txtNomeUsuario.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtNomeUsuario.Size = new Size(220, 36);
            txtNomeUsuario.TabIndex = 5;
            txtNomeUsuario.TextChanged += txtNomeUsuario_TextChanged;
            // 
            // txtSenha
            // 
            txtSenha.BackColor = Color.Transparent;
            txtSenha.BorderRadius = 7;
            txtSenha.CustomizableEdges = customizableEdges5;
            txtSenha.DefaultText = "";
            txtSenha.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSenha.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSenha.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSenha.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSenha.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSenha.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenha.ForeColor = Color.Black;
            txtSenha.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSenha.Location = new Point(110, 246);
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Senha";
            txtSenha.SelectedText = "";
            txtSenha.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtSenha.Size = new Size(220, 33);
            txtSenha.TabIndex = 4;
            txtSenha.UseSystemPasswordChar = true;
            txtSenha.TextChanged += txtSenha_TextChanged;
            // 
            // LabelTitulo
            // 
            LabelTitulo.AutoSize = true;
            LabelTitulo.BackColor = Color.Transparent;
            LabelTitulo.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelTitulo.ForeColor = Color.FromArgb(192, 0, 0);
            LabelTitulo.Location = new Point(151, 21);
            LabelTitulo.Name = "LabelTitulo";
            LabelTitulo.Size = new Size(136, 32);
            LabelTitulo.TabIndex = 3;
            LabelTitulo.Text = "FourPrime";
            LabelTitulo.TextAlign = ContentAlignment.MiddleCenter;
            LabelTitulo.Click += LabelTitulo_Click;
            // 
            // lblNaoMembro
            // 
            lblNaoMembro.AutoSize = true;
            lblNaoMembro.BackColor = Color.Transparent;
            lblNaoMembro.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNaoMembro.ForeColor = Color.White;
            lblNaoMembro.Location = new Point(165, 392);
            lblNaoMembro.Name = "lblNaoMembro";
            lblNaoMembro.Size = new Size(91, 15);
            lblNaoMembro.TabIndex = 2;
            lblNaoMembro.Text = "Não tem conta?";
            lblNaoMembro.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureboxlogo
            // 
            pictureboxlogo.BackColor = Color.Transparent;
            pictureboxlogo.Image = Properties.Resources.vecteezy_user_icon_on_transparent_background_19879186;
            pictureboxlogo.ImageRotate = 0F;
            pictureboxlogo.Location = new Point(110, 21);
            pictureboxlogo.Name = "pictureboxlogo";
            pictureboxlogo.ShadowDecoration.CustomizableEdges = customizableEdges7;
            pictureboxlogo.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            pictureboxlogo.Size = new Size(224, 219);
            pictureboxlogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureboxlogo.TabIndex = 0;
            pictureboxlogo.TabStop = false;
            pictureboxlogo.Click += pictureboxlogo_Click;
            // 
            // guna2BorderlessForm1
            // 
            guna2BorderlessForm1.BorderRadius = 40;
            guna2BorderlessForm1.ContainerControl = this;
            guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(437, 520);
            Controls.Add(PanelLogin);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            PanelLogin.ResumeLayout(false);
            PanelLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureboxlogo).EndInit();
            ResumeLayout(false);
        }

        private void txtNomeUsuario_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel PanelLogin;
        private Guna.UI2.WinForms.Guna2CirclePictureBox pictureboxlogo;
        private Guna.UI2.WinForms.Guna2TextBox txtNomeUsuario;
        private Guna.UI2.WinForms.Guna2TextBox txtSenha;
        private Label LabelTitulo;
        private Label lblNaoMembro;
        private LinkLabel linkCriarConta;
        private LinkLabel linkEsquecerSenha;
        private Guna.UI2.WinForms.Guna2GradientTileButton BtnLogin;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private LinkLabel linkLabel1;
    }
}
