using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

public class SteelPipeTrussItem : INotifyPropertyChanged
{
	private SteelPipeTrussInput sR9MzW13Vlt;

	private SteelPipeTrussCheckResult w8pMz8t7ZM6;

	private bool YE3Mz5tW7NZ;

	internal static object xkxsVwQoID7UnlFnfetA;

	public bool IsSelected
	{
		get
		{
			return YE3Mz5tW7NZ;
		}
		set
		{
			YE3Mz5tW7NZ = value;
			ssBMzSIonJB("IsSelected");
		}
	}

	public SteelPipeTrussInput Input
	{
		get
		{
			return sR9MzW13Vlt;
		}
		set
		{
			sR9MzW13Vlt = value;
			ssBMzSIonJB("Input");
		}
	}

	public SteelPipeTrussCheckResult Result
	{
		get
		{
			return w8pMz8t7ZM6;
		}
		set
		{
			w8pMz8t7ZM6 = value;
			ssBMzSIonJB("Result");
			nqmMzypGJta();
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

	public double OuterDiameterDMm => Input.OuterDiameterDMm;

	public double ThicknessTMm => Input.ThicknessTMm;

	public double AreaCm2 => Result.Props.GrossAreaCm2;

	public string ComboName => Input.ComboName;

	public double AxialForceNKn => Input.AxialForceNKn;

	public double MuX => Input.MuX;

	public double LengthXM => Result.LengthXM;

	public double MuY => Input.MuY;

	public double LengthYM => Result.LengthYM;

	public double RadiusICm => Result.Props.RadiusICm;

	public double LamX => Result.LamX;

	public double LamY => Result.LamY;

	public double LamMax => Result.LamMax;

	public double LamLimit => Result.LamLimit;

	public double Phi => Result.Phi;

	public double FsRatio => Result.FsRatio;

	public bool IsCheckPassed => Result.OverallState == SteelPipeTrussCheckState.Pass;

	public string CheckStatusText => Result.OverallText;

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelPipeTrussItem()
	{
		sR9MzW13Vlt = new SteelPipeTrussInput();
		w8pMz8t7ZM6 = new SteelPipeTrussCheckResult();
	}

	public void nqmMzypGJta()
	{
		ssBMzSIonJB("Name");
		ssBMzSIonJB("ElementLabel");
		ssBMzSIonJB("DisplayName");
		ssBMzSIonJB("StationM");
		ssBMzSIonJB("LengthM");
		ssBMzSIonJB("OuterDiameterDMm");
		ssBMzSIonJB("ThicknessTMm");
		ssBMzSIonJB("AreaCm2");
		ssBMzSIonJB("ComboName");
		ssBMzSIonJB("AxialForceNKn");
		ssBMzSIonJB("MuX");
		ssBMzSIonJB("LengthXM");
		ssBMzSIonJB("MuY");
		ssBMzSIonJB("LengthYM");
		ssBMzSIonJB("RadiusICm");
		ssBMzSIonJB("LamX");
		ssBMzSIonJB("LamY");
		ssBMzSIonJB("LamMax");
		ssBMzSIonJB("LamLimit");
		ssBMzSIonJB("Phi");
		ssBMzSIonJB("FsRatio");
		ssBMzSIonJB("IsCheckPassed");
		ssBMzSIonJB("CheckStatusText");
	}

	protected void ssBMzSIonJB([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool C0KbSuQoyYedZISvNq6j()
	{
		return xkxsVwQoID7UnlFnfetA == null;
	}
}
