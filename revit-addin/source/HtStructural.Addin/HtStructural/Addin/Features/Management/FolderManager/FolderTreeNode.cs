using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Management.FolderManager;

public class FolderTreeNode : ObservableObject
{
	private string h8hLjqbWS6b;

	private string h2ELjgXctDx;

	private bool zRxLjakvW8I;

	private bool VbALjK6SBQd;

	private bool fQ9LjE9r9VQ = true;

	private int IahLj4JnJvh;

	[CompilerGenerated]
	private readonly ObservableCollection<FolderTreeNode> u9eLjoNJhBg = new ObservableCollection<FolderTreeNode>();

	internal static object q1IHZIwfg7A3OrafKwM8;

	public int Depth
	{
		get
		{
			return IahLj4JnJvh;
		}
		set
		{
			IahLj4JnJvh = value;
			OnPropertyChanged("Depth");
			OnPropertyChanged("FolderIconColor");
		}
	}

	public string Name
	{
		get
		{
			return h8hLjqbWS6b;
		}
		set
		{
			h8hLjqbWS6b = value;
			OnPropertyChanged("Name");
		}
	}

	public string Description
	{
		get
		{
			return h2ELjgXctDx;
		}
		set
		{
			h2ELjgXctDx = value;
			OnPropertyChanged("Description");
		}
	}

	public bool IsSelected
	{
		get
		{
			return zRxLjakvW8I;
		}
		set
		{
			if (zRxLjakvW8I == value)
			{
				return;
			}
			zRxLjakvW8I = value;
			OnPropertyChanged("IsSelected");
			foreach (FolderTreeNode child in Children)
			{
				child.IsSelected = value;
			}
		}
	}

	public bool Exists
	{
		get
		{
			return VbALjK6SBQd;
		}
		set
		{
			VbALjK6SBQd = value;
			OnPropertyChanged("Exists");
			OnPropertyChanged("StatusText");
			OnPropertyChanged("StatusColor");
			OnPropertyChanged("FolderIconColor");
		}
	}

	public bool IsEmpty
	{
		get
		{
			return fQ9LjE9r9VQ;
		}
		set
		{
			fQ9LjE9r9VQ = value;
			OnPropertyChanged("IsEmpty");
			OnPropertyChanged("StatusText");
			OnPropertyChanged("StatusColor");
			OnPropertyChanged("FolderIconColor");
		}
	}

	public string FolderIcon => "\ued25";

	public Brush FolderIconColor
	{
		get
		{
			if (Depth == 0)
			{
				return new SolidColorBrush(Color.FromRgb(242, 178, 68));
			}
			if (Depth != 1)
			{
				return new SolidColorBrush(Color.FromRgb(118, 194, 137));
			}
			return new SolidColorBrush(Color.FromRgb(74, 159, 229));
		}
	}

	public string StatusText
	{
		get
		{
			if (Exists)
			{
				if (!IsEmpty)
				{
					return "Đã có (Có file)";
				}
				return "Đã có (Trống)";
			}
			return "Sẽ tạo";
		}
	}

	public Brush StatusColor
	{
		get
		{
			if (Exists)
			{
				if (IsEmpty)
				{
					return new SolidColorBrush(Color.FromRgb(240, 173, 78));
				}
				return new SolidColorBrush(Color.FromRgb(92, 184, 92));
			}
			return new SolidColorBrush(Color.FromRgb(214, 80, 64));
		}
	}

	public ObservableCollection<FolderTreeNode> Children
	{
		[CompilerGenerated]
		get
		{
			return u9eLjoNJhBg;
		}
	}

	internal static bool FYoYj5wfaJKFZ5l4Pyvy()
	{
		return q1IHZIwfg7A3OrafKwM8 == null;
	}
}
