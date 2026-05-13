namespace _5_Window
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (!double.TryParse(textBox1.Text, out double widthCm) ||
                !double.TryParse(textBox2.Text, out double heightCm) ||
                widthCm <= 0 || heightCm <= 0)
            {
                MessageBox.Show("Будь ласка, введіть коректні додатні значення для ширини та висоти!",
                                "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double widthM = widthCm / 100.0;
            double heightM = heightCm / 100.0;
            double area = widthM * heightM;

            double pricePerM2 = 0;
            if (radioButton1.Checked) pricePerM2 = 350;      
            else if (radioButton2.Checked) pricePerM2 = 400;
            else if (radioButton3.Checked) pricePerM2 = 450;
            else
            {
                MessageBox.Show("Будь ласка, оберіть тип склопакета!",
                                "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double totalSum = area * pricePerM2;

            if (checkBox1.Checked) totalSum += 100;     
            if (checkBox2.Checked) totalSum += 200 * widthM; 

            label4.Text = $"Площа вікна: {area:F2} кв.м\nЗагальна вартість: {totalSum:F2} грн.";
        }


        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                label3.Text = "Ціна за кв. м: 350 грн";
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                label3.Text = "Ціна за кв. м: 400 грн";
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                label3.Text = "Ціна за кв. м: 450 грн";
            }
        }
    }
}

