using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class RebarOutsideHostFailureSuppressor : IFailuresPreprocessor
{
	private static object dTJYhRwjLPhekrrmupwk;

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

	internal static bool pDtYV8wjCgvy2PjdSqOy()
	{
		return dTJYhRwjLPhekrrmupwk == null;
	}
}
