using System;
using Firebase;
using Firebase.Auth;

namespace FirebaseToolkit.Authentication
{
    public static class AuthErrors
    {
        public static bool IsPhoneSessionExpired(Exception exception) =>
            exception.GetBaseException() is FirebaseException firebase &&
            (AuthError)firebase.ErrorCode == AuthError.SessionExpired;

        public static string Describe(Exception exception)
        {
            var error = exception.GetBaseException();
            if (error is OperationCanceledException) return "Sign-in was canceled. Please try again.";
            if (error is FirebaseException firebase)
            {
                switch ((AuthError)firebase.ErrorCode)
                {
                    case AuthError.InvalidEmail: return "Enter a valid email address.";
                    case AuthError.WeakPassword: return "Choose a stronger password.";
                    case AuthError.EmailAlreadyInUse: return "That email already has an account. Sign in to continue.";
                    case AuthError.UserNotFound:
                    case AuthError.InvalidCredential:
                    case AuthError.WrongPassword: return "Check your sign-in details and try again.";
                    case AuthError.InvalidPhoneNumber: return "Enter a valid phone number with its country code.";
                    case AuthError.InvalidVerificationCode: return "Check the SMS code and try again.";
                    case AuthError.SessionExpired: return "The code expired. Request a new SMS code.";
                    case AuthError.NetworkRequestFailed: return "Check your connection and try again.";
                    case AuthError.TooManyRequests: return "Too many attempts. Wait a while and try again.";
                }
            }
            return "Authentication failed. Please try again.";
        }
    }
}
