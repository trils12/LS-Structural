using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.SheetCopy;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public sealed class SheetCopyOptions
{
	[CompilerGenerated]
	private IReadOnlyList<ViewSheet> FGtg97pKCI = Array.Empty<ViewSheet>();

	[CompilerGenerated]
	private int gLAgx59tFw;

	[CompilerGenerated]
	private string jLhgmHwnQH = string.Empty;

	[CompilerGenerated]
	private string YNsgjmEuxG = string.Empty;

	[CompilerGenerated]
	private ElementId TXmgNqt2b5 = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ViewDuplicateOption? Jm5gcePHD9;

	[CompilerGenerated]
	private bool ebTgTxLYNB;

	[CompilerGenerated]
	private bool ppZg39ijdH;

	[CompilerGenerated]
	private bool jwmgZ3lJQb;

	[CompilerGenerated]
	private bool owdgPyj6cp;

	[CompilerGenerated]
	private bool m10gRjCupn;

	internal static object N03kA3hOFBaZeIvZcOws;

	public IReadOnlyList<ViewSheet> SourceSheets
	{
		[CompilerGenerated]
		get
		{
			return FGtg97pKCI;
		}
		[CompilerGenerated]
		set
		{
			FGtg97pKCI = value;
		}
	}

	public int CopyCount
	{
		[CompilerGenerated]
		get
		{
			return gLAgx59tFw;
		}
		[CompilerGenerated]
		set
		{
			gLAgx59tFw = value;
		}
	}

	public string NumberSuffix
	{
		[CompilerGenerated]
		get
		{
			return jLhgmHwnQH;
		}
		[CompilerGenerated]
		set
		{
			jLhgmHwnQH = value;
		}
	}

	public string NameSuffix
	{
		[CompilerGenerated]
		get
		{
			return YNsgjmEuxG;
		}
		[CompilerGenerated]
		set
		{
			YNsgjmEuxG = value;
		}
	}

	public ElementId TitleBlockTypeId
	{
		[CompilerGenerated]
		get
		{
			return TXmgNqt2b5;
		}
		[CompilerGenerated]
		set
		{
			TXmgNqt2b5 = value;
		}
	}

	public ViewDuplicateOption? ViewDuplicationMode
	{
		[CompilerGenerated]
		get
		{
			return Jm5gcePHD9;
		}
		[CompilerGenerated]
		set
		{
			Jm5gcePHD9 = value;
		}
	}

	public bool CopySchedules
	{
		[CompilerGenerated]
		get
		{
			return ebTgTxLYNB;
		}
		[CompilerGenerated]
		set
		{
			ebTgTxLYNB = value;
		}
	}

	public bool DuplicateSchedules
	{
		[CompilerGenerated]
		get
		{
			return ppZg39ijdH;
		}
		[CompilerGenerated]
		set
		{
			ppZg39ijdH = value;
		}
	}

	public bool CopyLegends
	{
		[CompilerGenerated]
		get
		{
			return jwmgZ3lJQb;
		}
		[CompilerGenerated]
		set
		{
			jwmgZ3lJQb = value;
		}
	}

	public bool DuplicateLegends
	{
		[CompilerGenerated]
		get
		{
			return owdgPyj6cp;
		}
		[CompilerGenerated]
		set
		{
			owdgPyj6cp = value;
		}
	}

	public bool CopyAnnotations
	{
		[CompilerGenerated]
		get
		{
			return m10gRjCupn;
		}
		[CompilerGenerated]
		set
		{
			m10gRjCupn = value;
		}
	}

	internal static bool fMd876hOYgeMVmksv7WB()
	{
		return N03kA3hOFBaZeIvZcOws == null;
	}
}
