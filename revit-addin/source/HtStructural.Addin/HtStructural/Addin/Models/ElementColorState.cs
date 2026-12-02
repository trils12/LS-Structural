using System.Runtime.CompilerServices;
using System.Windows.Media;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Models;

public class ElementColorState
{
	[CompilerGenerated]
	private ElementId Lp7nKngg6Np;

	[CompilerGenerated]
	private Autodesk.Revit.DB.Color ITinKsvUVFX;

	[CompilerGenerated]
	private Autodesk.Revit.DB.Color OownKHYVkE3;

	[CompilerGenerated]
	private bool PyvnKUDcq1S;

	[CompilerGenerated]
	private bool xmtnKLQ5DeI;

	internal static object iDxtj8hpk2P3G0c6ggCF;

	public ElementId ElementId
	{
		[CompilerGenerated]
		get
		{
			return Lp7nKngg6Np;
		}
		[CompilerGenerated]
		set
		{
			Lp7nKngg6Np = value;
		}
	}

	public Autodesk.Revit.DB.Color PreviousColor
	{
		[CompilerGenerated]
		get
		{
			return ITinKsvUVFX;
		}
		[CompilerGenerated]
		set
		{
			ITinKsvUVFX = value;
		}
	}

	public Autodesk.Revit.DB.Color NewColor
	{
		[CompilerGenerated]
		get
		{
			return OownKHYVkE3;
		}
		[CompilerGenerated]
		set
		{
			OownKHYVkE3 = value;
		}
	}

	public bool HasPreviousColor
	{
		[CompilerGenerated]
		get
		{
			return PyvnKUDcq1S;
		}
		[CompilerGenerated]
		set
		{
			PyvnKUDcq1S = value;
		}
	}

	public bool HasNewColor
	{
		[CompilerGenerated]
		get
		{
			return xmtnKLQ5DeI;
		}
		[CompilerGenerated]
		set
		{
			xmtnKLQ5DeI = value;
		}
	}

	public System.Windows.Media.Color? PreviousMediaColor
	{
		get
		{
			if (HasPreviousColor)
			{
				return System.Windows.Media.Color.FromRgb(PreviousColor.Red, PreviousColor.Green, PreviousColor.Blue);
			}
			return null;
		}
	}

	public System.Windows.Media.Color? NewMediaColor
	{
		get
		{
			if (HasNewColor)
			{
				return System.Windows.Media.Color.FromRgb(NewColor.Red, NewColor.Green, NewColor.Blue);
			}
			return null;
		}
	}

	internal static bool bS45ofhpAWfvXCbr6sln()
	{
		return iDxtj8hpk2P3G0c6ggCF == null;
	}
}
