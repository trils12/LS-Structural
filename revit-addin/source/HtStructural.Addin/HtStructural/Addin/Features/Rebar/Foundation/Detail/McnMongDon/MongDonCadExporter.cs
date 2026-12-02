using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Services.DraftingExport;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

public static class MongDonCadExporter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public double dx;

		public double dy;

		public Func<(double, double), string> DteRriBY0Fb;

		public Func<(double, double), string> J0iRrecvc1N;

		public Func<(double, double), string> I7YRrlDSClh;

		internal static _003C_003Ec__DisplayClass9_0 LUnG4Z2NQ4orXC3mDUPM;

		internal double kRERrsNVUqI(double x)
		{
			return x + dx;
		}

		internal double gAmRrHKXWNN(double y)
		{
			return y + dy;
		}

		internal string dxxRrUY1Kvc((double X, double Y) pt)
		{
			return gJviB0WjCJo(kRERrsNVUqI(pt.X)) + " " + gJviB0WjCJo(gAmRrHKXWNN(pt.Y));
		}

		internal string eW0RrLJoMDl((double X, double Y) pt)
		{
			return $"({gJviB0WjCJo(kRERrsNVUqI(pt.X))} {gJviB0WjCJo(gAmRrHKXWNN(pt.Y))} 0.0)";
		}

		internal string a7NRrCg8LZe((double X, double Y) pt)
		{
			return gJviB0WjCJo(kRERrsNVUqI(pt.X)) + " " + gJviB0WjCJo(gAmRrHKXWNN(pt.Y));
		}

		internal static bool WtOPKd2N67FRwIh6Vxpt()
		{
			return LUnG4Z2NQ4orXC3mDUPM == null;
		}
	}

	private static object Pu6KuYQnQAoIQ1yifQ4I;

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID")]
	private static extern int Rm4iBDWMWNr([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	private static object GetActiveComObject(string progId)
	{
		if (Rm4iBDWMWNr(progId, out var guid_) != 0)
		{
			throw new COMException("ProgID not found: " + progId);
		}
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public static ViewDrafting gWaiBb5KyTm(UIDocument uidocument_0, MongDonFootingItem mongDonFootingItem_0, McnMongDonSettings mcnMongDonSettings_0, MongDonPreviewMode mongDonPreviewMode_0 = MongDonPreviewMode.All, string string_0 = null)
	{
		if (uidocument_0 != null && uidocument_0.Document != null)
		{
			Document document = uidocument_0.Document;
			if (mongDonFootingItem_0 == null)
			{
				mongDonFootingItem_0 = new MongDonFootingItem();
			}
			if (mcnMongDonSettings_0 == null)
			{
				mcnMongDonSettings_0 = new McnMongDonSettings();
			}
			int num = Math.Max(10, (mcnMongDonSettings_0.DrawingScale <= 0) ? 25 : mcnMongDonSettings_0.DrawingScale);
			MongDonShopScene mongDonShopScene = MongDonDraftSceneBuilder.EELivTtCkqK(mongDonFootingItem_0, mcnMongDonSettings_0, mongDonPreviewMode_0);
			if (mongDonShopScene == null || mongDonShopScene.Primitives.Count == 0)
			{
				MessageBox.Show("Chưa có dữ liệu hình học bản vẽ móng đơn để xuất.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return null;
			}
			double num2 = 0.0 - mongDonShopScene.MinX + 200.0;
			double num3 = 0.0 - mongDonShopScene.MinY + 200.0;
			DrawingScene tmcTvYsmzVDt6gxiuBxi_ = MongDonDraftSceneBuilder.ToDraftScene(mongDonShopScene, num, num2, num3);
			string UoDR6dbtyen = ShopDrawingNamingHelper.WOFsN9rLANE(mongDonFootingItem_0.Mark, "MD-1");
			string lUtR6Yl5hVS = ((mongDonFootingItem_0.ElementIds != null && mongDonFootingItem_0.ElementIds.Count > 0) ? $"ELEM:{(from id in mongDonFootingItem_0.ElementIds
				select id.HRlnAakAwKx() into v
				where v > 0L
				select v).DefaultIfEmpty(0L).Min()}" : ("MARK:" + UoDR6dbtyen));
			string text;
			if (mongDonPreviewMode_0 == MongDonPreviewMode.PlanOnly)
			{
				text = " - MAT BANG";
			}
			else if (mongDonPreviewMode_0 == MongDonPreviewMode.SectionOnly)
			{
				text = " - MAT CAT";
			}
			else
			{
				text = ((mongDonPreviewMode_0 != MongDonPreviewMode.ScheduleOnly) ? "" : " - TK THEP");
			}
			string text2;
			if (mongDonPreviewMode_0 == MongDonPreviewMode.ScheduleOnly)
			{
				text2 = ShopDrawingNamingHelper.ubQsNj4rIHM("MONG_DON", UoDR6dbtyen);
			}
			else if (mongDonPreviewMode_0 == MongDonPreviewMode.PlanOnly)
			{
				text2 = ShopDrawingNamingHelper.iV3sNxxpYwV("MONG_DON", UoDR6dbtyen + " - MAT BANG");
			}
			else
			{
				text2 = ((mongDonPreviewMode_0 != MongDonPreviewMode.SectionOnly) ? ShopDrawingNamingHelper.iV3sNxxpYwV("MONG_DON", UoDR6dbtyen) : ShopDrawingNamingHelper.iV3sNxxpYwV("MONG_DON", UoDR6dbtyen + " - MAT CAT"));
			}
			string string_1 = string_0 ?? string.Empty;
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(string_1, document, "MONG_DON");
			List<string> list = new List<string> { "HT_CT MONG DON " + UoDR6dbtyen + text };
			if (mongDonPreviewMode_0 != MongDonPreviewMode.ScheduleOnly)
			{
				if (mongDonPreviewMode_0 == MongDonPreviewMode.All)
				{
					list.Add("CT Móng Đơn - " + UoDR6dbtyen);
					list.Add("MÓNG " + UoDR6dbtyen + " - CT");
					list.AddRange(ShopDrawingNamingHelper.NAfsNcgt2Ur("MONG_DON", UoDR6dbtyen));
				}
			}
			else
			{
				list.Add("TK THÉP - " + UoDR6dbtyen);
				list.AddRange(ShopDrawingNamingHelper.yOlsNTW8FPw("MONG_DON", UoDR6dbtyen, 0, bool_0: false));
			}
			ShopSheetBindingRecord shopSheetBindingRecord = null;
			if (mongDonPreviewMode_0 == MongDonPreviewMode.All)
			{
				shopSheetBindingRecord = shopDomainSyncState.RevitSheets.FirstOrDefault((ShopSheetBindingRecord r) =>
				{
					if (r == null || r.IsScheduleSheet || r.IsPerComponentView)
					{
						return false;
					}
					if (string.Equals(r.ScheduleComponentKey, lUtR6Yl5hVS, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					return r.Slots != null && r.Slots.Any((ShopSlotBindingRecord s) =>
					{
						if (s == null)
						{
							return false;
						}
						return string.Equals(s.ComponentKey, lUtR6Yl5hVS, StringComparison.OrdinalIgnoreCase) || string.Equals(s.BaseComponentName, UoDR6dbtyen, StringComparison.OrdinalIgnoreCase);
					});
				});
			}
			string text3;
			if (shopSheetBindingRecord != null && !string.IsNullOrWhiteSpace(shopSheetBindingRecord.LastAutoViewName))
			{
				text3 = shopSheetBindingRecord.LastAutoViewName;
			}
			else
			{
				text3 = ((list.Count <= 0) ? string.Empty : list[0]);
			}
			RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(document, num);
			revitDraftingRenderer.T4ysjDrZVID();
			DraftingSheetResult draftingSheetResult2 = revitDraftingRenderer.awlsjwRqBZK(tmcTvYsmzVDt6gxiuBxi_, text2, ElementId.InvalidElementId, shopSheetBindingRecord?.ViewUniqueId, bool_0: true, text3, bool_1: false, list);
			ViewDrafting viewDrafting = draftingSheetResult2?.View;
			if (viewDrafting != null)
			{
				gabiBhCWVcF(document, viewDrafting, mongDonShopScene, num2, num3);
				if (mongDonPreviewMode_0 == MongDonPreviewMode.All)
				{
					if (shopSheetBindingRecord == null)
					{
						shopSheetBindingRecord = new ShopSheetBindingRecord
						{
							Domain = "MONG_DON",
							IsPerComponentView = false,
							IsScheduleSheet = false
						};
						shopDomainSyncState.RevitSheets.Add(shopSheetBindingRecord);
					}
					shopSheetBindingRecord.Domain = "MONG_DON";
					shopSheetBindingRecord.IsPerComponentView = false;
					shopSheetBindingRecord.IsScheduleSheet = false;
					shopSheetBindingRecord.ScheduleScope = "NONE";
					shopSheetBindingRecord.ScheduleComponentKey = lUtR6Yl5hVS;
					shopSheetBindingRecord.ScheduleComponentName = UoDR6dbtyen;
					shopSheetBindingRecord.LastAutoViewName = text2;
					shopSheetBindingRecord.ViewUniqueId = draftingSheetResult2.ViewUniqueId ?? viewDrafting.UniqueId;
					shopSheetBindingRecord.FrameScale = num;
					shopSheetBindingRecord.Slots = new List<ShopSlotBindingRecord>
					{
						new ShopSlotBindingRecord
						{
							ComponentKey = lUtR6Yl5hVS,
							BaseComponentName = UoDR6dbtyen,
							OwnerKey = "MONG_DON_DRAFT:" + UoDR6dbtyen,
							FrameScale = num
						}
					};
					ShopDrawingNamingHelper.NKesNRu2qtE(document, new List<DraftingViewRenamePlan>
					{
						new DraftingViewRenamePlan
						{
							View = viewDrafting,
							TargetName = text2,
							PreviousAutoName = text3,
							Record = shopSheetBindingRecord
						}
					});
					Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					dictionary[lUtR6Yl5hVS] = UoDR6dbtyen;
					dictionary[UoDR6dbtyen] = UoDR6dbtyen;
					ShopDrawingNamingHelper.OM3sNJCH1DH(document, shopDomainSyncState, "MONG_DON", dictionary);
					ShopDomainSyncService.txQsNhpcOuh(string_1, document, shopDomainSyncState);
				}
				else
				{
					ShopDrawingNamingHelper.NKesNRu2qtE(document, new List<DraftingViewRenamePlan>
					{
						new DraftingViewRenamePlan
						{
							View = viewDrafting,
							TargetName = text2,
							PreviousAutoName = text3,
							Record = null
						}
					});
				}
				try
				{
					uidocument_0.ActiveView = viewDrafting;
				}
				catch
				{
				}
			}
			return viewDrafting;
		}
		return null;
	}

	public static ElementId MW9iBv7JWGt(Document document_0)
	{
		if (document_0 == null)
		{
			return ElementId.InvalidElementId;
		}
		try
		{
			List<FillPatternElement> list = new FilteredElementCollector(document_0).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().ToList();
			string[] array = new string[7] { "CONCRETE", "AR-CONC", "BÊ TÔNG", "BE TONG", "SAND", "CÁT", "STIPPLE" };
			foreach (string value in array)
			{
				foreach (FillPatternElement item in list)
				{
					FillPattern fillPattern = item.GetFillPattern();
					if (fillPattern != null && fillPattern.Target == FillPatternTarget.Drafting && (item.Name ?? "").IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return item.Id;
					}
				}
			}
			FillPatternElement fillPatternElement = list.FirstOrDefault((FillPatternElement x) => string.Equals(x.Name, "HT_Pat_BeTongLot", StringComparison.OrdinalIgnoreCase));
			if (fillPatternElement == null)
			{
				FillPatternElement fillPatternElement2 = FillPatternElement.Create(document_0, new FillPattern("HT_Pat_BeTongLot", FillPatternTarget.Drafting, FillPatternHostOrientation.ToView, -Math.PI / 4.0, 3.0 / 508.0));
				return (fillPatternElement2 != null) ? fillPatternElement2.Id : ElementId.InvalidElementId;
			}
			return fillPatternElement.Id;
		}
		catch
		{
			return ElementId.InvalidElementId;
		}
	}

	public static ElementId Pf3iBBfbW3p(Document document_0)
	{
		if (document_0 != null)
		{
			try
			{
				List<FillPatternElement> list = new FilteredElementCollector(document_0).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().ToList();
				FillPatternElement fillPatternElement = list.FirstOrDefault((FillPatternElement x) => string.Equals(x.Name, "HT_Pat_Gach_45", StringComparison.OrdinalIgnoreCase));
				if (fillPatternElement != null)
				{
					return fillPatternElement.Id;
				}
				string[] array = new string[4] { "ANSI31", "DIAGONAL UP", "DIAGONAL", "STEEL" };
				foreach (string value in array)
				{
					foreach (FillPatternElement item in list)
					{
						FillPattern fillPattern = item.GetFillPattern();
						if (fillPattern != null && fillPattern.Target == FillPatternTarget.Drafting && (item.Name ?? "").IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return item.Id;
						}
					}
				}
				FillPatternElement fillPatternElement2 = FillPatternElement.Create(document_0, new FillPattern("HT_Pat_Gach_45", FillPatternTarget.Drafting, FillPatternHostOrientation.ToView, Math.PI / 4.0, 0.007217847769028871));
				return (fillPatternElement2 == null) ? ElementId.InvalidElementId : fillPatternElement2.Id;
			}
			catch
			{
				return ElementId.InvalidElementId;
			}
		}
		return ElementId.InvalidElementId;
	}

	public static FilledRegionType Vl5iBGDxwXL(Document document_0, string string_0 = "HT_Hatch_BeTongLot")
	{
		if (document_0 != null)
		{
			try
			{
				FilledRegionType filledRegionType = new FilteredElementCollector(document_0).OfClass(typeof(FilledRegionType)).Cast<FilledRegionType>().FirstOrDefault((FilledRegionType x) => string.Equals(x.Name, string_0, StringComparison.OrdinalIgnoreCase));
				if (filledRegionType != null)
				{
					return filledRegionType;
				}
				FilledRegionType filledRegionType2 = new FilteredElementCollector(document_0).OfClass(typeof(FilledRegionType)).Cast<FilledRegionType>().FirstOrDefault();
				if (filledRegionType2 == null)
				{
					return null;
				}
				if (!(filledRegionType2.Duplicate(string_0) is FilledRegionType filledRegionType3))
				{
					return null;
				}
				ElementId elementId = MW9iBv7JWGt(document_0);
				if (elementId != ElementId.InvalidElementId)
				{
					filledRegionType3.ForegroundPatternId = elementId;
				}
				filledRegionType3.ForegroundPatternColor = new Color(145, 145, 145);
				filledRegionType3.IsMasking = false;
				return filledRegionType3;
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	public static void gabiBhCWVcF(Document document_0, Element element_0, MongDonShopScene mongDonShopScene_0, double double_0, double double_1)
	{
		if (document_0 == null || element_0 == null || !element_0.IsValidObject || mongDonShopScene_0 == null)
		{
			return;
		}
		List<MongDonShopPrimitive> list = mongDonShopScene_0.Primitives.Where((MongDonShopPrimitive p) =>
		{
			if (p.Kind != MongDonShopPrimKind.Hatch || p.Points == null || p.Points.Count < 3 || string.IsNullOrWhiteSpace(p.HatchPattern))
			{
				return false;
			}
			return p.HatchPattern.IndexOf("CONC", StringComparison.OrdinalIgnoreCase) >= 0 || string.Equals(p.HatchPattern.Trim(), "SAND", StringComparison.OrdinalIgnoreCase);
		}).ToList();
		Transaction transaction = null;
		try
		{
			if (!document_0.IsModifiable)
			{
				transaction = new Transaction(document_0, "HT: Tao Hatch Be tong lot Drafting View");
				transaction.Start();
			}
			FilledRegionType p0uRrndtr2X = Vl5iBGDxwXL(document_0);
			if (p0uRrndtr2X == null)
			{
				if (transaction != null && transaction.HasStarted())
				{
					transaction.Commit();
				}
				return;
			}
			List<ElementId> list2 = (from FilledRegion r in new FilteredElementCollector(document_0, element_0.Id).OfClass(typeof(FilledRegion))
				where r.GetTypeId().bqynAg4Pog4() == p0uRrndtr2X.Id.bqynAg4Pog4()
				select r.Id).ToList();
			if (list2.Count > 0)
			{
				try
				{
					document_0.Delete(list2);
				}
				catch
				{
				}
			}
			ElementId elementId = ElementId.InvalidElementId;
			try
			{
				GraphicsStyle graphicsStyle = Category.GetCategory(document_0, BuiltInCategory.OST_InvisibleLines)?.GetGraphicsStyle(GraphicsStyleType.Projection);
				if (graphicsStyle != null)
				{
					elementId = graphicsStyle.Id;
				}
			}
			catch
			{
			}
			foreach (MongDonShopPrimitive item in list)
			{
				List<XYZ> list3 = new List<XYZ>();
				foreach (var point in item.Points)
				{
					XYZ xYZ = new XYZ((point.X + double_0) * 0.0032808398950131233, (point.Y + double_1) * 0.0032808398950131233, 0.0);
					if (list3.Count == 0 || xYZ.DistanceTo(list3[list3.Count - 1]) > 0.002)
					{
						list3.Add(xYZ);
					}
				}
				if (list3.Count >= 3 && list3[0].DistanceTo(list3[list3.Count - 1]) <= 0.002)
				{
					list3.RemoveAt(list3.Count - 1);
				}
				if (list3.Count < 3)
				{
					continue;
				}
				try
				{
					CurveLoop curveLoop = new CurveLoop();
					for (int num = 0; num < list3.Count; num++)
					{
						XYZ xYZ2 = list3[num];
						XYZ xYZ3 = list3[(num + 1) % list3.Count];
						if (!(xYZ2.DistanceTo(xYZ3) <= 0.002))
						{
							curveLoop.Append(Line.CreateBound(xYZ2, xYZ3));
						}
					}
					if (curveLoop.IsOpen())
					{
						continue;
					}
					FilledRegion filledRegion = FilledRegion.Create(document_0, p0uRrndtr2X.Id, element_0.Id, new List<CurveLoop> { curveLoop });
					if (filledRegion != null && elementId != ElementId.InvalidElementId)
					{
						try
						{
							filledRegion.SetLineStyleId(elementId);
						}
						catch
						{
						}
					}
				}
				catch
				{
				}
			}
			if (transaction != null && transaction.HasStarted())
			{
				transaction.Commit();
			}
		}
		catch
		{
			if (transaction != null && transaction.HasStarted())
			{
				try
				{
					transaction.RollBack();
					return;
				}
				catch
				{
					return;
				}
			}
		}
		finally
		{
			transaction?.Dispose();
		}
	}

	public static void xeXiBwCFlFU(MongDonFootingItem mongDonFootingItem_0, McnMongDonSettings mcnMongDonSettings_0, MongDonPreviewMode mongDonPreviewMode_0 = MongDonPreviewMode.All)
	{
		try
		{
			if (mongDonFootingItem_0 == null)
			{
				mongDonFootingItem_0 = new MongDonFootingItem();
			}
			if (mcnMongDonSettings_0 == null)
			{
				mcnMongDonSettings_0 = new McnMongDonSettings();
			}
			int int_ = Math.Max(10, (mcnMongDonSettings_0.DrawingScale > 0) ? mcnMongDonSettings_0.DrawingScale : 25);
			MongDonShopScene mongDonShopScene = MongDonDraftSceneBuilder.EELivTtCkqK(mongDonFootingItem_0, mcnMongDonSettings_0, mongDonPreviewMode_0);
			if (mongDonShopScene != null && mongDonShopScene.Primitives.Count != 0)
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
				if (val == null)
				{
					MessageBox.Show("Không tìm thấy AutoCAD trên máy. Vui lòng mở AutoCAD trước khi xuất bản vẽ.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					return;
				}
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
				string writableTemplateOutputDir = GetWritableTemplateOutputDir();
				string string_ = ResolveIsoHtTemplatePath();
				string text = Path.Combine(writableTemplateOutputDir, "ht_mong_don_detail_export.lsp");
				string contents = Gb2iBQrtEQh(mongDonShopScene, int_, string_, out var int_2);
				File.WriteAllText(text, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				string value = writableTemplateOutputDir.Replace("\\", "/");
				string value2 = text.Replace("\\", "/");
				string text2 = $"(setvar \"SECURELOAD\" 0) (if (not (vl-string-search (strcase \"{value}\") (strcase (getvar \"TRUSTEDPATHS\")))) (setvar \"TRUSTEDPATHS\" (strcat (getvar \"TRUSTEDPATHS\") \";\" \"{value}\"))) (load \"{value2}\")\n";
				val2.SendCommand(text2);
				MessageBox.Show($"Đã xuất thành công bản vẽ chi tiết móng đơn {mongDonFootingItem_0.Mark} ({int_2} đối tượng) trực tiếp sang AutoCAD!", "HT Structural - Xuất AutoCAD", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show("Chưa có dữ liệu hình học bản vẽ móng đơn để xuất AutoCAD.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi xuất bản vẽ sang AutoCAD: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private static string Gb2iBQrtEQh(MongDonShopScene mongDonShopScene_0, int int_0, string string_0, out int int_1)
	{
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals24 = new _003C_003Ec__DisplayClass9_0();
		int_1 = 0;
		StringBuilder stringBuilder = new StringBuilder();
		string value = rjHiBrmEDCn((string_0 ?? "").Replace("\\", "/"));
		stringBuilder.AppendLine(";; ==========================================================================");
		stringBuilder.AppendLine(";; HT STRUCTURAL - ISOLATED FOOTING DETAILING AUTOLISP EXPORT (ISO_HT.DWG)");
		stringBuilder.AppendLine(";; ==========================================================================");
		stringBuilder.AppendLine("(vl-load-com)");
		stringBuilder.AppendLine("(setq *ht_ms* nil)");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8601, 3, stringBuilder2);
		handler.AppendLiteral("\r\n(defun _ht_ensure_template (doc / acad ver dbx col_objs sa nm blk)\r\n  (if (and (/= \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\" \"\") (findfile \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\") (null (tblsearch \"BLOCK\" \"HT_Tieude\")))\r\n    (progn\r\n      (setq acad (vlax-get-acad-object))\r\n      (setq ver (substr (getvar \"ACADVER\") 1 2))\r\n      (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad (strcat \"ObjectDBX.AxDbDocument.\" ver))))\r\n      (if (or (vl-catch-all-error-p dbx) (null dbx))\r\n        (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad \"ObjectDBX.AxDbDocument\")))\r\n      )\r\n      (if (and dbx (not (vl-catch-all-error-p dbx)))\r\n        (progn\r\n          (vl-catch-all-apply 'vla-Open (list dbx \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\"))\r\n          (foreach tbl_getter (list 'vla-get-Linetypes 'vla-get-Layers 'vla-get-TextStyles 'vla-get-DimStyles)\r\n            (setq col_objs nil)\r\n            (vlax-for item (vl-catch-all-apply tbl_getter (list dbx))\r\n              (setq nm (strcase (vla-get-Name item)))\r\n              (if (and (/= nm \"0\") (/= nm \"DEFPOINTS\") (/= nm \"BYLAYER\") (/= nm \"BYBLOCK\") (/= nm \"CONTINUOUS\") (/= nm \"STANDARD\"))\r\n                (setq col_objs (cons item col_objs))\r\n              )\r\n            )\r\n            (if col_objs\r\n              (progn\r\n                (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\r\n                (vlax-safearray-fill sa (reverse col_objs))\r\n                (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vl-catch-all-apply tbl_getter (list doc))))\r\n              )\r\n            )\r\n          )\r\n          (setq col_objs nil)\r\n          (vlax-for blk (vla-get-Blocks dbx)\r\n            (setq nm (vla-get-Name blk))\r\n            (if (and (/= (substr nm 1 1) \"*\") (= (vla-get-IsLayout blk) :vlax-false) (= (vla-get-IsXRef blk) :vlax-false))\r\n              (setq col_objs (cons blk col_objs))\r\n            )\r\n          )\r\n          (if col_objs\r\n            (progn\r\n              (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\r\n              (vlax-safearray-fill sa (reverse col_objs))\r\n              (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vla-get-Blocks doc)))\r\n            )\r\n          )\r\n          (vl-catch-all-apply 'vlax-release-object (list dbx))\r\n        )\r\n      )\r\n    )\r\n  )\r\n  (if (tblsearch \"STYLE\" \"HT_text\")\r\n    (setvar \"TEXTSTYLE\" \"HT_text\")\r\n  )\r\n)\r\n\r\n(defun _ht_ensure_lyr (doc nm col lt lw / lyr)\r\n  (if (vl-catch-all-error-p (setq lyr (vl-catch-all-apply 'vla-Item (list (vla-get-Layers doc) nm))))\r\n    (progn\r\n      (setq lyr (vla-Add (vla-get-Layers doc) nm))\r\n      (vl-catch-all-apply 'vla-put-Color (list lyr col))\r\n    )\r\n    (vl-catch-all-apply 'vla-put-Color (list lyr col))\r\n  )\r\n  (if (and lt (/= lt \"\"))\r\n    (progn\r\n      (vl-catch-all-apply 'vla-Load (list (vla-get-Linetypes doc) lt \"acadiso.lin\"))\r\n      (vl-catch-all-apply 'vla-Load (list (vla-get-Linetypes doc) lt \"acad.lin\"))\r\n      (vl-catch-all-apply 'vla-put-Linetype (list lyr lt))\r\n    )\r\n  )\r\n  (if (> lw 0)\r\n    (vl-catch-all-apply 'vla-put-Lineweight (list lyr lw))\r\n  )\r\n  lyr\r\n)\r\n\r\n(defun _ht_add_line (x1 y1 x2 y2 lyr / o)\r\n  (setq o (vla-AddLine *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0)))\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  (if (or (= (strcase lyr) \"HT_NET KHUAT\") (= (strcase lyr) \"HT_GRID\"))\r\n    (vl-catch-all-apply 'vla-put-LinetypeScale (list o 8.0))\r\n  )\r\n  o\r\n)\r\n\r\n(defun _ht_add_circle (cx cy r lyr / o)\r\n  (setq o (vla-AddCircle *ht_ms* (vlax-3d-point cx cy 0.0) r))\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  o\r\n)\r\n\r\n(defun _ht_add_poly (coords closed_flag lyr bulges / sa o pair)\r\n  (setq sa (vlax-make-safearray vlax-vbDouble (cons 0 (1- (length coords)))))\r\n  (vlax-safearray-fill sa coords)\r\n  (setq o (vla-AddLightWeightPolyline *ht_ms* sa))\r\n  (vla-put-Closed o closed_flag)\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  (if bulges\r\n    (foreach pair bulges\r\n      (vl-catch-all-apply 'vla-SetBulge (list o (car pair) (cdr pair)))\r\n    )\r\n  )\r\n  o\r\n)\r\n\r\n(defun _ht_insert_block (bname x y sc lyr / br)\r\n  (if (tblsearch \"BLOCK\" bname)\r\n    (progn\r\n      (setq br (vl-catch-all-apply 'vla-InsertBlock (list *ht_ms* (vlax-3d-point x y 0.0) bname sc sc sc 0.0)))\r\n      (if (not (vl-catch-all-error-p br))\r\n        (vl-catch-all-apply 'vla-put-Layer (list br lyr))\r\n      )\r\n      br\r\n    )\r\n    (_ht_add_circle x y (* 5.0 sc) lyr)\r\n  )\r\n)\r\n\r\n(defun _ht_add_hatch (coords pat sc ang lyr / sa poly h loopSa)\r\n  (setq sa (vlax-make-safearray vlax-vbDouble (cons 0 (1- (length coords)))))\r\n  (vlax-safearray-fill sa coords)\r\n  (setq poly (vla-AddLightWeightPolyline *ht_ms* sa))\r\n  (vla-put-Closed poly :vlax-true)\r\n  (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* acHatchPatternTypePreDefined pat :vlax-false)))\r\n  (if (or (vl-catch-all-error-p h) (null h))\r\n    (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* acHatchPatternTypePreDefined \"ANSI31\" :vlax-false)))\r\n  )\r\n  (if (and h (not (vl-catch-all-error-p h)))\r\n    (progn\r\n      (vl-catch-all-apply 'vla-put-Layer (list h lyr))\r\n      (vl-catch-all-apply 'vla-put-PatternScale (list h (max 0.01 sc)))\r\n      (vl-catch-all-apply 'vla-put-PatternAngle (list h ang))\r\n      (setq loopSa (vlax-make-safearray vlax-vbObject '(0 . 0)))\r\n      (vlax-safearray-put-element loopSa 0 poly)\r\n      (vl-catch-all-apply 'vla-AppendOuterLoop (list h loopSa))\r\n      (vl-catch-all-apply 'vla-Evaluate (list h))\r\n    )\r\n  )\r\n  (vl-catch-all-apply 'vla-Delete (list poly))\r\n  h\r\n)\r\n\r\n(defun _ht_add_leader (pts_list lyr dst tsf / dxf_lst en o)\r\n  (regapp \"ACAD\")\r\n  (setq dxf_lst\r\n    (list\r\n      '(0 . \"LEADER\")\r\n      '(100 . \"AcDbEntity\")\r\n      (cons 8 lyr)\r\n      '(62 . 8)\r\n      '(100 . \"AcDbLeader\")\r\n      (cons 3 (if (and dst (/= dst \"\") (tblsearch \"DIMSTYLE\" dst)) dst \"Standard\"))\r\n      '(71 . 1)\r\n      '(72 . 0)\r\n      '(73 . 3)\r\n      '(74 . 0)\r\n      '(75 . 0)\r\n      (cons 76 (length pts_list))\r\n    )\r\n  )\r\n  (setq dxf_lst (append dxf_lst (mapcar '(lambda (pt) (cons 10 pt)) pts_list)))\r\n  (setq dxf_lst\r\n    (append dxf_lst\r\n      (list\r\n        (list -3\r\n          (list \"ACAD\"\r\n            '(1000 . \"DSTYLE\")\r\n            (cons 1002 (chr 123))\r\n            '(1070 . 176)\r\n            '(1070 . 8)\r\n            (cons 1002 (chr 125))\r\n          )\r\n        )\r\n      )\r\n    )\r\n  )\r\n  (setq en (entmakex dxf_lst))\r\n  (if en\r\n    (progn\r\n      (setq o (vlax-ename->vla-object en))\r\n      (vl-catch-all-apply 'vla-put-Color (list o 8))\r\n      (vl-catch-all-apply 'vla-put-DimensionLineColor (list o 8))\r\n      (if (and tsf (> tsf 0.0))\r\n        (vl-catch-all-apply 'vla-put-ScaleFactor (list o tsf))\r\n      )\r\n      o\r\n    )\r\n    nil\r\n  )\r\n)\r\n\r\n(defun _ht_add_dim (x1 y1 x2 y2 px py rot lyr dst dtxt tsf / o sf)\r\n  (setq o (vla-AddDimRotated *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0) (vlax-3d-point px py 0.0) rot))\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  (if (tblsearch \"DIMSTYLE\" dst)\r\n    (vl-catch-all-apply 'vla-put-StyleName (list o dst))\r\n  )\r\n  (setq sf (if (and tsf (> tsf 0.0)) tsf 25.0))\r\n  (vl-catch-all-apply 'vla-put-ScaleFactor (list o sf))\r\n  (vl-catch-all-apply 'vla-put-TextHeight (list o 2.0))\r\n  (vl-catch-all-apply 'vla-put-TextColor (list o 7))\r\n  (vl-catch-all-apply 'vla-put-PrimaryUnitsPrecision (list o acDimPrecisionZero))\r\n  (if (and dtxt (/= dtxt \"\"))\r\n    (vl-catch-all-apply 'vla-put-TextOverride (list o dtxt))\r\n    (vl-catch-all-apply 'vla-put-TextOverride (list o \"\"))\r\n  )\r\n  o\r\n)\r\n\r\n(defun _ht_add_text (txt x y h rot lyr align / o pt)\r\n  (setq pt (vlax-3d-point x y 0.0))\r\n  (setq o (vla-AddText *ht_ms* txt pt h))\r\n  (cond\r\n    ((and (= (strcase lyr) \"HT_NAME\") (tblsearch \"STYLE\" \"HT_Name\"))\r\n      (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_Name\"))\r\n    )\r\n    ((tblsearch \"STYLE\" \"HT_text\")\r\n      (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_text\"))\r\n    )\r\n  )\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  (vl-catch-all-apply 'vla-put-ScaleFactor (list o 0.8))\r\n  (if (> (abs rot) 1e-4)\r\n    (vl-catch-all-apply 'vla-put-Rotation (list o rot))\r\n  )\r\n  (cond\r\n    ((= align \"CENTER\")\r\n      (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleCenter))\r\n      (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\r\n    )\r\n    ((= align \"RIGHT\")\r\n      (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleRight))\r\n      (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\r\n    )\r\n    ((= align \"LEFT\")\r\n      (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleLeft))\r\n      (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\r\n    )\r\n  )\r\n  o\r\n)\r\n");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("(defun c:HT_DRAW_MONG_DON_DETAIL ( / acad doc)");
		stringBuilder.AppendLine("  (setq acad (vlax-get-acad-object))");
		stringBuilder.AppendLine("  (setq doc (vla-get-ActiveDocument acad))");
		stringBuilder.AppendLine("  (setq *ht_ms* (vla-get-ModelSpace doc))");
		stringBuilder.AppendLine("  (setvar \"MEASUREMENT\" 1)");
		stringBuilder.AppendLine("  (_ht_ensure_template doc)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net thay\" 2 \"\" 25)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_manh\" 8 \"\" 15)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net manh\" 8 \"\" 15)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net khung\" 3 \"\" 35)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net khuat\" 9 \"HIDDEN\" 18)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_thep chu\" 1 \"\" 35)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_thep dai\" 220 \"\" 25)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_dim\" 8 \"\" 15)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_grid\" 8 \"CENTER\" 15)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_text\" 7 \"\" 18)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_Name\" 3 \"\" 25)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_hatch\" 251 \"\" 13)");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_Link\" 8 \"\" 15)");
		stringBuilder.AppendLine("  (vl-catch-all-apply 'vla-Load (list (vla-get-Linetypes doc) \"HIDDEN\" \"acadiso.lin\"))");
		CS_0024_003C_003E8__locals24.dx = 0.0 - mongDonShopScene_0.MinX + 200.0;
		CS_0024_003C_003E8__locals24.dy = 0.0 - mongDonShopScene_0.MinY + 200.0;
		double double_ = int_0;
		foreach (MongDonShopPrimitive primitive in mongDonShopScene_0.Primitives)
		{
			if (primitive.CadSkip)
			{
				continue;
			}
			string text = rjHiBrmEDCn(W0KiB6n63Ty(primitive.Layer));
			switch (primitive.Kind)
			{
			case MongDonShopPrimKind.Leader:
				if (primitive.Points != null && primitive.Points.Count >= 2)
				{
					string value7 = "'(" + string.Join(" ", primitive.Points.Select(((double X, double Y) pt) => $"({gJviB0WjCJo(CS_0024_003C_003E8__locals24.kRERrsNVUqI(pt.X))} {gJviB0WjCJo(CS_0024_003C_003E8__locals24.gAmRrHKXWNN(pt.Y))} 0.0)")) + ")";
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder8 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(26, 4, stringBuilder2);
					handler.AppendLiteral("  (_ht_add_leader ");
					handler.AppendFormatted(value7);
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(text);
					handler.AppendLiteral("\" \"");
					handler.AppendFormatted(rjHiBrmEDCn(primitive.DimStyle));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(gJviB0WjCJo(double_));
					handler.AppendLiteral(")");
					stringBuilder8.AppendLine(ref handler);
					int_1++;
				}
				break;
			case MongDonShopPrimKind.Hatch:
				if (primitive.Points != null && primitive.Points.Count >= 3)
				{
					string value8 = string.Join(" ", primitive.Points.Select(((double X, double Y) pt) => gJviB0WjCJo(CS_0024_003C_003E8__locals24.kRERrsNVUqI(pt.X)) + " " + gJviB0WjCJo(CS_0024_003C_003E8__locals24.gAmRrHKXWNN(pt.Y))));
					string value9 = rjHiBrmEDCn(string.IsNullOrWhiteSpace(primitive.HatchPattern) ? "AR-CONC" : primitive.HatchPattern);
					double double_3 = ((primitive.HatchScale <= 0.001) ? 1.0 : primitive.HatchScale);
					double double_4 = primitive.HatchAngleDeg * Math.PI / 180.0;
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(33, 5, stringBuilder2);
					handler.AppendLiteral("  (_ht_add_hatch (list ");
					handler.AppendFormatted(value8);
					handler.AppendLiteral(") \"");
					handler.AppendFormatted(value9);
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(gJviB0WjCJo(double_3));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(double_4));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(text);
					handler.AppendLiteral("\")");
					stringBuilder9.AppendLine(ref handler);
					int_1++;
				}
				break;
			case MongDonShopPrimKind.Text:
				if (!string.IsNullOrEmpty(primitive.Text))
				{
					double double_5 = primitive.RotationDeg * Math.PI / 180.0;
					string value10;
					if (primitive.Justify == 1)
					{
						value10 = "CENTER";
					}
					else
					{
						value10 = ((primitive.Justify == 2) ? "RIGHT" : "LEFT");
					}
					string string_1 = ((!primitive.Underline) ? primitive.Text : ("%%U" + primitive.Text));
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder10 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(29, 7, stringBuilder2);
					handler.AppendLiteral("  (_ht_add_text \"");
					handler.AppendFormatted(YHtiBXvuKZ9(string_1));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(gJviB0WjCJo(CS_0024_003C_003E8__locals24.kRERrsNVUqI(primitive.X1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(CS_0024_003C_003E8__locals24.gAmRrHKXWNN(primitive.Y1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(Math.Max(1.0, primitive.TextHeight)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(double_5));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(text);
					handler.AppendLiteral("\" \"");
					handler.AppendFormatted(value10);
					handler.AppendLiteral("\")");
					stringBuilder10.AppendLine(ref handler);
					int_1++;
				}
				break;
			case MongDonShopPrimKind.Block:
				if (!string.IsNullOrEmpty(primitive.BlockName))
				{
					double double_6 = ((primitive.BlockScale <= 0.01) ? 1.0 : primitive.BlockScale);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder11 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(29, 5, stringBuilder2);
					handler.AppendLiteral("  (_ht_insert_block \"");
					handler.AppendFormatted(rjHiBrmEDCn(primitive.BlockName));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(gJviB0WjCJo(CS_0024_003C_003E8__locals24.kRERrsNVUqI(primitive.X1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(CS_0024_003C_003E8__locals24.gAmRrHKXWNN(primitive.Y1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(double_6));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(text);
					handler.AppendLiteral("\")");
					stringBuilder11.AppendLine(ref handler);
					int_1++;
				}
				break;
			case MongDonShopPrimKind.Circle:
				if (primitive.Radius > 0.1)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder12 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(24, 4, stringBuilder2);
					handler.AppendLiteral("  (_ht_add_circle ");
					handler.AppendFormatted(gJviB0WjCJo(CS_0024_003C_003E8__locals24.kRERrsNVUqI(primitive.X1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(CS_0024_003C_003E8__locals24.gAmRrHKXWNN(primitive.Y1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(primitive.Radius));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(text);
					handler.AppendLiteral("\")");
					stringBuilder12.AppendLine(ref handler);
					int_1++;
				}
				break;
			case MongDonShopPrimKind.Polyline:
			{
				if (primitive.Points == null || primitive.Points.Count < 2)
				{
					break;
				}
				string value3 = string.Join(" ", primitive.Points.Select(((double X, double Y) pt) => gJviB0WjCJo(CS_0024_003C_003E8__locals24.kRERrsNVUqI(pt.X)) + " " + gJviB0WjCJo(CS_0024_003C_003E8__locals24.gAmRrHKXWNN(pt.Y))));
				string value4 = (primitive.Closed ? ":vlax-true" : ":vlax-false");
				string value5 = "nil";
				if (primitive.Bulges != null && primitive.Bulges.Count > 0)
				{
					List<string> list = new List<string>();
					foreach (var bulge in primitive.Bulges)
					{
						if (Math.Abs(bulge.Bulge) > 1E-06)
						{
							list.Add($"({bulge.Index} . {gJviB0WjCJo(bulge.Bulge)})");
						}
					}
					if (list.Count > 0)
					{
						value5 = "'(" + string.Join(" ", list) + ")";
					}
				}
				if (!primitive.IsDashed || string.Equals(text, "HT_net khuat", StringComparison.OrdinalIgnoreCase))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(29, 4, stringBuilder2);
					handler.AppendLiteral("  (_ht_add_poly (list ");
					handler.AppendFormatted(value3);
					handler.AppendLiteral(") ");
					handler.AppendFormatted(value4);
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(text);
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(value5);
					handler.AppendLiteral(")");
					stringBuilder5.AppendLine(ref handler);
				}
				else
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(166, 4, stringBuilder2);
					handler.AppendLiteral("  (progn (setq _o (_ht_add_poly (list ");
					handler.AppendFormatted(value3);
					handler.AppendLiteral(") ");
					handler.AppendFormatted(value4);
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(text);
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(value5);
					handler.AppendLiteral(")) (vl-catch-all-apply 'vla-put-Linetype (list _o \"HIDDEN\")) (vl-catch-all-apply 'vla-put-LinetypeScale (list _o 8.0)) _o)");
					stringBuilder6.AppendLine(ref handler);
				}
				int_1++;
				break;
			}
			case MongDonShopPrimKind.Line:
			{
				double num5 = CS_0024_003C_003E8__locals24.kRERrsNVUqI(primitive.X1);
				double num6 = CS_0024_003C_003E8__locals24.gAmRrHKXWNN(primitive.Y1);
				double num7 = CS_0024_003C_003E8__locals24.kRERrsNVUqI(primitive.X2);
				double num8 = CS_0024_003C_003E8__locals24.gAmRrHKXWNN(primitive.Y2);
				if (!(Math.Abs(num5 - num7) < 0.001) || !(Math.Abs(num6 - num8) < 0.001))
				{
					string value6;
					if (primitive.IsCenterLine)
					{
						value6 = "HT_grid";
					}
					else
					{
						value6 = ((!primitive.IsDashed) ? text : "HT_net khuat");
					}
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 5, stringBuilder2);
					handler.AppendLiteral("  (_ht_add_line ");
					handler.AppendFormatted(gJviB0WjCJo(num5));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(num6));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(num7));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(num8));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(value6);
					handler.AppendLiteral("\")");
					stringBuilder7.AppendLine(ref handler);
					int_1++;
				}
				break;
			}
			case MongDonShopPrimKind.DimLinear:
			{
				double num = CS_0024_003C_003E8__locals24.kRERrsNVUqI(primitive.X1);
				double num2 = CS_0024_003C_003E8__locals24.gAmRrHKXWNN(primitive.Y1);
				double num3 = CS_0024_003C_003E8__locals24.kRERrsNVUqI(primitive.X2);
				double num4 = CS_0024_003C_003E8__locals24.gAmRrHKXWNN(primitive.Y2);
				if (!(Math.Abs(num - num3) < 0.001) || !(Math.Abs(num2 - num4) < 0.001))
				{
					double double_2 = ((!(Math.Abs(primitive.Y1 - primitive.Y2) <= Math.Abs(primitive.X1 - primitive.X2))) ? (Math.PI / 2.0) : 0.0);
					string value2 = YHtiBXvuKZ9(primitive.Text ?? "");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(32, 11, stringBuilder2);
					handler.AppendLiteral("  (_ht_add_dim ");
					handler.AppendFormatted(gJviB0WjCJo(num));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(num2));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(num3));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(num4));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(CS_0024_003C_003E8__locals24.kRERrsNVUqI(primitive.X3)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(CS_0024_003C_003E8__locals24.gAmRrHKXWNN(primitive.Y3)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(gJviB0WjCJo(double_2));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(text);
					handler.AppendLiteral("\" \"");
					handler.AppendFormatted(rjHiBrmEDCn(primitive.DimStyle));
					handler.AppendLiteral("\" \"");
					handler.AppendFormatted(value2);
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(gJviB0WjCJo(double_));
					handler.AppendLiteral(")");
					stringBuilder4.AppendLine(ref handler);
					int_1++;
				}
				break;
			}
			}
		}
		stringBuilder.AppendLine("  (vl-catch-all-apply 'vla-ZoomExtents (list acad))");
		stringBuilder.AppendLine("  (princ \"\\n[HT Structural] Da xuat Ban Ve Chi Tiet Mong Don chuan Iso_HT.dwg!\\n\")");
		stringBuilder.AppendLine("  (princ)");
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine("(c:HT_DRAW_MONG_DON_DETAIL)");
		return stringBuilder.ToString();
	}

	private static string GetWritableTemplateOutputDir()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Template");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	private static string ResolveIsoHtTemplatePath()
	{
		try
		{
			List<string> list = new List<string>();
			string[] array = new string[2]
			{
				Path.GetDirectoryName(typeof(MongDonCadExporter).Assembly.Location) ?? "",
				AppDomain.CurrentDomain.BaseDirectory ?? ""
			};
			foreach (string text in array)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				string text2 = text;
				for (int j = 0; j <= 8; j++)
				{
					if (string.IsNullOrWhiteSpace(text2))
					{
						break;
					}
					list.Add(Path.Combine(text2, "Template"));
					list.Add(Path.Combine(text2, "Resources", "Template"));
					list.Add(Path.Combine(text2, "Features", "Rebar", "Beam", "Main", "Template"));
					list.Add(Path.Combine(text2, "src", "HtStructural.Addin", "Resources", "Template"));
					list.Add(Path.Combine(text2, "HtStructural", "src", "HtStructural.Addin", "Resources", "Template"));
					text2 = Directory.GetParent(text2)?.FullName;
				}
			}
			list.Add("f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\Resources\\Template");
			list.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Template"));
			list.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Template"));
			string[] array2 = new string[3] { "Iso_HT.dwg", "iso_HT.dwg", "ISO_HT.dwg" };
			foreach (string item in list.Distinct(StringComparer.OrdinalIgnoreCase))
			{
				if (!Directory.Exists(item))
				{
					continue;
				}
				array = array2;
				foreach (string path in array)
				{
					string text3 = Path.Combine(item, path);
					if (File.Exists(text3))
					{
						return text3;
					}
				}
			}
			Assembly assembly = typeof(MongDonCadExporter).Assembly;
			string text4 = assembly.GetManifestResourceNames().FirstOrDefault((string n) => n.EndsWith("Iso_HT.dwg", StringComparison.OrdinalIgnoreCase));
			if (!string.IsNullOrEmpty(text4))
			{
				string text5 = Path.Combine(GetWritableTemplateOutputDir(), "Iso_HT.dwg");
				using Stream stream = assembly.GetManifestResourceStream(text4);
				if (stream != null)
				{
					using (FileStream destination = new FileStream(text5, FileMode.Create, FileAccess.Write, FileShare.Read))
					{
						stream.CopyTo(destination);
					}
					if (File.Exists(text5))
					{
						return text5;
					}
				}
			}
		}
		catch
		{
		}
		return "";
	}

	private static string W0KiB6n63Ty(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "HT_net thay";
		}
		string text = string_0.Trim();
		switch (text.ToUpperInvariant())
		{
		case "NETMANH":
		case "MANH":
			return "HT_net manh";
		case "THEP":
			return "HT_thep chu";
		case "NAME":
			return "HT_Name";
		default:
			return text;
		case "TEXT":
			return "HT_text";
		case "KHUNG":
			return "HT_net khung";
		}
	}

	private static string rjHiBrmEDCn(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "";
		}
		return string_0.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ")
			.Replace("\n", " ");
	}

	private static string YHtiBXvuKZ9(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "";
		}
		return rjHiBrmEDCn(string_0.Replace("Ø", "%%c").Replace("ø", "%%c").Replace("±", "%%p"));
	}

	private static string gJviB0WjCJo(double double_0)
	{
		if (double.IsNaN(double_0) || double.IsInfinity(double_0))
		{
			return "0.000";
		}
		return double_0.ToString("0.000", CultureInfo.InvariantCulture);
	}

	internal static bool VwYt0yQn61LPdnCMMNVb()
	{
		return Pu6KuYQnQAoIQ1yifQ4I == null;
	}
}
