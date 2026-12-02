using System.ComponentModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.ViewModels;

namespace HtStructural.Addin.Features.Rebar.Column.Marks;

public class ColumnMarkPreviewItem : INotifyPropertyChanged
{
	private string iE4H1xl3obS;

	[CompilerGenerated]
	private ColumnRole oSpH1mp8xLt;

	[CompilerGenerated]
	private string tMaH1jfmH51;

	[CompilerGenerated]
	private int r3hH1ND52Q5;

	[CompilerGenerated]
	private int s5BH1cxrmp6;

	[CompilerGenerated]
	private string unHH1TTl1FM;

	[CompilerGenerated]
	private string rabH13rJBLr;

	internal static object QCSTdAwN3mUuMTOeWBHV;

	public string ProposedMark
	{
		get
		{
			return iE4H1xl3obS;
		}
		set
		{
			if (iE4H1xl3obS != value)
			{
				iE4H1xl3obS = value;
				ec0H194tELZ("ProposedMark");
			}
		}
	}

	public ColumnRole Role
	{
		[CompilerGenerated]
		get
		{
			return oSpH1mp8xLt;
		}
		[CompilerGenerated]
		set
		{
			oSpH1mp8xLt = value;
		}
	}

	public string RoleText
	{
		[CompilerGenerated]
		get
		{
			return tMaH1jfmH51;
		}
		[CompilerGenerated]
		set
		{
			tMaH1jfmH51 = value;
		}
	}

	public int ChainCount
	{
		[CompilerGenerated]
		get
		{
			return r3hH1ND52Q5;
		}
		[CompilerGenerated]
		set
		{
			r3hH1ND52Q5 = value;
		}
	}

	public int Count
	{
		[CompilerGenerated]
		get
		{
			return s5BH1cxrmp6;
		}
		[CompilerGenerated]
		set
		{
			s5BH1cxrmp6 = value;
		}
	}

	public string Section
	{
		[CompilerGenerated]
		get
		{
			return unHH1TTl1FM;
		}
		[CompilerGenerated]
		set
		{
			unHH1TTl1FM = value;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return rabH13rJBLr;
		}
		[CompilerGenerated]
		set
		{
			rabH13rJBLr = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void ec0H194tELZ([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool ecPvMOwNZKLgicX3Bg2b()
	{
		return QCSTdAwN3mUuMTOeWBHV == null;
	}
}
