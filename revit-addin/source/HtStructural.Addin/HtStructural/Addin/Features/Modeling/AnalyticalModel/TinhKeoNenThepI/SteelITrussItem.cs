using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

public class SteelITrussItem : INotifyPropertyChanged
{
	private SteelITrussInput Q06MEZQkg7g;

	private SteelITrussCheckResult SaoMEPxQyYs;

	private bool e9ZMERyEC01;

	private static object tV5A9sQK4cDxlCWVmkRm;

	public bool IsSelected
	{
		get
		{
			return e9ZMERyEC01;
		}
		set
		{
			e9ZMERyEC01 = value;
			nu5ME3Iqb4M("IsSelected");
		}
	}

	public SteelITrussInput Input
	{
		get
		{
			return Q06MEZQkg7g;
		}
		set
		{
			Q06MEZQkg7g = value;
			nu5ME3Iqb4M("Input");
		}
	}

	public SteelITrussCheckResult Result
	{
		get
		{
			return SaoMEPxQyYs;
		}
		set
		{
			SaoMEPxQyYs = value;
			nu5ME3Iqb4M("Result");
			HisMETNoacP();
		}
	}

	public string Name => Input.SectionName;

	public string ElementLabel => Input.MemberLabel;

	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(ElementLabel))
			{
				return "Thanh #" + ElementLabel + " — " + Name;
			}
			return Name;
		}
	}

	public double StationM => Input.StationM;

	public double LengthM => Input.LengthM;

	public double HeightHMm => Input.HeightHMm;

	public double FlangeWidthBMm => Input.FlangeWidthBMm;

	public double WebThicknessTwMm => Input.WebThicknessTwMm;

	public double FlangeThicknessTfMm => Input.FlangeThicknessTfMm;

	public double AreaCm2 => Result.Props.GrossAreaCm2;

	public string ComboName => Input.ComboName;

	public double AxialForceNKn => Input.AxialForceNKn;

	public double MuX => Input.MuX;

	public double LengthXM => Result.LengthXM;

	public double MuY => Input.MuY;

	public double LengthYM => Result.LengthYM;

	public double RadiusIxCm => Result.Props.RadiusIxCm;

	public double RadiusIyCm => Result.Props.RadiusIyCm;

	public double LamX => Result.LamX;

	public double LamY => Result.LamY;

	public double LamMax => Result.LamMax;

	public double LamLimit => Result.LamLimit;

	public double PhiMin => Result.PhiMin;

	public double FsRatio => Result.FsRatio;

	public bool IsCheckPassed => Result.OverallState == SteelITrussCheckState.Pass;

	public string CheckStatusText => Result.OverallText;

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelITrussItem()
	{
		Q06MEZQkg7g = new SteelITrussInput();
		SaoMEPxQyYs = new SteelITrussCheckResult();
	}

	public void HisMETNoacP()
	{
		nu5ME3Iqb4M("Name");
		nu5ME3Iqb4M("ElementLabel");
		nu5ME3Iqb4M("DisplayName");
		nu5ME3Iqb4M("StationM");
		nu5ME3Iqb4M("LengthM");
		nu5ME3Iqb4M("HeightHMm");
		nu5ME3Iqb4M("FlangeWidthBMm");
		nu5ME3Iqb4M("WebThicknessTwMm");
		nu5ME3Iqb4M("FlangeThicknessTfMm");
		nu5ME3Iqb4M("AreaCm2");
		nu5ME3Iqb4M("ComboName");
		nu5ME3Iqb4M("AxialForceNKn");
		nu5ME3Iqb4M("MuX");
		nu5ME3Iqb4M("LengthXM");
		nu5ME3Iqb4M("MuY");
		nu5ME3Iqb4M("LengthYM");
		nu5ME3Iqb4M("RadiusIxCm");
		nu5ME3Iqb4M("RadiusIyCm");
		nu5ME3Iqb4M("LamX");
		nu5ME3Iqb4M("LamY");
		nu5ME3Iqb4M("LamMax");
		nu5ME3Iqb4M("LamLimit");
		nu5ME3Iqb4M("PhiMin");
		nu5ME3Iqb4M("FsRatio");
		nu5ME3Iqb4M("IsCheckPassed");
		nu5ME3Iqb4M("CheckStatusText");
	}

	protected void nu5ME3Iqb4M([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool ByypDFQKoEUkV1ubwSND()
	{
		return tV5A9sQK4cDxlCWVmkRm == null;
	}
}
