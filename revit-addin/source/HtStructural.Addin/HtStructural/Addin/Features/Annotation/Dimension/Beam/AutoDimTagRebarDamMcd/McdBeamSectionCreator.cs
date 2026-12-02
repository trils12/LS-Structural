using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd.Strategies;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;
using HtStructural.Addin.Features.Annotation.Dimension.Beam;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class McdBeamSectionCreator
{
	private class YMbseKP9ZElteF1WksBB
	{
		[CompilerGenerated]
		private FamilyInstance L2gP9PK8BrT;

		[CompilerGenerated]
		private double ta4P9RGa7F9;

		[CompilerGenerated]
		private string w3cP9J6gs4u;

		[CompilerGenerated]
		private string h0CP9DGDmbZ;

		[CompilerGenerated]
		private BeamSectionContent i5qP9bqpBiG;

		private static object xPvdeB0LXhML57yggoSF;

		public FamilyInstance Beam
		{
			[CompilerGenerated]
			get
			{
				return L2gP9PK8BrT;
			}
			[CompilerGenerated]
			set
			{
				L2gP9PK8BrT = value;
			}
		}

		public double U
		{
			[CompilerGenerated]
			get
			{
				return ta4P9RGa7F9;
			}
			[CompilerGenerated]
			set
			{
				ta4P9RGa7F9 = value;
			}
		}

		public string Position
		{
			[CompilerGenerated]
			get
			{
				return w3cP9J6gs4u;
			}
			[CompilerGenerated]
			set
			{
				w3cP9J6gs4u = value;
			}
		}

		public string Suffix
		{
			[CompilerGenerated]
			get
			{
				return h0CP9DGDmbZ;
			}
			[CompilerGenerated]
			set
			{
				h0CP9DGDmbZ = value;
			}
		}

		public BeamSectionContent Data
		{
			[CompilerGenerated]
			get
			{
				return i5qP9bqpBiG;
			}
			[CompilerGenerated]
			set
			{
				i5qP9bqpBiG = value;
			}
		}

		internal static bool qAlhrX0L07cyUdHmdRyo()
		{
			return xPvdeB0LXhML57yggoSF == null;
		}
	}

	private readonly Action<string> dlgUaIdLR4y;

	private Dictionary<string, int> lxhUay2etsW = new Dictionary<string, int>();

	private static object DnGa9bwwrck7f7NiWmRG;

	public McdBeamSectionCreator(Action<string> action_1 = null)
	{
		dlgUaIdLR4y = action_1;
	}

	private void Log(string msg)
	{
		dlgUaIdLR4y?.Invoke(msg);
	}

	public void CF2UaTu7vH9(Document document_0, View view_0, List<FamilyInstance> list_0, AutoDimRebarMcdViewModel autoDimRebarMcdViewModel_0, HashSet<ElementId> hashSet_0 = null)
	{
		ElementId elementId = autoDimRebarMcdViewModel_0.SelectedSectionType?.Element?.Id;
		if (!(elementId == null))
		{
			Dictionary<int, List<FamilyInstance>> dictionary = elQUaZZOXj1(document_0, view_0, list_0);
			Log($"SectionBuilder: Identified {dictionary.Count} distinct beam chains.");
			lxhUay2etsW.Clear();
			autoDimRebarMcdViewModel_0?.CreatedMcnViewIds?.Clear();
			using TransactionGroup transactionGroup = new TransactionGroup(document_0, "Create Beam Sections");
			transactionGroup.Start();
			try
			{
				List<BeamSectionContent> list = new List<BeamSectionContent>();
				List<Element> collection = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToList();
				List<Element> collection2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToList();
				List<Element> list2 = new List<Element>();
				list2.AddRange(collection);
				list2.AddRange(collection2);
				foreach (KeyValuePair<int, List<FamilyInstance>> item4 in dictionary)
				{
					List<FamilyInstance> value = item4.Value;
					List<SupportAnchorPoint> list6;
					if (!autoDimRebarMcdViewModel_0.IsUseManualGeometry || autoDimRebarMcdViewModel_0.FilteredAnchors == null || autoDimRebarMcdViewModel_0.FilteredAnchors.Count <= 0)
					{
						List<ElementId> list_1 = autoDimRebarMcdViewModel_0.FoundationTypes?.Where((SelectableFamilyItem x) => x.IsSelected).Select((SelectableFamilyItem x) => x.FamilyId).ToList();
						List<SupportAnchorPoint> list3 = ((!autoDimRebarMcdViewModel_0.IsMcnUseFoundationSpan) ? new List<SupportAnchorPoint>() : BeamSupportDetector.v4iUqccU378(document_0, view_0, value, Log, list_1));
						List<SupportAnchorPoint> list4 = ((!autoDimRebarMcdViewModel_0.IsMcnUseColumnSpan && list3.Count != 0) ? new List<SupportAnchorPoint>() : BeamSupportDetector.kmXUqNUD8IB(document_0, view_0, value, Log));
						List<SupportAnchorPoint> list5 = list4.ToList();
						foreach (SupportAnchorPoint voiP9SOuZaT in list3)
						{
							if (!list5.Any((SupportAnchorPoint ca) => Math.Abs(ca.U - voiP9SOuZaT.U) < 0.5))
							{
								list5.Add(voiP9SOuZaT);
							}
						}
						BoundingBoxXYZ boundingBoxXYZ = BeamSupportDetector.tt6UqJ1sEAZ(value, view_0);
						if (boundingBoxXYZ != null)
						{
							double IerP95INQR7 = boundingBoxXYZ.Min.X;
							double KDEP9uwJOov = boundingBoxXYZ.Max.X;
							if (!list5.Any((SupportAnchorPoint a) => Math.Abs(a.U - IerP95INQR7) < 2.0))
							{
								list5.Add(new SupportAnchorPoint
								{
									U = IerP95INQR7,
									Reference = null,
									fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(view_0, new XYZ(IerP95INQR7, 0.0, 0.0)),
									IsSupport = false
								});
							}
							if (!list5.Any((SupportAnchorPoint a) => Math.Abs(a.U - KDEP9uwJOov) < 2.0))
							{
								list5.Add(new SupportAnchorPoint
								{
									U = KDEP9uwJOov,
									Reference = null,
									fOJUq99JWaB = BeamSupportDetector.E12Uq0tT4pA(view_0, new XYZ(KDEP9uwJOov, 0.0, 0.0)),
									IsSupport = false
								});
							}
						}
						var F6xP9IXXTR0 = (from a in list5
							where a.IsSupport && a.zwYUqxkfXqh != null
							group a by a.zwYUqxkfXqh into g
							select new
							{
								HostId = g.Key,
								MinU = g.Min((SupportAnchorPoint x) => x.U),
								MaxU = g.Max((SupportAnchorPoint x) => x.U)
							} into r
							where r.MaxU > r.MinU + 0.05
							select r).ToList();
						if (F6xP9IXXTR0.Count > 0)
						{
							list5 = list5.Where((SupportAnchorPoint a) => a.IsSupport || !F6xP9IXXTR0.Any(r => !(a.U < r.MinU - 0.05) && a.U <= r.MaxU + 0.05)).ToList();
						}
						list6 = list5.OrderBy((SupportAnchorPoint a) => a.U).ToList();
						Log($"SectionBuilder: Calculated MCN anchors (Columns: {list4.Count}, Foundations: {list3.Count}) -> Total: {list6.Count}");
						if (hashSet_0 != null && hashSet_0.Count > 0)
						{
							list6 = list6.Where((SupportAnchorPoint a) =>
							{
								if (!a.IsSupport)
								{
									return true;
								}
								return a.zwYUqxkfXqh != null && hashSet_0.Contains(a.zwYUqxkfXqh);
							}).ToList();
							Log($"SectionBuilder: Anchors after selection filter: {list6.Count}");
						}
					}
					else
					{
						list6 = autoDimRebarMcdViewModel_0.FilteredAnchors;
						Log($"SectionBuilder: Using MANUAL PRE-FILTERED anchors: {list6.Count}");
					}
					if (list6.Count < 2)
					{
						continue;
					}
					List<Tuple<double, double>> list7 = new List<Tuple<double, double>>();
					if (autoDimRebarMcdViewModel_0.IsUseManualGeometry && autoDimRebarMcdViewModel_0.ManualItems != null)
					{
						foreach (AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh item5 in autoDimRebarMcdViewModel_0.ManualItems.Where((AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh i) => i.Type == AutoDimRebarMcdViewModel.ManualGeometryType.Support))
						{
							double num = Math.Min(item5.StartU, item5.EndU);
							double num2 = Math.Max(item5.StartU, item5.EndU);
							if (num2 - num > 0.01)
							{
								list7.Add(Tuple.Create(num, num2));
							}
						}
					}
					for (int num3 = 0; num3 < list6.Count - 1; num3++)
					{
						SupportAnchorPoint u0bP9gcZfmy = list6[num3];
						SupportAnchorPoint supportAnchorPoint = list6[num3 + 1];
						double num4 = supportAnchorPoint.U - u0bP9gcZfmy.U;
						double u8KP9qbjO8Y = 0.5 * (u0bP9gcZfmy.U + supportAnchorPoint.U);
						if (!list7.Any((Tuple<double, double> z) => !(u8KP9qbjO8Y < z.Item1 - 0.02) && u8KP9qbjO8Y <= z.Item2 + 0.02))
						{
							if (u0bP9gcZfmy.zwYUqxkfXqh != null && supportAnchorPoint.zwYUqxkfXqh != null && u0bP9gcZfmy.zwYUqxkfXqh == supportAnchorPoint.zwYUqxkfXqh)
							{
								if (!value.Any((FamilyInstance b) => b.Id == u0bP9gcZfmy.zwYUqxkfXqh))
								{
									Element element = document_0.GetElement(u0bP9gcZfmy.zwYUqxkfXqh);
									if (element != null && (element.Category.Id.Value == -2001330L || element.Category.Id.Value == -2001320L || element.Category.Id.Value == -2001300L))
									{
										Log($"Skipping internal span of Support {u0bP9gcZfmy.zwYUqxkfXqh} (Width={num4:F2})");
										continue;
									}
								}
								else
								{
									Log($"Internal span check bypassed: Host {u0bP9gcZfmy.zwYUqxkfXqh} is part of the main beam chain.");
								}
							}
							Log($"Processing Span {num3}: Length={num4:F2}, StartU={u0bP9gcZfmy.U:F2}");
							if (!(num4 < 1.0))
							{
								bool num5 = !u0bP9gcZfmy.IsSupport || !supportAnchorPoint.IsSupport;
								List<(string, double)> list8 = new List<(string, double)>();
								double num6 = Math.Min(1.7060367454068242, 0.15 * num4);
								double val = Math.Min(1.9685039370078738, 0.22 * num4);
								double val2 = Math.Min(0.39370078740157477, 0.08 * num4);
								if (!num5)
								{
									if (!autoDimRebarMcdViewModel_0.IsForceAllSections)
									{
										list8.Add(("Left", u0bP9gcZfmy.U + num6));
										if (autoDimRebarMcdViewModel_0 == null || autoDimRebarMcdViewModel_0.IsIncludeMidSpanSection)
										{
											list8.Add(("Center", u0bP9gcZfmy.U + num4 * 0.5));
										}
										list8.Add(("Right", supportAnchorPoint.U - num6));
									}
									else if (!autoDimRebarMcdViewModel_0.UseSectionDistanceMode)
									{
										double num7 = ((!(autoDimRebarMcdViewModel_0.SectionRatio2 <= 0.25) && !(autoDimRebarMcdViewModel_0.SectionRatio2 >= 0.75)) ? autoDimRebarMcdViewModel_0.SectionRatio2 : 0.5);
										list8.Add(("Left", u0bP9gcZfmy.U + num6));
										if (autoDimRebarMcdViewModel_0 == null || autoDimRebarMcdViewModel_0.IsIncludeMidSpanSection)
										{
											list8.Add(("Center", u0bP9gcZfmy.U + num4 * num7));
										}
										list8.Add(("Right", supportAnchorPoint.U - num6));
									}
									else
									{
										double val3 = ((autoDimRebarMcdViewModel_0.SectionDistanceLeftMM <= 10.0) ? num6 : (autoDimRebarMcdViewModel_0.SectionDistanceLeftMM / 304.8));
										double val4 = ((autoDimRebarMcdViewModel_0.SectionDistanceRightMM <= 10.0) ? num6 : (autoDimRebarMcdViewModel_0.SectionDistanceRightMM / 304.8));
										val3 = Math.Max(val2, Math.Min(val, val3));
										val4 = Math.Max(val2, Math.Min(val, val4));
										double num8 = u0bP9gcZfmy.U + val3;
										double num9 = ((!(autoDimRebarMcdViewModel_0.SectionRatio2 <= 0.25) && !(autoDimRebarMcdViewModel_0.SectionRatio2 >= 0.75)) ? autoDimRebarMcdViewModel_0.SectionRatio2 : 0.5);
										double item = u0bP9gcZfmy.U + num4 * num9;
										double num10 = supportAnchorPoint.U - val4;
										if (!(num8 <= u0bP9gcZfmy.U) && num8 < supportAnchorPoint.U)
										{
											list8.Add(("Left", num8));
										}
										if (autoDimRebarMcdViewModel_0 == null || autoDimRebarMcdViewModel_0.IsIncludeMidSpanSection)
										{
											list8.Add(("Center", item));
										}
										if (num10 > u0bP9gcZfmy.U && num10 < supportAnchorPoint.U)
										{
											list8.Add(("Right", num10));
										}
									}
								}
								else
								{
									list8.Add(("Center", u0bP9gcZfmy.U + num4 * 0.5));
								}
								List<Tuple<double, double>> list9 = new List<Tuple<double, double>>();
								if (autoDimRebarMcdViewModel_0.IsUseManualGeometry && autoDimRebarMcdViewModel_0.ManualItems != null)
								{
									foreach (AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh item6 in autoDimRebarMcdViewModel_0.ManualItems.Where((AutoDimRebarMcdViewModel.NjMnBWPebLWkkkbOAVKh i) => i.Type == AutoDimRebarMcdViewModel.ManualGeometryType.Support))
									{
										double item2 = Math.Min(item6.StartU, item6.EndU);
										double item3 = Math.Max(item6.StartU, item6.EndU);
										list9.Add(Tuple.Create(item2, item3));
									}
								}
								foreach (var item7 in list8)
								{
									double Td1P9KT9gQP = item7.Item2;
									if (!list9.Any((Tuple<double, double> z) => !(Td1P9KT9gQP < z.Item1) && Td1P9KT9gQP <= z.Item2))
									{
										if (tkbUa63rWiw(document_0, view_0, value, Td1P9KT9gQP))
										{
											Log($"  [WARNING] Section at U={Td1P9KT9gQP:F2} is inside Column. (Allowed by settings)");
										}
										FamilyInstance familyInstance = cUnUaQtAHXG(document_0, view_0, value, Td1P9KT9gQP);
										if (familyInstance == null)
										{
											continue;
										}
										XYZ xYZ = OYbUaPkoJ39(document_0, view_0, familyInstance, Td1P9KT9gQP);
										string text = $"TEMP_SEC_{Guid.NewGuid()}";
										ElementId elementId2 = ElementId.InvalidElementId;
										using (Transaction transaction = new Transaction(document_0, "Create Temp View"))
										{
											transaction.Start();
											elementId2 = CreateSectionView(document_0, view_0, familyInstance, xYZ, elementId, text, autoDimRebarMcdViewModel_0);
											transaction.Commit();
										}
										if (elementId2 == ElementId.InvalidElementId || !(document_0.GetElement(elementId2) is ViewSection viewSection))
										{
											continue;
										}
										BeamSectionContent beamSectionContent2 = null;
										using (Transaction transaction2 = new Transaction(document_0, "Analyze Content"))
										{
											transaction2.Start();
											try
											{
												if (viewSection.ViewTemplateId == ElementId.InvalidElementId)
												{
													viewSection.DetailLevel = ViewDetailLevel.Fine;
												}
											}
											catch
											{
											}
											document_0.Regenerate();
											beamSectionContent2 = gasUaDNIAxf(document_0, viewSection, familyInstance, autoDimRebarMcdViewModel_0, value);
											transaction2.Commit();
										}
										BeamSectionContent beamSectionContent3 = null;
										foreach (BeamSectionContent item8 in list)
										{
											if (MIpUarruPGT(beamSectionContent2, item8, autoDimRebarMcdViewModel_0))
											{
												beamSectionContent3 = item8;
												break;
											}
										}
										using Transaction transaction3 = new Transaction(document_0, "Finalize Temp View");
										transaction3.Start();
										if (beamSectionContent3 != null)
										{
											if (!QbLUaRUoL2N(document_0, view_0, familyInstance, xYZ, autoDimRebarMcdViewModel_0, beamSectionContent3.ViewId))
											{
												Log($"Could not create Reference to {beamSectionContent3.ViewId}. Keeping Temp View.");
												beamSectionContent3 = null;
											}
											else
											{
												try
												{
													document_0.Delete(elementId2);
												}
												catch
												{
												}
											}
										}
										object obj3;
										if (beamSectionContent3 == null)
										{
											Log("No match found for " + text + ". Keeping as new Unique View.");
											if (!string.IsNullOrWhiteSpace(autoDimRebarMcdViewModel_0?.OverrideBeamMark))
											{
												obj3 = autoDimRebarMcdViewModel_0.OverrideBeamMark.Trim();
											}
											else
											{
												Parameter parameter = familyInstance.LookupParameter("Mark");
												if (parameter != null)
												{
													obj3 = parameter.AsString();
													if (obj3 != null)
													{
														goto IL_0785;
													}
												}
												else
												{
													obj3 = null;
												}
												obj3 = "Unknown";
											}
											goto IL_0785;
										}
										goto IL_09e2;
										IL_0785:
										string text2 = (string)obj3;
										if (!lxhUay2etsW.ContainsKey(text2))
										{
											lxhUay2etsW[text2] = 0;
										}
										lxhUay2etsW[text2]++;
										int value2 = lxhUay2etsW[text2];
										string text3 = $"{text2}_MCN{value2}";
										string text4 = text3;
										if (wdEUaJ0vh0Q(document_0, text4))
										{
											char c = 'a';
											while (wdEUaJ0vh0Q(document_0, text4) && c <= 'z')
											{
												text4 = $"{text3}{c}";
												c = (char)(c + 1);
											}
										}
										try
										{
											viewSection.Name = text4;
											viewSection.Name = text4;
											LBJUa32AyjQ(viewSection, autoDimRebarMcdViewModel_0);
											document_0.Regenerate();
											try
											{
												Parameter parameter2 = ((Element)viewSection).get_Parameter(BuiltInParameter.VIEW_DESCRIPTION);
												if (parameter2 != null && !parameter2.IsReadOnly)
												{
													parameter2.Set($"MẶT CẮT {value2}-{value2}");
												}
											}
											catch
											{
											}
											autoDimRebarMcdViewModel_0?.CreatedMcnViewIds?.Add(elementId2);
											beamSectionContent2.ViewId = elementId2;
											list.Add(beamSectionContent2);
											try
											{
												AutoMcnDamService autoMcnDamService = new AutoMcnDamService();
												AutoMcnDamViewModel nSxTAkUE68ZPpFFpaKqV_ = autoDimRebarMcdViewModel_0.McnConfig ?? new AutoMcnDamViewModel(new UIDocument(document_0));
												autoMcnDamService.k2vUEsmjCDL(document_0, viewSection, familyInstance, list2, nSxTAkUE68ZPpFFpaKqV_);
												Log("AutoMcnDam: Successfully detailed MCN View " + text4);
											}
											catch (Exception ex)
											{
												Log("AutoMcnDam Detailing Warning on " + text4 + ": " + ex.Message);
											}
										}
										catch (Exception ex2)
										{
											Log("Rename failed/Store failed: " + ex2.Message);
										}
										goto IL_09e2;
										IL_09e2:
										transaction3.Commit();
									}
									else
									{
										Log($"  [SKIP] Section at U={Td1P9KT9gQP:F2} is inside Exclusion Zone.");
									}
								}
							}
							else
							{
								Log("Span too short, skipping.");
							}
						}
						else
						{
							Log($"Skipping manual support zone [{u0bP9gcZfmy.U:F2}, {supportAnchorPoint.U:F2}]");
						}
					}
				}
				if (list.Any() && (autoDimRebarMcdViewModel_0 == null || autoDimRebarMcdViewModel_0.IsPlaceOnSheet))
				{
					using Transaction transaction4 = new Transaction(document_0, "Place Beam Sections On Sheet");
					transaction4.Start();
					rSnUa2aGWOv(document_0, list.Select((BeamSectionContent s) => s.ViewId).ToList(), view_0, autoDimRebarMcdViewModel_0);
					transaction4.Commit();
				}
				transactionGroup.Assimilate();
				if (!autoDimRebarMcdViewModel_0.SuppressSuccessMessage)
				{
					TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_CompletedReactiveAnalysis);
				}
				return;
			}
			catch (Exception ex3)
			{
				Log("Global Execute Error: " + ex3.Message + " \n " + ex3.StackTrace);
				transactionGroup.RollBack();
				return;
			}
		}
		Log("SectionBuilder: No Section View Type selected.");
		TaskDialog.Show("Warning", Strings.Common_Msg_NotSelectedViewSection);
	}

	private void LBJUa32AyjQ(ViewSection viewSection_0, AutoDimRebarMcdViewModel autoDimRebarMcdViewModel_0 = null)
	{
		try
		{
			int int_ = ((autoDimRebarMcdViewModel_0?.McnConfig != null && autoDimRebarMcdViewModel_0.McnConfig.ViewScale > 0) ? autoDimRebarMcdViewModel_0.McnConfig.ViewScale : 25);
			BeamSectionHelper.lBwUSZsvVk8(viewSection_0.Document, viewSection_0, int_);
			if (viewSection_0.ViewTemplateId == ElementId.InvalidElementId)
			{
				int scale = ((autoDimRebarMcdViewModel_0?.McnConfig != null && autoDimRebarMcdViewModel_0.McnConfig.ViewScale > 0) ? autoDimRebarMcdViewModel_0.McnConfig.ViewScale : 25);
				viewSection_0.Scale = scale;
			}
		}
		catch
		{
		}
	}

	private Dictionary<int, List<FamilyInstance>> elQUaZZOXj1(Document document_0, View view_0, List<FamilyInstance> list_0)
	{
		Dictionary<int, List<FamilyInstance>> dictionary = new Dictionary<int, List<FamilyInstance>>();
		int num = 0;
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (FamilyInstance item in list_0)
		{
			if (hashSet.Contains(item.Id))
			{
				continue;
			}
			dictionary[num] = new List<FamilyInstance> { item };
			hashSet.Add(item.Id);
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox(view_0);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			double num2 = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
			double num3 = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0;
			foreach (FamilyInstance item2 in list_0)
			{
				if (hashSet.Contains(item2.Id))
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item2).get_BoundingBox(view_0);
				if (boundingBoxXYZ2 != null)
				{
					double num4 = (boundingBoxXYZ2.Min.Y + boundingBoxXYZ2.Max.Y) / 2.0;
					double num5 = (boundingBoxXYZ2.Min.Z + boundingBoxXYZ2.Max.Z) / 2.0;
					if (Math.Abs(num2 - num4) < 5.0 && Math.Abs(num3 - num5) < 2.0)
					{
						dictionary[num].Add(item2);
						hashSet.Add(item2.Id);
					}
				}
			}
			num++;
		}
		return dictionary;
	}

	private XYZ OYbUaPkoJ39(Document document_0, View view_0, FamilyInstance familyInstance_0, double double_0)
	{
		XYZ origin = view_0.Origin;
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		XYZ viewDirection = view_0.ViewDirection;
		XYZ xYZ = origin + rightDirection * double_0;
		if (familyInstance_0 != null)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(view_0) ?? ((Element)familyInstance_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ2 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - view_0.Origin;
				double num = xYZ2.DotProduct(upDirection);
				double num2 = xYZ2.DotProduct(viewDirection);
				xYZ = xYZ + upDirection * num + viewDirection * num2;
			}
		}
		return xYZ;
	}

	private ElementId CreateSectionView(Document doc, View parentView, FamilyInstance beam, XYZ center, ElementId viewTypeId, string viewName, AutoDimRebarMcdViewModel vm)
	{
		XYZ rightDirection = parentView.RightDirection;
		XYZ upDirection = parentView.UpDirection;
		XYZ xYZ = rightDirection;
		XYZ xYZ2 = upDirection;
		XYZ basisX = xYZ2.CrossProduct(xYZ);
		Transform identity = Transform.Identity;
		identity.Origin = center;
		identity.BasisX = basisX;
		identity.BasisY = xYZ2;
		identity.BasisZ = xYZ;
		BoundingBoxXYZ boundingBoxXYZ = new BoundingBoxXYZ();
		boundingBoxXYZ.Transform = identity;
		double num = vm.SectionCropOffsetTop / 304.8;
		double num2 = vm.SectionCropOffsetBottom / 304.8;
		double num3 = vm.SectionCropOffsetSide / 304.8;
		double z = vm.SectionFarClipOffset / 304.8;
		double num4 = 1.0;
		double num5 = 2.0;
		if (beam != null)
		{
			num4 = beam.Symbol.LookupParameter("b")?.AsDouble() ?? beam.Symbol.LookupParameter("Width")?.AsDouble() ?? 1.0;
			num5 = beam.Symbol.LookupParameter("h")?.AsDouble() ?? beam.Symbol.LookupParameter("Height")?.AsDouble() ?? 2.0;
		}
		boundingBoxXYZ.Min = new XYZ((0.0 - num4) / 2.0 - num3, (0.0 - num5) / 2.0 - num2, 0.0);
		boundingBoxXYZ.Max = new XYZ(num4 / 2.0 + num3, num5 / 2.0 + num, z);
		try
		{
			ViewFamilyType viewFamilyType = doc.GetElement(viewTypeId) as ViewFamilyType;
			ViewSection viewSection = null;
			if (viewFamilyType == null || viewFamilyType.ViewFamily != ViewFamily.Detail)
			{
				viewSection = ViewSection.CreateSection(doc, viewTypeId, boundingBoxXYZ);
			}
			else
			{
				try
				{
					viewSection = ViewSection.CreateSection(doc, viewTypeId, boundingBoxXYZ);
				}
				catch (Autodesk.Revit.Exceptions.ArgumentException)
				{
					viewSection = ViewSection.CreateDetail(doc, viewTypeId, boundingBoxXYZ);
				}
			}
			if (viewSection != null)
			{
				try
				{
					viewSection.Name = viewName;
				}
				catch
				{
				}
				viewSection.CropBoxVisible = false;
				try
				{
					object obj2;
					if (vm != null)
					{
						AutoDimRebarMcdViewModel.MFUkI7PePMNDEcju9o35 selectedMcnViewTemplate = vm.SelectedMcnViewTemplate;
						if (selectedMcnViewTemplate == null)
						{
							obj2 = null;
						}
						else
						{
							View element = selectedMcnViewTemplate.Element;
							if (element == null)
							{
								obj2 = null;
							}
							else
							{
								obj2 = element.Id;
								if (obj2 != null)
								{
									goto IL_01cb;
								}
							}
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = ElementId.InvalidElementId;
					goto IL_01cb;
					IL_01cb:
					ElementId elementId = (viewSection.ViewTemplateId = (ElementId)obj2);
					if (elementId == ElementId.InvalidElementId)
					{
						try
						{
							viewSection.DetailLevel = ViewDetailLevel.Fine;
						}
						catch
						{
						}
					}
				}
				catch
				{
				}
				LBJUa32AyjQ(viewSection, vm);
				return viewSection.Id;
			}
		}
		catch (Exception ex2)
		{
			Log("CreateSectionView Failed: " + ex2.Message);
		}
		return ElementId.InvalidElementId;
	}

	private bool QbLUaRUoL2N(Document document_0, View view_0, FamilyInstance familyInstance_0, XYZ xyz_0, AutoDimRebarMcdViewModel autoDimRebarMcdViewModel_0, ElementId elementId_0)
	{
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		upDirection.CrossProduct(rightDirection);
		double num = 2.0;
		if (familyInstance_0 != null)
		{
			Parameter parameter = familyInstance_0.Symbol.LookupParameter("b");
			if (parameter != null)
			{
				parameter.AsDouble();
			}
			else
			{
				familyInstance_0.Symbol.LookupParameter("Width")?.AsDouble();
			}
			num = familyInstance_0.Symbol.LookupParameter("h")?.AsDouble() ?? familyInstance_0.Symbol.LookupParameter("Height")?.AsDouble() ?? 2.0;
		}
		double num2 = autoDimRebarMcdViewModel_0.SectionCropOffsetTop / 304.8;
		double num3 = autoDimRebarMcdViewModel_0.SectionCropOffsetBottom / 304.8;
		XYZ headPoint = xyz_0 + upDirection * (num / 2.0 + num2);
		XYZ tailPoint = xyz_0 - upDirection * (num / 2.0 + num3);
		try
		{
			ViewSection.CreateReferenceSection(document_0, view_0.Id, elementId_0, headPoint, tailPoint);
			return true;
		}
		catch (Exception ex)
		{
			Log("CreateReferenceSectionView Failed: " + ex.Message);
			return false;
		}
	}

	private bool wdEUaJ0vh0Q(Document document_0, string string_0)
	{
		return new FilteredElementCollector(document_0).OfClass(typeof(View)).WhereElementIsNotElementType().Any((Element x) => x.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
	}

	private BeamSectionContent gasUaDNIAxf(Document document_0, ViewSection viewSection_0, FamilyInstance familyInstance_0, AutoDimRebarMcdViewModel autoDimRebarMcdViewModel_0, List<FamilyInstance> list_0 = null)
	{
		BeamSectionContent beamSectionContent2 = new BeamSectionContent();
		if (viewSection_0 == null || familyInstance_0 == null)
		{
			return beamSectionContent2;
		}
		BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
		double beamCenterZ = ((boundingBoxXYZ == null) ? viewSection_0.Origin.Z : ((boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0));
		beamSectionContent2.BeamCenterZ = beamCenterZ;
		if (autoDimRebarMcdViewModel_0.IsCompareGeometry)
		{
			FamilySymbol symbol = familyInstance_0.Symbol;
			beamSectionContent2.B = symbol.LookupParameter("b")?.AsDouble() ?? symbol.LookupParameter("Width")?.AsDouble() ?? 0.0;
			beamSectionContent2.H = symbol.LookupParameter("h")?.AsDouble() ?? symbol.LookupParameter("Height")?.AsDouble() ?? 0.0;
		}
		HashSet<long> hashSet = new HashSet<long>();
		hashSet.Add(familyInstance_0.Id.bqynAg4Pog4());
		if (list_0 != null)
		{
			foreach (FamilyInstance item in list_0)
			{
				if (item != null && item.IsValidObject)
				{
					hashSet.Add(item.Id.bqynAg4Pog4());
				}
			}
		}
		Dictionary<long, Element> dictionary = new Dictionary<long, Element>();
		try
		{
			foreach (Element item2 in new FilteredElementCollector(document_0, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().ToElements())
			{
				if (item2 != null && item2.IsValidObject)
				{
					dictionary[item2.Id.bqynAg4Pog4()] = item2;
				}
			}
		}
		catch
		{
		}
		foreach (FamilyInstance item3 in (list_0 != null && list_0.Count > 0) ? list_0 : new List<FamilyInstance> { familyInstance_0 })
		{
			if (item3 == null || !item3.IsValidObject)
			{
				continue;
			}
			try
			{
				RebarHostData rebarHostData = RebarHostData.GetRebarHostData(item3);
				if (rebarHostData == null)
				{
					continue;
				}
				foreach (Rebar item4 in rebarHostData.GetRebarsInHost())
				{
					if (item4 != null && item4.IsValidObject)
					{
						dictionary[item4.Id.bqynAg4Pog4()] = item4;
					}
				}
			}
			catch
			{
			}
		}
		XYZ origin = viewSection_0.Origin;
		XYZ source = viewSection_0.ViewDirection.Normalize();
		XYZ source2 = viewSection_0.UpDirection.Normalize();
		double num = ((boundingBoxXYZ == null) ? 0.0 : ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5 - origin).DotProduct(source2));
		Parameter parameter = familyInstance_0.LookupParameter("Length");
		if (parameter != null)
		{
			if (parameter != null)
			{
				goto IL_0213;
			}
		}
		else
		{
			parameter = familyInstance_0.LookupParameter("Cut Length");
			if (parameter != null)
			{
				goto IL_0213;
			}
		}
		double num2 = 10.0;
		goto IL_0218;
		IL_0213:
		num2 = parameter.AsDouble();
		goto IL_0218;
		IL_0218:
		double num3 = num2;
		foreach (Element value in dictionary.Values)
		{
			Rebar rebar = value as Rebar;
			RebarInSystem rebarInSystem = value as RebarInSystem;
			ElementId elementId = ElementId.InvalidElementId;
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
			if (elementId == ElementId.InvalidElementId || !hashSet.Contains(elementId.bqynAg4Pog4()))
			{
				continue;
			}
			double num4 = value.LookupParameter("Bar Diameter")?.AsDouble() ?? value.LookupParameter("BoQ - Diameter")?.AsDouble() ?? 0.0;
			if (!(num4 > 0.0) && rebar != null && document_0.GetElement(rebar.GetTypeId()) is RebarBarType rebarBarType)
			{
				num4 = rebarBarType.BarNominalDiameter;
			}
			Parameter parameter2 = value.get_Parameter(BuiltInParameter.REBAR_NUMBER);
			object obj5;
			if (parameter2 != null)
			{
				obj5 = parameter2.AsString();
				if (obj5 != null)
				{
					goto IL_02ce;
				}
			}
			else
			{
				obj5 = null;
			}
			Parameter parameter3 = value.LookupParameter("Rebar Number");
			if (parameter3 != null)
			{
				obj5 = parameter3.AsString();
				if (obj5 != null)
				{
					goto IL_02ce;
				}
			}
			else
			{
				obj5 = null;
			}
			obj5 = "";
			goto IL_02ce;
			IL_052e:
			object obj6;
			string text = (string)obj6;
			goto IL_0322;
			IL_02ce:
			string rebarNumber = (string)obj5;
			double num5 = value.get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH)?.AsDouble() ?? value.LookupParameter("Bar Length")?.AsDouble() ?? 0.0;
			Parameter parameter4 = value.LookupParameter("@HT_RebarTag");
			object obj7;
			if (parameter4 != null)
			{
				obj7 = parameter4.AsString();
				if (obj7 != null)
				{
					goto IL_030b;
				}
			}
			else
			{
				obj7 = null;
			}
			obj7 = "";
			goto IL_030b;
			IL_0596:
			object obj8;
			text = (string)obj8;
			goto IL_0322;
			IL_0333:
			bool flag;
			string text2;
			if (!flag && !string.IsNullOrEmpty(text2) && text2.StartsWith("Dai", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			if (!flag)
			{
				bool flag2 = false;
				double num6 = 0.0;
				if (rebar != null)
				{
					try
					{
						IList<Curve> centerlineCurves = rebar.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
						if (centerlineCurves != null && centerlineCurves.Count > 0)
						{
							foreach (Curve item5 in centerlineCurves)
							{
								XYZ endPoint = item5.GetEndPoint(0);
								XYZ endPoint2 = item5.GetEndPoint(1);
								double num7 = (endPoint - origin).DotProduct(source);
								double num8 = (endPoint2 - origin).DotProduct(source);
								double num9 = Math.Min(num7, num8);
								double num10 = Math.Max(num7, num8);
								if (num9 <= 0.08 && num10 >= -0.08 && !(Math.Abs(num8 - num7) <= 0.05))
								{
									double num11 = (0.0 - num7) / (num8 - num7);
									if (!(num11 >= 0.0))
									{
										num11 = 0.0;
									}
									if (!(num11 <= 1.0))
									{
										num11 = 1.0;
									}
									num6 = (endPoint + (endPoint2 - endPoint) * num11 - origin).DotProduct(source2);
									flag2 = true;
									break;
								}
							}
						}
					}
					catch
					{
					}
				}
				if (!flag2)
				{
					continue;
				}
				bool isTop = num6 > num;
				bool flag3 = false;
				bool flag4;
				if (string.IsNullOrEmpty(text2))
				{
					flag4 = num5 > num3 * 0.7;
				}
				else if (text2.IndexOf("ThepGia", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (text2.IndexOf("ThepChu", StringComparison.OrdinalIgnoreCase) < 0)
					{
						if (text2.IndexOf("GiaCuong", StringComparison.OrdinalIgnoreCase) < 0)
						{
							flag4 = num5 > num3 * 0.7;
						}
						else
						{
							flag4 = false;
							if (text2.IndexOf("Tren", StringComparison.OrdinalIgnoreCase) < 0)
							{
								if (text2.IndexOf("Duoi", StringComparison.OrdinalIgnoreCase) >= 0)
								{
									isTop = false;
								}
							}
							else
							{
								isTop = true;
							}
						}
					}
					else
					{
						flag4 = true;
						if (text2.IndexOf("Tren", StringComparison.OrdinalIgnoreCase) < 0)
						{
							if (text2.IndexOf("Duoi", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								isTop = false;
							}
						}
						else
						{
							isTop = true;
						}
					}
				}
				else
				{
					flag3 = true;
					flag4 = false;
				}
				int quantity = ((rebar == null || rebar.Quantity <= 0) ? 1 : rebar.Quantity);
				RebarInfo rebarInfo = new RebarInfo
				{
					Diameter = num4,
					Quantity = quantity,
					RebarNumber = rebarNumber,
					Shape = ((!flag3) ? text : "SIDE"),
					Length = num5,
					IsMain = flag4,
					IsExtra = !flag4,
					IsTop = isTop,
					IsSide = flag3
				};
				if (!rebarInfo.IsMain)
				{
					beamSectionContent2.ExtraBars.Add(rebarInfo);
				}
				else
				{
					beamSectionContent2.MainBars.Add(rebarInfo);
				}
			}
			else
			{
				if (!autoDimRebarMcdViewModel_0.IsCompareStirrup)
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ2 = value.get_BoundingBox((View)null);
				double num12 = double.MaxValue;
				double num13 = double.MinValue;
				if (boundingBoxXYZ2 != null)
				{
					XYZ[] array = new XYZ[8]
					{
						boundingBoxXYZ2.Min,
						boundingBoxXYZ2.Max,
						new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Max.Z),
						new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Min.Z),
						new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Min.Z),
						new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Max.Z),
						new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Max.Z),
						new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Min.Z)
					};
					for (int i = 0; i < array.Length; i++)
					{
						double num14 = (array[i] - origin).DotProduct(source);
						if (!(num14 >= num12))
						{
							num12 = num14;
						}
						if (!(num14 <= num13))
						{
							num13 = num14;
						}
					}
				}
				if (boundingBoxXYZ2 != null && (num12 > 0.16 || num13 < -0.16))
				{
					continue;
				}
				double distanceToCut = 0.0;
				if (boundingBoxXYZ2 != null)
				{
					if (0.0 >= num12)
					{
						distanceToCut = ((!(0.0 <= num13)) ? (0.0 - num13) : 0.0);
					}
					else
					{
						distanceToCut = num12;
					}
				}
				string typeName = $"D{(int)Math.Round(num4 * 304.8)}_{text}";
				StirrupInfo stirrupInfo = new StirrupInfo
				{
					TypeName = typeName,
					DistanceToCut = distanceToCut
				};
				double num15 = 0.0;
				if (rebar == null)
				{
					num15 = value.LookupParameter("Rebar Set Bar Spacing")?.AsDouble() ?? value.LookupParameter("Spacing")?.AsDouble() ?? 0.0;
				}
				else
				{
					RebarLayoutRule layoutRule = rebar.LayoutRule;
					if (layoutRule == RebarLayoutRule.FixedNumber || layoutRule == RebarLayoutRule.MaximumSpacing || layoutRule == RebarLayoutRule.MinimumClearSpacing || layoutRule == RebarLayoutRule.NumberWithSpacing)
					{
						num15 = rebar.LookupParameter("Rebar Set Bar Spacing")?.AsDouble() ?? 0.0;
						if (num15 == 0.0)
						{
							num15 = rebar.MaxSpacing;
						}
					}
				}
				stirrupInfo.Spacing = num15;
				beamSectionContent2.Stirrups.Add(stirrupInfo);
			}
			continue;
			IL_030b:
			text2 = (string)obj7;
			text = "";
			if (rebar == null || !(rebar.GetShapeId() != ElementId.InvalidElementId))
			{
				if (rebarInSystem != null)
				{
					Parameter parameter5 = ((Element)rebarInSystem).get_Parameter(BuiltInParameter.REBAR_SHAPE);
					if (parameter5 != null && parameter5.HasValue)
					{
						ElementId elementId2 = parameter5.AsElementId();
						if (elementId2 != ElementId.InvalidElementId)
						{
							RebarShape obj10 = document_0.GetElement(elementId2) as RebarShape;
							if (obj10 != null)
							{
								obj8 = obj10.Name;
								if (obj8 != null)
								{
									goto IL_0596;
								}
							}
							else
							{
								obj8 = null;
							}
							obj8 = "";
							goto IL_0596;
						}
					}
				}
				goto IL_0322;
			}
			RebarShape obj11 = document_0.GetElement(rebar.GetShapeId()) as RebarShape;
			if (obj11 != null)
			{
				obj6 = obj11.Name;
				if (obj6 != null)
				{
					goto IL_052e;
				}
			}
			else
			{
				obj6 = null;
			}
			obj6 = "";
			goto IL_052e;
			IL_0322:
			flag = false;
			if (rebar == null)
			{
				if (rebarInSystem != null)
				{
					string name = rebarInSystem.Name;
					if (name == null || name.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) < 0)
					{
						string name2 = rebarInSystem.Name;
						if (name2 == null || name2.IndexOf("Đai", StringComparison.OrdinalIgnoreCase) < 0)
						{
							goto IL_0333;
						}
					}
					flag = true;
				}
			}
			else
			{
				flag = FtkUahA6u8v(rebar, viewSection_0);
			}
			goto IL_0333;
		}
		return beamSectionContent2;
	}

	private List<Element> RrCUabxpdcK(Document document_0, XYZ xyz_0, XYZ xyz_1, FamilyInstance familyInstance_0)
	{
		List<Element> list = new List<Element>();
		BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(xyz_0 - new XYZ(5.0, 5.0, 5.0), xyz_0 + new XYZ(5.0, 5.0, 5.0)));
		foreach (Element item in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Rebar).WherePasses(filter).ToElements())
		{
			Element element = null;
			Rebar rebar = item as Rebar;
			RebarInSystem rebarInSystem = item as RebarInSystem;
			if (rebar == null)
			{
				if (rebarInSystem != null)
				{
					element = document_0.GetElement(rebarInSystem.GetHostId());
				}
			}
			else
			{
				element = document_0.GetElement(rebar.GetHostId());
			}
			if (element == null || element.Category.Id.Value != -2001320L)
			{
				continue;
			}
			bool flag = false;
			if (rebar == null)
			{
				if (rebarInSystem != null)
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)rebarInSystem).get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						double num = double.MaxValue;
						double num2 = double.MinValue;
						_ = new XYZ[6]
						{
							boundingBoxXYZ.Min,
							boundingBoxXYZ.Max,
							new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
							new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
							new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
							new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z)
						};
						foreach (XYZ item2 in new List<XYZ>
						{
							boundingBoxXYZ.Min,
							boundingBoxXYZ.Max,
							new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
							new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
							new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
							new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
							new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
							new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z)
						})
						{
							double num3 = (item2 - xyz_0).DotProduct(xyz_1);
							if (!(num3 >= num))
							{
								num = num3;
							}
							if (num3 > num2)
							{
								num2 = num3;
							}
						}
						if (num <= 0.05 && num2 >= -0.05)
						{
							flag = true;
						}
					}
				}
			}
			else
			{
				bool flag2 = false;
				bool flag3 = false;
				Log($"[TraceRebar] Id={rebar.Id} Name={rebar.Name} Type={rebar.Document.GetElement(rebar.GetTypeId())?.Name}");
				try
				{
					ElementId shapeId = rebar.GetShapeId();
					if (shapeId != ElementId.InvalidElementId && document_0.GetElement(shapeId) is RebarShape { RebarStyle: RebarStyle.StirrupTie })
					{
						flag3 = true;
					}
				}
				catch
				{
				}
				if (!flag3 && (rebar.Name.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || rebar.Name.IndexOf("Đai", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					flag3 = true;
				}
				try
				{
					ElementId shapeId2 = rebar.GetShapeId();
					string name;
					object obj2;
					if (!(shapeId2 != ElementId.InvalidElementId))
					{
						name = rebar.Name;
						Element element2 = document_0.GetElement(rebar.GetTypeId());
						if (element2 != null)
						{
							obj2 = element2.Name;
							if (obj2 != null)
							{
								goto IL_0212;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = "";
						goto IL_0212;
					}
					if (document_0.GetElement(shapeId2) is RebarShape { RebarStyle: RebarStyle.StirrupTie })
					{
						flag2 = true;
					}
					goto end_IL_01da;
					IL_0212:
					string text = (string)obj2;
					if (name.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Đai", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Đai", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						flag2 = true;
					}
					end_IL_01da:;
				}
				catch
				{
				}
				if (!flag2)
				{
					try
					{
						foreach (Curve centerlineCurf in rebar.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0))
						{
							XYZ endPoint = centerlineCurf.GetEndPoint(0);
							XYZ endPoint2 = centerlineCurf.GetEndPoint(1);
							double num4 = (endPoint - xyz_0).DotProduct(xyz_1);
							double num5 = (endPoint2 - xyz_0).DotProduct(xyz_1);
							if (!(num4 * num5 > 0.0001))
							{
								flag = true;
								break;
							}
						}
					}
					catch
					{
					}
				}
				else
				{
					flag = true;
				}
			}
			if (flag)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private BeamSectionContent PjGUavU2wwd(Document document_0, View view_0, List<FamilyInstance> list_0, double double_0, AutoDimRebarMcdViewModel autoDimRebarMcdViewModel_0)
	{
		BeamSectionContent beamSectionContent2 = new BeamSectionContent();
		FamilyInstance familyInstance = cUnUaQtAHXG(document_0, view_0, list_0, double_0);
		if (familyInstance != null)
		{
			if (autoDimRebarMcdViewModel_0.IsCompareGeometry)
			{
				FamilySymbol symbol = familyInstance.Symbol;
				beamSectionContent2.B = symbol.LookupParameter("b")?.AsDouble() ?? 0.0;
				beamSectionContent2.H = symbol.LookupParameter("h")?.AsDouble() ?? 0.0;
				BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					beamSectionContent2.BeamCenterZ = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0;
				}
			}
			{
				foreach (Rebar item in HPMUawQd8NH(document_0, view_0, familyInstance, double_0))
				{
					bool flag = false;
					try
					{
						IList<Curve> centerlineCurves = item.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
						if (centerlineCurves != null && centerlineCurves.Count > 0)
						{
							XYZ viewDirection = view_0.ViewDirection;
							foreach (Curve item2 in centerlineCurves)
							{
								if (item2 is Line line && !(Math.Abs(line.Direction.DotProduct(viewDirection)) <= 0.5))
								{
									flag = true;
									break;
								}
							}
						}
					}
					catch
					{
					}
					if (!flag)
					{
						if (!FtkUahA6u8v(item, view_0))
						{
							yDrUaBlIc7Y(document_0, item, familyInstance, view_0, beamSectionContent2);
						}
						else
						{
							if (!autoDimRebarMcdViewModel_0.IsCompareStirrup)
							{
								continue;
							}
							StirrupInfo stirrupInfo = new StirrupInfo
							{
								TypeName = item.Name
							};
							RebarLayoutRule layoutRule = item.LayoutRule;
							if (layoutRule == RebarLayoutRule.FixedNumber || layoutRule == RebarLayoutRule.MaximumSpacing || layoutRule == RebarLayoutRule.MinimumClearSpacing || layoutRule == RebarLayoutRule.NumberWithSpacing)
							{
								stirrupInfo.Spacing = item.LookupParameter("Rebar Set Bar Spacing")?.AsDouble() ?? 0.0;
								if (stirrupInfo.Spacing == 0.0)
								{
									stirrupInfo.Spacing = item.MaxSpacing;
								}
							}
							beamSectionContent2.Stirrups.Add(stirrupInfo);
						}
					}
					else
					{
						yDrUaBlIc7Y(document_0, item, familyInstance, view_0, beamSectionContent2);
					}
				}
				return beamSectionContent2;
			}
		}
		return beamSectionContent2;
	}

	private void yDrUaBlIc7Y(Document document_0, Rebar rebar_0, FamilyInstance familyInstance_0, View view_0, BeamSectionContent beamSectionContent_0)
	{
		double diameter = rebar_0.LookupParameter("Bar Diameter")?.AsDouble() ?? 0.0;
		Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_NUMBER);
		object obj;
		if (parameter == null)
		{
			obj = null;
		}
		else
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0051;
			}
		}
		Parameter parameter2 = rebar_0.LookupParameter("Rebar Number");
		if (parameter2 != null)
		{
			obj = parameter2.AsString();
			if (obj != null)
			{
				goto IL_0051;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_0051;
		IL_00c5:
		object obj2;
		string shape = (string)obj2;
		goto IL_00c7;
		IL_00c7:
		string rebarNumber;
		double length;
		RebarInfo rebarInfo = new RebarInfo
		{
			Diameter = diameter,
			RebarNumber = rebarNumber,
			Shape = shape,
			Length = length,
			IsMain = kmJUaGDifNf(rebar_0, familyInstance_0),
			IsExtra = !kmJUaGDifNf(rebar_0, familyInstance_0)
		};
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return;
			}
			_ = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0;
			bool flag = false;
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves != null)
			{
				XYZ viewDirection = view_0.ViewDirection;
				double num = -1.0;
				foreach (Curve item in centerlineCurves)
				{
					if (item is Line line && Math.Abs(line.Direction.DotProduct(viewDirection)) > 0.5 && line.Length > num)
					{
						num = line.Length;
						_ = (line.GetEndPoint(0).Z + line.GetEndPoint(1).Z) / 2.0;
						flag = true;
					}
				}
			}
			if (!flag)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)rebar_0).get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					_ = (boundingBoxXYZ2.Min.Z + boundingBoxXYZ2.Max.Z) / 2.0;
				}
			}
		}
		catch
		{
		}
		if (rebarInfo.IsMain)
		{
			beamSectionContent_0.MainBars.Add(rebarInfo);
		}
		else
		{
			beamSectionContent_0.ExtraBars.Add(rebarInfo);
		}
		return;
		IL_0051:
		rebarNumber = (string)obj;
		length = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH)?.AsDouble() ?? rebar_0.LookupParameter("Bar Length")?.AsDouble() ?? 0.0;
		shape = "";
		if (rebar_0.GetShapeId() != ElementId.InvalidElementId)
		{
			RebarShape obj4 = document_0.GetElement(rebar_0.GetShapeId()) as RebarShape;
			if (obj4 != null)
			{
				obj2 = obj4.Name;
				if (obj2 != null)
				{
					goto IL_00c5;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_00c5;
		}
		goto IL_00c7;
	}

	private bool kmJUaGDifNf(Rebar rebar_0, FamilyInstance familyInstance_0)
	{
		Parameter parameter = familyInstance_0.LookupParameter("Length");
		if (parameter != null)
		{
			if (parameter == null)
			{
				goto IL_0012;
			}
		}
		else
		{
			parameter = familyInstance_0.LookupParameter("Cut Length");
			if (parameter == null)
			{
				goto IL_0012;
			}
		}
		double num = parameter.AsDouble();
		goto IL_001c;
		IL_001c:
		double num2 = num;
		return (((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH)?.AsDouble() ?? rebar_0.LookupParameter("Bar Length")?.AsDouble() ?? 0.0) > num2 * 0.7;
		IL_0012:
		num = 10.0;
		goto IL_001c;
	}

	private bool FtkUahA6u8v(Rebar rebar_0, View view_0)
	{
		try
		{
			ElementId shapeId = rebar_0.GetShapeId();
			if (shapeId != ElementId.InvalidElementId && rebar_0.Document.GetElement(shapeId) is RebarShape { RebarStyle: RebarStyle.StirrupTie })
			{
				return true;
			}
		}
		catch
		{
		}
		Element element = rebar_0.Document.GetElement(rebar_0.GetTypeId());
		object obj2;
		if (element != null)
		{
			obj2 = element.Name;
			if (obj2 != null)
			{
				goto IL_0101;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_0101;
		IL_0101:
		string text = (string)obj2;
		if (rebar_0.Name.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) < 0 && rebar_0.Name.IndexOf("Đai", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Đai", StringComparison.OrdinalIgnoreCase) < 0)
		{
			try
			{
				Element element2 = rebar_0.Document.GetElement(rebar_0.GetTypeId());
				if (element2 != null && (element2.Name.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || element2.Name.IndexOf("Đai", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					return true;
				}
			}
			catch
			{
			}
			try
			{
				return Math.Abs(rebar_0.GetShapeDrivenAccessor().Normal.DotProduct(view_0.ViewDirection)) > 0.8;
			}
			catch
			{
				return false;
			}
		}
		return true;
	}

	private List<Rebar> HPMUawQd8NH(Document document_0, View view_0, FamilyInstance familyInstance_0, double double_0)
	{
		XYZ origin = view_0.Origin;
		XYZ rightDirection = view_0.RightDirection;
		XYZ xYZ = origin + rightDirection * double_0;
		BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(xYZ - new XYZ(0.1, 5.0, 5.0), xYZ + new XYZ(0.1, 5.0, 5.0)));
		List<Rebar> list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Rebar).WherePasses(filter).OfType<Rebar>()
			.ToList();
		List<Rebar> list2 = new List<Rebar>();
		XYZ xYZ2 = xYZ;
		XYZ source = rightDirection;
		foreach (Rebar item in list)
		{
			try
			{
				Element element = document_0.GetElement(item.GetHostId());
				if (element == null || element.Category.Id.Value != -2001320L)
				{
					continue;
				}
				if (!FtkUahA6u8v(item, view_0))
				{
					bool flag = false;
					if (!FtkUahA6u8v(item, view_0))
					{
						foreach (Curve centerlineCurf in item.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0))
						{
							XYZ endPoint = centerlineCurf.GetEndPoint(0);
							XYZ endPoint2 = centerlineCurf.GetEndPoint(1);
							double num = (endPoint - xYZ2).DotProduct(source);
							double num2 = (endPoint2 - xYZ2).DotProduct(source);
							if (!(num * num2 > 1E-06))
							{
								flag = true;
								break;
							}
						}
					}
					else
					{
						BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)null);
						if (boundingBoxXYZ == null)
						{
							flag = true;
						}
						else
						{
							double num3 = double.MaxValue;
							double num4 = double.MinValue;
							XYZ min = boundingBoxXYZ.Min;
							XYZ max = boundingBoxXYZ.Max;
							foreach (XYZ item2 in new List<XYZ>
							{
								min,
								max,
								new XYZ(min.X, min.Y, max.Z),
								new XYZ(min.X, max.Y, min.Z),
								new XYZ(max.X, min.Y, min.Z),
								new XYZ(min.X, max.Y, max.Z),
								new XYZ(max.X, min.Y, max.Z),
								new XYZ(max.X, max.Y, min.Z)
							})
							{
								double num5 = (item2 - xYZ).DotProduct(rightDirection);
								if (!(num5 >= num3))
								{
									num3 = num5;
								}
								if (num5 > num4)
								{
									num4 = num5;
								}
							}
							if (num3 <= 0.05 && num4 >= -0.05)
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						list2.Add(item);
					}
				}
				else
				{
					list2.Add(item);
				}
			}
			catch
			{
			}
		}
		return list2;
	}

	private FamilyInstance cUnUaQtAHXG(Document document_0, View view_0, List<FamilyInstance> list_0, double double_0)
	{
		FamilyInstance result = null;
		double num = double.MaxValue;
		XYZ rightDirection = view_0.RightDirection;
		foreach (FamilyInstance item in list_0)
		{
			double num2 = 0.0;
			double num3 = 0.0;
			if (!(item.Location is LocationCurve { Curve: Line curve }))
			{
				continue;
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			num2 = (endPoint - view_0.Origin).DotProduct(rightDirection);
			num3 = (endPoint2 - view_0.Origin).DotProduct(rightDirection);
			double num4 = Math.Min(num2, num3);
			double num5 = Math.Max(num2, num3);
			bool flag;
			if (!(flag = !(double_0 < num4 - 0.1) && double_0 <= num5 + 0.1))
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox(view_0);
				if (boundingBoxXYZ != null && double_0 >= boundingBoxXYZ.Min.X - 0.1 && double_0 <= boundingBoxXYZ.Max.X + 0.1)
				{
					flag = true;
				}
			}
			if (flag)
			{
				double num6 = Math.Abs((endPoint - view_0.Origin).DotProduct(view_0.ViewDirection));
				if (num6 < num)
				{
					num = num6;
					result = item;
				}
			}
		}
		return result;
	}

	private bool tkbUa63rWiw(Document document_0, View view_0, List<FamilyInstance> list_0, double double_0)
	{
		FamilyInstance familyInstance = cUnUaQtAHXG(document_0, view_0, list_0, double_0);
		if (familyInstance != null)
		{
			if (((Element)familyInstance).get_BoundingBox((View)null) != null)
			{
				XYZ origin = view_0.Origin;
				XYZ rightDirection = view_0.RightDirection;
				XYZ upDirection = view_0.UpDirection;
				XYZ viewDirection = view_0.ViewDirection;
				BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance).get_BoundingBox(view_0);
				if (boundingBoxXYZ != null)
				{
					double num = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
					XYZ xYZ = origin + rightDirection * double_0 + upDirection * num;
					double num2 = 0.2;
					double num3 = 5.0;
					double num4 = 5.0;
					List<XYZ> list = new List<XYZ>();
					int[] array = new int[2] { -1, 1 };
					int[] array2 = array;
					foreach (int num5 in array2)
					{
						int[] array3 = array;
						foreach (int num6 in array3)
						{
							int[] array4 = array;
							foreach (int num7 in array4)
							{
								XYZ item = xYZ + rightDirection * ((double)num5 * num2) + upDirection * ((double)num6 * num3) + viewDirection * ((double)num7 * num4);
								list.Add(item);
							}
						}
					}
					XYZ minimumPoint = new XYZ(list.Min((XYZ c) => c.X), list.Min((XYZ c) => c.Y), list.Min((XYZ c) => c.Z));
					XYZ maximumPoint = new XYZ(list.Max((XYZ c) => c.X), list.Max((XYZ c) => c.Y), list.Max((XYZ c) => c.Z));
					BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(minimumPoint, maximumPoint));
					IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WherePasses(filter).ToElements();
					if (list2.Count != 0)
					{
						foreach (Element item2 in list2)
						{
							BoundingBoxXYZ boundingBoxXYZ2 = item2.get_BoundingBox(view_0);
							if (boundingBoxXYZ2 != null && double_0 > boundingBoxXYZ2.Min.X && !(double_0 >= boundingBoxXYZ2.Max.X))
							{
								return true;
							}
						}
						return false;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private bool MIpUarruPGT(BeamSectionContent beamSectionContent_0, BeamSectionContent beamSectionContent_1, AutoDimRebarMcdViewModel autoDimRebarMcdViewModel_0)
	{
		if (autoDimRebarMcdViewModel_0.IsCompareGeometry)
		{
			if (!(Math.Abs(beamSectionContent_0.B - beamSectionContent_1.B) <= 0.01) || !(Math.Abs(beamSectionContent_0.H - beamSectionContent_1.H) <= 0.01))
			{
				return false;
			}
			if (Math.Abs(beamSectionContent_0.BeamCenterZ - beamSectionContent_1.BeamCenterZ) > 0.05)
			{
				return false;
			}
		}
		Func<List<RebarInfo>, List<string>> func = (List<RebarInfo> bars) =>
		{
			List<string> list7 = new List<string>();
			if (bars != null)
			{
				foreach (RebarInfo bar in bars)
				{
					string value = ((!autoDimRebarMcdViewModel_0.IsCompareRebarNumber) ? "" : (bar.RebarNumber ?? ""));
					string item = $"{value}_{bar.Shape}_{bar.Diameter:F4}";
					int num = Math.Max(1, bar.Quantity);
					for (int i = 0; i < num; i++)
					{
						list7.Add(item);
					}
				}
				return list7.OrderBy((string k) => k).ToList();
			}
			return list7;
		};
		if (autoDimRebarMcdViewModel_0.IsCompareMainRebar)
		{
			List<string> first = func(beamSectionContent_0.MainBars.Where((RebarInfo x) => !x.IsSide && x.IsTop).ToList());
			List<string> second = func(beamSectionContent_1.MainBars.Where((RebarInfo x) => !x.IsSide && x.IsTop).ToList());
			if (!first.SequenceEqual(second))
			{
				return false;
			}
			List<string> list = func(beamSectionContent_0.MainBars.Where((RebarInfo x) => !x.IsSide && !x.IsTop).ToList());
			List<string> list2 = func(beamSectionContent_1.MainBars.Where((RebarInfo x) => !x.IsSide && !x.IsTop).ToList());
			if (!list.SequenceEqual(list2))
			{
				Log($"Mismatch MainBot: Count {list.Count} vs {list2.Count}. Keys: {string.Join(";", list)} VS {string.Join(";", list2)}");
				return false;
			}
			List<string> first2 = func(beamSectionContent_0.MainBars.Where((RebarInfo x) => x.IsSide).ToList());
			List<string> second2 = func(beamSectionContent_1.MainBars.Where((RebarInfo x) => x.IsSide).ToList());
			if (!first2.SequenceEqual(second2))
			{
				return false;
			}
		}
		if (autoDimRebarMcdViewModel_0.IsCompareExtraRebar)
		{
			List<string> list3 = func(beamSectionContent_0.ExtraBars.Where((RebarInfo x) => x.IsTop).ToList());
			List<string> list4 = func(beamSectionContent_1.ExtraBars.Where((RebarInfo x) => x.IsTop).ToList());
			if (!list3.SequenceEqual(list4))
			{
				Log($"Mismatch ExtraTop: Count {list3.Count} vs {list4.Count}. Keys: {string.Join(";", list3)} VS {string.Join(";", list4)}");
				return false;
			}
			List<string> list5 = func(beamSectionContent_0.ExtraBars.Where((RebarInfo x) => !x.IsTop).ToList());
			List<string> list6 = func(beamSectionContent_1.ExtraBars.Where((RebarInfo x) => !x.IsTop).ToList());
			if (!list5.SequenceEqual(list6))
			{
				Log($"Mismatch ExtraBot: Count {list5.Count} vs {list6.Count}. Keys: {string.Join(";", list5)} VS {string.Join(";", list6)}");
				return false;
			}
		}
		if (autoDimRebarMcdViewModel_0.IsCompareStirrup)
		{
			List<StirrupInfo> list_ = T2tUaXNteA1(beamSectionContent_0.Stirrups);
			List<StirrupInfo> list_2 = T2tUaXNteA1(beamSectionContent_1.Stirrups);
			string text = X5MUa0Hv8GU(list_);
			string text2 = X5MUa0Hv8GU(list_2);
			Log("[CompareStirrups] A: " + text);
			Log("[CompareStirrups] B: " + text2);
			if (text != text2)
			{
				Log("Mismatch Stirrups: " + text + " VS " + text2);
				return false;
			}
		}
		return true;
	}

	private List<StirrupInfo> T2tUaXNteA1(List<StirrupInfo> list_0)
	{
		List<StirrupInfo> list = new List<StirrupInfo>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		foreach (IGrouping<string, StirrupInfo> item in from s in (!list_0.Any((StirrupInfo s) => s.DistanceToCut <= 0.01)) ? list_0.OrderBy((StirrupInfo s) => s.DistanceToCut).Take(1).ToList() : list_0.Where((StirrupInfo s) => s.DistanceToCut <= 0.01).ToList()
			group s by s.TypeName)
		{
			StirrupInfo stirrupInfo = (from s in item
				orderby s.DistanceToCut, (!(s.Spacing <= 0.0)) ? s.Spacing : double.MaxValue
				select s).First();
			list.Add(new StirrupInfo
			{
				TypeName = stirrupInfo.TypeName,
				Spacing = stirrupInfo.Spacing,
				DistanceToCut = stirrupInfo.DistanceToCut
			});
		}
		return list;
	}

	private string X5MUa0Hv8GU(List<StirrupInfo> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return "";
		}
		List<string> values = (from s in list_0
			select $"{s.TypeName}_{Math.Round(s.Spacing * 304.8, 0)}" into k
			orderby k
			select k).ToList();
		return string.Join(";", values);
	}

	private void rSnUa2aGWOv(Document document_0, List<ElementId> list_0, View view_0, AutoDimRebarMcdViewModel autoDimRebarMcdViewModel_0)
	{
		ElementId elementId = erYUafi5pU5(document_0, view_0);
		if (elementId == null && autoDimRebarMcdViewModel_0.SelectedSheet != null)
		{
			elementId = autoDimRebarMcdViewModel_0.SelectedSheet.Element.Id;
		}
		if (!(elementId == null))
		{
			Viewport viewport = new FilteredElementCollector(document_0, elementId).OfClass(typeof(Viewport)).Cast<Viewport>().FirstOrDefault((Viewport viewport3) => viewport3.ViewId == view_0.Id);
			if (viewport == null)
			{
				Log("Active View is not on the Sheet (Viewport not found). Placing at Origin.");
			}
			XYZ xYZ = XYZ.Zero;
			bool flag = false;
			if (viewport != null)
			{
				Outline boxOutline = viewport.GetBoxOutline();
				double num = 0.09842519685039369;
				double x = boxOutline.MaximumPoint.X + num;
				double y = (boxOutline.MaximumPoint.Y + boxOutline.MinimumPoint.Y) / 2.0;
				xYZ = new XYZ(x, y, 0.0);
				flag = true;
			}
			try
			{
				double num2 = xYZ.X;
				double y2 = xYZ.Y;
				double num3 = 0.09842519685039369;
				foreach (ElementId item in list_0)
				{
					if (!Viewport.CanAddViewToSheet(document_0, elementId, item))
					{
						Log($"View {item} is already on sheet or cannot be added.");
						continue;
					}
					Viewport viewport2 = Viewport.Create(document_0, elementId, item, XYZ.Zero);
					Outline boxOutline2 = viewport2.GetBoxOutline();
					double num4 = boxOutline2.MaximumPoint.X - boxOutline2.MinimumPoint.X;
					_ = boxOutline2.MaximumPoint.Y;
					_ = boxOutline2.MinimumPoint.Y;
					XYZ boxCenter = (flag ? new XYZ(num2 + num4 / 2.0, y2, 0.0) : new XYZ(num2 + num4 / 2.0, 0.0, 0.0));
					viewport2.SetBoxCenter(boxCenter);
					if (autoDimRebarMcdViewModel_0.SelectedViewportType?.Element != null)
					{
						try
						{
							viewport2.ChangeTypeId(autoDimRebarMcdViewModel_0.SelectedViewportType.Element.Id);
						}
						catch (Exception ex)
						{
							Log("Failed to apply Viewport Type: " + ex.Message);
						}
					}
					try
					{
						double num5 = autoDimRebarMcdViewModel_0.ViewportLabelOffsetMM / 304.8;
						viewport2.LabelOffset = new XYZ(num4 / 2.0, 0.0 - num5, 0.0);
					}
					catch (Exception ex2)
					{
						Log("Failed to set Label Offset: " + ex2.Message);
					}
					num2 += num4 + num3;
				}
				return;
			}
			catch (Exception ex3)
			{
				Log("Sheet Placement Error: " + ex3.Message);
				return;
			}
		}
		Log("No valid Sheet found. Cannot place views.");
	}

	private ElementId erYUafi5pU5(Document document_0, View view_0)
	{
		return new FilteredElementCollector(document_0).OfClass(typeof(Viewport)).Cast<Viewport>().FirstOrDefault((Viewport x) => x.ViewId == view_0.Id)?.SheetId;
	}

	internal static bool sfDYjpwwXdQaEUWaQ9SL()
	{
		return DnGa9bwwrck7f7NiWmRG == null;
	}
}
