using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class TownhouseFastModelCadLayerItem : INotifyPropertyChanged
{
	private bool nvPlpFu49mb = true;

	private bool vdblpYgNHBU;

	[CompilerGenerated]
	private readonly string xpNlpdpFWwj;

	[CompilerGenerated]
	private readonly byte H7FlppAteNU;

	[CompilerGenerated]
	private readonly byte ffYlptwxkmg;

	[CompilerGenerated]
	private readonly byte tAflpzVdVAm;

	[CompilerGenerated]
	private int ElwltVKZE1j;

	[CompilerGenerated]
	private int jYaltn8L0WM;

	[CompilerGenerated]
	private int Q17ltsgPST6;

	[CompilerGenerated]
	private int QFnltHTvAs5;

	[CompilerGenerated]
	private int R2JltUBGLL9;

	private static object fIpv6PQIfTtw2vtaiqeV;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return xpNlpdpFWwj;
		}
	}

	public byte R
	{
		[CompilerGenerated]
		get
		{
			return H7FlppAteNU;
		}
	}

	public byte G
	{
		[CompilerGenerated]
		get
		{
			return ffYlptwxkmg;
		}
	}

	public byte B
	{
		[CompilerGenerated]
		get
		{
			return tAflpzVdVAm;
		}
	}

	public int TotalCount
	{
		[CompilerGenerated]
		get
		{
			return ElwltVKZE1j;
		}
		[CompilerGenerated]
		set
		{
			ElwltVKZE1j = value;
		}
	}

	public int RectangleCount
	{
		[CompilerGenerated]
		get
		{
			return jYaltn8L0WM;
		}
		[CompilerGenerated]
		set
		{
			jYaltn8L0WM = value;
		}
	}

	public int LineCount
	{
		[CompilerGenerated]
		get
		{
			return Q17ltsgPST6;
		}
		[CompilerGenerated]
		set
		{
			Q17ltsgPST6 = value;
		}
	}

	public int PolylineCount
	{
		[CompilerGenerated]
		get
		{
			return QFnltHTvAs5;
		}
		[CompilerGenerated]
		set
		{
			QFnltHTvAs5 = value;
		}
	}

	public int TextCount
	{
		[CompilerGenerated]
		get
		{
			return R2JltUBGLL9;
		}
		[CompilerGenerated]
		set
		{
			R2JltUBGLL9 = value;
		}
	}

	public Color Color => Color.FromRgb(R, G, B);

	public SolidColorBrush Brush => new SolidColorBrush(Color);

	public bool IsVisible
	{
		get
		{
			return nvPlpFu49mb;
		}
		set
		{
			if (nvPlpFu49mb != value)
			{
				nvPlpFu49mb = value;
				rB1lpAj5tIc("IsVisible");
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return vdblpYgNHBU;
		}
		set
		{
			if (vdblpYgNHBU != value)
			{
				vdblpYgNHBU = value;
				rB1lpAj5tIc("IsSelected");
			}
		}
	}

	public string SummaryBadge
	{
		get
		{
			string text = $"{TotalCount} đt";
			string? text2;
			if (RectangleCount > 0)
			{
				text2 = $" ({RectangleCount} cột)";
			}
			else
			{
				text2 = ((LineCount <= 0) ? "" : $" ({LineCount} line)");
			}
			return text + text2;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public TownhouseFastModelCadLayerItem(string string_1, byte byte_2, byte byte_3, byte byte_4, int int_5)
	{
		xpNlpdpFWwj = string_1;
		H7FlppAteNU = byte_2;
		ffYlptwxkmg = byte_3;
		tAflpzVdVAm = byte_4;
		TotalCount = int_5;
	}

	private void rB1lpAj5tIc([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool ejTFHXQIIF0eEOfLMZRM()
	{
		return fIpv6PQIfTtw2vtaiqeV == null;
	}
}
