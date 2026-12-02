using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

public sealed class Cad2dProjectSnapshot
{
	[CompilerGenerated]
	private CadProjectState qD8cI0HGkSi;

	[CompilerGenerated]
	private string shQcI2oP36X;

	[CompilerGenerated]
	private string KeacIfjpcVT;

	[CompilerGenerated]
	private List<Cad2dNamedOption> RC1cIIqW3lw;

	[CompilerGenerated]
	private List<Cad2dNamedOption> aAicIyD40ED;

	[CompilerGenerated]
	private List<Cad2dNamedOption> BcPcISjJaqb;

	[CompilerGenerated]
	private Dictionary<string, string> fplcIWM0LeJ = new Dictionary<string, string>();

	private static object K6fHM9rHHIbbHb7EwAn5;

	public CadProjectState State
	{
		[CompilerGenerated]
		get
		{
			return qD8cI0HGkSi;
		}
		[CompilerGenerated]
		set
		{
			qD8cI0HGkSi = value;
		}
	}

	public string StorageToken
	{
		[CompilerGenerated]
		get
		{
			return shQcI2oP36X;
		}
		[CompilerGenerated]
		set
		{
			shQcI2oP36X = value;
		}
	}

	public string ProjectName
	{
		[CompilerGenerated]
		get
		{
			return KeacIfjpcVT;
		}
		[CompilerGenerated]
		set
		{
			KeacIfjpcVT = value;
		}
	}

	public List<Cad2dNamedOption> Sheets
	{
		[CompilerGenerated]
		get
		{
			return RC1cIIqW3lw;
		}
		[CompilerGenerated]
		set
		{
			RC1cIIqW3lw = value;
		}
	}

	public List<Cad2dNamedOption> TitleBlocks
	{
		[CompilerGenerated]
		get
		{
			return aAicIyD40ED;
		}
		[CompilerGenerated]
		set
		{
			aAicIyD40ED = value;
		}
	}

	public List<Cad2dNamedOption> DraftingTypes
	{
		[CompilerGenerated]
		get
		{
			return BcPcISjJaqb;
		}
		[CompilerGenerated]
		set
		{
			BcPcISjJaqb = value;
		}
	}

	public Dictionary<string, string> MappingErrors
	{
		[CompilerGenerated]
		get
		{
			return fplcIWM0LeJ;
		}
		[CompilerGenerated]
		set
		{
			fplcIWM0LeJ = value;
		}
	}

	internal static bool kZOOo6rHUxXZxX6Gd4RG()
	{
		return K6fHM9rHHIbbHb7EwAn5 == null;
	}
}
