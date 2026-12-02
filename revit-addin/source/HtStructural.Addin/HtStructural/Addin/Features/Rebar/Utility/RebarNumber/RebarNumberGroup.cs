using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarNumber;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RebarNumberGroup : INotifyPropertyChanged
{
	private bool KoDeLvAbqAw = true;

	[CompilerGenerated]
	private string DJFeLBPiFa6;

	[CompilerGenerated]
	private string XqDeLGgxCPE;

	[CompilerGenerated]
	private string kCBeLhZLJlE;

	[CompilerGenerated]
	private string bAkeLwgKcUL;

	[CompilerGenerated]
	private string dfXeLQGNuin;

	[CompilerGenerated]
	private string AlSeL6WRdQH;

	[CompilerGenerated]
	private int Q8FeLrKqiHA;

	[CompilerGenerated]
	private string Rd5eLXBoVLb;

	[CompilerGenerated]
	private ImageSource TVkeL0ElqKu;

	[CompilerGenerated]
	private Rebar Pq1eL2e1yQ1;

	private static object kIAPWvQM3qYmTg1brUgT;

	public bool IsSelected
	{
		get
		{
			return KoDeLvAbqAw;
		}
		set
		{
			KoDeLvAbqAw = value;
			hPQeLb4ZJTe("IsSelected");
		}
	}

	public string CategoryName
	{
		[CompilerGenerated]
		get
		{
			return DJFeLBPiFa6;
		}
		[CompilerGenerated]
		set
		{
			DJFeLBPiFa6 = value;
		}
	}

	public string PartitionName
	{
		[CompilerGenerated]
		get
		{
			return XqDeLGgxCPE;
		}
		[CompilerGenerated]
		set
		{
			XqDeLGgxCPE = value;
		}
	}

	public string RoleMatched
	{
		[CompilerGenerated]
		get
		{
			return kCBeLhZLJlE;
		}
		[CompilerGenerated]
		set
		{
			kCBeLhZLJlE = value;
		}
	}

	public string OldNumber
	{
		[CompilerGenerated]
		get
		{
			return bAkeLwgKcUL;
		}
		[CompilerGenerated]
		set
		{
			bAkeLwgKcUL = value;
		}
	}

	public string NewNumber
	{
		[CompilerGenerated]
		get
		{
			return dfXeLQGNuin;
		}
		[CompilerGenerated]
		set
		{
			dfXeLQGNuin = value;
		}
	}

	public string Diameter
	{
		[CompilerGenerated]
		get
		{
			return AlSeL6WRdQH;
		}
		[CompilerGenerated]
		set
		{
			AlSeL6WRdQH = value;
		}
	}

	public int Count
	{
		[CompilerGenerated]
		get
		{
			return Q8FeLrKqiHA;
		}
		[CompilerGenerated]
		set
		{
			Q8FeLrKqiHA = value;
		}
	}

	public string RowGroupColor
	{
		[CompilerGenerated]
		get
		{
			return Rd5eLXBoVLb;
		}
		[CompilerGenerated]
		set
		{
			Rd5eLXBoVLb = value;
		}
	}

	public ImageSource ShapeImage
	{
		[CompilerGenerated]
		get
		{
			return TVkeL0ElqKu;
		}
		[CompilerGenerated]
		set
		{
			TVkeL0ElqKu = value;
		}
	}

	public Rebar RepresentativeRebar
	{
		[CompilerGenerated]
		get
		{
			return Pq1eL2e1yQ1;
		}
		[CompilerGenerated]
		set
		{
			Pq1eL2e1yQ1 = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void hPQeLb4ZJTe([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool IXFddvQMZe988LlcV2ns()
	{
		return kIAPWvQM3qYmTg1brUgT == null;
	}
}
