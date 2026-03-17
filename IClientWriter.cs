using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    public interface IClientWriter
    {
        Client AddClient(string name, string email);

    }
}
