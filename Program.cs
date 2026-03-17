using crm;
using Microsoft.VisualBasic;
using System.Security.Cryptography.X509Certificates;

namespace crm
{
    public class Program
    {

        public static void Main(String[] args)
        {
            var crmService = CrmService.Instance;
            
            var notifier = new Notifier();
            var ui = new ConsoleUI(crmService, crmService, crmService, crmService);

            ui.Run();
            crmService.ClientAdded += notifier.OnClientAdded;

           
    }
       
    }
    public record Client(int Id, string Name, string Email, DateTime CreatedAt) : IEntity;
    public record Order(int Id, int ClientId, string Description, decimal Amount, DateOnly DueDate) : IEntity;

}

