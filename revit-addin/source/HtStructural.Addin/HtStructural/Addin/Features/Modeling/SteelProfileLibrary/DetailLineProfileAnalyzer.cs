using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.UI;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary;

public class DetailLineProfileAnalyzer
{
	internal static object vbMIHVQb9PAHsAsHCaQB;

	public static IList<Curve> QW6lVgh7GGh(IList<Curve> ilist_0, View view_0)
	{
		if (ilist_0 != null)
		{
			if (view_0 != null)
			{
				Transform identity = Transform.Identity;
				identity.Origin = view_0.Origin;
				identity.BasisX = view_0.RightDirection.Normalize();
				identity.BasisY = view_0.UpDirection.Normalize();
				identity.BasisZ = view_0.ViewDirection.Normalize();
				Transform SjRJRrVEuHP = identity.Inverse;
				return ilist_0.Select((Curve curve) => curve.CreateTransformed(SjRJRrVEuHP)).ToList();
			}
			return ilist_0.Select((Curve curve) => curve.Clone()).ToList();
		}
		return new List<Curve>();
	}

	public DetailLineProfileAnalysis n02lVa4Zayw(IList<Curve> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return new DetailLineProfileAnalysis
			{
				IsValid = false,
				ErrorMessage = "Can chon Detail Line tao thanh bien dang kin."
			};
		}
		ilist_0 = oaMlVK8kKXQ(ilist_0);
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MinValue;
		foreach (Curve item in ilist_0)
		{
			foreach (XYZ item2 in item.Tessellate())
			{
				num = Math.Min(num, item2.X);
				num2 = Math.Min(num2, item2.Y);
				num3 = Math.Max(num3, item2.X);
				num4 = Math.Max(num4, item2.Y);
			}
		}
		double num5 = (num4 - num2) * 304.8;
		double num6 = (num3 - num) * 304.8;
		if (!(num5 > 0.1) || !(num6 > 0.1))
		{
			return new DetailLineProfileAnalysis
			{
				IsValid = false,
				ErrorMessage = "Kich thuoc duong bao Detail Line khong hop le."
			};
		}
		List<ProfileCurveLoopDefinition> curveLoops;
		IList<Curve> ilist_1;
		try
		{
			curveLoops = ProfileCurveLoopHelper.nUAlVzYnmSP(ilist_0, out ilist_1);
		}
		catch (Exception ex)
		{
			return new DetailLineProfileAnalysis
			{
				IsValid = false,
				ErrorMessage = ex.Message
			};
		}
		string text = "CUSTOM";
		bool isTrussCompatible = false;
		double num7 = 6.0;
		double value = 9.0;
		int num8 = Enumerable.Count(ilist_0, (Curve c) => c is Line);
		int num9 = Enumerable.Count(ilist_0, (Curve c) => c is Arc);
		if (num9 < 2 || num8 != 0)
		{
			if (num8 != 4)
			{
				if (num8 != 8 || num9 != 0)
				{
					if (num8 != 6 || num9 != 0)
					{
						if (num8 == 12 && num9 == 0)
						{
							text = "H_BEAM";
							isTrussCompatible = true;
							num7 = num6 * 0.05;
							value = num5 * 0.06;
						}
					}
					else
					{
						text = "L_ANGLE";
						isTrussCompatible = true;
						num7 = num6 * 0.1;
						value = num5 * 0.1;
					}
				}
				else
				{
					text = "C_CHANNEL";
					isTrussCompatible = true;
					num7 = num6 * 0.1;
					value = num5 * 0.1;
				}
			}
			else
			{
				text = "BOX_RECT";
				isTrussCompatible = true;
				num7 = Math.Max(3.0, Math.Min(num6, num5) * 0.05);
				value = num7;
			}
		}
		else
		{
			text = "PIPE_ROUND";
			isTrussCompatible = true;
			num7 = Math.Max(3.0, num6 * 0.05);
			value = num7;
		}
		ProfileDefinition definition = new ProfileDefinition
		{
			Name = "P_Detail_" + DateTime.Now.ToString("HHmmss"),
			Category = text,
			Height = Math.Round(num5, 1),
			Width = Math.Round(num6, 1),
			WebThickness = Math.Round(num7, 1),
			FlangeThickness = Math.Round(value, 1),
			Source = "DetailLine",
			IsTrussCompatible = isTrussCompatible,
			CurveLoops = curveLoops
		};
		return new DetailLineProfileAnalysis
		{
			IsValid = true,
			Definition = definition,
			CenteredCurves = ilist_1,
			DetectedCategory = text,
			IsTrussCompatible = isTrussCompatible
		};
	}

	private static IList<Curve> oaMlVK8kKXQ(IList<Curve> ilist_0)
	{
		List<Curve> list = new List<Curve>();
		foreach (Curve item in ilist_0)
		{
			Arc arc = item as Arc;
			if (!(arc != null) || arc.IsBound)
			{
				list.Add(item);
				continue;
			}
			list.Add(Arc.Create(arc.Center, arc.Radius, 0.0, Math.PI, arc.XDirection, arc.YDirection));
			list.Add(Arc.Create(arc.Center, arc.Radius, Math.PI, Math.PI * 2.0, arc.XDirection, arc.YDirection));
		}
		return list;
	}

	internal static bool LI1p6YQbxiJKH57nHJOk()
	{
		return vbMIHVQb9PAHsAsHCaQB == null;
	}
}
