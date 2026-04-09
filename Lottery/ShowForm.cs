namespace Lottery
{
    public partial class ShowForm : Form
    {
        public ShowForm(string info)
        {
            InitializeComponent();
            rtbDetails.Text = info; 
        }
    }
}
