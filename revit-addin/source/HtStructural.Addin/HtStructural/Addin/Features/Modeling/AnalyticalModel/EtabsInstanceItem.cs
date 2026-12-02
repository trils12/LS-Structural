using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class EtabsInstanceItem
{
	[CompilerGenerated]
	private int IGHj0y9AS3A;

	[CompilerGenerated]
	private string PdWj0S4nWaC;

	private static object hfwyH968Csl6yPDhu0wB;

	public int Pid
	{
		[CompilerGenerated]
		get
		{
			return IGHj0y9AS3A;
		}
		[CompilerGenerated]
		set
		{
			IGHj0y9AS3A = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return PdWj0S4nWaC;
		}
		[CompilerGenerated]
		set
		{
			PdWj0S4nWaC = value;
		}
	}

	public string Display => $"{Title} (PID: {Pid})";

	internal static bool jp0ITG68i6IdhDH6oqP5()
	{
		return hfwyH968Csl6yPDhu0wB == null;
	}
}
