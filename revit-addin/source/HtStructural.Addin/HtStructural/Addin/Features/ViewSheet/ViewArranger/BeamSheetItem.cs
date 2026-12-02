using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.ViewArranger;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class BeamSheetItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ElementId tkqLnonxCrN;

	[CompilerGenerated]
	private string DDnLnk5KYjC;

	[CompilerGenerated]
	private string skPLnAe8spv;

	private bool rdqLnFMyMW5;

	private static object FtMNQQwXVkIuCrSo0kWR;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return tkqLnonxCrN;
		}
		[CompilerGenerated]
		set
		{
			tkqLnonxCrN = value;
		}
	}

	public string SheetNumber
	{
		[CompilerGenerated]
		get
		{
			return DDnLnk5KYjC;
		}
		[CompilerGenerated]
		set
		{
			DDnLnk5KYjC = value;
		}
	}

	public string SheetName
	{
		[CompilerGenerated]
		get
		{
			return skPLnAe8spv;
		}
		[CompilerGenerated]
		set
		{
			skPLnAe8spv = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return rdqLnFMyMW5;
		}
		set
		{
			rdqLnFMyMW5 = value;
			cPwLn4XGXjX("IsSelected");
		}
	}

	public string DisplayText => SheetNumber + " - " + SheetName;

	public event PropertyChangedEventHandler PropertyChanged;

	public BeamSheetItem(ViewSheet viewSheet_0)
	{
		Id = viewSheet_0.Id;
		SheetNumber = viewSheet_0.SheetNumber;
		SheetName = viewSheet_0.Name;
	}

	protected void cPwLn4XGXjX([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool VUB8SWwXnnWALHjpYrWp()
	{
		return FtMNQQwXVkIuCrSo0kWR == null;
	}
}
