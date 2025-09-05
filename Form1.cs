namespace LunchOrder
{
    public partial class JaxonZaleskiLunchOrderApp : Form
    {
        public JaxonZaleskiLunchOrderApp()
        {
            InitializeComponent();
            radioBtnHamburger.Checked = true;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void clearTotals()
        {
            txtSubtotal.Text = "";
            txtSalesTax.Text = "";
            txtOrderTotal.Text = "";
        }

        private void clearAddOns()
        {
            addon1.Checked = false;
            addon2.Checked = false;
            addon3.Checked = false;
        }
        //Jaxon Zaleski
        private void radioBtnHamburger_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBtnHamburger.Checked == true)
            {
                addonGroupBox.Text = "Add-on Items ($0.75/each)";
                addon1.Text = "Lettuce, tomato, and onions";
                addon1.Checked = false;
                addon2.Text = "Ketchup, mustard, and mayo";
                addon2.Checked = false;
                addon3.Text = "French fries";
                addon3.Checked = false;
            }
        }
        //Jaxon Zaleski
        private void radioBtnPizza_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBtnPizza.Checked == true)
            {
                addonGroupBox.Text = "Add-on Items ($0.50/each)";
                addon1.Text = "Pepperoni";
                addon1.Checked = false;
                addon2.Text = "Sausage";
                addon2.Checked = false;
                addon3.Text = "Olives";
                addon3.Checked = false;
            }
        }
        //Jaxon Zaeski
        private void radioBtnSalad_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBtnSalad.Checked == true)
            {
                addonGroupBox.Text = "Add-on Items ($0.25/each)";
                addon1.Text = "Croutons";
                addon1.Checked = false;
                addon2.Text = "Bacon bits";
                addon2.Checked = false;
                addon3.Text = "Bread sticks";
                addon3.Checked = false;
            }
        }
        //Jaxon Zaleski
        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            decimal subtotal = 0M;
            decimal salesTax = 0.0775M;

            if (radioBtnHamburger.Checked == true)
            {
                subtotal += 6.95M;
                if (addon1.Checked == true)
                {
                    subtotal += 0.75M;
                }
                if (addon2.Checked == true)
                {
                    subtotal += 0.75M;
                }
                if (addon3.Checked == true)
                {
                    subtotal += 0.75M;
                }
            } else if (radioBtnPizza.Checked == true)
            {
                subtotal += 5.95M;
                if (addon1.Checked == true)
                {
                    subtotal += 0.50M;
                }
                if (addon2.Checked == true)
                {
                    subtotal += 0.50M;
                }
                if (addon3.Checked == true)
                {
                    subtotal += 0.50M;
                }
            } else if (radioBtnSalad.Checked == true)
            {
                subtotal += 4.95M;
                if (addon1.Checked == true)
                {
                    subtotal += 0.25M;
                }
                if (addon2.Checked == true)
                {
                    subtotal += 0.25M;
                }
                if (addon3.Checked == true)
                {
                    subtotal += 0.25M;
                }
            }
            txtSubtotal.Text = subtotal.ToString("c");
            txtSalesTax.Text = (subtotal * salesTax).ToString("c");
            txtOrderTotal.Text = (subtotal + (subtotal * salesTax)).ToString("c");
        }
    }
}
