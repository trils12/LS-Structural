using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI.Dialogs;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HTAnalysisWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private static HTAnalysisWindow? p6bcN8vkUeW;

	private static bool erKcN50ylDv;

	private bool g3hcNumBIPA;

	private static object? rDoAnp6tMjpdMax1BYqu;

	public static HTAnalysisWindow? ActiveInstance
	{
		[CompilerGenerated]
		get
		{
			return p6bcN8vkUeW;
		}
		[CompilerGenerated]
		set
		{
			p6bcN8vkUeW = value;
		}
	}

	public HTAnalysisViewModel ViewModel => (HTAnalysisViewModel)DataContext;

	public HtFemCanvas? Canvas2D => CanvasViewport?.Canvas2D;

	public HTAnalysisHtFemCanvas? Canvas3D => CanvasViewport?.Canvas3D;

	public HTAnalysisWindow(UIDocument? uidocument_0)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		InitializeComponent();
		ActiveInstance = this;
		HTAnalysisViewModel GSDGuxGnqEC = new HTAnalysisViewModel(uidocument_0);
		DataContext = GSDGuxGnqEC;
		GSDGuxGnqEC.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "IsSectionModalOpen" && GSDGuxGnqEC.IsSectionModalOpen)
			{
				((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					if (GSDGuxGnqEC.IsSectionModalOpen)
					{
						HtSectionDefinitionDialog.zHQcvEfP0Xs(GSDGuxGnqEC);
					}
				}), Array.Empty<object>());
			}
		};
		PreviewKeyDown += (object sender, KeyEventArgs e) =>
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Invalid comparison between Unknown and I4
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Invalid comparison between Unknown and I4
			if (ViewModel != null && ViewModel.IsAnalysisRunning)
			{
				if ((int)e.Key == 13 && ViewModel.CancelAnalysisCommand.CanExecute(null))
				{
					ViewModel.CancelAnalysisCommand.Execute(null);
				}
				e.Handled = true;
			}
			else if ((int)e.Key == 13)
			{
				ViewModel?.HRcNpYRu5AL();
				Canvas2D?.Ia7cZPBAHsZ();
				Canvas3D?.vBIcJNL1AVC();
				e.Handled = true;
			}
		};
		((DispatcherObject)this).Dispatcher.UnhandledException += IH8cNyHOv3x;
		HtFemLogger.Info("Mo cua so Structural 3D FEM");
		Closed += (object? sender, EventArgs e) =>
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			((DispatcherObject)this).Dispatcher.UnhandledException -= IH8cNyHOv3x;
			HtFemLogger.Info("Dong cua so Structural 3D FEM");
			if (p6bcN8vkUeW == this)
			{
				ActiveInstance = null;
			}
			if (HTAnalysisViewModel.ActiveInstance == ViewModel)
			{
				HTAnalysisViewModel.ActiveInstance = null;
			}
		};
	}

	private void IH8cNyHOv3x(object sender, DispatcherUnhandledExceptionEventArgs e)
	{
		Exception exception = e.Exception;
		object obj;
		if (exception != null)
		{
			obj = exception.ToString();
			if (obj != null)
			{
				goto IL_001a;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_001a;
		IL_001a:
		if (!((string)obj).Contains("AnalyticalModel.HTAnalysis"))
		{
			return;
		}
		HtFemLogger.Error("Loi chua xu ly trong Structural 3D FEM", e.Exception);
		e.Handled = true;
		if (erKcN50ylDv)
		{
			return;
		}
		erKcN50ylDv = true;
		try
		{
			if (ViewModel != null)
			{
				ViewModel.StatusMessage = "Đã xảy ra lỗi: " + e.Exception?.Message;
			}
			MessageBox.Show(this, "Đã xảy ra lỗi trong Structural 3D FEM:\n\n" + e.Exception?.Message + "\n\nChi tiết đã được ghi vào nhật ký:\n" + HtFemLogger.CurrentLogFile + "\n\nBạn có thể tiếp tục làm việc; nên lưu phiên (Ctrl+S) rồi kiểm tra lại thao tác vừa thực hiện.", "Structural 3D FEM — Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			erKcN50ylDv = false;
		}
	}


	[CompilerGenerated]
	private void axVcNSHMTa4(object sender, KeyEventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (ViewModel != null && ViewModel.IsAnalysisRunning)
		{
			if ((int)e.Key == 13 && ViewModel.CancelAnalysisCommand.CanExecute(null))
			{
				ViewModel.CancelAnalysisCommand.Execute(null);
			}
			e.Handled = true;
		}
		else if ((int)e.Key == 13)
		{
			ViewModel?.HRcNpYRu5AL();
			Canvas2D?.Ia7cZPBAHsZ();
			Canvas3D?.vBIcJNL1AVC();
			e.Handled = true;
		}
	}

	[CompilerGenerated]
	private void ukhcNWMR2CJ(object? sender, EventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		((DispatcherObject)this).Dispatcher.UnhandledException -= IH8cNyHOv3x;
		HtFemLogger.Info("Dong cua so Structural 3D FEM");
		if (p6bcN8vkUeW == this)
		{
			ActiveInstance = null;
		}
		if (HTAnalysisViewModel.ActiveInstance == ViewModel)
		{
			HTAnalysisViewModel.ActiveInstance = null;
		}
	}

	internal static bool t4VKOV6t9Luv5ITXEnmN()
	{
		return rDoAnp6tMjpdMax1BYqu == null;
	}
}
