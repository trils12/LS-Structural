using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class TownhouseFailuresPreprocessor : IFailuresPreprocessor
{
	private static object jXOsl9Qrh0WwJ2syi1hK;

	public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
	{
		foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
		{
			switch (failureMessage.GetSeverity())
			{
			case FailureSeverity.Error:
				if (failureMessage.HasResolutions())
				{
					failuresAccessor_0.ResolveFailure(failureMessage);
				}
				break;
			case FailureSeverity.Warning:
				failuresAccessor_0.DeleteWarning(failureMessage);
				break;
			}
		}
		return FailureProcessingResult.Continue;
	}

	internal static bool PJQpXxQrwGsuK8urn3yh()
	{
		return jXOsl9Qrh0WwJ2syi1hK == null;
	}
}
