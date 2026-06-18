using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NotificationSystem.Application.Interfaces;

namespace NotificationSystem.Application.Services
{
    public class NotificationService
    {
        private readonly INotificationFactory _factory;

        public NotificationService(INotificationFactory factory)
        {
            _factory = factory;
        }

        public void Send(string type, string message)
        {
            var notification = _factory.Create(type);
            notification.Send(message);
        }
    }
}
