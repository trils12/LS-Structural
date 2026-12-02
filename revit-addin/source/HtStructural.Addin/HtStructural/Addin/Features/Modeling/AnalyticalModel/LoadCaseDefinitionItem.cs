using System.ComponentModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class LoadCaseDefinitionItem : ObservableObject, IDataErrorInfo
{
	public static readonly string[] xQrcvdh1nhn;

	private string X7KcvpCagKQ = string.Empty;

	private string H7ocvtZdOwx = "Other";

	private bool efscvz9NND8;

	[CompilerGenerated]
	private HtRevitLoadCase? p0acBVZxZCu;

	[CompilerGenerated]
	private int rhGcBnHE7eS;

	[CompilerGenerated]
	private int WDLcBsDvL4M;

	[CompilerGenerated]
	private int LStcBH1bld9;

	[CompilerGenerated]
	private string oLNcBUFjRJv = string.Empty;

	private static object RXKI976zw7mMyTFs0AjV;

	public HtRevitLoadCase? Source
	{
		[CompilerGenerated]
		get
		{
			return p0acBVZxZCu;
		}
		[CompilerGenerated]
		set
		{
			p0acBVZxZCu = value;
		}
	}

	public int Number
	{
		[CompilerGenerated]
		get
		{
			return rhGcBnHE7eS;
		}
		[CompilerGenerated]
		set
		{
			rhGcBnHE7eS = value;
		}
	}

	public bool IsNameEditable => Source == null;

	public bool IsNameLocked => Source != null;

	public string Name
	{
		get
		{
			return X7KcvpCagKQ;
		}
		set
		{
			if (X7KcvpCagKQ != value)
			{
				X7KcvpCagKQ = value ?? string.Empty;
				OnPropertyChanged("Name");
			}
		}
	}

	public string Nature
	{
		get
		{
			return H7ocvtZdOwx;
		}
		set
		{
			if (!(H7ocvtZdOwx == value))
			{
				H7ocvtZdOwx = value;
				OnPropertyChanged("Nature");
				OnPropertyChanged("GroupName");
				OnPropertyChanged("NatureText");
				string[] array = xQrcvdh1nhn;
				foreach (string text in array)
				{
					OnPropertyChanged("Is" + text);
				}
			}
		}
	}

	public bool IsDead
	{
		get
		{
			return H7ocvtZdOwx == "Dead";
		}
		set
		{
			if (value)
			{
				Nature = "Dead";
			}
		}
	}

	public bool IsLive
	{
		get
		{
			return H7ocvtZdOwx == "Live";
		}
		set
		{
			if (value)
			{
				Nature = "Live";
			}
		}
	}

	public bool IsWind
	{
		get
		{
			return H7ocvtZdOwx == "Wind";
		}
		set
		{
			if (value)
			{
				Nature = "Wind";
			}
		}
	}

	public bool IsSeismic
	{
		get
		{
			return H7ocvtZdOwx == "Seismic";
		}
		set
		{
			if (value)
			{
				Nature = "Seismic";
			}
		}
	}

	public bool IsOther
	{
		get
		{
			return H7ocvtZdOwx == "Other";
		}
		set
		{
			if (value)
			{
				Nature = "Other";
			}
		}
	}

	public bool IsSelfWeight
	{
		get
		{
			return efscvz9NND8;
		}
		set
		{
			if (efscvz9NND8 != value)
			{
				efscvz9NND8 = value;
				OnPropertyChanged("IsSelfWeight");
				OnPropertyChanged("SelfWeightFactor");
			}
		}
	}

	public double SelfWeightFactor
	{
		get
		{
			if (efscvz9NND8)
			{
				return 1.0;
			}
			return 0.0;
		}
	}

	public string GroupName => H7ocvtZdOwx switch
	{
		"Live" => "HOẠT TẢI", 
		"Wind" => "GIÓ", 
		"Seismic" => "ĐỘNG ĐẤT", 
		"Dead" => "TĨNH TẢI", 
		_ => "KHÁC", 
	};

	public string NatureText => H7ocvtZdOwx switch
	{
		"Wind" => "Gió", 
		"Dead" => "Tĩnh tải", 
		"Live" => "Hoạt tải", 
		"Seismic" => "Động đất", 
		_ => "Khác", 
	};

	public int LoadCount
	{
		[CompilerGenerated]
		get
		{
			return WDLcBsDvL4M;
		}
		[CompilerGenerated]
		set
		{
			WDLcBsDvL4M = value;
		}
	}

	public int ComboCount
	{
		[CompilerGenerated]
		get
		{
			return LStcBH1bld9;
		}
		[CompilerGenerated]
		set
		{
			LStcBH1bld9 = value;
		}
	}

	public string UsageText
	{
		[CompilerGenerated]
		get
		{
			return oLNcBUFjRJv;
		}
		[CompilerGenerated]
		set
		{
			oLNcBUFjRJv = value;
		}
	}

	public string UsageBadge
	{
		get
		{
			if (LoadCount <= 0)
			{
				return string.Empty;
			}
			return LoadCount.ToString();
		}
	}

	public string Error => this["Name"];

	public string this[string string_4]
	{
		get
		{
			if (!(string_4 == "Name") || !string.IsNullOrWhiteSpace(X7KcvpCagKQ))
			{
				return null;
			}
			return "Tên trường hợp tải không được để trống.";
		}
	}

	public override string ToString()
	{
		return $"{Number} {X7KcvpCagKQ} {NatureText}";
	}

	static LoadCaseDefinitionItem()
	{
		xQrcvdh1nhn = new string[5] { "Dead", "Live", "Wind", "Seismic", "Other" };
	}

	internal static bool HPQOJX6zQvYYMOkBRmdr()
	{
		return RXKI976zw7mMyTFs0AjV == null;
	}
}
