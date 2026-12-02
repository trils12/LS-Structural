using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.ViewSheet.ViewArranger;

public class VirtualSheet
{
	[CompilerGenerated]
	private int e3PLsXj184O;

	[CompilerGenerated]
	private double MDMLs05Xv5L;

	[CompilerGenerated]
	private double bK7Ls2W1c6w;

	[CompilerGenerated]
	private List<VirtualViewportPlacement> BuQLsfgjiha = new List<VirtualViewportPlacement>();

	[CompilerGenerated]
	private List<VirtualSheetRow> NhLLsI3ASlO = new List<VirtualSheetRow>();

	[CompilerGenerated]
	private VirtualSheetRow ngULsyZ25wT;

	private static object FsRRglwX3nCCofEBOyxw;

	public int SheetIndex
	{
		[CompilerGenerated]
		get
		{
			return e3PLsXj184O;
		}
		[CompilerGenerated]
		set
		{
			e3PLsXj184O = value;
		}
	}

	public string SheetName => $"Sheet {SheetIndex}";

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return MDMLs05Xv5L;
		}
		[CompilerGenerated]
		set
		{
			MDMLs05Xv5L = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return bK7Ls2W1c6w;
		}
		[CompilerGenerated]
		set
		{
			bK7Ls2W1c6w = value;
		}
	}

	public List<VirtualViewportPlacement> Viewports
	{
		[CompilerGenerated]
		get
		{
			return BuQLsfgjiha;
		}
		[CompilerGenerated]
		set
		{
			BuQLsfgjiha = value;
		}
	}

	public List<VirtualSheetRow> Rows
	{
		[CompilerGenerated]
		get
		{
			return NhLLsI3ASlO;
		}
		[CompilerGenerated]
		set
		{
			NhLLsI3ASlO = value;
		}
	}

	public VirtualSheetRow CurrentRow
	{
		[CompilerGenerated]
		get
		{
			return ngULsyZ25wT;
		}
		[CompilerGenerated]
		set
		{
			ngULsyZ25wT = value;
		}
	}

	internal static bool K20ThfwXZbbtZ4h6BHOq()
	{
		return FsRRglwX3nCCofEBOyxw == null;
	}
}
