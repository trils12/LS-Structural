using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public class EtabsModelInfo
{
	[CompilerGenerated]
	private string w80jBWlfEHx = string.Empty;

	[CompilerGenerated]
	private string iBXjB8P5pkN = "kN_m_C";

	[CompilerGenerated]
	private bool HeDjB51t4Eu;

	[CompilerGenerated]
	private Version kiJjBui1GAM = new Version(0, 0);

	private static object ssNaVN6yHCmvmR1mw0Xn;

	public string FilePath
	{
		[CompilerGenerated]
		get
		{
			return w80jBWlfEHx;
		}
		[CompilerGenerated]
		set
		{
			w80jBWlfEHx = value;
		}
	}

	public string FileName
	{
		get
		{
			if (!string.IsNullOrEmpty(FilePath))
			{
				return Path.GetFileName(FilePath);
			}
			return string.Empty;
		}
	}

	public string Directory
	{
		get
		{
			if (string.IsNullOrEmpty(FilePath))
			{
				return string.Empty;
			}
			return Path.GetDirectoryName(FilePath);
		}
	}

	public string Units
	{
		[CompilerGenerated]
		get
		{
			return iBXjB8P5pkN;
		}
		[CompilerGenerated]
		set
		{
			iBXjB8P5pkN = value;
		}
	}

	public bool IsLocked
	{
		[CompilerGenerated]
		get
		{
			return HeDjB51t4Eu;
		}
		[CompilerGenerated]
		set
		{
			HeDjB51t4Eu = value;
		}
	}

	public Version EtabsVersion
	{
		[CompilerGenerated]
		get
		{
			return kiJjBui1GAM;
		}
		[CompilerGenerated]
		set
		{
			kiJjBui1GAM = value;
		}
	}

	internal static bool SFxpxC6yUS07INtpmpSt()
	{
		return ssNaVN6yHCmvmR1mw0Xn == null;
	}
}
