using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail;

public class ElementDisplayItem<T>
{
	[CompilerGenerated]
	private readonly string aYenTgheUnZ;

	[CompilerGenerated]
	private readonly T DPMnTaPXXQO;

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return aYenTgheUnZ;
		}
	}

	public T Element
	{
		[CompilerGenerated]
		get
		{
			return DPMnTaPXXQO;
		}
	}

	public ElementDisplayItem(string string_0, T gparam_1)
	{
		aYenTgheUnZ = string_0 ?? throw new ArgumentNullException("displayName");
		if (gparam_1 == null)
		{
			throw new ArgumentNullException("element");
		}
		DPMnTaPXXQO = gparam_1;
	}

	public override string ToString()
	{
		return DisplayName;
	}
}
