using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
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
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalModelManager;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class AnalyticalModelManagerWindow : BaseWindow, IComponentConnector
{
	private enum EditMode
	{
		None,
		DrawPanel,
		SplitSlab,
		DrawBeam,
		OffsetBeam,
		DeleteLoadsArea,
		PickBeamForAlign,
		PickSlabEdgeForAlign,
		DrawVirtualBeam,
		PickBeamAddLoad,
		PickSlabEdgeAddLoad
	}

	private enum PanelDrawMode
	{
		Rectangle,
		Polygon
	}

	public enum SnapType
	{
		None,
		Grid,
		Column,
		Endpoint,
		Midpoint,
		Perpendicular,
		Nearest
	}

	private AnalyticalModelManagerViewModel kek9Pu6UAbT;

	private UIDocument v0U9P1N9kIy;

	private Document Hlm9P7VaJka;

	private double ycW9POKn8ZR;

	private double f9s9PqjMffF = 100.0;

	private double oIq9PglqPfV;

	private double vgm9PaIp5h2 = 100.0;

	private double ACX9PKIxRqu = 1.0;

	private Point d1n9PEGP23P;

	private bool fRI9P45NOWR;

	private bool Fk79PojZfch;

	private double lwu9Pkq4jWZ = 35.0;

	private double OIQ9PAgrDK7 = 45.0;

	private int qcg9PF7JFXu = -1;

	private string ejV9PYmYqNJ;

	private string u3V9PdqJW6l;

	private int idE9PpC6IZs = -1;

	private bool WXf9Ptdo3SF;

	private object Tay9PzXLr47;

	private LoadHandleTag lv29RV2QaGv;

	private double X9G9RnNkEPV;

	private double bhm9RsVOAad;

	private double r4j9RHtui8M;

	private double Jig9RUt8lUR;

	private EditMode FiA9RLcY0OT;

	private PanelDrawMode VvL9RCfarfP = PanelDrawMode.Polygon;

	private SnapType tAf9RiJOg4S;

	private XYZ SFb9ReNCfuc;

	private object MEH9RlTZLvY;

	private XYZ Kxp9RMFA2KW;

	private XYZ jBb9R9tX6WR;

	private List<XYZ> dvs9RxkNti3 = new List<XYZ>();

	private List<Material> zZK9RmmKfFm;

	private Point lDx9RjXvapT;

	private bool jC79RNPGIl2;

	private AnalyticalFrameData Hih9Rc4PqpS;

	private AnalyticalGridData lED9RTktnpi;

	private double OIt9R3TqJOX;

	private XYZ Vyq9RZ3n2CS;

	private Point iT09RPgGWLc;

	private double G5Z9RR60Za5;

	private bool qvZ9RJ8jx6T;

	private bool Nm69RDysoOh;

	private bool EbP9Rv9yfGX;

	internal static object USoOixQYwF7kbncamocU;

	public AnalyticalModelManagerWindow(UIDocument uidocument_1)
	{
		InitializeComponent();
		v0U9P1N9kIy = uidocument_1;
		Hlm9P7VaJka = uidocument_1.Document;
		kek9Pu6UAbT = new AnalyticalModelManagerViewModel(uidocument_1);
		kek9Pu6UAbT.CloseAction = () =>
		{
			Close();
		};
		kek9Pu6UAbT.HideAction = () =>
		{
			Hide();
		};
		kek9Pu6UAbT.ShowAction = () =>
		{
			Show();
			WindowState = WindowState.Normal;
		};
		kek9Pu6UAbT.RequestCanvasSelectMode += (object? sender, EventArgs e) =>
		{
			qLD9Z1XwlrP();
		};
		kek9Pu6UAbT.RequestPickBeamForAlign += (object? sender, EventArgs e) =>
		{
			NKr9Zgccj4S();
		};
		kek9Pu6UAbT.RequestPickSlabEdgeForAlign += (object? sender, EventArgs e) =>
		{
			oq69Za913SP();
		};
		kek9Pu6UAbT.RequestDrawVirtualBeam += (object? sender, EventArgs e) =>
		{
			gJK9PVt9IaS();
		};
		kek9Pu6UAbT.RequestPickBeamAddLoad += (object? sender, EventArgs e) =>
		{
			lTg9ZoVraTq();
		};
		kek9Pu6UAbT.RequestPickSlabEdgeAddLoad += (object? sender, EventArgs e) =>
		{
			nDB9ZkaMr0T();
		};
		KeyDown += Window_KeyDown;
		kek9Pu6UAbT.DrawRequested += UMs93uHmm1H;
		try
		{
			zZK9RmmKfFm = (from Material m in new FilteredElementCollector(Hlm9P7VaJka).OfClass(typeof(Material))
				orderby m.Name
				select m).ToList();
		}
		catch
		{
		}
		kek9Pu6UAbT.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "SelectedElementsList")
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					Wep9ZvrqyXo();
				}));
			}
		};
		DataContext = kek9Pu6UAbT;
		((UIElement)CanvasContainer).LostMouseCapture += (object sender, MouseEventArgs e) =>
		{
			if (WXf9Ptdo3SF)
			{
				nj893KA79Hn();
			}
		};
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			Ngd93F7DU8a();
			xhc93z8v1Zp();
		};
	}

	private void UMs93uHmm1H(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			xhc93z8v1Zp();
		}));
	}

	private void mI9931dE1Ua(object sender, MouseWheelEventArgs e)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform mJR9RbcXaBN = MJR9RbcXaBN;
		double num = ((e.Delta <= 0) ? 0.8 : 1.25);
		double num2 = canvasScaleTransform.ScaleX * num;
		if (num2 >= 0.15 && !(num2 > 40.0))
		{
			Point position = e.GetPosition((IInputElement)CanvasContainer);
			double num3 = (position.X - mJR9RbcXaBN.X) / canvasScaleTransform.ScaleX;
			double num4 = (position.Y - mJR9RbcXaBN.Y) / canvasScaleTransform.ScaleY;
			canvasScaleTransform.ScaleX = num2;
			canvasScaleTransform.ScaleY = num2;
			mJR9RbcXaBN.X = position.X - num3 * num2;
			mJR9RbcXaBN.Y = position.Y - num4 * num2;
			v0X9P9kerpq();
			e.Handled = true;
		}
	}

	private void tDk937yhXaS(object sender, MouseButtonEventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right)
		{
			fRI9P45NOWR = true;
			Fk79PojZfch = false;
			d1n9PEGP23P = e.GetPosition((IInputElement)CanvasContainer);
			((UIElement)CanvasContainer).CaptureMouse();
			((FrameworkElement)CanvasContainer).Cursor = Cursors.SizeAll;
			((UIElement)CanvasContainer).Focus();
			e.Handled = true;
		}
	}

	private void PnY93Oggdy2(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right)
		{
			if (fRI9P45NOWR)
			{
				fRI9P45NOWR = false;
				((UIElement)CanvasContainer).ReleaseMouseCapture();
				((FrameworkElement)CanvasContainer).Cursor = Cursors.Arrow;
				e.Handled = true;
			}
			if (e.ChangedButton == MouseButton.Right && !Fk79PojZfch && (FiA9RLcY0OT == EditMode.PickBeamForAlign || FiA9RLcY0OT == EditMode.PickSlabEdgeForAlign || FiA9RLcY0OT == EditMode.PickBeamAddLoad || FiA9RLcY0OT == EditMode.PickSlabEdgeAddLoad))
			{
				CwU9ZKpvV7t();
				e.Handled = true;
			}
		}
	}

	private void oTt93qd3Fo3(object sender, MouseButtonEventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (e.OriginalSource is System.Windows.Shapes.Ellipse { Tag: LoadHandleTag tag } ellipse)
		{
			WXf9Ptdo3SF = true;
			Tay9PzXLr47 = ellipse;
			lv29RV2QaGv = tag;
			X9G9RnNkEPV = tag.Load.StartX;
			bhm9RsVOAad = tag.Load.StartY;
			r4j9RHtui8M = tag.Load.EndX;
			Jig9RUt8lUR = tag.Load.EndY;
			kek9Pu6UAbT.qEa9mGhiXIm();
			((UIElement)CanvasContainer).CaptureMouse();
			e.Handled = true;
			return;
		}
		jC79RNPGIl2 = true;
		Fk79PojZfch = false;
		lDx9RjXvapT = e.GetPosition((IInputElement)PlanCanvas);
		d1n9PEGP23P = e.GetPosition((IInputElement)CanvasContainer);
		Canvas.SetLeft((UIElement)RubberbandSelectionBox, lDx9RjXvapT.X);
		Canvas.SetTop((UIElement)RubberbandSelectionBox, lDx9RjXvapT.Y);
		((FrameworkElement)RubberbandSelectionBox).Width = 0.0;
		((FrameworkElement)RubberbandSelectionBox).Height = 0.0;
		if (FiA9RLcY0OT != EditMode.DeleteLoadsArea)
		{
			((Shape)RubberbandSelectionBox).Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229));
			((Shape)RubberbandSelectionBox).Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(32, 74, 159, 229));
		}
		else
		{
			((Shape)RubberbandSelectionBox).Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(229, 72, 77));
			((Shape)RubberbandSelectionBox).Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(32, 229, 72, 77));
		}
		((UIElement)RubberbandSelectionBox).Visibility = System.Windows.Visibility.Visible;
		((UIElement)CanvasContainer).CaptureMouse();
		((UIElement)CanvasContainer).Focus();
		e.Handled = true;
	}

	private void c5d93gNQ080(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Unknown result type (might be due to invalid IL or missing references)
		//IL_070b: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de8: Unknown result type (might be due to invalid IL or missing references)
		if (jC79RNPGIl2)
		{
			Point position = e.GetPosition((IInputElement)PlanCanvas);
			double length = Math.Min(lDx9RjXvapT.X, position.X);
			double length2 = Math.Min(lDx9RjXvapT.Y, position.Y);
			double num = Math.Abs(position.X - lDx9RjXvapT.X);
			double num2 = Math.Abs(position.Y - lDx9RjXvapT.Y);
			Canvas.SetLeft((UIElement)RubberbandSelectionBox, length);
			Canvas.SetTop((UIElement)RubberbandSelectionBox, length2);
			((FrameworkElement)RubberbandSelectionBox).Width = num;
			((FrameworkElement)RubberbandSelectionBox).Height = num2;
			if (!(num <= 3.0) || num2 > 3.0)
			{
				Fk79PojZfch = true;
			}
			e.Handled = true;
			return;
		}
		if (!WXf9Ptdo3SF)
		{
			if ((FiA9RLcY0OT != EditMode.DrawPanel && FiA9RLcY0OT != EditMode.DrawBeam && FiA9RLcY0OT != EditMode.DrawVirtualBeam) || kek9Pu6UAbT.SelectedViewModeIndex != 0)
			{
				if (FiA9RLcY0OT == EditMode.OffsetBeam && kek9Pu6UAbT.SelectedViewModeIndex == 0)
				{
					Point position2 = e.GetPosition((IInputElement)PlanCanvas);
					double x = (position2.X - 55.0) / ACX9PKIxRqu + ycW9POKn8ZR;
					double y = vgm9PaIp5h2 - (position2.Y - 55.0) / ACX9PKIxRqu;
					double z = kek9Pu6UAbT.SelectedStory?.Elevation ?? 0.0;
					XYZ xYZ = new XYZ(x, y, z);
					double num3 = 20.0 / ACX9PKIxRqu;
					AnalyticalFrameData analyticalFrameData2 = null;
					double num4 = double.MaxValue;
					foreach (AnalyticalFrameData beam in kek9Pu6UAbT.Beams)
					{
						double num5 = usO9PLjJ3pZ(xYZ, new XYZ(beam.X1, beam.Y1, beam.Z1), new XYZ(beam.X2, beam.Y2, beam.Z2));
						if (num5 < num4 && num5 <= num3)
						{
							num4 = num5;
							analyticalFrameData2 = beam;
						}
					}
					if (analyticalFrameData2 == null)
					{
						MEH9RlTZLvY = null;
						Kxp9RMFA2KW = null;
						jBb9R9tX6WR = null;
					}
					else
					{
						MEH9RlTZLvY = analyticalFrameData2;
						double num6 = 1.0;
						if (double.TryParse(TxtOffsetDistance.Text, out var result))
						{
							num6 = result / 1000.0;
						}
						double num7 = analyticalFrameData2.X2 - analyticalFrameData2.X1;
						double num8 = analyticalFrameData2.Y2 - analyticalFrameData2.Y1;
						double num9 = Math.Sqrt(num7 * num7 + num8 * num8);
						if (!(num9 <= 0.001))
						{
							double num10 = (0.0 - num8) / num9;
							double num11 = num7 / num9;
							double num12 = (analyticalFrameData2.X1 + analyticalFrameData2.X2) / 2.0;
							double num13 = (analyticalFrameData2.Y1 + analyticalFrameData2.Y2) / 2.0;
							double num14 = xYZ.X - num12;
							double num15 = xYZ.Y - num13;
							if (num14 * num10 + num15 * num11 < 0.0)
							{
								num10 = 0.0 - num10;
								num11 = 0.0 - num11;
							}
							Kxp9RMFA2KW = new XYZ(analyticalFrameData2.X1 + num10 * num6, analyticalFrameData2.Y1 + num11 * num6, analyticalFrameData2.Z1);
							jBb9R9tX6WR = new XYZ(analyticalFrameData2.X2 + num10 * num6, analyticalFrameData2.Y2 + num11 * num6, analyticalFrameData2.Z2);
						}
					}
					xhc93z8v1Zp();
				}
			}
			else
			{
				Point position3 = e.GetPosition((IInputElement)PlanCanvas);
				double x2 = (position3.X - 55.0) / ACX9PKIxRqu + ycW9POKn8ZR;
				double y2 = vgm9PaIp5h2 - (position3.Y - 55.0) / ACX9PKIxRqu;
				double z2 = kek9Pu6UAbT.SelectedStory?.Elevation ?? 0.0;
				XYZ xyz_ = new XYZ(x2, y2, z2);
				SFb9ReNCfuc = wY69PiUkxPv(xyz_);
				xhc93z8v1Zp();
			}
			Point position4 = e.GetPosition((IInputElement)CanvasContainer);
			Vector val = position4 - d1n9PEGP23P;
			if (fRI9P45NOWR && val.Length > 2.0)
			{
				Fk79PojZfch = true;
				if (kek9Pu6UAbT.SelectedViewModeIndex != 2 || e.RightButton != MouseButtonState.Pressed)
				{
					MJR9RbcXaBN.X += val.X;
					MJR9RbcXaBN.Y += val.Y;
					v0X9P9kerpq();
				}
				else
				{
					OIQ9PAgrDK7 += val.X * 0.5;
					lwu9Pkq4jWZ = Math.Max(5.0, Math.Min(85.0, lwu9Pkq4jWZ + val.Y * 0.5));
					xhc93z8v1Zp();
				}
			}
			d1n9PEGP23P = position4;
			return;
		}
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			nj893KA79Hn();
			e.Handled = true;
			return;
		}
		if (lv29RV2QaGv != null)
		{
			Point position5 = e.GetPosition((IInputElement)PlanCanvas);
			AnalyticalFrameData analyticalFrameData3 = kek9Pu6UAbT.Beams.FirstOrDefault((AnalyticalFrameData analyticalFrameData_1) => analyticalFrameData_1.RevitId == lv29RV2QaGv.Load.ElementId);
			if (analyticalFrameData3 == null)
			{
				if (lv29RV2QaGv.Load.IsSimulated && lv29RV2QaGv.Load.ElementType == "Free")
				{
					double num16 = (position5.X - 55.0) / ACX9PKIxRqu + ycW9POKn8ZR;
					double num17 = vgm9PaIp5h2 - (position5.Y - 55.0) / ACX9PKIxRqu;
					double num18 = r4j9RHtui8M - X9G9RnNkEPV;
					double num19 = Jig9RUt8lUR - bhm9RsVOAad;
					double num20 = num18 * num18 + num19 * num19;
					if (num20 <= 0.001)
					{
						if (lv29RV2QaGv.HandleIndex != 1)
						{
							lv29RV2QaGv.Load.EndX = num16;
							lv29RV2QaGv.Load.EndY = num17;
						}
						else
						{
							lv29RV2QaGv.Load.StartX = num16;
							lv29RV2QaGv.Load.StartY = num17;
						}
					}
					else
					{
						double num21 = 0.0;
						double num22 = 0.0;
						if (lv29RV2QaGv.HandleIndex == 1)
						{
							double num23 = X9G9RnNkEPV - r4j9RHtui8M;
							double num24 = bhm9RsVOAad - Jig9RUt8lUR;
							double val2 = ((num16 - r4j9RHtui8M) * num23 + (num17 - Jig9RUt8lUR) * num24) / num20;
							val2 = Math.Max(0.05, val2);
							num21 = r4j9RHtui8M + val2 * num23;
							num22 = Jig9RUt8lUR + val2 * num24;
						}
						else
						{
							double val3 = ((num16 - X9G9RnNkEPV) * num18 + (num17 - bhm9RsVOAad) * num19) / num20;
							val3 = Math.Max(0.05, val3);
							num21 = X9G9RnNkEPV + val3 * num18;
							num22 = bhm9RsVOAad + val3 * num19;
						}
						double num25 = num21;
						double num26 = num22;
						double num27 = 0.25;
						List<XYZ> list = new List<XYZ>();
						foreach (AnalyticalFrameData beam2 in kek9Pu6UAbT.Beams)
						{
							list.Add(new XYZ(beam2.X1, beam2.Y1, 0.0));
							list.Add(new XYZ(beam2.X2, beam2.Y2, 0.0));
						}
						foreach (AnalyticalFrameData column in kek9Pu6UAbT.Columns)
						{
							list.Add(new XYZ(column.X1, column.Y1, 0.0));
						}
						foreach (AnalyticalAreaData slab in kek9Pu6UAbT.Slabs)
						{
							if (slab.Points == null)
							{
								continue;
							}
							foreach (XYZ point in slab.Points)
							{
								list.Add(new XYZ(point.X, point.Y, 0.0));
							}
						}
						XYZ xYZ2 = ((lv29RV2QaGv.HandleIndex != 1) ? new XYZ(X9G9RnNkEPV, bhm9RsVOAad, 0.0) : new XYZ(r4j9RHtui8M, Jig9RUt8lUR, 0.0));
						XYZ xYZ3 = ((lv29RV2QaGv.HandleIndex != 1) ? new XYZ(r4j9RHtui8M - X9G9RnNkEPV, Jig9RUt8lUR - bhm9RsVOAad, 0.0).Normalize() : new XYZ(X9G9RnNkEPV - r4j9RHtui8M, bhm9RsVOAad - Jig9RUt8lUR, 0.0).Normalize());
						foreach (AnalyticalFrameData beam3 in kek9Pu6UAbT.Beams)
						{
							XYZ xYZ4 = new XYZ(beam3.X1, beam3.Y1, 0.0);
							XYZ xYZ5 = (new XYZ(beam3.X2, beam3.Y2, 0.0) - xYZ4).Normalize();
							double num28 = xYZ3.X * xYZ5.Y - xYZ3.Y * xYZ5.X;
							if (Math.Abs(num28) > 0.01)
							{
								double num29 = xYZ4.X - xYZ2.X;
								double num30 = xYZ4.Y - xYZ2.Y;
								double num31 = (num29 * xYZ5.Y - num30 * xYZ5.X) / num28;
								double num32 = (num29 * xYZ3.Y - num30 * xYZ3.X) / num28;
								if (num32 >= -0.1 && num32 <= beam3.Length + 0.1)
								{
									XYZ item = xYZ2 + xYZ3 * num31;
									list.Add(item);
								}
							}
						}
						foreach (XYZ item2 in list)
						{
							double num33 = Math.Sqrt((num21 - item2.X) * (num21 - item2.X) + (num22 - item2.Y) * (num22 - item2.Y));
							if (num33 < num27)
							{
								num27 = num33;
								num25 = item2.X;
								num26 = item2.Y;
							}
						}
						if (lv29RV2QaGv.HandleIndex != 1)
						{
							lv29RV2QaGv.Load.EndX = num25;
							lv29RV2QaGv.Load.EndY = num26;
						}
						else
						{
							lv29RV2QaGv.Load.StartX = num25;
							lv29RV2QaGv.Load.StartY = num26;
						}
					}
					double num34 = lv29RV2QaGv.Load.EndX - lv29RV2QaGv.Load.StartX;
					double num35 = lv29RV2QaGv.Load.EndY - lv29RV2QaGv.Load.StartY;
					lv29RV2QaGv.Load.LoadLength = Math.Round(Math.Sqrt(num34 * num34 + num35 * num35), 3);
					xhc93z8v1Zp();
				}
			}
			else
			{
				double num36 = L8593YeyueU(analyticalFrameData3.X1);
				double num37 = Gc093dwUlEC(analyticalFrameData3.Y1);
				double num38 = L8593YeyueU(analyticalFrameData3.X2);
				double num39 = Gc093dwUlEC(analyticalFrameData3.Y2);
				double num40 = num38 - num36;
				double num41 = num39 - num37;
				double num42 = num40 * num40 + num41 * num41;
				double num43 = 0.0;
				if (num42 > 0.001)
				{
					num43 = ((position5.X - num36) * num40 + (position5.Y - num37) * num41) / num42;
					if (!kek9Pu6UAbT.yD49j6gokg0(analyticalFrameData3))
					{
						num43 = Math.Max(0.0, Math.Min(1.0, num43));
					}
				}
				double num44 = num43 * analyticalFrameData3.Length;
				double val4 = num44;
				double num45 = 0.25;
				bool flag = false;
				XYZ xYZ6 = new XYZ(analyticalFrameData3.X1, analyticalFrameData3.Y1, (analyticalFrameData3.Z1 + analyticalFrameData3.Z2) / 2.0);
				XYZ xYZ7 = (new XYZ(analyticalFrameData3.X2, analyticalFrameData3.Y2, (analyticalFrameData3.Z1 + analyticalFrameData3.Z2) / 2.0) - xYZ6).Normalize();
				List<XYZ> list2 = new List<XYZ>();
				foreach (AnalyticalFrameData beam4 in kek9Pu6UAbT.Beams)
				{
					list2.Add(new XYZ(beam4.X1, beam4.Y1, xYZ6.Z));
					list2.Add(new XYZ(beam4.X2, beam4.Y2, xYZ6.Z));
				}
				foreach (AnalyticalFrameData column2 in kek9Pu6UAbT.Columns)
				{
					list2.Add(new XYZ(column2.X1, column2.Y1, xYZ6.Z));
				}
				if (kek9Pu6UAbT.Grids != null)
				{
					foreach (AnalyticalGridData grid in kek9Pu6UAbT.Grids)
					{
						if (!(grid.Direction == "X") || !(Math.Abs(xYZ7.X) > 0.1))
						{
							if (grid.Direction == "Y" && Math.Abs(xYZ7.Y) > 0.1)
							{
								double num46 = (grid.Coordinate - xYZ6.Y) / xYZ7.Y;
								list2.Add(xYZ6 + xYZ7 * num46);
							}
						}
						else
						{
							double num47 = (grid.Coordinate - xYZ6.X) / xYZ7.X;
							list2.Add(xYZ6 + xYZ7 * num47);
						}
					}
				}
				foreach (AnalyticalAreaData slab2 in kek9Pu6UAbT.Slabs)
				{
					if (slab2.Points == null)
					{
						continue;
					}
					foreach (XYZ point2 in slab2.Points)
					{
						list2.Add(new XYZ(point2.X, point2.Y, xYZ6.Z));
					}
				}
				foreach (AnalyticalFrameData beam5 in kek9Pu6UAbT.Beams)
				{
					if (beam5.RevitId == analyticalFrameData3.RevitId)
					{
						continue;
					}
					XYZ xYZ8 = new XYZ(beam5.X1, beam5.Y1, xYZ6.Z);
					XYZ xYZ9 = (new XYZ(beam5.X2, beam5.Y2, xYZ6.Z) - xYZ8).Normalize();
					double num48 = xYZ7.X * xYZ9.Y - xYZ7.Y * xYZ9.X;
					if (Math.Abs(num48) > 0.01)
					{
						double num49 = xYZ8.X - xYZ6.X;
						double num50 = xYZ8.Y - xYZ6.Y;
						double num51 = (num49 * xYZ9.Y - num50 * xYZ9.X) / num48;
						double num52 = (num49 * xYZ7.Y - num50 * xYZ7.X) / num48;
						if (num52 >= -0.1 && num52 <= beam5.Length + 0.1)
						{
							list2.Add(xYZ6 + xYZ7 * num51);
						}
					}
				}
				foreach (XYZ item3 in list2)
				{
					double num53 = (item3 - xYZ6).DotProduct(xYZ7);
					if ((item3 - xYZ6 - xYZ7 * num53).GetLength() <= 0.4 && num53 >= -0.05 && num53 <= analyticalFrameData3.Length + 0.05)
					{
						double num54 = Math.Abs(num44 - num53);
						if (num54 < num45)
						{
							num45 = num54;
							val4 = num53;
							flag = true;
						}
					}
				}
				if (flag)
				{
					num44 = Math.Max(0.0, Math.Min(analyticalFrameData3.Length, val4));
				}
				if (lv29RV2QaGv.Load.RevitLoadId != -999)
				{
					if (lv29RV2QaGv.HandleIndex != 1)
					{
						double num55 = Math.Max(num44, lv29RV2QaGv.Load.StartOffset + 0.05);
						if (kek9Pu6UAbT.yD49j6gokg0(analyticalFrameData3))
						{
							XYZ xYZ10 = xYZ6 + xYZ7 * num55;
							analyticalFrameData3.X2 = xYZ10.X;
							analyticalFrameData3.Y2 = xYZ10.Y;
							lv29RV2QaGv.Load.LoadLength = num55 - lv29RV2QaGv.Load.StartOffset;
						}
						else
						{
							lv29RV2QaGv.Load.LoadLength = num55 - lv29RV2QaGv.Load.StartOffset;
						}
					}
					else
					{
						double num56 = lv29RV2QaGv.Load.StartOffset + lv29RV2QaGv.Load.LoadLength;
						double num57 = Math.Min(num44, num56 - 0.05);
						if (!kek9Pu6UAbT.yD49j6gokg0(analyticalFrameData3))
						{
							lv29RV2QaGv.Load.StartOffset = num57;
							lv29RV2QaGv.Load.LoadLength = num56 - num57;
						}
						else
						{
							XYZ xYZ11 = xYZ6 + xYZ7 * num57;
							analyticalFrameData3.X1 = xYZ11.X;
							analyticalFrameData3.Y1 = xYZ11.Y;
							lv29RV2QaGv.Load.StartOffset = 0.0;
							lv29RV2QaGv.Load.LoadLength = num56 - num57;
						}
					}
					double num58 = lv29RV2QaGv.Load.StartOffset / analyticalFrameData3.Length;
					double num59 = (lv29RV2QaGv.Load.StartOffset + lv29RV2QaGv.Load.LoadLength) / analyticalFrameData3.Length;
					lv29RV2QaGv.Load.StartX = analyticalFrameData3.X1 + num58 * (analyticalFrameData3.X2 - analyticalFrameData3.X1);
					lv29RV2QaGv.Load.StartY = analyticalFrameData3.Y1 + num58 * (analyticalFrameData3.Y2 - analyticalFrameData3.Y1);
					lv29RV2QaGv.Load.StartZ = analyticalFrameData3.Z1 + num58 * (analyticalFrameData3.Z2 - analyticalFrameData3.Z1);
					lv29RV2QaGv.Load.EndX = analyticalFrameData3.X1 + num59 * (analyticalFrameData3.X2 - analyticalFrameData3.X1);
					lv29RV2QaGv.Load.EndY = analyticalFrameData3.Y1 + num59 * (analyticalFrameData3.Y2 - analyticalFrameData3.Y1);
					lv29RV2QaGv.Load.EndZ = analyticalFrameData3.Z1 + num59 * (analyticalFrameData3.Z2 - analyticalFrameData3.Z1);
					xhc93z8v1Zp();
				}
				else
				{
					double num60 = l4c9Z6FrsCv(kek9Pu6UAbT.NewLoadStartOffset) + l4c9Z6FrsCv(kek9Pu6UAbT.NewLoadLength);
					if (lv29RV2QaGv.HandleIndex != 1)
					{
						double num61 = Math.Max(num44, l4c9Z6FrsCv(kek9Pu6UAbT.NewLoadStartOffset) + 0.05);
						if (num61 > analyticalFrameData3.Length)
						{
							num61 = analyticalFrameData3.Length;
						}
						kek9Pu6UAbT.NewLoadLength = Math.Round(num61 - l4c9Z6FrsCv(kek9Pu6UAbT.NewLoadStartOffset), 2).ToString();
					}
					else
					{
						double num62 = Math.Min(num44, num60 - 0.05);
						if (num62 < 0.0)
						{
							num62 = 0.0;
						}
						kek9Pu6UAbT.NewLoadStartOffset = Math.Round(num62, 2).ToString();
						kek9Pu6UAbT.NewLoadLength = Math.Round(num60 - num62, 2).ToString();
					}
					xhc93z8v1Zp();
				}
			}
		}
		e.Handled = true;
	}

	private void l4s93aJ6D38(object sender, MouseButtonEventArgs e)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		if (jC79RNPGIl2)
		{
			((UIElement)CanvasContainer).ReleaseMouseCapture();
			jC79RNPGIl2 = false;
			((UIElement)RubberbandSelectionBox).Visibility = System.Windows.Visibility.Collapsed;
			Point position = e.GetPosition((IInputElement)PlanCanvas);
			double num = Math.Min(lDx9RjXvapT.X, position.X);
			double num2 = Math.Max(lDx9RjXvapT.X, position.X);
			double num3 = Math.Min(lDx9RjXvapT.Y, position.Y);
			double num4 = Math.Max(lDx9RjXvapT.Y, position.Y);
			double num5 = Math.Abs(num2 - num);
			double num6 = Math.Abs(num4 - num3);
			if (num5 <= 5.0 || !(num6 > 5.0))
			{
				Point position2 = e.GetPosition((IInputElement)PlanCanvas);
				if (FiA9RLcY0OT != EditMode.PickBeamForAlign)
				{
					if (FiA9RLcY0OT != EditMode.PickSlabEdgeForAlign)
					{
						if (FiA9RLcY0OT != EditMode.PickBeamAddLoad)
						{
							if (FiA9RLcY0OT != EditMode.PickSlabEdgeAddLoad)
							{
								if (FiA9RLcY0OT == EditMode.DrawPanel || FiA9RLcY0OT == EditMode.DrawBeam || FiA9RLcY0OT == EditMode.SplitSlab || FiA9RLcY0OT == EditMode.DrawVirtualBeam)
								{
									otg9ZYtEX1b(position2);
								}
								else if (FiA9RLcY0OT != EditMode.OffsetBeam)
								{
									if (FiA9RLcY0OT == EditMode.None)
									{
										bk89ZDYNkPr(position2);
									}
								}
								else
								{
									yB99PHsIl58();
								}
							}
							else
							{
								EVD9ZFkkr4C(position2);
							}
						}
						else
						{
							UNx9ZANN6Bv(position2);
						}
					}
					else
					{
						D5Q9Z4Cgcp7(position2);
					}
				}
				else
				{
					X1Q9ZEGZkNy(position2);
				}
			}
			else if (FiA9RLcY0OT == EditMode.DeleteLoadsArea)
			{
				double double_ = Math.Min(pq093pR6lyU(num), pq093pR6lyU(num2));
				double double_2 = Math.Max(pq093pR6lyU(num), pq093pR6lyU(num2));
				double double_3 = Math.Min(QwM93ts2XKL(num4), QwM93ts2XKL(num3));
				double double_4 = Math.Max(QwM93ts2XKL(num4), QwM93ts2XKL(num3));
				kPv9ZOXqwLi(double_, double_3, double_2, double_4);
				FiA9RLcY0OT = EditMode.None;
				HRL9Z5qsFxs();
			}
			else if (FiA9RLcY0OT == EditMode.None)
			{
				TlN9ZqTSXLr(num, num3, num2, num4);
			}
			e.Handled = true;
		}
		else if (WXf9Ptdo3SF)
		{
			nj893KA79Hn();
			e.Handled = true;
		}
	}

	private void nj893KA79Hn(bool bool_8 = false)
	{
		if (WXf9Ptdo3SF)
		{
			if (((UIElement)CanvasContainer).IsMouseCaptured)
			{
				((UIElement)CanvasContainer).ReleaseMouseCapture();
			}
			((UIElement)Tay9PzXLr47)?.ReleaseMouseCapture();
			if (bool_8 && lv29RV2QaGv != null)
			{
				lv29RV2QaGv.Load.StartX = X9G9RnNkEPV;
				lv29RV2QaGv.Load.StartY = bhm9RsVOAad;
				lv29RV2QaGv.Load.EndX = r4j9RHtui8M;
				lv29RV2QaGv.Load.EndY = Jig9RUt8lUR;
			}
			else if (lv29RV2QaGv != null && lv29RV2QaGv.Load.RevitLoadId != -999 && !lv29RV2QaGv.Load.IsSimulated)
			{
				kek9Pu6UAbT.Yxd93cDmdXC = lv29RV2QaGv.Load.RevitLoadId;
				kek9Pu6UAbT.X5i93TGQNoQ = lv29RV2QaGv.Load.StartX;
				kek9Pu6UAbT.OfQ933Y1nVa = lv29RV2QaGv.Load.StartY;
				kek9Pu6UAbT.d0c93ZMbigi = lv29RV2QaGv.Load.StartZ;
				kek9Pu6UAbT.lTu93PQAhOE = lv29RV2QaGv.Load.EndX;
				kek9Pu6UAbT.RRo93R8PgbZ = lv29RV2QaGv.Load.EndY;
				kek9Pu6UAbT.MwA93Jfdujn = lv29RV2QaGv.Load.EndZ;
				kek9Pu6UAbT.FLT9m2cXlgm(AnalyticalManagerRequestId.UpdateLoadGeometry);
			}
			WXf9Ptdo3SF = false;
			Tay9PzXLr47 = null;
			lv29RV2QaGv = null;
			xhc93z8v1Zp();
		}
	}

	private void opC93EDj6ZW(object sender, SizeChangedEventArgs e)
	{
		xhc93z8v1Zp();
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if ((int)e.Key == 13)
		{
			if (WXf9Ptdo3SF)
			{
				nj893KA79Hn(bool_8: true);
				e.Handled = true;
				return;
			}
			if (FiA9RLcY0OT == EditMode.DrawPanel)
			{
				fI09Z8arseh(null, null);
				e.Handled = true;
				return;
			}
			if (FiA9RLcY0OT == EditMode.SplitSlab)
			{
				FiA9RLcY0OT = EditMode.None;
				dvs9RxkNti3.Clear();
				SFb9ReNCfuc = null;
				HRL9Z5qsFxs();
				xhc93z8v1Zp();
				TxtStatus.Text = "Đã hủy chia sàn.";
				e.Handled = true;
				return;
			}
			if (FiA9RLcY0OT == EditMode.DrawBeam)
			{
				nF99Z279vLD(null, null);
				e.Handled = true;
				return;
			}
			if (FiA9RLcY0OT == EditMode.OffsetBeam)
			{
				w1s9ZIQXIlp(null, null);
				e.Handled = true;
				return;
			}
			if (FiA9RLcY0OT == EditMode.DeleteLoadsArea)
			{
				lQd9Z7Q32Xd();
				e.Handled = true;
				return;
			}
			if (FiA9RLcY0OT == EditMode.DrawVirtualBeam)
			{
				pDR9PnRrBlM();
				e.Handled = true;
				return;
			}
		}
		if ((int)e.Key != 32 || kek9Pu6UAbT.SelectedLoadsList.Count <= 0)
		{
			if (FiA9RLcY0OT == EditMode.DrawPanel && (int)e.Key == 6)
			{
				k3d9Ps3PkpH();
				e.Handled = true;
			}
		}
		else
		{
			kek9Pu6UAbT.DeleteLoadCommand.Execute(null);
			e.Handled = true;
		}
	}

	private void FSS9348acD4(object sender, RoutedEventArgs e)
	{
		Ngd93F7DU8a();
		xhc93z8v1Zp();
	}

	private void sxm93oYiekh(object sender, RoutedEventArgs e)
	{
		GWs93AtEBkF(1.3);
	}

	private void BqO93k5nZhY(object sender, RoutedEventArgs e)
	{
		GWs93AtEBkF(0.7692307692307692);
	}

	private void GWs93AtEBkF(double double_13)
	{
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform mJR9RbcXaBN = MJR9RbcXaBN;
		double num = canvasScaleTransform.ScaleX * double_13;
		if (num >= 0.15 && num <= 40.0)
		{
			double num2 = ((FrameworkElement)CanvasContainer).ActualWidth / 2.0;
			double num3 = ((FrameworkElement)CanvasContainer).ActualHeight / 2.0;
			double num4 = (num2 - mJR9RbcXaBN.X) / canvasScaleTransform.ScaleX;
			double num5 = (num3 - mJR9RbcXaBN.Y) / canvasScaleTransform.ScaleY;
			canvasScaleTransform.ScaleX = num;
			canvasScaleTransform.ScaleY = num;
			mJR9RbcXaBN.X = num2 - num4 * num;
			mJR9RbcXaBN.Y = num3 - num5 * num;
			xhc93z8v1Zp();
		}
	}

	private void Ngd93F7DU8a()
	{
		if (kek9Pu6UAbT.SelectedViewModeIndex != 1)
		{
			if (kek9Pu6UAbT.SelectedViewModeIndex != 2)
			{
				ObservableCollection<AnalyticalFrameData> beams = kek9Pu6UAbT.Beams;
				ObservableCollection<AnalyticalAreaData> slabs = kek9Pu6UAbT.Slabs;
				ObservableCollection<AnalyticalFrameData> columns = kek9Pu6UAbT.Columns;
				ObservableCollection<AnalyticalAreaData> walls = kek9Pu6UAbT.Walls;
				if (beams.Count == 0 && slabs.Count == 0 && columns.Count == 0 && walls.Count == 0)
				{
					ycW9POKn8ZR = -10.0;
					f9s9PqjMffF = 10.0;
					oIq9PglqPfV = -10.0;
					vgm9PaIp5h2 = 10.0;
					ACX9PKIxRqu = 1.0;
					CanvasScaleTransform.ScaleX = 1.0;
					CanvasScaleTransform.ScaleY = 1.0;
					MJR9RbcXaBN.X = 0.0;
					MJR9RbcXaBN.Y = 0.0;
					return;
				}
				double val = double.MaxValue;
				double val2 = double.MinValue;
				double val3 = double.MaxValue;
				double val4 = double.MinValue;
				foreach (AnalyticalFrameData item in beams)
				{
					val = Math.Min(val, Math.Min(item.X1, item.X2));
					val2 = Math.Max(val2, Math.Max(item.X1, item.X2));
					val3 = Math.Min(val3, Math.Min(item.Y1, item.Y2));
					val4 = Math.Max(val4, Math.Max(item.Y1, item.Y2));
				}
				foreach (AnalyticalFrameData item2 in columns)
				{
					val = Math.Min(val, Math.Min(item2.X1, item2.X2));
					val2 = Math.Max(val2, Math.Max(item2.X1, item2.X2));
					val3 = Math.Min(val3, Math.Min(item2.Y1, item2.Y2));
					val4 = Math.Max(val4, Math.Max(item2.Y1, item2.Y2));
				}
				foreach (AnalyticalAreaData item3 in slabs)
				{
					foreach (XYZ point in item3.Points)
					{
						val = Math.Min(val, point.X);
						val2 = Math.Max(val2, point.X);
						val3 = Math.Min(val3, point.Y);
						val4 = Math.Max(val4, point.Y);
					}
				}
				foreach (AnalyticalAreaData item4 in walls)
				{
					foreach (XYZ point2 in item4.Points)
					{
						val = Math.Min(val, point2.X);
						val2 = Math.Max(val2, point2.X);
						val3 = Math.Min(val3, point2.Y);
						val4 = Math.Max(val4, point2.Y);
					}
				}
				ycW9POKn8ZR = val;
				f9s9PqjMffF = val2;
				oIq9PglqPfV = val3;
				vgm9PaIp5h2 = val4;
			}
			else
			{
				Rvk9ZJhnGYc(out var double_, out var double_2, out var double_3);
				List<XYZ> list = new List<XYZ>();
				foreach (AnalyticalFrameData allFrame in kek9Pu6UAbT.AllFrames)
				{
					list.Add(new XYZ(allFrame.X1, allFrame.Y1, allFrame.Z1));
					list.Add(new XYZ(allFrame.X2, allFrame.Y2, allFrame.Z2));
				}
				foreach (AnalyticalAreaData allArea in kek9Pu6UAbT.AllAreas)
				{
					foreach (XYZ point3 in allArea.Points)
					{
						list.Add(point3);
					}
				}
				if (list.Count != 0)
				{
					double num = 0.0;
					foreach (XYZ item5 in list)
					{
						double num2 = Math.Sqrt(Math.Pow(item5.X - double_, 2.0) + Math.Pow(item5.Y - double_2, 2.0) + Math.Pow(item5.Z - double_3, 2.0));
						if (num2 > num)
						{
							num = num2;
						}
					}
					double num3 = num * 1.1;
					if (!(num3 >= 1.0))
					{
						num3 = 1.0;
					}
					ycW9POKn8ZR = 0.0 - num3;
					f9s9PqjMffF = num3;
					oIq9PglqPfV = 0.0 - num3;
					vgm9PaIp5h2 = num3;
				}
				else
				{
					ycW9POKn8ZR = -10.0;
					f9s9PqjMffF = 10.0;
					oIq9PglqPfV = -10.0;
					vgm9PaIp5h2 = 10.0;
				}
			}
		}
		else
		{
			AnalyticalGridData kBCDUv7gZVj = kek9Pu6UAbT.AllGrids.FirstOrDefault((AnalyticalGridData analyticalGridData_1) => analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName);
			if (kBCDUv7gZVj != null)
			{
				double num4 = double.MaxValue;
				double num5 = double.MinValue;
				double num6 = double.MaxValue;
				double num7 = double.MinValue;
				foreach (AnalyticalGridData item6 in kek9Pu6UAbT.AllGrids.Where((AnalyticalGridData g) => g.Direction != kBCDUv7gZVj.Direction).ToList())
				{
					num4 = Math.Min(num4, item6.Coordinate);
					num5 = Math.Max(num5, item6.Coordinate);
				}
				foreach (AnalyticalStoryData allStory in kek9Pu6UAbT.AllStories)
				{
					num6 = Math.Min(num6, allStory.Elevation);
					num7 = Math.Max(num7, allStory.Elevation);
				}
				if (num4 == double.MaxValue)
				{
					num4 = -10.0;
					num5 = 10.0;
				}
				if (num6 == double.MaxValue)
				{
					num6 = -5.0;
					num7 = 35.0;
				}
				num4 -= 3.0;
				num5 += 3.0;
				num6 -= 2.0;
				num7 += 3.0;
				ycW9POKn8ZR = num4;
				f9s9PqjMffF = num5;
				oIq9PglqPfV = num6;
				vgm9PaIp5h2 = num7;
			}
			else
			{
				ycW9POKn8ZR = -10.0;
				f9s9PqjMffF = 10.0;
				oIq9PglqPfV = -5.0;
				vgm9PaIp5h2 = 35.0;
			}
		}
		double num8 = ((FrameworkElement)CanvasContainer).ActualWidth;
		double num9 = ((FrameworkElement)CanvasContainer).ActualHeight;
		if (!(num8 > 0.0))
		{
			num8 = 600.0;
		}
		if (!(num9 > 0.0))
		{
			num9 = 500.0;
		}
		double num10 = f9s9PqjMffF - ycW9POKn8ZR;
		double num11 = vgm9PaIp5h2 - oIq9PglqPfV;
		if (!(num10 > 0.001))
		{
			num10 = 10.0;
		}
		if (!(num11 > 0.001))
		{
			num11 = 10.0;
		}
		double val5 = (num8 - 110.0) / num10;
		double val6 = (num9 - 110.0) / num11;
		ACX9PKIxRqu = Math.Min(val5, val6);
		CanvasScaleTransform.ScaleX = 1.0;
		CanvasScaleTransform.ScaleY = 1.0;
		double num12 = (ycW9POKn8ZR + f9s9PqjMffF) / 2.0;
		double num13 = (oIq9PglqPfV + vgm9PaIp5h2) / 2.0;
		double num14 = 55.0 + (num12 - ycW9POKn8ZR) * ACX9PKIxRqu;
		double num15 = 55.0 + (vgm9PaIp5h2 - num13) * ACX9PKIxRqu;
		MJR9RbcXaBN.X = num8 / 2.0 - num14;
		MJR9RbcXaBN.Y = num9 / 2.0 - num15;
	}

	private double L8593YeyueU(double double_13)
	{
		return 55.0 + (double_13 - ycW9POKn8ZR) * ACX9PKIxRqu;
	}

	private double Gc093dwUlEC(double double_13)
	{
		return 55.0 + (vgm9PaIp5h2 - double_13) * ACX9PKIxRqu;
	}

	private double pq093pR6lyU(double double_13)
	{
		if (ACX9PKIxRqu >= 0.0001)
		{
			return ycW9POKn8ZR + (double_13 - 55.0) / ACX9PKIxRqu;
		}
		return 0.0;
	}

	private double QwM93ts2XKL(double double_13)
	{
		if (ACX9PKIxRqu >= 0.0001)
		{
			return vgm9PaIp5h2 - (double_13 - 55.0) / ACX9PKIxRqu;
		}
		return 0.0;
	}

	private void xhc93z8v1Zp()
	{
		int num = kek9Pu6UAbT.AllFrames.Count + kek9Pu6UAbT.AllAreas.Count;
		if (kek9Pu6UAbT.SelectedViewModeIndex != qcg9PF7JFXu || kek9Pu6UAbT.SelectedElevationGridName != ejV9PYmYqNJ || (kek9Pu6UAbT.SelectedViewModeIndex == 0 && kek9Pu6UAbT.SelectedStory?.Name != u3V9PdqJW6l) || num != idE9PpC6IZs)
		{
			Ngd93F7DU8a();
			qcg9PF7JFXu = kek9Pu6UAbT.SelectedViewModeIndex;
			ejV9PYmYqNJ = kek9Pu6UAbT.SelectedElevationGridName;
			u3V9PdqJW6l = kek9Pu6UAbT.SelectedStory?.Name;
			idE9PpC6IZs = num;
		}
		((System.Windows.Controls.Panel)PlanCanvas).Children.Clear();
		((FrameworkElement)PlanCanvas).Width = Math.Max(((FrameworkElement)CanvasContainer).ActualWidth, 300.0);
		((FrameworkElement)PlanCanvas).Height = Math.Max(((FrameworkElement)CanvasContainer).ActualHeight, 200.0);
		if (kek9Pu6UAbT.SelectedViewModeIndex != 1)
		{
			if (kek9Pu6UAbT.SelectedViewModeIndex != 2)
			{
				if (kek9Pu6UAbT.ShowGrids)
				{
					fDd9ZVwNLWG();
				}
				if (kek9Pu6UAbT.ShowSlabs)
				{
					C9x9ZsCywxF();
				}
				if (kek9Pu6UAbT.ShowWalls)
				{
					EuR9ZHbLaRb();
				}
				if (kek9Pu6UAbT.ShowBeams)
				{
					cVt9ZUyLQJ4();
				}
				if (kek9Pu6UAbT.ShowColumns)
				{
					MQ19ZLK3MX0();
				}
				if (kek9Pu6UAbT.ShowLoads)
				{
					vqg9ZC3pibm();
				}
				if (kek9Pu6UAbT.ShowErrors)
				{
					tOZ9ZiR4GnI();
				}
				if (kek9Pu6UAbT.ShowNodes)
				{
					dDn9ZcCD4ML();
				}
				Dp39PekPiiG();
				JLv9PlG4fmW();
			}
			else
			{
				sKb9ZNXmbq1();
			}
		}
		else
		{
			TX79ZeG5wAK();
			YRn9Zx6EG0g();
			dh19ZMCMBGR();
			Bii9Z9yKdvd();
			J489ZmqTGkE();
			Dxg9ZjTB23S();
			if (kek9Pu6UAbT.ShowNodes)
			{
				AH49ZT08Njl();
			}
		}
	}

	private void fDd9ZVwNLWG()
	{
		SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(80, 226, 226, 233));
		DoubleCollection strokeDashArray = new DoubleCollection(new double[2] { 4.0, 4.0 });
		double num = Gc093dwUlEC(oIq9PglqPfV);
		double num2 = Gc093dwUlEC(vgm9PaIp5h2);
		double num3 = L8593YeyueU(ycW9POKn8ZR);
		double num4 = L8593YeyueU(f9s9PqjMffF);
		foreach (AnalyticalGridData grid in kek9Pu6UAbT.Grids)
		{
			if (grid.Direction == "X")
			{
				double num5 = L8593YeyueU(grid.Coordinate);
				System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
				{
					X1 = num5,
					Y1 = num + 30.0,
					X2 = num5,
					Y2 = num2 - 30.0,
					Stroke = stroke,
					StrokeThickness = 0.8 * kek9Pu6UAbT.LineThickness,
					StrokeDashArray = strokeDashArray,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
				r0C9Zn9nZ9j(grid.Name, num5, num + 30.0, bool_8: true);
				r0C9Zn9nZ9j(grid.Name, num5, num2 - 30.0, bool_8: false);
			}
			else
			{
				double num6 = Gc093dwUlEC(grid.Coordinate);
				System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
				{
					X1 = num3 - 30.0,
					Y1 = num6,
					X2 = num4 + 30.0,
					Y2 = num6,
					Stroke = stroke,
					StrokeThickness = 0.8 * kek9Pu6UAbT.LineThickness,
					StrokeDashArray = strokeDashArray,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
				r0C9Zn9nZ9j(grid.Name, num3 - 30.0, num6, bool_8: true);
				r0C9Zn9nZ9j(grid.Name, num4 + 30.0, num6, bool_8: false);
			}
		}
	}

	private void r0C9Zn9nZ9j(string string_2, double double_13, double double_14, bool bool_8)
	{
		double num = 12.0;
		System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
		{
			Width = 24.0,
			Height = 24.0,
			Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(110, 110, 120)),
			StrokeThickness = 0.8 * kek9Pu6UAbT.LineThickness,
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(30, 30, 32)),
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element, double_13 - num);
		Canvas.SetTop(element, double_14 - num);
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		TextBlock child = new TextBlock
		{
			Text = string_2,
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(226, 226, 233)),
			FontSize = ((kek9Pu6UAbT.LabelFontSize <= 11.0) ? kek9Pu6UAbT.LabelFontSize : 11.0),
			FontWeight = FontWeights.Bold,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			IsHitTestVisible = false
		};
		Border element2 = new Border
		{
			Width = 2.0 * num,
			Height = 2.0 * num,
			Child = child,
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element2, double_13 - num);
		Canvas.SetTop(element2, double_14 - num);
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
	}

	private void C9x9ZsCywxF()
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		List<object> selectedElementsList = kek9Pu6UAbT.SelectedElementsList;
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 124, 0));
		foreach (AnalyticalAreaData slab in kek9Pu6UAbT.Slabs)
		{
			if (slab.Points.Count < 3)
			{
				continue;
			}
			bool flag;
			System.Windows.Media.Color color = ((flag = selectedElementsList.Any((object e) => e is AnalyticalAreaData analyticalAreaData2 && analyticalAreaData2.RevitId == slab.RevitId)) ? System.Windows.Media.Color.FromArgb(70, 245, 124, 0) : System.Windows.Media.Color.FromArgb(35, 74, 159, 229));
			System.Windows.Media.Color color2 = (flag ? System.Windows.Media.Color.FromRgb(245, 124, 0) : System.Windows.Media.Color.FromArgb(140, 74, 159, 229));
			Polygon polygon = new Polygon
			{
				Fill = new SolidColorBrush(color),
				Stroke = new SolidColorBrush(color2),
				StrokeThickness = ((!flag) ? 0.8 : 1.8) * kek9Pu6UAbT.LineThickness,
				IsHitTestVisible = false,
				Tag = slab
			};
			foreach (XYZ point in slab.Points)
			{
				polygon.Points.Add(new Point(L8593YeyueU(point.X), Gc093dwUlEC(point.Y)));
			}
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon);
			if (kek9Pu6UAbT.ShowSlabSectionNames)
			{
				double double_ = slab.Points.Average((XYZ p) => p.X);
				double double_2 = slab.Points.Average((XYZ p) => p.Y);
				double num = L8593YeyueU(double_);
				double num2 = Gc093dwUlEC(double_2);
				TextBlock child = new TextBlock
				{
					Text = slab.SectionName,
					Foreground = ((!flag) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(110, 160, 220)) : solidColorBrush),
					FontSize = kek9Pu6UAbT.LabelFontSize,
					FontWeight = FontWeights.Bold,
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center,
					IsHitTestVisible = false
				};
				Border element = new Border
				{
					Width = 100.0,
					Height = 20.0,
					Child = child,
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element, num - 50.0);
				Canvas.SetTop(element, num2 - 10.0);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
			}
		}
	}

	private void EuR9ZHbLaRb()
	{
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		List<object> selectedElementsList = kek9Pu6UAbT.SelectedElementsList;
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(150, 150, 160));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 124, 0));
		foreach (AnalyticalAreaData PJJDUhqqa3c in kek9Pu6UAbT.Walls)
		{
			if (PJJDUhqqa3c.Points.Count < 2)
			{
				continue;
			}
			bool flag = selectedElementsList.Any((object e) => e is AnalyticalAreaData analyticalAreaData2 && analyticalAreaData2.RevitId == PJJDUhqqa3c.RevitId);
			double num = -1.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			for (int num6 = 0; num6 < PJJDUhqqa3c.Points.Count; num6++)
			{
				XYZ xYZ = PJJDUhqqa3c.Points[num6];
				XYZ xYZ2 = PJJDUhqqa3c.Points[(num6 + 1) % PJJDUhqqa3c.Points.Count];
				double num7 = L8593YeyueU(xYZ.X);
				double num8 = Gc093dwUlEC(xYZ.Y);
				double num9 = L8593YeyueU(xYZ2.X);
				double num10 = Gc093dwUlEC(xYZ2.Y);
				System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
				{
					X1 = num7,
					Y1 = num8,
					X2 = num9,
					Y2 = num10,
					Stroke = ((!flag) ? solidColorBrush : solidColorBrush2),
					StrokeThickness = ((!flag) ? 1.5 : 2.5) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false,
					Tag = PJJDUhqqa3c
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
				double num11 = num9 - num7;
				double num12 = num10 - num8;
				double num13 = Math.Sqrt(num11 * num11 + num12 * num12);
				if (!(num13 <= num))
				{
					num = num13;
					num2 = num7;
					num3 = num8;
					num4 = num9;
					num5 = num10;
				}
			}
			if (!kek9Pu6UAbT.ShowWallSectionNames || !(num > 30.0))
			{
				continue;
			}
			double num14 = (num2 + num4) / 2.0;
			double num15 = (num3 + num5) / 2.0;
			double num16 = num4 - num2;
			double num17 = num5 - num3;
			double num18 = Math.Atan2(num17, num16) * 180.0 / Math.PI;
			if (num18 <= 90.0)
			{
				if (!(num18 >= -90.0))
				{
					num18 += 180.0;
				}
			}
			else
			{
				num18 -= 180.0;
			}
			double num19 = (0.0 - num17) / num;
			double num20 = num16 / num;
			TextBlock child = new TextBlock
			{
				Text = PJJDUhqqa3c.SectionName,
				Foreground = (flag ? solidColorBrush2 : new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 180, 190))),
				FontSize = kek9Pu6UAbT.LabelFontSize,
				FontWeight = FontWeights.Bold,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				IsHitTestVisible = false
			};
			Border element2 = new Border
			{
				Width = 120.0,
				Height = 16.0,
				Child = child,
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = new RotateTransform(num18),
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element2, num14 + num19 * 8.0 - 60.0);
			Canvas.SetTop(element2, num15 + num20 * 8.0 - 8.0);
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
		}
	}

	private void cVt9ZUyLQJ4()
	{
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		List<object> selectedElementsList = kek9Pu6UAbT.SelectedElementsList;
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 124, 0));
		foreach (AnalyticalFrameData beam in kek9Pu6UAbT.Beams)
		{
			bool flag = selectedElementsList.Any((object e) => e is AnalyticalFrameData analyticalFrameData2 && analyticalFrameData2.RevitId == beam.RevitId);
			double num = L8593YeyueU(beam.X1);
			double num2 = Gc093dwUlEC(beam.Y1);
			double num3 = L8593YeyueU(beam.X2);
			double num4 = Gc093dwUlEC(beam.Y2);
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = num,
				Y1 = num2,
				X2 = num3,
				Y2 = num4,
				Stroke = (flag ? solidColorBrush2 : solidColorBrush),
				StrokeThickness = ((!flag) ? 1.2 : 2.2) * kek9Pu6UAbT.LineThickness,
				IsHitTestVisible = false,
				Tag = beam
			};
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
			if (!kek9Pu6UAbT.ShowBeamSectionNames)
			{
				continue;
			}
			double num5 = (num + num3) / 2.0;
			double num6 = (num2 + num4) / 2.0;
			double num7 = num3 - num;
			double num8 = num4 - num2;
			double num9 = Math.Sqrt(num7 * num7 + num8 * num8);
			double num10 = 0.0;
			double num11 = 0.0;
			double num12 = -1.0;
			if (!(num9 <= 0.001))
			{
				num10 = Math.Atan2(num8, num7) * 180.0 / Math.PI;
				if (num10 > 90.0)
				{
					num10 -= 180.0;
				}
				else if (num10 < -90.0)
				{
					num10 += 180.0;
				}
				num11 = (0.0 - num8) / num9;
				num12 = num7 / num9;
			}
			TextBlock child = new TextBlock
			{
				Text = "B " + beam.SectionName,
				Foreground = ((!flag) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 180, 190)) : solidColorBrush2),
				FontSize = kek9Pu6UAbT.LabelFontSize,
				FontWeight = FontWeights.Bold,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				IsHitTestVisible = false
			};
			Border element2 = new Border
			{
				Width = 120.0,
				Height = 16.0,
				Child = child,
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = new RotateTransform(num10),
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element2, num5 + num11 * 8.0 - 60.0);
			Canvas.SetTop(element2, num6 + num12 * 8.0 - 8.0);
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
		}
	}

	private void MQ19ZLK3MX0()
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		List<object> selectedElementsList = kek9Pu6UAbT.SelectedElementsList;
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 124, 0));
		foreach (AnalyticalFrameData Ax6DU6QgSRT in kek9Pu6UAbT.Columns)
		{
			bool flag = selectedElementsList.Any((object e) => e is AnalyticalFrameData analyticalFrameData2 && analyticalFrameData2.RevitId == Ax6DU6QgSRT.RevitId);
			double num = L8593YeyueU(Ax6DU6QgSRT.X1);
			double num2 = Gc093dwUlEC(Ax6DU6QgSRT.Y1);
			double num3 = Ax6DU6QgSRT.Width * ACX9PKIxRqu;
			double num4 = Ax6DU6QgSRT.Height * ACX9PKIxRqu;
			SolidColorBrush fill = ((!flag) ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(120, 76, 175, 80)) : new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 245, 124, 0)));
			SolidColorBrush stroke = ((!flag) ? solidColorBrush : solidColorBrush2);
			Shape element;
			if (!(Ax6DU6QgSRT.SectionShape == "Circle"))
			{
				element = new System.Windows.Shapes.Rectangle
				{
					Width = num3,
					Height = num4,
					Fill = fill,
					Stroke = stroke,
					StrokeThickness = ((!flag) ? 1.0 : 1.5) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false,
					RenderTransformOrigin = new Point(0.5, 0.5),
					RenderTransform = new RotateTransform(0.0 - Ax6DU6QgSRT.Rotation),
					Tag = Ax6DU6QgSRT
				};
				Canvas.SetLeft(element, num - num3 / 2.0);
				Canvas.SetTop(element, num2 - num4 / 2.0);
			}
			else
			{
				element = new System.Windows.Shapes.Ellipse
				{
					Width = num3,
					Height = num3,
					Fill = fill,
					Stroke = stroke,
					StrokeThickness = ((!flag) ? 1.0 : 1.5) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false,
					Tag = Ax6DU6QgSRT
				};
				Canvas.SetLeft(element, num - num3 / 2.0);
				Canvas.SetTop(element, num2 - num3 / 2.0);
			}
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
			if (kek9Pu6UAbT.ShowColumnSectionNames)
			{
				TextBlock child = new TextBlock
				{
					Text = "C " + Ax6DU6QgSRT.SectionName,
					Foreground = (flag ? solidColorBrush2 : solidColorBrush),
					FontSize = kek9Pu6UAbT.LabelFontSize,
					FontWeight = FontWeights.Bold,
					IsHitTestVisible = false
				};
				Border element2 = new Border
				{
					Width = 100.0,
					Height = 16.0,
					Child = child,
					RenderTransformOrigin = new Point(0.0, 0.5),
					RenderTransform = new RotateTransform(-45.0),
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element2, num + 8.0);
				Canvas.SetTop(element2, num2 - 8.0);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
			}
		}
	}

	private void vqg9ZC3pibm()
	{
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2289: Unknown result type (might be due to invalid IL or missing references)
		//IL_22aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_22cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2060: Unknown result type (might be due to invalid IL or missing references)
		//IL_2077: Unknown result type (might be due to invalid IL or missing references)
		//IL_208e: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_242d: Unknown result type (might be due to invalid IL or missing references)
		//IL_242f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2468: Unknown result type (might be due to invalid IL or missing references)
		//IL_246d: Unknown result type (might be due to invalid IL or missing references)
		//IL_20bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_20bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_20fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2107: Unknown result type (might be due to invalid IL or missing references)
		//IL_210c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2134: Unknown result type (might be due to invalid IL or missing references)
		//IL_2136: Unknown result type (might be due to invalid IL or missing references)
		//IL_216f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f18: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0931: Unknown result type (might be due to invalid IL or missing references)
		//IL_0948: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0810: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_0867: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13df: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b10: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b55: Unknown result type (might be due to invalid IL or missing references)
		//IL_1598: Unknown result type (might be due to invalid IL or missing references)
		//IL_159a: Unknown result type (might be due to invalid IL or missing references)
		//IL_15dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1634: Unknown result type (might be due to invalid IL or missing references)
		//IL_1636: Unknown result type (might be due to invalid IL or missing references)
		//IL_166f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1674: Unknown result type (might be due to invalid IL or missing references)
		//IL_1906: Unknown result type (might be due to invalid IL or missing references)
		//IL_1908: Unknown result type (might be due to invalid IL or missing references)
		//IL_194b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1950: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 152, 0));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, 152, 0));
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (AnalyticalLoadData load in kek9Pu6UAbT.Loads)
		{
			bool flag;
			SolidColorBrush solidColorBrush3 = ((flag = kek9Pu6UAbT.EeO9mB6W9uq(load)) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 235, 59)) : solidColorBrush);
			SolidColorBrush fill = (flag ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(70, byte.MaxValue, 235, 59)) : solidColorBrush2);
			double strokeThickness = (flag ? 1.8 : 0.8) * kek9Pu6UAbT.LineThickness;
			if (load.ElementType == "Beam")
			{
				AnalyticalFrameData analyticalFrameData2 = kek9Pu6UAbT.Beams.FirstOrDefault((AnalyticalFrameData b) => b.RevitId == load.ElementId);
				if (analyticalFrameData2 == null)
				{
					continue;
				}
				double num = L8593YeyueU((load.StartX == 0.0 && load.StartY == 0.0) ? analyticalFrameData2.X1 : load.StartX);
				double num2 = Gc093dwUlEC((load.StartX == 0.0 && load.StartY == 0.0) ? analyticalFrameData2.Y1 : load.StartY);
				double num3 = L8593YeyueU((load.EndX == 0.0 && load.EndY == 0.0) ? analyticalFrameData2.X2 : load.EndX);
				double num4 = Gc093dwUlEC((load.EndX == 0.0 && load.EndY == 0.0) ? analyticalFrameData2.Y2 : load.EndY);
				double num5 = num3 - num;
				double num6 = num4 - num2;
				double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
				if (!(num7 > 0.001))
				{
					continue;
				}
				bool showLoadDiagram = kek9Pu6UAbT.ShowLoadDiagram;
				double num8 = 3.0 + Math.Min(150.0, Math.Abs(load.Value1) * kek9Pu6UAbT.LoadScale);
				double num9 = ((load.Value2 != 0.0 && !(Math.Abs(load.Value1 - load.Value2) < 0.001)) ? (3.0 + Math.Min(150.0, Math.Abs(load.Value2) * kek9Pu6UAbT.LoadScale)) : num8);
				double num10 = (0.0 - num6) / num7;
				double num11 = num5 / num7;
				if (showLoadDiagram)
				{
					Polygon polygon = new Polygon
					{
						Fill = fill,
						Stroke = solidColorBrush3,
						StrokeThickness = strokeThickness,
						IsHitTestVisible = false
					};
					polygon.Points.Add(new Point(num, num2));
					polygon.Points.Add(new Point(num + num10 * num8, num2 + num11 * num8));
					polygon.Points.Add(new Point(num3 + num10 * num9, num4 + num11 * num9));
					polygon.Points.Add(new Point(num3, num4));
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon);
				}
				else
				{
					System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
					{
						X1 = num,
						Y1 = num2,
						X2 = num3,
						Y2 = num4,
						Stroke = solidColorBrush3,
						StrokeThickness = ((!flag) ? 1.8 : 2.5) * kek9Pu6UAbT.LineThickness,
						StrokeStartLineCap = PenLineCap.Round,
						StrokeEndLineCap = PenLineCap.Round,
						IsHitTestVisible = false
					};
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
				}
				double num12 = (num8 + num9) / 2.0;
				double num13 = (showLoadDiagram ? (num12 + 6.0) : 9.0);
				if (kek9Pu6UAbT.ShowLoadValues)
				{
					double num14 = (num + num3) / 2.0;
					double num15 = (num2 + num4) / 2.0;
					double num16 = Math.Atan2(num6, num5) * 180.0 / Math.PI;
					if (num16 <= 90.0)
					{
						if (!(num16 >= -90.0))
						{
							num16 += 180.0;
						}
					}
					else
					{
						num16 -= 180.0;
					}
					TextBlock child = new TextBlock
					{
						Text = load.DisplayValueString,
						Foreground = solidColorBrush3,
						FontSize = kek9Pu6UAbT.LabelFontSize,
						FontWeight = FontWeights.Bold,
						HorizontalAlignment = HorizontalAlignment.Center,
						VerticalAlignment = VerticalAlignment.Center,
						IsHitTestVisible = false
					};
					Border element2 = new Border
					{
						Width = 120.0,
						Height = 16.0,
						Child = child,
						RenderTransformOrigin = new Point(0.5, 0.5),
						RenderTransform = new RotateTransform(num16),
						IsHitTestVisible = false
					};
					Canvas.SetLeft(element2, num14 + num10 * num13 - 60.0);
					Canvas.SetTop(element2, num15 + num11 * num13 - 8.0);
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
				}
				if (!flag)
				{
					continue;
				}
				double num17 = (showLoadDiagram ? num12 : 4.0) + 25.0;
				double num18 = L8593YeyueU(analyticalFrameData2.X1);
				double num19 = Gc093dwUlEC(analyticalFrameData2.Y1);
				double num20 = L8593YeyueU(analyticalFrameData2.X2);
				double num21 = Gc093dwUlEC(analyticalFrameData2.Y2);
				double num22 = num20 - num18;
				double num23 = num21 - num19;
				double num24 = Math.Sqrt(num22 * num22 + num23 * num23);
				if (!(num24 <= 0.001))
				{
					double num25 = (0.0 - num23) / num24;
					double num26 = num22 / num24;
					Point val = new Point(num18 + num25 * num17, num19 + num26 * num17);
					Point val2 = new Point(num + num25 * num17, num2 + num26 * num17);
					Point val3 = new Point(num3 + num25 * num17, num4 + num26 * num17);
					Point point_ = new Point(num20 + num25 * num17, num21 + num26 * num17);
					if (load.StartOffset > 0.01)
					{
						O2k9ZwidEmL(val, val2, $"{Math.Round(load.StartOffset, 2)} m");
						z679ZrXktep(new Point(num18, num19), val);
					}
					O2k9ZwidEmL(val2, val3, $"{Math.Round(load.LoadLength, 2)} m", bool_8: true);
					z679ZrXktep(new Point(num, num2), val2);
					z679ZrXktep(new Point(num3, num4), val3);
					double num27 = Math.Round(analyticalFrameData2.Length - load.StartOffset - load.LoadLength, 3);
					if (num27 > 0.01)
					{
						O2k9ZwidEmL(val3, point_, $"{Math.Round(num27, 2)} m");
						z679ZrXktep(new Point(num20, num21), point_);
					}
				}
				ixc9ZXKIKdn(num, num2, load, 1);
				ixc9ZXKIKdn(num3, num4, load, 2);
			}
			else
			{
				if (!(load.ElementType == "Slab"))
				{
					continue;
				}
				AnalyticalAreaData analyticalAreaData2 = kek9Pu6UAbT.Slabs.FirstOrDefault((AnalyticalAreaData s) => s.RevitId == load.ElementId);
				if (analyticalAreaData2 != null && analyticalAreaData2.Points.Count > 0)
				{
					double double_ = analyticalAreaData2.Points.Average((XYZ p) => p.X);
					double double_2 = analyticalAreaData2.Points.Average((XYZ p) => p.Y);
					double num28 = L8593YeyueU(double_);
					double num29 = Gc093dwUlEC(double_2);
					int num30 = 0;
					if (dictionary.ContainsKey(load.ElementId))
					{
						num30 = dictionary[load.ElementId];
						dictionary[load.ElementId] = num30 + 1;
					}
					else
					{
						dictionary[load.ElementId] = 1;
					}
					double length = num29 - 10.0 + (double)num30 * 16.0;
					if (kek9Pu6UAbT.ShowLoadValues)
					{
						TextBlock element3 = new TextBlock
						{
							Text = load.DisplayValueString + " (" + load.LoadPattern + ")",
							Foreground = solidColorBrush3,
							FontSize = kek9Pu6UAbT.LabelFontSize,
							FontWeight = FontWeights.Bold,
							TextAlignment = TextAlignment.Center,
							IsHitTestVisible = false
						};
						Canvas.SetLeft(element3, num28 - 45.0);
						Canvas.SetTop(element3, length);
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element3);
					}
				}
			}
		}
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 213, 79));
		SolidColorBrush solidColorBrush5 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(206, 147, 216));
		SolidColorBrush solidColorBrush6 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(140, 186, 104, 200));
		SolidColorBrush solidColorBrush7 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(32, 156, 39, 176));
		foreach (AnalyticalLoadData load2 in kek9Pu6UAbT.SimulatedLoads)
		{
			if (kek9Pu6UAbT.SelectedStory != null && Math.Abs((load2.StartZ + load2.EndZ) / 2.0 - kek9Pu6UAbT.SelectedStory.Elevation) > 0.5)
			{
				continue;
			}
			string text = load2.WallUniqueId ?? "";
			bool num31 = text.IndexOf("Cua", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Door", StringComparison.OrdinalIgnoreCase) >= 0;
			bool flag2 = text.IndexOf("BALCONY", StringComparison.OrdinalIgnoreCase) >= 0;
			bool flag3 = text.IndexOf("RAILING", StringComparison.OrdinalIgnoreCase) >= 0;
			SolidColorBrush solidColorBrush8;
			SolidColorBrush solidColorBrush9;
			SolidColorBrush solidColorBrush10;
			SolidColorBrush solidColorBrush11;
			if (num31)
			{
				solidColorBrush8 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 229, byte.MaxValue));
				solidColorBrush9 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(128, 222, 234));
				solidColorBrush10 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(140, 0, 188, 212));
				solidColorBrush11 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(32, 0, 188, 212));
			}
			else if (flag2)
			{
				solidColorBrush8 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 167, 38));
				solidColorBrush9 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 204, 128));
				solidColorBrush10 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(140, byte.MaxValue, 152, 0));
				solidColorBrush11 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(32, byte.MaxValue, 152, 0));
			}
			else if (flag3)
			{
				solidColorBrush8 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(102, 187, 106));
				solidColorBrush9 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(165, 214, 167));
				solidColorBrush10 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(140, 76, 175, 80));
				solidColorBrush11 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(32, 76, 175, 80));
			}
			else
			{
				solidColorBrush8 = solidColorBrush4;
				solidColorBrush9 = solidColorBrush5;
				solidColorBrush10 = solidColorBrush6;
				solidColorBrush11 = solidColorBrush7;
			}
			int num32 = 0;
			if (load2.WallThickness <= 0.0)
			{
				if (text.IndexOf("200", StringComparison.OrdinalIgnoreCase) >= 0 || !(load2.Value1 < 7.0))
				{
					num32 = 200;
				}
				else if (text.IndexOf("100", StringComparison.OrdinalIgnoreCase) >= 0 || (load2.Value1 >= 3.5 && load2.Value1 < 7.0))
				{
					num32 = 100;
				}
			}
			else
			{
				num32 = (int)Math.Round(load2.WallThickness);
			}
			string text2 = "";
			if (num31)
			{
				text2 = ((num32 <= 0) ? "[Cửa]" : $"[Cửa] T{num32}");
			}
			else if (flag2)
			{
				text2 = ((num32 <= 0) ? "[BC]" : $"[BC] T{num32}");
			}
			else if (flag3)
			{
				text2 = "[LK]";
			}
			else
			{
				text2 = ((num32 > 0) ? $"T{num32}" : "Tường");
			}
			bool flag4;
			SolidColorBrush solidColorBrush12 = ((flag4 = kek9Pu6UAbT.EeO9mB6W9uq(load2)) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 235, 59)) : solidColorBrush8);
			SolidColorBrush stroke = (flag4 ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 152, 0)) : solidColorBrush9);
			SolidColorBrush stroke2 = ((!flag4) ? solidColorBrush10 : new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, byte.MaxValue, 152, 0)));
			SolidColorBrush fill2 = (flag4 ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(60, byte.MaxValue, 193, 7)) : solidColorBrush11);
			double num33 = 0.0;
			double num34 = 0.0;
			double num35 = 0.0;
			double num36 = 0.0;
			AnalyticalFrameData analyticalFrameData3 = null;
			if (!(load2.ElementType == "Beam"))
			{
				num33 = L8593YeyueU(load2.StartX);
				num34 = Gc093dwUlEC(load2.StartY);
				num35 = L8593YeyueU(load2.EndX);
				num36 = Gc093dwUlEC(load2.EndY);
			}
			else
			{
				analyticalFrameData3 = kek9Pu6UAbT.Beams.FirstOrDefault((AnalyticalFrameData b) => b.RevitId == load2.ElementId);
				if (analyticalFrameData3 != null)
				{
					num33 = L8593YeyueU((load2.StartX == 0.0 && load2.StartY == 0.0) ? analyticalFrameData3.X1 : load2.StartX);
					num34 = Gc093dwUlEC((load2.StartX == 0.0 && load2.StartY == 0.0) ? analyticalFrameData3.Y1 : load2.StartY);
					num35 = L8593YeyueU((load2.EndX == 0.0 && load2.EndY == 0.0) ? analyticalFrameData3.X2 : load2.EndX);
					num36 = Gc093dwUlEC((load2.EndX == 0.0 && load2.EndY == 0.0) ? analyticalFrameData3.Y2 : load2.EndY);
				}
			}
			double num37 = num35 - num33;
			double num38 = num36 - num34;
			double num39 = Math.Sqrt(num37 * num37 + num38 * num38);
			if (!(num39 > 0.001))
			{
				continue;
			}
			bool showLoadDiagram2 = kek9Pu6UAbT.ShowLoadDiagram;
			double num40 = 3.0 + Math.Min(150.0, Math.Abs(load2.Value1) * kek9Pu6UAbT.LoadScale);
			double num41 = ((load2.Value2 != 0.0 && !(Math.Abs(load2.Value1 - load2.Value2) < 0.001)) ? (3.0 + Math.Min(150.0, Math.Abs(load2.Value2) * kek9Pu6UAbT.LoadScale)) : num40);
			double num42 = (0.0 - num38) / num39;
			double num43 = num37 / num39;
			if (showLoadDiagram2)
			{
				Polygon polygon2 = new Polygon
				{
					Fill = fill2,
					IsHitTestVisible = false
				};
				polygon2.Points.Add(new Point(num33, num34));
				polygon2.Points.Add(new Point(num33 + num42 * num40, num34 + num43 * num40));
				polygon2.Points.Add(new Point(num35 + num42 * num41, num36 + num43 * num41));
				polygon2.Points.Add(new Point(num35, num36));
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon2);
				double num44 = 25.0;
				int num45 = (int)(num39 / num44);
				if (num45 > 1)
				{
					DoubleCollection strokeDashArray = new DoubleCollection { 2.0, 2.0 };
					for (int num46 = 1; num46 <= num45; num46++)
					{
						double num47 = (double)num46 * num44 / num39;
						if (num47 >= 0.95)
						{
							break;
						}
						double num48 = num33 + num47 * num37;
						double num49 = num34 + num47 * num38;
						double num50 = num40 + num47 * (num41 - num40);
						double x = num48 + num42 * num50;
						double y = num49 + num43 * num50;
						System.Windows.Shapes.Line element4 = new System.Windows.Shapes.Line
						{
							X1 = num48,
							Y1 = num49,
							X2 = x,
							Y2 = y,
							Stroke = stroke2,
							StrokeThickness = 0.6 * kek9Pu6UAbT.LineThickness,
							StrokeDashArray = strokeDashArray,
							IsHitTestVisible = false
						};
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element4);
					}
				}
				System.Windows.Shapes.Line element5 = new System.Windows.Shapes.Line
				{
					X1 = num33,
					Y1 = num34,
					X2 = num33 + num42 * num40,
					Y2 = num34 + num43 * num40,
					Stroke = stroke,
					StrokeThickness = (flag4 ? 1.4 : 0.8) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element5);
				System.Windows.Shapes.Line element6 = new System.Windows.Shapes.Line
				{
					X1 = num35,
					Y1 = num36,
					X2 = num35 + num42 * num41,
					Y2 = num36 + num43 * num41,
					Stroke = stroke,
					StrokeThickness = (flag4 ? 1.4 : 0.8) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element6);
				System.Windows.Shapes.Line element7 = new System.Windows.Shapes.Line
				{
					X1 = num33 + num42 * num40,
					Y1 = num34 + num43 * num40,
					X2 = num35 + num42 * num41,
					Y2 = num36 + num43 * num41,
					Stroke = stroke,
					StrokeThickness = ((!flag4) ? 1.0 : 1.6) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element7);
			}
			double num51;
			if (showLoadDiagram2)
			{
				num51 = (flag4 ? 2.0 : 1.3);
			}
			else
			{
				num51 = (flag4 ? 2.6 : 1.9);
			}
			System.Windows.Shapes.Line element8 = new System.Windows.Shapes.Line
			{
				X1 = num33,
				Y1 = num34,
				X2 = num35,
				Y2 = num36,
				Stroke = solidColorBrush12,
				StrokeThickness = num51 * kek9Pu6UAbT.LineThickness,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round,
				IsHitTestVisible = false
			};
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element8);
			double num52 = ((!showLoadDiagram2) ? (flag4 ? 2.8 : 1.9) : (flag4 ? 2.4 : 1.5)) * Math.Min(1.4, kek9Pu6UAbT.LineThickness);
			System.Windows.Shapes.Ellipse element9 = new System.Windows.Shapes.Ellipse
			{
				Width = num52 * 2.0,
				Height = num52 * 2.0,
				Fill = solidColorBrush12,
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(20, 20, 24)),
				StrokeThickness = 0.8 * kek9Pu6UAbT.LineThickness,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element9, num33 - num52);
			Canvas.SetTop(element9, num34 - num52);
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element9);
			System.Windows.Shapes.Ellipse element10 = new System.Windows.Shapes.Ellipse
			{
				Width = num52 * 2.0,
				Height = num52 * 2.0,
				Fill = solidColorBrush12,
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(20, 20, 24)),
				StrokeThickness = 0.8 * kek9Pu6UAbT.LineThickness,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element10, num35 - num52);
			Canvas.SetTop(element10, num36 - num52);
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element10);
			string text3 = "";
			if (!kek9Pu6UAbT.ShowWallThickness)
			{
				if (kek9Pu6UAbT.ShowLoadValues)
				{
					text3 = load2.DisplayValueString + "*";
				}
			}
			else
			{
				text3 = text2;
			}
			if (!string.IsNullOrEmpty(text3))
			{
				double num53 = (num40 + num41) / 2.0;
				double num54 = (showLoadDiagram2 ? (num53 + 6.0) : 9.0);
				double num55 = (num33 + num35) / 2.0;
				double num56 = (num34 + num36) / 2.0;
				double num57 = Math.Atan2(num38, num37) * 180.0 / Math.PI;
				if (num57 <= 90.0)
				{
					if (!(num57 >= -90.0))
					{
						num57 += 180.0;
					}
				}
				else
				{
					num57 -= 180.0;
				}
				double num58 = Math.Max(60.0, (double)text3.Length * 8.0 + 16.0);
				TextBlock child2 = new TextBlock
				{
					Text = text3,
					Foreground = solidColorBrush12,
					FontSize = kek9Pu6UAbT.LabelFontSize,
					FontWeight = FontWeights.Bold,
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center,
					IsHitTestVisible = false
				};
				Border element11 = new Border
				{
					Width = num58,
					Height = 16.0,
					Child = child2,
					RenderTransformOrigin = new Point(0.5, 0.5),
					RenderTransform = new RotateTransform(num57),
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element11, num55 + num42 * num54 - num58 / 2.0);
				Canvas.SetTop(element11, num56 + num43 * num54 - 8.0);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element11);
			}
			if (!flag4)
			{
				continue;
			}
			if (analyticalFrameData3 != null)
			{
				double num59 = (showLoadDiagram2 ? ((num40 + num41) / 2.0) : 4.0) + 25.0;
				double num60 = L8593YeyueU(analyticalFrameData3.X1);
				double num61 = Gc093dwUlEC(analyticalFrameData3.Y1);
				double num62 = L8593YeyueU(analyticalFrameData3.X2);
				double num63 = Gc093dwUlEC(analyticalFrameData3.Y2);
				double num64 = num62 - num60;
				double num65 = num63 - num61;
				double num66 = Math.Sqrt(num64 * num64 + num65 * num65);
				if (!(num66 <= 0.001))
				{
					double num67 = (0.0 - num65) / num66;
					double num68 = num64 / num66;
					Point val4 = new Point(num60 + num67 * num59, num61 + num68 * num59);
					Point val5 = new Point(num33 + num67 * num59, num34 + num68 * num59);
					Point val6 = new Point(num35 + num67 * num59, num36 + num68 * num59);
					Point point_2 = new Point(num62 + num67 * num59, num63 + num68 * num59);
					if (load2.StartOffset > 0.01)
					{
						O2k9ZwidEmL(val4, val5, $"{Math.Round(load2.StartOffset, 2)} m");
						z679ZrXktep(new Point(num60, num61), val4);
					}
					O2k9ZwidEmL(val5, val6, $"{Math.Round(load2.LoadLength, 2)} m", bool_8: true);
					z679ZrXktep(new Point(num33, num34), val5);
					z679ZrXktep(new Point(num35, num36), val6);
					double num69 = Math.Round(analyticalFrameData3.Length - load2.StartOffset - load2.LoadLength, 3);
					if (num69 > 0.01)
					{
						O2k9ZwidEmL(val6, point_2, $"{Math.Round(num69, 2)} m");
						z679ZrXktep(new Point(num62, num63), point_2);
					}
				}
			}
			ixc9ZXKIKdn(num33, num34, load2, 1);
			ixc9ZXKIKdn(num35, num36, load2, 2);
		}
		if (!kek9Pu6UAbT.IsPartialLoad || kek9Pu6UAbT.SelectedElementsList.Count <= 0 || !(kek9Pu6UAbT.SelectedElementsList[0] is AnalyticalFrameData { FrameType: "Beam" } analyticalFrameData4))
		{
			return;
		}
		double num70 = l4c9Z6FrsCv(kek9Pu6UAbT.NewLoadStartOffset);
		double num71 = l4c9Z6FrsCv(kek9Pu6UAbT.NewLoadLength);
		double length2 = analyticalFrameData4.Length;
		if (!(num70 >= 0.0))
		{
			num70 = 0.0;
		}
		if (!(num70 <= length2))
		{
			num70 = length2;
		}
		if (!(num71 > 0.0))
		{
			num71 = 0.5;
		}
		if (!(num70 + num71 <= length2))
		{
			num71 = length2 - num70;
		}
		double num72 = num70 / length2;
		double num73 = (num70 + num71) / length2;
		double num74 = L8593YeyueU(analyticalFrameData4.X1);
		double num75 = Gc093dwUlEC(analyticalFrameData4.Y1);
		double num76 = L8593YeyueU(analyticalFrameData4.X2);
		double num77 = Gc093dwUlEC(analyticalFrameData4.Y2);
		double num78 = num74 + num72 * (num76 - num74);
		double num79 = num75 + num72 * (num77 - num75);
		double num80 = num74 + num73 * (num76 - num74);
		double num81 = num75 + num73 * (num77 - num75);
		double num82 = num80 - num78;
		double num83 = num81 - num79;
		double num84 = Math.Sqrt(num82 * num82 + num83 * num83);
		if (!(num84 > 0.001))
		{
			return;
		}
		double num85 = l4c9Z6FrsCv(kek9Pu6UAbT.PropLoadValue1);
		double num86 = l4c9Z6FrsCv(kek9Pu6UAbT.PropLoadValue2);
		double num87 = 3.0 + Math.Min(150.0, Math.Abs(num85) * kek9Pu6UAbT.LoadScale);
		double num88 = ((num86 != 0.0 && !(Math.Abs(num85 - num86) < 0.001)) ? (3.0 + Math.Min(150.0, Math.Abs(num86) * kek9Pu6UAbT.LoadScale)) : num87);
		double num89 = (0.0 - num83) / num84;
		double num90 = num82 / num84;
		SolidColorBrush solidColorBrush13 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(3, 169, 244));
		SolidColorBrush fill3 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(60, 3, 169, 244));
		Polygon polygon3 = new Polygon
		{
			Fill = fill3,
			Stroke = solidColorBrush13,
			StrokeThickness = 2.0,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
			IsHitTestVisible = false
		};
		polygon3.Points.Add(new Point(num78, num79));
		polygon3.Points.Add(new Point(num78 + num89 * num87, num79 + num90 * num87));
		polygon3.Points.Add(new Point(num80 + num89 * num88, num81 + num90 * num88));
		polygon3.Points.Add(new Point(num80, num81));
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon3);
		if (kek9Pu6UAbT.ShowLoadValues)
		{
			double num91 = (num78 + num80) / 2.0;
			double num92 = (num79 + num81) / 2.0;
			double num93 = Math.Atan2(num83, num82) * 180.0 / Math.PI;
			if (num93 <= 90.0)
			{
				if (!(num93 >= -90.0))
				{
					num93 += 180.0;
				}
			}
			else
			{
				num93 -= 180.0;
			}
			string text4 = ((Math.Abs(num85 - num86) >= 0.001) ? $"{num85}-{num86}" : $"{num85}");
			TextBlock child3 = new TextBlock
			{
				Text = text4 + " " + kek9Pu6UAbT.SelectedUnit + " (Preview)",
				Foreground = solidColorBrush13,
				FontSize = kek9Pu6UAbT.LabelFontSize,
				FontWeight = FontWeights.Bold,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				IsHitTestVisible = false
			};
			Border element12 = new Border
			{
				Width = 150.0,
				Child = child3,
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = new RotateTransform(num93),
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element12, num91 + num89 * (num87 + 6.0) - 75.0);
			Canvas.SetTop(element12, num92 + num90 * (num87 + 6.0) - 8.0);
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element12);
		}
		double num94 = (num87 + num88) / 2.0 + 25.0;
		double num95 = num76 - num74;
		double num96 = num77 - num75;
		double num97 = Math.Sqrt(num95 * num95 + num96 * num96);
		if (!(num97 <= 0.001))
		{
			double num98 = (0.0 - num96) / num97;
			double num99 = num95 / num97;
			Point val7 = new Point(num74 + num98 * num94, num75 + num99 * num94);
			Point val8 = new Point(num78 + num98 * num94, num79 + num99 * num94);
			Point val9 = new Point(num80 + num98 * num94, num81 + num99 * num94);
			Point point_3 = new Point(num76 + num98 * num94, num77 + num99 * num94);
			if (!(num70 <= 0.01))
			{
				O2k9ZwidEmL(val7, val8, $"{Math.Round(num70, 2)} m");
				z679ZrXktep(new Point(num74, num75), val7);
			}
			O2k9ZwidEmL(val8, val9, $"{Math.Round(num71, 2)} m", bool_8: true);
			z679ZrXktep(new Point(num78, num79), val8);
			z679ZrXktep(new Point(num80, num81), val9);
			double num100 = Math.Round(length2 - num70 - num71, 3);
			if (num100 > 0.01)
			{
				O2k9ZwidEmL(val9, point_3, $"{Math.Round(num100, 2)} m");
				z679ZrXktep(new Point(num76, num77), point_3);
			}
		}
		AnalyticalLoadData hrs8de9xQHPu17B8qxCP_ = new AnalyticalLoadData
		{
			RevitLoadId = -999,
			ElementId = analyticalFrameData4.RevitId,
			ElementType = "Beam",
			LoadType = "Line",
			StartOffset = num70,
			LoadLength = num71
		};
		ixc9ZXKIKdn(num78, num79, hrs8de9xQHPu17B8qxCP_, 1);
		ixc9ZXKIKdn(num80, num81, hrs8de9xQHPu17B8qxCP_, 2);
	}

	private void tOZ9ZiR4GnI()
	{
		SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54));
		AnalyticalModelError selectedError = kek9Pu6UAbT.SelectedError;
		double num = kek9Pu6UAbT.SelectedStory?.Elevation ?? 0.0;
		foreach (AnalyticalModelError modelError in kek9Pu6UAbT.ModelErrors)
		{
			if (!(Math.Abs(modelError.ErrorZ - num) > 2.0))
			{
				double num2 = L8593YeyueU(modelError.ErrorX);
				double num3 = Gc093dwUlEC(modelError.ErrorY);
				bool flag;
				double num4 = ((flag = selectedError != null && selectedError.ErrorType == modelError.ErrorType && selectedError.ErrorX == modelError.ErrorX && selectedError.ErrorY == modelError.ErrorY) ? 12.0 : 8.0);
				System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
				{
					X1 = num2 - num4,
					Y1 = num3 - num4,
					X2 = num2 + num4,
					Y2 = num3 + num4,
					Stroke = stroke,
					StrokeThickness = (flag ? 2.2 : 1.4) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false
				};
				System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
				{
					X1 = num2 - num4,
					Y1 = num3 + num4,
					X2 = num2 + num4,
					Y2 = num3 - num4,
					Stroke = stroke,
					StrokeThickness = (flag ? 2.2 : 1.4) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
				if (flag)
				{
					System.Windows.Shapes.Ellipse element3 = new System.Windows.Shapes.Ellipse
					{
						Width = 2.5 * num4,
						Height = 2.5 * num4,
						Stroke = stroke,
						StrokeThickness = 0.8 * kek9Pu6UAbT.LineThickness,
						IsHitTestVisible = false
					};
					Canvas.SetLeft(element3, num2 - 1.25 * num4);
					Canvas.SetTop(element3, num3 - 1.25 * num4);
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element3);
				}
			}
		}
	}

	private void TX79ZeG5wAK()
	{
		AnalyticalGridData X2KDUyqgFIj = kek9Pu6UAbT.AllGrids.FirstOrDefault((AnalyticalGridData g) => g.Name == kek9Pu6UAbT.SelectedElevationGridName);
		if (X2KDUyqgFIj == null)
		{
			return;
		}
		SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(80, 226, 226, 233));
		SolidColorBrush stroke2 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(80, 110, 160, 220));
		DoubleCollection strokeDashArray = new DoubleCollection(new double[2] { 4.0, 4.0 });
		double num = Gc093dwUlEC(oIq9PglqPfV);
		double num2 = Gc093dwUlEC(vgm9PaIp5h2);
		double num3 = L8593YeyueU(ycW9POKn8ZR);
		double num4 = L8593YeyueU(f9s9PqjMffF);
		foreach (AnalyticalStoryData allStory in kek9Pu6UAbT.AllStories)
		{
			if (!allStory.IsBase)
			{
				double num5 = Gc093dwUlEC(allStory.Elevation);
				System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
				{
					X1 = num3,
					Y1 = num5,
					X2 = num4,
					Y2 = num5,
					Stroke = stroke2,
					StrokeThickness = 1.0 * kek9Pu6UAbT.LineThickness,
					StrokeDashArray = strokeDashArray,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
				J2j9Zld6411(allStory.Name, num3 - 85.0, num5 - 8.0, 80.0, 16.0, System.Windows.Media.Color.FromRgb(110, 160, 220), bool_8: true);
				J2j9Zld6411(allStory.Name, num4 + 5.0, num5 - 8.0, 80.0, 16.0, System.Windows.Media.Color.FromRgb(110, 160, 220), bool_8: false);
			}
		}
		foreach (AnalyticalGridData item in kek9Pu6UAbT.AllGrids.Where((AnalyticalGridData g) => g.Direction != X2KDUyqgFIj.Direction).ToList())
		{
			double num6 = L8593YeyueU(item.Coordinate);
			System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
			{
				X1 = num6,
				Y1 = num + 30.0,
				X2 = num6,
				Y2 = num2 - 30.0,
				Stroke = stroke,
				StrokeThickness = 0.8 * kek9Pu6UAbT.LineThickness,
				StrokeDashArray = strokeDashArray,
				IsHitTestVisible = false
			};
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
			r0C9Zn9nZ9j(item.Name, num6, num + 30.0, bool_8: true);
			r0C9Zn9nZ9j(item.Name, num6, num2 - 30.0, bool_8: false);
		}
	}

	private void J2j9Zld6411(string string_2, double double_13, double double_14, double double_15, double double_16, System.Windows.Media.Color color_0, bool bool_8)
	{
		TextBlock child = new TextBlock
		{
			Text = string_2,
			Foreground = new SolidColorBrush(color_0),
			FontSize = kek9Pu6UAbT.LabelFontSize,
			FontWeight = FontWeights.SemiBold,
			TextAlignment = (bool_8 ? TextAlignment.Right : TextAlignment.Left),
			VerticalAlignment = VerticalAlignment.Center,
			IsHitTestVisible = false
		};
		Border element = new Border
		{
			Width = double_15,
			Height = double_16,
			Child = child,
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element, double_13);
		Canvas.SetTop(element, double_14);
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
	}

	private void dh19ZMCMBGR()
	{
		if (!kek9Pu6UAbT.ShowBeams)
		{
			return;
		}
		AnalyticalGridData analyticalGridData2 = kek9Pu6UAbT.AllGrids.FirstOrDefault((AnalyticalGridData analyticalGridData_1) => analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName);
		if (analyticalGridData2 == null)
		{
			return;
		}
		List<object> selectedElementsList = kek9Pu6UAbT.SelectedElementsList;
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 124, 0));
		double coordinate = analyticalGridData2.Coordinate;
		bool flag = analyticalGridData2.Direction == "X";
		foreach (AnalyticalFrameData beam in kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) => f.FrameType == "Beam"))
		{
			double num = (flag ? Math.Abs(beam.X1 - coordinate) : Math.Abs(beam.Y1 - coordinate));
			double num2 = (flag ? Math.Abs(beam.X2 - coordinate) : Math.Abs(beam.Y2 - coordinate));
			if (num < 1.0 && num2 < 1.0)
			{
				bool flag2 = selectedElementsList.Any((object e) => e is AnalyticalFrameData analyticalFrameData2 && analyticalFrameData2.RevitId == beam.RevitId);
				double double_ = (flag ? beam.Y1 : beam.X1);
				double double_2 = (flag ? beam.Y2 : beam.X2);
				double num3 = L8593YeyueU(double_);
				double num4 = Gc093dwUlEC(beam.Z1);
				double num5 = L8593YeyueU(double_2);
				double num6 = Gc093dwUlEC(beam.Z2);
				System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
				{
					X1 = num3,
					Y1 = num4,
					X2 = num5,
					Y2 = num6,
					Stroke = (flag2 ? solidColorBrush2 : solidColorBrush),
					StrokeThickness = (flag2 ? 2.2 : 1.2) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false,
					Tag = beam
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
				if (kek9Pu6UAbT.ShowBeamSectionNames)
				{
					double num7 = (num3 + num5) / 2.0;
					double num8 = (num4 + num6) / 2.0;
					TextBlock child = new TextBlock
					{
						Text = "B " + beam.SectionName,
						Foreground = (flag2 ? solidColorBrush2 : new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 180, 190))),
						FontSize = kek9Pu6UAbT.LabelFontSize,
						FontWeight = FontWeights.Bold,
						HorizontalAlignment = HorizontalAlignment.Center,
						VerticalAlignment = VerticalAlignment.Center,
						IsHitTestVisible = false
					};
					Border element2 = new Border
					{
						Width = 100.0,
						Height = 16.0,
						Child = child,
						IsHitTestVisible = false
					};
					Canvas.SetLeft(element2, num7 - 50.0);
					Canvas.SetTop(element2, num8 - 18.0);
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
				}
			}
		}
	}

	private void Bii9Z9yKdvd()
	{
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		if (!kek9Pu6UAbT.ShowColumns)
		{
			return;
		}
		AnalyticalGridData analyticalGridData2 = kek9Pu6UAbT.AllGrids.FirstOrDefault((AnalyticalGridData analyticalGridData_1) => analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName);
		if (analyticalGridData2 == null)
		{
			return;
		}
		List<object> selectedElementsList = kek9Pu6UAbT.SelectedElementsList;
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 124, 0));
		double coordinate = analyticalGridData2.Coordinate;
		bool flag = analyticalGridData2.Direction == "X";
		foreach (AnalyticalFrameData NEqDU8J3fDR in kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) => f.FrameType == "Column"))
		{
			if (((!flag) ? Math.Abs(NEqDU8J3fDR.Y1 - coordinate) : Math.Abs(NEqDU8J3fDR.X1 - coordinate)) < 1.0)
			{
				bool flag2 = selectedElementsList.Any((object e) => e is AnalyticalFrameData analyticalFrameData2 && analyticalFrameData2.RevitId == NEqDU8J3fDR.RevitId);
				double double_ = ((!flag) ? NEqDU8J3fDR.X1 : NEqDU8J3fDR.Y1);
				double double_2 = ((!flag) ? NEqDU8J3fDR.X2 : NEqDU8J3fDR.Y2);
				double num = L8593YeyueU(double_);
				double num2 = Gc093dwUlEC(NEqDU8J3fDR.Z1);
				double num3 = L8593YeyueU(double_2);
				double num4 = Gc093dwUlEC(NEqDU8J3fDR.Z2);
				System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
				{
					X1 = num,
					Y1 = num2,
					X2 = num3,
					Y2 = num4,
					Stroke = (flag2 ? solidColorBrush2 : solidColorBrush),
					StrokeThickness = (flag2 ? 2.5 : 1.6) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false,
					Tag = NEqDU8J3fDR
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
				if (kek9Pu6UAbT.ShowColumnSectionNames)
				{
					double num5 = (num + num3) / 2.0;
					double num6 = (num2 + num4) / 2.0;
					TextBlock child = new TextBlock
					{
						Text = "C " + NEqDU8J3fDR.SectionName,
						Foreground = (flag2 ? solidColorBrush2 : solidColorBrush),
						FontSize = kek9Pu6UAbT.LabelFontSize,
						FontWeight = FontWeights.Bold,
						HorizontalAlignment = HorizontalAlignment.Center,
						VerticalAlignment = VerticalAlignment.Center,
						IsHitTestVisible = false
					};
					Border element2 = new Border
					{
						Width = 120.0,
						Height = 16.0,
						Child = child,
						RenderTransformOrigin = new Point(0.5, 0.5),
						RenderTransform = new RotateTransform(-90.0),
						IsHitTestVisible = false
					};
					Canvas.SetLeft(element2, num5 + 10.0 - 60.0);
					Canvas.SetTop(element2, num6 - 8.0);
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
				}
			}
		}
	}

	private void YRn9Zx6EG0g()
	{
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		if (!kek9Pu6UAbT.ShowWalls)
		{
			return;
		}
		AnalyticalGridData analyticalGridData2 = kek9Pu6UAbT.AllGrids.FirstOrDefault((AnalyticalGridData g) => g.Name == kek9Pu6UAbT.SelectedElevationGridName);
		if (analyticalGridData2 == null)
		{
			return;
		}
		List<object> selectedElementsList = kek9Pu6UAbT.SelectedElementsList;
		double coordinate = analyticalGridData2.Coordinate;
		bool qVXDU7nMpet = analyticalGridData2.Direction == "X";
		foreach (AnalyticalAreaData NhaDUgGhDFo in kek9Pu6UAbT.AllAreas.Where((AnalyticalAreaData a) => a.AreaType == "Wall"))
		{
			bool flag = true;
			foreach (XYZ point in NhaDUgGhDFo.Points)
			{
				if (!((qVXDU7nMpet ? Math.Abs(point.X - coordinate) : Math.Abs(point.Y - coordinate)) <= 1.0))
				{
					flag = false;
					break;
				}
			}
			if (!flag || NhaDUgGhDFo.Points.Count < 3)
			{
				continue;
			}
			bool flag2;
			System.Windows.Media.Color color = ((flag2 = selectedElementsList.Any((object e) => e is AnalyticalAreaData analyticalAreaData2 && analyticalAreaData2.RevitId == NhaDUgGhDFo.RevitId)) ? System.Windows.Media.Color.FromArgb(70, 245, 124, 0) : System.Windows.Media.Color.FromArgb(45, 150, 150, 160));
			System.Windows.Media.Color color2 = (flag2 ? System.Windows.Media.Color.FromRgb(245, 124, 0) : System.Windows.Media.Color.FromRgb(150, 150, 160));
			Polygon polygon = new Polygon
			{
				Fill = new SolidColorBrush(color),
				Stroke = new SolidColorBrush(color2),
				StrokeThickness = ((!flag2) ? 1.2 : 2.0) * kek9Pu6UAbT.LineThickness,
				IsHitTestVisible = false,
				Tag = NhaDUgGhDFo
			};
			foreach (XYZ point2 in NhaDUgGhDFo.Points)
			{
				double double_ = (qVXDU7nMpet ? point2.Y : point2.X);
				polygon.Points.Add(new Point(L8593YeyueU(double_), Gc093dwUlEC(point2.Z)));
			}
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon);
			if (kek9Pu6UAbT.ShowWallSectionNames)
			{
				double double_2 = NhaDUgGhDFo.Points.Average((XYZ pt) => (!qVXDU7nMpet) ? pt.X : pt.Y);
				double double_3 = NhaDUgGhDFo.Points.Average((XYZ pt) => pt.Z);
				double num = L8593YeyueU(double_2);
				double num2 = Gc093dwUlEC(double_3);
				TextBlock child = new TextBlock
				{
					Text = NhaDUgGhDFo.SectionName,
					Foreground = ((!flag2) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(200, 200, 210)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 124, 0))),
					FontSize = 8.5,
					FontWeight = FontWeights.Bold,
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center,
					IsHitTestVisible = false
				};
				Border element = new Border
				{
					Width = 100.0,
					Height = 16.0,
					Child = child,
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element, num - 50.0);
				Canvas.SetTop(element, num2 - 8.0);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
			}
		}
	}

	private void J489ZmqTGkE()
	{
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		if (!kek9Pu6UAbT.ShowLoads)
		{
			return;
		}
		AnalyticalGridData analyticalGridData2 = kek9Pu6UAbT.AllGrids.FirstOrDefault((AnalyticalGridData analyticalGridData_1) => analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName);
		if (analyticalGridData2 == null)
		{
			return;
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 152, 0));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, 152, 0));
		double coordinate = analyticalGridData2.Coordinate;
		bool flag = analyticalGridData2.Direction == "X";
		foreach (AnalyticalLoadData load in kek9Pu6UAbT.AllLoads.Where((AnalyticalLoadData l) => l.ElementType == "Beam"))
		{
			if ((load.LoadType == "Line" && !kek9Pu6UAbT.ShowLineLoads) || (load.LoadType == "Area" && !kek9Pu6UAbT.ShowAreaLoads) || (kek9Pu6UAbT.SelectedLoadCaseName != "Tất cả Case" && load.LoadPattern != kek9Pu6UAbT.SelectedLoadCaseName))
			{
				continue;
			}
			bool flag2 = kek9Pu6UAbT.EeO9mB6W9uq(load);
			SolidColorBrush solidColorBrush3 = ((!flag2) ? solidColorBrush : new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 235, 59)));
			SolidColorBrush fill = ((!flag2) ? solidColorBrush2 : new SolidColorBrush(System.Windows.Media.Color.FromArgb(70, byte.MaxValue, 235, 59)));
			double strokeThickness = (flag2 ? 1.6 : 0.8) * kek9Pu6UAbT.LineThickness;
			AnalyticalFrameData analyticalFrameData2 = kek9Pu6UAbT.AllFrames.FirstOrDefault((AnalyticalFrameData b) => b.RevitId == load.ElementId);
			if (analyticalFrameData2 == null)
			{
				continue;
			}
			double num = (flag ? Math.Abs(analyticalFrameData2.X1 - coordinate) : Math.Abs(analyticalFrameData2.Y1 - coordinate));
			double num2 = ((!flag) ? Math.Abs(analyticalFrameData2.Y2 - coordinate) : Math.Abs(analyticalFrameData2.X2 - coordinate));
			if (!(num < 1.0) || !(num2 < 1.0))
			{
				continue;
			}
			double double_ = ((!flag) ? analyticalFrameData2.X1 : analyticalFrameData2.Y1);
			double double_2 = ((!flag) ? analyticalFrameData2.X2 : analyticalFrameData2.Y2);
			double num3 = L8593YeyueU(double_);
			double num4 = Gc093dwUlEC(analyticalFrameData2.Z1);
			double num5 = L8593YeyueU(double_2);
			double num6 = Gc093dwUlEC(analyticalFrameData2.Z2);
			double num7 = load.Value1;
			double num8 = load.Value2;
			if (!(num3 <= num5))
			{
				double num9 = num3;
				num3 = num5;
				num5 = num9;
				double num10 = num4;
				num4 = num6;
				num6 = num10;
				double num11 = num7;
				num7 = num8;
				num8 = num11;
			}
			double num12 = num5 - num3;
			double num13 = num6 - num4;
			double num14 = Math.Sqrt(num12 * num12 + num13 * num13);
			if (!(num14 > 0.001))
			{
				continue;
			}
			double num15 = 3.0 + Math.Min(150.0, Math.Abs(num7) * kek9Pu6UAbT.LoadScale);
			double num16 = ((num8 != 0.0 && !(Math.Abs(num7 - num8) < 0.001)) ? (3.0 + Math.Min(150.0, Math.Abs(num8) * kek9Pu6UAbT.LoadScale)) : num15);
			double num17 = num13 / num14;
			double num18 = (0.0 - num12) / num14;
			Polygon polygon = new Polygon
			{
				Fill = fill,
				Stroke = solidColorBrush3,
				StrokeThickness = strokeThickness,
				IsHitTestVisible = false
			};
			polygon.Points.Add(new Point(num3, num4));
			polygon.Points.Add(new Point(num3 + num17 * num15, num4 + num18 * num15));
			polygon.Points.Add(new Point(num5 + num17 * num16, num6 + num18 * num16));
			polygon.Points.Add(new Point(num5, num6));
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon);
			if (!kek9Pu6UAbT.ShowLoadValues)
			{
				continue;
			}
			double num19 = (num3 + num5) / 2.0;
			double num20 = (num4 + num6) / 2.0;
			double num21 = (num15 + num16) / 2.0;
			double num22 = Math.Atan2(num13, num12) * 180.0 / Math.PI;
			if (num22 <= 90.0)
			{
				if (!(num22 >= -90.0))
				{
					num22 += 180.0;
				}
			}
			else
			{
				num22 -= 180.0;
			}
			TextBlock child = new TextBlock
			{
				Text = load.DisplayValueString,
				Foreground = solidColorBrush3,
				FontSize = kek9Pu6UAbT.LabelFontSize,
				FontWeight = FontWeights.Bold,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				IsHitTestVisible = false
			};
			Border element = new Border
			{
				Width = 120.0,
				Height = 16.0,
				Child = child,
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = new RotateTransform(num22),
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element, num19 + num17 * (num21 + 6.0) - 60.0);
			Canvas.SetTop(element, num20 + num18 * (num21 + 6.0) - 8.0);
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		}
	}

	private void Dxg9ZjTB23S()
	{
		if (!kek9Pu6UAbT.ShowErrors)
		{
			return;
		}
		AnalyticalGridData analyticalGridData2 = kek9Pu6UAbT.AllGrids.FirstOrDefault((AnalyticalGridData analyticalGridData_1) => analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName);
		if (analyticalGridData2 == null)
		{
			return;
		}
		SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54));
		AnalyticalModelError selectedError = kek9Pu6UAbT.SelectedError;
		double coordinate = analyticalGridData2.Coordinate;
		bool flag = analyticalGridData2.Direction == "X";
		foreach (AnalyticalModelError modelError in kek9Pu6UAbT.ModelErrors)
		{
			if (!((flag ? Math.Abs(modelError.ErrorX - coordinate) : Math.Abs(modelError.ErrorY - coordinate)) > 1.0))
			{
				double double_ = (flag ? modelError.ErrorY : modelError.ErrorX);
				double num = L8593YeyueU(double_);
				double num2 = Gc093dwUlEC(modelError.ErrorZ);
				bool flag2;
				double num3 = ((!(flag2 = selectedError != null && selectedError.ErrorType == modelError.ErrorType && selectedError.ErrorX == modelError.ErrorX && selectedError.ErrorY == modelError.ErrorY)) ? 8.0 : 12.0);
				System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
				{
					X1 = num - num3,
					Y1 = num2 - num3,
					X2 = num + num3,
					Y2 = num2 + num3,
					Stroke = stroke,
					StrokeThickness = (flag2 ? 2.2 : 1.4) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false
				};
				System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
				{
					X1 = num - num3,
					Y1 = num2 + num3,
					X2 = num + num3,
					Y2 = num2 - num3,
					Stroke = stroke,
					StrokeThickness = ((!flag2) ? 1.4 : 2.2) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
			}
		}
	}

	private void sKb9ZNXmbq1()
	{
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1102: Unknown result type (might be due to invalid IL or missing references)
		//IL_1107: Unknown result type (might be due to invalid IL or missing references)
		//IL_1110: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b71: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_154f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1554: Unknown result type (might be due to invalid IL or missing references)
		//IL_157a: Unknown result type (might be due to invalid IL or missing references)
		//IL_157f: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_15cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1601: Unknown result type (might be due to invalid IL or missing references)
		//IL_160f: Unknown result type (might be due to invalid IL or missing references)
		//IL_161d: Unknown result type (might be due to invalid IL or missing references)
		//IL_162b: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_16db: Unknown result type (might be due to invalid IL or missing references)
		Rvk9ZJhnGYc(out var double_, out var double_2, out var double_3);
		double num = OIQ9PAgrDK7 * Math.PI / 180.0;
		double num2 = lwu9Pkq4jWZ * Math.PI / 180.0;
		double num3 = Math.Cos(num);
		double num4 = Math.Sin(num);
		double num5 = Math.Cos(num2);
		double num6 = Math.Sin(num2);
		List<AnalyticalFrameData> list = kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) => f.FrameType == "Beam").ToList();
		List<AnalyticalFrameData> list2 = kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) => f.FrameType == "Column").ToList();
		List<AnalyticalAreaData> list3 = kek9Pu6UAbT.AllAreas.Where((AnalyticalAreaData a) => a.AreaType == "Slab").ToList();
		List<AnalyticalAreaData> list4 = kek9Pu6UAbT.AllAreas.Where((AnalyticalAreaData a) => a.AreaType == "Wall").ToList();
		if (kek9Pu6UAbT.ShowGrids)
		{
			SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(50, 226, 226, 233));
			DoubleCollection strokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
			double double_4 = ((kek9Pu6UAbT.AllStories.Count > 0) ? kek9Pu6UAbT.AllStories.Min((AnalyticalStoryData s) => s.Elevation) : 0.0);
			double double_5 = (from g in kek9Pu6UAbT.AllGrids
				where g.Direction == "X"
				select g.Coordinate).DefaultIfEmpty(-10.0).Min();
			double double_6 = (from g in kek9Pu6UAbT.AllGrids
				where g.Direction == "X"
				select g.Coordinate).DefaultIfEmpty(10.0).Max();
			double double_7 = (from g in kek9Pu6UAbT.AllGrids
				where g.Direction == "Y"
				select g.Coordinate).DefaultIfEmpty(-10.0).Min();
			double double_8 = (from g in kek9Pu6UAbT.AllGrids
				where g.Direction == "Y"
				select g.Coordinate).DefaultIfEmpty(10.0).Max();
			foreach (AnalyticalGridData allGrid in kek9Pu6UAbT.AllGrids)
			{
				if (!(allGrid.Direction == "X"))
				{
					Point val = GDH9ZRp5luT(double_5, allGrid.Coordinate, double_4, double_, double_2, double_3, num3, num4, num5, num6);
					Point val2 = GDH9ZRp5luT(double_6, allGrid.Coordinate, double_4, double_, double_2, double_3, num3, num4, num5, num6);
					System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
					{
						X1 = val.X,
						Y1 = val.Y,
						X2 = val2.X,
						Y2 = val2.Y,
						Stroke = stroke,
						StrokeThickness = 0.5 * kek9Pu6UAbT.LineThickness,
						StrokeDashArray = strokeDashArray,
						IsHitTestVisible = false
					};
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
				}
				else
				{
					Point val3 = GDH9ZRp5luT(allGrid.Coordinate, double_7, double_4, double_, double_2, double_3, num3, num4, num5, num6);
					Point val4 = GDH9ZRp5luT(allGrid.Coordinate, double_8, double_4, double_, double_2, double_3, num3, num4, num5, num6);
					System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
					{
						X1 = val3.X,
						Y1 = val3.Y,
						X2 = val4.X,
						Y2 = val4.Y,
						Stroke = stroke,
						StrokeThickness = 0.5 * kek9Pu6UAbT.LineThickness,
						StrokeDashArray = strokeDashArray,
						IsHitTestVisible = false
					};
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
				}
			}
		}
		if (kek9Pu6UAbT.ShowSlabs)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(20, 74, 159, 229));
			SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(80, 74, 159, 229));
			SolidColorBrush solidColorBrush3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 124, 0));
			foreach (AnalyticalAreaData slab in list3)
			{
				if (slab.Points.Count < 3)
				{
					continue;
				}
				bool flag = kek9Pu6UAbT.SelectedElementsList.Any((object e) => e is AnalyticalAreaData analyticalAreaData3 && analyticalAreaData3.RevitId == slab.RevitId);
				Polygon polygon = new Polygon
				{
					Fill = (flag ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(70, 245, 124, 0)) : solidColorBrush),
					Stroke = ((!flag) ? solidColorBrush2 : solidColorBrush3),
					StrokeThickness = ((!flag) ? 0.8 : 2.0) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false
				};
				foreach (XYZ point in slab.Points)
				{
					Point value = GDH9ZRp5luT(point.X, point.Y, point.Z, double_, double_2, double_3, num3, num4, num5, num6);
					polygon.Points.Add(value);
				}
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon);
				if (kek9Pu6UAbT.ShowSlabSectionNames)
				{
					double double_9 = slab.Points.Average((XYZ p) => p.X);
					double double_10 = slab.Points.Average((XYZ p) => p.Y);
					double double_11 = slab.Points.Average((XYZ p) => p.Z);
					Point val5 = GDH9ZRp5luT(double_9, double_10, double_11, double_, double_2, double_3, num3, num4, num5, num6);
					TextBlock child = new TextBlock
					{
						Text = slab.SectionName,
						Foreground = ((!flag) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(110, 160, 220)) : solidColorBrush3),
						FontSize = kek9Pu6UAbT.LabelFontSize,
						FontWeight = FontWeights.Bold,
						HorizontalAlignment = HorizontalAlignment.Center,
						VerticalAlignment = VerticalAlignment.Center,
						IsHitTestVisible = false
					};
					Border element3 = new Border
					{
						Width = 100.0,
						Height = 20.0,
						Child = child,
						IsHitTestVisible = false
					};
					Canvas.SetLeft(element3, val5.X - 50.0);
					Canvas.SetTop(element3, val5.Y - 10.0);
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element3);
				}
			}
		}
		if (kek9Pu6UAbT.ShowWalls)
		{
			SolidColorBrush solidColorBrush4 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(25, 150, 150, 160));
			SolidColorBrush solidColorBrush5 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(90, 150, 150, 160));
			SolidColorBrush solidColorBrush6 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 124, 0));
			foreach (AnalyticalAreaData Ex9DU4DeV81 in list4)
			{
				if (Ex9DU4DeV81.Points.Count < 3)
				{
					continue;
				}
				bool flag2 = kek9Pu6UAbT.SelectedElementsList.Any((object e) => e is AnalyticalAreaData analyticalAreaData3 && analyticalAreaData3.RevitId == Ex9DU4DeV81.RevitId);
				Polygon polygon2 = new Polygon
				{
					Fill = ((!flag2) ? solidColorBrush4 : new SolidColorBrush(System.Windows.Media.Color.FromArgb(70, 245, 124, 0))),
					Stroke = (flag2 ? solidColorBrush6 : solidColorBrush5),
					StrokeThickness = (flag2 ? 2.0 : 1.2) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false
				};
				foreach (XYZ point2 in Ex9DU4DeV81.Points)
				{
					Point value2 = GDH9ZRp5luT(point2.X, point2.Y, point2.Z, double_, double_2, double_3, num3, num4, num5, num6);
					polygon2.Points.Add(value2);
				}
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon2);
				if (kek9Pu6UAbT.ShowWallSectionNames)
				{
					double double_12 = Ex9DU4DeV81.Points.Average((XYZ p) => p.X);
					double double_13 = Ex9DU4DeV81.Points.Average((XYZ p) => p.Y);
					double double_14 = Ex9DU4DeV81.Points.Average((XYZ p) => p.Z);
					Point val6 = GDH9ZRp5luT(double_12, double_13, double_14, double_, double_2, double_3, num3, num4, num5, num6);
					TextBlock child2 = new TextBlock
					{
						Text = Ex9DU4DeV81.SectionName,
						Foreground = ((!flag2) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 180, 190)) : solidColorBrush6),
						FontSize = kek9Pu6UAbT.LabelFontSize,
						FontWeight = FontWeights.Bold,
						HorizontalAlignment = HorizontalAlignment.Center,
						VerticalAlignment = VerticalAlignment.Center,
						IsHitTestVisible = false
					};
					Border element4 = new Border
					{
						Width = 100.0,
						Height = 20.0,
						Child = child2,
						IsHitTestVisible = false
					};
					Canvas.SetLeft(element4, val6.X - 50.0);
					Canvas.SetTop(element4, val6.Y - 10.0);
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element4);
				}
			}
		}
		if (kek9Pu6UAbT.ShowBeams)
		{
			SolidColorBrush solidColorBrush7 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229));
			SolidColorBrush solidColorBrush8 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 124, 0));
			foreach (AnalyticalFrameData beam in list)
			{
				bool flag3 = kek9Pu6UAbT.SelectedElementsList.Any((object e) => e is AnalyticalFrameData analyticalFrameData3 && analyticalFrameData3.RevitId == beam.RevitId);
				Point val7 = GDH9ZRp5luT(beam.X1, beam.Y1, beam.Z1, double_, double_2, double_3, num3, num4, num5, num6);
				Point val8 = GDH9ZRp5luT(beam.X2, beam.Y2, beam.Z2, double_, double_2, double_3, num3, num4, num5, num6);
				System.Windows.Shapes.Line element5 = new System.Windows.Shapes.Line
				{
					X1 = val7.X,
					Y1 = val7.Y,
					X2 = val8.X,
					Y2 = val8.Y,
					Stroke = (flag3 ? solidColorBrush8 : solidColorBrush7),
					StrokeThickness = ((!flag3) ? 1.2 : 2.2) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element5);
				if (!kek9Pu6UAbT.ShowBeamSectionNames)
				{
					continue;
				}
				double double_15 = (beam.X1 + beam.X2) / 2.0;
				double double_16 = (beam.Y1 + beam.Y2) / 2.0;
				double double_17 = (beam.Z1 + beam.Z2) / 2.0;
				Point val9 = GDH9ZRp5luT(double_15, double_16, double_17, double_, double_2, double_3, num3, num4, num5, num6);
				TextBlock child3 = new TextBlock
				{
					Text = "B " + beam.SectionName,
					Foreground = ((!flag3) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 180, 190)) : solidColorBrush8),
					FontSize = kek9Pu6UAbT.LabelFontSize,
					FontWeight = FontWeights.Bold,
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center,
					IsHitTestVisible = false
				};
				Border border = new Border
				{
					Width = 120.0,
					Height = 16.0,
					Child = child3,
					IsHitTestVisible = false
				};
				Canvas.SetLeft(border, val9.X - 60.0);
				Canvas.SetTop(border, val9.Y - 8.0);
				double x = val8.X - val7.X;
				double num7 = Math.Atan2(val8.Y - val7.Y, x) * 180.0 / Math.PI;
				if (num7 <= 90.0)
				{
					if (!(num7 >= -90.0))
					{
						num7 += 180.0;
					}
				}
				else
				{
					num7 -= 180.0;
				}
				TransformGroup transformGroup = new TransformGroup();
				transformGroup.Children.Add(new RotateTransform(num7));
				transformGroup.Children.Add(new TranslateTransform(0.0, -8.0));
				border.RenderTransform = transformGroup;
				border.RenderTransformOrigin = new Point(0.5, 0.5);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(border);
			}
		}
		if (kek9Pu6UAbT.ShowColumns)
		{
			SolidColorBrush solidColorBrush9 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80));
			SolidColorBrush solidColorBrush10 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 124, 0));
			foreach (AnalyticalFrameData w95DUAYONZr in list2)
			{
				bool flag4 = kek9Pu6UAbT.SelectedElementsList.Any((object e) => e is AnalyticalFrameData analyticalFrameData3 && analyticalFrameData3.RevitId == w95DUAYONZr.RevitId);
				Point val10 = GDH9ZRp5luT(w95DUAYONZr.X1, w95DUAYONZr.Y1, w95DUAYONZr.Z1, double_, double_2, double_3, num3, num4, num5, num6);
				Point val11 = GDH9ZRp5luT(w95DUAYONZr.X2, w95DUAYONZr.Y2, w95DUAYONZr.Z2, double_, double_2, double_3, num3, num4, num5, num6);
				System.Windows.Shapes.Line element6 = new System.Windows.Shapes.Line
				{
					X1 = val10.X,
					Y1 = val10.Y,
					X2 = val11.X,
					Y2 = val11.Y,
					Stroke = ((!flag4) ? solidColorBrush9 : solidColorBrush10),
					StrokeThickness = (flag4 ? 2.5 : 1.6) * kek9Pu6UAbT.LineThickness,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element6);
				if (!kek9Pu6UAbT.ShowColumnSectionNames)
				{
					continue;
				}
				double double_18 = (w95DUAYONZr.X1 + w95DUAYONZr.X2) / 2.0;
				double double_19 = (w95DUAYONZr.Y1 + w95DUAYONZr.Y2) / 2.0;
				double double_20 = (w95DUAYONZr.Z1 + w95DUAYONZr.Z2) / 2.0;
				Point val12 = GDH9ZRp5luT(double_18, double_19, double_20, double_, double_2, double_3, num3, num4, num5, num6);
				TextBlock child4 = new TextBlock
				{
					Text = "C " + w95DUAYONZr.SectionName,
					Foreground = ((!flag4) ? solidColorBrush9 : solidColorBrush10),
					FontSize = kek9Pu6UAbT.LabelFontSize,
					FontWeight = FontWeights.Bold,
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center,
					IsHitTestVisible = false
				};
				Border border2 = new Border
				{
					Width = 100.0,
					Height = 16.0,
					Child = child4,
					IsHitTestVisible = false
				};
				Canvas.SetLeft(border2, val12.X - 50.0);
				Canvas.SetTop(border2, val12.Y - 8.0);
				double x2 = val11.X - val10.X;
				double num8 = Math.Atan2(val11.Y - val10.Y, x2) * 180.0 / Math.PI;
				if (num8 <= 90.0)
				{
					if (!(num8 >= -90.0))
					{
						num8 += 180.0;
					}
				}
				else
				{
					num8 -= 180.0;
				}
				TransformGroup transformGroup2 = new TransformGroup();
				transformGroup2.Children.Add(new RotateTransform(num8));
				transformGroup2.Children.Add(new TranslateTransform(0.0, -8.0));
				border2.RenderTransform = transformGroup2;
				border2.RenderTransformOrigin = new Point(0.5, 0.5);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(border2);
			}
		}
		if (kek9Pu6UAbT.ShowLoads)
		{
			SolidColorBrush solidColorBrush11 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 152, 0));
			SolidColorBrush solidColorBrush12 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, 152, 0));
			foreach (AnalyticalLoadData load in kek9Pu6UAbT.AllLoads.Where((AnalyticalLoadData l) => l.ElementType == "Beam"))
			{
				if ((load.LoadType == "Line" && !kek9Pu6UAbT.ShowLineLoads) || (load.LoadType == "Area" && !kek9Pu6UAbT.ShowAreaLoads) || (kek9Pu6UAbT.SelectedLoadCaseName != "Tất cả Case" && load.LoadPattern != kek9Pu6UAbT.SelectedLoadCaseName))
				{
					continue;
				}
				bool flag5 = kek9Pu6UAbT.EeO9mB6W9uq(load);
				SolidColorBrush solidColorBrush13 = ((!flag5) ? solidColorBrush11 : new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 235, 59)));
				SolidColorBrush fill = ((!flag5) ? solidColorBrush12 : new SolidColorBrush(System.Windows.Media.Color.FromArgb(70, byte.MaxValue, 235, 59)));
				double strokeThickness = (flag5 ? 1.5 : 0.6) * kek9Pu6UAbT.LineThickness;
				AnalyticalFrameData analyticalFrameData2 = kek9Pu6UAbT.AllFrames.FirstOrDefault((AnalyticalFrameData b) => b.RevitId == load.ElementId);
				if (analyticalFrameData2 == null)
				{
					continue;
				}
				double num9 = analyticalFrameData2.X2 - analyticalFrameData2.X1;
				double num10 = analyticalFrameData2.Y2 - analyticalFrameData2.Y1;
				double num11 = analyticalFrameData2.Z2 - analyticalFrameData2.Z1;
				double num12 = Math.Sqrt(num9 * num9 + num10 * num10 + num11 * num11);
				if (num12 > 0.001)
				{
					double num13 = Math.Abs(load.Value1) * 0.05 * kek9Pu6UAbT.LoadScale;
					double val13 = ((load.Value2 != 0.0 && !(Math.Abs(load.Value1 - load.Value2) < 0.001)) ? (Math.Abs(load.Value2) * 0.05 * kek9Pu6UAbT.LoadScale) : num13);
					num13 = Math.Max(0.1, Math.Min(3.0, num13));
					val13 = Math.Max(0.1, Math.Min(3.0, val13));
					Point value3 = GDH9ZRp5luT(analyticalFrameData2.X1, analyticalFrameData2.Y1, analyticalFrameData2.Z1, double_, double_2, double_3, num3, num4, num5, num6);
					Point value4 = GDH9ZRp5luT(analyticalFrameData2.X1, analyticalFrameData2.Y1, analyticalFrameData2.Z1 + num13, double_, double_2, double_3, num3, num4, num5, num6);
					Point value5 = GDH9ZRp5luT(analyticalFrameData2.X2, analyticalFrameData2.Y2, analyticalFrameData2.Z2 + val13, double_, double_2, double_3, num3, num4, num5, num6);
					Point value6 = GDH9ZRp5luT(analyticalFrameData2.X2, analyticalFrameData2.Y2, analyticalFrameData2.Z2, double_, double_2, double_3, num3, num4, num5, num6);
					Polygon polygon3 = new Polygon
					{
						Fill = fill,
						Stroke = solidColorBrush13,
						StrokeThickness = strokeThickness,
						IsHitTestVisible = false
					};
					polygon3.Points.Add(value3);
					polygon3.Points.Add(value4);
					polygon3.Points.Add(value5);
					polygon3.Points.Add(value6);
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon3);
					if (kek9Pu6UAbT.ShowLoadValues && num12 > 1.5)
					{
						Point val14 = GDH9ZRp5luT((analyticalFrameData2.X1 + analyticalFrameData2.X2) / 2.0, (analyticalFrameData2.Y1 + analyticalFrameData2.Y2) / 2.0, (analyticalFrameData2.Z1 + analyticalFrameData2.Z2) / 2.0 + (num13 + val13) / 2.0 + 0.15, double_, double_2, double_3, num3, num4, num5, num6);
						TextBlock child5 = new TextBlock
						{
							Text = load.DisplayValueString,
							Foreground = solidColorBrush13,
							FontSize = kek9Pu6UAbT.LabelFontSize,
							FontWeight = FontWeights.Bold,
							HorizontalAlignment = HorizontalAlignment.Center,
							VerticalAlignment = VerticalAlignment.Center,
							IsHitTestVisible = false
						};
						Border element7 = new Border
						{
							Width = 100.0,
							Height = 16.0,
							Child = child5,
							IsHitTestVisible = false
						};
						Canvas.SetLeft(element7, val14.X - 50.0);
						Canvas.SetTop(element7, val14.Y - 8.0);
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element7);
					}
				}
			}
			foreach (AnalyticalLoadData load2 in kek9Pu6UAbT.AllLoads.Where((AnalyticalLoadData l) => l.ElementType == "Slab"))
			{
				if (!kek9Pu6UAbT.ShowAreaLoads || (kek9Pu6UAbT.SelectedLoadCaseName != "Tất cả Case" && load2.LoadPattern != kek9Pu6UAbT.SelectedLoadCaseName))
				{
					continue;
				}
				AnalyticalAreaData analyticalAreaData2 = kek9Pu6UAbT.AllAreas.FirstOrDefault((AnalyticalAreaData s) => s.AreaType == "Slab" && s.RevitId == load2.ElementId);
				if (analyticalAreaData2 != null && analyticalAreaData2.Points.Count > 0)
				{
					double double_21 = analyticalAreaData2.Points.Average((XYZ p) => p.X);
					double double_22 = analyticalAreaData2.Points.Average((XYZ p) => p.Y);
					double double_23 = analyticalAreaData2.Points.Average((XYZ p) => p.Z);
					Point val15 = GDH9ZRp5luT(double_21, double_22, double_23, double_, double_2, double_3, num3, num4, num5, num6);
					if (kek9Pu6UAbT.ShowLoadValues)
					{
						SolidColorBrush foreground = ((!kek9Pu6UAbT.EeO9mB6W9uq(load2)) ? solidColorBrush11 : new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 235, 59)));
						TextBlock child6 = new TextBlock
						{
							Text = load2.DisplayValueString + " (" + load2.LoadPattern + ")",
							Foreground = foreground,
							FontSize = kek9Pu6UAbT.LabelFontSize,
							FontWeight = FontWeights.Bold,
							TextAlignment = TextAlignment.Center,
							HorizontalAlignment = HorizontalAlignment.Center,
							VerticalAlignment = VerticalAlignment.Center,
							IsHitTestVisible = false
						};
						Border element8 = new Border
						{
							Width = 120.0,
							Height = 16.0,
							Child = child6,
							IsHitTestVisible = false
						};
						Canvas.SetLeft(element8, val15.X - 60.0);
						Canvas.SetTop(element8, val15.Y - 8.0);
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element8);
					}
				}
			}
		}
		if (kek9Pu6UAbT.ShowNodes)
		{
			GLl9Z3pQh8a(double_, double_2, double_3, num3, num4, num5, num6);
		}
	}

	private void dDn9ZcCD4ML()
	{
		if (!kek9Pu6UAbT.ShowNodes)
		{
			return;
		}
		List<XYZ> list = new List<XYZ>();
		double z = kek9Pu6UAbT.SelectedStory?.Elevation ?? 0.0;
		if (kek9Pu6UAbT.ShowBeams)
		{
			foreach (AnalyticalFrameData beam in kek9Pu6UAbT.Beams)
			{
				list.Add(new XYZ(beam.X1, beam.Y1, z));
				list.Add(new XYZ(beam.X2, beam.Y2, z));
			}
		}
		if (kek9Pu6UAbT.ShowColumns)
		{
			foreach (AnalyticalFrameData column in kek9Pu6UAbT.Columns)
			{
				list.Add(new XYZ(column.X1, column.Y1, z));
			}
		}
		if (kek9Pu6UAbT.ShowSlabs)
		{
			foreach (AnalyticalAreaData slab in kek9Pu6UAbT.Slabs)
			{
				if (slab.Points == null)
				{
					continue;
				}
				foreach (XYZ point in slab.Points)
				{
					list.Add(new XYZ(point.X, point.Y, z));
				}
			}
		}
		if (kek9Pu6UAbT.ShowWalls)
		{
			foreach (AnalyticalAreaData wall in kek9Pu6UAbT.Walls)
			{
				if (wall.Points == null)
				{
					continue;
				}
				foreach (XYZ point2 in wall.Points)
				{
					list.Add(new XYZ(point2.X, point2.Y, z));
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		List<XYZ> list2 = new List<XYZ>();
		foreach (XYZ item in list)
		{
			bool flag = false;
			for (int i = 0; i < list2.Count; i++)
			{
				if (!(VeA9PUoPKaZ(item.X, item.Y, list2[i].X, list2[i].Y) >= 0.015))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list2.Add(item);
			}
		}
		double num = Math.Max(1.5, kek9Pu6UAbT.NodeSize);
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(46, 125, 50));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54));
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(198, 40, 40));
		foreach (XYZ item2 in list2)
		{
			int num2 = 0;
			foreach (AnalyticalFrameData beam2 in kek9Pu6UAbT.Beams)
			{
				double num3 = VeA9PUoPKaZ(item2.X, item2.Y, beam2.X1, beam2.Y1);
				double num4 = VeA9PUoPKaZ(item2.X, item2.Y, beam2.X2, beam2.Y2);
				if (!(num3 >= 0.015) || !(num4 >= 0.015))
				{
					num2++;
				}
				else if (B499ZPENgfJ(item2.X, item2.Y, beam2.X1, beam2.Y1, beam2.X2, beam2.Y2) < 0.015)
				{
					num2++;
				}
			}
			foreach (AnalyticalFrameData column2 in kek9Pu6UAbT.Columns)
			{
				if (VeA9PUoPKaZ(item2.X, item2.Y, column2.X1, column2.Y1) < 0.015)
				{
					num2++;
				}
			}
			foreach (AnalyticalAreaData slab2 in kek9Pu6UAbT.Slabs)
			{
				if (slab2.Points == null || slab2.Points.Count < 3)
				{
					continue;
				}
				bool flag2 = false;
				for (int j = 0; j < slab2.Points.Count; j++)
				{
					XYZ xYZ = slab2.Points[j];
					XYZ xYZ2 = slab2.Points[(j + 1) % slab2.Points.Count];
					if (VeA9PUoPKaZ(item2.X, item2.Y, xYZ.X, xYZ.Y) >= 0.015)
					{
						if (!(B499ZPENgfJ(item2.X, item2.Y, xYZ.X, xYZ.Y, xYZ2.X, xYZ2.Y) >= 0.015))
						{
							flag2 = true;
							break;
						}
						continue;
					}
					flag2 = true;
					break;
				}
				if (flag2)
				{
					num2++;
				}
			}
			foreach (AnalyticalAreaData wall2 in kek9Pu6UAbT.Walls)
			{
				if (wall2.Points == null || wall2.Points.Count < 2)
				{
					continue;
				}
				bool flag3 = false;
				for (int k = 0; k < wall2.Points.Count; k++)
				{
					XYZ xYZ3 = wall2.Points[k];
					XYZ xYZ4 = wall2.Points[(k + 1) % wall2.Points.Count];
					if (VeA9PUoPKaZ(item2.X, item2.Y, xYZ3.X, xYZ3.Y) >= 0.015)
					{
						if (!(B499ZPENgfJ(item2.X, item2.Y, xYZ3.X, xYZ3.Y, xYZ4.X, xYZ4.Y) >= 0.015))
						{
							flag3 = true;
							break;
						}
						continue;
					}
					flag3 = true;
					break;
				}
				if (flag3)
				{
					num2++;
				}
			}
			bool flag4 = num2 >= 2;
			double num5 = L8593YeyueU(item2.X);
			double num6 = Gc093dwUlEC(item2.Y);
			System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
			{
				Width = 2.0 * num,
				Height = 2.0 * num,
				Fill = ((!flag4) ? solidColorBrush3 : solidColorBrush),
				Stroke = (flag4 ? solidColorBrush2 : solidColorBrush4),
				StrokeThickness = 0.8 * kek9Pu6UAbT.LineThickness,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element, num5 - num);
			Canvas.SetTop(element, num6 - num);
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		}
	}

	private void AH49ZT08Njl()
	{
		if (!kek9Pu6UAbT.ShowNodes)
		{
			return;
		}
		AnalyticalGridData analyticalGridData2 = kek9Pu6UAbT.AllGrids.FirstOrDefault((AnalyticalGridData g) => g.Name == kek9Pu6UAbT.SelectedElevationGridName);
		if (analyticalGridData2 == null)
		{
			return;
		}
		double oVkDLHeBaAC = analyticalGridData2.Coordinate;
		bool JEGDLs2dEqW = analyticalGridData2.Direction == "X";
		List<XYZ> list = new List<XYZ>();
		List<AnalyticalFrameData> list2 = kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) =>
		{
			if (!(f.FrameType == "Beam"))
			{
				return false;
			}
			if (!JEGDLs2dEqW)
			{
				if (!(Math.Abs(f.Y1 - oVkDLHeBaAC) >= 1.0))
				{
					return Math.Abs(f.Y2 - oVkDLHeBaAC) < 1.0;
				}
				return false;
			}
			return Math.Abs(f.X1 - oVkDLHeBaAC) < 1.0 && Math.Abs(f.X2 - oVkDLHeBaAC) < 1.0;
		}).ToList();
		foreach (AnalyticalFrameData item in list2)
		{
			double x = (JEGDLs2dEqW ? item.Y1 : item.X1);
			double x2 = (JEGDLs2dEqW ? item.Y2 : item.X2);
			list.Add(new XYZ(x, item.Z1, 0.0));
			list.Add(new XYZ(x2, item.Z2, 0.0));
		}
		List<AnalyticalFrameData> list3 = kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) => f.FrameType == "Column" && ((!JEGDLs2dEqW) ? (Math.Abs(f.Y1 - oVkDLHeBaAC) < 1.0) : (Math.Abs(f.X1 - oVkDLHeBaAC) < 1.0))).ToList();
		foreach (AnalyticalFrameData item2 in list3)
		{
			double x3 = ((!JEGDLs2dEqW) ? item2.X1 : item2.Y1);
			double x4 = (JEGDLs2dEqW ? item2.Y2 : item2.X2);
			list.Add(new XYZ(x3, item2.Z1, 0.0));
			list.Add(new XYZ(x4, item2.Z2, 0.0));
		}
		List<AnalyticalAreaData> list4 = kek9Pu6UAbT.AllAreas.Where((AnalyticalAreaData a) => a.AreaType == "Wall" && a.Points.All((XYZ pt) => JEGDLs2dEqW ? (Math.Abs(pt.X - oVkDLHeBaAC) < 1.0) : (Math.Abs(pt.Y - oVkDLHeBaAC) < 1.0))).ToList();
		foreach (AnalyticalAreaData item3 in list4)
		{
			foreach (XYZ point in item3.Points)
			{
				double x5 = ((!JEGDLs2dEqW) ? point.X : point.Y);
				list.Add(new XYZ(x5, point.Z, 0.0));
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		List<XYZ> list5 = new List<XYZ>();
		foreach (XYZ item4 in list)
		{
			bool flag = false;
			for (int num = 0; num < list5.Count; num++)
			{
				if (!(VeA9PUoPKaZ(item4.X, item4.Y, list5[num].X, list5[num].Y) >= 0.015))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list5.Add(item4);
			}
		}
		double num2 = Math.Max(1.5, kek9Pu6UAbT.NodeSize);
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(46, 125, 50));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54));
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(198, 40, 40));
		foreach (XYZ item5 in list5)
		{
			int num3 = 0;
			foreach (AnalyticalFrameData item6 in list2)
			{
				double double_ = ((!JEGDLs2dEqW) ? item6.X1 : item6.Y1);
				double num4 = (JEGDLs2dEqW ? item6.Y2 : item6.X2);
				double num5 = VeA9PUoPKaZ(item5.X, item5.Y, double_, item6.Z1);
				double num6 = VeA9PUoPKaZ(item5.X, item5.Y, num4, item6.Z2);
				if (!(num5 >= 0.015) || num6 < 0.015)
				{
					num3++;
				}
				else if (B499ZPENgfJ(item5.X, item5.Y, double_, item6.Z1, num4, item6.Z2) < 0.015)
				{
					num3++;
				}
			}
			foreach (AnalyticalFrameData item7 in list3)
			{
				double double_2 = ((!JEGDLs2dEqW) ? item7.X1 : item7.Y1);
				double num7 = (JEGDLs2dEqW ? item7.Y2 : item7.X2);
				double num8 = VeA9PUoPKaZ(item5.X, item5.Y, double_2, item7.Z1);
				double num9 = VeA9PUoPKaZ(item5.X, item5.Y, num7, item7.Z2);
				if (!(num8 >= 0.015) || num9 < 0.015)
				{
					num3++;
				}
				else if (B499ZPENgfJ(item5.X, item5.Y, double_2, item7.Z1, num7, item7.Z2) < 0.015)
				{
					num3++;
				}
			}
			foreach (AnalyticalAreaData item8 in list4)
			{
				if (item8.Points == null || item8.Points.Count < 2)
				{
					continue;
				}
				bool flag2 = false;
				for (int num10 = 0; num10 < item8.Points.Count; num10++)
				{
					XYZ xYZ = item8.Points[num10];
					XYZ xYZ2 = item8.Points[(num10 + 1) % item8.Points.Count];
					double double_3 = (JEGDLs2dEqW ? xYZ.Y : xYZ.X);
					double double_4 = ((!JEGDLs2dEqW) ? xYZ2.X : xYZ2.Y);
					if (VeA9PUoPKaZ(item5.X, item5.Y, double_3, xYZ.Z) >= 0.015)
					{
						if (!(B499ZPENgfJ(item5.X, item5.Y, double_3, xYZ.Z, double_4, xYZ2.Z) >= 0.015))
						{
							flag2 = true;
							break;
						}
						continue;
					}
					flag2 = true;
					break;
				}
				if (flag2)
				{
					num3++;
				}
			}
			bool flag3 = num3 >= 2;
			double num11 = L8593YeyueU(item5.X);
			double num12 = Gc093dwUlEC(item5.Y);
			System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
			{
				Width = 2.0 * num2,
				Height = 2.0 * num2,
				Fill = (flag3 ? solidColorBrush : solidColorBrush3),
				Stroke = ((!flag3) ? solidColorBrush4 : solidColorBrush2),
				StrokeThickness = 0.8 * kek9Pu6UAbT.LineThickness,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element, num11 - num2);
			Canvas.SetTop(element, num12 - num2);
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		}
	}

	private void GLl9Z3pQh8a(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19)
	{
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		if (!kek9Pu6UAbT.ShowNodes)
		{
			return;
		}
		List<XYZ> list = new List<XYZ>();
		foreach (AnalyticalFrameData allFrame in kek9Pu6UAbT.AllFrames)
		{
			if ((!(allFrame.FrameType == "Beam") || kek9Pu6UAbT.ShowBeams) && (!(allFrame.FrameType == "Column") || kek9Pu6UAbT.ShowColumns))
			{
				list.Add(new XYZ(allFrame.X1, allFrame.Y1, allFrame.Z1));
				list.Add(new XYZ(allFrame.X2, allFrame.Y2, allFrame.Z2));
			}
		}
		foreach (AnalyticalAreaData allArea in kek9Pu6UAbT.AllAreas)
		{
			if ((allArea.AreaType == "Slab" && !kek9Pu6UAbT.ShowSlabs) || (allArea.AreaType == "Wall" && !kek9Pu6UAbT.ShowWalls) || allArea.Points == null)
			{
				continue;
			}
			foreach (XYZ point in allArea.Points)
			{
				list.Add(point);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		List<XYZ> list2 = new List<XYZ>();
		foreach (XYZ item in list)
		{
			bool flag = false;
			for (int i = 0; i < list2.Count; i++)
			{
				if (!(item.DistanceTo(list2[i]) >= 0.015))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list2.Add(item);
			}
		}
		double num = Math.Max(1.5, kek9Pu6UAbT.NodeSize);
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(46, 125, 50));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54));
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(198, 40, 40));
		foreach (XYZ item2 in list2)
		{
			int num2 = 0;
			foreach (AnalyticalFrameData allFrame2 in kek9Pu6UAbT.AllFrames)
			{
				XYZ xYZ = new XYZ(allFrame2.X1, allFrame2.Y1, allFrame2.Z1);
				XYZ xYZ2 = new XYZ(allFrame2.X2, allFrame2.Y2, allFrame2.Z2);
				if (!(item2.DistanceTo(xYZ) >= 0.015) || !(item2.DistanceTo(xYZ2) >= 0.015))
				{
					num2++;
				}
				else if (vwn9ZZqrMNj(item2, xYZ, xYZ2) < 0.015)
				{
					num2++;
				}
			}
			foreach (AnalyticalAreaData allArea2 in kek9Pu6UAbT.AllAreas)
			{
				if (allArea2.Points == null || allArea2.Points.Count < 2)
				{
					continue;
				}
				bool flag2 = false;
				for (int j = 0; j < allArea2.Points.Count; j++)
				{
					XYZ xYZ3 = allArea2.Points[j];
					XYZ xyz_ = allArea2.Points[(j + 1) % allArea2.Points.Count];
					if (item2.DistanceTo(xYZ3) >= 0.015)
					{
						if (!(vwn9ZZqrMNj(item2, xYZ3, xyz_) >= 0.015))
						{
							flag2 = true;
							break;
						}
						continue;
					}
					flag2 = true;
					break;
				}
				if (flag2)
				{
					num2++;
				}
			}
			bool flag3 = num2 >= 2;
			Point val = GDH9ZRp5luT(item2.X, item2.Y, item2.Z, double_13, double_14, double_15, double_16, double_17, double_18, double_19);
			System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
			{
				Width = 2.0 * num,
				Height = 2.0 * num,
				Fill = ((!flag3) ? solidColorBrush3 : solidColorBrush),
				Stroke = ((!flag3) ? solidColorBrush4 : solidColorBrush2),
				StrokeThickness = 0.8 * kek9Pu6UAbT.LineThickness,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element, val.X - num);
			Canvas.SetTop(element, val.Y - num);
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		}
	}

	private double vwn9ZZqrMNj(XYZ xyz_4, XYZ xyz_5, XYZ xyz_6)
	{
		XYZ xYZ = xyz_6 - xyz_5;
		double num = xYZ.X * xYZ.X + xYZ.Y * xYZ.Y + xYZ.Z * xYZ.Z;
		if (num >= 1E-06)
		{
			XYZ xYZ2 = xyz_4 - xyz_5;
			double val = (xYZ2.X * xYZ.X + xYZ2.Y * xYZ.Y + xYZ2.Z * xYZ.Z) / num;
			val = Math.Max(0.0, Math.Min(1.0, val));
			XYZ source = xyz_5 + val * xYZ;
			return xyz_4.DistanceTo(source);
		}
		return xyz_4.DistanceTo(xyz_5);
	}

	private double B499ZPENgfJ(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		double num = double_17 - double_15;
		double num2 = double_18 - double_16;
		double num3 = double_13 - double_15;
		double num4 = double_14 - double_16;
		double num5 = num * num + num2 * num2;
		if (num5 >= 1E-06)
		{
			double val = (num3 * num + num4 * num2) / num5;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num6 = double_15 + val * num;
			double num7 = double_16 + val * num2;
			return Math.Sqrt((double_13 - num6) * (double_13 - num6) + (double_14 - num7) * (double_14 - num7));
		}
		return Math.Sqrt(num3 * num3 + num4 * num4);
	}

	private Point GDH9ZRp5luT(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		double num = double_13 - double_16;
		double num2 = double_14 - double_17;
		double num3 = double_15 - double_18;
		double num4 = num * double_19 - num2 * double_20;
		double num5 = (num * double_20 + num2 * double_19) * double_22 + num3 * double_21;
		double num6 = 55.0 + (num4 - ycW9POKn8ZR) * ACX9PKIxRqu;
		double num7 = 55.0 + (vgm9PaIp5h2 - num5) * ACX9PKIxRqu;
		return new Point(num6, num7);
	}

	private void Rvk9ZJhnGYc(out double double_13, out double double_14, out double double_15)
	{
		double_13 = 0.0;
		double_14 = 0.0;
		double_15 = 0.0;
		List<XYZ> list = new List<XYZ>();
		foreach (AnalyticalFrameData allFrame in kek9Pu6UAbT.AllFrames)
		{
			list.Add(new XYZ(allFrame.X1, allFrame.Y1, allFrame.Z1));
			list.Add(new XYZ(allFrame.X2, allFrame.Y2, allFrame.Z2));
		}
		foreach (AnalyticalAreaData allArea in kek9Pu6UAbT.AllAreas)
		{
			foreach (XYZ point in allArea.Points)
			{
				list.Add(point);
			}
		}
		if (list.Count > 0)
		{
			double_13 = list.Average((XYZ p) => p.X);
			double_14 = list.Average((XYZ p) => p.Y);
			double_15 = list.Average((XYZ p) => p.Z);
		}
	}

	private void bk89ZDYNkPr(Point point_3)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_0a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_19da: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_19eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1795: Unknown result type (might be due to invalid IL or missing references)
		//IL_179a: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_237b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1416: Unknown result type (might be due to invalid IL or missing references)
		//IL_141b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1424: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aac: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2096: Unknown result type (might be due to invalid IL or missing references)
		//IL_209b: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_211d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2122: Unknown result type (might be due to invalid IL or missing references)
		//IL_2125: Unknown result type (might be due to invalid IL or missing references)
		//IL_212c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2134: Unknown result type (might be due to invalid IL or missing references)
		//IL_213c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2144: Unknown result type (might be due to invalid IL or missing references)
		//IL_1243: Unknown result type (might be due to invalid IL or missing references)
		//IL_222d: Unknown result type (might be due to invalid IL or missing references)
		//IL_222e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2230: Unknown result type (might be due to invalid IL or missing references)
		//IL_1267: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee5: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1286: Unknown result type (might be due to invalid IL or missing references)
		//IL_128b: Unknown result type (might be due to invalid IL or missing references)
		//IL_129b: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1581: Unknown result type (might be due to invalid IL or missing references)
		//IL_1586: Unknown result type (might be due to invalid IL or missing references)
		//IL_158f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0deb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08db: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ed: Unknown result type (might be due to invalid IL or missing references)
		double num = 15.0;
		double num2 = kek9Pu6UAbT.SelectedStory?.Elevation ?? 0.0;
		bool flag = (int)Keyboard.Modifiers == 2;
		List<object> list_ = new List<object>(kek9Pu6UAbT.SelectedElementsList);
		if (kek9Pu6UAbT.SelectedViewModeIndex != 1)
		{
			if (kek9Pu6UAbT.SelectedViewModeIndex != 2)
			{
				if (kek9Pu6UAbT.ShowErrors)
				{
					AnalyticalModelError analyticalModelError = null;
					double num3 = double.MaxValue;
					foreach (AnalyticalModelError modelError in kek9Pu6UAbT.ModelErrors)
					{
						if (!(Math.Abs(modelError.ErrorZ - num2) > 2.0))
						{
							double num4 = L8593YeyueU(modelError.ErrorX);
							double num5 = Gc093dwUlEC(modelError.ErrorY);
							double num6 = Math.Sqrt(Math.Pow(num4 - point_3.X, 2.0) + Math.Pow(num5 - point_3.Y, 2.0));
							if (num6 < num3)
							{
								num3 = num6;
								analyticalModelError = modelError;
							}
						}
					}
					if (analyticalModelError != null && num3 < num)
					{
						kek9Pu6UAbT.SelectedError = analyticalModelError;
						kek9Pu6UAbT.SelectedElementsList = new List<object>();
						Wep9ZvrqyXo();
						return;
					}
				}
				if (kek9Pu6UAbT.ShowLoads)
				{
					AnalyticalLoadData analyticalLoadData = null;
					double num7 = double.MaxValue;
					foreach (AnalyticalLoadData load in kek9Pu6UAbT.SimulatedLoads)
					{
						if (Math.Abs((load.StartZ + load.EndZ) / 2.0 - num2) > 0.5)
						{
							continue;
						}
						double num8 = 0.0;
						double num9 = 0.0;
						double num10 = 0.0;
						double num11 = 0.0;
						if (load.ElementType == "Beam")
						{
							AnalyticalFrameData analyticalFrameData2 = kek9Pu6UAbT.Beams.FirstOrDefault((AnalyticalFrameData b) => b.RevitId == load.ElementId);
							if (analyticalFrameData2 != null)
							{
								num8 = L8593YeyueU((load.StartX == 0.0 && load.StartY == 0.0) ? analyticalFrameData2.X1 : load.StartX);
								num9 = Gc093dwUlEC((load.StartX == 0.0 && load.StartY == 0.0) ? analyticalFrameData2.Y1 : load.StartY);
								num10 = L8593YeyueU((load.EndX == 0.0 && load.EndY == 0.0) ? analyticalFrameData2.X2 : load.EndX);
								num11 = Gc093dwUlEC((load.EndX == 0.0 && load.EndY == 0.0) ? analyticalFrameData2.Y2 : load.EndY);
							}
							else
							{
								num8 = L8593YeyueU(load.StartX);
								num9 = Gc093dwUlEC(load.StartY);
								num10 = L8593YeyueU(load.EndX);
								num11 = Gc093dwUlEC(load.EndY);
							}
						}
						else
						{
							num8 = L8593YeyueU(load.StartX);
							num9 = Gc093dwUlEC(load.StartY);
							num10 = L8593YeyueU(load.EndX);
							num11 = Gc093dwUlEC(load.EndY);
						}
						double num12 = num10 - num8;
						double num13 = num11 - num9;
						double num14 = Math.Sqrt(num12 * num12 + num13 * num13);
						if (!(num14 > 0.001))
						{
							continue;
						}
						Point val = new Point(num8, num9);
						Point val2 = new Point(num10, num11);
						double num15 = cJy9ZG56d5N(point_3, val, val2);
						if (!(num15 >= num7) && num15 <= 12.0)
						{
							num7 = num15;
							analyticalLoadData = load;
						}
						if (kek9Pu6UAbT.ShowLoadDiagram)
						{
							double num16 = 3.0 + Math.Min(150.0, Math.Abs(load.Value1) * kek9Pu6UAbT.LoadScale);
							double num17 = ((load.Value2 != 0.0 && !(Math.Abs(load.Value1 - load.Value2) < 0.001)) ? (3.0 + Math.Min(150.0, Math.Abs(load.Value2) * kek9Pu6UAbT.LoadScale)) : num16);
							double num18 = (0.0 - num13) / num14;
							double num19 = num12 / num14;
							Point val3 = new Point(num8 + num18 * num16, num9 + num19 * num16);
							Point val4 = new Point(num10 + num18 * num17, num11 + num19 * num17);
							if (nra9ZhXhRtp(point_3, new List<Point> { val, val3, val4, val2 }) && num7 > 1.0)
							{
								num7 = 1.0;
								analyticalLoadData = load;
							}
							double val5 = cJy9ZG56d5N(point_3, val3, val4);
							double val6 = cJy9ZG56d5N(point_3, val, val3);
							double val7 = cJy9ZG56d5N(point_3, val2, val4);
							double num20 = Math.Min(val5, Math.Min(val6, val7));
							if (num20 < num7 && num20 < num)
							{
								num7 = num20;
								analyticalLoadData = load;
							}
						}
					}
					if (analyticalLoadData != null)
					{
						kek9Pu6UAbT.F1i9mbLnX52(analyticalLoadData, flag);
						kek9Pu6UAbT.SelectedElementsList = new List<object>();
						kek9Pu6UAbT.SelectedError = null;
						Wep9ZvrqyXo();
						xhc93z8v1Zp();
						return;
					}
					AnalyticalLoadData analyticalLoadData2 = null;
					double num21 = double.MaxValue;
					foreach (AnalyticalLoadData load2 in kek9Pu6UAbT.Loads)
					{
						if (!(load2.ElementType == "Beam"))
						{
							if (!(load2.ElementType == "Slab"))
							{
								continue;
							}
							AnalyticalAreaData analyticalAreaData2 = kek9Pu6UAbT.Slabs.FirstOrDefault((AnalyticalAreaData s) => s.RevitId == load2.ElementId);
							if (analyticalAreaData2 != null && analyticalAreaData2.Points.Count > 0)
							{
								double double_ = analyticalAreaData2.Points.Average((XYZ p) => p.X);
								double double_2 = analyticalAreaData2.Points.Average((XYZ p) => p.Y);
								double num22 = L8593YeyueU(double_);
								double num23 = Gc093dwUlEC(double_2);
								double num24 = Math.Sqrt(Math.Pow(num22 - point_3.X, 2.0) + Math.Pow(num23 - point_3.Y, 2.0));
								if (num24 < num21 && num24 < num + 15.0)
								{
									num21 = num24;
									analyticalLoadData2 = load2;
								}
							}
							continue;
						}
						AnalyticalFrameData analyticalFrameData3 = kek9Pu6UAbT.Beams.FirstOrDefault((AnalyticalFrameData b) => b.RevitId == load2.ElementId);
						if (analyticalFrameData3 == null)
						{
							continue;
						}
						bool flag2 = load2.StartX != 0.0 || load2.StartY != 0.0 || load2.EndX != 0.0 || load2.EndY != 0.0;
						double num25 = L8593YeyueU((!flag2) ? analyticalFrameData3.X1 : load2.StartX);
						double num26 = Gc093dwUlEC(flag2 ? load2.StartY : analyticalFrameData3.Y1);
						double num27 = L8593YeyueU((!flag2) ? analyticalFrameData3.X2 : load2.EndX);
						double num28 = Gc093dwUlEC(flag2 ? load2.EndY : analyticalFrameData3.Y2);
						double num29 = num27 - num25;
						double num30 = num28 - num26;
						double num31 = Math.Sqrt(num29 * num29 + num30 * num30);
						if (!(num31 > 0.001))
						{
							continue;
						}
						Point val8 = new Point(num25, num26);
						Point val9 = new Point(num27, num28);
						if (!kek9Pu6UAbT.ShowLoadDiagram || !kek9Pu6UAbT.ShowBeams)
						{
							double num32 = cJy9ZG56d5N(point_3, val8, val9);
							if (num32 < num21 && num32 <= 10.0)
							{
								num21 = num32;
								analyticalLoadData2 = load2;
							}
						}
						if (kek9Pu6UAbT.ShowLoadDiagram)
						{
							double num33 = 3.0 + Math.Min(150.0, Math.Abs(load2.Value1) * kek9Pu6UAbT.LoadScale);
							double num34 = ((load2.Value2 != 0.0 && !(Math.Abs(load2.Value1 - load2.Value2) < 0.001)) ? (3.0 + Math.Min(150.0, Math.Abs(load2.Value2) * kek9Pu6UAbT.LoadScale)) : num33);
							double num35 = (0.0 - num30) / num31;
							double num36 = num29 / num31;
							Point val10 = new Point(num25 + num35 * num33, num26 + num36 * num33);
							Point val11 = new Point(num27 + num35 * num34, num28 + num36 * num34);
							double num37 = cJy9ZG56d5N(point_3, val8, val9);
							if ((!kek9Pu6UAbT.ShowBeams || !(num37 <= 5.0)) && nra9ZhXhRtp(point_3, new List<Point> { val8, val10, val11, val9 }))
							{
								analyticalLoadData2 = load2;
								num21 = 0.0;
								break;
							}
							double val12 = cJy9ZG56d5N(point_3, val10, val11);
							double val13 = cJy9ZG56d5N(point_3, val8, val10);
							double val14 = cJy9ZG56d5N(point_3, val9, val11);
							double num38 = Math.Min(val12, Math.Min(val13, val14));
							if (num38 < num21 && num38 < num)
							{
								num21 = num38;
								analyticalLoadData2 = load2;
							}
						}
					}
					if (analyticalLoadData2 != null)
					{
						kek9Pu6UAbT.F1i9mbLnX52(analyticalLoadData2, flag);
						kek9Pu6UAbT.SelectedElementsList = new List<object>();
						kek9Pu6UAbT.SelectedError = null;
						Wep9ZvrqyXo();
						xhc93z8v1Zp();
						return;
					}
				}
				if (kek9Pu6UAbT.ShowColumns)
				{
					AnalyticalFrameData analyticalFrameData4 = null;
					double num39 = double.MaxValue;
					foreach (AnalyticalFrameData column in kek9Pu6UAbT.Columns)
					{
						double num40 = L8593YeyueU(column.X1);
						double num41 = Gc093dwUlEC(column.Y1);
						double num42 = Math.Sqrt(Math.Pow(num40 - point_3.X, 2.0) + Math.Pow(num41 - point_3.Y, 2.0));
						if (num42 < num39)
						{
							num39 = num42;
							analyticalFrameData4 = column;
						}
					}
					if (analyticalFrameData4 != null && num39 < num)
					{
						HA79Zb5L5pL(analyticalFrameData4, flag, list_);
						kek9Pu6UAbT.SelectedError = null;
						Wep9ZvrqyXo();
						return;
					}
				}
				if (kek9Pu6UAbT.ShowBeams)
				{
					AnalyticalFrameData analyticalFrameData5 = null;
					double num43 = double.MaxValue;
					foreach (AnalyticalFrameData beam in kek9Pu6UAbT.Beams)
					{
						double num44 = L8593YeyueU(beam.X1);
						double num45 = Gc093dwUlEC(beam.Y1);
						double num46 = L8593YeyueU(beam.X2);
						double num47 = Gc093dwUlEC(beam.Y2);
						double num48 = cJy9ZG56d5N(point_3, new Point(num44, num45), new Point(num46, num47));
						if (num48 < num43)
						{
							num43 = num48;
							analyticalFrameData5 = beam;
						}
					}
					if (analyticalFrameData5 != null && !(num43 >= num))
					{
						HA79Zb5L5pL(analyticalFrameData5, flag, list_);
						kek9Pu6UAbT.SelectedError = null;
						Wep9ZvrqyXo();
						return;
					}
				}
				if (kek9Pu6UAbT.ShowWalls)
				{
					AnalyticalAreaData analyticalAreaData3 = null;
					double num49 = double.MaxValue;
					foreach (AnalyticalAreaData wall in kek9Pu6UAbT.Walls)
					{
						for (int num50 = 0; num50 < wall.Points.Count; num50++)
						{
							XYZ xYZ = wall.Points[num50];
							XYZ xYZ2 = wall.Points[(num50 + 1) % wall.Points.Count];
							double num51 = L8593YeyueU(xYZ.X);
							double num52 = Gc093dwUlEC(xYZ.Y);
							double num53 = L8593YeyueU(xYZ2.X);
							double num54 = Gc093dwUlEC(xYZ2.Y);
							double num55 = cJy9ZG56d5N(point_3, new Point(num51, num52), new Point(num53, num54));
							if (!(num55 >= num49))
							{
								num49 = num55;
								analyticalAreaData3 = wall;
							}
						}
					}
					if (analyticalAreaData3 != null && num49 < num)
					{
						HA79Zb5L5pL(analyticalAreaData3, flag, list_);
						kek9Pu6UAbT.SelectedError = null;
						Wep9ZvrqyXo();
						return;
					}
				}
				if (kek9Pu6UAbT.ShowSlabs)
				{
					AnalyticalAreaData analyticalAreaData4 = null;
					foreach (AnalyticalAreaData slab in kek9Pu6UAbT.Slabs)
					{
						if (slab.Points.Count >= 3)
						{
							List<Point> list_2 = ((IEnumerable<XYZ>)slab.Points).Select((Func<XYZ, Point>)((XYZ xyz_4) =>
							{
								//IL_0018: Unknown result type (might be due to invalid IL or missing references)
								return new Point(L8593YeyueU(xyz_4.X), Gc093dwUlEC(xyz_4.Y));
							})).ToList();
							if (nra9ZhXhRtp(point_3, list_2))
							{
								analyticalAreaData4 = slab;
								break;
							}
						}
					}
					if (analyticalAreaData4 != null)
					{
						HA79Zb5L5pL(analyticalAreaData4, flag, list_);
						kek9Pu6UAbT.SelectedError = null;
						Wep9ZvrqyXo();
						return;
					}
				}
				if (!flag)
				{
					kek9Pu6UAbT.SelectedElementsList = new List<object>();
					kek9Pu6UAbT.FnA9mvFUjOF();
				}
				kek9Pu6UAbT.SelectedError = null;
				Wep9ZvrqyXo();
				return;
			}
			Rvk9ZJhnGYc(out var double_3, out var double_4, out var double_5);
			double num56 = OIQ9PAgrDK7 * Math.PI / 180.0;
			double num57 = lwu9Pkq4jWZ * Math.PI / 180.0;
			double double_6 = Math.Cos(num56);
			double double_7 = Math.Sin(num56);
			double double_8 = Math.Cos(num57);
			double double_9 = Math.Sin(num57);
			if (kek9Pu6UAbT.ShowColumns)
			{
				AnalyticalFrameData analyticalFrameData6 = null;
				double num58 = double.MaxValue;
				foreach (AnalyticalFrameData item5 in kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) => f.FrameType == "Column"))
				{
					Point point_4 = GDH9ZRp5luT(item5.X1, item5.Y1, item5.Z1, double_3, double_4, double_5, double_6, double_7, double_8, double_9);
					Point point_5 = GDH9ZRp5luT(item5.X2, item5.Y2, item5.Z2, double_3, double_4, double_5, double_6, double_7, double_8, double_9);
					double num59 = cJy9ZG56d5N(point_3, point_4, point_5);
					if (num59 < num58 && num59 < num)
					{
						num58 = num59;
						analyticalFrameData6 = item5;
					}
				}
				if (analyticalFrameData6 != null)
				{
					HA79Zb5L5pL(analyticalFrameData6, flag, list_);
					kek9Pu6UAbT.SelectedError = null;
					Wep9ZvrqyXo();
					xhc93z8v1Zp();
					return;
				}
			}
			AnalyticalFrameData analyticalFrameData7 = null;
			double num60 = double.MaxValue;
			if (kek9Pu6UAbT.ShowBeams)
			{
				foreach (AnalyticalFrameData item6 in kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) => f.FrameType == "Beam"))
				{
					Point point_6 = GDH9ZRp5luT(item6.X1, item6.Y1, item6.Z1, double_3, double_4, double_5, double_6, double_7, double_8, double_9);
					Point point_7 = GDH9ZRp5luT(item6.X2, item6.Y2, item6.Z2, double_3, double_4, double_5, double_6, double_7, double_8, double_9);
					double num61 = cJy9ZG56d5N(point_3, point_6, point_7);
					if (num61 < num60)
					{
						num60 = num61;
						analyticalFrameData7 = item6;
					}
				}
			}
			if (analyticalFrameData7 == null || num60 > 7.0)
			{
				if (kek9Pu6UAbT.ShowLoads)
				{
					AnalyticalLoadData analyticalLoadData3 = null;
					double num62 = double.MaxValue;
					foreach (AnalyticalLoadData load3 in kek9Pu6UAbT.AllLoads)
					{
						if (!(load3.ElementType == "Beam"))
						{
							if (!(load3.ElementType == "Slab") || !kek9Pu6UAbT.ShowAreaLoads || (kek9Pu6UAbT.SelectedLoadCaseName != "Tất cả Case" && load3.LoadPattern != kek9Pu6UAbT.SelectedLoadCaseName))
							{
								continue;
							}
							AnalyticalAreaData analyticalAreaData5 = kek9Pu6UAbT.AllAreas.FirstOrDefault((AnalyticalAreaData s) => s.AreaType == "Slab" && s.RevitId == load3.ElementId);
							if (analyticalAreaData5 != null && analyticalAreaData5.Points.Count > 0)
							{
								double double_10 = analyticalAreaData5.Points.Average((XYZ p) => p.X);
								double double_11 = analyticalAreaData5.Points.Average((XYZ p) => p.Y);
								double double_12 = analyticalAreaData5.Points.Average((XYZ p) => p.Z);
								Point val15 = GDH9ZRp5luT(double_10, double_11, double_12, double_3, double_4, double_5, double_6, double_7, double_8, double_9);
								double num63 = Math.Sqrt(Math.Pow(val15.X - point_3.X, 2.0) + Math.Pow(val15.Y - point_3.Y, 2.0));
								if (num63 < num62 && num63 < num + 15.0)
								{
									num62 = num63;
									analyticalLoadData3 = load3;
								}
							}
						}
						else
						{
							if ((load3.LoadType == "Line" && !kek9Pu6UAbT.ShowLineLoads) || (load3.LoadType == "Area" && !kek9Pu6UAbT.ShowAreaLoads) || (kek9Pu6UAbT.SelectedLoadCaseName != "Tất cả Case" && load3.LoadPattern != kek9Pu6UAbT.SelectedLoadCaseName))
							{
								continue;
							}
							AnalyticalFrameData analyticalFrameData8 = kek9Pu6UAbT.AllFrames.FirstOrDefault((AnalyticalFrameData b) => b.RevitId == load3.ElementId);
							if (analyticalFrameData8 != null)
							{
								double num64 = Math.Abs(load3.Value1) * 0.05 * kek9Pu6UAbT.LoadScale;
								double val16 = ((load3.Value2 != 0.0 && !(Math.Abs(load3.Value1 - load3.Value2) < 0.001)) ? (Math.Abs(load3.Value2) * 0.05 * kek9Pu6UAbT.LoadScale) : num64);
								num64 = Math.Max(0.1, Math.Min(3.0, num64));
								val16 = Math.Max(0.1, Math.Min(3.0, val16));
								Point item = GDH9ZRp5luT(analyticalFrameData8.X1, analyticalFrameData8.Y1, analyticalFrameData8.Z1, double_3, double_4, double_5, double_6, double_7, double_8, double_9);
								Point val17 = GDH9ZRp5luT(analyticalFrameData8.X1, analyticalFrameData8.Y1, analyticalFrameData8.Z1 + num64, double_3, double_4, double_5, double_6, double_7, double_8, double_9);
								Point val18 = GDH9ZRp5luT(analyticalFrameData8.X2, analyticalFrameData8.Y2, analyticalFrameData8.Z2 + val16, double_3, double_4, double_5, double_6, double_7, double_8, double_9);
								Point item2 = GDH9ZRp5luT(analyticalFrameData8.X2, analyticalFrameData8.Y2, analyticalFrameData8.Z2, double_3, double_4, double_5, double_6, double_7, double_8, double_9);
								if (nra9ZhXhRtp(point_3, new List<Point> { item, val17, val18, item2 }))
								{
									analyticalLoadData3 = load3;
									num62 = 0.0;
									break;
								}
								double num65 = cJy9ZG56d5N(point_3, val17, val18);
								if (num65 < num62 && num65 < num)
								{
									num62 = num65;
									analyticalLoadData3 = load3;
								}
							}
						}
					}
					if (analyticalLoadData3 != null)
					{
						kek9Pu6UAbT.F1i9mbLnX52(analyticalLoadData3, flag);
						kek9Pu6UAbT.SelectedElementsList = new List<object>();
						kek9Pu6UAbT.SelectedError = null;
						Wep9ZvrqyXo();
						xhc93z8v1Zp();
						return;
					}
				}
				if (analyticalFrameData7 == null || !(num60 < num))
				{
					if (kek9Pu6UAbT.ShowWalls)
					{
						AnalyticalAreaData analyticalAreaData6 = null;
						double num66 = double.MaxValue;
						foreach (AnalyticalAreaData item7 in kek9Pu6UAbT.AllAreas.Where((AnalyticalAreaData a) => a.AreaType == "Wall"))
						{
							if (item7.Points.Count < 3)
							{
								continue;
							}
							List<Point> list = new List<Point>();
							foreach (XYZ point in item7.Points)
							{
								list.Add(GDH9ZRp5luT(point.X, point.Y, point.Z, double_3, double_4, double_5, double_6, double_7, double_8, double_9));
							}
							if (!nra9ZhXhRtp(point_3, list))
							{
								for (int num67 = 0; num67 < list.Count; num67++)
								{
									Point point_8 = list[num67];
									Point point_9 = list[(num67 + 1) % list.Count];
									double num68 = cJy9ZG56d5N(point_3, point_8, point_9);
									if (!(num68 >= num66) && num68 < num)
									{
										num66 = num68;
										analyticalAreaData6 = item7;
									}
								}
								continue;
							}
							analyticalAreaData6 = item7;
							break;
						}
						if (analyticalAreaData6 != null)
						{
							HA79Zb5L5pL(analyticalAreaData6, flag, list_);
							kek9Pu6UAbT.SelectedError = null;
							Wep9ZvrqyXo();
							xhc93z8v1Zp();
							return;
						}
					}
					if (kek9Pu6UAbT.ShowSlabs)
					{
						AnalyticalAreaData analyticalAreaData7 = null;
						foreach (AnalyticalAreaData item8 in kek9Pu6UAbT.AllAreas.Where((AnalyticalAreaData a) => a.AreaType == "Slab"))
						{
							if (item8.Points.Count < 3)
							{
								continue;
							}
							List<Point> list2 = new List<Point>();
							foreach (XYZ point2 in item8.Points)
							{
								list2.Add(GDH9ZRp5luT(point2.X, point2.Y, point2.Z, double_3, double_4, double_5, double_6, double_7, double_8, double_9));
							}
							if (nra9ZhXhRtp(point_3, list2))
							{
								analyticalAreaData7 = item8;
								break;
							}
						}
						if (analyticalAreaData7 != null)
						{
							HA79Zb5L5pL(analyticalAreaData7, flag, list_);
							kek9Pu6UAbT.SelectedError = null;
							Wep9ZvrqyXo();
							xhc93z8v1Zp();
							return;
						}
					}
					if (!flag)
					{
						kek9Pu6UAbT.SelectedElementsList = new List<object>();
					}
					kek9Pu6UAbT.SelectedError = null;
					Wep9ZvrqyXo();
					xhc93z8v1Zp();
				}
				else
				{
					HA79Zb5L5pL(analyticalFrameData7, flag, list_);
					kek9Pu6UAbT.SelectedError = null;
					Wep9ZvrqyXo();
					xhc93z8v1Zp();
				}
			}
			else
			{
				HA79Zb5L5pL(analyticalFrameData7, flag, list_);
				kek9Pu6UAbT.SelectedError = null;
				Wep9ZvrqyXo();
				xhc93z8v1Zp();
			}
			return;
		}
		AnalyticalGridData analyticalGridData2 = kek9Pu6UAbT.AllGrids.FirstOrDefault((AnalyticalGridData analyticalGridData_1) => analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName);
		if (analyticalGridData2 == null)
		{
			return;
		}
		double coordinate = analyticalGridData2.Coordinate;
		bool ph2DLC2nFTn = analyticalGridData2.Direction == "X";
		AnalyticalFrameData analyticalFrameData9 = null;
		double num69 = double.MaxValue;
		foreach (AnalyticalFrameData item9 in kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) => f.FrameType == "Column"))
		{
			if (!(((!ph2DLC2nFTn) ? Math.Abs(item9.Y1 - coordinate) : Math.Abs(item9.X1 - coordinate)) > 1.0))
			{
				double double_13 = ((!ph2DLC2nFTn) ? item9.X1 : item9.Y1);
				double num70 = L8593YeyueU(double_13);
				double num71 = Gc093dwUlEC(item9.Z1);
				double num72 = Gc093dwUlEC(item9.Z2);
				double num73 = cJy9ZG56d5N(point_3, new Point(num70, num71), new Point(num70, num72));
				if (num73 < num69)
				{
					num69 = num73;
					analyticalFrameData9 = item9;
				}
			}
		}
		if (analyticalFrameData9 == null || !(num69 < num))
		{
			AnalyticalFrameData analyticalFrameData10 = null;
			double num74 = double.MaxValue;
			foreach (AnalyticalFrameData item10 in kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) => f.FrameType == "Beam"))
			{
				double num75 = (ph2DLC2nFTn ? Math.Abs(item10.X1 - coordinate) : Math.Abs(item10.Y1 - coordinate));
				double num76 = (ph2DLC2nFTn ? Math.Abs(item10.X2 - coordinate) : Math.Abs(item10.Y2 - coordinate));
				if (!(num75 > 1.0) && !(num76 > 1.0))
				{
					double double_14 = ((!ph2DLC2nFTn) ? item10.X1 : item10.Y1);
					double double_15 = (ph2DLC2nFTn ? item10.Y2 : item10.X2);
					double num77 = L8593YeyueU(double_14);
					double num78 = Gc093dwUlEC(item10.Z1);
					double num79 = L8593YeyueU(double_15);
					double num80 = Gc093dwUlEC(item10.Z2);
					double num81 = cJy9ZG56d5N(point_3, new Point(num77, num78), new Point(num79, num80));
					if (num81 < num74)
					{
						num74 = num81;
						analyticalFrameData10 = item10;
					}
				}
			}
			if (analyticalFrameData10 == null || !(num74 <= 7.0))
			{
				if (kek9Pu6UAbT.ShowLoads)
				{
					AnalyticalLoadData analyticalLoadData4 = null;
					double num82 = double.MaxValue;
					foreach (AnalyticalLoadData load4 in kek9Pu6UAbT.AllLoads.Where((AnalyticalLoadData l) => l.ElementType == "Beam"))
					{
						if ((load4.LoadType == "Line" && !kek9Pu6UAbT.ShowLineLoads) || (load4.LoadType == "Area" && !kek9Pu6UAbT.ShowAreaLoads) || (kek9Pu6UAbT.SelectedLoadCaseName != "Tất cả Case" && load4.LoadPattern != kek9Pu6UAbT.SelectedLoadCaseName))
						{
							continue;
						}
						AnalyticalFrameData analyticalFrameData11 = kek9Pu6UAbT.AllFrames.FirstOrDefault((AnalyticalFrameData b) => b.RevitId == load4.ElementId);
						if (analyticalFrameData11 == null)
						{
							continue;
						}
						double num83 = (ph2DLC2nFTn ? Math.Abs(analyticalFrameData11.X1 - coordinate) : Math.Abs(analyticalFrameData11.Y1 - coordinate));
						double num84 = ((!ph2DLC2nFTn) ? Math.Abs(analyticalFrameData11.Y2 - coordinate) : Math.Abs(analyticalFrameData11.X2 - coordinate));
						if (!(num83 < 1.0) || !(num84 < 1.0))
						{
							continue;
						}
						double double_16 = ((!ph2DLC2nFTn) ? analyticalFrameData11.X1 : analyticalFrameData11.Y1);
						double double_17 = ((!ph2DLC2nFTn) ? analyticalFrameData11.X2 : analyticalFrameData11.Y2);
						double num85 = L8593YeyueU(double_16);
						double num86 = Gc093dwUlEC(analyticalFrameData11.Z1);
						double num87 = L8593YeyueU(double_17);
						double num88 = Gc093dwUlEC(analyticalFrameData11.Z2);
						double num89 = load4.Value1;
						double num90 = load4.Value2;
						if (!(num85 <= num87))
						{
							double num91 = num85;
							num85 = num87;
							num87 = num91;
							double num92 = num86;
							num86 = num88;
							num88 = num92;
							double num93 = num89;
							num89 = num90;
							num90 = num93;
						}
						double num94 = num87 - num85;
						double num95 = num88 - num86;
						double num96 = Math.Sqrt(num94 * num94 + num95 * num95);
						if (num96 > 0.001)
						{
							double num97 = 3.0 + Math.Min(150.0, Math.Abs(num89) * kek9Pu6UAbT.LoadScale);
							double num98 = ((num90 != 0.0 && !(Math.Abs(num89 - num90) < 0.001)) ? (3.0 + Math.Min(150.0, Math.Abs(num90) * kek9Pu6UAbT.LoadScale)) : num97);
							double num99 = num95 / num96;
							double num100 = (0.0 - num94) / num96;
							Point item3 = new Point(num85, num86);
							Point val19 = new Point(num85 + num99 * num97, num86 + num100 * num97);
							Point val20 = new Point(num87 + num99 * num98, num88 + num100 * num98);
							Point item4 = new Point(num87, num88);
							if (nra9ZhXhRtp(point_3, new List<Point> { item3, val19, val20, item4 }))
							{
								analyticalLoadData4 = load4;
								num82 = 0.0;
								break;
							}
							double num101 = cJy9ZG56d5N(point_3, val19, val20);
							if (num101 < num82 && num101 < num)
							{
								num82 = num101;
								analyticalLoadData4 = load4;
							}
						}
					}
					if (analyticalLoadData4 != null)
					{
						kek9Pu6UAbT.F1i9mbLnX52(analyticalLoadData4, flag);
						kek9Pu6UAbT.SelectedElementsList = new List<object>();
						kek9Pu6UAbT.SelectedError = null;
						Wep9ZvrqyXo();
						xhc93z8v1Zp();
						return;
					}
				}
				if (analyticalFrameData10 == null || !(num74 < num))
				{
					AnalyticalAreaData analyticalAreaData8 = null;
					foreach (AnalyticalAreaData item11 in kek9Pu6UAbT.AllAreas.Where((AnalyticalAreaData a) => a.AreaType == "Wall"))
					{
						bool flag3 = true;
						foreach (XYZ point3 in item11.Points)
						{
							if (!(((!ph2DLC2nFTn) ? Math.Abs(point3.Y - coordinate) : Math.Abs(point3.X - coordinate)) <= 1.0))
							{
								flag3 = false;
								break;
							}
						}
						if (flag3 && item11.Points.Count >= 3)
						{
							List<Point> list_3 = ((IEnumerable<XYZ>)item11.Points).Select((Func<XYZ, Point>)((XYZ pt) =>
							{
								//IL_0032: Unknown result type (might be due to invalid IL or missing references)
								return new Point(L8593YeyueU((!ph2DLC2nFTn) ? pt.X : pt.Y), Gc093dwUlEC(pt.Z));
							})).ToList();
							if (nra9ZhXhRtp(point_3, list_3))
							{
								analyticalAreaData8 = item11;
								break;
							}
						}
					}
					if (analyticalAreaData8 != null)
					{
						HA79Zb5L5pL(analyticalAreaData8, flag, list_);
						kek9Pu6UAbT.SelectedError = null;
						Wep9ZvrqyXo();
						return;
					}
					if (!flag)
					{
						kek9Pu6UAbT.SelectedElementsList = new List<object>();
					}
					kek9Pu6UAbT.SelectedError = null;
					Wep9ZvrqyXo();
				}
				else
				{
					HA79Zb5L5pL(analyticalFrameData10, flag, list_);
					kek9Pu6UAbT.SelectedError = null;
					Wep9ZvrqyXo();
				}
			}
			else
			{
				HA79Zb5L5pL(analyticalFrameData10, flag, list_);
				kek9Pu6UAbT.SelectedError = null;
				Wep9ZvrqyXo();
			}
		}
		else
		{
			HA79Zb5L5pL(analyticalFrameData9, flag, list_);
			kek9Pu6UAbT.SelectedError = null;
			Wep9ZvrqyXo();
		}
	}

	private void HA79Zb5L5pL(object object_4, bool bool_8, List<object> list_2)
	{
		if (!bool_8)
		{
			kek9Pu6UAbT.SelectedElementsList = new List<object> { object_4 };
			kek9Pu6UAbT.FnA9mvFUjOF();
			return;
		}
		bool flag = false;
		AnalyticalFrameData frame = object_4 as AnalyticalFrameData;
		if (frame == null)
		{
			AnalyticalAreaData I8IDLTV3kCy = object_4 as AnalyticalAreaData;
			if (I8IDLTV3kCy != null)
			{
				object obj = list_2.FirstOrDefault((object e) => e is AnalyticalAreaData analyticalAreaData2 && analyticalAreaData2.RevitId == I8IDLTV3kCy.RevitId);
				if (obj != null)
				{
					list_2.Remove(obj);
					flag = true;
				}
			}
		}
		else
		{
			object obj2 = list_2.FirstOrDefault((object e) => e is AnalyticalFrameData analyticalFrameData2 && analyticalFrameData2.RevitId == frame.RevitId);
			if (obj2 != null)
			{
				list_2.Remove(obj2);
				flag = true;
			}
		}
		if (!flag)
		{
			list_2.Add(object_4);
		}
		kek9Pu6UAbT.SelectedElementsList = list_2;
	}

	private void Wep9ZvrqyXo()
	{
		if (Nm69RDysoOh)
		{
			return;
		}
		Nm69RDysoOh = true;
		try
		{
			((MultiSelector)BeamsGrid).SelectedItems.Clear();
			((MultiSelector)ColumnsGrid).SelectedItems.Clear();
			((MultiSelector)SlabsGrid).SelectedItems.Clear();
			((MultiSelector)WallsGrid).SelectedItems.Clear();
			if (kek9Pu6UAbT.SelectedElementsList.Count <= 0)
			{
				return;
			}
			object obj = kek9Pu6UAbT.SelectedElementsList[0];
			DataGrid dataGrid = null;
			if (obj is AnalyticalFrameData analyticalFrameData2)
			{
				dataGrid = (DataGrid)((analyticalFrameData2.FrameType == "Beam") ? BeamsGrid : ColumnsGrid);
			}
			else if (obj is AnalyticalAreaData analyticalAreaData2)
			{
				dataGrid = (DataGrid)((analyticalAreaData2.AreaType == "Slab") ? SlabsGrid : WallsGrid);
			}
			if (dataGrid == null)
			{
				return;
			}
			foreach (object selectedElements in kek9Pu6UAbT.SelectedElementsList)
			{
				dataGrid.SelectedItems.Add(selectedElements);
			}
		}
		catch
		{
		}
		finally
		{
			Nm69RDysoOh = false;
		}
	}

	private void eQC9ZBy3e7t(object sender, SelectionChangedEventArgs e)
	{
		if (Nm69RDysoOh || !(sender is DataGrid dataGrid))
		{
			return;
		}
		Nm69RDysoOh = true;
		try
		{
			DataGrid[] array = new DataGrid[4]
			{
				(DataGrid)BeamsGrid,
				(DataGrid)ColumnsGrid,
				(DataGrid)SlabsGrid,
				(DataGrid)WallsGrid
			};
			foreach (DataGrid dataGrid2 in array)
			{
				if (dataGrid2 != null && dataGrid2 != dataGrid && dataGrid2.SelectedItems.Count > 0)
				{
					dataGrid2.SelectedItems.Clear();
				}
			}
			List<object> selectedElementsList = dataGrid.SelectedItems.Cast<object>().ToList();
			kek9Pu6UAbT.SelectedElementsList = selectedElementsList;
		}
		finally
		{
			Nm69RDysoOh = false;
		}
	}

	private double cJy9ZG56d5N(Point point_3, Point point_4, Point point_5)
	{
		double num = point_5.X - point_4.X;
		double num2 = point_5.Y - point_4.Y;
		double num3 = point_3.X - point_4.X;
		double num4 = point_3.Y - point_4.Y;
		double num5 = num * num + num2 * num2;
		if (num5 >= 0.01)
		{
			double val = (num3 * num + num4 * num2) / num5;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num6 = point_4.X + val * num;
			double num7 = point_4.Y + val * num2;
			return Math.Sqrt(Math.Pow(point_3.X - num6, 2.0) + Math.Pow(point_3.Y - num7, 2.0));
		}
		return Math.Sqrt(num3 * num3 + num4 * num4);
	}

	private bool nra9ZhXhRtp(Point point_3, List<Point> list_2)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		int index = list_2.Count - 1;
		for (int i = 0; i < list_2.Count; i++)
		{
			Point val = list_2[i];
			bool flag2 = val.Y > point_3.Y;
			val = list_2[index];
			if (flag2 != val.Y > point_3.Y)
			{
				double x = point_3.X;
				val = list_2[index];
				double x2 = val.X;
				val = list_2[i];
				double num = x2 - val.X;
				double y = point_3.Y;
				val = list_2[i];
				double num2 = num * (y - val.Y);
				val = list_2[index];
				double y2 = val.Y;
				val = list_2[i];
				double num3 = num2 / (y2 - val.Y);
				val = list_2[i];
				if (x < num3 + val.X)
				{
					flag = !flag;
				}
			}
			index = i;
		}
		return flag;
	}

	private void O2k9ZwidEmL(Point point_3, Point point_4, string string_2, bool bool_8 = false)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		double num = point_4.X - point_3.X;
		double num2 = point_4.Y - point_3.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (!(num3 >= 10.0))
		{
			return;
		}
		SolidColorBrush solidColorBrush = (bool_8 ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 235, 59)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 180, 190)));
		System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
		{
			X1 = point_3.X,
			Y1 = point_3.Y,
			X2 = point_4.X,
			Y2 = point_4.Y,
			Stroke = solidColorBrush,
			StrokeThickness = (bool_8 ? 1.5 : 1.0),
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
			IsHitTestVisible = false
		};
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		U1U9ZQv1Kc5(point_3, num, num2, num3);
		U1U9ZQv1Kc5(point_4, num, num2, num3);
		double num4 = (point_3.X + point_4.X) / 2.0;
		double num5 = (point_3.Y + point_4.Y) / 2.0;
		double num6 = Math.Atan2(num2, num) * 180.0 / Math.PI;
		if (num6 <= 90.0)
		{
			if (!(num6 >= -90.0))
			{
				num6 += 180.0;
			}
		}
		else
		{
			num6 -= 180.0;
		}
		TextBlock child = new TextBlock
		{
			Text = string_2,
			Foreground = solidColorBrush,
			FontSize = kek9Pu6UAbT.LabelFontSize - 0.5,
			FontWeight = ((!bool_8) ? FontWeights.Normal : FontWeights.Bold),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			IsHitTestVisible = false
		};
		Border border = new Border
		{
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 22, 22, 24)),
			Padding = new Thickness(4.0, 1.0, 4.0, 1.0),
			CornerRadius = new CornerRadius(2.0),
			Child = child,
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new RotateTransform(num6),
			IsHitTestVisible = false
		};
		Canvas.SetLeft(border, num4 - 30.0);
		Canvas.SetTop(border, num5 - 8.0);
		border.Width = 60.0;
		border.Height = 16.0;
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(border);
	}

	private void U1U9ZQv1Kc5(Point point_3, double double_13, double double_14, double double_15)
	{
		if (double_15 >= 0.001)
		{
			double num = double_13 / double_15;
			double num2 = double_14 / double_15;
			double num3 = 0.0 - num2;
			double num4 = num;
			double num5 = 4.0;
			double num6 = (num + num3) * num5;
			double num7 = (num2 + num4) * num5;
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = point_3.X - num6,
				Y1 = point_3.Y - num7,
				X2 = point_3.X + num6,
				Y2 = point_3.Y + num7,
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(150, 150, 160)),
				StrokeThickness = 1.0,
				IsHitTestVisible = false
			};
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		}
	}

	private double l4c9Z6FrsCv(string string_2)
	{
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			if (double.TryParse(string_2.Replace(',', '.').Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			if (!double.TryParse(string_2.Replace('.', ',').Trim(), out result))
			{
				return 0.0;
			}
			return result;
		}
		return 0.0;
	}

	private void z679ZrXktep(Point point_3, Point point_4)
	{
		System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
		{
			X1 = point_3.X,
			Y1 = point_3.Y,
			X2 = point_4.X,
			Y2 = point_4.Y,
			Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(100, 180, 180, 190)),
			StrokeThickness = 0.8,
			StrokeDashArray = new DoubleCollection { 2.0, 2.0 },
			IsHitTestVisible = false
		};
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
	}

	private void ixc9ZXKIKdn(double double_13, double double_14, AnalyticalLoadData analyticalLoadData_0, int int_2)
	{
		System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
		{
			Width = 10.0,
			Height = 10.0,
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 235, 59)),
			Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 124, 0)),
			StrokeThickness = 1.5,
			Cursor = Cursors.Hand,
			Tag = new LoadHandleTag
			{
				Load = analyticalLoadData_0,
				HandleIndex = int_2
			}
		};
		Canvas.SetLeft(element, double_13 - 5.0);
		Canvas.SetTop(element, double_14 - 5.0);
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
	}

	private void gYq9Z0hLUxD(object sender, RoutedEventArgs e)
	{
		if (FiA9RLcY0OT != EditMode.DrawBeam)
		{
			FiA9RLcY0OT = EditMode.DrawBeam;
			dvs9RxkNti3.Clear();
			SFb9ReNCfuc = null;
			((ItemsControl)CbDrawBeamSection).ItemsSource = kek9Pu6UAbT.AvailableBeamSections;
			if (kek9Pu6UAbT.AvailableBeamSections.Count > 0)
			{
				((Selector)CbDrawBeamSection).SelectedIndex = 0;
			}
			var list = zZK9RmmKfFm.Select((Material material_0) => new
			{
				Id = jDC9PNRTb5j(material_0.Id),
				MaterialName = material_0.Name
			}).ToList();
			((ItemsControl)CbDrawBeamMaterial).ItemsSource = list;
			if (list.Count > 0)
			{
				((Selector)CbDrawBeamMaterial).SelectedIndex = 0;
			}
			((UIElement)BorderDrawBeamConfig).Visibility = System.Windows.Visibility.Visible;
			TxtStatus.Text = "Nhấp điểm đầu tiên trên canvas để vẽ dầm. Nhấp điểm thứ hai để hoàn tất.";
			HRL9Z5qsFxs();
			xhc93z8v1Zp();
		}
		else
		{
			nF99Z279vLD(null, null);
		}
	}

	private void nF99Z279vLD(object sender, RoutedEventArgs e)
	{
		FiA9RLcY0OT = EditMode.None;
		dvs9RxkNti3.Clear();
		SFb9ReNCfuc = null;
		((UIElement)BorderDrawBeamConfig).Visibility = System.Windows.Visibility.Collapsed;
		HRL9Z5qsFxs();
		xhc93z8v1Zp();
		TxtStatus.Text = "Đã hủy vẽ dầm.";
	}

	private void zv89ZfEyY6L(object sender, RoutedEventArgs e)
	{
		if (FiA9RLcY0OT != EditMode.OffsetBeam)
		{
			FiA9RLcY0OT = EditMode.OffsetBeam;
			dvs9RxkNti3.Clear();
			SFb9ReNCfuc = null;
			((UIElement)BorderOffsetBeamConfig).Visibility = System.Windows.Visibility.Visible;
			TxtStatus.Text = "Di chuột gần một dầm, di chuyển chuột sang một bên để xem trước và click để offset dầm.";
			HRL9Z5qsFxs();
			xhc93z8v1Zp();
		}
		else
		{
			w1s9ZIQXIlp(null, null);
		}
	}

	private void w1s9ZIQXIlp(object sender, RoutedEventArgs e)
	{
		FiA9RLcY0OT = EditMode.None;
		dvs9RxkNti3.Clear();
		SFb9ReNCfuc = null;
		((UIElement)BorderOffsetBeamConfig).Visibility = System.Windows.Visibility.Collapsed;
		HRL9Z5qsFxs();
		xhc93z8v1Zp();
		TxtStatus.Text = "Đã hủy offset dầm.";
	}

	private void bYG9ZyJQP6l(object sender, RoutedEventArgs e)
	{
		if (FiA9RLcY0OT != EditMode.DrawPanel)
		{
			if (sender is Button placementTarget)
			{
				System.Windows.Controls.ContextMenu contextMenu = new System.Windows.Controls.ContextMenu();
				System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem
				{
					Header = "Vẽ sàn hình chữ nhật (2 góc chéo)"
				};
				menuItem.Click += (object obj, RoutedEventArgs e2) =>
				{
					baM9ZWkgK8V(PanelDrawMode.Rectangle);
				};
				System.Windows.Controls.MenuItem menuItem2 = new System.Windows.Controls.MenuItem
				{
					Header = "Vẽ sàn đa giác (Click từng điểm)"
				};
				menuItem2.Click += (object obj, RoutedEventArgs e2) =>
				{
					baM9ZWkgK8V(PanelDrawMode.Polygon);
				};
				contextMenu.Items.Add(menuItem);
				contextMenu.Items.Add(menuItem2);
				contextMenu.PlacementTarget = placementTarget;
				contextMenu.Placement = PlacementMode.Bottom;
				contextMenu.IsOpen = true;
			}
		}
		else
		{
			fI09Z8arseh(null, null);
		}
	}

	private void Lny9ZSLNc9s(object sender, RoutedEventArgs e)
	{
		kek9Pu6UAbT.Pe69jvUNq7s();
	}

	private void baM9ZWkgK8V(PanelDrawMode panelDrawMode_1)
	{
		FiA9RLcY0OT = EditMode.DrawPanel;
		VvL9RCfarfP = panelDrawMode_1;
		dvs9RxkNti3.Clear();
		SFb9ReNCfuc = null;
		var list = zZK9RmmKfFm.Select((Material material_0) => new
		{
			Id = jDC9PNRTb5j(material_0.Id),
			MaterialName = material_0.Name
		}).ToList();
		((ItemsControl)CbDrawMaterial).ItemsSource = list;
		if (list.Count > 0)
		{
			((Selector)CbDrawMaterial).SelectedIndex = 0;
		}
		TxtDrawThickness.Text = "150";
		((UIElement)BorderDrawPanelConfig).Visibility = System.Windows.Visibility.Visible;
		TxtDrawModeTitle.Text = ((panelDrawMode_1 != PanelDrawMode.Rectangle) ? "ĐANG VẼ SÀN ĐA GIÁC:" : "ĐANG VẼ SÀN CHỮ NHẬT:");
		if (panelDrawMode_1 == PanelDrawMode.Rectangle)
		{
			TxtStatus.Text = "Nhấp điểm góc thứ nhất để bắt đầu vẽ sàn hình chữ nhật.";
		}
		else
		{
			TxtStatus.Text = "Nhấp các điểm trên canvas để vẽ sàn đa giác. Bấm Enter để khép kín.";
		}
		HRL9Z5qsFxs();
		xhc93z8v1Zp();
	}

	private void fI09Z8arseh(object sender, RoutedEventArgs e)
	{
		FiA9RLcY0OT = EditMode.None;
		dvs9RxkNti3.Clear();
		SFb9ReNCfuc = null;
		((UIElement)BorderDrawPanelConfig).Visibility = System.Windows.Visibility.Collapsed;
		HRL9Z5qsFxs();
		xhc93z8v1Zp();
		TxtStatus.Text = "Đã hủy vẽ sàn.";
	}

	private void HRL9Z5qsFxs()
	{
		try
		{
			((FrameworkElement)BtnCreatePanel).Style = (Style)FindResource("DefaultButtonStyle");
			((FrameworkElement)BtnDrawBeam).Style = (Style)FindResource("DefaultButtonStyle");
			((FrameworkElement)BtnDrawVirtualBeam).Style = (Style)FindResource("DefaultButtonStyle");
			((FrameworkElement)BtnOffsetBeam).Style = (Style)FindResource("DefaultButtonStyle");
			((FrameworkElement)BtnDeleteLoadsArea).Style = (Style)FindResource("DefaultButtonStyle");
			if (FiA9RLcY0OT != EditMode.DrawPanel)
			{
				if (FiA9RLcY0OT != EditMode.DrawBeam)
				{
					if (FiA9RLcY0OT != EditMode.DrawVirtualBeam)
					{
						if (FiA9RLcY0OT != EditMode.OffsetBeam)
						{
							if (FiA9RLcY0OT == EditMode.DeleteLoadsArea)
							{
								((FrameworkElement)BtnDeleteLoadsArea).Style = (Style)FindResource("PrimaryButtonStyle");
							}
						}
						else
						{
							((FrameworkElement)BtnOffsetBeam).Style = (Style)FindResource("PrimaryButtonStyle");
						}
					}
					else
					{
						((FrameworkElement)BtnDrawVirtualBeam).Style = (Style)FindResource("PrimaryButtonStyle");
					}
				}
				else
				{
					((FrameworkElement)BtnDrawBeam).Style = (Style)FindResource("PrimaryButtonStyle");
				}
			}
			else
			{
				((FrameworkElement)BtnCreatePanel).Style = (Style)FindResource("PrimaryButtonStyle");
			}
		}
		catch
		{
		}
	}

	private void N9h9Zu3uV1w(object sender, RoutedEventArgs e)
	{
		qLD9Z1XwlrP();
	}

	private void qLD9Z1XwlrP()
	{
		if (kek9Pu6UAbT.SelectedViewModeIndex == 0)
		{
			if (FiA9RLcY0OT != EditMode.DeleteLoadsArea)
			{
				FiA9RLcY0OT = EditMode.DeleteLoadsArea;
				HRL9Z5qsFxs();
				TxtStatus.Text = "KEO CHUOT TREN CANVAS de quet chon vung can xoa tai tuong va tai san (Nhan ESC de huy).";
			}
			else
			{
				lQd9Z7Q32Xd();
			}
		}
		else
		{
			MessageBox.Show("Vui long chuyen sang Che Do Mat Bang de quet chon xoa tai.", "Thong bao");
		}
	}

	private void lQd9Z7Q32Xd()
	{
		FiA9RLcY0OT = EditMode.None;
		jC79RNPGIl2 = false;
		if (RubberbandSelectionBox != null)
		{
			((UIElement)RubberbandSelectionBox).Visibility = System.Windows.Visibility.Collapsed;
		}
		HRL9Z5qsFxs();
		TxtStatus.Text = "Da huy che do quet chon xoa tai.";
	}

	private void kPv9ZOXqwLi(double double_13, double double_14, double double_15, double double_16)
	{
		List<int> list = new List<int>();
		string text = kek9Pu6UAbT.SelectedDeleteLoadCaseFilter ?? "Tất cả Load Case";
		bool flag = text == "Tất cả Load Case";
		if (kek9Pu6UAbT.DeleteWallLoadsFilter)
		{
			foreach (AnalyticalLoadData load2 in kek9Pu6UAbT.Loads)
			{
				if (!(load2.LoadType != "Line") && (flag || string.Equals(load2.LoadPattern, text, StringComparison.OrdinalIgnoreCase)))
				{
					double startX = load2.StartX;
					double startY = load2.StartY;
					double endX = load2.EndX;
					double endY = load2.EndY;
					bool flag2 = (!(startX < double_13) && startX <= double_15 && startY >= double_14 && !(startY > double_16)) || (!(endX < double_13) && endX <= double_15 && endY >= double_14 && endY <= double_16);
					double num = (startX + endX) / 2.0;
					double num2 = (startY + endY) / 2.0;
					if (num >= double_13 && num <= double_15 && num2 >= double_14 && num2 <= double_16)
					{
						flag2 = true;
					}
					if (flag2)
					{
						list.Add(load2.RevitLoadId);
					}
				}
			}
		}
		if (kek9Pu6UAbT.DeleteFloorLoadsFilter)
		{
			foreach (AnalyticalLoadData load in kek9Pu6UAbT.Loads)
			{
				if (load.LoadType != "Area" || (!flag && !string.Equals(load.LoadPattern, text, StringComparison.OrdinalIgnoreCase)))
				{
					continue;
				}
				AnalyticalAreaData analyticalAreaData2 = kek9Pu6UAbT.Slabs.FirstOrDefault((AnalyticalAreaData s) => s.RevitId == load.ElementId);
				if (analyticalAreaData2 != null && analyticalAreaData2.Points != null && analyticalAreaData2.Points.Count > 0)
				{
					double num3 = analyticalAreaData2.Points.Average((XYZ p) => p.X);
					double num4 = analyticalAreaData2.Points.Average((XYZ p) => p.Y);
					if (num3 >= double_13 && num3 <= double_15 && num4 >= double_14 && num4 <= double_16)
					{
						list.Add(load.RevitLoadId);
					}
				}
			}
		}
		if (list.Count == 0)
		{
			TxtStatus.Text = "Khong tim thay tai trong nao phu hop bo loc trong vung quet Canvas.";
			return;
		}
		kek9Pu6UAbT.CanvasLoadsToDelete = list.Distinct().ToList();
		kek9Pu6UAbT.FLT9m2cXlgm(AnalyticalManagerRequestId.DeleteLoadsBySelection);
	}

	private void TlN9ZqTSXLr(double double_13, double double_14, double double_15, double double_16)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0ef9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f29: Unknown result type (might be due to invalid IL or missing references)
		//IL_101a: Unknown result type (might be due to invalid IL or missing references)
		//IL_101f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1045: Unknown result type (might be due to invalid IL or missing references)
		//IL_104a: Unknown result type (might be due to invalid IL or missing references)
		bool flag;
		List<object> list = ((!(flag = (int)Keyboard.Modifiers == 2)) ? new List<object>() : new List<object>(kek9Pu6UAbT.SelectedElementsList));
		if (kek9Pu6UAbT.SelectedViewModeIndex != 0)
		{
			if (kek9Pu6UAbT.SelectedViewModeIndex != 1)
			{
				if (kek9Pu6UAbT.SelectedViewModeIndex == 2)
				{
					Rvk9ZJhnGYc(out var double_17, out var double_18, out var double_19);
					double num = OIQ9PAgrDK7 * Math.PI / 180.0;
					double num2 = lwu9Pkq4jWZ * Math.PI / 180.0;
					double double_20 = Math.Cos(num);
					double double_21 = Math.Sin(num);
					double double_22 = Math.Cos(num2);
					double double_23 = Math.Sin(num2);
					if (kek9Pu6UAbT.ShowColumns)
					{
						foreach (AnalyticalFrameData item in kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) => f.FrameType == "Column"))
						{
							Point val = GDH9ZRp5luT(item.X1, item.Y1, item.Z1, double_17, double_18, double_19, double_20, double_21, double_22, double_23);
							Point val2 = GDH9ZRp5luT(item.X2, item.Y2, item.Z2, double_17, double_18, double_19, double_20, double_21, double_22, double_23);
							if (((val.X >= double_13 && val.X <= double_15 && val.Y >= double_14 && val.Y <= double_16) || (val2.X >= double_13 && val2.X <= double_15 && val2.Y >= double_14 && val2.Y <= double_16)) && !list.Contains(item))
							{
								list.Add(item);
							}
						}
					}
					if (kek9Pu6UAbT.ShowBeams)
					{
						foreach (AnalyticalFrameData item2 in kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) => f.FrameType == "Beam"))
						{
							Point val3 = GDH9ZRp5luT(item2.X1, item2.Y1, item2.Z1, double_17, double_18, double_19, double_20, double_21, double_22, double_23);
							Point val4 = GDH9ZRp5luT(item2.X2, item2.Y2, item2.Z2, double_17, double_18, double_19, double_20, double_21, double_22, double_23);
							if (((val3.X >= double_13 && val3.X <= double_15 && val3.Y >= double_14 && val3.Y <= double_16) || (val4.X >= double_13 && val4.X <= double_15 && val4.Y >= double_14 && val4.Y <= double_16)) && !list.Contains(item2))
							{
								list.Add(item2);
							}
						}
					}
				}
			}
			else
			{
				AnalyticalGridData analyticalGridData2 = kek9Pu6UAbT.AllGrids.FirstOrDefault((AnalyticalGridData analyticalGridData_1) => analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName);
				if (analyticalGridData2 != null)
				{
					double coordinate = analyticalGridData2.Coordinate;
					bool flag2 = analyticalGridData2.Direction == "X";
					double num3 = Math.Min(pq093pR6lyU(double_13), pq093pR6lyU(double_15));
					double num4 = Math.Max(pq093pR6lyU(double_13), pq093pR6lyU(double_15));
					double num5 = Math.Min(QwM93ts2XKL(double_16), QwM93ts2XKL(double_14));
					double num6 = Math.Max(QwM93ts2XKL(double_16), QwM93ts2XKL(double_14));
					foreach (AnalyticalFrameData item3 in kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) => f.FrameType == "Column"))
					{
						if (!((flag2 ? Math.Abs(item3.X1 - coordinate) : Math.Abs(item3.Y1 - coordinate)) > 1.0))
						{
							double num7 = (flag2 ? item3.Y1 : item3.X1);
							double num8 = Math.Min(item3.Z1, item3.Z2);
							double num9 = Math.Max(item3.Z1, item3.Z2);
							if (num7 >= num3 && num7 <= num4 && num9 >= num5 && num8 <= num6 && !list.Contains(item3))
							{
								list.Add(item3);
							}
						}
					}
					foreach (AnalyticalFrameData item4 in kek9Pu6UAbT.AllFrames.Where((AnalyticalFrameData f) => f.FrameType == "Beam"))
					{
						double num10 = (flag2 ? Math.Abs(item4.X1 - coordinate) : Math.Abs(item4.Y1 - coordinate));
						double num11 = ((!flag2) ? Math.Abs(item4.Y2 - coordinate) : Math.Abs(item4.X2 - coordinate));
						if (!(num10 > 1.0) && !(num11 > 1.0))
						{
							double num12 = ((!flag2) ? item4.X1 : item4.Y1);
							double num13 = ((!flag2) ? item4.X2 : item4.Y2);
							double num14 = (item4.Z1 + item4.Z2) / 2.0;
							if (num14 >= num5 && num14 <= num6 && ((!(num12 < num3) && num12 <= num4) || (num13 >= num3 && num13 <= num4)) && !list.Contains(item4))
							{
								list.Add(item4);
							}
						}
					}
				}
			}
		}
		else
		{
			double num15 = kek9Pu6UAbT.SelectedStory?.Elevation ?? 0.0;
			double M7DDUNuLcSq = Math.Min(pq093pR6lyU(double_13), pq093pR6lyU(double_15));
			double voPDUcSR4qe = Math.Max(pq093pR6lyU(double_13), pq093pR6lyU(double_15));
			double O1pDUTuBnR6 = Math.Min(QwM93ts2XKL(double_16), QwM93ts2XKL(double_14));
			double hmRDU3HVW4J = Math.Max(QwM93ts2XKL(double_16), QwM93ts2XKL(double_14));
			if (kek9Pu6UAbT.ShowColumns)
			{
				foreach (AnalyticalFrameData column in kek9Pu6UAbT.Columns)
				{
					if (column.X1 >= M7DDUNuLcSq && column.X1 <= voPDUcSR4qe && column.Y1 >= O1pDUTuBnR6 && column.Y1 <= hmRDU3HVW4J && !list.Contains(column))
					{
						list.Add(column);
					}
				}
			}
			if (kek9Pu6UAbT.ShowBeams)
			{
				foreach (AnalyticalFrameData beam in kek9Pu6UAbT.Beams)
				{
					double num16 = (beam.X1 + beam.X2) / 2.0;
					double num17 = (beam.Y1 + beam.Y2) / 2.0;
					bool num18 = !(beam.X1 < M7DDUNuLcSq) && beam.X1 <= voPDUcSR4qe && beam.Y1 >= O1pDUTuBnR6 && beam.Y1 <= hmRDU3HVW4J;
					bool flag3 = !(beam.X2 < M7DDUNuLcSq) && beam.X2 <= voPDUcSR4qe && beam.Y2 >= O1pDUTuBnR6 && beam.Y2 <= hmRDU3HVW4J;
					bool flag4 = !(num16 < M7DDUNuLcSq) && num16 <= voPDUcSR4qe && num17 >= O1pDUTuBnR6 && num17 <= hmRDU3HVW4J;
					if ((num18 | flag3 | flag4) && !list.Contains(beam))
					{
						list.Add(beam);
					}
				}
			}
			if (kek9Pu6UAbT.ShowWalls)
			{
				foreach (AnalyticalAreaData wall in kek9Pu6UAbT.Walls)
				{
					if (wall.Points.Any((XYZ p) => !(p.X < M7DDUNuLcSq) && p.X <= voPDUcSR4qe && p.Y >= O1pDUTuBnR6 && p.Y <= hmRDU3HVW4J) && !list.Contains(wall))
					{
						list.Add(wall);
					}
				}
			}
			if (kek9Pu6UAbT.ShowSlabs)
			{
				foreach (AnalyticalAreaData slab in kek9Pu6UAbT.Slabs)
				{
					if (slab.Points != null && slab.Points.Count != 0)
					{
						double num19 = slab.Points.Average((XYZ p) => p.X);
						double num20 = slab.Points.Average((XYZ p) => p.Y);
						if (((!(num19 < M7DDUNuLcSq) && num19 <= voPDUcSR4qe && num20 >= O1pDUTuBnR6 && num20 <= hmRDU3HVW4J) | slab.Points.Any((XYZ p) => !(p.X < M7DDUNuLcSq) && p.X <= voPDUcSR4qe && p.Y >= O1pDUTuBnR6 && p.Y <= hmRDU3HVW4J)) && !list.Contains(slab))
						{
							list.Add(slab);
						}
					}
				}
			}
			if (!flag)
			{
				kek9Pu6UAbT.FnA9mvFUjOF();
			}
			if (kek9Pu6UAbT.ShowLoads)
			{
				foreach (AnalyticalLoadData load in kek9Pu6UAbT.Loads)
				{
					if (load.ElementType == "Beam")
					{
						AnalyticalFrameData analyticalFrameData2 = kek9Pu6UAbT.Beams.FirstOrDefault((AnalyticalFrameData b) => b.RevitId == load.ElementId);
						if (analyticalFrameData2 != null)
						{
							double num21 = ((load.StartX == 0.0 && load.StartY == 0.0) ? analyticalFrameData2.X1 : load.StartX);
							double num22 = ((load.StartX == 0.0 && load.StartY == 0.0) ? analyticalFrameData2.Y1 : load.StartY);
							double num23 = ((load.EndX == 0.0 && load.EndY == 0.0) ? analyticalFrameData2.X2 : load.EndX);
							double num24 = ((load.EndX == 0.0 && load.EndY == 0.0) ? analyticalFrameData2.Y2 : load.EndY);
							double num25 = (num21 + num23) / 2.0;
							double num26 = (num22 + num24) / 2.0;
							if ((!(num21 < M7DDUNuLcSq) && num21 <= voPDUcSR4qe && num22 >= O1pDUTuBnR6 && num22 <= hmRDU3HVW4J) || (!(num23 < M7DDUNuLcSq) && num23 <= voPDUcSR4qe && num24 >= O1pDUTuBnR6 && num24 <= hmRDU3HVW4J) || (num25 >= M7DDUNuLcSq && num25 <= voPDUcSR4qe && num26 >= O1pDUTuBnR6 && num26 <= hmRDU3HVW4J))
							{
								kek9Pu6UAbT.F1i9mbLnX52(load, bool_30: true);
							}
						}
					}
					else
					{
						if (!(load.ElementType == "Slab"))
						{
							continue;
						}
						AnalyticalAreaData analyticalAreaData2 = kek9Pu6UAbT.Slabs.FirstOrDefault((AnalyticalAreaData s) => s.RevitId == load.ElementId);
						if (analyticalAreaData2 != null && analyticalAreaData2.Points.Count > 0)
						{
							double num27 = analyticalAreaData2.Points.Average((XYZ p) => p.X);
							double num28 = analyticalAreaData2.Points.Average((XYZ p) => p.Y);
							if (num27 >= M7DDUNuLcSq && num27 <= voPDUcSR4qe && num28 >= O1pDUTuBnR6 && num28 <= hmRDU3HVW4J)
							{
								kek9Pu6UAbT.F1i9mbLnX52(load, bool_30: true);
							}
						}
					}
				}
			}
			if (kek9Pu6UAbT.ShowLoads && kek9Pu6UAbT.SimulatedLoads != null && kek9Pu6UAbT.SimulatedLoads.Count > 0)
			{
				foreach (AnalyticalLoadData load2 in kek9Pu6UAbT.SimulatedLoads)
				{
					if (Math.Abs((load2.StartZ + load2.EndZ) / 2.0 - num15) > 0.5)
					{
						continue;
					}
					double num29 = load2.StartX;
					double num30 = load2.StartY;
					double num31 = load2.EndX;
					double num32 = load2.EndY;
					if (load2.ElementType == "Beam" && num29 == 0.0 && num30 == 0.0 && num31 == 0.0 && num32 == 0.0)
					{
						AnalyticalFrameData analyticalFrameData3 = kek9Pu6UAbT.Beams.FirstOrDefault((AnalyticalFrameData b) => b.RevitId == load2.ElementId);
						if (analyticalFrameData3 != null)
						{
							num29 = analyticalFrameData3.X1;
							num30 = analyticalFrameData3.Y1;
							num31 = analyticalFrameData3.X2;
							num32 = analyticalFrameData3.Y2;
						}
					}
					double num33 = (num29 + num31) / 2.0;
					double num34 = (num30 + num32) / 2.0;
					if ((num29 >= M7DDUNuLcSq && num29 <= voPDUcSR4qe && num30 >= O1pDUTuBnR6 && num30 <= hmRDU3HVW4J) || (!(num31 < M7DDUNuLcSq) && num31 <= voPDUcSR4qe && num32 >= O1pDUTuBnR6 && num32 <= hmRDU3HVW4J) || (num33 >= M7DDUNuLcSq && num33 <= voPDUcSR4qe && num34 >= O1pDUTuBnR6 && num34 <= hmRDU3HVW4J))
					{
						kek9Pu6UAbT.F1i9mbLnX52(load2, bool_30: true);
						load2.IsSelected = true;
					}
				}
			}
		}
		kek9Pu6UAbT.SelectedElementsList = list;
		kek9Pu6UAbT.SelectedError = null;
		Wep9ZvrqyXo();
		xhc93z8v1Zp();
		int count = kek9Pu6UAbT.SelectedLoadsList.Count;
		if (list.Count <= 0 || count <= 0)
		{
			if (count <= 0)
			{
				if (list.Count <= 0)
				{
					TxtStatus.Text = "Không có đối tượng nào trong vùng quét.";
					return;
				}
				TxtStatus.Text = $"Đã chọn {list.Count} đối tượng trên Canvas.";
			}
			else
			{
				TxtStatus.Text = $"Đã chọn {count} đoạn tải trên Canvas.";
			}
		}
		else
		{
			TxtStatus.Text = $"Đã chọn {list.Count} cấu kiện và {count} đoạn tải trên Canvas.";
		}
	}

	private void NKr9Zgccj4S()
	{
		FiA9RLcY0OT = EditMode.PickBeamForAlign;
		((FrameworkElement)CanvasContainer).Cursor = Cursors.Cross;
		((UIElement)CanvasContainer).Focus();
		kek9Pu6UAbT.cGi9m01KI9V("Vui long click chon Dam dich tren Canvas (hoac nhan ESC de huy)...");
	}

	private void oq69Za913SP()
	{
		FiA9RLcY0OT = EditMode.PickSlabEdgeForAlign;
		((FrameworkElement)CanvasContainer).Cursor = Cursors.Cross;
		((UIElement)CanvasContainer).Focus();
		kek9Pu6UAbT.cGi9m01KI9V("Vui long click chon Canh san dich tren Canvas (hoac nhan ESC de huy)...");
	}

	private void CwU9ZKpvV7t()
	{
		if (FiA9RLcY0OT == EditMode.PickBeamForAlign || FiA9RLcY0OT == EditMode.PickSlabEdgeForAlign || FiA9RLcY0OT == EditMode.PickBeamAddLoad || FiA9RLcY0OT == EditMode.PickSlabEdgeAddLoad)
		{
			FiA9RLcY0OT = EditMode.None;
			((FrameworkElement)CanvasContainer).Cursor = Cursors.Arrow;
			kek9Pu6UAbT.cGi9m01KI9V("Da dung thao tac pick chon.");
			TxtStatus.Text = "San sang.";
		}
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key != 13)
		{
			return;
		}
		if (FiA9RLcY0OT != EditMode.PickBeamForAlign && FiA9RLcY0OT != EditMode.PickSlabEdgeForAlign && FiA9RLcY0OT != EditMode.PickBeamAddLoad && FiA9RLcY0OT != EditMode.PickSlabEdgeAddLoad)
		{
			if (FiA9RLcY0OT == EditMode.DrawVirtualBeam)
			{
				pDR9PnRrBlM();
				e.Handled = true;
			}
		}
		else
		{
			CwU9ZKpvV7t();
			e.Handled = true;
		}
	}

	private void X1Q9ZEGZkNy(Point point_3)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		double num = 25.0;
		AnalyticalFrameData analyticalFrameData2 = null;
		double num2 = double.MaxValue;
		foreach (AnalyticalFrameData beam in kek9Pu6UAbT.Beams)
		{
			double num3 = L8593YeyueU(beam.X1);
			double num4 = Gc093dwUlEC(beam.Y1);
			double num5 = L8593YeyueU(beam.X2);
			double num6 = Gc093dwUlEC(beam.Y2);
			double num7 = cJy9ZG56d5N(point_3, new Point(num3, num4), new Point(num5, num6));
			if (num7 < num2)
			{
				num2 = num7;
				analyticalFrameData2 = beam;
			}
		}
		if (analyticalFrameData2 == null || !(num2 <= num))
		{
			kek9Pu6UAbT.cGi9m01KI9V("Chua click trung Dam nao. Vui long click lai vao Dam dich hoac nhan ESC de huy.", "Warning");
		}
		else if (kek9Pu6UAbT.cSR9jOc9yLv(analyticalFrameData2))
		{
			FiA9RLcY0OT = EditMode.None;
			((FrameworkElement)CanvasContainer).Cursor = Cursors.Arrow;
		}
	}

	private void D5Q9Z4Cgcp7(Point point_3)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		double num = 25.0;
		XYZ xYZ = null;
		XYZ xyz_ = null;
		double double_ = 0.0;
		double num2 = double.MaxValue;
		foreach (AnalyticalAreaData slab in kek9Pu6UAbT.Slabs)
		{
			if (slab.Points == null || slab.Points.Count < 3)
			{
				continue;
			}
			double num3 = slab.Points.Average((XYZ pt) => pt.Z);
			for (int num4 = 0; num4 < slab.Points.Count; num4++)
			{
				XYZ xYZ2 = slab.Points[num4];
				XYZ xYZ3 = slab.Points[(num4 + 1) % slab.Points.Count];
				double num5 = L8593YeyueU(xYZ2.X);
				double num6 = Gc093dwUlEC(xYZ2.Y);
				double num7 = L8593YeyueU(xYZ3.X);
				double num8 = Gc093dwUlEC(xYZ3.Y);
				double num9 = cJy9ZG56d5N(point_3, new Point(num5, num6), new Point(num7, num8));
				if (!(num9 >= num2))
				{
					num2 = num9;
					xYZ = xYZ2;
					xyz_ = xYZ3;
					double_ = num3;
				}
			}
		}
		if (xYZ == null || num2 > num)
		{
			kek9Pu6UAbT.cGi9m01KI9V("Chua click gan Canh san nao. Vui long click lai vao Canh san hoac nhan ESC de huy.", "Warning");
		}
		else if (kek9Pu6UAbT.HYn9jgrCVi7(xYZ, xyz_, double_))
		{
			FiA9RLcY0OT = EditMode.None;
			((FrameworkElement)CanvasContainer).Cursor = Cursors.Arrow;
		}
	}

	private void lTg9ZoVraTq()
	{
		if (kek9Pu6UAbT.SelectedViewModeIndex == 0)
		{
			FiA9RLcY0OT = EditMode.PickBeamAddLoad;
			((FrameworkElement)CanvasContainer).Cursor = Cursors.Cross;
			((UIElement)CanvasContainer).Focus();
			kek9Pu6UAbT.cGi9m01KI9V($"Click chon dam tren Canvas de them tai gia lap {kek9Pu6UAbT.ManualSimulatedLoadValue} kN/m (Nhan ESC de dung)...");
			TxtStatus.Text = $"Click chon dam tren Canvas de them tai gia lap {kek9Pu6UAbT.ManualSimulatedLoadValue} kN/m (Nhan ESC de dung)...";
		}
		else
		{
			MessageBox.Show("Vui long chuyen sang Che Do Mat Bang de chon dam.", "Thong bao");
		}
	}

	private void nDB9ZkaMr0T()
	{
		if (kek9Pu6UAbT.SelectedViewModeIndex != 0)
		{
			MessageBox.Show("Vui long chuyen sang Che Do Mat Bang de chon canh san.", "Thong bao");
			return;
		}
		FiA9RLcY0OT = EditMode.PickSlabEdgeAddLoad;
		((FrameworkElement)CanvasContainer).Cursor = Cursors.Cross;
		((UIElement)CanvasContainer).Focus();
		kek9Pu6UAbT.cGi9m01KI9V($"Click chon canh san tren Canvas de them tai gia lap {kek9Pu6UAbT.ManualSimulatedLoadValue} kN/m (Nhan ESC de dung)...");
		TxtStatus.Text = $"Click chon canh san tren Canvas de them tai gia lap {kek9Pu6UAbT.ManualSimulatedLoadValue} kN/m (Nhan ESC de dung)...";
	}

	private void UNx9ZANN6Bv(Point point_3)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		double num = 25.0;
		AnalyticalFrameData analyticalFrameData2 = null;
		double num2 = double.MaxValue;
		foreach (AnalyticalFrameData beam in kek9Pu6UAbT.Beams)
		{
			double num3 = L8593YeyueU(beam.X1);
			double num4 = Gc093dwUlEC(beam.Y1);
			double num5 = L8593YeyueU(beam.X2);
			double num6 = Gc093dwUlEC(beam.Y2);
			double num7 = cJy9ZG56d5N(point_3, new Point(num3, num4), new Point(num5, num6));
			if (num7 < num2)
			{
				num2 = num7;
				analyticalFrameData2 = beam;
			}
		}
		if (analyticalFrameData2 == null || num2 > num)
		{
			kek9Pu6UAbT.cGi9m01KI9V("Chua click trung Dam nao. Vui long click lai vao Dam can gan tai hoac nhan ESC de dung.", "Warning");
			return;
		}
		double num8 = kek9Pu6UAbT.ManualSimulatedLoadValue;
		if (num8 <= 0.001)
		{
			num8 = 10.0;
		}
		kek9Pu6UAbT.kBB9j5y7IIw(analyticalFrameData2, num8);
		TxtStatus.Text = $"Da them tai gia lap {num8} kN/m vao dam {analyticalFrameData2.SectionName}. Click dam khac hoac nhan ESC de dung.";
		kek9Pu6UAbT.cGi9m01KI9V($"Da them tai gia lap {num8} kN/m vao dam {analyticalFrameData2.SectionName}.", "Success");
	}

	private void EVD9ZFkkr4C(Point point_3)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		double num = 25.0;
		XYZ xYZ = null;
		XYZ xyz_ = null;
		double double_ = 0.0;
		double num2 = double.MaxValue;
		foreach (AnalyticalAreaData slab in kek9Pu6UAbT.Slabs)
		{
			if (slab.Points == null || slab.Points.Count < 3)
			{
				continue;
			}
			double num3 = slab.Points.Average((XYZ pt) => pt.Z);
			for (int num4 = 0; num4 < slab.Points.Count; num4++)
			{
				XYZ xYZ2 = slab.Points[num4];
				XYZ xYZ3 = slab.Points[(num4 + 1) % slab.Points.Count];
				double num5 = L8593YeyueU(xYZ2.X);
				double num6 = Gc093dwUlEC(xYZ2.Y);
				double num7 = L8593YeyueU(xYZ3.X);
				double num8 = Gc093dwUlEC(xYZ3.Y);
				double num9 = cJy9ZG56d5N(point_3, new Point(num5, num6), new Point(num7, num8));
				if (!(num9 >= num2))
				{
					num2 = num9;
					xYZ = xYZ2;
					xyz_ = xYZ3;
					double_ = num3;
				}
			}
		}
		if (xYZ == null || num2 > num)
		{
			kek9Pu6UAbT.cGi9m01KI9V("Chua click gan Canh san nao. Vui long click lai vao Canh san hoac nhan ESC de dung.", "Warning");
			return;
		}
		double num10 = kek9Pu6UAbT.ManualSimulatedLoadValue;
		if (num10 <= 0.001)
		{
			num10 = 10.0;
		}
		kek9Pu6UAbT.deB9juJ0t2G(xYZ, xyz_, double_, num10);
		TxtStatus.Text = $"Da them tai gia lap {num10} kN/m vao canh san. Click canh san khac hoac nhan ESC de dung.";
		kek9Pu6UAbT.cGi9m01KI9V($"Da them tai gia lap {num10} kN/m vao canh san.", "Success");
	}

	private void otg9ZYtEX1b(Point point_3)
	{
		if (kek9Pu6UAbT.SelectedViewModeIndex != 0)
		{
			MessageBox.Show("Vui lòng chuyển sang Chế Độ Mặt Bằng để thao tác.", "Thông báo");
			FiA9RLcY0OT = EditMode.None;
			HRL9Z5qsFxs();
			return;
		}
		double x = (point_3.X - 55.0) / ACX9PKIxRqu + ycW9POKn8ZR;
		double y = vgm9PaIp5h2 - (point_3.Y - 55.0) / ACX9PKIxRqu;
		double z = kek9Pu6UAbT.SelectedStory?.Elevation ?? 0.0;
		XYZ xyz_ = new XYZ(x, y, z);
		xyz_ = wY69PiUkxPv(xyz_);
		if (FiA9RLcY0OT != EditMode.DrawVirtualBeam)
		{
			if (FiA9RLcY0OT != EditMode.DrawBeam)
			{
				if (FiA9RLcY0OT != EditMode.DrawPanel || VvL9RCfarfP != PanelDrawMode.Rectangle)
				{
					if (dvs9RxkNti3.Count >= 3)
					{
						XYZ xYZ = dvs9RxkNti3[0];
						if (Distance(xyz_.X, xyz_.Y, xyz_.Z, xYZ.X, xYZ.Y, xYZ.Z) < 0.3)
						{
							k3d9Ps3PkpH();
							return;
						}
					}
					dvs9RxkNti3.Add(xyz_);
					xhc93z8v1Zp();
				}
				else if (dvs9RxkNti3.Count != 0)
				{
					if (dvs9RxkNti3.Count == 1)
					{
						XYZ xYZ2 = dvs9RxkNti3[0];
						XYZ xYZ3 = xyz_;
						dvs9RxkNti3.Clear();
						dvs9RxkNti3.Add(new XYZ(xYZ2.X, xYZ2.Y, z));
						dvs9RxkNti3.Add(new XYZ(xYZ3.X, xYZ2.Y, z));
						dvs9RxkNti3.Add(new XYZ(xYZ3.X, xYZ3.Y, z));
						dvs9RxkNti3.Add(new XYZ(xYZ2.X, xYZ3.Y, z));
						k3d9Ps3PkpH();
					}
				}
				else
				{
					dvs9RxkNti3.Add(xyz_);
					TxtStatus.Text = "Nhấp điểm góc thứ hai để hoàn tất sàn hình chữ nhật.";
					xhc93z8v1Zp();
				}
			}
			else if (dvs9RxkNti3.Count == 0)
			{
				dvs9RxkNti3.Add(xyz_);
				TxtStatus.Text = "Nhấp điểm thứ hai để hoàn tất vẽ dầm.";
				xhc93z8v1Zp();
			}
			else if (dvs9RxkNti3.Count == 1)
			{
				Mwj9ZdiosVi(xyz_);
			}
		}
		else if (dvs9RxkNti3.Count != 0)
		{
			if (dvs9RxkNti3.Count == 1)
			{
				A149Zpk6jgZ(xyz_);
			}
		}
		else
		{
			dvs9RxkNti3.Add(xyz_);
			TxtStatus.Text = "Nhấp điểm thứ hai để hoàn tất vẽ dầm ảo và gán tải.";
			xhc93z8v1Zp();
		}
	}

	private void Mwj9ZdiosVi(XYZ xyz_4)
	{
		if (dvs9RxkNti3.Count == 0)
		{
			return;
		}
		XYZ drawBeamStartPt = dvs9RxkNti3[0];
		int drawBeamSectionId = -1;
		if (((Selector)CbDrawBeamSection).SelectedValue is int num)
		{
			drawBeamSectionId = num;
		}
		else if (((Selector)CbDrawBeamSection).SelectedValue is long num2)
		{
			drawBeamSectionId = (int)num2;
		}
		else if (((Selector)CbDrawBeamSection).SelectedValue is ElementId elementId_)
		{
			drawBeamSectionId = jDC9PNRTb5j(elementId_);
		}
		int drawBeamMaterialId = -1;
		if (((Selector)CbDrawBeamMaterial).SelectedValue is int num3)
		{
			drawBeamMaterialId = num3;
		}
		else if (!(((Selector)CbDrawBeamMaterial).SelectedValue is long num4))
		{
			if (((Selector)CbDrawBeamMaterial).SelectedValue is ElementId elementId_2)
			{
				drawBeamMaterialId = jDC9PNRTb5j(elementId_2);
			}
		}
		else
		{
			drawBeamMaterialId = (int)num4;
		}
		kek9Pu6UAbT.DrawBeamStartPt = drawBeamStartPt;
		kek9Pu6UAbT.DrawBeamEndPt = xyz_4;
		kek9Pu6UAbT.DrawBeamSectionId = drawBeamSectionId;
		kek9Pu6UAbT.DrawBeamMaterialId = drawBeamMaterialId;
		kek9Pu6UAbT.FLT9m2cXlgm(AnalyticalManagerRequestId.CreateBeam);
		dvs9RxkNti3.Clear();
		SFb9ReNCfuc = null;
		xhc93z8v1Zp();
		TxtStatus.Text = "Đang gửi yêu cầu vẽ dầm mới lên Revit...";
	}

	private void A149Zpk6jgZ(XYZ xyz_4)
	{
		if (dvs9RxkNti3.Count == 0)
		{
			return;
		}
		XYZ xyz_5 = dvs9RxkNti3[0];
		double num = kek9Pu6UAbT.ManualSimulatedLoadValue;
		if (!(num > 0.001))
		{
			if (kek9Pu6UAbT.CalculatedWallLoadValue > 0.0)
			{
				num = kek9Pu6UAbT.CalculatedWallLoadValue;
			}
			else
			{
				num = ((kek9Pu6UAbT.SimulatedLoads == null || kek9Pu6UAbT.SimulatedLoads.Count <= 0) ? 10.0 : (kek9Pu6UAbT.SimulatedLoads.FirstOrDefault((AnalyticalLoadData l) => l.Value1 > 0.0)?.Value1 ?? 10.0));
			}
		}
		kek9Pu6UAbT.rnG9j17LoLh(xyz_5, xyz_4, num);
		dvs9RxkNti3.Clear();
		SFb9ReNCfuc = null;
		xhc93z8v1Zp();
		TxtStatus.Text = $"Đã tạo dầm ảo ({num} kN/m). Tiếp tục chọn điểm đầu cho dầm ảo tiếp theo (hoặc nhấn ESC để dừng)...";
		kek9Pu6UAbT.cGi9m01KI9V($"Đã tạo dầm ảo ({num} kN/m). Tiếp tục chọn điểm đầu cho dầm ảo tiếp theo (hoặc nhấn ESC để dừng)...");
	}

	private void sGu9ZtSbeBn(object sender, RoutedEventArgs e)
	{
		if (FiA9RLcY0OT != EditMode.DrawVirtualBeam)
		{
			gJK9PVt9IaS();
		}
		else
		{
			pDR9PnRrBlM();
		}
	}

	private void t4T9ZzU91rH(object sender, RoutedEventArgs e)
	{
		pDR9PnRrBlM();
	}

	private void gJK9PVt9IaS()
	{
		if (kek9Pu6UAbT.SelectedViewModeIndex == 0)
		{
			FiA9RLcY0OT = EditMode.DrawVirtualBeam;
			dvs9RxkNti3.Clear();
			SFb9ReNCfuc = null;
			if (BorderDrawVirtualBeamConfig != null)
			{
				((UIElement)BorderDrawVirtualBeamConfig).Visibility = System.Windows.Visibility.Visible;
			}
			HRL9Z5qsFxs();
			xhc93z8v1Zp();
			TxtStatus.Text = "Nhap diem dau tien de ve dam ao HT_NoneBeam (Nhan ESC de huy)...";
			kek9Pu6UAbT.cGi9m01KI9V("Che do ve dam ao: Chon diem dau tien (ho tro snap day du luoi, cot, dam, goc/canh san, tai gia lap).");
		}
		else
		{
			MessageBox.Show("Vui long chuyen sang Che Do Mat Bang de ve dam ao.", "Thong bao");
		}
	}

	private void pDR9PnRrBlM()
	{
		FiA9RLcY0OT = EditMode.None;
		dvs9RxkNti3.Clear();
		SFb9ReNCfuc = null;
		if (BorderDrawVirtualBeamConfig != null)
		{
			((UIElement)BorderDrawVirtualBeamConfig).Visibility = System.Windows.Visibility.Collapsed;
		}
		HRL9Z5qsFxs();
		xhc93z8v1Zp();
		TxtStatus.Text = "Da huy ve dam ao.";
		kek9Pu6UAbT.cGi9m01KI9V("Da huy ve dam ao.");
	}

	private void k3d9Ps3PkpH()
	{
		if (dvs9RxkNti3.Count >= 3)
		{
			double drawPanelThickness = 150.0;
			if (double.TryParse(TxtDrawThickness.Text, out var result))
			{
				drawPanelThickness = result;
			}
			int drawPanelMaterialId = -1;
			if (((Selector)CbDrawMaterial).SelectedValue is int num)
			{
				drawPanelMaterialId = num;
			}
			else if (((Selector)CbDrawMaterial).SelectedValue is long num2)
			{
				drawPanelMaterialId = (int)num2;
			}
			else if (((Selector)CbDrawMaterial).SelectedValue is ElementId elementId_)
			{
				drawPanelMaterialId = jDC9PNRTb5j(elementId_);
			}
			kek9Pu6UAbT.DrawPanelPoints = new List<XYZ>(dvs9RxkNti3);
			kek9Pu6UAbT.DrawPanelThickness = drawPanelThickness;
			kek9Pu6UAbT.DrawPanelMaterialId = drawPanelMaterialId;
			kek9Pu6UAbT.FLT9m2cXlgm(AnalyticalManagerRequestId.CreateSlab);
			dvs9RxkNti3.Clear();
			SFb9ReNCfuc = null;
			xhc93z8v1Zp();
			TxtStatus.Text = "Đang gửi yêu cầu vẽ sàn mới lên Revit...";
		}
		else
		{
			FiA9RLcY0OT = EditMode.None;
			dvs9RxkNti3.Clear();
			SFb9ReNCfuc = null;
			((UIElement)BorderDrawPanelConfig).Visibility = System.Windows.Visibility.Collapsed;
			HRL9Z5qsFxs();
			xhc93z8v1Zp();
		}
	}

	private void yB99PHsIl58()
	{
		if (MEH9RlTZLvY == null || Kxp9RMFA2KW == null || jBb9R9tX6WR == null)
		{
			return;
		}
		ElementId elementId_ = ElementId.InvalidElementId;
		ElementId elementId_2 = ElementId.InvalidElementId;
		try
		{
			ElementId id = new ElementId(((AnalyticalElementData)MEH9RlTZLvY).RevitId);
			if (Hlm9P7VaJka.GetElement(id) is AnalyticalMember analyticalMember)
			{
				elementId_ = analyticalMember.SectionTypeId;
				Parameter parameter = ((Element)analyticalMember).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
				if (parameter != null && parameter.HasValue)
				{
					elementId_2 = parameter.AsElementId();
				}
			}
		}
		catch
		{
		}
		kek9Pu6UAbT.DrawBeamStartPt = Kxp9RMFA2KW;
		kek9Pu6UAbT.DrawBeamEndPt = jBb9R9tX6WR;
		kek9Pu6UAbT.DrawBeamSectionId = jDC9PNRTb5j(elementId_);
		kek9Pu6UAbT.DrawBeamMaterialId = jDC9PNRTb5j(elementId_2);
		kek9Pu6UAbT.FLT9m2cXlgm(AnalyticalManagerRequestId.CreateBeam);
		MEH9RlTZLvY = null;
		Kxp9RMFA2KW = null;
		jBb9R9tX6WR = null;
		xhc93z8v1Zp();
		TxtStatus.Text = "Đang gửi yêu cầu offset dầm mới lên Revit...";
	}

	private Point Project(double x, double y, double z = 0.0)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return new Point(L8593YeyueU(x), Gc093dwUlEC(y));
	}

	private double VeA9PUoPKaZ(double double_13, double double_14, double double_15, double double_16)
	{
		return Math.Sqrt((double_15 - double_13) * (double_15 - double_13) + (double_16 - double_14) * (double_16 - double_14));
	}

	private double Distance(double x1, double y1, double z1, double x2, double y2, double z2)
	{
		return Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1) + (z2 - z1) * (z2 - z1));
	}

	private double usO9PLjJ3pZ(XYZ xyz_4, XYZ xyz_5, XYZ xyz_6)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		return cJy9ZG56d5N(new Point(L8593YeyueU(xyz_4.X), Gc093dwUlEC(xyz_4.Y)), new Point(L8593YeyueU(xyz_5.X), Gc093dwUlEC(xyz_5.Y)), new Point(L8593YeyueU(xyz_6.X), Gc093dwUlEC(xyz_6.Y))) / ACX9PKIxRqu;
	}

	private XYZ pBe9PCUSr2V(XYZ xyz_4, XYZ xyz_5, XYZ xyz_6)
	{
		double num = xyz_6.X - xyz_5.X;
		double num2 = xyz_6.Y - xyz_5.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double val = ((xyz_4.X - xyz_5.X) * num + (xyz_4.Y - xyz_5.Y) * num2) / num3;
			val = Math.Max(0.0, Math.Min(1.0, val));
			return new XYZ(xyz_5.X + val * num, xyz_5.Y + val * num2, xyz_4.Z);
		}
		return xyz_5;
	}

	private XYZ wY69PiUkxPv(XYZ xyz_4)
	{
		tAf9RiJOg4S = SnapType.None;
		double num = 15.0 / ACX9PKIxRqu;
		XYZ xYZ = null;
		double num2 = double.MaxValue;
		List<double> list = (from g in kek9Pu6UAbT.Grids
			where g.Direction == "X"
			select g.Coordinate).ToList();
		List<double> list2 = (from g in kek9Pu6UAbT.Grids
			where g.Direction == "Y"
			select g.Coordinate).ToList();
		foreach (double item in list)
		{
			foreach (double item2 in list2)
			{
				double num3 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, item, item2);
				if (num3 < num2 && num3 <= num)
				{
					num2 = num3;
					xYZ = new XYZ(item, item2, xyz_4.Z);
					tAf9RiJOg4S = SnapType.Grid;
				}
			}
		}
		foreach (AnalyticalFrameData column in kek9Pu6UAbT.Columns)
		{
			double num4 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, column.X1, column.Y1);
			if (num4 < num2 && num4 <= num)
			{
				num2 = num4;
				xYZ = new XYZ(column.X1, column.Y1, xyz_4.Z);
				tAf9RiJOg4S = SnapType.Column;
			}
		}
		foreach (AnalyticalFrameData beam in kek9Pu6UAbT.Beams)
		{
			double num5 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, beam.X1, beam.Y1);
			if (num5 < num2 && num5 <= num)
			{
				num2 = num5;
				xYZ = new XYZ(beam.X1, beam.Y1, xyz_4.Z);
				tAf9RiJOg4S = SnapType.Endpoint;
			}
			double num6 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, beam.X2, beam.Y2);
			if (num6 < num2 && num6 <= num)
			{
				num2 = num6;
				xYZ = new XYZ(beam.X2, beam.Y2, xyz_4.Z);
				tAf9RiJOg4S = SnapType.Endpoint;
			}
		}
		foreach (AnalyticalAreaData slab in kek9Pu6UAbT.Slabs)
		{
			foreach (XYZ point in slab.Points)
			{
				double num7 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, point.X, point.Y);
				if (num7 < num2 && num7 <= num)
				{
					num2 = num7;
					xYZ = new XYZ(point.X, point.Y, xyz_4.Z);
					tAf9RiJOg4S = SnapType.Endpoint;
				}
			}
		}
		foreach (AnalyticalFrameData beam2 in kek9Pu6UAbT.Beams)
		{
			double num8 = (beam2.X1 + beam2.X2) / 2.0;
			double num9 = (beam2.Y1 + beam2.Y2) / 2.0;
			double num10 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, num8, num9);
			if (num10 < num2 && num10 <= num)
			{
				num2 = num10;
				xYZ = new XYZ(num8, num9, xyz_4.Z);
				tAf9RiJOg4S = SnapType.Midpoint;
			}
		}
		foreach (AnalyticalAreaData slab2 in kek9Pu6UAbT.Slabs)
		{
			if (slab2.Points == null || slab2.Points.Count < 3)
			{
				continue;
			}
			for (int num11 = 0; num11 < slab2.Points.Count; num11++)
			{
				XYZ xYZ2 = slab2.Points[num11];
				XYZ xYZ3 = slab2.Points[(num11 + 1) % slab2.Points.Count];
				double num12 = (xYZ2.X + xYZ3.X) / 2.0;
				double num13 = (xYZ2.Y + xYZ3.Y) / 2.0;
				double num14 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, num12, num13);
				if (!(num14 >= num2) && num14 <= num)
				{
					num2 = num14;
					xYZ = new XYZ(num12, num13, xyz_4.Z);
					tAf9RiJOg4S = SnapType.Midpoint;
				}
				if ((FiA9RLcY0OT != EditMode.DrawBeam && FiA9RLcY0OT != EditMode.DrawVirtualBeam) || dvs9RxkNti3.Count != 1)
				{
					continue;
				}
				XYZ xYZ4 = dvs9RxkNti3[0];
				double num15 = xYZ3.X - xYZ2.X;
				double num16 = xYZ3.Y - xYZ2.Y;
				double num17 = num15 * num15 + num16 * num16;
				if (!(num17 > 1E-06))
				{
					continue;
				}
				double num18 = ((xYZ4.X - xYZ2.X) * num15 + (xYZ4.Y - xYZ2.Y) * num16) / num17;
				if (num18 >= -0.01 && num18 <= 1.01)
				{
					double num19 = xYZ2.X + num18 * num15;
					double num20 = xYZ2.Y + num18 * num16;
					double num21 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, num19, num20);
					if (num21 < num2 && num21 <= num)
					{
						num2 = num21;
						xYZ = new XYZ(num19, num20, xyz_4.Z);
						tAf9RiJOg4S = SnapType.Perpendicular;
					}
				}
			}
		}
		if (kek9Pu6UAbT.SimulatedLoads != null)
		{
			foreach (AnalyticalLoadData simulatedLoad in kek9Pu6UAbT.SimulatedLoads)
			{
				double num22 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, simulatedLoad.StartX, simulatedLoad.StartY);
				if (!(num22 >= num2) && num22 <= num)
				{
					num2 = num22;
					xYZ = new XYZ(simulatedLoad.StartX, simulatedLoad.StartY, xyz_4.Z);
					tAf9RiJOg4S = SnapType.Endpoint;
				}
				double num23 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, simulatedLoad.EndX, simulatedLoad.EndY);
				if (!(num23 >= num2) && num23 <= num)
				{
					num2 = num23;
					xYZ = new XYZ(simulatedLoad.EndX, simulatedLoad.EndY, xyz_4.Z);
					tAf9RiJOg4S = SnapType.Endpoint;
				}
				double num24 = (simulatedLoad.StartX + simulatedLoad.EndX) / 2.0;
				double num25 = (simulatedLoad.StartY + simulatedLoad.EndY) / 2.0;
				double num26 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, num24, num25);
				if (!(num26 >= num2) && num26 <= num)
				{
					num2 = num26;
					xYZ = new XYZ(num24, num25, xyz_4.Z);
					tAf9RiJOg4S = SnapType.Midpoint;
				}
				if ((FiA9RLcY0OT != EditMode.DrawBeam && FiA9RLcY0OT != EditMode.DrawVirtualBeam) || dvs9RxkNti3.Count != 1)
				{
					continue;
				}
				XYZ xYZ5 = dvs9RxkNti3[0];
				double num27 = simulatedLoad.EndX - simulatedLoad.StartX;
				double num28 = simulatedLoad.EndY - simulatedLoad.StartY;
				double num29 = num27 * num27 + num28 * num28;
				if (!(num29 > 1E-06))
				{
					continue;
				}
				double num30 = ((xYZ5.X - simulatedLoad.StartX) * num27 + (xYZ5.Y - simulatedLoad.StartY) * num28) / num29;
				if (num30 >= -0.01 && num30 <= 1.01)
				{
					double num31 = simulatedLoad.StartX + num30 * num27;
					double num32 = simulatedLoad.StartY + num30 * num28;
					double num33 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, num31, num32);
					if (num33 < num2 && num33 <= num)
					{
						num2 = num33;
						xYZ = new XYZ(num31, num32, xyz_4.Z);
						tAf9RiJOg4S = SnapType.Perpendicular;
					}
				}
			}
		}
		if ((FiA9RLcY0OT == EditMode.DrawBeam || FiA9RLcY0OT == EditMode.DrawVirtualBeam) && dvs9RxkNti3.Count == 1)
		{
			XYZ xYZ6 = dvs9RxkNti3[0];
			foreach (AnalyticalFrameData beam3 in kek9Pu6UAbT.Beams)
			{
				double num34 = beam3.X2 - beam3.X1;
				double num35 = beam3.Y2 - beam3.Y1;
				double num36 = num34 * num34 + num35 * num35;
				if (num36 < 1E-06)
				{
					continue;
				}
				double num37 = ((xYZ6.X - beam3.X1) * num34 + (xYZ6.Y - beam3.Y1) * num35) / num36;
				if (num37 >= -0.01 && num37 <= 1.01)
				{
					double num38 = beam3.X1 + num37 * num34;
					double num39 = beam3.Y1 + num37 * num35;
					double num40 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, num38, num39);
					if (num40 < num2 && num40 <= num)
					{
						num2 = num40;
						xYZ = new XYZ(num38, num39, xyz_4.Z);
						tAf9RiJOg4S = SnapType.Perpendicular;
					}
				}
			}
		}
		if (xYZ == null)
		{
			foreach (AnalyticalFrameData beam4 in kek9Pu6UAbT.Beams)
			{
				double num41 = beam4.X2 - beam4.X1;
				double num42 = beam4.Y2 - beam4.Y1;
				double num43 = num41 * num41 + num42 * num42;
				if (!(num43 < 1E-06))
				{
					double val = ((xyz_4.X - beam4.X1) * num41 + (xyz_4.Y - beam4.Y1) * num42) / num43;
					val = Math.Max(0.0, Math.Min(1.0, val));
					double num44 = beam4.X1 + val * num41;
					double num45 = beam4.Y1 + val * num42;
					double num46 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, num44, num45);
					if (num46 < num2 && num46 <= num)
					{
						num2 = num46;
						xYZ = new XYZ(num44, num45, xyz_4.Z);
						tAf9RiJOg4S = SnapType.Nearest;
					}
				}
			}
			foreach (AnalyticalAreaData slab3 in kek9Pu6UAbT.Slabs)
			{
				if (slab3.Points == null || slab3.Points.Count < 3)
				{
					continue;
				}
				for (int num47 = 0; num47 < slab3.Points.Count; num47++)
				{
					XYZ xYZ7 = slab3.Points[num47];
					XYZ xYZ8 = slab3.Points[(num47 + 1) % slab3.Points.Count];
					double num48 = xYZ8.X - xYZ7.X;
					double num49 = xYZ8.Y - xYZ7.Y;
					double num50 = num48 * num48 + num49 * num49;
					if (num50 >= 1E-06)
					{
						double val2 = ((xyz_4.X - xYZ7.X) * num48 + (xyz_4.Y - xYZ7.Y) * num49) / num50;
						val2 = Math.Max(0.0, Math.Min(1.0, val2));
						double num51 = xYZ7.X + val2 * num48;
						double num52 = xYZ7.Y + val2 * num49;
						double num53 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, num51, num52);
						if (num53 < num2 && num53 <= num)
						{
							num2 = num53;
							xYZ = new XYZ(num51, num52, xyz_4.Z);
							tAf9RiJOg4S = SnapType.Nearest;
						}
					}
				}
			}
			if (kek9Pu6UAbT.SimulatedLoads != null)
			{
				foreach (AnalyticalLoadData simulatedLoad2 in kek9Pu6UAbT.SimulatedLoads)
				{
					double num54 = simulatedLoad2.EndX - simulatedLoad2.StartX;
					double num55 = simulatedLoad2.EndY - simulatedLoad2.StartY;
					double num56 = num54 * num54 + num55 * num55;
					if (!(num56 < 1E-06))
					{
						double val3 = ((xyz_4.X - simulatedLoad2.StartX) * num54 + (xyz_4.Y - simulatedLoad2.StartY) * num55) / num56;
						val3 = Math.Max(0.0, Math.Min(1.0, val3));
						double num57 = simulatedLoad2.StartX + val3 * num54;
						double num58 = simulatedLoad2.StartY + val3 * num55;
						double num59 = VeA9PUoPKaZ(xyz_4.X, xyz_4.Y, num57, num58);
						if (num59 < num2 && num59 <= num)
						{
							num2 = num59;
							xYZ = new XYZ(num57, num58, xyz_4.Z);
							tAf9RiJOg4S = SnapType.Nearest;
						}
					}
				}
			}
		}
		return xYZ ?? xyz_4;
	}

	private void Dp39PekPiiG()
	{
		//IL_0989: Unknown result type (might be due to invalid IL or missing references)
		//IL_098e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0822: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b97: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		if (FiA9RLcY0OT == EditMode.OffsetBeam && MEH9RlTZLvY != null && Kxp9RMFA2KW != null && jBb9R9tX6WR != null)
		{
			Point val = Project(Kxp9RMFA2KW.X, Kxp9RMFA2KW.Y, Kxp9RMFA2KW.Z);
			Point val2 = Project(jBb9R9tX6WR.X, jBb9R9tX6WR.Y, jBb9R9tX6WR.Z);
			System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
			line.X1 = val.X;
			line.Y1 = val.Y;
			line.X2 = val2.X;
			line.Y2 = val2.Y;
			line.Stroke = Brushes.Red;
			line.StrokeThickness = 1.8;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 3.0 });
			line.IsHitTestVisible = false;
			System.Windows.Shapes.Line element = line;
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		}
		if (dvs9RxkNti3.Count > 0)
		{
			for (int i = 0; i < dvs9RxkNti3.Count - 1; i++)
			{
				Point val3 = Project(dvs9RxkNti3[i].X, dvs9RxkNti3[i].Y, dvs9RxkNti3[i].Z);
				Point val4 = Project(dvs9RxkNti3[i + 1].X, dvs9RxkNti3[i + 1].Y, dvs9RxkNti3[i + 1].Z);
				System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
				line.X1 = val3.X;
				line.Y1 = val3.Y;
				line.X2 = val4.X;
				line.Y2 = val4.Y;
				line.Stroke = Brushes.Red;
				line.StrokeThickness = 1.5;
				line.StrokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
				line.IsHitTestVisible = false;
				System.Windows.Shapes.Line element2 = line;
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
			}
		}
		if (SFb9ReNCfuc == null)
		{
			return;
		}
		if (FiA9RLcY0OT != EditMode.DrawPanel)
		{
			if ((FiA9RLcY0OT == EditMode.DrawBeam || FiA9RLcY0OT == EditMode.DrawVirtualBeam) && dvs9RxkNti3.Count == 1)
			{
				Point val5 = Project(dvs9RxkNti3[0].X, dvs9RxkNti3[0].Y, dvs9RxkNti3[0].Z);
				Point val6 = Project(SFb9ReNCfuc.X, SFb9ReNCfuc.Y, SFb9ReNCfuc.Z);
				System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
				line.X1 = val5.X;
				line.Y1 = val5.Y;
				line.X2 = val6.X;
				line.Y2 = val6.Y;
				line.Stroke = ((FiA9RLcY0OT != EditMode.DrawVirtualBeam) ? Brushes.Red : Brushes.DeepSkyBlue);
				line.StrokeThickness = 1.5;
				line.StrokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
				line.IsHitTestVisible = false;
				System.Windows.Shapes.Line element3 = line;
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element3);
			}
		}
		else if (VvL9RCfarfP != PanelDrawMode.Rectangle || dvs9RxkNti3.Count != 1)
		{
			if (VvL9RCfarfP == PanelDrawMode.Polygon && dvs9RxkNti3.Count >= 1)
			{
				Point val7 = Project(dvs9RxkNti3[dvs9RxkNti3.Count - 1].X, dvs9RxkNti3[dvs9RxkNti3.Count - 1].Y, dvs9RxkNti3[dvs9RxkNti3.Count - 1].Z);
				Point val8 = Project(SFb9ReNCfuc.X, SFb9ReNCfuc.Y, SFb9ReNCfuc.Z);
				System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
				line.X1 = val7.X;
				line.Y1 = val7.Y;
				line.X2 = val8.X;
				line.Y2 = val8.Y;
				line.Stroke = Brushes.Red;
				line.StrokeThickness = 1.5;
				line.StrokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
				line.IsHitTestVisible = false;
				System.Windows.Shapes.Line element4 = line;
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element4);
				if (dvs9RxkNti3.Count >= 2)
				{
					Point val9 = Project(dvs9RxkNti3[0].X, dvs9RxkNti3[0].Y, dvs9RxkNti3[0].Z);
					line = new System.Windows.Shapes.Line();
					line.X1 = val8.X;
					line.Y1 = val8.Y;
					line.X2 = val9.X;
					line.Y2 = val9.Y;
					line.Stroke = Brushes.Orange;
					line.StrokeThickness = 1.0;
					line.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 3.0 });
					line.IsHitTestVisible = false;
					System.Windows.Shapes.Line element5 = line;
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element5);
				}
			}
		}
		else
		{
			Point val10 = Project(dvs9RxkNti3[0].X, dvs9RxkNti3[0].Y, dvs9RxkNti3[0].Z);
			Point val11 = Project(SFb9ReNCfuc.X, SFb9ReNCfuc.Y, SFb9ReNCfuc.Z);
			double num = Math.Min(val10.X, val11.X);
			double num2 = Math.Max(val10.X, val11.X);
			double num3 = Math.Min(val10.Y, val11.Y);
			double num4 = Math.Max(val10.Y, val11.Y);
			System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle();
			rectangle.Width = num2 - num;
			rectangle.Height = num4 - num3;
			rectangle.Stroke = Brushes.Red;
			rectangle.StrokeThickness = 1.5;
			rectangle.StrokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
			rectangle.IsHitTestVisible = false;
			System.Windows.Shapes.Rectangle element6 = rectangle;
			Canvas.SetLeft(element6, num);
			Canvas.SetTop(element6, num3);
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element6);
		}
		if ((FiA9RLcY0OT != EditMode.DrawPanel && FiA9RLcY0OT != EditMode.DrawBeam && FiA9RLcY0OT != EditMode.DrawVirtualBeam && FiA9RLcY0OT != EditMode.OffsetBeam) || tAf9RiJOg4S == SnapType.None)
		{
			return;
		}
		Point val12 = Project(SFb9ReNCfuc.X, SFb9ReNCfuc.Y, SFb9ReNCfuc.Z);
		double num5 = 9.0 * Math.Min(1.3, kek9Pu6UAbT.LineThickness);
		double strokeThickness = 1.2 * kek9Pu6UAbT.LineThickness;
		if (tAf9RiJOg4S != SnapType.Midpoint)
		{
			if (tAf9RiJOg4S != SnapType.Perpendicular)
			{
				if (tAf9RiJOg4S != SnapType.Nearest)
				{
					System.Windows.Shapes.Ellipse element7 = new System.Windows.Shapes.Ellipse
					{
						Width = num5,
						Height = num5,
						Stroke = Brushes.LimeGreen,
						StrokeThickness = strokeThickness,
						Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(60, 0, byte.MaxValue, 0)),
						IsHitTestVisible = false
					};
					Canvas.SetLeft(element7, val12.X - num5 / 2.0);
					Canvas.SetTop(element7, val12.Y - num5 / 2.0);
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element7);
				}
				else
				{
					System.Windows.Shapes.Line element8 = new System.Windows.Shapes.Line
					{
						X1 = val12.X - num5 / 2.0,
						Y1 = val12.Y - num5 / 2.0,
						X2 = val12.X + num5 / 2.0,
						Y2 = val12.Y + num5 / 2.0,
						Stroke = Brushes.LimeGreen,
						StrokeThickness = strokeThickness,
						IsHitTestVisible = false
					};
					System.Windows.Shapes.Line element9 = new System.Windows.Shapes.Line
					{
						X1 = val12.X - num5 / 2.0,
						Y1 = val12.Y + num5 / 2.0,
						X2 = val12.X + num5 / 2.0,
						Y2 = val12.Y - num5 / 2.0,
						Stroke = Brushes.LimeGreen,
						StrokeThickness = strokeThickness,
						IsHitTestVisible = false
					};
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element8);
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element9);
				}
			}
			else
			{
				System.Windows.Shapes.Rectangle element10 = new System.Windows.Shapes.Rectangle
				{
					Width = num5,
					Height = num5,
					Stroke = Brushes.LimeGreen,
					StrokeThickness = strokeThickness,
					Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(60, 0, byte.MaxValue, 0)),
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element10, val12.X - num5 / 2.0);
				Canvas.SetTop(element10, val12.Y - num5 / 2.0);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element10);
			}
		}
		else
		{
			Polygon polygon = new Polygon
			{
				Stroke = Brushes.LimeGreen,
				StrokeThickness = strokeThickness,
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(60, 0, byte.MaxValue, 0)),
				IsHitTestVisible = false
			};
			polygon.Points.Add(new Point(val12.X, val12.Y - num5 / 2.0));
			polygon.Points.Add(new Point(val12.X - num5 / 2.0, val12.Y + num5 / 2.0));
			polygon.Points.Add(new Point(val12.X + num5 / 2.0, val12.Y + num5 / 2.0));
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon);
		}
	}

	private void JLv9PlG4fmW()
	{
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)TxtTempDimInput).Visibility = System.Windows.Visibility.Collapsed;
		Hih9Rc4PqpS = null;
		lED9RTktnpi = null;
		OIt9R3TqJOX = 0.0;
		Vyq9RZ3n2CS = null;
		qvZ9RJ8jx6T = false;
		if (kek9Pu6UAbT.SelectedViewModeIndex != 0 || FiA9RLcY0OT != EditMode.None || kek9Pu6UAbT.SelectedElementsList.Count != 1 || !(kek9Pu6UAbT.SelectedElementsList[0] is AnalyticalFrameData { FrameType: "Beam" } analyticalFrameData2))
		{
			return;
		}
		double num = kek9Pu6UAbT.SelectedStory?.Elevation ?? 0.0;
		if (!(Math.Abs(analyticalFrameData2.Z1 - num) <= 0.5))
		{
			return;
		}
		double num2 = analyticalFrameData2.X2 - analyticalFrameData2.X1;
		double num3 = analyticalFrameData2.Y2 - analyticalFrameData2.Y1;
		if (!(Math.Sqrt(num2 * num2 + num3 * num3) >= 0.01))
		{
			return;
		}
		double num4 = Math.Atan2(num3, num2) * 180.0 / Math.PI;
		if (!(num4 >= 0.0))
		{
			num4 += 360.0;
		}
		XYZ xYZ = new XYZ((analyticalFrameData2.X1 + analyticalFrameData2.X2) / 2.0, (analyticalFrameData2.Y1 + analyticalFrameData2.Y2) / 2.0, analyticalFrameData2.Z1);
		bool flag = false;
		foreach (AnalyticalGridData grid in kek9Pu6UAbT.Grids)
		{
			double num5 = ((!(grid.Direction == "X")) ? 0.0 : 90.0);
			double num6 = Math.Abs(num4 - num5);
			if (!(num6 <= 180.0))
			{
				num6 = 360.0 - num6;
			}
			if ((!(num6 >= 5.0) || Math.Abs(num6 - 180.0) < 5.0) && !(((!(grid.Direction == "X")) ? Math.Abs(xYZ.Y - grid.Coordinate) : Math.Abs(xYZ.X - grid.Coordinate)) >= 0.02))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		double num7 = 8.0;
		XYZ xYZ2 = null;
		foreach (AnalyticalFrameData beam in kek9Pu6UAbT.Beams)
		{
			if (beam.RevitId == analyticalFrameData2.RevitId || !(Math.Abs(beam.Z1 - num) < 0.5))
			{
				continue;
			}
			double num8 = beam.X2 - beam.X1;
			double num9 = beam.Y2 - beam.Y1;
			if (Math.Sqrt(num8 * num8 + num9 * num9) < 0.01)
			{
				continue;
			}
			double num10 = Math.Atan2(num9, num8) * 180.0 / Math.PI;
			if (!(num10 >= 0.0))
			{
				num10 += 360.0;
			}
			double num11 = Math.Abs(num4 - num10);
			if (!(num11 <= 180.0))
			{
				num11 = 360.0 - num11;
			}
			if (!(num11 >= 5.0) || Math.Abs(num11 - 180.0) < 5.0)
			{
				XYZ xYZ3 = pBe9PCUSr2V(xYZ, new XYZ(beam.X1, beam.Y1, beam.Z1), new XYZ(beam.X2, beam.Y2, beam.Z2));
				double num12 = VeA9PUoPKaZ(xYZ.X, xYZ.Y, xYZ3.X, xYZ3.Y);
				if (num12 > 0.05 && num12 < num7)
				{
					num7 = num12;
					xYZ2 = xYZ3;
					Hih9Rc4PqpS = beam;
					lED9RTktnpi = null;
				}
			}
		}
		foreach (AnalyticalGridData grid2 in kek9Pu6UAbT.Grids)
		{
			double num13 = ((!(grid2.Direction == "X")) ? 0.0 : 90.0);
			double num14 = Math.Abs(num4 - num13);
			if (!(num14 <= 180.0))
			{
				num14 = 360.0 - num14;
			}
			if (!(num14 >= 5.0) || Math.Abs(num14 - 180.0) < 5.0)
			{
				XYZ xYZ4 = null;
				xYZ4 = ((grid2.Direction == "X") ? new XYZ(grid2.Coordinate, xYZ.Y, xYZ.Z) : new XYZ(xYZ.X, grid2.Coordinate, xYZ.Z));
				double num15 = VeA9PUoPKaZ(xYZ.X, xYZ.Y, xYZ4.X, xYZ4.Y);
				if (num15 > 0.05 && num15 < num7)
				{
					num7 = num15;
					xYZ2 = xYZ4;
					lED9RTktnpi = grid2;
					Hih9Rc4PqpS = null;
				}
			}
		}
		if (xYZ2 == null)
		{
			return;
		}
		OIt9R3TqJOX = num7;
		double num16 = xYZ.X - xYZ2.X;
		double num17 = xYZ.Y - xYZ2.Y;
		double num18 = Math.Sqrt(num16 * num16 + num17 * num17);
		if (!(num18 <= 0.001))
		{
			Vyq9RZ3n2CS = new XYZ(num16 / num18, num17 / num18, 0.0);
		}
		Point val = Project(xYZ.X, xYZ.Y, xYZ.Z);
		Point val2 = Project(xYZ2.X, xYZ2.Y, xYZ2.Z);
		System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
		line.X1 = val.X;
		line.Y1 = val.Y;
		line.X2 = val2.X;
		line.Y2 = val2.Y;
		line.Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229));
		line.StrokeThickness = 1.2;
		line.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 3.0 });
		line.IsHitTestVisible = false;
		System.Windows.Shapes.Line element = line;
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		jrd9PMU7IT4(val, val2);
		jrd9PMU7IT4(val2, val);
		Point point = new Point((val.X + val2.X) / 2.0, (val.Y + val2.Y) / 2.0);
		double x = val2.X - val.X;
		double num19 = Math.Atan2(val2.Y - val.Y, x) * 180.0 / Math.PI;
		if (num19 <= 90.0)
		{
			if (!(num19 >= -90.0))
			{
				num19 += 180.0;
			}
		}
		else
		{
			num19 -= 180.0;
		}
		iT09RPgGWLc = point;
		G5Z9RR60Za5 = num19;
		qvZ9RJ8jx6T = true;
		try
		{
			Point val3 = ((UIElement)PlanCanvas).TranslatePoint(point, (UIElement)CanvasContainer);
			((FrameworkElement)TxtTempDimInput).Width = 65.0;
			((FrameworkElement)TxtTempDimInput).Height = 22.0;
			((FrameworkElement)TxtTempDimInput).Margin = new Thickness(val3.X - 32.5, val3.Y - 11.0, 0.0, 0.0);
			((System.Windows.Controls.TextBox)TxtTempDimInput).Text = Math.Round(OIt9R3TqJOX * 1000.0, 0).ToString();
			((UIElement)TxtTempDimInput).RenderTransformOrigin = new Point(0.5, 0.5);
			((UIElement)TxtTempDimInput).RenderTransform = new RotateTransform(num19);
			((UIElement)TxtTempDimInput).Visibility = System.Windows.Visibility.Visible;
		}
		catch
		{
		}
	}

	private void jrd9PMU7IT4(Point point_3, Point point_4)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		double num = point_4.X - point_3.X;
		double num2 = point_4.Y - point_3.Y;
		double double_ = Math.Sqrt(num * num + num2 * num2);
		U1U9ZQv1Kc5(point_3, num, num2, double_);
	}

	private void v0X9P9kerpq()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!qvZ9RJ8jx6T || ((UIElement)TxtTempDimInput).Visibility != System.Windows.Visibility.Visible)
		{
			return;
		}
		try
		{
			Point val = ((UIElement)PlanCanvas).TranslatePoint(iT09RPgGWLc, (UIElement)CanvasContainer);
			((FrameworkElement)TxtTempDimInput).Margin = new Thickness(val.X - 32.5, val.Y - 11.0, 0.0, 0.0);
		}
		catch
		{
		}
	}

	private void uBN9PxneqUT(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if ((int)e.Key != 6)
		{
			if ((int)e.Key == 13)
			{
				((UIElement)TxtTempDimInput).Visibility = System.Windows.Visibility.Collapsed;
				xhc93z8v1Zp();
				e.Handled = true;
			}
		}
		else
		{
			jlQ9Pj9BDHw();
			e.Handled = true;
		}
	}

	private void wma9PmeLOIU(object sender, RoutedEventArgs e)
	{
		((UIElement)TxtTempDimInput).Visibility = System.Windows.Visibility.Collapsed;
		xhc93z8v1Zp();
	}

	private void jlQ9Pj9BDHw()
	{
		if (kek9Pu6UAbT.SelectedElementsList.Count != 1 || !(kek9Pu6UAbT.SelectedElementsList[0] is AnalyticalFrameData { FrameType: "Beam" } analyticalFrameData2) || Vyq9RZ3n2CS == null || !(OIt9R3TqJOX > 0.001))
		{
			return;
		}
		if (!double.TryParse(((System.Windows.Controls.TextBox)TxtTempDimInput).Text, out var result))
		{
			MessageBox.Show("Vui lòng nhập một số nguyên khoảng cách (mm) hợp lệ.", "Lỗi nhập liệu");
			return;
		}
		double num = result / 1000.0 - OIt9R3TqJOX;
		if (Math.Abs(num) > 0.001)
		{
			double shiftBeamDx = Vyq9RZ3n2CS.X * num;
			double shiftBeamDy = Vyq9RZ3n2CS.Y * num;
			kek9Pu6UAbT.ShiftBeamRevitId = analyticalFrameData2.RevitId;
			kek9Pu6UAbT.ShiftBeamDx = shiftBeamDx;
			kek9Pu6UAbT.ShiftBeamDy = shiftBeamDy;
			kek9Pu6UAbT.FLT9m2cXlgm(AnalyticalManagerRequestId.UpdateBeamGeometry);
			((UIElement)TxtTempDimInput).Visibility = System.Windows.Visibility.Collapsed;
			xhc93z8v1Zp();
			TxtStatus.Text = $"Đang dịch chuyển dầm trong Revit cách dầm mốc {result} mm...";
		}
	}

	private int jDC9PNRTb5j(ElementId elementId_0)
	{
		if (!(elementId_0 == null))
		{
			return (int)elementId_0.Value;
		}
		return -1;
	}


	[CompilerGenerated]
	private void ong9PcaTPx0()
	{
		Close();
	}

	[CompilerGenerated]
	private void pj89PT0YuBW()
	{
		Hide();
	}

	[CompilerGenerated]
	private void HTl9P3JniMt()
	{
		Show();
		WindowState = WindowState.Normal;
	}

	[CompilerGenerated]
	private void trX9PZAGGdh(object? sender, EventArgs e)
	{
		qLD9Z1XwlrP();
	}

	[CompilerGenerated]
	private void YHB9PPLJjEl(object? sender, EventArgs e)
	{
		NKr9Zgccj4S();
	}

	[CompilerGenerated]
	private void WBI9PRbZ1CV(object? sender, EventArgs e)
	{
		oq69Za913SP();
	}

	[CompilerGenerated]
	private void Ojx9PJgXtfX(object? sender, EventArgs e)
	{
		gJK9PVt9IaS();
	}

	[CompilerGenerated]
	private void bZb9PDvIe5u(object? sender, EventArgs e)
	{
		lTg9ZoVraTq();
	}

	[CompilerGenerated]
	private void Gi79PbTOWuV(object? sender, EventArgs e)
	{
		nDB9ZkaMr0T();
	}

	[CompilerGenerated]
	private void CBa9Pvgjwxc(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedElementsList")
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				Wep9ZvrqyXo();
			}));
		}
	}

	[CompilerGenerated]
	private void NX09PBDbF2X()
	{
		Wep9ZvrqyXo();
	}

	[CompilerGenerated]
	private void FYV9PGt4gA9(object sender, MouseEventArgs e)
	{
		if (WXf9Ptdo3SF)
		{
			nj893KA79Hn();
		}
	}

	[CompilerGenerated]
	private void sxB9PhV4V2d(object sender, RoutedEventArgs e)
	{
		Ngd93F7DU8a();
		xhc93z8v1Zp();
	}

	[CompilerGenerated]
	private void j169PwG1ubI()
	{
		xhc93z8v1Zp();
	}

	[CompilerGenerated]
	private bool alY9PQJigHs(AnalyticalFrameData analyticalFrameData_1)
	{
		return analyticalFrameData_1.RevitId == lv29RV2QaGv.Load.ElementId;
	}

	[CompilerGenerated]
	private bool tYN9P6UQeTE(AnalyticalGridData analyticalGridData_1)
	{
		return analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName;
	}

	[CompilerGenerated]
	private bool G9g9PrbdGcl(AnalyticalGridData analyticalGridData_1)
	{
		return analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName;
	}

	[CompilerGenerated]
	private bool rtG9PX7AC8U(AnalyticalGridData analyticalGridData_1)
	{
		return analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName;
	}

	[CompilerGenerated]
	private bool Tv39P0da9JV(AnalyticalGridData analyticalGridData_1)
	{
		return analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName;
	}

	[CompilerGenerated]
	private bool ev09P2cDncQ(AnalyticalGridData analyticalGridData_1)
	{
		return analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName;
	}

	[CompilerGenerated]
	private bool msO9PfR9HQG(AnalyticalGridData analyticalGridData_1)
	{
		return analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName;
	}

	[CompilerGenerated]
	private Point gWw9PIIe0aS(XYZ xyz_4)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return new Point(L8593YeyueU(xyz_4.X), Gc093dwUlEC(xyz_4.Y));
	}

	[CompilerGenerated]
	private dynamic E6b9PyIqCDk(Material material_0)
	{
		return new
		{
			Id = jDC9PNRTb5j(material_0.Id),
			MaterialName = material_0.Name
		};
	}

	[CompilerGenerated]
	private void Tcl9PSa7B9C(object sender, RoutedEventArgs e)
	{
		baM9ZWkgK8V(PanelDrawMode.Rectangle);
	}

	[CompilerGenerated]
	private void SV39PWOC6a7(object sender, RoutedEventArgs e)
	{
		baM9ZWkgK8V(PanelDrawMode.Polygon);
	}

	[CompilerGenerated]
	private dynamic qBo9P82NUv3(Material material_0)
	{
		return new
		{
			Id = jDC9PNRTb5j(material_0.Id),
			MaterialName = material_0.Name
		};
	}

	[CompilerGenerated]
	private bool j2I9P5bAcXm(AnalyticalGridData analyticalGridData_1)
	{
		return analyticalGridData_1.Name == kek9Pu6UAbT.SelectedElevationGridName;
	}

	internal static bool V2ilITQYQnx7xNfHZjBw()
	{
		return USoOixQYwF7kbncamocU == null;
	}
}
