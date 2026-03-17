namespace AplikasiDokumenPernikahan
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNamaSuami = new TextBox();
            txtNamaIstri = new TextBox();
            dtTanggalNikah = new DateTimePicker();
            btnSimpan = new Button();
            btnCetak = new Button();
            txtAlamat = new TextBox();
            txtTempatNikah = new TextBox();
            labelTempatNikah = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(118, 90);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 0;
            label1.Text = "Nama";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(118, 120);
            label2.Name = "label2";
            label2.Size = new Size(26, 15);
            label2.TabIndex = 1;
            label2.Text = "NIK";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(118, 181);
            label3.Name = "label3";
            label3.Size = new Size(76, 15);
            label3.TabIndex = 3;
            label3.Text = "Tempat Lahir";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(118, 151);
            label4.Name = "label4";
            label4.Size = new Size(78, 15);
            label4.TabIndex = 2;
            label4.Text = "Jenis Kelamin";
            label4.Click += label4_Click;
            // 
            // txtNamaSuami
            // 
            txtNamaSuami.Location = new Point(303, 82);
            txtNamaSuami.Name = "txtNamaSuami";
            txtNamaSuami.Size = new Size(457, 23);
            txtNamaSuami.TabIndex = 5;
            txtNamaSuami.TextChanged += textBox1_TextChanged;
            // 
            // txtNamaIstri
            // 
            txtNamaIstri.Location = new Point(303, 112);
            txtNamaIstri.Name = "txtNamaIstri";
            txtNamaIstri.Size = new Size(200, 23);
            txtNamaIstri.TabIndex = 6;
            // 
            // dtTanggalNikah
            // 
            dtTanggalNikah.Location = new Point(303, 210);
            dtTanggalNikah.Name = "dtTanggalNikah";
            dtTanggalNikah.Size = new Size(200, 23);
            dtTanggalNikah.TabIndex = 9;
            // 
            // btnSimpan
            // 
            btnSimpan.Location = new Point(303, 247);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(75, 23);
            btnSimpan.TabIndex = 10;
            btnSimpan.Text = "SIMPAN";
            btnSimpan.UseVisualStyleBackColor = true;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // btnCetak
            // 
            btnCetak.Location = new Point(428, 247);
            btnCetak.Name = "btnCetak";
            btnCetak.Size = new Size(75, 23);
            btnCetak.TabIndex = 11;
            btnCetak.Text = "CETAK";
            btnCetak.UseVisualStyleBackColor = true;
            btnCetak.Click += btnCetak_Click;
            // 
            // txtAlamat
            // 
            txtAlamat.Location = new Point(303, 143);
            txtAlamat.Name = "txtAlamat";
            txtAlamat.Size = new Size(457, 23);
            txtAlamat.TabIndex = 7;
            txtAlamat.TextChanged += textAlamat_TextChanged;
            // 
            // txtTempatNikah
            // 
            txtTempatNikah.Location = new Point(303, 178);
            txtTempatNikah.Name = "txtTempatNikah";
            txtTempatNikah.Size = new Size(457, 23);
            txtTempatNikah.TabIndex = 8;
            // 
            // labelTempatNikah
            // 
            labelTempatNikah.AutoSize = true;
            labelTempatNikah.Location = new Point(119, 210);
            labelTempatNikah.Name = "labelTempatNikah";
            labelTempatNikah.Size = new Size(78, 15);
            labelTempatNikah.TabIndex = 4;
            labelTempatNikah.Text = "Tanggal Lahir";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1837, 840);
            Controls.Add(labelTempatNikah);
            Controls.Add(txtTempatNikah);
            Controls.Add(txtAlamat);
            Controls.Add(btnCetak);
            Controls.Add(btnSimpan);
            Controls.Add(dtTanggalNikah);
            Controls.Add(txtNamaIstri);
            Controls.Add(txtNamaSuami);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Aplikasi Dokumen Pernikahan";
            Load += Form1_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label labelTempatNikah;
        private TextBox txtNamaSuami;
        private DateTimePicker dtTanggalNikah;
        private TextBox txtNamaIstri;
        private TextBox txtAlamat;
        private TextBox txtTempatNikah;
        private Button btnSimpan;
        private Button btnCetak;
    }
}
