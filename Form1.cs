using AplikasiDokumenPernikahan.Services;
using PernikahanApp.Data;
using PernikahanApp.Models;
using PernikahanApp.Repositories;
using System.Diagnostics;

namespace AplikasiDokumenPernikahan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnCetak_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = WordTemplateService.GenerateSurat(
                    txtNamaSuami.Text,
                    txtNamaIstri.Text,
                    dtTanggalNikah.Value.ToString("dd MMMM yyyy"),
                    txtTempatNikah.Text
                );

                WordTemplateService.Preview(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            var data = new Pernikahan
            {
                NamaSuami = txtNamaSuami.Text,
                NamaIstri = txtNamaIstri.Text,
                TanggalNikah = dtTanggalNikah.Value,
                Alamat = txtAlamat.Text
            };

            var repo = new PernikahanRepository();
            repo.Insert(data);

            MessageBox.Show("✅ Data pernikahan berhasil disimpan");
        }

        private void textAlamat_TextChanged(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var repo = new PernikahanRepository();

            repo.Insert(new Pernikahan
            {
                NamaSuami = "Budi",
                NamaIstri = "Ani",
                TanggalNikah = DateTime.Today,
                Alamat = "Desa Makmur"
            });

            MessageBox.Show("Data masuk ✅");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var repo = new PernikahanRepository();
            var data = repo.GetLast();

            if (data == null)
            {
                MessageBox.Show("Data tidak ditemukan");
                return;
            }

            var service = new WordTemplateService();

            var values = new Dictionary<string, string>
            {
                { "{{NamaSuami}}", data.NamaSuami },
                { "{{NamaIstri}}", data.NamaIstri },
                { "{{TanggalNikah}}", data.TanggalNikah.ToString("dd MMMM yyyy") },
                { "{{Alamat}}", data.Alamat }
            };

            string templatePath = Path.Combine(
                Application.StartupPath,
                "Templates",
                "TemplatePernikahan.docx"
            );

            string output = service.GenerateFromTemplate(templatePath, values);

            Process.Start(new ProcessStartInfo
            {
                FileName = output,
                UseShellExecute = true
            });
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            try
            {
                // Ensure DB exists early so failures are surfaced immediately.
                using var _ = Database.GetConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}
