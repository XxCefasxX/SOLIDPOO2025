using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLIDyPatrones.Mal
{
    public class EmailService
    {
        public void SendEmail(string message) { /* ... */ }
    }

    public class Notification
    {
        private EmailService _emailService = new EmailService(); // Acoplamiento fuerte

        public void SendNotification(string message)
        {
            _emailService.SendEmail(message);
        }
    }
}
