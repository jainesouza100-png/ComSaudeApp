namespace ComSaudeAppUI
{
    partial class FrmTelainicial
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label5 = new Label();
            label6 = new Label();
            BtnAgenda = new Guna.UI2.WinForms.Guna2Button();
            BtnConsulta = new Guna.UI2.WinForms.Guna2Button();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox7 = new PictureBox();
            guna2CircleButton1 = new Guna.UI2.WinForms.Guna2CircleButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.tela_verde;
            pictureBox1.Location = new Point(0, 65);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(914, 602);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.logo1;
            pictureBox2.Location = new Point(0, 18);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(150, 32);
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(185, 228, 201);
            label5.Font = new Font("Sitka Display", 11.249999F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(12, 520);
            label5.Name = "label5";
            label5.Size = new Size(115, 63);
            label5.TabIndex = 4;
            label5.Text = "Telefones:\r\n(11) 2584-3146\r\n(11) 9 5021-4025\r\n";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.FromArgb(185, 228, 201);
            label6.Font = new Font("Sitka Display", 11.249999F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(701, 499);
            label6.Name = "label6";
            label6.Size = new Size(203, 168);
            label6.TabIndex = 4;
            label6.Text = "Endereço:\r\nUnidade 1: São miguel Paulista\r\nRua: Amapá,243\r\n\r\nUnidade 2: Itaquera\r\nRua: Macapá, 95 \r\n\r\n\r\n";
            // 
            // BtnAgenda
            // 
            BtnAgenda.CustomizableEdges = customizableEdges1;
            BtnAgenda.DisabledState.BorderColor = Color.DarkGray;
            BtnAgenda.DisabledState.CustomBorderColor = Color.DarkGray;
            BtnAgenda.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            BtnAgenda.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            BtnAgenda.FillColor = SystemColors.Control;
            BtnAgenda.Font = new Font("Sitka Display", 12F, FontStyle.Bold | FontStyle.Italic);
            BtnAgenda.ForeColor = Color.FromArgb(201, 182, 228);
            BtnAgenda.Location = new Point(270, 24);
            BtnAgenda.Name = "BtnAgenda";
            BtnAgenda.ShadowDecoration.CustomizableEdges = customizableEdges2;
            BtnAgenda.Size = new Size(140, 32);
            BtnAgenda.TabIndex = 5;
            BtnAgenda.Text = "Agendamentos";
            BtnAgenda.Click += BtnAgenda_Click;
            // 
            // BtnConsulta
            // 
            BtnConsulta.CustomizableEdges = customizableEdges3;
            BtnConsulta.DisabledState.BorderColor = Color.DarkGray;
            BtnConsulta.DisabledState.CustomBorderColor = Color.DarkGray;
            BtnConsulta.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            BtnConsulta.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            BtnConsulta.FillColor = SystemColors.Control;
            BtnConsulta.Font = new Font("Sitka Display", 12F, FontStyle.Bold | FontStyle.Italic);
            BtnConsulta.ForeColor = Color.FromArgb(201, 182, 228);
            BtnConsulta.Location = new Point(482, 27);
            BtnConsulta.Name = "BtnConsulta";
            BtnConsulta.ShadowDecoration.CustomizableEdges = customizableEdges4;
            BtnConsulta.Size = new Size(150, 32);
            BtnConsulta.TabIndex = 5;
            BtnConsulta.Text = "Consulta";
            BtnConsulta.Click += BtnArea_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.coracao_21;
            pictureBox3.Location = new Point(248, 136);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(408, 351);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 6;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.FromArgb(185, 228, 201);
            pictureBox4.Image = Properties.Resources.icons8_whatsapp_16;
            pictureBox4.Location = new Point(122, 567);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(19, 16);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 7;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.FromArgb(185, 228, 201);
            pictureBox5.Image = Properties.Resources.icons8_telefone_48;
            pictureBox5.Location = new Point(111, 545);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(19, 16);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 7;
            pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.FromArgb(185, 228, 201);
            pictureBox6.Image = Properties.Resources.icons8_localização_16;
            pictureBox6.Location = new Point(680, 523);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(19, 16);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 7;
            pictureBox6.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.BackColor = Color.FromArgb(185, 228, 201);
            pictureBox7.Image = Properties.Resources.icons8_localização_16;
            pictureBox7.Location = new Point(680, 584);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(19, 16);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 7;
            pictureBox7.TabStop = false;
            // 
            // guna2CircleButton1
            // 
            guna2CircleButton1.DisabledState.BorderColor = Color.DarkGray;
            guna2CircleButton1.DisabledState.CustomBorderColor = Color.DarkGray;
            guna2CircleButton1.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            guna2CircleButton1.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            guna2CircleButton1.FillColor = Color.FromArgb(185, 228, 201);
            guna2CircleButton1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2CircleButton1.ForeColor = Color.White;
            guna2CircleButton1.Location = new Point(888, -1);
            guna2CircleButton1.Name = "guna2CircleButton1";
            guna2CircleButton1.ShadowDecoration.CustomizableEdges = customizableEdges5;
            guna2CircleButton1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            guna2CircleButton1.Size = new Size(28, 28);
            guna2CircleButton1.TabIndex = 8;
            guna2CircleButton1.Text = "X";
            guna2CircleButton1.Click += guna2CircleButton1_Click;
            // 
            // FrmTelainicial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(916, 667);
            Controls.Add(guna2CircleButton1);
            Controls.Add(pictureBox7);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(BtnConsulta);
            Controls.Add(BtnAgenda);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmTelainicial";
            Text = "FrmTelainicial";
            Load += FrmTelainicial_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label5;
        private Label label6;
        private Guna.UI2.WinForms.Guna2Button BtnAgenda;
        private Guna.UI2.WinForms.Guna2Button BtnConsulta;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private Guna.UI2.WinForms.Guna2CircleButton guna2CircleButton1;
    }
}