using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Setup.CommandPalette;

public class CommandPaletteItem : INotifyPropertyChanged
{
	private bool WnQLyk5bRsd;

	[CompilerGenerated]
	private string v5tLyAJpph6;

	[CompilerGenerated]
	private string wiULyFHGcGU;

	[CompilerGenerated]
	private string mb0LyYYY788;

	[CompilerGenerated]
	private string brqLydwQXAA;

	[CompilerGenerated]
	private string s38Lyp3orlk;

	[CompilerGenerated]
	private string Qr9Lyt6UFL9;

	[CompilerGenerated]
	private Type vIOLyz4P31N;

	[CompilerGenerated]
	private string hBDLSV7Kkx9;

	private bool WpaLSnGOBX6;

	private static object iykofKwumnOLx9aaC3EK;

	public string CommandName
	{
		[CompilerGenerated]
		get
		{
			return v5tLyAJpph6;
		}
		[CompilerGenerated]
		set
		{
			v5tLyAJpph6 = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return wiULyFHGcGU;
		}
		[CompilerGenerated]
		set
		{
			wiULyFHGcGU = value;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return mb0LyYYY788;
		}
		[CompilerGenerated]
		set
		{
			mb0LyYYY788 = value;
		}
	}

	public string Group
	{
		[CompilerGenerated]
		get
		{
			return brqLydwQXAA;
		}
		[CompilerGenerated]
		set
		{
			brqLydwQXAA = value;
		}
	}

	public string GroupColor
	{
		[CompilerGenerated]
		get
		{
			return s38Lyp3orlk;
		}
		[CompilerGenerated]
		set
		{
			s38Lyp3orlk = value;
		}
	}

	public string IconImagePath
	{
		[CompilerGenerated]
		get
		{
			return Qr9Lyt6UFL9;
		}
		[CompilerGenerated]
		set
		{
			Qr9Lyt6UFL9 = value;
		}
	}

	public Type CommandType
	{
		[CompilerGenerated]
		get
		{
			return vIOLyz4P31N;
		}
		[CompilerGenerated]
		set
		{
			vIOLyz4P31N = value;
		}
	}

	public string IconData
	{
		[CompilerGenerated]
		get
		{
			return hBDLSV7Kkx9;
		}
		[CompilerGenerated]
		set
		{
			hBDLSV7Kkx9 = value;
		}
	}

	public bool HasSvg => !string.IsNullOrEmpty(IconData);

	public bool IsEnabled
	{
		get
		{
			return WnQLyk5bRsd;
		}
		set
		{
			if (WnQLyk5bRsd != value)
			{
				WnQLyk5bRsd = value;
				OnPropertyChanged("IsEnabled");
			}
		}
	}

	public bool IsPriority
	{
		get
		{
			return WpaLSnGOBX6;
		}
		set
		{
			if (WpaLSnGOBX6 != value)
			{
				WpaLSnGOBX6 = value;
				OnPropertyChanged("IsPriority");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool D1wBJuwujwEm97CxKiQc()
	{
		return iykofKwumnOLx9aaC3EK == null;
	}
}
