using Abp.Configuration.Startup;
using Abp.Localization.Dictionaries;
using Abp.Localization.Dictionaries.Xml;
using Abp.Reflection.Extensions;

namespace studentBoilerplate.Localization
{
    public static class studentBoilerplateLocalizationConfigurer
    {
        public static void Configure(ILocalizationConfiguration localizationConfiguration)
        {
            localizationConfiguration.Sources.Add(
                new DictionaryBasedLocalizationSource(studentBoilerplateConsts.LocalizationSourceName,
                    new XmlEmbeddedFileLocalizationDictionaryProvider(
                        typeof(studentBoilerplateLocalizationConfigurer).GetAssembly(),
                        "studentBoilerplate.Localization.SourceFiles"
                    )
                )
            );
        }
    }
}
