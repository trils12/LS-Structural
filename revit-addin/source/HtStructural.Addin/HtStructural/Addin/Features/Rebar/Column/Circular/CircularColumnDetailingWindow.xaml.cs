using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using HtStructural.Addin.Features.Rebar.Column.Circular.Services;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Column.Circular;

public partial class CircularColumnDetailingWindow : BaseWindow, IComponentConnector
{
	private CircularColumnDetailingViewModel mKCsw0y6n3k;

	private readonly CircularColumnDrawingCanvas NM5sw2TZ7XF;

	private readonly DispatcherTimer Odjswf34kky;

	private bool cdaswIW1Yyf;

	internal static object en98EcwltfneoAhcO9as;

	protected override bool UseNonLayeredCustomChrome => true;

	public CircularColumnDetailingWindow(CircularColumnDetailingViewModel circularColumnDetailingViewModel_1)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		InitializeComponent();
		NM5sw2TZ7XF = new CircularColumnDrawingCanvas();
		((Decorator)ShopCanvasHost).Child = NM5sw2TZ7XF;
		Odjswf34kky = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(60.0)
		};
		Odjswf34kky.Tick += (object? sender, EventArgs e) =>
		{
			Odjswf34kky.Stop();
			mKCsw0y6n3k?.IW3H63YbKqE(bool_13: false);
		};
		Gy7sw3T4CTx();
		mKCsw0y6n3k = circularColumnDetailingViewModel_1;
		DataContext = mKCsw0y6n3k;
		YRIswZVTOA2(mKCsw0y6n3k);
		Loaded += Window_Loaded;
		Closed += g3Oswvq6Csu;
		DataContextChanged += cFJswBp05sn;
	}

	private void Gy7sw3T4CTx()
	{
		NM5sw2TZ7XF.StirrupPairPicked += (int int_0, int int_1, int int_2) =>
		{
			mKCsw0y6n3k?.myIH6bpcMd2(int_0, int_1, int_2);
		};
		NM5sw2TZ7XF.ViewBlockDragged += (string string_0, double double_0, double double_1) =>
		{
			mKCsw0y6n3k?.dFZH6vDZ3Ud(string_0, double_0, double_1);
		};
		NM5sw2TZ7XF.TagOffsetDragged += (int int_0, Point point_0) =>
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			mKCsw0y6n3k?.mUYH6BGJk43(int_0, point_0);
		};
		NM5sw2TZ7XF.HoverInfoChanged += (string string_0) =>
		{
			if (mKCsw0y6n3k != null && !string.IsNullOrEmpty(string_0))
			{
				mKCsw0y6n3k.HoverHintText = string_0;
			}
		};
	}

	private void YRIswZVTOA2(CircularColumnDetailingViewModel circularColumnDetailingViewModel_1)
	{
		if (circularColumnDetailingViewModel_1 != null)
		{
			circularColumnDetailingViewModel_1.ShopPageUpdated += qw0swRxhuRl;
			circularColumnDetailingViewModel_1.FitShopViewRequested += pHhswJcwtaG;
			circularColumnDetailingViewModel_1.ShopRebuildDebouncedRequested += lXOswDfdBtm;
			circularColumnDetailingViewModel_1.PropertyChanged += Ftqswbp2GQ8;
			NM5sw2TZ7XF.IsPickStirrupMode = circularColumnDetailingViewModel_1.IsPickStirrupMode;
			NM5sw2TZ7XF.PickIsClosedMode = circularColumnDetailingViewModel_1.IsClosedTiePickMode;
			NM5sw2TZ7XF.ShowLinkArrows = circularColumnDetailingViewModel_1.Model?.ShowLinkArrows ?? true;
		}
	}

	private void aM2swPeiHC0(CircularColumnDetailingViewModel circularColumnDetailingViewModel_1)
	{
		if (circularColumnDetailingViewModel_1 != null)
		{
			circularColumnDetailingViewModel_1.ShopPageUpdated -= qw0swRxhuRl;
			circularColumnDetailingViewModel_1.FitShopViewRequested -= pHhswJcwtaG;
			circularColumnDetailingViewModel_1.ShopRebuildDebouncedRequested -= lXOswDfdBtm;
			circularColumnDetailingViewModel_1.PropertyChanged -= Ftqswbp2GQ8;
		}
	}

	private void qw0swRxhuRl(CircularColumnDrawingPage circularColumnDrawingPage_0, bool bool_2)
	{
		NM5sw2TZ7XF.ShowLinkArrows = circularColumnDrawingPage_0?.SourceModel?.ShowLinkArrows ?? mKCsw0y6n3k?.Model?.ShowLinkArrows ?? true;
		NM5sw2TZ7XF.hOJCXeYgehf(circularColumnDrawingPage_0, bool_2);
	}

	private void pHhswJcwtaG()
	{
		NM5sw2TZ7XF.NwaCXlnWC4l();
	}

	private void lXOswDfdBtm()
	{
		Odjswf34kky.Stop();
		Odjswf34kky.Start();
	}

	private void Ftqswbp2GQ8(object sender, PropertyChangedEventArgs e)
	{
		if (mKCsw0y6n3k != null)
		{
			if (e.PropertyName == "IsPickStirrupMode")
			{
				NM5sw2TZ7XF.IsPickStirrupMode = mKCsw0y6n3k.IsPickStirrupMode;
			}
			else if (e.PropertyName == "IsClosedTiePickMode")
			{
				NM5sw2TZ7XF.PickIsClosedMode = mKCsw0y6n3k.IsClosedTiePickMode;
			}
		}
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		mKCsw0y6n3k?.IW3H63YbKqE(bool_13: true);
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			NM5sw2TZ7XF?.NwaCXlnWC4l();
		}), (DispatcherPriority)3, Array.Empty<object>());
	}

	private void g3Oswvq6Csu(object sender, EventArgs e)
	{
		Odjswf34kky.Stop();
		aM2swPeiHC0(mKCsw0y6n3k);
	}

	private void cFJswBp05sn(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue is CircularColumnDetailingViewModel dZg3JWHQeSSuDqgPryHd_)
		{
			aM2swPeiHC0(dZg3JWHQeSSuDqgPryHd_);
		}
		mKCsw0y6n3k = e.NewValue as CircularColumnDetailingViewModel;
		if (mKCsw0y6n3k != null)
		{
			YRIswZVTOA2(mKCsw0y6n3k);
		}
	}

	private void hTxswGO6YtX(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6 && sender is TextBox textBox)
		{
			textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
			Keyboard.ClearFocus();
			e.Handled = true;
		}
	}


	[CompilerGenerated]
	private void OPaswhX54FQ(object? sender, EventArgs e)
	{
		Odjswf34kky.Stop();
		mKCsw0y6n3k?.IW3H63YbKqE(bool_13: false);
	}

	[CompilerGenerated]
	private void LYrswwfCtZ9(int int_0, int int_1, int int_2)
	{
		mKCsw0y6n3k?.myIH6bpcMd2(int_0, int_1, int_2);
	}

	[CompilerGenerated]
	private void QHfswQ2HHRA(string string_0, double double_0, double double_1)
	{
		mKCsw0y6n3k?.dFZH6vDZ3Ud(string_0, double_0, double_1);
	}

	[CompilerGenerated]
	private void xOxsw649gdo(int int_0, Point point_0)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		mKCsw0y6n3k?.mUYH6BGJk43(int_0, point_0);
	}

	[CompilerGenerated]
	private void IU2swroVqNF(string string_0)
	{
		if (mKCsw0y6n3k != null && !string.IsNullOrEmpty(string_0))
		{
			mKCsw0y6n3k.HoverHintText = string_0;
		}
	}

	[CompilerGenerated]
	private void YifswXDHTWi()
	{
		NM5sw2TZ7XF?.NwaCXlnWC4l();
	}

	internal static bool hhkHlZwlzEifmr0Ap52b()
	{
		return en98EcwltfneoAhcO9as == null;
	}
}
