using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.ColumnBase;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class SteelColumnBaseWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.OrthographicCamera WT7dPmX88E;
	private readonly UIApplication hQLYODpuuu;

	private readonly UIDocument qayYqeFjsL;

	private readonly Document cL8YgWeilq;

	private readonly SteelColumnBaseHandler eiDYaRhgix;

	private readonly ExternalEvent NqmYKrXOUx;

	private object XbGYEvecgw;

	private double D0sY49j0yN = 300.0;

	private double nCgYoFHKyW = 300.0;

	private double el8YkfwLJc = 12.0;

	private double YLLYAs69T9 = 8.0;

	private List<Solid> eyYYFJ89Al = new List<Solid>();

	private MeshGeometry3D N9pYYKcarV = new MeshGeometry3D();

	private MeshGeometry3D zDyYdfHJ3N = new MeshGeometry3D();

	private double Q51Ypkc6ug = 300.0;

	private double gRvYtsW3kB = 300.0;

	private double xvBYzCBGkq = 300.0;

	private double GmEdVEGD9U = 300.0;

	private bool fdLdnTN4sf;

	private double UPXdsNbJgK;

	private double orcdHH76Hs;

	private double lMTdU4QVmm = 3000.0;

	private XYZ k2pdLmf80x = XYZ.BasisX;

	private XYZ IjXdCvwgxr = XYZ.BasisY;

	private XYZ Hvgdiyohgr = XYZ.BasisZ;

	private XYZ RhydepZ0u5 = XYZ.Zero;

	private bool agDdlrqk4P;

	private Point cREdM9GsqG;

	private bool bB2d9Jyynu;

	private double pVgdxFrT2S = 45.0;

	private double U7edm80eCF = 30.0;

	private double vxddjIPWBI = 1600.0;

	private double SlpdNXgtgS;

	private double tHRdcVFuxl;

	private readonly List<ConnectionPreviewDimension> oXpdTnamxB = new List<ConnectionPreviewDimension>();

	private bool HCLd3iDjSi;

	private bool A8ddZvsZio;

	private bool OUidJHKFlC;

	internal static object SVFHjvhgJrmyNIGeuB2j;

	public SteelColumnBaseWindow(UIApplication uiapplication_1, SteelColumnBaseHandler steelColumnBaseHandler_1, ExternalEvent externalEvent_1, FamilyInstance familyInstance_0)
	{
		InitializeComponent();
		hQLYODpuuu = uiapplication_1 ?? throw new System.ArgumentNullException("uiApp");
		qayYqeFjsL = uiapplication_1.ActiveUIDocument ?? throw new System.InvalidOperationException("No active document.");
		cL8YgWeilq = qayYqeFjsL.Document;
		eiDYaRhgix = steelColumnBaseHandler_1 ?? throw new System.ArgumentNullException("handler");
		NqmYKrXOUx = externalEvent_1 ?? throw new System.ArgumentNullException("externalEvent");
		XbGYEvecgw = familyInstance_0 ?? throw new System.ArgumentNullException("column");
		N8mFzqeJSR();
		agDdlrqk4P = true;
		pAMYwQS4Jn();
		y3vY0D9wTp();
		KL5YI2HYfm();
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			tkoYRDNfks();
		};
	}

	private void N8mFzqeJSR()
	{
		mJAYnnt8Se();
		if (fdLdnTN4sf)
		{
			ColumnNameTextBlock.Text = $"Tên Cột: {((Element)XbGYEvecgw).Name} (Cột vát PEB: H={Math.Round(Q51Ypkc6ug)}~{Math.Round(gRvYtsW3kB)} × B={Math.Round(xvBYzCBGkq)}~{Math.Round(GmEdVEGD9U)})";
		}
		else
		{
			ColumnNameTextBlock.Text = $"Tên Cột: {((Element)XbGYEvecgw).Name} (H={Math.Round(Q51Ypkc6ug)} × B={Math.Round(xvBYzCBGkq)})";
		}
		Level level = cL8YgWeilq.GetElement(((Element)XbGYEvecgw).LevelId) as Level;
		string value = ((level != null) ? level.Name : "N/A");
		double value2 = ((level != null) ? (level.Elevation * 304.8) : 0.0);
		ColumnLevelTextBlock.Text = $"Tầng: {value} (Cao độ: {value2:F0} mm)";
	}

	public void snDYVGUUvV()
	{
		Hide();
		try
		{
			SelectionPromptBanner.Show("Chân Cột Thép", "Chon cot thep moi de thiet lap lien ket chan cot...");
			Autodesk.Revit.DB.Reference reference = qayYqeFjsL.Selection.PickObject(ObjectType.Element, new SteelColumnBaseSelectionFilter(), "Chon mot cot thep (Structural Column) de tao lien ket chan cot.");
			if (reference != null && cL8YgWeilq.GetElement(reference) is FamilyInstance xbGYEvecgw)
			{
				XbGYEvecgw = xbGYEvecgw;
				N8mFzqeJSR();
				tkoYRDNfks();
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			Show();
			Activate();
		}
	}

	private void mJAYnnt8Se()
	{
		try
		{
			D0sY49j0yN = 300.0;
			nCgYoFHKyW = 300.0;
			el8YkfwLJc = 12.0;
			YLLYAs69T9 = 8.0;
			fdLdnTN4sf = false;
			N9pYYKcarV = new MeshGeometry3D();
			zDyYdfHJ3N = new MeshGeometry3D();
			eyYYFJ89Al = SteelColumnBaseService.pOqslv717sm((Element)XbGYEvecgw);
			if (eyYYFJ89Al == null || eyYYFJ89Al.Count <= 0)
			{
				FamilySymbol symbol = ((FamilyInstance)XbGYEvecgw).Symbol;
				if (symbol != null)
				{
					string[] string_ = new string[5] { "d", "Height", "D", "Depth", "H" };
					string[] string_2 = new string[5] { "b", "Width", "B", "bf", "Flange Width" };
					string[] string_3 = new string[4] { "tf", "Flange Thickness", "t", "Thickness" };
					string[] string_4 = new string[3] { "tw", "Web Thickness", "w" };
					double? num = LBkYsNw6yw(symbol, string_);
					double? num2 = LBkYsNw6yw(symbol, string_2);
					double? num3 = LBkYsNw6yw(symbol, string_3);
					double? num4 = LBkYsNw6yw(symbol, string_4);
					if (num.HasValue)
					{
						D0sY49j0yN = num.Value;
					}
					if (num2.HasValue)
					{
						nCgYoFHKyW = num2.Value;
					}
					if (num3.HasValue)
					{
						el8YkfwLJc = num3.Value;
					}
					if (num4.HasValue)
					{
						YLLYAs69T9 = num4.Value;
					}
					Q51Ypkc6ug = D0sY49j0yN;
					gRvYtsW3kB = D0sY49j0yN;
					xvBYzCBGkq = nCgYoFHKyW;
					GmEdVEGD9U = nCgYoFHKyW;
				}
				return;
			}
			Autodesk.Revit.DB.Transform transform = ((Instance)XbGYEvecgw).GetTransform();
			XYZ xYZ = transform.BasisX.Normalize();
			XYZ xYZ2 = transform.BasisY.Normalize();
			XYZ xYZ3 = transform.BasisZ.Normalize();
			SteelColumnBaseService.tn8slG7kTGO(eyYYFJ89Al, transform.Origin, xYZ, xYZ2, xYZ3, out var double_, out var double_2, out var double_3, out var double_4, out var double_5, out var double_6);
			double num5 = double_2 - double_;
			double num6 = double_4 - double_3;
			double num7 = double_6 - double_5;
			Hvgdiyohgr = xYZ3;
			lMTdU4QVmm = num7;
			double num8 = double_5;
			if (num5 < num6 || !(num5 >= num7))
			{
				if (!(num6 < num5) && num6 >= num7)
				{
					Hvgdiyohgr = xYZ2;
					lMTdU4QVmm = num6;
					num8 = double_3;
				}
			}
			else
			{
				Hvgdiyohgr = xYZ;
				lMTdU4QVmm = num5;
				num8 = double_;
			}
			if (!(Hvgdiyohgr.Z >= -0.1))
			{
				Hvgdiyohgr = -Hvgdiyohgr;
				num8 = 0.0 - num8 - lMTdU4QVmm;
			}
			RhydepZ0u5 = transform.Origin + Hvgdiyohgr * (num8 / 304.8);
			SteelColumnBaseService.M0Isty3xC6a4ORA241AV m0Isty3xC6a4ORA241AV = SteelColumnBaseService.uJRslhwexOM(eyYYFJ89Al, RhydepZ0u5, Hvgdiyohgr, transform, 20.0);
			if (m0Isty3xC6a4ORA241AV.IsSolidProbeSuccess)
			{
				Q51Ypkc6ug = m0Isty3xC6a4ORA241AV.TotalDepth;
				xvBYzCBGkq = m0Isty3xC6a4ORA241AV.FlangeWidth;
				YLLYAs69T9 = m0Isty3xC6a4ORA241AV.WebThickness;
				el8YkfwLJc = m0Isty3xC6a4ORA241AV.FlangeThickness;
				UPXdsNbJgK = m0Isty3xC6a4ORA241AV.SlopeTop;
				orcdHH76Hs = m0Isty3xC6a4ORA241AV.SlopeBot;
				k2pdLmf80x = m0Isty3xC6a4ORA241AV.VFlange;
				IjXdCvwgxr = m0Isty3xC6a4ORA241AV.VWeb;
			}
			else
			{
				Q51Ypkc6ug = 300.0;
				xvBYzCBGkq = 300.0;
				UPXdsNbJgK = 0.0;
				orcdHH76Hs = 0.0;
				k2pdLmf80x = transform.BasisX.Normalize();
				IjXdCvwgxr = transform.BasisY.Normalize();
			}
			double double_7 = Math.Max(30.0, lMTdU4QVmm - 30.0);
			SteelColumnBaseService.M0Isty3xC6a4ORA241AV m0Isty3xC6a4ORA241AV2 = SteelColumnBaseService.uJRslhwexOM(eyYYFJ89Al, RhydepZ0u5, Hvgdiyohgr, transform, double_7);
			if (!m0Isty3xC6a4ORA241AV2.IsSolidProbeSuccess)
			{
				gRvYtsW3kB = Q51Ypkc6ug;
				GmEdVEGD9U = xvBYzCBGkq;
			}
			else
			{
				gRvYtsW3kB = m0Isty3xC6a4ORA241AV2.TotalDepth;
				GmEdVEGD9U = m0Isty3xC6a4ORA241AV2.FlangeWidth;
			}
			if (!(Math.Abs(gRvYtsW3kB - Q51Ypkc6ug) <= 15.0) || Math.Abs(GmEdVEGD9U - xvBYzCBGkq) > 15.0)
			{
				fdLdnTN4sf = true;
			}
			D0sY49j0yN = Q51Ypkc6ug;
			nCgYoFHKyW = xvBYzCBGkq;
			XYZ xYZ4 = ((!m0Isty3xC6a4ORA241AV.IsSolidProbeSuccess) ? RhydepZ0u5 : (m0Isty3xC6a4ORA241AV.CenterPointWcs - Hvgdiyohgr * (25.0 / 381.0)));
			foreach (Solid item in eyYYFJ89Al)
			{
				foreach (Face face in item.Faces)
				{
					Mesh mesh = face.Triangulate();
					if (!(mesh == null))
					{
						int count = N9pYYKcarV.Positions.Count;
						for (int i = 0; i < mesh.Vertices.Count; i++)
						{
							XYZ xYZ5 = mesh.Vertices[i] - xYZ4;
							double x = xYZ5.DotProduct(IjXdCvwgxr) * 304.8;
							double y = xYZ5.DotProduct(k2pdLmf80x) * 304.8;
							double z = xYZ5.DotProduct(Hvgdiyohgr) * 304.8;
							N9pYYKcarV.Positions.Add(new Point3D(x, y, z));
						}
						for (int j = 0; j < mesh.NumTriangles; j++)
						{
							MeshTriangle meshTriangle = mesh.get_Triangle(j);
							N9pYYKcarV.TriangleIndices.Add(count + (int)meshTriangle.get_Index(0));
							N9pYYKcarV.TriangleIndices.Add(count + (int)meshTriangle.get_Index(1));
							N9pYYKcarV.TriangleIndices.Add(count + (int)meshTriangle.get_Index(2));
						}
					}
				}
				foreach (Edge edge in item.Edges)
				{
					IList<XYZ> list = edge.Tessellate();
					if (list != null && list.Count >= 2)
					{
						for (int k = 0; k < list.Count - 1; k++)
						{
							XYZ xYZ6 = list[k];
							XYZ xYZ7 = list[k + 1];
							XYZ xYZ8 = xYZ6 - xYZ4;
							XYZ xYZ9 = xYZ7 - xYZ4;
							pdxYcnEKwF(point3D_0: new Point3D(xYZ8.DotProduct(IjXdCvwgxr) * 304.8, xYZ8.DotProduct(k2pdLmf80x) * 304.8, xYZ8.DotProduct(Hvgdiyohgr) * 304.8), point3D_1: new Point3D(xYZ9.DotProduct(IjXdCvwgxr) * 304.8, xYZ9.DotProduct(k2pdLmf80x) * 304.8, xYZ9.DotProduct(Hvgdiyohgr) * 304.8), meshGeometry3D_2: zDyYdfHJ3N, double_16: 1.2);
						}
					}
				}
			}
			LogHelper.Log($"ReadColumnSectionProperties: Solid-based H_bot={Q51Ypkc6ug}, H_top={gRvYtsW3kB}, B_bot={xvBYzCBGkq}, B_top={GmEdVEGD9U}, tf={el8YkfwLJc}, tw={YLLYAs69T9}, isTapered={fdLdnTN4sf}");
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi doc thong so tiet dien cot: ", ex);
		}
	}

	private double? LBkYsNw6yw(FamilySymbol familySymbol_0, string[] string_0)
	{
		foreach (string name in string_0)
		{
			Parameter parameter = familySymbol_0.LookupParameter(name);
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble() * 304.8;
			}
		}
		return null;
	}

	private List<double> TMGYHbIdqX(string string_0)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Split(new char[4] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				if (!text.Contains("*"))
				{
					if (double.TryParse(text, out var result))
					{
						list.Add(result);
					}
					continue;
				}
				string[] array2 = text.Split('*');
				if (array2.Length == 2 && int.TryParse(array2[0], out var result2) && double.TryParse(array2[1], out var result3))
				{
					for (int j = 0; j < result2; j++)
					{
						list.Add(result3);
					}
				}
			}
			return list;
		}
		return list;
	}

	private List<double> aPNYUe1Z93(List<double> list_2)
	{
		List<double> list = new List<double>();
		if (list_2.Count != 0)
		{
			double num = (0.0 - list_2.Sum()) / 2.0;
			list.Add(num);
			{
				foreach (double item in list_2)
				{
					num += item;
					list.Add(num);
				}
				return list;
			}
		}
		list.Add(0.0);
		return list;
	}

	private List<double> bMEYLSEkZl(List<double> list_2, List<double> list_3)
	{
		List<double> list = new List<double>();
		List<double> collection = new List<double>();
		if (list_2.Count > 0)
		{
			collection = aPNYUe1Z93(list_2);
		}
		double num = (0.0 - D0sY49j0yN) / 2.0;
		List<double> list2 = new List<double>();
		foreach (double item in list_3)
		{
			num -= item;
			list2.Add(num);
		}
		list2.Reverse();
		list.AddRange(list2);
		list.AddRange(collection);
		double num2 = D0sY49j0yN / 2.0;
		foreach (double item2 in list_3)
		{
			num2 += item2;
			list.Add(num2);
		}
		list.Sort();
		return list;
	}

	private void vnxYCRP7wF(object sender, SelectionChangedEventArgs e)
	{
		if (BasePlatePanel != null && BoltPanel != null && StiffenerPanel != null && WeldPanel != null)
		{
			((UIElement)BasePlatePanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)BoltPanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)StiffenerPanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)WeldPanel).Visibility = System.Windows.Visibility.Collapsed;
			switch (((Selector)TabMenuListBox).SelectedIndex)
			{
			case 3:
				((UIElement)WeldPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 1:
				((UIElement)BoltPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 2:
				((UIElement)StiffenerPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 0:
				((UIElement)BasePlatePanel).Visibility = System.Windows.Visibility.Visible;
				break;
			}
		}
	}

	private void jGGYiKUS83(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (agDdlrqk4P)
		{
			if (TransparencyText != null)
			{
				TransparencyText.Text = $"Trong suốt: {Math.Round(((RangeBase)TransparencySlider).Value)}%";
			}
			tkoYRDNfks();
		}
	}

	private void QMSYedHfrp(object sender, RoutedEventArgs e)
	{
		pVgdxFrT2S = 45.0;
		U7edm80eCF = 30.0;
		SlpdNXgtgS = 0.0;
		tHRdcVFuxl = 0.0;
		N2gYDE6NHK();
	}

	private void muPYlcsrYk(object sender, RoutedEventArgs e)
	{
		pVgdxFrT2S = 0.0;
		U7edm80eCF = 0.0;
		SlpdNXgtgS = 0.0;
		tHRdcVFuxl = 0.0;
		N2gYDE6NHK();
	}

	private void jTKYMKbplP(object sender, RoutedEventArgs e)
	{
		pVgdxFrT2S = 90.0;
		U7edm80eCF = 0.0;
		SlpdNXgtgS = 0.0;
		tHRdcVFuxl = 0.0;
		N2gYDE6NHK();
	}

	private void OliY9NybXh(object sender, RoutedEventArgs e)
	{
		pVgdxFrT2S = 0.0;
		U7edm80eCF = 89.9;
		SlpdNXgtgS = 0.0;
		tHRdcVFuxl = 0.0;
		N2gYDE6NHK();
	}

	private void iZgYxpFsY2(object sender, RoutedEventArgs e)
	{
		pVgdxFrT2S = 45.0;
		U7edm80eCF = 30.0;
		vxddjIPWBI = 1600.0;
		SlpdNXgtgS = 0.0;
		tHRdcVFuxl = 0.0;
		N2gYDE6NHK();
	}

	private void ve0YmUmOYl(object sender, RoutedEventArgs e)
	{
		tkoYRDNfks();
	}

	public static System.Windows.Point? vKAYjwoknT(Point3D point3D_0, object object_6, double double_16, double double_17)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (object_6 == null || double_16 <= 0.0 || !(double_17 > 0.0))
		{
			return null;
		}
		Vector3D lookDirection = ((ProjectionCamera)object_6).LookDirection;
		if (lookDirection.Length >= 1E-06)
		{
			lookDirection.Normalize();
			Vector3D vector = ((ProjectionCamera)object_6).UpDirection;
			if (!(vector.Length >= 1E-06))
			{
				vector = new Vector3D(0.0, 0.0, 1.0);
			}
			vector.Normalize();
			Vector3D vector3D = Vector3D.CrossProduct(lookDirection, vector);
			if (vector3D.Length >= 1E-06)
			{
				vector3D.Normalize();
				vector = Vector3D.CrossProduct(vector3D, lookDirection);
				vector.Normalize();
				Vector3D vector2 = point3D_0 - ((ProjectionCamera)object_6).Position;
				double num = Vector3D.DotProduct(vector2, vector3D);
				double num2 = Vector3D.DotProduct(vector2, vector);
				double num3 = ((OrthographicCamera)object_6).Width;
				if (!(num3 > 0.0))
				{
					num3 = 1000.0;
				}
				double num4 = num3 * (double_17 / double_16);
				double num5 = (num / num3 + 0.5) * double_16;
				double num6 = ((0.0 - num2) / num4 + 0.5) * double_17;
				return new Point(num5, num6);
			}
			return null;
		}
		return null;
	}

	private static void n4bYNm6FEn(MeshGeometry3D meshGeometry3D_2, List<ConnectionPreviewDimension> list_2, Point3D point3D_0, Point3D point3D_1, Vector3D vector3D_0, double double_16, string string_0)
	{
		if (vector3D_0.Length <= 0.0001)
		{
			vector3D_0 = new Vector3D(0.0, 0.0, 1.0);
		}
		else
		{
			vector3D_0.Normalize();
		}
		Point3D point3D = point3D_0 + vector3D_0 * double_16;
		Point3D point3D2 = point3D_1 + vector3D_0 * double_16;
		pdxYcnEKwF(meshGeometry3D_2, point3D_0, point3D + vector3D_0 * 12.0, 0.6);
		pdxYcnEKwF(meshGeometry3D_2, point3D_1, point3D2 + vector3D_0 * 12.0, 0.6);
		pdxYcnEKwF(meshGeometry3D_2, point3D, point3D2, 1.2);
		Vector3D vector3D = point3D2 - point3D;
		if (vector3D.Length > 0.0001)
		{
			vector3D.Normalize();
			Vector3D vector3D2 = vector3D + vector3D_0;
			if (!(vector3D2.Length <= 0.0001))
			{
				vector3D2.Normalize();
			}
			double num = 8.0;
			pdxYcnEKwF(meshGeometry3D_2, point3D - vector3D2 * num, point3D + vector3D2 * num, 1.5);
			pdxYcnEKwF(meshGeometry3D_2, point3D2 - vector3D2 * num, point3D2 + vector3D2 * num, 1.5);
		}
		Point3D point3D3 = new Point3D((point3D.X + point3D2.X) / 2.0, (point3D.Y + point3D2.Y) / 2.0, (point3D.Z + point3D2.Z) / 2.0);
		list_2.Add(new ConnectionPreviewDimension
		{
			Point3D = point3D3,
			P1 = point3D,
			P2 = point3D2,
			OffsetDir = vector3D_0,
			Text = string_0
		});
	}

	private static void pdxYcnEKwF(MeshGeometry3D meshGeometry3D_2, Point3D point3D_0, Point3D point3D_1, double double_16)
	{
		Vector3D vector3D = point3D_1 - point3D_0;
		if (vector3D.Length >= 0.0001)
		{
			vector3D.Normalize();
			Vector3D vector = ((Math.Abs(vector3D.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
			Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, vector);
			vector3D2.Normalize();
			vector = Vector3D.CrossProduct(vector3D2, vector3D);
			vector.Normalize();
			Point3D[] array = new Point3D[8]
			{
				point3D_0 - vector3D2 * double_16 - vector * double_16,
				point3D_0 + vector3D2 * double_16 - vector * double_16,
				point3D_0 + vector3D2 * double_16 + vector * double_16,
				point3D_0 - vector3D2 * double_16 + vector * double_16,
				point3D_1 - vector3D2 * double_16 - vector * double_16,
				point3D_1 + vector3D2 * double_16 - vector * double_16,
				point3D_1 + vector3D2 * double_16 + vector * double_16,
				point3D_1 - vector3D2 * double_16 + vector * double_16
			};
			int count = meshGeometry3D_2.Positions.Count;
			Point3D[] array2 = array;
			foreach (Point3D value in array2)
			{
				meshGeometry3D_2.Positions.Add(value);
			}
			int[] array3 = new int[36]
			{
				0, 1, 2, 0, 2, 3, 4, 6, 5, 4,
				7, 6, 0, 4, 5, 0, 5, 1, 1, 5,
				6, 1, 6, 2, 2, 6, 7, 2, 7, 3,
				3, 7, 4, 3, 4, 0
			};
			foreach (int num in array3)
			{
				meshGeometry3D_2.TriangleIndices.Add(count + num);
			}
		}
	}

	private static void XqoYTdSVQt(Model3DGroup model3DGroup_0, MeshGeometry3D meshGeometry3D_2, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, System.Windows.Media.Color color_0, bool bool_7 = true)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D point3D = new Point3D(double_16, double_18, double_20);
		Point3D point3D2 = new Point3D(double_17, double_18, double_20);
		Point3D point3D3 = new Point3D(double_17, double_19, double_20);
		Point3D point3D4 = new Point3D(double_16, double_19, double_20);
		Point3D point3D5 = new Point3D(double_16, double_18, double_21);
		Point3D point3D6 = new Point3D(double_17, double_18, double_21);
		Point3D point3D7 = new Point3D(double_17, double_19, double_21);
		Point3D point3D8 = new Point3D(double_16, double_19, double_21);
		meshGeometry3D.Positions.Add(point3D);
		meshGeometry3D.Positions.Add(point3D2);
		meshGeometry3D.Positions.Add(point3D3);
		meshGeometry3D.Positions.Add(point3D4);
		meshGeometry3D.Positions.Add(point3D5);
		meshGeometry3D.Positions.Add(point3D6);
		meshGeometry3D.Positions.Add(point3D7);
		meshGeometry3D.Positions.Add(point3D8);
		int[] array = new int[36]
		{
			0, 2, 1, 0, 3, 2, 4, 5, 6, 4,
			6, 7, 0, 1, 5, 0, 5, 4, 1, 2,
			6, 1, 6, 5, 2, 3, 7, 2, 7, 6,
			3, 0, 4, 3, 4, 7
		};
		foreach (int value in array)
		{
			meshGeometry3D.TriangleIndices.Add(value);
		}
		DiffuseMaterial material = new DiffuseMaterial(new SolidColorBrush(color_0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, material));
		if (bool_7 && meshGeometry3D_2 != null)
		{
			double double_22 = 1.0;
			pdxYcnEKwF(meshGeometry3D_2, point3D, point3D2, double_22);
			pdxYcnEKwF(meshGeometry3D_2, point3D2, point3D3, double_22);
			pdxYcnEKwF(meshGeometry3D_2, point3D3, point3D4, double_22);
			pdxYcnEKwF(meshGeometry3D_2, point3D4, point3D, double_22);
			pdxYcnEKwF(meshGeometry3D_2, point3D5, point3D6, double_22);
			pdxYcnEKwF(meshGeometry3D_2, point3D6, point3D7, double_22);
			pdxYcnEKwF(meshGeometry3D_2, point3D7, point3D8, double_22);
			pdxYcnEKwF(meshGeometry3D_2, point3D8, point3D5, double_22);
			pdxYcnEKwF(meshGeometry3D_2, point3D, point3D5, double_22);
			pdxYcnEKwF(meshGeometry3D_2, point3D2, point3D6, double_22);
			pdxYcnEKwF(meshGeometry3D_2, point3D3, point3D7, double_22);
			pdxYcnEKwF(meshGeometry3D_2, point3D4, point3D8, double_22);
		}
	}

	private static void ENhY3B6Fo1(Model3DGroup model3DGroup_0, MeshGeometry3D meshGeometry3D_2, List<Point> list_2, double double_16, Point3D point3D_0, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, System.Windows.Media.Color color_0, bool bool_7 = true)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (list_2 == null || list_2.Count < 3 || !(double_16 > 0.0))
		{
			return;
		}
		int count = list_2.Count;
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = double_16 / 2.0;
		Point3D[] array = new Point3D[2 * count];
		for (int i = 0; i < count; i++)
		{
			Point val = list_2[i];
			array[i] = point3D_0 + vector3D_0 * val.X + vector3D_1 * val.Y - vector3D_2 * num;
			meshGeometry3D.Positions.Add(array[i]);
		}
		for (int j = 0; j < count; j++)
		{
			Point val2 = list_2[j];
			array[count + j] = point3D_0 + vector3D_0 * val2.X + vector3D_1 * val2.Y + vector3D_2 * num;
			meshGeometry3D.Positions.Add(array[count + j]);
		}
		for (int k = 1; k < count - 1; k++)
		{
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(k + 1);
			meshGeometry3D.TriangleIndices.Add(k);
		}
		for (int l = 1; l < count - 1; l++)
		{
			meshGeometry3D.TriangleIndices.Add(count);
			meshGeometry3D.TriangleIndices.Add(count + l);
			meshGeometry3D.TriangleIndices.Add(count + l + 1);
		}
		for (int m = 0; m < count; m++)
		{
			int num2 = (m + 1) % count;
			meshGeometry3D.TriangleIndices.Add(m);
			meshGeometry3D.TriangleIndices.Add(num2);
			meshGeometry3D.TriangleIndices.Add(count + num2);
			meshGeometry3D.TriangleIndices.Add(m);
			meshGeometry3D.TriangleIndices.Add(count + num2);
			meshGeometry3D.TriangleIndices.Add(count + m);
		}
		DiffuseMaterial material = new DiffuseMaterial(new SolidColorBrush(color_0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, material));
		if (bool_7 && meshGeometry3D_2 != null)
		{
			double double_17 = 1.0;
			for (int n = 0; n < count; n++)
			{
				int num3 = (n + 1) % count;
				pdxYcnEKwF(meshGeometry3D_2, array[n], array[num3], double_17);
				pdxYcnEKwF(meshGeometry3D_2, array[count + n], array[count + num3], double_17);
				pdxYcnEKwF(meshGeometry3D_2, array[n], array[count + n], double_17);
			}
		}
	}

	private static void FEBYZpdNqW(Model3DGroup model3DGroup_0, object object_6, double double_16, double double_17, double double_18, double double_19, double double_20, System.Windows.Media.Color color_0, int int_0 = 12)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = Math.PI * 2.0 / (double)int_0;
		for (int i = 0; i < int_0; i++)
		{
			double num2 = (double)i * num;
			double x = double_16 + double_20 * Math.Cos(num2);
			double y = double_17 + double_20 * Math.Sin(num2);
			meshGeometry3D.Positions.Add(new Point3D(x, y, double_18));
			meshGeometry3D.Positions.Add(new Point3D(x, y, double_19));
		}
		meshGeometry3D.Positions.Add(new Point3D(double_16, double_17, double_18));
		meshGeometry3D.Positions.Add(new Point3D(double_16, double_17, double_19));
		int value = 2 * int_0;
		int value2 = 2 * int_0 + 1;
		for (int j = 0; j < int_0; j++)
		{
			int num3 = (j + 1) % int_0;
			int value3 = j * 2;
			int value4 = j * 2 + 1;
			int value5 = num3 * 2;
			int value6 = num3 * 2 + 1;
			meshGeometry3D.TriangleIndices.Add(value3);
			meshGeometry3D.TriangleIndices.Add(value5);
			meshGeometry3D.TriangleIndices.Add(value4);
			meshGeometry3D.TriangleIndices.Add(value5);
			meshGeometry3D.TriangleIndices.Add(value6);
			meshGeometry3D.TriangleIndices.Add(value4);
			meshGeometry3D.TriangleIndices.Add(value5);
			meshGeometry3D.TriangleIndices.Add(value3);
			meshGeometry3D.TriangleIndices.Add(value);
			meshGeometry3D.TriangleIndices.Add(value4);
			meshGeometry3D.TriangleIndices.Add(value6);
			meshGeometry3D.TriangleIndices.Add(value2);
		}
		DiffuseMaterial material = new DiffuseMaterial(new SolidColorBrush(color_0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, material));
	}

	private void kBnYPgnb5m(Canvas canvas_0, bool bool_7, bool bool_8)
	{
		StackPanel BXSTkfHZJwg = new StackPanel
		{
			Orientation = Orientation.Vertical,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 15, 23, 42)),
			Margin = new Thickness(10.0)
		};
		Border element = new Border
		{
			Child = BXSTkfHZJwg,
			BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(51, 65, 85)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(6.0),
			Padding = new Thickness(8.0, 6.0, 8.0, 6.0)
		};
		Action<string, string, System.Windows.Media.Color> action = (string title, string profileInfo, System.Windows.Media.Color color) =>
		{
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Margin = new Thickness(0.0, 2.5, 0.0, 2.5)
			};
			System.Windows.Shapes.Rectangle element2 = new System.Windows.Shapes.Rectangle
			{
				Width = 12.0,
				Height = 12.0,
				Fill = new SolidColorBrush(color),
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(203, 213, 225)),
				StrokeThickness = 1.0,
				RadiusX = 2.0,
				RadiusY = 2.0,
				Margin = new Thickness(0.0, 2.0, 7.0, 0.0),
				VerticalAlignment = VerticalAlignment.Top
			};
			StackPanel stackPanel2 = new StackPanel
			{
				Orientation = Orientation.Vertical
			};
			TextBlock element3 = new TextBlock
			{
				Text = title,
				FontSize = 10.5,
				FontWeight = FontWeights.SemiBold,
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(241, 245, 249)),
				VerticalAlignment = VerticalAlignment.Center
			};
			stackPanel2.Children.Add(element3);
			if (!string.IsNullOrEmpty(profileInfo))
			{
				TextBlock element4 = new TextBlock
				{
					Text = profileInfo,
					FontSize = 9.5,
					Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)),
					Margin = new Thickness(0.0, 1.0, 0.0, 0.0)
				};
				stackPanel2.Children.Add(element4);
			}
			stackPanel.Children.Add(element2);
			stackPanel.Children.Add(stackPanel2);
			BXSTkfHZJwg.Children.Add(stackPanel);
		};
		action("Bản mã đế (Base Plate)", "", System.Windows.Media.Color.FromRgb(51, 65, 85));
		string text = ((XbGYEvecgw != null) ? $"{((Element)XbGYEvecgw).Name} (ID: {((Element)XbGYEvecgw).Id.bqynAg4Pog4()})" : "Column");
		string arg = (fdLdnTN4sf ? $"Cột vát PEB: H={Math.Round(Q51Ypkc6ug)}~{Math.Round(gRvYtsW3kB)} × B={Math.Round(xvBYzCBGkq)}~{Math.Round(GmEdVEGD9U)} (tf={el8YkfwLJc}, tw={YLLYAs69T9})" : $"H={Math.Round(D0sY49j0yN)} × B={Math.Round(nCgYoFHKyW)} (tf={el8YkfwLJc}, tw={YLLYAs69T9})");
		action("Cột thép: " + text, arg, System.Windows.Media.Color.FromRgb(37, 99, 235));
		if (bool_7)
		{
			action("Sườn bụng (Web Stiffener)", "", System.Windows.Media.Color.FromRgb(124, 58, 237));
		}
		if (bool_8)
		{
			action("Sườn cánh (Flange Stiffener)", "", System.Windows.Media.Color.FromRgb(5, 150, 105));
		}
		action("Bu lông neo (Anchor Bolts)", "", System.Windows.Media.Color.FromRgb(217, 119, 6));
		Canvas.SetLeft(element, 10.0);
		Canvas.SetTop(element, 10.0);
		canvas_0.Children.Add(element);
	}

	private void tkoYRDNfks()
	{
		//IL_13b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11de: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d36: Unknown result type (might be due to invalid IL or missing references)
		//IL_1399: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_13cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f88: Unknown result type (might be due to invalid IL or missing references)
		//IL_135f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1403: Unknown result type (might be due to invalid IL or missing references)
		//IL_1299: Unknown result type (might be due to invalid IL or missing references)
		//IL_146a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f70: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e08: Unknown result type (might be due to invalid IL or missing references)
		//IL_144e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1435: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f38: Unknown result type (might be due to invalid IL or missing references)
		if (!agDdlrqk4P || cBidRAOWSF == null)
		{
			return;
		}
		double num = ((double.TryParse(((System.Windows.Controls.TextBox)PlateThicknessTextBox)?.Text, out var result) && !(result <= 0.0)) ? result : 20.0);
		double num2 = ((double.TryParse(((System.Windows.Controls.TextBox)PlateWidthTextBox)?.Text, out var result2) && !(result2 <= 0.0)) ? result2 : 500.0);
		double num3 = ((!double.TryParse(((System.Windows.Controls.TextBox)PlateLengthTextBox)?.Text, out var result3) || result3 <= 0.0) ? 500.0 : result3);
		double num4 = ((double.TryParse(((System.Windows.Controls.TextBox)BoltLengthTextBox)?.Text, out var result4) && !(result4 <= 0.0)) ? result4 : 500.0);
		object boltSpacingXTextBox = BoltSpacingXTextBox;
		object obj;
		if (boltSpacingXTextBox == null)
		{
			obj = null;
		}
		else
		{
			obj = ((System.Windows.Controls.TextBox)boltSpacingXTextBox).Text;
			if (obj != null)
			{
				goto IL_00cf;
			}
		}
		obj = "200";
		goto IL_00cf;
		IL_0109:
		object obj2;
		List<double> list_ = TMGYHbIdqX((string)obj2);
		List<double> list_2;
		List<double> list = aPNYUe1Z93(list_2);
		List<double> list_3;
		List<double> list2 = bMEYLSEkZl(list_3, list_);
		bool num5 = ((System.Windows.Controls.Primitives.ToggleButton)HasWebStiffenerCheckBox)?.IsChecked.GetValueOrDefault() ?? false;
		double num6 = ((!double.TryParse(((System.Windows.Controls.TextBox)WebStiffenerThicknessTextBox)?.Text, out var result5) || result5 <= 0.0) ? 10.0 : result5);
		double num7 = ((!double.TryParse(((System.Windows.Controls.TextBox)WebStiffenerWidthTextBox)?.Text, out var result6) || result6 <= 0.0) ? 100.0 : result6);
		double num8 = ((!double.TryParse(((System.Windows.Controls.TextBox)WebStiffenerHeightTextBox)?.Text, out var result7) || result7 <= 0.0) ? 150.0 : result7);
		double val = ((!double.TryParse(((System.Windows.Controls.TextBox)WebStiffenerChamferTextBox)?.Text, out var result8) || result8 < 0.0) ? 15.0 : result8);
		double val2 = ((!double.TryParse(((System.Windows.Controls.TextBox)WebStiffenerOuterChamferXTextBox)?.Text, out var result9) || result9 < 0.0) ? 0.0 : result9);
		double val3 = ((!double.TryParse(((System.Windows.Controls.TextBox)WebStiffenerOuterChamferYTextBox)?.Text, out var result10) || result10 < 0.0) ? 0.0 : result10);
		object obj3;
		if (num5)
		{
			object webStiffenerSpacingTextBox = WebStiffenerSpacingTextBox;
			if (webStiffenerSpacingTextBox == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = ((System.Windows.Controls.TextBox)webStiffenerSpacingTextBox).Text;
				if (obj3 != null)
				{
					goto IL_026d;
				}
			}
			obj3 = "0";
			goto IL_026d;
		}
		List<double> list3 = new List<double>();
		goto IL_0281;
		IL_00cf:
		list_2 = TMGYHbIdqX((string)obj);
		object boltSpacingYTextBox = BoltSpacingYTextBox;
		object obj4;
		if (boltSpacingYTextBox == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = ((System.Windows.Controls.TextBox)boltSpacingYTextBox).Text;
			if (obj4 != null)
			{
				goto IL_00ec;
			}
		}
		obj4 = "200";
		goto IL_00ec;
		IL_0281:
		List<double> list4 = list3;
		bool flag = ((System.Windows.Controls.Primitives.ToggleButton)HasFlangeStiffenerCheckBox)?.IsChecked.GetValueOrDefault() ?? false;
		double num9 = ((!double.TryParse(((System.Windows.Controls.TextBox)FlangeStiffenerThicknessTextBox)?.Text, out var result11) || result11 <= 0.0) ? 10.0 : result11);
		double num10 = ((double.TryParse(((System.Windows.Controls.TextBox)FlangeStiffenerWidthTextBox)?.Text, out var result12) && !(result12 <= 0.0)) ? result12 : 100.0);
		double num11 = ((double.TryParse(((System.Windows.Controls.TextBox)FlangeStiffenerHeightTextBox)?.Text, out var result13) && !(result13 <= 0.0)) ? result13 : 150.0);
		double val4 = ((double.TryParse(((System.Windows.Controls.TextBox)FlangeStiffenerChamferTextBox)?.Text, out var result14) && !(result14 < 0.0)) ? result14 : 15.0);
		double val5 = ((double.TryParse(((System.Windows.Controls.TextBox)FlangeStiffenerOuterChamferXTextBox)?.Text, out var result15) && !(result15 < 0.0)) ? result15 : 0.0);
		double val6 = ((!double.TryParse(((System.Windows.Controls.TextBox)FlangeStiffenerOuterChamferYTextBox)?.Text, out var result16) || result16 < 0.0) ? 0.0 : result16);
		List<double> list5;
		if (!flag)
		{
			list5 = new List<double>();
			goto IL_039b;
		}
		object flangeStiffenerSpacingTextBox = FlangeStiffenerSpacingTextBox;
		object obj5;
		if (flangeStiffenerSpacingTextBox == null)
		{
			obj5 = null;
		}
		else
		{
			obj5 = ((System.Windows.Controls.TextBox)flangeStiffenerSpacingTextBox).Text;
			if (obj5 != null)
			{
				goto IL_16ca;
			}
		}
		obj5 = "0";
		goto IL_16ca;
		IL_026d:
		list3 = aPNYUe1Z93(TMGYHbIdqX((string)obj3)).Distinct().ToList();
		goto IL_0281;
		IL_00ec:
		list_3 = TMGYHbIdqX((string)obj4);
		object boltOutsideSpacingYTextBox = BoltOutsideSpacingYTextBox;
		if (boltOutsideSpacingYTextBox == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = ((System.Windows.Controls.TextBox)boltOutsideSpacingYTextBox).Text;
			if (obj2 != null)
			{
				goto IL_0109;
			}
		}
		obj2 = "0";
		goto IL_0109;
		IL_16ca:
		list5 = aPNYUe1Z93(TMGYHbIdqX((string)obj5)).Distinct().ToList();
		goto IL_039b;
		IL_039b:
		List<double> list6 = list5;
		Model3DGroup model3DGroup = new Model3DGroup
		{
			Children = 
			{
				(Model3D)new AmbientLight(System.Windows.Media.Color.FromRgb(180, 185, 195)),
				(Model3D)new DirectionalLight(System.Windows.Media.Color.FromRgb(100, 105, 115), new Vector3D(-1.0, -1.5, -2.0)),
				(Model3D)new DirectionalLight(System.Windows.Media.Color.FromRgb(70, 75, 85), new Vector3D(1.0, 1.5, 2.0))
			}
		};
		double num12 = ((RangeBase)TransparencySlider)?.Value ?? 0.0;
		byte a = (byte)Math.Max(30, (int)(255.0 * (1.0 - num12 / 100.0)));
		System.Windows.Media.Color color = System.Windows.Media.Color.FromArgb(a, 37, 99, 235);
		System.Windows.Media.Color color_ = System.Windows.Media.Color.FromArgb(a, 51, 65, 85);
		System.Windows.Media.Color color_2 = System.Windows.Media.Color.FromArgb(a, 124, 58, 237);
		System.Windows.Media.Color color_3 = System.Windows.Media.Color.FromArgb(a, 5, 150, 105);
		System.Windows.Media.Color color_4 = System.Windows.Media.Color.FromRgb(217, 119, 6);
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		oXpdTnamxB.Clear();
		XqoYTdSVQt(model3DGroup, meshGeometry3D, (0.0 - num2) / 2.0, num2 / 2.0, (0.0 - num3) / 2.0, num3 / 2.0, 0.0 - num, 0.0, color_);
		if (N9pYYKcarV == null || N9pYYKcarV.Positions.Count <= 0)
		{
			double double_ = 700.0;
			XqoYTdSVQt(model3DGroup, meshGeometry3D, (0.0 - nCgYoFHKyW) / 2.0, nCgYoFHKyW / 2.0, D0sY49j0yN / 2.0 - el8YkfwLJc, D0sY49j0yN / 2.0, 0.0, double_, color);
			XqoYTdSVQt(model3DGroup, meshGeometry3D, (0.0 - nCgYoFHKyW) / 2.0, nCgYoFHKyW / 2.0, (0.0 - D0sY49j0yN) / 2.0, (0.0 - D0sY49j0yN) / 2.0 + el8YkfwLJc, 0.0, double_, color);
			XqoYTdSVQt(model3DGroup, meshGeometry3D, (0.0 - YLLYAs69T9) / 2.0, YLLYAs69T9 / 2.0, (0.0 - D0sY49j0yN) / 2.0 + el8YkfwLJc, D0sY49j0yN / 2.0 - el8YkfwLJc, 0.0, double_, color);
		}
		else
		{
			MaterialGroup materialGroup = new MaterialGroup
			{
				Children = 
				{
					(System.Windows.Media.Media3D.Material)new DiffuseMaterial(new SolidColorBrush(color)),
					(System.Windows.Media.Media3D.Material)new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 40.0)
				}
			};
			GeometryModel3D value = new GeometryModel3D(N9pYYKcarV, materialGroup)
			{
				BackMaterial = materialGroup
			};
			model3DGroup.Children.Add(value);
			if (zDyYdfHJ3N != null && zDyYdfHJ3N.Positions.Count > 0)
			{
				GeometryModel3D value2 = new GeometryModel3D(material: new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(15, 23, 42))), geometry: zDyYdfHJ3N);
				model3DGroup.Children.Add(value2);
			}
		}
		if (num5 && num6 > 0.0 && num7 > 0.0 && num8 > 0.0)
		{
			double num13 = Math.Max(0.0, Math.Min(val, Math.Min(num7, num8) - 5.0));
			double num14 = Math.Max(0.0, Math.Min(val2, num7 - num13 - 5.0));
			double num15 = Math.Max(0.0, Math.Min(val3, num8 - num13 - 5.0));
			Vector3D vector3D_ = new Vector3D(1.0, 0.0, 0.0);
			Vector3D vector3D_2 = new Vector3D(0.0, 0.0, 1.0);
			Vector3D vector3D_3 = new Vector3D(0.0, 1.0, 0.0);
			foreach (double item in list4)
			{
				List<Point> list7 = new List<Point>();
				if (num13 <= 0.0)
				{
					list7.Add(new Point(0.0, 0.0));
				}
				else
				{
					list7.Add(new Point(num13, 0.0));
				}
				list7.Add(new Point(num7, 0.0));
				if (!(num15 <= 0.0))
				{
					list7.Add(new Point(num7, num8 - num15));
				}
				if (num14 <= 0.0)
				{
					if (num15 <= 0.0)
					{
						list7.Add(new Point(num7, num8));
					}
				}
				else
				{
					list7.Add(new Point(num7 - num14, num8));
				}
				list7.Add(new Point(0.0, num8));
				if (num13 > 0.0)
				{
					list7.Add(new Point(0.0, num13));
				}
				Point3D point3D_ = new Point3D(YLLYAs69T9 / 2.0, item, 0.0);
				ENhY3B6Fo1(model3DGroup, meshGeometry3D, list7, num6, point3D_, vector3D_, vector3D_2, vector3D_3, color_2);
				List<Point> list8 = new List<Point>();
				if (num13 <= 0.0)
				{
					list8.Add(new Point(0.0, 0.0));
				}
				else
				{
					list8.Add(new Point(0.0 - num13, 0.0));
				}
				list8.Add(new Point(0.0 - num7, 0.0));
				if (!(num15 <= 0.0))
				{
					list8.Add(new Point(0.0 - num7, num8 - num15));
				}
				if (num14 <= 0.0)
				{
					if (!(num15 > 0.0))
					{
						list8.Add(new Point(0.0 - num7, num8));
					}
				}
				else
				{
					list8.Add(new Point(0.0 - (num7 - num14), num8));
				}
				list8.Add(new Point(0.0, num8));
				if (!(num13 <= 0.0))
				{
					list8.Add(new Point(0.0, num13));
				}
				Point3D point3D_2 = new Point3D((0.0 - YLLYAs69T9) / 2.0, item, 0.0);
				ENhY3B6Fo1(model3DGroup, meshGeometry3D, list8, num6, point3D_2, vector3D_, vector3D_2, vector3D_3, color_2);
			}
		}
		if (flag && num9 > 0.0 && num10 > 0.0 && num11 > 0.0)
		{
			double num16 = Math.Max(0.0, Math.Min(val4, Math.Min(num10, num11) - 5.0));
			double num17 = Math.Max(0.0, Math.Min(val5, num10 - num16 - 5.0));
			double num18 = Math.Max(0.0, Math.Min(val6, num11 - num16 - 5.0));
			Vector3D vector3D_4 = new Vector3D(1.0, 0.0, 0.0);
			Vector3D vector3D_5 = new Vector3D(0.0, 1.0, 0.0);
			Vector3D vector3D_6 = new Vector3D(0.0, 0.0, 1.0);
			Vector3D vector3D_7 = new Vector3D(0.0, -1.0, 0.0);
			Vector3D vector3D_8 = new Vector3D(0.0, 0.0, 1.0);
			foreach (double item2 in list6)
			{
				List<Point> list9 = new List<Point>();
				if (num16 <= 0.0)
				{
					list9.Add(new Point(0.0, 0.0));
				}
				else
				{
					list9.Add(new Point(num16, 0.0));
				}
				list9.Add(new Point(num10, 0.0));
				if (!(num18 <= 0.0))
				{
					list9.Add(new Point(num10, num11 - num18));
				}
				if (num17 <= 0.0)
				{
					if (num18 <= 0.0)
					{
						list9.Add(new Point(num10, num11));
					}
				}
				else
				{
					list9.Add(new Point(num10 - num17, num11));
				}
				list9.Add(new Point(num11 * UPXdsNbJgK, num11));
				if (num16 > 0.0)
				{
					list9.Add(new Point(num16 * UPXdsNbJgK, num16));
				}
				Point3D point3D_3 = new Point3D(item2, D0sY49j0yN / 2.0, 0.0);
				ENhY3B6Fo1(model3DGroup, meshGeometry3D, list9, num9, point3D_3, vector3D_5, vector3D_6, vector3D_4, color_3);
				List<Point> list10 = new List<Point>();
				if (num16 <= 0.0)
				{
					list10.Add(new Point(0.0, 0.0));
				}
				else
				{
					list10.Add(new Point(num16, 0.0));
				}
				list10.Add(new Point(num10, 0.0));
				if (!(num18 <= 0.0))
				{
					list10.Add(new Point(num10, num11 - num18));
				}
				if (num17 <= 0.0)
				{
					if (!(num18 > 0.0))
					{
						list10.Add(new Point(num10, num11));
					}
				}
				else
				{
					list10.Add(new Point(num10 - num17, num11));
				}
				list10.Add(new Point((0.0 - num11) * orcdHH76Hs, num11));
				if (!(num16 <= 0.0))
				{
					list10.Add(new Point((0.0 - num16) * orcdHH76Hs, num16));
				}
				Point3D point3D_4 = new Point3D(item2, (0.0 - D0sY49j0yN) / 2.0, 0.0);
				ENhY3B6Fo1(model3DGroup, meshGeometry3D, list10, num9, point3D_4, vector3D_7, vector3D_8, vector3D_4, color_3);
			}
		}
		double num19 = 12.0;
		foreach (double item3 in list)
		{
			foreach (double item4 in list2)
			{
				FEBYZpdNqW(model3DGroup, meshGeometry3D, item3, item4, 0.0, 35.0, num19 * 1.4, color_4);
				FEBYZpdNqW(model3DGroup, meshGeometry3D, item3, item4, 0.0 - num4, 0.0, num19, color_4);
			}
		}
		bool num20 = ((System.Windows.Controls.Primitives.ToggleButton)ShowDimensionsCheckBox)?.IsChecked.GetValueOrDefault() ?? false;
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		if (num20)
		{
			if (list.Count > 1)
			{
				for (int i = 0; i < list.Count - 1; i++)
				{
					double num21 = list[i];
					double num22 = list[i + 1];
					n4bYNm6FEn(meshGeometry3D2, oXpdTnamxB, new Point3D(num21, (0.0 - num3) / 2.0, 0.0), new Point3D(num22, (0.0 - num3) / 2.0, 0.0), new Vector3D(0.0, -1.0, 0.0), 55.0, $"{num22 - num21:0}");
				}
			}
			n4bYNm6FEn(meshGeometry3D2, oXpdTnamxB, new Point3D((0.0 - num2) / 2.0, (0.0 - num3) / 2.0, 0.0), new Point3D(num2 / 2.0, (0.0 - num3) / 2.0, 0.0), new Vector3D(0.0, -1.0, 0.0), 115.0, $"B = {num2:0}");
			if (list2.Count > 1)
			{
				for (int j = 0; j < list2.Count - 1; j++)
				{
					double num23 = list2[j];
					double num24 = list2[j + 1];
					n4bYNm6FEn(meshGeometry3D2, oXpdTnamxB, new Point3D(num2 / 2.0, num23, 0.0), new Point3D(num2 / 2.0, num24, 0.0), new Vector3D(1.0, 0.0, 0.0), 55.0, $"{num24 - num23:0}");
				}
			}
			n4bYNm6FEn(meshGeometry3D2, oXpdTnamxB, new Point3D(num2 / 2.0, (0.0 - num3) / 2.0, 0.0), new Point3D(num2 / 2.0, num3 / 2.0, 0.0), new Vector3D(1.0, 0.0, 0.0), 115.0, $"L = {num3:0}");
			n4bYNm6FEn(meshGeometry3D2, oXpdTnamxB, new Point3D((0.0 - num2) / 2.0, num3 / 2.0, 0.0 - num), new Point3D((0.0 - num2) / 2.0, num3 / 2.0, 0.0), new Vector3D(-1.0, 0.0, 0.0), 50.0, $"t = {num:0}");
			if (list.Count > 0 && list2.Count > 0)
			{
				n4bYNm6FEn(meshGeometry3D2, oXpdTnamxB, new Point3D(num2 / 2.0, (0.0 - num3) / 2.0, 0.0 - num4), new Point3D(num2 / 2.0, (0.0 - num3) / 2.0, 0.0), new Vector3D(1.0, 0.0, 0.0), 175.0, $"Lneo = {num4:0}");
			}
		}
		if (meshGeometry3D.Positions.Count > 0)
		{
			DiffuseMaterial material = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(15, 23, 42)));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D, material));
		}
		if (meshGeometry3D2.Positions.Count > 0)
		{
			DiffuseMaterial material2 = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248)));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D2, material2));
		}
		cBidRAOWSF.Content = model3DGroup;
		N2gYDE6NHK();
	}

	private void MiKYJgYt8f()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null || WT7dPmX88E == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
		double actualWidth = ((FrameworkElement)PreviewCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)PreviewCanvas).ActualHeight;
		if (actualWidth <= 0.0 || actualHeight <= 0.0)
		{
			return;
		}
		bool bool_ = ((System.Windows.Controls.Primitives.ToggleButton)HasWebStiffenerCheckBox)?.IsChecked.GetValueOrDefault() ?? false;
		bool bool_2 = ((System.Windows.Controls.Primitives.ToggleButton)HasFlangeStiffenerCheckBox)?.IsChecked.GetValueOrDefault() ?? false;
		kBnYPgnb5m((Canvas)PreviewCanvas, bool_, bool_2);
		object showDimensionsCheckBox = ShowDimensionsCheckBox;
		if (showDimensionsCheckBox == null || ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox).IsChecked != true)
		{
			return;
		}
		foreach (ConnectionPreviewDimension item in oXpdTnamxB)
		{
			System.Windows.Point? val = vKAYjwoknT(item.Point3D, WT7dPmX88E, actualWidth, actualHeight);
			System.Windows.Point? val2 = vKAYjwoknT(item.P1, WT7dPmX88E, actualWidth, actualHeight);
			System.Windows.Point? val3 = vKAYjwoknT(item.P2, WT7dPmX88E, actualWidth, actualHeight);
			if (!val.HasValue || !val2.HasValue || !val3.HasValue)
			{
				continue;
			}
			Point value = val3.Value;
			double x = value.X;
			value = val2.Value;
			double num = x - value.X;
			value = val3.Value;
			double y = value.Y;
			value = val2.Value;
			double num2 = y - value.Y;
			double num3 = Math.Atan2(num2, num) * 180.0 / Math.PI;
			if (num3 <= 90.0)
			{
				if (num3 < -90.0)
				{
					num3 += 180.0;
				}
			}
			else
			{
				num3 -= 180.0;
			}
			double num4 = Math.Sqrt(num * num + num2 * num2);
			double num5 = 0.0;
			double num6 = -1.0;
			if (num4 > 0.001)
			{
				num5 = (0.0 - num2) / num4;
				num6 = num / num4;
				if (num6 > 0.0)
				{
					num5 = 0.0 - num5;
					num6 = 0.0 - num6;
				}
			}
			double num7 = 9.0;
			value = val.Value;
			double num8 = value.X + num5 * num7;
			value = val.Value;
			double num9 = value.Y + num6 * num7;
			TextBlock textBlock = new TextBlock
			{
				Text = item.Text,
				FontSize = 11.0,
				FontWeight = FontWeights.SemiBold,
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue)),
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = new RotateTransform(num3)
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			Size desiredSize = textBlock.DesiredSize;
			double width = desiredSize.Width;
			desiredSize = textBlock.DesiredSize;
			double height = desiredSize.Height;
			Canvas.SetLeft(textBlock, num8 - width / 2.0);
			Canvas.SetTop(textBlock, num9 - height / 2.0);
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(textBlock);
		}
	}

	private void N2gYDE6NHK()
	{
		if (WT7dPmX88E != null)
		{
			double num = pVgdxFrT2S * Math.PI / 180.0;
			double num2 = U7edm80eCF * Math.PI / 180.0;
			double x = (0.0 - Math.Cos(num2)) * Math.Cos(num);
			double y = (0.0 - Math.Cos(num2)) * Math.Sin(num);
			double z = 0.0 - Math.Sin(num2);
			Vector3D vector3D = new Vector3D(x, y, z);
			vector3D.Normalize();
			Point3D position = new Point3D(SlpdNXgtgS, tHRdcVFuxl, 150.0) - vector3D * vxddjIPWBI;
			((ProjectionCamera)WT7dPmX88E).Position = position;
			((ProjectionCamera)WT7dPmX88E).LookDirection = vector3D;
			((ProjectionCamera)WT7dPmX88E).UpDirection = new Vector3D(0.0, 0.0, 1.0);
			((OrthographicCamera)WT7dPmX88E).Width = vxddjIPWBI * 0.9;
			((ProjectionCamera)WT7dPmX88E).NearPlaneDistance = 1.0;
			((ProjectionCamera)WT7dPmX88E).FarPlaneDistance = 10000.0;
			MiKYJgYt8f();
		}
	}

	private void uRgYb74nYW(object sender, MouseWheelEventArgs e)
	{
		double num = ((e.Delta <= 0) ? 1.1 : 0.9);
		vxddjIPWBI = Math.Max(200.0, Math.Min(10000.0, vxddjIPWBI * num));
		N2gYDE6NHK();
	}

	private void MZ1Yvnt89G(object sender, MouseButtonEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		cREdM9GsqG = e.GetPosition(this);
		bB2d9Jyynu = true;
		(sender as UIElement)?.CaptureMouse();
	}

	private void PL2YBnky5P(object sender, MouseButtonEventArgs e)
	{
		bB2d9Jyynu = false;
		(sender as UIElement)?.ReleaseMouseCapture();
	}

	private void DXsYG0QEcU(object sender, MouseEventArgs e)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (bB2d9Jyynu)
		{
			Point position = e.GetPosition(this);
			double num = position.X - cREdM9GsqG.X;
			double num2 = position.Y - cREdM9GsqG.Y;
			cREdM9GsqG = position;
			if (Keyboard.IsKeyDown((Key)118) || Keyboard.IsKeyDown((Key)119) || e.MiddleButton == MouseButtonState.Pressed)
			{
				SlpdNXgtgS -= num * 1.5;
				tHRdcVFuxl += num2 * 1.5;
			}
			else
			{
				pVgdxFrT2S = (pVgdxFrT2S + num * 0.5) % 360.0;
				U7edm80eCF = Math.Max(-85.0, Math.Min(85.0, U7edm80eCF - num2 * 0.5));
			}
			N2gYDE6NHK();
		}
	}

	private void Input_TextChanged(object sender, TextChangedEventArgs e)
	{
		tkoYRDNfks();
	}

	private void aAmYhbF4vU(object sender, SelectionChangedEventArgs e)
	{
		if (agDdlrqk4P)
		{
			if (sender == BoltStandardComboBox)
			{
				pAMYwQS4Jn();
			}
			tkoYRDNfks();
		}
	}

	private void pAMYwQS4Jn()
	{
		if (!agDdlrqk4P || A8ddZvsZio || BoltStandardComboBox == null || BoltDiameterComboBox == null)
		{
			return;
		}
		ComboBoxItem obj = ((Selector)BoltStandardComboBox).SelectedItem as ComboBoxItem;
		object obj2;
		if (obj != null)
		{
			object content = obj.Content;
			if (content != null)
			{
				obj2 = content.ToString();
				if (obj2 != null)
				{
					goto IL_003d;
				}
			}
			else
			{
				obj2 = null;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "DIN 7990";
		goto IL_003d;
		IL_0068:
		object obj3;
		string text = (string)obj3;
		A8ddZvsZio = true;
		string text2;
		try
		{
			((ItemsControl)BoltDiameterComboBox).Items.Clear();
			List<string> list = new List<string>();
			if (text2 == "AnchorM")
			{
				list.AddRange(new string[5] { "M16", "M20", "M24", "M30", "M36" });
			}
			else if (!(text2 == "Anchor"))
			{
				list.AddRange(new string[7] { "M16", "M20", "M22", "M24", "M27", "M30", "M36" });
			}
			else
			{
				list.AddRange(new string[5] { "M16", "M20", "M24", "M27", "M30" });
			}
			foreach (string item in list)
			{
				((ItemsControl)BoltDiameterComboBox).Items.Add(new ComboBoxItem
				{
					Content = item
				});
			}
			bool flag = false;
			for (int i = 0; i < ((ItemsControl)BoltDiameterComboBox).Items.Count; i++)
			{
				if ((((ItemsControl)BoltDiameterComboBox).Items[i] as ComboBoxItem)?.Content?.ToString() == text)
				{
					((Selector)BoltDiameterComboBox).SelectedIndex = i;
					flag = true;
					break;
				}
			}
			if (!flag && ((ItemsControl)BoltDiameterComboBox).Items.Count > 0)
			{
				((Selector)BoltDiameterComboBox).SelectedIndex = 0;
			}
			return;
		}
		finally
		{
			A8ddZvsZio = false;
		}
		IL_003d:
		text2 = (string)obj2;
		ComboBoxItem obj4 = ((Selector)BoltDiameterComboBox).SelectedItem as ComboBoxItem;
		if (obj4 != null)
		{
			object content2 = obj4.Content;
			if (content2 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = content2.ToString();
				if (obj3 != null)
				{
					goto IL_0068;
				}
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "M20";
		goto IL_0068;
	}

	private void mWwYQlSFYm(object sender, RoutedEventArgs e)
	{
		if (agDdlrqk4P)
		{
			if (WebStiffenerGrid != null)
			{
				((UIElement)WebStiffenerGrid).Visibility = ((((System.Windows.Controls.Primitives.ToggleButton)HasWebStiffenerCheckBox).IsChecked != true) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			}
			if (FlangeStiffenerGrid != null)
			{
				((UIElement)FlangeStiffenerGrid).Visibility = ((((System.Windows.Controls.Primitives.ToggleButton)HasFlangeStiffenerCheckBox).IsChecked != true) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			}
			tkoYRDNfks();
		}
	}

	private void iBSY6eEltj(object sender, SizeChangedEventArgs e)
	{
		tkoYRDNfks();
	}

	private void C1vYr7hv2E(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void d5uYXOghgW(object sender, RoutedEventArgs e)
	{
		snDYVGUUvV();
	}

	private void y3vY0D9wTp()
	{
		try
		{
			SteelColumnBaseConfig steelColumnBaseConfig = SteelColumnBaseConfigStorage.Oc9Ts4xVH2C((Element)XbGYEvecgw);
			if (steelColumnBaseConfig == null)
			{
				steelColumnBaseConfig = SteelColumnBaseConfigStorage.QsaTsAarjus();
			}
			if (steelColumnBaseConfig != null)
			{
				XAxY2ENwia(steelColumnBaseConfig);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load cau hinh: ", ex);
		}
	}

	private void XAxY2ENwia(SteelColumnBaseConfig steelColumnBaseConfig_0)
	{
		if (steelColumnBaseConfig_0 == null)
		{
			return;
		}
		try
		{
			HCLd3iDjSi = true;
			((System.Windows.Controls.TextBox)PlateThicknessTextBox).Text = steelColumnBaseConfig_0.PlateThickness.ToString();
			((System.Windows.Controls.TextBox)PlateWidthTextBox).Text = steelColumnBaseConfig_0.PlateWidth.ToString();
			((System.Windows.Controls.TextBox)PlateLengthTextBox).Text = steelColumnBaseConfig_0.PlateLength.ToString();
			((System.Windows.Controls.Primitives.ToggleButton)CutGeometryCheckBox).IsChecked = steelColumnBaseConfig_0.IsCutGeometry;
			gxSY8aZGSj((System.Windows.Controls.ComboBox)BoltStandardComboBox, steelColumnBaseConfig_0.BoltStandard);
			gxSY8aZGSj((System.Windows.Controls.ComboBox)BoltGradeComboBox, steelColumnBaseConfig_0.BoltGrade);
			gxSY8aZGSj((System.Windows.Controls.ComboBox)BoltDiameterComboBox, steelColumnBaseConfig_0.BoltDiameter);
			((System.Windows.Controls.TextBox)BoltLengthTextBox).Text = ((steelColumnBaseConfig_0.BoltLength <= 0.0) ? "500" : steelColumnBaseConfig_0.BoltLength.ToString());
			((System.Windows.Controls.TextBox)BoltSpacingXTextBox).Text = steelColumnBaseConfig_0.BoltSpacingXText;
			((System.Windows.Controls.TextBox)BoltSpacingYTextBox).Text = steelColumnBaseConfig_0.BoltSpacingYText;
			((System.Windows.Controls.TextBox)BoltOutsideSpacingYTextBox).Text = steelColumnBaseConfig_0.BoltOutsideSpacingYText;
			((System.Windows.Controls.TextBox)WeldSizeTextBox).Text = steelColumnBaseConfig_0.WeldSize.ToString();
			((System.Windows.Controls.Primitives.ToggleButton)HasWebStiffenerCheckBox).IsChecked = steelColumnBaseConfig_0.HasWebStiffener;
			((System.Windows.Controls.TextBox)WebStiffenerThicknessTextBox).Text = steelColumnBaseConfig_0.WebStiffenerThickness.ToString();
			((System.Windows.Controls.TextBox)WebStiffenerWidthTextBox).Text = steelColumnBaseConfig_0.WebStiffenerWidth.ToString();
			((System.Windows.Controls.TextBox)WebStiffenerHeightTextBox).Text = steelColumnBaseConfig_0.WebStiffenerHeight.ToString();
			((System.Windows.Controls.TextBox)WebStiffenerSpacingTextBox).Text = steelColumnBaseConfig_0.WebStiffenerSpacingText;
			((System.Windows.Controls.TextBox)WebStiffenerChamferTextBox).Text = steelColumnBaseConfig_0.WebStiffenerChamfer.ToString();
			((System.Windows.Controls.TextBox)WebStiffenerOuterChamferXTextBox).Text = steelColumnBaseConfig_0.WebStiffenerOuterChamferX.ToString();
			((System.Windows.Controls.TextBox)WebStiffenerOuterChamferYTextBox).Text = steelColumnBaseConfig_0.WebStiffenerOuterChamferY.ToString();
			((System.Windows.Controls.Primitives.ToggleButton)HasFlangeStiffenerCheckBox).IsChecked = steelColumnBaseConfig_0.HasFlangeStiffener;
			((System.Windows.Controls.TextBox)FlangeStiffenerThicknessTextBox).Text = steelColumnBaseConfig_0.FlangeStiffenerThickness.ToString();
			((System.Windows.Controls.TextBox)FlangeStiffenerWidthTextBox).Text = steelColumnBaseConfig_0.FlangeStiffenerWidth.ToString();
			((System.Windows.Controls.TextBox)FlangeStiffenerHeightTextBox).Text = steelColumnBaseConfig_0.FlangeStiffenerHeight.ToString();
			((System.Windows.Controls.TextBox)FlangeStiffenerSpacingTextBox).Text = steelColumnBaseConfig_0.FlangeStiffenerSpacingText;
			((System.Windows.Controls.TextBox)FlangeStiffenerChamferTextBox).Text = steelColumnBaseConfig_0.FlangeStiffenerChamfer.ToString();
			((System.Windows.Controls.TextBox)FlangeStiffenerOuterChamferXTextBox).Text = steelColumnBaseConfig_0.FlangeStiffenerOuterChamferX.ToString();
			((System.Windows.Controls.TextBox)FlangeStiffenerOuterChamferYTextBox).Text = steelColumnBaseConfig_0.FlangeStiffenerOuterChamferY.ToString();
			List<double> source = TMGYHbIdqX(steelColumnBaseConfig_0.BoltSpacingXText);
			List<double> list_ = TMGYHbIdqX(steelColumnBaseConfig_0.BoltSpacingYText);
			List<double> list_2 = TMGYHbIdqX(steelColumnBaseConfig_0.BoltOutsideSpacingYText);
			List<double> list = bMEYLSEkZl(list_, list_2);
			double num = source.Sum();
			double a = (steelColumnBaseConfig_0.PlateWidth - num) / 2.0;
			((System.Windows.Controls.TextBox)BoltEdgeXTextBox).Text = Math.Round(a).ToString();
			double num2 = 0.0;
			if (list.Count > 1)
			{
				num2 = list[list.Count - 1] - list[0];
			}
			double a2 = (steelColumnBaseConfig_0.PlateLength - num2) / 2.0;
			((System.Windows.Controls.TextBox)BoltEdgeYTextBox).Text = Math.Round(a2).ToString();
			mWwYQlSFYm(null, null);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi dien thong so len UI: ", ex);
		}
		finally
		{
			HCLd3iDjSi = false;
		}
	}

	private SteelColumnBaseConfig mu6YfRPlnb()
	{
		try
		{
			double result2;
			double result3;
			double result4;
			double result5;
			object obj2;
			if (double.TryParse(((System.Windows.Controls.TextBox)PlateThicknessTextBox).Text, out var result) && result > 0.0)
			{
				if (!double.TryParse(((System.Windows.Controls.TextBox)PlateWidthTextBox).Text, out result2) || !(result2 > 0.0))
				{
					TaskDialog.Show("Loi", "Chieu rong ban ma phai la so duong.");
					return null;
				}
				if (!double.TryParse(((System.Windows.Controls.TextBox)PlateLengthTextBox).Text, out result3) || result3 <= 0.0)
				{
					TaskDialog.Show("Loi", "Chieu dai ban ma phai la so duong.");
					return null;
				}
				if (!double.TryParse(((System.Windows.Controls.TextBox)WeldSizeTextBox).Text, out result4) || !(result4 >= 0.0))
				{
					TaskDialog.Show("Loi", "Chieu day duong han khong hop le.");
					return null;
				}
				if (double.TryParse(((System.Windows.Controls.TextBox)BoltLengthTextBox).Text, out result5) && result5 > 0.0)
				{
					ComboBoxItem obj = ((Selector)BoltStandardComboBox).SelectedItem as ComboBoxItem;
					if (obj == null)
					{
						obj2 = null;
					}
					else
					{
						object content = obj.Content;
						if (content != null)
						{
							obj2 = content.ToString();
							if (obj2 != null)
							{
								goto IL_055c;
							}
						}
						else
						{
							obj2 = null;
						}
					}
					obj2 = "DIN 7990";
					goto IL_055c;
				}
				TaskDialog.Show("Loi", "Chieu dai bu long phai la so duong.");
				return null;
			}
			TaskDialog.Show("Loi", "Chieu day ban ma phai la so duong.");
			return null;
			IL_059e:
			object obj3;
			string text = (string)obj3;
			string text2;
			if (text2 == "AnchorM")
			{
				if (text != "M16" && text != "M20" && text != "M24" && text != "M30" && text != "M36")
				{
					TaskDialog.Show("Loi", "Tieu chuan 'AnchorM' (Anchors L - PN) khong ho tro duong kinh " + text + ".\nVui long chon cac duong kinh hop le: M16, M20, M24, M30, M36.");
					return null;
				}
			}
			else if (text2 == "Anchor" && text != "M16" && text != "M20" && text != "M24" && text != "M27" && text != "M30")
			{
				TaskDialog.Show("Loi", "Tieu chuan 'Anchor' (US Hooked Anchors) khong ho tro duong kinh " + text + ".\nVui long chon cac duong kinh hop le: M16, M20, M24, M27, M30.");
				return null;
			}
			bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)HasWebStiffenerCheckBox).IsChecked == true;
			double result6 = 0.0;
			double result7 = 0.0;
			double result8 = 0.0;
			double result9 = 0.0;
			double result10 = 0.0;
			double result11 = 0.0;
			if (valueOrDefault)
			{
				if (!double.TryParse(((System.Windows.Controls.TextBox)WebStiffenerThicknessTextBox).Text, out result6) || !(result6 > 0.0))
				{
					TaskDialog.Show("Loi", "Chieu day gia cuong ban bung phai la so duong.");
					return null;
				}
				if (!double.TryParse(((System.Windows.Controls.TextBox)WebStiffenerWidthTextBox).Text, out result7) || !(result7 > 0.0))
				{
					TaskDialog.Show("Loi", "Chieu rong gia cuong ban bung phai la so duong.");
					return null;
				}
				if (!double.TryParse(((System.Windows.Controls.TextBox)WebStiffenerHeightTextBox).Text, out result8) || !(result8 > 0.0))
				{
					TaskDialog.Show("Loi", "Chieu cao gia cuong ban bung phai la so duong.");
					return null;
				}
				double.TryParse(((System.Windows.Controls.TextBox)WebStiffenerChamferTextBox).Text, out result9);
				double.TryParse(((System.Windows.Controls.TextBox)WebStiffenerOuterChamferXTextBox).Text, out result10);
				double.TryParse(((System.Windows.Controls.TextBox)WebStiffenerOuterChamferYTextBox).Text, out result11);
			}
			bool valueOrDefault2 = ((System.Windows.Controls.Primitives.ToggleButton)HasFlangeStiffenerCheckBox).IsChecked == true;
			double result12 = 0.0;
			double result13 = 0.0;
			double result14 = 0.0;
			double result15 = 0.0;
			double result16 = 0.0;
			double result17 = 0.0;
			if (valueOrDefault2)
			{
				if (!double.TryParse(((System.Windows.Controls.TextBox)FlangeStiffenerThicknessTextBox).Text, out result12) || !(result12 > 0.0))
				{
					TaskDialog.Show("Loi", "Chieu day gia cuong ban canh phai la so duong.");
					return null;
				}
				if (!double.TryParse(((System.Windows.Controls.TextBox)FlangeStiffenerWidthTextBox).Text, out result13) || result13 <= 0.0)
				{
					TaskDialog.Show("Loi", "Chieu rong gia cuong ban canh phai la so duong.");
					return null;
				}
				if (!double.TryParse(((System.Windows.Controls.TextBox)FlangeStiffenerHeightTextBox).Text, out result14) || !(result14 > 0.0))
				{
					TaskDialog.Show("Loi", "Chieu cao gia cuong ban canh phai la so duong.");
					return null;
				}
				double.TryParse(((System.Windows.Controls.TextBox)FlangeStiffenerChamferTextBox).Text, out result15);
				double.TryParse(((System.Windows.Controls.TextBox)FlangeStiffenerOuterChamferXTextBox).Text, out result16);
				double.TryParse(((System.Windows.Controls.TextBox)FlangeStiffenerOuterChamferYTextBox).Text, out result17);
			}
			SteelColumnBaseConfig steelColumnBaseConfig = new SteelColumnBaseConfig();
			object xbGYEvecgw = XbGYEvecgw;
			object obj4;
			if (xbGYEvecgw != null)
			{
				obj4 = ((Element)xbGYEvecgw).Id.ToString();
				if (obj4 != null)
				{
					goto IL_0104;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = "";
			goto IL_0104;
			IL_0104:
			steelColumnBaseConfig.ColumnId = (string)obj4;
			steelColumnBaseConfig.PlateThickness = result;
			steelColumnBaseConfig.PlateWidth = result2;
			steelColumnBaseConfig.PlateLength = result3;
			steelColumnBaseConfig.IsCutGeometry = ((System.Windows.Controls.Primitives.ToggleButton)CutGeometryCheckBox).IsChecked ?? true;
			steelColumnBaseConfig.BoltStandard = text2;
			string boltGrade;
			steelColumnBaseConfig.BoltGrade = boltGrade;
			steelColumnBaseConfig.BoltDiameter = text;
			steelColumnBaseConfig.BoltLength = result5;
			steelColumnBaseConfig.BoltSpacingXText = ((System.Windows.Controls.TextBox)BoltSpacingXTextBox).Text;
			steelColumnBaseConfig.BoltSpacingYText = ((System.Windows.Controls.TextBox)BoltSpacingYTextBox).Text;
			steelColumnBaseConfig.BoltOutsideSpacingYText = ((System.Windows.Controls.TextBox)BoltOutsideSpacingYTextBox).Text;
			steelColumnBaseConfig.WeldSize = result4;
			steelColumnBaseConfig.HasWebStiffener = valueOrDefault;
			steelColumnBaseConfig.WebStiffenerThickness = result6;
			steelColumnBaseConfig.WebStiffenerWidth = result7;
			steelColumnBaseConfig.WebStiffenerHeight = result8;
			steelColumnBaseConfig.WebStiffenerSpacingText = ((System.Windows.Controls.TextBox)WebStiffenerSpacingTextBox).Text;
			steelColumnBaseConfig.WebStiffenerChamfer = result9;
			steelColumnBaseConfig.WebStiffenerOuterChamferX = result10;
			steelColumnBaseConfig.WebStiffenerOuterChamferY = result11;
			steelColumnBaseConfig.HasFlangeStiffener = valueOrDefault2;
			steelColumnBaseConfig.FlangeStiffenerThickness = result12;
			steelColumnBaseConfig.FlangeStiffenerWidth = result13;
			steelColumnBaseConfig.FlangeStiffenerHeight = result14;
			steelColumnBaseConfig.FlangeStiffenerSpacingText = ((System.Windows.Controls.TextBox)FlangeStiffenerSpacingTextBox).Text;
			steelColumnBaseConfig.FlangeStiffenerChamfer = result15;
			steelColumnBaseConfig.FlangeStiffenerOuterChamferX = result16;
			steelColumnBaseConfig.FlangeStiffenerOuterChamferY = result17;
			return steelColumnBaseConfig;
			IL_055c:
			text2 = (string)obj2;
			ComboBoxItem obj5 = ((Selector)BoltGradeComboBox).SelectedItem as ComboBoxItem;
			object obj6;
			if (obj5 == null)
			{
				obj6 = null;
			}
			else
			{
				object content2 = obj5.Content;
				if (content2 != null)
				{
					obj6 = content2.ToString();
					if (obj6 != null)
					{
						goto IL_057d;
					}
				}
				else
				{
					obj6 = null;
				}
			}
			obj6 = "8.8";
			goto IL_057d;
			IL_057d:
			boltGrade = (string)obj6;
			ComboBoxItem obj7 = ((Selector)BoltDiameterComboBox).SelectedItem as ComboBoxItem;
			if (obj7 == null)
			{
				obj3 = null;
			}
			else
			{
				object content3 = obj7.Content;
				if (content3 != null)
				{
					obj3 = content3.ToString();
					if (obj3 != null)
					{
						goto IL_059e;
					}
				}
				else
				{
					obj3 = null;
				}
			}
			obj3 = "M20";
			goto IL_059e;
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", "Loi doc thong so UI: " + ex.Message);
			return null;
		}
	}

	private void KL5YI2HYfm()
	{
		HCLd3iDjSi = true;
		try
		{
			((ItemsControl)PresetComboBox).Items.Clear();
			foreach (string item in SteelColumnBaseConfigStorage.SrfTstgW48g())
			{
				((ItemsControl)PresetComboBox).Items.Add(item);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi refresh danh sach preset: ", ex);
		}
		finally
		{
			HCLd3iDjSi = false;
		}
	}

	private void qlQYylZkxL(object sender, SelectionChangedEventArgs e)
	{
		if (HCLd3iDjSi)
		{
			return;
		}
		string text = ((Selector)PresetComboBox).SelectedItem as string;
		if (!string.IsNullOrEmpty(text))
		{
			SteelColumnBaseConfig steelColumnBaseConfig = SteelColumnBaseConfigStorage.LGSTspDHXEs(text);
			if (steelColumnBaseConfig != null)
			{
				XAxY2ENwia(steelColumnBaseConfig);
				tkoYRDNfks();
			}
		}
	}

	private void Hc5YSVgn01(object sender, RoutedEventArgs e)
	{
		string text = NewPresetNameTextBox.Text;
		object obj;
		if (text == null)
		{
			obj = null;
		}
		else
		{
			obj = text.Trim();
			if (obj != null)
			{
				goto IL_0019;
			}
		}
		obj = "";
		goto IL_0019;
		IL_0019:
		string text2 = (string)obj;
		if (string.IsNullOrEmpty(text2))
		{
			TaskDialog.Show("Loi", "Vui long nhap ten mau thiet lap de luu.");
			return;
		}
		SteelColumnBaseConfig steelColumnBaseConfig = mu6YfRPlnb();
		if (steelColumnBaseConfig != null)
		{
			SteelColumnBaseConfigStorage.dWmTsYG13Uo(text2, steelColumnBaseConfig);
			KL5YI2HYfm();
			HCLd3iDjSi = true;
			((Selector)PresetComboBox).SelectedItem = text2;
			HCLd3iDjSi = false;
			NewPresetNameTextBox.Text = "";
			TaskDialog.Show("Thanh Cong", "Da luu mau thiet lap '" + text2 + "' thanh cong!");
		}
	}

	private void lM2YWAVrNU(object sender, RoutedEventArgs e)
	{
		string text = ((Selector)PresetComboBox).SelectedItem as string;
		if (string.IsNullOrEmpty(text))
		{
			TaskDialog.Show("Thong Bao", "Vui long chon mau thiet lap can xoa.");
			return;
		}
		SteelColumnBaseConfigStorage.Gm5Tsd3o8jE(text);
		KL5YI2HYfm();
		TaskDialog.Show("Thanh Cong", "Da xoa mau thiet lap '" + text + "'!");
	}

	private void gxSY8aZGSj(System.Windows.Controls.ComboBox comboBox_0, string string_0)
	{
		if (comboBox_0 == null || string.IsNullOrEmpty(string_0))
		{
			return;
		}
		foreach (ComboBoxItem item in (IEnumerable)comboBox_0.Items)
		{
			if (item.Content?.ToString() == string_0)
			{
				comboBox_0.SelectedItem = item;
				break;
			}
		}
	}

	private void vpWY5b2OE4(object sender, RoutedEventArgs e)
	{
		try
		{
			UIDocument activeUIDocument = hQLYODpuuu.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return;
			}
			Hide();
			FamilyInstance familyInstance = null;
			try
			{
				SelectionPromptBanner.Show("Sao Chép Mẫu", "Chon cot thep co lien ket (Structural Column) de sao chep thong so...");
				Autodesk.Revit.DB.Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new SteelColumnBaseSelectionFilter(), "Chon cot thep co lien ket.");
				if (reference != null)
				{
					familyInstance = activeUIDocument.Document.GetElement(reference) as FamilyInstance;
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (familyInstance != null)
			{
				SteelColumnBaseConfig steelColumnBaseConfig = SteelColumnBaseConfigStorage.Oc9Ts4xVH2C(familyInstance);
				if (steelColumnBaseConfig == null)
				{
					TaskDialog.Show("Thong Bao", "Cot duoc chon khong chua thong tin cau hinh lien ket nao.");
				}
				else
				{
					XAxY2ENwia(steelColumnBaseConfig);
					tkoYRDNfks();
					TaskDialog.Show("Thanh Cong", "Da sao chep thong so tu lien ket duoc chon!");
				}
			}
			Show();
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Loi", "Co loi khi sao chep thong so: " + ex2.Message);
			Show();
		}
	}

	private void G6TYuiKhkA(object sender, RoutedEventArgs e)
	{
		try
		{
			SteelColumnBaseConfig aj7TkSOoyFo = mu6YfRPlnb();
			if (aj7TkSOoyFo == null)
			{
				return;
			}
			double IHVTkWxE6yR = double.Parse(aj7TkSOoyFo.BoltDiameter.Replace("M", ""));
			List<double> eEJTk80N5Uv = TMGYHbIdqX(aj7TkSOoyFo.BoltSpacingXText);
			List<double> list_ = TMGYHbIdqX(aj7TkSOoyFo.BoltSpacingYText);
			List<double> list_2 = TMGYHbIdqX(aj7TkSOoyFo.BoltOutsideSpacingYText);
			List<double> list = bMEYLSEkZl(list_, list_2);
			List<double> igaTk5ias7H = new List<double>();
			for (int i = 0; i < list.Count - 1; i++)
			{
				igaTk5ias7H.Add(list[i + 1] - list[i]);
			}
			List<double> laiTku51PF6 = ((!aj7TkSOoyFo.HasWebStiffener) ? new List<double>() : aPNYUe1Z93(TMGYHbIdqX(aj7TkSOoyFo.WebStiffenerSpacingText)).Distinct().ToList());
			List<double> GesTk13Dd3x = ((!aj7TkSOoyFo.HasFlangeStiffener) ? new List<double>() : aPNYUe1Z93(TMGYHbIdqX(aj7TkSOoyFo.FlangeStiffenerSpacingText)).Distinct().ToList());
			List<string> vVbTk7xCL2f = null;
			SteelColumnBaseConfig steelColumnBaseConfig = SteelColumnBaseConfigStorage.Oc9Ts4xVH2C((Element)XbGYEvecgw);
			if (steelColumnBaseConfig != null)
			{
				vVbTk7xCL2f = steelColumnBaseConfig.CreatedHandles;
			}
			eiDYaRhgix.NEKcEFjtnc((UIApplication app) =>
			{
				if (!SteelColumnBaseService.ysBslbhiA4C(app.ActiveUIDocument.Document, XbGYEvecgw, aj7TkSOoyFo.PlateThickness, aj7TkSOoyFo.PlateWidth, aj7TkSOoyFo.PlateLength, aj7TkSOoyFo.BoltStandard, aj7TkSOoyFo.BoltGrade, IHVTkWxE6yR, aj7TkSOoyFo.BoltLength, eEJTk80N5Uv, igaTk5ias7H, aj7TkSOoyFo.WeldSize, aj7TkSOoyFo.HasWebStiffener, aj7TkSOoyFo.WebStiffenerThickness, aj7TkSOoyFo.WebStiffenerWidth, aj7TkSOoyFo.WebStiffenerHeight, laiTku51PF6, aj7TkSOoyFo.WebStiffenerChamfer, aj7TkSOoyFo.WebStiffenerOuterChamferX, aj7TkSOoyFo.WebStiffenerOuterChamferY, aj7TkSOoyFo.HasFlangeStiffener, aj7TkSOoyFo.FlangeStiffenerThickness, aj7TkSOoyFo.FlangeStiffenerWidth, aj7TkSOoyFo.FlangeStiffenerHeight, GesTk13Dd3x, aj7TkSOoyFo.FlangeStiffenerChamfer, aj7TkSOoyFo.FlangeStiffenerOuterChamferX, aj7TkSOoyFo.FlangeStiffenerOuterChamferY, aj7TkSOoyFo.IsCutGeometry, vVbTk7xCL2f, out var list_3))
				{
					string text = SteelColumnBaseService.LastErrorMessage;
					if (string.IsNullOrEmpty(text))
					{
						text = "Loi he thong hoac loi Advance Steel khong xac dinh.";
					}
					TaskDialog.Show("Loi", "Loi khi dung hinh lien ket chan cot:\n\n" + text);
				}
				else
				{
					aj7TkSOoyFo.CreatedHandles = list_3;
					aj7TkSOoyFo.ColumnId = ((Element)XbGYEvecgw).Id.ToString();
					SteelColumnBaseConfigStorage.X54TsEO0TBM((Element)XbGYEvecgw, aj7TkSOoyFo);
					SteelColumnBaseConfigStorage.wgfTskMKtgx(aj7TkSOoyFo);
					TaskDialog.Show("Thanh Cong", "Da tao mo hinh lien ket chan cot thep thanh cong!");
					Close();
				}
			});
			NqmYKrXOUx.Raise();
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", "Co loi xay ra: " + ex.Message);
		}
	}

	private void ngsY1pwAZC(object sender, RoutedEventArgs e)
	{
		try
		{
			SteelColumnBaseConfig fX2Tkad0wSV = mu6YfRPlnb();
			if (fX2Tkad0wSV == null)
			{
				return;
			}
			UIDocument activeUIDocument = hQLYODpuuu.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return;
			}
			Hide();
			IList<Autodesk.Revit.DB.Reference> W0CTkgGMheD = null;
			try
			{
				SelectionPromptBanner.Show("Dung Hang Loat", "Quet chon cac cot thep tren man hinh...");
				W0CTkgGMheD = activeUIDocument.Selection.PickObjects(ObjectType.Element, new SteelColumnBaseSelectionFilter(), "Quet chon cac cot thep.");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (W0CTkgGMheD != null && W0CTkgGMheD.Count != 0)
			{
				double zKtTkKS8uIH = double.Parse(fX2Tkad0wSV.BoltDiameter.Replace("M", ""));
				List<double> mecTkEnL8xr = TMGYHbIdqX(fX2Tkad0wSV.BoltSpacingXText);
				List<double> list_ = TMGYHbIdqX(fX2Tkad0wSV.BoltSpacingYText);
				List<double> list_2 = TMGYHbIdqX(fX2Tkad0wSV.BoltOutsideSpacingYText);
				List<double> list = bMEYLSEkZl(list_, list_2);
				List<double> iVgTk4xoutw = new List<double>();
				for (int i = 0; i < list.Count - 1; i++)
				{
					iVgTk4xoutw.Add(list[i + 1] - list[i]);
				}
				List<double> qG8TkoFiUnV = ((!fX2Tkad0wSV.HasWebStiffener) ? new List<double>() : aPNYUe1Z93(TMGYHbIdqX(fX2Tkad0wSV.WebStiffenerSpacingText)).Distinct().ToList());
				List<double> DljTkkdwI4j = (fX2Tkad0wSV.HasFlangeStiffener ? aPNYUe1Z93(TMGYHbIdqX(fX2Tkad0wSV.FlangeStiffenerSpacingText)).Distinct().ToList() : new List<double>());
				eiDYaRhgix.NEKcEFjtnc((UIApplication app) =>
				{
					Document document = app.ActiveUIDocument.Document;
					int num = 0;
					int num2 = 0;
					List<string> list2 = new List<string>();
					foreach (Autodesk.Revit.DB.Reference item in W0CTkgGMheD)
					{
						if (document.GetElement(item) is FamilyInstance familyInstance)
						{
							try
							{
								List<string> list_3 = null;
								SteelColumnBaseConfig steelColumnBaseConfig = SteelColumnBaseConfigStorage.Oc9Ts4xVH2C(familyInstance);
								if (steelColumnBaseConfig != null)
								{
									list_3 = steelColumnBaseConfig.CreatedHandles;
								}
								if (SteelColumnBaseService.ysBslbhiA4C(document, familyInstance, fX2Tkad0wSV.PlateThickness, fX2Tkad0wSV.PlateWidth, fX2Tkad0wSV.PlateLength, fX2Tkad0wSV.BoltStandard, fX2Tkad0wSV.BoltGrade, zKtTkKS8uIH, fX2Tkad0wSV.BoltLength, mecTkEnL8xr, iVgTk4xoutw, fX2Tkad0wSV.WeldSize, fX2Tkad0wSV.HasWebStiffener, fX2Tkad0wSV.WebStiffenerThickness, fX2Tkad0wSV.WebStiffenerWidth, fX2Tkad0wSV.WebStiffenerHeight, qG8TkoFiUnV, fX2Tkad0wSV.WebStiffenerChamfer, fX2Tkad0wSV.WebStiffenerOuterChamferX, fX2Tkad0wSV.WebStiffenerOuterChamferY, fX2Tkad0wSV.HasFlangeStiffener, fX2Tkad0wSV.FlangeStiffenerThickness, fX2Tkad0wSV.FlangeStiffenerWidth, fX2Tkad0wSV.FlangeStiffenerHeight, DljTkkdwI4j, fX2Tkad0wSV.FlangeStiffenerChamfer, fX2Tkad0wSV.FlangeStiffenerOuterChamferX, fX2Tkad0wSV.FlangeStiffenerOuterChamferY, fX2Tkad0wSV.IsCutGeometry, list_3, out var list_4))
								{
									SteelColumnBaseConfig object_ = new SteelColumnBaseConfig
									{
										ColumnId = familyInstance.Id.ToString(),
										CreatedHandles = list_4,
										PlateThickness = fX2Tkad0wSV.PlateThickness,
										PlateWidth = fX2Tkad0wSV.PlateWidth,
										PlateLength = fX2Tkad0wSV.PlateLength,
										BoltStandard = fX2Tkad0wSV.BoltStandard,
										BoltGrade = fX2Tkad0wSV.BoltGrade,
										BoltDiameter = fX2Tkad0wSV.BoltDiameter,
										BoltSpacingXText = fX2Tkad0wSV.BoltSpacingXText,
										BoltSpacingYText = fX2Tkad0wSV.BoltSpacingYText,
										BoltOutsideSpacingYText = fX2Tkad0wSV.BoltOutsideSpacingYText,
										WeldSize = fX2Tkad0wSV.WeldSize,
										HasWebStiffener = fX2Tkad0wSV.HasWebStiffener,
										WebStiffenerThickness = fX2Tkad0wSV.WebStiffenerThickness,
										WebStiffenerWidth = fX2Tkad0wSV.WebStiffenerWidth,
										WebStiffenerHeight = fX2Tkad0wSV.WebStiffenerHeight,
										WebStiffenerSpacingText = fX2Tkad0wSV.WebStiffenerSpacingText,
										WebStiffenerChamfer = fX2Tkad0wSV.WebStiffenerChamfer,
										WebStiffenerOuterChamferX = fX2Tkad0wSV.WebStiffenerOuterChamferX,
										WebStiffenerOuterChamferY = fX2Tkad0wSV.WebStiffenerOuterChamferY,
										HasFlangeStiffener = fX2Tkad0wSV.HasFlangeStiffener,
										FlangeStiffenerThickness = fX2Tkad0wSV.FlangeStiffenerThickness,
										FlangeStiffenerWidth = fX2Tkad0wSV.FlangeStiffenerWidth,
										FlangeStiffenerHeight = fX2Tkad0wSV.FlangeStiffenerHeight,
										FlangeStiffenerSpacingText = fX2Tkad0wSV.FlangeStiffenerSpacingText,
										FlangeStiffenerChamfer = fX2Tkad0wSV.FlangeStiffenerChamfer,
										FlangeStiffenerOuterChamferX = fX2Tkad0wSV.FlangeStiffenerOuterChamferX,
										FlangeStiffenerOuterChamferY = fX2Tkad0wSV.FlangeStiffenerOuterChamferY
									};
									SteelColumnBaseConfigStorage.X54TsEO0TBM(familyInstance, object_);
									num++;
								}
								else
								{
									num2++;
									string value = SteelColumnBaseService.LastErrorMessage;
									if (string.IsNullOrEmpty(value))
									{
										value = "Loi Advance Steel khong xac dinh.";
									}
									list2.Add($"Cot {familyInstance.Id}: {value}");
								}
							}
							catch (Exception ex3)
							{
								num2++;
								list2.Add($"Cot {familyInstance.Id}: {ex3.Message}");
							}
						}
					}
					string text = $"Da hoan tat dung hang loat:\n- Thanh cong: {num} lien ket.\n- That bai: {num2} lien ket.";
					if (list2.Count > 0)
					{
						text = text + "\n\nChi tiet loi:\n" + string.Join("\n", list2.Take(5));
						if (list2.Count > 5)
						{
							text += $"\n... va {list2.Count - 5} loi khac.";
						}
					}
					TaskDialog.Show("Ket Qua Dung Hang Loat", text);
					Close();
				});
				NqmYKrXOUx.Raise();
			}
			else
			{
				Show();
			}
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Loi", "Co loi xay ra trong qua trinh dung hang loat: " + ex2.Message);
			Show();
		}
	}


	[CompilerGenerated]
	private void dqoY7fHHVs(object sender, RoutedEventArgs e)
	{
		tkoYRDNfks();
	}

	internal static bool tcWotRhgDvmUrUxNWb3Q()
	{
		return SVFHjvhgJrmyNIGeuB2j == null;
	}
}
