using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Drawing;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.UI;
using HtStructural.Addin.Features.Modeling.Truss.Handlers;
using HtStructural.Addin.Features.Modeling.Truss.Models;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;
using HtStructural.Addin.Unsorted;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public partial class TrussDesignerWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private readonly UIApplication BSBlUyMCKHu;

	private readonly Document KZdlUSd5U4H;

	private readonly TrussDesignerViewModel sQ9lUWb9qBN;

	private Point bNMlU85K1aC;

	private bool XTplU5bR2bE;

	private int O5UlUupIerG = -1;

	private int u4OlU1pWAg4;

	private int AHUlU7Gj9uI = -1;

	private TrussActionHandler dHOlUO2jT9K;

	private ExternalEvent q2glUq9Ile4;

	private bool It2lUgBbdln;

	private bool wKUlUav510y;

	private bool RqflUKeoXD0;

	private string f0jlUE6ghjv = string.Empty;

	private GcDraftingExportHandler? MJKlU4HN75v;

	private ExternalEvent? UV6lUohcd8y;

	private GcRevitIntegrationHandler? flMlUkkKqDY;

	private ExternalEvent? FmvlUArnwth;

	private bool xHelUFjqrvv;

	private Point EFFlUYuSvSt;

	private bool BSQlUdhkLUG;

	private bool JuAlUpcFfON;

	private Point xhblUtiK6oS;

	private System.Windows.Shapes.Rectangle XpwlUz9NCbW;

	private bool sq5lLHQIiVY;

	private static object iB9GLKQbq5IhTp9Q0PPo;

	private bool _isPickingWebLink => u4OlU1pWAg4 != 0;

	private Brush SteelFill => OJuls8GW1tQ("PanelBgBrush", Colors.DimGray);

	private Brush SteelStroke => OJuls8GW1tQ("PrimaryBrush", Colors.SteelBlue);

	private Brush DimBrush => OJuls8GW1tQ("TextSecondaryBrush", Colors.Gray);

	private Brush DimTextBrush => OJuls8GW1tQ("GoldBrush", Colors.Goldenrod);

	public TrussDesignerWindow(UIApplication uiapplication_1)
	{
		BSBlUyMCKHu = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		KZdlUSd5U4H = BSBlUyMCKHu.ActiveUIDocument?.Document;
		InitializeComponent();
		sQ9lUWb9qBN = new TrussDesignerViewModel();
		DataContext = sQ9lUWb9qBN;
		sQ9lUWb9qBN.RequestRedrawCanvas += Cn7lsP49Gxd;
		sQ9lUWb9qBN.RequestRedrawProfileSketch += AXEls5AwGum;
		sQ9lUWb9qBN.RequestRedrawGussetCanvas += GPolsRpMgmq;
		sQ9lUWb9qBN.RequestRedrawAnalysisCanvas += MN2lUU7JM9M;
		sQ9lUWb9qBN.RequestRedrawCanvas += MN2lUU7JM9M;
		sQ9lUWb9qBN.RequestRedraw3DViewport += () =>
		{
			i7OlHVPUhNi();
		};
		sQ9lUWb9qBN.RequestRedrawShop2DPreview += () =>
		{
			dsblHMob6Iv();
		};
		AXplsAlF3SP();
		suvlszC6ttn();
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				lhClsWQLjpF();
				Cn7lsP49Gxd();
				AXEls5AwGum();
				GPolsRpMgmq();
			}), (DispatcherPriority)4, Array.Empty<object>());
		};
		((FrameworkElement)ProfileSketchCanvas).SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			AXEls5AwGum();
		};
		((FrameworkElement)GussetNodeCanvas).SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			GPolsRpMgmq();
		};
		((FrameworkElement)AnalysisCanvas).SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			MN2lUU7JM9M();
		};
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			Cn7lsP49Gxd();
		};
		Closing += (object? sender, CancelEventArgs e) =>
		{
			sQ9lUWb9qBN.DOslCmu1oYv();
		};
	}

	private void MuQlsZWjxv0(object sender, RoutedEventArgs e)
	{
		if (!(sender is Expander { Parent: System.Windows.Controls.Panel parent } expander))
		{
			return;
		}
		foreach (UIElement child in parent.Children)
		{
			if (child is Expander expander2 && expander2 != expander)
			{
				expander2.IsExpanded = false;
			}
		}
	}

	private void Cn7lsP49Gxd()
	{
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0941: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_097a: Unknown result type (might be due to invalid IL or missing references)
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (DrawingCanvas == null || sQ9lUWb9qBN == null)
			{
				return;
			}
			((System.Windows.Controls.Panel)DrawingCanvas).Children.Clear();
			ObservableCollection<TrussNodeData> nodes = sQ9lUWb9qBN.Nodes;
			ObservableCollection<TrussMemberData> members = sQ9lUWb9qBN.Members;
			if (nodes == null || nodes.Count == 0)
			{
				return;
			}
			double num = CanvasScaleTransform.ScaleX;
			if (!(num > 0.001))
			{
				num = 1.0;
			}
			Dictionary<int, TrussNodeData> dictionary = nodes.ToDictionary((TrussNodeData n) => n.Id);
			List<TrussMemberData> list_ = members.ToList();
			List<TrussNodeData> list_2 = nodes.ToList();
			double num2 = nodes.Average((TrussNodeData n) => n.X);
			double num3 = 0.0 - nodes.Average((TrussNodeData n) => n.Y);
			foreach (TrussMemberData item in members)
			{
				if (!dictionary.TryGetValue(item.StartNodeId, out var value) || !dictionary.TryGetValue(item.EndNodeId, out var value2))
				{
					continue;
				}
				double x = value.X;
				double num4 = 0.0 - value.Y;
				double x2 = value2.X;
				double num5 = 0.0 - value2.Y;
				Brush stroke = FyMls0oYiBL(item.Type);
				double num6 = x2 - x;
				double num7 = num5 - num4;
				double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
				if (sQ9lUWb9qBN.ShowRealProfiles && !(num8 <= 0.001))
				{
					double double_ = ((sQ9lUWb9qBN.GussetMemberClearanceGap <= 0.0) ? 40.0 : sQ9lUWb9qBN.GussetMemberClearanceGap);
					TrussMemberBody trussMemberBody2 = TrussMemberBodyBuilder.Bp9lxqpdl07(item, value, value2, list_, list_2, double_, sQ9lUWb9qBN.MemberExtensionMm);
					if (trussMemberBody2?.Corners != null && trussMemberBody2.Corners.Length == 4)
					{
						Polygon polygon = new Polygon
						{
							Fill = qLtlsXaWcnT(item.Type),
							Stroke = stroke,
							StrokeThickness = 1.0 / num,
							IsHitTestVisible = false
						};
						TrussPoint2D[] corners = trussMemberBody2.Corners;
						for (int num9 = 0; num9 < corners.Length; num9++)
						{
							TrussPoint2D trussPoint2D2 = corners[num9];
							polygon.Points.Add(new Point(trussPoint2D2.X, 0.0 - trussPoint2D2.Y));
						}
						((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(polygon);
					}
				}
				System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
				{
					X1 = x,
					Y1 = num4,
					X2 = x2,
					Y2 = num5,
					Stroke = stroke,
					StrokeThickness = (sQ9lUWb9qBN.ShowRealProfiles ? (1.5 / num) : (2.0 / num)),
					StrokeDashArray = (sQ9lUWb9qBN.ShowRealProfiles ? new DoubleCollection { 6.0, 3.0 } : null),
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(element);
				if (u4OlU1pWAg4 == 2)
				{
					TrussMemberType AdtJJBbpJ2S = item.Type;
					System.Windows.Shapes.Line line = new System.Windows.Shapes.Line
					{
						X1 = x,
						Y1 = num4,
						X2 = x2,
						Y2 = num5,
						Stroke = Brushes.Transparent,
						StrokeThickness = 12.0 / num,
						Cursor = Cursors.Cross,
						ToolTip = $"M{item.Id} [{item.Type}] - hạ vuông góc xuống thanh này"
					};
					line.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
					{
						//IL_0013: Unknown result type (might be due to invalid IL or missing references)
						//IL_0018: Unknown result type (might be due to invalid IL or missing references)
						e.Handled = true;
						Point position = e.GetPosition((IInputElement)DrawingCanvas);
						AYrlsBQsBJC(AdtJJBbpJ2S, position.X, 0.0 - position.Y);
					};
					((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(line);
				}
				double num10 = (x + x2) / 2.0;
				double num11 = (num4 + num5) / 2.0;
				if (!(num8 > 0.001))
				{
					continue;
				}
				double num12 = Math.Atan2(num7, num6) * 180.0 / Math.PI;
				if (!(num12 <= 90.0))
				{
					num12 -= 180.0;
				}
				if (!(num12 >= -90.0))
				{
					num12 += 180.0;
				}
				double num13 = (0.0 - num7) / num8;
				double num14 = num6 / num8;
				if (!((num10 - num2) * num13 + (num11 - num3) * num14 >= 0.0))
				{
					num13 = 0.0 - num13;
					num14 = 0.0 - num14;
				}
				SteelProfile profile = item.Profile;
				object obj;
				if (profile != null)
				{
					obj = profile.Name;
					if (obj != null)
					{
						goto IL_08f9;
					}
				}
				else
				{
					obj = null;
				}
				obj = $"M{item.Id}";
				goto IL_08f9;
				IL_08f9:
				string text = (string)obj;
				TextBlock textBlock = new TextBlock
				{
					Text = text,
					FontSize = sQ9lUWb9qBN.LabelFontSize / num,
					Foreground = Brushes.LightGray,
					IsHitTestVisible = false,
					RenderTransformOrigin = new Point(0.5, 0.5),
					RenderTransform = new RotateTransform(num12)
				};
				textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				Size desiredSize = textBlock.DesiredSize;
				double num15 = sQ9lUWb9qBN.LabelOffset / num + desiredSize.Height / 2.0;
				if (sQ9lUWb9qBN.ShowRealProfiles)
				{
					double num16 = num15;
					SteelProfile profile2 = item.Profile;
					num15 = num16 + ((profile2 == null || !(profile2.Height > 0.0)) ? 60.0 : item.Profile.Height) / 2.0;
				}
				Canvas.SetLeft(textBlock, num10 + num13 * num15 - desiredSize.Width / 2.0);
				Canvas.SetTop(textBlock, num11 + num14 * num15 - desiredSize.Height / 2.0);
				((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(textBlock);
			}
			if (sQ9lUWb9qBN.CreateGussetPlates)
			{
				GussetPlateCalculator gussetPlateCalculator2 = new GussetPlateCalculator();
				foreach (TrussNodeData item2 in nodes)
				{
					GussetJointConfig gussetJointConfig = null;
					if (!sQ9lUWb9qBN.GussetJointsCache.TryGetValue(item2.Id, out var value3) || value3?.PolygonPoints == null)
					{
						GussetJointConfig cxqapSl3fEgs2y81ec5k_ = new GussetJointConfig
						{
							NodeId = item2.Id,
							PlateThickness = sQ9lUWb9qBN.GussetPlateThickness,
							MemberClearanceGap = sQ9lUWb9qBN.GussetMemberClearanceGap,
							EdgeClearanceGap = sQ9lUWb9qBN.GussetEdgeClearanceGap,
							DefaultLapLength = sQ9lUWb9qBN.GussetLapLength,
							LayoutMode = sQ9lUWb9qBN.GussetLayoutMode,
							ChordAttachment = sQ9lUWb9qBN.GussetChordAttachment,
							EdgeProtrusionTopChord = sQ9lUWb9qBN.GussetEdgeProtrusionTop,
							EdgeProtrusionBottomChord = sQ9lUWb9qBN.GussetEdgeProtrusionBottom
						};
						gussetJointConfig = gussetPlateCalculator2.Aj8lM34q14O(item2, list_, list_2, cxqapSl3fEgs2y81ec5k_);
						sQ9lUWb9qBN.GussetJointsCache[item2.Id] = gussetJointConfig;
					}
					else
					{
						gussetJointConfig = value3;
					}
					if (gussetJointConfig?.PolygonPoints == null || gussetJointConfig.PolygonPoints.Count < 3)
					{
						continue;
					}
					Polygon polygon2 = new Polygon
					{
						Fill = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#3300E5FF")),
						Stroke = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#00E5FF")),
						StrokeThickness = 1.0 / num,
						StrokeDashArray = new DoubleCollection { 3.0, 2.0 },
						IsHitTestVisible = false
					};
					foreach (Point polygonPoint in gussetJointConfig.PolygonPoints)
					{
						Point current3 = polygonPoint;
						double num17 = item2.X + current3.X;
						double num18 = 0.0 - (item2.Y + current3.Y);
						polygon2.Points.Add(new Point(num17, num18));
					}
					((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(polygon2);
				}
			}
			foreach (TrussNodeData item3 in nodes)
			{
				double x3 = item3.X;
				double num19 = 0.0 - item3.Y;
				bool flag;
				if (flag = sQ9lUWb9qBN.SelectedGussetNode?.Id == item3.Id)
				{
					double num20 = 14.0 / num;
					System.Windows.Shapes.Ellipse element2 = new System.Windows.Shapes.Ellipse
					{
						Width = num20 * 2.0,
						Height = num20 * 2.0,
						Fill = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#44FFD700")),
						Stroke = Brushes.Yellow,
						StrokeThickness = 2.5 / num,
						IsHitTestVisible = false
					};
					Canvas.SetLeft(element2, x3 - num20);
					Canvas.SetTop(element2, num19 - num20);
					((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(element2);
				}
				bool flag2 = AHUlU7Gj9uI == item3.Id;
				double num21;
				if (flag)
				{
					num21 = 7.0 / num;
				}
				else
				{
					num21 = (item3.IsSupport ? (6.0 / num) : (4.0 / num));
				}
				if (_isPickingWebLink)
				{
					num21 = Math.Max(num21, 8.0 / num);
				}
				System.Windows.Shapes.Ellipse ellipse = new System.Windows.Shapes.Ellipse
				{
					Width = num21 * 2.0,
					Height = num21 * 2.0,
					Fill = (flag2 ? Brushes.Lime : (flag ? Brushes.Yellow : ((!item3.IsSupport) ? Brushes.White : Brushes.Red))),
					Stroke = ((!_isPickingWebLink) ? Brushes.Black : Brushes.Lime),
					StrokeThickness = ((!flag && !_isPickingWebLink) ? 1.0 : 2.0) / num,
					IsHitTestVisible = _isPickingWebLink,
					Cursor = ((!_isPickingWebLink) ? null : Cursors.Cross),
					ToolTip = (_isPickingWebLink ? $"Nút J{item3.Id}" : null)
				};
				if (_isPickingWebLink)
				{
					int s2YJJwQl0bm = item3.Id;
					ellipse.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
					{
						e.Handled = true;
						QtGlsvkJiW7(s2YJJwQl0bm);
					};
				}
				Canvas.SetLeft(ellipse, x3 - num21);
				Canvas.SetTop(ellipse, num19 - num21);
				((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(ellipse);
				TextBlock element3 = new TextBlock
				{
					Text = (flag ? $"J{item3.Id} (ĐANG CHỌN)" : $"J{item3.Id}"),
					FontSize = ((!flag) ? 9.5 : 12.0) / num,
					FontWeight = ((!flag) ? FontWeights.Normal : FontWeights.Bold),
					Foreground = (flag ? Brushes.Yellow : Brushes.LightGray),
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element3, x3 + (num21 + 2.0 / num));
				Canvas.SetTop(element3, num19 - 10.0 / num);
				((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(element3);
			}
		}
		catch (Exception)
		{
		}
	}

	private void GPolsRpMgmq()
	{
		//IL_0cf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (GussetNodeCanvas == null || sQ9lUWb9qBN == null)
			{
				return;
			}
			((System.Windows.Controls.Panel)GussetNodeCanvas).Children.Clear();
			GussetJointConfig currentGussetJoint = sQ9lUWb9qBN.CurrentGussetJoint;
			if (currentGussetJoint == null || currentGussetJoint.PolygonPoints == null || currentGussetJoint.PolygonPoints.Count == 0)
			{
				return;
			}
			double num = ((!(((FrameworkElement)GussetNodeCanvas).ActualWidth <= 0.0)) ? ((FrameworkElement)GussetNodeCanvas).ActualWidth : 350.0);
			double num2 = ((((FrameworkElement)GussetNodeCanvas).ActualHeight <= 0.0) ? 320.0 : ((FrameworkElement)GussetNodeCanvas).ActualHeight);
			List<Point> list = new List<Point>(currentGussetJoint.PolygonPoints);
			foreach (GussetMemberInfo memberConnection in currentGussetJoint.MemberConnections)
			{
				if (memberConnection.CornerPoints != null)
				{
					list.AddRange(memberConnection.CornerPoints);
				}
			}
			double num3 = list.Min((Point p) => p.X);
			double num4 = list.Max((Point p) => p.X);
			double num5 = list.Min((Point p) => p.Y);
			double num6 = list.Max((Point p) => p.Y);
			double num7 = (num3 + num4) / 2.0;
			double num8 = (num5 + num6) / 2.0;
			double num9 = num / 2.0;
			double num10 = num2 * 0.58;
			double num11 = Math.Max(260.0, num4 - num3);
			double num12 = Math.Max(260.0, num6 - num5);
			double num13 = Math.Min(num * 0.65 / num11, num2 * 0.65 / num12);
			if (!(num13 > 0.0))
			{
				num13 = 0.5;
			}
			if (sQ9lUWb9qBN.CreateGussetPlates && currentGussetJoint.PolygonPoints != null && currentGussetJoint.PolygonPoints.Count >= 3)
			{
				Polygon polygon = new Polygon
				{
					Fill = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#3300E5FF")),
					Stroke = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#00E5FF")),
					StrokeThickness = 1.5,
					StrokeDashArray = new DoubleCollection { 3.0, 2.0 },
					IsHitTestVisible = false
				};
				foreach (Point polygonPoint in currentGussetJoint.PolygonPoints)
				{
					Point current2 = polygonPoint;
					polygon.Points.Add(new Point(num9 + (current2.X - num7) * num13, num10 - (current2.Y - num8) * num13));
				}
				((System.Windows.Controls.Panel)GussetNodeCanvas).Children.Add(polygon);
				int count = currentGussetJoint.PolygonPoints.Count;
				for (int num14 = 0; num14 < count; num14++)
				{
					Point val = currentGussetJoint.PolygonPoints[num14];
					Point val2 = currentGussetJoint.PolygonPoints[(num14 + 1) % count];
					double x = num9 + (val.X - num7) * num13;
					double y = num10 - (val.Y - num8) * num13;
					double x2 = num9 + (val2.X - num7) * num13;
					double y2 = num10 - (val2.Y - num8) * num13;
					int SXKJJ0LUNat = num14;
					bool flag = O5UlUupIerG == SXKJJ0LUNat;
					System.Windows.Shapes.Line FkSJJ2Ym47r = new System.Windows.Shapes.Line
					{
						X1 = x,
						Y1 = y,
						X2 = x2,
						Y2 = y2,
						Stroke = (flag ? new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#FFD700")) : new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#00E5FF"))),
						StrokeThickness = ((!flag) ? 2.5 : 4.5),
						Cursor = Cursors.Hand,
						ToolTip = $"Click để chọn Cạnh {SXKJJ0LUNat + 1} trim giao nhau"
					};
					FkSJJ2Ym47r.MouseEnter += (object sender, MouseEventArgs e) =>
					{
						if (O5UlUupIerG != SXKJJ0LUNat)
						{
							FkSJJ2Ym47r.Stroke = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#FFEB3B"));
							FkSJJ2Ym47r.StrokeThickness = 4.0;
						}
					};
					FkSJJ2Ym47r.MouseLeave += (object sender, MouseEventArgs e) =>
					{
						if (O5UlUupIerG != SXKJJ0LUNat)
						{
							FkSJJ2Ym47r.Stroke = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#00E5FF"));
							FkSJJ2Ym47r.StrokeThickness = 2.5;
						}
					};
					FkSJJ2Ym47r.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
					{
						J4VlsJ4JrSt(SXKJJ0LUNat);
					};
					((System.Windows.Controls.Panel)GussetNodeCanvas).Children.Add(FkSJJ2Ym47r);
				}
			}
			foreach (GussetMemberInfo memberConnection2 in currentGussetJoint.MemberConnections)
			{
				Polygon polygon2 = new Polygon
				{
					Fill = qLtlsXaWcnT(memberConnection2.MemberType),
					Stroke = FyMls0oYiBL(memberConnection2.MemberType),
					StrokeThickness = 1.5
				};
				foreach (Point cornerPoint in memberConnection2.CornerPoints)
				{
					Point current4 = cornerPoint;
					polygon2.Points.Add(new Point(num9 + (current4.X - num7) * num13, num10 - (current4.Y - num8) * num13));
				}
				if (memberConnection2.CornerPoints != null && memberConnection2.CornerPoints.Count == 4)
				{
					Point val3 = memberConnection2.CornerPoints[0];
					Point val4 = memberConnection2.CornerPoints[1];
					Point val5 = memberConnection2.CornerPoints[2];
					Point val6 = memberConnection2.CornerPoints[3];
					SolidColorBrush stroke = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#FF5252"));
					System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
					{
						X1 = num9 + (val3.X - num7) * num13,
						Y1 = num10 - (val3.Y - num8) * num13,
						X2 = num9 + (val4.X - num7) * num13,
						Y2 = num10 - (val4.Y - num8) * num13,
						Stroke = stroke,
						StrokeThickness = 2.5,
						StrokeDashArray = new DoubleCollection { 4.0, 2.0 },
						ToolTip = ((memberConnection2.WeldContactLengthMm <= 0.0) ? $"Đường hàn liên kết M{memberConnection2.MemberId} (TCVN): L_weld = {memberConnection2.LapLengthMm:F0} mm | Lùi đầu thanh = {memberConnection2.SetbackMm:F0} mm" : $"Bản mã hàn áp mặt trong cánh M{memberConnection2.MemberId}: L_tiếp xúc = {memberConnection2.WeldContactLengthMm:F0} mm")
					};
					((System.Windows.Controls.Panel)GussetNodeCanvas).Children.Add(element);
					System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
					{
						X1 = num9 + (val6.X - num7) * num13,
						Y1 = num10 - (val6.Y - num8) * num13,
						X2 = num9 + (val5.X - num7) * num13,
						Y2 = num10 - (val5.Y - num8) * num13,
						Stroke = stroke,
						StrokeThickness = 2.5,
						StrokeDashArray = new DoubleCollection { 4.0, 2.0 },
						ToolTip = ((memberConnection2.WeldContactLengthMm <= 0.0) ? $"Đường hàn liên kết M{memberConnection2.MemberId} (TCVN): L_weld = {memberConnection2.LapLengthMm:F0} mm | Lùi đầu thanh = {memberConnection2.SetbackMm:F0} mm" : $"Bản mã hàn áp mặt trong cánh M{memberConnection2.MemberId}: L_tiếp xúc = {memberConnection2.WeldContactLengthMm:F0} mm")
					};
					((System.Windows.Controls.Panel)GussetNodeCanvas).Children.Add(element2);
				}
				Point val7 = memberConnection2.StartPoint;
				double x3 = num9 + (val7.X - num7) * num13;
				val7 = memberConnection2.StartPoint;
				double y3 = num10 - (val7.Y - num8) * num13;
				val7 = memberConnection2.EndPoint;
				double num15 = num9 + (val7.X - num7) * num13;
				val7 = memberConnection2.EndPoint;
				double num16 = num10 - (val7.Y - num8) * num13;
				System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
				{
					X1 = x3,
					Y1 = y3,
					X2 = num15,
					Y2 = num16,
					Stroke = Brushes.White,
					StrokeThickness = 1.2,
					StrokeDashArray = new DoubleCollection { 3.0, 3.0 }
				};
				((System.Windows.Controls.Panel)GussetNodeCanvas).Children.Add(element3);
				Border border = new Border
				{
					Background = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#CC1E1E1E")),
					CornerRadius = new CornerRadius(3.0),
					Padding = new Thickness(4.0, 2.0, 4.0, 2.0)
				};
				TextBlock child = new TextBlock
				{
					Text = $"M{memberConnection2.MemberId} ({memberConnection2.ProfileName})",
					FontSize = 10.5,
					FontWeight = FontWeights.SemiBold,
					Foreground = Brushes.White
				};
				border.Child = child;
				Canvas.SetLeft(border, num15 + 4.0);
				Canvas.SetTop(border, num16 - 10.0);
				((System.Windows.Controls.Panel)GussetNodeCanvas).Children.Add(border);
			}
			double num17 = num9 + (0.0 - num7) * num13;
			double num18 = num10 - (0.0 - num8) * num13;
			System.Windows.Shapes.Ellipse element4 = new System.Windows.Shapes.Ellipse
			{
				Width = 10.0,
				Height = 10.0,
				Fill = Brushes.Yellow,
				Stroke = Brushes.Black,
				StrokeThickness = 1.5
			};
			Canvas.SetLeft(element4, num17 - 5.0);
			Canvas.SetTop(element4, num18 - 5.0);
			((System.Windows.Controls.Panel)GussetNodeCanvas).Children.Add(element4);
			Border border2 = new Border
			{
				Background = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#E61E1E1E")),
				BorderBrush = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#00E5FF")),
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(4.0),
				Padding = new Thickness(6.0, 4.0, 6.0, 4.0)
			};
			TextBlock child2 = new TextBlock
			{
				Text = (sQ9lUWb9qBN.CreateGussetPlates ? $"Nút J{currentGussetJoint.NodeId} | Bản mã: B_p={currentGussetJoint.CalculatedPlateWidth:F0} x H_p={currentGussetJoint.CalculatedPlateHeight:F0} x t_p={currentGussetJoint.PlateThickness:F0} mm ({currentGussetJoint.CalculatedPlateWeightKg:F2} kg)" : $"Nút J{currentGussetJoint.NodeId} | Chế độ: Đã tắt sinh bản mã nút"),
				FontSize = 11.0,
				FontWeight = FontWeights.Bold,
				Foreground = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#00E5FF"))
			};
			border2.Child = child2;
			Canvas.SetLeft(border2, 8.0);
			Canvas.SetTop(border2, 8.0);
			((System.Windows.Controls.Panel)GussetNodeCanvas).Children.Add(border2);
		}
		catch (Exception)
		{
		}
	}

	private void J4VlsJ4JrSt(int int_3)
	{
		GussetJointConfig gussetJointConfig = sQ9lUWb9qBN?.CurrentGussetJoint;
		if (gussetJointConfig == null || gussetJointConfig.PolygonPoints == null || gussetJointConfig.PolygonPoints.Count < 3)
		{
			return;
		}
		if (O5UlUupIerG != -1)
		{
			if (O5UlUupIerG != int_3)
			{
				int o5UlUupIerG = O5UlUupIerG;
				O5UlUupIerG = -1;
				List<Point> list = new GussetPlateCalculator().dMblMfvOVU5(gussetJointConfig.PolygonPoints, o5UlUupIerG, int_3);
				if (list != null && list.Count >= 3)
				{
					gussetJointConfig.PolygonPoints = list;
					if (sQ9lUWb9qBN != null)
					{
						sQ9lUWb9qBN.GussetJointsCache[gussetJointConfig.NodeId] = gussetJointConfig;
					}
					if (TxtPickEdgePrompt != null)
					{
						TxtPickEdgePrompt.Text = $"✔ Đã Trim giao Cạnh {o5UlUupIerG + 1} và Cạnh {int_3 + 1} thành công!";
					}
					GPolsRpMgmq();
					Cn7lsP49Gxd();
				}
			}
			else
			{
				O5UlUupIerG = -1;
				if (TxtPickEdgePrompt != null)
				{
					TxtPickEdgePrompt.Text = "\ud83d\udca1 Click chọn 2 cạnh trên Canvas để Trim giao góc nhọn";
				}
				GPolsRpMgmq();
			}
		}
		else
		{
			O5UlUupIerG = int_3;
			if (TxtPickEdgePrompt != null)
			{
				TxtPickEdgePrompt.Text = $"\ud83d\udc49 Đã chọn Cạnh {int_3 + 1}. Click chọn Cạnh 2 để Trim giao nhau...";
			}
			GPolsRpMgmq();
		}
	}

	private void nj6lsDgQmIn(object sender, RoutedEventArgs e)
	{
		u4OlU1pWAg4 = ((u4OlU1pWAg4 != 1) ? 1 : 0);
		AHUlU7Gj9uI = -1;
		q4llsGYh3Vy((u4OlU1pWAg4 != 1) ? "\ud83d\udca1 Chọn một trong hai chế độ pick ở trên." : "\ud83c\udfaf Nối 2 nút: click NÚT THỨ NHẤT trên sơ đồ dàn...");
		Cn7lsP49Gxd();
	}

	private void sHTlsbgC537(object sender, RoutedEventArgs e)
	{
		u4OlU1pWAg4 = ((u4OlU1pWAg4 != 2) ? 2 : 0);
		AHUlU7Gj9uI = -1;
		q4llsGYh3Vy((u4OlU1pWAg4 != 2) ? "\ud83d\udca1 Chọn một trong hai chế độ pick ở trên." : "\ud83c\udfaf Chống vuông góc: click NÚT xuất phát, rồi click THANH CÁNH cần hạ vuông góc xuống...");
		Cn7lsP49Gxd();
	}

	private void QtGlsvkJiW7(int int_3)
	{
		if (sQ9lUWb9qBN == null)
		{
			return;
		}
		if (AHUlU7Gj9uI >= 0)
		{
			if (AHUlU7Gj9uI != int_3)
			{
				if (u4OlU1pWAg4 != 2)
				{
					string text = sQ9lUWb9qBN.TN6lL765PXJ(AHUlU7Gj9uI, int_3);
					AHUlU7Gj9uI = -1;
					q4llsGYh3Vy(text + " — click tiếp NÚT xuất phát để thêm thanh khác.");
					Cn7lsP49Gxd();
				}
				else
				{
					q4llsGYh3Vy($"⚠\ufe0f Chế độ chống vuông góc: hãy click vào THANH CÁNH, không phải nút. Đang giữ J{AHUlU7Gj9uI}.");
				}
			}
			else
			{
				AHUlU7Gj9uI = -1;
				q4llsGYh3Vy("\ud83c\udfaf Đã bỏ chọn. Click NÚT xuất phát trên sơ đồ dàn...");
				Cn7lsP49Gxd();
			}
		}
		else
		{
			AHUlU7Gj9uI = int_3;
			q4llsGYh3Vy((u4OlU1pWAg4 != 2) ? $"\ud83c\udfaf Đã chọn J{int_3}. Click NÚT THỨ HAI để nối thanh (click lại J{int_3} để huỷ)." : $"\ud83c\udfaf Đã chọn J{int_3}. Giờ click vào THANH CÁNH muốn hạ vuông góc xuống (click lại J{int_3} để huỷ).");
			Cn7lsP49Gxd();
		}
	}

	private void AYrlsBQsBJC(TrussMemberType trussMemberType_0, double double_0, double double_1)
	{
		if (sQ9lUWb9qBN != null && u4OlU1pWAg4 == 2)
		{
			if (AHUlU7Gj9uI >= 0)
			{
				string text = sQ9lUWb9qBN.oKIlLOmAwGW(AHUlU7Gj9uI, trussMemberType_0, double_0, double_1);
				AHUlU7Gj9uI = -1;
				q4llsGYh3Vy(text + " — click tiếp NÚT xuất phát để thêm thanh khác.");
				Cn7lsP49Gxd();
			}
			else
			{
				q4llsGYh3Vy("⚠\ufe0f Hãy click NÚT xuất phát trước, rồi mới click thanh cánh.");
			}
		}
	}

	private void q4llsGYh3Vy(string string_1)
	{
		if (TxtWebLinkPrompt != null)
		{
			TxtWebLinkPrompt.Text = string_1;
		}
	}

	private void Xn4lshrcZZ9(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null && (sender as FrameworkElement)?.DataContext is CustomWebLink customWebLink2)
		{
			sQ9lUWb9qBN.N9elLgQlSmY(customWebLink2);
			q4llsGYh3Vy("\ud83d\uddd1 Đã xoá thanh " + customWebLink2.DisplayText);
		}
	}

	private void z4Rlswrsmy8(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.LvIlLapZqvm();
			AHUlU7Gj9uI = -1;
			q4llsGYh3Vy("\ud83d\uddd1 Đã xoá toàn bộ thanh bụng pick thêm.");
		}
	}

	private void jb9lsQMfACW(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN == null)
		{
			return;
		}
		try
		{
			O5UlUupIerG = -1;
			string text = sQ9lUWb9qBN.O10lL0Jcsi5();
			if (TxtPickEdgePrompt != null)
			{
				TxtPickEdgePrompt.Text = "✅ " + text;
			}
		}
		catch (Exception ex)
		{
			if (TxtPickEdgePrompt != null)
			{
				TxtPickEdgePrompt.Text = "⚠\ufe0f Lỗi tính lại bản mã: " + ex.Message;
			}
		}
	}

	private void iIPls6ESY3p(object sender, RoutedEventArgs e)
	{
		O5UlUupIerG = -1;
		if (TxtPickEdgePrompt != null)
		{
			TxtPickEdgePrompt.Text = "\ud83d\udca1 Click chọn 2 cạnh trên Canvas để Trim giao góc nhọn";
		}
		if (sQ9lUWb9qBN != null)
		{
			if (sQ9lUWb9qBN.SelectedGussetNode == null)
			{
				sQ9lUWb9qBN.iZOlLX2K2Yy();
			}
			else
			{
				sQ9lUWb9qBN.qnElLrGQ7fp(sQ9lUWb9qBN.SelectedGussetNode.Id);
			}
		}
	}

	private Brush Hw4lsrYGEkk(string string_1, System.Windows.Media.Color color_0)
	{
		return (TryFindResource(string_1) as Brush) ?? new SolidColorBrush(color_0);
	}

	private Brush qLtlsXaWcnT(TrussMemberType trussMemberType_0)
	{
		Brush brush = (trussMemberType_0 switch
		{
			TrussMemberType.TopChord => Hw4lsrYGEkk("PrimaryBrush", (System.Windows.Media.Color)ColorConverter.ConvertFromString("#00E5FF")), 
			TrussMemberType.BottomChord => Hw4lsrYGEkk("AccentBrush", (System.Windows.Media.Color)ColorConverter.ConvertFromString("#29B6F6")), 
			_ => Hw4lsrYGEkk("WarningBrush", (System.Windows.Media.Color)ColorConverter.ConvertFromString("#FFA726")), 
		}).Clone();
		brush.Opacity = 0.35;
		return brush;
	}

	private Brush FyMls0oYiBL(TrussMemberType trussMemberType_0)
	{
		return trussMemberType_0 switch
		{
			TrussMemberType.TopChord => Hw4lsrYGEkk("PrimaryBrush", (System.Windows.Media.Color)ColorConverter.ConvertFromString("#00E5FF")), 
			TrussMemberType.BottomChord => Hw4lsrYGEkk("AccentBrush", (System.Windows.Media.Color)ColorConverter.ConvertFromString("#29B6F6")), 
			_ => Hw4lsrYGEkk("WarningBrush", (System.Windows.Media.Color)ColorConverter.ConvertFromString("#FFA726")), 
		};
	}

	private void HoGls2IK34B(object sender, MouseWheelEventArgs e)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform oJelLVSjLtm = OJelLVSjLtm;
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = canvasScaleTransform.ScaleX * num;
		if (num2 >= 0.005 && num2 <= 500.0)
		{
			Point position = e.GetPosition((UIElement)sender);
			double num3 = (position.X - oJelLVSjLtm.X) / canvasScaleTransform.ScaleX;
			double num4 = (position.Y - oJelLVSjLtm.Y) / canvasScaleTransform.ScaleY;
			canvasScaleTransform.ScaleX = num2;
			canvasScaleTransform.ScaleY = num2;
			oJelLVSjLtm.X = position.X - num3 * num2;
			oJelLVSjLtm.Y = position.Y - num4 * num2;
			Cn7lsP49Gxd();
		}
	}

	private void IDqlsfRkgDa(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		XTplU5bR2bE = true;
		bNMlU85K1aC = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
		if (sQ9lUWb9qBN != null && sQ9lUWb9qBN.Nodes != null && sQ9lUWb9qBN.Nodes.Count > 0)
		{
			Point position = e.GetPosition((IInputElement)DrawingCanvas);
			double num = CanvasScaleTransform.ScaleX;
			if (!(num > 0.0))
			{
				num = 1.0;
			}
			double H8yJJHBQPq0 = position.X;
			double x86JJURJ58q = 0.0 - position.Y;
			double GHmJJLKaY5i = 25.0 / num;
			TrussNodeData trussNodeData = sQ9lUWb9qBN.Nodes.FirstOrDefault((TrussNodeData n) => Math.Sqrt(Math.Pow(n.X - H8yJJHBQPq0, 2.0) + Math.Pow(n.Y - x86JJURJ58q, 2.0)) <= GHmJJLKaY5i);
			if (trussNodeData != null)
			{
				sQ9lUWb9qBN.SelectedGussetNode = trussNodeData;
				Cn7lsP49Gxd();
				GPolsRpMgmq();
			}
		}
	}

	private void fdUlsIeQdci(object sender, MouseButtonEventArgs e)
	{
		XTplU5bR2bE = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void d9ZlsyaR0aQ(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (XTplU5bR2bE)
		{
			Point position = e.GetPosition((UIElement)sender);
			Vector val = position - bNMlU85K1aC;
			OJelLVSjLtm.X += val.X;
			OJelLVSjLtm.Y += val.Y;
			bNMlU85K1aC = position;
		}
	}

	private void sRDlsSmpeRS(object sender, RoutedEventArgs e)
	{
		lhClsWQLjpF();
		Cn7lsP49Gxd();
	}

	private void lhClsWQLjpF()
	{
		if (sQ9lUWb9qBN != null && sQ9lUWb9qBN.Nodes.Count != 0)
		{
			double num = sQ9lUWb9qBN.Nodes.Min((TrussNodeData n) => n.X);
			double num2 = sQ9lUWb9qBN.Nodes.Max((TrussNodeData n) => n.X);
			double num3 = sQ9lUWb9qBN.Nodes.Min((TrussNodeData n) => n.Y);
			double num4 = sQ9lUWb9qBN.Nodes.Max((TrussNodeData n) => n.Y);
			double num5 = Math.Max(1000.0, num2 - num);
			double num6 = Math.Max(1000.0, num4 - num3);
			double num7 = ((!(((FrameworkElement)DrawingCanvas).ActualWidth <= 0.0)) ? ((FrameworkElement)DrawingCanvas).ActualWidth : 800.0);
			double num8 = ((!(((FrameworkElement)DrawingCanvas).ActualHeight <= 0.0)) ? ((FrameworkElement)DrawingCanvas).ActualHeight : 500.0);
			double val = num7 * 0.8 / num5;
			double val2 = num8 * 0.8 / num6;
			double num9 = Math.Min(val, val2);
			if (num9 <= 0.0)
			{
				num9 = 0.03;
			}
			CanvasScaleTransform.ScaleX = num9;
			CanvasScaleTransform.ScaleY = num9;
			double num10 = (num + num2) / 2.0;
			double num11 = (0.0 - (num3 + num4)) / 2.0;
			OJelLVSjLtm.X = num7 / 2.0 - num10 * num9;
			OJelLVSjLtm.Y = num8 / 2.0 - num11 * num9;
		}
	}

	private Brush OJuls8GW1tQ(string string_1, System.Windows.Media.Color color_0)
	{
		return (TryFindResource(string_1) as Brush) ?? new SolidColorBrush(color_0);
	}

	private void AXEls5AwGum()
	{
		Canvas profileSketchCanvas = (Canvas)ProfileSketchCanvas;
		if (profileSketchCanvas == null || sQ9lUWb9qBN == null)
		{
			return;
		}
		profileSketchCanvas.Children.Clear();
		double actualWidth = profileSketchCanvas.ActualWidth;
		double actualHeight = profileSketchCanvas.ActualHeight;
		if (actualWidth < 20.0 || actualHeight < 20.0)
		{
			return;
		}
		double customHeight = sQ9lUWb9qBN.CustomHeight;
		double num = sQ9lUWb9qBN.CustomWidth;
		double customWebThickness = sQ9lUWb9qBN.CustomWebThickness;
		double customFlangeThickness = sQ9lUWb9qBN.CustomFlangeThickness;
		double customGap = sQ9lUWb9qBN.CustomGap;
		string text = sQ9lUWb9qBN.CustomCategory ?? "BOX_RECT";
		if (customHeight <= 0.0)
		{
			return;
		}
		if (text == "PIPE_ROUND")
		{
			num = customHeight;
		}
		if (!(num > 0.0))
		{
			return;
		}
		double num2 = actualWidth - 92.0;
		double num3 = actualHeight - 92.0;
		if (num2 <= 10.0 || num3 <= 10.0)
		{
			return;
		}
		bool flag;
		double num4 = ((flag = text == "LL_DOUBLE_ANGLE") ? (2.0 * num + Math.Max(0.0, customGap)) : num);
		double num5 = Math.Min(num2 / num4, num3 / customHeight);
		double num6 = num * num5;
		double num7 = num4 * num5;
		double num8 = customHeight * num5;
		double num9 = (actualWidth - num7) / 2.0 + 15.333333333333334;
		double num10 = (actualHeight - num8) / 2.0 - 11.5;
		double num11 = num9 + num7;
		double num12 = num10 + num8;
		switch (text)
		{
		case "PIPE_ROUND":
			Wffls1VHDF6(profileSketchCanvas, num9, num10, num6, customWebThickness * num5);
			break;
		case "LL_DOUBLE_ANGLE":
			jXBlsOewse3(profileSketchCanvas, num9, num10, num6, num8, customWebThickness * num5, customGap * num5);
			break;
		case "L_ANGLE":
			hrrls7WUffY(profileSketchCanvas, num9, num10, num6, num8, customWebThickness * num5);
			break;
		case "C_CHANNEL":
			kaKlsqpW2jt(profileSketchCanvas, num9, num10, num6, num8, customWebThickness * num5, customFlangeThickness * num5);
			break;
		default:
			eVKlsu0Wkw4(profileSketchCanvas, num9, num10, num6, num8, customWebThickness * num5);
			break;
		case "H_BEAM":
		case "I_BEAM":
			PG6lsgKAr9j(profileSketchCanvas, num9, num10, num6, num8, customWebThickness * num5, customFlangeThickness * num5);
			break;
		}
		if (text == "PIPE_ROUND")
		{
			Kh7ls4QjEX8(profileSketchCanvas, num9, num11, num12 + 12.0, $"D = {customHeight:0.##}");
			QCnlskHkqN9(profileSketchCanvas, num11 - customWebThickness * num5 / 2.0, num10 + num8 / 2.0, num11 + 26.0, num10 + 14.0, $"t = {customWebThickness:0.##}");
		}
		else if (flag)
		{
			Kh7ls4QjEX8(profileSketchCanvas, num9, num11, num12 + 12.0, $"Btổng = {num4:0.##}");
			Kh7ls4QjEX8(profileSketchCanvas, num9, num9 + num6, num12 + 12.0 + 20.0, $"b = {num:0.##}");
			zaKlsoa1Wbs(profileSketchCanvas, num9 - 12.0, num10, num12, $"h = {customHeight:0.##}");
			QCnlskHkqN9(profileSketchCanvas, num9 + num6 - customWebThickness * num5 / 2.0, num10 + num8 * 0.35, num9 - 18.0, num10 - 6.0, $"t = {customWebThickness:0.##}");
			if (customGap > 0.0)
			{
				QCnlskHkqN9(profileSketchCanvas, num9 + num6 + customGap * num5 / 2.0, num10 + num8 * 0.2, num11 + 10.0, num10 - 6.0, $"hở = {customGap:0.##}");
			}
		}
		else
		{
			Kh7ls4QjEX8(profileSketchCanvas, num9, num11, num12 + 12.0, $"b = {num:0.##}");
			zaKlsoa1Wbs(profileSketchCanvas, num9 - 12.0, num10, num12, $"h = {customHeight:0.##}");
			string value;
			if (text == "BOX_RECT")
			{
				value = "t";
			}
			else
			{
				value = ((!(text == "L_ANGLE")) ? "tw" : "t");
			}
			QCnlskHkqN9(profileSketchCanvas, num9 + customWebThickness * num5 / 2.0, num10 + num8 / 2.0, num9 + num6 * 0.5 + 16.0, num10 + num8 / 2.0, $"{value} = {customWebThickness:0.##}");
			switch (text)
			{
			case "C_CHANNEL":
			case "H_BEAM":
			case "I_BEAM":
				QCnlskHkqN9(profileSketchCanvas, num9 + num6 * 0.78, num10 + customFlangeThickness * num5 / 2.0, num11 + 8.0, num10 - 6.0, $"tf = {customFlangeThickness:0.##}");
				break;
			}
		}
	}

	private void eVKlsu0Wkw4(Canvas canvas_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		Iutlsa99EgK(canvas_0, double_0, double_1, double_2, double_3);
		if (double_4 > 0.6 && !(double_4 * 2.0 >= Math.Min(double_2, double_3)))
		{
			Iutlsa99EgK(canvas_0, double_0 + double_4, double_1 + double_4, double_2 - 2.0 * double_4, double_3 - 2.0 * double_4, bool_8: true);
		}
	}

	private void Wffls1VHDF6(Canvas canvas_0, double double_0, double double_1, double double_2, double double_3)
	{
		canvas_0.Children.Add(new System.Windows.Shapes.Ellipse
		{
			Width = double_2,
			Height = double_2,
			Fill = SteelFill,
			Stroke = SteelStroke,
			StrokeThickness = 1.4
		}.eCalLCfPBZQ(double_0, double_1));
		if (double_3 > 0.6 && !(double_3 * 2.0 >= double_2))
		{
			canvas_0.Children.Add(new System.Windows.Shapes.Ellipse
			{
				Width = double_2 - 2.0 * double_3,
				Height = double_2 - 2.0 * double_3,
				Fill = Brushes.Transparent,
				Stroke = SteelStroke,
				StrokeThickness = 1.0
			}.eCalLCfPBZQ(double_0 + double_3, double_1 + double_3));
		}
	}

	private void hrrls7WUffY(Canvas canvas_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (!(double_4 >= 1.0))
		{
			double_4 = 1.0;
		}
		if (!(double_4 <= double_2 * 0.8))
		{
			double_4 = double_2 * 0.8;
		}
		if (double_4 > double_3 * 0.8)
		{
			double_4 = double_3 * 0.8;
		}
		PointCollection pointCollection_ = new PointCollection
		{
			new Point(double_0, double_1),
			new Point(double_0 + double_4, double_1),
			new Point(double_0 + double_4, double_1 + double_3 - double_4),
			new Point(double_0 + double_2, double_1 + double_3 - double_4),
			new Point(double_0 + double_2, double_1 + double_3),
			new Point(double_0, double_1 + double_3)
		};
		SaelsKuqWEp(canvas_0, pointCollection_);
	}

	private void jXBlsOewse3(Canvas canvas_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (!(double_4 >= 1.0))
		{
			double_4 = 1.0;
		}
		if (!(double_5 >= 0.0))
		{
			double_5 = 0.0;
		}
		hrrls7WUffY(canvas_0, double_0 + double_2 + double_5, double_1, double_2, double_3, double_4);
		PointCollection pointCollection_ = new PointCollection
		{
			new Point(double_0 + double_2, double_1),
			new Point(double_0 + double_2 - double_4, double_1),
			new Point(double_0 + double_2 - double_4, double_1 + double_3 - double_4),
			new Point(double_0, double_1 + double_3 - double_4),
			new Point(double_0, double_1 + double_3),
			new Point(double_0 + double_2, double_1 + double_3)
		};
		SaelsKuqWEp(canvas_0, pointCollection_);
		if (double_5 > 1.0)
		{
			AddLine(canvas_0, double_0 + double_2 + double_5 / 2.0, double_1 - 4.0, double_0 + double_2 + double_5 / 2.0, double_1 + double_3 + 4.0, 0.6);
		}
	}

	private void kaKlsqpW2jt(Canvas canvas_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (!(double_4 >= 1.0))
		{
			double_4 = 1.0;
		}
		if (!(double_5 >= 1.0))
		{
			double_5 = 1.0;
		}
		if (!(double_5 <= double_3 * 0.4))
		{
			double_5 = double_3 * 0.4;
		}
		if (double_4 > double_2 * 0.6)
		{
			double_4 = double_2 * 0.6;
		}
		PointCollection pointCollection_ = new PointCollection
		{
			new Point(double_0, double_1),
			new Point(double_0 + double_2, double_1),
			new Point(double_0 + double_2, double_1 + double_5),
			new Point(double_0 + double_4, double_1 + double_5),
			new Point(double_0 + double_4, double_1 + double_3 - double_5),
			new Point(double_0 + double_2, double_1 + double_3 - double_5),
			new Point(double_0 + double_2, double_1 + double_3),
			new Point(double_0, double_1 + double_3)
		};
		SaelsKuqWEp(canvas_0, pointCollection_);
	}

	private void PG6lsgKAr9j(Canvas canvas_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		if (!(double_4 >= 1.0))
		{
			double_4 = 1.0;
		}
		if (!(double_5 >= 1.0))
		{
			double_5 = 1.0;
		}
		if (!(double_5 <= double_3 * 0.4))
		{
			double_5 = double_3 * 0.4;
		}
		if (double_4 > double_2 * 0.8)
		{
			double_4 = double_2 * 0.8;
		}
		double num = double_0 + (double_2 - double_4) / 2.0;
		double num2 = num + double_4;
		PointCollection pointCollection_ = new PointCollection
		{
			new Point(double_0, double_1),
			new Point(double_0 + double_2, double_1),
			new Point(double_0 + double_2, double_1 + double_5),
			new Point(num2, double_1 + double_5),
			new Point(num2, double_1 + double_3 - double_5),
			new Point(double_0 + double_2, double_1 + double_3 - double_5),
			new Point(double_0 + double_2, double_1 + double_3),
			new Point(double_0, double_1 + double_3),
			new Point(double_0, double_1 + double_3 - double_5),
			new Point(num, double_1 + double_3 - double_5),
			new Point(num, double_1 + double_5),
			new Point(double_0, double_1 + double_5)
		};
		SaelsKuqWEp(canvas_0, pointCollection_);
	}

	private void Iutlsa99EgK(Canvas canvas_0, double double_0, double double_1, double double_2, double double_3, bool bool_8 = false)
	{
		if (double_2 > 0.0 && double_3 > 0.0)
		{
			canvas_0.Children.Add(new System.Windows.Shapes.Rectangle
			{
				Width = double_2,
				Height = double_3,
				Fill = (bool_8 ? Brushes.Transparent : SteelFill),
				Stroke = SteelStroke,
				StrokeThickness = ((!bool_8) ? 1.4 : 1.0)
			}.eCalLCfPBZQ(double_0, double_1));
		}
	}

	private void SaelsKuqWEp(Canvas canvas_0, PointCollection pointCollection_0)
	{
		canvas_0.Children.Add(new Polygon
		{
			Points = pointCollection_0,
			Fill = SteelFill,
			Stroke = SteelStroke,
			StrokeThickness = 1.4
		});
	}

	private void AddLine(Canvas canvas, double x1, double y1, double x2, double y2, double thickness = 0.9)
	{
		canvas.Children.Add(new System.Windows.Shapes.Line
		{
			X1 = x1,
			Y1 = y1,
			X2 = x2,
			Y2 = y2,
			Stroke = DimBrush,
			StrokeThickness = thickness
		});
	}

	private void VgklsEvjaU7(Canvas canvas_0, double double_0, double double_1, string string_1, bool bool_8 = false)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_1,
			FontSize = 10.0,
			Foreground = DimTextBrush
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		if (bool_8)
		{
			textBlock.RenderTransformOrigin = new Point(0.5, 0.5);
			textBlock.RenderTransform = new RotateTransform(-90.0);
		}
		Canvas.SetLeft(textBlock, double_0 - desiredSize.Width / 2.0);
		Canvas.SetTop(textBlock, double_1 - desiredSize.Height / 2.0);
		canvas_0.Children.Add(textBlock);
	}

	private void Kh7ls4QjEX8(Canvas canvas_0, double double_0, double double_1, double double_2, string string_1)
	{
		AddLine(canvas_0, double_0, double_2, double_1, double_2);
		AddLine(canvas_0, double_0, double_2 - 4.0, double_0, double_2 + 4.0);
		AddLine(canvas_0, double_1, double_2 - 4.0, double_1, double_2 + 4.0);
		VgklsEvjaU7(canvas_0, (double_0 + double_1) / 2.0, double_2 + 10.0, string_1);
	}

	private void zaKlsoa1Wbs(Canvas canvas_0, double double_0, double double_1, double double_2, string string_1)
	{
		AddLine(canvas_0, double_0, double_1, double_0, double_2);
		AddLine(canvas_0, double_0 - 4.0, double_1, double_0 + 4.0, double_1);
		AddLine(canvas_0, double_0 - 4.0, double_2, double_0 + 4.0, double_2);
		VgklsEvjaU7(canvas_0, double_0 - 12.0, (double_1 + double_2) / 2.0, string_1, bool_8: true);
	}

	private void QCnlskHkqN9(Canvas canvas_0, double double_0, double double_1, double double_2, double double_3, string string_1)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		AddLine(canvas_0, double_0, double_1, double_2, double_3, 0.8);
		canvas_0.Children.Add(new System.Windows.Shapes.Ellipse
		{
			Width = 3.0,
			Height = 3.0,
			Fill = DimBrush
		}.eCalLCfPBZQ(double_0 - 1.5, double_1 - 1.5));
		TextBlock textBlock = new TextBlock
		{
			Text = string_1,
			FontSize = 10.0,
			Foreground = DimTextBrush
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double length = ((double_2 < double_0) ? (double_2 - desiredSize.Width - 2.0) : (double_2 + 2.0));
		Canvas.SetLeft(textBlock, length);
		Canvas.SetTop(textBlock, double_3 - desiredSize.Height / 2.0);
		canvas_0.Children.Add(textBlock);
	}

	private void AXplsAlF3SP()
	{
		dHOlUO2jT9K = new TrussActionHandler();
		q2glUq9Ile4 = ExternalEvent.Create(dHOlUO2jT9K);
		dHOlUO2jT9K.OnPickCompleted = (TrussPlacementInfo trussPlacementInfo_0) =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				OKXlsYQ4Amn(trussPlacementInfo_0);
			}));
		};
		dHOlUO2jT9K.OnGenerateCompleted = (bool bool_8, int int_3, string string_1, string string_2) =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				djAlstuaLK1(bool_8, int_3, string_1, string_2);
			}));
		};
		dHOlUO2jT9K.OnShopDrawingCompleted = (TrussShopDrawingResult trussShopDrawingResult_0) =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				jf9lHolwTct(trussShopDrawingResult_0);
			}));
		};
		dHOlUO2jT9K.OnDraftSceneExportCompleted = (string string_1) =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				btOlHE5SLOC(string_1);
			}));
		};
	}

	private void VgKlsFi90Dv(object sender, RoutedEventArgs e)
	{
		if (dHOlUO2jT9K != null && q2glUq9Ile4 != null)
		{
			dHOlUO2jT9K.Mode = TrussHandlerMode.PickTwoPoints;
			q2glUq9Ile4.Raise();
		}
	}

	private void OKXlsYQ4Amn(TrussPlacementInfo trussPlacementInfo_0)
	{
		if (trussPlacementInfo_0 != null)
		{
			sQ9lUWb9qBN.Px9lLIQUUvE(trussPlacementInfo_0.XFt, trussPlacementInfo_0.YFt, trussPlacementInfo_0.ZFt, trussPlacementInfo_0.RotationRad, trussPlacementInfo_0.SpanMm);
			lhClsWQLjpF();
			Cn7lsP49Gxd();
		}
	}

	private void vt7lsdDLdx6(object sender, RoutedEventArgs e)
	{
		sQ9lUWb9qBN.keKlLyZjLYK();
	}

	private void LZTlspyU7Zn(object sender, RoutedEventArgs e)
	{
		if (KZdlUSd5U4H == null)
		{
			MessageBox.Show("Không tìm thấy Document Revit đang mở!", "Lỗi Revit API", MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		if (dHOlUO2jT9K == null || q2glUq9Ile4 == null)
		{
			return;
		}
		string customTemplateOrFamilyPath = null;
		bool flag = new FilteredElementCollector(KZdlUSd5U4H).OfCategory(BuiltInCategory.OST_Truss).WhereElementIsElementType().Cast<FamilySymbol>()
			.Any((FamilySymbol s) => s.Family != null);
		string value = new TrussGenerator(KZdlUSd5U4H).rfCl9RRjyHq();
		if (!flag && string.IsNullOrEmpty(value))
		{
			if (MessageBox.Show("Dự án Revit chưa có Family Dàn Thép và công cụ chưa tự động tìm thấy tệp 'Metric Structural Trusses.rft' trên đĩa.\n\nBạn có muốn chọn tệp Template (.rft) hoặc Family Dàn Thép (.rfa) mẫu trên máy để nạp và khởi tạo không?", "Khởi Tạo Family Structural Trusses", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "Revit Template & Family (*.rft;*.rfa)|*.rft;*.rfa|All Files (*.*)|*.*",
				Title = "Chọn tệp Metric Structural Trusses.rft hoặc Family Dàn Thép mẫu"
			};
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			customTemplateOrFamilyPath = openFileDialog.FileName;
		}
		dHOlUO2jT9K.Mode = TrussHandlerMode.GenerateTruss;
		dHOlUO2jT9K.Nodes = sQ9lUWb9qBN.Nodes.ToList();
		dHOlUO2jT9K.Members = sQ9lUWb9qBN.Members.ToList();
		TrussActionHandler trussActionHandler2 = dHOlUO2jT9K;
		TrussPreset selectedPreset = sQ9lUWb9qBN.SelectedPreset;
		object obj;
		if (selectedPreset == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedPreset.Name;
			if (obj != null)
			{
				goto IL_0097;
			}
		}
		obj = sQ9lUWb9qBN.SelectedTemplate.ToString();
		goto IL_0097;
		IL_0097:
		trussActionHandler2.TrussName = (string)obj;
		dHOlUO2jT9K.CustomTemplateOrFamilyPath = customTemplateOrFamilyPath;
		dHOlUO2jT9K.HasPickedPlacement = sQ9lUWb9qBN.HasPickedPlacement;
		dHOlUO2jT9K.PlacementXFt = sQ9lUWb9qBN.PlacementXFt;
		dHOlUO2jT9K.PlacementYFt = sQ9lUWb9qBN.PlacementYFt;
		dHOlUO2jT9K.PlacementZFt = sQ9lUWb9qBN.PlacementZFt;
		dHOlUO2jT9K.PlacementRotationRad = sQ9lUWb9qBN.PlacementRotationRad;
		dHOlUO2jT9K.GussetPlateThickness = sQ9lUWb9qBN.GussetPlateThickness;
		dHOlUO2jT9K.GussetMemberClearanceGap = sQ9lUWb9qBN.GussetMemberClearanceGap;
		dHOlUO2jT9K.GussetEdgeClearanceGap = sQ9lUWb9qBN.GussetEdgeClearanceGap;
		dHOlUO2jT9K.GussetLapLength = sQ9lUWb9qBN.GussetLapLength;
		dHOlUO2jT9K.CreateGussetPlates = sQ9lUWb9qBN.CreateGussetPlates;
		dHOlUO2jT9K.GussetChordAttachment = sQ9lUWb9qBN.GussetChordAttachment;
		dHOlUO2jT9K.GussetEdgeProtrusionTop = sQ9lUWb9qBN.GussetEdgeProtrusionTop;
		dHOlUO2jT9K.GussetEdgeProtrusionBottom = sQ9lUWb9qBN.GussetEdgeProtrusionBottom;
		dHOlUO2jT9K.CustomJointsCache = sQ9lUWb9qBN.GussetJointsCache;
		q2glUq9Ile4.Raise();
	}

	private void djAlstuaLK1(bool bool_8, int int_3, string string_1, string string_2)
	{
		if (!bool_8 || !(string_1 == "Structural Trusses"))
		{
			if (bool_8)
			{
				MessageBox.Show($"Đối tượng đã được sinh dưới dạng {string_1} ({int_3} thanh kết cấu).\n\nChi tiết: {string_2}", "Thông Báo Sinh Mô Hình", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show("Không thể tạo đối tượng Dàn thép chuẩn Structural Trusses.\n\nChi tiết lỗi: " + string_2, "Cảnh Báo Lỗi Khởi Tạo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			MessageBox.Show($"Hoàn tất tạo Family Dàn Thép và khởi tạo đối tượng chuẩn Category Structural Trusses ({int_3} thanh) trong Revit!", "Thành Công - Structural Trusses", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void suvlszC6ttn()
	{
		if (TrussViewport3D != null)
		{
			TrussViewport3D.PartPicked += QqTlHnY3iSP;
		}
		if (MiniGussetViewport3D != null)
		{
			MiniGussetViewport3D.PartPicked += (string string_1) =>
			{
				MiniGussetViewport3D.jB3TlkIDnqo(string_1);
			};
		}
		if (TrussShopPreviewCanvas == null)
		{
			return;
		}
		TrussShopPreviewCanvas.TagsMoved += Ci5lHy34IfH;
		TrussShopPreviewCanvas.TagAnchorMoved += ksblHSRVbSS;
		TrussShopPreviewCanvas.DimsMoved += JcblHWjufkO;
		TrussShopPreviewCanvas.BlockMoved += OeYlH8lC02G;
		TrussShopPreviewCanvas.BlockSelected += (string string_1) =>
		{
			if (sQ9lUWb9qBN != null)
			{
				sQ9lUWb9qBN.ShopStatusText = "Đang chọn khung [" + string_1 + "]. Giữ chuột trái kéo để dời vị trí khung nhìn trên bản vẽ.";
			}
		};
		TrussShopPreviewCanvas.DeleteRequested += wMnlH5CdEdq;
		TrussShopPreviewCanvas.ManualDimsAdded += kLalHudMiHT;
		TrussShopPreviewCanvas.SectionCutAdded += FuTlH1tQfq8;
		TrussShopPreviewCanvas.ManualTagAdded += mTtlH7fWoNd;
		TrussShopPreviewCanvas.DimTextEditRequested += XuTlHOAb4Dr;
		TrussShopPreviewCanvas.TagTextEditRequested += zi3lHqBilP4;
		TrussShopPreviewCanvas.SelectionChanged += (int int_3) =>
		{
			if (int_3 > 0 && sQ9lUWb9qBN != null)
			{
				sQ9lUWb9qBN.ShopStatusText = $"Đang chọn {int_3} chú thích. Kéo khung chữ hoặc kéo chấm tròn xanh ở đầu mũi tên để dời chân Leader.";
			}
		};
	}

	private void i7OlHVPUhNi(bool bool_8 = false)
	{
		if (sQ9lUWb9qBN == null)
		{
			return;
		}
		try
		{
			if (MiniGussetViewport3D != null && sQ9lUWb9qBN.IsGussetPanel3DMode)
			{
				List<PartSolid> list_ = sQ9lUWb9qBN.AJalLdOjX3C(bool_32: true);
				MiniGussetViewport3D.U9TTloFwl5I(list_, string.Empty);
				if (bool_8)
				{
					MiniGussetViewport3D.jJDTlAtjKqx();
				}
			}
			if (TrussViewport3D == null || MainViewTabControl == null || ((Selector)MainViewTabControl).SelectedIndex != 2)
			{
				return;
			}
			List<PartSolid> list = sQ9lUWb9qBN.AJalLdOjX3C();
			TrussViewport3D.U9TTloFwl5I(list, f0jlUE6ghjv);
			if (bool_8)
			{
				TrussViewport3D.jJDTlAtjKqx();
			}
			if (Txt3DViewportStatus != null)
			{
				if (!sQ9lUWb9qBN.Is3DFullFrameMode)
				{
					TrussNodeData selectedGussetNode = sQ9lUWb9qBN.SelectedGussetNode;
					Txt3DViewportStatus.Text = $"3D Chi Tiết Nút J{selectedGussetNode?.Id ?? 1} ({sQ9lUWb9qBN.CurrentGussetJoint?.NodeType}): {list.Count} khối 3D (Thép góc kép 2L + Bản mã t={sQ9lUWb9qBN.GussetPlateThickness:0}mm + Đường hàn 3D).";
				}
				else
				{
					Txt3DViewportStatus.Text = $"3D Toàn Khung Dàn: {sQ9lUWb9qBN.Members.Count} thanh, {sQ9lUWb9qBN.Nodes.Count} nút ({list.Count} khối 3D). Click vào Bản mã nút để xem chi tiết nút đó.";
				}
			}
		}
		catch (Exception ex)
		{
			if (Txt3DViewportStatus != null)
			{
				Txt3DViewportStatus.Text = "Lỗi dựng mô hình 3D: " + ex.Message;
			}
		}
	}

	private void QqTlHnY3iSP(string string_1)
	{
		f0jlUE6ghjv = string_1 ?? string.Empty;
		TrussViewport3D?.jB3TlkIDnqo(f0jlUE6ghjv);
		if (string.IsNullOrEmpty(string_1) || sQ9lUWb9qBN == null)
		{
			return;
		}
		if (string_1.StartsWith("NODE:", StringComparison.OrdinalIgnoreCase))
		{
			if (!int.TryParse(string_1.Substring("NODE:".Length), out var j3VJJJm0ypa))
			{
				return;
			}
			TrussNodeData trussNodeData = sQ9lUWb9qBN.Nodes.FirstOrDefault((TrussNodeData n) => n.Id == j3VJJJm0ypa);
			if (trussNodeData != null)
			{
				sQ9lUWb9qBN.SelectedGussetNode = trussNodeData;
				if (Txt3DViewportStatus != null)
				{
					Txt3DViewportStatus.Text = $"Đã chọn Nút J{j3VJJJm0ypa} ({sQ9lUWb9qBN.CurrentGussetJoint?.NodeType}). Bấm '3D Chi Tiết Nút' hoặc 'Mở Chi Tiết 3D' để xem phóng to.";
				}
			}
		}
		else
		{
			if (!string_1.StartsWith("MEMBER:", StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			if (int.TryParse(string_1.Substring("MEMBER:".Length), out var qiNJJbYRyHD))
			{
				TrussMemberData trussMemberData = sQ9lUWb9qBN.Members.FirstOrDefault((TrussMemberData m) => m.Id == qiNJJbYRyHD);
				if (trussMemberData != null && Txt3DViewportStatus != null)
				{
					Txt3DViewportStatus.Text = $"Đang chọn Thanh M{trussMemberData.Id} [J{trussMemberData.StartNodeId}-J{trussMemberData.EndNodeId}] — Tiết diện: {trussMemberData.Profile?.Name} (L = {trussMemberData.LengthMm:F0} mm, KL = {trussMemberData.WeightKg:F2} kg).";
				}
			}
		}
	}

	private void mZilHsbJxC0(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null && sQ9lUWb9qBN.Nodes.Count != 0)
		{
			int index = (((sQ9lUWb9qBN.SelectedGussetNode != null) ? sQ9lUWb9qBN.Nodes.IndexOf(sQ9lUWb9qBN.SelectedGussetNode) : 0) - 1 + sQ9lUWb9qBN.Nodes.Count) % sQ9lUWb9qBN.Nodes.Count;
			sQ9lUWb9qBN.SelectedGussetNode = sQ9lUWb9qBN.Nodes[index];
			if (sQ9lUWb9qBN.Is3DNodeDetailMode)
			{
				TrussViewport3D?.jJDTlAtjKqx();
			}
		}
	}

	private void APblHHlng4L(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null && sQ9lUWb9qBN.Nodes.Count != 0)
		{
			int index = ((sQ9lUWb9qBN.SelectedGussetNode == null) ? 1 : sQ9lUWb9qBN.Nodes.IndexOf(sQ9lUWb9qBN.SelectedGussetNode)) % sQ9lUWb9qBN.Nodes.Count;
			sQ9lUWb9qBN.SelectedGussetNode = sQ9lUWb9qBN.Nodes[index];
			if (sQ9lUWb9qBN.Is3DNodeDetailMode)
			{
				TrussViewport3D?.jJDTlAtjKqx();
			}
		}
	}

	private void YDylHUTmWiE(object sender, RoutedEventArgs e)
	{
		TrussViewport3D?.zxsTlFouIJP("iso");
	}

	private void H50lHLMAS50(object sender, RoutedEventArgs e)
	{
		TrussViewport3D?.zxsTlFouIJP("front");
	}

	private void dJmlHCowuSI(object sender, RoutedEventArgs e)
	{
		TrussViewport3D?.zxsTlFouIJP("side");
	}

	private void dhalHiy8ggv(object sender, RoutedEventArgs e)
	{
		TrussViewport3D?.zxsTlFouIJP("top");
	}

	private void tV1lHeDmqkP(object sender, RoutedEventArgs e)
	{
		TrussViewport3D?.jJDTlAtjKqx();
	}

	private void dqBlHlKWI5n(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN == null || sQ9lUWb9qBN.Nodes.Count == 0)
		{
			return;
		}
		try
		{
			if (MJKlU4HN75v == null)
			{
				MJKlU4HN75v = new GcDraftingExportHandler();
				UV6lUohcd8y = ExternalEvent.Create(MJKlU4HN75v);
			}
			if (flMlUkkKqDY == null)
			{
				flMlUkkKqDY = new GcRevitIntegrationHandler();
				FmvlUArnwth = ExternalEvent.Create(flMlUkkKqDY);
			}
			TrussNodeData targetNode = sQ9lUWb9qBN.SelectedGussetNode ?? sQ9lUWb9qBN.Nodes.FirstOrDefault();
			ConnectionModel connectionModel_ = GussetConnectionModelBuilder.t6tlmqaFP6c(sQ9lUWb9qBN.W0clLYJ9Lsn(targetNode));
			GenericConnectionWindow genericConnectionWindow2 = new GenericConnectionWindow(MJKlU4HN75v, UV6lUohcd8y, flMlUkkKqDY, FmvlUArnwth);
			genericConnectionWindow2.iu2TjhM7uEh(KZdlUSd5U4H);
			if (genericConnectionWindow2.DataContext is GenericConnectionViewModel genericConnectionViewModel)
			{
				genericConnectionViewModel.FcwT9xNBcvA(connectionModel_, bool_10: true);
			}
			genericConnectionWindow2.Show();
			genericConnectionWindow2.Activate();
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, "Lỗi mở cửa sổ Chi Tiết Liên Kết 3D: " + ex.Message, "Chi tiết liên kết 3D", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void dsblHMob6Iv(bool bool_8 = false)
	{
		if (sQ9lUWb9qBN == null || TrussShopPreviewCanvas == null || (MainViewTabControl != null && ((Selector)MainViewTabControl).SelectedIndex != 3))
		{
			return;
		}
		try
		{
			sQ9lUWb9qBN.jG0lLpWhVjC();
			TrussShopPreviewCanvas.jC5TLyVUq44(sQ9lUWb9qBN.CurrentShopPage, bool_8);
		}
		catch (Exception ex)
		{
			sQ9lUWb9qBN.ShopStatusText = "Lỗi dựng bản vẽ 2D: " + ex.Message;
		}
	}

	private void c2jlH970XwM(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null && sQ9lUWb9qBN.ShopPreviewPages.Count != 0)
		{
			sQ9lUWb9qBN.ShopPageIndex = Math.Max(0, sQ9lUWb9qBN.ShopPageIndex - 1);
			TrussShopPreviewCanvas?.jC5TLyVUq44(sQ9lUWb9qBN.CurrentShopPage, bool_19: true);
		}
	}

	private void PYPlHxrwVi5(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null && sQ9lUWb9qBN.ShopPreviewPages.Count != 0)
		{
			sQ9lUWb9qBN.ShopPageIndex = Math.Min(sQ9lUWb9qBN.ShopPreviewPages.Count - 1, sQ9lUWb9qBN.ShopPageIndex + 1);
			TrussShopPreviewCanvas?.jC5TLyVUq44(sQ9lUWb9qBN.CurrentShopPage, bool_19: true);
		}
	}

	private void pGwlHmUR1ai(object sender, RoutedEventArgs e)
	{
		dsblHMob6Iv(bool_8: true);
	}

	private void aWalHjihKJH(object sender, RoutedEventArgs e)
	{
		TrussShopPreviewCanvas?.UHPTLW4mpda();
	}

	private void puwlHNNNbiH(DrawEditMode drawEditMode_0, Button? button_0)
	{
		if (TrussShopPreviewCanvas != null)
		{
			TrussShopPreviewCanvas.Mode = drawEditMode_0;
		}
		Button[] array = new Button[7]
		{
			(Button)BtnShopToolSelect,
			(Button)BtnShopToolDimH,
			(Button)BtnShopToolDimV,
			(Button)BtnShopToolTagWeld,
			(Button)BtnShopToolTagPlate,
			(Button)BtnShopToolSecH,
			(Button)BtnShopToolSecV
		};
		Style style = TryFindResource("PrimaryButtonStyle") as Style;
		Style style2 = TryFindResource("DefaultButtonStyle") as Style;
		Button[] array2 = array;
		foreach (Button button in array2)
		{
			if (button != null)
			{
				button.Style = ((button != button_0) ? style2 : style);
			}
		}
	}

	private void Up7lHchHHZT(object sender, RoutedEventArgs e)
	{
		puwlHNNNbiH(DrawEditMode.Select, (Button?)BtnShopToolSelect);
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.ShopStatusText = "Chế độ Chọn / Kéo: Kéo tiêu đề hình chiếu để dời khung nhìn; kéo chữ số Dim hoặc nhãn Tag để chỉnh vị trí.";
		}
	}

	private void M86lHTmXLhY(object sender, RoutedEventArgs e)
	{
		puwlHNNNbiH(DrawEditMode.DimH, (Button?)BtnShopToolDimH);
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.ShopStatusText = "Dim ngang: Click 2 điểm cần đo trên hình chiếu, Click lần 3 để đặt vị trí đường Dim (Esc để kết thúc).";
		}
	}

	private void yQKlH3okKOF(object sender, RoutedEventArgs e)
	{
		puwlHNNNbiH(DrawEditMode.DimV, (Button?)BtnShopToolDimV);
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.ShopStatusText = "Dim dọc: Click 2 điểm cần đo trên hình chiếu, Click lần 3 để đặt vị trí đường Dim (Esc để kết thúc).";
		}
	}

	private void b7rlHZQ79KU(object sender, RoutedEventArgs e)
	{
		puwlHNNNbiH(DrawEditMode.TagWeld, (Button?)BtnShopToolTagWeld);
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.ShopStatusText = "Tag đường hàn: Click điểm đầu mũi tên tại mối hàn, di chuột và Click lần 2 để đặt kệ chữ đường hàn.";
		}
	}

	private void smnlHPLYeAY(object sender, RoutedEventArgs e)
	{
		puwlHNNNbiH(DrawEditMode.TagPlate, (Button?)BtnShopToolTagPlate);
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.ShopStatusText = "Tag cấu kiện / bản mã: Click vào thanh hoặc bản mã trên hình chiếu, di chuột và Click lần 2 để đặt nhãn.";
		}
	}

	private void ywblHRdysNe(object sender, RoutedEventArgs e)
	{
		puwlHNNNbiH(DrawEditMode.SectionH, (Button?)BtnShopToolSecH);
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.ShopStatusText = "Cắt ngang: Click chọn vị trí cắt ngang trên hình chiếu, di chuột chọn hướng nhìn và Click lần 2 để tạo Mặt cắt.";
		}
	}

	private void pP7lHJec4px(object sender, RoutedEventArgs e)
	{
		puwlHNNNbiH(DrawEditMode.SectionV, (Button?)BtnShopToolSecV);
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.ShopStatusText = "Cắt dọc: Click chọn vị trí cắt dọc trên hình chiếu, di chuột chọn hướng nhìn và Click lần 2 để tạo Mặt cắt.";
		}
	}

	private void W0llHDStORm(object sender, RoutedEventArgs e)
	{
		TrussShopPreviewCanvas?.YFsTLFUR06R("L");
	}

	private void QuflHb7aYVM(object sender, RoutedEventArgs e)
	{
		TrussShopPreviewCanvas?.YFsTLFUR06R("T");
	}

	private void A9mlHvO0EOm(object sender, RoutedEventArgs e)
	{
		TrussShopPreviewCanvas?.YFsTLFUR06R("V");
	}

	private void a2PlHBJrFua(object sender, RoutedEventArgs e)
	{
		if (TrussShopPreviewCanvas != null && TrussShopPreviewCanvas.SelectedCount != 0)
		{
			wMnlH5CdEdq(TrussShopPreviewCanvas.Selected.ToList());
		}
	}

	private void DfrlHGrpsgJ(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.ElevationBlockOffsets.Clear();
			sQ9lUWb9qBN.bNWlLA4IDhw();
			dsblHMob6Iv(bool_8: true);
			sQ9lUWb9qBN.ShopStatusText = "Đã khôi phục toàn bộ vị trí Dim, Tag và bố cục khung nhìn mặc định.";
		}
	}

	private void F5plHhQyWup(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.IsSheetBrowserVisible = !sQ9lUWb9qBN.IsSheetBrowserVisible;
		}
	}

	private void QgDlHw8epSR(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.A6flCe9Tqal();
			dsblHMob6Iv(bool_8: true);
		}
	}

	private void iSolHQ2E3Su(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.mvilClyV1L4();
			dsblHMob6Iv(bool_8: true);
		}
	}

	private void H6IlH6776Lb(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.mxflCM6D48u();
			dsblHMob6Iv(bool_8: true);
		}
	}

	private void T9LlHrVYJpM(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.fcelCLFA4Mu();
			dsblHMob6Iv(bool_8: true);
		}
	}

	private void t8klHXcHQNX(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.b0llCC1Lunl();
			dsblHMob6Iv(bool_8: true);
		}
	}

	private void ksnlH0B8ypx(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.tZNlCiydURR(-1);
			dsblHMob6Iv(bool_8: true);
		}
	}

	private void mS2lH2IHgIo(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.tZNlCiydURR(1);
			dsblHMob6Iv(bool_8: true);
		}
	}

	private DrawingViewDef? OamlHf0Zdew(int int_3)
	{
		return sQ9lUWb9qBN?.CurrentShopPage?.Placements.FirstOrDefault((SheetViewPlacement p) => p.JiVT3QQGQI8 == int_3)?.uJWT3XIls78;
	}

	private ConnectionModel C7ClHI1pEev(int int_3)
	{
		if (sQ9lUWb9qBN != null)
		{
			SheetViewPlacement sheetViewPlacement = sQ9lUWb9qBN.CurrentShopPage?.Placements.FirstOrDefault((SheetViewPlacement p) => p.JiVT3QQGQI8 == int_3);
			if (sheetViewPlacement != null && !string.IsNullOrEmpty(sheetViewPlacement.lfqT36P49bV) && sheetViewPlacement.lfqT36P49bV.StartsWith("N", StringComparison.Ordinal))
			{
				int num = sheetViewPlacement.lfqT36P49bV.IndexOf('|');
				if (num > 1 && int.TryParse(sheetViewPlacement.lfqT36P49bV.Substring(1, num - 1), out var OLpJRqFkLOk))
				{
					TrussNodeData trussNodeData = sQ9lUWb9qBN.Nodes.FirstOrDefault((TrussNodeData n) => n.Id == OLpJRqFkLOk);
					if (trussNodeData != null)
					{
						return sQ9lUWb9qBN.W0clLYJ9Lsn(trussNodeData);
					}
				}
			}
			return sQ9lUWb9qBN.W0clLYJ9Lsn(sQ9lUWb9qBN.SelectedGussetNode);
		}
		return new ConnectionModel();
	}

	private void Ci5lHy34IfH(List<TagMoveOffset> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		foreach (TagMoveOffset m in list_0)
		{
			DrawingViewDef drawingViewDef = OamlHf0Zdew(m.GBpTLTyVRYy);
			if (drawingViewDef != null)
			{
				ManualTag manualTag = drawingViewDef.ManualTags?.FirstOrDefault((ManualTag x) => "MT|" + x.Id == m.Key);
				if (manualTag == null)
				{
					TagOverride orAddTag = drawingViewDef.GetOrAddTag(m.Key);
					orAddTag.Dx = Math.Round(m.Dx, 2);
					orAddTag.Dy = Math.Round(m.Dy, 2);
					orAddTag.Hidden = false;
				}
				else
				{
					manualTag.Dx = Math.Round(m.Dx, 2);
					manualTag.Dy = Math.Round(m.Dy, 2);
				}
			}
		}
		dsblHMob6Iv();
	}

	private void ksblHSRVbSS(TagAnchorMove tagAnchorMove_0)
	{
		if (tagAnchorMove_0 == null)
		{
			return;
		}
		DrawingViewDef drawingViewDef = OamlHf0Zdew(tagAnchorMove_0.m9MTLPyAsPi);
		if (drawingViewDef == null)
		{
			return;
		}
		ManualTag manualTag = drawingViewDef.ManualTags?.FirstOrDefault((ManualTag x) => "MT|" + x.Id == tagAnchorMove_0.Key);
		if (manualTag == null)
		{
			TagOverride orAddTag = drawingViewDef.GetOrAddTag(tagAnchorMove_0.Key);
			if (Math.Abs(orAddTag.Dx) < 1E-06 && Math.Abs(orAddTag.Dy) < 1E-06)
			{
				orAddTag.Dx = Math.Round(tagAnchorMove_0.tb8TLDfiFJy, 2);
				orAddTag.Dy = Math.Round(tagAnchorMove_0.IUSTLbZI8vh, 2);
			}
			orAddTag.AnchorDx = Math.Round(tagAnchorMove_0.erATLRAhP5j, 2);
			orAddTag.AnchorDy = Math.Round(tagAnchorMove_0.uAETLJQ9YoG, 2);
			orAddTag.Hidden = false;
		}
		else
		{
			if (Math.Abs(manualTag.Dx) < 1E-06 && Math.Abs(manualTag.Dy) < 1E-06)
			{
				manualTag.Dx = Math.Round(tagAnchorMove_0.tb8TLDfiFJy, 2);
				manualTag.Dy = Math.Round(tagAnchorMove_0.IUSTLbZI8vh, 2);
			}
			manualTag.AnchorDx = Math.Round(tagAnchorMove_0.erATLRAhP5j, 2);
			manualTag.AnchorDy = Math.Round(tagAnchorMove_0.uAETLJQ9YoG, 2);
		}
		dsblHMob6Iv();
	}

	private void JcblHWjufkO(List<DimMoveOffset> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		foreach (DimMoveOffset m in list_0)
		{
			DrawingViewDef drawingViewDef = OamlHf0Zdew(m.WjYTLGbgY1n);
			if (drawingViewDef == null)
			{
				continue;
			}
			if (!m.tObTLhMaDQI)
			{
				DimOverride orAddDim = drawingViewDef.GetOrAddDim(m.Key);
				orAddDim.Pos = Math.Round(m.pQLTLwBpk8n, 1);
				orAddDim.Hidden = false;
				continue;
			}
			ManualDim manualDim = drawingViewDef.ManualDims.FirstOrDefault((ManualDim x) => "M|" + x.Id == m.Key);
			if (manualDim != null)
			{
				manualDim.Pos = Math.Round(m.pQLTLwBpk8n, 1);
			}
		}
		dsblHMob6Iv();
	}

	private void OeYlH8lC02G(BlockMoveInfo blockMoveInfo_0)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (blockMoveInfo_0 == null || string.IsNullOrEmpty(blockMoveInfo_0.nlPTLrSGHvD) || sQ9lUWb9qBN == null)
		{
			return;
		}
		string nlPTLrSGHvD = blockMoveInfo_0.nlPTLrSGHvD;
		if (!sQ9lUWb9qBN.IsShopSingleNodeScope && (string.Equals(nlPTLrSGHvD, "__ELEV__", StringComparison.OrdinalIgnoreCase) || string.Equals(nlPTLrSGHvD, "__ISO3D__", StringComparison.OrdinalIgnoreCase) || string.Equals(nlPTLrSGHvD, "__BOM__", StringComparison.OrdinalIgnoreCase) || string.Equals(nlPTLrSGHvD, "__BOM_PLATES__", StringComparison.OrdinalIgnoreCase) || string.Equals(nlPTLrSGHvD, "__BOM_MEMBERS__", StringComparison.OrdinalIgnoreCase) || nlPTLrSGHvD.StartsWith("V|MẶT ĐỨNG TỔNG THỂ", StringComparison.OrdinalIgnoreCase) || nlPTLrSGHvD.StartsWith("V|PHỐI CẢNH 3D TRỤC ĐO", StringComparison.OrdinalIgnoreCase)))
		{
			sQ9lUWb9qBN.ElevationBlockOffsets.TryGetValue(nlPTLrSGHvD, out var value);
			sQ9lUWb9qBN.ElevationBlockOffsets[nlPTLrSGHvD] = new Point(Math.Round(value.X + blockMoveInfo_0.dt1TL0eOrTP, 2), Math.Round(value.Y + blockMoveInfo_0.P9BTL25vV9d, 2));
			dsblHMob6Iv();
			return;
		}
		DrawingSheetSettings sheet;
		if (nlPTLrSGHvD.StartsWith("N", StringComparison.Ordinal))
		{
			int num = nlPTLrSGHvD.IndexOf('|');
			if (num > 1 && int.TryParse(nlPTLrSGHvD.Substring(1, num - 1), out var r3CJR4oPP8h))
			{
				string key = nlPTLrSGHvD.Substring(num + 1);
				TrussNodeData targetNode = sQ9lUWb9qBN.Nodes.FirstOrDefault((TrussNodeData n) => n.Id == r3CJR4oPP8h);
				ConnectionModel connectionModel = sQ9lUWb9qBN.W0clLYJ9Lsn(targetNode);
				sheet = connectionModel.Sheet;
				if (sheet.BlockOffsets == null)
				{
					sheet.BlockOffsets = new Dictionary<string, V2>();
				}
				connectionModel.Sheet.BlockOffsets.TryGetValue(key, out var value2);
				connectionModel.Sheet.BlockOffsets[key] = new V2(Math.Round(value2.X + blockMoveInfo_0.dt1TL0eOrTP, 2), Math.Round(value2.Y + blockMoveInfo_0.P9BTL25vV9d, 2));
				dsblHMob6Iv();
				return;
			}
		}
		ConnectionModel connectionModel2 = sQ9lUWb9qBN.W0clLYJ9Lsn(sQ9lUWb9qBN.SelectedGussetNode);
		sheet = connectionModel2.Sheet;
		if (sheet.BlockOffsets == null)
		{
			sheet.BlockOffsets = new Dictionary<string, V2>();
		}
		connectionModel2.Sheet.BlockOffsets.TryGetValue(nlPTLrSGHvD, out var value3);
		connectionModel2.Sheet.BlockOffsets[nlPTLrSGHvD] = new V2(Math.Round(value3.X + blockMoveInfo_0.dt1TL0eOrTP, 2), Math.Round(value3.Y + blockMoveInfo_0.P9BTL25vV9d, 2));
		dsblHMob6Iv();
	}

	private void wMnlH5CdEdq(List<SheetAnnotationLayer> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		foreach (SheetAnnotationLayer k7SJRAJFNps in list_0)
		{
			DrawingViewDef drawingViewDef = OamlHf0Zdew(k7SJRAJFNps.hwDT3L0Xrdm);
			if (drawingViewDef == null)
			{
				continue;
			}
			if (k7SJRAJFNps.Kind != AnnItemKind.Dim)
			{
				if (!k7SJRAJFNps.jHJT3ifqYgH)
				{
					drawingViewDef.GetOrAddTag(k7SJRAJFNps.Key).Hidden = true;
					continue;
				}
				drawingViewDef.ManualTags?.RemoveAll((ManualTag x) => "MT|" + x.Id == k7SJRAJFNps.Key);
			}
			else if (!k7SJRAJFNps.jHJT3ifqYgH)
			{
				drawingViewDef.GetOrAddDim(k7SJRAJFNps.Key).Hidden = true;
			}
			else
			{
				drawingViewDef.ManualDims.RemoveAll((ManualDim x) => "M|" + x.Id == k7SJRAJFNps.Key);
			}
		}
		TrussShopPreviewCanvas?.swxTLS5MjBf();
		dsblHMob6Iv();
	}

	private void kLalHudMiHT(int int_3, List<V2[]> list_0, bool bool_8, double double_0)
	{
		DrawingViewDef drawingViewDef = OamlHf0Zdew(int_3);
		if (drawingViewDef == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		foreach (V2[] item in list_0)
		{
			drawingViewDef.ManualDims.Add(new ManualDim
			{
				X1 = Math.Round(item[0].X, 1),
				Y1 = Math.Round(item[0].Y, 1),
				X2 = Math.Round(item[1].X, 1),
				Y2 = Math.Round(item[1].Y, 1),
				Horizontal = bool_8,
				Pos = Math.Round(double_0, 1)
			});
		}
		dsblHMob6Iv();
	}

	private void FuTlH1tQfq8(int int_3, bool bool_8, double double_0, int int_4, double double_1)
	{
		if (sQ9lUWb9qBN == null)
		{
			return;
		}
		DrawingViewDef drawingViewDef = OamlHf0Zdew(int_3);
		if (drawingViewDef != null)
		{
			ConnectionModel connectionModel = C7ClHI1pEev(int_3);
			int value = Enumerable.Count(connectionModel.Views, (DrawingViewDef x) => x.IsSection) + 1;
			DrawingViewDef item = new DrawingViewDef
			{
				Name = $"MẶT CẮT {value}-{value}",
				Kind = ((!bool_8) ? ((int_4 < 0) ? DrawingViewKind.Right : DrawingViewKind.Left) : ((int_4 < 0) ? DrawingViewKind.Top : DrawingViewKind.Bottom)),
				Scale = drawingViewDef.Scale,
				IsSection = true,
				SectionPos = Math.Round(double_0, 1),
				SectionDepth = Math.Max(80.0, Math.Round(double_1, 1)),
				ParentViewName = drawingViewDef.Name,
				ShowDims = true,
				ShowTags = true,
				ShowHidden = sQ9lUWb9qBN.ShowNodeHiddenLines
			};
			connectionModel.Views.Add(item);
			puwlHNNNbiH(DrawEditMode.Select, (Button?)BtnShopToolSelect);
			dsblHMob6Iv();
		}
	}

	private void mTtlH7fWoNd(int int_3, bool bool_8, V2 v2_0, double double_0, double double_1)
	{
		DrawingViewDef drawingViewDef = OamlHf0Zdew(int_3);
		if (drawingViewDef != null && sQ9lUWb9qBN != null)
		{
			ConnectionModel connectionModel = C7ClHI1pEev(int_3);
			List<PartSolid> ilist_ = GussetConnectionModelBuilder.iIBlmOitrRg(connectionModel, out var list_);
			string text = ConnectionDrawingAnnotator.OHcTcqdEKsd(connectionModel, ilist_, list_, drawingViewDef, connectionModel.Sheet, v2_0, bool_8, 6.0);
			drawingViewDef.ManualTags.Add(new ManualTag
			{
				IsWeld = bool_8,
				AnchorX = Math.Round(v2_0.X, 1),
				AnchorY = Math.Round(v2_0.Y, 1),
				Dx = Math.Round(double_0, 2),
				Dy = Math.Round(double_1, 2),
				Text = text
			});
			puwlHNNNbiH(DrawEditMode.Select, (Button?)BtnShopToolSelect);
			dsblHMob6Iv();
		}
	}

	private void XuTlHOAb4Dr(SheetAnnotationLayer sheetAnnotationLayer_0)
	{
		DrawingViewDef drawingViewDef = OamlHf0Zdew(sheetAnnotationLayer_0.hwDT3L0Xrdm);
		if (drawingViewDef == null)
		{
			return;
		}
		SceneDimension? dim = sheetAnnotationLayer_0.Dim;
		object obj;
		if (dim == null)
		{
			obj = null;
		}
		else
		{
			obj = dim.Text;
			if (obj != null)
			{
				goto IL_003c;
			}
		}
		obj = string.Empty;
		goto IL_003c;
		IL_003c:
		string string_ = (string)obj;
		TrussTextInputDialog trussTextInputDialog2 = new TrussTextInputDialog("Sửa chữ kích thước", "Chữ hiển thị (để trống = số đo thật):", string_)
		{
			Owner = this
		};
		if (trussTextInputDialog2.ShowDialog() != true)
		{
			return;
		}
		if (sheetAnnotationLayer_0.jHJT3ifqYgH)
		{
			ManualDim manualDim = drawingViewDef.ManualDims.FirstOrDefault((ManualDim x) => "M|" + x.Id == sheetAnnotationLayer_0.Key);
			if (manualDim != null)
			{
				manualDim.Text = trussTextInputDialog2.Value;
			}
		}
		else
		{
			drawingViewDef.GetOrAddDim(sheetAnnotationLayer_0.Key).Text = trussTextInputDialog2.Value;
		}
		dsblHMob6Iv();
	}

	private void zi3lHqBilP4(SheetAnnotationLayer sheetAnnotationLayer_0)
	{
		DrawingViewDef drawingViewDef = OamlHf0Zdew(sheetAnnotationLayer_0.hwDT3L0Xrdm);
		if (drawingViewDef == null)
		{
			return;
		}
		TrussTextInputDialog trussTextInputDialog2 = new TrussTextInputDialog("Sửa nội dung nhãn", "Nội dung nhãn chi tiết / đường hàn:", sheetAnnotationLayer_0.Text)
		{
			Owner = this
		};
		if (trussTextInputDialog2.ShowDialog() != true || string.IsNullOrWhiteSpace(trussTextInputDialog2.Value))
		{
			return;
		}
		if (sheetAnnotationLayer_0.jHJT3ifqYgH)
		{
			ManualTag manualTag = drawingViewDef.ManualTags?.FirstOrDefault((ManualTag x) => "MT|" + x.Id == sheetAnnotationLayer_0.Key);
			if (manualTag != null)
			{
				manualTag.Text = trussTextInputDialog2.Value.Trim();
			}
		}
		else
		{
			drawingViewDef.GetOrAddTag(sheetAnnotationLayer_0.Key).Text = trussTextInputDialog2.Value.Trim();
		}
		dsblHMob6Iv();
	}

	private void WLIlHgTohF3(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN == null)
		{
			return;
		}
		try
		{
			List<DrawingSheetPage> list = sQ9lUWb9qBN.ShopPreviewPages;
			if (list == null || list.Count == 0)
			{
				list = sQ9lUWb9qBN.jG0lLpWhVjC();
			}
			if (list.Count == 0)
			{
				MessageBox.Show(this, "Chưa có trang bản vẽ 2D nào để xuất.", "Xuất AutoCAD", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			int frameScale = (int)Math.Max(1.0, Math.Round(sQ9lUWb9qBN.ShopGussetScale));
			string connectionName;
			if (sQ9lUWb9qBN.IsShopSingleNodeScope)
			{
				connectionName = $"NUT_J{sQ9lUWb9qBN.SelectedGussetNode?.Id ?? 1}";
			}
			else
			{
				connectionName = (string.IsNullOrWhiteSpace(sQ9lUWb9qBN.EtabsGroupName) ? "DAN_THEP" : sQ9lUWb9qBN.EtabsGroupName);
			}
			string shopStatusText = AutoCadComInterop.Export(list, frameScale, connectionName);
			sQ9lUWb9qBN.ShopStatusText = shopStatusText;
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, "Lỗi xuất AutoCAD: " + ex.Message, "Xuất AutoCAD", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void MJ4lHaXhq33(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN != null)
		{
			try
			{
				TrussNodeData targetNode = sQ9lUWb9qBN.SelectedGussetNode ?? sQ9lUWb9qBN.Nodes.FirstOrDefault();
				ConnectionModel connectionModel = sQ9lUWb9qBN.W0clLYJ9Lsn(targetNode);
				GussetConnectionModelBuilder.iIBlmOitrRg(connectionModel, out var list_, bool_0: true, bool_1: false);
				string shopStatusText = ConnectionBomBuilder.pFKTT7blxf6(connectionModel, list_, connectionModel.Sheet);
				sQ9lUWb9qBN.ShopStatusText = shopStatusText;
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "Lỗi xuất tách phôi Bản mã: " + ex.Message, "Tách phôi Bản mã", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void DbMlHKEBh9e(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN == null || dHOlUO2jT9K == null || q2glUq9Ile4 == null)
		{
			return;
		}
		if (KZdlUSd5U4H != null)
		{
			if (!It2lUgBbdln)
			{
				List<DrawingSheetPage> list = sQ9lUWb9qBN.ShopPreviewPages;
				if (list == null || list.Count == 0)
				{
					list = sQ9lUWb9qBN.jG0lLpWhVjC();
				}
				if (list.Count != 0)
				{
					It2lUgBbdln = true;
					dHOlUO2jT9K.DraftScenePages = list.ToList();
					dHOlUO2jT9K.DraftSceneScale = (int)Math.Max(1.0, Math.Round(sQ9lUWb9qBN.ShopGussetScale));
					TrussActionHandler trussActionHandler2 = dHOlUO2jT9K;
					string draftSceneTitle;
					if (sQ9lUWb9qBN.IsShopSingleNodeScope)
					{
						draftSceneTitle = $"NUT_J{sQ9lUWb9qBN.SelectedGussetNode?.Id ?? 1}";
					}
					else
					{
						draftSceneTitle = (string.IsNullOrWhiteSpace(sQ9lUWb9qBN.EtabsGroupName) ? $"DAN_{sQ9lUWb9qBN.SpanL / 1000.0:F0}M" : sQ9lUWb9qBN.EtabsGroupName);
					}
					trussActionHandler2.DraftSceneTitle = draftSceneTitle;
					dHOlUO2jT9K.DraftSceneSheetPrefix = sQ9lUWb9qBN.ShopSheetPrefix;
					dHOlUO2jT9K.DraftSceneCreateSheet = sQ9lUWb9qBN.ShopCreateSheet;
					dHOlUO2jT9K.Mode = TrussHandlerMode.ExportDraftScenePages;
					sQ9lUWb9qBN.ShopStatusText = "Đang xuất bản vẽ 2D sang Revit Drafting View & Sheet...";
					q2glUq9Ile4.Raise();
				}
				else
				{
					MessageBox.Show(this, "Chưa có trang bản vẽ 2D nào để xuất.", "Xuất Revit", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
			}
		}
		else
		{
			MessageBox.Show(this, "Chưa mở tài liệu Revit.", "Xuất Revit", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void btOlHE5SLOC(string string_1)
	{
		It2lUgBbdln = false;
		if (ShopDrawingButton != null)
		{
			((UIElement)ShopDrawingButton).IsEnabled = true;
		}
		if (sQ9lUWb9qBN != null && !string.IsNullOrWhiteSpace(string_1))
		{
			sQ9lUWb9qBN.ShopStatusText = string_1;
		}
		MessageBox.Show(this, string_1 ?? "Hoàn tất xuất bản vẽ Revit.", "Xuất Bản Vẽ Revit", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void gdElH4Adc9R(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN == null || dHOlUO2jT9K == null || q2glUq9Ile4 == null)
		{
			return;
		}
		if (MainViewTabControl == null || ((Selector)MainViewTabControl).SelectedIndex == 3)
		{
			if (KZdlUSd5U4H == null)
			{
				MessageBox.Show(this, "Chưa có tài liệu Revit đang mở.", "Bản vẽ chế tạo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else if (sQ9lUWb9qBN.Members == null || sQ9lUWb9qBN.Members.Count == 0)
			{
				MessageBox.Show(this, "Chưa có hình học dàn để vẽ.", "Bản vẽ chế tạo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				if (It2lUgBbdln)
				{
					return;
				}
				It2lUgBbdln = true;
				if (ShopDrawingButton != null)
				{
					((UIElement)ShopDrawingButton).IsEnabled = false;
				}
				try
				{
					dHOlUO2jT9K.ShopDrawingPayload = sQ9lUWb9qBN.lXClLF7xvIj();
					dHOlUO2jT9K.Mode = TrussHandlerMode.GenerateShopDrawing;
					q2glUq9Ile4.Raise();
				}
				catch (Exception ex)
				{
					It2lUgBbdln = false;
					if (ShopDrawingButton != null)
					{
						((UIElement)ShopDrawingButton).IsEnabled = true;
					}
					MessageBox.Show(this, "Lỗi chuẩn bị dữ liệu: " + ex.Message, "Bản vẽ chế tạo", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
			}
		}
		else
		{
			((Selector)MainViewTabControl).SelectedIndex = 3;
		}
	}

	private void jf9lHolwTct(TrussShopDrawingResult trussShopDrawingResult_0)
	{
		It2lUgBbdln = false;
		if (ShopDrawingButton != null)
		{
			((UIElement)ShopDrawingButton).IsEnabled = true;
		}
		if (trussShopDrawingResult_0 == null)
		{
			MessageBox.Show(this, "Không nhận được kết quả.", "Bản vẽ chế tạo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		string text = trussShopDrawingResult_0.Message ?? string.Empty;
		if (!string.IsNullOrEmpty(trussShopDrawingResult_0.LogPath))
		{
			text = text + "\n\nLog: " + trussShopDrawingResult_0.LogPath;
		}
		if (trussShopDrawingResult_0.Warnings.Count > 0)
		{
			text += "\n\nCảnh báo:";
			foreach (string item in trussShopDrawingResult_0.Warnings.Take(8))
			{
				text = text + "\n  • " + item;
			}
			if (trussShopDrawingResult_0.Warnings.Count > 8)
			{
				text += $"\n  … còn {trussShopDrawingResult_0.Warnings.Count - 8} cảnh báo nữa trong log.";
			}
		}
		MessageBox.Show(this, text, (!trussShopDrawingResult_0.Success) ? "Bản vẽ chế tạo — có lỗi" : "Bản vẽ chế tạo", MessageBoxButton.OK, trussShopDrawingResult_0.Success ? MessageBoxImage.Asterisk : MessageBoxImage.Hand);
	}

	private void JXPlHkJuqFP(object sender, RoutedEventArgs e)
	{
		try
		{
			string logFilePath = TrussShopDrawingGenerator.LogFilePath;
			if (!File.Exists(logFilePath))
			{
				MessageBox.Show(this, "Chưa có log — hãy tạo bản vẽ một lần.", "Log", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			Process.Start(new ProcessStartInfo(logFilePath)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, "Không mở được log: " + ex.Message, "Log", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void aAMlHA4coXE(object sender, SelectionChangedEventArgs e)
	{
		if (e.OriginalSource != MainViewTabControl || GeometryPanelScroll == null || AnalysisPanelScroll == null)
		{
			return;
		}
		int selectedIndex = ((Selector)MainViewTabControl).SelectedIndex;
		bool flag = selectedIndex == 1;
		((UIElement)GeometryPanelScroll).Visibility = (flag ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		((UIElement)AnalysisPanelScroll).Visibility = ((!flag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		switch (selectedIndex)
		{
		case 3:
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				dsblHMob6Iv(!RqflUKeoXD0);
				RqflUKeoXD0 = true;
			}), (DispatcherPriority)4, Array.Empty<object>());
			break;
		case 1:
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				if (!BSQlUdhkLUG)
				{
					mQwlHYT7qkQ();
					BSQlUdhkLUG = true;
				}
				MN2lUU7JM9M();
			}), (DispatcherPriority)4, Array.Empty<object>());
			break;
		case 2:
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				i7OlHVPUhNi(!wKUlUav510y);
				wKUlUav510y = true;
			}), (DispatcherPriority)4, Array.Empty<object>());
			break;
		}
	}

	private void h0ZlHFQFxst(object sender, MouseWheelEventArgs e)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform d96lLn3Nuh = D96lLn3Nuh1;
		TranslateTransform xUPlLsq3LUT = XUPlLsq3LUT;
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = d96lLn3Nuh.ScaleX * num;
		if (num2 >= 0.005 && !(num2 > 500.0))
		{
			Point position = e.GetPosition((UIElement)sender);
			double num3 = (position.X - xUPlLsq3LUT.X) / d96lLn3Nuh.ScaleX;
			double num4 = (position.Y - xUPlLsq3LUT.Y) / d96lLn3Nuh.ScaleY;
			d96lLn3Nuh.ScaleX = num2;
			d96lLn3Nuh.ScaleY = num2;
			xUPlLsq3LUT.X = position.X - num3 * num2;
			xUPlLsq3LUT.Y = position.Y - num4 * num2;
			MN2lUU7JM9M();
		}
	}

	private void mQwlHYT7qkQ()
	{
		if (sQ9lUWb9qBN != null && sQ9lUWb9qBN.Nodes.Count != 0)
		{
			double num = sQ9lUWb9qBN.Nodes.Min((TrussNodeData n) => n.X);
			double num2 = sQ9lUWb9qBN.Nodes.Max((TrussNodeData n) => n.X);
			double num3 = sQ9lUWb9qBN.Nodes.Min((TrussNodeData n) => n.Y);
			double num4 = sQ9lUWb9qBN.Nodes.Max((TrussNodeData n) => n.Y);
			double num5 = Math.Max(1000.0, num2 - num);
			double num6 = Math.Max(1000.0, num4 - num3);
			double num7 = ((!(((FrameworkElement)AnalysisCanvas).ActualWidth <= 0.0)) ? ((FrameworkElement)AnalysisCanvas).ActualWidth : 800.0);
			double num8 = ((((FrameworkElement)AnalysisCanvas).ActualHeight <= 0.0) ? 500.0 : ((FrameworkElement)AnalysisCanvas).ActualHeight);
			double num9 = Math.Min(num7 * 0.72 / num5, num8 * 0.72 / num6);
			if (num9 <= 0.0)
			{
				num9 = 0.03;
			}
			D96lLn3Nuh1.ScaleX = num9;
			D96lLn3Nuh1.ScaleY = num9;
			double num10 = (num + num2) / 2.0;
			double num11 = (0.0 - (num3 + num4)) / 2.0;
			XUPlLsq3LUT.X = num7 / 2.0 - num10 * num9;
			XUPlLsq3LUT.Y = num8 / 2.0 - num11 * num9;
		}
	}

	private void RJllHdgOwk8(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		xHelUFjqrvv = true;
		EFFlUYuSvSt = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
		if (sQ9lUWb9qBN == null)
		{
			return;
		}
		bool flag = (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2;
		Point position = e.GetPosition((IInputElement)AnalysisCanvas);
		TrussNodeData trussNodeData = R6ylUngSd1k(position);
		if (trussNodeData == null)
		{
			string text = dnslUsjyfvj(position);
			if (text != null)
			{
				sQ9lUWb9qBN.rwYlC3kYcXJ(text, flag);
			}
			else if (!flag)
			{
				sQ9lUWb9qBN.aH8lCDsNtgB();
			}
		}
		else
		{
			sQ9lUWb9qBN.vBGlCT3Qx4I(trussNodeData.Key, flag);
		}
	}

	private void YTUlHpeq9JF(object sender, MouseButtonEventArgs e)
	{
		xHelUFjqrvv = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void VAYlHtnigSp(object sender, MouseEventArgs e)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (!JuAlUpcFfON || XpwlUz9NCbW == null)
		{
			if (xHelUFjqrvv)
			{
				Point position = e.GetPosition((UIElement)sender);
				Vector val = position - EFFlUYuSvSt;
				XUPlLsq3LUT.X += val.X;
				XUPlLsq3LUT.Y += val.Y;
				EFFlUYuSvSt = position;
			}
		}
		else
		{
			Point position2 = e.GetPosition((IInputElement)AnalysisCanvas);
			double length = Math.Min(position2.X, xhblUtiK6oS.X);
			double length2 = Math.Min(position2.Y, xhblUtiK6oS.Y);
			Canvas.SetLeft(XpwlUz9NCbW, length);
			Canvas.SetTop(XpwlUz9NCbW, length2);
			XpwlUz9NCbW.Width = Math.Abs(position2.X - xhblUtiK6oS.X);
			XpwlUz9NCbW.Height = Math.Abs(position2.Y - xhblUtiK6oS.Y);
		}
	}

	private void M6rlHz36H0R(object sender, MouseButtonEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (sQ9lUWb9qBN != null)
		{
			JuAlUpcFfON = true;
			xhblUtiK6oS = e.GetPosition((IInputElement)AnalysisCanvas);
			((UIElement)sender).CaptureMouse();
			double num = D96lLn3Nuh1.ScaleX;
			if (!(num > 0.001))
			{
				num = 1.0;
			}
			XpwlUz9NCbW = new System.Windows.Shapes.Rectangle
			{
				Stroke = Hw4lsrYGEkk("WarningBrush", (System.Windows.Media.Color)ColorConverter.ConvertFromString("#FFA726")),
				StrokeThickness = 1.2 / num,
				StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(30, byte.MaxValue, 167, 38))
			};
			Canvas.SetLeft(XpwlUz9NCbW, xhblUtiK6oS.X);
			Canvas.SetTop(XpwlUz9NCbW, xhblUtiK6oS.Y);
			((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(XpwlUz9NCbW);
		}
	}

	private void ROGlUVmcTY0(object sender, MouseButtonEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Invalid comparison between Unknown and I4
		if (!JuAlUpcFfON)
		{
			return;
		}
		JuAlUpcFfON = false;
		((UIElement)sender).ReleaseMouseCapture();
		Point position = e.GetPosition((IInputElement)AnalysisCanvas);
		if (XpwlUz9NCbW != null)
		{
			((System.Windows.Controls.Panel)AnalysisCanvas).Children.Remove(XpwlUz9NCbW);
		}
		XpwlUz9NCbW = null;
		if (sQ9lUWb9qBN != null)
		{
			double num = Math.Min(xhblUtiK6oS.X, position.X);
			double num2 = Math.Max(xhblUtiK6oS.X, position.X);
			double num3 = Math.Min(0.0 - xhblUtiK6oS.Y, 0.0 - position.Y);
			double num4 = Math.Max(0.0 - xhblUtiK6oS.Y, 0.0 - position.Y);
			if (num2 - num >= 3.0 || !(num4 - num3 < 3.0))
			{
				bool bool_ = (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2;
				sQ9lUWb9qBN.KealCZdatOF(num, num2, num3, num4, bool_);
			}
		}
	}

	private TrussNodeData R6ylUngSd1k(Point point_3)
	{
		if (sQ9lUWb9qBN?.Nodes == null || sQ9lUWb9qBN.Nodes.Count == 0)
		{
			return null;
		}
		double num = D96lLn3Nuh1.ScaleX;
		if (num <= 0.0)
		{
			num = 1.0;
		}
		double x = point_3.X;
		double num2 = 0.0 - point_3.Y;
		double num3 = 25.0 / num;
		TrussNodeData result = null;
		double num4 = double.MaxValue;
		foreach (TrussNodeData node in sQ9lUWb9qBN.Nodes)
		{
			if (!string.IsNullOrEmpty(node.Key))
			{
				double num5 = Math.Sqrt((node.X - x) * (node.X - x) + (node.Y - num2) * (node.Y - num2));
				if (num5 <= num3 && num5 < num4)
				{
					num4 = num5;
					result = node;
				}
			}
		}
		return result;
	}

	private string dnslUsjyfvj(Point point_3)
	{
		if (sQ9lUWb9qBN?.Members != null && sQ9lUWb9qBN.Members.Count != 0)
		{
			double num = D96lLn3Nuh1.ScaleX;
			if (!(num > 0.0))
			{
				num = 1.0;
			}
			double x = point_3.X;
			double double_ = 0.0 - point_3.Y;
			double num2 = 12.0 / num;
			Dictionary<int, TrussNodeData> dictionary = sQ9lUWb9qBN.Nodes.ToDictionary((TrussNodeData n) => n.Id);
			string result = null;
			double num3 = double.MaxValue;
			{
				foreach (TrussMemberData member in sQ9lUWb9qBN.Members)
				{
					if (dictionary.TryGetValue(member.StartNodeId, out var value) && dictionary.TryGetValue(member.EndNodeId, out var value2))
					{
						double num4 = Uw7lUH4OuNa(x, double_, value.X, value.Y, value2.X, value2.Y);
						if (num4 <= num2 && num4 < num3)
						{
							num3 = num4;
							result = TrussMemberKeyHelper.SLHlZ7yhOJH(value.Key, value2.Key);
						}
					}
				}
				return result;
			}
		}
		return null;
	}

	private static double Uw7lUH4OuNa(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		double num = double_4 - double_2;
		double num2 = double_5 - double_3;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double num4 = ((double_0 - double_2) * num + (double_1 - double_3) * num2) / num3;
			if (!(num4 >= 0.0))
			{
				num4 = 0.0;
			}
			if (!(num4 <= 1.0))
			{
				num4 = 1.0;
			}
			double num5 = double_2 + num * num4;
			double num6 = double_3 + num2 * num4;
			return Math.Sqrt((double_0 - num5) * (double_0 - num5) + (double_1 - num6) * (double_1 - num6));
		}
		return Math.Sqrt((double_0 - double_2) * (double_0 - double_2) + (double_1 - double_3) * (double_1 - double_3));
	}

	internal void MN2lUU7JM9M()
	{
		try
		{
			if (AnalysisCanvas == null || sQ9lUWb9qBN == null)
			{
				return;
			}
			((System.Windows.Controls.Panel)AnalysisCanvas).Children.Clear();
			XpwlUz9NCbW = null;
			ObservableCollection<TrussNodeData> nodes = sQ9lUWb9qBN.Nodes;
			if (nodes == null || nodes.Count == 0)
			{
				return;
			}
			double num = D96lLn3Nuh1.ScaleX;
			if (!(num > 0.001))
			{
				num = 1.0;
			}
			Dictionary<int, TrussNodeData> bbLJRdUKDWH = nodes.ToDictionary((TrussNodeData n) => n.Id);
			TrussLoadModel analysis = sQ9lUWb9qBN.Analysis;
			string text = sQ9lUWb9qBN.ActivePattern?.Name;
			double double_ = nodes.Average((TrussNodeData n) => n.X);
			double double_2 = 0.0 - nodes.Average((TrussNodeData n) => n.Y);
			Brush brush = Hw4lsrYGEkk("TextPrimaryBrush", Colors.White);
			Brush brush2 = Hw4lsrYGEkk("TextSecondaryBrush", (System.Windows.Media.Color)ColorConverter.ConvertFromString("#9E9E9E"));
			Brush brush3 = Hw4lsrYGEkk("WarningBrush", (System.Windows.Media.Color)ColorConverter.ConvertFromString("#FFA726"));
			Brush brush4 = Hw4lsrYGEkk("ErrorBrush", (System.Windows.Media.Color)ColorConverter.ConvertFromString("#EF5350"));
			Brush brush_ = Hw4lsrYGEkk("SuccessBrush", (System.Windows.Media.Color)ColorConverter.ConvertFromString("#66BB6A"));
			foreach (TrussMemberData member in sQ9lUWb9qBN.Members)
			{
				if (!bbLJRdUKDWH.TryGetValue(member.StartNodeId, out var value) || !bbLJRdUKDWH.TryGetValue(member.EndNodeId, out var value2))
				{
					continue;
				}
				string text2 = TrussMemberKeyHelper.SLHlZ7yhOJH(value.Key, value2.Key);
				bool flag = text2 != null && sQ9lUWb9qBN.jAClCcZDkwF(text2);
				((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = value.X,
					Y1 = 0.0 - value.Y,
					X2 = value2.X,
					Y2 = 0.0 - value2.Y,
					Stroke = ((!flag) ? FyMls0oYiBL(member.Type) : brush3),
					StrokeThickness = ((!flag) ? 2.0 : 3.5) / num
				});
				if ((member.Type != TrussMemberType.VerticalWeb && member.Type != TrussMemberType.DiagonalWeb) ? sQ9lUWb9qBN.ReleaseChordEnds : sQ9lUWb9qBN.ReleaseWebEnds)
				{
					double num2 = value2.X - value.X;
					double num3 = 0.0 - value2.Y + value.Y;
					double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
					if (num4 > 1E-06)
					{
						double num5 = Math.Min(12.0 / num, num4 * 0.2);
						vExlULYYt9F(value.X + num2 / num4 * num5, 0.0 - value.Y + num3 / num4 * num5, num, brush2);
						vExlULYYt9F(value2.X - num2 / num4 * num5, 0.0 - value2.Y - num3 / num4 * num5, num, brush2);
					}
				}
			}
			foreach (TrussMemberLoad HwbJRt7P6F9 in analysis.MemberLoads)
			{
				if (!HwbJRt7P6F9.IsOrphan && HwbJRt7P6F9.HasValue && !(HwbJRt7P6F9.PatternName != text))
				{
					TrussMemberData trussMemberData = sQ9lUWb9qBN.Members.FirstOrDefault((TrussMemberData x) => TrussMemberKeyHelper.vlLlZOC6tlF(x, bbLJRdUKDWH) == HwbJRt7P6F9.MemberKey);
					if (trussMemberData != null && bbLJRdUKDWH.TryGetValue(trussMemberData.StartNodeId, out var value3) && bbLJRdUKDWH.TryGetValue(trussMemberData.EndNodeId, out var value4))
					{
						hgelUe5GWhn(value3, value4, HwbJRt7P6F9, num, YtslUMPpH6B(text));
					}
				}
			}
			Dictionary<string, TrussNodeData> dictionary = nodes.Where((TrussNodeData n) => n.Key != null).ToDictionary((TrussNodeData n) => n.Key, StringComparer.Ordinal);
			foreach (TrussSupport support in analysis.Supports)
			{
				if (!support.IsOrphan && support.Type != TrussSupportType.None && dictionary.TryGetValue(support.NodeKey, out var value5))
				{
					qM6lUCaHcBb(value5, support, num, brush_, brush);
				}
			}
			Brush brush_2 = YtslUMPpH6B(text);
			foreach (TrussNodalLoad nodalLoad in analysis.NodalLoads)
			{
				if (!(nodalLoad.PatternName != text) && nodalLoad.HasValue && !nodalLoad.IsOrphan && dictionary.TryGetValue(nodalLoad.NodeKey, out var value6))
				{
					k7ulUi3YeSv(value6, nodalLoad, num, brush_2, double_, double_2);
				}
			}
			HashSet<string> hashSet = new HashSet<string>(from l in analysis.NodalLoads
				where l.IsOrphan
				select l.NodeKey ?? string.Empty, StringComparer.Ordinal);
			foreach (TrussNodeData item in nodes)
			{
				bool flag2 = sQ9lUWb9qBN.IsNodeSelected(item.Key);
				bool flag3 = item.Key != null && hashSet.Contains(item.Key);
				double num6 = (flag2 ? 7.0 : 5.0) / num;
				System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
				{
					Width = num6 * 2.0,
					Height = num6 * 2.0,
					Fill = (flag2 ? brush3 : (flag3 ? brush4 : Hw4lsrYGEkk("PrimaryBrush", (System.Windows.Media.Color)ColorConverter.ConvertFromString("#00E5FF")))),
					Stroke = (flag2 ? brush : null),
					StrokeThickness = (flag2 ? (1.5 / num) : 0.0)
				};
				Canvas.SetLeft(element, item.X - num6);
				Canvas.SetTop(element, 0.0 - item.Y - num6);
				((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(element);
				AddText($"J{item.Id}", item.X + 8.0 / num, 0.0 - item.Y - 20.0 / num, 10.5 / num, brush);
				AddText(item.Key ?? "?", item.X + 8.0 / num, 0.0 - item.Y - 8.0 / num, 8.5 / num, brush2);
			}
		}
		catch
		{
		}
	}

	private void vExlULYYt9F(double double_0, double double_1, double double_2, Brush brush_0)
	{
		double num = 3.5 / double_2;
		System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
		{
			Width = num * 2.0,
			Height = num * 2.0,
			Stroke = brush_0,
			StrokeThickness = 1.0 / double_2,
			Fill = Brushes.Transparent
		};
		Canvas.SetLeft(element, double_0 - num);
		Canvas.SetTop(element, double_1 - num);
		((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(element);
	}

	private void qM6lUCaHcBb(TrussNodeData trussNodeData_0, TrussSupport trussSupport_0, double double_0, Brush brush_0, Brush brush_1)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		double x = trussNodeData_0.X;
		double num = 0.0 - trussNodeData_0.Y;
		double num2 = 26.0 / double_0;
		double num3 = 15.0 / double_0;
		double strokeThickness = 1.6 / double_0;
		if (trussSupport_0.Type != TrussSupportType.Fixed)
		{
			bool flag = trussSupport_0.Type == TrussSupportType.Pinned;
			Polygon element = new Polygon
			{
				Points = new PointCollection
				{
					new Point(x, num),
					new Point(x - num3, num + num2),
					new Point(x + num3, num + num2)
				},
				Stroke = brush_0,
				StrokeThickness = strokeThickness,
				Fill = ((!flag) ? Brushes.Transparent : brush_0)
			};
			((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(element);
			if (trussSupport_0.Type != TrussSupportType.RollerX)
			{
				((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = x - num3,
					Y1 = num + num2,
					X2 = x + num3,
					Y2 = num + num2,
					Stroke = brush_0,
					StrokeThickness = strokeThickness
				});
			}
			else
			{
				double num4 = 4.0 / double_0;
				double[] array = new double[2]
				{
					(0.0 - num3) * 0.5,
					num3 * 0.5
				};
				foreach (double num5 in array)
				{
					System.Windows.Shapes.Ellipse element2 = new System.Windows.Shapes.Ellipse
					{
						Width = num4 * 2.0,
						Height = num4 * 2.0,
						Stroke = brush_0,
						StrokeThickness = strokeThickness,
						Fill = Brushes.Transparent
					};
					Canvas.SetLeft(element2, x + num5 - num4);
					Canvas.SetTop(element2, num + num2 + num4 - num4);
					((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(element2);
				}
				((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = x - num3,
					Y1 = num + num2 + 8.0 / double_0,
					X2 = x + num3,
					Y2 = num + num2 + 8.0 / double_0,
					Stroke = brush_0,
					StrokeThickness = strokeThickness
				});
			}
			if (trussSupport_0.Type == TrussSupportType.Custom)
			{
				AddText("[" + trussSupport_0.DofText + "]", x + num3 + 3.0 / double_0, num + num2, 8.5 / double_0, brush_1);
			}
		}
		else
		{
			((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = x - num3,
				Y1 = num,
				X2 = x + num3,
				Y2 = num,
				Stroke = brush_0,
				StrokeThickness = 3.0 / double_0
			});
			for (double num6 = 0.0 - num3; num6 <= num3; num6 += num3 / 3.0)
			{
				((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = x + num6,
					Y1 = num,
					X2 = x + num6 - 7.0 / double_0,
					Y2 = num + 9.0 / double_0,
					Stroke = brush_0,
					StrokeThickness = strokeThickness
				});
			}
		}
	}

	private void k7ulUi3YeSv(TrussNodeData trussNodeData_0, TrussNodalLoad trussNodalLoad_0, double double_0, Brush brush_0, double double_1, double double_2)
	{
		double x = trussNodeData_0.X;
		double num = 0.0 - trussNodeData_0.Y;
		double num2 = 45.0 / double_0;
		if (!(Math.Abs(trussNodalLoad_0.Fz) <= 1E-09))
		{
			bool flag;
			double num3 = ((!(flag = trussNodalLoad_0.Fz < 0.0)) ? (num + num2) : (num - num2));
			vHmlUl2y6W7(x, num3, x, num, double_0, brush_0);
			AddText($"P = {Math.Abs(trussNodalLoad_0.Fz):F2} kN", x + 5.0 / double_0, num3 - (flag ? 12.0 : (-2.0)) / double_0, 10.0 / double_0, brush_0);
		}
		if (!(Math.Abs(trussNodalLoad_0.Fx) <= 1E-09))
		{
			double num4 = ((trussNodalLoad_0.Fx > 0.0) ? (x - num2) : (x + num2));
			vHmlUl2y6W7(num4, num, x, num, double_0, brush_0);
			AddText($"H = {Math.Abs(trussNodalLoad_0.Fx):F2} kN", num4, num - 14.0 / double_0, 10.0 / double_0, brush_0);
		}
		if (Math.Abs(trussNodalLoad_0.My) > 1E-09)
		{
			double num5 = 18.0 / double_0;
			System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
			{
				Width = num5 * 2.0,
				Height = num5 * 2.0,
				Stroke = brush_0,
				StrokeThickness = 1.6 / double_0,
				Fill = Brushes.Transparent,
				StrokeDashArray = new DoubleCollection { 3.0, 2.0 }
			};
			Canvas.SetLeft(element, x - num5);
			Canvas.SetTop(element, num - num5);
			((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(element);
			AddText($"M = {trussNodalLoad_0.My:F2} kNm", x + num5, num - num5, 9.5 / double_0, brush_0);
		}
	}

	private void hgelUe5GWhn(TrussNodeData trussNodeData_0, TrussNodeData trussNodeData_1, TrussMemberLoad trussMemberLoad_0, double double_0, Brush brush_0)
	{
		double x = trussNodeData_0.X;
		double num = 0.0 - trussNodeData_0.Y;
		double x2 = trussNodeData_1.X;
		double num2 = 0.0 - trussNodeData_1.Y;
		double num3 = x2 - x;
		double num4 = num2 - num;
		if (Math.Sqrt(num3 * num3 + num4 * num4) >= 1E-06)
		{
			double num5 = 26.0 / double_0;
			((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = x,
				Y1 = num - num5,
				X2 = x2,
				Y2 = num2 - num5,
				Stroke = brush_0,
				StrokeThickness = 1.4 / double_0
			});
			for (int i = 0; i <= 5; i++)
			{
				double num6 = (double)i / 5.0;
				double num7 = x + num3 * num6;
				double num8 = num + num4 * num6;
				vHmlUl2y6W7(num7, num8 - num5, num7, num8, double_0, brush_0);
			}
			AddText($"w = {trussMemberLoad_0.W1:F2} kN/m", (x + x2) / 2.0, (num + num2) / 2.0 - num5 - 14.0 / double_0, 10.0 / double_0, brush_0);
		}
	}

	private void vHmlUl2y6W7(double double_0, double double_1, double double_2, double double_3, double double_4, Brush brush_0)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(new System.Windows.Shapes.Line
		{
			X1 = double_0,
			Y1 = double_1,
			X2 = double_2,
			Y2 = double_3,
			Stroke = brush_0,
			StrokeThickness = 1.6 / double_4
		});
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1E-06)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = 0.0 - num5;
			double num7 = num4;
			double num8 = 9.0 / double_4;
			double num9 = 4.0 / double_4;
			((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(new Polygon
			{
				Points = new PointCollection
				{
					new Point(double_2, double_3),
					new Point(double_2 - num4 * num8 + num6 * num9, double_3 - num5 * num8 + num7 * num9),
					new Point(double_2 - num4 * num8 - num6 * num9, double_3 - num5 * num8 - num7 * num9)
				},
				Fill = brush_0
			});
		}
	}

	private void AddText(string text, double x, double y, double fontSize, Brush brush)
	{
		if (fontSize > 0.01)
		{
			TextBlock element = new TextBlock
			{
				Text = text,
				FontSize = fontSize,
				Foreground = brush
			};
			Canvas.SetLeft(element, x);
			Canvas.SetTop(element, y);
			((System.Windows.Controls.Panel)AnalysisCanvas).Children.Add(element);
		}
	}

	private Brush YtslUMPpH6B(string string_1)
	{
		TrussLoadPattern trussLoadPattern = sQ9lUWb9qBN?.Analysis?.Patterns?.FirstOrDefault((TrussLoadPattern x) => x.Name == string_1);
		if (trussLoadPattern != null && !string.IsNullOrEmpty(trussLoadPattern.DisplayColorHex))
		{
			try
			{
				return new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(trussLoadPattern.DisplayColorHex));
			}
			catch
			{
			}
		}
		return Hw4lsrYGEkk("WarningBrush", (System.Windows.Media.Color)ColorConverter.ConvertFromString("#FFA726"));
	}

	private void pIjlU9Bey6G(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN == null)
		{
			return;
		}
		if (!sQ9lUWb9qBN.ugilCE711Dh(out var string_))
		{
			sQ9lUWb9qBN.EtabsExportIsError = true;
			sQ9lUWb9qBN.EtabsExportStatus = string_;
			MessageBox.Show(this, string_, "Chưa xuất được sang ETABS", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		EtabsExportOptions etabsExportOptions2 = new EtabsExportOptions
		{
			CreateNewModel = sQ9lUWb9qBN.EtabsCreateNew,
			AttachPid = (sQ9lUWb9qBN.SelectedEtabsInstance?.Pid ?? (-1)),
			MaterialGrade = sQ9lUWb9qBN.EtabsMaterialGrade,
			GroupName = p8tlUjRCIT9(sQ9lUWb9qBN.EtabsGroupName),
			CreateCombos = sQ9lUWb9qBN.EtabsCreateCombos,
			UsePickedPlacement = (sQ9lUWb9qBN.EtabsUsePickedPlacement && sQ9lUWb9qBN.HasPickedPlacement)
		};
		if (!etabsExportOptions2.CreateNewModel)
		{
			if (etabsExportOptions2.AttachPid <= 0)
			{
				MessageBox.Show(this, "Chưa chọn phiên ETABS nào. Bấm ⟳ để quét lại các ETABS đang chạy.", "Xuất sang ETABS", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			if (MessageBox.Show(this, "Sẽ thêm dàn vào mô hình ETABS đang mở.\n\nNếu mô hình đó đã phân tích (đang khoá), thao tác này sẽ MỞ KHOÁ và XOÁ TOÀN BỘ KẾT QUẢ PHÂN TÍCH hiện có.\n\nTiếp tục?", "Xác nhận thêm vào mô hình đang mở", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
			{
				return;
			}
		}
		sQ9lUWb9qBN.EtabsExportBusy = true;
		sQ9lUWb9qBN.EtabsExportIsError = false;
		sQ9lUWb9qBN.EtabsExportStatus = "Đang xuất sang ETABS…";
		Mouse.OverrideCursor = Cursors.Wait;
		try
		{
			TrussAnalysisPayload l2SYe4lPUW83tuS3UCNt_ = sQ9lUWb9qBN.p5llCKClLZq();
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			TrussEtabsExportResult trussEtabsExportResult = e6blUxDMLtV(l2SYe4lPUW83tuS3UCNt_, etabsExportOptions2);
			sQ9lUWb9qBN.EtabsExportIsError = !trussEtabsExportResult.Success;
			sQ9lUWb9qBN.EtabsExportStatus = trussEtabsExportResult.Message;
			MessageBox.Show(this, trussEtabsExportResult.Message + "\n\nLog: " + trussEtabsExportResult.LogPath, trussEtabsExportResult.Success ? "Xuất sang ETABS" : "Xuất sang ETABS — có lỗi", MessageBoxButton.OK, trussEtabsExportResult.Success ? MessageBoxImage.Asterisk : MessageBoxImage.Hand);
		}
		catch (Exception ex)
		{
			sQ9lUWb9qBN.EtabsExportIsError = true;
			sQ9lUWb9qBN.EtabsExportStatus = "Lỗi: " + ex.Message;
			MessageBox.Show(this, ex.ToString(), "Lỗi xuất ETABS", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Mouse.OverrideCursor = null;
			sQ9lUWb9qBN.EtabsExportBusy = false;
		}
	}

	private static TrussEtabsExportResult e6blUxDMLtV(TrussAnalysisPayload trussAnalysisPayload_0, EtabsExportOptions etabsExportOptions_0)
	{
		return new EtabsTrussExporter().Export(trussAnalysisPayload_0, etabsExportOptions_0);
	}

	private void MwBlUmlhRBT(object sender, RoutedEventArgs e)
	{
		try
		{
			string logFilePath = EtabsTrussExporter.LogFilePath;
			if (File.Exists(logFilePath))
			{
				Process.Start(new ProcessStartInfo(logFilePath)
				{
					UseShellExecute = true
				});
			}
			else
			{
				MessageBox.Show(this, "Chưa có log — hãy chạy xuất ETABS một lần.", "Log", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, "Không mở được log: " + ex.Message, "Log", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private static string p8tlUjRCIT9(string string_1)
	{
		string text = EtabsSectionMapper.WbxlxmN0Q64(string_1);
		if (text.StartsWith("TR_", StringComparison.Ordinal))
		{
			text = text.Substring(3);
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return "TRUSS";
	}

	private void V2HlUNGPwHt(object sender, RoutedEventArgs e)
	{
		if (sQ9lUWb9qBN == null)
		{
			return;
		}
		if (!sQ9lUWb9qBN.ugilCE711Dh(out var string_))
		{
			sQ9lUWb9qBN.RobotExportIsError = true;
			sQ9lUWb9qBN.RobotExportStatus = string_;
			MessageBox.Show(this, string_, "Chưa xuất được sang Robot Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		TrussRobotExportOptions trussRobotExportOptions2 = new TrussRobotExportOptions
		{
			CreateNewModel = sQ9lUWb9qBN.RobotCreateNew,
			AttachPid = (sQ9lUWb9qBN.SelectedRobotInstance?.Pid ?? (-1)),
			MaterialGrade = sQ9lUWb9qBN.RobotMaterialGrade,
			GroupName = gQLlU3yjuJi(sQ9lUWb9qBN.RobotGroupName),
			CreateCombos = sQ9lUWb9qBN.RobotCreateCombos,
			UsePickedPlacement = (sQ9lUWb9qBN.RobotUsePickedPlacement && sQ9lUWb9qBN.HasPickedPlacement)
		};
		if (!trussRobotExportOptions2.CreateNewModel)
		{
			if (trussRobotExportOptions2.AttachPid <= 0)
			{
				MessageBox.Show(this, "Chưa chọn phiên Robot nào. Bấm ⟳ để quét lại các Robot đang chạy.", "Xuất sang Robot Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			if (MessageBox.Show(this, "Sẽ thêm dàn vào mô hình Robot đang mở (PID: " + trussRobotExportOptions2.AttachPid + ").\n\nTiếp tục?", "Xác nhận thêm vào mô hình đang mở", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
		}
		sQ9lUWb9qBN.RobotExportBusy = true;
		sQ9lUWb9qBN.RobotExportIsError = false;
		sQ9lUWb9qBN.RobotExportStatus = "Đang xuất sang Robot Structural…";
		Mouse.OverrideCursor = Cursors.Wait;
		try
		{
			TrussRobotExportResult trussRobotExportResult2 = X3TlUcSE4dr(sQ9lUWb9qBN.gytlCo2O5fQ(), trussRobotExportOptions2);
			sQ9lUWb9qBN.RobotExportIsError = !trussRobotExportResult2.Success;
			sQ9lUWb9qBN.RobotExportStatus = trussRobotExportResult2.Message;
			MessageBox.Show(this, trussRobotExportResult2.Message + "\n\nLog: " + trussRobotExportResult2.LogPath, trussRobotExportResult2.Success ? "Xuất sang Robot Structural" : "Xuất sang Robot — có lỗi", MessageBoxButton.OK, (!trussRobotExportResult2.Success) ? MessageBoxImage.Hand : MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			sQ9lUWb9qBN.RobotExportIsError = true;
			sQ9lUWb9qBN.RobotExportStatus = "Lỗi: " + ex.Message;
			MessageBox.Show(this, ex.ToString(), "Lỗi xuất Robot", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Mouse.OverrideCursor = null;
			sQ9lUWb9qBN.RobotExportBusy = false;
		}
	}

	private static TrussRobotExportResult X3TlUcSE4dr(TrussAnalysisPayload trussAnalysisPayload_0, TrussRobotExportOptions trussRobotExportOptions_0)
	{
		return new RobotTrussExporter().Export(trussAnalysisPayload_0, trussRobotExportOptions_0);
	}

	private void FLWlUTvEVUC(object sender, RoutedEventArgs e)
	{
		try
		{
			string logFilePath = RobotTrussExporter.LogFilePath;
			if (File.Exists(logFilePath))
			{
				Process.Start(new ProcessStartInfo(logFilePath)
				{
					UseShellExecute = true
				});
			}
			else
			{
				MessageBox.Show(this, "Chưa có log — hãy chạy xuất Robot một lần.", "Log", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, "Không mở được log: " + ex.Message, "Log", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private static string gQLlU3yjuJi(string string_1)
	{
		string text = RobotSectionMapper.W8RlNhcji2v(string_1);
		if (text.StartsWith("TR_", StringComparison.Ordinal))
		{
			text = text.Substring(3);
		}
		if (string.IsNullOrEmpty(text))
		{
			return "TRUSS";
		}
		return text;
	}


	[CompilerGenerated]
	private void QgWlUZPOBbD()
	{
		i7OlHVPUhNi();
	}

	[CompilerGenerated]
	private void EoRlUPbFdim()
	{
		dsblHMob6Iv();
	}

	[CompilerGenerated]
	private void pAplURwKyX3(object sender, RoutedEventArgs e)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			lhClsWQLjpF();
			Cn7lsP49Gxd();
			AXEls5AwGum();
			GPolsRpMgmq();
		}), (DispatcherPriority)4, Array.Empty<object>());
	}

	[CompilerGenerated]
	private void aTwlUJPP6wu()
	{
		lhClsWQLjpF();
		Cn7lsP49Gxd();
		AXEls5AwGum();
		GPolsRpMgmq();
	}

	[CompilerGenerated]
	private void OhrlUD64n7r(object sender, SizeChangedEventArgs e)
	{
		AXEls5AwGum();
	}

	[CompilerGenerated]
	private void nyylUbdorVb(object sender, SizeChangedEventArgs e)
	{
		GPolsRpMgmq();
	}

	[CompilerGenerated]
	private void kQalUvMtvAs(object sender, SizeChangedEventArgs e)
	{
		MN2lUU7JM9M();
	}

	[CompilerGenerated]
	private void gqWlUBZRvW6(object sender, SizeChangedEventArgs e)
	{
		Cn7lsP49Gxd();
	}

	[CompilerGenerated]
	private void Kx4lUG1FTNn(object? sender, CancelEventArgs e)
	{
		sQ9lUWb9qBN.DOslCmu1oYv();
	}

	[CompilerGenerated]
	private void dGDlUhbSxHt(TrussPlacementInfo trussPlacementInfo_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			OKXlsYQ4Amn(trussPlacementInfo_0);
		}));
	}

	[CompilerGenerated]
	private void rkDlUwevnAN(bool bool_8, int int_3, string string_1, string string_2)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			djAlstuaLK1(bool_8, int_3, string_1, string_2);
		}));
	}

	[CompilerGenerated]
	private void eVAlUQhy6QU(TrussShopDrawingResult trussShopDrawingResult_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			jf9lHolwTct(trussShopDrawingResult_0);
		}));
	}

	[CompilerGenerated]
	private void TeVlU6L5OZ0(string string_1)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			btOlHE5SLOC(string_1);
		}));
	}

	[CompilerGenerated]
	private void CM0lUrENTib(string string_1)
	{
		MiniGussetViewport3D.jB3TlkIDnqo(string_1);
	}

	[CompilerGenerated]
	private void FuglUXr3XdQ(string string_1)
	{
		if (sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.ShopStatusText = "Đang chọn khung [" + string_1 + "]. Giữ chuột trái kéo để dời vị trí khung nhìn trên bản vẽ.";
		}
	}

	[CompilerGenerated]
	private void J75lU0d1nFo(int int_3)
	{
		if (int_3 > 0 && sQ9lUWb9qBN != null)
		{
			sQ9lUWb9qBN.ShopStatusText = $"Đang chọn {int_3} chú thích. Kéo khung chữ hoặc kéo chấm tròn xanh ở đầu mũi tên để dời chân Leader.";
		}
	}

	[CompilerGenerated]
	private void zKVlU2QKN6b()
	{
		if (!BSQlUdhkLUG)
		{
			mQwlHYT7qkQ();
			BSQlUdhkLUG = true;
		}
		MN2lUU7JM9M();
	}

	[CompilerGenerated]
	private void pZ9lUfKMehY()
	{
		i7OlHVPUhNi(!wKUlUav510y);
		wKUlUav510y = true;
	}

	[CompilerGenerated]
	private void VGrlUI2KwBq()
	{
		dsblHMob6Iv(!RqflUKeoXD0);
		RqflUKeoXD0 = true;
	}

	internal static bool URTGGcQbg8W3Nkjas4yM()
	{
		return iB9GLKQbq5IhTp9Q0PPo == null;
	}
}
