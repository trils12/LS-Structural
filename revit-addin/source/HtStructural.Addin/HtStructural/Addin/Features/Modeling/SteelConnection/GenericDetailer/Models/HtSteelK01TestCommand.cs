using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.ReadOnly)]
public sealed class HtSteelK01TestCommand : IExternalCommand
{
	private static object ljYo8TQSotrrg1jp5ZAM;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		StringBuilder jxZJu23eP0Z = new StringBuilder();
		int GLqJuXxTV7E = 0;
		int J3bJu0SNQK5 = 0;
		try
		{
			HtWarehouseParameters htWarehouseParameters = new HtWarehouseParameters();
			HtSteelModel model = WarehouseSteelModelGenerator.VOnMwER8jla("TEST", "Edit test", htWarehouseParameters);
			int count = model.Parts.Count;
			RW3MHe5WuRP("Sinh K01", count > 0, count + " part");
			HtPart column = model.Parts.First((HtPart p) => p.Kind == HtPartKind.Column && p.Role == "Column");
			bool bool_ = column.Section != null && column.Section.DepthStart < column.Section.DepthEnd && column.Anchor == HtSectionAnchor.BottomCenter;
			HtISection? section = column.Section;
			object obj;
			if (section == null)
			{
				obj = null;
			}
			else
			{
				obj = section.Name;
				if (obj != null)
				{
					goto IL_00dc;
				}
			}
			obj = "-";
			goto IL_00dc;
			IL_00dc:
			RW3MHe5WuRP("Cột PEB chân nhỏ đỉnh to", bool_, (string)obj);
			RW3MHe5WuRP("Kèo PEB chia đoạn K1+K2 & Cột đầu hồi CDH", model.Parts.Any((HtPart p) => p.Mark == "K1-L") && model.Parts.Any((HtPart p) => p.Mark == "K2-L") && model.Parts.Any((HtPart p) => p.Role == "GableColumn") && model.Parts.Any((HtPart p) => p.Role == "TieStrut"));
			double x = column.Start.X;
			PartEditOperations.Move(model, new string[1] { column.Id }, 1000.0, 0.0, 0.0);
			RW3MHe5WuRP("Move +1000 X", !(Math.Abs(column.Start.X - (x + 1000.0)) >= 1E-06) && column.SourceId.Length == 0 && model.DetachedPartIds.Contains(column.Id));
			PartEditOperations.GwtMhMUTpkr(model, new string[1] { column.Id }, new PartEditRequest
			{
				DepthStart = 900.0,
				FlangeWidth = 320.0
			});
			bool bool_2 = column.Section != null && !(Math.Abs(column.Section.DepthStart - 900.0) >= 1E-06) && Math.Abs(column.Section.TopFlangeWidthEnd - 320.0) < 1E-06;
			HtISection? section2 = column.Section;
			object obj2;
			if (section2 != null)
			{
				obj2 = section2.Name;
				if (obj2 != null)
				{
					goto IL_02ce;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "-";
			goto IL_02ce;
			IL_02ce:
			RW3MHe5WuRP("Sửa tiết diện", bool_2, (string)obj2);
			HtPart htPart = model.Parts.First((HtPart p) => p.Role == "Rafter");
			List<string> XWbJu1gY5HU = PartEditOperations.Copy(model, new string[1] { htPart.Id }, 0.0, 8500.0, 0.0, 2);
			HtPart htPart2 = model.Parts.First((HtPart p) => p.Id == XWbJu1gY5HU[1]);
			RW3MHe5WuRP("Copy x2", XWbJu1gY5HU.Count == 2 && model.Parts.Count == count + 2 && Math.Abs(htPart2.Start.Y - (htPart.Start.Y + 17000.0)) < 1E-06);
			RW3MHe5WuRP("Copy có section riêng", htPart2.Section != htPart.Section);
			HtPart htPart3 = model.Parts.First((HtPart p) => p.Role == "Purlin");
			string E9pJu7qarfp = htPart3.Id;
			PartEditOperations.Delete(model, new string[1] { E9pJu7qarfp });
			RW3MHe5WuRP("Delete", model.Parts.Count == count + 1 && model.Parts.All((HtPart p) => p.Id != E9pJu7qarfp) && model.Assemblies.All((HtAssembly a) => a.MainPartId != E9pJu7qarfp));
			WarehouseSteelModelGenerator.Apply(model, "GEN-WAREHOUSE-1", htWarehouseParameters);
			HtPart htPart4 = model.Parts.Single((HtPart p) => p.Id == column.Id);
			RW3MHe5WuRP("Sinh lại giữ cột đã sửa", !(Math.Abs(htPart4.Start.X - (x + 1000.0)) >= 1E-06) && Math.Abs(htPart4.Section.DepthStart - 900.0) < 1E-06);
			RW3MHe5WuRP("Sinh lại không hồi sinh part đã xoá", model.Parts.All((HtPart p) => p.Id != E9pJu7qarfp));
			RW3MHe5WuRP("Sinh lại giữ bản sao", XWbJu1gY5HU.All((string id) => model.Parts.Any((HtPart p) => p.Id == id)));
			RW3MHe5WuRP("Không trùng Id", model.Parts.Select((HtPart p) => p.Id).Distinct().Count() == model.Parts.Count, model.Parts.Count + " part");
			RW3MHe5WuRP("Validate", model.Validate().Count == 0, string.Join("; ", model.Validate().Take(3)));
			SteelModelUndoStack steelModelUndoStack = new SteelModelUndoStack();
			int count2 = model.Parts.Count;
			steelModelUndoStack.ldvMhkZjyqZ("xoá cột", model);
			PartEditOperations.Delete(model, new string[1] { column.Id });
			HtSteelModel htSteelModel = steelModelUndoStack.Undo(model, out var label);
			RW3MHe5WuRP("Undo", htSteelModel != null && htSteelModel.Parts.Count == count2);
			HtSteelModel htSteelModel2 = steelModelUndoStack.Redo(htSteelModel, out label);
			RW3MHe5WuRP("Redo", htSteelModel2 != null && htSteelModel2.Parts.Count == count2 - 1);
			HtSteelModel htSteelModel3 = HtSteelModel.FromJson(model.ToJson());
			RW3MHe5WuRP("JSON round-trip", htSteelModel3.ContentSignature() == model.ContentSignature() && htSteelModel3.DetachedPartIds.Count == model.DetachedPartIds.Count);
			int num = 0;
			foreach (HtPart part in model.Parts)
			{
				HtPartSolidBuilder.RUOMwCVryiR(part);
				num++;
			}
			RW3MHe5WuRP("Kernel dựng lại", num == model.Parts.Count);
			bool bool_3 = false;
			try
			{
				PartEditOperations.GwtMhMUTpkr(model, new string[1] { htPart.Id }, new PartEditRequest
				{
					FlangeThickness = 600.0
				});
			}
			catch (InvalidOperationException)
			{
				bool_3 = true;
			}
			RW3MHe5WuRP("Chặn tf ≥ H", bool_3);
			HtPart htPart5 = model.Parts.First((HtPart p) => p.Kind == HtPartKind.Column);
			double lengthMm = htPart5.LengthMm;
			PartEditOperations.Extend(model, new string[1] { htPart5.Id }, 200.0, 300.0);
			RW3MHe5WuRP("Extend +200/+300", Math.Abs(htPart5.LengthMm - (lengthMm + 500.0)) < 0.001, htPart5.LengthMm.ToString("0", CultureInfo.InvariantCulture) + " mm");
			PartEditOperations.uTSMhL3YQtX(model, new string[1] { htPart5.Id }, new HtPoint3(htPart5.End.X, htPart5.End.Y, htPart5.End.Z + 400.0));
			RW3MHe5WuRP("ExtendToPoint +400", Math.Abs(htPart5.LengthMm - (lengthMm + 900.0)) < 0.001);
			HtPart htPart6 = model.Parts.First((HtPart p) => p.Id == XWbJu1gY5HU[0]);
			htPart6.Section.DepthStart = 800.0;
			htPart6.Section.DepthEnd = 500.0;
			double lengthMm2 = htPart6.LengthMm;
			List<string> sBuJuOl1udP = PartEditOperations.SgVMhCDeVpl(model, new string[1] { htPart6.Id }, 0.5);
			HtPart htPart7 = model.Parts.Single((HtPart p) => p.Id == sBuJuOl1udP[0]);
			RW3MHe5WuRP("SplitAtRatio 0.5 chia 2 đoạn", Math.Abs(htPart6.LengthMm + htPart7.LengthMm - lengthMm2) < 0.001);
			RW3MHe5WuRP("SplitAtRatio nội suy H=650", !(Math.Abs(htPart6.Section.DepthEnd - 650.0) >= 0.001) && Math.Abs(htPart7.Section.DepthStart - 650.0) < 0.001 && Math.Abs(htPart7.Section.DepthEnd - 500.0) < 0.001);
			HtPoint3 splitPoint = new HtPoint3((htPart7.Start.X + htPart7.End.X) * 0.5, (htPart7.Start.Y + htPart7.End.Y) * 0.5, (htPart7.Start.Z + htPart7.End.Z) * 0.5);
			List<string> list = PartEditOperations.SplitAtPoint(model, new string[1] { htPart7.Id }, splitPoint);
			RW3MHe5WuRP("SplitAtPoint", list.Count == 1 && model.Validate().Count == 0);
			int num2 = SteelModelConnectionGenerator.cvjMQM5n5E7(model);
			RW3MHe5WuRP("GeneratePortalConnections > 0", num2 >= 40, num2 + " parts");
			int num3 = 0;
			foreach (HtPart item in model.Parts.Where((HtPart htPart12) => htPart12.Kind == HtPartKind.Plate || htPart12.Kind == HtPartKind.BoltGroup || htPart12.Kind == HtPartKind.Weld))
			{
				if (HtPartSolidBuilder.RUOMwCVryiR(item).Faces.Count >= 6)
				{
					num3++;
				}
			}
			RW3MHe5WuRP("Solid Plate & BoltGroup", num3 == num2);
			HtSteelModel htSteelModel4 = new HtSteelModel
			{
				Name = "ManualTest"
			};
			PartEditOperations.ucqMhc2K9l6(htSteelModel4, "0 2*15750", "A B C", "0 2*8500", "1 2 3", "0 8000 9575", "MB Chan cot|MB Vai cot|MB Dinh mai", bool_0: true);
			HtISection htISection_ = PartEditOperations.BroMh78v835("CT-I-(400-750)x250x8x14", "Q355", 400.0, 750.0, 250.0, 8.0, 14.0);
			HtISection htISection_2 = PartEditOperations.BroMh78v835("K1-I-(750-450)x250x8x12", "Q355", 750.0, 450.0, 250.0, 8.0, 12.0);
			string text = PartEditOperations.ECDMhvB5PJQ(htSteelModel4, 0.0, 0.0, 0.0, 8000.0, htISection_, "Column", "C");
			string text2 = PartEditOperations.ECDMhvB5PJQ(htSteelModel4, 31500.0, 0.0, 0.0, 8000.0, htISection_, "Column", "C");
			HtPart htPart8 = htSteelModel4.FindPart(text);
			HtPart htPart9 = htSteelModel4.FindPart(text2);
			RW3MHe5WuRP("Auto-orient Cột trái -90° & Cột phải +90° (BottomCenter)", !(Math.Abs(htPart8.RotationDegrees - -90.0) >= 0.001) && Math.Abs(htPart9.RotationDegrees - 90.0) < 0.001 && htPart8.Anchor == HtSectionAnchor.BottomCenter && htPart9.Anchor == HtSectionAnchor.BottomCenter);
			List<string> list2 = PartEditOperations.p3NMhGccvQ2(htSteelModel4, new HtPoint3(0.0, 0.0, 8000.0), new HtPoint3(31500.0, 0.0, 8000.0), 10.0, bool_0: true, htISection_2, "K", "Tapered3", 2, 0.28, 600.0, htPart8, htPart9);
			HtPart htPart10 = htSteelModel4.FindPart(list2[0]);
			HtPart htPart11 = htSteelModel4.FindPart(list2[1]);
			RW3MHe5WuRP("Kèo mái căn Mép trên chuẩn mặt trong cột (+8000 -> +9575)", list2.Count == 4 && htPart10.Anchor == HtSectionAnchor.TopCenter && Math.Abs(htPart10.Start.X - 750.0) < 0.001 && Math.Abs(htPart10.Start.Z - 8000.0) < 0.001 && Math.Abs(htPart11.End.Z - 9575.0) < 1.0);
			PartEditOperations.GwtMhMUTpkr(htSteelModel4, new string[2] { text, text2 }, new PartEditRequest
			{
				RotationDegrees = 0.0
			});
			RW3MHe5WuRP("Quét chọn nhiều cột đổi góc xoay hàng loạt -> 0°", !(Math.Abs(htPart8.RotationDegrees) >= 0.001) && Math.Abs(htPart9.RotationDegrees) < 0.001);
			int num4 = SteelModelConnectionGenerator.DycM6CWynwX(htSteelModel4, "PEB_EAVE_MOMENT", text, list2[0], "VerticalInner", null);
			RW3MHe5WuRP("Chặn tạo liên kết nách khung khi Cột xoay sai phương yếu", num4 == 0);
			PartEditOperations.huUMhbKMxY9(htSteelModel4, new string[2] { text, text2 });
			int num5 = SteelModelConnectionGenerator.DycM6CWynwX(htSteelModel4, "PEB_EAVE_MOMENT", text, list2[0], "VerticalInner", null);
			RW3MHe5WuRP("Cho phép tạo liên kết nách sau khi Chuẩn phương Cột", num5 > 0);
			List<ShopDrawingSheet> list3 = SteelLayoutDrawingGenerator.viUMUCWYkua(model);
			RW3MHe5WuRP("BuildAllSheets 3 tờ A3", list3.Count == 3 && list3.All((ShopDrawingSheet s) => s.Page.Scene.Lines.Count > 10 && s.Page.Scene.Texts.Count > 5));
		}
		catch (Exception ex2)
		{
			J3bJu0SNQK5++;
			jxZJu23eP0Z.AppendLine("LỖI: " + ex2);
		}
		string text3 = string.Format(CultureInfo.InvariantCulture, "HT Steel edit self-test: {0} PASS, {1} FAIL", GLqJuXxTV7E, J3bJu0SNQK5);
		jxZJu23eP0Z.Insert(0, text3 + Environment.NewLine);
		try
		{
			File.WriteAllText(Path.Combine(Path.GetTempPath(), "HtSteelEditTest.log"), jxZJu23eP0Z.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch (IOException)
		{
		}
		string_0 = text3;
		if (J3bJu0SNQK5 == 0)
		{
			return Result.Succeeded;
		}
		return Result.Failed;
		void RW3MHe5WuRP(string text4, bool flag, string text5 = "")
		{
			if (flag)
			{
				GLqJuXxTV7E++;
			}
			else
			{
				J3bJu0SNQK5++;
			}
			jxZJu23eP0Z.AppendLine((flag ? "PASS " : "FAIL ") + text4 + ((text5.Length <= 0) ? string.Empty : (" · " + text5)));
		}
	}

	internal static bool QiZGZtQSkfFn8efRblY0()
	{
		return ljYo8TQSotrrg1jp5ZAM == null;
	}
}
