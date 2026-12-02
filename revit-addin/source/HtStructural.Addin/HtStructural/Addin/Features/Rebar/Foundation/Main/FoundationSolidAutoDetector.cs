using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Main;

internal static class FoundationSolidAutoDetector
{
	private class A7pTE0RDP6dEwbDktJwk
	{
		[CompilerGenerated]
		private PlanarFace wbFRDRxqjUX;

		[CompilerGenerated]
		private double Rb2RDJIXy5V;

		[CompilerGenerated]
		private double mPPRDDUxCtE;

		[CompilerGenerated]
		private List<(double, double)> EpmRDb664Ya;

		[CompilerGenerated]
		private List<List<(double, double)>> NtkRDvbbcgw = new List<List<(double, double)>>();

		private static object XxisHJ2erinZIC9qHWiE;

		public PlanarFace Face
		{
			[CompilerGenerated]
			get
			{
				return wbFRDRxqjUX;
			}
			[CompilerGenerated]
			set
			{
				wbFRDRxqjUX = value;
			}
		}

		public double ElevationZ
		{
			[CompilerGenerated]
			get
			{
				return Rb2RDJIXy5V;
			}
			[CompilerGenerated]
			set
			{
				Rb2RDJIXy5V = value;
			}
		}

		public double Area
		{
			[CompilerGenerated]
			get
			{
				return mPPRDDUxCtE;
			}
			[CompilerGenerated]
			set
			{
				mPPRDDUxCtE = value;
			}
		}

		public List<(double X, double Y)> OuterLoop
		{
			[CompilerGenerated]
			get
			{
				return EpmRDb664Ya;
			}
			[CompilerGenerated]
			set
			{
				EpmRDb664Ya = value;
			}
		}

		public List<List<(double X, double Y)>> InnerLoops
		{
			[CompilerGenerated]
			get
			{
				return NtkRDvbbcgw;
			}
			[CompilerGenerated]
			set
			{
				NtkRDvbbcgw = value;
			}
		}

		internal static bool zjjdrm2eXTSD1fIkjDKJ()
		{
			return XxisHJ2erinZIC9qHWiE == null;
		}
	}

	private static object rXBCUiwzZa0WhZAWXBSW;

	public static double hdjimXXrvZc(IList<(double, double)> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = 0; i < ilist_0.Count; i++)
		{
			(double, double) tuple = ilist_0[i];
			(double, double) tuple2 = ilist_0[(i + 1) % ilist_0.Count];
			num += tuple.Item1 * tuple2.Item2 - tuple2.Item1 * tuple.Item2;
		}
		return num / 2.0;
	}

	public static List<(double, double)> PECim0nnaS5(double double_0, double double_1)
	{
		return new List<(double, double)>
		{
			(0.0, 0.0),
			(double_0, 0.0),
			(double_0, double_1),
			(0.0, double_1)
		};
	}

	public static List<(double, double)> pSfim2bfQY9(List<(double, double)> list_0)
	{
		return FoundationSolidDetector.giKiNGtLMWt(list_0);
	}

	public static FoundationSolidCandidateResult pg6imf5Byed(Element element_0)
	{
		FoundationSolidCandidateResult foundationSolidCandidateResult2 = new FoundationSolidCandidateResult();
		if (element_0 != null)
		{
			Document document = element_0.Document;
			Options options = new Options
			{
				ComputeReferences = false,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = false
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (!(geometryElement == null))
			{
				List<Solid> list = new List<Solid>();
				sRkimIhc40J(geometryElement, list);
				if (list.Count != 0)
				{
					int num = 0;
					foreach (Solid item in list)
					{
						FoundationSolidCandidate foundationSolidCandidate = pVkimysofmB(document, item, num++);
						if (foundationSolidCandidate != null)
						{
							foundationSolidCandidateResult2.Candidates.Add(foundationSolidCandidate);
						}
					}
					if (foundationSolidCandidateResult2.Candidates.Count == 0)
					{
						return foundationSolidCandidateResult2;
					}
					FoundationSolidCandidate foundationSolidCandidate2 = (foundationSolidCandidateResult2.Selected = (from c in foundationSolidCandidateResult2.Candidates
						where c.Role != FoundationSolidRole.LeanConcrete
						orderby c.VolumeFt3 descending
						select c).FirstOrDefault() ?? foundationSolidCandidateResult2.Candidates.First());
					foundationSolidCandidateResult2.Method = FoundationDetectionMethod.Geometry;
					foundationSolidCandidateResult2.Description = string.Format(CultureInfo.InvariantCulture, "Tu dong nhan dien khoi #{0} ({1:F0}x{2:F0}x{3:F0} mm).", foundationSolidCandidate2.Index + 1, foundationSolidCandidate2.LengthMm, foundationSolidCandidate2.WidthMm, foundationSolidCandidate2.ThicknessMm);
					return foundationSolidCandidateResult2;
				}
				return foundationSolidCandidateResult2;
			}
			return foundationSolidCandidateResult2;
		}
		return foundationSolidCandidateResult2;
	}

	private static void sRkimIhc40J(GeometryElement geometryElement_0, List<Solid> list_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						sRkimIhc40J(instanceGeometry, list_0);
					}
				}
			}
			else if (solid.Volume > 1E-06 && solid.Faces.Size > 0)
			{
				list_0.Add(solid);
			}
		}
	}

	private static FoundationSolidCandidate pVkimysofmB(Document document_0, Solid solid_0, int int_0)
	{
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MinValue;
		double num6 = double.MinValue;
		foreach (Edge edge in solid_0.Edges)
		{
			foreach (XYZ item in edge.Tessellate())
			{
				if (!(item.X >= num))
				{
					num = item.X;
				}
				if (!(item.Y >= num2))
				{
					num2 = item.Y;
				}
				if (!(item.Z >= num3))
				{
					num3 = item.Z;
				}
				if (!(item.X <= num4))
				{
					num4 = item.X;
				}
				if (!(item.Y <= num5))
				{
					num5 = item.Y;
				}
				if (item.Z > num6)
				{
					num6 = item.Z;
				}
			}
		}
		if (!(num <= num4) || num2 > num5 || num3 > num6)
		{
			return null;
		}
		FoundationSolidCandidate foundationSolidCandidate = new FoundationSolidCandidate
		{
			Index = int_0,
			MinX = num,
			MinY = num2,
			MinZ = num3,
			MaxX = num4,
			MaxY = num5,
			MaxZ = num6,
			VolumeFt3 = solid_0.Volume,
			SubcategoryName = B5kimSwjjDB(document_0, solid_0),
			MaterialName = II5imWAYiN5(document_0, solid_0)
		};
		Aefim8ZElV3(solid_0, num, num2, num3, foundationSolidCandidate);
		Wy9im5SwIIQ(solid_0, num, num2, num3, num6, foundationSolidCandidate);
		return foundationSolidCandidate;
	}

	private static string B5kimSwjjDB(Document document_0, GeometryObject geometryObject_0)
	{
		try
		{
			ElementId graphicsStyleId = geometryObject_0.GraphicsStyleId;
			if (graphicsStyleId != null && graphicsStyleId != ElementId.InvalidElementId)
			{
				GraphicsStyle graphicsStyle = document_0.GetElement(graphicsStyleId) as GraphicsStyle;
				if (graphicsStyle?.GraphicsStyleCategory != null)
				{
					return graphicsStyle.GraphicsStyleCategory.Name;
				}
			}
		}
		catch
		{
		}
		return "";
	}

	private static string II5imWAYiN5(Document document_0, Solid solid_0)
	{
		try
		{
			foreach (Face face in solid_0.Faces)
			{
				ElementId materialElementId = face.MaterialElementId;
				if (materialElementId != null && materialElementId != ElementId.InvalidElementId && document_0.GetElement(materialElementId) is Material material)
				{
					return material.Name;
				}
			}
		}
		catch
		{
		}
		return "";
	}

	private static void Aefim8ZElV3(Solid solid_0, double double_0, double double_1, double double_2, FoundationSolidCandidate foundationSolidCandidate_0)
	{
		try
		{
			List<A7pTE0RDP6dEwbDktJwk> list = new List<A7pTE0RDP6dEwbDktJwk>();
			foreach (Face face in solid_0.Faces)
			{
				if (!(face is PlanarFace planarFace) || Math.Abs(planarFace.FaceNormal.Z - 1.0) > 0.01)
				{
					continue;
				}
				EdgeArrayArray edgeLoops = planarFace.EdgeLoops;
				if (edgeLoops == null || edgeLoops.Size == 0)
				{
					continue;
				}
				List<List<(double, double)>> list2 = new List<List<(double, double)>>();
				for (int i = 0; i < edgeLoops.Size; i++)
				{
					EdgeArray edgeArray = edgeLoops.get_Item(i);
					List<(double, double)> list3 = new List<(double, double)>();
					foreach (Edge item2 in edgeArray)
					{
						Curve curve = item2.AsCurve();
						if (!(curve == null))
						{
							XYZ endPoint = curve.GetEndPoint(0);
							list3.Add(((endPoint.X - double_0).swCnd3aqcXu(), (endPoint.Y - double_1).swCnd3aqcXu()));
						}
					}
					List<(double, double)> list4 = FoundationSolidDetector.giKiNGtLMWt(list3);
					if (list4 != null && list4.Count >= 3)
					{
						list2.Add(list4);
					}
				}
				if (list2.Count != 0)
				{
					List<List<(double, double)>> list5 = list2.OrderByDescending((List<(double X, double Y)> l) => Math.Abs(hdjimXXrvZc(l))).ToList();
					A7pTE0RDP6dEwbDktJwk item = new A7pTE0RDP6dEwbDktJwk
					{
						Face = planarFace,
						ElevationZ = planarFace.Origin.Z,
						Area = planarFace.Area,
						OuterLoop = list5[0],
						InnerLoops = list5.Skip(1).ToList()
					};
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			double r9uRD1W30Or = 5.0 / 508.0;
			List<List<A7pTE0RDP6dEwbDktJwk>> list6 = new List<List<A7pTE0RDP6dEwbDktJwk>>();
			foreach (A7pTE0RDP6dEwbDktJwk pKhRDaMQKP5 in list.OrderByDescending((A7pTE0RDP6dEwbDktJwk f) => f.ElevationZ).ToList())
			{
				List<A7pTE0RDP6dEwbDktJwk> list7 = list6.FirstOrDefault((List<A7pTE0RDP6dEwbDktJwk> g) => Math.Abs(g[0].ElevationZ - pKhRDaMQKP5.ElevationZ) <= r9uRD1W30Or);
				if (list7 != null)
				{
					list7.Add(pKhRDaMQKP5);
					continue;
				}
				list6.Add(new List<A7pTE0RDP6dEwbDktJwk> { pKhRDaMQKP5 });
			}
			List<A7pTE0RDP6dEwbDktJwk> source = list6[0];
			double rgPRD7qrKgu = source.Average((A7pTE0RDP6dEwbDktJwk f) => f.ElevationZ);
			A7pTE0RDP6dEwbDktJwk a7pTE0RDP6dEwbDktJwk = source.OrderByDescending((A7pTE0RDP6dEwbDktJwk f) => f.Area).First();
			foundationSolidCandidate_0.Outline = a7pTE0RDP6dEwbDktJwk.OuterLoop;
			foundationSolidCandidate_0.Holes = ((a7pTE0RDP6dEwbDktJwk.InnerLoops != null) ? new List<List<(double, double)>>(a7pTE0RDP6dEwbDktJwk.InnerLoops) : new List<List<(double, double)>>());
			double AwPRDOHHUfb = 0.09842519685039369;
			double p5NRDqfv3ce = 0.09842519685039369;
			List<A7pTE0RDP6dEwbDktJwk> list8 = list6.Skip(1).FirstOrDefault((List<A7pTE0RDP6dEwbDktJwk> g) =>
			{
				double num2 = g.Average((A7pTE0RDP6dEwbDktJwk f) => f.ElevationZ);
				return !(rgPRD7qrKgu - num2 < AwPRDOHHUfb) && num2 - double_2 >= p5NRDqfv3ce;
			});
			if (list8 != null)
			{
				double num = list8.Average((A7pTE0RDP6dEwbDktJwk f) => f.ElevationZ);
				A7pTE0RDP6dEwbDktJwk a7pTE0RDP6dEwbDktJwk2 = list8.OrderByDescending((A7pTE0RDP6dEwbDktJwk f) => f.Area).First();
				foundationSolidCandidate_0.HasVoidPit = true;
				foundationSolidCandidate_0.PitElevationZ = num;
				foundationSolidCandidate_0.PitThicknessMm = (num - double_2).swCnd3aqcXu();
				foundationSolidCandidate_0.PitStepDepthMm = (rgPRD7qrKgu - num).swCnd3aqcXu();
				foundationSolidCandidate_0.PitOutline = a7pTE0RDP6dEwbDktJwk2.OuterLoop;
				foundationSolidCandidate_0.PitHoles = a7pTE0RDP6dEwbDktJwk2.InnerLoops ?? new List<List<(double, double)>>();
			}
		}
		catch (Exception)
		{
		}
	}

	private static void Wy9im5SwIIQ(Solid solid_0, double double_0, double double_1, double double_2, double double_3, FoundationSolidCandidate foundationSolidCandidate_0)
	{
		try
		{
			List<A7pTE0RDP6dEwbDktJwk> list = new List<A7pTE0RDP6dEwbDktJwk>();
			List<PlanarFace> list2 = new List<PlanarFace>();
			foreach (Face face in solid_0.Faces)
			{
				if (!(face is PlanarFace { FaceNormal: var faceNormal } planarFace))
				{
					continue;
				}
				if (!faceNormal.IsAlmostEqualTo(-XYZ.BasisZ, 0.05))
				{
					if (faceNormal.Z < -0.05 && Math.Abs(faceNormal.Z) < 0.95)
					{
						list2.Add(planarFace);
					}
					continue;
				}
				EdgeArrayArray edgeLoops = planarFace.EdgeLoops;
				if (edgeLoops == null || edgeLoops.Size == 0)
				{
					continue;
				}
				List<List<(double, double)>> list3 = new List<List<(double, double)>>();
				for (int i = 0; i < edgeLoops.Size; i++)
				{
					EdgeArray edgeArray = edgeLoops.get_Item(i);
					List<(double, double)> list4 = new List<(double, double)>();
					foreach (Edge item in edgeArray)
					{
						Curve curve = item.AsCurve();
						if (!(curve == null))
						{
							XYZ endPoint = curve.GetEndPoint(0);
							list4.Add(((endPoint.X - double_0).swCnd3aqcXu(), (endPoint.Y - double_1).swCnd3aqcXu()));
						}
					}
					List<(double, double)> list5 = FoundationSolidDetector.giKiNGtLMWt(list4);
					if (list5 != null && list5.Count >= 3)
					{
						list3.Add(list5);
					}
				}
				if (list3.Count != 0)
				{
					List<List<(double, double)>> list6 = list3.OrderByDescending((List<(double X, double Y)> l) => Math.Abs(hdjimXXrvZc(l))).ToList();
					list.Add(new A7pTE0RDP6dEwbDktJwk
					{
						Face = planarFace,
						ElevationZ = planarFace.Origin.Z,
						Area = planarFace.Area,
						OuterLoop = list6[0],
						InnerLoops = list6.Skip(1).ToList()
					});
				}
			}
			if (list2.Count < 2 && list.Count < 2)
			{
				return;
			}
			foundationSolidCandidate_0.HasSlopedChamfer = true;
			A7pTE0RDP6dEwbDktJwk a7pTE0RDP6dEwbDktJwk = list.OrderBy((A7pTE0RDP6dEwbDktJwk f) => f.ElevationZ).FirstOrDefault();
			A7pTE0RDP6dEwbDktJwk a7pTE0RDP6dEwbDktJwk2 = list.OrderByDescending((A7pTE0RDP6dEwbDktJwk f) => f.ElevationZ).FirstOrDefault();
			double num = (double_3 - double_2).swCnd3aqcXu();
			double num2 = num;
			if (a7pTE0RDP6dEwbDktJwk == null || a7pTE0RDP6dEwbDktJwk2 == null || a7pTE0RDP6dEwbDktJwk2 == a7pTE0RDP6dEwbDktJwk)
			{
				if (list2.Count > 0)
				{
					double num3 = double.MinValue;
					foreach (PlanarFace item2 in list2)
					{
						foreach (EdgeArray edgeLoop in item2.EdgeLoops)
						{
							foreach (Edge item3 in edgeLoop)
							{
								XYZ xYZ = item3.AsCurve()?.GetEndPoint(0);
								if (xYZ != null && xYZ.Z > num3)
								{
									num3 = xYZ.Z;
								}
							}
						}
					}
					if (num3 > double_2 + 0.1)
					{
						num2 = Math.Max(300.0, num - (num3 - double_2).swCnd3aqcXu());
					}
				}
			}
			else
			{
				double num4 = (a7pTE0RDP6dEwbDktJwk2.ElevationZ - a7pTE0RDP6dEwbDktJwk.ElevationZ).swCnd3aqcXu();
				if (num4 > 50.0)
				{
					num2 = Math.Max(300.0, num - num4);
				}
			}
			foundationSolidCandidate_0.WingThickness = num2;
			double num5 = Math.Max(100.0, num - num2);
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			double num9 = 0.0;
			double num10 = 0.0;
			double num11 = 0.0;
			double chamferRunLeftX = num5;
			double chamferRunRightX = num5;
			double chamferRunBottomY = num5;
			double chamferRunTopY = num5;
			if (a7pTE0RDP6dEwbDktJwk != null && a7pTE0RDP6dEwbDktJwk.OuterLoop != null && a7pTE0RDP6dEwbDktJwk.OuterLoop.Count >= 3)
			{
				double num12 = a7pTE0RDP6dEwbDktJwk.OuterLoop.Min(((double X, double Y) p) => p.X);
				double num13 = a7pTE0RDP6dEwbDktJwk.OuterLoop.Max(((double X, double Y) p) => p.X);
				double num14 = a7pTE0RDP6dEwbDktJwk.OuterLoop.Min(((double X, double Y) p) => p.Y);
				double num15 = a7pTE0RDP6dEwbDktJwk.OuterLoop.Max(((double X, double Y) p) => p.Y);
				double lengthMm = foundationSolidCandidate_0.LengthMm;
				double widthMm = foundationSolidCandidate_0.WidthMm;
				if (num13 > num12 && num13 - num12 > 500.0)
				{
					num6 = num13 - num12;
					double num16 = Math.Max(0.0, num12);
					double num17 = Math.Max(0.0, lengthMm - num13);
					if (!(num16 <= 300.0))
					{
						num8 = Math.Max(200.0, num16 - num5);
						chamferRunLeftX = num16 - num8;
					}
					if (num17 > 300.0)
					{
						num9 = Math.Max(200.0, num17 - num5);
						chamferRunRightX = num17 - num9;
					}
				}
				if (num15 > num14 && num15 - num14 > 500.0)
				{
					num7 = num15 - num14;
					double num18 = Math.Max(0.0, num14);
					double num19 = Math.Max(0.0, widthMm - num15);
					if (!(num18 <= 300.0))
					{
						num10 = Math.Max(200.0, num18 - num5);
						chamferRunBottomY = num18 - num10;
					}
					if (num19 > 300.0)
					{
						num11 = Math.Max(200.0, num19 - num5);
						chamferRunTopY = num19 - num11;
					}
				}
			}
			if (!(num6 > 0.0))
			{
				num6 = Math.Max(1000.0, foundationSolidCandidate_0.LengthMm - 2.0 * (1500.0 + num5));
			}
			if (num8 > 0.0 || !(num9 <= 0.0))
			{
				if (num8 > 0.0)
				{
					if (!(num9 > 0.0))
					{
						num9 = num8;
					}
				}
				else
				{
					num8 = num9;
				}
			}
			else
			{
				num8 = Math.Max(200.0, (foundationSolidCandidate_0.LengthMm - num6 - 2.0 * num5) / 2.0);
				num9 = num8;
			}
			if (!(num7 > 0.0))
			{
				num7 = Math.Max(1000.0, foundationSolidCandidate_0.WidthMm - 2.0 * (1500.0 + num5));
			}
			if (num10 > 0.0 || !(num11 <= 0.0))
			{
				if (num10 > 0.0)
				{
					if (!(num11 > 0.0))
					{
						num11 = num10;
					}
				}
				else
				{
					num10 = num11;
				}
			}
			else
			{
				num10 = Math.Max(200.0, (foundationSolidCandidate_0.WidthMm - num7 - 2.0 * num5) / 2.0);
				num11 = num10;
			}
			foundationSolidCandidate_0.DeepBottomLengthX = num6;
			foundationSolidCandidate_0.WingLeftLengthX = num8;
			foundationSolidCandidate_0.ChamferRunLeftX = chamferRunLeftX;
			foundationSolidCandidate_0.WingRightLengthX = num9;
			foundationSolidCandidate_0.ChamferRunRightX = chamferRunRightX;
			foundationSolidCandidate_0.DeepBottomLengthY = num7;
			foundationSolidCandidate_0.WingBottomLengthY = num10;
			foundationSolidCandidate_0.ChamferRunBottomY = chamferRunBottomY;
			foundationSolidCandidate_0.WingTopLengthY = num11;
			foundationSolidCandidate_0.ChamferRunTopY = chamferRunTopY;
		}
		catch (Exception)
		{
		}
	}

	public static void Apply(FoundationItemModel model, FoundationSolidCandidate info)
	{
		if (model == null || info == null)
		{
			return;
		}
		model.Length = info.LengthMm;
		model.Width = info.WidthMm;
		model.Thickness = info.ThicknessMm;
		model.BasePoint = new XYZ(info.MinX, info.MinY, info.MinZ);
		model.TopPoint = new XYZ(info.MaxX, info.MaxY, info.MaxZ);
		model.BoundaryVertices = ((info.Outline != null && info.Outline.Count >= 3) ? new List<(double, double)>(info.Outline) : PECim0nnaS5(info.LengthMm, info.WidthMm));
		model.BoundaryHoles = ((info.Holes != null && info.Holes.Count > 0) ? new List<List<(double, double)>>(info.Holes) : new List<List<(double, double)>>());
		if (info.HasSlopedChamfer)
		{
			model.HasSlopedChamferBottom = true;
			model.WingThickness = info.WingThickness;
			model.WingLeftLengthX = info.WingLeftLengthX;
			model.WingRightLengthX = info.WingRightLengthX;
			model.ChamferRunLeftX = info.ChamferRunLeftX;
			model.ChamferRunRightX = info.ChamferRunRightX;
			model.DeepBottomLengthX = info.DeepBottomLengthX;
			model.WingBottomLengthY = info.WingBottomLengthY;
			model.WingTopLengthY = info.WingTopLengthY;
			model.ChamferRunBottomY = info.ChamferRunBottomY;
			model.ChamferRunTopY = info.ChamferRunTopY;
			model.DeepBottomLengthY = info.DeepBottomLengthY;
		}
		if (info.HasVoidPit && info.PitOutline != null && info.PitOutline.Count >= 3)
		{
			FoundationItemModel foundationItemModel = (model.CompositeInnerFoundation = new FoundationItemModel
			{
				FoundationElement = model.FoundationElement,
				Mark = model.Mark + "_Pit",
				Length = Math.Max(0.0, info.PitOutline.Max(((double X, double Y) p) => p.X) - info.PitOutline.Min(((double X, double Y) p) => p.X)),
				Width = Math.Max(0.0, info.PitOutline.Max(((double X, double Y) p) => p.Y) - info.PitOutline.Min(((double X, double Y) p) => p.Y)),
				Thickness = info.PitThicknessMm,
				BasePoint = new XYZ(model.BasePoint.X, model.BasePoint.Y, model.BasePoint.Z),
				TopPoint = new XYZ(model.BasePoint.X, model.BasePoint.Y, info.PitElevationZ),
				BoundaryVertices = new List<(double, double)>(info.PitOutline),
				BoundaryHoles = ((info.PitHoles == null) ? new List<List<(double, double)>>() : new List<List<(double, double)>>(info.PitHoles))
			});
			model.CompositeInnerBoundaryVertices = new List<(double, double)>(info.PitOutline);
			model.CompositeInnerBoundaryHoles = foundationItemModel.BoundaryHoles;
			if (model.BoundaryHoles.Count == 0)
			{
				model.BoundaryHoles.Add(new List<(double, double)>(info.PitOutline));
			}
			model.CoreBoundaryVertices = new List<(double, double)>(info.PitOutline);
			model.CoreBasePoint = foundationItemModel.BasePoint;
			model.CoreTopPoint = foundationItemModel.TopPoint;
			double num = model.CoreBoundaryVertices.Average(((double X, double Y) p) => p.X);
			double num2 = model.CoreBoundaryVertices.Average(((double X, double Y) p) => p.Y);
			XYZ xYZ = model.DirectionX ?? XYZ.BasisX;
			XYZ xYZ2 = model.DirectionY ?? XYZ.BasisY;
			model.SectionCutU = num * xYZ.X + num2 * xYZ.Y;
			model.SectionCutV = num * xYZ2.X + num2 * xYZ2.Y;
			model.CoreDetectionInfo = string.Format(CultureInfo.InvariantCulture, "Tu dong nhan dien mong vat day co ho giat cap: mong day {0:F0} mm, canh day {1:F0} mm, do sau ho {2:F0} mm.", model.Thickness, model.WingThickness, info.PitStepDepthMm);
			model.DetectionInfo = model.CoreDetectionInfo;
			model.nrin2cslol9();
		}
	}

	public static void NEJimunZT9t(FoundationSlabModel foundationSlabModel_0)
	{
		List<FoundationItemModel> list = foundationSlabModel_0.FoundationList.OrderByDescending((FoundationItemModel x) => Math.Abs(hdjimXXrvZc(x.BoundaryVertices))).ToList();
		HashSet<FoundationItemModel> hashSet = new HashSet<FoundationItemModel>();
		foreach (FoundationItemModel zNPRDBAaQLO in list)
		{
			if (hashSet.Contains(zNPRDBAaQLO) || zNPRDBAaQLO.BoundaryHoles == null || zNPRDBAaQLO.BoundaryHoles.Count == 0)
			{
				continue;
			}
			foreach (FoundationItemModel item in list)
			{
				if (zNPRDBAaQLO == item || hashSet.Contains(item) || Math.Abs((zNPRDBAaQLO.BasePoint.Z - item.BasePoint.Z).swCnd3aqcXu()) > 30.0 || !(Math.Abs((zNPRDBAaQLO.TopPoint.Z - item.TopPoint.Z).swCnd3aqcXu()) >= 50.0))
				{
					continue;
				}
				List<(double, double)> IDARD6N7WtG = wtjim7Lo6vm(item, item.BoundaryVertices);
				if (zNPRDBAaQLO.BoundaryHoles.FirstOrDefault((List<(double X, double Y)> hole) => LF4imOlDDvM(wtjim7Lo6vm(zNPRDBAaQLO, hole), IDARD6N7WtG, 100.0)) == null)
				{
					continue;
				}
				double j6GRDrCJjWE = (item.BasePoint.X - zNPRDBAaQLO.BasePoint.X).swCnd3aqcXu();
				double ppdRDX72IeV = (item.BasePoint.Y - zNPRDBAaQLO.BasePoint.Y).swCnd3aqcXu();
				zNPRDBAaQLO.CompositeInnerFoundation = item;
				zNPRDBAaQLO.CompositeInnerBoundaryVertices = item.BoundaryVertices.Select(((double X, double Y) p) => (p.X + j6GRDrCJjWE, p.Y + ppdRDX72IeV)).ToList();
				zNPRDBAaQLO.CompositeInnerBoundaryHoles = item.BoundaryHoles.Select((List<(double X, double Y)> h) => h.Select(((double X, double Y) p) => (p.X + j6GRDrCJjWE, p.Y + ppdRDX72IeV)).ToList()).ToList();
				List<(double, double)> list2 = zNPRDBAaQLO.CompositeInnerBoundaryHoles.FirstOrDefault();
				zNPRDBAaQLO.CoreBoundaryVertices = ((list2 == null) ? new List<(double, double)>(zNPRDBAaQLO.CompositeInnerBoundaryVertices) : new List<(double, double)>(list2));
				zNPRDBAaQLO.CoreBasePoint = item.BasePoint;
				zNPRDBAaQLO.CoreTopPoint = item.TopPoint;
				zNPRDBAaQLO.CoreDetectionInfo = string.Format(CultureInfo.InvariantCulture, "Tu dong ghep 2 khoi long nhau: mong ngoai {0:F0} mm + mong trong {1:F0} mm, cung day va chenh mat tren {2:F0} mm.", zNPRDBAaQLO.Thickness, item.Thickness, Math.Abs((zNPRDBAaQLO.TopPoint.Z - item.TopPoint.Z).swCnd3aqcXu()));
				zNPRDBAaQLO.DetectionInfo = zNPRDBAaQLO.CoreDetectionInfo;
				zNPRDBAaQLO.nrin2cslol9();
				hashSet.Add(item);
				break;
			}
		}
		foreach (FoundationItemModel item2 in hashSet)
		{
			foundationSlabModel_0.FoundationList.Remove(item2);
		}
	}

	public static void Yxpim1ssu2U(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0?.FoundationElement == null)
		{
			return;
		}
		Element foundationElement = efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement;
		try
		{
			FoundationSolidCandidateResult foundationSolidCandidateResult2 = pg6imf5Byed(foundationElement);
			if (foundationSolidCandidateResult2.Selected == null)
			{
				return;
			}
			if (foundationSolidCandidateResult2.Selected.HasVoidPit || foundationSolidCandidateResult2.Selected.HasSlopedChamfer)
			{
				Apply(efj1Pjn2Mp6NNsuaeNp6_0, foundationSolidCandidateResult2.Selected);
			}
			if (foundationSolidCandidateResult2.Selected.HasVoidPit)
			{
				return;
			}
			FoundationSolidDetectionResult WQJRDI6mRQQ = FoundationSolidDetector.VJNiNvlqLiZ(foundationElement);
			if (WQJRDI6mRQQ.Selected != null)
			{
				double AdeRDyRhBfI = 50.0.UkxndTOb2wG();
				efj1Pjn2Mp6NNsuaeNp6_0.CoreSolidCandidates = (from c in WQJRDI6mRQQ.Candidates
					where c.Index != WQJRDI6mRQQ.Selected.Index && c.Role != FoundationSolidRole.LeanConcrete && c.MaxZ > WQJRDI6mRQQ.Selected.MaxZ + AdeRDyRhBfI
					orderby c.VolumeFt3 descending
					select c).ToList();
				FoundationSolidInfo foundationSolidInfo2 = efj1Pjn2Mp6NNsuaeNp6_0.CoreSolidCandidates.FirstOrDefault();
				if (foundationSolidInfo2 != null)
				{
					FoundationSolidDetector.SoXiNB1R3Ie(efj1Pjn2Mp6NNsuaeNp6_0, foundationSolidInfo2);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static List<(double, double)> wtjim7Lo6vm(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, IEnumerable<(double, double)> ienumerable_0)
	{
		double uMQRDWXKiPm = efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.X.swCnd3aqcXu();
		double vHuRD8yVWl3 = efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Y.swCnd3aqcXu();
		return ienumerable_0.Select(((double X, double Y) p) => (p.X + uMQRDWXKiPm, p.Y + vHuRD8yVWl3)).ToList();
	}

	private static bool LF4imOlDDvM(List<(double, double)> list_0, List<(double, double)> list_1, double double_0)
	{
		if (list_0 == null || list_1 == null || list_0.Count < 3 || list_1.Count < 3)
		{
			return false;
		}
		if (Math.Abs(list_0.Min(((double X, double Y) p) => p.X) - list_1.Min(((double X, double Y) p) => p.X)) > double_0 || !(Math.Abs(list_0.Max(((double X, double Y) p) => p.X) - list_1.Max(((double X, double Y) p) => p.X)) <= double_0) || !(Math.Abs(list_0.Min(((double X, double Y) p) => p.Y) - list_1.Min(((double X, double Y) p) => p.Y)) <= double_0))
		{
			return false;
		}
		return Math.Abs(list_0.Max(((double X, double Y) p) => p.Y) - list_1.Max(((double X, double Y) p) => p.Y)) <= double_0;
	}

	internal static bool kUd274wzP6RIDtTPvLag()
	{
		return rXBCUiwzZa0WhZAWXBSW == null;
	}
}
