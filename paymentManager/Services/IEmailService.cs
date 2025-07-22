namespace paymentManager.Services
{
    public interface IEmailService
    {
        Task SendSetPasswordEmail(string recipientEmail, string setPasswordLink);
    }

    // Basic placeholder implementation
    public class ConsoleEmailService : IEmailService
    {
        public Task SendSetPasswordEmail(string recipientEmail, string setPasswordLink)
        {
            Console.WriteLine($"--- EMAIL SIMULATION ---");
            Console.WriteLine($"To: {recipientEmail}");
            Console.WriteLine($"Subject: Set Your Password for Tea Factory Management System");
            Console.WriteLine($"Body: Please click the following link to set your password: {setPasswordLink}");
            Console.WriteLine($"------------------------");
            return Task.CompletedTask;
        }
    }
}


