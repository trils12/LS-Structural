using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Floor.Shaft;

public class SymbolicLineStyleOption
{
	[CompilerGenerated]
	private readonly string kpPH9P6Cf8d;

	[CompilerGenerated]
	private readonly Category mH5H9RUDNc0;

	private static object sdkF8fwmvH7lIgP3A4AQ;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return kpPH9P6Cf8d;
		}
	}

	public Category Category
	{
		[CompilerGenerated]
		get
		{
			return mH5H9RUDNc0;
		}
	}

	public SymbolicLineStyleOption(string string_1, Category category_1)
	{
		kpPH9P6Cf8d = string_1;
		mH5H9RUDNc0 = category_1;
	}

	public override string ToString()
	{
		return Name;
	}

	internal static bool NEosSfwmB8R91UMQcXp0()
	{
		return sdkF8fwmvH7lIgP3A4AQ == null;
	}
}
