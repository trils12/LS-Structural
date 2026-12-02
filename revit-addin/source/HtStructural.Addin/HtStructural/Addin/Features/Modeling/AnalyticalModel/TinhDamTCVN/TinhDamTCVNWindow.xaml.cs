using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public partial class TinhDamTCVNWindow : BaseWindow, IComponentConnector
{
	private TinhDamTCVNViewModel FbbjgjwtG2t;

	private double hxejgN6EXZv = 1.0;

	private double IdAjgc7bF5S = 1.0;

	private double b5gjgTO5X4Z;

	private double aBfjg3H5ZoI;

	private double PKIjgZfvVaP;

	private double bBpjgPNHvkf;

	private bool SvejgRn7wws;

	private Point tvtjgJC2D3R;

	private double nZrjgD5HMxe;

	private double y6CjgbHhRU1;

	private GridLength XSdjgvDUX8E = new GridLength(340.0);

	private TinhDamDetachedTableWindow vdnjgBYssIG;

	private bool XgJjgGWMvo0;

	private Point EcwjghwmNUU;

	private bool W0qjgwALRHN;

	internal static object ItGNjM6u9v9GGMSEC0e5;

	public TinhDamTCVNWindow(TinhDamTCVNViewModel tinhDamTCVNViewModel_1)
	{
		InitializeComponent();
		DataContext = tinhDamTCVNViewModel_1;
		FbbjgjwtG2t = tinhDamTCVNViewModel_1;
		FbbjgjwtG2t.RequestRedrawPlanCanvas += (object? sender, EventArgs e) =>
		{
			nqwjqKSVmkx();
		};
		FbbjgjwtG2t.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "ShowBeamName" || e.PropertyName == "ShowSection" || e.PropertyName == "ShowTopRebar" || e.PropertyName == "ShowBotRebar" || e.PropertyName == "ShowStirrup" || e.PropertyName == "ShowGroupName" || e.PropertyName == "ShowDetailName" || e.PropertyName == "ShowCrackCheck" || e.PropertyName == "ShowStirrupCheck" || e.PropertyName == "ShowSlab" || e.PropertyName == "ShowRebarArea" || e.PropertyName == "TextOffsetTop" || e.PropertyName == "TextOffsetBot" || e.PropertyName == "PlanFontSize" || e.PropertyName == "PlanStory" || e.PropertyName == "SelectedStory" || e.PropertyName == "MapMethodIndex" || e.PropertyName == "SelectedPlanBeam" || e.PropertyName == "PlanViewMode" || e.PropertyName == "IsPlanModeEtabs" || e.PropertyName == "IsPlanModeRevit" || e.PropertyName == "IsPlanModeCombine" || e.PropertyName == "DisplayViewMode" || e.PropertyName == "IsViewModePlan" || e.PropertyName == "IsViewModeElevation" || e.PropertyName == "ElevationDirection" || e.PropertyName == "IsElevationDirectionX" || e.PropertyName == "IsElevationDirectionY" || e.PropertyName == "SelectedElevationAxis" || e.PropertyName == "ShowJointNodes" || e.PropertyName == "ShowRevitIn3D" || e.PropertyName == "ShowEtabsIn3D" || e.PropertyName == "ShowColumnsIn3D" || e.PropertyName == "SelectedBeamChainMappingGroup" || e.PropertyName == "SelectedBeamSpanMappingResult")
			{
				nqwjqKSVmkx();
			}
			if (e.PropertyName == "PlanBeams")
			{
				nqwjqKSVmkx();
			}
			if (e.PropertyName == "IsBottomDrawerExpanded")
			{
				M5LjqfjM7lJ(FbbjgjwtG2t.IsBottomDrawerExpanded);
			}
		};
		FbbjgjwtG2t.PlanBeams.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			nqwjqKSVmkx();
		};
		FbbjgjwtG2t.BeamChainMappingGroups.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			nqwjqKSVmkx();
		};
	}

	private void tRujq63S0Fp(object sender, RoutedEventArgs e)
	{
		try
		{
			if (vdnjgBYssIG == null || !vdnjgBYssIG.IsLoaded)
			{
				if (BottomDrawerRow != null && !(BottomDrawerRow.Height.Value <= 50.0))
				{
					XSdjgvDUX8E = BottomDrawerRow.Height;
				}
				if (BottomDrawerRow != null)
				{
					BottomDrawerRow.MinHeight = 0.0;
					BottomDrawerRow.Height = new GridLength(0.0);
				}
				if (BottomDrawerSplitter != null)
				{
					((UIElement)BottomDrawerSplitter).Visibility = System.Windows.Visibility.Collapsed;
				}
				vdnjgBYssIG = new TinhDamDetachedTableWindow(FbbjgjwtG2t);
				try
				{
					vdnjgBYssIG.Owner = this;
				}
				catch
				{
				}
				vdnjgBYssIG.RequestDockBack += () =>
				{
					jE7jqrhKsNN();
				};
				vdnjgBYssIG.Closed += (object? obj2, EventArgs e2) =>
				{
					vdnjgBYssIG = null;
					jE7jqrhKsNN();
				};
				vdnjgBYssIG.Show();
			}
			else
			{
				vdnjgBYssIG.Activate();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Không thể mở cửa sổ nổi: " + ex.Message, "Thông Báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void jE7jqrhKsNN()
	{
		if (vdnjgBYssIG != null && vdnjgBYssIG.IsLoaded)
		{
			TinhDamDetachedTableWindow tinhDamDetachedTableWindow2 = vdnjgBYssIG;
			vdnjgBYssIG = null;
			tinhDamDetachedTableWindow2.Close();
		}
		if (BottomDrawerRow != null)
		{
			BottomDrawerRow.MinHeight = 160.0;
			BottomDrawerRow.Height = ((XSdjgvDUX8E.Value <= 50.0) ? new GridLength(280.0) : XSdjgvDUX8E);
		}
		if (BottomDrawerSplitter != null)
		{
			((UIElement)BottomDrawerSplitter).Visibility = System.Windows.Visibility.Visible;
		}
		if (FbbjgjwtG2t != null)
		{
			FbbjgjwtG2t.IsBottomDrawerExpanded = true;
		}
	}

	private void AG9jqXqcOjv(object sender, RoutedEventArgs e)
	{
		if (FbbjgjwtG2t != null)
		{
			FbbjgjwtG2t.IsBottomDrawerExpanded = !FbbjgjwtG2t.IsBottomDrawerExpanded;
		}
	}

	private void p1Yjq0X3Fex(object sender, RoutedEventArgs e)
	{
		if (sender is Button { ContextMenu: not null } button)
		{
			button.ContextMenu.PlacementTarget = button;
			button.ContextMenu.Placement = PlacementMode.Bottom;
			button.ContextMenu.IsOpen = true;
		}
	}

	private void gH6jq2m0OHD(object sender, RoutedEventArgs e)
	{
		if (sender is Button { ContextMenu: not null } button)
		{
			button.ContextMenu.PlacementTarget = button;
			button.ContextMenu.Placement = PlacementMode.Bottom;
			button.ContextMenu.IsOpen = true;
		}
	}

	private void M5LjqfjM7lJ(bool bool_4)
	{
		if (BottomDrawerRow == null)
		{
			return;
		}
		if (!bool_4)
		{
			if (!(BottomDrawerRow.Height.Value <= 50.0))
			{
				XSdjgvDUX8E = BottomDrawerRow.Height;
			}
			BottomDrawerRow.MinHeight = 0.0;
			BottomDrawerRow.Height = GridLength.Auto;
			if (BottomDrawerSplitter != null)
			{
				((UIElement)BottomDrawerSplitter).Visibility = System.Windows.Visibility.Collapsed;
			}
		}
		else
		{
			BottomDrawerRow.MinHeight = 160.0;
			BottomDrawerRow.Height = ((XSdjgvDUX8E.Value <= 50.0) ? new GridLength(280.0) : XSdjgvDUX8E);
			if (BottomDrawerSplitter != null)
			{
				((UIElement)BottomDrawerSplitter).Visibility = System.Windows.Visibility.Visible;
			}
		}
	}

	private void nIujqIO5SiG(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source == BottomDrawerTabControl && FbbjgjwtG2t != null && !FbbjgjwtG2t.IsBottomDrawerExpanded)
		{
			FbbjgjwtG2t.IsBottomDrawerExpanded = true;
		}
	}

	private void ElpjqycjCNf(object sender, SizeChangedEventArgs e)
	{
		nqwjqKSVmkx();
	}

	private void eZqjqSPniYN(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)BeamPlanCanvas);
		double num = hxejgN6EXZv;
		hxejgN6EXZv *= ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
		hxejgN6EXZv = Math.Max(0.1, Math.Min(20.0, hxejgN6EXZv));
		double num2 = hxejgN6EXZv / num;
		PKIjgZfvVaP = position.X - num2 * (position.X - PKIjgZfvVaP);
		bBpjgPNHvkf = position.Y - num2 * (position.Y - bBpjgPNHvkf);
		nqwjqKSVmkx();
	}

	private void Sg3jqW0R4f4(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		SvejgRn7wws = true;
		tvtjgJC2D3R = e.GetPosition((IInputElement)BeamPlanCanvas);
		nZrjgD5HMxe = PKIjgZfvVaP;
		y6CjgbHhRU1 = bBpjgPNHvkf;
		((UIElement)BeamPlanCanvas).CaptureMouse();
	}

	private void yDLjq81QEg0(object sender, MouseButtonEventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		SvejgRn7wws = false;
		((UIElement)BeamPlanCanvas).ReleaseMouseCapture();
		Point position = e.GetPosition((IInputElement)BeamPlanCanvas);
		double num = Math.Abs(position.X - tvtjgJC2D3R.X);
		double num2 = Math.Abs(position.Y - tvtjgJC2D3R.Y);
		if (num >= 5.0 || !(num2 < 5.0) || FbbjgjwtG2t == null)
		{
			return;
		}
		if (FbbjgjwtG2t.SelectedBeamChainMappingGroup != null && FbbjgjwtG2t.SelectedBeamChainMappingGroup.Nodes.Count > 0)
		{
			foreach (BeamSupportNode node in FbbjgjwtG2t.SelectedBeamChainMappingGroup.Nodes)
			{
				if (!(Math.Sqrt(Math.Pow(position.X - node.ScreenX, 2.0) + Math.Pow(position.Y - node.ScreenY, 2.0)) > 14.0))
				{
					rQqjq58oxPq(position, node);
					return;
				}
			}
		}
		if ((FbbjgjwtG2t.IsPlanModeRevit || FbbjgjwtG2t.IsPlanModeCombine) && FbbjgjwtG2t.BeamChainMappingGroups != null && FbbjgjwtG2t.BeamChainMappingGroups.Count > 0)
		{
			double num3 = 15.0;
			BeamChainMatchRow beamChainMatchRow2 = null;
			double sh6BOBI829X = 80.0;
			double pj8BOGwwAv0 = 60.0;
			Func<double, double> func = (double x) => PKIjgZfvVaP + (sh6BOBI829X + (x - b5gjgTO5X4Z) * IdAjgc7bF5S) * hxejgN6EXZv;
			Func<double, double> func2 = (double y) => bBpjgPNHvkf + (pj8BOGwwAv0 + (aBfjg3H5ZoI - y) * IdAjgc7bF5S) * hxejgN6EXZv;
			foreach (BeamChainMatchRow beamChainMappingGroup in FbbjgjwtG2t.BeamChainMappingGroups)
			{
				if (beamChainMappingGroup.Spans == null || beamChainMappingGroup.Spans.Count <= 0)
				{
					continue;
				}
				foreach (BeamSpanMatchRow span in beamChainMappingGroup.Spans)
				{
					double double_ = func(span.X1);
					double double_2 = func2(span.Y1);
					double double_3 = func(span.X2);
					double double_4 = func2(span.Y2);
					double num4 = PhNjgs156VZ(position.X, position.Y, double_, double_2, double_3, double_4);
					if (num4 < num3)
					{
						num3 = num4;
						beamChainMatchRow2 = beamChainMappingGroup;
					}
				}
			}
			if (beamChainMatchRow2 != null)
			{
				FbbjgjwtG2t.SelectedBeamChainMappingGroup = beamChainMatchRow2;
				FbbjgjwtG2t.BottomDrawerActiveTabIndex = 1;
				nqwjqKSVmkx();
				ContextMenu contextMenu = new ContextMenu();
				MenuItem newItem = new MenuItem
				{
					Header = $"Chuỗi dầm: {beamChainMatchRow2.ChainName} ({beamChainMatchRow2.StatusBadgeDisplay})",
					IsEnabled = false,
					FontWeight = FontWeights.Bold,
					Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184))
				};
				contextMenu.Items.Add(newItem);
				contextMenu.Items.Add(new Separator());
				MenuItem menuItem = new MenuItem
				{
					Header = "Đẩy thép xuống công cụ Bố trí Thép Dầm",
					Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248))
				};
				menuItem.Click += (object obj, RoutedEventArgs e2) =>
				{
					if (FbbjgjwtG2t.PushMappedRebarToRevitCommand.CanExecute(null))
					{
						FbbjgjwtG2t.PushMappedRebarToRevitCommand.Execute(null);
					}
				};
				contextMenu.Items.Add(menuItem);
				MenuItem menuItem2 = new MenuItem
				{
					Header = "Quét lại nhịp dầm tầng này",
					Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(241, 245, 249))
				};
				menuItem2.Click += (object obj, RoutedEventArgs e2) =>
				{
					if (FbbjgjwtG2t.ScanRevitBeamSpansCommand.CanExecute(null))
					{
						FbbjgjwtG2t.ScanRevitBeamSpansCommand.Execute(null);
					}
				};
				contextMenu.Items.Add(menuItem2);
				contextMenu.PlacementTarget = (UIElement)BeamPlanCanvas;
				contextMenu.Placement = PlacementMode.MousePoint;
				contextMenu.IsOpen = true;
				return;
			}
		}
		double num5 = 15.0;
		BeamBatchItem beamBatchItem = null;
		string selectedStory = FbbjgjwtG2t.SelectedStory;
		string KTiBOP2GErO = selectedStory?.Trim().Normalize(NormalizationForm.FormC);
		bool xN4BOZ1d3tN = !string.IsNullOrEmpty(selectedStory) && selectedStory != "Tất cả";
		List<BeamBatchItem> list = FbbjgjwtG2t.BatchItems.Where((BeamBatchItem b) => !xN4BOZ1d3tN || string.Equals(b.StoryName?.Trim().Normalize(NormalizationForm.FormC), KTiBOP2GErO, StringComparison.OrdinalIgnoreCase)).ToList();
		double r3HBORPvZXB = 80.0;
		double NGPBOJjG2YE = 60.0;
		Func<double, double> func3 = (double x) => PKIjgZfvVaP + (r3HBORPvZXB + (x - b5gjgTO5X4Z) * IdAjgc7bF5S) * hxejgN6EXZv;
		Func<double, double> func4 = (double y) => bBpjgPNHvkf + (NGPBOJjG2YE + (aBfjg3H5ZoI - y) * IdAjgc7bF5S) * hxejgN6EXZv;
		foreach (BeamBatchItem item in list)
		{
			double double_5 = func3(item.X1);
			double double_6 = func4(item.Y1);
			double double_7 = func3(item.X2);
			double double_8 = func4(item.Y2);
			double num6 = PhNjgs156VZ(position.X, position.Y, double_5, double_6, double_7, double_8);
			if (num6 < num5)
			{
				num5 = num6;
				beamBatchItem = item;
			}
		}
		if (beamBatchItem == null)
		{
			return;
		}
		foreach (BeamBatchItem batchItem in FbbjgjwtG2t.BatchItems)
		{
			batchItem.IsSelected = batchItem.EtabsName == beamBatchItem.EtabsName && batchItem.StoryName == beamBatchItem.StoryName;
		}
		FbbjgjwtG2t.RAMjWt8Molr();
		nqwjqKSVmkx();
		BeamSpanSummaryRow o20BO6uGFIi = null;
		if (FbbjgjwtG2t.SelectedBeamSpans != null && FbbjgjwtG2t.SelectedBeamSpans.Count > 0)
		{
			if (FbbjgjwtG2t.SelectedBeamSpans.Count != 1)
			{
				double num7 = func3(beamBatchItem.X1);
				double num8 = func4(beamBatchItem.Y1);
				double num9 = func3(beamBatchItem.X2);
				double num10 = func4(beamBatchItem.Y2);
				double num11 = Math.Sqrt((num9 - num7) * (num9 - num7) + (num10 - num8) * (num10 - num8));
				if (!(num11 <= 0.0))
				{
					double num12 = num9 - num7;
					double num13 = num10 - num8;
					double num14 = position.X - num7;
					double num15 = position.Y - num8;
					double val = (num14 * num12 + num15 * num13) / (num11 * num11);
					val = Math.Max(0.0, Math.Min(1.0, val));
					double num16 = FbbjgjwtG2t.SelectedBeamSpans.Sum((BeamSpanSummaryRow s) => s.StartItem.SpanLength);
					if (num16 > 0.0)
					{
						double num17 = val * num16;
						double num18 = 0.0;
						foreach (BeamSpanSummaryRow selectedBeamSpan in FbbjgjwtG2t.SelectedBeamSpans)
						{
							num18 += selectedBeamSpan.StartItem.SpanLength;
							if (!(num17 > num18))
							{
								o20BO6uGFIi = selectedBeamSpan;
								break;
							}
						}
					}
				}
			}
			else
			{
				o20BO6uGFIi = FbbjgjwtG2t.SelectedBeamSpans[0];
			}
			if (o20BO6uGFIi == null)
			{
				o20BO6uGFIi = FbbjgjwtG2t.SelectedBeamSpans[0];
			}
		}
		if (o20BO6uGFIi == null)
		{
			return;
		}
		ContextMenu contextMenu2 = new ContextMenu();
		string spanHeader = o20BO6uGFIi.SpanHeader;
		MenuItem menuItem3 = new MenuItem
		{
			Header = "Kiểm tra chi tiết uốn/cắt/nứt (" + spanHeader + ")..."
		};
		menuItem3.Click += (object obj, RoutedEventArgs e2) =>
		{
			if (FbbjgjwtG2t.ViewDetailedCalculationCommand.CanExecute(o20BO6uGFIi))
			{
				FbbjgjwtG2t.ViewDetailedCalculationCommand.Execute(o20BO6uGFIi);
			}
		};
		contextMenu2.Items.Add(menuItem3);
		MenuItem menuItem4 = new MenuItem
		{
			Header = "Kiểm tra độ võng chi tiết (" + spanHeader + ")..."
		};
		menuItem4.Click += (object obj, RoutedEventArgs e2) =>
		{
			if (FbbjgjwtG2t.ViewDetailedDeflectionCommand.CanExecute(o20BO6uGFIi))
			{
				FbbjgjwtG2t.ViewDetailedDeflectionCommand.Execute(o20BO6uGFIi);
			}
		};
		contextMenu2.Items.Add(menuItem4);
		contextMenu2.PlacementTarget = (UIElement)BeamPlanCanvas;
		contextMenu2.Placement = PlacementMode.MousePoint;
		contextMenu2.IsOpen = true;
	}

	private void rQqjq58oxPq(Point point_2, BeamSupportNode beamSupportNode_0)
	{
		if (beamSupportNode_0 != null && FbbjgjwtG2t != null)
		{
			ContextMenu contextMenu = new ContextMenu();
			MenuItem newItem = new MenuItem
			{
				Header = $"Nút: {beamSupportNode_0.Name} ({beamSupportNode_0.NodeTypeDisplay})",
				IsEnabled = false,
				FontWeight = FontWeights.Bold,
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184))
			};
			contextMenu.Items.Add(newItem);
			contextMenu.Items.Add(new Separator());
			bool flag = beamSupportNode_0.Role == "SUPPORT";
			MenuItem menuItem = new MenuItem
			{
				Header = ((!flag) ? "    " : "✓  ") + "Gối đỡ (G)",
				FontWeight = ((!flag) ? FontWeights.Normal : FontWeights.Bold),
				Foreground = ((!flag) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(241, 245, 249)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(248, 113, 113)))
			};
			menuItem.Click += (object sender, RoutedEventArgs e) =>
			{
				FbbjgjwtG2t.vV9j51Zbitb(beamSupportNode_0, "SUPPORT");
				nqwjqKSVmkx();
			};
			contextMenu.Items.Add(menuItem);
			bool flag2 = beamSupportNode_0.Role == "SECONDARY";
			MenuItem menuItem2 = new MenuItem
			{
				Header = ((!flag2) ? "    " : "✓  ") + "Dầm phụ (P)",
				FontWeight = (flag2 ? FontWeights.Bold : FontWeights.Normal),
				Foreground = ((!flag2) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(241, 245, 249)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(52, 211, 153)))
			};
			menuItem2.Click += (object sender, RoutedEventArgs e) =>
			{
				FbbjgjwtG2t.vV9j51Zbitb(beamSupportNode_0, "SECONDARY");
				nqwjqKSVmkx();
			};
			contextMenu.Items.Add(menuItem2);
			bool flag3 = beamSupportNode_0.Role == "PLANTING_COLUMN";
			MenuItem menuItem3 = new MenuItem
			{
				Header = ((!flag3) ? "    " : "✓  ") + "Cột cấy (T)",
				FontWeight = (flag3 ? FontWeights.Bold : FontWeights.Normal),
				Foreground = ((!flag3) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(241, 245, 249)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(251, 191, 36)))
			};
			menuItem3.Click += (object sender, RoutedEventArgs e) =>
			{
				FbbjgjwtG2t.vV9j51Zbitb(beamSupportNode_0, "PLANTING_COLUMN");
				nqwjqKSVmkx();
			};
			contextMenu.Items.Add(menuItem3);
			bool flag4 = beamSupportNode_0.Role == "DELETED";
			MenuItem menuItem4 = new MenuItem
			{
				Header = ((!flag4) ? "    " : "✓  ") + "Xóa liên kết (X)",
				FontWeight = ((!flag4) ? FontWeights.Normal : FontWeights.Bold),
				Foreground = (flag4 ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(241, 245, 249)))
			};
			menuItem4.Click += (object sender, RoutedEventArgs e) =>
			{
				FbbjgjwtG2t.vV9j51Zbitb(beamSupportNode_0, "DELETED");
				nqwjqKSVmkx();
			};
			contextMenu.Items.Add(menuItem4);
			contextMenu.Items.Add(new Separator());
			MenuItem menuItem5 = new MenuItem
			{
				Header = "    Khôi phục mặc định"
			};
			menuItem5.Click += (object sender, RoutedEventArgs e) =>
			{
				FbbjgjwtG2t.vV9j51Zbitb(beamSupportNode_0, "DEFAULT");
				nqwjqKSVmkx();
			};
			contextMenu.Items.Add(menuItem5);
			contextMenu.PlacementTarget = (UIElement)BeamPlanCanvas;
			contextMenu.Placement = PlacementMode.MousePoint;
			contextMenu.IsOpen = true;
		}
	}

	private void l5Yjqurewbx(object sender, MouseButtonEventArgs e)
	{
		object originalSource = e.OriginalSource;
		DependencyObject val = (DependencyObject)((originalSource is DependencyObject) ? originalSource : null);
		while (val != null && !(val is DataGridRow))
		{
			val = VisualTreeHelper.GetParent(val);
		}
		if (val is DataGridRow dataGridRow)
		{
			dataGridRow.IsSelected = true;
			dataGridRow.Focus();
		}
	}

	private void gMEjq10P6ZD(object sender, MouseEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)BeamPlanCanvas);
		if (!XgJjgGWMvo0)
		{
			if (SvejgRn7wws)
			{
				PKIjgZfvVaP = nZrjgD5HMxe + (position.X - tvtjgJC2D3R.X);
				bBpjgPNHvkf = y6CjgbHhRU1 + (position.Y - tvtjgJC2D3R.Y);
				nqwjqKSVmkx();
			}
			return;
		}
		double length = Math.Min(position.X, EcwjghwmNUU.X);
		double length2 = Math.Min(position.Y, EcwjghwmNUU.Y);
		double width = Math.Abs(position.X - EcwjghwmNUU.X);
		double height = Math.Abs(position.Y - EcwjghwmNUU.Y);
		if (BeamPlanSelectionBox != null)
		{
			Canvas.SetLeft((UIElement)BeamPlanSelectionBox, length);
			Canvas.SetTop((UIElement)BeamPlanSelectionBox, length2);
			((FrameworkElement)BeamPlanSelectionBox).Width = width;
			((FrameworkElement)BeamPlanSelectionBox).Height = height;
			if (position.X >= EcwjghwmNUU.X)
			{
				((Shape)BeamPlanSelectionBox).Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229));
				((Shape)BeamPlanSelectionBox).Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(34, 74, 159, 229));
			}
			else
			{
				((Shape)BeamPlanSelectionBox).Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80));
				((Shape)BeamPlanSelectionBox).Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(34, 76, 175, 80));
			}
		}
	}

	private void HC6jq7G8KXk(object sender, MouseButtonEventArgs e)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (e.ClickCount != 2)
		{
			XgJjgGWMvo0 = true;
			EcwjghwmNUU = e.GetPosition((IInputElement)BeamPlanCanvas);
			((UIElement)BeamPlanCanvas).CaptureMouse();
			if (BeamPlanSelectionBox != null)
			{
				((FrameworkElement)BeamPlanSelectionBox).Width = 0.0;
				((FrameworkElement)BeamPlanSelectionBox).Height = 0.0;
				Canvas.SetLeft((UIElement)BeamPlanSelectionBox, EcwjghwmNUU.X);
				Canvas.SetTop((UIElement)BeamPlanSelectionBox, EcwjghwmNUU.Y);
				((UIElement)BeamPlanSelectionBox).Visibility = System.Windows.Visibility.Visible;
			}
		}
		else
		{
			hxejgN6EXZv = 1.0;
			PKIjgZfvVaP = 0.0;
			bBpjgPNHvkf = 0.0;
			nqwjqKSVmkx();
		}
	}

	private void DuEjqOLkI5X(object sender, MouseButtonEventArgs e)
	{
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		if (!XgJjgGWMvo0)
		{
			return;
		}
		XgJjgGWMvo0 = false;
		((UIElement)BeamPlanCanvas).ReleaseMouseCapture();
		if (BeamPlanSelectionBox != null)
		{
			((UIElement)BeamPlanSelectionBox).Visibility = System.Windows.Visibility.Collapsed;
		}
		if (FbbjgjwtG2t == null)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)BeamPlanCanvas);
		double num = Math.Abs(position.X - EcwjghwmNUU.X);
		double num2 = Math.Abs(position.Y - EcwjghwmNUU.Y);
		bool flag = !(num >= 5.0) && num2 < 5.0;
		Rect rect_ = new Rect(Math.Min(EcwjghwmNUU.X, position.X), Math.Min(EcwjghwmNUU.Y, position.Y), Math.Max(num, 1.0), Math.Max(num2, 1.0));
		FbbjgjwtG2t.ShowBatchRebarPopup = false;
		bool flag2 = ((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)2);
		bool flag3 = ((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)4);
		if (!flag2 && !flag3)
		{
			foreach (BeamBatchItem batchItem in FbbjgjwtG2t.BatchItems)
			{
				batchItem.IsSelected = false;
			}
		}
		if (!flag)
		{
			string n88BOp6qT6T = FbbjgjwtG2t.SelectedStory;
			bool ejSBOdjMnvh = !string.IsNullOrEmpty(n88BOp6qT6T) && n88BOp6qT6T != "Tất cả";
			List<BeamBatchItem> list = FbbjgjwtG2t.BatchItems.Where((BeamBatchItem b) => !ejSBOdjMnvh || b.StoryName == n88BOp6qT6T).ToList();
			HashSet<string> hashSet = new HashSet<string>();
			double CNUBOteP1xd = 80.0;
			double m0MBOzGLek7 = 60.0;
			Func<double, double> func = (double x) => PKIjgZfvVaP + (CNUBOteP1xd + (x - b5gjgTO5X4Z) * IdAjgc7bF5S) * hxejgN6EXZv;
			Func<double, double> func2 = (double y) => bBpjgPNHvkf + (m0MBOzGLek7 + (aBfjg3H5ZoI - y) * IdAjgc7bF5S) * hxejgN6EXZv;
			bool flag4 = position.X >= EcwjghwmNUU.X;
			foreach (BeamBatchItem item in list)
			{
				double num3 = func(item.X1);
				double num4 = func2(item.Y1);
				double num5 = func(item.X2);
				double num6 = func2(item.Y2);
				bool flag5 = false;
				if (flag4)
				{
					if (rect_.Contains(new Point(num3, num4)) && rect_.Contains(new Point(num5, num6)))
					{
						flag5 = true;
					}
				}
				else if (J9rjqqnIrb6(new Point(num3, num4), new Point(num5, num6), rect_))
				{
					flag5 = true;
				}
				if (flag5)
				{
					hashSet.Add(item.EtabsName + "|" + item.StoryName);
				}
			}
			foreach (BeamBatchItem batchItem2 in FbbjgjwtG2t.BatchItems)
			{
				if (hashSet.Contains(batchItem2.EtabsName + "|" + batchItem2.StoryName))
				{
					if (flag3)
					{
						batchItem2.IsSelected = false;
					}
					else
					{
						batchItem2.IsSelected = true;
					}
				}
			}
		}
		else
		{
			if (FbbjgjwtG2t.SelectedBeamChainMappingGroup != null && FbbjgjwtG2t.SelectedBeamChainMappingGroup.Nodes.Count > 0)
			{
				foreach (BeamSupportNode node in FbbjgjwtG2t.SelectedBeamChainMappingGroup.Nodes)
				{
					if (!(Math.Sqrt(Math.Pow(position.X - node.ScreenX, 2.0) + Math.Pow(position.Y - node.ScreenY, 2.0)) > 12.0))
					{
						FbbjgjwtG2t.cpBj57hsqOt(node);
						nqwjqKSVmkx();
						return;
					}
				}
			}
			if ((FbbjgjwtG2t.IsPlanModeRevit || FbbjgjwtG2t.IsPlanModeCombine) && FbbjgjwtG2t.BeamChainMappingGroups != null && FbbjgjwtG2t.BeamChainMappingGroups.Count > 0)
			{
				double num7 = 12.0;
				BeamChainMatchRow beamChainMatchRow2 = null;
				double K07BO4J9uM3 = 80.0;
				double XMXBOo1jevb = 60.0;
				Func<double, double> func3 = (double x) => PKIjgZfvVaP + (K07BO4J9uM3 + (x - b5gjgTO5X4Z) * IdAjgc7bF5S) * hxejgN6EXZv;
				Func<double, double> func4 = (double y) => bBpjgPNHvkf + (XMXBOo1jevb + (aBfjg3H5ZoI - y) * IdAjgc7bF5S) * hxejgN6EXZv;
				foreach (BeamChainMatchRow beamChainMappingGroup in FbbjgjwtG2t.BeamChainMappingGroups)
				{
					if (beamChainMappingGroup.Spans == null || beamChainMappingGroup.Spans.Count <= 0)
					{
						if (Math.Abs(beamChainMappingGroup.X1) + Math.Abs(beamChainMappingGroup.X2) > 0.001)
						{
							double double_ = func3(beamChainMappingGroup.X1);
							double double_2 = func4(beamChainMappingGroup.Y1);
							double double_3 = func3(beamChainMappingGroup.X2);
							double double_4 = func4(beamChainMappingGroup.Y2);
							double num8 = PhNjgs156VZ(position.X, position.Y, double_, double_2, double_3, double_4);
							if (num8 < num7)
							{
								num7 = num8;
								beamChainMatchRow2 = beamChainMappingGroup;
							}
						}
						continue;
					}
					foreach (BeamSpanMatchRow span in beamChainMappingGroup.Spans)
					{
						double double_5 = func3(span.X1);
						double double_6 = func4(span.Y1);
						double double_7 = func3(span.X2);
						double double_8 = func4(span.Y2);
						double num9 = PhNjgs156VZ(position.X, position.Y, double_5, double_6, double_7, double_8);
						if (num9 < num7)
						{
							num7 = num9;
							beamChainMatchRow2 = beamChainMappingGroup;
						}
					}
				}
				if (beamChainMatchRow2 != null)
				{
					FbbjgjwtG2t.SelectedBeamChainMappingGroup = beamChainMatchRow2;
					FbbjgjwtG2t.BottomDrawerActiveTabIndex = 1;
					nqwjqKSVmkx();
					return;
				}
			}
			double num10 = 8.0;
			BeamBatchItem vFGBOgyjlK5 = null;
			string selectedStory = FbbjgjwtG2t.SelectedStory;
			string PCgBO7d88ZY = selectedStory?.Trim().Normalize(NormalizationForm.FormC);
			bool AbwBO1uDaHV = !string.IsNullOrEmpty(selectedStory) && selectedStory != "Tất cả";
			List<BeamBatchItem> list2 = FbbjgjwtG2t.BatchItems.Where((BeamBatchItem b) => !AbwBO1uDaHV || string.Equals(b.StoryName?.Trim().Normalize(NormalizationForm.FormC), PCgBO7d88ZY, StringComparison.OrdinalIgnoreCase)).ToList();
			double NOuBOO9Y6iT = 80.0;
			double uBoBOqrQOwM = 60.0;
			Func<double, double> func5 = (double x) => PKIjgZfvVaP + (NOuBOO9Y6iT + (x - b5gjgTO5X4Z) * IdAjgc7bF5S) * hxejgN6EXZv;
			Func<double, double> func6 = (double y) => bBpjgPNHvkf + (uBoBOqrQOwM + (aBfjg3H5ZoI - y) * IdAjgc7bF5S) * hxejgN6EXZv;
			foreach (BeamBatchItem item2 in list2)
			{
				double double_9 = func5(item2.X1);
				double double_10 = func6(item2.Y1);
				double double_11 = func5(item2.X2);
				double double_12 = func6(item2.Y2);
				double num11 = PhNjgs156VZ(position.X, position.Y, double_9, double_10, double_11, double_12);
				if (num11 < num10)
				{
					num10 = num11;
					vFGBOgyjlK5 = item2;
				}
			}
			if (vFGBOgyjlK5 != null)
			{
				foreach (BeamBatchItem item3 in FbbjgjwtG2t.BatchItems.Where((BeamBatchItem x) => x.EtabsName == vFGBOgyjlK5.EtabsName && x.StoryName == vFGBOgyjlK5.StoryName).ToList())
				{
					if (flag3)
					{
						item3.IsSelected = false;
					}
					else if (!flag2)
					{
						item3.IsSelected = true;
					}
					else
					{
						item3.IsSelected = !item3.IsSelected;
					}
				}
			}
		}
		if (Enumerable.Count(FbbjgjwtG2t.BatchItems, (BeamBatchItem x) => x.IsSelected) <= 0)
		{
			FbbjgjwtG2t.ShowBeamDetailPanel = false;
			FbbjgjwtG2t.SelectedBeamSpans.Clear();
		}
		else
		{
			FbbjgjwtG2t.RAMjWt8Molr();
		}
		nqwjqKSVmkx();
	}

	private bool J9rjqqnIrb6(Point point_2, Point point_3, Rect rect_0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (rect_0.Contains(point_2) || rect_0.Contains(point_3) || Q19jqgQYRv0(point_2, point_3, new Point(rect_0.Left, rect_0.Top), new Point(rect_0.Right, rect_0.Top)) || Q19jqgQYRv0(point_2, point_3, new Point(rect_0.Right, rect_0.Top), new Point(rect_0.Right, rect_0.Bottom)) || Q19jqgQYRv0(point_2, point_3, new Point(rect_0.Right, rect_0.Bottom), new Point(rect_0.Left, rect_0.Bottom)))
		{
			return true;
		}
		return Q19jqgQYRv0(point_2, point_3, new Point(rect_0.Left, rect_0.Bottom), new Point(rect_0.Left, rect_0.Top));
	}

	private bool Q19jqgQYRv0(Point point_2, Point point_3, Point point_4, Point point_5)
	{
		double num = (point_2.Y - point_4.Y) * (point_5.X - point_4.X) - (point_2.X - point_4.X) * (point_5.Y - point_4.Y);
		double num2 = (point_3.X - point_2.X) * (point_5.Y - point_4.Y) - (point_3.Y - point_2.Y) * (point_5.X - point_4.X);
		if (num2 != 0.0)
		{
			double num3 = num / num2;
			num = (point_2.Y - point_4.Y) * (point_3.X - point_2.X) - (point_2.X - point_4.X) * (point_3.Y - point_2.Y);
			double num4 = num / num2;
			if (num3 < 0.0 || !(num3 <= 1.0) || !(num4 >= 0.0))
			{
				return false;
			}
			return num4 <= 1.0;
		}
		return false;
	}

	private void M3kjqai4GPf(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox { SelectedItem: not null } comboBox)
		{
			FbbjgjwtG2t.SelectedStory = comboBox.SelectedItem.ToString();
		}
		nqwjqKSVmkx();
	}

	private void nqwjqKSVmkx()
	{
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c99: Unknown result type (might be due to invalid IL or missing references)
		if (BeamPlanCanvas == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Clear();
		if (FbbjgjwtG2t == null)
		{
			return;
		}
		if (FbbjgjwtG2t.IsViewModeElevation)
		{
			jDUjgLgSw7N();
			return;
		}
		bool flag = FbbjgjwtG2t.IsPlanModeEtabs || FbbjgjwtG2t.IsPlanModeCombine;
		bool flag2 = FbbjgjwtG2t.IsPlanModeRevit || FbbjgjwtG2t.IsPlanModeCombine;
		if (!flag && !flag2)
		{
			flag = true;
		}
		if ((!flag2 && FbbjgjwtG2t.BatchItems.Count == 0) || (!flag && (FbbjgjwtG2t.BeamChainMappingGroups == null || FbbjgjwtG2t.BeamChainMappingGroups.Count == 0)) || (FbbjgjwtG2t.BatchItems.Count == 0 && (FbbjgjwtG2t.BeamChainMappingGroups == null || FbbjgjwtG2t.BeamChainMappingGroups.Count == 0)))
		{
			return;
		}
		string selectedStory = FbbjgjwtG2t.SelectedStory;
		string f2VBqNbgo5e = selectedStory?.Trim().Normalize(NormalizationForm.FormC);
		bool JyxBqm9TXIA = !string.IsNullOrEmpty(selectedStory) && selectedStory != "Tất cả";
		string text = null;
		if (JyxBqm9TXIA)
		{
			text = FbbjgjwtG2t.IFSj5F702kh(f2VBqNbgo5e);
		}
		string text2;
		if (!string.IsNullOrEmpty(text))
		{
			text2 = text;
			if (text2 != null)
			{
				goto IL_22f0;
			}
		}
		else
		{
			text2 = selectedStory;
			if (text2 != null)
			{
				goto IL_22f0;
			}
		}
		object obj = null;
		goto IL_22fb;
		IL_22f0:
		obj = text2.Trim().Normalize(NormalizationForm.FormC);
		goto IL_22fb;
		IL_22fb:
		string WJ4BqxbA1hs = (string)obj;
		int? vFvBqccMc1G = null;
		if (JyxBqm9TXIA && FbbjgjwtG2t.BridgeEngine != null)
		{
			if (FbbjgjwtG2t.BridgeEngine.Levels != null && FbbjgjwtG2t.BridgeEngine.Levels.Count > 0)
			{
				HtLevel htLevel = FbbjgjwtG2t.BridgeEngine.Levels.FirstOrDefault((HtLevel l) =>
				{
					if (string.Equals(l.Name?.Trim().Normalize(NormalizationForm.FormC), WJ4BqxbA1hs, StringComparison.OrdinalIgnoreCase) || (l.Name != null && l.Name.Trim().Normalize(NormalizationForm.FormC).EndsWith(WJ4BqxbA1hs, StringComparison.OrdinalIgnoreCase)))
					{
						return true;
					}
					return WJ4BqxbA1hs != null && WJ4BqxbA1hs.EndsWith(l.Name.Trim().Normalize(NormalizationForm.FormC), StringComparison.OrdinalIgnoreCase);
				});
				if (htLevel != null)
				{
					vFvBqccMc1G = FbbjgjwtG2t.BridgeEngine.Levels.IndexOf(htLevel);
				}
			}
			if (!vFvBqccMc1G.HasValue && FbbjgjwtG2t.BridgeEngine.PhysicalBeams != null)
			{
				HtPhysicalBeamDto htPhysicalBeamDto = FbbjgjwtG2t.BridgeEngine.PhysicalBeams.FirstOrDefault((HtPhysicalBeamDto pb) => !string.IsNullOrEmpty(pb.LevelName) && (string.Equals(pb.LevelName.Trim().Normalize(NormalizationForm.FormC), WJ4BqxbA1hs, StringComparison.OrdinalIgnoreCase) || pb.LevelName.Trim().Normalize(NormalizationForm.FormC).EndsWith(WJ4BqxbA1hs, StringComparison.OrdinalIgnoreCase) || WJ4BqxbA1hs.EndsWith(pb.LevelName.Trim().Normalize(NormalizationForm.FormC), StringComparison.OrdinalIgnoreCase)));
				if (htPhysicalBeamDto != null)
				{
					vFvBqccMc1G = htPhysicalBeamDto.Story;
				}
			}
			if (!vFvBqccMc1G.HasValue && FbbjgjwtG2t.BridgeEngine.PhysicalColumns != null)
			{
				HtPhysicalColumnDto htPhysicalColumnDto = FbbjgjwtG2t.BridgeEngine.PhysicalColumns.FirstOrDefault((HtPhysicalColumnDto pc) =>
				{
					if (string.IsNullOrEmpty(pc.LevelName))
					{
						return false;
					}
					return string.Equals(pc.LevelName.Trim().Normalize(NormalizationForm.FormC), WJ4BqxbA1hs, StringComparison.OrdinalIgnoreCase) || pc.LevelName.Trim().Normalize(NormalizationForm.FormC).EndsWith(WJ4BqxbA1hs, StringComparison.OrdinalIgnoreCase) || WJ4BqxbA1hs.EndsWith(pc.LevelName.Trim().Normalize(NormalizationForm.FormC), StringComparison.OrdinalIgnoreCase);
				});
				if (htPhysicalColumnDto != null)
				{
					vFvBqccMc1G = htPhysicalColumnDto.Story;
				}
			}
		}
		List<IGrouping<string, BeamBatchItem>> list = new List<IGrouping<string, BeamBatchItem>>();
		List<PlanColumnItem> list2 = new List<PlanColumnItem>();
		List<PlanSlabItem> list3 = new List<PlanSlabItem>();
		if (flag)
		{
			list = (from b in FbbjgjwtG2t.BatchItems
				where !JyxBqm9TXIA || FbbjgjwtG2t.oeHj5dgLJPh(b.StoryName, f2VBqNbgo5e)
				group b by b.EtabsName into g
				where Math.Abs(g.First().X1) + Math.Abs(g.First().Y1) + Math.Abs(g.First().X2) + Math.Abs(g.First().Y2) > 0.001
				select g).ToList();
			list2 = FbbjgjwtG2t.ColumnPlanItems.Where((PlanColumnItem planColumnItem) => !JyxBqm9TXIA || FbbjgjwtG2t.oeHj5dgLJPh(planColumnItem.StoryName, f2VBqNbgo5e)).ToList();
			list3 = FbbjgjwtG2t.PlanSlabs.Where((PlanSlabItem s) => !JyxBqm9TXIA || FbbjgjwtG2t.oeHj5dgLJPh(s.StoryName, f2VBqNbgo5e)).ToList();
		}
		List<BeamChainMatchRow> list4 = new List<BeamChainMatchRow>();
		if (flag2 && FbbjgjwtG2t.BeamChainMappingGroups != null)
		{
			list4 = FbbjgjwtG2t.BeamChainMappingGroups.ToList();
			if (JyxBqm9TXIA && list4.Count > 0)
			{
				list4 = list4.Where((BeamChainMatchRow rc) =>
				{
					if (!(rc.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW2))
					{
						if (vFvBqccMc1G.HasValue && int.TryParse(rc.Story, out var result5) && (result5 == vFvBqccMc1G.Value || result5 == vFvBqccMc1G.Value + 1))
						{
							return true;
						}
						if (string.IsNullOrEmpty(WJ4BqxbA1hs) || string.IsNullOrEmpty(rc.Story))
						{
							return false;
						}
						string text6 = rc.Story.Trim().Normalize(NormalizationForm.FormC);
						if (string.Equals(text6, WJ4BqxbA1hs, StringComparison.OrdinalIgnoreCase) || FbbjgjwtG2t.oeHj5dgLJPh(text6, f2VBqNbgo5e) || text6.EndsWith(WJ4BqxbA1hs, StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
						return WJ4BqxbA1hs.EndsWith(text6, StringComparison.OrdinalIgnoreCase);
					}
					if (jxSjqp418Dp(tEVBk5Gb89e7Wet6HiBW2.Story, tEVBk5Gb89e7Wet6HiBW2.LevelName, vFvBqccMc1G, WJ4BqxbA1hs))
					{
						return true;
					}
					return FbbjgjwtG2t.oeHj5dgLJPh(tEVBk5Gb89e7Wet6HiBW2.LevelName, f2VBqNbgo5e) ? true : false;
				}).ToList();
			}
		}
		if (list.Count == 0 && list2.Count == 0 && list3.Count == 0 && list4.Count == 0)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)BeamPlanCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)BeamPlanCanvas).ActualHeight;
		if (!(actualWidth >= 50.0) || !(actualHeight >= 50.0))
		{
			return;
		}
		List<double> list5 = new List<double>();
		List<double> list6 = new List<double>();
		if (flag)
		{
			foreach (IGrouping<string, BeamBatchItem> item in list)
			{
				BeamBatchItem beamBatchItem = item.First();
				list5.Add(beamBatchItem.X1);
				list5.Add(beamBatchItem.X2);
				list6.Add(beamBatchItem.Y1);
				list6.Add(beamBatchItem.Y2);
			}
			foreach (PlanColumnItem item2 in list2)
			{
				list5.Add(item2.CenterX);
				list6.Add(item2.CenterY);
			}
			if (FbbjgjwtG2t.ShowSlab)
			{
				foreach (PlanSlabItem item3 in list3)
				{
					if (item3.XPoints != null)
					{
						list5.AddRange(item3.XPoints);
					}
					if (item3.YPoints != null)
					{
						list6.AddRange(item3.YPoints);
					}
				}
			}
		}
		if (flag2)
		{
			foreach (BeamChainMatchRow item4 in list4)
			{
				if (item4.Spans == null || item4.Spans.Count <= 0)
				{
					if (Math.Abs(item4.X1) + Math.Abs(item4.X2) > 0.001)
					{
						list5.Add(item4.X1);
						list5.Add(item4.X2);
						list6.Add(item4.Y1);
						list6.Add(item4.Y2);
					}
					continue;
				}
				foreach (BeamSpanMatchRow span in item4.Spans)
				{
					list5.Add(span.X1);
					list5.Add(span.X2);
					list6.Add(span.Y1);
					list6.Add(span.Y2);
				}
			}
			if (FbbjgjwtG2t.BridgeEngine != null)
			{
				double gridOffsetDxMeters = FbbjgjwtG2t.GridOffsetDxMeters;
				double gridOffsetDyMeters = FbbjgjwtG2t.GridOffsetDyMeters;
				foreach (HtPhysicalBeamDto physicalBeam in FbbjgjwtG2t.BridgeEngine.PhysicalBeams)
				{
					if (!JyxBqm9TXIA || jxSjqp418Dp(physicalBeam.Story, physicalBeam.LevelName, vFvBqccMc1G, WJ4BqxbA1hs))
					{
						list5.Add(physicalBeam.X1 + gridOffsetDxMeters);
						list5.Add(physicalBeam.X2 + gridOffsetDxMeters);
						list6.Add(physicalBeam.Y1 + gridOffsetDyMeters);
						list6.Add(physicalBeam.Y2 + gridOffsetDyMeters);
					}
				}
				foreach (HtPhysicalColumnDto physicalColumn in FbbjgjwtG2t.BridgeEngine.PhysicalColumns)
				{
					if (!JyxBqm9TXIA || jxSjqp418Dp(physicalColumn.Story, physicalColumn.LevelName, vFvBqccMc1G, WJ4BqxbA1hs) || (vFvBqccMc1G.HasValue && physicalColumn.TopStory == vFvBqccMc1G.Value))
					{
						list5.Add(physicalColumn.X + gridOffsetDxMeters);
						list6.Add(physicalColumn.Y + gridOffsetDyMeters);
					}
				}
			}
		}
		if (list5.Count == 0 || list6.Count == 0)
		{
			return;
		}
		double QgQBq3ISw2c = list5.Min();
		double num = list5.Max();
		double num2 = list6.Min();
		double yb5BqRxhkDV = list6.Max();
		double num3 = num - QgQBq3ISw2c;
		double num4 = yb5BqRxhkDV - num2;
		if (!(num3 >= 0.001))
		{
			num3 = 1.0;
		}
		if (!(num4 >= 0.001))
		{
			num4 = 1.0;
		}
		double IwVBqT388qF = 80.0;
		double num5 = 40.0;
		double FvFBqPy1Uat = 60.0;
		double num6 = 40.0;
		double num7 = actualWidth - IwVBqT388qF - num5;
		double num8 = actualHeight - FvFBqPy1Uat - num6;
		if (!(num7 >= 50.0) || num8 < 50.0)
		{
			return;
		}
		double jMsBqZWlU6f = Math.Min(num7 / num3, num8 / num4);
		IdAjgc7bF5S = jMsBqZWlU6f;
		b5gjgTO5X4Z = QgQBq3ISw2c;
		aBfjg3H5ZoI = yb5BqRxhkDV;
		Func<double, double> func = (double x) => PKIjgZfvVaP + (IwVBqT388qF + (x - QgQBq3ISw2c) * jMsBqZWlU6f) * hxejgN6EXZv;
		Func<double, double> func2 = (double y) => bBpjgPNHvkf + (FvFBqPy1Uat + (yb5BqRxhkDV - y) * jMsBqZWlU6f) * hxejgN6EXZv;
		double double_ = num3 * 0.01 + 0.01;
		List<double> list7;
		if (FbbjgjwtG2t.GridXs != null && FbbjgjwtG2t.GridXs.Count > 0)
		{
			list7 = FbbjgjwtG2t.GridXs;
		}
		else
		{
			list7 = (flag ? dqfjqtk27xI(list5, double_) : new List<double>());
		}
		List<double> list8;
		if (FbbjgjwtG2t.GridYs != null && FbbjgjwtG2t.GridYs.Count > 0)
		{
			list8 = FbbjgjwtG2t.GridYs;
		}
		else
		{
			list8 = ((!flag) ? new List<double>() : dqfjqtk27xI(list6, double_));
		}
		if (flag && FbbjgjwtG2t.ShowSlab)
		{
			SolidColorBrush fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, 0, 150, byte.MaxValue));
			SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(100, 0, 150, byte.MaxValue));
			foreach (PlanSlabItem item5 in list3)
			{
				if (item5.XPoints != null && item5.XPoints.Count >= 3)
				{
					Polygon polygon = new Polygon
					{
						Fill = fill,
						Stroke = stroke,
						StrokeThickness = 1.0
					};
					for (int num9 = 0; num9 < item5.XPoints.Count; num9++)
					{
						polygon.Points.Add(new Point(func(item5.XPoints[num9]), func2(item5.YPoints[num9])));
					}
					((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(polygon);
				}
			}
		}
		System.Windows.Media.Color color = System.Windows.Media.Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		System.Windows.Media.Color color2 = System.Windows.Media.Color.FromArgb(180, 200, 200, 200);
		double num10 = 14.0;
		if (list7.Count > 0 && list8.Count > 0)
		{
			int num11 = 1;
			double num12 = 70.0;
			for (int num13 = 0; num13 < list7.Count; num13++)
			{
				double arg = list7[num13];
				string string_ = ((FbbjgjwtG2t.GridXNames == null || num13 >= FbbjgjwtG2t.GridXNames.Count) ? num11.ToString() : FbbjgjwtG2t.GridXNames[num13]);
				double num14 = func(arg);
				double num15 = func2(yb5BqRxhkDV) - 30.0;
				double double_2 = func2(num2) + 20.0;
				double num16 = num15 - num12;
				N3GjqzAOuvt((Canvas)BeamPlanCanvas, num14, num16, num14, double_2, new SolidColorBrush(color), 0.5);
				System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
				{
					Width = num10 * 2.0,
					Height = num10 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element, num14 - num10);
				Canvas.SetTop(element, num16 - num10);
				((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(element);
				KgLjgVvDYWT(num14, num16, string_, 10.0, Colors.White, bool_4: true);
				num11++;
			}
			char c = 'A';
			double num17 = 70.0;
			List<double> list9 = list8.OrderByDescending((double v) => v).ToList();
			for (int num18 = 0; num18 < list9.Count; num18++)
			{
				double num19 = list9[num18];
				list8.IndexOf(num19);
				int num20 = list8.Count - 1 - num18;
				string string_2 = ((FbbjgjwtG2t.GridYNames != null && num20 >= 0 && num20 < FbbjgjwtG2t.GridYNames.Count) ? FbbjgjwtG2t.GridYNames[num20] : c.ToString());
				double num21 = func2(num19);
				double num22 = func(QgQBq3ISw2c) - 30.0;
				double double_3 = func(num) + 20.0;
				double num23 = num22 - num17;
				N3GjqzAOuvt((Canvas)BeamPlanCanvas, num23, num21, double_3, num21, new SolidColorBrush(color), 0.5);
				System.Windows.Shapes.Ellipse element2 = new System.Windows.Shapes.Ellipse
				{
					Width = num10 * 2.0,
					Height = num10 * 2.0,
					Stroke = new SolidColorBrush(color2),
					StrokeThickness = 1.0
				};
				Canvas.SetLeft(element2, num23 - num10);
				Canvas.SetTop(element2, num21 - num10);
				((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(element2);
				KgLjgVvDYWT(num23, num21, string_2, 10.0, Colors.White, bool_4: true);
				if (c < 'Z')
				{
					c = (char)(c + 1);
				}
			}
			if (list7.Count > 1)
			{
				double num24 = func2(yb5BqRxhkDV) - 50.0;
				for (int num25 = 1; num25 < list7.Count; num25++)
				{
					double num26 = func(list7[num25 - 1]);
					double num27 = func(list7[num25]);
					double value = Math.Abs(list7[num25] - list7[num25 - 1]);
					if (Math.Abs(num27 - num26) >= 20.0)
					{
						N3GjqzAOuvt((Canvas)BeamPlanCanvas, num26, num24, num27, num24, new SolidColorBrush(color2), 0.8);
						N3GjqzAOuvt((Canvas)BeamPlanCanvas, num26, num24 - 4.0, num26, num24 + 4.0, new SolidColorBrush(color2), 0.8);
						N3GjqzAOuvt((Canvas)BeamPlanCanvas, num27, num24 - 4.0, num27, num24 + 4.0, new SolidColorBrush(color2), 0.8);
						KgLjgVvDYWT((num26 + num27) / 2.0, num24 - 12.0, $"{value:F2}m", 9.0, color2, bool_4: true);
					}
				}
			}
			if (list8.Count > 1)
			{
				double num28 = func(QgQBq3ISw2c) - 50.0;
				for (int num29 = 1; num29 < list8.Count; num29++)
				{
					double num30 = func2(list8[num29 - 1]);
					double num31 = func2(list8[num29]);
					double value2 = Math.Abs(list8[num29] - list8[num29 - 1]);
					if (!(Math.Abs(num30 - num31) < 20.0))
					{
						N3GjqzAOuvt((Canvas)BeamPlanCanvas, num28, num31, num28, num30, new SolidColorBrush(color2), 0.8);
						N3GjqzAOuvt((Canvas)BeamPlanCanvas, num28 - 4.0, num30, num28 + 4.0, num30, new SolidColorBrush(color2), 0.8);
						N3GjqzAOuvt((Canvas)BeamPlanCanvas, num28 - 4.0, num31, num28 + 4.0, num31, new SolidColorBrush(color2), 0.8);
						KgLjgVvDYWT(num28 - 8.0, (num30 + num31) / 2.0, $"{value2:F2}m", 9.0, color2, bool_4: true, 90.0);
					}
				}
			}
		}
		if (flag)
		{
			SolidColorBrush fill2 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(120, 180, 180, 180));
			SolidColorBrush stroke2 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 220, 220, 220));
			foreach (PlanColumnItem item6 in list2)
			{
				double num32 = func(item6.CenterX);
				double num33 = func2(item6.CenterY);
				double val = item6.Width / 1000.0 * jMsBqZWlU6f * hxejgN6EXZv;
				double val2 = item6.Depth / 1000.0 * jMsBqZWlU6f * hxejgN6EXZv;
				val = Math.Max(val, 6.0);
				val2 = Math.Max(val2, 6.0);
				System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle
				{
					Width = val,
					Height = val2,
					Fill = fill2,
					Stroke = stroke2,
					StrokeThickness = 1.0
				};
				if (!(Math.Abs(item6.Rotation) <= 0.1))
				{
					rectangle.RenderTransform = new RotateTransform(0.0 - item6.Rotation, val / 2.0, val2 / 2.0);
				}
				Canvas.SetLeft(rectangle, num32 - val / 2.0);
				Canvas.SetTop(rectangle, num33 - val2 / 2.0);
				((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(rectangle);
			}
		}
		if (flag)
		{
			double result = 2.0;
			double.TryParse(FbbjgjwtG2t.MinBeamLength, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
			foreach (IGrouping<string, BeamBatchItem> item7 in list)
			{
				BeamBatchItem beamBatchItem2 = item7.First();
				double num34 = func(beamBatchItem2.X1);
				double num35 = func2(beamBatchItem2.Y1);
				double num36 = func(beamBatchItem2.X2);
				double num37 = func2(beamBatchItem2.Y2);
				BeamBatchItem beamBatchItem3 = item7.FirstOrDefault((BeamBatchItem r) => r.Location == "Start");
				BeamBatchItem beamBatchItem4 = item7.FirstOrDefault((BeamBatchItem r) => r.Location == "Mid");
				BeamBatchItem beamBatchItem5 = item7.FirstOrDefault((BeamBatchItem r) => r.Location == "End");
				BeamBatchItem beamBatchItem_ = beamBatchItem2;
				item7.All((BeamBatchItem r) => r.IsPassTop && r.IsPassBot && r.IsPassShear);
				System.Windows.Media.Color color3 = System.Windows.Media.Color.FromRgb(76, 175, 80);
				System.Windows.Media.Color color_ = System.Windows.Media.Color.FromRgb(0, 229, byte.MaxValue);
				System.Windows.Media.Color color_2 = System.Windows.Media.Color.FromRgb(byte.MaxValue, 107, 107);
				double double_4 = ((!beamBatchItem2.IsSelected) ? 2 : 4);
				System.Windows.Media.Color color4 = ((!beamBatchItem2.IsSelected) ? color3 : System.Windows.Media.Color.FromRgb(byte.MaxValue, 152, 0));
				N3GjqzAOuvt((Canvas)BeamPlanCanvas, num34, num35, num36, num37, new SolidColorBrush(color4), double_4);
				double num38 = Math.Sqrt(Math.Pow(beamBatchItem2.X2 - beamBatchItem2.X1, 2.0) + Math.Pow(beamBatchItem2.Y2 - beamBatchItem2.Y1, 2.0));
				double value3 = Math.Atan2(num37 - num35, num36 - num34) * 180.0 / Math.PI;
				int num39;
				int num40;
				if (Math.Abs(value3) <= 45.0)
				{
					num39 = 0;
				}
				else
				{
					num39 = ((Math.Abs(value3) < 135.0) ? 1 : 0);
					if (num39 != 0)
					{
						num40 = -90;
						goto IL_166e;
					}
				}
				num40 = 0;
				goto IL_166e;
				IL_166e:
				double double_5 = num40;
				double num41 = ((num39 != 0) ? (-1) : 0);
				double num42 = ((num39 == 0) ? (-1) : 0);
				double result2 = 14.0;
				double result3 = 14.0;
				double.TryParse(FbbjgjwtG2t.TextOffsetTop, NumberStyles.Float, CultureInfo.InvariantCulture, out result2);
				double.TryParse(FbbjgjwtG2t.TextOffsetBot, NumberStyles.Float, CultureInfo.InvariantCulture, out result3);
				double result4 = 8.0;
				double.TryParse(FbbjgjwtG2t.PlanFontSize, NumberStyles.Float, CultureInfo.InvariantCulture, out result4);
				if (!(result4 >= 4.0))
				{
					result4 = 4.0;
				}
				if (!(result4 <= 24.0))
				{
					result4 = 24.0;
				}
				bool flag3;
				double[] array = ((flag3 = num38 <= result) ? new double[1] { 0.5 } : new double[3]
				{
					1.0 / 6.0,
					0.5,
					5.0 / 6.0
				});
				BeamBatchItem[] array2 = (flag3 ? new BeamBatchItem[1] { beamBatchItem4 } : new BeamBatchItem[3] { beamBatchItem3, beamBatchItem4, beamBatchItem5 });
				string[] array3 = ((!flag3) ? new string[3] { "Start", "Mid", "End" } : new string[1] { "Mid" });
				for (int num43 = 0; num43 < array.Length; num43++)
				{
					double num44 = array[num43];
					double num45 = num34 + (num36 - num34) * num44;
					double num46 = num35 + (num37 - num35) * num44;
					BeamBatchItem beamBatchItem6 = array2[num43];
					string string_3 = array3[num43];
					double num47 = result2;
					double num48 = result3;
					List<(string, System.Windows.Media.Color)> list10 = ATXjqEPfLF9(beamBatchItem_, beamBatchItem6, string_3, color_, color_2);
					if (list10.Count > 0)
					{
						double double_6 = num45 + num41 * num47;
						double double_7 = num46 + num42 * num47;
						LZAjqY3lvZY(double_6, double_7, list10, result4, double_5, bool_4: true, num41, num42);
					}
					List<(string, System.Windows.Media.Color)> list11 = jCRjq43qNbJ(beamBatchItem6, string_3, color_, color_2);
					if (list11.Count > 0)
					{
						double double_8 = num45 - num41 * num48;
						double double_9 = num46 - num42 * num48;
						LZAjqY3lvZY(double_8, double_9, list11, result4, double_5, bool_4: false, 0.0 - num41, 0.0 - num42);
					}
				}
			}
		}
		if (flag2 && FbbjgjwtG2t.BridgeEngine != null)
		{
			double gridOffsetDxMeters2 = FbbjgjwtG2t.GridOffsetDxMeters;
			double gridOffsetDyMeters2 = FbbjgjwtG2t.GridOffsetDyMeters;
			bool isPlanModeCombine = FbbjgjwtG2t.IsPlanModeCombine;
			List<HtPhysicalBeamDto> list12 = FbbjgjwtG2t.BridgeEngine.PhysicalBeams;
			if (JyxBqm9TXIA)
			{
				list12 = list12.Where((HtPhysicalBeamDto pb) => jxSjqp418Dp(pb.Story, pb.LevelName, vFvBqccMc1G, WJ4BqxbA1hs)).ToList();
			}
			Brush fill3 = ((!isPlanModeCombine) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(15, 23, 42)) : new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, 15, 23, 42)));
			Brush stroke3 = (isPlanModeCombine ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(51, 65, 85)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 116, 139)));
			Brush stroke4 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(70, 148, 163, 184));
			foreach (HtPhysicalBeamDto A4gBqDlApeU in list12)
			{
				double num49 = A4gBqDlApeU.X1 + gridOffsetDxMeters2;
				double num50 = A4gBqDlApeU.Y1 + gridOffsetDyMeters2;
				double num51 = A4gBqDlApeU.X2 + gridOffsetDxMeters2;
				double num52 = A4gBqDlApeU.Y2 + gridOffsetDyMeters2;
				double num53 = num51 - num49;
				double num54 = num52 - num50;
				double num55 = Math.Sqrt(num53 * num53 + num54 * num54);
				if (num55 < 0.001)
				{
					continue;
				}
				double num56 = (0.0 - num54) / num55;
				double num57 = num53 / num55;
				double num58 = Math.Max(A4gBqDlApeU.Width, 0.15) * 0.5;
				Point value4 = new Point(func(num49 + num56 * num58), func2(num50 + num57 * num58));
				Point value5 = new Point(func(num51 + num56 * num58), func2(num52 + num57 * num58));
				Point value6 = new Point(func(num51 - num56 * num58), func2(num52 - num57 * num58));
				Point value7 = new Point(func(num49 - num56 * num58), func2(num50 - num57 * num58));
				Polygon element3 = new Polygon
				{
					Points = new PointCollection { value4, value5, value6, value7 },
					Fill = fill3,
					Stroke = stroke3,
					StrokeThickness = ((!isPlanModeCombine) ? 1.3 : 1.0)
				};
				((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(element3);
				System.Windows.Shapes.Line element4 = new System.Windows.Shapes.Line
				{
					X1 = func(num49),
					Y1 = func2(num50),
					X2 = func(num51),
					Y2 = func2(num52),
					Stroke = stroke4,
					StrokeThickness = 0.8,
					StrokeDashArray = new DoubleCollection { 4.0, 4.0 }
				};
				((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(element4);
				bool showBeamName = FbbjgjwtG2t.ShowBeamName;
				bool showSection = FbbjgjwtG2t.ShowSection;
				BeamChainMatchRow selectedBeamChainMappingGroup = FbbjgjwtG2t.SelectedBeamChainMappingGroup;
				RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW = selectedBeamChainMappingGroup?.Chain as RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW;
				if ((selectedBeamChainMappingGroup != null && ((tEVBk5Gb89e7Wet6HiBW != null && tEVBk5Gb89e7Wet6HiBW.RevitElements.Any((Element el) => el.Id.bqynAg4Pog4() == A4gBqDlApeU.Id)) || (!string.IsNullOrEmpty(selectedBeamChainMappingGroup.ChainName) && A4gBqDlApeU.Mark == selectedBeamChainMappingGroup.ChainName))) || !(showBeamName | showSection))
				{
					continue;
				}
				double num59 = (func(num49) + func(num51)) * 0.5;
				double num60 = (func2(num50) + func2(num52)) * 0.5;
				double num61 = Math.Atan2(func2(num52) - func2(num50), func(num51) - func(num49)) * 180.0 / Math.PI;
				if (num61 <= 90.0)
				{
					if (!(num61 >= -90.0))
					{
						num61 += 180.0;
					}
				}
				else
				{
					num61 -= 180.0;
				}
				string text3 = "";
				string text4 = ((!string.IsNullOrEmpty(A4gBqDlApeU.Mark)) ? A4gBqDlApeU.Mark : A4gBqDlApeU.SectionName);
				string text5 = $"{Math.Round(A4gBqDlApeU.Width * 1000.0):F0}x{Math.Round(A4gBqDlApeU.Height * 1000.0):F0}";
				if (!(showBeamName & showSection))
				{
					if (showBeamName)
					{
						text3 = text4;
					}
					else if (showSection)
					{
						text3 = text5;
					}
				}
				else
				{
					text3 = text4 + " (" + text5 + ")";
				}
				if (!string.IsNullOrEmpty(text3))
				{
					TextBlock textBlock = new TextBlock
					{
						Text = text3,
						FontSize = 8.5,
						Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(203, 213, 225)),
						Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 15, 23, 42)),
						Padding = new Thickness(3.0, 1.0, 3.0, 1.0)
					};
					textBlock.RenderTransform = new RotateTransform(num61);
					Canvas.SetLeft(textBlock, num59 - 20.0);
					Canvas.SetTop(textBlock, num60 - 8.0);
					((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(textBlock);
				}
			}
			List<HtPhysicalColumnDto> list13 = FbbjgjwtG2t.BridgeEngine.PhysicalColumns;
			if (JyxBqm9TXIA)
			{
				list13 = list13.Where((HtPhysicalColumnDto pc) => jxSjqp418Dp(pc.Story, pc.LevelName, vFvBqccMc1G, WJ4BqxbA1hs) || (vFvBqccMc1G.HasValue && pc.TopStory == vFvBqccMc1G.Value)).ToList();
			}
			Brush fill4 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(30, 41, 59));
			Brush stroke5 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(226, 232, 240));
			new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 116, 139));
			foreach (HtPhysicalColumnDto item8 in list13)
			{
				double arg2 = item8.X + gridOffsetDxMeters2;
				double arg3 = item8.Y + gridOffsetDyMeters2;
				double num62 = func(arg2);
				double num63 = func2(arg3);
				double num64 = Math.Max(item8.Width, 0.2) * jMsBqZWlU6f * hxejgN6EXZv;
				double num65 = Math.Max(item8.Height, 0.2) * jMsBqZWlU6f * hxejgN6EXZv;
				System.Windows.Shapes.Rectangle rectangle2 = new System.Windows.Shapes.Rectangle
				{
					Width = num64,
					Height = num65,
					Fill = fill4,
					Stroke = stroke5,
					StrokeThickness = 1.4
				};
				if (!(Math.Abs(item8.RotationDeg) <= 0.001))
				{
					rectangle2.RenderTransform = new RotateTransform(0.0 - item8.RotationDeg, num64 / 2.0, num65 / 2.0);
				}
				Canvas.SetLeft(rectangle2, num62 - num64 / 2.0);
				Canvas.SetTop(rectangle2, num63 - num65 / 2.0);
				((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(rectangle2);
				if (!isPlanModeCombine && !string.IsNullOrEmpty(item8.Mark))
				{
					KgLjgVvDYWT(num62, num63 + Math.Max(num64, num65) * 0.5 + 4.0, item8.Mark, 8.5, System.Windows.Media.Color.FromRgb(241, 245, 249), bool_4: true);
				}
			}
		}
		if (!flag2 || list4.Count <= 0)
		{
			return;
		}
		BeamChainMatchRow selectedBeamChainMappingGroup2 = FbbjgjwtG2t.SelectedBeamChainMappingGroup;
		foreach (BeamChainMatchRow item9 in list4)
		{
			bool flag4 = selectedBeamChainMappingGroup2 != null && item9.ChainId == selectedBeamChainMappingGroup2.ChainId;
			if (item9.Spans == null || item9.Spans.Count <= 0)
			{
				if (!(Math.Abs(item9.X1) + Math.Abs(item9.X2) <= 0.001))
				{
					double double_10 = func(item9.X1);
					double double_11 = func2(item9.Y1);
					double double_12 = func(item9.X2);
					double double_13 = func2(item9.Y2);
					System.Windows.Media.Color color5 = ((!flag4) ? System.Windows.Media.Color.FromRgb(100, 116, 139) : System.Windows.Media.Color.FromRgb(16, 185, 129));
					N3GjqzAOuvt((Canvas)BeamPlanCanvas, double_10, double_11, double_12, double_13, new SolidColorBrush(color5), (!flag4) ? 2.0 : 4.0);
				}
			}
			else
			{
				for (int num66 = 0; num66 < item9.Spans.Count; num66++)
				{
					BeamSpanMatchRow beamSpanMatchRow2 = item9.Spans[num66];
					double num67 = func(beamSpanMatchRow2.X1);
					double num68 = func2(beamSpanMatchRow2.Y1);
					double num69 = func(beamSpanMatchRow2.X2);
					double num70 = func2(beamSpanMatchRow2.Y2);
					if (!flag4)
					{
						System.Windows.Media.Color color6 = (FbbjgjwtG2t.IsPlanModeCombine ? System.Windows.Media.Color.FromArgb(140, 100, 116, 139) : System.Windows.Media.Color.FromRgb(100, 116, 139));
						N3GjqzAOuvt((Canvas)BeamPlanCanvas, num67, num68, num69, num70, new SolidColorBrush(color6), 2.2);
						continue;
					}
					bool flag5;
					System.Windows.Media.Color color7;
					if (flag5 = FbbjgjwtG2t.SelectedBeamSpanMappingResult != null && FbbjgjwtG2t.SelectedBeamSpanMappingResult.ChainId == item9.ChainId && FbbjgjwtG2t.SelectedBeamSpanMappingResult.SpanIndex == num66)
					{
						color7 = System.Windows.Media.Color.FromRgb(56, 189, 248);
					}
					else
					{
						color7 = ((!(item9.MatchStatus == "MATCHED")) ? System.Windows.Media.Color.FromRgb(239, 68, 68) : System.Windows.Media.Color.FromRgb(16, 185, 129));
					}
					N3GjqzAOuvt((Canvas)BeamPlanCanvas, num67, num68, num69, num70, new SolidColorBrush(color7), (!flag5) ? 4.5 : 6.0);
					if (beamSpanMatchRow2.InnerFemDivisions != null && beamSpanMatchRow2.InnerFemDivisions.Count > 0)
					{
						foreach (double innerFemDivision in beamSpanMatchRow2.InnerFemDivisions)
						{
							double num71 = num67 + (num69 - num67) * innerFemDivision;
							double num72 = num68 + (num70 - num68) * innerFemDivision;
							System.Windows.Shapes.Ellipse element5 = new System.Windows.Shapes.Ellipse
							{
								Width = 6.0,
								Height = 6.0,
								Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 158, 11)),
								Stroke = Brushes.White,
								StrokeThickness = 1.0
							};
							Canvas.SetLeft(element5, num71 - 3.0);
							Canvas.SetTop(element5, num72 - 3.0);
							((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(element5);
						}
					}
					double double_14 = (num67 + num69) / 2.0;
					double num73 = (num68 + num70) / 2.0;
					string string_4 = $"{beamSpanMatchRow2.SpanDisplay}: L={beamSpanMatchRow2.SpanLengthM:F2}m";
					KgLjgVvDYWT(double_14, num73 - 14.0, string_4, 9.5, Colors.Yellow, bool_4: true);
				}
			}
			if (!flag4 || item9.Nodes == null || item9.Nodes.Count <= 0)
			{
				continue;
			}
			double num74 = item9.X2 - item9.X1;
			double num75 = item9.Y2 - item9.Y1;
			double num76 = Math.Sqrt(num74 * num74 + num75 * num75);
			foreach (BeamSupportNode node in item9.Nodes)
			{
				double arg4 = item9.X1;
				double arg5 = item9.Y1;
				if (!(num76 <= 0.001))
				{
					double num77 = Math.Max(0.0, Math.Min(1.0, node.PositionM / num76));
					arg4 = item9.X1 + num74 * num77;
					arg5 = item9.Y1 + num75 * num77;
				}
				double num78 = func(arg4);
				double num79 = func2(arg5);
				node.ScreenX = num78;
				node.ScreenY = num79;
				string string_5 = "G";
				Brush brush_ = new SolidColorBrush(System.Windows.Media.Color.FromRgb(220, 38, 38));
				Brush brush_2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(252, 165, 165));
				if (!(node.Role == "SECONDARY"))
				{
					if (node.Role == "CANTILEVER")
					{
						string_5 = "C";
						brush_ = new SolidColorBrush(System.Windows.Media.Color.FromRgb(124, 58, 237));
						brush_2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(221, 214, 254));
					}
				}
				else
				{
					string_5 = ((!(node.NodeType == "COLUMN") && !(node.NodeType == "PLANTING_COLUMN")) ? "P" : "T");
					brush_ = ((!(node.NodeType == "COLUMN") && !(node.NodeType == "PLANTING_COLUMN")) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(37, 99, 235)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(217, 119, 6)));
					brush_2 = ((node.NodeType == "COLUMN" || node.NodeType == "PLANTING_COLUMN") ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(253, 230, 138)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(147, 197, 253)));
				}
				X4bjgUU33Wl((Canvas)BeamPlanCanvas, new Point(num78, num79), string_5, brush_, brush_2);
			}
		}
	}

	private List<(string, System.Windows.Media.Color)> ATXjqEPfLF9(BeamBatchItem beamBatchItem_0, BeamBatchItem beamBatchItem_1, string string_0, System.Windows.Media.Color color_0, System.Windows.Media.Color color_1, string string_1 = null)
	{
		List<(string, System.Windows.Media.Color)> list = new List<(string, System.Windows.Media.Color)>();
		if (string_0 == "Mid")
		{
			if (FbbjgjwtG2t.ShowGroupName && !string.IsNullOrEmpty(beamBatchItem_0.GroupName))
			{
				list.Add(("[" + beamBatchItem_0.GroupName + "]", color_0));
			}
			if (FbbjgjwtG2t.ShowDetailName && !string.IsNullOrEmpty(beamBatchItem_0.GroupDetailName) && beamBatchItem_0.GroupDetailName != beamBatchItem_0.GroupName)
			{
				list.Add(("[" + beamBatchItem_0.GroupDetailName + "]", color_0));
			}
		}
		if (FbbjgjwtG2t.ShowBeamName && string_0 == "Mid")
		{
			string item = (string.IsNullOrEmpty(string_1) ? beamBatchItem_0.RevitBeamName : string_1);
			list.Add((item, color_0));
		}
		if (FbbjgjwtG2t.ShowSection && string_0 == "Mid")
		{
			list.Add(($"{beamBatchItem_0.b}x{beamBatchItem_0.h}", color_0));
		}
		if (FbbjgjwtG2t.ShowTopRebar && beamBatchItem_1 != null && !string.IsNullOrEmpty(beamBatchItem_1.RebarProvidedTop))
		{
			System.Windows.Media.Color item2 = ((!beamBatchItem_1.IsPassTop) ? color_1 : pcbjqorwlVQ(beamBatchItem_1.RebarProvidedTop));
			list.Add((beamBatchItem_1.RebarProvidedTop, item2));
			if (FbbjgjwtG2t.ShowRebarArea)
			{
				list.Add(($"As={beamBatchItem_1.AsRequiredTop:F2}/{beamBatchItem_1.AsProvidedTopArea:F2}", item2));
			}
		}
		if (FbbjgjwtG2t.ShowStirrup && beamBatchItem_1 != null && !string.IsNullOrEmpty(beamBatchItem_1.StirrupProvided))
		{
			string text = F1pjqdFVGZu(beamBatchItem_1.StirrupProvided);
			list.Add((text, (!beamBatchItem_1.IsPassShear) ? color_1 : tovjqkeRqOB(text)));
		}
		if (FbbjgjwtG2t.ShowCrackCheck && beamBatchItem_1 != null)
		{
			double crackWidthTop = beamBatchItem_1.CrackWidthTop;
			double crackWidthBot = beamBatchItem_1.CrackWidthBot;
			list.Add((crackWidthTop <= 0.0001) ? ("—", System.Windows.Media.Color.FromRgb(90, 105, 90)) : ($"{crackWidthTop:F3}" + ((!beamBatchItem_1.IsPassCrackTop) ? "✗" : ""), afVjqFGDNiw(crackWidthTop, beamBatchItem_1.IsPassCrackTop)));
			list.Add((crackWidthBot <= 0.0001) ? ("—", System.Windows.Media.Color.FromRgb(90, 105, 90)) : ($"{crackWidthBot:F3}" + ((!beamBatchItem_1.IsPassCrackBot) ? "✗" : ""), afVjqFGDNiw(crackWidthBot, beamBatchItem_1.IsPassCrackBot)));
		}
		if (FbbjgjwtG2t.ShowStirrupCheck && beamBatchItem_1 != null)
		{
			list.Add(((!beamBatchItem_1.IsPassShear) ? "Đai: ✗" : "Đai: ✓", (!beamBatchItem_1.IsPassShear) ? color_1 : color_0));
		}
		return list;
	}

	private List<(string, System.Windows.Media.Color)> jCRjq43qNbJ(BeamBatchItem beamBatchItem_0, string string_0, System.Windows.Media.Color color_0, System.Windows.Media.Color color_1)
	{
		List<(string, System.Windows.Media.Color)> list = new List<(string, System.Windows.Media.Color)>();
		if (FbbjgjwtG2t.ShowBotRebar && beamBatchItem_0 != null && !string.IsNullOrEmpty(beamBatchItem_0.RebarProvidedBot))
		{
			System.Windows.Media.Color item = ((!beamBatchItem_0.IsPassBot) ? color_1 : pcbjqorwlVQ(beamBatchItem_0.RebarProvidedBot));
			list.Add((beamBatchItem_0.RebarProvidedBot, item));
			if (FbbjgjwtG2t.ShowRebarArea)
			{
				list.Add(($"As={beamBatchItem_0.AsRequiredBot:F2}/{beamBatchItem_0.AsProvidedBotArea:F2}", item));
			}
		}
		return list;
	}

	private static System.Windows.Media.Color pcbjqorwlVQ(object object_2)
	{
		Match match = Regex.Match((string)(object_2 ?? ""), "d(\\d+)");
		if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
		{
			if (result > 12)
			{
				if (result <= 14)
				{
					return System.Windows.Media.Color.FromRgb(0, 220, 220);
				}
				if (result <= 16)
				{
					return System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, 130);
				}
				if (result <= 18)
				{
					return System.Windows.Media.Color.FromRgb(byte.MaxValue, 195, 60);
				}
				if (result <= 20)
				{
					return System.Windows.Media.Color.FromRgb(byte.MaxValue, 145, 30);
				}
				if (result <= 22)
				{
					return System.Windows.Media.Color.FromRgb(byte.MaxValue, 95, 10);
				}
				if (result > 25)
				{
					if (result > 28)
					{
						return System.Windows.Media.Color.FromRgb(200, 20, 20);
					}
					return System.Windows.Media.Color.FromRgb(240, 40, 40);
				}
				return System.Windows.Media.Color.FromRgb(byte.MaxValue, 60, 20);
			}
			return System.Windows.Media.Color.FromRgb(100, 180, byte.MaxValue);
		}
		return System.Windows.Media.Color.FromRgb(0, 229, byte.MaxValue);
	}

	private static System.Windows.Media.Color tovjqkeRqOB(object object_2)
	{
		Match match = Regex.Match((string)(object_2 ?? ""), "a(\\d+)");
		if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
		{
			return System.Windows.Media.Color.FromRgb(0, 229, byte.MaxValue);
		}
		if (result <= 60)
		{
			return System.Windows.Media.Color.FromRgb(240, 40, 40);
		}
		if (result > 80)
		{
			if (result > 100)
			{
				if (result <= 130)
				{
					return System.Windows.Media.Color.FromRgb(byte.MaxValue, 195, 60);
				}
				if (result > 160)
				{
					if (result > 200)
					{
						return System.Windows.Media.Color.FromRgb(100, 180, byte.MaxValue);
					}
					return System.Windows.Media.Color.FromRgb(0, 220, 220);
				}
				return System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, 130);
			}
			return System.Windows.Media.Color.FromRgb(byte.MaxValue, 145, 30);
		}
		return System.Windows.Media.Color.FromRgb(byte.MaxValue, 95, 10);
	}

	private static System.Windows.Media.Color JDIjqAWBTM9(double double_8, bool bool_4, bool bool_5)
	{
		if (!bool_4 || !bool_5)
		{
			return System.Windows.Media.Color.FromRgb(byte.MaxValue, 80, 80);
		}
		if (double_8 >= 0.15)
		{
			if (double_8 >= 0.25)
			{
				if (double_8 >= 0.3)
				{
					return System.Windows.Media.Color.FromRgb(byte.MaxValue, 130, 0);
				}
				return System.Windows.Media.Color.FromRgb(byte.MaxValue, 200, 0);
			}
			return System.Windows.Media.Color.FromRgb(160, 215, 50);
		}
		return System.Windows.Media.Color.FromRgb(80, 200, 80);
	}

	private static System.Windows.Media.Color afVjqFGDNiw(double double_8, bool bool_4)
	{
		if (!bool_4)
		{
			return System.Windows.Media.Color.FromRgb(byte.MaxValue, 80, 80);
		}
		if (!(double_8 < 0.15))
		{
			if (!(double_8 < 0.25))
			{
				if (double_8 >= 0.3)
				{
					return System.Windows.Media.Color.FromRgb(byte.MaxValue, 130, 0);
				}
				return System.Windows.Media.Color.FromRgb(byte.MaxValue, 200, 0);
			}
			return System.Windows.Media.Color.FromRgb(160, 215, 50);
		}
		return System.Windows.Media.Color.FromRgb(80, 200, 80);
	}

	private void LZAjqY3lvZY(double double_8, double double_9, List<(string, System.Windows.Media.Color)> list_0, double double_10, double double_11, bool bool_4, double double_12, double double_13)
	{
		if (list_0.Count != 0)
		{
			double num = double_10 * 1.3;
			for (int i = 0; i < list_0.Count; i++)
			{
				double num2 = (double)i * num;
				double double_14 = double_8 + double_12 * num2;
				double double_15 = double_9 + double_13 * num2;
				KgLjgVvDYWT(double_14, double_15, list_0[i].Item1, double_10, list_0[i].Item2, bool_4: false, double_11, bool_4);
			}
		}
	}

	private string F1pjqdFVGZu(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			Match match = Regex.Match(string_0, "[đd]?[aá]?i?\\s*d(\\d+)[aA](\\d+)\\s*\\((\\d+)\\s*(?:nh[aá]nh|legs?)\\)", RegexOptions.IgnoreCase);
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				string value2 = match.Groups[2].Value;
				string value3 = match.Groups[3].Value;
				return $"{value3}d{value}a{value2}";
			}
			return string_0;
		}
		return string_0;
	}

	private bool jxSjqp418Dp(int int_0, string string_0, int? nullable_0, string string_1)
	{
		if (!nullable_0.HasValue || int_0 != nullable_0.Value)
		{
			if (!string.IsNullOrEmpty(string_1) && !string.IsNullOrEmpty(string_0))
			{
				string text = string_0.Trim().Normalize(NormalizationForm.FormC);
				if (string.Equals(text, string_1, StringComparison.OrdinalIgnoreCase) || text.EndsWith(string_1, StringComparison.OrdinalIgnoreCase) || string_1.EndsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				string text2 = text.Replace(" ", "").Replace("_", "").ToLowerInvariant();
				string text3 = string_1.Replace(" ", "").Replace("_", "").ToLowerInvariant();
				if (text2 == text3 || text2.EndsWith(text3) || text3.EndsWith(text2))
				{
					return true;
				}
			}
			if (!string.IsNullOrEmpty(string_0) && FbbjgjwtG2t != null)
			{
				if (!string.IsNullOrEmpty(string_1) && FbbjgjwtG2t.oeHj5dgLJPh(string_0, string_1))
				{
					return true;
				}
				if (!string.IsNullOrEmpty(FbbjgjwtG2t.SelectedStory) && FbbjgjwtG2t.oeHj5dgLJPh(string_0, FbbjgjwtG2t.SelectedStory))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private List<double> dqfjqtk27xI(List<double> list_0, double double_8)
	{
		List<double> list = list_0.OrderBy((double v) => v).ToList();
		List<double> list2 = new List<double>();
		double? num = null;
		List<double> list3 = new List<double>();
		foreach (double item in list)
		{
			if (!num.HasValue || !(Math.Abs(item - num.Value) > double_8))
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

	private void N3GjqzAOuvt(Canvas canvas_0, double double_8, double double_9, double double_10, double double_11, Brush brush_0, double double_12)
	{
		canvas_0.Children.Add(new System.Windows.Shapes.Line
		{
			X1 = double_8,
			Y1 = double_9,
			X2 = double_10,
			Y2 = double_11,
			Stroke = brush_0,
			StrokeThickness = double_12
		});
	}

	private void KgLjgVvDYWT(double double_8, double double_9, string string_0, double double_10, System.Windows.Media.Color color_0, bool bool_4, double double_11 = 0.0, bool bool_5 = false)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = double_10,
			Foreground = new SolidColorBrush(color_0)
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double width = desiredSize.Width;
		desiredSize = textBlock.DesiredSize;
		double height = desiredSize.Height;
		double num3;
		double num4;
		if (Math.Abs(double_11) > 0.1)
		{
			double num = height;
			double num2 = width;
			if (!bool_4)
			{
				if (bool_5)
				{
					num3 = double_8 - num;
					num4 = double_9 - num2 / 2.0;
				}
				else
				{
					num3 = double_8;
					num4 = double_9 - num2 / 2.0;
				}
			}
			else
			{
				num3 = double_8 - num / 2.0;
				num4 = double_9 - num2 / 2.0;
			}
			textBlock.RenderTransform = new RotateTransform(double_11, width / 2.0, height / 2.0);
			num3 += (num - width) / 2.0;
			num4 += (num2 - height) / 2.0;
		}
		else if (bool_4)
		{
			num3 = double_8 - width / 2.0;
			num4 = double_9 - height / 2.0;
		}
		else if (bool_5)
		{
			num3 = double_8 - width / 2.0;
			num4 = double_9 - height;
		}
		else
		{
			num3 = double_8 - width / 2.0;
			num4 = double_9;
		}
		Canvas.SetLeft(textBlock, num3);
		Canvas.SetTop(textBlock, num4);
		sQXjgnpgagi(textBlock);
	}

	private void sQXjgnpgagi(UIElement uielement_0)
	{
		((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(uielement_0);
	}

	private static double PhNjgs156VZ(double double_8, double double_9, double double_10, double double_11, double double_12, double double_13)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return AXtjgHd58sb(new Point(double_8, double_9), new Point(double_10, double_11), new Point(double_12, double_13));
	}

	private static double AXtjgHd58sb(Point point_2, Point point_3, Point point_4)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		double num = point_4.X - point_3.X;
		double num2 = point_4.Y - point_3.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 0.0001)
		{
			double num4 = Math.Max(0.0, Math.Min(1.0, ((point_2.X - point_3.X) * num + (point_2.Y - point_3.Y) * num2) / num3));
			Point val = new Point(point_3.X + num4 * num, point_3.Y + num4 * num2);
			return Math.Sqrt(Math.Pow(point_2.X - val.X, 2.0) + Math.Pow(point_2.Y - val.Y, 2.0));
		}
		return Math.Sqrt(Math.Pow(point_2.X - point_3.X, 2.0) + Math.Pow(point_2.Y - point_3.Y, 2.0));
	}

	private void X4bjgUU33Wl(Canvas canvas_0, Point point_2, string string_0, Brush brush_0, Brush brush_1)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		double num = 7.0;
		Polygon element = new Polygon
		{
			Fill = brush_0,
			Stroke = brush_1,
			StrokeThickness = 1.5,
			Points = new PointCollection
			{
				new Point(point_2.X, point_2.Y - num),
				new Point(point_2.X + num, point_2.Y),
				new Point(point_2.X, point_2.Y + num),
				new Point(point_2.X - num, point_2.Y)
			},
			Cursor = Cursors.Hand,
			ToolTip = "Click để đảo vai trò (Gối đỡ / Dầm phụ / Cột cấy)"
		};
		canvas_0.Children.Add(element);
		TextBlock textBlock = new TextBlock
		{
			Text = string_0,
			FontSize = 8.5,
			FontWeight = FontWeights.Bold,
			Foreground = Brushes.White,
			IsHitTestVisible = false
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double x = point_2.X;
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, x - desiredSize.Width / 2.0);
		double y = point_2.Y;
		desiredSize = textBlock.DesiredSize;
		Canvas.SetTop(textBlock, y - desiredSize.Height / 2.0);
		canvas_0.Children.Add(textBlock);
	}

	private void jDUjgLgSw7N()
	{
		//IL_188c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1891: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e93: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ebd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e55: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f44: Unknown result type (might be due to invalid IL or missing references)
		//IL_19bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_19bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b43: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1de6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d71: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_23b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_23d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1942: Unknown result type (might be due to invalid IL or missing references)
		//IL_1947: Unknown result type (might be due to invalid IL or missing references)
		//IL_196c: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_198e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1990: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cab: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ccf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_093d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_2020: Unknown result type (might be due to invalid IL or missing references)
		//IL_202f: Unknown result type (might be due to invalid IL or missing references)
		//IL_203e: Unknown result type (might be due to invalid IL or missing references)
		//IL_204d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fff: Unknown result type (might be due to invalid IL or missing references)
		if (BeamPlanCanvas == null || FbbjgjwtG2t == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)BeamPlanCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)BeamPlanCanvas).ActualHeight;
		if (actualWidth <= 10.0 || !(actualHeight > 10.0))
		{
			return;
		}
		string text = FbbjgjwtG2t.SelectedElevationAxis ?? "(Dầm đang chọn)";
		bool showRevitIn3D = FbbjgjwtG2t.ShowRevitIn3D;
		bool showEtabsIn3D = FbbjgjwtG2t.ShowEtabsIn3D;
		bool showColumnsIn3D = FbbjgjwtG2t.ShowColumnsIn3D;
		bool showJointNodes = FbbjgjwtG2t.ShowJointNodes;
		string selectedStory = FbbjgjwtG2t.SelectedStory;
		bool flag = !string.IsNullOrEmpty(selectedStory) && selectedStory != "Tất cả";
		string GZHBqICe3SW = selectedStory?.Trim().Normalize(NormalizationForm.FormC);
		Point lrGBq0O4erS = new Point(0.0, 0.0);
		Vector BPxBq24Adeb = new Vector(1.0, 0.0);
		bool bepBqrc1sXS = false;
		bool IGDBqXpDnGY = false;
		double num = 0.85;
		switch (text)
		{
		case "(Dầm đang chọn)":
			if (FbbjgjwtG2t.SelectedBeamChainMappingGroup == null || FbbjgjwtG2t.SelectedBeamChainMappingGroup.Spans == null || FbbjgjwtG2t.SelectedBeamChainMappingGroup.Spans.Count <= 0)
			{
				if (FbbjgjwtG2t.BatchItems == null || !FbbjgjwtG2t.BatchItems.Any((BeamBatchItem beamBatchItem3) => beamBatchItem3.IsSelected))
				{
					if (FbbjgjwtG2t.BatchItems != null && FbbjgjwtG2t.BatchItems.Count > 0)
					{
						BeamBatchItem beamBatchItem = FbbjgjwtG2t.BatchItems[0];
						lrGBq0O4erS = new Point(beamBatchItem.X1, beamBatchItem.Y1);
						Vector val3 = new Vector(beamBatchItem.X2 - beamBatchItem.X1, beamBatchItem.Y2 - beamBatchItem.Y1);
						if (val3.Length > 0.001)
						{
							val3.Normalize();
							BPxBq24Adeb = val3;
						}
					}
				}
				else
				{
					BeamBatchItem beamBatchItem2 = FbbjgjwtG2t.BatchItems.First((BeamBatchItem beamBatchItem3) => beamBatchItem3.IsSelected);
					lrGBq0O4erS = new Point(beamBatchItem2.X1, beamBatchItem2.Y1);
					Vector val4 = new Vector(beamBatchItem2.X2 - beamBatchItem2.X1, beamBatchItem2.Y2 - beamBatchItem2.Y1);
					if (val4.Length > 0.001)
					{
						val4.Normalize();
						BPxBq24Adeb = val4;
					}
				}
			}
			else
			{
				BeamSpanMatchRow beamSpanMatchRow2 = FbbjgjwtG2t.SelectedBeamChainMappingGroup.Spans[0];
				BeamSpanMatchRow beamSpanMatchRow3 = FbbjgjwtG2t.SelectedBeamChainMappingGroup.Spans.Last();
				lrGBq0O4erS = new Point(beamSpanMatchRow2.X1, beamSpanMatchRow2.Y1);
				Vector val5 = new Vector(beamSpanMatchRow3.X2 - beamSpanMatchRow2.X1, beamSpanMatchRow3.Y2 - beamSpanMatchRow2.Y1);
				if (val5.Length > 0.001)
				{
					val5.Normalize();
					BPxBq24Adeb = val5;
				}
			}
			break;
		case "(Tất cả - X-Z)":
			bepBqrc1sXS = true;
			lrGBq0O4erS = new Point(0.0, 0.0);
			BPxBq24Adeb = new Vector(1.0, 0.0);
			break;
		default:
		{
			string FJjBqkX9Nc6 = (text.StartsWith("Trục ") ? text.Substring(5).Trim() : text.Replace("Khung ", "").Trim());
			bool flag2 = false;
			if (FbbjgjwtG2t.RevitDoc != null)
			{
				try
				{
					Autodesk.Revit.DB.Grid grid = (from Autodesk.Revit.DB.Grid g in new FilteredElementCollector(FbbjgjwtG2t.RevitDoc).OfClass(typeof(Autodesk.Revit.DB.Grid))
						where g.Curve is Autodesk.Revit.DB.Line
						select g).ToList().FirstOrDefault((Autodesk.Revit.DB.Grid g) => string.Equals(g.Name.Trim(), FJjBqkX9Nc6, StringComparison.OrdinalIgnoreCase));
					if (grid != null && grid.Curve is Autodesk.Revit.DB.Line line)
					{
						XYZ endPoint = line.GetEndPoint(0);
						XYZ endPoint2 = line.GetEndPoint(1);
						lrGBq0O4erS = new Point(endPoint.X * 0.3048, endPoint.Y * 0.3048);
						Vector val = new Vector((endPoint2.X - endPoint.X) * 0.3048, (endPoint2.Y - endPoint.Y) * 0.3048);
						if (!(val.Length <= 0.001))
						{
							val.Normalize();
							BPxBq24Adeb = val;
						}
						flag2 = true;
					}
				}
				catch
				{
				}
			}
			if (!flag2 && FbbjgjwtG2t.GridXNames != null && FbbjgjwtG2t.GridXs != null)
			{
				int num2 = FbbjgjwtG2t.GridXNames.FindIndex((string text3) => string.Equals(text3.Trim(), FJjBqkX9Nc6, StringComparison.OrdinalIgnoreCase));
				if (num2 >= 0 && num2 < FbbjgjwtG2t.GridXs.Count)
				{
					lrGBq0O4erS = new Point(FbbjgjwtG2t.GridXs[num2], 0.0);
					BPxBq24Adeb = new Vector(0.0, 1.0);
					flag2 = true;
				}
			}
			if (!flag2 && FbbjgjwtG2t.GridYNames != null && FbbjgjwtG2t.GridYs != null)
			{
				int num3 = FbbjgjwtG2t.GridYNames.FindIndex((string text3) => string.Equals(text3.Trim(), FJjBqkX9Nc6, StringComparison.OrdinalIgnoreCase));
				if (num3 >= 0 && num3 < FbbjgjwtG2t.GridYs.Count)
				{
					lrGBq0O4erS = new Point(0.0, FbbjgjwtG2t.GridYs[num3]);
					BPxBq24Adeb = new Vector(1.0, 0.0);
					flag2 = true;
				}
			}
			if (flag2 || FbbjgjwtG2t.BeamChainMappingGroups == null)
			{
				break;
			}
			BeamChainMatchRow beamChainMatchRow2 = FbbjgjwtG2t.BeamChainMappingGroups.FirstOrDefault((BeamChainMatchRow g) => string.Equals(g.ChainName.Trim(), FJjBqkX9Nc6, StringComparison.OrdinalIgnoreCase));
			if (beamChainMatchRow2 != null)
			{
				lrGBq0O4erS = new Point(beamChainMatchRow2.X1, beamChainMatchRow2.Y1);
				Vector val2 = new Vector(beamChainMatchRow2.X2 - beamChainMatchRow2.X1, beamChainMatchRow2.Y2 - beamChainMatchRow2.Y1);
				if (val2.Length > 0.001)
				{
					val2.Normalize();
					BPxBq24Adeb = val2;
				}
				flag2 = true;
			}
			break;
		}
		case "(Tất cả - Y-Z)":
			IGDBqXpDnGY = true;
			lrGBq0O4erS = new Point(0.0, 0.0);
			BPxBq24Adeb = new Vector(0.0, 1.0);
			break;
		}
		Vector W4FBqfb3hQA = new Vector(0.0 - BPxBq24Adeb.Y, BPxBq24Adeb.X);
		Func<double, double, double> func = (double num38, double num39) =>
		{
			if (bepBqrc1sXS)
			{
				return num38;
			}
			return (!IGDBqXpDnGY) ? ((num38 - lrGBq0O4erS.X) * BPxBq24Adeb.X + (num39 - lrGBq0O4erS.Y) * BPxBq24Adeb.Y) : num39;
		};
		Func<double, double, double> func2 = (double num38, double num39) => (bepBqrc1sXS | IGDBqXpDnGY) ? 0.0 : Math.Abs((num38 - lrGBq0O4erS.X) * W4FBqfb3hQA.X + (num39 - lrGBq0O4erS.Y) * W4FBqfb3hQA.Y);
		List<BeamBatchItem> list = new List<BeamBatchItem>();
		if (showEtabsIn3D && FbbjgjwtG2t.BatchItems != null)
		{
			foreach (BeamBatchItem batchItem in FbbjgjwtG2t.BatchItems)
			{
				if (flag && !string.Equals(batchItem.StoryName?.Trim().Normalize(NormalizationForm.FormC), GZHBqICe3SW, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				if (!bepBqrc1sXS && !IGDBqXpDnGY)
				{
					double arg = (batchItem.X1 + batchItem.X2) / 2.0;
					double arg2 = (batchItem.Y1 + batchItem.Y2) / 2.0;
					if (func2(arg, arg2) > num)
					{
						continue;
					}
					Vector val6 = new Vector(batchItem.X2 - batchItem.X1, batchItem.Y2 - batchItem.Y1);
					if (val6.Length > 0.001)
					{
						val6.Normalize();
						if (Math.Abs(val6.X * BPxBq24Adeb.X + val6.Y * BPxBq24Adeb.Y) < 0.65)
						{
							continue;
						}
					}
				}
				list.Add(batchItem);
			}
		}
		List<HtPhysicalBeamDto> list2 = new List<HtPhysicalBeamDto>();
		if (showRevitIn3D && FbbjgjwtG2t.BridgeEngine?.PhysicalBeams != null)
		{
			string text2 = null;
			if (flag && FbbjgjwtG2t.StoryMappings != null)
			{
				StoryMapItem storyMapItem = FbbjgjwtG2t.StoryMappings.FirstOrDefault((StoryMapItem storyMapItem2) => string.Equals(storyMapItem2.EtabsStory?.Trim().Normalize(NormalizationForm.FormC), GZHBqICe3SW, StringComparison.OrdinalIgnoreCase));
				if (storyMapItem != null)
				{
					text2 = storyMapItem.RevitLevelName?.Trim().Normalize(NormalizationForm.FormC);
				}
			}
			foreach (HtPhysicalBeamDto physicalBeam in FbbjgjwtG2t.BridgeEngine.PhysicalBeams)
			{
				if (flag)
				{
					string a = physicalBeam.LevelName?.Trim().Normalize(NormalizationForm.FormC);
					if ((text2 == null || !string.Equals(a, text2, StringComparison.OrdinalIgnoreCase)) && !string.Equals(a, GZHBqICe3SW, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
				}
				if (!bepBqrc1sXS && !IGDBqXpDnGY)
				{
					double arg3 = (physicalBeam.X1 + physicalBeam.X2) / 2.0;
					double arg4 = (physicalBeam.Y1 + physicalBeam.Y2) / 2.0;
					if (func2(arg3, arg4) > num)
					{
						continue;
					}
					Vector val7 = new Vector(physicalBeam.X2 - physicalBeam.X1, physicalBeam.Y2 - physicalBeam.Y1);
					if (val7.Length > 0.001)
					{
						val7.Normalize();
						if (Math.Abs(val7.X * BPxBq24Adeb.X + val7.Y * BPxBq24Adeb.Y) < 0.65)
						{
							continue;
						}
					}
				}
				list2.Add(physicalBeam);
			}
		}
		List<HtPhysicalColumnDto> list3 = new List<HtPhysicalColumnDto>();
		if (showColumnsIn3D && FbbjgjwtG2t.BridgeEngine?.PhysicalColumns != null)
		{
			foreach (HtPhysicalColumnDto physicalColumn in FbbjgjwtG2t.BridgeEngine.PhysicalColumns)
			{
				if (bepBqrc1sXS || IGDBqXpDnGY || !(func2(physicalColumn.X, physicalColumn.Y) > num))
				{
					list3.Add(physicalColumn);
				}
			}
		}
		List<PlanColumnItem> list4 = new List<PlanColumnItem>();
		if (showColumnsIn3D && FbbjgjwtG2t.ColumnPlanItems != null)
		{
			foreach (PlanColumnItem columnPlanItem in FbbjgjwtG2t.ColumnPlanItems)
			{
				if (bepBqrc1sXS || IGDBqXpDnGY || !(func2(columnPlanItem.X, columnPlanItem.Y) > num))
				{
					list4.Add(columnPlanItem);
				}
			}
		}
		Size desiredSize;
		if (list.Count != 0 || list2.Count != 0 || list3.Count != 0 || list4.Count != 0)
		{
			double f3eBqye7gdb = double.MaxValue;
			double r2qBqSHsJPw = double.MinValue;
			double wqvBqWZcIsw = double.MaxValue;
			double rb6Bq8tgw0q = double.MinValue;
			Action<double, double> action = (double h, double z) =>
			{
				f3eBqye7gdb = Math.Min(f3eBqye7gdb, h);
				r2qBqSHsJPw = Math.Max(r2qBqSHsJPw, h);
				wqvBqWZcIsw = Math.Min(wqvBqWZcIsw, z);
				rb6Bq8tgw0q = Math.Max(rb6Bq8tgw0q, z);
			};
			foreach (BeamBatchItem item in list)
			{
				action(func(item.X1, item.Y1), item.Z1);
				action(func(item.X2, item.Y2), item.Z2);
			}
			foreach (HtPhysicalBeamDto item2 in list2)
			{
				action(func(item2.X1, item2.Y1), item2.Z1);
				action(func(item2.X2, item2.Y2), item2.Z2);
			}
			foreach (HtPhysicalColumnDto item3 in list3)
			{
				double num4 = func(item3.X, item3.Y);
				action(num4 - 0.5, item3.ZMin);
				action(num4 + 0.5, item3.ZMax);
			}
			foreach (PlanColumnItem item4 in list4)
			{
				double num5 = func(item4.X, item4.Y);
				action(num5 - 0.5, item4.ZMin);
				action(num5 + 0.5, item4.ZMax);
			}
			if (FbbjgjwtG2t.BridgeEngine?.Levels != null)
			{
				foreach (HtLevel level in FbbjgjwtG2t.BridgeEngine.Levels)
				{
					wqvBqWZcIsw = Math.Min(wqvBqWZcIsw, level.Elevation);
					rb6Bq8tgw0q = Math.Max(rb6Bq8tgw0q, level.Elevation);
				}
			}
			if (!(f3eBqye7gdb <= r2qBqSHsJPw))
			{
				f3eBqye7gdb = 0.0;
				r2qBqSHsJPw = 10.0;
			}
			if (!(wqvBqWZcIsw <= rb6Bq8tgw0q))
			{
				wqvBqWZcIsw = 0.0;
				rb6Bq8tgw0q = 10.0;
			}
			if (!(Math.Abs(r2qBqSHsJPw - f3eBqye7gdb) >= 0.1))
			{
				r2qBqSHsJPw = f3eBqye7gdb + 6.0;
			}
			if (!(Math.Abs(rb6Bq8tgw0q - wqvBqWZcIsw) >= 0.1))
			{
				rb6Bq8tgw0q = wqvBqWZcIsw + 3.5;
			}
			double num6 = 90.0;
			double num7 = 90.0;
			double num8 = 60.0;
			double num9 = 60.0;
			double num10 = Math.Max(10.0, actualWidth - num6 - num7);
			double num11 = Math.Max(10.0, actualHeight - num8 - num9);
			double num12 = (r2qBqSHsJPw - f3eBqye7gdb) * 1.08;
			double num13 = Math.Min(val2: num11 / ((rb6Bq8tgw0q - wqvBqWZcIsw) * 1.15), val1: num10 / num12);
			double oDDBq1G4xNs = num13 * hxejgN6EXZv;
			double w6EBquYdGsw = (f3eBqye7gdb + r2qBqSHsJPw) / 2.0;
			double DneBqOD6U4A = (wqvBqWZcIsw + rb6Bq8tgw0q) / 2.0;
			double eqIBq57ocHa = actualWidth / 2.0 + PKIjgZfvVaP;
			double PjxBq7QXall = actualHeight / 2.0 + bBpjgPNHvkf;
			Func<double, double> func3 = (double h) => eqIBq57ocHa + (h - w6EBquYdGsw) * oDDBq1G4xNs;
			Func<double, double> func4 = (double z) => PjxBq7QXall - (z - DneBqOD6U4A) * oDDBq1G4xNs;
			double num14 = Math.Max(10.0, func3(f3eBqye7gdb) - 50.0);
			double x = Math.Min(actualWidth - 10.0, func3(r2qBqSHsJPw) + 50.0);
			if (FbbjgjwtG2t.BridgeEngine?.Levels != null)
			{
				foreach (HtLevel level2 in FbbjgjwtG2t.BridgeEngine.Levels)
				{
					double num15 = func4(level2.Elevation);
					if (!(num15 < -50.0) && !(num15 > actualHeight + 50.0))
					{
						System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
						{
							X1 = num14,
							Y1 = num15,
							X2 = x,
							Y2 = num15,
							Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(85, 56, 189, 248)),
							StrokeThickness = 1.0,
							StrokeDashArray = new DoubleCollection { 4.0, 3.0 }
						};
						((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(element);
						TextBlock textBlock = new TextBlock
						{
							Text = $"{level2.Name} (+{level2.Elevation:0.00}m)",
							FontSize = 10.0,
							Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248)),
							FontWeight = FontWeights.SemiBold
						};
						textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
						desiredSize = textBlock.DesiredSize;
						Canvas.SetLeft(textBlock, Math.Max(5.0, num14 - desiredSize.Width - 6.0));
						desiredSize = textBlock.DesiredSize;
						Canvas.SetTop(textBlock, num15 - desiredSize.Height / 2.0);
						((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(textBlock);
					}
				}
			}
			if (showColumnsIn3D)
			{
				foreach (HtPhysicalColumnDto item5 in list3)
				{
					double num16 = func(item5.X, item5.Y);
					double num17 = ((item5.Width <= 0.0) ? 0.35 : item5.Width);
					double num18 = num17 / 2.0;
					double num19 = func3(num16 - num18);
					double num20 = func3(num16 + num18);
					double num21 = func4(item5.ZMax);
					double num22 = func4(item5.ZMin);
					Polygon element2 = new Polygon
					{
						Points = new PointCollection
						{
							new Point(num19, num21),
							new Point(num20, num21),
							new Point(num20, num22),
							new Point(num19, num22)
						},
						Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, 2, 132, 199)),
						Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(2, 132, 199)),
						StrokeThickness = 1.5,
						ToolTip = $"Cột Revit: {item5.Mark} ({num17 * 1000.0:0}x{item5.Height * 1000.0:0}mm)\n{item5.LevelName}: Z={item5.ZMin:0.00}m -> {item5.ZMax:0.00}m"
					};
					((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(element2);
				}
				foreach (PlanColumnItem item6 in list4)
				{
					double arg5 = func(item6.X, item6.Y);
					double num23 = func3(arg5);
					double y = func4(item6.ZMax);
					double y2 = func4(item6.ZMin);
					System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
					{
						X1 = num23,
						Y1 = y,
						X2 = num23,
						Y2 = y2,
						Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 100, 116, 139)),
						StrokeThickness = 2.0,
						ToolTip = $"Cột ETABS: {item6.SectionName}\nZ={item6.ZMin:0.00}m -> {item6.ZMax:0.00}m"
					};
					((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(element3);
				}
			}
			if (showRevitIn3D)
			{
				foreach (HtPhysicalBeamDto item7 in list2)
				{
					double val8 = func(item7.X1, item7.Y1);
					double val9 = func(item7.X2, item7.Y2);
					double arg6 = Math.Min(val8, val9);
					double arg7 = Math.Max(val8, val9);
					double num24 = Math.Max(item7.Z1, item7.Z2);
					double num25 = ((item7.Height <= 0.0) ? 0.4 : item7.Height);
					double num26 = num24 - num25;
					double num27 = func3(arg6);
					double num28 = func3(arg7);
					double num29 = func4(num24);
					double num30 = func4(num26);
					Polygon element4 = new Polygon
					{
						Points = new PointCollection
						{
							new Point(num27, num29),
							new Point(num28, num29),
							new Point(num28, num30),
							new Point(num27, num30)
						},
						Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(45, 0, 229, byte.MaxValue)),
						Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 229, byte.MaxValue)),
						StrokeThickness = 1.5,
						ToolTip = $"Dầm Revit: {item7.Mark} ({item7.Width * 1000.0:0}x{item7.Height * 1000.0:0}mm)\n{item7.LevelName}: Đỉnh Z={num24:0.00}m, Đáy Z={num26:0.00}m"
					};
					((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(element4);
					string value = (string.IsNullOrEmpty(item7.Mark) ? item7.SectionName : item7.Mark);
					if (!string.IsNullOrEmpty(value))
					{
						TextBlock textBlock2 = new TextBlock
						{
							Text = $"{value} ({item7.Width * 1000.0:0}x{item7.Height * 1000.0:0})",
							FontSize = 9.0,
							Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 229, byte.MaxValue)),
							FontWeight = FontWeights.SemiBold
						};
						textBlock2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
						double num31 = (num27 + num28) / 2.0;
						desiredSize = textBlock2.DesiredSize;
						Canvas.SetLeft(textBlock2, num31 - desiredSize.Width / 2.0);
						Canvas.SetTop(textBlock2, num30 + 3.0);
						((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(textBlock2);
					}
				}
			}
			if (showEtabsIn3D)
			{
				foreach (BeamBatchItem item8 in list)
				{
					double arg8 = func(item8.X1, item8.Y1);
					double arg9 = func(item8.X2, item8.Y2);
					double num32 = func3(arg8);
					double num33 = func4(item8.Z1);
					double num34 = func3(arg9);
					double num35 = func4(item8.Z2);
					bool isSelected = item8.IsSelected;
					System.Windows.Shapes.Line element5 = new System.Windows.Shapes.Line
					{
						X1 = num32,
						Y1 = num33,
						X2 = num34,
						Y2 = num35,
						Stroke = (isSelected ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(251, 191, 36)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 145, 0))),
						StrokeThickness = (isSelected ? 4.0 : 2.5),
						ToolTip = $"ETABS: {item8.EtabsName} ({item8.b}x{item8.h}mm)\n{item8.StoryName}: Z1={item8.Z1:0.00}m, Z2={item8.Z2:0.00}m"
					};
					((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(element5);
					TextBlock textBlock3 = new TextBlock
					{
						Text = (item8.EtabsName ?? ""),
						FontSize = 9.5,
						Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 145, 0)),
						FontWeight = FontWeights.Bold
					};
					textBlock3.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
					double num36 = (num32 + num34) / 2.0;
					desiredSize = textBlock3.DesiredSize;
					Canvas.SetLeft(textBlock3, num36 - desiredSize.Width / 2.0);
					double num37 = (num33 + num35) / 2.0;
					desiredSize = textBlock3.DesiredSize;
					Canvas.SetTop(textBlock3, num37 - desiredSize.Height - 3.0);
					((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(textBlock3);
				}
			}
			if (showJointNodes)
			{
				foreach (BeamBatchItem item9 in list)
				{
					double arg10 = func3(func(item9.X1, item9.Y1));
					double arg11 = func4(item9.Z1);
					double arg12 = func3(func(item9.X2, item9.Y2));
					double arg13 = func4(item9.Z2);
					Action<double, double, string> action2 = (double num38, double num39, string tip) =>
					{
						System.Windows.Shapes.Ellipse element6 = new System.Windows.Shapes.Ellipse
						{
							Width = 7.0,
							Height = 7.0,
							Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 145, 0)),
							Stroke = Brushes.White,
							StrokeThickness = 1.5,
							ToolTip = tip
						};
						Canvas.SetLeft(element6, num38 - 3.5);
						Canvas.SetTop(element6, num39 - 3.5);
						((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(element6);
					};
					action2(arg10, arg11, $"Nút N1 ({item9.EtabsName}) - Z={item9.Z1:0.00}m");
					action2(arg12, arg13, $"Nút N2 ({item9.EtabsName}) - Z={item9.Z2:0.00}m");
				}
				if (showColumnsIn3D)
				{
					foreach (PlanColumnItem item10 in list4)
					{
						double arg14 = func3(func(item10.X, item10.Y));
						double arg15 = func4(item10.ZMax);
						double arg16 = func4(item10.ZMin);
						Action<double, double, string> action3 = (double num38, double num39, string tip) =>
						{
							System.Windows.Shapes.Ellipse element6 = new System.Windows.Shapes.Ellipse
							{
								Width = 6.0,
								Height = 6.0,
								Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(251, 191, 36)),
								Stroke = Brushes.White,
								StrokeThickness = 1.2,
								ToolTip = tip
							};
							Canvas.SetLeft(element6, num38 - 3.0);
							Canvas.SetTop(element6, num39 - 3.0);
							((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(element6);
						};
						action3(arg14, arg15, $"Đỉnh Cột ETABS - Z={item10.ZMax:0.00}m");
						action3(arg14, arg16, $"Chân Cột ETABS - Z={item10.ZMin:0.00}m");
					}
				}
			}
			Border border = new Border
			{
				Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(190, 15, 23, 42)),
				BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(120, 51, 65, 85)),
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(4.0),
				Padding = new Thickness(8.0, 4.0, 8.0, 4.0)
			};
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal
			};
			stackPanel.Children.Add(new TextBlock
			{
				Text = "Mặt Đứng: " + text + "  ",
				Foreground = Brushes.White,
				FontWeight = FontWeights.Bold,
				FontSize = 11.0
			});
			stackPanel.Children.Add(new TextBlock
			{
				Text = $"Revit: {list2.Count} dầm, {list3.Count} cột  ",
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 229, byte.MaxValue)),
				FontSize = 11.0
			});
			stackPanel.Children.Add(new TextBlock
			{
				Text = $"ETABS: {list.Count} dầm, {list4.Count} cột",
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 145, 0)),
				FontSize = 11.0
			});
			border.Child = stackPanel;
			Canvas.SetLeft(border, 12.0);
			Canvas.SetTop(border, 12.0);
			((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(border);
		}
		else
		{
			TextBlock textBlock4 = new TextBlock
			{
				Text = "Khong co cau kien nao tren " + text + ".\nHay chon truc khac hoac bam 'Quet Revit'.",
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)),
				FontSize = 13.0,
				TextAlignment = TextAlignment.Center
			};
			textBlock4.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			desiredSize = textBlock4.DesiredSize;
			Canvas.SetLeft(textBlock4, (actualWidth - desiredSize.Width) / 2.0);
			desiredSize = textBlock4.DesiredSize;
			Canvas.SetTop(textBlock4, (actualHeight - desiredSize.Height) / 2.0);
			((System.Windows.Controls.Panel)BeamPlanCanvas).Children.Add(textBlock4);
		}
	}


	[CompilerGenerated]
	private void RPdjgCtq4Mt(object? sender, EventArgs e)
	{
		nqwjqKSVmkx();
	}

	[CompilerGenerated]
	private void ku2jgivNF7O(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ShowBeamName" || e.PropertyName == "ShowSection" || e.PropertyName == "ShowTopRebar" || e.PropertyName == "ShowBotRebar" || e.PropertyName == "ShowStirrup" || e.PropertyName == "ShowGroupName" || e.PropertyName == "ShowDetailName" || e.PropertyName == "ShowCrackCheck" || e.PropertyName == "ShowStirrupCheck" || e.PropertyName == "ShowSlab" || e.PropertyName == "ShowRebarArea" || e.PropertyName == "TextOffsetTop" || e.PropertyName == "TextOffsetBot" || e.PropertyName == "PlanFontSize" || e.PropertyName == "PlanStory" || e.PropertyName == "SelectedStory" || e.PropertyName == "MapMethodIndex" || e.PropertyName == "SelectedPlanBeam" || e.PropertyName == "PlanViewMode" || e.PropertyName == "IsPlanModeEtabs" || e.PropertyName == "IsPlanModeRevit" || e.PropertyName == "IsPlanModeCombine" || e.PropertyName == "DisplayViewMode" || e.PropertyName == "IsViewModePlan" || e.PropertyName == "IsViewModeElevation" || e.PropertyName == "ElevationDirection" || e.PropertyName == "IsElevationDirectionX" || e.PropertyName == "IsElevationDirectionY" || e.PropertyName == "SelectedElevationAxis" || e.PropertyName == "ShowJointNodes" || e.PropertyName == "ShowRevitIn3D" || e.PropertyName == "ShowEtabsIn3D" || e.PropertyName == "ShowColumnsIn3D" || e.PropertyName == "SelectedBeamChainMappingGroup" || e.PropertyName == "SelectedBeamSpanMappingResult")
		{
			nqwjqKSVmkx();
		}
		if (e.PropertyName == "PlanBeams")
		{
			nqwjqKSVmkx();
		}
		if (e.PropertyName == "IsBottomDrawerExpanded")
		{
			M5LjqfjM7lJ(FbbjgjwtG2t.IsBottomDrawerExpanded);
		}
	}

	[CompilerGenerated]
	private void yCUjge6C2QL(object? sender, NotifyCollectionChangedEventArgs e)
	{
		nqwjqKSVmkx();
	}

	[CompilerGenerated]
	private void RdgjglKhfoR(object? sender, NotifyCollectionChangedEventArgs e)
	{
		nqwjqKSVmkx();
	}

	[CompilerGenerated]
	private void EC5jgMPv0lo()
	{
		jE7jqrhKsNN();
	}

	[CompilerGenerated]
	private void Flnjg9UwcHn(object? sender, EventArgs e)
	{
		vdnjgBYssIG = null;
		jE7jqrhKsNN();
	}

	[CompilerGenerated]
	private void TRujgxQgRED(object sender, RoutedEventArgs e)
	{
		if (FbbjgjwtG2t.PushMappedRebarToRevitCommand.CanExecute(null))
		{
			FbbjgjwtG2t.PushMappedRebarToRevitCommand.Execute(null);
		}
	}

	[CompilerGenerated]
	private void TeNjgmlNer4(object sender, RoutedEventArgs e)
	{
		if (FbbjgjwtG2t.ScanRevitBeamSpansCommand.CanExecute(null))
		{
			FbbjgjwtG2t.ScanRevitBeamSpansCommand.Execute(null);
		}
	}

	internal static bool E9Bb9f6ux75h2Bdo2QfF()
	{
		return ItGNjM6u9v9GGMSEC0e5 == null;
	}
}
