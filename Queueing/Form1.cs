using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Queueing.Queing;

namespace Queueing
{
    public partial class Form1 : Form
    {
        private CashierClass cashier;
        

        public Form1()
        {
            InitializeComponent();
            cashier = new CashierClass();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCash_Click(object sender, EventArgs e)
        {
            lblQueue.Text = cashier.CashierGeneratedNum("P - ");
            CashierClass.CashierQueue.Enqueue(CashierClass.getNumberInQueue);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            CashierWindowQueueForm window
                = new CashierWindowQueueForm();
            window.Show();
        }
    }
}
