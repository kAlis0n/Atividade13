namespace Passagem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double k, v;

            if (string.IsNullOrWhiteSpace(txtDistancia.Text))
            {
                lblResultado.Text = "";
                return;
            }

            k = Convert.ToDouble(txtDistancia.Text);

            if (k <= 200)
            {
                v = k * 0.5;
            }
            else
            {
                v = k * 0.45;
            }

            lblResultado.Text = v.ToString();
        }
    }
}
