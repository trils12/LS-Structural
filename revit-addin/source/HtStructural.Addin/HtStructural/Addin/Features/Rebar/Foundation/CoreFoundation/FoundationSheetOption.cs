using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationSheetOption
{
	[CompilerGenerated]
	private ElementId DepnWivNyjS = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string McsnWeuKd2B = "";

	[CompilerGenerated]
	private string lYknWl0IQXr = "";

	[CompilerGenerated]
	private bool oBtnWMZud3Z;

	private static object t8ABWMhY61BKTMweglnA;

	public ElementId SheetId
	{
		[CompilerGenerated]
		get
		{
			return DepnWivNyjS;
		}
		[CompilerGenerated]
		set
		{
			DepnWivNyjS = value;
		}
	}

	public string SheetNumber
	{
		[CompilerGenerated]
		get
		{
			return McsnWeuKd2B;
		}
		[CompilerGenerated]
		set
		{
			McsnWeuKd2B = value;
		}
	}

	public string SheetName
	{
		[CompilerGenerated]
		get
		{
			return lYknWl0IQXr;
		}
		[CompilerGenerated]
		set
		{
			lYknWl0IQXr = value;
		}
	}

	public bool IsCreateNew
	{
		[CompilerGenerated]
		get
		{
			return oBtnWMZud3Z;
		}
		[CompilerGenerated]
		set
		{
			oBtnWMZud3Z = value;
		}
	}

	public string DisplayName
	{
		get
		{
			if (IsCreateNew)
			{
				return "+ Tạo Sheet mới tự động (KC-MĐC)";
			}
			return SheetNumber + " - " + SheetName;
		}
	}

	internal static bool tRhgGUhYrPWIvQ3Mgyo9()
	{
		return t8ABWMhY61BKTMweglnA == null;
	}
}
