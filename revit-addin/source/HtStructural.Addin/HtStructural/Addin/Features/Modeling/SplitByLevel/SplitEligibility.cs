using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

internal sealed class SplitEligibility
{
	public Level? OxjlbbxX5cf;

	public double BaseOffset;

	public Level? CN1lbvdL1LQ;

	public double TopOffset;

	public SplitSkipReason R5wlbBcJyMU;

	private static object dwZM4XQwmh7V8fqW4Q1P;

	public static SplitEligibility lc3lbD1aatA(SplitSkipReason splitSkipReason_1)
	{
		return new SplitEligibility
		{
			R5wlbBcJyMU = splitSkipReason_1
		};
	}

	internal static bool oSxOiJQwjBc0dP5in9Ts()
	{
		return dwZM4XQwmh7V8fqW4Q1P == null;
	}
}
