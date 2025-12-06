using ComSaudeAppBLL;
using ComSaudeAppDTO;
using System.Data;

namespace ComSaudeAppUI
{
    public partial class ucMedico : UserControl
    {
        MedicoBLL medicoBLL = new();
        private int? medicoSelecionadoId = null;

        string diretorio = $@"{Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)}\transformese\usuarios";

        string diretorioImagens = $@"{Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)}";

        public ucMedico()
        {
            InitializeComponent();
        }

        private void ucMedico_Load(object sender, EventArgs e)
        {
            AtualizarGrid();
            var especialidadeList = medicoBLL.GetEspecialidade();

            // Define o DataSource
            cboEspecialidade.DataSource = especialidadeList;
            cboEspecialidade.DisplayMember = "Descricao";
            cboEspecialidade.ValueMember = "IdEspecialidade";

            // Opcional: adiciona um placeholder
            cboEspecialidade.SelectedIndex = -1;
            cboEspecialidade.Text = "Selecione o tipo";
        }
        private void AtualizarGrid()
        {
            dgMedicos.Columns.Clear();
            dgMedicos.AutoGenerateColumns = false;
            dgMedicos.RowTemplate.Height = 60;
            dgMedicos.AllowUserToAddRows = false;
            dgMedicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Columna de imagen
            var colFoto = new DataGridViewImageColumn
            {
                HeaderText = "Foto",
                Name = "Foto",
                DataPropertyName = "Foto",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
            };
            dgMedicos.Columns.Add(colFoto);

            // Otras columnas
            dgMedicos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdMedico", HeaderText = "ID", Name = "IdMedico" });
            dgMedicos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome", Name = "Nome" });
            dgMedicos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email", Name = "Email" });

            // Telefone
            dgMedicos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Telefone", HeaderText = "Telefone", Name = "Telefone" });

            // CPF / Sexo
            dgMedicos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CPF", HeaderText = "CPF", Name = "CPF" });
            dgMedicos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Sexo", HeaderText = "Sexo", Name = "Sexo" });

            // Fecha con formato
            var colDataNasc = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DataNascimento",
                HeaderText = "DataNascimento",
                Name = "DataNascimento"
            };
            colDataNasc.DefaultCellStyle.Format = "dd/MM/yyyy";
            dgMedicos.Columns.Add(colDataNasc);

            // Especialidade (mostrar descricao)
            dgMedicos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Especialidade", HeaderText = "Especialidade", Name = "Especialidade" });

            // EspecialidadeId (opcional, se quieres mostrar el id)
            dgMedicos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EspecialidadeId", HeaderText = "EspecialidadeId", Name = "EspecialidadeId", Visible = false });

            // UrlFoto (oculto)
            dgMedicos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UrlFoto", HeaderText = "UrlFoto", Name = "UrlFoto", Visible = false });

            // Obtener la lista de médicos desde la BLL
            var medicos = medicoBLL.ListarMedicos();

            // Crear DataTable con columnas en el mismo orden y tipos correctos
            var dt = new DataTable();
            dt.Columns.Add("Foto", typeof(Image));
            dt.Columns.Add("IdMedico", typeof(int));
            dt.Columns.Add("Nome", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("Telefone", typeof(string));
            dt.Columns.Add("CPF", typeof(string));
            dt.Columns.Add("Sexo", typeof(string));
            dt.Columns.Add("DataNascimento", typeof(DateTime));
            dt.Columns.Add("Especialidade", typeof(string));     // aqui guardamos a descrição da especialidade
            dt.Columns.Add("EspecialidadeId", typeof(int));
            dt.Columns.Add("UrlFoto", typeof(string));

            foreach (var m in medicos)
            {
                Image img = null;

                if (!string.IsNullOrWhiteSpace(m.UrlFoto) && File.Exists(m.UrlFoto))
                {
                    try
                    {
                        using (var fs = new FileStream(m.UrlFoto, FileMode.Open, FileAccess.Read, FileShare.Read))
                        using (var tempImg = Image.FromStream(fs))
                        {
                            img = new Bitmap(tempImg); // clonamos para não manter o arquivo bloqueado
                        }
                    }
                    catch
                    {
                        img = null;
                    }
                }

                var row = dt.NewRow();
                row["Foto"] = (object)img ?? DBNull.Value;
                row["IdMedico"] = m.IdMedico;
                row["Nome"] = m.Nome ?? string.Empty;
                row["Email"] = m.Email ?? string.Empty;
                row["Telefone"] = m.Telefone ?? string.Empty;
                row["CPF"] = m.CPF ?? string.Empty;
                row["Sexo"] = m.Sexo ?? string.Empty;
                row["DataNascimento"] = m.DataNascimento != DateTime.MinValue ? (object)m.DataNascimento : DBNull.Value;
                // si la especialidade está cargada, mostramos la descripcion; si no, cadena vacía
                row["Especialidade"] = m.Especialidade?.Descricao ?? string.Empty;
                row["EspecialidadeId"] = m.EspecialidadeId;
                row["UrlFoto"] = m.UrlFoto ?? string.Empty;

                dt.Rows.Add(row);
            }

            dgMedicos.DataSource = dt;
        }

        private void btnCadastrar_Click(object sender, EventArgs e)

        {
            string nomeImg = $"{Guid.NewGuid().ToString("N")} - {txtNome.Text}.jpg";

            // Verifica se o diretório para salvar as imagens existe.
            if (!Directory.Exists(diretorio))
            {
                Directory.CreateDirectory(diretorio);
            }

            // Caminho da imagem
            string UrlImagem = Path.Combine(diretorio, nomeImg);

            // Salva a imagem do PictureBox
            if (pbFoto.Image != null)
            {
                Image imagem = pbFoto.Image;
                imagem.Save(UrlImagem);
            }
            else
            {
                UrlImagem = null; // Caso não tenha imagem
            }

            // Cria objeto MedicoDTO
            var medico = new MedicoDTO
            {
                Nome = txtNome.Text,
                Email = txtEmail.Text,
                Telefone = txtCelular.Text,
                CPF = txtCpf.Text,
                Sexo = txtSexo.Text,
                DataNascimento = dtpData.Value,
                EspecialidadeId = (int)cboEspecialidade.SelectedValue,
                UrlFoto = UrlImagem
            };

            // Salva no banco
            medicoBLL.CadastrarMedico(medico);

            MessageBox.Show($"Médico {medico.Nome} cadastrado com sucesso!");
            AtualizarGrid();

            // Limpa os campos
            txtNome.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtCelular.Text = string.Empty;
            txtCpf.Text = string.Empty;
            txtSexo.Text = string.Empty;
            cboEspecialidade.SelectedIndex = -1;
            pbFoto.Image = null;
        }


        private void pbFoto_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(diretorio))
            {
                Directory.CreateDirectory(diretorio);
            }

            OpenFileDialog openFileDialog = new();
            openFileDialog.InitialDirectory = diretorioImagens;
            openFileDialog.Filter = "Arquivos de imagens |*.jpg;*.jpeg;*.png;*.gif";
            openFileDialog.Title = "Escolha a imagem e se transforme";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string nomeArquivoImagem = openFileDialog.FileName;

                //Exibe a imagem escolhida no pictureBox
                pbFoto.Image = Image.FromFile(nomeArquivoImagem);

                //Salva o caminho da foto
                txtFotoCaminho.Text = nomeArquivoImagem;
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgMedicos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um médico para excluir");
                return;
            }

            // Obtém o ID do médico selecionado
            int id = Convert.ToInt32(dgMedicos.SelectedRows[0].Cells["IdMedico"].Value);

            // Obtém o nome do médico
            string nome = dgMedicos.SelectedRows[0].Cells["Nome"].Value.ToString();

            var confirmacao = MessageBox.Show(
                $"Tem certeza que deseja excluir o médico {nome}?",
                "Confirmação",
                MessageBoxButtons.YesNo);

            if (confirmacao == DialogResult.Yes)
            {
                medicoBLL.ExcluirMedico(id);

                MessageBox.Show($"Médico {nome} removido com sucesso!");
                AtualizarGrid();
            }
        }
        private void BuscarMedico()
        {
            string termo = txtBusca.Text.Trim().ToLower();

            var filtrados = medicoBLL.ListarMedicos()
                                    .Where(medico => medico.Nome.ToLower().Contains(termo))
                                    .Select(medico => new
                                    {
                                        medico.IdMedico,
                                        medico.Nome,
                                        medico.Email,
                                        medico.Telefone,
                                        medico.Sexo,
                                        medico.CPF,
                                        medico.DataNascimento,
                                        medico.EspecialidadeId,
                                        medico.UrlFoto
                                    })
                                    .ToList();

            dgMedicos.DataSource = filtrados;
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            BuscarMedico();
        }

        private void btnPesquizar_Click(object sender, EventArgs e)
        {
            BuscarMedico();
        }

        private void dgMedicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgMedicos.Rows[e.RowIndex];
                var dataRow = row.DataBoundItem as DataRowView;

                if (dataRow != null)
                {
                    // Campos de texto
                    txtNome.Text = dataRow["Nome"]?.ToString();
                    txtEmail.Text = dataRow["Email"]?.ToString();
                    txtCelular.Text = dataRow["Telefone"]?.ToString();
                    txtCpf.Text = dataRow["CPF"]?.ToString();
                    txtSexo.Text = dataRow["Sexo"]?.ToString();

                    // DataNascimento (DateTimePicker)
                    if (dataRow["DataNascimento"] != DBNull.Value)
                        dtpData.Value = Convert.ToDateTime(dataRow["DataNascimento"]);

                    // Especialidade (ComboBox)
                    if (dataRow["EspecialidadeId"] != DBNull.Value)
                        cboEspecialidade.SelectedValue = Convert.ToInt32(dataRow["EspecialidadeId"]);

                    // Foto (UrlFoto)
                    string caminho = dataRow["UrlFoto"]?.ToString();
                    txtFotoCaminho.Text = caminho;

                    pbFoto.Image = (!string.IsNullOrWhiteSpace(caminho) && File.Exists(caminho))
                        ? Image.FromFile(caminho)
                        : Properties.Resources.usuario;  // Imagen por defecto (ajusta si necesitas)

                    btnAtualizar.Enabled = true;
                }
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgMedicos.CurrentRow == null)
                {
                    MessageBox.Show("Selecione um médico na tabela.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtém ID da linha selecionada
                int id = Convert.ToInt32(dgMedicos.CurrentRow.Cells["IdMedico"].Value);

                string diretorio = Path.Combine(Application.StartupPath, "ImagensMedicos");

                if (!Directory.Exists(diretorio))
                    Directory.CreateDirectory(diretorio);

                // Nome da imagem com ID
                string nomeImg = $"{id} - {txtEmail.Text}.jpg";
                string caminhoImagem = Path.Combine(diretorio, nomeImg);

                // Salva imagem se existir
                if (pbFoto.Image != null)
                    pbFoto.Image.Save(caminhoImagem);

                // Monta objeto MedicoDTO para atualização
                MedicoDTO medico = new MedicoDTO
                {
                    IdMedico = id,
                    Nome = txtNome.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Telefone = txtCelular.Text.Trim(),
                    CPF = txtCpf.Text.Trim(),
                    Sexo = txtSexo.Text.Trim(),
                    DataNascimento = dtpData.Value,
                    EspecialidadeId = int.Parse(cboEspecialidade.SelectedValue.ToString()),
                    UrlFoto = caminhoImagem
                };

                medicoBLL.AtualizarMedico(medico);

                MessageBox.Show("Médico atualizado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                AtualizarGrid(); // Atualiza a tabela
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar médico: {ex.Message}",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}
