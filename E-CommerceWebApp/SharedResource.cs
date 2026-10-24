using Microsoft.Extensions.Localization;

// The assembly is named "E-CommerceWebApp" but the namespace is "E_CommerceWebApp";
// tell the localizer which one resource names are built from.
[assembly: RootNamespace("E_CommerceWebApp")]

namespace E_CommerceWebApp
{
    // Marker type for the shared UI strings in Resources/SharedResource.*.resx.
    // Keys are the English text; English falls back to the key itself.
    public class SharedResource
    {
    }
}
