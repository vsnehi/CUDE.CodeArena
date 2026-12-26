using System;
using System.Collections.Generic;
using System.Text;

namespace CUDE.Domain.Entities
{
    public sealed class User
    {
        public Guid Id { get; private set; }
        public string UserName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string DisplayName { get; private set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; private set; }
        public bool IsActive { get; private set; }
        // Required by Entity Framework Core
        private User()
        {
        }
        public User(
            string userName,
            string email,
            string displayName)
        {
            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("Username is required.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(displayName))
                throw new ArgumentException("Display name is required.");

            Id = Guid.NewGuid();
            UserName = userName.Trim();
            Email = email.Trim().ToLowerInvariant();
            DisplayName = displayName.Trim();
            CreatedAt = DateTimeOffset.UtcNow;
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void Activate()
        {
            IsActive = true;
        }
    }
}
