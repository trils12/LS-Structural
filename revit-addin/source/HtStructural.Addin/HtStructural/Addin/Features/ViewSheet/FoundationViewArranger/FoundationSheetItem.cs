using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class FoundationSheetItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private ElementId rG0UAkP2IA1;

	[CompilerGenerated]
	private string sn2UAA9NP8c;

	[CompilerGenerated]
	private string Bd4UAF8yRct;

	private bool rQsUAYmAJGT;

	internal static object PaKjwew6UkpH6jkkijuf;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return rG0UAkP2IA1;
		}
		[CompilerGenerated]
		set
		{
			rG0UAkP2IA1 = value;
		}
	}

	public string SheetNumber
	{
		[CompilerGenerated]
		get
		{
			return sn2UAA9NP8c;
		}
		[CompilerGenerated]
		set
		{
			sn2UAA9NP8c = value;
		}
	}

	public string SheetName
	{
		[CompilerGenerated]
		get
		{
			return Bd4UAF8yRct;
		}
		[CompilerGenerated]
		set
		{
			Bd4UAF8yRct = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return rQsUAYmAJGT;
		}
		set
		{
			rQsUAYmAJGT = value;
			zLpUAoAP0DL("IsSelected");
		}
	}

	public string DisplayText => SheetNumber + " - " + SheetName;

	public event PropertyChangedEventHandler PropertyChanged;

	public FoundationSheetItem(ViewSheet viewSheet_0)
	{
		Id = viewSheet_0.Id;
		SheetNumber = viewSheet_0.SheetNumber;
		SheetName = viewSheet_0.Name;
	}

	protected void zLpUAoAP0DL([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool lwUtgPw6LDjIpXQIu1PL()
	{
		return PaKjwew6UkpH6jkkijuf == null;
	}
}
