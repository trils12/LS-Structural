using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

internal sealed class RC2DFamilyBuilder
{
	private sealed class DN5uJ7PbqIgMvODlOGXL : IFailuresPreprocessor
	{
		[CompilerGenerated]
		private bool Fn8PbgVJEsd;

		[CompilerGenerated]
		private readonly List<string> tt0PbaWNPEC = new List<string>();

		internal static object ehVbKn0P5W78xINxjq5j;

		public bool OnlyOverconstraint
		{
			[CompilerGenerated]
			get
			{
				return Fn8PbgVJEsd;
			}
			[CompilerGenerated]
			private set
			{
				Fn8PbgVJEsd = value;
			}
		}

		public List<string> Messages
		{
			[CompilerGenerated]
			get
			{
				return tt0PbaWNPEC;
			}
		}

		public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
		{
			bool flag = false;
			bool flag2 = true;
			foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
			{
				Messages.Add(failureMessage.GetDescriptionText());
				if (failureMessage.GetSeverity() != FailureSeverity.Warning)
				{
					flag = true;
					FailureDefinitionId failureDefinitionId = failureMessage.GetFailureDefinitionId();
					flag2 &= failureDefinitionId.Equals(BuiltInFailures.FamilyFailures.FamilyOverconstraintCB) || failureDefinitionId.Equals(BuiltInFailures.FamilyFailures.FamilyOverconstraint);
				}
				else
				{
					failuresAccessor_0.DeleteWarning(failureMessage);
				}
			}
			OnlyOverconstraint = flag & flag2;
			if (!flag)
			{
				return FailureProcessingResult.Continue;
			}
			return FailureProcessingResult.ProceedWithRollBack;
		}

		internal static bool NSq7kl0PuvYGiUjSwLkF()
		{
			return ehVbKn0P5W78xINxjq5j == null;
		}
	}

	[CompilerGenerated]
	private readonly Document AbDL2ubNtrI;

	[CompilerGenerated]
	private readonly View tReL21pg6s0;

	[CompilerGenerated]
	private readonly Dictionary<string, FamilyParameter> vNBL27MYY21 = new Dictionary<string, FamilyParameter>();

	private readonly ReferencePlane AVBL2OMdweT;

	private readonly ReferencePlane HmVL2qkq2fC;

	private int x6gL2gHxUHj;

	private readonly List<Action> cMML2aQliuM = new List<Action>();

	private readonly List<Action> m7oL2Kx0Y1G = new List<Action>();

	private readonly HashSet<Action> uxcL2Eu3vLJ = new HashSet<Action>();

	private static object dRUJMLw5l3Y8vOGS2kSU;

	public Document Document
	{
		[CompilerGenerated]
		get
		{
			return AbDL2ubNtrI;
		}
	}

	public View View
	{
		[CompilerGenerated]
		get
		{
			return tReL21pg6s0;
		}
	}

	public FamilyManager Manager => Document.FamilyManager;

	public Dictionary<string, FamilyParameter> Parameters
	{
		[CompilerGenerated]
		get
		{
			return vNBL27MYY21;
		}
	}

	public RC2DFamilyBuilder(Document document_1, RC2DPackage rC2DPackage_0, RC2DComponentInfo rC2DComponentInfo_0, IDictionary<Guid, ExternalDefinition> idictionary_0)
	{
		AbDL2ubNtrI = document_1;
		if (!document_1.IsFamilyDocument || document_1.OwnerFamily.FamilyCategory.Id.HRlnAakAwKx() != -2002000L)
		{
			throw new InvalidOperationException("Template phải thuộc loại Detail Items.");
		}
		tReL21pg6s0 = new FilteredElementCollector(document_1).OfClass(typeof(ViewPlan)).Cast<ViewPlan>().FirstOrDefault((ViewPlan v) => !v.IsTemplate && v.ViewType == ViewType.FloorPlan) ?? throw new InvalidOperationException("Template không có Floor Plan để dựng Family 2D.");
		((Element)document_1.OwnerFamily).get_Parameter(BuiltInParameter.FAMILY_SHARED).Set(rC2DComponentInfo_0.Shared ? 1 : 0);
		Manager.NewType("Tiêu chuẩn");
		foreach (string item in rC2DComponentInfo_0.Parameters.Concat(new string[3] { "HT_Show_Component", "HT_Profile_ID", "HT_QTO_Enable" }).Distinct())
		{
			RC2DSharedParameter rC2DSharedParameter = rC2DPackage_0.Parameters[item];
			if (!idictionary_0.TryGetValue(rC2DSharedParameter.Guid, out var value) || value.Name != item || !value.GetDataType().Equals(DataType(rC2DSharedParameter.DataType)))
			{
				throw new InvalidOperationException("GUID/kiểu Shared Parameter không khớp: " + item);
			}
			FamilyParameter familyParameter = Manager.AddParameter(value, GroupTypeId.Data, isInstance: true);
			Parameters.Add(item, familyParameter);
			if (!(rC2DSharedParameter.DataType == "TEXT"))
			{
				if (rC2DSharedParameter.DataType == "INTEGER" || rC2DSharedParameter.DataType == "YESNO")
				{
					Manager.Set(familyParameter, (item == "HT_Show_Component") ? 1 : 0);
				}
				else
				{
					Manager.Set(familyParameter, 0.0);
				}
			}
			else
			{
				Manager.Set(familyParameter, "");
			}
		}
		SetText("HT_Shape_Code", rC2DComponentInfo_0.Code);
		SetText("HT_Component_Type", rC2DComponentInfo_0.Group);
		SetText("HT_QTO_Source", "2D_DISPLAY");
		AVBL2OMdweT = ((!(rC2DComponentInfo_0.Code == "SEC_RECT")) ? w5RL2hQROKg(bool_0: true) : La8L2wo5nEu(bool_0: true));
		HmVL2qkq2fC = ((!(rC2DComponentInfo_0.Code == "SEC_RECT")) ? w5RL2hQROKg(bool_0: false) : La8L2wo5nEu(bool_0: false));
		Document.Regenerate();
	}

	private static ForgeTypeId DataType(string type)
	{
		return type switch
		{
			"NUMBER" => SpecTypeId.Number, 
			"LENGTH" => SpecTypeId.Length, 
			"YESNO" => SpecTypeId.Boolean.YesNo, 
			"INTEGER" => SpecTypeId.Int.Integer, 
			"TEXT" => SpecTypeId.String.Text, 
			_ => throw new InvalidOperationException("Kiểu tham số chưa hỗ trợ: " + type), 
		};
	}

	public FamilyParameter fdIL2vwmMM9(string string_0, ForgeTypeId forgeTypeId_0)
	{
		if (!Parameters.TryGetValue(string_0, out var value))
		{
			value = Manager.AddParameter(string_0, GroupTypeId.Geometry, forgeTypeId_0, isInstance: true);
			Parameters.Add(string_0, value);
		}
		return value;
	}

	public RC2DLengthExpr Length(string name, double mm)
	{
		Manager.Set(fdIL2vwmMM9(name, SpecTypeId.Length), c3iL2G6hxGj(mm));
		return RC2DLengthExpr.AujLIK6tu4Y(name, mm);
	}

	public FamilyParameter Integer(string name, int value)
	{
		FamilyParameter familyParameter = fdIL2vwmMM9(name, SpecTypeId.Int.Integer);
		Manager.Set(familyParameter, value);
		return familyParameter;
	}

	public void Number(string name, double value)
	{
		Manager.Set(fdIL2vwmMM9(name, SpecTypeId.Number), value);
	}

	public void SetText(string name, string value)
	{
		if (Parameters.TryGetValue(name, out var value2))
		{
			Manager.Set(value2, value);
		}
	}

	public FamilyParameter Formula(string name, ForgeTypeId type, string formula)
	{
		FamilyParameter familyParameter = fdIL2vwmMM9(name, type);
		Manager.SetFormula(familyParameter, formula);
		return familyParameter;
	}

	public void cpFL2BVJ3hr(RC2DComponent rC2DComponent_0)
	{
		string[] array = new string[2] { "Start", "End" };
		foreach (string text in array)
		{
			Number("HT_Hook_" + text + "_Angle_deg", RC2DParameterValidator.Hook(rC2DComponent_0, text));
			string text2 = "HT_Hook_" + text + "_Angle_deg";
			string formula = "or(" + text2 + " = 0, or(" + text2 + " = 90, or(" + text2 + " = 135, " + text2 + " = 180)))";
			Formula("RC2D_" + text + "HookValid", SpecTypeId.Boolean.YesNo, formula);
			Formula("HT_Hook_" + text + "_Type", SpecTypeId.String.Text, "if(" + text2 + " = 0, \"NONE\", if(" + text2 + " = 90, \"90\", if(" + text2 + " = 135, \"135\", if(" + text2 + " = 180, \"180\", \"INVALID\"))))");
			int[] array2 = new int[3] { 90, 135, 180 };
			for (int j = 0; j < array2.Length; j++)
			{
				int num = array2[j];
				Formula("HT_Show_" + text + "Hook" + num, SpecTypeId.Boolean.YesNo, "and(HT_Show_Component, " + text2 + " = " + num + ")");
			}
		}
	}

	public static double c3iL2G6hxGj(double double_0)
	{
		return UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	private static XYZ Point(RC2DPointExpr point)
	{
		return new XYZ(c3iL2G6hxGj(point.X.Value), c3iL2G6hxGj(point.Y.Value), 0.0);
	}

	private ReferencePlane w5RL2hQROKg(bool bool_0)
	{
		XYZ bubbleEnd = (bool_0 ? new XYZ(c3iL2G6hxGj(-100000.0), -1.0, 0.0) : new XYZ(-1.0, c3iL2G6hxGj(-100000.0), 0.0));
		XYZ freeEnd = (bool_0 ? new XYZ(c3iL2G6hxGj(-100000.0), 1.0, 0.0) : new XYZ(1.0, c3iL2G6hxGj(-100000.0), 0.0));
		ReferencePlane referencePlane = Document.FamilyCreate.NewReferencePlane(bubbleEnd, freeEnd, XYZ.BasisZ, View);
		referencePlane.Name = ((!bool_0) ? "RC2D_Datum_Y" : "RC2D_Datum_X");
		referencePlane.Pinned = true;
		return referencePlane;
	}

	private ReferencePlane La8L2wo5nEu(bool bool_0)
	{
		ReferencePlane referencePlane = new FilteredElementCollector(Document).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>().FirstOrDefault((ReferencePlane p) => !(Math.Abs((!bool_0) ? p.Normal.Y : p.Normal.X) <= 0.99) && Math.Abs(bool_0 ? p.BubbleEnd.X : p.BubbleEnd.Y) < c3iL2G6hxGj(0.01));
		if (referencePlane == null)
		{
			referencePlane = Document.FamilyCreate.NewReferencePlane((!bool_0) ? new XYZ(-1.0, 0.0, 0.0) : new XYZ(0.0, -1.0, 0.0), bool_0 ? new XYZ(0.0, 1.0, 0.0) : new XYZ(1.0, 0.0, 0.0), XYZ.BasisZ, View);
		}
		referencePlane.Pinned = true;
		return referencePlane;
	}

	public void B8ML2Q3gNQ0(RC2DLengthExpr rC2DLengthExpr_0, RC2DLengthExpr rC2DLengthExpr_1)
	{
		ReferencePlane referencePlane = Document.FamilyCreate.NewReferencePlane(new XYZ(c3iL2G6hxGj(rC2DLengthExpr_0.Value), -1.0, 0.0), new XYZ(c3iL2G6hxGj(rC2DLengthExpr_0.Value), 1.0, 0.0), XYZ.BasisZ, View);
		ReferencePlane referencePlane2 = Document.FamilyCreate.NewReferencePlane(new XYZ(-1.0, c3iL2G6hxGj(rC2DLengthExpr_1.Value), 0.0), new XYZ(1.0, c3iL2G6hxGj(rC2DLengthExpr_1.Value), 0.0), XYZ.BasisZ, View);
		referencePlane.Name = "RC2D_Right";
		referencePlane2.Name = "RC2D_Top";
		DetailCurve[] array = (from dwfLcbLIYSNygxeu8QW1_0 in RC2DGeometryHelper.Rectangle(rC2DLengthExpr_0, rC2DLengthExpr_1)
			select Document.FamilyCreate.NewDetailCurve(View, Line.CreateBound(Point(dwfLcbLIYSNygxeu8QW1_0.Start), Point(dwfLcbLIYSNygxeu8QW1_0.End)))).ToArray();
		Document.Regenerate();
		ReferenceArray referenceArray = new ReferenceArray();
		referenceArray.Append(AVBL2OMdweT.GetReference());
		referenceArray.Append(referencePlane.GetReference());
		ReferenceArray referenceArray2 = new ReferenceArray();
		referenceArray2.Append(HmVL2qkq2fC.GetReference());
		referenceArray2.Append(referencePlane2.GetReference());
		Document.FamilyCreate.NewLinearDimension(View, Line.CreateBound(new XYZ(0.0, c3iL2G6hxGj(-100.0), 0.0), new XYZ(c3iL2G6hxGj(rC2DLengthExpr_0.Value), c3iL2G6hxGj(-100.0), 0.0)), referenceArray).FamilyLabel = Parameters["HT_B"];
		Document.FamilyCreate.NewLinearDimension(View, Line.CreateBound(new XYZ(c3iL2G6hxGj(-100.0), 0.0, 0.0), new XYZ(c3iL2G6hxGj(-100.0), c3iL2G6hxGj(rC2DLengthExpr_1.Value), 0.0)), referenceArray2).FamilyLabel = Parameters["HT_H"];
		ReferencePlane[] array2 = new ReferencePlane[4] { HmVL2qkq2fC, referencePlane, referencePlane2, AVBL2OMdweT };
		for (int num = 0; num < array.Length; num++)
		{
			Document.FamilyCreate.NewAlignment(View, array2[num].GetReference(), fjTL2r7PFoV(array[num]).Item3);
			Manager.AssociateElementParameterToFamilyParameter(((Element)array[num]).get_Parameter(BuiltInParameter.IS_VISIBLE_PARAM), Parameters["HT_Show_Component"]);
			ElementId JppPb4Bcd8I = array[num].Id;
			int eZIPbo7Dqoq = num;
			cMML2aQliuM.Add(() =>
			{
				double valueOrDefault = Manager.CurrentType.AsDouble(Parameters["HT_B"]).GetValueOrDefault();
				double valueOrDefault2 = Manager.CurrentType.AsDouble(Parameters["HT_H"]).GetValueOrDefault();
				XYZ[] array3 = new XYZ[4]
				{
					XYZ.Zero,
					new XYZ(valueOrDefault, 0.0, 0.0),
					new XYZ(valueOrDefault, valueOrDefault2, 0.0),
					new XYZ(0.0, valueOrDefault2, 0.0)
				};
				Curve geometryCurve = ((CurveElement)Document.GetElement(JppPb4Bcd8I)).GeometryCurve;
				if (!(geometryCurve.GetEndPoint(0).DistanceTo(array3[eZIPbo7Dqoq]) <= c3iL2G6hxGj(0.02)) || !(geometryCurve.GetEndPoint(1).DistanceTo(array3[(eZIPbo7Dqoq + 1) % 4]) <= c3iL2G6hxGj(0.02)))
				{
					throw new InvalidOperationException("SEC_RECT: cạnh không theo khung tham chiếu hoặc biên không kín.");
				}
			});
		}
	}

	private FamilyParameter Coordinate(Reference reference, RC2DLengthExpr value, bool x)
	{
		if (!(value.Value > -99999.0) || !(value.Value <= 100000.0))
		{
			throw new InvalidOperationException("Tọa độ vượt phạm vi dựng Family.");
		}
		if (reference == null)
		{
			throw new InvalidOperationException("Không lấy được reference hình học cho tọa độ " + (x ? "X" : "Y") + ".");
		}
		Reference EYaPbtVDhxR = (x ? AVBL2OMdweT : HmVL2qkq2fC).GetReference();
		ReferenceArray CZlPbYnLZQb = new ReferenceArray();
		CZlPbYnLZQb.Append(EYaPbtVDhxR);
		CZlPbYnLZQb.Append(reference);
		XYZ a = ((!x) ? new XYZ(0.0, c3iL2G6hxGj(-100000.0), 0.0) : new XYZ(c3iL2G6hxGj(-100000.0), 0.0, 0.0));
		XYZ b = ((!x) ? new XYZ(0.0, c3iL2G6hxGj(value.Value), 0.0) : new XYZ(c3iL2G6hxGj(value.Value), 0.0, 0.0));
		FamilyParameter tupPbdoQ47w = Formula("RC2D_Coord_" + ++x6gL2gHxUHj, SpecTypeId.Length, "100000 mm + " + value.Formula);
		m7oL2Kx0Y1G.Add(() =>
		{
			try
			{
				(Document.FamilyCreate.NewLinearDimension(View, Line.CreateBound(a, b), CZlPbYnLZQb) ?? throw new InvalidOperationException("Revit không trả về dimension.")).FamilyLabel = tupPbdoQ47w;
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException("Tạo dimension " + (x ? "X" : "Y") + " thất bại; công thức=" + value.Formula + "; mốc=" + PyLL26g0xmb(EYaPbtVDhxR) + "; đích=" + PyLL26g0xmb(reference) + ". " + ex.Message, ex);
			}
		});
		return tupPbdoQ47w;
	}

	private string PyLL26g0xmb(Reference reference_0)
	{
		try
		{
			return reference_0.ElementId.HRlnAakAwKx() + "/" + reference_0.ElementReferenceType.ToString() + "/" + reference_0.ConvertToStableRepresentation(Document);
		}
		catch
		{
			return "Không đọc được stable reference";
		}
	}

	private (Reference, Reference, Reference) fjTL2r7PFoV(CurveElement curveElement_0)
	{
		using (Options options = new Options
		{
			ComputeReferences = true,
			IncludeNonVisibleObjects = true,
			View = View
		})
		{
			using GeometryElement geometryElement = ((Element)curveElement_0).get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					if (item is Curve { Reference: not null } curve)
					{
						Reference endPointReference = curve.GetEndPointReference(0);
						Reference endPointReference2 = curve.GetEndPointReference(1);
						if (endPointReference != null && endPointReference2 != null && curve.Reference.ElementId == curveElement_0.Id)
						{
							return (endPointReference, endPointReference2, curve.Reference);
						}
					}
				}
			}
		}
		throw new InvalidOperationException("Nét Family " + curveElement_0.Id.HRlnAakAwKx() + " không có reference hình học đầu/cuối hợp lệ (ComputeReferences=true).");
	}

	public void SiTL2XPp6iA(IEnumerable<RC2DCurveSpec> ienumerable_0)
	{
		foreach (RC2DCurveSpec ey1PvncnbBW in ienumerable_0)
		{
			Curve geometryCurve = ((ey1PvncnbBW.Middle != null) ? ((Curve)Arc.Create(Point(ey1PvncnbBW.Start), Point(ey1PvncnbBW.End), Point(ey1PvncnbBW.Middle))) : ((Curve)Line.CreateBound(Point(ey1PvncnbBW.Start), Point(ey1PvncnbBW.End))));
			DetailCurve detailCurve = Document.FamilyCreate.NewDetailCurve(View, geometryCurve);
			Document.Regenerate();
			(Reference, Reference, Reference) tBuPviRWg6u = fjTL2r7PFoV(detailCurve);
			FamilyParameter fECPvH1ekJX = Coordinate(tBuPviRWg6u.Item1, ey1PvncnbBW.Start.X, x: true);
			FamilyParameter lJQPvUOKmKB = Coordinate(tBuPviRWg6u.Item1, ey1PvncnbBW.Start.Y, x: false);
			FamilyParameter hKZPvL8pvhn = Coordinate(tBuPviRWg6u.Item2, ey1PvncnbBW.End.X, x: true);
			FamilyParameter YR3PvCGsPFL = Coordinate(tBuPviRWg6u.Item2, ey1PvncnbBW.End.Y, x: false);
			ElementId S9TPvs9tojX = detailCurve.Id;
			cMML2aQliuM.Add(() =>
			{
				Curve geometryCurve2 = ((CurveElement)Document.GetElement(S9TPvs9tojX)).GeometryCurve;
				bMpL22e2lCx(geometryCurve2.GetEndPoint(0), fECPvH1ekJX, lJQPvUOKmKB);
				bMpL22e2lCx(geometryCurve2.GetEndPoint(1), hKZPvL8pvhn, YR3PvCGsPFL);
			});
			if (ey1PvncnbBW.Radius != null)
			{
				int num = ++x6gL2gHxUHj;
				FamilyParameter lkPPv91fwS6 = Formula("RC2D_Radius_" + num, SpecTypeId.Length, ey1PvncnbBW.Radius.Formula);
				num = ++x6gL2gHxUHj;
				FamilyParameter OpZPvxKoCF3 = Formula("RC2D_MidX_" + num, SpecTypeId.Length, "100000 mm + " + ey1PvncnbBW.Middle.X.Formula);
				num = ++x6gL2gHxUHj;
				FamilyParameter OwdPvm5aWp5 = Formula("RC2D_MidY_" + num, SpecTypeId.Length, "100000 mm + " + ey1PvncnbBW.Middle.Y.Formula);
				m7oL2Kx0Y1G.Add(() =>
				{
					Document.FamilyCreate.NewRadialDimension(View, tBuPviRWg6u.Item3, Point(ey1PvncnbBW.Middle)).FamilyLabel = lkPPv91fwS6;
				});
				cMML2aQliuM.Add(() =>
				{
					Arc arc = (Arc)((CurveElement)Document.GetElement(S9TPvs9tojX)).GeometryCurve;
					double num2 = Manager.CurrentType.AsDouble(lkPPv91fwS6) ?? throw new InvalidOperationException("Thiếu bán kính.");
					if (Math.Abs(arc.Radius - num2) > c3iL2G6hxGj(0.02))
					{
						throw new InvalidOperationException("Flex test: bán kính cung không theo tham số.");
					}
					bMpL22e2lCx(arc.Evaluate(0.5, normalized: true), OpZPvxKoCF3, OwdPvm5aWp5);
				});
			}
			Parameter elementParameter = ((Element)detailCurve).get_Parameter(BuiltInParameter.IS_VISIBLE_PARAM) ?? throw new InvalidOperationException("Đường Family không có tham số hiển thị.");
			Manager.AssociateElementParameterToFamilyParameter(elementParameter, Parameters[ey1PvncnbBW.Visibility]);
		}
	}

	public FamilyInstance ocoL20R31hO(FamilySymbol familySymbol_0, RC2DPointExpr rC2DPointExpr_0)
	{
		if (!familySymbol_0.IsActive)
		{
			familySymbol_0.Activate();
		}
		Document.Regenerate();
		FamilyInstance familyInstance = Document.FamilyCreate.NewFamilyInstance(Point(rC2DPointExpr_0), familySymbol_0, View);
		Document.Regenerate();
		Reference reference = familyInstance.GetReferences(FamilyInstanceReferenceType.CenterLeftRight).FirstOrDefault();
		Reference reference2 = familyInstance.GetReferences(FamilyInstanceReferenceType.CenterFrontBack).FirstOrDefault();
		if (reference == null || reference2 == null)
		{
			throw new InvalidOperationException("Family con thiếu tham chiếu tâm gốc.");
		}
		FamilyParameter puLPv3ovCuJ = Coordinate(reference, rC2DPointExpr_0.X, x: true);
		FamilyParameter TqiPvZmBKyp = Coordinate(reference2, rC2DPointExpr_0.Y, x: false);
		ElementId sR7PvTeZaiQ = familyInstance.Id;
		cMML2aQliuM.Add(() =>
		{
			bMpL22e2lCx(((LocationPoint)Document.GetElement(sR7PvTeZaiQ).Location).Point, puLPv3ovCuJ, TqiPvZmBKyp);
		});
		return familyInstance;
	}

	private void bMpL22e2lCx(XYZ xyz_0, FamilyParameter familyParameter_0, FamilyParameter familyParameter_1)
	{
		double num = (Manager.CurrentType.AsDouble(familyParameter_0) ?? throw new InvalidOperationException("Thiếu tọa độ X.")) + c3iL2G6hxGj(-100000.0);
		double num2 = (Manager.CurrentType.AsDouble(familyParameter_1) ?? throw new InvalidOperationException("Thiếu tọa độ Y.")) + c3iL2G6hxGj(-100000.0);
		if (!(Math.Abs(xyz_0.X - num) <= c3iL2G6hxGj(0.02)) || !(Math.Abs(xyz_0.Y - num2) <= c3iL2G6hxGj(0.02)))
		{
			throw new InvalidOperationException("Flex test: hình học không theo tọa độ tham số (sai số > 0,02 mm).");
		}
	}

	public void pPuL2fi06NJ()
	{
		foreach (Action item in cMML2aQliuM)
		{
			item();
		}
	}

	public void YUyL2IbPA2I()
	{
		if (Document == null || !Document.IsModifiable)
		{
			throw new InvalidOperationException("Cần transaction đang mở để regenerate và kiểm tra Family RC2D.");
		}
		Document.Regenerate();
		pPuL2fi06NJ();
	}

	public void hIiL2ykhxg0(string string_0)
	{
		Formula("RC2D_Valid_Inputs", SpecTypeId.Boolean.YesNo, string_0);
		ReferencePlane referencePlane = Document.FamilyCreate.NewReferencePlane(new XYZ(c3iL2G6hxGj(50000.0), 0.0, 0.0), new XYZ(c3iL2G6hxGj(50000.0), 1.0, 0.0), XYZ.BasisZ, View);
		ReferencePlane referencePlane2 = Document.FamilyCreate.NewReferencePlane(new XYZ(c3iL2G6hxGj(50001.0), 0.0, 0.0), new XYZ(c3iL2G6hxGj(50001.0), 1.0, 0.0), XYZ.BasisZ, View);
		referencePlane.Pinned = true;
		Document.Regenerate();
		ReferenceArray n5UPvJkDdp8 = new ReferenceArray();
		n5UPvJkDdp8.Append(referencePlane.GetReference());
		n5UPvJkDdp8.Append(referencePlane2.GetReference());
		FamilyParameter d6vPvDZWWvm = Formula("RC2D_Validity_Guard", SpecTypeId.Length, "if(RC2D_Valid_Inputs, 1 mm, -1 mm)");
		Action item = () =>
		{
			Document.FamilyCreate.NewLinearDimension(View, Line.CreateBound(new XYZ(c3iL2G6hxGj(50000.0), 0.0, 0.0), new XYZ(c3iL2G6hxGj(50001.0), 0.0, 0.0)), n5UPvJkDdp8).FamilyLabel = d6vPvDZWWvm;
		};
		m7oL2Kx0Y1G.Add(item);
		uxcL2Eu3vLJ.Add(item);
	}

	public void d5uL2SoomI8(ICollection<string> icollection_0)
	{
		int num = 0;
		int num2 = 0;
		foreach (Action item in m7oL2Kx0Y1G)
		{
			DN5uJ7PbqIgMvODlOGXL dN5uJ7PbqIgMvODlOGXL = new DN5uJ7PbqIgMvODlOGXL();
			using Transaction transaction = new Transaction(Document, "Ràng buộc RC2D " + (num + num2 + 1));
			transaction.Start();
			transaction.SetFailureHandlingOptions(transaction.GetFailureHandlingOptions().SetFailuresPreprocessor(dN5uJ7PbqIgMvODlOGXL).SetClearAfterRollback(bFlag: true));
			item();
			TransactionStatus transactionStatus = transaction.Commit();
			if (transactionStatus != TransactionStatus.Committed)
			{
				if (transactionStatus != TransactionStatus.RolledBack || !dN5uJ7PbqIgMvODlOGXL.OnlyOverconstraint || uxcL2Eu3vLJ.Contains(item))
				{
					throw new InvalidOperationException("Không tạo được ràng buộc RC2D: " + string.Join("; ", dN5uJ7PbqIgMvODlOGXL.Messages));
				}
				num2++;
			}
			else
			{
				num++;
			}
		}
		icollection_0.Add("Ràng buộc đã giữ: " + num + "; ứng viên gây overconstraint đã rollback: " + num2 + ". Bắt buộc kiểm tra hình học và flex trước khi lưu.");
		pPuL2fi06NJ();
	}

	public void qy4L2W5yAD5(FamilyInstance familyInstance_0, string string_0, FamilyParameter familyParameter_0)
	{
		Parameter elementParameter = familyInstance_0.LookupParameter(string_0) ?? throw new InvalidOperationException("Family con thiếu " + string_0);
		if (!Manager.CanElementParameterBeAssociated(elementParameter))
		{
			throw new InvalidOperationException("Không liên kết được " + string_0);
		}
		Manager.AssociateElementParameterToFamilyParameter(elementParameter, familyParameter_0);
	}

	public void ML1L2806vuQ(FamilyInstance familyInstance_0, string string_0, string string_1, ForgeTypeId forgeTypeId_0, string string_2)
	{
		qy4L2W5yAD5(familyInstance_0, string_0, Formula(string_1, forgeTypeId_0, string_2));
	}

	[CompilerGenerated]
	private DetailCurve pisL25nKGFd(RC2DCurveSpec dwfLcbLIYSNygxeu8QW1_0)
	{
		return Document.FamilyCreate.NewDetailCurve(View, Line.CreateBound(Point(dwfLcbLIYSNygxeu8QW1_0.Start), Point(dwfLcbLIYSNygxeu8QW1_0.End)));
	}

	internal static bool bMLdIDw5MewBoPgSoGWD()
	{
		return dRUJMLw5l3Y8vOGS2kSU == null;
	}
}
