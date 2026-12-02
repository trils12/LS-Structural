using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Services.DraftingExport;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public sealed class ShopDrawingContext
{
	[CompilerGenerated]
	private Document ejhsNpKC8mA;

	[CompilerGenerated]
	private UIDocument AXQsNtPMVVj;

	[CompilerGenerated]
	private string vo4sNzvEw1M = "";

	[CompilerGenerated]
	private string lylscVsQOxW = "";

	[CompilerGenerated]
	private ShopDomainSyncState G9TscnkRptJ;

	[CompilerGenerated]
	private double nX0scs0839e = 25.0;

	[CompilerGenerated]
	private double JhrscHQ794r = 390.0;

	[CompilerGenerated]
	private double fB0scUO3Pmf = 277.0;

	[CompilerGenerated]
	private double b0iscLQc1j4 = 20.0;

	[CompilerGenerated]
	private double WNjscCE568R = 10.0;

	[CompilerGenerated]
	private ElementId zfMsci1sefR = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId QyFsceDV4aK = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ViewSheet C33sclmmJXl;

	[CompilerGenerated]
	private Func<string, string> rvcscM0j1XC;

	[CompilerGenerated]
	private Func<string, string> Yt3sc9y06Sr;

	[CompilerGenerated]
	private Func<string, string> O3xscxkxM1W;

	[CompilerGenerated]
	private bool B4AscmeR0Hg = true;

	internal static object Bp91SVwiJedIab2n8m0f;

	public Document Doc
	{
		[CompilerGenerated]
		get
		{
			return ejhsNpKC8mA;
		}
		[CompilerGenerated]
		set
		{
			ejhsNpKC8mA = value;
		}
	}

	public UIDocument UiDoc
	{
		[CompilerGenerated]
		get
		{
			return AXQsNtPMVVj;
		}
		[CompilerGenerated]
		set
		{
			AXQsNtPMVVj = value;
		}
	}

	public string Domain
	{
		[CompilerGenerated]
		get
		{
			return vo4sNzvEw1M;
		}
		[CompilerGenerated]
		set
		{
			vo4sNzvEw1M = value;
		}
	}

	public string ConfigFolderPath
	{
		[CompilerGenerated]
		get
		{
			return lylscVsQOxW;
		}
		[CompilerGenerated]
		set
		{
			lylscVsQOxW = value;
		}
	}

	public ShopDomainSyncState SyncState
	{
		[CompilerGenerated]
		get
		{
			return G9TscnkRptJ;
		}
		[CompilerGenerated]
		set
		{
			G9TscnkRptJ = value;
		}
	}

	public double FrameScale
	{
		[CompilerGenerated]
		get
		{
			return nX0scs0839e;
		}
		[CompilerGenerated]
		set
		{
			nX0scs0839e = value;
		}
	}

	public double PaperInnerWidthMm
	{
		[CompilerGenerated]
		get
		{
			return JhrscHQ794r;
		}
		[CompilerGenerated]
		set
		{
			JhrscHQ794r = value;
		}
	}

	public double PaperInnerHeightMm
	{
		[CompilerGenerated]
		get
		{
			return fB0scUO3Pmf;
		}
		[CompilerGenerated]
		set
		{
			fB0scUO3Pmf = value;
		}
	}

	public double PaperPadLeftMm
	{
		[CompilerGenerated]
		get
		{
			return b0iscLQc1j4;
		}
		[CompilerGenerated]
		set
		{
			b0iscLQc1j4 = value;
		}
	}

	public double PaperPadBottomMm
	{
		[CompilerGenerated]
		get
		{
			return WNjscCE568R;
		}
		[CompilerGenerated]
		set
		{
			WNjscCE568R = value;
		}
	}

	public ElementId TitleBlockSymbolId
	{
		[CompilerGenerated]
		get
		{
			return zfMsci1sefR;
		}
		[CompilerGenerated]
		set
		{
			zfMsci1sefR = value;
		}
	}

	public ElementId ViewTemplateId
	{
		[CompilerGenerated]
		get
		{
			return QyFsceDV4aK;
		}
		[CompilerGenerated]
		set
		{
			QyFsceDV4aK = value;
		}
	}

	public ViewSheet PreferSheetForCombined
	{
		[CompilerGenerated]
		get
		{
			return C33sclmmJXl;
		}
		[CompilerGenerated]
		set
		{
			C33sclmmJXl = value;
		}
	}

	public Func<string, string> ResolveComponentKey
	{
		[CompilerGenerated]
		get
		{
			return rvcscM0j1XC;
		}
		[CompilerGenerated]
		set
		{
			rvcscM0j1XC = value;
		}
	}

	public Func<string, string> ResolveComponentMark
	{
		[CompilerGenerated]
		get
		{
			return Yt3sc9y06Sr;
		}
		[CompilerGenerated]
		set
		{
			Yt3sc9y06Sr = value;
		}
	}

	public Func<string, string> ResolveComponentPreferredSheetUniqueId
	{
		[CompilerGenerated]
		get
		{
			return O3xscxkxM1W;
		}
		[CompilerGenerated]
		set
		{
			O3xscxkxM1W = value;
		}
	}

	public bool OpenResultView
	{
		[CompilerGenerated]
		get
		{
			return B4AscmeR0Hg;
		}
		[CompilerGenerated]
		set
		{
			B4AscmeR0Hg = value;
		}
	}

	internal static bool xGuFB5wiDIRrSq4Aw4Pp()
	{
		return Bp91SVwiJedIab2n8m0f == null;
	}
}
