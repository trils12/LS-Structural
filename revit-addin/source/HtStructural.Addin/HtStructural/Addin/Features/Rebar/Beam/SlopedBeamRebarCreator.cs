using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Rebar.Beam;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class SlopedBeamRebarCreator
{
	public class monG9GRzu0rT4en8lJGT
	{
		public double dfPRz1fj65k;

		public double htpRz73djtW;

		public XYZ ugORzOfFt59;

		public XYZ EbyRzq2TWaW;

		public object Beam;

		public double iggRzgPTGs1;

		public double S7uRzaMhSCU;

		public XYZ M96RzKPinKW;

		public XYZ FEuRzEiieFC;

		internal static object RRepbs2ysotXk2pmXjYu;

		public XYZ Dir
		{
			get
			{
				XYZ xYZ = EbyRzq2TWaW - ugORzOfFt59;
				if (xYZ.IsZeroLength())
				{
					return XYZ.BasisX;
				}
				return xYZ.Normalize();
			}
		}

		internal static bool niQbpD2yHXENyv2jjVRJ()
		{
			return RRepbs2ysotXk2pmXjYu == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public double gk3JVCSdrn6;

		public bool j0MJViQSnt1;

		public double wBTJVe5S4oj;

		public double bnGJVl1TtFG;

		public double a3dJVMWD7Th;

		internal static _003C_003Ec__DisplayClass8_0 CSxOfC2yT5n4Be8W7IDo;

		internal XYZ eaNJVnUMjRt(monG9GRzu0rT4en8lJGT seg, double s)
		{
			double num = 0.0;
			if (!(seg.htpRz73djtW - seg.dfPRz1fj65k <= 1E-05))
			{
				num = (s - seg.dfPRz1fj65k) / (seg.htpRz73djtW - seg.dfPRz1fj65k);
			}
			XYZ xYZ = seg.ugORzOfFt59 + num * (seg.EbyRzq2TWaW - seg.ugORzOfFt59);
			double num2 = gk3JVCSdrn6 + seg.S7uRzaMhSCU;
			double iggRzgPTGs = seg.iggRzgPTGs1;
			double num3 = ((Element)seg.Beam).get_Parameter(BuiltInParameter.Z_OFFSET_VALUE)?.AsDouble() ?? 0.0;
			int num4 = ((Element)seg.Beam).get_Parameter(BuiltInParameter.Z_JUSTIFICATION)?.AsInteger() ?? 0;
			double num5 = 0.0;
			if (num4 != 0)
			{
				if (num4 != 1)
				{
					if (num4 != 2)
					{
						if (num4 == 3)
						{
							num5 = iggRzgPTGs / 2.0;
						}
					}
					else
					{
						num5 = iggRzgPTGs;
					}
				}
				else
				{
					num5 = iggRzgPTGs / 2.0;
				}
			}
			else
			{
				num5 = 0.0;
			}
			num5 += num3;
			double num6 = ((!j0MJViQSnt1) ? (num5 - iggRzgPTGs + wBTJVe5S4oj) : (num5 - wBTJVe5S4oj));
			return xYZ + num2 * seg.M96RzKPinKW + num6 * seg.FEuRzEiieFC;
		}

		internal bool d56JVsp0vwr(monG9GRzu0rT4en8lJGT b)
		{
			return b.htpRz73djtW > bnGJVl1TtFG - 0.001;
		}

		internal bool oibJVHY8rCr(monG9GRzu0rT4en8lJGT b)
		{
			return b.htpRz73djtW > a3dJVMWD7Th - 0.001;
		}

		internal double AFLJVUN3URI(monG9GRzu0rT4en8lJGT seg)
		{
			double iggRzgPTGs = seg.iggRzgPTGs1;
			double num = ((Element)seg.Beam).get_Parameter(BuiltInParameter.Z_OFFSET_VALUE)?.AsDouble() ?? 0.0;
			int num2 = ((Element)seg.Beam).get_Parameter(BuiltInParameter.Z_JUSTIFICATION)?.AsInteger() ?? 0;
			double num3;
			if (num2 != 1 && num2 != 3)
			{
				num3 = ((num2 != 2) ? 0.0 : iggRzgPTGs);
			}
			else
			{
				num3 = iggRzgPTGs / 2.0;
			}
			num3 += num;
			if (!j0MJViQSnt1)
			{
				return num3 - iggRzgPTGs + wBTJVe5S4oj;
			}
			return num3 - wBTJVe5S4oj;
		}

		internal bool syUJVLLKipp(monG9GRzu0rT4en8lJGT b)
		{
			if (b.htpRz73djtW <= bnGJVl1TtFG - 0.001)
			{
				return false;
			}
			return b.dfPRz1fj65k < a3dJVMWD7Th + 0.001;
		}

		internal static bool wKOACS2y3wVwVidfW5Gm()
		{
			return CSxOfC2yT5n4Be8W7IDo == null;
		}
	}

	private Document Xg3em8ASbyx;

	private const double ConcreteCover = 25.0;

	private const double StirrupDiameter = 8.0;

	private const double LayerSpacing = 30.0;

	private static object n0IExUQxLrNgMdtqEqoM;

	public SlopedBeamRebarCreator(Document document_1)
	{
		Xg3em8ASbyx = document_1;
	}

	public void EXTemvdLmMs(SlopedBeamDetailingContext slopedBeamDetailingContext_0)
	{
		if (slopedBeamDetailingContext_0 == null || slopedBeamDetailingContext_0.Groups == null)
		{
			return;
		}
		foreach (SlopedBeamGroup group in slopedBeamDetailingContext_0.Groups)
		{
			rxlemBVJUK8(group, slopedBeamDetailingContext_0.Settings);
		}
	}

	private void rxlemBVJUK8(SlopedBeamGroup slopedBeamGroup_0, BeamDetailingSettings beamDetailingSettings_0)
	{
		if (slopedBeamGroup_0.RebarSets != null && slopedBeamGroup_0.RebarSets.Count != 0)
		{
			List<RebarSetModel> list = slopedBeamGroup_0.RebarSets.Where((RebarSetModel r) => r.Type == BeamRebarType.Stirrup).ToList();
			List<RebarSetModel> list2 = slopedBeamGroup_0.RebarSets.Where((RebarSetModel r) => r.Type != BeamRebarType.Stirrup).ToList();
			if (list.Any())
			{
				vDvemXi4039(slopedBeamGroup_0, list);
			}
			if (list2.Any())
			{
				Ir4emGMXjY2(slopedBeamGroup_0, list2, beamDetailingSettings_0);
			}
		}
	}

	private void Ir4emGMXjY2(SlopedBeamGroup slopedBeamGroup_0, List<RebarSetModel> list_0, BeamDetailingSettings beamDetailingSettings_0)
	{
		foreach (RebarSetModel item in list_0)
		{
			vDoemhC5Uds(slopedBeamGroup_0, item, beamDetailingSettings_0);
		}
	}

	private void vDoemhC5Uds(SlopedBeamGroup slopedBeamGroup_0, RebarSetModel rebarSetModel_0, BeamDetailingSettings beamDetailingSettings_0)
	{
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals36 = new _003C_003Ec__DisplayClass8_0();
		if (slopedBeamGroup_0.Spans.Count == 0)
		{
			return;
		}
		L48emwlTWSF($"CreateMainBarSet: Type={rebarSetModel_0.Type}, StartIdx={rebarSetModel_0.StartSupportIndex}, EndIdx={rebarSetModel_0.EndSupportIndex}, SpanCount={slopedBeamGroup_0.Spans.Count}");
		int num = rebarSetModel_0.StartSupportIndex;
		int num2 = rebarSetModel_0.EndSupportIndex - 1;
		if (num < 0)
		{
			num = 0;
		}
		if (num2 >= slopedBeamGroup_0.Spans.Count)
		{
			num2 = slopedBeamGroup_0.Spans.Count - 1;
		}
		bool flag = slopedBeamGroup_0.Supports.Count == 1 && num == 0 && num2 == -1;
		if (num2 >= num || num == slopedBeamGroup_0.Spans.Count || flag || rebarSetModel_0.Type == BeamRebarType.BottomAdd)
		{
			int num3 = ((num < slopedBeamGroup_0.Spans.Count) ? num : (slopedBeamGroup_0.Spans.Count - 1));
			if (num3 < 0)
			{
				return;
			}
			double num4 = 0.0032808398950131233;
			string s = rebarSetModel_0.Diameter.Replace("D", "").Replace("T", "").Replace("Φ", "");
			double num5 = 16.0;
			if (double.TryParse(s, out var result))
			{
				num5 = result;
			}
			double num6 = num5 * num4;
			CS_0024_003C_003E8__locals36.j0MJViQSnt1 = rebarSetModel_0.Type == BeamRebarType.TopMain || rebarSetModel_0.Type == BeamRebarType.TopAdd;
			double num7 = 25.0 * num4;
			double num8 = 8.0 * num4;
			double num9 = (beamDetailingSettings_0?.LayerSpacing ?? 30.0) * num4;
			CS_0024_003C_003E8__locals36.wBTJVe5S4oj = num7 + num8 + num6 / 2.0 + (double)(rebarSetModel_0.LayerIndex - 1) * num9;
			double num10 = slopedBeamGroup_0.Spans[num3].Width * num4 - 2.0 * (num7 + num8) - num6;
			if (!(num10 >= 0.0))
			{
				num10 = 0.0;
			}
			int quantity = rebarSetModel_0.Quantity;
			if (quantity < 1)
			{
				return;
			}
			RebarBarType rebarBarType = WwFemr4gMWn(rebarSetModel_0.Diameter);
			if (rebarBarType == null)
			{
				return;
			}
			XYZ xYZ = XYZ.BasisX;
			if (slopedBeamGroup_0.Spans.FirstOrDefault()?.Beam is FamilyInstance { Location: LocationCurve location })
			{
				XYZ xYZ2 = location.Curve.GetEndPoint(1) - location.Curve.GetEndPoint(0);
				xYZ = new XYZ(xYZ2.Y, 0.0 - xYZ2.X, 0.0).Normalize();
			}
			L48emwlTWSF($"Rebar Normal: {xYZ}, BarType: {rebarBarType.Name}");
			CS_0024_003C_003E8__locals36.gk3JVCSdrn6 = (0.0 - num10) / 2.0;
			if (quantity == 1)
			{
				CS_0024_003C_003E8__locals36.gk3JVCSdrn6 = 0.0;
			}
			double num11 = slopedBeamGroup_0.Spans.Sum((SlopedBeamSpan slopedBeamSpan2) => slopedBeamSpan2.ActualLength) * num4;
			double num12 = 0.0;
			double num13 = 0.0;
			if (num < 0 || num >= slopedBeamGroup_0.Supports.Count)
			{
				if (num >= slopedBeamGroup_0.Supports.Count)
				{
					num12 = slopedBeamGroup_0.Supports[slopedBeamGroup_0.Supports.Count - 1].CenterParam * num4;
				}
			}
			else
			{
				num12 = slopedBeamGroup_0.Supports[num].CenterParam * num4;
			}
			int endSupportIndex = rebarSetModel_0.EndSupportIndex;
			if (endSupportIndex < 0 || endSupportIndex >= slopedBeamGroup_0.Supports.Count)
			{
				if (endSupportIndex >= slopedBeamGroup_0.Supports.Count)
				{
					num13 = num11;
				}
			}
			else
			{
				num13 = slopedBeamGroup_0.Supports[endSupportIndex].CenterParam * num4;
			}
			bool flag2 = rebarSetModel_0.Type == BeamRebarType.BottomMain || rebarSetModel_0.Type == BeamRebarType.TopMain || rebarSetModel_0.Type == BeamRebarType.BottomAdd;
			if (rebarSetModel_0.Type != BeamRebarType.TopAdd)
			{
				if (!flag2 && (num == num2 || (num == slopedBeamGroup_0.Spans.Count && num2 == num - 1)))
				{
					num13 = num12;
				}
			}
			else
			{
				num13 = num12;
			}
			if (rebarSetModel_0.Type == BeamRebarType.BottomAdd)
			{
				int startSupportIndex = rebarSetModel_0.StartSupportIndex;
				if (startSupportIndex >= 0 && startSupportIndex < slopedBeamGroup_0.Spans.Count)
				{
					double num14 = 0.0;
					for (int num15 = 0; num15 < startSupportIndex; num15++)
					{
						num14 += slopedBeamGroup_0.Spans[num15].ActualLength;
					}
					num12 = num14 * num4;
					num13 = (num14 + slopedBeamGroup_0.Spans[startSupportIndex].ActualLength) * num4;
				}
			}
			double num16 = rebarSetModel_0.AnchorXLeft * num4;
			double num17 = rebarSetModel_0.AnchorXRight * num4;
			double num18 = rebarSetModel_0.AnchorLeft * num4 - num16;
			double num19 = rebarSetModel_0.AnchorRight * num4 - num17;
			if (Math.Abs(num13 - num11) < 0.001 && rebarSetModel_0.Type != BeamRebarType.BottomAdd)
			{
				num19 = 0.0;
			}
			List<monG9GRzu0rT4en8lJGT> list = new List<monG9GRzu0rT4en8lJGT>();
			double num20 = 0.0;
			foreach (SlopedBeamSpan span in slopedBeamGroup_0.Spans)
			{
				if (!(span.Beam is FamilyInstance { Location: LocationCurve location2 } familyInstance2))
				{
					continue;
				}
				XYZ endPoint = location2.Curve.GetEndPoint(0);
				XYZ endPoint2 = location2.Curve.GetEndPoint(1);
				double num21 = 0.0;
				ElementId elementId = ((Element)familyInstance2).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM)?.AsElementId();
				if (elementId != null && elementId != ElementId.InvalidElementId && Xg3em8ASbyx.GetElement(elementId) is Level level)
				{
					num21 = level.Elevation;
				}
				double num22 = ((Element)familyInstance2).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION)?.AsDouble() ?? 0.0;
				double num23 = ((Element)familyInstance2).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION)?.AsDouble() ?? 0.0;
				endPoint = new XYZ(endPoint.X, endPoint.Y, num21 + num22);
				endPoint2 = new XYZ(endPoint2.X, endPoint2.Y, num21 + num23);
				XYZ ugORzOfFt;
				XYZ ebyRzq2TWaW;
				if (!(Math.Abs(xYZ.Y) > Math.Abs(xYZ.X)))
				{
					ugORzOfFt = ((endPoint.Y >= endPoint2.Y) ? endPoint2 : endPoint);
					ebyRzq2TWaW = ((endPoint.Y >= endPoint2.Y) ? endPoint : endPoint2);
				}
				else
				{
					ugORzOfFt = ((endPoint.X >= endPoint2.X) ? endPoint2 : endPoint);
					ebyRzq2TWaW = ((endPoint.X >= endPoint2.X) ? endPoint : endPoint2);
				}
				double num24 = span.ActualLength * num4;
				if (list.Count <= 0 || !(((Element)list.Last().Beam).Id == familyInstance2.Id))
				{
					double num25 = ((Element)familyInstance2).get_Parameter(BuiltInParameter.Y_OFFSET_VALUE)?.AsDouble() ?? 0.0;
					int num26 = ((Element)familyInstance2).get_Parameter(BuiltInParameter.Y_JUSTIFICATION)?.AsInteger() ?? 1;
					double num27 = span.Width * num4;
					double num28 = 0.0;
					if (num26 != 0)
					{
						if (num26 == 2)
						{
							num28 = (0.0 - num27) / 2.0;
						}
					}
					else
					{
						num28 = num27 / 2.0;
					}
					num28 += num25;
					monG9GRzu0rT4en8lJGT monG9GRzu0rT4en8lJGT2 = new monG9GRzu0rT4en8lJGT
					{
						dfPRz1fj65k = num20,
						htpRz73djtW = num20 + num24,
						ugORzOfFt59 = ugORzOfFt,
						EbyRzq2TWaW = ebyRzq2TWaW,
						Beam = familyInstance2,
						iggRzgPTGs1 = span.Height * num4,
						S7uRzaMhSCU = num28,
						M96RzKPinKW = xYZ
					};
					XYZ dir = monG9GRzu0rT4en8lJGT2.Dir;
					XYZ xYZ3 = dir.CrossProduct(xYZ).Normalize();
					if (!(Math.Abs(dir.Z) <= 0.9999))
					{
						xYZ3 = dir.CrossProduct(XYZ.BasisX).Normalize();
					}
					if (!(xYZ3.Z >= 0.0))
					{
						xYZ3 = -xYZ3;
					}
					monG9GRzu0rT4en8lJGT2.FEuRzEiieFC = xYZ3;
					list.Add(monG9GRzu0rT4en8lJGT2);
					num20 += num24;
				}
				else
				{
					list.Last().htpRz73djtW += num24;
					num20 += num24;
				}
			}
			CS_0024_003C_003E8__locals36.bnGJVl1TtFG = num12 - num18;
			CS_0024_003C_003E8__locals36.a3dJVMWD7Th = num13 + num19;
			monG9GRzu0rT4en8lJGT monG9GRzu0rT4en8lJGT3 = list.FirstOrDefault((monG9GRzu0rT4en8lJGT b) => b.htpRz73djtW > CS_0024_003C_003E8__locals36.bnGJVl1TtFG - 0.001) ?? list.Last();
			monG9GRzu0rT4en8lJGT monG9GRzu0rT4en8lJGT4 = list.FirstOrDefault((monG9GRzu0rT4en8lJGT b) => b.htpRz73djtW > CS_0024_003C_003E8__locals36.a3dJVMWD7Th - 0.001) ?? list.Last();
			CS_0024_003C_003E8__locals36.bnGJVl1TtFG += CS_0024_003C_003E8__locals36.AFLJVUN3URI(monG9GRzu0rT4en8lJGT3) * ejAemW9w30k(monG9GRzu0rT4en8lJGT3);
			CS_0024_003C_003E8__locals36.a3dJVMWD7Th += CS_0024_003C_003E8__locals36.AFLJVUN3URI(monG9GRzu0rT4en8lJGT4) * ejAemW9w30k(monG9GRzu0rT4en8lJGT4);
			if (CS_0024_003C_003E8__locals36.a3dJVMWD7Th < CS_0024_003C_003E8__locals36.bnGJVl1TtFG)
			{
				double a3dJVMWD7Th = CS_0024_003C_003E8__locals36.bnGJVl1TtFG;
				CS_0024_003C_003E8__locals36.bnGJVl1TtFG = CS_0024_003C_003E8__locals36.a3dJVMWD7Th;
				CS_0024_003C_003E8__locals36.a3dJVMWD7Th = a3dJVMWD7Th;
			}
			List<monG9GRzu0rT4en8lJGT> list2 = list.Where((monG9GRzu0rT4en8lJGT b) => !(b.htpRz73djtW <= CS_0024_003C_003E8__locals36.bnGJVl1TtFG - 0.001) && b.dfPRz1fj65k < CS_0024_003C_003E8__locals36.a3dJVMWD7Th + 0.001).ToList();
			if (list2.Count == 0)
			{
				if (!(CS_0024_003C_003E8__locals36.bnGJVl1TtFG < list.Last().htpRz73djtW))
				{
					list2.Add(list.Last());
				}
				else
				{
					if (CS_0024_003C_003E8__locals36.a3dJVMWD7Th > list.First().dfPRz1fj65k)
					{
						return;
					}
					list2.Add(list.First());
				}
			}
			List<Tuple<XYZ, XYZ>> list3 = new List<Tuple<XYZ, XYZ>>();
			foreach (monG9GRzu0rT4en8lJGT item4 in list2)
			{
				double num29 = Math.Max(CS_0024_003C_003E8__locals36.bnGJVl1TtFG, item4.dfPRz1fj65k);
				double num30 = Math.Min(CS_0024_003C_003E8__locals36.a3dJVMWD7Th, item4.htpRz73djtW);
				if (!(num30 >= num29))
				{
					num30 = num29;
				}
				XYZ item = CS_0024_003C_003E8__locals36.eaNJVnUMjRt(item4, num29);
				XYZ item2 = CS_0024_003C_003E8__locals36.eaNJVnUMjRt(item4, num30);
				list3.Add(new Tuple<XYZ, XYZ>(item, item2));
			}
			List<List<XYZ>> list4 = new List<List<XYZ>>();
			List<XYZ> list5 = new List<XYZ>();
			list5.Add(CS_0024_003C_003E8__locals36.eaNJVnUMjRt(list2.First(), CS_0024_003C_003E8__locals36.bnGJVl1TtFG));
			for (int num31 = 0; num31 < list3.Count - 1; num31++)
			{
				Tuple<XYZ, XYZ> tuple = list3[num31];
				Tuple<XYZ, XYZ> tuple2 = list3[num31 + 1];
				XYZ xYZ4 = (tuple.Item2 - tuple.Item1).Normalize();
				XYZ xYZ5 = (tuple2.Item2 - tuple2.Item1).Normalize();
				double num32 = tuple.Item2.DistanceTo(tuple2.Item1);
				if (num32 <= 0.16732283464566927)
				{
					if (num32 <= 0.0032808398950131233)
					{
						XYZ xYZ6 = y7EemSUsBO0(tuple.Item1, xYZ4, tuple2.Item1, xYZ5);
						if (xYZ6 == null || !(xYZ6.DistanceTo(tuple.Item2) < 5.0))
						{
							list5.Add(tuple.Item2);
						}
						else
						{
							list5.Add(xYZ6);
						}
					}
					else
					{
						list5.Add(tuple.Item2);
						XYZ item3 = tuple2.Item1 + xYZ5 * (num32 * 6.0);
						list5.Add(item3);
					}
					continue;
				}
				double C7aJVx7E96r = list2[num31].htpRz73djtW / num4;
				SlopedBeamSupport slopedBeamSupport = slopedBeamGroup_0.Supports.FirstOrDefault((SlopedBeamSupport sup) => Math.Abs(sup.CenterParam - C7aJVx7E96r) < 300.0);
				double num33 = 0.0;
				double num34 = 0.0;
				if (slopedBeamSupport != null)
				{
					double num35 = slopedBeamSupport.Width / 2.0 * num4;
					num33 = num35 - num7;
					num34 = num35 - num7;
					if (!(num33 >= 0.0))
					{
						num33 = 0.0;
					}
					if (!(num34 >= 0.0))
					{
						num34 = 0.0;
					}
				}
				XYZ xYZ7 = tuple.Item2 + xYZ4 * num33;
				XYZ xYZ8 = tuple2.Item1 - xYZ5 * num34;
				list5.Add(xYZ7);
				double num36 = ((!CS_0024_003C_003E8__locals36.j0MJViQSnt1) ? 0.0 : Math.Max(0.0, list2[num31].iggRzgPTGs1 - 2.0 * num7 - 2.0 * num6));
				if (!(num36 <= 0.0))
				{
					XYZ xYZ9 = (CS_0024_003C_003E8__locals36.j0MJViQSnt1 ? (-list2[num31].FEuRzEiieFC) : list2[num31].FEuRzEiieFC);
					list5.Add(xYZ7 + xYZ9 * num36);
				}
				list4.Add(list5);
				list5 = new List<XYZ>();
				double num37 = ((!CS_0024_003C_003E8__locals36.j0MJViQSnt1) ? 0.0 : Math.Max(0.0, list2[num31 + 1].iggRzgPTGs1 - 2.0 * num7 - 2.0 * num6));
				if (!(num37 <= 0.0))
				{
					XYZ xYZ10 = (CS_0024_003C_003E8__locals36.j0MJViQSnt1 ? (-list2[num31 + 1].FEuRzEiieFC) : list2[num31 + 1].FEuRzEiieFC);
					list5.Add(xYZ8 + xYZ10 * num37);
				}
				list5.Add(xYZ8);
			}
			if (list2.Count > 0)
			{
				list5.Add(CS_0024_003C_003E8__locals36.eaNJVnUMjRt(list2.Last(), CS_0024_003C_003E8__locals36.a3dJVMWD7Th));
			}
			list4.Add(list5);
			List<List<Curve>> list6 = new List<List<Curve>>();
			for (int num38 = 0; num38 < list4.Count; num38++)
			{
				List<XYZ> list7 = list4[num38];
				List<XYZ> list8 = new List<XYZ>();
				if (list7.Count > 0)
				{
					list8.Add(list7[0]);
				}
				for (int num39 = 1; num39 < list7.Count; num39++)
				{
					if (!(list7[num39].DistanceTo(list8.Last()) <= 0.01))
					{
						list8.Add(list7[num39]);
					}
				}
				if (list8.Count >= 3)
				{
					List<XYZ> list9 = new List<XYZ>();
					list9.Add(list8[0]);
					for (int num40 = 1; num40 < list8.Count - 1; num40++)
					{
						XYZ xYZ11 = list9.Last();
						XYZ xYZ12 = list8[num40];
						XYZ xYZ13 = list8[num40 + 1];
						XYZ xYZ14 = (xYZ12 - xYZ11).Normalize();
						XYZ source = (xYZ13 - xYZ12).Normalize();
						if (!(xYZ14.DotProduct(source) >= 0.999))
						{
							list9.Add(xYZ12);
						}
					}
					list9.Add(list8.Last());
					list8 = list9;
				}
				if (list8.Count >= 2)
				{
					List<Curve> list10 = new List<Curve>();
					XYZ xYZ15 = list8.First();
					XYZ xYZ16 = list8.Last();
					if (num38 == 0 && num16 > 0.0)
					{
						XYZ xYZ17 = ((!CS_0024_003C_003E8__locals36.j0MJViQSnt1) ? XYZ.BasisZ : (-XYZ.BasisZ));
						XYZ endpoint = xYZ15 + xYZ17 * num16;
						list10.Add(Line.CreateBound(endpoint, xYZ15));
					}
					for (int num41 = 0; num41 < list8.Count - 1; num41++)
					{
						list10.Add(Line.CreateBound(list8[num41], list8[num41 + 1]));
					}
					if (num38 == list4.Count - 1 && num17 > 0.0)
					{
						XYZ xYZ18 = (CS_0024_003C_003E8__locals36.j0MJViQSnt1 ? (-XYZ.BasisZ) : XYZ.BasisZ);
						XYZ endpoint2 = xYZ16 + xYZ18 * num17;
						list10.Add(Line.CreateBound(xYZ16, endpoint2));
					}
					List<Curve> list11 = tciemQi7GOW(list10);
					if (list11.Count > 0)
					{
						list6.Add(list11);
					}
				}
			}
			{
				foreach (List<Curve> item5 in list6)
				{
					try
					{
						Element beam = slopedBeamGroup_0.Spans[num3].Beam;
						Rebar rebar = RebarApiCompat.CreateFromCurves(Xg3em8ASbyx, RebarStyle.Standard, rebarBarType, null, null, beam, xYZ, item5, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
						if (rebar != null)
						{
							string value = beam.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
							if (!string.IsNullOrEmpty(value))
							{
								((Element)rebar).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM)?.Set(value);
							}
							if (quantity > 1)
							{
								rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(quantity, num10, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
							}
							Ic1emy3DVPK(rebar);
						}
					}
					catch (Exception ex)
					{
						L48emwlTWSF("Rebar creation EXCEPTION: " + ex.Message);
					}
				}
				return;
			}
		}
		L48emwlTWSF($"CreateMainBarSet: Invalid Range. Start={num}, End={num2}.");
	}

	private void L48emwlTWSF(string string_0)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(Path.Combine(text, "debug_sloped_beam.txt"), $"[{DateTime.Now:HH:mm:ss}] {string_0}\n");
		}
		catch
		{
		}
	}

	private List<Curve> tciemQi7GOW(List<Curve> list_0)
	{
		List<Line> list = list_0.OfType<Line>().ToList();
		if (list.Count >= 2)
		{
			List<Curve> list2 = new List<Curve>();
			for (int i = 0; i < list.Count - 1; i++)
			{
				Line line = list[i];
				Line line2 = list[i + 1];
				XYZ endPoint = line.GetEndPoint(1);
				XYZ endPoint2 = line2.GetEndPoint(0);
				XYZ xYZ = QTHem6nXffB(line, line2);
				if (xYZ == null)
				{
					try
					{
						double num = endPoint.DistanceTo(endPoint2);
						if (num > 0.003)
						{
							File.AppendAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "debug_stirrup.txt"), $"[Connectivity] Gap {num * 304.8:F1}mm at joint {i}. Forcing snap.\n");
						}
						line2 = Line.CreateBound(endPoint, line2.GetEndPoint(1));
						list[i + 1] = line2;
					}
					catch
					{
					}
				}
				else
				{
					try
					{
						if (xYZ.DistanceTo(endPoint) < 10.0)
						{
							line = Line.CreateBound(line.GetEndPoint(0), xYZ);
							line2 = Line.CreateBound(xYZ, line2.GetEndPoint(1));
							list[i + 1] = line2;
						}
					}
					catch
					{
					}
				}
				list2.Add(line);
			}
			list2.Add(list[list.Count - 1]);
			return list2;
		}
		return list_0;
	}

	private XYZ QTHem6nXffB(Line line_0, Line line_1)
	{
		XYZ endPoint = line_0.GetEndPoint(0);
		XYZ direction = line_0.Direction;
		XYZ endPoint2 = line_1.GetEndPoint(0);
		XYZ direction2 = line_1.Direction;
		XYZ xYZ = direction.CrossProduct(direction2);
		if (!xYZ.IsZeroLength())
		{
			XYZ xYZ2 = endPoint2 - endPoint;
			double num = xYZ.DotProduct(xYZ);
			if (num >= 1E-09)
			{
				double num2 = xYZ2.CrossProduct(direction2).DotProduct(xYZ) / num;
				return endPoint + num2 * direction;
			}
			return null;
		}
		return null;
	}

	private RebarBarType WwFemr4gMWn(string string_0)
	{
		if (!double.TryParse(string_0.Replace("D", "").Replace("T", "").Replace("Φ", ""), out var result))
		{
			result = 16.0;
		}
		double A8lRzoCjho0 = result / 304.8;
		return new FilteredElementCollector(Xg3em8ASbyx).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - A8lRzoCjho0) < 0.001) ?? new FilteredElementCollector(Xg3em8ASbyx).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
	}

	private void vDvemXi4039(SlopedBeamGroup slopedBeamGroup_0, List<RebarSetModel> list_0)
	{
		Dictionary<SlopedBeamSpan, double> dictionary = new Dictionary<SlopedBeamSpan, double>();
		double num = 0.0;
		foreach (SlopedBeamSpan span in slopedBeamGroup_0.Spans)
		{
			dictionary[span] = num;
			num += span.ActualLength;
		}
		foreach (RebarSetModel item in list_0)
		{
			for (int i = item.StartSupportIndex; i < item.EndSupportIndex; i++)
			{
				if (i < slopedBeamGroup_0.Spans.Count)
				{
					SlopedBeamSpan slopedBeamSpan2 = slopedBeamGroup_0.Spans[i];
					double double_ = ((!dictionary.ContainsKey(slopedBeamSpan2)) ? 0.0 : dictionary[slopedBeamSpan2]);
					Kl0em02Ut4J(slopedBeamGroup_0, slopedBeamSpan2, item, double_);
				}
			}
		}
	}

	private void Kl0em02Ut4J(SlopedBeamGroup slopedBeamGroup_0, SlopedBeamSpan slopedBeamSpan_0, RebarSetModel rebarSetModel_0, double double_0)
	{
		if (!(slopedBeamSpan_0.Beam.Location is LocationCurve { Curve: Line curve }))
		{
			return;
		}
		XYZ xYZ = curve.GetEndPoint(0);
		XYZ xYZ2 = curve.GetEndPoint(1);
		if (slopedBeamSpan_0.Beam is FamilyInstance familyInstance)
		{
			double num = 0.0;
			ElementId elementId = ((Element)familyInstance).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM)?.AsElementId();
			if (elementId != null && elementId != ElementId.InvalidElementId && Xg3em8ASbyx.GetElement(elementId) is Level level)
			{
				num = level.Elevation;
			}
			double num2 = ((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION)?.AsDouble() ?? 0.0;
			double num3 = ((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION)?.AsDouble() ?? 0.0;
			xYZ = new XYZ(xYZ.X, xYZ.Y, num + num2);
			xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, num + num3);
		}
		double num4 = Math.Abs(xYZ2.X - xYZ.X);
		double num5 = Math.Abs(xYZ2.Y - xYZ.Y);
		XYZ xYZ3;
		XYZ xYZ4;
		if (num4 <= num5)
		{
			xYZ3 = ((xYZ.Y >= xYZ2.Y) ? xYZ2 : xYZ);
			xYZ4 = ((xYZ.Y >= xYZ2.Y) ? xYZ : xYZ2);
		}
		else
		{
			xYZ3 = ((xYZ.X >= xYZ2.X) ? xYZ2 : xYZ);
			xYZ4 = ((xYZ.X >= xYZ2.X) ? xYZ : xYZ2);
		}
		XYZ xYZ5 = (xYZ4 - xYZ3).Normalize();
		double num6 = curve.Length * 304.8;
		double startParam = slopedBeamSpan_0.StartParam;
		startParam = Math.Max(0.0, Math.Min(startParam, num6 - slopedBeamSpan_0.ActualLength));
		try
		{
			File.AppendAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "debug_stirrup.txt"), $"  deltaX={num4:F2}, deltaY={num5:F2}, p0=({xYZ.X:F2},{xYZ.Y:F2},{xYZ.Z:F2}), p1=({xYZ2.X:F2},{xYZ2.Y:F2},{xYZ2.Z:F2})\n  startPt=({xYZ3.X:F2},{xYZ3.Y:F2},{xYZ3.Z:F2}), beamVec=({xYZ5.X:F2},{xYZ5.Y:F2},{xYZ5.Z:F2})\n");
		}
		catch
		{
		}
		XYZ source = ((Math.Abs(xYZ5.Z) <= 0.9999) ? XYZ.BasisZ : XYZ.BasisX);
		XYZ xYZ6 = xYZ5.CrossProduct(source).Normalize();
		XYZ xYZ7 = xYZ6.CrossProduct(xYZ5).Normalize();
		if (!(xYZ7.Z >= 0.0))
		{
			xYZ7 = -xYZ7;
			xYZ6 = -xYZ6;
		}
		RebarBarType rebarBarType = WwFemr4gMWn(rebarSetModel_0.Diameter);
		if (rebarBarType == null)
		{
			return;
		}
		RebarShape rebarShape_ = ie1emI745QB("M_T1") ?? ie1emI745QB("M_00");
		double actualLength = slopedBeamSpan_0.ActualLength;
		double QFARzdCsa9q = double_0 + actualLength;
		bool flag = slopedBeamSpan_0.StartElevation > slopedBeamSpan_0.EndElevation;
		bool flag2 = slopedBeamSpan_0.EndElevation > slopedBeamSpan_0.StartElevation;
		List<SlopedBeamSupport> source2 = slopedBeamGroup_0.Supports.ToList();
		SlopedBeamSupport slopedBeamSupport = source2.FirstOrDefault((SlopedBeamSupport s) => Math.Abs(s.CenterParam - double_0) < s.Width / 2.0 + 200.0);
		SlopedBeamSupport slopedBeamSupport2 = source2.FirstOrDefault((SlopedBeamSupport s) => Math.Abs(s.CenterParam - QFARzdCsa9q) < s.Width / 2.0 + 200.0);
		double num7 = Math.Sqrt(xYZ5.X * xYZ5.X + xYZ5.Y * xYZ5.Y);
		if (num7 < 0.01)
		{
			num7 = 1.0;
		}
		double num8 = xYZ5.Z / num7;
		double height = slopedBeamSpan_0.Height;
		double R1RRzpdGOip = 0.0;
		if (slopedBeamSupport != null)
		{
			double num9 = slopedBeamSupport.Width / 2.0 / num7 - height / 2.0 * num8;
			R1RRzpdGOip = Math.Max(0.0, slopedBeamSupport.CenterParam + num9 - double_0);
		}
		double pfZRztGNJP2 = actualLength;
		if (slopedBeamSupport2 != null)
		{
			double num10 = (0.0 - slopedBeamSupport2.Width) / 2.0 / num7 - height / 2.0 * num8;
			pfZRztGNJP2 = Math.Min(actualLength, slopedBeamSupport2.CenterParam + num10 - double_0);
		}
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "debug_stirrup.txt");
		try
		{
			if (!Directory.Exists(Path.GetDirectoryName(path)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(path));
			}
			File.AppendAllText(path, $"\n[SPAN] Mark={slopedBeamSpan_0.Mark}, spanStartOffsetMM={double_0:F0}, spanLen={actualLength:F0}, hFactor={num7:F3}, tanAlpha={num8:F3}\n  StartSupp: {((slopedBeamSupport != null) ? $"{slopedBeamSupport.Name} at {slopedBeamSupport.CenterParam:F0}, w={slopedBeamSupport.Width:F0}" : "NONE")}\n  EndSupp: {((slopedBeamSupport2 == null) ? "NONE" : $"{slopedBeamSupport2.Name} at {slopedBeamSupport2.CenterParam:F0}, w={slopedBeamSupport2.Width:F0}")}\n  validStart={R1RRzpdGOip:F0}, validEnd={pfZRztGNJP2:F0}, clearSpan={pfZRztGNJP2 - R1RRzpdGOip:F0}\n");
		}
		catch
		{
		}
		if (pfZRztGNJP2 > R1RRzpdGOip + 50.0)
		{
			List<SlopedBeamSupport> list = (from s in source2
				where !(s.CenterParam <= double_0 + R1RRzpdGOip + 50.0) && s.CenterParam < double_0 + pfZRztGNJP2 - 50.0
				orderby s.CenterParam
				select s).ToList();
			List<Tuple<double, double, int>> list2 = new List<Tuple<double, double, int>>();
			double num11 = R1RRzpdGOip;
			bool flag3 = true;
			foreach (SlopedBeamSupport item5 in list)
			{
				double num12 = item5.CenterParam - double_0;
				double num13 = (0.0 - item5.Width) / 2.0 / num7 - height / 2.0 * num8;
				double num14 = item5.Width / 2.0 / num7 - height / 2.0 * num8;
				double num15 = Math.Max(num11, num12 + num13);
				double num16 = Math.Min(pfZRztGNJP2, num12 + num14);
				if (!(num15 - num11 <= 50.0))
				{
					int item = 0;
					if (flag3 && slopedBeamSupport == null && !flag)
					{
						item = 1;
					}
					list2.Add(new Tuple<double, double, int>(num11, num15, item));
					flag3 = false;
				}
				num11 = num16;
			}
			if (!(pfZRztGNJP2 - num11 <= 50.0))
			{
				int item2 = 0;
				if (flag3 && slopedBeamSupport == null && !flag)
				{
					item2 = 1;
				}
				if (slopedBeamSupport2 == null && !flag2)
				{
					item2 = 2;
				}
				list2.Add(new Tuple<double, double, int>(num11, pfZRztGNJP2, item2));
			}
			{
				foreach (Tuple<double, double, int> item6 in list2)
				{
					double item3 = item6.Item1;
					double num17 = item6.Item2 - item6.Item1;
					int item4 = item6.Item3;
					double double_1 = (startParam + item3) / 304.8;
					double double_2 = num17 / 304.8;
					int num18 = slopedBeamGroup_0.Spans.IndexOf(slopedBeamSpan_0);
					StirrupDistributionType? nullable_ = null;
					if (num18 >= 0 && slopedBeamGroup_0.SpanDistributionOverrides.ContainsKey(num18))
					{
						nullable_ = slopedBeamGroup_0.SpanDistributionOverrides[num18];
					}
					UdLem2HjepQ(slopedBeamSpan_0.Beam, rebarBarType, rebarShape_, xYZ5, xYZ6, xYZ7, xYZ3, double_1, double_2, rebarSetModel_0, slopedBeamSpan_0, item4, nullable_);
				}
				return;
			}
		}
		try
		{
			File.AppendAllText(path, "  -> SKIPPED (clearSpan <= 50mm)\n");
		}
		catch
		{
		}
	}

	private void UdLem2HjepQ(Element element_0, RebarBarType rebarBarType_0, RebarShape rebarShape_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, double double_0, double double_1, RebarSetModel rebarSetModel_0, SlopedBeamSpan slopedBeamSpan_0, int int_0, StirrupDistributionType? nullable_0 = null)
	{
		double num = slopedBeamSpan_0.Width / 304.8;
		double num2 = slopedBeamSpan_0.Height / 304.8;
		double num3 = num - 0.19685039370078738;
		double num4 = num2 - 0.19685039370078738;
		if (!(num3 > 0.0) || !(num4 > 0.0))
		{
			return;
		}
		double num5 = 125.0 / 762.0;
		StirrupDistributionType stirrupDistributionType = rebarSetModel_0.StirrupDist;
		if (nullable_0.HasValue)
		{
			stirrupDistributionType = nullable_0.Value;
		}
		if (stirrupDistributionType != StirrupDistributionType.Uniform)
		{
			double num6 = double_1 / 4.0;
			double num7 = double_1 / 4.0;
			double num8 = double_1 - num6 - num7;
			double num9 = ((rebarSetModel_0.SpacingSupport <= 0.0) ? 150.0 : rebarSetModel_0.SpacingSupport);
			double num10 = ((rebarSetModel_0.SpacingCenter <= 0.0) ? 200.0 : rebarSetModel_0.SpacingCenter);
			double double_2 = num9;
			double double_3 = num10;
			double double_4 = num9;
			double num11 = double_0 + num5;
			double num12 = double_0 + num6 - num11;
			if (!(num12 <= 0.0))
			{
				BUDemfbeFDA(element_0, rebarBarType_0, rebarShape_0, xyz_0, xyz_1, xyz_2, xyz_3, num11, num12, double_2, rebarSetModel_0.SelectedHook);
			}
			double num13 = double_0 + num6;
			double num14 = double_0 + num6 + num8 - num13;
			if (!(num14 <= 0.0))
			{
				BUDemfbeFDA(element_0, rebarBarType_0, rebarShape_0, xyz_0, xyz_1, xyz_2, xyz_3, num13, num14, double_3, rebarSetModel_0.SelectedHook);
			}
			double num15 = double_0 + double_1 - num7;
			double num16 = double_0 + double_1 - num5 - num15;
			if (!(num16 <= 0.0))
			{
				BUDemfbeFDA(element_0, rebarBarType_0, rebarShape_0, xyz_0, xyz_1, xyz_2, xyz_3, num15, num16, double_4, rebarSetModel_0.SelectedHook);
			}
			return;
		}
		double num17 = double_0 + num5;
		double num18 = double_0 + double_1 - num5 - num17;
		if (num18 > 0.0)
		{
			double num19 = ((rebarSetModel_0.SpacingCenter <= 0.0) ? rebarSetModel_0.SpacingSupport : rebarSetModel_0.SpacingCenter);
			if (!(num19 > 0.0))
			{
				num19 = 150.0;
			}
			BUDemfbeFDA(element_0, rebarBarType_0, rebarShape_0, xyz_0, xyz_1, xyz_2, xyz_3, num17, num18, num19, rebarSetModel_0.SelectedHook);
		}
	}

	private void BUDemfbeFDA(Element element_0, RebarBarType rebarBarType_0, RebarShape rebarShape_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, double double_0, double double_1, double double_2, RebarHookType rebarHookType_0 = null)
	{
		if (!(double_2 > 0.0))
		{
			double_2 = 150.0;
		}
		double spacing = double_2 / 304.8;
		XYZ xYZ = xyz_3 + xyz_0 * double_0;
		if (!(element_0 is FamilyInstance familyInstance))
		{
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		if (familyInstance.Symbol != null)
		{
			num = familyInstance.Symbol.LookupParameter("c")?.AsDouble() ?? familyInstance.Symbol.LookupParameter("b")?.AsDouble() ?? 1.0;
			num2 = familyInstance.Symbol.LookupParameter("h")?.AsDouble() ?? 2.0;
		}
		double num3 = 0.09842519685039369;
		double num4 = num - 0.19685039370078738;
		double num5 = num2 - 0.19685039370078738;
		double num6 = element_0.get_Parameter(BuiltInParameter.Z_OFFSET_VALUE)?.AsDouble() ?? 0.0;
		int num7 = element_0.get_Parameter(BuiltInParameter.Z_JUSTIFICATION)?.AsInteger() ?? 0;
		double num8 = num6;
		if (num7 != 1)
		{
			if (num7 == 2)
			{
				num8 += num2;
			}
		}
		else
		{
			num8 += num2 / 2.0;
		}
		XYZ xYZ2 = xYZ + num8 * xyz_2;
		double num9 = num4 / 2.0;
		XYZ xYZ3 = xYZ2 - num3 * xyz_2 - num9 * xyz_1;
		XYZ xYZ4 = xYZ2 - num3 * xyz_2 + num9 * xyz_1;
		XYZ xYZ5 = xYZ4 - num5 * xyz_2;
		XYZ xYZ6 = xYZ3 - num5 * xyz_2;
		List<Curve> list = new List<Curve>();
		list.Add(Line.CreateBound(xYZ3, xYZ4));
		list.Add(Line.CreateBound(xYZ4, xYZ5));
		list.Add(Line.CreateBound(xYZ5, xYZ6));
		list.Add(Line.CreateBound(xYZ6, xYZ3));
		try
		{
			Rebar rebar = RebarApiCompat.CreateFromCurves(Xg3em8ASbyx, RebarStyle.StirrupTie, rebarBarType_0, rebarHookType_0, rebarHookType_0, element_0, xyz_0, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				string value = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
				if (!string.IsNullOrEmpty(value))
				{
					((Element)rebar).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM)?.Set(value);
					L48emwlTWSF($"  Set Partition for {rebar.Id} to '{value}'");
				}
				rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, double_1, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				Ic1emy3DVPK(rebar);
			}
		}
		catch (Exception)
		{
		}
	}

	private RebarShape ie1emI745QB(string string_0)
	{
		return new FilteredElementCollector(Xg3em8ASbyx).OfClass(typeof(RebarShape)).Cast<RebarShape>().FirstOrDefault((RebarShape s) => s.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
	}

	private void Ic1emy3DVPK(Rebar rebar_0)
	{
		if (rebar_0 == null || Xg3em8ASbyx == null)
		{
			return;
		}
		foreach (View3D item in from View3D v in new FilteredElementCollector(Xg3em8ASbyx).OfClass(typeof(View3D))
			where !v.IsTemplate
			select v)
		{
			try
			{
				if (!rebar_0.IsUnobscuredInView(item))
				{
					rebar_0.SetUnobscuredInView(item, unobscured: true);
				}
				Type type = rebar_0.GetType();
				MethodInfo method = type.GetMethod("SetSolidInView", new Type[2]
				{
					typeof(View3D),
					typeof(bool)
				});
				if (method != null)
				{
					MethodInfo method2 = type.GetMethod("IsSolidInView", new Type[1] { typeof(View3D) });
					bool flag = false;
					if (method2 != null)
					{
						flag = (bool)method2.Invoke(rebar_0, new object[1] { item });
					}
					if (!flag)
					{
						method.Invoke(rebar_0, new object[2] { item, true });
					}
				}
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	internal static XYZ y7EemSUsBO0(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		XYZ xYZ = xyz_1.CrossProduct(xyz_3);
		double num = xYZ.DotProduct(xYZ);
		if (num >= 1E-06)
		{
			double num2 = (xyz_2 - xyz_0).CrossProduct(xyz_3).DotProduct(xYZ) / num;
			return xyz_0 + num2 * xyz_1;
		}
		return null;
	}

	[CompilerGenerated]
	internal static double ejAemW9w30k(monG9GRzu0rT4en8lJGT monG9GRzu0rT4en8lJGT_0)
	{
		XYZ dir = monG9GRzu0rT4en8lJGT_0.Dir;
		double num = Math.Sqrt(dir.X * dir.X + dir.Y * dir.Y);
		if (!(num <= 1E-05))
		{
			return dir.Z / num;
		}
		return 0.0;
	}

	internal static bool KrwPA3QxCHnWQtT4vSJE()
	{
		return n0IExUQxLrNgMdtqEqoM == null;
	}
}
