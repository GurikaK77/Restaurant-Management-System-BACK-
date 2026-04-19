using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Restaurant_Reservation_System.Dal.Repositories
{
    public interface IPasswordHasher
    {
        Task<string> HashPassword(string password);
        Task<bool> VerifyPassword(string password, string hashedPassword);
    }

    public class PasswordHasher : IPasswordHasher
    {
        public async Task<string> HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentNullException("Password Can't be Null or Empty");

            using (var sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        public async Task<bool> VerifyPassword(string password, string hashedPassword)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentNullException("Password Can't be Null or Empty");
            if (string.IsNullOrWhiteSpace(hashedPassword))
                throw new ArgumentNullException("Password Can't be Null or Empty");

            var hashedInputPassword = await HashPassword(password);
            return hashedInputPassword == hashedPassword;
        }
    }

    // ეს კოდი ქმნის PasswordHasher კლასს, რომელიც გამოიყენება პაროლების უსაფრთხოდ დასამუშავებლად.
    // HashPassword მეთოდი იღებს პაროლს და SHA256 ალგორითმით აკოდირებს (hash) მას.
    // VerifyPassword მეთოდი ამოწმებს, ემთხვევა თუ არა შეყვანილი პაროლი უკვე შენახულ ჰეშირებულ პაროლს.
    // გამოიყენება ავტორიზაციისას, რათა პაროლები არ შეინახოს ჩვეულებრივი ტექსტის სახით.
}
