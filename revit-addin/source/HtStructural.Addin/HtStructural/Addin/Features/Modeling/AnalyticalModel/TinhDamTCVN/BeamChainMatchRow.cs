using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class BeamChainMatchRow : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string wI4NrthFWhe = string.Empty;

	[CompilerGenerated]
	private string abJNrz7ryna = string.Empty;

	[CompilerGenerated]
	private string GtFNXVFEkan = string.Empty;

	[CompilerGenerated]
	private int hMxNXnkBK5J = -1;

	[CompilerGenerated]
	private string sepNXsvkUaS = string.Empty;

	[CompilerGenerated]
	private string C0DNXHyfiqG = string.Empty;

	[CompilerGenerated]
	private object? F3UNXUCO6WU;

	private int tpMNXLhHWDe = 1;

	private int uJsNXClvCW0;

	private string renNXi2GKpO = "MATCHED";

	private bool JhYNXeb3hfj;

	private string YBjNXlByCew = string.Empty;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamSupportNode> DnwNXMoIyww = new ObservableCollection<BeamSupportNode>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamSpanMatchRow> dyuNX90lyWn = new ObservableCollection<BeamSpanMatchRow>();

	[CompilerGenerated]
	private double hIqNXxJ8xgR;

	[CompilerGenerated]
	private double dSkNXmAVa1V;

	[CompilerGenerated]
	private double QfBNXjCSHVU;

	[CompilerGenerated]
	private double bkdNXNtIQr8;

	private static object e6U9lI6kdr65wjnPZDOD;

	public string ChainId
	{
		[CompilerGenerated]
		get
		{
			return wI4NrthFWhe;
		}
		[CompilerGenerated]
		set
		{
			wI4NrthFWhe = value;
		}
	}

	public string ChainName
	{
		[CompilerGenerated]
		get
		{
			return abJNrz7ryna;
		}
		[CompilerGenerated]
		set
		{
			abJNrz7ryna = value;
		}
	}

	public string Story
	{
		[CompilerGenerated]
		get
		{
			return GtFNXVFEkan;
		}
		[CompilerGenerated]
		set
		{
			GtFNXVFEkan = value;
		}
	}

	public int StoryIndex
	{
		[CompilerGenerated]
		get
		{
			return hMxNXnkBK5J;
		}
		[CompilerGenerated]
		set
		{
			hMxNXnkBK5J = value;
		}
	}

	public string FemChainName
	{
		[CompilerGenerated]
		get
		{
			return sepNXsvkUaS;
		}
		[CompilerGenerated]
		set
		{
			sepNXsvkUaS = value;
		}
	}

	public string FemAxis
	{
		[CompilerGenerated]
		get
		{
			return C0DNXHyfiqG;
		}
		[CompilerGenerated]
		set
		{
			C0DNXHyfiqG = value;
		}
	}

	public object? Chain
	{
		[CompilerGenerated]
		get
		{
			return F3UNXUCO6WU;
		}
		[CompilerGenerated]
		set
		{
			F3UNXUCO6WU = value;
		}
	}

	public int RevitSpansCount
	{
		get
		{
			return tpMNXLhHWDe;
		}
		set
		{
			if (tpMNXLhHWDe != value)
			{
				tpMNXLhHWDe = value;
				ogNNrpy3bCt("RevitSpansCount");
				ogNNrpy3bCt("StatusBadgeDisplay");
				ogNNrpy3bCt("SpansComparisonDisplay");
			}
		}
	}

	public int FemSpansCount
	{
		get
		{
			return uJsNXClvCW0;
		}
		set
		{
			if (uJsNXClvCW0 != value)
			{
				uJsNXClvCW0 = value;
				ogNNrpy3bCt("FemSpansCount");
				ogNNrpy3bCt("StatusBadgeDisplay");
				ogNNrpy3bCt("SpansComparisonDisplay");
			}
		}
	}

	public string MatchStatus
	{
		get
		{
			return renNXi2GKpO;
		}
		set
		{
			if (renNXi2GKpO != value)
			{
				renNXi2GKpO = value;
				ogNNrpy3bCt("MatchStatus");
				ogNNrpy3bCt("StatusBadgeDisplay");
			}
		}
	}

	public bool HasSectionMismatch
	{
		get
		{
			return JhYNXeb3hfj;
		}
		set
		{
			if (JhYNXeb3hfj != value)
			{
				JhYNXeb3hfj = value;
				ogNNrpy3bCt("HasSectionMismatch");
				ogNNrpy3bCt("StatusBadgeDisplay");
			}
		}
	}

	public string Reason
	{
		get
		{
			return YBjNXlByCew;
		}
		set
		{
			if (YBjNXlByCew != value)
			{
				YBjNXlByCew = value;
				ogNNrpy3bCt("Reason");
			}
		}
	}

	public string StatusBadgeDisplay
	{
		get
		{
			if (!(MatchStatus == "NO_FEM"))
			{
				if (!(MatchStatus == "MISMATCH_SPANS"))
				{
					if (HasSectionMismatch)
					{
						return $"Khớp ({RevitSpansCount}/{FemSpansCount}) ⚠ Khác TD";
					}
					return $"Khớp ({RevitSpansCount}/{FemSpansCount})";
				}
				return $"Lệch ({RevitSpansCount} ≠ {FemSpansCount})";
			}
			return "Thiếu FEM";
		}
	}

	public string SpansComparisonDisplay => $"{RevitSpansCount} nhịp";

	public ObservableCollection<BeamSupportNode> Nodes
	{
		[CompilerGenerated]
		get
		{
			return DnwNXMoIyww;
		}
	}

	public ObservableCollection<BeamSpanMatchRow> Spans
	{
		[CompilerGenerated]
		get
		{
			return dyuNX90lyWn;
		}
	}

	public double X1
	{
		[CompilerGenerated]
		get
		{
			return hIqNXxJ8xgR;
		}
		[CompilerGenerated]
		set
		{
			hIqNXxJ8xgR = value;
		}
	}

	public double Y1
	{
		[CompilerGenerated]
		get
		{
			return dSkNXmAVa1V;
		}
		[CompilerGenerated]
		set
		{
			dSkNXmAVa1V = value;
		}
	}

	public double X2
	{
		[CompilerGenerated]
		get
		{
			return QfBNXjCSHVU;
		}
		[CompilerGenerated]
		set
		{
			QfBNXjCSHVU = value;
		}
	}

	public double Y2
	{
		[CompilerGenerated]
		get
		{
			return bkdNXNtIQr8;
		}
		[CompilerGenerated]
		set
		{
			bkdNXNtIQr8 = value;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private void ogNNrpy3bCt([CallerMemberName] string? propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool KRVTix6kpuSHhQqYylXN()
	{
		return e6U9lI6kdr65wjnPZDOD == null;
	}
}
