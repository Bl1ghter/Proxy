using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantProxy
{
    public interface IOrder
    {
        string MakeOrder(string dish, int quantity);
    }
}