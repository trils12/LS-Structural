using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public sealed class StairRailingOption
{
	[CompilerGenerated]
	private NativeStairRailingMode zl8TnBIKXVw;

	[CompilerGenerated]
	private ElementId gTeTnGLv988 = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string EfuTnhs43iT = string.Empty;

	private static object TWsQGtriiJ5eMjS6L8fj;

	public NativeStairRailingMode Mode
	{
		[CompilerGenerated]
		get
		{
			return zl8TnBIKXVw;
		}
		[CompilerGenerated]
		set
		{
			zl8TnBIKXVw = value;
		}
	}

	public ElementId TypeId
	{
		[CompilerGenerated]
		get
		{
			return gTeTnGLv988;
		}
		[CompilerGenerated]
		set
		{
			gTeTnGLv988 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return EfuTnhs43iT;
		}
		[CompilerGenerated]
		set
		{
			EfuTnhs43iT = value;
		}
	}

	public override string ToString()
	{
		return Name ?? string.Empty;
	}

	internal static bool eXahHOrieLXwmFfb7cYE()
	{
		return TWsQGtriiJ5eMjS6L8fj == null;
	}
}
