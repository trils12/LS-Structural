using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

internal class WallLoadFailuresPreprocessor : IFailuresPreprocessor
{
	internal static object sVQaxpQdNsladB63CnWo;

	public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
	{
		IList<FailureMessageAccessor> failureMessages = failuresAccessor_0.GetFailureMessages();
		if (failureMessages.Count == 0)
		{
			return FailureProcessingResult.Continue;
		}
		foreach (FailureMessageAccessor item in failureMessages)
		{
			if (item.GetSeverity() == FailureSeverity.Warning)
			{
				failuresAccessor_0.DeleteWarning(item);
			}
		}
		return FailureProcessingResult.Continue;
	}

	internal static bool myp1kjQdcGtTwlPUppaZ()
	{
		return sVQaxpQdNsladB63CnWo == null;
	}
}
