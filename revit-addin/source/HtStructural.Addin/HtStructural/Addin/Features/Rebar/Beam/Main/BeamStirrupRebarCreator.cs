using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class BeamStirrupRebarCreator
{
	private readonly BeamDetailingViewModel iEtsLn7uyrA;

	private readonly UIDocument omhsLsQ5uVJ;

	private readonly Document QASsLH1ATis;

	internal static object Hw9wa8wHfAVu5esNQEBm;

	public BeamStirrupRebarCreator(BeamDetailingViewModel beamDetailingViewModel_1)
	{
		iEtsLn7uyrA = beamDetailingViewModel_1;
		if (beamDetailingViewModel_1 != null)
		{
			omhsLsQ5uVJ = beamDetailingViewModel_1.UIDoc;
			QASsLH1ATis = beamDetailingViewModel_1.Doc;
		}
	}

	public void VfLsUYdSaoL(int int_0, int int_1)
	{
		int TnY3LJEq9FR = 0;
		if (iEtsLn7uyrA.SelectedSectionView != null && iEtsLn7uyrA.SelectedSectionView.StartsWith("Span"))
		{
			int.TryParse(iEtsLn7uyrA.SelectedSectionView.Replace("Span", "").Trim(), out var result);
			TnY3LJEq9FR = result - 1;
		}
		if (TnY3LJEq9FR < 0)
		{
			TnY3LJEq9FR = 0;
		}
		if (TnY3LJEq9FR >= iEtsLn7uyrA.Model.Spans.Count)
		{
			TnY3LJEq9FR = 0;
		}
		string spanName = $"Span {TnY3LJEq9FR + 1}";
		BeamStructuralStirrupModel beamStructuralStirrupModel = iEtsLn7uyrA.Model.StructuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel s) => s.SpanIndex == TnY3LJEq9FR);
		if (beamStructuralStirrupModel == null)
		{
			RebarHookType selectedHook = iEtsLn7uyrA.AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? iEtsLn7uyrA.AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? iEtsLn7uyrA.AllHookTypes.FirstOrDefault();
			BeamStructuralStirrupModel beamStructuralStirrupModel2 = new BeamStructuralStirrupModel
			{
				SpanIndex = TnY3LJEq9FR,
				SpanName = spanName,
				Diameter = "D6",
				SpacingSupport = 100.0,
				SpacingCenter = 200.0,
				DistributionType = StirrupDistributionType.Files3Zone,
				SelectedHook = selectedHook
			};
			beamStructuralStirrupModel2.TogglePair(int_0 + 1, int_1 + 1);
			iEtsLn7uyrA.Model.StructuralStirrupList.Add(beamStructuralStirrupModel2);
			iEtsLn7uyrA.SelectedStructuralStirrup = beamStructuralStirrupModel2;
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
					beamStructuralStirrupModel.SelectedHook = iEtsLn7uyrA.AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? iEtsLn7uyrA.AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? iEtsLn7uyrA.AllHookTypes.FirstOrDefault();
				}
			}
			iEtsLn7uyrA.SelectedStructuralStirrup = beamStructuralStirrupModel;
		}
		iEtsLn7uyrA.r3YsAi2oW5c("StructuralStirrupList");
		iEtsLn7uyrA.XmdskoIbQng();
	}

	public void bYOsUd40fEA(Document document_1, RebarSetModel rebarSetModel_0, List<BeamSpanModel> list_0)
	{
		string EHr3LBotVGR = rebarSetModel_0.Diameter;
		string s = EHr3LBotVGR.Replace("D", "").Replace("T", "").Replace("F", "");
		double result = 8.0;
		double.TryParse(s, out result);
		double Tpw3LvSGkB2 = result / 304.8;
		RebarBarType rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - Tpw3LvSGkB2) < 0.0001);
		if (rebarBarType == null)
		{
			rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => x.Name == EHr3LBotVGR);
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
			BeamSpanModel beamSpanModel = list_0[num4];
			Element beamElement = beamSpanModel.BeamElement;
			if (beamElement == null)
			{
				continue;
			}
			double concreteCover = iEtsLn7uyrA.ConcreteCover;
			double concreteCover2 = iEtsLn7uyrA.ConcreteCover;
			double concreteCover3 = iEtsLn7uyrA.ConcreteCover;
			XYZ startPoint = beamSpanModel.StartPoint;
			XYZ xYZ = (beamSpanModel.EndPoint - startPoint).Normalize();
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			XYZ xYZ2 = XYZ.BasisZ;
			if (beamElement is FamilyInstance familyInstance)
			{
				xYZ2 = familyInstance.GetTransform().BasisZ.Normalize();
				if (xYZ2.Z < 0.0)
				{
					xYZ2 = -xYZ2;
				}
			}
			XYZ xYZ3 = xYZ2.CrossProduct(xYZ).Normalize();
			if (xYZ3.IsZeroLength())
			{
				XYZ basisZ = XYZ.BasisZ;
				XYZ xYZ4 = xYZ.CrossProduct(basisZ);
				if (xYZ4.IsZeroLength())
				{
					basisZ = XYZ.BasisX;
					xYZ4 = xYZ.CrossProduct(basisZ);
				}
				xYZ3 = xYZ4.Normalize();
				xYZ2 = xYZ.CrossProduct(xYZ3).Normalize();
				if (xYZ2.Z < 0.0)
				{
					xYZ2 = -xYZ2;
					xYZ3 = -xYZ3;
				}
			}
			double num5 = ((beamSpanModel.Width <= 10.0) ? 200.0 : beamSpanModel.Width);
			double num6 = ((beamSpanModel.Height <= 10.0) ? 500.0 : beamSpanModel.Height);
			double num7 = num5 * num;
			double num8 = 0.0;
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = beamElement.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ5 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					IntersectionResult intersectionResult = Line.CreateUnbound(startPoint, xYZ).Project(xYZ5);
					if (intersectionResult != null)
					{
						double num9 = (xYZ5 - intersectionResult.XYZPoint).DotProduct(xYZ3);
						double num10 = num7 * 0.65;
						if (Math.Abs(num9) <= num10)
						{
							num8 = num9;
						}
					}
				}
			}
			catch
			{
			}
			RebarApiCompat.YcaeVjCEqiq($"[CreateStirrupsForSpan] Span {num4 + 1}: W={num5}mm, H={num6}mm, dir={xYZ}, xVec={xYZ3}, centerShift={num8:F4}ft ({num8 * 304.8:F1}mm)");
			double num11 = beamSpanModel.Length * num * 0.5;
			if (!(num11 >= 0.5))
			{
				num11 = 0.5;
			}
			XYZ xyz_ = startPoint + xYZ * num11;
			double num12 = iEtsLn7uyrA.EvyskPMET2f(beamElement, xyz_, bool_89: true);
			bool flag = beamSpanModel.LeftSupportType == BeamDetailSupportType.Foundation || beamSpanModel.RightSupportType == BeamDetailSupportType.Foundation;
			if (!(Math.Abs(num12) >= 0.001) || double.IsInfinity(num12))
			{
				num12 = startPoint.Z;
			}
			double num13 = num6 * num;
			double num15;
			if (!flag)
			{
				double num14 = iEtsLn7uyrA.EvyskPMET2f(beamElement, xyz_, bool_89: false);
				num15 = ((!(Math.Abs(num14) <= 0.001) && !double.IsInfinity(num14) && Math.Abs(num12 - num14) >= 0.5 * num13 && Math.Abs(num12 - num14) <= 1.5 * num13) ? num14 : (num12 - num13));
			}
			else
			{
				num15 = num12 - num13;
			}
			double z = (num12 + num15) / 2.0;
			_ = new XYZ(startPoint.X, startPoint.Y, z) + xYZ3 * num8;
			double num16 = num6 - concreteCover - concreteCover2;
			if (!(num16 >= 0.0))
			{
				num16 = 200.0;
			}
			double num17 = beamSpanModel.LeftSupportWidth;
			double num18 = beamSpanModel.RightSupportWidth;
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
				num19 = Math.Abs((beamSpanModel.StartPoint - endPoint).DotProduct(xYZ)) / num;
			}
			double num20 = ((!(num19 <= num17 + 10.0)) ? ((0.0 - (num19 - num17)) / 2.0) : (num17 / 2.0));
			double num21 = 0.0;
			if (num4 < list_0.Count - 1)
			{
				XYZ endPoint2 = beamSpanModel.EndPoint;
				num21 = Math.Abs((list_0[num4 + 1].StartPoint - endPoint2).DotProduct(xYZ)) / num;
			}
			double length = beamSpanModel.Length;
			double num22 = ((!(num21 <= num18 + 10.0)) ? (length + (num21 - num18) / 2.0) : (length - num18 / 2.0));
			double num23 = num22 - num20;
			List<Tuple<double, double, double, bool, bool, string>> list = new List<Tuple<double, double, double, bool, bool, string>>();
			if (rebarSetModel_0.StirrupDist != StirrupDistributionType.Uniform)
			{
				double num24 = iEtsLn7uyrA.aqHskBavZax(num4, bool_89: false);
				double num25 = iEtsLn7uyrA.aqHskBavZax(num4 + 1, bool_89: true);
				if (!(num24 > 0.0))
				{
					num24 = num23 / iEtsLn7uyrA.SupportZoneDivisor;
				}
				if (!(num25 > 0.0))
				{
					num25 = num23 / iEtsLn7uyrA.SupportZoneDivisor;
				}
				if (!(iEtsLn7uyrA.SupportRounding <= 0.0))
				{
					num24 = Math.Round(num24 / iEtsLn7uyrA.SupportRounding) * iEtsLn7uyrA.SupportRounding;
					num25 = Math.Round(num25 / iEtsLn7uyrA.SupportRounding) * iEtsLn7uyrA.SupportRounding;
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
				list2.Add(new Tuple<double, double, double, bool, bool, string>(num20 + iEtsLn7uyrA.StirrupOffset, num27, rebarSetModel_0.SpacingSupport, item4: true, item5: true, "DaiChinh_Goi"));
				double num29 = num27 + rebarSetModel_0.SpacingCenter;
				double num30 = num28 - rebarSetModel_0.SpacingCenter;
				if (!(num30 < num29))
				{
					list2.Add(new Tuple<double, double, double, bool, bool, string>(num29, num30, rebarSetModel_0.SpacingCenter, item4: true, item5: true, "DaiChinh_Nhip"));
				}
				list2.Add(new Tuple<double, double, double, bool, bool, string>(num28, num22 - iEtsLn7uyrA.StirrupOffset, rebarSetModel_0.SpacingSupport, item4: true, item5: true, "DaiChinh_Goi"));
				List<Tuple<double, double>> list3 = new List<Tuple<double, double>>();
				if (iEtsLn7uyrA.EnableHangerStirrups)
				{
					double VXB3L6UJPhQ = 0.0;
					for (int num31 = 0; num31 < num4; num31++)
					{
						VXB3L6UJPhQ += list_0[num31].Length;
					}
					double rcH3LrjKlf5 = VXB3L6UJPhQ + beamSpanModel.Length;
					List<SecondaryBeamInfo> list4 = iEtsLn7uyrA.Model.SecondaryBeams?.Where((SecondaryBeamInfo sb) =>
					{
						double num61 = sb.CenterParam * 304.8;
						return !(num61 < VXB3L6UJPhQ) && num61 <= rcH3LrjKlf5;
					}).ToList();
					if (list4 != null)
					{
						foreach (SecondaryBeamInfo item20 in list4)
						{
							double num32 = item20.CenterParam * 304.8 - VXB3L6UJPhQ;
							double num33 = item20.Width / 2.0;
							double num34 = iEtsLn7uyrA.StirrupOffset + (double)(iEtsLn7uyrA.HangerStirrupCount - 1) * iEtsLn7uyrA.HangerStirrupSpacing;
							double item = num32 - num33 - num34;
							double item2 = num32 + num33 + num34;
							list3.Add(new Tuple<double, double>(item, item2));
						}
					}
				}
				foreach (Tuple<double, double, double, bool, bool, string> item21 in list2)
				{
					List<Tuple<double, double>> list5 = new List<Tuple<double, double>>();
					if (!(item21.Item2 <= item21.Item1))
					{
						list5.Add(new Tuple<double, double>(item21.Item1, item21.Item2));
					}
					foreach (Tuple<double, double> item22 in list3)
					{
						List<Tuple<double, double>> list6 = new List<Tuple<double, double>>();
						foreach (Tuple<double, double> item23 in list5)
						{
							double item3 = item23.Item1;
							double item4 = item23.Item2;
							double item5 = item21.Item3;
							double val = item22.Item1 - item5;
							double val2 = item22.Item2 + item5;
							double num35 = Math.Max(item3, val);
							double num36 = Math.Min(item4, val2);
							if (num35 >= num36)
							{
								list6.Add(item23);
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
					foreach (Tuple<double, double> item24 in list5)
					{
						list.Add(new Tuple<double, double, double, bool, bool, string>(item24.Item1, item24.Item2, item21.Item3, item4: true, item5: true, item21.Item6));
					}
				}
			}
			else
			{
				Tuple<double, double, double, bool, bool, string> tuple = new Tuple<double, double, double, bool, bool, string>(num20 + iEtsLn7uyrA.StirrupOffset, num22 - iEtsLn7uyrA.StirrupOffset, rebarSetModel_0.SpacingSupport, item4: true, item5: true, "DaiChinh_CauTao");
				List<Tuple<double, double>> list7 = new List<Tuple<double, double>>();
				if (iEtsLn7uyrA.EnableHangerStirrups)
				{
					double cVT3LhtcNxp = 0.0;
					for (int num37 = 0; num37 < num4; num37++)
					{
						cVT3LhtcNxp += list_0[num37].Length;
					}
					double IQs3LwQvCfS = cVT3LhtcNxp + beamSpanModel.Length;
					List<SecondaryBeamInfo> list8 = iEtsLn7uyrA.Model.SecondaryBeams?.Where((SecondaryBeamInfo sb) =>
					{
						double num61 = sb.CenterParam * 304.8;
						return !(num61 < cVT3LhtcNxp) && num61 <= IQs3LwQvCfS;
					}).ToList();
					if (list8 != null)
					{
						foreach (SecondaryBeamInfo item25 in list8)
						{
							double num38 = item25.CenterParam * 304.8 - cVT3LhtcNxp;
							double num39 = item25.Width / 2.0;
							double num40 = iEtsLn7uyrA.StirrupOffset + (double)(iEtsLn7uyrA.HangerStirrupCount - 1) * iEtsLn7uyrA.HangerStirrupSpacing;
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
				foreach (Tuple<double, double> item26 in list7)
				{
					List<Tuple<double, double>> list10 = new List<Tuple<double, double>>();
					foreach (Tuple<double, double> item27 in list9)
					{
						double num41 = Math.Max(item27.Item1, item26.Item1);
						double num42 = Math.Min(item27.Item2, item26.Item2);
						if (num41 >= num42)
						{
							list10.Add(item27);
							continue;
						}
						if (!(num41 - item27.Item1 <= 10.0))
						{
							list10.Add(new Tuple<double, double>(item27.Item1, num41));
						}
						if (item27.Item2 - num42 > 10.0)
						{
							list10.Add(new Tuple<double, double>(num42, item27.Item2));
						}
					}
					list9 = list10;
				}
				foreach (Tuple<double, double> item28 in list9)
				{
					list.Add(new Tuple<double, double, double, bool, bool, string>(item28.Item1, item28.Item2, rebarSetModel_0.SpacingSupport, item4: true, item5: true, "DaiChinh_CauTao"));
				}
			}
			List<Tuple<double, double, double, bool, bool, string>> list11 = new List<Tuple<double, double, double, bool, bool, string>>();
			List<double> list12 = new List<double>();
			if (beamSpanModel.VirtualSupports != null)
			{
				foreach (BeamSectionChangePoint virtualSupport in beamSpanModel.VirtualSupports)
				{
					list12.Add(virtualSupport.DistanceFromStart);
				}
			}
			if (beamSpanModel.HasDropCote && beamSpanModel.DropInfos != null)
			{
				foreach (BeamDropInfo dropInfo in beamSpanModel.DropInfos)
				{
					list12.Add(dropInfo.DistanceFromStart);
					list12.Add(dropInfo.DistanceFromStart + dropInfo.DropLength);
				}
			}
			list12.Sort();
			foreach (Tuple<double, double, double, bool, bool, string> item29 in list)
			{
				double item8 = item29.Item1;
				double item9 = item29.Item2;
				List<double> list13 = new List<double>();
				list13.Add(item8);
				foreach (double item30 in list12)
				{
					if (item30 > item8 + 10.0 && item30 < item9 - 10.0)
					{
						list13.Add(item30);
					}
				}
				list13.Add(item9);
				for (int num43 = 0; num43 < list13.Count - 1; num43++)
				{
					double item10 = list13[num43];
					double item11 = list13[num43 + 1];
					bool item12 = num43 == 0 && item29.Item4;
					bool item13 = num43 == list13.Count - 2 && item29.Item5;
					list11.Add(new Tuple<double, double, double, bool, bool, string>(item10, item11, item29.Item3, item12, item13, item29.Item6));
				}
			}
			foreach (Tuple<double, double, double, bool, bool, string> item31 in list11)
			{
				double item14 = item31.Item1;
				double item15 = item31.Item2;
				double item16 = item31.Item3;
				bool item17 = item31.Item4;
				bool item18 = item31.Item5;
				string item19 = item31.Item6;
				double num44 = item15 - item14;
				if (num44 < 0.01)
				{
					continue;
				}
				double e253L0g3nWl = (item14 + item15) / 2.0;
				Element element = beamElement;
				if (beamSpanModel.VirtualSupports != null && beamSpanModel.VirtualSupports.Count > 0)
				{
					for (int num45 = 0; num45 < beamSpanModel.VirtualSupports.Count; num45++)
					{
						if (!(e253L0g3nWl < beamSpanModel.VirtualSupports[num45].DistanceFromStart) && beamSpanModel.AdditionalBeamElements != null && num45 < beamSpanModel.AdditionalBeamElements.Count && beamSpanModel.AdditionalBeamElements[num45] != null)
						{
							element = beamSpanModel.AdditionalBeamElements[num45];
						}
					}
				}
				double num46 = beamSpanModel.Height;
				double width = beamSpanModel.Width;
				XYZ xyz_2 = startPoint + xYZ * (e253L0g3nWl * num);
				double num47 = iEtsLn7uyrA.EvyskPMET2f(element, xyz_2, bool_89: true);
				if (!(Math.Abs(num47) >= 0.001) || double.IsInfinity(num47))
				{
					num47 = num12;
				}
				if (beamSpanModel.HasDropCote && beamSpanModel.DropInfos != null && beamSpanModel.DropInfos.Count > 0)
				{
					BeamDropInfo beamDropInfo2 = beamSpanModel.DropInfos.FirstOrDefault((BeamDropInfo d) => !(e253L0g3nWl < d.DistanceFromStart - 1.0) && e253L0g3nWl <= d.DistanceFromStart + d.DropLength + 1.0);
					if (beamDropInfo2 != null)
					{
						num47 = num12 - beamDropInfo2.DropDepth * num;
					}
				}
				double num48 = num15;
				if (!flag && element != null && element.Id != beamElement.Id)
				{
					double num49 = iEtsLn7uyrA.EvyskPMET2f(element, xyz_2, bool_89: false);
					if (Math.Abs(num49) > 0.001 && !double.IsInfinity(num49))
					{
						num48 = num49;
					}
				}
				double num50 = Math.Abs(num47 - num48);
				if (num50 > 0.05)
				{
					num46 = num50 / num;
				}
				double num51 = num8;
				if (element != null && element.Id != beamElement.Id)
				{
					try
					{
						BoundingBoxXYZ boundingBoxXYZ2 = element.get_BoundingBox((View)null);
						if (boundingBoxXYZ2 != null)
						{
							XYZ xYZ6 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
							IntersectionResult intersectionResult2 = Line.CreateUnbound(startPoint, xYZ).Project(xYZ6);
							if (intersectionResult2 != null)
							{
								double num52 = (xYZ6 - intersectionResult2.XYZPoint).DotProduct(xYZ3);
								if (Math.Abs(num52) <= width * num * 0.65)
								{
									num51 = num52;
								}
							}
						}
					}
					catch
					{
					}
				}
				double num53 = ((result <= 0.0) ? 8.0 : result);
				double num54 = width - 2.0 * concreteCover3;
				double num55 = num46 - concreteCover - concreteCover2;
				if (!(num54 >= 0.0))
				{
					num54 = 100.0;
				}
				if (!(num55 >= 0.0))
				{
					num55 = 200.0;
				}
				double num56 = Math.Max(50.0, num55 - num53) / 2.0 * num;
				double num57 = Math.Max(50.0, num54 - num53) / 2.0 * num;
				double z2 = num48 + (concreteCover2 + num53 / 2.0) * num + num56;
				XYZ xYZ7 = new XYZ(startPoint.X, startPoint.Y, z2) + xYZ3 * num51;
				if (!(num54 >= 0.0))
				{
					num54 = 100.0;
				}
				if (!(num55 >= 0.0))
				{
					num55 = 200.0;
				}
				XYZ xYZ8 = xYZ7 + xYZ * (item14 * num);
				try
				{
					XYZ xYZ9 = xYZ8 - xYZ3 * num57 + xYZ2 * num56;
					XYZ xYZ10 = xYZ8 + xYZ3 * num57 + xYZ2 * num56;
					XYZ xYZ11 = xYZ8 + xYZ3 * num57 - xYZ2 * num56;
					XYZ xYZ12 = xYZ8 - xYZ3 * num57 - xYZ2 * num56;
					List<Curve> list14 = new List<Curve>();
					if (num5 >= 150.0)
					{
						iEtsLn7uyrA.TakskTbj96l(list14, xYZ9, xYZ10);
						iEtsLn7uyrA.TakskTbj96l(list14, xYZ10, xYZ11);
						iEtsLn7uyrA.TakskTbj96l(list14, xYZ11, xYZ12);
						iEtsLn7uyrA.TakskTbj96l(list14, xYZ12, xYZ9);
					}
					else
					{
						XYZ xyz_3 = xYZ8 + xYZ2 * num56;
						XYZ xyz_4 = xYZ8 - xYZ2 * num56;
						iEtsLn7uyrA.TakskTbj96l(list14, xyz_3, xyz_4);
					}
					bool flag2 = num5 < 150.0;
					RebarHookType? rebarHookType = rebarSetModel_0.SelectedHook;
					if (rebarHookType == null)
					{
						if (flag2)
						{
							rebarHookType = iEtsLn7uyrA.SelectedOpenStirrupHook;
							if (rebarHookType != null)
							{
								goto IL_0c79;
							}
						}
						else
						{
							rebarHookType = iEtsLn7uyrA.SelectedClosedStirrupHook;
							if (rebarHookType != null)
							{
								goto IL_0c79;
							}
						}
						rebarHookType = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
					}
					goto IL_0c79;
					IL_0c79:
					RebarHookType rebarHookType2 = rebarHookType;
					RebarHookType rebarHookType3 = rebarSetModel_0.SelectedHookStart ?? rebarHookType2;
					RebarHookType rebarHookType4 = rebarSetModel_0.SelectedHookEnd ?? rebarHookType2;
					bool flag3 = true;
					int num58 = (flag2 ? 1 : 3);
					if (list14.Count >= num58)
					{
						for (int num59 = 0; num59 < list14.Count; num59++)
						{
							if (list14[num59].Length >= 0.005)
							{
								if (list14.Count <= 1 || num59 >= list14.Count - 1)
								{
									if (!flag2 && list14.Count > 1 && list14[num59].GetEndPoint(1).DistanceTo(list14[0].GetEndPoint(0)) > 0.005)
									{
										flag3 = false;
										break;
									}
									continue;
								}
								Curve curve = list14[num59 + 1];
								if (list14[num59].GetEndPoint(1).DistanceTo(curve.GetEndPoint(0)) > 0.005)
								{
									flag3 = false;
									break;
								}
								continue;
							}
							flag3 = false;
							break;
						}
					}
					else
					{
						flag3 = false;
					}
					if (!flag3)
					{
						continue;
					}
					Rebar rebar = null;
					rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, rebarBarType, rebarHookType3, rebarHookType4, beamElement, xYZ, list14, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: false);
					if (rebar == null)
					{
						rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, rebarBarType, null, null, beamElement, xYZ, list14, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
					}
					if (rebar != null && !flag2)
					{
						try
						{
							document_1.Regenerate();
							_ = XYZ.Zero;
							BoundingBoxXYZ boundingBoxXYZ3 = ((Element)rebar).get_BoundingBox((View)null);
							if (boundingBoxXYZ3 != null)
							{
								_ = (boundingBoxXYZ3.Min + boundingBoxXYZ3.Max) * 0.5;
							}
							RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
							if (shapeDrivenAccessor != null)
							{
								rebar.LookupParameter("A");
								rebar.LookupParameter("B");
								rebar.LookupParameter("C");
								rebar.LookupParameter("D");
								rebar.LookupParameter("E");
								shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
								if (shapeDrivenAccessor != null)
								{
									ElementId shapeId = rebar.GetShapeId();
									if (!(document_1.GetElement(shapeId) is RebarShape rebarShape) || (!rebarShape.Name.Contains("M_T1") && !rebarShape.Name.Contains("T1")))
									{
										RebarShape rebarShape2 = rebarSetModel_0.SelectedShape ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarShape)).Cast<RebarShape>().FirstOrDefault((RebarShape rebarShape3) => rebarShape3.Name.Contains("M_T1") || rebarShape3.Name.Contains("T1"));
										if (rebarShape2 != null)
										{
											shapeDrivenAccessor.SetRebarShapeId(rebarShape2.Id);
										}
									}
								}
								qw2sLV3H3U9(rebar, xYZ9, xYZ10, xYZ11, xYZ12, xYZ3, xYZ2);
							}
						}
						catch
						{
						}
					}
					if (rebar == null)
					{
						continue;
					}
					if (rebarHookType3 != null)
					{
						Parameter parameter = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_ELEM_HOOK_START_TYPE);
						if (parameter != null && !parameter.IsReadOnly && parameter.AsElementId() == ElementId.InvalidElementId)
						{
							parameter.Set(rebarHookType3.Id);
						}
					}
					if (rebarHookType4 != null)
					{
						Parameter parameter2 = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_ELEM_HOOK_END_TYPE);
						if (parameter2 != null && !parameter2.IsReadOnly && parameter2.AsElementId() == ElementId.InvalidElementId)
						{
							parameter2.Set(rebarHookType4.Id);
						}
					}
					RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar.GetShapeDrivenAccessor();
					double arrayLength = num44 * num;
					double num60 = item16 * num;
					if (!(num60 >= 0.001))
					{
						num60 = 0.5;
					}
					XYZ normal = shapeDrivenAccessor2.Normal;
					bool barsOnNormalSide = true;
					if (!normal.IsZeroLength())
					{
						barsOnNormalSide = xYZ.DotProduct(normal) >= 0.0;
					}
					shapeDrivenAccessor2.SetLayoutAsMaximumSpacing(num60, arrayLength, barsOnNormalSide, item17, item18);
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
					iEtsLn7uyrA.Kgtsk63BMBM(rebar, beamElement, rebarSetModel_0, item19);
					iEtsLn7uyrA.PblsAHpuoPD(rebar);
				}
				catch (Exception)
				{
				}
			}
		}
	}

	public void BuMsUp2cdKM(Document document_1, RebarSetModel rebarSetModel_0, List<BeamSpanModel> list_0)
	{
		if (!iEtsLn7uyrA.EnableHangerStirrups || iEtsLn7uyrA.Model.SecondaryBeams == null || iEtsLn7uyrA.Model.SecondaryBeams.Count == 0)
		{
			return;
		}
		double num = 0.0032808398950131233;
		string s = rebarSetModel_0.Diameter.Replace("D", "").Replace("T", "").Replace("F", "");
		double result = 8.0;
		double.TryParse(s, out result);
		double u3U3LfmesZb = result / 304.8;
		RebarBarType rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - u3U3LfmesZb) < 0.0001) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
		if (rebarBarType == null)
		{
			return;
		}
		foreach (SecondaryBeamInfo secondaryBeam in iEtsLn7uyrA.Model.SecondaryBeams)
		{
			double num2 = secondaryBeam.CenterParam * 304.8;
			double num3 = 0.0;
			BeamSpanModel beamSpanModel = null;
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
				beamSpanModel = list_0[num6];
				num4 = num6;
				num5 = num2 - num3;
				break;
			}
			if (beamSpanModel == null)
			{
				continue;
			}
			if (num4 == list_0.Count - 1 && beamSpanModel.RightSupportHeight > 0.0)
			{
				double num8 = secondaryBeam.Width;
				if (!(num8 > 0.0))
				{
					num8 = 200.0;
				}
				if (beamSpanModel.Length - num5 <= num8 * 0.6)
				{
					continue;
				}
			}
			Element beamElement = beamSpanModel.BeamElement;
			if (beamElement == null)
			{
				continue;
			}
			XYZ startPoint = beamSpanModel.StartPoint;
			XYZ xYZ = (beamSpanModel.EndPoint - startPoint).Normalize();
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
			double num9 = beamSpanModel.Width;
			double num10 = beamSpanModel.Height;
			if (!(num9 > 0.0))
			{
				num9 = 200.0;
			}
			if (!(num10 > 0.0))
			{
				num10 = 400.0;
			}
			double concreteCover = iEtsLn7uyrA.ConcreteCover;
			double concreteCover2 = iEtsLn7uyrA.ConcreteCover;
			double concreteCover3 = iEtsLn7uyrA.ConcreteCover;
			double double_ = num9 - 2.0 * concreteCover3;
			double double_2 = num10 - concreteCover - concreteCover2;
			double num11 = beamSpanModel.Length * num * 0.5;
			if (!(num11 >= 0.5))
			{
				num11 = 0.5;
			}
			XYZ xyz_2 = startPoint + xYZ * num11;
			double num12 = iEtsLn7uyrA.EvyskPMET2f(beamElement, xyz_2, bool_89: true);
			if (!(Math.Abs(num12) >= 0.001) || double.IsInfinity(num12))
			{
				num12 = startPoint.Z;
			}
			double num13 = num12 - num10 * num;
			double z = (num12 + num13) / 2.0;
			double num14 = 0.0;
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = beamElement.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ4 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					IntersectionResult intersectionResult = Line.CreateUnbound(startPoint, xYZ).Project(xYZ4);
					if (intersectionResult != null)
					{
						num14 = (xYZ4 - intersectionResult.XYZPoint).DotProduct(xYZ3);
					}
				}
			}
			catch
			{
			}
			XYZ xYZ5 = new XYZ(startPoint.X, startPoint.Y, z) + xYZ3 * num14;
			double num15 = num5;
			double num16 = secondaryBeam.Width / 2.0;
			double double_3 = iEtsLn7uyrA.HangerStirrupSpacing * num;
			RebarHookType rebarHookType_ = rebarSetModel_0.SelectedHookStart ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
			double num17 = num15 - num16 - iEtsLn7uyrA.StirrupOffset;
			if (!(num17 <= 0.0))
			{
				XYZ xyz_3 = xYZ5 + xYZ * (num17 * num);
				iEtsLn7uyrA.BInskGLoUBH(document_1, beamElement, rebarBarType, rebarSetModel_0, xyz_3, xYZ, xYZ3, xyz_, double_, double_2, num9, num, rebarHookType_, iEtsLn7uyrA.HangerStirrupCount, double_3, bool_89: false);
			}
			double num18 = num15 + num16 + iEtsLn7uyrA.StirrupOffset;
			if (num18 < beamSpanModel.Length)
			{
				XYZ xyz_4 = xYZ5 + xYZ * (num18 * num);
				iEtsLn7uyrA.BInskGLoUBH(document_1, beamElement, rebarBarType, rebarSetModel_0, xyz_4, xYZ, xYZ3, xyz_, double_, double_2, num9, num, rebarHookType_, iEtsLn7uyrA.HangerStirrupCount, double_3, bool_89: true);
			}
		}
	}

	public void W4asUt94Z0B(Document document_1, List<BeamSpanModel> list_0)
	{
		if (!iEtsLn7uyrA.EnableDiagonalBars || iEtsLn7uyrA.Model.SecondaryBeams == null || iEtsLn7uyrA.Model.SecondaryBeams.Count == 0)
		{
			return;
		}
		double num = 0.0032808398950131233;
		foreach (SecondaryBeamInfo secondaryBeam in iEtsLn7uyrA.Model.SecondaryBeams)
		{
			double num2 = secondaryBeam.CenterParam * 304.8;
			double num3 = 0.0;
			BeamSpanModel beamSpanModel = null;
			double num4 = 0.0;
			for (int i = 0; i < list_0.Count; i++)
			{
				double num5 = num3 + list_0[i].Length;
				if (num2 < num3 || !(num2 <= num5))
				{
					num3 = num5;
					continue;
				}
				beamSpanModel = list_0[i];
				num4 = num2 - num3;
				break;
			}
			if (beamSpanModel == null)
			{
				continue;
			}
			Element beamElement = beamSpanModel.BeamElement;
			if (beamElement == null)
			{
				continue;
			}
			double num6 = beamSpanModel.Height;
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
			double Q4x3LyQ55L3 = num8 / 304.8;
			RebarBarType rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - Q4x3LyQ55L3) < 0.0001) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
			if (rebarBarType == null)
			{
				continue;
			}
			XYZ startPoint = beamSpanModel.StartPoint;
			XYZ xYZ = (beamSpanModel.EndPoint - startPoint).Normalize();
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
			double num9 = beamSpanModel.Length * num * 0.5;
			if (!(num9 >= 0.5))
			{
				num9 = 0.5;
			}
			XYZ xyz_ = startPoint + xYZ * num9;
			double num10 = iEtsLn7uyrA.EvyskPMET2f(beamElement, xyz_, bool_89: true);
			if (!(Math.Abs(num10) >= 0.001) || double.IsInfinity(num10))
			{
				num10 = startPoint.Z;
			}
			double num11 = num10 - ((beamSpanModel.Height <= 10.0) ? 500.0 : beamSpanModel.Height) * num;
			double concreteCover = iEtsLn7uyrA.ConcreteCover;
			double concreteCover2 = iEtsLn7uyrA.ConcreteCover;
			double num12 = num10 - (concreteCover + 8.0 + num8 / 2.0) * num;
			double num13 = num11 + (concreteCover2 + 8.0 + num8 / 2.0) * num;
			double num14 = 0.0;
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = beamElement.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ4 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					IntersectionResult intersectionResult = Line.CreateUnbound(startPoint, xYZ).Project(xYZ4);
					if (intersectionResult != null)
					{
						num14 = (xYZ4 - intersectionResult.XYZPoint).DotProduct(xYZ3);
					}
				}
			}
			catch
			{
			}
			double num15 = iEtsLn7uyrA.DiagonalBarBottomMultiplier * num8;
			double a = iEtsLn7uyrA.DiagonalBarAngle * Math.PI / 180.0;
			double num16 = Math.Abs(num12 - num13) * 304.8 / Math.Tan(a);
			double num17 = num4;
			double num18 = secondaryBeam.Width / 2.0;
			double num19 = num17 - num18 - num16 - num15;
			double num20 = num17 - num18 - num16;
			double num21 = num17 - num18;
			double num22 = num17 + num18;
			double num23 = num17 + num18 + num16;
			double num24 = num17 + num18 + num16 + num15;
			double num25 = ((beamSpanModel.Width <= 0.0) ? 200.0 : beamSpanModel.Width);
			double concreteCover3 = iEtsLn7uyrA.ConcreteCover;
			double num26 = 8.0;
			double num27 = (0.0 - num25 / 2.0 + concreteCover3 + num26 + num8 / 2.0) * num;
			XYZ xyz_2 = new XYZ(startPoint.X, startPoint.Y, num12) + xYZ * (num19 * num) + xYZ3 * (num14 + num27);
			XYZ xYZ5 = new XYZ(startPoint.X, startPoint.Y, num12) + xYZ * (num20 * num) + xYZ3 * (num14 + num27);
			XYZ xYZ6 = new XYZ(startPoint.X, startPoint.Y, num13) + xYZ * (num21 * num) + xYZ3 * (num14 + num27);
			XYZ xYZ7 = new XYZ(startPoint.X, startPoint.Y, num13) + xYZ * (num22 * num) + xYZ3 * (num14 + num27);
			XYZ xYZ8 = new XYZ(startPoint.X, startPoint.Y, num12) + xYZ * (num23 * num) + xYZ3 * (num14 + num27);
			XYZ xyz_3 = new XYZ(startPoint.X, startPoint.Y, num12) + xYZ * (num24 * num) + xYZ3 * (num14 + num27);
			List<Curve> list = new List<Curve>();
			iEtsLn7uyrA.TakskTbj96l(list, xyz_2, xYZ5);
			iEtsLn7uyrA.TakskTbj96l(list, xYZ5, xYZ6);
			iEtsLn7uyrA.TakskTbj96l(list, xYZ6, xYZ7);
			iEtsLn7uyrA.TakskTbj96l(list, xYZ7, xYZ8);
			iEtsLn7uyrA.TakskTbj96l(list, xYZ8, xyz_3);
			if (list.Count < 5)
			{
				continue;
			}
			XYZ norm = xYZ3;
			try
			{
				List<Curve> list2 = iEtsLn7uyrA.qf1sk3Obcv3(list);
				if (list2.Count <= 0)
				{
					continue;
				}
				Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType, null, null, beamElement, norm, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					double num28 = (num25 - 2.0 * concreteCover3 - 2.0 * num26 - num8) * num;
					if (!(num28 <= 0.01))
					{
						rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(2, num28, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
					iEtsLn7uyrA.Kgtsk63BMBM(rebar, beamElement);
					iEtsLn7uyrA.PblsAHpuoPD(rebar);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	public void HIUsUzCnpFM(Document document_1, BeamStructuralStirrupModel beamStructuralStirrupModel_0, List<BeamSpanModel> list_0)
	{
		if (iEtsLn7uyrA?.Model?.RebarSets != null)
		{
			RebarSetModel rebarSetModel = iEtsLn7uyrA.Model.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
			RebarSetModel rebarSetModel2 = iEtsLn7uyrA.Model.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == beamStructuralStirrupModel_0.SpanIndex) ?? rebarSetModel;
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
		int eZp3Lg425WW = beamStructuralStirrupModel_0.SpanIndex;
		if (eZp3Lg425WW < 0 || eZp3Lg425WW >= list_0.Count)
		{
			return;
		}
		BeamSpanModel beamSpanModel = list_0[eZp3Lg425WW];
		Element beamElement = beamSpanModel.BeamElement;
		if (beamElement == null)
		{
			return;
		}
		string s = (beamStructuralStirrupModel_0.Diameter ?? "D6").Replace("D", "").Replace("T", "").Replace("F", "");
		double result = 6.0;
		double.TryParse(s, out result);
		double LoW3LqeQNsH = result / 304.8;
		RebarBarType rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - LoW3LqeQNsH) < 0.0001) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
		if (rebarBarType == null)
		{
			return;
		}
		double num2 = 0.0032808398950131233;
		XYZ startPoint = beamSpanModel.StartPoint;
		XYZ xYZ = (beamSpanModel.EndPoint - startPoint).Normalize();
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
		RebarApiCompat.YcaeVjCEqiq($"CreateStructuralStirrupsForSpan: dir={xYZ}, xVec={xYZ3}, yVec={xYZ4}, isFI={beamElement is FamilyInstance}");
		double num3 = beamSpanModel.Width;
		double num4 = beamSpanModel.Height;
		if (!(num3 > 0.0))
		{
			num3 = 200.0;
		}
		if (!(num4 > 0.0))
		{
			num4 = 400.0;
		}
		double concreteCover = iEtsLn7uyrA.ConcreteCover;
		double concreteCover2 = iEtsLn7uyrA.ConcreteCover;
		double num5 = (iEtsLn7uyrA.ConcreteCover + iEtsLn7uyrA.StirrupDiameter) * num2;
		double result2 = 16.0;
		IEnumerable<RebarSetModel> source = iEtsLn7uyrA.Model.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.TopMain || x.Type == BeamRebarType.BottomMain);
		if (!source.Any())
		{
			goto IL_03ac;
		}
		string? text = source.Max((RebarSetModel x) => x.Diameter);
		object obj;
		if (text != null)
		{
			obj = text.Replace("D", "").Replace("T", "").Replace("F", "");
			if (obj != null)
			{
				goto IL_1e89;
			}
		}
		else
		{
			obj = null;
		}
		obj = "16";
		goto IL_1e89;
		IL_03ac:
		double num6 = (num3 - 2.0 * concreteCover2 - 2.0 * iEtsLn7uyrA.StirrupDiameter - result2) * num2;
		double num7 = (num4 - 2.0 * concreteCover - 2.0 * iEtsLn7uyrA.StirrupDiameter - result2) * num2;
		double num8 = beamSpanModel.Length * num2 * 0.5;
		if (!(num8 >= 0.5))
		{
			num8 = 0.5;
		}
		XYZ xyz_ = startPoint + xYZ * num8;
		double num9 = iEtsLn7uyrA.EvyskPMET2f(beamElement, xyz_, bool_89: true);
		if (!(Math.Abs(num9) >= 0.001) || double.IsInfinity(num9))
		{
			num9 = startPoint.Z;
		}
		double num10 = num9 - num4 * num2;
		double z = (num9 + num10) / 2.0;
		double num11 = 0.0;
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = beamElement.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ7 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				IntersectionResult intersectionResult = Line.CreateUnbound(startPoint, xYZ).Project(xYZ7);
				if (intersectionResult != null)
				{
					double num12 = (xYZ7 - intersectionResult.XYZPoint).DotProduct(xYZ3);
					double num13 = num3 * num2 * 0.65;
					num11 = ((!(Math.Abs(num12) > num13)) ? num12 : 0.0);
				}
			}
		}
		catch
		{
		}
		XYZ xYZ8 = new XYZ(startPoint.X, startPoint.Y, z) + xYZ3 * num11;
		double num14 = beamSpanModel.LeftSupportWidth / 2.0;
		double num15 = beamSpanModel.Length - beamSpanModel.LeftSupportWidth / 2.0 - beamSpanModel.RightSupportWidth / 2.0;
		double num16 = num14 + num15;
		double num17 = num15 / iEtsLn7uyrA.SupportZoneDivisor;
		double num18 = num15 / iEtsLn7uyrA.SupportZoneDivisor;
		if (!(num17 >= 50.0))
		{
			num17 = 50.0;
		}
		if (!(num18 >= 50.0))
		{
			num18 = 50.0;
		}
		double num19 = num14 + num17;
		double num20 = num16 - num18;
		List<Tuple<double, double, double>> list = new List<Tuple<double, double, double>>
		{
			new Tuple<double, double, double>(num14 + iEtsLn7uyrA.StirrupOffset, num19, beamStructuralStirrupModel_0.SpacingSupport)
		};
		double num21 = num19 + beamStructuralStirrupModel_0.SpacingCenter;
		double num22 = num20 - beamStructuralStirrupModel_0.SpacingCenter;
		if (!(num22 < num21))
		{
			list.Add(new Tuple<double, double, double>(num21, num22, beamStructuralStirrupModel_0.SpacingCenter));
		}
		list.Add(new Tuple<double, double, double>(num20, num16 - iEtsLn7uyrA.StirrupOffset, beamStructuralStirrupModel_0.SpacingSupport));
		RebarHookType rebarHookType = beamStructuralStirrupModel_0.SelectedHook;
		if (rebarHookType == null)
		{
			rebarHookType = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault();
		}
		int num23 = 2;
		int num24 = 2;
		double result3 = 16.0;
		double result4 = 16.0;
		RebarSetModel rebarSetModel3 = iEtsLn7uyrA.Model.RebarSets.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.TopMain && r.LayerIndex == 1);
		if (rebarSetModel3 == null || rebarSetModel3.Quantity <= 1)
		{
			goto IL_06af;
		}
		num23 = rebarSetModel3.Quantity;
		string diameter = rebarSetModel3.Diameter;
		object obj3;
		if (diameter != null)
		{
			obj3 = diameter.Replace("D", "").Replace("T", "").Replace("Φ", "");
			if (obj3 != null)
			{
				goto IL_203a;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "16";
		goto IL_203a;
		IL_203a:
		double.TryParse((string?)obj3, out result3);
		goto IL_06af;
		IL_06d8:
		bool flag3 = true;
		if (num24 <= num23)
		{
			if (num23 == num24)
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
		for (int num25 = 0; num25 < list2.Count; num25++)
		{
			Tuple<bool, int, int> tuple = list2[num25];
			bool item = tuple.Item1;
			int item2 = tuple.Item2;
			int item3 = tuple.Item3;
			XYZ xYZ9 = null;
			XYZ xYZ10 = null;
			double num26 = 0.0;
			if (item)
			{
				HashSet<double> e473LY58CoL = new HashSet<double>();
				Dictionary<double, List<RebarSetModel>> PBx3Ldbt5W3 = new Dictionary<double, List<RebarSetModel>>();
				Action<double, RebarSetModel> action = (double yVal, RebarSetModel rb) =>
				{
					double num73 = Math.Round(yVal, 4);
					e473LY58CoL.Add(num73);
					if (!PBx3Ldbt5W3.ContainsKey(num73))
					{
						PBx3Ldbt5W3[num73] = new List<RebarSetModel>();
					}
					PBx3Ldbt5W3[num73].Add(rb);
				};
				foreach (RebarSetModel item8 in iEtsLn7uyrA.Model.RebarSets.Where((RebarSetModel x) =>
				{
					if (x.Type != BeamRebarType.TopMain)
					{
						if (x.Type == BeamRebarType.TopAdd)
						{
							if (x.StartSupportIndex == eZp3Lg425WW)
							{
								return true;
							}
							return x.StartSupportIndex == eZp3Lg425WW + 1;
						}
						return false;
					}
					return x.StartSupportIndex <= eZp3Lg425WW && x.EndSupportIndex > eZp3Lg425WW;
				}))
				{
					double arg = num7 / 2.0 - (double)((item8.LayerIndex > 0) ? (item8.LayerIndex - 1) : 0) * (iEtsLn7uyrA.LayerSpacing / 304.8);
					action(arg, item8);
				}
				foreach (RebarSetModel item9 in iEtsLn7uyrA.Model.RebarSets.Where((RebarSetModel x) =>
				{
					if (x.Type != BeamRebarType.BottomMain)
					{
						if (x.Type != BeamRebarType.BottomAdd)
						{
							return false;
						}
						if (x.StartSupportIndex <= eZp3Lg425WW)
						{
							return Math.Max(x.StartSupportIndex, x.EndSpanIndex) >= eZp3Lg425WW;
						}
						return false;
					}
					return x.StartSupportIndex <= eZp3Lg425WW && x.EndSupportIndex > eZp3Lg425WW;
				}))
				{
					double arg2 = 0.0 - num7 / 2.0 + (double)((item9.LayerIndex > 0) ? (item9.LayerIndex - 1) : 0) * (iEtsLn7uyrA.LayerSpacing / 304.8);
					action(arg2, item9);
				}
				List<RebarSetModel> list3 = iEtsLn7uyrA.Model.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar && x.StartSupportIndex <= eZp3Lg425WW && x.EndSupportIndex > eZp3Lg425WW).ToList();
				if (e473LY58CoL.Count == 0 && list3.Any() && iEtsLn7uyrA.SideBarLayers > 0)
				{
					double num27 = num7 / (double)(iEtsLn7uyrA.SideBarLayers + 1);
					double num28 = num7 / 2.0;
					foreach (RebarSetModel item10 in list3)
					{
						int num29 = ((item10.LayerIndex <= 0) ? 1 : item10.LayerIndex);
						double arg3 = num28 - num27 * (double)num29;
						action(arg3, item10);
					}
				}
				if (e473LY58CoL.Count == 0)
				{
					e473LY58CoL.Add(0.0);
				}
				List<double> list4 = e473LY58CoL.OrderByDescending((double y) => y).ToList();
				int index = Math.Min(item2, list4.Count - 1);
				double num30 = list4[index];
				xYZ9 = new XYZ((0.0 - num6) / 2.0 + num5, num30, 0.0);
				xYZ10 = new XYZ(num6 / 2.0 - num5, num30, 0.0);
				List<Tuple<double, double>> list5 = new List<Tuple<double, double>>();
				double leftSupportWidth = beamSpanModel.LeftSupportWidth;
				double rightSupportWidth = beamSpanModel.RightSupportWidth;
				double num31 = leftSupportWidth / 2.0;
				double num32 = beamSpanModel.Length - rightSupportWidth / 2.0;
				if (PBx3Ldbt5W3.ContainsKey(Math.Round(num30, 4)))
				{
					List<RebarSetModel> list6 = PBx3Ldbt5W3[Math.Round(num30, 4)];
					if (!list6.Any((RebarSetModel b) => (b.Type == BeamRebarType.TopMain && b.StartSupportIndex <= eZp3Lg425WW && b.EndSupportIndex > eZp3Lg425WW) || (b.Type == BeamRebarType.BottomMain && b.StartSupportIndex <= eZp3Lg425WW && b.EndSupportIndex > eZp3Lg425WW) || (b.Type == BeamRebarType.SideBar && b.StartSupportIndex <= eZp3Lg425WW && b.EndSupportIndex > eZp3Lg425WW && iEtsLn7uyrA.SideBarContinuous)))
					{
						foreach (RebarSetModel item11 in list6)
						{
							if (item11.Type != BeamRebarType.TopAdd)
							{
								if (item11.Type != BeamRebarType.BottomAdd)
								{
									if (item11.Type == BeamRebarType.SideBar && item11.StartSupportIndex == eZp3Lg425WW && item11.EndSupportIndex == eZp3Lg425WW + 1)
									{
										double num33 = num31 + item11.AnchorLeft;
										double num34 = num32 - item11.AnchorRight;
										if (!(num33 >= num31))
										{
											num33 = num31;
										}
										if (!(num34 <= num32))
										{
											num34 = num32;
										}
										if (num34 > num33)
										{
											list5.Add(new Tuple<double, double>(num33, num34));
										}
									}
								}
								else if (eZp3Lg425WW >= item11.StartSupportIndex && eZp3Lg425WW < item11.EndSupportIndex)
								{
									BeamSpanModel beamSpanModel2 = iEtsLn7uyrA.Model.Spans[item11.StartSupportIndex];
									BeamSpanModel beamSpanModel3 = iEtsLn7uyrA.Model.Spans[item11.EndSupportIndex - 1];
									XYZ startPoint2 = beamSpanModel2.StartPoint;
									XYZ endPoint = beamSpanModel3.EndPoint;
									double num35 = beamSpanModel2.LeftSupportWidth / 304.8;
									double num36 = beamSpanModel3.RightSupportWidth / 304.8;
									XYZ xYZ11 = (endPoint - startPoint2).Normalize();
									XYZ xYZ12 = startPoint2 + xYZ11 * (num35 / 2.0);
									XYZ xYZ13 = endPoint - xYZ11 * (num36 / 2.0);
									XYZ xYZ14 = (xYZ12 + xYZ13) / 2.0;
									XYZ xYZ15 = xYZ14 - xYZ11 * (item11.AnchorLeft / 304.8);
									XYZ xYZ16 = xYZ14 + xYZ11 * (item11.AnchorRight / 304.8);
									XYZ source2 = (beamSpanModel.EndPoint - beamSpanModel.StartPoint).Normalize();
									double val = (xYZ15 - beamSpanModel.StartPoint).DotProduct(source2) * 304.8;
									double val2 = (xYZ16 - beamSpanModel.StartPoint).DotProduct(source2) * 304.8;
									double num37 = Math.Min(val, val2);
									double num38 = Math.Max(val, val2);
									if (!(num37 >= num31))
									{
										num37 = num31;
									}
									if (!(num38 <= num32))
									{
										num38 = num32;
									}
									if (num38 > num37)
									{
										list5.Add(new Tuple<double, double>(num37, num38));
									}
								}
								continue;
							}
							if (item11.StartSupportIndex == eZp3Lg425WW)
							{
								double num39 = num31;
								double num40 = num31 + item11.AnchorRight;
								if (!(num40 <= num32))
								{
									num40 = num32;
								}
								if (num40 > num39)
								{
									list5.Add(new Tuple<double, double>(num39, num40));
								}
							}
							if (item11.StartSupportIndex == eZp3Lg425WW + 1)
							{
								double num41 = num32;
								double num42 = num32 - item11.AnchorLeft;
								if (!(num42 >= num31))
								{
									num42 = num31;
								}
								if (num41 > num42)
								{
									list5.Add(new Tuple<double, double>(num42, num41));
								}
							}
						}
						if (list5.Count > 1)
						{
							list5 = list5.OrderBy((Tuple<double, double> tuple2) => tuple2.Item1).ToList();
							List<Tuple<double, double>> list7 = new List<Tuple<double, double>>();
							double item4 = list5[0].Item1;
							double num43 = list5[0].Item2;
							for (int num44 = 1; num44 < list5.Count; num44++)
							{
								if (list5[num44].Item1 > num43)
								{
									list7.Add(new Tuple<double, double>(item4, num43));
									item4 = list5[num44].Item1;
									num43 = list5[num44].Item2;
								}
								else
								{
									num43 = Math.Max(num43, list5[num44].Item2);
								}
							}
							list7.Add(new Tuple<double, double>(item4, num43));
							list5 = list7;
						}
					}
					else
					{
						list5.Add(new Tuple<double, double>(num31, num32));
					}
				}
				if (list5.Count == 0)
				{
					list5.Add(new Tuple<double, double>(num31, num32));
				}
				list = list5.Select((Tuple<double, double> h) => new Tuple<double, double, double>(h.Item1, h.Item2, beamStructuralStirrupModel_0.HSpacing)).ToList();
			}
			else
			{
				int num45 = ((!flag3) ? num24 : num23);
				int num46 = Math.Min(item2, Math.Max(0, num45 - 1));
				double num47 = ((num45 > 1) ? ((double)num46 / (double)(num45 - 1)) : 0.5);
				int num48 = Math.Min(item3, Math.Max(0, num45 - 1));
				double num49 = ((num45 > 1) ? ((double)num48 / (double)(num45 - 1)) : 0.5);
				double double_ = (num47 + num49) / 2.0;
				num26 = Math.Abs(num49 - num47) * num6;
				xYZ9 = iEtsLn7uyrA.le5skwY15x8(double_, bool_89: true, 1, num6, num7, num5);
				xYZ10 = iEtsLn7uyrA.le5skwY15x8(double_, bool_89: false, 1, num6, num7, num5);
			}
			foreach (Tuple<double, double, double> item12 in list)
			{
				double item5 = item12.Item1;
				double item6 = item12.Item2;
				double item7 = item12.Item3;
				double num50 = item6 - item5;
				if (num50 < 10.0)
				{
					continue;
				}
				XYZ xYZ17 = xYZ8 + xYZ * (item5 * num2);
				double num51 = (num4 - 2.0 * iEtsLn7uyrA.ConcreteCover) * num2;
				double num52 = 0.0;
				XYZ xYZ18;
				XYZ xYZ19;
				XYZ xYZ22;
				if (!item)
				{
					string s2 = (beamStructuralStirrupModel_0.Diameter ?? "D6").Replace("D", "").Replace("T", "").Replace("Φ", "");
					double result5 = 6.0;
					double.TryParse(s2, out result5);
					double num53 = (result2 / 2.0 + result5 / 2.0) / 304.8;
					num52 = (xYZ9.X + xYZ10.X) / 2.0;
					double num54 = num51 / 2.0;
					double num55 = 0.0;
					xYZ18 = xYZ17 + xYZ3 * num52 + xYZ4 * (num54 - num55);
					xYZ19 = xYZ17 + xYZ3 * num52 - xYZ4 * (num54 - num55);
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
					XYZ xYZ21 = xYZ20 * num53;
					xYZ18 += xYZ21;
					xYZ19 += xYZ21;
					xYZ22 = xYZ;
				}
				else
				{
					string s3 = (beamStructuralStirrupModel_0.HDiameter ?? "D6").Replace("D", "").Replace("T", "").Replace("Φ", "");
					double result6 = 6.0;
					double.TryParse(s3, out result6);
					double num53 = (result2 / 2.0 + result6 / 2.0) / 304.8;
					double num56 = (xYZ9.Y + xYZ10.Y) / 2.0;
					double num57 = (num3 - 2.0 * iEtsLn7uyrA.ConcreteCover) * num2 / 2.0;
					double num58 = 0.0;
					xYZ18 = xYZ17 + xYZ3 * (0.0 - num57 + num58) + xYZ4 * num56;
					xYZ19 = xYZ17 + xYZ3 * (num57 - num58) + xYZ4 * num56;
					XYZ xYZ23 = xYZ4 * ((num56 <= 0.0) ? num53 : (0.0 - num53));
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
					XYZ xYZ26 = (xYZ19 - xYZ18).Normalize();
					XYZ xYZ27 = xYZ26.CrossProduct(xYZ22);
					if (!xYZ27.IsZeroLength())
					{
						xYZ27 = xYZ27.Normalize();
					}
					double num59 = xYZ27.DotProduct(xYZ25);
					bool flag4;
					XYZ xyz_2 = ((!(flag4 = num59 < 0.0)) ? xYZ18 : xYZ19);
					XYZ xyz_3 = ((!flag4) ? xYZ19 : xYZ18);
					try
					{
						string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
						if (!Directory.Exists(text2))
						{
							Directory.CreateDirectory(text2);
						}
						string path = Path.Combine(text2, "CLink_HookDebug.log");
						string contents = $"{DateTime.Now:HH:mm:ss} [Main] isH={item} dir=({xYZ.X:F3},{xYZ.Y:F3},{xYZ.Z:F3}) tangent=({xYZ26.X:F3},{xYZ26.Y:F3},{xYZ26.Z:F3}) rightDir=({xYZ27.X:F3},{xYZ27.Y:F3},{xYZ27.Z:F3}) toBarDir=({xYZ25.X:F3},{xYZ25.Y:F3},{xYZ25.Z:F3}) dot={num59:F4} needSwap={flag4}\n";
						File.AppendAllText(path, contents, Encoding.UTF8);
					}
					catch
					{
					}
					List<Curve> list8 = new List<Curve>();
					iEtsLn7uyrA.TakskTbj96l(list8, xyz_2, xyz_3);
					RebarBarType rebarBarType2 = rebarBarType;
					RebarHookType rebarHookType2 = rebarHookType;
					double num60 = item7;
					double num61 = num50;
					if (item)
					{
						string s4 = (beamStructuralStirrupModel_0.HDiameter ?? "D6").Replace("D", "").Replace("T", "").Replace("Φ", "");
						double result7 = 6.0;
						double.TryParse(s4, out result7);
						double vTJ3LtOOGrk = result7 / 304.8;
						RebarBarType rebarBarType3 = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - vTJ3LtOOGrk) < 0.0001);
						if (rebarBarType3 != null)
						{
							rebarBarType2 = rebarBarType3;
						}
						if (beamStructuralStirrupModel_0.HSelectedHook != null)
						{
							rebarHookType2 = beamStructuralStirrupModel_0.HSelectedHook;
						}
						num60 = beamStructuralStirrupModel_0.HSpacing;
						num61 = num50;
					}
					try
					{
						Rebar rebar = null;
						if (rebarHookType2 == null)
						{
							rebarHookType2 = iEtsLn7uyrA.SelectedOpenStirrupHook ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault();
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
						double arrayLength = num61 * num2;
						double num62 = num60 * num2;
						if (!(num62 >= 0.001))
						{
							num62 = 0.5;
						}
						bool barsOnNormalSide = true;
						XYZ normal = shapeDrivenAccessor.Normal;
						if (!normal.IsZeroLength())
						{
							barsOnNormalSide = xYZ.DotProduct(normal) >= 0.0;
						}
						shapeDrivenAccessor.SetLayoutAsMaximumSpacing(num62, arrayLength, barsOnNormalSide, includeFirstBar: true, includeLastBar: true);
						iEtsLn7uyrA.Kgtsk63BMBM(rebar, beamElement, beamStructuralStirrupModel_0);
						iEtsLn7uyrA.PblsAHpuoPD(rebar);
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
				double num63 = num26 / 2.0 + (result2 / 2.0 + result8 / 2.0) * num2;
				double num64 = Math.Max(25.0 * num2, num63 - result8 / 2.0 * num2);
				double num65 = Math.Max(25.0 * num2, num51 / 2.0 - result8 / 2.0 * num2);
				XYZ xYZ28 = xYZ17 + xYZ3 * num52 + xYZ4 * num65;
				XYZ xYZ29 = xYZ17 + xYZ3 * num52 - xYZ4 * num65;
				XYZ xYZ30 = xYZ28 - xYZ3 * num64;
				XYZ xYZ31 = xYZ28 + xYZ3 * num64;
				XYZ xYZ32 = xYZ29 - xYZ3 * num64;
				XYZ xYZ33 = xYZ29 + xYZ3 * num64;
				List<Curve> list9 = new List<Curve>();
				iEtsLn7uyrA.TakskTbj96l(list9, xYZ30, xYZ32);
				iEtsLn7uyrA.TakskTbj96l(list9, xYZ32, xYZ33);
				iEtsLn7uyrA.TakskTbj96l(list9, xYZ33, xYZ31);
				iEtsLn7uyrA.TakskTbj96l(list9, xYZ31, xYZ30);
				RebarBarType barType = rebarBarType;
				double num66 = item7;
				double num67 = num50;
				try
				{
					Rebar rebar2 = null;
					RebarShape rebarShape2 = null;
					RebarSetModel rebarSetModel4 = iEtsLn7uyrA.Model.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == beamStructuralStirrupModel_0.SpanIndex) ?? iEtsLn7uyrA.Model.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
					if (rebarSetModel4?.SelectedShape != null)
					{
						rebarShape2 = rebarSetModel4.SelectedShape;
					}
					object obj7 = beamStructuralStirrupModel_0.SelectedHook;
					if (obj7 == null)
					{
						obj7 = iEtsLn7uyrA.SelectedClosedStirrupHook;
						if (obj7 == null)
						{
							if (rebarSetModel4 != null)
							{
								obj7 = rebarSetModel4.SelectedHook;
								if (obj7 != null)
								{
									goto IL_173a;
								}
							}
							else
							{
								obj7 = null;
							}
							if (rebarSetModel4 != null)
							{
								obj7 = rebarSetModel4.SelectedHookStart;
								if (obj7 != null)
								{
									goto IL_173a;
								}
							}
							else
							{
								obj7 = null;
							}
							obj7 = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
						}
					}
					goto IL_173a;
					IL_173a:
					RebarHookType rebarHookType3 = (RebarHookType)obj7;
					rebar2 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, barType, rebarHookType3, rebarHookType3, beamElement, xYZ, list9, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar2 != null && rebarShape2 != null)
					{
						try
						{
							RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar2.GetShapeDrivenAccessor();
							XYZ xYZ34;
							double num68;
							double num69;
							Parameter parameter;
							Parameter parameter2;
							Parameter parameter3;
							Parameter parameter4;
							int num70;
							double num71;
							if (shapeDrivenAccessor2 != null)
							{
								xYZ34 = xYZ17 + xYZ3 * num52;
								shapeDrivenAccessor2.SetRebarShapeId(rebarShape2.Id);
								num68 = num63 * 2.0;
								num69 = num51;
								parameter = rebar2.LookupParameter("A");
								parameter2 = rebar2.LookupParameter("B");
								parameter3 = rebar2.LookupParameter("C");
								parameter4 = rebar2.LookupParameter("D");
								Parameter parameter5 = rebar2.LookupParameter("E");
								if (parameter5 == null)
								{
									if (parameter == null || parameter2 == null)
									{
										num70 = 0;
									}
									else
									{
										num70 = ((Math.Abs(parameter.AsDouble() - num69) < Math.Abs(parameter.AsDouble() - num68)) ? 1 : 0);
										if (num70 != 0)
										{
											num71 = num69;
											goto IL_18f9;
										}
									}
									num71 = num68;
									goto IL_18f9;
								}
								if (parameter2 != null && !parameter2.IsReadOnly)
								{
									parameter2.Set(num69);
								}
								if (parameter4 != null && !parameter4.IsReadOnly)
								{
									parameter4.Set(num69);
								}
								if (parameter3 != null && !parameter3.IsReadOnly)
								{
									parameter3.Set(num68);
								}
								if (!parameter5.IsReadOnly)
								{
									parameter5.Set(num68);
								}
								goto IL_1920;
							}
							goto end_IL_185b;
							IL_1920:
							document_1.Regenerate();
							BoundingBoxXYZ boundingBoxXYZ2 = ((Element)rebar2).get_BoundingBox((View)null);
							if (boundingBoxXYZ2 != null)
							{
								XYZ xYZ35 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) * 0.5;
								XYZ xYZ36 = xYZ34 - xYZ35;
								XYZ xYZ37 = xYZ3 * xYZ36.DotProduct(xYZ3) + xYZ4 * xYZ36.DotProduct(xYZ4);
								if (xYZ37.GetLength() > 0.001)
								{
									ElementTransformUtils.MoveElement(document_1, rebar2.Id, xYZ37);
								}
							}
							goto end_IL_185b;
							IL_18f9:
							double value = num71;
							double value2 = ((num70 == 0) ? num69 : num68);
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
							goto IL_1920;
							end_IL_185b:;
						}
						catch (Exception ex4)
						{
							RebarApiCompat.YcaeVjCEqiq("Loi set shape dai kin nhanh: " + ex4.Message);
						}
					}
					if (rebar2 != null)
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor3 = rebar2.GetShapeDrivenAccessor();
						double arrayLength2 = num67 * num2;
						double num72 = num66 * num2;
						if (!(num72 >= 0.001))
						{
							num72 = 0.5;
						}
						bool barsOnNormalSide2 = true;
						XYZ normal2 = shapeDrivenAccessor3.Normal;
						if (!normal2.IsZeroLength())
						{
							barsOnNormalSide2 = xYZ.DotProduct(normal2) >= 0.0;
						}
						shapeDrivenAccessor3.SetLayoutAsMaximumSpacing(num72, arrayLength2, barsOnNormalSide2, includeFirstBar: true, includeLastBar: true);
						iEtsLn7uyrA.Kgtsk63BMBM(rebar2, beamElement, beamStructuralStirrupModel_0);
						iEtsLn7uyrA.PblsAHpuoPD(rebar2);
					}
				}
				catch (Exception ex5)
				{
					RebarApiCompat.YcaeVjCEqiq("Loi tao dai kin nhanh: " + ex5.Message);
				}
			}
		}
		return;
		IL_06af:
		RebarSetModel rebarSetModel5 = iEtsLn7uyrA.Model.RebarSets.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.BottomMain && r.LayerIndex == 1);
		if (rebarSetModel5 == null || rebarSetModel5.Quantity <= 1)
		{
			goto IL_06d8;
		}
		num24 = rebarSetModel5.Quantity;
		string diameter2 = rebarSetModel5.Diameter;
		object obj8;
		if (diameter2 != null)
		{
			obj8 = diameter2.Replace("D", "").Replace("T", "").Replace("Φ", "");
			if (obj8 != null)
			{
				goto IL_20c1;
			}
		}
		else
		{
			obj8 = null;
		}
		obj8 = "16";
		goto IL_20c1;
		IL_1e89:
		double.TryParse((string?)obj, out result2);
		goto IL_03ac;
		IL_20c1:
		double.TryParse((string?)obj8, out result4);
		goto IL_06d8;
	}

	private void qw2sLV3H3U9(Rebar rebar_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, XYZ xyz_4, XYZ xyz_5)
	{
		if (rebar_0 == null)
		{
			return;
		}
		try
		{
			rebar_0.Document.Regenerate();
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, true, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count < 2)
			{
				return;
			}
			XYZ endPoint = centerlineCurves[0].GetEndPoint(0);
			XYZ endPoint2 = centerlineCurves[centerlineCurves.Count - 1].GetEndPoint(1);
			double num = Math.Max(xyz_0.DotProduct(xyz_5), xyz_1.DotProduct(xyz_5));
			double num2 = Math.Min(xyz_0.DotProduct(xyz_4), xyz_3.DotProduct(xyz_4));
			double num3 = Math.Max(xyz_1.DotProduct(xyz_4), xyz_2.DotProduct(xyz_4));
			double num4 = endPoint.DotProduct(xyz_5);
			double num5 = endPoint2.DotProduct(xyz_5);
			double num6 = endPoint.DotProduct(xyz_4);
			double num7 = endPoint2.DotProduct(xyz_4);
			double num8 = 0.05;
			bool flag = !(num4 <= num + num8) || num6 < num2 - num8 || num6 > num3 + num8;
			bool flag2 = !(num5 <= num + num8) || num7 < num2 - num8 || num7 > num3 + num8;
			if (!(flag | flag2))
			{
				return;
			}
			RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
			if (shapeDrivenAccessor == null)
			{
				return;
			}
			Type type = shapeDrivenAccessor.GetType();
			MethodInfo methodInfo = type.GetMethod("GetHookOrientation") ?? type.GetMethod("GetTerminationOrientation");
			MethodInfo methodInfo2 = type.GetMethod("SetHookOrientation") ?? type.GetMethod("SetTerminationOrientation");
			if (methodInfo != null && methodInfo2 != null)
			{
				Type parameterType = methodInfo2.GetParameters()[1].ParameterType;
				object obj = Enum.Parse(parameterType, "Left");
				object obj2 = Enum.Parse(parameterType, "Right");
				if (flag)
				{
					object obj3 = ((methodInfo.Invoke(shapeDrivenAccessor, new object[1] { 0 })?.ToString() == "Right") ? obj : obj2);
					methodInfo2.Invoke(shapeDrivenAccessor, new object[2] { 0, obj3 });
				}
				if (flag2)
				{
					object obj4 = ((!(methodInfo.Invoke(shapeDrivenAccessor, new object[1] { 1 })?.ToString() == "Right")) ? obj2 : obj);
					methodInfo2.Invoke(shapeDrivenAccessor, new object[2] { 1, obj4 });
				}
			}
		}
		catch (Exception ex)
		{
			RebarApiCompat.YcaeVjCEqiq("AuditAndCorrectClosedStirrupHooks error: " + ex.Message);
		}
	}

	internal static bool jYRVvdwHIKLQ73C826VM()
	{
		return Hw9wa8wHfAVu5esNQEBm == null;
	}
}
