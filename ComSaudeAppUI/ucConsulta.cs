using ComSaudeAppBLL;
using ComSaudeAppDTO;
using System.Data;

namespace ComSaudeAppUI
{
    public partial class ucConsulta : UserControl
    {
        ConsultaBLL consultaBLL = new();
        private int? consultaSelecionadoId = null;

        public ucConsulta()
        {
            InitializeComponent();
        }

        private void ucConsulta_Load(object sender, EventArgs e)
        {
            AtualizarGrid();
            var agendamentoList = consultaBLL.GetAgendamento();

            // Define o DataSource
            cboAgendamento.DataSource = agendamentoList;
            cboAgendamento.DisplayMember = "NomePaciente";
            cboAgendamento.ValueMember = "IdAgendamento";

            // Opcional: adiciona um placeholder
            cboAgendamento.SelectedIndex = -1;
            cboAgendamento.Text = "Selecione o tipo";

        }
        private void AtualizarGrid()
        {
            dgConsultas.Columns.Clear();
            dgConsultas.AutoGenerateColumns = false;
            dgConsultas.RowTemplate.Height = 60;
            dgConsultas.AllowUserToAddRows = false;
            dgConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Columnas de la consulta
            dgConsultas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdConsulta", HeaderText = "ID", Name = "IdConsulta" });
            dgConsultas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AgendamentoId", HeaderText = "Agendamento ID", Name = "AgendamentoId" });

            // Información del agendamento
            dgConsultas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NomePaciente", HeaderText = "Paciente", Name = "NomePaciente" });
            dgConsultas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DataHora", HeaderText = "Data/Hora", Name = "DataHora" });
            dgConsultas.Columns["DataHora"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            // Diagnóstico, receta y observaciones
            dgConsultas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Diagnostico", HeaderText = "Diagnóstico", Name = "Diagnostico" });
            dgConsultas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Receita", HeaderText = "Receita", Name = "Receita" });
            dgConsultas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Observacoes", HeaderText = "Observaciones", Name = "Observacoes" });

            // Obtener lista de consultas desde la BLL
            var consultas = consultaBLL.ListarConsultas(); // List<ConsultaDTO>

            // Crear DataTable
            var dt = new DataTable();
            dt.Columns.Add("IdConsulta", typeof(int));
            dt.Columns.Add("AgendamentoId", typeof(int));
            dt.Columns.Add("NomePaciente", typeof(string));
            dt.Columns.Add("DataHora", typeof(DateTime));
            dt.Columns.Add("Diagnostico", typeof(string));
            dt.Columns.Add("Receita", typeof(string));
            dt.Columns.Add("Observacoes", typeof(string));

            foreach (var c in consultas)
            {
                var row = dt.NewRow();
                row["IdConsulta"] = c.IdConsulta;
                row["AgendamentoId"] = c.AgendamentoId;
                row["NomePaciente"] = c.Agendamento?.NomePaciente ?? string.Empty;
                row["DataHora"] = c.Agendamento != null ? (object)c.Agendamento.DataHora : DBNull.Value;
                row["Diagnostico"] = c.Diagnostico ?? string.Empty;
                row["Receita"] = c.Receita ?? string.Empty;
                row["Observacoes"] = c.Observacoes ?? string.Empty;

                dt.Rows.Add(row);
            }

            dgConsultas.DataSource = dt;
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

                // Actualizamos la grilla
                AtualizarGrid();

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
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgConsultas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione uma consulta para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtém o ID da consulta selecionada
            int id = Convert.ToInt32(dgConsultas.SelectedRows[0].Cells["IdConsulta"].Value);

            // Obtém informações básicas para mostrar ao usuário (opcional)
            string infoConsulta = $"ID {id}";

            var confirmacao = MessageBox.Show(
                $"Tem certeza que deseja excluir a consulta {infoConsulta}?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                consultaBLL.ExcluirConsulta(id);

                MessageBox.Show($"Consulta {infoConsulta} removida com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AtualizarGrid(); // Atualiza a tabela
            }
        }
        private void BuscarConsulta()
        {
            string termo = txtBusca.Text.Trim().ToLower();

            // Filtramos las consultas por nombre del paciente
            var filtradas = consultaBLL.ListarConsultas()
                                       .Where(c => c.Agendamento != null && c.Agendamento.NomePaciente.ToLower().Contains(termo))
                                       .Select(c => new
                                       {
                                           c.IdConsulta,
                                           c.AgendamentoId,
                                           NomePaciente = c.Agendamento?.NomePaciente ?? string.Empty,
                                           DataHora = c.Agendamento != null ? (object)c.Agendamento.DataHora : DBNull.Value,
                                           c.Diagnostico,
                                           c.Receita,
                                           c.Observacoes
                                       })
                                       .ToList();

            dgConsultas.DataSource = filtradas;
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            BuscarConsulta();
        }

        private void btnPesquizar_Click(object sender, EventArgs e)
        {
            BuscarConsulta();
        }

        private void dgConsultas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                if (e.RowIndex < 0) return;

                var row = dgConsultas.Rows[e.RowIndex];
                var dataRow = row.DataBoundItem as DataRowView;

                if (dataRow != null)
                {
                    // Llenamos los campos de la consulta

                    cboAgendamento.SelectedValue = dataRow["AgendamentoId"] != DBNull.Value
                                                    ? Convert.ToInt32(dataRow["AgendamentoId"])
                                                    : -1;

                    txtDiagnostico.Text = dataRow["Diagnostico"]?.ToString();
                    txtReceita.Text = dataRow["Receita"]?.ToString();
                    txtObservacoes.Text = dataRow["Observacoes"]?.ToString();

                    // Si quieres, puedes habilitar la edición de fecha/hora aquí si tu DTO no tiene DateTime
                    // dtpDataHora.Value = ... (no disponible sin Agendamento completo)

                    btnAtualizar.Enabled = true;
                }
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgConsultas.CurrentRow == null)
                {
                    MessageBox.Show("Selecione uma consulta na tabela.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtém o ID da consulta selecionada
                int idConsulta = Convert.ToInt32(dgConsultas.CurrentRow.Cells["IdConsulta"].Value);

                // Verifica se foi selecionado um agendamento
                if (cboAgendamento.SelectedItem == null)
                {
                    MessageBox.Show("Selecione um agendamento.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int agendamentoId = (int)cboAgendamento.SelectedValue;

                // Monta objeto ConsultaDTO para atualização
                var consulta = new ConsultaDTO
                {
                    IdConsulta = idConsulta,
                    AgendamentoId = agendamentoId,
                    Diagnostico = txtDiagnostico.Text.Trim(),
                    Receita = txtReceita.Text.Trim(),
                    Observacoes = txtObservacoes.Text.Trim()
                };

                // Atualiza no banco de dados
                consultaBLL.AtualizarConsulta(consulta);

                MessageBox.Show("Consulta atualizada com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Atualiza a grade
                AtualizarGrid();

                // Limpa campos
                cboAgendamento.SelectedIndex = -1;
                txtDiagnostico.Text = string.Empty;
                txtReceita.Text = string.Empty;
                txtObservacoes.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar consulta: {ex.Message}",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
