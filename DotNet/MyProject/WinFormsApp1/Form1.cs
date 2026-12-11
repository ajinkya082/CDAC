namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Button btn1 = new Button();
            btn1.Text = "Click Me";
            this.Controls.Add(btn1);
            btn1.Click += new EventHandler(MyLabel_Click);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hi / Hello");
        }

        private void MyLabel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You Just Clicked on a Label");
        }
    }
}
