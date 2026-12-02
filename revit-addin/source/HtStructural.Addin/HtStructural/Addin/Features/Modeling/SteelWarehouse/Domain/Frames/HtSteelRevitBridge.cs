#define TRACE
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public sealed class HtSteelRevitBridge : IExternalEventHandler
{
	private readonly ConcurrentQueue<Action<UIApplication>> hJ2MLfFQFaZ = new ConcurrentQueue<Action<UIApplication>>();

	private ExternalEvent? KG2MLIxUF9F;

	private UIApplication? PYLMLyXEx1Y;

	internal static object FqHjBgQWRKysmo3AkLi1;

	public void Initialize(UIApplication uiApp)
	{
		PYLMLyXEx1Y = uiApp;
		if (KG2MLIxUF9F == null)
		{
			try
			{
				KG2MLIxUF9F = ExternalEvent.Create(this);
			}
			catch (Exception ex)
			{
				Trace.WriteLine("[HtSteelRevitBridge] ExternalEvent.Create: " + ex.Message);
			}
		}
	}

	public void a5bML6CfNnS(Action<UIApplication> action_0, Action<string>? onError = null)
	{
		if (action_0 == null)
		{
			return;
		}
		if (PYLMLyXEx1Y != null)
		{
			try
			{
				action_0(PYLMLyXEx1Y);
				return;
			}
			catch (Autodesk.Revit.Exceptions.InvalidOperationException)
			{
			}
			catch (System.Exception obj) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				System.InvalidOperationException obj2 = obj as System.InvalidOperationException;
				return obj2 != null && obj2.Message.IndexOf("API context", StringComparison.OrdinalIgnoreCase) >= 0;
			}).Invoke())
			{
			}
			catch (Exception ex2)
			{
				onError?.Invoke(ex2.Message);
				return;
			}
		}
		if (KG2MLIxUF9F == null)
		{
			onError?.Invoke("Chưa kết nối phiên Revit hiện hành.");
			return;
		}
		hJ2MLfFQFaZ.Enqueue((UIApplication app) =>
		{
			try
			{
				action_0(app);
			}
			catch (Exception ex3)
			{
				onError?.Invoke(ex3.Message);
			}
		});
		KG2MLIxUF9F.Raise();
	}

	public void Execute(UIApplication uiapplication_1)
	{
		PYLMLyXEx1Y = uiapplication_1;
		Action<UIApplication> result;
		while (hJ2MLfFQFaZ.TryDequeue(out result))
		{
			try
			{
				result(uiapplication_1);
			}
			catch (Exception ex)
			{
				Trace.WriteLine("[HtSteelRevitBridge] Execute error: " + ex);
			}
		}
	}

	public string GetName()
	{
		return "HtSteelRevitBridge";
	}

	internal static string fCRMLrJeMbO(Document document_0, HtSteelModel htSteelModel_0, bool bool_0)
	{
		if (document_0 != null)
		{
			if (htSteelModel_0 == null)
			{
				throw new System.ArgumentNullException("model");
			}
			Stopwatch stopwatch = Stopwatch.StartNew();
			int num = 0;
			DirectShapeSyncResult directShapeSyncResult2;
			int storedBytes;
			using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "HT Steel - Đồng bộ mô hình 3D"))
			{
				transactionGroup.Start();
				using (Transaction transaction = new Transaction(document_0, "HT Steel - Tham số dự án"))
				{
					transaction.Start();
					HtSteelFailuresPreprocessor.WCAMHEVbJsJ(transaction);
					HtSteelDirectShapeSync.xvfMHWZ9yxm(document_0);
					transaction.Commit();
				}
				HtSteelDirectShapeSync htSteelDirectShapeSync2 = new HtSteelDirectShapeSync(document_0);
				using (Transaction transaction2 = new Transaction(document_0, "HT Steel - Đồng bộ DirectShape"))
				{
					transaction2.Start();
					HtSteelFailuresPreprocessor.WCAMHEVbJsJ(transaction2);
					directShapeSyncResult2 = htSteelDirectShapeSync2.DEgMHuYcXJp(htSteelModel_0, bool_0: true);
					transaction2.Commit();
				}
				using (Transaction transaction3 = new Transaction(document_0, "HT Steel - Lưu DataStorage"))
				{
					transaction3.Start();
					HtSteelFailuresPreprocessor.WCAMHEVbJsJ(transaction3);
					HtSteelModelStore.Save(document_0, htSteelModel_0, out storedBytes);
					transaction3.Commit();
				}
				if (bool_0)
				{
					using Transaction transaction4 = new Transaction(document_0, "HT Steel - Bảng thống kê");
					transaction4.Start();
					HtSteelFailuresPreprocessor.WCAMHEVbJsJ(transaction4);
					num = bsrML2ccD9S(document_0, htSteelModel_0.ProjectId);
					transaction4.Commit();
				}
				transactionGroup.Assimilate();
			}
			stopwatch.Stop();
			return string.Format(CultureInfo.InvariantCulture, "Đã đồng bộ Revit: tạo {0}, cập nhật {1}, giữ nguyên {2}, xoá {3} DirectShape · lưu {4:0.1} KB · Schedule {5} dòng ({6} ms)", directShapeSyncResult2.Created, directShapeSyncResult2.Updated, directShapeSyncResult2.Unchanged, directShapeSyncResult2.Deleted, (double)storedBytes / 1024.0, num, stopwatch.ElapsedMilliseconds);
		}
		throw new System.ArgumentNullException("document");
	}

	internal static string DZBMLXPSBQ0(Document document_0, string string_0)
	{
		if (document_0 != null)
		{
			int num;
			int num2;
			using (Transaction transaction = new Transaction(document_0, "HT Steel - Xoá DirectShape"))
			{
				transaction.Start();
				HtSteelFailuresPreprocessor.WCAMHEVbJsJ(transaction);
				num = new HtSteelDirectShapeSync(document_0).DeleteAll(string_0);
				num2 = HtSteelModelStore.Delete(document_0, string_0);
				transaction.Commit();
			}
			return string.Format(CultureInfo.InvariantCulture, "Đã xoá {0} DirectShape và {1} DataStorage của dự án khỏi Revit.", num, num2);
		}
		throw new System.ArgumentNullException("document");
	}

	internal static string rJpML0tg4ZR(Document document_0, IReadOnlyList<ShopDrawingSheet> ireadOnlyList_0, bool bool_0)
	{
		Stopwatch stopwatch;
		object obj;
		if (document_0 != null)
		{
			if (ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
			{
				return "Chưa có trang bản vẽ để xuất.";
			}
			stopwatch = Stopwatch.StartNew();
			FamilySymbol? familySymbol = new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_TitleBlocks).Cast<FamilySymbol>()
				.FirstOrDefault();
			if (familySymbol != null)
			{
				obj = familySymbol.Id;
				if (obj != null)
				{
					goto IL_0065;
				}
			}
			else
			{
				obj = null;
			}
			obj = ElementId.InvalidElementId;
			goto IL_0065;
		}
		throw new System.ArgumentNullException("document");
		IL_0065:
		ElementId elementId = (ElementId)obj;
		int num = 0;
		int num2 = 0;
		using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "HT Steel - Xuất bộ bản vẽ nhà xưởng"))
		{
			transactionGroup.Start();
			foreach (ShopDrawingSheet ENcJqi5Yigi in ireadOnlyList_0)
			{
				RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(document_0, ENcJqi5Yigi.Page.FrameScale);
				revitDraftingRenderer.T4ysjDrZVID();
				if (!bool_0 || !(elementId != ElementId.InvalidElementId))
				{
					revitDraftingRenderer.PPnsjbRwxnk(ENcJqi5Yigi.Page.Scene, ENcJqi5Yigi.ViewName);
					num++;
					continue;
				}
				ViewSheet viewSheet_ = new FilteredElementCollector(document_0).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().FirstOrDefault((ViewSheet s) => string.Equals(s.SheetNumber, ENcJqi5Yigi.SheetNumber, StringComparison.OrdinalIgnoreCase));
				DraftingSheetResult draftingSheetResult2 = revitDraftingRenderer.vJ4sjvsTXyd(ENcJqi5Yigi.Page.Scene, ENcJqi5Yigi.ViewName, elementId, viewSheet_, (ViewSheet newSheet) =>
				{
					try
					{
						newSheet.SheetNumber = ENcJqi5Yigi.SheetNumber;
					}
					catch
					{
					}
					try
					{
						newSheet.Name = ENcJqi5Yigi.SheetTitle;
					}
					catch
					{
					}
				});
				num++;
				if (draftingSheetResult2.Sheet != null)
				{
					num2++;
				}
			}
			transactionGroup.Assimilate();
		}
		stopwatch.Stop();
		return string.Format(CultureInfo.InvariantCulture, "Đã xuất {0} Drafting View và {1} Sheet ({2}) vào Revit ({3} ms)", num, num2, string.Join(", ", ireadOnlyList_0.Select((ShopDrawingSheet s) => s.SheetNumber)), stopwatch.ElapsedMilliseconds);
	}

	private static int bsrML2ccD9S(Document document_0, string string_0)
	{
		ViewSchedule viewSchedule = new FilteredElementCollector(document_0).OfClass(typeof(ViewSchedule)).Cast<ViewSchedule>().FirstOrDefault((ViewSchedule item) => string.Equals(item.Name, "HT Steel - Thống kê kết cấu thép", StringComparison.OrdinalIgnoreCase));
		if (viewSchedule == null)
		{
			viewSchedule = ViewSchedule.CreateSchedule(document_0, new ElementId(BuiltInCategory.OST_StructuralFraming));
			viewSchedule.Name = "HT Steel - Thống kê kết cấu thép";
			ScheduleDefinition definition = viewSchedule.Definition;
			IList<SchedulableField> schedulableFields = definition.GetSchedulableFields();
			string[] array = new string[6] { "HT_STEEL_Mark", "HT_STEEL_Role", "HT_STEEL_Profile", "HT_STEEL_Material", "HT_STEEL_LengthMm", "HT_STEEL_WeightKg" };
			foreach (string O3cJq9SE2WK in array)
			{
				SchedulableField schedulableField = schedulableFields.FirstOrDefault((SchedulableField item) => item.GetName(document_0) == O3cJq9SE2WK);
				if (schedulableField != null)
				{
					definition.AddField(schedulableField);
				}
			}
			definition.IsItemized = true;
			SchedulableField schedulableField2 = schedulableFields.FirstOrDefault((SchedulableField item) => item.GetName(document_0) == "HT_STEEL_ProjectId");
			if (schedulableField2 != null)
			{
				ScheduleField scheduleField = definition.AddField(schedulableField2);
				scheduleField.IsHidden = true;
				definition.AddFilter(new ScheduleFilter(scheduleField.FieldId, ScheduleFilterType.Equal, string_0));
			}
		}
		document_0.Regenerate();
		TableSectionData sectionData = viewSchedule.GetTableData().GetSectionData(SectionType.Body);
		return Math.Max(0, sectionData.NumberOfRows - (viewSchedule.Definition.ShowHeaders ? 1 : 0));
	}

	internal static bool gwgh7DQWJccUgGUE8SmD()
	{
		return FqHjBgQWRKysmo3AkLi1 == null;
	}
}
