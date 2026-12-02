using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.ViewSheet.RenameBeamViews;

public partial class RenameBeamViewsWindow : BaseWindow, IComponentConnector
{
	private readonly ExternalEvent qfRLMpfNAEf;

	private readonly RenameBeamViewsHandler mM4LMtvWPdP;

	private readonly RenameBeamViewsViewModel JHHLMzfQTes;

	private bool WLLL9V6Brxn;

	internal static object u7lv66wfVx7N0vPGDXjs;

	public RenameBeamViewsWindow(UIApplication uiapplication_0, ExternalEvent externalEvent_1, RenameBeamViewsHandler renameBeamViewsHandler_1)
	{
		InitializeComponent();
		qfRLMpfNAEf = externalEvent_1;
		mM4LMtvWPdP = renameBeamViewsHandler_1;
		mM4LMtvWPdP.SourceDocument = uiapplication_0.ActiveUIDocument.Document;
		JHHLMzfQTes = new RenameBeamViewsViewModel();
		DataContext = JHHLMzfQTes;
		mM4LMtvWPdP.ViewModel = JHHLMzfQTes;
		mM4LMtvWPdP.Window = this;
		mM4LMtvWPdP.Action = RenameBeamViewsAction.Scan;
		qfRLMpfNAEf.Raise();
	}

	private void t34LM8lC1al(object sender, RoutedEventArgs e)
	{
		if (mM4LMtvWPdP != null && qfRLMpfNAEf != null)
		{
			mM4LMtvWPdP.Action = RenameBeamViewsAction.Scan;
			qfRLMpfNAEf.Raise();
		}
	}

	private void EnsLM5yL4dI(object sender, RoutedEventArgs e)
	{
		if (JHHLMzfQTes != null)
		{
			JHHLMzfQTes.SelectedScope = RenameBeamViewsScope.SelectedSheets;
		}
		if (mM4LMtvWPdP != null && qfRLMpfNAEf != null)
		{
			mM4LMtvWPdP.Action = RenameBeamViewsAction.Scan;
			qfRLMpfNAEf.Raise();
		}
	}

	private void HPDLMuG5YTb(object sender, RoutedEventArgs e)
	{
		if (JHHLMzfQTes == null)
		{
			return;
		}
		if (sender == RbCategoryBeam)
		{
			JHHLMzfQTes.SelectedCategoryFilter = ElementCategoryType.Beam;
		}
		else if (sender != RbCategoryFndBeam)
		{
			if (sender != RbCategoryColumn)
			{
				if (sender != RbCategoryFoundation)
				{
					if (sender == RbCategoryAll)
					{
						JHHLMzfQTes.SelectedCategoryFilter = ElementCategoryType.All;
					}
				}
				else
				{
					JHHLMzfQTes.SelectedCategoryFilter = ElementCategoryType.Foundation;
				}
			}
			else
			{
				JHHLMzfQTes.SelectedCategoryFilter = ElementCategoryType.Column;
			}
		}
		else
		{
			JHHLMzfQTes.SelectedCategoryFilter = ElementCategoryType.FoundationBeam;
		}
	}

	private void BsTLM1QqZUL(object sender, RoutedEventArgs e)
	{
		JHHLMzfQTes.ActiveFilter = "all";
	}

	private void jOMLM7hfbAp(object sender, RoutedEventArgs e)
	{
		JHHLMzfQTes.ActiveFilter = "changed";
	}

	private void cU8LMOntFls(object sender, RoutedEventArgs e)
	{
		JHHLMzfQTes.ActiveFilter = "mcd";
	}

	private void wx8LMqG3Rpk(object sender, RoutedEventArgs e)
	{
		JHHLMzfQTes.ActiveFilter = "mcn";
	}

	private void hiiLMgI5URY(object sender, RoutedEventArgs e)
	{
		JHHLMzfQTes.ActiveFilter = "split";
	}

	private void pKJLMaSdX1w(object sender, RoutedEventArgs e)
	{
		if (sender is CheckBox checkBox)
		{
			JHHLMzfQTes.b1JLMTJNsBB(checkBox.IsChecked == true);
		}
	}

	private void SCULMKop92T(object sender, RoutedEventArgs e)
	{
		JHHLMzfQTes.b1JLMTJNsBB(bool_4: true);
	}

	private void hTyLMEPRBwb(object sender, RoutedEventArgs e)
	{
		JHHLMzfQTes.b1JLMTJNsBB(bool_4: false);
	}

	private void mj6LM489tuK(object sender, RoutedEventArgs e)
	{
		JHHLMzfQTes.qcALM3u58RG();
	}

	private void QsILMoqwNYq(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 18)
		{
			List<BeamViewRenameItem> list = ((MultiSelector)ViewDataGrid).SelectedItems.OfType<BeamViewRenameItem>().ToList();
			if (list.Count > 0)
			{
				bool value = !list.First().IsSelected;
				JHHLMzfQTes.nXNLMZKFNA2(list, value);
				e.Handled = true;
			}
		}
	}

	private void XVNLMkUEQ6m(object sender, RoutedEventArgs e)
	{
		List<BeamViewRenameItem> list = ((MultiSelector)ViewDataGrid).SelectedItems.OfType<BeamViewRenameItem>().ToList();
		if (list.Count > 0)
		{
			JHHLMzfQTes.nXNLMZKFNA2(list, true);
		}
		else
		{
			TaskDialog.Show("Hướng dẫn", "Vui lòng giữ phím Shift hoặc Ctrl để bôi đen các dòng trên bảng trước khi bấm nút này.");
		}
	}

	private void gALLMAKXlin(object sender, RoutedEventArgs e)
	{
		List<BeamViewRenameItem> list = ((MultiSelector)ViewDataGrid).SelectedItems.OfType<BeamViewRenameItem>().ToList();
		if (list.Count > 0)
		{
			JHHLMzfQTes.nXNLMZKFNA2(list, false);
		}
	}

	private void c6fLMFa1Jg7(object sender, RoutedEventArgs e)
	{
		mM4LMtvWPdP.Action = RenameBeamViewsAction.Scan;
		qfRLMpfNAEf.Raise();
	}

	private void K0XLMYi2J45(object sender, RoutedEventArgs e)
	{
		if (JHHLMzfQTes.SelectedCount != 0)
		{
			mM4LMtvWPdP.Action = RenameBeamViewsAction.Execute;
			qfRLMpfNAEf.Raise();
		}
		else
		{
			TaskDialog.Show("Thông báo", "Vui lòng tích chọn ít nhất 1 View trong danh sách để đổi tên.");
		}
	}

	private void pW5LMdiMoJD(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool BWi9lmwfnig9GwBOusii()
	{
		return u7lv66wfVx7N0vPGDXjs == null;
	}
}
