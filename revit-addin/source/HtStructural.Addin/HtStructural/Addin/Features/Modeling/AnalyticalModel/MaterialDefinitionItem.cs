using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class MaterialDefinitionItem : ObservableObject, IDataErrorInfo
{
	public const string Concrete = "Concrete";

	public const string Steel = "Steel";

	public const string Rebar = "Rebar";

	private static readonly Brush KRBcvNSISmp;

	private static readonly Brush Vuhcvc9C3YL;

	private static readonly Brush vZccvTcfhb4;

	private string Osgcv3xqZOH = string.Empty;

	private string WNecvZBMonl = "Concrete";

	private double HSacvP4EwCc;

	private double oMNcvRr3404;

	private double qkucvJAqBpA;

	private double VZccvDbxSgB;

	private double Lc9cvbplYyO;

	private double p7xcvvlHDqT;

	private double SL1cvBP0baR;

	private double wcmcvGk29yu;

	private string lxZcvhLaM4r = "chưa dùng";

	private int eEccvwZo7SE;

	[CompilerGenerated]
	private HtMaterialDefinition? YbScvQCwRFi;

	[CompilerGenerated]
	private string? a9Ncv6RxKH4;

	private static readonly string[] f6dcvrodgZl;

	private static object RCQQfc6zP4yxlG3yNIr9;

	public HtMaterialDefinition? Source
	{
		[CompilerGenerated]
		get
		{
			return YbScvQCwRFi;
		}
		[CompilerGenerated]
		set
		{
			YbScvQCwRFi = value;
		}
	}

	public string? OriginalName
	{
		[CompilerGenerated]
		get
		{
			return a9Ncv6RxKH4;
		}
		[CompilerGenerated]
		set
		{
			a9Ncv6RxKH4 = value;
		}
	}

	public string Name
	{
		get
		{
			return Osgcv3xqZOH;
		}
		set
		{
			if (Osgcv3xqZOH != value)
			{
				Osgcv3xqZOH = value ?? string.Empty;
				OnPropertyChanged("Name");
			}
		}
	}

	public string Kind
	{
		get
		{
			return WNecvZBMonl;
		}
		set
		{
			if (!(WNecvZBMonl == value))
			{
				WNecvZBMonl = value;
				OnPropertyChanged("Kind");
				OnPropertyChanged("IsConcrete");
				OnPropertyChanged("IsSteel");
				OnPropertyChanged("IsRebar");
				OnPropertyChanged("GroupName");
				OnPropertyChanged("StandardRef");
				OnPropertyChanged("Swatch");
			}
		}
	}

	public bool IsConcrete
	{
		get
		{
			return WNecvZBMonl == "Concrete";
		}
		set
		{
			if (value)
			{
				Kind = "Concrete";
			}
		}
	}

	public bool IsSteel
	{
		get
		{
			return WNecvZBMonl == "Steel";
		}
		set
		{
			if (value)
			{
				Kind = "Steel";
			}
		}
	}

	public bool IsRebar
	{
		get
		{
			return WNecvZBMonl == "Rebar";
		}
		set
		{
			if (value)
			{
				Kind = "Rebar";
			}
		}
	}

	public string GroupName
	{
		get
		{
			if (!(WNecvZBMonl == "Concrete"))
			{
				if (!(WNecvZBMonl == "Steel"))
				{
					return "CỐT THÉP";
				}
				return "THÉP KẾT CẤU";
			}
			return "BÊ TÔNG";
		}
	}

	public string StandardRef
	{
		get
		{
			if (!(WNecvZBMonl == "Steel"))
			{
				return "TCVN 5574:2018";
			}
			return "TCVN 5575";
		}
	}

	public Brush Swatch
	{
		get
		{
			if (WNecvZBMonl == "Concrete")
			{
				return KRBcvNSISmp;
			}
			if (!(WNecvZBMonl == "Steel"))
			{
				return vZccvTcfhb4;
			}
			return Vuhcvc9C3YL;
		}
	}

	public double EMpa
	{
		get
		{
			return HSacvP4EwCc;
		}
		set
		{
			if (HSacvP4EwCc != value)
			{
				HSacvP4EwCc = value;
				OnPropertyChanged("EMpa");
				OnPropertyChanged("GMpa");
			}
		}
	}

	public double Nu
	{
		get
		{
			return oMNcvRr3404;
		}
		set
		{
			if (oMNcvRr3404 != value)
			{
				oMNcvRr3404 = value;
				OnPropertyChanged("Nu");
				OnPropertyChanged("GMpa");
			}
		}
	}

	public double GMpa => HSacvP4EwCc / (2.0 * (1.0 + oMNcvRr3404));

	public double Density
	{
		get
		{
			return qkucvJAqBpA;
		}
		set
		{
			if (qkucvJAqBpA != value)
			{
				qkucvJAqBpA = value;
				OnPropertyChanged("Density");
			}
		}
	}

	public double Rb
	{
		get
		{
			return VZccvDbxSgB;
		}
		set
		{
			if (VZccvDbxSgB != value)
			{
				VZccvDbxSgB = value;
				OnPropertyChanged("Rb");
			}
		}
	}

	public double Rbt
	{
		get
		{
			return Lc9cvbplYyO;
		}
		set
		{
			if (Lc9cvbplYyO != value)
			{
				Lc9cvbplYyO = value;
				OnPropertyChanged("Rbt");
			}
		}
	}

	public double Rs
	{
		get
		{
			return p7xcvvlHDqT;
		}
		set
		{
			if (p7xcvvlHDqT != value)
			{
				p7xcvvlHDqT = value;
				OnPropertyChanged("Rs");
			}
		}
	}

	public double Fy
	{
		get
		{
			return SL1cvBP0baR;
		}
		set
		{
			if (SL1cvBP0baR != value)
			{
				SL1cvBP0baR = value;
				OnPropertyChanged("Fy");
			}
		}
	}

	public double Fu
	{
		get
		{
			return wcmcvGk29yu;
		}
		set
		{
			if (wcmcvGk29yu != value)
			{
				wcmcvGk29yu = value;
				OnPropertyChanged("Fu");
			}
		}
	}

	public int UsageCount
	{
		get
		{
			return eEccvwZo7SE;
		}
		set
		{
			if (eEccvwZo7SE != value)
			{
				eEccvwZo7SE = value;
				OnPropertyChanged("UsageCount");
				OnPropertyChanged("UsageBadge");
			}
		}
	}

	public string UsageText
	{
		get
		{
			return lxZcvhLaM4r;
		}
		set
		{
			if (lxZcvhLaM4r != value)
			{
				lxZcvhLaM4r = value;
				OnPropertyChanged("UsageText");
			}
		}
	}

	public string UsageBadge
	{
		get
		{
			if (eEccvwZo7SE > 0)
			{
				return eEccvwZo7SE.ToString();
			}
			return string.Empty;
		}
	}

	public string Error
	{
		get
		{
			string[] array = f6dcvrodgZl;
			int num = 0;
			string text;
			while (true)
			{
				if (num < array.Length)
				{
					string string_ = array[num];
					text = this[string_];
					if (!string.IsNullOrEmpty(text))
					{
						break;
					}
					num++;
					continue;
				}
				return string.Empty;
			}
			return text;
		}
	}

	public string this[string string_5]
	{
		get
		{
			if (string_5 != null)
			{
				switch (string_5.Length)
				{
				case 2:
				{
					char c = string_5[1];
					if ((uint)c > 115u)
					{
						if (c == 'u')
						{
							if (string_5 == "Nu")
							{
								if (!(oMNcvRr3404 >= 0.0) || oMNcvRr3404 >= 0.5)
								{
									return "Hệ số Poisson phải trong [0; 0.5).";
								}
								return null;
							}
							if (string_5 == "Fu")
							{
								if (WNecvZBMonl == "Steel" && !(wcmcvGk29yu >= SL1cvBP0baR))
								{
									return "fu phải ≥ fy.";
								}
								return null;
							}
						}
						else if (c == 'y' && string_5 == "Fy")
						{
							if (!(WNecvZBMonl == "Steel") || SL1cvBP0baR > 0.0)
							{
								return null;
							}
							return "fy phải > 0.";
						}
					}
					else if (c != 'b')
					{
						if (c == 's' && string_5 == "Rs")
						{
							if (!(WNecvZBMonl == "Rebar") || !(p7xcvvlHDqT <= 0.0))
							{
								return null;
							}
							return "Rs phải > 0.";
						}
					}
					else if (string_5 == "Rb")
					{
						if (!(WNecvZBMonl == "Concrete") || !(VZccvDbxSgB <= 0.0))
						{
							return null;
						}
						return "Rb phải > 0.";
					}
					break;
				}
				case 3:
					if (string_5 == "Rbt")
					{
						if (WNecvZBMonl == "Concrete" && !(Lc9cvbplYyO > 0.0))
						{
							return "Rbt phải > 0.";
						}
						return null;
					}
					break;
				case 4:
				{
					char c = string_5[0];
					if (c == 'E')
					{
						if (string_5 == "EMpa")
						{
							if (!(HSacvP4EwCc > 0.0))
							{
								return "Mô đun đàn hồi phải > 0.";
							}
							return null;
						}
					}
					else if (c == 'N' && string_5 == "Name")
					{
						if (string.IsNullOrWhiteSpace(Osgcv3xqZOH))
						{
							return "Tên vật liệu không được để trống.";
						}
						return null;
					}
					break;
				}
				case 7:
					if (string_5 == "Density")
					{
						if (!(qkucvJAqBpA >= 0.0))
						{
							return "Trọng lượng riêng không được âm.";
						}
						return null;
					}
					break;
				}
			}
			return null;
		}
	}

	public static MaterialDefinitionItem YXUcv9UyyRf(HtMaterialDefinition htMaterialDefinition_1)
	{
		return new MaterialDefinitionItem
		{
			Source = htMaterialDefinition_1,
			OriginalName = htMaterialDefinition_1.Name,
			Osgcv3xqZOH = htMaterialDefinition_1.Name,
			WNecvZBMonl = (string.IsNullOrEmpty(htMaterialDefinition_1.Type) ? "Concrete" : htMaterialDefinition_1.Type),
			HSacvP4EwCc = htMaterialDefinition_1.E / 1000.0,
			oMNcvRr3404 = htMaterialDefinition_1.Nu,
			qkucvJAqBpA = htMaterialDefinition_1.Density,
			VZccvDbxSgB = htMaterialDefinition_1.Rb,
			Lc9cvbplYyO = htMaterialDefinition_1.Rbt,
			p7xcvvlHDqT = htMaterialDefinition_1.Rs,
			SL1cvBP0baR = htMaterialDefinition_1.Fy,
			wcmcvGk29yu = htMaterialDefinition_1.Fu
		};
	}

	public MaterialDefinitionItem LoTcvxcZI1j(string string_5)
	{
		MaterialDefinitionItem materialDefinitionItem = YXUcv9UyyRf(gLhcvmZlhMs(new HtMaterialDefinition()));
		materialDefinitionItem.Source = null;
		materialDefinitionItem.OriginalName = null;
		materialDefinitionItem.Osgcv3xqZOH = string_5;
		return materialDefinitionItem;
	}

	public HtMaterialDefinition gLhcvmZlhMs(HtMaterialDefinition htMaterialDefinition_1)
	{
		htMaterialDefinition_1.Name = Osgcv3xqZOH.Trim();
		htMaterialDefinition_1.Type = WNecvZBMonl;
		htMaterialDefinition_1.E = HSacvP4EwCc * 1000.0;
		htMaterialDefinition_1.Nu = oMNcvRr3404;
		htMaterialDefinition_1.Density = qkucvJAqBpA;
		htMaterialDefinition_1.Rb = VZccvDbxSgB;
		htMaterialDefinition_1.Rbt = Lc9cvbplYyO;
		htMaterialDefinition_1.Rs = p7xcvvlHDqT;
		htMaterialDefinition_1.Fy = SL1cvBP0baR;
		htMaterialDefinition_1.Fu = wcmcvGk29yu;
		return htMaterialDefinition_1;
	}

	public override string ToString()
	{
		return Osgcv3xqZOH + " " + GroupName;
	}

	private static Brush s9IcvjMt6yi(string string_5)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(string_5));
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	static MaterialDefinitionItem()
	{
		KRBcvNSISmp = s9IcvjMt6yi("#F08A24");
		Vuhcvc9C3YL = s9IcvjMt6yi("#8FB4FF");
		vZccvTcfhb4 = s9IcvjMt6yi("#4F86D8");
		f6dcvrodgZl = new string[9] { "Name", "EMpa", "Nu", "Density", "Rb", "Rbt", "Rs", "Fy", "Fu" };
	}

	internal static bool JhvVmB6zRhx720TG5dUd()
	{
		return RCQQfc6zP4yxlG3yNIr9 == null;
	}
}
