using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Estimation.Cost;

public class WbsNode : INotifyPropertyChanged
{
	private bool zdln4bk5kxH;

	[CompilerGenerated]
	private string wD5n4vAHY89 = string.Empty;

	[CompilerGenerated]
	private string QFjn4B7D7oj = string.Empty;

	[CompilerGenerated]
	private bool rO4n4Ge8Sfp;

	[CompilerGenerated]
	private double Be1n4hToeo4;

	[CompilerGenerated]
	private ObservableCollection<WbsNode> hdyn4wIUSOB = new ObservableCollection<WbsNode>();

	[CompilerGenerated]
	private bool tuDn4QwRVAi = true;

	private static object oEhUPlhtAUnLrdUKqmQ3;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return wD5n4vAHY89;
		}
		[CompilerGenerated]
		set
		{
			wD5n4vAHY89 = value;
		}
	}

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return QFjn4B7D7oj;
		}
		[CompilerGenerated]
		set
		{
			QFjn4B7D7oj = value;
		}
	}

	public bool IsLevelNode
	{
		[CompilerGenerated]
		get
		{
			return rO4n4Ge8Sfp;
		}
		[CompilerGenerated]
		set
		{
			rO4n4Ge8Sfp = value;
		}
	}

	public double Elevation
	{
		[CompilerGenerated]
		get
		{
			return Be1n4hToeo4;
		}
		[CompilerGenerated]
		set
		{
			Be1n4hToeo4 = value;
		}
	}

	public ObservableCollection<WbsNode> Children
	{
		[CompilerGenerated]
		get
		{
			return hdyn4wIUSOB;
		}
		[CompilerGenerated]
		set
		{
			hdyn4wIUSOB = value;
		}
	}

	public bool IsExpanded
	{
		[CompilerGenerated]
		get
		{
			return tuDn4QwRVAi;
		}
		[CompilerGenerated]
		set
		{
			tuDn4QwRVAi = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return zdln4bk5kxH;
		}
		set
		{
			if (zdln4bk5kxH != value)
			{
				zdln4bk5kxH = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool iIoT7ghtFB68498ygxK1()
	{
		return oEhUPlhtAUnLrdUKqmQ3 == null;
	}
}
