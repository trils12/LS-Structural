using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.RenameBeamViews;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class RenameSheetItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ElementId ohlLlK3f5YE;

	[CompilerGenerated]
	private string zIhLlEXRDyZ;

	[CompilerGenerated]
	private string D6KLl4k4luK;

	private bool bjqLlosJO0F;

	private static object Y6Ostfw2oaTmekMbe6ob;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return ohlLlK3f5YE;
		}
		[CompilerGenerated]
		set
		{
			ohlLlK3f5YE = value;
		}
	}

	public string SheetNumber
	{
		[CompilerGenerated]
		get
		{
			return zIhLlEXRDyZ;
		}
		[CompilerGenerated]
		set
		{
			zIhLlEXRDyZ = value;
		}
	}

	public string SheetName
	{
		[CompilerGenerated]
		get
		{
			return D6KLl4k4luK;
		}
		[CompilerGenerated]
		set
		{
			D6KLl4k4luK = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return bjqLlosJO0F;
		}
		set
		{
			if (bjqLlosJO0F != value)
			{
				bjqLlosJO0F = value;
				A6pLlacLLBP("IsSelected");
			}
		}
	}

	public string DisplayText => SheetNumber + " - " + SheetName;

	public event PropertyChangedEventHandler PropertyChanged;

	public RenameSheetItem(ViewSheet viewSheet_0)
	{
		Id = viewSheet_0.Id;
		SheetNumber = viewSheet_0.SheetNumber;
		SheetName = viewSheet_0.Name;
	}

	protected void A6pLlacLLBP([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool LJQtDAw2k3kRBT3QnTCf()
	{
		return Y6Ostfw2oaTmekMbe6ob == null;
	}
}
