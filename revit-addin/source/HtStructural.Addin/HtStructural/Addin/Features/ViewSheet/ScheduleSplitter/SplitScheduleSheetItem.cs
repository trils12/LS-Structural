using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.ScheduleSplitter;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class SplitScheduleSheetItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ElementId AvuLevsVL4f;

	[CompilerGenerated]
	private string irgLeBNbbcD;

	[CompilerGenerated]
	private string e3FLeGNj33E;

	private bool KkRLehDutwG;

	internal static object o8DF8Pw29P28PdHUAbJH;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return AvuLevsVL4f;
		}
		[CompilerGenerated]
		set
		{
			AvuLevsVL4f = value;
		}
	}

	public string SheetNumber
	{
		[CompilerGenerated]
		get
		{
			return irgLeBNbbcD;
		}
		[CompilerGenerated]
		set
		{
			irgLeBNbbcD = value;
		}
	}

	public string SheetName
	{
		[CompilerGenerated]
		get
		{
			return e3FLeGNj33E;
		}
		[CompilerGenerated]
		set
		{
			e3FLeGNj33E = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return KkRLehDutwG;
		}
		set
		{
			KkRLehDutwG = value;
			IxVLebOUtpw("IsSelected");
		}
	}

	public string DisplayText => SheetNumber + " - " + SheetName;

	public event PropertyChangedEventHandler PropertyChanged;

	public SplitScheduleSheetItem(ViewSheet viewSheet_0)
	{
		Id = viewSheet_0.Id;
		SheetNumber = viewSheet_0.SheetNumber;
		SheetName = viewSheet_0.Name;
	}

	protected void IxVLebOUtpw([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool Yi2dljw2xXjxutM3IQly()
	{
		return o8DF8Pw29P28PdHUAbJH == null;
	}
}
