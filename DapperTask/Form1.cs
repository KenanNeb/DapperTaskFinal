namespace DapperTask
{
    public partial class Form1 : Form
    {
        private const string ConnectionString =
            @"Data Source=DESKTOP-7HUNHTF;Integrated Security=True;ApplicationIntent=ReadWrite;Initial Catalog=Catalog;TrustServerCertificate=True;";

        private readonly ProductRepository _repository = new(ConnectionString);

        public Form1()
        {
            InitializeComponent();
            Load += (_, _) => LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                listBox1.Items.Clear();
                foreach (var product in _repository.GetAll())
                    listBox1.Items.Add(product);
            }
            catch (Exception ex)
            {
                ShowError("Could not load products", ex);
            }
        }

        private Product? SelectedProduct => listBox1.SelectedItem as Product;

        private void add_btn_Click(object sender, EventArgs e)
        {
            using var form = new Form2();
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var product = _repository.Add(form.Product);
                listBox1.Items.Add(product);
                listBox1.SelectedItem = product;
            }
            catch (Exception ex)
            {
                ShowError("Could not add the product", ex);
            }
        }

        private void edit_btn_Click(object sender, EventArgs e)
        {
            var selected = SelectedProduct;
            if (selected is null)
            {
                MessageBox.Show("Select a product first.");
                return;
            }

            using var form = new Form2(selected);
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var edited = form.Product;
                edited.Id = selected.Id;
                if (!_repository.Update(edited))
                {
                    MessageBox.Show("This product no longer exists in the database.");
                    LoadProducts();
                    return;
                }
                listBox1.Items[listBox1.SelectedIndex] = edited;
            }
            catch (Exception ex)
            {
                ShowError("Could not update the product", ex);
            }
        }

        private void remove_btn_Click(object sender, EventArgs e)
        {
            var selected = SelectedProduct;
            if (selected is null)
            {
                MessageBox.Show("Select a product first.");
                return;
            }

            if (MessageBox.Show($"Delete \"{selected.Name}\"?", "Remove Product",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _repository.Remove(selected.Id);
                listBox1.Items.Remove(selected);
            }
            catch (Exception ex)
            {
                ShowError("Could not remove the product", ex);
            }
        }

        // Clears only the list on screen; the database is not touched.
        private void clear_btn_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
        }

        private static void ShowError(string message, Exception ex) =>
            MessageBox.Show($"{message}:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
