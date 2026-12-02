using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Autodesk.AdvanceSteel.Geometry;
using Autodesk.AdvanceSteel.Modelling;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.SteelConnectionsDB;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;
using HtStructural.Addin.Features.Modeling.Truss.Models;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

using Truss = Autodesk.Revit.DB.Structure.Truss;

public class TrussGenerator
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public string[] DJfJb4YHFyL;

		private static _003C_003Ec__DisplayClass32_0 BMAgM82tkobROIp381gV;

		internal bool nqnJbKn8lcV(FamilySymbol s)
		{
			string UuVJbkdTaeS = s.FamilyName ?? string.Empty;
			return DJfJb4YHFyL.Any((string b) => UuVJbkdTaeS.IndexOf(b, StringComparison.OrdinalIgnoreCase) >= 0);
		}

		internal bool wUNJbEjICwO(FamilySymbol s)
		{
			return !nqnJbKn8lcV(s);
		}

		internal static bool GRGAKG2tADq5J30E9aCY()
		{
			return BMAgM82tkobROIp381gV == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public TrussGenerator gvnJbpsGiCr;

		public FamilySymbol baaJbtkfSn6;

		public HashSet<string> bXYJbzawqFc;

		public List<string> SVBJvVr63Es;

		public List<string> MkEJvnhK45G;

		internal static _003C_003Ec__DisplayClass35_0 cjwSZy2znZ6YLxpNiLH4;

		internal void c9QJbYQK1ri(string label, double valueMm, string[] names)
		{
			if (valueMm > 0.0)
			{
				string text = gvnJbpsGiCr.nPXl97CvLym(baaJbtkfSn6, names.Where((string n) => !bXYJbzawqFc.Contains(n)).ToArray(), valueMm / 304.8);
				if (text == null)
				{
					MkEJvnhK45G.Add($"{label}({valueMm}mm)");
				}
				else
				{
					bXYJbzawqFc.Add(text);
					SVBJvVr63Es.Add($"{label}->'{text}'={valueMm}mm");
				}
			}
		}

		internal bool ImSJbdrd5l4(string n)
		{
			return !bXYJbzawqFc.Contains(n);
		}

		internal static bool hGtXyw2zsYvrUtMoCi35()
		{
			return cjwSZy2znZ6YLxpNiLH4 == null;
		}
	}

	private readonly Document k7Bl9KKdPCT;

	private static object fL1cOnQvNWHklyDaK7oX;

	public static string LogFilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "TrussGenerator.log");

	public TrussGenerator(Document document_1)
	{
		k7Bl9KKdPCT = document_1 ?? throw new ArgumentNullException("doc");
		EmbeddedFamilyExtractor.J9Gl9oImXOU(Log);
	}

	private static void Log(string message)
	{
		try
		{
			string logFilePath = LogFilePath;
			Directory.CreateDirectory(Path.GetDirectoryName(logFilePath));
			File.AppendAllText(logFilePath, $"[{DateTime.Now:HH:mm:ss.fff}] {message}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	public int uy5l9j9jBbx(List<TrussNodeData> list_0, List<TrussMemberData> list_1, XYZ xyz_0, double double_0, Level level_0, string string_0, bool bool_0, string string_1, out string string_2, out string string_3, double double_1 = 10.0, double double_2 = 40.0, double double_3 = 20.0, double double_4 = 150.0, bool bool_1 = true, Dictionary<int, GussetJointConfig> dictionary_0 = null, GussetChordAttachment gussetChordAttachment_0 = GussetChordAttachment.Auto, double double_5 = 15.0, double double_6 = 15.0)
	{
		string_2 = "Unknown";
		string_3 = string.Empty;
		if (list_0 == null || list_1 == null || list_1.Count == 0)
		{
			string_3 = "Danh sách nút hoặc thanh dàn rỗng.";
			return 0;
		}
		if (level_0 == null)
		{
			level_0 = (from Level l in new FilteredElementCollector(k7Bl9KKdPCT).OfClass(typeof(Level))
				orderby l.Elevation
				select l).FirstOrDefault();
		}
		Transform transform = Transform.CreateTranslation(xyz_0);
		if (!(Math.Abs(double_0) <= 1E-06))
		{
			transform = transform.Multiply(Transform.CreateRotationAtPoint(XYZ.BasisZ, double_0, xyz_0));
		}
		double num = list_0.Min((TrussNodeData n) => n.X);
		double num2 = list_0.Max((TrussNodeData n) => n.X);
		List<TrussNodeData> list = (from n in list_0
			where n.IsSupport
			orderby n.X
			select n).ToList();
		double num3 = ((list.Count < 1) ? num : list.First().X);
		double num4 = ((list.Count < 2) ? num2 : list.Last().X);
		double num5 = Math.Max(1000.0, num4 - num3);
		double value = num3 - num;
		double value2 = num2 - num4;
		double num6 = list_0.Max((TrussNodeData n) => n.Y) - list_0.Min((TrussNodeData n) => n.Y);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(137, 10);
		defaultInterpolatedStringHandler.AppendLiteral("=== BAT DAU SINH DAN THEP '");
		defaultInterpolatedStringHandler.AppendFormatted(string_0);
		defaultInterpolatedStringHandler.AppendLiteral("' === nut=");
		defaultInterpolatedStringHandler.AppendFormatted(list_0.Count);
		defaultInterpolatedStringHandler.AppendLiteral(", thanh=");
		defaultInterpolatedStringHandler.AppendFormatted(list_1.Count);
		defaultInterpolatedStringHandler.AppendLiteral(", ");
		defaultInterpolatedStringHandler.AppendLiteral("khau do giua 2 goi=");
		defaultInterpolatedStringHandler.AppendFormatted(num5, "F1");
		defaultInterpolatedStringHandler.AppendLiteral("mm, vuon trai=");
		defaultInterpolatedStringHandler.AppendFormatted(value, "F1");
		defaultInterpolatedStringHandler.AppendLiteral("mm, vuon phai=");
		defaultInterpolatedStringHandler.AppendFormatted(value2, "F1");
		defaultInterpolatedStringHandler.AppendLiteral("mm, ");
		defaultInterpolatedStringHandler.AppendLiteral("bao toan bo=");
		defaultInterpolatedStringHandler.AppendFormatted(num2 - num, "F1");
		defaultInterpolatedStringHandler.AppendLiteral("mm, cao=");
		defaultInterpolatedStringHandler.AppendFormatted(num6, "F1");
		defaultInterpolatedStringHandler.AppendLiteral("mm, ");
		defaultInterpolatedStringHandler.AppendLiteral("Level='");
		object obj;
		if (level_0 != null)
		{
			obj = level_0.Name;
			if (obj != null)
			{
				goto IL_023f;
			}
		}
		else
		{
			obj = null;
		}
		obj = "NULL";
		goto IL_023f;
		IL_023f:
		defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
		defaultInterpolatedStringHandler.AppendLiteral("' (Z=");
		defaultInterpolatedStringHandler.AppendFormatted(level_0?.Elevation ?? 0.0, "F3");
		defaultInterpolatedStringHandler.AppendLiteral("ft)");
		Log(defaultInterpolatedStringHandler.ToStringAndClear());
		int num7 = IUMl9c5exyv(list_0, list_1, transform, level_0, num5, num6, num3, string_0, string_1, double_2, out var string_4);
		if (num7 <= 0)
		{
			string_2 = "Failed";
			string_3 = string_4;
			return 0;
		}
		string_2 = "Structural Trusses";
		string_3 = "Đã tự động khởi tạo Family Dàn Thép và sinh đối tượng chuẩn Category Structural Trusses!";
		if (bool_1)
		{
			SWTl9NGU9VV(list_0, list_1, transform, double_1, double_2, double_3, double_4, dictionary_0, gussetChordAttachment_0, double_5, double_6);
		}
		return num7;
	}

	public void SWTl9NGU9VV(List<TrussNodeData> list_0, List<TrussMemberData> list_1, Transform transform_0, double double_0 = 10.0, double double_1 = 40.0, double double_2 = 20.0, double double_3 = 150.0, Dictionary<int, GussetJointConfig> dictionary_0 = null, GussetChordAttachment gussetChordAttachment_0 = GussetChordAttachment.Auto, double double_4 = 15.0, double double_5 = 15.0)
	{
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		if (list_0 == null || list_1 == null || list_0.Count == 0)
		{
			return;
		}
		GussetPlateCalculator gussetPlateCalculator2 = new GussetPlateCalculator();
		try
		{
			using FabricationTransaction fabricationTransaction = new FabricationTransaction(k7Bl9KKdPCT, isReadOnly: false, "Sinh Tấm Bản Mã Nút Dàn Thép");
			foreach (TrussNodeData item in list_0)
			{
				GussetJointConfig gussetJointConfig = null;
				if (dictionary_0 == null || !dictionary_0.TryGetValue(item.Id, out var value) || value?.PolygonPoints == null)
				{
					GussetJointConfig cxqapSl3fEgs2y81ec5k_ = new GussetJointConfig
					{
						NodeId = item.Id,
						PlateThickness = double_0,
						MemberClearanceGap = double_1,
						EdgeClearanceGap = double_2,
						DefaultLapLength = double_3,
						ChordAttachment = gussetChordAttachment_0,
						EdgeProtrusionTopChord = double_4,
						EdgeProtrusionBottomChord = double_5
					};
					gussetJointConfig = gussetPlateCalculator2.Aj8lM34q14O(item, list_1, list_0, cxqapSl3fEgs2y81ec5k_);
				}
				else
				{
					gussetJointConfig = value;
				}
				if (gussetJointConfig?.PolygonPoints == null || gussetJointConfig.PolygonPoints.Count < 3)
				{
					continue;
				}
				XYZ xYZ = transform_0.OfVector(XYZ.BasisX).Normalize();
				XYZ basisZ = XYZ.BasisZ;
				XYZ point = new XYZ(item.X / 304.8, 0.0, item.Y / 304.8);
				XYZ xYZ2 = transform_0.OfPoint(point);
				Point3d ptOrigin = new Point3d(xYZ2.X * 304.8, xYZ2.Y * 304.8, xYZ2.Z * 304.8);
				Vector3d vAxisU = new Vector3d(xYZ.X, xYZ.Y, xYZ.Z);
				Vector3d vAxisV = new Vector3d(basisZ.X, basisZ.Y, basisZ.Z);
				List<Point3d> list = new List<Point3d>();
				foreach (Point polygonPoint in gussetJointConfig.PolygonPoints)
				{
					Point current2 = polygonPoint;
					XYZ xYZ3 = xYZ2 + xYZ * (current2.X / 304.8) + basisZ * (current2.Y / 304.8);
					list.Add(new Point3d(xYZ3.X * 304.8, xYZ3.Y * 304.8, xYZ3.Z * 304.8));
				}
				Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(ptOrigin, vAxisU, vAxisV), list.ToArray());
				plate.Thickness = double_0;
				plate.Portioning = 0.5;
				plate.WriteToDb();
				Log($"Da sinh Ban ma Native Steel Connection Nut J{item.Id} (ASPlate handle={plate.Handle}, t={double_0}mm)");
			}
			fabricationTransaction.Commit();
			Log("Da Commit FabricationTransaction sinh tat ca Ban ma Nut Dan Thep thanh cong!");
		}
		catch (Exception ex)
		{
			Log("Loi khi sinh Ban ma 3D ASPlate trong Revit: " + ex.Message);
		}
	}

	private int IUMl9c5exyv(List<TrussNodeData> list_0, List<TrussMemberData> list_1, Transform transform_0, Level level_0, double double_0, double double_1, double double_2, string string_0, string string_1, double double_3, out string string_2)
	{
		string_2 = string.Empty;
		try
		{
			FamilySymbol familySymbol = EoWl9ZodMuB(list_0, list_1, double_0, double_1, double_2, string_0, string_1, out string_2);
			if (familySymbol != null)
			{
				using (Transaction transaction = new Transaction(k7Bl9KKdPCT, "HT Structural - Create Native Structural Truss FamilyInstance"))
				{
					transaction.Start();
					Dictionary<string, FamilySymbol> dictionary = L22l9IoQGb4(list_1);
					FamilySymbol familySymbol2 = syQl9216kEu(list_1, HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType.TopChord, dictionary);
					FamilySymbol familySymbol3 = syQl9216kEu(list_1, HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType.BottomChord, dictionary);
					FamilySymbol familySymbol4 = syQl9216kEu(list_1, HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType.VerticalWeb, dictionary);
					FamilySymbol familySymbol5 = syQl9216kEu(list_1, HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType.DiagonalWeb, dictionary);
					FamilySymbol familySymbol6 = dictionary.Values.FirstOrDefault((FamilySymbol s) => s != null);
					if (familySymbol6 == null)
					{
						familySymbol6 = new FilteredElementCollector(k7Bl9KKdPCT).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsElementType().Cast<FamilySymbol>()
							.FirstOrDefault((FamilySymbol s) => s.Family != null);
						if (familySymbol6 != null)
						{
							Log($"CANH BAO: khong co Type nao dung dang tiet dien, tam dung '{familySymbol6.FamilyName} : {familySymbol6.Name}' " + "-> hinh dang thanh se KHONG dung chuan.");
						}
					}
					if (familySymbol6 != null && !familySymbol6.IsActive)
					{
						familySymbol6.Activate();
					}
					familySymbol2 = familySymbol2 ?? familySymbol6;
					familySymbol3 = familySymbol3 ?? familySymbol6;
					familySymbol4 = familySymbol4 ?? familySymbol6;
					familySymbol5 = familySymbol5 ?? familySymbol6;
					Log($"Tiet dien dung cho tung loai thanh -> Top=[{NIol9gWXFhu(familySymbol2)}], Bottom=[{NIol9gWXFhu(familySymbol3)}], Vert=[{NIol9gWXFhu(familySymbol4)}], Diag=[{NIol9gWXFhu(familySymbol5)}] (fallback=[{NIol9gWXFhu(familySymbol6)}])");
					if (familySymbol2 != null && !familySymbol2.IsActive)
					{
						familySymbol2.Activate();
					}
					if (familySymbol3 != null && !familySymbol3.IsActive)
					{
						familySymbol3.Activate();
					}
					if (familySymbol4 != null && !familySymbol4.IsActive)
					{
						familySymbol4.Activate();
					}
					if (familySymbol5 != null && !familySymbol5.IsActive)
					{
						familySymbol5.Activate();
					}
					if (!familySymbol.IsActive)
					{
						familySymbol.Activate();
					}
					TZal9fULpPK(familySymbol, BuiltInParameter.TRUSS_FAMILY_TOP_CHORD_STRUCTURAL_TYPES_PARAM, new string[4] { "Top Chord Structural Framing Type", "Top Chord Structural Framing", "Top Chord Type", "Top Chord" }, familySymbol2?.Id);
					TZal9fULpPK(familySymbol, BuiltInParameter.TRUSS_FAMILY_BOTTOM_CHORD_STRUCTURAL_TYPES_PARAM, new string[4] { "Bottom Chord Structural Framing Type", "Bottom Chord Structural Framing", "Bottom Chord Type", "Bottom Chord" }, familySymbol3?.Id);
					TZal9fULpPK(familySymbol, BuiltInParameter.TRUSS_FAMILY_VERT_WEB_STRUCTURAL_TYPES_PARAM, new string[4] { "Vertical Web Structural Framing Type", "Vertical Web Structural Framing", "Vertical Web Type", "Vertical Web" }, familySymbol4?.Id);
					TZal9fULpPK(familySymbol, BuiltInParameter.TRUSS_FAMILY_DIAG_WEB_STRUCTURAL_TYPES_PARAM, new string[4] { "Diagonal Web Structural Framing Type", "Diagonal Web Structural Framing", "Diagonal Web Type", "Diagonal Web" }, familySymbol5?.Id);
					k7Bl9KKdPCT.Regenerate();
					ElementId id = familySymbol.Id;
					if (familySymbol.Category == null || familySymbol.Category.BuiltInCategory != BuiltInCategory.OST_Truss)
					{
						string_2 = "FamilySymbol '" + familySymbol.Name + "' khong thuoc Category Structural Trusses. Category: " + familySymbol.Category?.Name;
						transaction.RollBack();
						return 0;
					}
					double num = level_0?.Elevation ?? 0.0;
					XYZ point = new XYZ(0.0, 0.0, 0.0);
					XYZ point2 = new XYZ(double_0 / 304.8, 0.0, 0.0);
					XYZ xYZ = transform_0.OfPoint(point);
					XYZ xYZ2 = transform_0.OfPoint(point2);
					double z = xYZ.Z;
					double num2 = z - num;
					xYZ = new XYZ(xYZ.X, xYZ.Y, z);
					xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, z);
					Log($"Dat dan tai Z={z * 304.8:F1}mm, Level '{level_0?.Name}' o Z={num * 304.8:F1}mm -> Level Offset={num2 * 304.8:F1}mm. Goc quay duong co so={Math.Atan2(xYZ2.Y - xYZ.Y, xYZ2.X - xYZ.X) * 180.0 / Math.PI:F2} do");
					if (!(xYZ.DistanceTo(xYZ2) >= 0.0001))
					{
						string_2 = $"Chiều dài đường cơ sở dàn quá ngắn (< 0.03mm). Span: {double_0}mm";
						transaction.RollBack();
						return 0;
					}
					Curve curve = Line.CreateBound(xYZ, xYZ2);
					Autodesk.Revit.DB.Plane plane = Autodesk.Revit.DB.Plane.CreateByNormalAndOrigin(XYZ.BasisZ, new XYZ(0.0, 0.0, z));
					SketchPlane sketchPlane = SketchPlane.Create(k7Bl9KKdPCT, plane);
					Truss truss = null;
					try
					{
						truss = Truss.Create(k7Bl9KKdPCT, id, sketchPlane.Id, curve);
					}
					catch (Exception ex)
					{
						string_2 = "Lỗi Truss.Create: " + ex.Message;
						transaction.RollBack();
						return 0;
					}
					if (truss == null)
					{
						string_2 = "Hàm Truss.Create trả về null. Kiểm tra TrussType và SketchPlane.";
						Log(string_2);
						transaction.RollBack();
						return 0;
					}
					Di7l9OXepZh(truss, "Truss Height", double_1 / 304.8);
					lFYl9qjZU3d(truss, "Structural Truss Category - " + string_0);
					opwl9TlacTD(truss, z);
					ElementId id2 = truss.Id;
					int value = rB5l93wP97r(truss);
					Log($"Truss.Create OK. Id={id2}, so member Revit sinh ra truoc commit={value}");
					TransactionStatus transactionStatus = transaction.Commit();
					Log($"Trang thai Commit: {transactionStatus}");
					if (transactionStatus != TransactionStatus.Committed)
					{
						string_2 = $"Revit đã hủy giao dịch tạo Dàn Thép (trạng thái: {transactionStatus}). Không có đối tượng nào được ghi vào mô hình.";
						Log(string_2);
						return 0;
					}
					if (!(k7Bl9KKdPCT.GetElement(id2) is Truss { IsValidObject: not false } truss2))
					{
						string_2 = "Giao dịch đã commit nhưng Revit đã loại bỏ đối tượng Dàn Thép (element không còn tồn tại trong mô hình). Thường do Family sinh ra không có đường trục thanh hợp lệ trên mặt phẳng đứng (XZ). Xem log: " + LogFilePath;
						Log(string_2);
						return 0;
					}
					int num3 = rB5l93wP97r(truss2);
					Log($"Sau commit: Truss Id={id2} ton tai, so thanh Revit sinh ra={num3}");
					if (num3 > 0)
					{
						try
						{
							using Transaction transaction2 = new Transaction(k7Bl9KKdPCT, "Unpin & Set Join Cutbacks for Truss Members");
							transaction2.Start();
							ICollection<ElementId> members = truss2.Members;
							double value2 = double_3 / 304.8;
							foreach (ElementId item in members)
							{
								Element element = k7Bl9KKdPCT.GetElement(item);
								if (element != null && element.IsValidObject)
								{
									if (element.Pinned)
									{
										element.Pinned = false;
									}
									Parameter parameter = element.LookupParameter("Start Join Cutback") ?? element.LookupParameter("Start Cutback") ?? element.LookupParameter("Khoảng hở đầu thanh");
									Parameter parameter2 = element.LookupParameter("End Join Cutback") ?? element.LookupParameter("End Cutback");
									if (parameter != null && !parameter.IsReadOnly)
									{
										parameter.Set(value2);
									}
									if (parameter2 != null && !parameter2.IsReadOnly)
									{
										parameter2.Set(value2);
									}
								}
							}
							transaction2.Commit();
							Log($"Đã Unpin toàn bộ thanh dàn và gán Start/End Join Cutback = {double_3:F0}mm thành công!");
						}
						catch (Exception ex2)
						{
							Log("Cảnh báo khi Unpin/gán Cutback cho thanh dàn: " + ex2.Message);
						}
						return num3;
					}
					string_2 = "Đã tạo được đối tượng Dàn Thép nhưng Revit không sinh ra thanh nào (0 member) → hình học đường trục trong Family không hợp lệ. Xem log: " + LogFilePath;
					Log(string_2);
					return 0;
				}
			}
			if (string.IsNullOrEmpty(string_2))
			{
				string_2 = "Không thể nạp hoặc khởi tạo FamilySymbol thuộc Category Structural Trusses.";
			}
			return 0;
		}
		catch (Exception ex3)
		{
			string_2 = "Lỗi ngoại lệ sinh Structural Truss FamilyInstance: " + ex3.Message;
		}
		return 0;
	}

	private void opwl9TlacTD(Truss truss_0, double double_0)
	{
		try
		{
			Parameter parameter = ((Element)truss_0).get_Parameter(BuiltInParameter.TRUSS_ELEMENT_REFERENCE_LEVEL_PARAM);
			string text = "(khong doc duoc)";
			if (parameter != null && k7Bl9KKdPCT.GetElement(parameter.AsElementId()) is Level level)
			{
				text = $"{level.Name} @ {level.Elevation * 304.8:F1}mm";
			}
			double num = double.NaN;
			if (truss_0.Location is LocationCurve locationCurve && locationCurve.Curve != null)
			{
				num = locationCurve.Curve.GetEndPoint(0).Z;
			}
			Log($"Cao do dat dan: mong doi={double_0 * 304.8:F1}mm, thuc te=" + ((!double.IsNaN(num)) ? $"{num * 304.8:F1}mm" : "(khong doc duoc)") + ", Reference Level='" + text + "'");
			if (!double.IsNaN(num) && Math.Abs(num - double_0) > 0.0032808398950131233)
			{
				Log("CANH BAO: cao do thuc te lech qua 1mm so voi diem dat da chon.");
			}
		}
		catch (Exception ex)
		{
			Log("Khong kiem tra duoc cao do dat dan: " + ex.Message);
		}
	}

	private int rB5l93wP97r(Truss truss_0)
	{
		try
		{
			object obj;
			int result;
			if (truss_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = truss_0.Members;
				if (obj != null)
				{
					result = ((ICollection<ElementId>)obj).Count;
					goto IL_0017;
				}
			}
			result = -1;
			goto IL_0017;
			IL_0017:
			return result;
		}
		catch (Exception ex)
		{
			Log("Khong doc duoc Truss.Members: " + ex.Message);
			return -1;
		}
	}

	private FamilySymbol EoWl9ZodMuB(List<TrussNodeData> list_0, List<TrussMemberData> list_1, double double_0, double double_1, double double_2, string string_0, string string_1, out string string_2)
	{
		string_2 = string.Empty;
		if (!string.IsNullOrEmpty(string_1) && File.Exists(string_1))
		{
			if (!string_1.EndsWith(".rft", StringComparison.OrdinalIgnoreCase))
			{
				if (string_1.EndsWith(".rfa", StringComparison.OrdinalIgnoreCase))
				{
					FamilySymbol familySymbol = ipMl9PaRemm(string_1);
					if (familySymbol != null)
					{
						return familySymbol;
					}
					string_2 = "Không thể nạp tệp Family .rfa đã chọn.";
				}
			}
			else
			{
				FamilySymbol familySymbol2 = YOUl9J49gbB(string_1, list_0, list_1, double_0, double_1, double_2, string_0, out var string_3);
				if (familySymbol2 != null)
				{
					return familySymbol2;
				}
				string_2 = string_3;
			}
		}
		string text = rfCl9RRjyHq();
		if (!string.IsNullOrEmpty(text))
		{
			FamilySymbol familySymbol3 = YOUl9J49gbB(text, list_0, list_1, double_0, double_1, double_2, string_0, out var string_4);
			if (familySymbol3 != null)
			{
				return familySymbol3;
			}
			string_2 = string_4;
		}
		if (string.IsNullOrEmpty(string_2))
		{
			string_2 = "Chưa tự động tìm thấy tệp Metric Structural Trusses.rft trên đĩa. Vui lòng chọn tệp template .rft khi được hỏi.";
		}
		return null;
	}

	private FamilySymbol ipMl9PaRemm(string string_0)
	{
		try
		{
			using Transaction transaction = new Transaction(k7Bl9KKdPCT, "HT Structural - Load Structural Truss Family");
			transaction.Start();
			if (k7Bl9KKdPCT.LoadFamily(string_0, out var R6kJbXNsBFn) && R6kJbXNsBFn != null)
			{
				FamilySymbol familySymbol = new FilteredElementCollector(k7Bl9KKdPCT).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol s) => s.Family != null && s.Family.Id == R6kJbXNsBFn.Id);
				if (familySymbol == null)
				{
					ISet<ElementId> familySymbolIds = R6kJbXNsBFn.GetFamilySymbolIds();
					if (familySymbolIds != null && familySymbolIds.Count > 0)
					{
						familySymbol = k7Bl9KKdPCT.GetElement(familySymbolIds.FirstOrDefault()) as FamilySymbol;
					}
				}
				if (familySymbol != null)
				{
					transaction.Commit();
					return familySymbol;
				}
			}
			transaction.RollBack();
		}
		catch
		{
		}
		return null;
	}

	public string rfCl9RRjyHq()
	{
		try
		{
			EmbeddedFamilyExtractor.J9Gl9oImXOU(Log);
			string targetTemplateFolder = EmbeddedFamilyExtractor.TargetTemplateFolder;
			if (Directory.Exists(targetTemplateFolder))
			{
				string text = KGNl9DpeVvb(targetTemplateFolder, "*Structural Trusses.rft").FirstOrDefault();
				if (!string.IsNullOrEmpty(text))
				{
					Log("Dung template dan dung chung: " + text);
					return text;
				}
			}
		}
		catch
		{
		}
		try
		{
			string familyTemplatePath = k7Bl9KKdPCT.Application.FamilyTemplatePath;
			if (!string.IsNullOrEmpty(familyTemplatePath) && Directory.Exists(familyTemplatePath))
			{
				string text2 = KGNl9DpeVvb(familyTemplatePath, "*Structural Trusses.rft").FirstOrDefault();
				if (!string.IsNullOrEmpty(text2))
				{
					return text2;
				}
				string text3 = Directory.GetParent(familyTemplatePath)?.FullName;
				if (!string.IsNullOrEmpty(text3) && Directory.Exists(text3))
				{
					text2 = KGNl9DpeVvb(text3, "*Structural Trusses.rft").FirstOrDefault();
					if (!string.IsNullOrEmpty(text2))
					{
						return text2;
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			string text4 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Families", "Templates");
			if (Directory.Exists(text4))
			{
				string text5 = KGNl9DpeVvb(text4, "*Structural Trusses.rft").FirstOrDefault();
				if (!string.IsNullOrEmpty(text5))
				{
					return text5;
				}
			}
		}
		catch
		{
		}
		string[] array = new string[10] { "C:\\ProgramData\\Autodesk\\RVT 2026\\Family Templates\\English\\Metric Structural Trusses.rft", "C:\\ProgramData\\Autodesk\\RVT 2025\\Family Templates\\English\\Metric Structural Trusses.rft", "C:\\ProgramData\\Autodesk\\RVT 2024\\Family Templates\\English\\Metric Structural Trusses.rft", "C:\\ProgramData\\Autodesk\\RVT 2023\\Family Templates\\English\\Metric Structural Trusses.rft", "C:\\ProgramData\\Autodesk\\RVT 2022\\Family Templates\\English\\Metric Structural Trusses.rft", "C:\\ProgramData\\Autodesk\\RVT 2021\\Family Templates\\English\\Metric Structural Trusses.rft", "C:\\ProgramData\\Autodesk\\RVT 2020\\Family Templates\\English\\Metric Structural Trusses.rft", "C:\\ProgramData\\Autodesk\\RVT 2019\\Family Templates\\English\\Metric Structural Trusses.rft", "C:\\ProgramData\\Autodesk\\RVT 2024\\Family Templates\\English-Imperial\\Structural Trusses.rft", "C:\\ProgramData\\Autodesk\\RVT 2025\\Family Templates\\English-Imperial\\Structural Trusses.rft" };
		int num = 0;
		string text8;
		while (true)
		{
			if (num >= array.Length)
			{
				string text6 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Autodesk");
				if (Directory.Exists(text6))
				{
					List<string> source = KGNl9DpeVvb(text6, "*Structural Trusses.rft");
					string text7 = source.FirstOrDefault((string f) => f.IndexOf("Metric", StringComparison.OrdinalIgnoreCase) >= 0) ?? source.FirstOrDefault();
					if (!string.IsNullOrEmpty(text7))
					{
						return text7;
					}
				}
				return null;
			}
			text8 = array[num];
			if (File.Exists(text8))
			{
				break;
			}
			num++;
		}
		return text8;
	}

	private FamilySymbol YOUl9J49gbB(string string_0, List<TrussNodeData> list_0, List<TrussMemberData> list_1, double double_0, double double_1, double double_2, string string_1, out string string_2)
	{
		string_2 = string.Empty;
		try
		{
			if (string.IsNullOrEmpty(string_0) || !File.Exists(string_0))
			{
				string_2 = "Tệp template '" + string_0 + "' không tồn tại trên đĩa.";
				return null;
			}
			Document document = k7Bl9KKdPCT.Application.NewFamilyDocument(string_0);
			if (document == null)
			{
				string_2 = "Không thể mở NewFamilyDocument từ tệp template '" + Path.GetFileName(string_0) + "'.";
				return null;
			}
			using (Transaction transaction = new Transaction(document, "Create Parametric Truss Symbolic Curves"))
			{
				transaction.Start();
				GraphicsStyle graphicsStyle = M2Ml9wyynf4(document, BuiltInCategory.OST_TrussTopChordCurve, "Top Chord");
				GraphicsStyle graphicsStyle2 = M2Ml9wyynf4(document, BuiltInCategory.OST_TrussBottomChordCurve, "Bottom Chord");
				GraphicsStyle graphicsStyle3 = M2Ml9wyynf4(document, BuiltInCategory.OST_TrussVertWebCurve, "Web", "Vertical Web");
				GraphicsStyle graphicsStyle4 = M2Ml9wyynf4(document, BuiltInCategory.OST_TrussDiagWebCurve, "Web", "Diagonal Web");
				View view = new FilteredElementCollector(document).OfClass(typeof(ViewPlan)).Cast<ViewPlan>().FirstOrDefault((ViewPlan v) => !v.IsTemplate);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 2);
				defaultInterpolatedStringHandler.AppendLiteral("View de ve detail curve: '");
				object obj;
				if (view != null)
				{
					obj = view.Name;
					if (obj != null)
					{
						goto IL_0151;
					}
				}
				else
				{
					obj = null;
				}
				obj = "KHONG CO";
				goto IL_0151;
				IL_034f:
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2;
				object obj2;
				defaultInterpolatedStringHandler2.AppendFormatted((string?)obj2);
				defaultInterpolatedStringHandler2.AppendLiteral(", Bottom=");
				object obj3;
				if (graphicsStyle2 != null)
				{
					obj3 = graphicsStyle2.Name;
					if (obj3 != null)
					{
						goto IL_0377;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "NULL";
				goto IL_0377;
				IL_0151:
				defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
				defaultInterpolatedStringHandler.AppendLiteral("' (");
				defaultInterpolatedStringHandler.AppendFormatted(view?.ViewType);
				defaultInterpolatedStringHandler.AppendLiteral(")");
				Log(defaultInterpolatedStringHandler.ToStringAndClear());
				List<SketchPlane> list = new FilteredElementCollector(document).OfClass(typeof(SketchPlane)).Cast<SketchPlane>().ToList();
				Log($"Family template: {Path.GetFileName(string_0)}. So SketchPlane co san={list.Count}: " + string.Join(" | ", list.Select((SketchPlane sp) => $"{sp.Name}/N={sp.GetPlane().Normal}/O={sp.GetPlane().Origin}")));
				SketchPlane sketchPlane = (from sp in list
					where Math.Abs(Math.Abs(sp.GetPlane().Normal.Z) - 1.0) < 0.0001
					orderby Math.Abs(sp.GetPlane().Origin.Z)
					select sp).FirstOrDefault();
				double z;
				if (sketchPlane != null)
				{
					Autodesk.Revit.DB.Plane plane = sketchPlane.GetPlane();
					z = plane.Origin.Z;
					Log($"Dung SketchPlane: {sketchPlane.Name}, Normal={plane.Normal}, Z={z:F6}");
					PFOl9ryrATi(document, new string[2] { "Truss Length", "Truss Length (default)" }, double_0);
					PFOl9ryrATi(document, new string[2] { "Truss Height", "Truss Height (default)" }, double_1);
					defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(46, 4);
					defaultInterpolatedStringHandler2.AppendLiteral("Subcategory Style: Top=");
					if (graphicsStyle != null)
					{
						obj2 = graphicsStyle.Name;
						if (obj2 != null)
						{
							goto IL_034f;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "NULL";
					goto IL_034f;
				}
				transaction.RollBack();
				document.Close(saveModified: false);
				string_2 = "Template Dàn Thép không có mặt phẳng phác thảo nằm ngang nào để vẽ đường trục thanh, và Revit không cho phép tạo mặt phẳng mới trong Family Dàn Thép. Kiểm tra tệp template: " + string_0;
				Log(string_2);
				return null;
				IL_0377:
				defaultInterpolatedStringHandler2.AppendFormatted((string?)obj3);
				defaultInterpolatedStringHandler2.AppendLiteral(", ");
				defaultInterpolatedStringHandler2.AppendLiteral("Vert=");
				object obj4;
				if (graphicsStyle3 != null)
				{
					obj4 = graphicsStyle3.Name;
					if (obj4 != null)
					{
						goto IL_03ac;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = "NULL";
				goto IL_03ac;
				IL_03d4:
				object obj5;
				defaultInterpolatedStringHandler2.AppendFormatted((string?)obj5);
				Log(defaultInterpolatedStringHandler2.ToStringAndClear());
				document.Regenerate();
				KAPl9v1vtJL(document, double_0, double_1, out var double_3, out var _, out var double_5, out var _);
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				double num5 = list_0.Min((TrussNodeData n) => n.Y);
				Log($"Neo goc: nut goi trai X={double_2:F1}mm, minY={num5:F1}mm -> xLeft={double_3 * 304.8:F1}mm, yBottom={double_5 * 304.8:F1}mm");
				Dictionary<int, TrussNodeData> dictionary = list_0.ToDictionary((TrussNodeData n) => n.Id);
				foreach (TrussMemberData item in list_1)
				{
					if (!dictionary.TryGetValue(item.StartNodeId, out var value) || !dictionary.TryGetValue(item.EndNodeId, out var value2))
					{
						num2++;
						continue;
					}
					XYZ xYZ = new XYZ(double_3 + (value.X - double_2) / 304.8, double_5 + (value.Y - num5) / 304.8, z);
					XYZ xYZ2 = new XYZ(double_3 + (value2.X - double_2) / 304.8, double_5 + (value2.Y - num5) / 304.8, z);
					if (xYZ.DistanceTo(xYZ2) >= 0.01)
					{
						Line geometryCurve = Line.CreateBound(xYZ, xYZ2);
						ModelCurve modelCurve = document.FamilyCreate.NewModelCurve(geometryCurve, sketchPlane);
						if (modelCurve != null)
						{
							num++;
							TrussCurveType trussCurveType_ = fm9l9BjstKO(item.Type);
							if (!OGwl9G9Lm62(modelCurve, trussCurveType_, item.Type, num == 1))
							{
								num4++;
							}
						}
					}
					else
					{
						num3++;
						Log($"BO QUA thanh {item.Type} ({item.StartNodeId}->{item.EndNodeId}): 2 dau trung nhau. p1={xYZ}, p2={xYZ2}");
					}
				}
				Log($"Ket qua ve duong truc trong Family: tong thanh dau vao={list_1.Count}, tao duoc={num}, thieu nut={num2}, bi bep/trung diem={num3}, thieu subcategory={num4}");
				if (num4 > 0)
				{
					cefl9X6Tar8(document);
					transaction.Commit();
					string text = XHSl9QLJudY(document, string_1);
					document.Close(saveModified: false);
					string_2 = $"Không đặt được TrussCurveType cho {num4}/{list_1.Count} đường trục. " + "Revit phân loại thanh dàn qua thuộc tính này nên nếu thiếu sẽ sinh ra Dàn Thép rỗng 0 thanh.\n\nĐã lưu Family để kiểm tra: " + text + "\n\nLog: " + LogFilePath;
					Log(string_2);
					return null;
				}
				if (num == 0)
				{
					transaction.RollBack();
					document.Close(saveModified: false);
					string_2 = "Không vẽ được đường trục nào trong Family Dàn Thép → Revit sẽ không sinh ra thanh nào. Xem log: " + LogFilePath;
					Log(string_2);
					return null;
				}
				transaction.Commit();
				goto end_IL_005a;
				IL_03ac:
				defaultInterpolatedStringHandler2.AppendFormatted((string?)obj4);
				defaultInterpolatedStringHandler2.AppendLiteral(", Diag=");
				if (graphicsStyle4 != null)
				{
					obj5 = graphicsStyle4.Name;
					if (obj5 != null)
					{
						goto IL_03d4;
					}
				}
				else
				{
					obj5 = null;
				}
				obj5 = "NULL";
				goto IL_03d4;
				end_IL_005a:;
			}
			string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Families", "Trusses");
			Directory.CreateDirectory(text2);
			string text3 = Path.Combine(text2, $"HT_Truss_{string_1}_{DateTime.Now:yyyyMMdd_HHmmss}.rfa");
			SaveAsOptions options = new SaveAsOptions
			{
				OverwriteExistingFile = true
			};
			document.SaveAs(text3, options);
			document.Close(saveModified: false);
			using Transaction transaction2 = new Transaction(k7Bl9KKdPCT, "Load Custom Generated Truss Family");
			transaction2.Start();
			FamilySymbol familySymbol;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3;
			object obj6;
			if (k7Bl9KKdPCT.LoadFamily(text3, out var GFaJb2sawJB) && GFaJb2sawJB != null)
			{
				familySymbol = new FilteredElementCollector(k7Bl9KKdPCT).OfCategory(BuiltInCategory.OST_Truss).WhereElementIsElementType().Cast<FamilySymbol>()
					.FirstOrDefault((FamilySymbol s) => s.Family != null && s.Family.Id == GFaJb2sawJB.Id);
				if (familySymbol == null)
				{
					ISet<ElementId> familySymbolIds = GFaJb2sawJB.GetFamilySymbolIds();
					if (familySymbolIds != null && familySymbolIds.Count > 0)
					{
						familySymbol = k7Bl9KKdPCT.GetElement(familySymbolIds.FirstOrDefault()) as FamilySymbol;
					}
				}
				if (familySymbol != null)
				{
					defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(55, 4);
					defaultInterpolatedStringHandler3.AppendLiteral("Da nap Family '");
					defaultInterpolatedStringHandler3.AppendFormatted(Path.GetFileName(text3));
					defaultInterpolatedStringHandler3.AppendLiteral("' -> Symbol '");
					defaultInterpolatedStringHandler3.AppendFormatted(familySymbol.Name);
					defaultInterpolatedStringHandler3.AppendLiteral("', ");
					defaultInterpolatedStringHandler3.AppendLiteral("Category=");
					Category category = familySymbol.Category;
					if (category != null)
					{
						obj6 = category.Name;
						if (obj6 != null)
						{
							goto IL_0b7f;
						}
					}
					else
					{
						obj6 = null;
					}
					obj6 = "NULL";
					goto IL_0b7f;
				}
			}
			string_2 = "Không nạp được Family Dàn Thép vừa sinh: " + text3;
			Log(string_2);
			transaction2.RollBack();
			goto end_IL_0a34;
			IL_0b7f:
			defaultInterpolatedStringHandler3.AppendFormatted((string?)obj6);
			defaultInterpolatedStringHandler3.AppendLiteral(", la TrussType=");
			defaultInterpolatedStringHandler3.AppendFormatted(familySymbol is TrussType);
			Log(defaultInterpolatedStringHandler3.ToStringAndClear());
			transaction2.Commit();
			return familySymbol;
			end_IL_0a34:;
		}
		catch (Exception ex)
		{
			string_2 = "Ngoại lệ khi sinh Family từ template .rft: " + ex.Message;
			Log($"EXCEPTION: {ex}");
		}
		return null;
	}

	private List<string> KGNl9DpeVvb(string string_0, string string_1)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(string_0) || !Directory.Exists(string_0))
		{
			return list;
		}
		try
		{
			list.AddRange(Directory.GetFiles(string_0, string_1));
		}
		catch
		{
		}
		try
		{
			string[] directories = Directory.GetDirectories(string_0);
			foreach (string string_2 in directories)
			{
				try
				{
					list.AddRange(KGNl9DpeVvb(string_2, string_1));
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private GraphicsStyle ViSl9baeXTj(Document document_1, BuiltInCategory builtInCategory_0)
	{
		try
		{
			Category category = document_1.OwnerFamily?.FamilyCategory;
			if (category != null)
			{
				foreach (Category subCategory in category.SubCategories)
				{
					if (subCategory.BuiltInCategory == builtInCategory_0)
					{
						GraphicsStyle graphicsStyle = subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
						if (graphicsStyle != null)
						{
							Log($"{builtInCategory_0} -> subcategory '{subCategory.Name}' cua FamilyCategory '{category.Name}', StyleId={graphicsStyle.Id}");
							return graphicsStyle;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log($"Loi doc SubCategories cua FamilyCategory cho {builtInCategory_0}: {ex.Message}");
		}
		try
		{
			Category category3 = document_1.Settings.Categories.get_Item(BuiltInCategory.OST_Truss);
			if (category3 != null)
			{
				foreach (Category subCategory2 in category3.SubCategories)
				{
					if (subCategory2.BuiltInCategory == builtInCategory_0)
					{
						GraphicsStyle graphicsStyle2 = subCategory2.GetGraphicsStyle(GraphicsStyleType.Projection);
						if (graphicsStyle2 != null)
						{
							Log($"{builtInCategory_0} -> subcategory '{subCategory2.Name}' qua Settings.Categories[OST_Truss], StyleId={graphicsStyle2.Id}");
							return graphicsStyle2;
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
			GraphicsStyle graphicsStyle3 = new FilteredElementCollector(document_1).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle g) => g.GraphicsStyleCategory != null && g.GraphicsStyleCategory.BuiltInCategory == builtInCategory_0 && g.GraphicsStyleType == GraphicsStyleType.Projection);
			if (graphicsStyle3 != null)
			{
				Log($"{builtInCategory_0} -> GraphicsStyle Id={graphicsStyle3.Id} qua collector (nhanh du phong).");
				return graphicsStyle3;
			}
		}
		catch
		{
		}
		Log($"KHONG lay duoc GraphicsStyle cho {builtInCategory_0}.");
		return null;
	}

	private void KAPl9v1vtJL(Document document_1, double double_0, double double_1, out double double_2, out double double_3, out double double_4, out double double_5)
	{
		double num = double_0 / 304.8;
		double num2 = double_1 / 304.8;
		double_2 = (0.0 - num) / 2.0;
		double_3 = num / 2.0;
		double_4 = (0.0 - num2) / 2.0;
		double_5 = num2 / 2.0;
		try
		{
			List<ReferencePlane> list = new FilteredElementCollector(document_1).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>().ToList();
			List<string> list2 = new List<string>();
			List<double> list3 = new List<double>();
			List<double> list4 = new List<double>();
			foreach (ReferencePlane item in list)
			{
				XYZ normal = item.Normal;
				XYZ origin = item.GetPlane().Origin;
				list2.Add($"'{item.Name}'/N={normal}/O=({origin.X * 304.8:F0},{origin.Y * 304.8:F0})mm");
				if (Math.Abs(Math.Abs(normal.X) - 1.0) >= 0.0001)
				{
					if (Math.Abs(Math.Abs(normal.Y) - 1.0) < 0.0001)
					{
						list4.Add(origin.Y);
					}
				}
				else
				{
					list3.Add(origin.X);
				}
			}
			Log($"ReferencePlane do duoc ({list.Count}): {string.Join(" | ", list2)}");
			if (list3.Count >= 2)
			{
				double_2 = list3.Min();
				double_3 = list3.Max();
			}
			if (list4.Count >= 2)
			{
				double_4 = list4.Min();
				double_5 = list4.Max();
			}
			double num3 = (double_3 - double_2) * 304.8;
			double num4 = (double_5 - double_4) * 304.8;
			Log($"Khung dan do duoc: rong={num3:F1}mm (thiet ke {double_0:F1}mm, lech {num3 - double_0:F1}mm), cao={num4:F1}mm (thiet ke {double_1:F1}mm, lech {num4 - double_1:F1}mm)");
			if (Math.Abs(num3 - double_0) > 1.0)
			{
				Log("CANH BAO: chieu rong khung reference plane khong trung khau do thiet ke -> tham so 'Truss Length' co the chua duoc ap dung.");
			}
		}
		catch (Exception ex)
		{
			Log("Khong do duoc ReferencePlane, dung mac dinh doi xung: " + ex.Message);
		}
	}

	private TrussCurveType fm9l9BjstKO(HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType trussMemberType_0)
	{
		return trussMemberType_0 switch
		{
			HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType.TopChord => TrussCurveType.TopChord, 
			HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType.BottomChord => TrussCurveType.BottomChord, 
			_ => TrussCurveType.Web, 
		};
	}

	private bool OGwl9G9Lm62(ModelCurve modelCurve_0, TrussCurveType trussCurveType_0, HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType trussMemberType_0, bool bool_0)
	{
		string text = null;
		try
		{
			modelCurve_0.TrussCurveType = trussCurveType_0;
		}
		catch (Exception ex)
		{
			text = ex.Message;
		}
		TrussCurveType trussCurveType = TrussCurveType.NonTrussCurve;
		string text2 = null;
		try
		{
			trussCurveType = modelCurve_0.TrussCurveType;
		}
		catch (Exception ex2)
		{
			text2 = ex2.Message;
		}
		bool flag = text == null && text2 == null && trussCurveType == trussCurveType_0;
		if (bool_0)
		{
			Log($"--- Chan doan duong truc dau tien ({trussMemberType_0}) ---");
			Log($"  Loai element: {modelCurve_0.GetType().Name}, Category='{modelCurve_0.Category?.Name}'");
			Log($"  Dat TrussCurveType = {trussCurveType_0}: {((text != null) ? ("THAT BAI - " + text) : "OK")}");
			Log("  Doc lai TrussCurveType = " + ((text2 == null) ? trussCurveType.ToString() : ("LOI - " + text2)));
			Log("  => Nghiem thu: " + (flag ? "DAT" : "KHONG DAT"));
		}
		return flag;
	}

	private bool FLTl9h3brAt(CurveElement curveElement_0, GraphicsStyle graphicsStyle_0, HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType trussMemberType_0, bool bool_0)
	{
		BuiltInCategory builtInCategory = BuiltInCategory.INVALID;
		try
		{
			builtInCategory = graphicsStyle_0.GraphicsStyleCategory?.BuiltInCategory ?? BuiltInCategory.INVALID;
		}
		catch
		{
		}
		if (bool_0)
		{
			Log($"--- Chan doan duong truc dau tien ({trussMemberType_0}) ---");
			Log("  Loai element: " + curveElement_0.GetType().Name);
			Log($"  TRUOC khi gan: Category='{curveElement_0.Category?.Name}', BIC={curveElement_0.Category?.BuiltInCategory}");
			Log($"  Style muon gan: Name='{graphicsStyle_0.Name}', Id={graphicsStyle_0.Id}, Category='{graphicsStyle_0.GraphicsStyleCategory?.Name}', BIC={builtInCategory}");
		}
		string text = null;
		try
		{
			curveElement_0.LineStyle = graphicsStyle_0;
		}
		catch (Exception ex)
		{
			text = ex.Message;
		}
		string text2 = null;
		if (text != null)
		{
			if (!(curveElement_0 is ModelCurve modelCurve))
			{
				text2 = "(DetailCurve khong co thuoc tinh Subcategory)";
			}
			else
			{
				try
				{
					modelCurve.Subcategory = graphicsStyle_0;
				}
				catch (Exception ex2)
				{
					text2 = ex2.Message;
				}
			}
		}
		BuiltInCategory builtInCategory2 = BuiltInCategory.INVALID;
		string value = "(null)";
		try
		{
			if (curveElement_0.LineStyle is GraphicsStyle graphicsStyle)
			{
				value = graphicsStyle.Name;
				builtInCategory2 = graphicsStyle.GraphicsStyleCategory?.BuiltInCategory ?? BuiltInCategory.INVALID;
			}
		}
		catch
		{
		}
		bool flag = builtInCategory != BuiltInCategory.INVALID && builtInCategory2 == builtInCategory;
		if (bool_0)
		{
			Log("  Gan LineStyle  : " + ((text != null) ? ("THAT BAI - " + text) : "OK"));
			if (text != null)
			{
				Log("  Gan Subcategory: " + ((text2 == null) ? "OK" : ("THAT BAI - " + text2)));
			}
			Log($"  SAU khi gan: Category='{curveElement_0.Category?.Name}' (luon la Lines, khong quan trong), LineStyle='{value}', LineStyle.Category BIC={builtInCategory2}");
			Log("  => Nghiem thu: " + ((!flag) ? $"KHONG DAT (can {builtInCategory}, thuc te {builtInCategory2})" : "DAT"));
		}
		return flag;
	}

	private GraphicsStyle M2Ml9wyynf4(Document document_1, BuiltInCategory builtInCategory_0, params string[] subNames)
	{
		BuiltInCategory[] array = new BuiltInCategory[2]
		{
			BuiltInCategory.OST_StructuralTruss,
			BuiltInCategory.OST_Truss
		};
		foreach (BuiltInCategory builtInCategory in array)
		{
			Category category;
			try
			{
				category = document_1.Settings.Categories.get_Item(builtInCategory);
			}
			catch
			{
				continue;
			}
			if (category == null)
			{
				continue;
			}
			foreach (string text in subNames)
			{
				try
				{
					Category category2 = category.SubCategories.get_Item(text);
					GraphicsStyle graphicsStyle = category2?.GetGraphicsStyle(GraphicsStyleType.Projection);
					if (graphicsStyle != null)
					{
						Log($"{builtInCategory_0} -> subcategory '{text}' cua '{category.Name}'[{builtInCategory}], StyleId={graphicsStyle.Id}, BIC subcategory={category2.BuiltInCategory}");
						return graphicsStyle;
					}
				}
				catch
				{
				}
			}
		}
		return ViSl9baeXTj(document_1, builtInCategory_0);
	}

	private string XHSl9QLJudY(Document document_1, string string_0)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Families", "Trusses");
			Directory.CreateDirectory(text);
			string text2 = Path.Combine(text, $"DEBUG_Truss_{DateTime.Now:yyyyMMdd_HHmmss}.rfa");
			document_1.SaveAs(text2, new SaveAsOptions
			{
				OverwriteExistingFile = true
			});
			Log("Da luu Family de kiem tra: " + text2);
			return text2;
		}
		catch (Exception ex)
		{
			Log("Khong luu duoc Family de kiem tra: " + ex.Message);
			return "(không lưu được)";
		}
	}

	private string lqyl963B5QG(CurveElement curveElement_0)
	{
		try
		{
			Element lineStyle = curveElement_0.LineStyle;
			object obj;
			if (lineStyle == null)
			{
				obj = null;
			}
			else
			{
				obj = lineStyle.Name;
				if (obj != null)
				{
					goto IL_001d;
				}
			}
			obj = "(null)";
			goto IL_001d;
			IL_001d:
			return (string)obj;
		}
		catch (Exception ex)
		{
			return "(loi: " + ex.Message + ")";
		}
	}

	private void PFOl9ryrATi(Document document_1, string[] string_0, double double_0)
	{
		if (!(double_0 > 0.0))
		{
			return;
		}
		try
		{
			FamilyManager familyManager = document_1.FamilyManager;
			if (familyManager == null)
			{
				Log("FamilyManager null - khong dat duoc tham so kich thuoc family.");
				return;
			}
			if (familyManager.CurrentType == null)
			{
				if (familyManager.Types.Size > 0)
				{
					{
						IEnumerator enumerator = familyManager.Types.GetEnumerator();
						try
						{
							if (enumerator.MoveNext())
							{
								FamilyType currentType = (FamilyType)enumerator.Current;
								familyManager.CurrentType = currentType;
							}
						}
						finally
						{
							IDisposable disposable = enumerator as IDisposable;
							if (disposable != null)
							{
								disposable.Dispose();
							}
						}
					}
				}
				else
				{
					familyManager.NewType("HT_Truss");
				}
				Log("Da dat FamilyType hien hanh: '" + familyManager.CurrentType?.Name + "'");
			}
			foreach (string text in string_0)
			{
				FamilyParameter familyParameter = familyManager.get_Parameter(text);
				if (familyParameter != null && !familyParameter.IsDeterminedByFormula && !familyParameter.IsReadOnly)
				{
					familyManager.Set(familyParameter, double_0 / 304.8);
					Log($"Dat tham so family '{text}' = {double_0}mm.");
					return;
				}
			}
			Log($"Khong tim thay tham so family nao trong [{string.Join(", ", string_0)}]. Tham so co san: {string.Join(", ", from FamilyParameter p in familyManager.Parameters
				select p.Definition?.Name)}");
		}
		catch (Exception ex)
		{
			Log("Loi dat tham so family [" + string.Join(", ", string_0) + "]: " + ex.Message);
		}
	}

	private void cefl9X6Tar8(Document document_1)
	{
		try
		{
			Category category = document_1.OwnerFamily?.FamilyCategory;
			Log($"FamilyCategory = '{category?.Name}' [{category?.BuiltInCategory}]");
			if (category != null)
			{
				List<string> list = (from Category c in category.SubCategories
					select $"'{c.Name}'[{c.BuiltInCategory}]").ToList();
				Log($"SubCategories cua FamilyCategory ({list.Count}): {string.Join(" | ", list)}");
			}
		}
		catch (Exception ex)
		{
			Log("Khong doc duoc SubCategories cua FamilyCategory: " + ex.Message);
		}
		try
		{
			List<string> list2 = (from GraphicsStyle g in new FilteredElementCollector(document_1).OfClass(typeof(GraphicsStyle))
				where g.GraphicsStyleCategory != null
				select $"{g.GraphicsStyleCategory.Name}[{g.GraphicsStyleCategory.BuiltInCategory}]/{g.GraphicsStyleType}").Distinct().ToList();
			Log($"GraphicsStyle co san trong family ({list2.Count}): {string.Join(" | ", list2)}");
		}
		catch (Exception ex2)
		{
			Log("Khong liet ke duoc GraphicsStyle: " + ex2.Message);
		}
		try
		{
			foreach (Category category2 in document_1.Settings.Categories)
			{
				string text = category2.Name ?? string.Empty;
				if (text.IndexOf("Truss", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Chord", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Web", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Line", StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				string value;
				try
				{
					value = string.Join(", ", from Category c in category2.SubCategories
						select $"'{c.Name}'[{c.BuiltInCategory}]");
				}
				catch (Exception ex3)
				{
					value = "(khong doc duoc: " + ex3.Message + ")";
				}
				Log($"Category '{text}'[{category2.BuiltInCategory}] -> SubCategories: {value}");
			}
		}
		catch (Exception ex4)
		{
			Log("Khong liet ke duoc Settings.Categories: " + ex4.Message);
		}
	}

	private GraphicsStyle Ch9l90iwuQD(HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType trussMemberType_0, GraphicsStyle graphicsStyle_0, GraphicsStyle graphicsStyle_1, GraphicsStyle graphicsStyle_2, GraphicsStyle graphicsStyle_3)
	{
		return trussMemberType_0 switch
		{
			HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType.DiagonalWeb => graphicsStyle_3 ?? graphicsStyle_2, 
			HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType.TopChord => graphicsStyle_0 ?? graphicsStyle_1, 
			HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType.BottomChord => graphicsStyle_1 ?? graphicsStyle_0, 
			HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType.VerticalWeb => graphicsStyle_2 ?? graphicsStyle_3, 
			_ => graphicsStyle_0, 
		};
	}

	private FamilySymbol syQl9216kEu(List<TrussMemberData> list_0, HtStructural.Addin.Features.Modeling.Truss.Models.TrussMemberType trussMemberType_0, Dictionary<string, FamilySymbol> dictionary_0)
	{
		TrussMemberData trussMemberData = list_0.FirstOrDefault((TrussMemberData x) => x.Type == trussMemberType_0);
		if (trussMemberData == null || trussMemberData.Profile == null || !dictionary_0.TryGetValue(trussMemberData.Profile.Name, out var value))
		{
			return dictionary_0.Values.FirstOrDefault();
		}
		return value;
	}

	private void TZal9fULpPK(Element element_0, BuiltInParameter builtInParameter_0, string[] string_0, ElementId elementId_0)
	{
		if (element_0 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			Log($"Bo qua gan tiet dien cho {builtInParameter_0}: chua co FamilySymbol hop le.");
			return;
		}
		Parameter parameter = element_0.get_Parameter(builtInParameter_0);
		if (parameter != null && !parameter.IsReadOnly)
		{
			bool flag = parameter.Set(elementId_0);
			Log($"Gan {builtInParameter_0} = Id {elementId_0} qua BuiltInParameter: {((!flag) ? "THAT BAI" : "OK")}");
			if (flag)
			{
				return;
			}
		}
		foreach (string text in string_0)
		{
			parameter = element_0.LookupParameter(text);
			if (parameter != null && !parameter.IsReadOnly)
			{
				bool flag2 = parameter.Set(elementId_0);
				Log($"Gan tham so '{text}' = Id {elementId_0}: {((!flag2) ? "THAT BAI" : "OK")}");
				if (flag2)
				{
					return;
				}
			}
		}
		Log($"KHONG gan duoc tiet dien cho {builtInParameter_0} (khong tim thay tham so kha dung).");
	}

	private Dictionary<string, FamilySymbol> L22l9IoQGb4(List<TrussMemberData> list_0)
	{
		Dictionary<string, FamilySymbol> dictionary = new Dictionary<string, FamilySymbol>(StringComparer.OrdinalIgnoreCase);
		List<FamilySymbol> list = new FilteredElementCollector(k7Bl9KKdPCT).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsElementType().Cast<FamilySymbol>()
			.ToList();
		Log($"Tiet dien: co {list.Count} FamilySymbol Structural Framing trong du an. Cac Family: {string.Join(", ", list.Select((FamilySymbol s) => s.FamilyName).Distinct())}");
		if (list.Count != 0)
		{
			foreach (SteelProfile VrRJb5OIQYW in (from m in list_0
				select m.Profile into p
				where p != null
				group p by p.Name into g
				select g.First()).ToList())
			{
				List<FamilySymbol> list2 = list.Where((FamilySymbol s) => string.Equals(s.Name, VrRJb5OIQYW.Name, StringComparison.OrdinalIgnoreCase) || string.Equals(s.FamilyName + " : " + s.Name, VrRJb5OIQYW.Name, StringComparison.OrdinalIgnoreCase)).ToList();
				FamilySymbol familySymbol = list2.FirstOrDefault((FamilySymbol s) => wZtl9WUynQR(s, VrRJb5OIQYW));
				if (familySymbol == null)
				{
					if (list2.Count > 0)
					{
						Log($"Tiet dien '{VrRJb5OIQYW.Name}': BO QUA Type trung ten vi Family sai dang tiet dien [{string.Join(", ", list2.Select((FamilySymbol s) => s.FamilyName).Distinct())}] - can Family dang {VrRJb5OIQYW.Category}. Se tao Type moi tu Family dung dang.");
					}
					FamilySymbol lILJb7UMtdG = Gjdl98KFKDk(list, VrRJb5OIQYW);
					if (lILJb7UMtdG != null)
					{
						FamilySymbol familySymbol2 = new FilteredElementCollector(k7Bl9KKdPCT).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsElementType().Cast<FamilySymbol>()
							.FirstOrDefault((FamilySymbol s) => s.Family != null && s.Family.Id == lILJb7UMtdG.Family.Id && string.Equals(s.Name, VrRJb5OIQYW.Name, StringComparison.OrdinalIgnoreCase));
						if (familySymbol2 == null)
						{
							FamilySymbol familySymbol3 = ziDl9SlX9Yp(lILJb7UMtdG, VrRJb5OIQYW.Name, out var string_);
							if (familySymbol3 != null)
							{
								qxll912Hm39(familySymbol3, VrRJb5OIQYW);
								dictionary[VrRJb5OIQYW.Name] = familySymbol3;
								if (!string.Equals(string_, VrRJb5OIQYW.Name, StringComparison.Ordinal))
								{
									Log($"Tiet dien '{VrRJb5OIQYW.Name}': ten Type da bi chiem nen dat thanh '{string_}'.");
								}
							}
							else
							{
								Log($"Tiet dien '{VrRJb5OIQYW.Name}': khong Duplicate duoc tu '{lILJb7UMtdG.FamilyName}'.");
							}
						}
						else
						{
							qxll912Hm39(familySymbol2, VrRJb5OIQYW);
							dictionary[VrRJb5OIQYW.Name] = familySymbol2;
							Log($"Tiet dien '{VrRJb5OIQYW.Name}': dung lai Type '{familySymbol2.FamilyName} : {familySymbol2.Name}' (dung dang tiet dien).");
						}
					}
					else
					{
						Log("Tiet dien '" + VrRJb5OIQYW.Name + "': KHONG tim duoc Family goc phu hop.");
					}
				}
				else
				{
					dictionary[VrRJb5OIQYW.Name] = familySymbol;
					Log($"Tiet dien '{VrRJb5OIQYW.Name}': dung Type co san '{familySymbol.FamilyName} : {familySymbol.Name}'.");
				}
			}
			return dictionary;
		}
		Log("CANH BAO: du an khong co Family Structural Framing nao -> khong the tao tiet dien thanh.");
		return dictionary;
	}

	private void elol9ySZfiQ(SteelProfile steelProfile_0, out string[] string_0, out string[] string_1, out string[] string_2)
	{
		string[] array = new string[4] { "concrete", "precast", "btct", "thang" };
		bool flag = Math.Abs(steelProfile_0.Width - steelProfile_0.Height) < 1.0;
		string text = (steelProfile_0.Category ?? string.Empty).ToUpperInvariant();
		if (text != null)
		{
			switch (text.Length)
			{
			case 6:
			{
				char c = text[0];
				if (c == 'H')
				{
					if (text == "H_BEAM")
					{
						string_0 = new string[5] { "universal column", "wide flange", "w-wide", "w shapes", "uc" };
						string_1 = array.Concat(new string[9] { "hollow", "hss", "pipe", "round", "angle", "channel", "tee", "joist", "pile" }).ToArray();
						string_2 = new string[3] { "M_W-Wide Flange.rfa", "UC-Universal Column.rfa", "M_W Shapes.rfa" };
						return;
					}
				}
				else if (c == 'I' && text == "I_BEAM")
				{
					string_0 = new string[7] { "universal beam", "rolled steel joist", "rsj", "wide flange", "w-wide", "w shapes", "i beam" };
					string_1 = array.Concat(new string[9] { "hollow", "hss", "pipe", "round", "angle", "channel", "tee", "bar joist", "pile" }).ToArray();
					string_2 = new string[3] { "UB-Universal Beam.rfa", "M_W-Wide Flange.rfa", "RSJ-Rolled Steel Joist.rfa" };
					return;
				}
				break;
			}
			case 10:
				if (text == "PIPE_ROUND")
				{
					string_0 = new string[8] { "round structural tubing", "chs", "circular hollow", "pipe", "hss round", "round", "ong", "ống" };
					string_1 = array.Concat(new string[9] { "square", "shs", "rectangular", "rhs", "angle", "channel", "flange", "tee", "bars" }).ToArray();
					string_2 = new string[3] { "M_HSS-Round Structural Tubing.rfa", "M_Pipe.rfa", "M_HSS Round.rfa" };
					return;
				}
				break;
			case 15:
				if (text == "LL_DOUBLE_ANGLE")
				{
					string_0 = new string[5] { "ll-double angle", "double angle", "ll", "goc kep", "góc kép" };
					string_1 = array.Concat(new string[9] { "hollow", "hss", "pipe", "round", "channel", "flange", "tee", "joist", "pile" }).ToArray();
					string_2 = new string[1] { "M_LL-Double Angle.rfa" };
					return;
				}
				break;
			case 9:
				if (text == "C_CHANNEL")
				{
					string_0 = new string[10] { "c-channel", "parallel flange channel", "pfc", "miscellaneous channel", "c shapes", "channel", "thep u", "thép u", "thep c", "thép c" };
					string_1 = array.Concat(new string[7] { "double", "hollow", "hss", "pipe", "round", "angle", "tee" }).ToArray();
					string_2 = new string[3] { "M_C-Channel.rfa", "PFC-Parallel Flange Channel.rfa", "M_MC-Miscellaneous Channel.rfa" };
					return;
				}
				break;
			case 7:
				if (text == "L_ANGLE")
				{
					string_0 = new string[8] { "l-angle", "equal angles", "unequal angles", "steel angle", "rsa", "angle", "thep goc", "thép góc" };
					string_1 = array.Concat(new string[8] { "double", "hollow", "hss", "pipe", "round", "channel", "flange", "tee" }).ToArray();
					string_2 = new string[3] { "M_L-Angle.rfa", "RSA-Rectangular Steel Angle.rfa", "M_L Equal Angles.rfa" };
					return;
				}
				break;
			case 8:
				if (text == "BOX_RECT")
				{
					if (!flag)
					{
						string_0 = new string[9] { "rectangular hollow", "rhs", "hss rectangular", "hollow structural section", "hss", "tube", "box", "hop", "hộp" };
						string_1 = array.Concat(new string[9] { "square", "shs", "round", "pipe", "circular", "angle", "channel", "flange", "tee" }).ToArray();
						string_2 = new string[3] { "RHS-Rectangular Hollow Section.rfa", "M_HSS-Hollow Structural Section.rfa", "M_HSS Rectangular.rfa" };
					}
					else
					{
						string_0 = new string[9] { "square hollow", "shs", "hss square", "hollow structural section", "hss", "tube", "box", "hop", "hộp" };
						string_1 = array.Concat(new string[7] { "round", "pipe", "circular", "angle", "channel", "flange", "tee" }).ToArray();
						string_2 = new string[3] { "SHS-Square Hollow Section.rfa", "M_HSS-Hollow Structural Section.rfa", "M_HSS Square.rfa" };
					}
					return;
				}
				break;
			}
		}
		string_0 = new string[0];
		string_1 = array;
		string_2 = new string[0];
	}

	private FamilySymbol ziDl9SlX9Yp(FamilySymbol familySymbol_0, string string_0, out string string_1)
	{
		string_1 = string_0;
		string[] array = new string[3]
		{
			string_0,
			string_0 + " (HT)",
			string_0 + $" (HT {DateTime.Now:HHmmss})"
		};
		foreach (string text in array)
		{
			try
			{
				if (familySymbol_0.Duplicate(text) is FamilySymbol result)
				{
					string_1 = text;
					return result;
				}
			}
			catch (Exception ex)
			{
				Log("Duplicate '" + text + "' that bai: " + ex.Message);
			}
		}
		return null;
	}

	private bool wZtl9WUynQR(FamilySymbol familySymbol_0, SteelProfile steelProfile_0)
	{
		if (familySymbol_0 != null)
		{
			elol9ySZfiQ(steelProfile_0, out var string_, out var string_2, out var _);
			string wV7JbaFTFCC = familySymbol_0.FamilyName ?? string.Empty;
			if (string_2.Any((string b) => wV7JbaFTFCC.IndexOf(b, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				return false;
			}
			if (string_.Length != 0)
			{
				return string_.Any((string k) => wV7JbaFTFCC.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);
			}
			return true;
		}
		return false;
	}

	private FamilySymbol Gjdl98KFKDk(List<FamilySymbol> list_0, SteelProfile steelProfile_0)
	{
		_003C_003Ec__DisplayClass32_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass32_0();
		elol9ySZfiQ(steelProfile_0, out var string_, out CS_0024_003C_003E8__locals4.DJfJb4YHFyL, out var string_2);
		List<FamilySymbol> source = list_0.Where((FamilySymbol s) => !CS_0024_003C_003E8__locals4.nqnJbKn8lcV(s)).ToList();
		if (CS_0024_003C_003E8__locals4.DJfJb4YHFyL.Length != 0)
		{
			List<string> list = (from s in list_0.Where((FamilySymbol s) =>
				{
					string UuVJbkdTaeS = s.FamilyName ?? string.Empty;
					return CS_0024_003C_003E8__locals4.DJfJb4YHFyL.Any((string b) => UuVJbkdTaeS.IndexOf(b, StringComparison.OrdinalIgnoreCase) >= 0);
				})
				select s.FamilyName).Distinct().ToList();
			if (list.Count > 0)
			{
				Log($"Tiet dien '{steelProfile_0.Name}' ({steelProfile_0.Width}x{steelProfile_0.Height}): loai cac Family khong dung dang [{string.Join(", ", list)}]");
			}
		}
		string_2 = string_;
		foreach (string IGBJbFXx5Us in string_2)
		{
			FamilySymbol familySymbol = source.FirstOrDefault((FamilySymbol s) => (s.FamilyName ?? string.Empty).IndexOf(IGBJbFXx5Us, StringComparison.OrdinalIgnoreCase) >= 0);
			if (familySymbol != null)
			{
				Log($"Tiet dien '{steelProfile_0.Name}' ({steelProfile_0.Category}): Family goc '{familySymbol.FamilyName}' (khop tu khoa '{IGBJbFXx5Us}').");
				return familySymbol;
			}
		}
		FamilySymbol familySymbol2 = tlDl95lUQVI(steelProfile_0);
		if (familySymbol2 == null)
		{
			Log($"Tiet dien '{steelProfile_0.Name}' ({steelProfile_0.Category}): KHONG tim duoc Family dung dang tiet dien " + "trong du an lan thu vien. Bo qua de tranh loi \"Can't create sweep\" va bi Revit xoa thanh.");
			return null;
		}
		return familySymbol2;
	}

	private FamilySymbol tlDl95lUQVI(SteelProfile steelProfile_0)
	{
		elol9ySZfiQ(steelProfile_0, out var _, out var string_2, out var string_3);
		if (string_3.Length == 0)
		{
			return null;
		}
		foreach (string item in x8gl9uqT3uM())
		{
			string_2 = string_3;
			foreach (string string_4 in string_2)
			{
				string text;
				try
				{
					text = KGNl9DpeVvb(item, string_4).FirstOrDefault();
				}
				catch
				{
					continue;
				}
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				try
				{
					if (!k7Bl9KKdPCT.LoadFamily(text, out var family) || family == null)
					{
						Log("Nap Family thu vien that bai: " + text);
						continue;
					}
					FamilySymbol familySymbol = (from elementId_0 in family.GetFamilySymbolIds()
						select k7Bl9KKdPCT.GetElement(elementId_0) as FamilySymbol).FirstOrDefault((FamilySymbol s) => s != null);
					if (familySymbol == null)
					{
						continue;
					}
					Log($"Da nap Family thep tu thu vien cho '{steelProfile_0.Name}': {text} -> '{familySymbol.FamilyName} : {familySymbol.Name}'");
					return familySymbol;
				}
				catch (Exception ex)
				{
					Log("Loi nap Family thu vien '" + text + "': " + ex.Message);
				}
			}
		}
		return null;
	}

	private IEnumerable<string> x8gl9uqT3uM()
	{
		List<string> list = new List<string>();
		list.AddRange(EmbeddedFamilyExtractor.P7Kl9FQmupR());
		try
		{
			foreach (KeyValuePair<string, string> libraryPath in k7Bl9KKdPCT.Application.GetLibraryPaths())
			{
				if (!string.IsNullOrEmpty(libraryPath.Value) && Directory.Exists(libraryPath.Value))
				{
					list.Add(libraryPath.Value);
				}
			}
		}
		catch
		{
		}
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Autodesk");
			if (Directory.Exists(path))
			{
				foreach (string item in from d in Directory.GetDirectories(path, "RVT *")
					orderby d descending
					select d)
				{
					string text = Path.Combine(item, "Libraries");
					if (Directory.Exists(text))
					{
						list.Add(text);
					}
				}
			}
		}
		catch
		{
		}
		return list.Distinct();
	}

	private void qxll912Hm39(FamilySymbol familySymbol_0, SteelProfile steelProfile_0)
	{
		_003C_003Ec__DisplayClass35_0 obj = new _003C_003Ec__DisplayClass35_0();
		obj.gvnJbpsGiCr = this;
		obj.baaJbtkfSn6 = familySymbol_0;
		obj.SVBJvVr63Es = new List<string>();
		obj.MkEJvnhK45G = new List<string>();
		obj.bXYJbzawqFc = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		obj.c9QJbYQK1ri("Height", steelProfile_0.Height, new string[6] { "ht", "h", "d", "D", "Depth", "Height" });
		obj.c9QJbYQK1ri("Width", steelProfile_0.Width, new string[5] { "b", "bf", "w", "W", "Width" });
		obj.c9QJbYQK1ri("Thickness", steelProfile_0.WebThickness, new string[5] { "t", "tw", "Wall Nominal Thickness", "Wall Thickness", "Thickness" });
		switch ((steelProfile_0.Category ?? string.Empty).ToUpperInvariant())
		{
		case "LL_DOUBLE_ANGLE":
			obj.c9QJbYQK1ri("Gap", steelProfile_0.Gap, new string[6] { "Gap", "gap", "g", "Separation", "Back to Back Distance", "s" });
			break;
		case "C_CHANNEL":
		case "H_BEAM":
		case "I_BEAM":
			obj.c9QJbYQK1ri("FlangeThickness", steelProfile_0.FlangeThickness, new string[3] { "tf", "Flange Thickness", "flangeThickness" });
			break;
		}
		Log($"Tiet dien '{steelProfile_0.Name}' tren Type '{obj.baaJbtkfSn6.FamilyName} : {obj.baaJbtkfSn6.Name}': da gan [{((obj.SVBJvVr63Es.Count <= 0) ? "KHONG GAN DUOC THAM SO NAO" : string.Join(", ", obj.SVBJvVr63Es))}]" + ((obj.MkEJvnhK45G.Count <= 0) ? string.Empty : ("; khong tim thay tham so cho [" + string.Join(", ", obj.MkEJvnhK45G) + "]")));
		if (obj.SVBJvVr63Es.Count == 0)
		{
			Log($"CANH BAO: Type '{obj.baaJbtkfSn6.Name}' giu nguyen kich thuoc cua Family goc. Tham so co san: {string.Join(", ", from Parameter p in obj.baaJbtkfSn6.Parameters
				where p.StorageType == StorageType.Double && !p.IsReadOnly
				select p.Definition?.Name)}");
		}
	}

	private string nPXl97CvLym(Element element_0, string[] string_0, double double_0)
	{
		foreach (string text in string_0)
		{
			Parameter parameter = element_0.LookupParameter(text);
			if (parameter == null || parameter.IsReadOnly || parameter.StorageType != StorageType.Double)
			{
				continue;
			}
			try
			{
				if (!parameter.Set(double_0))
				{
					continue;
				}
				return text;
			}
			catch
			{
			}
		}
		return null;
	}

	private void Di7l9OXepZh(Element element_0, string string_0, double double_0)
	{
		Parameter parameter = element_0.LookupParameter(string_0);
		if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Double)
		{
			parameter.Set(double_0);
		}
	}

	private void lFYl9qjZU3d(Element element_0, string string_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
		if (parameter != null && !parameter.IsReadOnly)
		{
			parameter.Set(string_0);
		}
	}

	[CompilerGenerated]
	internal static string NIol9gWXFhu(object object_1)
	{
		if (object_1 != null)
		{
			return ((ElementType)object_1).FamilyName + " : " + ((Element)object_1).Name;
		}
		return "NULL";
	}

	[CompilerGenerated]
	private FamilySymbol Iq5l9a7KB9g(ElementId elementId_0)
	{
		return k7Bl9KKdPCT.GetElement(elementId_0) as FamilySymbol;
	}

	internal static bool pdyM9sQvcmFhpv92xqDQ()
	{
		return fL1cOnQvNWHklyDaK7oX == null;
	}
}
