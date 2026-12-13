using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorProject
{
    public partial class Form1 : Form
    {

        void CalculateResult()
        {
            textBox.Text = new DataTable().Compute(textBox.Text, null).ToString();
        }

        void insertIntoCalc(Button btn)
        {
            textBox.Text += btn.Tag.ToString();
        }

        bool DeleteFromCalc()
        {
            if (textBox.Text != "")
            {
                textBox.Text = textBox.Text.Remove(textBox.Text.Length - 1, 1);
                return true;
            }
            else
            {
                return false;
            }
        }

        void ClearCalc()
        {
            textBox.Clear();
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void BtnEqual_Click(object sender, EventArgs e)
        {
            CalculateResult();
        }

        private void btn_Click(object sender, EventArgs e)
        {
            insertIntoCalc((Button) sender);
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            ClearCalc();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            DeleteFromCalc();
        }
    }
}
