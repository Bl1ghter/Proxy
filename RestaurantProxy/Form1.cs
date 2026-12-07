using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantProxy
{
    public partial class Form1 : Form
    {
        private OrderProxy proxy = new OrderProxy();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string dish = comboBoxDish.Text;

            int quantity = (int)numericUpDown1.Value;

            // Передаємо стан ресторану проксі
            proxy.IsRestaurantOpen = checkBox1.Checked;

            // Виклик методу через Proxy
            string result = proxy.MakeOrder(dish, quantity);

            MessageBox.Show(
                result,
                "Результат замовлення",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
