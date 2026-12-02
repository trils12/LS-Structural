using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Column.Marks;

public class ColumnMarkFailuresPreprocessor : IFailuresPreprocessor
{
	private static object BIcVBJwNGUXlAfhqcSSF;

	public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
	{
		failuresAccessor_0.DeleteAllWarnings();
		return FailureProcessingResult.Continue;
	}

	internal static bool YDXRNLwNhxF5rskFdp2L()
	{
		return BIcVBJwNGUXlAfhqcSSF == null;
	}
}
