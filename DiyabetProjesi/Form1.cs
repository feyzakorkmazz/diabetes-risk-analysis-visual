using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Globalization;



namespace DiyabetProjesi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Tam sayılar
            txtPregnancies.KeyPress += txtInteger_KeyPress;
            txtAge.KeyPress += txtInteger_KeyPress;
            txtGlucose.KeyPress += txtInteger_KeyPress;
            txtBloodPressure.KeyPress += txtInteger_KeyPress;
            txtSkinThickness.KeyPress += txtInteger_KeyPress;
            txtInsulin.KeyPress += txtInteger_KeyPress;

            // Ondalıklı
            txtBMI.KeyPress += txtDecimal_KeyPress;
            txtDPF.KeyPress += txtDecimal_KeyPress;

        }

        private void txtDecimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && tb.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtInteger_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void dataGridViewResults_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBoxGraph_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(245, 245, 245);   // WhiteSmoke
            panelMenu.BackColor = Color.FromArgb(44, 62, 80); // Sol menü
            panelTop.BackColor = Color.FromArgb(52, 73, 94);  // Üst bar
        }

        private void btnGlucoseBMI_Click(object sender, EventArgs e)
        {
            try
            {
                pictureBoxGraph.Image = Image.FromFile("glucose_bmi.png");
            }
            catch
            {
                MessageBox.Show("Grafik dosyası bulunamadı!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable table = new DataTable();

                using (StreamReader sr = new StreamReader("summary_results.csv"))
                {
                    string[] headers = sr.ReadLine().Split(',');
                    foreach (string header in headers)
                    {
                        table.Columns.Add(header);
                    }

                    while (!sr.EndOfStream)
                    {
                        string[] rows = sr.ReadLine().Split(',');
                        table.Rows.Add(rows);
                    }
                }

                dataGridViewResults.DataSource = table;
            }
            catch
            {
                MessageBox.Show("Sonuç dosyası bulunamadı!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                pictureBoxGraph.Image = Image.FromFile("insulin_glucose.png");
            }
            catch
            {
                MessageBox.Show("insulin_glucose.png dosyası bulunamadı!");
            }
        }

        private void btnAgeDPF_Click(object sender, EventArgs e)
        {
            try
            {
                pictureBoxGraph.Image = Image.FromFile("age_dpf.png");
            }
            catch
            {
                MessageBox.Show("age_dpf.png dosyası bulunamadı!");
            }

        }

        private void btnPregnancy_Click(object sender, EventArgs e)
        {
            try
            {
                pictureBoxGraph.Image = Image.FromFile("pregnancy_outcome.png");
            }
            catch
            {
                MessageBox.Show("pregnancy_outcome.png dosyası bulunamadı!");
            }
        }

        private void btnAgeGroup_Click(object sender, EventArgs e)
        {
            try
            {
                pictureBoxGraph.Image = Image.FromFile("agegroup_diabetes.png");
            }
            catch
            {
                MessageBox.Show("agegroup_diabetes.png dosyası bulunamadı!");
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void btnPredict_Click(object sender, EventArgs e)
        {
            try
            {
                int age = int.Parse(txtAge.Text);
                double bmi = double.Parse(txtBMI.Text, CultureInfo.InvariantCulture);
                int glucose = int.Parse(txtGlucose.Text);

                if (age < 1 || age > 120)
                {
                    MessageBox.Show("Yaş 1–120 arasında olmalıdır.");
                    return;
                }

                if (bmi < 10 || bmi > 60)
                {
                    MessageBox.Show("BMI 10–60 arasında olmalıdır.");
                    return;
                }

                if (glucose < 50 || glucose > 300)
                {
                    MessageBox.Show("Glucose 50–300 arasında olmalıdır.");
                    return;
                }


                if (
                    string.IsNullOrWhiteSpace(txtPregnancies.Text) ||
                    string.IsNullOrWhiteSpace(txtGlucose.Text) ||
                    string.IsNullOrWhiteSpace(txtBMI.Text) ||
                    string.IsNullOrWhiteSpace(txtAge.Text)
)
                {
                    MessageBox.Show("Lütfen tüm alanları doldurun!");
                    return;
                }

                string args =
                    $"{txtPregnancies.Text} {txtGlucose.Text} {txtBloodPressure.Text} " +
                    $"{txtSkinThickness.Text} {txtInsulin.Text} {txtBMI.Text} " +
                    $"{txtDPF.Text} {txtAge.Text}";

                System.Diagnostics.ProcessStartInfo psi =
                    new System.Diagnostics.ProcessStartInfo();

                psi.FileName = "python";
                psi.Arguments = $"predict.py {args}";
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.CreateNoWindow = true;

                var process = System.Diagnostics.Process.Start(psi);
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                double risk = double.Parse(
                output.Trim(),
                System.Globalization.CultureInfo.InvariantCulture
);


                if (risk >= 0.7)
                    lblResult.Text = $"Diyabet Riski YÜKSEK (%{risk * 100:F1})";
                else if (risk >= 0.4)
                    lblResult.Text = $"Diyabet Riski ORTA (%{risk * 100:F1})";
                else
                    lblResult.Text = $"Diyabet Riski DÜŞÜK (%{risk * 100:F1})";
            }
            catch
            {
                MessageBox.Show("Tahmin sırasında hata oluştu!");
            }
        }

        private void txtGlucose_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGlucose_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtBMI_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBMI_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Birden fazla nokta engelle
            if (e.KeyChar == '.' && tb.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtAge_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtInsulin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDPF_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Birden fazla nokta engelle
            if (e.KeyChar == '.' && tb.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
