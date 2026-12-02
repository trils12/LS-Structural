using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class FemSessionSerializer
{
	internal static object WbAu6T6dw6u58tMClD7B;

	private static JsonSerializerSettings aNZNaz5MbuR()
	{
		return new JsonSerializerSettings
		{
			Formatting = Formatting.Indented,
			ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
			NullValueHandling = NullValueHandling.Ignore
		};
	}

	public static HtFemSessionData Uu3NKVHFaQX(HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		if (hTAnalysisViewModel_0 != null)
		{
			HtFemSessionData htFemSessionData = new HtFemSessionData();
			htFemSessionData.Header.ProjectTitle = hTAnalysisViewModel_0.ProjectTitle ?? "HT-Structural Project";
			htFemSessionData.Header.ActiveModuleIndex = hTAnalysisViewModel_0.ActiveModule;
			htFemSessionData.Header.CurrentStoryIndex = hTAnalysisViewModel_0.ActiveStory;
			htFemSessionData.Header.CurrentComboName = hTAnalysisViewModel_0.ActiveCase ?? "UCOMBU1";
			htFemSessionData.Header.ActiveCase = hTAnalysisViewModel_0.ActiveCase ?? "";
			htFemSessionData.Header.HasValidResults = hTAnalysisViewModel_0.HasValidResults;
			htFemSessionData.Header.SavedTimestamp = DateTime.Now;
			HtFemEngine engine = hTAnalysisViewModel_0.Engine;
			htFemSessionData.Geometry.MeshSize = engine.MeshSize;
			htFemSessionData.Geometry.SlabDistributionMode = (int)engine.SlabDistributionMode;
			htFemSessionData.Geometry.Levels = engine.Levels.Select((HtLevel l) => new HtLevel
			{
				Id = l.Id,
				Name = l.Name,
				Elevation = l.Elevation,
				StoryIndex = l.StoryIndex
			}).ToList();
			htFemSessionData.Geometry.Grids = engine.Grids.Select((HtGridLine g) => new HtGridLine
			{
				Id = g.Id,
				Name = g.Name,
				X1 = g.X1,
				Y1 = g.Y1,
				X2 = g.X2,
				Y2 = g.Y2,
				Direction = g.Direction
			}).ToList();
			htFemSessionData.Geometry.CatalogSections = hTAnalysisViewModel_0.CatalogSections.Select((HtSectionCatalogItem c) => new HtSectionCatalogItem
			{
				SectionName = c.SectionName,
				Type = c.Type,
				ShapeType = c.ShapeType,
				MaterialKind = c.MaterialKind,
				MaterialName = c.MaterialName,
				ConcreteMaterial = c.ConcreteMaterial,
				WidthB = c.WidthB,
				DepthH = c.DepthH,
				FlangeTf = c.FlangeTf,
				WebTw = c.WebTw,
				DiameterD = c.DiameterD,
				WallThicknessT = c.WallThicknessT,
				SeparationS = c.SeparationS
			}).ToList();
			htFemSessionData.Geometry.Nodes = engine.Nodes.Select((HtNode n) => new HtNode
			{
				Id = n.Id,
				Story = n.Story,
				X = n.X,
				Y = n.Y,
				Z = n.Z,
				GridI = n.GridI,
				GridJ = n.GridJ,
				IsStairNode = n.IsStairNode,
				Ux = n.Ux,
				Uy = n.Uy,
				Uz = n.Uz
			}).ToList();
			Dictionary<int, HtNode> w8eGrqfBEsg = new Dictionary<int, HtNode>();
			foreach (HtNode node in htFemSessionData.Geometry.Nodes)
			{
				w8eGrqfBEsg[node.Id] = node;
			}
			htFemSessionData.Geometry.Columns = engine.Columns.Select((HtColumn c) => new HtColumn
			{
				Id = c.Id,
				RevitId = c.RevitId,
				PhysicalId = c.PhysicalId,
				PhysicalUniqueId = c.PhysicalUniqueId,
				PhysicalMark = c.PhysicalMark,
				Name = c.Name,
				Story = c.Story,
				GridI = c.GridI,
				GridJ = c.GridJ,
				NBot = ((c.NBot != null && w8eGrqfBEsg.ContainsKey(c.NBot.Id)) ? w8eGrqfBEsg[c.NBot.Id] : null),
				NTop = ((c.NTop != null && w8eGrqfBEsg.ContainsKey(c.NTop.Id)) ? w8eGrqfBEsg[c.NTop.Id] : null),
				RotationDeg = c.RotationDeg,
				Width = c.Width,
				Height = c.Height,
				L = c.L,
				E = c.E,
				SectionName = c.SectionName,
				RebarNx = c.RebarNx,
				RebarNy = c.RebarNy,
				RebarDiameter = c.RebarDiameter,
				SafetyFactor = c.SafetyFactor,
				AsRequiredCm2 = c.AsRequiredCm2,
				IsDesigned = c.IsDesigned,
				N = c.N,
				M3_top = c.M3_top,
				M3_bot = c.M3_bot,
				M2_top = c.M2_top,
				M2_bot = c.M2_bot,
				V = c.V,
				TopBeamH = c.TopBeamH
			}).ToList();
			htFemSessionData.Geometry.Beams = engine.Beams.Select((HtBeam b) =>
			{
				HtBeam htBeam = new HtBeam
				{
					Id = b.Id,
					RevitId = b.RevitId,
					PhysicalId = b.PhysicalId,
					PhysicalUniqueId = b.PhysicalUniqueId,
					PhysicalMark = b.PhysicalMark,
					Name = b.Name,
					Story = b.Story,
					N1 = ((b.N1 != null && w8eGrqfBEsg.ContainsKey(b.N1.Id)) ? w8eGrqfBEsg[b.N1.Id] : null),
					N2 = ((b.N2 != null && w8eGrqfBEsg.ContainsKey(b.N2.Id)) ? w8eGrqfBEsg[b.N2.Id] : null),
					Dir = b.Dir,
					AxisName = b.AxisName,
					SpanIdx = b.SpanIdx,
					AxisIdx = b.AxisIdx,
					L = b.L,
					Width = b.Width,
					Height = b.Height,
					E = b.E,
					SectionName = b.SectionName,
					IsStairBeam = b.IsStairBeam,
					IsNullSection = b.IsNullSection,
					QSelfWeight = b.QSelfWeight,
					QWall = b.QWall,
					QSlab = b.QSlab,
					QTotal = b.QTotal,
					RebarTopLeft = b.RebarTopLeft,
					RebarTopMid = b.RebarTopMid,
					RebarTopRight = b.RebarTopRight,
					RebarBottomLeft = b.RebarBottomLeft,
					RebarBottomMid = b.RebarBottomMid,
					RebarBottomRight = b.RebarBottomRight,
					RebarStirrup = b.RebarStirrup,
					RebarStirrupLeft = b.RebarStirrupLeft,
					RebarStirrupMid = b.RebarStirrupMid,
					RebarStirrupRight = b.RebarStirrupRight,
					AsReqLeft = b.AsReqLeft,
					AsReqMid = b.AsReqMid,
					AsReqRight = b.AsReqRight,
					Mleft = b.Mleft,
					Mmid = b.Mmid,
					Mright = b.Mright,
					MleftCenter = b.MleftCenter,
					MrightCenter = b.MrightCenter,
					Vleft = b.Vleft,
					Vright = b.Vright,
					N = b.N,
					Mmax = b.Mmax,
					Vmax = b.Vmax,
					ClipStart = b.ClipStart,
					ClipEnd = b.ClipEnd,
					Stations = ((b.Stations != null) ? b.Stations.Select((HtStationForce s) => new HtStationForce
					{
						X = s.X,
						M = s.M,
						V = s.V,
						N = s.N,
						M2 = s.M2,
						V3 = s.V3,
						T = s.T,
						IsMeshNode = s.IsMeshNode
					}).ToList() : new List<HtStationForce>())
				};
				foreach (KeyValuePair<string, double> caseLineLoad in b.CaseLineLoads)
				{
					htBeam.CaseLineLoads[caseLineLoad.Key] = caseLineLoad.Value;
				}
				if (b.CaseSlabLoads != null)
				{
					foreach (KeyValuePair<string, double> caseSlabLoad in b.CaseSlabLoads)
					{
						htBeam.CaseSlabLoads[caseSlabLoad.Key] = caseSlabLoad.Value;
					}
				}
				if (b.PointLoads != null)
				{
					foreach (HtPointLoad pointLoad in b.PointLoads)
					{
						htBeam.PointLoads.Add(new HtPointLoad
						{
							DistanceFromN1 = pointLoad.DistanceFromN1,
							P = pointLoad.P,
							Node = ((pointLoad.Node == null || !w8eGrqfBEsg.ContainsKey(pointLoad.Node.Id)) ? null : w8eGrqfBEsg[pointLoad.Node.Id])
						});
					}
				}
				foreach (HtBeamPartialLoad partialLoad in b.PartialLoads)
				{
					htBeam.PartialLoads.Add(new HtBeamPartialLoad
					{
						LoadCase = partialLoad.LoadCase,
						Q = partialLoad.Q,
						StartOffset = partialLoad.StartOffset,
						Length = partialLoad.Length,
						Description = partialLoad.Description
					});
				}
				return htBeam;
			}).ToList();
			htFemSessionData.Geometry.Slabs = engine.Slabs.Select((HtSlab s) =>
			{
				HtSlab htSlab = new HtSlab
				{
					Id = s.Id,
					RevitId = s.RevitId,
					Name = s.Name,
					Story = s.Story,
					Bay = s.Bay,
					X1 = s.X1,
					X2 = s.X2,
					Y1 = s.Y1,
					Y2 = s.Y2,
					HasOpening = s.HasOpening,
					Thickness = s.Thickness,
					E = s.E,
					Boundary = s.Boundary.Select((HtVec v) => new HtVec(v.X, v.Y, v.Z)).ToList(),
					Holes = s.Holes.Select((List<HtVec> h) => h.Select((HtVec v) => new HtVec(v.X, v.Y, v.Z)).ToList()).ToList(),
					QDead = s.QDead,
					QLive = s.QLive
				};
				foreach (KeyValuePair<string, double> caseLoad in s.CaseLoads)
				{
					htSlab.CaseLoads[caseLoad.Key] = caseLoad.Value;
				}
				return htSlab;
			}).ToList();
			htFemSessionData.Geometry.RevitLoadCases = engine.RevitLoadCases.Select((HtRevitLoadCase lc) => new HtRevitLoadCase
			{
				Id = lc.Id,
				Name = lc.Name,
				Nature = lc.Nature,
				SelfWeightMultiplier = lc.SelfWeightMultiplier,
				IsSelfWeight = lc.IsSelfWeight,
				LineLoadsCount = lc.LineLoadsCount,
				AreaLoadsCount = lc.AreaLoadsCount
			}).ToList();
			htFemSessionData.Geometry.RevitCombinations = engine.RevitCombinations.Select((HtRevitLoadCombination cb) =>
			{
				HtRevitLoadCombination htRevitLoadCombination = new HtRevitLoadCombination
				{
					Id = cb.Id,
					Name = cb.Name,
					Type = cb.Type,
					State = cb.State,
					IsRun = cb.IsRun,
					FormulaDisplay = cb.FormulaDisplay
				};
				foreach (KeyValuePair<string, double> component in cb.Components)
				{
					htRevitLoadCombination.Components[component.Key] = component.Value;
				}
				return htRevitLoadCombination;
			}).ToList();
			if (engine.StoryMasses != null && engine.StoryMasses.Count > 0)
			{
				htFemSessionData.Geometry.StoryMasses = engine.StoryMasses.Select((HtStoryMass sm) => new HtStoryMass
				{
					StoryIndex = sm.StoryIndex,
					StoryName = sm.StoryName,
					Elevation = sm.Elevation,
					StoryHeight = sm.StoryHeight,
					MassDead = sm.MassDead,
					MassLive = sm.MassLive,
					TotalMass = sm.TotalMass,
					Xcm = sm.Xcm,
					Ycm = sm.Ycm,
					Bx = sm.Bx,
					By = sm.By,
					Kx = sm.Kx,
					Ky = sm.Ky,
					Fx = sm.Fx,
					Fy = sm.Fy,
					Kze = sm.Kze
				}).ToList();
			}
			if (engine.PhysicalBeams != null && engine.PhysicalBeams.Count > 0)
			{
				htFemSessionData.Geometry.PhysicalBeams = engine.PhysicalBeams.Select((HtPhysicalBeamDto pb) => new HtPhysicalBeamDto
				{
					Id = pb.Id,
					Mark = pb.Mark,
					SectionName = pb.SectionName,
					X1 = pb.X1,
					Y1 = pb.Y1,
					X2 = pb.X2,
					Y2 = pb.Y2,
					LocX1 = pb.LocX1,
					LocY1 = pb.LocY1,
					LocX2 = pb.LocX2,
					LocY2 = pb.LocY2,
					YOffset = pb.YOffset,
					Width = pb.Width,
					Height = pb.Height,
					Story = pb.Story,
					LevelName = pb.LevelName
				}).ToList();
			}
			if (engine.PhysicalColumns != null && engine.PhysicalColumns.Count > 0)
			{
				htFemSessionData.Geometry.PhysicalColumns = engine.PhysicalColumns.Select((HtPhysicalColumnDto pc) => new HtPhysicalColumnDto
				{
					Id = pc.Id,
					Mark = pc.Mark,
					SectionName = pc.SectionName,
					X = pc.X,
					Y = pc.Y,
					Width = pc.Width,
					Height = pc.Height,
					RotationDeg = pc.RotationDeg,
					Story = pc.Story,
					TopStory = pc.TopStory,
					LevelName = pc.LevelName
				}).ToList();
			}
			FoundationWorkspace foundationEngine = hTAnalysisViewModel_0.FoundationEngine;
			if (foundationEngine != null)
			{
				htFemSessionData.Foundation.DefaultStripBeamWidth = foundationEngine.DefaultStripBeamWidth;
				htFemSessionData.Foundation.DefaultStripBeamHeight = foundationEngine.DefaultStripBeamHeight;
				htFemSessionData.Foundation.DefaultStripFlangeWidth = foundationEngine.DefaultStripFlangeWidth;
				htFemSessionData.Foundation.DefaultStripFlangeThickness = foundationEngine.DefaultStripFlangeThickness;
				htFemSessionData.Foundation.DefaultStripRtc = foundationEngine.DefaultStripRtc;
				htFemSessionData.Foundation.DefaultSoilCz = foundationEngine.DefaultSoilCz;
				htFemSessionData.Foundation.StripDirectionMode = foundationEngine.StripDirectionMode;
				htFemSessionData.Foundation.StripOuterWingMode = foundationEngine.StripOuterWingMode;
				htFemSessionData.Foundation.ShowStripMiters = foundationEngine.ShowStripMiters;
				htFemSessionData.Foundation.ShowStripHatch = foundationEngine.ShowStripHatch;
				htFemSessionData.Foundation.ShowStripFlanges = foundationEngine.ShowStripFlanges;
				htFemSessionData.Foundation.ShowStripBeamWebs = foundationEngine.ShowStripBeamWebs;
				htFemSessionData.Foundation.DefaultCapHeight = foundationEngine.DefaultCapHeight;
				htFemSessionData.Foundation.DefaultPileKz = foundationEngine.DefaultPileKz;
				htFemSessionData.Foundation.DefaultRallow = foundationEngine.DefaultRallow;
				htFemSessionData.Foundation.DefaultPileDiameter = foundationEngine.DefaultPileDiameter;
				htFemSessionData.Foundation.DefaultPileShape = foundationEngine.DefaultPileShape;
				htFemSessionData.Foundation.DefaultEdgeDistanceC0 = foundationEngine.DefaultEdgeDistanceC0;
				htFemSessionData.Foundation.DefaultPileSpacing = foundationEngine.DefaultPileSpacing;
				htFemSessionData.Foundation.DefaultBeamWidth = foundationEngine.DefaultBeamWidth;
				htFemSessionData.Foundation.DefaultBeamHeight = foundationEngine.DefaultBeamHeight;
				htFemSessionData.Foundation.StripFootings = foundationEngine.StripFootings.Select((HtStripFootingModel s) => new HtStripFootingModel
				{
					Id = s.Id,
					Name = s.Name,
					AxisName = s.AxisName,
					StartColumnId = s.StartColumnId,
					EndColumnId = s.EndColumnId,
					X1 = s.X1,
					Y1 = s.Y1,
					X2 = s.X2,
					Y2 = s.Y2,
					BeamWidth = s.BeamWidth,
					BeamHeight = s.BeamHeight,
					FlangeWidth = s.FlangeWidth,
					FlangeThickness = s.FlangeThickness,
					IsCentric = s.IsCentric,
					BoundarySide = s.BoundarySide,
					SoilModulusCz = s.SoilModulusCz,
					SoilCapacityRtc = s.SoilCapacityRtc,
					ConcreteGrade = s.ConcreteGrade,
					PMax = s.PMax,
					PMin = s.PMin,
					PAvg = s.PAvg,
					MLeft = s.MLeft,
					MMid = s.MMid,
					MRight = s.MRight,
					VMax = s.VMax,
					GoverningCombo = s.GoverningCombo
				}).ToList();
				htFemSessionData.Foundation.SoilBays = foundationEngine.SoilBays.Select((HtSoilBay b) => new HtSoilBay
				{
					Id = b.Id,
					Label = b.Label,
					X1 = b.X1,
					Y1 = b.Y1,
					X2 = b.X2,
					Y2 = b.Y2,
					HoleX1 = b.HoleX1,
					HoleY1 = b.HoleY1,
					HoleX2 = b.HoleX2,
					HoleY2 = b.HoleY2
				}).ToList();
				htFemSessionData.Foundation.OuterPolygon = foundationEngine.OuterPolygon.Select((HtOuterVertex v) => new HtOuterVertex
				{
					X = v.X,
					Y = v.Y,
					Type = v.Type
				}).ToList();
				htFemSessionData.Foundation.TieBeams = foundationEngine.TieBeams.Select((HtTieBeamModel t) => new HtTieBeamModel
				{
					Id = t.Id,
					Name = t.Name,
					StartCapId = t.StartCapId,
					EndCapId = t.EndCapId,
					X1 = t.X1,
					Y1 = t.Y1,
					X2 = t.X2,
					Y2 = t.Y2,
					Width = t.Width,
					Height = t.Height,
					ClearX1 = t.ClearX1,
					ClearY1 = t.ClearY1,
					ClearX2 = t.ClearX2,
					ClearY2 = t.ClearY2,
					HasClearSpan = t.HasClearSpan
				}).ToList();
				htFemSessionData.Foundation.PileCaps = foundationEngine.PileCaps.Select((HtPileCapModel c) =>
				{
					HtPileCapModel htPileCapModel = new HtPileCapModel
					{
						Id = c.Id,
						ColumnId = c.ColumnId,
						ColumnName = c.ColumnName,
						Cx = c.Cx,
						Cy = c.Cy,
						Width = c.Width,
						Length = c.Length,
						Thickness = c.Thickness,
						AngleDeg = c.AngleDeg,
						ConcreteGrade = c.ConcreteGrade,
						ColumnCenterX = c.ColumnCenterX,
						ColumnCenterY = c.ColumnCenterY,
						ColumnWidth = c.ColumnWidth,
						ColumnHeight = c.ColumnHeight,
						PresetType = c.PresetType,
						EccentricityType = c.EccentricityType,
						EdgeDistanceC0 = c.EdgeDistanceC0,
						PileShape = c.PileShape,
						PileDiameter = c.PileDiameter,
						PileSpacing = c.PileSpacing,
						CapShapeType = c.CapShapeType,
						IsFlippedX = c.IsFlippedX,
						IsFlippedY = c.IsFlippedY
					};
					foreach (HtPileModel pile in c.Piles)
					{
						htPileCapModel.Piles.Add(new HtPileModel
						{
							Id = pile.Id,
							PileCapId = pile.PileCapId,
							X = pile.X,
							Y = pile.Y,
							Diameter = pile.Diameter,
							Rallow = pile.Rallow,
							Kz = pile.Kz,
							ActualForce = pile.ActualForce,
							SettlementMm = pile.SettlementMm,
							GoverningCombo = pile.GoverningCombo
						});
					}
					return htPileCapModel;
				}).ToList();
				htFemSessionData.Foundation.AllPiles = foundationEngine.AllPiles.Select((HtPileModel p) => new HtPileModel
				{
					Id = p.Id,
					PileCapId = p.PileCapId,
					X = p.X,
					Y = p.Y,
					Diameter = p.Diameter,
					Rallow = p.Rallow,
					Kz = p.Kz,
					ActualForce = p.ActualForce,
					SettlementMm = p.SettlementMm,
					GoverningCombo = p.GoverningCombo
				}).ToList();
				htFemSessionData.Foundation.AllBaseReactions = foundationEngine.AllBaseReactions.Select((HtColumnBaseReaction r) => new HtColumnBaseReaction
				{
					ColumnId = r.ColumnId,
					ColumnName = r.ColumnName,
					X = r.X,
					Y = r.Y,
					ComboName = r.ComboName,
					N = r.N,
					Mx = r.Mx,
					My = r.My,
					Vx = r.Vx,
					Vy = r.Vy
				}).ToList();
				htFemSessionData.Foundation.FoundationCombos = foundationEngine.FoundationCombos.Select((HtFoundationComboItem fc) => new HtFoundationComboItem
				{
					Name = fc.Name,
					IsSelected = fc.IsSelected,
					Type = fc.Type,
					FormulaDisplay = fc.FormulaDisplay
				}).ToList();
				htFemSessionData.Foundation.IsSolved = foundationEngine.IsSolved;
			}
			htFemSessionData.Display.ShowColumns = hTAnalysisViewModel_0.IsShowColumns;
			htFemSessionData.Display.ShowBeams = hTAnalysisViewModel_0.IsShowBeams;
			htFemSessionData.Display.ShowSlabs = hTAnalysisViewModel_0.IsShowSlabs;
			htFemSessionData.Display.ShowGrids = hTAnalysisViewModel_0.IsShowGrids;
			htFemSessionData.Display.ShowValues = hTAnalysisViewModel_0.IsShowValues;
			htFemSessionData.Display.ShowForces = hTAnalysisViewModel_0.IsShowForces;
			htFemSessionData.Display.DisplayMode = hTAnalysisViewModel_0.DisplayMode ?? "M3";
			htFemSessionData.Display.ActiveViewTab = hTAnalysisViewModel_0.ActiveViewTab ?? "3d";
			return htFemSessionData;
		}
		throw new ArgumentNullException("vm");
	}

	public static void F3XNKn9rNMN(HTAnalysisViewModel hTAnalysisViewModel_0, HtFemSessionData htFemSessionData_0)
	{
		if (hTAnalysisViewModel_0 == null || htFemSessionData_0 == null)
		{
			return;
		}
		HtFemEngine engine = hTAnalysisViewModel_0.Engine;
		engine.MeshSize = ((htFemSessionData_0.Geometry.MeshSize <= 0.0) ? 0.5 : htFemSessionData_0.Geometry.MeshSize);
		engine.SlabDistributionMode = (HtSlabDistributionMode)htFemSessionData_0.Geometry.SlabDistributionMode;
		engine.Levels.Clear();
		engine.Levels.AddRange(htFemSessionData_0.Geometry.Levels);
		engine.Grids.Clear();
		engine.Grids.AddRange(htFemSessionData_0.Geometry.Grids);
		engine.Nodes.Clear();
		engine.Nodes.AddRange(htFemSessionData_0.Geometry.Nodes);
		Dictionary<int, HtNode> dictionary = new Dictionary<int, HtNode>();
		foreach (HtNode node in engine.Nodes)
		{
			dictionary[node.Id] = node;
		}
		engine.Columns.Clear();
		foreach (HtColumn column in htFemSessionData_0.Geometry.Columns)
		{
			if (column.NBot != null && dictionary.TryGetValue(column.NBot.Id, out var value))
			{
				column.NBot = value;
			}
			if (column.NTop != null && dictionary.TryGetValue(column.NTop.Id, out var value2))
			{
				column.NTop = value2;
			}
			engine.Columns.Add(column);
		}
		engine.Beams.Clear();
		foreach (HtBeam beam in htFemSessionData_0.Geometry.Beams)
		{
			if (beam.N1 != null && dictionary.TryGetValue(beam.N1.Id, out var value3))
			{
				beam.N1 = value3;
			}
			if (beam.N2 != null && dictionary.TryGetValue(beam.N2.Id, out var value4))
			{
				beam.N2 = value4;
			}
			if (beam.PointLoads != null)
			{
				foreach (HtPointLoad pointLoad in beam.PointLoads)
				{
					if (pointLoad.Node != null && dictionary.TryGetValue(pointLoad.Node.Id, out var value5))
					{
						pointLoad.Node = value5;
					}
				}
			}
			engine.Beams.Add(beam);
		}
		engine.Slabs.Clear();
		engine.Slabs.AddRange(htFemSessionData_0.Geometry.Slabs);
		engine.RevitLoadCases.Clear();
		engine.RevitLoadCases.AddRange(htFemSessionData_0.Geometry.RevitLoadCases);
		engine.RevitCombinations.Clear();
		engine.RevitCombinations.AddRange(htFemSessionData_0.Geometry.RevitCombinations);
		engine.PhysicalBeams.Clear();
		if (htFemSessionData_0.Geometry.PhysicalBeams != null)
		{
			engine.PhysicalBeams.AddRange(htFemSessionData_0.Geometry.PhysicalBeams);
		}
		engine.PhysicalColumns.Clear();
		if (htFemSessionData_0.Geometry.PhysicalColumns != null)
		{
			engine.PhysicalColumns.AddRange(htFemSessionData_0.Geometry.PhysicalColumns);
		}
		engine.StoryMasses.Clear();
		if (htFemSessionData_0.Geometry.StoryMasses != null)
		{
			engine.StoryMasses.AddRange(htFemSessionData_0.Geometry.StoryMasses);
		}
		hTAnalysisViewModel_0.CatalogSections.Clear();
		foreach (HtSectionCatalogItem catalogSection in htFemSessionData_0.Geometry.CatalogSections)
		{
			hTAnalysisViewModel_0.CatalogSections.Add(catalogSection);
		}
		FemMaterialLibrary.fhENIIO52Fk(hTAnalysisViewModel_0.Engine, hTAnalysisViewModel_0.CatalogSections.ToList());
		FoundationWorkspace foundationEngine = hTAnalysisViewModel_0.FoundationEngine;
		if (foundationEngine != null && htFemSessionData_0.Foundation != null)
		{
			foundationEngine.DefaultStripBeamWidth = htFemSessionData_0.Foundation.DefaultStripBeamWidth;
			foundationEngine.DefaultStripBeamHeight = htFemSessionData_0.Foundation.DefaultStripBeamHeight;
			foundationEngine.DefaultStripFlangeWidth = htFemSessionData_0.Foundation.DefaultStripFlangeWidth;
			foundationEngine.DefaultStripFlangeThickness = htFemSessionData_0.Foundation.DefaultStripFlangeThickness;
			foundationEngine.DefaultStripRtc = htFemSessionData_0.Foundation.DefaultStripRtc;
			foundationEngine.DefaultSoilCz = htFemSessionData_0.Foundation.DefaultSoilCz;
			foundationEngine.StripDirectionMode = htFemSessionData_0.Foundation.StripDirectionMode ?? "both";
			foundationEngine.StripOuterWingMode = htFemSessionData_0.Foundation.StripOuterWingMode;
			foundationEngine.ShowStripMiters = htFemSessionData_0.Foundation.ShowStripMiters;
			foundationEngine.ShowStripHatch = htFemSessionData_0.Foundation.ShowStripHatch;
			foundationEngine.ShowStripFlanges = htFemSessionData_0.Foundation.ShowStripFlanges;
			foundationEngine.ShowStripBeamWebs = htFemSessionData_0.Foundation.ShowStripBeamWebs;
			foundationEngine.DefaultCapHeight = htFemSessionData_0.Foundation.DefaultCapHeight;
			foundationEngine.DefaultPileKz = htFemSessionData_0.Foundation.DefaultPileKz;
			foundationEngine.DefaultRallow = htFemSessionData_0.Foundation.DefaultRallow;
			foundationEngine.DefaultPileDiameter = htFemSessionData_0.Foundation.DefaultPileDiameter;
			foundationEngine.DefaultPileShape = htFemSessionData_0.Foundation.DefaultPileShape ?? "Round";
			foundationEngine.DefaultEdgeDistanceC0 = htFemSessionData_0.Foundation.DefaultEdgeDistanceC0;
			foundationEngine.DefaultPileSpacing = htFemSessionData_0.Foundation.DefaultPileSpacing;
			foundationEngine.DefaultBeamWidth = htFemSessionData_0.Foundation.DefaultBeamWidth;
			foundationEngine.DefaultBeamHeight = htFemSessionData_0.Foundation.DefaultBeamHeight;
			foundationEngine.StripFootings.Clear();
			foreach (HtStripFootingModel stripFooting in htFemSessionData_0.Foundation.StripFootings)
			{
				foundationEngine.StripFootings.Add(stripFooting);
			}
			foundationEngine.SoilBays.Clear();
			foreach (HtSoilBay soilBay in htFemSessionData_0.Foundation.SoilBays)
			{
				foundationEngine.SoilBays.Add(soilBay);
			}
			foundationEngine.OuterPolygon.Clear();
			foreach (HtOuterVertex item in htFemSessionData_0.Foundation.OuterPolygon)
			{
				foundationEngine.OuterPolygon.Add(item);
			}
			foundationEngine.TieBeams.Clear();
			foreach (HtTieBeamModel tieBeam in htFemSessionData_0.Foundation.TieBeams)
			{
				foundationEngine.TieBeams.Add(tieBeam);
			}
			foundationEngine.PileCaps.Clear();
			foreach (HtPileCapModel pileCap in htFemSessionData_0.Foundation.PileCaps)
			{
				foundationEngine.PileCaps.Add(pileCap);
			}
			foundationEngine.AllPiles.Clear();
			foreach (HtPileModel allPile in htFemSessionData_0.Foundation.AllPiles)
			{
				foundationEngine.AllPiles.Add(allPile);
			}
			foundationEngine.AllBaseReactions.Clear();
			foreach (HtColumnBaseReaction allBaseReaction in htFemSessionData_0.Foundation.AllBaseReactions)
			{
				foundationEngine.AllBaseReactions.Add(allBaseReaction);
			}
			foundationEngine.FoundationCombos.Clear();
			foreach (HtFoundationComboItem foundationCombo in htFemSessionData_0.Foundation.FoundationCombos)
			{
				foundationEngine.FoundationCombos.Add(foundationCombo);
			}
			foundationEngine.IsSolved = htFemSessionData_0.Foundation.IsSolved;
			foreach (HtStripFootingModel stripFooting2 in foundationEngine.StripFootings)
			{
				if (stripFooting2.SlabBoundary == null || stripFooting2.SlabBoundary.Count == 0)
				{
					stripFooting2.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(stripFooting2, foundationEngine);
				}
			}
			foundationEngine.znoNvDXXobd();
		}
		if (htFemSessionData_0.Display != null)
		{
			hTAnalysisViewModel_0.IsShowColumns = htFemSessionData_0.Display.ShowColumns;
			hTAnalysisViewModel_0.IsShowBeams = htFemSessionData_0.Display.ShowBeams;
			hTAnalysisViewModel_0.IsShowSlabs = htFemSessionData_0.Display.ShowSlabs;
			hTAnalysisViewModel_0.IsShowGrids = htFemSessionData_0.Display.ShowGrids;
			hTAnalysisViewModel_0.IsShowValues = htFemSessionData_0.Display.ShowValues;
			hTAnalysisViewModel_0.IsShowForces = htFemSessionData_0.Display.ShowForces;
			hTAnalysisViewModel_0.DisplayMode = htFemSessionData_0.Display.DisplayMode ?? "M3";
			hTAnalysisViewModel_0.ActiveViewTab = htFemSessionData_0.Display.ActiveViewTab ?? "3d";
		}
		if (htFemSessionData_0.Header != null)
		{
			if (htFemSessionData_0.Header.ActiveModuleIndex >= 1 && htFemSessionData_0.Header.ActiveModuleIndex <= 9)
			{
				hTAnalysisViewModel_0.ActiveModule = htFemSessionData_0.Header.ActiveModuleIndex;
			}
			if (!string.IsNullOrEmpty(htFemSessionData_0.Header.ActiveCase))
			{
				hTAnalysisViewModel_0.ActiveCase = htFemSessionData_0.Header.ActiveCase;
			}
		}
		try
		{
			engine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(engine);
		}
		catch
		{
		}
		hTAnalysisViewModel_0.LuQNp6Z308o();
		hTAnalysisViewModel_0.M10NYnhWY27();
		if (htFemSessionData_0.Header != null && htFemSessionData_0.Header.HasValidResults)
		{
			hTAnalysisViewModel_0.HasValidResults = true;
			try
			{
				string string_ = ((!string.IsNullOrEmpty(hTAnalysisViewModel_0.ActiveCase)) ? hTAnalysisViewModel_0.ActiveCase : "UCOMBO1");
				HtFemAnalysisRunner.tpmN8YRlftp(engine, string_);
			}
			catch
			{
			}
			hTAnalysisViewModel_0.LN4NdSqkkwx();
			hTAnalysisViewModel_0.xuwNYUXLXOl();
		}
	}

	public static string awnNKstcxxa(object object_1)
	{
		if (object_1 != null)
		{
			return JsonConvert.SerializeObject(object_1, aNZNaz5MbuR());
		}
		return "{}";
	}

	public static HtFemSessionData? msONKHkcKWp(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		return JsonConvert.DeserializeObject<HtFemSessionData>(string_0, aNZNaz5MbuR());
	}

	public static void KsTNKUgtOdF(object object_1, string string_0)
	{
		if (object_1 != null)
		{
			if (string.IsNullOrWhiteSpace(string_0))
			{
				throw new ArgumentNullException("filePath");
			}
			string contents = awnNKstcxxa(object_1);
			string directoryName = Path.GetDirectoryName(string_0);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.WriteAllText(string_0, contents, Encoding.UTF8);
			return;
		}
		throw new ArgumentNullException("data");
	}

	public static HtFemSessionData? Dv9NKLYPj86(string string_0)
	{
		if (File.Exists(string_0))
		{
			return msONKHkcKWp(File.ReadAllText(string_0, Encoding.UTF8));
		}
		return null;
	}

	internal static bool nBJMH86dQJ6F9e73i13n()
	{
		return WbAu6T6dw6u58tMClD7B == null;
	}
}
