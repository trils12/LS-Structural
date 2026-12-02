using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public class EtabsInstallationInfo
{
	[CompilerGenerated]
	private string pB5jBGyrbRM = string.Empty;

	[CompilerGenerated]
	private string qQ4jBhEywQ3 = string.Empty;

	[CompilerGenerated]
	private Version WX6jBwcQwku = new Version(0, 0);

	[CompilerGenerated]
	private string UDQjBQRncvS = string.Empty;

	[CompilerGenerated]
	private bool vkhjB64HFns;

	internal static object ALg1QR6Ip4HEvIGgWeOc;

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return pB5jBGyrbRM;
		}
		[CompilerGenerated]
		set
		{
			pB5jBGyrbRM = value;
		}
	}

	public string ExePath
	{
		[CompilerGenerated]
		get
		{
			return qQ4jBhEywQ3;
		}
		[CompilerGenerated]
		set
		{
			qQ4jBhEywQ3 = value;
		}
	}

	public Version Version
	{
		[CompilerGenerated]
		get
		{
			return WX6jBwcQwku;
		}
		[CompilerGenerated]
		set
		{
			WX6jBwcQwku = value;
		}
	}

	public string ApiAssemblyPath
	{
		[CompilerGenerated]
		get
		{
			return UDQjBQRncvS;
		}
		[CompilerGenerated]
		set
		{
			UDQjBQRncvS = value;
		}
	}

	public bool IsLegacy
	{
		[CompilerGenerated]
		get
		{
			return vkhjB64HFns;
		}
		[CompilerGenerated]
		set
		{
			vkhjB64HFns = value;
		}
	}

	public override string ToString()
	{
		return DisplayName ?? ExePath;
	}

	internal static bool Bwn6aS6It4eV4QsT1LYK()
	{
		return ALg1QR6Ip4HEvIGgWeOc == null;
	}
}
