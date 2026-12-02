using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Wall.DimTagWall;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using Wall = Autodesk.Revit.DB.Wall;

public class AutoDimRebarMcdWallService
{
	private class TJbmJlRx074g14jk1AUF
	{
		[CompilerGenerated]
		private Rebar HhCRx20rZ9l;

		[CompilerGenerated]
		private double ndORxfY1xas;

		[CompilerGenerated]
		private double O0URxIvFxu6;

		[CompilerGenerated]
		private double ockRxy6W8Hf;

		[CompilerGenerated]
		private double ut3RxSylmu3;

		internal static object gStMpC0z88Uc5Dt5ZRUQ;

		public Rebar Bar
		{
			[CompilerGenerated]
			get
			{
				return HhCRx20rZ9l;
			}
			[CompilerGenerated]
			set
			{
				HhCRx20rZ9l = value;
			}
		}

		public double X
		{
			[CompilerGenerated]
			get
			{
				return ndORxfY1xas;
			}
			[CompilerGenerated]
			set
			{
				ndORxfY1xas = value;
			}
		}

		public double Y
		{
			[CompilerGenerated]
			get
			{
				return O0URxIvFxu6;
			}
			[CompilerGenerated]
			set
			{
				O0URxIvFxu6 = value;
			}
		}

		public double Z
		{
			[CompilerGenerated]
			get
			{
				return ockRxy6W8Hf;
			}
			[CompilerGenerated]
			set
			{
				ockRxy6W8Hf = value;
			}
		}

		public double ProjX
		{
			[CompilerGenerated]
			get
			{
				return ut3RxSylmu3;
			}
			[CompilerGenerated]
			set
			{
				ut3RxSylmu3 = value;
			}
		}

		internal static bool Qn0Ppj0z5Af5MttPnWnV()
		{
			return gStMpC0z88Uc5Dt5ZRUQ == null;
		}
	}

	private readonly UIDocument ad9C5YUn5Py;

	private readonly Document Po3C5dWGTXT;

	private readonly AutoDimRebarMcdWallSettings m8VC5p8Dsu8;

	private Type EAaC5t2Zd1f;

	private Type ajHC5zlEPQR;

	private object iwECuVgsdoe;

	private bool wHdCunALFMG;

	private object TuvCusav875;

	private static object CbKTR3wFKFDfTmfvJ7kV;

	public AutoDimRebarMcdWallService(UIDocument uidocument_1, AutoDimRebarMcdWallSettings autoDimRebarMcdWallSettings_1)
	{
		ad9C5YUn5Py = uidocument_1;
		Po3C5dWGTXT = uidocument_1.Document;
		m8VC5p8Dsu8 = autoDimRebarMcdWallSettings_1;
		ecZC5h6oQ4q();
	}

	private void ecZC5h6oQ4q()
	{
		try
		{
			ajHC5zlEPQR = TAXC5whUtub("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
			EAaC5t2Zd1f = TAXC5whUtub("Autodesk.Revit.DB.Structure.RebarBendingDetail");
			if (EAaC5t2Zd1f != null)
			{
				iwECuVgsdoe = EAaC5t2Zd1f.GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.Name == "Create" && m.GetParameters().Length >= 6) ?? EAaC5t2Zd1f.GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.Name == "Create" && m.GetParameters().Length == 4);
			}
			if (ajHC5zlEPQR != null && (MethodInfo?)iwECuVgsdoe != null)
			{
				wHdCunALFMG = true;
				TuvCusav875 = new FilteredElementCollector(Po3C5dWGTXT).OfClass(ajHC5zlEPQR).FirstOrDefault();
			}
		}
		catch
		{
			wHdCunALFMG = false;
		}
	}

	private Type TAXC5whUtub(string string_0)
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			try
			{
				string name = assembly.GetName().Name;
				if (!name.Equals("RevitAPI", StringComparison.OrdinalIgnoreCase) && !name.Equals("RevitAPIUI", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				string location = assembly.Location;
				if (!string.IsNullOrEmpty(location) && location.IndexOf("Autodesk", StringComparison.OrdinalIgnoreCase) >= 0 && location.IndexOf("Proxy", StringComparison.OrdinalIgnoreCase) < 0 && location.IndexOf("TestRunner", StringComparison.OrdinalIgnoreCase) < 0)
				{
					Type type = assembly.GetType(string_0);
					if (type != null && type.FullName == string_0 && !type.FullName.Contains("Proxy") && !type.Namespace.Contains("Proxy"))
					{
						return type;
					}
				}
			}
			catch
			{
			}
		}
		assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly2 in assemblies)
		{
			try
			{
				string name2 = assembly2.GetName().Name;
				if (string.IsNullOrEmpty(name2) || name2.Contains("Proxy") || name2.Contains("TestRunner"))
				{
					continue;
				}
				string location2 = assembly2.Location;
				if (!string.IsNullOrEmpty(location2) && (location2.IndexOf("Proxy", StringComparison.OrdinalIgnoreCase) >= 0 || location2.IndexOf("TestRunner", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					continue;
				}
				Type type2 = assembly2.GetType(string_0);
				if (type2 != null && type2.FullName == string_0 && !type2.FullName.Contains("Proxy") && !type2.Namespace.Contains("Proxy"))
				{
					return type2;
				}
				goto IL_01f2;
			}
			catch
			{
				goto IL_01f2;
			}
			IL_01f2:
			try
			{
				Type[] types = assembly2.GetTypes();
				foreach (Type type3 in types)
				{
					if (type3 != null && type3.FullName == string_0 && !type3.FullName.Contains("Proxy") && !type3.Namespace.Contains("Proxy"))
					{
						return type3;
					}
				}
			}
			catch (ReflectionTypeLoadException ex)
			{
				if (ex.Types == null)
				{
					continue;
				}
				Type[] types = ex.Types;
				foreach (Type type4 in types)
				{
					if (type4 != null && type4.FullName == string_0 && !type4.FullName.Contains("Proxy") && !type4.Namespace.Contains("Proxy"))
					{
						return type4;
					}
				}
			}
			catch
			{
			}
		}
		return null;
	}

	public void DmRC5QW9MFP()
	{
		View activeView = Po3C5dWGTXT.ActiveView;
		if (activeView == null)
		{
			return;
		}
		List<Tuple<View, List<Wall>>> list = new List<Tuple<View, List<Wall>>>();
		if (!(activeView is ViewSheet))
		{
			if (!(activeView is ViewSection) && !(activeView is ViewPlan))
			{
				TaskDialog.Show("Thong bao", "Vui long chay tool trong Section/Plan View hoac chon cac Viewport tren Sheet.");
				return;
			}
			List<Wall> list2 = yr9C56vUkVQ(activeView);
			if (list2 == null || !list2.Any())
			{
				TaskDialog.Show("Thong bao", "Khong tim thay day vach dung nao.");
				return;
			}
			list.Add(Tuple.Create(activeView, list2));
		}
		else
		{
			ICollection<ElementId> elementIds = ad9C5YUn5Py.Selection.GetElementIds();
			List<Viewport> list3 = new List<Viewport>();
			foreach (ElementId item4 in elementIds)
			{
				if (Po3C5dWGTXT.GetElement(item4) is Viewport item)
				{
					list3.Add(item);
				}
			}
			if (!list3.Any())
			{
				TaskDialog.Show("Thong bao", "Vui long chon cac Viewport tren Sheet de chay ghi chu.");
				return;
			}
			foreach (Viewport item5 in list3)
			{
				if (Po3C5dWGTXT.GetElement(item5.ViewId) is View view && (view is ViewSection || view is ViewPlan))
				{
					List<Wall> list4 = yr9C56vUkVQ(view);
					if (list4 != null && list4.Any())
					{
						list.Add(Tuple.Create(view, list4));
					}
				}
			}
			if (!list.Any())
			{
				TaskDialog.Show("Thong bao", "Khong tim thay day vach dung nao trong cac Viewport duoc chon.");
				return;
			}
		}
		using TransactionGroup transactionGroup = new TransactionGroup(Po3C5dWGTXT, "Ghi Chu MCD Vach");
		transactionGroup.Start();
		foreach (Tuple<View, List<Wall>> item6 in list)
		{
			View item2 = item6.Item1;
			List<Wall> item3 = item6.Item2;
			using Transaction transaction = new Transaction(Po3C5dWGTXT, "Ghi Chu Chi Tiet MCD Vach");
			transaction.Start();
			Xu0C5XU4nxd(item2, item3);
			transaction.Commit();
		}
		transactionGroup.Assimilate();
	}

	private List<Wall> yr9C56vUkVQ(View view_0)
	{
		List<Wall> list = new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).OfClass(typeof(Wall)).Cast<Wall>().ToList();
		if (list.Any())
		{
			Wall wall = null;
			foreach (ElementId elementId in ad9C5YUn5Py.Selection.GetElementIds())
			{
				Element element = Po3C5dWGTXT.GetElement(elementId);
				Wall AvTRxuAWLQk = element as Wall;
				if (AvTRxuAWLQk != null && list.Any((Wall x) => x.Id == AvTRxuAWLQk.Id))
				{
					wall = AvTRxuAWLQk;
					break;
				}
			}
			if (wall == null)
			{
				wall = list.First();
			}
			if (wall.Location is LocationCurve { Curve: var curve })
			{
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ xYZ = (curve.GetEndPoint(1) - endPoint).Normalize();
				List<Wall> list2 = new List<Wall>();
				foreach (Wall item in list)
				{
					if (item.Location is LocationCurve { Curve: var curve2 })
					{
						XYZ endPoint2 = curve2.GetEndPoint(0);
						if (!(Math.Abs((curve2.GetEndPoint(1) - endPoint2).Normalize().DotProduct(xYZ)) < 0.95) && !(qq8C5rOhUMm(endPoint2, endPoint, xYZ) > 0.9842519685039369))
						{
							list2.Add(item);
						}
					}
				}
				return list2.OrderBy((Wall w) => ((Element)w).get_BoundingBox(view_0)?.Min.Z ?? 0.0).ToList();
			}
			return new List<Wall> { wall };
		}
		return new List<Wall>();
	}

	private double qq8C5rOhUMm(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
		XYZ xYZ2 = new XYZ(xyz_1.X, xyz_1.Y, 0.0);
		XYZ xYZ3 = new XYZ(xyz_2.X, xyz_2.Y, 0.0);
		xYZ3 = ((!xYZ3.IsZeroLength()) ? xYZ3.Normalize() : xyz_2);
		XYZ xYZ4 = xYZ - xYZ2;
		XYZ xYZ5 = xYZ4.DotProduct(xYZ3) * xYZ3;
		return (xYZ4 - xYZ5).GetLength();
	}

	private void Xu0C5XU4nxd(View view_0, List<Wall> list_0)
	{
		LogHelper.Log("=========================================================");
		LogHelper.Log("    CHI TIET KIEM TRA MAT CAT DOC VACH (MCD CHECKLIST)   ");
		LogHelper.Log("=========================================================");
		LogHelper.Log($"[CHECKLIST 1] View hien hanh: {view_0.Name} (Id: {view_0.Id})");
		LogHelper.Log($"[CHECKLIST 2] So tang vach phat hien: {list_0.Count} tang.");
		string value;
		object obj2;
		Wall wall;
		for (int i = 0; i < list_0.Count; value = (string)obj2, LogHelper.Log($"   -> Vach {i + 1}: Id={wall.Id}, Name={wall.Name}, Level={value}"), i++)
		{
			wall = list_0[i];
			Level obj = Po3C5dWGTXT.GetElement(wall.LevelId) as Level;
			if (obj != null)
			{
				obj2 = obj.Name;
				if (obj2 != null)
				{
					continue;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "N/A";
		}
		yS1C5Kdh88V(view_0);
		List<Rebar> list = new List<Rebar>();
		List<Rebar> list2 = new List<Rebar>();
		_ = view_0.ViewDirection;
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		foreach (Wall item in list_0)
		{
			RebarHostData rebarHostData = RebarHostData.GetRebarHostData(item);
			if (rebarHostData == null)
			{
				continue;
			}
			foreach (Rebar item2 in (from r in rebarHostData.GetRebarsInHost()
				where r != null
				select r).ToList())
			{
				string text = "";
				try
				{
					Parameter parameter = ((Element)item2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
					object obj3;
					if (parameter != null)
					{
						obj3 = parameter.AsString();
						if (obj3 != null)
						{
							goto IL_0234;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "";
					goto IL_0234;
					IL_0234:
					text = (string)obj3;
				}
				catch
				{
				}
				if (text.IndexOf("ThepChu", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (text.IndexOf("DaiChinh", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("DaiVongNgoai", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("DaiBien", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("DaiMoc", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						list2.Add(item2);
						continue;
					}
					IList<Curve> list3 = new List<Curve>();
					try
					{
						list3 = item2.GetShapeDrivenAccessor().ComputeDrivingCurves();
					}
					catch
					{
					}
					if (!list3.Any())
					{
						continue;
					}
					bool flag = false;
					foreach (Curve item3 in list3)
					{
						if (!(item3.Length < 0.49212598425196846) && !(Math.Abs(item3.ComputeDerivatives(0.5, normalized: true).BasisX.Normalize().DotProduct(upDirection)) <= 0.8))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						list2.Add(item2);
					}
					else
					{
						list.Add(item2);
					}
				}
				else
				{
					list.Add(item2);
				}
			}
		}
		LogHelper.Log($"[CHECKLIST 3] Tong hop cot thep: {list.Count} thep dung, {list2.Count} thep dai.");
		DimensionType dimensionType = d29C5q1m3JT();
		int value2 = 0;
		if (m8VC5p8Dsu8.IsDimStirrupZone && list2.Any() && dimensionType != null)
		{
			try
			{
				value2 = FFtC5IWZrgu(view_0, list_0, list2, dimensionType, rightDirection, upDirection);
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi ve Dim khoang rai dai", ex);
			}
		}
		LogHelper.Log($"[CHECKLIST 4] Dim vung dai (Trai): {value2} Dims.");
		int value3 = 0;
		if ((m8VC5p8Dsu8.IsDimStirrupZone || m8VC5p8Dsu8.IsDimLevelToLevel) && list_0.Any() && dimensionType != null)
		{
			try
			{
				value3 = Ys0C5yIyiAD(view_0, list_0, list2, dimensionType, rightDirection, upDirection);
			}
			catch (Exception ex2)
			{
				LogHelper.dJPnYzDI6v1("Loi khi ve Dim Level to Level", ex2);
			}
		}
		LogHelper.Log($"[CHECKLIST 5] Dim tang cao Level (Trai ngoai): {value3} Dims.");
		int value4 = 0;
		if (m8VC5p8Dsu8.IsDimContinuousHeight && list.Any() && dimensionType != null)
		{
			try
			{
				value4 = wfMC5SV1AoG(view_0, list_0, list, dimensionType, rightDirection, upDirection);
			}
			catch (Exception ex3)
			{
				LogHelper.dJPnYzDI6v1("Loi khi ve Dim chieu cao thep dung", ex3);
			}
		}
		LogHelper.Log($"[CHECKLIST 6] Dim chieu cao thep dung (Phai): {value4} Dims.");
		int value5 = 0;
		if (m8VC5p8Dsu8.IsTagStirrupZone && list2.Any())
		{
			try
			{
				value5 = k2yC5Whlegp(view_0, list_0, list2, rightDirection, upDirection);
			}
			catch (Exception ex4)
			{
				LogHelper.dJPnYzDI6v1("Loi khi Tag khoang dai", ex4);
			}
		}
		LogHelper.Log($"[CHECKLIST 7] Tag vung dai (Trai): {value5} Tags.");
		int value6 = 0;
		if (m8VC5p8Dsu8.IsDrawBeamSlabLines && list_0.Any())
		{
			try
			{
				value6 = b0DC58Ju5Ue(view_0, list_0, rightDirection, upDirection);
			}
			catch (Exception ex5)
			{
				LogHelper.dJPnYzDI6v1("Loi khi ve Break Lines dam san", ex5);
			}
		}
		LogHelper.Log($"[CHECKLIST 8] Net nhot cat dam/san giao vach: {value6} Detail Instances.");
		int value7 = 0;
		if (m8VC5p8Dsu8.IsDrawRebarEndSymbol && list.Any())
		{
			try
			{
				value7 = D5qC55FXiYD(view_0, list, upDirection);
			}
			catch (Exception ex6)
			{
				LogHelper.dJPnYzDI6v1("Loi khi ve dau X ket thuc thep", ex6);
			}
		}
		LogHelper.Log($"[CHECKLIST 9] Ky hieu dau X ket thuc thep: {value7} Symbols.");
		int int_ = 0;
		int int_2 = 0;
		if (m8VC5p8Dsu8.IsCreateBendingDetail && list.Any())
		{
			try
			{
				vcGC5uW71nu(view_0, list_0, list, rightDirection, upDirection, out int_, out int_2);
			}
			catch (Exception ex7)
			{
				LogHelper.dJPnYzDI6v1("Loi khi tao Bending Detail thep dung", ex7);
			}
		}
		LogHelper.Log($"[CHECKLIST 10] Bending Detail 2D thep dung: {int_} BD, {int_2} Tags.");
		LogHelper.Log("=========================================================");
		LogHelper.Log($"HOAN TAT GHI CHU MCD VACH ({list_0.Count} TANG): Dim vung dai={value2}, Dim level={value3}, Dim main={value4}, Tag dai={value5}, Tag main={int_2}, BD 2D={int_}, BreakLines={value6}, SymbolX={value7}.");
	}

	private XYZ RikC50sU7eY(View view_0, XYZ xyz_0)
	{
		XYZ origin = view_0.Origin;
		XYZ viewDirection = view_0.ViewDirection;
		double num = (xyz_0 - origin).DotProduct(viewDirection);
		return xyz_0 - viewDirection * num;
	}

	private void EGGC521olRq(GeometryElement geometryElement_0, XYZ xyz_0, XYZ xyz_1, List<(double, Reference)> list_0)
	{
		foreach (GeometryObject item4 in geometryElement_0)
		{
			if (!(item4 is Line line))
			{
				if (!(item4 is Curve curve))
				{
					if (!(item4 is Solid { Volume: >0.0 } solid))
					{
						if (item4 is GeometryInstance geometryInstance)
						{
							GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
							if (instanceGeometry != null)
							{
								EGGC521olRq(instanceGeometry, xyz_0, xyz_1, list_0);
							}
						}
						continue;
					}
					foreach (Edge edge in solid.Edges)
					{
						try
						{
							Curve curve2 = edge.AsCurve();
							if (!(curve2 == null) && curve2.Length >= 0.001 && Math.Abs((curve2.GetEndPoint(1) - curve2.GetEndPoint(0)).Normalize().DotProduct(xyz_1)) < 0.3 && edge.Reference != null)
							{
								double item = ((curve2.GetEndPoint(0) + curve2.GetEndPoint(1)) / 2.0 - xyz_0).DotProduct(xyz_1);
								list_0.Add((item, edge.Reference));
							}
						}
						catch
						{
						}
					}
				}
				else if (curve.Reference != null)
				{
					double item2 = (curve.Evaluate(0.5, normalized: true) - xyz_0).DotProduct(xyz_1);
					list_0.Add((item2, curve.Reference));
				}
			}
			else if (line.Reference != null)
			{
				double item3 = ((line.GetEndPoint(0) + line.GetEndPoint(1)) / 2.0 - xyz_0).DotProduct(xyz_1);
				list_0.Add((item3, line.Reference));
			}
		}
	}

	private double xdoC5fZEVny(View view_0, List<Rebar> list_0)
	{
		int num = 1;
		if (list_0 != null && list_0.Any())
		{
			HashSet<ElementId> hashSet = new HashSet<ElementId>(new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).OfClass(typeof(Rebar)).ToElementIds());
			List<double> list = new List<double>();
			foreach (Rebar item in list_0)
			{
				if (!hashSet.Contains(item.Id))
				{
					continue;
				}
				string text = "";
				try
				{
					Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.REBAR_SHAPE);
					object obj;
					if (parameter != null)
					{
						Element element = Po3C5dWGTXT.GetElement(parameter.AsElementId());
						if (element != null)
						{
							obj = element.Name;
							if (obj != null)
							{
								goto IL_00ac;
							}
						}
						else
						{
							obj = null;
						}
						obj = "";
						goto IL_00ac;
					}
					continue;
					IL_00ac:
					text = (string)obj;
				}
				catch
				{
				}
				if (!text.Contains("M_01"))
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						list.Add(((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - view_0.Origin).DotProduct(view_0.UpDirection));
					}
				}
			}
			if (list.Any())
			{
				list.Sort();
				List<List<double>> list2 = new List<List<double>>();
				foreach (double ijIRx7RYdbq in list)
				{
					List<double> list3 = list2.FirstOrDefault((List<double> g) => Math.Abs(g.First() - ijIRx7RYdbq) < 1.5);
					if (list3 == null)
					{
						list2.Add(new List<double> { ijIRx7RYdbq });
					}
					else
					{
						list3.Add(ijIRx7RYdbq);
					}
				}
				if (list2.Any())
				{
					num = list2.Max((List<double> g) => g.Count);
				}
			}
		}
		double num2 = m8VC5p8Dsu8.StirrupTagOffsetX / 304.8;
		double num3 = 275.0 / 381.0;
		double num4 = 625.0 / 762.0;
		return num2 + (double)(num - 1) * num3 + num4;
	}

	private int FFtC5IWZrgu(View view_0, List<Wall> list_0, List<Rebar> list_1, DimensionType dimensionType_0, XYZ xyz_0, XYZ xyz_1)
	{
		XYZ origin = view_0.Origin;
		Options options = new Options
		{
			View = view_0,
			ComputeReferences = true
		};
		List<(double, Reference)> list = new List<(double, Reference)>();
		foreach (Rebar item4 in list_1)
		{
			string text = "";
			try
			{
				Parameter parameter = ((Element)item4).get_Parameter(BuiltInParameter.REBAR_SHAPE);
				object obj;
				if (parameter != null)
				{
					Element element = Po3C5dWGTXT.GetElement(parameter.AsElementId());
					if (element != null)
					{
						obj = element.Name;
						if (obj != null)
						{
							goto IL_0079;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_0079;
				}
				continue;
				IL_0079:
				text = (string)obj;
			}
			catch
			{
			}
			if (text.Contains("M_01"))
			{
				continue;
			}
			GeometryElement geometryElement = null;
			try
			{
				geometryElement = ((Element)item4).get_Geometry(options);
			}
			catch
			{
			}
			if (!(geometryElement != null))
			{
				continue;
			}
			List<(double, Reference)> list2 = new List<(double, Reference)>();
			EGGC521olRq(geometryElement, origin, xyz_1, list2);
			if (list2.Count > 0)
			{
				list2.Sort(((double V, Reference Ref) a, (double V, Reference Ref) b) => a.V.CompareTo(b.V));
				(double, Reference) item = list2.First();
				(double, Reference) item2 = list2.Last();
				list.Add(item);
				if (Math.Abs(item2.Item1 - item.Item1) > 25.0 / 762.0)
				{
					list.Add(item2);
				}
			}
		}
		foreach (Element item5 in new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).WherePasses(new ElementMulticategoryFilter(new List<BuiltInCategory>
		{
			BuiltInCategory.OST_Walls,
			BuiltInCategory.OST_Floors,
			BuiltInCategory.OST_StructuralFraming
		})).WhereElementIsNotElementType().ToList())
		{
			try
			{
				Options options2 = new Options
				{
					ComputeReferences = true,
					View = view_0
				};
				GeometryElement geometryElement2 = item5.get_Geometry(options2);
				if (geometryElement2 == null)
				{
					continue;
				}
				List<(double, Reference)> list3 = new List<(double, Reference)>();
				foreach (GeometryObject item6 in geometryElement2)
				{
					Solid solid = null;
					if (!(item6 is Solid { Volume: >0.0 } solid2))
					{
						if (item6 is GeometryInstance geometryInstance)
						{
							foreach (GeometryObject item7 in geometryInstance.GetInstanceGeometry())
							{
								if (item7 is Solid { Volume: not (<=0.0) } solid3)
								{
									solid = solid3;
									break;
								}
							}
						}
					}
					else
					{
						solid = solid2;
					}
					if (solid == null)
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(xyz_1)) > 0.9 && planarFace.Reference != null)
						{
							double item3 = (planarFace.Origin - origin).DotProduct(xyz_1);
							list3.Add((item3, planarFace.Reference));
						}
					}
				}
				if (list3.Count >= 2)
				{
					list3.Sort(((double V, Reference Ref) a, (double V, Reference Ref) b) => a.V.CompareTo(b.V));
					list.Add(list3.First());
					list.Add(list3.Last());
				}
			}
			catch
			{
			}
		}
		if (list.Count >= 2)
		{
			list.Sort(((double V, Reference Ref) a, (double V, Reference Ref) b) => a.V.CompareTo(b.V));
			List<(double, Reference)> list4 = new List<(double, Reference)> { list[0] };
			for (int num = 1; num < list.Count; num++)
			{
				if (!(Math.Abs(list[num].Item1 - list4.Last().Item1) <= 0.049212598425196846))
				{
					list4.Add(list[num]);
				}
			}
			if (list4.Count >= 2)
			{
				double num2 = double.MaxValue;
				foreach (Wall item8 in list_0)
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item8).get_BoundingBox((View)null);
					if (boundingBoxXYZ == null)
					{
						continue;
					}
					for (int num3 = 0; num3 < 2; num3++)
					{
						for (int num4 = 0; num4 < 2; num4++)
						{
							for (int num5 = 0; num5 < 2; num5++)
							{
								double num6 = (new XYZ((num3 != 0) ? boundingBoxXYZ.Max.X : boundingBoxXYZ.Min.X, (num4 != 0) ? boundingBoxXYZ.Max.Y : boundingBoxXYZ.Min.Y, (num5 != 0) ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z) - origin).DotProduct(xyz_0);
								if (!(num6 >= num2))
								{
									num2 = num6;
								}
							}
						}
					}
				}
				double num7 = xdoC5fZEVny(view_0, list_1);
				double num8 = num2 - num7;
				try
				{
					ReferenceArray referenceArray = new ReferenceArray();
					foreach (var item9 in list4)
					{
						if (item9.Item2 != null)
						{
							referenceArray.Append(item9.Item2);
						}
					}
					if (referenceArray.Size < 2)
					{
						return 0;
					}
					XYZ xYZ = RikC50sU7eY(view_0, origin + xyz_0 * num8 + xyz_1 * list4.First().Item1);
					XYZ xYZ2 = RikC50sU7eY(view_0, origin + xyz_0 * num8 + xyz_1 * list4.Last().Item1);
					if (!(xYZ.DistanceTo(xYZ2) >= 0.01))
					{
						return 0;
					}
					Line line = Line.CreateBound(xYZ, xYZ2);
					if (Po3C5dWGTXT.Create.NewDimension(view_0, line, referenceArray, dimensionType_0) != null)
					{
						return 1;
					}
				}
				catch (Exception ex)
				{
					LogHelper.dJPnYzDI6v1("Loi tao Dim vung dai vach", ex);
				}
				return 0;
			}
			return 0;
		}
		return 0;
	}

	private int Ys0C5yIyiAD(View view_0, List<Wall> list_0, List<Rebar> list_1, DimensionType dimensionType_0, XYZ xyz_0, XYZ xyz_1)
	{
		XYZ origin = view_0.Origin;
		List<Level> list = (from Level l in new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).OfClass(typeof(Level))
			orderby l.ProjectElevation
			select l).ToList();
		if (list.Count >= 2)
		{
			List<(double, Reference)> list2 = new List<(double, Reference)>();
			foreach (Level item3 in list)
			{
				try
				{
					Reference item = new Reference(item3);
					double item2 = (new XYZ(0.0, 0.0, item3.ProjectElevation) - origin).DotProduct(xyz_1);
					list2.Add((item2, item));
				}
				catch
				{
				}
			}
			if (list2.Count >= 2)
			{
				list2.Sort(((double V, Reference Ref) a, (double V, Reference Ref) b) => a.V.CompareTo(b.V));
				double num = double.MaxValue;
				foreach (Wall item4 in list_0)
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item4).get_BoundingBox((View)null);
					if (boundingBoxXYZ == null)
					{
						continue;
					}
					for (int num2 = 0; num2 < 2; num2++)
					{
						for (int num3 = 0; num3 < 2; num3++)
						{
							for (int num4 = 0; num4 < 2; num4++)
							{
								double num5 = (new XYZ((num2 != 0) ? boundingBoxXYZ.Max.X : boundingBoxXYZ.Min.X, (num3 != 0) ? boundingBoxXYZ.Max.Y : boundingBoxXYZ.Min.Y, (num4 != 0) ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z) - origin).DotProduct(xyz_0);
								if (!(num5 >= num))
								{
									num = num5;
								}
							}
						}
					}
				}
				double num6 = xdoC5fZEVny(view_0, list_1);
				double num7 = 0.0;
				try
				{
					Parameter parameter = dimensionType_0.LookupParameter("Dimension Line Snap Distance");
					if (parameter == null)
					{
						parameter = dimensionType_0.LookupParameter("Khoảng cách bắt đường kích thước");
					}
					if (parameter != null && parameter.HasValue)
					{
						num7 = parameter.AsDouble();
					}
				}
				catch
				{
				}
				if (!(num7 > 0.0))
				{
					num7 = 0.0213254593175853;
				}
				int scale = view_0.Scale;
				double num8 = num6 + (double)scale * num7;
				double num9 = num - num8;
				try
				{
					ReferenceArray referenceArray = new ReferenceArray();
					foreach (var item5 in list2)
					{
						referenceArray.Append(item5.Item2);
					}
					XYZ xYZ = RikC50sU7eY(view_0, origin + xyz_0 * num9 + xyz_1 * list2.First().Item1);
					XYZ xYZ2 = RikC50sU7eY(view_0, origin + xyz_0 * num9 + xyz_1 * list2.Last().Item1);
					if (!(xYZ.DistanceTo(xYZ2) >= 0.01))
					{
						return 0;
					}
					Line line = Line.CreateBound(xYZ, xYZ2);
					if (Po3C5dWGTXT.Create.NewDimension(view_0, line, referenceArray, dimensionType_0) != null)
					{
						return 1;
					}
				}
				catch (Exception ex)
				{
					LogHelper.dJPnYzDI6v1("Loi tao Dim Level-to-Level vach", ex);
				}
				return 0;
			}
			return 0;
		}
		return 0;
	}

	private int wfMC5SV1AoG(View view_0, List<Wall> list_0, List<Rebar> list_1, DimensionType dimensionType_0, XYZ xyz_0, XYZ xyz_1)
	{
		XYZ origin = view_0.Origin;
		SortedSet<double> sortedSet = new SortedSet<double>();
		foreach (Level item2 in new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).OfClass(typeof(Level)).Cast<Level>().ToList())
		{
			double item = (new XYZ(0.0, 0.0, item2.ProjectElevation) - origin).DotProduct(xyz_1);
			sortedSet.Add(item);
		}
		List<(double, double, Rebar)> list = new List<(double, double, Rebar)>();
		foreach (Rebar item3 in list_1)
		{
			try
			{
				IList<Curve> centerlineCurves = item3.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				if (centerlineCurves == null || centerlineCurves.Count <= 0)
				{
					continue;
				}
				double num = double.MaxValue;
				double num2 = double.MinValue;
				foreach (Curve item4 in centerlineCurves)
				{
					XYZ endPoint = item4.GetEndPoint(0);
					XYZ endPoint2 = item4.GetEndPoint(1);
					double num3 = (endPoint - origin).DotProduct(xyz_1);
					double num4 = (endPoint2 - origin).DotProduct(xyz_1);
					if (!(num3 >= num))
					{
						num = num3;
					}
					if (!(num4 >= num))
					{
						num = num4;
					}
					if (!(num3 <= num2))
					{
						num2 = num3;
					}
					if (num4 > num2)
					{
						num2 = num4;
					}
				}
				if (num < double.MaxValue)
				{
					sortedSet.Add(num);
					sortedSet.Add(num2);
					list.Add((num, num2, item3));
				}
			}
			catch
			{
			}
		}
		list = list.OrderBy(((double minV, double maxV, Rebar bar) r) => r.minV).ToList();
		for (int num5 = 0; num5 < list.Count - 1; num5++)
		{
			for (int num6 = num5 + 1; num6 < list.Count; num6++)
			{
				double num7 = Math.Max(list[num5].Item1, list[num6].Item1);
				double num8 = Math.Min(list[num5].Item2, list[num6].Item2);
				if (!(num8 <= num7 + 25.0 / 762.0))
				{
					sortedSet.Add(num7);
					sortedSet.Add(num8);
				}
			}
		}
		if (sortedSet.Count >= 2)
		{
			List<double> list2 = new List<double>();
			foreach (double item5 in sortedSet)
			{
				if (list2.Count == 0 || Math.Abs(item5 - list2.Last()) > 25.0 / 762.0)
				{
					list2.Add(item5);
				}
			}
			if (list2.Count >= 2)
			{
				double num9 = double.MinValue;
				foreach (Wall item6 in list_0)
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item6).get_BoundingBox((View)null);
					if (boundingBoxXYZ == null)
					{
						continue;
					}
					for (int num10 = 0; num10 < 2; num10++)
					{
						for (int num11 = 0; num11 < 2; num11++)
						{
							for (int num12 = 0; num12 < 2; num12++)
							{
								double num13 = (new XYZ((num10 != 0) ? boundingBoxXYZ.Max.X : boundingBoxXYZ.Min.X, (num11 != 0) ? boundingBoxXYZ.Max.Y : boundingBoxXYZ.Min.Y, (num12 != 0) ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z) - origin).DotProduct(xyz_0);
								if (!(num13 <= num9))
								{
									num9 = num13;
								}
							}
						}
					}
				}
				if (num9 != double.MinValue)
				{
					double num14 = m8VC5p8Dsu8.DimContinuousOffsetX / 304.8;
					double num15 = num9 + num14;
					ReferenceArray referenceArray = new ReferenceArray();
					List<ElementId> list3 = new List<ElementId>();
					foreach (double item7 in list2)
					{
						XYZ endpoint = RikC50sU7eY(view_0, origin + xyz_0 * (num15 - 0.016404199475065617) + xyz_1 * item7);
						XYZ endpoint2 = RikC50sU7eY(view_0, origin + xyz_0 * (num15 + 0.016404199475065617) + xyz_1 * item7);
						try
						{
							if (Po3C5dWGTXT.Create.NewDetailCurve(view_0, Line.CreateBound(endpoint, endpoint2)) is DetailLine detailLine)
							{
								referenceArray.Append(new Reference(detailLine));
								list3.Add(detailLine.Id);
							}
						}
						catch
						{
						}
					}
					try
					{
						GraphicsStyle graphicsStyle = null;
						try
						{
							Category category = Po3C5dWGTXT.Settings.Categories.get_Item(BuiltInCategory.OST_InvisibleLines);
							if (category != null)
							{
								graphicsStyle = category.GetGraphicsStyle(GraphicsStyleType.Projection);
							}
						}
						catch
						{
						}
						if (graphicsStyle == null)
						{
							graphicsStyle = new FilteredElementCollector(Po3C5dWGTXT).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle gs) =>
							{
								if (gs.GraphicsStyleCategory == null || gs.GraphicsStyleType != GraphicsStyleType.Projection)
								{
									return false;
								}
								return gs.Name.Contains("Invisible") || gs.Name.Contains("invisible") || gs.GraphicsStyleCategory.Name.Contains("Invisible");
							});
						}
						if (graphicsStyle != null)
						{
							foreach (ElementId item8 in list3)
							{
								try
								{
									if (Po3C5dWGTXT.GetElement(item8) is CurveElement curveElement)
									{
										curveElement.LineStyle = graphicsStyle;
									}
								}
								catch
								{
								}
							}
						}
					}
					catch
					{
					}
					if (referenceArray.Size >= 2)
					{
						try
						{
							XYZ xYZ = RikC50sU7eY(view_0, origin + xyz_0 * num15 + xyz_1 * list2.First());
							XYZ xYZ2 = RikC50sU7eY(view_0, origin + xyz_0 * num15 + xyz_1 * list2.Last());
							if (!(xYZ.DistanceTo(xYZ2) >= 0.01))
							{
								return 0;
							}
							Line line = Line.CreateBound(xYZ, xYZ2);
							if (Po3C5dWGTXT.Create.NewDimension(view_0, line, referenceArray, dimensionType_0) != null)
							{
								return 1;
							}
						}
						catch (Exception ex)
						{
							LogHelper.dJPnYzDI6v1("Loi tao Dim Continuous Height vach", ex);
						}
					}
					return 0;
				}
				return 0;
			}
			return 0;
		}
		return 0;
	}

	private int k2yC5Whlegp(View view_0, List<Wall> list_0, List<Rebar> list_1, XYZ xyz_0, XYZ xyz_1)
	{
		int num = 0;
		if (!string.IsNullOrEmpty(m8VC5p8Dsu8.SelectedStirrupTagTypeName))
		{
			FamilySymbol familySymbol = new FilteredElementCollector(Po3C5dWGTXT).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol familySymbol_0) => familySymbol_0.Name == m8VC5p8Dsu8.SelectedStirrupTagTypeName);
			if (familySymbol != null)
			{
				XYZ origin = view_0.Origin;
				HashSet<ElementId> hashSet = new HashSet<ElementId>(new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).OfClass(typeof(Rebar)).ToElementIds());
				double num2 = m8VC5p8Dsu8.StirrupTagOffsetX / 304.8;
				double num3 = double.MaxValue;
				foreach (Wall item4 in list_0)
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item4).get_BoundingBox((View)null);
					if (boundingBoxXYZ == null)
					{
						continue;
					}
					for (int num4 = 0; num4 < 2; num4++)
					{
						for (int num5 = 0; num5 < 2; num5++)
						{
							for (int num6 = 0; num6 < 2; num6++)
							{
								double num7 = (new XYZ((num4 != 0) ? boundingBoxXYZ.Max.X : boundingBoxXYZ.Min.X, (num5 != 0) ? boundingBoxXYZ.Max.Y : boundingBoxXYZ.Min.Y, (num6 != 0) ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z) - origin).DotProduct(xyz_0);
								if (!(num7 >= num3))
								{
									num3 = num7;
								}
							}
						}
					}
				}
				if (num3 != double.MaxValue)
				{
					List<(Rebar, double)> list = new List<(Rebar, double)>();
					foreach (Rebar item5 in list_1)
					{
						if (!hashSet.Contains(item5.Id))
						{
							continue;
						}
						string text = "";
						try
						{
							Parameter parameter = ((Element)item5).get_Parameter(BuiltInParameter.REBAR_SHAPE);
							object obj;
							if (parameter != null)
							{
								Element element = Po3C5dWGTXT.GetElement(parameter.AsElementId());
								if (element != null)
								{
									obj = element.Name;
									if (obj != null)
									{
										goto IL_0213;
									}
								}
								else
								{
									obj = null;
								}
								obj = "";
								goto IL_0213;
							}
							continue;
							IL_0213:
							text = (string)obj;
						}
						catch
						{
						}
						if (!text.Contains("M_01"))
						{
							BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item5).get_BoundingBox((View)null);
							if (boundingBoxXYZ2 != null)
							{
								double item = ((boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0 - origin).DotProduct(xyz_1);
								list.Add((item5, item));
							}
						}
					}
					if (list.Any())
					{
						list.Sort(((Rebar bar, double vCenter) a, (Rebar bar, double vCenter) b) => a.vCenter.CompareTo(b.vCenter));
						List<List<(Rebar, double)>> list2 = new List<List<(Rebar, double)>>();
						foreach (var bruRxq2xUd3 in list)
						{
							List<(Rebar, double)> list3 = list2.FirstOrDefault((List<(Rebar bar, double vCenter)> g) => Math.Abs(g.First().vCenter - bruRxq2xUd3.Item2) < 1.5);
							if (list3 == null)
							{
								list2.Add(new List<(Rebar, double)> { bruRxq2xUd3 });
							}
							else
							{
								list3.Add(bruRxq2xUd3);
							}
						}
						double num8 = 275.0 / 381.0;
						{
							foreach (List<(Rebar, double)> item6 in list2)
							{
								int num9 = 0;
								foreach (var item7 in item6)
								{
									Rebar item2 = item7.Item1;
									double item3 = item7.Item2;
									double num10 = m8VC5p8Dsu8.StirrupTagOffsetY / 304.8;
									double num11 = item3 + num10;
									double num12 = num3 - num2 - (double)num9 * num8;
									num9++;
									XYZ xYZ = RikC50sU7eY(view_0, origin + xyz_0 * num12 + xyz_1 * num11);
									try
									{
										Reference reference = null;
										try
										{
											IList<Subelement> subelements = item2.GetSubelements();
											if (subelements != null && subelements.Count > 0)
											{
												reference = subelements[0].GetReference();
											}
										}
										catch
										{
										}
										if (reference == null)
										{
											reference = new Reference(item2);
										}
										IndependentTag independentTag = IndependentTag.Create(Po3C5dWGTXT, view_0.Id, reference, addLeader: false, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Vertical, xYZ);
										try
										{
											independentTag.ChangeTypeId(familySymbol.Id);
										}
										catch
										{
										}
										try
										{
											independentTag.TagHeadPosition = xYZ;
										}
										catch
										{
										}
										num++;
									}
									catch (Exception ex)
									{
										LogHelper.WjZndVAcK3k("Loi tao Tag dai: " + ex.Message);
									}
								}
							}
							return num;
						}
					}
					return 0;
				}
				return 0;
			}
			return 0;
		}
		return 0;
	}

	private int b0DC58Ju5Ue(View view_0, List<Wall> list_0, XYZ xyz_0, XYZ xyz_1)
	{
		int num = 0;
		FamilySymbol familySymbol = null;
		if (!string.IsNullOrEmpty(m8VC5p8Dsu8.SelectedBreakLineFamilyName))
		{
			string hktRxaFdinE = m8VC5p8Dsu8.SelectedBreakLineFamilyName;
			if (hktRxaFdinE.Contains(":"))
			{
				hktRxaFdinE = hktRxaFdinE.Split(':')[1].Trim();
			}
			familySymbol = new FilteredElementCollector(Po3C5dWGTXT).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol x) => x.Name == hktRxaFdinE);
		}
		if (familySymbol != null)
		{
			if (!familySymbol.IsActive)
			{
				familySymbol.Activate();
			}
			XYZ origin = view_0.Origin;
			List<Element> list = new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).WherePasses(new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_Floors
			})).WhereElementIsNotElementType().ToList();
			double num2 = double.MaxValue;
			double num3 = double.MinValue;
			foreach (Wall item in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				for (int num4 = 0; num4 < 2; num4++)
				{
					for (int num5 = 0; num5 < 2; num5++)
					{
						for (int num6 = 0; num6 < 2; num6++)
						{
							double num7 = (new XYZ((num4 != 0) ? boundingBoxXYZ.Max.X : boundingBoxXYZ.Min.X, (num5 != 0) ? boundingBoxXYZ.Max.Y : boundingBoxXYZ.Min.Y, (num6 != 0) ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z) - origin).DotProduct(xyz_0);
							if (!(num7 >= num2))
							{
								num2 = num7;
							}
							if (!(num7 <= num3))
							{
								num3 = num7;
							}
						}
					}
				}
			}
			if (num2 != double.MaxValue)
			{
				List<(double, double, bool, bool)> list2 = new List<(double, double, bool, bool)>();
				foreach (Element item2 in list)
				{
					BoundingBoxXYZ boundingBoxXYZ2 = item2.get_BoundingBox(view_0);
					if (boundingBoxXYZ2 == null)
					{
						continue;
					}
					if (item2 is FamilyInstance familyInstance && familyInstance.Category.Id.Value == -2001320L)
					{
						try
						{
							if (familyInstance.Location is LocationCurve { Curve: Line curve } && Math.Abs((curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize().DotProduct(xyz_0)) < 0.3)
							{
								continue;
							}
						}
						catch
						{
						}
					}
					double num8 = xyz_0.DotProduct(boundingBoxXYZ2.Min - origin);
					double num9 = xyz_0.DotProduct(boundingBoxXYZ2.Max - origin);
					if (num8 > num9)
					{
						double num10 = num8;
						num8 = num9;
						num9 = num10;
					}
					if (num9 > num2 && num8 < num3)
					{
						double num11 = xyz_1.DotProduct(boundingBoxXYZ2.Min - origin);
						double num12 = xyz_1.DotProduct(boundingBoxXYZ2.Max - origin);
						if (!(num11 <= num12))
						{
							double num13 = num11;
							num11 = num12;
							num12 = num13;
						}
						bool flag = num8 < num2 - 125.0 / 762.0;
						bool flag2 = num9 > num3 + 125.0 / 762.0;
						if (flag | flag2)
						{
							list2.Add((num11, num12, flag, flag2));
						}
					}
				}
				if (list2.Any())
				{
					list2 = list2.OrderBy(((double minV, double maxV, bool hasLeft, bool hasRight) r) => r.minV).ToList();
					List<(double, double, bool, bool)> list3 = new List<(double, double, bool, bool)>();
					double num14 = 125.0 / 762.0;
					foreach (var item3 in list2)
					{
						if (list3.Count <= 0 || !(item3.Item1 <= list3.Last().Item2 + num14))
						{
							list3.Add(item3);
							continue;
						}
						(double, double, bool, bool) tuple = list3.Last();
						list3[list3.Count - 1] = (Math.Min(tuple.Item1, item3.Item1), Math.Max(tuple.Item2, item3.Item2), tuple.Item3 || item3.Item3, tuple.Item4 || item3.Item4);
					}
					double num15 = m8VC5p8Dsu8.BreakLineOffset / 304.8;
					double num16 = num2 - num15;
					double num17 = num3 + num15;
					{
						foreach (var (num18, num19, flag3, flag4) in list3)
						{
							try
							{
								if (flag3)
								{
									XYZ endpoint = RikC50sU7eY(view_0, origin + xyz_0 * num16 + xyz_1 * num19);
									XYZ endpoint2 = RikC50sU7eY(view_0, origin + xyz_0 * num16 + xyz_1 * num18);
									Line line = Line.CreateBound(endpoint, endpoint2);
									if (Po3C5dWGTXT.Create.NewFamilyInstance(line, familySymbol, view_0) != null)
									{
										num++;
									}
								}
								if (flag4)
								{
									XYZ endpoint3 = RikC50sU7eY(view_0, origin + xyz_0 * num17 + xyz_1 * num18);
									XYZ endpoint4 = RikC50sU7eY(view_0, origin + xyz_0 * num17 + xyz_1 * num19);
									Line line2 = Line.CreateBound(endpoint3, endpoint4);
									if (Po3C5dWGTXT.Create.NewFamilyInstance(line2, familySymbol, view_0) != null)
									{
										num++;
									}
								}
							}
							catch (Exception ex)
							{
								LogHelper.WjZndVAcK3k("Loi ve BreakLine: " + ex.Message);
							}
						}
						return num;
					}
				}
				return 0;
			}
			return 0;
		}
		return 0;
	}

	private int D5qC55FXiYD(View view_0, List<Rebar> list_0, XYZ xyz_0)
	{
		int num = 0;
		double num2 = m8VC5p8Dsu8.RebarEndSymbolSize / 304.8;
		if (num2 > 0.0)
		{
			XYZ rightDirection = view_0.RightDirection;
			double Q8ARx4WxYvi = list_0.Max((Rebar r) =>
			{
				IList<Curve> source2 = new List<Curve>();
				try
				{
					source2 = r.GetShapeDrivenAccessor().ComputeDrivingCurves();
				}
				catch
				{
				}
				return (!source2.Any()) ? 0.0 : source2.Max((Curve c) => Math.Max(c.GetEndPoint(0).Z, c.GetEndPoint(1).Z));
			});
			{
				foreach (Rebar item in list_0.Where((Rebar r) =>
				{
					IList<Curve> source2 = new List<Curve>();
					try
					{
						source2 = r.GetShapeDrivenAccessor().ComputeDrivingCurves();
					}
					catch
					{
					}
					return source2.Any() && source2.Any((Curve c) => !(Math.Abs(c.GetEndPoint(0).Z - Q8ARx4WxYvi) >= 125.0 / 381.0) || Math.Abs(c.GetEndPoint(1).Z - Q8ARx4WxYvi) < 125.0 / 381.0);
				}).ToList())
				{
					IList<Curve> source = new List<Curve>();
					try
					{
						source = item.GetShapeDrivenAccessor().ComputeDrivingCurves();
					}
					catch
					{
					}
					if (source.Any())
					{
						XYZ xYZ = (from p in source.SelectMany((Curve c) => new XYZ[2]
							{
								c.GetEndPoint(0),
								c.GetEndPoint(1)
							})
							orderby p.Z descending
							select p).First();
						XYZ xYZ2 = rightDirection * (num2 / 2.0);
						XYZ xYZ3 = xyz_0 * (num2 / 2.0);
						XYZ endpoint = RikC50sU7eY(view_0, xYZ - xYZ2 - xYZ3);
						XYZ endpoint2 = RikC50sU7eY(view_0, xYZ + xYZ2 + xYZ3);
						XYZ endpoint3 = RikC50sU7eY(view_0, xYZ - xYZ2 + xYZ3);
						XYZ endpoint4 = RikC50sU7eY(view_0, xYZ + xYZ2 - xYZ3);
						try
						{
							Po3C5dWGTXT.Create.NewDetailCurve(view_0, Line.CreateBound(endpoint, endpoint2));
							Po3C5dWGTXT.Create.NewDetailCurve(view_0, Line.CreateBound(endpoint3, endpoint4));
							num++;
						}
						catch (Exception ex)
						{
							LogHelper.WjZndVAcK3k("Loi ve dau X: " + ex.Message);
						}
					}
				}
				return num;
			}
		}
		return 0;
	}

	private void vcGC5uW71nu(View view_0, List<Wall> list_0, List<Rebar> list_1, XYZ xyz_0, XYZ xyz_1, out int int_0, out int int_1)
	{
		int_0 = 0;
		int_1 = 0;
		if (!wHdCunALFMG || (MethodInfo?)iwECuVgsdoe == null)
		{
			LogHelper.WjZndVAcK3k("Bending Detail API khong duoc ho tro tren phien ban Revit nay.");
			return;
		}
		HashSet<ElementId> hashSet = new HashSet<ElementId>(new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).OfClass(typeof(Rebar)).ToElementIds());
		List<(Wall, string, double, List<(string, string, int, Rebar)>)> list = new List<(Wall, string, double, List<(string, string, int, Rebar)>)>();
		foreach (Wall FyrRxAhVHJu in list_0)
		{
			string text = "?";
			double num = 0.0;
			try
			{
				if (Po3C5dWGTXT.GetElement(FyrRxAhVHJu.LevelId) is Level level)
				{
					text = level.Name;
					num = level.Elevation;
				}
			}
			catch
			{
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)FyrRxAhVHJu).get_BoundingBox((View)null);
			double olGRxF8skfG = boundingBoxXYZ?.Min.Z ?? num;
			double HcWRxYSCH4b = boundingBoxXYZ?.Max.Z ?? (num + 10.0);
			List<Rebar> list2 = list_1.Where((Rebar b) =>
			{
				if (b == null)
				{
					return false;
				}
				if (b.GetHostId() == FyrRxAhVHJu.Id)
				{
					return true;
				}
				BoundingBoxXYZ boundingBoxXYZ8 = ((Element)b).get_BoundingBox((View)null);
				if (boundingBoxXYZ8 == null)
				{
					return false;
				}
				double num30 = (boundingBoxXYZ8.Min.Z + boundingBoxXYZ8.Max.Z) / 2.0;
				return !(num30 < olGRxF8skfG - 0.5) && num30 <= HcWRxYSCH4b + 0.5;
			}).Distinct().ToList();
			List<(string, string, int, Rebar)> list3 = new List<(string, string, int, Rebar)>();
			foreach (Rebar item15 in list2)
			{
				if (item15 == null || !hashSet.Contains(item15.Id))
				{
					continue;
				}
				string item = "";
				try
				{
					Parameter parameter = ((Element)item15).get_Parameter(BuiltInParameter.REBAR_SHAPE);
					object obj2;
					if (parameter != null)
					{
						Element element = Po3C5dWGTXT.GetElement(parameter.AsElementId());
						if (element != null)
						{
							obj2 = element.Name;
							if (obj2 != null)
							{
								goto IL_01a2;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = "";
						goto IL_01a2;
					}
					continue;
					IL_01a2:
					item = (string)obj2;
				}
				catch
				{
				}
				string item2 = "";
				try
				{
					Parameter parameter2 = ((Element)item15).get_Parameter(BuiltInParameter.REBAR_NUMBER);
					if (parameter2 != null)
					{
						item2 = parameter2.AsString() ?? parameter2.AsValueString() ?? "";
					}
				}
				catch
				{
				}
				int item3 = 0;
				try
				{
					BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item15).get_BoundingBox((View)null);
					if (boundingBoxXYZ2 != null)
					{
						item3 = (int)Math.Round((boundingBoxXYZ2.Min.Z + boundingBoxXYZ2.Max.Z) / 2.0 * 304.8);
					}
				}
				catch
				{
				}
				list3.Add((item, item2, item3, item15));
			}
			if (list3.Any())
			{
				list.Add((FyrRxAhVHJu, text, num, list3));
				LogHelper.Log($"[BD-WALL] Wall {FyrRxAhVHJu.Id.Value}: Level='{text}', elev={num * 304.8:F0}mm, bars={list3.Count}");
			}
		}
		if (list.Any())
		{
			foreach (var item16 in list)
			{
				foreach (var item17 in item16.Item4)
				{
					try
					{
						item17.Item4.SetUnobscuredInView(view_0, unobscured: true);
					}
					catch
					{
					}
				}
			}
			Po3C5dWGTXT.Regenerate();
			List<(Wall, string, double, string, string, Rebar, List<Rebar>)> list4 = new List<(Wall, string, double, string, string, Rebar, List<Rebar>)>();
			foreach (var item18 in list)
			{
				foreach (var item19 in item18.Item4.GroupBy(((string shapeName, string rebarNumber, int bboxZmm, Rebar bar) b) => new { b.shapeName, b.rebarNumber, b.bboxZmm }).OrderBy(g => g.Key.shapeName).ThenBy(g => g.Key.rebarNumber)
					.ThenBy(g => g.Key.bboxZmm))
				{
					list4.Add((item18.Item1, item18.Item2, item18.Item3, item19.Key.shapeName, item19.Key.rebarNumber, item19.First().Item4, item19.Select(((string shapeName, string rebarNumber, int bboxZmm, Rebar bar) b) => b.bar).ToList()));
				}
			}
			list4 = list4.OrderBy(((Wall wall, string levelName, double elevation, string shapeName, string rebarNumber, Rebar representative, List<Rebar> allBars) g) => g.elevation).ThenBy(((Wall wall, string levelName, double elevation, string shapeName, string rebarNumber, Rebar representative, List<Rebar> allBars) g) => g.shapeName).ThenBy(((Wall wall, string levelName, double elevation, string shapeName, string rebarNumber, Rebar representative, List<Rebar> allBars) g) => g.rebarNumber)
				.ToList();
			XYZ rightDirection = view_0.RightDirection;
			XYZ upDirection = view_0.UpDirection;
			List<(int, string, double, string, string, double, double, double, bool)> list5 = new List<(int, string, double, string, string, double, double, double, bool)>();
			double num2 = list4.Min(((Wall wall, string levelName, double elevation, string shapeName, string rebarNumber, Rebar representative, List<Rebar> allBars) bg) => bg.elevation);
			double num3 = list4.Max(((Wall wall, string levelName, double elevation, string shapeName, string rebarNumber, Rebar representative, List<Rebar> allBars) bg) => bg.elevation);
			for (int num4 = 0; num4 < list4.Count; num4++)
			{
				(Wall, string, double, string, string, Rebar, List<Rebar>) tuple = list4[num4];
				double item4 = 0.0;
				double item5 = 0.0;
				double item6 = 0.0;
				bool item7 = false;
				try
				{
					BoundingBoxXYZ boundingBoxXYZ3 = ((Element)tuple.Item6).get_BoundingBox((View)null);
					if (boundingBoxXYZ3 != null)
					{
						item4 = boundingBoxXYZ3.Min.Z;
						item5 = boundingBoxXYZ3.Max.Z;
						XYZ source = (boundingBoxXYZ3.Min + boundingBoxXYZ3.Max) / 2.0;
						item6 = rightDirection.DotProduct(source);
					}
				}
				catch
				{
				}
				try
				{
					IList<Curve> centerlineCurves = tuple.Item6.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
					if (centerlineCurves != null)
					{
						Line line = null;
						double num5 = 0.0;
						foreach (Curve item20 in centerlineCurves)
						{
							if (item20 is Line line2 && Math.Abs((line2.GetEndPoint(1) - line2.GetEndPoint(0)).Normalize().DotProduct(upDirection)) > 0.7 && line2.Length > num5)
							{
								num5 = line2.Length;
								line = line2;
							}
						}
						if (line != null)
						{
							XYZ source2 = (line.GetEndPoint(0) + line.GetEndPoint(1)) / 2.0;
							item6 = rightDirection.DotProduct(source2);
						}
					}
				}
				catch
				{
				}
				if (!(tuple.Item3 <= num2 + 0.01) && tuple.Item3 < num3 - 0.01)
				{
					try
					{
						IList<Curve> centerlineCurves2 = tuple.Item6.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
						if (centerlineCurves2 != null)
						{
							foreach (Curve item21 in centerlineCurves2)
							{
								if (item21 is Line line3 && Math.Abs((line3.GetEndPoint(1) - line3.GetEndPoint(0)).Normalize().DotProduct(upDirection)) < 0.5 && !(line3.Length <= 125.0 / 762.0))
								{
									item7 = true;
									break;
								}
							}
						}
					}
					catch
					{
					}
				}
				list5.Add((num4, tuple.Item2, tuple.Item3, tuple.Item4, tuple.Item5, item4, item5, item6, item7));
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			int num6 = 0;
			double num7 = 6.561679790026247;
			List<IGrouping<double, (int, string, double, string, string, double, double, double, bool)>> list6 = list5.GroupBy(((int idx, string levelName, double elevation, string shapeName, string rebarNumber, double zMin, double zMax, double uPos, bool isHorizontalBent) g) => g.elevation).OrderBy((IGrouping<double, (int idx, string levelName, double elevation, string shapeName, string rebarNumber, double zMin, double zMax, double uPos, bool isHorizontalBent)> lg) => lg.Key).ToList();
			List<(int, double, string, double)> list7 = new List<(int, double, string, double)>();
			foreach (IGrouping<double, (int, string, double, string, string, double, double, double, bool)> item22 in list6)
			{
				List<(int, string, double, string, string, double, double, double, bool)> list8 = item22.OrderBy(((int idx, string levelName, double elevation, string shapeName, string rebarNumber, double zMin, double zMax, double uPos, bool isHorizontalBent) g) => g.uPos).ToList();
				List<(int, double, string, double)> list9 = new List<(int, double, string, double)>();
				HashSet<int> hashSet2 = new HashSet<int>();
				foreach (var item23 in list8)
				{
					int num8 = -1;
					if (!item23.Item9)
					{
						if (list7.Count > 0)
						{
							foreach (var item24 in list7.OrderBy(((int chainId, double zMax, string shapeName, double uPos) p) => p.uPos).ToList())
							{
								if (!hashSet2.Contains(item24.Item1) && !(Math.Abs(item24.Item2 - item23.Item6) >= num7))
								{
									(num8, _, _, _) = item24;
									hashSet2.Add(item24.Item1);
									break;
								}
							}
						}
						if (num8 < 0)
						{
							num8 = num6++;
						}
						dictionary[item23.Item1] = num8;
						list9.Add((num8, item23.Item7, item23.Item4, item23.Item8));
					}
					else
					{
						num8 = num6++;
						dictionary[item23.Item1] = num8;
					}
				}
				list7 = list9;
			}
			double num9 = m8VC5p8Dsu8.BendingDetailOffsetX / 304.8;
			double num10 = m8VC5p8Dsu8.BendingDetailSpacingX / 304.8;
			Dictionary<long, XYZ> dictionary2 = new Dictionary<long, XYZ>();
			Dictionary<long, XYZ> dictionary3 = new Dictionary<long, XYZ>();
			XYZ xYZ = null;
			double num11 = double.MinValue;
			foreach (Wall item25 in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ4 = ((Element)item25).get_BoundingBox(view_0);
				if (boundingBoxXYZ4 != null)
				{
					XYZ xYZ2 = (boundingBoxXYZ4.Min + boundingBoxXYZ4.Max) / 2.0;
					double num12 = Math.Abs(rightDirection.DotProduct(boundingBoxXYZ4.Max - boundingBoxXYZ4.Min)) / 2.0;
					XYZ xYZ3 = xYZ2 + rightDirection * num12;
					dictionary2[item25.Id.Value] = xYZ3;
					dictionary3[item25.Id.Value] = xYZ2;
					double num13 = rightDirection.DotProduct(xYZ3 - XYZ.Zero);
					if (num13 > num11)
					{
						num11 = num13;
						xYZ = xYZ3;
					}
				}
			}
			if (xYZ == null)
			{
				return;
			}
			ElementId viewTemplateId = view_0.ViewTemplateId;
			bool flag = false;
			try
			{
				if (viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
				{
					view_0.ViewTemplateId = ElementId.InvalidElementId;
					flag = true;
				}
				if (view_0.DetailLevel != ViewDetailLevel.Fine)
				{
					view_0.DetailLevel = ViewDetailLevel.Fine;
				}
				Po3C5dWGTXT.Regenerate();
			}
			catch
			{
			}
			List<(Element, string, double, string, int, IndependentTag, XYZ, Rebar, List<Rebar>)> list10 = new List<(Element, string, double, string, int, IndependentTag, XYZ, Rebar, List<Rebar>)>();
			try
			{
				for (int num14 = 0; num14 < list4.Count; num14++)
				{
					(Wall, string, double, string, string, Rebar, List<Rebar>) tuple3 = list4[num14];
					Rebar item8 = tuple3.Item6;
					string item9 = tuple3.Item4;
					string item10 = tuple3.Item2;
					long value = tuple3.Item1.Id.Value;
					double num15 = ((!dictionary3.ContainsKey(value)) ? xYZ : dictionary3[value]).Z;
					try
					{
						BoundingBoxXYZ boundingBoxXYZ5 = ((Element)item8).get_BoundingBox((View)null);
						if (boundingBoxXYZ5 != null)
						{
							num15 = (boundingBoxXYZ5.Min.Z + boundingBoxXYZ5.Max.Z) / 2.0;
						}
					}
					catch
					{
					}
					double num16 = num15 - xYZ.Z;
					XYZ xYZ4 = xYZ + rightDirection * num9 + upDirection * num16;
					int item11 = (dictionary.ContainsKey(num14) ? dictionary[num14] : 0);
					if (TuvCusav875 == null || !((MethodInfo?)iwECuVgsdoe != null))
					{
						continue;
					}
					Element element2 = (Element)TuvCusav875;
					if (!string.IsNullOrEmpty(m8VC5p8Dsu8.SelectedBendingDetailTypeName))
					{
						Element element3 = new FilteredElementCollector(Po3C5dWGTXT).OfClass(ajHC5zlEPQR).FirstOrDefault((Element element_0) => element_0.Name == m8VC5p8Dsu8.SelectedBendingDetailTypeName);
						if (element3 != null)
						{
							element2 = element3;
						}
					}
					if (element2 == null)
					{
						continue;
					}
					bool flag2 = false;
					ViewSection viewSection = view_0 as ViewSection;
					try
					{
						if (viewSection != null)
						{
							Parameter parameter3 = ((Element)viewSection).get_Parameter(BuiltInParameter.VIEWER_BOUND_FAR_CLIPPING);
							if (parameter3 != null && parameter3.AsInteger() != 0)
							{
								flag2 = true;
								parameter3.Set(0);
							}
						}
					}
					catch
					{
					}
					bool flag3 = false;
					int[] array = new int[2] { 0, 1 };
					foreach (int num18 in array)
					{
						if (flag3)
						{
							break;
						}
						try
						{
							object[] parameters = new object[7] { Po3C5dWGTXT, view_0.Id, item8.Id, num18, element2, xYZ4, 0.0 };
							if (((MethodBase)iwECuVgsdoe).Invoke((object?)null, parameters) is Element item12)
							{
								list10.Add((item12, item10, tuple3.Item3, item9, item11, null, xYZ4, item8, tuple3.Item7));
								flag3 = true;
								int_0++;
							}
						}
						catch
						{
						}
					}
					if (flag2 && viewSection != null)
					{
						try
						{
							((Element)viewSection).get_Parameter(BuiltInParameter.VIEWER_BOUND_FAR_CLIPPING)?.Set(1);
						}
						catch
						{
						}
					}
				}
				Po3C5dWGTXT.Regenerate();
				List<IGrouping<int, (Element, string, double, string, int, IndependentTag, XYZ, Rebar, List<Rebar>)>> list11 = list10.GroupBy(((Element bd, string levelName, double elevation, string shapeName, int shapeCol, IndependentTag tag, XYZ targetOrigin, Rebar representative, List<Rebar> allBars) b) => b.shapeCol).OrderBy((IGrouping<int, (Element bd, string levelName, double elevation, string shapeName, int shapeCol, IndependentTag tag, XYZ targetOrigin, Rebar representative, List<Rebar> allBars)> g) => g.Key).ToList();
				Dictionary<int, double> dictionary4 = new Dictionary<int, double>();
				foreach (IGrouping<int, (Element, string, double, string, int, IndependentTag, XYZ, Rebar, List<Rebar>)> item26 in list11)
				{
					double num19 = 0.0;
					foreach (var item27 in item26)
					{
						Element item13 = item27.Item1;
						if (item13 == null || !item13.IsValidObject)
						{
							continue;
						}
						BoundingBoxXYZ boundingBoxXYZ6 = item13.get_BoundingBox(view_0);
						if (boundingBoxXYZ6 != null)
						{
							double num20 = Math.Abs(rightDirection.DotProduct(boundingBoxXYZ6.Max - boundingBoxXYZ6.Min));
							if (num20 > num19)
							{
								num19 = num20;
							}
						}
					}
					dictionary4[item26.Key] = num19;
				}
				Dictionary<int, double> dictionary5 = new Dictionary<int, double>();
				double num21 = num9;
				double num22 = 125.0 / 762.0;
				foreach (IGrouping<int, (Element, string, double, string, int, IndependentTag, XYZ, Rebar, List<Rebar>)> item28 in list11)
				{
					double num23 = ((!dictionary4.ContainsKey(item28.Key)) ? 0.0 : dictionary4[item28.Key]);
					dictionary5[item28.Key] = num21;
					num21 += num23 + num22 + num10;
				}
				foreach (IGrouping<int, (Element, string, double, string, int, IndependentTag, XYZ, Rebar, List<Rebar>)> item29 in list11)
				{
					double num24 = dictionary5[item29.Key];
					List<(Element, string, double, string, int, IndependentTag, XYZ, Rebar, List<Rebar>)> list12 = item29.OrderBy(((Element bd, string levelName, double elevation, string shapeName, int shapeCol, IndependentTag tag, XYZ targetOrigin, Rebar representative, List<Rebar> allBars) b) => b.elevation).ToList();
					for (int num25 = 0; num25 < list12.Count; num25++)
					{
						Element item14 = list12[num25].Item1;
						if (item14 == null || !item14.IsValidObject)
						{
							continue;
						}
						BoundingBoxXYZ boundingBoxXYZ7 = item14.get_BoundingBox(view_0);
						if (boundingBoxXYZ7 != null)
						{
							double num26 = Math.Min(rightDirection.DotProduct(boundingBoxXYZ7.Min - xYZ), rightDirection.DotProduct(boundingBoxXYZ7.Max - xYZ));
							double num27 = ((num25 % 2 != 1) ? 0.0 : num22);
							double num28 = num24 + num27 - num26;
							if (Math.Abs(num28) > 0.001)
							{
								XYZ translation = rightDirection * num28;
								ElementTransformUtils.MoveElement(Po3C5dWGTXT, item14.Id, translation);
							}
						}
					}
				}
				Po3C5dWGTXT.Regenerate();
				for (int num29 = 0; num29 < list10.Count; num29++)
				{
					(Element, string, double, string, int, IndependentTag, XYZ, Rebar, List<Rebar>) tuple4 = list10[num29];
					var (element4, _, _, _, _, _, _, _, _) = tuple4;
					if (element4 == null || !element4.IsValidObject)
					{
						continue;
					}
					try
					{
						XYZ xyz_2 = epDC51hSld6(view_0, element4, tuple4.Item7);
						bool bool_ = OAkC57cEDVO(view_0, element4, xyz_2);
						IndependentTag independentTag = lNkC5OpMgnR(view_0, tuple4.Item9, xyz_2, bool_);
						if (independentTag != null)
						{
							int_1++;
							list10[num29] = (tuple4.Item1, tuple4.Item2, tuple4.Item3, tuple4.Item4, tuple4.Item5, independentTag, tuple4.Item7, tuple4.Item8, tuple4.Item9);
						}
					}
					catch (Exception ex)
					{
						LogHelper.dJPnYzDI6v1("[TAG-MAIN] Failed for shape=" + tuple4.Item4, ex);
					}
				}
				return;
			}
			finally
			{
				if (flag && viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
				{
					try
					{
						view_0.ViewTemplateId = viewTemplateId;
					}
					catch
					{
					}
				}
			}
		}
		LogHelper.WjZndVAcK3k($"[BD-WALL] Khong co bar cho wallRebarsMap. mainBarsInput count={list_1.Count}");
	}

	private XYZ epDC51hSld6(View view_0, Element element_0, XYZ xyz_0)
	{
		if (element_0 == null || !element_0.IsValidObject)
		{
			return xyz_0;
		}
		XYZ J7IRxduFDvS = view_0.UpDirection;
		XYZ qCsRxtSfuMt = null;
		double ogJRxp3TCdy = 0.0;
		try
		{
			Options options = new Options
			{
				View = view_0,
				ComputeReferences = true
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					os0C5o4238n(item);
					void os0C5o4238n(object object_3)
					{
						if (object_3 is Line line)
						{
							if (!(Math.Abs((line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize().DotProduct(J7IRxduFDvS)) <= 0.8) && line.Length > ogJRxp3TCdy)
							{
								ogJRxp3TCdy = line.Length;
								qCsRxtSfuMt = (line.GetEndPoint(0) + line.GetEndPoint(1)) / 2.0;
							}
						}
						else if (object_3 is GeometryInstance geometryInstance)
						{
							foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
							{
								os0C5o4238n(item2);
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		if (qCsRxtSfuMt != null)
		{
			return qCsRxtSfuMt;
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0);
			if (boundingBoxXYZ != null)
			{
				return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
			}
		}
		catch
		{
		}
		return xyz_0;
	}

	private bool OAkC57cEDVO(View view_0, Element element_0, XYZ xyz_0)
	{
		if (element_0 != null)
		{
			XYZ NtTRmnsDdiK = view_0.RightDirection;
			XYZ hbBRmVsUkvN = view_0.UpDirection;
			double lrdRmHQGqND = (xyz_0 - view_0.Origin).DotProduct(NtTRmnsDdiK);
			double TKhRmsGpqar = (xyz_0 - view_0.Origin).DotProduct(hbBRmVsUkvN);
			try
			{
				Type type = element_0.GetType();
				PropertyInfo propertyInfo = type.GetProperty("DimensionPosition") ?? type.GetProperty("DimensionTextPosition") ?? type.GetProperty("TextPosition");
				if (propertyInfo != null)
				{
					object value = propertyInfo.GetValue(element_0);
					if (value != null)
					{
						string text = value.ToString().ToLower();
						LogHelper.Log($"[BD-PROP-POS] RebarBendingDetail prop '{propertyInfo.Name}' = '{text}'");
						if (text.Contains("right") || text.Contains("1"))
						{
							return false;
						}
						if (text.Contains("left") || text.Contains("0"))
						{
							return true;
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				List<Element> list = new List<Element> { element_0 };
				ElementId typeId = element_0.GetTypeId();
				if (typeId != ElementId.InvalidElementId)
				{
					Element element = Po3C5dWGTXT.GetElement(typeId);
					if (element != null)
					{
						list.Add(element);
					}
				}
				foreach (Element item in list)
				{
					foreach (Parameter parameter in item.Parameters)
					{
						if (parameter == null || parameter.Definition == null)
						{
							continue;
						}
						string text2 = parameter.Definition.Name.ToLower();
						if (!text2.Contains("dimension") && !text2.Contains("text") && !text2.Contains("position") && !text2.Contains("vi tri") && !text2.Contains("side"))
						{
							continue;
						}
						string text3 = parameter.AsValueString() ?? parameter.AsString() ?? "";
						if (!string.IsNullOrEmpty(text3))
						{
							string text4 = text3.ToLower();
							if (text4.Contains("right") || text4.Contains("phai"))
							{
								return false;
							}
							if (text4.Contains("left") || text4.Contains("trai"))
							{
								return true;
							}
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				Options options = new Options
				{
					View = view_0,
					ComputeReferences = true
				};
				GeometryElement geometryElement = element_0.get_Geometry(options);
				int rXTRmUZ1pJW;
				int aiDRmLtdPwh;
				if (geometryElement != null)
				{
					rXTRmUZ1pJW = 0;
					aiDRmLtdPwh = 0;
					foreach (GeometryObject item2 in geometryElement)
					{
						PoTC5k5j7ke(item2);
					}
					LogHelper.Log($"[BD-POS-CHECK] BD Id={element_0.Id.Value}: stemU={lrdRmHQGqND:F3}, leftCount={rXTRmUZ1pJW}, rightCount={aiDRmLtdPwh}");
					if (rXTRmUZ1pJW > 0 || aiDRmLtdPwh > 0)
					{
						return rXTRmUZ1pJW >= aiDRmLtdPwh;
					}
				}
				void PoTC5k5j7ke(object object_3)
				{
					if (!(object_3 is GeometryInstance geometryInstance))
					{
						if (object_3 is Line line)
						{
							XYZ endPoint = line.GetEndPoint(0);
							XYZ endPoint2 = line.GetEndPoint(1);
							XYZ xYZ = (endPoint + endPoint2) / 2.0;
							double num = (xYZ - view_0.Origin).DotProduct(hbBRmVsUkvN);
							double num2 = (xYZ - view_0.Origin).DotProduct(NtTRmnsDdiK);
							if (Math.Abs(num - TKhRmsGpqar) < 4.0)
							{
								double num3 = num2 - lrdRmHQGqND;
								double num4 = Math.Abs(num3);
								if (num4 > 25.0 / 762.0 && num4 < 625.0 / 762.0)
								{
									if (!(num3 < 0.0))
									{
										aiDRmLtdPwh++;
									}
									else
									{
										rXTRmUZ1pJW++;
									}
								}
							}
						}
					}
					else
					{
						GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
						if (instanceGeometry != null)
						{
							foreach (GeometryObject item3 in instanceGeometry)
							{
								PoTC5k5j7ke(item3);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k("Loi khi quet geometry Text Position BD: " + ex.Message);
			}
			return true;
		}
		return true;
	}

	private IndependentTag lNkC5OpMgnR(View view_0, List<Rebar> list_0, XYZ xyz_0, bool bool_1 = true)
	{
		if (!string.IsNullOrEmpty(m8VC5p8Dsu8.SelectedMainBarTagTypeName))
		{
			if (list_0 == null || list_0.Count == 0)
			{
				return null;
			}
			FamilySymbol familySymbol = new FilteredElementCollector(Po3C5dWGTXT).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol familySymbol_0) => familySymbol_0.Name == m8VC5p8Dsu8.SelectedMainBarTagTypeName);
			if (familySymbol != null)
			{
				List<Reference> list = new List<Reference>();
				foreach (Rebar item in list_0)
				{
					try
					{
						Reference reference = null;
						IList<Subelement> subelements = item.GetSubelements();
						if (subelements != null && subelements.Count > 0)
						{
							reference = subelements[0].GetReference();
						}
						if (reference == null)
						{
							reference = new Reference(item);
						}
						list.Add(reference);
					}
					catch
					{
					}
				}
				if (list.Count != 0)
				{
					double num = Math.Abs(m8VC5p8Dsu8.MainBarTagOffsetX);
					if (!(num >= 1.0))
					{
						num = 120.0;
					}
					double num2 = ((!bool_1) ? (-1.0) : 1.0);
					XYZ xYZ = xyz_0 + view_0.RightDirection * (num2 * num / 304.8) + view_0.UpDirection * (m8VC5p8Dsu8.MainBarTagOffsetY / 304.8);
					IndependentTag independentTag = IndependentTag.Create(Po3C5dWGTXT, view_0.Id, list[0], addLeader: false, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Vertical, xYZ);
					try
					{
						independentTag.ChangeTypeId(familySymbol.Id);
					}
					catch
					{
					}
					try
					{
						independentTag.TagHeadPosition = xYZ;
					}
					catch
					{
					}
					if (list.Count > 1)
					{
						for (int num3 = 1; num3 < list.Count; num3++)
						{
							try
							{
								independentTag.AddReferences(new List<Reference> { list[num3] });
							}
							catch
							{
							}
						}
					}
					return independentTag;
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private DimensionType d29C5q1m3JT()
	{
		DimensionType dimensionType = null;
		if (!string.IsNullOrEmpty(m8VC5p8Dsu8.SelectedDimensionTypeName))
		{
			dimensionType = new FilteredElementCollector(Po3C5dWGTXT).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType dimensionType_0) => dimensionType_0.Name == m8VC5p8Dsu8.SelectedDimensionTypeName);
		}
		if (dimensionType == null)
		{
			dimensionType = new FilteredElementCollector(Po3C5dWGTXT).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType x) => x.StyleType == DimensionStyleType.Linear);
		}
		return dimensionType;
	}

	private Reference Ju1C5guiF6e(View view_0, Element element_0)
	{
		GeometryElement geometryElement = null;
		using (Options options = new Options
		{
			View = view_0,
			ComputeReferences = true,
			IncludeNonVisibleObjects = true
		})
		{
			geometryElement = element_0.get_Geometry(options);
		}
		if (!(geometryElement == null))
		{
			XYZ viewDirection = view_0.ViewDirection;
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid solid))
				{
					continue;
				}
				try
				{
					if (solid.Faces == null || solid.Faces.Size <= 0)
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(viewDirection)) > 0.99 && face.Reference != null)
						{
							return face.Reference;
						}
					}
				}
				catch
				{
				}
			}
			return new Reference(element_0);
		}
		return null;
	}

	private void xPjC5aQM8OU(Wall wall_0, View view_0, out Reference reference_0, out Reference reference_1, out Reference reference_2, out Reference reference_3, out BoundingBoxXYZ boundingBoxXYZ_0)
	{
		reference_0 = (reference_1 = (reference_2 = (reference_3 = null)));
		boundingBoxXYZ_0 = ((Element)wall_0).get_BoundingBox(view_0);
		GeometryElement geometryElement = null;
		using (Options options = new Options
		{
			View = view_0,
			ComputeReferences = true,
			IncludeNonVisibleObjects = true
		})
		{
			geometryElement = ((Element)wall_0).get_Geometry(options);
		}
		if (geometryElement == null)
		{
			return;
		}
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		List<Tuple<Reference, double>> list = new List<Tuple<Reference, double>>();
		List<Tuple<Reference, double>> list2 = new List<Tuple<Reference, double>>();
		foreach (GeometryObject item3 in geometryElement)
		{
			if (!(item3 is Solid solid))
			{
				continue;
			}
			try
			{
				foreach (Face face in solid.Faces)
				{
					if (!(face is PlanarFace { FaceNormal: var faceNormal } planarFace))
					{
						continue;
					}
					XYZ xYZ = planarFace.Evaluate(planarFace.GetBoundingBox().Min);
					if (Math.Abs(faceNormal.DotProduct(rightDirection)) <= 0.9)
					{
						if (Math.Abs(faceNormal.DotProduct(upDirection)) > 0.9)
						{
							double item = xYZ.DotProduct(upDirection);
							list2.Add(new Tuple<Reference, double>(face.Reference, item));
						}
					}
					else
					{
						double item2 = xYZ.DotProduct(rightDirection);
						list.Add(new Tuple<Reference, double>(face.Reference, item2));
					}
				}
			}
			catch
			{
			}
		}
		if (list.Count >= 2)
		{
			list = list.OrderBy((Tuple<Reference, double> x) => x.Item2).ToList();
			reference_0 = list.First().Item1;
			reference_1 = list.Last().Item1;
		}
		if (list2.Count >= 2)
		{
			list2 = list2.OrderBy((Tuple<Reference, double> x) => x.Item2).ToList();
			reference_3 = list2.First().Item1;
			reference_2 = list2.Last().Item1;
		}
	}

	private void yS1C5Kdh88V(View view_0)
	{
		List<ElementId> list = new List<ElementId>();
		if (m8VC5p8Dsu8.CleanupTags)
		{
			try
			{
				List<ElementId> list2 = (from t in new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).OfClass(typeof(IndependentTag))
					select t.Id).ToList();
				if (list2.Any())
				{
					list.AddRange(list2);
				}
			}
			catch
			{
			}
		}
		if (m8VC5p8Dsu8.CleanupDimensions)
		{
			try
			{
				List<ElementId> list3 = (from Dimension d in new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).OfClass(typeof(Dimension))
					where !(d is SpotDimension)
					select d.Id).ToList();
				if (list3.Any())
				{
					list.AddRange(list3);
				}
			}
			catch
			{
			}
		}
		if (m8VC5p8Dsu8.CleanupBendingDetails)
		{
			try
			{
				List<ElementId> list4 = (from x in new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).OfCategory(BuiltInCategory.OST_MultiSurface).WhereElementIsNotElementType()
					select x.Id).ToList();
				if (list4.Any())
				{
					list.AddRange(list4);
				}
			}
			catch
			{
			}
		}
		if (m8VC5p8Dsu8.CleanupBreakLines)
		{
			try
			{
				List<ElementId> list5 = (from FamilyInstance fi in new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).OfClass(typeof(FamilyInstance))
					where fi.Category != null && fi.Category.BuiltInCategory == BuiltInCategory.OST_DetailComponents
					select fi.Id).ToList();
				if (list5.Any())
				{
					list.AddRange(list5);
				}
			}
			catch
			{
			}
		}
		if (m8VC5p8Dsu8.CleanupBreakLines)
		{
			try
			{
				List<ElementId> list6 = (from l in new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).OfCategory(BuiltInCategory.OST_Lines).WhereElementIsNotElementType()
					select l.Id).ToList();
				if (list6.Any())
				{
					list.AddRange(list6);
				}
			}
			catch
			{
			}
		}
		if (m8VC5p8Dsu8.CleanupTextNotes)
		{
			try
			{
				List<ElementId> list7 = (from tn in new FilteredElementCollector(Po3C5dWGTXT, view_0.Id).OfClass(typeof(TextNote))
					select tn.Id).ToList();
				if (list7.Any())
				{
					list.AddRange(list7);
				}
			}
			catch
			{
			}
		}
		if (!list.Any())
		{
			return;
		}
		try
		{
			Po3C5dWGTXT.Delete(list);
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi xoa batch, dang thu xoa tung phan tu: " + ex.Message);
			foreach (ElementId item in list)
			{
				try
				{
					Po3C5dWGTXT.Delete(item);
				}
				catch
				{
				}
			}
		}
	}

	[CompilerGenerated]
	private bool CVHC5EhGiZQ(FamilySymbol familySymbol_0)
	{
		return familySymbol_0.Name == m8VC5p8Dsu8.SelectedStirrupTagTypeName;
	}

	[CompilerGenerated]
	private bool K6LC54jfV8b(Element element_0)
	{
		return element_0.Name == m8VC5p8Dsu8.SelectedBendingDetailTypeName;
	}

	[CompilerGenerated]
	private bool zWkC5A34fhn(FamilySymbol familySymbol_0)
	{
		return familySymbol_0.Name == m8VC5p8Dsu8.SelectedMainBarTagTypeName;
	}

	[CompilerGenerated]
	private bool C1GC5FiQpWG(DimensionType dimensionType_0)
	{
		return dimensionType_0.Name == m8VC5p8Dsu8.SelectedDimensionTypeName;
	}

	internal static bool ThI9OSwFE8yqk6VUkSrL()
	{
		return CbKTR3wFKFDfTmfvJ7kV == null;
	}
}
