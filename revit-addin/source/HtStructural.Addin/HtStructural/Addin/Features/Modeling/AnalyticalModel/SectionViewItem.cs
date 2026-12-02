using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class SectionViewItem : ObservableObject
{
	private bool qgiHCaBQfsm;

	[CompilerGenerated]
	private readonly ViewSection QNTHCKRqsg8;

	internal static object LQ7WxKwxbh3lPiayoiVk;

	public ViewSection View
	{
		[CompilerGenerated]
		get
		{
			return QNTHCKRqsg8;
		}
	}

	public string Name => View.Name;

	public bool IsSelected
	{
		get
		{
			return qgiHCaBQfsm;
		}
		set
		{
			qgiHCaBQfsm = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public SectionViewItem(ViewSection viewSection_1)
	{
		QNTHCKRqsg8 = viewSection_1;
	}

	internal static bool RCuKa0wxvfQ79mGamZGl()
	{
		return LQ7WxKwxbh3lPiayoiVk == null;
	}
}
