using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public class ConnectionSample
{
	[CompilerGenerated]
	private readonly string zRPTPGaD2gJ;

	[CompilerGenerated]
	private readonly string G6ATPh9gyWs;

	[CompilerGenerated]
	private readonly string F6eTPwoUqKA;

	[CompilerGenerated]
	private readonly Func<ConnectionModel> txwTPQGb5qp;

	private static object z0eACArxlpmeLiPewJ40;

	public string Code
	{
		[CompilerGenerated]
		get
		{
			return zRPTPGaD2gJ;
		}
	}

	public string Category
	{
		[CompilerGenerated]
		get
		{
			return G6ATPh9gyWs;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return F6eTPwoUqKA;
		}
	}

	public Func<ConnectionModel> Factory
	{
		[CompilerGenerated]
		get
		{
			return txwTPQGb5qp;
		}
	}

	public string DisplayText => Code + ". " + Title;

	public ConnectionSample(string string_3, string string_4, string string_5, Func<ConnectionModel> func_1)
	{
		zRPTPGaD2gJ = string_3;
		G6ATPh9gyWs = string_4;
		F6eTPwoUqKA = string_5;
		txwTPQGb5qp = func_1;
	}

	public override string ToString()
	{
		return DisplayText;
	}

	internal static bool U60CADrxMis03oDbpcRy()
	{
		return z0eACArxlpmeLiPewJ40 == null;
	}
}
