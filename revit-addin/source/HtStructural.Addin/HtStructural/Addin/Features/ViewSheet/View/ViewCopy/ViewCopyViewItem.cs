using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.ViewSheet.View.ViewCopy;

using View = Autodesk.Revit.DB.View;

public sealed class ViewCopyViewItem : ObservableObject
{
	private readonly Action exFopx4aor;

	private bool wIeotxumfv;

	[CompilerGenerated]
	private readonly View Xnhoz8jjEm;

	[CompilerGenerated]
	private readonly string qitkVoBMwg;

	private static object niiayehqgw3VHpkol1k2;

	public View View
	{
		[CompilerGenerated]
		get
		{
			return Xnhoz8jjEm;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return qitkVoBMwg;
		}
	}

	public bool IsSelected
	{
		get
		{
			return wIeotxumfv;
		}
		set
		{
			if (wIeotxumfv != value)
			{
				wIeotxumfv = value;
				OnPropertyChanged("IsSelected");
				exFopx4aor();
			}
		}
	}

	public ViewCopyViewItem(View view_1, Action action_1)
	{
		Xnhoz8jjEm = view_1 ?? throw new ArgumentNullException("view");
		exFopx4aor = action_1 ?? throw new ArgumentNullException("selectionChanged");
		qitkVoBMwg = view_1.Name;
	}

	internal static bool kTwLtShqakW914MPNbAu()
	{
		return niiayehqgw3VHpkol1k2 == null;
	}
}
