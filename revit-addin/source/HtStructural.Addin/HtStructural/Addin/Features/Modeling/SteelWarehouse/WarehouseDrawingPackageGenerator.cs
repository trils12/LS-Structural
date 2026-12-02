using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Drawing;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

internal sealed class WarehouseDrawingPackageGenerator
{
	private sealed class v9toiQJzuvrpDPA0dnek
	{
		[CompilerGenerated]
		private readonly ViewFamilyType eL0Jz18DxAm;

		[CompilerGenerated]
		private readonly ViewFamilyType hoMJz7jToT7;

		[CompilerGenerated]
		private readonly ViewFamilyType RSBJzOZ98BW;

		[CompilerGenerated]
		private readonly FamilySymbol WR0Jzq0fTZl;

		[CompilerGenerated]
		private readonly ElementType T5nJzgkU8E3;

		[CompilerGenerated]
		private readonly TextNoteType B2pJzahAMtw;

		private static object o0EVx2fQwB1XDEaoIa2q;

		public ViewFamilyType Plan
		{
			[CompilerGenerated]
			get
			{
				return eL0Jz18DxAm;
			}
		}

		public ViewFamilyType Section
		{
			[CompilerGenerated]
			get
			{
				return hoMJz7jToT7;
			}
		}

		public ViewFamilyType Detail
		{
			[CompilerGenerated]
			get
			{
				return RSBJzOZ98BW;
			}
		}

		public FamilySymbol TitleBlock
		{
			[CompilerGenerated]
			get
			{
				return WR0Jzq0fTZl;
			}
		}

		public ElementType Viewport
		{
			[CompilerGenerated]
			get
			{
				return T5nJzgkU8E3;
			}
		}

		public TextNoteType Text
		{
			[CompilerGenerated]
			get
			{
				return B2pJzahAMtw;
			}
		}

		public v9toiQJzuvrpDPA0dnek(ViewFamilyType viewFamilyType_3, ViewFamilyType viewFamilyType_4, ViewFamilyType viewFamilyType_5, FamilySymbol familySymbol_1, ElementType elementType_1, TextNoteType textNoteType_1)
		{
			eL0Jz18DxAm = viewFamilyType_3;
			hoMJz7jToT7 = viewFamilyType_4;
			RSBJzOZ98BW = viewFamilyType_5;
			WR0Jzq0fTZl = familySymbol_1;
			T5nJzgkU8E3 = elementType_1;
			B2pJzahAMtw = textNoteType_1;
		}

		internal static bool ywffsffQQwVAKOo7pJFu()
		{
			return o0EVx2fQwB1XDEaoIa2q == null;
		}
	}

	private static object wwIlqBQ16xW5HVaCVIKA;

	public WarehouseCommitResult Generate(Document document, WarehouseRevitPayload payload)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		if (payload != null)
		{
			if (payload.DrawingPackage != null)
			{
				if (payload.DrawingPackage.TypeSelection == null || !payload.DrawingPackage.TypeSelection.IsComplete)
				{
					return VfKMISpWe1K("Hay nhap du ViewFamilyType, title block va viewport type truoc khi tao ban ve.");
				}
				List<string> list = new List<string>();
				try
				{
					v9toiQJzuvrpDPA0dnek v9toiQJzuvrpDPA0dnek_ = TF5MIRIyD95(document, payload.DrawingPackage.TypeSelection);
					fCUMIbAygS8(document, payload.ProjectId);
					int int_ = 0;
					int int_2 = 0;
					using (TransactionGroup transactionGroup = new TransactionGroup(document, "HT - Tao bo ban ve nha xuong"))
					{
						transactionGroup.Start();
						using (Transaction transaction = new Transaction(document, "HT - Cap nhat view sheet schedule nha xuong"))
						{
							transaction.Start();
							WarehouseSharedParameters.tSjMyThM3xY(document);
							int_2 = yCwMIvWUcjc(document, payload.ProjectId);
							Dictionary<string, View> dictionary = vOLMIG5rieX(document, payload, v9toiQJzuvrpDPA0dnek_, list);
							Dictionary<string, ViewSheet> dictionary2 = r7jMIhwyJEY(document, payload, v9toiQJzuvrpDPA0dnek_, dictionary);
							IReadOnlyList<ViewSchedule> readOnlyList = scYMIw9QBIM(document, payload.ProjectId);
							VI2MI0wqBCC(document, dictionary2, readOnlyList);
							document.Regenerate();
							BomReconciliationResult bomReconciliationResult2 = BomReconciliationService.ikvMITnTShN(document, payload.ProjectId);
							list.Add("BOM reconciliation: " + bomReconciliationResult2.ComparedCount + " member, chenh " + bomReconciliationResult2.DifferencePercent.ToString("0.##", CultureInfo.InvariantCulture) + "%, thieu volume " + bomReconciliationResult2.MissingVolumeCount + ".");
							if (!bomReconciliationResult2.klPMIMcQ6nN(2.0))
							{
								list.Add("Revit material volume chua khop domain BOM trong tolerance 2%. Can kiem tra family material/volume.");
							}
							int_ = dictionary.Count + dictionary2.Count + readOnlyList.Count;
							transaction.Commit();
						}
						transactionGroup.Assimilate();
					}
					return new WarehouseCommitResult(bool_1: true, int_, 0, int_2, 0, list, null);
				}
				catch (Exception ex)
				{
					return new WarehouseCommitResult(bool_1: false, 0, 0, 0, 0, list, ex.Message);
				}
			}
			return VfKMISpWe1K("Payload khong co drawing package.");
		}
		throw new ArgumentNullException("payload");
	}

	private static v9toiQJzuvrpDPA0dnek TF5MIRIyD95(Document document_0, DrawingTypeSelection drawingTypeSelection_0)
	{
		ViewFamilyType viewFamilyType_ = oK5MIJwnkBB(document_0, drawingTypeSelection_0.PlanViewFamilyType, ViewFamily.StructuralPlan);
		ViewFamilyType viewFamilyType_2 = oK5MIJwnkBB(document_0, drawingTypeSelection_0.SectionViewFamilyType, ViewFamily.Section);
		ViewFamilyType viewFamilyType_3 = oK5MIJwnkBB(document_0, drawingTypeSelection_0.DetailViewFamilyType, ViewFamily.Detail);
		FamilySymbol familySymbol_ = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
			.FirstOrDefault((FamilySymbol item) => VwaMID0YDiw(item.Name, drawingTypeSelection_0.TitleBlockType) || VwaMID0YDiw(item.FamilyName + ": " + item.Name, drawingTypeSelection_0.TitleBlockType)) ?? throw new InvalidOperationException("Khong tim thay title block type: " + drawingTypeSelection_0.TitleBlockType);
		ElementType elementType_ = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Viewports).WhereElementIsElementType().Cast<ElementType>()
			.FirstOrDefault((ElementType item) => VwaMID0YDiw(item.Name, drawingTypeSelection_0.ViewportType)) ?? throw new InvalidOperationException("Khong tim thay viewport type: " + drawingTypeSelection_0.ViewportType);
		TextNoteType textNoteType_ = new FilteredElementCollector(document_0).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().OrderBy((TextNoteType item) => item.Name, StringComparer.OrdinalIgnoreCase)
			.FirstOrDefault() ?? throw new InvalidOperationException("Project khong co Text Note Type.");
		return new v9toiQJzuvrpDPA0dnek(viewFamilyType_, viewFamilyType_2, viewFamilyType_3, familySymbol_, elementType_, textNoteType_);
	}

	private static ViewFamilyType oK5MIJwnkBB(Document document_0, string string_0, ViewFamily viewFamily_0)
	{
		return new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType item) => item.ViewFamily == viewFamily_0 && VwaMID0YDiw(item.Name, string_0)) ?? throw new InvalidOperationException("Khong tim thay ViewFamilyType " + viewFamily_0.ToString() + ": " + string_0);
	}

	private static bool VwaMID0YDiw(string string_0, string string_1)
	{
		return string.Equals(string_0?.Trim(), string_1?.Trim(), StringComparison.OrdinalIgnoreCase);
	}

	private static void fCUMIbAygS8(Document document_0, string string_0)
	{
		ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new BuiltInCategory[2]
		{
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_StructuralColumns
		});
		if (!new FilteredElementCollector(document_0).WherePasses(filter).WhereElementIsNotElementType().Any((Element item) =>
		{
			WarehouseOwnershipData warehouseOwnershipData2 = WarehouseOwnershipStorage.OLWMIao6HxO(item);
			return warehouseOwnershipData2 != null && warehouseOwnershipData2.Kind == "Member" && string.Equals(warehouseOwnershipData2.ProjectId, string_0, StringComparison.Ordinal);
		}))
		{
			throw new InvalidOperationException("Chua co member SteelWarehouse trong Revit. Hay dung/cap nhat mo hinh truoc.");
		}
	}

	private static int yCwMIvWUcjc(Document document_0, string string_0)
	{
		List<ElementId> list = (from item in new FilteredElementCollector(document_0).WhereElementIsNotElementType()
			where item is View || item is ViewSheet
			select new
			{
				Element = item,
				Info = WarehouseOwnershipStorage.OLWMIao6HxO(item)
			} into item
			where item.Info != null && string.Equals(item.Info.ProjectId, string_0, StringComparison.Ordinal) && E8aMIBKSpFG(item.Info.Kind)
			orderby (!(item.Element is ViewSheet)) ? 1 : 0
			select item.Element.Id).ToList();
		int num = 0;
		foreach (ElementId item in list)
		{
			if (document_0.GetElement(item) != null)
			{
				if (document_0.ActiveView != null && document_0.ActiveView.Id.bqynAg4Pog4() == item.bqynAg4Pog4())
				{
					throw new InvalidOperationException("View dang active thuoc bo ban ve SteelWarehouse. Hay chuyen sang view khac roi thu lai.");
				}
				num += document_0.Delete(item).Count;
			}
		}
		return num;
	}

	private static bool E8aMIBKSpFG(string string_0)
	{
		if (string_0 == "DrawingView" || string_0 == "DrawingSheet")
		{
			return true;
		}
		return string_0 == "QuantitySchedule";
	}

	private static Dictionary<string, View> vOLMIG5rieX(Document document_0, WarehouseRevitPayload warehouseRevitPayload_0, v9toiQJzuvrpDPA0dnek v9toiQJzuvrpDPA0dnek_0, ICollection<string> icollection_0)
	{
		Dictionary<string, View> dictionary = new Dictionary<string, View>(StringComparer.Ordinal);
		foreach (WarehouseDrawingView view in warehouseRevitPayload_0.DrawingPackage.Views)
		{
			ViewDrafting viewDrafting = ViewDrafting.Create(document_0, v9toiQJzuvrpDPA0dnek_0.Detail.Id);
			viewDrafting.Name = y4ZMIIkwc2K(document_0, "HT-SW · " + view.Name + " · " + warehouseRevitPayload_0.ProjectId, viewDrafting.Id);
			viewDrafting.Scale = 100;
			foreach (WarehouseDrawingLine line in view.Lines)
			{
				XYZ xYZ = U4kMI2s98MA(line.Start, view.Kind);
				XYZ xYZ2 = U4kMI2s98MA(line.End, view.Kind);
				if (!(xYZ.DistanceTo(xYZ2) <= 1E-08))
				{
					document_0.Create.NewDetailCurve(viewDrafting, Line.CreateBound(xYZ, xYZ2));
				}
			}
			foreach (WarehouseDrawingAnnotation annotation in view.Annotations)
			{
				if (!string.IsNullOrWhiteSpace(annotation.Text))
				{
					TextNote.Create(document_0, viewDrafting.Id, U4kMI2s98MA(annotation.Position, view.Kind), annotation.Text, v9toiQJzuvrpDPA0dnek_0.Text.Id);
				}
			}
			string object_ = view.Kind.ToString() + "|" + view.Lines.Count.ToString(CultureInfo.InvariantCulture) + "|" + view.Annotations.Count.ToString(CultureInfo.InvariantCulture);
			WarehouseOwnershipStorage.CoqMIgp9gBX(viewDrafting, warehouseRevitPayload_0.ProjectId, "VIEW:" + view.Id, object_, "DrawingView");
			dictionary.Add(view.Id, viewDrafting);
		}
		icollection_0.Add("Drawing views duoc tao dang Drafting View tu drawing data; section/plan native se bo sung sau khi runtime geometry duoc duyet.");
		return dictionary;
	}

	private static Dictionary<string, ViewSheet> r7jMIhwyJEY(Document document_0, WarehouseRevitPayload warehouseRevitPayload_0, v9toiQJzuvrpDPA0dnek v9toiQJzuvrpDPA0dnek_0, IReadOnlyDictionary<string, View> ireadOnlyDictionary_0)
	{
		Dictionary<string, ViewSheet> dictionary = new Dictionary<string, ViewSheet>(StringComparer.Ordinal);
		foreach (WarehouseDrawingSheet sheet in warehouseRevitPayload_0.DrawingPackage.Sheets)
		{
			ViewSheet viewSheet = ViewSheet.Create(document_0, v9toiQJzuvrpDPA0dnek_0.TitleBlock.Id);
			viewSheet.SheetNumber = gPfMIyrqQPG(document_0, warehouseRevitPayload_0.ProjectId + "-" + sheet.Number, viewSheet.Id);
			viewSheet.Name = sheet.Name;
			int num = 0;
			foreach (string viewId in sheet.ViewIds)
			{
				if (ireadOnlyDictionary_0.TryGetValue(viewId, out var value) && Viewport.CanAddViewToSheet(document_0, viewSheet.Id, value.Id))
				{
					XYZ point = kxlMIfeVo5y(num++);
					Viewport viewport = Viewport.Create(document_0, viewSheet.Id, value.Id, point);
					if (viewport.GetTypeId().bqynAg4Pog4() != v9toiQJzuvrpDPA0dnek_0.Viewport.Id.bqynAg4Pog4())
					{
						viewport.ChangeTypeId(v9toiQJzuvrpDPA0dnek_0.Viewport.Id);
					}
				}
			}
			WarehouseOwnershipStorage.CoqMIgp9gBX(viewSheet, warehouseRevitPayload_0.ProjectId, "SHEET:" + sheet.Id, sheet.Number + "|" + string.Join(",", sheet.ViewIds), "DrawingSheet");
			dictionary.Add(sheet.Id, viewSheet);
		}
		return dictionary;
	}

	private static IReadOnlyList<ViewSchedule> scYMIw9QBIM(Document document_0, string string_0)
	{
		return new ViewSchedule[2]
		{
			VwxMIQjTGlj(document_0, string_0, BuiltInCategory.OST_StructuralFraming, "Dầm và kèo"),
			VwxMIQjTGlj(document_0, string_0, BuiltInCategory.OST_StructuralColumns, "Cột")
		};
	}

	private static ViewSchedule VwxMIQjTGlj(Document document_0, string string_0, BuiltInCategory builtInCategory_0, string string_1)
	{
		ViewSchedule viewSchedule = ViewSchedule.CreateSchedule(document_0, new ElementId(builtInCategory_0));
		viewSchedule.Name = y4ZMIIkwc2K(document_0, "HT-SW · BOM " + string_1 + " · " + string_0, viewSchedule.Id);
		ScheduleDefinition definition = viewSchedule.Definition;
		ScheduleField scheduleField = o3FMIrdxj8L(document_0, definition, "HT_SW_ProjectId", "Project ID");
		scheduleField.IsHidden = true;
		definition.AddFilter(new ScheduleFilter(scheduleField.FieldId, ScheduleFilterType.Equal, string_0));
		UwMMI6PLE4t(document_0, definition, BuiltInParameter.DOOR_NUMBER, "Mã");
		UwMMI6PLE4t(document_0, definition, BuiltInParameter.ELEM_FAMILY_AND_TYPE_PARAM, "Tiết diện");
		o3FMIrdxj8L(document_0, definition, "HT_SW_FrameId", "Khung / hệ");
		o3FMIrdxj8L(document_0, definition, "HT_SW_ElementKey", "Element key");
		tFtMIXkoUI4(document_0, definition, "HT_SW_NetWeightKg", "Net (kg)");
		tFtMIXkoUI4(document_0, definition, "HT_SW_WasteWeightKg", "Hao hụt (kg)");
		tFtMIXkoUI4(document_0, definition, "HT_SW_PaintAreaM2", "Sơn (m²)");
		definition.IsItemized = true;
		definition.ShowGrandTotal = true;
		definition.ShowGrandTotalTitle = true;
		WarehouseOwnershipStorage.CoqMIgp9gBX(viewSchedule, string_0, "SCHEDULE:" + builtInCategory_0, builtInCategory_0.ToString(), "QuantitySchedule");
		return viewSchedule;
	}

	private static ScheduleField UwMMI6PLE4t(object object_1, ScheduleDefinition scheduleDefinition_0, BuiltInParameter builtInParameter_0, string string_0)
	{
		long F8vJzEKr2gf = new ElementId(builtInParameter_0).bqynAg4Pog4();
		SchedulableField schedulableField = scheduleDefinition_0.GetSchedulableFields().FirstOrDefault((SchedulableField item) => item.ParameterId.bqynAg4Pog4() == F8vJzEKr2gf) ?? throw new InvalidOperationException("Schedule khong co BuiltInParameter: " + builtInParameter_0);
		ScheduleField scheduleField = scheduleDefinition_0.AddField(schedulableField);
		scheduleField.ColumnHeading = string_0;
		return scheduleField;
	}

	private static ScheduleField o3FMIrdxj8L(Document document_0, ScheduleDefinition scheduleDefinition_0, string string_0, string string_1)
	{
		SchedulableField schedulableField = scheduleDefinition_0.GetSchedulableFields().FirstOrDefault((SchedulableField item) => string.Equals(item.GetName(document_0), string_0, StringComparison.OrdinalIgnoreCase)) ?? throw new InvalidOperationException("Schedule khong co shared parameter: " + string_0);
		ScheduleField scheduleField = scheduleDefinition_0.AddField(schedulableField);
		scheduleField.ColumnHeading = string_1;
		return scheduleField;
	}

	private static void tFtMIXkoUI4(Document document_0, ScheduleDefinition scheduleDefinition_0, string string_0, string string_1)
	{
		o3FMIrdxj8L(document_0, scheduleDefinition_0, string_0, string_1).DisplayType = ScheduleFieldDisplayType.Totals;
	}

	private static void VI2MI0wqBCC(Document document_0, IReadOnlyDictionary<string, ViewSheet> ireadOnlyDictionary_0, IReadOnlyList<ViewSchedule> ireadOnlyList_0)
	{
		ViewSheet viewSheet = ireadOnlyDictionary_0.Values.LastOrDefault();
		if (viewSheet != null)
		{
			for (int i = 0; i < ireadOnlyList_0.Count; i++)
			{
				ScheduleSheetInstance.Create(document_0, viewSheet.Id, ireadOnlyList_0[i].Id, new XYZ(Unit(40.0 + (double)i * 180.0), Unit(40.0), 0.0));
			}
		}
	}

	private static XYZ U4kMI2s98MA(FramePoint3 framePoint3_0, WarehouseDrawingViewKind warehouseDrawingViewKind_0)
	{
		switch (warehouseDrawingViewKind_0)
		{
		case WarehouseDrawingViewKind.ColumnPlan:
		case WarehouseDrawingViewKind.RoofFramingPlan:
		case WarehouseDrawingViewKind.MezzaninePlan:
		case WarehouseDrawingViewKind.CranePlan:
			return new XYZ(Unit(framePoint3_0.X), Unit(framePoint3_0.Y), 0.0);
		case WarehouseDrawingViewKind.LongitudinalElevation:
			return new XYZ(Unit(framePoint3_0.Y), Unit(framePoint3_0.Z), 0.0);
		default:
			return new XYZ(Unit(framePoint3_0.X), Unit((framePoint3_0.Z != 0.0) ? framePoint3_0.Z : framePoint3_0.Y), 0.0);
		}
	}

	private static XYZ kxlMIfeVo5y(int int_0)
	{
		int num = int_0 % 2;
		int num2 = int_0 / 2;
		return new XYZ(Unit(90.0 + (double)num * 220.0), Unit(210.0 - (double)num2 * 120.0), 0.0);
	}

	private static double Unit(double millimeters)
	{
		return UnitUtils.ConvertToInternalUnits(millimeters, UnitTypeId.Millimeters);
	}

	private static string y4ZMIIkwc2K(Document document_0, string string_0, ElementId elementId_0)
	{
		if (new HashSet<string>(from View item in new FilteredElementCollector(document_0).OfClass(typeof(View))
			where item.Id.bqynAg4Pog4() != elementId_0.bqynAg4Pog4()
			select item.Name, StringComparer.OrdinalIgnoreCase).Contains(string_0))
		{
			throw new InvalidOperationException("Ten view da ton tai nhung khong thuoc ownership hien tai: " + string_0);
		}
		return string_0;
	}

	private static string gPfMIyrqQPG(Document document_0, string string_0, ElementId elementId_0)
	{
		if (new HashSet<string>(from ViewSheet item in new FilteredElementCollector(document_0).OfClass(typeof(ViewSheet))
			where item.Id.bqynAg4Pog4() != elementId_0.bqynAg4Pog4()
			select item.SheetNumber, StringComparer.OrdinalIgnoreCase).Contains(string_0))
		{
			throw new InvalidOperationException("So sheet da ton tai nhung khong thuoc ownership hien tai: " + string_0);
		}
		return string_0;
	}

	private static WarehouseCommitResult VfKMISpWe1K(string string_0)
	{
		return new WarehouseCommitResult(bool_1: false, 0, 0, 0, 0, Array.Empty<string>(), string_0);
	}

	internal static bool zmWpO4Q1ryPJUkNIcuAV()
	{
		return wwIlqBQ16xW5HVaCVIKA == null;
	}
}
