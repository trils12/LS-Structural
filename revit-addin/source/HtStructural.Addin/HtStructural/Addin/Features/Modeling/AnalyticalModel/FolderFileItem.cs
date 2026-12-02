using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class FolderFileItem : ObservableObject
{
	private int W1QLNVCte93;

	private string o3ILNnfMm9c;

	private string uEULNsKvjBu;

	private string JPgLNHKmaKY;

	private string nStLNUyyiha;

	private string rDpLNLFKxlp;

	private static object dDvQrMwfksSWIm0jtKh9;

	public int STT
	{
		get
		{
			return W1QLNVCte93;
		}
		set
		{
			W1QLNVCte93 = value;
			OnPropertyChanged("STT");
		}
	}

	public string Name
	{
		get
		{
			return o3ILNnfMm9c;
		}
		set
		{
			o3ILNnfMm9c = value;
			OnPropertyChanged("Name");
		}
	}

	public string FullPath
	{
		get
		{
			return uEULNsKvjBu;
		}
		set
		{
			uEULNsKvjBu = value;
			OnPropertyChanged("FullPath");
		}
	}

	public string Extension
	{
		get
		{
			return JPgLNHKmaKY;
		}
		set
		{
			JPgLNHKmaKY = value;
			OnPropertyChanged("Extension");
		}
	}

	public string SizeString
	{
		get
		{
			return nStLNUyyiha;
		}
		set
		{
			nStLNUyyiha = value;
			OnPropertyChanged("SizeString");
		}
	}

	public string LastModifiedString
	{
		get
		{
			return rDpLNLFKxlp;
		}
		set
		{
			rDpLNLFKxlp = value;
			OnPropertyChanged("LastModifiedString");
		}
	}

	public Brush FileColor
	{
		get
		{
			if (!string.IsNullOrEmpty(Extension))
			{
				string text = Extension.ToLower().Trim();
				switch (text)
				{
				case ".rvt":
				case "rvt":
				case ".rfa":
				case "rfa":
					return new SolidColorBrush(Color.FromRgb(74, 159, 229));
				case ".xlsx":
				case "xlsx":
				case ".xls":
				case "xls":
					return new SolidColorBrush(Color.FromRgb(102, 187, 106));
				case ".json":
				case "json":
				case ".txt":
				case "txt":
					return new SolidColorBrush(Color.FromRgb(byte.MaxValue, 167, 38));
				case ".dwg":
				case "dwg":
				case ".dxf":
				case "dxf":
					return new SolidColorBrush(Color.FromRgb(38, 166, 154));
				default:
					if (!text.EndsWith("cfg"))
					{
						return new SolidColorBrush(Color.FromRgb(220, 220, 220));
					}
					goto case ".json";
				case ".docx":
				case "docx":
				case ".doc":
				case "doc":
					return new SolidColorBrush(Color.FromRgb(92, 107, 192));
				case ".pdf":
				case "pdf":
					return new SolidColorBrush(Color.FromRgb(239, 83, 80));
				}
			}
			return new SolidColorBrush(Color.FromRgb(220, 220, 220));
		}
	}

	internal static bool bqUcZPwfAfQv2xQnb9Iu()
	{
		return dDvQrMwfksSWIm0jtKh9 == null;
	}
}
