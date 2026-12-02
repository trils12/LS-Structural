
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public static class EtabsApiResultChecker
{
	internal static object GJ1il36yEYRmirLqrXxE;

	public static void Check(int returnCode, string operation)
	{
		if (returnCode != 0)
		{
			throw new EtabsApiCallException(operation, returnCode);
		}
	}

	public static bool glVjhMGBlpT(int int_0)
	{
		return int_0 == 0;
	}

	internal static bool lFLh2i6y4UjlWg9kK9rE()
	{
		return GJ1il36yEYRmirLqrXxE == null;
	}
}
