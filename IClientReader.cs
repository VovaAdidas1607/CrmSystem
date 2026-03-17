using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    public interface IClientReader
    {
        IEnumerable<Client> GetAllClients();

        IEnumerable<Client> FindClients(IClientSearchStrategy strategy);
    }
}
