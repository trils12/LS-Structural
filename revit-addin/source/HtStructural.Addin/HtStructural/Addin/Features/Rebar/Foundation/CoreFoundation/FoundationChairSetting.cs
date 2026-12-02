using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationChairSetting : ObservableObject
{
	private string us2nIMgOPG2 = "U";

	private string EopnI9NiivO = "D10";

	private double z2snIxv9lhk;

	private bool EtonIm6Tqq4 = true;

	private double GaKnIjX97Tb = 300.0;

	private double OeNnINFt59M = 1000.0;

	private double SQJnIccF2cg = 1000.0;

	private double dg4nITRUWNR = 100.0;

	private bool yc3nI3W5j7m;

	private bool IQSnIZSHOpB = true;

	private static object tXTe0xhFY1CsqdsxxNDR;

	public string Shape
	{
		get
		{
			return us2nIMgOPG2;
		}
		set
		{
			us2nIMgOPG2 = value;
			OnPropertyChanged("Shape");
		}
	}

	public string Diameter
	{
		get
		{
			return EopnI9NiivO;
		}
		set
		{
			EopnI9NiivO = value;
			OnPropertyChanged("Diameter");
		}
	}

	public bool IsAutoHeight
	{
		get
		{
			return EtonIm6Tqq4;
		}
		set
		{
			EtonIm6Tqq4 = value;
			OnPropertyChanged("IsAutoHeight");
		}
	}

	public double Height
	{
		get
		{
			return z2snIxv9lhk;
		}
		set
		{
			z2snIxv9lhk = value;
			if (value <= 0.0)
			{
				EtonIm6Tqq4 = true;
			}
			OnPropertyChanged("Height");
		}
	}

	public double Width
	{
		get
		{
			return GaKnIjX97Tb;
		}
		set
		{
			GaKnIjX97Tb = value;
			OnPropertyChanged("Width");
		}
	}

	public double SpacingX
	{
		get
		{
			return OeNnINFt59M;
		}
		set
		{
			OeNnINFt59M = value;
			OnPropertyChanged("SpacingX");
		}
	}

	public double SpacingY
	{
		get
		{
			return SQJnIccF2cg;
		}
		set
		{
			SQJnIccF2cg = value;
			OnPropertyChanged("SpacingY");
		}
	}

	public double BendLength
	{
		get
		{
			return dg4nITRUWNR;
		}
		set
		{
			dg4nITRUWNR = value;
			OnPropertyChanged("BendLength");
		}
	}

	public bool BendEnabled
	{
		get
		{
			return yc3nI3W5j7m;
		}
		set
		{
			yc3nI3W5j7m = value;
			OnPropertyChanged("BendEnabled");
		}
	}

	public bool IsEnabled
	{
		get
		{
			return IQSnIZSHOpB;
		}
		set
		{
			IQSnIZSHOpB = value;
			OnPropertyChanged("IsEnabled");
		}
	}

	public FoundationChairSetting kn7nIlwQIQb()
	{
		return new FoundationChairSetting
		{
			Shape = Shape,
			Diameter = Diameter,
			Height = Height,
			IsAutoHeight = IsAutoHeight,
			Width = Width,
			SpacingX = SpacingX,
			SpacingY = SpacingY,
			BendLength = BendLength,
			BendEnabled = BendEnabled,
			IsEnabled = IsEnabled
		};
	}

	internal static bool OX0fUfhFd7DIxPvncuAx()
	{
		return tXTe0xhFY1CsqdsxxNDR == null;
	}
}
