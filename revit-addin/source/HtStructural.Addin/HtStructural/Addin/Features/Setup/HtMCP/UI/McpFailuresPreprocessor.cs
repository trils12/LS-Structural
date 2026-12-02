using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

public class McpFailuresPreprocessor : IFailuresPreprocessor
{
	internal static object tvxM6dw7XK5LwaZDMYRP;

	public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
	{
		IList<FailureMessageAccessor> failureMessages = failuresAccessor_0.GetFailureMessages();
		bool flag = false;
		foreach (FailureMessageAccessor item in failureMessages)
		{
			switch (item.GetSeverity())
			{
			case FailureSeverity.Error:
			{
				FailureDefinitionId failureDefinitionId = item.GetFailureDefinitionId();
				string text = item.GetDescriptionText() ?? "";
				if (failureDefinitionId.Guid.ToString() == "c3b53fba-539c-469b-980b-df0e96024922" || text.ToLower().Contains("dimension") || text.ToLower().Contains("dim"))
				{
					if (item.HasResolutionOfType(FailureResolutionType.DeleteElements))
					{
						item.SetCurrentResolutionType(FailureResolutionType.DeleteElements);
						failuresAccessor_0.ResolveFailure(item);
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
				break;
			}
			case FailureSeverity.Warning:
				failuresAccessor_0.DeleteWarning(item);
				break;
			}
		}
		if (flag)
		{
			return FailureProcessingResult.ProceedWithRollBack;
		}
		return FailureProcessingResult.Continue;
	}

	internal static bool S8N93Vw70XdVTS4aLYCr()
	{
		return tvxM6dw7XK5LwaZDMYRP == null;
	}
}
