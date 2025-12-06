using ComSaudeAppBLL;
using ComSaudeAppDTO;
using System.Data;

namespace ComSaudeAppUI
{
    public partial class ucAgendamento : UserControl
    {
        AgendamentoBLL agendamentoBLL = new();
        private int? agendamentoSelecionadoId = null;
        public ucAgendamento()
        {
            InitializeComponent();
        }

        private void ucAgendamento_Load(object sender, EventArgs e)
        {
            AtualizarGrid();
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
        private void AtualizarGrid()
        {
            dgAgendamentos.Columns.Clear();
            dgAgendamentos.AutoGenerateColumns = false;
            dgAgendamentos.RowTemplate.Height = 60;
            dgAgendamentos.AllowUserToAddRows = false;
            dgAgendamentos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Colunas
            dgAgendamentos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdAgendamento", HeaderText = "ID", Name = "IdAgendamento" });
            dgAgendamentos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NomePaciente", HeaderText = "Paciente", Name = "NomePaciente" });
            dgAgendamentos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MedicoId", HeaderText = "ID Médico", Name = "MedicoId" });
            dgAgendamentos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NomeRecepcionista", HeaderText = "Recepcionista", Name = "NomeRecepcionista" });

            // DataHora con formato
            var colDataHora = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DataHora",
                HeaderText = "Data e Hora",
                Name = "DataHora"
            };
            colDataHora.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgAgendamentos.Columns.Add(colDataHora);

            // Motivo
            dgAgendamentos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Motivo", HeaderText = "Motivo", Name = "Motivo" });

            // Obtener la lista de agendamentos desde la BLL
            var agendamentos = agendamentoBLL.ListarAgendamentos();

            // Crear DataTable con columnas en el mismo orden y tipos correctos
            var dt = new DataTable();
            dt.Columns.Add("IdAgendamento", typeof(int));
            dt.Columns.Add("NomePaciente", typeof(string));
            dt.Columns.Add("MedicoId", typeof(int));
            dt.Columns.Add("NomeRecepcionista", typeof(string));
            dt.Columns.Add("DataHora", typeof(DateTime));
            dt.Columns.Add("Motivo", typeof(string));

            foreach (var a in agendamentos)
            {
                var row = dt.NewRow();
                row["IdAgendamento"] = a.IdAgendamento;
                row["NomePaciente"] = a.NomePaciente ?? string.Empty;
                row["MedicoId"] = a.MedicoId;
                row["NomeRecepcionista"] = a.NomeRecepcionista ?? string.Empty;
                row["DataHora"] = a.DataHora != DateTime.MinValue ? (object)a.DataHora : DBNull.Value;
                row["Motivo"] = a.Motivo ?? string.Empty;

                dt.Rows.Add(row);
            }

            dgAgendamentos.DataSource = dt;
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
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
                AtualizarGrid();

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
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgAgendamentos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um agendamento para excluir");
                return;
            }

            // Obtém o ID do agendamento selecionado
            int id = Convert.ToInt32(dgAgendamentos.SelectedRows[0].Cells["IdAgendamento"].Value);

            // Obtém o nome do paciente
            string nomePaciente = dgAgendamentos.SelectedRows[0].Cells["NomePaciente"].Value.ToString();

            var confirmacao = MessageBox.Show(
                $"Tem certeza que deseja excluir o agendamento de {nomePaciente}?",
                "Confirmação",
                MessageBoxButtons.YesNo);

            if (confirmacao == DialogResult.Yes)
            {
                agendamentoBLL.ExcluirAgendamento(id);

                MessageBox.Show($"Agendamento de {nomePaciente} removido com sucesso!");
                AtualizarGrid(); // Atualiza a tabela de agendamentos
            }
        }
        private void BuscarAgendamento()
        {
            string termo = txtBusca.Text.Trim().ToLower();

            var filtrados = agendamentoBLL.ListarAgendamentos()
                .Where(a => a.NomePaciente.ToLower().Contains(termo))
                .Select(a => new
                {
                    a.IdAgendamento,
                    a.NomePaciente,
                    a.MedicoId,
                    NomeMedico = a.Medico?.Nome ?? string.Empty, // se disponível
                    a.NomeRecepcionista,
                    a.DataHora,
                    a.Motivo
                })
                .ToList();

            dgAgendamentos.DataSource = filtrados;
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            BuscarAgendamento();
        }

        private void btnPesquizar_Click(object sender, EventArgs e)
        {
            BuscarAgendamento();
        }

        private void dgAgendamentos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgAgendamentos.Rows[e.RowIndex];
                var dataRow = row.DataBoundItem as DataRowView;

                if (dataRow != null)
                {
                    // Campos de texto
                    txtNomePaciente.Text = dataRow["NomePaciente"]?.ToString();
                    txtRecepcionista.Text = dataRow["NomeRecepcionista"]?.ToString();
                    txtMotivo.Text = dataRow["Motivo"]?.ToString();

                    // Fecha y hora (DateTimePicker)
                    if (dataRow["DataHora"] != DBNull.Value)
                        dtpDataHora.Value = Convert.ToDateTime(dataRow["DataHora"]);

                    // ID del médico (ComboBox de médicos)
                    if (dataRow["MedicoId"] != DBNull.Value)
                        cboMedico.SelectedValue = Convert.ToInt32(dataRow["MedicoId"]);

                    btnAtualizar.Enabled = true;
                }
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgAgendamentos.CurrentRow == null)
                {
                    MessageBox.Show("Selecione um agendamento na tabela.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtém ID do agendamento selecionado
                int id = Convert.ToInt32(dgAgendamentos.CurrentRow.Cells["IdAgendamento"].Value);

                // Monta objeto AgendamentoDTO para atualização
                AgendamentoDTO agendamento = new AgendamentoDTO
                {
                    IdAgendamento = id,
                    NomePaciente = txtNomePaciente.Text.Trim(),
                    NomeRecepcionista = txtRecepcionista.Text.Trim(),
                    MedicoId = int.Parse(cboMedico.SelectedValue.ToString()),
                    DataHora = dtpDataHora.Value,
                    Motivo = txtMotivo.Text.Trim()
                };

                agendamentoBLL.AtualizarAgendamento(agendamento);

                MessageBox.Show("Agendamento atualizado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                AtualizarGrid(); // Atualiza a tabela
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar agendamento: {ex.Message}",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    
    }
}
