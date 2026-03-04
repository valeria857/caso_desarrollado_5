using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace caso_desarrollado_5
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            Credito frmCre = new Credito();
            frmCre.Show();
        }

        private void btnContado_Click(object sender, EventArgs e)
        {
            Contado frmC = new Contado();
            frmC.Show();
        }
    }
}
