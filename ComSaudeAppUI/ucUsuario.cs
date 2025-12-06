using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComSaudeAppBLL;
using ComSaudeAppDTO;

namespace ComSaudeAppUI
{
    public partial class ucUsuario : UserControl
    {
        UsuarioBLL usuarioBLL = new();
        private int? usuarioSelecionadoId = null;

        string diretorio = $@"{Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)}\transformese\usuarios";

        string diretorioImagens = $@"{Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)}";




        public ucUsuario()
        {
            InitializeComponent();

        }

        private void cboTipoUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ucUsuario_Load(object sender, EventArgs e)

        {
            AtualizarGrid();
            var tipoUsuarioList = usuarioBLL.GetTipoUsuario();

            // Define o DataSource
            cboTipoUsuario.DataSource = tipoUsuarioList;
            cboTipoUsuario.DisplayMember = "DescricaoTipoUsuario";
            cboTipoUsuario.ValueMember = "IdTipoUsuario";

            // Opcional: adiciona um placeholder
            cboTipoUsuario.SelectedIndex = -1;
            cboTipoUsuario.Text = "Selecione o tipo";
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

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            string nomeImg = $"{Guid.NewGuid().ToString("N")} - {txtNome.Text}.jpg";


            //verifica se o diretório para salvar as imagens existe.
            if (!Directory.Exists(diretorio))
            {
                //caso não exista, cria o diretório.
                Directory.CreateDirectory(diretorio);
            }

            //URL da Imagem
            string UrlImagem = Path.Combine(diretorio, nomeImg);

            Image imagem = pbFoto.Image;
            imagem.Save(UrlImagem);

            var usuario = new UsuarioDTO
            {

                Nome = txtNome.Text,
                Email = TxtEmail.Text,
                Senha = TxtSenha.Text,
                Telefone = TxtCelular.Text,
                Sexo = TxtSexo.Text,
                CPF = TxtCpf.Text,
                DataNascimento = dtpData.Value,
                TipoUsuarioId = (int)cboTipoUsuario.SelectedValue,
                UrlFoto = UrlImagem
            };

            usuarioBLL.CadastrarUsuario(usuario);

            MessageBox.Show($"Usuário {usuario.Nome} cadastrado com sucesso!");
            AtualizarGrid();


            txtNome.Text = string.Empty;
            TxtEmail.Text = string.Empty;
            TxtSenha.Text = string.Empty;

            TxtCelular.Text = string.Empty;
            TxtSexo.Text = string.Empty;
            TxtCpf.Text = string.Empty;
            cboTipoUsuario.Text = string.Empty;
            pbFoto.Image = null;

        }
        private void AtualizarGrid()
        {
            dgUsuarios.Columns.Clear();
            dgUsuarios.AutoGenerateColumns = false;
            dgUsuarios.RowTemplate.Height = 60;
            dgUsuarios.AllowUserToAddRows = false;
            dgUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Columna de imagen
            var colFoto = new DataGridViewImageColumn
            {
                HeaderText = "Foto",
                Name = "Foto",
                DataPropertyName = "Foto",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
            };
            dgUsuarios.Columns.Add(colFoto);

            // Columnas (los DataPropertyName deben coincidir exactamente con las columnas del DataTable)
            dgUsuarios.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Name = "Id" });
            dgUsuarios.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome", Name = "Nome" });
            dgUsuarios.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email", Name = "Email" });

            // No mostrar la senha en la vista (por seguridad). Si quieres, la puedes quitar o mostrar como ****
            var colSenha = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Senha",
                HeaderText = "Senha",
                Name = "Senha",
                Visible = false // ocultada por seguridad
            };
            dgUsuarios.Columns.Add(colSenha);

            dgUsuarios.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Telefone", HeaderText = "Telefone", Name = "Telefone" });
            dgUsuarios.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CPF", HeaderText = "CPF", Name = "CPF" });
            dgUsuarios.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Sexo", HeaderText = "Sexo", Name = "Sexo" });

            // Mostrar fecha con formato legible
            var colDataNasc = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DataNascimento",
                HeaderText = "DataNascimento",
                Name = "DataNascimento",
            };
            colDataNasc.DefaultCellStyle.Format = "dd/MM/yyyy";
            dgUsuarios.Columns.Add(colDataNasc);

            dgUsuarios.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TipoUsuarioId", HeaderText = "TipoUsuarioId", Name = "TipoUsuarioId" });
            dgUsuarios.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UrlFoto", HeaderText = "UrlFoto", Name = "UrlFoto", Visible = false }); // opcional ocultar la ruta

            // Obtener lista de usuarios (BLL)
            var usuarios = usuarioBLL.ListarUsuarios();

            // Crear DataTable con columnas en el mismo orden y tipos correctos
            var dt = new DataTable();
            dt.Columns.Add("Foto", typeof(Image));
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Nome", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("Senha", typeof(string));
            dt.Columns.Add("Telefone", typeof(string));
            dt.Columns.Add("CPF", typeof(string));
            dt.Columns.Add("Sexo", typeof(string));
            dt.Columns.Add("DataNascimento", typeof(DateTime));
            dt.Columns.Add("TipoUsuarioId", typeof(int));
            dt.Columns.Add("UrlFoto", typeof(string));

            foreach (var u in usuarios)
            {
                Image img = null;

                if (!string.IsNullOrWhiteSpace(u.UrlFoto) && File.Exists(u.UrlFoto))
                {
                    try
                    {
                        // Leer la imagen sin dejar el archivo bloqueado: cargar desde stream y clonar
                        using (var fs = new FileStream(u.UrlFoto, FileMode.Open, FileAccess.Read, FileShare.Read))
                        using (var tempImg = Image.FromStream(fs))
                        {
                            img = new Bitmap(tempImg); // clonamos para liberar el stream
                        }
                    }
                    catch
                    {
                        img = null; // si falla, dejamos nulo; se puede asignar imagen por defecto luego
                    }
                }



                // Agregar fila respetando el orden de columnas definido arriba
                var row = dt.NewRow();
                row["Foto"] = (object)img ?? DBNull.Value;
                row["Id"] = u.IdUsuario;
                row["Nome"] = u.Nome ?? string.Empty;
                row["Email"] = u.Email ?? string.Empty;
                row["Senha"] = u.Senha ?? string.Empty;
                row["Telefone"] = u.Telefone ?? string.Empty;
                row["CPF"] = u.CPF ?? string.Empty;
                row["Sexo"] = u.Sexo ?? string.Empty;
                row["DataNascimento"] = u.DataNascimento != DateTime.MinValue ? (object)u.DataNascimento : DBNull.Value;
                row["TipoUsuarioId"] = u.TipoUsuarioId;
                row["UrlFoto"] = u.UrlFoto ?? string.Empty;

                dt.Rows.Add(row);
            }

            dgUsuarios.DataSource = dt;
        }


        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um aluno para excluir");
                return;
            }

            int id = dgUsuarios.SelectedRows[0].Cells["Id"]
                .Value.GetHashCode();

            string nome = dgUsuarios.SelectedRows[0].Cells["Nome"].Value.ToString();

            var confirmacao = MessageBox.Show(
                $"Tem certeza que deseja excluir o aluno {nome}?",
                "Confirmação", MessageBoxButtons.YesNo);

            if (confirmacao == DialogResult.Yes)
            {
                usuarioBLL.ExcluirUsuario(id);
                MessageBox.Show($"Usuário {nome} removido com sucesso!");
                AtualizarGrid();
            }
        }
        private void BuscarUsuario()
        {
            string termo = txtBusca.Text.Trim().ToLower();

            var filtrados = usuarioBLL.ListarUsuarios()
                                    .Where(usuario => usuario.Nome.ToLower().Contains(termo))
                                    .Select(usuario => new
                                    {
                                        usuario.IdUsuario,
                                        usuario.Nome,
                                        usuario.Email,
                                        usuario.Senha,
                                        usuario.Telefone,
                                        usuario.Sexo,
                                        usuario.CPF,
                                        usuario.DataNascimento,
                                        usuario.TipoUsuarioId,
                                        usuario.UrlFoto

                                    }).ToList();

            dgUsuarios.DataSource = filtrados;
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            BuscarUsuario();
        }

        private void dgUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgUsuarios.Rows[e.RowIndex];
                var dataRow = row.DataBoundItem as DataRowView;

                if (dataRow != null)
                {

                    // Campos de texto
                    txtNome.Text = dataRow["Nome"]?.ToString();
                    TxtEmail.Text = dataRow["Email"]?.ToString();
                    TxtSenha.Text = dataRow["Senha"]?.ToString();
                    TxtCelular.Text = dataRow["Telefone"]?.ToString();
                    TxtCpf.Text = dataRow["CPF"]?.ToString();
                    TxtSexo.Text = dataRow["Sexo"]?.ToString();

                    // DataNascimento (DateTimePicker)
                    if (dataRow["DataNascimento"] != DBNull.Value)
                        dtpData.Value = Convert.ToDateTime(dataRow["DataNascimento"]);

                    // Tipo de Usuário (ComboBox)
                    if (dataRow["TipoUsuarioId"] != DBNull.Value)
                        cboTipoUsuario.SelectedValue = Convert.ToInt32(dataRow["TipoUsuarioId"]);

                    // Foto
                    string caminho = dataRow["UrlFoto"]?.ToString();
                    txtFotoCaminho.Text = caminho;

                    pbFoto.Image = (!string.IsNullOrWhiteSpace(caminho) && File.Exists(caminho))
                        ? Image.FromFile(caminho)
                        : Properties.Resources.usuario;

                    btnAtualizar.Enabled = true;
                }
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgUsuarios.CurrentRow == null)
                {
                    MessageBox.Show("Selecione um usuário na tabela.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = Convert.ToInt32(dgUsuarios.CurrentRow.Cells["Id"].Value);

                string diretorio = Path.Combine(Application.StartupPath, "ImagensUsuarios");
                if (!Directory.Exists(diretorio))
                    Directory.CreateDirectory(diretorio);

                // Gera novo nome de imagem
                string nomeImg = $"{id} - {TxtEmail.Text}.jpg";
                string caminhoImagem = Path.Combine(diretorio, nomeImg);

                // Salva a imagem do PictureBox no diretório
                if (pbFoto.Image != null)
                    pbFoto.Image.Save(caminhoImagem);

                // Atualiza o usuário
                UsuarioDTO usuario = new UsuarioDTO
                {
                    IdUsuario = id,
                    Nome = txtNome.Text.Trim(),
                    Email = TxtEmail.Text.Trim(),
                    Senha = TxtSenha.Text.Trim(),
                    Telefone = TxtCelular.Text.Trim(),
                    CPF = TxtCpf.Text.Trim(),
                    Sexo = TxtSexo.Text.Trim(),

                    // Caso DataNascimento seja DateTime:
                    DataNascimento = dtpData.Value,

                    // Caso TipoUsuarioId seja INT:
                    TipoUsuarioId = int.Parse(cboTipoUsuario.SelectedValue.ToString()),

                    UrlFoto = caminhoImagem
                };


                usuarioBLL.AtualizarUsuario(usuario);

                MessageBox.Show("Usuário atualizado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                AtualizarGrid(); // recarrega a grid com imagem real
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar usuário: {ex.Message}",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            AtualizarGrid();
        }

        private void chkSenha_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSenha.Checked)
            {
                TxtSenha.UseSystemPasswordChar = false;
                chkSenha.Text = "Ocultar";
            }
            else
            {
                TxtSenha.UseSystemPasswordChar = true;
                chkSenha.Text = "Exibir";
            }
        }
    }
}
