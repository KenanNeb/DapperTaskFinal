using System.Globalization;

namespace DapperTask
{
    /// <summary>Dialog for entering or editing one product.</summary>
    public partial class Form2 : Form
    {
        public Product Product { get; private set; } = new();

        public Form2()
        {
            InitializeComponent();
            Text = "Add Product";
        }

        public Form2(Product product) : this()
        {
            Text = "Edit Product";
            prodname_tbox.Text = product.Name;
            prodcountry_tbox.Text = product.Country;
            prodcost_tbox.Text = product.Cost.ToString(CultureInfo.CurrentCulture);
        }

        private void ok_btn_Click(object sender, EventArgs e)
        {
            var name = prodname_tbox.Text.Trim();
            var country = prodcountry_tbox.Text.Trim();

            if (name.Length == 0)
            {
                MessageBox.Show("Enter a product name.");
                return;
            }
            if (country.Length == 0)
            {
                MessageBox.Show("Enter the origin country.");
                return;
            }
            if (!TryParseCost(prodcost_tbox.Text, out var cost) || cost < 0)
            {
                MessageBox.Show("Enter a valid cost (a number of 0 or more).");
                return;
            }

            Product = new Product { Name = name, Country = country, Cost = cost };
            DialogResult = DialogResult.OK;
        }

        // Accepts both 12.5 and 12,5 so it works with any regional setting.
        private static bool TryParseCost(string text, out decimal cost) =>
            decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out cost) ||
            decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out cost);

        private void cancel_btn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
