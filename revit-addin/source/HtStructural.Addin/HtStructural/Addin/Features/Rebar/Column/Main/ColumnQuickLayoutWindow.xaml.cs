using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public partial class ColumnQuickLayoutWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Controls.DataGridTextColumn QZksQpYNvQX;
	internal global::System.Windows.Controls.DataGridTextColumn xvdsQt52i8Q;
	internal global::System.Windows.Controls.DataGridTextColumn foBsQzlHgbh;
	internal global::System.Windows.Controls.DataGridTextColumn vAes6VYceFB;
	internal global::System.Windows.Controls.DataGridTextColumn Jb7s6nk74pj;
	internal global::System.Windows.Controls.DataGridTextColumn MAls6s2MNwN;
	internal global::System.Windows.Controls.DataGridTextColumn msls6HAOb6E;
	internal global::System.Windows.Controls.DataGridTextColumn XGBs6UqfQHj;
	internal global::System.Windows.Controls.DataGridTextColumn Dyfs6LBymor;
	internal global::System.Windows.Controls.DataGridTextColumn lSPs6CpNkH1;
	internal global::System.Windows.Controls.DataGridTextColumn Gbfs6iQYf8b;
	internal global::System.Windows.Controls.DataGridTextColumn ztUs6TkdnOG;
	internal global::System.Windows.Controls.DataGridTextColumn bwrs6eKZVla;
	internal global::System.Windows.Controls.DataGridTextColumn JcVs6lrEtBt;
	internal global::System.Windows.Controls.DataGridTextColumn rncs6MbJDmg;
	internal global::System.Windows.Controls.DataGridTextColumn FIHs69mB1kF;
	internal global::System.Windows.Controls.DataGridTextColumn OBks6xPT8Yd;
	internal global::System.Windows.Controls.DataGridTextColumn zEDs6mtugfr;
	internal global::System.Windows.Controls.DataGridTextColumn icGs6jVkULq;
	internal global::System.Windows.Controls.DataGridCheckBoxColumn qUcs6N6l2ta;
	internal global::System.Windows.Controls.DataGridCheckBoxColumn MHMs6cApt7Y;
	internal global::System.Windows.Controls.DataGridTextColumn oKNs63yrGYB;
	internal global::System.Windows.Controls.DataGridTextColumn jWgs6Z6ewf8;
	internal global::System.Windows.Controls.DataGridTextColumn w6ms6PZUeRR;
	internal global::System.Windows.Controls.DataGridTextColumn Qmds6Rv1M8O;
	internal global::System.Windows.Controls.DataGridTextColumn XPus6JvI7K3;
	internal global::System.Windows.Controls.DataGridCheckBoxColumn cP1s6Dryihq;
	internal global::System.Windows.Controls.DataGridCheckBoxColumn w6js6bSCTE3;
	private bool bZgs6vR3Pg4;

	private static object jLhu8hwMiOdwoBv24q2e;

	public ColumnQuickLayoutWindow()
	{
		InitializeComponent();
	}

	private void zkAsQYfI9fx(object sender, RoutedEventArgs e)
	{
		if (DataContext is ColumnQuickLayoutViewModel columnQuickLayoutViewModel)
		{
			columnQuickLayoutViewModel.IsConfirmed = true;
			DialogResult = true;
			Close();
		}
	}

	private void Fx5sQd5JDBa(object sender, RoutedEventArgs e)
	{
		if (QZksQpYNvQX != null)
		{
			Visibility visibility = Visibility.Visible;
			Visibility visibility2 = Visibility.Collapsed;
			bool valueOrDefault = ((ToggleButton)chkBasic).IsChecked == true;
			((DataGridColumn)QZksQpYNvQX).Visibility = ((!valueOrDefault) ? visibility2 : visibility);
			((DataGridColumn)xvdsQt52i8Q).Visibility = ((!valueOrDefault) ? visibility2 : visibility);
			((DataGridColumn)foBsQzlHgbh).Visibility = ((!valueOrDefault) ? visibility2 : visibility);
			((DataGridColumn)vAes6VYceFB).Visibility = (valueOrDefault ? visibility : visibility2);
			((DataGridColumn)Jb7s6nk74pj).Visibility = ((!valueOrDefault) ? visibility2 : visibility);
			bool valueOrDefault2 = ((ToggleButton)chkMainRebar).IsChecked == true;
			((DataGridColumn)MAls6s2MNwN).Visibility = (valueOrDefault2 ? visibility : visibility2);
			((DataGridColumn)msls6HAOb6E).Visibility = (valueOrDefault2 ? visibility : visibility2);
			((DataGridColumn)XGBs6UqfQHj).Visibility = ((!valueOrDefault2) ? visibility2 : visibility);
			((DataGridColumn)Dyfs6LBymor).Visibility = (valueOrDefault2 ? visibility : visibility2);
			((DataGridColumn)lSPs6CpNkH1).Visibility = (valueOrDefault2 ? visibility : visibility2);
			((DataGridColumn)Gbfs6iQYf8b).Visibility = ((!valueOrDefault2) ? visibility2 : visibility);
			((DataGridColumn)ztUs6TkdnOG).Visibility = ((!valueOrDefault2) ? visibility2 : visibility);
			bool valueOrDefault3 = ((ToggleButton)chkStirrup).IsChecked == true;
			((DataGridColumn)bwrs6eKZVla).Visibility = (valueOrDefault3 ? visibility : visibility2);
			((DataGridColumn)JcVs6lrEtBt).Visibility = (valueOrDefault3 ? visibility : visibility2);
			((DataGridColumn)rncs6MbJDmg).Visibility = (valueOrDefault3 ? visibility : visibility2);
			((DataGridColumn)FIHs69mB1kF).Visibility = (valueOrDefault3 ? visibility : visibility2);
			bool valueOrDefault4 = ((ToggleButton)chkDowelAnchor).IsChecked == true;
			((DataGridColumn)OBks6xPT8Yd).Visibility = ((!valueOrDefault4) ? visibility2 : visibility);
			((DataGridColumn)zEDs6mtugfr).Visibility = ((!valueOrDefault4) ? visibility2 : visibility);
			((DataGridColumn)icGs6jVkULq).Visibility = ((!valueOrDefault4) ? visibility2 : visibility);
			((DataGridColumn)qUcs6N6l2ta).Visibility = ((!valueOrDefault4) ? visibility2 : visibility);
			((DataGridColumn)MHMs6cApt7Y).Visibility = (valueOrDefault4 ? visibility : visibility2);
			bool valueOrDefault5 = ((ToggleButton)chkSettings).IsChecked == true;
			((DataGridColumn)oKNs63yrGYB).Visibility = ((!valueOrDefault5) ? visibility2 : visibility);
			((DataGridColumn)jWgs6Z6ewf8).Visibility = ((!valueOrDefault5) ? visibility2 : visibility);
			((DataGridColumn)w6ms6PZUeRR).Visibility = ((!valueOrDefault5) ? visibility2 : visibility);
			((DataGridColumn)Qmds6Rv1M8O).Visibility = ((!valueOrDefault5) ? visibility2 : visibility);
			((DataGridColumn)XPus6JvI7K3).Visibility = (valueOrDefault5 ? visibility : visibility2);
			((DataGridColumn)cP1s6Dryihq).Visibility = ((!valueOrDefault5) ? visibility2 : visibility);
			((DataGridColumn)w6js6bSCTE3).Visibility = (valueOrDefault5 ? visibility : visibility2);
		}
	}


	internal static bool EPoqOpwMepM8AjiaoOxH()
	{
		return jLhu8hwMiOdwoBv24q2e == null;
	}
}
