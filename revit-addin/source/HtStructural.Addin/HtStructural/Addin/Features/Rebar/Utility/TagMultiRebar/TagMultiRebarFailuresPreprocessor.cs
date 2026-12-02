using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Utility.TagMultiRebar;

public class TagMultiRebarFailuresPreprocessor : IFailuresPreprocessor
{
	internal static object KjVIfawcu3WJ07OGDFQK;

	public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
	{
		foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
		{
			FailureDefinitionId failureDefinitionId = failureMessage.GetFailureDefinitionId();
			if (failureDefinitionId == BuiltInFailures.DimensionFailures.LinearConstraintNotParallel || failureDefinitionId == BuiltInFailures.DimensionFailures.CannotCreateDimensionNotParallel)
			{
				failuresAccessor_0.ResolveFailure(failureMessage);
			}
			else if (failureMessage.GetSeverity() == FailureSeverity.Warning)
			{
				failuresAccessor_0.DeleteWarning(failureMessage);
			}
		}
		return FailureProcessingResult.Continue;
	}

	internal static bool V7KkFWwc1aPiNj1HTvfu()
	{
		return KjVIfawcu3WJ07OGDFQK == null;
	}
}
