using System;
using System.Windows.Markup;

namespace HtStructural.Addin.Unsorted;

public class EnumValuesExtension : MarkupExtension
{
	private Type CdVmMFdUu88;

	internal static object sk7YMJ6Ra2bitpMMEWXJ;

	public EnumValuesExtension(Type type_1)
	{
		CdVmMFdUu88 = type_1;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return Enum.GetValues(CdVmMFdUu88);
	}

	internal static bool KGmWxC6RKjG17dPgeyW3()
	{
		return sk7YMJ6Ra2bitpMMEWXJ == null;
	}
}
