using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

public partial class TinhSanWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	internal global::System.Windows.Controls.DataGridTextColumn fri9rfm0bHJ;
	internal global::System.Windows.Controls.DataGridTextColumn Hmj9rIKxXD6;
	internal global::System.Windows.Controls.DataGridTextColumn TKx9rWF85vA;
	internal global::System.Windows.Controls.DataGridTextColumn o9M9rSm7DYA;
	internal global::System.Windows.Controls.DataGridTextColumn qMZ9r5PFdLH;
	internal global::System.Windows.Controls.DataGridTextColumn VgK9rue9jxJ;
	internal global::System.Windows.Controls.DataGridTextColumn bYY9r1ele3M;
	internal global::System.Windows.Controls.DataGridTextColumn vmn9r7FeZD4;
	private class nMNSy1DBdWBUyYTSmyUr
	{
		[CompilerGenerated]
		private string RWrDBpq0dd2 = "";

		[CompilerGenerated]
		private string HWKDBts1ro6 = "";

		[CompilerGenerated]
		private string DqgDBz5bH2Z = "";

		[CompilerGenerated]
		private double EYhDGVrDGC1;

		[CompilerGenerated]
		private double TohDGnw6kyf;

		[CompilerGenerated]
		private double DOLDGsy7XP5;

		[CompilerGenerated]
		private double VVDDGHWxgnV;

		[CompilerGenerated]
		private double tdwDGUjaEs3;

		[CompilerGenerated]
		private double v8SDGLTj5Qx;

		[CompilerGenerated]
		private string yPcDGCcvED9;

		[CompilerGenerated]
		private string KBLDGiIFFMm;

		[CompilerGenerated]
		private string ynxDGebFpQ3;

		[CompilerGenerated]
		private string Pa9DGlnuXbo;

		[CompilerGenerated]
		private bool WhlDGM7I92y;

		[CompilerGenerated]
		private bool xs6DG9wuEph;

		[CompilerGenerated]
		private double MhCDGxoBAWN;

		[CompilerGenerated]
		private double j9HDGmmhH7g;

		[CompilerGenerated]
		private string RH5DGj2Uu2d;

		[CompilerGenerated]
		private string hwlDGN1Xvyx;

		[CompilerGenerated]
		private string RkODGcHGnNZ;

		private static object Cp5ZB3f8Zew3gkiyFwSG;

		public string StripName
		{
			[CompilerGenerated]
			get
			{
				return RWrDBpq0dd2;
			}
			[CompilerGenerated]
			set
			{
				RWrDBpq0dd2 = value;
			}
		}

		public string StoryName
		{
			[CompilerGenerated]
			get
			{
				return HWKDBts1ro6;
			}
			[CompilerGenerated]
			set
			{
				HWKDBts1ro6 = value;
			}
		}

		public string Direction
		{
			[CompilerGenerated]
			get
			{
				return DqgDBz5bH2Z;
			}
			[CompilerGenerated]
			set
			{
				DqgDBz5bH2Z = value;
			}
		}

		public double StartX
		{
			[CompilerGenerated]
			get
			{
				return EYhDGVrDGC1;
			}
			[CompilerGenerated]
			set
			{
				EYhDGVrDGC1 = value;
			}
		}

		public double StartY
		{
			[CompilerGenerated]
			get
			{
				return TohDGnw6kyf;
			}
			[CompilerGenerated]
			set
			{
				TohDGnw6kyf = value;
			}
		}

		public double EndX
		{
			[CompilerGenerated]
			get
			{
				return DOLDGsy7XP5;
			}
			[CompilerGenerated]
			set
			{
				DOLDGsy7XP5 = value;
			}
		}

		public double EndY
		{
			[CompilerGenerated]
			get
			{
				return VVDDGHWxgnV;
			}
			[CompilerGenerated]
			set
			{
				VVDDGHWxgnV = value;
			}
		}

		public double StationX
		{
			[CompilerGenerated]
			get
			{
				return tdwDGUjaEs3;
			}
			[CompilerGenerated]
			set
			{
				tdwDGUjaEs3 = value;
			}
		}

		public double StationY
		{
			[CompilerGenerated]
			get
			{
				return v8SDGLTj5Qx;
			}
			[CompilerGenerated]
			set
			{
				v8SDGLTj5Qx = value;
			}
		}

		public string RebarLayout_Top
		{
			[CompilerGenerated]
			get
			{
				return yPcDGCcvED9;
			}
			[CompilerGenerated]
			set
			{
				yPcDGCcvED9 = value;
			}
		}

		public string RebarLayout_Bot
		{
			[CompilerGenerated]
			get
			{
				return KBLDGiIFFMm;
			}
			[CompilerGenerated]
			set
			{
				KBLDGiIFFMm = value;
			}
		}

		public string Fs_Top
		{
			[CompilerGenerated]
			get
			{
				return ynxDGebFpQ3;
			}
			[CompilerGenerated]
			set
			{
				ynxDGebFpQ3 = value;
			}
		}

		public string Fs_Bot
		{
			[CompilerGenerated]
			get
			{
				return Pa9DGlnuXbo;
			}
			[CompilerGenerated]
			set
			{
				Pa9DGlnuXbo = value;
			}
		}

		public bool IsFsTopOk
		{
			[CompilerGenerated]
			get
			{
				return WhlDGM7I92y;
			}
			[CompilerGenerated]
			set
			{
				WhlDGM7I92y = value;
			}
		}

		public bool IsFsBotOk
		{
			[CompilerGenerated]
			get
			{
				return xs6DG9wuEph;
			}
			[CompilerGenerated]
			set
			{
				xs6DG9wuEph = value;
			}
		}

		public double M_Top
		{
			[CompilerGenerated]
			get
			{
				return MhCDGxoBAWN;
			}
			[CompilerGenerated]
			set
			{
				MhCDGxoBAWN = value;
			}
		}

		public double M_Bot
		{
			[CompilerGenerated]
			get
			{
				return j9HDGmmhH7g;
			}
			[CompilerGenerated]
			set
			{
				j9HDGmmhH7g = value;
			}
		}

		public string CrackShort
		{
			[CompilerGenerated]
			get
			{
				return RH5DGj2Uu2d;
			}
			[CompilerGenerated]
			set
			{
				RH5DGj2Uu2d = value;
			}
		}

		public string CrackLong
		{
			[CompilerGenerated]
			get
			{
				return hwlDGN1Xvyx;
			}
			[CompilerGenerated]
			set
			{
				hwlDGN1Xvyx = value;
			}
		}

		public string CrackStatus
		{
			[CompilerGenerated]
			get
			{
				return RkODGcHGnNZ;
			}
			[CompilerGenerated]
			set
			{
				RkODGcHGnNZ = value;
			}
		}

		internal static bool P6G9NQf8Pe9JyNojGSWN()
		{
			return Cp5ZB3f8Zew3gkiyFwSG == null;
		}
	}

	private readonly object GAN9rD7RIWI;

	private double Mmd9rbQsDdp = 1.0;

	private double JjD9rvyK1EE;

	private double aiM9rBbus79;

	private bool Yx19rGmptlD;

	private Point Twr9rhZoslU;

	private double ogI9rwlZKjV;

	private double q489rQoLSq3;

	private Point Urw9r6cuOm4;

	private bool eVA9rrnw5m3;

	private Rectangle aJD9rXrIcAc;

	private List<Color> lmp9r0mHDtl = new List<Color>
	{
		Color.FromRgb(0, 229, byte.MaxValue),
		Color.FromRgb(byte.MaxValue, 193, 7),
		Color.FromRgb(139, 195, 74),
		Color.FromRgb(233, 30, 99),
		Color.FromRgb(156, 39, 176),
		Color.FromRgb(byte.MaxValue, 87, 34),
		Color.FromRgb(76, 175, 80),
		Color.FromRgb(3, 169, 244),
		Color.FromRgb(205, 220, 57),
		Color.FromRgb(byte.MaxValue, 235, 59),
		Color.FromRgb(0, 150, 136)
	};

	private Dictionary<string, Color> fes9r2CEWGM = new Dictionary<string, Color>();

	private bool qdq9rOq1N8a;

	internal static object fTOuofQtwyFoTJ1aajMk;

	public TinhSanWindow(TinhSanViewModel tinhSanViewModel_0)
	{
		InitializeComponent();
		GAN9rD7RIWI = tinhSanViewModel_0;
		((TinhSanViewModel)GAN9rD7RIWI).RequestCloseCommand = new RelayCommand((object object_11) =>
		{
			Close();
		});
		DataContext = GAN9rD7RIWI;
		((ObservableObject)GAN9rD7RIWI).PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "ShowStripName" || e.PropertyName == "ShowTopRebar" || e.PropertyName == "ShowBotRebar" || e.PropertyName == "ShowAddRebar" || e.PropertyName == "ShowFsRatio" || e.PropertyName == "PlanFontSize" || e.PropertyName == "TextOffsetTop" || e.PropertyName == "TextOffsetBot" || e.PropertyName == "ShowBeams" || e.PropertyName == "ShowColumns" || e.PropertyName == "ShowSlabs" || e.PropertyName == "ShowAllStations" || e.PropertyName == "ShowCrackInfo" || e.PropertyName == "ShowPX" || e.PropertyName == "ShowPY" || e.PropertyName == "SelectedStripNames")
			{
				CkF9riiBwmV();
			}
		};
	}

	private void QV196ahGg72(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void KFb96KIp9s5(object sender, RoutedEventArgs e)
	{
		if (fri9rfm0bHJ != null)
		{
			Visibility visibility = ((((ToggleButton)chkShowTheoryRebar).IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			Visibility visibility2 = ((((ToggleButton)chkShowMoment).IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			Visibility visibility3 = ((((ToggleButton)chkShowCrackDetails).IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			((DataGridColumn)Hmj9rIKxXD6).Visibility = visibility;
			((DataGridColumn)TKx9rWF85vA).Visibility = visibility;
			((DataGridColumn)fri9rfm0bHJ).Visibility = visibility2;
			((DataGridColumn)o9M9rSm7DYA).Visibility = visibility2;
			((DataGridColumn)qMZ9r5PFdLH).Visibility = visibility3;
			((DataGridColumn)VgK9rue9jxJ).Visibility = visibility3;
			((DataGridColumn)bYY9r1ele3M).Visibility = visibility3;
			((DataGridColumn)vmn9r7FeZD4).Visibility = visibility3;
		}
	}

	private void w6b96E4jgP8(object sender, DataGridCellEditEndingEventArgs e)
	{
		if (e.EditAction != DataGridEditAction.Commit || !(e.Row.Item is SlabSummaryRow slabSummaryRow) || !(e.EditingElement is TextBox { Text: var text }))
		{
			return;
		}
		string text2 = text?.Trim();
		if (string.IsNullOrEmpty(text2))
		{
			return;
		}
		DataGridTextColumn obj = e.Column as DataGridTextColumn;
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			object header = obj.Header;
			if (header == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = header.ToString();
				if (obj2 != null)
				{
					goto IL_003f;
				}
			}
		}
		obj2 = "";
		goto IL_003f;
		IL_003f:
		string text3 = (string)obj2;
		double safetyFactorTop = ((TinhSanViewModel)GAN9rD7RIWI).Config.SafetyFactorTop;
		double safetyFactorBot = ((TinhSanViewModel)GAN9rD7RIWI).Config.SafetyFactorBot;
		if (text3.Contains("Top"))
		{
			double num = qNP964Bwi0g(text2);
			if (!(num <= 0.0))
			{
				slabSummaryRow.AsProv_Top = Math.Round(num, 1);
				double num2 = ((slabSummaryRow.AsReq_Top <= 0.0) ? double.PositiveInfinity : (num / slabSummaryRow.AsReq_Top));
				slabSummaryRow.Fs_Top = (double.IsInfinity(num2) ? "-" : Math.Round(num2, 1).ToString("F1"));
				slabSummaryRow.IsFsTopOk = num2 >= safetyFactorTop;
			}
		}
		else if (text3.Contains("Bot"))
		{
			double num3 = qNP964Bwi0g(text2);
			if (num3 > 0.0)
			{
				slabSummaryRow.AsProv_Bot = Math.Round(num3, 1);
				double num4 = ((slabSummaryRow.AsReq_Bot <= 0.0) ? double.PositiveInfinity : (num3 / slabSummaryRow.AsReq_Bot));
				slabSummaryRow.Fs_Bot = (double.IsInfinity(num4) ? "-" : Math.Round(num4, 1).ToString("F1"));
				slabSummaryRow.IsFsBotOk = num4 >= safetyFactorBot;
			}
		}
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			((ItemsControl)dgSummaryResults).Items.Refresh();
		}), (DispatcherPriority)4, Array.Empty<object>());
	}

	private static double qNP964Bwi0g(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			double num = 0.0;
			string[] array = string_0.Split('+');
			for (int i = 0; i < array.Length; i++)
			{
				Match match = Regex.Match(array[i].Trim(), "(\\d+)\\s*a\\s*(\\d+)");
				if (match.Success)
				{
					int num2 = int.Parse(match.Groups[1].Value);
					int num3 = int.Parse(match.Groups[2].Value);
					if (num3 > 0 && num2 > 0)
					{
						num += 1000.0 / (double)num3 * (Math.PI * (double)num2 * (double)num2 / 4.0);
					}
				}
			}
			return num;
		}
		return 0.0;
	}

	private void wIU96ockcOP(object sender, RoutedEventArgs e)
	{
		if (((TinhSanViewModel)GAN9rD7RIWI).ManualThickness > 0.0)
		{
			double manualThickness = ((TinhSanViewModel)GAN9rD7RIWI).ManualThickness;
			int num = 0;
			if (((MultiSelector)dgForceResults).SelectedItems == null || ((MultiSelector)dgForceResults).SelectedItems.Count <= 0)
			{
				foreach (EtabsForceResult forceResult in ((TinhSanViewModel)GAN9rD7RIWI).ForceResults)
				{
					forceResult.StripThickness = manualThickness;
					num++;
				}
				((TinhSanViewModel)GAN9rD7RIWI).nIw9QZJap2K(manualThickness);
			}
			else
			{
				foreach (object selectedItem in ((MultiSelector)dgForceResults).SelectedItems)
				{
					if (selectedItem is EtabsForceResult etabsForceResult)
					{
						etabsForceResult.StripThickness = manualThickness;
						num++;
					}
				}
				((TinhSanViewModel)GAN9rD7RIWI).ves9Q351qfF(((MultiSelector)dgForceResults).SelectedItems, manualThickness);
			}
			((ItemsControl)dgForceResults).Items.Refresh();
			MessageBox.Show($"Đã áp dụng h = {manualThickness} mm cho {num} dòng.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			MessageBox.Show("Chiều dày sàn phải > 0.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void BuA96k9UFwX(object sender, RoutedEventArgs e)
	{
		if (((MultiSelector)dgUlsCombos).SelectedItems == null || ((MultiSelector)dgUlsCombos).SelectedItems.Count == 0)
		{
			return;
		}
		foreach (object selectedItem in ((MultiSelector)dgUlsCombos).SelectedItems)
		{
			if (selectedItem is SlabComboSelectionItem slabComboSelectionItem)
			{
				slabComboSelectionItem.IsSelected = true;
			}
		}
		((ItemsControl)dgUlsCombos).Items.Refresh();
	}

	private void pic96AFJ3FB(object sender, RoutedEventArgs e)
	{
		if (((MultiSelector)dgUlsCombos).SelectedItems == null || ((MultiSelector)dgUlsCombos).SelectedItems.Count == 0)
		{
			return;
		}
		foreach (object selectedItem in ((MultiSelector)dgUlsCombos).SelectedItems)
		{
			if (selectedItem is SlabComboSelectionItem slabComboSelectionItem)
			{
				slabComboSelectionItem.IsSelected = false;
			}
		}
		((ItemsControl)dgUlsCombos).Items.Refresh();
	}

	private void EPv96FZgmhP(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: not null, DataContext: var dataContext, IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		if (!(dataContext is SlabComboSelectionItem) || !((MultiSelector)dgUlsCombos).SelectedItems.Contains(dataContext))
		{
			return;
		}
		foreach (object selectedItem in ((MultiSelector)dgUlsCombos).SelectedItems)
		{
			if (selectedItem is SlabComboSelectionItem slabComboSelectionItem)
			{
				slabComboSelectionItem.IsSelected = valueOrDefault;
			}
		}
	}

	private void w9Y96YHqTy2(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key != 18 || !(sender is DataGrid dataGrid) || dataGrid.SelectedItems.Count <= 0)
		{
			return;
		}
		bool isSelected = true;
		if (dataGrid.SelectedItems[0] is SlabComboSelectionItem slabComboSelectionItem)
		{
			isSelected = !slabComboSelectionItem.IsSelected;
		}
		foreach (object selectedItem in dataGrid.SelectedItems)
		{
			if (selectedItem is SlabComboSelectionItem slabComboSelectionItem2)
			{
				slabComboSelectionItem2.IsSelected = isSelected;
			}
		}
		e.Handled = true;
	}

	private void yN396dxEKIk(object sender, SizeChangedEventArgs e)
	{
		CkF9riiBwmV();
	}

	private void Nf696pPiiVI(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)SlabPlanCanvas);
		double mmd9rbQsDdp = Mmd9rbQsDdp;
		Mmd9rbQsDdp *= ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
		Mmd9rbQsDdp = Math.Max(0.1, Math.Min(20.0, Mmd9rbQsDdp));
		double num = Mmd9rbQsDdp / mmd9rbQsDdp;
		JjD9rvyK1EE = position.X - num * (position.X - JjD9rvyK1EE);
		aiM9rBbus79 = position.Y - num * (position.Y - aiM9rBbus79);
		CkF9riiBwmV();
	}

	private void vWu96t9EdjK(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Yx19rGmptlD = true;
		Twr9rhZoslU = e.GetPosition((IInputElement)SlabPlanCanvas);
		ogI9rwlZKjV = JjD9rvyK1EE;
		q489rQoLSq3 = aiM9rBbus79;
		((UIElement)SlabPlanCanvas).CaptureMouse();
	}

	private void fhd96zvjSQG(object sender, MouseButtonEventArgs e)
	{
		Yx19rGmptlD = false;
		((UIElement)SlabPlanCanvas).ReleaseMouseCapture();
	}

	private void lZM9rVt1RKZ(object sender, MouseEventArgs e)
	{
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (!Yx19rGmptlD)
		{
			if (!eVA9rrnw5m3)
			{
				return;
			}
			Point position = e.GetPosition((IInputElement)SlabPlanCanvas);
			double num = position.X - Urw9r6cuOm4.X;
			double num2 = position.Y - Urw9r6cuOm4.Y;
			if (Math.Sqrt(num * num + num2 * num2) > 4.0)
			{
				if (aJD9rXrIcAc == null)
				{
					aJD9rXrIcAc = new Rectangle
					{
						Stroke = new SolidColorBrush(Color.FromRgb(26, 115, 232)),
						StrokeThickness = 1.0,
						StrokeDashArray = new DoubleCollection { 3.0, 3.0 },
						Fill = new SolidColorBrush(Color.FromArgb(51, 26, 115, 232)),
						IsHitTestVisible = false
					};
					((Panel)SlabPlanCanvas).Children.Add(aJD9rXrIcAc);
				}
				double length = Math.Min(Urw9r6cuOm4.X, position.X);
				double length2 = Math.Min(Urw9r6cuOm4.Y, position.Y);
				double width = Math.Abs(num);
				double height = Math.Abs(num2);
				Canvas.SetLeft(aJD9rXrIcAc, length);
				Canvas.SetTop(aJD9rXrIcAc, length2);
				aJD9rXrIcAc.Width = width;
				aJD9rXrIcAc.Height = height;
			}
		}
		else
		{
			Point position2 = e.GetPosition((IInputElement)SlabPlanCanvas);
			JjD9rvyK1EE = ogI9rwlZKjV + (position2.X - Twr9rhZoslU.X);
			aiM9rBbus79 = q489rQoLSq3 + (position2.Y - Twr9rhZoslU.Y);
			CkF9riiBwmV();
		}
	}

	private void crs9rnFsU75(object sender, MouseButtonEventArgs e)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (e.ClickCount != 2)
		{
			if (e.ClickCount == 1)
			{
				eVA9rrnw5m3 = true;
				Urw9r6cuOm4 = e.GetPosition((IInputElement)SlabPlanCanvas);
				((UIElement)SlabPlanCanvas).CaptureMouse();
			}
		}
		else
		{
			Mmd9rbQsDdp = 1.0;
			JjD9rvyK1EE = 0.0;
			aiM9rBbus79 = 0.0;
			CkF9riiBwmV();
		}
	}

	private void hQf9rsm7dv3(object sender, MouseButtonEventArgs e)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		if (!eVA9rrnw5m3)
		{
			return;
		}
		eVA9rrnw5m3 = false;
		((UIElement)SlabPlanCanvas).ReleaseMouseCapture();
		Point position = e.GetPosition((IInputElement)SlabPlanCanvas);
		if (aJD9rXrIcAc != null)
		{
			((Panel)SlabPlanCanvas).Children.Remove(aJD9rXrIcAc);
			aJD9rXrIcAc = null;
		}
		double num = position.X - Urw9r6cuOm4.X;
		double num2 = position.Y - Urw9r6cuOm4.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		List<nMNSy1DBdWBUyYTSmyUr> list = lTf9rl9aalI();
		string JKqDGPoSCqb = ((TinhSanViewModel)GAN9rD7RIWI).SelectedPlanStory;
		if (!string.IsNullOrEmpty(JKqDGPoSCqb) && JKqDGPoSCqb != "Tất cả")
		{
			list = list.Where((nMNSy1DBdWBUyYTSmyUr s) => s.StoryName == JKqDGPoSCqb).ToList();
		}
		if (!((TinhSanViewModel)GAN9rD7RIWI).ShowPX)
		{
			list = list.Where((nMNSy1DBdWBUyYTSmyUr s) => !string.Equals(s.Direction, "X", StringComparison.OrdinalIgnoreCase)).ToList();
		}
		if (!((TinhSanViewModel)GAN9rD7RIWI).ShowPY)
		{
			list = list.Where((nMNSy1DBdWBUyYTSmyUr s) => !string.Equals(s.Direction, "Y", StringComparison.OrdinalIgnoreCase)).ToList();
		}
		if (list.Count == 0)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)SlabPlanCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)SlabPlanCanvas).ActualHeight;
		if (!(actualWidth >= 50.0) || !(actualHeight >= 50.0))
		{
			return;
		}
		List<double> list2 = new List<double>();
		List<double> list3 = new List<double>();
		foreach (nMNSy1DBdWBUyYTSmyUr item in list)
		{
			if (!(Math.Abs(item.StartX) + Math.Abs(item.StartY) + Math.Abs(item.EndX) + Math.Abs(item.EndY) < 0.001))
			{
				list2.Add(item.StartX);
				list2.Add(item.EndX);
				list3.Add(item.StartY);
				list3.Add(item.EndY);
			}
		}
		if (list2.Count == 0)
		{
			return;
		}
		double lZyDGDbFUn2 = list2.Min();
		double num4 = list2.Max();
		double num5 = list3.Min();
		double Ao7DGBTfoo0 = list3.Max();
		double num6 = num4 - lZyDGDbFUn2;
		double num7 = Ao7DGBTfoo0 - num5;
		if (!(num6 >= 0.001))
		{
			num6 = 1.0;
		}
		if (!(num7 >= 0.001))
		{
			num7 = 1.0;
		}
		double lSjDGJ250uY = 80.0;
		double num8 = 40.0;
		double Yh6DGvbwKfT = 60.0;
		double num9 = 40.0;
		double num10 = actualWidth - lSjDGJ250uY - num8;
		double num11 = actualHeight - Yh6DGvbwKfT - num9;
		if (!(num10 >= 50.0) || !(num11 >= 50.0))
		{
			return;
		}
		double troDGbqOlLG = Math.Min(num10 / num6, num11 / num7);
		Func<double, double> func = (double x) => JjD9rvyK1EE + (lSjDGJ250uY + (x - lZyDGDbFUn2) * troDGbqOlLG) * Mmd9rbQsDdp;
		Func<double, double> func2 = (double y) => aiM9rBbus79 + (Yh6DGvbwKfT + (Ao7DGBTfoo0 - y) * troDGbqOlLG) * Mmd9rbQsDdp;
		if (num3 > 4.0)
		{
			double double_ = Math.Min(Urw9r6cuOm4.X, position.X);
			double double_2 = Math.Max(Urw9r6cuOm4.X, position.X);
			double double_3 = Math.Min(Urw9r6cuOm4.Y, position.Y);
			double double_4 = Math.Max(Urw9r6cuOm4.Y, position.Y);
			List<string> list4 = new List<string>();
			foreach (nMNSy1DBdWBUyYTSmyUr item2 in list)
			{
				if (!(Math.Abs(item2.StartX) + Math.Abs(item2.StartY) + Math.Abs(item2.EndX) + Math.Abs(item2.EndY) < 0.001))
				{
					Point point_ = new Point(func(item2.StartX), func2(item2.StartY));
					Point point_2 = new Point(func(item2.EndX), func2(item2.EndY));
					if (m599rUvFWqD(point_, point_2, double_, double_2, double_3, double_4))
					{
						list4.Add(item2.StripName);
					}
				}
			}
			if (list4.Count > 0)
			{
				((TinhSanViewModel)GAN9rD7RIWI).DoP9Qmo7jlm((IEnumerable<string>)list4);
			}
			return;
		}
		string text = null;
		double num12 = double.MaxValue;
		foreach (nMNSy1DBdWBUyYTSmyUr item3 in list)
		{
			if (!(Math.Abs(item3.StartX) + Math.Abs(item3.StartY) + Math.Abs(item3.EndX) + Math.Abs(item3.EndY) < 0.001))
			{
				double num13 = NQj9rH8g6bL(point_3: new Point(func(item3.StartX), func2(item3.StartY)), point_4: new Point(func(item3.EndX), func2(item3.EndY)), point_2: position);
				if (num13 < num12)
				{
					num12 = num13;
					text = item3.StripName;
				}
			}
		}
		double num14 = 15.0;
		if (text != null && num12 <= num14)
		{
			((TinhSanViewModel)GAN9rD7RIWI).kiI9QxyLlen(text);
		}
	}

	private double NQj9rH8g6bL(Point point_2, Point point_3, Point point_4)
	{
		double num = Math.Pow(point_3.X - point_4.X, 2.0) + Math.Pow(point_3.Y - point_4.Y, 2.0);
		if (num >= 1E-06)
		{
			double val = ((point_2.X - point_3.X) * (point_4.X - point_3.X) + (point_2.Y - point_3.Y) * (point_4.Y - point_3.Y)) / num;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num2 = point_3.X + val * (point_4.X - point_3.X);
			double num3 = point_3.Y + val * (point_4.Y - point_3.Y);
			return Math.Sqrt(Math.Pow(point_2.X - num2, 2.0) + Math.Pow(point_2.Y - num3, 2.0));
		}
		return Math.Sqrt(Math.Pow(point_2.X - point_3.X, 2.0) + Math.Pow(point_2.Y - point_3.Y, 2.0));
	}

	private bool m599rUvFWqD(Point point_2, Point point_3, double double_5, double double_6, double double_7, double double_8)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (point_2.X < double_5 || !(point_2.X <= double_6) || !(point_2.Y >= double_7) || !(point_2.Y <= double_8))
		{
			if (point_3.X < double_5 || !(point_3.X <= double_6) || !(point_3.Y >= double_7) || !(point_3.Y <= double_8))
			{
				Point val = new Point(double_5, double_7);
				Point val2 = new Point(double_6, double_7);
				Point val3 = new Point(double_5, double_8);
				Point val4 = new Point(double_6, double_8);
				if (xud9rLiiPI0(point_2, point_3, val, val2))
				{
					return true;
				}
				if (xud9rLiiPI0(point_2, point_3, val2, val4))
				{
					return true;
				}
				if (!xud9rLiiPI0(point_2, point_3, val4, val3))
				{
					if (xud9rLiiPI0(point_2, point_3, val3, val))
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return true;
		}
		return true;
	}

	private bool xud9rLiiPI0(Point point_2, Point point_3, Point point_4, Point point_5)
	{
		double num = (point_3.X - point_2.X) * (point_5.Y - point_4.Y) - (point_3.Y - point_2.Y) * (point_5.X - point_4.X);
		if (Math.Abs(num) >= 1E-06)
		{
			double num2 = ((point_4.X - point_2.X) * (point_5.Y - point_4.Y) - (point_4.Y - point_2.Y) * (point_5.X - point_4.X)) / num;
			double num3 = ((point_4.X - point_2.X) * (point_3.Y - point_2.Y) - (point_4.Y - point_2.Y) * (point_3.X - point_2.X)) / num;
			if (num2 < 0.0 || !(num2 <= 1.0) || !(num3 >= 0.0))
			{
				return false;
			}
			return num3 <= 1.0;
		}
		return false;
	}

	private void Nqi9rClwMuE(object sender, SelectionChangedEventArgs e)
	{
		CkF9riiBwmV();
	}

	private void CkF9riiBwmV()
	{
		if (SlabPlanCanvas == null)
		{
			return;
		}
		((Panel)SlabPlanCanvas).Children.Clear();
		if (GAN9rD7RIWI == null)
		{
			return;
		}
		List<nMNSy1DBdWBUyYTSmyUr> list = lTf9rl9aalI();
		if (list.Count == 0)
		{
			return;
		}
		string bvPDGQ01E4a = ((TinhSanViewModel)GAN9rD7RIWI).SelectedPlanStory;
		bool bool_;
		if (bool_ = !string.IsNullOrEmpty(bvPDGQ01E4a) && bvPDGQ01E4a != "Tất cả")
		{
			list = list.Where((nMNSy1DBdWBUyYTSmyUr s) => s.StoryName == bvPDGQ01E4a).ToList();
		}
		if (list.Count == 0)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)SlabPlanCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)SlabPlanCanvas).ActualHeight;
		if (actualWidth < 50.0 || actualHeight < 50.0)
		{
			return;
		}
		List<double> list2 = new List<double>();
		List<double> list3 = new List<double>();
		foreach (nMNSy1DBdWBUyYTSmyUr item2 in list)
		{
			if (!(Math.Abs(item2.StartX) + Math.Abs(item2.StartY) + Math.Abs(item2.EndX) + Math.Abs(item2.EndY) < 0.001))
			{
				list2.Add(item2.StartX);
				list2.Add(item2.EndX);
				list3.Add(item2.StartY);
				list3.Add(item2.EndY);
			}
		}
		if (list2.Count == 0)
		{
			return;
		}
		double Q50DGXZrKJl = list2.Min();
		double num = list2.Max();
		double num2 = list3.Min();
		double seWDGf9LHQV = list3.Max();
		double num3 = num - Q50DGXZrKJl;
		double num4 = seWDGf9LHQV - num2;
		if (num3 < 0.001)
		{
			num3 = 1.0;
		}
		if (!(num4 >= 0.001))
		{
			num4 = 1.0;
		}
		double GTnDGrT8dl2 = 80.0;
		double num5 = 40.0;
		double lxXDG2D9EMc = 60.0;
		double num6 = 40.0;
		double num7 = actualWidth - GTnDGrT8dl2 - num5;
		double num8 = actualHeight - lxXDG2D9EMc - num6;
		if (!(num7 >= 50.0) || num8 < 50.0)
		{
			return;
		}
		double j2oDG0yRH3o = Math.Min(num7 / num3, num8 / num4);
		Func<double, double> func = (double x) => JjD9rvyK1EE + (GTnDGrT8dl2 + (x - Q50DGXZrKJl) * j2oDG0yRH3o) * Mmd9rbQsDdp;
		Func<double, double> func2 = (double y) => aiM9rBbus79 + (lxXDG2D9EMc + (seWDGf9LHQV - y) * j2oDG0yRH3o) * Mmd9rbQsDdp;
		double double_ = Math.Max(num3, num4) * 0.01 + 0.01;
		List<double> list4 = ((((TinhSanViewModel)GAN9rD7RIWI).GridXs == null || ((TinhSanViewModel)GAN9rD7RIWI).GridXs.Count <= 0) ? BBQ9rTxcBYX(list2, double_) : ((TinhSanViewModel)GAN9rD7RIWI).GridXs);
		List<double> list5 = ((((TinhSanViewModel)GAN9rD7RIWI).GridYs != null && ((TinhSanViewModel)GAN9rD7RIWI).GridYs.Count > 0) ? ((TinhSanViewModel)GAN9rD7RIWI).GridYs : BBQ9rTxcBYX(list3, double_));
		Color color = Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		Color color2 = Color.FromArgb(180, 200, 200, 200);
		double num9 = 14.0;
		int num10 = 1;
		double num11 = 70.0;
		foreach (double item3 in list4)
		{
			double num12 = func(item3);
			double num13 = func2(seWDGf9LHQV) - 30.0;
			double double_2 = func2(num2) + 20.0;
			double num14 = num13 - num11;
			rQU9r38yqRu((Canvas)SlabPlanCanvas, num12, num14, num12, double_2, new SolidColorBrush(color), 0.5);
			Ellipse element = new Ellipse
			{
				Width = num9 * 2.0,
				Height = num9 * 2.0,
				Stroke = new SolidColorBrush(color2),
				StrokeThickness = 1.0
			};
			Canvas.SetLeft(element, num12 - num9);
			Canvas.SetTop(element, num14 - num9);
			((Panel)SlabPlanCanvas).Children.Add(element);
			ft19rZfJX1o(num12, num14, num10.ToString(), 10.0, Colors.White, bool_4: true);
			num10++;
		}
		char c = 'A';
		double num15 = 70.0;
		foreach (double item4 in list5.OrderByDescending((double v) => v))
		{
			double num16 = func2(item4);
			double num17 = func(Q50DGXZrKJl) - 30.0;
			double double_3 = func(num) + 20.0;
			double num18 = num17 - num15;
			rQU9r38yqRu((Canvas)SlabPlanCanvas, num18, num16, double_3, num16, new SolidColorBrush(color), 0.5);
			Ellipse element2 = new Ellipse
			{
				Width = num9 * 2.0,
				Height = num9 * 2.0,
				Stroke = new SolidColorBrush(color2),
				StrokeThickness = 1.0
			};
			Canvas.SetLeft(element2, num18 - num9);
			Canvas.SetTop(element2, num16 - num9);
			((Panel)SlabPlanCanvas).Children.Add(element2);
			ft19rZfJX1o(num18, num16, c.ToString(), 10.0, Colors.White, bool_4: true);
			if (c < 'Z')
			{
				c = (char)(c + 1);
			}
		}
		if (list4.Count > 1)
		{
			double num19 = func2(seWDGf9LHQV) - 50.0;
			for (int num20 = 1; num20 < list4.Count; num20++)
			{
				double num21 = func(list4[num20 - 1]);
				double num22 = func(list4[num20]);
				double value = Math.Abs(list4[num20] - list4[num20 - 1]);
				if (!(Math.Abs(num22 - num21) < 20.0))
				{
					rQU9r38yqRu((Canvas)SlabPlanCanvas, num21, num19, num22, num19, new SolidColorBrush(color2), 0.8);
					rQU9r38yqRu((Canvas)SlabPlanCanvas, num21, num19 - 4.0, num21, num19 + 4.0, new SolidColorBrush(color2), 0.8);
					rQU9r38yqRu((Canvas)SlabPlanCanvas, num22, num19 - 4.0, num22, num19 + 4.0, new SolidColorBrush(color2), 0.8);
					ft19rZfJX1o((num21 + num22) / 2.0, num19 - 12.0, $"{value:F2}m", 9.0, color2, bool_4: true);
				}
			}
		}
		if (list5.Count > 1)
		{
			double num23 = func(Q50DGXZrKJl) - 50.0;
			for (int num24 = 1; num24 < list5.Count; num24++)
			{
				double num25 = func2(list5[num24 - 1]);
				double num26 = func2(list5[num24]);
				double value2 = Math.Abs(list5[num24] - list5[num24 - 1]);
				if (Math.Abs(num25 - num26) >= 20.0)
				{
					rQU9r38yqRu((Canvas)SlabPlanCanvas, num23, num26, num23, num25, new SolidColorBrush(color2), 0.8);
					rQU9r38yqRu((Canvas)SlabPlanCanvas, num23 - 4.0, num25, num23 + 4.0, num25, new SolidColorBrush(color2), 0.8);
					rQU9r38yqRu((Canvas)SlabPlanCanvas, num23 - 4.0, num26, num23 + 4.0, num26, new SolidColorBrush(color2), 0.8);
					ft19rZfJX1o(num23 - 8.0, (num25 + num26) / 2.0, $"{value2:F2}m", 9.0, color2, bool_4: true, 90.0);
				}
			}
		}
		SJQ9reXk9TZ(func, func2, bvPDGQ01E4a, bool_);
		double result = 8.0;
		double.TryParse(((TinhSanViewModel)GAN9rD7RIWI).PlanFontSize, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
		if (result < 4.0)
		{
			result = 4.0;
		}
		if (!(result <= 24.0))
		{
			result = 24.0;
		}
		double result2 = 14.0;
		double result3 = 14.0;
		double.TryParse(((TinhSanViewModel)GAN9rD7RIWI).TextOffsetTop, NumberStyles.Float, CultureInfo.InvariantCulture, out result2);
		double.TryParse(((TinhSanViewModel)GAN9rD7RIWI).TextOffsetBot, NumberStyles.Float, CultureInfo.InvariantCulture, out result3);
		Color color_ = Color.FromRgb(0, 229, byte.MaxValue);
		Color color_2 = Color.FromRgb(byte.MaxValue, 107, 107);
		Color.FromRgb(76, 175, 80);
		List<nMNSy1DBdWBUyYTSmyUr> list6 = list;
		if (!((TinhSanViewModel)GAN9rD7RIWI).ShowPX)
		{
			list6 = list6.Where((nMNSy1DBdWBUyYTSmyUr s) => !string.Equals(s.Direction, "X", StringComparison.OrdinalIgnoreCase)).ToList();
		}
		if (!((TinhSanViewModel)GAN9rD7RIWI).ShowPY)
		{
			list6 = list6.Where((nMNSy1DBdWBUyYTSmyUr s) => !string.Equals(s.Direction, "Y", StringComparison.OrdinalIgnoreCase)).ToList();
		}
		if (list6.Count == 0)
		{
			return;
		}
		foreach (IGrouping<string, nMNSy1DBdWBUyYTSmyUr> item5 in (from s in list6
			where Math.Abs(s.StartX) + Math.Abs(s.StartY) + Math.Abs(s.EndX) + Math.Abs(s.EndY) > 0.001
			group s by s.StripName).ToList())
		{
			nMNSy1DBdWBUyYTSmyUr nMNSy1DBdWBUyYTSmyUr2 = item5.First();
			double num27 = func(nMNSy1DBdWBUyYTSmyUr2.StartX);
			double num28 = func2(nMNSy1DBdWBUyYTSmyUr2.StartY);
			double num29 = func(nMNSy1DBdWBUyYTSmyUr2.EndX);
			double num30 = func2(nMNSy1DBdWBUyYTSmyUr2.EndY);
			bool flag = ((TinhSanViewModel)GAN9rD7RIWI).SelectedStripNames.Contains(nMNSy1DBdWBUyYTSmyUr2.StripName);
			bool flag2 = ((TinhSanViewModel)GAN9rD7RIWI).SelectedStripNames.Count > 0;
			Brush brush_;
			double double_4;
			if (!flag)
			{
				if (!flag2)
				{
					brush_ = new SolidColorBrush(Color.FromRgb(76, 175, 80));
					double_4 = 2.0;
				}
				else
				{
					brush_ = new SolidColorBrush(Color.FromArgb(110, 76, 175, 80));
					double_4 = 1.5;
				}
			}
			else
			{
				brush_ = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 235, 59));
				double_4 = 3.5;
			}
			DoubleCollection doubleCollection_ = new DoubleCollection { 4.0, 3.0 };
			rQU9r38yqRu((Canvas)SlabPlanCanvas, num27, num28, num29, num30, brush_, double_4, doubleCollection_);
			double value3 = Math.Atan2(num30 - num28, num29 - num27) * 180.0 / Math.PI;
			int num31;
			int num32;
			if (Math.Abs(value3) <= 45.0)
			{
				num31 = 0;
			}
			else
			{
				num31 = ((Math.Abs(value3) < 135.0) ? 1 : 0);
				if (num31 != 0)
				{
					num32 = -90;
					goto IL_041e;
				}
			}
			num32 = 0;
			goto IL_041e;
			IL_041e:
			double double_5 = num32;
			double num33;
			double num34;
			if (num31 == 0)
			{
				num33 = 0.0;
				num34 = -1.0;
			}
			else
			{
				num33 = ((num30 <= num28) ? 1 : (-1));
				num34 = 0.0;
			}
			double num35 = result2;
			double num36 = result3;
			if (num31 != 0)
			{
				num35 += result;
				num36 += result;
			}
			List<nMNSy1DBdWBUyYTSmyUr> list7 = new List<nMNSy1DBdWBUyYTSmyUr>();
			if (((TinhSanViewModel)GAN9rD7RIWI).ShowAllStations)
			{
				list7.AddRange(item5);
			}
			else
			{
				nMNSy1DBdWBUyYTSmyUr item = item5.OrderByDescending((nMNSy1DBdWBUyYTSmyUr r) => Math.Abs(r.M_Top) + Math.Abs(r.M_Bot)).FirstOrDefault() ?? nMNSy1DBdWBUyYTSmyUr2;
				list7.Add(item);
			}
			foreach (nMNSy1DBdWBUyYTSmyUr item6 in list7)
			{
				double num37;
				double num38;
				if (item6.StationX != 0.0 || item6.StationY != 0.0)
				{
					num37 = func(item6.StationX);
					num38 = func2(item6.StationY);
				}
				else
				{
					num37 = (num27 + num29) / 2.0;
					num38 = (num28 + num30) / 2.0;
				}
				if (!flag2 | flag)
				{
					List<(string, Color)> list8 = ylB9rxNnr3e(item6, color_, color_2);
					if (list8.Count > 0)
					{
						double double_6 = num37 + num33 * num35;
						double double_7 = num38 + num34 * num35;
						ew99rN5J1OV(double_6, double_7, list8, result, double_5, bool_4: true, num33, num34);
					}
					List<(string, Color)> list9 = O939rmWbeuL(item6, color_, color_2);
					if (list9.Count > 0)
					{
						double double_8 = num37 - num33 * num36;
						double double_9 = num38 - num34 * num36;
						ew99rN5J1OV(double_8, double_9, list9, result, double_5, bool_4: false, 0.0 - num33, 0.0 - num34);
					}
				}
			}
		}
	}

	private void SJQ9reXk9TZ(Func<double, double> func_0, Func<double, double> func_1, string string_0, bool bool_4)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if (GAN9rD7RIWI == null)
		{
			return;
		}
		if (((TinhSanViewModel)GAN9rD7RIWI).ShowSlabs && ((TinhSanViewModel)GAN9rD7RIWI).SlabGeometries.Count > 0)
		{
			SolidColorBrush fill = new SolidColorBrush(Color.FromArgb(25, 100, 200, byte.MaxValue));
			SolidColorBrush stroke = new SolidColorBrush(Color.FromArgb(80, 100, 200, byte.MaxValue));
			foreach (EtabsSlabGeometry slabGeometry in ((TinhSanViewModel)GAN9rD7RIWI).SlabGeometries)
			{
				if ((bool_4 && !string.Equals(slabGeometry.Story, string_0, StringComparison.OrdinalIgnoreCase)) || slabGeometry.BoundaryPoints.Count < 3)
				{
					continue;
				}
				Polygon polygon = new Polygon
				{
					Fill = fill,
					Stroke = stroke,
					StrokeThickness = 0.8
				};
				foreach (var boundaryPoint in slabGeometry.BoundaryPoints)
				{
					polygon.Points.Add(new Point(func_0(boundaryPoint.X), func_1(boundaryPoint.Y)));
				}
				((Panel)SlabPlanCanvas).Children.Add(polygon);
			}
		}
		if (((TinhSanViewModel)GAN9rD7RIWI).ShowBeams && ((TinhSanViewModel)GAN9rD7RIWI).BeamGeometries.Count > 0)
		{
			SolidColorBrush brush_ = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 183, 77));
			foreach (EtabsBeamGeometry beamGeometry in ((TinhSanViewModel)GAN9rD7RIWI).BeamGeometries)
			{
				if (!bool_4 || string.Equals(beamGeometry.Story, string_0, StringComparison.OrdinalIgnoreCase))
				{
					double double_ = func_0(beamGeometry.StartX);
					double double_2 = func_1(beamGeometry.StartY);
					double double_3 = func_0(beamGeometry.EndX);
					double double_4 = func_1(beamGeometry.EndY);
					rQU9r38yqRu((Canvas)SlabPlanCanvas, double_, double_2, double_3, double_4, brush_, 3.0);
				}
			}
		}
		if (!((TinhSanViewModel)GAN9rD7RIWI).ShowColumns || ((TinhSanViewModel)GAN9rD7RIWI).ColumnGeometries.Count <= 0)
		{
			return;
		}
		SolidColorBrush fill2 = new SolidColorBrush(Color.FromArgb(180, 120, 120, 120));
		SolidColorBrush stroke2 = new SolidColorBrush(Color.FromArgb(220, 200, 200, 200));
		double val = 14.0 * Mmd9rbQsDdp;
		val = Math.Max(val, 8.0);
		foreach (EtabsColumnGeometry columnGeometry in ((TinhSanViewModel)GAN9rD7RIWI).ColumnGeometries)
		{
			if (!bool_4 || string.Equals(columnGeometry.Story, string_0, StringComparison.OrdinalIgnoreCase))
			{
				double num = func_0(columnGeometry.CenterX);
				double num2 = func_1(columnGeometry.CenterY);
				double num3 = val;
				double num4 = val;
				if (!(columnGeometry.Width <= 0.0) && columnGeometry.Depth > 0.0)
				{
					double num5 = columnGeometry.Depth / columnGeometry.Width;
					num4 = num3 * num5;
					num4 = Math.Max(num4, 6.0);
				}
				Rectangle element = new Rectangle
				{
					Width = num3,
					Height = num4,
					Fill = fill2,
					Stroke = stroke2,
					StrokeThickness = 1.2
				};
				Canvas.SetLeft(element, num - num3 / 2.0);
				Canvas.SetTop(element, num2 - num4 / 2.0);
				((Panel)SlabPlanCanvas).Children.Add(element);
			}
		}
	}

	private List<nMNSy1DBdWBUyYTSmyUr> lTf9rl9aalI()
	{
		List<nMNSy1DBdWBUyYTSmyUr> result = new List<nMNSy1DBdWBUyYTSmyUr>();
		if (((TinhSanViewModel)GAN9rD7RIWI).AllExtractedResults == null || ((TinhSanViewModel)GAN9rD7RIWI).AllExtractedResults.Count == 0)
		{
			return result;
		}
		if (((TinhSanViewModel)GAN9rD7RIWI).SummaryResults.Count <= 0)
		{
			if (!((TinhSanViewModel)GAN9rD7RIWI).ShowAllStations)
			{
				return (from f in ((TinhSanViewModel)GAN9rD7RIWI).AllExtractedResults
					group f by new { f.Story, f.StripName }).Select(g =>
				{
					EtabsForceResult etabsForceResult = g.First();
					return new nMNSy1DBdWBUyYTSmyUr
					{
						StripName = g.Key.StripName,
						StoryName = g.Key.Story,
						Direction = etabsForceResult.Direction,
						StartX = etabsForceResult.StartX,
						StartY = etabsForceResult.StartY,
						EndX = etabsForceResult.EndX,
						EndY = etabsForceResult.EndY,
						M_Top = g.Min((EtabsForceResult x) => x.NegativeMoment),
						M_Bot = g.Max((EtabsForceResult x) => x.PositiveMoment)
					};
				}).ToList();
			}
			return (from f in ((TinhSanViewModel)GAN9rD7RIWI).AllExtractedResults
				group f by new
				{
					Story = f.Story,
					StripName = f.StripName,
					Station = Math.Round(f.Station, 3)
				}).Select(g =>
			{
				EtabsForceResult etabsForceResult = g.First();
				double m_Top = g.Min((EtabsForceResult x) => x.NegativeMoment);
				double m_Bot = g.Max((EtabsForceResult x) => x.PositiveMoment);
				return new nMNSy1DBdWBUyYTSmyUr
				{
					StripName = etabsForceResult.StripName,
					StoryName = etabsForceResult.Story,
					Direction = etabsForceResult.Direction,
					StartX = etabsForceResult.StartX,
					StartY = etabsForceResult.StartY,
					EndX = etabsForceResult.EndX,
					EndY = etabsForceResult.EndY,
					StationX = etabsForceResult.StationX,
					StationY = etabsForceResult.StationY,
					M_Top = m_Top,
					M_Bot = m_Bot
				};
			}).ToList();
		}
		return (from r in ((TinhSanViewModel)GAN9rD7RIWI).SummaryResults
			group r by new
			{
				StoryName = r.StoryName,
				StripName = r.StripName,
				Station = Math.Round(r.Station, 3)
			}).Select(g =>
		{
			SlabSummaryRow slabSummaryRow = g.First();
			SlabSummaryRow slabSummaryRow2 = g.OrderBy((SlabSummaryRow x) => x.M_Top).First();
			SlabSummaryRow slabSummaryRow3 = g.OrderByDescending((SlabSummaryRow x) => x.M_Bot).First();
			double num = ((!g.Any((SlabSummaryRow x) => x.a_crc_Short != "-")) ? 0.0 : g.Where((SlabSummaryRow x) => x.a_crc_Short != "-").Max((SlabSummaryRow x) => double.TryParse(x.a_crc_Short, out var result2) ? result2 : 0.0));
			double num2 = ((!g.Any((SlabSummaryRow x) => x.a_crc_Long != "-")) ? 0.0 : g.Where((SlabSummaryRow x) => x.a_crc_Long != "-").Max((SlabSummaryRow x) => double.TryParse(x.a_crc_Long, out var result2) ? result2 : 0.0));
			return new nMNSy1DBdWBUyYTSmyUr
			{
				StripName = slabSummaryRow.StripName,
				StoryName = slabSummaryRow.StoryName,
				Direction = slabSummaryRow.Direction,
				StartX = slabSummaryRow.StartX,
				StartY = slabSummaryRow.StartY,
				EndX = slabSummaryRow.EndX,
				EndY = slabSummaryRow.EndY,
				StationX = slabSummaryRow.StationX,
				StationY = slabSummaryRow.StationY,
				RebarLayout_Top = slabSummaryRow2.RebarLayout_Top,
				RebarLayout_Bot = slabSummaryRow3.RebarLayout_Bot,
				Fs_Top = slabSummaryRow2.Fs_Top,
				Fs_Bot = slabSummaryRow3.Fs_Bot,
				IsFsTopOk = slabSummaryRow2.IsFsTopOk,
				IsFsBotOk = slabSummaryRow3.IsFsBotOk,
				M_Top = slabSummaryRow2.M_Top,
				M_Bot = slabSummaryRow3.M_Bot,
				CrackShort = ((num <= 0.0) ? "-" : Math.Round(num, 3).ToString()),
				CrackLong = ((num2 <= 0.0) ? "-" : Math.Round(num2, 3).ToString()),
				CrackStatus = (g.Any((SlabSummaryRow x) => x.CrackCheckStatus == "KHÔNG ĐẠT") ? "KHÔNG ĐẠT" : ((!g.Any((SlabSummaryRow x) => x.CrackCheckStatus == "ĐẠT")) ? "-" : "ĐẠT"))
			};
		}).ToList();
	}

	private List<nMNSy1DBdWBUyYTSmyUr> V4b9rMawRSG()
	{
		return ((TinhSanViewModel)GAN9rD7RIWI).SummaryResults.Select((SlabSummaryRow r) => new nMNSy1DBdWBUyYTSmyUr
		{
			StripName = r.StripName,
			StoryName = r.StoryName,
			Direction = r.Direction,
			StartX = r.StartX,
			StartY = r.StartY,
			EndX = r.EndX,
			EndY = r.EndY,
			StationX = r.StationX,
			StationY = r.StationY,
			RebarLayout_Top = r.RebarLayout_Top,
			RebarLayout_Bot = r.RebarLayout_Bot,
			Fs_Top = r.Fs_Top,
			Fs_Bot = r.Fs_Bot,
			IsFsTopOk = r.IsFsTopOk,
			IsFsBotOk = r.IsFsBotOk,
			M_Top = r.M_Top,
			M_Bot = r.M_Bot,
			CrackShort = r.a_crc_Short,
			CrackLong = r.a_crc_Long,
			CrackStatus = r.CrackCheckStatus
		}).ToList();
	}

	private List<nMNSy1DBdWBUyYTSmyUr> pTa9r9woMkF()
	{
		return (from f in ((TinhSanViewModel)GAN9rD7RIWI).ForceResults
			group f by f.StripName).Select((IGrouping<string, EtabsForceResult> g) =>
		{
			EtabsForceResult etabsForceResult = g.First();
			return new nMNSy1DBdWBUyYTSmyUr
			{
				StripName = etabsForceResult.StripName,
				StoryName = etabsForceResult.Story,
				Direction = etabsForceResult.Direction,
				StartX = etabsForceResult.StartX,
				StartY = etabsForceResult.StartY,
				EndX = etabsForceResult.EndX,
				EndY = etabsForceResult.EndY,
				M_Top = etabsForceResult.NegativeMoment,
				M_Bot = etabsForceResult.PositiveMoment
			};
		}).ToList();
	}

	private List<(string, Color)> ylB9rxNnr3e(nMNSy1DBdWBUyYTSmyUr nMNSy1DBdWBUyYTSmyUr_0, Color color_0, Color color_1)
	{
		List<(string, Color)> list = new List<(string, Color)>();
		if (((TinhSanViewModel)GAN9rD7RIWI).ShowStripName && !string.IsNullOrEmpty(nMNSy1DBdWBUyYTSmyUr_0.StripName))
		{
			list.Add(("[" + nMNSy1DBdWBUyYTSmyUr_0.StripName + "]", color_0));
		}
		if (((TinhSanViewModel)GAN9rD7RIWI).ShowTopRebar && !string.IsNullOrEmpty(nMNSy1DBdWBUyYTSmyUr_0.RebarLayout_Top))
		{
			if (!(nMNSy1DBdWBUyYTSmyUr_0.RebarLayout_Top == "-"))
			{
				Color item = xGn9rjOWoSJ(nMNSy1DBdWBUyYTSmyUr_0.RebarLayout_Top, nMNSy1DBdWBUyYTSmyUr_0.IsFsTopOk);
				list.Add(("T:" + nMNSy1DBdWBUyYTSmyUr_0.RebarLayout_Top, item));
				if (((TinhSanViewModel)GAN9rD7RIWI).ShowFsRatio && !string.IsNullOrEmpty(nMNSy1DBdWBUyYTSmyUr_0.Fs_Top) && nMNSy1DBdWBUyYTSmyUr_0.Fs_Top != "-")
				{
					list.Add(("Fs=" + nMNSy1DBdWBUyYTSmyUr_0.Fs_Top, item));
				}
			}
			else
			{
				list.Add(("-", Color.FromRgb(200, 200, 200)));
			}
		}
		return list;
	}

	private List<(string, Color)> O939rmWbeuL(nMNSy1DBdWBUyYTSmyUr nMNSy1DBdWBUyYTSmyUr_0, Color color_0, Color color_1)
	{
		List<(string, Color)> list = new List<(string, Color)>();
		if (((TinhSanViewModel)GAN9rD7RIWI).ShowBotRebar && !string.IsNullOrEmpty(nMNSy1DBdWBUyYTSmyUr_0.RebarLayout_Bot))
		{
			if (!(nMNSy1DBdWBUyYTSmyUr_0.RebarLayout_Bot == "-"))
			{
				Color item = xGn9rjOWoSJ(nMNSy1DBdWBUyYTSmyUr_0.RebarLayout_Bot, nMNSy1DBdWBUyYTSmyUr_0.IsFsBotOk);
				list.Add(("B:" + nMNSy1DBdWBUyYTSmyUr_0.RebarLayout_Bot, item));
				if (((TinhSanViewModel)GAN9rD7RIWI).ShowFsRatio && !string.IsNullOrEmpty(nMNSy1DBdWBUyYTSmyUr_0.Fs_Bot) && nMNSy1DBdWBUyYTSmyUr_0.Fs_Bot != "-")
				{
					list.Add(("Fs=" + nMNSy1DBdWBUyYTSmyUr_0.Fs_Bot, item));
				}
			}
			else
			{
				list.Add(("-", Color.FromRgb(200, 200, 200)));
			}
		}
		_ = ((TinhSanViewModel)GAN9rD7RIWI).ShowAddRebar;
		if (((TinhSanViewModel)GAN9rD7RIWI).ShowCrackInfo)
		{
			Color color = Color.FromRgb(byte.MaxValue, 235, 59);
			if (!string.IsNullOrEmpty(nMNSy1DBdWBUyYTSmyUr_0.CrackShort) || !string.IsNullOrEmpty(nMNSy1DBdWBUyYTSmyUr_0.CrackLong))
			{
				Color item2 = ((string.IsNullOrEmpty(nMNSy1DBdWBUyYTSmyUr_0.CrackStatus) || !nMNSy1DBdWBUyYTSmyUr_0.CrackStatus.Contains("ĐẠT") || nMNSy1DBdWBUyYTSmyUr_0.CrackStatus.Contains("KHÔNG")) ? color_1 : color);
				if (!string.IsNullOrEmpty(nMNSy1DBdWBUyYTSmyUr_0.CrackShort))
				{
					list.Add(("aN=" + nMNSy1DBdWBUyYTSmyUr_0.CrackShort, item2));
				}
				if (!string.IsNullOrEmpty(nMNSy1DBdWBUyYTSmyUr_0.CrackLong))
				{
					list.Add(("aD=" + nMNSy1DBdWBUyYTSmyUr_0.CrackLong, item2));
				}
			}
		}
		return list;
	}

	private Color xGn9rjOWoSJ(string string_0, bool bool_4)
	{
		if (bool_4)
		{
			if (string.IsNullOrEmpty(string_0) || string_0 == "-")
			{
				return Color.FromRgb(200, 200, 200);
			}
			if (!fes9r2CEWGM.ContainsKey(string_0))
			{
				int index = fes9r2CEWGM.Count % lmp9r0mHDtl.Count;
				fes9r2CEWGM[string_0] = lmp9r0mHDtl[index];
			}
			return fes9r2CEWGM[string_0];
		}
		return Color.FromRgb(byte.MaxValue, 107, 107);
	}

	private void ew99rN5J1OV(double double_5, double double_6, List<(string, Color)> list_1, double double_7, double double_8, bool bool_4, double double_9, double double_10)
	{
		if (list_1.Count != 0)
		{
			double num = double_7 * 1.3;
			for (int i = 0; i < list_1.Count; i++)
			{
				double num2 = (double)i * num;
				double double_11 = double_5 + double_9 * num2;
				double double_12 = double_6 + double_10 * num2;
				ft19rZfJX1o(double_11, double_12, list_1[i].Item1, double_7, list_1[i].Item2, bool_4: false, double_8, bool_4);
			}
		}
	}

	private List<Tuple<double, double>> uur9rcYJgkX(List<double> list_1, List<double> list_2)
	{
		List<Tuple<double, double>> list = new List<Tuple<double, double>>();
		foreach (double item in list_1)
		{
			foreach (double item2 in list_2)
			{
				list.Add(Tuple.Create(item, item2));
			}
		}
		return list;
	}

	private List<double> BBQ9rTxcBYX(List<double> list_1, double double_5)
	{
		List<double> list = list_1.OrderBy((double v) => v).ToList();
		List<double> list2 = new List<double>();
		double? num = null;
		List<double> list3 = new List<double>();
		foreach (double item in list)
		{
			if (!num.HasValue || !(Math.Abs(item - num.Value) > double_5))
			{
				list3.Add(item);
				num = item;
				continue;
			}
			list2.Add(list3.Average());
			list3 = new List<double> { item };
			num = item;
		}
		if (list3.Count > 0)
		{
			list2.Add(list3.Average());
		}
		return list2;
	}

	private void rQU9r38yqRu(Canvas canvas_0, double double_5, double double_6, double double_7, double double_8, Brush brush_0, double double_9, DoubleCollection doubleCollection_0 = null)
	{
		Line line = new Line
		{
			X1 = double_5,
			Y1 = double_6,
			X2 = double_7,
			Y2 = double_8,
			Stroke = brush_0,
			StrokeThickness = double_9
		};
		if (doubleCollection_0 != null)
		{
			line.StrokeDashArray = doubleCollection_0;
		}
		canvas_0.Children.Add(line);
	}

	private void ft19rZfJX1o(double double_5, double double_6, string string_0, double double_7, Color color_0, bool bool_4, double double_8 = 0.0, bool bool_5 = false)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = double_7,
			Foreground = new SolidColorBrush(color_0)
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double width = desiredSize.Width;
		desiredSize = textBlock.DesiredSize;
		double height = desiredSize.Height;
		double length;
		double length2;
		if (!(Math.Abs(double_8) > 0.1))
		{
			if (bool_4)
			{
				length = double_5 - width / 2.0;
				length2 = double_6 - height / 2.0;
			}
			else if (bool_5)
			{
				length = double_5 - width / 2.0;
				length2 = double_6 - height;
			}
			else
			{
				length = double_5 - width / 2.0;
				length2 = double_6;
			}
		}
		else
		{
			double num = height;
			double num2 = width;
			if (bool_4)
			{
				length = double_5 - num / 2.0;
				length2 = double_6 - num2 / 2.0;
			}
			else if (!bool_5)
			{
				length = double_5;
				length2 = double_6 - num2 / 2.0;
			}
			else
			{
				length = double_5 - num;
				length2 = double_6 - num2 / 2.0;
			}
			textBlock.RenderTransform = new RotateTransform(double_8, width / 2.0, height / 2.0);
			length += (num - width) / 2.0;
			length2 += (num2 - height) / 2.0;
		}
		Canvas.SetLeft(textBlock, length);
		Canvas.SetTop(textBlock, length2);
		((Panel)SlabPlanCanvas).Children.Add(textBlock);
	}


	[CompilerGenerated]
	private void fSx9rPjGf45(object object_11)
	{
		Close();
	}

	[CompilerGenerated]
	private void Q1m9rRcHhZU(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ShowStripName" || e.PropertyName == "ShowTopRebar" || e.PropertyName == "ShowBotRebar" || e.PropertyName == "ShowAddRebar" || e.PropertyName == "ShowFsRatio" || e.PropertyName == "PlanFontSize" || e.PropertyName == "TextOffsetTop" || e.PropertyName == "TextOffsetBot" || e.PropertyName == "ShowBeams" || e.PropertyName == "ShowColumns" || e.PropertyName == "ShowSlabs" || e.PropertyName == "ShowAllStations" || e.PropertyName == "ShowCrackInfo" || e.PropertyName == "ShowPX" || e.PropertyName == "ShowPY" || e.PropertyName == "SelectedStripNames")
		{
			CkF9riiBwmV();
		}
	}

	[CompilerGenerated]
	private void ipQ9rJXDPt3()
	{
		((ItemsControl)dgSummaryResults).Items.Refresh();
	}

	internal static bool LItff9QtQS4EceohdNuT()
	{
		return fTOuofQtwyFoTJ1aajMk == null;
	}
}
