using ConsoleApp3;
using System;
using System.Collections.Generic;
using System.Text;
using static crm.Program;

namespace crm
{
    class OrderRepository: BaseRepository<Order>, IOrderRepository
    {
        public OrderRepository(IStorage<Order> storage) : base(storage) { }
        public override Order GetById(int id)
        {
            return _items.FirstOrDefault(o => o.Id == id);
        }
    }
}
