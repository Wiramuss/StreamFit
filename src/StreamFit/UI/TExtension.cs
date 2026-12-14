using System;
using System.Windows.Markup;
using StreamFit.Core;

namespace StreamFit.UI;

/// <summary>XAML localisation: Text="{ui:T Status.Title}".</summary>
[MarkupExtensionReturnType(typeof(string))]
public sealed class TExtension : MarkupExtension
{
    public string Key { get; set; }
    public TExtension(string key) { Key = key; }
    public override object ProvideValue(IServiceProvider serviceProvider) => Loc.Get(Key);
}
