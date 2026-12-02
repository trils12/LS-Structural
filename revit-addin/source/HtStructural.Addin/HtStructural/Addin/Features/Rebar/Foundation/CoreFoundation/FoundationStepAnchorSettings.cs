using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationStepAnchorSettings : ObservableObject
{
	private string EHNnyUWC6ap = "Multiplier";

	private double mI5nyLyQZGA = 40.0;

	private double A29nyCZ1eog = 600.0;

	private string km1nyiS8Rlx = "Multiplier";

	private double ULhnyeqfPwc = 40.0;

	private double PienylbaTwq = 480.0;

	private bool tocnyMnloFV = true;

	private string Kgqny9DlYpx = "D16";

	private double Cwenyx5CNUZ = 200.0;

	private double DBwnym0wGRe = 500.0;

	private string lE8nyju5fKL = "D14";

	private double bm8nyNQwn79 = 500.0;

	private bool yFfnycKfmbF = true;

	private static object i81sschYUMoKJVG7047X;

	public string StepAnchorMode
	{
		get
		{
			return EHNnyUWC6ap;
		}
		set
		{
			EHNnyUWC6ap = value;
			OnPropertyChanged("StepAnchorMode");
			OnPropertyChanged("IsStepMultiplierMode");
			OnPropertyChanged("IsStepFixedMode");
		}
	}

	public bool IsStepMultiplierMode => StepAnchorMode != "FixedLength";

	public bool IsStepFixedMode => StepAnchorMode == "FixedLength";

	public double StepTopDevelopmentMultiplier
	{
		get
		{
			return mI5nyLyQZGA;
		}
		set
		{
			mI5nyLyQZGA = Math.Max(0.0, value);
			OnPropertyChanged("StepTopDevelopmentMultiplier");
		}
	}

	public double StepTopFixedLength
	{
		get
		{
			return A29nyCZ1eog;
		}
		set
		{
			A29nyCZ1eog = Math.Max(0.0, value);
			OnPropertyChanged("StepTopFixedLength");
		}
	}

	public string PitAnchorMode
	{
		get
		{
			return km1nyiS8Rlx;
		}
		set
		{
			km1nyiS8Rlx = value;
			OnPropertyChanged("PitAnchorMode");
			OnPropertyChanged("IsPitMultiplierMode");
			OnPropertyChanged("IsPitFixedMode");
		}
	}

	public bool IsPitMultiplierMode => PitAnchorMode != "FixedLength";

	public bool IsPitFixedMode => PitAnchorMode == "FixedLength";

	public double PitDevelopmentMultiplier
	{
		get
		{
			return ULhnyeqfPwc;
		}
		set
		{
			ULhnyeqfPwc = Math.Max(0.0, value);
			OnPropertyChanged("PitDevelopmentMultiplier");
		}
	}

	public double PitFixedLength
	{
		get
		{
			return PienylbaTwq;
		}
		set
		{
			PienylbaTwq = Math.Max(0.0, value);
			OnPropertyChanged("PitFixedLength");
		}
	}

	public bool IsEnabled
	{
		get
		{
			return tocnyMnloFV;
		}
		set
		{
			tocnyMnloFV = value;
			OnPropertyChanged("IsEnabled");
		}
	}

	public string VerticalDiameter
	{
		get
		{
			return Kgqny9DlYpx;
		}
		set
		{
			Kgqny9DlYpx = value;
			OnPropertyChanged("VerticalDiameter");
		}
	}

	public double VerticalSpacing
	{
		get
		{
			return Cwenyx5CNUZ;
		}
		set
		{
			Cwenyx5CNUZ = value;
			OnPropertyChanged("VerticalSpacing");
		}
	}

	public double VerticalAnchorLength
	{
		get
		{
			return DBwnym0wGRe;
		}
		set
		{
			DBwnym0wGRe = value;
			OnPropertyChanged("VerticalAnchorLength");
		}
	}

	public string HorizontalDiameter
	{
		get
		{
			return lE8nyju5fKL;
		}
		set
		{
			lE8nyju5fKL = value;
			OnPropertyChanged("HorizontalDiameter");
		}
	}

	public double HorizontalSpacing
	{
		get
		{
			return bm8nyNQwn79;
		}
		set
		{
			bm8nyNQwn79 = value;
			OnPropertyChanged("HorizontalSpacing");
		}
	}

	public bool ShowConcrete
	{
		get
		{
			return yFfnycKfmbF;
		}
		set
		{
			yFfnycKfmbF = value;
			OnPropertyChanged("ShowConcrete");
		}
	}

	public double ASbnynoloYc(double double_6)
	{
		if (!IsStepFixedMode || !(StepTopFixedLength > 0.0))
		{
			return Math.Round(((StepTopDevelopmentMultiplier <= 0.0) ? 40.0 : StepTopDevelopmentMultiplier) * double_6, 0);
		}
		return StepTopFixedLength;
	}

	public double hjQnyscGLQ6(double double_6)
	{
		if (!IsPitFixedMode || !(PitFixedLength > 0.0))
		{
			return Math.Round(((PitDevelopmentMultiplier <= 0.0) ? 40.0 : PitDevelopmentMultiplier) * double_6, 0);
		}
		return PitFixedLength;
	}

	public FoundationStepAnchorSettings vM0nyHi60Jh()
	{
		return new FoundationStepAnchorSettings
		{
			StepAnchorMode = StepAnchorMode,
			StepTopDevelopmentMultiplier = StepTopDevelopmentMultiplier,
			StepTopFixedLength = StepTopFixedLength,
			PitAnchorMode = PitAnchorMode,
			PitDevelopmentMultiplier = PitDevelopmentMultiplier,
			PitFixedLength = PitFixedLength,
			IsEnabled = IsEnabled,
			VerticalDiameter = VerticalDiameter,
			VerticalSpacing = VerticalSpacing,
			VerticalAnchorLength = VerticalAnchorLength,
			HorizontalDiameter = HorizontalDiameter,
			HorizontalSpacing = HorizontalSpacing,
			ShowConcrete = ShowConcrete
		};
	}

	internal static bool nIGP4jhYLOmh3YhLarUH()
	{
		return i81sschYUMoKJVG7047X == null;
	}
}
