using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class AutoDimRebarMcdService
{
	public class UEAQUXPibnVFUv4QvWrg
	{
		[CompilerGenerated]
		private bool ECFPivTZJf3;

		[CompilerGenerated]
		private bool q8SPiBrJekj;

		[CompilerGenerated]
		private double PLqPiGtxXaL;

		[CompilerGenerated]
		private double u7CPihBOvqP;

		[CompilerGenerated]
		private double IZcPiwfPpp6;

		[CompilerGenerated]
		private double rk9PiQTs326;

		[CompilerGenerated]
		private bool w39Pi690QsA;

		[CompilerGenerated]
		private bool UTVPir24ElW;

		[CompilerGenerated]
		private double? CXDPiXUnKvj;

		[CompilerGenerated]
		private double? sMyPi0cRZVi;

		internal static object cVSuea0sxmYPAqbU4V6E;

		public bool IsLeft
		{
			[CompilerGenerated]
			get
			{
				return ECFPivTZJf3;
			}
			[CompilerGenerated]
			set
			{
				ECFPivTZJf3 = value;
			}
		}

		public bool IsRight
		{
			[CompilerGenerated]
			get
			{
				return q8SPiBrJekj;
			}
			[CompilerGenerated]
			set
			{
				q8SPiBrJekj = value;
			}
		}

		public double CenterU
		{
			[CompilerGenerated]
			get
			{
				return PLqPiGtxXaL;
			}
			[CompilerGenerated]
			set
			{
				PLqPiGtxXaL = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return u7CPihBOvqP;
			}
			[CompilerGenerated]
			set
			{
				u7CPihBOvqP = value;
			}
		}

		public double ColZMin
		{
			[CompilerGenerated]
			get
			{
				return IZcPiwfPpp6;
			}
			[CompilerGenerated]
			set
			{
				IZcPiwfPpp6 = value;
			}
		}

		public double ColZMax
		{
			[CompilerGenerated]
			get
			{
				return rk9PiQTs326;
			}
			[CompilerGenerated]
			set
			{
				rk9PiQTs326 = value;
			}
		}

		public bool HasColumnAbove
		{
			[CompilerGenerated]
			get
			{
				return w39Pi690QsA;
			}
			[CompilerGenerated]
			set
			{
				w39Pi690QsA = value;
			}
		}

		public bool HasColumnBelow
		{
			[CompilerGenerated]
			get
			{
				return UTVPir24ElW;
			}
			[CompilerGenerated]
			set
			{
				UTVPir24ElW = value;
			}
		}

		public double? CenterUTop
		{
			[CompilerGenerated]
			get
			{
				return CXDPiXUnKvj;
			}
			[CompilerGenerated]
			set
			{
				CXDPiXUnKvj = value;
			}
		}

		public double? CenterUBot
		{
			[CompilerGenerated]
			get
			{
				return sMyPi0cRZVi;
			}
			[CompilerGenerated]
			set
			{
				sMyPi0cRZVi = value;
			}
		}

		internal static bool prq3bf0smhqbK1hqXSwZ()
		{
			return cVSuea0sxmYPAqbU4V6E == null;
		}
	}

	private readonly McdRebarAnalyzer EJdUu2iWfO7;

	private readonly McdDimensionCreator KUIUufwnSnn;

	private readonly McdRebarTagCreator jBGUuIWmJpk;

	private readonly McdBeamSectionCreator vcPUuy8FHb3;

	internal static object eKOyFFwhWTHQFO35yM4g;

	public AutoDimRebarMcdService()
	{
		EJdUu2iWfO7 = new McdRebarAnalyzer();
		KUIUufwnSnn = new McdDimensionCreator();
		jBGUuIWmJpk = new McdRebarTagCreator();
		vcPUuy8FHb3 = new McdBeamSectionCreator(Log);
	}

	private static void eDBUuHKsx8r(string string_0)
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "auto_dim_mcd.log");
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.AppendAllText(path, $"[{DateTime.Now:HH:mm:ss}] {string_0}\n");
		}
		catch
		{
		}
	}

	public void XCpUuUHBy3J(UIDocument uidocument_0, AutoDimRebarMcdViewModel autoDimRebarMcdViewModel_0)
	{
		Document document = uidocument_0.Document;
		Log($"Service Execute Started. SelectedTabIndex: {autoDimRebarMcdViewModel_0.SelectedTabIndex} [BUILD_CHECK_V2]");
		List<FamilyInstance> selectedBeams = autoDimRebarMcdViewModel_0.SelectedBeams;
		if (selectedBeams != null && selectedBeams.Any())
		{
			Log($"Beams Selected: {selectedBeams.Count}");
			View zOyPiAKV6Yg = autoDimRebarMcdViewModel_0.TargetView ?? document.ActiveView;
			Log($"Target View: {zOyPiAKV6Yg.Name} (Type: {zOyPiAKV6Yg.ViewType})");
			if (zOyPiAKV6Yg.ViewType == ViewType.Section || zOyPiAKV6Yg.ViewType == ViewType.Detail || zOyPiAKV6Yg.ViewType == ViewType.Elevation)
			{
				selectedBeams = fWhUul8dkYw(selectedBeams, zOyPiAKV6Yg);
				if (autoDimRebarMcdViewModel_0.SelectedTabIndex == 2)
				{
					autoDimRebarMcdViewModel_0.IsCreateMcnWithTag = true;
				}
				using (Transaction transaction = new Transaction(document, "Auto Dim Facade Beam Chain"))
				{
					FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
					failureHandlingOptions.SetFailuresPreprocessor(new DimensionFailurePreprocessor());
					transaction.SetFailureHandlingOptions(failureHandlingOptions);
					transaction.Start();
					if (autoDimRebarMcdViewModel_0.OverrideMcdScale > 0)
					{
						BeamSectionHelper.lBwUSZsvVk8(document, zOyPiAKV6Yg, autoDimRebarMcdViewModel_0.OverrideMcdScale);
						document.Regenerate();
					}
					if (autoDimRebarMcdViewModel_0.SelectedMcdViewportType != null && autoDimRebarMcdViewModel_0.SelectedMcdViewportType.Element != null)
					{
						Viewport viewport = new FilteredElementCollector(document).OfClass(typeof(Viewport)).Cast<Viewport>().FirstOrDefault((Viewport x) => x.ViewId == zOyPiAKV6Yg.Id);
						if (viewport != null)
						{
							try
							{
								viewport.ChangeTypeId(autoDimRebarMcdViewModel_0.SelectedMcdViewportType.Element.Id);
							}
							catch
							{
							}
						}
					}
					try
					{
						List<FamilyInstance> list = J0BUue2HKDw(document, zOyPiAKV6Yg, selectedBeams);
						Log($"Chain Expansion: Selected {selectedBeams.Count} -> Full Chain {list.Count}");
						List<Rebar> list2 = kEFUuiqbDE8(list, zOyPiAKV6Yg);
						Log($"Total Rebars found in {list.Count} hosts: {list2.Count}");
						((IMcdRebarAnalyzer)EJdUu2iWfO7).pJFhBYxC9kg(document, zOyPiAKV6Yg, list, list2);
						Log($"[DEBUG CLASSIFICATION] MainTop={((IMcdRebarAnalyzer)EJdUu2iWfO7).cphhBdPiyuy().Count}, MainBottom={((IMcdRebarAnalyzer)EJdUu2iWfO7).G4bhBp61Mmi().Count}, ExtraTop={((IMcdRebarAnalyzer)EJdUu2iWfO7).lwqhBtGZ8W5().Count}, ExtraBottom={((IMcdRebarAnalyzer)EJdUu2iWfO7).uQahBzFSEPR().Count}, SideBars={((IMcdRebarAnalyzer)EJdUu2iWfO7).hMShGVoo0Z5().Count}, Stirrups={((IMcdRebarAnalyzer)EJdUu2iWfO7).YB8hGnRZGGE().Count}");
						List<SupportAnchorPoint> list7;
						if (!autoDimRebarMcdViewModel_0.IsUseManualGeometry || autoDimRebarMcdViewModel_0.ManualItems == null || autoDimRebarMcdViewModel_0.ManualItems.Count <= 0)
						{
							if (autoDimRebarMcdViewModel_0.FilteredAnchors == null || autoDimRebarMcdViewModel_0.FilteredAnchors.Count <= 0)
							{
								List<SupportAnchorPoint> list3 = (autoDimRebarMcdViewModel_0.IsSupportColumn ? BeamSupportDetector.kmXUqNUD8IB(document, zOyPiAKV6Yg, selectedBeams, Log) : new List<SupportAnchorPoint>());
								List<SupportAnchorPoint> list4 = ((!autoDimRebarMcdViewModel_0.IsSupportBeam) ? new List<SupportAnchorPoint>() : BeamSupportDetector.BrRUqyxOtpT(document, zOyPiAKV6Yg, selectedBeams, Log));
								List<ElementId> list_ = autoDimRebarMcdViewModel_0.FoundationTypes?.Where((SelectableFamilyItem x) => x.IsSelected).Select((SelectableFamilyItem x) => x.FamilyId).ToList();
								List<SupportAnchorPoint> list5 = ((!autoDimRebarMcdViewModel_0.IsSupportFoundation) ? new List<SupportAnchorPoint>() : BeamSupportDetector.v4iUqccU378(document, zOyPiAKV6Yg, selectedBeams, Log, list_));
								List<SupportAnchorPoint> list6 = list3.ToList();
								foreach (SupportAnchorPoint W4nPeHl1GN7 in list4)
								{
									if (!list6.Any((SupportAnchorPoint ca) => Math.Abs(ca.U - W4nPeHl1GN7.U) < 0.5))
									{
										list6.Add(W4nPeHl1GN7);
									}
								}
								foreach (SupportAnchorPoint eEtPeLWUOUE in list5)
								{
									if (!list6.Any((SupportAnchorPoint ca) => Math.Abs(ca.U - eEtPeLWUOUE.U) < 0.5))
									{
										list6.Add(eEtPeLWUOUE);
									}
								}
								BoundingBoxXYZ boundingBoxXYZ = BeamSupportDetector.tt6UqJ1sEAZ(selectedBeams, zOyPiAKV6Yg);
								if (boundingBoxXYZ != null)
								{
									double Le3PeeONTQW = boundingBoxXYZ.Min.X;
									double jFSPelo2WM7 = boundingBoxXYZ.Max.X;
									if (!list6.Any((SupportAnchorPoint a) => Math.Abs(a.U - Le3PeeONTQW) < 0.3))
									{
										FamilyInstance element_ = selectedBeams.FirstOrDefault();
										Reference reference = e3nUuhNNQv9(element_, zOyPiAKV6Yg, Le3PeeONTQW);
										if (reference == null)
										{
											reference = UuIUuwvKkpm(document, zOyPiAKV6Yg, Le3PeeONTQW, selectedBeams);
										}
										list6.Add(new SupportAnchorPoint
										{
											U = Le3PeeONTQW,
											Reference = reference,
											fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(zOyPiAKV6Yg, new XYZ(Le3PeeONTQW, 0.0, 0.0)),
											IsSupport = false
										});
									}
									if (!list6.Any((SupportAnchorPoint a) => Math.Abs(a.U - jFSPelo2WM7) < 0.3))
									{
										FamilyInstance element_2 = selectedBeams.LastOrDefault();
										Reference reference2 = e3nUuhNNQv9(element_2, zOyPiAKV6Yg, jFSPelo2WM7);
										if (reference2 == null)
										{
											reference2 = UuIUuwvKkpm(document, zOyPiAKV6Yg, jFSPelo2WM7, selectedBeams);
										}
										list6.Add(new SupportAnchorPoint
										{
											U = jFSPelo2WM7,
											Reference = reference2,
											fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(zOyPiAKV6Yg, new XYZ(jFSPelo2WM7, 0.0, 0.0)),
											IsSupport = false
										});
									}
								}
								list7 = list6.OrderBy((SupportAnchorPoint a) => a.U).ToList();
								Log($"Using Combined Logic. Columns: {list3.Count}, Beams: {list4.Count}, Foundations: {list5.Count}, Total: {list7.Count} anchors.");
							}
							else
							{
								list7 = autoDimRebarMcdViewModel_0.FilteredAnchors;
								Log($"Using PRE-FILTERED anchors from FilterSupports: {list7.Count} anchors.");
								eDBUuHKsx8r("=== SERVICE: USING PRE-FILTERED ANCHORS ===");
								eDBUuHKsx8r($"FilteredAnchors.Count = {list7.Count}");
								using List<SupportAnchorPoint>.Enumerator enumerator = list7.GetEnumerator();
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
								object obj2;
								for (; enumerator.MoveNext(); defaultInterpolatedStringHandler.AppendFormatted((string?)obj2), eDBUuHKsx8r(defaultInterpolatedStringHandler.ToStringAndClear()))
								{
									SupportAnchorPoint current = enumerator.Current;
									defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 3);
									defaultInterpolatedStringHandler.AppendLiteral("  U=");
									defaultInterpolatedStringHandler.AppendFormatted(current.U, "F2");
									defaultInterpolatedStringHandler.AppendLiteral(", IsSupport=");
									defaultInterpolatedStringHandler.AppendFormatted(current.IsSupport);
									defaultInterpolatedStringHandler.AppendLiteral(", HostId=");
									ElementId zwYUqxkfXqh = current.zwYUqxkfXqh;
									if ((object)zwYUqxkfXqh == null)
									{
										obj2 = null;
									}
									else
									{
										obj2 = zwYUqxkfXqh.Value.ToString();
										if (obj2 != null)
										{
											continue;
										}
									}
									obj2 = "NULL";
								}
							}
						}
						else
						{
							Log($"Using MANUAL GEOMETRY Mode with {autoDimRebarMcdViewModel_0.ManualItems.Count} items.");
							list7 = new List<SupportAnchorPoint>();
							foreach (AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh RwDPeVoPibP in autoDimRebarMcdViewModel_0.ManualItems)
							{
								List<FamilyInstance> source = list.Where((FamilyInstance b) =>
								{
									BoundingBoxXYZ boundingBoxXYZ3 = ((Element)b).get_BoundingBox(zOyPiAKV6Yg);
									if (boundingBoxXYZ3 == null)
									{
										return false;
									}
									double num = Math.Min(boundingBoxXYZ3.Min.X, boundingBoxXYZ3.Max.X);
									double num2 = Math.Max(boundingBoxXYZ3.Min.X, boundingBoxXYZ3.Max.X);
									return !(RwDPeVoPibP.CenterU < num - 5.0) && RwDPeVoPibP.CenterU <= num2 + 5.0;
								}).ToList();
								ElementId elementId = null;
								if (source.Any())
								{
									FamilyInstance familyInstance = source.First();
									elementId = familyInstance.Id;
									if (RwDPeVoPibP.Type == AutoDimRebarMcdViewModel.ManualGeometryType.Support)
									{
										ElementId elementId2 = eGEUurBgwLy(document, zOyPiAKV6Yg, familyInstance, RwDPeVoPibP.CenterU);
										if (!(elementId2 != ElementId.InvalidElementId))
										{
											ElementId elementId3 = CuwUuXYRdEG(document, zOyPiAKV6Yg, familyInstance, RwDPeVoPibP.CenterU);
											if (elementId3 != ElementId.InvalidElementId)
											{
												elementId = elementId3;
											}
										}
										else
										{
											elementId = elementId2;
										}
									}
								}
								Reference reference3 = null;
								ElementId elementId4 = elementId;
								if (elementId4 != null)
								{
									Element element = document.GetElement(elementId4);
									reference3 = e3nUuhNNQv9(element, zOyPiAKV6Yg, RwDPeVoPibP.StartU, 1.0 / 508.0);
								}
								if (reference3 == null && RwDPeVoPibP.Type == AutoDimRebarMcdViewModel.ManualGeometryType.Support)
								{
									ElementId elementId5 = tNmUuQKRWm3(document, zOyPiAKV6Yg, RwDPeVoPibP.StartU, selectedBeams);
									if (elementId5 != ElementId.InvalidElementId)
									{
										elementId4 = elementId5;
										reference3 = e3nUuhNNQv9(document.GetElement(elementId5), zOyPiAKV6Yg, RwDPeVoPibP.StartU, 1.0 / 508.0);
									}
								}
								if (reference3 == null)
								{
									reference3 = UuIUuwvKkpm(document, zOyPiAKV6Yg, RwDPeVoPibP.StartU, selectedBeams);
									Log($"Created Invisible Detail Line for Start Anchor at U={RwDPeVoPibP.StartU:F2}");
								}
								list7.Add(new SupportAnchorPoint
								{
									U = RwDPeVoPibP.StartU,
									IsSupport = true,
									zwYUqxkfXqh = elementId4,
									Reference = reference3
								});
								Reference reference4 = null;
								ElementId elementId6 = elementId;
								if (elementId6 != null)
								{
									Element element2 = document.GetElement(elementId6);
									reference4 = e3nUuhNNQv9(element2, zOyPiAKV6Yg, RwDPeVoPibP.EndU, 1.0 / 508.0);
								}
								if (reference4 == null && RwDPeVoPibP.Type == AutoDimRebarMcdViewModel.ManualGeometryType.Support)
								{
									ElementId elementId7 = tNmUuQKRWm3(document, zOyPiAKV6Yg, RwDPeVoPibP.EndU, selectedBeams);
									if (elementId7 != ElementId.InvalidElementId)
									{
										elementId6 = elementId7;
										reference4 = e3nUuhNNQv9(document.GetElement(elementId7), zOyPiAKV6Yg, RwDPeVoPibP.EndU, 1.0 / 508.0);
									}
								}
								if (reference4 == null)
								{
									reference4 = UuIUuwvKkpm(document, zOyPiAKV6Yg, RwDPeVoPibP.EndU, selectedBeams);
									Log($"Created Invisible Detail Line for End Anchor at U={RwDPeVoPibP.EndU:F2}");
								}
								list7.Add(new SupportAnchorPoint
								{
									U = RwDPeVoPibP.EndU,
									IsSupport = true,
									zwYUqxkfXqh = elementId6,
									Reference = reference4
								});
							}
							list7 = list7.OrderBy((SupportAnchorPoint a) => a.U).Aggregate(new List<SupportAnchorPoint>(), (List<SupportAnchorPoint> acc, SupportAnchorPoint a) =>
							{
								if (acc.Count != 0)
								{
									SupportAnchorPoint supportAnchorPoint3 = acc.Last();
									if (Math.Abs(supportAnchorPoint3.U - a.U) >= 0.005)
									{
										acc.Add(a);
									}
									else
									{
										if (supportAnchorPoint3.Reference == null && a.Reference != null)
										{
											supportAnchorPoint3.Reference = a.Reference;
										}
										if (supportAnchorPoint3.zwYUqxkfXqh == null && a.zwYUqxkfXqh != null)
										{
											supportAnchorPoint3.zwYUqxkfXqh = a.zwYUqxkfXqh;
										}
									}
								}
								else
								{
									acc.Add(a);
								}
								return acc;
							});
							Log($"Generated {list7.Count} Manual Edge Anchors (Deduplicated).");
							autoDimRebarMcdViewModel_0.FilteredAnchors = list7;
						}
						HashSet<ElementId> lBoPipoina5 = autoDimRebarMcdViewModel_0.SelectedSupportIds ?? new HashSet<ElementId>();
						Log("=== SELECTION DEBUG ===");
						Log($"SelectedSupportIds count: {lBoPipoina5.Count}");
						using (HashSet<ElementId>.Enumerator enumerator3 = lBoPipoina5.GetEnumerator())
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2;
							object obj3;
							for (; enumerator3.MoveNext(); defaultInterpolatedStringHandler2.AppendFormatted((string?)obj3), Log(defaultInterpolatedStringHandler2.ToStringAndClear()))
							{
								ElementId current2 = enumerator3.Current;
								Element element3 = document.GetElement(current2);
								defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(24, 2);
								defaultInterpolatedStringHandler2.AppendLiteral("  Selected ID: ");
								defaultInterpolatedStringHandler2.AppendFormatted(current2.Value);
								defaultInterpolatedStringHandler2.AppendLiteral(" - Name: ");
								if (element3 != null)
								{
									obj3 = element3.Name;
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
						Log($"Anchors before filter: {list7.Count}");
						using (IEnumerator<SupportAnchorPoint> enumerator4 = list7.Where((SupportAnchorPoint x) => x.IsSupport).GetEnumerator())
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3;
							object obj4;
							for (; enumerator4.MoveNext(); defaultInterpolatedStringHandler3.AppendFormatted((string?)obj4), Log(defaultInterpolatedStringHandler3.ToStringAndClear()))
							{
								SupportAnchorPoint current3 = enumerator4.Current;
								defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(32, 3);
								defaultInterpolatedStringHandler3.AppendLiteral("  Anchor U=");
								defaultInterpolatedStringHandler3.AppendFormatted(current3.U, "F2");
								defaultInterpolatedStringHandler3.AppendLiteral(", IsSupport=");
								defaultInterpolatedStringHandler3.AppendFormatted(current3.IsSupport);
								defaultInterpolatedStringHandler3.AppendLiteral(", HostId=");
								ElementId zwYUqxkfXqh2 = current3.zwYUqxkfXqh;
								if ((object)zwYUqxkfXqh2 == null)
								{
									obj4 = null;
								}
								else
								{
									obj4 = zwYUqxkfXqh2.Value.ToString();
									if (obj4 != null)
									{
										continue;
									}
								}
								obj4 = "NULL";
							}
						}
						if (autoDimRebarMcdViewModel_0.IsUseManualGeometry || lBoPipoina5.Count <= 0)
						{
							Log($"No selection filter - using ALL {list7.Count} anchors.");
						}
						else
						{
							Log($"Applying INCLUDE filter: {lBoPipoina5.Count} supports selected.");
							using (List<SupportAnchorPoint>.Enumerator enumerator = list7.GetEnumerator())
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4;
								object obj5;
								bool value;
								for (; enumerator.MoveNext(); defaultInterpolatedStringHandler4.AppendFormatted((string?)obj5), defaultInterpolatedStringHandler4.AppendLiteral(", KEEP="), defaultInterpolatedStringHandler4.AppendFormatted(value), Log(defaultInterpolatedStringHandler4.ToStringAndClear()))
								{
									SupportAnchorPoint current4 = enumerator.Current;
									value = !current4.IsSupport || (current4.zwYUqxkfXqh != null && lBoPipoina5.Contains(current4.zwYUqxkfXqh));
									defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(39, 4);
									defaultInterpolatedStringHandler4.AppendLiteral("  Anchor U=");
									defaultInterpolatedStringHandler4.AppendFormatted(current4.U, "F2");
									defaultInterpolatedStringHandler4.AppendLiteral(", IsSupport=");
									defaultInterpolatedStringHandler4.AppendFormatted(current4.IsSupport);
									defaultInterpolatedStringHandler4.AppendLiteral(", HostId=");
									ElementId zwYUqxkfXqh3 = current4.zwYUqxkfXqh;
									if ((object)zwYUqxkfXqh3 != null)
									{
										obj5 = zwYUqxkfXqh3.Value.ToString();
										if (obj5 != null)
										{
											continue;
										}
									}
									else
									{
										obj5 = null;
									}
									obj5 = "NULL";
								}
							}
							list7 = list7.Where((SupportAnchorPoint a) =>
							{
								if (!a.IsSupport)
								{
									return true;
								}
								return a.zwYUqxkfXqh != null && lBoPipoina5.Contains(a.zwYUqxkfXqh);
							}).ToList();
							Log($"Anchors after filter: {list7.Count}");
							Log("Remaining anchor positions: " + string.Join(", ", list7.Select((SupportAnchorPoint a) => $"U={a.U:F2}")));
						}
						Log("=== END SELECTION DEBUG ===");
						list7 = (autoDimRebarMcdViewModel_0.FilteredAnchors = TRhUu0gxtCq(document, zOyPiAKV6Yg, selectedBeams, list7));
						List<SupportAnchorPoint> list9 = BeamSupportDetector.Hu1UqT6E99r(document, zOyPiAKV6Yg, selectedBeams);
						eDBUuHKsx8r("=== CENTER ANCHORS ===");
						eDBUuHKsx8r($"CenterAnchors count: {list9.Count}");
						using (List<SupportAnchorPoint>.Enumerator enumerator = list9.GetEnumerator())
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5;
							object obj6;
							for (; enumerator.MoveNext(); defaultInterpolatedStringHandler5.AppendFormatted((string?)obj6), eDBUuHKsx8r(defaultInterpolatedStringHandler5.ToStringAndClear()))
							{
								SupportAnchorPoint current5 = enumerator.Current;
								defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(25, 3);
								defaultInterpolatedStringHandler5.AppendLiteral("  U=");
								defaultInterpolatedStringHandler5.AppendFormatted(current5.U, "F2");
								defaultInterpolatedStringHandler5.AppendLiteral(", IsSupport=");
								defaultInterpolatedStringHandler5.AppendFormatted(current5.IsSupport);
								defaultInterpolatedStringHandler5.AppendLiteral(", HostId=");
								ElementId zwYUqxkfXqh4 = current5.zwYUqxkfXqh;
								if ((object)zwYUqxkfXqh4 != null)
								{
									obj6 = zwYUqxkfXqh4.Value.ToString();
									if (obj6 != null)
									{
										continue;
									}
								}
								else
								{
									obj6 = null;
								}
								obj6 = "NULL";
							}
						}
						if (!autoDimRebarMcdViewModel_0.IsUseManualGeometry && lBoPipoina5.Count > 0)
						{
							eDBUuHKsx8r("SelectedSupportIds for filter: " + string.Join(",", lBoPipoina5.Select((ElementId x) => x.Value)));
							list9 = list9.Where((SupportAnchorPoint a) =>
							{
								if (!a.IsSupport)
								{
									return true;
								}
								return a.zwYUqxkfXqh != null && lBoPipoina5.Contains(a.zwYUqxkfXqh);
							}).ToList();
							Log($"CenterAnchors after filter: {list9.Count}");
							eDBUuHKsx8r($"CenterAnchors after filter: {list9.Count}");
						}
						List<SupportAnchorPoint> list10 = new List<SupportAnchorPoint>();
						if (!autoDimRebarMcdViewModel_0.IsUseManualGeometry)
						{
							List<SupportAnchorPoint> source2 = (autoDimRebarMcdViewModel_0.IsSupportColumn ? BeamSupportDetector.kmXUqNUD8IB(document, zOyPiAKV6Yg, selectedBeams) : new List<SupportAnchorPoint>());
							List<SupportAnchorPoint> list11 = (autoDimRebarMcdViewModel_0.IsSupportBeam ? BeamSupportDetector.BrRUqyxOtpT(document, zOyPiAKV6Yg, selectedBeams) : new List<SupportAnchorPoint>());
							List<ElementId> list_2 = autoDimRebarMcdViewModel_0.FoundationTypes?.Where((SelectableFamilyItem x) => x.IsSelected).Select((SelectableFamilyItem x) => x.FamilyId).ToList();
							List<SupportAnchorPoint> list12 = ((!autoDimRebarMcdViewModel_0.IsSupportFoundation) ? new List<SupportAnchorPoint>() : BeamSupportDetector.v4iUqccU378(document, zOyPiAKV6Yg, selectedBeams, null, list_2));
							List<SupportAnchorPoint> list13 = source2.ToList();
							foreach (SupportAnchorPoint v0PPe9pH5x5 in list11)
							{
								if (!list13.Any((SupportAnchorPoint ca) => Math.Abs(ca.U - v0PPe9pH5x5.U) < 0.5))
								{
									list13.Add(v0PPe9pH5x5);
								}
							}
							foreach (SupportAnchorPoint xhdPemaGl4n in list12)
							{
								if (!list13.Any((SupportAnchorPoint ca) => Math.Abs(ca.U - xhdPemaGl4n.U) < 0.5))
								{
									list13.Add(xhdPemaGl4n);
								}
							}
							list10 = list13.OrderBy((SupportAnchorPoint a) => a.U).ToList();
						}
						else
						{
							list10 = list7;
							Log($"Using MANUAL anchors for Dimensions: {list10.Count}");
						}
						if (!autoDimRebarMcdViewModel_0.IsUseManualGeometry && lBoPipoina5.Count > 0)
						{
							Log($"Filtering dimAnchors for {lBoPipoina5.Count} selected supports.");
							list10 = list10.Where((SupportAnchorPoint a) => !a.IsSupport || (a.zwYUqxkfXqh != null && lBoPipoina5.Contains(a.zwYUqxkfXqh))).ToList();
							Log($"dimAnchors after filter: {list10.Count}");
						}
						if (autoDimRebarMcdViewModel_0.IsCreateDim && autoDimRebarMcdViewModel_0.SelectedDimensionType != null)
						{
							List<SupportAnchorPoint> list14 = null;
							if (!autoDimRebarMcdViewModel_0.IsUseManualGeometry)
							{
								if (autoDimRebarMcdViewModel_0.IsPriorityFoundationSupport && autoDimRebarMcdViewModel_0.IsSupportFoundation)
								{
									List<ElementId> list_3 = autoDimRebarMcdViewModel_0.FoundationTypes?.Where((SelectableFamilyItem x) => x.IsSelected).Select((SelectableFamilyItem x) => x.FamilyId).ToList();
									list14 = BeamSupportDetector.v4iUqccU378(document, zOyPiAKV6Yg, selectedBeams, Log, list_3);
									Log($"Foundation Priority ENABLED. Found {list14?.Count ?? 0} foundation anchors.");
								}
							}
							else
							{
								list14 = list7;
							}
							try
							{
								((IMcdDimensionCreator)KUIUufwnSnn).RhThBFILoGD(document, zOyPiAKV6Yg, selectedBeams, list10, (IMcdRebarAnalyzer)EJdUu2iWfO7, new McdDimensionSettings
								{
									DimensionType = autoDimRebarMcdViewModel_0.SelectedDimensionType?.Element,
									DimLevel1Offset = autoDimRebarMcdViewModel_0.DimOffsetL1 / 304.8,
									DimLevel2Offset = autoDimRebarMcdViewModel_0.DimOffsetL2 / 304.8,
									DimLevel3Offset = autoDimRebarMcdViewModel_0.DimOffsetL3 / 304.8,
									BeamHeightDimOffset = autoDimRebarMcdViewModel_0.BeamHeightDimOffsetXMM / 304.8,
									SkipMidZoneStirrups = autoDimRebarMcdViewModel_0.SkipMidZoneStirrups,
									FoundationAnchors = list14
								});
							}
							catch (Exception ex)
							{
								Log("[IGNORE ERROR] Creating Dimensions failed: " + ex.Message);
							}
						}
						File.AppendAllText("C:\\Temp\\HtRebarMcdLog.txt", "DEBUG: Reached line 454 (Tags evaluation)" + Environment.NewLine);
						try
						{
							if (autoDimRebarMcdViewModel_0.SelectedTagType != null)
							{
								File.AppendAllText("C:\\Temp\\HtRebarMcdLog.txt", "DEBUG: Entered Tags block" + Environment.NewLine);
								List<SupportAnchorPoint> list15 = list7;
								if (!autoDimRebarMcdViewModel_0.IsUseManualGeometry && autoDimRebarMcdViewModel_0.IsPriorityFoundationSupport && autoDimRebarMcdViewModel_0.IsSupportFoundation)
								{
									File.AppendAllText("C:\\Temp\\HtRebarMcdLog.txt", "DEBUG: Foundation priority evaluating..." + Environment.NewLine);
									List<ElementId> list_4 = autoDimRebarMcdViewModel_0.FoundationTypes?.Where((SelectableFamilyItem x) => x.IsSelected).Select((SelectableFamilyItem x) => x.FamilyId).ToList();
									List<SupportAnchorPoint> list16 = BeamSupportDetector.v4iUqccU378(document, zOyPiAKV6Yg, selectedBeams, null, list_4);
									if (list16 != null && list16.Any())
									{
										Log($"Foundation Priority ENABLED for Tags. Using {list16.Count} foundation anchors.");
										List<SupportAnchorPoint> list17 = list16.ToList();
										BoundingBoxXYZ boundingBoxXYZ2 = BeamSupportDetector.tt6UqJ1sEAZ(selectedBeams, zOyPiAKV6Yg);
										if (boundingBoxXYZ2 != null)
										{
											double kRuPe3DeovP = boundingBoxXYZ2.Min.X;
											double JmKPeZIktss = boundingBoxXYZ2.Max.X;
											if (!list17.Any((SupportAnchorPoint ba) => Math.Abs(ba.U - kRuPe3DeovP) < 2.0))
											{
												SupportAnchorPoint supportAnchorPoint = list7.OrderBy((SupportAnchorPoint a) => Math.Abs(a.U - kRuPe3DeovP)).FirstOrDefault();
												if (supportAnchorPoint == null || !(Math.Abs(supportAnchorPoint.U - kRuPe3DeovP) < 2.0))
												{
													list17.Add(new SupportAnchorPoint
													{
														U = kRuPe3DeovP,
														Reference = null,
														fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(zOyPiAKV6Yg, new XYZ(kRuPe3DeovP, 0.0, 0.0)),
														IsSupport = false
													});
												}
												else
												{
													list17.Add(supportAnchorPoint);
												}
											}
											if (!list17.Any((SupportAnchorPoint ba) => Math.Abs(ba.U - JmKPeZIktss) < 2.0))
											{
												SupportAnchorPoint supportAnchorPoint2 = list7.OrderBy((SupportAnchorPoint a) => Math.Abs(a.U - JmKPeZIktss)).FirstOrDefault();
												if (supportAnchorPoint2 == null || Math.Abs(supportAnchorPoint2.U - JmKPeZIktss) >= 2.0)
												{
													list17.Add(new SupportAnchorPoint
													{
														U = JmKPeZIktss,
														Reference = null,
														fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(zOyPiAKV6Yg, new XYZ(JmKPeZIktss, 0.0, 0.0)),
														IsSupport = false
													});
												}
												else
												{
													list17.Add(supportAnchorPoint2);
												}
											}
										}
										list15 = list17.OrderBy((SupportAnchorPoint a) => a.U).ToList();
										Log($"Tag: Using foundation anchors + extremities. Total: {list15.Count}");
									}
								}
								File.AppendAllText("C:\\Temp\\HtRebarMcdLog.txt", "DEBUG: Creating TagOptions..." + Environment.NewLine);
								McdTagSettings mcdTagSettings = new McdTagSettings
								{
									MainTagType = autoDimRebarMcdViewModel_0.SelectedTagType?.Element,
									MainTagType_Right = autoDimRebarMcdViewModel_0.SelectedTagTypeRight?.Element,
									StirrupTagType = autoDimRebarMcdViewModel_0.SelectedStirrupTagType?.Element,
									TagOffset = 0.0,
									TagOffsetX_Left = autoDimRebarMcdViewModel_0.TagOffsetX_Left / 304.8,
									TagOffsetX_Mid = autoDimRebarMcdViewModel_0.TagOffsetX_Mid / 304.8,
									TagOffsetX_Right = autoDimRebarMcdViewModel_0.TagOffsetX_Right / 304.8,
									SideBarTagOffsetY = autoDimRebarMcdViewModel_0.SideBarTagOffsetY / 304.8,
									TagShoulderLength = autoDimRebarMcdViewModel_0.TagShoulderLength / 304.8,
									MainTopOffsetY = autoDimRebarMcdViewModel_0.MainTopOffsetY / 304.8,
									MainBottomOffsetY = autoDimRebarMcdViewModel_0.MainBottomOffsetY / 304.8,
									ExtraTopOffsetY = autoDimRebarMcdViewModel_0.ExtraTopOffsetY / 304.8,
									ExtraBottomOffsetY = autoDimRebarMcdViewModel_0.ExtraBottomOffsetY / 304.8,
									SameLayerExtraTopOffsetY = autoDimRebarMcdViewModel_0.SameLayerExtraTopOffsetY / 304.8,
									SameLayerExtraBottomOffsetY = autoDimRebarMcdViewModel_0.SameLayerExtraBottomOffsetY / 304.8,
									MainTagOffsetY = autoDimRebarMcdViewModel_0.TagOffset / 304.8,
									StirrupTagOffsetX = autoDimRebarMcdViewModel_0.StirrupTagOffsetX / 304.8,
									StirrupTagOffsetY = autoDimRebarMcdViewModel_0.StirrupTagOffsetY / 304.8,
									ExclusionZones = new List<Tuple<double, double>>(),
									IsCreateTagMainRebar = autoDimRebarMcdViewModel_0.IsCreateTagMainRebar,
									IsCreateTagExtraRebar = autoDimRebarMcdViewModel_0.IsCreateTagExtraRebar,
									IsCreateTagStirrup = autoDimRebarMcdViewModel_0.IsCreateTagStirrup
								};
								if (autoDimRebarMcdViewModel_0.IsUseManualGeometry && autoDimRebarMcdViewModel_0.ManualItems != null)
								{
									foreach (AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh item in autoDimRebarMcdViewModel_0.ManualItems.Where((AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh i) => i.Type == AutoDimRebarMcdViewModel.ManualGeometryType.Support))
									{
										mcdTagSettings.ExclusionZones.Add(Tuple.Create(Math.Min(item.StartU, item.EndU), Math.Max(item.StartU, item.EndU)));
									}
								}
								File.AppendAllText("C:\\Temp\\HtRebarMcdLog.txt", "DEBUG: Calling _tagStrategy.CreateTags..." + Environment.NewLine);
								((IMcdRebarTagCreator)jBGUuIWmJpk).daZhGsfCIAY(document, zOyPiAKV6Yg, selectedBeams, list15, (IMcdRebarAnalyzer)EJdUu2iWfO7, mcdTagSettings);
								File.AppendAllText("C:\\Temp\\HtRebarMcdLog.txt", "DEBUG: _tagStrategy.CreateTags finished!" + Environment.NewLine);
							}
						}
						catch (Exception ex2)
						{
							File.AppendAllText("C:\\Temp\\HtRebarMcdLog.txt", "CRITICAL SILENT EXCEPTION IN TAGS: " + ex2.ToString() + Environment.NewLine);
						}
						Log("!!! VERIFICATION: ANNOTATIONS SECTION v3 (2026-01-19 14:48) !!!");
						Log("=== Creating Annotations ===");
						Log($"BreakLineType Selected: {autoDimRebarMcdViewModel_0.SelectedBreakLineType != null}, SpotElevationType Selected: {autoDimRebarMcdViewModel_0.SelectedSpotElevationType != null}");
						if (!autoDimRebarMcdViewModel_0.IsCreateBreakLine || autoDimRebarMcdViewModel_0.SelectedBreakLineType == null)
						{
							Log("SKIPPED: BreakLine - No type selected in UI or disabled by user");
						}
						else
						{
							Log($"Calling PlaceBreakLinesForChain with OffsetMM={autoDimRebarMcdViewModel_0.BreakLineOffsetMM}");
							hIgUuMEV8F2(document, zOyPiAKV6Yg, selectedBeams, autoDimRebarMcdViewModel_0.SelectedBreakLineType.Element, autoDimRebarMcdViewModel_0.BreakLineOffsetMM / 304.8);
						}
						if (!autoDimRebarMcdViewModel_0.IsCreateSpotElevation || autoDimRebarMcdViewModel_0.SelectedSpotElevationType == null)
						{
							Log("SKIPPED: SpotElevation - No type selected in UI or disabled by user");
						}
						else
						{
							Log($"Calling PlaceSpotElevation with OffsetXMM={autoDimRebarMcdViewModel_0.SpotElevationOffsetXMM}");
							FamilyInstance familyInstance2 = selectedBeams.OrderBy((FamilyInstance b) => ((Element)b).get_BoundingBox(zOyPiAKV6Yg)?.Min.X ?? double.MaxValue).FirstOrDefault();
							if (familyInstance2 != null)
							{
								k1cUumOgbjq(document, zOyPiAKV6Yg, familyInstance2, autoDimRebarMcdViewModel_0.SelectedSpotElevationType.Element, autoDimRebarMcdViewModel_0.SpotElevationOffsetXMM / 304.8);
							}
						}
						Log("=== Annotations Created ===");
						Log("=== Creating Extra Bar End Symbols ===");
						if (autoDimRebarMcdViewModel_0.IsCreateRebarEndSymbol)
						{
							N1oUu3boNxj(document, zOyPiAKV6Yg, EJdUu2iWfO7, autoDimRebarMcdViewModel_0.RebarEndLineLengthMM, autoDimRebarMcdViewModel_0.SelectedRebarEndLineStyle?.Element);
						}
						Log("=== Extra Bar Symbols Created === ");
						transaction.Commit();
						Log("Transaction Committed.");
					}
					catch (Exception ex3)
					{
						transaction.RollBack();
						Log("EXCEPTION: " + ex3.Message + "\n" + ex3.StackTrace);
						TaskDialog.Show("Error", ex3.Message);
					}
				}
				if (autoDimRebarMcdViewModel_0.IsCreateMcnWithTag)
				{
					Log("=== Creating MCN (Cross-Section) Views ===");
					try
					{
						new McdBeamSectionCreator(Log).CF2UaTu7vH9(document, zOyPiAKV6Yg, selectedBeams, autoDimRebarMcdViewModel_0, autoDimRebarMcdViewModel_0.SelectedSupportIds);
						Log("=== MCN Views Created ===");
					}
					catch (Exception ex4)
					{
						Log("MCN Creation Error: " + ex4.Message);
					}
				}
			}
			else
			{
				Log("Error: Invalid View Type.");
				TaskDialog.Show("Error", Strings.Common_Msg_PleaseRunOnSectionView);
			}
		}
		else
		{
			Log("Error: No beams selected.");
			TaskDialog.Show("Error", Strings.Common_Msg_BeamNotSelected);
		}
	}

	private void Log(string msg)
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "auto_dim_mcd.log");
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.AppendAllText(path, $"[{DateTime.Now:HH:mm:ss}] {msg}\n");
		}
		catch
		{
		}
	}

	public void kPQUuL605YR(UIDocument uidocument_0)
	{
		tvbUuCKcZmL(uidocument_0.Document, uidocument_0.ActiveView);
	}

	public void tvbUuCKcZmL(Document document_0, View view_0, bool bool_0 = true)
	{
		try
		{
			Transaction transaction = null;
			if (bool_0)
			{
				transaction = new Transaction(document_0, "Xóa 2D AutoDim");
				transaction.Start();
			}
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
				ICollection<ElementId> collection = new FilteredElementCollector(document_0, view_0.Id).OfCategory(item).WhereElementIsNotElementType().ToElementIds();
				list2.AddRange(collection);
			}
			if (list2.Count > 0)
			{
				document_0.Delete(list2);
			}
			if (bool_0)
			{
				transaction?.Commit();
			}
		}
		catch (Exception ex)
		{
			Log("Lỗi khi xóa 2D trong view " + view_0.Name + ": " + ex.Message);
		}
	}

	private List<Rebar> kEFUuiqbDE8(List<FamilyInstance> list_0, View view_0)
	{
		if (list_0 == null || !list_0.Any())
		{
			return new List<Rebar>();
		}
		BoundingBoxXYZ boundingBoxXYZ = null;
		foreach (FamilyInstance item in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox(view_0);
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
			return new FilteredElementCollector(list_0.First().Document, view_0.Id).OfCategory(BuiltInCategory.OST_Rebar).WherePasses(filter).WhereElementIsNotElementType()
				.Cast<Rebar>()
				.ToList();
		}
		return new List<Rebar>();
	}

	private List<FamilyInstance> J0BUue2HKDw(Document document_0, View view_0, List<FamilyInstance> list_0)
	{
		HashSet<ElementId> riePifWiDqv = new HashSet<ElementId>(list_0.Select((FamilyInstance b) => b.Id));
		List<FamilyInstance> list = new List<FamilyInstance>(list_0);
		Queue<FamilyInstance> queue = new Queue<FamilyInstance>(list_0);
		XYZ rightDirection = view_0.RightDirection;
		while (queue.Count > 0)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)queue.Dequeue()).get_BoundingBox(view_0);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			XYZ xYZ = boundingBoxXYZ.Min - rightDirection * 1.5;
			XYZ xYZ2 = boundingBoxXYZ.Max + rightDirection * 1.5;
			if (!(xYZ.X < xYZ2.X) || xYZ.Y >= xYZ2.Y || !(xYZ.Z < xYZ2.Z))
			{
				Log("Warning: Invalid search box for beam chain detection. Skipping.");
				continue;
			}
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(xYZ, xYZ2));
			foreach (FamilyInstance item in (from FamilyInstance b in new FilteredElementCollector(document_0, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WherePasses(filter).WhereElementIsNotElementType()
				where !riePifWiDqv.Contains(b.Id)
				select b).ToList())
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox(view_0);
				if (boundingBoxXYZ2 != null)
				{
					double num = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
					double num2 = (boundingBoxXYZ2.Min.Y + boundingBoxXYZ2.Max.Y) / 2.0;
					if (Math.Abs(num - num2) < 5.0)
					{
						riePifWiDqv.Add(item.Id);
						list.Add(item);
						queue.Enqueue(item);
					}
				}
			}
		}
		return fWhUul8dkYw(list, view_0);
	}

	private List<FamilyInstance> fWhUul8dkYw(List<FamilyInstance> list_0, View view_0)
	{
		return list_0.OrderBy((FamilyInstance b) =>
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)b).get_BoundingBox(view_0);
			return (boundingBoxXYZ != null) ? ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0) : 0.0;
		}).ToList();
	}

	private void hIgUuMEV8F2(Document document_0, View view_0, List<FamilyInstance> list_0, Element element_0, double double_0)
	{
		if (!list_0.Any() || !(element_0 is FamilySymbol familySymbol))
		{
			return;
		}
		if (!familySymbol.IsActive)
		{
			familySymbol.Activate();
		}
		HashSet<double> hashSet = new HashSet<double>();
		Solid solid = ogpUuNUkqoI(list_0.First());
		if (solid == null)
		{
			return;
		}
		eE7UucRHK97(solid, view_0, out var _, out var _, out var double_3, out var double_4);
		foreach (FamilyInstance item in list_0)
		{
			Solid solid2 = ogpUuNUkqoI(item);
			if (solid2 == null)
			{
				continue;
			}
			eE7UucRHK97(solid2, view_0, out var double_5, out var double_6, out var double_7, out var double_8);
			if (!(double_7 >= double_3))
			{
				double_3 = double_7;
			}
			if (!(double_8 <= double_4))
			{
				double_4 = double_8;
			}
			foreach (UEAQUXPibnVFUv4QvWrg BW8Pi8HHpG4 in aShUu90xwdd(document_0, item, view_0, double_5, double_6))
			{
				if (hashSet.Any((double c) => Math.Abs(c - BW8Pi8HHpG4.CenterU) < 0.5))
				{
					continue;
				}
				hashSet.Add(BW8Pi8HHpG4.CenterU);
				double double_9 = BW8Pi8HHpG4.Width * 1.2;
				XYZ origin = view_0.Origin;
				XYZ rightDirection = view_0.RightDirection;
				XYZ upDirection = view_0.UpDirection;
				if (BW8Pi8HHpG4.HasColumnAbove)
				{
					double num = BW8Pi8HHpG4.CenterUTop ?? BW8Pi8HHpG4.CenterU;
					XYZ xyz_ = origin + rightDirection * num + upDirection * (double_4 - origin.DotProduct(upDirection) + double_0);
					try
					{
						hv0UujMK9wW(document_0, view_0, familySymbol, xyz_, double_9, bool_0: true, bool_1: true);
					}
					catch
					{
					}
				}
				if (BW8Pi8HHpG4.HasColumnBelow)
				{
					double num2 = BW8Pi8HHpG4.CenterUBot ?? BW8Pi8HHpG4.CenterU;
					XYZ xyz_2 = origin + rightDirection * num2 + upDirection * (double_3 - origin.DotProduct(upDirection) - double_0);
					try
					{
						hv0UujMK9wW(document_0, view_0, familySymbol, xyz_2, double_9, bool_0: false, bool_1: true);
					}
					catch
					{
					}
				}
			}
		}
		Log($"PlaceBreakLinesForChain: Placed break lines at {hashSet.Count} column positions");
	}

	private List<UEAQUXPibnVFUv4QvWrg> aShUu90xwdd(Document document_0, FamilyInstance familyInstance_0, View view_0, double double_0, double double_1)
	{
		List<UEAQUXPibnVFUv4QvWrg> list = new List<UEAQUXPibnVFUv4QvWrg>();
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return list;
			}
			XYZ origin = view_0.Origin;
			XYZ rightDirection = view_0.RightDirection;
			XYZ[] array = new XYZ[8]
			{
				boundingBoxXYZ.Min,
				boundingBoxXYZ.Max,
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z)
			};
			double num = double.MaxValue;
			double num2 = double.MinValue;
			XYZ[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				double num3 = (array2[i] - origin).DotProduct(rightDirection);
				if (!(num3 >= num))
				{
					num = num3;
				}
				if (!(num3 <= num2))
				{
					num2 = num3;
				}
			}
			if (!(num >= double_0))
			{
				double_0 = num;
			}
			if (!(num2 <= double_1))
			{
				double_1 = num2;
			}
			double z = boundingBoxXYZ.Min.Z;
			double z2 = boundingBoxXYZ.Max.Z;
			XYZ xYZ = new XYZ(2.0, 2.0, 20.0);
			XYZ xYZ2 = boundingBoxXYZ.Min - xYZ;
			XYZ xYZ3 = boundingBoxXYZ.Max + xYZ;
			if (!(xYZ2.X < xYZ3.X) || xYZ2.Y >= xYZ3.Y || !(xYZ2.Z < xYZ3.Z))
			{
				Log($"Warning: Invalid search box for column search. oMin={xYZ2}, oMax={xYZ3}. Skipping beam.");
				return list;
			}
			Log($"GetAllColumnsInBeam: beamUMin={double_0:F2}, beamUMax={double_1:F2}. Search Outline Min={xYZ2}, Max={xYZ3}.");
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(xYZ2, xYZ3));
			ElementMulticategoryFilter filter2 = new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns
			});
			IList<Element> list2 = new FilteredElementCollector(document_0).WherePasses(filter2).WherePasses(filter).WhereElementIsNotElementType()
				.ToElements();
			Log($"GetAllColumnsInBeam: Found {list2.Count} columns from collector intersecting beam bounding box.");
			if (!list2.Any())
			{
				return list;
			}
			List<Tuple<double, Element>> list3 = new List<Tuple<double, Element>>();
			foreach (Element item3 in list2)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = item3.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					double num4 = double.MaxValue;
					double num5 = double.MinValue;
					array2 = new XYZ[8]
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
					for (int i = 0; i < array2.Length; i++)
					{
						double num6 = (array2[i] - origin).DotProduct(rightDirection);
						if (!(num6 >= num4))
						{
							num4 = num6;
						}
						if (!(num6 <= num5))
						{
							num5 = num6;
						}
					}
					double item = (num4 + num5) / 2.0;
					double num7 = 0.5;
					if (num5 < double_0 - num7 || !(num4 <= double_1 + num7))
					{
						Log($"  Column {item3.Id} rejected. colUMin={num4:F2}, colUMax={num5:F2}, beamUMin={double_0:F2}, beamUMax={double_1:F2}");
					}
					else
					{
						list3.Add(Tuple.Create(item, item3));
						Log($"  Column {item3.Id} accepted. colUMin={num4:F2}, colUMax={num5:F2}, beamUMin={double_0:F2}, beamUMax={double_1:F2}");
					}
				}
				else
				{
					Log($"  Column {item3.Id} has no bounding box. Skipping.");
				}
			}
			List<List<Tuple<double, Element>>> list4 = new List<List<Tuple<double, Element>>>();
			foreach (Tuple<double, Element> item4 in list3.OrderBy((Tuple<double, Element> x) => x.Item1))
			{
				if (list4.Count != 0)
				{
					List<Tuple<double, Element>> list5 = list4.Last();
					if (item4.Item1 - list5.Average((Tuple<double, Element> x) => x.Item1) >= 1.5)
					{
						list4.Add(new List<Tuple<double, Element>> { item4 });
					}
					else
					{
						list5.Add(item4);
					}
				}
				else
				{
					list4.Add(new List<Tuple<double, Element>> { item4 });
				}
			}
			foreach (List<Tuple<double, Element>> item5 in list4)
			{
				bool flag = false;
				bool flag2 = false;
				double num8 = 0.0;
				double num9 = 0.0;
				int num10 = 0;
				double num11 = 1.0;
				List<Element> list6 = new List<Element>();
				List<Element> list7 = new List<Element>();
				foreach (Tuple<double, Element> item6 in item5)
				{
					Element item2 = item6.Item2;
					BoundingBoxXYZ boundingBoxXYZ3 = item2.get_BoundingBox((View)null);
					if (boundingBoxXYZ3 == null)
					{
						continue;
					}
					double num12 = double.MaxValue;
					double num13 = double.MinValue;
					array2 = new XYZ[2] { boundingBoxXYZ3.Min, boundingBoxXYZ3.Max };
					for (int i = 0; i < array2.Length; i++)
					{
						double num14 = (array2[i] - origin).DotProduct(rightDirection);
						if (!(num14 >= num12))
						{
							num12 = num14;
						}
						if (!(num14 <= num13))
						{
							num13 = num14;
						}
					}
					double num15 = num13 - num12;
					if (!(num15 <= num8))
					{
						num8 = num15;
					}
					double num16 = (num12 + num13) / 2.0;
					num9 += num16;
					num10++;
					if (!(boundingBoxXYZ3.Max.Z <= z2 + num11))
					{
						flag = true;
						list6.Add(item2);
					}
					if (!(boundingBoxXYZ3.Min.Z >= z - num11))
					{
						flag2 = true;
						list7.Add(item2);
					}
					Log($"  Column: CenterU={num16:F2}, ZMin={boundingBoxXYZ3.Min.Z * 304.8:F0}mm, ZMax={boundingBoxXYZ3.Max.Z * 304.8:F0}mm => Above={flag}, Below={flag2}");
				}
				if (!(flag | flag2))
				{
					continue;
				}
				double num17 = ((num10 <= 0) ? item5.Average((Tuple<double, Element> x) => x.Item1) : (num9 / (double)num10));
				double? num18 = null;
				if (list6.Any())
				{
					double num19 = 0.0;
					foreach (Element item7 in list6)
					{
						BoundingBoxXYZ boundingBoxXYZ4 = item7.get_BoundingBox((View)null);
						if (boundingBoxXYZ4 == null)
						{
							continue;
						}
						double num20 = double.MaxValue;
						double num21 = double.MinValue;
						array2 = new XYZ[2] { boundingBoxXYZ4.Min, boundingBoxXYZ4.Max };
						for (int i = 0; i < array2.Length; i++)
						{
							double num22 = (array2[i] - origin).DotProduct(rightDirection);
							if (!(num22 >= num20))
							{
								num20 = num22;
							}
							if (!(num22 <= num21))
							{
								num21 = num22;
							}
						}
						num19 += (num20 + num21) / 2.0;
					}
					num18 = num19 / (double)list6.Count;
				}
				double? num23 = null;
				if (list7.Any())
				{
					double num24 = 0.0;
					foreach (Element item8 in list7)
					{
						BoundingBoxXYZ boundingBoxXYZ5 = item8.get_BoundingBox((View)null);
						if (boundingBoxXYZ5 == null)
						{
							continue;
						}
						double num25 = double.MaxValue;
						double num26 = double.MinValue;
						array2 = new XYZ[2] { boundingBoxXYZ5.Min, boundingBoxXYZ5.Max };
						for (int i = 0; i < array2.Length; i++)
						{
							double num27 = (array2[i] - origin).DotProduct(rightDirection);
							if (!(num27 >= num25))
							{
								num25 = num27;
							}
							if (!(num27 <= num26))
							{
								num26 = num27;
							}
						}
						num24 += (num25 + num26) / 2.0;
					}
					num23 = num24 / (double)list7.Count;
				}
				list.Add(new UEAQUXPibnVFUv4QvWrg
				{
					CenterU = num17,
					Width = ((num8 <= 0.0) ? 1.31 : num8),
					HasColumnAbove = flag,
					HasColumnBelow = flag2,
					CenterUTop = num18,
					CenterUBot = num23
				});
				Log($"Added clustered column at U={num17:F2} (Top={num18:F2}, Bot={num23:F2}), Above={flag}, Below={flag2}");
			}
		}
		catch (Exception ex)
		{
			Log("Error in GetAllColumnsInBeam: " + ex.Message);
		}
		return list;
	}

	private void CFZUuxgoiKy(Document document_0, View view_0, FamilyInstance familyInstance_0, Element element_0, double double_0, bool bool_0)
	{
		if (!(element_0 is FamilySymbol familySymbol))
		{
			return;
		}
		if (!familySymbol.IsActive)
		{
			familySymbol.Activate();
		}
		Solid solid = ogpUuNUkqoI(familyInstance_0);
		if (solid == null)
		{
			return;
		}
		eE7UucRHK97(solid, view_0, out var double_1, out var double_2, out var double_3, out var double_4);
		List<UEAQUXPibnVFUv4QvWrg> source = J9iUuTptJm2(document_0, familyInstance_0, view_0, double_1, double_2);
		foreach (UEAQUXPibnVFUv4QvWrg item in bool_0 ? source.Where((UEAQUXPibnVFUv4QvWrg c) => c.IsLeft) : source.Where((UEAQUXPibnVFUv4QvWrg c) => c.IsRight))
		{
			double double_5 = item.Width * 1.2;
			XYZ origin = view_0.Origin;
			XYZ rightDirection = view_0.RightDirection;
			XYZ upDirection = view_0.UpDirection;
			XYZ xyz_ = origin + rightDirection * item.CenterU + upDirection * (double_4 - origin.DotProduct(upDirection) + double_0);
			try
			{
				hv0UujMK9wW(document_0, view_0, familySymbol, xyz_, double_5, bool_0: true, bool_1: true);
			}
			catch
			{
			}
			XYZ xyz_2 = origin + rightDirection * item.CenterU + upDirection * (double_3 - origin.DotProduct(upDirection) - double_0);
			try
			{
				hv0UujMK9wW(document_0, view_0, familySymbol, xyz_2, double_5, bool_0: false, bool_1: true);
			}
			catch
			{
			}
		}
	}

	public void k1cUumOgbjq(Document document_0, View view_0, FamilyInstance familyInstance_0, SpotDimensionType spotDimensionType_0, double double_0)
	{
		Log($"PlaceSpotElevation: Called for Beam {familyInstance_0.Id}");
		document_0.Regenerate();
		Solid solid = ogpUuNUkqoI(familyInstance_0);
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
			if (!flag2 || !(Math.Abs(upDirection.Z) > 1E-06))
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

	private void hv0UujMK9wW(Document document_0, View view_0, FamilySymbol familySymbol_0, XYZ xyz_0, double double_0, bool bool_0, bool bool_1)
	{
		FamilyInstance familyInstance = null;
		if (familySymbol_0.Family.FamilyPlacementType != FamilyPlacementType.CurveBasedDetail)
		{
			familyInstance = document_0.Create.NewFamilyInstance(xyz_0, familySymbol_0, view_0);
		}
		else
		{
			XYZ xYZ = ((!bool_1) ? view_0.UpDirection : view_0.RightDirection);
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

	private Solid ogpUuNUkqoI(FamilyInstance familyInstance_0)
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

	private void eE7UucRHK97(Solid solid_0, View view_0, out double double_0, out double double_1, out double double_2, out double double_3)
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

	private List<UEAQUXPibnVFUv4QvWrg> J9iUuTptJm2(Document document_0, FamilyInstance familyInstance_0, View view_0, double double_0, double double_1)
	{
		List<UEAQUXPibnVFUv4QvWrg> list = new List<UEAQUXPibnVFUv4QvWrg>();
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return list;
			}
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min - new XYZ(2.0, 2.0, 2.0), boundingBoxXYZ.Max + new XYZ(2.0, 2.0, 2.0)));
			IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WherePasses(filter).WhereElementIsNotElementType()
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
					list.Add(new UEAQUXPibnVFUv4QvWrg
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

	private void N1oUu3boNxj(Document document_0, View view_0, IMcdRebarAnalyzer iMcdRebarAnalyzer_0, double double_0, GraphicsStyle graphicsStyle_0)
	{
		try
		{
			double double_1 = double_0 / 304.8;
			XYZ rightDirection = view_0.RightDirection;
			XYZ upDirection = view_0.UpDirection;
			List<Rebar> first = iMcdRebarAnalyzer_0.cphhBdPiyuy();
			List<Rebar> second = iMcdRebarAnalyzer_0.lwqhBtGZ8W5();
			List<Rebar> second2 = iMcdRebarAnalyzer_0.G4bhBp61Mmi();
			List<Rebar> second3 = iMcdRebarAnalyzer_0.uQahBzFSEPR();
			List<Rebar> second4 = iMcdRebarAnalyzer_0.hMShGVoo0Z5();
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
				Y = mKeUuZnXLpe(b, view_0)
			}).ToList();
			double num = list.Min(x => x.Y);
			double num2 = list.Max(x => x.Y);
			double num3 = num2 - num;
			double num4 = (num + num2) / 2.0;
			bool flag = num3 > 25.0 / 762.0;
			foreach (var item in list)
			{
				if (cQbUuRcvrAI(item.Bar, rightDirection))
				{
					MDpUuJDX4nZ(bool_0: flag ? (item.Y > num4) : hashSet.Contains(item.Bar.Id), document_0: document_0, view_0: view_0, rebar_0: item.Bar, xyz_0: rightDirection, xyz_1: upDirection, double_0: double_1, graphicsStyle_0: graphicsStyle_0);
				}
			}
		}
		catch (Exception ex)
		{
			Log("Error placing symbols: " + ex.Message);
		}
	}

	private double mKeUuZnXLpe(Rebar rebar_0, View view_0)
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

	private bool JUCUuPwUYbZ(Rebar rebar_0)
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

	private bool cQbUuRcvrAI(Rebar rebar_0, XYZ xyz_0)
	{
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count == 0)
			{
				return false;
			}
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
		catch
		{
			return false;
		}
	}

	private void MDpUuJDX4nZ(Document document_0, View view_0, Rebar rebar_0, XYZ xyz_0, XYZ xyz_1, double double_0, bool bool_0, GraphicsStyle graphicsStyle_0)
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
				if (item is Arc)
				{
					list2.Add(item);
				}
				else if (item is Line)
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
			if (list.Count == 0)
			{
				return;
			}
			XYZ xGSPiOJEM5W = view_0.Origin;
			var source = (from p in list.SelectMany((Curve c) => new XYZ[2]
				{
					c.GetEndPoint(0),
					c.GetEndPoint(1)
				})
				select new
				{
					Pt = p,
					U = (p - xGSPiOJEM5W).DotProduct(xyz_0)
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
			bool flag = JOjUuDZWsHI(pt, list2);
			bool flag2 = JOjUuDZWsHI(pt2, list2);
			XYZ xYZ = xyz_0;
			XYZ xYZ2 = (bool_0 ? (-xyz_1) : xyz_1);
			double num = 125.0 / 762.0;
			if (!(double_0 >= num))
			{
				double_0 = num;
			}
			if (!flag)
			{
				XYZ xYZ3 = (xYZ + xYZ2).Normalize();
				KBRUuvQmgKo(document_0, view_0, pt, pt + xYZ3 * double_0, graphicsStyle_0);
			}
			if (!flag2)
			{
				XYZ xYZ4 = (-xYZ + xYZ2).Normalize();
				KBRUuvQmgKo(document_0, view_0, pt2, pt2 + xYZ4 * double_0, graphicsStyle_0);
			}
			if (!bool_0)
			{
				GraphicsStyle graphicsStyle_1 = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>" || s.Name == "Invisible lines") ?? graphicsStyle_0;
				double num2 = 0.0032808398950131233;
				XYZ xYZ5 = -xyz_1;
				if (!flag)
				{
					KBRUuvQmgKo(document_0, view_0, pt, pt + xYZ5 * num2, graphicsStyle_1);
				}
				if (!flag2)
				{
					KBRUuvQmgKo(document_0, view_0, pt2, pt2 + xYZ5 * num2, graphicsStyle_1);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private bool JOjUuDZWsHI(XYZ xyz_0, List<Curve> list_0)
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

	private void hNGUubhUkZk(Document document_0, View view_0, Rebar rebar_0, XYZ xyz_0, double double_0)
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
				KBRUuvQmgKo(document_0, view_0, xyz_1, xyz_2);
			}
		}
		catch (Exception)
		{
		}
	}

	private void KBRUuvQmgKo(Document document_0, View view_0, XYZ xyz_0, XYZ xyz_1, GraphicsStyle graphicsStyle_0 = null)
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

	private List<FamilyInstance> YBFUuBZUQEX(Document document_0, View view_0)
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
			Log("Error Collecting Beams: " + ex.Message);
		}
		return list;
	}

	private double e9TUuGFdBrS(View view_0, XYZ xyz_0)
	{
		return (xyz_0 - view_0.Origin).DotProduct(view_0.RightDirection);
	}

	private Reference e3nUuhNNQv9(Element element_0, View view_0, double double_0, double double_1 = 1.0)
	{
		if (element_0 == null)
		{
			return null;
		}
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine,
			IncludeNonVisibleObjects = true
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (!(geometryElement == null))
		{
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
							double num2 = Math.Abs(Q7CUu63s83e(view_0, planarFace) - double_0);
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

	private Reference UuIUuwvKkpm(Document document_0, View view_0, double double_0, List<FamilyInstance> list_0)
	{
		try
		{
			double num = 0.0;
			if (list_0 != null && list_0.Any())
			{
				BoundingBoxXYZ boundingBoxXYZ = BeamSupportDetector.tt6UqJ1sEAZ(list_0, view_0);
				if (boundingBoxXYZ != null)
				{
					num = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
				}
			}
			XYZ xYZ = view_0.Origin + view_0.RightDirection * double_0 + view_0.UpDirection * num;
			double num2 = 1.0 / 381.0;
			XYZ endpoint = xYZ + view_0.UpDirection * num2;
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

	private ElementId tNmUuQKRWm3(Document document_0, View view_0, double double_0, List<FamilyInstance> list_0)
	{
		FamilyInstance familyInstance = list_0.FirstOrDefault();
		if (familyInstance != null)
		{
			ElementId elementId = eGEUurBgwLy(document_0, view_0, familyInstance, double_0);
			if (elementId != ElementId.InvalidElementId)
			{
				return elementId;
			}
		}
		new Outline(new XYZ(double_0 - 1.0, -100.0, -100.0), new XYZ(double_0 + 1.0, 100.0, 100.0));
		foreach (Element item in new FilteredElementCollector(document_0, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements())
		{
			BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox(view_0);
			if (boundingBoxXYZ != null && double_0 >= boundingBoxXYZ.Min.X - 1.0 && !(double_0 > boundingBoxXYZ.Max.X + 1.0))
			{
				return item.Id;
			}
		}
		return ElementId.InvalidElementId;
	}

	private double Q7CUu63s83e(View view_0, PlanarFace planarFace_0)
	{
		try
		{
			Mesh mesh = planarFace_0.Triangulate();
			if (mesh != null && mesh.Vertices.Count > 0)
			{
				return e9TUuGFdBrS(view_0, mesh.Vertices[0]);
			}
		}
		catch
		{
		}
		return e9TUuGFdBrS(view_0, planarFace_0.Origin);
	}

	private ElementId eGEUurBgwLy(Document document_0, View view_0, FamilyInstance familyInstance_0, double double_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(view_0);
			if (boundingBoxXYZ == null)
			{
				return ElementId.InvalidElementId;
			}
			double num = 1.0;
			double x = double_0 - num;
			double x2 = double_0 + num;
			double y = boundingBoxXYZ.Min.Y + num;
			double y2 = boundingBoxXYZ.Min.Y - 5.0;
			double z = boundingBoxXYZ.Min.Z - num;
			new BoundingBoxIntersectsFilter(new Outline(maximumPoint: new XYZ(x2, y, boundingBoxXYZ.Max.Z + num), minimumPoint: new XYZ(x, y2, z)));
			_ = view_0.Origin + view_0.RightDirection * double_0;
			if (((Element)familyInstance_0).get_BoundingBox((View)null) != null)
			{
				foreach (Element item in new FilteredElementCollector(document_0, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements())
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

	private ElementId CuwUuXYRdEG(Document document_0, View view_0, FamilyInstance familyInstance_0, double double_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(view_0);
			if (boundingBoxXYZ != null)
			{
				double num = 1.0;
				foreach (Element item in new FilteredElementCollector(document_0, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements())
				{
					BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox(view_0);
					if (boundingBoxXYZ2 != null && double_0 >= boundingBoxXYZ2.Min.X - num && !(double_0 > boundingBoxXYZ2.Max.X + num) && ((!(boundingBoxXYZ2.Min.Y > boundingBoxXYZ.Max.Y) && boundingBoxXYZ2.Max.Y >= boundingBoxXYZ.Min.Y) || boundingBoxXYZ2.Max.Y <= boundingBoxXYZ.Min.Y + 5.0 || boundingBoxXYZ2.Min.Y >= boundingBoxXYZ.Max.Y - 5.0))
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

	private List<SupportAnchorPoint> TRhUu0gxtCq(Document document_0, View view_0, List<FamilyInstance> list_0, List<SupportAnchorPoint> list_1)
	{
		if (list_1 == null)
		{
			list_1 = new List<SupportAnchorPoint>();
		}
		if (list_0 == null || !list_0.Any())
		{
			return list_1;
		}
		BoundingBoxXYZ boundingBoxXYZ = BeamSupportDetector.tt6UqJ1sEAZ(list_0, view_0);
		if (boundingBoxXYZ != null)
		{
			double FvIPiEETv9i = boundingBoxXYZ.Min.X;
			double B3qPi4XDhGt = boundingBoxXYZ.Max.X;
			if (!list_1.Any((SupportAnchorPoint a) => Math.Abs(a.U - FvIPiEETv9i) < 0.1))
			{
				FamilyInstance element_ = list_0.FirstOrDefault();
				Reference reference = e3nUuhNNQv9(element_, view_0, FvIPiEETv9i);
				if (reference == null)
				{
					reference = UuIUuwvKkpm(document_0, view_0, FvIPiEETv9i, list_0);
				}
				list_1.Insert(0, new SupportAnchorPoint
				{
					U = FvIPiEETv9i,
					Reference = reference,
					fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(view_0, new XYZ(FvIPiEETv9i, 0.0, 0.0)),
					IsSupport = false
				});
				Log($"[EXTREMITY_GUARD] Force-inserted Left Cantilever Tip at U={FvIPiEETv9i:F2}");
			}
			if (!list_1.Any((SupportAnchorPoint a) => Math.Abs(a.U - B3qPi4XDhGt) < 0.1))
			{
				FamilyInstance element_2 = list_0.LastOrDefault();
				Reference reference2 = e3nUuhNNQv9(element_2, view_0, B3qPi4XDhGt);
				if (reference2 == null)
				{
					reference2 = UuIUuwvKkpm(document_0, view_0, B3qPi4XDhGt, list_0);
				}
				list_1.Add(new SupportAnchorPoint
				{
					U = B3qPi4XDhGt,
					Reference = reference2,
					fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(view_0, new XYZ(B3qPi4XDhGt, 0.0, 0.0)),
					IsSupport = false
				});
				Log($"[EXTREMITY_GUARD] Force-inserted Right Cantilever Tip at U={B3qPi4XDhGt:F2}");
			}
			return list_1.OrderBy((SupportAnchorPoint a) => a.U).ToList();
		}
		return list_1;
	}

	internal static bool lYQ1vZwh8PSBCuABCRxM()
	{
		return eKOyFFwhWTHQFO35yM4g == null;
	}
}
