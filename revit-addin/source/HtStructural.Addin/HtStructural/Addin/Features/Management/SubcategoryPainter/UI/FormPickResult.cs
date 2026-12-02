using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.SubcategoryPainter.UI;

public sealed class FormPickResult
{
	[CompilerGenerated]
	private bool CNfLw3hkmD1;

	[CompilerGenerated]
	private string TPnLwZqfmTy;

	[CompilerGenerated]
	private readonly List<ElementId> aXBLwPPPvUr = new List<ElementId>();

	[CompilerGenerated]
	private readonly List<string> BqLLwRnm0kW = new List<string>();

	[CompilerGenerated]
	private ElementId rDJLwJL3lUA;

	[CompilerGenerated]
	private string HOlLwD9xveI;

	[CompilerGenerated]
	private string XIkLwbEk5C6;

	[CompilerGenerated]
	private string qDbLwv8kCY0;

	[CompilerGenerated]
	private readonly List<string> vaaLwBMPr8U = new List<string>();

	[CompilerGenerated]
	private readonly List<string> lo3LwG9ZGHW = new List<string>();

	internal static object G6LblYwW6TNbdbsvAYIu;

	public bool Success
	{
		[CompilerGenerated]
		get
		{
			return CNfLw3hkmD1;
		}
		[CompilerGenerated]
		set
		{
			CNfLw3hkmD1 = value;
		}
	}

	public string ErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return TPnLwZqfmTy;
		}
		[CompilerGenerated]
		set
		{
			TPnLwZqfmTy = value;
		}
	}

	public List<ElementId> NestedPath
	{
		[CompilerGenerated]
		get
		{
			return aXBLwPPPvUr;
		}
	}

	public List<string> FamilyChain
	{
		[CompilerGenerated]
		get
		{
			return BqLLwRnm0kW;
		}
	}

	public ElementId FormId
	{
		[CompilerGenerated]
		get
		{
			return rDJLwJL3lUA;
		}
		[CompilerGenerated]
		set
		{
			rDJLwJL3lUA = value;
		}
	}

	public string FormName
	{
		[CompilerGenerated]
		get
		{
			return HOlLwD9xveI;
		}
		[CompilerGenerated]
		set
		{
			HOlLwD9xveI = value;
		}
	}

	public string CurrentSubcategory
	{
		[CompilerGenerated]
		get
		{
			return XIkLwbEk5C6;
		}
		[CompilerGenerated]
		set
		{
			XIkLwbEk5C6 = value;
		}
	}

	public string CategoryName
	{
		[CompilerGenerated]
		get
		{
			return qDbLwv8kCY0;
		}
		[CompilerGenerated]
		set
		{
			qDbLwv8kCY0 = value;
		}
	}

	public List<string> AvailableSubcategories
	{
		[CompilerGenerated]
		get
		{
			return vaaLwBMPr8U;
		}
	}

	public List<string> AmbiguousCandidates
	{
		[CompilerGenerated]
		get
		{
			return lo3LwG9ZGHW;
		}
	}

	internal static bool HUVNwcwWrwwSJxoLrq8F()
	{
		return G6LblYwW6TNbdbsvAYIu == null;
	}
}
