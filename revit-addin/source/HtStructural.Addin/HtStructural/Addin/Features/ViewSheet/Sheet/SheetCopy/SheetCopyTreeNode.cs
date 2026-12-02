using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.SheetCopy;

public abstract class SheetCopyTreeNode : INotifyPropertyChanged
{
	private bool? h2QqaX95uy = false;

	[CompilerGenerated]
	private readonly string LCbqKuAoM9;

	[CompilerGenerated]
	private readonly SheetCopyTreeNode? RqiqEDXwDP;

	[CompilerGenerated]
	private readonly ObservableCollection<SheetCopyTreeNode> TNZq4wavl0;

	private static object KfpoobhOyJXcK60o9FsG;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return LCbqKuAoM9;
		}
	}

	public SheetCopyTreeNode? Parent
	{
		[CompilerGenerated]
		get
		{
			return RqiqEDXwDP;
		}
	}

	public ObservableCollection<SheetCopyTreeNode> Children
	{
		[CompilerGenerated]
		get
		{
			return TNZq4wavl0;
		}
	}

	public bool? IsChecked
	{
		get
		{
			return h2QqaX95uy;
		}
		set
		{
			if (h2QqaX95uy == value)
			{
				return;
			}
			h2QqaX95uy = value;
			if (value.HasValue)
			{
				foreach (SheetCopyTreeNode child in Children)
				{
					child.IsChecked = value;
				}
			}
			Parent?.yCVqqKqmcF();
			U5OqgwbwLc("IsChecked");
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected SheetCopyTreeNode(string string_1, SheetCopyTreeNode? parent)
	{
		LCbqKuAoM9 = string_1;
		RqiqEDXwDP = parent;
		TNZq4wavl0 = new ObservableCollection<SheetCopyTreeNode>();
	}

	internal void yCVqqKqmcF()
	{
		if (Children.Count != 0)
		{
			bool flag = Children.All((SheetCopyTreeNode c) => c.IsChecked == true);
			bool flag2 = Children.All((SheetCopyTreeNode c) => c.IsChecked == false);
			bool? flag3;
			if (flag)
			{
				flag3 = true;
			}
			else
			{
				flag3 = (flag2 ? new bool?(false) : ((bool?)null));
			}
			if (h2QqaX95uy != flag3)
			{
				h2QqaX95uy = flag3;
				Parent?.yCVqqKqmcF();
				U5OqgwbwLc("IsChecked");
			}
		}
	}

	public virtual IEnumerable<SheetCopySheetNode> oX5hBWNsIdh()
	{
		foreach (SheetCopyTreeNode child in Children)
		{
			foreach (SheetCopySheetNode item in child.oX5hBWNsIdh())
			{
				yield return item;
			}
		}
	}

	protected void U5OqgwbwLc(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool WtCrkyhOSk9qnM6n2Wn9()
	{
		return KfpoobhOyJXcK60o9FsG == null;
	}
}
