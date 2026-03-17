using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    class ClientListReport : BaseReportGanerator
    {

        public ClientListReport(IClientReader clientReader, IOrderReader orderReader) : 
            base(clientReader, orderReader) { }

        protected override void GenerateBody()  
        {
            Console.WriteLine("\n Список всех клиентов");
            var clients = _clientReader.GetAllClients();
            foreach (var client in clients)
            {
                Console.WriteLine(client);
            }
        }
    }
}
