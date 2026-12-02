using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

public class DimensionFailurePreprocessor : IFailuresPreprocessor
{
	private static object cm4xZnwhuYMM1PFGlErE;

	public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
	{
		IList<FailureMessageAccessor> failureMessages = failuresAccessor_0.GetFailureMessages();
		if (failureMessages.Count != 0)
		{
			bool flag = false;
			foreach (FailureMessageAccessor item in failureMessages)
			{
				if (item.GetFailureDefinitionId() == BuiltInFailures.DimensionFailures.DimensionReferencesInvalid || item.GetDescriptionText().ToLower().Contains("dimension"))
				{
					failuresAccessor_0.ResolveFailure(item);
					flag = true;
				}
			}
			if (!flag)
			{
				return FailureProcessingResult.Continue;
			}
			return FailureProcessingResult.ProceedWithCommit;
		}
		return FailureProcessingResult.Continue;
	}

	internal static bool udEXsTwh1AGhgfwU5E9c()
	{
		return cm4xZnwhuYMM1PFGlErE == null;
	}
}
