using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI.Dialogs;

public partial class HtLoadComboDefinitionDialog : HtDialogShell, IComponentConnector
{
	private readonly LoadComboDefinitionViewModel PR3cGnH43OW;

	private bool kLTcGsxDICy;

	private static object iEmYg86zq9QdgQ583DjC;

	public HtLoadComboDefinitionDialog(HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		InitializeComponent();
		PR3cGnH43OW = new LoadComboDefinitionViewModel(hTAnalysisViewModel_0);
		DataContext = PR3cGnH43OW;
		Applying += P6QcBzg7KqC;
	}

	private void P6QcBzg7KqC(object? sender, DialogApplyEventArgs dialogApplyEventArgs_0)
	{
		if (PR3cGnH43OW.Validate(out var error))
		{
			PR3cGnH43OW.wSKcBgRVIaH();
			return;
		}
		dialogApplyEventArgs_0.Cancel = true;
		dialogApplyEventArgs_0.ErrorMessage = error;
	}

	public static bool? yr0cGVSh5qT(HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		Application current = Application.Current;
		HTAnalysisWindow window_ = ((current == null) ? null : current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault());
		return new HtLoadComboDefinitionDialog(hTAnalysisViewModel_0).z6kmDwBupQ(window_);
	}


	internal static bool drlghv6zghEaJu2NJbvU()
	{
		return iEmYg86zq9QdgQ583DjC == null;
	}
}
