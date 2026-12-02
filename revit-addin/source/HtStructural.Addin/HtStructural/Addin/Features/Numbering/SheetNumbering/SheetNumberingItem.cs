using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Numbering.SheetNumbering;

using Parameter = Autodesk.Revit.DB.Parameter;

public class SheetNumberingItem : INotifyPropertyChanged
{
	private string zdBk8VPN0j;

	[CompilerGenerated]
	private readonly Element YDXk5Tn1IC;

	[CompilerGenerated]
	private readonly string lu1kulDKxu;

	[CompilerGenerated]
	private readonly string W44k1lfCwH;

	private static object qYTOUZhqk1tAhHJoqiq1;

	public Element Element
	{
		[CompilerGenerated]
		get
		{
			return YDXk5Tn1IC;
		}
	}

	public string SheetName
	{
		[CompilerGenerated]
		get
		{
			return lu1kulDKxu;
		}
	}

	public string SheetNumber
	{
		[CompilerGenerated]
		get
		{
			return W44k1lfCwH;
		}
	}

	public string ValueToFill
	{
		get
		{
			return zdBk8VPN0j;
		}
		set
		{
			if (zdBk8VPN0j != value)
			{
				zdBk8VPN0j = value;
				StBkWZ5YAY("ValueToFill");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SheetNumberingItem(Element element_1, string string_3)
	{
		YDXk5Tn1IC = element_1;
		Parameter parameter = element_1.LookupParameter("Sheet Name");
		object obj;
		if (parameter == null)
		{
			obj = null;
		}
		else
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0025;
			}
		}
		obj = string.Empty;
		goto IL_0025;
		IL_0056:
		object obj2;
		W44k1lfCwH = (string)obj2;
		zdBk8VPN0j = string_3;
		return;
		IL_0025:
		lu1kulDKxu = (string)obj;
		Parameter parameter2 = element_1.LookupParameter("Sheet Number");
		if (parameter2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = parameter2.AsString();
			if (obj2 != null)
			{
				goto IL_0056;
			}
		}
		obj2 = string.Empty;
		goto IL_0056;
	}

	protected void StBkWZ5YAY(string string_3)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_3));
	}

	internal static bool v40gLkhqAHTCOjaLiY9J()
	{
		return qYTOUZhqk1tAhHJoqiq1 == null;
	}
}
