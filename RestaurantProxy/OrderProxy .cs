using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantProxy
{
    public class OrderProxy : IOrder
    {
        private RestaurantOrder restaurantOrder = new RestaurantOrder();

        public bool IsRestaurantOpen { get; set; } = true;

        public string MakeOrder(string dish, int quantity)
        {
            if (string.IsNullOrWhiteSpace(dish))
            {
                return "Помилка: оберіть страву!";
            }

            if (quantity <= 0)
            {
                return "Помилка: кількість повинна бути більшою за 0!";
            }

            if (!IsRestaurantOpen)
            {
                return "Ресторан зачинений. Замовлення не приймаються!";
            }

            return restaurantOrder.MakeOrder(dish, quantity);
        }
    }
}
