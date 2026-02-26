namespace Lab2
{
    partial class Form1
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
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            maskedTextBox1 = new MaskedTextBox();
            maskedTextBox2 = new MaskedTextBox();
            button1 = new Button();
            label3 = new Label();
            label4 = new Label();
            richTextBox1 = new RichTextBox();
            button2 = new Button();
            pictureBox1 = new PictureBox();
            nameText = new Label();
            surnameText = new Label();
            button3 = new Button();
            panel1 = new Panel();
            txtYas = new TextBox();
            radioButton2 = new RadioButton();
            txtName = new TextBox();
            radioButton1 = new RadioButton();
            mTxtTelefon = new MaskedTextBox();
            mTxtTC = new MaskedTextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            panel2 = new Panel();
            button4 = new Button();
            checkedListBox1 = new CheckedListBox();
            textBox3 = new TextBox();
            comboBox1 = new ComboBox();
            maskedTextBox5 = new MaskedTextBox();
            label13 = new Label();
            label10 = new Label();
            label12 = new Label();
            label11 = new Label();
            listBox1 = new ListBox();
            panel3 = new Panel();
            button5 = new Button();
            textBox4 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 35);
            label1.Name = "label1";
            label1.Size = new Size(72, 25);
            label1.TabIndex = 0;
            label1.Text = "Telefon:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 82);
            label2.Name = "label2";
            label2.Size = new Size(52, 25);
            label2.TabIndex = 0;
            label2.Text = "Tarih:";
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(117, 35);
            maskedTextBox1.Mask = "(999) 000-0000";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(150, 31);
            maskedTextBox1.TabIndex = 1;
            maskedTextBox1.MaskInputRejected += maskedTextBox1_MaskInputRejected;
            // 
            // maskedTextBox2
            // 
            maskedTextBox2.Location = new Point(117, 76);
            maskedTextBox2.Mask = "00/00/0000";
            maskedTextBox2.Name = "maskedTextBox2";
            maskedTextBox2.Size = new Size(150, 31);
            maskedTextBox2.TabIndex = 1;
            maskedTextBox2.ValidatingType = typeof(DateTime);
            // 
            // button1
            // 
            button1.Location = new Point(39, 130);
            button1.Name = "button1";
            button1.Size = new Size(228, 34);
            button1.TabIndex = 2;
            button1.Text = "Kaydet";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 167);
            label3.Name = "label3";
            label3.Size = new Size(72, 25);
            label3.TabIndex = 3;
            label3.Text = "Telefon:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 208);
            label4.Name = "label4";
            label4.Size = new Size(52, 25);
            label4.TabIndex = 3;
            label4.Text = "Tarih:";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(39, 259);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(228, 144);
            richTextBox1.TabIndex = 4;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // button2
            // 
            button2.Location = new Point(39, 418);
            button2.Name = "button2";
            button2.Size = new Size(228, 34);
            button2.TabIndex = 5;
            button2.Text = "Veri Göster";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(292, 35);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 129);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // nameText
            // 
            nameText.AutoSize = true;
            nameText.Location = new Point(292, 181);
            nameText.Name = "nameText";
            nameText.Size = new Size(32, 25);
            nameText.TabIndex = 7;
            nameText.Text = "ad";
            // 
            // surnameText
            // 
            surnameText.AutoSize = true;
            surnameText.Location = new Point(292, 216);
            surnameText.Name = "surnameText";
            surnameText.Size = new Size(60, 25);
            surnameText.TabIndex = 7;
            surnameText.Text = "soyad";
            surnameText.Click += label6_Click;
            // 
            // button3
            // 
            button3.Location = new Point(417, 181);
            button3.Name = "button3";
            button3.Size = new Size(84, 34);
            button3.TabIndex = 8;
            button3.Text = "Değiştir";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(txtYas);
            panel1.Controls.Add(radioButton2);
            panel1.Controls.Add(txtName);
            panel1.Controls.Add(radioButton1);
            panel1.Controls.Add(mTxtTelefon);
            panel1.Controls.Add(mTxtTC);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(292, 274);
            panel1.Name = "panel1";
            panel1.Size = new Size(321, 211);
            panel1.TabIndex = 9;
            // 
            // txtYas
            // 
            txtYas.Location = new Point(103, 122);
            txtYas.Name = "txtYas";
            txtYas.Size = new Size(150, 31);
            txtYas.TabIndex = 4;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(184, 172);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(79, 29);
            radioButton2.TabIndex = 3;
            radioButton2.TabStop = true;
            radioButton2.Text = "Erkek";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // txtName
            // 
            txtName.Location = new Point(105, 12);
            txtName.Name = "txtName";
            txtName.Size = new Size(148, 31);
            txtName.TabIndex = 4;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(88, 172);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(81, 29);
            radioButton1.TabIndex = 2;
            radioButton1.TabStop = true;
            radioButton1.Text = "Kadın";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // mTxtTelefon
            // 
            mTxtTelefon.Location = new Point(103, 87);
            mTxtTelefon.Mask = "(999) 000-0000";
            mTxtTelefon.Name = "mTxtTelefon";
            mTxtTelefon.Size = new Size(150, 31);
            mTxtTelefon.TabIndex = 1;
            // 
            // mTxtTC
            // 
            mTxtTC.Location = new Point(103, 49);
            mTxtTC.Mask = "00000000000";
            mTxtTC.Name = "mTxtTC";
            mTxtTC.Size = new Size(150, 31);
            mTxtTC.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(9, 174);
            label9.Name = "label9";
            label9.Size = new Size(73, 25);
            label9.TabIndex = 0;
            label9.Text = "Cinsiyet";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(13, 125);
            label8.Name = "label8";
            label8.Size = new Size(37, 25);
            label8.TabIndex = 0;
            label8.Text = "Yaş";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(13, 90);
            label7.Name = "label7";
            label7.Size = new Size(68, 25);
            label7.TabIndex = 0;
            label7.Text = "Telefon";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(9, 49);
            label6.Name = "label6";
            label6.Size = new Size(63, 25);
            label6.TabIndex = 0;
            label6.Text = "TC NO";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(9, 15);
            label5.Name = "label5";
            label5.Size = new Size(90, 25);
            label5.TabIndex = 0;
            label5.Text = "Ad Soyad";
            // 
            // panel2
            // 
            panel2.BackColor = Color.SteelBlue;
            panel2.Controls.Add(button4);
            panel2.Controls.Add(checkedListBox1);
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(maskedTextBox5);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label11);
            panel2.Location = new Point(652, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(306, 378);
            panel2.TabIndex = 10;
            // 
            // button4
            // 
            button4.Location = new Point(12, 332);
            button4.Name = "button4";
            button4.Size = new Size(273, 34);
            button4.TabIndex = 10;
            button4.Text = "KAYDET";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Items.AddRange(new object[] { "Müzik yapmak", "oyun yapmak", "örgü örmek" });
            checkedListBox1.Location = new Point(103, 160);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(180, 144);
            checkedListBox1.TabIndex = 9;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(103, 56);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(180, 31);
            textBox3.TabIndex = 4;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Sivas", "Ankara", "Nevşo" });
            comboBox1.Location = new Point(103, 8);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(182, 33);
            comboBox1.TabIndex = 8;
            // 
            // maskedTextBox5
            // 
            maskedTextBox5.Location = new Point(103, 105);
            maskedTextBox5.Mask = "(999) 000-0000";
            maskedTextBox5.Name = "maskedTextBox5";
            maskedTextBox5.Size = new Size(180, 31);
            maskedTextBox5.TabIndex = 1;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(12, 148);
            label13.Name = "label13";
            label13.Size = new Size(70, 25);
            label13.TabIndex = 5;
            label13.Text = "Hobiler";
            label13.Click += label10_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(12, 105);
            label10.Name = "label10";
            label10.Size = new Size(68, 25);
            label10.TabIndex = 5;
            label10.Text = "Telefon";
            label10.Click += label10_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(13, 11);
            label12.Name = "label12";
            label12.Size = new Size(51, 25);
            label12.TabIndex = 7;
            label12.Text = "Şehir";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(13, 56);
            label11.Name = "label11";
            label11.Size = new Size(67, 25);
            label11.TabIndex = 6;
            label11.Text = "Meslek";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(652, 396);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(306, 204);
            listBox1.TabIndex = 11;
            // 
            // panel3
            // 
            panel3.Controls.Add(button5);
            panel3.Controls.Add(textBox4);
            panel3.Controls.Add(textBox2);
            panel3.Controls.Add(textBox1);
            panel3.Controls.Add(label16);
            panel3.Controls.Add(label15);
            panel3.Controls.Add(label14);
            panel3.Location = new Point(992, 14);
            panel3.Name = "panel3";
            panel3.Size = new Size(300, 376);
            panel3.TabIndex = 12;
            // 
            // button5
            // 
            button5.Location = new Point(21, 156);
            button5.Name = "button5";
            button5.Size = new Size(245, 34);
            button5.TabIndex = 2;
            button5.Text = "Hesapla";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(108, 103);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(150, 31);
            textBox4.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(108, 60);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 31);
            textBox2.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(108, 23);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 31);
            textBox1.TabIndex = 1;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(24, 103);
            label16.Name = "label16";
            label16.Size = new Size(47, 25);
            label16.TabIndex = 0;
            label16.Text = "Alan";
            label16.Click += label16_Click;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(24, 65);
            label15.Name = "label15";
            label15.Size = new Size(56, 25);
            label15.TabIndex = 0;
            label15.Text = "Çevre";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(24, 20);
            label14.Name = "label14";
            label14.Size = new Size(67, 25);
            label14.TabIndex = 0;
            label14.Text = "Yarıçap";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1376, 805);
            Controls.Add(panel3);
            Controls.Add(listBox1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(button3);
            Controls.Add(surnameText);
            Controls.Add(nameText);
            Controls.Add(pictureBox1);
            Controls.Add(button2);
            Controls.Add(richTextBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(maskedTextBox2);
            Controls.Add(maskedTextBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private MaskedTextBox maskedTextBox1;
        private MaskedTextBox maskedTextBox2;
        private Button button1;
        private Label label3;
        private Label label4;
        private RichTextBox richTextBox1;
        private Button button2;
        private PictureBox pictureBox1;
        private Label nameText;
        private Label surnameText;
        private Button button3;
        private Panel panel1;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txtYas;
        private TextBox txtName;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private MaskedTextBox mTxtTelefon;
        private MaskedTextBox mTxtTC;
        private Panel panel2;
        private Label label10;
        private Label label12;
        private Label label11;
        private CheckedListBox checkedListBox1;
        private ComboBox comboBox1;
        private MaskedTextBox maskedTextBox5;
        private Label label13;
        private Button button4;
        private ListBox listBox1;
        private TextBox textBox3;
        private Panel panel3;
        private Label label16;
        private Label label15;
        private Label label14;
        private Button button5;
        private TextBox textBox4;
        private TextBox textBox2;
        private TextBox textBox1;
    }
}
