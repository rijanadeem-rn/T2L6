using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace T2_L6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n1 = Convert.ToInt32(numericUpDown1.Value);
            int n2 = Convert.ToInt32(numericUpDown2.Value);
            int result = n1 + n2;
            label2.Text = result.ToString();
        }

       

        private void button2_Click(object sender, EventArgs e)
        {
            int n1 = Convert.ToInt32(numericUpDown1.Value);
            int n2 = Convert.ToInt32(numericUpDown2.Value);
            int result = n1 - n2;
            label2.Text = result.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int n1 = Convert.ToInt32(numericUpDown1.Value);
            int n2 = Convert.ToInt32(numericUpDown2.Value);
            int result = n1 * n2;
            label2.Text = result.ToString();
        }

        

        private void button4_Click(object sender, EventArgs e)
        {
            int n1 = Convert.ToInt32(numericUpDown1.Value);
            int n2 = Convert.ToInt32(numericUpDown2.Value);
            int result = n1 / n2;
            label2.Text = result.ToString();
        }
    }
}
