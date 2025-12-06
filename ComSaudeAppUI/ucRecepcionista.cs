using ComSaudeAppBLL;
using ComSaudeAppDTO;
using System.Data;

namespace ComSaudeAppUI
{
    public partial class ucRecepcionista : UserControl
    {
        RecepcionistaBLL recepcionistaBLL = new();
        private int? recepcionistaSelecionadoId = null;

        string diretorio = $@"{Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)}\transformese\usuarios";

        string diretorioImagens = $@"{Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)}";

        public ucRecepcionista()
        {
            InitializeComponent();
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

        private void ucRecepcionista_Load(object sender, EventArgs e)
        {
            AtualizarGrid();

        }
        private void AtualizarGrid()
        {
            dgRecepcionistas.Columns.Clear();
            dgRecepcionistas.AutoGenerateColumns = false;
            dgRecepcionistas.RowTemplate.Height = 60;
            dgRecepcionistas.AllowUserToAddRows = false;
            dgRecepcionistas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Columna de imagen
            var colFoto = new DataGridViewImageColumn
            {
                HeaderText = "Foto",
                Name = "Foto",
                DataPropertyName = "Foto",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
            };
            dgRecepcionistas.Columns.Add(colFoto);

            // Otras columnas
            dgRecepcionistas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdRecepcionista", HeaderText = "ID", Name = "IdRecepcionista" });
            dgRecepcionistas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome", Name = "Nome" });
            dgRecepcionistas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email", Name = "Email" });
            dgRecepcionistas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Telefone", HeaderText = "Telefone", Name = "Telefone" });
            dgRecepcionistas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CPF", HeaderText = "CPF", Name = "CPF" });
            dgRecepcionistas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Sexo", HeaderText = "Sexo", Name = "Sexo" });

            // Fecha con formato
            var colDataNasc = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DataNascimento",
                HeaderText = "Data Nascimento",
                Name = "DataNascimento"
            };
            colDataNasc.DefaultCellStyle.Format = "dd/MM/yyyy";
            dgRecepcionistas.Columns.Add(colDataNasc);

            // Turno
            dgRecepcionistas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Turno", HeaderText = "Turno", Name = "Turno" });

            // UrlFoto (oculto)
            dgRecepcionistas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UrlFoto", HeaderText = "UrlFoto", Name = "UrlFoto", Visible = false });

            // Obtener recepcionistas desde la BLL
            var recepcionistas = recepcionistaBLL.ListarRecepcionistas();

            // Crear DataTable
            var dt = new DataTable();
            dt.Columns.Add("Foto", typeof(Image));
            dt.Columns.Add("IdRecepcionista", typeof(int));
            dt.Columns.Add("Nome", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("Telefone", typeof(string));
            dt.Columns.Add("CPF", typeof(string));
            dt.Columns.Add("Sexo", typeof(string));
            dt.Columns.Add("DataNascimento", typeof(DateTime));
            dt.Columns.Add("Turno", typeof(string));
            dt.Columns.Add("UrlFoto", typeof(string));

            foreach (var r in recepcionistas)
            {
                Image img = null;

                if (!string.IsNullOrWhiteSpace(r.UrlFoto) && File.Exists(r.UrlFoto))
                {
                    try
                    {
                        using (var fs = new FileStream(r.UrlFoto, FileMode.Open, FileAccess.Read, FileShare.Read))
                        using (var tempImg = Image.FromStream(fs))
                        {
                            img = new Bitmap(tempImg); // Clonamos para evitar bloqueo del archivo
                        }
                    }
                    catch
                    {
                        img = null;
                    }
                }

                var row = dt.NewRow();
                row["Foto"] = (object)img ?? DBNull.Value;
                row["IdRecepcionista"] = r.IdRecepcionista;
                row["Nome"] = r.Nome ?? string.Empty;
                row["Email"] = r.Email ?? string.Empty;
                row["Telefone"] = r.Telefone ?? string.Empty;
                row["CPF"] = r.CPF ?? string.Empty;
                row["Sexo"] = r.Sexo ?? string.Empty;
                row["DataNascimento"] = r.DataNascimento != DateTime.MinValue ? (object)r.DataNascimento : DBNull.Value;
                row["Turno"] = r.Turno ?? string.Empty;
                row["UrlFoto"] = r.UrlFoto ?? string.Empty;

                dt.Rows.Add(row);
            }

            dgRecepcionistas.DataSource = dt;
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            // Nome único da imagem
            string nomeImg = $"{Guid.NewGuid().ToString("N")} - {txtNome.Text}.jpg";

            // Verifica se o diretório existe
            if (!Directory.Exists(diretorio))
            {
                Directory.CreateDirectory(diretorio);
            }

            // Caminho completo da imagem
            string UrlImagem = Path.Combine(diretorio, nomeImg);

            // Salva a imagem
            if (pbFoto.Image != null)
            {
                Image imagem = pbFoto.Image;
                imagem.Save(UrlImagem);
            }
            else
            {
                UrlImagem = null; // Nenhuma imagem selecionada
            }

            // Cria o objeto RecepcionistaDTO
            var recepcionista = new RecepcionistaDTO
            {
                Nome = txtNome.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Telefone = txtTelefone.Text.Trim(),
                CPF = txtCPF.Text.Trim(),
                Sexo = txtSexo.Text.Trim(),
                DataNascimento = dtpData.Value,
                Turno = cboTurno.Text,   // O turno vem do ComboBox
                UrlFoto = UrlImagem
            };

            // Salva no banco via BLL
            recepcionistaBLL.CadastrarRecepcionista(recepcionista);

            MessageBox.Show($"Recepcionista {recepcionista.Nome} cadastrado(a) com sucesso!");

            AtualizarGrid();

            // Limpa campos
            txtNome.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtTelefone.Text = string.Empty;
            txtCPF.Text = string.Empty;
            txtSexo.Text = string.Empty;
            cboTurno.SelectedIndex = -1;
            pbFoto.Image = null;
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgRecepcionistas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um recepcionista para excluir");
                return;
            }

            // Obtém o ID do recepcionista selecionado
            int id = Convert.ToInt32(dgRecepcionistas.SelectedRows[0].Cells["IdRecepcionista"].Value);

            // Obtém o nome
            string nome = dgRecepcionistas.SelectedRows[0].Cells["Nome"].Value.ToString();

            var confirmacao = MessageBox.Show(
                $"Tem certeza que deseja excluir o(a) recepcionista {nome}?",
                "Confirmação",
                MessageBoxButtons.YesNo);

            if (confirmacao == DialogResult.Yes)
            {
                recepcionistaBLL.ExcluirRecepcionista(id);

                MessageBox.Show($"Recepcionista {nome} removido(a) com sucesso!");
                AtualizarGrid();
            }
        }
        private void BuscarRecepcionista()
        {
            string termo = txtBusca.Text.Trim().ToLower();

            var filtrados = recepcionistaBLL.ListarRecepcionistas()
                                           .Where(r => r.Nome.ToLower().Contains(termo))
                                           .Select(r => new
                                           {
                                               r.IdRecepcionista,
                                               r.Nome,
                                               r.Email,
                                               r.Telefone,
                                               r.Sexo,
                                               r.CPF,
                                               r.DataNascimento,
                                               r.Turno,
                                               r.UrlFoto
                                           })
                                           .ToList();

            dgRecepcionistas.DataSource = filtrados;
        }

        private void btnPesquizar_Click(object sender, EventArgs e)
        {
            BuscarRecepcionista();
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            BuscarRecepcionista();
        }

        private void dgRecepcionistas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgRecepcionistas.Rows[e.RowIndex];
                var dataRow = row.DataBoundItem as DataRowView;

                if (dataRow != null)
                {
                    // Campos de texto
                    txtNome.Text = dataRow["Nome"]?.ToString();
                    txtEmail.Text = dataRow["Email"]?.ToString();
                    txtTelefone.Text = dataRow["Telefone"]?.ToString();
                    txtCPF.Text = dataRow["CPF"]?.ToString();
                    txtSexo.Text = dataRow["Sexo"]?.ToString();

                    // DataNascimento (DateTimePicker)
                    if (dataRow["DataNascimento"] != DBNull.Value)
                        dtpData.Value = Convert.ToDateTime(dataRow["DataNascimento"]);

                    // Turno (ComboBox)
                    if (dataRow["Turno"] != DBNull.Value)
                        cboTurno.Text = dataRow["Turno"].ToString();

                    // Foto
                    string caminho = dataRow["UrlFoto"]?.ToString();
                    txtFotoCaminho.Text = caminho;

                    pbFoto.Image = (!string.IsNullOrWhiteSpace(caminho) && File.Exists(caminho))
                        ? Image.FromFile(caminho)
                        : Properties.Resources.usuario; // Imagen por defecto

                    btnAtualizar.Enabled = true;
                }
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgRecepcionistas.CurrentRow == null)
                {
                    MessageBox.Show("Selecione um recepcionista na tabela.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtém o ID do recepcionista selecionado
                int id = Convert.ToInt32(dgRecepcionistas.CurrentRow.Cells["IdRecepcionista"].Value);

                string diretorio = Path.Combine(Application.StartupPath, "ImagensRecepcionistas");

                if (!Directory.Exists(diretorio))
                    Directory.CreateDirectory(diretorio);

                // Nome da imagem com ID
                string nomeImg = $"{id} - {txtEmail.Text}.jpg";
                string caminhoImagem = Path.Combine(diretorio, nomeImg);

                // Salva a imagem se existir
                if (pbFoto.Image != null)
                    pbFoto.Image.Save(caminhoImagem);

                // Monta objeto RecepcionistaDTO para atualização
                RecepcionistaDTO recepcionista = new RecepcionistaDTO
                {
                    IdRecepcionista = id,
                    Nome = txtNome.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    CPF = txtCPF.Text.Trim(),
                    Sexo = txtSexo.Text.Trim(),
                    DataNascimento = dtpData.Value,
                    Turno = cboTurno.Text,
                    UrlFoto = caminhoImagem
                };

                recepcionistaBLL.AtualizarRecepcionista(recepcionista);

                MessageBox.Show("Recepcionista atualizado(a) com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                AtualizarGrid(); // Atualiza a tabela
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar recepcionista: {ex.Message}",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
