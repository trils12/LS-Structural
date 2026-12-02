using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.HtSteel.UI.Controls;

public partial class HtSteelPartListDrawer : UserControl, IComponentConnector
{
	private bool U1QMG3u6j3O;

	private HtSteelWorkspaceViewModel? yQYMGZCZl1W;


	private bool QfvMGPjWYlT;

	private static object bY7BIkQ8WhVM1ZcdLStC;

	public HtSteelPartListDrawer()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		DataContextChanged += (object sender, DependencyPropertyChangedEventArgs e) =>
		{
			if (yQYMGZCZl1W != null)
			{
				yQYMGZCZl1W.PropertyChanged -= V5oMGjZUTcN;
			}
			yQYMGZCZl1W = e.NewValue as HtSteelWorkspaceViewModel;
			if (yQYMGZCZl1W != null)
			{
				yQYMGZCZl1W.PropertyChanged += V5oMGjZUTcN;
			}
		};
	}

	private void V5oMGjZUTcN(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName != "Selection" || yQYMGZCZl1W == null || U1QMG3u6j3O)
		{
			return;
		}
		U1QMG3u6j3O = true;
		try
		{
			HashSet<string> hashSet = new HashSet<string>(yQYMGZCZl1W.Selection);
			((MultiSelector)PartGrid).SelectedItems.Clear();
			PartListItem partListItem = null;
			foreach (PartListItem partRow in yQYMGZCZl1W.PartRows)
			{
				if (hashSet.Contains(partRow.Id))
				{
					((MultiSelector)PartGrid).SelectedItems.Add(partRow);
					if (partListItem == null)
					{
						partListItem = partRow;
					}
				}
			}
			if (partListItem != null)
			{
				((DataGrid)PartGrid).ScrollIntoView((object)partListItem);
			}
		}
		finally
		{
			U1QMG3u6j3O = false;
		}
	}

	private void PLLMGND5mBO(object sender, SelectionChangedEventArgs e)
	{
		if (U1QMG3u6j3O || yQYMGZCZl1W == null)
		{
			return;
		}
		U1QMG3u6j3O = true;
		try
		{
			List<string> ireadOnlyCollection_ = (from r in ((MultiSelector)PartGrid).SelectedItems.OfType<PartListItem>()
				select r.Id).ToList();
			yQYMGZCZl1W.S2HMCvswLBs(ireadOnlyCollection_);
		}
		finally
		{
			U1QMG3u6j3O = false;
		}
	}

	private void dmjMGcBIj0U(object sender, MouseButtonEventArgs e)
	{
		HtSteelWorkspaceViewModel? htSteelWorkspaceViewModel2 = yQYMGZCZl1W;
		if (htSteelWorkspaceViewModel2 != null && htSteelWorkspaceViewModel2.FitSelectionCommand.CanExecute(null))
		{
			yQYMGZCZl1W.FitSelectionCommand.Execute(null);
		}
	}

	[CompilerGenerated]
	private void x60MGTqWHT0(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (yQYMGZCZl1W != null)
		{
			yQYMGZCZl1W.PropertyChanged -= V5oMGjZUTcN;
		}
		yQYMGZCZl1W = e.NewValue as HtSteelWorkspaceViewModel;
		if (yQYMGZCZl1W != null)
		{
			yQYMGZCZl1W.PropertyChanged += V5oMGjZUTcN;
		}
	}

	internal static bool uNaejMQ88gL9qE5gP0lE()
	{
		return bY7BIkQ8WhVM1ZcdLStC == null;
	}
}
