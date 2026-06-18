using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NotificationSystem.Domain.Interfaces;

namespace NotificationSystem.Infrastructure.Notifications
{
    public class PushNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"[PUSH] {message}");
        }
    }
}
