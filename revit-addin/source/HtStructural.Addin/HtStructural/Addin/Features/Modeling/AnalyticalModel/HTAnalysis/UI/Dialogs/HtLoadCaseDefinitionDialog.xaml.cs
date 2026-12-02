using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI.Dialogs;

public partial class HtLoadCaseDefinitionDialog : HtDialogShell, IComponentConnector
{
	private readonly HtLoadCaseDefinitionViewModel qv2cBPi9m4R;

	private bool JD6cBRDmWZO;

	private static object m0f95q6z2vjVb7OGTjit;

	public HtLoadCaseDefinitionDialog(HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		InitializeComponent();
		qv2cBPi9m4R = new HtLoadCaseDefinitionViewModel(hTAnalysisViewModel_0);
		DataContext = qv2cBPi9m4R;
		Applying += aaGcB3LnR9L;
	}

	private void aaGcB3LnR9L(object? sender, DialogApplyEventArgs dialogApplyEventArgs_0)
	{
		if (!qv2cBPi9m4R.Validate(out var error))
		{
			dialogApplyEventArgs_0.Cancel = true;
			dialogApplyEventArgs_0.ErrorMessage = error;
		}
		else
		{
			qv2cBPi9m4R.cr1cBl8ci5t();
		}
	}

	public static bool? MXOcBZNEgLj(HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		Application current = Application.Current;
		HTAnalysisWindow window_ = ((current == null) ? null : current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault());
		return new HtLoadCaseDefinitionDialog(hTAnalysisViewModel_0).z6kmDwBupQ(window_);
	}


	internal static bool oKWl9p6zf0WmMO6Zp7fq()
	{
		return m0f95q6z2vjVb7OGTjit == null;
	}
}
