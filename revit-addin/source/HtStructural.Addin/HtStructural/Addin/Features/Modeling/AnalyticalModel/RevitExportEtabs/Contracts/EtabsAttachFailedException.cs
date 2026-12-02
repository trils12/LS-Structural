using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public class EtabsAttachFailedException : EtabsConnectorException
{
	[CompilerGenerated]
	private readonly int? YNBjGzr9mDB;

	[CompilerGenerated]
	private readonly string CnFjhVcJ6OF;

	public int? ProcessId
	{
		[CompilerGenerated]
		get
		{
			return YNBjGzr9mDB;
		}
	}

	public string TargetPath
	{
		[CompilerGenerated]
		get
		{
			return CnFjhVcJ6OF;
		}
	}

	public EtabsAttachFailedException(string string_1, int? nullable_1 = null, string string_2 = null, Exception exception_0 = null)
		: base(string_1, exception_0)
	{
		YNBjGzr9mDB = nullable_1;
		CnFjhVcJ6OF = string_2;
	}
}
