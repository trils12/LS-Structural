using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal sealed class StairFailureCollector : IFailuresPreprocessor
{
	[CompilerGenerated]
	private readonly List<string> WYocdeKRVuO = new List<string>();

	[CompilerGenerated]
	private readonly List<string> Hc8cdlf87cw = new List<string>();

	internal static object RYj2IcrLeBJSoZGK9rsa;

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return WYocdeKRVuO;
		}
	}

	public List<string> Errors
	{
		[CompilerGenerated]
		get
		{
			return Hc8cdlf87cw;
		}
	}

	public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
	{
		foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
		{
			string item = failureMessage.GetDescriptionText() ?? "Revit không cung cấp mô tả lỗi.";
			if (failureMessage.GetSeverity() != FailureSeverity.Warning)
			{
				Errors.Add(item);
				continue;
			}
			Warnings.Add(item);
			failuresAccessor_0.DeleteWarning(failureMessage);
		}
		if (Errors.Count > 0)
		{
			return FailureProcessingResult.ProceedWithRollBack;
		}
		return FailureProcessingResult.Continue;
	}

	internal static bool CKJBvQrLluUd0FwfMbRe()
	{
		return RYj2IcrLeBJSoZGK9rsa == null;
	}
}
