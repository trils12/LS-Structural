using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.PileNumber;

public class PileTypeItem : ObservableObject
{
	[CompilerGenerated]
	private ElementId EOOUwPpJOdB;

	[CompilerGenerated]
	private string iDmUwRKeyFo;

	[CompilerGenerated]
	private string Pe9UwJo0kvO;

	private bool x08UwDFAvdI;

	private bool M0SUwbdnOqc;

	private bool CJAUwvWAdoO;

	internal static object p8Dj4xwvWmhPuZdH3W7Q;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return EOOUwPpJOdB;
		}
		[CompilerGenerated]
		set
		{
			EOOUwPpJOdB = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return iDmUwRKeyFo;
		}
		[CompilerGenerated]
		set
		{
			iDmUwRKeyFo = value;
		}
	}

	public string FamilyName
	{
		[CompilerGenerated]
		get
		{
			return Pe9UwJo0kvO;
		}
		[CompilerGenerated]
		set
		{
			Pe9UwJo0kvO = value;
		}
	}

	public bool IsPile
	{
		get
		{
			return x08UwDFAvdI;
		}
		set
		{
			if (x08UwDFAvdI != value)
			{
				x08UwDFAvdI = value;
				OnPropertyChanged("IsPile");
				if (value)
				{
					M0SUwbdnOqc = false;
					CJAUwvWAdoO = false;
					OnPropertyChanged("IsCap");
					OnPropertyChanged("IsIgnored");
				}
			}
		}
	}

	public bool IsCap
	{
		get
		{
			return M0SUwbdnOqc;
		}
		set
		{
			if (M0SUwbdnOqc != value)
			{
				M0SUwbdnOqc = value;
				OnPropertyChanged("IsCap");
				if (value)
				{
					x08UwDFAvdI = false;
					CJAUwvWAdoO = false;
					OnPropertyChanged("IsPile");
					OnPropertyChanged("IsIgnored");
				}
			}
		}
	}

	public bool IsIgnored
	{
		get
		{
			return CJAUwvWAdoO;
		}
		set
		{
			if (CJAUwvWAdoO != value)
			{
				CJAUwvWAdoO = value;
				OnPropertyChanged("IsIgnored");
				if (value)
				{
					x08UwDFAvdI = false;
					M0SUwbdnOqc = false;
					OnPropertyChanged("IsPile");
					OnPropertyChanged("IsCap");
				}
			}
		}
	}

	internal static bool pC4mfrwv8CENFR9HPY50()
	{
		return p8Dj4xwvWmhPuZdH3W7Q == null;
	}
}
