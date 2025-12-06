using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComSaudeAppBLL;
using static System.Collections.Specialized.BitVector32;

namespace ComSaudeAppUI
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioBLL usuarioBLL = new();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                var usuario = usuarioBLL.Login(TxtUsuario.Text, TxtSenha.Text);
                Session.UsuarioLogado = usuario;
                mdEntrar.Show($"Bem vindo(a) {Session.UsuarioLogado.Nome}");

                if (Session.UsuarioLogado.TipoUsuarioId == 1)
                {
                    FrmTelaFuncionarios frmTelaInicial = new();
                    frmTelaInicial.ShowDialog();

                }
                else if (Session.UsuarioLogado.TipoUsuarioId == 2)
                {
                    FrmMedico frmMedico = new();
                    frmMedico.ShowDialog();

                }
                else if (Session.UsuarioLogado.TipoUsuarioId == 3)
                {
                    FrmRecepcionista frmRecepcionista = new();
                    frmRecepcionista.ShowDialog();

                }
                else if (Session.UsuarioLogado.TipoUsuarioId == 4)
                {

                    FrmTelainicial frmTelainicial = new();
                    frmTelainicial.ShowDialog();
                }






            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}");
            }




        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }



        private void chkSenha_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSenha.Checked)
            {
                TxtSenha.UseSystemPasswordChar = false;
                chkSenha.Text = "Exibir";
            }
            else
            {
                TxtSenha.UseSystemPasswordChar = true;
                chkSenha.Text = "Ocultar";
            }
        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtUsuario_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
