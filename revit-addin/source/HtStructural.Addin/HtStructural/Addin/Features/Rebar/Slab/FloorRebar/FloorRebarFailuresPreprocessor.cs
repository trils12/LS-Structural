using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

public class FloorRebarFailuresPreprocessor : IFailuresPreprocessor
{
	internal static object f3mG0Kwn4icspkcMDtn4;

	public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
	{
		foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
		{
			if (failureMessage.GetFailureDefinitionId() == BuiltInFailures.RebarFailures.RebarShapeFailure || failureMessage.GetDescriptionText().ToLower().Contains("host"))
			{
				failuresAccessor_0.DeleteWarning(failureMessage);
			}
		}
		return FailureProcessingResult.Continue;
	}

	internal static bool xM9CvYwnouxit6TaiAJp()
	{
		return f3mG0Kwn4icspkcMDtn4 == null;
	}
}
