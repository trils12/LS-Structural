using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class SuppressWarningsPreprocessor : IFailuresPreprocessor
{
	private static object EmF2DJQYDP2Keo6OqkMv;

	public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
	{
		foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
		{
			if (failureMessage.GetSeverity() == FailureSeverity.Warning)
			{
				failuresAccessor_0.DeleteWarning(failureMessage);
			}
		}
		return FailureProcessingResult.Continue;
	}

	internal static bool Cxwe7HQYbfCegwCknTqv()
	{
		return EmF2DJQYDP2Keo6OqkMv == null;
	}
}
