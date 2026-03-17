using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    public interface IOrderWriter
    {
        Order AddOrderForClient(int clientid, string description, decimal amount);
    }
}
