using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class ShearWallRebarCreator
{
	private class svX9s5RMEaFnDyvtdQ37
	{
		[CompilerGenerated]
		private double EyQRM42C5s5;

		[CompilerGenerated]
		private double WNURMoyiyrm;

		internal static object zojKmf0pXhcUOB7YCN4R;

		public double start
		{
			[CompilerGenerated]
			get
			{
				return EyQRM42C5s5;
			}
			[CompilerGenerated]
			set
			{
				EyQRM42C5s5 = value;
			}
		}

		public double end
		{
			[CompilerGenerated]
			get
			{
				return WNURMoyiyrm;
			}
			[CompilerGenerated]
			set
			{
				WNURMoyiyrm = value;
			}
		}

		internal static bool OjsmfW0p0cxk3FtSurw1()
		{
			return zojKmf0pXhcUOB7YCN4R == null;
		}
	}

	private readonly Document OlRCyWJnmVB;

	private readonly ShearWallDetailModel tU2Cy886Uw6;

	private readonly List<Rebar> chyCy5OOx0y = new List<Rebar>();

	private double JBsCyu3XDoD = 125.0 / 762.0;

	private double pydCy1sHpjv = 0.0032808398950131233;

	private ElementId cxgCy7DftZR;

	internal static object jUx58bwAu86BS4F2LoXH;

	public ShearWallRebarCreator(Document document_1, ShearWallDetailModel shearWallDetailModel_1)
	{
		OlRCyWJnmVB = document_1;
		tU2Cy886Uw6 = shearWallDetailModel_1;
	}

	private double b9pCyJEpN38(ShearWallTopologySegment shearWallTopologySegment_0, double double_2, double double_3, double double_4)
	{
		double num = 0.05;
		double lcStart = shearWallTopologySegment_0.LcStart;
		double lcEnd = shearWallTopologySegment_0.LcEnd;
		double num2 = ((shearWallTopologySegment_0.ConnStart == null) ? 0.0 : shearWallTopologySegment_0.ConnStart.Thickness);
		double num3 = ((shearWallTopologySegment_0.ConnEnd == null) ? 0.0 : shearWallTopologySegment_0.ConnEnd.Thickness);
		double physLength = shearWallTopologySegment_0.PhysLength;
		double num4 = num2 + lcStart;
		if (Math.Abs(double_2 - num4) >= num)
		{
			double num5 = num3 + lcEnd;
			if (Math.Abs(double_2 - (physLength - num5)) >= num)
			{
				if (shearWallTopologySegment_0.MidConns != null)
				{
					foreach (ShearWallMidConnection midConn in shearWallTopologySegment_0.MidConns)
					{
						double num6 = midConn.DistFromStart + shearWallTopologySegment_0.ExtStart;
						double valueOrDefault = shearWallTopologySegment_0.LcMidLeft.GetValueOrDefault();
						double valueOrDefault2 = shearWallTopologySegment_0.LcMidRight.GetValueOrDefault();
						double num7 = Math.Max(val2: valueOrDefault + valueOrDefault2 + midConn.Thickness, val1: midConn.Thickness);
						double num8 = num6 - num7 / 2.0;
						double num9 = num6 + num7 / 2.0;
						if (Math.Abs(double_2 - num8) >= num)
						{
							if (!(Math.Abs(double_2 - num9) >= num))
							{
								return (valueOrDefault2 <= 0.01) ? double_4 : double_3;
							}
							continue;
						}
						return (!(valueOrDefault <= 0.01)) ? double_3 : double_4;
					}
				}
				return double_3;
			}
			if (!(lcEnd <= 0.01))
			{
				return double_3;
			}
			return double_4;
		}
		if (lcStart > 0.01)
		{
			return double_3;
		}
		return double_4;
	}

	public void TrhCyDkkhGD()
	{
		RebarShape rebarShape = new FilteredElementCollector(OlRCyWJnmVB).OfClass(typeof(RebarShape)).Cast<RebarShape>().FirstOrDefault((RebarShape s) => s.Name.Contains("M_T1") || s.Name.Contains("M_T2"));
		if (rebarShape != null)
		{
			cxgCy7DftZR = rebarShape.Id;
		}
		List<ShearWallTopologySegment> list = new List<ShearWallTopologySegment>();
		foreach (ShearWallStory story in tU2Cy886Uw6.Stories)
		{
			list.AddRange(ShearWallTopologyHelper.di6nOsiKRJ6(story));
		}
		double double_ = tU2Cy886Uw6.Cover * pydCy1sHpjv;
		double double_2 = tU2Cy886Uw6.SlabDepth * pydCy1sHpjv;
		double double_3 = tU2Cy886Uw6.BottomTieOffset * pydCy1sHpjv;
		double double_4 = tU2Cy886Uw6.HookLength * pydCy1sHpjv;
		foreach (ShearWallTopologySegment item2 in list)
		{
			if (item2.Story != null)
			{
				item2.IsBottom = item2.Story.Index == 0;
				item2.IsTop = item2.Story.Index == tU2Cy886Uw6.Stories.Count - 1;
				RebarBarType rebarBarType = item2.Story.BdVertBar?.RawType;
				RebarBarType rebarBarType_ = item2.Story.BdTieBar?.RawType;
				RebarBarType rebarBarType2 = item2.Story.WebVertBar?.RawType;
				RebarBarType rebarBarType_2 = item2.Story.WebHorizBar?.RawType;
				RebarBarType rebarBarType_3 = item2.Story.WebCrossTieBar?.RawType;
				double double_5 = item2.Story.BdTieSpacing * pydCy1sHpjv;
				double double_6 = item2.Story.WebHorizSpacing * pydCy1sHpjv;
				double double_7 = 200.0 * pydCy1sHpjv;
				double double_8 = item2.Story.WebCrossTieSpacing * pydCy1sHpjv;
				double val = rebarBarType?.BarModelDiameter ?? 0.0;
				double val2 = rebarBarType2?.BarModelDiameter ?? 0.0;
				double num = Math.Max(val, val2);
				double double_9 = tU2Cy886Uw6.LapLengthMultiplier * num;
				HEYCy6oOQCn(item2, list, double_, double_2, double_3, double_4, double_9, rebarBarType, rebarBarType_, rebarBarType2, rebarBarType_2, rebarBarType_3, double_5, double_6, double_7, double_8);
			}
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (ShearWallTopologySegment item3 in list)
		{
			if (item3.Story != null && item3.Segment != null && item3.Segment.Openings != null && item3.Segment.Openings.Count != 0)
			{
				string item = $"{item3.Story.Index}_{((!item3.Segment.IsSubSegment) ? item3.Segment.Id : item3.Segment.ParentWallId)}";
				if (!hashSet.Contains(item))
				{
					hashSet.Add(item);
					RebarBarType rebarBarType_4 = item3.Story.BdVertBar?.RawType;
					RebarBarType rebarBarType_5 = item3.Story.BdTieBar?.RawType;
					RebarBarType rebarBarType_6 = item3.Story.WebHorizBar?.RawType;
					double double_10 = item3.Story.WebHorizSpacing * pydCy1sHpjv;
					V5SCyryD5HG(item3, list, double_, double_2, double_3, rebarBarType_4, rebarBarType_5, rebarBarType_6, double_10);
				}
			}
		}
		Um3CyyFDTM6();
	}

	private bool B2xCyb6ZJqk(Parameter parameter_0)
	{
		if (parameter_0 != null)
		{
			try
			{
				string name = parameter_0.Definition.Name;
				if (name.Equals("Quantity", StringComparison.OrdinalIgnoreCase) || name.Equals("Count", StringComparison.OrdinalIgnoreCase) || name.Equals("Rebar Set Quantity", StringComparison.OrdinalIgnoreCase) || name.Equals("Spacing", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			catch
			{
			}
			try
			{
				int num = parameter_0.Id.bqynAg4Pog4();
				if (num == -1017012 || num == -1017013 || num == -1017011)
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}
		return false;
	}

	private void b7aCyvQrRNC(Rebar rebar_0, ShearWallTopologySegment shearWallTopologySegment_0, string string_0, int int_0 = 1)
	{
		if (rebar_0 == null)
		{
			return;
		}
		Parameter parameter = rebar_0.LookupParameter("@HT_RebarTag");
		if (parameter != null && !parameter.IsReadOnly)
		{
			parameter.Set(string_0);
		}
		if (!string.IsNullOrEmpty(tU2Cy886Uw6.SelectedLevelParameter) && shearWallTopologySegment_0.Story != null)
		{
			Parameter parameter2 = rebar_0.LookupParameter(tU2Cy886Uw6.SelectedLevelParameter);
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				parameter2.Set(shearWallTopologySegment_0.Story.LevelName);
			}
		}
		if (string.IsNullOrEmpty(tU2Cy886Uw6.SelectedQuantityParameter))
		{
			return;
		}
		Parameter parameter3 = rebar_0.LookupParameter(tU2Cy886Uw6.SelectedQuantityParameter);
		if (parameter3 == null || parameter3.IsReadOnly || B2xCyb6ZJqk(parameter3))
		{
			return;
		}
		int num = 1;
		if (shearWallTopologySegment_0.Segment?.WallElement != null)
		{
			Element wallElement = shearWallTopologySegment_0.Segment.WallElement;
			if (wallElement.GroupId != ElementId.InvalidElementId)
			{
				try
				{
					if (OlRCyWJnmVB.GetElement(wallElement.GroupId) is Group { GroupType: not null } obj)
					{
						GroupType zTNRMAxghvN = obj.GroupType;
						int num2 = (from Group g in new FilteredElementCollector(OlRCyWJnmVB).OfClass(typeof(Group))
							where g.GroupType.Id == zTNRMAxghvN.Id
							select g).Count();
						if (num2 > 1)
						{
							num = num2;
						}
					}
				}
				catch
				{
				}
			}
		}
		int num3 = int_0 * num;
		if (parameter3.StorageType != StorageType.Integer)
		{
			if (parameter3.StorageType != StorageType.String)
			{
				if (parameter3.StorageType == StorageType.Double)
				{
					parameter3.Set((double)num3);
				}
			}
			else
			{
				parameter3.Set(num3.ToString());
			}
		}
		else
		{
			parameter3.Set(num3);
		}
	}

	private Rebar DIPCyB5gg02(ShearWallTopologySegment shearWallTopologySegment_0, XYZ xyz_0, XYZ xyz_1, RebarBarType rebarBarType_0, string string_0)
	{
		if (rebarBarType_0 == null || !(xyz_0.DistanceTo(xyz_1) >= 0.01))
		{
			return null;
		}
		try
		{
			List<Curve> curves = new List<Curve> { Line.CreateBound(xyz_0, xyz_1) };
			XYZ norm = ((Math.Abs((xyz_1 - xyz_0).Normalize().DotProduct(shearWallTopologySegment_0.Norm)) <= 0.9) ? shearWallTopologySegment_0.Norm : new XYZ(0.0, 0.0, 1.0));
			Rebar rebar = RebarApiCompat.CreateFromCurves(OlRCyWJnmVB, RebarStyle.Standard, rebarBarType_0, null, null, shearWallTopologySegment_0.Segment.WallElement, norm, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				rebar.SetHookTypeId(0, ElementId.InvalidElementId);
				rebar.SetHookTypeId(1, ElementId.InvalidElementId);
				rebar.GetShapeDrivenAccessor().SetLayoutAsSingle();
				b7aCyvQrRNC(rebar, shearWallTopologySegment_0, string_0);
				chyCy5OOx0y.Add(rebar);
				return rebar;
			}
		}
		catch
		{
		}
		return null;
	}

	private Rebar T8ACyG3iUL4(ShearWallTopologySegment shearWallTopologySegment_0, List<XYZ> list_1, RebarBarType rebarBarType_0, string string_0)
	{
		if (rebarBarType_0 == null || list_1 == null || list_1.Count < 2)
		{
			return null;
		}
		try
		{
			List<Curve> list = new List<Curve>();
			for (int i = 0; i < list_1.Count - 1; i++)
			{
				if (!(list_1[i].DistanceTo(list_1[i + 1]) <= 0.01))
				{
					list.Add(Line.CreateBound(list_1[i], list_1[i + 1]));
				}
			}
			if (list.Count == 0)
			{
				return null;
			}
			XYZ norm = shearWallTopologySegment_0.Norm;
			Rebar rebar = RebarApiCompat.CreateFromCurves(OlRCyWJnmVB, RebarStyle.Standard, rebarBarType_0, null, null, shearWallTopologySegment_0.Segment.WallElement, norm, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				rebar.SetHookTypeId(0, ElementId.InvalidElementId);
				rebar.SetHookTypeId(1, ElementId.InvalidElementId);
				rebar.GetShapeDrivenAccessor().SetLayoutAsSingle();
				b7aCyvQrRNC(rebar, shearWallTopologySegment_0, string_0);
				chyCy5OOx0y.Add(rebar);
				return rebar;
			}
		}
		catch
		{
		}
		return null;
	}

	private static List<XYZ> bSuCyh60OIg(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_2, double double_3, double double_4, bool bool_0, bool bool_1, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10 = 0.0)
	{
		double num = double_9 / Math.Sqrt(2.0);
		double num2 = ((!bool_1) ? (-1.0) : 1.0);
		double num3 = ((!bool_0) ? (-1.0) : 1.0);
		double num4 = double_3;
		double num5 = double_4;
		if (!(Math.Abs(double_10) <= 0.0001))
		{
			if (!(bool_0 & bool_1))
			{
				if (!bool_0 || bool_1)
				{
					if (!(!bool_0 & bool_1))
					{
						if (!bool_0 && !bool_1)
						{
							num4 += double_10 * 0.7071;
							num5 -= double_10 * 0.7071;
						}
					}
					else
					{
						num4 -= double_10 * 0.7071;
						num5 -= double_10 * 0.7071;
					}
				}
				else
				{
					num4 += double_10 * 0.7071;
					num5 += double_10 * 0.7071;
				}
			}
			else
			{
				num4 -= double_10 * 0.7071;
				num5 += double_10 * 0.7071;
			}
		}
		double num6 = num4 + num2 * num;
		double num7 = num5 + num3 * num;
		double? num8 = null;
		double? num9 = null;
		if (!bool_0 || !(num7 > double_8))
		{
			if (!bool_0 && num7 < double_7)
			{
				double num10 = num5 - double_7;
				if (num10 <= 0.01)
				{
					num6 = num4 + num2 * double_9;
					num7 = double_7;
				}
				else
				{
					double num11 = Math.Max(0.0, double_9 - num10 * Math.Sqrt(2.0));
					num8 = num4 + num2 * num10;
					num9 = double_7;
					num6 = num8.Value + num2 * num11;
					num7 = double_7;
				}
			}
		}
		else
		{
			double num12 = double_8 - num5;
			if (num12 <= 0.01)
			{
				num6 = num4 + num2 * double_9;
				num7 = double_8;
			}
			else
			{
				double num13 = Math.Max(0.0, double_9 - num12 * Math.Sqrt(2.0));
				num8 = num4 + num2 * num12;
				num9 = double_8;
				num6 = num8.Value + num2 * num13;
				num7 = double_8;
			}
		}
		double num14 = num4 - num2 * num;
		double z = num5 - num3 * num;
		double? num15 = null;
		double? num16 = null;
		if (!bool_1 || !(num14 < double_5))
		{
			if (!bool_1 && num14 > double_6)
			{
				double num17 = double_6 - num4;
				if (num17 <= 0.01)
				{
					num14 = double_6;
					z = num5 - num3 * double_9;
				}
				else
				{
					double num18 = Math.Max(0.0, double_9 - num17 * Math.Sqrt(2.0));
					num15 = double_6;
					num16 = num5 - num3 * num17;
					num14 = double_6;
					z = num16.Value - num3 * num18;
				}
			}
		}
		else
		{
			double num19 = num4 - double_5;
			if (num19 <= 0.01)
			{
				num14 = double_5;
				z = num5 - num3 * double_9;
			}
			else
			{
				double num20 = Math.Max(0.0, double_9 - num19 * Math.Sqrt(2.0));
				num15 = double_5;
				num16 = num5 - num3 * num19;
				num14 = double_5;
				z = num16.Value - num3 * num20;
			}
		}
		List<XYZ> list = new List<XYZ>();
		list.Add(xyz_0 + xyz_1 * num14 + xyz_2 * double_2 + new XYZ(0.0, 0.0, z));
		if (num15.HasValue && num16.HasValue)
		{
			list.Add(xyz_0 + xyz_1 * num15.Value + xyz_2 * double_2 + new XYZ(0.0, 0.0, num16.Value));
		}
		if (num8.HasValue && num9.HasValue)
		{
			list.Add(xyz_0 + xyz_1 * num8.Value + xyz_2 * double_2 + new XYZ(0.0, 0.0, num9.Value));
		}
		list.Add(xyz_0 + xyz_1 * num6 + xyz_2 * double_2 + new XYZ(0.0, 0.0, num7));
		return list;
	}

	private void XqgCywsXt5D(ShearWallTopologySegment shearWallTopologySegment_0, XYZ xyz_0, int int_0, double double_2, double double_3, double double_4, XYZ xyz_1, RebarBarType rebarBarType_0, bool bool_0, double double_5, double double_6, string string_0)
	{
		XYZ xYZ = (bool_0 ? (-shearWallTopologySegment_0.Norm) : shearWallTopologySegment_0.Norm);
		List<XYZ> list = new List<XYZ>();
		if (!(double_5 <= 0.0))
		{
			list.Add(xyz_0 + xYZ * double_5 + new XYZ(0.0, 0.0, double_3));
		}
		list.Add(xyz_0 + new XYZ(0.0, 0.0, double_3));
		list.Add(xyz_0 + new XYZ(0.0, 0.0, double_4));
		if (!(double_6 <= 0.0))
		{
			list.Add(xyz_0 + xYZ * double_6 + new XYZ(0.0, 0.0, double_4));
		}
		if (list.Count > 2)
		{
			XYZ xYZ2 = list[1] - list[0];
			XYZ source = list[2] - list[1];
			if (xYZ2.CrossProduct(source).DotProduct(xyz_1) < 0.0)
			{
				list.Reverse();
			}
		}
		List<Curve> list2 = new List<Curve>();
		for (int i = 0; i < list.Count - 1; i++)
		{
			if (!(list[i].DistanceTo(list[i + 1]) <= 0.01))
			{
				list2.Add(Line.CreateBound(list[i], list[i + 1]));
			}
		}
		if (list2.Count == 0)
		{
			return;
		}
		try
		{
			Rebar rebar = RebarApiCompat.CreateFromCurves(OlRCyWJnmVB, RebarStyle.Standard, rebarBarType_0, null, null, shearWallTopologySegment_0.Segment.WallElement, xyz_1, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar == null)
			{
				return;
			}
			rebar.SetHookTypeId(0, ElementId.InvalidElementId);
			rebar.SetHookTypeId(1, ElementId.InvalidElementId);
			if (int_0 <= 1)
			{
				rebar.GetShapeDrivenAccessor().SetLayoutAsSingle();
			}
			else
			{
				RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
				double num = double_2 * (double)(int_0 - 1);
				if (num > 0.0)
				{
					shapeDrivenAccessor.SetLayoutAsFixedNumber(int_0, num, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
			}
			b7aCyvQrRNC(rebar, shearWallTopologySegment_0, string_0, int_0);
			chyCy5OOx0y.Add(rebar);
		}
		catch
		{
		}
	}

	private void jm4CyQ6XbdE(ShearWallTopologySegment shearWallTopologySegment_0, XYZ xyz_0, XYZ xyz_1, string string_0, double double_2, XYZ xyz_2, RebarBarType rebarBarType_0, bool bool_0, double double_3, double double_4, double double_5, double double_6, double double_7, string string_1)
	{
		double num = tU2Cy886Uw6.FoundationDowelLength * pydCy1sHpjv;
		double double_8 = ((shearWallTopologySegment_0.IsBottom && !tU2Cy886Uw6.SeparateFoundationDowel) ? (shearWallTopologySegment_0.BotZ - num) : shearWallTopologySegment_0.BotZ);
		double double_9 = (shearWallTopologySegment_0.IsTop ? (shearWallTopologySegment_0.TopZ - double_3) : (shearWallTopologySegment_0.TopZ + double_7));
		double double_10 = ((shearWallTopologySegment_0.IsBottom && !tU2Cy886Uw6.SeparateFoundationDowel) ? (shearWallTopologySegment_0.BotZ - num) : (shearWallTopologySegment_0.BotZ + double_7));
		double double_11 = (shearWallTopologySegment_0.IsTop ? (shearWallTopologySegment_0.TopZ - double_3) : (shearWallTopologySegment_0.TopZ + double_7 * 2.0));
		double num2 = xyz_0.DistanceTo(xyz_1);
		int num3 = ((!(string_0 == "MaximumSpacing")) ? ((int)double_2) : ((int)Math.Ceiling(num2 / double_2) + 1));
		if (num3 <= 0)
		{
			return;
		}
		XYZ xYZ = (xyz_1 - xyz_0).Normalize();
		if (xYZ.IsAlmostEqualTo(XYZ.Zero))
		{
			xYZ = xyz_2;
		}
		int int_ = (int)Math.Ceiling((double)num3 / 2.0);
		int num4 = (int)Math.Floor((double)num3 / 2.0);
		double num5 = ((num3 <= 1) ? 0.0 : (num2 / (double)(num3 - 1)));
		double num6 = ((shearWallTopologySegment_0.IsBottom && !tU2Cy886Uw6.SeparateFoundationDowel) ? (tU2Cy886Uw6.FoundationHookLength * pydCy1sHpjv) : 0.0);
		double double_12 = ((num6 <= 0.0) ? 0.0 : Math.Max(0.01, num6 - 0.5 * rebarBarType_0.BarModelDiameter));
		double num7 = ((!shearWallTopologySegment_0.IsTop) ? 0.0 : double_6);
		double double_13 = ((num7 <= 0.0) ? 0.0 : Math.Max(0.01, num7 - 0.5 * rebarBarType_0.BarModelDiameter));
		XqgCywsXt5D(shearWallTopologySegment_0, xyz_0, int_, num5 * 2.0, double_8, double_9, xyz_2, rebarBarType_0, bool_0, double_12, double_13, string_1);
		if (num4 > 0)
		{
			XYZ xyz_3 = xyz_0 + xYZ * num5;
			XqgCywsXt5D(shearWallTopologySegment_0, xyz_3, num4, num5 * 2.0, double_10, double_11, xyz_2, rebarBarType_0, bool_0, double_12, double_13, string_1);
		}
		if (shearWallTopologySegment_0.IsBottom && tU2Cy886Uw6.SeparateFoundationDowel)
		{
			double double_14 = shearWallTopologySegment_0.BotZ - num;
			double double_15 = shearWallTopologySegment_0.BotZ + double_7;
			double double_16 = shearWallTopologySegment_0.BotZ + double_7 * 2.0;
			double num8 = tU2Cy886Uw6.FoundationHookLength * pydCy1sHpjv;
			double double_17 = ((num8 <= 0.0) ? 0.0 : Math.Max(0.01, num8 - 0.5 * rebarBarType_0.BarModelDiameter));
			double double_18 = 0.0;
			XqgCywsXt5D(shearWallTopologySegment_0, xyz_0, int_, num5 * 2.0, double_14, double_15, xyz_2, rebarBarType_0, bool_0, double_17, double_18, string_1);
			if (num4 > 0)
			{
				XYZ xyz_4 = xyz_0 + xYZ * num5;
				XqgCywsXt5D(shearWallTopologySegment_0, xyz_4, num4, num5 * 2.0, double_14, double_16, xyz_2, rebarBarType_0, bool_0, double_17, double_18, string_1);
			}
		}
	}

	private void HEYCy6oOQCn(ShearWallTopologySegment shearWallTopologySegment_0, List<ShearWallTopologySegment> list_1, double double_2, double double_3, double double_4, double double_5, double double_6, RebarBarType rebarBarType_0, RebarBarType rebarBarType_1, RebarBarType rebarBarType_2, RebarBarType rebarBarType_3, RebarBarType rebarBarType_4, double double_7, double double_8, double double_9, double double_10)
	{
		double thickness = shearWallTopologySegment_0.Thickness;
		_ = shearWallTopologySegment_0.Length;
		double num = ((shearWallTopologySegment_0.ConnStart == null) ? thickness : shearWallTopologySegment_0.ConnStart.Thickness);
		double num2 = ((shearWallTopologySegment_0.ConnEnd == null) ? thickness : shearWallTopologySegment_0.ConnEnd.Thickness);
		double extStart = shearWallTopologySegment_0.ExtStart;
		double extEnd = shearWallTopologySegment_0.ExtEnd;
		XYZ physStart = shearWallTopologySegment_0.PhysStart;
		XYZ physEnd = shearWallTopologySegment_0.PhysEnd;
		double physLength = shearWallTopologySegment_0.PhysLength;
		double num3 = thickness / 2.0 - double_2;
		double lcFixed = shearWallTopologySegment_0.LcFixed;
		double lcStart = shearWallTopologySegment_0.LcStart;
		double lcEnd = shearWallTopologySegment_0.LcEnd;
		Hd5Cy0G14Th(shearWallTopologySegment_0, physStart, bool_0: true, lcStart, extStart, (shearWallTopologySegment_0.ConnStart == null) ? 0.0 : num, (shearWallTopologySegment_0.ConnStart == null) ? (-1) : shearWallTopologySegment_0.ConnStart.Id, double_2, double_3, double_4, double_5, double_6, rebarBarType_0, rebarBarType_1, rebarBarType_4, double_7, double_8, double_9, double_10);
		Hd5Cy0G14Th(shearWallTopologySegment_0, physEnd, bool_0: false, lcEnd, extEnd, (shearWallTopologySegment_0.ConnEnd == null) ? 0.0 : num2, (shearWallTopologySegment_0.ConnEnd == null) ? (-1) : shearWallTopologySegment_0.ConnEnd.Id, double_2, double_3, double_4, double_5, double_6, rebarBarType_0, rebarBarType_1, rebarBarType_4, double_7, double_8, double_9, double_10);
		for (int i = 0; i < shearWallTopologySegment_0.MidConns.Count; i++)
		{
			ShearWallMidConnection shearWallMidConnection2 = shearWallTopologySegment_0.MidConns[i];
			double distFromStart = shearWallMidConnection2.DistFromStart;
			surCyXAhE2a(shearWallTopologySegment_0, distFromStart, shearWallMidConnection2.Thickness, extStart, lcFixed, physStart, double_2, double_3, double_4, double_5, double_6, rebarBarType_0, rebarBarType_1, rebarBarType_4, double_7, double_10, i);
		}
		List<svX9s5RMEaFnDyvtdQ37> list = new List<svX9s5RMEaFnDyvtdQ37>();
		double num4 = ((shearWallTopologySegment_0.ConnStart == null) ? 0.0 : num) + lcStart;
		if (!(num4 <= 0.0))
		{
			list.Add(new svX9s5RMEaFnDyvtdQ37
			{
				start = 0.0,
				end = num4
			});
		}
		double num5 = ((shearWallTopologySegment_0.ConnEnd == null) ? 0.0 : num2) + lcEnd;
		if (!(num5 <= 0.0))
		{
			list.Add(new svX9s5RMEaFnDyvtdQ37
			{
				start = physLength - num5,
				end = physLength
			});
		}
		foreach (ShearWallMidConnection midConn in shearWallTopologySegment_0.MidConns)
		{
			double num6 = midConn.DistFromStart + extStart;
			double num7 = midConn.Thickness;
			double num8 = ((!shearWallTopologySegment_0.LcMidLeft.HasValue) ? 0.0 : shearWallTopologySegment_0.LcMidLeft.Value);
			double num9 = ((!shearWallTopologySegment_0.LcMidRight.HasValue) ? 0.0 : shearWallTopologySegment_0.LcMidRight.Value);
			double val = num8 + num9 + midConn.Thickness;
			if (!(num8 <= 0.01) || num9 > 0.01)
			{
				num7 = Math.Max(midConn.Thickness, val);
			}
			if (num7 > 0.0)
			{
				list.Add(new svX9s5RMEaFnDyvtdQ37
				{
					start = num6 - num7 / 2.0,
					end = num6 + num7 / 2.0
				});
			}
		}
		if (!shearWallTopologySegment_0.Segment.IsSubSegment && shearWallTopologySegment_0.Segment.Openings != null && shearWallTopologySegment_0.Segment.Openings.Count > 0)
		{
			foreach (ShearWallOpening opening in shearWallTopologySegment_0.Segment.Openings)
			{
				double num10 = opening.OffsetX * pydCy1sHpjv + extStart;
				double num11 = (opening.OffsetX + opening.Width) * pydCy1sHpjv + extStart;
				if (!(num10 >= 0.0))
				{
					num10 = 0.0;
				}
				if (!(num11 <= physLength))
				{
					num11 = physLength;
				}
				if (num11 > num10)
				{
					list.Add(new svX9s5RMEaFnDyvtdQ37
					{
						start = num10,
						end = num11
					});
					double num12 = 300.0 * pydCy1sHpjv;
					double num13 = rebarBarType_0?.BarModelDiameter ?? 0.0;
					double num14 = rebarBarType_1?.BarModelDiameter ?? 0.0;
					double num15 = double_2 + num14 + num13 / 2.0;
					double num16 = thickness / 2.0 - num15;
					double num17 = Math.Max(0.0, num10 - num12);
					double num18 = num10 - num15;
					if (num18 > num17 + 0.1 && rebarBarType_0 != null)
					{
						XYZ xyz_ = physStart + shearWallTopologySegment_0.Dir * num17 + shearWallTopologySegment_0.Norm * num16;
						XYZ xyz_2 = physStart + shearWallTopologySegment_0.Dir * num18 + shearWallTopologySegment_0.Norm * num16;
						jm4CyQ6XbdE(shearWallTopologySegment_0, xyz_, xyz_2, "FixedNumber", 2.0, shearWallTopologySegment_0.Dir, rebarBarType_0, bool_0: false, double_2, double_3, double_4, double_5, double_6, "Thepchutru_cua");
						XYZ xyz_3 = physStart + shearWallTopologySegment_0.Dir * num17 - shearWallTopologySegment_0.Norm * num16;
						XYZ xyz_4 = physStart + shearWallTopologySegment_0.Dir * num18 - shearWallTopologySegment_0.Norm * num16;
						jm4CyQ6XbdE(shearWallTopologySegment_0, xyz_3, xyz_4, "FixedNumber", 2.0, shearWallTopologySegment_0.Dir, rebarBarType_0, bool_0: true, double_2, double_3, double_4, double_5, double_6, "Thepchutru_cua");
					}
					double num19 = num11 + num15;
					double num20 = Math.Min(physLength, num11 + num12);
					if (num20 > num19 + 0.1 && rebarBarType_0 != null)
					{
						XYZ xyz_5 = physStart + shearWallTopologySegment_0.Dir * num19 + shearWallTopologySegment_0.Norm * num16;
						XYZ xyz_6 = physStart + shearWallTopologySegment_0.Dir * num20 + shearWallTopologySegment_0.Norm * num16;
						jm4CyQ6XbdE(shearWallTopologySegment_0, xyz_5, xyz_6, "FixedNumber", 2.0, shearWallTopologySegment_0.Dir, rebarBarType_0, bool_0: false, double_2, double_3, double_4, double_5, double_6, "Thepchutru_cua");
						XYZ xyz_7 = physStart + shearWallTopologySegment_0.Dir * num19 - shearWallTopologySegment_0.Norm * num16;
						XYZ xyz_8 = physStart + shearWallTopologySegment_0.Dir * num20 - shearWallTopologySegment_0.Norm * num16;
						jm4CyQ6XbdE(shearWallTopologySegment_0, xyz_7, xyz_8, "FixedNumber", 2.0, shearWallTopologySegment_0.Dir, rebarBarType_0, bool_0: true, double_2, double_3, double_4, double_5, double_6, "Thepchutru_cua");
					}
				}
			}
		}
		list.Sort((svX9s5RMEaFnDyvtdQ37 a, svX9s5RMEaFnDyvtdQ37 b) => a.start.CompareTo(b.start));
		List<svX9s5RMEaFnDyvtdQ37> list2 = new List<svX9s5RMEaFnDyvtdQ37>();
		if (list.Count > 0)
		{
			list2.Add(list[0]);
			for (int num21 = 1; num21 < list.Count; num21++)
			{
				svX9s5RMEaFnDyvtdQ37 svX9s5RMEaFnDyvtdQ38 = list2[list2.Count - 1];
				if (list[num21].start > svX9s5RMEaFnDyvtdQ38.end)
				{
					list2.Add(list[num21]);
				}
				else
				{
					svX9s5RMEaFnDyvtdQ38.end = Math.Max(svX9s5RMEaFnDyvtdQ38.end, list[num21].end);
				}
			}
		}
		List<svX9s5RMEaFnDyvtdQ37> list3 = new List<svX9s5RMEaFnDyvtdQ37>();
		double num22 = 0.0;
		foreach (svX9s5RMEaFnDyvtdQ37 item9 in list2)
		{
			if (!(item9.start <= num22))
			{
				list3.Add(new svX9s5RMEaFnDyvtdQ37
				{
					start = num22,
					end = item9.start
				});
			}
			num22 = item9.end;
		}
		if (!(num22 >= physLength))
		{
			list3.Add(new svX9s5RMEaFnDyvtdQ37
			{
				start = num22,
				end = physLength
			});
		}
		for (int num23 = 0; num23 < list3.Count; num23++)
		{
			svX9s5RMEaFnDyvtdQ37 svX9s5RMEaFnDyvtdQ39 = list3[num23];
			double num24 = b9pCyJEpN38(shearWallTopologySegment_0, svX9s5RMEaFnDyvtdQ39.start, tU2Cy886Uw6.WebOffsetFromBoundary * pydCy1sHpjv, tU2Cy886Uw6.WebOffsetFromIntersection * pydCy1sHpjv);
			double num25 = b9pCyJEpN38(shearWallTopologySegment_0, svX9s5RMEaFnDyvtdQ39.end, tU2Cy886Uw6.WebOffsetFromBoundary * pydCy1sHpjv, tU2Cy886Uw6.WebOffsetFromIntersection * pydCy1sHpjv);
			double num26 = svX9s5RMEaFnDyvtdQ39.end - num25 - (svX9s5RMEaFnDyvtdQ39.start + num24);
			if (num26 > 0.0)
			{
				string key = $"Web_{num23}";
				string string_ = "FixedNumber";
				double num27 = 0.0;
				if (shearWallTopologySegment_0.Segment.ZoneQuantities.ContainsKey(key))
				{
					num27 = shearWallTopologySegment_0.Segment.ZoneQuantities[key];
				}
				else
				{
					num27 = (shearWallTopologySegment_0.Segment.DefaultZoneQuantities.ContainsKey(key) ? ((double)shearWallTopologySegment_0.Segment.DefaultZoneQuantities[key]) : ((double)((int)Math.Ceiling(num26 / double_9) + 1)));
				}
				double barModelDiameter = rebarBarType_2.BarModelDiameter;
				double barModelDiameter2 = rebarBarType_3.BarModelDiameter;
				double num28 = double_2 + barModelDiameter2 + barModelDiameter / 2.0;
				double num29 = thickness / 2.0 - num28;
				XYZ xyz_9 = physStart + shearWallTopologySegment_0.Dir * (svX9s5RMEaFnDyvtdQ39.start + num24) + shearWallTopologySegment_0.Norm * num29;
				XYZ xyz_10 = physStart + shearWallTopologySegment_0.Dir * (svX9s5RMEaFnDyvtdQ39.end - num25) + shearWallTopologySegment_0.Norm * num29;
				jm4CyQ6XbdE(shearWallTopologySegment_0, xyz_9, xyz_10, string_, num27, shearWallTopologySegment_0.Dir, rebarBarType_2, bool_0: false, double_2, double_3, double_4, double_5, double_6, "Thepchunhip");
				XYZ xyz_11 = physStart + shearWallTopologySegment_0.Dir * (svX9s5RMEaFnDyvtdQ39.start + num24) - shearWallTopologySegment_0.Norm * num29;
				XYZ xyz_12 = physStart + shearWallTopologySegment_0.Dir * (svX9s5RMEaFnDyvtdQ39.end - num25) - shearWallTopologySegment_0.Norm * num29;
				jm4CyQ6XbdE(shearWallTopologySegment_0, xyz_11, xyz_12, string_, num27, shearWallTopologySegment_0.Dir, rebarBarType_2, bool_0: true, double_2, double_3, double_4, double_5, double_6, "Thepchunhip");
				BGZCy2SA881(shearWallTopologySegment_0, physStart, svX9s5RMEaFnDyvtdQ39.start + num24, svX9s5RMEaFnDyvtdQ39.end - num25, double_10, string_, num27, shearWallTopologySegment_0.Dir, shearWallTopologySegment_0.Norm, shearWallTopologySegment_0.BotZ, shearWallTopologySegment_0.TopZ, shearWallTopologySegment_0.Thickness, double_2, rebarBarType_4, barModelDiameter, double_3, double_4, "ThepdaiClink");
			}
		}
		double num30 = rebarBarType_3?.BarModelDiameter ?? 0.0;
		XYZ xYZ = physStart + shearWallTopologySegment_0.Dir * (double_2 + num30 / 2.0);
		XYZ xYZ2 = physEnd - shearWallTopologySegment_0.Dir * (double_2 + num30 / 2.0);
		if (rebarBarType_3 == null)
		{
			return;
		}
		RebarHookTypeItem webHorizHook = shearWallTopologySegment_0.Story.WebHorizHook;
		object obj;
		if (webHorizHook != null)
		{
			obj = webHorizHook.RawType;
			if (obj != null)
			{
				goto IL_0e21;
			}
		}
		else
		{
			obj = null;
		}
		obj = new FilteredElementCollector(OlRCyWJnmVB).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) =>
		{
			if (h.Style != RebarStyle.StirrupTie)
			{
				return false;
			}
			return h.Name.Contains("135") || h.Name.Contains("180");
		}) ?? new FilteredElementCollector(OlRCyWJnmVB).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) => h.Style == RebarStyle.StirrupTie);
		goto IL_0e21;
		IL_0e21:
		RebarHookType rebarHookType = (RebarHookType)obj;
		if (shearWallTopologySegment_0.Segment.IsSubSegment || shearWallTopologySegment_0.Segment.Openings == null || shearWallTopologySegment_0.Segment.Openings.Count <= 0)
		{
			XYZ item = xYZ + shearWallTopologySegment_0.Norm * num3 + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_4);
			XYZ item2 = xYZ2 + shearWallTopologySegment_0.Norm * num3 + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_4);
			XYZ item3 = xYZ2 - shearWallTopologySegment_0.Norm * num3 + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_4);
			XYZ item4 = xYZ - shearWallTopologySegment_0.Norm * num3 + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_4);
			try
			{
				List<XYZ> list_2 = new List<XYZ> { item, item2, item3, item4 };
				List<Curve> curves = O7wCyfKBMmS(list_2, new XYZ(0.0, 0.0, 1.0));
				Rebar rebar = RebarApiCompat.CreateFromCurves(OlRCyWJnmVB, RebarStyle.StirrupTie, rebarBarType_3, rebarHookType, rebarHookType, shearWallTopologySegment_0.Segment.WallElement, new XYZ(0.0, 0.0, 1.0), curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: false, createNewShape: true);
				if (rebar == null)
				{
					return;
				}
				RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
				if (cxgCy7DftZR != null)
				{
					try
					{
						shapeDrivenAccessor.SetRebarShapeId(cxgCy7DftZR);
					}
					catch
					{
					}
				}
				double num31 = shearWallTopologySegment_0.TopZ - double_3 - (shearWallTopologySegment_0.BotZ + double_4);
				if (num31 > 0.0)
				{
					bool barsOnNormalSide = shapeDrivenAccessor.Normal.Z > 0.0;
					shapeDrivenAccessor.SetLayoutAsMaximumSpacing(double_8, num31, barsOnNormalSide, includeFirstBar: true, includeLastBar: true);
					int int_ = (int)Math.Ceiling(num31 / double_8) + 1;
					b7aCyvQrRNC(rebar, shearWallTopologySegment_0, "Thepdaibien", int_);
					chyCy5OOx0y.Add(rebar);
				}
				return;
			}
			catch
			{
				return;
			}
		}
		double num32 = shearWallTopologySegment_0.Segment.Openings.Max((ShearWallOpening op) => shearWallTopologySegment_0.BotZ + (op.OffsetZ + op.Height) * pydCy1sHpjv) - (shearWallTopologySegment_0.BotZ + double_4);
		if (!(num32 > 0.0))
		{
			return;
		}
		foreach (svX9s5RMEaFnDyvtdQ37 item10 in list3)
		{
			XYZ xYZ3 = physStart + shearWallTopologySegment_0.Dir * (item10.start + double_2 + num30 / 2.0);
			XYZ xYZ4 = physStart + shearWallTopologySegment_0.Dir * (item10.end - double_2 - num30 / 2.0);
			if (xYZ3.DistanceTo(xYZ4) < 0.1)
			{
				continue;
			}
			XYZ item5 = xYZ3 + shearWallTopologySegment_0.Norm * num3 + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_4);
			XYZ item6 = xYZ4 + shearWallTopologySegment_0.Norm * num3 + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_4);
			XYZ item7 = xYZ4 - shearWallTopologySegment_0.Norm * num3 + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_4);
			XYZ item8 = xYZ3 - shearWallTopologySegment_0.Norm * num3 + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_4);
			try
			{
				List<XYZ> list_3 = new List<XYZ> { item5, item6, item7, item8 };
				List<Curve> curves2 = O7wCyfKBMmS(list_3, new XYZ(0.0, 0.0, 1.0));
				Rebar rebar2 = RebarApiCompat.CreateFromCurves(OlRCyWJnmVB, RebarStyle.StirrupTie, rebarBarType_3, rebarHookType, rebarHookType, shearWallTopologySegment_0.Segment.WallElement, new XYZ(0.0, 0.0, 1.0), curves2, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: false, createNewShape: true);
				if (rebar2 == null)
				{
					continue;
				}
				RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar2.GetShapeDrivenAccessor();
				if (cxgCy7DftZR != null)
				{
					try
					{
						shapeDrivenAccessor2.SetRebarShapeId(cxgCy7DftZR);
					}
					catch
					{
					}
				}
				shapeDrivenAccessor2.SetLayoutAsMaximumSpacing(double_8, num32, shapeDrivenAccessor2.Normal.Z > 0.0, includeFirstBar: true, includeLastBar: true);
				int int_2 = (int)Math.Ceiling(num32 / double_8) + 1;
				b7aCyvQrRNC(rebar2, shearWallTopologySegment_0, "Thepdaibien_doan", int_2);
				chyCy5OOx0y.Add(rebar2);
			}
			catch
			{
			}
		}
	}

	private void V5SCyryD5HG(ShearWallTopologySegment shearWallTopologySegment_0, List<ShearWallTopologySegment> list_1, double double_2, double double_3, double double_4, RebarBarType rebarBarType_0, RebarBarType rebarBarType_1, RebarBarType rebarBarType_2, double double_5)
	{
		XYZ physStart = shearWallTopologySegment_0.PhysStart;
		XYZ physEnd = shearWallTopologySegment_0.PhysEnd;
		XYZ xYZ = shearWallTopologySegment_0.Dir;
		XYZ xYZ2 = shearWallTopologySegment_0.Norm;
		double num = shearWallTopologySegment_0.PhysLength;
		double thickness = shearWallTopologySegment_0.Thickness;
		double num2 = thickness / 2.0 - double_2;
		double extStart = shearWallTopologySegment_0.ExtStart;
		if (shearWallTopologySegment_0.Segment.IsSubSegment)
		{
			List<ShearWallTopologySegment> list = (from wi in list_1.Where((ShearWallTopologySegment wi) =>
				{
					if (wi.Story != shearWallTopologySegment_0.Story || wi.Segment == null)
					{
						return false;
					}
					if (wi.Segment.ParentWallId != 0 && wi.Segment.ParentWallId == shearWallTopologySegment_0.Segment.ParentWallId)
					{
						return true;
					}
					return !string.IsNullOrEmpty(wi.Segment.ParentWallName) && wi.Segment.ParentWallName == shearWallTopologySegment_0.Segment.ParentWallName;
				})
				orderby wi.Segment.SubSegmentIndex
				select wi).ToList();
			if (list.Count > 0)
			{
				physStart = list.First().PhysStart;
				physEnd = list.Last().PhysEnd;
				extStart = list.First().ExtStart;
				XYZ xYZ3 = physEnd - physStart;
				if (xYZ3.GetLength() > 0.001)
				{
					xYZ = xYZ3.Normalize();
					xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
					num = xYZ3.GetLength();
				}
			}
		}
		double num3 = rebarBarType_0?.BarModelDiameter ?? 0.0;
		double num4 = rebarBarType_1?.BarModelDiameter ?? 0.0;
		double num5 = double_2 + num4 + num3 / 2.0;
		double num6 = thickness / 2.0 - num5;
		double double_6 = ((rebarBarType_0 == null) ? 16.0 : (rebarBarType_0.BarModelDiameter / pydCy1sHpjv));
		double num7 = tU2Cy886Uw6.Pp7nqP4rWE9(double_6) * pydCy1sHpjv;
		RebarHookTypeItem bdTieHook = shearWallTopologySegment_0.Story.BdTieHook;
		object obj;
		if (bdTieHook != null)
		{
			obj = bdTieHook.RawType;
			if (obj != null)
			{
				goto IL_0117;
			}
		}
		else
		{
			obj = null;
		}
		obj = new FilteredElementCollector(OlRCyWJnmVB).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) =>
		{
			if (h.Style != RebarStyle.StirrupTie)
			{
				return false;
			}
			return h.Name.Contains("135") || h.Name.Contains("180");
		}) ?? new FilteredElementCollector(OlRCyWJnmVB).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) => h.Style == RebarStyle.StirrupTie);
		goto IL_0117;
		IL_0117:
		RebarHookType rebarHookType = (RebarHookType)obj;
		_ = shearWallTopologySegment_0.Story.WebHorizHook?.RawType;
		foreach (ShearWallOpening opening in shearWallTopologySegment_0.Segment.Openings)
		{
			double num8 = opening.OffsetX * pydCy1sHpjv + extStart;
			double num9 = (opening.OffsetX + opening.Width) * pydCy1sHpjv + extStart;
			double num10 = shearWallTopologySegment_0.BotZ + opening.OffsetZ * pydCy1sHpjv;
			double num11 = num10 + opening.Height * pydCy1sHpjv;
			double num12 = Math.Max(0.0, num8 - num7);
			double num13 = Math.Min(num, num9 + num7);
			double num14 = num11 + double_2 + num3 / 2.0;
			double num15 = shearWallTopologySegment_0.TopZ - double_2 - num3 / 2.0;
			double num16 = num11 + double_2;
			double num17 = shearWallTopologySegment_0.TopZ - double_2;
			List<ElementId> list2 = new List<ElementId>();
			List<ElementId> list3 = new List<ElementId>();
			if (rebarBarType_0 == null)
			{
				goto IL_032e;
			}
			double[] array = new double[2] { num14, num15 };
			foreach (double num19 in array)
			{
				if (!(num19 > shearWallTopologySegment_0.TopZ))
				{
					XYZ xyz_ = physStart + xYZ * num12 + xYZ2 * num6 + new XYZ(0.0, 0.0, num19);
					XYZ xyz_2 = physStart + xYZ * num13 + xYZ2 * num6 + new XYZ(0.0, 0.0, num19);
					Rebar rebar = DIPCyB5gg02(shearWallTopologySegment_0, xyz_, xyz_2, rebarBarType_0, "Theplanhto_4D16");
					if (rebar != null)
					{
						list2.Add(rebar.Id);
					}
					XYZ xyz_3 = physStart + xYZ * num12 - xYZ2 * num6 + new XYZ(0.0, 0.0, num19);
					XYZ xyz_4 = physStart + xYZ * num13 - xYZ2 * num6 + new XYZ(0.0, 0.0, num19);
					Rebar rebar2 = DIPCyB5gg02(shearWallTopologySegment_0, xyz_3, xyz_4, rebarBarType_0, "Theplanhto_4D16");
					if (rebar2 != null)
					{
						list2.Add(rebar2.Id);
					}
				}
			}
			RebarBarTypeItem diagonalMainBar = tU2Cy886Uw6.DiagonalMainBar;
			object obj2;
			if (diagonalMainBar != null)
			{
				obj2 = diagonalMainBar.RawType;
				if (obj2 != null)
				{
					goto IL_04fc;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = rebarBarType_0;
			goto IL_04fc;
			IL_051a:
			object obj3;
			RebarBarType rebarBarType = (RebarBarType)obj3;
			RebarHookTypeItem diagonalTieHook = tU2Cy886Uw6.DiagonalTieHook;
			object obj4;
			if (diagonalTieHook != null)
			{
				obj4 = diagonalTieHook.RawType;
				if (obj4 != null)
				{
					goto IL_0538;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = rebarHookType;
			goto IL_0538;
			IL_0538:
			RebarHookType rebarHookType2 = (RebarHookType)obj4;
			double num20 = ((tU2Cy886Uw6.DiagonalTieSpacing <= 0.0) ? (100.0 * pydCy1sHpjv) : (tU2Cy886Uw6.DiagonalTieSpacing * pydCy1sHpjv));
			RebarBarType rebarBarType2;
			double double_7;
			if (rebarBarType2 != null)
			{
				double_7 = rebarBarType2.BarModelDiameter / pydCy1sHpjv;
			}
			else
			{
				double_7 = ((tU2Cy886Uw6.CouplingBeamType != CouplingBeamDiagonalType.FullCrossCages) ? 16.0 : 20.0);
			}
			double num21 = tU2Cy886Uw6.UMjnqZ0IHv3(double_7) * pydCy1sHpjv;
			double double_8 = num - double_2;
			double num22 = Math.Max(200.0 * pydCy1sHpjv, shearWallTopologySegment_0.TopZ - shearWallTopologySegment_0.BotZ - opening.Height * pydCy1sHpjv);
			double double_9 = ((opening.OffsetZ <= 50.0) ? (shearWallTopologySegment_0.BotZ - num22 + double_2) : (shearWallTopologySegment_0.BotZ + double_2));
			double double_10 = shearWallTopologySegment_0.TopZ - double_2;
			object obj5;
			if (tU2Cy886Uw6.CouplingBeamType != CouplingBeamDiagonalType.FullCrossCages)
			{
				if (rebarBarType2 != null)
				{
					obj5 = rebarBarType2.Name;
					if (obj5 != null)
					{
						goto IL_063a;
					}
				}
				else
				{
					obj5 = null;
				}
				obj5 = "4D16";
				goto IL_063a;
			}
			double num23 = 20.0 * pydCy1sHpjv;
			double num24 = 140.0 * pydCy1sHpjv;
			double num25 = num6 * 0.6;
			List<Tuple<double, double, bool, bool>> list4 = new List<Tuple<double, double, bool, bool>>
			{
				Tuple.Create(num8, num11, item3: true, item4: true),
				Tuple.Create(num9, num11, item3: true, item4: false)
			};
			if (shearWallTopologySegment_0.Story.HasBottomCornerRebar || opening.OffsetZ > 50.0)
			{
				list4.Add(Tuple.Create(num8, num10, item3: false, item4: true));
				list4.Add(Tuple.Create(num9, num10, item3: false, item4: false));
			}
			foreach (Tuple<double, double, bool, bool> item13 in list4)
			{
				List<ElementId> list5 = new List<ElementId>();
				double item = item13.Item1;
				double item2 = item13.Item2;
				bool item3 = item13.Item3;
				bool item4 = item13.Item4;
				List<XYZ> list_2 = bSuCyh60OIg(physStart, xYZ, xYZ2, num25, item, item2, item3, item4, double_2, double_8, double_9, double_10, num21, num23);
				List<XYZ> list_3 = bSuCyh60OIg(physStart, xYZ, xYZ2, 0.0 - num25, item, item2, item3, item4, double_2, double_8, double_9, double_10, num21, num23);
				List<XYZ> list_4 = bSuCyh60OIg(physStart, xYZ, xYZ2, num25, item, item2, item3, item4, double_2, double_8, double_9, double_10, num21, num24);
				List<XYZ> list_5 = bSuCyh60OIg(physStart, xYZ, xYZ2, 0.0 - num25, item, item2, item3, item4, double_2, double_8, double_9, double_10, num21, num24);
				object obj6;
				if (rebarBarType2 != null)
				{
					obj6 = rebarBarType2.Name;
					if (obj6 != null)
					{
						goto IL_0981;
					}
				}
				else
				{
					obj6 = null;
				}
				obj6 = "4D20";
				goto IL_0981;
				IL_0981:
				string string_ = "Thepxiendam_" + (string?)obj6;
				Rebar rebar3 = T8ACyG3iUL4(shearWallTopologySegment_0, list_2, rebarBarType2, string_);
				Rebar rebar4 = T8ACyG3iUL4(shearWallTopologySegment_0, list_3, rebarBarType2, string_);
				Rebar rebar5 = T8ACyG3iUL4(shearWallTopologySegment_0, list_4, rebarBarType2, string_);
				Rebar rebar6 = T8ACyG3iUL4(shearWallTopologySegment_0, list_5, rebarBarType2, string_);
				if (rebar3 != null)
				{
					list5.Add(rebar3.Id);
				}
				if (rebar4 != null)
				{
					list5.Add(rebar4.Id);
				}
				if (rebar5 != null)
				{
					list5.Add(rebar5.Id);
				}
				if (rebar6 != null)
				{
					list5.Add(rebar6.Id);
				}
				if (rebarBarType != null)
				{
					double num26 = ((!item4) ? (-1.0) : 1.0);
					double num27 = ((!item3) ? (-1.0) : 1.0);
					XYZ xYZ4 = (num26 * xYZ + num27 * XYZ.BasisZ).Normalize();
					XYZ xYZ5 = ((0.0 - num26) * xYZ + num27 * XYZ.BasisZ).Normalize();
					XYZ xYZ6 = xYZ2;
					XYZ xYZ7 = physStart + xYZ * item + new XYZ(0.0, 0.0, item2);
					double num28 = rebarBarType2?.BarModelDiameter ?? (20.0 * pydCy1sHpjv);
					double num29 = rebarBarType?.BarModelDiameter ?? (8.0 * pydCy1sHpjv);
					double num30 = (num28 + num29) / 2.0;
					double num31 = num23 - num30;
					double num32 = num24 + num30;
					double num33 = num25 + num30;
					double num34 = 0.0 - num25 - num30;
					double num35 = num21 * 0.75;
					int num36 = (int)Math.Max(3.0, num35 / num20);
					double num37 = num35 / (double)Math.Max(1, num36 - 1);
					double num38 = (0.0 - num21) * 0.25;
					for (int num39 = 0; num39 < num36; num39++)
					{
						double num40 = num38 + (double)num39 * num37;
						XYZ item5 = xYZ7 + xYZ4 * num40 + xYZ5 * num31 + xYZ6 * num33;
						XYZ item6 = xYZ7 + xYZ4 * num40 + xYZ5 * num32 + xYZ6 * num33;
						XYZ item7 = xYZ7 + xYZ4 * num40 + xYZ5 * num32 + xYZ6 * num34;
						XYZ item8 = xYZ7 + xYZ4 * num40 + xYZ5 * num31 + xYZ6 * num34;
						try
						{
							List<XYZ> list_6 = new List<XYZ> { item5, item6, item7, item8 };
							List<Curve> curves = O7wCyfKBMmS(list_6, xYZ4);
							Rebar rebar7 = RebarApiCompat.CreateFromCurves(OlRCyWJnmVB, RebarStyle.StirrupTie, rebarBarType, rebarHookType2, rebarHookType2, shearWallTopologySegment_0.Segment.WallElement, xYZ4, curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: false, createNewShape: true);
							if (rebar7 != null)
							{
								b7aCyvQrRNC(rebar7, shearWallTopologySegment_0, "Thepdaidamxien");
								chyCy5OOx0y.Add(rebar7);
								list5.Add(rebar7.Id);
							}
						}
						catch
						{
						}
					}
				}
				if (list5.Count <= 1)
				{
					continue;
				}
				try
				{
					Group obj8 = OlRCyWJnmVB.Create.NewGroup(list5);
					if (obj8 == null || obj8.GroupType == null)
					{
						continue;
					}
					string value = ((!item3) ? "Bot" : "Top") + ((!item4) ? "Right" : "Left");
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 4);
					defaultInterpolatedStringHandler.AppendLiteral("RebarGroup_DamXien_");
					ShearWallStory story = shearWallTopologySegment_0.Story;
					object obj9;
					if (story != null)
					{
						obj9 = story.LevelName;
						if (obj9 != null)
						{
							goto IL_0a85;
						}
					}
					else
					{
						obj9 = null;
					}
					obj9 = "L";
					goto IL_0a85;
					IL_0a85:
					defaultInterpolatedStringHandler.AppendFormatted((string?)obj9);
					defaultInterpolatedStringHandler.AppendLiteral("_");
					defaultInterpolatedStringHandler.AppendFormatted(opening.Name);
					defaultInterpolatedStringHandler.AppendLiteral("_");
					defaultInterpolatedStringHandler.AppendFormatted(value);
					defaultInterpolatedStringHandler.AppendLiteral("_");
					defaultInterpolatedStringHandler.AppendFormatted(Guid.NewGuid().ToString().Substring(0, 4));
					string name = defaultInterpolatedStringHandler.ToStringAndClear();
					try
					{
						obj8.GroupType.Name = name;
					}
					catch
					{
					}
				}
				catch
				{
				}
			}
			goto IL_032e;
			IL_04fc:
			rebarBarType2 = (RebarBarType)obj2;
			RebarBarTypeItem diagonalTieBar = tU2Cy886Uw6.DiagonalTieBar;
			if (diagonalTieBar != null)
			{
				obj3 = diagonalTieBar.RawType;
				if (obj3 != null)
				{
					goto IL_051a;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = rebarBarType_1;
			goto IL_051a;
			IL_063a:
			string string_2 = "Thepxiengoc_" + (string?)obj5;
			array = new double[2] { -1.0, 1.0 };
			for (int num18 = 0; num18 < array.Length; num18++)
			{
				double double_11 = array[num18] * num6;
				List<XYZ> list_7 = bSuCyh60OIg(physStart, xYZ, xYZ2, double_11, num8, num11, bool_0: true, bool_1: true, double_2, double_8, double_9, double_10, num21);
				Rebar rebar8 = T8ACyG3iUL4(shearWallTopologySegment_0, list_7, rebarBarType2, string_2);
				if (rebar8 != null)
				{
					list3.Add(rebar8.Id);
				}
				List<XYZ> list_8 = bSuCyh60OIg(physStart, xYZ, xYZ2, double_11, num9, num11, bool_0: true, bool_1: false, double_2, double_8, double_9, double_10, num21);
				Rebar rebar9 = T8ACyG3iUL4(shearWallTopologySegment_0, list_8, rebarBarType2, string_2);
				if (rebar9 != null)
				{
					list3.Add(rebar9.Id);
				}
				if (shearWallTopologySegment_0.Story.HasBottomCornerRebar || opening.OffsetZ > 50.0)
				{
					List<XYZ> list_9 = bSuCyh60OIg(physStart, xYZ, xYZ2, double_11, num8, num10, bool_0: false, bool_1: true, double_2, double_8, double_9, double_10, num21);
					Rebar rebar10 = T8ACyG3iUL4(shearWallTopologySegment_0, list_9, rebarBarType2, string_2);
					if (rebar10 != null)
					{
						list3.Add(rebar10.Id);
					}
					List<XYZ> list_10 = bSuCyh60OIg(physStart, xYZ, xYZ2, double_11, num9, num10, bool_0: false, bool_1: false, double_2, double_8, double_9, double_10, num21);
					Rebar rebar11 = T8ACyG3iUL4(shearWallTopologySegment_0, list_10, rebarBarType2, string_2);
					if (rebar11 != null)
					{
						list3.Add(rebar11.Id);
					}
				}
			}
			if (list3.Count > 1)
			{
				try
				{
					Group obj12 = OlRCyWJnmVB.Create.NewGroup(list3);
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2;
					object obj13;
					if (obj12 != null && obj12.GroupType != null)
					{
						defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(25, 3);
						defaultInterpolatedStringHandler2.AppendLiteral("RebarGroup_ThepXienGoc_");
						ShearWallStory story2 = shearWallTopologySegment_0.Story;
						if (story2 != null)
						{
							obj13 = story2.LevelName;
							if (obj13 != null)
							{
								goto IL_0f73;
							}
						}
						else
						{
							obj13 = null;
						}
						obj13 = "L";
						goto IL_0f73;
					}
					goto end_IL_0f1d;
					IL_0f73:
					defaultInterpolatedStringHandler2.AppendFormatted((string?)obj13);
					defaultInterpolatedStringHandler2.AppendLiteral("_");
					defaultInterpolatedStringHandler2.AppendFormatted(opening.Name);
					defaultInterpolatedStringHandler2.AppendLiteral("_");
					defaultInterpolatedStringHandler2.AppendFormatted(Guid.NewGuid().ToString().Substring(0, 4));
					string name2 = defaultInterpolatedStringHandler2.ToStringAndClear();
					try
					{
						obj12.GroupType.Name = name2;
					}
					catch
					{
					}
					end_IL_0f1d:;
				}
				catch
				{
				}
			}
			goto IL_032e;
			IL_032e:
			double num41 = num9 - num8;
			if (num41 > 0.1 && rebarBarType_1 != null && num17 > num16 + 20.0 * pydCy1sHpjv)
			{
				double num42 = Math.Max(0.05, num41 - 100.0 * pydCy1sHpjv);
				double num43 = num8 + 50.0 * pydCy1sHpjv;
				XYZ item9 = physStart + xYZ * num43 + xYZ2 * num2 + new XYZ(0.0, 0.0, num16);
				XYZ item10 = physStart + xYZ * num43 + xYZ2 * num2 + new XYZ(0.0, 0.0, num17);
				XYZ item11 = physStart + xYZ * num43 - xYZ2 * num2 + new XYZ(0.0, 0.0, num17);
				XYZ item12 = physStart + xYZ * num43 - xYZ2 * num2 + new XYZ(0.0, 0.0, num16);
				try
				{
					List<XYZ> list_11 = new List<XYZ> { item9, item10, item11, item12 };
					List<Curve> curves2 = O7wCyfKBMmS(list_11, xYZ);
					Rebar rebar12 = RebarApiCompat.CreateFromCurves(OlRCyWJnmVB, RebarStyle.StirrupTie, rebarBarType_1, rebarHookType, rebarHookType, shearWallTopologySegment_0.Segment.WallElement, xYZ, curves2, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: false, createNewShape: true);
					if (rebar12 != null)
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor = rebar12.GetShapeDrivenAccessor();
						if (cxgCy7DftZR != null)
						{
							try
							{
								shapeDrivenAccessor.SetRebarShapeId(cxgCy7DftZR);
							}
							catch
							{
							}
						}
						bool barsOnNormalSide = shapeDrivenAccessor.Normal.DotProduct(xYZ) > 0.0;
						shapeDrivenAccessor.SetLayoutAsMaximumSpacing(200.0 * pydCy1sHpjv, num42, barsOnNormalSide, includeFirstBar: true, includeLastBar: true);
						int int_ = (int)Math.Ceiling(num42 / (200.0 * pydCy1sHpjv)) + 1;
						b7aCyvQrRNC(rebar12, shearWallTopologySegment_0, "Thepdailanhto_D8", int_);
						chyCy5OOx0y.Add(rebar12);
						list2.Add(rebar12.Id);
					}
				}
				catch
				{
				}
			}
			if (rebarBarType_2 != null && double_5 > 0.001)
			{
				for (double num44 = num14 + double_5; num44 <= num15 - double_5 * 0.4; num44 += double_5)
				{
					XYZ xyz_5 = physStart + xYZ * num12 + xYZ2 * num6 + new XYZ(0.0, 0.0, num44);
					XYZ xyz_6 = physStart + xYZ * num13 + xYZ2 * num6 + new XYZ(0.0, 0.0, num44);
					Rebar rebar13 = DIPCyB5gg02(shearWallTopologySegment_0, xyz_5, xyz_6, rebarBarType_2, "Thephong_lanhto");
					if (rebar13 != null)
					{
						list2.Add(rebar13.Id);
					}
					XYZ xyz_7 = physStart + xYZ * num12 - xYZ2 * num6 + new XYZ(0.0, 0.0, num44);
					XYZ xyz_8 = physStart + xYZ * num13 - xYZ2 * num6 + new XYZ(0.0, 0.0, num44);
					Rebar rebar14 = DIPCyB5gg02(shearWallTopologySegment_0, xyz_7, xyz_8, rebarBarType_2, "Thephong_lanhto");
					if (rebar14 != null)
					{
						list2.Add(rebar14.Id);
					}
				}
			}
			if (list2.Count <= 1)
			{
				continue;
			}
			try
			{
				Group obj18 = OlRCyWJnmVB.Create.NewGroup(list2);
				if (obj18 == null || obj18.GroupType == null)
				{
					continue;
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(20, 3);
				defaultInterpolatedStringHandler3.AppendLiteral("RebarGroup_LanhTo_");
				ShearWallStory story3 = shearWallTopologySegment_0.Story;
				object obj19;
				if (story3 != null)
				{
					obj19 = story3.LevelName;
					if (obj19 != null)
					{
						goto IL_02aa;
					}
				}
				else
				{
					obj19 = null;
				}
				obj19 = "L";
				goto IL_02aa;
				IL_02aa:
				defaultInterpolatedStringHandler3.AppendFormatted((string?)obj19);
				defaultInterpolatedStringHandler3.AppendLiteral("_");
				defaultInterpolatedStringHandler3.AppendFormatted(opening.Name);
				defaultInterpolatedStringHandler3.AppendLiteral("_");
				defaultInterpolatedStringHandler3.AppendFormatted(Guid.NewGuid().ToString().Substring(0, 4));
				string name3 = defaultInterpolatedStringHandler3.ToStringAndClear();
				try
				{
					obj18.GroupType.Name = name3;
				}
				catch
				{
				}
			}
			catch
			{
			}
		}
	}

	private void surCyXAhE2a(ShearWallTopologySegment shearWallTopologySegment_0, double double_2, double double_3, double double_4, double double_5, XYZ xyz_0, double double_6, double double_7, double double_8, double double_9, double double_10, RebarBarType rebarBarType_0, RebarBarType rebarBarType_1, RebarBarType rebarBarType_2, double double_11, double double_12, int int_0)
	{
		double num = ((!shearWallTopologySegment_0.LcMidLeft.HasValue) ? 0.0 : shearWallTopologySegment_0.LcMidLeft.Value);
		double num2 = ((!shearWallTopologySegment_0.LcMidRight.HasValue) ? 0.0 : shearWallTopologySegment_0.LcMidRight.Value);
		if (!(num > 0.0) && num2 <= 0.0 && double_3 <= 0.0)
		{
			return;
		}
		XYZ xYZ = shearWallTopologySegment_0.Start + shearWallTopologySegment_0.Dir * double_2;
		XYZ dir = shearWallTopologySegment_0.Dir;
		double thickness = shearWallTopologySegment_0.Thickness;
		double num3 = thickness / 2.0 - double_6;
		double num4 = ((num <= 0.0) ? (double_3 / 2.0) : (num + double_3 / 2.0));
		double num5 = ((num2 <= 0.0) ? (double_3 / 2.0) : (num2 + double_3 / 2.0));
		double num6 = rebarBarType_1?.BarModelDiameter ?? 0.0;
		double num7 = rebarBarType_0?.BarModelDiameter ?? 0.0;
		double num8 = double_6 + num6 + num7 / 2.0;
		double num9 = num6 / 2.0 + num7 / 2.0;
		double num10 = ((tU2Cy886Uw6.BoundaryOffsetFromIntersection <= 0.0) ? num9 : (tU2Cy886Uw6.BoundaryOffsetFromIntersection * pydCy1sHpjv));
		double num11 = thickness / 2.0 - num8;
		XYZ item = xYZ + dir * num5 - shearWallTopologySegment_0.Norm * num3 + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_8);
		XYZ item2 = xYZ + dir * num5 + shearWallTopologySegment_0.Norm * num3 + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_8);
		XYZ item3 = xYZ - dir * num4 + shearWallTopologySegment_0.Norm * num3 + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_8);
		XYZ item4 = xYZ - dir * num4 - shearWallTopologySegment_0.Norm * num3 + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_8);
		if (!(num <= 0.0) || num2 > 0.0)
		{
			try
			{
				List<XYZ> list_ = new List<XYZ> { item, item2, item3, item4 };
				List<Curve> curves = O7wCyfKBMmS(list_, new XYZ(0.0, 0.0, 1.0));
				RebarHookTypeItem bdTieHook = shearWallTopologySegment_0.Story.BdTieHook;
				object obj;
				if (bdTieHook == null)
				{
					obj = null;
				}
				else
				{
					obj = bdTieHook.RawType;
					if (obj != null)
					{
						goto IL_036c;
					}
				}
				obj = new FilteredElementCollector(OlRCyWJnmVB).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) =>
				{
					if (h.Style != RebarStyle.StirrupTie)
					{
						return false;
					}
					return h.Name.Contains("135") || h.Name.Contains("180");
				}) ?? new FilteredElementCollector(OlRCyWJnmVB).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) => h.Style == RebarStyle.StirrupTie);
				goto IL_036c;
				IL_036c:
				RebarHookType rebarHookType = (RebarHookType)obj;
				Rebar rebar = RebarApiCompat.CreateFromCurves(OlRCyWJnmVB, RebarStyle.StirrupTie, rebarBarType_1, rebarHookType, rebarHookType, shearWallTopologySegment_0.Segment.WallElement, new XYZ(0.0, 0.0, 1.0), curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: false, createNewShape: true);
				if (rebar != null)
				{
					RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
					if (cxgCy7DftZR != null)
					{
						try
						{
							shapeDrivenAccessor.SetRebarShapeId(cxgCy7DftZR);
						}
						catch
						{
						}
					}
					double num12 = shearWallTopologySegment_0.TopZ - double_7 - (shearWallTopologySegment_0.BotZ + double_8);
					int int_1 = 1;
					if (!(num12 <= 0.0))
					{
						bool barsOnNormalSide = shapeDrivenAccessor.Normal.Z > 0.0;
						shapeDrivenAccessor.SetLayoutAsMaximumSpacing(double_11, num12, barsOnNormalSide, includeFirstBar: true, includeLastBar: true);
						int_1 = (int)Math.Ceiling(num12 / double_11) + 1;
					}
					b7aCyvQrRNC(rebar, shearWallTopologySegment_0, "Thepdaibien", int_1);
					chyCy5OOx0y.Add(rebar);
				}
			}
			catch
			{
			}
		}
		string string_ = "FixedNumber";
		double num13 = 0.0;
		if (shearWallTopologySegment_0.Segment.ZoneQuantities.ContainsKey($"Bd_Mid_{int_0}_Left"))
		{
			num13 = shearWallTopologySegment_0.Segment.ZoneQuantities[$"Bd_Mid_{int_0}_Left"];
		}
		else if (!shearWallTopologySegment_0.Segment.DefaultZoneQuantities.ContainsKey($"Bd_Mid_{int_0}_Left"))
		{
			double num14 = num4 - num9 - (double_3 / 2.0 + num10);
			num13 = ((!(num14 <= 0.0)) ? ((int)Math.Ceiling(num14 / double_11) + 1) : 0);
		}
		else
		{
			num13 = shearWallTopologySegment_0.Segment.DefaultZoneQuantities[$"Bd_Mid_{int_0}_Left"];
		}
		string string_2 = "FixedNumber";
		double num15 = 0.0;
		if (!shearWallTopologySegment_0.Segment.ZoneQuantities.ContainsKey($"Bd_Mid_{int_0}_Right"))
		{
			if (!shearWallTopologySegment_0.Segment.DefaultZoneQuantities.ContainsKey($"Bd_Mid_{int_0}_Right"))
			{
				double num16 = num5 - num9 - (double_3 / 2.0 + num10);
				num15 = ((!(num16 <= 0.0)) ? ((int)Math.Ceiling(num16 / double_11) + 1) : 0);
			}
			else
			{
				num15 = shearWallTopologySegment_0.Segment.DefaultZoneQuantities[$"Bd_Mid_{int_0}_Right"];
			}
		}
		else
		{
			num15 = shearWallTopologySegment_0.Segment.ZoneQuantities[$"Bd_Mid_{int_0}_Right"];
		}
		if (!(num <= 0.0))
		{
			int num17 = (shearWallTopologySegment_0.Segment.ZoneTransverseCount.ContainsKey($"Bd_Mid_{int_0}_Left") ? shearWallTopologySegment_0.Segment.ZoneTransverseCount[$"Bd_Mid_{int_0}_Left"] : 2);
			if (num17 < 2)
			{
				num17 = 2;
			}
			XYZ xyz_1 = xYZ - dir * (num4 - num9) + shearWallTopologySegment_0.Norm * num11;
			XYZ xyz_2 = xYZ - dir * (double_3 / 2.0 + num10) + shearWallTopologySegment_0.Norm * num11;
			jm4CyQ6XbdE(shearWallTopologySegment_0, xyz_1, xyz_2, string_, num13, dir, rebarBarType_0, bool_0: false, double_6, double_7, double_8, double_9, double_10, "Thepchubien");
			XYZ xyz_3 = xYZ - dir * (num4 - num9) - shearWallTopologySegment_0.Norm * num11;
			XYZ xyz_4 = xYZ - dir * (double_3 / 2.0 + num10) - shearWallTopologySegment_0.Norm * num11;
			jm4CyQ6XbdE(shearWallTopologySegment_0, xyz_3, xyz_4, string_, num13, dir, rebarBarType_0, bool_0: true, double_6, double_7, double_8, double_9, double_10, "Thepchubien");
			if (num17 > 2)
			{
				int num18 = num17 - 2;
				double num19 = 2.0 * num11 / (double)(num17 - 1);
				for (int num20 = 1; num20 <= num18; num20++)
				{
					double num21 = num11 - (double)num20 * num19;
					XYZ xYZ2 = xYZ - dir * (num4 - num9) + shearWallTopologySegment_0.Norm * num21;
					jm4CyQ6XbdE(shearWallTopologySegment_0, xYZ2, xYZ2, "FixedNumber", 1.0, dir, rebarBarType_0, bool_0: false, double_6, double_7, double_8, double_9, double_10, "Thepchubien");
					XYZ xYZ3 = xYZ - dir * (double_3 / 2.0 + num10) + shearWallTopologySegment_0.Norm * num21;
					jm4CyQ6XbdE(shearWallTopologySegment_0, xYZ3, xYZ3, "FixedNumber", 1.0, dir, rebarBarType_0, bool_0: true, double_6, double_7, double_8, double_9, double_10, "Thepchubien");
				}
			}
			BGZCy2SA881(shearWallTopologySegment_0, xYZ, 0.0 - num4 + num9, (0.0 - double_3) / 2.0 - num10, double_12, string_, num13, dir, shearWallTopologySegment_0.Norm, shearWallTopologySegment_0.BotZ, shearWallTopologySegment_0.TopZ, shearWallTopologySegment_0.Thickness, double_6, rebarBarType_2, num7, double_7, double_8, "ThepdaiClink");
		}
		int num22 = tU2Cy886Uw6.ConnVertCountY;
		if (num22 < 2)
		{
			num22 = 2;
		}
		double num23 = ((num22 <= 1) ? 0.0 : (2.0 * num11 / (double)(num22 - 1)));
		for (int num24 = 0; num24 < num22; num24++)
		{
			double num25 = num11 - (double)num24 * num23;
			XYZ xYZ4 = xYZ - dir * (double_3 / 2.0 - num8) + shearWallTopologySegment_0.Norm * num25;
			XYZ xYZ5 = xYZ + dir * (double_3 / 2.0 - num8) + shearWallTopologySegment_0.Norm * num25;
			bool bool_ = num24 >= num22 / 2;
			if (num24 <= 0 || num24 >= num22 - 1)
			{
				jm4CyQ6XbdE(shearWallTopologySegment_0, xYZ4, xYZ5, "FixedNumber", tU2Cy886Uw6.ConnVertCountX, dir, rebarBarType_0, bool_, double_6, double_7, double_8, double_9, double_10, "Thepchubien");
				continue;
			}
			jm4CyQ6XbdE(shearWallTopologySegment_0, xYZ4, xYZ4, "FixedNumber", 1.0, dir, rebarBarType_0, bool_, double_6, double_7, double_8, double_9, double_10, "Thepchubien");
			if (tU2Cy886Uw6.ConnVertCountX > 1)
			{
				jm4CyQ6XbdE(shearWallTopologySegment_0, xYZ5, xYZ5, "FixedNumber", 1.0, dir, rebarBarType_0, bool_, double_6, double_7, double_8, double_9, double_10, "Thepchubien");
			}
		}
		if (!(num2 > 0.0))
		{
			return;
		}
		int num26 = ((!shearWallTopologySegment_0.Segment.ZoneTransverseCount.ContainsKey($"Bd_Mid_{int_0}_Right")) ? 2 : shearWallTopologySegment_0.Segment.ZoneTransverseCount[$"Bd_Mid_{int_0}_Right"]);
		if (num26 < 2)
		{
			num26 = 2;
		}
		XYZ xyz_5 = xYZ + dir * (double_3 / 2.0 + num10) + shearWallTopologySegment_0.Norm * num11;
		XYZ xyz_6 = xYZ + dir * (num5 - num9) + shearWallTopologySegment_0.Norm * num11;
		jm4CyQ6XbdE(shearWallTopologySegment_0, xyz_5, xyz_6, string_2, num15, dir, rebarBarType_0, bool_0: false, double_6, double_7, double_8, double_9, double_10, "Thepchubien");
		XYZ xyz_7 = xYZ + dir * (double_3 / 2.0 + num10) - shearWallTopologySegment_0.Norm * num11;
		XYZ xyz_8 = xYZ + dir * (num5 - num9) - shearWallTopologySegment_0.Norm * num11;
		jm4CyQ6XbdE(shearWallTopologySegment_0, xyz_7, xyz_8, string_2, num15, dir, rebarBarType_0, bool_0: true, double_6, double_7, double_8, double_9, double_10, "Thepchubien");
		if (num26 > 2)
		{
			int num27 = num26 - 2;
			double num28 = 2.0 * num11 / (double)(num26 - 1);
			for (int num29 = 1; num29 <= num27; num29++)
			{
				double num30 = num11 - (double)num29 * num28;
				XYZ xYZ6 = xYZ + dir * (double_3 / 2.0 + num10) + shearWallTopologySegment_0.Norm * num30;
				jm4CyQ6XbdE(shearWallTopologySegment_0, xYZ6, xYZ6, "FixedNumber", 1.0, dir, rebarBarType_0, bool_0: false, double_6, double_7, double_8, double_9, double_10, "Thepchubien");
				XYZ xYZ7 = xYZ + dir * (num5 - num9) + shearWallTopologySegment_0.Norm * num30;
				jm4CyQ6XbdE(shearWallTopologySegment_0, xYZ7, xYZ7, "FixedNumber", 1.0, dir, rebarBarType_0, bool_0: true, double_6, double_7, double_8, double_9, double_10, "Thepchubien");
			}
		}
		BGZCy2SA881(shearWallTopologySegment_0, xYZ, double_3 / 2.0 + num10, num5 - num9, double_12, string_2, num15, dir, shearWallTopologySegment_0.Norm, shearWallTopologySegment_0.BotZ, shearWallTopologySegment_0.TopZ, shearWallTopologySegment_0.Thickness, double_6, rebarBarType_2, num7, double_7, double_8, "ThepdaiClink");
	}

	private void Hd5Cy0G14Th(ShearWallTopologySegment shearWallTopologySegment_0, XYZ xyz_0, bool bool_0, double double_2, double double_3, double double_4, int int_0, double double_5, double double_6, double double_7, double double_8, double double_9, RebarBarType rebarBarType_0, RebarBarType rebarBarType_1, RebarBarType rebarBarType_2, double double_10, double double_11, double double_12, double double_13)
	{
		if (!(double_2 > 0.0) && double_4 <= 0.0)
		{
			return;
		}
		double thickness = shearWallTopologySegment_0.Thickness;
		XYZ dir = shearWallTopologySegment_0.Dir;
		XYZ norm = shearWallTopologySegment_0.Norm;
		XYZ xYZ = ((!bool_0) ? (-dir) : dir);
		double num = thickness / 2.0 - double_5;
		double num2 = rebarBarType_1?.BarModelDiameter ?? 0.0;
		double num3 = rebarBarType_0?.BarModelDiameter ?? 0.0;
		XYZ xYZ2 = xyz_0 + xYZ * (double_5 + num2 / 2.0);
		XYZ xYZ3 = xyz_0 + xYZ * (double_4 + double_2);
		double num4 = double_5 + num2 + num3 / 2.0;
		double num5 = num2 / 2.0 + num3 / 2.0;
		double num6 = ((tU2Cy886Uw6.BoundaryOffsetFromIntersection <= 0.0) ? num5 : (tU2Cy886Uw6.BoundaryOffsetFromIntersection * pydCy1sHpjv));
		double num7 = thickness / 2.0 - num4;
		XYZ item = xYZ3 - norm * num + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_7);
		XYZ item2 = xYZ3 + norm * num + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_7);
		XYZ item3 = xYZ2 + norm * num + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_7);
		XYZ item4 = xYZ2 - norm * num + new XYZ(0.0, 0.0, shearWallTopologySegment_0.BotZ + double_7);
		if (!(double_2 <= 0.0))
		{
			try
			{
				List<XYZ> list_ = new List<XYZ> { item, item4, item3, item2 };
				List<Curve> curves = O7wCyfKBMmS(list_, new XYZ(0.0, 0.0, 1.0));
				RebarHookTypeItem bdTieHook = shearWallTopologySegment_0.Story.BdTieHook;
				object obj;
				if (bdTieHook != null)
				{
					obj = bdTieHook.RawType;
					if (obj != null)
					{
						goto IL_06f5;
					}
				}
				else
				{
					obj = null;
				}
				obj = new FilteredElementCollector(OlRCyWJnmVB).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) =>
				{
					if (h.Style != RebarStyle.StirrupTie)
					{
						return false;
					}
					return h.Name.Contains("135") || h.Name.Contains("180");
				}) ?? new FilteredElementCollector(OlRCyWJnmVB).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) => h.Style == RebarStyle.StirrupTie);
				goto IL_06f5;
				IL_06f5:
				RebarHookType rebarHookType = (RebarHookType)obj;
				Rebar rebar = RebarApiCompat.CreateFromCurves(OlRCyWJnmVB, RebarStyle.StirrupTie, rebarBarType_1, rebarHookType, rebarHookType, shearWallTopologySegment_0.Segment.WallElement, new XYZ(0.0, 0.0, 1.0), curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: false, createNewShape: true);
				if (rebar != null)
				{
					RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
					if (cxgCy7DftZR != null)
					{
						try
						{
							shapeDrivenAccessor.SetRebarShapeId(cxgCy7DftZR);
						}
						catch
						{
						}
					}
					double num8 = shearWallTopologySegment_0.TopZ - double_6 - (shearWallTopologySegment_0.BotZ + double_7);
					int int_1 = 1;
					if (!(num8 <= 0.0))
					{
						bool barsOnNormalSide = shapeDrivenAccessor.Normal.Z > 0.0;
						shapeDrivenAccessor.SetLayoutAsMaximumSpacing(double_10, num8, barsOnNormalSide, includeFirstBar: true, includeLastBar: true);
						int_1 = (int)Math.Ceiling(num8 / double_10) + 1;
					}
					b7aCyvQrRNC(rebar, shearWallTopologySegment_0, "Thepdaibien", int_1);
					chyCy5OOx0y.Add(rebar);
				}
			}
			catch
			{
			}
		}
		if (!(double_2 <= 0.0))
		{
			string key = ((!bool_0) ? "Bd_End" : "Bd_Start");
			string string_ = "FixedNumber";
			double num9 = ((double_4 == 0.0) ? num4 : (double_4 + num6));
			double num10 = double_4 + double_2 - num5;
			double num11 = num10 - num9;
			double double_14 = (shearWallTopologySegment_0.Segment.ZoneQuantities.ContainsKey(key) ? shearWallTopologySegment_0.Segment.ZoneQuantities[key] : (shearWallTopologySegment_0.Segment.DefaultZoneQuantities.ContainsKey(key) ? shearWallTopologySegment_0.Segment.DefaultZoneQuantities[key] : ((num11 <= 0.0) ? 2 : ((int)Math.Ceiling(num11 / double_10) + 1))));
			int num12 = (shearWallTopologySegment_0.Segment.ZoneTransverseCount.ContainsKey(key) ? shearWallTopologySegment_0.Segment.ZoneTransverseCount[key] : 2);
			if (num12 < 2)
			{
				num12 = 2;
			}
			XYZ xyz_1 = xyz_0 + xYZ * num9 + norm * num7;
			XYZ xyz_2 = xyz_0 + xYZ * num10 + norm * num7;
			jm4CyQ6XbdE(shearWallTopologySegment_0, xyz_1, xyz_2, string_, double_14, xYZ, rebarBarType_0, bool_0: false, double_5, double_6, double_7, double_8, double_9, "Thepchubien");
			XYZ xyz_3 = xyz_0 + xYZ * num9 - norm * num7;
			XYZ xyz_4 = xyz_0 + xYZ * num10 - norm * num7;
			jm4CyQ6XbdE(shearWallTopologySegment_0, xyz_3, xyz_4, string_, double_14, xYZ, rebarBarType_0, bool_0: true, double_5, double_6, double_7, double_8, double_9, "Thepchubien");
			if (num12 > 2)
			{
				int num13 = num12 - 2;
				double num14 = 2.0 * num7 / (double)(num12 - 1);
				for (int num15 = 1; num15 <= num13; num15++)
				{
					double num16 = num7 - (double)num15 * num14;
					XYZ xYZ4 = xyz_0 + xYZ * num9 + norm * num16;
					jm4CyQ6XbdE(shearWallTopologySegment_0, xYZ4, xYZ4, "FixedNumber", 1.0, xYZ, rebarBarType_0, bool_0: false, double_5, double_6, double_7, double_8, double_9, "Thepchubien");
					XYZ xYZ5 = xyz_0 + xYZ * num10 + norm * num16;
					jm4CyQ6XbdE(shearWallTopologySegment_0, xYZ5, xYZ5, "FixedNumber", 1.0, xYZ, rebarBarType_0, bool_0: true, double_5, double_6, double_7, double_8, double_9, "Thepchubien");
				}
			}
		}
		if (!(double_2 <= 0.0))
		{
			string key2 = ((!bool_0) ? "Bd_End" : "Bd_Start");
			string string_2 = "FixedNumber";
			double num17 = ((double_4 == 0.0) ? num4 : (double_4 + num6));
			double num18 = double_4 + double_2 - num5;
			double num19 = num18 - num17;
			double double_15 = ((!shearWallTopologySegment_0.Segment.ZoneQuantities.ContainsKey(key2)) ? (shearWallTopologySegment_0.Segment.DefaultZoneQuantities.ContainsKey(key2) ? shearWallTopologySegment_0.Segment.DefaultZoneQuantities[key2] : ((num19 <= 0.0) ? 2 : ((int)Math.Ceiling(num19 / double_10) + 1))) : shearWallTopologySegment_0.Segment.ZoneQuantities[key2]);
			BGZCy2SA881(shearWallTopologySegment_0, xyz_0, num17, num18, double_13, string_2, double_15, xYZ, shearWallTopologySegment_0.Norm, shearWallTopologySegment_0.BotZ, shearWallTopologySegment_0.TopZ, shearWallTopologySegment_0.Thickness, double_5, rebarBarType_2, num3, double_6, double_7, "ThepdaiClink");
		}
		if (double_4 <= 0.0 || int_0 == -1)
		{
			return;
		}
		bool flag = false;
		ShearWallTopologySegment shearWallTopologySegment = ((!bool_0) ? shearWallTopologySegment_0.ConnEnd : shearWallTopologySegment_0.ConnStart);
		if (shearWallTopologySegment != null && ((shearWallTopologySegment.ConnStart != null && shearWallTopologySegment.ConnStart.Id == shearWallTopologySegment_0.Id) || (shearWallTopologySegment.ConnEnd != null && shearWallTopologySegment.ConnEnd.Id == shearWallTopologySegment_0.Id)))
		{
			flag = true;
		}
		if (!flag || shearWallTopologySegment_0.Id >= int_0)
		{
			return;
		}
		XYZ xYZ6 = xyz_0 + xYZ * num4;
		XYZ xYZ7 = xyz_0 + xYZ * (double_4 - num4);
		int num20 = tU2Cy886Uw6.ConnVertCountY;
		if (num20 < 2)
		{
			num20 = 2;
		}
		double num21 = ((num20 <= 1) ? 0.0 : (2.0 * num7 / (double)(num20 - 1)));
		for (int num22 = 0; num22 < num20; num22++)
		{
			double num23 = num7 - (double)num22 * num21;
			XYZ xYZ8 = xYZ6 + shearWallTopologySegment_0.Norm * num23;
			XYZ xYZ9 = xYZ7 + shearWallTopologySegment_0.Norm * num23;
			bool bool_1 = num22 >= num20 / 2;
			if (num22 <= 0 || num22 >= num20 - 1)
			{
				jm4CyQ6XbdE(shearWallTopologySegment_0, xYZ8, xYZ9, "FixedNumber", tU2Cy886Uw6.ConnVertCountX, xYZ, rebarBarType_0, bool_1, double_5, double_6, double_7, double_8, double_9, "Thepchubien");
				continue;
			}
			jm4CyQ6XbdE(shearWallTopologySegment_0, xYZ8, xYZ8, "FixedNumber", 1.0, xYZ, rebarBarType_0, bool_1, double_5, double_6, double_7, double_8, double_9, "Thepchubien");
			if (tU2Cy886Uw6.ConnVertCountX > 1)
			{
				jm4CyQ6XbdE(shearWallTopologySegment_0, xYZ9, xYZ9, "FixedNumber", 1.0, xYZ, rebarBarType_0, bool_1, double_5, double_6, double_7, double_8, double_9, "Thepchubien");
			}
		}
	}

	private void BGZCy2SA881(ShearWallTopologySegment shearWallTopologySegment_0, XYZ xyz_0, double double_2, double double_3, double double_4, string string_0, double double_5, XYZ xyz_1, XYZ xyz_2, double double_6, double double_7, double double_8, double double_9, RebarBarType rebarBarType_0, double double_10, double double_11, double double_12, string string_1)
	{
		double num = double_3 - double_2;
		if (!(num > 0.0))
		{
			return;
		}
		int num2 = ((string_0 == "MaximumSpacing") ? ((int)Math.Ceiling(num / double_5) + 1) : ((int)double_5));
		if (num2 <= 1)
		{
			return;
		}
		double num3 = num / (double)(num2 - 1);
		for (int i = 1; i < num2 - 1; i += 2)
		{
			double num4 = double_2 + (double)i * num3;
			double num5 = double_8 / 2.0 - double_9;
			XYZ xYZ;
			if (Math.Abs(xyz_1.X) > Math.Abs(xyz_1.Y))
			{
				xYZ = ((xyz_1.X <= 0.0) ? xyz_1 : (-xyz_1));
			}
			else
			{
				xYZ = ((!(xyz_1.Y <= 0.0)) ? (-xyz_1) : xyz_1);
			}
			XYZ xYZ2 = xyz_0 + xyz_1 * num4 + xYZ * double_10;
			XYZ endpoint = xYZ2 - xyz_2 * num5 + new XYZ(0.0, 0.0, double_6 + double_12);
			XYZ endpoint2 = xYZ2 + xyz_2 * num5 + new XYZ(0.0, 0.0, double_6 + double_12);
			try
			{
				XYZ xYZ3 = xyz_2.Normalize().CrossProduct(new XYZ(0.0, 0.0, 1.0));
				XYZ source = -xYZ;
				HTRebarHookOrientation hTRebarHookOrientation = ((!(xYZ3.DotProduct(source) <= 0.0)) ? HTRebarHookOrientation.Right : HTRebarHookOrientation.Left);
				Rebar rebar = RebarApiCompat.CreateFromCurves(OlRCyWJnmVB, RebarStyle.Standard, rebarBarType_0, null, null, shearWallTopologySegment_0.Segment.WallElement, new XYZ(0.0, 0.0, 1.0), new List<Curve> { Line.CreateBound(endpoint, endpoint2) }, hTRebarHookOrientation, hTRebarHookOrientation, useExistingShapeIfPossible: false, createNewShape: true);
				if (rebar == null)
				{
					continue;
				}
				RebarHookType? rebarHookType = new FilteredElementCollector(OlRCyWJnmVB).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType h) =>
				{
					if (h.Style != RebarStyle.Standard)
					{
						return false;
					}
					return h.Name.Contains("180") || h.Name.Contains("135");
				});
				object obj;
				if (rebarHookType != null)
				{
					obj = rebarHookType.Id;
					if (obj != null)
					{
						goto IL_021d;
					}
				}
				else
				{
					obj = null;
				}
				obj = ElementId.InvalidElementId;
				goto IL_021d;
				IL_021d:
				ElementId hookTypeId = (ElementId)obj;
				rebar.SetHookTypeId(0, hookTypeId);
				rebar.SetHookTypeId(1, hookTypeId);
				double num6 = double_7 - double_11 - (double_6 + double_12);
				int int_ = 1;
				if (!(num6 <= 0.0))
				{
					RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
					bool barsOnNormalSide = shapeDrivenAccessor.Normal.Z > 0.0;
					shapeDrivenAccessor.SetLayoutAsMaximumSpacing(double_4, num6, barsOnNormalSide, includeFirstBar: true, includeLastBar: true);
					int_ = (int)Math.Ceiling(num6 / double_4) + 1;
				}
				b7aCyvQrRNC(rebar, shearWallTopologySegment_0, string_1, int_);
				chyCy5OOx0y.Add(rebar);
			}
			catch
			{
			}
		}
	}

	private List<Curve> O7wCyfKBMmS(List<XYZ> list_1, XYZ xyz_0)
	{
		if (list_1 == null || list_1.Count < 3)
		{
			return new List<Curve>();
		}
		XYZ xYZ = list_1[1] - list_1[0];
		XYZ source = list_1[2] - list_1[1];
		double num = xYZ.CrossProduct(source).DotProduct(xyz_0);
		List<XYZ> list = new List<XYZ>(list_1);
		if (!(num <= 0.0))
		{
			list.Reverse();
		}
		List<Curve> list2 = new List<Curve>();
		for (int i = 0; i < list.Count; i++)
		{
			XYZ xYZ2 = list[i];
			XYZ xYZ3 = list[(i + 1) % list.Count];
			if (!(xYZ2.DistanceTo(xYZ3) <= 0.001))
			{
				list2.Add(Line.CreateBound(xYZ2, xYZ3));
			}
		}
		return list2;
	}

	private List<Curve> JTeCyI2Ra6j(List<XYZ> list_1)
	{
		return O7wCyfKBMmS(list_1, new XYZ(0.0, 0.0, 1.0));
	}

	private void Um3CyyFDTM6()
	{
		Random random = new Random();
		Dictionary<double, Color> dictionary = new Dictionary<double, Color>();
		FillPatternElement fillPatternElement = null;
		try
		{
			fillPatternElement = new FilteredElementCollector(OlRCyWJnmVB).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement p) => p.GetFillPattern().IsSolidFill);
		}
		catch
		{
		}
		foreach (Rebar item in chyCy5OOx0y)
		{
			if (!(OlRCyWJnmVB.GetElement(item.GetTypeId()) is RebarBarType { BarModelDiameter: var barModelDiameter }))
			{
				continue;
			}
			if (!dictionary.ContainsKey(barModelDiameter))
			{
				dictionary[barModelDiameter] = new Color((byte)random.Next(50, 255), (byte)random.Next(50, 255), (byte)random.Next(50, 255));
			}
			try
			{
				OverrideGraphicSettings elementOverrides = OlRCyWJnmVB.ActiveView.GetElementOverrides(item.Id);
				if (fillPatternElement != null)
				{
					elementOverrides.SetSurfaceForegroundPatternId(fillPatternElement.Id);
					elementOverrides.SetSurfaceForegroundPatternColor(dictionary[barModelDiameter]);
					elementOverrides.SetCutForegroundPatternId(fillPatternElement.Id);
					elementOverrides.SetCutForegroundPatternColor(dictionary[barModelDiameter]);
				}
				elementOverrides.SetProjectionLineColor(dictionary[barModelDiameter]);
				elementOverrides.SetCutLineColor(dictionary[barModelDiameter]);
				OlRCyWJnmVB.ActiveView.SetElementOverrides(item.Id, elementOverrides);
			}
			catch
			{
			}
		}
	}

	private static XYZ nYhCyScMir1(List<XYZ> list_1, double double_2)
	{
		if (list_1 == null || list_1.Count == 0)
		{
			return XYZ.Zero;
		}
		if (list_1.Count != 1)
		{
			double num = 0.0;
			for (int i = 0; i < list_1.Count - 1; i++)
			{
				num += list_1[i].DistanceTo(list_1[i + 1]);
			}
			if (num >= 0.0001)
			{
				double num2 = num * double_2;
				double num3 = 0.0;
				for (int j = 0; j < list_1.Count - 1; j++)
				{
					double num4 = list_1[j].DistanceTo(list_1[j + 1]);
					if (!(num3 + num4 < num2) || j == list_1.Count - 2)
					{
						double val = ((num4 <= 0.0001) ? 0.0 : ((num2 - num3) / num4));
						val = Math.Max(0.0, Math.Min(1.0, val));
						return list_1[j] + val * (list_1[j + 1] - list_1[j]);
					}
					num3 += num4;
				}
				return list_1.Last();
			}
			return list_1[0];
		}
		return list_1[0];
	}

	internal static bool hpylDqwA1g8Svv5r3qqh()
	{
		return jUx58bwAu86BS4F2LoXH == null;
	}
}
