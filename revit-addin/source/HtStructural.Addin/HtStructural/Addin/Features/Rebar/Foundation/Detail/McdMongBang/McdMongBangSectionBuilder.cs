using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang.Strategies;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Controls;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongBang;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class McdMongBangSectionBuilder
{
	private class UFGPNaR8KHxAUdorBP4f
	{
		[CompilerGenerated]
		private FamilyInstance q0rR8Eg7c9V;

		[CompilerGenerated]
		private double OYfR84LXn8N;

		[CompilerGenerated]
		private string bmHR8osDqwK;

		[CompilerGenerated]
		private string bgNR8kewq2U;

		[CompilerGenerated]
		private BeamSectionRebarData fxuR8ASbxNT;

		private static object hu3T4w2JveVkTpLhy1nU;

		public FamilyInstance Beam
		{
			[CompilerGenerated]
			get
			{
				return q0rR8Eg7c9V;
			}
			[CompilerGenerated]
			set
			{
				q0rR8Eg7c9V = value;
			}
		}

		public double U
		{
			[CompilerGenerated]
			get
			{
				return OYfR84LXn8N;
			}
			[CompilerGenerated]
			set
			{
				OYfR84LXn8N = value;
			}
		}

		public string Position
		{
			[CompilerGenerated]
			get
			{
				return bmHR8osDqwK;
			}
			[CompilerGenerated]
			set
			{
				bmHR8osDqwK = value;
			}
		}

		public string Suffix
		{
			[CompilerGenerated]
			get
			{
				return bgNR8kewq2U;
			}
			[CompilerGenerated]
			set
			{
				bgNR8kewq2U = value;
			}
		}

		public BeamSectionRebarData Data
		{
			[CompilerGenerated]
			get
			{
				return fxuR8ASbxNT;
			}
			[CompilerGenerated]
			set
			{
				fxuR8ASbxNT = value;
			}
		}

		internal static bool Q3RwIt2JBSZQsdEf7GUq()
		{
			return hu3T4w2JveVkTpLhy1nU == null;
		}
	}

	private readonly Action<string> gWBi8AIwxMw;

	private Dictionary<string, int> WPsi8FI9bm3 = new Dictionary<string, int>();

	private static object LiCjQTQH8owJLyjLDOdb;

	public McdMongBangSectionBuilder(Action<string> action_1 = null)
	{
		gWBi8AIwxMw = action_1;
	}

	private void Log(string msg)
	{
		gWBi8AIwxMw?.Invoke(msg);
	}

	public void INMi8rJ3dNV(Document document_0, View view_0, List<FamilyInstance> list_0, McdMongBangViewModel mcdMongBangViewModel_0, HashSet<ElementId> hashSet_0 = null)
	{
		ElementId elementId = mcdMongBangViewModel_0.SelectedSectionType?.Element?.Id;
		if (!(elementId == null))
		{
			Dictionary<int, List<FamilyInstance>> dictionary = y3Ti80g3eF1(document_0, view_0, list_0);
			Log($"SectionBuilder: Identified {dictionary.Count} distinct beam chains.");
			WPsi8FI9bm3.Clear();
			using Transaction transaction = new Transaction(document_0, "Create Beam Sections");
			transaction.Start();
			try
			{
				List<BeamSectionRebarData> list = new List<BeamSectionRebarData>();
				AutoDimMongBangViewModel oBoSlgirWWsWcW0Jean10 = null;
				foreach (KeyValuePair<int, List<FamilyInstance>> item4 in dictionary)
				{
					List<FamilyInstance> value = item4.Value;
					List<DimensionAnchorPoint> list2;
					if (mcdMongBangViewModel_0.FilteredAnchors == null || mcdMongBangViewModel_0.FilteredAnchors.Count <= 0)
					{
						list2 = McdMongBangSupportDetector.X5biSj8tN1C(document_0, view_0, value, Log);
						if (hashSet_0 != null && hashSet_0.Count > 0)
						{
							list2 = list2.Where((DimensionAnchorPoint a) => !a.IsSupport || (a.eE0iS9YmV1u != null && hashSet_0.Contains(a.eE0iS9YmV1u))).ToList();
							Log($"Anchors after INCLUDE filter: {list2.Count}");
						}
					}
					else
					{
						list2 = mcdMongBangViewModel_0.FilteredAnchors;
						Log($"SectionBuilder: Using PRE-FILTERED anchors: {list2.Count}");
					}
					if (list2.Count < 2)
					{
						continue;
					}
					for (int num = 0; num < list2.Count - 1; num++)
					{
						DimensionAnchorPoint Tk2R5l4E5cT = list2[num];
						DimensionAnchorPoint T4tR5MlCoFW = list2[num + 1];
						double num2 = T4tR5MlCoFW.U - Tk2R5l4E5cT.U;
						if (Tk2R5l4E5cT.eE0iS9YmV1u != null && T4tR5MlCoFW.eE0iS9YmV1u != null && Tk2R5l4E5cT.eE0iS9YmV1u == T4tR5MlCoFW.eE0iS9YmV1u)
						{
							bool flag = false;
							Element element = document_0.GetElement(Tk2R5l4E5cT.eE0iS9YmV1u);
							if (element != null && element.Category != null)
							{
								int num3 = element.Category.Id.bqynAg4Pog4();
								flag = num3 == -2001330 || num3 == -2000100;
							}
							bool flag2 = mcdMongBangViewModel_0.IsUseManualGeometry && mcdMongBangViewModel_0.ManualItems != null && mcdMongBangViewModel_0.ManualItems.Any((McdMongBangViewModel.kubtUXRSipcY7DW2HyYo m) => m.Type == McdMongBangViewModel.ManualGeometryType.Span && (Tk2R5l4E5cT.U + T4tR5MlCoFW.U) / 2.0 >= Math.Min(m.StartU, m.EndU) - 0.2 && (Tk2R5l4E5cT.U + T4tR5MlCoFW.U) / 2.0 <= Math.Max(m.StartU, m.EndU) + 0.2);
							if (flag && num2 < 3.28 && !flag2 && !value.Any((FamilyInstance b) => b.Id == Tk2R5l4E5cT.eE0iS9YmV1u))
							{
								Log($"Skipping internal span of Support {Tk2R5l4E5cT.eE0iS9YmV1u} (Width={num2:F2})");
								continue;
							}
						}
						Log($"Processing Span {num}: Length={num2:F2}, StartU={Tk2R5l4E5cT.U:F2}");
						if (num2 >= 1.0)
						{
							bool num4 = !Tk2R5l4E5cT.IsSupport || !T4tR5MlCoFW.IsSupport;
							McdMongBangViewModel.kubtUXRSipcY7DW2HyYo kubtUXRSipcY7DW2HyYo = null;
							if (mcdMongBangViewModel_0.IsUseManualGeometry && mcdMongBangViewModel_0.ManualItems != null)
							{
								double qEiR5xcstKw = (Tk2R5l4E5cT.U + T4tR5MlCoFW.U) / 2.0;
								kubtUXRSipcY7DW2HyYo = (from x in mcdMongBangViewModel_0.ManualItems
									where x.Type == McdMongBangViewModel.ManualGeometryType.Span
									orderby Math.Abs(x.CenterU - qEiR5xcstKw)
									select x).FirstOrDefault();
							}
							List<(string, double)> list3 = new List<(string, double)>();
							if (!num4)
							{
								bool flag3 = kubtUXRSipcY7DW2HyYo?.IsSecLeft ?? true;
								bool flag4 = kubtUXRSipcY7DW2HyYo?.IsSecMid ?? true;
								bool flag5 = kubtUXRSipcY7DW2HyYo?.IsSecRight ?? true;
								if (!mcdMongBangViewModel_0.UseSectionDistanceMode)
								{
									double num5 = ((mcdMongBangViewModel_0.SectionRatio1 <= 0.0) ? 0.25 : mcdMongBangViewModel_0.SectionRatio1);
									double num6 = ((mcdMongBangViewModel_0.SectionRatio2 <= 0.0) ? 0.5 : mcdMongBangViewModel_0.SectionRatio2);
									double num7 = ((mcdMongBangViewModel_0.SectionRatio3 <= 0.0) ? 0.75 : mcdMongBangViewModel_0.SectionRatio3);
									if (flag3)
									{
										list3.Add(("Left", Tk2R5l4E5cT.U + num2 * num5));
									}
									if (flag4)
									{
										list3.Add(("Center", Tk2R5l4E5cT.U + num2 * num6));
									}
									if (flag5)
									{
										list3.Add(("Right", Tk2R5l4E5cT.U + num2 * num7));
									}
								}
								else
								{
									double num8 = ((mcdMongBangViewModel_0.SectionDistanceLeftMM <= 0.0) ? 500.0 : mcdMongBangViewModel_0.SectionDistanceLeftMM) / 304.8;
									double num9 = ((mcdMongBangViewModel_0.SectionDistanceRightMM <= 0.0) ? 500.0 : mcdMongBangViewModel_0.SectionDistanceRightMM) / 304.8;
									double num10 = Tk2R5l4E5cT.U + num8;
									double num11 = ((mcdMongBangViewModel_0.SectionRatio2 <= 0.0) ? 0.5 : mcdMongBangViewModel_0.SectionRatio2);
									double item = Tk2R5l4E5cT.U + num2 * num11;
									double num12 = T4tR5MlCoFW.U - num9;
									if (flag3 && num10 > Tk2R5l4E5cT.U && num10 < T4tR5MlCoFW.U)
									{
										list3.Add(("Left", num10));
									}
									if (flag4)
									{
										list3.Add(("Center", item));
									}
									if (flag5 && num12 > Tk2R5l4E5cT.U && num12 < T4tR5MlCoFW.U)
									{
										list3.Add(("Right", num12));
									}
								}
							}
							else if (kubtUXRSipcY7DW2HyYo == null || kubtUXRSipcY7DW2HyYo.IsSecMid)
							{
								list3.Add(("Center", Tk2R5l4E5cT.U + num2 * 0.5));
							}
							List<Tuple<double, double>> list4 = new List<Tuple<double, double>>();
							if (mcdMongBangViewModel_0.IsUseManualGeometry && mcdMongBangViewModel_0.ManualItems != null)
							{
								foreach (McdMongBangViewModel.kubtUXRSipcY7DW2HyYo item5 in mcdMongBangViewModel_0.ManualItems.Where((McdMongBangViewModel.kubtUXRSipcY7DW2HyYo i) => i.Type == McdMongBangViewModel.ManualGeometryType.Support))
								{
									double item2 = Math.Min(item5.StartU, item5.EndU);
									double item3 = Math.Max(item5.StartU, item5.EndU);
									list4.Add(Tuple.Create(item2, item3));
								}
							}
							foreach (var item6 in list3)
							{
								double L3AR5jH6L9b = item6.Item2;
								if (!list4.Any((Tuple<double, double> z) => !(L3AR5jH6L9b < z.Item1) && L3AR5jH6L9b <= z.Item2))
								{
									if (r9Gi8Oy3ixX(document_0, view_0, value, L3AR5jH6L9b))
									{
										continue;
									}
									FamilyInstance familyInstance = Ye3i87LbpFL(document_0, view_0, value, L3AR5jH6L9b);
									if (familyInstance == null)
									{
										continue;
									}
									XYZ xYZ = rmbi82YedWU(document_0, view_0, familyInstance, L3AR5jH6L9b);
									string text = $"TEMP_SEC_{Guid.NewGuid()}";
									ElementId elementId2 = CreateSectionView(document_0, view_0, familyInstance, xYZ, elementId, text, mcdMongBangViewModel_0);
									if (elementId2 == ElementId.InvalidElementId || !(document_0.GetElement(elementId2) is ViewSection viewSection))
									{
										continue;
									}
									document_0.Regenerate();
									BeamSectionRebarData beamSectionRebarData2 = NlYi8yNToyd(document_0, viewSection, familyInstance, mcdMongBangViewModel_0, new HashSet<ElementId>(value.Select((FamilyInstance b) => b.Id)));
									BeamSectionRebarData beamSectionRebarData3 = null;
									foreach (BeamSectionRebarData item7 in list)
									{
										if (oKBi8qxhCsn(beamSectionRebarData2, item7, mcdMongBangViewModel_0))
										{
											beamSectionRebarData3 = item7;
											break;
										}
									}
									if (beamSectionRebarData3 != null)
									{
										if (!Ce5i8flgqBa(document_0, view_0, familyInstance, xYZ, mcdMongBangViewModel_0, beamSectionRebarData3.ViewId))
										{
											Log($"Could not create Reference to {beamSectionRebarData3.ViewId}. Keeping Temp View.");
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
									if (beamSectionRebarData3 != null)
									{
										continue;
									}
									Log("No match found for " + text + ". Keeping as new Unique View.");
									string text2 = familyInstance.LookupParameter("Mark")?.AsString();
									if (string.IsNullOrWhiteSpace(text2))
									{
										text2 = familyInstance.LookupParameter("Comments")?.AsString();
									}
									if (string.IsNullOrWhiteSpace(text2))
									{
										text2 = familyInstance.Name;
									}
									if (string.IsNullOrWhiteSpace(text2))
									{
										text2 = "MCN";
									}
									if (!WPsi8FI9bm3.ContainsKey(text2))
									{
										WPsi8FI9bm3[text2] = 0;
									}
									WPsi8FI9bm3[text2]++;
									int value2 = WPsi8FI9bm3[text2];
									string text3 = $"{text2}_MCN{value2}";
									string text4 = text3;
									if (M01i8Igj3wE(document_0, text4))
									{
										char c = 'a';
										while (M01i8Igj3wE(document_0, text4) && c <= 'z')
										{
											text4 = $"{text3}{c}";
											c = (char)(c + 1);
										}
									}
									try
									{
										viewSection.Name = text4;
										giZi8XAXNsJ(viewSection, (mcdMongBangViewModel_0.McnConfig != null && mcdMongBangViewModel_0.McnConfig.ViewScale > 0) ? mcdMongBangViewModel_0.McnConfig.ViewScale : 25);
										HashSet<ElementId> hashSet_1 = new HashSet<ElementId>(value.Select((FamilyInstance b) => b.Id));
										FMIi8ounbH1(document_0, viewSection, hashSet_1);
										wv4i8k2Xl4M(document_0, viewSection, hashSet_1);
										beamSectionRebarData2.ViewId = elementId2;
										list.Add(beamSectionRebarData2);
										try
										{
											if (oBoSlgirWWsWcW0Jean10 == null)
											{
												oBoSlgirWWsWcW0Jean10 = mcdMongBangViewModel_0.McnConfig ?? new AutoDimMongBangViewModel(document_0);
											}
											document_0.Regenerate();
											oBoSlgirWWsWcW0Jean10.MPAiXijA0Pw(document_0, viewSection, familyInstance);
											Log("AutoDimMongBang: Detailed MCN View " + text4);
										}
										catch (Exception ex)
										{
											Log("AutoDimMongBang Warning on " + text4 + ": " + ex.Message);
										}
									}
									catch (Exception ex2)
									{
										Log("Rename failed/Store failed: " + ex2.Message);
									}
								}
								else
								{
									Log($"  [SKIP] Section at U={L3AR5jH6L9b:F2} is inside Exclusion Zone.");
								}
							}
						}
						else
						{
							Log("Span too short, skipping.");
						}
					}
				}
				if (list.Any())
				{
					FSei8K0ZBEG(document_0, list.Select((BeamSectionRebarData s) => s.ViewId).ToList(), view_0, mcdMongBangViewModel_0);
				}
				transaction.Commit();
				mcdMongBangViewModel_0?.v8KifVVWKF4(Strings.Common_Msg_CompletedReactiveAnalysis, StatusLevel.Success);
				return;
			}
			catch (Exception ex3)
			{
				Log("Global Execute Error: " + ex3.Message + " \n " + ex3.StackTrace);
				mcdMongBangViewModel_0?.v8KifVVWKF4("Lỗi: " + ex3.Message, StatusLevel.Error);
				transaction.RollBack();
				return;
			}
		}
		Log("SectionBuilder: No Section View Type selected.");
		mcdMongBangViewModel_0?.v8KifVVWKF4(Strings.Common_Msg_NotSelectedViewSection, StatusLevel.Warning);
	}

	private void giZi8XAXNsJ(ViewSection viewSection_0, int int_0 = 25)
	{
		if (viewSection_0 == null)
		{
			return;
		}
		int num = ((int_0 <= 0) ? 25 : int_0);
		Log($"SettingViewScale: Target Scale = 1/{num}, Current View.Scale = 1/{viewSection_0.Scale}, ViewTemplateId = {viewSection_0.ViewTemplateId.bqynAg4Pog4()}");
		try
		{
			if (viewSection_0.Scale != num)
			{
				viewSection_0.Scale = num;
				Log($"SettingViewScale: Da set view.Scale thanh 1/{num}");
			}
		}
		catch (Exception ex)
		{
			Log("SettingViewScale: Direct set scale loi (" + ex.Message + "). Kiem tra ViewTemplate...");
			try
			{
				if (!(viewSection_0.ViewTemplateId != ElementId.InvalidElementId))
				{
					return;
				}
				ElementId viewTemplateId = viewSection_0.ViewTemplateId;
				viewSection_0.ViewTemplateId = ElementId.InvalidElementId;
				viewSection_0.Scale = num;
				Log($"SettingViewScale: Da detach template {viewTemplateId.bqynAg4Pog4()} va set scale thanh 1/{num}");
				try
				{
					viewSection_0.ViewTemplateId = viewTemplateId;
					if (viewSection_0.Scale != num)
					{
						viewSection_0.ViewTemplateId = ElementId.InvalidElementId;
						viewSection_0.Scale = num;
						Log($"SettingViewScale: Template khoa cung ty le 1/{viewSection_0.Scale}. Giu detach template de bao toan ty le 1/{num}.");
					}
				}
				catch
				{
				}
			}
			catch (Exception ex2)
			{
				Log("SettingViewScale fallback error: " + ex2.Message);
			}
		}
	}

	private Dictionary<int, List<FamilyInstance>> y3Ti80g3eF1(Document document_0, View view_0, List<FamilyInstance> list_0)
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
					if (Math.Abs(num2 - num4) < 2.0 && Math.Abs(num3 - num5) < 2.0)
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

	private XYZ rmbi82YedWU(Document document_0, View view_0, FamilyInstance familyInstance_0, double double_0)
	{
		XYZ origin = view_0.Origin;
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		XYZ viewDirection = view_0.ViewDirection;
		XYZ xYZ = origin + rightDirection * double_0;
		if (familyInstance_0 != null)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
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

	private ElementId CreateSectionView(Document doc, View parentView, FamilyInstance beam, XYZ center, ElementId viewTypeId, string viewName, McdMongBangViewModel vm)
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
		if (!B17i84DDNK2(beam, identity, out var double_, out var double_2, out var double_3, out var double_4))
		{
			double num4 = beam?.Symbol?.LookupParameter("b")?.AsDouble() ?? beam?.Symbol?.LookupParameter("Width")?.AsDouble() ?? beam?.Symbol?.LookupParameter("cx")?.AsDouble() ?? 1.0;
			double num5 = beam?.Symbol?.LookupParameter("h")?.AsDouble() ?? beam?.Symbol?.LookupParameter("Height")?.AsDouble() ?? beam?.Symbol?.LookupParameter("Foundation Thickness")?.AsDouble() ?? beam?.Symbol?.LookupParameter("Thickness")?.AsDouble() ?? beam?.Symbol?.LookupParameter("cy")?.AsDouble() ?? 2.0;
			boundingBoxXYZ.Min = new XYZ((0.0 - num4) / 2.0 - num3, (0.0 - num5) / 2.0 - num2, 0.0);
			boundingBoxXYZ.Max = new XYZ(num4 / 2.0 + num3, num5 / 2.0 + num, z);
		}
		else
		{
			boundingBoxXYZ.Min = new XYZ(double_ - num3, double_3 - num2, 0.0);
			boundingBoxXYZ.Max = new XYZ(double_2 + num3, double_4 + num, z);
		}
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
				return viewSection.Id;
			}
		}
		catch (Exception ex2)
		{
			Log("CreateSectionView Failed: " + ex2.Message);
		}
		return ElementId.InvalidElementId;
	}

	private bool Ce5i8flgqBa(Document document_0, View view_0, FamilyInstance familyInstance_0, XYZ xyz_0, McdMongBangViewModel mcdMongBangViewModel_0, ElementId elementId_0)
	{
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		XYZ basisX = upDirection.CrossProduct(rightDirection);
		double num = mcdMongBangViewModel_0.SectionCropOffsetTop / 304.8;
		double num2 = mcdMongBangViewModel_0.SectionCropOffsetBottom / 304.8;
		Transform identity = Transform.Identity;
		identity.Origin = xyz_0;
		identity.BasisX = basisX;
		identity.BasisY = upDirection;
		identity.BasisZ = rightDirection;
		XYZ headPoint;
		XYZ tailPoint;
		if (B17i84DDNK2(familyInstance_0, identity, out var _, out var _, out var double_3, out var double_4))
		{
			headPoint = xyz_0 + upDirection * (double_4 + num);
			tailPoint = xyz_0 + upDirection * (double_3 - num2);
		}
		else
		{
			double? num3 = familyInstance_0?.Symbol?.LookupParameter("b")?.AsDouble();
			if (!num3.HasValue)
			{
				double? num4 = familyInstance_0?.Symbol?.LookupParameter("Width")?.AsDouble();
				if (!num4.HasValue)
				{
					_ = familyInstance_0?.Symbol?.LookupParameter("cx")?.AsDouble() ?? 1.0;
				}
				else
				{
					num4.GetValueOrDefault();
				}
			}
			else
			{
				num3.GetValueOrDefault();
			}
			double num5 = familyInstance_0?.Symbol?.LookupParameter("h")?.AsDouble() ?? familyInstance_0?.Symbol?.LookupParameter("Height")?.AsDouble() ?? familyInstance_0?.Symbol?.LookupParameter("Foundation Thickness")?.AsDouble() ?? familyInstance_0?.Symbol?.LookupParameter("Thickness")?.AsDouble() ?? familyInstance_0?.Symbol?.LookupParameter("cy")?.AsDouble() ?? 2.0;
			headPoint = xyz_0 + upDirection * (num5 / 2.0 + num);
			tailPoint = xyz_0 - upDirection * (num5 / 2.0 + num2);
		}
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

	private bool M01i8Igj3wE(Document document_0, string string_0)
	{
		return new FilteredElementCollector(document_0).OfClass(typeof(View)).WhereElementIsNotElementType().Any((Element x) => x.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
	}

	private BeamSectionRebarData NlYi8yNToyd(Document document_0, ViewSection viewSection_0, FamilyInstance familyInstance_0, McdMongBangViewModel mcdMongBangViewModel_0, HashSet<ElementId> hashSet_0)
	{
		BeamSectionRebarData beamSectionRebarData2 = new BeamSectionRebarData();
		if (viewSection_0 == null || familyInstance_0 == null)
		{
			return beamSectionRebarData2;
		}
		if (mcdMongBangViewModel_0.IsCompareGeometry)
		{
			FamilySymbol symbol = familyInstance_0.Symbol;
			beamSectionRebarData2.B = symbol.LookupParameter("b")?.AsDouble() ?? symbol.LookupParameter("Width")?.AsDouble() ?? symbol.LookupParameter("cx")?.AsDouble() ?? 0.0;
			beamSectionRebarData2.H = symbol.LookupParameter("h")?.AsDouble() ?? symbol.LookupParameter("Height")?.AsDouble() ?? symbol.LookupParameter("Foundation Thickness")?.AsDouble() ?? symbol.LookupParameter("Thickness")?.AsDouble() ?? symbol.LookupParameter("cy")?.AsDouble() ?? 0.0;
		}
		IList<Element> list = new FilteredElementCollector(document_0, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().ToElements();
		double num = 0.0;
		BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)viewSection_0);
		if (boundingBoxXYZ != null)
		{
			num = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
		}
		Parameter parameter = familyInstance_0.LookupParameter("Length");
		if (parameter != null)
		{
			if (parameter != null)
			{
				goto IL_006e;
			}
		}
		else
		{
			parameter = familyInstance_0.LookupParameter("Cut Length");
			if (parameter != null)
			{
				goto IL_006e;
			}
		}
		double num2 = 10.0;
		goto IL_0073;
		IL_006e:
		num2 = parameter.AsDouble();
		goto IL_0073;
		IL_0073:
		double num3 = num2;
		bool flag = true;
		foreach (Element item in list)
		{
			Rebar rebar = item as Rebar;
			RebarInSystem rebarInSystem = item as RebarInSystem;
			double num4 = item.LookupParameter("Bar Diameter")?.AsDouble() ?? item.LookupParameter("BoQ - Diameter")?.AsDouble() ?? 0.0;
			Parameter parameter2 = item.get_Parameter(BuiltInParameter.REBAR_NUMBER);
			object obj;
			if (parameter2 != null)
			{
				obj = parameter2.AsString();
				if (obj != null)
				{
					goto IL_00da;
				}
			}
			else
			{
				obj = null;
			}
			Parameter parameter3 = item.LookupParameter("Rebar Number");
			if (parameter3 != null)
			{
				obj = parameter3.AsString();
				if (obj != null)
				{
					goto IL_00da;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_00da;
			IL_00da:
			string text = (string)obj;
			double num5 = item.get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH)?.AsDouble() ?? item.LookupParameter("Bar Length")?.AsDouble() ?? 0.0;
			string text2 = "";
			object obj3;
			if (rebar == null || !(rebar.GetShapeId() != ElementId.InvalidElementId))
			{
				if (rebarInSystem != null)
				{
					Parameter parameter4 = ((Element)rebarInSystem).get_Parameter(BuiltInParameter.REBAR_SHAPE);
					if (parameter4 != null && parameter4.HasValue)
					{
						ElementId elementId = parameter4.AsElementId();
						if (elementId != ElementId.InvalidElementId)
						{
							RebarShape obj2 = document_0.GetElement(elementId) as RebarShape;
							if (obj2 != null)
							{
								obj3 = obj2.Name;
								if (obj3 != null)
								{
									goto IL_03eb;
								}
							}
							else
							{
								obj3 = null;
							}
							obj3 = "";
							goto IL_03eb;
						}
					}
				}
				goto IL_010e;
			}
			RebarShape obj4 = document_0.GetElement(rebar.GetShapeId()) as RebarShape;
			object obj5;
			if (obj4 != null)
			{
				obj5 = obj4.Name;
				if (obj5 != null)
				{
					goto IL_0383;
				}
			}
			else
			{
				obj5 = null;
			}
			obj5 = "";
			goto IL_0383;
			IL_0383:
			text2 = (string)obj5;
			goto IL_010e;
			IL_03eb:
			text2 = (string)obj3;
			goto IL_010e;
			IL_010e:
			if (flag)
			{
				ElementId elementId2 = ElementId.InvalidElementId;
				if (rebar == null)
				{
					if (rebarInSystem != null)
					{
						try
						{
							elementId2 = rebarInSystem.GetHostId();
							elementId2.ToString();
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
						elementId2 = rebar.GetHostId();
						elementId2.ToString();
					}
					catch
					{
					}
				}
				string text3 = "N/A";
				if (rebar == null)
				{
					if (rebarInSystem != null)
					{
						if (!(elementId2 == ElementId.InvalidElementId))
						{
							if (!hashSet_0.Contains(elementId2))
							{
								text3 = $"Mismatch Host {elementId2} not in chain";
								Log($"[HostFilter] Skip {rebarInSystem.Name} ({rebarInSystem.Id}) - {text3}");
								continue;
							}
							text3 = "Match";
						}
						else
						{
							text3 = "Invalid Host";
						}
					}
				}
				else if (!(elementId2 == ElementId.InvalidElementId))
				{
					if (!hashSet_0.Contains(elementId2))
					{
						text3 = $"Mismatch Host {elementId2} not in chain";
						Log($"[HostFilter] Skip {rebar.Name} ({rebar.Id}) - {text3}");
						continue;
					}
					text3 = "Match";
				}
				else
				{
					text3 = "Invalid Host";
				}
			}
			bool flag2 = false;
			if (rebar == null)
			{
				if (rebarInSystem != null)
				{
					string name = rebarInSystem.Name;
					if (name == null || name.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) < 0)
					{
						string name2 = rebarInSystem.Name;
						if (name2 == null || name2.IndexOf("Ä\u0090ai", StringComparison.OrdinalIgnoreCase) < 0)
						{
							goto IL_0126;
						}
					}
					flag2 = true;
				}
			}
			else
			{
				flag2 = D7ni8ufS5DT(rebar, viewSection_0);
			}
			goto IL_0126;
			IL_0126:
			if (!flag2)
			{
				bool flag3 = false;
				try
				{
					BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox((View)viewSection_0);
					if (boundingBoxXYZ2 != null)
					{
						flag3 = (boundingBoxXYZ2.Min.Y + boundingBoxXYZ2.Max.Y) / 2.0 > num;
					}
				}
				catch
				{
				}
				bool flag4 = num5 > num3 * 0.7;
				RebarInfo rebarInfo = new RebarInfo
				{
					Diameter = num4,
					RebarNumber = text,
					Shape = text2,
					Length = num5,
					IsMain = flag4,
					IsExtra = !flag4,
					IsTop = flag3
				};
				Log($"Debug Rebar {item.Id} ({item.GetType().Name}): Shape='{text2}', Num='{text}', Dia={num4:F1}, Len={num5:F0}, Top={flag3}, Main={rebarInfo.IsMain}");
				if (!rebarInfo.IsMain)
				{
					beamSectionRebarData2.ExtraBars.Add(rebarInfo);
				}
				else
				{
					beamSectionRebarData2.MainBars.Add(rebarInfo);
				}
			}
			else
			{
				if (!mcdMongBangViewModel_0.IsCompareStirrup)
				{
					continue;
				}
				string typeName = $"D{(int)Math.Round(num4 * 304.8)}_{text2}";
				StirrupInfo stirrupInfo = new StirrupInfo
				{
					TypeName = typeName
				};
				double num6 = 0.0;
				if (rebar == null)
				{
					num6 = item.LookupParameter("Rebar Set Bar Spacing")?.AsDouble() ?? item.LookupParameter("Spacing")?.AsDouble() ?? 0.0;
				}
				else
				{
					RebarLayoutRule layoutRule = rebar.LayoutRule;
					if (layoutRule == RebarLayoutRule.FixedNumber || layoutRule == RebarLayoutRule.MaximumSpacing || layoutRule == RebarLayoutRule.MinimumClearSpacing || layoutRule == RebarLayoutRule.NumberWithSpacing)
					{
						num6 = rebar.LookupParameter("Rebar Set Bar Spacing")?.AsDouble() ?? 0.0;
						if (num6 == 0.0)
						{
							num6 = rebar.MaxSpacing;
						}
					}
				}
				stirrupInfo.Spacing = num6;
				beamSectionRebarData2.Stirrups.Add(stirrupInfo);
			}
		}
		return beamSectionRebarData2;
	}

	private List<Element> gHUi8STuu9e(Document document_0, XYZ xyz_0, XYZ xyz_1, FamilyInstance familyInstance_0)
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
				if (!flag3 && (rebar.Name.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || rebar.Name.IndexOf("Ä\u0090ai", StringComparison.OrdinalIgnoreCase) >= 0))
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
					if (name.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Ä\u0090ai", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Ä\u0090ai", StringComparison.OrdinalIgnoreCase) >= 0)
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

	private BeamSectionRebarData PYei8WGD6mm(Document document_0, View view_0, List<FamilyInstance> list_0, double double_0, McdMongBangViewModel mcdMongBangViewModel_0)
	{
		BeamSectionRebarData beamSectionRebarData2 = new BeamSectionRebarData();
		FamilyInstance familyInstance = Ye3i87LbpFL(document_0, view_0, list_0, double_0);
		if (familyInstance != null)
		{
			if (mcdMongBangViewModel_0.IsCompareGeometry)
			{
				FamilySymbol symbol = familyInstance.Symbol;
				beamSectionRebarData2.B = symbol.LookupParameter("b")?.AsDouble() ?? 0.0;
				beamSectionRebarData2.H = symbol.LookupParameter("h")?.AsDouble() ?? 0.0;
			}
			{
				foreach (Rebar item in kJri814QAEP(document_0, view_0, familyInstance, double_0))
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
						if (!D7ni8ufS5DT(item, view_0))
						{
							n0Vi88cKSoD(document_0, item, familyInstance, view_0, beamSectionRebarData2);
						}
						else
						{
							if (!mcdMongBangViewModel_0.IsCompareStirrup)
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
							beamSectionRebarData2.Stirrups.Add(stirrupInfo);
						}
					}
					else
					{
						n0Vi88cKSoD(document_0, item, familyInstance, view_0, beamSectionRebarData2);
					}
				}
				return beamSectionRebarData2;
			}
		}
		return beamSectionRebarData2;
	}

	private void n0Vi88cKSoD(Document document_0, Rebar rebar_0, FamilyInstance familyInstance_0, View view_0, BeamSectionRebarData beamSectionRebarData_0)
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
				goto IL_004a;
			}
		}
		Parameter parameter2 = rebar_0.LookupParameter("Rebar Number");
		if (parameter2 == null)
		{
			obj = null;
		}
		else
		{
			obj = parameter2.AsString();
			if (obj != null)
			{
				goto IL_004a;
			}
		}
		obj = "";
		goto IL_004a;
		IL_0081:
		string rebarNumber;
		string shape;
		double length;
		RebarInfo rebarInfo = new RebarInfo
		{
			Diameter = diameter,
			RebarNumber = rebarNumber,
			Shape = shape,
			Length = length,
			IsMain = l9ri85Slq60(rebar_0, familyInstance_0),
			IsExtra = !l9ri85Slq60(rebar_0, familyInstance_0)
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
		if (!rebarInfo.IsMain)
		{
			beamSectionRebarData_0.ExtraBars.Add(rebarInfo);
		}
		else
		{
			beamSectionRebarData_0.MainBars.Add(rebarInfo);
		}
		return;
		IL_0261:
		object obj3;
		shape = (string)obj3;
		goto IL_0081;
		IL_004a:
		rebarNumber = (string)obj;
		length = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH)?.AsDouble() ?? rebar_0.LookupParameter("Bar Length")?.AsDouble() ?? 0.0;
		shape = "";
		if (!(rebar_0.GetShapeId() != ElementId.InvalidElementId))
		{
			goto IL_0081;
		}
		RebarShape obj4 = document_0.GetElement(rebar_0.GetShapeId()) as RebarShape;
		if (obj4 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = obj4.Name;
			if (obj3 != null)
			{
				goto IL_0261;
			}
		}
		obj3 = "";
		goto IL_0261;
	}

	private bool l9ri85Slq60(Rebar rebar_0, FamilyInstance familyInstance_0)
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

	private bool D7ni8ufS5DT(Rebar rebar_0, View view_0)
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
		if (element == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = element.Name;
			if (obj2 != null)
			{
				goto IL_0113;
			}
		}
		obj2 = "";
		goto IL_0113;
		IL_0113:
		string text = (string)obj2;
		if (rebar_0.Name.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) < 0 && rebar_0.Name.IndexOf("Ä\u0090ai", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Ä\u0090ai", StringComparison.OrdinalIgnoreCase) < 0)
		{
			try
			{
				Element element2 = rebar_0.Document.GetElement(rebar_0.GetTypeId());
				if (element2 != null && (element2.Name.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || element2.Name.IndexOf("Ä\u0090ai", StringComparison.OrdinalIgnoreCase) >= 0))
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

	private List<Rebar> kJri814QAEP(Document document_0, View view_0, FamilyInstance familyInstance_0, double double_0)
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
				if (!D7ni8ufS5DT(item, view_0))
				{
					bool flag = false;
					if (!D7ni8ufS5DT(item, view_0))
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

	private FamilyInstance Ye3i87LbpFL(Document document_0, View view_0, List<FamilyInstance> list_0, double double_0)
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
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox(view_0);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				double num4 = Math.Min(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.X);
				double num5 = Math.Max(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.X);
				if (double_0 >= num4 - 0.1 && double_0 <= num5 + 0.1)
				{
					double num6 = Math.Abs((boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0);
					if (num6 < num)
					{
						num = num6;
						result = item;
					}
				}
				continue;
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			num2 = (endPoint - view_0.Origin).DotProduct(rightDirection);
			num3 = (endPoint2 - view_0.Origin).DotProduct(rightDirection);
			double num7 = Math.Min(num2, num3);
			double num8 = Math.Max(num2, num3);
			if (double_0 >= num7 - 0.1 && double_0 <= num8 + 0.1)
			{
				double num9 = Math.Abs((endPoint - view_0.Origin).DotProduct(view_0.ViewDirection));
				if (num9 < num)
				{
					num = num9;
					result = item;
				}
			}
		}
		return result;
	}

	private bool r9Gi8Oy3ixX(Document document_0, View view_0, List<FamilyInstance> list_0, double double_0)
	{
		FamilyInstance familyInstance = Ye3i87LbpFL(document_0, view_0, list_0, double_0);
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

	private bool oKBi8qxhCsn(BeamSectionRebarData beamSectionRebarData_0, BeamSectionRebarData beamSectionRebarData_1, McdMongBangViewModel mcdMongBangViewModel_0)
	{
		if (mcdMongBangViewModel_0.IsCompareGeometry && (!(Math.Abs(beamSectionRebarData_0.B - beamSectionRebarData_1.B) <= 0.01) || Math.Abs(beamSectionRebarData_0.H - beamSectionRebarData_1.H) > 0.01))
		{
			return false;
		}
		Func<List<RebarInfo>, List<string>> func = (List<RebarInfo> bars) => (from k in bars.Select((RebarInfo bi) =>
			{
				string value = (mcdMongBangViewModel_0.IsCompareRebarNumber ? bi.RebarNumber : "");
				return $"{value}_{bi.Shape}_{bi.Diameter:F4}";
			})
			orderby k
			select k).ToList();
		if (mcdMongBangViewModel_0.IsCompareMainRebar)
		{
			List<string> first = func(beamSectionRebarData_0.MainBars.Where((RebarInfo x) => x.IsTop).ToList());
			List<string> second = func(beamSectionRebarData_1.MainBars.Where((RebarInfo x) => x.IsTop).ToList());
			if (!first.SequenceEqual(second))
			{
				return false;
			}
			List<string> list = func(beamSectionRebarData_0.MainBars.Where((RebarInfo x) => !x.IsTop).ToList());
			List<string> list2 = func(beamSectionRebarData_1.MainBars.Where((RebarInfo x) => !x.IsTop).ToList());
			if (!list.SequenceEqual(list2))
			{
				Log($"Mismatch MainBot: Count {list.Count} vs {list2.Count}. Keys: {string.Join(";", list)} VS {string.Join(";", list2)}");
				return false;
			}
		}
		if (mcdMongBangViewModel_0.IsCompareExtraRebar)
		{
			List<string> list3 = func(beamSectionRebarData_0.ExtraBars.Where((RebarInfo x) => x.IsTop).ToList());
			List<string> list4 = func(beamSectionRebarData_1.ExtraBars.Where((RebarInfo x) => x.IsTop).ToList());
			if (!list3.SequenceEqual(list4))
			{
				Log($"Mismatch ExtraTop: Count {list3.Count} vs {list4.Count}. Keys: {string.Join(";", list3)} VS {string.Join(";", list4)}");
				return false;
			}
			List<string> list5 = func(beamSectionRebarData_0.ExtraBars.Where((RebarInfo x) => !x.IsTop).ToList());
			List<string> list6 = func(beamSectionRebarData_1.ExtraBars.Where((RebarInfo x) => !x.IsTop).ToList());
			if (!list5.SequenceEqual(list6))
			{
				Log($"Mismatch ExtraBot: Count {list5.Count} vs {list6.Count}. Keys: {string.Join(";", list5)} VS {string.Join(";", list6)}");
				return false;
			}
		}
		if (mcdMongBangViewModel_0.IsCompareStirrup)
		{
			List<StirrupInfo> list_ = XQ2i8gpCGyM(beamSectionRebarData_0.Stirrups);
			List<StirrupInfo> list_2 = XQ2i8gpCGyM(beamSectionRebarData_1.Stirrups);
			string text = MBIi8aJWVY2(list_);
			string text2 = MBIi8aJWVY2(list_2);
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

	private List<StirrupInfo> XQ2i8gpCGyM(List<StirrupInfo> list_0)
	{
		List<StirrupInfo> list = new List<StirrupInfo>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		foreach (IGrouping<string, StirrupInfo> item in from s in list_0
			group s by s.TypeName)
		{
			foreach (StirrupInfo item2 in item)
			{
				list.Add(new StirrupInfo
				{
					TypeName = item2.TypeName,
					Spacing = item2.Spacing
				});
			}
		}
		return list;
	}

	private string MBIi8aJWVY2(List<StirrupInfo> list_0)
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

	private void FSei8K0ZBEG(Document document_0, List<ElementId> list_0, View view_0, McdMongBangViewModel mcdMongBangViewModel_0)
	{
		ElementId elementId = yd6i8EiRbOv(document_0, view_0);
		if (elementId == null && mcdMongBangViewModel_0.SelectedSheet != null)
		{
			elementId = mcdMongBangViewModel_0.SelectedSheet.Element.Id;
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
					if (mcdMongBangViewModel_0.SelectedViewportType?.Element != null)
					{
						try
						{
							viewport2.ChangeTypeId(mcdMongBangViewModel_0.SelectedViewportType.Element.Id);
						}
						catch (Exception ex)
						{
							Log("Failed to apply Viewport Type: " + ex.Message);
						}
					}
					try
					{
						double num5 = mcdMongBangViewModel_0.ViewportLabelOffsetMM / 304.8;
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

	private ElementId yd6i8EiRbOv(Document document_0, View view_0)
	{
		return new FilteredElementCollector(document_0).OfClass(typeof(Viewport)).Cast<Viewport>().FirstOrDefault((Viewport x) => x.ViewId == view_0.Id)?.SheetId;
	}

	private bool B17i84DDNK2(FamilyInstance familyInstance_0, Transform transform_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = double.MaxValue;
		double_1 = double.MinValue;
		double_2 = double.MaxValue;
		double_3 = double.MinValue;
		if (familyInstance_0 == null)
		{
			return false;
		}
		Options options = new Options
		{
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(options);
		if (!(geometryElement == null))
		{
			Transform inverse = transform_0.Inverse;
			bool flag = false;
			foreach (GeometryObject item in geometryElement)
			{
				Solid solid = item as Solid;
				if (solid == null && item is GeometryInstance geometryInstance)
				{
					foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
					{
						if (item2 is Solid { Volume: not (<=0.001) } solid2)
						{
							solid = solid2;
							break;
						}
					}
				}
				if (!(solid != null) || !(solid.Volume > 0.001))
				{
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					Mesh mesh = face.Triangulate();
					if (!(mesh != null))
					{
						continue;
					}
					foreach (XYZ vertex in mesh.Vertices)
					{
						XYZ xYZ = inverse.OfPoint(vertex);
						if (!(xYZ.X >= double_0))
						{
							double_0 = xYZ.X;
						}
						if (!(xYZ.X <= double_1))
						{
							double_1 = xYZ.X;
						}
						if (!(xYZ.Y >= double_2))
						{
							double_2 = xYZ.Y;
						}
						if (!(xYZ.Y <= double_3))
						{
							double_3 = xYZ.Y;
						}
						flag = true;
					}
				}
			}
			if (!flag || !(double_0 < double_1))
			{
				return false;
			}
			return double_2 < double_3;
		}
		return false;
	}

	private void FMIi8ounbH1(Document document_0, ViewSection viewSection_0, HashSet<ElementId> hashSet_0)
	{
		try
		{
			List<Element> list = new FilteredElementCollector(document_0, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().ToList();
			List<ElementId> list2 = new List<ElementId>();
			foreach (Element item in list)
			{
				ElementId elementId = ElementId.InvalidElementId;
				if (!(item is Rebar rebar))
				{
					if (item is RebarInSystem rebarInSystem)
					{
						elementId = rebarInSystem.GetHostId();
					}
				}
				else
				{
					elementId = rebar.GetHostId();
				}
				if (!(elementId != ElementId.InvalidElementId))
				{
					continue;
				}
				Element element = document_0.GetElement(elementId);
				if (element != null && element.Category != null)
				{
					int num = element.Category.Id.bqynAg4Pog4();
					if ((num == -2001300 || num == -2001320) && !hashSet_0.Contains(elementId))
					{
						list2.Add(item.Id);
					}
				}
			}
			if (list2.Count <= 0)
			{
				return;
			}
			List<ElementId> list3 = new List<ElementId>();
			foreach (ElementId item2 in list2)
			{
				Element element2 = document_0.GetElement(item2);
				if (element2 != null && element2.CanBeHidden(viewSection_0) && !element2.IsHidden(viewSection_0))
				{
					list3.Add(item2);
				}
			}
			if (list3.Count > 0)
			{
				viewSection_0.HideElements(list3);
				Log($"HideOtherRebarsInView: Hidden {list3.Count} other rebar elements in view {viewSection_0.Name}");
			}
		}
		catch (Exception ex)
		{
			Log("HideOtherRebarsInView Error: " + ex.Message);
		}
	}

	private void wv4i8k2Xl4M(Document document_0, ViewSection viewSection_0, HashSet<ElementId> hashSet_0)
	{
		try
		{
			IList<Element> list = new FilteredElementCollector(document_0, viewSection_0.Id).WherePasses(new LogicalOrFilter(new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation), new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming))).WhereElementIsNotElementType().ToElements();
			List<ElementId> list2 = new List<ElementId>();
			foreach (Element item in list)
			{
				if (item != null && !hashSet_0.Contains(item.Id) && item.CanBeHidden(viewSection_0) && !item.IsHidden(viewSection_0))
				{
					list2.Add(item.Id);
				}
			}
			if (list2.Count > 0)
			{
				viewSection_0.HideElements(list2);
				Log($"HideOtherFoundationsAndFramingInView: Hidden {list2.Count} other foundation/framing elements in view {viewSection_0.Name}");
			}
		}
		catch (Exception ex)
		{
			Log("HideOtherFoundationsAndFramingInView Error: " + ex.Message);
		}
	}

	internal static bool g0X9fFQH5rIsw4F9I0cP()
	{
		return LiCjQTQH8owJLyjLDOdb == null;
	}
}
