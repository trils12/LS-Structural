using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

public class SingleAngleTrussItem : INotifyPropertyChanged
{
	private SingleAngleTrussInput XQfMk1FIffB;

	private SingleAngleTrussCheckResult z32Mk7hhl0G;

	private bool UW2MkOFwVaq;

	private static object CjZyj2QEqReNuLG9jAFN;

	public bool IsSelected
	{
		get
		{
			return UW2MkOFwVaq;
		}
		set
		{
			UW2MkOFwVaq = value;
			i44Mku658Pl("IsSelected");
		}
	}

	public SingleAngleTrussInput Input
	{
		get
		{
			return XQfMk1FIffB;
		}
		set
		{
			XQfMk1FIffB = value;
			i44Mku658Pl("Input");
		}
	}

	public SingleAngleTrussCheckResult Result
	{
		get
		{
			return z32Mk7hhl0G;
		}
		set
		{
			z32Mk7hhl0G = value;
			i44Mku658Pl("Result");
			al4Mk5RghI8();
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

	public double LegBMm => Input.LegBMm;

	public double ThicknessTMm => Input.ThicknessTMm;

	public double AreaCm2 => Result.Props.GrossAreaCm2;

	public string ComboName => Input.ComboName;

	public double AxialForceNKn => Input.AxialForceNKn;

	public double Mu => Input.Mu;

	public double Length0M => Result.Length0M;

	public double RadiusIxCm => Result.Props.RadiusIxCm;

	public double RadiusIMinCm => Result.Props.RadiusIMinCm;

	public double LamMax => Result.LamMax;

	public double LamLimit => Result.LamLimit;

	public double Phi => Result.Phi;

	public double FsRatio => Result.FsRatio;

	public bool IsCheckPassed => Result.OverallState == SingleAngleTrussCheckState.Pass;

	public string CheckStatusText => Result.OverallText;

	public event PropertyChangedEventHandler PropertyChanged;

	public SingleAngleTrussItem()
	{
		XQfMk1FIffB = new SingleAngleTrussInput();
		z32Mk7hhl0G = new SingleAngleTrussCheckResult();
	}

	public void al4Mk5RghI8()
	{
		i44Mku658Pl("Name");
		i44Mku658Pl("ElementLabel");
		i44Mku658Pl("DisplayName");
		i44Mku658Pl("StationM");
		i44Mku658Pl("LengthM");
		i44Mku658Pl("LegBMm");
		i44Mku658Pl("ThicknessTMm");
		i44Mku658Pl("AreaCm2");
		i44Mku658Pl("ComboName");
		i44Mku658Pl("AxialForceNKn");
		i44Mku658Pl("Mu");
		i44Mku658Pl("Length0M");
		i44Mku658Pl("RadiusIxCm");
		i44Mku658Pl("RadiusIMinCm");
		i44Mku658Pl("LamMax");
		i44Mku658Pl("LamLimit");
		i44Mku658Pl("Phi");
		i44Mku658Pl("FsRatio");
		i44Mku658Pl("IsCheckPassed");
		i44Mku658Pl("CheckStatusText");
	}

	protected void i44Mku658Pl([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool HuPQT8QEgkSfn47Tfl0O()
	{
		return CjZyj2QEqReNuLG9jAFN == null;
	}
}
