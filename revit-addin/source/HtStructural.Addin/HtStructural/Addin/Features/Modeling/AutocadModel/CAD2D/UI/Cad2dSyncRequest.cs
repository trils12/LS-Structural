using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

public sealed class Cad2dSyncRequest
{
	[CompilerGenerated]
	private CadProjectState T8ucINxDmv9;

	[CompilerGenerated]
	private string XMGcIcAQqyA;

	[CompilerGenerated]
	private CadSource HrccITamrnS;

	[CompilerGenerated]
	private string IlwcI3e4oNI;

	[CompilerGenerated]
	private List<Cad2dSyncPlanItem> O9dcIZAfR44;

	[CompilerGenerated]
	private Dictionary<string, string> FHqcIPrI4sZ = new Dictionary<string, string>();

	internal static object E7eI9SrsojQvewmjn9vd;

	public CadProjectState State
	{
		[CompilerGenerated]
		get
		{
			return T8ucINxDmv9;
		}
		[CompilerGenerated]
		set
		{
			T8ucINxDmv9 = value;
		}
	}

	public string StorageToken
	{
		[CompilerGenerated]
		get
		{
			return XMGcIcAQqyA;
		}
		[CompilerGenerated]
		set
		{
			XMGcIcAQqyA = value;
		}
	}

	public CadSource Source
	{
		[CompilerGenerated]
		get
		{
			return HrccITamrnS;
		}
		[CompilerGenerated]
		set
		{
			HrccITamrnS = value;
		}
	}

	public string SourceHash
	{
		[CompilerGenerated]
		get
		{
			return IlwcI3e4oNI;
		}
		[CompilerGenerated]
		set
		{
			IlwcI3e4oNI = value;
		}
	}

	public List<Cad2dSyncPlanItem> Items
	{
		[CompilerGenerated]
		get
		{
			return O9dcIZAfR44;
		}
		[CompilerGenerated]
		set
		{
			O9dcIZAfR44 = value;
		}
	}

	public Dictionary<string, string> StagedFiles
	{
		[CompilerGenerated]
		get
		{
			return FHqcIPrI4sZ;
		}
		[CompilerGenerated]
		set
		{
			FHqcIPrI4sZ = value;
		}
	}

	internal static bool fcXLGMrskpx2TYmFDYcW()
	{
		return E7eI9SrsojQvewmjn9vd == null;
	}
}
