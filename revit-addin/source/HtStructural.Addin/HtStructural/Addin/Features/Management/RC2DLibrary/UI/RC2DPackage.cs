using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

public sealed class RC2DPackage
{
	[CompilerGenerated]
	private RC2DPackageManifest VIXLIm3r1eg = new RC2DPackageManifest();

	[CompilerGenerated]
	private List<RC2DComponentInfo> HZHLIjO3JmI = new List<RC2DComponentInfo>();

	[CompilerGenerated]
	private readonly Dictionary<string, RC2DSharedParameter> X1wLINpNbno = new Dictionary<string, RC2DSharedParameter>(StringComparer.Ordinal);

	[CompilerGenerated]
	private string UPMLIcbdQh5 = "";

	[CompilerGenerated]
	private RC2DBeamProfile Xc3LITCF1Xb = new RC2DBeamProfile();

	[CompilerGenerated]
	private readonly List<string> GX3LI3LQVks = new List<string>();

	private static object gK1wKOw5f6VvwRY62EId;

	public RC2DPackageManifest Manifest
	{
		[CompilerGenerated]
		get
		{
			return VIXLIm3r1eg;
		}
		[CompilerGenerated]
		set
		{
			VIXLIm3r1eg = value;
		}
	}

	public List<RC2DComponentInfo> Components
	{
		[CompilerGenerated]
		get
		{
			return HZHLIjO3JmI;
		}
		[CompilerGenerated]
		set
		{
			HZHLIjO3JmI = value;
		}
	}

	public Dictionary<string, RC2DSharedParameter> Parameters
	{
		[CompilerGenerated]
		get
		{
			return X1wLINpNbno;
		}
	}

	public string SharedParameterText
	{
		[CompilerGenerated]
		get
		{
			return UPMLIcbdQh5;
		}
		[CompilerGenerated]
		set
		{
			UPMLIcbdQh5 = value;
		}
	}

	public RC2DBeamProfile BeamProfile
	{
		[CompilerGenerated]
		get
		{
			return Xc3LITCF1Xb;
		}
		[CompilerGenerated]
		set
		{
			Xc3LITCF1Xb = value;
		}
	}

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return GX3LI3LQVks;
		}
	}

	internal static bool jkgi0uw5I52971TP6s0o()
	{
		return gK1wKOw5f6VvwRY62EId == null;
	}
}
