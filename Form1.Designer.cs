namespace LunchOrder
{
    partial class JaxonZaleskiLunchOrderApp
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gbxMainCourse = new GroupBox();
            radioBtnSalad = new RadioButton();
            radioBtnPizza = new RadioButton();
            radioBtnHamburger = new RadioButton();
            groupBox2 = new GroupBox();
            txtOrderTotal = new TextBox();
            label3 = new Label();
            txtSalesTax = new TextBox();
            label2 = new Label();
            txtSubtotal = new TextBox();
            label1 = new Label();
            addon3 = new CheckBox();
            btnPlaceOrder = new Button();
            btnExit = new Button();
            addonGroupBox = new GroupBox();
            addon1 = new CheckBox();
            addon2 = new CheckBox();
            gbxMainCourse.SuspendLayout();
            groupBox2.SuspendLayout();
            addonGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // gbxMainCourse
            // 
            gbxMainCourse.Controls.Add(radioBtnSalad);
            gbxMainCourse.Controls.Add(radioBtnPizza);
            gbxMainCourse.Controls.Add(radioBtnHamburger);
            gbxMainCourse.Location = new Point(39, 22);
            gbxMainCourse.Margin = new Padding(2);
            gbxMainCourse.Name = "gbxMainCourse";
            gbxMainCourse.Padding = new Padding(2);
            gbxMainCourse.Size = new Size(182, 130);
            gbxMainCourse.TabIndex = 0;
            gbxMainCourse.TabStop = false;
            gbxMainCourse.Text = "Main Course";
            // 
            // radioBtnSalad
            // 
            radioBtnSalad.AutoSize = true;
            radioBtnSalad.Location = new Point(5, 85);
            radioBtnSalad.Name = "radioBtnSalad";
            radioBtnSalad.Size = new Size(116, 24);
            radioBtnSalad.TabIndex = 5;
            radioBtnSalad.TabStop = true;
            radioBtnSalad.Text = "Salad - $4.95";
            radioBtnSalad.UseVisualStyleBackColor = true;
            radioBtnSalad.CheckedChanged += radioBtnSalad_CheckedChanged;
            // 
            // radioBtnPizza
            // 
            radioBtnPizza.AutoSize = true;
            radioBtnPizza.Location = new Point(5, 55);
            radioBtnPizza.Name = "radioBtnPizza";
            radioBtnPizza.Size = new Size(113, 24);
            radioBtnPizza.TabIndex = 6;
            radioBtnPizza.TabStop = true;
            radioBtnPizza.Text = "Pizza - $5.95";
            radioBtnPizza.UseVisualStyleBackColor = true;
            radioBtnPizza.CheckedChanged += radioBtnPizza_CheckedChanged;
            // 
            // radioBtnHamburger
            // 
            radioBtnHamburger.AutoSize = true;
            radioBtnHamburger.Location = new Point(5, 25);
            radioBtnHamburger.Name = "radioBtnHamburger";
            radioBtnHamburger.Size = new Size(155, 24);
            radioBtnHamburger.TabIndex = 4;
            radioBtnHamburger.TabStop = true;
            radioBtnHamburger.Text = "Hamburger - $6.95";
            radioBtnHamburger.UseVisualStyleBackColor = true;
            radioBtnHamburger.CheckedChanged += radioBtnHamburger_CheckedChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtOrderTotal);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(txtSalesTax);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(txtSubtotal);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(39, 178);
            groupBox2.Margin = new Padding(2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2);
            groupBox2.Size = new Size(297, 154);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Order Total";
            // 
            // txtOrderTotal
            // 
            txtOrderTotal.Enabled = false;
            txtOrderTotal.Location = new Point(128, 102);
            txtOrderTotal.Margin = new Padding(2);
            txtOrderTotal.Name = "txtOrderTotal";
            txtOrderTotal.ReadOnly = true;
            txtOrderTotal.Size = new Size(121, 27);
            txtOrderTotal.TabIndex = 5;
            txtOrderTotal.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 106);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(87, 20);
            label3.TabIndex = 4;
            label3.Text = "Order Total:";
            // 
            // txtSalesTax
            // 
            txtSalesTax.Enabled = false;
            txtSalesTax.Location = new Point(128, 66);
            txtSalesTax.Margin = new Padding(2);
            txtSalesTax.Name = "txtSalesTax";
            txtSalesTax.ReadOnly = true;
            txtSalesTax.Size = new Size(121, 27);
            txtSalesTax.TabIndex = 3;
            txtSalesTax.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 70);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 2;
            label2.Text = "Tax (7.75%):";
            // 
            // txtSubtotal
            // 
            txtSubtotal.Enabled = false;
            txtSubtotal.Location = new Point(128, 30);
            txtSubtotal.Margin = new Padding(2);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.ReadOnly = true;
            txtSubtotal.Size = new Size(121, 27);
            txtSubtotal.TabIndex = 1;
            txtSubtotal.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 34);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(68, 20);
            label1.TabIndex = 0;
            label1.Text = "Subtotal:";
            // 
            // addon3
            // 
            addon3.AutoSize = true;
            addon3.Location = new Point(20, 85);
            addon3.Name = "addon3";
            addon3.Size = new Size(108, 24);
            addon3.TabIndex = 2;
            addon3.Text = "French Fries";
            addon3.UseVisualStyleBackColor = true;
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.Location = new Point(399, 189);
            btnPlaceOrder.Margin = new Padding(2);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.Size = new Size(89, 34);
            btnPlaceOrder.TabIndex = 2;
            btnPlaceOrder.Text = "Place &Order";
            btnPlaceOrder.UseVisualStyleBackColor = true;
            btnPlaceOrder.Click += btnPlaceOrder_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(399, 298);
            btnExit.Margin = new Padding(2);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(89, 34);
            btnExit.TabIndex = 3;
            btnExit.Text = "E&xit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // addonGroupBox
            // 
            addonGroupBox.Controls.Add(addon3);
            addonGroupBox.Controls.Add(addon1);
            addonGroupBox.Controls.Add(addon2);
            addonGroupBox.Location = new Point(244, 22);
            addonGroupBox.Name = "addonGroupBox";
            addonGroupBox.Size = new Size(244, 139);
            addonGroupBox.TabIndex = 7;
            addonGroupBox.TabStop = false;
            addonGroupBox.Text = "Add-on Items ($0.75/Each)";
            // 
            // addon1
            // 
            addon1.AutoSize = true;
            addon1.Location = new Point(20, 26);
            addon1.Name = "addon1";
            addon1.Size = new Size(225, 24);
            addon1.TabIndex = 0;
            addon1.Text = "Lettuce, Tomatos, and Onions";
            addon1.UseVisualStyleBackColor = true;
            // 
            // addon2
            // 
            addon2.AutoSize = true;
            addon2.Location = new Point(20, 55);
            addon2.Name = "addon2";
            addon2.Size = new Size(219, 24);
            addon2.TabIndex = 1;
            addon2.Text = "Kecthup, Mustard, and Mayo";
            addon2.UseVisualStyleBackColor = true;
            // 
            // JaxonZaleskiLunchOrderApp
            // 
            AcceptButton = btnPlaceOrder;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnExit;
            ClientSize = new Size(520, 378);
            Controls.Add(addonGroupBox);
            Controls.Add(btnExit);
            Controls.Add(btnPlaceOrder);
            Controls.Add(groupBox2);
            Controls.Add(gbxMainCourse);
            Margin = new Padding(2);
            Name = "JaxonZaleskiLunchOrderApp";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Jaxon Zaleski Lunch Order App";
            gbxMainCourse.ResumeLayout(false);
            gbxMainCourse.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            addonGroupBox.ResumeLayout(false);
            addonGroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.GroupBox gbxMainCourse;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtOrderTotal;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSalesTax;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnPlaceOrder;
        private System.Windows.Forms.Button btnExit;
        private RadioButton radioBtnHamburger;
        private RadioButton radioBtnSalad;
        private RadioButton radioBtnPizza;
        private CheckBox addon3;
        private GroupBox addonGroupBox;
        private CheckBox addon1;
        private CheckBox addon2;
    }
}
