using Microsoft.AspNetCore.Antiforgery;

namespace MEFOBASE.Web.Controllers
{
    public class AntiForgeryController : MEFOBASEControllerBase
    {
        private readonly IAntiforgery _antiforgery;

        public AntiForgeryController(IAntiforgery antiforgery)
        {
            _antiforgery = antiforgery;
        }

        public void GetToken()
        {
            _antiforgery.SetCookieTokenAndHeader(HttpContext);
        }
    }
}
