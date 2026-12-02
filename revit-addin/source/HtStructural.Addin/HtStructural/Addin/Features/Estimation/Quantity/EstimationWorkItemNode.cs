using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public class EstimationWorkItemNode
{
	[CompilerGenerated]
	private int CQ6nNELw4g1;

	[CompilerGenerated]
	private int BFAnN4o1xXM;

	[CompilerGenerated]
	private string d0XnNoopUgo = string.Empty;

	[CompilerGenerated]
	private string GLRnNkPkTyC = string.Empty;

	[CompilerGenerated]
	private int? MPdnNAk6R3S;

	[CompilerGenerated]
	private bool pGEnNFQBkrd = true;

	[CompilerGenerated]
	private ObservableCollection<WorkCodeNode> BaTnNYTOnJw = new ObservableCollection<WorkCodeNode>();

	private static object p2WaAqhKQCfkd5JVoNSN;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return CQ6nNELw4g1;
		}
		[CompilerGenerated]
		set
		{
			CQ6nNELw4g1 = value;
		}
	}

	public int CategoryId
	{
		[CompilerGenerated]
		get
		{
			return BFAnN4o1xXM;
		}
		[CompilerGenerated]
		set
		{
			BFAnN4o1xXM = value;
		}
	}

	public string Code
	{
		[CompilerGenerated]
		get
		{
			return d0XnNoopUgo;
		}
		[CompilerGenerated]
		set
		{
			d0XnNoopUgo = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return GLRnNkPkTyC;
		}
		[CompilerGenerated]
		set
		{
			GLRnNkPkTyC = value;
		}
	}

	public int? WorkCodeId
	{
		[CompilerGenerated]
		get
		{
			return MPdnNAk6R3S;
		}
		[CompilerGenerated]
		set
		{
			MPdnNAk6R3S = value;
		}
	}

	public bool IsExpanded
	{
		[CompilerGenerated]
		get
		{
			return pGEnNFQBkrd;
		}
		[CompilerGenerated]
		set
		{
			pGEnNFQBkrd = value;
		}
	}

	public string DisplayName
	{
		get
		{
			if (string.IsNullOrEmpty(Code))
			{
				return Name;
			}
			return Code + " - " + Name;
		}
	}

	public ObservableCollection<WorkCodeNode> Children
	{
		[CompilerGenerated]
		get
		{
			return BaTnNYTOnJw;
		}
		[CompilerGenerated]
		set
		{
			BaTnNYTOnJw = value;
		}
	}

	internal static bool jZGoDQhK6oYmpIsPlTZx()
	{
		return p2WaAqhKQCfkd5JVoNSN == null;
	}
}
