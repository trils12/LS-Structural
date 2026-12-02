using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public static class ShearWall3DPreviewBuilder
{
	private class OWmEr6RMz6T0TwR4lEP9
	{
		[CompilerGenerated]
		private XYZ bdvR9VZghkk;

		[CompilerGenerated]
		private bool vPmR9ndv2iO;

		[CompilerGenerated]
		private double PN2R9siiugB;

		[CompilerGenerated]
		private XYZ eCUR9HbLvEf;

		internal static object p4ROgj0pgikuIxjoy8HC;

		public XYZ Position
		{
			[CompilerGenerated]
			get
			{
				return bdvR9VZghkk;
			}
			[CompilerGenerated]
			set
			{
				bdvR9VZghkk = value;
			}
		}

		public bool IsBoundary
		{
			[CompilerGenerated]
			get
			{
				return vPmR9ndv2iO;
			}
			[CompilerGenerated]
			set
			{
				vPmR9ndv2iO = value;
			}
		}

		public double Diameter
		{
			[CompilerGenerated]
			get
			{
				return PN2R9siiugB;
			}
			[CompilerGenerated]
			set
			{
				PN2R9siiugB = value;
			}
		}

		public XYZ HookDir
		{
			[CompilerGenerated]
			get
			{
				return eCUR9HbLvEf;
			}
			[CompilerGenerated]
			set
			{
				eCUR9HbLvEf = value;
			}
		}

		internal static bool uu8abk0paw0cCbpa8BpP()
		{
			return p4ROgj0pgikuIxjoy8HC == null;
		}
	}

	private static object udVfDswAOKp92wUMb84x;

	public static Model3DGroup lgICygojBnZ(ShearWallDetailModel shearWallDetailModel_0, double double_0, bool bool_0 = true, bool bool_1 = true, bool bool_2 = true, bool bool_3 = true, bool bool_4 = true)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		if (shearWallDetailModel_0 == null || shearWallDetailModel_0.Stories == null || !shearWallDetailModel_0.Stories.Any())
		{
			return model3DGroup;
		}
		List<ShearWallStory> list = shearWallDetailModel_0.Stories.OrderBy((ShearWallStory s) => s.Index).ToList();
		ShearWallStory shearWallStory2 = list[0];
		if (shearWallStory2.Segments != null && shearWallStory2.Segments.Any())
		{
			Dictionary<int, double> dictionary = new Dictionary<int, double>();
			double num = 0.0;
			foreach (ShearWallStory item in list)
			{
				dictionary[item.Index] = num;
				double num2 = ((item.Height <= 0.0) ? 3600.0.UkxndTOb2wG() : item.Height);
				num += num2;
			}
			ShearWallTopologyHelper.n4hnOH759TM(shearWallStory2);
			XYZ xyz_ = CbjCyaxuRFL(shearWallStory2.CachedTopology ?? ShearWallTopologyHelper.di6nOsiKRJ6(shearWallStory2));
			if (bool_2 | bool_3 | bool_4)
			{
				Model3DGroup model3DGroup2 = AYMCyKcop7b(shearWallDetailModel_0, list, dictionary, xyz_, bool_2, bool_3, bool_4);
				if (model3DGroup2 != null)
				{
					model3DGroup.Children.Add(model3DGroup2);
				}
			}
			if (bool_0)
			{
				Model3DGroup model3DGroup3 = sKLCykU4stX(shearWallDetailModel_0, list, dictionary, xyz_, double_0);
				if (model3DGroup3 != null)
				{
					model3DGroup.Children.Add(model3DGroup3);
				}
			}
			if (bool_1)
			{
				Model3DGroup model3DGroup4 = AumCyYfaUoO(list, dictionary, xyz_);
				if (model3DGroup4 != null)
				{
					model3DGroup.Children.Add(model3DGroup4);
				}
			}
			return model3DGroup;
		}
		return model3DGroup;
	}

	private static XYZ CbjCyaxuRFL(IList<ShearWallTopologySegment> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return XYZ.Zero;
		}
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		foreach (ShearWallTopologySegment item in ilist_0)
		{
			XYZ xYZ = item.PhysStart ?? item.Start;
			XYZ xYZ2 = item.PhysEnd ?? item.End;
			if (xYZ != null)
			{
				num = Math.Min(num, xYZ.X);
				num2 = Math.Max(num2, xYZ.X);
				num3 = Math.Min(num3, xYZ.Y);
				num4 = Math.Max(num4, xYZ.Y);
			}
			if (xYZ2 != null)
			{
				num = Math.Min(num, xYZ2.X);
				num2 = Math.Max(num2, xYZ2.X);
				num3 = Math.Min(num3, xYZ2.Y);
				num4 = Math.Max(num4, xYZ2.Y);
			}
		}
		if (num != double.MaxValue)
		{
			return new XYZ((num + num2) * 0.5, (num3 + num4) * 0.5, 0.0);
		}
		return XYZ.Zero;
	}

	private static Model3DGroup AYMCyKcop7b(ShearWallDetailModel shearWallDetailModel_0, List<ShearWallStory> list_0, Dictionary<int, double> dictionary_0, XYZ xyz_0, bool bool_0, bool bool_1, bool bool_2)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D3 = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D4 = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D5 = new MeshGeometry3D();
		double num = ((shearWallDetailModel_0.Cover <= 0.0) ? 25.0 : shearWallDetailModel_0.Cover).UkxndTOb2wG();
		double num2 = ((shearWallDetailModel_0.SlabDepth <= 0.0) ? 150.0 : shearWallDetailModel_0.SlabDepth).UkxndTOb2wG();
		double num3 = ((shearWallDetailModel_0.BottomTieOffset <= 0.0) ? 50.0 : shearWallDetailModel_0.BottomTieOffset).UkxndTOb2wG();
		double num4 = ((shearWallDetailModel_0.HookLength <= 0.0) ? 300.0 : shearWallDetailModel_0.HookLength).UkxndTOb2wG();
		double num5 = ((shearWallDetailModel_0.FoundationDowelLength <= 0.0) ? 500.0 : shearWallDetailModel_0.FoundationDowelLength).UkxndTOb2wG();
		double num6 = ((shearWallDetailModel_0.FoundationHookLength <= 0.0) ? 300.0 : shearWallDetailModel_0.FoundationHookLength).UkxndTOb2wG();
		for (int i = 0; i < list_0.Count; i++)
		{
			ShearWallStory shearWallStory2 = list_0[i];
			double num7 = dictionary_0[shearWallStory2.Index];
			double num8 = ((shearWallStory2.Height <= 0.0) ? 3600.0.UkxndTOb2wG() : shearWallStory2.Height);
			double num9 = num7 + num8;
			bool flag = i == 0;
			bool flag2 = i == list_0.Count - 1;
			ShearWallTopologyHelper.n4hnOH759TM(shearWallStory2);
			List<ShearWallTopologySegment> list = shearWallStory2.CachedTopology ?? ShearWallTopologyHelper.di6nOsiKRJ6(shearWallStory2);
			double num10 = ((shearWallStory2.BdVertBar == null) ? 18.0.UkxndTOb2wG() : shearWallStory2.BdVertBar.BarModelDiameter);
			double num11 = ((shearWallStory2.BdTieBar == null) ? 10.0.UkxndTOb2wG() : shearWallStory2.BdTieBar.BarModelDiameter);
			double num12 = ((shearWallStory2.WebVertBar == null) ? 14.0.UkxndTOb2wG() : shearWallStory2.WebVertBar.BarModelDiameter);
			double num13 = ((shearWallStory2.WebHorizBar == null) ? 10.0.UkxndTOb2wG() : shearWallStory2.WebHorizBar.BarModelDiameter);
			double num14 = ((shearWallStory2.WebCrossTieBar == null) ? 8.0.UkxndTOb2wG() : shearWallStory2.WebCrossTieBar.BarModelDiameter);
			double double_ = ((shearWallStory2.BdTieSpacing <= 0.0) ? 100.0 : shearWallStory2.BdTieSpacing).UkxndTOb2wG();
			double double_2 = ((shearWallStory2.WebHorizSpacing <= 0.0) ? 200.0 : shearWallStory2.WebHorizSpacing).UkxndTOb2wG();
			double num15 = ((shearWallStory2.WebCrossTieSpacing <= 0.0) ? 600.0 : shearWallStory2.WebCrossTieSpacing).UkxndTOb2wG();
			double num16 = shearWallDetailModel_0.LapLengthMultiplier * Math.Max(num10, num12);
			foreach (ShearWallTopologySegment item10 in list)
			{
				if (item10.Segment == null)
				{
					continue;
				}
				XYZ xYZ = (item10.PhysStart ?? item10.Start) - xyz_0;
				XYZ xYZ2 = (item10.PhysEnd ?? item10.End) - xyz_0;
				XYZ dir = item10.Dir;
				XYZ norm = item10.Norm;
				double thickness = item10.Thickness;
				double physLength = item10.PhysLength;
				double num17 = num + num11 + num10 / 2.0;
				double num18 = num11 / 2.0 + num10 / 2.0;
				double num19 = ((shearWallDetailModel_0.BoundaryOffsetFromIntersection <= 0.0) ? num18 : shearWallDetailModel_0.BoundaryOffsetFromIntersection.UkxndTOb2wG());
				double double_3 = Math.Max(0.0, thickness / 2.0 - num17);
				double num20 = num + num13 + num12 / 2.0;
				double num21 = Math.Max(0.0, thickness / 2.0 - num20);
				double lcStart = item10.LcStart;
				double lcEnd = item10.LcEnd;
				double num22 = ((item10.ConnStart == null) ? 0.0 : item10.ConnStart.Thickness);
				double num23 = ((item10.ConnEnd == null) ? 0.0 : item10.ConnEnd.Thickness);
				List<OWmEr6RMz6T0TwR4lEP9> list2 = new List<OWmEr6RMz6T0TwR4lEP9>();
				if (!(lcStart <= 0.0))
				{
					double double_4 = ((num22 != 0.0) ? (num22 + num19) : num17);
					double double_5 = num22 + lcStart - num18;
					gTLCyE0QV3Q(list2, xYZ, dir, norm, double_4, double_5, item10.Segment, "Bd_Start", double_3, double_, num10);
				}
				if (!(lcEnd <= 0.0))
				{
					double double_6 = physLength - (num23 + lcEnd - num18);
					double double_7 = physLength - ((num23 != 0.0) ? (num23 + num19) : num17);
					gTLCyE0QV3Q(list2, xYZ, dir, norm, double_6, double_7, item10.Segment, "Bd_End", double_3, double_, num10);
				}
				if (!(num22 <= 0.0) && item10.ConnStart != null)
				{
					ShearWallTopologySegment connStart = item10.ConnStart;
					if (((connStart.ConnStart != null && connStart.ConnStart.Id == item10.Id) || (connStart.ConnEnd != null && connStart.ConnEnd.Id == item10.Id)) && item10.Id < connStart.Id)
					{
						double num24 = num17;
						double num25 = num22 - num17;
						if (!(num24 <= num25))
						{
							double num26 = num24;
							num24 = num25;
							num25 = num26;
						}
						yIVCy4eDP6P(list2, xYZ, dir, norm, num24, num25, shearWallDetailModel_0.ConnVertCountX, shearWallDetailModel_0.ConnVertCountY, double_3, num10);
					}
				}
				if (!(num23 <= 0.0) && item10.ConnEnd != null)
				{
					ShearWallTopologySegment connEnd = item10.ConnEnd;
					if (((connEnd.ConnStart != null && connEnd.ConnStart.Id == item10.Id) || (connEnd.ConnEnd != null && connEnd.ConnEnd.Id == item10.Id)) && item10.Id < connEnd.Id)
					{
						double num27 = physLength - (num23 - num17);
						double num28 = physLength - num17;
						if (!(num27 <= num28))
						{
							double num29 = num27;
							num27 = num28;
							num28 = num29;
						}
						yIVCy4eDP6P(list2, xYZ, dir, norm, num27, num28, shearWallDetailModel_0.ConnVertCountX, shearWallDetailModel_0.ConnVertCountY, double_3, num10);
					}
				}
				List<Tuple<double, double>> list3 = new List<Tuple<double, double>>();
				double num30 = ((item10.ConnStart == null) ? 0.0 : num22) + lcStart;
				if (!(num30 <= 0.0))
				{
					list3.Add(new Tuple<double, double>(0.0, num30));
				}
				double num31 = ((item10.ConnEnd == null) ? 0.0 : num23) + lcEnd;
				if (!(num31 <= 0.0))
				{
					list3.Add(new Tuple<double, double>(physLength - num31, physLength));
				}
				if (item10.MidConns != null && item10.MidConns.Count > 0)
				{
					List<ShearWallMidConnection> list4 = item10.MidConns.OrderBy((ShearWallMidConnection m) => m.DistFromStart).ToList();
					for (int num32 = 0; num32 < list4.Count; num32++)
					{
						ShearWallMidConnection shearWallMidConnection2 = list4[num32];
						double num33 = shearWallMidConnection2.DistFromStart + item10.ExtStart;
						double thickness2 = shearWallMidConnection2.Thickness;
						double valueOrDefault = item10.LcMidLeft.GetValueOrDefault();
						double valueOrDefault2 = item10.LcMidRight.GetValueOrDefault();
						double val = valueOrDefault + valueOrDefault2 + thickness2;
						double num34 = ((valueOrDefault <= 0.01 && !(valueOrDefault2 > 0.01)) ? thickness2 : Math.Max(thickness2, val));
						if (!(num34 <= 0.0))
						{
							list3.Add(new Tuple<double, double>(num33 - num34 / 2.0, num33 + num34 / 2.0));
						}
						if (!(valueOrDefault <= 0.01))
						{
							double double_8 = num33 - (valueOrDefault + thickness2 / 2.0 - num18);
							double double_9 = num33 - (thickness2 / 2.0 + num19);
							gTLCyE0QV3Q(list2, xYZ, dir, norm, double_8, double_9, item10.Segment, $"Bd_Mid_{num32}_Left", double_3, double_, num10);
						}
						double num35 = num33 - (thickness2 / 2.0 - num17);
						double num36 = num33 + (thickness2 / 2.0 - num17);
						if (!(num35 <= num36))
						{
							double num37 = num35;
							num35 = num36;
							num36 = num37;
						}
						yIVCy4eDP6P(list2, xYZ, dir, norm, num35, num36, shearWallDetailModel_0.ConnVertCountX, shearWallDetailModel_0.ConnVertCountY, double_3, num10);
						if (!(valueOrDefault2 <= 0.01))
						{
							double double_10 = num33 + (thickness2 / 2.0 + num19);
							double double_11 = num33 + (valueOrDefault2 + thickness2 / 2.0 - num18);
							gTLCyE0QV3Q(list2, xYZ, dir, norm, double_10, double_11, item10.Segment, $"Bd_Mid_{num32}_Right", double_3, double_, num10);
						}
					}
				}
				if (!item10.Segment.IsSubSegment && item10.Segment.Openings != null && item10.Segment.Openings.Count > 0)
				{
					foreach (ShearWallOpening opening in item10.Segment.Openings)
					{
						double num38 = opening.OffsetX.UkxndTOb2wG() + item10.ExtStart;
						double num39 = (opening.OffsetX + opening.Width).UkxndTOb2wG() + item10.ExtStart;
						if (!(num38 >= 0.0))
						{
							num38 = 0.0;
						}
						if (!(num39 <= physLength))
						{
							num39 = physLength;
						}
						if (num39 > num38)
						{
							list3.Add(new Tuple<double, double>(num38, num39));
							double num40 = 300.0.UkxndTOb2wG();
							double num41 = Math.Max(0.0, num38 - num40);
							double num42 = num38 - num17;
							if (!(num42 <= num41 + 0.1))
							{
								yIVCy4eDP6P(list2, xYZ, dir, norm, num41, num42, 2, 2, double_3, num10);
							}
							double num43 = num39 + num17;
							double num44 = Math.Min(physLength, num39 + num40);
							if (num44 > num43 + 0.1)
							{
								yIVCy4eDP6P(list2, xYZ, dir, norm, num43, num44, 2, 2, double_3, num10);
							}
						}
					}
				}
				list3 = list3.OrderBy((Tuple<double, double> e) => e.Item1).ToList();
				List<Tuple<double, double>> list5 = new List<Tuple<double, double>>();
				if (list3.Count > 0)
				{
					list5.Add(list3[0]);
					for (int num45 = 1; num45 < list3.Count; num45++)
					{
						Tuple<double, double> tuple = list5[list5.Count - 1];
						if (list3[num45].Item1 > tuple.Item2)
						{
							list5.Add(list3[num45]);
						}
						else
						{
							list5[list5.Count - 1] = new Tuple<double, double>(tuple.Item1, Math.Max(tuple.Item2, list3[num45].Item2));
						}
					}
				}
				List<Tuple<double, double>> list6 = new List<Tuple<double, double>>();
				double num46 = 0.0;
				foreach (Tuple<double, double> item11 in list5)
				{
					if (!(item11.Item1 <= num46 + 0.01))
					{
						list6.Add(new Tuple<double, double>(num46, item11.Item1));
					}
					if (item11.Item2 > num46)
					{
						num46 = item11.Item2;
					}
				}
				if (!(num46 >= physLength - 0.01))
				{
					list6.Add(new Tuple<double, double>(num46, physLength));
				}
				List<Tuple<double, double, List<XYZ>>> list7 = new List<Tuple<double, double, List<XYZ>>>();
				for (int num47 = 0; num47 < list6.Count; num47++)
				{
					double item = list6[num47].Item1;
					double item2 = list6[num47].Item2;
					double num48 = ((item >= 0.05 && !(lcStart > 0.01)) ? shearWallDetailModel_0.WebOffsetFromIntersection.UkxndTOb2wG() : shearWallDetailModel_0.WebOffsetFromBoundary.UkxndTOb2wG());
					double num49 = ((item2 <= physLength - 0.05 && !(lcEnd > 0.01)) ? shearWallDetailModel_0.WebOffsetFromIntersection.UkxndTOb2wG() : shearWallDetailModel_0.WebOffsetFromBoundary.UkxndTOb2wG());
					double num50 = item + num48;
					double num51 = item2 - num49;
					double num52 = num51 - num50;
					if (num52 > 0.0)
					{
						string key = $"Web_{num47}";
						int num53 = 0;
						if (item10.Segment.ZoneQuantities.ContainsKey(key))
						{
							num53 = item10.Segment.ZoneQuantities[key];
						}
						else
						{
							num53 = (item10.Segment.DefaultZoneQuantities.ContainsKey(key) ? item10.Segment.DefaultZoneQuantities[key] : ((int)Math.Ceiling(num52 / 200.0.UkxndTOb2wG()) + 1));
						}
						if (num53 < 2)
						{
							num53 = 2;
						}
						double num54 = num52 / (double)(num53 - 1);
						List<XYZ> list8 = new List<XYZ>();
						for (int num55 = 0; num55 < num53; num55++)
						{
							double num56 = num50 + (double)num55 * num54;
							XYZ position = xYZ + dir * num56 + norm * num21;
							XYZ position2 = xYZ + dir * num56 - norm * num21;
							list2.Add(new OWmEr6RMz6T0TwR4lEP9
							{
								Position = position,
								IsBoundary = false,
								Diameter = num12,
								HookDir = norm
							});
							list2.Add(new OWmEr6RMz6T0TwR4lEP9
							{
								Position = position2,
								IsBoundary = false,
								Diameter = num12,
								HookDir = -norm
							});
							list8.Add(xYZ + dir * num56);
						}
						list7.Add(new Tuple<double, double, List<XYZ>>(num50, num51, list8));
					}
				}
				if (bool_0)
				{
					ObservableCollection<ShearWallOpening> observableCollection = item10.Segment.Openings ?? new ObservableCollection<ShearWallOpening>();
					foreach (OWmEr6RMz6T0TwR4lEP9 item12 in list2)
					{
						MeshGeometry3D meshGeometry3D_ = ((!item12.IsBoundary) ? meshGeometry3D2 : meshGeometry3D);
						double double_12 = item12.Diameter * 0.5;
						double num57 = ((flag && !shearWallDetailModel_0.SeparateFoundationDowel) ? (num7 - num5) : num7);
						double num58 = ((!flag2) ? (num9 + num16) : (num9 - num));
						ShearWallOpening shearWallOpening = null;
						if (!item10.Segment.IsSubSegment)
						{
							double num59 = (item12.Position - xYZ).DotProduct(dir);
							foreach (ShearWallOpening item13 in observableCollection)
							{
								double num60 = item13.OffsetX.UkxndTOb2wG();
								double num61 = num60 + item13.Width.UkxndTOb2wG();
								if (num59 >= num60 - 0.05 && !(num59 > num61 + 0.05))
								{
									shearWallOpening = item13;
									break;
								}
							}
						}
						if (shearWallOpening == null)
						{
							Point3D point3D_ = new Point3D(item12.Position.X, item12.Position.Y, num57);
							Point3D point3D = new Point3D(item12.Position.X, item12.Position.Y, num58);
							CJiCSnobZr8(meshGeometry3D_, point3D_, point3D, double_12);
							if (!flag || !shearWallDetailModel_0.SeparateFoundationDowel)
							{
								if (flag && !shearWallDetailModel_0.SeparateFoundationDowel)
								{
									Point3D point3D_2 = new Point3D(item12.Position.X + item12.HookDir.X * num6 * 0.5, item12.Position.Y + item12.HookDir.Y * num6 * 0.5, num7 - num5);
									CJiCSnobZr8(meshGeometry3D_, point3D_, point3D_2, double_12);
								}
							}
							else
							{
								Point3D point3D_3 = new Point3D(item12.Position.X, item12.Position.Y, num7 - num5);
								Point3D point3D_4 = new Point3D(item12.Position.X, item12.Position.Y, num7 + num16);
								CJiCSnobZr8(meshGeometry3D_, point3D_3, point3D_4, double_12);
								Point3D point3D_5 = new Point3D(item12.Position.X + item12.HookDir.X * num6 * 0.5, item12.Position.Y + item12.HookDir.Y * num6 * 0.5, num7 - num5);
								CJiCSnobZr8(meshGeometry3D_, point3D_3, point3D_5, double_12);
							}
							if (flag2)
							{
								Point3D point3D_6 = new Point3D(item12.Position.X - item12.HookDir.X * num4 * 0.4, item12.Position.Y - item12.HookDir.Y * num4 * 0.4, num9 - num);
								CJiCSnobZr8(meshGeometry3D_, point3D, point3D_6, double_12);
							}
						}
						else
						{
							double num62 = num7 + shearWallOpening.OffsetZ.UkxndTOb2wG();
							double num63 = num62 + shearWallOpening.Height.UkxndTOb2wG();
							if (!(num63 >= num58))
							{
								Point3D point3D_7 = new Point3D(item12.Position.X, item12.Position.Y, num63);
								Point3D point3D_8 = new Point3D(item12.Position.X, item12.Position.Y, num58);
								CJiCSnobZr8(meshGeometry3D_, point3D_7, point3D_8, double_12);
							}
							if (shearWallOpening.OffsetZ > 50.0 && num62 > num57)
							{
								Point3D point3D_9 = new Point3D(item12.Position.X, item12.Position.Y, num57);
								Point3D point3D_10 = new Point3D(item12.Position.X, item12.Position.Y, num62);
								CJiCSnobZr8(meshGeometry3D_, point3D_9, point3D_10, double_12);
							}
						}
					}
				}
				if (bool_1)
				{
					double double_13 = thickness / 2.0 - num;
					double double_14 = num11 * 0.5;
					if (!(lcStart <= 0.0))
					{
						XYZ xyz_1 = xYZ + dir * (num + num11 / 2.0);
						XYZ xyz_2 = xYZ + dir * (num22 + lcStart);
						uQoCyoABRHO(meshGeometry3D4, xyz_1, xyz_2, norm, double_13, num7 + num3, num9 - num2, double_, double_14);
					}
					if (!(lcEnd <= 0.0))
					{
						XYZ xyz_3 = xYZ2 - dir * (num + num11 / 2.0);
						XYZ xyz_4 = xYZ2 - dir * (num23 + lcEnd);
						uQoCyoABRHO(meshGeometry3D4, xyz_4, xyz_3, norm, double_13, num7 + num3, num9 - num2, double_, double_14);
					}
					if (item10.MidConns != null && item10.MidConns.Count > 0)
					{
						foreach (ShearWallMidConnection midConn in item10.MidConns)
						{
							double num64 = midConn.DistFromStart + item10.ExtStart;
							double valueOrDefault3 = item10.LcMidLeft.GetValueOrDefault();
							double valueOrDefault4 = item10.LcMidRight.GetValueOrDefault();
							if (!(valueOrDefault3 <= 0.01) || valueOrDefault4 > 0.01)
							{
								double num65 = num64 - ((valueOrDefault3 <= 0.0) ? (midConn.Thickness / 2.0) : (valueOrDefault3 + midConn.Thickness / 2.0));
								double num66 = num64 + ((valueOrDefault4 <= 0.0) ? (midConn.Thickness / 2.0) : (valueOrDefault4 + midConn.Thickness / 2.0));
								XYZ xyz_5 = xYZ + dir * num65;
								XYZ xyz_6 = xYZ + dir * num66;
								uQoCyoABRHO(meshGeometry3D4, xyz_5, xyz_6, norm, double_13, num7 + num3, num9 - num2, double_, double_14);
							}
						}
					}
					double num67 = num13 * 0.5;
					double double_15 = thickness / 2.0 - num - num67;
					if (item10.Segment.IsSubSegment || item10.Segment.Openings == null || item10.Segment.Openings.Count <= 0)
					{
						XYZ xYZ3 = xYZ + dir * (num + num13 / 2.0);
						XYZ xYZ4 = xYZ2 - dir * (num + num13 / 2.0);
						if (xYZ3.DistanceTo(xYZ4) > 0.05)
						{
							uQoCyoABRHO(meshGeometry3D3, xYZ3, xYZ4, norm, double_15, num7 + num3, num9 - num2, double_2, num67);
						}
					}
					else
					{
						foreach (Tuple<double, double, List<XYZ>> item14 in list7)
						{
							double item3 = item14.Item1;
							double item4 = item14.Item2;
							XYZ xYZ5 = xYZ + dir * (item3 + num + num13 / 2.0);
							XYZ xYZ6 = xYZ + dir * (item4 - num - num13 / 2.0);
							if (xYZ5.DistanceTo(xYZ6) > 0.05)
							{
								uQoCyoABRHO(meshGeometry3D3, xYZ5, xYZ6, norm, double_15, num7 + num3, num9 - num2, double_2, num67);
							}
						}
					}
				}
				if (!bool_2)
				{
					continue;
				}
				double double_16 = num14 * 0.5;
				double num68 = thickness / 2.0 - num;
				foreach (Tuple<double, double, List<XYZ>> item15 in list7)
				{
					foreach (XYZ item16 in item15.Item3)
					{
						for (double num69 = num7 + num3 + num15 * 0.5; num69 <= num9 - num2; num69 += num15)
						{
							Point3D point3D_11 = new Point3D((item16 + norm * num68).X, (item16 + norm * num68).Y, num69);
							Point3D point3D2 = new Point3D((item16 - norm * num68).X, (item16 - norm * num68).Y, num69);
							CJiCSnobZr8(meshGeometry3D5, point3D_11, point3D2, double_16, 6);
							Point3D point3D_12 = new Point3D(point3D_11.X + dir.X * 50.0.UkxndTOb2wG() * 0.5, point3D_11.Y + dir.Y * 50.0.UkxndTOb2wG() * 0.5, num69);
							Point3D point3D_13 = new Point3D(point3D2.X - dir.X * 50.0.UkxndTOb2wG() * 0.5, point3D2.Y - dir.Y * 50.0.UkxndTOb2wG() * 0.5, num69);
							CJiCSnobZr8(meshGeometry3D5, point3D_11, point3D_12, double_16, 6);
							CJiCSnobZr8(meshGeometry3D5, point3D2, point3D_13, double_16, 6);
						}
					}
				}
			}
			HashSet<int> hashSet = new HashSet<int>();
			foreach (ShearWallTopologySegment fwER9iDwcgb in list)
			{
				if (fwER9iDwcgb.Segment?.Openings == null || fwER9iDwcgb.Segment.Openings.Count == 0)
				{
					continue;
				}
				int item5 = ((!fwER9iDwcgb.Segment.IsSubSegment) ? fwER9iDwcgb.Segment.Id : fwER9iDwcgb.Segment.ParentWallId);
				if (hashSet.Contains(item5))
				{
					continue;
				}
				hashSet.Add(item5);
				XYZ xYZ7 = (fwER9iDwcgb.PhysStart ?? fwER9iDwcgb.Start) - xyz_0;
				XYZ xYZ8 = fwER9iDwcgb.Dir;
				XYZ xYZ9 = fwER9iDwcgb.Norm;
				double thickness3 = fwER9iDwcgb.Thickness;
				double num70 = fwER9iDwcgb.PhysLength;
				double extStart = fwER9iDwcgb.ExtStart;
				if (fwER9iDwcgb.Segment.IsSubSegment)
				{
					List<ShearWallTopologySegment> list9 = (from wi in list.Where((ShearWallTopologySegment wi) =>
						{
							if (wi.Segment == null)
							{
								return false;
							}
							if (wi.Segment.ParentWallId != 0 && wi.Segment.ParentWallId == fwER9iDwcgb.Segment.ParentWallId)
							{
								return true;
							}
							return !string.IsNullOrEmpty(wi.Segment.ParentWallName) && wi.Segment.ParentWallName == fwER9iDwcgb.Segment.ParentWallName;
						})
						orderby wi.Segment.SubSegmentIndex
						select wi).ToList();
					if (list9.Count > 0)
					{
						xYZ7 = (list9.First().PhysStart ?? list9.First().Start) - xyz_0;
						XYZ xYZ10 = (list9.Last().PhysEnd ?? list9.Last().End) - xyz_0;
						extStart = list9.First().ExtStart;
						XYZ xYZ11 = xYZ10 - xYZ7;
						if (xYZ11.GetLength() > 0.001)
						{
							xYZ8 = xYZ11.Normalize();
							xYZ9 = new XYZ(0.0 - xYZ8.Y, xYZ8.X, 0.0);
							num70 = xYZ11.GetLength();
						}
					}
				}
				RebarBarTypeItem diagonalMainBar = shearWallDetailModel_0.DiagonalMainBar;
				double num71;
				if (diagonalMainBar != null && diagonalMainBar.BarModelDiameter > 0.0)
				{
					num71 = shearWallDetailModel_0.DiagonalMainBar.BarModelDiameter.swCnd3aqcXu();
				}
				else
				{
					num71 = ((shearWallDetailModel_0.CouplingBeamType != CouplingBeamDiagonalType.FullCrossCages) ? 16.0 : 20.0);
				}
				RebarBarTypeItem bdVertBar = shearWallStory2.BdVertBar;
				double double_17 = ((bdVertBar == null || !(bdVertBar.BarModelDiameter > 0.0)) ? 16.0 : shearWallStory2.BdVertBar.BarModelDiameter.swCnd3aqcXu());
				double num72 = num71.UkxndTOb2wG() * 0.5;
				RebarBarTypeItem diagonalTieBar = shearWallDetailModel_0.DiagonalTieBar;
				double num73 = ((diagonalTieBar == null || !(diagonalTieBar.BarModelDiameter > 0.0)) ? 8.0 : shearWallDetailModel_0.DiagonalTieBar.BarModelDiameter.swCnd3aqcXu()).UkxndTOb2wG() * 0.5;
				double double_18 = 10.0.UkxndTOb2wG() * 0.5;
				460.0.UkxndTOb2wG();
				double num74 = thickness3 / 2.0 - num - num72;
				double num75 = shearWallDetailModel_0.Pp7nqP4rWE9(double_17).UkxndTOb2wG();
				double num76 = ((shearWallStory2.WebHorizSpacing <= 0.0) ? 200.0.UkxndTOb2wG() : shearWallStory2.WebHorizSpacing.UkxndTOb2wG());
				foreach (ShearWallOpening opening2 in fwER9iDwcgb.Segment.Openings)
				{
					double num77 = opening2.OffsetX.UkxndTOb2wG() + extStart;
					double num78 = (opening2.OffsetX + opening2.Width).UkxndTOb2wG() + extStart;
					double num79 = num7 + opening2.OffsetZ.UkxndTOb2wG();
					double num80 = num79 + opening2.Height.UkxndTOb2wG();
					double num81 = Math.Max(0.0, num77 - num75);
					double num82 = Math.Min(num70, num78 + num75);
					double num83 = num80 + num + num72;
					double num84 = num9 - num - num72;
					double num85 = num80 + num;
					double num86 = num9 - num;
					double[] array = new double[2] { num83, num84 };
					foreach (double num88 in array)
					{
						if (!(num88 > num9))
						{
							Point3D point3D_14 = new Point3D((xYZ7 + xYZ8 * num81 + xYZ9 * num74).X, (xYZ7 + xYZ8 * num81 + xYZ9 * num74).Y, num88);
							Point3D point3D_15 = new Point3D((xYZ7 + xYZ8 * num82 + xYZ9 * num74).X, (xYZ7 + xYZ8 * num82 + xYZ9 * num74).Y, num88);
							CJiCSnobZr8(meshGeometry3D3, point3D_14, point3D_15, num72, 6);
							Point3D point3D_16 = new Point3D((xYZ7 + xYZ8 * num81 - xYZ9 * num74).X, (xYZ7 + xYZ8 * num81 - xYZ9 * num74).Y, num88);
							Point3D point3D_17 = new Point3D((xYZ7 + xYZ8 * num82 - xYZ9 * num74).X, (xYZ7 + xYZ8 * num82 - xYZ9 * num74).Y, num88);
							CJiCSnobZr8(meshGeometry3D3, point3D_16, point3D_17, num72, 6);
						}
					}
					double num89 = num78 - num77;
					if (!(num89 <= 0.05) && num86 > num85 + 20.0.UkxndTOb2wG())
					{
						double num90 = 200.0.UkxndTOb2wG();
						int num91 = (int)Math.Ceiling(num89 / num90) + 1;
						double num92 = num89 / (double)Math.Max(1, num91 - 1);
						double num93 = thickness3 / 2.0 - num;
						for (int num94 = 0; num94 < num91; num94++)
						{
							double num95 = num77 + (double)num94 * num92;
							Point3D point3D3 = new Point3D((xYZ7 + xYZ8 * num95 + xYZ9 * num93).X, (xYZ7 + xYZ8 * num95 + xYZ9 * num93).Y, num85);
							Point3D point3D4 = new Point3D((xYZ7 + xYZ8 * num95 + xYZ9 * num93).X, (xYZ7 + xYZ8 * num95 + xYZ9 * num93).Y, num86);
							Point3D point3D5 = new Point3D((xYZ7 + xYZ8 * num95 - xYZ9 * num93).X, (xYZ7 + xYZ8 * num95 - xYZ9 * num93).Y, num86);
							Point3D point3D6 = new Point3D((xYZ7 + xYZ8 * num95 - xYZ9 * num93).X, (xYZ7 + xYZ8 * num95 - xYZ9 * num93).Y, num85);
							CJiCSnobZr8(meshGeometry3D4, point3D3, point3D4, num73, 6);
							CJiCSnobZr8(meshGeometry3D4, point3D4, point3D5, num73, 6);
							CJiCSnobZr8(meshGeometry3D4, point3D5, point3D6, num73, 6);
							CJiCSnobZr8(meshGeometry3D4, point3D6, point3D3, num73, 6);
						}
					}
					if (!(num76 <= 0.01))
					{
						for (double num96 = num83 + num76; num96 <= num84 - num76 * 0.4; num96 += num76)
						{
							Point3D point3D_18 = new Point3D((xYZ7 + xYZ8 * num81 + xYZ9 * num74).X, (xYZ7 + xYZ8 * num81 + xYZ9 * num74).Y, num96);
							Point3D point3D_19 = new Point3D((xYZ7 + xYZ8 * num82 + xYZ9 * num74).X, (xYZ7 + xYZ8 * num82 + xYZ9 * num74).Y, num96);
							CJiCSnobZr8(meshGeometry3D3, point3D_18, point3D_19, double_18, 6);
							Point3D point3D_20 = new Point3D((xYZ7 + xYZ8 * num81 - xYZ9 * num74).X, (xYZ7 + xYZ8 * num81 - xYZ9 * num74).Y, num96);
							Point3D point3D_21 = new Point3D((xYZ7 + xYZ8 * num82 - xYZ9 * num74).X, (xYZ7 + xYZ8 * num82 - xYZ9 * num74).Y, num96);
							CJiCSnobZr8(meshGeometry3D3, point3D_20, point3D_21, double_18, 6);
						}
					}
					double num97 = shearWallDetailModel_0.UMjnqZ0IHv3(num71).UkxndTOb2wG();
					double double_19 = num;
					double double_20 = num70 - num;
					double num98 = Math.Max(200.0.UkxndTOb2wG(), num9 - num7 - opening2.Height.UkxndTOb2wG());
					double double_21 = ((opening2.OffsetZ <= 50.0) ? (num7 - num98 + num) : (num7 + num));
					double double_22 = num9 - num;
					if (shearWallDetailModel_0.CouplingBeamType != CouplingBeamDiagonalType.FullCrossCages)
					{
						array = new double[2] { -1.0, 1.0 };
						for (int num87 = 0; num87 < array.Length; num87++)
						{
							double double_23 = array[num87] * num74;
							List<XYZ> list10 = MXgCSsD7PXI(xYZ7, xYZ8, xYZ9, double_23, num77, num80, bool_0: true, bool_1: true, double_19, double_20, double_21, double_22, num97);
							for (int num99 = 0; num99 < list10.Count - 1; num99++)
							{
								CJiCSnobZr8(meshGeometry3D3, new Point3D(list10[num99].X, list10[num99].Y, list10[num99].Z), new Point3D(list10[num99 + 1].X, list10[num99 + 1].Y, list10[num99 + 1].Z), num72, 6);
							}
							List<XYZ> list11 = MXgCSsD7PXI(xYZ7, xYZ8, xYZ9, double_23, num78, num80, bool_0: true, bool_1: false, double_19, double_20, double_21, double_22, num97);
							for (int num100 = 0; num100 < list11.Count - 1; num100++)
							{
								CJiCSnobZr8(meshGeometry3D3, new Point3D(list11[num100].X, list11[num100].Y, list11[num100].Z), new Point3D(list11[num100 + 1].X, list11[num100 + 1].Y, list11[num100 + 1].Z), num72, 6);
							}
							if (shearWallStory2.HasBottomCornerRebar || !(opening2.OffsetZ <= 50.0))
							{
								List<XYZ> list12 = MXgCSsD7PXI(xYZ7, xYZ8, xYZ9, double_23, num77, num79, bool_0: false, bool_1: true, double_19, double_20, double_21, double_22, num97);
								for (int num101 = 0; num101 < list12.Count - 1; num101++)
								{
									CJiCSnobZr8(meshGeometry3D3, new Point3D(list12[num101].X, list12[num101].Y, list12[num101].Z), new Point3D(list12[num101 + 1].X, list12[num101 + 1].Y, list12[num101 + 1].Z), num72, 6);
								}
								List<XYZ> list13 = MXgCSsD7PXI(xYZ7, xYZ8, xYZ9, double_23, num78, num79, bool_0: false, bool_1: false, double_19, double_20, double_21, double_22, num97);
								for (int num102 = 0; num102 < list13.Count - 1; num102++)
								{
									CJiCSnobZr8(meshGeometry3D3, new Point3D(list13[num102].X, list13[num102].Y, list13[num102].Z), new Point3D(list13[num102 + 1].X, list13[num102 + 1].Y, list13[num102 + 1].Z), num72, 6);
								}
							}
						}
						continue;
					}
					double num103 = 20.0.UkxndTOb2wG();
					double num104 = 140.0.UkxndTOb2wG();
					double num105 = num73;
					double num106 = ((shearWallDetailModel_0.DiagonalTieSpacing <= 0.0) ? 100.0.UkxndTOb2wG() : shearWallDetailModel_0.DiagonalTieSpacing.UkxndTOb2wG());
					List<Tuple<double, double, bool, bool>> list14 = new List<Tuple<double, double, bool, bool>>
					{
						Tuple.Create(num77, num80, item3: true, item4: true),
						Tuple.Create(num78, num80, item3: true, item4: false)
					};
					if (shearWallStory2.HasBottomCornerRebar || opening2.OffsetZ > 50.0)
					{
						list14.Add(Tuple.Create(num77, num79, item3: false, item4: true));
						list14.Add(Tuple.Create(num78, num79, item3: false, item4: false));
					}
					foreach (Tuple<double, double, bool, bool> item17 in list14)
					{
						double item6 = item17.Item1;
						double item7 = item17.Item2;
						bool item8 = item17.Item3;
						bool item9 = item17.Item4;
						List<XYZ> list15 = MXgCSsD7PXI(xYZ7, xYZ8, xYZ9, num74, item6, item7, item8, item9, double_19, double_20, double_21, double_22, num97, num103);
						List<XYZ> list16 = MXgCSsD7PXI(xYZ7, xYZ8, xYZ9, 0.0 - num74, item6, item7, item8, item9, double_19, double_20, double_21, double_22, num97, num103);
						List<XYZ> list17 = MXgCSsD7PXI(xYZ7, xYZ8, xYZ9, num74, item6, item7, item8, item9, double_19, double_20, double_21, double_22, num97, num104);
						List<XYZ> list18 = MXgCSsD7PXI(xYZ7, xYZ8, xYZ9, 0.0 - num74, item6, item7, item8, item9, double_19, double_20, double_21, double_22, num97, num104);
						List<XYZ>[] array2 = new List<XYZ>[4] { list15, list16, list17, list18 };
						foreach (List<XYZ> list19 in array2)
						{
							for (int num107 = 0; num107 < list19.Count - 1; num107++)
							{
								CJiCSnobZr8(meshGeometry3D3, new Point3D(list19[num107].X, list19[num107].Y, list19[num107].Z), new Point3D(list19[num107 + 1].X, list19[num107 + 1].Y, list19[num107 + 1].Z), num72, 6);
							}
						}
						double num108 = ((!item9) ? (-1.0) : 1.0);
						double num109 = ((!item8) ? (-1.0) : 1.0);
						XYZ xYZ12 = (num108 * xYZ8 + num109 * XYZ.BasisZ).Normalize();
						XYZ xYZ13 = ((0.0 - num108) * xYZ8 + num109 * XYZ.BasisZ).Normalize();
						XYZ xYZ14 = xYZ9;
						XYZ xYZ15 = xYZ7 + xYZ8 * item6 + new XYZ(0.0, 0.0, item7);
						double num110 = num72 + num105;
						double num111 = num103 - num110;
						double num112 = num104 + num110;
						double num113 = num74 + num110;
						double num114 = 0.0 - num74 - num110;
						double num115 = num97 * 0.75;
						int num116 = (int)Math.Max(3.0, num115 / num106);
						double num117 = num115 / (double)Math.Max(1, num116 - 1);
						double num118 = (0.0 - num97) * 0.25;
						for (int num119 = 0; num119 < num116; num119++)
						{
							double num120 = num118 + (double)num119 * num117;
							XYZ xYZ16 = xYZ15 + xYZ12 * num120 + xYZ13 * num111 + xYZ14 * num113;
							XYZ xYZ17 = xYZ15 + xYZ12 * num120 + xYZ13 * num112 + xYZ14 * num113;
							XYZ xYZ18 = xYZ15 + xYZ12 * num120 + xYZ13 * num112 + xYZ14 * num114;
							XYZ xYZ19 = xYZ15 + xYZ12 * num120 + xYZ13 * num111 + xYZ14 * num114;
							Point3D point3D7 = new Point3D(xYZ16.X, xYZ16.Y, xYZ16.Z);
							Point3D point3D8 = new Point3D(xYZ17.X, xYZ17.Y, xYZ17.Z);
							Point3D point3D9 = new Point3D(xYZ18.X, xYZ18.Y, xYZ18.Z);
							Point3D point3D10 = new Point3D(xYZ19.X, xYZ19.Y, xYZ19.Z);
							CJiCSnobZr8(meshGeometry3D4, point3D7, point3D8, num105, 5);
							CJiCSnobZr8(meshGeometry3D4, point3D8, point3D9, num105, 5);
							CJiCSnobZr8(meshGeometry3D4, point3D9, point3D10, num105, 5);
							CJiCSnobZr8(meshGeometry3D4, point3D10, point3D7, num105, 5);
						}
					}
				}
			}
		}
		if (meshGeometry3D.Positions.Count > 0)
		{
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D, G4yCytynkQq(System.Windows.Media.Color.FromRgb(239, 68, 68))));
		}
		if (meshGeometry3D2.Positions.Count > 0)
		{
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D2, G4yCytynkQq(System.Windows.Media.Color.FromRgb(16, 185, 129))));
		}
		if (meshGeometry3D3.Positions.Count > 0)
		{
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D3, G4yCytynkQq(System.Windows.Media.Color.FromRgb(245, 158, 11))));
		}
		if (meshGeometry3D4.Positions.Count > 0)
		{
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D4, G4yCytynkQq(System.Windows.Media.Color.FromRgb(244, 114, 182))));
		}
		if (meshGeometry3D5.Positions.Count > 0)
		{
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D5, G4yCytynkQq(System.Windows.Media.Color.FromRgb(168, 85, 247))));
		}
		return model3DGroup;
	}

	private static void gTLCyE0QV3Q(List<OWmEr6RMz6T0TwR4lEP9> list_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, ShearWallSegment shearWallSegment_0, object object_1, double double_2, double double_3, double double_4)
	{
		if (!(double_1 > double_0))
		{
			return;
		}
		int num = (shearWallSegment_0.ZoneQuantities.ContainsKey((string)object_1) ? shearWallSegment_0.ZoneQuantities[(string)object_1] : 0);
		if (num <= 0)
		{
			num = (int)Math.Ceiling((double_1 - double_0) / ((double_3 <= 0.001) ? 200.0.UkxndTOb2wG() : double_3)) + 1;
		}
		if (num < 2)
		{
			return;
		}
		int num2 = ((!shearWallSegment_0.ZoneTransverseCount.ContainsKey((string)object_1)) ? 2 : shearWallSegment_0.ZoneTransverseCount[(string)object_1]);
		if (num2 < 2)
		{
			num2 = 2;
		}
		double num3 = (double_1 - double_0) / (double)(num - 1);
		for (int i = 0; i < num; i++)
		{
			double num4 = double_0 + (double)i * num3;
			XYZ position = xyz_0 + xyz_1 * num4 + xyz_2 * double_2;
			XYZ position2 = xyz_0 + xyz_1 * num4 - xyz_2 * double_2;
			list_0.Add(new OWmEr6RMz6T0TwR4lEP9
			{
				Position = position,
				IsBoundary = true,
				Diameter = double_4,
				HookDir = xyz_2
			});
			list_0.Add(new OWmEr6RMz6T0TwR4lEP9
			{
				Position = position2,
				IsBoundary = true,
				Diameter = double_4,
				HookDir = -xyz_2
			});
			if (num2 > 2 && (i == 0 || i == num - 1))
			{
				int num5 = num2 - 2;
				double num6 = 2.0 * double_2 / (double)(num2 - 1);
				for (int j = 1; j <= num5; j++)
				{
					double num7 = double_2 - (double)j * num6;
					XYZ position3 = xyz_0 + xyz_1 * num4 + xyz_2 * num7;
					list_0.Add(new OWmEr6RMz6T0TwR4lEP9
					{
						Position = position3,
						IsBoundary = true,
						Diameter = double_4,
						HookDir = xyz_2
					});
				}
			}
		}
	}

	private static void yIVCy4eDP6P(List<OWmEr6RMz6T0TwR4lEP9> list_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, int int_0, int int_1, double double_2, double double_3)
	{
		int num = ((int_0 <= 0) ? 2 : int_0);
		int num2 = ((int_1 <= 0) ? 2 : int_1);
		double num3 = double_1 - double_0;
		double num4 = ((num <= 1) ? 0.0 : (num3 / (double)(num - 1)));
		double num5 = ((num2 <= 1) ? 0.0 : (2.0 * double_2 / (double)(num2 - 1)));
		for (int i = 0; i < num2; i++)
		{
			double num6 = double_2 - (double)i * num5;
			if (i <= 0 || i >= num2 - 1)
			{
				for (int j = 0; j < num; j++)
				{
					double num7 = double_0 + (double)j * num4;
					list_0.Add(new OWmEr6RMz6T0TwR4lEP9
					{
						Position = xyz_0 + xyz_1 * num7 + xyz_2 * num6,
						IsBoundary = true,
						Diameter = double_3,
						HookDir = xyz_2
					});
				}
				continue;
			}
			list_0.Add(new OWmEr6RMz6T0TwR4lEP9
			{
				Position = xyz_0 + xyz_1 * double_0 + xyz_2 * num6,
				IsBoundary = true,
				Diameter = double_3,
				HookDir = xyz_2
			});
			if (num > 1)
			{
				list_0.Add(new OWmEr6RMz6T0TwR4lEP9
				{
					Position = xyz_0 + xyz_1 * double_1 + xyz_2 * num6,
					IsBoundary = true,
					Diameter = double_3,
					HookDir = xyz_2
				});
			}
		}
	}

	private static void uQoCyoABRHO(MeshGeometry3D meshGeometry3D_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		for (double num = double_1; num <= double_2; num += double_3)
		{
			Point3D point3D = new Point3D((xyz_0 + xyz_2 * double_0).X, (xyz_0 + xyz_2 * double_0).Y, num);
			Point3D point3D2 = new Point3D((xyz_1 + xyz_2 * double_0).X, (xyz_1 + xyz_2 * double_0).Y, num);
			Point3D point3D3 = new Point3D((xyz_1 - xyz_2 * double_0).X, (xyz_1 - xyz_2 * double_0).Y, num);
			Point3D point3D4 = new Point3D((xyz_0 - xyz_2 * double_0).X, (xyz_0 - xyz_2 * double_0).Y, num);
			CJiCSnobZr8(meshGeometry3D_0, point3D, point3D2, double_4, 6);
			CJiCSnobZr8(meshGeometry3D_0, point3D2, point3D3, double_4, 6);
			CJiCSnobZr8(meshGeometry3D_0, point3D3, point3D4, double_4, 6);
			CJiCSnobZr8(meshGeometry3D_0, point3D4, point3D, double_4, 6);
		}
	}

	private static Model3DGroup sKLCykU4stX(ShearWallDetailModel shearWallDetailModel_0, List<ShearWallStory> list_0, Dictionary<int, double> dictionary_0, XYZ xyz_0, double double_0)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb((byte)Math.Max(15.0, Math.Min(240.0, double_0 * 255.0)), 56, 189, 248)));
		for (int i = 0; i < list_0.Count; i++)
		{
			ShearWallStory shearWallStory2 = list_0[i];
			double num = dictionary_0[shearWallStory2.Index];
			double num2 = ((shearWallStory2.Height <= 0.0) ? 3600.0.UkxndTOb2wG() : shearWallStory2.Height);
			double num3 = num + num2;
			ShearWallTopologyHelper.n4hnOH759TM(shearWallStory2);
			List<ShearWallTopologySegment> list = shearWallStory2.CachedTopology ?? ShearWallTopologyHelper.di6nOsiKRJ6(shearWallStory2);
			HashSet<string> hashSet = new HashSet<string>();
			foreach (ShearWallTopologySegment sTJR9lx6QlW in list)
			{
				XYZ xYZ = (sTJR9lx6QlW.PhysStart ?? sTJR9lx6QlW.Start) - xyz_0;
				XYZ xYZ2 = (sTJR9lx6QlW.PhysEnd ?? sTJR9lx6QlW.End) - xyz_0;
				XYZ dir = sTJR9lx6QlW.Dir;
				XYZ norm = sTJR9lx6QlW.Norm;
				object obj;
				if (sTJR9lx6QlW.Segment == null || !sTJR9lx6QlW.Segment.IsSubSegment)
				{
					ShearWallSegment segment = sTJR9lx6QlW.Segment;
					if (segment != null)
					{
						obj = segment.Openings;
						if (obj != null)
						{
							goto IL_015b;
						}
					}
					else
					{
						obj = null;
					}
					obj = new ObservableCollection<ShearWallOpening>();
					goto IL_015b;
				}
				double length = (xYZ2 - xYZ).GetLength();
				iApCyF6pw3l(meshGeometry3D, xYZ, dir, norm, sTJR9lx6QlW.Thickness * 0.5, 0.0, length, num, num3);
				string item;
				if (string.IsNullOrEmpty(sTJR9lx6QlW.Segment.ParentWallName))
				{
					item = ((sTJR9lx6QlW.Segment.ParentWallId == 0) ? sTJR9lx6QlW.Id.ToString() : sTJR9lx6QlW.Segment.ParentWallId.ToString());
				}
				else
				{
					item = sTJR9lx6QlW.Segment.ParentWallName;
				}
				if (!hashSet.Contains(item))
				{
					hashSet.Add(item);
					List<ShearWallTopologySegment> list2 = (from wi in list.Where((ShearWallTopologySegment wi) =>
						{
							if (wi.Segment == null)
							{
								return false;
							}
							if (wi.Segment.ParentWallId != 0 && wi.Segment.ParentWallId == sTJR9lx6QlW.Segment.ParentWallId)
							{
								return true;
							}
							return !string.IsNullOrEmpty(wi.Segment.ParentWallName) && wi.Segment.ParentWallName == sTJR9lx6QlW.Segment.ParentWallName;
						})
						orderby wi.Segment.SubSegmentIndex
						select wi).ToList();
					if (list2.Count > 1)
					{
						for (int num4 = 0; num4 < list2.Count - 1; num4++)
						{
							ShearWallTopologySegment shearWallTopologySegment = list2[num4];
							ShearWallTopologySegment shearWallTopologySegment2 = list2[num4 + 1];
							XYZ xYZ3 = (shearWallTopologySegment.PhysEnd ?? shearWallTopologySegment.End) - xyz_0;
							XYZ xYZ4 = (shearWallTopologySegment2.PhysStart ?? shearWallTopologySegment2.Start) - xyz_0 - xYZ3;
							double length2 = xYZ4.GetLength();
							if (!(length2 > 0.001))
							{
								continue;
							}
							XYZ xYZ5 = xYZ4.Normalize();
							XYZ xyz_1 = new XYZ(0.0 - xYZ5.Y, xYZ5.X, 0.0);
							ObservableCollection<ShearWallOpening> observableCollection = shearWallTopologySegment.Segment.Openings ?? shearWallTopologySegment2.Segment.Openings;
							double num5 = num3 - 600.0.UkxndTOb2wG();
							double num6 = num;
							if (observableCollection != null && observableCollection.Count > 0)
							{
								ShearWallOpening shearWallOpening = ((observableCollection.Count <= num4) ? observableCollection.FirstOrDefault() : observableCollection[num4]);
								if (shearWallOpening != null)
								{
									num5 = num + (shearWallOpening.OffsetZ + shearWallOpening.Height).UkxndTOb2wG();
									num6 = num + shearWallOpening.OffsetZ.UkxndTOb2wG();
								}
							}
							if (!(num5 >= num3 - 0.001))
							{
								iApCyF6pw3l(meshGeometry3D, xYZ3, xYZ5, xyz_1, shearWallTopologySegment.Thickness * 0.5, 0.0, length2, num5, num3);
							}
							if (num6 > num + 0.001)
							{
								iApCyF6pw3l(meshGeometry3D, xYZ3, xYZ5, xyz_1, shearWallTopologySegment.Thickness * 0.5, 0.0, length2, num, num6);
							}
						}
					}
				}
				goto IL_03ae;
				IL_03ae:
				if (i == 0)
				{
					double num7 = ((shearWallDetailModel_0.FoundationDowelLength <= 0.0) ? 500.0 : shearWallDetailModel_0.FoundationDowelLength).UkxndTOb2wG();
					double num8 = 300.0.UkxndTOb2wG();
					double num9 = sTJR9lx6QlW.Thickness * 0.5;
					Point3D point3D_ = new Point3D((xYZ - dir * num8 + norm * (num9 + num8)).X, (xYZ - dir * num8 + norm * (num9 + num8)).Y, num - num7);
					Point3D point3D_2 = new Point3D((xYZ2 + dir * num8 + norm * (num9 + num8)).X, (xYZ2 + dir * num8 + norm * (num9 + num8)).Y, num - num7);
					Point3D point3D_3 = new Point3D((xYZ2 + dir * num8 - norm * (num9 + num8)).X, (xYZ2 + dir * num8 - norm * (num9 + num8)).Y, num - num7);
					Point3D point3D_4 = new Point3D((xYZ - dir * num8 - norm * (num9 + num8)).X, (xYZ - dir * num8 - norm * (num9 + num8)).Y, num - num7);
					SNbCyz1niJV(point3D_4: new Point3D(point3D_.X, point3D_.Y, num), point3D_5: new Point3D(point3D_2.X, point3D_2.Y, num), point3D_6: new Point3D(point3D_3.X, point3D_3.Y, num), point3D_7: new Point3D(point3D_4.X, point3D_4.Y, num), meshGeometry3D_0: meshGeometry3D, point3D_0: point3D_, point3D_1: point3D_2, point3D_2: point3D_3, point3D_3: point3D_4);
				}
				continue;
				IL_015b:
				ObservableCollection<ShearWallOpening> ilist_ = (ObservableCollection<ShearWallOpening>)obj;
				dyCCyAdoj1e(meshGeometry3D, xYZ, xYZ2, dir, norm, sTJR9lx6QlW.Thickness, num, num3, ilist_, sTJR9lx6QlW.ExtStart);
				goto IL_03ae;
			}
		}
		if (meshGeometry3D.Positions.Count > 0)
		{
			GeometryModel3D geometryModel3D = new GeometryModel3D(meshGeometry3D, diffuseMaterial);
			geometryModel3D.BackMaterial = diffuseMaterial;
			model3DGroup.Children.Add(geometryModel3D);
		}
		return model3DGroup;
	}

	private static void dyCCyAdoj1e(MeshGeometry3D meshGeometry3D_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, double double_0, double double_1, double double_2, IList<ShearWallOpening> ilist_0, double double_3 = 0.0)
	{
		double double_4 = double_0 * 0.5;
		double length = (xyz_1 - xyz_0).GetLength();
		if (!(length > 0.01))
		{
			return;
		}
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			iApCyF6pw3l(meshGeometry3D_0, xyz_0, xyz_2, xyz_3, double_4, 0.0, length, double_1, double_2);
			return;
		}
		List<ShearWallOpening> list = ilist_0.OrderBy((ShearWallOpening op) => op.OffsetX).ToList();
		double num = 0.0;
		foreach (ShearWallOpening item in list)
		{
			double num2 = Math.Max(0.0, Math.Min(length, item.OffsetX.UkxndTOb2wG() + double_3));
			double num3 = Math.Max(0.0, Math.Min(length, (item.OffsetX + item.Width).UkxndTOb2wG() + double_3));
			double num4 = Math.Max(double_1, Math.Min(double_2, double_1 + item.OffsetZ.UkxndTOb2wG()));
			double num5 = Math.Max(double_1, Math.Min(double_2, num4 + item.Height.UkxndTOb2wG()));
			if (!(num3 <= num2 + 0.001))
			{
				if (!(num2 <= num + 0.01))
				{
					iApCyF6pw3l(meshGeometry3D_0, xyz_0, xyz_2, xyz_3, double_4, num, num2, double_1, double_2);
				}
				if (!(num4 <= double_1 + 0.01))
				{
					iApCyF6pw3l(meshGeometry3D_0, xyz_0, xyz_2, xyz_3, double_4, num2, num3, double_1, num4);
				}
				if (!(num5 >= double_2 - 0.01))
				{
					iApCyF6pw3l(meshGeometry3D_0, xyz_0, xyz_2, xyz_3, double_4, num2, num3, num5, double_2);
				}
				num = Math.Max(num, num3);
			}
		}
		if (length > num + 0.01)
		{
			iApCyF6pw3l(meshGeometry3D_0, xyz_0, xyz_2, xyz_3, double_4, num, length, double_1, double_2);
		}
	}

	private static void iApCyF6pw3l(MeshGeometry3D meshGeometry3D_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		if (double_2 > double_1 + 0.001 && double_4 > double_3 + 0.001)
		{
			XYZ xYZ = xyz_0 + xyz_1 * double_1;
			XYZ xYZ2 = xyz_0 + xyz_1 * double_2;
			Point3D point3D_ = new Point3D((xYZ + xyz_2 * double_0).X, (xYZ + xyz_2 * double_0).Y, double_3);
			Point3D point3D_2 = new Point3D((xYZ2 + xyz_2 * double_0).X, (xYZ2 + xyz_2 * double_0).Y, double_3);
			Point3D point3D_3 = new Point3D((xYZ2 - xyz_2 * double_0).X, (xYZ2 - xyz_2 * double_0).Y, double_3);
			Point3D point3D_4 = new Point3D((xYZ - xyz_2 * double_0).X, (xYZ - xyz_2 * double_0).Y, double_3);
			SNbCyz1niJV(point3D_4: new Point3D(point3D_.X, point3D_.Y, double_4), point3D_5: new Point3D(point3D_2.X, point3D_2.Y, double_4), point3D_6: new Point3D(point3D_3.X, point3D_3.Y, double_4), point3D_7: new Point3D(point3D_4.X, point3D_4.Y, double_4), meshGeometry3D_0: meshGeometry3D_0, point3D_0: point3D_, point3D_1: point3D_2, point3D_2: point3D_3, point3D_3: point3D_4);
		}
	}

	private static Model3DGroup AumCyYfaUoO(List<ShearWallStory> list_0, Dictionary<int, double> dictionary_0, XYZ xyz_0)
	{
		Model3DGroup model3DGroup = new Model3DGroup();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = 0.015;
		for (int i = 0; i < list_0.Count; i++)
		{
			ShearWallStory shearWallStory2 = list_0[i];
			double num2 = dictionary_0[shearWallStory2.Index];
			double num3 = ((shearWallStory2.Height <= 0.0) ? 3600.0.UkxndTOb2wG() : shearWallStory2.Height);
			double num4 = num2 + num3;
			ShearWallTopologyHelper.n4hnOH759TM(shearWallStory2);
			List<ShearWallTopologySegment> list = shearWallStory2.CachedTopology ?? ShearWallTopologyHelper.di6nOsiKRJ6(shearWallStory2);
			HashSet<string> hashSet = new HashSet<string>();
			foreach (ShearWallTopologySegment fdbR9LiBqBP in list)
			{
				XYZ xYZ = (fdbR9LiBqBP.PhysStart ?? fdbR9LiBqBP.Start) - xyz_0;
				XYZ xYZ2 = (fdbR9LiBqBP.PhysEnd ?? fdbR9LiBqBP.End) - xyz_0;
				XYZ dir = fdbR9LiBqBP.Dir;
				XYZ norm = fdbR9LiBqBP.Norm;
				object obj;
				if (fdbR9LiBqBP.Segment == null || !fdbR9LiBqBP.Segment.IsSubSegment)
				{
					ShearWallSegment segment = fdbR9LiBqBP.Segment;
					if (segment != null)
					{
						obj = segment.Openings;
						if (obj != null)
						{
							goto IL_0119;
						}
					}
					else
					{
						obj = null;
					}
					obj = new ObservableCollection<ShearWallOpening>();
					goto IL_0119;
				}
				double length = (xYZ2 - xYZ).GetLength();
				fn9Cyp1S8VW(meshGeometry3D, xYZ, dir, norm, fdbR9LiBqBP.Thickness * 0.5, 0.0, length, num2, num4, num);
				string item;
				if (string.IsNullOrEmpty(fdbR9LiBqBP.Segment.ParentWallName))
				{
					item = ((fdbR9LiBqBP.Segment.ParentWallId == 0) ? fdbR9LiBqBP.Id.ToString() : fdbR9LiBqBP.Segment.ParentWallId.ToString());
				}
				else
				{
					item = fdbR9LiBqBP.Segment.ParentWallName;
				}
				if (hashSet.Contains(item))
				{
					continue;
				}
				hashSet.Add(item);
				List<ShearWallTopologySegment> list2 = (from wi in list.Where((ShearWallTopologySegment wi) =>
					{
						if (wi.Segment == null)
						{
							return false;
						}
						if (wi.Segment.ParentWallId != 0 && wi.Segment.ParentWallId == fdbR9LiBqBP.Segment.ParentWallId)
						{
							return true;
						}
						return !string.IsNullOrEmpty(wi.Segment.ParentWallName) && wi.Segment.ParentWallName == fdbR9LiBqBP.Segment.ParentWallName;
					})
					orderby wi.Segment.SubSegmentIndex
					select wi).ToList();
				if (list2.Count <= 1)
				{
					continue;
				}
				for (int num5 = 0; num5 < list2.Count - 1; num5++)
				{
					ShearWallTopologySegment shearWallTopologySegment = list2[num5];
					ShearWallTopologySegment shearWallTopologySegment2 = list2[num5 + 1];
					XYZ xYZ3 = (shearWallTopologySegment.PhysEnd ?? shearWallTopologySegment.End) - xyz_0;
					XYZ xYZ4 = (shearWallTopologySegment2.PhysStart ?? shearWallTopologySegment2.Start) - xyz_0 - xYZ3;
					double length2 = xYZ4.GetLength();
					if (!(length2 > 0.001))
					{
						continue;
					}
					XYZ xYZ5 = xYZ4.Normalize();
					XYZ xyz_1 = new XYZ(0.0 - xYZ5.Y, xYZ5.X, 0.0);
					ObservableCollection<ShearWallOpening> observableCollection = shearWallTopologySegment.Segment.Openings ?? shearWallTopologySegment2.Segment.Openings;
					double num6 = num4 - 600.0.UkxndTOb2wG();
					double num7 = num2;
					if (observableCollection != null && observableCollection.Count > 0)
					{
						ShearWallOpening shearWallOpening = ((observableCollection.Count <= num5) ? observableCollection.FirstOrDefault() : observableCollection[num5]);
						if (shearWallOpening != null)
						{
							num6 = num2 + (shearWallOpening.OffsetZ + shearWallOpening.Height).UkxndTOb2wG();
							num7 = num2 + shearWallOpening.OffsetZ.UkxndTOb2wG();
						}
					}
					if (!(num6 >= num4 - 0.001))
					{
						fn9Cyp1S8VW(meshGeometry3D, xYZ3, xYZ5, xyz_1, shearWallTopologySegment.Thickness * 0.5, 0.0, length2, num6, num4, num);
					}
					if (num7 > num2 + 0.001)
					{
						fn9Cyp1S8VW(meshGeometry3D, xYZ3, xYZ5, xyz_1, shearWallTopologySegment.Thickness * 0.5, 0.0, length2, num2, num7, num);
					}
				}
				continue;
				IL_0119:
				ObservableCollection<ShearWallOpening> ilist_ = (ObservableCollection<ShearWallOpening>)obj;
				OkmCydwOa7G(meshGeometry3D, xYZ, xYZ2, dir, norm, fdbR9LiBqBP.Thickness, num2, num4, ilist_, num, fdbR9LiBqBP.ExtStart);
			}
		}
		if (meshGeometry3D.Positions.Count > 0)
		{
			System.Windows.Media.Media3D.Material material = G4yCytynkQq(System.Windows.Media.Color.FromRgb(148, 163, 184));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D, material));
		}
		return model3DGroup;
	}

	private static void OkmCydwOa7G(MeshGeometry3D meshGeometry3D_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, double double_0, double double_1, double double_2, IList<ShearWallOpening> ilist_0, double double_3, double double_4 = 0.0)
	{
		double double_5 = double_0 * 0.5;
		double length = (xyz_1 - xyz_0).GetLength();
		if (!(length > 0.01))
		{
			return;
		}
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			fn9Cyp1S8VW(meshGeometry3D_0, xyz_0, xyz_2, xyz_3, double_5, 0.0, length, double_1, double_2, double_3);
			return;
		}
		List<ShearWallOpening> list = ilist_0.OrderBy((ShearWallOpening op) => op.OffsetX).ToList();
		double num = 0.0;
		foreach (ShearWallOpening item in list)
		{
			double num2 = Math.Max(0.0, Math.Min(length, item.OffsetX.UkxndTOb2wG() + double_4));
			double num3 = Math.Max(0.0, Math.Min(length, (item.OffsetX + item.Width).UkxndTOb2wG() + double_4));
			double num4 = Math.Max(double_1, Math.Min(double_2, double_1 + item.OffsetZ.UkxndTOb2wG()));
			double num5 = Math.Max(double_1, Math.Min(double_2, num4 + item.Height.UkxndTOb2wG()));
			if (!(num3 <= num2 + 0.001))
			{
				if (!(num2 <= num + 0.01))
				{
					fn9Cyp1S8VW(meshGeometry3D_0, xyz_0, xyz_2, xyz_3, double_5, num, num2, double_1, double_2, double_3);
				}
				if (!(num4 <= double_1 + 0.01))
				{
					fn9Cyp1S8VW(meshGeometry3D_0, xyz_0, xyz_2, xyz_3, double_5, num2, num3, double_1, num4, double_3);
				}
				if (!(num5 >= double_2 - 0.01))
				{
					fn9Cyp1S8VW(meshGeometry3D_0, xyz_0, xyz_2, xyz_3, double_5, num2, num3, num5, double_2, double_3);
				}
				num = Math.Max(num, num3);
			}
		}
		if (length > num + 0.01)
		{
			fn9Cyp1S8VW(meshGeometry3D_0, xyz_0, xyz_2, xyz_3, double_5, num, length, double_1, double_2, double_3);
		}
	}

	private static void fn9Cyp1S8VW(MeshGeometry3D meshGeometry3D_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		if (double_2 > double_1 + 0.001 && double_4 > double_3 + 0.001)
		{
			XYZ xYZ = xyz_0 + xyz_1 * double_1;
			XYZ xYZ2 = xyz_0 + xyz_1 * double_2;
			Point3D point3D = new Point3D((xYZ + xyz_2 * double_0).X, (xYZ + xyz_2 * double_0).Y, double_3);
			Point3D point3D2 = new Point3D((xYZ2 + xyz_2 * double_0).X, (xYZ2 + xyz_2 * double_0).Y, double_3);
			Point3D point3D3 = new Point3D((xYZ2 - xyz_2 * double_0).X, (xYZ2 - xyz_2 * double_0).Y, double_3);
			Point3D point3D4 = new Point3D((xYZ - xyz_2 * double_0).X, (xYZ - xyz_2 * double_0).Y, double_3);
			Point3D point3D5 = new Point3D(point3D.X, point3D.Y, double_4);
			Point3D point3D6 = new Point3D(point3D2.X, point3D2.Y, double_4);
			Point3D point3D7 = new Point3D(point3D3.X, point3D3.Y, double_4);
			Point3D point3D8 = new Point3D(point3D4.X, point3D4.Y, double_4);
			CJiCSnobZr8(meshGeometry3D_0, point3D, point3D5, double_5, 4);
			CJiCSnobZr8(meshGeometry3D_0, point3D2, point3D6, double_5, 4);
			CJiCSnobZr8(meshGeometry3D_0, point3D3, point3D7, double_5, 4);
			CJiCSnobZr8(meshGeometry3D_0, point3D4, point3D8, double_5, 4);
			CJiCSnobZr8(meshGeometry3D_0, point3D, point3D2, double_5, 4);
			CJiCSnobZr8(meshGeometry3D_0, point3D2, point3D3, double_5, 4);
			CJiCSnobZr8(meshGeometry3D_0, point3D3, point3D4, double_5, 4);
			CJiCSnobZr8(meshGeometry3D_0, point3D4, point3D, double_5, 4);
			CJiCSnobZr8(meshGeometry3D_0, point3D5, point3D6, double_5, 4);
			CJiCSnobZr8(meshGeometry3D_0, point3D6, point3D7, double_5, 4);
			CJiCSnobZr8(meshGeometry3D_0, point3D7, point3D8, double_5, 4);
			CJiCSnobZr8(meshGeometry3D_0, point3D8, point3D5, double_5, 4);
		}
	}

	private static System.Windows.Media.Media3D.Material G4yCytynkQq(System.Windows.Media.Color color_0)
	{
		return new MaterialGroup
		{
			Children = 
			{
				(System.Windows.Media.Media3D.Material)new DiffuseMaterial(new SolidColorBrush(color_0)),
				(System.Windows.Media.Media3D.Material)new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(120, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 40.0)
			}
		};
	}

	private static void SNbCyz1niJV(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, Point3D point3D_2, Point3D point3D_3, Point3D point3D_4, Point3D point3D_5, Point3D point3D_6, Point3D point3D_7)
	{
		kCGCSVe4dC3(meshGeometry3D_0, point3D_3, point3D_2, point3D_1, point3D_0);
		kCGCSVe4dC3(meshGeometry3D_0, point3D_4, point3D_5, point3D_6, point3D_7);
		kCGCSVe4dC3(meshGeometry3D_0, point3D_0, point3D_1, point3D_5, point3D_4);
		kCGCSVe4dC3(meshGeometry3D_0, point3D_1, point3D_2, point3D_6, point3D_5);
		kCGCSVe4dC3(meshGeometry3D_0, point3D_2, point3D_3, point3D_7, point3D_6);
		kCGCSVe4dC3(meshGeometry3D_0, point3D_3, point3D_0, point3D_4, point3D_7);
	}

	private static void kCGCSVe4dC3(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, Point3D point3D_2, Point3D point3D_3)
	{
		int count = meshGeometry3D_0.Positions.Count;
		meshGeometry3D_0.Positions.Add(point3D_0);
		meshGeometry3D_0.Positions.Add(point3D_1);
		meshGeometry3D_0.Positions.Add(point3D_2);
		meshGeometry3D_0.Positions.Add(point3D_3);
		meshGeometry3D_0.TriangleIndices.Add(count);
		meshGeometry3D_0.TriangleIndices.Add(count + 1);
		meshGeometry3D_0.TriangleIndices.Add(count + 2);
		meshGeometry3D_0.TriangleIndices.Add(count);
		meshGeometry3D_0.TriangleIndices.Add(count + 2);
		meshGeometry3D_0.TriangleIndices.Add(count + 3);
	}

	private static void CJiCSnobZr8(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_0, int int_0 = 8)
	{
		Vector3D vector = point3D_1 - point3D_0;
		if (vector.Length >= 0.0001)
		{
			vector.Normalize();
			Vector3D vector2 = ((Math.Abs(vector.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
			Vector3D vector3D = Vector3D.CrossProduct(vector, vector2);
			vector3D.Normalize();
			Vector3D vector3D2 = Vector3D.CrossProduct(vector, vector3D);
			vector3D2.Normalize();
			int count = meshGeometry3D_0.Positions.Count;
			for (int i = 0; i < int_0; i++)
			{
				double num = Math.PI * 2.0 * (double)i / (double)int_0;
				Vector3D vector3D3 = vector3D * Math.Cos(num) + vector3D2 * Math.Sin(num);
				Point3D value = point3D_0 + vector3D3 * double_0;
				Point3D value2 = point3D_1 + vector3D3 * double_0;
				meshGeometry3D_0.Positions.Add(value);
				meshGeometry3D_0.Positions.Add(value2);
			}
			for (int j = 0; j < int_0; j++)
			{
				int num2 = (j + 1) % int_0;
				int value3 = count + j * 2;
				int value4 = count + j * 2 + 1;
				int value5 = count + num2 * 2 + 1;
				int value6 = count + num2 * 2;
				meshGeometry3D_0.TriangleIndices.Add(value3);
				meshGeometry3D_0.TriangleIndices.Add(value4);
				meshGeometry3D_0.TriangleIndices.Add(value5);
				meshGeometry3D_0.TriangleIndices.Add(value3);
				meshGeometry3D_0.TriangleIndices.Add(value5);
				meshGeometry3D_0.TriangleIndices.Add(value6);
			}
		}
	}

	private static List<XYZ> MXgCSsD7PXI(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, double double_2, bool bool_0, bool bool_1, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8 = 0.0)
	{
		double num = double_7 / Math.Sqrt(2.0);
		double num2 = ((!bool_1) ? (-1.0) : 1.0);
		double num3 = ((!bool_0) ? (-1.0) : 1.0);
		double num4 = double_1;
		double num5 = double_2;
		if (!(Math.Abs(double_8) <= 0.0001))
		{
			if (!(bool_0 & bool_1))
			{
				if (!bool_0 || bool_1)
				{
					if (!(!bool_0 & bool_1))
					{
						if (!bool_0 && !bool_1)
						{
							num4 += double_8 * 0.7071;
							num5 -= double_8 * 0.7071;
						}
					}
					else
					{
						num4 -= double_8 * 0.7071;
						num5 -= double_8 * 0.7071;
					}
				}
				else
				{
					num4 += double_8 * 0.7071;
					num5 += double_8 * 0.7071;
				}
			}
			else
			{
				num4 -= double_8 * 0.7071;
				num5 += double_8 * 0.7071;
			}
		}
		double num6 = num4 + num2 * num;
		double num7 = num5 + num3 * num;
		double? num8 = null;
		double? num9 = null;
		if (!bool_0 || !(num7 > double_6))
		{
			if (!bool_0 && num7 < double_5)
			{
				double num10 = num5 - double_5;
				if (num10 <= 0.01)
				{
					num6 = num4 + num2 * double_7;
					num7 = double_5;
				}
				else
				{
					double num11 = Math.Max(0.0, double_7 - num10 * Math.Sqrt(2.0));
					num8 = num4 + num2 * num10;
					num9 = double_5;
					num6 = num8.Value + num2 * num11;
					num7 = double_5;
				}
			}
		}
		else
		{
			double num12 = double_6 - num5;
			if (num12 <= 0.01)
			{
				num6 = num4 + num2 * double_7;
				num7 = double_6;
			}
			else
			{
				double num13 = Math.Max(0.0, double_7 - num12 * Math.Sqrt(2.0));
				num8 = num4 + num2 * num12;
				num9 = double_6;
				num6 = num8.Value + num2 * num13;
				num7 = double_6;
			}
		}
		double num14 = num4 - num2 * num;
		double z = num5 - num3 * num;
		double? num15 = null;
		double? num16 = null;
		if (!bool_1 || !(num14 < double_3))
		{
			if (!bool_1 && num14 > double_4)
			{
				double num17 = double_4 - num4;
				if (num17 <= 0.01)
				{
					num14 = double_4;
					z = num5 - num3 * double_7;
				}
				else
				{
					double num18 = Math.Max(0.0, double_7 - num17 * Math.Sqrt(2.0));
					num15 = double_4;
					num16 = num5 - num3 * num17;
					num14 = double_4;
					z = num16.Value - num3 * num18;
				}
			}
		}
		else
		{
			double num19 = num4 - double_3;
			if (num19 <= 0.01)
			{
				num14 = double_3;
				z = num5 - num3 * double_7;
			}
			else
			{
				double num20 = Math.Max(0.0, double_7 - num19 * Math.Sqrt(2.0));
				num15 = double_3;
				num16 = num5 - num3 * num19;
				num14 = double_3;
				z = num16.Value - num3 * num20;
			}
		}
		List<XYZ> list = new List<XYZ>();
		list.Add(xyz_0 + xyz_1 * num14 + xyz_2 * double_0 + new XYZ(0.0, 0.0, z));
		if (num15.HasValue && num16.HasValue)
		{
			list.Add(xyz_0 + xyz_1 * num15.Value + xyz_2 * double_0 + new XYZ(0.0, 0.0, num16.Value));
		}
		if (num8.HasValue && num9.HasValue)
		{
			list.Add(xyz_0 + xyz_1 * num8.Value + xyz_2 * double_0 + new XYZ(0.0, 0.0, num9.Value));
		}
		list.Add(xyz_0 + xyz_1 * num6 + xyz_2 * double_0 + new XYZ(0.0, 0.0, num7));
		return list;
	}

	private static Point3D H9qCSHt4FsD(List<XYZ> list_0, double double_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return new Point3D(0.0, 0.0, 0.0);
		}
		if (list_0.Count != 1)
		{
			double num = 0.0;
			for (int i = 0; i < list_0.Count - 1; i++)
			{
				num += list_0[i].DistanceTo(list_0[i + 1]);
			}
			if (num >= 0.0001)
			{
				double num2 = num * double_0;
				double num3 = 0.0;
				for (int j = 0; j < list_0.Count - 1; j++)
				{
					double num4 = list_0[j].DistanceTo(list_0[j + 1]);
					if (!(num3 + num4 < num2) || j == list_0.Count - 2)
					{
						double val = ((num4 <= 0.0001) ? 0.0 : ((num2 - num3) / num4));
						val = Math.Max(0.0, Math.Min(1.0, val));
						XYZ xYZ = list_0[j] + val * (list_0[j + 1] - list_0[j]);
						return new Point3D(xYZ.X, xYZ.Y, xYZ.Z);
					}
					num3 += num4;
				}
				return new Point3D(list_0.Last().X, list_0.Last().Y, list_0.Last().Z);
			}
			return new Point3D(list_0[0].X, list_0[0].Y, list_0[0].Z);
		}
		return new Point3D(list_0[0].X, list_0[0].Y, list_0[0].Z);
	}

	internal static bool qiVkgRwAqowWiGsf5eZA()
	{
		return udVfDswAOKp92wUMb84x == null;
	}
}
