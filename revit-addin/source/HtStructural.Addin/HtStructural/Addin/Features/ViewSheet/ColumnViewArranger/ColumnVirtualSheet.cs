using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

public class ColumnVirtualSheet
{
	[CompilerGenerated]
	private int JhCUt55cj61;

	[CompilerGenerated]
	private double phiUtu0ATD1;

	[CompilerGenerated]
	private double sCgUt1MXZSU;

	[CompilerGenerated]
	private List<ColumnViewportLayout> m0GUt7lDQ28 = new List<ColumnViewportLayout>();

	[CompilerGenerated]
	private List<ColumnSheetRow> aa9UtOAyBJ5 = new List<ColumnSheetRow>();

	[CompilerGenerated]
	private ColumnSheetRow HBqUtqIthiE;

	private static object kuCXEGwr2JRX74BHWLjb;

	public int SheetIndex
	{
		[CompilerGenerated]
		get
		{
			return JhCUt55cj61;
		}
		[CompilerGenerated]
		set
		{
			JhCUt55cj61 = value;
		}
	}

	public string SheetName => $"Sheet {SheetIndex}";

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return phiUtu0ATD1;
		}
		[CompilerGenerated]
		set
		{
			phiUtu0ATD1 = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return sCgUt1MXZSU;
		}
		[CompilerGenerated]
		set
		{
			sCgUt1MXZSU = value;
		}
	}

	public List<ColumnViewportLayout> Viewports
	{
		[CompilerGenerated]
		get
		{
			return m0GUt7lDQ28;
		}
		[CompilerGenerated]
		set
		{
			m0GUt7lDQ28 = value;
		}
	}

	public List<ColumnSheetRow> Rows
	{
		[CompilerGenerated]
		get
		{
			return aa9UtOAyBJ5;
		}
		[CompilerGenerated]
		set
		{
			aa9UtOAyBJ5 = value;
		}
	}

	public ColumnSheetRow CurrentRow
	{
		[CompilerGenerated]
		get
		{
			return HBqUtqIthiE;
		}
		[CompilerGenerated]
		set
		{
			HBqUtqIthiE = value;
		}
	}

	internal static bool M4R62kwrfNQuOqMeJigQ()
	{
		return kuCXEGwr2JRX74BHWLjb == null;
	}
}
