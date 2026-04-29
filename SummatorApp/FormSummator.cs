namespace SummatorApp
{
    public partial class FormSummator : Form
    {
        public FormSummator()
        {
            InitializeComponent();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                var num1 = decimal.Parse(this.textBoxNum1.Text);
                var num2 = decimal.Parse(this.textBoxNum2.Text);
                var sum = num1 + num2;
                textBoxSum.Text = sum.ToString();
            }
            catch (Exception)
            {
                textBoxSum.Text = "error";
            }
        }
    }
}