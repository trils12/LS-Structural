using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Models.V2;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class BeamStirrupRebarCreatorV2
{
	private readonly BeamDetailingViewModelV2 wMLsmvy57hB;

	private readonly UIDocument gfCsmBeRcCd;

	private readonly Document rc0smGVgQ4e;

	private static object PyBVbBwCNyyy8jD0sTKq;

	public BeamStirrupRebarCreatorV2(BeamDetailingViewModelV2 beamDetailingViewModelV2_1)
	{
		wMLsmvy57hB = beamDetailingViewModelV2_1;
		if (beamDetailingViewModelV2_1 != null)
		{
			gfCsmBeRcCd = beamDetailingViewModelV2_1.UIDoc;
			rc0smGVgQ4e = beamDetailingViewModelV2_1.Doc;
		}
	}

	public void w4wsmPQhCyC(int int_0, int int_1)
	{
		int iKX3NOCetOK = 0;
		if (wMLsmvy57hB.SelectedSectionView != null && wMLsmvy57hB.SelectedSectionView.StartsWith("Span"))
		{
			int.TryParse(wMLsmvy57hB.SelectedSectionView.Replace("Span", "").Trim(), out var result);
			iKX3NOCetOK = result - 1;
		}
		if (iKX3NOCetOK < 0)
		{
			iKX3NOCetOK = 0;
		}
		if (iKX3NOCetOK >= wMLsmvy57hB.Model.Spans.Count)
		{
			iKX3NOCetOK = 0;
		}
		string spanName = $"Span {iKX3NOCetOK + 1}";
		BeamStructuralStirrupModel beamStructuralStirrupModel = wMLsmvy57hB.Model.StructuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel s) => s.SpanIndex == iKX3NOCetOK);
		if (beamStructuralStirrupModel == null)
		{
			RebarHookType selectedHook = wMLsmvy57hB.AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? wMLsmvy57hB.AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? wMLsmvy57hB.AllHookTypes.FirstOrDefault();
			BeamStructuralStirrupModel beamStructuralStirrupModel2 = new BeamStructuralStirrupModel
			{
				SpanIndex = iKX3NOCetOK,
				SpanName = spanName,
				Diameter = "D6",
				SpacingSupport = 100.0,
				SpacingCenter = 200.0,
				DistributionType = StirrupDistributionType.Files3Zone,
				SelectedHook = selectedHook
			};
			beamStructuralStirrupModel2.TogglePair(int_0 + 1, int_1 + 1);
			wMLsmvy57hB.Model.StructuralStirrupList.Add(beamStructuralStirrupModel2);
			wMLsmvy57hB.SelectedStructuralStirrup = beamStructuralStirrupModel2;
		}
		else
		{
			beamStructuralStirrupModel.TogglePair(int_0 + 1, int_1 + 1);
			if (string.IsNullOrEmpty(beamStructuralStirrupModel.Diameter) && beamStructuralStirrupModel.DefinedPairs.Count > 0)
			{
				beamStructuralStirrupModel.Diameter = "D6";
				beamStructuralStirrupModel.SpacingSupport = 100.0;
				beamStructuralStirrupModel.SpacingCenter = 200.0;
				if (beamStructuralStirrupModel.SelectedHook == null)
				{
					beamStructuralStirrupModel.SelectedHook = wMLsmvy57hB.AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? wMLsmvy57hB.AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? wMLsmvy57hB.AllHookTypes.FirstOrDefault();
				}
			}
			wMLsmvy57hB.SelectedStructuralStirrup = beamStructuralStirrupModel;
		}
		wMLsmvy57hB.uICUMiXHoRl("StructuralStirrupList");
		wMLsmvy57hB.ER9UlFRlvya();
	}

	public void vmFsmRZkF5P(Document document_1, RebarSetModel rebarSetModel_0, List<BeamSpanModelV2> list_0)
	{
		string iKi3NKpBRJe = rebarSetModel_0.Diameter;
		string s = iKi3NKpBRJe.Replace("D", "").Replace("T", "").Replace("F", "");
		double result = 8.0;
		double.TryParse(s, out result);
		double hQ03NayCpG8 = result / 304.8;
		RebarBarType rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - hQ03NayCpG8) < 0.0001);
		if (rebarBarType == null)
		{
			rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => x.Name == iKi3NKpBRJe);
		}
		if (rebarBarType == null)
		{
			rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
		}
		if (rebarBarType == null)
		{
			return;
		}
		double num = 0.0032808398950131233;
		int num2 = rebarSetModel_0.StartSupportIndex;
		if (num2 < 0)
		{
			num2 = 0;
		}
		int num3 = rebarSetModel_0.EndSupportIndex - 1;
		if (num3 >= list_0.Count)
		{
			num3 = list_0.Count - 1;
		}
		if (num3 < num2)
		{
			return;
		}
		for (int num4 = num2; num4 <= num3; num4++)
		{
			if (num4 < 0 || num4 >= list_0.Count)
			{
				continue;
			}
			BeamSpanModelV2 beamSpanModelV22 = list_0[num4];
			Element beamElement = beamSpanModelV22.BeamElement;
			if (beamElement == null)
			{
				continue;
			}
			double concreteCover = wMLsmvy57hB.ConcreteCover;
			double concreteCover2 = wMLsmvy57hB.ConcreteCover;
			double concreteCover3 = wMLsmvy57hB.ConcreteCover;
			XYZ startPoint = beamSpanModelV22.StartPoint;
			XYZ xYZ = (beamSpanModelV22.EndPoint - startPoint).Normalize();
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			XYZ xYZ3;
			XYZ xYZ4;
			if (!(beamElement is FamilyInstance familyInstance))
			{
				XYZ basisZ = XYZ.BasisZ;
				XYZ xYZ2 = xYZ.CrossProduct(basisZ);
				if (xYZ2.IsZeroLength())
				{
					basisZ = XYZ.BasisX;
					xYZ2 = xYZ.CrossProduct(basisZ);
				}
				xYZ3 = xYZ2.Normalize();
				xYZ4 = xYZ.CrossProduct(xYZ3).Normalize();
			}
			else
			{
				Transform transform = familyInstance.GetTransform();
				xYZ3 = transform.BasisY.Normalize();
				xYZ4 = transform.BasisZ.Normalize();
			}
			double num5 = beamSpanModelV22.Width;
			double num6 = 0.0;
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = beamElement.get_Geometry(options);
			double num7 = 9999.0;
			double num8 = -9999.0;
			bool flag = false;
			if (geometryElement != null)
			{
				foreach (GeometryObject item20 in geometryElement)
				{
					if (!(item20 is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (!(face is PlanarFace planarFace))
						{
							continue;
						}
						double num9 = planarFace.FaceNormal.DotProduct(xYZ3);
						if (!(Math.Abs(num9) > 0.8))
						{
							continue;
						}
						double num10 = (planarFace.Origin - startPoint).DotProduct(xYZ3);
						if (num9 <= 0.0)
						{
							if (!(num10 >= num7))
							{
								num7 = num10;
							}
						}
						else if (num10 > num8)
						{
							num8 = num10;
						}
						flag = true;
					}
				}
			}
			if (flag && num8 > num7)
			{
				double num11 = num8 - num7;
				if (num11 > 0.01)
				{
					num5 = num11 / num;
					num6 = (num8 + num7) / 2.0;
				}
			}
			double num12 = beamSpanModelV22.Height;
			if (!(num12 >= 10.0))
			{
				num12 = 500.0;
			}
			XYZ xyz_ = startPoint + xYZ * 0.1;
			double num13 = wMLsmvy57hB.tyeUlQjguT5(beamElement, xyz_, bool_20: true);
			double num14 = wMLsmvy57hB.tyeUlQjguT5(beamElement, xyz_, bool_20: false);
			double num15 = Math.Abs(num13 - num14);
			if (!(num15 <= 0.05))
			{
				num12 = num15 / num;
			}
			double z = (num13 + num14) / 2.0;
			_ = new XYZ(startPoint.X, startPoint.Y, z) + xYZ3 * num6;
			double num16 = num12 - concreteCover - concreteCover2;
			if (!(num16 >= 0.0))
			{
				num16 = 200.0;
			}
			double num17 = beamSpanModelV22.LeftSupportWidth;
			double num18 = beamSpanModelV22.RightSupportWidth;
			if (num4 > 0)
			{
				num17 = (list_0[num4 - 1].RightSupportWidth + num17) / 2.0;
			}
			if (num4 < list_0.Count - 1)
			{
				double leftSupportWidth = list_0[num4 + 1].LeftSupportWidth;
				num18 = (num18 + leftSupportWidth) / 2.0;
			}
			double num19 = 0.0;
			if (num4 > 0)
			{
				XYZ endPoint = list_0[num4 - 1].EndPoint;
				num19 = Math.Abs((beamSpanModelV22.StartPoint - endPoint).DotProduct(xYZ)) / num;
			}
			double num20 = ((!(num19 <= num17 + 10.0)) ? ((0.0 - (num19 - num17)) / 2.0) : (num17 / 2.0));
			double num21 = 0.0;
			if (num4 < list_0.Count - 1)
			{
				XYZ endPoint2 = beamSpanModelV22.EndPoint;
				num21 = Math.Abs((list_0[num4 + 1].StartPoint - endPoint2).DotProduct(xYZ)) / num;
			}
			double length = beamSpanModelV22.Length;
			double num22 = ((!(num21 <= num18 + 10.0)) ? (length + (num21 - num18) / 2.0) : (length - num18 / 2.0));
			double num23 = num22 - num20;
			List<Tuple<double, double, double, bool, bool, string>> list = new List<Tuple<double, double, double, bool, bool, string>>();
			if (rebarSetModel_0.StirrupDist != StirrupDistributionType.Uniform)
			{
				double num24 = wMLsmvy57hB.aNCUlXTvllN(num4, bool_20: false);
				double num25 = wMLsmvy57hB.aNCUlXTvllN(num4 + 1, bool_20: true);
				if (!(num24 > 0.0))
				{
					num24 = num23 / wMLsmvy57hB.SupportZoneDivisor;
				}
				if (!(num25 > 0.0))
				{
					num25 = num23 / wMLsmvy57hB.SupportZoneDivisor;
				}
				if (!(wMLsmvy57hB.SupportRounding <= 0.0))
				{
					num24 = Math.Round(num24 / wMLsmvy57hB.SupportRounding) * wMLsmvy57hB.SupportRounding;
					num25 = Math.Round(num25 / wMLsmvy57hB.SupportRounding) * wMLsmvy57hB.SupportRounding;
				}
				if (!(num24 >= 50.0))
				{
					num24 = 50.0;
				}
				if (!(num25 >= 50.0))
				{
					num25 = 50.0;
				}
				if (!(num24 + num25 <= num23))
				{
					double num26 = num23 / (num24 + num25) * 0.9;
					num24 *= num26;
					num25 *= num26;
				}
				double num27 = num20 + num24;
				double num28 = num22 - num25;
				List<Tuple<double, double, double, bool, bool, string>> list2 = new List<Tuple<double, double, double, bool, bool, string>>();
				list2.Add(new Tuple<double, double, double, bool, bool, string>(num20 + wMLsmvy57hB.StirrupOffset, num27, rebarSetModel_0.SpacingSupport, item4: true, item5: true, "DaiChinh_Goi"));
				double num29 = num27 + rebarSetModel_0.SpacingCenter;
				double num30 = num28 - rebarSetModel_0.SpacingCenter;
				if (!(num30 < num29))
				{
					list2.Add(new Tuple<double, double, double, bool, bool, string>(num29, num30, rebarSetModel_0.SpacingCenter, item4: true, item5: true, "DaiChinh_Nhip"));
				}
				list2.Add(new Tuple<double, double, double, bool, bool, string>(num28, num22 - wMLsmvy57hB.StirrupOffset, rebarSetModel_0.SpacingSupport, item4: true, item5: true, "DaiChinh_Goi"));
				List<Tuple<double, double>> list3 = new List<Tuple<double, double>>();
				if (wMLsmvy57hB.EnableHangerStirrups)
				{
					double PyU3NALjFU6 = 0.0;
					for (int num31 = 0; num31 < num4; num31++)
					{
						PyU3NALjFU6 += list_0[num31].Length;
					}
					double KUE3NF40aTq = PyU3NALjFU6 + beamSpanModelV22.Length;
					List<SecondaryBeamInfo> list4 = wMLsmvy57hB.Model.SecondaryBeams?.Where((SecondaryBeamInfo sb) =>
					{
						double num64 = sb.CenterParam * 304.8;
						return !(num64 < PyU3NALjFU6) && num64 <= KUE3NF40aTq;
					}).ToList();
					if (list4 != null)
					{
						foreach (SecondaryBeamInfo item21 in list4)
						{
							double num32 = item21.CenterParam * 304.8 - PyU3NALjFU6;
							double num33 = item21.Width / 2.0;
							double num34 = wMLsmvy57hB.StirrupOffset + (double)(wMLsmvy57hB.HangerStirrupCount - 1) * wMLsmvy57hB.HangerStirrupSpacing;
							double item = num32 - num33 - num34;
							double item2 = num32 + num33 + num34;
							list3.Add(new Tuple<double, double>(item, item2));
						}
					}
				}
				foreach (Tuple<double, double, double, bool, bool, string> item22 in list2)
				{
					List<Tuple<double, double>> list5 = new List<Tuple<double, double>>();
					if (!(item22.Item2 <= item22.Item1))
					{
						list5.Add(new Tuple<double, double>(item22.Item1, item22.Item2));
					}
					foreach (Tuple<double, double> item23 in list3)
					{
						List<Tuple<double, double>> list6 = new List<Tuple<double, double>>();
						foreach (Tuple<double, double> item24 in list5)
						{
							double item3 = item24.Item1;
							double item4 = item24.Item2;
							double item5 = item22.Item3;
							double val = item23.Item1 - item5;
							double val2 = item23.Item2 + item5;
							double num35 = Math.Max(item3, val);
							double num36 = Math.Min(item4, val2);
							if (num35 >= num36)
							{
								list6.Add(item24);
								continue;
							}
							if (!(num35 - item3 <= 10.0))
							{
								list6.Add(new Tuple<double, double>(item3, num35));
							}
							if (item4 - num36 > 10.0)
							{
								list6.Add(new Tuple<double, double>(num36, item4));
							}
						}
						list5 = list6;
					}
					foreach (Tuple<double, double> item25 in list5)
					{
						list.Add(new Tuple<double, double, double, bool, bool, string>(item25.Item1, item25.Item2, item22.Item3, item4: true, item5: true, item22.Item6));
					}
				}
			}
			else
			{
				Tuple<double, double, double, bool, bool, string> tuple = new Tuple<double, double, double, bool, bool, string>(num20 + wMLsmvy57hB.StirrupOffset, num22 - wMLsmvy57hB.StirrupOffset, rebarSetModel_0.SpacingSupport, item4: true, item5: true, "DaiChinh_CauTao");
				List<Tuple<double, double>> list7 = new List<Tuple<double, double>>();
				if (wMLsmvy57hB.EnableHangerStirrups)
				{
					double fpw3N4j143j = 0.0;
					for (int num37 = 0; num37 < num4; num37++)
					{
						fpw3N4j143j += list_0[num37].Length;
					}
					double Nux3No8Xu2y = fpw3N4j143j + beamSpanModelV22.Length;
					List<SecondaryBeamInfo> list8 = wMLsmvy57hB.Model.SecondaryBeams?.Where((SecondaryBeamInfo sb) =>
					{
						double num64 = sb.CenterParam * 304.8;
						return !(num64 < fpw3N4j143j) && num64 <= Nux3No8Xu2y;
					}).ToList();
					if (list8 != null)
					{
						foreach (SecondaryBeamInfo item26 in list8)
						{
							double num38 = item26.CenterParam * 304.8 - fpw3N4j143j;
							double num39 = item26.Width / 2.0;
							double num40 = wMLsmvy57hB.StirrupOffset + (double)(wMLsmvy57hB.HangerStirrupCount - 1) * wMLsmvy57hB.HangerStirrupSpacing;
							double spacingSupport = rebarSetModel_0.SpacingSupport;
							double item6 = num38 - num39 - num40 - spacingSupport;
							double item7 = num38 + num39 + num40 + spacingSupport;
							list7.Add(new Tuple<double, double>(item6, item7));
						}
					}
				}
				List<Tuple<double, double>> list9 = new List<Tuple<double, double>>();
				if (!(tuple.Item2 <= tuple.Item1))
				{
					list9.Add(new Tuple<double, double>(tuple.Item1, tuple.Item2));
				}
				foreach (Tuple<double, double> item27 in list7)
				{
					List<Tuple<double, double>> list10 = new List<Tuple<double, double>>();
					foreach (Tuple<double, double> item28 in list9)
					{
						double num41 = Math.Max(item28.Item1, item27.Item1);
						double num42 = Math.Min(item28.Item2, item27.Item2);
						if (num41 >= num42)
						{
							list10.Add(item28);
							continue;
						}
						if (!(num41 - item28.Item1 <= 10.0))
						{
							list10.Add(new Tuple<double, double>(item28.Item1, num41));
						}
						if (item28.Item2 - num42 > 10.0)
						{
							list10.Add(new Tuple<double, double>(num42, item28.Item2));
						}
					}
					list9 = list10;
				}
				foreach (Tuple<double, double> item29 in list9)
				{
					list.Add(new Tuple<double, double, double, bool, bool, string>(item29.Item1, item29.Item2, rebarSetModel_0.SpacingSupport, item4: true, item5: true, "DaiChinh_CauTao"));
				}
			}
			List<Tuple<double, double, double, bool, bool, string>> list11 = new List<Tuple<double, double, double, bool, bool, string>>();
			List<double> list12 = new List<double>();
			if (beamSpanModelV22.VirtualSupports != null)
			{
				foreach (BeamSectionChangePointV2 virtualSupport in beamSpanModelV22.VirtualSupports)
				{
					list12.Add(virtualSupport.DistanceFromStart);
				}
			}
			list12.Sort();
			foreach (Tuple<double, double, double, bool, bool, string> item30 in list)
			{
				double item8 = item30.Item1;
				double item9 = item30.Item2;
				List<double> list13 = new List<double>();
				list13.Add(item8);
				foreach (double item31 in list12)
				{
					if (item31 > item8 + 10.0 && item31 < item9 - 10.0)
					{
						list13.Add(item31);
					}
				}
				list13.Add(item9);
				for (int num43 = 0; num43 < list13.Count - 1; num43++)
				{
					double item10 = list13[num43];
					double item11 = list13[num43 + 1];
					bool item12 = num43 == 0 && item30.Item4;
					bool item13 = num43 == list13.Count - 2 && item30.Item5;
					list11.Add(new Tuple<double, double, double, bool, bool, string>(item10, item11, item30.Item3, item12, item13, item30.Item6));
				}
			}
			foreach (Tuple<double, double, double, bool, bool, string> item32 in list11)
			{
				double item14 = item32.Item1;
				double item15 = item32.Item2;
				double item16 = item32.Item3;
				bool item17 = item32.Item4;
				bool item18 = item32.Item5;
				string item19 = item32.Item6;
				double num44 = item15 - item14;
				if (num44 < 0.01)
				{
					continue;
				}
				double num45 = (item14 + item15) / 2.0;
				Element element_ = beamElement;
				if (beamSpanModelV22.VirtualSupports != null && beamSpanModelV22.VirtualSupports.Count > 0)
				{
					for (int num46 = 0; num46 < beamSpanModelV22.VirtualSupports.Count; num46++)
					{
						if (!(num45 < beamSpanModelV22.VirtualSupports[num46].DistanceFromStart) && beamSpanModelV22.AdditionalBeamElements != null && num46 < beamSpanModelV22.AdditionalBeamElements.Count && beamSpanModelV22.AdditionalBeamElements[num46] != null)
						{
							element_ = beamSpanModelV22.AdditionalBeamElements[num46];
						}
					}
				}
				double num47 = beamSpanModelV22.Height;
				double width = beamSpanModelV22.Width;
				XYZ xyz_2 = startPoint + xYZ * (num45 * num);
				double num48 = wMLsmvy57hB.tyeUlQjguT5(element_, xyz_2, bool_20: true);
				double num49 = wMLsmvy57hB.tyeUlQjguT5(element_, xyz_2, bool_20: false);
				double num50 = Math.Abs(num48 - num49);
				if (!(num50 <= 0.05))
				{
					num47 = num50 / num;
				}
				double num51 = num6;
				double z2 = (num48 + num49) / 2.0;
				XYZ xYZ5 = new XYZ(startPoint.X, startPoint.Y, z2) + xYZ3 * num51;
				double num52 = width - 2.0 * concreteCover3;
				double num53 = num47 - concreteCover - concreteCover2;
				if (!(num52 >= 0.0))
				{
					num52 = 100.0;
				}
				if (!(num53 >= 0.0))
				{
					num53 = 200.0;
				}
				XYZ xYZ6 = xYZ5 + xYZ * (item14 * num);
				try
				{
					double num54 = Math.Max(50.0, num52 - ((result <= 0.0) ? 8.0 : result)) / 2.0 * num;
					double num55 = Math.Max(50.0, num53 - ((result <= 0.0) ? 8.0 : result)) / 2.0 * num;
					double num56 = ((result <= 0.0) ? 8.0 : result) / 2.0 * num;
					XYZ xYZ7 = xYZ6 - xYZ3 * num54 - xYZ4 * num55;
					XYZ xYZ8 = xYZ6 + xYZ3 * num54 - xYZ4 * num55;
					XYZ xYZ9 = xYZ6 + xYZ3 * num54 + xYZ4 * num55 + xYZ3 * num56 + xYZ4 * num56;
					XYZ xYZ10 = xYZ6 - xYZ3 * num54 + xYZ4 * num55;
					List<Curve> list14 = new List<Curve>();
					if (num5 >= 150.0)
					{
						wMLsmvy57hB.h5sUlG7x3IY(list14, xYZ10, xYZ7);
						wMLsmvy57hB.h5sUlG7x3IY(list14, xYZ7, xYZ8);
						wMLsmvy57hB.h5sUlG7x3IY(list14, xYZ8, xYZ9);
						wMLsmvy57hB.h5sUlG7x3IY(list14, xYZ9, xYZ10);
					}
					else
					{
						XYZ xyz_3 = xYZ6 + xYZ4 * num55;
						XYZ xyz_4 = xYZ6 - xYZ4 * num55;
						wMLsmvy57hB.h5sUlG7x3IY(list14, xyz_3, xyz_4);
					}
					RebarHookType rebarHookType = rebarSetModel_0.SelectedHookStart;
					RebarHookType rebarHookType2 = rebarSetModel_0.SelectedHookEnd;
					if (rebarHookType == null)
					{
						rebarHookType = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
					}
					if (rebarHookType2 == null)
					{
						rebarHookType2 = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
					}
					bool flag2 = true;
					bool flag3;
					int num57 = ((flag3 = num5 < 150.0) ? 1 : 3);
					if (list14.Count >= num57)
					{
						for (int num58 = 0; num58 < list14.Count; num58++)
						{
							if (list14[num58].Length >= 0.005)
							{
								if (list14.Count <= 1 || num58 >= list14.Count - 1)
								{
									if (!flag3 && list14.Count > 1 && list14[num58].GetEndPoint(1).DistanceTo(list14[0].GetEndPoint(0)) > 0.005)
									{
										flag2 = false;
										break;
									}
									continue;
								}
								Curve curve = list14[num58 + 1];
								if (list14[num58].GetEndPoint(1).DistanceTo(curve.GetEndPoint(0)) > 0.005)
								{
									flag2 = false;
									break;
								}
								continue;
							}
							flag2 = false;
							break;
						}
					}
					else
					{
						flag2 = false;
					}
					if (!flag2)
					{
						continue;
					}
					Rebar rebar = null;
					rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, rebarBarType, rebarHookType, rebarHookType2, beamElement, xYZ, list14, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: false);
					if (rebar == null)
					{
						rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, rebarBarType, null, null, beamElement, xYZ, list14, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
					}
					if (rebar != null && !flag3)
					{
						try
						{
							document_1.Regenerate();
							RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
							XYZ xYZ11;
							BoundingBoxXYZ boundingBoxXYZ;
							double num59;
							double num60;
							Parameter parameter;
							Parameter parameter2;
							Parameter parameter3;
							Parameter parameter4;
							int num61;
							double num62;
							if (shapeDrivenAccessor != null)
							{
								xYZ11 = XYZ.Zero;
								boundingBoxXYZ = ((Element)rebar).get_BoundingBox((View)null);
								if (boundingBoxXYZ != null)
								{
									xYZ11 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
								}
								RebarShape rebarShape = rebarSetModel_0.SelectedShape ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarShape)).Cast<RebarShape>().FirstOrDefault((RebarShape rebarShape2) => rebarShape2.Name.Contains("M_T1") || rebarShape2.Name.Contains("T1"));
								if (rebarShape != null)
								{
									try
									{
										shapeDrivenAccessor.SetRebarShapeId(rebarShape.Id);
									}
									catch
									{
									}
								}
								num59 = num52 * num;
								num60 = num53 * num;
								parameter = rebar.LookupParameter("A");
								parameter2 = rebar.LookupParameter("B");
								parameter3 = rebar.LookupParameter("C");
								parameter4 = rebar.LookupParameter("D");
								Parameter parameter5 = rebar.LookupParameter("E");
								if (parameter5 == null)
								{
									if (parameter == null || parameter2 == null)
									{
										num61 = 0;
									}
									else
									{
										num61 = ((Math.Abs(parameter.AsDouble() - num60) < Math.Abs(parameter.AsDouble() - num59)) ? 1 : 0);
										if (num61 != 0)
										{
											num62 = num60;
											goto IL_0f13;
										}
									}
									num62 = num59;
									goto IL_0f13;
								}
								if (parameter2 != null && !parameter2.IsReadOnly)
								{
									parameter2.Set(num60);
								}
								if (parameter4 != null && !parameter4.IsReadOnly)
								{
									parameter4.Set(num60);
								}
								if (parameter3 != null && !parameter3.IsReadOnly)
								{
									parameter3.Set(num59);
								}
								if (!parameter5.IsReadOnly)
								{
									parameter5.Set(num59);
								}
								goto IL_0f3a;
							}
							goto end_IL_0e68;
							IL_0f3a:
							document_1.Regenerate();
							BoundingBoxXYZ boundingBoxXYZ2 = ((Element)rebar).get_BoundingBox((View)null);
							if (boundingBoxXYZ != null && boundingBoxXYZ2 != null)
							{
								XYZ xYZ12 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) * 0.5;
								XYZ xYZ13 = xYZ11 - xYZ12;
								if (!xYZ13.IsZeroLength())
								{
									ElementTransformUtils.MoveElement(document_1, rebar.Id, xYZ13);
								}
							}
							goto end_IL_0e68;
							IL_0f13:
							double value = num62;
							double value2 = ((num61 == 0) ? num60 : num59);
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(value);
							}
							if (parameter2 != null && !parameter2.IsReadOnly)
							{
								parameter2.Set(value2);
							}
							if (parameter3 != null && !parameter3.IsReadOnly)
							{
								parameter3.Set(value);
							}
							if (parameter4 != null && !parameter4.IsReadOnly)
							{
								parameter4.Set(value2);
							}
							goto IL_0f3a;
							end_IL_0e68:;
						}
						catch
						{
						}
					}
					if (rebar == null)
					{
						continue;
					}
					if (rebarHookType != null)
					{
						Parameter parameter6 = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_ELEM_HOOK_START_TYPE);
						if (parameter6 != null && !parameter6.IsReadOnly && parameter6.AsElementId() == ElementId.InvalidElementId)
						{
							parameter6.Set(rebarHookType.Id);
						}
					}
					if (rebarHookType2 != null)
					{
						Parameter parameter7 = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_ELEM_HOOK_END_TYPE);
						if (parameter7 != null && !parameter7.IsReadOnly && parameter7.AsElementId() == ElementId.InvalidElementId)
						{
							parameter7.Set(rebarHookType2.Id);
						}
					}
					RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar.GetShapeDrivenAccessor();
					double arrayLength = num44 * num;
					double num63 = item16 * num;
					if (!(num63 >= 0.001))
					{
						num63 = 0.5;
					}
					XYZ normal = shapeDrivenAccessor2.Normal;
					bool barsOnNormalSide = true;
					if (!normal.IsZeroLength())
					{
						barsOnNormalSide = xYZ.DotProduct(normal) >= 0.0;
					}
					shapeDrivenAccessor2.SetLayoutAsMaximumSpacing(num63, arrayLength, barsOnNormalSide, item17, item18);
					try
					{
						rebar.IncludeFirstBar = item17;
					}
					catch
					{
					}
					try
					{
						rebar.IncludeLastBar = item18;
					}
					catch
					{
					}
					wMLsmvy57hB.yvAUlyP0d2L(rebar, beamElement, rebarSetModel_0, item19);
					wMLsmvy57hB.w9TUMCwg9Vv(rebar);
				}
				catch (Exception)
				{
				}
			}
		}
	}

	public void IWJsmJRCLrT(Document document_1, RebarSetModel rebarSetModel_0, List<BeamSpanModelV2> list_0)
	{
		if (!wMLsmvy57hB.EnableHangerStirrups || wMLsmvy57hB.Model.SecondaryBeams == null || wMLsmvy57hB.Model.SecondaryBeams.Count == 0)
		{
			return;
		}
		double num = 0.0032808398950131233;
		string s = rebarSetModel_0.Diameter.Replace("D", "").Replace("T", "").Replace("F", "");
		double result = 8.0;
		double.TryParse(s, out result);
		double aJB3NdLB3td = result / 304.8;
		RebarBarType rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - aJB3NdLB3td) < 0.0001) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
		if (rebarBarType == null)
		{
			return;
		}
		foreach (SecondaryBeamInfo secondaryBeam in wMLsmvy57hB.Model.SecondaryBeams)
		{
			double num2 = secondaryBeam.CenterParam * 304.8;
			double num3 = 0.0;
			BeamSpanModelV2 beamSpanModelV22 = null;
			int num4 = -1;
			double num5 = 0.0;
			for (int num6 = 0; num6 < list_0.Count; num6++)
			{
				double num7 = num3 + list_0[num6].Length;
				if (num2 < num3 || !(num2 <= num7))
				{
					num3 = num7;
					continue;
				}
				beamSpanModelV22 = list_0[num6];
				num4 = num6;
				num5 = num2 - num3;
				break;
			}
			if (beamSpanModelV22 == null)
			{
				continue;
			}
			if (num4 == list_0.Count - 1 && beamSpanModelV22.RightSupportHeight > 0.0)
			{
				double num8 = secondaryBeam.Width;
				if (!(num8 > 0.0))
				{
					num8 = 200.0;
				}
				if (beamSpanModelV22.Length - num5 <= num8 * 0.6)
				{
					continue;
				}
			}
			Element beamElement = beamSpanModelV22.BeamElement;
			if (beamElement == null)
			{
				continue;
			}
			XYZ startPoint = beamSpanModelV22.StartPoint;
			XYZ xYZ = (beamSpanModelV22.EndPoint - startPoint).Normalize();
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			XYZ basisZ = XYZ.BasisZ;
			XYZ xYZ2 = xYZ.CrossProduct(basisZ);
			if (xYZ2.IsZeroLength())
			{
				basisZ = XYZ.BasisX;
				xYZ2 = xYZ.CrossProduct(basisZ);
			}
			XYZ xYZ3 = xYZ2.Normalize();
			XYZ xyz_ = xYZ.CrossProduct(xYZ3).Normalize();
			double num9 = beamSpanModelV22.Width;
			double num10 = beamSpanModelV22.Height;
			if (!(num9 > 0.0))
			{
				num9 = 200.0;
			}
			if (!(num10 > 0.0))
			{
				num10 = 400.0;
			}
			double concreteCover = wMLsmvy57hB.ConcreteCover;
			double concreteCover2 = wMLsmvy57hB.ConcreteCover;
			double concreteCover3 = wMLsmvy57hB.ConcreteCover;
			double double_ = num9 - 2.0 * concreteCover3;
			double double_2 = num10 - concreteCover - concreteCover2;
			double num11 = wMLsmvy57hB.tyeUlQjguT5(beamElement, startPoint + xYZ * 0.1, bool_20: true);
			double num12 = wMLsmvy57hB.tyeUlQjguT5(beamElement, startPoint + xYZ * 0.1, bool_20: false);
			double z = (num11 + num12) / 2.0;
			double num13 = 0.0;
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = beamElement.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ4 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					IntersectionResult intersectionResult = Line.CreateUnbound(startPoint, xYZ).Project(xYZ4);
					if (intersectionResult != null)
					{
						num13 = (xYZ4 - intersectionResult.XYZPoint).DotProduct(xYZ3);
					}
				}
			}
			catch
			{
			}
			XYZ xYZ5 = new XYZ(startPoint.X, startPoint.Y, z) + xYZ3 * num13;
			double num14 = num5;
			double num15 = secondaryBeam.Width / 2.0;
			double double_3 = wMLsmvy57hB.HangerStirrupSpacing * num;
			RebarHookType rebarHookType_ = rebarSetModel_0.SelectedHookStart ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
			double num16 = num14 - num15 - wMLsmvy57hB.StirrupOffset;
			if (!(num16 <= 0.0))
			{
				XYZ xyz_2 = xYZ5 + xYZ * (num16 * num);
				wMLsmvy57hB.Ye3Ul0tniLG(document_1, beamElement, rebarBarType, rebarSetModel_0, xyz_2, xYZ, xYZ3, xyz_, double_, double_2, num9, num, rebarHookType_, wMLsmvy57hB.HangerStirrupCount, double_3, bool_20: false);
			}
			double num17 = num14 + num15 + wMLsmvy57hB.StirrupOffset;
			if (num17 < beamSpanModelV22.Length)
			{
				XYZ xyz_3 = xYZ5 + xYZ * (num17 * num);
				wMLsmvy57hB.Ye3Ul0tniLG(document_1, beamElement, rebarBarType, rebarSetModel_0, xyz_3, xYZ, xYZ3, xyz_, double_, double_2, num9, num, rebarHookType_, wMLsmvy57hB.HangerStirrupCount, double_3, bool_20: true);
			}
		}
	}

	public void l3ksmDRwLGD(Document document_1, List<BeamSpanModelV2> list_0)
	{
		if (!wMLsmvy57hB.EnableDiagonalBars || wMLsmvy57hB.Model.SecondaryBeams == null || wMLsmvy57hB.Model.SecondaryBeams.Count == 0)
		{
			return;
		}
		double num = 0.0032808398950131233;
		foreach (SecondaryBeamInfo secondaryBeam in wMLsmvy57hB.Model.SecondaryBeams)
		{
			double num2 = secondaryBeam.CenterParam * 304.8;
			double num3 = 0.0;
			BeamSpanModelV2 beamSpanModelV22 = null;
			double num4 = 0.0;
			for (int i = 0; i < list_0.Count; i++)
			{
				double num5 = num3 + list_0[i].Length;
				if (num2 < num3 || !(num2 <= num5))
				{
					num3 = num5;
					continue;
				}
				beamSpanModelV22 = list_0[i];
				num4 = num2 - num3;
				break;
			}
			if (beamSpanModelV22 == null)
			{
				continue;
			}
			Element beamElement = beamSpanModelV22.BeamElement;
			if (beamElement == null)
			{
				continue;
			}
			double num6 = beamSpanModelV22.Height;
			if (!(num6 > 0.0))
			{
				num6 = 500.0;
			}
			double num8;
			if (num6 < 800.0)
			{
				if (num6 > 600.0)
				{
					double num7 = (num6 - 600.0) / 200.0;
					num8 = 18.0 + num7 * 4.0;
					num8 = ((!(((num8 < 20.0) ? "D18" : "D22") == "D22")) ? 18 : 22);
				}
				else
				{
					num8 = 18.0;
				}
			}
			else
			{
				num8 = 22.0;
			}
			double ccG3NtUq8G0 = num8 / 304.8;
			RebarBarType rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - ccG3NtUq8G0) < 0.0001) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
			if (rebarBarType == null)
			{
				continue;
			}
			XYZ startPoint = beamSpanModelV22.StartPoint;
			XYZ xYZ = (beamSpanModelV22.EndPoint - startPoint).Normalize();
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			XYZ xYZ3;
			if (!(beamElement is FamilyInstance familyInstance))
			{
				XYZ basisZ = XYZ.BasisZ;
				XYZ xYZ2 = xYZ.CrossProduct(basisZ);
				if (xYZ2.IsZeroLength())
				{
					basisZ = XYZ.BasisX;
					xYZ2 = xYZ.CrossProduct(basisZ);
				}
				xYZ3 = xYZ2.Normalize();
			}
			else
			{
				xYZ3 = familyInstance.GetTransform().BasisY.Normalize();
			}
			double num9 = wMLsmvy57hB.tyeUlQjguT5(beamElement, startPoint + xYZ * 0.1, bool_20: true);
			double num10 = wMLsmvy57hB.tyeUlQjguT5(beamElement, startPoint + xYZ * 0.1, bool_20: false);
			double concreteCover = wMLsmvy57hB.ConcreteCover;
			double concreteCover2 = wMLsmvy57hB.ConcreteCover;
			double num11 = num9 - (concreteCover + 8.0 + num8 / 2.0) * num;
			double num12 = num10 + (concreteCover2 + 8.0 + num8 / 2.0) * num;
			double num13 = 0.0;
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = beamElement.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ4 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					IntersectionResult intersectionResult = Line.CreateUnbound(startPoint, xYZ).Project(xYZ4);
					if (intersectionResult != null)
					{
						num13 = (xYZ4 - intersectionResult.XYZPoint).DotProduct(xYZ3);
					}
				}
			}
			catch
			{
			}
			double num14 = wMLsmvy57hB.DiagonalBarBottomMultiplier * num8;
			double a = wMLsmvy57hB.DiagonalBarAngle * Math.PI / 180.0;
			double num15 = Math.Abs(num11 - num12) * 304.8 / Math.Tan(a);
			double num16 = num4;
			double num17 = secondaryBeam.Width / 2.0;
			double num18 = num16 - num17 - num15 - num14;
			double num19 = num16 - num17 - num15;
			double num20 = num16 - num17;
			double num21 = num16 + num17;
			double num22 = num16 + num17 + num15;
			double num23 = num16 + num17 + num15 + num14;
			double num24 = ((beamSpanModelV22.Width <= 0.0) ? 200.0 : beamSpanModelV22.Width);
			double concreteCover3 = wMLsmvy57hB.ConcreteCover;
			double num25 = 8.0;
			double num26 = (0.0 - num24 / 2.0 + concreteCover3 + num25 + num8 / 2.0) * num;
			XYZ xyz_ = new XYZ(startPoint.X, startPoint.Y, num11) + xYZ * (num18 * num) + xYZ3 * (num13 + num26);
			XYZ xYZ5 = new XYZ(startPoint.X, startPoint.Y, num11) + xYZ * (num19 * num) + xYZ3 * (num13 + num26);
			XYZ xYZ6 = new XYZ(startPoint.X, startPoint.Y, num12) + xYZ * (num20 * num) + xYZ3 * (num13 + num26);
			XYZ xYZ7 = new XYZ(startPoint.X, startPoint.Y, num12) + xYZ * (num21 * num) + xYZ3 * (num13 + num26);
			XYZ xYZ8 = new XYZ(startPoint.X, startPoint.Y, num11) + xYZ * (num22 * num) + xYZ3 * (num13 + num26);
			XYZ xyz_2 = new XYZ(startPoint.X, startPoint.Y, num11) + xYZ * (num23 * num) + xYZ3 * (num13 + num26);
			List<Curve> list = new List<Curve>();
			wMLsmvy57hB.h5sUlG7x3IY(list, xyz_, xYZ5);
			wMLsmvy57hB.h5sUlG7x3IY(list, xYZ5, xYZ6);
			wMLsmvy57hB.h5sUlG7x3IY(list, xYZ6, xYZ7);
			wMLsmvy57hB.h5sUlG7x3IY(list, xYZ7, xYZ8);
			wMLsmvy57hB.h5sUlG7x3IY(list, xYZ8, xyz_2);
			if (list.Count < 5)
			{
				continue;
			}
			XYZ norm = xYZ3;
			try
			{
				List<Curve> list2 = wMLsmvy57hB.Vg7UlhCOYKr(list);
				if (list2.Count <= 0)
				{
					continue;
				}
				Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType, null, null, beamElement, norm, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					double num27 = (num24 - 2.0 * concreteCover3 - 2.0 * num25 - num8) * num;
					if (!(num27 <= 0.01))
					{
						rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(2, num27, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
					wMLsmvy57hB.yvAUlyP0d2L(rebar, beamElement);
					wMLsmvy57hB.w9TUMCwg9Vv(rebar);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	public void IdfsmbRpHAa(Document document_1, BeamStructuralStirrupModel beamStructuralStirrupModel_0, List<BeamSpanModelV2> list_0)
	{
		if (wMLsmvy57hB?.Model?.RebarSets != null)
		{
			RebarSetModel rebarSetModel = wMLsmvy57hB.Model.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
			RebarSetModel rebarSetModel2 = wMLsmvy57hB.Model.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == beamStructuralStirrupModel_0.SpanIndex) ?? rebarSetModel;
			if (rebarSetModel2 != null)
			{
				beamStructuralStirrupModel_0.Diameter = rebarSetModel2.Diameter;
			}
		}
		bool num = beamStructuralStirrupModel_0.DefinedPairs != null && beamStructuralStirrupModel_0.DefinedPairs.Count > 0;
		bool flag = (beamStructuralStirrupModel_0.VerticalIndicesList != null && beamStructuralStirrupModel_0.VerticalIndicesList.Count > 0) || (beamStructuralStirrupModel_0.VerticalClosedRanges != null && beamStructuralStirrupModel_0.VerticalClosedRanges.Count > 0);
		bool flag2 = beamStructuralStirrupModel_0.HorizontalIndicesList != null && beamStructuralStirrupModel_0.HorizontalIndicesList.Count > 0;
		if (!num && !flag && !flag2)
		{
			return;
		}
		int nVA3ceUTFjh = beamStructuralStirrupModel_0.SpanIndex;
		if (nVA3ceUTFjh < 0 || nVA3ceUTFjh >= list_0.Count)
		{
			return;
		}
		BeamSpanModelV2 beamSpanModelV22 = list_0[nVA3ceUTFjh];
		Element beamElement = beamSpanModelV22.BeamElement;
		if (beamElement == null)
		{
			return;
		}
		string s = (beamStructuralStirrupModel_0.Diameter ?? "D6").Replace("D", "").Replace("T", "").Replace("F", "");
		double result = 6.0;
		double.TryParse(s, out result);
		double Brg3ci7IUDk = result / 304.8;
		RebarBarType rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - Brg3ci7IUDk) < 0.0001) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
		if (rebarBarType == null)
		{
			return;
		}
		double num2 = 0.0032808398950131233;
		XYZ startPoint = beamSpanModelV22.StartPoint;
		XYZ xYZ = (beamSpanModelV22.EndPoint - startPoint).Normalize();
		if (xYZ.IsZeroLength())
		{
			xYZ = new XYZ(1.0, 0.0, 0.0);
		}
		XYZ xYZ3;
		XYZ xYZ4;
		if (!(beamElement is FamilyInstance familyInstance))
		{
			XYZ basisZ = XYZ.BasisZ;
			XYZ xYZ2 = xYZ.CrossProduct(basisZ);
			if (xYZ2.IsZeroLength())
			{
				basisZ = XYZ.BasisX;
				xYZ2 = xYZ.CrossProduct(basisZ);
			}
			xYZ3 = xYZ2.Normalize();
			xYZ4 = xYZ.CrossProduct(xYZ3).Normalize();
		}
		else
		{
			Transform transform = familyInstance.GetTransform();
			XYZ xYZ5 = transform.BasisY.Normalize();
			XYZ xYZ6 = transform.BasisZ.Normalize();
			if (Math.Abs(xYZ6.Z) < Math.Abs(xYZ5.Z))
			{
				xYZ3 = xYZ6;
				xYZ4 = xYZ5;
			}
			else
			{
				xYZ3 = xYZ5;
				xYZ4 = xYZ6;
			}
		}
		RebarApiCompat.YcaeVjCEqiq($"[V2] CreateStructuralStirrupsForSpan: dir={xYZ}, xVec={xYZ3}, yVec={xYZ4}");
		double num3 = beamSpanModelV22.Width;
		double num4 = beamSpanModelV22.Height;
		if (!(num3 > 0.0))
		{
			num3 = 200.0;
		}
		if (!(num4 > 0.0))
		{
			num4 = 400.0;
		}
		double concreteCover = wMLsmvy57hB.ConcreteCover;
		double concreteCover2 = wMLsmvy57hB.ConcreteCover;
		double num5 = (wMLsmvy57hB.ConcreteCover + wMLsmvy57hB.StirrupDiameter) * num2;
		double result2 = 16.0;
		IEnumerable<RebarSetModel> source = wMLsmvy57hB.Model.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.TopMain || x.Type == BeamRebarType.BottomMain);
		if (!source.Any())
		{
			goto IL_038b;
		}
		string? text = source.Max((RebarSetModel x) => x.Diameter);
		object obj;
		if (text != null)
		{
			obj = text.Replace("D", "").Replace("T", "").Replace("F", "");
			if (obj != null)
			{
				goto IL_1c9e;
			}
		}
		else
		{
			obj = null;
		}
		obj = "16";
		goto IL_1c9e;
		IL_038b:
		double num6 = (num3 - 2.0 * concreteCover2 - 2.0 * wMLsmvy57hB.StirrupDiameter - result2) * num2;
		double num7 = (num4 - 2.0 * concreteCover - 2.0 * wMLsmvy57hB.StirrupDiameter - result2) * num2;
		double num8 = wMLsmvy57hB.tyeUlQjguT5(beamElement, startPoint + xYZ * 0.1, bool_20: true);
		double num9 = wMLsmvy57hB.tyeUlQjguT5(beamElement, startPoint + xYZ * 0.1, bool_20: false);
		double z = (num8 + num9) / 2.0;
		double num10 = 0.0;
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = beamElement.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ7 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				IntersectionResult intersectionResult = Line.CreateUnbound(startPoint, xYZ).Project(xYZ7);
				if (intersectionResult != null)
				{
					num10 = (xYZ7 - intersectionResult.XYZPoint).DotProduct(xYZ3);
				}
			}
		}
		catch
		{
		}
		XYZ xYZ8 = new XYZ(startPoint.X, startPoint.Y, z) + xYZ3 * num10;
		double num11 = beamSpanModelV22.LeftSupportWidth / 2.0;
		double num12 = beamSpanModelV22.Length - beamSpanModelV22.LeftSupportWidth / 2.0 - beamSpanModelV22.RightSupportWidth / 2.0;
		double num13 = num11 + num12;
		double num14 = num12 / wMLsmvy57hB.SupportZoneDivisor;
		double num15 = num12 / wMLsmvy57hB.SupportZoneDivisor;
		if (!(num14 >= 50.0))
		{
			num14 = 50.0;
		}
		if (!(num15 >= 50.0))
		{
			num15 = 50.0;
		}
		double num16 = num11 + num14;
		double num17 = num13 - num15;
		List<Tuple<double, double, double>> list = new List<Tuple<double, double, double>>
		{
			new Tuple<double, double, double>(num11 + wMLsmvy57hB.StirrupOffset, num16, beamStructuralStirrupModel_0.SpacingSupport)
		};
		double num18 = num16 + beamStructuralStirrupModel_0.SpacingCenter;
		double num19 = num17 - beamStructuralStirrupModel_0.SpacingCenter;
		if (!(num19 < num18))
		{
			list.Add(new Tuple<double, double, double>(num18, num19, beamStructuralStirrupModel_0.SpacingCenter));
		}
		list.Add(new Tuple<double, double, double>(num17, num13 - wMLsmvy57hB.StirrupOffset, beamStructuralStirrupModel_0.SpacingSupport));
		RebarHookType rebarHookType = beamStructuralStirrupModel_0.SelectedHook;
		if (rebarHookType == null)
		{
			rebarHookType = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault();
		}
		int num20 = 2;
		int num21 = 2;
		double result3 = 16.0;
		double result4 = 16.0;
		RebarSetModel rebarSetModel3 = wMLsmvy57hB.Model.RebarSets.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.TopMain && r.LayerIndex == 1);
		if (rebarSetModel3 == null || rebarSetModel3.Quantity <= 1)
		{
			goto IL_063a;
		}
		num20 = rebarSetModel3.Quantity;
		string diameter = rebarSetModel3.Diameter;
		object obj3;
		if (diameter != null)
		{
			obj3 = diameter.Replace("D", "").Replace("T", "").Replace("Φ", "");
			if (obj3 != null)
			{
				goto IL_1e2e;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "16";
		goto IL_1e2e;
		IL_1e2e:
		double.TryParse((string?)obj3, out result3);
		goto IL_063a;
		IL_0663:
		bool flag3 = true;
		if (num21 <= num20)
		{
			if (num20 == num21)
			{
				flag3 = result3 >= result4;
			}
		}
		else
		{
			flag3 = false;
		}
		List<Tuple<bool, int, int>> list2 = new List<Tuple<bool, int, int>>();
		if (beamStructuralStirrupModel_0.VerticalIndicesList != null)
		{
			foreach (int verticalIndices in beamStructuralStirrupModel_0.VerticalIndicesList)
			{
				list2.Add(new Tuple<bool, int, int>(item1: false, verticalIndices, verticalIndices));
			}
		}
		if (beamStructuralStirrupModel_0.VerticalClosedRanges != null)
		{
			foreach (Tuple<int, int> verticalClosedRange in beamStructuralStirrupModel_0.VerticalClosedRanges)
			{
				list2.Add(new Tuple<bool, int, int>(item1: false, verticalClosedRange.Item1, verticalClosedRange.Item2));
			}
		}
		if (beamStructuralStirrupModel_0.HorizontalIndicesList != null)
		{
			foreach (int horizontalIndices in beamStructuralStirrupModel_0.HorizontalIndicesList)
			{
				list2.Add(new Tuple<bool, int, int>(item1: true, horizontalIndices, horizontalIndices));
			}
		}
		for (int num22 = 0; num22 < list2.Count; num22++)
		{
			Tuple<bool, int, int> tuple = list2[num22];
			bool item = tuple.Item1;
			int item2 = tuple.Item2;
			int item3 = tuple.Item3;
			XYZ xYZ9 = null;
			XYZ xYZ10 = null;
			double num23 = 0.0;
			if (item)
			{
				HashSet<double> CXr3cTlgKdR = new HashSet<double>();
				Dictionary<double, List<RebarSetModel>> diY3c3qJZAC = new Dictionary<double, List<RebarSetModel>>();
				Action<double, RebarSetModel> action = (double yVal, RebarSetModel rb) =>
				{
					double num71 = Math.Round(yVal, 4);
					CXr3cTlgKdR.Add(num71);
					if (!diY3c3qJZAC.ContainsKey(num71))
					{
						diY3c3qJZAC[num71] = new List<RebarSetModel>();
					}
					diY3c3qJZAC[num71].Add(rb);
				};
				foreach (RebarSetModel item8 in wMLsmvy57hB.Model.RebarSets.Where((RebarSetModel x) =>
				{
					if (x.Type == BeamRebarType.TopMain)
					{
						if (x.StartSupportIndex > nVA3ceUTFjh)
						{
							return false;
						}
						return x.EndSupportIndex > nVA3ceUTFjh;
					}
					if (x.Type != BeamRebarType.TopAdd)
					{
						return false;
					}
					return x.StartSupportIndex == nVA3ceUTFjh || x.StartSupportIndex == nVA3ceUTFjh + 1;
				}))
				{
					double arg = num7 / 2.0 - (double)((item8.LayerIndex > 0) ? (item8.LayerIndex - 1) : 0) * (wMLsmvy57hB.LayerSpacing / 304.8);
					action(arg, item8);
				}
				foreach (RebarSetModel item9 in wMLsmvy57hB.Model.RebarSets.Where((RebarSetModel x) =>
				{
					if (x.Type == BeamRebarType.BottomMain)
					{
						if (x.StartSupportIndex > nVA3ceUTFjh)
						{
							return false;
						}
						return x.EndSupportIndex > nVA3ceUTFjh;
					}
					if (x.Type != BeamRebarType.BottomAdd)
					{
						return false;
					}
					return x.StartSupportIndex <= nVA3ceUTFjh && Math.Max(x.StartSupportIndex, x.EndSupportIndex - 1) >= nVA3ceUTFjh;
				}))
				{
					double arg2 = 0.0 - num7 / 2.0 + (double)((item9.LayerIndex > 0) ? (item9.LayerIndex - 1) : 0) * (wMLsmvy57hB.LayerSpacing / 304.8);
					action(arg2, item9);
				}
				List<RebarSetModel> list3 = wMLsmvy57hB.Model.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar && x.StartSupportIndex <= nVA3ceUTFjh && x.EndSupportIndex > nVA3ceUTFjh).ToList();
				if (CXr3cTlgKdR.Count == 0 && list3.Any() && wMLsmvy57hB.SideBarLayers > 0)
				{
					double num24 = num7 / (double)(wMLsmvy57hB.SideBarLayers + 1);
					double num25 = num7 / 2.0;
					foreach (RebarSetModel item10 in list3)
					{
						int num26 = ((item10.LayerIndex <= 0) ? 1 : item10.LayerIndex);
						double arg3 = num25 - num24 * (double)num26;
						action(arg3, item10);
					}
				}
				if (CXr3cTlgKdR.Count == 0)
				{
					CXr3cTlgKdR.Add(0.0);
				}
				List<double> list4 = CXr3cTlgKdR.OrderByDescending((double y) => y).ToList();
				int index = Math.Min(item2, list4.Count - 1);
				double num27 = list4[index];
				xYZ9 = new XYZ((0.0 - num6) / 2.0 + num5, num27, 0.0);
				xYZ10 = new XYZ(num6 / 2.0 - num5, num27, 0.0);
				List<Tuple<double, double>> list5 = new List<Tuple<double, double>>();
				double leftSupportWidth = beamSpanModelV22.LeftSupportWidth;
				double rightSupportWidth = beamSpanModelV22.RightSupportWidth;
				double num28 = leftSupportWidth / 2.0;
				double num29 = beamSpanModelV22.Length - rightSupportWidth / 2.0;
				if (diY3c3qJZAC.ContainsKey(Math.Round(num27, 4)))
				{
					List<RebarSetModel> list6 = diY3c3qJZAC[Math.Round(num27, 4)];
					if (!list6.Any((RebarSetModel b) => (b.Type == BeamRebarType.TopMain && b.StartSupportIndex <= nVA3ceUTFjh && b.EndSupportIndex > nVA3ceUTFjh) || (b.Type == BeamRebarType.BottomMain && b.StartSupportIndex <= nVA3ceUTFjh && b.EndSupportIndex > nVA3ceUTFjh) || (b.Type == BeamRebarType.SideBar && b.StartSupportIndex <= nVA3ceUTFjh && b.EndSupportIndex > nVA3ceUTFjh && wMLsmvy57hB.SideBarContinuous)))
					{
						foreach (RebarSetModel item11 in list6)
						{
							if (item11.Type != BeamRebarType.TopAdd)
							{
								if (item11.Type != BeamRebarType.BottomAdd)
								{
									if (item11.Type == BeamRebarType.SideBar && item11.StartSupportIndex == nVA3ceUTFjh && item11.EndSupportIndex == nVA3ceUTFjh + 1)
									{
										double num30 = num28 + item11.AnchorLeft;
										double num31 = num29 - item11.AnchorRight;
										if (!(num30 >= num28))
										{
											num30 = num28;
										}
										if (!(num31 <= num29))
										{
											num31 = num29;
										}
										if (num31 > num30)
										{
											list5.Add(new Tuple<double, double>(num30, num31));
										}
									}
								}
								else if (nVA3ceUTFjh >= item11.StartSupportIndex && nVA3ceUTFjh < item11.EndSupportIndex)
								{
									BeamSpanModelV2 beamSpanModelV23 = wMLsmvy57hB.Model.Spans[item11.StartSupportIndex];
									BeamSpanModelV2 beamSpanModelV24 = wMLsmvy57hB.Model.Spans[item11.EndSupportIndex - 1];
									XYZ startPoint2 = beamSpanModelV23.StartPoint;
									XYZ endPoint = beamSpanModelV24.EndPoint;
									double num32 = beamSpanModelV23.LeftSupportWidth / 304.8;
									double num33 = beamSpanModelV24.RightSupportWidth / 304.8;
									XYZ xYZ11 = (endPoint - startPoint2).Normalize();
									XYZ xYZ12 = startPoint2 + xYZ11 * (num32 / 2.0);
									XYZ xYZ13 = endPoint - xYZ11 * (num33 / 2.0);
									XYZ xYZ14 = (xYZ12 + xYZ13) / 2.0;
									XYZ xYZ15 = xYZ14 - xYZ11 * (item11.AnchorLeft / 304.8);
									XYZ xYZ16 = xYZ14 + xYZ11 * (item11.AnchorRight / 304.8);
									XYZ source2 = (beamSpanModelV22.EndPoint - beamSpanModelV22.StartPoint).Normalize();
									double val = (xYZ15 - beamSpanModelV22.StartPoint).DotProduct(source2) * 304.8;
									double val2 = (xYZ16 - beamSpanModelV22.StartPoint).DotProduct(source2) * 304.8;
									double num34 = Math.Min(val, val2);
									double num35 = Math.Max(val, val2);
									if (!(num34 >= num28))
									{
										num34 = num28;
									}
									if (!(num35 <= num29))
									{
										num35 = num29;
									}
									if (num35 > num34)
									{
										list5.Add(new Tuple<double, double>(num34, num35));
									}
								}
								continue;
							}
							if (item11.StartSupportIndex == nVA3ceUTFjh)
							{
								double num36 = num28;
								double num37 = num28 + item11.AnchorRight;
								if (!(num37 <= num29))
								{
									num37 = num29;
								}
								if (num37 > num36)
								{
									list5.Add(new Tuple<double, double>(num36, num37));
								}
							}
							if (item11.StartSupportIndex == nVA3ceUTFjh + 1)
							{
								double num38 = num29;
								double num39 = num29 - item11.AnchorLeft;
								if (!(num39 >= num28))
								{
									num39 = num28;
								}
								if (num38 > num39)
								{
									list5.Add(new Tuple<double, double>(num39, num38));
								}
							}
						}
						if (list5.Count > 1)
						{
							list5 = list5.OrderBy((Tuple<double, double> tuple2) => tuple2.Item1).ToList();
							List<Tuple<double, double>> list7 = new List<Tuple<double, double>>();
							double item4 = list5[0].Item1;
							double num40 = list5[0].Item2;
							for (int num41 = 1; num41 < list5.Count; num41++)
							{
								if (list5[num41].Item1 > num40)
								{
									list7.Add(new Tuple<double, double>(item4, num40));
									item4 = list5[num41].Item1;
									num40 = list5[num41].Item2;
								}
								else
								{
									num40 = Math.Max(num40, list5[num41].Item2);
								}
							}
							list7.Add(new Tuple<double, double>(item4, num40));
							list5 = list7;
						}
					}
					else
					{
						list5.Add(new Tuple<double, double>(num28, num29));
					}
				}
				if (list5.Count == 0)
				{
					list5.Add(new Tuple<double, double>(num28, num29));
				}
				list = list5.Select((Tuple<double, double> h) => new Tuple<double, double, double>(h.Item1, h.Item2, beamStructuralStirrupModel_0.HSpacing)).ToList();
			}
			else
			{
				int num42 = ((!flag3) ? num21 : num20);
				int num43 = Math.Min(item2, Math.Max(0, num42 - 1));
				double num44 = ((num42 > 1) ? ((double)num43 / (double)(num42 - 1)) : 0.5);
				int num45 = Math.Min(item3, Math.Max(0, num42 - 1));
				double num46 = ((num42 > 1) ? ((double)num45 / (double)(num42 - 1)) : 0.5);
				double double_ = (num44 + num46) / 2.0;
				num23 = Math.Abs(num46 - num44) * num6;
				xYZ9 = wMLsmvy57hB.RXGUlfoKffA(double_, bool_20: true, 1, num6, num7, num5);
				xYZ10 = wMLsmvy57hB.RXGUlfoKffA(double_, bool_20: false, 1, num6, num7, num5);
			}
			foreach (Tuple<double, double, double> item12 in list)
			{
				double item5 = item12.Item1;
				double item6 = item12.Item2;
				double item7 = item12.Item3;
				double num47 = item6 - item5;
				if (num47 < 10.0)
				{
					continue;
				}
				XYZ xYZ17 = xYZ8 + xYZ * (item5 * num2);
				double num48 = (num4 - 2.0 * wMLsmvy57hB.ConcreteCover) * num2;
				double num49 = 0.0;
				XYZ xYZ18;
				XYZ xYZ19;
				XYZ xYZ22;
				if (!item)
				{
					string s2 = (beamStructuralStirrupModel_0.Diameter ?? "D6").Replace("D", "").Replace("T", "").Replace("Φ", "");
					double result5 = 6.0;
					double.TryParse(s2, out result5);
					double num50 = (result2 / 2.0 + result5 / 2.0) / 304.8;
					num49 = (xYZ9.X + xYZ10.X) / 2.0;
					double num51 = num48 / 2.0;
					double num52 = 0.0;
					xYZ18 = xYZ17 + xYZ3 * num49 + xYZ4 * (num51 - num52);
					xYZ19 = xYZ17 + xYZ3 * num49 - xYZ4 * (num51 - num52);
					XYZ xYZ20 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0).Normalize();
					if (!(Math.Abs(xYZ.X) > Math.Abs(xYZ.Y)))
					{
						if (!(xYZ20.X >= 0.0))
						{
							xYZ20 = -xYZ20;
						}
					}
					else if (xYZ20.Y < 0.0)
					{
						xYZ20 = -xYZ20;
					}
					XYZ xYZ21 = xYZ20 * num50;
					xYZ18 += xYZ21;
					xYZ19 += xYZ21;
					xYZ22 = xYZ;
				}
				else
				{
					string s3 = (beamStructuralStirrupModel_0.HDiameter ?? "D6").Replace("D", "").Replace("T", "").Replace("Φ", "");
					double result6 = 6.0;
					double.TryParse(s3, out result6);
					double num50 = (result2 / 2.0 + result6 / 2.0) / 304.8;
					double num53 = (xYZ9.Y + xYZ10.Y) / 2.0;
					double num54 = (num3 - 2.0 * wMLsmvy57hB.ConcreteCover) * num2 / 2.0;
					double num55 = 0.0;
					xYZ18 = xYZ17 + xYZ3 * (0.0 - num54 + num55) + xYZ4 * num53;
					xYZ19 = xYZ17 + xYZ3 * (num54 - num55) + xYZ4 * num53;
					XYZ xYZ23 = xYZ4 * ((num53 <= 0.0) ? num50 : (0.0 - num50));
					xYZ18 += xYZ23;
					xYZ19 += xYZ23;
					xYZ22 = xYZ;
				}
				if (!beamStructuralStirrupModel_0.UseClosedStirrup || item)
				{
					XYZ xYZ25;
					if (!item)
					{
						XYZ xYZ24 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0).Normalize();
						if (!(Math.Abs(xYZ.X) > Math.Abs(xYZ.Y)))
						{
							if (!(xYZ24.X >= 0.0))
							{
								xYZ24 = -xYZ24;
							}
						}
						else if (xYZ24.Y < 0.0)
						{
							xYZ24 = -xYZ24;
						}
						xYZ25 = (-xYZ24).Normalize();
					}
					else
					{
						xYZ25 = (((xYZ9.Y + xYZ10.Y) / 2.0 <= 0.0) ? (-xYZ4) : xYZ4).Normalize();
					}
					XYZ xYZ26 = (xYZ19 - xYZ18).Normalize().CrossProduct(xYZ22);
					if (!xYZ26.IsZeroLength())
					{
						xYZ26 = xYZ26.Normalize();
					}
					double num56 = xYZ26.DotProduct(xYZ25);
					bool flag4;
					XYZ xyz_ = ((!(flag4 = num56 < 0.0)) ? xYZ18 : xYZ19);
					XYZ xyz_2 = ((!flag4) ? xYZ19 : xYZ18);
					try
					{
						string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
						if (!Directory.Exists(text2))
						{
							Directory.CreateDirectory(text2);
						}
						string path = Path.Combine(text2, "CLink_HookDebug.log");
						string contents = $"{DateTime.Now:HH:mm:ss} [MainV2] isH={item} dir=({xYZ.X:F3},{xYZ.Y:F3},{xYZ.Z:F3}) dot={num56:F4} needSwap={flag4}\n";
						File.AppendAllText(path, contents, Encoding.UTF8);
					}
					catch
					{
					}
					List<Curve> list8 = new List<Curve>();
					wMLsmvy57hB.h5sUlG7x3IY(list8, xyz_, xyz_2);
					RebarBarType rebarBarType2 = rebarBarType;
					RebarHookType rebarHookType2 = rebarHookType;
					double num57 = item7;
					double num58 = num47;
					if (item)
					{
						string s4 = (beamStructuralStirrupModel_0.HDiameter ?? "D6").Replace("D", "").Replace("T", "").Replace("Φ", "");
						double result7 = 6.0;
						double.TryParse(s4, out result7);
						double gSD3cPaV9ge = result7 / 304.8;
						RebarBarType rebarBarType3 = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - gSD3cPaV9ge) < 0.0001);
						if (rebarBarType3 != null)
						{
							rebarBarType2 = rebarBarType3;
						}
						if (beamStructuralStirrupModel_0.HSelectedHook != null)
						{
							rebarHookType2 = beamStructuralStirrupModel_0.HSelectedHook;
						}
						num57 = beamStructuralStirrupModel_0.HSpacing;
						num58 = num47;
					}
					try
					{
						Rebar rebar = null;
						if (rebarHookType2 == null)
						{
							rebarHookType2 = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault();
						}
						RebarShape rebarShape = new FilteredElementCollector(document_1).OfClass(typeof(RebarShape)).Cast<RebarShape>().FirstOrDefault((RebarShape x) => x.Name.Equals("M_01", StringComparison.OrdinalIgnoreCase) || x.Name.Equals("M01", StringComparison.OrdinalIgnoreCase) || x.Name.Contains("M_01"));
						rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, rebarBarType2, rebarHookType2, rebarHookType2, beamElement, xYZ22, list8, HTRebarHookOrientation.Left, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
						if (rebar != null && rebarShape != null)
						{
							try
							{
								rebar.GetShapeDrivenAccessor()?.SetRebarShapeId(rebarShape.Id);
							}
							catch (Exception ex)
							{
								RebarApiCompat.YcaeVjCEqiq("Loi khi set RebarShape M_01: " + ex.Message);
							}
						}
						if (rebar == null)
						{
							try
							{
								File.AppendAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "BeamStirrup_Error.log"), $"{DateTime.Now:HH:mm:ss} CreateFromCurves returned NULL! barType={rebarBarType2?.Name}, hook={rebarHookType2?.Name}\n");
							}
							catch
							{
							}
							continue;
						}
						RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
						if (rebarHookType2 != null)
						{
							try
							{
								if (rebar.GetHookTypeId(0) == ElementId.InvalidElementId)
								{
									rebar.SetHookTypeId(0, rebarHookType2.Id);
								}
								if (rebar.GetHookTypeId(1) == ElementId.InvalidElementId)
								{
									rebar.SetHookTypeId(1, rebarHookType2.Id);
								}
							}
							catch (Exception ex2)
							{
								RebarApiCompat.YcaeVjCEqiq("Loi khi gan moc: " + ex2.Message);
							}
						}
						document_1.Regenerate();
						RebarApiCompat.nY9eVN6TaEe(rebar, xYZ25);
						double arrayLength = num58 * num2;
						double num59 = num57 * num2;
						if (!(num59 >= 0.001))
						{
							num59 = 0.5;
						}
						bool barsOnNormalSide = true;
						XYZ normal = shapeDrivenAccessor.Normal;
						if (!normal.IsZeroLength())
						{
							barsOnNormalSide = xYZ.DotProduct(normal) >= 0.0;
						}
						shapeDrivenAccessor.SetLayoutAsMaximumSpacing(num59, arrayLength, barsOnNormalSide, includeFirstBar: true, includeLastBar: true);
						wMLsmvy57hB.yvAUlyP0d2L(rebar, beamElement, beamStructuralStirrupModel_0);
						wMLsmvy57hB.w9TUMCwg9Vv(rebar);
					}
					catch (Exception ex3)
					{
						try
						{
							File.AppendAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "BeamStirrup_Error.log"), $"{DateTime.Now:HH:mm:ss} CreateStructuralStirrup Error: {ex3.Message}\n{ex3.StackTrace}\n");
						}
						catch
						{
						}
					}
					continue;
				}
				string s5 = (beamStructuralStirrupModel_0.Diameter ?? "D6").Replace("D", "").Replace("T", "").Replace("Φ", "");
				double result8 = 6.0;
				double.TryParse(s5, out result8);
				double num60 = num23 / 2.0 + (result2 / 2.0 + result8 / 2.0) * num2;
				double num61 = Math.Max(25.0 * num2, num60 - result8 / 2.0 * num2);
				double num62 = Math.Max(25.0 * num2, num48 / 2.0 - result8 / 2.0 * num2);
				double num63 = result8 / 2.0 * num2;
				XYZ xYZ27 = xYZ17 + xYZ3 * num49 + xYZ4 * num62;
				XYZ xYZ28 = xYZ17 + xYZ3 * num49 - xYZ4 * num62;
				XYZ xYZ29 = xYZ27 - xYZ3 * num61;
				XYZ xYZ30 = xYZ27 + xYZ3 * num61 + xYZ3 * num63 + xYZ4 * num63;
				XYZ xYZ31 = xYZ28 - xYZ3 * num61;
				XYZ xYZ32 = xYZ28 + xYZ3 * num61;
				List<Curve> list9 = new List<Curve>();
				wMLsmvy57hB.h5sUlG7x3IY(list9, xYZ29, xYZ31);
				wMLsmvy57hB.h5sUlG7x3IY(list9, xYZ31, xYZ32);
				wMLsmvy57hB.h5sUlG7x3IY(list9, xYZ32, xYZ30);
				wMLsmvy57hB.h5sUlG7x3IY(list9, xYZ30, xYZ29);
				RebarBarType barType = rebarBarType;
				double num64 = item7;
				double num65 = num47;
				try
				{
					Rebar rebar2 = null;
					RebarShape rebarShape2 = null;
					RebarSetModel rebarSetModel4 = wMLsmvy57hB.Model.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == beamStructuralStirrupModel_0.SpanIndex) ?? wMLsmvy57hB.Model.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
					if (rebarSetModel4?.SelectedShape != null)
					{
						rebarShape2 = rebarSetModel4.SelectedShape;
					}
					RebarHookType rebarHookType3 = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
					rebar2 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, barType, rebarHookType3, rebarHookType3, beamElement, xYZ, list9, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar2 != null && rebarShape2 != null)
					{
						try
						{
							RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar2.GetShapeDrivenAccessor();
							XYZ xYZ33;
							double num66;
							double num67;
							Parameter parameter;
							Parameter parameter2;
							Parameter parameter3;
							Parameter parameter4;
							int num68;
							double num69;
							if (shapeDrivenAccessor2 != null)
							{
								BoundingBoxXYZ boundingBoxXYZ2 = ((Element)rebar2).get_BoundingBox((View)null);
								xYZ33 = ((boundingBoxXYZ2 == null) ? null : ((boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0));
								shapeDrivenAccessor2.SetRebarShapeId(rebarShape2.Id);
								num66 = num60 * 2.0;
								num67 = num48;
								parameter = rebar2.LookupParameter("A");
								parameter2 = rebar2.LookupParameter("B");
								parameter3 = rebar2.LookupParameter("C");
								parameter4 = rebar2.LookupParameter("D");
								Parameter parameter5 = rebar2.LookupParameter("E");
								if (parameter5 == null)
								{
									if (parameter == null || parameter2 == null)
									{
										num68 = 0;
									}
									else
									{
										num68 = ((Math.Abs(parameter.AsDouble() - num67) < Math.Abs(parameter.AsDouble() - num66)) ? 1 : 0);
										if (num68 != 0)
										{
											num69 = num67;
											goto IL_1728;
										}
									}
									num69 = num66;
									goto IL_1728;
								}
								if (parameter2 != null && !parameter2.IsReadOnly)
								{
									parameter2.Set(num67);
								}
								if (parameter4 != null && !parameter4.IsReadOnly)
								{
									parameter4.Set(num67);
								}
								if (parameter3 != null && !parameter3.IsReadOnly)
								{
									parameter3.Set(num66);
								}
								if (!parameter5.IsReadOnly)
								{
									parameter5.Set(num66);
								}
								goto IL_174f;
							}
							goto end_IL_1668;
							IL_1728:
							double value = num69;
							double value2 = ((num68 == 0) ? num67 : num66);
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(value);
							}
							if (parameter2 != null && !parameter2.IsReadOnly)
							{
								parameter2.Set(value2);
							}
							if (parameter3 != null && !parameter3.IsReadOnly)
							{
								parameter3.Set(value);
							}
							if (parameter4 != null && !parameter4.IsReadOnly)
							{
								parameter4.Set(value2);
							}
							goto IL_174f;
							IL_174f:
							document_1.Regenerate();
							if (xYZ33 != null)
							{
								BoundingBoxXYZ boundingBoxXYZ3 = ((Element)rebar2).get_BoundingBox((View)null);
								if (boundingBoxXYZ3 != null)
								{
									XYZ xYZ34 = (boundingBoxXYZ3.Min + boundingBoxXYZ3.Max) / 2.0;
									XYZ xYZ35 = xYZ33 - xYZ34;
									if (xYZ35.GetLength() > 0.001)
									{
										ElementTransformUtils.MoveElement(document_1, rebar2.Id, xYZ35);
									}
								}
							}
							end_IL_1668:;
						}
						catch (Exception ex4)
						{
							RebarApiCompat.YcaeVjCEqiq("Loi set shape dai kin nhanh (V2): " + ex4.Message);
						}
					}
					if (rebar2 != null)
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor3 = rebar2.GetShapeDrivenAccessor();
						double arrayLength2 = num65 * num2;
						double num70 = num64 * num2;
						if (!(num70 >= 0.001))
						{
							num70 = 0.5;
						}
						bool barsOnNormalSide2 = true;
						XYZ normal2 = shapeDrivenAccessor3.Normal;
						if (!normal2.IsZeroLength())
						{
							barsOnNormalSide2 = xYZ.DotProduct(normal2) >= 0.0;
						}
						shapeDrivenAccessor3.SetLayoutAsMaximumSpacing(num70, arrayLength2, barsOnNormalSide2, includeFirstBar: true, includeLastBar: true);
						wMLsmvy57hB.yvAUlyP0d2L(rebar2, beamElement, beamStructuralStirrupModel_0);
						wMLsmvy57hB.w9TUMCwg9Vv(rebar2);
					}
				}
				catch (Exception ex5)
				{
					RebarApiCompat.YcaeVjCEqiq("Loi tao dai kin nhanh (V2): " + ex5.Message);
				}
			}
		}
		return;
		IL_1eb5:
		object obj7;
		double.TryParse((string?)obj7, out result4);
		goto IL_0663;
		IL_1c9e:
		double.TryParse((string?)obj, out result2);
		goto IL_038b;
		IL_063a:
		RebarSetModel rebarSetModel5 = wMLsmvy57hB.Model.RebarSets.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.BottomMain && r.LayerIndex == 1);
		if (rebarSetModel5 == null || rebarSetModel5.Quantity <= 1)
		{
			goto IL_0663;
		}
		num21 = rebarSetModel5.Quantity;
		string diameter2 = rebarSetModel5.Diameter;
		if (diameter2 != null)
		{
			obj7 = diameter2.Replace("D", "").Replace("T", "").Replace("Φ", "");
			if (obj7 != null)
			{
				goto IL_1eb5;
			}
		}
		else
		{
			obj7 = null;
		}
		obj7 = "16";
		goto IL_1eb5;
	}

	internal static bool fpPI5ewCceT9d2Dvhbjq()
	{
		return PyBVbBwCNyyy8jD0sTKq == null;
	}
}
