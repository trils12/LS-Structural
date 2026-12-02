using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public class RebarOutsideHostFailureSuppressorV2 : IFailuresPreprocessor
{
	private static object sF03JswTDpa6Waioi9H9;

	public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
	{
		foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
		{
			if (failureMessage.GetFailureDefinitionId().ToString().Contains("RebarOutsideHost"))
			{
				failuresAccessor_0.DeleteWarning(failureMessage);
			}
		}
		return FailureProcessingResult.Continue;
	}

	internal static bool YVp95MwTbpAhWyZx0HDv()
	{
		return sF03JswTDpa6Waioi9H9 == null;
	}
}
