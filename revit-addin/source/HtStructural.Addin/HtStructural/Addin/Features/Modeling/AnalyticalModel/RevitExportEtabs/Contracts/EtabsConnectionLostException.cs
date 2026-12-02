using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public class EtabsConnectionLostException : EtabsConnectorException
{
	[CompilerGenerated]
	private readonly int Vp3jhi9FxGb;

	internal static object ExtRpB6ygPn2t5EsV870;

	public int ProcessId
	{
		[CompilerGenerated]
		get
		{
			return Vp3jhi9FxGb;
		}
	}

	public EtabsConnectionLostException(int int_1)
		: base($"Ket noi toi tien trinh ETABS (PID {int_1}) da bi gian doan.")
	{
		Vp3jhi9FxGb = int_1;
	}

	internal static bool o6PCeO6yaVsC73i7JHCZ()
	{
		return ExtRpB6ygPn2t5EsV870 == null;
	}
}
