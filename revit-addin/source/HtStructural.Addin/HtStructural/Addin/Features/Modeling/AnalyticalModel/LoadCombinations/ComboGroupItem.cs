using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class ComboGroupItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string LvxmYZvO297;

	[CompilerGenerated]
	private string uc9mYPs07ro;

	[CompilerGenerated]
	private string WkUmYRHrHlQ;

	private bool A2xmYJ7eiU2;

	private static object OXPuMD66LgcBSy9oLxBo;

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return LvxmYZvO297;
		}
		[CompilerGenerated]
		set
		{
			LvxmYZvO297 = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return uc9mYPs07ro;
		}
		[CompilerGenerated]
		set
		{
			uc9mYPs07ro = value;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return WkUmYRHrHlQ;
		}
		[CompilerGenerated]
		set
		{
			WkUmYRHrHlQ = value;
		}
	}

	public bool IsEnabled
	{
		get
		{
			return A2xmYJ7eiU2;
		}
		set
		{
			A2xmYJ7eiU2 = value;
			NdImY3bMPEj("IsEnabled");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void NdImY3bMPEj([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool zUEpXE66C85lYqxsxXIA()
	{
		return OXPuMD66LgcBSy9oLxBo == null;
	}
}
