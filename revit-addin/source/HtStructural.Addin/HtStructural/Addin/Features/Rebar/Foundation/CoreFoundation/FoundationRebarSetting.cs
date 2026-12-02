using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationRebarSetting : ObservableObject
{
	[CompilerGenerated]
	private FoundationRebarLayer v2fnf8YSjWn;

	private bool QhPnf5sCSfn = true;

	private string xLInfuq4Go4 = "X";

	private string NUZnf1tKbhq = "D16";

	private double cMxnf79a6ql = 200.0;

	private int tgQnfOoTe72;

	private int ifmnfq2WTYC = 2;

	private int QhSnfgjd79A = 3;

	private double XkSnfajQxX5;

	private bool jv3nfKVxtsJ;

	private double boJnfE1mPJY = 100.0;

	private double DWGnf4f8rLn = 640.0;

	private double BwEnfopSsSi = 100.0;

	private double auBnfkpWIxe = 100.0;

	private string AthnfA8CDiq = "U";

	internal static object UtLesjhFEmjTJUHuRb7h;

	public FoundationRebarLayer Layer
	{
		[CompilerGenerated]
		get
		{
			return v2fnf8YSjWn;
		}
		[CompilerGenerated]
		set
		{
			v2fnf8YSjWn = value;
		}
	}

	public bool IsEnabled
	{
		get
		{
			return QhPnf5sCSfn;
		}
		set
		{
			QhPnf5sCSfn = value;
			OnPropertyChanged("IsEnabled");
		}
	}

	public string Direction
	{
		get
		{
			return xLInfuq4Go4;
		}
		set
		{
			xLInfuq4Go4 = value;
			OnPropertyChanged("Direction");
		}
	}

	public string Diameter
	{
		get
		{
			return NUZnf1tKbhq;
		}
		set
		{
			if (NUZnf1tKbhq != value)
			{
				NUZnf1tKbhq = value;
				OnPropertyChanged("Diameter");
				OnPropertyChanged("DisplayName");
				if (Layer == FoundationRebarLayer.Bottom)
				{
					double num = pXbnfSZJS2F(value);
					BendLengthInner = Math.Round(40.0 * num, 0);
				}
			}
		}
	}

	public double Spacing
	{
		get
		{
			return cMxnf79a6ql;
		}
		set
		{
			cMxnf79a6ql = value;
			OnPropertyChanged("Spacing");
			OnPropertyChanged("Quantity");
			OnPropertyChanged("ActualSpacing");
			OnPropertyChanged("DisplayName");
		}
	}

	public int Quantity
	{
		get
		{
			return tgQnfOoTe72;
		}
		set
		{
			tgQnfOoTe72 = value;
			OnPropertyChanged("Quantity");
			OnPropertyChanged("ActualSpacing");
			OnPropertyChanged("DisplayName");
		}
	}

	public int WingQuantity
	{
		get
		{
			return ifmnfq2WTYC;
		}
		set
		{
			ifmnfq2WTYC = value;
			OnPropertyChanged("WingQuantity");
		}
	}

	public int DeepQuantity
	{
		get
		{
			return QhSnfgjd79A;
		}
		set
		{
			QhSnfgjd79A = value;
			OnPropertyChanged("DeepQuantity");
		}
	}

	public double ActualSpacing
	{
		get
		{
			return XkSnfajQxX5;
		}
		set
		{
			XkSnfajQxX5 = value;
			OnPropertyChanged("ActualSpacing");
		}
	}

	public bool BendEnabled
	{
		get
		{
			return jv3nfKVxtsJ;
		}
		set
		{
			jv3nfKVxtsJ = value;
			OnPropertyChanged("BendEnabled");
		}
	}

	public double BendLength
	{
		get
		{
			return boJnfE1mPJY;
		}
		set
		{
			boJnfE1mPJY = value;
			OnPropertyChanged("BendLength");
		}
	}

	public double BendLengthInner
	{
		get
		{
			return DWGnf4f8rLn;
		}
		set
		{
			DWGnf4f8rLn = value;
			OnPropertyChanged("BendLengthInner");
		}
	}

	public double StartOffset
	{
		get
		{
			return BwEnfopSsSi;
		}
		set
		{
			BwEnfopSsSi = value;
			OnPropertyChanged("StartOffset");
		}
	}

	public double EndOffset
	{
		get
		{
			return auBnfkpWIxe;
		}
		set
		{
			auBnfkpWIxe = value;
			OnPropertyChanged("EndOffset");
		}
	}

	public string ShapeType
	{
		get
		{
			return AthnfA8CDiq;
		}
		set
		{
			AthnfA8CDiq = value;
			OnPropertyChanged("ShapeType");
		}
	}

	public string DisplayName => $"{Direction} - {Diameter}@{Spacing} (n={Quantity})";

	private static double pXbnfSZJS2F(string string_3)
	{
		if (string.IsNullOrEmpty(string_3))
		{
			return 16.0;
		}
		if (!double.TryParse(Regex.Match(string_3, "\\d+").Value, out var result))
		{
			return 16.0;
		}
		return result;
	}

	public FoundationRebarSetting rnZnfWLw1mo()
	{
		return new FoundationRebarSetting
		{
			Layer = Layer,
			IsEnabled = IsEnabled,
			Direction = Direction,
			Diameter = Diameter,
			Spacing = Spacing,
			Quantity = Quantity,
			WingQuantity = WingQuantity,
			DeepQuantity = DeepQuantity,
			ActualSpacing = ActualSpacing,
			BendEnabled = BendEnabled,
			BendLength = BendLength,
			BendLengthInner = BendLengthInner,
			StartOffset = StartOffset,
			EndOffset = EndOffset,
			ShapeType = ShapeType
		};
	}

	internal static bool WurpkUhF4XuUgOQVWmvv()
	{
		return UtLesjhFEmjTJUHuRb7h == null;
	}
}
