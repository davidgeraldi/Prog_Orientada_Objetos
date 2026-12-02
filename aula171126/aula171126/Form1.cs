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

namespace aula171126
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Thread t = new Thread(() =>
            {
                for (int i = 10; i >= 0; i--)
                {
                    label2.Invoke(new Action(() =>
                    {
                        label2.Text = i.ToString();
                    }));

                    Thread.Sleep(1000);
                }
            });
            t.Start();
            //t.Join();
        }
    }
}
