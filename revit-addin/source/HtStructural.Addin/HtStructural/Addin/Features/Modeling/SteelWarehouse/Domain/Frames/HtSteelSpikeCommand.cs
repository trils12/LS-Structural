#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public sealed class HtSteelSpikeCommand : IExternalCommand
{
	internal static object rW4dpkQS8TQUMwfSyVWL;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		return kypMsFRaWQI(externalCommandData_0, ref string_0, bool_0: true);
	}

	internal static Result kypMsFRaWQI(ExternalCommandData externalCommandData_0, ref string string_0, bool bool_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		Document document = externalCommandData_0.Application.ActiveUIDocument.Document;
		if (document.IsFamilyDocument)
		{
			string_0 = "Hãy chạy spike trong file dự án, không phải file family.";
			if (bool_0)
			{
				TaskDialog.Show("HT Steel", string_0);
			}
			return Result.Cancelled;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("HT Steel spike - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
		stringBuilder.AppendLine("Revit " + externalCommandData_0.Application.Application.VersionNumber + " · " + document.Title);
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			Stopwatch stopwatch2 = Stopwatch.StartNew();
			HtWarehouseParameters htWarehouseParameters_ = new HtWarehouseParameters();
			HtSteelModel htSteelModel = WarehouseSteelModelGenerator.VOnMwER8jla("HTSTEEL-SPIKE", "Spike K01", htWarehouseParameters_);
			IReadOnlyList<string> readOnlyList = htSteelModel.Validate();
			stringBuilder.AppendLine("Generator: " + WarehouseSteelModelGenerator.kmJMwzF04ZJ(htWarehouseParameters_));
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  {0} part, {1} assembly, {2} ms, validate: {3}", htSteelModel.Parts.Count, htSteelModel.Assemblies.Count, stopwatch2.ElapsedMilliseconds, (readOnlyList.Count == 0) ? "OK" : (readOnlyList.Count + " lỗi")));
			foreach (string item in readOnlyList.Take(10))
			{
				stringBuilder.AppendLine("  ! " + item);
			}
			stopwatch2.Restart();
			int num = 0;
			foreach (HtPart part in htSteelModel.Parts)
			{
				num += HtPartSolidBuilder.RUOMwCVryiR(part).Faces.Count;
			}
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Kernel: {0} solid, {1} mặt, {2} ms", htSteelModel.Parts.Count, num, stopwatch2.ElapsedMilliseconds));
			DirectShapeSyncResult directShapeSyncResult2;
			DirectShapeSyncResult directShapeSyncResult3;
			int num2;
			using (TransactionGroup transactionGroup = new TransactionGroup(document, "HT Steel - Spike"))
			{
				transactionGroup.Start();
				stopwatch2.Restart();
				using (Transaction transaction = new Transaction(document, "HT Steel - Tham số"))
				{
					transaction.Start();
					HtSteelFailuresPreprocessor.WCAMHEVbJsJ(transaction);
					HtSteelDirectShapeSync.xvfMHWZ9yxm(document);
					transaction.Commit();
				}
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Shared parameter: {0} ms", stopwatch2.ElapsedMilliseconds));
				HtSteelDirectShapeSync htSteelDirectShapeSync2 = new HtSteelDirectShapeSync(document);
				stopwatch2.Restart();
				using (Transaction transaction2 = new Transaction(document, "HT Steel - DirectShape"))
				{
					transaction2.Start();
					HtSteelFailuresPreprocessor.WCAMHEVbJsJ(transaction2);
					directShapeSyncResult2 = htSteelDirectShapeSync2.DEgMHuYcXJp(htSteelModel, bool_0: true);
					transaction2.Commit();
				}
				stringBuilder.AppendLine(JCKMsYLYpOC("Đồng bộ lần 1", directShapeSyncResult2, stopwatch2.ElapsedMilliseconds));
				stopwatch2.Restart();
				using (Transaction transaction3 = new Transaction(document, "HT Steel - DirectShape (lần 2)"))
				{
					transaction3.Start();
					HtSteelFailuresPreprocessor.WCAMHEVbJsJ(transaction3);
					directShapeSyncResult3 = htSteelDirectShapeSync2.DEgMHuYcXJp(htSteelModel, bool_0: true);
					transaction3.Commit();
				}
				stringBuilder.AppendLine(JCKMsYLYpOC("Đồng bộ lần 2 (idempotent)", directShapeSyncResult3, stopwatch2.ElapsedMilliseconds));
				stopwatch2.Restart();
				int storedBytes;
				using (Transaction transaction4 = new Transaction(document, "HT Steel - Lưu mô hình"))
				{
					transaction4.Start();
					HtSteelFailuresPreprocessor.WCAMHEVbJsJ(transaction4);
					HtSteelModelStore.Save(document, htSteelModel, out storedBytes);
					transaction4.Commit();
				}
				HtSteelModel htSteelModel2 = HtSteelModelStore.Load(document, "HTSTEEL-SPIKE");
				bool flag = htSteelModel2 != null && htSteelModel2.ContentSignature() == htSteelModel.ContentSignature();
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "DataStorage: {0:0.0} KB (gzip+base64), đọc lại {1} part, chữ ký {2}, {3} ms", (double)storedBytes / 1024.0, htSteelModel2?.Parts.Count ?? 0, flag ? "KHỚP" : "LỆCH", stopwatch2.ElapsedMilliseconds));
				stopwatch2.Restart();
				using (Transaction transaction5 = new Transaction(document, "HT Steel - Schedule"))
				{
					transaction5.Start();
					HtSteelFailuresPreprocessor.WCAMHEVbJsJ(transaction5);
					num2 = jYyMsdLZSQp(document, stringBuilder);
					transaction5.Commit();
				}
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Schedule '{0}': {1} dòng dữ liệu, {2} ms", "HT Steel - Spike BOM (Framing)", num2, stopwatch2.ElapsedMilliseconds));
				transactionGroup.Assimilate();
			}
			List<ElementId> list = new HtSteelDirectShapeSync(document).IQiMH5Ff87q("HTSTEEL-SPIKE").Values.Select((DirectShape item) => item.Id).ToList();
			externalCommandData_0.Application.ActiveUIDocument.Selection.SetElementIds(list);
			stringBuilder.AppendLine("Đã chọn " + list.Count + " DirectShape trong view hiện hành.");
			int num3 = Enumerable.Count(htSteelModel.Parts, (HtPart p) => p.Kind == HtPartKind.Beam);
			bool flag2 = directShapeSyncResult3.Created == 0 && directShapeSyncResult3.Updated == 0 && directShapeSyncResult3.Deleted == 0;
			bool flag3 = directShapeSyncResult2.MeshCount == 0 && directShapeSyncResult2.Errors.Count == 0;
			bool flag4 = num2 >= num3;
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("KẾT LUẬN");
			stringBuilder.AppendLine("  Solid kín (không mesh): " + (flag3 ? "ĐẠT" : "CHƯA ĐẠT"));
			stringBuilder.AppendLine("  Idempotent: " + ((!flag2) ? "CHƯA ĐẠT" : "ĐẠT"));
			stringBuilder.AppendLine("  DirectShape lên schedule (" + num2 + "/" + num3 + " framing): " + (flag4 ? "ĐẠT" : "CHƯA ĐẠT"));
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  Tổng thời gian: {0} ms", stopwatch.ElapsedMilliseconds));
			stringBuilder.AppendLine("  Kiểm tra tay: mặt cắt qua cột/kèo, Visibility filter theo HT_STEEL_Role, Export IFC.");
			string footerText = GfEMspw6V45(stringBuilder.ToString());
			TaskDialog taskDialog = new TaskDialog("HT Steel - Spike GĐ 0")
			{
				MainInstruction = ((!(flag3 & flag2 & flag4)) ? "Spike có mục chưa đạt" : "Spike đạt các kiểm tra tự động"),
				MainContent = stringBuilder.ToString(),
				FooterText = footerText
			};
			if (bool_0)
			{
				taskDialog.Show();
			}
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			stringBuilder.AppendLine("LỖI: " + ex);
			GfEMspw6V45(stringBuilder.ToString());
			Trace.WriteLine("[HtSteel] Spike error: " + ex);
			string_0 = ex.Message;
			if (bool_0)
			{
				TaskDialog.Show("HT Steel", "Spike lỗi: " + ex.Message);
			}
			return Result.Failed;
		}
	}

	private static string JCKMsYLYpOC(object object_1, DirectShapeSyncResult directShapeSyncResult_0, long long_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}: tạo {1}, sửa {2}, giữ {3}, xoá {4} · solid {5}, mesh {6} · kernel {7} ms, Revit {8} ms, tổng {9} ms", object_1, directShapeSyncResult_0.Created, directShapeSyncResult_0.Updated, directShapeSyncResult_0.Unchanged, directShapeSyncResult_0.Deleted, directShapeSyncResult_0.SolidCount, directShapeSyncResult_0.MeshCount, directShapeSyncResult_0.KernelMs, directShapeSyncResult_0.RevitMs, long_0);
		foreach (string item in directShapeSyncResult_0.Errors.Take(10))
		{
			stringBuilder.AppendLine().Append("  ! ").Append(item);
		}
		return stringBuilder.ToString();
	}

	internal static int jYyMsdLZSQp(Document document_0, StringBuilder stringBuilder_0)
	{
		ViewSchedule viewSchedule = new FilteredElementCollector(document_0).OfClass(typeof(ViewSchedule)).Cast<ViewSchedule>().FirstOrDefault((ViewSchedule item) => item.Name == "HT Steel - Spike BOM (Framing)");
		if (viewSchedule == null)
		{
			viewSchedule = ViewSchedule.CreateSchedule(document_0, new ElementId(BuiltInCategory.OST_StructuralFraming));
			viewSchedule.Name = "HT Steel - Spike BOM (Framing)";
			ScheduleDefinition definition = viewSchedule.Definition;
			IList<SchedulableField> schedulableFields = definition.GetSchedulableFields();
			string[] array = new string[5] { "HT_STEEL_PartId", "HT_STEEL_Role", "HT_STEEL_Profile", "HT_STEEL_LengthMm", "HT_STEEL_WeightKg" };
			foreach (string HVmJu61fd3F in array)
			{
				SchedulableField schedulableField = schedulableFields.FirstOrDefault((SchedulableField item) => item.GetName(document_0) == HVmJu61fd3F);
				if (!(schedulableField == null))
				{
					definition.AddField(schedulableField);
				}
				else
				{
					stringBuilder_0.AppendLine("  ! Schedule không có field " + HVmJu61fd3F);
				}
			}
			definition.IsItemized = true;
			SchedulableField schedulableField2 = schedulableFields.FirstOrDefault((SchedulableField item) => item.GetName(document_0) == "HT_STEEL_ProjectId");
			if (schedulableField2 != null)
			{
				ScheduleField scheduleField = definition.AddField(schedulableField2);
				scheduleField.IsHidden = true;
				definition.AddFilter(new ScheduleFilter(scheduleField.FieldId, ScheduleFilterType.Equal, "HTSTEEL-SPIKE"));
			}
		}
		document_0.Regenerate();
		TableSectionData sectionData = viewSchedule.GetTableData().GetSectionData(SectionType.Body);
		return Math.Max(0, sectionData.NumberOfRows - (viewSchedule.Definition.ShowHeaders ? 1 : 0));
	}

	private static string GfEMspw6V45(string string_0)
	{
		string text = Path.Combine(Path.GetTempPath(), "HtSteelSpike.log");
		try
		{
			File.WriteAllText(text, string_0, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		return text;
	}

	internal static bool HN53hBQS5PXDqXwMsE9g()
	{
		return rW4dpkQS8TQUMwfSyVWL == null;
	}
}
