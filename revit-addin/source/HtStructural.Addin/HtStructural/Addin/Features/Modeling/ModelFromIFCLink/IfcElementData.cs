using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.ModelFromIFCLink;

public abstract class IfcElementData
{
	[CompilerGenerated]
	private Element XAylB547ASc;

	[CompilerGenerated]
	private string gPklBuP2kkW;

	[CompilerGenerated]
	private string tvslB18F7sE;

	[CompilerGenerated]
	private string OKLlB7avZEr;

	private static object nf9f7rQwORQNIXJMF3Bg;

	public Element Element
	{
		[CompilerGenerated]
		get
		{
			return XAylB547ASc;
		}
		[CompilerGenerated]
		set
		{
			XAylB547ASc = value;
		}
	}

	public string Guid
	{
		[CompilerGenerated]
		get
		{
			return gPklBuP2kkW;
		}
		[CompilerGenerated]
		set
		{
			gPklBuP2kkW = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return tvslB18F7sE;
		}
		[CompilerGenerated]
		set
		{
			tvslB18F7sE = value;
		}
	}

	public string SpatialContainer
	{
		[CompilerGenerated]
		get
		{
			return OKLlB7avZEr;
		}
		[CompilerGenerated]
		set
		{
			OKLlB7avZEr = value;
		}
	}

	internal static bool mGsH7RQwqfc4iOlNwLVc()
	{
		return nf9f7rQwORQNIXJMF3Bg == null;
	}
}
