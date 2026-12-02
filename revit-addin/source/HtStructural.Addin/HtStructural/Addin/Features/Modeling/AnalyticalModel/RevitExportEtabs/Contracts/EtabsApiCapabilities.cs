using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public class EtabsApiCapabilities
{
	[CompilerGenerated]
	private bool lIOjBZVOSUT = true;

	[CompilerGenerated]
	private bool KaYjBPjZ6y9 = true;

	[CompilerGenerated]
	private bool YiEjBR3Rp7j = true;

	[CompilerGenerated]
	private bool znGjBJCowmb = true;

	[CompilerGenerated]
	private bool lVMjBDpNPux = true;

	[CompilerGenerated]
	private bool UeLjBbb53wH = true;

	internal static object CvQuEF6IFWQI55E1S1GL;

	public bool SupportsAttachByProcessId
	{
		[CompilerGenerated]
		get
		{
			return lIOjBZVOSUT;
		}
		[CompilerGenerated]
		set
		{
			lIOjBZVOSUT = value;
		}
	}

	public bool SupportsDatabaseTables
	{
		[CompilerGenerated]
		get
		{
			return KaYjBPjZ6y9;
		}
		[CompilerGenerated]
		set
		{
			KaYjBPjZ6y9 = value;
		}
	}

	public bool SupportsSectionCutApi
	{
		[CompilerGenerated]
		get
		{
			return YiEjBR3Rp7j;
		}
		[CompilerGenerated]
		set
		{
			YiEjBR3Rp7j = value;
		}
	}

	public bool SupportsModernRuntime
	{
		[CompilerGenerated]
		get
		{
			return znGjBJCowmb;
		}
		[CompilerGenerated]
		set
		{
			znGjBJCowmb = value;
		}
	}

	public bool SupportsMultipleInstanceSelection
	{
		[CompilerGenerated]
		get
		{
			return lVMjBDpNPux;
		}
		[CompilerGenerated]
		set
		{
			lVMjBDpNPux = value;
		}
	}

	public bool SupportsNewDesignApi
	{
		[CompilerGenerated]
		get
		{
			return UeLjBbb53wH;
		}
		[CompilerGenerated]
		set
		{
			UeLjBbb53wH = value;
		}
	}

	public static EtabsApiCapabilities jNAjBT7754R()
	{
		return new EtabsApiCapabilities
		{
			SupportsAttachByProcessId = true,
			SupportsDatabaseTables = true,
			SupportsSectionCutApi = true,
			SupportsModernRuntime = true,
			SupportsMultipleInstanceSelection = true,
			SupportsNewDesignApi = true
		};
	}

	public static EtabsApiCapabilities OnpjB3Jq0NL()
	{
		return new EtabsApiCapabilities
		{
			SupportsAttachByProcessId = false,
			SupportsDatabaseTables = false,
			SupportsSectionCutApi = false,
			SupportsModernRuntime = false,
			SupportsMultipleInstanceSelection = false,
			SupportsNewDesignApi = false
		};
	}

	internal static bool PLQjOs6IYOESWLVs4BuU()
	{
		return CvQuEF6IFWQI55E1S1GL == null;
	}
}
