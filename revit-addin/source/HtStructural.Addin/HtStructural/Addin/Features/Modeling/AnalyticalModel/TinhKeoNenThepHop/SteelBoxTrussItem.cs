using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

public class SteelBoxTrussItem : INotifyPropertyChanged
{
	private SteelBoxTrussInput NFD9HNSxZCg;

	private SteelBoxTrussCheckResult FR89HcapewT;

	private bool sdS9HTcqgDy;

	internal static object whSu2EQkrwtj8kqXyqQx;

	public bool IsSelected
	{
		get
		{
			return sdS9HTcqgDy;
		}
		set
		{
			sdS9HTcqgDy = value;
			FlG9HjAv0pC("IsSelected");
		}
	}

	public SteelBoxTrussInput Input
	{
		get
		{
			return NFD9HNSxZCg;
		}
		set
		{
			NFD9HNSxZCg = value;
			FlG9HjAv0pC("Input");
		}
	}

	public SteelBoxTrussCheckResult Result
	{
		get
		{
			return FR89HcapewT;
		}
		set
		{
			FR89HcapewT = value;
			FlG9HjAv0pC("Result");
			qlV9Hm1JACQ();
		}
	}

	public string Name => Input.SectionName;

	public string ElementLabel => Input.MemberLabel;

	public string DisplayName
	{
		get
		{
			if (string.IsNullOrWhiteSpace(ElementLabel))
			{
				return Name;
			}
			return "Thanh #" + ElementLabel + " — " + Name;
		}
	}

	public double StationM => Input.StationM;

	public double LengthM => Input.LengthM;

	public double WidthBMm => Input.WidthBMm;

	public double HeightHMm => Input.HeightHMm;

	public double ThicknessTMm => Input.ThicknessTMm;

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

	public double Phi => Result.Phi;

	public double FsRatio => Result.FsRatio;

	public bool IsCheckPassed => Result.OverallState == SteelBoxTrussCheckState.Pass;

	public string CheckStatusText => Result.OverallText;

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelBoxTrussItem()
	{
		NFD9HNSxZCg = new SteelBoxTrussInput();
		FR89HcapewT = new SteelBoxTrussCheckResult();
	}

	public void qlV9Hm1JACQ()
	{
		FlG9HjAv0pC("Name");
		FlG9HjAv0pC("ElementLabel");
		FlG9HjAv0pC("DisplayName");
		FlG9HjAv0pC("StationM");
		FlG9HjAv0pC("LengthM");
		FlG9HjAv0pC("WidthBMm");
		FlG9HjAv0pC("HeightHMm");
		FlG9HjAv0pC("ThicknessTMm");
		FlG9HjAv0pC("AreaCm2");
		FlG9HjAv0pC("ComboName");
		FlG9HjAv0pC("AxialForceNKn");
		FlG9HjAv0pC("MuX");
		FlG9HjAv0pC("LengthXM");
		FlG9HjAv0pC("MuY");
		FlG9HjAv0pC("LengthYM");
		FlG9HjAv0pC("RadiusIxCm");
		FlG9HjAv0pC("RadiusIyCm");
		FlG9HjAv0pC("LamX");
		FlG9HjAv0pC("LamY");
		FlG9HjAv0pC("LamMax");
		FlG9HjAv0pC("LamLimit");
		FlG9HjAv0pC("Phi");
		FlG9HjAv0pC("FsRatio");
		FlG9HjAv0pC("IsCheckPassed");
		FlG9HjAv0pC("CheckStatusText");
	}

	protected void FlG9HjAv0pC([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool yx7ZZxQkXe0vinPlfMpa()
	{
		return whSu2EQkrwtj8kqXyqQx == null;
	}
}
