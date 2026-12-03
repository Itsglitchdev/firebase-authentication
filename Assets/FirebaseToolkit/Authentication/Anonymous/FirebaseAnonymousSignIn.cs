using System.Threading.Tasks;
using Firebase.Auth;
using FirebaseToolkit.Core;

namespace FirebaseToolkit.Authentication.Anonymous
{
    public sealed class FirebaseAnonymousSignIn : IAnonymousSignIn
    {
        public async Task<string> SignInAsync()
        {
            await FirebaseInitializer.EnsureReadyAsync();
            var result = await FirebaseAuth.DefaultInstance.SignInAnonymouslyAsync();
            return result.User.UserId;
        }
    }
}
