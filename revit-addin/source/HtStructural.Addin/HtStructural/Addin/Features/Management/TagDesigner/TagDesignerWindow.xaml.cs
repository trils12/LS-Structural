using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Management.TagDesigner;

public partial class TagDesignerWindow : BaseWindow, IComponentConnector
{
	private struct VPeoRcPDNTMKbQAA6jm7
	{
		public Point DOhPDcEtsjR;

		public string iqFPDTXT0fv;

		public Point YEqPD38i0KQ;
	}

	private readonly TagDesignerViewModel SrNLDzO39Ut;

	private double bqeLbVMUF5T = 25.0;

	private double ungLbnhXqAC;

	private double zdRLbsZb5AC;

	private bool o3SLbHSVUOE;

	private Point U1KLbUbhHQx;

	private bool UEiLbLm7lV8;

	private Point oFOLbCDe1sO;

	private VPeoRcPDNTMKbQAA6jm7 e9vLbiugWaL;

	private bool jEYLbecBncJ;

	private Point ALQLblObULd;

	private double kEGLbMEp2iB = 5.0;

	private bool GmrLb9EBGiw;

	private bool cJgLbxEaXiU;

	private Point cfNLbmY3m1Q;

	private readonly List<TagGeometryItem> oH2LbjFaiow = new List<TagGeometryItem>();

	private readonly Dictionary<string, Point[]> gdxLbNoU0iC = new Dictionary<string, Point[]>();

	private bool Y6DLbchgWSv;

	private Point QgkLbTa4WER;

	private Point wtILb321kvJ;

	private readonly Dictionary<string, Rect> YRxLbZ6foLJ = new Dictionary<string, Rect>();

	private bool qMGLbPdfELT;

	private static object PGZNaVwyKTg5L1UUyxvo;

	public TagDesignerWindow(UIApplication uiapplication_0)
	{
		InitializeComponent();
		Document document_ = uiapplication_0.ActiveUIDocument?.Document;
		TagDesignerHandler cADkTjLvXtL0VCHyCSK2 = new TagDesignerHandler();
		ExternalEvent externalEvent_ = ExternalEvent.Create(cADkTjLvXtL0VCHyCSK2);
		SrNLDzO39Ut = new TagDesignerViewModel(document_, externalEvent_, cADkTjLvXtL0VCHyCSK2);
		DataContext = SrNLDzO39Ut;
		SrNLDzO39Ut.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "SelectedItem")
			{
				dndLDDerqkD();
				U81LDhdFHQh();
			}
			else if (e.PropertyName == "ActiveTool")
			{
				UU3LDRwMon4();
				U81LDhdFHQh();
			}
		};
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			qXQLDbyn4ct();
			U81LDhdFHQh();
		};
		PreviewKeyDown += ds8LDJAUwBp;
	}

	private void UU3LDRwMon4()
	{
		UEiLbLm7lV8 = false;
		jEYLbecBncJ = false;
		Y6DLbchgWSv = false;
		o3SLbHSVUOE = false;
		NBYLDuUQTQe();
		if (((UIElement)DesignerCanvas).IsMouseCaptured)
		{
			((UIElement)DesignerCanvas).ReleaseMouseCapture();
		}
	}

	private void ds8LDJAUwBp(object sender, KeyEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		if (Keyboard.FocusedElement is System.Windows.Controls.TextBox || SrNLDzO39Ut == null)
		{
			return;
		}
		if ((int)e.Key != 13)
		{
			if ((int)e.Key == 32 && SrNLDzO39Ut.DeleteSelectedCommand != null && SrNLDzO39Ut.DeleteSelectedCommand.CanExecute(null))
			{
				SrNLDzO39Ut.DeleteSelectedCommand.Execute(null);
				U81LDhdFHQh();
				e.Handled = true;
			}
		}
		else
		{
			UU3LDRwMon4();
			SrNLDzO39Ut.ActiveTool = TagDesignerToolMode.Select;
			SrNLDzO39Ut.StatusMessage = "Đã hủy lệnh đang vẽ.";
			U81LDhdFHQh();
			e.Handled = true;
		}
	}

	private void dndLDDerqkD()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (SrNLDzO39Ut?.SelectedLineItem != null)
		{
			Point val;
			if (TxtLineX1 != null)
			{
				object txtLineX = TxtLineX1;
				val = SrNLDzO39Ut.SelectedLineItem.StartPoint;
				((System.Windows.Controls.TextBox)txtLineX).Text = val.X.ToString("F1");
			}
			if (TxtLineY1 != null)
			{
				object txtLineY = TxtLineY1;
				val = SrNLDzO39Ut.SelectedLineItem.StartPoint;
				((System.Windows.Controls.TextBox)txtLineY).Text = val.Y.ToString("F1");
			}
			if (TxtLineX2 != null)
			{
				object txtLineX2 = TxtLineX2;
				val = SrNLDzO39Ut.SelectedLineItem.EndPoint;
				((System.Windows.Controls.TextBox)txtLineX2).Text = val.X.ToString("F1");
			}
			if (TxtLineY2 != null)
			{
				object txtLineY2 = TxtLineY2;
				val = SrNLDzO39Ut.SelectedLineItem.EndPoint;
				((System.Windows.Controls.TextBox)txtLineY2).Text = val.Y.ToString("F1");
			}
		}
	}

	private void qXQLDbyn4ct()
	{
		if (((FrameworkElement)DesignerCanvas).ActualWidth > 0.0 && ((FrameworkElement)DesignerCanvas).ActualHeight > 0.0)
		{
			ungLbnhXqAC = 0.0;
			zdRLbsZb5AC = 0.0;
			bqeLbVMUF5T = 25.0;
			U81LDhdFHQh();
		}
	}

	private VPeoRcPDNTMKbQAA6jm7 HwtLDvP4ko0(Point point_6, double double_4, double double_5)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		double num = (point_6.X - double_4) / bqeLbVMUF5T;
		double num2 = (double_5 - point_6.Y) / bqeLbVMUF5T;
		Point val = new Point(num, num2);
		if (!UEiLbLm7lV8)
		{
			Point dOhPDcEtsjR = new Point(0.0, 0.0);
			if (!(point_6.XQcLD3cUCLf(new Point(double_4, double_5)) >= 12.0))
			{
				return new VPeoRcPDNTMKbQAA6jm7
				{
					DOhPDcEtsjR = dOhPDcEtsjR,
					iqFPDTXT0fv = "Origin (Tâm Trục 0,0)",
					YEqPD38i0KQ = new Point(double_4, double_5)
				};
			}
		}
		double num3 = 10.0 / bqeLbVMUF5T;
		VPeoRcPDNTMKbQAA6jm7 vpeoRcPDNTMKbQAA6jm7_ = new VPeoRcPDNTMKbQAA6jm7
		{
			DOhPDcEtsjR = new Point(Math.Round(num * 2.0) / 2.0, Math.Round(num2 * 2.0) / 2.0),
			iqFPDTXT0fv = "Grid 0.5mm"
		};
		double double_6 = num3;
		if (SrNLDzO39Ut?.LayoutModel?.GeometryItems != null)
		{
			foreach (TagGeometryItem geometryItem in SrNLDzO39Ut.LayoutModel.GeometryItems)
			{
				if (!(geometryItem is TagLineItem tagLineItem2))
				{
					Point[] array;
					if (!(geometryItem is TagCircleItem tagCircleItem))
					{
						if (!(geometryItem is TagRectangleItem tagRectangleItem2))
						{
							if (geometryItem is TagLabelItem tagLabelItem2)
							{
								Point val2 = new Point(tagLabelItem2.PositionX, tagLabelItem2.PositionY);
								double num4 = val2.XQcLD3cUCLf(val);
								if (num4 < double_6)
								{
									double_6 = num4;
									vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR = val2;
								}
							}
							continue;
						}
						Point val3 = new Point(tagRectangleItem2.TopLeftX + tagRectangleItem2.Width / 2.0, tagRectangleItem2.TopLeftY - tagRectangleItem2.Height / 2.0);
						double num5 = val3.XQcLD3cUCLf(val);
						if (!(num5 >= double_6))
						{
							double_6 = num5;
							vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR = val3;
							vpeoRcPDNTMKbQAA6jm7_.iqFPDTXT0fv = "Center (Tâm Khung)";
						}
						Point val4 = new Point(tagRectangleItem2.TopLeftX, tagRectangleItem2.TopLeftY);
						Point val5 = new Point(tagRectangleItem2.TopLeftX + tagRectangleItem2.Width, tagRectangleItem2.TopLeftY);
						Point val6 = new Point(tagRectangleItem2.TopLeftX + tagRectangleItem2.Width, tagRectangleItem2.TopLeftY - tagRectangleItem2.Height);
						Point val7 = new Point(tagRectangleItem2.TopLeftX, tagRectangleItem2.TopLeftY - tagRectangleItem2.Height);
						array = new Point[4] { val4, val5, val6, val7 };
						foreach (Point val8 in array)
						{
							double num6 = val8.XQcLD3cUCLf(val);
							if (!(num6 >= double_6))
							{
								double_6 = num6;
								vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR = val8;
								vpeoRcPDNTMKbQAA6jm7_.iqFPDTXT0fv = "Endpoint (Góc Khung)";
							}
						}
						Point[][] array2 = new Point[4][]
						{
							new Point[2] { val4, val5 },
							new Point[2] { val5, val6 },
							new Point[2] { val6, val7 },
							new Point[2] { val7, val4 }
						};
						Point[][] array3 = array2;
						foreach (Point[] array4 in array3)
						{
							Point val9 = new Point((array4[0].X + array4[1].X) / 2.0, (array4[0].Y + array4[1].Y) / 2.0);
							double num7 = val9.XQcLD3cUCLf(val);
							if (!(num7 >= double_6))
							{
								double_6 = num7;
								vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR = val9;
								vpeoRcPDNTMKbQAA6jm7_.iqFPDTXT0fv = "Midpoint (Giữa Cạnh)";
							}
						}
						array3 = array2;
						foreach (Point[] array5 in array3)
						{
							ghULDB03sB1(array5[0], array5[1], val, num3, "Nearest (Trên Cạnh)", ref vpeoRcPDNTMKbQAA6jm7_, ref double_6);
						}
						continue;
					}
					Point val10 = new Point(tagCircleItem.CenterX, tagCircleItem.CenterY);
					double num8 = val10.XQcLD3cUCLf(val);
					if (num8 < double_6)
					{
						double_6 = num8;
						vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR = val10;
						vpeoRcPDNTMKbQAA6jm7_.iqFPDTXT0fv = "Center (Tâm Tròn)";
					}
					array = new Point[4]
					{
						new Point(tagCircleItem.CenterX + tagCircleItem.Radius, tagCircleItem.CenterY),
						new Point(tagCircleItem.CenterX - tagCircleItem.Radius, tagCircleItem.CenterY),
						new Point(tagCircleItem.CenterX, tagCircleItem.CenterY + tagCircleItem.Radius),
						new Point(tagCircleItem.CenterX, tagCircleItem.CenterY - tagCircleItem.Radius)
					};
					foreach (Point val11 in array)
					{
						double num9 = val11.XQcLD3cUCLf(val);
						if (!(num9 >= double_6))
						{
							double_6 = num9;
							vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR = val11;
							vpeoRcPDNTMKbQAA6jm7_.iqFPDTXT0fv = "Quadrant (Điểm Phần Tư)";
						}
					}
					if (tagCircleItem.Radius > 1E-06 && num8 > 1E-06)
					{
						double num10 = Math.Abs(num8 - tagCircleItem.Radius);
						if (num10 + num3 * 0.35 < double_6)
						{
							double_6 = num10;
							double num11 = tagCircleItem.Radius / num8;
							vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR = new Point(tagCircleItem.CenterX + (val.X - tagCircleItem.CenterX) * num11, tagCircleItem.CenterY + (val.Y - tagCircleItem.CenterY) * num11);
							vpeoRcPDNTMKbQAA6jm7_.iqFPDTXT0fv = "Nearest (Trên Đường Tròn)";
						}
					}
				}
				else
				{
					double num12 = tagLineItem2.StartPoint.XQcLD3cUCLf(val);
					if (num12 < double_6)
					{
						double_6 = num12;
						vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR = tagLineItem2.StartPoint;
						vpeoRcPDNTMKbQAA6jm7_.iqFPDTXT0fv = "Endpoint (Điểm Đầu)";
					}
					double num13 = tagLineItem2.EndPoint.XQcLD3cUCLf(val);
					if (num13 < double_6)
					{
						double_6 = num13;
						vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR = tagLineItem2.EndPoint;
						vpeoRcPDNTMKbQAA6jm7_.iqFPDTXT0fv = "Endpoint (Điểm Cuối)";
					}
					Point val12 = tagLineItem2.StartPoint;
					double x = val12.X;
					val12 = tagLineItem2.EndPoint;
					double num14 = (x + val12.X) / 2.0;
					val12 = tagLineItem2.StartPoint;
					double y = val12.Y;
					val12 = tagLineItem2.EndPoint;
					Point val13 = new Point(num14, (y + val12.Y) / 2.0);
					double num15 = val13.XQcLD3cUCLf(val);
					if (!(num15 >= double_6))
					{
						double_6 = num15;
						vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR = val13;
						vpeoRcPDNTMKbQAA6jm7_.iqFPDTXT0fv = "Midpoint (Trung Điểm)";
					}
					ghULDB03sB1(tagLineItem2.StartPoint, tagLineItem2.EndPoint, val, num3, "Nearest (Trên Đường)", ref vpeoRcPDNTMKbQAA6jm7_, ref double_6);
				}
			}
		}
		if (UEiLbLm7lV8)
		{
			TagDesignerViewModel srNLDzO39Ut = SrNLDzO39Ut;
			if (srNLDzO39Ut != null && srNLDzO39Ut.ActiveTool == TagDesignerToolMode.DrawLine)
			{
				double num16 = Math.Abs(vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR.X - oFOLbCDe1sO.X);
				double num17 = Math.Abs(vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR.Y - oFOLbCDe1sO.Y);
				if (num16 >= num3)
				{
					if (num17 < num3)
					{
						vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR = new Point(vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR.X, oFOLbCDe1sO.Y);
						vpeoRcPDNTMKbQAA6jm7_.iqFPDTXT0fv = "Ortho (Nằm Ngang 0°)";
					}
				}
				else
				{
					vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR = new Point(oFOLbCDe1sO.X, vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR.Y);
					vpeoRcPDNTMKbQAA6jm7_.iqFPDTXT0fv = "Ortho (Thẳng Đứng 90°)";
				}
			}
		}
		vpeoRcPDNTMKbQAA6jm7_.YEqPD38i0KQ = new Point(double_4 + vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR.X * bqeLbVMUF5T, double_5 - vpeoRcPDNTMKbQAA6jm7_.DOhPDcEtsjR.Y * bqeLbVMUF5T);
		return vpeoRcPDNTMKbQAA6jm7_;
	}

	private static void ghULDB03sB1(Point point_6, Point point_7, Point point_8, double double_4, string string_0, ref VPeoRcPDNTMKbQAA6jm7 vpeoRcPDNTMKbQAA6jm7_1, ref double double_5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Point val = Cd4LDG9UD6E(point_8, point_6, point_7);
		double num = val.XQcLD3cUCLf(point_8);
		if (num + double_4 * 0.35 < double_5)
		{
			double_5 = num;
			vpeoRcPDNTMKbQAA6jm7_1.DOhPDcEtsjR = val;
			vpeoRcPDNTMKbQAA6jm7_1.iqFPDTXT0fv = string_0;
		}
	}

	private static Point Cd4LDG9UD6E(Point point_6, Point point_7, Point point_8)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		double num = (point_8.X - point_7.X) * (point_8.X - point_7.X) + (point_8.Y - point_7.Y) * (point_8.Y - point_7.Y);
		if (num >= 1E-12)
		{
			double num2 = ((point_6.X - point_7.X) * (point_8.X - point_7.X) + (point_6.Y - point_7.Y) * (point_8.Y - point_7.Y)) / num;
			if (num2 >= 0.0)
			{
				if (num2 <= 1.0)
				{
					return new Point(point_7.X + num2 * (point_8.X - point_7.X), point_7.Y + num2 * (point_8.Y - point_7.Y));
				}
				return point_8;
			}
			return point_7;
		}
		return point_7;
	}

	private void U81LDhdFHQh()
	{
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		((System.Windows.Controls.Panel)DesignerCanvas).Children.Clear();
		YRxLbZ6foLJ.Clear();
		double num = ((((FrameworkElement)DesignerCanvas).ActualWidth <= 0.0) ? 700.0 : ((FrameworkElement)DesignerCanvas).ActualWidth);
		double num2 = ((((FrameworkElement)DesignerCanvas).ActualHeight <= 0.0) ? 500.0 : ((FrameworkElement)DesignerCanvas).ActualHeight);
		double num3 = num / 2.0 + ungLbnhXqAC;
		double num4 = num2 / 2.0 + zdRLbsZb5AC;
		JyHLD69KMcD(num, num2, num3, num4);
		System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
		{
			X1 = 0.0,
			Y1 = num4,
			X2 = num,
			Y2 = num4,
			Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229)),
			StrokeDashArray = new DoubleCollection { 6.0, 3.0 },
			StrokeThickness = 1.5
		};
		System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
		{
			X1 = num3,
			Y1 = 0.0,
			X2 = num3,
			Y2 = num2,
			Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229)),
			StrokeDashArray = new DoubleCollection { 6.0, 3.0 },
			StrokeThickness = 1.5
		};
		System.Windows.Shapes.Ellipse element3 = new System.Windows.Shapes.Ellipse
		{
			Width = 8.0,
			Height = 8.0,
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229))
		};
		Canvas.SetLeft(element3, num3 - 4.0);
		Canvas.SetTop(element3, num4 - 4.0);
		((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element);
		((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element2);
		((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element3);
		if (SrNLDzO39Ut?.LayoutModel != null)
		{
			foreach (TagGeometryItem geometryItem in SrNLDzO39Ut.LayoutModel.GeometryItems)
			{
				if (geometryItem is TagLabelItem tagLabelItem2)
				{
					double val = tagLabelItem2.FontSizeMm * bqeLbVMUF5T;
					TextBlock textBlock = new TextBlock
					{
						Text = tagLabelItem2.SampleText,
						Foreground = (geometryItem.IsSelected ? Brushes.Yellow : Brushes.Cyan),
						FontSize = Math.Max(12.0, val),
						FontWeight = ((!tagLabelItem2.IsBold) ? FontWeights.Normal : FontWeights.Bold),
						FontStyle = (tagLabelItem2.IsItalic ? FontStyles.Italic : FontStyles.Normal),
						TextDecorations = ((!tagLabelItem2.IsUnderline) ? null : TextDecorations.Underline),
						Cursor = Cursors.Hand
					};
					if (!string.IsNullOrWhiteSpace(tagLabelItem2.FontName))
					{
						try
						{
							textBlock.FontFamily = new FontFamily(tagLabelItem2.FontName);
						}
						catch
						{
						}
					}
					textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
					Size desiredSize = textBlock.DesiredSize;
					double width = desiredSize.Width;
					desiredSize = textBlock.DesiredSize;
					double height = desiredSize.Height;
					double num5 = num3 + tagLabelItem2.PositionX * bqeLbVMUF5T - width / 2.0;
					double num6 = num4 - tagLabelItem2.PositionY * bqeLbVMUF5T - height / 2.0;
					Canvas.SetLeft(textBlock, num5);
					Canvas.SetTop(textBlock, num6);
					((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(textBlock);
					YRxLbZ6foLJ[geometryItem.Id] = new Rect(num5, num6, Math.Max(width, 8.0), Math.Max(height, 8.0));
					if (geometryItem.IsSelected)
					{
						System.Windows.Shapes.Rectangle element4 = new System.Windows.Shapes.Rectangle
						{
							Width = width + 6.0,
							Height = height + 6.0,
							Stroke = Brushes.Yellow,
							StrokeDashArray = new DoubleCollection { 3.0, 2.0 },
							StrokeThickness = 1.0
						};
						Canvas.SetLeft(element4, num5 - 3.0);
						Canvas.SetTop(element4, num6 - 3.0);
						((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element4);
					}
				}
				else if (!(geometryItem is TagLineItem tagLineItem2))
				{
					if (!(geometryItem is TagRectangleItem tagRectangleItem2))
					{
						if (geometryItem is TagCircleItem tagCircleItem)
						{
							System.Windows.Shapes.Ellipse ellipse = new System.Windows.Shapes.Ellipse
							{
								Width = tagCircleItem.Radius * 2.0 * bqeLbVMUF5T,
								Height = tagCircleItem.Radius * 2.0 * bqeLbVMUF5T,
								Stroke = (geometryItem.IsSelected ? Brushes.Yellow : Brushes.Magenta),
								StrokeThickness = Math.Max(1.5, tagCircleItem.LineWeight * (bqeLbVMUF5T / 10.0)),
								Cursor = Cursors.Hand
							};
							double num7 = num3 + (tagCircleItem.CenterX - tagCircleItem.Radius) * bqeLbVMUF5T;
							double num8 = num4 - (tagCircleItem.CenterY + tagCircleItem.Radius) * bqeLbVMUF5T;
							Canvas.SetLeft(ellipse, num7);
							Canvas.SetTop(ellipse, num8);
							((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(ellipse);
							YRxLbZ6foLJ[geometryItem.Id] = new Rect(num7, num8, ellipse.Width, ellipse.Height);
						}
					}
					else
					{
						System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle
						{
							Width = tagRectangleItem2.Width * bqeLbVMUF5T,
							Height = tagRectangleItem2.Height * bqeLbVMUF5T,
							Stroke = ((!geometryItem.IsSelected) ? Brushes.Lime : Brushes.Yellow),
							StrokeThickness = Math.Max(1.5, tagRectangleItem2.LineWeight * (bqeLbVMUF5T / 10.0)),
							Cursor = Cursors.Hand
						};
						double num9 = num3 + tagRectangleItem2.TopLeftX * bqeLbVMUF5T;
						double num10 = num4 - tagRectangleItem2.TopLeftY * bqeLbVMUF5T;
						Canvas.SetLeft(rectangle, num9);
						Canvas.SetTop(rectangle, num10);
						((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(rectangle);
						YRxLbZ6foLJ[geometryItem.Id] = new Rect(num9, num10, rectangle.Width, rectangle.Height);
					}
				}
				else
				{
					System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
					Point val2 = tagLineItem2.StartPoint;
					line.X1 = num3 + val2.X * bqeLbVMUF5T;
					val2 = tagLineItem2.StartPoint;
					line.Y1 = num4 - val2.Y * bqeLbVMUF5T;
					val2 = tagLineItem2.EndPoint;
					line.X2 = num3 + val2.X * bqeLbVMUF5T;
					val2 = tagLineItem2.EndPoint;
					line.Y2 = num4 - val2.Y * bqeLbVMUF5T;
					line.Stroke = (geometryItem.IsSelected ? Brushes.Yellow : Brushes.Lime);
					line.StrokeThickness = Math.Max(1.5, tagLineItem2.LineWeight * (bqeLbVMUF5T / 10.0));
					line.Cursor = Cursors.Hand;
					System.Windows.Shapes.Line line2 = line;
					((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(line2);
					YRxLbZ6foLJ[geometryItem.Id] = new Rect(new Point(line2.X1, line2.Y1), new Point(line2.X2, line2.Y2));
				}
			}
		}
		if (Y6DLbchgWSv)
		{
			double length = Math.Min(QgkLbTa4WER.X, wtILb321kvJ.X);
			double length2 = Math.Min(QgkLbTa4WER.Y, wtILb321kvJ.Y);
			double width2 = Math.Abs(wtILb321kvJ.X - QgkLbTa4WER.X);
			double height2 = Math.Abs(wtILb321kvJ.Y - QgkLbTa4WER.Y);
			bool flag = wtILb321kvJ.X < QgkLbTa4WER.X;
			System.Windows.Shapes.Rectangle element5 = new System.Windows.Shapes.Rectangle
			{
				Width = width2,
				Height = height2,
				Stroke = ((!flag) ? Brushes.DodgerBlue : Brushes.LimeGreen),
				StrokeDashArray = (flag ? new DoubleCollection { 3.0, 2.0 } : null),
				StrokeThickness = 1.2,
				Fill = (flag ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(51, 50, 205, 50)) : new SolidColorBrush(System.Windows.Media.Color.FromArgb(51, 30, 144, byte.MaxValue)))
			};
			Canvas.SetLeft(element5, length);
			Canvas.SetTop(element5, length2);
			((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element5);
		}
		if (UEiLbLm7lV8 && SrNLDzO39Ut != null)
		{
			r2cLDw624sL(num3, num4);
		}
		else if (SrNLDzO39Ut != null && SrNLDzO39Ut.ActiveTool == TagDesignerToolMode.DrawCircle && e9vLbiugWaL.iqFPDTXT0fv != null)
		{
			double num11 = ((!(kEGLbMEp2iB <= 0.25)) ? kEGLbMEp2iB : 5.0);
			System.Windows.Shapes.Ellipse element6 = new System.Windows.Shapes.Ellipse
			{
				Width = num11 * 2.0 * bqeLbVMUF5T,
				Height = num11 * 2.0 * bqeLbVMUF5T,
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(153, byte.MaxValue, 0, byte.MaxValue)),
				StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
				StrokeThickness = 1.5
			};
			Canvas.SetLeft(element6, e9vLbiugWaL.YEqPD38i0KQ.X - num11 * bqeLbVMUF5T);
			Canvas.SetTop(element6, e9vLbiugWaL.YEqPD38i0KQ.Y - num11 * bqeLbVMUF5T);
			((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element6);
		}
		wMALDQVfkMc(e9vLbiugWaL);
		if (TxtZoomHud != null)
		{
			TxtZoomHud.Text = $"Tỉ Lệ: {Math.Round(bqeLbVMUF5T * 4.0)}% ({bqeLbVMUF5T:F1} px/mm)";
		}
	}

	private void r2cLDw624sL(double double_4, double double_5)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Point val = new Point(double_4 + oFOLbCDe1sO.X * bqeLbVMUF5T, double_5 - oFOLbCDe1sO.Y * bqeLbVMUF5T);
		Point yEqPD38i0KQ = e9vLbiugWaL.YEqPD38i0KQ;
		if (SrNLDzO39Ut.ActiveTool != TagDesignerToolMode.DrawLine)
		{
			if (SrNLDzO39Ut.ActiveTool != TagDesignerToolMode.DrawRectangle)
			{
				if (SrNLDzO39Ut.ActiveTool == TagDesignerToolMode.DrawCircle)
				{
					double num = oFOLbCDe1sO.XQcLD3cUCLf(e9vLbiugWaL.DOhPDcEtsjR);
					System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
					{
						Width = num * 2.0 * bqeLbVMUF5T,
						Height = num * 2.0 * bqeLbVMUF5T,
						Stroke = Brushes.Magenta,
						StrokeDashArray = new DoubleCollection { 4.0, 2.0 },
						StrokeThickness = 2.0
					};
					Canvas.SetLeft(element, double_4 + (oFOLbCDe1sO.X - num) * bqeLbVMUF5T);
					Canvas.SetTop(element, double_5 - (oFOLbCDe1sO.Y + num) * bqeLbVMUF5T);
					((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element);
					System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
					{
						X1 = val.X,
						Y1 = val.Y,
						X2 = yEqPD38i0KQ.X,
						Y2 = yEqPD38i0KQ.Y,
						Stroke = Brushes.Magenta,
						StrokeDashArray = new DoubleCollection { 2.0, 2.0 },
						StrokeThickness = 1.2
					};
					((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element2);
					System.Windows.Shapes.Ellipse element3 = new System.Windows.Shapes.Ellipse
					{
						Width = 8.0,
						Height = 8.0,
						Fill = Brushes.Magenta
					};
					Canvas.SetLeft(element3, val.X - 4.0);
					Canvas.SetTop(element3, val.Y - 4.0);
					((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element3);
					TextBlock element4 = new TextBlock
					{
						Text = $"\ud83c\udfaf Bán kính R: {num:F1} mm",
						Foreground = Brushes.Magenta,
						Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(238, 30, 30, 32)),
						Padding = new Thickness(4.0, 2.0, 4.0, 2.0),
						FontSize = 11.0,
						FontWeight = FontWeights.Bold
					};
					Canvas.SetLeft(element4, (val.X + yEqPD38i0KQ.X) / 2.0 + 10.0);
					Canvas.SetTop(element4, (val.Y + yEqPD38i0KQ.Y) / 2.0 - 15.0);
					((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element4);
				}
			}
			else
			{
				double num2 = Math.Abs(e9vLbiugWaL.DOhPDcEtsjR.X - oFOLbCDe1sO.X);
				double num3 = Math.Abs(e9vLbiugWaL.DOhPDcEtsjR.Y - oFOLbCDe1sO.Y);
				double num4 = Math.Min(oFOLbCDe1sO.X, e9vLbiugWaL.DOhPDcEtsjR.X);
				double num5 = Math.Max(oFOLbCDe1sO.Y, e9vLbiugWaL.DOhPDcEtsjR.Y);
				System.Windows.Shapes.Rectangle element5 = new System.Windows.Shapes.Rectangle
				{
					Width = num2 * bqeLbVMUF5T,
					Height = num3 * bqeLbVMUF5T,
					Stroke = Brushes.Lime,
					StrokeDashArray = new DoubleCollection { 4.0, 2.0 },
					StrokeThickness = 2.0
				};
				Canvas.SetLeft(element5, double_4 + num4 * bqeLbVMUF5T);
				Canvas.SetTop(element5, double_5 - num5 * bqeLbVMUF5T);
				((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element5);
			}
		}
		else
		{
			System.Windows.Shapes.Line element6 = new System.Windows.Shapes.Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = yEqPD38i0KQ.X,
				Y2 = yEqPD38i0KQ.Y,
				Stroke = Brushes.Yellow,
				StrokeDashArray = new DoubleCollection { 4.0, 2.0 },
				StrokeThickness = 2.0
			};
			((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element6);
			double value = oFOLbCDe1sO.XQcLD3cUCLf(e9vLbiugWaL.DOhPDcEtsjR);
			TextBlock element7 = new TextBlock
			{
				Text = $"L: {value:F1} mm",
				Foreground = Brushes.Yellow,
				Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(238, 30, 30, 32)),
				Padding = new Thickness(4.0, 2.0, 4.0, 2.0),
				FontSize = 11.0,
				FontWeight = FontWeights.Bold
			};
			Canvas.SetLeft(element7, (val.X + yEqPD38i0KQ.X) / 2.0 + 10.0);
			Canvas.SetTop(element7, (val.Y + yEqPD38i0KQ.Y) / 2.0 - 15.0);
			((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element7);
		}
	}

	private void wMALDQVfkMc(VPeoRcPDNTMKbQAA6jm7 vpeoRcPDNTMKbQAA6jm7_1)
	{
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		if (vpeoRcPDNTMKbQAA6jm7_1.iqFPDTXT0fv == null || vpeoRcPDNTMKbQAA6jm7_1.iqFPDTXT0fv.StartsWith("Grid"))
		{
			return;
		}
		if (!vpeoRcPDNTMKbQAA6jm7_1.iqFPDTXT0fv.StartsWith("Endpoint"))
		{
			if (!vpeoRcPDNTMKbQAA6jm7_1.iqFPDTXT0fv.StartsWith("Midpoint"))
			{
				if (!vpeoRcPDNTMKbQAA6jm7_1.iqFPDTXT0fv.StartsWith("Quadrant"))
				{
					if (!vpeoRcPDNTMKbQAA6jm7_1.iqFPDTXT0fv.StartsWith("Nearest"))
					{
						if (vpeoRcPDNTMKbQAA6jm7_1.iqFPDTXT0fv.StartsWith("Center") || vpeoRcPDNTMKbQAA6jm7_1.iqFPDTXT0fv.StartsWith("Node"))
						{
							System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
							{
								Width = 12.0,
								Height = 12.0,
								Stroke = Brushes.Lime,
								StrokeThickness = 2.0
							};
							Canvas.SetLeft(element, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X - 6.0);
							Canvas.SetTop(element, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y - 6.0);
							((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element);
						}
						else if (vpeoRcPDNTMKbQAA6jm7_1.iqFPDTXT0fv.StartsWith("Origin"))
						{
							System.Windows.Shapes.Ellipse element2 = new System.Windows.Shapes.Ellipse
							{
								Width = 14.0,
								Height = 14.0,
								Stroke = Brushes.Cyan,
								StrokeThickness = 2.0
							};
							Canvas.SetLeft(element2, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X - 7.0);
							Canvas.SetTop(element2, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y - 7.0);
							((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element2);
							System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
							{
								X1 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X - 10.0,
								Y1 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y,
								X2 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X + 10.0,
								Y2 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y,
								Stroke = Brushes.Cyan,
								StrokeThickness = 1.5
							};
							System.Windows.Shapes.Line element4 = new System.Windows.Shapes.Line
							{
								X1 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X,
								Y1 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y - 10.0,
								X2 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X,
								Y2 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y + 10.0,
								Stroke = Brushes.Cyan,
								StrokeThickness = 1.5
							};
							((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element3);
							((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element4);
						}
					}
					else
					{
						System.Windows.Shapes.Line element5 = new System.Windows.Shapes.Line
						{
							X1 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X - 6.0,
							Y1 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y - 6.0,
							X2 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X + 6.0,
							Y2 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y + 6.0,
							Stroke = Brushes.Lime,
							StrokeThickness = 2.0
						};
						System.Windows.Shapes.Line element6 = new System.Windows.Shapes.Line
						{
							X1 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X - 6.0,
							Y1 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y + 6.0,
							X2 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X + 6.0,
							Y2 = vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y - 6.0,
							Stroke = Brushes.Lime,
							StrokeThickness = 2.0
						};
						((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element5);
						((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element6);
					}
				}
				else
				{
					Polygon element7 = new Polygon
					{
						Points = new PointCollection
						{
							new Point(vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y - 7.0),
							new Point(vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X + 7.0, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y),
							new Point(vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y + 7.0),
							new Point(vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X - 7.0, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y)
						},
						Stroke = Brushes.Lime,
						StrokeThickness = 2.0
					};
					((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element7);
				}
			}
			else
			{
				Polygon element8 = new Polygon
				{
					Points = new PointCollection
					{
						new Point(vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y - 6.0),
						new Point(vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X - 6.0, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y + 5.0),
						new Point(vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X + 6.0, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y + 5.0)
					},
					Stroke = Brushes.Lime,
					StrokeThickness = 2.0
				};
				((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element8);
			}
		}
		else
		{
			System.Windows.Shapes.Rectangle element9 = new System.Windows.Shapes.Rectangle
			{
				Width = 10.0,
				Height = 10.0,
				Stroke = Brushes.Lime,
				StrokeThickness = 2.0
			};
			Canvas.SetLeft(element9, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X - 5.0);
			Canvas.SetTop(element9, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y - 5.0);
			((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element9);
		}
		TextBlock element10 = new TextBlock
		{
			Text = "\ud83d\udccc " + vpeoRcPDNTMKbQAA6jm7_1.iqFPDTXT0fv,
			Foreground = Brushes.Lime,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(238, 30, 30, 32)),
			Padding = new Thickness(4.0, 2.0, 4.0, 2.0),
			FontSize = 11.0,
			FontWeight = FontWeights.Bold
		};
		Canvas.SetLeft(element10, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.X + 12.0);
		Canvas.SetTop(element10, vpeoRcPDNTMKbQAA6jm7_1.YEqPD38i0KQ.Y - 10.0);
		((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element10);
	}

	private void JyHLD69KMcD(double double_4, double double_5, double double_6, double double_7)
	{
		double num = bqeLbVMUF5T;
		if (!(num >= 4.0))
		{
			num = bqeLbVMUF5T * 5.0;
		}
		for (double num2 = double_6 % (num * 5.0); num2 < double_4; num2 += num * 5.0)
		{
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = num2,
				Y1 = 0.0,
				X2 = num2,
				Y2 = double_5,
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(40, 40, 48)),
				StrokeThickness = 0.8
			};
			((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element);
		}
		for (double num3 = double_7 % (num * 5.0); num3 < double_5; num3 += num * 5.0)
		{
			System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
			{
				X1 = 0.0,
				Y1 = num3,
				X2 = double_4,
				Y2 = num3,
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(40, 40, 48)),
				StrokeThickness = 0.8
			};
			((System.Windows.Controls.Panel)DesignerCanvas).Children.Add(element2);
		}
	}

	private void st9LDrbNQA3(object sender, MouseButtonEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)DesignerCanvas);
		if (e.MiddleButton != MouseButtonState.Pressed)
		{
			if (e.LeftButton != MouseButtonState.Pressed || SrNLDzO39Ut == null)
			{
				return;
			}
			double double_ = ((FrameworkElement)DesignerCanvas).ActualWidth / 2.0 + ungLbnhXqAC;
			double double_2 = ((FrameworkElement)DesignerCanvas).ActualHeight / 2.0 + zdRLbsZb5AC;
			e9vLbiugWaL = HwtLDvP4ko0(position, double_, double_2);
			if (SrNLDzO39Ut.ActiveTool != TagDesignerToolMode.AddLabel)
			{
				if (!X1ULDXSKX4y(SrNLDzO39Ut.ActiveTool))
				{
					if (SrNLDzO39Ut.ActiveTool != TagDesignerToolMode.Select)
					{
						return;
					}
					TagGeometryItem tagGeometryItem = RyGLD10sOUY(position, double_, double_2);
					bool flag = (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2;
					if (tagGeometryItem != null)
					{
						if (!flag)
						{
							if (!tagGeometryItem.IsSelected)
							{
								foreach (TagGeometryItem geometryItem in SrNLDzO39Ut.LayoutModel.GeometryItems)
								{
									geometryItem.IsSelected = false;
								}
								tagGeometryItem.IsSelected = true;
								SrNLDzO39Ut.SelectedItem = tagGeometryItem;
							}
							else
							{
								SrNLDzO39Ut.SelectedItem = tagGeometryItem;
							}
						}
						else
						{
							tagGeometryItem.IsSelected = !tagGeometryItem.IsSelected;
							SrNLDzO39Ut.SelectedItem = (tagGeometryItem.IsSelected ? tagGeometryItem : NQZLDIZRdOw().FirstOrDefault());
						}
						IsRLDW8gxjT(position);
					}
					else
					{
						if (!flag)
						{
							foreach (TagGeometryItem geometryItem2 in SrNLDzO39Ut.LayoutModel.GeometryItems)
							{
								geometryItem2.IsSelected = false;
							}
							SrNLDzO39Ut.SelectedItem = null;
						}
						Y6DLbchgWSv = true;
						QgkLbTa4WER = position;
						wtILb321kvJ = position;
						((UIElement)DesignerCanvas).CaptureMouse();
					}
					U81LDhdFHQh();
				}
				else if (!UEiLbLm7lV8 || SrNLDzO39Ut.ActiveTool == TagDesignerToolMode.DrawCircle)
				{
					oFOLbCDe1sO = e9vLbiugWaL.DOhPDcEtsjR;
					UEiLbLm7lV8 = true;
					jEYLbecBncJ = true;
					ALQLblObULd = position;
					((UIElement)DesignerCanvas).CaptureMouse();
					SrNLDzO39Ut.StatusMessage = ((SrNLDzO39Ut.ActiveTool != TagDesignerToolMode.DrawCircle) ? $"Đã chốt điểm đầu ({oFOLbCDe1sO.X:0.#}, {oFOLbCDe1sO.Y:0.#}) — kéo hoặc click điểm thứ 2. ESC để hủy." : $"Tâm ({oFOLbCDe1sO.X:0.#}, {oFOLbCDe1sO.Y:0.#}) — thả chuột để đặt đường tròn, hoặc kéo để chỉnh bán kính.");
					U81LDhdFHQh();
				}
				else
				{
					Vk5LD04G8Vc(e9vLbiugWaL.DOhPDcEtsjR);
				}
			}
			else
			{
				TagLabelItem tagLabelItem2 = new TagLabelItem
				{
					PositionX = e9vLbiugWaL.DOhPDcEtsjR.X,
					PositionY = e9vLbiugWaL.DOhPDcEtsjR.Y,
					SampleText = "[Mark]",
					FontSizeMm = 2.0
				};
				SrNLDzO39Ut.LayoutModel.GeometryItems.Add(tagLabelItem2);
				SrNLDzO39Ut.SelectedItem = tagLabelItem2;
				SrNLDzO39Ut.ActiveTool = TagDesignerToolMode.Select;
				U81LDhdFHQh();
			}
		}
		else
		{
			o3SLbHSVUOE = true;
			U1KLbUbhHQx = position;
			((UIElement)DesignerCanvas).CaptureMouse();
		}
	}

	private static bool X1ULDXSKX4y(TagDesignerToolMode tagDesignerToolMode_0)
	{
		if (tagDesignerToolMode_0 == TagDesignerToolMode.DrawLine || tagDesignerToolMode_0 == TagDesignerToolMode.DrawRectangle)
		{
			return true;
		}
		return tagDesignerToolMode_0 == TagDesignerToolMode.DrawCircle;
	}

	private bool Vk5LD04G8Vc(Point point_6)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		TagGeometryItem tagGeometryItem = null;
		if (SrNLDzO39Ut.ActiveTool != TagDesignerToolMode.DrawLine)
		{
			if (SrNLDzO39Ut.ActiveTool != TagDesignerToolMode.DrawRectangle)
			{
				if (SrNLDzO39Ut.ActiveTool == TagDesignerToolMode.DrawCircle)
				{
					double num = Math.Round(oFOLbCDe1sO.XQcLD3cUCLf(point_6) * 4.0) / 4.0;
					if (num < 0.25)
					{
						return false;
					}
					kEGLbMEp2iB = num;
					tagGeometryItem = new TagCircleItem
					{
						CenterX = oFOLbCDe1sO.X,
						CenterY = oFOLbCDe1sO.Y,
						Radius = num
					};
				}
			}
			else
			{
				double num2 = Math.Abs(point_6.X - oFOLbCDe1sO.X);
				double num3 = Math.Abs(point_6.Y - oFOLbCDe1sO.Y);
				if (!(num2 >= 0.25) || !(num3 >= 0.25))
				{
					return false;
				}
				tagGeometryItem = new TagRectangleItem
				{
					TopLeftX = Math.Min(oFOLbCDe1sO.X, point_6.X),
					TopLeftY = Math.Max(oFOLbCDe1sO.Y, point_6.Y),
					Width = num2,
					Height = num3
				};
			}
		}
		else
		{
			if (!(oFOLbCDe1sO.XQcLD3cUCLf(point_6) >= 0.25))
			{
				return false;
			}
			tagGeometryItem = new TagLineItem
			{
				StartPoint = oFOLbCDe1sO,
				EndPoint = point_6
			};
		}
		if (tagGeometryItem != null)
		{
			QmqLDf1kMG1(tagGeometryItem);
			return true;
		}
		return false;
	}

	private void Gt0LD2lwKr9(Point point_6)
	{
		double num = ((kEGLbMEp2iB <= 0.25) ? 5.0 : kEGLbMEp2iB);
		QmqLDf1kMG1(new TagCircleItem
		{
			CenterX = point_6.X,
			CenterY = point_6.Y,
			Radius = num
		});
		SrNLDzO39Ut.StatusMessage = $"Đã đặt đường tròn R = {num:0.##} mm tại tâm ({point_6.X:0.#}, {point_6.Y:0.#}). Sửa bán kính ở bảng bên phải.";
	}

	private void QmqLDf1kMG1(TagGeometryItem tagGeometryItem_0)
	{
		foreach (TagGeometryItem geometryItem in SrNLDzO39Ut.LayoutModel.GeometryItems)
		{
			geometryItem.IsSelected = false;
		}
		tagGeometryItem_0.IsSelected = true;
		SrNLDzO39Ut.LayoutModel.GeometryItems.Add(tagGeometryItem_0);
		SrNLDzO39Ut.SelectedItem = tagGeometryItem_0;
		UEiLbLm7lV8 = false;
		jEYLbecBncJ = false;
		if (((UIElement)DesignerCanvas).IsMouseCaptured)
		{
			((UIElement)DesignerCanvas).ReleaseMouseCapture();
		}
		SrNLDzO39Ut.ActiveTool = TagDesignerToolMode.Select;
		U81LDhdFHQh();
	}

	private List<TagGeometryItem> NQZLDIZRdOw()
	{
		if (SrNLDzO39Ut?.LayoutModel?.GeometryItems != null)
		{
			return SrNLDzO39Ut.LayoutModel.GeometryItems.Where((TagGeometryItem i) => i.IsSelected).ToList();
		}
		return new List<TagGeometryItem>();
	}

	private static Point[] C8YLDyM9ytK(object object_6)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (object_6 is TagLabelItem tagLabelItem2)
		{
			return new Point[1]
			{
				new Point(tagLabelItem2.PositionX, tagLabelItem2.PositionY)
			};
		}
		if (!(object_6 is TagCircleItem tagCircleItem))
		{
			if (object_6 is TagRectangleItem tagRectangleItem2)
			{
				return new Point[1]
				{
					new Point(tagRectangleItem2.TopLeftX, tagRectangleItem2.TopLeftY)
				};
			}
			if (!(object_6 is TagLineItem tagLineItem2))
			{
				if (!(object_6 is TagArcItem tagArcItem2))
				{
					return new Point[0];
				}
				return new Point[1]
				{
					new Point(tagArcItem2.CenterX, tagArcItem2.CenterY)
				};
			}
			return new Point[2] { tagLineItem2.StartPoint, tagLineItem2.EndPoint };
		}
		return new Point[1]
		{
			new Point(tagCircleItem.CenterX, tagCircleItem.CenterY)
		};
	}

	private static void TV9LDSOPdyv(object object_6, object object_7)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (object_7 == null || ((Array)object_7).Length == 0)
		{
			return;
		}
		if (!(object_6 is TagLabelItem tagLabelItem2))
		{
			if (object_6 is TagCircleItem tagCircleItem)
			{
				tagCircleItem.CenterX = ((Point[])object_7)[0].X;
				tagCircleItem.CenterY = ((Point[])object_7)[0].Y;
			}
			else if (object_6 is TagRectangleItem tagRectangleItem2)
			{
				tagRectangleItem2.TopLeftX = ((Point[])object_7)[0].X;
				tagRectangleItem2.TopLeftY = ((Point[])object_7)[0].Y;
			}
			else if (object_6 is TagArcItem tagArcItem2)
			{
				tagArcItem2.CenterX = ((Point[])object_7)[0].X;
				tagArcItem2.CenterY = ((Point[])object_7)[0].Y;
			}
			else if (object_6 is TagLineItem tagLineItem2 && ((Array)object_7).Length >= 2)
			{
				tagLineItem2.StartPoint = ((Point[])object_7)[0];
				tagLineItem2.EndPoint = ((Point[])object_7)[1];
			}
		}
		else
		{
			tagLabelItem2.PositionX = ((Point[])object_7)[0].X;
			tagLabelItem2.PositionY = ((Point[])object_7)[0].Y;
		}
	}

	private void IsRLDW8gxjT(Point point_6)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		oH2LbjFaiow.Clear();
		gdxLbNoU0iC.Clear();
		foreach (TagGeometryItem item in NQZLDIZRdOw())
		{
			oH2LbjFaiow.Add(item);
			gdxLbNoU0iC[item.Id] = C8YLDyM9ytK(item);
		}
		if (oH2LbjFaiow.Count != 0)
		{
			GmrLb9EBGiw = true;
			cJgLbxEaXiU = false;
			cfNLbmY3m1Q = point_6;
			((UIElement)DesignerCanvas).CaptureMouse();
		}
	}

	private void CTXLD8hDPia(double double_4, double double_5)
	{
		foreach (TagGeometryItem item in oH2LbjFaiow)
		{
			if (gdxLbNoU0iC.TryGetValue(item.Id, out var value))
			{
				Point[] object_ = ((IEnumerable<Point>)value).Select((Func<Point, Point>)((Point p) =>
				{
					//IL_001c: Unknown result type (might be due to invalid IL or missing references)
					return new Point(p.X + double_4, p.Y + double_5);
				})).ToArray();
				TV9LDSOPdyv(item, object_);
			}
		}
	}

	private void X2ELD5YwFoE()
	{
		foreach (TagGeometryItem item in (!cJgLbxEaXiU) ? new List<TagGeometryItem>() : oH2LbjFaiow)
		{
			Point[] object_ = ((IEnumerable<Point>)C8YLDyM9ytK(item)).Select((Func<Point, Point>)((Point p) =>
			{
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				return new Point(Math.Round(p.X * 2.0) / 2.0, Math.Round(p.Y * 2.0) / 2.0);
			})).ToArray();
			TV9LDSOPdyv(item, object_);
		}
		oH2LbjFaiow.Clear();
		gdxLbNoU0iC.Clear();
		GmrLb9EBGiw = false;
		cJgLbxEaXiU = false;
		if (((UIElement)DesignerCanvas).IsMouseCaptured)
		{
			((UIElement)DesignerCanvas).ReleaseMouseCapture();
		}
	}

	private void NBYLDuUQTQe()
	{
		foreach (TagGeometryItem item in oH2LbjFaiow)
		{
			if (gdxLbNoU0iC.TryGetValue(item.Id, out var value))
			{
				TV9LDSOPdyv(item, value);
			}
		}
		oH2LbjFaiow.Clear();
		gdxLbNoU0iC.Clear();
		GmrLb9EBGiw = false;
		cJgLbxEaXiU = false;
	}

	private TagGeometryItem RyGLD10sOUY(Point point_6, double double_4, double double_5)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (SrNLDzO39Ut?.LayoutModel != null)
		{
			List<TagGeometryItem> geometryItems = SrNLDzO39Ut.LayoutModel.GeometryItems;
			for (int num = geometryItems.Count - 1; num >= 0; num--)
			{
				if (TI5LD7KcoDw(geometryItems[num], point_6, double_4, double_5))
				{
					return geometryItems[num];
				}
			}
			for (int num2 = geometryItems.Count - 1; num2 >= 0; num2--)
			{
				if (YRxLbZ6foLJ.TryGetValue(geometryItems[num2].Id, out var value))
				{
					Rect val = value;
					val.Inflate(5.0, 5.0);
					if (val.Contains(point_6))
					{
						return geometryItems[num2];
					}
				}
			}
			return null;
		}
		return null;
	}

	private bool TI5LD7KcoDw(TagGeometryItem tagGeometryItem_0, Point point_6, double double_4, double double_5)
	{
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (!(tagGeometryItem_0 is TagLabelItem))
		{
			if (!(tagGeometryItem_0 is TagCircleItem tagCircleItem))
			{
				if (tagGeometryItem_0 is TagArcItem tagArcItem2)
				{
					Point point_7 = new Point(double_4 + tagArcItem2.CenterX * bqeLbVMUF5T, double_5 - tagArcItem2.CenterY * bqeLbVMUF5T);
					double num = tagArcItem2.Radius * bqeLbVMUF5T;
					return Math.Abs(point_6.XQcLD3cUCLf(point_7) - num) < 10.0;
				}
				if (!(tagGeometryItem_0 is TagRectangleItem tagRectangleItem2))
				{
					if (tagGeometryItem_0 is TagLineItem tagLineItem2)
					{
						Point val = tagLineItem2.StartPoint;
						double num2 = double_4 + val.X * bqeLbVMUF5T;
						val = tagLineItem2.StartPoint;
						Point point_8 = new Point(num2, double_5 - val.Y * bqeLbVMUF5T);
						val = tagLineItem2.EndPoint;
						double num3 = double_4 + val.X * bqeLbVMUF5T;
						val = tagLineItem2.EndPoint;
						Point point_9 = new Point(num3, double_5 - val.Y * bqeLbVMUF5T);
						return l0OLDOLoxb2(point_6, point_8, point_9) < 10.0;
					}
					return false;
				}
				double num4 = double_4 + tagRectangleItem2.TopLeftX * bqeLbVMUF5T;
				double num5 = double_5 - tagRectangleItem2.TopLeftY * bqeLbVMUF5T;
				Rect val2 = new Rect(num4, num5, tagRectangleItem2.Width * bqeLbVMUF5T, tagRectangleItem2.Height * bqeLbVMUF5T);
				Rect val3 = val2;
				val2.Inflate(10.0, 10.0);
				val3.Inflate(-10.0, -10.0);
				if (val2.Contains(point_6))
				{
					if (!(val3.Width <= 0.0) && val3.Height > 0.0)
					{
						return !val3.Contains(point_6);
					}
					return true;
				}
				return false;
			}
			Point point_10 = new Point(double_4 + tagCircleItem.CenterX * bqeLbVMUF5T, double_5 - tagCircleItem.CenterY * bqeLbVMUF5T);
			double num6 = tagCircleItem.Radius * bqeLbVMUF5T;
			return Math.Abs(point_6.XQcLD3cUCLf(point_10) - num6) < 10.0;
		}
		if (YRxLbZ6foLJ.TryGetValue(tagGeometryItem_0.Id, out var value))
		{
			Rect val4 = value;
			val4.Inflate(4.0, 4.0);
			return val4.Contains(point_6);
		}
		return false;
	}

	private static double l0OLDOLoxb2(Point point_6, Point point_7, Point point_8)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		double num = point_7.XQcLD3cUCLf(point_8);
		if (num >= 0.001)
		{
			double num2 = ((point_6.X - point_7.X) * (point_8.X - point_7.X) + (point_6.Y - point_7.Y) * (point_8.Y - point_7.Y)) / (num * num);
			if (num2 >= 0.0)
			{
				if (num2 <= 1.0)
				{
					return PointExtensions.XQcLD3cUCLf(point_1: new Point(point_7.X + num2 * (point_8.X - point_7.X), point_7.Y + num2 * (point_8.Y - point_7.Y)), point_0: point_6);
				}
				return point_6.XQcLD3cUCLf(point_8);
			}
			return point_6.XQcLD3cUCLf(point_7);
		}
		return point_6.XQcLD3cUCLf(point_7);
	}

	private void bvpLDqnQefS(object sender, MouseEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)DesignerCanvas);
		double double_ = ((FrameworkElement)DesignerCanvas).ActualWidth / 2.0 + ungLbnhXqAC;
		double double_2 = ((FrameworkElement)DesignerCanvas).ActualHeight / 2.0 + zdRLbsZb5AC;
		e9vLbiugWaL = HwtLDvP4ko0(position, double_, double_2);
		if (TxtCoordHud != null)
		{
			TxtCoordHud.Text = $"X: {e9vLbiugWaL.DOhPDcEtsjR.X:+0.0;-0.0;0.0} mm | Y: {e9vLbiugWaL.DOhPDcEtsjR.Y:+0.0;-0.0;0.0} mm [{e9vLbiugWaL.iqFPDTXT0fv}]";
		}
		if (o3SLbHSVUOE)
		{
			Vector val = position - U1KLbUbhHQx;
			ungLbnhXqAC += val.X;
			zdRLbsZb5AC += val.Y;
			U1KLbUbhHQx = position;
			U81LDhdFHQh();
		}
		else if (!Y6DLbchgWSv)
		{
			if (!GmrLb9EBGiw || e.LeftButton != MouseButtonState.Pressed)
			{
				U81LDhdFHQh();
				return;
			}
			Vector val2 = position - cfNLbmY3m1Q;
			if (cJgLbxEaXiU || !(Math.Abs(val2.X) < 2.0) || !(Math.Abs(val2.Y) < 2.0))
			{
				cJgLbxEaXiU = true;
				CTXLD8hDPia(val2.X / bqeLbVMUF5T, (0.0 - val2.Y) / bqeLbVMUF5T);
				if (oH2LbjFaiow.Count > 1)
				{
					SrNLDzO39Ut.StatusMessage = $"Đang di chuyển {oH2LbjFaiow.Count} đối tượng...";
				}
				SrNLDzO39Ut.xsOLJ5IpBK5();
				U81LDhdFHQh();
			}
		}
		else
		{
			wtILb321kvJ = position;
			U81LDhdFHQh();
		}
	}

	private void MVvLDg9Ytug(object sender, MouseButtonEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Invalid comparison between Unknown and I4
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)DesignerCanvas);
		if (o3SLbHSVUOE)
		{
			o3SLbHSVUOE = false;
			((UIElement)DesignerCanvas).ReleaseMouseCapture();
		}
		if (jEYLbecBncJ)
		{
			jEYLbecBncJ = false;
			if (((UIElement)DesignerCanvas).IsMouseCaptured)
			{
				((UIElement)DesignerCanvas).ReleaseMouseCapture();
			}
			if (position.XQcLD3cUCLf(ALQLblObULd) <= 6.0)
			{
				if (SrNLDzO39Ut.ActiveTool != TagDesignerToolMode.DrawCircle)
				{
					U81LDhdFHQh();
				}
				else
				{
					Gt0LD2lwKr9(oFOLbCDe1sO);
				}
			}
			else
			{
				double double_ = ((FrameworkElement)DesignerCanvas).ActualWidth / 2.0 + ungLbnhXqAC;
				double double_2 = ((FrameworkElement)DesignerCanvas).ActualHeight / 2.0 + zdRLbsZb5AC;
				e9vLbiugWaL = HwtLDvP4ko0(position, double_, double_2);
				Vk5LD04G8Vc(e9vLbiugWaL.DOhPDcEtsjR);
			}
		}
		else if (Y6DLbchgWSv)
		{
			Y6DLbchgWSv = false;
			((UIElement)DesignerCanvas).ReleaseMouseCapture();
			double num = Math.Min(QgkLbTa4WER.X, wtILb321kvJ.X);
			double num2 = Math.Max(QgkLbTa4WER.X, wtILb321kvJ.X);
			double num3 = Math.Min(QgkLbTa4WER.Y, wtILb321kvJ.Y);
			double num4 = Math.Max(QgkLbTa4WER.Y, wtILb321kvJ.Y);
			bool flag = wtILb321kvJ.X < QgkLbTa4WER.X;
			Rect val = new Rect(new Point(num, num3), new Point(num2, num4));
			if (!(Math.Abs(num2 - num) <= 5.0) || Math.Abs(num4 - num3) > 5.0)
			{
				bool flag2 = (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2;
				List<TagGeometryItem> list = new List<TagGeometryItem>();
				foreach (TagGeometryItem geometryItem in SrNLDzO39Ut.LayoutModel.GeometryItems)
				{
					bool flag3 = false;
					if (YRxLbZ6foLJ.TryGetValue(geometryItem.Id, out var value))
					{
						flag3 = ((!flag) ? val.Contains(value) : val.IntersectsWith(value));
					}
					if (flag3)
					{
						geometryItem.IsSelected = true;
					}
					else if (!flag2)
					{
						geometryItem.IsSelected = false;
					}
					if (geometryItem.IsSelected)
					{
						list.Add(geometryItem);
					}
				}
				if (list.Count >= 1)
				{
					SrNLDzO39Ut.SelectedItem = list[0];
					SrNLDzO39Ut.StatusMessage = ((list.Count <= 1) ? "Đã chọn 1 đối tượng. Bấm giữ để kéo di chuyển." : $"Đã chọn {list.Count} đối tượng. Bấm giữ vào 1 đối tượng để kéo cả nhóm.");
				}
			}
			U81LDhdFHQh();
		}
		else if (GmrLb9EBGiw)
		{
			bool flag4 = cJgLbxEaXiU;
			int count = oH2LbjFaiow.Count;
			X2ELD5YwFoE();
			if (flag4)
			{
				SrNLDzO39Ut.StatusMessage = ((count <= 1) ? "Đã di chuyển đối tượng." : $"Đã di chuyển {count} đối tượng.");
			}
			SrNLDzO39Ut.xsOLJ5IpBK5();
			dndLDDerqkD();
			U81LDhdFHQh();
		}
	}

	private void Qb4LDaR1a8p(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)DesignerCanvas);
		double num = ((e.Delta <= 0) ? 0.8 : 1.25);
		double num2 = bqeLbVMUF5T;
		double num3 = Math.Max(5.0, Math.Min(bqeLbVMUF5T * num, 150.0));
		double num4 = ((FrameworkElement)DesignerCanvas).ActualWidth / 2.0 + ungLbnhXqAC;
		double num5 = ((FrameworkElement)DesignerCanvas).ActualHeight / 2.0 + zdRLbsZb5AC;
		double num6 = (position.X - num4) / num2;
		double num7 = (num5 - position.Y) / num2;
		bqeLbVMUF5T = num3;
		ungLbnhXqAC = position.X - ((FrameworkElement)DesignerCanvas).ActualWidth / 2.0 - num6 * bqeLbVMUF5T;
		zdRLbsZb5AC = position.Y - ((FrameworkElement)DesignerCanvas).ActualHeight / 2.0 + num7 * bqeLbVMUF5T;
		U81LDhdFHQh();
	}

	private void waCLDKZUM2t(object sender, TextChangedEventArgs e)
	{
		if (SrNLDzO39Ut?.SelectedCircleItem != null && SrNLDzO39Ut.SelectedCircleItem.Radius > 0.25)
		{
			kEGLbMEp2iB = SrNLDzO39Ut.SelectedCircleItem.Radius;
		}
		U81LDhdFHQh();
	}

	private void JsuLDEh5Vqs(object sender, RoutedEventArgs e)
	{
		U81LDhdFHQh();
	}

	private void jsrLD47e37l(object sender, TextChangedEventArgs e)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (SrNLDzO39Ut?.SelectedLineItem != null && double.TryParse(((System.Windows.Controls.TextBox)TxtLineX1)?.Text, out var result) && double.TryParse(((System.Windows.Controls.TextBox)TxtLineY1)?.Text, out var result2) && double.TryParse(((System.Windows.Controls.TextBox)TxtLineX2)?.Text, out var result3) && double.TryParse(((System.Windows.Controls.TextBox)TxtLineY2)?.Text, out var result4))
		{
			SrNLDzO39Ut.SelectedLineItem.StartPoint = new Point(result, result2);
			SrNLDzO39Ut.SelectedLineItem.EndPoint = new Point(result3, result4);
			U81LDhdFHQh();
		}
	}

	private void PJDLDovdm7Z(object sender, SelectionChangedEventArgs e)
	{
		if (SrNLDzO39Ut?.SelectedTextItem == null || LstRevitParams == null)
		{
			return;
		}
		List<string> list = ((ListBox)LstRevitParams).SelectedItems.Cast<string>().ToList();
		SrNLDzO39Ut.SelectedTextItem.ParameterNames = list;
		if (list.Count > 0)
		{
			SrNLDzO39Ut.SelectedTextItem.SampleText = string.Join("", list.Select((string p) => "[" + p + "]"));
		}
		U81LDhdFHQh();
	}

	private void SRWLDk8qGAj(object sender, RoutedEventArgs e)
	{
		bqeLbVMUF5T = Math.Min(bqeLbVMUF5T * 1.3, 150.0);
		U81LDhdFHQh();
	}

	private void OeKLDADe9W1(object sender, RoutedEventArgs e)
	{
		bqeLbVMUF5T = Math.Max(bqeLbVMUF5T / 1.3, 5.0);
		U81LDhdFHQh();
	}

	private void Kp2LDF6quds(object sender, RoutedEventArgs e)
	{
		qXQLDbyn4ct();
	}

	private void ze0LDYUlRo9(object sender, RoutedEventArgs e)
	{
		ungLbnhXqAC = 0.0;
		zdRLbsZb5AC = 0.0;
		bqeLbVMUF5T = 25.0;
		U81LDhdFHQh();
	}

	private void N1ILDdsOgpL(object sender, RoutedEventArgs e)
	{
		Close();
	}


	[CompilerGenerated]
	private void gm5LDp4N09M(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedItem")
		{
			dndLDDerqkD();
			U81LDhdFHQh();
		}
		else if (e.PropertyName == "ActiveTool")
		{
			UU3LDRwMon4();
			U81LDhdFHQh();
		}
	}

	[CompilerGenerated]
	private void j01LDtIWQSb(object sender, RoutedEventArgs e)
	{
		qXQLDbyn4ct();
		U81LDhdFHQh();
	}

	internal static bool clCbytwyEY2l5iMrelZC()
	{
		return PGZNaVwyKTg5L1UUyxvo == null;
	}
}
