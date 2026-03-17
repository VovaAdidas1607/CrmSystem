using ConsoleApp3;
using System;
using System.Collections.Generic;
using System.Text;
using static crm.Program;

namespace crm
{
     class ClientRepository: BaseRepository<Client>, IClientRepository
    {
        public ClientRepository(IStorage<Client> storage) : base(storage) { }
        public override Client GetById(int id)
        {
            return _items.FirstOrDefault(c => c.Id == id);
        }     
    }
}
