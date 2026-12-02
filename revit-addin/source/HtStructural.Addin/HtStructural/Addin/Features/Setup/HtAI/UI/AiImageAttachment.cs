using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media.Imaging;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class AiImageAttachment : INotifyPropertyChanged
{
	private string W9PLqw7be71 = Guid.NewGuid().ToString("N");

	private string ygJLqQ07uKu = string.Empty;

	private string GR3Lq6qvYEr = string.Empty;

	private string? deaLqrJUinf;

	private BitmapImage? BERLqXxsODb;

	private bool fnNLq0eNsCk;

	internal static object AaQLnjw7VtsnZU2W0Fhj;

	public string Id
	{
		get
		{
			return W9PLqw7be71;
		}
		set
		{
			if (W9PLqw7be71 != value)
			{
				W9PLqw7be71 = value;
				C2fLqhhfatL("Id");
			}
		}
	}

	public string Base64
	{
		get
		{
			return ygJLqQ07uKu;
		}
		set
		{
			if (ygJLqQ07uKu != value)
			{
				ygJLqQ07uKu = value ?? string.Empty;
				C2fLqhhfatL("Base64");
			}
		}
	}

	public string Label
	{
		get
		{
			return GR3Lq6qvYEr;
		}
		set
		{
			if (GR3Lq6qvYEr != value)
			{
				GR3Lq6qvYEr = value ?? string.Empty;
				C2fLqhhfatL("Label");
				C2fLqhhfatL("ShowBubbleCaption");
			}
		}
	}

	public string? FilePath
	{
		get
		{
			return deaLqrJUinf;
		}
		set
		{
			if (deaLqrJUinf != value)
			{
				deaLqrJUinf = value;
				C2fLqhhfatL("FilePath");
			}
		}
	}

	public BitmapImage? Preview
	{
		get
		{
			return BERLqXxsODb;
		}
		set
		{
			if (BERLqXxsODb != value)
			{
				BERLqXxsODb = value;
				C2fLqhhfatL("Preview");
			}
		}
	}

	public bool IsSingleInMessage
	{
		get
		{
			return fnNLq0eNsCk;
		}
		set
		{
			if (fnNLq0eNsCk != value)
			{
				fnNLq0eNsCk = value;
				C2fLqhhfatL("IsSingleInMessage");
				C2fLqhhfatL("BubbleThumbMaxWidth");
				C2fLqhhfatL("BubbleThumbMaxHeight");
				C2fLqhhfatL("BubbleImageMaxHeight");
				C2fLqhhfatL("ShowBubbleCaption");
			}
		}
	}

	public double BubbleThumbMaxWidth
	{
		get
		{
			if (fnNLq0eNsCk)
			{
				return 290.0;
			}
			return 108.0;
		}
	}

	public double BubbleThumbMaxHeight
	{
		get
		{
			if (fnNLq0eNsCk)
			{
				return 222.0;
			}
			return 96.0;
		}
	}

	public double BubbleImageMaxHeight
	{
		get
		{
			if (fnNLq0eNsCk)
			{
				return 210.0;
			}
			return 72.0;
		}
	}

	public bool ShowBubbleCaption
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(GR3Lq6qvYEr))
			{
				if (!fnNLq0eNsCk)
				{
					return true;
				}
				return GR3Lq6qvYEr.IndexOf("Tr.", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return false;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public static string HOwLqvckb4K(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return string.Empty;
		}
		string text = raw.Trim();
		int num = text.IndexOf(',');
		if (num > 0 && text.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(num + 1).Trim();
		}
		return text;
	}

	public static BitmapImage? HWsLqBEWH0I(string? string_4)
	{
		string text = HOwLqvckb4K(string_4);
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				using MemoryStream streamSource = new MemoryStream(Convert.FromBase64String(text));
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.StreamSource = streamSource;
				bitmapImage.EndInit();
				((Freezable)bitmapImage).Freeze();
				return bitmapImage;
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	public static AiImageAttachment? NxMLqGOcjx3(string? string_4, string? string_5 = null, string? string_6 = null)
	{
		string text = HOwLqvckb4K(string_4);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		BitmapImage preview = HWsLqBEWH0I(text);
		return new AiImageAttachment
		{
			Base64 = text,
			Label = (string_5 ?? string.Empty),
			FilePath = string_6,
			Preview = preview
		};
	}

	protected void C2fLqhhfatL([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool UgnaE0w7n5cTkCZolh2i()
	{
		return AaQLnjw7VtsnZU2W0Fhj == null;
	}
}
