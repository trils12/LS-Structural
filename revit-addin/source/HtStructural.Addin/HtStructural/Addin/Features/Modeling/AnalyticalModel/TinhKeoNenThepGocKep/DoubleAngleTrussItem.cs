using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

public class DoubleAngleTrussItem : INotifyPropertyChanged
{
	private DoubleAngleTrussInput Q1jMdjEwU00;

	private DoubleAngleTrussCheckResult eF9MdNTJKqH;

	private bool qkmMdc50AKY;

	private static object MlPE8iQ45kP8A5giNMdv;

	public bool IsSelected
	{
		get
		{
			return qkmMdc50AKY;
		}
		set
		{
			qkmMdc50AKY = value;
			KfXMdmGn3k7("IsSelected");
		}
	}

	public DoubleAngleTrussInput Input
	{
		get
		{
			return Q1jMdjEwU00;
		}
		set
		{
			Q1jMdjEwU00 = value;
			KfXMdmGn3k7("Input");
		}
	}

	public DoubleAngleTrussCheckResult Result
	{
		get
		{
			return eF9MdNTJKqH;
		}
		set
		{
			eF9MdNTJKqH = value;
			KfXMdmGn3k7("Result");
			bS4MdxVrR7D();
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

	public double LegHMm => Input.LegHMm;

	public double ThicknessTMm => Input.ThicknessTMm;

	public double GussetDeltaMm => Input.GussetDeltaMm;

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

	public bool IsCheckPassed => Result.OverallState == DoubleAngleTrussCheckState.Pass;

	public string CheckStatusText => Result.OverallText;

	public event PropertyChangedEventHandler PropertyChanged;

	public DoubleAngleTrussItem()
	{
		Q1jMdjEwU00 = new DoubleAngleTrussInput();
		eF9MdNTJKqH = new DoubleAngleTrussCheckResult();
	}

	public void bS4MdxVrR7D()
	{
		KfXMdmGn3k7("Name");
		KfXMdmGn3k7("ElementLabel");
		KfXMdmGn3k7("DisplayName");
		KfXMdmGn3k7("StationM");
		KfXMdmGn3k7("LengthM");
		KfXMdmGn3k7("LegBMm");
		KfXMdmGn3k7("LegHMm");
		KfXMdmGn3k7("ThicknessTMm");
		KfXMdmGn3k7("GussetDeltaMm");
		KfXMdmGn3k7("AreaCm2");
		KfXMdmGn3k7("ComboName");
		KfXMdmGn3k7("AxialForceNKn");
		KfXMdmGn3k7("MuX");
		KfXMdmGn3k7("LengthXM");
		KfXMdmGn3k7("MuY");
		KfXMdmGn3k7("LengthYM");
		KfXMdmGn3k7("RadiusIxCm");
		KfXMdmGn3k7("RadiusIyCm");
		KfXMdmGn3k7("LamX");
		KfXMdmGn3k7("LamY");
		KfXMdmGn3k7("LamMax");
		KfXMdmGn3k7("LamLimit");
		KfXMdmGn3k7("Phi");
		KfXMdmGn3k7("FsRatio");
		KfXMdmGn3k7("IsCheckPassed");
		KfXMdmGn3k7("CheckStatusText");
	}

	protected void KfXMdmGn3k7([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool KYWLYeQ4ucMusDKEZVaQ()
	{
		return MlPE8iQ45kP8A5giNMdv == null;
	}
}
