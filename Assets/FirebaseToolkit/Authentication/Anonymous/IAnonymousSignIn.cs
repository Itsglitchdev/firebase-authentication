using System.Threading.Tasks;

namespace FirebaseToolkit.Authentication.Anonymous
{
    public interface IAnonymousSignIn
    {
        Task<string> SignInAsync();
    }
}
