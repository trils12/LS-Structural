using System;
using System.Collections.Generic;
using System.Linq;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public static class EtabsModelBuilder
{
	internal static object P833uy6w7PgEptG7FWlK;

	public static bool OUrmglMa2Kt(StructuralModel3D structuralModel3D_0, out string string_0)
	{
		string_0 = string.Empty;
		if (structuralModel3D_0 != null)
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			cOAPI cOAPI2 = null;
			cSapModel cSapModel2 = null;
			try
			{
				cHelper cHelper2 = new Helper();
				try
				{
					cOAPI2 = cHelper2.GetObject("CSI.ETABS.API.ETABSObject");
				}
				catch
				{
				}
				if (cOAPI2 == null)
				{
					cOAPI2 = cHelper2.CreateObjectProgID("CSI.ETABS.API.ETABSObject");
					if (cOAPI2 == null)
					{
						string_0 = "Không thể khởi chạy ứng dụng ETABS. Vui lòng kiểm tra cài đặt ETABS v20+.";
						return false;
					}
					cOAPI2.ApplicationStart();
				}
				cSapModel2 = cOAPI2.SapModel;
				cSapModel2.InitializeNewModel(eUnits.kN_m_C);
				cSapModel2.File.NewBlank();
				int num = structuralModel3D_0.Stories.Count - 1;
				if (num > 0)
				{
					string[] StoryNames = (from s in structuralModel3D_0.Stories.Skip(1)
						select s.Name).ToArray();
					double[] StoryHeights = (from s in structuralModel3D_0.Stories.Skip(1)
						select s.Height).ToArray();
					bool[] IsMasterStory = new bool[num];
					string[] SimilarToStory = new string[num];
					bool[] SpliceAbove = new bool[num];
					double[] SpliceHeight = new double[num];
					int[] color = new int[num];
					for (int num2 = 0; num2 < num; num2++)
					{
						IsMasterStory[num2] = num2 == 0;
						SimilarToStory[num2] = (IsMasterStory[num2] ? "" : StoryNames[0]);
						color[num2] = 1;
					}
					double elevation = structuralModel3D_0.Stories[0].Elevation;
					if (cSapModel2.Story.SetStories_2(elevation, num, ref StoryNames, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) != 0)
					{
						for (int num3 = 0; num3 < num; num3++)
						{
							SimilarToStory[num3] = (IsMasterStory[num3] ? "None" : StoryNames[0]);
						}
						cSapModel2.Story.SetStories_2(elevation, num, ref StoryNames, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
					}
				}
				string text = structuralModel3D_0.ConcreteMaterial ?? "B25";
				double num4 = rERmgxylyQL(text);
				cSapModel2.PropMaterial.SetMaterial(text, eMatType.Concrete);
				double temp = num4 * 1000000.0 / 2.4;
				cSapModel2.PropMaterial.SetMPIsotropic(text, num4 * 1000000.0, 0.2, 1E-05, temp);
				cSapModel2.PropMaterial.SetWeightAndMass(text, 1, 25.0);
				if (structuralModel3D_0.DefinedMaterials != null)
				{
					foreach (MaterialItemData definedMaterial in structuralModel3D_0.DefinedMaterials)
					{
						if (!string.IsNullOrEmpty(definedMaterial.Name))
						{
							try
							{
								eMatType matType = ((definedMaterial.Type == "Steel") ? eMatType.Steel : eMatType.Concrete);
								cSapModel2.PropMaterial.SetMaterial(definedMaterial.Name, matType);
								double num5 = ((definedMaterial.ElasticModulus <= 0.0) ? (num4 * 1000000.0) : (definedMaterial.ElasticModulus * 1000.0));
								double num6 = ((definedMaterial.PoissonRatio <= 0.0) ? 0.2 : definedMaterial.PoissonRatio);
								double temp2 = num5 / (2.0 * (1.0 + num6));
								cSapModel2.PropMaterial.SetMPIsotropic(definedMaterial.Name, num5, num6, 1E-05, temp2);
								double value = ((definedMaterial.UnitWeight <= 0.0) ? 25.0 : definedMaterial.UnitWeight);
								cSapModel2.PropMaterial.SetWeightAndMass(definedMaterial.Name, 1, value);
							}
							catch
							{
							}
						}
					}
				}
				HashSet<string> hashSet = new HashSet<string>();
				foreach (ColumnMember3D column in structuralModel3D_0.Columns)
				{
					string text2 = $"C{(int)column.B}x{(int)column.H}";
					if (hashSet.Add(text2))
					{
						cSapModel2.PropFrame.SetRectangle(text2, text, column.H / 1000.0, column.B / 1000.0);
					}
				}
				foreach (BeamMember3D beam in structuralModel3D_0.Beams)
				{
					string text3 = $"D{(int)beam.B}x{(int)beam.H}";
					if (hashSet.Add(text3))
					{
						cSapModel2.PropFrame.SetRectangle(text3, text, beam.H / 1000.0, beam.B / 1000.0);
					}
				}
				HashSet<string> hashSet2 = new HashSet<string>();
				foreach (SlabPanel3D slab in structuralModel3D_0.Slabs)
				{
					string text4 = $"S{(int)slab.Thickness}";
					if (hashSet2.Add(text4))
					{
						cSapModel2.PropArea.SetSlab(text4, eSlabType.Slab, eShellType.ShellThin, text, slab.Thickness / 1000.0);
					}
				}
				foreach (WallPanel3D wall in structuralModel3D_0.Walls)
				{
					string text5 = $"V{(int)wall.Thickness}";
					if (hashSet2.Add(text5))
					{
						cSapModel2.PropArea.SetWall(text5, eWallPropType.Specified, eShellType.ShellThin, text, wall.Thickness / 1000.0);
					}
				}
				if (structuralModel3D_0.DefinedSections != null)
				{
					foreach (SectionItemData definedSection in structuralModel3D_0.DefinedSections)
					{
						if (string.IsNullOrEmpty(definedSection.Name))
						{
							continue;
						}
						string matProp = ((!string.IsNullOrEmpty(definedSection.Material)) ? definedSection.Material : text);
						try
						{
							if (!(definedSection.Category == "Column") && !(definedSection.Category == "Beam"))
							{
								if (!(definedSection.Category == "Slab"))
								{
									if (definedSection.Category == "Wall")
									{
										cSapModel2.PropArea.SetWall(definedSection.Name, eWallPropType.Specified, eShellType.ShellThin, matProp, definedSection.B / 1000.0);
									}
								}
								else
								{
									cSapModel2.PropArea.SetSlab(definedSection.Name, eSlabType.Slab, eShellType.ShellThin, matProp, definedSection.H / 1000.0);
								}
							}
							else
							{
								cSapModel2.PropFrame.SetRectangle(definedSection.Name, matProp, definedSection.H / 1000.0, definedSection.B / 1000.0);
							}
						}
						catch
						{
						}
					}
				}
				foreach (ColumnMember3D column2 in structuralModel3D_0.Columns)
				{
					string propName = $"C{(int)column2.B}x{(int)column2.H}";
					string Name = "";
					cSapModel2.FrameObj.AddByCoord(column2.BottomPoint.X, column2.BottomPoint.Y, column2.BottomPoint.Z, column2.TopPoint.X, column2.TopPoint.Y, column2.TopPoint.Z, ref Name, propName, column2.Id);
				}
				foreach (BeamMember3D beam2 in structuralModel3D_0.Beams)
				{
					string propName2 = $"D{(int)beam2.B}x{(int)beam2.H}";
					string Name2 = "";
					cSapModel2.FrameObj.AddByCoord(beam2.StartPoint.X, beam2.StartPoint.Y, beam2.StartPoint.Z, beam2.EndPoint.X, beam2.EndPoint.Y, beam2.EndPoint.Z, ref Name2, propName2, beam2.Id);
				}
				foreach (WallPanel3D wall2 in structuralModel3D_0.Walls)
				{
					if (wall2.CornerPoints.Count >= 3)
					{
						string propName3 = $"V{(int)wall2.Thickness}";
						double[] X = wall2.CornerPoints.Select((Point3DData p) => p.X).ToArray();
						double[] Y = wall2.CornerPoints.Select((Point3DData p) => p.Y).ToArray();
						double[] Z = wall2.CornerPoints.Select((Point3DData p) => p.Z).ToArray();
						string Name3 = "";
						cSapModel2.AreaObj.AddByCoord(wall2.CornerPoints.Count, ref X, ref Y, ref Z, ref Name3, propName3, wall2.Id);
					}
				}
				foreach (SlabPanel3D slab2 in structuralModel3D_0.Slabs)
				{
					if (slab2.BoundaryPoints.Count >= 3)
					{
						string propName4 = $"S{(int)slab2.Thickness}";
						double[] X2 = slab2.BoundaryPoints.Select((Point3DData p) => p.X).ToArray();
						double[] Y2 = slab2.BoundaryPoints.Select((Point3DData p) => p.Y).ToArray();
						double[] Z2 = slab2.BoundaryPoints.Select((Point3DData p) => p.Z).ToArray();
						string Name4 = "";
						cSapModel2.AreaObj.AddByCoord(slab2.BoundaryPoints.Count, ref X2, ref Y2, ref Z2, ref Name4, propName4, slab2.Id);
						if (slab2.IsRigidDiaphragm)
						{
							cSapModel2.AreaObj.SetDiaphragm(Name4, slab2.StoryName + "_Diaphragm");
						}
					}
				}
				if (structuralModel3D_0.Openings != null && structuralModel3D_0.Openings.Count > 0)
				{
					foreach (OpeningPanel3D opening in structuralModel3D_0.Openings)
					{
						if (opening.BoundaryPoints != null && opening.BoundaryPoints.Count >= 3)
						{
							double[] X3 = opening.BoundaryPoints.Select((Point3DData p) => p.X).ToArray();
							double[] Y3 = opening.BoundaryPoints.Select((Point3DData p) => p.Y).ToArray();
							double[] Z3 = opening.BoundaryPoints.Select((Point3DData p) => p.Z).ToArray();
							string Name5 = "";
							try
							{
								cSapModel2.AreaObj.AddByCoord(opening.BoundaryPoints.Count, ref X3, ref Y3, ref Z3, ref Name5, "None", opening.Id);
								cSapModel2.AreaObj.SetOpening(Name5, IsOpening: true);
							}
							catch
							{
							}
						}
					}
				}
				foreach (FootingMember3D footing in structuralModel3D_0.Footings)
				{
					string Name6 = "";
					cSapModel2.PointObj.AddCartesian(footing.CenterPoint.X, footing.CenterPoint.Y, footing.CenterPoint.Z, ref Name6, "Global");
					if (footing.IsFixedSupport)
					{
						bool[] Value = new bool[6] { true, true, true, true, true, true };
						cSapModel2.PointObj.SetRestraint(Name6, ref Value);
					}
				}
				cSapModel2.LoadPatterns.Add("DEAD_SW", eLoadPatternType.Dead, 1.0);
				cSapModel2.LoadPatterns.Add("DEAD_SDL", eLoadPatternType.SuperDead);
				cSapModel2.LoadPatterns.Add("DEAD_WALL", eLoadPatternType.SuperDead);
				cSapModel2.LoadPatterns.Add("LIVE", eLoadPatternType.Live);
				cSapModel2.LoadPatterns.Add("W_X", eLoadPatternType.Wind);
				cSapModel2.LoadPatterns.Add("W_XX", eLoadPatternType.Wind);
				cSapModel2.LoadPatterns.Add("W_Y", eLoadPatternType.Wind);
				cSapModel2.LoadPatterns.Add("W_YY", eLoadPatternType.Wind);
				foreach (SlabPanel3D slab3 in structuralModel3D_0.Slabs)
				{
					cSapModel2.AreaObj.SetLoadUniform(slab3.Id, "DEAD_SDL", slab3.DeadLoadSdl, 10);
					cSapModel2.AreaObj.SetLoadUniform(slab3.Id, "LIVE", slab3.LiveLoad, 10);
				}
				foreach (BeamMember3D beam3 in structuralModel3D_0.Beams)
				{
					double num7 = ((beam3.CustomWallLoad <= 0.0) ? structuralModel3D_0.DefaultWallLoad : beam3.CustomWallLoad);
					if (num7 > 0.0)
					{
						cSapModel2.FrameObj.SetLoadDistributed(beam3.Id, "DEAD_WALL", 1, 10, 0.0, 1.0, num7, num7);
					}
				}
				cSapModel2.GroupDef.SetGroup("DAM_BIEN_WX_DON");
				cSapModel2.GroupDef.SetGroup("DAM_BIEN_WX_HUT");
				cSapModel2.GroupDef.SetGroup("DAM_BIEN_WY_DON");
				cSapModel2.GroupDef.SetGroup("DAM_BIEN_WY_HUT");
				double num8 = ((structuralModel3D_0.XGrids.Count <= 0) ? 0.0 : structuralModel3D_0.XGrids.Min((GridAxisData g) => g.Position));
				double num9 = ((structuralModel3D_0.XGrids.Count <= 0) ? 0.0 : structuralModel3D_0.XGrids.Max((GridAxisData g) => g.Position));
				double num10 = ((structuralModel3D_0.YGrids.Count <= 0) ? 0.0 : structuralModel3D_0.YGrids.Min((GridAxisData g) => g.Position));
				double num11 = ((structuralModel3D_0.YGrids.Count <= 0) ? 0.0 : structuralModel3D_0.YGrids.Max((GridAxisData g) => g.Position));
				foreach (BeamMember3D beam4 in structuralModel3D_0.Beams)
				{
					if (beam4.IsEdgeBeam)
					{
						if (Math.Abs(beam4.StartPoint.X - num8) < 0.05 && Math.Abs(beam4.EndPoint.X - num8) < 0.05)
						{
							cSapModel2.FrameObj.SetGroupAssign(beam4.Id, "DAM_BIEN_WX_DON");
						}
						if (Math.Abs(beam4.StartPoint.X - num9) < 0.05 && Math.Abs(beam4.EndPoint.X - num9) < 0.05)
						{
							cSapModel2.FrameObj.SetGroupAssign(beam4.Id, "DAM_BIEN_WX_HUT");
						}
						if (!(Math.Abs(beam4.StartPoint.Y - num10) >= 0.05) && Math.Abs(beam4.EndPoint.Y - num10) < 0.05)
						{
							cSapModel2.FrameObj.SetGroupAssign(beam4.Id, "DAM_BIEN_WY_DON");
						}
						if (Math.Abs(beam4.StartPoint.Y - num11) < 0.05 && Math.Abs(beam4.EndPoint.Y - num11) < 0.05)
						{
							cSapModel2.FrameObj.SetGroupAssign(beam4.Id, "DAM_BIEN_WY_HUT");
						}
					}
				}
				BYQmgMpJmvp(cSapModel2);
				cSapModel2.View.RefreshView(0, Zoom: false);
				return true;
			}
			catch (Exception ex)
			{
				string_0 = "Lỗi xuất ETABS: " + ex.Message;
				return false;
			}
		}
		string_0 = "Dữ liệu mô hình rỗng.";
		return false;
	}

	private static void BYQmgMpJmvp(cSapModel cSapModel_0)
	{
		YqOmg92M0aF(cSapModel_0, "COMB1", new Dictionary<string, double>
		{
			{ "DEAD_SW", 1.1 },
			{ "DEAD_SDL", 1.15 },
			{ "DEAD_WALL", 1.15 },
			{ "LIVE", 1.3 }
		});
		YqOmg92M0aF(cSapModel_0, "COMB2", new Dictionary<string, double>
		{
			{ "DEAD_SW", 1.1 },
			{ "DEAD_SDL", 1.15 },
			{ "DEAD_WALL", 1.15 },
			{ "W_X", 2.1 }
		});
		YqOmg92M0aF(cSapModel_0, "COMB3", new Dictionary<string, double>
		{
			{ "DEAD_SW", 1.1 },
			{ "DEAD_SDL", 1.15 },
			{ "DEAD_WALL", 1.15 },
			{ "W_XX", 2.1 }
		});
		YqOmg92M0aF(cSapModel_0, "COMB4", new Dictionary<string, double>
		{
			{ "DEAD_SW", 1.1 },
			{ "DEAD_SDL", 1.15 },
			{ "DEAD_WALL", 1.15 },
			{ "W_Y", 2.1 }
		});
		YqOmg92M0aF(cSapModel_0, "COMB5", new Dictionary<string, double>
		{
			{ "DEAD_SW", 1.1 },
			{ "DEAD_SDL", 1.15 },
			{ "DEAD_WALL", 1.15 },
			{ "W_YY", 2.1 }
		});
		YqOmg92M0aF(cSapModel_0, "COMB6", new Dictionary<string, double>
		{
			{ "DEAD_SW", 1.1 },
			{ "DEAD_SDL", 1.15 },
			{ "DEAD_WALL", 1.15 },
			{ "LIVE", 1.17 },
			{ "W_X", 1.89 }
		});
		YqOmg92M0aF(cSapModel_0, "COMB7", new Dictionary<string, double>
		{
			{ "DEAD_SW", 1.1 },
			{ "DEAD_SDL", 1.15 },
			{ "DEAD_WALL", 1.15 },
			{ "LIVE", 1.17 },
			{ "W_XX", 1.89 }
		});
		YqOmg92M0aF(cSapModel_0, "COMB8", new Dictionary<string, double>
		{
			{ "DEAD_SW", 1.1 },
			{ "DEAD_SDL", 1.15 },
			{ "DEAD_WALL", 1.15 },
			{ "LIVE", 1.17 },
			{ "W_Y", 1.89 }
		});
		YqOmg92M0aF(cSapModel_0, "COMB9", new Dictionary<string, double>
		{
			{ "DEAD_SW", 1.1 },
			{ "DEAD_SDL", 1.15 },
			{ "DEAD_WALL", 1.15 },
			{ "LIVE", 1.17 },
			{ "W_YY", 1.89 }
		});
		cSapModel_0.RespCombo.Add("COMB_ENVELOPE", 1);
		eCNameType CNameType = eCNameType.LoadCombo;
		for (int i = 1; i <= 9; i++)
		{
			cSapModel_0.RespCombo.SetCaseList("COMB_ENVELOPE", ref CNameType, "COMB" + i, 1.0);
		}
		YqOmg92M0aF(cSapModel_0, "COMB_SLS_ALL", new Dictionary<string, double>
		{
			{ "DEAD_SW", 1.0 },
			{ "DEAD_SDL", 1.0 },
			{ "DEAD_WALL", 1.0 },
			{ "LIVE", 1.0 }
		});
		YqOmg92M0aF(cSapModel_0, "COMB_SLS_LONG", new Dictionary<string, double>
		{
			{ "DEAD_SW", 1.0 },
			{ "DEAD_SDL", 1.0 },
			{ "DEAD_WALL", 1.0 },
			{ "LIVE", 0.35 }
		});
	}

	private static void YqOmg92M0aF(cSapModel cSapModel_0, string string_0, Dictionary<string, double> dictionary_0)
	{
		cSapModel_0.RespCombo.Add(string_0, 0);
		eCNameType CNameType = eCNameType.LoadCase;
		foreach (KeyValuePair<string, double> item in dictionary_0)
		{
			cSapModel_0.RespCombo.SetCaseList(string_0, ref CNameType, item.Key, item.Value);
		}
	}

	private static double rERmgxylyQL(string string_0)
	{
		string text = string_0?.ToUpper();
		if (text != null)
		{
			int length = text.Length;
			if (length != 3)
			{
				if (length == 5 && text == "B22.5")
				{
					return 28.5;
				}
			}
			else
			{
				switch (text[1])
				{
				case '6':
					if (text == "B60")
					{
						return 39.5;
					}
					break;
				case '4':
					if (!(text == "B40"))
					{
						if (text == "B45")
						{
							return 37.5;
						}
						break;
					}
					return 36.0;
				case '2':
					if (!(text == "B20"))
					{
						if (text == "B25")
						{
							return 30.0;
						}
						break;
					}
					return 27.5;
				case '5':
					if (text == "B50")
					{
						return 38.0;
					}
					break;
				case '3':
					if (!(text == "B30"))
					{
						if (text == "B35")
						{
							return 34.5;
						}
						break;
					}
					return 32.5;
				case '1':
					if (text == "B15")
					{
						return 23.0;
					}
					break;
				}
			}
		}
		return 30.0;
	}

	internal static bool cqx2V76wOIqGpoQH6S2e()
	{
		return P833uy6w7PgEptG7FWlK == null;
	}
}
