using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI.Dialogs;

public partial class HtMaterialDefinitionDialog : HtDialogShell, IComponentConnector
{
	private readonly HtMaterialDefinitionViewModel j9acGgkseAP;

	private bool iMpcGafLZR9;

	internal static object GZPdv06zpyO4D9jnYO8f;

	public HtMaterialDefinitionDialog(HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		InitializeComponent();
		j9acGgkseAP = new HtMaterialDefinitionViewModel(hTAnalysisViewModel_0);
		DataContext = j9acGgkseAP;
		SearchSelector = (object o) =>
		{
			object obj;
			if (!(o is MaterialDefinitionItem materialDefinitionItem))
			{
				if (o != null)
				{
					obj = o.ToString();
					if (obj != null)
					{
						goto IL_0039;
					}
				}
				else
				{
					obj = null;
				}
				return string.Empty;
			}
			obj = materialDefinitionItem.Name + " " + materialDefinitionItem.GroupName;
			goto IL_0039;
			IL_0039:
			return (string)obj;
		};
		Applying += kWXcGOX5rYS;
	}

	private void kWXcGOX5rYS(object? sender, DialogApplyEventArgs dialogApplyEventArgs_0)
	{
		if (!j9acGgkseAP.Validate(out var error))
		{
			dialogApplyEventArgs_0.Cancel = true;
			dialogApplyEventArgs_0.ErrorMessage = error;
		}
		else
		{
			j9acGgkseAP.xbHcvIatrqC();
		}
	}

	public static bool? PwncGqZntLm(HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		Application current = Application.Current;
		HTAnalysisWindow window_ = ((current == null) ? null : current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault());
		return new HtMaterialDefinitionDialog(hTAnalysisViewModel_0).z6kmDwBupQ(window_);
	}


	internal static bool qFuY7R6zt9g3tOkE4455()
	{
		return GZPdv06zpyO4D9jnYO8f == null;
	}
}
