using ComSaudeAppBLL;
using ComSaudeAppDTO;

namespace ComSaudeAppUI
{
    public partial class FrmHistorico : Form
    {
        ConsultaBLL consultaBLL = new();
        private int? consultaSelecionadoId = null;
        public FrmHistorico()
        {
            InitializeComponent();
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboAgendamento.SelectedItem == null)
                {
                    MessageBox.Show("Selecione um agendamento.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtenemos el AgendamentoId seleccionado
                int agendamentoId = (int)cboAgendamento.SelectedValue;

                // Creamos el objeto ConsultaDTO
                var consulta = new ConsultaDTO
                {
                    AgendamentoId = agendamentoId,
                    Diagnostico = txtDiagnostico.Text.Trim(),
                    Receita = txtReceita.Text.Trim(),
                    Observacoes = txtObservacoes.Text.Trim()
                };

                // Guardamos en la base de datos
                consultaBLL.CadastrarConsulta(consulta);

                MessageBox.Show("Consulta cadastrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Limpiamos los campos
                cboAgendamento.SelectedIndex = -1;
                txtDiagnostico.Text = string.Empty;
                txtReceita.Text = string.Empty;
                txtObservacoes.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao cadastrar consulta: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Close();
        }

        private void FrmHistorico_Load_1(object sender, EventArgs e)
        {
            var agendamentoList = consultaBLL.GetAgendamento();

            // Define o DataSource
            cboAgendamento.DataSource = agendamentoList;
            cboAgendamento.DisplayMember = "NomePaciente";
            cboAgendamento.ValueMember = "IdAgendamento";

            // Opcional: adiciona um placeholder
            cboAgendamento.SelectedIndex = -1;
            cboAgendamento.Text = "Selecione o tipo";
        }

        private void cboAgendamento_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
