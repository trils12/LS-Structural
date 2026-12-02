using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Circular.Services;
using HtStructural.Addin.Services.DraftingExport;
using Microsoft.Win32;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public static class CircularColumnDrawingService
{
	private static readonly UTF8Encoding LbaC2L48dI1;

	private static readonly UTF8Encoding oOeC2ClNPWg;

	private static object oaehZRwAieY1imWCRVa5;

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", ExactSpelling = true)]
	private static extern int KDrC0gntgyR([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll")]
	private static extern int GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	public static List<DraftingSheetResult> KXuC0aPuXwl(Document document_0, UIDocument uidocument_0, IList<CircularColumnDrawingPage> ilist_0, CircularColumnSheetOptions circularColumnSheetOptions_0)
	{
		List<DraftingSheetResult> list = new List<DraftingSheetResult>();
		if (document_0 == null || ilist_0 == null || ilist_0.Count == 0)
		{
			return list;
		}
		if (circularColumnSheetOptions_0 == null)
		{
			circularColumnSheetOptions_0 = new CircularColumnSheetOptions();
		}
		List<CircularColumnDrawingPage> list2 = ilist_0.Where((CircularColumnDrawingPage p) => p != null && p.Scene != null).ToList();
		if (list2.Count != 0)
		{
			ElementId elementId = vFEC0pk9bE6(document_0, circularColumnSheetOptions_0.TitleBlockSymbolId);
			HashSet<string> zjOReepOv7Z = tMxC0tSrm2x(document_0);
			View view = null;
			bool flag = list2.Count == 1;
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(circularColumnSheetOptions_0.ConfigFolderPath ?? "", document_0, "COLUMN_CIRCULAR");
			if (shopDomainSyncState.RevitSheets == null)
			{
				shopDomainSyncState.RevitSheets = new List<ShopSheetBindingRecord>();
			}
			if (shopDomainSyncState.ExportedComponentNames == null)
			{
				shopDomainSyncState.ExportedComponentNames = new List<string>();
			}
			List<DraftingViewRenamePlan> list3 = new List<DraftingViewRenamePlan>();
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			using (TransactionGroup transactionGroup = new TransactionGroup(document_0, (!circularColumnSheetOptions_0.CreateSheet) ? "HT: Tao Drafting View Cot Tron" : "HT: Dan Sheet Cot Tron 2D"))
			{
				transactionGroup.Start();
				for (int Xs0ReMHqsJp = 0; Xs0ReMHqsJp < list2.Count; Xs0ReMHqsJp++)
				{
					CircularColumnDrawingPage circularColumnDrawingPage2 = list2[Xs0ReMHqsJp];
					CircularColumnGroupModel sourceModel = circularColumnDrawingPage2.SourceModel;
					string string_ = ((sourceModel != null && !string.IsNullOrWhiteSpace(sourceModel.HostMark)) ? sourceModel.HostMark : "C1");
					string ckERe3jUBEx = ShopDrawingNamingHelper.WOFsN9rLANE(string_, "C1");
					string wawReNai8Jl = ((sourceModel != null && !string.IsNullOrWhiteSpace(sourceModel.MasterGroupKey)) ? sourceModel.MasterGroupKey.Trim() : ckERe3jUBEx);
					string UElRecaDeal = ShopDrawingNamingHelper.iV3sNxxpYwV("COLUMN_CIRCULAR", ckERe3jUBEx);
					List<string> CjeReTqW1I2 = ShopDrawingNamingHelper.NAfsNcgt2Ur("COLUMN_CIRCULAR", ckERe3jUBEx);
					ShopSheetBindingRecord shopSheetBindingRecord = shopDomainSyncState.RevitSheets.FirstOrDefault((ShopSheetBindingRecord b) =>
					{
						if (b == null || b.IsScheduleSheet)
						{
							return false;
						}
						return (!string.IsNullOrWhiteSpace(wawReNai8Jl) && string.Equals(b.ScheduleComponentKey, wawReNai8Jl, StringComparison.OrdinalIgnoreCase)) || (b.Slots != null && b.Slots.Any((ShopSlotBindingRecord s) => s != null && string.Equals(s.ComponentKey, wawReNai8Jl, StringComparison.OrdinalIgnoreCase))) || string.Equals(b.LastAutoViewName, UElRecaDeal, StringComparison.OrdinalIgnoreCase) || CjeReTqW1I2.Any((string ln) => string.Equals(b.ViewName, ln, StringComparison.OrdinalIgnoreCase));
					});
					object obj;
					if (!string.IsNullOrWhiteSpace(shopSheetBindingRecord?.LastAutoViewName))
					{
						obj = shopSheetBindingRecord.LastAutoViewName;
					}
					else
					{
						if (shopSheetBindingRecord != null)
						{
							obj = shopSheetBindingRecord.ViewName;
							if (obj != null)
							{
								goto IL_01d7;
							}
						}
						else
						{
							obj = null;
						}
						obj = "";
					}
					goto IL_01d7;
					IL_0541:
					ShopSheetBindingRecord shopSheetBindingRecord2;
					object obj2;
					shopSheetBindingRecord2.SheetNumber = (string)obj2;
					DraftingSheetResult draftingSheetResult2;
					object obj3;
					if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
					{
						if (shopSheetBindingRecord != null)
						{
							obj3 = shopSheetBindingRecord.SheetName;
							if (obj3 != null)
							{
								goto IL_0567;
							}
						}
						else
						{
							obj3 = null;
						}
						obj3 = "";
					}
					else
					{
						obj3 = draftingSheetResult2.Sheet.Name ?? "";
					}
					goto IL_0567;
					IL_01d7:
					string text = (string)obj;
					double num = Math.Max(1.0, circularColumnDrawingPage2.FrameScale);
					RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(document_0, num);
					revitDraftingRenderer.T4ysjDrZVID();
					ElementId elementId2 = ((circularColumnSheetOptions_0.TitleBlockSymbolId != null && circularColumnSheetOptions_0.TitleBlockSymbolId != ElementId.InvalidElementId) ? circularColumnSheetOptions_0.TitleBlockSymbolId : elementId);
					if (!circularColumnSheetOptions_0.CreateSheet)
					{
						draftingSheetResult2 = revitDraftingRenderer.awlsjwRqBZK(circularColumnDrawingPage2.Scene, UElRecaDeal, circularColumnSheetOptions_0.ViewTemplateId, shopSheetBindingRecord?.ViewUniqueId, bool_0: true, text, bool_1: false, CjeReTqW1I2);
					}
					else
					{
						ViewSheet viewSheet = null;
						if (flag && circularColumnSheetOptions_0.PreferSheetId != null && circularColumnSheetOptions_0.PreferSheetId != ElementId.InvalidElementId)
						{
							viewSheet = document_0.GetElement(circularColumnSheetOptions_0.PreferSheetId) as ViewSheet;
							if (viewSheet != null && (!viewSheet.IsValidObject || viewSheet.IsTemplate || viewSheet.IsPlaceholder))
							{
								viewSheet = null;
							}
						}
						draftingSheetResult2 = revitDraftingRenderer.eWhsjh5B7j8(circularColumnDrawingPage2.Scene, UElRecaDeal, elementId2 ?? ElementId.InvalidElementId, viewSheet, (ViewSheet newSheet) =>
						{
							if (newSheet == null)
							{
								return;
							}
							string sheetNumber = udAC0zsNKxN(zjOReepOv7Z, circularColumnSheetOptions_0.SheetNumberPrefix, Xs0ReMHqsJp + 1);
							try
							{
								newSheet.SheetNumber = sheetNumber;
							}
							catch
							{
							}
							try
							{
								newSheet.Name = pQCC2VouTpM("CHI TIẾT CỘT TRÒN " + ckERe3jUBEx, "CHI TIẾT CỘT TRÒN");
							}
							catch
							{
							}
						}, circularColumnSheetOptions_0.ViewTemplateId, shopSheetBindingRecord?.ViewUniqueId, shopSheetBindingRecord?.SheetUniqueId, bool_0: true, bool_1: true, text, bool_2: false, CjeReTqW1I2);
					}
					if (draftingSheetResult2 == null)
					{
						continue;
					}
					list.Add(draftingSheetResult2);
					if (sourceModel != null)
					{
						sourceModel.HasExported2D = true;
					}
					shopSheetBindingRecord2 = new ShopSheetBindingRecord
					{
						Domain = "COLUMN_CIRCULAR",
						IsPerComponentView = true,
						IsScheduleSheet = false,
						ScheduleScope = "NONE",
						ScheduleComponentKey = wawReNai8Jl,
						ScheduleComponentName = ckERe3jUBEx,
						LastAutoViewName = UElRecaDeal,
						PageOrder = 0,
						ViewName = ((draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject) ? draftingSheetResult2.View.Name : UElRecaDeal),
						ViewUniqueId = (draftingSheetResult2.ViewUniqueId ?? "")
					};
					object obj4;
					if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
					{
						if (shopSheetBindingRecord != null)
						{
							obj4 = shopSheetBindingRecord.SheetUniqueId;
							if (obj4 != null)
							{
								goto IL_04fd;
							}
						}
						else
						{
							obj4 = null;
						}
						obj4 = "";
					}
					else
					{
						obj4 = draftingSheetResult2.Sheet.UniqueId;
					}
					goto IL_04fd;
					IL_0567:
					shopSheetBindingRecord2.SheetName = (string)obj3;
					shopSheetBindingRecord2.FrameScale = num;
					shopSheetBindingRecord2.Slots = new List<ShopSlotBindingRecord>
					{
						new ShopSlotBindingRecord
						{
							ComponentKey = wawReNai8Jl,
							BaseComponentName = ckERe3jUBEx,
							PageIndex = 0,
							OwnerKey = wawReNai8Jl,
							FrameScale = num
						}
					};
					ShopSheetBindingRecord shopSheetBindingRecord3 = shopSheetBindingRecord2;
					if (shopSheetBindingRecord != null)
					{
						shopDomainSyncState.RevitSheets.Remove(shopSheetBindingRecord);
					}
					shopDomainSyncState.RevitSheets.Add(shopSheetBindingRecord3);
					if (draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject)
					{
						list3.Add(new DraftingViewRenamePlan
						{
							View = draftingSheetResult2.View,
							TargetName = UElRecaDeal,
							PreviousAutoName = text,
							Record = shopSheetBindingRecord3
						});
					}
					dictionary[wawReNai8Jl] = ckERe3jUBEx;
					if (!shopDomainSyncState.ExportedComponentNames.Any((string x) => string.Equals(x, ckERe3jUBEx, StringComparison.OrdinalIgnoreCase)))
					{
						shopDomainSyncState.ExportedComponentNames.Add(ckERe3jUBEx);
					}
					List<RebarScheduleRowItem> list4 = UWZC043Y3Tb(new CircularColumnDrawingPage[1] { circularColumnDrawingPage2 }, bool_0: false);
					if (list4.Count > 0)
					{
						ShopDomainSyncService.mSEsN7Lfwu8(shopDomainSyncState, wawReNai8Jl, ckERe3jUBEx, list4[0].StoryName ?? "Cột tròn", Math.Max(1, list4[0].NumComps), list4);
					}
					if (view == null)
					{
						View view2 = (View)(((object)draftingSheetResult2.Sheet) ?? ((object)draftingSheetResult2.View));
						if (view2 != null && view2.IsValidObject)
						{
							view = view2;
						}
					}
					continue;
					IL_04fd:
					shopSheetBindingRecord2.SheetUniqueId = (string)obj4;
					object obj5;
					if (!string.IsNullOrWhiteSpace(draftingSheetResult2.ViewportUniqueId))
					{
						obj5 = draftingSheetResult2.ViewportUniqueId;
					}
					else
					{
						if (shopSheetBindingRecord != null)
						{
							obj5 = shopSheetBindingRecord.ViewportUniqueId;
							if (obj5 != null)
							{
								goto IL_051b;
							}
						}
						else
						{
							obj5 = null;
						}
						obj5 = "";
					}
					goto IL_051b;
					IL_051b:
					shopSheetBindingRecord2.ViewportUniqueId = (string)obj5;
					if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
					{
						if (shopSheetBindingRecord != null)
						{
							obj2 = shopSheetBindingRecord.SheetNumber;
							if (obj2 != null)
							{
								goto IL_0541;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = "";
					}
					else
					{
						obj2 = draftingSheetResult2.Sheet.SheetNumber ?? "";
					}
					goto IL_0541;
				}
				if (list3.Count > 0)
				{
					ShopDrawingNamingHelper.NKesNRu2qtE(document_0, list3);
				}
				ShopDrawingNamingHelper.OM3sNJCH1DH(document_0, shopDomainSyncState, "COLUMN_CIRCULAR", dictionary);
				ShopDomainSyncService.txQsNhpcOuh(circularColumnSheetOptions_0.ConfigFolderPath ?? "", document_0, shopDomainSyncState);
				transactionGroup.Assimilate();
			}
			if (circularColumnSheetOptions_0.OpenCreatedView && uidocument_0 != null && view != null && view.IsValidObject)
			{
				try
				{
					uidocument_0.ActiveView = view;
				}
				catch
				{
				}
			}
			return list;
		}
		return list;
	}

	public static bool MtQC0KyB90T(IList<CircularColumnDrawingPage> ilist_0, Window window_0, out string string_0)
	{
		string_0 = string.Empty;
		List<CircularColumnDrawingPage> list = ilist_0?.Where((CircularColumnDrawingPage p) => p != null && p.Scene != null).ToList();
		if (list == null || list.Count == 0)
		{
			string_0 = "Không có bản vẽ 2D hợp lệ để xuất AutoCAD.";
			return false;
		}
		string string_1 = pQCC2VouTpM(list[0].SourceModel?.HostMark, "CotTron");
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "AutoCAD Drawing (*.dwg)|*.dwg",
			FileName = "HT_CotTron_" + Wi7C2nIWb09(string_1) + ".dwg",
			Title = "Xuất bản vẽ 2D Cột Tròn sang AutoCAD (.dwg - Iso_HT)"
		};
		if (((window_0 == null) ? saveFileDialog.ShowDialog() : saveFileDialog.ShowDialog(window_0)) == true)
		{
			string fileName = saveFileDialog.FileName;
			string? obj = Path.GetDirectoryName(fileName) ?? Path.GetTempPath();
			Directory.CreateDirectory(obj);
			string text = ResolveIsoHtTemplatePath(obj);
			string text2 = Path.Combine(obj, "ht_cot_tron_2d_export.lsp");
			string contents = qDvC0YWPqv7(list);
			File.WriteAllText(text2, contents, LbaC2L48dI1);
			try
			{
				dynamic val = nB1C0dRMl8o();
				if (val != null)
				{
					val.Visible = true;
					dynamic val2 = ((!string.IsNullOrEmpty(text) && File.Exists(text)) ? val.Documents.Open(text) : val.Documents.Add());
					string text3 = Esc(text2.Replace("\\", "/"));
					val2.SendCommand("(load \"" + text3 + "\") ");
					val2.SendCommand("C:HT_DRAW_COT_TRON ");
					val2.SendCommand("_.ZOOM _E ");
					try
					{
						val2.SaveAs(fileName);
					}
					catch
					{
					}
					string_0 = "Đã xuất bản vẽ AutoCAD (.dwg) thành công:\n" + fileName;
					return true;
				}
			}
			catch (Exception ex)
			{
				string_0 = "Đã tạo script LISP tại " + text2 + " nhưng không điều khiển được AutoCAD COM: " + ex.Message;
				try
				{
					Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + text2 + "\"")
					{
						UseShellExecute = true
					});
				}
				catch
				{
				}
				return false;
			}
			string_0 = "Không tìm thấy AutoCAD đang chạy/cài đặt. Đã xuất AutoLISP tại:\n" + text2 + "\nMở Iso_HT.dwg và APPLOAD file trên rồi gõ HT_DRAW_COT_TRON.";
			try
			{
				Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + text2 + "\"")
				{
					UseShellExecute = true
				});
			}
			catch
			{
			}
			return false;
		}
		string_0 = "Đã hủy xuất AutoCAD.";
		return false;
	}

	public static void pWPC0EXwOUu(Window window_0, IList<CircularColumnDrawingPage> ilist_0, bool bool_0)
	{
		List<RebarScheduleRowItem> list = UWZC043Y3Tb(ilist_0, bool_0);
		if (list.Count != 0)
		{
			string text = ((ilist_0 != null && ilist_0.Count == 1) ? pQCC2VouTpM(ilist_0[0]?.SourceModel?.HostMark, "C1") : "CotTron_TongHop");
			string string_ = "ThongKeThep_CotTron_" + Wi7C2nIWb09(text) + ".xlsx";
			string string_2 = ((ilist_0 != null && ilist_0.Count == 1) ? ("BẢNG THỐNG KÊ CỐT THÉP CỘT TRÒN " + text.ToUpperInvariant()) : "BẢNG THỐNG KÊ CỐT THÉP CỘT TRÒN (TỔNG HỢP)");
			RebarScheduleRenderOptions yUQQUjscqjPVaXfUyni8_ = new RebarScheduleRenderOptions
			{
				ImageWidth = 260.0,
				ImageHeight = 96.0,
				RowHeight = 90.0
			};
			RebarShapeFormatter.lessPnfGJ7l(window_0, string_, string_2, "TỔNG CỘNG KHỐI LƯỢNG CỐT THÉP", list, yUQQUjscqjPVaXfUyni8_);
		}
		else
		{
			MessageBox.Show("Chưa có dữ liệu thống kê thép 2D để xuất Excel.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	public static List<RebarScheduleRowItem> UWZC043Y3Tb(IList<CircularColumnDrawingPage> ilist_0, bool bool_0)
	{
		List<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
		if (ilist_0 != null)
		{
			foreach (CircularColumnDrawingPage item in ilist_0)
			{
				if (item?.BbsItems != null && item.BbsItems.Count != 0)
				{
					foreach (CircularColumnBbsItem bbsItem in item.BbsItems)
					{
						if (bbsItem != null)
						{
							list.Add(bbsItem.ierC22puoTM(bool_0));
						}
					}
				}
			}
			return list;
		}
		return list;
	}

	public static bool E6bC0o6te79(Window window_0, IList<CircularColumnDrawingPage> ilist_0, bool bool_0, out string string_0)
	{
		string_0 = string.Empty;
		List<CircularColumnDrawingPage> list = ilist_0?.Where((CircularColumnDrawingPage p) => p?.BbsItems != null && p.BbsItems.Count > 0).ToList();
		if (list == null || list.Count == 0)
		{
			MessageBox.Show("Chưa có dữ liệu thống kê cốt thép.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return false;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "CSV UTF-8 (*.csv)|*.csv",
			FileName = "ThongKeThep_CotTron.csv",
			Title = "Xuất Bảng Thống Kê Cốt Thép (.csv)"
		};
		if (((window_0 == null) ? saveFileDialog.ShowDialog() : saveFileDialog.ShowDialog(window_0)) == true)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("CauKien,Tang,SH,LoaiThep,DuongKinh(mm),Shape,KichThuocDoan,L1Thanh(mm),SL_1Cot,SoCot,TongSL,TongDai(m),TrongLuong(kg)");
			foreach (CircularColumnDrawingPage item in list)
			{
				foreach (CircularColumnBbsItem bbsItem in item.BbsItems)
				{
					if (bbsItem == null)
					{
						continue;
					}
					int num = (bool_0 ? 1 : Math.Max(1, bbsItem.ColumnCount));
					int num2 = bbsItem.QuantityPerColumn * num;
					double num3 = bbsItem.BarLengthMm * (double)num2 / 1000.0;
					double num4 = num3 * bbsItem.UnitWeightKgPerM;
					string string_1 = RebarShapeFormatter.voDsZ1Ajtcs(bbsItem.ShapeSpec?.ShapeCode);
					UniversalBarShape shapeSpec = bbsItem.ShapeSpec;
					object obj;
					if (shapeSpec != null)
					{
						obj = shapeSpec.DimSummaryText;
						if (obj != null)
						{
							goto IL_0153;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_0153;
					IL_0153:
					string text = eGMC2Hb1UKI((string)obj);
					stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4:0},{5},{6},{7:0},{8},{9},{10},{11:0.00},{12:0.00}", eGMC2Hb1UKI(bbsItem.HostMark), eGMC2Hb1UKI(bbsItem.StoryRangeText), bbsItem.BarMark, eGMC2Hb1UKI(bbsItem.Category), bbsItem.DiameterMm, eGMC2Hb1UKI(string_1), text, bbsItem.BarLengthMm, bbsItem.QuantityPerColumn, num, num2, num3, num4));
				}
			}
			File.WriteAllText(saveFileDialog.FileName, stringBuilder.ToString(), oOeC2ClNPWg);
			string_0 = saveFileDialog.FileName;
			return true;
		}
		return false;
	}

	public static List<CircularColumnBbsItem> AEsC0kI6a8T(Document document_0, CircularColumnGroupModel circularColumnGroupModel_0)
	{
		List<CircularColumnBbsItem> list = new List<CircularColumnBbsItem>();
		if (document_0 == null || circularColumnGroupModel_0?.Stories == null || circularColumnGroupModel_0.Stories.Count == 0)
		{
			return list;
		}
		HashSet<ElementId> SxNReDp5htB = new HashSet<ElementId>();
		Dictionary<ElementId, CircularColumnStory> dictionary = new Dictionary<ElementId, CircularColumnStory>();
		foreach (CircularColumnStory story in circularColumnGroupModel_0.Stories)
		{
			if (story?.ColumnElement != null && story.ColumnElement.IsValidObject)
			{
				SxNReDp5htB.Add(story.ColumnElement.Id);
				dictionary[story.ColumnElement.Id] = story;
			}
		}
		if (SxNReDp5htB.Count != 0)
		{
			List<Rebar> list2 = (from Rebar r in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Rebar).OfClass(typeof(Rebar))
				where r != null && r.IsValidObject && SxNReDp5htB.Contains(r.GetHostId())
				select r).ToList();
			if (list2.Count != 0)
			{
				string hostMark = ((!string.IsNullOrWhiteSpace(circularColumnGroupModel_0.HostMark)) ? circularColumnGroupModel_0.HostMark : "C1");
				Dictionary<string, CircularColumnBbsItem> dictionary2 = new Dictionary<string, CircularColumnBbsItem>(StringComparer.Ordinal);
				foreach (Rebar item in list2)
				{
					try
					{
						CircularColumnStory circularColumnStory2 = ((!dictionary.TryGetValue(item.GetHostId(), out var value)) ? null : value);
						string text = ((circularColumnStory2 == null) ? "Tầng" : circularColumnStory2.LevelName);
						int num = circularColumnStory2?.Index ?? 0;
						double num2 = ((!(document_0.GetElement(item.GetTypeId()) is RebarBarType rebarBarType)) ? 16.0 : Math.Round(UnitUtils.ConvertFromInternalUnits(rebarBarType.BarModelDiameter, UnitTypeId.Millimeters)));
						if (!(num2 > 0.1))
						{
							num2 = 16.0;
						}
						IList<Curve> centerlineCurves = item.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
						if (centerlineCurves == null || centerlineCurves.Count == 0)
						{
							continue;
						}
						double num3 = 0.0;
						foreach (Curve item2 in centerlineCurves)
						{
							if (item2 != null)
							{
								num3 += UnitUtils.ConvertFromInternalUnits(item2.Length, UnitTypeId.Millimeters);
							}
						}
						num3 = Math.Round(num3 / 5.0) * 5.0;
						int num4 = Math.Max(1, item.Quantity);
						ElementId elementId = ((Element)item).get_Parameter(BuiltInParameter.REBAR_SHAPE)?.AsElementId();
						RebarShape rebarShape = ((elementId != null && elementId != ElementId.InvalidElementId) ? (document_0.GetElement(elementId) as RebarShape) : null);
						object obj;
						if (rebarShape != null)
						{
							obj = rebarShape.Name;
							if (obj != null)
							{
								goto IL_02c6;
							}
						}
						else
						{
							obj = null;
						}
						obj = "";
						goto IL_02c6;
						IL_02c6:
						string string_ = ((string)obj).ToUpperInvariant();
						bool flag = rebarShape != null && rebarShape.RebarStyle == RebarStyle.StirrupTie;
						UniversalBarShape universalBarShape = lZ3C0AMUHDE(document_0, item, centerlineCurves, string_, flag, num3);
						string key = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|D{2:0}|{3}|L{4:0}", num, universalBarShape.ShapeCode, num2, universalBarShape.DimSummaryText, num3);
						if (!dictionary2.TryGetValue(key, out var value2))
						{
							dictionary2[key] = new CircularColumnBbsItem
							{
								HostMark = hostMark,
								StoryRangeText = text,
								StoryIndex = num,
								Category = ((!flag) ? "Thép dọc (3D)" : "Cốt đai (3D)"),
								Description = universalBarShape.ShapeCode + " " + text + " (Revit 3D)",
								DiameterMm = num2,
								SteelGrade = ((num2 >= 10.0) ? (circularColumnGroupModel_0.MainSteelGrade ?? "CB400-V") : (circularColumnGroupModel_0.StirrupSteelGrade ?? "CB300-T")),
								BarLengthMm = num3,
								QuantityPerColumn = num4,
								ColumnCount = 1,
								IsFrom3DScan = true,
								ShapeSpec = universalBarShape
							};
						}
						else
						{
							value2.QuantityPerColumn += num4;
						}
					}
					catch
					{
					}
				}
				int num5 = 1;
				Dictionary<string, int> dictionary3 = new Dictionary<string, int>(StringComparer.Ordinal);
				foreach (CircularColumnBbsItem item3 in from x in dictionary2.Values
					orderby x.StoryIndex, x.DiameterMm descending
					select x)
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					object[] array = new object[4];
					UniversalBarShape shapeSpec = item3.ShapeSpec;
					object obj3;
					if (shapeSpec != null)
					{
						obj3 = shapeSpec.ShapeCode;
						if (obj3 != null)
						{
							goto IL_0509;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "";
					goto IL_0509;
					IL_052d:
					object obj4;
					array[2] = obj4;
					array[3] = item3.BarLengthMm;
					string key2 = string.Format(invariantCulture, "{0}|{1:0}|{2}|{3:0}", array);
					if (!dictionary3.TryGetValue(key2, out var value3))
					{
						value3 = (dictionary3[key2] = num5++);
					}
					item3.BarMark = value3;
					list.Add(item3);
					continue;
					IL_0509:
					array[0] = obj3;
					array[1] = item3.DiameterMm;
					UniversalBarShape shapeSpec2 = item3.ShapeSpec;
					if (shapeSpec2 != null)
					{
						obj4 = shapeSpec2.DimSummaryText;
						if (obj4 != null)
						{
							goto IL_052d;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = "";
					goto IL_052d;
				}
				return (from x in list
					orderby x.StoryIndex, x.BarMark
					select x).ToList();
			}
			return list;
		}
		return list;
	}

	private static UniversalBarShape lZ3C0AMUHDE(object object_1, object object_2, IList<Curve> ilist_0, string string_0, bool bool_0, double double_0)
	{
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09be: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		if (string_0.Contains("SP") || string_0.Contains("SPIRAL") || ilist_0.Any((Curve c) => c is CylindricalHelix))
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)object_2).get_BoundingBox((View)null);
			double num = ((boundingBoxXYZ == null) ? 320.0 : Math.Round(UnitUtils.ConvertFromInternalUnits(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X, UnitTypeId.Millimeters)));
			double num2 = ((boundingBoxXYZ == null) ? 2800.0 : Math.Round(UnitUtils.ConvertFromInternalUnits(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z, UnitTypeId.Millimeters)));
			double num3 = 100.0;
			try
			{
				RebarShapeDrivenAccessor shapeDrivenAccessor = ((Rebar)object_2).GetShapeDrivenAccessor();
				if (shapeDrivenAccessor != null && shapeDrivenAccessor.ArrayLength > 0.0 && ((Rebar)object_2).NumberOfBarPositions > 1)
				{
					num3 = Math.Round(UnitUtils.ConvertFromInternalUnits(shapeDrivenAccessor.ArrayLength / (double)Math.Max(1, ((Rebar)object_2).NumberOfBarPositions - 1), UnitTypeId.Millimeters));
				}
			}
			catch
			{
			}
			return new UniversalBarShape
			{
				Kind = UniversalBarShapeKind.HelicalSpiralSP,
				ShapeCode = "SP",
				DiameterMm = num,
				PitchMm = Math.Max(30.0, num3),
				HeightMm = Math.Max(200.0, num2),
				Turns = Math.Max(1.0, Math.Round(num2 / Math.Max(30.0, num3), 1)),
				L1Mm = num,
				L2Mm = num3,
				L3Mm = num2,
				L1Text = $"{num:0}",
				L2Text = $"{num3:0}",
				L3Text = $"{num2:0}",
				DimSummaryText = $"D={num:0}, a={num3:0}, H={num2:0}"
			};
		}
		List<Arc> list = ilist_0.OfType<Arc>().ToList();
		if (!bool_0 || list.Count < 1 || !(list.Sum((Arc a) => a.Length) > 0.7 * ilist_0.Sum((Curve c) => c.Length)))
		{
			List<XYZ> list2 = new List<XYZ>();
			foreach (Curve item in ilist_0)
			{
				if (!(item == null))
				{
					XYZ endPoint = item.GetEndPoint(0);
					XYZ endPoint2 = item.GetEndPoint(1);
					if (list2.Count == 0 || list2[list2.Count - 1].DistanceTo(endPoint) > 0.0001)
					{
						list2.Add(endPoint);
					}
					list2.Add(endPoint2);
				}
			}
			List<Point> list3 = YSEC0FtYcXS(list2);
			if (list3.Count >= 2)
			{
				List<Point> list4 = new List<Point> { list3[0] };
				Point val;
				for (int num4 = 1; num4 < list3.Count; num4++)
				{
					val = list3[num4];
					double x = val.X;
					val = list4[list4.Count - 1];
					double num5 = x - val.X;
					val = list3[num4];
					double y = val.Y;
					val = list4[list4.Count - 1];
					double num6 = y - val.Y;
					if (!(Math.Sqrt(num5 * num5 + num6 * num6) < 8.0))
					{
						list4.Add(list3[num4]);
					}
				}
				if (list4.Count < 2)
				{
					list4 = list3;
				}
				int num7;
				if (list4.Count < 4)
				{
					num7 = 0;
				}
				else
				{
					val = list4[list4.Count - 1];
					double x2 = val.X;
					val = list4[0];
					double num8 = Math.Pow(x2 - val.X, 2.0);
					val = list4[list4.Count - 1];
					double y2 = val.Y;
					val = list4[0];
					num7 = ((Math.Sqrt(num8 + Math.Pow(y2 - val.Y, 2.0)) < 25.0) ? 1 : 0);
				}
				bool flag = (byte)num7 != 0;
				List<double> list5 = new List<double>();
				List<string> list6 = new List<string>();
				for (int num9 = 0; num9 + 1 < list4.Count; num9++)
				{
					val = list4[num9 + 1];
					double x3 = val.X;
					val = list4[num9];
					double num10 = x3 - val.X;
					val = list4[num9 + 1];
					double y3 = val.Y;
					val = list4[num9];
					double num11 = y3 - val.Y;
					double val2 = Math.Round(Math.Sqrt(num10 * num10 + num11 * num11) / 5.0) * 5.0;
					val2 = Math.Max(20.0, val2);
					list5.Add(val2);
					list6.Add($"{val2:0}");
				}
				string text;
				if (list5.Count == 1)
				{
					text = "01";
				}
				else if (list5.Count == 2)
				{
					text = "02";
				}
				else
				{
					text = ((list5.Count == 3 && !flag) ? "05" : "KXD");
				}
				UniversalBarShapeKind kind = text switch
				{
					"01" => UniversalBarShapeKind.Straight01, 
					"02" => UniversalBarShapeKind.SingleHook02, 
					"05" => UniversalBarShapeKind.DoubleHook05, 
					_ => (!flag) ? UniversalBarShapeKind.PolylineSegments : UniversalBarShapeKind.ClosedPolygonTie, 
				};
				if (!bool_0 && !flag && (list5.Count == 3 || list5.Count == 4))
				{
					val = list4[1];
					double x4 = val.X;
					val = list4[0];
					double num12 = x4 - val.X;
					val = list4[1];
					double y4 = val.Y;
					val = list4[0];
					double num13 = y4 - val.Y;
					double num14 = Math.Max(0.001, Math.Sqrt(num12 * num12 + num13 * num13));
					val = list4[3];
					double x5 = val.X;
					val = list4[2];
					double num15 = x5 - val.X;
					val = list4[3];
					double y5 = val.Y;
					val = list4[2];
					double num16 = y5 - val.Y;
					double num17 = Math.Max(0.001, Math.Sqrt(num15 * num15 + num16 * num16));
					if ((num12 * num15 + num13 * num16) / (num14 * num17) > 0.94)
					{
						if (list5.Count != 3)
						{
							val = list4[4];
							double x6 = val.X;
							val = list4[3];
							double num18 = x6 - val.X;
							val = list4[4];
							double y6 = val.Y;
							val = list4[3];
							double num19 = y6 - val.Y;
							double num20 = Math.Max(0.001, Math.Sqrt(num18 * num18 + num19 * num19));
							if (Math.Abs((num15 * num18 + num16 * num19) / (num17 * num20)) < 0.35)
							{
								text = "CL";
								kind = UniversalBarShapeKind.CrankedTopHook;
							}
						}
						else
						{
							text = "CS";
							kind = UniversalBarShapeKind.CrankedSplice;
						}
					}
				}
				return new UniversalBarShape
				{
					Kind = kind,
					ShapeCode = text,
					IsClosedLoop = flag,
					SegmentPointsMm = list4,
					SegmentLengthsMm = list5,
					SegmentLabels = list6,
					L1Mm = ((list5.Count <= 0) ? double_0 : list5[0]),
					L2Mm = ((list5.Count <= 1) ? 0.0 : list5[1]),
					L3Mm = ((list5.Count <= 2) ? 0.0 : list5[2]),
					L4Mm = ((list5.Count <= 3) ? 0.0 : list5[3]),
					L1Text = ((list6.Count <= 0) ? "" : list6[0]),
					L2Text = ((list6.Count <= 1) ? "" : list6[1]),
					L3Text = ((list6.Count <= 2) ? "" : list6[2]),
					L4Text = ((list6.Count <= 3) ? "" : list6[3]),
					DimSummaryText = string.Join(", ", list6)
				};
			}
			return new UniversalBarShape
			{
				Kind = UniversalBarShapeKind.Straight01,
				ShapeCode = "01",
				L1Mm = double_0,
				L1Text = $"{double_0:0}",
				SegmentPointsMm = new List<Point>
				{
					new Point(0.0, 0.0),
					new Point(double_0, 0.0)
				},
				SegmentLengthsMm = new List<double> { double_0 },
				SegmentLabels = new List<string> { $"{double_0:0}" },
				DimSummaryText = $"B={double_0:0}"
			};
		}
		double num21 = UnitUtils.ConvertFromInternalUnits(list[0].Radius, UnitTypeId.Millimeters);
		double num22 = Math.Round(2.0 * num21);
		return new UniversalBarShape
		{
			Kind = UniversalBarShapeKind.CircularRingT3,
			ShapeCode = "T3",
			DiameterMm = num22,
			HookMm = 80.0,
			L1Mm = num22,
			L2Mm = 80.0,
			L1Text = $"{num22:0}",
			L2Text = "80",
			DimSummaryText = $"D={num22:0} (2x80)"
		};
	}

	private static List<Point> YSEC0FtYcXS(List<XYZ> list_0)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		if (list_0 == null || list_0.Count < 2)
		{
			return list;
		}
		XYZ xYZ = list_0[0];
		XYZ xYZ2 = null;
		double num = 0.0;
		for (int i = 0; i + 1 < list_0.Count; i++)
		{
			XYZ xYZ3 = list_0[i + 1] - list_0[i];
			if (!(xYZ3.GetLength() <= num))
			{
				num = xYZ3.GetLength();
				xYZ2 = xYZ3.Normalize();
			}
		}
		if (xYZ2 == null)
		{
			xYZ2 = XYZ.BasisX;
		}
		XYZ xYZ4 = null;
		double num2 = 0.0;
		foreach (XYZ item in list_0)
		{
			XYZ xYZ5 = item - xYZ;
			XYZ xYZ6 = xYZ5 - xYZ2.Multiply(xYZ5.DotProduct(xYZ2));
			if (xYZ6.GetLength() > num2)
			{
				num2 = xYZ6.GetLength();
				xYZ4 = xYZ6.Normalize();
			}
		}
		if (xYZ4 == null)
		{
			xYZ4 = ((Math.Abs(xYZ2.Z) >= 0.9) ? xYZ2.CrossProduct(XYZ.BasisX).Normalize() : xYZ2.CrossProduct(XYZ.BasisZ).Normalize());
		}
		foreach (XYZ item2 in list_0)
		{
			XYZ xYZ7 = item2 - xYZ;
			double num3 = UnitUtils.ConvertFromInternalUnits(xYZ7.DotProduct(xYZ2), UnitTypeId.Millimeters);
			double num4 = UnitUtils.ConvertFromInternalUnits(xYZ7.DotProduct(xYZ4), UnitTypeId.Millimeters);
			list.Add(new Point(num3, num4));
		}
		return list;
	}

	private static string qDvC0YWPqv7(IList<CircularColumnDrawingPage> ilist_0)
	{
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("; HT Structural - AutoLISP Xuat Ban Ve Cot Tron 2D Chuan Iso_HT");
		stringBuilder.AppendLine("(defun ht-ensure-layer (lyr col ltype / ent)");
		stringBuilder.AppendLine("  (if (not (tblsearch \"LAYER\" lyr))");
		stringBuilder.AppendLine("    (command \"_.-LAYER\" \"_N\" lyr \"_C\" col lyr \"_L\" ltype lyr \"\")");
		stringBuilder.AppendLine("  )");
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine("(defun ht-line (x1 y1 x2 y2 lyr)");
		stringBuilder.AppendLine("  (entmakex (list '(0 . \"LINE\") (cons 8 lyr) (list 10 x1 y1 0.0) (list 11 x2 y2 0.0)))");
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine("(defun ht-circle (cx cy r lyr)");
		stringBuilder.AppendLine("  (entmakex (list '(0 . \"CIRCLE\") (cons 8 lyr) (list 10 cx cy 0.0) (cons 40 r)))");
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine("(defun ht-text (x y h txt lyr alg ang)");
		stringBuilder.AppendLine("  (cond");
		stringBuilder.AppendLine("    ((= alg 1) (entmakex (list '(0 . \"TEXT\") (cons 8 lyr) (list 10 x y 0.0) (list 11 x y 0.0) (cons 40 h) (cons 1 txt) (cons 50 ang) '(72 . 1) '(73 . 2))))");
		stringBuilder.AppendLine("    ((= alg 2) (entmakex (list '(0 . \"TEXT\") (cons 8 lyr) (list 10 x y 0.0) (list 11 x y 0.0) (cons 40 h) (cons 1 txt) (cons 50 ang) '(72 . 2) '(73 . 2))))");
		stringBuilder.AppendLine("    (T (entmakex (list '(0 . \"TEXT\") (cons 8 lyr) (list 10 x y 0.0) (list 11 x y 0.0) (cons 40 h) (cons 1 txt) (cons 50 ang) '(72 . 0) '(73 . 2))))");
		stringBuilder.AppendLine("  )");
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine("(defun ht-dim (x1 y1 x2 y2 dx dy isV txt lyr)");
		stringBuilder.AppendLine("  (setvar \"CLAYER\" lyr)");
		stringBuilder.AppendLine("  (if (= isV 1)");
		stringBuilder.AppendLine("    (command \"_.DIMLINEAR\" (list x1 y1 0.0) (list x2 y2 0.0) \"_T\" txt \"_V\" (list dx (* 0.5 (+ y1 y2)) 0.0))");
		stringBuilder.AppendLine("    (command \"_.DIMLINEAR\" (list x1 y1 0.0) (list x2 y2 0.0) \"_T\" txt \"_H\" (list (* 0.5 (+ x1 x2)) dy 0.0))");
		stringBuilder.AppendLine("  )");
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine("(defun C:HT_DRAW_COT_TRON (/ oldOsm)");
		stringBuilder.AppendLine("  (setq oldOsm (getvar \"OSMODE\"))");
		stringBuilder.AppendLine("  (setvar \"OSMODE\" 0)");
		stringBuilder.AppendLine("  (setvar \"CMDECHO\" 0)");
		stringBuilder.AppendLine("  (ht-ensure-layer \"HT_net thay\" 4 \"Continuous\")");
		stringBuilder.AppendLine("  (ht-ensure-layer \"HT_net khuat\" 9 \"HIDDEN\")");
		stringBuilder.AppendLine("  (ht-ensure-layer \"HT_thep chu\" 1 \"Continuous\")");
		stringBuilder.AppendLine("  (ht-ensure-layer \"HT_thep dai\" 132 \"Continuous\")");
		stringBuilder.AppendLine("  (ht-ensure-layer \"HT_dim\" 8 \"Continuous\")");
		stringBuilder.AppendLine("  (ht-ensure-layer \"HT_text\" 7 \"Continuous\")");
		stringBuilder.AppendLine("  (ht-ensure-layer \"HT_Name\" 140 \"Continuous\")");
		stringBuilder.AppendLine("  (ht-ensure-layer \"HT_Link\" 140 \"Continuous\")");
		stringBuilder.AppendLine("  (ht-ensure-layer \"HT_net khung\" 8 \"Continuous\")");
		stringBuilder.AppendLine("  (ht-ensure-layer \"HT_net manh\" 8 \"Continuous\")");
		stringBuilder.AppendLine("  (ht-ensure-layer \"HT_grid\" 8 \"CENTER\")");
		double num = 0.0;
		foreach (CircularColumnDrawingPage item in ilist_0)
		{
			if (item?.Scene == null)
			{
				continue;
			}
			double num2 = Math.Max(1.0, item.FrameScale);
			double num3 = ((item.OuterWidthMm <= 100.0) ? 420.0 : item.OuterWidthMm) * num2;
			if (item.TitleBlockPreviewLinesScene != null)
			{
				foreach (Tuple<double, double, double, double> item2 in item.TitleBlockPreviewLinesScene)
				{
					if (item2 != null)
					{
						stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  (ht-line {0} {1} {2} {3} \"HT_net khung\")", xgsC2UCuwN5(item2.Item1 + num), xgsC2UCuwN5(item2.Item2), xgsC2UCuwN5(item2.Item3 + num), xgsC2UCuwN5(item2.Item4)));
					}
				}
			}
			foreach (SceneLine line in item.Scene.Lines)
			{
				if (line != null && !line.PLesm6YV1ye)
				{
					stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  (ht-line {0} {1} {2} {3} \"{4}\")", xgsC2UCuwN5(line.X1 + num), xgsC2UCuwN5(line.Y1), xgsC2UCuwN5(line.X2 + num), xgsC2UCuwN5(line.Y2), Esc(line.Layer)));
				}
			}
			foreach (ScenePolyline poly in item.Scene.Polys)
			{
				if (poly != null && !poly.uVismWraRWF && poly.gl8sm2foyLO != null && poly.gl8sm2foyLO.Count >= 2)
				{
					int num4 = ((!poly.kjdsmf7ri0R) ? (poly.gl8sm2foyLO.Count - 1) : poly.gl8sm2foyLO.Count);
					for (int i = 0; i < num4; i++)
					{
						Point val = poly.gl8sm2foyLO[i];
						Point val2 = poly.gl8sm2foyLO[(i + 1) % poly.gl8sm2foyLO.Count];
						stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  (ht-line {0} {1} {2} {3} \"{4}\")", xgsC2UCuwN5(val.X + num), xgsC2UCuwN5(val.Y), xgsC2UCuwN5(val2.X + num), xgsC2UCuwN5(val2.Y), Esc(poly.Layer)));
					}
				}
			}
			foreach (SceneCircle circle in item.Scene.Circles)
			{
				if (circle != null && !circle.DcPsm7lB4LY && !(circle.R <= 0.0))
				{
					stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  (ht-circle {0} {1} {2} \"{3}\")", xgsC2UCuwN5(circle.CX + num), xgsC2UCuwN5(circle.CY), xgsC2UCuwN5(circle.R), Esc(circle.Layer)));
				}
			}
			foreach (SceneLeader leader in item.Scene.Leaders)
			{
				if (leader?.gY6smd5Z7uL != null && leader.gY6smd5Z7uL.Count >= 2)
				{
					for (int j = 0; j + 1 < leader.gY6smd5Z7uL.Count; j++)
					{
						CultureInfo invariantCulture = CultureInfo.InvariantCulture;
						object[] array = new object[5];
						Point val3 = leader.gY6smd5Z7uL[j];
						array[0] = xgsC2UCuwN5(val3.X + num);
						val3 = leader.gY6smd5Z7uL[j];
						array[1] = xgsC2UCuwN5(val3.Y);
						val3 = leader.gY6smd5Z7uL[j + 1];
						array[2] = xgsC2UCuwN5(val3.X + num);
						val3 = leader.gY6smd5Z7uL[j + 1];
						array[3] = xgsC2UCuwN5(val3.Y);
						array[4] = Esc(leader.Layer);
						stringBuilder.AppendLine(string.Format(invariantCulture, "  (ht-line {0} {1} {2} {3} \"{4}\")", array));
					}
				}
			}
			foreach (SceneText text in item.Scene.Texts)
			{
				if (text != null && !text.IbssmKhcXGS && !string.IsNullOrEmpty(text.Text))
				{
					int num5 = (string.Equals(text.Align, "CENTER", StringComparison.OrdinalIgnoreCase) ? 1 : (string.Equals(text.Align, "RIGHT", StringComparison.OrdinalIgnoreCase) ? 2 : 0));
					double double_ = text.omusmaMeFcL * Math.PI / 180.0;
					stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  (ht-text {0} {1} {2} \"{3}\" \"{4}\" {5} {6})", xgsC2UCuwN5(text.X + num), xgsC2UCuwN5(text.Y), xgsC2UCuwN5(text.Height * 0.8), sFqC2sBCUVZ(text.Text), Esc(text.Layer), num5, xgsC2UCuwN5(double_)));
				}
			}
			foreach (SceneDimension dim in item.Scene.Dims)
			{
				if (dim != null)
				{
					int num6 = (string.Equals(dim.Orientation, "V", StringComparison.OrdinalIgnoreCase) ? 1 : 0);
					double double_2 = ((num6 != 1) ? 0.0 : (dim.N0AsmoeEyRh + num));
					double double_3 = ((num6 != 0) ? 0.0 : dim.N0AsmoeEyRh);
					string string_ = ((!string.IsNullOrWhiteSpace(dim.Text)) ? dim.Text : "<>");
					stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  (ht-dim {0} {1} {2} {3} {4} {5} {6} \"{7}\" \"{8}\")", xgsC2UCuwN5(dim.X1 + num), xgsC2UCuwN5(dim.Y1), xgsC2UCuwN5(dim.X2 + num), xgsC2UCuwN5(dim.Y2), xgsC2UCuwN5(double_2), xgsC2UCuwN5(double_3), num6, sFqC2sBCUVZ(string_), Esc(dim.Layer)));
				}
			}
			num += num3 + 50.0 * num2;
		}
		stringBuilder.AppendLine("  (setvar \"OSMODE\" oldOsm)");
		stringBuilder.AppendLine("  (princ \"\\nHT Structural: Hoan tat xuat Cot Tron 2D.\")");
		stringBuilder.AppendLine("  (princ)");
		stringBuilder.AppendLine(")");
		return stringBuilder.ToString();
	}

	private static dynamic nB1C0dRMl8o()
	{
		string[] array = new string[4] { "AutoCAD.Application.25", "AutoCAD.Application.24", "AutoCAD.Application.23", "AutoCAD.Application" };
		foreach (string string_ in array)
		{
			try
			{
				if (KDrC0gntgyR(string_, out var guid_) != 0 || GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk) != 0 || ppunk == null)
				{
					continue;
				}
				return ppunk;
			}
			catch
			{
			}
		}
		Type typeFromProgID = Type.GetTypeFromProgID("AutoCAD.Application");
		if (typeFromProgID != null)
		{
			return Activator.CreateInstance(typeFromProgID);
		}
		return null;
	}

	private static string ResolveIsoHtTemplatePath(object outDir)
	{
		try
		{
			string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
			string[] array = new string[6]
			{
				Path.Combine(text, "Resources", "Template", "Iso_HT.dwg"),
				Path.Combine(text, "Features", "Rebar", "Beam", "Main", "Template", "Iso_HT.dwg"),
				Path.Combine(text, "Template", "Iso_HT.dwg"),
				"f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\Resources\\Template\\Iso_HT.dwg",
				"f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\Features\\Rebar\\Beam\\Main\\Template\\Iso_HT.dwg",
				"F:\\00_APICad\\template\\Iso_HT.dwg"
			};
			foreach (string text2 in array)
			{
				if (File.Exists(text2))
				{
					return text2;
				}
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private static ElementId vFEC0pk9bE6(Document document_0, ElementId elementId_0)
	{
		if (!(elementId_0 != null) || !(elementId_0 != ElementId.InvalidElementId))
		{
			if (document_0 == null)
			{
				return ElementId.InvalidElementId;
			}
			try
			{
				return new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol)).FirstElementId() ?? ElementId.InvalidElementId;
			}
			catch
			{
				return ElementId.InvalidElementId;
			}
		}
		return elementId_0;
	}

	private static HashSet<string> tMxC0tSrm2x(Document document_0)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (document_0 != null)
		{
			foreach (ViewSheet item in new FilteredElementCollector(document_0).OfClass(typeof(ViewSheet)).Cast<ViewSheet>())
			{
				if (item != null && item.IsValidObject && !string.IsNullOrWhiteSpace(item.SheetNumber))
				{
					hashSet.Add(item.SheetNumber.Trim());
				}
			}
			return hashSet;
		}
		return hashSet;
	}

	private static string udAC0zsNKxN(HashSet<string> hashSet_0, string string_0, int int_0)
	{
		string value = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "KC-CT-");
		int num = Math.Max(1, int_0);
		string text;
		while (true)
		{
			text = $"{value}{num:00}";
			if (!hashSet_0.Contains(text))
			{
				break;
			}
			num++;
		}
		hashSet_0.Add(text);
		return text;
	}

	private static string pQCC2VouTpM(object object_1, object object_2)
	{
		string text = ((string)(object_1 ?? string.Empty)).Trim();
		if (!string.IsNullOrEmpty(text))
		{
			char[] array = new char[13]
			{
				'\\', '/', ':', '*', '?', '"', '<', '>', '|', '{',
				'}', '[', ']'
			};
			foreach (char oldChar in array)
			{
				text = text.Replace(oldChar, '_');
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				return (string)object_2;
			}
			return text;
		}
		return (string)object_2;
	}

	private static string Wi7C2nIWb09(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "CotTron";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in string_0)
		{
			stringBuilder.Append((c >= '\u0080') ? '_' : c);
		}
		return stringBuilder.ToString();
	}

	private static string sFqC2sBCUVZ(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		string_0 = string_0.Replace("Ø", "%%c").Replace("ø", "%%c").Replace("±", "%%p")
			.Replace("°", "%%d");
		StringBuilder stringBuilder = new StringBuilder();
		string text = string_0;
		foreach (char c in text)
		{
			if (c != '\\')
			{
				if (c != '"')
				{
					if (c == '\r' || c == '\n')
					{
						stringBuilder.Append(' ');
					}
					else if (c < '\u0080')
					{
						stringBuilder.Append(c);
					}
					else
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\\U+{0:X4}", (int)c);
					}
				}
				else
				{
					stringBuilder.Append("\\\"");
				}
			}
			else
			{
				stringBuilder.Append("\\\\");
			}
		}
		return stringBuilder.ToString();
	}

	private static string eGMC2Hb1UKI(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "";
		}
		if (string_0.IndexOfAny(new char[4] { ',', '"', '\r', '\n' }) >= 0)
		{
			return "\"" + string_0.Replace("\"", "\"\"") + "\"";
		}
		return string_0;
	}

	private static string Esc(object s)
	{
		return ((string)(s ?? string.Empty)).Replace("\\", "\\\\").Replace("\"", "\\\"");
	}

	private static string xgsC2UCuwN5(double double_0)
	{
		if (!double.IsNaN(double_0) && !double.IsInfinity(double_0))
		{
			return double_0.ToString("0.###", CultureInfo.InvariantCulture);
		}
		return "0";
	}

	static CircularColumnDrawingService()
	{
		LbaC2L48dI1 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
		oOeC2ClNPWg = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
	}

	internal static bool LmorpmwAeXUDbiHuef5R()
	{
		return oaehZRwAieY1imWCRVa5 == null;
	}
}
