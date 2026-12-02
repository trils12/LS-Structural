using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Views;

public sealed class MemberSelectedEventArgs : EventArgs
{
	[CompilerGenerated]
	private readonly string gU1MOnSqdVn;

	private static object SAjL6fQaVhobyStRiUVW;

	public string MemberId
	{
		[CompilerGenerated]
		get
		{
			return gU1MOnSqdVn;
		}
	}

	public MemberSelectedEventArgs(string string_1)
	{
		gU1MOnSqdVn = string_1;
	}

	internal static bool GIKDquQanpk7N1segCsA()
	{
		return SAjL6fQaVhobyStRiUVW == null;
	}
}
