using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class HtSteelFailuresPreprocessor : IFailuresPreprocessor
{
	private static object pu8w1vQWl7YtVMa3rG2U;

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

	public static void WCAMHEVbJsJ(Transaction transaction_0)
	{
		FailureHandlingOptions failureHandlingOptions = transaction_0.GetFailureHandlingOptions();
		failureHandlingOptions.SetFailuresPreprocessor(new HtSteelFailuresPreprocessor());
		transaction_0.SetFailureHandlingOptions(failureHandlingOptions);
	}

	internal static bool lvlYTqQWMvW0ca31QiGG()
	{
		return pu8w1vQWl7YtVMa3rG2U == null;
	}
}
