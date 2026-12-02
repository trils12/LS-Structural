using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class PolylineBeamProfilePicker
{
	private class HJPlJSJnwnRviUXjZejt
	{
		public DamGayKhuc2DVec2 A;

		public DamGayKhuc2DVec2 B;

		internal static object XSd8aS2S7Nh3bHw36qwc;

		public double MinX => Math.Min(A.X, B.X);

		public double MaxX => Math.Max(A.X, B.X);

		public double MidX => 0.5 * (A.X + B.X);

		public double MidY => 0.5 * (A.Y + B.Y);

		public double Dx => Math.Abs(B.X - A.X);

		public double Dy => Math.Abs(B.Y - A.Y);

		internal static bool zGWNRv2SO21h7ifUe5wD()
		{
			return XSd8aS2S7Nh3bHw36qwc == null;
		}
	}

	internal static object OiaXWUQm3aL9QtAgpAe5;

	public static bool wVueRqBj6nE(UIDocument uidocument_0, PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, out string string_0)
	{
		string_0 = string.Empty;
		if (uidocument_0?.Document != null)
		{
			IList<Reference> list = null;
			try
			{
				SelectionPromptBanner.Show("CHỌN BIÊN DẠNG 2D DẦM GÃY KHÚC & CỘT (KIỂU KATAPRO)", "Quét chọn các nét DetailLine / ModelLine của biên trên dầm, biên dưới dầm và các nét cột", "Nhấn Finish trên thanh Options (hoặc ESC) để hoàn tất");
				try
				{
					list = uidocument_0.Selection.PickObjects(ObjectType.Element, new PolylineBeamLineSelectionFilter(), "Quét chọn các nét biên dạng 2D của dầm và cột rồi bấm Finish");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					string_0 = "Đã hủy chọn biên dạng 2D.";
					return false;
				}
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (list == null || list.Count == 0)
			{
				string_0 = "Chưa chọn nét 2D nào.";
				return false;
			}
			Document document = uidocument_0.Document;
			View activeView = uidocument_0.ActiveView;
			List<HJPlJSJnwnRviUXjZejt> list2 = b8LeRKFgnEj(document, activeView, list);
			if (list2.Count == 0)
			{
				string_0 = "Không đọc được đoạn thẳng 2D hợp lệ từ các đối tượng đã chọn.";
				return false;
			}
			List<HJPlJSJnwnRviUXjZejt> list3 = (from s in list2
				where !(s.Dx >= 20.0) && s.Dy > 120.0
				orderby s.MidX
				select s).ToList();
			List<HJPlJSJnwnRviUXjZejt> list4 = (from s in list2
				where s.Dx >= 120.0
				orderby s.MinX
				select s).ToList();
			if (list4.Count != 0)
			{
				List<Tuple<double, double>> list5 = new List<Tuple<double, double>>();
				bool[] array = new bool[list3.Count];
				for (int num = 0; num < list3.Count; num++)
				{
					if (array[num])
					{
						continue;
					}
					for (int num2 = num + 1; num2 < list3.Count; num2++)
					{
						if (!array[num2])
						{
							double num3 = Math.Abs(list3[num2].MidX - list3[num].MidX);
							if (num3 >= 120.0 && num3 <= 850.0)
							{
								double item = 0.5 * (list3[num].MidX + list3[num2].MidX);
								list5.Add(Tuple.Create(item, Math.Round(num3 / 10.0) * 10.0));
								array[num] = true;
								array[num2] = true;
								break;
							}
						}
					}
				}
				List<HJPlJSJnwnRviUXjZejt> list6 = new List<HJPlJSJnwnRviUXjZejt>();
				List<HJPlJSJnwnRviUXjZejt> list7 = new List<HJPlJSJnwnRviUXjZejt>();
				bool[] array2 = new bool[list4.Count];
				for (int num4 = 0; num4 < list4.Count; num4++)
				{
					if (array2[num4])
					{
						continue;
					}
					HJPlJSJnwnRviUXjZejt hJPlJSJnwnRviUXjZejt = list4[num4];
					int num5 = -1;
					double num6 = 0.0;
					for (int num7 = num4 + 1; num7 < list4.Count; num7++)
					{
						if (!array2[num7])
						{
							HJPlJSJnwnRviUXjZejt hJPlJSJnwnRviUXjZejt2 = list4[num7];
							double num8 = Math.Max(hJPlJSJnwnRviUXjZejt.MinX, hJPlJSJnwnRviUXjZejt2.MinX);
							double num9 = Math.Min(hJPlJSJnwnRviUXjZejt.MaxX, hJPlJSJnwnRviUXjZejt2.MaxX) - num8;
							double num10 = Math.Min(hJPlJSJnwnRviUXjZejt.Dx, hJPlJSJnwnRviUXjZejt2.Dx);
							if (num10 > 1.0 && num9 / num10 > 0.45 && Math.Abs(hJPlJSJnwnRviUXjZejt.MidY - hJPlJSJnwnRviUXjZejt2.MidY) >= 120.0 && Math.Abs(hJPlJSJnwnRviUXjZejt.MidY - hJPlJSJnwnRviUXjZejt2.MidY) <= 1500.0 && num9 > num6)
							{
								num6 = num9;
								num5 = num7;
							}
						}
					}
					if (num5 < 0)
					{
						array2[num4] = true;
						list6.Add(UKfeREySfqB(hJPlJSJnwnRviUXjZejt));
						continue;
					}
					HJPlJSJnwnRviUXjZejt hJPlJSJnwnRviUXjZejt3 = list4[num5];
					array2[num4] = true;
					array2[num5] = true;
					if (!(hJPlJSJnwnRviUXjZejt.MidY >= hJPlJSJnwnRviUXjZejt3.MidY))
					{
						list6.Add(UKfeREySfqB(hJPlJSJnwnRviUXjZejt3));
						list7.Add(UKfeREySfqB(hJPlJSJnwnRviUXjZejt));
					}
					else
					{
						list6.Add(UKfeREySfqB(hJPlJSJnwnRviUXjZejt));
						list7.Add(UKfeREySfqB(hJPlJSJnwnRviUXjZejt3));
					}
				}
				list6 = jrbeR49I1v6(list6.OrderBy((HJPlJSJnwnRviUXjZejt s) => s.MinX).ToList());
				if (list6.Count != 0)
				{
					double widthMm = ilfscAebLjMWyAgdBfn7_0.Segments.FirstOrDefault()?.WidthMm ?? 220.0;
					double num11 = ilfscAebLjMWyAgdBfn7_0.Segments.FirstOrDefault()?.HeightMm ?? 400.0;
					ilfscAebLjMWyAgdBfn7_0.Segments.Clear();
					ilfscAebLjMWyAgdBfn7_0.Nodes.Clear();
					ilfscAebLjMWyAgdBfn7_0.StartElevationMm = Math.Round(list6[0].A.Y / 10.0) * 10.0;
					for (int num12 = 0; num12 < list6.Count; num12++)
					{
						HJPlJSJnwnRviUXjZejt btSJn2JAOG5 = list6[num12];
						double num13 = Math.Max(200.0, Math.Round((btSJn2JAOG5.B.X - btSJn2JAOG5.A.X) / 10.0) * 10.0);
						double num14 = Math.Round((btSJn2JAOG5.B.Y - btSJn2JAOG5.A.Y) / 10.0) * 10.0;
						double d = Math.Atan2(num14, num13);
						double heightMm = num11;
						HJPlJSJnwnRviUXjZejt hJPlJSJnwnRviUXjZejt4 = list7.FirstOrDefault((HJPlJSJnwnRviUXjZejt b) => Math.Min(btSJn2JAOG5.MaxX, b.MaxX) - Math.Max(btSJn2JAOG5.MinX, b.MinX) > 0.35 * btSJn2JAOG5.Dx);
						if (hJPlJSJnwnRviUXjZejt4 != null)
						{
							double num15 = Math.Abs(btSJn2JAOG5.MidY - hJPlJSJnwnRviUXjZejt4.MidY) * Math.Cos(d);
							if (!(num15 < 150.0) && num15 <= 1500.0)
							{
								heightMm = Math.Round(num15 / 10.0) * 10.0;
							}
						}
						ilfscAebLjMWyAgdBfn7_0.Segments.Add(new PolylineBeamSegment
						{
							Index = num12 + 1,
							HorizontalLengthMm = num13,
							ElevationDeltaMm = num14,
							WidthMm = widthMm,
							HeightMm = heightMm,
							StirrupDiameter = 8,
							StirrupLegs = 2,
							SpacingSupportMm = 100.0,
							SpacingMidMm = 200.0,
							BotAddCount = 2,
							BotAddDiameter = ilfscAebLjMWyAgdBfn7_0.BotMainDiameter
						});
					}
					ilfscAebLjMWyAgdBfn7_0.eMxebjv1Q59();
					double EaxJnrLxCIp = list6[0].A.X;
					for (int num16 = 0; num16 < ilfscAebLjMWyAgdBfn7_0.Nodes.Count; num16++)
					{
						if (num16 > 0)
						{
							EaxJnrLxCIp = list6[num16 - 1].B.X;
						}
						PolylineBeamNode polylineBeamNode2 = ilfscAebLjMWyAgdBfn7_0.Nodes[num16];
						Tuple<double, double> tuple = list5.FirstOrDefault((Tuple<double, double> c) => Math.Abs(c.Item1 - EaxJnrLxCIp) <= Math.Max(300.0, c.Item2));
						if (tuple != null)
						{
							polylineBeamNode2.SupportKind = PolylineBeamSupportKind.Column;
							polylineBeamNode2.SupportWidthMm = tuple.Item2;
						}
						else
						{
							polylineBeamNode2.SupportKind = ((num16 != 0 && num16 != ilfscAebLjMWyAgdBfn7_0.Nodes.Count - 1) ? PolylineBeamSupportKind.FreeKnee : PolylineBeamSupportKind.Column);
							polylineBeamNode2.SupportWidthMm = ((polylineBeamNode2.SupportKind != PolylineBeamSupportKind.Column) ? 0.0 : 250.0);
						}
					}
					ilfscAebLjMWyAgdBfn7_0.lOWebxjvO6B();
					string_0 = $"Đã nhận diện {ilfscAebLjMWyAgdBfn7_0.Segments.Count} đoạn dầm và {list5.Count} cột gối đỡ từ biên dạng 2D.";
					return true;
				}
				string_0 = "Không thể ghép chuỗi biên trên của dầm.";
				return false;
			}
			string_0 = "Không tìm thấy nét dầm ngang/xiên (chiều dài ngang >= 120mm).";
			return false;
		}
		string_0 = "Chưa mở tài liệu Revit.";
		return false;
	}

	public static bool us9eRgIqjy6(UIDocument uidocument_0, PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, out string string_0)
	{
		string_0 = string.Empty;
		if (uidocument_0?.Document == null)
		{
			string_0 = "Chưa mở tài liệu Revit.";
			return false;
		}
		IList<Reference> list = null;
		try
		{
			SelectionPromptBanner.Show("CHỌN CHUỖI ĐƯỜNG DẪN 2D DẦM GÃY KHÚC", "Chọn các nét DetailLine / ModelLine nối tiếp nhau theo trục hoặc mép trên dầm", "Nhấn Finish trên thanh Options (hoặc ESC) để hoàn tất");
			try
			{
				list = uidocument_0.Selection.PickObjects(ObjectType.Element, new PolylineBeamLineSelectionFilter(), "Chọn các nét đường dẫn 2D của dầm rồi bấm Finish");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				string_0 = "Đã hủy chọn đường dẫn 2D.";
				return false;
			}
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
		if (list == null || list.Count == 0)
		{
			string_0 = "Chưa chọn nét đường dẫn nào.";
			return false;
		}
		List<HJPlJSJnwnRviUXjZejt> list_ = (from s in (from s in b8LeRKFgnEj(uidocument_0.Document, uidocument_0.ActiveView, list)
				where s.Dx >= 100.0
				select s).Select(UKfeREySfqB)
			orderby s.MinX
			select s).ToList();
		list_ = jrbeR49I1v6(list_);
		if (list_.Count != 0)
		{
			double widthMm = ilfscAebLjMWyAgdBfn7_0.Segments.FirstOrDefault()?.WidthMm ?? 220.0;
			double heightMm = ilfscAebLjMWyAgdBfn7_0.Segments.FirstOrDefault()?.HeightMm ?? 400.0;
			ilfscAebLjMWyAgdBfn7_0.Segments.Clear();
			ilfscAebLjMWyAgdBfn7_0.Nodes.Clear();
			ilfscAebLjMWyAgdBfn7_0.StartElevationMm = Math.Round(list_[0].A.Y / 10.0) * 10.0;
			for (int num = 0; num < list_.Count; num++)
			{
				HJPlJSJnwnRviUXjZejt hJPlJSJnwnRviUXjZejt = list_[num];
				double horizontalLengthMm = Math.Max(200.0, Math.Round((hJPlJSJnwnRviUXjZejt.B.X - hJPlJSJnwnRviUXjZejt.A.X) / 10.0) * 10.0);
				double elevationDeltaMm = Math.Round((hJPlJSJnwnRviUXjZejt.B.Y - hJPlJSJnwnRviUXjZejt.A.Y) / 10.0) * 10.0;
				ilfscAebLjMWyAgdBfn7_0.Segments.Add(new PolylineBeamSegment
				{
					Index = num + 1,
					HorizontalLengthMm = horizontalLengthMm,
					ElevationDeltaMm = elevationDeltaMm,
					WidthMm = widthMm,
					HeightMm = heightMm,
					StirrupDiameter = 8,
					StirrupLegs = 2,
					SpacingSupportMm = 100.0,
					SpacingMidMm = 200.0,
					BotAddCount = 2,
					BotAddDiameter = ilfscAebLjMWyAgdBfn7_0.BotMainDiameter
				});
			}
			ilfscAebLjMWyAgdBfn7_0.eMxebjv1Q59();
			ilfscAebLjMWyAgdBfn7_0.lOWebxjvO6B();
			string_0 = $"Đã tạo {ilfscAebLjMWyAgdBfn7_0.Segments.Count} đoạn dầm từ chuỗi đường dẫn 2D.";
			return true;
		}
		string_0 = "Không tìm thấy đoạn đường dẫn hợp lệ (chiều dài ngang >= 100mm).";
		return false;
	}

	public static bool vmHeRacZa0b(UIDocument uidocument_0, PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, out string string_0)
	{
		string_0 = string.Empty;
		if (uidocument_0?.Document != null)
		{
			IList<Reference> list = null;
			try
			{
				SelectionPromptBanner.Show("CHỌN CHUỖI DẦM 3D (DẦM MÁI / DẦM XIÊN / DẦM THANG)", "Quét chọn các cấu kiện Dầm 3D nối tiếp nhau (có thể chọn kèm Cột đỡ)", "Nhấn Finish trên thanh Options (hoặc ESC) để hoàn tất");
				try
				{
					list = uidocument_0.Selection.PickObjects(ObjectType.Element, new PolylineBeamWallSelectionFilter(), "Chọn chuỗi Dầm 3D rồi bấm Finish");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					string_0 = "Đã hủy chọn dầm 3D.";
					return false;
				}
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (list != null && list.Count != 0)
			{
				Document document = uidocument_0.Document;
				List<Element> list2 = new List<Element>();
				List<Element> list3 = new List<Element>();
				foreach (Reference item2 in list)
				{
					Element element = document.GetElement(item2);
					if (element?.Category != null)
					{
						switch ((long)element.Category.Id.bqynAg4Pog4())
						{
						case -2001330L:
						case -2000011L:
							list3.Add(element);
							break;
						case -2001320L:
							list2.Add(element);
							break;
						}
					}
				}
				if (list2.Count != 0)
				{
					List<Tuple<Element, XYZ, XYZ, double, double>> list4 = new List<Tuple<Element, XYZ, XYZ, double, double>>();
					foreach (Element item3 in list2)
					{
						if (item3.Location is LocationCurve locationCurve && locationCurve.Curve != null)
						{
							XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
							XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
							S1peRoE4iO0(item3, out var double_, out var double_2);
							list4.Add(Tuple.Create(item3, endPoint, endPoint2, double_, double_2));
						}
					}
					if (list4.Count == 0)
					{
						string_0 = "Các dầm được chọn không có LocationCurve hợp lệ.";
						return false;
					}
					XYZ source = new XYZ(1.0, 0.0, 0.0);
					foreach (Tuple<Element, XYZ, XYZ, double, double> item4 in list4)
					{
						XYZ xYZ = new XYZ(item4.Item3.X - item4.Item2.X, item4.Item3.Y - item4.Item2.Y, 0.0);
						if (!(xYZ.GetLength() <= 0.001))
						{
							source = xYZ.Normalize();
							break;
						}
					}
					XYZ item = list4[0].Item2;
					List<Tuple<Element, DamGayKhuc2DVec2, DamGayKhuc2DVec2, double, double>> list5 = new List<Tuple<Element, DamGayKhuc2DVec2, DamGayKhuc2DVec2, double, double>>();
					foreach (Tuple<Element, XYZ, XYZ, double, double> item5 in list4)
					{
						double double_3 = (item5.Item2 - item).DotProduct(source) * 304.8;
						double double_4 = item5.Item2.Z * 304.8;
						double double_5 = (item5.Item3 - item).DotProduct(source) * 304.8;
						double double_6 = item5.Item3.Z * 304.8;
						DamGayKhuc2DVec2 damGayKhuc2DVec22 = new DamGayKhuc2DVec2(double_3, double_4);
						DamGayKhuc2DVec2 damGayKhuc2DVec23 = new DamGayKhuc2DVec2(double_5, double_6);
						if (!(damGayKhuc2DVec22.X <= damGayKhuc2DVec23.X))
						{
							DamGayKhuc2DVec2 damGayKhuc2DVec24 = damGayKhuc2DVec22;
							damGayKhuc2DVec22 = damGayKhuc2DVec23;
							damGayKhuc2DVec23 = damGayKhuc2DVec24;
						}
						if (Math.Abs(damGayKhuc2DVec23.X - damGayKhuc2DVec22.X) >= 100.0)
						{
							list5.Add(Tuple.Create(item5.Item1, damGayKhuc2DVec22, damGayKhuc2DVec23, item5.Item4, item5.Item5));
						}
					}
					list5 = list5.OrderBy((Tuple<Element, DamGayKhuc2DVec2, DamGayKhuc2DVec2, double, double> x) => x.Item2.X).ToList();
					if (list5.Count == 0)
					{
						string_0 = "Không trích xuất được hình chiếu đứng hợp lệ từ các dầm đã chọn.";
						return false;
					}
					string text = list5[0].Item1.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
					if (!string.IsNullOrWhiteSpace(text))
					{
						ilfscAebLjMWyAgdBfn7_0.BeamName = text.Trim();
					}
					ilfscAebLjMWyAgdBfn7_0.Segments.Clear();
					ilfscAebLjMWyAgdBfn7_0.Nodes.Clear();
					ilfscAebLjMWyAgdBfn7_0.StartElevationMm = Math.Round(list5[0].Item2.Y / 10.0) * 10.0;
					for (int num = 0; num < list5.Count; num++)
					{
						Tuple<Element, DamGayKhuc2DVec2, DamGayKhuc2DVec2, double, double> tuple = list5[num];
						double horizontalLengthMm = Math.Max(200.0, Math.Round((tuple.Item3.X - tuple.Item2.X) / 10.0) * 10.0);
						double elevationDeltaMm = Math.Round((tuple.Item3.Y - tuple.Item2.Y) / 10.0) * 10.0;
						ilfscAebLjMWyAgdBfn7_0.Segments.Add(new PolylineBeamSegment
						{
							Index = num + 1,
							HorizontalLengthMm = horizontalLengthMm,
							ElevationDeltaMm = elevationDeltaMm,
							WidthMm = tuple.Item4,
							HeightMm = tuple.Item5,
							StirrupDiameter = 8,
							StirrupLegs = 2,
							SpacingSupportMm = 100.0,
							SpacingMidMm = 200.0,
							BotAddCount = 2,
							BotAddDiameter = ilfscAebLjMWyAgdBfn7_0.BotMainDiameter
						});
					}
					ilfscAebLjMWyAgdBfn7_0.eMxebjv1Q59();
					ilfscAebLjMWyAgdBfn7_0.lOWebxjvO6B();
					string_0 = $"Đã trích xuất {ilfscAebLjMWyAgdBfn7_0.Segments.Count} đoạn dầm từ mô hình 3D Revit.";
					return true;
				}
				string_0 = "Chưa chọn cấu kiện Dầm (Structural Framing) nào.";
				return false;
			}
			string_0 = "Chưa chọn cấu kiện nào.";
			return false;
		}
		string_0 = "Chưa mở tài liệu Revit.";
		return false;
	}

	private static List<HJPlJSJnwnRviUXjZejt> b8LeRKFgnEj(Document document_0, View view_0, IList<Reference> ilist_0)
	{
		List<HJPlJSJnwnRviUXjZejt> list = new List<HJPlJSJnwnRviUXjZejt>();
		object obj;
		if (view_0 != null)
		{
			obj = view_0.RightDirection;
			if (obj != null)
			{
				goto IL_0018;
			}
		}
		else
		{
			obj = null;
		}
		obj = XYZ.BasisX;
		goto IL_0018;
		IL_002b:
		object obj2;
		XYZ source = (XYZ)obj2;
		object obj3;
		if (view_0 != null)
		{
			obj3 = view_0.Origin;
			if (obj3 != null)
			{
				goto IL_003e;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = XYZ.Zero;
		goto IL_003e;
		IL_003e:
		XYZ xYZ = (XYZ)obj3;
		XYZ source2;
		foreach (Reference item in ilist_0)
		{
			Element element = document_0.GetElement(item);
			CurveElement obj4 = element as CurveElement;
			object obj5;
			if (obj4 != null)
			{
				obj5 = obj4.GeometryCurve;
				if (obj5 != null)
				{
					goto IL_0075;
				}
			}
			else
			{
				obj5 = null;
			}
			obj5 = (element?.Location as LocationCurve)?.Curve;
			goto IL_0075;
			IL_0075:
			Curve curve = (Curve)obj5;
			if (curve == null)
			{
				continue;
			}
			IList<XYZ> list3;
			if (curve is Line)
			{
				IList<XYZ> list2 = new List<XYZ>
				{
					curve.GetEndPoint(0),
					curve.GetEndPoint(1)
				};
				list3 = list2;
			}
			else
			{
				list3 = curve.Tessellate();
			}
			IList<XYZ> list4 = list3;
			for (int i = 0; i + 1 < list4.Count; i++)
			{
				XYZ xYZ2 = list4[i] - xYZ;
				XYZ xYZ3 = list4[i + 1] - xYZ;
				DamGayKhuc2DVec2 a = new DamGayKhuc2DVec2(xYZ2.DotProduct(source2) * 304.8, xYZ2.DotProduct(source) * 304.8);
				DamGayKhuc2DVec2 damGayKhuc2DVec22 = new DamGayKhuc2DVec2(xYZ3.DotProduct(source2) * 304.8, xYZ3.DotProduct(source) * 304.8);
				if (!(a.QXyeJ3dOjwH(damGayKhuc2DVec22) <= 10.0))
				{
					list.Add(new HJPlJSJnwnRviUXjZejt
					{
						A = a,
						B = damGayKhuc2DVec22
					});
				}
			}
		}
		return list;
		IL_0018:
		source2 = (XYZ)obj;
		if (view_0 != null)
		{
			obj2 = view_0.UpDirection;
			if (obj2 != null)
			{
				goto IL_002b;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = XYZ.BasisY;
		goto IL_002b;
	}

	private static HJPlJSJnwnRviUXjZejt UKfeREySfqB(object object_1)
	{
		if (((HJPlJSJnwnRviUXjZejt)object_1).A.X > ((HJPlJSJnwnRviUXjZejt)object_1).B.X)
		{
			return new HJPlJSJnwnRviUXjZejt
			{
				A = ((HJPlJSJnwnRviUXjZejt)object_1).B,
				B = ((HJPlJSJnwnRviUXjZejt)object_1).A
			};
		}
		return (HJPlJSJnwnRviUXjZejt)object_1;
	}

	private static List<HJPlJSJnwnRviUXjZejt> jrbeR49I1v6(List<HJPlJSJnwnRviUXjZejt> list_0)
	{
		if (list_0.Count > 1)
		{
			List<HJPlJSJnwnRviUXjZejt> list = new List<HJPlJSJnwnRviUXjZejt> { list_0[0] };
			for (int i = 1; i < list_0.Count; i++)
			{
				HJPlJSJnwnRviUXjZejt hJPlJSJnwnRviUXjZejt = list[list.Count - 1];
				HJPlJSJnwnRviUXjZejt hJPlJSJnwnRviUXjZejt2 = list_0[i];
				if (!(hJPlJSJnwnRviUXjZejt.B.QXyeJ3dOjwH(hJPlJSJnwnRviUXjZejt2.A) >= 80.0))
				{
					DamGayKhuc2DVec2 a = (hJPlJSJnwnRviUXjZejt.B - hJPlJSJnwnRviUXjZejt.A).V10eJTTfZ6g();
					DamGayKhuc2DVec2 b = (hJPlJSJnwnRviUXjZejt2.B - hJPlJSJnwnRviUXjZejt2.A).V10eJTTfZ6g();
					if (Math.Abs(DamGayKhuc2DVec2.Cross(a, b)) < 0.02)
					{
						hJPlJSJnwnRviUXjZejt.B = hJPlJSJnwnRviUXjZejt2.B;
						continue;
					}
				}
				list.Add(hJPlJSJnwnRviUXjZejt2);
			}
			return list;
		}
		return list_0;
	}

	private static void S1peRoE4iO0(Element element_0, out double double_0, out double double_1)
	{
		double_0 = 220.0;
		double_1 = 400.0;
		try
		{
			Element element = element_0.Document.GetElement(element_0.GetTypeId());
			if (element == null)
			{
				return;
			}
			string[] array = new string[6] { "b", "Width", "B", "BF", "Chiều rộng", "Be rong" };
			string[] array2 = new string[6] { "h", "Height", "H", "D", "Chiều cao", "Chieu cao" };
			string[] array3 = array;
			foreach (string name in array3)
			{
				Parameter parameter = element.LookupParameter(name);
				if (parameter != null && parameter.StorageType == StorageType.Double && parameter.AsDouble() > 0.05)
				{
					double_0 = Math.Round(parameter.AsDouble() * 304.8 / 5.0) * 5.0;
					break;
				}
			}
			array3 = array2;
			int i = 0;
			Parameter parameter2;
			while (true)
			{
				if (i < array3.Length)
				{
					string name2 = array3[i];
					parameter2 = element.LookupParameter(name2);
					if (parameter2 == null || parameter2.StorageType != StorageType.Double || !(parameter2.AsDouble() > 0.05))
					{
						i++;
						continue;
					}
					break;
				}
				return;
			}
			double_1 = Math.Round(parameter2.AsDouble() * 304.8 / 5.0) * 5.0;
		}
		catch
		{
		}
	}

	internal static bool tWhZhiQmZCStJsLZb6Wb()
	{
		return OiaXWUQm3aL9QtAgpAe5 == null;
	}
}
