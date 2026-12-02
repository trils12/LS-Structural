using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public class EtabsApiCallException : EtabsConnectorException
{
	[CompilerGenerated]
	private readonly string fK2jhHhfxOO;

	[CompilerGenerated]
	private readonly int tyZjhUagVMO;

	internal static object dji3Kl6y7FblRIPisELZ;

	public string Operation
	{
		[CompilerGenerated]
		get
		{
			return fK2jhHhfxOO;
		}
	}

	public int ReturnCode
	{
		[CompilerGenerated]
		get
		{
			return tyZjhUagVMO;
		}
	}

	public EtabsApiCallException(string string_1, int int_1)
		: base($"Lenh ETABS API '{string_1}' that bai voi ma loi: {int_1}")
	{
		fK2jhHhfxOO = string_1;
		tyZjhUagVMO = int_1;
	}

	internal static bool BUtr0L6yOLr63EePuChO()
	{
		return dji3Kl6y7FblRIPisELZ == null;
	}
}
