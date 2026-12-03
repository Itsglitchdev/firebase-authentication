using System.Threading.Tasks;

namespace FirebaseToolkit.Authentication.Email
{
    public interface IEmailSignIn
    {
        Task<EmailAuthResult> RegisterAsync(string email, string password, bool requireVerification);
        Task<EmailAuthResult> SignInAsync(string email, string password, bool requireVerification);
    }

    public readonly struct EmailAuthResult
    {
        public string Email { get; }
        public bool VerificationRequired { get; }

        public EmailAuthResult(string email, bool verificationRequired)
        {
            Email = email;
            VerificationRequired = verificationRequired;
        }
    }
}
