using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    public interface IOrderReader
    {
        IEnumerable<Order> GetAllOrders();

    }
}
