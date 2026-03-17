using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    public abstract class ReportGeneratorFactory
    {
        public abstract BaseReportGanerator CreateGenerator(IClientReader clientReader, IOrderReader orderReader);
    }
}
