using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamQuickLayoutGroupItem : ObservableObject
{
	[CompilerGenerated]
	private Action WeYnvyU4j4n;

	[CompilerGenerated]
	private Action<BeamQuickLayoutGroupItem, BeamShopDetailMode> hGZnvSVdCpX;

	private bool QX5nvWDOA2j;

	[CompilerGenerated]
	private string Vownv8piT7g;

	[CompilerGenerated]
	private int H6vnv5RQNW4;

	[CompilerGenerated]
	private string ztXnvuDiI1r;

	[CompilerGenerated]
	private double x48nv1fcn67;

	[CompilerGenerated]
	private double cQ0nv7IN9mh;

	[CompilerGenerated]
	private double orHnvOidVOV;

	[CompilerGenerated]
	private int uHynvqk7hyd;

	[CompilerGenerated]
	private string ULbnvgooebD;

	private bool VennvaasP17;

	private int ssEnvKN3Kbo = 1;

	private int l9bnvETKxxN = 1;

	private bool zUmnv4dKstM = true;

	[CompilerGenerated]
	private Action<BeamQuickLayoutGroupItem, double?> uponvoZZnud;

	private double? Ywinvka6e3D;

	private BeamShopDetailMode TPJnvAcse4e;

	private bool UBFnvFGCkoT = true;

	internal static object ECmkJnhkaBFQ1HTyJ4fn;

	internal Action SelectionChangedCallback
	{
		[CompilerGenerated]
		get
		{
			return WeYnvyU4j4n;
		}
		[CompilerGenerated]
		set
		{
			WeYnvyU4j4n = value;
		}
	}

	internal Action<BeamQuickLayoutGroupItem, BeamShopDetailMode> DetailModeChangedCallback
	{
		[CompilerGenerated]
		get
		{
			return hGZnvSVdCpX;
		}
		[CompilerGenerated]
		set
		{
			hGZnvSVdCpX = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return QX5nvWDOA2j;
		}
		set
		{
			if (QX5nvWDOA2j != value)
			{
				QX5nvWDOA2j = value;
				OnPropertyChanged("IsSelected");
				SelectionChangedCallback?.Invoke();
			}
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return Vownv8piT7g;
		}
		[CompilerGenerated]
		set
		{
			Vownv8piT7g = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return H6vnv5RQNW4;
		}
		[CompilerGenerated]
		set
		{
			H6vnv5RQNW4 = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return ztXnvuDiI1r;
		}
		[CompilerGenerated]
		set
		{
			ztXnvuDiI1r = value;
		}
	}

	public double TotalLength
	{
		[CompilerGenerated]
		get
		{
			return x48nv1fcn67;
		}
		[CompilerGenerated]
		set
		{
			x48nv1fcn67 = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return cQ0nv7IN9mh;
		}
		[CompilerGenerated]
		set
		{
			cQ0nv7IN9mh = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return orHnvOidVOV;
		}
		[CompilerGenerated]
		set
		{
			orHnvOidVOV = value;
		}
	}

	public int SpanCount
	{
		[CompilerGenerated]
		get
		{
			return uHynvqk7hyd;
		}
		[CompilerGenerated]
		set
		{
			uHynvqk7hyd = value;
		}
	}

	public string FilterCategory
	{
		[CompilerGenerated]
		get
		{
			return ULbnvgooebD;
		}
		[CompilerGenerated]
		set
		{
			ULbnvgooebD = value;
		}
	}

	public bool HasRebarConfig
	{
		get
		{
			return VennvaasP17;
		}
		set
		{
			if (VennvaasP17 != value)
			{
				VennvaasP17 = value;
				OnPropertyChanged("HasRebarConfig");
				OnPropertyChanged("StatusText");
				OnPropertyChanged("StatusForeground");
				OnPropertyChanged("NameForeground");
			}
		}
	}

	public int SameNameCount
	{
		get
		{
			return ssEnvKN3Kbo;
		}
		set
		{
			int num = ((value < 1) ? 1 : value);
			if (ssEnvKN3Kbo != num)
			{
				ssEnvKN3Kbo = num;
				OnPropertyChanged("SameNameCount");
				OnPropertyChanged("HasMultipleSameName");
				OnPropertyChanged("IsSingleSameName");
				OnPropertyChanged("SameNameBadgeText");
				OnPropertyChanged("DisplayName");
			}
		}
	}

	public int SameNameOrderIndex
	{
		get
		{
			return l9bnvETKxxN;
		}
		set
		{
			int num = ((value < 1) ? 1 : value);
			if (l9bnvETKxxN != num)
			{
				l9bnvETKxxN = num;
				OnPropertyChanged("SameNameOrderIndex");
				OnPropertyChanged("DisplayName");
			}
		}
	}

	public bool IsRepresentativeMode
	{
		get
		{
			return zUmnv4dKstM;
		}
		set
		{
			if (zUmnv4dKstM != value)
			{
				zUmnv4dKstM = value;
				OnPropertyChanged("IsRepresentativeMode");
				OnPropertyChanged("SameNameBadgeText");
				OnPropertyChanged("DisplayName");
			}
		}
	}

	public bool HasMultipleSameName => ssEnvKN3Kbo > 1;

	public bool IsSingleSameName => ssEnvKN3Kbo <= 1;

	public string DisplayName
	{
		get
		{
			string text;
			if (zUmnv4dKstM || ssEnvKN3Kbo <= 1)
			{
				text = Name;
				if (text == null)
				{
					return "";
				}
			}
			else
			{
				text = $"{Name} (#{l9bnvETKxxN}/{ssEnvKN3Kbo})";
			}
			return text;
		}
	}

	public string SameNameBadgeText
	{
		get
		{
			if (ssEnvKN3Kbo <= 1)
			{
				return "1 CK (Duy nhất)";
			}
			if (!zUmnv4dKstM)
			{
				return $"Nhóm {ssEnvKN3Kbo} CK";
			}
			return $"Đại diện (1/{ssEnvKN3Kbo} CK)";
		}
	}

	public string SectionDisplayText => $"{Width:F0}x{((Height <= 0.0) ? 0.0 : Height):F0}";

	public string SpanDisplayText => $"({SpanCount} nhịp)";

	public string LengthDisplayText => $"L={EffectiveOuterLengthMm:F0}";

	public Action<BeamQuickLayoutGroupItem, double?> CustomOuterLengthChangedCallback
	{
		[CompilerGenerated]
		get
		{
			return uponvoZZnud;
		}
		[CompilerGenerated]
		set
		{
			uponvoZZnud = value;
		}
	}

	public double? CustomOuterLengthMm
	{
		get
		{
			return Ywinvka6e3D;
		}
		set
		{
			double? num = ((value.HasValue && !(value.Value <= 10.0)) ? new double?(Math.Round(value.Value)) : ((double?)null));
			if (Ywinvka6e3D != num)
			{
				Ywinvka6e3D = num;
				OnPropertyChanged("CustomOuterLengthMm");
				OnPropertyChanged("HasCustomOuterLength");
				OnPropertyChanged("EffectiveOuterLengthMm");
				OnPropertyChanged("LengthDisplayText");
				OnPropertyChanged("EditableLengthText");
				OnPropertyChanged("EditableLengthForeground");
				CustomOuterLengthChangedCallback?.Invoke(this, Ywinvka6e3D);
			}
		}
	}

	public bool HasCustomOuterLength
	{
		get
		{
			if (!Ywinvka6e3D.HasValue)
			{
				return false;
			}
			return Ywinvka6e3D.Value > 10.0;
		}
	}

	public double EffectiveOuterLengthMm
	{
		get
		{
			if (!HasCustomOuterLength)
			{
				return Math.Round(TotalLength);
			}
			return Ywinvka6e3D.Value;
		}
	}

	public string EditableLengthForeground
	{
		get
		{
			if (!HasCustomOuterLength)
			{
				return "#93A1B2";
			}
			return "#D4B475";
		}
	}

	public string EditableLengthText
	{
		get
		{
			if (!(EffectiveOuterLengthMm <= 10.0))
			{
				return Math.Round(EffectiveOuterLengthMm).ToString("0", CultureInfo.InvariantCulture);
			}
			return "";
		}
		set
		{
			string text = (value ?? "").Trim();
			if (string.IsNullOrEmpty(text))
			{
				CustomOuterLengthMm = null;
				return;
			}
			bool flag = false;
			if (text.EndsWith("m", StringComparison.OrdinalIgnoreCase) && !text.EndsWith("mm", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
				text = text.Substring(0, text.Length - 1).Trim();
			}
			else if (text.EndsWith("mm", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(0, text.Length - 2).Trim();
			}
			text = text.Replace(",", ".").Replace(" ", "");
			if (!double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
			{
				OnPropertyChanged("EditableLengthText");
				return;
			}
			double num = (flag ? (result * 1000.0) : result);
			if (num > 10.0)
			{
				if (!(TotalLength > 10.0) || !(Math.Abs(num - Math.Round(TotalLength)) < 1.0))
				{
					CustomOuterLengthMm = Math.Round(num);
				}
				else
				{
					CustomOuterLengthMm = null;
				}
			}
		}
	}

	public string CategoryDisplayText => FilterCategory switch
	{
		"1S2C" => "1 nhịp - Gối cột", 
		"1S2B" => "1 nhịp - Gối dầm", 
		"MSB" => "Nhiều nhịp - Gối dầm", 
		_ => "Nhiều nhịp - Hỗn hợp", 
	};

	public string StatusText
	{
		get
		{
			if (!VennvaasP17)
			{
				return "Chưa bố trí";
			}
			return "Đã bố trí";
		}
	}

	public string StatusForeground
	{
		get
		{
			if (!VennvaasP17)
			{
				return "#949AB1";
			}
			return "#4CAF50";
		}
	}

	public string NameForeground
	{
		get
		{
			if (!VennvaasP17)
			{
				return "#ECEEF4";
			}
			return "#4CAF50";
		}
	}

	public BeamShopDetailMode ShopDetailMode
	{
		get
		{
			return TPJnvAcse4e;
		}
		set
		{
			if (TPJnvAcse4e != value)
			{
				TPJnvAcse4e = value;
				UF8nvIO4rfY();
				DetailModeChangedCallback?.Invoke(this, TPJnvAcse4e);
			}
		}
	}

	public bool IsMcdSelected
	{
		get
		{
			return TPJnvAcse4e == BeamShopDetailMode.McdAndMcn;
		}
		set
		{
			if (value)
			{
				ShopDetailMode = BeamShopDetailMode.McdAndMcn;
			}
			else
			{
				ShopDetailMode = (IsMcnSelected ? BeamShopDetailMode.McnOnly : BeamShopDetailMode.None);
			}
		}
	}

	public bool IsMcnSelected
	{
		get
		{
			if (TPJnvAcse4e == BeamShopDetailMode.McdAndMcn)
			{
				return true;
			}
			return TPJnvAcse4e == BeamShopDetailMode.McnOnly;
		}
		set
		{
			if (value)
			{
				if (TPJnvAcse4e == BeamShopDetailMode.None)
				{
					ShopDetailMode = BeamShopDetailMode.McnOnly;
				}
			}
			else
			{
				ShopDetailMode = BeamShopDetailMode.None;
			}
		}
	}

	public string ShopDetailModeBadgeText
	{
		get
		{
			if (TPJnvAcse4e == BeamShopDetailMode.McnOnly)
			{
				return "Chỉ MCN";
			}
			if (TPJnvAcse4e == BeamShopDetailMode.None)
			{
				return "Bỏ qua";
			}
			return "MCD + MCN";
		}
	}

	public string ShopDetailModeBadgeBg
	{
		get
		{
			if (TPJnvAcse4e == BeamShopDetailMode.McnOnly)
			{
				return "#3A2E1E";
			}
			if (TPJnvAcse4e == BeamShopDetailMode.None)
			{
				return "#23252E";
			}
			return "#1E3246";
		}
	}

	public string ShopDetailModeBadgeBorder
	{
		get
		{
			if (TPJnvAcse4e == BeamShopDetailMode.McnOnly)
			{
				return "#7A5C32";
			}
			if (TPJnvAcse4e == BeamShopDetailMode.None)
			{
				return "#363947";
			}
			return "#3E6B94";
		}
	}

	public string ShopDetailModeBadgeFg
	{
		get
		{
			if (TPJnvAcse4e == BeamShopDetailMode.McnOnly)
			{
				return "#F2B866";
			}
			if (TPJnvAcse4e == BeamShopDetailMode.None)
			{
				return "#787E96";
			}
			return "#82C4F8";
		}
	}

	public bool IsVisible
	{
		get
		{
			return UBFnvFGCkoT;
		}
		set
		{
			UBFnvFGCkoT = value;
			OnPropertyChanged("IsVisible");
		}
	}

	internal void t8nnv2549dl(bool bool_4)
	{
		if (QX5nvWDOA2j != bool_4)
		{
			QX5nvWDOA2j = bool_4;
			OnPropertyChanged("IsSelected");
		}
	}

	internal void LnZnvf6Iq8R(BeamShopDetailMode beamShopDetailMode_1)
	{
		if (TPJnvAcse4e != beamShopDetailMode_1)
		{
			TPJnvAcse4e = beamShopDetailMode_1;
			UF8nvIO4rfY();
		}
	}

	private void UF8nvIO4rfY()
	{
		OnPropertyChanged("ShopDetailMode");
		OnPropertyChanged("IsMcdSelected");
		OnPropertyChanged("IsMcnSelected");
		OnPropertyChanged("ShopDetailModeBadgeText");
		OnPropertyChanged("ShopDetailModeBadgeBg");
		OnPropertyChanged("ShopDetailModeBadgeBorder");
		OnPropertyChanged("ShopDetailModeBadgeFg");
	}

	internal static bool YK3VJShkKFsEye2hy1UG()
	{
		return ECmkJnhkaBFQ1HTyJ4fn == null;
	}
}
