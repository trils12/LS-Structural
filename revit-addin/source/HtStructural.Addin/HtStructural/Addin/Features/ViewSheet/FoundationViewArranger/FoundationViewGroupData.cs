using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

public class FoundationViewGroupData
{
	[CompilerGenerated]
	private string GqDUFRSrMDj;

	[CompilerGenerated]
	private List<ElementId> LTUUFJWvFvp = new List<ElementId>();

	[CompilerGenerated]
	private List<ElementId> mOZUFDI3msW = new List<ElementId>();

	[CompilerGenerated]
	private List<ElementId> XCdUFb4M1Bg = new List<ElementId>();

	[CompilerGenerated]
	private List<ElementId> GBGUFv5w99l = new List<ElementId>();

	internal static object d0xjrPw6JPwapXUEMh7a;

	public string CoreName
	{
		[CompilerGenerated]
		get
		{
			return GqDUFRSrMDj;
		}
		[CompilerGenerated]
		set
		{
			GqDUFRSrMDj = value;
		}
	}

	public List<ElementId> SectionViewIds
	{
		[CompilerGenerated]
		get
		{
			return LTUUFJWvFvp;
		}
		[CompilerGenerated]
		set
		{
			LTUUFJWvFvp = value;
		}
	}

	public List<ElementId> TopRebarViewIds
	{
		[CompilerGenerated]
		get
		{
			return mOZUFDI3msW;
		}
		[CompilerGenerated]
		set
		{
			mOZUFDI3msW = value;
		}
	}

	public List<ElementId> BottomRebarViewIds
	{
		[CompilerGenerated]
		get
		{
			return XCdUFb4M1Bg;
		}
		[CompilerGenerated]
		set
		{
			XCdUFb4M1Bg = value;
		}
	}

	public List<ElementId> OtherViewIds
	{
		[CompilerGenerated]
		get
		{
			return GBGUFv5w99l;
		}
		[CompilerGenerated]
		set
		{
			GBGUFv5w99l = value;
		}
	}

	internal static bool YxToUnw6DvqZ8gYXvEMe()
	{
		return d0xjrPw6JPwapXUEMh7a == null;
	}
}
