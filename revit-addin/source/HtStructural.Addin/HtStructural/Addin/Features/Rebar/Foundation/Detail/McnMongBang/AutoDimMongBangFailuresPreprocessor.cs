using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongBang;

internal class AutoDimMongBangFailuresPreprocessor : IFailuresPreprocessor
{
	internal static object GN5iiFQsWY5KUGuQIuqD;

	public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
	{
		foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
		{
			if (failureMessage.GetSeverity() == FailureSeverity.Warning)
			{
				AutoDimMongBangService.Log($"[RevitWarning] {failureMessage.GetFailureDefinitionId().Guid}: {failureMessage.GetDescriptionText()}");
				failuresAccessor_0.DeleteWarning(failureMessage);
			}
		}
		return FailureProcessingResult.Continue;
	}

	internal static bool qDhw4OQs81N09dhiuZrF()
	{
		return GN5iiFQsWY5KUGuQIuqD == null;
	}
}
