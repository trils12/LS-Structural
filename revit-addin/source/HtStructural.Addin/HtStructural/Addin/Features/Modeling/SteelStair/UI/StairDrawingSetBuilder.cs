using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairDrawingSetBuilder
{
	public const double MarginLeft = 25.0;

	public const double MarginRight = 10.0;

	public const double MarginTop = 10.0;

	public const double MarginBottom = 40.0;

	private static readonly int[] zHveuskGUdc;

	private static object p0y6S6Q31QMG10Jfx3Mn;

	public static StairDrawingSet OSHe5zFJmik(SteelStairDesign steelStairDesign_0, SteelStairGeometry steelStairGeometry_0 = null, StairSolidModel stairSolidModel_0 = null)
	{
		if (steelStairDesign_0 == null)
		{
			throw new ArgumentNullException("design");
		}
		if (steelStairGeometry_0 == null)
		{
			steelStairGeometry_0 = StairGeometryBuilder.tpXeAB1eYI9(steelStairDesign_0);
		}
		StairDrawingContext ciKJlUiD8fA = new StairDrawingContext(steelStairDesign_0, steelStairGeometry_0, stairSolidModel_0);
		SteelStairDrawingSettings settings = ciKJlUiD8fA.Settings;
		settings.GetPaperSize(out var width, out var height);
		double double_ = width - 25.0 - 10.0 - 4.0;
		double double_2 = height - 10.0 - 40.0 - 4.0;
		StairDrawingSet stairDrawingSet = new StairDrawingSet();
		int storyCount = ciKJlUiD8fA.StoryCount;
		if (settings.IncludePlans)
		{
			for (int i = 0; i < storyCount; i++)
			{
				int s = i;
				stairDrawingSet.Views.Add(ngHeunds3GU(stairDrawingSet, (int v) => StairPlanViewBuilder.oYMe57FSaeQ(ciKJlUiD8fA, s, v), settings.PlanScale, double_, double_2));
			}
		}
		if (settings.IncludeFlightSections)
		{
			foreach (StairFlightGeometry item in steelStairGeometry_0.Flights.OrderBy((StairFlightGeometry item) => item.FlightIndex))
			{
				int SmuJle44G0s = item.FlightIndex;
				stairDrawingSet.Views.Add(ngHeunds3GU(stairDrawingSet, (int v) => StairSectionViewBuilder.M92e54LiTaX(ciKJlUiD8fA, SmuJle44G0s, v), settings.SectionScale, double_, double_2));
			}
		}
		if (settings.IncludeCrossSection && steelStairGeometry_0.Flights.Count > 0)
		{
			stairDrawingSet.Views.Add(ngHeunds3GU(stairDrawingSet, (int v) => StairSectionViewBuilder.kEMe5kQR6Ix(ciKJlUiD8fA, 0, v), settings.CrossSectionScale, double_, double_2));
		}
		if (settings.IncludeElevation)
		{
			stairDrawingSet.Views.Add(ngHeunds3GU(stairDrawingSet, (int v) => StairElevationViewBuilder.Ns5e5d7yfhy(ciKJlUiD8fA, v), settings.ElevationScale, double_, double_2));
		}
		if (settings.IncludeDetails && ciKJlUiD8fA.Model.Joints.Count > 0)
		{
			stairDrawingSet.Views.AddRange(StairDetailViewBuilder.J3le1Dw0MOI(ciKJlUiD8fA, Math.Max(1, settings.DetailScale)));
		}
		if (settings.IncludeBom)
		{
			stairDrawingSet.Views.AddRange(StairBomViewBuilder.XQre17VP3TA(ciKJlUiD8fA, double_2));
		}
		if (settings.IncludeBom)
		{
			StairDrawingView stairDrawingView = StairCodeCheckViewBuilder.fPJe14Jq3y7(ciKJlUiD8fA);
			if (stairDrawingView != null)
			{
				stairDrawingSet.Views.Add(stairDrawingView);
			}
		}
		stairDrawingSet.Views.Sort((StairDrawingView a, StairDrawingView b) => a.Order.CompareTo(b.Order));
		foreach (KeyValuePair<string, string> item2 in ciKJlUiD8fA.JointMarkOwner)
		{
			stairDrawingSet.JointMarkOwner[item2.Key] = item2.Value;
		}
		return stairDrawingSet;
	}

	public static bool XxmeuVJhWyi(StairDrawingSet stairDrawingSet_0, SteelStairDesign steelStairDesign_0, SteelStairGeometry steelStairGeometry_0, StairSolidModel stairSolidModel_0, string string_0)
	{
		if (stairDrawingSet_0 == null || steelStairDesign_0 == null || steelStairGeometry_0 == null || stairSolidModel_0 == null || string.IsNullOrEmpty(string_0))
		{
			return false;
		}
		int num = stairDrawingSet_0.Views.FindIndex((StairDrawingView v) => string.Equals(v.Key, string_0, StringComparison.Ordinal));
		if (num >= 0)
		{
			StairDrawingView stairDrawingView = stairDrawingSet_0.Views[num];
			StairDrawingContext stairDrawingContext = new StairDrawingContext(steelStairDesign_0, steelStairGeometry_0, stairSolidModel_0);
			foreach (KeyValuePair<string, string> item in stairDrawingSet_0.JointMarkOwner)
			{
				stairDrawingContext.JointMarkOwner[item.Key] = item.Value;
			}
			int num2 = Math.Max(1, stairDrawingView.Scale);
			StairDrawingView stairDrawingView2 = null;
			if (!string_0.StartsWith("PLAN|S", StringComparison.Ordinal) || !int.TryParse(string_0.Substring(6), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				if (!string_0.StartsWith("SEC|F", StringComparison.Ordinal) || !int.TryParse(string_0.Substring(5), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
				{
					if (!(string_0 == "XSEC|A"))
					{
						if (string_0 == "ELEV|FRONT")
						{
							stairDrawingView2 = StairElevationViewBuilder.Ns5e5d7yfhy(stairDrawingContext, num2);
						}
						else if (string_0.StartsWith("DET|", StringComparison.Ordinal))
						{
							string wnmJljn7U0J = string_0.Substring(4);
							List<StairJoint> list = stairSolidModel_0.Joints.Where((StairJoint j) => string.Equals(j.Mark, wnmJljn7U0J, StringComparison.Ordinal)).ToList();
							if (list.Count > 0)
							{
								stairDrawingView2 = StairDetailViewBuilder.nhXe1vMXH7u(stairDrawingContext, list[0], list.Count, num2, stairDrawingView.Order);
							}
						}
						else if (string_0.StartsWith("BOM|", StringComparison.Ordinal))
						{
							stairDrawingContext.Settings.GetPaperSize(out var _, out var height);
							stairDrawingView2 = StairBomViewBuilder.XQre17VP3TA(stairDrawingContext, height - 10.0 - 40.0 - 4.0).FirstOrDefault((StairDrawingView v) => string.Equals(v.Key, string_0, StringComparison.Ordinal));
						}
						else if (string_0 == "QC|1")
						{
							stairDrawingView2 = StairCodeCheckViewBuilder.fPJe14Jq3y7(stairDrawingContext);
						}
					}
					else
					{
						stairDrawingView2 = StairSectionViewBuilder.kEMe5kQR6Ix(stairDrawingContext, 0, num2);
					}
				}
				else
				{
					stairDrawingView2 = StairSectionViewBuilder.M92e54LiTaX(stairDrawingContext, result2, num2);
				}
			}
			else
			{
				stairDrawingView2 = StairPlanViewBuilder.oYMe57FSaeQ(stairDrawingContext, result, num2);
			}
			if (stairDrawingView2 != null)
			{
				stairDrawingView2.Order = stairDrawingView.Order;
				stairDrawingSet_0.Views[num] = stairDrawingView2;
				return true;
			}
			return false;
		}
		return false;
	}

	private static StairDrawingView ngHeunds3GU(StairDrawingSet stairDrawingSet_0, Func<int, StairDrawingView> func_0, int int_1, double double_0, double double_1)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int FeWJlchIjbS = Math.Max(1, int_1);
		StairDrawingView stairDrawingView = func_0(FeWJlchIjbS);
		for (int i = 0; i < zHveuskGUdc.Length; i++)
		{
			Rect val = stairDrawingView.bZge8yv7fnc();
			if (!val.IsEmpty)
			{
				if (!(val.Width / (double)FeWJlchIjbS > double_0) && !(val.Height / (double)FeWJlchIjbS > double_1))
				{
					break;
				}
				int num = zHveuskGUdc.FirstOrDefault((int step) => step > FeWJlchIjbS);
				if (num > FeWJlchIjbS)
				{
					FeWJlchIjbS = num;
					stairDrawingView = func_0(FeWJlchIjbS);
					continue;
				}
				stairDrawingSet_0.Warnings.Add($"{stairDrawingView.DisplayName}: vượt khổ giấy kể cả ở tỉ lệ 1:{FeWJlchIjbS}.");
				break;
			}
			return stairDrawingView;
		}
		if (FeWJlchIjbS != int_1)
		{
			stairDrawingSet_0.Warnings.Add($"{stairDrawingView.DisplayName}: tự tăng tỉ lệ 1:{int_1} -> 1:{FeWJlchIjbS} để vừa khổ giấy.");
		}
		return stairDrawingView;
	}

	static StairDrawingSetBuilder()
	{
		zHveuskGUdc = new int[14]
		{
			5, 10, 15, 20, 25, 30, 40, 50, 75, 100,
			150, 200, 250, 300
		};
	}

	internal static bool CsRv9DQ37STb2CCRsyRg()
	{
		return p0y6S6Q31QMG10Jfx3Mn == null;
	}
}
