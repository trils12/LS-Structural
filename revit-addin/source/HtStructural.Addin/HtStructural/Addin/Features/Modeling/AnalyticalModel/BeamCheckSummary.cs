using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class BeamCheckSummary
{
	[CompilerGenerated]
	private BeamFlexureResult FOLjX3BXDkK;

	[CompilerGenerated]
	private BeamShearResult A7WjXZwDu6J;

	[CompilerGenerated]
	private CrackCheckResult oi3jXPkN77r;

	[CompilerGenerated]
	private BeamDeflectionResult LmLjXRfuNHM;

	internal static object fbl8k66W1onSFB5gdC3r;

	public BeamFlexureResult Flexure
	{
		[CompilerGenerated]
		get
		{
			return FOLjX3BXDkK;
		}
		[CompilerGenerated]
		set
		{
			FOLjX3BXDkK = value;
		}
	}

	public BeamShearResult Shear
	{
		[CompilerGenerated]
		get
		{
			return A7WjXZwDu6J;
		}
		[CompilerGenerated]
		set
		{
			A7WjXZwDu6J = value;
		}
	}

	public CrackCheckResult Crack
	{
		[CompilerGenerated]
		get
		{
			return oi3jXPkN77r;
		}
		[CompilerGenerated]
		set
		{
			oi3jXPkN77r = value;
		}
	}

	public BeamDeflectionResult Deflection
	{
		[CompilerGenerated]
		get
		{
			return LmLjXRfuNHM;
		}
		[CompilerGenerated]
		set
		{
			LmLjXRfuNHM = value;
		}
	}

	internal bool IsAllPass
	{
		get
		{
			BeamFlexureResult flexure = Flexure;
			if (flexure != null && flexure.IsPass)
			{
				BeamShearResult shear = Shear;
				if (shear != null && shear.IsPass)
				{
					CrackCheckResult crack = Crack;
					if (crack != null && crack.IsPass)
					{
						return Deflection?.IsPass ?? false;
					}
				}
			}
			return false;
		}
	}

	internal static bool TpyJLS6W7X4f6RSpuAyr()
	{
		return fbl8k66W1onSFB5gdC3r == null;
	}
}
