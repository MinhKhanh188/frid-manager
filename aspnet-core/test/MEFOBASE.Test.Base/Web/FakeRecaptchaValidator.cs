using System.Threading.Tasks;
using MEFOBASE.Security.Recaptcha;

namespace MEFOBASE.Test.Base.Web
{
    public class FakeRecaptchaValidator : IRecaptchaValidator
    {
        public Task ValidateAsync(string captchaResponse)
        {
            return Task.CompletedTask;
        }
    }
}
