using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.ViewArranger;

public class TitleBlockTypeItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private FamilySymbol x7lLsH3hAL3;

	[CompilerGenerated]
	private string MxZLsUtVCs3;

	internal static object n3ehBbwXCEpGRYIOOCXU;

	public FamilySymbol Symbol
	{
		[CompilerGenerated]
		get
		{
			return x7lLsH3hAL3;
		}
		[CompilerGenerated]
		set
		{
			x7lLsH3hAL3 = value;
		}
	}

	public ElementId Id
	{
		get
		{
			if (Symbol != null)
			{
				return Symbol.Id;
			}
			return ElementId.InvalidElementId;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return MxZLsUtVCs3;
		}
		[CompilerGenerated]
		set
		{
			MxZLsUtVCs3 = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public TitleBlockTypeItem(FamilySymbol familySymbol_1)
	{
		Symbol = familySymbol_1;
		object obj;
		if (familySymbol_1 != null)
		{
			Family family = familySymbol_1.Family;
			if (family != null)
			{
				obj = family.Name;
				if (obj != null)
				{
					goto IL_0027;
				}
			}
			else
			{
				obj = null;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0027;
		IL_003a:
		object obj2;
		string text = (string)obj2;
		string text2;
		DisplayName = ((!string.IsNullOrWhiteSpace(text2)) ? (text2 + " : " + text) : text);
		return;
		IL_0027:
		text2 = (string)obj;
		if (familySymbol_1 != null)
		{
			obj2 = familySymbol_1.Name;
			if (obj2 != null)
			{
				goto IL_003a;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = string.Empty;
		goto IL_003a;
	}

	protected void XRHLsscGNMi([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool JT3uniwXi5d6IX11sLmg()
	{
		return n3ehBbwXCEpGRYIOOCXU == null;
	}
}
