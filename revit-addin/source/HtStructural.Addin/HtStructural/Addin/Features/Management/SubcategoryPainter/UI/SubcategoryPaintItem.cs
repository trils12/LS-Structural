using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.SubcategoryPainter.UI;

public sealed class SubcategoryPaintItem
{
	[CompilerGenerated]
	private ElementId s4xLwQYg2pa;

	[CompilerGenerated]
	private string CvOLw6A9RLD;

	[CompilerGenerated]
	private string mUfLwrmMH61;

	[CompilerGenerated]
	private List<ElementId> srLLwXPeilU = new List<ElementId>();

	[CompilerGenerated]
	private List<string> iWTLw0YLj9j = new List<string>();

	[CompilerGenerated]
	private ElementId uPbLw2do9wr;

	[CompilerGenerated]
	private string YLKLwfFD2nO;

	[CompilerGenerated]
	private string U5wLwIfnpnu;

	[CompilerGenerated]
	private string OekLwyKxyVf;

	[CompilerGenerated]
	private string zDfLwSrxvKx;

	[CompilerGenerated]
	private List<string> v6MLwWck0oQ = new List<string>();

	[CompilerGenerated]
	private PreviewMeshData EXlLw8QeR7j;

	[CompilerGenerated]
	private string P31Lw595G7S;

	internal static object wrLoSmwW0LpbbQZv5TlH;

	public ElementId HostInstanceId
	{
		[CompilerGenerated]
		get
		{
			return s4xLwQYg2pa;
		}
		[CompilerGenerated]
		set
		{
			s4xLwQYg2pa = value;
		}
	}

	public string TopFamilyUniqueId
	{
		[CompilerGenerated]
		get
		{
			return CvOLw6A9RLD;
		}
		[CompilerGenerated]
		set
		{
			CvOLw6A9RLD = value;
		}
	}

	public string TopFamilyName
	{
		[CompilerGenerated]
		get
		{
			return mUfLwrmMH61;
		}
		[CompilerGenerated]
		set
		{
			mUfLwrmMH61 = value;
		}
	}

	public List<ElementId> NestedPath
	{
		[CompilerGenerated]
		get
		{
			return srLLwXPeilU;
		}
		[CompilerGenerated]
		set
		{
			srLLwXPeilU = value;
		}
	}

	public List<string> FamilyChain
	{
		[CompilerGenerated]
		get
		{
			return iWTLw0YLj9j;
		}
		[CompilerGenerated]
		set
		{
			iWTLw0YLj9j = value;
		}
	}

	public ElementId FormId
	{
		[CompilerGenerated]
		get
		{
			return uPbLw2do9wr;
		}
		[CompilerGenerated]
		set
		{
			uPbLw2do9wr = value;
		}
	}

	public string FormName
	{
		[CompilerGenerated]
		get
		{
			return YLKLwfFD2nO;
		}
		[CompilerGenerated]
		set
		{
			YLKLwfFD2nO = value;
		}
	}

	public string CurrentSubcategory
	{
		[CompilerGenerated]
		get
		{
			return U5wLwIfnpnu;
		}
		[CompilerGenerated]
		set
		{
			U5wLwIfnpnu = value;
		}
	}

	public string NewSubcategory
	{
		[CompilerGenerated]
		get
		{
			return OekLwyKxyVf;
		}
		[CompilerGenerated]
		set
		{
			OekLwyKxyVf = value;
		}
	}

	public string CategoryName
	{
		[CompilerGenerated]
		get
		{
			return zDfLwSrxvKx;
		}
		[CompilerGenerated]
		set
		{
			zDfLwSrxvKx = value;
		}
	}

	public List<string> AvailableSubcategories
	{
		[CompilerGenerated]
		get
		{
			return v6MLwWck0oQ;
		}
		[CompilerGenerated]
		set
		{
			v6MLwWck0oQ = value;
		}
	}

	public PreviewMeshData Mesh
	{
		[CompilerGenerated]
		get
		{
			return EXlLw8QeR7j;
		}
		[CompilerGenerated]
		set
		{
			EXlLw8QeR7j = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return P31Lw595G7S;
		}
		[CompilerGenerated]
		set
		{
			P31Lw595G7S = value;
		}
	}

	public bool IsNested
	{
		get
		{
			if (NestedPath != null)
			{
				return NestedPath.Count > 0;
			}
			return false;
		}
	}

	public string ChainText
	{
		get
		{
			if (FamilyChain != null)
			{
				return string.Join(" > ", FamilyChain);
			}
			return string.Empty;
		}
	}

	public string GroupKey
	{
		get
		{
			string text = string.Empty;
			if (NestedPath != null)
			{
				foreach (ElementId item in NestedPath)
				{
					text = text + "/" + item.ToString();
				}
			}
			return TopFamilyUniqueId + text;
		}
	}

	internal static bool zm7HJEwW2QlDZqBrPpdD()
	{
		return wrLoSmwW0LpbbQZv5TlH == null;
	}
}
