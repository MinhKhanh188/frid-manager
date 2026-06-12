using System.Threading.Tasks;

namespace MEFOBASE.Security.Recaptcha
{
    public interface IRecaptchaValidator
    {
        Task ValidateAsync(string captchaResponse);
    }
}