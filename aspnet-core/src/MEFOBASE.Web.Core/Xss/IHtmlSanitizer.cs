using Abp.Dependency;

namespace MEFOBASE.Web.Xss
{
    public interface IHtmlSanitizer : ITransientDependency
    {
        string Sanitize(string html);
    }
}