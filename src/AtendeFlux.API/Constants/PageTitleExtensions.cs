using System.ComponentModel;
using System.Reflection;

namespace AtendeFlux.API.Constants;

/// <summary>
/// Métodos de extensão para obter o texto de exibição de <see cref="PageTitle"/>.
/// </summary>
public static class PageTitleExtensions
{
    /// <summary>
    /// Retorna o texto de exibição do título (atributo [Description] ou nome do enum).
    /// </summary>
    public static string GetDisplayName(this PageTitle pageTitle)
    {
        var field = pageTitle.GetType().GetField(pageTitle.ToString());
        if (field?.GetCustomAttribute<DescriptionAttribute>() is { } attr)
            return attr.Description;
        return pageTitle.ToString();
    }
}
