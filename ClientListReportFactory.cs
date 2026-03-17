using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    public class ClientListReportFactory : ReportGeneratorFactory
    {
        public override BaseReportGanerator CreateGenerator(IClientReader clientReader, IOrderReader orderReader)
        {
            return new ClientListReport(clientReader, orderReader);
        }
    }
}

