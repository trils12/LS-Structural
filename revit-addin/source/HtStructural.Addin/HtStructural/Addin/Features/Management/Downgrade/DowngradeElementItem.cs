using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.Downgrade;

public class DowngradeElementItem : INotifyPropertyChanged
{
	private bool agELcm0SlWm = true;

	[CompilerGenerated]
	private int GqELcj3gO5D;

	[CompilerGenerated]
	private string IvPLcN9ElWb;

	[CompilerGenerated]
	private string qZXLccwERIw;

	[CompilerGenerated]
	private string bayLcTjGCg5;

	[CompilerGenerated]
	private string YVNLc3oESWX = "B25";

	[CompilerGenerated]
	private double B9gLcZRNfZw;

	[CompilerGenerated]
	private double d39LcPxS29f;

	[CompilerGenerated]
	private double rlBLcRkSUQp;

	private string fVILcJu6qP6 = "Chờ xử lý";

	private static object hcWUsvwIZh9WSMPywWDy;

	public bool IsSelected
	{
		get
		{
			return agELcm0SlWm;
		}
		set
		{
			agELcm0SlWm = value;
			lUlLcxWwO9w("IsSelected");
		}
	}

	public int SourceId
	{
		[CompilerGenerated]
		get
		{
			return GqELcj3gO5D;
		}
		[CompilerGenerated]
		set
		{
			GqELcj3gO5D = value;
		}
	}

	public string Category
	{
		[CompilerGenerated]
		get
		{
			return IvPLcN9ElWb;
		}
		[CompilerGenerated]
		set
		{
			IvPLcN9ElWb = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return qZXLccwERIw;
		}
		[CompilerGenerated]
		set
		{
			qZXLccwERIw = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return bayLcTjGCg5;
		}
		[CompilerGenerated]
		set
		{
			bayLcTjGCg5 = value;
		}
	}

	public string Material
	{
		[CompilerGenerated]
		get
		{
			return YVNLc3oESWX;
		}
		[CompilerGenerated]
		set
		{
			YVNLc3oESWX = value;
		}
	}

	public double DimB
	{
		[CompilerGenerated]
		get
		{
			return B9gLcZRNfZw;
		}
		[CompilerGenerated]
		set
		{
			B9gLcZRNfZw = value;
		}
	}

	public double DimH
	{
		[CompilerGenerated]
		get
		{
			return d39LcPxS29f;
		}
		[CompilerGenerated]
		set
		{
			d39LcPxS29f = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return rlBLcRkSUQp;
		}
		[CompilerGenerated]
		set
		{
			rlBLcRkSUQp = value;
		}
	}

	public string Status
	{
		get
		{
			return fVILcJu6qP6;
		}
		set
		{
			fVILcJu6qP6 = value;
			lUlLcxWwO9w("Status");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void lUlLcxWwO9w([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool EV7rdkwIPmTlTobqGVqY()
	{
		return hcWUsvwIZh9WSMPywWDy == null;
	}
}
