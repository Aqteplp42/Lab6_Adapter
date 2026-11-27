using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab6_Adapter
{
    public partial class fMain : Form
    {
        private ApplicationService applicationService;

        public fMain()
        {
            InitializeComponent();

            loadButton.Click -= loadButton_Click;
            loadButton.Click += loadButton_Click;

            // Налаштування таблиці
            productsGrid.ReadOnly = true;
            productsGrid.AllowUserToAddRows = false;
            productsGrid.AllowUserToDeleteRows = false;
            productsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            productsGrid.RowHeadersVisible = false;

            // Створення адаптера
            applicationService = new ApplicationService(
                new MySQLAdapter(new MySQLDatabase()));
        }

        private void fMain_Load(object sender, EventArgs e)
        {

        }

        private void loadButton_Click(object sender, EventArgs e)
        {
            try
            {
                IDataAdapter adapter;

                if (sourceComboBox.SelectedItem.ToString() == "MySQL")
                {
                    adapter = new MySQLAdapter(
                        new MySQLDatabase()
                    );
                }
                else
                {
                    adapter = new MongoDBAdapter(
                        new MongoDBDatabase()
                    );
                }

                applicationService.SetAdapter(adapter);

                var products = applicationService.DisplayData();

                productsGrid.DataSource = null;
                productsGrid.DataSource = products;

                productsGrid.Columns["Id"].HeaderText = "ID";
                productsGrid.Columns["Name"].HeaderText = "Назва товару";
                productsGrid.Columns["Price"].HeaderText = "Ціна";
                productsGrid.Columns["Quantity"].HeaderText = "Кількість";

                productsGrid.Columns["Price"].DefaultCellStyle.Format = "N2";

                statusLabel.ForeColor = Color.FromArgb(30, 140, 80);

                statusLabel.Text =
                    $"Успішно завантажено {products.Count} записів. " +
                    $"Джерело: {sourceComboBox.SelectedItem}";
            }
            catch (Exception ex)
            {
                statusLabel.ForeColor = Color.Red;
                statusLabel.Text = "Помилка: " + ex.Message;

                MessageBox.Show(
                    ex.Message,
                    "Помилка завантаження",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
