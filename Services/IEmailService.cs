namespace ProductManagement.API.Services
{
    public interface IEmailService
    {
        Task SendOtpEmailAsync(string email, string otp);
    }

    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;

        public EmailService(ILogger<EmailService> logger)
        {
            _logger = logger;
        }

        public async Task SendOtpEmailAsync(string email, string otp)
        {
            // Trong môi trường phát triển, chỉ log OTP ra console
            _logger.LogInformation($"OTP for {email}: {otp}");

            // Trong môi trường production, triển khai gửi email thực tế
            // Sử dụng SendGrid, MailKit, hoặc dịch vụ email khác
            await Task.CompletedTask;
        }
    }
}