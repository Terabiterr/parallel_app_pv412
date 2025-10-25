using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace parallel_app
{
    public partial class Form1 : Form
    {
        private readonly static object obj = new object();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int[] data = Enumerable.Range(0, 1000000).ToArray();
            long sum = 0;
            sum = 0;
            Parallel.For(0, data.Length, i =>
            {
                lock(obj)
                {
                    sum += data[i];
                }
            });
            //for (int i = 0; i < data.Length; i++)
            //{
            //    sum += data[i];
            //}
            lbResults.Items.Add(sum);
        }
    }
}
