using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class FormPizzaOrder : Form
    {
        public FormPizzaOrder()
        {
            InitializeComponent();
        }

        void UpdateSize()
        {

            UpdateTotalPrice();

            if (radioButtonSmall.Checked)
            {
                labelSize.Text = "Small";
            }

            if (radioButtonMedium.Checked)
            {
                labelSize.Text = "Medium";
            }

            if (radioButtonLarge.Checked)
            {
                labelSize.Text = "Large";
            }
        }

        void UpdateCrustType()
        {

            UpdateTotalPrice();

            if (radioButtonThinCurst.Checked)
            {
                labelCrustType.Text = "Thin Crust";
            }

            if (radioButtonThickCurst.Checked)
            {
                labelCrustType.Text = "Thick Crust";
            }
        }

        void UpdateWhereToEat()
        {
            if (radioButtonTakeOut.Checked)
            {
                labelWhereToEat.Text = "Take Out";
            }

            if (radioButtonEatIn.Checked)
            {
                labelWhereToEat.Text = "Eat In";
            }
        }

        void UpdateToppings()
        {
            UpdateTotalPrice();

            string overAllToppings = "";

            if (checkBoxExtraCheese.Checked)
            {
                overAllToppings += checkBoxExtraCheese.Text + " ";
            }

            if (checkBoxMushrooms.Checked)
            {
                overAllToppings += checkBoxMushrooms.Text + " ";
            }

            if (checkBoxTomatos.Checked)
            {
                overAllToppings += checkBoxTomatos.Text + " ";
            }

            if (checkBoxOnion.Checked)
            {
                overAllToppings += checkBoxOnion.Text + " ";
            }

            if (checkBoxOlives.Checked)
            {
                overAllToppings += checkBoxOlives.Text + " ";
            }

            if (checkBoxGreenPeppers.Checked)
            {
                overAllToppings += checkBoxGreenPeppers.Text + " ";
            }

            if (overAllToppings == "")
            {
                overAllToppings = "No Toppings";
            }


            labelToppings.Text = overAllToppings;
        }

        float GetSelectedSizePrice()
        {
            if (radioButtonSmall.Checked)
            {
                return Convert.ToSingle(radioButtonSmall.Tag);
            }
            else if (radioButtonMedium.Checked)
            {
                return Convert.ToSingle(radioButtonMedium.Tag);
            }
            else
            {
                return Convert.ToSingle(radioButtonLarge.Tag);
            }
        }

        float calculateToppingsPrice()
        {
            float ToppingsTotalPrice = 0;

            if (checkBoxExtraCheese.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(checkBoxExtraCheese.Tag);
            }

            if (checkBoxMushrooms.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(checkBoxMushrooms.Tag);
            }

            if (checkBoxTomatos.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(checkBoxTomatos.Tag);
            }

            if (checkBoxOnion.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(checkBoxOnion.Tag);
            }

            if (checkBoxOlives.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(checkBoxOlives.Tag);
            }

            if (checkBoxGreenPeppers.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(checkBoxGreenPeppers.Tag);
            }

            return ToppingsTotalPrice;
        }

        float GetSelectedCrutPrice()
        {
            if (radioButtonThinCurst.Checked)
            {
                return Convert.ToSingle(radioButtonThinCurst.Tag);
            }
            else
            {
                return Convert.ToSingle(radioButtonThickCurst.Tag);
            }
        }

        float CalculateTotalPrice()
        {
            return GetSelectedCrutPrice() + calculateToppingsPrice() + GetSelectedSizePrice(); 
        }

        void UpdateTotalPrice()
        {
            labelTotalPrice.Text = "$" + CalculateTotalPrice().ToString();
        }

        void UpdateOrderSummary()
        {
            UpdateSize();
            UpdateCrustType();
            UpdateWhereToEat();
            UpdateToppings();
            UpdateTotalPrice();
        }

        private void buttonOrder_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Confirm Order", "Confirm", 
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Question ) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                buttonOrder.Enabled = false;
                groupBoxCurstType.Enabled = false;
                groupBoxOrderSummary.Enabled = false;
                groupBoxToppings.Enabled = false;
                groupBoxWhereToEat.Enabled = false;
                groupBoxSize.Enabled = false;
            }
            else
            {
                MessageBox.Show("Order Been Canceled", "Cancelation");
            }
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Form Reseted Successfully", "Reset");

            //reset Groups
            groupBoxSize.Enabled = true;
            groupBoxToppings.Enabled = true;
            groupBoxCurstType.Enabled = true;
            groupBoxWhereToEat.Enabled = true;
            groupBoxOrderSummary.Enabled = true;

            //reset Size
            radioButtonMedium.Checked = true;

            //reset Toppings.
            checkBoxExtraCheese.Checked = false;
            checkBoxOnion.Checked = false;
            checkBoxMushrooms.Checked = false;
            checkBoxOlives.Checked = false;
            checkBoxTomatos.Checked = false;
            checkBoxGreenPeppers.Checked = false;

            //reset CrustType
            radioButtonThinCurst.Checked = true;

            //reset Where to Eat
            radioButtonEatIn.Checked = true;

            //Reset Order Button
            buttonOrder.Enabled = true;

        }

        private void radioButtonSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void radioButtonMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void radioButtonLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void radioButtonThinCurst_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        private void radioButtonThickCurst_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        private void radioButtonEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void radioButtonTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void checkBoxExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void checkBoxMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void checkBoxTomatos_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void checkBoxOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void checkBoxOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void checkBoxGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void FormPizzaOrder_Load(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }
    }
}
