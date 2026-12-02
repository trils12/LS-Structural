using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

using Dimension = Autodesk.Revit.DB.Dimension;
using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class McdDimensionCreator : IMcdDimensionCreator
{
	private class NbUB7TPMnOS9Nlxl1RKx
	{
		public double FIEPMs1EErV;

		public double IArPMHd7J9P;

		public object g3NPMUtF4Qa;

		public object tTqPMLkH0G4;

		private static object OuXKEe0UyFEF76ExUcvX;

		internal static bool GchSf50USmNjlYRWG1Yf()
		{
			return OuXKEe0UyFEF76ExUcvX == null;
		}
	}

	private static object UbY9b9ww9M4VnY7tGS1S;

	public void RhThBFILoGD(Document document_0, View view_0, List<FamilyInstance> list_0, List<SupportAnchorPoint> list_1, IMcdRebarAnalyzer iMcdRebarAnalyzer_0, McdDimensionSettings mcdDimensionSettings_0)
	{
		if (list_0 == null || !list_0.Any())
		{
			return;
		}
		Log($"--- CreateDimensions Started for {list_0.Count} Beams ---");
		if (mcdDimensionSettings_0.DimensionType != null)
		{
			if (list_1 == null || !list_1.Any())
			{
				return;
			}
			Log($"Using {list_1.Count} Passed Anchor Points.");
			BoundingBoxXYZ boundingBoxXYZ = BeamSupportDetector.tt6UqJ1sEAZ(list_0, view_0);
			if (boundingBoxXYZ != null)
			{
				double NgcPMxhSH9t = boundingBoxXYZ.Min.X;
				double i0ZPMmDULJf = boundingBoxXYZ.Max.X;
				if (!list_1.Any((SupportAnchorPoint a) => Math.Abs(a.U - NgcPMxhSH9t) < 0.1))
				{
					Reference reference = BeamSupportDetector.pmHUq7OG8tF(list_0.FirstOrDefault(), view_0, NgcPMxhSH9t);
					list_1.Insert(0, new SupportAnchorPoint
					{
						U = NgcPMxhSH9t,
						Reference = reference,
						fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(view_0, new XYZ(NgcPMxhSH9t, 0.0, 0.0)),
						IsSupport = false
					});
				}
				if (!list_1.Any((SupportAnchorPoint a) => Math.Abs(a.U - i0ZPMmDULJf) < 0.1))
				{
					Reference reference2 = BeamSupportDetector.pmHUq7OG8tF(list_0.LastOrDefault(), view_0, i0ZPMmDULJf);
					list_1.Add(new SupportAnchorPoint
					{
						U = i0ZPMmDULJf,
						Reference = reference2,
						fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(view_0, new XYZ(i0ZPMmDULJf, 0.0, 0.0)),
						IsSupport = false
					});
				}
			}
			esPUg99fimN(document_0, view_0, list_0, out var double_, out var double_2);
			Log($"Chain Extents V: Top={double_:F2}, Bottom={double_2:F2}");
			try
			{
				List<Rebar> list = iMcdRebarAnalyzer_0.uQahBzFSEPR();
				Log($"Found {list.Count} Extra Bottom Bars.");
				double num = double_2 - Math.Abs(mcdDimensionSettings_0.DimLevel2Offset);
				List<SupportAnchorPoint> list2 = new List<SupportAnchorPoint>();
				if (mcdDimensionSettings_0.FoundationAnchors == null || !mcdDimensionSettings_0.FoundationAnchors.Any())
				{
					list2 = list_1;
				}
				else
				{
					list2.AddRange(mcdDimensionSettings_0.FoundationAnchors);
					BoundingBoxXYZ boundingBoxXYZ2 = BeamSupportDetector.tt6UqJ1sEAZ(list_0, view_0);
					if (boundingBoxXYZ2 != null)
					{
						double Q8bPM3jtmsU = boundingBoxXYZ2.Min.X;
						double CNSPMZjVuLO = boundingBoxXYZ2.Max.X;
						if (!list2.Any((SupportAnchorPoint ba) => Math.Abs(ba.U - Q8bPM3jtmsU) < 2.0))
						{
							SupportAnchorPoint supportAnchorPoint = list_1.OrderBy((SupportAnchorPoint a) => Math.Abs(a.U - Q8bPM3jtmsU)).FirstOrDefault();
							if (supportAnchorPoint == null || !(Math.Abs(supportAnchorPoint.U - Q8bPM3jtmsU) < 2.0))
							{
								list2.Add(new SupportAnchorPoint
								{
									U = Q8bPM3jtmsU,
									Reference = null,
									fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(view_0, new XYZ(Q8bPM3jtmsU, 0.0, 0.0)),
									IsSupport = false
								});
							}
							else
							{
								list2.Add(supportAnchorPoint);
							}
						}
						if (!list2.Any((SupportAnchorPoint ba) => Math.Abs(ba.U - CNSPMZjVuLO) < 2.0))
						{
							SupportAnchorPoint supportAnchorPoint2 = list_1.OrderBy((SupportAnchorPoint a) => Math.Abs(a.U - CNSPMZjVuLO)).FirstOrDefault();
							if (supportAnchorPoint2 == null || !(Math.Abs(supportAnchorPoint2.U - CNSPMZjVuLO) < 2.0))
							{
								list2.Add(new SupportAnchorPoint
								{
									U = CNSPMZjVuLO,
									Reference = null,
									fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(view_0, new XYZ(CNSPMZjVuLO, 0.0, 0.0)),
									IsSupport = false
								});
							}
							else
							{
								list2.Add(supportAnchorPoint2);
							}
						}
					}
					list2 = list2.OrderBy((SupportAnchorPoint a) => a.U).ToList();
				}
				Log($"Using {((mcdDimensionSettings_0.FoundationAnchors != null && mcdDimensionSettings_0.FoundationAnchors.Any()) ? "FOUNDATION+EXTREMITIES" : "COLUMN")} anchors for bottom dim ({list2.Count} points).");
				i3NUgmJdQAX(document_0, view_0, list2, list_0, list, mcdDimensionSettings_0.DimensionType, num);
				Log("Returned from CreateBottomChainDimensions.");
				double num2 = 0.0;
				if (mcdDimensionSettings_0.DimensionType != null)
				{
					Parameter parameter = mcdDimensionSettings_0.DimensionType.LookupParameter("Dimension Line Snap Distance");
					if (parameter != null && parameter.HasValue)
					{
						num2 = parameter.AsDouble();
						Log($"Got SnapDistance by Name: {num2}");
					}
					if (num2 < 1E-05)
					{
						parameter = mcdDimensionSettings_0.DimensionType.get_Parameter(BuiltInParameter.VIEWPORT_ATTR_LABEL_TAG);
						if (parameter != null && parameter.HasValue)
						{
							num2 = parameter.AsDouble();
							Log($"Got SnapDistance by ID: {num2}");
						}
					}
				}
				if (num2 < 1E-05)
				{
					num2 = 25.0 / 762.0;
					Log("Using Fallback SnapDistance: 10mm");
				}
				double num3 = num2 * (double)view_0.Scale;
				Log($"Bottom Total Dim Offset: SnapDist={num2 * 304.8:F1}mm, Scale={view_0.Scale} => Offset={num3 * 304.8:F0}mm");
				double double_3 = num - num3;
				LqKUgR2piFt(document_0, view_0, list2, list_0, list, mcdDimensionSettings_0.DimensionType, double_3);
				Log("Returned from CreateBottomTotalDimension.");
			}
			catch (Exception ex)
			{
				Log("Error in CreateBottomChainDimensions/Total: " + ex.Message);
			}
			try
			{
				List<Rebar> list3 = iMcdRebarAnalyzer_0.YB8hGnRZGGE();
				Log($"Found {list3.Count} Stirrups from RebarProcessor.");
				if (list_0.Any())
				{
					HashSet<ElementId> hashSet = new HashSet<ElementId>(list_0.Select((FamilyInstance b) => b.Id));
					List<Rebar> list4 = new FilteredElementCollector(document_0).OfClass(typeof(Rebar)).WhereElementIsNotElementType().Cast<Rebar>()
						.ToList();
					Log($"Scanning {list4.Count} rebars for stirrups hosted by {list_0.Count} beams...");
					int num4 = 0;
					foreach (Rebar TKoPMRnrMYI in list4)
					{
						if (list3.Any((Rebar s) => s.Id == TKoPMRnrMYI.Id))
						{
							continue;
						}
						ElementId hostId = TKoPMRnrMYI.GetHostId();
						if (!hashSet.Contains(hostId) || !(document_0.GetElement(TKoPMRnrMYI.GetShapeId()) is RebarShape { RebarStyle: RebarStyle.StirrupTie }))
						{
							continue;
						}
						Parameter parameter2 = TKoPMRnrMYI.LookupParameter("@HT_RebarTag");
						if (parameter2 != null && parameter2.StorageType == StorageType.String)
						{
							string text = parameter2.AsString();
							if (!string.IsNullOrEmpty(text) && (text.Contains("ThepGia_Dai") || text.Contains("DaiCauTao")))
							{
								Log($"  Skipped stirrup {TKoPMRnrMYI.Id} (Tag='{text}') - Excluded by Strict Filter.");
								continue;
							}
						}
						BoundingBoxXYZ boundingBoxXYZ3 = ((Element)TKoPMRnrMYI).get_BoundingBox(view_0);
						double value = ((boundingBoxXYZ3 == null) ? 0.0 : ((boundingBoxXYZ3.Min.X + boundingBoxXYZ3.Max.X) / 2.0));
						list3.Add(TKoPMRnrMYI);
						num4++;
						Log($"  Added stirrup {TKoPMRnrMYI.Id} (Host={hostId}) at U={value:F2}");
					}
					if (num4 <= 0)
					{
						Log("No additional stirrups found for selected beams.");
					}
					else
					{
						Log($"Added {num4} additional Stirrups by HostId (Total: {list3.Count}).");
					}
				}
				double double_4 = double_ + Math.Abs(mcdDimensionSettings_0.DimLevel1Offset);
				cEhUgjEDaEU(document_0, view_0, list_1, list_0, list3, mcdDimensionSettings_0.DimensionType, double_4, mcdDimensionSettings_0.SkipMidZoneStirrups);
				Log("Returned from CreateTopChainDimensions.");
			}
			catch (Exception ex2)
			{
				Log("Error in CreateTopChainDimensions: " + ex2.Message);
			}
			try
			{
				zmfUgM06AcV(document_0, view_0, list_0, list_1, mcdDimensionSettings_0.DimensionType as DimensionType, mcdDimensionSettings_0.BeamHeightDimOffset);
				Log("Created Beam Height Dimension.");
				return;
			}
			catch (Exception ex3)
			{
				Log("Error in CreateBeamHeightDimension: " + ex3.Message);
				return;
			}
		}
		Log("DimensionType is NULL. Aborting.");
	}

	private void zmfUgM06AcV(Document document_0, View view_0, List<FamilyInstance> list_0, List<SupportAnchorPoint> list_1, DimensionType dimensionType_0, double double_0)
	{
		if (list_0 == null || !list_0.Any())
		{
			return;
		}
		FamilyInstance familyInstance = list_0.OrderBy((FamilyInstance b) => ((Element)b).get_BoundingBox(view_0)?.Min.X ?? double.MaxValue).FirstOrDefault();
		if (familyInstance == null)
		{
			return;
		}
		Reference reference = null;
		Reference reference2 = null;
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = ((Element)familyInstance).get_Geometry(options);
		if (!(geometryElement == null))
		{
			List<PlanarFace> list = new List<PlanarFace>();
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid { Volume: >0.0 } solid))
				{
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.Z) > 0.5)
					{
						list.Add(planarFace);
					}
				}
			}
			if (list.Any())
			{
				List<PlanarFace> list2 = list.OrderBy((PlanarFace f) => f.Origin.Z).ToList();
				if (list2.Count >= 2)
				{
					reference2 = list2.First().Reference;
					reference = list2.Last().Reference;
					Log($"Found Top/Bot faces by Z-Sorting. MinZ={list2.First().Origin.Z:F2}, MaxZ={list2.Last().Origin.Z:F2}");
				}
			}
			if (reference != null && reference2 != null)
			{
				BoundingBoxXYZ boundingBoxXYZ = BeamSupportDetector.tt6UqJ1sEAZ(list_0, view_0);
				double num = boundingBoxXYZ?.Min.X ?? ((Element)familyInstance).get_BoundingBox(view_0).Min.X;
				if (list_1 != null && list_1.Any())
				{
					num = Math.Min(num, list_1.Min((SupportAnchorPoint a) => a.U) - 125.0 / 762.0);
				}
				double y = boundingBoxXYZ?.Max.Y ?? 10.0;
				double y2 = boundingBoxXYZ?.Min.Y ?? 0.0;
				double num2 = num - double_0;
				Log($"BeamHeightDim: ChainMinU={num:F2}, Offset={double_0:F2}, DimX={num2:F2}");
				XYZ endpoint = BeamSupportDetector.E12Uq0tT4pA(view_0, new XYZ(num2, y2, 0.0));
				XYZ endpoint2 = BeamSupportDetector.E12Uq0tT4pA(view_0, new XYZ(num2, y, 0.0));
				Line line = Line.CreateBound(endpoint, endpoint2);
				ReferenceArray referenceArray = new ReferenceArray();
				referenceArray.Append(reference);
				referenceArray.Append(reference2);
				try
				{
					object obj;
					if (dimensionType_0 != null)
					{
						obj = dimensionType_0.Name;
						if (obj != null)
						{
							goto IL_039e;
						}
					}
					else
					{
						obj = null;
					}
					obj = "NULL";
					goto IL_039e;
					IL_0469:
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
					object obj2;
					defaultInterpolatedStringHandler.AppendFormatted((string?)obj2);
					Log(defaultInterpolatedStringHandler.ToStringAndClear());
					return;
					IL_039e:
					Log("CreateBeamHeightDimension: dimType=" + (string?)obj);
					Dimension dimension = document_0.Create.NewDimension(view_0, line, referenceArray, dimensionType_0);
					if (dimension != null && dimensionType_0 != null)
					{
						dimension.DimensionType = dimensionType_0;
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 2);
					defaultInterpolatedStringHandler.AppendLiteral("CreateBeamHeightDimension: Success. Created DimId=");
					defaultInterpolatedStringHandler.AppendFormatted(dimension?.Id?.Value);
					defaultInterpolatedStringHandler.AppendLiteral(", FinalType=");
					if (dimension != null)
					{
						DimensionType dimensionType = dimension.DimensionType;
						if (dimensionType != null)
						{
							obj2 = dimensionType.Name;
							if (obj2 != null)
							{
								goto IL_0469;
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
					obj2 = "NULL";
					goto IL_0469;
				}
				catch (Exception ex)
				{
					Log("CreateBeamHeightDimension Error: " + ex.Message);
					return;
				}
			}
			Log($"CreateBeamHeightDimension: Could not find Top/Bottom faces. TopFound={reference != null}, BotFound={reference2 != null}");
		}
		else
		{
			Log("CreateBeamHeightDimension: Geometry is null.");
		}
	}

	private void esPUg99fimN(Document document_0, View view_0, List<FamilyInstance> list_0, out double double_0, out double double_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = BeamSupportDetector.tt6UqJ1sEAZ(list_0, view_0);
		if (boundingBoxXYZ == null)
		{
			double_1 = -1.0;
			double_0 = 1.0;
		}
		else
		{
			double_1 = boundingBoxXYZ.Min.Y;
			double_0 = boundingBoxXYZ.Max.Y;
		}
	}

	private void f3MUgxZpN2Q(Document document_0, View view_0, List<SupportAnchorPoint> list_0, IMcdRebarAnalyzer iMcdRebarAnalyzer_0, Element element_0, double double_0)
	{
		if (list_0.Count < 2)
		{
			return;
		}
		List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list = new List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R>();
		int value = Enumerable.Count(list_0, (SupportAnchorPoint a) => a.Reference != null);
		int value2 = Enumerable.Count(list_0, (SupportAnchorPoint a) => a.Reference == null);
		Log($"CreateGridDimensions: Anchors Total={list_0.Count}, WithRef={value}, WithoutRef={value2}");
		foreach (SupportAnchorPoint item in list_0)
		{
			if (item.Reference == null)
			{
				Log($"  Skipped Anchor at U={item.U:F2} - No Reference");
			}
			else
			{
				list.Add(new BeamSupportDetector.ep7I4DPllvFfIJZcn69R
				{
					rwwPlMLnT6p = item.Reference,
					U = item.U
				});
				Log($"  Added Anchor Reference at U={item.U:F2}");
			}
		}
		double double_1 = list_0.Min((SupportAnchorPoint a) => a.U);
		double double_2 = list_0.Max((SupportAnchorPoint a) => a.U);
		List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list2 = BeamSupportDetector.wGcUq2VTdxD(document_0, view_0, double_1, double_2);
		Log($"CreateGridDimensions: Found {list2.Count} Grid References");
		foreach (BeamSupportDetector.ep7I4DPllvFfIJZcn69R item2 in list2)
		{
			list.Add(item2);
			Log($"  Added Grid Reference at U={item2.U:F2}");
		}
		List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list3 = (from r in list
			group r by Math.Round(r.U, 2) into g
			select g.First() into r
			orderby r.U
			select r).ToList();
		Log($"CreateGridDimensions: Unique References Count={list3.Count}");
		if (list3.Count >= 2)
		{
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (BeamSupportDetector.ep7I4DPllvFfIJZcn69R item3 in list3)
			{
				referenceArray.Append(item3.rwwPlMLnT6p);
			}
			XYZ xYZ = pOMUgPAd55N(view_0, new XYZ(list3.First().U, double_0, 0.0));
			XYZ xYZ2 = pOMUgPAd55N(view_0, new XYZ(list3.Last().U, double_0, 0.0));
			Log($"CreateGridDimensions: offsetV={double_0:F2}ft, U1={list3.First().U:F2}, U2={list3.Last().U:F2}");
			Log($"CreateGridDimensions: LinePt1=({xYZ.X:F2},{xYZ.Y:F2},{xYZ.Z:F2}), LinePt2=({xYZ2.X:F2},{xYZ2.Y:F2},{xYZ2.Z:F2})");
			if (xYZ.DistanceTo(xYZ2) >= 0.01)
			{
				Line line = Line.CreateBound(xYZ, xYZ2);
				try
				{
					Dimension dimension = document_0.Create.NewDimension(view_0, line, referenceArray);
					dimension.DimensionType = element_0 as DimensionType;
					Log($"SUCCESS: Created Grid Dimension with {referenceArray.Size} references, DimId={dimension.Id.Value}");
					return;
				}
				catch (Exception ex)
				{
					Log("Error creating Grid Dim: " + ex.Message);
					return;
				}
			}
			Log($"CreateGridDimensions Aborted: Distance too small ({xYZ.DistanceTo(xYZ2)})");
		}
		else
		{
			Log($"CreateGridDimensions Aborted: uniqueRefs.Count={list3.Count}");
		}
	}

	private void i3NUgmJdQAX(Document document_0, View view_0, List<SupportAnchorPoint> list_0, List<FamilyInstance> list_1, List<Rebar> list_2, Element element_0, double double_0)
	{
		List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list = new List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R>();
		double Bv5PMQQVe67;
		double PqPPM61skTb;
		object obj;
		if (list_1 != null && list_1.Any())
		{
			BoundingBoxXYZ boundingBoxXYZ = BeamSupportDetector.tt6UqJ1sEAZ(list_1, view_0);
			if (boundingBoxXYZ != null)
			{
				Bv5PMQQVe67 = boundingBoxXYZ.Min.X;
				PqPPM61skTb = boundingBoxXYZ.Max.X;
				SupportAnchorPoint? supportAnchorPoint = list_0.FirstOrDefault((SupportAnchorPoint a) => Math.Abs(a.U - Bv5PMQQVe67) < 0.3);
				if (supportAnchorPoint != null)
				{
					obj = supportAnchorPoint.Reference;
					if (obj != null)
					{
						goto IL_0311;
					}
				}
				else
				{
					obj = null;
				}
				obj = BeamSupportDetector.pmHUq7OG8tF(list_1.FirstOrDefault(), view_0, Bv5PMQQVe67);
				goto IL_0311;
			}
		}
		goto IL_0013;
		IL_0351:
		object obj2;
		Reference rwwPlMLnT6p = (Reference)obj2;
		list.Add(new BeamSupportDetector.ep7I4DPllvFfIJZcn69R
		{
			rwwPlMLnT6p = rwwPlMLnT6p,
			U = PqPPM61skTb
		});
		goto IL_0013;
		IL_0013:
		foreach (SupportAnchorPoint item in list_0)
		{
			list.Add(new BeamSupportDetector.ep7I4DPllvFfIJZcn69R
			{
				rwwPlMLnT6p = item.Reference,
				U = item.U
			});
		}
		double wfHPMvTZAuc = ((!list_0.Any()) ? double.MinValue : list_0.Min((SupportAnchorPoint a) => a.U));
		double FXuPMBrUXxe = ((!list_0.Any()) ? double.MaxValue : list_0.Max((SupportAnchorPoint a) => a.U));
		foreach (Rebar item2 in list_2)
		{
			if (item2 == null)
			{
				continue;
			}
			List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list2 = BeamSupportDetector.iaCUqbaX6Bd(view_0, item2);
			if (list2 != null)
			{
				List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list3 = list2.Where((BeamSupportDetector.ep7I4DPllvFfIJZcn69R r) => !(r.U < wfHPMvTZAuc - 0.1) && r.U <= FXuPMBrUXxe + 0.1 && Math.Abs(r.U - wfHPMvTZAuc) > 1.5 && Math.Abs(r.U - FXuPMBrUXxe) > 1.5).ToList();
				Log($"  [Step3] Bar {item2.Id}: {list2.Count} refs -> {list3.Count} after support-zone filter");
				list.AddRange(list3);
			}
		}
		List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list4 = BeamSupportDetector.mHNUqrlwW1g(document_0, view_0, list_1, list_0, Log);
		if (list4 != null && list4.Any())
		{
			Log($"Found {list4.Count} Additional Bottom Bar Refs from Beams.");
			list.AddRange(list4);
		}
		if (list_1 != null && list_1.Any())
		{
			BoundingBoxXYZ boundingBoxXYZ2 = BeamSupportDetector.tt6UqJ1sEAZ(list_1, view_0);
			double num = boundingBoxXYZ2?.Min.X ?? double.MaxValue;
			double num2 = boundingBoxXYZ2?.Max.X ?? double.MinValue;
			foreach (BeamSupportDetector.ep7I4DPllvFfIJZcn69R item3 in list)
			{
				if (!(item3.U >= num))
				{
					num = item3.U;
				}
				if (item3.U > num2)
				{
					num2 = item3.U;
				}
			}
			if (num < double.MaxValue && num2 > double.MinValue)
			{
				Log($"[DEBUG] GetGridRefs (Bottom Dynamic Extents): uMin={num:F2}, uMax={num2:F2}");
				List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list5 = BeamSupportDetector.wGcUq2VTdxD(document_0, view_0, num - 1.0, num2 + 1.0);
				Log($"[DEBUG] Got {list5?.Count ?? 0} grid refs");
				if (list5 != null && list5.Any())
				{
					using List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R>.Enumerator enumerator3 = list5.GetEnumerator();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
					object obj3;
					for (; enumerator3.MoveNext(); defaultInterpolatedStringHandler.AppendFormatted((string?)obj3), Log(defaultInterpolatedStringHandler.ToStringAndClear()))
					{
						BeamSupportDetector.ep7I4DPllvFfIJZcn69R current4 = enumerator3.Current;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
						defaultInterpolatedStringHandler.AppendLiteral("  Grid: U=");
						defaultInterpolatedStringHandler.AppendFormatted(current4.U, "F2");
						defaultInterpolatedStringHandler.AppendLiteral(", Ref=");
						Reference rwwPlMLnT6p2 = current4.rwwPlMLnT6p;
						if (rwwPlMLnT6p2 != null)
						{
							ElementId elementId = rwwPlMLnT6p2.ElementId;
							if ((object)elementId != null)
							{
								obj3 = elementId.Value.ToString();
								if (obj3 != null)
								{
									continue;
								}
							}
							else
							{
								obj3 = null;
							}
						}
						else
						{
							obj3 = null;
						}
						obj3 = "NULL";
					}
				}
				list.AddRange(list5);
			}
		}
		Log($"[DEDUP] Before dedup: {list.Count} refs");
		List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list6 = (from r in list
			group r by Math.Round(r.U, 3) into g
			select g.First() into r
			orderby r.U
			select r).ToList();
		Log($"[DEDUP] After dedup: {list6.Count} refs");
		if (list6.Count >= 2)
		{
			double wwLPMX8H356 = list6.Min((BeamSupportDetector.ep7I4DPllvFfIJZcn69R r) => r.U);
			double iX8PM0ppRcs = list6.Max((BeamSupportDetector.ep7I4DPllvFfIJZcn69R r) => r.U);
			double YCcPM2CA3dg = 0.5;
			list6 = list6.Where((BeamSupportDetector.ep7I4DPllvFfIJZcn69R r) =>
			{
				if (!(Math.Abs(r.U - wwLPMX8H356) >= 0.001) || Math.Abs(r.U - iX8PM0ppRcs) < 0.001)
				{
					return true;
				}
				return !(r.U <= wwLPMX8H356 + YCcPM2CA3dg) && r.U < iX8PM0ppRcs - YCcPM2CA3dg;
			}).ToList();
		}
		if (list6.Count >= 2)
		{
			j2TUgJCso8V(document_0, view_0, list6, double_0, element_0);
			return;
		}
		Log($"CreateBottomChainDimensions Skipped: Not enough references ({list6.Count})");
		return;
		IL_0311:
		Reference rwwPlMLnT6p3 = (Reference)obj;
		list.Add(new BeamSupportDetector.ep7I4DPllvFfIJZcn69R
		{
			rwwPlMLnT6p = rwwPlMLnT6p3,
			U = Bv5PMQQVe67
		});
		SupportAnchorPoint? supportAnchorPoint2 = list_0.LastOrDefault((SupportAnchorPoint a) => Math.Abs(a.U - PqPPM61skTb) < 0.3);
		if (supportAnchorPoint2 != null)
		{
			obj2 = supportAnchorPoint2.Reference;
			if (obj2 != null)
			{
				goto IL_0351;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = BeamSupportDetector.pmHUq7OG8tF(list_1.LastOrDefault(), view_0, PqPPM61skTb);
		goto IL_0351;
	}

	private void cEhUgjEDaEU(Document document_0, View view_0, List<SupportAnchorPoint> list_0, List<FamilyInstance> list_1, List<Rebar> list_2, Element element_0, double double_0, bool bool_0)
	{
		List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list = new List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R>();
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		List<SupportAnchorPoint> list2 = new List<SupportAnchorPoint>();
		if (list_0 != null && list_0.Any())
		{
			list2.Add(list_0.First());
			list2.AddRange(list_0.Where((SupportAnchorPoint a) => a.IsSupport));
			list2.Add(list_0.Last());
			list2 = (from a in list2
				orderby a.U
				group a by Math.Round(a.U, 3) into g
				select g.First()).ToList();
		}
		if (bool_0)
		{
			int num = 0;
			foreach (Rebar item in list_2)
			{
				if (item == null)
				{
					continue;
				}
				Parameter parameter = item.LookupParameter("@HT_RebarTag");
				if (parameter == null || !parameter.HasValue)
				{
					continue;
				}
				string text = parameter.AsString();
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				if (!text.Contains("DaiChinh_Nhip"))
				{
					if (text.Contains("DaiChinh_Goi"))
					{
						num++;
					}
					continue;
				}
				hashSet.Add(item.Id);
				num++;
				Log($"  Tag-Filter: Skipping Stirrup {item.Id} (Tag='{text}')");
			}
			if (num <= 0)
			{
				if (list2.Count >= 2)
				{
					Log("--- DEBUG STIRRUPS (Geometric Fallback) ---");
					List<(double, double, double)> list3 = new List<(double, double, double)>();
					for (int num2 = 0; num2 < list2.Count - 1; num2++)
					{
						double u = list2[num2].U;
						double u2 = list2[num2 + 1].U;
						double num3 = u2 - u;
						if (num3 >= 2.5)
						{
							list3.Add((u, u2, (u + u2) / 2.0));
							Log($"Added Span {list3.Count - 1}: U={u:F2} to {u2:F2} (Center={(u + u2) / 2.0:F2})");
						}
						else
						{
							Log($"Skipping Major Span {num2} (Short/Column): U={u:F2} to {u2:F2} (L={num3:F2})");
						}
					}
					Dictionary<int, List<Rebar>> dictionary = new Dictionary<int, List<Rebar>>();
					for (int num4 = 0; num4 < list3.Count; num4++)
					{
						dictionary[num4] = new List<Rebar>();
					}
					foreach (Rebar item2 in list_2)
					{
						if (item2 == null)
						{
							continue;
						}
						try
						{
							double num5 = PoGUg3RcMgq(view_0, item2);
							int num6 = -1;
							double num7 = double.MaxValue;
							double num8 = 1.5;
							for (int num9 = 0; num9 < list3.Count; num9++)
							{
								(double, double, double) tuple = list3[num9];
								if (!(num5 < tuple.Item1 - num8) && num5 <= tuple.Item2 + num8)
								{
									double num10 = Math.Abs(num5 - tuple.Item3);
									if (num10 < num7)
									{
										num7 = num10;
										num6 = num9;
									}
								}
							}
							if (num6 >= 0)
							{
								dictionary[num6].Add(item2);
							}
						}
						catch
						{
						}
					}
					foreach (KeyValuePair<int, List<Rebar>> item3 in dictionary)
					{
						_ = item3.Key;
						List<Rebar> list4 = item3.Value.OrderBy((Rebar s) => PoGUg3RcMgq(view_0, s)).ToList();
						if (list4.Count >= 3)
						{
							for (int num11 = 1; num11 < list4.Count - 1; num11++)
							{
								hashSet.Add(list4[num11].Id);
								Log($"  -> Geometric-Filter: Skipping Mid-Zone Stirrup {list4[num11].Id}");
							}
						}
					}
				}
			}
			else
			{
				Log($"[CreateTopChainDimensions] Mid-Zone Filer: Found {num} tagged stirrups. Used Tag Strategy. Skipped {hashSet.Count}.");
			}
		}
		foreach (SupportAnchorPoint item4 in list_0)
		{
			list.Add(new BeamSupportDetector.ep7I4DPllvFfIJZcn69R
			{
				rwwPlMLnT6p = item4.Reference,
				U = item4.U
			});
		}
		foreach (Rebar item5 in list_2)
		{
			if (item5 == null || hashSet.Contains(item5.Id))
			{
				continue;
			}
			Parameter parameter2 = item5.LookupParameter("@HT_RebarTag");
			if (parameter2 != null && parameter2.HasValue)
			{
				string text2 = parameter2.AsString();
				if (!string.IsNullOrEmpty(text2) && (text2.Contains("DaiTreo") || text2.Contains("Dai_Treo") || text2.Contains("Hanger") || text2.Contains("DaiGiaCuong") || text2.Contains("DaiPhu")))
				{
					Log($"  Skip Hanger Stirrup set {item5.Id} (Tag='{text2}')");
					continue;
				}
			}
			try
			{
				double maxSpacing = item5.MaxSpacing;
				if (!(maxSpacing <= 0.0001) && maxSpacing <= 0.24606299212598423)
				{
					Log($"  Skip Hanger/Dense Stirrup set {item5.Id} (Spacing={maxSpacing * 304.8:F0}mm <= 75mm)");
					continue;
				}
			}
			catch
			{
			}
			if (item5.LayoutRule != RebarLayoutRule.NumberWithSpacing || item5.Quantity > 4)
			{
				List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list5 = BeamSupportDetector.Y1iUqQM8SdH(view_0, item5);
				if (list5 != null && list5.Any())
				{
					double PGBPM8LLhtD = ((list_0 != null && list_0.Any()) ? (list_0.Min((SupportAnchorPoint a) => a.U) - 0.15) : double.MinValue);
					double rp4PM5xqNDx = ((list_0 != null && list_0.Any()) ? (list_0.Max((SupportAnchorPoint a) => a.U) + 0.15) : double.MaxValue);
					List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list6 = (from r in list5
						where !(r.U < PGBPM8LLhtD) && r.U <= rp4PM5xqNDx
						orderby r.U
						select r).ToList();
					if (list6.Count >= 1)
					{
						list.Add(list6.First());
					}
					if (list6.Count >= 2)
					{
						list.Add(list6.Last());
					}
				}
			}
			else
			{
				Log($"  Skip extra stirrup set {item5.Id} (NumberWithSpacing, Qty={item5.Quantity})");
			}
		}
		List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list7 = (from r in list
			group r by Math.Round(r.U, 3) into g
			select g.First() into r
			orderby r.U
			select r).ToList();
		if (list7.Count >= 2)
		{
			double JbvPM1CZwNE = list7.Min((BeamSupportDetector.ep7I4DPllvFfIJZcn69R r) => r.U);
			double is2PM76O7x1 = list7.Max((BeamSupportDetector.ep7I4DPllvFfIJZcn69R r) => r.U);
			double BhgPMOH4nmW = 0.5;
			list7 = list7.Where((BeamSupportDetector.ep7I4DPllvFfIJZcn69R r) =>
			{
				if (!(Math.Abs(r.U - JbvPM1CZwNE) >= 0.001) || Math.Abs(r.U - is2PM76O7x1) < 0.001)
				{
					return true;
				}
				return r.U > JbvPM1CZwNE + BhgPMOH4nmW && r.U < is2PM76O7x1 - BhgPMOH4nmW;
			}).ToList();
		}
		if (list7.Count >= 2)
		{
			j2TUgJCso8V(document_0, view_0, list7, double_0, element_0);
			return;
		}
		Log($"CreateTopChainDimensions Skipped: Not enough references ({list7.Count})");
	}

	private void TDnUgNUGlku(Document document_0, View view_0, Reference reference_0, Reference reference_1, double double_0, double double_1, double double_2, Element element_0)
	{
		if (reference_0 == null || reference_1 == null)
		{
			Log($"CreateLinearDim Skipped: null reference. Ref1={reference_0 != null}, Ref2={reference_1 != null}");
			return;
		}
		XYZ xYZ = pOMUgPAd55N(view_0, new XYZ(double_0, double_2, 0.0));
		XYZ xYZ2 = pOMUgPAd55N(view_0, new XYZ(double_1, double_2, 0.0));
		if (!(xYZ.DistanceTo(xYZ2) >= 0.01))
		{
			Log($"CreateLinearDim Skipped: Distance too small ({xYZ.DistanceTo(xYZ2)})");
			return;
		}
		Line line = Line.CreateBound(xYZ, xYZ2);
		ReferenceArray referenceArray = new ReferenceArray();
		referenceArray.Append(reference_0);
		referenceArray.Append(reference_1);
		try
		{
			document_0.Create.NewDimension(view_0, line, referenceArray).DimensionType = element_0 as DimensionType;
			Log("CreateLinearDim Success");
		}
		catch (Exception ex)
		{
			Log("Error creating Linear Dim: " + ex.Message);
		}
	}

	private SupportAnchorPoint HxtUgcUY6LP(List<SupportAnchorPoint> list_0, double double_0)
	{
		if (list_0.Any())
		{
			return list_0.OrderBy((SupportAnchorPoint a) => Math.Abs(a.U - double_0)).First();
		}
		return null;
	}

	private bool v86UgTluJml(View view_0, Rebar rebar_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
		if (boundingBoxXYZ == null)
		{
			return false;
		}
		double_0 = boundingBoxXYZ.Min.X;
		double_1 = boundingBoxXYZ.Max.X;
		return true;
	}

	private double PoGUg3RcMgq(View view_0, Rebar rebar_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
		if (boundingBoxXYZ == null)
		{
			return 0.0;
		}
		return (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0;
	}

	private double iaPUgZHklQJ(View view_0, XYZ xyz_0)
	{
		return (xyz_0 - view_0.Origin).DotProduct(view_0.RightDirection);
	}

	private XYZ pOMUgPAd55N(View view_0, XYZ xyz_0)
	{
		return view_0.Origin + xyz_0.X * view_0.RightDirection + xyz_0.Y * view_0.UpDirection + xyz_0.Z * view_0.ViewDirection;
	}

	private void LqKUgR2piFt(Document document_0, View view_0, List<SupportAnchorPoint> list_0, List<FamilyInstance> list_1, List<Rebar> list_2, Element element_0, double double_0)
	{
		if ((list_0 == null || list_0.Count == 0) && (list_1 == null || !list_1.Any()))
		{
			return;
		}
		double knWPMeP5Df9 = double.MaxValue;
		double UJGPMlafyXI = double.MinValue;
		if (list_1 != null && list_1.Any())
		{
			BoundingBoxXYZ boundingBoxXYZ = BeamSupportDetector.tt6UqJ1sEAZ(list_1, view_0);
			if (boundingBoxXYZ != null)
			{
				knWPMeP5Df9 = boundingBoxXYZ.Min.X;
				UJGPMlafyXI = boundingBoxXYZ.Max.X;
			}
		}
		if (list_0 != null)
		{
			foreach (SupportAnchorPoint item in list_0)
			{
				if (!(item.U >= knWPMeP5Df9))
				{
					knWPMeP5Df9 = item.U;
				}
				if (item.U > UJGPMlafyXI)
				{
					UJGPMlafyXI = item.U;
				}
			}
		}
		if (knWPMeP5Df9 == double.MaxValue || UJGPMlafyXI == double.MinValue)
		{
			return;
		}
		List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list = new List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R>();
		List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list2 = BeamSupportDetector.wGcUq2VTdxD(document_0, view_0, knWPMeP5Df9 - 1.0, UJGPMlafyXI + 1.0);
		if (list2 != null && list2.Any())
		{
			list.AddRange(list2);
		}
		object obj;
		object obj2;
		if (list_0 != null)
		{
			obj = list_0.FirstOrDefault((SupportAnchorPoint a) => Math.Abs(a.U - knWPMeP5Df9) < 0.3);
			if (obj != null)
			{
				obj2 = ((SupportAnchorPoint)obj).Reference;
				if (obj2 != null)
				{
					goto IL_0179;
				}
				goto IL_0250;
			}
		}
		else
		{
			obj = null;
		}
		obj2 = null;
		goto IL_0250;
		IL_0275:
		object obj3 = BeamSupportDetector.pmHUq7OG8tF(list_1.LastOrDefault(), view_0, UJGPMlafyXI);
		goto IL_01c1;
		IL_0179:
		Reference rwwPlMLnT6p = (Reference)obj2;
		list.Add(new BeamSupportDetector.ep7I4DPllvFfIJZcn69R
		{
			rwwPlMLnT6p = rwwPlMLnT6p,
			U = knWPMeP5Df9
		});
		object obj4;
		if (list_0 != null)
		{
			obj4 = list_0.LastOrDefault((SupportAnchorPoint a) => Math.Abs(a.U - UJGPMlafyXI) < 0.3);
			if (obj4 != null)
			{
				obj3 = ((SupportAnchorPoint)obj4).Reference;
				if (obj3 != null)
				{
					goto IL_01c1;
				}
				goto IL_0275;
			}
		}
		else
		{
			obj4 = null;
		}
		obj3 = null;
		goto IL_0275;
		IL_01c1:
		Reference rwwPlMLnT6p2 = (Reference)obj3;
		list.Add(new BeamSupportDetector.ep7I4DPllvFfIJZcn69R
		{
			rwwPlMLnT6p = rwwPlMLnT6p2,
			U = UJGPMlafyXI
		});
		List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list3 = (from r in list
			group r by Math.Round(r.U, 3) into g
			select g.First() into r
			orderby r.U
			select r).ToList();
		if (list3.Count >= 2)
		{
			j2TUgJCso8V(document_0, view_0, list3, double_0, element_0);
		}
		return;
		IL_0250:
		obj2 = BeamSupportDetector.pmHUq7OG8tF(list_1.FirstOrDefault(), view_0, knWPMeP5Df9);
		goto IL_0179;
	}

	private void j2TUgJCso8V(Document document_0, View view_0, List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list_0, double double_0, Element element_0)
	{
		if (list_0 == null || list_0.Count < 2)
		{
			return;
		}
		foreach (BeamSupportDetector.ep7I4DPllvFfIJZcn69R item in list_0)
		{
			if (item.rwwPlMLnT6p == null)
			{
				double double_1 = ((Math.Abs(item.V) <= 0.0001) ? double_0 : item.V);
				item.rwwPlMLnT6p = WQWUgDZqQl2(document_0, view_0, item.U, double_1);
			}
		}
		List<BeamSupportDetector.ep7I4DPllvFfIJZcn69R> list = list_0.Where((BeamSupportDetector.ep7I4DPllvFfIJZcn69R r) => r.rwwPlMLnT6p != null).ToList();
		if (list.Count < 2)
		{
			return;
		}
		XYZ xYZ = pOMUgPAd55N(view_0, new XYZ(list.First().U, double_0, 0.0));
		XYZ xYZ2 = pOMUgPAd55N(view_0, new XYZ(list.Last().U, double_0, 0.0));
		if (!(xYZ.DistanceTo(xYZ2) >= 0.01))
		{
			return;
		}
		Line line = Line.CreateBound(xYZ, xYZ2);
		try
		{
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (BeamSupportDetector.ep7I4DPllvFfIJZcn69R item2 in list)
			{
				referenceArray.Append(item2.rwwPlMLnT6p);
			}
			Dimension dimension = document_0.Create.NewDimension(view_0, line, referenceArray);
			if (dimension != null)
			{
				if (element_0 != null)
				{
					dimension.DimensionType = element_0 as DimensionType;
				}
				Log($"CreateDimensionChainSafe: Continuous Dim Chain SUCCESS with {referenceArray.Size} refs.");
				return;
			}
		}
		catch (Exception ex)
		{
			Log("CreateDimensionChainSafe: Continuous Model Dim failed (" + ex.Message + "). Converting model refs to Invisible Lines for Continuous Chain...");
		}
		try
		{
			ReferenceArray referenceArray2 = new ReferenceArray();
			foreach (BeamSupportDetector.ep7I4DPllvFfIJZcn69R item3 in list)
			{
				double double_2 = ((Math.Abs(item3.V) <= 0.0001) ? double_0 : item3.V);
				Reference reference = WQWUgDZqQl2(document_0, view_0, item3.U, double_2);
				if (reference == null)
				{
					if (item3.rwwPlMLnT6p != null)
					{
						referenceArray2.Append(item3.rwwPlMLnT6p);
					}
				}
				else
				{
					referenceArray2.Append(reference);
				}
			}
			if (referenceArray2.Size >= 2)
			{
				Dimension dimension2 = document_0.Create.NewDimension(view_0, line, referenceArray2);
				if (dimension2 != null && element_0 != null)
				{
					dimension2.DimensionType = element_0 as DimensionType;
				}
				Log($"CreateDimensionChainSafe: Continuous Fallback Dim Chain SUCCESS with {referenceArray2.Size} refs.");
			}
		}
		catch (Exception ex2)
		{
			Log("CreateDimensionChainSafe Fallback failed: " + ex2.Message);
		}
	}

	private Reference WQWUgDZqQl2(Document document_0, View view_0, double double_0, double double_1)
	{
		try
		{
			double num = 0.02;
			XYZ endpoint = pOMUgPAd55N(view_0, new XYZ(double_0, double_1 - num, 0.0));
			XYZ endpoint2 = pOMUgPAd55N(view_0, new XYZ(double_0, double_1 + num, 0.0));
			Line geometryCurve = Line.CreateBound(endpoint, endpoint2);
			DetailCurve detailCurve = document_0.Create.NewDetailCurve(view_0, geometryCurve);
			GraphicsStyle graphicsStyle = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>" || s.Name == "Invisible lines");
			if (graphicsStyle != null)
			{
				detailCurve.LineStyle = graphicsStyle;
			}
			return detailCurve.GeometryCurve.Reference;
		}
		catch
		{
			return null;
		}
	}

	private void Log(string msg)
	{
		try
		{
			string text = "C:\\Temp";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(Path.Combine(text, "HtRebarMcdLog.txt"), "[DimensionStrategy] " + msg + "\n");
		}
		catch
		{
		}
	}

	internal static bool NAeWMSwwxPxQ5WN94613()
	{
		return UbY9b9ww9M4VnY7tGS1S == null;
	}
}
