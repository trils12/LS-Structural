using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Foundation.MongBang;
using HtStructural.Addin.Services.DraftingExport;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public static class MongBangDrawingExporter
{
	private static readonly char[] kaIisvpCc4b;

	private static object XFrbrMwtNs36xFVICjvI;

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID")]
	private static extern int vFuinkuZb8a([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	private static object GetActiveComObject(string progId)
	{
		if (vFuinkuZb8a(progId, out var guid_) != 0)
		{
			throw new COMException("ProgID not found: " + progId);
		}
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public static DraftingSheetResult cTPinAF2c7n(Document document_0, UIDocument uidocument_0, MongBangDetailSheet mongBangDetailSheet_0, MongBangStripModel akwrFHC4PUYRcdoe76H6_0, object object_1, int int_0 = 1)
	{
		if (document_0 == null || document_0.IsFamilyDocument || mongBangDetailSheet_0 == null || mongBangDetailSheet_0.Scene == null)
		{
			return null;
		}
		MongBangExportOptions mongBangExportOptions = (MongBangExportOptions)(object_1 ?? new MongBangExportOptions());
		HashSet<string> hashSet_ = RLMintcloJY(document_0);
		ElementId elementId_ = UEZinz26gZc(document_0, mongBangExportOptions.TitleBlockSymbolId);
		ShopDomainSyncState shopDomainSyncState_ = ShopDomainSyncService.yZXsNGAEnrb(mongBangExportOptions.ConfigFolderPath ?? string.Empty, document_0, "MONG_BANG");
		List<DraftingViewRenamePlan> list = new List<DraftingViewRenamePlan>();
		Dictionary<string, string> idictionary_ = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		DraftingSheetResult draftingSheetResult2 = null;
		using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "HT: Xuat Ban Ve 2D Mong Bang"))
		{
			transactionGroup.Start();
			draftingSheetResult2 = HQSindL4R8O(document_0, mongBangDetailSheet_0, akwrFHC4PUYRcdoe76H6_0, mongBangExportOptions, hashSet_, elementId_, int_0, bool_0: true, shopDomainSyncState_, list, idictionary_);
			if (list.Count > 0)
			{
				ShopDrawingNamingHelper.NKesNRu2qtE(document_0, list);
			}
			ShopDrawingNamingHelper.OM3sNJCH1DH(document_0, shopDomainSyncState_, "MONG_BANG", idictionary_);
			ShopDomainSyncService.txQsNhpcOuh(mongBangExportOptions.ConfigFolderPath ?? string.Empty, document_0, shopDomainSyncState_);
			transactionGroup.Assimilate();
		}
		if (mongBangExportOptions.OpenCreatedView && uidocument_0 != null && draftingSheetResult2 != null)
		{
			View view = (View)(((object)draftingSheetResult2.Sheet) ?? ((object)draftingSheetResult2.View));
			if (view != null && view.IsValidObject)
			{
				try
				{
					uidocument_0.ActiveView = view;
				}
				catch
				{
				}
			}
		}
		return draftingSheetResult2;
	}

	public static List<DraftingSheetResult> scAinFuPVZM(Document document_0, UIDocument uidocument_0, IList<MongBangDetailSheet> ilist_0, MongBangExportOptions hbyF5QinuJgbRbgWXkr1_0)
	{
		List<DraftingSheetResult> list = new List<DraftingSheetResult>();
		if (document_0 == null || document_0.IsFamilyDocument || ilist_0 == null || ilist_0.Count == 0)
		{
			return list;
		}
		MongBangExportOptions mongBangExportOptions = hbyF5QinuJgbRbgWXkr1_0 ?? new MongBangExportOptions();
		List<MongBangDetailSheet> list2 = ilist_0.Where((MongBangDetailSheet p) => p != null && p.Scene != null).ToList();
		if (list2.Count != 0)
		{
			HashSet<string> hashSet_ = RLMintcloJY(document_0);
			ElementId elementId_ = UEZinz26gZc(document_0, mongBangExportOptions.TitleBlockSymbolId);
			bool bool_ = list2.Count == 1;
			View view = null;
			ShopDomainSyncState shopDomainSyncState_ = ShopDomainSyncService.yZXsNGAEnrb(mongBangExportOptions.ConfigFolderPath ?? string.Empty, document_0, "MONG_BANG");
			List<DraftingViewRenamePlan> list3 = new List<DraftingViewRenamePlan>();
			Dictionary<string, string> idictionary_ = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "HT: Xuat Ban Ve 2D Mong Bang"))
			{
				transactionGroup.Start();
				for (int num = 0; num < list2.Count; num++)
				{
					MongBangDetailSheet mongBangDetailSheet2 = list2[num];
					DraftingSheetResult draftingSheetResult2 = HQSindL4R8O(document_0, mongBangDetailSheet2, mongBangDetailSheet2.SourceModel, mongBangExportOptions, hashSet_, elementId_, num + 1, bool_, shopDomainSyncState_, list3, idictionary_);
					if (draftingSheetResult2 == null)
					{
						continue;
					}
					list.Add(draftingSheetResult2);
					if (view == null)
					{
						View view2 = (View)(((object)draftingSheetResult2.Sheet) ?? ((object)draftingSheetResult2.View));
						if (view2 != null && view2.IsValidObject)
						{
							view = view2;
						}
					}
				}
				if (list3.Count > 0)
				{
					ShopDrawingNamingHelper.NKesNRu2qtE(document_0, list3);
				}
				ShopDrawingNamingHelper.OM3sNJCH1DH(document_0, shopDomainSyncState_, "MONG_BANG", idictionary_);
				ShopDomainSyncService.txQsNhpcOuh(mongBangExportOptions.ConfigFolderPath ?? string.Empty, document_0, shopDomainSyncState_);
				transactionGroup.Assimilate();
			}
			if (mongBangExportOptions.OpenCreatedView && uidocument_0 != null && view != null && view.IsValidObject)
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

	public static List<RebarScheduleRowItem> iAGinYI70KT(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, MongBangDetailSheet mongBangDetailSheet_0)
	{
		List<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
		if (mongBangDetailSheet_0?.BbsItems == null || mongBangDetailSheet_0.BbsItems.Count == 0)
		{
			return list;
		}
		MongBangStripModel mongBangStripModel = akwrFHC4PUYRcdoe76H6_0 ?? mongBangDetailSheet_0.SourceModel;
		string string_;
		if (mongBangStripModel != null && !string.IsNullOrWhiteSpace(mongBangStripModel.StripMark))
		{
			string_ = mongBangStripModel.StripMark;
		}
		else
		{
			string_ = ((mongBangStripModel != null && !string.IsNullOrWhiteSpace(mongBangStripModel.ElementName)) ? mongBangStripModel.ElementName : "MB1");
		}
		string text = ShopDrawingNamingHelper.WOFsN9rLANE(string_, "MB1");
		int num = ((mongBangStripModel == null) ? 1 : Math.Max(1, mongBangStripModel.StripCount));
		list.Add(new RebarScheduleRowItem
		{
			IsGroupHeaderRow = true,
			CompName = text,
			StoryName = "MÓNG BĂNG",
			GroupTitle = $"TUYẾN MÓNG: {text} (SL: {num})"
		});
		foreach (MongBangBbsItem bbsItem in mongBangDetailSheet_0.BbsItems)
		{
			if (bbsItem != null)
			{
				string text2 = bbsItem.BarMark.ToString(CultureInfo.InvariantCulture);
				string l1Text = ((bbsItem.SegmentA <= 0.0) ? string.Empty : Math.Round(bbsItem.SegmentA).ToString("0", CultureInfo.InvariantCulture));
				string l2Text = ((bbsItem.SegmentB <= 0.0) ? string.Empty : Math.Round(bbsItem.SegmentB).ToString("0", CultureInfo.InvariantCulture));
				string l3Text = ((bbsItem.SegmentC <= 0.0) ? string.Empty : Math.Round(bbsItem.SegmentC).ToString("0", CultureInfo.InvariantCulture));
				List<double> list2 = new List<double>();
				if (!(bbsItem.SegmentA <= 0.0))
				{
					list2.Add(bbsItem.SegmentA);
				}
				if (!(bbsItem.SegmentB <= 0.0))
				{
					list2.Add(bbsItem.SegmentB);
				}
				if (!(bbsItem.SegmentC <= 0.0))
				{
					list2.Add(bbsItem.SegmentC);
				}
				list.Add(new RebarScheduleRowItem
				{
					CompName = text,
					StoryName = "MÓNG BĂNG",
					BarMark = text2,
					OriginBarMark = text2,
					OriginKey = ShopDomainSyncService.jDOsNQmQaB8(text, "MÓNG BĂNG", text2),
					ShapeCode = RebarShapeFormatter.voDsZ1Ajtcs(bbsItem.ShapeCode ?? "01"),
					DiaMm = Math.Max(6, (int)Math.Round(bbsItem.DiaMm)),
					LengthMm = Math.Max(0.0, Math.Round(bbsItem.LengthMm)),
					NumComps = Math.Max(1, (bbsItem.StripMultiplier <= 0) ? num : bbsItem.StripMultiplier),
					CountPerComp = Math.Max(1, bbsItem.CountPerStrip),
					L1Text = l1Text,
					L2Text = l2Text,
					L3Text = l3Text,
					CustomSegmentLengthsMm = list2
				});
			}
		}
		return list;
	}

	private static DraftingSheetResult HQSindL4R8O(Document document_0, MongBangDetailSheet mongBangDetailSheet_0, MongBangStripModel akwrFHC4PUYRcdoe76H6_0, MongBangExportOptions hbyF5QinuJgbRbgWXkr1_0, HashSet<string> hashSet_0, ElementId elementId_0, int int_0, bool bool_0, ShopDomainSyncState shopDomainSyncState_0, List<DraftingViewRenamePlan> list_0, IDictionary<string, string> idictionary_0)
	{
		if (mongBangDetailSheet_0 == null || mongBangDetailSheet_0.Scene == null)
		{
			return null;
		}
		MongBangStripModel CAdR3LjRijF = akwrFHC4PUYRcdoe76H6_0 ?? mongBangDetailSheet_0.SourceModel;
		string string_;
		if (CAdR3LjRijF != null && !string.IsNullOrWhiteSpace(CAdR3LjRijF.StripMark))
		{
			string_ = CAdR3LjRijF.StripMark;
		}
		else
		{
			string_ = ((CAdR3LjRijF != null && !string.IsNullOrWhiteSpace(CAdR3LjRijF.ElementName)) ? CAdR3LjRijF.ElementName : "MB1");
		}
		string oYuR3U5cAhT = ShopDrawingNamingHelper.WOFsN9rLANE(string_, "MB1");
		string A8gR3Hd9VkX = ((CAdR3LjRijF != null && CAdR3LjRijF.PrimaryHostId > 0L) ? $"HOST:{CAdR3LjRijF.PrimaryHostId}" : ("MARK:" + oYuR3U5cAhT));
		int AWAR3ndWToe = Math.Max(0, mongBangDetailSheet_0.PageIndex - 1);
		string cIIR3lOTaHt = ((mongBangDetailSheet_0.TotalPages <= 1) ? string.Empty : $" - TỜ {mongBangDetailSheet_0.PageIndex}/{mongBangDetailSheet_0.TotalPages}");
		string VXPR3s4XVRx = ((mongBangDetailSheet_0.TotalPages <= 1) ? A8gR3Hd9VkX : $"{A8gR3Hd9VkX}#P{mongBangDetailSheet_0.PageIndex}");
		string text = ShopDrawingNamingHelper.iV3sNxxpYwV("MONG_BANG", oYuR3U5cAhT) + cIIR3lOTaHt;
		string text2 = ((CAdR3LjRijF == null || string.IsNullOrWhiteSpace(CAdR3LjRijF.CustomViewName) || CAdR3LjRijF.CustomViewName.Trim().StartsWith("HT_", StringComparison.OrdinalIgnoreCase)) ? text : kYvisnTdCin(CAdR3LjRijF.CustomViewName + cIIR3lOTaHt, text));
		List<string> list = new List<string> { "HT_TK MONG BANG " + oYuR3U5cAhT + cIIR3lOTaHt };
		if (AWAR3ndWToe == 0)
		{
			list.AddRange(ShopDrawingNamingHelper.NAfsNcgt2Ur("MONG_BANG", oYuR3U5cAhT));
		}
		ShopSheetBindingRecord shopSheetBindingRecord = shopDomainSyncState_0?.RevitSheets?.FirstOrDefault((ShopSheetBindingRecord r) =>
		{
			if (r == null || r.IsScheduleSheet || r.PageOrder != AWAR3ndWToe)
			{
				return false;
			}
			if (string.Equals(r.ScheduleComponentKey, VXPR3s4XVRx, StringComparison.OrdinalIgnoreCase) || string.Equals(r.ScheduleComponentKey, A8gR3Hd9VkX, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return r.Slots != null && r.Slots.Any((ShopSlotBindingRecord s) =>
			{
				if (s == null)
				{
					return false;
				}
				return string.Equals(s.ComponentKey, VXPR3s4XVRx, StringComparison.OrdinalIgnoreCase) || string.Equals(s.ComponentKey, A8gR3Hd9VkX, StringComparison.OrdinalIgnoreCase) || string.Equals(s.BaseComponentName, oYuR3U5cAhT, StringComparison.OrdinalIgnoreCase);
			});
		});
		string text3 = ((shopSheetBindingRecord != null && !string.IsNullOrWhiteSpace(shopSheetBindingRecord.LastAutoViewName)) ? shopSheetBindingRecord.LastAutoViewName : list[0]);
		double num = Math.Max(1.0, mongBangDetailSheet_0.FrameScale);
		RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(document_0, num);
		revitDraftingRenderer.T4ysjDrZVID();
		DrawingScene tmcTvYsmzVDt6gxiuBxi_ = WkXisMIkRv8(mongBangDetailSheet_0.Scene);
		List<ScenePolyline> list2 = ((mongBangDetailSheet_0.Scene.Polys == null) ? new List<ScenePolyline>() : mongBangDetailSheet_0.Scene.Polys.Where((ScenePolyline p) => p != null && !p.uVismWraRWF && XkaismseVYi((string)(object)p)).ToList());
		DraftingSheetResult draftingSheetResult2;
		if (!hbyF5QinuJgbRbgWXkr1_0.CreateSheet)
		{
			draftingSheetResult2 = revitDraftingRenderer.awlsjwRqBZK(tmcTvYsmzVDt6gxiuBxi_, text2, hbyF5QinuJgbRbgWXkr1_0.ViewTemplateId, shopSheetBindingRecord?.ViewUniqueId, bool_0: true, text3, bool_1: false, list);
		}
		else
		{
			ViewSheet viewSheet = null;
			if (bool_0 && hbyF5QinuJgbRbgWXkr1_0.PreferSheetId != null && hbyF5QinuJgbRbgWXkr1_0.PreferSheetId != ElementId.InvalidElementId)
			{
				viewSheet = document_0.GetElement(hbyF5QinuJgbRbgWXkr1_0.PreferSheetId) as ViewSheet;
				if (viewSheet != null && (!viewSheet.IsValidObject || viewSheet.IsTemplate || viewSheet.IsPlaceholder))
				{
					viewSheet = null;
				}
			}
			ElementId elementId = ((hbyF5QinuJgbRbgWXkr1_0.TitleBlockSymbolId != null && hbyF5QinuJgbRbgWXkr1_0.TitleBlockSymbolId != ElementId.InvalidElementId) ? hbyF5QinuJgbRbgWXkr1_0.TitleBlockSymbolId : elementId_0);
			if (elementId == null)
			{
				elementId = ElementId.InvalidElementId;
			}
			draftingSheetResult2 = revitDraftingRenderer.eWhsjh5B7j8(tmcTvYsmzVDt6gxiuBxi_, text2, elementId, viewSheet, (ViewSheet newSheet) =>
			{
				if (newSheet == null)
				{
					return;
				}
				string string_2 = ((CAdR3LjRijF != null) ? CAdR3LjRijF.CustomSheetNumber : string.Empty);
				string sheetNumber = rONisVMlsVA(hashSet_0, string_2, hbyF5QinuJgbRbgWXkr1_0.SheetNumberPrefix, int_0);
				try
				{
					newSheet.SheetNumber = sheetNumber;
				}
				catch
				{
				}
				string name = kYvisnTdCin("CHI TIẾT MÓNG BĂNG " + oYuR3U5cAhT + cIIR3lOTaHt, "CHI TIẾT MÓNG BĂNG");
				try
				{
					newSheet.Name = name;
				}
				catch
				{
				}
			}, hbyF5QinuJgbRbgWXkr1_0.ViewTemplateId, shopSheetBindingRecord?.ViewUniqueId, shopSheetBindingRecord?.SheetUniqueId, bool_0: true, bool_1: true, text3, bool_2: false, list);
		}
		if (draftingSheetResult2 != null && draftingSheetResult2.View != null && list2.Count > 0)
		{
			using Transaction transaction = new Transaction(document_0, "HT: Hatch Be Tong Lot Mong Bang");
			transaction.Start();
			draftingSheetResult2.ElementCount += Gnnis9c8TBZ(document_0, draftingSheetResult2.View, list2);
			transaction.Commit();
		}
		int num2;
		ShopSheetBindingRecord shopSheetBindingRecord2;
		object obj;
		if (draftingSheetResult2 != null && draftingSheetResult2.View != null)
		{
			if (CAdR3LjRijF != null && CAdR3LjRijF.Status != MongBangStripStatus.Rebar3DCreated)
			{
				CAdR3LjRijF.Status = MongBangStripStatus.Exported2D;
			}
			if (mongBangDetailSheet_0.SourceModel != null && mongBangDetailSheet_0.SourceModel != CAdR3LjRijF && mongBangDetailSheet_0.SourceModel.Status != MongBangStripStatus.Rebar3DCreated)
			{
				mongBangDetailSheet_0.SourceModel.Status = MongBangStripStatus.Exported2D;
			}
			if (shopDomainSyncState_0 != null)
			{
				num2 = Math.Max(1, (int)Math.Round(num));
				shopSheetBindingRecord2 = new ShopSheetBindingRecord
				{
					Domain = "MONG_BANG",
					IsPerComponentView = !hbyF5QinuJgbRbgWXkr1_0.CreateSheet,
					IsScheduleSheet = false,
					ScheduleScope = "NONE",
					ScheduleComponentKey = VXPR3s4XVRx,
					ScheduleComponentName = oYuR3U5cAhT,
					LastAutoViewName = text2,
					PageOrder = AWAR3ndWToe,
					ViewName = ((draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject) ? draftingSheetResult2.View.Name : text2),
					ViewUniqueId = (string.IsNullOrWhiteSpace(draftingSheetResult2.ViewUniqueId) ? draftingSheetResult2.View.UniqueId : draftingSheetResult2.ViewUniqueId)
				};
				if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
				{
					if (shopSheetBindingRecord != null)
					{
						obj = shopSheetBindingRecord.SheetUniqueId;
						if (obj != null)
						{
							goto IL_0697;
						}
					}
					else
					{
						obj = null;
					}
					obj = string.Empty;
				}
				else
				{
					obj = draftingSheetResult2.Sheet.UniqueId;
				}
				goto IL_0697;
			}
		}
		goto IL_0a00;
		IL_06b5:
		object obj2;
		shopSheetBindingRecord2.ViewportUniqueId = (string)obj2;
		object obj3;
		if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
		{
			if (shopSheetBindingRecord != null)
			{
				obj3 = shopSheetBindingRecord.SheetNumber;
				if (obj3 != null)
				{
					goto IL_06db;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = string.Empty;
		}
		else
		{
			obj3 = draftingSheetResult2.Sheet.SheetNumber ?? string.Empty;
		}
		goto IL_06db;
		IL_0a00:
		return draftingSheetResult2;
		IL_0697:
		shopSheetBindingRecord2.SheetUniqueId = (string)obj;
		if (!string.IsNullOrWhiteSpace(draftingSheetResult2.ViewportUniqueId))
		{
			obj2 = draftingSheetResult2.ViewportUniqueId;
		}
		else
		{
			if (shopSheetBindingRecord != null)
			{
				obj2 = shopSheetBindingRecord.ViewportUniqueId;
				if (obj2 != null)
				{
					goto IL_06b5;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = string.Empty;
		}
		goto IL_06b5;
		IL_0701:
		object obj4;
		shopSheetBindingRecord2.SheetName = (string)obj4;
		shopSheetBindingRecord2.FrameScale = num2;
		shopSheetBindingRecord2.Slots = new List<ShopSlotBindingRecord>
		{
			new ShopSlotBindingRecord
			{
				ComponentKey = VXPR3s4XVRx,
				BaseComponentName = oYuR3U5cAhT,
				PageIndex = AWAR3ndWToe,
				OwnerKey = A8gR3Hd9VkX,
				FrameScale = num2
			}
		};
		ShopSheetBindingRecord shopSheetBindingRecord3 = shopSheetBindingRecord2;
		if (shopSheetBindingRecord != null)
		{
			shopDomainSyncState_0.RevitSheets.Remove(shopSheetBindingRecord);
		}
		shopDomainSyncState_0.RevitSheets.Add(shopSheetBindingRecord3);
		if (list_0 != null && draftingSheetResult2.View.IsValidObject)
		{
			list_0.Add(new DraftingViewRenamePlan
			{
				View = draftingSheetResult2.View,
				TargetName = text2,
				PreviousAutoName = text3,
				Record = shopSheetBindingRecord3
			});
		}
		if (idictionary_0 != null)
		{
			idictionary_0[A8gR3Hd9VkX] = oYuR3U5cAhT;
			idictionary_0[VXPR3s4XVRx] = oYuR3U5cAhT;
			idictionary_0[oYuR3U5cAhT] = oYuR3U5cAhT;
		}
		if (!shopDomainSyncState_0.ExportedComponentNames.Any((string x) => string.Equals(x, oYuR3U5cAhT, StringComparison.OrdinalIgnoreCase)))
		{
			shopDomainSyncState_0.ExportedComponentNames.Add(oYuR3U5cAhT);
		}
		if (AWAR3ndWToe == 0)
		{
			List<RebarScheduleRowItem> list3 = iAGinYI70KT(CAdR3LjRijF, mongBangDetailSheet_0);
			if (list3.Count > 0)
			{
				ShopDomainSyncService.mSEsN7Lfwu8(shopDomainSyncState_0, A8gR3Hd9VkX, oYuR3U5cAhT, "MÓNG BĂNG", Math.Max(1, (CAdR3LjRijF == null) ? 1 : CAdR3LjRijF.StripCount), list3);
			}
		}
		goto IL_0a00;
		IL_06db:
		shopSheetBindingRecord2.SheetNumber = (string)obj3;
		if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
		{
			if (shopSheetBindingRecord != null)
			{
				obj4 = shopSheetBindingRecord.SheetName;
				if (obj4 != null)
				{
					goto IL_0701;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = string.Empty;
		}
		else
		{
			obj4 = draftingSheetResult2.Sheet.Name ?? string.Empty;
		}
		goto IL_0701;
	}

	private static int tQUinp296MM(DrawingScene drawingScene_0)
	{
		if (drawingScene_0 != null)
		{
			int num = Enumerable.Count(drawingScene_0.Lines, (SceneLine x) => x != null && !x.PLesm6YV1ye);
			int num2 = Enumerable.Count(drawingScene_0.Polys, (ScenePolyline x) => x != null && !x.uVismWraRWF);
			int num3 = Enumerable.Count(drawingScene_0.Circles, (SceneCircle x) => x != null && !x.DcPsm7lB4LY);
			int num4 = Enumerable.Count(drawingScene_0.Texts, (SceneText x) => x != null && !x.IbssmKhcXGS);
			return num + num2 + num3 + num4 + drawingScene_0.Dims.Count + drawingScene_0.Leaders.Count;
		}
		return 0;
	}

	private static HashSet<string> RLMintcloJY(Document document_0)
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

	private static ElementId UEZinz26gZc(Document document_0, ElementId elementId_0)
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

	private static string rONisVMlsVA(HashSet<string> hashSet_0, string string_0, string string_1, int int_0)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_1)) ? string_1.Trim() : "KC-MB-");
		string text2 = kYvisnTdCin(string_0, string.Empty);
		if (string.IsNullOrWhiteSpace(text2) || hashSet_0.Contains(text2))
		{
			if (!string.IsNullOrWhiteSpace(text2) && !string.Equals(text2, text + "01", StringComparison.OrdinalIgnoreCase))
			{
				for (int i = 2; i < 1000; i++)
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", text2, i);
					if (!hashSet_0.Contains(text3))
					{
						hashSet_0.Add(text3);
						return text3;
					}
				}
			}
			int num = Math.Max(1, int_0);
			for (int j = num; j < 10000; j++)
			{
				string text4 = text + j.ToString("00", CultureInfo.InvariantCulture);
				if (!hashSet_0.Contains(text4))
				{
					hashSet_0.Add(text4);
					return text4;
				}
			}
			for (int k = 1; k < num; k++)
			{
				string text5 = text + k.ToString("00", CultureInfo.InvariantCulture);
				if (!hashSet_0.Contains(text5))
				{
					hashSet_0.Add(text5);
					return text5;
				}
			}
			string text6 = text + Guid.NewGuid().ToString("N").Substring(0, 4)
				.ToUpperInvariant();
			hashSet_0.Add(text6);
			return text6;
		}
		hashSet_0.Add(text2);
		return text2;
	}

	private static string kYvisnTdCin(string string_0, object object_1)
	{
		string text = (string)(string.IsNullOrWhiteSpace(string_0) ? object_1 : string_0.Trim());
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		char[] array = kaIisvpCc4b;
		foreach (char oldChar in array)
		{
			text = text.Replace(oldChar, '-');
		}
		while (text.IndexOf("  ", StringComparison.Ordinal) >= 0)
		{
			text = text.Replace("  ", " ");
		}
		text = text.Trim();
		if (text.Length > 112)
		{
			text = text.Substring(0, 112).TrimEnd();
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return (string)object_1;
	}

	public static string X08isslebwG(IList<MongBangDetailSheet> ilist_0, string string_0, IList<DrawingScene> ilist_1 = null)
	{
		List<MongBangDetailSheet> list = ((ilist_0 == null) ? new List<MongBangDetailSheet>() : ilist_0.Where((MongBangDetailSheet p) => p != null && p.Scene != null).ToList());
		if (ilist_1 != null && ilist_1.Count > 0)
		{
			double frameScale = ((list.Count <= 0) ? 35.0 : Math.Max(1.0, list[0].FrameScale));
			double outerWidthMm = ((list.Count > 0 && !(list[0].OuterWidthMm <= 10.0)) ? list[0].OuterWidthMm : 420.0);
			double outerHeightMm = ((list.Count > 0 && !(list[0].OuterHeightMm <= 10.0)) ? list[0].OuterHeightMm : 297.0);
			foreach (DrawingScene item in ilist_1)
			{
				if (item != null)
				{
					list.Add(new MongBangDetailSheet
					{
						Scene = item,
						FrameScale = frameScale,
						OuterWidthMm = outerWidthMm,
						OuterHeightMm = outerHeightMm
					});
				}
			}
		}
		if (list.Count != 0)
		{
			dynamic val = null;
			try
			{
				val = GetActiveComObject("AutoCAD.Application");
			}
			catch
			{
				Type typeFromProgID = Type.GetTypeFromProgID("AutoCAD.Application");
				if (typeFromProgID != null)
				{
					val = Activator.CreateInstance(typeFromProgID);
				}
			}
			if (!((val == null) ? true : false))
			{
				val.Visible = true;
				dynamic val2 = null;
				try
				{
					val2 = val.ActiveDocument;
				}
				catch
				{
				}
				if (val2 == null)
				{
					val2 = val.Documents.Add();
				}
				string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Template");
				Directory.CreateDirectory(text);
				string string_1 = ResolveIsoHtTemplatePath(text);
				string text2 = Path.Combine(text, "ht_mong_bang_2d_export.lsp");
				string text3 = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "Móng băng");
				string contents = bRdisUq0MBq(list, text3, string_1, out var int_);
				File.WriteAllText(text2, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				string text4 = text.Replace("\\", "/");
				string text5 = text2.Replace("\\", "/");
				string text6 = "(setvar \"SECURELOAD\" 0) (if (not (vl-string-search (strcase \"" + text4 + "\") (strcase (getvar \"TRUSTEDPATHS\")))) (setvar \"TRUSTEDPATHS\" (strcat (getvar \"TRUSTEDPATHS\") \";\" \"" + text4 + "\"))) (load \"" + text5 + "\")\n";
				val2.SendCommand(text6);
				return $"Đã xuất {int_} đối tượng ({list.Count} tờ bản vẽ/thống kê móng băng {text3}) sang AutoCAD.";
			}
			return "Không tìm thấy AutoCAD. Vui lòng mở AutoCAD trước khi xuất.";
		}
		return "Chưa có trang bản vẽ hoặc bảng thống kê móng băng để xuất sang AutoCAD.";
	}

	public static string R4aisHs3kd3(IList<DrawingScene> ilist_0, double double_0, string string_0, double double_1 = 420.0, double double_2 = 297.0)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return "Chưa có dữ liệu bảng thống kê tổng hợp móng băng để xuất AutoCAD.";
		}
		double frameScale = Math.Max(1.0, double_0);
		List<MongBangDetailSheet> list = new List<MongBangDetailSheet>();
		foreach (DrawingScene item in ilist_0)
		{
			if (item != null)
			{
				list.Add(new MongBangDetailSheet
				{
					Scene = item,
					FrameScale = frameScale,
					OuterWidthMm = ((double_1 <= 10.0) ? 420.0 : double_1),
					OuterHeightMm = ((double_2 <= 10.0) ? 297.0 : double_2)
				});
			}
		}
		if (list.Count != 0)
		{
			return X08isslebwG(list, (!string.IsNullOrWhiteSpace(string_0)) ? string_0 : "TONG_HOP_TK_MONG_BANG");
		}
		return "Dữ liệu Scene bảng thống kê tổng hợp bị trống.";
	}

	private static string bRdisUq0MBq(IList<MongBangDetailSheet> ilist_0, string string_0, string string_1, out int int_0)
	{
		//IL_0cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d43: Unknown result type (might be due to invalid IL or missing references)
		int_0 = 0;
		double num = Math.Max(1.0, ilist_0[0].FrameScale);
		StringBuilder stringBuilder = new StringBuilder();
		string value = Esc((string_1 ?? string.Empty).Replace("\\", "/"));
		stringBuilder.AppendLine(";; HT STRUCTURAL - MONG BANG 2D SHOP DRAWING EXPORT (ISO_HT.DWG)");
		stringBuilder.AppendLine("(vl-load-com)");
		stringBuilder.AppendLine("(setq *ht_ms* nil)");
		stringBuilder.AppendLine("(setq *ht_doc* nil)");
		stringBuilder.AppendLine("(setq *ht_thep_unit_w* nil)");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(13639, 5, stringBuilder2);
		handler.AppendLiteral("\n(defun _ht_ensure_template (doc / acad ver dbx col_objs sa nm blk blks)\n  (if (and (/= \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\" \"\") (findfile \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\") (or (null (tblsearch \"STYLE\" \"HT_text\")) (null (tblsearch \"BLOCK\" \"HT_block_THEP\"))))\n    (progn\n      (setq acad (vlax-get-acad-object))\n      (setq ver (substr (getvar \"ACADVER\") 1 2))\n      (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad (strcat \"ObjectDBX.AxDbDocument.\" ver))))\n      (if (or (vl-catch-all-error-p dbx) (null dbx))\n        (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad \"ObjectDBX.AxDbDocument\")))\n      )\n      (if (and dbx (not (vl-catch-all-error-p dbx)))\n        (progn\n          (vl-catch-all-apply 'vla-Open (list dbx \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\"))\n          (foreach tbl_getter (list 'vla-get-Linetypes 'vla-get-Layers 'vla-get-TextStyles 'vla-get-DimStyles)\n            (setq col_objs nil)\n            (vlax-for item (vl-catch-all-apply tbl_getter (list dbx))\n              (setq nm (strcase (vla-get-Name item)))\n              (if (and (/= nm \"0\") (/= nm \"DEFPOINTS\") (/= nm \"BYLAYER\") (/= nm \"BYBLOCK\") (/= nm \"CONTINUOUS\") (/= nm \"STANDARD\"))\n                (setq col_objs (cons item col_objs))\n              )\n            )\n            (if col_objs\n              (progn\n                (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\n                (vlax-safearray-fill sa (reverse col_objs))\n                (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vl-catch-all-apply tbl_getter (list doc))))\n              )\n            )\n          )\n          (setq col_objs nil)\n          (setq blks (vl-catch-all-apply 'vla-get-Blocks (list dbx)))\n          (if (and blks (not (vl-catch-all-error-p blks)))\n            (vlax-for blk blks\n              (setq nm (vl-catch-all-apply 'vla-get-Name (list blk)))\n              (if (and nm (not (vl-catch-all-error-p nm)) (/= nm \"\") (/= (substr nm 1 1) \"*\")\n                       (= (vl-catch-all-apply 'vla-get-IsLayout (list blk)) :vlax-false)\n                       (= (vl-catch-all-apply 'vla-get-IsXRef (list blk)) :vlax-false)\n                       (null (tblsearch \"BLOCK\" nm)))\n                (setq col_objs (cons blk col_objs))\n              )\n            )\n          )\n          (if col_objs\n            (progn\n              (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\n              (vlax-safearray-fill sa (reverse col_objs))\n              (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vla-get-Blocks doc)))\n            )\n          )\n          (vl-catch-all-apply 'vlax-release-object (list dbx))\n        )\n      )\n    )\n  )\n)\n\n(defun _ht_ensure_lyr (doc nm col lt / lyr)\n  (if (vl-catch-all-error-p (setq lyr (vl-catch-all-apply 'vla-Item (list (vla-get-Layers doc) nm))))\n    (progn\n      (setq lyr (vla-Add (vla-get-Layers doc) nm))\n      (vl-catch-all-apply 'vla-put-Color (list lyr col))\n      (if (and lt (/= lt \"\"))\n        (progn\n          (vl-catch-all-apply 'vla-Load (list (vla-get-Linetypes doc) lt \"acadiso.lin\"))\n          (vl-catch-all-apply 'vla-put-Linetype (list lyr lt))\n        )\n      )\n    )\n  )\n  lyr\n)\n\n(defun _ht_l (x1 y1 x2 y2 lyr lt / o)\n  (setq o (vla-AddLine *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0)))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (if (and lt (/= lt \"\") (/= (strcase lt) \"SOLID\") (/= (strcase lt) \"CONTINUOUS\"))\n    (progn\n      (vl-catch-all-apply 'vla-Load (list (vla-get-Linetypes *ht_doc*) lt \"acadiso.lin\"))\n      (vl-catch-all-apply 'vla-put-Linetype (list o lt))\n    )\n  )\n  (if (or (= (strcase lyr) \"HT_NET KHUAT\") (= (strcase lyr) \"HT_GRID\") (= (strcase lt) \"HIDDEN\") (= (strcase lt) \"CENTER\"))\n    (vl-catch-all-apply 'vla-put-LinetypeScale (list o ");
		handler.AppendFormatted(QwiisZoZGen(num * 0.8));
		handler.AppendLiteral("))\n  )\n  o\n)\n\n(defun _ht_get_thep_unit_w ( / blkDef ent objName pMin pMax p1 p2 minX minY maxX maxY dx dy w)\n  (if (and *ht_thep_unit_w* (> *ht_thep_unit_w* 1e-4))\n    *ht_thep_unit_w*\n    (progn\n      (setq minX 1e99 minY 1e99 maxX -1e99 maxY -1e99)\n      (if (and *ht_doc* (tblsearch \"BLOCK\" \"HT_block_THEP\"))\n        (progn\n          (setq blkDef (vl-catch-all-apply 'vla-Item (list (vla-get-Blocks *ht_doc*) \"HT_block_THEP\")))\n          (if (and blkDef (not (vl-catch-all-error-p blkDef)))\n            (vlax-for ent blkDef\n              (setq objName (vl-catch-all-apply 'vla-get-ObjectName (list ent)))\n              (setq pMin nil pMax nil)\n              (if (and objName\n                       (not (vl-catch-all-error-p objName))\n                       (/= (strcase objName) \"ACDBATTRIBUTEDEFINITION\")\n                       (not (vl-catch-all-error-p (vl-catch-all-apply 'vla-GetBoundingBox (list ent 'pMin 'pMax))))\n                       pMin\n                       pMax)\n                (progn\n                  (if (= (type pMin) 'VARIANT) (setq pMin (vlax-variant-value pMin)))\n                  (if (= (type pMax) 'VARIANT) (setq pMax (vlax-variant-value pMax)))\n                  (setq p1 (vlax-safearray->list pMin))\n                  (setq p2 (vlax-safearray->list pMax))\n                  (if (< (car p1) minX) (setq minX (car p1)))\n                  (if (< (cadr p1) minY) (setq minY (cadr p1)))\n                  (if (> (car p2) maxX) (setq maxX (car p2)))\n                  (if (> (cadr p2) maxY) (setq maxY (cadr p2)))\n                )\n              )\n            )\n          )\n        )\n      )\n      (setq dx (if (> maxX minX) (- maxX minX) 0.0))\n      (setq dy (if (> maxY minY) (- maxY minY) 0.0))\n      (setq w (max dx dy))\n      (if (<= w 1e-4) (setq w 1.0))\n      (setq *ht_thep_unit_w* w)\n      w\n    )\n  )\n)\n\n(defun _ht_c (cx cy r lyr solid / o h loopSa unitW sc sa coords)\n  (if (and solid lyr (or (= (strcase lyr) \"HT_THEP CHU\") (= (strcase lyr) \"HT_THEPCHU1\")))\n    (if (tblsearch \"BLOCK\" \"HT_block_THEP\")\n      (progn\n        (setq unitW (_ht_get_thep_unit_w))\n        (setq sc (/ (* 2.0 r) unitW))\n        (setq o (vla-InsertBlock *ht_ms* (vlax-3d-point cx cy 0.0) \"HT_block_THEP\" sc sc sc 0.0))\n        (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n      )\n      (progn\n        (setq coords (list (- cx (* 0.5 r)) cy (+ cx (* 0.5 r)) cy))\n        (setq sa (vlax-make-safearray vlax-vbDouble '(0 . 3)))\n        (vlax-safearray-fill sa coords)\n        (setq o (vla-AddLightWeightPolyline *ht_ms* sa))\n        (vl-catch-all-apply 'vla-put-Closed (list o :vlax-true))\n        (vl-catch-all-apply 'vla-SetBulge (list o 0 1.0))\n        (vl-catch-all-apply 'vla-SetBulge (list o 1 1.0))\n        (vl-catch-all-apply 'vla-put-ConstantWidth (list o r))\n        (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n      )\n    )\n    (progn\n      (setq o (vla-AddCircle *ht_ms* (vlax-3d-point cx cy 0.0) r))\n      (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n      (if solid\n        (progn\n          (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* acHatchPatternTypePreDefined \"SOLID\" :vlax-false)))\n          (if (and h (not (vl-catch-all-error-p h)))\n            (progn\n              (vl-catch-all-apply 'vla-put-Layer (list h lyr))\n              (setq loopSa (vlax-make-safearray vlax-vbObject '(0 . 0)))\n              (vlax-safearray-put-element loopSa 0 o)\n              (vl-catch-all-apply 'vla-AppendOuterLoop (list h loopSa))\n              (vl-catch-all-apply 'vla-Evaluate (list h))\n            )\n          )\n        )\n      )\n    )\n  )\n  o\n)\n\n(defun _ht_p (coords bulges closed lyr lt hatchPat patScale hatchCol / sa o h loopSa pair actPat)\n  (setq sa (vlax-make-safearray vlax-vbDouble (cons 0 (1- (length coords)))))\n  (vlax-safearray-fill sa coords)\n  (setq o (vla-AddLightWeightPolyline *ht_ms* sa))\n  (vla-put-Closed o (if closed :vlax-true :vlax-false))\n  (if bulges\n    (foreach pair bulges\n      (vl-catch-all-apply 'vla-SetBulge (list o (car pair) (cdr pair)))\n    )\n  )\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (if (and lt (/= lt \"\") (/= (strcase lt) \"SOLID\") (/= (strcase lt) \"CONTINUOUS\"))\n    (progn\n      (vl-catch-all-apply 'vla-Load (list (vla-get-Linetypes *ht_doc*) lt \"acadiso.lin\"))\n      (vl-catch-all-apply 'vla-put-Linetype (list o lt))\n    )\n  )\n  (if (or (= (strcase lyr) \"HT_NET KHUAT\") (= (strcase lyr) \"HT_GRID\") (= (strcase lt) \"HIDDEN\") (= (strcase lt) \"CENTER\"))\n    (vl-catch-all-apply 'vla-put-LinetypeScale (list o ");
		handler.AppendFormatted(QwiisZoZGen(num * 0.8));
		handler.AppendLiteral("))\n  )\n  (if (and closed hatchPat (/= hatchPat \"\"))\n    (progn\n      (setq actPat hatchPat)\n      (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* acHatchPatternTypePreDefined actPat :vlax-true)))\n      (if (and (or (null h) (vl-catch-all-error-p h)) (= (strcase hatchPat) \"AR-CONC\"))\n        (progn\n          (setq actPat \"ANSI37\")\n          (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* acHatchPatternTypePreDefined actPat :vlax-true)))\n        )\n      )\n      (if (and h (not (vl-catch-all-error-p h)))\n        (progn\n          (vl-catch-all-apply 'vla-put-Layer (list h (if (= (strcase actPat) \"SOLID\") lyr \"HT_Hatch\")))\n          (if (and hatchCol (> hatchCol 0))\n            (vl-catch-all-apply 'vla-put-Color (list h hatchCol))\n          )\n          (if (and (/= (strcase actPat) \"SOLID\") (> patScale 0.0))\n            (progn\n              (vl-catch-all-apply 'vla-put-PatternScale (list h patScale))\n              (vl-catch-all-apply 'vla-SetPattern (list h acHatchPatternTypePreDefined actPat))\n            )\n          )\n          (setq loopSa (vlax-make-safearray vlax-vbObject '(0 . 0)))\n          (vlax-safearray-put-element loopSa 0 o)\n          (vl-catch-all-apply 'vla-AppendOuterLoop (list h loopSa))\n          (vl-catch-all-apply 'vla-Evaluate (list h))\n        )\n      )\n    )\n  )\n  o\n)\n\n(defun _ht_t (txt x y h lyr align angRad / o pt)\n  (setq pt (vlax-3d-point x y 0.0))\n  (setq o (vla-AddText *ht_ms* txt pt h))\n  (if (tblsearch \"STYLE\" \"HT_text\") (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_text\")))\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\n  (cond\n    ((= align \"CENTER\") (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleCenter)))\n    ((= align \"RIGHT\") (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleRight)))\n    (T (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleLeft)))\n  )\n  (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\n  (vl-catch-all-apply 'vla-put-Rotation (list o angRad))\n  (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\n  o\n)\n\n(defun _ht_cfg_dim (o txt sf lfac lyr / )\n  (vl-catch-all-apply 'vla-put-Layer (list o (if (and lyr (/= lyr \"\")) lyr \"HT_dim\")))\n  (cond\n    ((tblsearch \"DIMSTYLE\" \"HT_dim_20\")\n      (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_dim_20\"))\n    )\n    ((tblsearch \"DIMSTYLE\" \"HT_dim_10\")\n      (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_dim_10\"))\n    )\n  )\n  (if (tblsearch \"STYLE\" \"HT_text\")\n    (vl-catch-all-apply 'vla-put-TextStyle (list o \"HT_text\"))\n  )\n  (vl-catch-all-apply 'vla-put-ScaleFactor (list o sf))\n  (if (> lfac 0.0)\n    (vl-catch-all-apply 'vla-put-LinearScaleFactor (list o lfac))\n  )\n  (vl-catch-all-apply 'vla-put-TextHeight (list o 1.8))\n  (vl-catch-all-apply 'vla-put-ArrowheadType (list o acArrowOblique))\n  (vl-catch-all-apply 'vla-put-Arrowhead1Type (list o acArrowOblique))\n  (vl-catch-all-apply 'vla-put-Arrowhead2Type (list o acArrowOblique))\n  (vl-catch-all-apply 'vla-put-ArrowheadSize (list o 1.2))\n  (vl-catch-all-apply 'vla-put-ExtensionLineExtend (list o 1.0))\n  (vl-catch-all-apply 'vla-put-ExtensionLineOffset (list o 0.6))\n  (vl-catch-all-apply 'vla-put-ExtLineFixedLenSuppress (list o :vlax-true))\n  (vl-catch-all-apply 'vla-put-ExtLineFixedLen (list o 2.5))\n  (vl-catch-all-apply 'vla-put-TextGap (list o 0.5))\n  (vl-catch-all-apply 'vla-put-TextInsideAlign (list o :vlax-false))\n  (vl-catch-all-apply 'vla-put-TextOutsideAlign (list o :vlax-false))\n  (vl-catch-all-apply 'vla-put-TextInside (list o :vlax-true))\n  (vl-catch-all-apply 'vla-put-ForceLineInside (list o :vlax-true))\n  (vl-catch-all-apply 'vla-put-VerticalTextPosition (list o acAbove))\n  (vl-catch-all-apply 'vla-put-TextMovement (list o 2))\n  (vl-catch-all-apply 'vla-put-PrimaryUnitsPrecision (list o acDimPrecisionZero))\n  (if (and txt (/= txt \"\"))\n    (vl-catch-all-apply 'vla-put-TextOverride (list o txt))\n    (vl-catch-all-apply 'vla-put-TextOverride (list o \"\"))\n  )\n  o\n)\n\n(defun _ht_d (x1 y1 x2 y2 px py rot txt sf lfac lyr / o)\n  (setq o (vla-AddDimRotated *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0) (vlax-3d-point px py 0.0) rot))\n  (_ht_cfg_dim o txt sf lfac lyr)\n)\n\n(defun _ht_da (x1 y1 x2 y2 px py txt sf lfac lyr / o)\n  (setq o (vla-AddDimAligned *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0) (vlax-3d-point px py 0.0)))\n  (_ht_cfg_dim o txt sf lfac lyr)\n)\n\n(defun _ht_add_leader (pts lyr dst sf / dxf p obj vlaObj)\n  (if (>= (length pts) 2)\n    (progn\n      (setq dxf (list\n        '(0 . \"LEADER\")\n        '(100 . \"AcDbEntity\")\n        (cons 8 lyr)\n        '(100 . \"AcDbLeader\")\n      ))\n      (cond\n        ((and dst (/= dst \"\") (tblsearch \"DIMSTYLE\" dst))\n          (setq dxf (append dxf (list (cons 3 dst))))\n        )\n        ((tblsearch \"DIMSTYLE\" \"HT_dim_20_MT\")\n          (setq dxf (append dxf (list (cons 3 \"HT_dim_20_MT\"))))\n        )\n      )\n      (setq dxf (append dxf (list\n        '(71 . 1)\n        '(72 . 0)\n        '(73 . 3)\n        '(74 . 0)\n        '(75 . 0)\n        (cons 76 (length pts))\n      )))\n      (foreach p pts\n        (setq dxf (append dxf (list (cons 10 (list (car p) (cadr p) 0.0)))))\n      )\n      (setq obj (entmakex dxf))\n      (if obj\n        (progn\n          (setq vlaObj (vlax-ename->vla-object obj))\n          (if (> sf 0.0)\n            (vl-catch-all-apply 'vla-put-ScaleFactor (list vlaObj sf))\n          )\n        )\n      )\n      obj\n    )\n  )\n)\n");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("(defun c:HT_DRAW_MONG_BANG_2D ( / acad doc)");
		stringBuilder.AppendLine("  (setq acad (vlax-get-acad-object))");
		stringBuilder.AppendLine("  (setq doc (vla-get-ActiveDocument acad))");
		stringBuilder.AppendLine("  (setq *ht_doc* doc)");
		stringBuilder.AppendLine("  (setq *ht_thep_unit_w* nil)");
		stringBuilder.AppendLine("  (if (= (getvar \"TILEMODE\") 0) (setvar \"TILEMODE\" 1))");
		stringBuilder.AppendLine("  (setq *ht_ms* (vla-get-ModelSpace doc))");
		stringBuilder.AppendLine("  (setvar \"MEASUREMENT\" 1)");
		stringBuilder.AppendLine("  (vl-catch-all-apply 'setvar (list \"DIMFXLON\" 1))");
		stringBuilder.AppendLine("  (vl-catch-all-apply 'setvar (list \"DIMFXL\" 2.5))");
		stringBuilder.AppendLine("  (_ht_ensure_template doc)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net thay\" 4 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net khuat\" 9 \"HIDDEN\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_thep chu\" 1 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_thepchu1\" 1 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_thep dai\" 220 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_dim\" 8 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_text\" 7 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_Name\" 3 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_Link\" 140 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net khung\" 3 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net manh\" 8 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_manh\" 8 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_grid\" 8 \"CENTER\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_cot\" 7 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_Hatch\" 251 \"\")");
		HashSet<string> hashSet_ = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"HT_net thay", "HT_net khuat", "HT_thep chu", "HT_thepchu1", "HT_thep dai", "HT_dim", "HT_text", "HT_Name", "HT_Link", "HT_net khung",
			"HT_net manh", "HT_manh", "HT_grid", "HT_cot", "HT_Hatch"
		};
		foreach (MongBangDetailSheet item in ilist_0)
		{
			if (item?.Scene == null)
			{
				continue;
			}
			foreach (SceneLine line in item.Scene.Lines)
			{
				if (line != null && !line.PLesm6YV1ye)
				{
					udTisCkN7H9(stringBuilder, hashSet_, line.Layer);
				}
			}
			foreach (ScenePolyline poly in item.Scene.Polys)
			{
				if (poly != null && !poly.uVismWraRWF)
				{
					udTisCkN7H9(stringBuilder, hashSet_, poly.Layer);
				}
			}
			foreach (SceneCircle circle in item.Scene.Circles)
			{
				if (circle != null && !circle.DcPsm7lB4LY)
				{
					udTisCkN7H9(stringBuilder, hashSet_, circle.Layer);
				}
			}
			foreach (SceneText text2 in item.Scene.Texts)
			{
				if (text2 != null && !text2.IbssmKhcXGS)
				{
					udTisCkN7H9(stringBuilder, hashSet_, text2.Layer);
				}
			}
			foreach (SceneDimension dim in item.Scene.Dims)
			{
				udTisCkN7H9(stringBuilder, hashSet_, dim?.Layer);
			}
			foreach (SceneLeader leader in item.Scene.Leaders)
			{
				udTisCkN7H9(stringBuilder, hashSet_, leader?.Layer);
			}
		}
		double num2 = 0.0;
		int num3 = 0;
		foreach (MongBangDetailSheet item2 in ilist_0)
		{
			if (item2?.Scene == null)
			{
				continue;
			}
			double num4 = Math.Max(1.0, item2.FrameScale);
			double num5 = ((item2.OuterWidthMm <= 10.0) ? 420.0 : item2.OuterWidthMm);
			GbTislx64MY(item2, num5 * num4, out var double_, out var double_2);
			double num6 = ((item2.SourceModel == null || !item2.SourceModel.ShowTitleBlock) ? double_2 : Math.Max(num5 * num4, double_2));
			double AILRTAY4L1q = ((num3 != 0) ? (num2 - Math.Min(0.0, double_)) : 0.0);
			Func<double, double> X = (double x) => x + AILRTAY4L1q;
			DrawingScene scene = item2.Scene;
			if (item2.TitleBlockPreviewLinesScene != null)
			{
				foreach (Tuple<double, double, double, double> item3 in item2.TitleBlockPreviewLinesScene)
				{
					if (item3 != null && (Math.Abs(item3.Item1 - item3.Item3) >= 0.001 || !(Math.Abs(item3.Item2 - item3.Item4) < 0.001)))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder4 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(31, 4, stringBuilder2);
						handler.AppendLiteral("  (_ht_l ");
						handler.AppendFormatted(QwiisZoZGen(X(item3.Item1)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(item3.Item2));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(X(item3.Item3)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(item3.Item4));
						handler.AppendLiteral(" \"HT_net khung\" \"\")");
						stringBuilder4.AppendLine(ref handler);
						int_0++;
					}
				}
			}
			if (scene.Polys != null)
			{
				foreach (ScenePolyline poly2 in scene.Polys)
				{
					if (poly2 != null && !poly2.uVismWraRWF && XkaismseVYi((string)(object)poly2) && WffisLjNHcX(stringBuilder, (string)(object)poly2, AILRTAY4L1q, num4))
					{
						int_0++;
					}
				}
			}
			if (scene.Lines != null)
			{
				foreach (SceneLine line2 in scene.Lines)
				{
					if (line2 != null && !line2.PLesm6YV1ye && (Math.Abs(line2.X1 - line2.X2) >= 0.001 || !(Math.Abs(line2.Y1 - line2.Y2) < 0.001)))
					{
						string text = ((!string.IsNullOrWhiteSpace(line2.Layer)) ? line2.Layer : "HT_net thay");
						string s = mnOisimyi69(text, line2.fswsmQdDQEI, line2.Symbol);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder5 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(19, 6, stringBuilder2);
						handler.AppendLiteral("  (_ht_l ");
						handler.AppendFormatted(QwiisZoZGen(X(line2.X1)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(line2.Y1));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(X(line2.X2)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(line2.Y2));
						handler.AppendLiteral(" \"");
						handler.AppendFormatted(Esc(text));
						handler.AppendLiteral("\" \"");
						handler.AppendFormatted(Esc(s));
						handler.AppendLiteral("\")");
						stringBuilder5.AppendLine(ref handler);
						int_0++;
					}
				}
			}
			if (scene.Circles != null)
			{
				foreach (SceneCircle circle2 in scene.Circles)
				{
					if (circle2 != null && !circle2.DcPsm7lB4LY && !(circle2.R < 0.01))
					{
						string s2 = ((!string.IsNullOrWhiteSpace(circle2.Layer)) ? circle2.Layer : "HT_net thay");
						bool flag = !RkkisNpJl2T(circle2.Fill);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder6 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(16, 5, stringBuilder2);
						handler.AppendLiteral("  (_ht_c ");
						handler.AppendFormatted(QwiisZoZGen(X(circle2.CX)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(circle2.CY));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(circle2.R));
						handler.AppendLiteral(" \"");
						handler.AppendFormatted(Esc(s2));
						handler.AppendLiteral("\" ");
						handler.AppendFormatted((!flag) ? "nil" : "T");
						handler.AppendLiteral(")");
						stringBuilder6.AppendLine(ref handler);
						int_0++;
					}
				}
			}
			if (scene.Polys != null)
			{
				foreach (ScenePolyline poly3 in scene.Polys)
				{
					if (poly3 != null && !poly3.uVismWraRWF && !XkaismseVYi((string)(object)poly3) && WffisLjNHcX(stringBuilder, (string)(object)poly3, AILRTAY4L1q, num4))
					{
						int_0++;
					}
				}
			}
			if (scene.Leaders != null)
			{
				foreach (SceneLeader leader2 in scene.Leaders)
				{
					if (leader2 == null || leader2.gY6smd5Z7uL == null || leader2.gY6smd5Z7uL.Count < 2)
					{
						continue;
					}
					List<Point> list = new List<Point>();
					foreach (Point item4 in leader2.gY6smd5Z7uL)
					{
						Point current13 = item4;
						if (list.Count != 0)
						{
							Point val = list[list.Count - 1];
							double num7 = current13.X - val.X;
							double num8 = current13.Y - val.Y;
							if (num7 * num7 + num8 * num8 >= 0.0001)
							{
								list.Add(current13);
							}
						}
						else
						{
							list.Add(current13);
						}
					}
					if (list.Count >= 2)
					{
						string s3 = ((!string.IsNullOrWhiteSpace(leader2.Layer)) ? leader2.Layer : "HT_Link");
						string s4 = ofmisccYTE9(leader2.zvmsmpKLeg6, num4);
						string value2 = string.Join(" ", list.Select((Point p) => $"(list {QwiisZoZGen(X(p.X))} {QwiisZoZGen(p.Y)})"));
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder7 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(33, 4, stringBuilder2);
						handler.AppendLiteral("  (_ht_add_leader (list ");
						handler.AppendFormatted(value2);
						handler.AppendLiteral(") \"");
						handler.AppendFormatted(Esc(s3));
						handler.AppendLiteral("\" \"");
						handler.AppendFormatted(Esc(s4));
						handler.AppendLiteral("\" ");
						handler.AppendFormatted(QwiisZoZGen(num4));
						handler.AppendLiteral(")");
						stringBuilder7.AppendLine(ref handler);
						int_0++;
					}
				}
			}
			if (scene.Dims != null)
			{
				foreach (SceneDimension dim2 in scene.Dims)
				{
					if (dim2 == null)
					{
						continue;
					}
					string s5 = ((!string.IsNullOrWhiteSpace(dim2.Layer)) ? dim2.Layer : "HT_dim");
					double num9 = ((dim2.XYSsmklBOOc <= 1E-06) ? 1.0 : dim2.XYSsmklBOOc);
					if (!string.Equals(dim2.Orientation, "A", StringComparison.OrdinalIgnoreCase))
					{
						bool flag2;
						double num10 = ((!(flag2 = string.Equals(dim2.Orientation, "V", StringComparison.OrdinalIgnoreCase))) ? Math.Abs(dim2.X2 - dim2.X1) : Math.Abs(dim2.Y2 - dim2.Y1));
						if (!(num10 < 0.001))
						{
							string string_2 = (string.IsNullOrWhiteSpace(dim2.Text) ? Math.Round(num10 * num9).ToString("0", CultureInfo.InvariantCulture) : dim2.Text);
							double arg = ((!flag2) ? (0.5 * (dim2.X1 + dim2.X2)) : dim2.N0AsmoeEyRh);
							double double_3 = ((!flag2) ? dim2.N0AsmoeEyRh : (0.5 * (dim2.Y1 + dim2.Y2)));
							double double_4 = ((!flag2) ? 0.0 : (Math.PI / 2.0));
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder8 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(24, 11, stringBuilder2);
							handler.AppendLiteral("  (_ht_d ");
							handler.AppendFormatted(QwiisZoZGen(X(dim2.X1)));
							handler.AppendLiteral(" ");
							handler.AppendFormatted(QwiisZoZGen(dim2.Y1));
							handler.AppendLiteral(" ");
							handler.AppendFormatted(QwiisZoZGen(X(dim2.X2)));
							handler.AppendLiteral(" ");
							handler.AppendFormatted(QwiisZoZGen(dim2.Y2));
							handler.AppendLiteral(" ");
							handler.AppendFormatted(QwiisZoZGen(X(arg)));
							handler.AppendLiteral(" ");
							handler.AppendFormatted(QwiisZoZGen(double_3));
							handler.AppendLiteral(" ");
							handler.AppendFormatted(InwisPP9KQP(double_4));
							handler.AppendLiteral(" \"");
							handler.AppendFormatted(VXVis3qUMyI(string_2));
							handler.AppendLiteral("\" ");
							handler.AppendFormatted(QwiisZoZGen(num4));
							handler.AppendLiteral(" ");
							handler.AppendFormatted(InwisPP9KQP(num9));
							handler.AppendLiteral(" \"");
							handler.AppendFormatted(Esc(s5));
							handler.AppendLiteral("\")");
							stringBuilder8.AppendLine(ref handler);
							int_0++;
						}
						continue;
					}
					double num11 = dim2.X2 - dim2.X1;
					double num12 = dim2.Y2 - dim2.Y1;
					double num13 = Math.Sqrt(num11 * num11 + num12 * num12);
					if (!(num13 < 0.001))
					{
						double num14 = (0.0 - num12) / num13;
						double num15 = num11 / num13;
						double arg2 = 0.5 * (dim2.X1 + dim2.X2) + num14 * dim2.N0AsmoeEyRh;
						double double_5 = 0.5 * (dim2.Y1 + dim2.Y2) + num15 * dim2.N0AsmoeEyRh;
						string string_3 = (string.IsNullOrWhiteSpace(dim2.Text) ? Math.Round(num13 * num9).ToString("0", CultureInfo.InvariantCulture) : dim2.Text);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder9 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(24, 10, stringBuilder2);
						handler.AppendLiteral("  (_ht_da ");
						handler.AppendFormatted(QwiisZoZGen(X(dim2.X1)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(dim2.Y1));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(X(dim2.X2)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(dim2.Y2));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(X(arg2)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(double_5));
						handler.AppendLiteral(" \"");
						handler.AppendFormatted(VXVis3qUMyI(string_3));
						handler.AppendLiteral("\" ");
						handler.AppendFormatted(QwiisZoZGen(num4));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(InwisPP9KQP(num9));
						handler.AppendLiteral(" \"");
						handler.AppendFormatted(Esc(s5));
						handler.AppendLiteral("\")");
						stringBuilder9.AppendLine(ref handler);
						int_0++;
					}
				}
			}
			if (scene.Texts != null)
			{
				foreach (SceneText text3 in scene.Texts)
				{
					if (text3 != null && !text3.IbssmKhcXGS && !string.IsNullOrEmpty(text3.Text))
					{
						string string_4 = ((!text3.Underline) ? string.Empty : "%%U") + text3.Text;
						double double_6 = text3.omusmaMeFcL * Math.PI / 180.0;
						string s6 = ((!string.IsNullOrWhiteSpace(text3.Layer)) ? text3.Layer : "HT_text");
						string s7 = ((!string.IsNullOrWhiteSpace(text3.Align)) ? text3.Align.ToUpperInvariant() : "CENTER");
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder10 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(22, 7, stringBuilder2);
						handler.AppendLiteral("  (_ht_t \"");
						handler.AppendFormatted(VXVis3qUMyI(string_4));
						handler.AppendLiteral("\" ");
						handler.AppendFormatted(QwiisZoZGen(X(text3.X)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(text3.Y));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(QwiisZoZGen(Math.Max(0.1, text3.Height)));
						handler.AppendLiteral(" \"");
						handler.AppendFormatted(Esc(s6));
						handler.AppendLiteral("\" \"");
						handler.AppendFormatted(Esc(s7));
						handler.AppendLiteral("\" ");
						handler.AppendFormatted(InwisPP9KQP(double_6));
						handler.AppendLiteral(")");
						stringBuilder10.AppendLine(ref handler);
						int_0++;
					}
				}
			}
			num2 = AILRTAY4L1q + num6 + 45.0 * num4;
			num3++;
		}
		stringBuilder.AppendLine("  (vl-catch-all-apply 'vla-ZoomExtents (list acad))");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(60, 1, stringBuilder2);
		handler.AppendLiteral("  (princ \"\\n[HT Structural] Da xuat ban ve 2D mong bang ");
		handler.AppendFormatted(Esc(XQNisT6TJv0(string_0)));
		handler.AppendLiteral("\\n\")");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder.AppendLine("  (princ)");
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine("(c:HT_DRAW_MONG_BANG_2D)");
		return stringBuilder.ToString();
	}

	private static bool WffisLjNHcX(StringBuilder stringBuilder_0, string string_0, double double_0, double double_1)
	{
		if (string_0 == null || ((ScenePolyline)(object)string_0).uVismWraRWF || ((ScenePolyline)(object)string_0).gl8sm2foyLO == null || ((ScenePolyline)(object)string_0).gl8sm2foyLO.Count < 2)
		{
			return false;
		}
		string value = string.Join(" ", ((ScenePolyline)(object)string_0).gl8sm2foyLO.Select((Point p) => QwiisZoZGen(p.X + double_0) + " " + QwiisZoZGen(p.Y)));
		string value2 = fD5iseQERIi(((ScenePolyline)(object)string_0).PeIsmy7IOYS, ((ScenePolyline)(object)string_0).gl8sm2foyLO.Count);
		string text = ((!string.IsNullOrWhiteSpace(((ScenePolyline)(object)string_0).Layer)) ? ((ScenePolyline)(object)string_0).Layer : "HT_net thay");
		string s = mnOisimyi69(text, ((ScenePolyline)(object)string_0).JSxsmINC5fp, ((ScenePolyline)(object)string_0).Symbol);
		string text2 = CNrisj4eKxD(string_0);
		double double_2;
		int value3;
		if (!XkaismseVYi(string_0))
		{
			if (!string.Equals(text2, "ANSI31", StringComparison.OrdinalIgnoreCase))
			{
				double_2 = 1.0;
				value3 = 0;
			}
			else
			{
				double_2 = double_1 * 0.6;
				value3 = 0;
			}
		}
		else
		{
			double_2 = Math.Max(0.15, double_1 * 0.08);
			value3 = 251;
		}
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(30, 8, stringBuilder_0);
		handler.AppendLiteral("  (_ht_p (list ");
		handler.AppendFormatted(value);
		handler.AppendLiteral(") ");
		handler.AppendFormatted(value2);
		handler.AppendLiteral(" ");
		handler.AppendFormatted((!((ScenePolyline)(object)string_0).kjdsmf7ri0R) ? "nil" : "T");
		handler.AppendLiteral(" \"");
		handler.AppendFormatted(Esc(text));
		handler.AppendLiteral("\" \"");
		handler.AppendFormatted(Esc(s));
		handler.AppendLiteral("\" \"");
		handler.AppendFormatted(Esc(text2));
		handler.AppendLiteral("\" ");
		handler.AppendFormatted(QwiisZoZGen(double_2));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(value3);
		handler.AppendLiteral(")");
		stringBuilder_0.AppendLine(ref handler);
		return true;
	}

	private static void udTisCkN7H9(StringBuilder stringBuilder_0, HashSet<string> hashSet_0, string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.Trim();
			if (hashSet_0.Add(text))
			{
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder_0);
				handler.AppendLiteral("  (_ht_ensure_lyr doc \"");
				handler.AppendFormatted(Esc(text));
				handler.AppendLiteral("\" 7 \"\")");
				stringBuilder_0.AppendLine(ref handler);
			}
		}
	}

	private static string mnOisimyi69(string string_0, string string_1, bool bool_0)
	{
		string a = (string_0 ?? string.Empty).Trim();
		string text = (string_1 ?? string.Empty).Trim().ToUpperInvariant();
		if (string.Equals(a, "HT_net khuat", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "HT_grid", StringComparison.OrdinalIgnoreCase))
		{
			if (!bool_0 || !(text != "DASHED") || !(text != "CENTER"))
			{
				return string.Empty;
			}
			return "Continuous";
		}
		switch (text)
		{
		case "DASHED":
		case "HIDDEN":
			return "HIDDEN";
		default:
			return string.Empty;
		case "CENTER":
			return "CENTER";
		}
	}

	private static string fD5iseQERIi(List<KeyValuePair<int, double>> list_0, int int_0)
	{
		if (list_0 == null || list_0.Count == 0 || int_0 < 2)
		{
			return "nil";
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, double> item in list_0)
		{
			if (item.Key >= 0 && item.Key < int_0 && Math.Abs(item.Value) > 1E-06 && !double.IsNaN(item.Value) && !double.IsInfinity(item.Value))
			{
				list.Add(string.Format(CultureInfo.InvariantCulture, "(cons {0} {1})", item.Key, InwisPP9KQP(item.Value)));
			}
		}
		if (list.Count != 0)
		{
			return "(list " + string.Join(" ", list) + ")";
		}
		return "nil";
	}

	private static void GbTislx64MY(MongBangDetailSheet mongBangDetailSheet_0, double double_0, out double double_1, out double double_2)
	{
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		double_1 = double.MaxValue;
		double_2 = double.MinValue;
		double num = Math.Max(1.0, mongBangDetailSheet_0?.FrameScale ?? 25.0);
		if (mongBangDetailSheet_0?.TitleBlockPreviewLinesScene != null)
		{
			foreach (Tuple<double, double, double, double> item in mongBangDetailSheet_0.TitleBlockPreviewLinesScene)
			{
				if (item != null)
				{
					if (!(item.Item1 >= double_1))
					{
						double_1 = item.Item1;
					}
					if (!(item.Item3 >= double_1))
					{
						double_1 = item.Item3;
					}
					if (!(item.Item1 <= double_2))
					{
						double_2 = item.Item1;
					}
					if (item.Item3 > double_2)
					{
						double_2 = item.Item3;
					}
				}
			}
		}
		DrawingScene drawingScene = mongBangDetailSheet_0?.Scene;
		if (drawingScene != null)
		{
			if (drawingScene.Lines != null)
			{
				foreach (SceneLine line in drawingScene.Lines)
				{
					if (line != null && !line.PLesm6YV1ye)
					{
						if (!(line.X1 >= double_1))
						{
							double_1 = line.X1;
						}
						if (!(line.X2 >= double_1))
						{
							double_1 = line.X2;
						}
						if (!(line.X1 <= double_2))
						{
							double_2 = line.X1;
						}
						if (line.X2 > double_2)
						{
							double_2 = line.X2;
						}
					}
				}
			}
			if (drawingScene.Polys != null)
			{
				foreach (ScenePolyline poly in drawingScene.Polys)
				{
					if (poly == null || poly.uVismWraRWF || poly.gl8sm2foyLO == null)
					{
						continue;
					}
					foreach (Point item2 in poly.gl8sm2foyLO)
					{
						Point current4 = item2;
						if (!(current4.X >= double_1))
						{
							double_1 = current4.X;
						}
						if (current4.X > double_2)
						{
							double_2 = current4.X;
						}
					}
				}
			}
			if (drawingScene.Circles != null)
			{
				foreach (SceneCircle circle in drawingScene.Circles)
				{
					if (circle != null && !circle.DcPsm7lB4LY)
					{
						if (!(circle.CX - circle.R >= double_1))
						{
							double_1 = circle.CX - circle.R;
						}
						if (circle.CX + circle.R > double_2)
						{
							double_2 = circle.CX + circle.R;
						}
					}
				}
			}
			if (drawingScene.Dims != null)
			{
				foreach (SceneDimension dim in drawingScene.Dims)
				{
					if (dim != null)
					{
						double num2 = Math.Min(dim.X1, dim.X2);
						double num3 = Math.Max(dim.X1, dim.X2);
						if (string.Equals(dim.Orientation, "V", StringComparison.OrdinalIgnoreCase))
						{
							num2 = Math.Min(num2, dim.N0AsmoeEyRh - 2.8 * num);
							num3 = Math.Max(num3, dim.N0AsmoeEyRh + 1.5 * num);
						}
						if (!(num2 >= double_1))
						{
							double_1 = num2;
						}
						if (num3 > double_2)
						{
							double_2 = num3;
						}
					}
				}
			}
			if (drawingScene.Texts != null)
			{
				foreach (SceneText text in drawingScene.Texts)
				{
					if (text != null && !text.IbssmKhcXGS && !string.IsNullOrEmpty(text.Text))
					{
						double num4 = (double)text.Text.Length * text.Height * 0.62;
						double num5;
						if (string.Equals(text.Align, "LEFT", StringComparison.OrdinalIgnoreCase))
						{
							num5 = text.X;
						}
						else
						{
							num5 = ((!string.Equals(text.Align, "RIGHT", StringComparison.OrdinalIgnoreCase)) ? (text.X - 0.5 * num4) : (text.X - num4));
						}
						if (num5 < double_1)
						{
							double_1 = num5;
						}
						if (num5 + num4 > double_2)
						{
							double_2 = num5 + num4;
						}
					}
				}
			}
		}
		if (double_1 > double_2)
		{
			double_1 = 0.0;
			double_2 = double_0;
		}
	}

	private static DrawingScene WkXisMIkRv8(DrawingScene drawingScene_0)
	{
		DrawingScene drawingScene = new DrawingScene();
		if (drawingScene_0 != null)
		{
			if (drawingScene_0.Lines != null)
			{
				foreach (SceneLine line in drawingScene_0.Lines)
				{
					if (line != null && !line.PLesm6YV1ye)
					{
						drawingScene.Lines.Add(line);
					}
				}
			}
			if (drawingScene_0.Polys != null)
			{
				foreach (ScenePolyline poly in drawingScene_0.Polys)
				{
					if (poly != null && !poly.uVismWraRWF && !XkaismseVYi((string)(object)poly))
					{
						drawingScene.Polys.Add(poly);
					}
				}
			}
			if (drawingScene_0.Circles != null)
			{
				foreach (SceneCircle circle in drawingScene_0.Circles)
				{
					if (circle != null && !circle.DcPsm7lB4LY)
					{
						drawingScene.Circles.Add(circle);
					}
				}
			}
			if (drawingScene_0.Texts != null)
			{
				foreach (SceneText text in drawingScene_0.Texts)
				{
					if (text != null && !text.IbssmKhcXGS)
					{
						drawingScene.Texts.Add(text);
					}
				}
			}
			if (drawingScene_0.Dims != null)
			{
				foreach (SceneDimension dim in drawingScene_0.Dims)
				{
					if (dim != null)
					{
						drawingScene.Dims.Add(dim);
					}
				}
			}
			if (drawingScene_0.Leaders != null)
			{
				foreach (SceneLeader leader in drawingScene_0.Leaders)
				{
					if (leader != null)
					{
						drawingScene.Leaders.Add(leader);
					}
				}
			}
			return drawingScene;
		}
		return drawingScene;
	}

	private static int Gnnis9c8TBZ(Document document_0, object object_1, IList<ScenePolyline> ilist_0)
	{
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		if (document_0 == null || object_1 == null || ilist_0 == null || ilist_0.Count == 0)
		{
			return 0;
		}
		ElementId elementId = wnaisxPfxtD(document_0);
		if (elementId == null || elementId == ElementId.InvalidElementId)
		{
			return 0;
		}
		GraphicsStyle graphicsStyle = null;
		try
		{
			Category category = document_0.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
			if (category != null && category.SubCategories != null)
			{
				foreach (Category subCategory in category.SubCategories)
				{
					if (subCategory != null)
					{
						if (string.Equals(subCategory.Name, "HT_net manh", StringComparison.OrdinalIgnoreCase))
						{
							graphicsStyle = subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
							break;
						}
						if (graphicsStyle == null && string.Equals(subCategory.Name, "Thin Lines", StringComparison.OrdinalIgnoreCase))
						{
							graphicsStyle = subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
						}
					}
				}
			}
		}
		catch
		{
		}
		double shortCurveTolerance = document_0.Application.ShortCurveTolerance;
		int num = 0;
		List<ElementId> list = new List<ElementId>();
		foreach (ScenePolyline item in ilist_0)
		{
			if (item == null || !item.kjdsmf7ri0R || item.gl8sm2foyLO == null || item.gl8sm2foyLO.Count < 3)
			{
				continue;
			}
			try
			{
				List<Curve> list2 = new List<Curve>();
				for (int i = 0; i < item.gl8sm2foyLO.Count; i++)
				{
					Point val = item.gl8sm2foyLO[i];
					Point val2 = item.gl8sm2foyLO[(i + 1) % item.gl8sm2foyLO.Count];
					XYZ xYZ = new XYZ(val.X / 304.8, val.Y / 304.8, 0.0);
					XYZ xYZ2 = new XYZ(val2.X / 304.8, val2.Y / 304.8, 0.0);
					if (!(xYZ.DistanceTo(xYZ2) < shortCurveTolerance))
					{
						list2.Add(Line.CreateBound(xYZ, xYZ2));
					}
				}
				if (list2.Count < 3)
				{
					continue;
				}
				CurveLoop curveLoop = CurveLoop.Create(list2);
				if (curveLoop.IsOpen())
				{
					continue;
				}
				FilledRegion filledRegion = FilledRegion.Create(document_0, elementId, ((Element)object_1).Id, new List<CurveLoop> { curveLoop });
				if (filledRegion == null)
				{
					continue;
				}
				string object_2 = (string.IsNullOrWhiteSpace(item.pFcsmSeRDuS) ? "LEAN_CONC" : item.pFcsmSeRDuS);
				ShopDomainSyncService.BKSsN6gBfAm(filledRegion, object_2);
				if (graphicsStyle != null)
				{
					try
					{
						filledRegion.SetLineStyleId(graphicsStyle.Id);
					}
					catch
					{
					}
				}
				list.Add(filledRegion.Id);
				num++;
			}
			catch
			{
			}
		}
		if (list.Count > 0)
		{
			try
			{
				DetailElementOrderUtils.SendToBack(document_0, (View)object_1, list);
			}
			catch
			{
			}
		}
		return num;
	}

	private static ElementId wnaisxPfxtD(Document document_0)
	{
		if (document_0 != null)
		{
			List<FilledRegionType> list = new FilteredElementCollector(document_0).OfClass(typeof(FilledRegionType)).Cast<FilledRegionType>().ToList();
			FilledRegionType filledRegionType = list.FirstOrDefault((FilledRegionType x) => string.Equals(x.Name, "HT_Hatch_BeTongLot", StringComparison.OrdinalIgnoreCase));
			if (filledRegionType != null)
			{
				return filledRegionType.Id;
			}
			if (list.Count == 0)
			{
				return ElementId.InvalidElementId;
			}
			try
			{
				List<FillPatternElement> list2 = new FilteredElementCollector(document_0).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().ToList();
				FillPatternElement fillPatternElement = null;
				string[] array = new string[8] { "AR-CONC", "CONCRETE", "BÊ TÔNG", "BE TÔNG", "BE TONG", "SAND", "STIPPLE", "HT_Pat_BeTongLot" };
				foreach (string value in array)
				{
					foreach (FillPatternElement item in list2)
					{
						using FillPattern fillPattern = item.GetFillPattern();
						if (fillPattern == null || fillPattern.IsSolidFill || fillPattern.Target != FillPatternTarget.Drafting || (item.Name ?? string.Empty).IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0)
						{
							continue;
						}
						fillPatternElement = item;
						break;
					}
					if (fillPatternElement != null)
					{
						break;
					}
				}
				if (fillPatternElement == null)
				{
					using FillPattern fillPattern2 = new FillPattern("HT_Pat_BeTongLot", FillPatternTarget.Drafting, FillPatternHostOrientation.ToView, -Math.PI / 4.0, 5.0 / 762.0);
					fillPatternElement = FillPatternElement.Create(document_0, fillPattern2);
				}
				if (list[0].Duplicate("HT_Hatch_BeTongLot") is FilledRegionType filledRegionType2 && fillPatternElement != null)
				{
					filledRegionType2.ForegroundPatternId = fillPatternElement.Id;
					filledRegionType2.ForegroundPatternColor = new Autodesk.Revit.DB.Color(115, 115, 115);
					filledRegionType2.BackgroundPatternId = ElementId.InvalidElementId;
					filledRegionType2.IsMasking = false;
					filledRegionType2.LineWeight = 1;
					return filledRegionType2.Id;
				}
			}
			catch
			{
			}
			return ElementId.InvalidElementId;
		}
		return ElementId.InvalidElementId;
	}

	private static bool XkaismseVYi(string string_0)
	{
		if (string_0 == null || !((ScenePolyline)(object)string_0).kjdsmf7ri0R)
		{
			return false;
		}
		string a = (((ScenePolyline)(object)string_0).Fill ?? string.Empty).Trim();
		if (!string.Equals(a, "#1C2128", StringComparison.OrdinalIgnoreCase) && !string.Equals(a, "LEAN", StringComparison.OrdinalIgnoreCase) && !string.Equals(a, "HATCH_CONCRETE", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(a, "HATCH_BRICK", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static string CNrisj4eKxD(string string_0)
	{
		if (string_0 == null || !((ScenePolyline)(object)string_0).kjdsmf7ri0R)
		{
			return string.Empty;
		}
		if (XkaismseVYi(string_0))
		{
			return "AR-CONC";
		}
		if (RkkisNpJl2T((((ScenePolyline)(object)string_0).Fill ?? string.Empty).Trim()))
		{
			if (!((ScenePolyline)(object)string_0).Symbol || (((ScenePolyline)(object)string_0).Layer ?? string.Empty).IndexOf("Name", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return string.Empty;
			}
			return "SOLID";
		}
		return "SOLID";
	}

	private static bool RkkisNpJl2T(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return true;
		}
		string text = string_0.Trim();
		if (string.Equals(text, "NONE", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "TRANSPARENT", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "HATCH_CONCRETE", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "#181B20", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "#242A30", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "#14151B", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "#1A1D24", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "#1C2128", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		try
		{
			System.Windows.Media.Color color = (System.Windows.Media.Color)ColorConverter.ConvertFromString(text);
			double num = (0.2126 * (double)(int)color.R + 0.7152 * (double)(int)color.G + 0.0722 * (double)(int)color.B) / 255.0;
			return color.A < 40 || num < 0.22;
		}
		catch
		{
			return true;
		}
	}

	private static string ofmisccYTE9(string string_0, double double_0)
	{
		string text = (string_0 ?? string.Empty).Trim();
		if (!text.StartsWith("HT_dim", StringComparison.OrdinalIgnoreCase))
		{
			int[] array = new int[20]
			{
				10, 15, 20, 25, 30, 40, 50, 70, 75, 80,
				90, 100, 120, 125, 130, 140, 150, 200, 250, 300
			};
			int num = 20;
			double num2 = double.MaxValue;
			int[] array2 = array;
			foreach (int num3 in array2)
			{
				double num4 = Math.Abs((double)num3 - double_0);
				if (!(num4 >= num2))
				{
					num2 = num4;
					num = num3;
				}
			}
			return string.Format(arg1: (!string.Equals(text, "_R", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "R", StringComparison.OrdinalIgnoreCase)) ? ((!string.Equals(text, "_T", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "T", StringComparison.OrdinalIgnoreCase)) ? ((!string.Equals(text, "_MT", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "MT", StringComparison.OrdinalIgnoreCase)) ? (string.IsNullOrEmpty(text) ? "_MT" : ((!text.StartsWith("_", StringComparison.Ordinal)) ? ("_" + text) : text)) : "_MT") : "_T") : "_R", provider: CultureInfo.InvariantCulture, format: "HT_dim_{0}{1}", arg0: num);
		}
		return text;
	}

	private static string ResolveIsoHtTemplatePath(string outDir)
	{
		try
		{
			string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
			string[] array = new string[8]
			{
				Path.Combine(text, "Resources", "Template", "Iso_HT.dwg"),
				Path.Combine(text, "Features", "Rebar", "Beam", "Main", "Template", "Iso_HT.dwg"),
				Path.Combine(text, "Template", "Iso_HT.dwg"),
				Path.Combine(text, "Iso_HT.dwg"),
				"f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\Resources\\Template\\Iso_HT.dwg",
				"f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\Features\\Rebar\\Beam\\Main\\Template\\Iso_HT.dwg",
				"F:\\00_APICad\\template\\Iso_HT.dwg",
				"f:\\00_APICad\\template\\Iso_HT.dwg"
			};
			foreach (string text2 in array)
			{
				if (File.Exists(text2))
				{
					return text2;
				}
			}
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string text3 = executingAssembly.GetManifestResourceNames().FirstOrDefault((string n) => n.EndsWith("Iso_HT.dwg", StringComparison.OrdinalIgnoreCase));
			if (!string.IsNullOrEmpty(text3) && !string.IsNullOrWhiteSpace(outDir))
			{
				string text4 = Path.Combine(outDir, "Iso_HT.dwg");
				if (!File.Exists(text4))
				{
					using Stream stream = executingAssembly.GetManifestResourceStream(text3);
					if (stream != null)
					{
						using FileStream destination = File.Create(text4);
						stream.CopyTo(destination);
					}
				}
				if (File.Exists(text4))
				{
					return text4;
				}
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private static string XQNisT6TJv0(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in string_0)
			{
				stringBuilder.Append((c < '\u0080') ? c : '_');
			}
			return stringBuilder.ToString();
		}
		return "MONG_BANG";
	}

	private static string VXVis3qUMyI(string string_0)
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
					else if (c >= '\u0080')
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\\U+{0:X4}", (int)c);
					}
					else
					{
						stringBuilder.Append(c);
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

	private static string Esc(object s)
	{
		return ((string)(s ?? string.Empty)).Replace("\\", "\\\\").Replace("\"", "\\\"");
	}

	private static string QwiisZoZGen(double double_0)
	{
		if (double.IsNaN(double_0) || double.IsInfinity(double_0))
		{
			return "0";
		}
		return double_0.ToString("0.###", CultureInfo.InvariantCulture);
	}

	private static string InwisPP9KQP(double double_0)
	{
		if (double.IsNaN(double_0) || double.IsInfinity(double_0))
		{
			return "0";
		}
		return double_0.ToString("0.######", CultureInfo.InvariantCulture);
	}

	public static string cQCisRAXAXD(IList<MongBangDetailSheet> ilist_0, string string_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return "Chưa có dữ liệu thống kê cốt thép để xuất CSV.";
		}
		List<MongBangDetailSheet> list = ilist_0.Where((MongBangDetailSheet p) => p != null).ToList();
		if (list.Count != 0)
		{
			string text = string_0;
			if (!string.IsNullOrWhiteSpace(text))
			{
				string directoryName = Path.GetDirectoryName(text);
				if (!string.IsNullOrWhiteSpace(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
			}
			else
			{
				string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Exports");
				Directory.CreateDirectory(text2);
				text = Path.Combine(text2, $"MongBang_BBS_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
			}
			StringBuilder stringBuilder = new StringBuilder();
			msDisD6FjaG(stringBuilder, "BẢNG THỐNG KÊ CỐT THÉP MÓNG BĂNG (BBS)");
			msDisD6FjaG(stringBuilder, "Tuyến Móng (StripMark)", "Số Hiệu (BarMark)", "Hạng Mục (RoleName)", "Mã Hình Dạng (ShapeCode)", "Đường Kính", "ĐK (mm)", "Đoạn A (mm)", "Đoạn B (mm)", "Đoạn C (mm)", "Chiều Dài 1 Thanh (mm)", "SL / 1 Móng", "Số Lượng Móng", "Tổng Số Thanh", "Tổng Chiều Dài (m)", "Khối Lượng Đơn Vị (kg/m)", "Tổng Khối Lượng (kg)");
			int num = 0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			foreach (MongBangDetailSheet item in list)
			{
				MongBangStripModel sourceModel = item.SourceModel;
				string text3;
				if (sourceModel != null && !string.IsNullOrWhiteSpace(sourceModel.StripMark))
				{
					text3 = sourceModel.StripMark.Trim();
				}
				else
				{
					text3 = ((sourceModel != null && !string.IsNullOrWhiteSpace(sourceModel.ElementName)) ? sourceModel.ElementName.Trim() : "MB");
				}
				if (item.BbsItems == null)
				{
					continue;
				}
				foreach (MongBangBbsItem bbsItem in item.BbsItems)
				{
					if (bbsItem != null)
					{
						msDisD6FjaG(stringBuilder, text3, bbsItem.BarMark.ToString(CultureInfo.InvariantCulture), bbsItem.RoleName ?? string.Empty, bbsItem.ShapeCode ?? string.Empty, bbsItem.Diameter ?? string.Empty, qDuisJrl6Kt(bbsItem.DiaMm, "0.##"), qDuisJrl6Kt(bbsItem.SegmentA, "0.#"), qDuisJrl6Kt(bbsItem.SegmentB, "0.#"), qDuisJrl6Kt(bbsItem.SegmentC, "0.#"), qDuisJrl6Kt(bbsItem.LengthMm, "0.#"), bbsItem.CountPerStrip.ToString(CultureInfo.InvariantCulture), bbsItem.StripMultiplier.ToString(CultureInfo.InvariantCulture), bbsItem.TotalCount.ToString(CultureInfo.InvariantCulture), qDuisJrl6Kt(bbsItem.TotalLengthM, "0.00"), qDuisJrl6Kt(bbsItem.UnitWeightKgM, "0.000"), qDuisJrl6Kt(bbsItem.TotalWeightKg, "0.00"));
						num++;
						num2 += bbsItem.TotalLengthM;
						num3 += bbsItem.TotalWeightKg;
					}
				}
			}
			msDisD6FjaG(stringBuilder);
			msDisD6FjaG(stringBuilder, "TỔNG HỢP KHỐI LƯỢNG BÊ TÔNG & CỐT THÉP THEO TUYẾN MÓNG");
			msDisD6FjaG(stringBuilder, "Tuyến Móng (StripMark)", "Số Lượng Móng", "Thể Tích Bê Tông (m3)", "Tổng Khối Lượng Thép (kg)", "Hàm Lượng Thép (kg/m3)");
			foreach (MongBangDetailSheet item2 in list)
			{
				MongBangStripModel sourceModel2 = item2.SourceModel;
				string text4;
				if (sourceModel2 != null && !string.IsNullOrWhiteSpace(sourceModel2.StripMark))
				{
					text4 = sourceModel2.StripMark.Trim();
				}
				else
				{
					text4 = ((sourceModel2 != null && !string.IsNullOrWhiteSpace(sourceModel2.ElementName)) ? sourceModel2.ElementName.Trim() : "MB");
				}
				int num5 = ((sourceModel2 == null) ? 1 : Math.Max(1, sourceModel2.StripCount));
				double double_;
				if (item2.TotalRebarKg <= 0.0)
				{
					double_ = ((item2.BbsItems == null) ? 0.0 : item2.BbsItems.Where((MongBangBbsItem x) => x != null).Sum((MongBangBbsItem x) => x.TotalWeightKg));
				}
				else
				{
					double_ = item2.TotalRebarKg;
				}
				msDisD6FjaG(stringBuilder, text4, num5.ToString(CultureInfo.InvariantCulture), qDuisJrl6Kt(item2.TotalConcreteM3, "0.000"), qDuisJrl6Kt(double_, "0.00"), qDuisJrl6Kt(item2.SteelRatioKgM3, "0.0"));
				num4 += item2.TotalConcreteM3;
			}
			double double_2 = ((num4 <= 1E-06) ? 0.0 : (num3 / num4));
			msDisD6FjaG(stringBuilder);
			msDisD6FjaG(stringBuilder, "TỔNG CỘNG TOÀN BỘ", list.Count.ToString(CultureInfo.InvariantCulture) + " tuyến", qDuisJrl6Kt(num4, "0.000") + " m3", qDuisJrl6Kt(num3, "0.00") + " kg", qDuisJrl6Kt(double_2, "0.0") + " kg/m3", "Tổng chiều dài thép: " + qDuisJrl6Kt(num2, "0.00") + " m");
			File.WriteAllText(text, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			return $"Đã xuất {num} dòng thống kê thép ({list.Count} tuyến móng) ra tệp: {text}";
		}
		return "Chưa có dữ liệu thống kê cốt thép để xuất CSV.";
	}

	private static string qDuisJrl6Kt(double double_0, string string_0)
	{
		if (double.IsNaN(double_0) || double.IsInfinity(double_0))
		{
			return "0";
		}
		return double_0.ToString(string_0, CultureInfo.InvariantCulture);
	}

	private static void msDisD6FjaG(StringBuilder stringBuilder_0, params string[] values)
	{
		if (values == null || values.Length == 0)
		{
			stringBuilder_0.AppendLine();
		}
		else
		{
			stringBuilder_0.AppendLine(string.Join(",", values.Select(j7risbHXIFa)));
		}
	}

	private static string j7risbHXIFa(object object_1)
	{
		string text = (string)(object_1 ?? string.Empty);
		if (text.IndexOfAny(new char[4] { ',', '"', '\r', '\n' }) >= 0)
		{
			return "\"" + text.Replace("\"", "\"\"") + "\"";
		}
		return text;
	}

	static MongBangDrawingExporter()
	{
		kaIisvpCc4b = new char[13]
		{
			'\\', ':', '{', '}', '[', ']', '|', ';', '<', '>',
			'?', '`', '~'
		};
	}

	internal static bool c4aCCWwtcYbBwrOWCeun()
	{
		return XFrbrMwtNs36xFVICjvI == null;
	}
}
