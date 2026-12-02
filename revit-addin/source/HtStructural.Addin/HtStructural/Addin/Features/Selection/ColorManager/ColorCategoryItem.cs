using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Selection.ColorManager;

public class ColorCategoryItem : INotifyPropertyChanged
{
	private bool aTvuPIccR0;

	private int qsFuR5jU58;

	[CompilerGenerated]
	private readonly string lSkuJcZ0es;

	[CompilerGenerated]
	private readonly BuiltInCategory? US3uDjSpci;

	[CompilerGenerated]
	private readonly bool FYaubJxvgn;

	internal static object gwXruKh7OMg9tYEkqkH1;

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return lSkuJcZ0es;
		}
	}

	public BuiltInCategory? Category
	{
		[CompilerGenerated]
		get
		{
			return US3uDjSpci;
		}
	}

	public bool IsInPlace
	{
		[CompilerGenerated]
		get
		{
			return FYaubJxvgn;
		}
	}

	public bool IsChecked
	{
		get
		{
			return aTvuPIccR0;
		}
		set
		{
			if (aTvuPIccR0 != value)
			{
				aTvuPIccR0 = value;
				geZuZjm1sH("IsChecked");
			}
		}
	}

	public int Count
	{
		get
		{
			return qsFuR5jU58;
		}
		set
		{
			if (qsFuR5jU58 != value)
			{
				qsFuR5jU58 = value;
				geZuZjm1sH("Count");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ColorCategoryItem(string string_1, BuiltInCategory? nullable_1, bool bool_2, bool bool_3 = false)
	{
		lSkuJcZ0es = string_1;
		US3uDjSpci = nullable_1;
		aTvuPIccR0 = bool_2;
		FYaubJxvgn = bool_3;
	}

	protected void geZuZjm1sH(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool uovLZih7qWJuvjBjZ5V1()
	{
		return gwXruKh7OMg9tYEkqkH1 == null;
	}
}
