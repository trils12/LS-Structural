using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Unsorted;

public class EtabsBridgeResponse
{
	[CompilerGenerated]
	private string VZHjBLOJ2GU = string.Empty;

	[CompilerGenerated]
	private bool udYjBCbVH7N;

	[CompilerGenerated]
	private string zctjBih29dL = string.Empty;

	[CompilerGenerated]
	private string nLBjBesWNyP = string.Empty;

	[CompilerGenerated]
	private string AdIjBl1i6qQ = string.Empty;

	internal static object SgeX2Y6I1DaD44oLZL6o;

	public string RequestId
	{
		[CompilerGenerated]
		get
		{
			return VZHjBLOJ2GU;
		}
		[CompilerGenerated]
		set
		{
			VZHjBLOJ2GU = value;
		}
	}

	public bool Success
	{
		[CompilerGenerated]
		get
		{
			return udYjBCbVH7N;
		}
		[CompilerGenerated]
		set
		{
			udYjBCbVH7N = value;
		}
	}

	public string DataJson
	{
		[CompilerGenerated]
		get
		{
			return zctjBih29dL;
		}
		[CompilerGenerated]
		set
		{
			zctjBih29dL = value;
		}
	}

	public string ErrorCode
	{
		[CompilerGenerated]
		get
		{
			return nLBjBesWNyP;
		}
		[CompilerGenerated]
		set
		{
			nLBjBesWNyP = value;
		}
	}

	public string ErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return AdIjBl1i6qQ;
		}
		[CompilerGenerated]
		set
		{
			AdIjBl1i6qQ = value;
		}
	}

	public static EtabsBridgeResponse Ok(string requestId, string dataJson = "")
	{
		return new EtabsBridgeResponse
		{
			RequestId = requestId,
			Success = true,
			DataJson = dataJson
		};
	}

	public static EtabsBridgeResponse Fail(string requestId, string errorCode, string errorMessage)
	{
		return new EtabsBridgeResponse
		{
			RequestId = requestId,
			Success = false,
			ErrorCode = errorCode,
			ErrorMessage = errorMessage
		};
	}

	internal static bool AGXcrd6I7Ob0ICPAEJER()
	{
		return SgeX2Y6I1DaD44oLZL6o == null;
	}
}
