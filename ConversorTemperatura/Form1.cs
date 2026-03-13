namespace ConversorTemperatura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            int c, f;

            if (string.IsNullOrWhiteSpace(txtCelsius.Text))
            {
                lblResultado.Text = "";
                return;
            }

            c = Convert.ToInt32(txtCelsius.Text);
            f = (c * 9 / 5) + 32;
            lblResultado.Text = f.ToString();
        }
    }
}
