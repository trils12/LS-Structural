using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

public class FoundationViewAssignment : INotifyPropertyChanged
{
	[CompilerGenerated]
	private FoundationViewItem orHUFMx5O9b;

	[CompilerGenerated]
	private FoundationViewKind ct9UF9OREY6;

	private string IyKUFxxrttJ;

	internal static object wMTKkmw6c6sJi5AlGZdH;

	public FoundationViewItem ViewItem
	{
		[CompilerGenerated]
		get
		{
			return orHUFMx5O9b;
		}
		[CompilerGenerated]
		set
		{
			orHUFMx5O9b = value;
		}
	}

	public ElementId Id => ViewItem?.Id;

	public string Name
	{
		get
		{
			FoundationViewItem viewItem = ViewItem;
			object obj;
			if (viewItem != null)
			{
				obj = viewItem.Name;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public FoundationViewKind Kind
	{
		[CompilerGenerated]
		get
		{
			return ct9UF9OREY6;
		}
		[CompilerGenerated]
		set
		{
			ct9UF9OREY6 = value;
		}
	}

	public string KindLabel
	{
		get
		{
			if (Kind != FoundationViewKind.Section)
			{
				if (Kind != FoundationViewKind.TopRebar)
				{
					if (Kind != FoundationViewKind.BottomRebar)
					{
						return "Mặt bằng / MCD / Khác";
					}
					return "Thép dưới";
				}
				return "Thép trên";
			}
			return "MCN";
		}
	}

	public string Status
	{
		get
		{
			return IyKUFxxrttJ;
		}
		set
		{
			IyKUFxxrttJ = value;
			PfwUFlvOH6j("Status");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void PfwUFlvOH6j([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool USVf5bw6T3xeogsbNSUj()
	{
		return wMTKkmw6c6sJi5AlGZdH == null;
	}
}
