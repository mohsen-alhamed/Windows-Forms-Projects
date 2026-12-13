namespace PizzaProject
{
    partial class FormPizzaOrder
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Heading = new System.Windows.Forms.Label();
            this.groupBoxSize = new System.Windows.Forms.GroupBox();
            this.radioButtonMedium = new System.Windows.Forms.RadioButton();
            this.radioButtonLarge = new System.Windows.Forms.RadioButton();
            this.radioButtonSmall = new System.Windows.Forms.RadioButton();
            this.groupBoxCurstType = new System.Windows.Forms.GroupBox();
            this.radioButtonThickCurst = new System.Windows.Forms.RadioButton();
            this.radioButtonThinCurst = new System.Windows.Forms.RadioButton();
            this.buttonOrder = new System.Windows.Forms.Button();
            this.buttonReset = new System.Windows.Forms.Button();
            this.groupBoxToppings = new System.Windows.Forms.GroupBox();
            this.checkBoxGreenPeppers = new System.Windows.Forms.CheckBox();
            this.checkBoxTomatos = new System.Windows.Forms.CheckBox();
            this.checkBoxOlives = new System.Windows.Forms.CheckBox();
            this.checkBoxMushrooms = new System.Windows.Forms.CheckBox();
            this.checkBoxOnion = new System.Windows.Forms.CheckBox();
            this.checkBoxExtraCheese = new System.Windows.Forms.CheckBox();
            this.groupBoxOrderSummary = new System.Windows.Forms.GroupBox();
            this.labelTotalPrice = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.labelWhereToEat = new System.Windows.Forms.Label();
            this.labelCrustType = new System.Windows.Forms.Label();
            this.labelToppings = new System.Windows.Forms.Label();
            this.labelSize = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxWhereToEat = new System.Windows.Forms.GroupBox();
            this.radioButtonTakeOut = new System.Windows.Forms.RadioButton();
            this.radioButtonEatIn = new System.Windows.Forms.RadioButton();
            this.groupBoxSize.SuspendLayout();
            this.groupBoxCurstType.SuspendLayout();
            this.groupBoxToppings.SuspendLayout();
            this.groupBoxOrderSummary.SuspendLayout();
            this.groupBoxWhereToEat.SuspendLayout();
            this.SuspendLayout();
            // 
            // Heading
            // 
            this.Heading.AutoSize = true;
            this.Heading.Font = new System.Drawing.Font("Gadugi", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Heading.ForeColor = System.Drawing.Color.Red;
            this.Heading.Location = new System.Drawing.Point(249, 9);
            this.Heading.Name = "Heading";
            this.Heading.Size = new System.Drawing.Size(567, 72);
            this.Heading.TabIndex = 0;
            this.Heading.Text = "MAKE YOUR PIZZA";
            // 
            // groupBoxSize
            // 
            this.groupBoxSize.Controls.Add(this.radioButtonMedium);
            this.groupBoxSize.Controls.Add(this.radioButtonLarge);
            this.groupBoxSize.Controls.Add(this.radioButtonSmall);
            this.groupBoxSize.Location = new System.Drawing.Point(57, 154);
            this.groupBoxSize.Name = "groupBoxSize";
            this.groupBoxSize.Size = new System.Drawing.Size(262, 180);
            this.groupBoxSize.TabIndex = 0;
            this.groupBoxSize.TabStop = false;
            this.groupBoxSize.Text = "Size";
            // 
            // radioButtonMedium
            // 
            this.radioButtonMedium.AutoSize = true;
            this.radioButtonMedium.Location = new System.Drawing.Point(30, 91);
            this.radioButtonMedium.Name = "radioButtonMedium";
            this.radioButtonMedium.Size = new System.Drawing.Size(76, 20);
            this.radioButtonMedium.TabIndex = 1;
            this.radioButtonMedium.TabStop = true;
            this.radioButtonMedium.Tag = "30";
            this.radioButtonMedium.Text = "Medium";
            this.radioButtonMedium.UseVisualStyleBackColor = true;
            this.radioButtonMedium.CheckedChanged += new System.EventHandler(this.radioButtonMedium_CheckedChanged);
            // 
            // radioButtonLarge
            // 
            this.radioButtonLarge.AutoSize = true;
            this.radioButtonLarge.Location = new System.Drawing.Point(30, 142);
            this.radioButtonLarge.Name = "radioButtonLarge";
            this.radioButtonLarge.Size = new System.Drawing.Size(63, 20);
            this.radioButtonLarge.TabIndex = 2;
            this.radioButtonLarge.TabStop = true;
            this.radioButtonLarge.Tag = "40";
            this.radioButtonLarge.Text = "Large";
            this.radioButtonLarge.UseVisualStyleBackColor = true;
            this.radioButtonLarge.CheckedChanged += new System.EventHandler(this.radioButtonLarge_CheckedChanged);
            // 
            // radioButtonSmall
            // 
            this.radioButtonSmall.AutoSize = true;
            this.radioButtonSmall.Location = new System.Drawing.Point(30, 40);
            this.radioButtonSmall.Name = "radioButtonSmall";
            this.radioButtonSmall.Size = new System.Drawing.Size(62, 20);
            this.radioButtonSmall.TabIndex = 0;
            this.radioButtonSmall.TabStop = true;
            this.radioButtonSmall.Tag = "20";
            this.radioButtonSmall.Text = "Small";
            this.radioButtonSmall.UseVisualStyleBackColor = true;
            this.radioButtonSmall.CheckedChanged += new System.EventHandler(this.radioButtonSmall_CheckedChanged);
            // 
            // groupBoxCurstType
            // 
            this.groupBoxCurstType.Controls.Add(this.radioButtonThickCurst);
            this.groupBoxCurstType.Controls.Add(this.radioButtonThinCurst);
            this.groupBoxCurstType.Location = new System.Drawing.Point(57, 352);
            this.groupBoxCurstType.Name = "groupBoxCurstType";
            this.groupBoxCurstType.Size = new System.Drawing.Size(262, 133);
            this.groupBoxCurstType.TabIndex = 0;
            this.groupBoxCurstType.TabStop = false;
            this.groupBoxCurstType.Text = "Curst Type";
            // 
            // radioButtonThickCurst
            // 
            this.radioButtonThickCurst.AutoSize = true;
            this.radioButtonThickCurst.Location = new System.Drawing.Point(30, 91);
            this.radioButtonThickCurst.Name = "radioButtonThickCurst";
            this.radioButtonThickCurst.Size = new System.Drawing.Size(94, 20);
            this.radioButtonThickCurst.TabIndex = 4;
            this.radioButtonThickCurst.TabStop = true;
            this.radioButtonThickCurst.Tag = "10";
            this.radioButtonThickCurst.Text = "Thick Curst";
            this.radioButtonThickCurst.UseVisualStyleBackColor = true;
            this.radioButtonThickCurst.CheckedChanged += new System.EventHandler(this.radioButtonThickCurst_CheckedChanged);
            // 
            // radioButtonThinCurst
            // 
            this.radioButtonThinCurst.AutoSize = true;
            this.radioButtonThinCurst.Location = new System.Drawing.Point(30, 40);
            this.radioButtonThinCurst.Name = "radioButtonThinCurst";
            this.radioButtonThinCurst.Size = new System.Drawing.Size(87, 20);
            this.radioButtonThinCurst.TabIndex = 3;
            this.radioButtonThinCurst.TabStop = true;
            this.radioButtonThinCurst.Tag = "0";
            this.radioButtonThinCurst.Text = "Thin Curst";
            this.radioButtonThinCurst.UseVisualStyleBackColor = true;
            this.radioButtonThinCurst.CheckedChanged += new System.EventHandler(this.radioButtonThinCurst_CheckedChanged);
            // 
            // buttonOrder
            // 
            this.buttonOrder.Location = new System.Drawing.Point(380, 508);
            this.buttonOrder.Name = "buttonOrder";
            this.buttonOrder.Size = new System.Drawing.Size(128, 49);
            this.buttonOrder.TabIndex = 13;
            this.buttonOrder.Text = "Order Pizza";
            this.buttonOrder.UseVisualStyleBackColor = true;
            this.buttonOrder.Click += new System.EventHandler(this.buttonOrder_Click);
            // 
            // buttonReset
            // 
            this.buttonReset.Location = new System.Drawing.Point(584, 508);
            this.buttonReset.Name = "buttonReset";
            this.buttonReset.Size = new System.Drawing.Size(128, 49);
            this.buttonReset.TabIndex = 14;
            this.buttonReset.Text = "Reset Form";
            this.buttonReset.UseVisualStyleBackColor = true;
            this.buttonReset.Click += new System.EventHandler(this.buttonReset_Click);
            // 
            // groupBoxToppings
            // 
            this.groupBoxToppings.Controls.Add(this.checkBoxGreenPeppers);
            this.groupBoxToppings.Controls.Add(this.checkBoxTomatos);
            this.groupBoxToppings.Controls.Add(this.checkBoxOlives);
            this.groupBoxToppings.Controls.Add(this.checkBoxMushrooms);
            this.groupBoxToppings.Controls.Add(this.checkBoxOnion);
            this.groupBoxToppings.Controls.Add(this.checkBoxExtraCheese);
            this.groupBoxToppings.Location = new System.Drawing.Point(380, 154);
            this.groupBoxToppings.Name = "groupBoxToppings";
            this.groupBoxToppings.Size = new System.Drawing.Size(332, 180);
            this.groupBoxToppings.TabIndex = 0;
            this.groupBoxToppings.TabStop = false;
            this.groupBoxToppings.Tag = "";
            this.groupBoxToppings.Text = "Toppings";
            // 
            // checkBoxGreenPeppers
            // 
            this.checkBoxGreenPeppers.AutoSize = true;
            this.checkBoxGreenPeppers.Location = new System.Drawing.Point(192, 143);
            this.checkBoxGreenPeppers.Name = "checkBoxGreenPeppers";
            this.checkBoxGreenPeppers.Size = new System.Drawing.Size(121, 20);
            this.checkBoxGreenPeppers.TabIndex = 10;
            this.checkBoxGreenPeppers.Tag = "5";
            this.checkBoxGreenPeppers.Text = "Green Peppers";
            this.checkBoxGreenPeppers.UseVisualStyleBackColor = true;
            this.checkBoxGreenPeppers.CheckedChanged += new System.EventHandler(this.checkBoxGreenPeppers_CheckedChanged);
            // 
            // checkBoxTomatos
            // 
            this.checkBoxTomatos.AutoSize = true;
            this.checkBoxTomatos.Location = new System.Drawing.Point(18, 142);
            this.checkBoxTomatos.Name = "checkBoxTomatos";
            this.checkBoxTomatos.Size = new System.Drawing.Size(83, 20);
            this.checkBoxTomatos.TabIndex = 7;
            this.checkBoxTomatos.Tag = "5";
            this.checkBoxTomatos.Text = "Tomatos";
            this.checkBoxTomatos.UseVisualStyleBackColor = true;
            this.checkBoxTomatos.CheckedChanged += new System.EventHandler(this.checkBoxTomatos_CheckedChanged);
            // 
            // checkBoxOlives
            // 
            this.checkBoxOlives.AutoSize = true;
            this.checkBoxOlives.Location = new System.Drawing.Point(192, 92);
            this.checkBoxOlives.Name = "checkBoxOlives";
            this.checkBoxOlives.Size = new System.Drawing.Size(67, 20);
            this.checkBoxOlives.TabIndex = 9;
            this.checkBoxOlives.Tag = "5";
            this.checkBoxOlives.Text = "Olives";
            this.checkBoxOlives.UseVisualStyleBackColor = true;
            this.checkBoxOlives.CheckedChanged += new System.EventHandler(this.checkBoxOlives_CheckedChanged);
            // 
            // checkBoxMushrooms
            // 
            this.checkBoxMushrooms.AutoSize = true;
            this.checkBoxMushrooms.Location = new System.Drawing.Point(18, 92);
            this.checkBoxMushrooms.Name = "checkBoxMushrooms";
            this.checkBoxMushrooms.Size = new System.Drawing.Size(99, 20);
            this.checkBoxMushrooms.TabIndex = 6;
            this.checkBoxMushrooms.Tag = "5";
            this.checkBoxMushrooms.Text = "Mushrooms";
            this.checkBoxMushrooms.UseVisualStyleBackColor = true;
            this.checkBoxMushrooms.CheckedChanged += new System.EventHandler(this.checkBoxMushrooms_CheckedChanged);
            // 
            // checkBoxOnion
            // 
            this.checkBoxOnion.AutoSize = true;
            this.checkBoxOnion.Location = new System.Drawing.Point(192, 41);
            this.checkBoxOnion.Name = "checkBoxOnion";
            this.checkBoxOnion.Size = new System.Drawing.Size(64, 20);
            this.checkBoxOnion.TabIndex = 8;
            this.checkBoxOnion.Tag = "5";
            this.checkBoxOnion.Text = "Onion";
            this.checkBoxOnion.UseVisualStyleBackColor = true;
            this.checkBoxOnion.CheckedChanged += new System.EventHandler(this.checkBoxOnion_CheckedChanged);
            // 
            // checkBoxExtraCheese
            // 
            this.checkBoxExtraCheese.AutoSize = true;
            this.checkBoxExtraCheese.Location = new System.Drawing.Point(18, 41);
            this.checkBoxExtraCheese.Name = "checkBoxExtraCheese";
            this.checkBoxExtraCheese.Size = new System.Drawing.Size(109, 20);
            this.checkBoxExtraCheese.TabIndex = 5;
            this.checkBoxExtraCheese.Tag = "5";
            this.checkBoxExtraCheese.Text = "Extra Cheese";
            this.checkBoxExtraCheese.UseVisualStyleBackColor = true;
            this.checkBoxExtraCheese.CheckedChanged += new System.EventHandler(this.checkBoxExtraCheese_CheckedChanged);
            // 
            // groupBoxOrderSummary
            // 
            this.groupBoxOrderSummary.Controls.Add(this.labelTotalPrice);
            this.groupBoxOrderSummary.Controls.Add(this.label5);
            this.groupBoxOrderSummary.Controls.Add(this.label4);
            this.groupBoxOrderSummary.Controls.Add(this.label3);
            this.groupBoxOrderSummary.Controls.Add(this.label2);
            this.groupBoxOrderSummary.Controls.Add(this.labelWhereToEat);
            this.groupBoxOrderSummary.Controls.Add(this.labelCrustType);
            this.groupBoxOrderSummary.Controls.Add(this.labelToppings);
            this.groupBoxOrderSummary.Controls.Add(this.labelSize);
            this.groupBoxOrderSummary.Controls.Add(this.label1);
            this.groupBoxOrderSummary.Location = new System.Drawing.Point(736, 154);
            this.groupBoxOrderSummary.Name = "groupBoxOrderSummary";
            this.groupBoxOrderSummary.Size = new System.Drawing.Size(397, 432);
            this.groupBoxOrderSummary.TabIndex = 1;
            this.groupBoxOrderSummary.TabStop = false;
            this.groupBoxOrderSummary.Text = "Order Summary";
            // 
            // labelTotalPrice
            // 
            this.labelTotalPrice.AutoSize = true;
            this.labelTotalPrice.Font = new System.Drawing.Font("Nirmala Text", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.labelTotalPrice.Location = new System.Drawing.Point(104, 328);
            this.labelTotalPrice.Name = "labelTotalPrice";
            this.labelTotalPrice.Size = new System.Drawing.Size(69, 54);
            this.labelTotalPrice.TabIndex = 0;
            this.labelTotalPrice.Text = "$0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 289);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 18);
            this.label5.TabIndex = 0;
            this.label5.Text = "Total Price:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 208);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 18);
            this.label4.TabIndex = 0;
            this.label4.Text = "Where To Eat:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 179);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 18);
            this.label3.TabIndex = 0;
            this.label3.Text = "Crust Type:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "Toppings:";
            // 
            // labelWhereToEat
            // 
            this.labelWhereToEat.AutoSize = true;
            this.labelWhereToEat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWhereToEat.Location = new System.Drawing.Point(119, 238);
            this.labelWhereToEat.Name = "labelWhereToEat";
            this.labelWhereToEat.Size = new System.Drawing.Size(0, 18);
            this.labelWhereToEat.TabIndex = 0;
            // 
            // labelCrustType
            // 
            this.labelCrustType.AutoSize = true;
            this.labelCrustType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCrustType.Location = new System.Drawing.Point(119, 179);
            this.labelCrustType.Name = "labelCrustType";
            this.labelCrustType.Size = new System.Drawing.Size(0, 18);
            this.labelCrustType.TabIndex = 0;
            // 
            // labelToppings
            // 
            this.labelToppings.AutoSize = true;
            this.labelToppings.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelToppings.Location = new System.Drawing.Point(6, 123);
            this.labelToppings.Name = "labelToppings";
            this.labelToppings.Size = new System.Drawing.Size(0, 16);
            this.labelToppings.TabIndex = 0;
            // 
            // labelSize
            // 
            this.labelSize.AutoSize = true;
            this.labelSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSize.Location = new System.Drawing.Point(58, 42);
            this.labelSize.Name = "labelSize";
            this.labelSize.Size = new System.Drawing.Size(0, 18);
            this.labelSize.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Size:";
            // 
            // groupBoxWhereToEat
            // 
            this.groupBoxWhereToEat.Controls.Add(this.radioButtonTakeOut);
            this.groupBoxWhereToEat.Controls.Add(this.radioButtonEatIn);
            this.groupBoxWhereToEat.Location = new System.Drawing.Point(380, 352);
            this.groupBoxWhereToEat.Name = "groupBoxWhereToEat";
            this.groupBoxWhereToEat.Size = new System.Drawing.Size(332, 95);
            this.groupBoxWhereToEat.TabIndex = 0;
            this.groupBoxWhereToEat.TabStop = false;
            this.groupBoxWhereToEat.Text = "Where To Eat";
            // 
            // radioButtonTakeOut
            // 
            this.radioButtonTakeOut.AutoSize = true;
            this.radioButtonTakeOut.Location = new System.Drawing.Point(219, 49);
            this.radioButtonTakeOut.Name = "radioButtonTakeOut";
            this.radioButtonTakeOut.Size = new System.Drawing.Size(83, 20);
            this.radioButtonTakeOut.TabIndex = 12;
            this.radioButtonTakeOut.TabStop = true;
            this.radioButtonTakeOut.Text = "Take Out";
            this.radioButtonTakeOut.UseVisualStyleBackColor = true;
            this.radioButtonTakeOut.CheckedChanged += new System.EventHandler(this.radioButtonTakeOut_CheckedChanged);
            // 
            // radioButtonEatIn
            // 
            this.radioButtonEatIn.AutoSize = true;
            this.radioButtonEatIn.Location = new System.Drawing.Point(18, 49);
            this.radioButtonEatIn.Name = "radioButtonEatIn";
            this.radioButtonEatIn.Size = new System.Drawing.Size(61, 20);
            this.radioButtonEatIn.TabIndex = 11;
            this.radioButtonEatIn.TabStop = true;
            this.radioButtonEatIn.Text = "Eat In";
            this.radioButtonEatIn.UseVisualStyleBackColor = true;
            this.radioButtonEatIn.CheckedChanged += new System.EventHandler(this.radioButtonEatIn_CheckedChanged);
            // 
            // FormPizzaOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1145, 598);
            this.Controls.Add(this.buttonReset);
            this.Controls.Add(this.buttonOrder);
            this.Controls.Add(this.groupBoxCurstType);
            this.Controls.Add(this.groupBoxWhereToEat);
            this.Controls.Add(this.groupBoxToppings);
            this.Controls.Add(this.groupBoxOrderSummary);
            this.Controls.Add(this.groupBoxSize);
            this.Controls.Add(this.Heading);
            this.Name = "FormPizzaOrder";
            this.Text = "FormOrderPizza";
            this.Load += new System.EventHandler(this.FormPizzaOrder_Load);
            this.groupBoxSize.ResumeLayout(false);
            this.groupBoxSize.PerformLayout();
            this.groupBoxCurstType.ResumeLayout(false);
            this.groupBoxCurstType.PerformLayout();
            this.groupBoxToppings.ResumeLayout(false);
            this.groupBoxToppings.PerformLayout();
            this.groupBoxOrderSummary.ResumeLayout(false);
            this.groupBoxOrderSummary.PerformLayout();
            this.groupBoxWhereToEat.ResumeLayout(false);
            this.groupBoxWhereToEat.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Heading;
        private System.Windows.Forms.GroupBox groupBoxSize;
        private System.Windows.Forms.RadioButton radioButtonSmall;
        private System.Windows.Forms.RadioButton radioButtonMedium;
        private System.Windows.Forms.RadioButton radioButtonLarge;
        private System.Windows.Forms.GroupBox groupBoxCurstType;
        private System.Windows.Forms.RadioButton radioButtonThickCurst;
        private System.Windows.Forms.RadioButton radioButtonThinCurst;
        private System.Windows.Forms.Button buttonOrder;
        private System.Windows.Forms.Button buttonReset;
        private System.Windows.Forms.GroupBox groupBoxToppings;
        private System.Windows.Forms.CheckBox checkBoxTomatos;
        private System.Windows.Forms.CheckBox checkBoxMushrooms;
        private System.Windows.Forms.CheckBox checkBoxExtraCheese;
        private System.Windows.Forms.CheckBox checkBoxGreenPeppers;
        private System.Windows.Forms.CheckBox checkBoxOlives;
        private System.Windows.Forms.CheckBox checkBoxOnion;
        private System.Windows.Forms.GroupBox groupBoxOrderSummary;
        private System.Windows.Forms.GroupBox groupBoxWhereToEat;
        private System.Windows.Forms.RadioButton radioButtonTakeOut;
        private System.Windows.Forms.RadioButton radioButtonEatIn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelTotalPrice;
        private System.Windows.Forms.Label labelSize;
        private System.Windows.Forms.Label labelWhereToEat;
        private System.Windows.Forms.Label labelCrustType;
        private System.Windows.Forms.Label labelToppings;
    }
}

