using ComSaudeAppBLL;
using ComSaudeAppDTO;
using ComSaudeAppUI; 
using System;
using System.Windows.Forms;

namespace ComSaudeAppUI
{
    public partial class FrmCadastro : Form
    {
        public object Sessao { get; private set; }

        PacienteBLL pacienteBLL = new();
        private int? pacienteSelecionadoId = null;

        string diretorio = $@"{Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)}\transformese\usuarios";

        string diretorioImagens = $@"{Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)}";

        public FrmCadastro()
        {
            InitializeComponent();


        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnCadastrar_Click(object sender, EventArgs e)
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

            // Limpa os campos
            txtNome.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtTelefone.Text = string.Empty;
            txtCPF.Text = string.Empty;
            txtSexo.Text = string.Empty;
            pbFoto.Image = null;
            Close();
        }

        private void CboUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Não precisa colocar NADA dentro deste método
        }

        private void FrmCadastro_Load(object sender, EventArgs e)
        {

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

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

}
