using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class ColumnSheetItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ElementId FGdUtUr7r17;

	[CompilerGenerated]
	private string pv8UtLQVOrs;

	[CompilerGenerated]
	private string ypqUtC3aYgO;

	private bool J3vUtiWwSts;

	internal static object FJvoMEwrTgic0MLF7gIc;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return FGdUtUr7r17;
		}
		[CompilerGenerated]
		set
		{
			FGdUtUr7r17 = value;
		}
	}

	public string SheetNumber
	{
		[CompilerGenerated]
		get
		{
			return pv8UtLQVOrs;
		}
		[CompilerGenerated]
		set
		{
			pv8UtLQVOrs = value;
		}
	}

	public string SheetName
	{
		[CompilerGenerated]
		get
		{
			return ypqUtC3aYgO;
		}
		[CompilerGenerated]
		set
		{
			ypqUtC3aYgO = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return J3vUtiWwSts;
		}
		set
		{
			J3vUtiWwSts = value;
			mVDUtHf4FMs("IsSelected");
		}
	}

	public string DisplayText => SheetNumber + " - " + SheetName;

	public event PropertyChangedEventHandler PropertyChanged;

	public ColumnSheetItem(ViewSheet viewSheet_0)
	{
		Id = viewSheet_0.Id;
		SheetNumber = viewSheet_0.SheetNumber;
		SheetName = viewSheet_0.Name;
	}

	protected void mVDUtHf4FMs([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool fnfq6Ewr3y3is6hGeZdF()
	{
		return FJvoMEwrTgic0MLF7gIc == null;
	}
}
