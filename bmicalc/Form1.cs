namespace bmicalc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            bmiProgress.Minimum = 10;
            bmiProgress.Maximum = 50;
        }
        double BMI;

        private void button1_Click(object sender, EventArgs e)
        {
            wynikbmibl.Visible = true;
            double Waga;
            double Wzrost;
            if (double.TryParse(textBox1.Text, out Wzrost) && double.TryParse(textBox2.Text, out Waga))
            {
                BMI = Waga / (Wzrost * Wzrost);
                ObliczBmi();
                CalcProgress();
                
            }
            else
            {
                MessageBox.Show("B³ad");
            }
           

        }

        void ObliczBmi()
         {
           

            if (BMI < 18.5)
            {
                wynikbmibl.Text = "Twoje BMI:" + BMI  + " - Niedowaga!";
            }
            else if (BMI > 18.5 && BMI <24.9)
            {
                wynikbmibl.Text = "Twoje BMI:" + BMI + " - Waga Normalna";
            }
            else if (BMI > 25 && BMI < 29.9)
            {
                wynikbmibl.Text = "Twoje BMI:" + BMI + " - Nadwaga!";
            }
            else if (BMI >= 30)
            {
                wynikbmibl.Text = "Twoje BMI:" + BMI + " - Oty³oœæ!";
            }
            else
            {
                wynikbmibl.Text = "B³¹d Obliczeñ, WprowadŸ Prawid³owe dane!";
            }
            
        }
        private void CalcProgress()
        {
            if (BMI <= 10)
            {
                bmiProgress.Value = 10;
            }
           else if (BMI <= 20)
            {
                bmiProgress.Value = 20;
            }
           else if (BMI <= 30)
            {
                bmiProgress.Value = 30;
            }
           else if (BMI <= 40)
            {
                bmiProgress.Value = 40;
            }
           else if (BMI <= 50)
            {
                bmiProgress.Value = 50;
            }
        }

    }
}
