using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    public class NotificationService
    {
        private readonly IUserRepo _userRepo;
        private readonly IMessageSender _messageSender;
        public NotificationService(IUserRepo userRepo, IMessageSender messageSender)
        {
            _userRepo = userRepo;
            _messageSender = messageSender;
        }

        public void NotifyUser(int userId, string message)
        {
            var user = _userRepo.GetUserById(userId);
            if (user == null)
            {
                throw new ArgumentException("Нет такого пользователя");
            }
            string fullMessage = $"Уважаемый {user.Name}, {message}";
            _messageSender.SendMessage(user.Email, fullMessage);
        }
    }
}
