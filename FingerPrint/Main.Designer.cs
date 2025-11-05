namespace FingerPrint
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            CompareButton = new Button();
            btSave = new Button();
            picOriginal = new PictureBox();
            flpImagens = new FlowLayoutPanel();
            label1 = new Label();
            groupBox1 = new GroupBox();
            picFoto = new PictureBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            idText = new TextBox();
            cargoText = new TextBox();
            nomeText = new TextBox();
            groupBox2 = new GroupBox();
            lbl8 = new Label();
            lbl7 = new Label();
            lbl6 = new Label();
            lbl5 = new Label();
            lbl4 = new Label();
            lbl3 = new Label();
            lbl2 = new Label();
            lbl1 = new Label();
            pic8 = new PictureBox();
            pic7 = new PictureBox();
            pic6 = new PictureBox();
            pic5 = new PictureBox();
            pic4 = new PictureBox();
            pic3 = new PictureBox();
            pic2 = new PictureBox();
            pic1 = new PictureBox();
            picVetor = new PictureBox();
            picKeypoint = new PictureBox();
            picContorno = new PictureBox();
            picBinary = new PictureBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            groupBox3 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)picOriginal).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pic8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picVetor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picKeypoint).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picContorno).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBinary).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // CompareButton
            // 
            CompareButton.Location = new Point(29, 156);
            CompareButton.Name = "CompareButton";
            CompareButton.Size = new Size(108, 24);
            CompareButton.TabIndex = 2;
            CompareButton.Text = "Procurar";
            CompareButton.UseVisualStyleBackColor = true;
            CompareButton.Click += CompareButton_Click;
            // 
            // btSave
            // 
            btSave.Location = new Point(314, 781);
            btSave.Name = "btSave";
            btSave.Size = new Size(116, 24);
            btSave.TabIndex = 3;
            btSave.Text = "Gravar";
            btSave.UseVisualStyleBackColor = true;
            btSave.Click += btSave_Click;
            // 
            // picOriginal
            // 
            picOriginal.BackColor = Color.White;
            picOriginal.BorderStyle = BorderStyle.Fixed3D;
            picOriginal.Location = new Point(29, 22);
            picOriginal.Name = "picOriginal";
            picOriginal.Size = new Size(111, 128);
            picOriginal.SizeMode = PictureBoxSizeMode.StretchImage;
            picOriginal.TabIndex = 4;
            picOriginal.TabStop = false;
            // 
            // flpImagens
            // 
            flpImagens.AutoScroll = true;
            flpImagens.BackColor = Color.White;
            flpImagens.BorderStyle = BorderStyle.Fixed3D;
            flpImagens.FlowDirection = FlowDirection.TopDown;
            flpImagens.Location = new Point(158, 63);
            flpImagens.Name = "flpImagens";
            flpImagens.Size = new Size(338, 87);
            flpImagens.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(158, 45);
            label1.Name = "label1";
            label1.Size = new Size(184, 15);
            label1.TabIndex = 7;
            label1.Text = "Selecione uma impressão digital";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.Control;
            groupBox1.Controls.Add(picFoto);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(idText);
            groupBox1.Controls.Add(cargoText);
            groupBox1.Controls.Add(nomeText);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox1.Location = new Point(29, 201);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(596, 140);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dados do usuário";
            // 
            // picFoto
            // 
            picFoto.Location = new Point(462, 22);
            picFoto.Name = "picFoto";
            picFoto.Size = new Size(89, 108);
            picFoto.SizeMode = PictureBoxSizeMode.StretchImage;
            picFoto.TabIndex = 6;
            picFoto.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 98);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 5;
            label4.Text = "Cargo.......:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 69);
            label3.Name = "label3";
            label3.Size = new Size(65, 15);
            label3.TabIndex = 4;
            label3.Text = "Nome.......:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 40);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 3;
            label2.Text = "Matrícula.:";
            // 
            // idText
            // 
            idText.Location = new Point(88, 37);
            idText.Name = "idText";
            idText.ReadOnly = true;
            idText.Size = new Size(341, 23);
            idText.TabIndex = 2;
            // 
            // cargoText
            // 
            cargoText.Location = new Point(88, 95);
            cargoText.Name = "cargoText";
            cargoText.ReadOnly = true;
            cargoText.Size = new Size(341, 23);
            cargoText.TabIndex = 1;
            // 
            // nomeText
            // 
            nomeText.Location = new Point(88, 66);
            nomeText.Name = "nomeText";
            nomeText.ReadOnly = true;
            nomeText.Size = new Size(341, 23);
            nomeText.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lbl8);
            groupBox2.Controls.Add(lbl7);
            groupBox2.Controls.Add(lbl6);
            groupBox2.Controls.Add(lbl5);
            groupBox2.Controls.Add(lbl4);
            groupBox2.Controls.Add(lbl3);
            groupBox2.Controls.Add(lbl2);
            groupBox2.Controls.Add(lbl1);
            groupBox2.Controls.Add(pic8);
            groupBox2.Controls.Add(pic7);
            groupBox2.Controls.Add(pic6);
            groupBox2.Controls.Add(pic5);
            groupBox2.Controls.Add(pic4);
            groupBox2.Controls.Add(pic3);
            groupBox2.Controls.Add(pic2);
            groupBox2.Controls.Add(pic1);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox2.Location = new Point(25, 357);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(600, 139);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "Digitais cadastradas e o Score de cada uma";
            // 
            // lbl8
            // 
            lbl8.ForeColor = Color.FromArgb(64, 0, 0);
            lbl8.Location = new Point(516, 113);
            lbl8.Name = "lbl8";
            lbl8.Size = new Size(62, 13);
            lbl8.TabIndex = 22;
            lbl8.Text = "0%";
            lbl8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl7
            // 
            lbl7.ForeColor = Color.FromArgb(64, 0, 0);
            lbl7.Location = new Point(445, 113);
            lbl7.Name = "lbl7";
            lbl7.Size = new Size(62, 13);
            lbl7.TabIndex = 21;
            lbl7.Text = "0%";
            lbl7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl6
            // 
            lbl6.ForeColor = Color.FromArgb(64, 0, 0);
            lbl6.Location = new Point(374, 113);
            lbl6.Name = "lbl6";
            lbl6.Size = new Size(62, 13);
            lbl6.TabIndex = 20;
            lbl6.Text = "0%";
            lbl6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl5
            // 
            lbl5.ForeColor = Color.FromArgb(64, 0, 0);
            lbl5.Location = new Point(300, 113);
            lbl5.Name = "lbl5";
            lbl5.Size = new Size(62, 13);
            lbl5.TabIndex = 19;
            lbl5.Text = "0%";
            lbl5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl4
            // 
            lbl4.ForeColor = Color.FromArgb(64, 0, 0);
            lbl4.Location = new Point(232, 113);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(62, 13);
            lbl4.TabIndex = 18;
            lbl4.Text = "0%";
            lbl4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl3
            // 
            lbl3.ForeColor = Color.FromArgb(64, 0, 0);
            lbl3.Location = new Point(161, 113);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(61, 13);
            lbl3.TabIndex = 17;
            lbl3.Text = "0%";
            lbl3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl2
            // 
            lbl2.ForeColor = Color.FromArgb(64, 0, 0);
            lbl2.Location = new Point(92, 113);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(58, 13);
            lbl2.TabIndex = 16;
            lbl2.Text = "0%";
            lbl2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl1
            // 
            lbl1.ForeColor = Color.FromArgb(64, 0, 0);
            lbl1.Location = new Point(23, 113);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(55, 13);
            lbl1.TabIndex = 15;
            lbl1.Text = "0%";
            lbl1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pic8
            // 
            pic8.Location = new Point(516, 22);
            pic8.Name = "pic8";
            pic8.Size = new Size(65, 84);
            pic8.SizeMode = PictureBoxSizeMode.StretchImage;
            pic8.TabIndex = 14;
            pic8.TabStop = false;
            // 
            // pic7
            // 
            pic7.Location = new Point(445, 22);
            pic7.Name = "pic7";
            pic7.Size = new Size(65, 84);
            pic7.SizeMode = PictureBoxSizeMode.StretchImage;
            pic7.TabIndex = 13;
            pic7.TabStop = false;
            // 
            // pic6
            // 
            pic6.Location = new Point(374, 22);
            pic6.Name = "pic6";
            pic6.Size = new Size(65, 84);
            pic6.SizeMode = PictureBoxSizeMode.StretchImage;
            pic6.TabIndex = 12;
            pic6.TabStop = false;
            // 
            // pic5
            // 
            pic5.Location = new Point(303, 22);
            pic5.Name = "pic5";
            pic5.Size = new Size(65, 84);
            pic5.SizeMode = PictureBoxSizeMode.StretchImage;
            pic5.TabIndex = 11;
            pic5.TabStop = false;
            // 
            // pic4
            // 
            pic4.Location = new Point(232, 22);
            pic4.Name = "pic4";
            pic4.Size = new Size(65, 84);
            pic4.SizeMode = PictureBoxSizeMode.StretchImage;
            pic4.TabIndex = 10;
            pic4.TabStop = false;
            // 
            // pic3
            // 
            pic3.Location = new Point(161, 22);
            pic3.Name = "pic3";
            pic3.Size = new Size(65, 84);
            pic3.SizeMode = PictureBoxSizeMode.StretchImage;
            pic3.TabIndex = 9;
            pic3.TabStop = false;
            // 
            // pic2
            // 
            pic2.Location = new Point(90, 22);
            pic2.Name = "pic2";
            pic2.Size = new Size(65, 84);
            pic2.SizeMode = PictureBoxSizeMode.StretchImage;
            pic2.TabIndex = 8;
            pic2.TabStop = false;
            // 
            // pic1
            // 
            pic1.Location = new Point(19, 22);
            pic1.Name = "pic1";
            pic1.Size = new Size(65, 84);
            pic1.SizeMode = PictureBoxSizeMode.StretchImage;
            pic1.TabIndex = 7;
            pic1.TabStop = false;
            // 
            // picVetor
            // 
            picVetor.Location = new Point(13, 39);
            picVetor.Name = "picVetor";
            picVetor.Size = new Size(95, 126);
            picVetor.SizeMode = PictureBoxSizeMode.StretchImage;
            picVetor.TabIndex = 10;
            picVetor.TabStop = false;
            // 
            // picKeypoint
            // 
            picKeypoint.Location = new Point(161, 39);
            picKeypoint.Name = "picKeypoint";
            picKeypoint.Size = new Size(95, 126);
            picKeypoint.SizeMode = PictureBoxSizeMode.StretchImage;
            picKeypoint.TabIndex = 11;
            picKeypoint.TabStop = false;
            // 
            // picContorno
            // 
            picContorno.Location = new Point(300, 39);
            picContorno.Name = "picContorno";
            picContorno.Size = new Size(95, 126);
            picContorno.SizeMode = PictureBoxSizeMode.StretchImage;
            picContorno.TabIndex = 12;
            picContorno.TabStop = false;
            // 
            // picBinary
            // 
            picBinary.Location = new Point(445, 39);
            picBinary.Name = "picBinary";
            picBinary.Size = new Size(95, 126);
            picBinary.SizeMode = PictureBoxSizeMode.StretchImage;
            picBinary.TabIndex = 14;
            picBinary.TabStop = false;
            // 
            // label5
            // 
            label5.ForeColor = Color.FromArgb(64, 0, 0);
            label5.Location = new Point(13, 168);
            label5.Name = "label5";
            label5.Size = new Size(92, 13);
            label5.TabIndex = 16;
            label5.Text = "Matches";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.ForeColor = Color.FromArgb(64, 0, 0);
            label6.Location = new Point(161, 168);
            label6.Name = "label6";
            label6.Size = new Size(92, 14);
            label6.TabIndex = 17;
            label6.Text = "Keypoints";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.ForeColor = Color.FromArgb(64, 0, 0);
            label7.Location = new Point(300, 168);
            label7.Name = "label7";
            label7.Size = new Size(92, 14);
            label7.TabIndex = 18;
            label7.Text = "Contornos";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.ForeColor = Color.FromArgb(64, 0, 0);
            label8.Location = new Point(445, 168);
            label8.Name = "label8";
            label8.Size = new Size(92, 14);
            label8.TabIndex = 19;
            label8.Text = "Mais Parecida";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(picVetor);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(picKeypoint);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(picContorno);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(picBinary);
            groupBox3.Controls.Add(label5);
            groupBox3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox3.Location = new Point(25, 511);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(600, 200);
            groupBox3.TabIndex = 20;
            groupBox3.TabStop = false;
            groupBox3.Text = "Resultados";
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(651, 729);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(flpImagens);
            Controls.Add(picOriginal);
            Controls.Add(btSave);
            Controls.Add(CompareButton);
            MaximizeBox = false;
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Detecção de impressão digital";
            ((System.ComponentModel.ISupportInitialize)picOriginal).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pic8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picVetor).EndInit();
            ((System.ComponentModel.ISupportInitialize)picKeypoint).EndInit();
            ((System.ComponentModel.ISupportInitialize)picContorno).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBinary).EndInit();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button CompareButton;
        private Button btSave;
        private PictureBox picOriginal;
        private FlowLayoutPanel flpImagens;
        private Label label1;
        private GroupBox groupBox1;
        private TextBox cargoText;
        private TextBox nomeText;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox idText;
        private PictureBox picFoto;
        private GroupBox groupBox2;
        private PictureBox pic8;
        private PictureBox pic7;
        private PictureBox pic6;
        private PictureBox pic5;
        private PictureBox pic4;
        private PictureBox pic3;
        private PictureBox pic2;
        private PictureBox pic1;
        private Label lbl1;
        private Label lbl8;
        private Label lbl7;
        private Label lbl6;
        private Label lbl5;
        private Label lbl4;
        private Label lbl3;
        private Label lbl2;
        private PictureBox picVetor;
        private PictureBox picKeypoint;
        private PictureBox picContorno;
        private PictureBox picBinary;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private GroupBox groupBox3;
    }
}
