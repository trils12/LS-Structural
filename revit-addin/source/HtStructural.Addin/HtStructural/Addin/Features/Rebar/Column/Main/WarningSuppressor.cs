using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

internal class WarningSuppressor : IFailuresPreprocessor
{
	internal static object K1eAKSwImbBa7YdIQvA3;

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

	internal static bool QVOiRVwIjljiYVNfZ6Pm()
	{
		return K1eAKSwImbBa7YdIQvA3 == null;
	}
}
