using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Slab.SectionDetailing;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class SlabSectionTagger
{
	private readonly Document tvmiENltMbW;

	private readonly object HJaiEcp7ofO;

	private readonly SlabSectionAnalyzer l2XiETQdlZG;

	internal static object Y8A2lcQLAQZvpmirsm0a;

	public SlabSectionTagger(Document document_1, ViewSection viewSection_0)
	{
		tvmiENltMbW = document_1;
		HJaiEcp7ofO = viewSection_0;
		l2XiETQdlZG = new SlabSectionAnalyzer(document_1, viewSection_0);
	}

	public void jRYiEH5oehi(List<SlabSectionSupport> list_0, SlabSectionRebarGroups slabSectionRebarGroups_0, SlabSectionSettings slabSectionSettings_0)
	{
		if (list_0 == null || list_0.Count < 2)
		{
			lMviECW6BUN(slabSectionRebarGroups_0, slabSectionSettings_0);
			return;
		}
		try
		{
			FamilySymbol familySymbol = ffCiEMaaTGf(slabSectionSettings_0.SelectedLeftTagTypeName);
			FamilySymbol familySymbol2 = ffCiEMaaTGf(slabSectionSettings_0.SelectedRightTagTypeName);
			if (familySymbol == null || familySymbol2 == null)
			{
				LogHelper.WjZndVAcK3k("[Tagger] Khong tim thay tag symbol phu hop");
				return;
			}
			double num = slabSectionSettings_0.HatTagOffsetMM / 304.8;
			double num2 = slabSectionSettings_0.TopMainTagOffsetMM / 304.8;
			double num3 = slabSectionSettings_0.BottomMainTagOffsetMM / 304.8;
			double double_ = slabSectionSettings_0.LongitudinalTagShiftMM / 304.8;
			double num4 = slabSectionSettings_0.ShoulderLengthMM / 304.8;
			HashSet<ElementId> hashSet = new HashSet<ElementId>();
			foreach (Rebar topHatRebar in slabSectionRebarGroups_0.TopHatRebars)
			{
				if (hashSet.Contains(topHatRebar.Id))
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ = ((Element)topHatRebar).get_BoundingBox((View)HJaiEcp7ofO);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				double val = l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ.Min);
				double val2 = l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ.Max);
				double num5 = Math.Min(val, val2);
				double num6 = Math.Max(val, val2);
				double num7 = (num5 + num6) / 2.0;
				double num8 = Math.Max(l2XiETQdlZG.EXCiKIXlZcw(boundingBoxXYZ.Min), l2XiETQdlZG.EXCiKIXlZcw(boundingBoxXYZ.Max));
				double num9 = RewiE97VvYL(topHatRebar);
				double val3 = num7;
				Rebar eMCROJWZ6ai = j5CiExceMMf(topHatRebar, slabSectionRebarGroups_0.HatDistRebars.Concat(slabSectionRebarGroups_0.TopDistRebars).ToList());
				if (eMCROJWZ6ai != null)
				{
					IList<Subelement> subelements = eMCROJWZ6ai.GetSubelements();
					if (subelements != null && subelements.Count >= 2)
					{
						var list = (from idx in Enumerable.Range(0, subelements.Count)
							select new
							{
								Index = idx,
								Point = QQdiEeHo5xI(eMCROJWZ6ai, idx)
							} into anon
							orderby l2XiETQdlZG.oW0iKfxnDC9(anon.Point)
							select anon).ToList();
						val3 = l2XiETQdlZG.oW0iKfxnDC9(list[1].Point) + num9;
					}
				}
				val3 = Math.Max(num5 + 125.0 / 762.0, Math.Min(val3, num6 - 125.0 / 762.0));
				XYZ pointEnd = l2XiETQdlZG.tCRiKyttpUl(val3, num8);
				XYZ xYZ = l2XiETQdlZG.tCRiKyttpUl(val3 + num4, num8 + num);
				XYZ elbowPosition = l2XiETQdlZG.tCRiKyttpUl(val3, num8 + num);
				Reference reference = YiBiEl5NOUx(topHatRebar);
				IndependentTag independentTag = IndependentTag.Create(tvmiENltMbW, ((Element)HJaiEcp7ofO).Id, reference, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ);
				independentTag.ChangeTypeId(familySymbol2.Id);
				independentTag.LeaderEndCondition = LeaderEndCondition.Free;
				independentTag.SetLeaderEnd(reference, pointEnd);
				independentTag.TagHeadPosition = xYZ;
				independentTag.SetLeaderElbow(reference, elbowPosition);
				hashSet.Add(topHatRebar.Id);
			}
			foreach (Rebar rebar in slabSectionRebarGroups_0.HatDistRebars)
			{
				if (hashSet.Contains(rebar.Id))
				{
					continue;
				}
				IList<Subelement> subelements2 = rebar.GetSubelements();
				if (subelements2 != null && subelements2.Count >= 2)
				{
					var list2 = (from idx in Enumerable.Range(0, subelements2.Count)
						select new
						{
							Index = idx,
							Point = QQdiEeHo5xI(rebar, idx)
						} into anon
						orderby l2XiETQdlZG.oW0iKfxnDC9(anon.Point)
						select anon).ToList();
					int index = list2[0].Index;
					int index2 = list2[1].Index;
					XYZ point = list2[0].Point;
					XYZ point2 = list2[1].Point;
					double num10 = l2XiETQdlZG.oW0iKfxnDC9(point);
					double num11 = l2XiETQdlZG.oW0iKfxnDC9(point2);
					double num12 = (num10 + num11) / 2.0;
					double num13 = l2XiETQdlZG.EXCiKIXlZcw(point);
					double num14 = l2XiETQdlZG.EXCiKIXlZcw(point2);
					double num15 = (num13 + num14) / 2.0;
					XYZ xYZ2 = l2XiETQdlZG.tCRiKyttpUl(num12 - num4, num15 + num);
					XYZ elbowPosition2 = l2XiETQdlZG.tCRiKyttpUl(num12, num15 + num);
					Reference reference2 = subelements2[index].GetReference();
					Reference reference3 = subelements2[index2].GetReference();
					IndependentTag independentTag2 = IndependentTag.Create(tvmiENltMbW, ((Element)HJaiEcp7ofO).Id, reference2, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ2);
					independentTag2.ChangeTypeId(familySymbol.Id);
					independentTag2.LeaderEndCondition = LeaderEndCondition.Free;
					try
					{
						independentTag2.AddReferences(new List<Reference> { reference3 });
					}
					catch (Exception ex)
					{
						LogHelper.WjZndVAcK3k("[Tagger] Loi khi add reference cho tag mu phan bo: " + ex.Message);
					}
					tvmiENltMbW.Regenerate();
					independentTag2.TagHeadPosition = xYZ2;
					List<Reference> list3 = independentTag2.GetTaggedReferences().ToList();
					if (list3.Count < 2)
					{
						independentTag2.SetLeaderEnd(reference2, point);
						independentTag2.SetLeaderElbow(reference2, elbowPosition2);
					}
					else
					{
						independentTag2.SetLeaderEnd(list3[0], point);
						independentTag2.SetLeaderElbow(list3[0], elbowPosition2);
						independentTag2.SetLeaderEnd(list3[1], point2);
						independentTag2.SetLeaderElbow(list3[1], elbowPosition2);
					}
					hashSet.Add(rebar.Id);
				}
			}
			for (int num16 = 0; num16 < list_0.Count - 1; num16++)
			{
				double maxU = list_0[num16].MaxU;
				double minU = list_0[num16 + 1].MinU;
				double num17 = minU - maxU;
				if (num17 >= slabSectionSettings_0.MinSpanLimitMM / 304.8)
				{
					double double_2 = maxU + 0.5 * num17;
					HashSet<ElementId> hashSet_ = new HashSet<ElementId>();
					uqbiEUplvAM(slabSectionRebarGroups_0.BottomMainRebars, double_2, bool_0: false, num3, double_, num4, familySymbol2, hashSet_);
					A0MiELLUv8A(slabSectionRebarGroups_0.BottomDistRebars, double_2, maxU, minU, bool_0: false, num3, num4, familySymbol, hashSet_);
					uqbiEUplvAM(slabSectionRebarGroups_0.TopMainRebars, double_2, bool_0: true, num2, double_, num4, familySymbol2, hashSet_);
					A0MiELLUv8A(slabSectionRebarGroups_0.TopDistRebars, double_2, maxU, minU, bool_0: true, num2, num4, familySymbol, hashSet_);
				}
			}
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("[Tagger] Loi khi tag theo nhip: " + ex2.Message);
		}
	}

	private void uqbiEUplvAM(List<Rebar> list_0, double double_0, bool bool_0, double double_1, double double_2, double double_3, FamilySymbol familySymbol_0, HashSet<ElementId> hashSet_0)
	{
		foreach (Rebar item in list_0)
		{
			if (hashSet_0.Contains(item.Id))
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)HJaiEcp7ofO);
			if (boundingBoxXYZ != null)
			{
				double val = l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ.Min);
				double val2 = l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ.Max);
				double num = Math.Min(val, val2);
				double num2 = Math.Max(val, val2);
				if (double_0 >= num && double_0 <= num2)
				{
					double val3 = double_0 + double_2;
					val3 = Math.Max(num + 125.0 / 762.0, Math.Min(val3, num2 - 125.0 / 762.0));
					double val4 = l2XiETQdlZG.EXCiKIXlZcw(boundingBoxXYZ.Min);
					double val5 = l2XiETQdlZG.EXCiKIXlZcw(boundingBoxXYZ.Max);
					double num3 = ((!bool_0) ? Math.Min(val4, val5) : Math.Max(val4, val5));
					XYZ pointEnd = l2XiETQdlZG.tCRiKyttpUl(val3, num3);
					double num4 = ((!bool_0) ? (0.0 - double_1) : double_1);
					XYZ xYZ = l2XiETQdlZG.tCRiKyttpUl(val3 + double_3, num3 + num4);
					XYZ elbowPosition = l2XiETQdlZG.tCRiKyttpUl(val3, num3 + num4);
					Reference reference = YiBiEl5NOUx(item);
					IndependentTag independentTag = IndependentTag.Create(tvmiENltMbW, ((Element)HJaiEcp7ofO).Id, reference, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ);
					independentTag.ChangeTypeId(familySymbol_0.Id);
					independentTag.LeaderEndCondition = LeaderEndCondition.Free;
					independentTag.SetLeaderEnd(reference, pointEnd);
					independentTag.TagHeadPosition = xYZ;
					independentTag.SetLeaderElbow(reference, elbowPosition);
					hashSet_0.Add(item.Id);
				}
			}
		}
	}

	private void A0MiELLUv8A(List<Rebar> list_0, double double_0, double double_1, double double_2, bool bool_0, double double_3, double double_4, FamilySymbol familySymbol_0, HashSet<ElementId> hashSet_0)
	{
		foreach (Rebar item5 in list_0)
		{
			IList<Subelement> subelements = item5.GetSubelements();
			if (subelements == null || subelements.Count < 2)
			{
				continue;
			}
			List<Tuple<int, XYZ>> list = new List<Tuple<int, XYZ>>();
			for (int i = 0; i < subelements.Count; i++)
			{
				XYZ xYZ = QQdiEeHo5xI(item5, i);
				double num = l2XiETQdlZG.oW0iKfxnDC9(xYZ);
				if (!(num < double_1) && num <= double_2)
				{
					list.Add(Tuple.Create(i, xYZ));
				}
			}
			if (list.Count >= 2)
			{
				List<Tuple<int, XYZ>> list2 = (from s in list.OrderBy((Tuple<int, XYZ> s) => Math.Abs(l2XiETQdlZG.oW0iKfxnDC9(s.Item2) - double_0)).Take(2)
					orderby l2XiETQdlZG.oW0iKfxnDC9(s.Item2)
					select s).ToList();
				int item = list2[0].Item1;
				int item2 = list2[1].Item1;
				XYZ item3 = list2[0].Item2;
				XYZ item4 = list2[1].Item2;
				double num2 = l2XiETQdlZG.oW0iKfxnDC9(item3);
				double num3 = l2XiETQdlZG.oW0iKfxnDC9(item4);
				double num4 = (num2 + num3) / 2.0;
				double num5 = l2XiETQdlZG.EXCiKIXlZcw(item3);
				double num6 = l2XiETQdlZG.EXCiKIXlZcw(item4);
				double num7 = (num5 + num6) / 2.0;
				double num8 = ((!bool_0) ? (0.0 - double_3) : double_3);
				XYZ xYZ2 = l2XiETQdlZG.tCRiKyttpUl(num4 - double_4, num7 + num8);
				XYZ elbowPosition = l2XiETQdlZG.tCRiKyttpUl(num4, num7 + num8);
				Reference reference = subelements[item].GetReference();
				Reference reference2 = subelements[item2].GetReference();
				IndependentTag independentTag = IndependentTag.Create(tvmiENltMbW, ((Element)HJaiEcp7ofO).Id, reference, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ2);
				independentTag.ChangeTypeId(familySymbol_0.Id);
				independentTag.LeaderEndCondition = LeaderEndCondition.Free;
				try
				{
					independentTag.AddReferences(new List<Reference> { reference2 });
				}
				catch (Exception ex)
				{
					LogHelper.WjZndVAcK3k("[Tagger] Loi khi add reference cho tag phan bo nhip: " + ex.Message);
				}
				tvmiENltMbW.Regenerate();
				independentTag.TagHeadPosition = xYZ2;
				List<Reference> list3 = independentTag.GetTaggedReferences().ToList();
				if (list3.Count < 2)
				{
					independentTag.SetLeaderEnd(reference, item3);
					independentTag.SetLeaderElbow(reference, elbowPosition);
				}
				else
				{
					independentTag.SetLeaderEnd(list3[0], item3);
					independentTag.SetLeaderElbow(list3[0], elbowPosition);
					independentTag.SetLeaderEnd(list3[1], item4);
					independentTag.SetLeaderElbow(list3[1], elbowPosition);
				}
				hashSet_0.Add(item5.Id);
			}
		}
	}

	private void lMviECW6BUN(SlabSectionRebarGroups slabSectionRebarGroups_0, SlabSectionSettings slabSectionSettings_0)
	{
		FamilySymbol familySymbol = ffCiEMaaTGf(slabSectionSettings_0.SelectedLeftTagTypeName);
		FamilySymbol familySymbol2 = ffCiEMaaTGf(slabSectionSettings_0.SelectedRightTagTypeName);
		if (familySymbol == null || familySymbol2 == null)
		{
			return;
		}
		double num = slabSectionSettings_0.HatTagOffsetMM / 304.8;
		double num2 = slabSectionSettings_0.TopMainTagOffsetMM / 304.8;
		double num3 = slabSectionSettings_0.BottomMainTagOffsetMM / 304.8;
		double num4 = slabSectionSettings_0.ShoulderLengthMM / 304.8;
		foreach (Rebar topMainRebar in slabSectionRebarGroups_0.TopMainRebars)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)topMainRebar).get_BoundingBox((View)HJaiEcp7ofO);
			if (boundingBoxXYZ != null)
			{
				double num5 = (l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ.Min) + l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ.Max)) / 2.0;
				double num6 = Math.Max(l2XiETQdlZG.EXCiKIXlZcw(boundingBoxXYZ.Min), l2XiETQdlZG.EXCiKIXlZcw(boundingBoxXYZ.Max));
				XYZ pointEnd = l2XiETQdlZG.tCRiKyttpUl(num5, num6);
				XYZ xYZ = l2XiETQdlZG.tCRiKyttpUl(num5 + num4, num6 + num2);
				XYZ elbowPosition = l2XiETQdlZG.tCRiKyttpUl(num5, num6 + num2);
				Reference reference = YiBiEl5NOUx(topMainRebar);
				IndependentTag independentTag = IndependentTag.Create(tvmiENltMbW, ((Element)HJaiEcp7ofO).Id, reference, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ);
				independentTag.ChangeTypeId(familySymbol2.Id);
				independentTag.LeaderEndCondition = LeaderEndCondition.Free;
				independentTag.SetLeaderEnd(reference, pointEnd);
				independentTag.TagHeadPosition = xYZ;
				independentTag.SetLeaderElbow(reference, elbowPosition);
			}
		}
		foreach (Rebar topHatRebar in slabSectionRebarGroups_0.TopHatRebars)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)topHatRebar).get_BoundingBox((View)HJaiEcp7ofO);
			if (boundingBoxXYZ2 != null)
			{
				double num7 = (l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ2.Min) + l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ2.Max)) / 2.0;
				double num8 = Math.Max(l2XiETQdlZG.EXCiKIXlZcw(boundingBoxXYZ2.Min), l2XiETQdlZG.EXCiKIXlZcw(boundingBoxXYZ2.Max));
				XYZ pointEnd2 = l2XiETQdlZG.tCRiKyttpUl(num7, num8);
				XYZ xYZ2 = l2XiETQdlZG.tCRiKyttpUl(num7 + num4, num8 + num);
				XYZ elbowPosition2 = l2XiETQdlZG.tCRiKyttpUl(num7, num8 + num);
				Reference reference2 = YiBiEl5NOUx(topHatRebar);
				IndependentTag independentTag2 = IndependentTag.Create(tvmiENltMbW, ((Element)HJaiEcp7ofO).Id, reference2, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ2);
				independentTag2.ChangeTypeId(familySymbol2.Id);
				independentTag2.LeaderEndCondition = LeaderEndCondition.Free;
				independentTag2.SetLeaderEnd(reference2, pointEnd2);
				independentTag2.TagHeadPosition = xYZ2;
				independentTag2.SetLeaderElbow(reference2, elbowPosition2);
			}
		}
		int num9 = 0;
		foreach (Rebar bottomMainRebar in slabSectionRebarGroups_0.BottomMainRebars)
		{
			BoundingBoxXYZ boundingBoxXYZ3 = ((Element)bottomMainRebar).get_BoundingBox((View)HJaiEcp7ofO);
			if (boundingBoxXYZ3 != null)
			{
				double num10 = (l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ3.Min) + l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ3.Max)) / 2.0;
				double num11 = Math.Min(l2XiETQdlZG.EXCiKIXlZcw(boundingBoxXYZ3.Min), l2XiETQdlZG.EXCiKIXlZcw(boundingBoxXYZ3.Max));
				double num12 = num3 + ((num9 % 2 == 0) ? 0.0 : (0.4 * (double)((View)HJaiEcp7ofO).Scale / 30.48));
				num9++;
				XYZ pointEnd3 = l2XiETQdlZG.tCRiKyttpUl(num10, num11);
				XYZ xYZ3 = l2XiETQdlZG.tCRiKyttpUl(num10 + num4, num11 - num12);
				XYZ elbowPosition3 = l2XiETQdlZG.tCRiKyttpUl(num10, num11 - num12);
				Reference reference3 = YiBiEl5NOUx(bottomMainRebar);
				IndependentTag independentTag3 = IndependentTag.Create(tvmiENltMbW, ((Element)HJaiEcp7ofO).Id, reference3, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ3);
				independentTag3.ChangeTypeId(familySymbol2.Id);
				independentTag3.LeaderEndCondition = LeaderEndCondition.Free;
				independentTag3.SetLeaderEnd(reference3, pointEnd3);
				independentTag3.TagHeadPosition = xYZ3;
				independentTag3.SetLeaderElbow(reference3, elbowPosition3);
			}
		}
		foreach (Rebar topDistRebar in slabSectionRebarGroups_0.TopDistRebars)
		{
			l2JiEilHab9(topDistRebar, num2, num4, familySymbol);
		}
		foreach (Rebar hatDistRebar in slabSectionRebarGroups_0.HatDistRebars)
		{
			l2JiEilHab9(hatDistRebar, num, num4, familySymbol);
		}
		foreach (Rebar bottomDistRebar in slabSectionRebarGroups_0.BottomDistRebars)
		{
			l2JiEilHab9(bottomDistRebar, 0.0 - num3, num4, familySymbol);
		}
	}

	private void l2JiEilHab9(Rebar rebar_0, double double_0, double double_1, FamilySymbol familySymbol_0)
	{
		IList<Subelement> subelements = rebar_0.GetSubelements();
		if (subelements != null && subelements.Count >= 2)
		{
			int num = subelements.Count / 2;
			int num2 = num + 1;
			if (num2 >= subelements.Count)
			{
				num2 = subelements.Count - 1;
				num = num2 - 1;
			}
			XYZ xYZ = QQdiEeHo5xI(rebar_0, num);
			XYZ xYZ2 = QQdiEeHo5xI(rebar_0, num2);
			double num3 = l2XiETQdlZG.oW0iKfxnDC9(xYZ);
			double num4 = l2XiETQdlZG.oW0iKfxnDC9(xYZ2);
			double num5 = (num3 + num4) / 2.0;
			double num6 = l2XiETQdlZG.EXCiKIXlZcw(xYZ);
			double num7 = l2XiETQdlZG.EXCiKIXlZcw(xYZ2);
			double num8 = (num6 + num7) / 2.0;
			XYZ xYZ3 = l2XiETQdlZG.tCRiKyttpUl(num5 - double_1, num8 + double_0);
			XYZ elbowPosition = l2XiETQdlZG.tCRiKyttpUl(num5, num8 + double_0);
			Reference reference = subelements[num].GetReference();
			Reference reference2 = subelements[num2].GetReference();
			IndependentTag independentTag = IndependentTag.Create(tvmiENltMbW, ((Element)HJaiEcp7ofO).Id, reference, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ3);
			independentTag.ChangeTypeId(familySymbol_0.Id);
			independentTag.LeaderEndCondition = LeaderEndCondition.Free;
			try
			{
				independentTag.AddReferences(new List<Reference> { reference2 });
			}
			catch
			{
			}
			tvmiENltMbW.Regenerate();
			independentTag.TagHeadPosition = xYZ3;
			List<Reference> list = independentTag.GetTaggedReferences().ToList();
			if (list.Count < 2)
			{
				independentTag.SetLeaderEnd(reference, xYZ);
				independentTag.SetLeaderElbow(reference, elbowPosition);
				return;
			}
			independentTag.SetLeaderEnd(list[0], xYZ);
			independentTag.SetLeaderElbow(list[0], elbowPosition);
			independentTag.SetLeaderEnd(list[1], xYZ2);
			independentTag.SetLeaderElbow(list[1], elbowPosition);
		}
	}

	private XYZ QQdiEeHo5xI(Rebar rebar_0, int int_0)
	{
		try
		{
			IList<Curve> list = rebar_0.GetShapeDrivenAccessor().ComputeDrivingCurves();
			if (list != null && list.Count > 0)
			{
				Curve curve = list[0];
				double length = list[0].Length;
				foreach (Curve item in list)
				{
					if (item.Length > length)
					{
						length = item.Length;
						curve = item;
					}
				}
				XYZ xYZ = curve.Evaluate(0.5, normalized: true);
				if (rebar_0.NumberOfBarPositions > 1)
				{
					RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
					if (shapeDrivenAccessor != null)
					{
						Transform barPositionTransform = shapeDrivenAccessor.GetBarPositionTransform(int_0);
						if (barPositionTransform != null)
						{
							return barPositionTransform.OfPoint(xYZ);
						}
					}
				}
				return xYZ;
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k($"[Tagger] Loi khi tinh toa do bar thu {int_0}: {ex.Message}");
		}
		return rebar_0.GetShapeDrivenAccessor().ComputeDrivingCurves()[0].Evaluate(0.5, normalized: true);
	}

	private Reference YiBiEl5NOUx(Rebar rebar_0)
	{
		try
		{
			IList<Subelement> subelements = rebar_0.GetSubelements();
			if (subelements != null && subelements.Count > 0)
			{
				return subelements[0].GetReference();
			}
		}
		catch
		{
		}
		return new Reference(rebar_0);
	}

	private FamilySymbol ffCiEMaaTGf(string string_0)
	{
		return new FilteredElementCollector(tvmiENltMbW).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol x) => x.Name == string_0);
	}

	private double RewiE97VvYL(Rebar rebar_0)
	{
		try
		{
			double maxSpacing = rebar_0.MaxSpacing;
			if (!(maxSpacing <= 0.001))
			{
				return maxSpacing;
			}
			Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_ELEM_BAR_SPACING);
			if (parameter != null && parameter.HasValue)
			{
				double num = parameter.AsDouble();
				if (num > 0.001)
				{
					return num;
				}
			}
		}
		catch
		{
		}
		return 0.49212598425196846;
	}

	private Rebar j5CiExceMMf(Rebar rebar_0, List<Rebar> list_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)HJaiEcp7ofO);
		if (boundingBoxXYZ != null)
		{
			double val = l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ.Min);
			double val2 = l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ.Max);
			double num = Math.Min(val, val2);
			double num2 = Math.Max(val, val2);
			foreach (Rebar item in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox((View)HJaiEcp7ofO);
				if (boundingBoxXYZ2 != null)
				{
					double val3 = l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ2.Min);
					double val4 = l2XiETQdlZG.oW0iKfxnDC9(boundingBoxXYZ2.Max);
					double num3 = Math.Min(val3, val4);
					double num4 = Math.Max(val3, val4);
					if (num <= num4 && !(num2 < num3))
					{
						return item;
					}
				}
			}
			return null;
		}
		return null;
	}

	[CompilerGenerated]
	private double FfAiEmM4Pmv(dynamic _003C_003Ef__AnonymousType142_0)
	{
		return l2XiETQdlZG.oW0iKfxnDC9(_003C_003Ef__AnonymousType142_0.Point);
	}

	[CompilerGenerated]
	private double RBZiEjYIyUE(dynamic _003C_003Ef__AnonymousType142_0)
	{
		return l2XiETQdlZG.oW0iKfxnDC9(_003C_003Ef__AnonymousType142_0.Point);
	}

	internal static bool xkNkBZQLFsbCnuOM14qH()
	{
		return Y8A2lcQLAQZvpmirsm0a == null;
	}
}
