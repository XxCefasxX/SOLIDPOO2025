using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLIDyPatrones.Bien
{
    public interface IMessageService
    {
        void SendMessage(string message);
    }

    public class EmailService : IMessageService
    {
        public void SendMessage(string message) { /* ... */ }
    }

    public class SmsService : IMessageService
    {
        public void SendMessage(string message) { /* ... */ }
    }

    public class Notification
    {
        private readonly IMessageService _messageService;

        // Inyección de dependencia
        public Notification(IMessageService messageService)
        {
            _messageService = messageService;
        }

        public void SendNotification(string message)
        {
            _messageService.SendMessage(message);
        }
    }
    class DemoD
    {
        void demo()
        {
            // Uso:
            var emailNotification = new Notification(new EmailService());
            var smsNotification = new Notification(new SmsService());
        }
    }

}
