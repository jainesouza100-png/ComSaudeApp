using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComSaudeAppUI
{
    public partial class FrmTelaFuncionarios : Form
    {
        public FrmTelaFuncionarios()
        {
            InitializeComponent();
        }


        private void AbrirUserControl(UserControl uc)
        {
            //Limpa o que tiver no painel
            panelConteudo.Controls.Clear();

            // Configura o novo User Control
            uc.Dock = DockStyle.Fill;

            panelConteudo.Controls.Add(uc);
        }

        private void BtnInicio_Click(object sender, EventArgs e)
        {

        }

        private void BtnUsuario_Click(object sender, EventArgs e)
        {
            panelConteudo.Controls.Clear();
            AbrirUserControl(new ucUsuario());

        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnMedico_Click(object sender, EventArgs e)
        {
            panelConteudo.Controls.Clear();
            AbrirUserControl(new ucMedico());
        }

        private void btnRecepcionista_Click(object sender, EventArgs e)
        {
            panelConteudo.Controls.Clear();
            AbrirUserControl(new ucRecepcionista());
        }

        private void Paciente_Click(object sender, EventArgs e)
        {
            panelConteudo.Controls.Clear();
            AbrirUserControl(new ucPaciente());
        }

        private void FrmTelaFuncionarios_Load(object sender, EventArgs e)
        {

        }

        private void BtnAgendamento_Click(object sender, EventArgs e)
        {
            panelConteudo.Controls.Clear();
            AbrirUserControl(new ucAgendamento());
        }

        private void BtnConsulta_Click(object sender, EventArgs e)
        {
            panelConteudo.Controls.Clear();
            AbrirUserControl(new ucConsulta());
        }
    }
}
