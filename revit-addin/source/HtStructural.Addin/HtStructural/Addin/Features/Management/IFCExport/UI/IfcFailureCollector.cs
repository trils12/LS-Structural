using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

internal sealed class IfcFailureCollector : IFailuresPreprocessor
{
	[CompilerGenerated]
	private readonly List<string> OD7L09SUnby = new List<string>();

	private static object vFmkoww81L8AeL9YtArj;

	public List<string> Messages
	{
		[CompilerGenerated]
		get
		{
			return OD7L09SUnby;
		}
	}

	public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
	{
		foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
		{
			Messages.Add(failureMessage.GetDescriptionText());
		}
		return FailureProcessingResult.Continue;
	}

	internal static bool IPQyUnw87LShjc4ns0iG()
	{
		return vFmkoww81L8AeL9YtArj == null;
	}
}
