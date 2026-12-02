using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public partial class BeamSettingWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private bool n5NsGbeLCPA;

	private int Nb5sGvFF7Ve;

	private int q65sGBT4kJ4;

	private bool dVxsGG2kC4i;

	internal static object Rhm2t1wlQEkxggHaxFnl;

	public bool ApplyToAllGroups
	{
		[CompilerGenerated]
		get
		{
			return n5NsGbeLCPA;
		}
		[CompilerGenerated]
		set
		{
			n5NsGbeLCPA = value;
		}
	}

	public BeamSettingWindow()
	{
		InitializeComponent();
		Loaded += J9wsGNJsiwt;
		AddHandler(AnchorModeSelector.AKsjAAd5Ok, new RoutedEventHandler(iqVsGmBSiiG));
		AddHandler(AnchorModeSelector.qCfjFtpjbZ, new RoutedEventHandler(RCDsGjwe2om));
	}

	private void iqVsGmBSiiG(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			beamDetailingViewModel.fuSsAeaMYum();
		}
	}

	private void RCDsGjwe2om(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			beamDetailingViewModel.loFsAlBmXxj();
		}
	}

	private void J9wsGNJsiwt(object sender, RoutedEventArgs e)
	{
		y9vsGDedsWt();
	}

	private void qIJsGcaLEgj(object sender, RoutedEventArgs e)
	{
		ceJsGTUVLaA(sender, e);
	}

	private void ceJsGTUVLaA(object sender, RoutedEventArgs e)
	{
		ApplyToAllGroups = false;
		DialogResult = true;
		Close();
	}

	private void C5OsG3JPjY4(object sender, RoutedEventArgs e)
	{
		ApplyToAllGroups = true;
		DialogResult = true;
		Close();
	}

	private void YY0sGZ5LNJC(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			beamDetailingViewModel.KKnsk2rD3Lk();
		}
		else if (DataContext is BeamSettingViewModel beamSettingViewModel)
		{
			beamSettingViewModel.yQVHNyPTcBb();
		}
		y9vsGDedsWt();
	}

	private void OnAnchorCellActivated(object sender, EventArgs e)
	{
		if (sender is AnchorModeSelector anchorModeSelector)
		{
			Nb5sGvFF7Ve = anchorModeSelector.GroupIndex;
			q65sGBT4kJ4 = anchorModeSelector.SupportIndex;
		}
		y9vsGDedsWt();
	}

	private void bPPsGPDV3MI(object sender, TextChangedEventArgs e)
	{
		y9vsGDedsWt();
	}

	private void JoksGR4C4qp(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			beamDetailingViewModel.fuSsAeaMYum();
			try
			{
				beamDetailingViewModel.TopColExtend = true;
				beamDetailingViewModel.TopColHook = true;
				beamDetailingViewModel.TopColStraight = false;
				beamDetailingViewModel.TopWallExtend = false;
				beamDetailingViewModel.TopWallHook = false;
				beamDetailingViewModel.TopWallStraight = true;
				beamDetailingViewModel.TopBeamExtend = true;
				beamDetailingViewModel.TopBeamHook = true;
				beamDetailingViewModel.TopBeamStraight = false;
				beamDetailingViewModel.TopFoundExtend = false;
				beamDetailingViewModel.TopFoundHook = false;
				beamDetailingViewModel.TopFoundStraight = true;
				beamDetailingViewModel.BotColExtend = true;
				beamDetailingViewModel.BotColHook = true;
				beamDetailingViewModel.BotColStraight = false;
				beamDetailingViewModel.BotWallExtend = false;
				beamDetailingViewModel.BotWallHook = false;
				beamDetailingViewModel.BotWallStraight = true;
				beamDetailingViewModel.BotBeamExtend = false;
				beamDetailingViewModel.BotBeamHook = false;
				beamDetailingViewModel.BotBeamStraight = true;
				beamDetailingViewModel.BotFoundExtend = false;
				beamDetailingViewModel.BotFoundHook = false;
				beamDetailingViewModel.BotFoundStraight = true;
				beamDetailingViewModel.AddColExtend = true;
				beamDetailingViewModel.AddColHook = true;
				beamDetailingViewModel.AddColStraight = false;
				beamDetailingViewModel.AddWallExtend = false;
				beamDetailingViewModel.AddWallHook = false;
				beamDetailingViewModel.AddWallStraight = true;
				beamDetailingViewModel.AddBeamExtend = true;
				beamDetailingViewModel.AddBeamHook = true;
				beamDetailingViewModel.AddBeamStraight = false;
				beamDetailingViewModel.AddFoundExtend = false;
				beamDetailingViewModel.AddFoundHook = false;
				beamDetailingViewModel.AddFoundStraight = true;
			}
			finally
			{
				beamDetailingViewModel.loFsAlBmXxj();
			}
			y9vsGDedsWt();
		}
	}

	private void LdAsGJSilHJ(object sender, RoutedEventArgs e)
	{
		if (DataContext is BeamDetailingViewModel beamDetailingViewModel)
		{
			beamDetailingViewModel.fuSsAeaMYum();
			try
			{
				beamDetailingViewModel.TopColExtend = true;
				beamDetailingViewModel.TopColHook = true;
				beamDetailingViewModel.TopColStraight = false;
				beamDetailingViewModel.TopWallExtend = false;
				beamDetailingViewModel.TopWallHook = false;
				beamDetailingViewModel.TopWallStraight = true;
				beamDetailingViewModel.TopBeamExtend = true;
				beamDetailingViewModel.TopBeamHook = true;
				beamDetailingViewModel.TopBeamStraight = false;
				beamDetailingViewModel.TopFoundExtend = false;
				beamDetailingViewModel.TopFoundHook = false;
				beamDetailingViewModel.TopFoundStraight = true;
				beamDetailingViewModel.BotColExtend = true;
				beamDetailingViewModel.BotColHook = true;
				beamDetailingViewModel.BotColStraight = false;
				beamDetailingViewModel.BotWallExtend = false;
				beamDetailingViewModel.BotWallHook = false;
				beamDetailingViewModel.BotWallStraight = true;
				beamDetailingViewModel.BotBeamExtend = true;
				beamDetailingViewModel.BotBeamHook = false;
				beamDetailingViewModel.BotBeamStraight = false;
				beamDetailingViewModel.BotFoundExtend = false;
				beamDetailingViewModel.BotFoundHook = false;
				beamDetailingViewModel.BotFoundStraight = true;
				beamDetailingViewModel.AddColExtend = true;
				beamDetailingViewModel.AddColHook = true;
				beamDetailingViewModel.AddColStraight = false;
				beamDetailingViewModel.AddWallExtend = false;
				beamDetailingViewModel.AddWallHook = false;
				beamDetailingViewModel.AddWallStraight = true;
				beamDetailingViewModel.AddBeamExtend = true;
				beamDetailingViewModel.AddBeamHook = true;
				beamDetailingViewModel.AddBeamStraight = false;
				beamDetailingViewModel.AddFoundExtend = false;
				beamDetailingViewModel.AddFoundHook = false;
				beamDetailingViewModel.AddFoundStraight = true;
			}
			finally
			{
				beamDetailingViewModel.loFsAlBmXxj();
			}
			y9vsGDedsWt();
		}
	}

	private void y9vsGDedsWt()
	{
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		if (BeamPreviewCanvas == null || TxtPreviewTitle == null || TxtPreviewL1 == null || TxtPreviewL2 == null || TxtPreviewTotal == null)
		{
			return;
		}
		((Panel)BeamPreviewCanvas).Children.Clear();
		BeamDetailingViewModel beamDetailingViewModel = DataContext as BeamDetailingViewModel;
		int num = Nb5sGvFF7Ve;
		if (num < 0)
		{
			num = 0;
		}
		int num2 = q65sGBT4kJ4;
		if (num2 < 0)
		{
			num2 = 0;
		}
		string text = "Gối Vách";
		Color color = Color.FromRgb(46, 16, 101);
		Color color2 = Color.FromRgb(139, 92, 246);
		if (num2 != 1)
		{
			if (num2 != 2)
			{
				if (num2 == 3)
				{
					text = "Gối Móng";
					color = Color.FromRgb(6, 78, 59);
					color2 = Color.FromRgb(52, 211, 153);
				}
			}
			else
			{
				text = "Gối Dầm Giao";
				color = Color.FromRgb(120, 53, 15);
				color2 = Color.FromRgb(217, 119, 6);
			}
		}
		else
		{
			text = "Gối Cột";
			color = Color.FromRgb(30, 58, 138);
			color2 = Color.FromRgb(59, 130, 246);
		}
		string text2 = "Lớp Trên";
		bool flag = num == 1;
		bool flag2 = num == 2;
		if (flag)
		{
			text2 = "Lớp Dưới";
		}
		else if (flag2)
		{
			text2 = "Gia Cường (Top Add)";
		}
		bool flag3 = false;
		bool flag4 = false;
		if (beamDetailingViewModel != null)
		{
			if (num != 0)
			{
				if (num != 1)
				{
					if (num2 == 0)
					{
						_ = beamDetailingViewModel.AddWallExtend;
						flag3 = beamDetailingViewModel.AddWallHook;
						flag4 = beamDetailingViewModel.AddWallStraight;
					}
					else if (num2 != 1)
					{
						if (num2 != 2)
						{
							_ = beamDetailingViewModel.AddFoundExtend;
							flag3 = beamDetailingViewModel.AddFoundHook;
							flag4 = beamDetailingViewModel.AddFoundStraight;
						}
						else
						{
							_ = beamDetailingViewModel.AddBeamExtend;
							flag3 = beamDetailingViewModel.AddBeamHook;
							flag4 = beamDetailingViewModel.AddBeamStraight;
						}
					}
					else
					{
						_ = beamDetailingViewModel.AddColExtend;
						flag3 = beamDetailingViewModel.AddColHook;
						flag4 = beamDetailingViewModel.AddColStraight;
					}
				}
				else if (num2 == 0)
				{
					_ = beamDetailingViewModel.BotWallExtend;
					flag3 = beamDetailingViewModel.BotWallHook;
					flag4 = beamDetailingViewModel.BotWallStraight;
				}
				else if (num2 != 1)
				{
					if (num2 != 2)
					{
						_ = beamDetailingViewModel.BotFoundExtend;
						flag3 = beamDetailingViewModel.BotFoundHook;
						flag4 = beamDetailingViewModel.BotFoundStraight;
					}
					else
					{
						_ = beamDetailingViewModel.BotBeamExtend;
						flag3 = beamDetailingViewModel.BotBeamHook;
						flag4 = beamDetailingViewModel.BotBeamStraight;
					}
				}
				else
				{
					_ = beamDetailingViewModel.BotColExtend;
					flag3 = beamDetailingViewModel.BotColHook;
					flag4 = beamDetailingViewModel.BotColStraight;
				}
			}
			else if (num2 == 0)
			{
				_ = beamDetailingViewModel.TopWallExtend;
				flag3 = beamDetailingViewModel.TopWallHook;
				flag4 = beamDetailingViewModel.TopWallStraight;
			}
			else if (num2 != 1)
			{
				if (num2 != 2)
				{
					_ = beamDetailingViewModel.TopFoundExtend;
					flag3 = beamDetailingViewModel.TopFoundHook;
					flag4 = beamDetailingViewModel.TopFoundStraight;
				}
				else
				{
					_ = beamDetailingViewModel.TopBeamExtend;
					flag3 = beamDetailingViewModel.TopBeamHook;
					flag4 = beamDetailingViewModel.TopBeamStraight;
				}
			}
			else
			{
				_ = beamDetailingViewModel.TopColExtend;
				flag3 = beamDetailingViewModel.TopColHook;
				flag4 = beamDetailingViewModel.TopColStraight;
			}
		}
		else
		{
			flag3 = true;
			flag4 = false;
		}
		double num3 = beamDetailingViewModel?.ConcreteCover ?? 25.0;
		if (!(num3 > 0.0))
		{
			num3 = 25.0;
		}
		double num4 = beamDetailingViewModel?.MinBendLength ?? 150.0;
		if (!(num4 > 0.0))
		{
			num4 = 150.0;
		}
		double value = ((beamDetailingViewModel != null && !(beamDetailingViewModel.BottomBendLength <= 0.0)) ? beamDetailingViewModel.BottomBendLength : 200.0);
		double value2 = ((beamDetailingViewModel == null || beamDetailingViewModel.TopAnchorMultiplier <= 0.0) ? 40.0 : beamDetailingViewModel.TopAnchorMultiplier);
		double value3 = ((beamDetailingViewModel == null || beamDetailingViewModel.BottomAnchorMultiplier <= 0.0) ? 25.0 : beamDetailingViewModel.BottomAnchorMultiplier);
		double num5 = 200.0;
		double num6 = 25.0;
		double width = 140.0;
		double num7 = 165.0;
		double num8 = 165.0;
		double num9 = 55.0;
		double num10 = 145.0;
		double num11 = 90.0;
		double num12 = 25.0;
		double num13 = 175.0;
		double height = 150.0;
		double value4 = (flag2 ? Math.Max(num3, beamDetailingViewModel?.TopAddEdgeOffset ?? num3) : num3);
		bool flag5 = beamDetailingViewModel?.AnchorAtBeamHeight ?? false;
		bool flag6 = beamDetailingViewModel?.ForceBottomBendHook ?? false;
		bool flag7 = flag4 && !flag3;
		bool flag8 = flag3;
		bool flag9 = num2 == 0 || num2 == 3;
		string text3;
		string text4;
		string text5;
		string text6;
		string text7;
		bool flag11;
		bool flag12;
		if (!flag)
		{
			bool flag10 = flag5 || num2 == 2;
			if (!flag7)
			{
				if (flag8)
				{
					text3 = $"W_gối - {value4:0}";
					text4 = ((!flag10) ? $"Max({value2:0}d - L1, {num4:0})" : $"H_dầm - 2×{num3:0} - 2d_đai - 2d");
					text5 = ((!flag10) ? $"La = {value2:0}d (Min L1 + {num4:0})" : "L1 + L2 (Neo theo H_dầm)");
					text6 = $"L1 = W_gối - {value4:0}";
					text7 = (flag10 ? "L2 = H_dầm - 2a" : $"L2 = {value2:0}d - L1");
					flag11 = true;
					flag12 = true;
				}
				else
				{
					text3 = $"Min(W_gối - {value4:0}, {value2:0}d)";
					text4 = "0 (Không bẻ ke)";
					text5 = $"L1 = Min(W_gối - {value4:0}, {value2:0}d)";
					text6 = $"L1 ≤ {value2:0}d";
					text7 = "";
					flag11 = false;
					flag12 = !flag9;
				}
			}
			else
			{
				text3 = $"Min(W_gối - {value4:0}, {value2:0}d)";
				text4 = ((!flag10) ? $"0 (Gối hẹp: Max({value2:0}d - L1, {num4:0}))" : $"0 (Gối hẹp: H_dầm - 2×{num3:0})");
				text5 = ((!flag10) ? $"La = {value2:0}d (L1 + L2)" : $"La = {value2:0}d (Bẻ ke theo H_dầm)");
				if (!flag9)
				{
					text6 = $"L1 = W_gối - {value4:0}";
					text7 = (flag10 ? "L2 = H_dầm - 2a" : $"L2 = {value2:0}d - L1");
					flag11 = true;
					flag12 = true;
				}
				else
				{
					text6 = $"L1 = {value2:0}d";
					text7 = "";
					flag11 = false;
					flag12 = false;
				}
			}
		}
		else if (!flag7 || flag6)
		{
			if (!(flag8 | flag6))
			{
				text3 = $"Min(W_gối - {value4:0}, {value3:0}d)";
				text4 = "0 (Không bẻ ke)";
				text5 = $"L1 = Min(W_gối - {value4:0}, {value3:0}d)";
				text6 = $"L1 ≤ {value3:0}d";
				text7 = "";
				flag11 = false;
				flag12 = !flag9;
			}
			else
			{
				text3 = $"W_gối - {value4:0}";
				text4 = $"Ke dưới = {value:0} mm";
				text5 = $"L1 + {value:0} mm";
				text6 = $"L1 = W_gối - {value4:0}";
				text7 = $"L2 = {value:0}";
				flag11 = true;
				flag12 = true;
			}
		}
		else
		{
			text3 = $"Min(W_gối - {value4:0}, {value3:0}d)";
			text4 = $"0 (Gối hẹp: Max({value3:0}d - L1, {value:0}))";
			text5 = $"La = {value3:0}d";
			if (flag9)
			{
				text6 = $"L1 = {value3:0}d";
				text7 = "";
				flag11 = false;
				flag12 = false;
			}
			else
			{
				text6 = $"L1 = W_gối - {value4:0}";
				text7 = $"L2 = {value3:0}d - L1";
				flag11 = true;
				flag12 = true;
			}
		}
		double num14 = (flag12 ? (num6 + 14.0) : (num6 + 46.0));
		TxtPreviewTitle.Text = "Quy tắc tính: Thép " + text2 + " tại " + text;
		TxtPreviewL1.Text = text3;
		TxtPreviewL2.Text = text4;
		TxtPreviewTotal.Text = text5;
		Rectangle element = new Rectangle
		{
			Width = width,
			Height = height,
			Fill = new SolidColorBrush(color),
			Stroke = new SolidColorBrush(color2),
			StrokeThickness = 1.5,
			RadiusX = 3.0,
			RadiusY = 3.0
		};
		Canvas.SetLeft(element, num6);
		Canvas.SetTop(element, num12);
		((Panel)BeamPreviewCanvas).Children.Add(element);
		TextBlock element2 = new TextBlock
		{
			Text = text.ToUpper() + " (W_gối)",
			FontSize = 10.0,
			FontWeight = FontWeights.Bold,
			Foreground = new SolidColorBrush(color2),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		Canvas.SetLeft(element2, num6 + 10.0);
		Canvas.SetTop(element2, num12 + 6.0);
		((Panel)BeamPreviewCanvas).Children.Add(element2);
		Rectangle element3 = new Rectangle
		{
			Width = num8,
			Height = num11,
			Fill = new SolidColorBrush(Color.FromRgb(30, 41, 59)),
			Stroke = new SolidColorBrush(Color.FromRgb(71, 85, 105)),
			StrokeThickness = 1.5
		};
		Canvas.SetLeft(element3, num7);
		Canvas.SetTop(element3, num9);
		((Panel)BeamPreviewCanvas).Children.Add(element3);
		TextBlock element4 = new TextBlock
		{
			Text = "DẦM BTCT (H_dầm)",
			FontSize = 10.0,
			Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)),
			FontWeight = FontWeights.SemiBold
		};
		Canvas.SetLeft(element4, num7 + 25.0);
		Canvas.SetTop(element4, num9 + num11 / 2.0 - 7.0);
		((Panel)BeamPreviewCanvas).Children.Add(element4);
		Line element5 = new Line
		{
			X1 = num7,
			Y1 = num12,
			X2 = num7,
			Y2 = num13,
			Stroke = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
			StrokeThickness = 1.0,
			StrokeDashArray = new DoubleCollection { 3.0, 3.0 }
		};
		((Panel)BeamPreviewCanvas).Children.Add(element5);
		double num15 = (flag ? (num10 - 12.0) : (num9 + 12.0));
		double num16 = num7 + num8 - 15.0;
		Color color3 = Color.FromRgb(56, 189, 248);
		if (!flag)
		{
			if (flag2)
			{
				color3 = Color.FromRgb(244, 63, 94);
			}
		}
		else
		{
			color3 = Color.FromRgb(250, 204, 21);
		}
		double num17 = ((!flag && !flag5 && num2 != 2) ? (num11 - 10.0) : (num11 - 24.0));
		if (flag)
		{
			num17 = num11 - 36.0;
		}
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(new Point(num16, num15), isFilled: false, isClosed: false);
			streamGeometryContext.LineTo(new Point(num14, num15), isStroked: true, isSmoothJoin: false);
			if (flag11)
			{
				double num18 = ((!flag) ? (num15 + num17) : (num15 - num17));
				streamGeometryContext.LineTo(new Point(num14, num18), isStroked: true, isSmoothJoin: false);
			}
		}
		((Freezable)streamGeometry).Freeze();
		Path path = new Path
		{
			Data = streamGeometry,
			Stroke = new SolidColorBrush(color3),
			StrokeThickness = 3.5,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			StrokeLineJoin = PenLineJoin.Round
		};
		if (flag2)
		{
			path.StrokeDashArray = new DoubleCollection { 12.0, 2.0 };
		}
		((Panel)BeamPreviewCanvas).Children.Add(path);
		double num19 = (flag ? (num13 + 8.0) : (num12 - 8.0));
		if (!(num19 >= 5.0))
		{
			num19 = 8.0;
		}
		if (!(num19 <= num5 - 15.0))
		{
			num19 = num5 - 15.0;
		}
		Line line = new Line
		{
			X1 = num14,
			Y1 = num19,
			X2 = num7,
			Y2 = num19,
			Stroke = new SolidColorBrush(Color.FromRgb(16, 185, 129)),
			StrokeThickness = 1.2
		};
		((Panel)BeamPreviewCanvas).Children.Add(line);
		Line element6 = new Line
		{
			X1 = num14,
			Y1 = num19 - 4.0,
			X2 = num14,
			Y2 = num19 + 4.0,
			Stroke = line.Stroke,
			StrokeThickness = 1.2
		};
		Line element7 = new Line
		{
			X1 = num7,
			Y1 = num19 - 4.0,
			X2 = num7,
			Y2 = num19 + 4.0,
			Stroke = line.Stroke,
			StrokeThickness = 1.2
		};
		((Panel)BeamPreviewCanvas).Children.Add(element6);
		((Panel)BeamPreviewCanvas).Children.Add(element7);
		TextBlock element8 = new TextBlock
		{
			Text = text6,
			FontSize = 9.5,
			FontWeight = FontWeights.Bold,
			Foreground = new SolidColorBrush(Color.FromRgb(16, 185, 129))
		};
		Canvas.SetLeft(element8, Math.Max(4.0, (num14 + num7) / 2.0 - 38.0));
		Canvas.SetTop(element8, (!flag) ? (num19 - 14.0) : (num19 + 3.0));
		((Panel)BeamPreviewCanvas).Children.Add(element8);
		if (flag11)
		{
			double num20 = num14 + 8.0;
			double val = (flag ? (num15 - num17) : (num15 + num17));
			double num21 = Math.Min(num15, val);
			double num22 = Math.Max(num15, val);
			Line line2 = new Line
			{
				X1 = num20,
				Y1 = num21,
				X2 = num20,
				Y2 = num22,
				Stroke = new SolidColorBrush(Color.FromRgb(245, 158, 11)),
				StrokeThickness = 1.2
			};
			((Panel)BeamPreviewCanvas).Children.Add(line2);
			Line element9 = new Line
			{
				X1 = num20 - 4.0,
				Y1 = num21,
				X2 = num20 + 4.0,
				Y2 = num21,
				Stroke = line2.Stroke,
				StrokeThickness = 1.2
			};
			Line element10 = new Line
			{
				X1 = num20 - 4.0,
				Y1 = num22,
				X2 = num20 + 4.0,
				Y2 = num22,
				Stroke = line2.Stroke,
				StrokeThickness = 1.2
			};
			((Panel)BeamPreviewCanvas).Children.Add(element9);
			((Panel)BeamPreviewCanvas).Children.Add(element10);
			TextBlock element11 = new TextBlock
			{
				Text = text7,
				FontSize = 9.0,
				FontWeight = FontWeights.Bold,
				Foreground = new SolidColorBrush(Color.FromRgb(245, 158, 11))
			};
			Canvas.SetLeft(element11, num20 + 6.0);
			Canvas.SetTop(element11, (num21 + num22) / 2.0 - 7.0);
			((Panel)BeamPreviewCanvas).Children.Add(element11);
		}
	}


	internal static bool MR1sGPwl6DsaQl7CX7ua()
	{
		return Rhm2t1wlQEkxggHaxFnl == null;
	}
}
