using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NotificationSystem.Domain.Interfaces;

namespace NotificationSystem.Application.Interfaces
{
    public interface INotificationFactory
    {
        INotification Create(string type);
    }
}
