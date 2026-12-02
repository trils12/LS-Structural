using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class ModalModeItem : INotifyPropertyChanged
{
	private bool hHMNP4YufJ1;

	private bool WXxNPo8AV7x;

	[CompilerGenerated]
	private int kFJNPkevZXR;

	[CompilerGenerated]
	private double nvcNPA4ApNT;

	[CompilerGenerated]
	private double cbNNPFimSGE;

	[CompilerGenerated]
	private double g47NPYfwwTC;

	[CompilerGenerated]
	private double hk6NPdFEsd5;

	internal static object zrhlID6E4EBWXiVlfHr2;

	public int ModeId
	{
		[CompilerGenerated]
		get
		{
			return kFJNPkevZXR;
		}
		[CompilerGenerated]
		set
		{
			kFJNPkevZXR = value;
		}
	}

	public double Period
	{
		[CompilerGenerated]
		get
		{
			return nvcNPA4ApNT;
		}
		[CompilerGenerated]
		set
		{
			nvcNPA4ApNT = value;
		}
	}

	public double Frequency
	{
		[CompilerGenerated]
		get
		{
			return cbNNPFimSGE;
		}
		[CompilerGenerated]
		set
		{
			cbNNPFimSGE = value;
		}
	}

	public double MassRatioX
	{
		[CompilerGenerated]
		get
		{
			return g47NPYfwwTC;
		}
		[CompilerGenerated]
		set
		{
			g47NPYfwwTC = value;
		}
	}

	public double MassRatioY
	{
		[CompilerGenerated]
		get
		{
			return hk6NPdFEsd5;
		}
		[CompilerGenerated]
		set
		{
			hk6NPdFEsd5 = value;
		}
	}

	public bool IsSelectedX
	{
		get
		{
			return hHMNP4YufJ1;
		}
		set
		{
			hHMNP4YufJ1 = value;
			WlBNPEIqMBv("IsSelectedX");
		}
	}

	public bool IsSelectedY
	{
		get
		{
			return WXxNPo8AV7x;
		}
		set
		{
			WXxNPo8AV7x = value;
			WlBNPEIqMBv("IsSelectedY");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void WlBNPEIqMBv(string string_0)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_0));
	}

	internal static bool pwouhk6Eo3QoCjL9d63t()
	{
		return zrhlID6E4EBWXiVlfHr2 == null;
	}
}
