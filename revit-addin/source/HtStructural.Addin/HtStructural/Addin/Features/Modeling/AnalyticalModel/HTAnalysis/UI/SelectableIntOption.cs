using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public class SelectableIntOption : INotifyPropertyChanged
{
	private bool TgYNFsgtbph;

	[CompilerGenerated]
	private int inhNFHSvS7M;

	[CompilerGenerated]
	private string hbRNFUtTFyH = string.Empty;

	private static object kYBcXg6pE4bul0MnSaM4;

	public bool IsSelected
	{
		get
		{
			return TgYNFsgtbph;
		}
		set
		{
			if (TgYNFsgtbph != value)
			{
				TgYNFsgtbph = value;
				chcNFnLfEf9("IsSelected");
			}
		}
	}

	public int Value
	{
		[CompilerGenerated]
		get
		{
			return inhNFHSvS7M;
		}
		[CompilerGenerated]
		set
		{
			inhNFHSvS7M = value;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return hbRNFUtTFyH;
		}
		[CompilerGenerated]
		set
		{
			hbRNFUtTFyH = value;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void chcNFnLfEf9(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool aGPNqy6p4PyMMNXNYLWo()
	{
		return kYBcXg6pE4bul0MnSaM4 == null;
	}
}
