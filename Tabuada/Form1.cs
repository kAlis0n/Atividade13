using System.Windows.Forms;

namespace Tabuada
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumero.Text))
            {
                lsTabuada.Items.Add("");
                return;
            }
            int v;
            v = Convert.ToInt32(txtNumero.Text);
            for (int i = 1; i <= 10; i++)
            {
                lsTabuada.Items.Add($"{v} x {i} = {v * i}");
            }
        }
    }
}
