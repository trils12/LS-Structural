using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class SafeFoundationExporter
{
	private static object sKcupH6d9TsvjhRDNoZv;

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void ST6NqOu5VLj([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid clsid, nint reserved, [MarshalAs(UnmanagedType.IUnknown)] out object obj);

	public static bool vwTNqqHKyak(FoundationWorkspace foundationWorkspace_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, out string string_0, bool bool_0 = false)
	{
		string_0 = string.Empty;
		if (foundationWorkspace_0 != null)
		{
			if (!bool_0)
			{
				if (foundationWorkspace_0.PileCaps.Count == 0 && foundationWorkspace_0.StripFootings.Count == 0)
				{
					if (foundationWorkspace_0.BaseReactions.Count == 0 && yju4XAN5B8vaWQyoLta7_0 != null)
					{
						FoundationDesignCalculator.ExENO4JcMCk(yju4XAN5B8vaWQyoLta7_0, foundationWorkspace_0);
					}
					FoundationDesignCalculator.cVhNOok2dEe(foundationWorkspace_0, foundationWorkspace_0.DefaultRallow, foundationWorkspace_0.DefaultPileKz, foundationWorkspace_0.DefaultPileDiameter);
					FoundationDesignCalculator.NrKNOkwvYYm(foundationWorkspace_0, foundationWorkspace_0.DefaultBeamWidth, foundationWorkspace_0.DefaultBeamHeight);
				}
				if (foundationWorkspace_0.PileCaps.Count == 0 && foundationWorkspace_0.StripFootings.Count == 0)
				{
					string_0 = "Khong co dai coc hoac mong bang nao de day sang CSI SAFE.";
					return false;
				}
			}
			else
			{
				if (foundationWorkspace_0.StripFootings.Count == 0)
				{
					if (foundationWorkspace_0.BaseReactions.Count == 0 && yju4XAN5B8vaWQyoLta7_0 != null)
					{
						FoundationDesignCalculator.ExENO4JcMCk(yju4XAN5B8vaWQyoLta7_0, foundationWorkspace_0);
					}
					FoundationDesignCalculator.dBQNOzGVCxX(foundationWorkspace_0);
				}
				if (foundationWorkspace_0.StripFootings.Count == 0)
				{
					string_0 = "Khong co mong bang nao de day sang CSI SAFE.";
					return false;
				}
			}
			try
			{
				CsiApiAssemblyResolver.Dq7MaVQPbYH();
				object obj = null;
				string[] array = new string[2] { "CSI.SAFE.API.ETABSObject", "CSI.SAFE.API.SAFEObject" };
				string[] array2 = array;
				foreach (string string_1 in array2)
				{
					try
					{
						ST6NqOu5VLj(string_1, out var guid_);
						GetActiveObject(ref guid_, IntPtr.Zero, out var obj2);
						if (obj2 != null)
						{
							obj = obj2;
							break;
						}
					}
					catch
					{
					}
				}
				if (obj == null)
				{
					Process[] processesByName = Process.GetProcessesByName("SAFE");
					if (processesByName != null && processesByName.Length != 0)
					{
						try
						{
							Helper obj4 = new Helper();
							MethodInfo method = typeof(Helper).GetMethod("GetObjectProcess", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
							if (method != null)
							{
								array2 = array;
								foreach (string text in array2)
								{
									try
									{
										obj = method.Invoke(obj4, new object[2]
										{
											text,
											processesByName[0].Id
										});
										if (obj == null)
										{
											continue;
										}
									}
									catch
									{
										continue;
									}
									break;
								}
							}
						}
						catch
						{
						}
					}
				}
				if (obj == null)
				{
					string_0 = "Khong tim thay CSI SAFE dang mo tren may. Vui long mo CSI SAFE (v20+ hoac cu hon) va tao model moi truoc khi xuat.";
					return false;
				}
				cSapModel sapModel = ((cOAPI)obj).SapModel;
				if (sapModel != null)
				{
					try
					{
						sapModel.SetModelIsLocked(Lockit: false);
					}
					catch
					{
					}
					sapModel.SetPresentUnits(eUnits.kN_m_C);
					double BaseElevation = 0.0;
					int NumberStories = 0;
					string[] StoryNames = null;
					double[] StoryElevations = null;
					double[] StoryHeights = null;
					double[] SpliceHeight = null;
					bool[] IsMasterStory = null;
					bool[] SpliceAbove = null;
					string[] SimilarToStory = null;
					int[] color = null;
					if (sapModel.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) != 0 || NumberStories == 0 || StoryNames == null || StoryNames.Length == 0)
					{
						try
						{
							sapModel.InitializeNewModel(eUnits.kN_m_C);
							sapModel.File.NewBlank();
							sapModel.SetPresentUnits(eUnits.kN_m_C);
							sapModel.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
						}
						catch
						{
						}
					}
					double num = 0.0;
					string value = "Story1";
					if (StoryNames != null && StoryNames.Length != 0 && StoryElevations != null && StoryElevations.Length != 0)
					{
						value = StoryNames[0];
						num = StoryElevations[0];
					}
					u4MNqgcKh8E(sapModel, "B25", 30000000.0, 0.2);
					u4MNqgcKh8E(sapModel, "B30", 32500000.0, 0.2);
					HcsNqarFBhQ(sapModel, "CB400V");
					if (yju4XAN5B8vaWQyoLta7_0 != null && yju4XAN5B8vaWQyoLta7_0.Grids.Count > 0)
					{
						JfZNqogmos2(sapModel, yju4XAN5B8vaWQyoLta7_0);
					}
					HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					HashSet<string> hashSet3 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					if (!bool_0)
					{
						foreach (HtPileCapModel pileCap in foundationWorkspace_0.PileCaps)
						{
							double num2 = ((pileCap.Thickness <= 0.0) ? foundationWorkspace_0.DefaultCapHeight : pileCap.Thickness);
							string text2 = $"DC_H{(int)Math.Round(num2 * 1000.0)}";
							if (hashSet.Add(text2))
							{
								HCPNqKu1jmJ(sapModel, text2, num2, "B25");
							}
						}
						foreach (HtTieBeamModel tieBeam in foundationWorkspace_0.TieBeams)
						{
							string text3 = $"GB_{(int)Math.Round(tieBeam.Width * 1000.0)}x{(int)Math.Round(tieBeam.Height * 1000.0)}";
							if (hashSet2.Add(text3))
							{
								UNcNqEJ0gUs(sapModel, text3, tieBeam.Height, tieBeam.Width, "B25", "CB400V");
							}
						}
					}
					else
					{
						foreach (HtStripFootingModel stripFooting in foundationWorkspace_0.StripFootings)
						{
							double num3 = ((stripFooting.FlangeThickness <= 0.05) ? 0.3 : stripFooting.FlangeThickness);
							string text4 = $"SLAB_Strip_{(int)Math.Round(num3 * 1000.0)}";
							if (hashSet3.Add(text4))
							{
								HCPNqKu1jmJ(sapModel, text4, num3, "B25");
							}
							string text5 = $"SB_{(int)Math.Round(stripFooting.BeamWidth * 1000.0)}x{(int)Math.Round(stripFooting.BeamHeight * 1000.0)}";
							if (hashSet2.Add(text5))
							{
								UNcNqEJ0gUs(sapModel, text5, stripFooting.BeamHeight, stripFooting.BeamWidth, "B25", "CB400V");
							}
						}
						foreach (HtTieBeamModel tieBeam2 in foundationWorkspace_0.TieBeams)
						{
							string text6 = $"GB_{(int)Math.Round(tieBeam2.Width * 1000.0)}x{(int)Math.Round(tieBeam2.Height * 1000.0)}";
							if (hashSet2.Add(text6))
							{
								UNcNqEJ0gUs(sapModel, text6, tieBeam2.Height, tieBeam2.Width, "B25", "CB400V");
							}
						}
					}
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					int num7 = 0;
					int num8 = 0;
					int num9 = 0;
					if (bool_0)
					{
						foreach (HtStripFootingModel stripFooting2 in foundationWorkspace_0.StripFootings)
						{
							double num10 = ((stripFooting2.FlangeThickness <= 0.05) ? 0.3 : stripFooting2.FlangeThickness);
							string propName = $"SLAB_Strip_{(int)Math.Round(num10 * 1000.0)}";
							List<HtVec> list = stripFooting2.SlabBoundary;
							if (list == null || list.Count < 3)
							{
								list = (stripFooting2.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(stripFooting2, foundationWorkspace_0));
							}
							if (list != null && list.Count >= 3)
							{
								int count = list.Count;
								double[] X = list.Select((HtVec p) => p.X).ToArray();
								double[] Y = list.Select((HtVec p) => p.Y).ToArray();
								double[] Z = Enumerable.Repeat(num, count).ToArray();
								string Name = "";
								if (sapModel.AreaObj.AddByCoord(count, ref X, ref Y, ref Z, ref Name, propName) != 0 || string.IsNullOrEmpty(Name))
								{
									sapModel.AreaObj.AddByCoord(count, ref X, ref Y, ref Z, ref Name);
									if (!string.IsNullOrEmpty(Name))
									{
										try
										{
											sapModel.AreaObj.SetProperty(Name, propName);
										}
										catch
										{
										}
									}
								}
								if (!string.IsNullOrEmpty(Name))
								{
									num7++;
									double num11 = ((stripFooting2.SoilModulusCz <= 0.0) ? 30000.0 : stripFooting2.SoilModulusCz);
									try
									{
										string text7 = $"SPRING_{(int)num11}";
										try
										{
											sapModel.PropAreaSpring.SetAreaSpringProp(text7, num11 / 10.0, num11 / 10.0, num11, 0, 0);
										}
										catch
										{
										}
										sapModel.AreaObj.SetSpringAssignment(Name, text7);
									}
									catch
									{
									}
								}
							}
							string propName2 = $"SB_{(int)Math.Round(stripFooting2.BeamWidth * 1000.0)}x{(int)Math.Round(stripFooting2.BeamHeight * 1000.0)}";
							string Name2 = "";
							if (sapModel.FrameObj.AddByCoord(stripFooting2.X1, stripFooting2.Y1, num, stripFooting2.X2, stripFooting2.Y2, num, ref Name2, propName2) != 0 || string.IsNullOrEmpty(Name2))
							{
								sapModel.FrameObj.AddByCoord(stripFooting2.X1, stripFooting2.Y1, num, stripFooting2.X2, stripFooting2.Y2, num, ref Name2);
								if (!string.IsNullOrEmpty(Name2))
								{
									try
									{
										sapModel.FrameObj.SetSection(Name2, propName2);
									}
									catch
									{
									}
								}
							}
							if (!string.IsNullOrEmpty(Name2))
							{
								num8++;
							}
						}
						foreach (HtTieBeamModel tieBeam3 in foundationWorkspace_0.TieBeams)
						{
							string propName3 = $"GB_{(int)Math.Round(tieBeam3.Width * 1000.0)}x{(int)Math.Round(tieBeam3.Height * 1000.0)}";
							string Name3 = "";
							if (sapModel.FrameObj.AddByCoord(tieBeam3.X1, tieBeam3.Y1, num, tieBeam3.X2, tieBeam3.Y2, num, ref Name3, propName3) == 0 && !string.IsNullOrEmpty(Name3))
							{
								num6++;
							}
						}
					}
					else
					{
						foreach (HtPileCapModel pileCap2 in foundationWorkspace_0.PileCaps)
						{
							double num12 = ((pileCap2.Thickness <= 0.0) ? foundationWorkspace_0.DefaultCapHeight : pileCap2.Thickness);
							string propName4 = $"DC_H{(int)Math.Round(num12 * 1000.0)}";
							List<HtVec> list3 = pileCap2.GetBoundaryPolygon();
							if (list3 == null || list3.Count < 3)
							{
								double num13 = pileCap2.Length * 0.5;
								double num14 = pileCap2.Width * 0.5;
								list3 = new List<HtVec>
								{
									new HtVec(pileCap2.Cx - num13, pileCap2.Cy - num14),
									new HtVec(pileCap2.Cx + num13, pileCap2.Cy - num14),
									new HtVec(pileCap2.Cx + num13, pileCap2.Cy + num14),
									new HtVec(pileCap2.Cx - num13, pileCap2.Cy + num14)
								};
							}
							foreach (HtTieBeamModel PkdGQlnWcQV in foundationWorkspace_0.TieBeams)
							{
								HtPileCapModel htPileCapModel_ = foundationWorkspace_0.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == PkdGQlnWcQV.StartCapId);
								HtPileCapModel htPileCapModel_2 = foundationWorkspace_0.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == PkdGQlnWcQV.EndCapId);
								if (ubxNqkHnOPI(PkdGQlnWcQV, htPileCapModel_, htPileCapModel_2, out var htVec_, out var htVec_2))
								{
									if (PkdGQlnWcQV.StartCapId == pileCap2.Id)
									{
										FoundationDesignCalculator.fYPNOdZnDMC(list3, htVec_);
									}
									if (PkdGQlnWcQV.EndCapId == pileCap2.Id)
									{
										FoundationDesignCalculator.fYPNOdZnDMC(list3, htVec_2);
									}
								}
							}
							int count2 = list3.Count;
							double[] X2 = new double[count2];
							double[] Y2 = new double[count2];
							double[] Z2 = new double[count2];
							for (int num15 = 0; num15 < count2; num15++)
							{
								X2[num15] = list3[num15].X;
								Y2[num15] = list3[num15].Y;
								Z2[num15] = num;
							}
							string Name4 = "";
							if (sapModel.AreaObj.AddByCoord(count2, ref X2, ref Y2, ref Z2, ref Name4, propName4) != 0)
							{
								sapModel.AreaObj.AddByCoord(count2, ref X2, ref Y2, ref Z2, ref Name4);
								if (!string.IsNullOrEmpty(Name4))
								{
									sapModel.AreaObj.SetProperty(Name4, propName4);
								}
							}
							if (!string.IsNullOrEmpty(Name4))
							{
								num4++;
							}
							foreach (HtPileModel pile in pileCap2.Piles)
							{
								string Name5 = "";
								sapModel.PointObj.AddCartesian(pile.X, pile.Y, num, ref Name5);
								if (string.IsNullOrEmpty(Name5))
								{
									continue;
								}
								double num16;
								if (pile.Kz <= 0.0)
								{
									num16 = ((!(foundationWorkspace_0.DefaultPileKz <= 0.0)) ? foundationWorkspace_0.DefaultPileKz : 25000.0);
								}
								else
								{
									num16 = pile.Kz;
								}
								double[] k = new double[6] { 0.0, 0.0, num16, 0.0, 0.0, 0.0 };
								string text8 = $"Pile_Kz_{(int)Math.Round(num16)}";
								try
								{
									sapModel.PropPointSpring.SetPointSpringProp(text8, 1, ref k, "Global", "", "", 0.0, -1);
									sapModel.PointObj.SetSpringAssignment(Name5, text8);
								}
								catch
								{
									try
									{
										sapModel.PointObj.SetSpring(Name5, ref k, eItemType.Objects, IsLocalCSys: false, Replace: true);
									}
									catch
									{
									}
								}
								num5++;
							}
						}
						foreach (HtTieBeamModel oPbGQxG7hEO in foundationWorkspace_0.TieBeams)
						{
							HtPileCapModel htPileCapModel_3 = foundationWorkspace_0.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == oPbGQxG7hEO.StartCapId);
							HtPileCapModel htPileCapModel_4 = foundationWorkspace_0.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == oPbGQxG7hEO.EndCapId);
							if (ubxNqkHnOPI(oPbGQxG7hEO, htPileCapModel_3, htPileCapModel_4, out var htVec_3, out var htVec_4))
							{
								string propName5 = $"GB_{(int)Math.Round(oPbGQxG7hEO.Width * 1000.0)}x{(int)Math.Round(oPbGQxG7hEO.Height * 1000.0)}";
								string Name6 = "";
								if (sapModel.FrameObj.AddByCoord(htVec_3.X, htVec_3.Y, num, htVec_4.X, htVec_4.Y, num, ref Name6, propName5) == 0 && !string.IsNullOrEmpty(Name6))
								{
									num6++;
								}
							}
						}
					}
					object source;
					if (foundationWorkspace_0.BaseReactions.Count > 0)
					{
						source = foundationWorkspace_0.BaseReactions.ToList();
					}
					else
					{
						source = ((yju4XAN5B8vaWQyoLta7_0 != null) ? foundationWorkspace_0.AllBaseReactions.ToList() : new List<HtColumnBaseReaction>());
					}
					HashSet<string> hashSet4 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					foreach (IGrouping<string, HtColumnBaseReaction> item in (from c in (IEnumerable<HtColumnBaseReaction>)source
						group c by (c.ColumnId <= 0) ? $"PT_{Math.Round(c.X, 3):F3}_{Math.Round(c.Y, 3):F3}" : $"ID_{c.ColumnId}").ToList())
					{
						HtColumnBaseReaction htColumnBaseReaction = item.First();
						string Name7 = "";
						sapModel.PointObj.AddCartesian(htColumnBaseReaction.X, htColumnBaseReaction.Y, num, ref Name7);
						if (string.IsNullOrEmpty(Name7))
						{
							continue;
						}
						bool flag = false;
						foreach (HtColumnBaseReaction item2 in item)
						{
							if (item2.ComboReactions.Count <= 0)
							{
								if (Math.Abs(item2.N) > 0.001)
								{
									string text9 = ((!string.IsNullOrEmpty(item2.ComboName)) ? item2.ComboName : "UCOMBO1");
									if (hashSet4.Add(text9))
									{
										cftNq45JfGn(sapModel, text9);
									}
									double[] Value = new double[6]
									{
										item2.Vx,
										item2.Vy,
										0.0 - item2.N,
										item2.Mx,
										item2.My,
										0.0
									};
									sapModel.PointObj.SetLoadForce(Name7, text9, ref Value, Replace: true);
									flag = true;
								}
								continue;
							}
							foreach (KeyValuePair<string, (double, double, double, double, double)> comboReaction in item2.ComboReactions)
							{
								string key = comboReaction.Key;
								var (num17, num18, num19, num20, num21) = comboReaction.Value;
								if (hashSet4.Add(key))
								{
									cftNq45JfGn(sapModel, key);
								}
								double[] Value2 = new double[6]
								{
									num18,
									num19,
									0.0 - num17,
									num20,
									num21,
									0.0
								};
								sapModel.PointObj.SetLoadForce(Name7, key, ref Value2, Replace: true);
								flag = true;
							}
						}
						if (flag)
						{
							num9++;
						}
					}
					try
					{
						sapModel.View.RefreshView(0, Zoom: false);
					}
					catch
					{
					}
					if (!bool_0)
					{
						string_0 = $"Da day truc tiep Mong Coc sang CSI SAFE (Tang {value}, Z={num:F2}m): {num4} dai coc, {num5} coc lo xo (Kz), {num6} dam giang, {num9} nut phan luc chan cot. (Luu y: Chon Plan View -> {value} hoac bam Up Arrow trong SAFE de xem day du).";
					}
					else
					{
						string value2 = ((num6 <= 0) ? "" : $", {num6} dam giang");
						string_0 = $"Da day truc tiep Mong Bang sang CSI SAFE (Tang {value}, Z={num:F2}m): {num7} ban mong bang (Slab Areas), {num8} dam mong bang (Frames){value2}, {num9} nut phan luc chan cot. (Luu y: Chon Plan View -> {value} hoac bam Up Arrow trong SAFE de xem day du).";
					}
					return true;
				}
				string_0 = "Khong the truy cap SapModel tu CSI SAFE. Vui long mo mot file hoac tao Blank Model trong SAFE.";
				return false;
			}
			catch (Exception ex)
			{
				string_0 = "Loi khi day sang CSI SAFE: " + ex.Message;
				return false;
			}
		}
		string_0 = "Du lieu mo hinh mong (FoundationEngine) chua duoc khoi tao.";
		return false;
	}

	private static void u4MNqgcKh8E(cSapModel cSapModel_0, string string_0, double double_0, double double_1)
	{
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (cSapModel_0.PropMaterial.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null || !MyName.Contains(string_0, StringComparer.OrdinalIgnoreCase))
			{
				cSapModel_0.PropMaterial.SetMaterial(string_0, eMatType.Concrete);
				cSapModel_0.PropMaterial.SetMPIsotropic(string_0, double_0, double_1, 1E-05);
				cSapModel_0.PropMaterial.SetWeightAndMass(string_0, 1, 0.0);
			}
		}
		catch
		{
		}
	}

	private static void HcsNqarFBhQ(cSapModel cSapModel_0, string string_0)
	{
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (cSapModel_0.PropMaterial.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null || !MyName.Contains(string_0, StringComparer.OrdinalIgnoreCase))
			{
				cSapModel_0.PropMaterial.SetMaterial(string_0, eMatType.Rebar);
			}
		}
		catch
		{
		}
	}

	private static void HCPNqKu1jmJ(cSapModel cSapModel_0, string string_0, double double_0, string string_1)
	{
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (cSapModel_0.PropArea.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null || !MyName.Contains(string_0, StringComparer.OrdinalIgnoreCase))
			{
				cSapModel_0.PropArea.SetSlab(string_0, eSlabType.Slab, eShellType.ShellThick, string_1, double_0);
			}
		}
		catch
		{
		}
	}

	private static void UNcNqEJ0gUs(cSapModel cSapModel_0, string string_0, double double_0, double double_1, string string_1, string string_2)
	{
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (cSapModel_0.PropFrame.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null || !MyName.Contains(string_0, StringComparer.OrdinalIgnoreCase))
			{
				cSapModel_0.PropFrame.SetRectangle(string_0, string_1, double_0, double_1);
				try
				{
					cSapModel_0.PropFrame.SetRebarBeam(string_0, string_2, string_2, 0.05, 0.05, 0.0, 0.0, 0.0, 0.0);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	private static void cftNq45JfGn(cSapModel cSapModel_0, string string_0)
	{
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (cSapModel_0.LoadPatterns.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null || !MyName.Contains(string_0, StringComparer.OrdinalIgnoreCase))
			{
				cSapModel_0.LoadPatterns.Add(string_0, eLoadPatternType.Other);
			}
		}
		catch
		{
		}
	}

	private static void JfZNqogmos2(cSapModel cSapModel_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		try
		{
			string text = "G1";
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (cSapModel_0.GridSys.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null && MyName.Length != 0)
				{
					text = MyName[0];
				}
			}
			catch
			{
			}
			try
			{
				cSapModel_0.GridSys.SetGridSys(text, 0.0, 0.0, 0.0);
			}
			catch
			{
			}
			string tableKey = "Grid Definitions - Grid Lines";
			int TableVersion = 0;
			string[] FieldsKeysIncluded = null;
			int NumberRecords = 0;
			string[] TableData = null;
			if (cSapModel_0.DatabaseTables.GetTableForEditingArray(tableKey, "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || FieldsKeysIncluded == null || FieldsKeysIncluded.Length == 0)
			{
				FieldsKeysIncluded = new string[6] { "Name", "LineType", "ID", "Ordinate", "Visible", "BubbleLoc" };
				NumberRecords = 0;
				TableData = new string[0];
				TableVersion = 0;
			}
			int num = FieldsKeysIncluded.Length;
			int num2 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Name", StringComparison.OrdinalIgnoreCase));
			int num3 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("LineType", StringComparison.OrdinalIgnoreCase) || f.IndexOf("Type", StringComparison.OrdinalIgnoreCase) >= 0);
			int num4 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("ID", StringComparison.OrdinalIgnoreCase));
			int num5 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Ordinate", StringComparison.OrdinalIgnoreCase) || f.IndexOf("Ordinate", StringComparison.OrdinalIgnoreCase) >= 0);
			int num6 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Visible", StringComparison.OrdinalIgnoreCase));
			int num7 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("BubbleLoc", StringComparison.OrdinalIgnoreCase) || f.IndexOf("Bubble", StringComparison.OrdinalIgnoreCase) >= 0);
			if (num2 < 0 || num3 < 0 || num4 < 0 || num5 < 0)
			{
				return;
			}
			List<string[]> list = new List<string[]>();
			if (NumberRecords > 0 && TableData != null && num2 >= 0)
			{
				for (int num8 = 0; num8 < NumberRecords; num8++)
				{
					int num9 = num8 * num;
					if (num9 + num <= TableData.Length && !string.Equals(TableData[num9 + num2], text, StringComparison.OrdinalIgnoreCase))
					{
						string[] array = new string[num];
						Array.Copy(TableData, num9, array, 0, num);
						list.Add(array);
					}
				}
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (HtGridLine grid in yju4XAN5B8vaWQyoLta7_0.Grids)
			{
				string[] array2 = new string[num];
				for (int num10 = 0; num10 < num; num10++)
				{
					array2[num10] = "";
				}
				array2[num2] = text;
				bool flag = string.Equals(grid.Direction, "Y", StringComparison.OrdinalIgnoreCase);
				array2[num3] = ((!flag) ? "Y (Cartesian)" : "X (Cartesian)");
				array2[num4] = grid.Name;
				array2[num5] = (flag ? grid.X1.ToString("F3", invariantCulture) : grid.Y1.ToString("F3", invariantCulture));
				if (num6 >= 0)
				{
					array2[num6] = "Yes";
				}
				if (num7 >= 0)
				{
					array2[num7] = "End";
				}
				list.Add(array2);
			}
			string[] TableData2 = new string[list.Count * num];
			for (int num11 = 0; num11 < list.Count; num11++)
			{
				Array.Copy(list[num11], 0, TableData2, num11 * num, num);
			}
			int count = list.Count;
			if (cSapModel_0.DatabaseTables.SetTableForEditingArray(tableKey, ref TableVersion, ref FieldsKeysIncluded, count, ref TableData2) == 0)
			{
				int NumFatalErrors = 0;
				int NumErrorMsgs = 0;
				int NumWarnMsgs = 0;
				int NumInfoMsgs = 0;
				string ImportLog = "";
				cSapModel_0.DatabaseTables.ApplyEditedTables(FillImportLog: false, ref NumFatalErrors, ref NumErrorMsgs, ref NumWarnMsgs, ref NumInfoMsgs, ref ImportLog);
			}
		}
		catch
		{
		}
	}

	private static bool ubxNqkHnOPI(HtTieBeamModel tb, HtPileCapModel? htPileCapModel_0, HtPileCapModel? htPileCapModel_1, out HtVec htVec_0, out HtVec htVec_1)
	{
		htVec_0 = new HtVec(tb.X1, tb.Y1);
		htVec_1 = new HtVec(tb.X2, tb.Y2);
		if (!tb.HasClearSpan || tb.ClearLength < 0.05)
		{
			double num = tb.X2 - tb.X1;
			double num2 = tb.Y2 - tb.Y1;
			if (Math.Sqrt(num * num + num2 * num2) >= 0.05)
			{
				List<HtVec> list = htPileCapModel_0?.GetBoundaryPolygon();
				List<HtVec> list2 = htPileCapModel_1?.GetBoundaryPolygon();
				double num3 = 0.0;
				if (list != null && list.Count >= 3)
				{
					List<double> list3 = WkGNqAPJsXR(tb.X1, tb.Y1, tb.X2, tb.Y2, list);
					if (list3.Count > 0)
					{
						List<double> list4 = list3.Where((double t) => t < 0.95).ToList();
						if (list4.Count > 0)
						{
							num3 = list4.Max();
						}
					}
				}
				double num4 = 1.0;
				if (list2 != null && list2.Count >= 3)
				{
					List<double> list5 = WkGNqAPJsXR(tb.X1, tb.Y1, tb.X2, tb.Y2, list2);
					if (list5.Count > 0)
					{
						List<double> list6 = list5.Where((double t) => t > 0.05).ToList();
						if (list6.Count > 0)
						{
							num4 = list6.Min();
						}
					}
				}
				if (num4 > num3 + 0.0001)
				{
					htVec_0 = new HtVec(tb.X1 + num3 * num, tb.Y1 + num3 * num2);
					htVec_1 = new HtVec(tb.X1 + num4 * num, tb.Y1 + num4 * num2);
					return (htVec_1 - htVec_0).Length >= 0.05;
				}
				return false;
			}
			return false;
		}
		htVec_0 = new HtVec(tb.ClearX1, tb.ClearY1);
		htVec_1 = new HtVec(tb.ClearX2, tb.ClearY2);
		return true;
	}

	private static List<double> WkGNqAPJsXR(double double_0, double double_1, double double_2, double double_3, List<HtVec> list_0)
	{
		List<double> list = new List<double>();
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-08)
		{
			int count = list_0.Count;
			for (int i = 0; i < count; i++)
			{
				HtVec htVec = list_0[i];
				HtVec htVec2 = list_0[(i + 1) % count];
				double num4 = htVec2.X - htVec.X;
				double num5 = htVec2.Y - htVec.Y;
				double num6 = (0.0 - num) * num5 + num2 * num4;
				if (Math.Abs(num6) >= 1E-09)
				{
					double num7 = htVec.X - double_0;
					double num8 = htVec.Y - double_1;
					double num9 = ((0.0 - num7) * num5 + num8 * num4) / num6;
					double num10 = (num * num8 - num2 * num7) / num6;
					if (!(num9 < -0.0001) && num9 <= 1.0001 && num10 >= -0.0001 && num10 <= 1.0001)
					{
						list.Add(Math.Max(0.0, Math.Min(1.0, num9)));
					}
				}
				else if (Math.Abs((0.0 - num2) * htVec.X + num * htVec.Y + (double_0 * double_3 - double_2 * double_1)) / Math.Sqrt(num3) < 0.01)
				{
					double num11 = ((htVec.X - double_0) * num + (htVec.Y - double_1) * num2) / num3;
					if (!(num11 < -0.0001) && num11 <= 1.0001)
					{
						list.Add(Math.Max(0.0, Math.Min(1.0, num11)));
					}
					double num12 = ((htVec2.X - double_0) * num + (htVec2.Y - double_1) * num2) / num3;
					if (num12 >= -0.0001 && num12 <= 1.0001)
					{
						list.Add(Math.Max(0.0, Math.Min(1.0, num12)));
					}
				}
			}
			return list;
		}
		return list;
	}

	internal static bool iXOU3e6dxwCECaBmlAgM()
	{
		return sKcupH6d9TsvjhRDNoZv == null;
	}
}
