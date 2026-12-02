using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;

public partial class LongitudinalBeamSectionWindow : BaseWindow, IComponentConnector
{
	private readonly DispatcherTimer vCLU8F5L3I6;

	private bool K9jU8YfS1fr;

	private static object EalWyvwhcasw5BXNGpet;

	private LongitudinalBeamSectionViewModel ViewModel => DataContext as LongitudinalBeamSectionViewModel;

	protected override bool UseNonLayeredCustomChrome => true;

	public LongitudinalBeamSectionWindow(LongitudinalBeamSectionViewModel longitudinalBeamSectionViewModel_0)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		InitializeComponent();
		DataContext = longitudinalBeamSectionViewModel_0;
		longitudinalBeamSectionViewModel_0.CloseAction = () =>
		{
			Close();
		};
		longitudinalBeamSectionViewModel_0.HideWindowAction = () =>
		{
			Hide();
		};
		longitudinalBeamSectionViewModel_0.ShowWindowAction = () =>
		{
			Show();
			if (WindowState == WindowState.Minimized)
			{
				WindowState = WindowState.Normal;
			}
			Activate();
		};
		vCLU8F5L3I6 = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(120.0)
		};
		vCLU8F5L3I6.Tick += J5AU81mwvJe;
		Closed += d1PU8ui3Y8P;
	}

	private void d1PU8ui3Y8P(object sender, EventArgs e)
	{
		DispatcherTimer val = vCLU8F5L3I6;
		if (val != null)
		{
			val.Stop();
		}
		if (ViewModel != null)
		{
			ViewModel.JIWUSwGfHlT(null);
			try
			{
				ViewModel.mBlUWV2EdaE?.Dispose();
			}
			catch
			{
			}
		}
	}

	private void J5AU81mwvJe(object sender, EventArgs e)
	{
		vCLU8F5L3I6.Stop();
		if (ViewModel != null && ViewModel.AutoHighlightRevit && ViewModel.SelectedRows != null && ViewModel.SelectedRows.Count != 0)
		{
			ViewModel.w2SUSz53Cdf.Request = RequestId.SelectBeams;
			ViewModel.mBlUWV2EdaE.Raise();
		}
	}

	private void AurU87ypInM(object sender, SelectionChangedEventArgs e)
	{
		if (ViewModel == null || !IsLoaded || !((FrameworkElement)BeamGrid).IsLoaded)
		{
			return;
		}
		List<BeamGroupItem> list = ((MultiSelector)BeamGrid).SelectedItems.Cast<BeamGroupItem>().ToList();
		ViewModel.SelectedRows = list;
		if (list.Count > 0)
		{
			ViewModel.jPpUS4TXUSm();
			if (ViewModel.AutoHighlightRevit)
			{
				vCLU8F5L3I6.Stop();
				vCLU8F5L3I6.Start();
			}
		}
	}

	private void WoHU8OKcOaV(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		if ((int)e.Key != 18 || ViewModel == null || ((MultiSelector)BeamGrid).SelectedItems == null || ((MultiSelector)BeamGrid).SelectedItems.Count == 0)
		{
			return;
		}
		List<BeamGroupItem> list = ((MultiSelector)BeamGrid).SelectedItems.Cast<BeamGroupItem>().ToList();
		if ((Keyboard.Modifiers & (ModifierKeys)4) == (ModifierKeys)4)
		{
			bool isCreateCrossSection = !list.All((BeamGroupItem r) => r.IsCreateCrossSection);
			foreach (BeamGroupItem item in list)
			{
				item.IsCreateCrossSection = isCreateCrossSection;
			}
		}
		else
		{
			bool isCreateLongitudinal = !list.All((BeamGroupItem r) => r.IsCreateLongitudinal);
			foreach (BeamGroupItem item2 in list)
			{
				item2.IsCreateLongitudinal = isCreateLongitudinal;
			}
		}
		e.Handled = true;
	}

	private void eFmU8qR7xBF(object sender, RoutedEventArgs e)
	{
		if (ViewModel == null)
		{
			return;
		}
		foreach (BeamGroupItem item in (((MultiSelector)BeamGrid).SelectedItems.Count > 0) ? ((MultiSelector)BeamGrid).SelectedItems.Cast<BeamGroupItem>().ToList() : ViewModel.BeamGroups.ToList())
		{
			item.IsCreateLongitudinal = true;
		}
	}

	private void uqcU8gTBHIQ(object sender, RoutedEventArgs e)
	{
		if (ViewModel == null)
		{
			return;
		}
		foreach (BeamGroupItem item in (((MultiSelector)BeamGrid).SelectedItems.Count > 0) ? ((MultiSelector)BeamGrid).SelectedItems.Cast<BeamGroupItem>().ToList() : ViewModel.BeamGroups.ToList())
		{
			item.IsCreateCrossSection = true;
		}
	}

	private void E3bU8ay3iw5(object sender, RoutedEventArgs e)
	{
		if (ViewModel == null)
		{
			return;
		}
		foreach (BeamGroupItem item in (((MultiSelector)BeamGrid).SelectedItems.Count > 0) ? ((MultiSelector)BeamGrid).SelectedItems.Cast<BeamGroupItem>().ToList() : ViewModel.BeamGroups.ToList())
		{
			item.IsCreateLongitudinal = true;
			item.IsCreateCrossSection = true;
		}
	}

	private void QVBU8KHLMrp(object sender, RoutedEventArgs e)
	{
		if (ViewModel == null)
		{
			return;
		}
		foreach (BeamGroupItem beamGroup in ViewModel.BeamGroups)
		{
			beamGroup.IsCreateLongitudinal = false;
			beamGroup.IsCreateCrossSection = false;
		}
	}

	private void jvyU8EfPYsA(object sender, RoutedEventArgs e)
	{
		if (ViewModel == null)
		{
			return;
		}
		bool isCreateLongitudinal = (sender as CheckBox)?.IsChecked.GetValueOrDefault() ?? false;
		foreach (BeamGroupItem beamGroup in ViewModel.BeamGroups)
		{
			beamGroup.IsCreateLongitudinal = isCreateLongitudinal;
		}
	}

	private void WQoU84d43Yn(object sender, RoutedEventArgs e)
	{
		if (ViewModel == null)
		{
			return;
		}
		bool isCreateCrossSection = (sender as CheckBox)?.IsChecked.GetValueOrDefault() ?? false;
		foreach (BeamGroupItem beamGroup in ViewModel.BeamGroups)
		{
			beamGroup.IsCreateCrossSection = isCreateCrossSection;
		}
	}


	[CompilerGenerated]
	private void aQRU8oaAaWn()
	{
		Close();
	}

	[CompilerGenerated]
	private void LkDU8kiMoHG()
	{
		Hide();
	}

	[CompilerGenerated]
	private void e1UU8AZXHRh()
	{
		Show();
		if (WindowState == WindowState.Minimized)
		{
			WindowState = WindowState.Normal;
		}
		Activate();
	}

	internal static bool iaWNrawhTlqyagB0Ljmk()
	{
		return EalWyvwhcasw5BXNGpet == null;
	}
}
