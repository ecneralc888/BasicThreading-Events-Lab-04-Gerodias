using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BasicThreading
{

    public partial class FrmBasicThread : Form
    {
        Thread ThreadA, ThreadB;
        public FrmBasicThread()
        {
            InitializeComponent();
        }

        private void FrmBasicThread_Load(object sender, EventArgs e)
        {
            Console.WriteLine("-Before starting thread-");
            ThreadA = new Thread(MyThreadClass.Thread1);
            ThreadA.Name = "Thread A";

            ThreadB = new Thread(MyThreadClass.Thread1);
            ThreadB.Name = "Thread B";

            ThreadA.Start();
            ThreadB.Start();

            ThreadA.Join();
            ThreadB.Join();

            lblStatus.Text = "-End Of Thread-";
            Console.WriteLine("-End of thread-");
        }
    }
}
