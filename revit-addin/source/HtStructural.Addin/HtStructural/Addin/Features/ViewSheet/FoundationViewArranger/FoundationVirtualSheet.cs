using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

public class FoundationVirtualSheet
{
	[CompilerGenerated]
	private int pBgUFkaJLPh;

	[CompilerGenerated]
	private double m31UFAk8TxD;

	[CompilerGenerated]
	private double zgIUFFcNFjQ;

	[CompilerGenerated]
	private List<FoundationViewportLayout> cUkUFY4FFdZ = new List<FoundationViewportLayout>();

	[CompilerGenerated]
	private List<FoundationSheetRowGroup> SdSUFd23qjv = new List<FoundationSheetRowGroup>();

	[CompilerGenerated]
	private FoundationSheetRowGroup YPMUFpNwBkY;

	private static object gJ3LLdw6IRrjPe7hUuj6;

	public int SheetIndex
	{
		[CompilerGenerated]
		get
		{
			return pBgUFkaJLPh;
		}
		[CompilerGenerated]
		set
		{
			pBgUFkaJLPh = value;
		}
	}

	public string SheetName => $"Sheet {SheetIndex}";

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return m31UFAk8TxD;
		}
		[CompilerGenerated]
		set
		{
			m31UFAk8TxD = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return zgIUFFcNFjQ;
		}
		[CompilerGenerated]
		set
		{
			zgIUFFcNFjQ = value;
		}
	}

	public List<FoundationViewportLayout> Viewports
	{
		[CompilerGenerated]
		get
		{
			return cUkUFY4FFdZ;
		}
		[CompilerGenerated]
		set
		{
			cUkUFY4FFdZ = value;
		}
	}

	public List<FoundationSheetRowGroup> RowGroups
	{
		[CompilerGenerated]
		get
		{
			return SdSUFd23qjv;
		}
		[CompilerGenerated]
		set
		{
			SdSUFd23qjv = value;
		}
	}

	public FoundationSheetRowGroup CurrentRowGroup
	{
		[CompilerGenerated]
		get
		{
			return YPMUFpNwBkY;
		}
		[CompilerGenerated]
		set
		{
			YPMUFpNwBkY = value;
		}
	}

	internal static bool QJulTZw6yJs17fhlqXVx()
	{
		return gJ3LLdw6IRrjPe7hUuj6 == null;
	}
}
