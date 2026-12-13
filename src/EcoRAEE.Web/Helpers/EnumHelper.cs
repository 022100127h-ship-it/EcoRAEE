using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace EcoRAEE.Web.Helpers;

/// <summary>Utilidades para obtener el nombre legible (atributo Display) de un enum.</summary>
public static class EnumHelper
{
    public static string DisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        var display = member?.GetCustomAttribute<DisplayAttribute>();
        return display?.Name ?? value.ToString();
    }
}
