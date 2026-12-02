using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public class SeismicLoadCaseItem : SeismicObservableBase
{
	private bool VLKNjEMUiB3;

	[CompilerGenerated]
	private Action LuyNj4LsFat;

	[CompilerGenerated]
	private string y3jNjoPCKxa = "";

	[CompilerGenerated]
	private string E1mNjkklqjl = "";

	[CompilerGenerated]
	private bool qa0NjASxw0k;

	internal static object nxYKdA6KC0icqdkIX8gu;

	public Action OnSelectionChanged
	{
		[CompilerGenerated]
		get
		{
			return LuyNj4LsFat;
		}
		[CompilerGenerated]
		set
		{
			LuyNj4LsFat = value;
		}
	}

	public bool Selected
	{
		get
		{
			return VLKNjEMUiB3;
		}
		set
		{
			if (Set(ref VLKNjEMUiB3, value, "Selected"))
			{
				OnSelectionChanged?.Invoke();
			}
		}
	}

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return y3jNjoPCKxa;
		}
		[CompilerGenerated]
		set
		{
			y3jNjoPCKxa = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return E1mNjkklqjl;
		}
		[CompilerGenerated]
		set
		{
			E1mNjkklqjl = value;
		}
	}

	public bool IsCombo
	{
		[CompilerGenerated]
		get
		{
			return qa0NjASxw0k;
		}
		[CompilerGenerated]
		set
		{
			qa0NjASxw0k = value;
		}
	}

	public override string ToString()
	{
		return Name;
	}

	internal static bool BLfHw76KiYvowqwThi8Q()
	{
		return nxYKdA6KC0icqdkIX8gu == null;
	}
}
