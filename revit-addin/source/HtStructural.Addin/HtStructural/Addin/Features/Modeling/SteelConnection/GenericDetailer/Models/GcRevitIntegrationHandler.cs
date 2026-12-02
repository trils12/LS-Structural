using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Revit;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class GcRevitIntegrationHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private GcRevitAction XM0TN7dJ0pZ;

	[CompilerGenerated]
	private ConnectionModel? f9RTNORggrf;

	[CompilerGenerated]
	private List<PartSolid> uWRTNqev5uw = new List<PartSolid>();

	[CompilerGenerated]
	private Action<bool>? p9kTNgNt8DP;

	[CompilerGenerated]
	private Action<PickedMembersResult>? SmETNa3ShHZ;

	[CompilerGenerated]
	private Action<List<KeyValuePair<string, string>>>? DD4TNKt2FBD;

	[CompilerGenerated]
	private Action<string>? jeMTNEimXkC;

	private static object K5tad4rMUHEfLN0yQOaO;

	public GcRevitAction Action
	{
		[CompilerGenerated]
		get
		{
			return XM0TN7dJ0pZ;
		}
		[CompilerGenerated]
		set
		{
			XM0TN7dJ0pZ = value;
		}
	}

	public ConnectionModel? Model
	{
		[CompilerGenerated]
		get
		{
			return f9RTNORggrf;
		}
		[CompilerGenerated]
		set
		{
			f9RTNORggrf = value;
		}
	}

	public List<PartSolid> Solids
	{
		[CompilerGenerated]
		get
		{
			return uWRTNqev5uw;
		}
		[CompilerGenerated]
		set
		{
			uWRTNqev5uw = value;
		}
	}

	public Action<bool>? SetWindowVisibility
	{
		[CompilerGenerated]
		get
		{
			return p9kTNgNt8DP;
		}
		[CompilerGenerated]
		set
		{
			p9kTNgNt8DP = value;
		}
	}

	public Action<PickedMembersResult>? MembersPicked
	{
		[CompilerGenerated]
		get
		{
			return SmETNa3ShHZ;
		}
		[CompilerGenerated]
		set
		{
			SmETNa3ShHZ = value;
		}
	}

	public Action<List<KeyValuePair<string, string>>>? SheetsLoaded
	{
		[CompilerGenerated]
		get
		{
			return DD4TNKt2FBD;
		}
		[CompilerGenerated]
		set
		{
			DD4TNKt2FBD = value;
		}
	}

	public Action<string>? Completed
	{
		[CompilerGenerated]
		get
		{
			return jeMTNEimXkC;
		}
		[CompilerGenerated]
		set
		{
			jeMTNEimXkC = value;
		}
	}

	public string GetName()
	{
		return "HT: Tich hop mo hinh Revit cho Chi Tiet Lien Ket 3D";
	}

	public void Execute(UIApplication uiapplication_0)
	{
		GcRevitAction action = Action;
		Action = GcRevitAction.None;
		try
		{
			switch (action)
			{
			case GcRevitAction.LoadSheets:
				n0ETNhI0aAc(uiapplication_0);
				break;
			case GcRevitAction.CreateDirectShapes:
				pZNTNIL2PCU(uiapplication_0);
				break;
			case GcRevitAction.PickMembers:
				NNOTNwJ2Vxn(uiapplication_0);
				break;
			}
		}
		catch (Exception ex)
		{
			try
			{
				LogHelper.Log("Loi GcRevitIntegrationHandler: " + ex);
			}
			catch
			{
			}
			try
			{
				Completed?.Invoke("Lỗi thao tác Revit: " + ex.Message);
			}
			catch
			{
			}
		}
	}

	public static List<KeyValuePair<string, string>> y8HTNGEHLBI(Document document_0)
	{
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		if (document_0 == null || document_0.IsFamilyDocument)
		{
			return list;
		}
		foreach (ViewSheet item in (from ViewSheet s in new FilteredElementCollector(document_0).OfClass(typeof(ViewSheet))
			where !s.IsTemplate && !s.IsPlaceholder
			select s).OrderBy((ViewSheet s) => s.SheetNumber, StringComparer.OrdinalIgnoreCase).ToList())
		{
			list.Add(new KeyValuePair<string, string>(item.SheetNumber ?? "", item.Name ?? ""));
		}
		return list;
	}

	private void n0ETNhI0aAc(UIApplication uiapplication_0)
	{
		Document document = uiapplication_0?.ActiveUIDocument?.Document;
		if (document != null)
		{
			List<KeyValuePair<string, string>> list = y8HTNGEHLBI(document);
			SheetsLoaded?.Invoke(list);
			Completed?.Invoke($"Đã tải danh sách {list.Count} Sheet từ dự án Revit.");
		}
		else
		{
			Completed?.Invoke("Chưa mở dự án Revit.");
		}
	}

	private void NNOTNwJ2Vxn(UIApplication uiapplication_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		if (activeUIDocument == null)
		{
			Completed?.Invoke("Chưa mở dự án Revit.");
			return;
		}
		Document document = activeUIDocument.Document;
		IList<Reference> list = null;
		try
		{
			SetWindowVisibility?.Invoke(obj: false);
			SelectionPromptBanner.Show("CHỌN CẤU KIỆN THÉP TẠI NÚT LIÊN KẾT (CỘT / DẦM)", "Quét chọn các cấu kiện Cột và Dầm giao nhau tại nút liên kết cần thiết kế", "Nhấn Finish trên thanh Options (hoặc ESC) để hoàn tất");
			try
			{
				list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new ConnectionMemberSelectionFilter(), "Chọn các cấu kiện Cột / Dầm tại nút liên kết");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				Completed?.Invoke("Đã hủy chọn cấu kiện từ Revit.");
				return;
			}
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			SetWindowVisibility?.Invoke(obj: true);
		}
		if (list == null || list.Count == 0)
		{
			Completed?.Invoke("Chưa chọn cấu kiện nào.");
			return;
		}
		List<(Element, V3, V3, bool)> list2 = new List<(Element, V3, V3, bool)>();
		foreach (Reference item2 in list)
		{
			Element element = document.GetElement(item2);
			if (element != null && aN8TNQ3cT1v(element, out var v3_, out var v3_2, out var bool_))
			{
				list2.Add((element, v3_, v3_2, bool_));
			}
		}
		if (list2.Count != 0)
		{
			V3 v = IclTNrrCv4n(list2);
			PickedMembersResult pickedMembersResult2 = new PickedMembersResult
			{
				OriginMm = v
			};
			int num = 1;
			int num2 = 1;
			foreach (var item3 in list2)
			{
				V3 v3_3 = item3.Item2 - v;
				V3 v3_4 = item3.Item3 - v;
				nRETN0MKoEY(ref v3_3, ref v3_4, 1200.0);
				aKsTN27Qram(item3.Item1, out var profileKind_, out var double_, out var double_2, out var double_3, out var double_4, out var double_5);
				MemberPart item = new MemberPart
				{
					Name = ((!item3.Item4) ? ("D" + num2++) : ("C" + num++)),
					Profile = profileKind_,
					H = Math.Round(double_, 1),
					B = Math.Round(double_2, 1),
					Tw = Math.Round(double_3, 1),
					Tf = Math.Round(double_4, 1),
					Roll = Math.Round(double_5, 1),
					Start = new V3(Math.Round(v3_3.X, 1), Math.Round(v3_3.Y, 1), Math.Round(v3_3.Z, 1)),
					End = new V3(Math.Round(v3_4.X, 1), Math.Round(v3_4.Y, 1), Math.Round(v3_4.Z, 1))
				};
				pickedMembersResult2.Members.Add(item);
			}
			pickedMembersResult2.Message = string.Format(CultureInfo.InvariantCulture, "Đã nạp {0} cấu kiện từ Revit (gốc nút X={1:0}, Y={2:0}, Z={3:0} mm).", pickedMembersResult2.Members.Count, v.X, v.Y, v.Z);
			MembersPicked?.Invoke(pickedMembersResult2);
		}
		else
		{
			Completed?.Invoke("Không đọc được trục hình học của cấu kiện đã chọn.");
		}
	}

	private static bool aN8TNQ3cT1v(Element element_0, out V3 v3_0, out V3 v3_1, out bool bool_0)
	{
		v3_0 = V3.Zero;
		v3_1 = V3.Zero;
		bool_0 = element_0.Category != null && element_0.Category.Id.bqynAg4Pog4() == -2001330L;
		if (!(element_0.Location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (!(element_0.Location is LocationPoint { Point: not null } locationPoint) || boundingBoxXYZ == null)
			{
				if (boundingBoxXYZ == null)
				{
					return false;
				}
				XYZ xYZ = 0.5 * (boundingBoxXYZ.Min + boundingBoxXYZ.Max);
				v3_0 = new V3(xYZ.X * 304.8, xYZ.Y * 304.8, boundingBoxXYZ.Min.Z * 304.8);
				v3_1 = new V3(xYZ.X * 304.8, xYZ.Y * 304.8, boundingBoxXYZ.Max.Z * 304.8);
				return (v3_1 - v3_0).Length > 1.0;
			}
			XYZ point = locationPoint.Point;
			v3_0 = new V3(point.X * 304.8, point.Y * 304.8, boundingBoxXYZ.Min.Z * 304.8);
			v3_1 = new V3(point.X * 304.8, point.Y * 304.8, boundingBoxXYZ.Max.Z * 304.8);
			return (v3_1 - v3_0).Length > 1.0;
		}
		XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
		XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
		v3_0 = p5wTN6oMFKJ(endPoint);
		v3_1 = p5wTN6oMFKJ(endPoint2);
		return (v3_1 - v3_0).Length > 1.0;
	}

	private static V3 p5wTN6oMFKJ(XYZ xyz_0)
	{
		return new V3(xyz_0.X * 304.8, xyz_0.Y * 304.8, xyz_0.Z * 304.8);
	}

	private static V3 IclTNrrCv4n(List<(Element, V3, V3, bool)> list_1)
	{
		if (list_1.Count != 1)
		{
			DtNTNX2YcNv(list_1[0].Item2, list_1[0].Item3, list_1[1].Item2, list_1[1].Item3, out var v3_, out var v3_2);
			return (v3_ + v3_2) * 0.5;
		}
		return (list_1[0].Item2 + list_1[0].Item3) * 0.5;
	}

	private static void DtNTNX2YcNv(V3 v3_0, V3 v3_1, V3 v3_2, V3 v3_3, out V3 v3_4, out V3 v3_5)
	{
		V3 v = v3_1 - v3_0;
		V3 v2 = v3_3 - v3_2;
		V3 b = v3_0 - v3_2;
		double num = V3.Dot(v, v);
		double num2 = V3.Dot(v, v2);
		double num3 = V3.Dot(v2, v2);
		double num4 = V3.Dot(v, b);
		double num5 = V3.Dot(v2, b);
		double num6 = num * num3 - num2 * num2;
		double num7 = 0.5;
		double num8 = 0.5;
		if (num6 > 1E-06)
		{
			num7 = Polygon2DUtils.LIQTJ9ofBZV((num2 * num5 - num3 * num4) / num6, 0.0, 1.0);
			num8 = Polygon2DUtils.LIQTJ9ofBZV((num * num5 - num2 * num4) / num6, 0.0, 1.0);
		}
		v3_4 = v3_0 + v * num7;
		v3_5 = v3_2 + v2 * num8;
	}

	private static void nRETN0MKoEY(ref V3 v3_0, ref V3 v3_1, double double_0)
	{
		V3 v = v3_1 - v3_0;
		double length = v.Length;
		if (length >= 1.0)
		{
			V3 v2 = v * (1.0 / length);
			double num = V3.Dot(-v3_0, v2);
			double num2 = Math.Max(0.0, num - double_0);
			double num3 = Math.Min(length, num + double_0);
			if (!(num3 - num2 <= 100.0))
			{
				V3 v3 = v3_0 + v2 * num2;
				V3 v4 = v3_0 + v2 * num3;
				v3_0 = v3;
				v3_1 = v4;
			}
		}
	}

	private static void aKsTN27Qram(object object_1, out ProfileKind profileKind_0, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4)
	{
		profileKind_0 = ProfileKind.I;
		double_0 = 300.0;
		double_1 = 180.0;
		double_2 = 8.0;
		double_3 = 12.0;
		double_4 = 0.0;
		if (!(object_1 is FamilyInstance familyInstance))
		{
			return;
		}
		Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE);
		if (parameter != null && parameter.StorageType == StorageType.Double)
		{
			double_4 = parameter.AsDouble() * 180.0 / Math.PI;
		}
		FamilySymbol symbol = familyInstance.Symbol;
		if (symbol == null)
		{
			return;
		}
		string text = (symbol.FamilyName + " " + symbol.Name).ToUpperInvariant();
		if (text.Contains("PIPE") || text.Contains("CHS") || text.Contains("ONG TRON") || text.Contains("ỐNG TRÒN"))
		{
			profileKind_0 = ProfileKind.Pipe;
		}
		else if (text.Contains("BOX") || text.Contains("RHS") || text.Contains("SHS") || text.Contains("HSS") || text.Contains("HOP") || text.Contains("HỘP"))
		{
			profileKind_0 = ProfileKind.Box;
		}
		else if (text.Contains("CHANNEL") || text.Contains("CHU C") || text.Contains("UPE") || text.Contains("UPN"))
		{
			profileKind_0 = ProfileKind.Channel;
		}
		else if (text.Contains("ANGLE") || text.Contains("THEP GOC") || text.Contains("THÉP GÓC"))
		{
			profileKind_0 = ProfileKind.Angle;
		}
		double? num = OQFTNfVAFm9(symbol, new BuiltInParameter[2]
		{
			BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT,
			BuiltInParameter.FAMILY_HEIGHT_PARAM
		}, new string[9] { "H", "h", "d", "D", "Height", "Depth", "Chiều cao", "OD", "Outside Diameter" });
		double? num2 = OQFTNfVAFm9(symbol, new BuiltInParameter[2]
		{
			BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH,
			BuiltInParameter.FAMILY_WIDTH_PARAM
		}, new string[6] { "B", "b", "bf", "Bf", "Width", "Bề rộng" });
		double? num3 = OQFTNfVAFm9(symbol, new BuiltInParameter[1] { BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_WEBTHICKNESS }, new string[6] { "tw", "Tw", "t", "Web Thickness", "Wall Thickness", "Chiều dày bụng" });
		double? num4 = OQFTNfVAFm9(symbol, new BuiltInParameter[1] { BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_FLANGETHICKNESS }, new string[4] { "tf", "Tf", "Flange Thickness", "Chiều dày cánh" });
		if (num.HasValue && num.Value > 5.0)
		{
			double_0 = num.Value;
		}
		if (!num2.HasValue || !(num2.Value > 5.0))
		{
			if (profileKind_0 == ProfileKind.Pipe || profileKind_0 == ProfileKind.Box)
			{
				double_1 = double_0;
			}
		}
		else
		{
			double_1 = num2.Value;
		}
		if (num3.HasValue && !(num3.Value <= 0.5))
		{
			double_2 = num3.Value;
		}
		if (!num4.HasValue || !(num4.Value > 0.5))
		{
			double_3 = Math.Max(double_2, Math.Round(double_0 * 0.04, 1));
		}
		else
		{
			double_3 = num4.Value;
		}
	}

	private static double? OQFTNfVAFm9(Element element_0, BuiltInParameter[] builtInParameter_0, string[] string_0)
	{
		foreach (BuiltInParameter parameterId in builtInParameter_0)
		{
			try
			{
				Parameter parameter = element_0.get_Parameter(parameterId);
				if (parameter == null || parameter.StorageType != StorageType.Double || !(parameter.AsDouble() > 0.0001))
				{
					continue;
				}
				return parameter.AsDouble() * 304.8;
			}
			catch
			{
			}
		}
		foreach (string name in string_0)
		{
			try
			{
				Parameter parameter2 = element_0.LookupParameter(name);
				if (parameter2 != null && parameter2.StorageType == StorageType.Double && parameter2.AsDouble() > 0.0001)
				{
					return parameter2.AsDouble() * 304.8;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private void pZNTNIL2PCU(UIApplication uiapplication_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		if (activeUIDocument == null)
		{
			Completed?.Invoke("Chưa mở dự án Revit.");
			return;
		}
		Document document = activeUIDocument.Document;
		if (document.IsFamilyDocument)
		{
			Completed?.Invoke("Không tạo được DirectShape trong môi trường Family.");
		}
		else if (Model != null && Solids != null && Solids.Count != 0)
		{
			V3 v3_ = new V3(Model.OriginXMm, Model.OriginYMm, Model.OriginZMm);
			bool flag = !Model.HasRevitOrigin;
			if (!Model.HasRevitOrigin)
			{
				try
				{
					SetWindowVisibility?.Invoke(obj: false);
					SelectionPromptBanner.Show("CHỌN ĐIỂM ĐẶT LIÊN KẾT 3D TRONG MÔ HÌNH REVIT", "Click chọn điểm đặt nút liên kết 3D trên mặt bằng hoặc khung nhìn 3D", "Nhấn ESC nếu muốn đặt tại gốc tọa độ (0, 0, 0)");
					try
					{
						v3_ = p5wTN6oMFKJ(activeUIDocument.Selection.PickPoint("Chọn điểm đặt liên kết thép 3D"));
					}
					catch
					{
						v3_ = V3.Zero;
					}
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
					SetWindowVisibility?.Invoke(obj: true);
				}
			}
			string SZChNyiZNdj = "HT_GC:" + (Model.Name ?? "LK").Trim();
			int num = 0;
			using (Transaction transaction = new Transaction(document, "HT: Tạo liên kết thép 3D"))
			{
				transaction.Start();
				List<ElementId> list = (from e in new FilteredElementCollector(document).OfClass(typeof(DirectShape)).OfCategory(BuiltInCategory.OST_StructConnections).WhereElementIsNotElementType()
					where (e.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.AsString())?.StartsWith(SZChNyiZNdj, StringComparison.OrdinalIgnoreCase) ?? false
					select e.Id).ToList();
				if (list.Count > 0)
				{
					try
					{
						document.Delete(list);
					}
					catch
					{
					}
				}
				ElementId categoryId = new ElementId(BuiltInCategory.OST_StructConnections);
				foreach (PartSolid solid in Solids)
				{
					if ((!flag && solid.Kind == PartKind.Member) || solid.Faces.Count == 0)
					{
						continue;
					}
					IList<GeometryObject> list2 = ESHTNyON8cX(solid, Model, v3_) ?? r1JTN8CkQuK(solid, v3_);
					if (list2 != null && list2.Count != 0)
					{
						DirectShape directShape = DirectShape.CreateElement(document, categoryId);
						directShape.ApplicationId = "HtStructural.GenericConnection";
						directShape.ApplicationDataId = solid.PartId;
						directShape.SetShape(list2);
						try
						{
							directShape.Name = "HT_" + Model.Name + "_" + solid.Tag;
						}
						catch
						{
						}
						Parameter parameter = ((Element)directShape).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						if (parameter != null && !parameter.IsReadOnly)
						{
							parameter.Set(SZChNyiZNdj + "|" + solid.Tag);
						}
						num++;
					}
				}
				transaction.Commit();
			}
			Completed?.Invoke($"Đã tạo {num} khối 3D DirectShape (Structural Connections) trong mô hình Revit.");
		}
		else
		{
			Completed?.Invoke("Chưa có hình khối 3D để tạo trong Revit.");
		}
	}

	private static IList<GeometryObject>? ESHTNyON8cX(PartSolid partSolid_0, ConnectionModel connectionModel_1, V3 v3_0)
	{
		try
		{
			if (partSolid_0.Kind != PartKind.Plate)
			{
				if (partSolid_0.Kind == PartKind.Member)
				{
					MemberPart memberPart = connectionModel_1.Members.FirstOrDefault((MemberPart x) => x.Id == partSolid_0.PartId);
					if (memberPart == null || !(memberPart.Length >= 1.0))
					{
						return null;
					}
					PlaneFrame gLyLilTJsDWwSNMTopQU_ = SolidPrimitiveBuilder.yBiTDCBDiDu(memberPart);
					bool flag;
					double num = ((!(flag = memberPart.StartCut != MemberEndCut.Square || memberPart.EndCut != MemberEndCut.Square)) ? 0.0 : (Math.Max(memberPart.H, memberPart.B) * 1.5));
					double num2 = 0.0 - num;
					double num3 = memberPart.Length + 2.0 * num;
					List<CurveLoop> list = new List<CurveLoop>();
					if (memberPart.Profile != ProfileKind.Pipe)
					{
						if (memberPart.Profile != ProfileKind.Box)
						{
							List<V2> ilist_ = SolidPrimitiveBuilder.qHtTDijpqVT(memberPart);
							CurveLoop curveLoop = S0cTNSqMocj(gLyLilTJsDWwSNMTopQU_, ilist_, num2, v3_0, bool_0: false);
							if (curveLoop == null)
							{
								return null;
							}
							list.Add(curveLoop);
						}
						else
						{
							double num4 = Math.Max(memberPart.B, 2.0) * 0.5;
							double num5 = Math.Max(memberPart.H, 2.0) * 0.5;
							double num6 = Polygon2DUtils.LIQTJ9ofBZV(memberPart.Tw, 0.5, Math.Min(num4, num5) * 0.9);
							List<V2> ilist_2 = new List<V2>
							{
								new V2(0.0 - num4, 0.0 - num5),
								new V2(num4, 0.0 - num5),
								new V2(num4, num5),
								new V2(0.0 - num4, num5)
							};
							List<V2> ilist_3 = new List<V2>
							{
								new V2(0.0 - num4 + num6, 0.0 - num5 + num6),
								new V2(num4 - num6, 0.0 - num5 + num6),
								new V2(num4 - num6, num5 - num6),
								new V2(0.0 - num4 + num6, num5 - num6)
							};
							CurveLoop curveLoop2 = S0cTNSqMocj(gLyLilTJsDWwSNMTopQU_, ilist_2, num2, v3_0, bool_0: false);
							CurveLoop curveLoop3 = S0cTNSqMocj(gLyLilTJsDWwSNMTopQU_, ilist_3, num2, v3_0, bool_0: true);
							if (curveLoop2 == null || curveLoop3 == null)
							{
								return null;
							}
							list.Add(curveLoop2);
							list.Add(curveLoop3);
						}
					}
					else
					{
						double num7 = Math.Max(memberPart.H, 2.0) * 0.5;
						double double_ = Math.Max(num7 - Math.Max(memberPart.Tw, 0.5), 0.5);
						CurveLoop curveLoop4 = uLFTNW9rsbP(gLyLilTJsDWwSNMTopQU_, num7, num2, v3_0, bool_0: false);
						CurveLoop curveLoop5 = uLFTNW9rsbP(gLyLilTJsDWwSNMTopQU_, double_, num2, v3_0, bool_0: true);
						if (curveLoop4 == null || curveLoop5 == null)
						{
							return null;
						}
						list.Add(curveLoop4);
						list.Add(curveLoop5);
					}
					Solid solid = GeometryCreationUtilities.CreateExtrusionGeometry(list, yhCTNuHl8HH(gLyLilTJsDWwSNMTopQU_.N), num3 / 304.8);
					if (solid == null || !(solid.Volume > 1E-09))
					{
						return null;
					}
					if (flag)
					{
						V3 v = (memberPart.End - memberPart.Start).Normalize();
						if (memberPart.StartCut != MemberEndCut.Square)
						{
							V3 v2 = ((memberPart.StartCut != MemberEndCut.VerticalYZ) ? V3.UnitZ : V3.UnitX);
							if (!(V3.Dot(v, v2) >= 0.0))
							{
								v2 = -v2;
							}
							Plane plane = Plane.CreateByNormalAndOrigin(yhCTNuHl8HH(v2), BkQTN1JCdCD(memberPart.Start + v3_0));
							solid = BooleanOperationsUtils.CutWithHalfSpace(solid, plane);
						}
						if (solid != null && memberPart.EndCut != MemberEndCut.Square)
						{
							V3 v3 = ((memberPart.EndCut != MemberEndCut.VerticalYZ) ? V3.UnitZ : V3.UnitX);
							if (!(V3.Dot(-v, v3) >= 0.0))
							{
								v3 = -v3;
							}
							Plane plane2 = Plane.CreateByNormalAndOrigin(yhCTNuHl8HH(v3), BkQTN1JCdCD(memberPart.End + v3_0));
							solid = BooleanOperationsUtils.CutWithHalfSpace(solid, plane2);
						}
					}
					if (solid != null && solid.Volume > 1E-09)
					{
						return new List<GeometryObject> { solid };
					}
				}
			}
			else
			{
				PlatePart platePart = connectionModel_1.Plates.FirstOrDefault((PlatePart x) => x.Id == partSolid_0.PartId);
				if (platePart == null)
				{
					return null;
				}
				PlaneFrame planeFrame_2 = PartPlaneHelper.Frame(platePart.Plane, platePart.Depth);
				PartPlaneHelper.Fn4TPsYjE4Z(platePart.Depth, Math.Max(platePart.Thickness, 0.5), platePart.Side, out var double_2, out var double_3);
				double num8 = V3.Dot(planeFrame_2.N, PartPlaneHelper.bT8TZpUt0cK(platePart.Plane));
				double num9 = num8 * (double_2 - platePart.Depth);
				double num10 = num8 * (double_3 - platePart.Depth);
				if (!(num10 >= num9))
				{
					double num11 = num9;
					num9 = num10;
					num10 = num11;
				}
				double num12 = num10 - num9;
				if (!(num12 >= 0.5))
				{
					return null;
				}
				List<V2> ilist_4 = Polygon2DUtils.P6FTJmIlNxC(platePart.Outline);
				CurveLoop curveLoop6 = S0cTNSqMocj(planeFrame_2, ilist_4, num9, v3_0, bool_0: false);
				if (curveLoop6 == null)
				{
					return null;
				}
				Solid solid2 = GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { curveLoop6 }, yhCTNuHl8HH(planeFrame_2.N), num12 / 304.8);
				if (solid2 != null && solid2.Volume > 1E-09)
				{
					return new List<GeometryObject> { solid2 };
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static CurveLoop? S0cTNSqMocj(PlaneFrame planeFrame_0, IList<V2> ilist_0, double double_0, V3 v3_0, bool bool_0)
	{
		List<XYZ> list = new List<XYZ>();
		foreach (V2 item in ilist_0)
		{
			XYZ xYZ = BkQTN1JCdCD(planeFrame_0.MI8TJL3O5W3(item, double_0) + v3_0);
			if (list.Count == 0 || xYZ.DistanceTo(list[list.Count - 1]) > 0.001)
			{
				list.Add(xYZ);
			}
		}
		if (list.Count >= 2 && list[0].DistanceTo(list[list.Count - 1]) <= 0.001)
		{
			list.RemoveAt(list.Count - 1);
		}
		if (list.Count >= 3)
		{
			if (bool_0)
			{
				list.Reverse();
			}
			CurveLoop curveLoop = new CurveLoop();
			for (int i = 0; i < list.Count; i++)
			{
				XYZ xYZ2 = list[i];
				XYZ xYZ3 = list[(i + 1) % list.Count];
				if (xYZ2.DistanceTo(xYZ3) > 0.001)
				{
					curveLoop.Append(Line.CreateBound(xYZ2, xYZ3));
					continue;
				}
				return null;
			}
			return curveLoop;
		}
		return null;
	}

	private static CurveLoop? uLFTNW9rsbP(PlaneFrame planeFrame_0, double double_0, double double_1, V3 v3_0, bool bool_0)
	{
		if (double_0 >= 0.5)
		{
			XYZ xYZ = BkQTN1JCdCD(planeFrame_0.MI8TJL3O5W3(new V2(double_0, 0.0), double_1) + v3_0);
			XYZ pointOnArc = BkQTN1JCdCD(planeFrame_0.MI8TJL3O5W3(new V2(0.0, (!bool_0) ? double_0 : (0.0 - double_0)), double_1) + v3_0);
			XYZ xYZ2 = BkQTN1JCdCD(planeFrame_0.MI8TJL3O5W3(new V2(0.0 - double_0, 0.0), double_1) + v3_0);
			XYZ pointOnArc2 = BkQTN1JCdCD(planeFrame_0.MI8TJL3O5W3(new V2(0.0, (!bool_0) ? (0.0 - double_0) : double_0), double_1) + v3_0);
			CurveLoop curveLoop = new CurveLoop();
			curveLoop.Append(Arc.Create(xYZ, xYZ2, pointOnArc));
			curveLoop.Append(Arc.Create(xYZ2, xYZ, pointOnArc2));
			return curveLoop;
		}
		return null;
	}

	private static IList<GeometryObject>? r1JTN8CkQuK(PartSolid partSolid_0, V3 v3_0)
	{
		for (int i = 0; i < 2; i++)
		{
			bool flag = i == 0;
			try
			{
				TessellatedShapeBuilder tessellatedShapeBuilder = new TessellatedShapeBuilder();
				tessellatedShapeBuilder.OpenConnectedFaceSet(isSolid: false);
				int num = 0;
				foreach (SolidFace face in partSolid_0.Faces)
				{
					if (!flag || !KF1TN5iWgdP(face, v3_0, out var list_))
					{
						List<int> list = PolygonTriangulator.t5TTJK2G8mA(face);
						for (int j = 0; j + 2 < list.Count; j += 3)
						{
							XYZ xYZ = BkQTN1JCdCD(face.Vertices[list[j]] + v3_0);
							XYZ xYZ2 = BkQTN1JCdCD(face.Vertices[list[j + 1]] + v3_0);
							XYZ xYZ3 = BkQTN1JCdCD(face.Vertices[list[j + 2]] + v3_0);
							if (xYZ.DistanceTo(xYZ2) >= 0.0001 && !(xYZ2.DistanceTo(xYZ3) < 0.0001) && !(xYZ3.DistanceTo(xYZ) < 0.0001))
							{
								tessellatedShapeBuilder.AddFace(new TessellatedFace(new List<XYZ> { xYZ, xYZ2, xYZ3 }, ElementId.InvalidElementId));
								num++;
							}
						}
					}
					else
					{
						tessellatedShapeBuilder.AddFace(new TessellatedFace(list_, ElementId.InvalidElementId));
						num++;
					}
				}
				tessellatedShapeBuilder.CloseConnectedFaceSet();
				if (num != 0)
				{
					tessellatedShapeBuilder.Target = TessellatedShapeBuilderTarget.AnyGeometry;
					tessellatedShapeBuilder.Fallback = TessellatedShapeBuilderFallback.Mesh;
					tessellatedShapeBuilder.Build();
					IList<GeometryObject> geometricalObjects = tessellatedShapeBuilder.GetBuildResult().GetGeometricalObjects();
					if (geometricalObjects != null && geometricalObjects.Count > 0)
					{
						return geometricalObjects;
					}
					continue;
				}
				return null;
			}
			catch
			{
			}
		}
		return null;
	}

	private static bool KF1TN5iWgdP(SolidFace solidFace_0, V3 v3_0, out List<XYZ> list_1)
	{
		list_1 = new List<XYZ>();
		if (solidFace_0.Vertices.Count < 3 || solidFace_0.Vertices.Count > 8)
		{
			return false;
		}
		List<V3> list = new List<V3>();
		foreach (V3 vertex in solidFace_0.Vertices)
		{
			if (list.Count == 0 || (vertex - list[list.Count - 1]).Length > 0.25)
			{
				list.Add(vertex);
			}
		}
		if (list.Count >= 2 && (list[0] - list[list.Count - 1]).Length <= 0.25)
		{
			list.RemoveAt(list.Count - 1);
		}
		if (list.Count >= 3)
		{
			V3 b = SolidFace.pWLTJDr1fdQ(list);
			if (b.Length >= 0.5)
			{
				V3 v = list[0];
				int num = 0;
				while (true)
				{
					if (num < list.Count)
					{
						if (Math.Abs(V3.Dot(list[num] - v, b)) <= 0.15)
						{
							V3 v2 = list[num];
							V3 v3 = list[(num + 1) % list.Count];
							V3 v4 = list[(num + 2) % list.Count];
							if (!(V3.Dot(V3.Cross(v3 - v2, v4 - v3), b) >= -0.01))
							{
								break;
							}
							list_1.Add(BkQTN1JCdCD(v2 + v3_0));
							num++;
							continue;
						}
						return false;
					}
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static XYZ yhCTNuHl8HH(V3 v3_0)
	{
		V3 v = v3_0.Normalize();
		return new XYZ(v.X, v.Y, v.Z);
	}

	private static XYZ BkQTN1JCdCD(V3 v3_0)
	{
		return new XYZ(v3_0.X / 304.8, v3_0.Y / 304.8, v3_0.Z / 304.8);
	}

	internal static bool tTIIFVrMLGS418DmGKf6()
	{
		return K5tad4rMUHEfLN0yQOaO == null;
	}
}
