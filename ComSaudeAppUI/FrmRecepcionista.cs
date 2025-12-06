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
    public partial class FrmRecepcionista : Form
    {
        public FrmRecepcionista()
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
        private void Paciente_Click(object sender, EventArgs e)
        {
            panelConteudo.Controls.Clear();
            AbrirUserControl(new ucPaciente());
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

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
