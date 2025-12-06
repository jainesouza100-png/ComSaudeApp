using ComSaudeAppBLL;
using ComSaudeAppDTO;

namespace ComSaudeAppUI
{
    public partial class FrmAgendamento : Form
    {
        AgendamentoBLL agendamentoBLL = new();
        private int? agendamentoSelecionadoId = null;
        public FrmAgendamento()
        {
            InitializeComponent();
        }


        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void BtnAgendar_Click(object sender, EventArgs e)
        {
            try
            {
                // Crear objeto AgendamentoDTO
                var agendamento = new AgendamentoDTO
                {
                    NomePaciente = txtNomePaciente.Text.Trim(),
                    MedicoId = (int)cboMedico.SelectedValue,
                    NomeRecepcionista = txtRecepcionista.Text.Trim(),
                    DataHora = dtpDataHora.Value,
                    Motivo = txtMotivo.Text.Trim()
                };

                // Salva no banco
                agendamentoBLL.CadastrarAgendamento(agendamento);

                MessageBox.Show($"Agendamento para {agendamento.NomePaciente} cadastrado com sucesso!");
               

                // Limpa os campos
                txtNomePaciente.Text = string.Empty;
                cboMedico.SelectedIndex = -1;
                txtRecepcionista.Text = string.Empty;
                dtpDataHora.Value = DateTime.Now;
                txtMotivo.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao cadastrar agendamento: {ex.Message}");
            }
            Close();
        }


        private void FrmAgendamento_Load(object sender, EventArgs e)
        {
            var medicoList = agendamentoBLL.GetMedico();

            // Define o DataSource
            cboMedico.DataSource = medicoList;
            cboMedico.DisplayMember = "EspecialidadeId";
            cboMedico.DisplayMember = "Nome";
            cboMedico.ValueMember = "IdMedico";

            // Opcional: adiciona um placeholder
            cboMedico.SelectedIndex = -1;
            cboMedico.Text = "Selecione o tipo";
        }
    }
}

       
      

     

   






          

