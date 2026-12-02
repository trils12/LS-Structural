using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D;
using HtStructural.Addin.Services.DraftingExport;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Foundation.MongBang;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class PolylineBeam2DExternalHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private PolylineBeam2DRevitAction FsJeTSB0JR8;

	[CompilerGenerated]
	private PolylineBeamModel GOkeTWpEape;

	[CompilerGenerated]
	private List<PolylineBeamExportRequest> AwreT8nyoQM = new List<PolylineBeamExportRequest>();

	[CompilerGenerated]
	private ScheduleExportRequest knneT5bM6Q3;

	[CompilerGenerated]
	private TitleBlockOption cnyeTuiqfGZ;

	[CompilerGenerated]
	private double qkMeT1ssKOF = 25.0;

	[CompilerGenerated]
	private Window zxkeT7wNNrA;

	[CompilerGenerated]
	private Action<bool> zjmeTORrFjG;

	[CompilerGenerated]
	private Action<List<TitleBlockOption>> NYYeTqjSk4W;

	[CompilerGenerated]
	private Action<bool, string> IyCeTg3vIqP;

	[CompilerGenerated]
	private Action<string> hSMeTakkiYs;

	private static object F833NBQx1gaK9DFIDkLS;

	public PolylineBeam2DRevitAction Action
	{
		[CompilerGenerated]
		get
		{
			return FsJeTSB0JR8;
		}
		[CompilerGenerated]
		set
		{
			FsJeTSB0JR8 = value;
		}
	}

	public PolylineBeamModel TargetGroup
	{
		[CompilerGenerated]
		get
		{
			return GOkeTWpEape;
		}
		[CompilerGenerated]
		set
		{
			GOkeTWpEape = value;
		}
	}

	public List<PolylineBeamExportRequest> ExportRequests
	{
		[CompilerGenerated]
		get
		{
			return AwreT8nyoQM;
		}
		[CompilerGenerated]
		set
		{
			AwreT8nyoQM = value;
		}
	}

	public ScheduleExportRequest ScheduleExportRequest
	{
		[CompilerGenerated]
		get
		{
			return knneT5bM6Q3;
		}
		[CompilerGenerated]
		set
		{
			knneT5bM6Q3 = value;
		}
	}

	public TitleBlockOption ScheduleTitleBlock
	{
		[CompilerGenerated]
		get
		{
			return cnyeTuiqfGZ;
		}
		[CompilerGenerated]
		set
		{
			cnyeTuiqfGZ = value;
		}
	}

	public double ScheduleFrameScale
	{
		[CompilerGenerated]
		get
		{
			return qkMeT1ssKOF;
		}
		[CompilerGenerated]
		set
		{
			qkMeT1ssKOF = value;
		}
	}

	public Window ParentWindow
	{
		[CompilerGenerated]
		get
		{
			return zxkeT7wNNrA;
		}
		[CompilerGenerated]
		set
		{
			zxkeT7wNNrA = value;
		}
	}

	public Action<bool> SetWindowVisibility
	{
		[CompilerGenerated]
		get
		{
			return zjmeTORrFjG;
		}
		[CompilerGenerated]
		set
		{
			zjmeTORrFjG = value;
		}
	}

	public Action<List<TitleBlockOption>> TitleBlocksLoaded
	{
		[CompilerGenerated]
		get
		{
			return NYYeTqjSk4W;
		}
		[CompilerGenerated]
		set
		{
			NYYeTqjSk4W = value;
		}
	}

	public Action<bool, string> PickCompleted
	{
		[CompilerGenerated]
		get
		{
			return IyCeTg3vIqP;
		}
		[CompilerGenerated]
		set
		{
			IyCeTg3vIqP = value;
		}
	}

	public Action<string> ExportCompleted
	{
		[CompilerGenerated]
		get
		{
			return hSMeTakkiYs;
		}
		[CompilerGenerated]
		set
		{
			hSMeTakkiYs = value;
		}
	}

	public string GetName()
	{
		return "HT: Trien khai Dam Mai / Dam Xien / Dam Thang 2D";
	}

	public void Execute(UIApplication uiapplication_0)
	{
		PolylineBeam2DRevitAction action = Action;
		Action = PolylineBeam2DRevitAction.None;
		try
		{
			switch (action)
			{
			case PolylineBeam2DRevitAction.ExportScheduleRevit:
				ss7eTftkCch(uiapplication_0);
				break;
			case PolylineBeam2DRevitAction.Pick2DPath:
				DQgeT0WvYHT(uiapplication_0, 2);
				break;
			case PolylineBeam2DRevitAction.LoadTitleBlocks:
				x1reTXEVR2N(uiapplication_0);
				break;
			case PolylineBeam2DRevitAction.Pick3DBeams:
				DQgeT0WvYHT(uiapplication_0, 3);
				break;
			case PolylineBeam2DRevitAction.ExportRevitDrafting:
				deueT2XeU2E(uiapplication_0);
				break;
			case PolylineBeam2DRevitAction.Pick2DContour:
				DQgeT0WvYHT(uiapplication_0, 1);
				break;
			}
		}
		catch (Exception ex)
		{
			try
			{
				LogHelper.Log("Loi PolylineBeam2DExternalHandler: " + ex);
			}
			catch
			{
			}
			try
			{
				ExportCompleted?.Invoke("Lỗi thực thi Revit API: " + ex.Message);
			}
			catch
			{
			}
		}
	}

	private static void aGGeT6UeRuY(Element element_0, out double double_1, out double double_2)
	{
		double_1 = 420.0;
		double_2 = 297.0;
		if (element_0 == null)
		{
			return;
		}
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.SHEET_WIDTH);
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.SHEET_HEIGHT);
			if (parameter != null && parameter2 != null && parameter.AsDouble() > 0.1 && parameter2.AsDouble() > 0.1)
			{
				double_1 = Math.Max(200.0, Math.Round(parameter.AsDouble() * 304.8));
				double_2 = Math.Max(150.0, Math.Round(parameter2.AsDouble() * 304.8));
			}
		}
		catch
		{
		}
	}

	public static List<TitleBlockOption> s8IeTrxlEmC(Document document_0)
	{
		List<TitleBlockOption> list = new List<TitleBlockOption>();
		if (document_0 == null || document_0.IsFamilyDocument)
		{
			return list;
		}
		try
		{
			List<FamilyInstance> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().Cast<FamilyInstance>()
				.ToList();
			Dictionary<ElementId, FamilyInstance> dictionary = new Dictionary<ElementId, FamilyInstance>();
			Dictionary<ElementId, FamilyInstance> dictionary2 = new Dictionary<ElementId, FamilyInstance>();
			foreach (FamilyInstance item in list2)
			{
				if (item.OwnerViewId != null && item.OwnerViewId != ElementId.InvalidElementId && !dictionary.ContainsKey(item.OwnerViewId))
				{
					dictionary[item.OwnerViewId] = item;
				}
				ElementId typeId = item.GetTypeId();
				if (typeId != null && typeId != ElementId.InvalidElementId && !dictionary2.ContainsKey(typeId))
				{
					dictionary2[typeId] = item;
				}
			}
			foreach (FamilySymbol item2 in (from FamilySymbol s in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType()
				orderby s.FamilyName, s.Name
				select s).ToList())
			{
				double double_ = 420.0;
				double double_2 = 297.0;
				if (dictionary2.TryGetValue(item2.Id, out var value))
				{
					aGGeT6UeRuY(value, out double_, out double_2);
				}
				list.Add(new TitleBlockOption
				{
					TitleBlockSymbolId = item2.Id,
					IsExistingSheet = false,
					FamilyName = (item2.FamilyName ?? "TitleBlock"),
					TypeName = (item2.Name ?? "A3"),
					DisplayName = $"[Khung mới] {item2.FamilyName} : {item2.Name} ({double_:0}×{double_2:0})",
					OuterWidthMm = double_,
					OuterHeightMm = double_2
				});
			}
			foreach (ViewSheet item3 in (from ViewSheet s in new FilteredElementCollector(document_0).OfClass(typeof(ViewSheet))
				where !s.IsTemplate && !s.IsPlaceholder
				select s).OrderBy((ViewSheet s) => s.SheetNumber, StringComparer.OrdinalIgnoreCase).ToList())
			{
				if (!dictionary.TryGetValue(item3.Id, out var value2))
				{
					continue;
				}
				aGGeT6UeRuY(value2, out var double_3, out var double_4);
				TitleBlockOption titleBlockOption2 = new TitleBlockOption
				{
					TitleBlockSymbolId = value2.GetTypeId(),
					SampleSheetId = item3.Id,
					TargetSheetId = item3.Id,
					IsExistingSheet = true,
					ExistingSheetNumber = (item3.SheetNumber ?? ""),
					ExistingSheetName = (item3.Name ?? "")
				};
				FamilySymbol symbol = value2.Symbol;
				object obj;
				if (symbol != null)
				{
					obj = symbol.FamilyName;
					if (obj != null)
					{
						goto IL_0388;
					}
				}
				else
				{
					obj = null;
				}
				obj = "TitleBlock";
				goto IL_0388;
				IL_0388:
				titleBlockOption2.FamilyName = (string)obj;
				titleBlockOption2.TypeName = value2.Name ?? "A3";
				titleBlockOption2.DisplayName = $"[Sheet] {item3.SheetNumber} - {item3.Name} ({double_3:0}×{double_4:0})";
				titleBlockOption2.OuterWidthMm = double_3;
				titleBlockOption2.OuterHeightMm = double_4;
				list.Add(titleBlockOption2);
			}
		}
		catch
		{
		}
		if (list.Count == 0)
		{
			list.Add(new TitleBlockOption
			{
				DisplayName = "Khung A3 chuẩn (420×297 mm)",
				OuterWidthMm = 420.0,
				OuterHeightMm = 297.0
			});
		}
		return list;
	}

	private void x1reTXEVR2N(UIApplication uiapplication_0)
	{
		List<TitleBlockOption> obj = s8IeTrxlEmC(uiapplication_0?.ActiveUIDocument?.Document);
		TitleBlocksLoaded?.Invoke(obj);
	}

	private void DQgeT0WvYHT(UIApplication uiapplication_0, int int_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument == null || TargetGroup == null)
		{
			PickCompleted?.Invoke(arg1: false, "Chưa mở dự án Revit.");
			return;
		}
		bool arg = false;
		string string_ = string.Empty;
		try
		{
			if (ParentWindow != null)
			{
				ParentWindow.Hide();
			}
			SetWindowVisibility?.Invoke(obj: false);
			arg = int_0 switch
			{
				2 => PolylineBeamProfilePicker.us9eRgIqjy6(uIDocument, TargetGroup, out string_), 
				1 => PolylineBeamProfilePicker.wVueRqBj6nE(uIDocument, TargetGroup, out string_), 
				_ => PolylineBeamProfilePicker.vmHeRacZa0b(uIDocument, TargetGroup, out string_), 
			};
		}
		finally
		{
			if (ParentWindow != null)
			{
				ParentWindow.Show();
				ParentWindow.Activate();
			}
			SetWindowVisibility?.Invoke(obj: true);
		}
		PickCompleted?.Invoke(arg, string_);
	}

	private void deueT2XeU2E(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument?.Document != null)
		{
			Document document = uIDocument.Document;
			if (!document.IsFamilyDocument)
			{
				if (ExportRequests != null && ExportRequests.Count != 0)
				{
					List<ViewSheet> source = (from ViewSheet s in new FilteredElementCollector(document).OfClass(typeof(ViewSheet))
						where !s.IsTemplate && !s.IsPlaceholder
						select s).ToList();
					HashSet<string> coIJVEqHq9Y = new HashSet<string>(source.Select((ViewSheet s) => s.SheetNumber), StringComparer.OrdinalIgnoreCase);
					ElementId elementId = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol)).FirstElementId();
					View view = null;
					int num = 0;
					int num2 = 0;
					ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb("", document, "BEAM_POLYLINE");
					if (shopDomainSyncState.RevitSheets == null)
					{
						shopDomainSyncState.RevitSheets = new List<ShopSheetBindingRecord>();
					}
					if (shopDomainSyncState.ExportedComponentNames == null)
					{
						shopDomainSyncState.ExportedComponentNames = new List<string>();
					}
					List<DraftingViewRenamePlan> list = new List<DraftingViewRenamePlan>();
					Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					using (TransactionGroup transactionGroup = new TransactionGroup(document, "HT: Xuất bản vẽ 2D Dầm Mái / Dầm Thang"))
					{
						transactionGroup.Start();
						foreach (PolylineBeamExportRequest exportRequest in ExportRequests)
						{
							if (exportRequest?.Page?.Scene == null)
							{
								continue;
							}
							double num3 = Math.Max(1.0, exportRequest.Page.FrameScale);
							RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(document, num3);
							revitDraftingRenderer.T4ysjDrZVID();
							string StxJVpZBbXI = ShopDrawingNamingHelper.WOFsN9rLANE(exportRequest.BeamName, "DM1");
							string Nl1JVFxJRPK = StxJVpZBbXI;
							string UcjJVYgcUVf = ShopDrawingNamingHelper.iV3sNxxpYwV("BEAM_POLYLINE", StxJVpZBbXI);
							List<string> AuPJVdIIIPi = ShopDrawingNamingHelper.NAfsNcgt2Ur("BEAM_POLYLINE", StxJVpZBbXI);
							ShopSheetBindingRecord shopSheetBindingRecord = shopDomainSyncState.RevitSheets.FirstOrDefault((ShopSheetBindingRecord b) => b != null && !b.IsScheduleSheet && (string.Equals(b.ScheduleComponentKey, Nl1JVFxJRPK, StringComparison.OrdinalIgnoreCase) || (b.Slots != null && b.Slots.Any((ShopSlotBindingRecord s) => s != null && string.Equals(s.ComponentKey, Nl1JVFxJRPK, StringComparison.OrdinalIgnoreCase))) || string.Equals(b.LastAutoViewName, UcjJVYgcUVf, StringComparison.OrdinalIgnoreCase) || AuPJVdIIIPi.Any((string ln) => string.Equals(b.ViewName, ln, StringComparison.OrdinalIgnoreCase))));
							object obj;
							if (!string.IsNullOrWhiteSpace(shopSheetBindingRecord?.LastAutoViewName))
							{
								obj = shopSheetBindingRecord.LastAutoViewName;
							}
							else
							{
								if (shopSheetBindingRecord == null)
								{
									obj = null;
								}
								else
								{
									obj = shopSheetBindingRecord.ViewName;
									if (obj != null)
									{
										goto IL_0248;
									}
								}
								obj = "";
							}
							goto IL_0248;
							IL_0404:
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
										goto IL_043b;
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
							goto IL_043b;
							IL_03c6:
							object obj4;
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
										goto IL_03e4;
									}
								}
								else
								{
									obj5 = null;
								}
								obj5 = "";
							}
							goto IL_03e4;
							IL_043b:
							shopSheetBindingRecord2.SheetName = (string)obj3;
							shopSheetBindingRecord2.FrameScale = num3;
							shopSheetBindingRecord2.Slots = new List<ShopSlotBindingRecord>
							{
								new ShopSlotBindingRecord
								{
									ComponentKey = Nl1JVFxJRPK,
									BaseComponentName = StxJVpZBbXI,
									PageIndex = 0,
									OwnerKey = Nl1JVFxJRPK,
									FrameScale = num3
								}
							};
							ShopSheetBindingRecord shopSheetBindingRecord3 = shopSheetBindingRecord2;
							if (shopSheetBindingRecord != null)
							{
								shopDomainSyncState.RevitSheets.Remove(shopSheetBindingRecord);
							}
							shopDomainSyncState.RevitSheets.Add(shopSheetBindingRecord3);
							string text;
							if (draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject)
							{
								list.Add(new DraftingViewRenamePlan
								{
									View = draftingSheetResult2.View,
									TargetName = UcjJVYgcUVf,
									PreviousAutoName = text,
									Record = shopSheetBindingRecord3
								});
							}
							dictionary[Nl1JVFxJRPK] = StxJVpZBbXI;
							if (!shopDomainSyncState.ExportedComponentNames.Any((string x) => string.Equals(x, StxJVpZBbXI, StringComparison.OrdinalIgnoreCase)))
							{
								shopDomainSyncState.ExportedComponentNames.Add(StxJVpZBbXI);
							}
							continue;
							IL_0248:
							text = (string)obj;
							if (!exportRequest.ViewOnly)
							{
								TitleBlockOption selectedTitleBlock = exportRequest.SelectedTitleBlock;
								ElementId elementId2 = ((selectedTitleBlock != null && selectedTitleBlock.TitleBlockSymbolId != null && selectedTitleBlock.TitleBlockSymbolId != ElementId.InvalidElementId) ? selectedTitleBlock.TitleBlockSymbolId : elementId);
								ViewSheet viewSheet = null;
								if (selectedTitleBlock != null && selectedTitleBlock.IsExistingSheet && selectedTitleBlock.TargetSheetId != null && selectedTitleBlock.TargetSheetId != ElementId.InvalidElementId)
								{
									viewSheet = document.GetElement(selectedTitleBlock.TargetSheetId) as ViewSheet;
								}
								draftingSheetResult2 = ((viewSheet == null && (!(elementId2 != null) || !(elementId2 != ElementId.InvalidElementId))) ? revitDraftingRenderer.awlsjwRqBZK(exportRequest.Page.Scene, UcjJVYgcUVf, null, shopSheetBindingRecord?.ViewUniqueId, bool_0: true, text, bool_1: false, AuPJVdIIIPi) : revitDraftingRenderer.eWhsjh5B7j8(exportRequest.Page.Scene, UcjJVYgcUVf, elementId2, viewSheet, (ViewSheet newSheet) =>
								{
									string text2 = G4meTIhRy9U(coIJVEqHq9Y, "KC-DM");
									try
									{
										newSheet.SheetNumber = text2;
										coIJVEqHq9Y.Add(text2);
									}
									catch
									{
									}
									try
									{
										newSheet.Name = "CHI TIẾT DẦM " + StxJVpZBbXI;
									}
									catch
									{
									}
								}, null, shopSheetBindingRecord?.ViewUniqueId, shopSheetBindingRecord?.SheetUniqueId, bool_0: true, bool_1: true, text, bool_2: false, AuPJVdIIIPi));
							}
							else
							{
								draftingSheetResult2 = revitDraftingRenderer.awlsjwRqBZK(exportRequest.Page.Scene, UcjJVYgcUVf, null, shopSheetBindingRecord?.ViewUniqueId, bool_0: true, text, bool_1: false, AuPJVdIIIPi);
							}
							if (draftingSheetResult2 == null)
							{
								continue;
							}
							if (draftingSheetResult2.View != null)
							{
								num++;
							}
							if (draftingSheetResult2.Sheet != null)
							{
								num2++;
								if (view == null)
								{
									view = draftingSheetResult2.Sheet;
								}
							}
							else if (draftingSheetResult2.View != null && view == null)
							{
								view = draftingSheetResult2.View;
							}
							shopSheetBindingRecord2 = new ShopSheetBindingRecord
							{
								Domain = "BEAM_POLYLINE",
								IsPerComponentView = true,
								IsScheduleSheet = false,
								ScheduleScope = "NONE",
								ScheduleComponentKey = Nl1JVFxJRPK,
								ScheduleComponentName = StxJVpZBbXI,
								LastAutoViewName = UcjJVYgcUVf,
								PageOrder = 0,
								ViewName = ((draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject) ? draftingSheetResult2.View.Name : UcjJVYgcUVf),
								ViewUniqueId = (draftingSheetResult2.ViewUniqueId ?? "")
							};
							if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
							{
								if (shopSheetBindingRecord != null)
								{
									obj4 = shopSheetBindingRecord.SheetUniqueId;
									if (obj4 != null)
									{
										goto IL_03c6;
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
							goto IL_03c6;
							IL_03e4:
							shopSheetBindingRecord2.ViewportUniqueId = (string)obj5;
							if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
							{
								if (shopSheetBindingRecord == null)
								{
									obj2 = null;
								}
								else
								{
									obj2 = shopSheetBindingRecord.SheetNumber;
									if (obj2 != null)
									{
										goto IL_0404;
									}
								}
								obj2 = "";
							}
							else
							{
								obj2 = draftingSheetResult2.Sheet.SheetNumber ?? "";
							}
							goto IL_0404;
						}
						if (list.Count > 0)
						{
							ShopDrawingNamingHelper.NKesNRu2qtE(document, list);
						}
						ShopDrawingNamingHelper.OM3sNJCH1DH(document, shopDomainSyncState, "BEAM_POLYLINE", dictionary);
						ShopDomainSyncService.txQsNhpcOuh("", document, shopDomainSyncState);
						transactionGroup.Assimilate();
					}
					if (view != null)
					{
						try
						{
							uIDocument.ActiveView = view;
						}
						catch
						{
						}
					}
					TitleBlocksLoaded?.Invoke(s8IeTrxlEmC(document));
					string obj7 = ((num2 <= 0) ? $"Đã tạo/cập nhật {num} Drafting View 2D thuần trong Revit (Ctrl+Z để hoàn tác)." : $"Đã tạo/cập nhật {num} Drafting View và dàn vào {num2} Sheet Revit (Ctrl+Z để hoàn tác).");
					ExportCompleted?.Invoke(obj7);
				}
				else
				{
					ExportCompleted?.Invoke("Chưa có dữ liệu trang bản vẽ để xuất.");
				}
			}
			else
			{
				ExportCompleted?.Invoke("Không thể tạo Drafting View / Sheet trong môi trường Family.");
			}
		}
		else
		{
			ExportCompleted?.Invoke("Chưa mở dự án Revit.");
		}
	}

	private void ss7eTftkCch(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (document == null || ScheduleExportRequest == null)
		{
			ExportCompleted?.Invoke("Chưa có dữ liệu yêu cầu xuất bảng thống kê 2D.");
			return;
		}
		ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb("", document, "BEAM_POLYLINE");
		ScheduleExportRequest scheduleExportRequest = ScheduleExportRequest;
		if (scheduleExportRequest.Rows != null)
		{
			foreach (IGrouping<string, RebarScheduleRowItem> item in scheduleExportRequest.Rows.Where((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow && !r.IsSubtotalRow && !string.IsNullOrWhiteSpace(r.CompName)).GroupBy((RebarScheduleRowItem r) => ShopDrawingNamingHelper.WOFsN9rLANE(r.CompName, "DM1"), StringComparer.OrdinalIgnoreCase))
			{
				RebarScheduleRowItem rebarScheduleRowItem = item.First();
				ShopDomainSyncService.mSEsN7Lfwu8(shopDomainSyncState, item.Key, item.Key, rebarScheduleRowItem.StoryName ?? "", Math.Max(1, rebarScheduleRowItem.NumComps), item.ToList());
			}
		}
		TitleBlockOption scheduleTitleBlock = ScheduleTitleBlock;
		ElementId elementId = ((scheduleTitleBlock == null || !(scheduleTitleBlock.TitleBlockSymbolId != null) || !(scheduleTitleBlock.TitleBlockSymbolId != ElementId.InvalidElementId)) ? ElementId.InvalidElementId : scheduleTitleBlock.TitleBlockSymbolId);
		if (scheduleExportRequest.PlaceOnSheet && elementId == ElementId.InvalidElementId)
		{
			elementId = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol)).FirstElementId();
		}
		DraftingExportResult draftingExportResult = RebarSchedule2DExporter.YuXscb2eEVu(new ShopDrawingContext
		{
			Doc = document,
			UiDoc = uIDocument,
			Domain = "BEAM_POLYLINE",
			ConfigFolderPath = "",
			SyncState = shopDomainSyncState,
			FrameScale = Math.Max(15.0, ScheduleFrameScale),
			PaperInnerWidthMm = ((scheduleTitleBlock != null) ? Math.Max(200.0, scheduleTitleBlock.OuterWidthMm - scheduleTitleBlock.PadLeftMm - scheduleTitleBlock.PadRightMm) : 390.0),
			PaperInnerHeightMm = ((scheduleTitleBlock == null) ? 277.0 : Math.Max(150.0, scheduleTitleBlock.OuterHeightMm - scheduleTitleBlock.PadBottomMm - scheduleTitleBlock.PadTopMm)),
			PaperPadLeftMm = (scheduleTitleBlock?.PadLeftMm ?? 20.0),
			PaperPadBottomMm = (scheduleTitleBlock?.PadBottomMm ?? 10.0),
			TitleBlockSymbolId = ((!scheduleExportRequest.PlaceOnSheet) ? ElementId.InvalidElementId : elementId),
			ViewTemplateId = ElementId.InvalidElementId,
			ResolveComponentMark = (string cn) => ShopDrawingNamingHelper.WOFsN9rLANE(cn, "DM1"),
			ResolveComponentKey = (string cn) => ShopDrawingNamingHelper.WOFsN9rLANE(cn, "DM1"),
			OpenResultView = true
		}, scheduleExportRequest);
		TitleBlocksLoaded?.Invoke(s8IeTrxlEmC(document));
		string obj = ((draftingExportResult.ReportLines.Count <= 0) ? (draftingExportResult.Warnings.FirstOrDefault() ?? "Không xuất được bảng thống kê 2D nào.") : $"Đã xuất/cập nhật {draftingExportResult.ReportLines.Count} bảng thống kê thép dầm 2D ({draftingExportResult.TotalElements} đối tượng).");
		ExportCompleted?.Invoke(obj);
	}

	private static string G4meTIhRy9U(HashSet<string> hashSet_0, string string_0)
	{
		for (int i = 1; i < 1000; i++)
		{
			string text = $"{string_0}-{i:00}";
			if (!hashSet_0.Contains(text))
			{
				return text;
			}
		}
		return string_0 + "-" + Guid.NewGuid().ToString("N").Substring(0, 4);
	}

	private static string QVbeTyXmCf2(string string_0)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "DM1");
		char[] array = new char[13]
		{
			'\\', ':', '{', '}', '[', ']', '|', ';', '<', '>',
			'?', '`', '~'
		};
		foreach (char oldChar in array)
		{
			text = text.Replace(oldChar, '-');
		}
		return text;
	}

	internal static bool jPh8ouQx7MkJQxl5luAo()
	{
		return F833NBQx1gaK9DFIDkLS == null;
	}
}
