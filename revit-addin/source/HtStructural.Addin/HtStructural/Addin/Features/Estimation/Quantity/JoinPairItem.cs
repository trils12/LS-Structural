using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public class JoinPairItem : INotifyPropertyChanged
{
	private bool VQyU0bUEBVA = true;

	private ClashJoinStatus bJQU0vmehKj;

	private string x4eU0B76kub = "";

	[CompilerGenerated]
	private int Jb0U0GNuHV9;

	[CompilerGenerated]
	private ElementId iw4U0hnoiLo = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId vQrU0wUjrSn = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string tZbU0QyfBPb = "";

	[CompilerGenerated]
	private string bR8U06yqESS = "";

	[CompilerGenerated]
	private StructuralJoinCategory m2IU0r4Aemt;

	[CompilerGenerated]
	private StructuralJoinCategory Um2U0XLu4Ku;

	[CompilerGenerated]
	private string aT0U001vXbj = "";

	[CompilerGenerated]
	private string q9mU02CwEex = "";

	[CompilerGenerated]
	private string f6WU0fIlpAd = "";

	[CompilerGenerated]
	private string Fs9U0ISpPpY = "";

	[CompilerGenerated]
	private double aBkU0yRTBkj;

	[CompilerGenerated]
	private bool rABU0SYnHZu;

	[CompilerGenerated]
	private BoundingBoxXYZ? IfqU0Ww2rMQ;

	[CompilerGenerated]
	private BoundingBoxXYZ? RhNU08xG0sg;

	[CompilerGenerated]
	private BoundingBoxXYZ? c2iU05KebUd;

	private static object eaRENYwGRgMRM0JS9vGO;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return Jb0U0GNuHV9;
		}
		[CompilerGenerated]
		set
		{
			Jb0U0GNuHV9 = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return VQyU0bUEBVA;
		}
		set
		{
			VQyU0bUEBVA = value;
			CpvU0DKGCPj("IsSelected");
		}
	}

	public ElementId ElementIdA
	{
		[CompilerGenerated]
		get
		{
			return iw4U0hnoiLo;
		}
		[CompilerGenerated]
		set
		{
			iw4U0hnoiLo = value;
		}
	}

	public ElementId ElementIdB
	{
		[CompilerGenerated]
		get
		{
			return vQrU0wUjrSn;
		}
		[CompilerGenerated]
		set
		{
			vQrU0wUjrSn = value;
		}
	}

	public string ElementNameA
	{
		[CompilerGenerated]
		get
		{
			return tZbU0QyfBPb;
		}
		[CompilerGenerated]
		set
		{
			tZbU0QyfBPb = value;
		}
	}

	public string ElementNameB
	{
		[CompilerGenerated]
		get
		{
			return bR8U06yqESS;
		}
		[CompilerGenerated]
		set
		{
			bR8U06yqESS = value;
		}
	}

	public StructuralJoinCategory CatA
	{
		[CompilerGenerated]
		get
		{
			return m2IU0r4Aemt;
		}
		[CompilerGenerated]
		set
		{
			m2IU0r4Aemt = value;
		}
	}

	public StructuralJoinCategory CatB
	{
		[CompilerGenerated]
		get
		{
			return Um2U0XLu4Ku;
		}
		[CompilerGenerated]
		set
		{
			Um2U0XLu4Ku = value;
		}
	}

	public string CategoryNameA
	{
		[CompilerGenerated]
		get
		{
			return aT0U001vXbj;
		}
		[CompilerGenerated]
		set
		{
			aT0U001vXbj = value;
		}
	}

	public string CategoryNameB
	{
		[CompilerGenerated]
		get
		{
			return q9mU02CwEex;
		}
		[CompilerGenerated]
		set
		{
			q9mU02CwEex = value;
		}
	}

	public string LevelNameA
	{
		[CompilerGenerated]
		get
		{
			return f6WU0fIlpAd;
		}
		[CompilerGenerated]
		set
		{
			f6WU0fIlpAd = value;
		}
	}

	public string LevelNameB
	{
		[CompilerGenerated]
		get
		{
			return Fs9U0ISpPpY;
		}
		[CompilerGenerated]
		set
		{
			Fs9U0ISpPpY = value;
		}
	}

	public double IntersectVolumeM3
	{
		[CompilerGenerated]
		get
		{
			return aBkU0yRTBkj;
		}
		[CompilerGenerated]
		set
		{
			aBkU0yRTBkj = value;
		}
	}

	public bool IsTouchContact
	{
		[CompilerGenerated]
		get
		{
			return rABU0SYnHZu;
		}
		[CompilerGenerated]
		set
		{
			rABU0SYnHZu = value;
		}
	}

	public string IntersectVolumeDisplay
	{
		get
		{
			if (!IsTouchContact || IntersectVolumeM3 > 1E-05)
			{
				return $"{IntersectVolumeM3:F4}";
			}
			return "Tiếp xúc";
		}
	}

	public string MatrixDirection
	{
		get
		{
			return x4eU0B76kub;
		}
		set
		{
			x4eU0B76kub = value;
			CpvU0DKGCPj("MatrixDirection");
		}
	}

	public ClashJoinStatus Status
	{
		get
		{
			return bJQU0vmehKj;
		}
		set
		{
			bJQU0vmehKj = value;
			CpvU0DKGCPj("Status");
			CpvU0DKGCPj("StatusBadgeText");
			CpvU0DKGCPj("StatusBadgeBackground");
			CpvU0DKGCPj("StatusBadgeBorder");
			CpvU0DKGCPj("StatusBadgeForeground");
		}
	}

	public BoundingBoxXYZ? BoxA
	{
		[CompilerGenerated]
		get
		{
			return IfqU0Ww2rMQ;
		}
		[CompilerGenerated]
		set
		{
			IfqU0Ww2rMQ = value;
		}
	}

	public BoundingBoxXYZ? BoxB
	{
		[CompilerGenerated]
		get
		{
			return RhNU08xG0sg;
		}
		[CompilerGenerated]
		set
		{
			RhNU08xG0sg = value;
		}
	}

	public BoundingBoxXYZ? IntersectBox
	{
		[CompilerGenerated]
		get
		{
			return c2iU05KebUd;
		}
		[CompilerGenerated]
		set
		{
			c2iU05KebUd = value;
		}
	}

	public string StatusBadgeText => Status switch
	{
		ClashJoinStatus.CannotJoin => "Lỗi Join", 
		ClashJoinStatus.Correct => "Đã chuẩn", 
		ClashJoinStatus.Unjoined => "Chưa Join", 
		ClashJoinStatus.WrongOrder => "Cắt ngược", 
		_ => "Chưa rõ", 
	};

	public string StatusBadgeBackground => Status switch
	{
		ClashJoinStatus.Correct => "#17261d", 
		ClashJoinStatus.Unjoined => "#2a1b1b", 
		ClashJoinStatus.WrongOrder => "#2a2416", 
		_ => "#20222a", 
	};

	public string StatusBadgeBorder => Status switch
	{
		ClashJoinStatus.Correct => "#065f46", 
		ClashJoinStatus.WrongOrder => "#78350f", 
		ClashJoinStatus.Unjoined => "#7f1d1d", 
		_ => "#323544", 
	};

	public string StatusBadgeForeground => Status switch
	{
		ClashJoinStatus.Correct => "#6ee7b7", 
		ClashJoinStatus.WrongOrder => "#fcd34d", 
		ClashJoinStatus.Unjoined => "#fca5a5", 
		_ => "#a0a4b8", 
	};

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void CpvU0DKGCPj([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool Jsb8fJwGJi5dma2jECGp()
	{
		return eaRENYwGRgMRM0JS9vGO == null;
	}
}
