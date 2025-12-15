using RemoteManager.Helpers;

namespace RemoteManager
{
    public partial class Login : Form
    {
        private ISecureDefinitionStore _secureDefinitionStore;
        public Login()
        {
            InitializeComponent();
            _secureDefinitionStore = new SecureDefinitionStore();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog(this);
            textBox1.Text = openFileDialog1.FileName;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            var canLoad = _secureDefinitionStore.TryLoadFile(textBox1.Text,textBox2.Text);
            if (canLoad)
            {
                var search = new ServerSearch(_secureDefinitionStore);
                search.FormClosed += (s, e) => this.Close();
                search.Show();
                this.Hide();
            }
            else
                MessageBox.Show(_secureDefinitionStore.Message);
        }

    }
}
