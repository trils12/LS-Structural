using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public sealed class DraftingExportResult
{
	[CompilerGenerated]
	private readonly List<ViewDrafting> STysccFsxYH = new List<ViewDrafting>();

	[CompilerGenerated]
	private readonly List<ViewSheet> M5YscTRN8Fm = new List<ViewSheet>();

	[CompilerGenerated]
	private readonly List<string> srfsc3N3Ue8 = new List<string>();

	[CompilerGenerated]
	private readonly List<string> Sh6scZ0pgMM = new List<string>();

	[CompilerGenerated]
	private int IKVscPKobdX;

	[CompilerGenerated]
	private View FZMscRAx7jb;

	private static object x8K8cnwiv6cTlVQ0BZDZ;

	public List<ViewDrafting> Views
	{
		[CompilerGenerated]
		get
		{
			return STysccFsxYH;
		}
	}

	public List<ViewSheet> Sheets
	{
		[CompilerGenerated]
		get
		{
			return M5YscTRN8Fm;
		}
	}

	public List<string> ReportLines
	{
		[CompilerGenerated]
		get
		{
			return srfsc3N3Ue8;
		}
	}

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return Sh6scZ0pgMM;
		}
	}

	public int TotalElements
	{
		[CompilerGenerated]
		get
		{
			return IKVscPKobdX;
		}
		[CompilerGenerated]
		set
		{
			IKVscPKobdX = value;
		}
	}

	public View FirstActiveView
	{
		[CompilerGenerated]
		get
		{
			return FZMscRAx7jb;
		}
		[CompilerGenerated]
		set
		{
			FZMscRAx7jb = value;
		}
	}

	internal static bool KLc52PwiB1VSUpmesyWJ()
	{
		return x8K8cnwiv6cTlVQ0BZDZ == null;
	}
}
