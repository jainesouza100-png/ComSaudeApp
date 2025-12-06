using ComSaudeAppBLL;
using ComSaudeAppDTO;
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
    public partial class ucPaciente : UserControl
    {
        PacienteBLL pacienteBLL = new();
        private int? pacienteSelecionadoId = null;

        string diretorio = $@"{Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)}\transformese\usuarios";

        string diretorioImagens = $@"{Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)}";
        public ucPaciente()
        {
            InitializeComponent();
        }

        private void ucPaciente_Load(object sender, EventArgs e)
        {

            AtualizarGrid();
        }
        private void AtualizarGrid()
        {
            dgPacientes.Columns.Clear();
            dgPacientes.AutoGenerateColumns = false;
            dgPacientes.RowTemplate.Height = 60;
            dgPacientes.AllowUserToAddRows = false;
            dgPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Columna de imagen
            var colFoto = new DataGridViewImageColumn
            {
                HeaderText = "Foto",
                Name = "Foto",
                DataPropertyName = "Foto",
                ImageLayout = DataGridViewImageCellLayout.Zoom
            };
            dgPacientes.Columns.Add(colFoto);

            // Otras columnas
            dgPacientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdPaciente", HeaderText = "ID", Name = "IdPaciente" });
            dgPacientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome", Name = "Nome" });
            dgPacientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email", Name = "Email" });
            dgPacientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Telefone", HeaderText = "Telefone", Name = "Telefone" });
            dgPacientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CPF", HeaderText = "CPF", Name = "CPF" });
            dgPacientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Sexo", HeaderText = "Sexo", Name = "Sexo" });

            // Fecha con formato
            var colDataNasc = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DataNascimento",
                HeaderText = "DataNascimento",
                Name = "DataNascimento"
            };
            colDataNasc.DefaultCellStyle.Format = "dd/MM/yyyy";
            dgPacientes.Columns.Add(colDataNasc);

            // UrlFoto (oculto)
            dgPacientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UrlFoto", HeaderText = "UrlFoto", Name = "UrlFoto", Visible = false });

            // Obtener lista de pacientes desde la BLL
            var pacientes = pacienteBLL.ListarPacientes();

            // Crear DataTable
            var dt = new DataTable();
            dt.Columns.Add("Foto", typeof(Image));
            dt.Columns.Add("IdPaciente", typeof(int));
            dt.Columns.Add("Nome", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("Telefone", typeof(string));
            dt.Columns.Add("CPF", typeof(string));
            dt.Columns.Add("Sexo", typeof(string));
            dt.Columns.Add("DataNascimento", typeof(DateTime));
            dt.Columns.Add("UrlFoto", typeof(string));

            foreach (var p in pacientes)
            {
                Image img = null;

                if (!string.IsNullOrWhiteSpace(p.UrlFoto) && File.Exists(p.UrlFoto))
                {
                    try
                    {
                        using (var fs = new FileStream(p.UrlFoto, FileMode.Open, FileAccess.Read, FileShare.Read))
                        using (var tempImg = Image.FromStream(fs))
                        {
                            img = new Bitmap(tempImg); // Clonamos para no bloquear archivo
                        }
                    }
                    catch
                    {
                        img = null;
                    }
                }

                var row = dt.NewRow();
                row["Foto"] = (object)img ?? DBNull.Value;
                row["IdPaciente"] = p.IdPaciente;
                row["Nome"] = p.Nome ?? string.Empty;
                row["Email"] = p.Email ?? string.Empty;
                row["Telefone"] = p.Telefone ?? string.Empty;
                row["CPF"] = p.CPF ?? string.Empty;
                row["Sexo"] = p.Sexo ?? string.Empty;
                row["DataNascimento"] = p.DataNascimento != DateTime.MinValue ? (object)p.DataNascimento : DBNull.Value;
                row["UrlFoto"] = p.UrlFoto ?? string.Empty;

                dt.Rows.Add(row);
            }

            dgPacientes.DataSource = dt;
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            string nomeImg = $"{Guid.NewGuid().ToString("N")} - {txtNome.Text}.jpg";

            // Verifica se o diretório para salvar as imagens existe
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

            // Cria objeto PacienteDTO
            var paciente = new PacienteDTO
            {
                Nome = txtNome.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Telefone = txtTelefone.Text.Trim(),
                CPF = txtCPF.Text.Trim(),
                Sexo = txtSexo.Text.Trim(),
                DataNascimento = dtpData.Value,
                UrlFoto = UrlImagem
            };

            // Salva no banco
            pacienteBLL.CadastrarPaciente(paciente);

            MessageBox.Show($"Paciente {paciente.Nome} cadastrado com sucesso!");
            AtualizarGrid();

            // Limpa os campos
            txtNome.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtTelefone.Text = string.Empty;
            txtCPF.Text = string.Empty;
            txtSexo.Text = string.Empty;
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
            if (dgPacientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um paciente para excluir");
                return;
            }

            // Obtém o ID do paciente selecionado
            int id = Convert.ToInt32(dgPacientes.SelectedRows[0].Cells["IdPaciente"].Value);

            // Obtém o nome do paciente
            string nome = dgPacientes.SelectedRows[0].Cells["Nome"].Value.ToString();

            var confirmacao = MessageBox.Show(
                $"Tem certeza que deseja excluir o paciente {nome}?",
                "Confirmação",
                MessageBoxButtons.YesNo);

            if (confirmacao == DialogResult.Yes)
            {
                pacienteBLL.ExcluirPaciente(id);

                MessageBox.Show($"Paciente {nome} removido com sucesso!");
                AtualizarGrid();
            }
        }
        private void BuscarPaciente()
        {
            string termo = txtBusca.Text.Trim().ToLower();

            var filtrados = pacienteBLL.ListarPacientes()
                                        .Where(paciente => paciente.Nome.ToLower().Contains(termo))
                                        .Select(paciente => new
                                        {
                                            paciente.IdPaciente,
                                            paciente.Nome,
                                            paciente.Email,
                                            paciente.Telefone,
                                            paciente.Sexo,
                                            paciente.CPF,
                                            paciente.DataNascimento,
                                            paciente.UrlFoto
                                        })
                                        .ToList();

            dgPacientes.DataSource = filtrados;
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            BuscarPaciente();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            BuscarPaciente();
        }

        private void dgPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgPacientes.Rows[e.RowIndex];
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

                    // Foto (UrlFoto)
                    string caminho = dataRow["UrlFoto"]?.ToString();
                    txtFotoCaminho.Text = caminho;

                    pbFoto.Image = (!string.IsNullOrWhiteSpace(caminho) && File.Exists(caminho))
                        ? Image.FromFile(caminho)
                        : Properties.Resources.usuario;  // Imagen por defecto

                    btnAtualizar.Enabled = true;
                }
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgPacientes.CurrentRow == null)
                {
                    MessageBox.Show("Selecione um paciente na tabela.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtém ID da linha selecionada
                int id = Convert.ToInt32(dgPacientes.CurrentRow.Cells["IdPaciente"].Value);

                string diretorio = Path.Combine(Application.StartupPath, "ImagensPacientes");

                if (!Directory.Exists(diretorio))
                    Directory.CreateDirectory(diretorio);

                // Nome da imagem com ID
                string nomeImg = $"{id} - {txtEmail.Text}.jpg";
                string caminhoImagem = Path.Combine(diretorio, nomeImg);

                // Salva imagem se existir
                if (pbFoto.Image != null)
                    pbFoto.Image.Save(caminhoImagem);

                // Monta objeto PacienteDTO para atualização
                PacienteDTO paciente = new PacienteDTO
                {
                    IdPaciente = id,
                    Nome = txtNome.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    CPF = txtCPF.Text.Trim(),
                    Sexo = txtSexo.Text.Trim(),
                    DataNascimento = dtpData.Value,
                    UrlFoto = caminhoImagem
                };

                pacienteBLL.AtualizarPaciente(paciente);

                MessageBox.Show("Paciente atualizado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                AtualizarGrid(); // Atualiza a tabela
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar paciente: {ex.Message}",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgPacientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
