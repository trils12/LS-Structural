using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

public class StairNamedElementItem
{
	[CompilerGenerated]
	private string CmZHdycg0uy;

	[CompilerGenerated]
	private ElementId lASHdSTCQBt;

	private static object cRLMwAwcU7V1vOoBDZT5;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return CmZHdycg0uy;
		}
		[CompilerGenerated]
		set
		{
			CmZHdycg0uy = value;
		}
	}

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return lASHdSTCQBt;
		}
		[CompilerGenerated]
		set
		{
			lASHdSTCQBt = value;
		}
	}

	public override string ToString()
	{
		return Name;
	}

	internal static bool xUbW1jwcLNiEVPj5OtKY()
	{
		return cRLMwAwcU7V1vOoBDZT5 == null;
	}
}
