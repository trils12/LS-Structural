using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

public partial class ConvertToVaryingSetView : BaseWindow, IComponentConnector
{
	private readonly ConvertToVaryingSetViewModel G5EeUn36eDM;

	private bool JDceUslSdiV;

	internal static object SoGyBfQlrHyJkry8cUHO;

	public ConvertToVaryingSetView(ConvertToVaryingSetViewModel convertToVaryingSetViewModel_1)
	{
		try
		{
			LogHelper.Log("[ConvertToVaryingSetView] Constructor started");
			InitializeComponent();
			G5EeUn36eDM = convertToVaryingSetViewModel_1;
			DataContext = G5EeUn36eDM;
			Loaded += (object sender, RoutedEventArgs e) =>
			{
				try
				{
					((UIElement)SpacingTextBox)?.Focus();
				}
				catch
				{
				}
			};
			LogHelper.Log("[ConvertToVaryingSetView] Constructor completed");
		}
		catch (Exception ex)
		{
			LogHelper.Log("[ConvertToVaryingSetView] Constructor error: " + ex.Message);
			throw;
		}
	}

	private void sO1eHtq3mDM(object sender, RoutedEventArgs e)
	{
		try
		{
			LogHelper.Log("[ConvertToVaryingSetView] OK clicked");
			if (G5EeUn36eDM.Spacing > 0.0)
			{
				if (G5EeUn36eDM.Spacing >= 50.0 || MessageBox.Show($"Spacing {G5EeUn36eDM.Spacing}mm khá nhỏ. Bạn có chắc chắn muốn tiếp tục?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
				{
					G5EeUn36eDM.DialogResult = true;
					DialogResult = true;
					LogHelper.Log("[ConvertToVaryingSetView] Closing with OK");
					Close();
				}
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_SpacingMustBePositive, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("[ConvertToVaryingSetView] OK error: " + ex.Message);
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void WtBeHzBuLWQ(object sender, RoutedEventArgs e)
	{
		try
		{
			LogHelper.Log("[ConvertToVaryingSetView] Cancel clicked");
			G5EeUn36eDM.DialogResult = false;
			DialogResult = false;
			Close();
		}
		catch (Exception ex)
		{
			LogHelper.Log("[ConvertToVaryingSetView] Cancel error: " + ex.Message);
		}
	}


	[CompilerGenerated]
	private void KCbeUV28HdF(object sender, RoutedEventArgs e)
	{
		try
		{
			((UIElement)SpacingTextBox)?.Focus();
		}
		catch
		{
		}
	}

	internal static bool b5JyruQlXhSHqWbo9PFp()
	{
		return SoGyBfQlrHyJkry8cUHO == null;
	}
}
