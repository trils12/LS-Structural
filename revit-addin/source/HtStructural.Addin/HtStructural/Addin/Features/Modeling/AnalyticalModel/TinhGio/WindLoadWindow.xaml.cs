using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhGio;

public partial class WindLoadWindow : BaseWindow, IComponentConnector
{

	private bool r6kNDFdesKP;

	internal static object vES6Z964jRVQKFjsFBgh;

	public WindLoadWindow()
	{
		InitializeComponent();
	}

	private void RFwNDkCbrNH(object sender, KeyEventArgs e)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		if (!(DataContext is WindLoadViewModel windLoadViewModel))
		{
			return;
		}
		if ((int)e.Key == 32)
		{
			if (DgStories != null && !nrWNDAcDP8c(DgStories) && ((MultiSelector)DgStories).SelectedItems != null && ((MultiSelector)DgStories).SelectedItems.Count > 0)
			{
				windLoadViewModel.DeleteStoryCommand.Execute(((MultiSelector)DgStories).SelectedItems);
				e.Handled = true;
			}
		}
		else if ((int)e.Key == 65 && (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2 && DgStories != null && !nrWNDAcDP8c(DgStories))
		{
			windLoadViewModel.PasteStoriesFromClipboardCommand.Execute(null);
			e.Handled = true;
		}
	}

	private static bool nrWNDAcDP8c(object object_2)
	{
		IInputElement focusedElement = Keyboard.FocusedElement;
		DependencyObject val = (DependencyObject)((focusedElement is DependencyObject) ? focusedElement : null);
		while (val != null && val != object_2)
		{
			if (!(val is TextBox))
			{
				val = VisualTreeHelper.GetParent(val);
				continue;
			}
			return true;
		}
		return false;
	}


	internal static bool Moj3Gf64NRqGthXl1jUu()
	{
		return vES6Z964jRVQKFjsFBgh == null;
	}
}
