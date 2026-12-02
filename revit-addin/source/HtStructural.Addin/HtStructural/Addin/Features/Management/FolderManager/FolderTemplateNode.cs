using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.FolderManager;

public class FolderTemplateNode
{
	[CompilerGenerated]
	private string g66Lj50Najp;

	[CompilerGenerated]
	private string UIyLjunAwlw;

	[CompilerGenerated]
	private List<FolderTemplateNode> KlrLj1Wx7hc;

	internal static object VRDFllwf7BEmVEmh31yx;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return g66Lj50Najp;
		}
		[CompilerGenerated]
		set
		{
			g66Lj50Najp = value;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return UIyLjunAwlw;
		}
		[CompilerGenerated]
		set
		{
			UIyLjunAwlw = value;
		}
	}

	public List<FolderTemplateNode> Children
	{
		[CompilerGenerated]
		get
		{
			return KlrLj1Wx7hc;
		}
		[CompilerGenerated]
		set
		{
			KlrLj1Wx7hc = value;
		}
	}

	public FolderTemplateNode(string string_2, string string_3 = "", List<FolderTemplateNode> list_1 = null)
	{
		Name = string_2;
		Description = string_3;
		Children = list_1 ?? new List<FolderTemplateNode>();
	}

	internal static bool qZvl9cwfO1jw1clrHlIs()
	{
		return VRDFllwf7BEmVEmh31yx == null;
	}
}
