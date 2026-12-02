using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.Truss.Handlers;
using HtStructural.Addin.Features.Modeling.Truss.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class TrussActionHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private TrussHandlerMode c7YlnKeH5Yr;

	[CompilerGenerated]
	private List<TrussNodeData> aJHlnEt5dfN;

	[CompilerGenerated]
	private List<TrussMemberData> aWbln4lDdbn;

	[CompilerGenerated]
	private string bVDlnoTyviJ;

	[CompilerGenerated]
	private bool UR0lnkZohb7;

	[CompilerGenerated]
	private double y0alnARi9PW;

	[CompilerGenerated]
	private double RdElnFla83d;

	[CompilerGenerated]
	private double RfNlnY23SbM;

	[CompilerGenerated]
	private double HhclndWVXNQ;

	[CompilerGenerated]
	private string k8Plnp7YXkg;

	[CompilerGenerated]
	private double lBtlntfQDaS = 10.0;

	[CompilerGenerated]
	private double iY9lnzdjmFq = 40.0;

	[CompilerGenerated]
	private double ymNlsV3RE6q = 20.0;

	[CompilerGenerated]
	private double RkDlsnYAMy8 = 150.0;

	[CompilerGenerated]
	private bool xwylsskhCCK = true;

	[CompilerGenerated]
	private GussetChordAttachment ExklsHq7Sa8;

	[CompilerGenerated]
	private double Cv8lsUXyWjq = 15.0;

	[CompilerGenerated]
	private double HXYlsLmthxW = 15.0;

	[CompilerGenerated]
	private Dictionary<int, GussetJointConfig> bvGlsCgJxJd;

	[CompilerGenerated]
	private Action<TrussPlacementInfo> Tu9lsiewZni;

	[CompilerGenerated]
	private Action<bool, int, string, string> RXNlsef2GXf;

	[CompilerGenerated]
	private TrussShopDrawingPayload pOdlsldKBl6;

	[CompilerGenerated]
	private Action<TrussShopDrawingResult> LHdlsMKF6OQ;

	[CompilerGenerated]
	private List<DrawingSheetPage> Fx8ls9S9P4i;

	[CompilerGenerated]
	private int ibElsxKj2XZ = 10;

	[CompilerGenerated]
	private string BxllsmHq1p6 = "DAN";

	[CompilerGenerated]
	private string PC6lsjxATaL = "KT-DT";

	[CompilerGenerated]
	private bool qUalsNM9ewd = true;

	[CompilerGenerated]
	private Action<string> LbAlscMHwhK;

	private static object aJGwnEQb1feYLQArD3Q6;

	public TrussHandlerMode Mode
	{
		[CompilerGenerated]
		get
		{
			return c7YlnKeH5Yr;
		}
		[CompilerGenerated]
		set
		{
			c7YlnKeH5Yr = value;
		}
	}

	public List<TrussNodeData> Nodes
	{
		[CompilerGenerated]
		get
		{
			return aJHlnEt5dfN;
		}
		[CompilerGenerated]
		set
		{
			aJHlnEt5dfN = value;
		}
	}

	public List<TrussMemberData> Members
	{
		[CompilerGenerated]
		get
		{
			return aWbln4lDdbn;
		}
		[CompilerGenerated]
		set
		{
			aWbln4lDdbn = value;
		}
	}

	public string TrussName
	{
		[CompilerGenerated]
		get
		{
			return bVDlnoTyviJ;
		}
		[CompilerGenerated]
		set
		{
			bVDlnoTyviJ = value;
		}
	}

	public bool HasPickedPlacement
	{
		[CompilerGenerated]
		get
		{
			return UR0lnkZohb7;
		}
		[CompilerGenerated]
		set
		{
			UR0lnkZohb7 = value;
		}
	}

	public double PlacementXFt
	{
		[CompilerGenerated]
		get
		{
			return y0alnARi9PW;
		}
		[CompilerGenerated]
		set
		{
			y0alnARi9PW = value;
		}
	}

	public double PlacementYFt
	{
		[CompilerGenerated]
		get
		{
			return RdElnFla83d;
		}
		[CompilerGenerated]
		set
		{
			RdElnFla83d = value;
		}
	}

	public double PlacementZFt
	{
		[CompilerGenerated]
		get
		{
			return RfNlnY23SbM;
		}
		[CompilerGenerated]
		set
		{
			RfNlnY23SbM = value;
		}
	}

	public double PlacementRotationRad
	{
		[CompilerGenerated]
		get
		{
			return HhclndWVXNQ;
		}
		[CompilerGenerated]
		set
		{
			HhclndWVXNQ = value;
		}
	}

	public string CustomTemplateOrFamilyPath
	{
		[CompilerGenerated]
		get
		{
			return k8Plnp7YXkg;
		}
		[CompilerGenerated]
		set
		{
			k8Plnp7YXkg = value;
		}
	}

	public double GussetPlateThickness
	{
		[CompilerGenerated]
		get
		{
			return lBtlntfQDaS;
		}
		[CompilerGenerated]
		set
		{
			lBtlntfQDaS = value;
		}
	}

	public double GussetMemberClearanceGap
	{
		[CompilerGenerated]
		get
		{
			return iY9lnzdjmFq;
		}
		[CompilerGenerated]
		set
		{
			iY9lnzdjmFq = value;
		}
	}

	public double GussetEdgeClearanceGap
	{
		[CompilerGenerated]
		get
		{
			return ymNlsV3RE6q;
		}
		[CompilerGenerated]
		set
		{
			ymNlsV3RE6q = value;
		}
	}

	public double GussetLapLength
	{
		[CompilerGenerated]
		get
		{
			return RkDlsnYAMy8;
		}
		[CompilerGenerated]
		set
		{
			RkDlsnYAMy8 = value;
		}
	}

	public bool CreateGussetPlates
	{
		[CompilerGenerated]
		get
		{
			return xwylsskhCCK;
		}
		[CompilerGenerated]
		set
		{
			xwylsskhCCK = value;
		}
	}

	public GussetChordAttachment GussetChordAttachment
	{
		[CompilerGenerated]
		get
		{
			return ExklsHq7Sa8;
		}
		[CompilerGenerated]
		set
		{
			ExklsHq7Sa8 = value;
		}
	}

	public double GussetEdgeProtrusionTop
	{
		[CompilerGenerated]
		get
		{
			return Cv8lsUXyWjq;
		}
		[CompilerGenerated]
		set
		{
			Cv8lsUXyWjq = value;
		}
	}

	public double GussetEdgeProtrusionBottom
	{
		[CompilerGenerated]
		get
		{
			return HXYlsLmthxW;
		}
		[CompilerGenerated]
		set
		{
			HXYlsLmthxW = value;
		}
	}

	public Dictionary<int, GussetJointConfig> CustomJointsCache
	{
		[CompilerGenerated]
		get
		{
			return bvGlsCgJxJd;
		}
		[CompilerGenerated]
		set
		{
			bvGlsCgJxJd = value;
		}
	}

	public Action<TrussPlacementInfo> OnPickCompleted
	{
		[CompilerGenerated]
		get
		{
			return Tu9lsiewZni;
		}
		[CompilerGenerated]
		set
		{
			Tu9lsiewZni = value;
		}
	}

	public Action<bool, int, string, string> OnGenerateCompleted
	{
		[CompilerGenerated]
		get
		{
			return RXNlsef2GXf;
		}
		[CompilerGenerated]
		set
		{
			RXNlsef2GXf = value;
		}
	}

	public TrussShopDrawingPayload ShopDrawingPayload
	{
		[CompilerGenerated]
		get
		{
			return pOdlsldKBl6;
		}
		[CompilerGenerated]
		set
		{
			pOdlsldKBl6 = value;
		}
	}

	public Action<TrussShopDrawingResult> OnShopDrawingCompleted
	{
		[CompilerGenerated]
		get
		{
			return LHdlsMKF6OQ;
		}
		[CompilerGenerated]
		set
		{
			LHdlsMKF6OQ = value;
		}
	}

	public List<DrawingSheetPage> DraftScenePages
	{
		[CompilerGenerated]
		get
		{
			return Fx8ls9S9P4i;
		}
		[CompilerGenerated]
		set
		{
			Fx8ls9S9P4i = value;
		}
	}

	public int DraftSceneScale
	{
		[CompilerGenerated]
		get
		{
			return ibElsxKj2XZ;
		}
		[CompilerGenerated]
		set
		{
			ibElsxKj2XZ = value;
		}
	}

	public string DraftSceneTitle
	{
		[CompilerGenerated]
		get
		{
			return BxllsmHq1p6;
		}
		[CompilerGenerated]
		set
		{
			BxllsmHq1p6 = value;
		}
	}

	public string DraftSceneSheetPrefix
	{
		[CompilerGenerated]
		get
		{
			return PC6lsjxATaL;
		}
		[CompilerGenerated]
		set
		{
			PC6lsjxATaL = value;
		}
	}

	public bool DraftSceneCreateSheet
	{
		[CompilerGenerated]
		get
		{
			return qUalsNM9ewd;
		}
		[CompilerGenerated]
		set
		{
			qUalsNM9ewd = value;
		}
	}

	public Action<string> OnDraftSceneExportCompleted
	{
		[CompilerGenerated]
		get
		{
			return LbAlscMHwhK;
		}
		[CompilerGenerated]
		set
		{
			LbAlscMHwhK = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument != null && uIDocument.Document != null)
		{
			switch (Mode)
			{
			case TrussHandlerMode.GenerateShopDrawing:
				Qgfln7tHYvy(uIDocument.Document);
				break;
			case TrussHandlerMode.GenerateTruss:
				niClng8PHsa(uIDocument.Document);
				break;
			case TrussHandlerMode.ExportDraftScenePages:
				hsxln5Mb7I1(uiapplication_0);
				break;
			case TrussHandlerMode.PickTwoPoints:
				rgjlnOUjsBS(uIDocument);
				break;
			}
		}
	}

	private void hsxln5Mb7I1(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
			Document document = uIDocument?.Document;
			if (document == null)
			{
				OnDraftSceneExportCompleted?.Invoke("Chưa mở dự án Revit.");
			}
			else if (document.IsFamilyDocument)
			{
				OnDraftSceneExportCompleted?.Invoke("Không xuất được trong môi trường Family. Hãy mở file dự án.");
			}
			else if (DraftScenePages != null && DraftScenePages.Count != 0)
			{
				ElementId elementId = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol)).FirstElementId();
				string B9XJRyDCPKE = PHBln1DBYYw(DraftSceneTitle);
				List<ViewSheet> source = (from ViewSheet s in new FilteredElementCollector(document).OfClass(typeof(ViewSheet))
					where !s.IsTemplate && !s.IsPlaceholder
					select s).ToList();
				HashSet<string> BAkJRIp5tMJ = new HashSet<string>(source.Select((ViewSheet s) => s.SheetNumber), StringComparer.OrdinalIgnoreCase);
				View view = null;
				int num = 0;
				int num2 = 0;
				int num3 = Math.Max(1, DraftSceneScale);
				using (TransactionGroup transactionGroup = new TransactionGroup(document, "HT: Xuất bản vẽ chế tạo Dàn thép"))
				{
					transactionGroup.Start();
					RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(document, num3);
					revitDraftingRenderer.T4ysjDrZVID();
					for (int num4 = 0; num4 < DraftScenePages.Count; num4++)
					{
						DrawingSheetPage g5SJRWp8c3E = DraftScenePages[num4];
						string string_ = $"HT_DAN {B9XJRyDCPKE} - {g5SJRWp8c3E.Index:00}";
						if (!DraftSceneCreateSheet || elementId == null || elementId == ElementId.InvalidElementId)
						{
							ViewDrafting viewDrafting = revitDraftingRenderer.PPnsjbRwxnk(g5SJRWp8c3E.Scene, string_);
							if (viewDrafting != null)
							{
								num2++;
								if (view == null)
								{
									view = viewDrafting;
								}
							}
							continue;
						}
						DraftingSheetResult draftingSheetResult2 = revitDraftingRenderer.vJ4sjvsTXyd(g5SJRWp8c3E.Scene, string_, elementId, null, (ViewSheet sheet) =>
						{
							string string_2 = (string.IsNullOrWhiteSpace(DraftSceneSheetPrefix) ? "KT-DT" : DraftSceneSheetPrefix.Trim());
							string text = eVnlnu3cSHL(BAkJRIp5tMJ, string_2);
							try
							{
								sheet.SheetNumber = text;
								BAkJRIp5tMJ.Add(text);
							}
							catch
							{
							}
							try
							{
								sheet.Name = "BẢN VẼ DÀN " + B9XJRyDCPKE + ((DraftScenePages.Count <= 1) ? "" : $" ({g5SJRWp8c3E.Index}/{DraftScenePages.Count})");
							}
							catch
							{
							}
						});
						if (draftingSheetResult2?.Sheet != null)
						{
							num++;
							if (view == null)
							{
								view = draftingSheetResult2.Sheet;
							}
						}
						if (draftingSheetResult2?.View != null)
						{
							num2++;
						}
					}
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
				string obj2 = ((num <= 0) ? $"Đã xuất {num2} Drafting View trong Revit thành công." : $"Đã xuất {num2} Drafting View và dàn lên {num} Sheet Revit thành công.");
				OnDraftSceneExportCompleted?.Invoke(obj2);
			}
			else
			{
				OnDraftSceneExportCompleted?.Invoke("Chưa có trang bản vẽ 2D nào để xuất.");
			}
		}
		catch (Exception ex)
		{
			Action<string> onDraftSceneExportCompleted = OnDraftSceneExportCompleted;
			if (onDraftSceneExportCompleted == null)
			{
				return;
			}
			Exception? innerException = ex.InnerException;
			object obj3;
			if (innerException == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = innerException.Message;
				if (obj3 != null)
				{
					goto IL_040e;
				}
			}
			obj3 = ex.Message;
			goto IL_040e;
			IL_040e:
			onDraftSceneExportCompleted("Lỗi xuất bản vẽ Revit: " + (string?)obj3);
		}
	}

	private static string eVnlnu3cSHL(HashSet<string> hashSet_0, string string_4)
	{
		for (int i = 1; i < 9999; i++)
		{
			string text = $"{string_4}-{i:00}";
			if (!hashSet_0.Contains(text))
			{
				return text;
			}
		}
		return string_4 + "-" + Guid.NewGuid().ToString("N").Substring(0, 4);
	}

	private static string PHBln1DBYYw(string string_4)
	{
		if (string.IsNullOrWhiteSpace(string_4))
		{
			return "DAN";
		}
		char[] array = new char[13]
		{
			'\\', ':', '{', '}', '[', ']', '|', ';', '<', '>',
			'?', '`', '~'
		};
		foreach (char oldChar in array)
		{
			string_4 = string_4.Replace(oldChar, '_');
		}
		return string_4.Trim();
	}

	private void Qgfln7tHYvy(Document document_0)
	{
		try
		{
			if (ShopDrawingPayload?.Members == null || ShopDrawingPayload.Members.Count == 0)
			{
				OnShopDrawingCompleted?.Invoke(new TrussShopDrawingResult
				{
					Success = false,
					Message = "Danh sách thanh dàn rỗng."
				});
			}
			else
			{
				TrussShopDrawingGenerator trussShopDrawingGenerator = new TrussShopDrawingGenerator(document_0);
				OnShopDrawingCompleted?.Invoke(trussShopDrawingGenerator.Generate(ShopDrawingPayload));
			}
		}
		catch (Exception ex)
		{
			Action<TrussShopDrawingResult> onShopDrawingCompleted = OnShopDrawingCompleted;
			if (onShopDrawingCompleted == null)
			{
				return;
			}
			TrussShopDrawingResult trussShopDrawingResult2 = new TrussShopDrawingResult
			{
				Success = false
			};
			Exception? innerException = ex.InnerException;
			object obj;
			if (innerException != null)
			{
				obj = innerException.Message;
				if (obj != null)
				{
					goto IL_00ac;
				}
			}
			else
			{
				obj = null;
			}
			obj = ex.Message;
			goto IL_00ac;
			IL_00ac:
			trussShopDrawingResult2.Message = "Lỗi tạo bản vẽ chế tạo: " + (string?)obj;
			trussShopDrawingResult2.LogPath = TrussShopDrawingGenerator.LogFilePath;
			onShopDrawingCompleted(trussShopDrawingResult2);
		}
	}

	private void rgjlnOUjsBS(UIDocument uidocument_0)
	{
		View activeView = uidocument_0.ActiveView;
		bool flag = activeView is ViewPlan;
		bool flag2 = activeView is View3D;
		if (flag || flag2)
		{
			try
			{
				XYZ xYZ = KZxlnq4pG5P(uidocument_0, flag, "ĐIỂM ĐẦU DÀN", "Chọn điểm đặt đầu tiên của hệ dàn (vị trí gối trái).");
				if (xYZ == null)
				{
					OnPickCompleted?.Invoke(null);
				}
				else
				{
					XYZ xYZ2 = KZxlnq4pG5P(uidocument_0, flag, "ĐIỂM CUỐI DÀN", "Chọn điểm thứ hai để xác định khẩu độ và hướng của hệ dàn.");
					if (xYZ2 != null)
					{
						double num = xYZ2.X - xYZ.X;
						double num2 = xYZ2.Y - xYZ.Y;
						double num3 = Math.Sqrt(num * num + num2 * num2) * 304.8;
						if (num3 < 1000.0)
						{
							OnPickCompleted?.Invoke(null);
							TaskDialog.Show("Chọn Điểm Đặt", $"Khoảng cách 2 điểm quá ngắn ({num3:F0} mm). Khẩu độ tối thiểu là 1000 mm.");
						}
						else
						{
							OnPickCompleted?.Invoke(new TrussPlacementInfo
							{
								XFt = xYZ.X,
								YFt = xYZ.Y,
								ZFt = xYZ.Z,
								RotationRad = Math.Atan2(num2, num),
								SpanMm = num3
							});
						}
					}
					else
					{
						OnPickCompleted?.Invoke(null);
					}
				}
				return;
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				OnPickCompleted?.Invoke(null);
				return;
			}
			catch (Exception ex2)
			{
				OnPickCompleted?.Invoke(null);
				TaskDialog.Show("Chọn Điểm Đặt", "Lỗi khi chọn điểm: " + ex2.Message);
				return;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
		}
		OnPickCompleted?.Invoke(null);
		TaskDialog.Show("Chọn Điểm Đặt", "View hiện tại ('" + activeView?.Name + "') không hỗ trợ chọn điểm.\n\nHãy chuyển sang View mặt bằng (chọn điểm tự do có snap) hoặc View 3D (chọn điểm trên cấu kiện có sẵn).");
	}

	private XYZ KZxlnq4pG5P(UIDocument uidocument_0, bool bool_3, string string_4, string string_5)
	{
		if (bool_3)
		{
			SelectionPromptBanner.Show(string_4, string_5, "Nhan ESC de huy");
			return uidocument_0.Selection.PickPoint(string_5);
		}
		SelectionPromptBanner.Show(string_4, string_5 + " Trong View 3D phải bấm lên cấu kiện có sẵn (đầu cột, mép sàn, dầm).", "Nhan ESC de huy");
		return uidocument_0.Selection.PickObject(ObjectType.PointOnElement, string_5)?.GlobalPoint;
	}

	private void niClng8PHsa(Document document_0)
	{
		try
		{
			if (Nodes == null || Members == null || Members.Count == 0)
			{
				OnGenerateCompleted?.Invoke(arg1: false, 0, "Failed", "Danh sách nút hoặc thanh dàn rỗng.");
				return;
			}
			TrussGenerator trussGenerator = new TrussGenerator(document_0);
			XYZ xyz_;
			double double_;
			Level level_;
			if (HasPickedPlacement)
			{
				xyz_ = new XYZ(PlacementXFt, PlacementYFt, PlacementZFt);
				double_ = PlacementRotationRad;
				level_ = (from Level level in new FilteredElementCollector(document_0).OfClass(typeof(Level))
					orderby Math.Abs(level.Elevation - PlacementZFt)
					select level).FirstOrDefault();
			}
			else
			{
				xyz_ = XYZ.Zero;
				double_ = 0.0;
				level_ = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
					orderby l.Elevation
					select l).FirstOrDefault();
			}
			int num = trussGenerator.uy5l9j9jBbx(Nodes, Members, xyz_, double_, level_, TrussName, bool_0: true, CustomTemplateOrFamilyPath, out var string_, out var string_2, GussetPlateThickness, GussetMemberClearanceGap, GussetEdgeClearanceGap, GussetLapLength, CreateGussetPlates, CustomJointsCache, GussetChordAttachment, GussetEdgeProtrusionTop, GussetEdgeProtrusionBottom);
			OnGenerateCompleted?.Invoke(num > 0, num, string_, string_2);
		}
		catch (Exception ex)
		{
			string text = ((ex.InnerException == null) ? ex.Message : ex.InnerException.Message);
			OnGenerateCompleted?.Invoke(arg1: false, 0, "Failed", "Lỗi sinh mô hình Revit: " + text);
		}
	}

	public string GetName()
	{
		return "TrussPlacementHandler";
	}

	[CompilerGenerated]
	private double zwSlnaeoKCn(Level level_0)
	{
		return Math.Abs(level_0.Elevation - PlacementZFt);
	}

	internal static bool DoXcONQb70430YRKHm6c()
	{
		return aJGwnEQb1feYLQArD3Q6 == null;
	}
}
