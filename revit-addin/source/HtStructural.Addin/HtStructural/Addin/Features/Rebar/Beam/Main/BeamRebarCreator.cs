using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class BeamRebarCreator
{
	private class cDPbS7Rt1BoYGAb70LoF
	{
		[CompilerGenerated]
		private int er5Rt73ahf6;

		[CompilerGenerated]
		private BeamSpanModel PieRtOr4QxU;

		[CompilerGenerated]
		private Curve atVRtq8B74v;

		[CompilerGenerated]
		private double flpRtgH4fty;

		[CompilerGenerated]
		private double oTJRtaqQilq;

		[CompilerGenerated]
		private double BcmRtKDxnLE;

		[CompilerGenerated]
		private double XLoRtEqrwJu;

		[CompilerGenerated]
		private double kIeRt4dmL2e;

		private static object aIUKC92Inn5RC3OV07j4;

		public int SpanIndex
		{
			[CompilerGenerated]
			get
			{
				return er5Rt73ahf6;
			}
			[CompilerGenerated]
			set
			{
				er5Rt73ahf6 = value;
			}
		}

		public BeamSpanModel Span
		{
			[CompilerGenerated]
			get
			{
				return PieRtOr4QxU;
			}
			[CompilerGenerated]
			set
			{
				PieRtOr4QxU = value;
			}
		}

		public Curve CurveFt
		{
			[CompilerGenerated]
			get
			{
				return atVRtq8B74v;
			}
			[CompilerGenerated]
			set
			{
				atVRtq8B74v = value;
			}
		}

		public double StartStationFt
		{
			[CompilerGenerated]
			get
			{
				return flpRtgH4fty;
			}
			[CompilerGenerated]
			set
			{
				flpRtgH4fty = value;
			}
		}

		public double EndStationFt
		{
			[CompilerGenerated]
			get
			{
				return oTJRtaqQilq;
			}
			[CompilerGenerated]
			set
			{
				oTJRtaqQilq = value;
			}
		}

		public double LengthFt
		{
			[CompilerGenerated]
			get
			{
				return BcmRtKDxnLE;
			}
			[CompilerGenerated]
			set
			{
				BcmRtKDxnLE = value;
			}
		}

		public double TopZFt
		{
			[CompilerGenerated]
			get
			{
				return XLoRtEqrwJu;
			}
			[CompilerGenerated]
			set
			{
				XLoRtEqrwJu = value;
			}
		}

		public double BotZFt
		{
			[CompilerGenerated]
			get
			{
				return kIeRt4dmL2e;
			}
			[CompilerGenerated]
			set
			{
				kIeRt4dmL2e = value;
			}
		}

		internal static bool U1TFXy2IsHyoV0u87O5F()
		{
			return aIUKC92Inn5RC3OV07j4 == null;
		}
	}

	private readonly BeamDetailingViewModel Gg4e9XUkOPp;

	private Element IQVe90ovkCW;

	internal static object WN1qBiQ9O0U36yowxGmp;

	public BeamRebarCreator(BeamDetailingViewModel beamDetailingViewModel_1)
	{
		Gg4e9XUkOPp = beamDetailingViewModel_1;
	}

	public int BIDe9VwWlnU(Document document_0, BeamGroupModel beamGroupModel_0)
	{
		if (document_0 == null || Gg4e9XUkOPp?.Model?.Spans == null || Gg4e9XUkOPp.Model.Spans.Count == 0)
		{
			return 0;
		}
		List<BeamSpanModel> spans = Gg4e9XUkOPp.Model.Spans;
		List<cDPbS7Rt1BoYGAb70LoF> list = y1re9nPf7bi(spans, out var double_, out var double_2);
		if (list.Count != 0 && double_2 > 0.1)
		{
			bool bool_ = (beamGroupModel_0 != null && beamGroupModel_0.IsSpline) || spans.Any((BeamSpanModel s) => s?.IsSpline ?? false);
			Element element_ = spans.FirstOrDefault((BeamSpanModel s) => s?.BeamElement != null)?.BeamElement;
			int num = 0;
			bool flag = false;
			double num2 = ((Gg4e9XUkOPp.ConcreteCover <= 5.0) ? 25.0 : Gg4e9XUkOPp.ConcreteCover);
			double num3 = ((Gg4e9XUkOPp.StirrupDiameter <= 2.0) ? 8.0 : Gg4e9XUkOPp.StirrupDiameter);
			if (Gg4e9XUkOPp.Model.RebarSets != null)
			{
				foreach (RebarSetModel dIXRz6GLBI9 in Gg4e9XUkOPp.Model.RebarSets)
				{
					if (dIXRz6GLBI9 == null)
					{
						continue;
					}
					BeamDetailingViewModel.L5oKPi3SNEdEqOu53wY0 l5oKPi3SNEdEqOu53wY = Gg4e9XUkOPp.RebarTypeCheckList?.FirstOrDefault((BeamDetailingViewModel.L5oKPi3SNEdEqOu53wY0 c) => c.Type == dIXRz6GLBI9.Type);
					if (l5oKPi3SNEdEqOu53wY != null && !l5oKPi3SNEdEqOu53wY.IsChecked)
					{
						continue;
					}
					double double_3 = Wgge96lIEAJ(dIXRz6GLBI9.Diameter, (dIXRz6GLBI9.Type != BeamRebarType.Stirrup) ? 20.0 : 8.0);
					RebarBarType rebarBarType = gKle9rD0QgC(document_0, dIXRz6GLBI9.Diameter, double_3);
					if (rebarBarType == null)
					{
						continue;
					}
					try
					{
						if (dIXRz6GLBI9.Type != BeamRebarType.Stirrup)
						{
							if (dIXRz6GLBI9.Type == BeamRebarType.TopMain || dIXRz6GLBI9.Type == BeamRebarType.BottomMain)
							{
								num += us2e9LgX1kh(document_0, dIXRz6GLBI9, rebarBarType, double_3, num2, num3, bool_, spans, list, double_, double_2, element_);
							}
							else if (dIXRz6GLBI9.Type != BeamRebarType.TopAdd)
							{
								if (dIXRz6GLBI9.Type != BeamRebarType.BottomAdd)
								{
									if (dIXRz6GLBI9.Type == BeamRebarType.SideBar)
									{
										num += NDve9etFGtv(document_0, dIXRz6GLBI9, rebarBarType, double_3, num2, num3, bool_, spans, list, double_, double_2, element_);
										if (!string.IsNullOrWhiteSpace(Gg4e9XUkOPp.SideBarTieDiameter) && Gg4e9XUkOPp.SideBarTieSpacing > 10.0)
										{
											num += ytoe9l1mTsx(document_0, dIXRz6GLBI9, double_3, num2, num3, spans, list, double_, element_);
										}
									}
								}
								else
								{
									num += FKBe9ihAm75(document_0, dIXRz6GLBI9, rebarBarType, double_3, num2, num3, bool_, spans, list, double_, double_2, element_);
								}
							}
							else
							{
								num += orPe9CTIFKO(document_0, dIXRz6GLBI9, rebarBarType, double_3, num2, num3, bool_, spans, list, double_, double_2, element_);
							}
						}
						else
						{
							num += bPLe99HSY5G(document_0, dIXRz6GLBI9, rebarBarType, double_3, num2, spans, list, double_, element_);
							if (Gg4e9XUkOPp.EnableHangerStirrups && Gg4e9XUkOPp.Model.SecondaryBeams != null && Gg4e9XUkOPp.Model.SecondaryBeams.Count > 0 && !flag)
							{
								num += kjZe9x81yQZ(document_0, rebarBarType, double_3, num2, spans, list, double_, double_2, element_);
								flag = true;
							}
						}
					}
					catch (Exception ex)
					{
						Gg4e9XUkOPp.Log($"Warning curved rebar ({dIXRz6GLBI9.Type}): {ex.Message}");
					}
				}
			}
			ObservableCollection<BeamStructuralStirrupModel> observableCollection = ((beamGroupModel_0?.StructuralStirrupList != null && beamGroupModel_0.StructuralStirrupList.Count > 0) ? beamGroupModel_0.StructuralStirrupList : Gg4e9XUkOPp.Model?.StructuralStirrupList);
			if (observableCollection != null && observableCollection.Count > 0 && (Gg4e9XUkOPp.CreateStructuralStirrup || observableCollection.Any((BeamStructuralStirrupModel s) =>
			{
				if (s == null)
				{
					return false;
				}
				return (s.VerticalIndicesList != null && s.VerticalIndicesList.Count > 0) || (s.VerticalClosedRanges != null && s.VerticalClosedRanges.Count > 0) || (s.HorizontalIndicesList != null && s.HorizontalIndicesList.Count > 0) || (s.DefinedPairs != null && s.DefinedPairs.Count > 0);
			})))
			{
				foreach (BeamStructuralStirrupModel item in observableCollection)
				{
					if (item != null)
					{
						try
						{
							num += Qrce9M8EhEa(document_0, item, num2, num3, spans, list, double_, element_);
						}
						catch (Exception ex2)
						{
							Gg4e9XUkOPp.Log($"Warning curved structural stirrup (Span {item.SpanIndex + 1}): {ex2.Message}");
						}
					}
				}
			}
			return num;
		}
		return 0;
	}

	private List<cDPbS7Rt1BoYGAb70LoF> y1re9nPf7bi(List<BeamSpanModel> list_0, out double[] double_0, out double double_1)
	{
		List<cDPbS7Rt1BoYGAb70LoF> list = new List<cDPbS7Rt1BoYGAb70LoF>();
		int count = list_0.Count;
		double_0 = new double[count + 1];
		double num = 0.0;
		for (int i = 0; i < count; i++)
		{
			double_0[i] = num;
			BeamSpanModel beamSpanModel = list_0[i];
			if (beamSpanModel == null)
			{
				continue;
			}
			double num2 = 0.0;
			try
			{
				num2 = Gg4e9XUkOPp.YCaskZcpLrQ(beamSpanModel);
			}
			catch
			{
			}
			double num3 = Math.Max(0.4, ((beamSpanModel.Height <= 10.0) ? 500.0 : beamSpanModel.Height) / 304.8);
			double botZFt = num2 - num3;
			List<Curve> list2 = new List<Curve>();
			if (beamSpanModel.SpanCenterlineCurvesFt == null || beamSpanModel.SpanCenterlineCurvesFt.Count <= 0)
			{
				if (!(beamSpanModel.BeamElement?.Location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
				{
					if (beamSpanModel.StartPoint != null && beamSpanModel.EndPoint != null && beamSpanModel.StartPoint.DistanceTo(beamSpanModel.EndPoint) > 0.05)
					{
						list2.Add(Line.CreateBound(beamSpanModel.StartPoint, beamSpanModel.EndPoint));
					}
				}
				else
				{
					list2.AddRange(BeamChainGroupingHelper.VsusUPpvijX(locationCurve.Curve));
				}
			}
			else
			{
				list2.AddRange(beamSpanModel.SpanCenterlineCurvesFt.Where((Curve c) => c != null && c.Length > 0.02));
			}
			double num4 = list2.Sum((Curve c) => c.Length);
			double num5 = Math.Max(0.2, ((beamSpanModel.Length <= 10.0) ? (num4 * 304.8) : beamSpanModel.Length) / 304.8);
			double num6 = ((num4 <= 0.0001) ? 1.0 : (num5 / num4));
			foreach (Curve item in list2)
			{
				double num7 = item.Length * num6;
				list.Add(new cDPbS7Rt1BoYGAb70LoF
				{
					SpanIndex = i,
					Span = beamSpanModel,
					CurveFt = item,
					StartStationFt = num,
					EndStationFt = num + num7,
					LengthFt = num7,
					TopZFt = num2,
					BotZFt = botZFt
				});
				num += num7;
			}
		}
		double_0[count] = num;
		double_1 = num;
		return list;
	}

	private static void qbLe9sf2Vwb(List<cDPbS7Rt1BoYGAb70LoF> list_0, double double_0, out XYZ xyz_0, out XYZ xyz_1, out XYZ xyz_2, out cDPbS7Rt1BoYGAb70LoF cDPbS7Rt1BoYGAb70LoF_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			xyz_0 = XYZ.Zero;
			xyz_1 = XYZ.BasisX;
			xyz_2 = XYZ.BasisY;
			cDPbS7Rt1BoYGAb70LoF_0 = null;
			return;
		}
		double endStationFt = list_0[list_0.Count - 1].EndStationFt;
		double num = Math.Max(0.0, Math.Min(endStationFt, double_0));
		cDPbS7Rt1BoYGAb70LoF_0 = list_0[list_0.Count - 1];
		foreach (cDPbS7Rt1BoYGAb70LoF item in list_0)
		{
			if (!(num > item.EndStationFt + 1E-05))
			{
				cDPbS7Rt1BoYGAb70LoF_0 = item;
				break;
			}
		}
		double parameter = ((cDPbS7Rt1BoYGAb70LoF_0.LengthFt <= 1E-06) ? 0.0 : Math.Max(0.0, Math.Min(1.0, (num - cDPbS7Rt1BoYGAb70LoF_0.StartStationFt) / cDPbS7Rt1BoYGAb70LoF_0.LengthFt)));
		XYZ xYZ = cDPbS7Rt1BoYGAb70LoF_0.CurveFt.Evaluate(parameter, normalized: true);
		Transform transform = cDPbS7Rt1BoYGAb70LoF_0.CurveFt.ComputeDerivatives(parameter, normalized: true);
		XYZ xYZ2 = new XYZ(transform.BasisX.X, transform.BasisX.Y, 0.0);
		xyz_1 = ((xYZ2.GetLength() <= 1E-06) ? XYZ.BasisX : xYZ2.Normalize());
		xyz_2 = new XYZ(0.0 - xyz_1.Y, xyz_1.X, 0.0);
		xyz_0 = new XYZ(xYZ.X, xYZ.Y, 0.0);
		if (double_0 >= 0.0)
		{
			if (!(double_0 <= endStationFt))
			{
				xyz_0 += xyz_1 * (double_0 - endStationFt);
			}
		}
		else
		{
			xyz_0 += xyz_1 * double_0;
		}
	}

	private static XYZ uH7e9HClB8T(List<cDPbS7Rt1BoYGAb70LoF> list_0, double double_0, double double_1, double double_2)
	{
		qbLe9sf2Vwb(list_0, double_0, out var xyz_, out var _, out var xyz_3, out var _);
		return new XYZ(xyz_.X + xyz_3.X * double_1, xyz_.Y + xyz_3.Y * double_1, double_2);
	}

	private static List<Curve> uAee9Uj04YV(List<cDPbS7Rt1BoYGAb70LoF> list_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, bool bool_0, bool bool_1)
	{
		List<Curve> list = new List<Curve>();
		if (double_1 > double_0 + 0.05)
		{
			double num = double_1 - double_0;
			double num2 = ((!bool_1) ? 14.0 : 4.5);
			int num3 = Math.Max(1, (int)Math.Ceiling(num / num2));
			double num4 = num / (double)num3;
			XYZ xYZ = uH7e9HClB8T(list_0, double_0, double_2, double_3);
			if (!(double_4 <= 0.05))
			{
				XYZ xYZ2 = new XYZ(xYZ.X, xYZ.Y, xYZ.Z + ((!bool_0) ? (0.0 - double_4) : double_4));
				if (xYZ2.DistanceTo(xYZ) > 0.02)
				{
					list.Add(Line.CreateBound(xYZ2, xYZ));
				}
			}
			XYZ xYZ3 = xYZ;
			for (int i = 0; i < num3; i++)
			{
				double num5 = double_0 + (double)i * num4;
				double num6 = ((i != num3 - 1) ? (double_0 + (double)(i + 1) * num4) : double_1);
				double double_6 = 0.5 * (num5 + num6);
				XYZ xYZ4 = uH7e9HClB8T(list_0, double_6, double_2, double_3);
				XYZ xYZ5 = uH7e9HClB8T(list_0, num6, double_2, double_3);
				if (!(xYZ3.DistanceTo(xYZ5) > 0.02))
				{
					continue;
				}
				Curve curve = null;
				try
				{
					XYZ source = (xYZ5 - xYZ3).Normalize();
					if ((xYZ4 - xYZ3).CrossProduct(source).GetLength() > 0.003)
					{
						curve = Arc.Create(xYZ3, xYZ5, xYZ4);
					}
				}
				catch
				{
					curve = null;
				}
				if (curve == null)
				{
					curve = Line.CreateBound(xYZ3, xYZ5);
				}
				list.Add(curve);
				xYZ3 = xYZ5;
			}
			if (double_5 > 0.05)
			{
				XYZ xYZ6 = new XYZ(xYZ3.X, xYZ3.Y, xYZ3.Z + ((!bool_0) ? (0.0 - double_5) : double_5));
				if (xYZ3.DistanceTo(xYZ6) > 0.02)
				{
					list.Add(Line.CreateBound(xYZ3, xYZ6));
				}
			}
			return list;
		}
		return list;
	}

	private int us2e9LgX1kh(Document document_0, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_0, double double_1, double double_2, bool bool_0, List<BeamSpanModel> list_0, List<cDPbS7Rt1BoYGAb70LoF> list_1, double[] double_3, double double_4, Element element_1)
	{
		double num = 0.0032808398950131233;
		bool flag = rebarSetModel_0.Type == BeamRebarType.BottomMain;
		int kiORz0QlqBJ = Math.Max(0, Math.Min(list_0.Count - 1, rebarSetModel_0.StartSupportIndex));
		int num2 = Math.Max(kiORz0QlqBJ + 1, Math.Min(list_0.Count, rebarSetModel_0.EndSupportIndex));
		BeamSpanModel beamSpanModel = list_0[kiORz0QlqBJ];
		BeamSpanModel beamSpanModel2 = list_0[num2 - 1];
		double double_5 = ((beamSpanModel.Width <= 10.0) ? 300.0 : beamSpanModel.Width);
		double num3 = ((beamSpanModel.Height <= 10.0) ? 500.0 : beamSpanModel.Height);
		double num4 = 0.5 * beamSpanModel.LeftSupportWidth * num;
		double num5 = 0.5 * beamSpanModel2.RightSupportWidth * num;
		double num6 = double_3[kiORz0QlqBJ] + num4;
		double num7 = double_3[num2] - num5;
		double num8 = Math.Max(0.0, beamSpanModel.LeftSupportWidth - double_1);
		double num9 = Math.Max(0.0, beamSpanModel2.RightSupportWidth - double_1);
		double num10 = ((rebarSetModel_0.AnchorLeft <= 1.0) ? num8 : Math.Min(num8, Math.Max(0.0, rebarSetModel_0.AnchorLeft - rebarSetModel_0.AnchorXLeft)));
		double num11 = ((rebarSetModel_0.AnchorRight <= 1.0) ? num9 : Math.Min(num9, Math.Max(0.0, rebarSetModel_0.AnchorRight - rebarSetModel_0.AnchorXRight)));
		double num12 = ((beamSpanModel.LeftSupportWidth <= double_1) ? (double_3[kiORz0QlqBJ] + double_1 * num) : (num6 - num10 * num));
		double num13 = ((beamSpanModel2.RightSupportWidth <= double_1) ? (double_3[num2] - double_1 * num) : (num7 + num11 * num));
		double num14;
		if (rebarSetModel_0.AnchorXLeft <= 1.0)
		{
			num14 = ((!(rebarSetModel_0.AnchorLeft > 1.0) && kiORz0QlqBJ == 0) ? Math.Max(150.0, num3 - 2.0 * double_1 - 2.0 * double_2 - 2.0 * double_0) : 0.0);
		}
		else
		{
			num14 = rebarSetModel_0.AnchorXLeft;
		}
		double num15;
		if (rebarSetModel_0.AnchorXRight <= 1.0)
		{
			num15 = ((!(rebarSetModel_0.AnchorRight > 1.0) && num2 == list_0.Count) ? Math.Max(150.0, num3 - 2.0 * double_1 - 2.0 * double_2 - 2.0 * double_0) : 0.0);
		}
		else
		{
			num15 = rebarSetModel_0.AnchorXRight;
		}
		double num16 = num14 * num;
		double num17 = num15 * num;
		double num18 = list_1.FirstOrDefault((cDPbS7Rt1BoYGAb70LoF c) => c.SpanIndex == kiORz0QlqBJ)?.TopZFt ?? 0.0;
		double num19 = list_1.FirstOrDefault((cDPbS7Rt1BoYGAb70LoF c) => c.SpanIndex == kiORz0QlqBJ)?.BotZFt ?? ((0.0 - num3) * num);
		double num20 = (double)(Math.Max(1, rebarSetModel_0.LayerIndex) - 1) * (double_0 + 25.0);
		double num21 = (double_1 + double_2 + 0.5 * double_0 + num20) * num;
		double double_6 = ((!flag) ? (num18 - num21) : (num19 + num21));
		int int_ = Math.Max(2, rebarSetModel_0.Quantity);
		List<double> list = qude9PWlSCs(double_5, double_1, double_2, double_0, int_);
		double num22 = 11700.0 * num;
		double num23 = 40.0 * double_0 * num;
		double num24 = num13 - num12;
		List<(double, double, double, double)> list2 = new List<(double, double, double, double)>();
		if (num24 + num16 + num17 > num22)
		{
			double num25 = num12;
			bool flag2 = true;
			while (num25 < num13 - 0.1)
			{
				double num26 = ((!flag2) ? 0.0 : num16);
				double num27 = num22 - num26;
				if (num25 + num27 + num17 < num13)
				{
					double num28 = num25 + num27;
					list2.Add((num25, num28, num26, 0.0));
					num25 = num28 - num23;
					flag2 = false;
					continue;
				}
				list2.Add((num25, num13, num26, num17));
				break;
			}
		}
		else
		{
			list2.Add((num12, num13, num16, num17));
		}
		int num29 = 0;
		Element element_2 = beamSpanModel.BeamElement ?? element_1;
		foreach (var item in list2)
		{
			List<IList<Curve>> list3 = new List<IList<Curve>>();
			foreach (double item2 in list)
			{
				List<Curve> list4 = uAee9Uj04YV(list_1, item.Item1, item.Item2, item2, double_6, item.Item3, item.Item4, flag, bool_0);
				if (list4.Count > 0)
				{
					list3.Add(list4);
				}
			}
			if (list3.Count > 0)
			{
				num29 += FoFe9Rvk94u(document_0, rebarBarType_0, element_2, list3, RebarStyle.Standard, rebarSetModel_0);
			}
		}
		return num29;
	}

	private int orPe9CTIFKO(Document document_0, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_0, double double_1, double double_2, bool bool_0, List<BeamSpanModel> list_0, List<cDPbS7Rt1BoYGAb70LoF> list_1, double[] double_3, double double_4, Element element_1)
	{
		double num = 0.0032808398950131233;
		int num2 = Math.Max(0, Math.Min(list_0.Count, rebarSetModel_0.StartSupportIndex));
		BeamSpanModel beamSpanModel = ((num2 <= 0) ? null : list_0[num2 - 1]);
		BeamSpanModel beamSpanModel2 = ((num2 >= list_0.Count) ? null : list_0[num2]);
		BeamSpanModel q7eRtkb1Q6j = beamSpanModel2 ?? beamSpanModel;
		if (q7eRtkb1Q6j == null)
		{
			return 0;
		}
		double double_5 = ((q7eRtkb1Q6j.Width <= 10.0) ? 300.0 : q7eRtkb1Q6j.Width);
		double num3 = ((q7eRtkb1Q6j.Height <= 10.0) ? 500.0 : q7eRtkb1Q6j.Height);
		double num4 = double_3[num2];
		double num5 = ((beamSpanModel2 != null && !(beamSpanModel2.LeftSupportWidth <= 1.0)) ? beamSpanModel2.LeftSupportWidth : (beamSpanModel?.RightSupportWidth ?? 400.0));
		double num6 = 0.5 * num5 * num;
		double num7 = ((Gg4e9XUkOPp.SupportReinforcementDivisor <= 1.0) ? 4.0 : Gg4e9XUkOPp.SupportReinforcementDivisor);
		double num8 = ((Gg4e9XUkOPp.TopAddEdgeOffset <= 5.0) ? double_1 : Gg4e9XUkOPp.TopAddEdgeOffset);
		double num9 = Math.Max(0.0, num5 - num8);
		double num10;
		if (beamSpanModel == null)
		{
			num10 = 0.0;
		}
		else
		{
			num10 = ((rebarSetModel_0.AnchorLeft <= 10.0) ? (beamSpanModel.Length / num7) : rebarSetModel_0.AnchorLeft);
		}
		double num11;
		if (beamSpanModel2 == null)
		{
			num11 = 0.0;
		}
		else
		{
			num11 = ((rebarSetModel_0.AnchorRight <= 10.0) ? (beamSpanModel2.Length / num7) : rebarSetModel_0.AnchorRight);
		}
		double num12 = ((rebarSetModel_0.AnchorLeft <= 1.0) ? num9 : Math.Min(num9, Math.Max(0.0, rebarSetModel_0.AnchorLeft - rebarSetModel_0.AnchorXLeft)));
		double num13 = ((rebarSetModel_0.AnchorRight <= 1.0) ? num9 : Math.Min(num9, Math.Max(0.0, rebarSetModel_0.AnchorRight - rebarSetModel_0.AnchorXRight)));
		double double_6;
		if (beamSpanModel != null)
		{
			double_6 = Math.Max(0.0, num4 - num6 - num10 * num);
		}
		else
		{
			double_6 = ((num5 <= num8) ? (num4 + double_1 * num) : (num4 + num6 - num12 * num));
		}
		double double_7;
		if (beamSpanModel2 != null)
		{
			double_7 = Math.Min(double_4, num4 + num6 + num11 * num);
		}
		else
		{
			double_7 = ((num5 <= num8) ? (num4 - double_1 * num) : (num4 - num6 + num13 * num));
		}
		double double_8 = ((num2 != 0) ? 0.0 : (((!(rebarSetModel_0.AnchorXLeft <= 1.0)) ? rebarSetModel_0.AnchorXLeft : ((rebarSetModel_0.AnchorLeft > 1.0) ? 0.0 : Math.Max(150.0, num3 - 2.0 * double_1 - 2.0 * double_2 - 2.0 * double_0))) * num));
		double double_9 = ((num2 != list_0.Count) ? 0.0 : (((!(rebarSetModel_0.AnchorXRight <= 1.0)) ? rebarSetModel_0.AnchorXRight : ((rebarSetModel_0.AnchorRight > 1.0) ? 0.0 : Math.Max(150.0, num3 - 2.0 * double_1 - 2.0 * double_2 - 2.0 * double_0))) * num));
		double num14 = list_1.FirstOrDefault((cDPbS7Rt1BoYGAb70LoF c) => c.Span == q7eRtkb1Q6j)?.TopZFt ?? 0.0;
		double num15 = (double)(Math.Max(1, rebarSetModel_0.LayerIndex) - 1) * (double_0 + 25.0);
		double double_10 = num14 - (double_1 + double_2 + 0.5 * double_0 + num15) * num;
		int int_ = Math.Max(1, rebarSetModel_0.Quantity);
		List<double> list = qude9PWlSCs(double_5, double_1, double_2, double_0, int_);
		List<IList<Curve>> list2 = new List<IList<Curve>>();
		foreach (double item in list)
		{
			List<Curve> list3 = uAee9Uj04YV(list_1, double_6, double_7, item, double_10, double_8, double_9, bool_0: false, bool_0);
			if (list3.Count > 0)
			{
				list2.Add(list3);
			}
		}
		if (list2.Count != 0)
		{
			return FoFe9Rvk94u(document_0, rebarBarType_0, q7eRtkb1Q6j.BeamElement ?? element_1, list2, RebarStyle.Standard, rebarSetModel_0);
		}
		return 0;
	}

	private int FKBe9ihAm75(Document document_0, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_0, double double_1, double double_2, bool bool_0, List<BeamSpanModel> list_0, List<cDPbS7Rt1BoYGAb70LoF> list_1, double[] double_3, double double_4, Element element_1)
	{
		double num = 0.0032808398950131233;
		int qpyRtF6E3kQ = Math.Max(0, Math.Min(list_0.Count - 1, rebarSetModel_0.StartSupportIndex));
		BeamSpanModel beamSpanModel = list_0[qpyRtF6E3kQ];
		if (beamSpanModel == null)
		{
			return 0;
		}
		double double_5 = ((beamSpanModel.Width <= 10.0) ? 300.0 : beamSpanModel.Width);
		double num2 = ((beamSpanModel.Height <= 10.0) ? 500.0 : beamSpanModel.Height);
		double num3 = double_3[qpyRtF6E3kQ] + 0.5 * beamSpanModel.LeftSupportWidth * num;
		double num4 = double_3[qpyRtF6E3kQ + 1] - 0.5 * beamSpanModel.RightSupportWidth * num;
		double num5 = Math.Max(1.0, num4 - num3);
		double num6 = ((Gg4e9XUkOPp.MidspanReinforcementDivisor <= 1.0) ? 5.0 : Gg4e9XUkOPp.MidspanReinforcementDivisor);
		double num7 = ((rebarSetModel_0.AnchorLeft <= 10.0) ? (num5 / num6) : (rebarSetModel_0.AnchorLeft * num));
		double num8 = ((rebarSetModel_0.AnchorRight <= 10.0) ? (num5 / num6) : (rebarSetModel_0.AnchorRight * num));
		double num9 = num3 + num7;
		double num10 = num4 - num8;
		if (!(num10 > num9 + 0.2))
		{
			num9 = num3 + 0.15 * num5;
			num10 = num4 - 0.15 * num5;
		}
		double num11 = list_1.FirstOrDefault((cDPbS7Rt1BoYGAb70LoF c) => c.SpanIndex == qpyRtF6E3kQ)?.BotZFt ?? ((0.0 - num2) * num);
		double num12 = (double)(Math.Max(1, rebarSetModel_0.LayerIndex) - 1) * (double_0 + 25.0);
		double double_6 = num11 + (double_1 + double_2 + 0.5 * double_0 + num12) * num;
		int int_ = Math.Max(1, rebarSetModel_0.Quantity);
		List<double> list = qude9PWlSCs(double_5, double_1, double_2, double_0, int_);
		List<IList<Curve>> list2 = new List<IList<Curve>>();
		foreach (double item in list)
		{
			List<Curve> list3 = uAee9Uj04YV(list_1, num9, num10, item, double_6, 0.0, 0.0, bool_0: true, bool_0);
			if (list3.Count > 0)
			{
				list2.Add(list3);
			}
		}
		if (list2.Count != 0)
		{
			return FoFe9Rvk94u(document_0, rebarBarType_0, beamSpanModel.BeamElement ?? element_1, list2, RebarStyle.Standard, rebarSetModel_0);
		}
		return 0;
	}

	private int NDve9etFGtv(Document document_0, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_0, double double_1, double double_2, bool bool_0, List<BeamSpanModel> list_0, List<cDPbS7Rt1BoYGAb70LoF> list_1, double[] double_3, double double_4, Element element_1)
	{
		double num = 0.0032808398950131233;
		int Bf9RtpyIngp = Math.Max(0, Math.Min(list_0.Count - 1, rebarSetModel_0.StartSupportIndex));
		int num2 = Math.Max(Bf9RtpyIngp + 1, Math.Min(list_0.Count, (rebarSetModel_0.EndSupportIndex <= Bf9RtpyIngp) ? list_0.Count : rebarSetModel_0.EndSupportIndex));
		BeamSpanModel beamSpanModel = list_0[Bf9RtpyIngp];
		double num3 = ((beamSpanModel.Width <= 10.0) ? 300.0 : beamSpanModel.Width);
		double num4 = ((beamSpanModel.Height <= 10.0) ? 650.0 : beamSpanModel.Height);
		double num5 = list_1.FirstOrDefault((cDPbS7Rt1BoYGAb70LoF c) => c.SpanIndex == Bf9RtpyIngp)?.TopZFt ?? 0.0;
		double num6 = list_1.FirstOrDefault((cDPbS7Rt1BoYGAb70LoF c) => c.SpanIndex == Bf9RtpyIngp)?.BotZFt ?? ((0.0 - num4) * num);
		int num7 = Math.Max(2, rebarSetModel_0.Quantity);
		int num8 = Math.Max(1, num7 / 2);
		double num9 = Math.Max(0.05, (0.5 * num3 - double_1 - double_2 - 0.5 * double_0) * num);
		double double_5 = double_3[Bf9RtpyIngp];
		double double_6 = double_3[num2];
		List<IList<Curve>> list = new List<IList<Curve>>();
		for (int num10 = 1; num10 <= num8; num10++)
		{
			double double_7 = num6 + (num5 - num6) * ((double)num10 / (double)(num8 + 1));
			double[] array = new double[2] { -1.0, 1.0 };
			foreach (double num12 in array)
			{
				List<Curve> list2 = uAee9Uj04YV(list_1, double_5, double_6, num12 * num9, double_7, 0.0, 0.0, bool_0: false, bool_0);
				if (list2.Count > 0)
				{
					list.Add(list2);
				}
			}
		}
		if (list.Count != 0)
		{
			return FoFe9Rvk94u(document_0, rebarBarType_0, beamSpanModel.BeamElement ?? element_1, list, RebarStyle.Standard, rebarSetModel_0);
		}
		return 0;
	}

	private int ytoe9l1mTsx(Document document_0, RebarSetModel rebarSetModel_0, double double_0, double double_1, double double_2, List<BeamSpanModel> list_0, List<cDPbS7Rt1BoYGAb70LoF> list_1, double[] double_3, Element element_1)
	{
		double num = 0.0032808398950131233;
		double num2 = Wgge96lIEAJ(Gg4e9XUkOPp.SideBarTieDiameter, 8.0);
		RebarBarType rebarBarType = gKle9rD0QgC(document_0, Gg4e9XUkOPp.SideBarTieDiameter, num2);
		if (rebarBarType != null)
		{
			RebarHookType rebarHookType_ = cIye93TCQ3G(document_0, Gg4e9XUkOPp.SideBarTieSelectedHook ?? Gg4e9XUkOPp.SelectedOpenStirrupHook, bool_0: false);
			double double_4 = Math.Max(60.0, 10.0 * num2) * num;
			int num3 = Math.Max(0, Math.Min(list_0.Count - 1, rebarSetModel_0.StartSupportIndex));
			int num4 = Math.Max(num3 + 1, Math.Min(list_0.Count, (rebarSetModel_0.EndSupportIndex <= num3) ? list_0.Count : rebarSetModel_0.EndSupportIndex));
			int num5 = Math.Max(2, rebarSetModel_0.Quantity);
			int num6 = Math.Max(1, num5 / 2);
			double num7 = Math.Max(100.0, (Gg4e9XUkOPp.SideBarTieSpacing <= 10.0) ? 300.0 : Gg4e9XUkOPp.SideBarTieSpacing) * num;
			double double_5 = Math.Max(30.0, (Gg4e9XUkOPp.StirrupOffset <= 0.0) ? 50.0 : Gg4e9XUkOPp.StirrupOffset) * num;
			int num8 = 0;
			int ndaRzV3ZJCA;
			for (ndaRzV3ZJCA = num3; ndaRzV3ZJCA < num4 && ndaRzV3ZJCA < list_0.Count; ndaRzV3ZJCA++)
			{
				BeamSpanModel beamSpanModel = list_0[ndaRzV3ZJCA];
				if (beamSpanModel == null)
				{
					continue;
				}
				double num9 = ((beamSpanModel.Width <= 10.0) ? 300.0 : beamSpanModel.Width);
				double num10 = ((beamSpanModel.Height <= 10.0) ? 650.0 : beamSpanModel.Height);
				double num11 = double_3[ndaRzV3ZJCA] + 0.5 * beamSpanModel.LeftSupportWidth * num;
				double num12 = double_3[ndaRzV3ZJCA + 1] - 0.5 * beamSpanModel.RightSupportWidth * num;
				if (num12 - num11 <= 0.4)
				{
					continue;
				}
				double num13 = list_1.FirstOrDefault((cDPbS7Rt1BoYGAb70LoF c) => c.SpanIndex == ndaRzV3ZJCA)?.TopZFt ?? 0.0;
				double num14 = list_1.FirstOrDefault((cDPbS7Rt1BoYGAb70LoF c) => c.SpanIndex == ndaRzV3ZJCA)?.BotZFt ?? ((0.0 - num10) * num);
				double double_6 = Math.Max(0.08, (0.5 * num9 - double_1 - 0.5 * num2) * num);
				double num15 = (0.5 * double_0 + 0.5 * num2) * num;
				List<double> list = i3Ie9mMoBsI(num11, num12, double_5, 0.0, num7, num7);
				if (list.Count == 0)
				{
					continue;
				}
				for (int num16 = 1; num16 <= num6; num16++)
				{
					double double_7 = num14 + (num13 - num14) * ((double)num16 / (double)(num6 + 1)) - num15;
					List<IList<Curve>> list2 = new List<IList<Curve>>();
					List<XYZ> list3 = new List<XYZ>();
					List<XYZ> list4 = new List<XYZ>();
					foreach (double item in list)
					{
						IList<Curve> list5 = llSe9TCEWGA(list_1, item, double_6, double_7, double_4, bool_0: false, out var xyz_);
						if (list5.Count > 0)
						{
							list2.Add(list5);
							list3.Add(xyz_);
							list4.Add(XYZ.BasisZ);
						}
					}
					if (list2.Count > 0)
					{
						num8 += dW8e9Z9VMmW(document_0, rebarBarType, beamSpanModel.BeamElement ?? element_1, list2, list3, list4, rebarHookType_, null, "ThepGia_Dai");
					}
				}
			}
			return num8;
		}
		return 0;
	}

	private int Qrce9M8EhEa(Document document_0, BeamStructuralStirrupModel beamStructuralStirrupModel_0, double double_0, double double_1, List<BeamSpanModel> list_0, List<cDPbS7Rt1BoYGAb70LoF> list_1, double[] double_2, Element element_1)
	{
		int LJPRzLHMnrg;
		BeamSpanModel beamSpanModel;
		double num;
		double num2;
		double num4;
		double num5;
		double num6;
		double num7;
		double num8;
		double double_3;
		double num9;
		object obj;
		if (beamStructuralStirrupModel_0 != null)
		{
			LJPRzLHMnrg = beamStructuralStirrupModel_0.SpanIndex;
			if (LJPRzLHMnrg < 0 || LJPRzLHMnrg >= list_0.Count)
			{
				return 0;
			}
			beamSpanModel = list_0[LJPRzLHMnrg];
			if (beamSpanModel != null)
			{
				num = 0.0032808398950131233;
				num2 = ((beamSpanModel.Width <= 10.0) ? 300.0 : beamSpanModel.Width);
				double num3 = ((beamSpanModel.Height <= 10.0) ? 500.0 : beamSpanModel.Height);
				num4 = double_2[LJPRzLHMnrg] + 0.5 * beamSpanModel.LeftSupportWidth * num;
				num5 = double_2[LJPRzLHMnrg + 1] - 0.5 * beamSpanModel.RightSupportWidth * num;
				num6 = num5 - num4;
				if (num6 > 0.3)
				{
					num7 = list_1.FirstOrDefault((cDPbS7Rt1BoYGAb70LoF c) => c.SpanIndex == LJPRzLHMnrg)?.TopZFt ?? 0.0;
					num8 = list_1.FirstOrDefault((cDPbS7Rt1BoYGAb70LoF c) => c.SpanIndex == LJPRzLHMnrg)?.BotZFt ?? ((0.0 - num3) * num);
					double_3 = Math.Max(30.0, (Gg4e9XUkOPp.StirrupOffset <= 0.0) ? 50.0 : Gg4e9XUkOPp.StirrupOffset) * num;
					num9 = ((Gg4e9XUkOPp.SupportZoneDivisor <= 1.0) ? 4.0 : Gg4e9XUkOPp.SupportZoneDivisor);
					BeamDetailingModel model = Gg4e9XUkOPp.Model;
					if (model != null)
					{
						ObservableCollection<RebarSetModel> rebarSets = model.RebarSets;
						if (rebarSets != null)
						{
							obj = rebarSets.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.TopMain && r.LayerIndex == 1 && r.StartSupportIndex <= LJPRzLHMnrg && r.EndSupportIndex > LJPRzLHMnrg);
							if (obj != null)
							{
								goto IL_01aa;
							}
						}
						else
						{
							obj = null;
						}
					}
					else
					{
						obj = null;
					}
					obj = Gg4e9XUkOPp.Model?.RebarSets?.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.TopMain);
					goto IL_01aa;
				}
				return 0;
			}
			return 0;
		}
		return 0;
		IL_01aa:
		RebarSetModel rebarSetModel = (RebarSetModel)obj;
		BeamDetailingModel model2 = Gg4e9XUkOPp.Model;
		object obj2;
		if (model2 != null)
		{
			ObservableCollection<RebarSetModel> rebarSets2 = model2.RebarSets;
			if (rebarSets2 != null)
			{
				obj2 = rebarSets2.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.BottomMain && r.LayerIndex == 1 && r.StartSupportIndex <= LJPRzLHMnrg && r.EndSupportIndex > LJPRzLHMnrg);
				if (obj2 != null)
				{
					goto IL_01df;
				}
			}
			else
			{
				obj2 = null;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = Gg4e9XUkOPp.Model?.RebarSets?.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.BottomMain);
		goto IL_01df;
		IL_01df:
		RebarSetModel rebarSetModel2 = (RebarSetModel)obj2;
		int val = Math.Max(2, rebarSetModel?.Quantity ?? ((Gg4e9XUkOPp.TopMainQuantity <= 0) ? 2 : Gg4e9XUkOPp.TopMainQuantity));
		int val2 = Math.Max(2, rebarSetModel2?.Quantity ?? ((Gg4e9XUkOPp.BottomMainQuantity <= 0) ? 2 : Gg4e9XUkOPp.BottomMainQuantity));
		double num10 = Wgge96lIEAJ(rebarSetModel?.Diameter, (Gg4e9XUkOPp.TopMainDiameter <= 0) ? 20.0 : ((double)Gg4e9XUkOPp.TopMainDiameter));
		double num11 = Wgge96lIEAJ(rebarSetModel2?.Diameter, (Gg4e9XUkOPp.BottomMainDiameter <= 0) ? 20.0 : ((double)Gg4e9XUkOPp.BottomMainDiameter));
		double num12 = Math.Max(num10, num11);
		int num13 = Math.Max(val, val2);
		List<double> list = qude9PWlSCs(num2, double_0, double_1, num12, num13);
		int num14 = 0;
		List<Tuple<int, int>> list2 = new List<Tuple<int, int>>();
		if (beamStructuralStirrupModel_0.VerticalClosedRanges != null && beamStructuralStirrupModel_0.VerticalClosedRanges.Count > 0)
		{
			foreach (Tuple<int, int> verticalClosedRange in beamStructuralStirrupModel_0.VerticalClosedRanges)
			{
				if (verticalClosedRange != null)
				{
					list2.Add(Tuple.Create(Math.Min(verticalClosedRange.Item1, verticalClosedRange.Item2), Math.Max(verticalClosedRange.Item1, verticalClosedRange.Item2)));
				}
			}
		}
		if (beamStructuralStirrupModel_0.VerticalIndicesList != null && beamStructuralStirrupModel_0.VerticalIndicesList.Count > 0)
		{
			if (!beamStructuralStirrupModel_0.UseClosedStirrup || beamStructuralStirrupModel_0.VerticalIndicesList.Count < 2)
			{
				foreach (int verticalIndices in beamStructuralStirrupModel_0.VerticalIndicesList)
				{
					list2.Add(Tuple.Create(verticalIndices, verticalIndices));
				}
			}
			else
			{
				for (int num15 = 0; num15 + 1 < beamStructuralStirrupModel_0.VerticalIndicesList.Count; num15 += 2)
				{
					int item = Math.Min(beamStructuralStirrupModel_0.VerticalIndicesList[num15], beamStructuralStirrupModel_0.VerticalIndicesList[num15 + 1]);
					int item2 = Math.Max(beamStructuralStirrupModel_0.VerticalIndicesList[num15], beamStructuralStirrupModel_0.VerticalIndicesList[num15 + 1]);
					list2.Add(Tuple.Create(item, item2));
				}
			}
		}
		if (list2.Count == 0 && beamStructuralStirrupModel_0.DefinedPairs != null && beamStructuralStirrupModel_0.DefinedPairs.Count > 0)
		{
			foreach (Tuple<int, int> definedPair in beamStructuralStirrupModel_0.DefinedPairs)
			{
				if (definedPair != null)
				{
					int num16 = Math.Max(0, Math.Min(num13 - 1, Math.Min(definedPair.Item1, definedPair.Item2) - 1));
					list2.Add(Tuple.Create(num16, (!beamStructuralStirrupModel_0.UseClosedStirrup) ? num16 : Math.Min(num13 - 1, num16 + 1)));
				}
			}
		}
		if (list2.Count > 0)
		{
			double num17 = Wgge96lIEAJ(beamStructuralStirrupModel_0.Diameter, 8.0);
			RebarBarType rebarBarType = gKle9rD0QgC(document_0, beamStructuralStirrupModel_0.Diameter, num17);
			if (rebarBarType != null)
			{
				double double_4 = ((beamStructuralStirrupModel_0.DistributionType == StirrupDistributionType.Uniform) ? 0.0 : Math.Max(0.5, num6 / num9));
				double num18 = Math.Max(50.0, (beamStructuralStirrupModel_0.SpacingSupport <= 10.0) ? 100.0 : beamStructuralStirrupModel_0.SpacingSupport) * num;
				double double_5 = ((beamStructuralStirrupModel_0.DistributionType == StirrupDistributionType.Uniform) ? num18 : (Math.Max(50.0, (beamStructuralStirrupModel_0.SpacingCenter <= 10.0) ? 200.0 : beamStructuralStirrupModel_0.SpacingCenter) * num));
				List<double> list3 = i3Ie9mMoBsI(num4, num5, double_3, double_4, num18, double_5);
				double double_6 = num7 - (double_0 + 0.5 * num17) * num;
				double double_7 = num8 + (double_0 + 0.5 * num17) * num;
				double num19 = Math.Max(60.0, 10.0 * num17) * num;
				foreach (Tuple<int, int> item5 in list2)
				{
					int num20 = Math.Max(0, Math.Min(list.Count - 1, item5.Item1));
					int num21 = Math.Max(0, Math.Min(list.Count - 1, item5.Item2));
					if (!beamStructuralStirrupModel_0.UseClosedStirrup && num20 == num21)
					{
						double num22 = list[num20];
						double num23 = (0.5 * num12 + 0.5 * num17) * num;
						double num24 = ((num20 == 0 && list.Count > 1) ? 1.0 : (-1.0));
						double double_8 = num22 + num24 * num23;
						List<IList<Curve>> list4 = new List<IList<Curve>>();
						List<XYZ> list5 = new List<XYZ>();
						List<XYZ> list6 = new List<XYZ>();
						foreach (double item6 in list3)
						{
							qbLe9sf2Vwb(list_1, item6, out var _, out var _, out var xyz_3, out var _);
							IList<Curve> list7 = zk0e9cnWNXi(list_1, item6, double_8, double_6, double_7, num19, bool_0: false, out var xyz_4);
							if (list7.Count > 0)
							{
								list4.Add(list7);
								list5.Add(xyz_4);
								XYZ xYZ = ((xyz_3 != null && !xyz_3.IsZeroLength()) ? xyz_3.Normalize() : XYZ.BasisY);
								list6.Add((0.0 - num24) * xYZ);
							}
						}
						if (list4.Count > 0)
						{
							RebarHookType rebarHookType_ = cIye93TCQ3G(document_0, beamStructuralStirrupModel_0.SelectedHook ?? Gg4e9XUkOPp.SelectedOpenStirrupHook, bool_0: false);
							num14 += dW8e9Z9VMmW(document_0, rebarBarType, beamSpanModel.BeamElement ?? element_1, list4, list5, list6, rebarHookType_, beamStructuralStirrupModel_0);
						}
						continue;
					}
					double num25 = list[num20];
					double num26 = list[num21];
					double double_9 = 0.5 * (num25 + num26);
					double num27 = Math.Abs(num26 - num25);
					if (!(num27 >= 0.04))
					{
						num27 = Math.Max(0.18, (num2 - 2.0 * double_0) * 0.34 * num);
					}
					double double_10 = 0.5 * num27 + (0.5 * num12 + 0.5 * num17) * num;
					List<IList<Curve>> list8 = new List<IList<Curve>>();
					List<IList<Curve>> list9 = new List<IList<Curve>>();
					List<XYZ> list10 = new List<XYZ>();
					foreach (double item7 in list3)
					{
						IList<Curve> list11 = UL4e9jawwKU(list_1, item7, double_10, double_6, double_7, double_9, out var xyz_5);
						IList<Curve> item3 = rR5e9NjYP5l(list_1, item7, double_10, double_6, double_7, double_9, num19);
						if (list11.Count == 4)
						{
							list8.Add(list11);
							list9.Add(item3);
							list10.Add(xyz_5);
						}
					}
					if (list8.Count > 0)
					{
						RebarHookType rebarHookType = cIye93TCQ3G(document_0, beamStructuralStirrupModel_0.SelectedHook ?? Gg4e9XUkOPp.SelectedClosedStirrupHook, bool_0: true);
						num14 += FoFe9Rvk94u(document_0, rebarBarType, beamSpanModel.BeamElement ?? element_1, list8, RebarStyle.StirrupTie, null, beamStructuralStirrupModel_0, null, rebarHookType, rebarHookType, bool_0: true, list10, list9);
					}
				}
			}
		}
		if (beamStructuralStirrupModel_0.HorizontalIndicesList != null && beamStructuralStirrupModel_0.HorizontalIndicesList.Count > 0)
		{
			double num28 = Wgge96lIEAJ(beamStructuralStirrupModel_0.HDiameter, 8.0);
			RebarBarType rebarBarType2 = gKle9rD0QgC(document_0, beamStructuralStirrupModel_0.HDiameter, num28);
			if (rebarBarType2 != null)
			{
				double num29 = Math.Max(80.0, (beamStructuralStirrupModel_0.HSpacing <= 10.0) ? 250.0 : beamStructuralStirrupModel_0.HSpacing) * num;
				List<double> list12 = i3Ie9mMoBsI(num4, num5, double_3, 0.0, num29, num29);
				double double_11 = Math.Max(0.08, (0.5 * num2 - double_0 - 0.5 * num28) * num);
				double double_12 = Math.Max(60.0, 10.0 * num28) * num;
				List<double> s8XRziNPwgm = new List<double>();
				double num30 = ((Gg4e9XUkOPp.LayerSpacing <= 10.0) ? 50.0 : Gg4e9XUkOPp.LayerSpacing) * num;
				double num31 = num7 - (double_0 + double_1 + 0.5 * num10) * num;
				double num32 = num8 + (double_0 + double_1 + 0.5 * num11) * num;
				Action<double> action = (double zVal) =>
				{
					if (!s8XRziNPwgm.Any((double existing) => Math.Abs(existing - zVal) < 0.02))
					{
						s8XRziNPwgm.Add(zVal);
					}
				};
				action(num31);
				if (Gg4e9XUkOPp.Model?.RebarSets != null)
				{
					foreach (RebarSetModel rebarSet in Gg4e9XUkOPp.Model.RebarSets)
					{
						if (rebarSet == null)
						{
							continue;
						}
						int num33 = Math.Max(1, rebarSet.LayerIndex);
						if ((rebarSet.Type != BeamRebarType.TopMain || rebarSet.StartSupportIndex > LJPRzLHMnrg || rebarSet.EndSupportIndex <= LJPRzLHMnrg) && (rebarSet.Type != BeamRebarType.TopAdd || (rebarSet.StartSupportIndex != LJPRzLHMnrg && rebarSet.StartSupportIndex != LJPRzLHMnrg + 1)))
						{
							if ((rebarSet.Type != BeamRebarType.BottomMain || rebarSet.StartSupportIndex > LJPRzLHMnrg || rebarSet.EndSupportIndex <= LJPRzLHMnrg) && (rebarSet.Type != BeamRebarType.BottomAdd || rebarSet.StartSupportIndex != LJPRzLHMnrg))
							{
								if (rebarSet.Type == BeamRebarType.SideBar && rebarSet.StartSupportIndex <= LJPRzLHMnrg && rebarSet.EndSupportIndex > LJPRzLHMnrg)
								{
									int num34 = Math.Max(1, (Gg4e9XUkOPp.SideBarLayers <= 0) ? Math.Max(1, rebarSet.Quantity / 2) : Gg4e9XUkOPp.SideBarLayers);
									for (int num35 = 1; num35 <= num34; num35++)
									{
										action(num8 + (num7 - num8) * ((double)num35 / (double)(num34 + 1)));
									}
								}
							}
							else
							{
								double num36 = ((rebarSet.Type != BeamRebarType.BottomAdd) ? (num33 - 1) : num33);
								action(num32 + num36 * num30);
							}
						}
						else
						{
							action(num31 - (double)(num33 - 1) * num30);
						}
					}
				}
				action(num32);
				List<double> list13 = s8XRziNPwgm.OrderByDescending((double z) => z).ToList();
				RebarHookType rebarHookType_2 = cIye93TCQ3G(document_0, beamStructuralStirrupModel_0.HSelectedHook ?? Gg4e9XUkOPp.SelectedOpenStirrupHook, bool_0: false);
				double num37 = (0.5 * num12 + 0.5 * num28) * num;
				foreach (int item8 in beamStructuralStirrupModel_0.HorizontalIndicesList.Distinct())
				{
					int index = Math.Max(0, Math.Min(list13.Count - 1, item8));
					double num38 = list13[index];
					double num39 = 0.5 * (num7 + num8);
					double num40 = num38 + ((num38 < num39) ? num37 : (0.0 - num37));
					List<IList<Curve>> list14 = new List<IList<Curve>>();
					List<XYZ> list15 = new List<XYZ>();
					List<XYZ> list16 = new List<XYZ>();
					XYZ item4 = ((num38 < num40) ? (-XYZ.BasisZ) : XYZ.BasisZ);
					foreach (double item9 in list12)
					{
						IList<Curve> list17 = llSe9TCEWGA(list_1, item9, double_11, num40, double_12, bool_0: false, out var xyz_6);
						if (list17.Count > 0)
						{
							list14.Add(list17);
							list15.Add(xyz_6);
							list16.Add(item4);
						}
					}
					if (list14.Count > 0)
					{
						num14 += dW8e9Z9VMmW(document_0, rebarBarType2, beamSpanModel.BeamElement ?? element_1, list14, list15, list16, rebarHookType_2, beamStructuralStirrupModel_0);
					}
				}
			}
		}
		return num14;
	}

	private int bPLe99HSY5G(Document document_0, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_0, double double_1, List<BeamSpanModel> list_0, List<cDPbS7Rt1BoYGAb70LoF> list_1, double[] double_2, Element element_1)
	{
		double num = 0.0032808398950131233;
		int num2 = Math.Max(0, Math.Min(list_0.Count - 1, rebarSetModel_0.StartSupportIndex));
		int num3 = ((rebarSetModel_0.EndSupportIndex <= rebarSetModel_0.StartSupportIndex) ? num2 : Math.Min(list_0.Count - 1, rebarSetModel_0.EndSupportIndex - 1));
		RebarHookType rebarHookType_ = cIye93TCQ3G(document_0, rebarSetModel_0.SelectedHookStart ?? rebarSetModel_0.SelectedHook ?? Gg4e9XUkOPp.SelectedClosedStirrupHook, bool_0: true);
		RebarHookType rebarHookType_2 = cIye93TCQ3G(document_0, rebarSetModel_0.SelectedHookEnd ?? rebarSetModel_0.SelectedHook ?? Gg4e9XUkOPp.SelectedClosedStirrupHook, bool_0: true);
		double double_3 = Math.Max(75.0, 10.0 * double_0) * num;
		int num4 = 0;
		int LmMRzx5Kpw8;
		for (LmMRzx5Kpw8 = num2; LmMRzx5Kpw8 <= num3; LmMRzx5Kpw8++)
		{
			BeamSpanModel beamSpanModel = list_0[LmMRzx5Kpw8];
			if (beamSpanModel == null)
			{
				continue;
			}
			double num5 = ((beamSpanModel.Width <= 10.0) ? 300.0 : beamSpanModel.Width);
			double num6 = ((beamSpanModel.Height <= 10.0) ? 500.0 : beamSpanModel.Height);
			double num7 = double_2[LmMRzx5Kpw8] + 0.5 * beamSpanModel.LeftSupportWidth * num;
			double num8 = double_2[LmMRzx5Kpw8 + 1] - 0.5 * beamSpanModel.RightSupportWidth * num;
			double num9 = num8 - num7;
			if (num9 <= 0.3)
			{
				continue;
			}
			double double_4 = Math.Max(30.0, (Gg4e9XUkOPp.StirrupOffset <= 0.0) ? 50.0 : Gg4e9XUkOPp.StirrupOffset) * num;
			double num10 = ((Gg4e9XUkOPp.SupportZoneDivisor <= 1.0) ? 4.0 : Gg4e9XUkOPp.SupportZoneDivisor);
			double double_5 = ((rebarSetModel_0.StirrupDist == StirrupDistributionType.Uniform) ? 0.0 : Math.Max(0.5, num9 / num10));
			double num11 = Math.Max(50.0, (rebarSetModel_0.SpacingSupport <= 10.0) ? 100.0 : rebarSetModel_0.SpacingSupport) * num;
			double double_6 = ((rebarSetModel_0.StirrupDist == StirrupDistributionType.Uniform) ? num11 : (Math.Max(50.0, (rebarSetModel_0.SpacingCenter <= 10.0) ? 200.0 : rebarSetModel_0.SpacingCenter) * num));
			List<double> list = i3Ie9mMoBsI(num7, num8, double_4, double_5, num11, double_6);
			List<IList<Curve>> list2 = new List<IList<Curve>>();
			List<IList<Curve>> list3 = new List<IList<Curve>>();
			List<XYZ> list4 = new List<XYZ>();
			double num12 = list_1.FirstOrDefault((cDPbS7Rt1BoYGAb70LoF c) => c.SpanIndex == LmMRzx5Kpw8)?.TopZFt ?? 0.0;
			double num13 = list_1.FirstOrDefault((cDPbS7Rt1BoYGAb70LoF c) => c.SpanIndex == LmMRzx5Kpw8)?.BotZFt ?? ((0.0 - num6) * num);
			double double_7 = Math.Max(0.08, (0.5 * num5 - double_1 - 0.5 * double_0) * num);
			double double_8 = num12 - (double_1 + 0.5 * double_0) * num;
			double double_9 = num13 + (double_1 + 0.5 * double_0) * num;
			foreach (double item2 in list)
			{
				IList<Curve> list5 = UL4e9jawwKU(list_1, item2, double_7, double_8, double_9, 0.0, out var xyz_);
				IList<Curve> item = rR5e9NjYP5l(list_1, item2, double_7, double_8, double_9, 0.0, double_3);
				if (list5.Count == 4)
				{
					list2.Add(list5);
					list3.Add(item);
					list4.Add(xyz_);
				}
			}
			if (list2.Count > 0)
			{
				num4 += FoFe9Rvk94u(document_0, rebarBarType_0, beamSpanModel.BeamElement ?? element_1, list2, RebarStyle.StirrupTie, rebarSetModel_0, null, null, rebarHookType_, rebarHookType_2, bool_0: true, list4, list3);
			}
		}
		return num4;
	}

	private int kjZe9x81yQZ(Document document_0, RebarBarType rebarBarType_0, double double_0, double double_1, List<BeamSpanModel> list_0, List<cDPbS7Rt1BoYGAb70LoF> list_1, double[] double_2, double double_3, Element element_1)
	{
		double num = 0.0032808398950131233;
		int num2 = Math.Max(1, (Gg4e9XUkOPp.HangerStirrupCount <= 0) ? 3 : Gg4e9XUkOPp.HangerStirrupCount);
		double num3 = Math.Max(25.0, (Gg4e9XUkOPp.HangerStirrupSpacing <= 0.0) ? 50.0 : Gg4e9XUkOPp.HangerStirrupSpacing) * num;
		double num4 = Math.Max(20.0, (Gg4e9XUkOPp.HangerStirrupOffset <= 0.0) ? 50.0 : Gg4e9XUkOPp.HangerStirrupOffset) * num;
		double double_4 = Math.Max(75.0, 10.0 * double_0) * num;
		RebarHookType rebarHookType = cIye93TCQ3G(document_0, Gg4e9XUkOPp.SelectedClosedStirrupHook, bool_0: true);
		List<IList<Curve>> list = new List<IList<Curve>>();
		List<IList<Curve>> list2 = new List<IList<Curve>>();
		List<XYZ> list3 = new List<XYZ>();
		foreach (SecondaryBeamInfo secondaryBeam in Gg4e9XUkOPp.Model.SecondaryBeams)
		{
			if (secondaryBeam == null)
			{
				continue;
			}
			double num5 = ((!(secondaryBeam.CenterParam <= double_3 * 1.2) && !(secondaryBeam.CenterParam <= 100.0)) ? (secondaryBeam.CenterParam * num) : secondaryBeam.CenterParam);
			if (num5 <= 0.2 || !(num5 < double_3 - 0.2))
			{
				continue;
			}
			qbLe9sf2Vwb(list_1, num5, out var _, out var _, out var _, out var cDPbS7Rt1BoYGAb70LoF_);
			object obj;
			if (cDPbS7Rt1BoYGAb70LoF_ != null)
			{
				obj = cDPbS7Rt1BoYGAb70LoF_.Span;
				if (obj != null)
				{
					goto IL_0175;
				}
			}
			else
			{
				obj = null;
			}
			obj = list_0[0];
			goto IL_0175;
			IL_0175:
			BeamSpanModel beamSpanModel = (BeamSpanModel)obj;
			double num6 = ((beamSpanModel.Width <= 10.0) ? 300.0 : beamSpanModel.Width);
			double num7 = ((beamSpanModel.Height <= 10.0) ? 500.0 : beamSpanModel.Height);
			double num8 = cDPbS7Rt1BoYGAb70LoF_?.TopZFt ?? 0.0;
			double num9 = cDPbS7Rt1BoYGAb70LoF_?.BotZFt ?? ((0.0 - num7) * num);
			double double_5 = Math.Max(0.08, (0.5 * num6 - double_1 - 0.5 * double_0) * num);
			double double_6 = num8 - (double_1 + 0.5 * double_0) * num;
			double double_7 = num9 + (double_1 + 0.5 * double_0) * num;
			double num10 = 0.5 * Math.Max(150.0, secondaryBeam.Width) * num;
			for (int i = 0; i < num2; i++)
			{
				double num11 = num5 - num10 - num4 - (double)i * num3;
				double num12 = num5 + num10 + num4 + (double)i * num3;
				if (num11 > 0.1)
				{
					IList<Curve> list4 = UL4e9jawwKU(list_1, num11, double_5, double_6, double_7, 0.0, out var xyz_4);
					IList<Curve> item = rR5e9NjYP5l(list_1, num11, double_5, double_6, double_7, 0.0, double_4);
					if (list4.Count == 4)
					{
						list.Add(list4);
						list2.Add(item);
						list3.Add(xyz_4);
					}
				}
				if (num12 < double_3 - 0.1)
				{
					IList<Curve> list5 = UL4e9jawwKU(list_1, num12, double_5, double_6, double_7, 0.0, out var xyz_5);
					IList<Curve> item2 = rR5e9NjYP5l(list_1, num12, double_5, double_6, double_7, 0.0, double_4);
					if (list5.Count == 4)
					{
						list.Add(list5);
						list2.Add(item2);
						list3.Add(xyz_5);
					}
				}
			}
		}
		if (list.Count != 0)
		{
			return FoFe9Rvk94u(document_0, rebarBarType_0, element_1, list, RebarStyle.StirrupTie, null, null, "DaiTreo", rebarHookType, rebarHookType, bool_0: true, list3, list2);
		}
		return 0;
	}

	private static List<double> i3Ie9mMoBsI(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		List<double> list = new List<double>();
		double num = double_0 + double_2;
		double num2 = double_1 - double_2;
		if (num2 > num + 0.05)
		{
			if (!(double_3 > 0.1) || Math.Abs(double_4 - double_5) < 0.0001 || !(2.0 * double_3 < num2 - num))
			{
				for (double num3 = num; num3 <= num2 + 0.0001; num3 += double_4)
				{
					list.Add(Math.Min(num3, num2));
				}
				if (list.Count > 0 && num2 - list[list.Count - 1] > 0.08)
				{
					list.Add(num2);
				}
				return list;
			}
			double num4 = Math.Min(num2, num + double_3);
			double num5 = Math.Max(num4, num2 - double_3);
			for (double num6 = num; num6 <= num4 + 0.0001; num6 += double_4)
			{
				list.Add(num6);
			}
			for (double num7 = ((list.Count <= 0) ? num : list[list.Count - 1]) + double_5; num7 < num5 - 0.25 * double_4; num7 += double_5)
			{
				list.Add(num7);
			}
			for (double num8 = num5; num8 <= num2 + 0.0001; num8 += double_4)
			{
				if (list.Count == 0 || num8 - list[list.Count - 1] > 0.06)
				{
					list.Add(Math.Min(num8, num2));
				}
			}
			if (list.Count > 0 && num2 - list[list.Count - 1] > 0.08)
			{
				list.Add(num2);
			}
			return list;
		}
		return list;
	}

	private static IList<Curve> UL4e9jawwKU(List<cDPbS7Rt1BoYGAb70LoF> list_0, double double_0, double double_1, double double_2, double double_3, double double_4, out XYZ xyz_0)
	{
		List<Curve> list = new List<Curve>();
		qbLe9sf2Vwb(list_0, double_0, out var xyz_1, out var xyz_2, out var xyz_3, out var _);
		xyz_0 = ((xyz_2 != null && !xyz_2.IsZeroLength()) ? xyz_2.Normalize() : XYZ.BasisX);
		double num = double_4 + double_1;
		double num2 = double_4 - double_1;
		XYZ xYZ = new XYZ(xyz_1.X + xyz_3.X * num, xyz_1.Y + xyz_3.Y * num, double_2);
		XYZ xYZ2 = new XYZ(xyz_1.X + xyz_3.X * num2, xyz_1.Y + xyz_3.Y * num2, double_2);
		XYZ xYZ3 = new XYZ(xyz_1.X + xyz_3.X * num2, xyz_1.Y + xyz_3.Y * num2, double_3);
		XYZ xYZ4 = new XYZ(xyz_1.X + xyz_3.X * num, xyz_1.Y + xyz_3.Y * num, double_3);
		if (!(xYZ.DistanceTo(xYZ2) > 0.02) || !(xYZ2.DistanceTo(xYZ3) > 0.02))
		{
			return list;
		}
		list.Add(Line.CreateBound(xYZ, xYZ2));
		list.Add(Line.CreateBound(xYZ2, xYZ3));
		list.Add(Line.CreateBound(xYZ3, xYZ4));
		list.Add(Line.CreateBound(xYZ4, xYZ));
		return list;
	}

	private static IList<Curve> rR5e9NjYP5l(List<cDPbS7Rt1BoYGAb70LoF> list_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		List<Curve> list = new List<Curve>();
		qbLe9sf2Vwb(list_0, double_0, out var xyz_, out var _, out var xyz_3, out var _);
		double num = double_4 + double_1;
		double num2 = double_4 - double_1;
		XYZ xYZ = new XYZ(xyz_.X + xyz_3.X * num, xyz_.Y + xyz_3.Y * num, double_2);
		XYZ xYZ2 = new XYZ(xyz_.X + xyz_3.X * num2, xyz_.Y + xyz_3.Y * num2, double_2);
		XYZ xYZ3 = new XYZ(xyz_.X + xyz_3.X * num2, xyz_.Y + xyz_3.Y * num2, double_3);
		XYZ xYZ4 = new XYZ(xyz_.X + xyz_3.X * num, xyz_.Y + xyz_3.Y * num, double_3);
		if (!(xYZ.DistanceTo(xYZ2) > 0.02) || !(xYZ2.DistanceTo(xYZ3) > 0.02))
		{
			return list;
		}
		XYZ xYZ5 = (xYZ - xYZ2).Normalize();
		XYZ xYZ6 = (xYZ3 - xYZ2).Normalize();
		XYZ xYZ7 = (xYZ5 + xYZ6).Normalize();
		double num3 = Math.Min(double_5, 0.55 * Math.Min(xYZ.DistanceTo(xYZ2), xYZ2.DistanceTo(xYZ3)));
		XYZ endpoint = xYZ2 + xYZ7 * num3;
		XYZ endpoint2 = xYZ2 + (xYZ5 * 0.72 + xYZ6 * 0.69).Normalize() * num3;
		list.Add(Line.CreateBound(endpoint, xYZ2));
		list.Add(Line.CreateBound(xYZ2, xYZ3));
		list.Add(Line.CreateBound(xYZ3, xYZ4));
		list.Add(Line.CreateBound(xYZ4, xYZ));
		list.Add(Line.CreateBound(xYZ, xYZ2));
		list.Add(Line.CreateBound(xYZ2, endpoint2));
		return list;
	}

	private static IList<Curve> zk0e9cnWNXi(List<cDPbS7Rt1BoYGAb70LoF> list_0, double double_0, double double_1, double double_2, double double_3, double double_4, bool bool_0, out XYZ xyz_0)
	{
		List<Curve> list = new List<Curve>();
		qbLe9sf2Vwb(list_0, double_0, out var xyz_1, out var xyz_2, out var xyz_3, out var _);
		xyz_0 = ((xyz_2 != null && !xyz_2.IsZeroLength()) ? xyz_2.Normalize() : XYZ.BasisX);
		XYZ xYZ = new XYZ(xyz_1.X + xyz_3.X * double_1, xyz_1.Y + xyz_3.Y * double_1, double_2);
		XYZ xYZ2 = new XYZ(xyz_1.X + xyz_3.X * double_1, xyz_1.Y + xyz_3.Y * double_1, double_3);
		if (xYZ.DistanceTo(xYZ2) > 0.05)
		{
			if (bool_0)
			{
				double num = xYZ.DistanceTo(xYZ2);
				double num2 = Math.Max(75.0 / 254.0, Math.Min(double_4, 0.35 * num));
				XYZ xYZ3 = ((xyz_3 != null && !xyz_3.IsZeroLength()) ? xyz_3.Normalize() : XYZ.BasisY);
				if (!(double_1 <= 0.02))
				{
					xYZ3 = -xYZ3;
				}
				XYZ endpoint = xYZ + xYZ3 * num2;
				XYZ endpoint2 = xYZ2 + xYZ3 * num2;
				list.Add(Line.CreateBound(endpoint, xYZ));
				list.Add(Line.CreateBound(xYZ, xYZ2));
				list.Add(Line.CreateBound(xYZ2, endpoint2));
				return list;
			}
			list.Add(Line.CreateBound(xYZ, xYZ2));
			return list;
		}
		return list;
	}

	private static IList<Curve> llSe9TCEWGA(List<cDPbS7Rt1BoYGAb70LoF> list_0, double double_0, double double_1, double double_2, double double_3, bool bool_0, out XYZ xyz_0)
	{
		List<Curve> list = new List<Curve>();
		qbLe9sf2Vwb(list_0, double_0, out var xyz_1, out var xyz_2, out var xyz_3, out var _);
		xyz_0 = ((xyz_2 != null && !xyz_2.IsZeroLength()) ? xyz_2.Normalize() : XYZ.BasisX);
		XYZ xYZ = new XYZ(xyz_1.X + xyz_3.X * double_1, xyz_1.Y + xyz_3.Y * double_1, double_2);
		XYZ xYZ2 = new XYZ(xyz_1.X - xyz_3.X * double_1, xyz_1.Y - xyz_3.Y * double_1, double_2);
		if (xYZ.DistanceTo(xYZ2) > 0.05)
		{
			if (bool_0)
			{
				double num = xYZ.DistanceTo(xYZ2);
				double num2 = Math.Max(75.0 / 254.0, Math.Min(double_3, 0.35 * num));
				XYZ endpoint = xYZ + XYZ.BasisZ * num2;
				XYZ endpoint2 = xYZ2 + XYZ.BasisZ * num2;
				list.Add(Line.CreateBound(endpoint, xYZ));
				list.Add(Line.CreateBound(xYZ, xYZ2));
				list.Add(Line.CreateBound(xYZ2, endpoint2));
				return list;
			}
			list.Add(Line.CreateBound(xYZ, xYZ2));
			return list;
		}
		return list;
	}

	private static RebarHookType cIye93TCQ3G(Document document_0, Element element_1, bool bool_0)
	{
		List<RebarHookType> source = new FilteredElementCollector(document_0).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList();
		if (bool_0)
		{
			if (element_1 == null || !element_1.IsValidObject || (!element_1.Name.Contains("135") && element_1.Name.IndexOf("Seismic", StringComparison.OrdinalIgnoreCase) < 0))
			{
				return source.FirstOrDefault((RebarHookType x) =>
				{
					if (x.Style != RebarStyle.StirrupTie)
					{
						return false;
					}
					return x.Name.Contains("135") || x.Name.Contains("Seismic");
				}) ?? source.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? source.FirstOrDefault((RebarHookType x) => x.Style == RebarStyle.StirrupTie) ?? source.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? source.FirstOrDefault();
			}
			return (RebarHookType)element_1;
		}
		if (element_1 == null || !element_1.IsValidObject)
		{
			return source.FirstOrDefault((RebarHookType x) =>
			{
				if (x.Style != RebarStyle.StirrupTie)
				{
					return false;
				}
				return x.Name.Contains("135") || x.Name.Contains("Seismic");
			}) ?? source.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? source.FirstOrDefault((RebarHookType x) => x.Style == RebarStyle.StirrupTie) ?? source.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? source.FirstOrDefault();
		}
		return (RebarHookType)element_1;
	}

	private int dW8e9Z9VMmW(Document document_0, RebarBarType rebarBarType_0, Element element_1, List<IList<Curve>> list_0, List<XYZ> list_1, List<XYZ> list_2, RebarHookType rebarHookType_0, object object_1, string string_0 = null)
	{
		if (list_0 == null || list_0.Count == 0 || rebarBarType_0 == null)
		{
			return 0;
		}
		Element element = YKQe9wnUPev(document_0, element_1);
		if (element != null)
		{
			RebarHookType rebarHookType = cIye93TCQ3G(document_0, rebarHookType_0, bool_0: false);
			List<IList<Curve>> list = new List<IList<Curve>>();
			for (int i = 0; i < list_0.Count; i++)
			{
				IList<Curve> list2 = list_0[i];
				if (list2 == null || list2.Count == 0)
				{
					continue;
				}
				XYZ source = ((list_1 != null && i < list_1.Count && list_1[i] != null && !list_1[i].IsZeroLength()) ? list_1[i].Normalize() : XYZ.BasisX);
				XYZ xYZ = ((list_2 != null && i < list_2.Count && list_2[i] != null && !list_2[i].IsZeroLength()) ? list_2[i].Normalize() : null);
				XYZ endPoint = list2[0].GetEndPoint(0);
				XYZ endPoint2 = list2[0].GetEndPoint(1);
				XYZ xYZ2 = endPoint2 - endPoint;
				if (xYZ2.GetLength() < 0.02)
				{
					continue;
				}
				xYZ2 = xYZ2.Normalize();
				XYZ xYZ3 = xYZ2.CrossProduct(source);
				if (!xYZ3.IsZeroLength())
				{
					xYZ3 = xYZ3.Normalize();
				}
				int num;
				XYZ xYZ4;
				if (xYZ == null || xYZ3.IsZeroLength())
				{
					num = 0;
				}
				else
				{
					num = ((xYZ3.DotProduct(xYZ) < 0.0) ? 1 : 0);
					if (num != 0)
					{
						xYZ4 = endPoint2;
						goto IL_00db;
					}
				}
				xYZ4 = endPoint;
				goto IL_00db;
				IL_00db:
				XYZ endpoint = xYZ4;
				XYZ endpoint2 = ((num == 0) ? endPoint2 : endPoint);
				list.Add(new List<Curve> { Line.CreateBound(endpoint, endpoint2) });
			}
			if (list.Count != 0)
			{
				return FoFe9Rvk94u(document_0, rebarBarType_0, element, list, RebarStyle.StirrupTie, null, object_1, string_0, rebarHookType, rebarHookType, bool_0: false, list_1);
			}
			return 0;
		}
		return 0;
	}

	private static List<double> qude9PWlSCs(double double_0, double double_1, double double_2, double double_3, int int_0)
	{
		List<double> list = new List<double>();
		double num = 0.0032808398950131233;
		double num2 = Math.Max(20.0, 0.5 * double_0 - double_1 - double_2 - 0.5 * double_3);
		if (int_0 > 1)
		{
			for (int i = 0; i < int_0; i++)
			{
				double num3 = -1.0 + 2.0 * (double)i / (double)(int_0 - 1);
				list.Add(num3 * num2 * num);
			}
			return list;
		}
		list.Add(0.0);
		return list;
	}

	private int FoFe9Rvk94u(Document document_0, RebarBarType rebarBarType_0, Element element_1, List<IList<Curve>> list_0, RebarStyle rebarStyle_0, RebarSetModel rebarSetModel_0, object object_1 = null, string string_0 = null, RebarHookType rebarHookType_0 = null, RebarHookType rebarHookType_1 = null, bool bool_0 = false, List<XYZ> list_1 = null, List<IList<Curve>> list_2 = null)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return 0;
		}
		Element element = YKQe9wnUPev(document_0, element_1);
		if (element != null)
		{
			object object_2 = object_1 ?? rebarSetModel_0;
			Rebar rebar = MYye9hrf6QQ(document_0, rebarBarType_0, element, list_0, rebarStyle_0);
			if (rebar == null && element.GroupId != ElementId.InvalidElementId)
			{
				Element element2 = vnwe9Q1YsNs(document_0);
				if (element2 != null)
				{
					element = element2;
					rebar = MYye9hrf6QQ(document_0, rebarBarType_0, element, list_0, rebarStyle_0);
				}
			}
			if (rebar != null)
			{
				if ((rebarStyle_0 == RebarStyle.StirrupTie || rebarHookType_0 != null || rebarHookType_1 != null) && !quRe9JwMRc7(document_0, rebar, list_0, rebarHookType_0, rebarHookType_1, bool_0, list_1) && list_2 != null && list_2.Count == list_0.Count)
				{
					Rebar rebar2 = MYye9hrf6QQ(document_0, rebarBarType_0, element, list_2, rebarStyle_0);
					if (rebar2 != null)
					{
						try
						{
							document_0.Delete(rebar.Id);
						}
						catch
						{
						}
						rebar = rebar2;
						quRe9JwMRc7(document_0, rebar, list_2, null, null, bool_0, list_1);
					}
				}
				if (rebar != null)
				{
					Gg4e9XUkOPp.Kgtsk63BMBM(rebar, element, object_2, string_0);
					Gg4e9XUkOPp.PblsAHpuoPD(rebar);
					return 1;
				}
			}
			int num = 0;
			List<IList<Curve>> list = ((list_2 != null && list_2.Count == list_0.Count) ? list_2 : list_0);
			bool flag = list == list_2;
			{
				foreach (IList<Curve> item in list)
				{
					try
					{
						Rebar rebar3 = RebarApiCompat.CreateFreeForm(document_0, rebarBarType_0, element, item);
						if (rebar3 != null)
						{
							if (rebarStyle_0 == RebarStyle.StirrupTie || rebarHookType_0 != null || rebarHookType_1 != null)
							{
								quRe9JwMRc7(document_0, rebar3, new List<IList<Curve>> { item }, (!flag) ? rebarHookType_0 : null, (!flag) ? rebarHookType_1 : null, bool_0, null);
							}
							Gg4e9XUkOPp.Kgtsk63BMBM(rebar3, element, object_2, string_0);
							Gg4e9XUkOPp.PblsAHpuoPD(rebar3);
							num++;
						}
					}
					catch
					{
					}
				}
				return num;
			}
		}
		return 0;
	}

	private static bool quRe9JwMRc7(Document document_0, object object_1, List<IList<Curve>> list_0, Element element_1, Element element_2, bool bool_0, List<XYZ> list_1)
	{
		if (object_1 == null || !((Element)object_1).IsValidObject)
		{
			return false;
		}
		try
		{
			RebarFreeFormAccessor freeFormAccessor = ((Rebar)object_1).GetFreeFormAccessor();
			if (freeFormAccessor != null)
			{
				freeFormAccessor.WorkshopInstructions = RebarWorkInstructions.Bent;
			}
			int num = ((list_0 != null && list_0.Count > 0) ? list_0[0].Count : 0);
			if (element_1 != null || element_2 != null || num < 3)
			{
				if (element_1 != null)
				{
					try
					{
						((Rebar)object_1).SetHookTypeId(0, element_1.Id);
					}
					catch
					{
					}
					try
					{
						Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.REBAR_ELEM_HOOK_START_TYPE);
						if (parameter != null && !parameter.IsReadOnly)
						{
							parameter.Set(element_1.Id);
						}
					}
					catch
					{
					}
				}
				if (element_2 != null)
				{
					try
					{
						((Rebar)object_1).SetHookTypeId(1, element_2.Id);
					}
					catch
					{
					}
					try
					{
						Parameter parameter2 = ((Element)object_1).get_Parameter(BuiltInParameter.REBAR_ELEM_HOOK_END_TYPE);
						if (parameter2 != null && !parameter2.IsReadOnly)
						{
							parameter2.Set(element_2.Id);
						}
					}
					catch
					{
					}
				}
				U4fe9bUZuPM((Rebar)object_1, list_1, 1.0);
				zxme9DuVi54(object_1, "Right", "Right");
				document_0.Regenerate();
				bool flag = true;
				if (!bool_0 || num != 4)
				{
					if (!bool_0 && num == 1)
					{
						flag = aSfe9BYCr46(document_0, (Rebar)object_1, list_0[0][0], list_1);
					}
				}
				else
				{
					flag = P8qe9vKmL1P(document_0, (Rebar)object_1, list_0[0], list_1);
				}
				if (flag)
				{
					bool flag2 = ((Rebar)object_1).GetHookTypeId(0) != ElementId.InvalidElementId && ((Rebar)object_1).GetHookTypeId(1) != ElementId.InvalidElementId;
					int num2 = 0;
					try
					{
						num2 = ((Rebar)object_1).GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0)?.Count ?? 0;
					}
					catch
					{
					}
					return flag2 && (num2 > num || num >= 3);
				}
				return false;
			}
			document_0.Regenerate();
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static void zxme9DuVi54(object object_1, string string_0, string string_1)
	{
		if (object_1 == null)
		{
			return;
		}
		try
		{
			Type type = object_1.GetType();
			MethodInfo methodInfo = type.GetMethod("SetHookOrientation") ?? type.GetMethod("SetTerminationOrientation");
			if (methodInfo != null)
			{
				Type parameterType = methodInfo.GetParameters()[1].ParameterType;
				object obj = Enum.Parse(parameterType, string_0);
				object obj2 = Enum.Parse(parameterType, string_1);
				try
				{
					methodInfo.Invoke(object_1, new object[2] { 0, obj });
				}
				catch
				{
				}
				try
				{
					methodInfo.Invoke(object_1, new object[2] { 1, obj2 });
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	private static void U4fe9bUZuPM(Rebar rebar_0, List<XYZ> list_0, double double_0)
	{
		if (rebar_0 == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		try
		{
			RebarFreeFormAccessor freeFormAccessor = rebar_0.GetFreeFormAccessor();
			if (freeFormAccessor == null)
			{
				return;
			}
			Type type = freeFormAccessor.GetType();
			MethodInfo method = type.GetMethod("SetHookPlaneNormal", new Type[2]
			{
				typeof(int),
				typeof(XYZ)
			});
			if (method != null && list_0[0] != null && !list_0[0].IsZeroLength())
			{
				XYZ xYZ = list_0[0].Normalize() * double_0;
				try
				{
					method.Invoke(freeFormAccessor, new object[2] { 0, xYZ });
				}
				catch
				{
				}
				try
				{
					method.Invoke(freeFormAccessor, new object[2] { 1, xYZ });
				}
				catch
				{
				}
			}
			MethodInfo method2 = type.GetMethod("SetHookPlaneNormalForBarIdx");
			if (method2 == null)
			{
				return;
			}
			int numberOfBarPositions = rebar_0.NumberOfBarPositions;
			for (int i = 0; i < numberOfBarPositions; i++)
			{
				XYZ xYZ2 = list_0[Math.Min(i, list_0.Count - 1)];
				if (xYZ2 != null && !xYZ2.IsZeroLength())
				{
					XYZ xYZ3 = xYZ2.Normalize() * double_0;
					try
					{
						method2.Invoke(freeFormAccessor, new object[3] { 0, i, xYZ3 });
					}
					catch
					{
					}
					try
					{
						method2.Invoke(freeFormAccessor, new object[3] { 1, i, xYZ3 });
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}

	private static bool P8qe9vKmL1P(Document document_0, Rebar rebar_0, IList<Curve> ilist_0, List<XYZ> list_0)
	{
		if (rebar_0 == null || ilist_0 == null || ilist_0.Count < 4)
		{
			return false;
		}
		try
		{
			XYZ zGdRzTtQPyB = ilist_0[0].GetEndPoint(0);
			XYZ endPoint = ilist_0[0].GetEndPoint(1);
			XYZ endPoint2 = ilist_0[1].GetEndPoint(1);
			XYZ M9ERz38GS4O = endPoint - zGdRzTtQPyB;
			XYZ xYZ = endPoint2 - endPoint;
			double dO3RzZWJZsP = M9ERz38GS4O.GetLength();
			double length = xYZ.GetLength();
			if (!(dO3RzZWJZsP >= 0.0001) || !(length >= 0.0001))
			{
				return false;
			}
			M9ERz38GS4O = M9ERz38GS4O.Normalize();
			xYZ = xYZ.Normalize();
			List<XYZ> source = ilist_0.SelectMany((Curve c) => new XYZ[2]
			{
				c.GetEndPoint(0),
				c.GetEndPoint(1)
			}).ToList();
			double num = source.Min((XYZ p) => p.Z);
			double G0DRzNVvrGI = source.Max((XYZ p) => p.Z);
			double NtJRzjpTFFs = 0.5 * (num + G0DRzNVvrGI);
			double YTdRzcgdlPj = 5.0 / 254.0;
			Func<bool> func = () =>
			{
				IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, true, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				if (centerlineCurves == null || centerlineCurves.Count <= 4)
				{
					return false;
				}
				XYZ endPoint3 = centerlineCurves.First().GetEndPoint(0);
				XYZ endPoint4 = centerlineCurves.Last().GetEndPoint(1);
				if (endPoint3.Z <= NtJRzjpTFFs || endPoint4.Z <= NtJRzjpTFFs)
				{
					return false;
				}
				if (!(endPoint3.Z < G0DRzNVvrGI - YTdRzcgdlPj) || !(endPoint4.Z < G0DRzNVvrGI - YTdRzcgdlPj))
				{
					return false;
				}
				double num4 = (endPoint3 - zGdRzTtQPyB).DotProduct(M9ERz38GS4O);
				double num5 = (endPoint4 - zGdRzTtQPyB).DotProduct(M9ERz38GS4O);
				return (!(num4 < YTdRzcgdlPj) && num4 <= dO3RzZWJZsP - YTdRzcgdlPj) & (!(num5 < YTdRzcgdlPj) && num5 <= dO3RzZWJZsP - YTdRzcgdlPj);
			};
			if (func())
			{
				return true;
			}
			Tuple<string, string>[] array = new Tuple<string, string>[4]
			{
				Tuple.Create("Right", "Right"),
				Tuple.Create("Left", "Left"),
				Tuple.Create("Right", "Left"),
				Tuple.Create("Left", "Right")
			};
			double[] array2 = new double[2] { 1.0, -1.0 };
			foreach (double double_ in array2)
			{
				U4fe9bUZuPM(rebar_0, list_0, double_);
				Tuple<string, string>[] array3 = array;
				foreach (Tuple<string, string> tuple in array3)
				{
					try
					{
						zxme9DuVi54(rebar_0, tuple.Item1, tuple.Item2);
						U4fe9bUZuPM(rebar_0, list_0, double_);
						document_0.Regenerate();
						if (!func())
						{
							continue;
						}
						return true;
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool aSfe9BYCr46(Document document_0, Rebar rebar_0, object object_1, List<XYZ> list_0)
	{
		if (rebar_0 == null || (GeometryObject)object_1 == null)
		{
			return false;
		}
		try
		{
			XYZ T97RzRKHpsK = ((Curve)object_1).GetEndPoint(0);
			XYZ YThRzJtOPpB = ((Curve)object_1).GetEndPoint(1);
			XYZ emXRzDeoBMC = YThRzJtOPpB - T97RzRKHpsK;
			if (emXRzDeoBMC.GetLength() >= 0.0001)
			{
				emXRzDeoBMC = emXRzDeoBMC.Normalize();
				_ = 0.5 * (T97RzRKHpsK + YThRzJtOPpB);
				XYZ YpmRzbDQoUL = ((list_0 != null && list_0.Count > 0 && list_0[0] != null && !list_0[0].IsZeroLength()) ? list_0[0].Normalize() : null);
				XYZ L1IRzvjVS9v = ((YpmRzbDQoUL == null) ? XYZ.Zero : emXRzDeoBMC.CrossProduct(YpmRzbDQoUL));
				if (!L1IRzvjVS9v.IsZeroLength())
				{
					L1IRzvjVS9v = L1IRzvjVS9v.Normalize();
				}
				Func<double> func = () =>
				{
					IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
					if (centerlineCurves == null || centerlineCurves.Count <= 1)
					{
						return -100.0;
					}
					XYZ endPoint = centerlineCurves.First().GetEndPoint(0);
					XYZ endPoint2 = centerlineCurves.Last().GetEndPoint(1);
					XYZ xYZ;
					XYZ xYZ2;
					if (!(T97RzRKHpsK.DistanceTo(endPoint) <= YThRzJtOPpB.DistanceTo(endPoint)))
					{
						xYZ = endPoint - YThRzJtOPpB;
						xYZ2 = endPoint2 - T97RzRKHpsK;
					}
					else
					{
						xYZ = endPoint - T97RzRKHpsK;
						xYZ2 = endPoint2 - YThRzJtOPpB;
					}
					XYZ xYZ3 = xYZ - emXRzDeoBMC * xYZ.DotProduct(emXRzDeoBMC);
					XYZ xYZ4 = xYZ2 - emXRzDeoBMC * xYZ2.DotProduct(emXRzDeoBMC);
					if (!(xYZ3.GetLength() < 0.015) && !(xYZ4.GetLength() < 0.015))
					{
						XYZ xYZ5 = xYZ3.Normalize();
						XYZ xYZ6 = xYZ4.Normalize();
						double num9 = ((YpmRzbDQoUL != null) ? (Math.Abs(xYZ5.DotProduct(YpmRzbDQoUL)) + Math.Abs(xYZ6.DotProduct(YpmRzbDQoUL))) : 0.0);
						double num10 = xYZ5.DotProduct(xYZ6);
						double num11 = ((!L1IRzvjVS9v.IsZeroLength()) ? (xYZ5.DotProduct(L1IRzvjVS9v) + xYZ6.DotProduct(L1IRzvjVS9v)) : num10);
						double num12 = 0.0;
						if (!(xYZ.DotProduct(emXRzDeoBMC) < -0.049212598425196846) && xYZ2.DotProduct(-emXRzDeoBMC) >= -0.049212598425196846)
						{
							num12 = 0.5;
						}
						return num11 + num10 + num12 - 3.0 * num9;
					}
					return -50.0;
				};
				if (func() < 2.8)
				{
					Tuple<string, string>[] array = new Tuple<string, string>[4]
					{
						Tuple.Create("Left", "Right"),
						Tuple.Create("Right", "Left"),
						Tuple.Create("Right", "Right"),
						Tuple.Create("Left", "Left")
					};
					double[] array2 = new double[4]
					{
						0.0,
						Math.PI / 2.0,
						4.71238898038469,
						Math.PI
					};
					double num = -999.0;
					double double_ = 1.0;
					double num2 = 0.0;
					Tuple<string, string> tuple = array[0];
					double[] array3 = array2;
					foreach (double num4 in array3)
					{
						double[] array4 = new double[2] { 1.0, -1.0 };
						foreach (double num6 in array4)
						{
							Tuple<string, string>[] array5 = array;
							foreach (Tuple<string, string> tuple2 in array5)
							{
								try
								{
									zxme9DuVi54(rebar_0, tuple2.Item1, tuple2.Item2);
									Jc5e9GwKL19(rebar_0, num4, num4);
									U4fe9bUZuPM(rebar_0, list_0, num6);
									document_0.Regenerate();
									double num8 = func();
									if (!(num8 <= num))
									{
										num = num8;
										double_ = num6;
										num2 = num4;
										tuple = tuple2;
									}
									if (num8 < 2.8)
									{
										continue;
									}
									return true;
								}
								catch
								{
								}
							}
						}
					}
					if (tuple != null)
					{
						try
						{
							zxme9DuVi54(rebar_0, tuple.Item1, tuple.Item2);
							Jc5e9GwKL19(rebar_0, num2, num2);
							U4fe9bUZuPM(rebar_0, list_0, double_);
							document_0.Regenerate();
						}
						catch
						{
						}
					}
					return true;
				}
				return true;
			}
			return false;
		}
		catch
		{
		}
		return false;
	}

	private static void Jc5e9GwKL19(Element element_1, double double_0, double double_1)
	{
		if (element_1 == null)
		{
			return;
		}
		try
		{
			if (Enum.TryParse<BuiltInParameter>("REBAR_ELEM_HOOK_START_ROT_ANGLE", out var result))
			{
				Parameter parameter = element_1.get_Parameter(result);
				if (parameter != null && !parameter.IsReadOnly)
				{
					try
					{
						parameter.Set(double_0);
					}
					catch
					{
					}
				}
			}
			if (Enum.TryParse<BuiltInParameter>("REBAR_ELEM_HOOK_END_ROT_ANGLE", out var result2))
			{
				Parameter parameter2 = element_1.get_Parameter(result2);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					try
					{
						parameter2.Set(double_1);
					}
					catch
					{
					}
				}
			}
			MethodInfo method = element_1.GetType().GetMethod("SetHookRotationAngle");
			if (!(method != null))
			{
				return;
			}
			ParameterInfo[] parameters = method.GetParameters();
			if (parameters.Length != 2 || !(parameters[0].ParameterType == typeof(double)))
			{
				try
				{
					method.Invoke(element_1, new object[2] { 0, double_0 });
				}
				catch
				{
				}
				try
				{
					method.Invoke(element_1, new object[2] { 1, double_1 });
					return;
				}
				catch
				{
					return;
				}
			}
			try
			{
				method.Invoke(element_1, new object[2] { double_0, 0 });
			}
			catch
			{
			}
			try
			{
				method.Invoke(element_1, new object[2] { double_1, 1 });
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	private static Rebar MYye9hrf6QQ(object object_1, object object_2, object object_3, IList<IList<Curve>> ilist_0, RebarStyle rebarStyle_0)
	{
		try
		{
			Assembly assembly = typeof(Rebar).Assembly;
			Type type = assembly.GetType("Autodesk.Revit.DB.Structure.RebarFreeFormCreationResult");
			if (type != null)
			{
				MethodInfo method = typeof(Rebar).GetMethod("CreateFreeForm", new Type[5]
				{
					typeof(Document),
					typeof(RebarBarType),
					typeof(Element),
					typeof(IList<IList<Curve>>),
					typeof(RebarStyle)
				});
				if (method != null)
				{
					object obj = method.Invoke(null, new object[5] { object_1, object_2, object_3, ilist_0, rebarStyle_0 });
					if (obj != null && type.GetProperty("Rebar")?.GetValue(obj) is Rebar result)
					{
						return result;
					}
				}
			}
			Type type2 = assembly.GetType("Autodesk.Revit.DB.Structure.RebarFreeFormValidationResult");
			if (type2 != null)
			{
				MethodInfo method2 = typeof(Rebar).GetMethod("CreateFreeForm", new Type[5]
				{
					typeof(Document),
					typeof(RebarBarType),
					typeof(Element),
					typeof(IList<IList<Curve>>),
					type2.MakeByRefType()
				});
				if (method2 != null)
				{
					object obj2 = Activator.CreateInstance(type2);
					object[] parameters = new object[5] { object_1, object_2, object_3, ilist_0, obj2 };
					if (method2.Invoke(null, parameters) is Rebar result2)
					{
						return result2;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private Element YKQe9wnUPev(Document document_0, Element element_1)
	{
		if (element_1 == null || !element_1.IsValidObject || !(element_1.GroupId == ElementId.InvalidElementId))
		{
			if (IQVe90ovkCW == null || !IQVe90ovkCW.IsValidObject)
			{
				Element element = vnwe9Q1YsNs(document_0);
				if (element == null)
				{
					return element_1;
				}
				IQVe90ovkCW = element;
				return element;
			}
			return IQVe90ovkCW;
		}
		return element_1;
	}

	private static Element vnwe9Q1YsNs(Document document_0)
	{
		LogicalOrFilter filter = new LogicalOrFilter(new List<ElementFilter>
		{
			new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming),
			new ElementCategoryFilter(BuiltInCategory.OST_StructuralColumns),
			new ElementCategoryFilter(BuiltInCategory.OST_Floors),
			new ElementCategoryFilter(BuiltInCategory.OST_Walls)
		});
		return new FilteredElementCollector(document_0).WherePasses(filter).WhereElementIsNotElementType().FirstOrDefault((Element e) => e != null && e.IsValidObject && e.GroupId == ElementId.InvalidElementId);
	}

	private static double Wgge96lIEAJ(string string_0, double double_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			if (!double.TryParse(string_0.Replace("D", "").Replace("T", "").Replace("F", "")
				.Replace("Ø", "")
				.Trim(), out var result) || result <= 2.0)
			{
				return double_0;
			}
			return result;
		}
		return double_0;
	}

	private static RebarBarType gKle9rD0QgC(Document document_0, string string_0, double double_0)
	{
		double onVRzhQLrNd = double_0 / 304.8;
		List<RebarBarType> source = new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		return source.FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - onVRzhQLrNd) < 0.0002) ?? source.FirstOrDefault((RebarBarType x) => string.Equals(x.Name, string_0, StringComparison.OrdinalIgnoreCase)) ?? source.FirstOrDefault();
	}

	internal static bool xf0pkgQ9qWr1vGsJXegg()
	{
		return WN1qBiQ9O0U36yowxGmp == null;
	}
}
