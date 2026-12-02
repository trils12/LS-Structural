using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.MergeAutoCAD.UI;

public class DwgFileItem : INotifyPropertyChanged
{
	private bool _isSelected = true;

	private int _index;

	private static object dsALeGw0I9R0PZnDoUqR;

	public string FilePath { get; set; }

	public string DisplayName { get; set; }

	public string FileSizeText { get; set; }

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			_isSelected = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public int Index
	{
		get
		{
			return _index;
		}
		set
		{
			_index = value;
			OnPropertyChanged("Index");
			OnPropertyChanged("IndexText");
		}
	}

	public string IndexText => $"{_index:D2}.";

	public event PropertyChangedEventHandler PropertyChanged;

	public static DwgFileItem FromPath(string path, int index)
	{
		FileInfo fileInfo = new FileInfo(path);
		string text = Path.GetFileNameWithoutExtension(path);
		int num = text.IndexOf(" - Sheet - ", StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			if (!text.StartsWith("S-Sheet - ", StringComparison.OrdinalIgnoreCase))
			{
				if (text.StartsWith("Sheet - ", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(8).Trim();
				}
			}
			else
			{
				text = text.Substring(10).Trim();
			}
		}
		else
		{
			text = text.Substring(num + 11).Trim();
		}
		return new DwgFileItem
		{
			FilePath = path,
			DisplayName = text,
			FileSizeText = ((!fileInfo.Exists) ? "?" : $"{fileInfo.Length / 1024L} KB"),
			Index = index
		};
	}

	private void OnPropertyChanged([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool bGU0h8w0ybrR6PWxJRjV()
	{
		return dsALeGw0I9R0PZnDoUqR == null;
	}
}
