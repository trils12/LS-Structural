using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Detailing.QuickRebarSchedule;

public partial class QuickRebarScheduleWindow : BaseWindow, IComponentConnector
{
	private UIApplication bBJCTeq3VvH;

	private QuickRebarScheduleHandler w4HCTlVgKTw;

	private ExternalEvent EO2CTMBEMPv;

	private bool GxFCT9NdD2V;

	internal static object zgeHXlwEVbC6gZDLO66U;

	public QuickRebarScheduleWindow(UIApplication uiapplication_1, QuickRebarScheduleHandler quickRebarScheduleHandler_1, ExternalEvent externalEvent_1)
	{
		InitializeComponent();
		bBJCTeq3VvH = uiapplication_1;
		w4HCTlVgKTw = quickRebarScheduleHandler_1;
		EO2CTMBEMPv = externalEvent_1;
		QuickRebarScheduleViewModel dataContext = new QuickRebarScheduleViewModel(bBJCTeq3VvH.ActiveUIDocument.Document, vXfCTnjqLe1, gkuCTsXE9Ur, gcFCTHpIyvZ, iU5CTU9sflR);
		DataContext = dataContext;
	}

	private void vXfCTnjqLe1()
	{
		if (DataContext is QuickRebarScheduleViewModel quickRebarScheduleViewModel)
		{
			quickRebarScheduleViewModel.CurrentAction = QuickRebarActionType.CreateSchedule;
		}
		Hide();
		EO2CTMBEMPv.Raise();
	}

	private void gkuCTsXE9Ur()
	{
		if (DataContext is QuickRebarScheduleViewModel quickRebarScheduleViewModel)
		{
			quickRebarScheduleViewModel.CurrentAction = QuickRebarActionType.UpdateParameters;
		}
		Hide();
		EO2CTMBEMPv.Raise();
	}

	private void gcFCTHpIyvZ()
	{
		if (DataContext is QuickRebarScheduleViewModel quickRebarScheduleViewModel)
		{
			quickRebarScheduleViewModel.CurrentAction = QuickRebarActionType.UpdateScheduleSize;
		}
		Hide();
		EO2CTMBEMPv.Raise();
	}

	private void iU5CTU9sflR()
	{
		Close();
	}

	private void PrNCTLUhH48(object sender, RoutedEventArgs e)
	{
		if (DataContext is QuickRebarScheduleViewModel quickRebarScheduleViewModel)
		{
			ColorSelectionDialog colorSelectionDialog = new ColorSelectionDialog();
			colorSelectionDialog.OriginalColor = quickRebarScheduleViewModel.HeaderBgColor.pBpCNtK0Nr8();
			if (colorSelectionDialog.Show() == ItemSelectionDialogResult.Confirmed)
			{
				quickRebarScheduleViewModel.HeaderBgColor = new ScheduleColorItem(colorSelectionDialog.SelectedColor.Red, colorSelectionDialog.SelectedColor.Green, colorSelectionDialog.SelectedColor.Blue);
			}
		}
	}

	private void aqtCTC6dhAl(object sender, RoutedEventArgs e)
	{
		if (DataContext is QuickRebarScheduleViewModel quickRebarScheduleViewModel)
		{
			ColorSelectionDialog colorSelectionDialog = new ColorSelectionDialog();
			colorSelectionDialog.OriginalColor = quickRebarScheduleViewModel.HeaderTextColor.pBpCNtK0Nr8();
			if (colorSelectionDialog.Show() == ItemSelectionDialogResult.Confirmed)
			{
				quickRebarScheduleViewModel.HeaderTextColor = new ScheduleColorItem(colorSelectionDialog.SelectedColor.Red, colorSelectionDialog.SelectedColor.Green, colorSelectionDialog.SelectedColor.Blue);
			}
		}
	}

	private void zjcCTiGhll6(object sender, RoutedEventArgs e)
	{
		if (DataContext is QuickRebarScheduleViewModel quickRebarScheduleViewModel)
		{
			ColorSelectionDialog colorSelectionDialog = new ColorSelectionDialog();
			colorSelectionDialog.OriginalColor = quickRebarScheduleViewModel.BodyTextColor.pBpCNtK0Nr8();
			if (colorSelectionDialog.Show() == ItemSelectionDialogResult.Confirmed)
			{
				quickRebarScheduleViewModel.BodyTextColor = new ScheduleColorItem(colorSelectionDialog.SelectedColor.Red, colorSelectionDialog.SelectedColor.Green, colorSelectionDialog.SelectedColor.Blue);
			}
		}
	}


	internal static bool P5sptNwEnvcESKPdvBtr()
	{
		return zgeHXlwEVbC6gZDLO66U == null;
	}
}
