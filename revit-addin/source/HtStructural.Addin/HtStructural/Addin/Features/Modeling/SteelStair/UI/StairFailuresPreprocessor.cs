using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

internal sealed class StairFailuresPreprocessor : IFailuresPreprocessor
{
	private static object oX1Q5PQZgJgu9MLJnPvQ;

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

	internal static bool ifLT6xQZamy3KwDHu0GE()
	{
		return oX1Q5PQZgJgu9MLJnPvQ == null;
	}
}
