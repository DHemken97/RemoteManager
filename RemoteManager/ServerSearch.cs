using RemoteManager.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemoteManager
{
    public partial class ServerSearch : Form
    {
        private readonly ISecureDefinitionStore _secureDefinitionStore;
        public ServerSearch(ISecureDefinitionStore secureDefinitionStore)
        {
            InitializeComponent();
            _secureDefinitionStore = secureDefinitionStore;
        }

        private void ServerSearch_Load(object sender, EventArgs e)
        {

        }
    }
}
