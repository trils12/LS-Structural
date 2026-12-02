using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public class CircularColumnSheetOptions
{
	[CompilerGenerated]
	private bool oMHC0SE3BLW;

	[CompilerGenerated]
	private ElementId rDIC0Wel7qE = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId TaiC08heawn = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId Q73C05wvyNS = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string jJmC0uGUneJ = "KC-CT-";

	[CompilerGenerated]
	private bool orsC01T8T5M = true;

	[CompilerGenerated]
	private string En2C07onrCv = "";

	internal static object sMdFwtwAU0mpIt5tTkZI;

	public bool CreateSheet
	{
		[CompilerGenerated]
		get
		{
			return oMHC0SE3BLW;
		}
		[CompilerGenerated]
		set
		{
			oMHC0SE3BLW = value;
		}
	}

	public ElementId TitleBlockSymbolId
	{
		[CompilerGenerated]
		get
		{
			return rDIC0Wel7qE;
		}
		[CompilerGenerated]
		set
		{
			rDIC0Wel7qE = value;
		}
	}

	public ElementId PreferSheetId
	{
		[CompilerGenerated]
		get
		{
			return TaiC08heawn;
		}
		[CompilerGenerated]
		set
		{
			TaiC08heawn = value;
		}
	}

	public ElementId ViewTemplateId
	{
		[CompilerGenerated]
		get
		{
			return Q73C05wvyNS;
		}
		[CompilerGenerated]
		set
		{
			Q73C05wvyNS = value;
		}
	}

	public string SheetNumberPrefix
	{
		[CompilerGenerated]
		get
		{
			return jJmC0uGUneJ;
		}
		[CompilerGenerated]
		set
		{
			jJmC0uGUneJ = value;
		}
	}

	public bool OpenCreatedView
	{
		[CompilerGenerated]
		get
		{
			return orsC01T8T5M;
		}
		[CompilerGenerated]
		set
		{
			orsC01T8T5M = value;
		}
	}

	public string ConfigFolderPath
	{
		[CompilerGenerated]
		get
		{
			return En2C07onrCv;
		}
		[CompilerGenerated]
		set
		{
			En2C07onrCv = value;
		}
	}

	internal static bool IHL9SPwALRQd8urukUDk()
	{
		return sMdFwtwAU0mpIt5tTkZI == null;
	}
}
