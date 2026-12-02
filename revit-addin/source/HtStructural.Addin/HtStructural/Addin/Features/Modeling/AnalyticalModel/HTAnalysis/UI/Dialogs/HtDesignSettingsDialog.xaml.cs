using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.UI.Controls;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI.Dialogs;

public partial class HtDesignSettingsDialog : HtDialogShell, IComponentConnector
{
	private readonly HtDesignSettingsViewModel peucGeuyOqu;

	private bool qEicGlkR1ce;

	[CompilerGenerated]
	private string? dincGMebbpy;

	private bool yBocG9KFVoH;

	private static object DEmGWr6zKLmOVPelDQhf;

	public string? DesignRequested
	{
		[CompilerGenerated]
		get
		{
			return dincGMebbpy;
		}
		[CompilerGenerated]
		private set
		{
			dincGMebbpy = value;
		}
	}

	public HtDesignSettingsDialog(HTAnalysisViewModel hTAnalysisViewModel_0, string string_1, int int_0)
	{
		InitializeComponent();
		peucGeuyOqu = new HtDesignSettingsViewModel(hTAnalysisViewModel_0, string_1, int_0);
		DataContext = peucGeuyOqu;
		SearchSelector = (object o) =>
		{
			object obj;
			if (!(o is DesignCategoryItem designCategoryItem))
			{
				if (o != null)
				{
					obj = o.ToString();
					if (obj != null)
					{
						goto IL_0016;
					}
				}
				else
				{
					obj = null;
				}
				return string.Empty;
			}
			obj = designCategoryItem.Title + " " + designCategoryItem.Group;
			goto IL_0016;
			IL_0016:
			return (string)obj;
		};
		Applying += pn6cGLrxnfv;
		PreviewKeyDown += PC3cGiByG4J;
	}

	private void pn6cGLrxnfv(object? sender, DialogApplyEventArgs dialogApplyEventArgs_0)
	{
		if (peucGeuyOqu.Validate(out var error))
		{
			if (!qEicGlkR1ce || peucGeuyOqu.Main.HasValidResults)
			{
				peucGeuyOqu.Apply();
				if (qEicGlkR1ce)
				{
					DesignRequested = peucGeuyOqu.Selected.Key;
				}
				Q11mPBUgT8("Đã lưu thiết lập thiết kế.", StatusLevel.Success);
			}
			else
			{
				dialogApplyEventArgs_0.Cancel = true;
				dialogApplyEventArgs_0.ErrorMessage = "Chưa có kết quả phân tích FEM. Bấm Tính toán (F5) trước khi thiết kế.";
				qEicGlkR1ce = false;
			}
		}
		else
		{
			dialogApplyEventArgs_0.Cancel = true;
			dialogApplyEventArgs_0.ErrorMessage = error;
			qEicGlkR1ce = false;
		}
	}

	private void YQdcGCMO9RF(object sender, RoutedEventArgs e)
	{
		qEicGlkR1ce = true;
		if (!junmbk9anb(bool_1: true))
		{
			qEicGlkR1ce = false;
		}
	}

	private void PC3cGiByG4J(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6 && (int)Keyboard.Modifiers == 2)
		{
			e.Handled = true;
			YQdcGCMO9RF(this, new RoutedEventArgs());
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		if (DialogResult != true)
		{
			peucGeuyOqu.tDQcGRVsTF3();
		}
		peucGeuyOqu.OiecGJYPvZy();
		base.OnClosed(e);
	}


	internal static bool ORSKVf6zEbFWboLvXvHY()
	{
		return DEmGWr6zKLmOVPelDQhf == null;
	}
}
