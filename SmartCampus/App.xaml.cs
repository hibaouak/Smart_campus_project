using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace SmartCampus
{
    public partial class App : Application
    {
        // Dates et notes au format français dans toutes
        // les interfaces, quelle que soit la langue de Windows

        protected override void OnStartup(StartupEventArgs e)
        {
            CultureInfo francais =
                CultureInfo.GetCultureInfo("fr-FR");

            CultureInfo.CurrentCulture = francais;

            CultureInfo.DefaultThreadCurrentCulture = francais;

            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(
                    XmlLanguage.GetLanguage("fr-FR")));

            base.OnStartup(e);
        }
    }
}
