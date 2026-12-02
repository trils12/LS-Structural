using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.UI;

public class Section2DSheetItem : ObservableObject
{
	[CompilerGenerated]
	private long wH8C3r7SseK;

	[CompilerGenerated]
	private string fK8C3XqBf9P = "";

	[CompilerGenerated]
	private string Q84C30xUo4s = "";

	[CompilerGenerated]
	private int fpiC32SZGnF;

	private bool eTKC3fVhi2t;

	private int uZCC3IAo8Gi;

	private static object Yvqq4bwEQ5t5AR8i5i80;

	public long IdValue
	{
		[CompilerGenerated]
		get
		{
			return wH8C3r7SseK;
		}
		[CompilerGenerated]
		set
		{
			wH8C3r7SseK = value;
		}
	}

	public string SheetNumber
	{
		[CompilerGenerated]
		get
		{
			return fK8C3XqBf9P;
		}
		[CompilerGenerated]
		set
		{
			fK8C3XqBf9P = value;
		}
	}

	public string SheetName
	{
		[CompilerGenerated]
		get
		{
			return Q84C30xUo4s;
		}
		[CompilerGenerated]
		set
		{
			Q84C30xUo4s = value;
		}
	}

	public int ViewportCount
	{
		[CompilerGenerated]
		get
		{
			return fpiC32SZGnF;
		}
		[CompilerGenerated]
		set
		{
			fpiC32SZGnF = value;
		}
	}

	public bool IsChecked
	{
		get
		{
			return eTKC3fVhi2t;
		}
		set
		{
			eTKC3fVhi2t = value;
			OnPropertyChanged("IsChecked");
		}
	}

	public int Order
	{
		get
		{
			return uZCC3IAo8Gi;
		}
		set
		{
			uZCC3IAo8Gi = value;
			OnPropertyChanged("Order");
			OnPropertyChanged("OrderText");
		}
	}

	public string OrderText
	{
		get
		{
			if (uZCC3IAo8Gi > 0)
			{
				return uZCC3IAo8Gi.ToString();
			}
			return "";
		}
	}

	internal static bool nICddfwE6AxHMiraC6Me()
	{
		return Yvqq4bwEQ5t5AR8i5i80 == null;
	}
}
