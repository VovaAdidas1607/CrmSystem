using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    public interface IClientSearchStrategy
    {
        public bool isMatch(Client Client);
    }
}
