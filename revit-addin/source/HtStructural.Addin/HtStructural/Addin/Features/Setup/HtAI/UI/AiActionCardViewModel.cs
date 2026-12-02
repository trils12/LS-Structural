using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class AiActionCardViewModel : INotifyPropertyChanged
{
	private static readonly Brush uq0LquGrk1T;

	private static readonly Brush cAmLq1CQ83r;

	private static readonly Brush nX9Lq7HWEua;

	private static readonly Brush mFRLqOBqvYE;

	private static readonly Brush F0NLqqtvXWa;

	private static readonly Brush JCNLqgEVHBu;

	private string QbQLqah6mw6 = string.Empty;

	private string bHoLqKqVE1n = "⟳ Đang chạy...";

	private string uGBLqERb8Ff = string.Empty;

	private bool eOULq4IbJpQ = true;

	private bool DvjLqoh5Yl2;

	private bool FsxLqkBNIZo;

	[CompilerGenerated]
	private string lRGLqAJoV0P = string.Empty;

	[CompilerGenerated]
	private string lYXLqFYcBJS = string.Empty;

	private static object O6QAKlw7CSoLxhbhpSQq;

	public string ActionKey
	{
		[CompilerGenerated]
		get
		{
			return lRGLqAJoV0P;
		}
		[CompilerGenerated]
		set
		{
			lRGLqAJoV0P = value;
		}
	}

	public string ActionPayload
	{
		[CompilerGenerated]
		get
		{
			return lYXLqFYcBJS;
		}
		[CompilerGenerated]
		set
		{
			lYXLqFYcBJS = value;
		}
	}

	public string Title
	{
		get
		{
			return QbQLqah6mw6;
		}
		set
		{
			if (QbQLqah6mw6 != value)
			{
				QbQLqah6mw6 = value;
				yDKLq5W2g38("Title");
			}
		}
	}

	public string StatusBadge
	{
		get
		{
			return bHoLqKqVE1n;
		}
		set
		{
			if (bHoLqKqVE1n != value)
			{
				bHoLqKqVE1n = value;
				yDKLq5W2g38("StatusBadge");
			}
		}
	}

	public string ResultSummary
	{
		get
		{
			return uGBLqERb8Ff;
		}
		set
		{
			if (uGBLqERb8Ff != value)
			{
				uGBLqERb8Ff = value;
				yDKLq5W2g38("ResultSummary");
				yDKLq5W2g38("HasResultSummary");
			}
		}
	}

	public bool HasResultSummary => !string.IsNullOrWhiteSpace(uGBLqERb8Ff);

	public bool IsRunning
	{
		get
		{
			return eOULq4IbJpQ;
		}
		set
		{
			if (eOULq4IbJpQ != value)
			{
				eOULq4IbJpQ = value;
				yDKLq5W2g38("IsRunning");
				yDKLq5W2g38("StatusBrush");
				yDKLq5W2g38("BorderBrush");
			}
		}
	}

	public bool IsCompleted
	{
		get
		{
			return DvjLqoh5Yl2;
		}
		set
		{
			if (DvjLqoh5Yl2 != value)
			{
				DvjLqoh5Yl2 = value;
				yDKLq5W2g38("IsCompleted");
				yDKLq5W2g38("StatusBrush");
				yDKLq5W2g38("BorderBrush");
			}
		}
	}

	public bool IsError
	{
		get
		{
			return FsxLqkBNIZo;
		}
		set
		{
			if (FsxLqkBNIZo != value)
			{
				FsxLqkBNIZo = value;
				yDKLq5W2g38("IsError");
				yDKLq5W2g38("StatusBrush");
				yDKLq5W2g38("BorderBrush");
			}
		}
	}

	public Brush StatusBrush
	{
		get
		{
			if (!FsxLqkBNIZo)
			{
				if (DvjLqoh5Yl2)
				{
					return cAmLq1CQ83r;
				}
				return uq0LquGrk1T;
			}
			return nX9Lq7HWEua;
		}
	}

	public Brush BorderBrush
	{
		get
		{
			if (!FsxLqkBNIZo)
			{
				if (!DvjLqoh5Yl2)
				{
					return mFRLqOBqvYE;
				}
				return F0NLqqtvXWa;
			}
			return JCNLqgEVHBu;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private static Brush dnbLq8hP1s2(string string_5)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(string_5));
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	protected void yDKLq5W2g38([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	static AiActionCardViewModel()
	{
		uq0LquGrk1T = dnbLq8hP1s2("#38BDF8");
		cAmLq1CQ83r = dnbLq8hP1s2("#10B981");
		nX9Lq7HWEua = dnbLq8hP1s2("#EF4444");
		mFRLqOBqvYE = dnbLq8hP1s2("#2563EB");
		F0NLqqtvXWa = dnbLq8hP1s2("#1E3A2F");
		JCNLqgEVHBu = dnbLq8hP1s2("#7F1D1D");
	}

	internal static bool eBvl4Zw7iR6Qc35NDIId()
	{
		return O6QAKlw7CSoLxhbhpSQq == null;
	}
}
