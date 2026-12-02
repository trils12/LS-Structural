using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.StairFamily.Handlers;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;
using HtStructural.Addin.Services.DraftingExport;
using HtStructural.Addin.Features.Rebar.Foundation.MongBang;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using Parameter = Autodesk.Revit.DB.Parameter;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class StairFamilyHandler : IExternalEventHandler
{
	private sealed class VytVixhUAC1RRx1ek7xb : ISelectionFilter
	{
		private static object Q5mks2yDPdYxgiJ336MH;

		public bool AllowElement(Element element_0)
		{
			if (!(element_0 is Stairs))
			{
				FamilyInstance familyInstance = element_0 as FamilyInstance;
				if (familyInstance?.Symbol != null)
				{
					if (!string.IsNullOrWhiteSpace(familyInstance.Symbol.LookupParameter("HT_Stair_DesignData")?.AsString()))
					{
						return true;
					}
					return !string.IsNullOrWhiteSpace(familyInstance.Symbol.LookupParameter("HT_Stair_DesignId")?.AsString());
				}
				return false;
			}
			return true;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool zOpP6UyDRXqGshX4pjv8()
		{
			return Q5mks2yDPdYxgiJ336MH == null;
		}
	}

	private sealed class oXbsDghUFs1G6BBXTQWO : ISelectionFilter
	{
		internal static object vsJdPvyDDrsTflYCZK3R;

		public bool AllowElement(Element element_0)
		{
			FamilySymbol familySymbol = (element_0 as FamilyInstance)?.Symbol;
			if (familySymbol == null)
			{
				return false;
			}
			if (familySymbol.LookupParameter("HT_Stair_DesignData") != null)
			{
				return true;
			}
			return familySymbol.LookupParameter("HT_Stair_Width") != null;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool YELlU0yDbwkxTVcRO1oD()
		{
			return vsJdPvyDDrsTflYCZK3R == null;
		}
	}

	[CompilerGenerated]
	private StairLayout wkZcqe97MmE;

	[CompilerGenerated]
	private string SFpcqlcYUDp;

	[CompilerGenerated]
	private string KuqcqMQLGLu;

	[CompilerGenerated]
	private bool D7Zcq93s1tk;

	[CompilerGenerated]
	private bool JAncqxOMQhe;

	[CompilerGenerated]
	private bool M9McqmcMMpQ = true;

	[CompilerGenerated]
	private Action<bool, string> VWVcqjdoCPB;

	[CompilerGenerated]
	private Action<bool, string> q9WcqNJLkos;

	[CompilerGenerated]
	private Action<StairLayout, string> vKkcqcId4Gg;

	[CompilerGenerated]
	private Action<StairImportedPlan, string> d1bcqTM96Ai;

	[CompilerGenerated]
	private Action<List<Stair2DDcnSegment>, string> AlJcq3ovchg;

	[CompilerGenerated]
	private ElementId S7UcqZJEndx = ElementId.InvalidElementId;

	[CompilerGenerated]
	private NativeStairOptions YbGcqPram4J;

	[CompilerGenerated]
	private StairViewCreationOptions nIOcqROY9yE;

	[CompilerGenerated]
	private Stair2DDrawingResult w0dcqJtIZoF;

	[CompilerGenerated]
	private bool aprcqDdQTln;

	[CompilerGenerated]
	private ElementId kuFcqbP1lXe = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId BVScqvKgTiy = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string WCwcqBUUqZf = "CT1";

	[CompilerGenerated]
	private string yB2cqGRQvrD = string.Empty;

	[CompilerGenerated]
	private string rO5cqhtHcRm = "CẦU THANG";

	[CompilerGenerated]
	private int buIcqw1b8UF = 1;

	[CompilerGenerated]
	private List<RebarScheduleRowItem> QnGcqQ7hgM4;

	[CompilerGenerated]
	private double KQecq6eUqaW = 25.0;

	[CompilerGenerated]
	private double HC2cqrDKiKa = 390.0;

	[CompilerGenerated]
	private double AA4cqXf3G8g = 277.0;

	[CompilerGenerated]
	private double jojcq0YDd19 = 20.0;

	[CompilerGenerated]
	private double Jxecq2JAbfy = 10.0;

	[CompilerGenerated]
	private ScheduleExportRequest vFPcqfy4J1s;

	[CompilerGenerated]
	private ElementId JvycqIjSxEB = ElementId.InvalidElementId;

	[CompilerGenerated]
	private XYZ iiwcqyGwdiv;

	[CompilerGenerated]
	private StairFamilyHandlerAction bv6cqSjc2Ki;

	private static object zukUierHfCpIWevuwOwm;

	public StairLayout Layout
	{
		[CompilerGenerated]
		get
		{
			return wkZcqe97MmE;
		}
		[CompilerGenerated]
		set
		{
			wkZcqe97MmE = value;
		}
	}

	public string TemplatePath
	{
		[CompilerGenerated]
		get
		{
			return SFpcqlcYUDp;
		}
		[CompilerGenerated]
		set
		{
			SFpcqlcYUDp = value;
		}
	}

	public string OutputPath
	{
		[CompilerGenerated]
		get
		{
			return KuqcqMQLGLu;
		}
		[CompilerGenerated]
		set
		{
			KuqcqMQLGLu = value;
		}
	}

	public bool LoadDirectlyToProject
	{
		[CompilerGenerated]
		get
		{
			return D7Zcq93s1tk;
		}
		[CompilerGenerated]
		set
		{
			D7Zcq93s1tk = value;
		}
	}

	public bool PlaceAtSourceLocation
	{
		[CompilerGenerated]
		get
		{
			return JAncqxOMQhe;
		}
		[CompilerGenerated]
		set
		{
			JAncqxOMQhe = value;
		}
	}

	public bool Generate3DRebarAfterPlace
	{
		[CompilerGenerated]
		get
		{
			return M9McqmcMMpQ;
		}
		[CompilerGenerated]
		set
		{
			M9McqmcMMpQ = value;
		}
	}

	public Action<bool, string> Completed
	{
		[CompilerGenerated]
		get
		{
			return VWVcqjdoCPB;
		}
		[CompilerGenerated]
		set
		{
			VWVcqjdoCPB = value;
		}
	}

	public Action<bool, string> Rebar3DCompleted
	{
		[CompilerGenerated]
		get
		{
			return q9WcqNJLkos;
		}
		[CompilerGenerated]
		set
		{
			q9WcqNJLkos = value;
		}
	}

	public Action<StairLayout, string> ReadCompleted
	{
		[CompilerGenerated]
		get
		{
			return vKkcqcId4Gg;
		}
		[CompilerGenerated]
		set
		{
			vKkcqcId4Gg = value;
		}
	}

	public Action<StairImportedPlan, string> DetailPlanReadCompleted
	{
		[CompilerGenerated]
		get
		{
			return d1bcqTM96Ai;
		}
		[CompilerGenerated]
		set
		{
			d1bcqTM96Ai = value;
		}
	}

	public Action<List<Stair2DDcnSegment>, string> DcnProfilePicked
	{
		[CompilerGenerated]
		get
		{
			return AlJcq3ovchg;
		}
		[CompilerGenerated]
		set
		{
			AlJcq3ovchg = value;
		}
	}

	public ElementId TargetViewIdToActivate
	{
		[CompilerGenerated]
		get
		{
			return S7UcqZJEndx;
		}
		[CompilerGenerated]
		set
		{
			S7UcqZJEndx = value;
		}
	}

	public NativeStairOptions NativeOptions
	{
		[CompilerGenerated]
		get
		{
			return YbGcqPram4J;
		}
		[CompilerGenerated]
		set
		{
			YbGcqPram4J = value;
		}
	}

	internal StairViewCreationOptions ViewOptions
	{
		[CompilerGenerated]
		get
		{
			return nIOcqROY9yE;
		}
		[CompilerGenerated]
		set
		{
			nIOcqROY9yE = value;
		}
	}

	internal Stair2DDrawingResult Drafting2DPage
	{
		[CompilerGenerated]
		get
		{
			return w0dcqJtIZoF;
		}
		[CompilerGenerated]
		set
		{
			w0dcqJtIZoF = value;
		}
	}

	public bool Drafting2DViewOnly
	{
		[CompilerGenerated]
		get
		{
			return aprcqDdQTln;
		}
		[CompilerGenerated]
		set
		{
			aprcqDdQTln = value;
		}
	}

	public ElementId Drafting2DTitleBlockSymbolId
	{
		[CompilerGenerated]
		get
		{
			return kuFcqbP1lXe;
		}
		[CompilerGenerated]
		set
		{
			kuFcqbP1lXe = value;
		}
	}

	public ElementId Drafting2DTargetSheetId
	{
		[CompilerGenerated]
		get
		{
			return BVScqvKgTiy;
		}
		[CompilerGenerated]
		set
		{
			BVScqvKgTiy = value;
		}
	}

	public string Drafting2DStairName
	{
		[CompilerGenerated]
		get
		{
			return WCwcqBUUqZf;
		}
		[CompilerGenerated]
		set
		{
			WCwcqBUUqZf = value;
		}
	}

	public string Drafting2DDesignId
	{
		[CompilerGenerated]
		get
		{
			return yB2cqGRQvrD;
		}
		[CompilerGenerated]
		set
		{
			yB2cqGRQvrD = value;
		}
	}

	public string Drafting2DStoryName
	{
		[CompilerGenerated]
		get
		{
			return rO5cqhtHcRm;
		}
		[CompilerGenerated]
		set
		{
			rO5cqhtHcRm = value;
		}
	}

	public int Drafting2DComponentCount
	{
		[CompilerGenerated]
		get
		{
			return buIcqw1b8UF;
		}
		[CompilerGenerated]
		set
		{
			buIcqw1b8UF = value;
		}
	}

	public List<RebarScheduleRowItem> Drafting2DScheduleRows
	{
		[CompilerGenerated]
		get
		{
			return QnGcqQ7hgM4;
		}
		[CompilerGenerated]
		set
		{
			QnGcqQ7hgM4 = value;
		}
	}

	public double Drafting2DFrameScale
	{
		[CompilerGenerated]
		get
		{
			return KQecq6eUqaW;
		}
		[CompilerGenerated]
		set
		{
			KQecq6eUqaW = value;
		}
	}

	public double Drafting2DPaperInnerWidthMm
	{
		[CompilerGenerated]
		get
		{
			return HC2cqrDKiKa;
		}
		[CompilerGenerated]
		set
		{
			HC2cqrDKiKa = value;
		}
	}

	public double Drafting2DPaperInnerHeightMm
	{
		[CompilerGenerated]
		get
		{
			return AA4cqXf3G8g;
		}
		[CompilerGenerated]
		set
		{
			AA4cqXf3G8g = value;
		}
	}

	public double Drafting2DPaperPadLeftMm
	{
		[CompilerGenerated]
		get
		{
			return jojcq0YDd19;
		}
		[CompilerGenerated]
		set
		{
			jojcq0YDd19 = value;
		}
	}

	public double Drafting2DPaperPadBottomMm
	{
		[CompilerGenerated]
		get
		{
			return Jxecq2JAbfy;
		}
		[CompilerGenerated]
		set
		{
			Jxecq2JAbfy = value;
		}
	}

	public ScheduleExportRequest ScheduleExportRequest
	{
		[CompilerGenerated]
		get
		{
			return vFPcqfy4J1s;
		}
		[CompilerGenerated]
		set
		{
			vFPcqfy4J1s = value;
		}
	}

	public ElementId LastCreatedStairId
	{
		[CompilerGenerated]
		get
		{
			return JvycqIjSxEB;
		}
		[CompilerGenerated]
		internal set
		{
			JvycqIjSxEB = value;
		}
	}

	public XYZ LastNativeOrigin
	{
		[CompilerGenerated]
		get
		{
			return iiwcqyGwdiv;
		}
		[CompilerGenerated]
		private set
		{
			iiwcqyGwdiv = value;
		}
	}

	public StairFamilyHandlerAction ActionMode
	{
		[CompilerGenerated]
		get
		{
			return bv6cqSjc2Ki;
		}
		[CompilerGenerated]
		set
		{
			bv6cqSjc2Ki = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (ActionMode != StairFamilyHandlerAction.ReadExisting)
		{
			if (ActionMode != StairFamilyHandlerAction.ImportDetailPlan)
			{
				if (ActionMode != StairFamilyHandlerAction.ImportRevitStair)
				{
					if (ActionMode != StairFamilyHandlerAction.ImportLinkedRevitStair)
					{
						if (ActionMode != StairFamilyHandlerAction.GenerateNativeStair)
						{
							if (ActionMode != StairFamilyHandlerAction.DrawNativeStairDetailLines)
							{
								if (ActionMode != StairFamilyHandlerAction.ExportDrafting2D)
								{
									if (ActionMode != StairFamilyHandlerAction.ExportScheduleDrafting2D)
									{
										if (ActionMode != StairFamilyHandlerAction.CreateStairViews)
										{
											if (ActionMode != StairFamilyHandlerAction.ActivateRevitView)
											{
												if (ActionMode != StairFamilyHandlerAction.PickDcnProfileInRevit)
												{
													if (ActionMode != StairFamilyHandlerAction.Generate3DRebar)
													{
														try
														{
															StairFamilyBuilder stairFamilyBuilder2 = new StairFamilyBuilder(uiapplication_0);
															if (!LoadDirectlyToProject)
															{
																string text = stairFamilyBuilder2.ElmcKuoyoHo(Layout, TemplatePath, OutputPath);
																Completed?.Invoke(arg1: true, "Đã tạo và lưu thành công Family: " + text + bwDcOpp0Bne());
																return;
															}
															stairFamilyBuilder2.QpNcK11lsLy(Layout, TemplatePath, out var QxhhUdiuMAZ, out var string_);
															if (QxhhUdiuMAZ != null && uiapplication_0.ActiveUIDocument != null)
															{
																UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
																LastCreatedStairId = ElementId.InvalidElementId;
																LastNativeOrigin = null;
																if (PlaceAtSourceLocation && UGocOtuS4uC(Layout))
																{
																	LastCreatedStairId = GyxcOz60OAc(activeUIDocument.Document, QxhhUdiuMAZ, Layout.ImportedPlan);
																}
																else
																{
																	HashSet<int> cnQhUtPPKwQ = (from FamilyInstance instance in new FilteredElementCollector(activeUIDocument.Document).OfClass(typeof(FamilyInstance))
																		where instance.Symbol != null && instance.Symbol.Id.bqynAg4Pog4() == QxhhUdiuMAZ.Id.bqynAg4Pog4()
																		select instance.Id.bqynAg4Pog4()).ToHashSet();
																	SelectionPromptBanner.Show("ĐẶT STAIR FAMILY", "Nhấp chuột chọn điểm đặt trên View Revit", "Nhấn ESC để kết thúc");
																	try
																	{
																		activeUIDocument.PromptForFamilyInstancePlacement(QxhhUdiuMAZ);
																	}
																	catch (Autodesk.Revit.Exceptions.OperationCanceledException)
																	{
																	}
																	finally
																	{
																		SelectionPromptBanner.kgo9bEPQU1();
																	}
																	List<FamilyInstance> list = (from FamilyInstance instance in new FilteredElementCollector(activeUIDocument.Document).OfClass(typeof(FamilyInstance))
																		where instance.Symbol != null && instance.Symbol.Id.bqynAg4Pog4() == QxhhUdiuMAZ.Id.bqynAg4Pog4() && !cnQhUtPPKwQ.Contains(instance.Id.bqynAg4Pog4())
																		orderby instance.Id.bqynAg4Pog4()
																		select instance).ToList();
																	if (list.Count >= 1)
																	{
																		LastCreatedStairId = list[list.Count - 1].Id;
																	}
																}
															}
															string value = string.Empty;
															if (Generate3DRebarAfterPlace && uiapplication_0.ActiveUIDocument?.Document != null && LastCreatedStairId != null && LastCreatedStairId != ElementId.InvalidElementId && uiapplication_0.ActiveUIDocument.Document.GetElement(LastCreatedStairId) is FamilyInstance object_)
															{
																if (StairRebar3DGenerator.RYlcqFlhYDx(uiapplication_0.ActiveUIDocument.Document, object_, Layout, out var string_2))
																{
																	value = " " + string_2;
																}
																else if (!string.IsNullOrWhiteSpace(string_2))
																{
																	value = " (Lưu ý thép 3D: " + string_2 + ")";
																}
															}
															string value2 = ((!PlaceAtSourceLocation || !UGocOtuS4uC(Layout)) ? "Da nap Family va chon vi tri dat thu cong." : "Da dat dung toa do va cao do Stair nguon.");
															Action<bool, string> completed = Completed;
															if (completed == null)
															{
																return;
															}
															DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 5);
															defaultInterpolatedStringHandler.AppendLiteral("Đã nạp thành công Family '");
															FamilySymbol familySymbol = QxhhUdiuMAZ;
															object obj;
															if (familySymbol == null)
															{
																obj = null;
															}
															else
															{
																Family family = familySymbol.Family;
																if (family == null)
																{
																	obj = null;
																}
																else
																{
																	obj = family.Name;
																	if (obj != null)
																	{
																		goto IL_03f0;
																	}
																}
															}
															obj = "HT_Stair_Family";
															goto IL_03f0;
															IL_03f0:
															defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
															defaultInterpolatedStringHandler.AppendLiteral("' vào Dự án! ");
															defaultInterpolatedStringHandler.AppendFormatted(value2);
															defaultInterpolatedStringHandler.AppendLiteral(" ");
															defaultInterpolatedStringHandler.AppendFormatted(string_);
															defaultInterpolatedStringHandler.AppendFormatted(value);
															defaultInterpolatedStringHandler.AppendFormatted(bwDcOpp0Bne());
															completed(arg1: true, defaultInterpolatedStringHandler.ToStringAndClear());
															return;
														}
														catch (Exception ex2)
														{
															SelectionPromptBanner.kgo9bEPQU1();
															Completed?.Invoke(arg1: false, ex2.Message);
															return;
														}
													}
													TsccqsFLYl7(uiapplication_0);
													ActionMode = StairFamilyHandlerAction.Generate;
												}
												else
												{
													o1vcqioIhb7(uiapplication_0);
													ActionMode = StairFamilyHandlerAction.Generate;
												}
											}
											else
											{
												B1wcqCh4AsZ(uiapplication_0);
												ActionMode = StairFamilyHandlerAction.Generate;
											}
										}
										else
										{
											AMfcOYVWIGk(uiapplication_0);
											ActionMode = StairFamilyHandlerAction.Generate;
										}
									}
									else
									{
										R9mcOoR0QIA(uiapplication_0);
										ActionMode = StairFamilyHandlerAction.Generate;
									}
								}
								else
								{
									eGycO4l0H9b(uiapplication_0);
									ActionMode = StairFamilyHandlerAction.Generate;
								}
							}
							else
							{
								yQncOdYXW9k(uiapplication_0);
								ActionMode = StairFamilyHandlerAction.Generate;
							}
						}
						else
						{
							SbUcOFmSJAb(uiapplication_0);
							ActionMode = StairFamilyHandlerAction.Generate;
						}
					}
					else
					{
						WfYcqLR9JZd(uiapplication_0);
						ActionMode = StairFamilyHandlerAction.Generate;
					}
				}
				else
				{
					GfgcqUOGsBh(uiapplication_0);
					ActionMode = StairFamilyHandlerAction.Generate;
				}
			}
			else
			{
				KZlcqH69MtM(uiapplication_0);
				ActionMode = StairFamilyHandlerAction.Generate;
			}
		}
		else
		{
			uIfcqnwyN9k(uiapplication_0);
			ActionMode = StairFamilyHandlerAction.Generate;
		}
	}

	private void eGycO4l0H9b(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (document == null)
		{
			Completed?.Invoke(arg1: false, "Không có Project Revit đang hoạt động.");
			return;
		}
		if (Drafting2DPage?.Scene == null)
		{
			Completed?.Invoke(arg1: false, "Chưa có dữ liệu Scene 2D cầu thang để xuất.");
			return;
		}
		try
		{
			string text = XbxcOAmBsP3(Drafting2DStairName);
			string mCLhLHwQ7yL = ShopDrawingNamingHelper.WOFsN9rLANE(Drafting2DStairName, "CT1");
			string mUNhLsCB357 = ((!string.IsNullOrWhiteSpace(Drafting2DDesignId)) ? ("DESIGN:" + Drafting2DDesignId.Trim()) : ("STAIR:" + mCLhLHwQ7yL));
			string text2 = ShopDrawingNamingHelper.iV3sNxxpYwV("STAIR", mCLhLHwQ7yL);
			List<string> list = new List<string> { "HT_THANG_" + text };
			list.AddRange(ShopDrawingNamingHelper.NAfsNcgt2Ur("STAIR", mCLhLHwQ7yL));
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(string.Empty, document, "STAIR");
			ShopSheetBindingRecord shopSheetBindingRecord = shopDomainSyncState.RevitSheets.FirstOrDefault((ShopSheetBindingRecord r) =>
			{
				if (r == null || r.IsScheduleSheet)
				{
					return false;
				}
				if (string.Equals(r.ScheduleComponentKey, mUNhLsCB357, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				return r.Slots != null && r.Slots.Any((ShopSlotBindingRecord s) =>
				{
					if (s == null)
					{
						return false;
					}
					return string.Equals(s.ComponentKey, mUNhLsCB357, StringComparison.OrdinalIgnoreCase) || string.Equals(s.BaseComponentName, mCLhLHwQ7yL, StringComparison.OrdinalIgnoreCase);
				});
			});
			string text3 = ((shopSheetBindingRecord == null || string.IsNullOrWhiteSpace(shopSheetBindingRecord.LastAutoViewName)) ? list[0] : shopSheetBindingRecord.LastAutoViewName);
			double num = Math.Max(1.0, Drafting2DPage.BaseScale);
			RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(document, num);
			View view = null;
			DraftingSheetResult draftingSheetResult2 = null;
			using (TransactionGroup transactionGroup = new TransactionGroup(document, "HT: Bản vẽ 2D Cầu thang " + mCLhLHwQ7yL))
			{
				transactionGroup.Start();
				revitDraftingRenderer.T4ysjDrZVID();
				object obj;
				if (Drafting2DViewOnly)
				{
					draftingSheetResult2 = revitDraftingRenderer.awlsjwRqBZK(Drafting2DPage.Scene, text2, ElementId.InvalidElementId, shopSheetBindingRecord?.ViewUniqueId, bool_0: true, text3, bool_1: false, list);
					view = draftingSheetResult2?.View;
				}
				else
				{
					ViewSheet viewSheet = null;
					if (Drafting2DTargetSheetId != null && Drafting2DTargetSheetId != ElementId.InvalidElementId)
					{
						viewSheet = document.GetElement(Drafting2DTargetSheetId) as ViewSheet;
					}
					if (viewSheet == null && shopSheetBindingRecord != null && !string.IsNullOrWhiteSpace(shopSheetBindingRecord.SheetUniqueId))
					{
						viewSheet = document.GetElement(shopSheetBindingRecord.SheetUniqueId) as ViewSheet;
					}
					ElementId elementId = Drafting2DTitleBlockSymbolId;
					if (elementId == null || elementId == ElementId.InvalidElementId)
					{
						FamilySymbol familySymbol = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().Cast<FamilySymbol>()
							.FirstOrDefault();
						if (familySymbol != null)
						{
							elementId = familySymbol.Id;
						}
					}
					HashSet<string> JUEhLCvNIpv = new HashSet<string>(from ViewSheet s in new FilteredElementCollector(document).OfClass(typeof(ViewSheet))
						where !s.IsTemplate
						select s.SheetNumber ?? string.Empty, StringComparer.OrdinalIgnoreCase);
					if (viewSheet != null || (elementId != null && elementId != ElementId.InvalidElementId))
					{
						draftingSheetResult2 = revitDraftingRenderer.eWhsjh5B7j8(Drafting2DPage.Scene, text2, elementId, viewSheet, (ViewSheet newSheet) =>
						{
							string text5 = uNYcOkcI1XL(JUEhLCvNIpv, "KC-CT");
							try
							{
								newSheet.SheetNumber = text5;
								JUEhLCvNIpv.Add(text5);
							}
							catch
							{
							}
							try
							{
								newSheet.Name = "CHI TIẾT CẦU THANG " + mCLhLHwQ7yL;
							}
							catch
							{
							}
						}, ElementId.InvalidElementId, shopSheetBindingRecord?.ViewUniqueId, shopSheetBindingRecord?.SheetUniqueId, bool_0: true, bool_1: true, text3, bool_2: false, list);
						if (draftingSheetResult2 != null)
						{
							obj = draftingSheetResult2.Sheet;
							if (obj != null)
							{
								goto IL_02e5;
							}
						}
						else
						{
							obj = null;
						}
						obj = draftingSheetResult2?.View;
						goto IL_02e5;
					}
					draftingSheetResult2 = revitDraftingRenderer.awlsjwRqBZK(Drafting2DPage.Scene, text2, ElementId.InvalidElementId, shopSheetBindingRecord?.ViewUniqueId, bool_0: true, text3, bool_1: false, list);
					view = draftingSheetResult2?.View;
				}
				goto IL_01e5;
				IL_02e5:
				view = (View)obj;
				goto IL_01e5;
				IL_01e5:
				int num2;
				ShopSheetBindingRecord shopSheetBindingRecord2;
				object obj2;
				if (draftingSheetResult2 != null && draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject)
				{
					num2 = Math.Max(1, (int)Math.Round(num));
					shopSheetBindingRecord2 = new ShopSheetBindingRecord
					{
						Domain = "STAIR",
						IsPerComponentView = Drafting2DViewOnly,
						IsScheduleSheet = false,
						ScheduleScope = "NONE",
						ScheduleComponentKey = mUNhLsCB357,
						ScheduleComponentName = mCLhLHwQ7yL,
						LastAutoViewName = text2,
						PageOrder = 0,
						ViewName = draftingSheetResult2.View.Name,
						ViewUniqueId = (string.IsNullOrWhiteSpace(draftingSheetResult2.ViewUniqueId) ? draftingSheetResult2.View.UniqueId : draftingSheetResult2.ViewUniqueId)
					};
					if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
					{
						if (shopSheetBindingRecord != null)
						{
							obj2 = shopSheetBindingRecord.SheetUniqueId;
							if (obj2 != null)
							{
								goto IL_03db;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = string.Empty;
					}
					else
					{
						obj2 = draftingSheetResult2.Sheet.UniqueId;
					}
					goto IL_03db;
				}
				goto IL_07d8;
				IL_03db:
				shopSheetBindingRecord2.SheetUniqueId = (string)obj2;
				object obj3;
				if (string.IsNullOrWhiteSpace(draftingSheetResult2.ViewportUniqueId))
				{
					if (shopSheetBindingRecord != null)
					{
						obj3 = shopSheetBindingRecord.ViewportUniqueId;
						if (obj3 != null)
						{
							goto IL_0406;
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
					obj3 = draftingSheetResult2.ViewportUniqueId;
				}
				goto IL_0406;
				IL_0406:
				shopSheetBindingRecord2.ViewportUniqueId = (string)obj3;
				object obj4;
				if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
				{
					if (shopSheetBindingRecord != null)
					{
						obj4 = shopSheetBindingRecord.SheetNumber;
						if (obj4 != null)
						{
							goto IL_042c;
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
					obj4 = draftingSheetResult2.Sheet.SheetNumber ?? string.Empty;
				}
				goto IL_042c;
				IL_042c:
				shopSheetBindingRecord2.SheetNumber = (string)obj4;
				object obj5;
				if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
				{
					if (shopSheetBindingRecord == null)
					{
						obj5 = null;
					}
					else
					{
						obj5 = shopSheetBindingRecord.SheetName;
						if (obj5 != null)
						{
							goto IL_044c;
						}
					}
					obj5 = string.Empty;
				}
				else
				{
					obj5 = draftingSheetResult2.Sheet.Name ?? string.Empty;
				}
				goto IL_044c;
				IL_044c:
				shopSheetBindingRecord2.SheetName = (string)obj5;
				shopSheetBindingRecord2.FrameScale = num2;
				shopSheetBindingRecord2.Slots = new List<ShopSlotBindingRecord>
				{
					new ShopSlotBindingRecord
					{
						ComponentKey = mUNhLsCB357,
						BaseComponentName = mCLhLHwQ7yL,
						PageIndex = 0,
						OwnerKey = mUNhLsCB357,
						FrameScale = num2
					}
				};
				ShopSheetBindingRecord shopSheetBindingRecord3 = shopSheetBindingRecord2;
				if (shopSheetBindingRecord != null)
				{
					shopDomainSyncState.RevitSheets.Remove(shopSheetBindingRecord);
				}
				shopDomainSyncState.RevitSheets.Add(shopSheetBindingRecord3);
				ShopDrawingNamingHelper.NKesNRu2qtE(document, new List<DraftingViewRenamePlan>
				{
					new DraftingViewRenamePlan
					{
						View = draftingSheetResult2.View,
						TargetName = text2,
						PreviousAutoName = text3,
						Record = shopSheetBindingRecord3
					}
				});
				if (Drafting2DScheduleRows != null && Drafting2DScheduleRows.Count > 0)
				{
					ShopDomainSyncService.mSEsN7Lfwu8(shopDomainSyncState, mUNhLsCB357, mCLhLHwQ7yL, (!string.IsNullOrWhiteSpace(Drafting2DStoryName)) ? Drafting2DStoryName : "CẦU THANG", Math.Max(1, Drafting2DComponentCount), Drafting2DScheduleRows);
				}
				Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				dictionary[mUNhLsCB357] = mCLhLHwQ7yL;
				dictionary[mCLhLHwQ7yL] = mCLhLHwQ7yL;
				ShopDrawingNamingHelper.OM3sNJCH1DH(document, shopDomainSyncState, "STAIR", dictionary);
				ShopDomainSyncService.txQsNhpcOuh(string.Empty, document, shopDomainSyncState);
				goto IL_07d8;
				IL_07d8:
				transactionGroup.Assimilate();
			}
			if (view != null && view.IsValidObject)
			{
				try
				{
					uIDocument.ActiveView = view;
				}
				catch
				{
				}
			}
			string text4 = ((draftingSheetResult2?.View == null || !draftingSheetResult2.View.IsValidObject) ? text2 : draftingSheetResult2.View.Name);
			string arg = (Drafting2DViewOnly ? ("Đã tạo/cập nhật Drafting View 2D '" + text4 + "' trong Revit (Ctrl+Z để hoàn tác).") : ("Đã tạo/cập nhật Drafting View '" + text4 + "' và dàn vào Sheet Revit (Ctrl+Z để hoàn tác)."));
			Completed?.Invoke(arg1: true, arg);
		}
		catch (Exception ex)
		{
			Completed?.Invoke(arg1: false, "Lỗi xuất Bản vẽ 2D Revit: " + ex.Message);
		}
	}

	private void R9mcOoR0QIA(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (document != null)
		{
			ScheduleExportRequest scheduleExportRequest = ScheduleExportRequest;
			if (scheduleExportRequest != null)
			{
				try
				{
					ElementId elementId = Drafting2DTitleBlockSymbolId;
					if (scheduleExportRequest.PlaceOnSheet && (elementId == null || elementId == ElementId.InvalidElementId))
					{
						FamilySymbol familySymbol = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().Cast<FamilySymbol>()
							.FirstOrDefault();
						if (familySymbol != null)
						{
							elementId = familySymbol.Id;
						}
					}
					if (!scheduleExportRequest.PlaceOnSheet || (!(elementId == null) && !(elementId == ElementId.InvalidElementId)))
					{
						ViewSheet preferSheetForCombined = ((!(Drafting2DTargetSheetId != null) || !(Drafting2DTargetSheetId != ElementId.InvalidElementId)) ? null : (document.GetElement(Drafting2DTargetSheetId) as ViewSheet));
						ShopDomainSyncState syncState = ShopDomainSyncService.yZXsNGAEnrb(string.Empty, document, "STAIR");
						string oixhLMTCpPf = ShopDrawingNamingHelper.WOFsN9rLANE(Drafting2DStairName, "CT1");
						string HnehL9fPi1x = (Drafting2DDesignId ?? string.Empty).Trim();
						DraftingExportResult draftingExportResult = RebarSchedule2DExporter.YuXscb2eEVu(new ShopDrawingContext
						{
							Doc = document,
							UiDoc = uIDocument,
							Domain = "STAIR",
							ConfigFolderPath = string.Empty,
							SyncState = syncState,
							FrameScale = Math.Max(15.0, (Drafting2DFrameScale <= 1.0) ? 25.0 : Drafting2DFrameScale),
							PaperInnerWidthMm = Math.Max(200.0, (Drafting2DPaperInnerWidthMm <= 50.0) ? 390.0 : Drafting2DPaperInnerWidthMm),
							PaperInnerHeightMm = Math.Max(150.0, (Drafting2DPaperInnerHeightMm <= 50.0) ? 277.0 : Drafting2DPaperInnerHeightMm),
							PaperPadLeftMm = ((Drafting2DPaperPadLeftMm <= 0.0) ? 20.0 : Drafting2DPaperPadLeftMm),
							PaperPadBottomMm = ((Drafting2DPaperPadBottomMm <= 0.0) ? 10.0 : Drafting2DPaperPadBottomMm),
							TitleBlockSymbolId = ((!scheduleExportRequest.PlaceOnSheet) ? ElementId.InvalidElementId : elementId),
							PreferSheetForCombined = preferSheetForCombined,
							ViewTemplateId = ElementId.InvalidElementId,
							ResolveComponentMark = (string cn) => ShopDrawingNamingHelper.WOFsN9rLANE(cn, oixhLMTCpPf),
							ResolveComponentKey = (string cn) =>
							{
								string text = ShopDrawingNamingHelper.WOFsN9rLANE(cn, oixhLMTCpPf);
								if (string.IsNullOrWhiteSpace(HnehL9fPi1x))
								{
									return "STAIR:" + text;
								}
								return (!string.Equals(text, oixhLMTCpPf, StringComparison.OrdinalIgnoreCase)) ? ("DESIGN:" + HnehL9fPi1x + "|" + text) : ("DESIGN:" + HnehL9fPi1x);
							},
							OpenResultView = true
						}, scheduleExportRequest);
						string arg = ((draftingExportResult.ReportLines.Count <= 0) ? (draftingExportResult.Warnings.FirstOrDefault() ?? "Không xuất được bảng thống kê 2D nào.") : $"Đã xuất/cập nhật {draftingExportResult.ReportLines.Count} bảng thống kê 2D cầu thang ({draftingExportResult.TotalElements} đối tượng).");
						Completed?.Invoke(draftingExportResult.ReportLines.Count > 0, arg);
					}
					else
					{
						Completed?.Invoke(arg1: false, "Vui lòng chọn 1 Khung tên Revit hợp lệ trước khi xuất bảng thống kê lên Sheet.");
					}
					return;
				}
				catch (Exception ex)
				{
					Completed?.Invoke(arg1: false, "Lỗi xuất Bảng thống kê 2D Cầu thang: " + ex.Message);
					return;
				}
			}
			Completed?.Invoke(arg1: false, "Chưa có yêu cầu xuất thống kê thép cầu thang.");
		}
		else
		{
			Completed?.Invoke(arg1: false, "Không có Project Revit đang hoạt động.");
		}
	}

	private static string uNYcOkcI1XL(HashSet<string> hashSet_0, string string_5)
	{
		for (int i = 1; i < 1000; i++)
		{
			string text = $"{string_5}-{i:00}";
			if (!hashSet_0.Contains(text))
			{
				return text;
			}
		}
		return string_5 + "-" + Guid.NewGuid().ToString("N").Substring(0, 4);
	}

	private static string XbxcOAmBsP3(string string_5)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_5)) ? string_5.Trim() : "CT1");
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

	private void SbUcOFmSJAb(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (document != null)
		{
			View activeView = uIDocument.ActiveView;
			bool flag = activeView is ViewPlan;
			bool flag2 = activeView is View3D;
			if (flag || flag2)
			{
				SelectionPromptBanner.Show("ĐẶT THANG KIẾN TRÚC", flag ? "Chọn điểm gốc của cầu thang trên mặt bằng" : "Chọn một điểm trên bề mặt mô hình làm gốc cầu thang", "Nhấn ESC để hủy");
				try
				{
					XYZ xYZ = (flag ? uIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Intersections, "Chọn điểm gốc của cầu thang") : uIDocument.Selection.PickObject(ObjectType.PointOnElement, "Chọn điểm gốc của cầu thang")?.GlobalPoint);
					if (xYZ == null)
					{
						throw new System.InvalidOperationException("Không xác định được điểm đặt cầu thang.");
					}
					NativeStairResult nativeStairResult2 = new NativeStairGenerator(document).Generate(Layout, NativeOptions, xYZ);
					LastCreatedStairId = nativeStairResult2.StairId;
					LastNativeOrigin = xYZ;
					string arg = ((nativeStairResult2.Warnings.Count != 0) ? (" Cảnh báo: " + string.Join(" | ", nativeStairResult2.Warnings)) : string.Empty);
					Completed?.Invoke(arg1: true, string.Format(CultureInfo.CurrentCulture, "Đã tạo thang Revit native với {0} vế và {1} chiếu nghỉ.{2}", nativeStairResult2.RunCount, nativeStairResult2.LandingCount, arg));
					return;
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					Completed?.Invoke(arg1: false, "Đã hủy chọn điểm đặt cầu thang.");
					return;
				}
				catch (Exception ex2)
				{
					Completed?.Invoke(arg1: false, ex2.Message);
					return;
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
			}
			Completed?.Invoke(arg1: false, "Hãy chuyển sang View mặt bằng hoặc View 3D trước khi chọn điểm đặt thang.");
		}
		else
		{
			Completed?.Invoke(arg1: false, "Không có Project Revit đang hoạt động.");
		}
	}

	private void AMfcOYVWIGk(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (document != null)
		{
			try
			{
				Element element = ((!(LastCreatedStairId == null) && LastCreatedStairId.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4()) ? document.GetElement(LastCreatedStairId) : null);
				if (element == null)
				{
					SelectionPromptBanner.Show("CHỌN THANG TẠO VIEW", "Chọn một HT Stair Family hoặc Native Revit Stair", "Nhấn ESC để hủy");
					Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new VytVixhUAC1RRx1ek7xb(), "Chọn cầu thang cần tạo view");
					element = document.GetElement(reference.ElementId);
				}
				StairViewSetResult stairViewSetResult2 = new StairViewSetCreator(document).Create(element, Layout, ViewOptions, (element is Stairs) ? LastNativeOrigin : null);
				Completed?.Invoke(arg1: true, string.Format(CultureInfo.CurrentCulture, "Đã tạo 1 mặt bằng, {0} mặt cắt, {1} số bậc và {2} đoạn đường dẫn thang.", stairViewSetResult2.SectionViewIds.Count, stairViewSetResult2.StepNumberCount, stairViewSetResult2.PathSegmentCount));
				return;
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				Completed?.Invoke(arg1: false, "Đã hủy chọn cầu thang tạo view.");
				return;
			}
			catch (Exception ex2)
			{
				Completed?.Invoke(arg1: false, ex2.Message);
				return;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
		}
		Completed?.Invoke(arg1: false, "Không có Project Revit đang hoạt động.");
	}

	private void yQncOdYXW9k(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (document == null || !(uIDocument.ActiveView is ViewPlan view))
		{
			Completed?.Invoke(arg1: false, "Hãy mở View mặt bằng trước khi vẽ Detail Line kiểm tra sketch thang.");
			return;
		}
		SelectionPromptBanner.Show("VẼ SKETCH THANG KIỂM TRA", "Chọn điểm gốc để vẽ Boundary, Riser và Stair Path bằng Detail Line", "Nhấn ESC để hủy");
		try
		{
			XYZ placementPoint = uIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Intersections, "Chọn điểm gốc của sketch thang");
			StairSketchResult stairSketchResult2 = new StairSketchDetailLineCreator(document).Create(view, Layout, placementPoint);
			Completed?.Invoke(arg1: true, string.Format(CultureInfo.CurrentCulture, "Đã vẽ sketch kiểm tra: {0} Boundary, {1} Riser, {2} Stair Path.", stairSketchResult2.BoundaryCount, stairSketchResult2.RiserCount, stairSketchResult2.PathCount));
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			Completed?.Invoke(arg1: false, "Đã hủy vẽ Detail Line kiểm tra sketch thang.");
		}
		catch (Exception ex2)
		{
			Completed?.Invoke(arg1: false, ex2.Message);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
	}

	private static string bwDcOpp0Bne()
	{
		string text = StairFamilyBuilder.hq3cEjvcxL2();
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		return " ⚠ " + text;
	}

	private static bool UGocOtuS4uC(StairLayout stairLayout_1)
	{
		StairImportedPlan stairImportedPlan = stairLayout_1?.ImportedPlan;
		if (stairImportedPlan != null)
		{
			return stairImportedPlan.SourceKind == StairImportedPlanSource.RevitStair;
		}
		return false;
	}

	private static ElementId GyxcOz60OAc(Document document_0, FamilySymbol familySymbol_0, StairImportedPlan stairImportedPlan_0)
	{
		if (document_0 == null || familySymbol_0 == null || stairImportedPlan_0 == null)
		{
			throw new System.InvalidOperationException("Thieu du lieu de dat Family tai vi tri Stair nguon.");
		}
		XYZ xYZ = new XYZ(stairImportedPlan_0.SourceOriginXInternal, stairImportedPlan_0.SourceOriginYInternal, stairImportedPlan_0.SourceOriginZInternal);
		Level level = MikcqVRUs7R(document_0, stairImportedPlan_0, xYZ.Z);
		using Transaction transaction = new Transaction(document_0, "HT Stair - Place At Source");
		transaction.Start();
		if (!familySymbol_0.IsActive)
		{
			familySymbol_0.Activate();
			document_0.Regenerate();
		}
		FamilyPlacementType familyPlacementType = familySymbol_0.Family.FamilyPlacementType;
		FamilyInstance familyInstance = ((level != null && (familyPlacementType == FamilyPlacementType.OneLevelBased || familyPlacementType == FamilyPlacementType.TwoLevelsBased)) ? document_0.Create.NewFamilyInstance(xYZ, familySymbol_0, level, StructuralType.NonStructural) : document_0.Create.NewFamilyInstance(xYZ, familySymbol_0, StructuralType.NonStructural));
		document_0.Regenerate();
		if (familyInstance?.Location is LocationPoint locationPoint)
		{
			XYZ xYZ2 = xYZ - locationPoint.Point;
			if (xYZ2.GetLength() > 1E-09)
			{
				ElementTransformUtils.MoveElement(document_0, familyInstance.Id, xYZ2);
			}
		}
		transaction.Commit();
		return familyInstance.Id;
	}

	private static Level MikcqVRUs7R(Document document_0, StairImportedPlan stairImportedPlan_0, double double_5)
	{
		if (string.IsNullOrWhiteSpace(stairImportedPlan_0.SourceBaseLevelUniqueId) || !(document_0.GetElement(stairImportedPlan_0.SourceBaseLevelUniqueId) is Level result))
		{
			if (!string.IsNullOrWhiteSpace(stairImportedPlan_0.SourceStairUniqueId))
			{
				Parameter parameter = document_0.GetElement(stairImportedPlan_0.SourceStairUniqueId)?.get_Parameter(BuiltInParameter.STAIRS_BASE_LEVEL);
				Level level = ((parameter == null) ? null : (document_0.GetElement(parameter.AsElementId()) as Level));
				if (level != null)
				{
					return level;
				}
			}
			return (from Level level2 in new FilteredElementCollector(document_0).OfClass(typeof(Level))
				orderby Math.Abs(level2.Elevation - double_5)
				select level2).FirstOrDefault();
		}
		return result;
	}

	private void uIfcqnwyN9k(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument?.Document != null)
		{
			try
			{
				FamilyInstance familyInstance = null;
				oXbsDghUFs1G6BBXTQWO oXbsDghUFs1G6BBXTQWO2 = new oXbsDghUFs1G6BBXTQWO();
				foreach (ElementId elementId in uIDocument.Selection.GetElementIds())
				{
					if (uIDocument.Document.GetElement(elementId) is FamilyInstance familyInstance2 && oXbsDghUFs1G6BBXTQWO2.AllowElement(familyInstance2))
					{
						familyInstance = familyInstance2;
						break;
					}
				}
				if (familyInstance == null)
				{
					SelectionPromptBanner.Show("LAY DU LIEU CAU THANG", "Chon mot Stair Family da tao boi HT Structural", "Nhan ESC de huy");
					Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, oXbsDghUFs1G6BBXTQWO2, "Chon mot Stair Family da tao boi HT Structural");
					familyInstance = uIDocument.Document.GetElement(reference.ElementId) as FamilyInstance;
				}
				if (!StairDesignDataSerializer.jQEc40UXqlH(familyInstance?.Symbol, out var vhuFOwTVNoCaN7jEGYxK_, out var string_))
				{
					ReadCompleted?.Invoke(null, string_);
					return;
				}
				object obj;
				if (familyInstance == null)
				{
					obj = null;
				}
				else
				{
					obj = familyInstance.Id;
					if (obj != null)
					{
						goto IL_00a1;
					}
				}
				obj = ElementId.InvalidElementId;
				goto IL_00a1;
				IL_00a1:
				LastCreatedStairId = (ElementId)obj;
				ReadCompleted?.Invoke(vhuFOwTVNoCaN7jEGYxK_, string_);
				return;
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				ReadCompleted?.Invoke(null, "Da huy chon Family.");
				return;
			}
			catch (Exception ex2)
			{
				ReadCompleted?.Invoke(null, "Khong doc duoc du lieu Family: " + ex2.Message);
				return;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
		}
		ReadCompleted?.Invoke(null, "Khong co du an Revit nao dang mo.");
	}

	private void TsccqsFLYl7(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (document != null)
		{
			if (Layout != null)
			{
				try
				{
					FamilyInstance familyInstance = null;
					oXbsDghUFs1G6BBXTQWO oXbsDghUFs1G6BBXTQWO2 = new oXbsDghUFs1G6BBXTQWO();
					foreach (ElementId elementId in uIDocument.Selection.GetElementIds())
					{
						if (document.GetElement(elementId) is FamilyInstance familyInstance2 && oXbsDghUFs1G6BBXTQWO2.AllowElement(familyInstance2))
						{
							familyInstance = familyInstance2;
							break;
						}
					}
					if (familyInstance == null && LastCreatedStairId != null && LastCreatedStairId != ElementId.InvalidElementId)
					{
						familyInstance = document.GetElement(LastCreatedStairId) as FamilyInstance;
					}
					if (familyInstance == null)
					{
						SelectionPromptBanner.Show("VẼ THÉP 3D CẦU THANG", "Chọn đối tượng Stair Family (HT_Stair_...) trong Revit để vẽ/cập nhật thép 3D", "Nhấn ESC để hủy");
						try
						{
							Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new oXbsDghUFs1G6BBXTQWO(), "Chon mot Stair Family da tao boi HT Structural de ve thep 3D");
							familyInstance = document.GetElement(reference.ElementId) as FamilyInstance;
						}
						catch (Autodesk.Revit.Exceptions.OperationCanceledException)
						{
							Completed?.Invoke(arg1: false, "Đã hủy chọn cầu thang để vẽ thép 3D.");
							return;
						}
						finally
						{
							SelectionPromptBanner.kgo9bEPQU1();
						}
					}
					if (familyInstance == null)
					{
						Completed?.Invoke(arg1: false, "Không tìm thấy đối tượng Stair Family hợp lệ.");
					}
					else
					{
						LastCreatedStairId = familyInstance.Id;
						bool arg = StairRebar3DGenerator.RYlcqFlhYDx(document, familyInstance, Layout, out var string_);
						Action<bool, string> action = Rebar3DCompleted;
						if (action == null)
						{
							action = Completed;
							if (action == null)
							{
								return;
							}
						}
						else if (action == null)
						{
							return;
						}
						action(arg, string_);
					}
					return;
				}
				catch (Exception ex2)
				{
					SelectionPromptBanner.kgo9bEPQU1();
					Action<bool, string> action2 = Rebar3DCompleted;
					if (action2 == null)
					{
						action2 = Completed;
						if (action2 == null)
						{
							return;
						}
					}
					else if (action2 == null)
					{
						return;
					}
					action2(arg1: false, "Lỗi vẽ thép 3D cầu thang: " + ex2.Message);
					return;
				}
			}
			Completed?.Invoke(arg1: false, "Chua co du lieu thiet ke thang (StairLayout).");
		}
		else
		{
			Completed?.Invoke(arg1: false, "Khong co du an Revit nao dang mo.");
		}
	}

	private void KZlcqH69MtM(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument?.Document != null)
		{
			SelectionPromptBanner.Show("ĐỌC MẶT BẰNG CẦU THANG", "Chọn đường chia bậc theo thứ tự từ dưới lên, quét thêm cả đường biên (kể cả đường cong)", "Nhấn Finish để đọc hoặc ESC để hủy");
			try
			{
				IList<Reference> ilist_ = uIDocument.Selection.PickObjects(ObjectType.Element, new DetailCurveSelectionFilter(), "Chon duong chia bac theo thu tu tu duoi len, va ca duong bien (ke ca duong cong)");
				StairImportedPlan arg = StairPlanImporter.xOqc485HdTW(uIDocument.Document, uIDocument.Document.ActiveView, ilist_, out var string_);
				DetailPlanReadCompleted?.Invoke(arg, string_);
				return;
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				DetailPlanReadCompleted?.Invoke(null, "Da huy doc mat bang Detail Line.");
				return;
			}
			catch (Exception ex2)
			{
				DetailPlanReadCompleted?.Invoke(null, "Khong doc duoc mat bang Detail Line: " + ex2.Message);
				return;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
		}
		DetailPlanReadCompleted?.Invoke(null, "Khong co du an Revit nao dang mo.");
	}

	private void GfgcqUOGsBh(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument?.Document == null)
		{
			DetailPlanReadCompleted?.Invoke(null, "Khong co du an Revit nao dang mo.");
			return;
		}
		SelectionPromptBanner.Show("ĐỌC NATIVE REVIT STAIR", "Chọn một Stair, Stair Run hoặc Stair Landing trong Project", "Nhấn ESC để hủy");
		try
		{
			Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new StairElementSelectionFilter(), "Chọn một Stair Revit cần chuyển thành HT Stair Family");
			Element element = uIDocument.Document.GetElement(reference.ElementId);
			StairImportedPlan arg = RevitStairPlanReader.wbLcobw3UJn(uIDocument.Document, element, out var string_);
			DetailPlanReadCompleted?.Invoke(arg, string_);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			DetailPlanReadCompleted?.Invoke(null, "Da huy chon Stair Revit.");
		}
		catch (Exception ex2)
		{
			DetailPlanReadCompleted?.Invoke(null, "Khong doc duoc Stair Revit: " + ex2.Message);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
	}

	private void WfYcqLR9JZd(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument?.Document == null)
		{
			DetailPlanReadCompleted?.Invoke(null, "Khong co du an Revit nao dang mo.");
			return;
		}
		SelectionPromptBanner.Show("ĐỌC STAIR TRONG REVIT LINK", "Chọn một Stair, Stair Run hoặc Stair Landing trong Revit Link", "Nhấn ESC để hủy");
		try
		{
			Reference reference = uIDocument.Selection.PickObject(ObjectType.LinkedElement, new RevitLinkSelectionFilter(uIDocument.Document), "Chọn một Stair trong Revit Link cần chuyển thành HT Stair Family");
			object obj;
			if (uIDocument.Document.GetElement(reference.ElementId) is RevitLinkInstance revitLinkInstance)
			{
				obj = revitLinkInstance.GetLinkDocument();
				if (obj != null)
				{
					Element element = ((Document)obj).GetElement(reference.LinkedElementId);
					StairImportedPlan arg = RevitStairPlanReader.JrJcovngAYY(uIDocument.Document, revitLinkInstance, element, out var string_);
					DetailPlanReadCompleted?.Invoke(arg, string_);
					return;
				}
			}
			else
			{
				obj = null;
			}
			throw new System.InvalidOperationException("Revit Link chua duoc nap hoac dang khong kha dung.");
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			DetailPlanReadCompleted?.Invoke(null, "Da huy chon Stair trong Revit Link.");
		}
		catch (Exception ex2)
		{
			DetailPlanReadCompleted?.Invoke(null, "Khong doc duoc Stair trong Revit Link: " + ex2.Message);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
	}

	private void B1wcqCh4AsZ(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument?.Document == null)
		{
			Completed?.Invoke(arg1: false, "Chưa có dự án Revit nào đang mở.");
			return;
		}
		try
		{
			if (!(TargetViewIdToActivate != null) || !(TargetViewIdToActivate != ElementId.InvalidElementId) || !(uIDocument.Document.GetElement(TargetViewIdToActivate) is View { IsTemplate: false } view))
			{
				Completed?.Invoke(arg1: false, "Không tìm thấy View hợp lệ để mở.");
				return;
			}
			uIDocument.ActiveView = view;
			Completed?.Invoke(arg1: true, "Đã mở View '" + view.Name + "' trong Revit.");
		}
		catch (Exception ex)
		{
			Completed?.Invoke(arg1: false, "Không thể chuyển View Revit: " + ex.Message);
		}
	}

	private void o1vcqioIhb7(UIApplication uiapplication_0)
	{
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument?.Document == null)
		{
			DcnProfilePicked?.Invoke(null, "Chưa có dự án Revit nào đang mở.");
			return;
		}
		Document document = uIDocument.Document;
		try
		{
			if (TargetViewIdToActivate != null && TargetViewIdToActivate != ElementId.InvalidElementId && document.GetElement(TargetViewIdToActivate) is View { IsTemplate: false } view && uIDocument.ActiveView?.Id.bqynAg4Pog4() != view.Id.bqynAg4Pog4())
			{
				uIDocument.ActiveView = view;
			}
			View activeView = uIDocument.ActiveView;
			if (activeView != null)
			{
				if (activeView.SketchPlane == null && !(activeView is ViewSheet) && !(activeView is ViewDrafting) && !document.IsReadOnly)
				{
					try
					{
						using Transaction transaction = new Transaction(document, "HT Set Section WorkPlane");
						transaction.Start();
						Plane plane = Plane.CreateByNormalAndOrigin(activeView.ViewDirection, activeView.Origin);
						SketchPlane sketchPlane = SketchPlane.Create(document, plane);
						activeView.SketchPlane = sketchPlane;
						transaction.Commit();
					}
					catch
					{
					}
				}
				List<XYZ> list = new List<XYZ>();
				SelectionPromptBanner.Show("PICK ĐƯỜNG DẦM CHIẾU NGHỈ (DCN) GÃY KHÚC TRÊN MẶT CẮT", "Click lần lượt các điểm P1 -> P2 -> P3... dọc theo mép trên dầm chiếu nghỉ (Bắt điểm Endpoint/Midpoint/Intersection/Perpendicular)", "Nhấn ESC sau khi đã chọn đủ các điểm gãy khúc (tối thiểu 2 điểm)");
				try
				{
					while (true)
					{
						string statusPrompt = ((list.Count == 0) ? "Click điểm bắt đầu P1 của Dầm chiếu nghỉ trên Mặt cắt (ESC để hủy)" : $"Click điểm tiếp theo P{list.Count + 1} của Dầm chiếu nghỉ (Nhấn ESC để hoàn tất chuỗi {list.Count} điểm)");
						XYZ xYZ = uIDocument.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections | ObjectSnapTypes.Perpendicular | ObjectSnapTypes.Points, statusPrompt);
						if (xYZ != null)
						{
							list.Add(xYZ);
						}
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
				}
				if (list.Count >= 2)
				{
					XYZ W7ehLcFhtO5 = activeView.RightDirection ?? XYZ.BasisX;
					XYZ I59hLT0ruXU = activeView.UpDirection ?? XYZ.BasisZ;
					XYZ EPQhLNNuLNt = list[0];
					List<Point> list2 = ((IEnumerable<XYZ>)list).Select((Func<XYZ, Point>)((XYZ p) =>
					{
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						XYZ xYZ2 = p - EPQhLNNuLNt;
						return new Point(xYZ2.DotProduct(W7ehLcFhtO5) * 304.8, xYZ2.DotProduct(I59hLT0ruXU) * 304.8);
					})).ToList();
					Point val = list2[list2.Count - 1];
					double x = val.X;
					val = list2[0];
					if (!(x >= val.X))
					{
						list2.Reverse();
					}
					double widthMm = Math.Max(150.0, Layout?.LandingBeamWidthMm ?? 200.0);
					double heightMm = Math.Max(200.0, Layout?.LandingBeamHeightMm ?? 300.0);
					List<Stair2DDcnSegment> list3 = new List<Stair2DDcnSegment>();
					for (int num = 0; num + 1 < list2.Count; num++)
					{
						val = list2[num + 1];
						double x2 = val.X;
						val = list2[num];
						double num2 = Math.Round(Math.Abs(x2 - val.X));
						val = list2[num + 1];
						double y = val.Y;
						val = list2[num];
						double num3 = Math.Round(y - val.Y);
						if (num2 >= 40.0 || !(Math.Abs(num3) < 40.0))
						{
							list3.Add(new Stair2DDcnSegment
							{
								HorizontalLengthMm = Math.Max(80.0, num2),
								ElevationDeltaMm = num3,
								WidthMm = widthMm,
								HeightMm = heightMm
							});
						}
					}
					if (list3.Count != 0)
					{
						DcnProfilePicked?.Invoke(list3, $"Đã tạo Dầm chiếu nghỉ gãy khúc gồm {list3.Count} đoạn đúng tỷ lệ 1:1 từ View '{activeView.Name}'.");
					}
					else
					{
						DcnProfilePicked?.Invoke(null, "Khoảng cách ngang giữa các điểm quá nhỏ (< 40 mm).");
					}
				}
				else
				{
					DcnProfilePicked?.Invoke(null, "Đã hủy hoặc chưa chọn đủ 2 điểm cho đường Dầm chiếu nghỉ.");
				}
			}
			else
			{
				DcnProfilePicked?.Invoke(null, "Không xác định được View hiện hành.");
			}
		}
		catch (Exception ex2)
		{
			DcnProfilePicked?.Invoke(null, "Lỗi khi pick đường Dầm chiếu nghỉ: " + ex2.Message);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
	}

	public string GetName()
	{
		return "HT Stair Family Generator";
	}

	internal static bool uLnlFvrHIyYHDZhpCApV()
	{
		return zukUierHfCpIWevuwOwm == null;
	}
}
