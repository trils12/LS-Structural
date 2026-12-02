using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToEtabs;

public class ParsedSectionItem : INotifyPropertyChanged
{
	private string HEfcXimMftP;

	private SectionDefType ff7cXeDRY0S;

	private double D1BcXlBapUx;

	private double AAacXM8gWxq;

	private string yUYcX9X867X = "Chờ xuất...";

	internal static object YrgirdrncaCGPwGofmcM;

	public string Name
	{
		get
		{
			return HEfcXimMftP;
		}
		set
		{
			HEfcXimMftP = value;
			KDAcXCpUcQO("Name");
		}
	}

	public SectionDefType Type
	{
		get
		{
			return ff7cXeDRY0S;
		}
		set
		{
			ff7cXeDRY0S = value;
			KDAcXCpUcQO("Type");
		}
	}

	public string TypeName => Type switch
	{
		SectionDefType.Slab => "Sàn", 
		SectionDefType.Column => "Cột", 
		SectionDefType.Beam => "Dầm", 
		SectionDefType.Wall => "Vách", 
		_ => "Lỗi", 
	};

	public double Dim1
	{
		get
		{
			return D1BcXlBapUx;
		}
		set
		{
			D1BcXlBapUx = value;
			KDAcXCpUcQO("Dim1");
		}
	}

	public double Dim2
	{
		get
		{
			return AAacXM8gWxq;
		}
		set
		{
			AAacXM8gWxq = value;
			KDAcXCpUcQO("Dim2");
		}
	}

	public string Status
	{
		get
		{
			return yUYcX9X867X;
		}
		set
		{
			yUYcX9X867X = value;
			KDAcXCpUcQO("Status");
		}
	}

	public string DimensionsDisplay
	{
		get
		{
			if (Type == SectionDefType.Column || Type == SectionDefType.Beam)
			{
				return $"{Dim1}x{Dim2}";
			}
			if (Type == SectionDefType.Wall || Type == SectionDefType.Slab)
			{
				return $"{Dim1}";
			}
			return "";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void KDAcXCpUcQO([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool tTbgKarnTUfdFyHOBVYL()
	{
		return YrgirdrncaCGPwGofmcM == null;
	}
}
