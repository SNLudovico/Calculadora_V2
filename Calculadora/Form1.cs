
namespace Calculadora
{
    public partial class Form1 : Form
    {
        Operacoes op = new Operacoes();
        public Form1()
        {
            InitializeComponent();

        }     

        private void button1_Click(object sender, EventArgs e)
        {
            visor.Text = "";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            visor.Text += "9";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (visor.Text.Length > 0)
            {
                visor.Text = visor.Text.Substring(0, visor.Text.Length - 1);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            visor.Text += "7";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            visor.Text += "8";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            visor.Text += "4";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            visor.Text += "5";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            visor.Text += "6";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            visor.Text += "1";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            visor.Text += "2";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            visor.Text += "3";
        }

        private void button20_Click(object sender, EventArgs e)
        {
            visor.Text += "0";
        }

        private void button19_Click(object sender, EventArgs e)
        {
            visor.Text += ".";
        }

        private void button17_Click(object sender, EventArgs e)
        {
            String expressao = visor.Text;

            if (expressao.Contains("+"))
            {
                double a = Double.Parse(expressao.Split('+')[0]);
                double b = Double.Parse(expressao.Split('+')[1]);
                
                visor.Text = op.Somar(a, b).ToString();


            }
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            visor.Text += "/";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            visor.Text += "*";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            visor.Text += "+";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            visor.Text += "-";
        }

    }
}
