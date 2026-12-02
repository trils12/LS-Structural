using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

public sealed class Cad2dViewRowItem : ObservableObject
{
	private bool XRsc2sZ1p5H;

	[CompilerGenerated]
	private Cad2dSyncPlanItem KPSc2HGdkgZ;

	private static object PsY7eKrnzVZ5M01A2Wup;

	public Cad2dSyncPlanItem Item
	{
		[CompilerGenerated]
		get
		{
			return KPSc2HGdkgZ;
		}
		[CompilerGenerated]
		set
		{
			KPSc2HGdkgZ = value;
		}
	}

	public bool Selected
	{
		get
		{
			return XRsc2sZ1p5H;
		}
		set
		{
			XRsc2sZ1p5H = value;
			OnPropertyChanged("Selected");
		}
	}

	public string ViewId => Item.Frame.ViewId;

	public string ViewName => Item.Frame.ViewName;

	public string Scale => "1:" + Item.Frame.RequestedScale;

	public string Sheet => Item.Frame.SheetNumber;

	public string Status => Item.Status;

	public string Message => Item.Message;

	public bool CanSync => Item.CanSync;

	internal static bool tJLWmDrsVj8GD7LQReHE()
	{
		return PsY7eKrnzVZ5M01A2Wup == null;
	}
}
