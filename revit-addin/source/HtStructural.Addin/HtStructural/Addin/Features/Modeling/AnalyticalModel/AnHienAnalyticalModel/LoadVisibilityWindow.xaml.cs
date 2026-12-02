using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnHienAnalyticalModel;

public partial class LoadVisibilityWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private LoadVisibilityHandler VDRjNMCIM80;

	private ExternalEvent L04jN9UQepm;

	private bool yL9jNxgUQGy;

	private static object MAwPCl60FaaxSeYiY4Yr;

	public LoadVisibilityWindow(UIApplication uiapplication_0)
	{
		InitializeComponent();
		VDRjNMCIM80 = new LoadVisibilityHandler();
		L04jN9UQepm = ExternalEvent.Create(VDRjNMCIM80);
		LoadVisibilityViewModel loadVisibilityViewModel = new LoadVisibilityViewModel(VDRjNMCIM80, L04jN9UQepm, uiapplication_0.ActiveUIDocument);
		VDRjNMCIM80.FacjxQslwWj(loadVisibilityViewModel);
		DataContext = loadVisibilityViewModel;
	}

	private void pFBjNUO0867(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void tHfjNLp8lIp(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: ComponentColorGroup tag }))
		{
			return;
		}
		using ColorDialog colorDialog = new ColorDialog();
		colorDialog.FullOpen = true;
		if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			tag.ColorHex = $"#{colorDialog.Color.R:X2}{colorDialog.Color.G:X2}{colorDialog.Color.B:X2}";
		}
	}

	private void I2gjNCA4DKZ(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: LoadGroupItem tag }))
		{
			return;
		}
		using ColorDialog colorDialog = new ColorDialog();
		colorDialog.FullOpen = true;
		if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			tag.ColorHex = $"#{colorDialog.Color.R:X2}{colorDialog.Color.G:X2}{colorDialog.Color.B:X2}";
			if (DataContext is LoadVisibilityViewModel loadVisibilityViewModel)
			{
				loadVisibilityViewModel.TogglingItem = tag;
				loadVisibilityViewModel.itojjn00jWg(LoadVisibilityRequestId.ApplyLoadColor);
			}
		}
	}

	private void VemjNibmo4M(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: LoadCaseColorGroup tag }))
		{
			return;
		}
		using ColorDialog colorDialog = new ColorDialog();
		colorDialog.FullOpen = true;
		if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			tag.ColorHex = $"#{colorDialog.Color.R:X2}{colorDialog.Color.G:X2}{colorDialog.Color.B:X2}";
		}
	}

	private void sZAjNewJc0B(object sender, RoutedEventArgs e)
	{
		if (!(DataContext is LoadVisibilityViewModel loadVisibilityViewModel))
		{
			return;
		}
		using ColorDialog colorDialog = new ColorDialog();
		colorDialog.FullOpen = true;
		if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			loadVisibilityViewModel.NodeSettings.ConnectedColorHex = $"#{colorDialog.Color.R:X2}{colorDialog.Color.G:X2}{colorDialog.Color.B:X2}";
		}
	}

	private void t87jNlHCKHb(object sender, RoutedEventArgs e)
	{
		if (!(DataContext is LoadVisibilityViewModel loadVisibilityViewModel))
		{
			return;
		}
		using ColorDialog colorDialog = new ColorDialog();
		colorDialog.FullOpen = true;
		if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			loadVisibilityViewModel.NodeSettings.UnconnectedColorHex = $"#{colorDialog.Color.R:X2}{colorDialog.Color.G:X2}{colorDialog.Color.B:X2}";
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		if (DataContext is LoadVisibilityViewModel loadVisibilityViewModel)
		{
			loadVisibilityViewModel.Dispose();
		}
		if (L04jN9UQepm != null)
		{
			L04jN9UQepm = null;
		}
		base.OnClosed(e);
	}


	internal static bool gWo7am60YK44E4AALSgK()
	{
		return MAwPCl60FaaxSeYiY4Yr == null;
	}
}
