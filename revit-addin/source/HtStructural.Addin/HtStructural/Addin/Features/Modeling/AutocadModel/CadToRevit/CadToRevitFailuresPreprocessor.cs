using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToRevit;

public class CadToRevitFailuresPreprocessor : IFailuresPreprocessor
{
	internal static object jeFHKZrVCnJBPRrkmrKw;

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

	internal static bool LacfCLrVi5kv80tAynPe()
	{
		return jeFHKZrVCnJBPRrkmrKw == null;
	}
}
