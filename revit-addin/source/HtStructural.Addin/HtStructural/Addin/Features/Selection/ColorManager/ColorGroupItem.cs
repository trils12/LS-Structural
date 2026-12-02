using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Selection.ColorManager;

public class ColorGroupItem : INotifyPropertyChanged
{
	private static readonly SolidColorBrush dWKuhedLbs;

	private bool YvcuwcLDF8 = true;

	private System.Windows.Media.Color? Ie3uQPtgDI;

	[CompilerGenerated]
	private string auGu6UewU9 = string.Empty;

	[CompilerGenerated]
	private string SInurOmm8y = string.Empty;

	[CompilerGenerated]
	private List<ElementId> iZhuXwYci6 = new List<ElementId>();

	internal static object MlXoloh7aIYNoFus7jXu;

	public string CacheKey
	{
		[CompilerGenerated]
		get
		{
			return auGu6UewU9;
		}
		[CompilerGenerated]
		set
		{
			auGu6UewU9 = value;
		}
	}

	public string GroupName
	{
		[CompilerGenerated]
		get
		{
			return SInurOmm8y;
		}
		[CompilerGenerated]
		set
		{
			SInurOmm8y = value;
		}
	}

	public List<ElementId> ElementIds
	{
		[CompilerGenerated]
		get
		{
			return iZhuXwYci6;
		}
		[CompilerGenerated]
		set
		{
			iZhuXwYci6 = value;
		}
	}

	public int Count => ElementIds?.Count ?? 0;

	public bool IsChecked
	{
		get
		{
			return YvcuwcLDF8;
		}
		set
		{
			if (YvcuwcLDF8 != value)
			{
				YvcuwcLDF8 = value;
				wPGuGcJyu8("IsChecked");
			}
		}
	}

	public System.Windows.Media.Color? AssignedColor
	{
		get
		{
			return Ie3uQPtgDI;
		}
		set
		{
			if (Ie3uQPtgDI != value)
			{
				Ie3uQPtgDI = value;
				wPGuGcJyu8("AssignedColor");
				wPGuGcJyu8("SwatchBrush");
			}
		}
	}

	public Brush SwatchBrush
	{
		get
		{
			if (Ie3uQPtgDI.HasValue)
			{
				return new SolidColorBrush(Ie3uQPtgDI.Value);
			}
			return dWKuhedLbs;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void wPGuGcJyu8(string string_2)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_2));
	}

	static ColorGroupItem()
	{
		dWKuhedLbs = new SolidColorBrush(System.Windows.Media.Color.FromRgb(40, 42, 52));
	}

	internal static bool AFbaWlh7KEc4BCaGa9sx()
	{
		return MlXoloh7aIYNoFus7jXu == null;
	}
}
