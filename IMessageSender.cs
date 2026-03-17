using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    public interface IMessageSender
    {
        public void SendMessage(string recipient, string message);
    }
}
