using Mufin.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mufin.Domain.Entities
{
    public sealed class User : Entity<int>, IAuditable
    {
        private User()
        {
            // ef core için
        }
        public User(
            string firstName,
            string lastName,
            string email,
            string passwordHash)
        {
            if (firstName is null)
                throw new ArgumentException("İsim boş olamaz", nameof(firstName));

            if (lastName is null)
                throw new ArgumentException("Soyisim boş olamaz", nameof(lastName));

            if (email is null)
                throw new ArgumentException("E-posta boş olamaz", nameof(email));

            FirstName = firstName.Trim();
            lastName = lastName.Trim();
            Email= email.Trim();
            NormalizedEmail = email.Trim().ToUpperInvariant();
            PasswordHash = passwordHash;
            Role = UserRole.User;
        }

        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string NormalizedEmail { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public UserRole Role { get; private set; }
        public DateTimeOffset CreatedAtUtc { get; private set; }
        public DateTimeOffset? UpdatedAtUtc { get; private set; }
    }
}
