namespace ComSaudeAppUI
{
    partial class FrmRecepcionista
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            btnFechar = new Guna.UI2.WinForms.Guna2CircleButton();
            pictureBox1 = new PictureBox();
            pictureBox4 = new PictureBox();
            label1 = new Label();
            panelConteudo = new Guna.UI2.WinForms.Guna2Panel();
            BtnConsulta = new Guna.UI2.WinForms.Guna2Button();
            BtnAgendamento = new Guna.UI2.WinForms.Guna2Button();
            Paciente = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            guna2BorderlessForm1.ContainerControl = this;
            guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.coracao_21;
            pictureBox3.Location = new Point(616, 5);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(70, 50);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 23;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.logo1;
            pictureBox2.Location = new Point(416, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(150, 32);
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox2.TabIndex = 22;
            pictureBox2.TabStop = false;
            // 
            // btnFechar
            // 
            btnFechar.DisabledState.BorderColor = Color.DarkGray;
            btnFechar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnFechar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnFechar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnFechar.FillColor = Color.FromArgb(185, 228, 201);
            btnFechar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFechar.ForeColor = Color.White;
            btnFechar.Location = new Point(1152, 0);
            btnFechar.Name = "btnFechar";
            btnFechar.ShadowDecoration.CustomizableEdges = customizableEdges9;
            btnFechar.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            btnFechar.Size = new Size(28, 28);
            btnFechar.TabIndex = 21;
            btnFechar.Text = "X";
            btnFechar.Click += btnFechar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.tela_verde;
            pictureBox1.Location = new Point(-9, 61);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1189, 823);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.icons8_recepção_99;
            pictureBox4.Location = new Point(35, 12);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(115, 95);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 71;
            pictureBox4.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Display", 15.7499981F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(185, 228, 201);
            label1.Location = new Point(35, 110);
            label1.Name = "label1";
            label1.Size = new Size(131, 30);
            label1.TabIndex = 70;
            label1.Text = "Recepcionista";
            // 
            // panelConteudo
            // 
            panelConteudo.CustomizableEdges = customizableEdges3;
            panelConteudo.Location = new Point(104, 154);
            panelConteudo.Name = "panelConteudo";
            panelConteudo.ShadowDecoration.CustomizableEdges = customizableEdges4;
            panelConteudo.Size = new Size(969, 691);
            panelConteudo.TabIndex = 69;
            // 
            // BtnConsulta
            // 
            BtnConsulta.CustomizableEdges = customizableEdges5;
            BtnConsulta.DisabledState.BorderColor = Color.DarkGray;
            BtnConsulta.DisabledState.CustomBorderColor = Color.DarkGray;
            BtnConsulta.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            BtnConsulta.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            BtnConsulta.FillColor = Color.FromArgb(185, 228, 201);
            BtnConsulta.Font = new Font("Sitka Display", 14.2499981F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            BtnConsulta.ForeColor = Color.FromArgb(201, 182, 228);
            BtnConsulta.Location = new Point(751, 91);
            BtnConsulta.Name = "BtnConsulta";
            BtnConsulta.ShadowDecoration.CustomizableEdges = customizableEdges6;
            BtnConsulta.Size = new Size(145, 41);
            BtnConsulta.TabIndex = 67;
            BtnConsulta.Text = "Consulta";
            BtnConsulta.Click += BtnConsulta_Click;
            // 
            // BtnAgendamento
            // 
            BtnAgendamento.CustomizableEdges = customizableEdges7;
            BtnAgendamento.DisabledState.BorderColor = Color.DarkGray;
            BtnAgendamento.DisabledState.CustomBorderColor = Color.DarkGray;
            BtnAgendamento.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            BtnAgendamento.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            BtnAgendamento.FillColor = Color.FromArgb(185, 228, 201);
            BtnAgendamento.Font = new Font("Sitka Display", 14.2499981F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            BtnAgendamento.ForeColor = Color.FromArgb(201, 182, 228);
            BtnAgendamento.Location = new Point(505, 91);
            BtnAgendamento.Name = "BtnAgendamento";
            BtnAgendamento.ShadowDecoration.CustomizableEdges = customizableEdges8;
            BtnAgendamento.Size = new Size(148, 41);
            BtnAgendamento.TabIndex = 68;
            BtnAgendamento.Text = "Agendamento";
            BtnAgendamento.Click += BtnAgendamento_Click;
            // 
            // Paciente
            // 
            Paciente.CustomizableEdges = customizableEdges1;
            Paciente.DisabledState.BorderColor = Color.DarkGray;
            Paciente.DisabledState.CustomBorderColor = Color.DarkGray;
            Paciente.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            Paciente.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            Paciente.FillColor = Color.FromArgb(185, 228, 201);
            Paciente.Font = new Font("Sitka Display", 14.2499981F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Paciente.ForeColor = Color.FromArgb(201, 182, 228);
            Paciente.Location = new Point(317, 91);
            Paciente.Name = "Paciente";
            Paciente.ShadowDecoration.CustomizableEdges = customizableEdges2;
            Paciente.Size = new Size(134, 41);
            Paciente.TabIndex = 72;
            Paciente.Text = "Paciente";
            Paciente.Click += Paciente_Click;
            // 
            // FrmRecepcionista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1181, 872);
            Controls.Add(Paciente);
            Controls.Add(pictureBox4);
            Controls.Add(label1);
            Controls.Add(panelConteudo);
            Controls.Add(BtnConsulta);
            Controls.Add(BtnAgendamento);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(btnFechar);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmRecepcionista";
            Text = "FrmRecepcionista";
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private Guna.UI2.WinForms.Guna2CircleButton btnFechar;
        private PictureBox pictureBox1;
        private PictureBox pictureBox4;
        private Label label1;
        private Guna.UI2.WinForms.Guna2Panel panelConteudo;
        private Guna.UI2.WinForms.Guna2Button BtnConsulta;
        private Guna.UI2.WinForms.Guna2Button BtnAgendamento;
        private Guna.UI2.WinForms.Guna2Button Paciente;
    }
}