using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    class ConsoleUI
    {
        private readonly IClientReader _clientReader;
        private readonly IOrderReader _orderReader;
        private readonly IOrderWriter _orderWriter;
        private readonly IClientWriter _clientWriter;


        public ConsoleUI(IClientReader clientReader, IOrderReader orderReader, IOrderWriter orderWriter, IClientWriter clientWriter)
        {
           _clientReader = clientReader;
            _orderReader = orderReader;
            _orderWriter = orderWriter;
            _clientWriter = clientWriter;
        }


        public void Run()
        {
            var facade = new CrmFacade(_clientWriter, _orderWriter);
            facade.RegisterNewClientWithFirstOrder("text", "sigmo@gmail.com", "text", 1);

            var builder = new SalesReportBuilder(_clientReader, _orderReader);
            var director = new ReportDirector();

           
            builder.Reset();
            builder.BuildOrderSection();
            builder.ClientSection();
            builder.BuildSumary();
            builder.GetResult().DisplayReport();
            


        }
    }
}
