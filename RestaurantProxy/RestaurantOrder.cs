using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantProxy
{
    public class RestaurantOrder : IOrder
    {
        public string MakeOrder(string dish, int quantity)
        {
            return $"Замовлення успішно прийнято!\n\n" + $"Страва: {dish}\n" + $"Кількість: {quantity}\n" + $"Час прийняття: {DateTime.Now}";
        }
    }
}
