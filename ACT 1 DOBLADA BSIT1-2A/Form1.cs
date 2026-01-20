namespace ACT_1_DOBLADA_BSIT1_2A
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        double n1, n2, ans;
        private void btnAdd_Click(object sender, EventArgs e)
        {
            n1 = Convert.ToDouble(txtNum1.Text);
            n2 = Convert.ToDouble(txtNum2.Text);
            ans = n1 + n2;
            txtResult.Text = ans.ToString();
            label4.Text = "Sum:";

            //txtResult.Text = (Convert.ToInt32(txtNum1.Text) + Convert.ToInt32(txtNum2.Text)).ToString();
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            n1 = Convert.ToDouble(txtNum1.Text);
            n2 = Convert.ToDouble(txtNum2.Text);
            ans = n1 - n2;
            txtResult.Text = ans.ToString();
            label4.Text = "Difference:";
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            n1 = Convert.ToDouble(txtNum1.Text);
            n2 = Convert.ToDouble(txtNum2.Text);
            ans = n1 * n2;
            txtResult.Text = ans.ToString();
            label4.Text = "Product:";
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            n1 = Convert.ToDouble(txtNum1.Text);
            n2 = Convert.ToDouble(txtNum2.Text);
            ans = n1 / n2;
            txtResult.Text = ans.ToString();
            label4.Text = "Quotient:";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtNum1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNum1.Text) || string.IsNullOrWhiteSpace(txtNum2.Text))
            {
                btnAdd.Enabled = false;
                btnDiv.Enabled = false;
                btnMul.Enabled = false;
                btnSub.Enabled = false;

            }
            else
            {
                btnAdd.Enabled = true;
                btnDiv.Enabled = true;
                btnMul.Enabled = true;
                btnSub.Enabled = true;

            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtNum1.Clear();
            txtNum2.Clear();
            txtResult.Clear();
            txtNum1.Focus();

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtNum2_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNum1.Text) || string.IsNullOrWhiteSpace(txtNum2.Text))
            {
                btnAdd.Enabled = false;
                btnDiv.Enabled = false;
                btnMul.Enabled = false;
                btnSub.Enabled = false;

            }
            else
            {
                btnAdd.Enabled = true;
                btnDiv.Enabled = true;
                btnMul.Enabled = true;
                btnSub.Enabled = true;

            }
        }
    }
}
