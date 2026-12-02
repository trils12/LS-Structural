using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Management.FolderManager;

public class RealFolderNode : ObservableObject
{
	private string Wn6LjFJ9vRt;

	private string w4pLjYMcZA5;

	private int hbLLjdQHlxy;

	[CompilerGenerated]
	private readonly ObservableCollection<RealFolderNode> CXVLjpUmcHV = new ObservableCollection<RealFolderNode>();

	internal static object RlgFvwwfEXLTmdhfTo8E;

	public string Name
	{
		get
		{
			return Wn6LjFJ9vRt;
		}
		set
		{
			Wn6LjFJ9vRt = value;
			OnPropertyChanged("Name");
		}
	}

	public string FullPath
	{
		get
		{
			return w4pLjYMcZA5;
		}
		set
		{
			w4pLjYMcZA5 = value;
			OnPropertyChanged("FullPath");
		}
	}

	public int Depth
	{
		get
		{
			return hbLLjdQHlxy;
		}
		set
		{
			hbLLjdQHlxy = value;
			OnPropertyChanged("Depth");
			OnPropertyChanged("FolderIconColor");
		}
	}

	public Brush FolderIconColor
	{
		get
		{
			if (Depth != 0)
			{
				if (Depth != 1)
				{
					return new SolidColorBrush(Color.FromRgb(118, 194, 137));
				}
				return new SolidColorBrush(Color.FromRgb(74, 159, 229));
			}
			return new SolidColorBrush(Color.FromRgb(242, 178, 68));
		}
	}

	public ObservableCollection<RealFolderNode> Children
	{
		[CompilerGenerated]
		get
		{
			return CXVLjpUmcHV;
		}
	}

	internal static bool HKHV5Ywf4WtshISJmaRE()
	{
		return RlgFvwwfEXLTmdhfTo8E == null;
	}
}
