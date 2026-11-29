using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RestaurantInventory.UI
{
    public partial class AmountForm : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal Amount { get; set; }
        public AmountForm()
        {
            InitializeComponent();
        }

        private void AmountForm_Load(object sender, EventArgs e)
        {

        }

        private void btnAddAmountIngredient_Click(object sender, EventArgs e)
        {
            Amount = Math.Abs(nudAmountIngredient.Value);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
