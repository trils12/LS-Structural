using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public sealed class TrussShopDrawingGenerator
{
	private readonly Document gJqlm2tvOSu;

	private TrussShopDrawingResult bLclmfpfHZI;

	private TrussDrawingStyles wQylmIjbgps;

	private Dictionary<string, ViewDrafting> Eiglmy5Od4c;

	private Element G9ylmSR84jy;

	internal static object bZy47DQvEC2fbtlpmm0T;

	public static string LogFilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "TrussShopDrawing.log");

	public TrussShopDrawingGenerator(Document document_1)
	{
		gJqlm2tvOSu = document_1;
	}

	public TrussShopDrawingResult Generate(TrussShopDrawingPayload payload)
	{
		bLclmfpfHZI = new TrussShopDrawingResult
		{
			LogPath = LogFilePath
		};
		EpGlm0eNWfD();
		Stopwatch stopwatch = Stopwatch.StartNew();
		Log(string.Empty);
		Log("===== BAT DAU BAN VE CHE TAO '" + payload?.TrussName + "' =====");
		try
		{
			if (gJqlm2tvOSu != null)
			{
				Log($"[ENV] Worksharing={gJqlm2tvOSu.IsWorkshared} Modifiable={gJqlm2tvOSu.IsModifiable} Linked={gJqlm2tvOSu.IsLinked} File='{gJqlm2tvOSu.Title}'");
			}
		}
		catch
		{
		}
		if (gJqlm2tvOSu != null)
		{
			if (payload?.Members == null || payload.Members.Count == 0)
			{
				bLclmfpfHZI.Message = "Danh sách thanh dàn rỗng.";
				return bLclmfpfHZI;
			}
			TrussShopDrawingOptions trussShopDrawingOptions = payload.Options ?? new TrussShopDrawingOptions();
			TrussShopDrawingData trussShopDrawingData;
			try
			{
				trussShopDrawingData = new TrussShopDrawingDataBuilder().UjDlmVJkEva(payload);
			}
			catch (Exception ex)
			{
				Log("[FATAL] Dung du lieu that bai: " + ex);
				bLclmfpfHZI.Message = "Lỗi dựng dữ liệu bản vẽ: " + ex.Message;
				return bLclmfpfHZI;
			}
			Log($"Du lieu: {trussShopDrawingData.Bodies.Count} thanh, {trussShopDrawingData.Marks.Count} ma hieu, {trussShopDrawingData.Joints.Count} nut chi tiet, khau do {trussShopDrawingData.SpanMm:F0} mm");
			Log(TrussShopDrawingDataBuilder.rvZlmT90DxS(trussShopDrawingData));
			foreach (string warning in trussShopDrawingData.Warnings)
			{
				Warn(warning);
			}
			TransactionGroup transactionGroup = new TransactionGroup(gJqlm2tvOSu, "HT: Bản vẽ chế tạo dàn");
			try
			{
				transactionGroup.Start();
				ViewDrafting viewDrafting = null;
				Dictionary<string, ViewDrafting> boyJvfTfNk5 = new Dictionary<string, ViewDrafting>(StringComparer.Ordinal);
				ViewDrafting viewDrafting2;
				using (Transaction transaction = new Transaction(gJqlm2tvOSu, "HT Truss: kiểu nét & view"))
				{
					transaction.Start();
					wQylmIjbgps = k8HlmvCQNtX();
					viewDrafting2 = IiRlmJ4w0kh(ViewName(payload.TrussName, "MAT-DUNG"), (int)trussShopDrawingOptions.ElevationScale);
					if (viewDrafting2 != null)
					{
						orblmbkH7Dk(viewDrafting2.Id);
					}
					foreach (GussetJointDetail joint in trussShopDrawingData.Joints)
					{
						ViewDrafting viewDrafting3 = IiRlmJ4w0kh(ViewName(payload.TrussName, "NUT-" + TOQlmRYlRf3(joint.NodeKey)), (int)trussShopDrawingOptions.GussetDetailScale);
						if (viewDrafting3 != null)
						{
							orblmbkH7Dk(viewDrafting3.Id);
							boyJvfTfNk5[joint.NodeKey] = viewDrafting3;
						}
					}
					viewDrafting = IiRlmJ4w0kh(ViewName(payload.TrussName, "BANG"), 1);
					if (viewDrafting != null)
					{
						orblmbkH7Dk(viewDrafting.Id);
					}
					Stopwatch stopwatch2 = Stopwatch.StartNew();
					transaction.Commit();
					Log($"[TIME] Commit T1 (kieu net & view): {stopwatch2.ElapsedMilliseconds} ms");
				}
				if (viewDrafting2 != null)
				{
					Stopwatch stopwatch3 = Stopwatch.StartNew();
					using (Transaction transaction2 = new Transaction(gJqlm2tvOSu, "HT Truss: vẽ nội dung"))
					{
						transaction2.Start();
						DraftingCanvas draftingCanvas2 = new DraftingCanvas(gJqlm2tvOSu, viewDrafting2, wQylmIjbgps, Log);
						new TrussElevationDrawer(draftingCanvas2, Log).VNflTT9AAPo(trussShopDrawingData);
						draftingCanvas2.XKdlczNoeAa();
						d8olmPQSdHD(draftingCanvas2);
						foreach (GussetJointDetail joint2 in trussShopDrawingData.Joints)
						{
							if (boyJvfTfNk5.TryGetValue(joint2.NodeKey, out var value))
							{
								DraftingCanvas draftingCanvas3 = new DraftingCanvas(gJqlm2tvOSu, value, wQylmIjbgps, Log);
								new GussetSideViewDrawer(draftingCanvas3, Log).OmGlTbyB77V(joint2);
								draftingCanvas3.XKdlczNoeAa();
								d8olmPQSdHD(draftingCanvas3);
							}
						}
						if (viewDrafting != null)
						{
							DraftingCanvas draftingCanvas4 = new DraftingCanvas(gJqlm2tvOSu, viewDrafting, wQylmIjbgps, Log);
							new TrussBomTableDrawer(draftingCanvas4, Log).jWxlTfKevv0(trussShopDrawingData);
							d8olmPQSdHD(draftingCanvas4);
						}
						Log($"[TIME] Ve xong noi dung: {stopwatch3.ElapsedMilliseconds} ms");
						Stopwatch stopwatch4 = Stopwatch.StartNew();
						transaction2.Commit();
						Log($"[TIME] Commit T2 (ve noi dung): {stopwatch4.ElapsedMilliseconds} ms");
					}
					if (trussShopDrawingOptions.CreateSheet)
					{
						Stopwatch stopwatch5 = Stopwatch.StartNew();
						using (Transaction transaction3 = new Transaction(gJqlm2tvOSu, "HT Truss: sheet & viewport"))
						{
							transaction3.Start();
							TrussSheetBuilder trussSheetBuilder = new TrussSheetBuilder(gJqlm2tvOSu, Log);
							List<ViewDrafting> ilist_ = (from j in trussShopDrawingData.Joints
								where boyJvfTfNk5.ContainsKey(j.NodeKey)
								select boyJvfTfNk5[j.NodeKey]).ToList();
							List<ViewSheet> list = trussSheetBuilder.b9jlTqKt9V7(payload.TrussName, trussShopDrawingOptions.SheetNumberPrefix, viewDrafting2, ilist_, viewDrafting);
							bLclmfpfHZI.ViewportCount = trussSheetBuilder.ViewportCount;
							bLclmfpfHZI.SheetCount = list.Count;
							foreach (string sheetNumber in trussSheetBuilder.SheetNumbers)
							{
								bLclmfpfHZI.CreatedSheetNumbers.Add(sheetNumber);
							}
							transaction3.Commit();
						}
						Log($"[TIME] T3 (sheet & viewport): {stopwatch5.ElapsedMilliseconds} ms");
					}
					Stopwatch stopwatch6 = Stopwatch.StartNew();
					transactionGroup.Commit();
					Log($"[TIME] TransactionGroup.Commit: {stopwatch6.ElapsedMilliseconds} ms");
					List<ElementId> list2 = new List<ElementId> { viewDrafting2.Id };
					list2.AddRange(boyJvfTfNk5.Values.Select((ViewDrafting v) => v.Id));
					if (viewDrafting != null)
					{
						list2.Add(viewDrafting.Id);
					}
					Stopwatch stopwatch7 = Stopwatch.StartNew();
					gN1lmrWhyjX(list2);
					Log($"[TIME] VerifyCounts: {stopwatch7.ElapsedMilliseconds} ms");
					bLclmfpfHZI.ViewCount = list2.Count;
					bLclmfpfHZI.CreatedViewNames.Add(viewDrafting2.Name);
					foreach (ViewDrafting value2 in boyJvfTfNk5.Values)
					{
						bLclmfpfHZI.CreatedViewNames.Add(value2.Name);
					}
					if (viewDrafting != null)
					{
						bLclmfpfHZI.CreatedViewNames.Add(viewDrafting.Name);
					}
					bLclmfpfHZI.Success = bLclmfpfHZI.DetailCurveCount > 0;
					bLclmfpfHZI.Message = R5xlmXakZOX(viewDrafting2.Name);
					return bLclmfpfHZI;
				}
				transactionGroup.RollBack();
				bLclmfpfHZI.Message = "Không tạo được Drafting View. Kiểm tra project có ViewFamilyType loại Drafting không.";
				Log("[FAIL] " + bLclmfpfHZI.Message);
				return bLclmfpfHZI;
			}
			catch (Exception ex2)
			{
				Log("[FATAL] " + ex2);
				try
				{
					if (transactionGroup.HasStarted() && !transactionGroup.HasEnded())
					{
						transactionGroup.RollBack();
					}
				}
				catch
				{
				}
				bLclmfpfHZI.Success = false;
				bLclmfpfHZI.Message = "Lỗi tạo bản vẽ: " + ex2.Message + "\nXem log: " + LogFilePath;
				return bLclmfpfHZI;
			}
			finally
			{
				try
				{
					transactionGroup.Dispose();
				}
				catch
				{
				}
				Log($"[TIME] TONG CONG: {stopwatch.ElapsedMilliseconds} ms");
				Log("===== KET THUC =====");
			}
		}
		bLclmfpfHZI.Message = "Không có tài liệu Revit đang mở.";
		return bLclmfpfHZI;
	}

	private void d8olmPQSdHD(DraftingCanvas draftingCanvas_0)
	{
		bLclmfpfHZI.DetailCurveCount += draftingCanvas_0.CreatedCurves;
		bLclmfpfHZI.TextNoteCount += draftingCanvas_0.CreatedTexts;
		bLclmfpfHZI.DimensionCount += draftingCanvas_0.CreatedDims;
		bLclmfpfHZI.FilledRegionCount += draftingCanvas_0.CreatedRegions;
	}

	private static string ViewName(string trussName, string suffix)
	{
		string text = ((!string.IsNullOrWhiteSpace(trussName)) ? trussName.Trim() : "DAN");
		return "TR-" + text + "-" + suffix;
	}

	private static string TOQlmRYlRf3(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "X";
		}
		char[] array = string_0.Where((char ch) => char.IsLetterOrDigit(ch) || ch == '_' || ch == '-').ToArray();
		if (array.Length == 0)
		{
			return "X";
		}
		return new string(array);
	}

	private ViewDrafting IiRlmJ4w0kh(string string_0, int int_0)
	{
		try
		{
			if (Eiglmy5Od4c == null)
			{
				Eiglmy5Od4c = new Dictionary<string, ViewDrafting>(StringComparer.OrdinalIgnoreCase);
				foreach (ViewDrafting item in from ViewDrafting v in new FilteredElementCollector(gJqlm2tvOSu).OfClass(typeof(ViewDrafting))
					where !v.IsTemplate
					select v)
				{
					Eiglmy5Od4c[item.Name] = item;
				}
			}
			if (!Eiglmy5Od4c.TryGetValue(string_0, out var value))
			{
				if (G9ylmSR84jy == null)
				{
					G9ylmSR84jy = new FilteredElementCollector(gJqlm2tvOSu).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType t) => t.ViewFamily == ViewFamily.Drafting);
				}
				if (G9ylmSR84jy == null)
				{
					Warn("Project không có ViewFamilyType loại Drafting.");
					return null;
				}
				ViewDrafting viewDrafting = ViewDrafting.Create(gJqlm2tvOSu, G9ylmSR84jy.Id);
				if (viewDrafting != null)
				{
					try
					{
						viewDrafting.Name = string_0;
					}
					catch (Exception ex)
					{
						Log("[View] Dat ten '" + string_0 + "' that bai: " + ex.Message);
					}
					EADlmDxR4Aq(viewDrafting, int_0);
					Eiglmy5Od4c[viewDrafting.Name] = viewDrafting;
					Log($"[View] Tao view '{viewDrafting.Name}' scale 1:{viewDrafting.Scale}");
					return viewDrafting;
				}
				return null;
			}
			Log("[View] Dung lai view co san '" + string_0 + "'");
			EADlmDxR4Aq(value, int_0);
			return value;
		}
		catch (Exception ex2)
		{
			Warn("Tạo Drafting View thất bại: " + ex2.Message);
			return null;
		}
	}

	private void EADlmDxR4Aq(View view_0, int int_0)
	{
		try
		{
			if (int_0 > 0)
			{
				view_0.Scale = int_0;
			}
		}
		catch (Exception ex)
		{
			Log($"[View] Dat scale {int_0} that bai: {ex.Message}");
		}
	}

	private void orblmbkH7Dk(ElementId elementId_0)
	{
		try
		{
			List<ElementId> list = (from e in new FilteredElementCollector(gJqlm2tvOSu, elementId_0).WhereElementIsNotElementType()
				where e is DetailCurve || e is TextNote || e is Dimension || e is FilledRegion || e is IndependentTag
				select e.Id).ToList();
			if (list.Count != 0)
			{
				gJqlm2tvOSu.Delete(list);
				Log($"[View] Xoa {list.Count} doi tuong cu trong view {elementId_0}");
			}
		}
		catch (Exception ex)
		{
			Log("[View] ClearViewContents that bai: " + ex.Message);
		}
	}

	private TrussDrawingStyles k8HlmvCQNtX()
	{
		TrussDrawingStyles trussDrawingStyles = new TrussDrawingStyles
		{
			J4llcuOwVni = QTblmBYiDqE("HT_TrussOutline", 4, new Color(0, 0, 0)),
			Centerline = QTblmBYiDqE("HT_TrussCenterline", 1, new Color(128, 128, 160)),
			sGdlc1WncNE = QTblmBYiDqE("HT_TrussThin", 1, new Color(120, 120, 120)),
			NY5lc7fs06G = QTblmBYiDqE("HT_TrussTable", 2, new Color(0, 0, 0)),
			fIvlcOaDttJ = BZJlmhfWOIQ(),
			d19lcqIVuH9 = RCvlmwqjx7O(),
			TLulcgcmyTL = uaNlmQbQgJ0(),
			vv9lcaqisfX = bGelm6FNuwq()
		};
		Log($"[Style] Outline={((Element)trussDrawingStyles.J4llcuOwVni)?.Name} Centerline={((Element)trussDrawingStyles.Centerline)?.Name} Invisible={((!(trussDrawingStyles.fIvlcOaDttJ == ElementId.InvalidElementId)) ? "co" : "KHONG CO")} Text={((Element)trussDrawingStyles.d19lcqIVuH9)?.Name} Dim={((Element)trussDrawingStyles.TLulcgcmyTL)?.Name} Fill={((!(trussDrawingStyles.vv9lcaqisfX == ElementId.InvalidElementId)) ? "co" : "KHONG CO")}");
		if (trussDrawingStyles.TLulcgcmyTL == null)
		{
			Warn("Project không có DimensionType — bản vẽ sẽ không có chuỗi kích thước.");
		}
		if (trussDrawingStyles.d19lcqIVuH9 == null)
		{
			Warn("Project không có TextNoteType — bản vẽ sẽ không có chữ.");
		}
		return trussDrawingStyles;
	}

	private GraphicsStyle QTblmBYiDqE(string string_0, int int_0, Color color_0)
	{
		try
		{
			GraphicsStyle graphicsStyle = new FilteredElementCollector(gJqlm2tvOSu).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle g) => g.Name == string_0 && g.GraphicsStyleType == GraphicsStyleType.Projection);
			if (graphicsStyle != null)
			{
				return graphicsStyle;
			}
			Categories categories = gJqlm2tvOSu.Settings.Categories;
			Category category = categories.get_Item(BuiltInCategory.OST_Lines);
			if (category != null)
			{
				Category category2 = categories.NewSubcategory(category, string_0);
				if (category2 != null)
				{
					try
					{
						category2.LineColor = color_0;
					}
					catch
					{
					}
					try
					{
						category2.SetLineWeight(int_0, GraphicsStyleType.Projection);
					}
					catch
					{
					}
					if (string_0.IndexOf("Centerline", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						ElementId elementId = bU6lmGEKH6H("center", "tim", "dash", "gach");
						if (elementId != ElementId.InvalidElementId)
						{
							try
							{
								category2.SetLinePatternId(elementId, GraphicsStyleType.Projection);
							}
							catch (Exception ex)
							{
								Log("[Style] Dat net gach-cham that bai: " + ex.Message);
							}
						}
					}
					gJqlm2tvOSu.Regenerate();
					Log($"[Style] Tao line style '{string_0}' weight {int_0}");
					return category2.GetGraphicsStyle(GraphicsStyleType.Projection);
				}
				return null;
			}
			return null;
		}
		catch (Exception ex2)
		{
			Log("[Style] GetOrCreateLineStyle('" + string_0 + "') that bai: " + ex2.Message);
			return null;
		}
	}

	private ElementId bU6lmGEKH6H(params string[] keywords)
	{
		try
		{
			List<LinePatternElement> source = new FilteredElementCollector(gJqlm2tvOSu).OfClass(typeof(LinePatternElement)).Cast<LinePatternElement>().ToList();
			foreach (string nRsJvX9e1lC in keywords)
			{
				LinePatternElement linePatternElement = source.FirstOrDefault((LinePatternElement p) => p.Name.IndexOf(nRsJvX9e1lC, StringComparison.OrdinalIgnoreCase) >= 0);
				if (linePatternElement != null)
				{
					return linePatternElement.Id;
				}
			}
		}
		catch (Exception ex)
		{
			Log("[Style] FindLinePattern that bai: " + ex.Message);
		}
		return ElementId.InvalidElementId;
	}

	private ElementId BZJlmhfWOIQ()
	{
		try
		{
			Category category = gJqlm2tvOSu.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
			if (category == null)
			{
				return ElementId.InvalidElementId;
			}
			foreach (Category subCategory in category.SubCategories)
			{
				if (subCategory.Name.Equals("<Invisible lines>", StringComparison.OrdinalIgnoreCase))
				{
					GraphicsStyle graphicsStyle = subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
					if (graphicsStyle != null)
					{
						return graphicsStyle.Id;
					}
				}
			}
			foreach (Category subCategory2 in category.SubCategories)
			{
				if (subCategory2.Name.IndexOf("invis", StringComparison.OrdinalIgnoreCase) >= 0 || subCategory2.Name.IndexOf("ẩn", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					GraphicsStyle graphicsStyle2 = subCategory2.GetGraphicsStyle(GraphicsStyleType.Projection);
					if (graphicsStyle2 != null)
					{
						return graphicsStyle2.Id;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("[Style] FindInvisibleLineStyleId that bai: " + ex.Message);
		}
		Log("[Style] Khong tim thay '<Invisible lines>' -> tu tao HT_TrussInvisible (mau trang).");
		GraphicsStyle graphicsStyle3 = QTblmBYiDqE("HT_TrussInvisible", 1, new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue));
		object obj;
		if (graphicsStyle3 == null)
		{
			obj = null;
		}
		else
		{
			obj = graphicsStyle3.Id;
			if (obj != null)
			{
				goto IL_017a;
			}
		}
		obj = ElementId.InvalidElementId;
		goto IL_017a;
		IL_017a:
		return (ElementId)obj;
	}

	private TextNoteType RCvlmwqjx7O()
	{
		List<TextNoteType> list = new FilteredElementCollector(gJqlm2tvOSu).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().ToList();
		if (list.Count != 0)
		{
			return list.FirstOrDefault((TextNoteType t) => t.Name.IndexOf("HT", StringComparison.OrdinalIgnoreCase) >= 0) ?? list.FirstOrDefault((TextNoteType t) => t.Name.Contains("2.5")) ?? list.FirstOrDefault((TextNoteType t) => t.Name.Contains("2,5")) ?? list.First();
		}
		return null;
	}

	private DimensionType uaNlmQbQgJ0()
	{
		List<DimensionType> list = new FilteredElementCollector(gJqlm2tvOSu).OfClass(typeof(DimensionType)).Cast<DimensionType>().Where((DimensionType t) =>
		{
			try
			{
				return t.StyleType == DimensionStyleType.Linear;
			}
			catch
			{
				return false;
			}
		})
			.ToList();
		if (list.Count == 0)
		{
			return null;
		}
		return list.FirstOrDefault((DimensionType t) => t.Name.IndexOf("HT", StringComparison.OrdinalIgnoreCase) >= 0) ?? list.First();
	}

	private ElementId bGelm6FNuwq()
	{
		FilledRegionType? filledRegionType = new FilteredElementCollector(gJqlm2tvOSu).OfClass(typeof(FilledRegionType)).Cast<FilledRegionType>().FirstOrDefault();
		object obj;
		if (filledRegionType != null)
		{
			obj = filledRegionType.Id;
			if (obj != null)
			{
				goto IL_003b;
			}
		}
		else
		{
			obj = null;
		}
		obj = ElementId.InvalidElementId;
		goto IL_003b;
		IL_003b:
		return (ElementId)obj;
	}

	private void gN1lmrWhyjX(IEnumerable<ElementId> ienumerable_0)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (ElementId item in ienumerable_0)
		{
			try
			{
				List<Element> source = new FilteredElementCollector(gJqlm2tvOSu, item).WhereElementIsNotElementType().ToList();
				num += Enumerable.Count(source, (Element e) => e is DetailCurve);
				num2 += Enumerable.Count(source, (Element e) => e is TextNote);
				num3 += Enumerable.Count(source, (Element e) => e is Dimension);
				num4 += Enumerable.Count(source, (Element e) => e is FilledRegion);
			}
			catch (Exception ex)
			{
				Log($"[VERIFY] Doc view {item} that bai: {ex.Message}");
			}
		}
		Log($"[VERIFY] DetailCurve dem={num} bo dem={bLclmfpfHZI.DetailCurveCount}");
		Log($"[VERIFY] TextNote   dem={num2} bo dem={bLclmfpfHZI.TextNoteCount}");
		Log($"[VERIFY] Dimension  dem={num3} bo dem={bLclmfpfHZI.DimensionCount}");
		Log($"[VERIFY] FilledReg  dem={num4} bo dem={bLclmfpfHZI.FilledRegionCount}");
		if (num < bLclmfpfHZI.DetailCurveCount)
		{
			Warn($"Số DetailCurve thực tế ({num}) ÍT HƠN số đã tạo ({bLclmfpfHZI.DetailCurveCount}).");
		}
		if (num2 != bLclmfpfHZI.TextNoteCount)
		{
			Warn($"Số TextNote lệch: thực tế {num2}, đã tạo {bLclmfpfHZI.TextNoteCount}.");
		}
		if (num3 != bLclmfpfHZI.DimensionCount)
		{
			Warn($"Số Dimension lệch: thực tế {num3}, đã tạo {bLclmfpfHZI.DimensionCount}.");
		}
		if (bLclmfpfHZI.DimensionCount == 0)
		{
			Warn("KHÔNG tạo được chuỗi kích thước nào — xem log để biết NewDimension hỏng ở đâu.");
		}
	}

	private string R5xlmXakZOX(string string_0)
	{
		List<string> list = new List<string>
		{
			bLclmfpfHZI.Success ? "Đã tạo bản vẽ chế tạo." : "KHÔNG vẽ được nội dung nào.",
			$"{bLclmfpfHZI.ViewCount} view (mặt đứng + chi tiết nút + bảng)",
			$"Nét: {bLclmfpfHZI.DetailCurveCount}  |  Chữ: {bLclmfpfHZI.TextNoteCount}  |  Kích thước: {bLclmfpfHZI.DimensionCount}  |  Tô: {bLclmfpfHZI.FilledRegionCount}"
		};
		if (bLclmfpfHZI.SheetCount > 0)
		{
			list.Add($"Sheet: {string.Join(", ", bLclmfpfHZI.CreatedSheetNumbers)}  ({bLclmfpfHZI.ViewportCount} viewport)");
		}
		if (bLclmfpfHZI.Warnings.Count > 0)
		{
			list.Add($"⚠ {bLclmfpfHZI.Warnings.Count} cảnh báo — mở log để xem.");
		}
		return string.Join("\n", list);
	}

	private void Warn(string w)
	{
		bLclmfpfHZI?.Warnings.Add(w);
		Log("[WARN] " + w);
	}

	private static void Log(string msg)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(LogFilePath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.AppendAllText(LogFilePath, $"[{DateTime.Now:HH:mm:ss.fff}] {msg}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private static void EpGlm0eNWfD()
	{
		try
		{
			FileInfo fileInfo = new FileInfo(LogFilePath);
			if (fileInfo.Exists && fileInfo.Length >= 2097152L)
			{
				string text = LogFilePath + ".1";
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				File.Move(LogFilePath, text);
			}
		}
		catch
		{
		}
	}

	internal static bool pWZIxmQv4b8ifYxq9fqm()
	{
		return bZy47DQvEC2fbtlpmm0T == null;
	}
}
