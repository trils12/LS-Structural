using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangExportOptions
{
	[CompilerGenerated]
	private bool a9Yin7sZAYQ;

	[CompilerGenerated]
	private ElementId vJainOGkFXG = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId lAxinqcjALa = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId W2eingOtPB2 = ElementId.InvalidElementId;

	[CompilerGenerated]
	private bool PhIinaXwYQ4 = true;

	[CompilerGenerated]
	private string K1winKOdOeM = "KC-MB-";

	[CompilerGenerated]
	private string nfAinEYuHNI = string.Empty;

	private static object nWTT8RwtxYtpuZuPDxSc;

	public bool CreateSheet
	{
		[CompilerGenerated]
		get
		{
			return a9Yin7sZAYQ;
		}
		[CompilerGenerated]
		set
		{
			a9Yin7sZAYQ = value;
		}
	}

	public ElementId TitleBlockSymbolId
	{
		[CompilerGenerated]
		get
		{
			return vJainOGkFXG;
		}
		[CompilerGenerated]
		set
		{
			vJainOGkFXG = value;
		}
	}

	public ElementId PreferSheetId
	{
		[CompilerGenerated]
		get
		{
			return lAxinqcjALa;
		}
		[CompilerGenerated]
		set
		{
			lAxinqcjALa = value;
		}
	}

	public ElementId ViewTemplateId
	{
		[CompilerGenerated]
		get
		{
			return W2eingOtPB2;
		}
		[CompilerGenerated]
		set
		{
			W2eingOtPB2 = value;
		}
	}

	public bool OpenCreatedView
	{
		[CompilerGenerated]
		get
		{
			return PhIinaXwYQ4;
		}
		[CompilerGenerated]
		set
		{
			PhIinaXwYQ4 = value;
		}
	}

	public string SheetNumberPrefix
	{
		[CompilerGenerated]
		get
		{
			return K1winKOdOeM;
		}
		[CompilerGenerated]
		set
		{
			K1winKOdOeM = value;
		}
	}

	public string ConfigFolderPath
	{
		[CompilerGenerated]
		get
		{
			return nfAinEYuHNI;
		}
		[CompilerGenerated]
		set
		{
			nfAinEYuHNI = value;
		}
	}

	internal static bool FFuWo7wtmZokTCwMmipa()
	{
		return nWTT8RwtxYtpuZuPDxSc == null;
	}
}
