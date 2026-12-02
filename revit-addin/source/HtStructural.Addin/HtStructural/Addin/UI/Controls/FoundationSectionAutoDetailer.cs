using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.UI.Controls;

internal class FoundationSectionAutoDetailer
{
	public class sEyy7CRyT45UVd5p81NC
	{
		[CompilerGenerated]
		private bool UEqRy34C0rc;

		[CompilerGenerated]
		private bool jP3RyZ7SpwQ;

		[CompilerGenerated]
		private double lACRyPEC9fe;

		[CompilerGenerated]
		private double lVuRyRigDiD;

		[CompilerGenerated]
		private double wJ9RyJcJaQr;

		[CompilerGenerated]
		private double YyKRyDFvvwi;

		[CompilerGenerated]
		private bool My4Ryb9lQcs;

		[CompilerGenerated]
		private bool NdQRyvCwO8c;

		internal static object jNaAY72ZhuFVrATwwPmk;

		public bool IsLeft
		{
			[CompilerGenerated]
			get
			{
				return UEqRy34C0rc;
			}
			[CompilerGenerated]
			set
			{
				UEqRy34C0rc = value;
			}
		}

		public bool IsRight
		{
			[CompilerGenerated]
			get
			{
				return jP3RyZ7SpwQ;
			}
			[CompilerGenerated]
			set
			{
				jP3RyZ7SpwQ = value;
			}
		}

		public double CenterU
		{
			[CompilerGenerated]
			get
			{
				return lACRyPEC9fe;
			}
			[CompilerGenerated]
			set
			{
				lACRyPEC9fe = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return lVuRyRigDiD;
			}
			[CompilerGenerated]
			set
			{
				lVuRyRigDiD = value;
			}
		}

		public double ColZMin
		{
			[CompilerGenerated]
			get
			{
				return wJ9RyJcJaQr;
			}
			[CompilerGenerated]
			set
			{
				wJ9RyJcJaQr = value;
			}
		}

		public double ColZMax
		{
			[CompilerGenerated]
			get
			{
				return YyKRyDFvvwi;
			}
			[CompilerGenerated]
			set
			{
				YyKRyDFvvwi = value;
			}
		}

		public bool HasColumnAbove
		{
			[CompilerGenerated]
			get
			{
				return My4Ryb9lQcs;
			}
			[CompilerGenerated]
			set
			{
				My4Ryb9lQcs = value;
			}
		}

		public bool HasColumnBelow
		{
			[CompilerGenerated]
			get
			{
				return NdQRyvCwO8c;
			}
			[CompilerGenerated]
			set
			{
				NdQRyvCwO8c = value;
			}
		}

		internal static bool b5Pj1Y2Zw4jIKUjwltAB()
		{
			return jNaAY72ZhuFVrATwwPmk == null;
		}
	}

	private readonly FoundationRebarClassifier EdHi2ArNt7T;

	private readonly FoundationSectionDimensionCreator Lsvi2Ffb2br;

	private readonly FoundationRebarTagCreator HOui2YHc1OT;

	private readonly McdMongBangSectionBuilder HoYi2dJp5n2;

	private string LCSi2pQHrkP;

	private static object eocuJUQsAQZIfxyjsWhE;

	public FoundationSectionAutoDetailer()
	{
		EdHi2ArNt7T = new FoundationRebarClassifier();
		Lsvi2Ffb2br = new FoundationSectionDimensionCreator();
		HOui2YHc1OT = new FoundationRebarTagCreator();
		HoYi2dJp5n2 = new McdMongBangSectionBuilder(Log);
	}

	private static void MR4i2DF0yR0(object object_1)
	{
	}

	public void IJTi2bpwHTj(UIDocument uidocument_0, McdMongBangViewModel mcdMongBangViewModel_0)
	{
		Document Q3HRygltROS = uidocument_0.Document;
		kVri2v5IAHR();
		Log($"Service Execute Started. SelectedTabIndex: {mcdMongBangViewModel_0.SelectedTabIndex} [BUILD_CHECK_V2]");
		List<FamilyInstance> selectedFoundations = mcdMongBangViewModel_0.SelectedFoundations;
		if (selectedFoundations != null && selectedFoundations.Any())
		{
			Log($"Foundations Selected: {selectedFoundations.Count}");
			View UwFRyKUYTBh = Q3HRygltROS.ActiveView;
			Log($"Active View: {UwFRyKUYTBh.Name} (Type: {UwFRyKUYTBh.ViewType})");
			if (UwFRyKUYTBh.ViewType == ViewType.Section || UwFRyKUYTBh.ViewType == ViewType.Detail || UwFRyKUYTBh.ViewType == ViewType.Elevation)
			{
				selectedFoundations = UOHi2QfJD5F(selectedFoundations, UwFRyKUYTBh);
				List<FamilyInstance> list = NTGi2whvdjq(Q3HRygltROS, UwFRyKUYTBh, selectedFoundations);
				Log($"Chain Expansion: Selected {selectedFoundations.Count} -> Full Chain {list.Count}");
				if (mcdMongBangViewModel_0.SelectedTabIndex == 2)
				{
					try
					{
						Log("Dispatching to SectionBuilderStrategy...");
						HoYi2dJp5n2.INMi8rJ3dNV(Q3HRygltROS, UwFRyKUYTBh, list, mcdMongBangViewModel_0);
						Log("Return from SectionBuilderStrategy.");
						return;
					}
					catch (Exception ex)
					{
						Log("SectionBuilder Dispatch Error: " + ex.Message);
						mcdMongBangViewModel_0?.v8KifVVWKF4("Lỗi tạo MCN: " + ex.Message, StatusLevel.Error);
						return;
					}
				}
				using (Transaction transaction = new Transaction(Q3HRygltROS, "Auto Dim Facade Foundation Chain"))
				{
					transaction.Start();
					try
					{
						List<Rebar> list2 = RS4i2hCPUEX(list);
						Log($"Total Rebars found in {list.Count} hosts: {list2.Count}");
						crbi2BlQgS6(Q3HRygltROS, UwFRyKUYTBh, list);
						((IFoundationRebarClassifier)EdHi2ArNt7T).pJFhBYxC9kg(Q3HRygltROS, UwFRyKUYTBh, list, list2);
						Log($"[DEBUG CLASSIFICATION] MainTop={((IFoundationRebarClassifier)EdHi2ArNt7T).cphhBdPiyuy().Count}, MainBottom={((IFoundationRebarClassifier)EdHi2ArNt7T).G4bhBp61Mmi().Count}, ExtraTop={((IFoundationRebarClassifier)EdHi2ArNt7T).lwqhBtGZ8W5().Count}, ExtraBottom={((IFoundationRebarClassifier)EdHi2ArNt7T).uQahBzFSEPR().Count}, SideBars={((IFoundationRebarClassifier)EdHi2ArNt7T).hMShGVoo0Z5().Count}, Stirrups={((IFoundationRebarClassifier)EdHi2ArNt7T).YB8hGnRZGGE().Count}");
						foreach (Rebar item in list2.Where((Rebar b) =>
						{
							if (b == null)
							{
								return false;
							}
							if (b.LayoutRule == RebarLayoutRule.Single || b.NumberOfBarPositions <= 1)
							{
								return false;
							}
							Parameter parameter = b.LookupParameter("@HT_RebarTag");
							if (parameter != null && parameter.StorageType == StorageType.String)
							{
								string text = (parameter.AsString() ?? "").ToLowerInvariant().Replace("đ", "d");
								if (text.Contains("dai") || text.Contains("tie") || text.Contains("stirrup"))
								{
									return true;
								}
								if (text.Contains("chutren") || text.Contains("chuduoi") || text.Contains("giacuong") || text.Contains("banmong"))
								{
									return false;
								}
							}
							if (b.IsRebarShapeDriven() && Q3HRygltROS.GetElement(b.GetShapeId()) is RebarShape rebarShape)
							{
								if (rebarShape.RebarStyle == RebarStyle.StirrupTie)
								{
									return true;
								}
								string text2 = rebarShape.Name.ToLowerInvariant();
								if (text2.Contains("dai") || text2.Contains("tie") || text2.Contains("stirrup") || text2.Contains("t1") || text2.Contains("c1"))
								{
									return true;
								}
							}
							if (EdHi2ArNt7T != null && ((IFoundationRebarClassifier)EdHi2ArNt7T).YB8hGnRZGGE().Any((Rebar st) => st.Id == b.Id))
							{
								return true;
							}
							RebarBarType obj6 = Q3HRygltROS.GetElement(b.GetTypeId()) as RebarBarType;
							object obj7;
							if (obj6 == null)
							{
								obj7 = null;
							}
							else
							{
								obj7 = obj6.Name;
								if (obj7 != null)
								{
									goto IL_00b7;
								}
							}
							obj7 = "";
							goto IL_00b7;
							IL_00b7:
							string text3 = (string)obj7;
							if ((text3.Contains("D6") || text3.Contains("D8") || text3.Contains("Ø6") || text3.Contains("Ø8") || text3.Contains("d6") || text3.Contains("d8")) && !xsQi253BOjh(b, UwFRyKUYTBh.RightDirection))
							{
								return true;
							}
							try
							{
								IList<Curve> centerlineCurves = b.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
								if (centerlineCurves != null && centerlineCurves.Any() && centerlineCurves.Sum((Curve c) => Math.Abs((c.GetEndPoint(1) - c.GetEndPoint(0)).DotProduct(UwFRyKUYTBh.RightDirection))) < 625.0 / 762.0)
								{
									return true;
								}
							}
							catch
							{
							}
							if (xsQi253BOjh(b, UwFRyKUYTBh.RightDirection))
							{
								return false;
							}
							return true;
						}).ToList())
						{
							try
							{
								if (item.LayoutRule != RebarLayoutRule.Single && item.NumberOfBarPositions > 1)
								{
									item.SetPresentationMode(UwFRyKUYTBh, RebarPresentationMode.FirstLast);
								}
							}
							catch (Exception ex2)
							{
								Log($"  -> Loi set PresentationMode FirstLast cho Stirrup {item.Id}: {ex2.Message}");
							}
						}
						List<ElementId> list3 = (from b in list2.Where((Rebar b) =>
							{
								if (!b.IsHidden(UwFRyKUYTBh) && b.CanBeHidden(UwFRyKUYTBh))
								{
									Parameter parameter = b.LookupParameter("@HT_RebarTag");
									if (parameter == null || parameter.StorageType != StorageType.String)
									{
										return false;
									}
									string text = parameter.AsString();
									if (string.IsNullOrEmpty(text))
									{
										return false;
									}
									return text.Contains("Bản móng");
								}
								return false;
							})
							select b.Id).ToList();
						if (list3.Any())
						{
							try
							{
								UwFRyKUYTBh.HideElements(list3);
								Log($"Đã tự động ẩn {list3.Count} thanh thép bản móng trong View.");
							}
							catch (Exception ex3)
							{
								Log("  -> Lỗi ẩn thép bản móng: " + ex3.Message);
							}
						}
						HashSet<ElementId> j2RRyY1sk8H = mcdMongBangViewModel_0.SelectedSupportIds ?? new HashSet<ElementId>();
						List<DimensionAnchorPoint> list4;
						if (!mcdMongBangViewModel_0.IsUseManualGeometry || mcdMongBangViewModel_0.ManualItems == null || mcdMongBangViewModel_0.ManualItems.Count <= 0)
						{
							if (mcdMongBangViewModel_0.FilteredAnchors == null || mcdMongBangViewModel_0.FilteredAnchors.Count <= 0)
							{
								list4 = (from a in McdMongBangSupportDetector.X5biSj8tN1C(Q3HRygltROS, UwFRyKUYTBh, list, Log)
									orderby a.U
									select a).ToList();
								Log($"Using Main Foundation Logic (Columns only). Found {list4.Count} anchors.");
							}
							else
							{
								list4 = mcdMongBangViewModel_0.FilteredAnchors;
								Log($"Using PRE-FILTERED anchors from FilterSupports: {list4.Count} anchors.");
								MR4i2DF0yR0("=== SERVICE: USING PRE-FILTERED ANCHORS ===");
								MR4i2DF0yR0($"FilteredAnchors.Count = {list4.Count}");
								using List<DimensionAnchorPoint>.Enumerator enumerator2 = list4.GetEnumerator();
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
								object obj;
								for (; enumerator2.MoveNext(); defaultInterpolatedStringHandler.AppendFormatted((string?)obj), MR4i2DF0yR0(defaultInterpolatedStringHandler.ToStringAndClear()))
								{
									DimensionAnchorPoint current2 = enumerator2.Current;
									defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 3);
									defaultInterpolatedStringHandler.AppendLiteral("  U=");
									defaultInterpolatedStringHandler.AppendFormatted(current2.U, "F2");
									defaultInterpolatedStringHandler.AppendLiteral(", IsSupport=");
									defaultInterpolatedStringHandler.AppendFormatted(current2.IsSupport);
									defaultInterpolatedStringHandler.AppendLiteral(", HostId=");
									ElementId eE0iS9YmV1u = current2.eE0iS9YmV1u;
									if ((object)eE0iS9YmV1u == null)
									{
										obj = null;
									}
									else
									{
										obj = eE0iS9YmV1u.Value.ToString();
										if (obj != null)
										{
											continue;
										}
									}
									obj = "NULL";
								}
							}
						}
						else
						{
							Log($"Using MANUAL GEOMETRY Mode with {mcdMongBangViewModel_0.ManualItems.Count} items.");
							list4 = new List<DimensionAnchorPoint>();
							foreach (McdMongBangViewModel.kubtUXRSipcY7DW2HyYo scRRSsV1tuc in mcdMongBangViewModel_0.ManualItems)
							{
								List<FamilyInstance> source = list.Where((FamilyInstance b) =>
								{
									BoundingBoxXYZ boundingBoxXYZ3 = ((Element)b).get_BoundingBox(UwFRyKUYTBh);
									if (boundingBoxXYZ3 == null)
									{
										return false;
									}
									double num6 = Math.Min(boundingBoxXYZ3.Min.X, boundingBoxXYZ3.Max.X);
									double num7 = Math.Max(boundingBoxXYZ3.Min.X, boundingBoxXYZ3.Max.X);
									return !(scRRSsV1tuc.CenterU < num6 - 5.0) && scRRSsV1tuc.CenterU <= num7 + 5.0;
								}).ToList();
								ElementId elementId = null;
								if (source.Any())
								{
									FamilyInstance familyInstance = source.First();
									elementId = familyInstance.Id;
									if (scRRSsV1tuc.Type == McdMongBangViewModel.ManualGeometryType.Support)
									{
										bool flag = false;
										if (j2RRyY1sk8H.Count > 0)
										{
											var anon = (from x in (from id in j2RRyY1sk8H
													select Q3HRygltROS.GetElement(id) into e
													where e != null
													select e).Select((Element e) =>
												{
													BoundingBoxXYZ boundingBoxXYZ3 = e.get_BoundingBox((View)null);
													if (boundingBoxXYZ3 != null)
													{
														XYZ xyz_ = (boundingBoxXYZ3.Min + boundingBoxXYZ3.Max) / 2.0;
														double centerU = McdMongBangSupportDetector.W9CiS6khfB7(UwFRyKUYTBh, xyz_);
														return new
														{
															Elem = e,
															CenterU = centerU
														};
													}
													return null;
												})
												where x != null
												orderby Math.Abs(x.CenterU - scRRSsV1tuc.CenterU)
												select x).FirstOrDefault();
											if (anon != null && !(Math.Abs(anon.CenterU - scRRSsV1tuc.CenterU) >= 2.0))
											{
												elementId = anon.Elem.Id;
												flag = true;
												Log($"  ManualSupport at CenterU={scRRSsV1tuc.CenterU:F2}: matched selected element {elementId.bqynAg4Pog4()} (elemCenterU={anon.CenterU:F2})");
											}
										}
										if (!flag)
										{
											ElementId elementId2 = er8i2oFZVjX(Q3HRygltROS, UwFRyKUYTBh, familyInstance, scRRSsV1tuc.CenterU);
											if (elementId2 != ElementId.InvalidElementId)
											{
												elementId = elementId2;
											}
											else
											{
												ElementId elementId3 = eG6i2kOX0BA(Q3HRygltROS, UwFRyKUYTBh, familyInstance, scRRSsV1tuc.CenterU);
												if (elementId3 != ElementId.InvalidElementId)
												{
													elementId = elementId3;
												}
											}
										}
									}
								}
								Reference reference = null;
								Reference reference2 = null;
								ElementId elementId4 = elementId;
								ElementId elementId5 = elementId;
								if (scRRSsV1tuc.Type == McdMongBangViewModel.ManualGeometryType.Support && elementId != null)
								{
									Element element = Q3HRygltROS.GetElement(elementId);
									if (element != null)
									{
										List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> source2 = McdMongBangSupportDetector.vLeiST60vWX(element, UwFRyKUYTBh, Log);
										if (source2.Any())
										{
											McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB lqhMYQRSpPGCk2uqa7kB = source2.OrderBy((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => Math.Abs(r.U - scRRSsV1tuc.StartU)).FirstOrDefault();
											if (lqhMYQRSpPGCk2uqa7kB != null && Math.Abs(lqhMYQRSpPGCk2uqa7kB.U - scRRSsV1tuc.StartU) < 1.5)
											{
												reference = lqhMYQRSpPGCk2uqa7kB.F7oRStVDKJN;
												Log($"  [VRef] Start U={scRRSsV1tuc.StartU:F2} → face at U={lqhMYQRSpPGCk2uqa7kB.U:F2}");
											}
											McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB lqhMYQRSpPGCk2uqa7kB2 = source2.OrderBy((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => Math.Abs(r.U - scRRSsV1tuc.EndU)).FirstOrDefault();
											if (lqhMYQRSpPGCk2uqa7kB2 != null && Math.Abs(lqhMYQRSpPGCk2uqa7kB2.U - scRRSsV1tuc.EndU) < 1.5)
											{
												reference2 = lqhMYQRSpPGCk2uqa7kB2.F7oRStVDKJN;
												Log($"  [VRef] End U={scRRSsV1tuc.EndU:F2} → face at U={lqhMYQRSpPGCk2uqa7kB2.U:F2}");
											}
										}
									}
								}
								if (reference == null && elementId4 != null)
								{
									reference = Y37i2a1S1cW(Q3HRygltROS.GetElement(elementId4), UwFRyKUYTBh, scRRSsV1tuc.StartU, 1.0 / 508.0);
								}
								if (reference2 == null && elementId5 != null)
								{
									reference2 = Y37i2a1S1cW(Q3HRygltROS.GetElement(elementId5), UwFRyKUYTBh, scRRSsV1tuc.EndU, 1.0 / 508.0);
								}
								if (reference == null && scRRSsV1tuc.Type == McdMongBangViewModel.ManualGeometryType.Support)
								{
									ElementId elementId6 = xt7i2EOOM4l(Q3HRygltROS, UwFRyKUYTBh, scRRSsV1tuc.StartU, selectedFoundations);
									if (elementId6 != ElementId.InvalidElementId)
									{
										elementId4 = elementId6;
										reference = Y37i2a1S1cW(Q3HRygltROS.GetElement(elementId6), UwFRyKUYTBh, scRRSsV1tuc.StartU, 1.0 / 508.0);
									}
								}
								if (reference2 == null && scRRSsV1tuc.Type == McdMongBangViewModel.ManualGeometryType.Support)
								{
									ElementId elementId7 = xt7i2EOOM4l(Q3HRygltROS, UwFRyKUYTBh, scRRSsV1tuc.EndU, selectedFoundations);
									if (elementId7 != ElementId.InvalidElementId)
									{
										elementId5 = elementId7;
										reference2 = Y37i2a1S1cW(Q3HRygltROS.GetElement(elementId7), UwFRyKUYTBh, scRRSsV1tuc.EndU, 1.0 / 508.0);
									}
								}
								if (reference == null)
								{
									reference = xd3i2KdoopF(Q3HRygltROS, UwFRyKUYTBh, scRRSsV1tuc.StartU);
									Log($"Created Invisible Detail Line for Start Anchor at U={scRRSsV1tuc.StartU:F2}");
								}
								if (reference2 == null)
								{
									reference2 = xd3i2KdoopF(Q3HRygltROS, UwFRyKUYTBh, scRRSsV1tuc.EndU);
									Log($"Created Invisible Detail Line for End Anchor at U={scRRSsV1tuc.EndU:F2}");
								}
								bool isSupport = scRRSsV1tuc.Type == McdMongBangViewModel.ManualGeometryType.Support;
								list4.Add(new DimensionAnchorPoint
								{
									U = scRRSsV1tuc.StartU,
									IsSupport = isSupport,
									eE0iS9YmV1u = elementId4,
									Reference = reference
								});
								list4.Add(new DimensionAnchorPoint
								{
									U = scRRSsV1tuc.EndU,
									IsSupport = isSupport,
									eE0iS9YmV1u = elementId5,
									Reference = reference2
								});
							}
							list4 = list4.OrderBy((DimensionAnchorPoint a) => a.U).Aggregate(new List<DimensionAnchorPoint>(), (List<DimensionAnchorPoint> acc, DimensionAnchorPoint a) =>
							{
								if (acc.Count != 0)
								{
									DimensionAnchorPoint dimensionAnchorPoint = acc.Last();
									if (Math.Abs(dimensionAnchorPoint.U - a.U) >= 0.005)
									{
										acc.Add(a);
									}
									else
									{
										if (dimensionAnchorPoint.Reference == null && a.Reference != null)
										{
											dimensionAnchorPoint.Reference = a.Reference;
										}
										if (dimensionAnchorPoint.IsSupport || !a.IsSupport)
										{
											if (dimensionAnchorPoint.eE0iS9YmV1u == null && a.eE0iS9YmV1u != null)
											{
												dimensionAnchorPoint.eE0iS9YmV1u = a.eE0iS9YmV1u;
											}
										}
										else
										{
											dimensionAnchorPoint.IsSupport = true;
											dimensionAnchorPoint.eE0iS9YmV1u = a.eE0iS9YmV1u;
										}
									}
								}
								else
								{
									acc.Add(a);
								}
								return acc;
							});
							Log($"Generated {list4.Count} Manual Edge Anchors (Deduplicated).");
							mcdMongBangViewModel_0.FilteredAnchors = list4;
						}
						Log("=== SELECTION DEBUG ===");
						Log($"SelectedSupportIds count: {j2RRyY1sk8H.Count}");
						using (HashSet<ElementId>.Enumerator enumerator4 = j2RRyY1sk8H.GetEnumerator())
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2;
							object obj2;
							for (; enumerator4.MoveNext(); defaultInterpolatedStringHandler2.AppendFormatted((string?)obj2), Log(defaultInterpolatedStringHandler2.ToStringAndClear()))
							{
								ElementId current3 = enumerator4.Current;
								Element element2 = Q3HRygltROS.GetElement(current3);
								defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(24, 2);
								defaultInterpolatedStringHandler2.AppendLiteral("  Selected ID: ");
								defaultInterpolatedStringHandler2.AppendFormatted(current3.Value);
								defaultInterpolatedStringHandler2.AppendLiteral(" - Name: ");
								if (element2 != null)
								{
									obj2 = element2.Name;
									if (obj2 != null)
									{
										continue;
									}
								}
								else
								{
									obj2 = null;
								}
								obj2 = "NULL";
							}
						}
						Log($"Anchors before filter: {list4.Count}");
						using (IEnumerator<DimensionAnchorPoint> enumerator5 = list4.Where((DimensionAnchorPoint x) => x.IsSupport).GetEnumerator())
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3;
							object obj3;
							for (; enumerator5.MoveNext(); defaultInterpolatedStringHandler3.AppendFormatted((string?)obj3), Log(defaultInterpolatedStringHandler3.ToStringAndClear()))
							{
								DimensionAnchorPoint current4 = enumerator5.Current;
								defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(32, 3);
								defaultInterpolatedStringHandler3.AppendLiteral("  Anchor U=");
								defaultInterpolatedStringHandler3.AppendFormatted(current4.U, "F2");
								defaultInterpolatedStringHandler3.AppendLiteral(", IsSupport=");
								defaultInterpolatedStringHandler3.AppendFormatted(current4.IsSupport);
								defaultInterpolatedStringHandler3.AppendLiteral(", HostId=");
								ElementId eE0iS9YmV1u2 = current4.eE0iS9YmV1u;
								if ((object)eE0iS9YmV1u2 != null)
								{
									obj3 = eE0iS9YmV1u2.Value.ToString();
									if (obj3 != null)
									{
										continue;
									}
								}
								else
								{
									obj3 = null;
								}
								obj3 = "NULL";
							}
						}
						if (mcdMongBangViewModel_0.IsUseManualGeometry || j2RRyY1sk8H.Count <= 0)
						{
							Log($"No selection filter - using ALL {list4.Count} anchors.");
						}
						else
						{
							Log($"Applying INCLUDE filter: {j2RRyY1sk8H.Count} supports selected.");
							using (List<DimensionAnchorPoint>.Enumerator enumerator2 = list4.GetEnumerator())
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4;
								object obj4;
								bool value;
								for (; enumerator2.MoveNext(); defaultInterpolatedStringHandler4.AppendFormatted((string?)obj4), defaultInterpolatedStringHandler4.AppendLiteral(", KEEP="), defaultInterpolatedStringHandler4.AppendFormatted(value), Log(defaultInterpolatedStringHandler4.ToStringAndClear()))
								{
									DimensionAnchorPoint current5 = enumerator2.Current;
									value = !current5.IsSupport || (current5.eE0iS9YmV1u != null && j2RRyY1sk8H.Contains(current5.eE0iS9YmV1u));
									defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(39, 4);
									defaultInterpolatedStringHandler4.AppendLiteral("  Anchor U=");
									defaultInterpolatedStringHandler4.AppendFormatted(current5.U, "F2");
									defaultInterpolatedStringHandler4.AppendLiteral(", IsSupport=");
									defaultInterpolatedStringHandler4.AppendFormatted(current5.IsSupport);
									defaultInterpolatedStringHandler4.AppendLiteral(", HostId=");
									ElementId eE0iS9YmV1u3 = current5.eE0iS9YmV1u;
									if ((object)eE0iS9YmV1u3 == null)
									{
										obj4 = null;
									}
									else
									{
										obj4 = eE0iS9YmV1u3.Value.ToString();
										if (obj4 != null)
										{
											continue;
										}
									}
									obj4 = "NULL";
								}
							}
							list4 = list4.Where((DimensionAnchorPoint a) =>
							{
								if (!a.IsSupport)
								{
									return true;
								}
								return a.eE0iS9YmV1u != null && j2RRyY1sk8H.Contains(a.eE0iS9YmV1u);
							}).ToList();
							Log($"Anchors after filter: {list4.Count}");
							Log("Remaining anchor positions: " + string.Join(", ", list4.Select((DimensionAnchorPoint a) => $"U={a.U:F2}")));
						}
						Log("=== END SELECTION DEBUG ===");
						List<DimensionAnchorPoint> list5 = McdMongBangSupportDetector.YFiiScMYwHw(Q3HRygltROS, UwFRyKUYTBh, list, Log);
						MR4i2DF0yR0("=== CENTER ANCHORS ===");
						MR4i2DF0yR0($"CenterAnchors count: {list5.Count}");
						using (List<DimensionAnchorPoint>.Enumerator enumerator2 = list5.GetEnumerator())
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5;
							object obj5;
							for (; enumerator2.MoveNext(); defaultInterpolatedStringHandler5.AppendFormatted((string?)obj5), MR4i2DF0yR0(defaultInterpolatedStringHandler5.ToStringAndClear()))
							{
								DimensionAnchorPoint current6 = enumerator2.Current;
								defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(25, 3);
								defaultInterpolatedStringHandler5.AppendLiteral("  U=");
								defaultInterpolatedStringHandler5.AppendFormatted(current6.U, "F2");
								defaultInterpolatedStringHandler5.AppendLiteral(", IsSupport=");
								defaultInterpolatedStringHandler5.AppendFormatted(current6.IsSupport);
								defaultInterpolatedStringHandler5.AppendLiteral(", HostId=");
								ElementId eE0iS9YmV1u4 = current6.eE0iS9YmV1u;
								if ((object)eE0iS9YmV1u4 == null)
								{
									obj5 = null;
								}
								else
								{
									obj5 = eE0iS9YmV1u4.Value.ToString();
									if (obj5 != null)
									{
										continue;
									}
								}
								obj5 = "NULL";
							}
						}
						if (!mcdMongBangViewModel_0.IsUseManualGeometry || mcdMongBangViewModel_0.ManualItems == null || !mcdMongBangViewModel_0.ManualItems.Any())
						{
							if (j2RRyY1sk8H.Count <= 0)
							{
								Log($"CenterAnchors from auto-detect (no selection): {list5.Count}");
							}
							else
							{
								List<DimensionAnchorPoint> list6 = new List<DimensionAnchorPoint>();
								foreach (ElementId item2 in j2RRyY1sk8H)
								{
									Element element3 = Q3HRygltROS.GetElement(item2);
									if (element3 == null)
									{
										Log($"  CenterAnchor: Element {item2.Value} not found, skip.");
										continue;
									}
									BoundingBoxXYZ boundingBoxXYZ = element3.get_BoundingBox(UwFRyKUYTBh);
									if (boundingBoxXYZ == null)
									{
										Log($"  CenterAnchor: BBox null for {item2.Value}, skip.");
										continue;
									}
									double num = (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0;
									list6.Add(new DimensionAnchorPoint
									{
										U = num,
										IsSupport = true,
										eE0iS9YmV1u = item2,
										rWniSMhIWx5 = McdMongBangSupportDetector.s8oiSr3VmJG(UwFRyKUYTBh, new XYZ(num, 0.0, 0.0))
									});
									Log($"  CenterAnchor from selected element: Id={item2.Value}, centerU={num:F2}");
								}
								if (list6.Any())
								{
									list5 = list6.OrderBy((DimensionAnchorPoint a) => a.U).ToList();
									Log($"CenterAnchors from selected supports: {list5.Count}");
								}
								else
								{
									list5 = list5.Where((DimensionAnchorPoint a) => !a.IsSupport || (a.eE0iS9YmV1u != null && j2RRyY1sk8H.Contains(a.eE0iS9YmV1u))).ToList();
									Log($"CenterAnchors fallback filter: {list5.Count}");
								}
							}
						}
						else
						{
							list5 = (from i in mcdMongBangViewModel_0.ManualItems
								where i.Type == McdMongBangViewModel.ManualGeometryType.Support
								select new DimensionAnchorPoint
								{
									U = i.CenterU,
									IsSupport = true,
									eE0iS9YmV1u = null,
									rWniSMhIWx5 = McdMongBangSupportDetector.s8oiSr3VmJG(UwFRyKUYTBh, new XYZ(i.CenterU, 0.0, 0.0))
								}).ToList();
							Log($"CenterAnchors from ManualItems supports: {list5.Count} ({string.Join(", ", list5.Select((DimensionAnchorPoint a) => $"U={a.U:F2}"))})");
						}
						List<DimensionAnchorPoint> list7 = new List<DimensionAnchorPoint>();
						if (!mcdMongBangViewModel_0.IsUseManualGeometry || j2RRyY1sk8H.Count <= 0)
						{
							List<DimensionAnchorPoint> source3 = McdMongBangSupportDetector.X5biSj8tN1C(Q3HRygltROS, UwFRyKUYTBh, list);
							List<DimensionAnchorPoint> list8 = McdMongBangSupportDetector.es5iSfuNRXC(Q3HRygltROS, UwFRyKUYTBh, list);
							if (mcdMongBangViewModel_0.SelectedFoundationDetailType != McdMongBangViewModel.FoundationDetailType.SecondaryFoundation)
							{
								List<DimensionAnchorPoint> list9 = source3.ToList();
								foreach (DimensionAnchorPoint oGpRSLQgNF5 in list8)
								{
									if (!list9.Any((DimensionAnchorPoint ca) => Math.Abs(ca.U - oGpRSLQgNF5.U) < 0.5))
									{
										list9.Add(oGpRSLQgNF5);
									}
								}
								list7 = list9.OrderBy((DimensionAnchorPoint a) => a.U).ToList();
							}
							else
							{
								list7 = list8;
							}
							if (mcdMongBangViewModel_0.IsUseManualGeometry || j2RRyY1sk8H.Count <= 0)
							{
								Log($"Dim: Auto-detect all anchors: {list7.Count}");
							}
							else
							{
								list7 = list7.Where((DimensionAnchorPoint a) =>
								{
									if (!a.IsSupport)
									{
										return true;
									}
									return a.eE0iS9YmV1u != null && j2RRyY1sk8H.Contains(a.eE0iS9YmV1u);
								}).ToList();
								Log($"Dim: Non-manual filter by selectedSupportIds: {list7.Count}");
							}
						}
						else
						{
							Log("Dim: Manual mode + selection → build dimAnchors from selected support elements.");
							List<DimensionAnchorPoint> list10 = new List<DimensionAnchorPoint>();
							foreach (ElementId item3 in j2RRyY1sk8H)
							{
								Element element4 = Q3HRygltROS.GetElement(item3);
								if (element4 == null)
								{
									continue;
								}
								List<McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB> list11 = McdMongBangSupportDetector.vLeiST60vWX(element4, UwFRyKUYTBh);
								if (!list11.Any())
								{
									BoundingBoxXYZ boundingBoxXYZ2 = element4.get_BoundingBox(UwFRyKUYTBh);
									if (boundingBoxXYZ2 != null)
									{
										Reference reference3 = xd3i2KdoopF(Q3HRygltROS, UwFRyKUYTBh, boundingBoxXYZ2.Min.X);
										Reference reference4 = xd3i2KdoopF(Q3HRygltROS, UwFRyKUYTBh, boundingBoxXYZ2.Max.X);
										list10.Add(new DimensionAnchorPoint
										{
											U = boundingBoxXYZ2.Min.X,
											IsSupport = true,
											eE0iS9YmV1u = item3,
											Reference = reference3
										});
										list10.Add(new DimensionAnchorPoint
										{
											U = boundingBoxXYZ2.Max.X,
											IsSupport = true,
											eE0iS9YmV1u = item3,
											Reference = reference4
										});
										Log($"  Support {item3.Value}: no VRef, fallback bbox U=[{boundingBoxXYZ2.Min.X:F2},{boundingBoxXYZ2.Max.X:F2}]");
									}
									continue;
								}
								foreach (McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB item4 in list11)
								{
									list10.Add(new DimensionAnchorPoint
									{
										U = item4.U,
										IsSupport = true,
										eE0iS9YmV1u = item3,
										Reference = item4.F7oRStVDKJN
									});
								}
								Log($"  Support {item3.Value}: {list11.Count} face refs (U={string.Join(",", list11.Select((McdMongBangSupportDetector.lqhMYQRSpPGCk2uqa7kB r) => $"{r.U:F2}"))})");
							}
							List<DimensionAnchorPoint> list12 = list4.Where((DimensionAnchorPoint a) => !a.IsSupport).ToList();
							if (!list12.Any())
							{
								list12 = (from a in McdMongBangSupportDetector.X5biSj8tN1C(Q3HRygltROS, UwFRyKUYTBh, list)
									where !a.IsSupport
									select a).ToList();
							}
							list7 = (from a in list10.Concat(list12)
								group a by Math.Round(a.U, 3) into g
								select g.First() into a
								orderby a.U
								select a).ToList();
							Log($"Dim: Manual+selected dimAnchors built: {list7.Count} ({string.Join(", ", list7.Select((DimensionAnchorPoint a) => $"U={a.U:F2}(S={a.IsSupport})"))})");
						}
						if (mcdMongBangViewModel_0.SelectedDimensionType != null)
						{
							List<DimensionAnchorPoint> list13 = null;
							if (!mcdMongBangViewModel_0.IsUseManualGeometry || j2RRyY1sk8H.Count <= 0)
							{
								if (!mcdMongBangViewModel_0.IsUseManualGeometry)
								{
									if (mcdMongBangViewModel_0.IsPriorityFoundationSupport)
									{
										list13 = McdMongBangSupportDetector.SetiSNgv5Au(Q3HRygltROS, UwFRyKUYTBh, list, Log);
										Log($"Foundation Priority ENABLED. Found {list13?.Count ?? 0} foundation anchors.");
									}
								}
								else
								{
									list13 = list4;
								}
							}
							else
							{
								list13 = list7;
								Log($"Dim bottom: Using dimAnchors from selected supports: {list13.Count}");
							}
							int num2 = McdMongBangSupportDetector.z1SiSuuBIgy(UwFRyKUYTBh, ((IFoundationRebarClassifier)EdHi2ArNt7T).cphhBdPiyuy(), ((IFoundationRebarClassifier)EdHi2ArNt7T).lwqhBtGZ8W5());
							int num3 = McdMongBangSupportDetector.z1SiSuuBIgy(UwFRyKUYTBh, ((IFoundationRebarClassifier)EdHi2ArNt7T).G4bhBp61Mmi(), ((IFoundationRebarClassifier)EdHi2ArNt7T).uQahBzFSEPR());
							Log($"[AUTO-STACKING] Dimension MaxTopLayers={num2}, MaxBotLayers={num3}");
							((IFoundationDimensionCreator)Lsvi2Ffb2br).RhThBFILoGD(Q3HRygltROS, UwFRyKUYTBh, list, list7, (IFoundationRebarClassifier)EdHi2ArNt7T, new FoundationDimensionSettings
							{
								DimensionType = mcdMongBangViewModel_0.SelectedDimensionType?.Element,
								DimLevel1Offset = mcdMongBangViewModel_0.DimOffsetL1 / 304.8,
								DimLevel2Offset = mcdMongBangViewModel_0.DimOffsetL3 / 304.8,
								DimLevel3Offset = mcdMongBangViewModel_0.DimOffsetL3 / 304.8,
								FoundationHeightDimOffset = mcdMongBangViewModel_0.FoundationHeightDimOffsetXMM / 304.8,
								SkipMidZoneStirrups = mcdMongBangViewModel_0.SkipMidZoneStirrups,
								IsAutoStacking = mcdMongBangViewModel_0.IsAutoStacking,
								ModelGapPaper = mcdMongBangViewModel_0.ModelGapPaper,
								ModelTextHeightPaper = mcdMongBangViewModel_0.ModelTextHeightPaper,
								ModelDimGapPaper = mcdMongBangViewModel_0.ModelDimGapPaper,
								ModelDimOffsetPaper = mcdMongBangViewModel_0.ModelDimOffsetPaper,
								MaxTopLayers = num2,
								MaxBotLayers = num3,
								FoundationAnchors = list13
							});
						}
						if (mcdMongBangViewModel_0.SelectedTagType != null)
						{
							List<DimensionAnchorPoint> list14 = list4;
							if (!mcdMongBangViewModel_0.IsUseManualGeometry && mcdMongBangViewModel_0.IsPriorityFoundationSupport)
							{
								List<DimensionAnchorPoint> list15 = McdMongBangSupportDetector.SetiSNgv5Au(Q3HRygltROS, UwFRyKUYTBh, list);
								if (list15 != null && list15.Any())
								{
									Log($"Foundation Priority ENABLED for Tags. Using {list15.Count} foundation anchors.");
									list14 = list15.OrderBy((DimensionAnchorPoint a) => a.U).ToList();
									Log($"Tag: Using foundation anchors only. Total: {list14.Count}");
								}
							}
							int num4 = McdMongBangSupportDetector.z1SiSuuBIgy(UwFRyKUYTBh, ((IFoundationRebarClassifier)EdHi2ArNt7T).cphhBdPiyuy(), ((IFoundationRebarClassifier)EdHi2ArNt7T).lwqhBtGZ8W5());
							int num5 = McdMongBangSupportDetector.z1SiSuuBIgy(UwFRyKUYTBh, ((IFoundationRebarClassifier)EdHi2ArNt7T).G4bhBp61Mmi(), ((IFoundationRebarClassifier)EdHi2ArNt7T).uQahBzFSEPR());
							Log($"[AUTO-STACKING] Tag MaxTopLayers={num4}, MaxBotLayers={num5}");
							FoundationRebarTagSettings foundationRebarTagSettings2 = new FoundationRebarTagSettings
							{
								MainTagType = mcdMongBangViewModel_0.SelectedTagType?.Element,
								MainTagType_Right = mcdMongBangViewModel_0.SelectedTagTypeRight?.Element,
								StirrupTagType = mcdMongBangViewModel_0.SelectedStirrupTagType?.Element,
								TagOffset = 0.0,
								TagOffsetX_Left = mcdMongBangViewModel_0.TagOffsetX_Left / 304.8,
								TagOffsetX_Mid = mcdMongBangViewModel_0.TagOffsetX_Mid / 304.8,
								TagOffsetX_Right = mcdMongBangViewModel_0.TagOffsetX_Right / 304.8,
								SideBarTagOffsetY = mcdMongBangViewModel_0.SideBarTagOffsetY / 304.8,
								TagShoulderLength = mcdMongBangViewModel_0.TagShoulderLength / 304.8,
								MainTopOffsetY = mcdMongBangViewModel_0.MainTopOffsetY / 304.8,
								MainBottomOffsetY = mcdMongBangViewModel_0.MainBottomOffsetY / 304.8,
								ExtraTopOffsetY = mcdMongBangViewModel_0.ExtraTopOffsetY / 304.8,
								ExtraBottomOffsetY = mcdMongBangViewModel_0.ExtraBottomOffsetY / 304.8,
								SameLayerExtraTopOffsetY = mcdMongBangViewModel_0.SameLayerExtraTopOffsetY / 304.8,
								SameLayerExtraBottomOffsetY = mcdMongBangViewModel_0.SameLayerExtraBottomOffsetY / 304.8,
								MainTagOffsetY = mcdMongBangViewModel_0.TagOffset / 304.8,
								StirrupTagOffsetX = mcdMongBangViewModel_0.StirrupTagOffsetX / 304.8,
								StirrupTagOffsetY = mcdMongBangViewModel_0.StirrupTagOffsetY / 304.8,
								IsAutoStacking = mcdMongBangViewModel_0.IsAutoStacking,
								ModelGapPaper = mcdMongBangViewModel_0.ModelGapPaper,
								ModelTextHeightPaper = mcdMongBangViewModel_0.ModelTextHeightPaper,
								ModelDimGapPaper = mcdMongBangViewModel_0.ModelDimGapPaper,
								ModelDimOffsetPaper = mcdMongBangViewModel_0.ModelDimOffsetPaper,
								TagElbowLengthPaper = mcdMongBangViewModel_0.TagElbowLengthPaper,
								CutLengthPaper = mcdMongBangViewModel_0.CutLengthPaper,
								SupportTagOffsetRealMM = mcdMongBangViewModel_0.SupportTagOffsetRealMM,
								MaxTopLayers = num4,
								MaxBotLayers = num5,
								IsCreateTagMainRebar = mcdMongBangViewModel_0.IsCreateTagMainRebar,
								IsCreateTagExtraRebar = mcdMongBangViewModel_0.IsCreateTagExtraRebar,
								IsCreateTagStirrup = mcdMongBangViewModel_0.IsCreateTagStirrup,
								DimLevel2Offset = mcdMongBangViewModel_0.DimOffsetL3 / 304.8,
								ExclusionZones = new List<Tuple<double, double>>(),
								OnlyMidSpans = new List<Tuple<double, double>>(),
								NoTagSpans = new List<Tuple<double, double>>()
							};
							if (mcdMongBangViewModel_0.IsUseManualGeometry && mcdMongBangViewModel_0.ManualItems != null)
							{
								foreach (McdMongBangViewModel.kubtUXRSipcY7DW2HyYo item5 in mcdMongBangViewModel_0.ManualItems.Where((McdMongBangViewModel.kubtUXRSipcY7DW2HyYo i) => i.Type == McdMongBangViewModel.ManualGeometryType.Support))
								{
									foundationRebarTagSettings2.ExclusionZones.Add(Tuple.Create(Math.Min(item5.StartU, item5.EndU), Math.Max(item5.StartU, item5.EndU)));
								}
								foreach (McdMongBangViewModel.kubtUXRSipcY7DW2HyYo item6 in mcdMongBangViewModel_0.ManualItems.Where((McdMongBangViewModel.kubtUXRSipcY7DW2HyYo i) => i.Type == McdMongBangViewModel.ManualGeometryType.Span && i.IsNoTag))
								{
									foundationRebarTagSettings2.NoTagSpans.Add(Tuple.Create(Math.Min(item6.StartU, item6.EndU), Math.Max(item6.StartU, item6.EndU)));
									Log($"[MANUAL SPAN] Nhip L={item6.ValueMM:F0}mm [{item6.StartU:F2}, {item6.EndU:F2}] duoc cau hinh KHONG TAG (Bo qua tag).");
								}
								foreach (McdMongBangViewModel.kubtUXRSipcY7DW2HyYo item7 in mcdMongBangViewModel_0.ManualItems.Where((McdMongBangViewModel.kubtUXRSipcY7DW2HyYo i) => i.Type == McdMongBangViewModel.ManualGeometryType.Span && i.IsOnlyTagMid && !i.IsNoTag))
								{
									foundationRebarTagSettings2.OnlyMidSpans.Add(Tuple.Create(Math.Min(item7.StartU, item7.EndU), Math.Max(item7.StartU, item7.EndU)));
									Log($"[MANUAL SPAN] Nhip L={item7.ValueMM:F0}mm [{item7.StartU:F2}, {item7.EndU:F2}] duoc cau hinh CHI TAG ZONE MID.");
								}
							}
							((IFoundationRebarTagCreator)HOui2YHc1OT).daZhGsfCIAY(Q3HRygltROS, UwFRyKUYTBh, list, list14, (IFoundationRebarClassifier)EdHi2ArNt7T, foundationRebarTagSettings2);
						}
						Log("!!! VERIFICATION: ANNOTATIONS SECTION v3 (2026-01-19 14:48) !!!");
						Log("=== Creating Annotations ===");
						Log($"BreakLineType Selected: {mcdMongBangViewModel_0.SelectedBreakLineType != null}, SpotElevationType Selected: {mcdMongBangViewModel_0.SelectedSpotElevationType != null}");
						if (mcdMongBangViewModel_0.SelectedBreakLineType == null || mcdMongBangViewModel_0.SelectedFoundationDetailType != McdMongBangViewModel.FoundationDetailType.MainFoundation)
						{
							Log("SKIPPED: BreakLine - No type selected in UI");
						}
						else
						{
							Log($"Calling PlaceBreakLinesForChain with OffsetMM={mcdMongBangViewModel_0.BreakLineOffsetMM}");
							F7Hi26Y9hrg(Q3HRygltROS, UwFRyKUYTBh, list, list5, mcdMongBangViewModel_0.SelectedBreakLineType.Element, mcdMongBangViewModel_0.BreakLineOffsetMM / 304.8, mcdMongBangViewModel_0);
						}
						if (mcdMongBangViewModel_0.SelectedSpotElevationType == null)
						{
							Log("SKIPPED: SpotElevation - No type selected in UI");
						}
						else
						{
							Log($"Calling PlaceSpotElevation with OffsetXMM={mcdMongBangViewModel_0.SpotElevationOffsetXMM}");
							FamilyInstance familyInstance2 = list.OrderBy((FamilyInstance b) => ((Element)b).get_BoundingBox(UwFRyKUYTBh)?.Min.X ?? double.MaxValue).FirstOrDefault();
							if (familyInstance2 != null)
							{
								kxci20sydQl(Q3HRygltROS, UwFRyKUYTBh, familyInstance2, mcdMongBangViewModel_0.SelectedSpotElevationType.Element, mcdMongBangViewModel_0.SpotElevationOffsetXMM / 304.8);
							}
						}
						Log("=== Annotations Created ===");
						Log("=== Creating Extra Bar End Symbols ===");
						I9Qi2SV5P5g(Q3HRygltROS, UwFRyKUYTBh, EdHi2ArNt7T, mcdMongBangViewModel_0.RebarEndLineLengthMM, mcdMongBangViewModel_0.SelectedRebarEndLineStyle?.Element);
						Log("=== Extra Bar Symbols Created === ");
						transaction.Commit();
						Log("Transaction Committed.");
						mcdMongBangViewModel_0?.v8KifVVWKF4("Đã hoàn thành triển khai chi tiết dầm móng.", StatusLevel.Success);
					}
					catch (Exception ex4)
					{
						transaction.RollBack();
						Log("EXCEPTION: " + ex4.Message + "\n" + ex4.StackTrace);
						mcdMongBangViewModel_0?.v8KifVVWKF4("Lỗi: " + ex4.Message, StatusLevel.Error);
					}
				}
				if (mcdMongBangViewModel_0.IsCreateMcnWithTag)
				{
					Log("=== Creating MCN (Cross-Section) Views ===");
					try
					{
						new McdMongBangSectionBuilder(Log).INMi8rJ3dNV(Q3HRygltROS, UwFRyKUYTBh, list, mcdMongBangViewModel_0, mcdMongBangViewModel_0.SelectedSupportIds);
						Log("=== MCN Views Created ===");
						mcdMongBangViewModel_0?.v8KifVVWKF4("Đã hoàn thành triển khai chi tiết dầm móng.", StatusLevel.Success);
					}
					catch (Exception ex5)
					{
						Log("MCN Creation Error: " + ex5.Message);
						mcdMongBangViewModel_0?.v8KifVVWKF4("Lỗi MCN: " + ex5.Message, StatusLevel.Error);
					}
				}
			}
			else
			{
				Log("Error: Invalid View Type.");
				mcdMongBangViewModel_0?.v8KifVVWKF4(Strings.Common_Msg_PleaseRunOnSectionView, StatusLevel.Warning);
			}
		}
		else
		{
			Log("Error: No foundations selected.");
			mcdMongBangViewModel_0?.v8KifVVWKF4("Vui lòng chọn ít nhất một móng băng.", StatusLevel.Warning);
		}
	}

	private void kVri2v5IAHR()
	{
		try
		{
			LCSi2pQHrkP = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "HtRebarMcdLog.txt");
			Directory.CreateDirectory(Path.GetDirectoryName(LCSi2pQHrkP));
			File.WriteAllText(LCSi2pQHrkP, $"=== HtStructural Section Builder Log ==={Environment.NewLine}=== {DateTime.Now:yyyy-MM-dd HH:mm:ss} ==={Environment.NewLine}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private void Log(string msg)
	{
		try
		{
			if (LCSi2pQHrkP == null)
			{
				LCSi2pQHrkP = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "HtRebarMcdLog.txt");
			}
			File.AppendAllText(LCSi2pQHrkP, $"[{DateTime.Now:HH:mm:ss.fff}] {msg}{Environment.NewLine}");
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Log Error", "Cannot write log: " + ex.Message);
		}
	}

	private void crbi2BlQgS6(Document document_0, View view_0, List<FamilyInstance> list_0)
	{
		try
		{
			IList<Element> list = new FilteredElementCollector(document_0, view_0.Id).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().ToElements();
			HashSet<ElementId> hashSet = new HashSet<ElementId>(list_0.Select((FamilyInstance f) => f.Id));
			List<ElementId> list2 = new List<ElementId>();
			foreach (Element item in list)
			{
				ElementId elementId = ElementId.InvalidElementId;
				Rebar rebar = item as Rebar;
				RebarInSystem rebarInSystem = item as RebarInSystem;
				if (rebar == null)
				{
					if (rebarInSystem != null)
					{
						try
						{
							elementId = rebarInSystem.GetHostId();
						}
						catch
						{
						}
					}
				}
				else
				{
					try
					{
						elementId = rebar.GetHostId();
					}
					catch
					{
					}
				}
				if (elementId != ElementId.InvalidElementId && !hashSet.Contains(elementId))
				{
					list2.Add(item.Id);
				}
			}
			if (list2.Count > 0)
			{
				view_0.HideElements(list2);
				Log($"HideNonHostRebars: Hid {list2.Count} rebars from other hosts in the longitudinal view.");
			}
		}
		catch (Exception ex)
		{
			Log("HideNonHostRebars Error: " + ex.Message);
		}
	}

	public void a2vi2GT92jk(UIDocument uidocument_0)
	{
		Document document = uidocument_0.Document;
		View activeView = document.ActiveView;
		try
		{
			using Transaction transaction = new Transaction(document, "Xóa 2D AutoDim");
			transaction.Start();
			List<BuiltInCategory> list = new List<BuiltInCategory>
			{
				BuiltInCategory.OST_Dimensions,
				BuiltInCategory.OST_RebarTags,
				BuiltInCategory.OST_MultiReferenceAnnotations,
				BuiltInCategory.OST_SpotElevations,
				BuiltInCategory.OST_DetailComponents,
				BuiltInCategory.OST_Lines
			};
			List<ElementId> list2 = new List<ElementId>();
			foreach (BuiltInCategory item in list)
			{
				ICollection<ElementId> collection = new FilteredElementCollector(document, activeView.Id).OfCategory(item).WhereElementIsNotElementType().ToElementIds();
				list2.AddRange(collection);
			}
			if (list2.Count > 0)
			{
				document.Delete(list2);
			}
			transaction.Commit();
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Msg_DeleteError2D, ex.Message);
		}
	}

	private List<Rebar> RS4i2hCPUEX(List<FamilyInstance> list_0)
	{
		if (list_0 == null || !list_0.Any())
		{
			return new List<Rebar>();
		}
		View activeView = list_0.First().Document.ActiveView;
		BoundingBoxXYZ boundingBoxXYZ = null;
		foreach (FamilyInstance item in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox(activeView);
			if (boundingBoxXYZ2 != null)
			{
				if (boundingBoxXYZ != null)
				{
					XYZ min = boundingBoxXYZ.Min;
					XYZ max = boundingBoxXYZ.Max;
					boundingBoxXYZ.Min = new XYZ(Math.Min(min.X, boundingBoxXYZ2.Min.X), Math.Min(min.Y, boundingBoxXYZ2.Min.Y), Math.Min(min.Z, boundingBoxXYZ2.Min.Z));
					boundingBoxXYZ.Max = new XYZ(Math.Max(max.X, boundingBoxXYZ2.Max.X), Math.Max(max.Y, boundingBoxXYZ2.Max.Y), Math.Max(max.Z, boundingBoxXYZ2.Max.Z));
				}
				else
				{
					boundingBoxXYZ = new BoundingBoxXYZ
					{
						Min = boundingBoxXYZ2.Min,
						Max = boundingBoxXYZ2.Max
					};
				}
			}
		}
		if (boundingBoxXYZ != null)
		{
			XYZ xYZ = new XYZ(2.0, 2.0, 2.0);
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min - xYZ, boundingBoxXYZ.Max + xYZ));
			return new FilteredElementCollector(list_0.First().Document, activeView.Id).OfCategory(BuiltInCategory.OST_Rebar).WherePasses(filter).WhereElementIsNotElementType()
				.Cast<Rebar>()
				.ToList();
		}
		return new List<Rebar>();
	}

	private List<FamilyInstance> NTGi2whvdjq(Document document_0, View view_0, List<FamilyInstance> list_0)
	{
		HashSet<ElementId> VZ0RyGQNXPJ = new HashSet<ElementId>(list_0.Select((FamilyInstance b) => b.Id));
		List<FamilyInstance> list = new List<FamilyInstance>(list_0);
		Queue<FamilyInstance> queue = new Queue<FamilyInstance>(list_0);
		while (queue.Count > 0)
		{
			FamilyInstance familyInstance = queue.Dequeue();
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			XYZ xYZ = new XYZ(5.0, 5.0, 5.0);
			XYZ xYZ2 = boundingBoxXYZ.Min - xYZ;
			XYZ xYZ3 = boundingBoxXYZ.Max + xYZ;
			if (!(xYZ2.X < xYZ3.X) || xYZ2.Y >= xYZ3.Y || !(xYZ2.Z < xYZ3.Z))
			{
				Log("Warning: Invalid search box for foundation chain detection. Skipping.");
				continue;
			}
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(xYZ2, xYZ3));
			LogicalOrFilter filter2 = new LogicalOrFilter(new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation), new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming));
			List<FamilyInstance> list2 = (from FamilyInstance b in new FilteredElementCollector(document_0, view_0.Id).WherePasses(filter2).WherePasses(filter).WhereElementIsNotElementType()
				where !VZ0RyGQNXPJ.Contains(b.Id)
				select b).ToList();
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)familyInstance).get_BoundingBox(view_0);
			foreach (FamilyInstance item in list2)
			{
				BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item).get_BoundingBox(view_0);
				if (boundingBoxXYZ3 != null && boundingBoxXYZ2 != null)
				{
					double num = (boundingBoxXYZ2.Min.Y + boundingBoxXYZ2.Max.Y) / 2.0;
					double num2 = (boundingBoxXYZ3.Min.Y + boundingBoxXYZ3.Max.Y) / 2.0;
					if (Math.Abs(num - num2) < 2.0)
					{
						VZ0RyGQNXPJ.Add(item.Id);
						list.Add(item);
						queue.Enqueue(item);
					}
				}
			}
		}
		return UOHi2QfJD5F(list, view_0);
	}

	private List<FamilyInstance> UOHi2QfJD5F(List<FamilyInstance> list_0, View view_0)
	{
		return list_0.OrderBy((FamilyInstance b) =>
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)b).get_BoundingBox(view_0);
			return (boundingBoxXYZ == null) ? 0.0 : ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0);
		}).ToList();
	}

	private void F7Hi26Y9hrg(Document document_0, View view_0, List<FamilyInstance> list_0, List<DimensionAnchorPoint> list_1, Element element_0, double double_0, McdMongBangViewModel mcdMongBangViewModel_0 = null)
	{
		if (!list_0.Any() || list_1 == null || !list_1.Any() || !(element_0 is FamilySymbol familySymbol))
		{
			return;
		}
		if (!familySymbol.IsActive)
		{
			familySymbol.Activate();
		}
		HashSet<double> hashSet = new HashSet<double>();
		double num = double.MaxValue;
		double num2 = double.MinValue;
		foreach (FamilyInstance item in list_0)
		{
			Solid solid = qn6i2fhDZqi(item);
			if (!(solid == null))
			{
				H5ci2IV0ggc(solid, view_0, out var _, out var _, out var double_3, out var double_4);
				if (!(double_3 >= num))
				{
					num = double_3;
				}
				if (double_4 > num2)
				{
					num2 = double_4;
				}
			}
		}
		if (num == double.MaxValue || num2 == double.MinValue)
		{
			Log("PlaceBreakLinesForChain: Không lấy được solid từ bất kỳ foundation nào. Bỏ qua.");
			return;
		}
		XYZ origin = view_0.Origin;
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		foreach (DimensionAnchorPoint TKdRyXFVOj7 in list_1)
		{
			if (!TKdRyXFVOj7.IsSupport)
			{
				continue;
			}
			bool flag = false;
			if (!(TKdRyXFVOj7.eE0iS9YmV1u != null))
			{
				if (mcdMongBangViewModel_0 != null && mcdMongBangViewModel_0.IsUseManualGeometry)
				{
					flag = true;
				}
			}
			else
			{
				Element element = document_0.GetElement(TKdRyXFVOj7.eE0iS9YmV1u);
				if (element != null && element.Category != null)
				{
					int num3 = element.Category.Id.bqynAg4Pog4();
					if (num3 == -2001330 || num3 == -2000100)
					{
						flag = true;
					}
				}
			}
			if (!flag || hashSet.Any((double c) => Math.Abs(c - TKdRyXFVOj7.U) < 0.5))
			{
				continue;
			}
			hashSet.Add(TKdRyXFVOj7.U);
			double num4 = 3.2808398950131235;
			if (!(TKdRyXFVOj7.eE0iS9YmV1u != null))
			{
				if (mcdMongBangViewModel_0 != null && mcdMongBangViewModel_0.IsUseManualGeometry && mcdMongBangViewModel_0.ManualItems != null)
				{
					McdMongBangViewModel.kubtUXRSipcY7DW2HyYo kubtUXRSipcY7DW2HyYo = (from i in mcdMongBangViewModel_0.ManualItems
						where i.Type == McdMongBangViewModel.ManualGeometryType.Support
						orderby Math.Abs(i.CenterU - TKdRyXFVOj7.U)
						select i).FirstOrDefault();
					if (kubtUXRSipcY7DW2HyYo != null)
					{
						num4 = kubtUXRSipcY7DW2HyYo.EndU - kubtUXRSipcY7DW2HyYo.StartU + 125.0 / 381.0;
					}
				}
			}
			else
			{
				Element element2 = document_0.GetElement(TKdRyXFVOj7.eE0iS9YmV1u);
				if (element2 != null)
				{
					BoundingBoxXYZ boundingBoxXYZ = element2.get_BoundingBox(view_0);
					if (boundingBoxXYZ != null)
					{
						num4 = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X + 125.0 / 381.0;
					}
				}
			}
			if (num4 < 125.0 / 381.0)
			{
				num4 = 125.0 / 381.0;
			}
			XYZ xyz_ = origin + rightDirection * TKdRyXFVOj7.U + upDirection * (num2 - origin.DotProduct(upDirection) + double_0);
			try
			{
				b59i22JPICk(document_0, view_0, familySymbol, xyz_, num4, bool_0: true, bool_1: true);
			}
			catch (Exception ex)
			{
				Log($"PlaceBreakLine FAILED tại U={TKdRyXFVOj7.U:F2}: {ex.Message}");
			}
		}
		Log($"PlaceBreakLinesForChain: Placed break lines at {hashSet.Count} valid anchor support positions");
	}

	private List<sEyy7CRyT45UVd5p81NC> PR8i2rjVTJ2(Document document_0, FamilyInstance familyInstance_0, View view_0, double double_0, double double_1)
	{
		List<sEyy7CRyT45UVd5p81NC> list = new List<sEyy7CRyT45UVd5p81NC>();
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return list;
			}
			double z = boundingBoxXYZ.Min.Z;
			double z2 = boundingBoxXYZ.Max.Z;
			XYZ xYZ = new XYZ(2.0, 2.0, 20.0);
			XYZ xYZ2 = boundingBoxXYZ.Min - xYZ;
			XYZ xYZ3 = boundingBoxXYZ.Max + xYZ;
			if (!(xYZ2.X < xYZ3.X) || xYZ2.Y >= xYZ3.Y || !(xYZ2.Z < xYZ3.Z))
			{
				Log("Warning: Invalid search box for column search. Skipping foundation.");
				return list;
			}
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(xYZ2, xYZ3));
			ElementMulticategoryFilter filter2 = new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns,
				BuiltInCategory.OST_StructuralFoundation,
				BuiltInCategory.OST_StructuralFraming
			});
			IList<Element> list2 = new FilteredElementCollector(document_0).WherePasses(filter2).WherePasses(filter).WhereElementIsNotElementType()
				.ToElements();
			if (!list2.Any())
			{
				return list;
			}
			XYZ origin = view_0.Origin;
			XYZ rightDirection = view_0.RightDirection;
			Dictionary<double, List<Element>> dictionary = new Dictionary<double, List<Element>>();
			foreach (Element item in list2)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 == null)
				{
					continue;
				}
				double num = double.MaxValue;
				double num2 = double.MinValue;
				XYZ[] array = new XYZ[8]
				{
					boundingBoxXYZ2.Min,
					boundingBoxXYZ2.Max,
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Max.Z),
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Max.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Max.Z)
				};
				for (int i = 0; i < array.Length; i++)
				{
					double num3 = (array[i] - origin).DotProduct(rightDirection);
					if (!(num3 >= num))
					{
						num = num3;
					}
					if (!(num3 <= num2))
					{
						num2 = num3;
					}
				}
				double num4 = (num + num2) / 2.0;
				double num5 = 1.5;
				if (num4 >= double_0 - num5 && num4 <= double_1 + num5)
				{
					double key = Math.Round(num4 * 2.0) / 2.0;
					if (!dictionary.ContainsKey(key))
					{
						dictionary[key] = new List<Element>();
					}
					dictionary[key].Add(item);
				}
			}
			foreach (KeyValuePair<double, List<Element>> item2 in dictionary)
			{
				List<Element> value = item2.Value;
				bool flag = false;
				bool flag2 = false;
				double num6 = 0.0;
				double num7 = 0.0;
				int num8 = 0;
				double num9 = 1.0;
				foreach (Element item3 in value)
				{
					BoundingBoxXYZ boundingBoxXYZ3 = item3.get_BoundingBox((View)null);
					if (boundingBoxXYZ3 == null)
					{
						continue;
					}
					double num10 = double.MaxValue;
					double num11 = double.MinValue;
					XYZ[] array = new XYZ[2] { boundingBoxXYZ3.Min, boundingBoxXYZ3.Max };
					for (int i = 0; i < array.Length; i++)
					{
						double num12 = (array[i] - origin).DotProduct(rightDirection);
						if (!(num12 >= num10))
						{
							num10 = num12;
						}
						if (!(num12 <= num11))
						{
							num11 = num12;
						}
					}
					double num13 = num11 - num10;
					if (!(num13 <= num6))
					{
						num6 = num13;
					}
					double num14 = (num10 + num11) / 2.0;
					num7 += num14;
					num8++;
					if (!(boundingBoxXYZ3.Max.Z <= z2 + num9))
					{
						flag = true;
					}
					if (!(boundingBoxXYZ3.Min.Z >= z - num9))
					{
						flag2 = true;
					}
					Log($"  Column: CenterU={num14:F2}, ZMin={boundingBoxXYZ3.Min.Z * 304.8:F0}mm, ZMax={boundingBoxXYZ3.Max.Z * 304.8:F0}mm => Above={flag}, Below={flag2}");
				}
				double num15 = ((num8 <= 0) ? item2.Key : (num7 / (double)num8));
				if (flag | flag2)
				{
					list.Add(new sEyy7CRyT45UVd5p81NC
					{
						CenterU = num15,
						Width = ((num6 <= 0.0) ? 1.31 : num6),
						HasColumnAbove = flag,
						HasColumnBelow = flag2
					});
					Log($"Added column at U={num15:F2}, Above={flag}, Below={flag2}");
				}
			}
		}
		catch (Exception ex)
		{
			Log("Error in GetAllColumnsInFoundation: " + ex.Message);
		}
		return list;
	}

	private void nFhi2XuYUxA(Document document_0, View view_0, FamilyInstance familyInstance_0, Element element_0, double double_0, bool bool_0)
	{
		if (!(element_0 is FamilySymbol familySymbol))
		{
			return;
		}
		if (!familySymbol.IsActive)
		{
			familySymbol.Activate();
		}
		Solid solid = qn6i2fhDZqi(familyInstance_0);
		if (solid == null)
		{
			return;
		}
		H5ci2IV0ggc(solid, view_0, out var double_1, out var double_2, out var double_3, out var double_4);
		List<sEyy7CRyT45UVd5p81NC> source = Dk4i2ybavNa(document_0, familyInstance_0, view_0, double_1, double_2);
		foreach (sEyy7CRyT45UVd5p81NC item in bool_0 ? source.Where((sEyy7CRyT45UVd5p81NC c) => c.IsLeft) : source.Where((sEyy7CRyT45UVd5p81NC c) => c.IsRight))
		{
			double double_5 = item.Width * 1.2;
			XYZ origin = view_0.Origin;
			XYZ rightDirection = view_0.RightDirection;
			XYZ upDirection = view_0.UpDirection;
			XYZ xyz_ = origin + rightDirection * item.CenterU + upDirection * (double_4 - origin.DotProduct(upDirection) + double_0);
			try
			{
				b59i22JPICk(document_0, view_0, familySymbol, xyz_, double_5, bool_0: true, bool_1: true);
			}
			catch
			{
			}
			XYZ xyz_2 = origin + rightDirection * item.CenterU + upDirection * (double_3 - origin.DotProduct(upDirection) - double_0);
			try
			{
				b59i22JPICk(document_0, view_0, familySymbol, xyz_2, double_5, bool_0: false, bool_1: true);
			}
			catch
			{
			}
		}
	}

	public void kxci20sydQl(Document document_0, View view_0, FamilyInstance familyInstance_0, SpotDimensionType spotDimensionType_0, double double_0)
	{
		Log($"PlaceSpotElevation: Called for Foundation {familyInstance_0.Id}");
		document_0.Regenerate();
		Solid solid = qn6i2fhDZqi(familyInstance_0);
		if (solid == null)
		{
			return;
		}
		List<PlanarFace> list = new List<PlanarFace>();
		foreach (Face face in solid.Faces)
		{
			if (face is PlanarFace planarFace && planarFace.FaceNormal.DotProduct(XYZ.BasisZ) > 0.5)
			{
				list.Add(planarFace);
			}
		}
		if (!list.Any())
		{
			return;
		}
		XYZ origin = view_0.Origin;
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		double num = double.MaxValue;
		double num2 = double.MinValue;
		foreach (PlanarFace item in list)
		{
			foreach (EdgeArray edgeLoop in item.EdgeLoops)
			{
				foreach (Edge item2 in edgeLoop)
				{
					foreach (XYZ item3 in item2.Tessellate())
					{
						double num3 = (item3 - origin).DotProduct(rightDirection);
						if (!(num3 >= num))
						{
							num = num3;
						}
						if (num3 > num2)
						{
							num2 = num3;
						}
					}
				}
			}
		}
		if (!(num <= num2))
		{
			return;
		}
		double num4 = num + double_0;
		XYZ xYZ = origin + rightDirection * num4;
		double num5 = double.MinValue;
		bool flag = false;
		foreach (PlanarFace item4 in list)
		{
			double num6 = double.MaxValue;
			double num7 = double.MinValue;
			foreach (EdgeArray edgeLoop2 in item4.EdgeLoops)
			{
				foreach (Edge item5 in edgeLoop2)
				{
					foreach (XYZ item6 in item5.Tessellate())
					{
						double num8 = (item6 - origin).DotProduct(rightDirection);
						if (!(num8 >= num6))
						{
							num6 = num8;
						}
						if (num8 > num7)
						{
							num7 = num8;
						}
					}
				}
			}
			if (!(num4 >= num6 - 0.1) || !(num4 <= num7 + 0.1))
			{
				continue;
			}
			double num9 = upDirection.DotProduct(item4.FaceNormal);
			if (Math.Abs(num9) > 1E-06)
			{
				double num10 = (item4.Origin - xYZ).DotProduct(item4.FaceNormal) / num9;
				if (num10 > num5)
				{
					num5 = num10;
					flag = true;
				}
			}
		}
		if (!flag)
		{
			double num11 = double.MinValue;
			bool flag2 = false;
			foreach (PlanarFace item7 in list)
			{
				if (item7.Origin.Z > num11)
				{
					num11 = item7.Origin.Z;
					flag2 = true;
				}
			}
			if (!flag2 || Math.Abs(upDirection.Z) <= 1E-06)
			{
				return;
			}
			num5 = (num11 - xYZ.Z) / upDirection.Z;
		}
		XYZ xYZ2 = xYZ + upDirection * num5;
		XYZ xYZ3 = xYZ2 - rightDirection * 0.08202099737532809;
		XYZ xYZ4 = xYZ2 + rightDirection * 0.08202099737532809;
		try
		{
			Line geometryCurve = Line.CreateBound(xYZ3, xYZ4);
			DetailCurve detailCurve = document_0.Create.NewDetailCurve(view_0, geometryCurve);
			GraphicsStyle graphicsStyle = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>");
			if (graphicsStyle != null)
			{
				detailCurve.LineStyle = graphicsStyle;
			}
			document_0.Regenerate();
			double num12 = 250.0 / 381.0;
			XYZ xYZ5 = (xYZ3 + xYZ4) / 2.0;
			XYZ origin2 = xYZ5 + upDirection * num12;
			XYZ bend = xYZ5 + upDirection * (125.0 / 381.0);
			document_0.Create.NewSpotElevation(view_0, detailCurve.GeometryCurve.Reference, origin2, bend, xYZ5, xYZ5, hasLeader: false).DimensionType = spotDimensionType_0;
		}
		catch (Exception ex)
		{
			Log("Failed to place Spot Elevation: " + ex.Message);
		}
	}

	private void b59i22JPICk(Document document_0, View view_0, FamilySymbol familySymbol_0, XYZ xyz_0, double double_0, bool bool_0, bool bool_1)
	{
		FamilyInstance familyInstance = null;
		if (familySymbol_0.Family.FamilyPlacementType != FamilyPlacementType.CurveBasedDetail)
		{
			familyInstance = document_0.Create.NewFamilyInstance(xyz_0, familySymbol_0, view_0);
		}
		else
		{
			XYZ xYZ = (bool_1 ? view_0.RightDirection : view_0.UpDirection);
			XYZ endpoint = xyz_0 - xYZ * (double_0 / 2.0);
			XYZ endpoint2 = xyz_0 + xYZ * (double_0 / 2.0);
			Line line = Line.CreateBound(endpoint, endpoint2);
			familyInstance = document_0.Create.NewFamilyInstance(line, familySymbol_0, view_0);
		}
		if (bool_0 && familyInstance != null)
		{
			Line axis = Line.CreateBound(xyz_0, xyz_0 + view_0.ViewDirection);
			ElementTransformUtils.RotateElement(document_0, familyInstance.Id, axis, Math.PI);
		}
	}

	private Solid qn6i2fhDZqi(FamilyInstance familyInstance_0)
	{
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(options);
		if (geometryElement == null)
		{
			return null;
		}
		return (from s in geometryElement.OfType<Solid>()
			where s.Volume > 0.0
			orderby s.Volume descending
			select s).FirstOrDefault();
	}

	private void H5ci2IV0ggc(Solid solid_0, View view_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = double.MaxValue;
		double_1 = double.MinValue;
		double_3 = double.MinValue;
		double_2 = double.MaxValue;
		XYZ origin = view_0.Origin;
		XYZ rightDirection = view_0.RightDirection;
		foreach (Edge edge in solid_0.Edges)
		{
			foreach (XYZ item in edge.Tessellate())
			{
				double num = (item - origin).DotProduct(rightDirection);
				if (!(num >= double_0))
				{
					double_0 = num;
				}
				if (!(num <= double_1))
				{
					double_1 = num;
				}
				if (!(item.Z <= double_3))
				{
					double_3 = item.Z;
				}
				if (item.Z < double_2)
				{
					double_2 = item.Z;
				}
			}
		}
	}

	private List<sEyy7CRyT45UVd5p81NC> Dk4i2ybavNa(Document document_0, FamilyInstance familyInstance_0, View view_0, double double_0, double double_1)
	{
		List<sEyy7CRyT45UVd5p81NC> list = new List<sEyy7CRyT45UVd5p81NC>();
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return list;
			}
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min - new XYZ(2.0, 2.0, 2.0), boundingBoxXYZ.Max + new XYZ(2.0, 2.0, 2.0)));
			ElementMulticategoryFilter filter2 = new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns,
				BuiltInCategory.OST_StructuralFoundation,
				BuiltInCategory.OST_StructuralFraming
			});
			IList<Element> list2 = new FilteredElementCollector(document_0).WherePasses(filter2).WherePasses(filter).WhereElementIsNotElementType()
				.ToElements();
			if (!list2.Any())
			{
				return list;
			}
			XYZ origin = view_0.Origin;
			XYZ rightDirection = view_0.RightDirection;
			double num = 1.5;
			foreach (Element item in list2)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 == null)
				{
					continue;
				}
				double num2 = double.MaxValue;
				double num3 = double.MinValue;
				XYZ[] array = new XYZ[8]
				{
					boundingBoxXYZ2.Min,
					boundingBoxXYZ2.Max,
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Max.Z),
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Max.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Max.Z)
				};
				for (int i = 0; i < array.Length; i++)
				{
					double num4 = (array[i] - origin).DotProduct(rightDirection);
					if (!(num4 >= num2))
					{
						num2 = num4;
					}
					if (!(num4 <= num3))
					{
						num3 = num4;
					}
				}
				bool flag = !(num3 < double_0 - num) && num2 <= double_0 + num;
				bool flag2 = !(num3 < double_1 - num) && num2 <= double_1 + num;
				if (flag | flag2)
				{
					list.Add(new sEyy7CRyT45UVd5p81NC
					{
						IsLeft = flag,
						IsRight = flag2,
						CenterU = (num2 + num3) / 2.0,
						Width = num3 - num2
					});
				}
			}
		}
		catch (Exception ex)
		{
			Log("Error in GetColumnSideInfos: " + ex.Message);
		}
		return list;
	}

	private void I9Qi2SV5P5g(Document document_0, View view_0, IFoundationRebarClassifier iFoundationRebarClassifier_0, double double_0, GraphicsStyle graphicsStyle_0)
	{
		try
		{
			double double_1 = double_0 / 304.8;
			XYZ rightDirection = view_0.RightDirection;
			XYZ upDirection = view_0.UpDirection;
			List<Rebar> first = iFoundationRebarClassifier_0.cphhBdPiyuy();
			List<Rebar> second = iFoundationRebarClassifier_0.lwqhBtGZ8W5();
			List<Rebar> second2 = iFoundationRebarClassifier_0.G4bhBp61Mmi();
			List<Rebar> second3 = iFoundationRebarClassifier_0.uQahBzFSEPR();
			List<Rebar> second4 = iFoundationRebarClassifier_0.hMShGVoo0Z5();
			List<Rebar> source = first.Concat(second).Concat(second2).Concat(second3)
				.Concat(second4)
				.Distinct()
				.ToList();
			if (!source.Any())
			{
				return;
			}
			HashSet<ElementId> hashSet = (from b in first.Concat(second)
				select b.Id).ToHashSet();
			var list = source.Select((Rebar b) => new
			{
				Bar = b,
				Y = Pfgi2WqBBkn(b, view_0)
			}).ToList();
			double num = list.Min(x => x.Y);
			double num2 = list.Max(x => x.Y);
			double num3 = num2 - num;
			double num4 = (num + num2) / 2.0;
			bool flag = num3 > 25.0 / 762.0;
			foreach (var item in list)
			{
				if (xsQi253BOjh(item.Bar, rightDirection))
				{
					anli2uNxWO2(bool_0: flag ? (item.Y > num4) : hashSet.Contains(item.Bar.Id), document_0: document_0, view_0: view_0, rebar_0: item.Bar, xyz_0: rightDirection, xyz_1: upDirection, double_0: double_1, graphicsStyle_0: graphicsStyle_0);
				}
			}
		}
		catch (Exception ex)
		{
			Log("Error placing symbols: " + ex.Message);
		}
	}

	private double Pfgi2WqBBkn(Rebar rebar_0, View view_0)
	{
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves != null && centerlineCurves.Count > 0)
			{
				XYZ origin = view_0.Origin;
				XYZ upDirection = view_0.UpDirection;
				double num = 0.0;
				double num2 = 0.0;
				foreach (Curve item in centerlineCurves)
				{
					double length = item.Length;
					double num3 = ((item.GetEndPoint(0) + item.GetEndPoint(1)) / 2.0 - origin).DotProduct(upDirection);
					num += num3 * length;
					num2 += length;
				}
				if (num2 > 0.0)
				{
					return num / num2;
				}
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
			if (boundingBoxXYZ != null)
			{
				return (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
			}
		}
		catch
		{
		}
		return 0.0;
	}

	private bool y77i28t6DkS(Rebar rebar_0)
	{
		try
		{
			ElementId hookTypeId = rebar_0.GetHookTypeId(0);
			ElementId hookTypeId2 = rebar_0.GetHookTypeId(1);
			return hookTypeId != ElementId.InvalidElementId || hookTypeId2 != ElementId.InvalidElementId;
		}
		catch
		{
			return false;
		}
	}

	private bool xsQi253BOjh(Rebar rebar_0, XYZ xyz_0)
	{
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves != null && centerlineCurves.Count != 0)
			{
				double num = 0.0;
				double num2 = 0.0;
				foreach (Curve item in centerlineCurves)
				{
					double length = item.Length;
					num += length;
					if (Math.Abs(((item is Line line) ? line.Direction : (item.GetEndPoint(1) - item.GetEndPoint(0)).Normalize()).DotProduct(xyz_0)) > 0.8)
					{
						num2 += length;
					}
				}
				return num2 > num * 0.5;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private void anli2uNxWO2(Document document_0, View view_0, Rebar rebar_0, XYZ xyz_0, XYZ xyz_1, double double_0, bool bool_0, GraphicsStyle graphicsStyle_0)
	{
		try
		{
			if (!bool_0)
			{
				double_0 = 0.0032808398950131233;
			}
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count == 0)
			{
				return;
			}
			List<Curve> list = new List<Curve>();
			List<Curve> list2 = new List<Curve>();
			foreach (Curve item in centerlineCurves)
			{
				if (!(item is Arc))
				{
					if (item is Line)
					{
						XYZ endPoint = item.GetEndPoint(0);
						if (Math.Abs((item.GetEndPoint(1) - endPoint).Normalize().DotProduct(xyz_1)) <= 0.8)
						{
							list.Add(item);
						}
						else
						{
							list2.Add(item);
						}
					}
				}
				else
				{
					list2.Add(item);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			XYZ HX3RyyrFZuF = view_0.Origin;
			var source = (from p in list.SelectMany((Curve c) => new XYZ[2]
				{
					c.GetEndPoint(0),
					c.GetEndPoint(1)
				})
				select new
				{
					Pt = p,
					U = (p - HX3RyyrFZuF).DotProduct(xyz_0)
				} into x
				orderby x.U
				select x).ToList();
			if (!source.Any())
			{
				return;
			}
			XYZ pt = source.First().Pt;
			XYZ pt2 = source.Last().Pt;
			if (!(pt.DistanceTo(pt2) >= 0.1))
			{
				return;
			}
			bool flag = S1mi21tDIV5(pt, list2);
			bool flag2 = S1mi21tDIV5(pt2, list2);
			XYZ xYZ = xyz_0;
			XYZ xYZ2 = ((!bool_0) ? xyz_1 : (-xyz_1));
			double num = 125.0 / 762.0;
			if (!(double_0 >= num))
			{
				double_0 = num;
			}
			if (!flag)
			{
				XYZ xYZ3 = (xYZ + xYZ2).Normalize();
				rh1i2Oxu0DG(document_0, view_0, pt, pt + xYZ3 * double_0, graphicsStyle_0);
			}
			if (!flag2)
			{
				XYZ xYZ4 = (-xYZ + xYZ2).Normalize();
				rh1i2Oxu0DG(document_0, view_0, pt2, pt2 + xYZ4 * double_0, graphicsStyle_0);
			}
			if (!bool_0)
			{
				GraphicsStyle graphicsStyle_1 = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>" || s.Name == "Invisible lines") ?? graphicsStyle_0;
				double num2 = 0.0032808398950131233;
				XYZ xYZ5 = -xyz_1;
				if (!flag)
				{
					rh1i2Oxu0DG(document_0, view_0, pt, pt + xYZ5 * num2, graphicsStyle_1);
				}
				if (!flag2)
				{
					rh1i2Oxu0DG(document_0, view_0, pt2, pt2 + xYZ5 * num2, graphicsStyle_1);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private bool S1mi21tDIV5(XYZ xyz_0, List<Curve> list_0)
	{
		foreach (Curve item in list_0)
		{
			if (item.GetEndPoint(0).DistanceTo(xyz_0) >= 0.01)
			{
				if (!(item.GetEndPoint(1).DistanceTo(xyz_0) >= 0.01))
				{
					return true;
				}
				continue;
			}
			return true;
		}
		return false;
	}

	private void fhhi27Lvq7F(Document document_0, View view_0, Rebar rebar_0, XYZ xyz_0, double double_0)
	{
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves == null)
			{
				return;
			}
			List<XYZ> list = new List<XYZ>();
			if (centerlineCurves.Count > 0)
			{
				list.Add(centerlineCurves.First().GetEndPoint(0));
				list.Add(centerlineCurves.Last().GetEndPoint(1));
			}
			foreach (XYZ item in list)
			{
				XYZ xyz_1 = item - xyz_0 * (double_0 / 2.0);
				XYZ xyz_2 = item + xyz_0 * (double_0 / 2.0);
				rh1i2Oxu0DG(document_0, view_0, xyz_1, xyz_2);
			}
		}
		catch (Exception)
		{
		}
	}

	private void rh1i2Oxu0DG(Document document_0, View view_0, XYZ xyz_0, XYZ xyz_1, GraphicsStyle graphicsStyle_0 = null)
	{
		try
		{
			if (!xyz_0.IsAlmostEqualTo(xyz_1))
			{
				Line geometryCurve = Line.CreateBound(xyz_0, xyz_1);
				DetailCurve detailCurve = document_0.Create.NewDetailCurve(view_0, geometryCurve);
				if (graphicsStyle_0 != null)
				{
					detailCurve.LineStyle = graphicsStyle_0;
				}
			}
		}
		catch
		{
		}
	}

	private List<FamilyInstance> Eb2i2qmPXpc(Document document_0, View view_0)
	{
		List<FamilyInstance> list = new List<FamilyInstance>();
		try
		{
			FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().OfClass(typeof(FamilyInstance));
			XYZ rightDirection = view_0.RightDirection;
			foreach (FamilyInstance item in filteredElementCollector)
			{
				if (item.Location is LocationCurve { Curve: Line curve } && Math.Abs(curve.Direction.DotProduct(rightDirection)) > 0.8)
				{
					list.Add(item);
				}
			}
			_ = view_0.Origin;
			list = list.OrderBy((FamilyInstance b) => ((Element)b).get_BoundingBox(view_0)?.Min.X ?? 0.0).ToList();
		}
		catch (Exception ex)
		{
			Log("Error Collecting Foundations: " + ex.Message);
		}
		return list;
	}

	private double Pwxi2gNCH7D(View view_0, XYZ xyz_0)
	{
		return (xyz_0 - view_0.Origin).DotProduct(view_0.RightDirection);
	}

	private Reference Y37i2a1S1cW(Element element_0, View view_0, double double_0, double double_1 = 1.0)
	{
		if (element_0 != null)
		{
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = true
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement == null)
			{
				return null;
			}
			Reference result = null;
			double num = double.MaxValue;
			XYZ rightDirection = view_0.RightDirection;
			{
				foreach (GeometryObject item in geometryElement)
				{
					if (!(item is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(rightDirection)) > 0.8)
						{
							double num2 = Math.Abs(g71i24o8uGK(view_0, planarFace) - double_0);
							if (num2 < double_1 && num2 < num)
							{
								num = num2;
								result = planarFace.Reference;
							}
						}
					}
				}
				return result;
			}
		}
		return null;
	}

	private Reference xd3i2KdoopF(Document document_0, View view_0, double double_0)
	{
		try
		{
			XYZ xYZ = view_0.Origin + view_0.RightDirection * double_0;
			double num = 1.0 / 381.0;
			XYZ endpoint = xYZ + view_0.UpDirection * num;
			Line geometryCurve = Line.CreateBound(xYZ, endpoint);
			DetailCurve detailCurve = document_0.Create.NewDetailCurve(view_0, geometryCurve);
			GraphicsStyle graphicsStyle = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>" || s.Name == "Invisible lines");
			if (graphicsStyle != null)
			{
				detailCurve.LineStyle = graphicsStyle;
			}
			return detailCurve.GeometryCurve.Reference;
		}
		catch (Exception ex)
		{
			Log($"Failed to create invisible line at U={double_0}: {ex.Message}");
			return null;
		}
	}

	private ElementId xt7i2EOOM4l(Document document_0, View view_0, double double_0, List<FamilyInstance> list_0)
	{
		FamilyInstance familyInstance = list_0.FirstOrDefault();
		if (familyInstance != null)
		{
			ElementId elementId = er8i2oFZVjX(document_0, view_0, familyInstance, double_0);
			if (elementId != ElementId.InvalidElementId)
			{
				return elementId;
			}
		}
		new Outline(new XYZ(double_0 - 1.0, -100.0, -100.0), new XYZ(double_0 + 1.0, 100.0, 100.0));
		ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
		{
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_Columns,
			BuiltInCategory.OST_StructuralFoundation,
			BuiltInCategory.OST_StructuralFraming
		});
		foreach (Element item in new FilteredElementCollector(document_0, view_0.Id).WherePasses(filter).WhereElementIsNotElementType().ToElements())
		{
			BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox(view_0);
			if (boundingBoxXYZ != null && double_0 >= boundingBoxXYZ.Min.X - 1.0 && !(double_0 > boundingBoxXYZ.Max.X + 1.0))
			{
				return item.Id;
			}
		}
		return ElementId.InvalidElementId;
	}

	private double g71i24o8uGK(View view_0, PlanarFace planarFace_0)
	{
		try
		{
			Mesh mesh = planarFace_0.Triangulate();
			if (mesh != null && mesh.Vertices.Count > 0)
			{
				return Pwxi2gNCH7D(view_0, mesh.Vertices[0]);
			}
		}
		catch
		{
		}
		return Pwxi2gNCH7D(view_0, planarFace_0.Origin);
	}

	private ElementId er8i2oFZVjX(Document document_0, View view_0, FamilyInstance familyInstance_0, double double_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(view_0);
			if (boundingBoxXYZ != null)
			{
				double num = 1.0;
				double x = double_0 - num;
				double x2 = double_0 + num;
				double y = boundingBoxXYZ.Min.Y + num;
				double y2 = boundingBoxXYZ.Min.Y - 5.0;
				double z = boundingBoxXYZ.Min.Z - num;
				new BoundingBoxIntersectsFilter(new Outline(maximumPoint: new XYZ(x2, y, boundingBoxXYZ.Max.Z + num), minimumPoint: new XYZ(x, y2, z)));
				_ = view_0.Origin + view_0.RightDirection * double_0;
				if (((Element)familyInstance_0).get_BoundingBox((View)null) == null)
				{
					return ElementId.InvalidElementId;
				}
				LogicalOrFilter filter = new LogicalOrFilter(new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation), new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming));
				foreach (Element item in new FilteredElementCollector(document_0, view_0.Id).WherePasses(filter).WhereElementIsNotElementType().ToElements())
				{
					BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox(view_0);
					if (boundingBoxXYZ2 != null && double_0 >= boundingBoxXYZ2.Min.X - num && double_0 <= boundingBoxXYZ2.Max.X + num && !(boundingBoxXYZ2.Max.Y > boundingBoxXYZ.Min.Y + 2.0))
					{
						return item.Id;
					}
				}
				return ElementId.InvalidElementId;
			}
			return ElementId.InvalidElementId;
		}
		catch
		{
			return ElementId.InvalidElementId;
		}
	}

	private ElementId eG6i2kOX0BA(Document document_0, View view_0, FamilyInstance familyInstance_0, double double_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(view_0);
			if (boundingBoxXYZ == null)
			{
				return ElementId.InvalidElementId;
			}
			double num = 1.0;
			ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns,
				BuiltInCategory.OST_StructuralFoundation,
				BuiltInCategory.OST_StructuralFraming
			});
			foreach (Element item in new FilteredElementCollector(document_0, view_0.Id).WherePasses(filter).WhereElementIsNotElementType().ToElements())
			{
				BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox(view_0);
				if (boundingBoxXYZ2 != null && double_0 >= boundingBoxXYZ2.Min.X - num && !(double_0 > boundingBoxXYZ2.Max.X + num) && ((!(boundingBoxXYZ2.Min.Y > boundingBoxXYZ.Max.Y) && boundingBoxXYZ2.Max.Y >= boundingBoxXYZ.Min.Y) || !(boundingBoxXYZ2.Max.Y > boundingBoxXYZ.Min.Y + 5.0) || boundingBoxXYZ2.Min.Y >= boundingBoxXYZ.Max.Y - 5.0))
				{
					return item.Id;
				}
			}
			return ElementId.InvalidElementId;
		}
		catch
		{
			return ElementId.InvalidElementId;
		}
	}

	internal static bool z7GV8qQsF073hQOKDUPK()
	{
		return eocuJUQsAQZIfxyjsWhE == null;
	}
}
