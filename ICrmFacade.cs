using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    public interface ICrmFacade
    {
        void RegisterNewClientWithFirstOrder(
            string clientName,
            string clientEmail,
            string orderDescription,
            decimal orderAmount);
    }
}
