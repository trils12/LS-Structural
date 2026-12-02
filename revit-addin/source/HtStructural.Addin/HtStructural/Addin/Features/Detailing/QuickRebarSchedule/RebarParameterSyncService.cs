using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Detailing.QuickRebarSchedule;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class RebarParameterSyncService
{
	private UIApplication HWGC3soMqr8;

	private QuickRebarScheduleViewModel aNSC3HVBKa6;

	private Document mRlC3UbDKng;

	private static object SBF8X2wENe6jHm2Q8eVe;

	public RebarParameterSyncService(UIApplication uiapplication_1, QuickRebarScheduleViewModel quickRebarScheduleViewModel_1)
	{
		HWGC3soMqr8 = uiapplication_1;
		aNSC3HVBKa6 = quickRebarScheduleViewModel_1;
		mRlC3UbDKng = uiapplication_1.ActiveUIDocument.Document;
	}

	public void qnUCTdsT7yj(bool bool_0 = true)
	{
		try
		{
			List<Element> list = RebarScheduleParameterCalculator.ghaCT2BjJRu(mRlC3UbDKng);
			if (list.Any())
			{
				using (TransactionGroup transactionGroup = new TransactionGroup(mRlC3UbDKng, "Cập Nhật Thông Số Thép"))
				{
					transactionGroup.Start();
					using (Transaction transaction = new Transaction(mRlC3UbDKng, "Đồng bộ Parameter Thép"))
					{
						transaction.Start();
						PvPCTtY4MrI(mRlC3UbDKng, aNSC3HVBKa6);
						transaction.Commit();
					}
					AddInId activeAddInId = HWGC3soMqr8.ActiveAddInId;
					using (QuickRebarScheduleUpdater.hg1CTqvsJP2(activeAddInId))
					{
						using Transaction transaction2 = new Transaction(mRlC3UbDKng, "Gán giá trị cho Thép");
						transaction2.Start();
						aSRC3V6pKlU(list, null);
						foreach (Element item in list)
						{
							RebarScheduleParameterCalculator.rFLCTffVvmo(item, aNSC3HVBKa6.LapSpliceRatio, aNSC3HVBKa6.StandardLength, aNSC3HVBKa6.RoundingLength, aNSC3HVBKa6.UseSegmentSumLength);
						}
						new RebarSummaryScheduleCreator(mRlC3UbDKng, aNSC3HVBKa6).SAACTNnKr0O(list);
						transaction2.Commit();
					}
					if (!aNSC3HVBKa6.IsAutoUpdate)
					{
						QuickRebarScheduleUpdater.jb0CTaHiXph(activeAddInId);
					}
					else
					{
						QuickRebarScheduleUpdater.qteCTgr8Qud(activeAddInId, aNSC3HVBKa6.LapSpliceRatio, aNSC3HVBKa6.StandardLength, aNSC3HVBKa6.RoundingLength, aNSC3HVBKa6.UseSegmentSumLength);
					}
					transactionGroup.Commit();
				}
				if (bool_0)
				{
					TaskDialog.Show("Hoàn tất", $"Đã đồng bộ biến và cập nhật thông số cho toàn bộ {list.Count} phần tử thép trong mô hình.");
				}
			}
			else if (bool_0)
			{
				TaskDialog.Show("Thông báo", "Không tìm thấy phần tử Thép (Rebar) nào trong mô hình.");
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi Hệ Thống", "Xảy ra lỗi khi cập nhật thông số thép:\n" + ex.Message);
		}
	}

	public void n2FCTp5XRw2()
	{
		if (aNSC3HVBKa6.CurrentAction != QuickRebarActionType.UpdateParameters)
		{
			try
			{
				using TransactionGroup transactionGroup = new TransactionGroup(mRlC3UbDKng, "Tạo Bảng Thống Kê Nhanh");
				transactionGroup.Start();
				ElementId UXQRHadDnq6 = new ElementId(aNSC3HVBKa6.SelectedCategory.Category);
				List<Element> list = RebarScheduleParameterCalculator.ghaCT2BjJRu(mRlC3UbDKng);
				Dictionary<ElementId, ElementId> IGERHgElNs7 = new Dictionary<ElementId, ElementId>();
				List<Element> list2 = list.Where((Element r) => y4jCTz8ehYs(r, IGERHgElNs7) == UXQRHadDnq6).ToList();
				List<Element> list3 = ((!string.IsNullOrEmpty(aNSC3HVBKa6.ElementPrefix)) ? list2.Where((Element element_0) =>
				{
					Parameter parameter = element_0.get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
					object obj3;
					if (parameter != null)
					{
						obj3 = parameter.AsString();
						if (obj3 != null)
						{
							goto IL_0026;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "";
					goto IL_0026;
					IL_0026:
					return ((string)obj3).StartsWith(aNSC3HVBKa6.ElementPrefix, StringComparison.OrdinalIgnoreCase);
				}).ToList() : list2);
				if (list3.Any())
				{
					using (Transaction transaction = new Transaction(mRlC3UbDKng, "Khởi tạo Parameter"))
					{
						transaction.Start();
						PvPCTtY4MrI(mRlC3UbDKng, aNSC3HVBKa6);
						transaction.Commit();
					}
					AddInId activeAddInId = HWGC3soMqr8.ActiveAddInId;
					RebarSummaryScheduleCreator rebarSummaryScheduleCreator = null;
					using (QuickRebarScheduleUpdater.hg1CTqvsJP2(activeAddInId))
					{
						using Transaction transaction2 = new Transaction(mRlC3UbDKng, "Gán giá trị cho Thép");
						transaction2.Start();
						aSRC3V6pKlU(list, list3, IGERHgElNs7);
						foreach (Element item in list)
						{
							RebarScheduleParameterCalculator.rFLCTffVvmo(item, aNSC3HVBKa6.LapSpliceRatio, aNSC3HVBKa6.StandardLength, aNSC3HVBKa6.RoundingLength, aNSC3HVBKa6.UseSegmentSumLength);
						}
						if (aNSC3HVBKa6.IsCreateSummaryTable)
						{
							rebarSummaryScheduleCreator = new RebarSummaryScheduleCreator(mRlC3UbDKng, aNSC3HVBKa6);
							rebarSummaryScheduleCreator.SAACTNnKr0O(list);
						}
						transaction2.Commit();
					}
					if (aNSC3HVBKa6.IsAutoUpdate)
					{
						QuickRebarScheduleUpdater.qteCTgr8Qud(activeAddInId, aNSC3HVBKa6.LapSpliceRatio, aNSC3HVBKa6.StandardLength, aNSC3HVBKa6.RoundingLength, aNSC3HVBKa6.UseSegmentSumLength);
					}
					else
					{
						QuickRebarScheduleUpdater.jb0CTaHiXph(activeAddInId);
					}
					ViewSchedule viewSchedule = null;
					ScheduleSheetInstance scheduleSheetInstance = null;
					if (aNSC3HVBKa6.IsCreateSchedule && aNSC3HVBKa6.CurrentAction == QuickRebarActionType.CreateSchedule)
					{
						using (Transaction transaction3 = new Transaction(mRlC3UbDKng, "Tạo Schedule View"))
						{
							transaction3.Start();
							viewSchedule = new RebarDetailScheduleCreator(mRlC3UbDKng, aNSC3HVBKa6).Xp7C3iA9QxB();
							if (viewSchedule != null && aNSC3HVBKa6.SelectedSheet?.Sheet != null)
							{
								try
								{
									ViewSheet sheet = aNSC3HVBKa6.SelectedSheet.Sheet;
									BoundingBoxUV outline = sheet.Outline;
									XYZ origin = new XYZ((outline.Min.U + outline.Max.U) / 2.0, (outline.Min.V + outline.Max.V) / 2.0, 0.0);
									scheduleSheetInstance = ScheduleSheetInstance.Create(mRlC3UbDKng, sheet.Id, viewSchedule.Id, origin);
								}
								catch
								{
								}
							}
							transaction3.Commit();
						}
						if (viewSchedule != null)
						{
							using Transaction transaction4 = new Transaction(mRlC3UbDKng, "Cài đặt Bending Detail Options");
							transaction4.Start();
							new RebarDetailScheduleCreator(mRlC3UbDKng, aNSC3HVBKa6).T46C3ZLOvSR(viewSchedule);
							transaction4.Commit();
						}
					}
					if (aNSC3HVBKa6.IsCreateSummaryTable && rebarSummaryScheduleCreator != null && aNSC3HVBKa6.CurrentAction == QuickRebarActionType.CreateSchedule)
					{
						using Transaction transaction5 = new Transaction(mRlC3UbDKng, "Tạo Bảng Tổng Hợp Thép");
						transaction5.Start();
						ViewSchedule viewSchedule2 = rebarSummaryScheduleCreator.XbtCTcvs5Be();
						if (viewSchedule2 != null && aNSC3HVBKa6.SelectedSheet?.Sheet != null)
						{
							try
							{
								ViewSheet sheet2 = aNSC3HVBKa6.SelectedSheet.Sheet;
								BoundingBoxUV outline2 = sheet2.Outline;
								XYZ origin2;
								if (scheduleSheetInstance != null)
								{
									BoundingBoxXYZ boundingBoxXYZ = ((Element)scheduleSheetInstance).get_BoundingBox((View)sheet2);
									if (boundingBoxXYZ == null)
									{
										origin2 = new XYZ(outline2.Max.U - (outline2.Max.U - outline2.Min.U) * 0.2, (outline2.Min.V + outline2.Max.V) / 2.0, 0.0);
									}
									else
									{
										double num = 25.0 / 381.0;
										double x = boundingBoxXYZ.Max.X + num;
										double y = boundingBoxXYZ.Max.Y;
										origin2 = new XYZ(x, y, 0.0);
									}
								}
								else
								{
									origin2 = new XYZ((outline2.Min.U + outline2.Max.U) / 2.0, (outline2.Min.V + outline2.Max.V) / 2.0, 0.0);
								}
								ScheduleSheetInstance.Create(mRlC3UbDKng, sheet2.Id, viewSchedule2.Id, origin2);
							}
							catch
							{
							}
						}
						transaction5.Commit();
					}
					transactionGroup.Commit();
					if (aNSC3HVBKa6.IsCreateSchedule && aNSC3HVBKa6.CurrentAction == QuickRebarActionType.CreateSchedule && aNSC3HVBKa6.SelectedSheet?.Sheet != null && TaskDialog.Show("Hoàn tất", "Đã tạo bảng thống kê vào Sheet. Bạn có muốn mở Sheet này lên ngay không?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
					{
						HWGC3soMqr8.ActiveUIDocument.ActiveView = aNSC3HVBKa6.SelectedSheet.Sheet;
					}
				}
				else
				{
					string value = (string.IsNullOrEmpty(aNSC3HVBKa6.ElementPrefix) ? "(tất cả)" : ("'" + aNSC3HVBKa6.ElementPrefix + "'"));
					TaskDialog.Show("Thông báo", $"Không tìm thấy Rebar nào thuộc Category ({aNSC3HVBKa6.SelectedCategory.Name}) có Partition bắt đầu bằng {value}.");
					transactionGroup.RollBack();
				}
				return;
			}
			catch (Exception ex)
			{
				TaskDialog.Show("Lỗi Hệ Thống", "Xảy ra lỗi khi tạo bảng thống kê:\n" + ex.Message);
				return;
			}
		}
		qnUCTdsT7yj();
	}

	private static void PvPCTtY4MrI(Document document_1, QuickRebarScheduleViewModel quickRebarScheduleViewModel_1)
	{
		try
		{
			foreach (ViewSchedule item in (from ViewSchedule vs in new FilteredElementCollector(document_1).OfClass(typeof(ViewSchedule))
				where vs != null && !vs.IsTemplate && vs.Definition != null && vs.Definition.CategoryId == new ElementId(BuiltInCategory.OST_Rebar)
				select vs).ToList())
			{
				try
				{
					ScheduleDefinition definition = item.Definition;
					foreach (ScheduleFieldId item2 in definition.GetFieldOrder())
					{
						ScheduleField field = definition.GetField(item2);
						if (field != null && !(field.ParameterId == ElementId.InvalidElementId) && document_1.GetElement(field.ParameterId) is SharedParameterElement sharedParameterElement && !string.IsNullOrEmpty(sharedParameterElement.Name))
						{
							SharedParameterHelper.yxWnptTeJ3m(document_1, sharedParameterElement.Name, BuiltInCategory.OST_Rebar);
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		SharedParameterHelper.yxWnptTeJ3m(document_1, "HT_SoCK", BuiltInCategory.OST_Rebar, SpecTypeId.Number);
		SharedParameterHelper.yxWnptTeJ3m(document_1, "HT_ChieuDai1ThanhSeg", BuiltInCategory.OST_Rebar, SpecTypeId.Length);
		SharedParameterHelper.yxWnptTeJ3m(document_1, "HT_DaiTong", BuiltInCategory.OST_Rebar, SpecTypeId.Length);
		SharedParameterHelper.yxWnptTeJ3m(document_1, "HT_KhoiLuong1CK", BuiltInCategory.OST_Rebar, SpecTypeId.Number);
		SharedParameterHelper.yxWnptTeJ3m(document_1, "HT_KhoiLuongTong", BuiltInCategory.OST_Rebar, SpecTypeId.Number);
		new RebarSummaryScheduleCreator(document_1, quickRebarScheduleViewModel_1).xwUCTjbEn4y();
	}

	private ElementId y4jCTz8ehYs(Element element_0, Dictionary<ElementId, ElementId> dictionary_0)
	{
		ElementId elementId = RebarScheduleParameterCalculator.hCCCT0UZeqd(element_0);
		if (elementId == null || elementId == ElementId.InvalidElementId)
		{
			return ElementId.InvalidElementId;
		}
		object obj;
		if (!dictionary_0.TryGetValue(elementId, out var value))
		{
			Element element = mRlC3UbDKng.GetElement(elementId);
			if (element != null)
			{
				Category category = element.Category;
				if (category != null)
				{
					obj = category.Id;
					if (obj != null)
					{
						goto IL_004d;
					}
				}
				else
				{
					obj = null;
				}
			}
			else
			{
				obj = null;
			}
			obj = ElementId.InvalidElementId;
			goto IL_004d;
		}
		return value;
		IL_004d:
		return dictionary_0[elementId] = (ElementId)obj;
	}

	private void aSRC3V6pKlU(List<Element> list_0, List<Element> list_1, Dictionary<ElementId, ElementId> dictionary_0 = null)
	{
		if (dictionary_0 == null)
		{
			dictionary_0 = new Dictionary<ElementId, ElementId>();
		}
		HashSet<ElementId> hashSet = ((list_1 == null) ? new HashSet<ElementId>() : new HashSet<ElementId>(list_1.Select((Element r) => r.Id)));
		foreach (IGrouping<string, Element> item in list_0.GroupBy((Element r) =>
		{
			ElementId value = y4jCTz8ehYs(r, dictionary_0);
			Parameter parameter2 = r.get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
			object obj;
			if (parameter2 == null)
			{
				obj = null;
			}
			else
			{
				obj = parameter2.AsString();
				if (obj != null)
				{
					goto IL_0037;
				}
			}
			obj = "";
			goto IL_0037;
			IL_0037:
			string value2 = ((string)obj).Trim().ToUpperInvariant();
			return $"{value}::{value2}";
		}).ToList())
		{
			List<ElementParameterWriter> list = item.Select((Element r) => new ElementParameterWriter(r)).ToList();
			int num = (from r in item
				select RebarScheduleParameterCalculator.hCCCT0UZeqd(r) into id
				where id != null && id != ElementId.InvalidElementId
				select id).Distinct().Count();
			if (num < 1)
			{
				num = 1;
			}
			int num2 = 1;
			foreach (ElementParameterWriter item2 in list)
			{
				Parameter parameter = item2.XAMCThAQd4y("HT_SoCK");
				if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double && parameter.AsDouble() > (double)num2)
				{
					num2 = (int)Math.Round(parameter.AsDouble());
				}
			}
			foreach (ElementParameterWriter item3 in list)
			{
				int num3 = ((!hashSet.Contains(item3.Element.Id)) ? Math.Max(num, num2) : num);
				item3.Set("HT_SoCK", num3);
			}
		}
	}

	[CompilerGenerated]
	private bool o2fC3nBEFIy(Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0026;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_0026;
		IL_0026:
		return ((string)obj).StartsWith(aNSC3HVBKa6.ElementPrefix, StringComparison.OrdinalIgnoreCase);
	}

	internal static bool OA4UtiwEcOnUvjaVEeYp()
	{
		return SBF8X2wENe6jHm2Q8eVe == null;
	}
}
