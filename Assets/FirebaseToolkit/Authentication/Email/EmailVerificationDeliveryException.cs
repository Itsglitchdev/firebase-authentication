using System;

namespace FirebaseToolkit.Authentication.Email
{
    // Account creation has already succeeded. The next attempt should sign in.
    public sealed class EmailVerificationDeliveryException : Exception
    {
        public EmailVerificationDeliveryException(Exception cause)
            : base("The verification email could not be sent.", cause)
        {
        }
    }
}
