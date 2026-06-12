using System.Reflection;
using Abp.Configuration.Startup;
using Abp.Localization.Dictionaries;
using Abp.Localization.Dictionaries.Xml;
using Abp.Reflection.Extensions;

namespace MEFOBASE.Localization
{
    public static class MEFOBASELocalizationConfigurer
    {
        public static void Configure(ILocalizationConfiguration localizationConfiguration)
        {
            localizationConfiguration.Sources.Add(
                new DictionaryBasedLocalizationSource(
                    "MEFOBASE",
                    new XmlEmbeddedFileLocalizationDictionaryProvider(
                        typeof(MEFOBASELocalizationConfigurer).GetAssembly(),
                        "MEFOBASE.Localization.MEFOBASE"
                    )
                )
            );
        }
    }
}