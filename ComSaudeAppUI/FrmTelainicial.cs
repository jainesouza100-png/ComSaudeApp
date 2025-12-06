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
    public partial class FrmTelainicial : Form
    {
        public FrmTelainicial()
        {
            InitializeComponent();
        }

     

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            Close();
        }



        private void BtnArea_Click(object sender, EventArgs e)
        {
            FrmHistorico telaLogin = new();
            telaLogin.ShowDialog();

        }

       
        private void BtnAgenda_Click(object sender, EventArgs e)
        {
            FrmAgendamento telaLogin = new();
            telaLogin.ShowDialog();
        }

        private void FrmTelainicial_Load(object sender, EventArgs e)
        {

        }

      
    }
}
