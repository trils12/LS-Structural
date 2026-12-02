using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.FamilyBrowser;

public class FamilyCategoryNode
{
	[CompilerGenerated]
	private string g8XLBkZAf1I;

	[CompilerGenerated]
	private string C7pLBADXqOX;

	[CompilerGenerated]
	private ObservableCollection<FamilyFileItem> MqmLBFYeaNP = new ObservableCollection<FamilyFileItem>();

	[CompilerGenerated]
	private ObservableCollection<FamilyCategoryNode> WnpLBYwpYSN = new ObservableCollection<FamilyCategoryNode>();

	private static object R1cqoSwSE0Y5LfCor71s;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return g8XLBkZAf1I;
		}
		[CompilerGenerated]
		set
		{
			g8XLBkZAf1I = value;
		}
	}

	public string FolderPath
	{
		[CompilerGenerated]
		get
		{
			return C7pLBADXqOX;
		}
		[CompilerGenerated]
		set
		{
			C7pLBADXqOX = value;
		}
	}

	public ObservableCollection<FamilyFileItem> Families
	{
		[CompilerGenerated]
		get
		{
			return MqmLBFYeaNP;
		}
		[CompilerGenerated]
		set
		{
			MqmLBFYeaNP = value;
		}
	}

	public ObservableCollection<FamilyCategoryNode> SubCategories
	{
		[CompilerGenerated]
		get
		{
			return WnpLBYwpYSN;
		}
		[CompilerGenerated]
		set
		{
			WnpLBYwpYSN = value;
		}
	}

	public FamilyCategoryNode(string string_2, string string_3)
	{
		Name = string_2;
		FolderPath = string_3;
	}

	internal static bool F8RfEIwS4K9FWS25lljH()
	{
		return R1cqoSwSE0Y5LfCor71s == null;
	}
}
