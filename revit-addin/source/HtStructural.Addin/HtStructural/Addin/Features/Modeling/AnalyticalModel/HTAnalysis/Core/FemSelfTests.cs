using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

internal static class FemSelfTests
{
	private static int FYVlJvrZT6;

	private static object SBkGJPhI8D8pHMEYTJqi;

	private static void heGlcOr5kI(string string_0, Action action_0, string string_1)
	{
		try
		{
			action_0();
		}
		catch (InvalidOperationException ex) when (ex.Message.IndexOf(string_1, StringComparison.OrdinalIgnoreCase) >= 0)
		{
			FYVlJvrZT6++;
			Console.WriteLine("PASS reject " + string_0);
			return;
		}
		throw new Exception("Expected rejection: " + string_0);
	}

	private static void Near(string name, double actual, double expected, double tolerance = 1E-06)
	{
		if (double.IsNaN(actual) || !(Math.Abs(actual - expected) <= tolerance * Math.Max(1.0, Math.Abs(expected))))
		{
			throw new Exception($"{name}: actual={actual:G12}, expected={expected:G12}");
		}
		FYVlJvrZT6++;
		Console.WriteLine($"PASS {name}: {actual:G8}");
	}

	private static FemSolverModel Beam(bool pin = false)
	{
		FemSolverModel femSolverModel2 = new FemSolverModel();
		femSolverModel2.QBWNWRMVfiI["L"] = 0.0;
		int num = femSolverModel2.AddNode(new HtVec(0.0, 0.0));
		int num2 = femSolverModel2.AddNode(new HtVec(5.0, 0.0));
		femSolverModel2.Nodes[num].Fixed = new bool[6] { true, true, true, true, true, true };
		if (pin)
		{
			femSolverModel2.Nodes[num].Fixed[4] = false;
			femSolverModel2.Nodes[num].Fixed[5] = false;
			bool[] array = femSolverModel2.Nodes[num2].Fixed;
			femSolverModel2.Nodes[num2].Fixed[2] = true;
			array[1] = true;
		}
		femSolverModel2.Members.Add(new FemMember
		{
			Id = 1,
			Name = "B",
			p8INSwraEM3 = num,
			End = num2,
			Section = FemSectionProperties.Rectangle(0.2, 0.35, 30000000.0, 0.2, 25.0),
			By4NS6TFQK1 = new HtVec(0.0, 0.0, 1.0)
		});
		return femSolverModel2;
	}

	private static List<FemElement> dMElTE6Ku4(FemSolverModel femSolverModel_0)
	{
		return FemStaticSolver.zKmN8X7NgVl(femSolverModel_0, new Dictionary<string, double> { ["L"] = 1.0 });
	}

	private static FemSolverModel Slab(double mesh, bool opening = false)
	{
		FemSolverModel femSolverModel2 = new FemSolverModel
		{
			MeshSize = mesh
		};
		femSolverModel2.QBWNWRMVfiI["L"] = 0.0;
		FemPanel femPanel2 = new FemPanel
		{
			Id = 2,
			Name = "S",
			Thickness = 0.1,
			E = 30000000.0,
			Nu = 0.2,
			B0yNSI3XRve = 25.0,
			Uq3NS2pXvGq = new List<HtVec>
			{
				new HtVec(0.0, 0.0),
				new HtVec(4.0, 0.0),
				new HtVec(4.0, 4.0),
				new HtVec(0.0, 4.0)
			}
		};
		if (opening)
		{
			femPanel2.Ux9NSfne4ph.Add(new List<HtVec>
			{
				new HtVec(1.0, 1.0),
				new HtVec(2.0, 1.0),
				new HtVec(2.0, 2.0),
				new HtVec(1.0, 2.0)
			});
		}
		femSolverModel2.Panels.Add(femPanel2);
		for (int i = 0; i < 4; i++)
		{
			femSolverModel2.Supports.Add(new FemSupport
			{
				Kind = 1,
				S16NStV6GDI = new List<HtVec>
				{
					femPanel2.Uq3NS2pXvGq[i],
					femPanel2.Uq3NS2pXvGq[(i + 1) % 4]
				},
				Fixed = new bool[6] { true, true, true, false, false, false }
			});
		}
		femSolverModel2.matNWcob2df.Add(new FemPanelLoad
		{
			Case = "L",
			PanelId = 2,
			Force = new HtVec(0.0, 0.0, -1.0)
		});
		return femSolverModel2;
	}

	private static void Check(string name, bool ok)
	{
		if (!ok)
		{
			throw new Exception("FAIL " + name);
		}
		FYVlJvrZT6++;
		Console.WriteLine("PASS " + name);
	}

	private static void JD1l3m7xLg()
	{
		HtFemEngine htFemEngine = new HtFemEngine();
		HtSectionCatalogItem htSectionCatalogItem = FemMaterialLibrary.JvJNIyWRyrT(htFemEngine, "Beam", 200.0, 500.0, "B25", "D_200x500");
		HtSectionCatalogItem htSectionCatalogItem2 = FemMaterialLibrary.Ed0NIOtk6c0(htFemEngine, "Beam", "D_200x500", "B20", out var string_);
		Check("draw by catalog name keeps catalog section", htSectionCatalogItem2 == htSectionCatalogItem);
		HtBeam htBeam = new HtBeam
		{
			Id = 1,
			Name = "B1"
		};
		FemMaterialLibrary.Assign(htFemEngine, htBeam, htSectionCatalogItem2);
		Near("drawn beam width from catalog", htBeam.Width, 0.2);
		Near("drawn beam height from catalog", htBeam.Height, 0.5);
		Near("drawn beam E from section material", htBeam.E, 30000000.0);
		HtSectionCatalogItem htSectionCatalogItem3 = FemMaterialLibrary.Ed0NIOtk6c0(htFemEngine, "Beam", "300x600", "B30", out string_);
		HtSectionCatalogItem htSectionCatalogItem4 = FemMaterialLibrary.Ed0NIOtk6c0(htFemEngine, "Beam", "300x600", "B30", out string_);
		Check("quick dims creates named section", htSectionCatalogItem3 != null && htSectionCatalogItem3.SectionName == "D300x600" && htSectionCatalogItem3.MaterialName == "B30");
		Check("quick dims reuses section", htSectionCatalogItem3 == htSectionCatalogItem4);
		Check("unknown section is rejected", FemMaterialLibrary.Ed0NIOtk6c0(htFemEngine, "Beam", "I 450x200x8x12", "B25", out string_) == null && string_.Length > 0);
		HtSectionCatalogItem htSectionCatalogItem5 = FemMaterialLibrary.rmiNIfyS0m7(htFemEngine, new HtSectionCatalogItem
		{
			SectionName = "I450x200x9x14",
			Type = "Beam",
			ShapeType = HtSectionShapeType.SteelI,
			MaterialKind = HtMaterialKind.Steel,
			MaterialName = "SS400",
			WidthB = 200.0,
			DepthH = 450.0,
			WebTw = 9.0,
			FlangeTf = 14.0
		});
		HtBeam htBeam2 = new HtBeam
		{
			Id = 2,
			Name = "B2"
		};
		FemMaterialLibrary.Assign(htFemEngine, htBeam2, htSectionCatalogItem5);
		FemSectionProperties femSectionProperties = FemMaterialLibrary.s5aNIzVDgmJ(htFemEngine, htBeam2.SectionItem, bool_0: false);
		Near("steel I area", femSectionProperties.A, htSectionCatalogItem5.AreaA);
		Near("steel I E", femSectionProperties.E, 206000000.0);
		Check("steel I is not a concrete rectangle", femSectionProperties.A < 0.045000000000000005);
		htFemEngine.Beams.Add(new HtBeam
		{
			Id = 3,
			Name = "B3",
			SectionName = "I450x200x9x14",
			Width = 0.2,
			Height = 0.45,
			E = 206000000.0
		});
		htFemEngine.Beams.Add(new HtBeam
		{
			Id = 4,
			Name = "B4",
			SectionName = "220x400",
			Width = 0.22,
			Height = 0.4,
			E = 27500000.0
		});
		htFemEngine.Columns.Add(new HtColumn
		{
			Id = 1,
			Name = "C1",
			Width = 0.3,
			Height = 0.5,
			E = 32500000.0
		});
		htFemEngine.Slabs.Add(new HtSlab
		{
			Id = 1,
			Name = "S1",
			Thickness = 0.12,
			E = 30000000.0
		});
		LoadAssignmentResult loadAssignmentResult = FemMaterialLibrary.SSBNItimGwo(htFemEngine);
		Near("normalize assigned count", loadAssignmentResult.Assigned, 4.0);
		Check("normalize relinks steel by name", htFemEngine.Beams[0].SectionItem == htSectionCatalogItem5);
		Check("normalize names legacy rect", htFemEngine.Beams[1].SectionItem != null && htFemEngine.Beams[1].SectionItem.SectionName == "D220x400" && htFemEngine.Beams[1].SectionItem.MaterialName == "B20");
		Check("normalize column section", htFemEngine.Columns[0].SectionItem != null && htFemEngine.Columns[0].SectionItem.SectionName == "C300x500" && htFemEngine.Columns[0].SectionItem.MaterialName == "B30");
		Check("normalize slab section", htFemEngine.Slabs[0].SectionItem != null && htFemEngine.Slabs[0].SectionItem.SectionName == "S120" && htFemEngine.Slabs[0].SectionItem.MaterialName == "B25");
		int count = htFemEngine.Sections.Count;
		FemMaterialLibrary.SSBNItimGwo(htFemEngine);
		Near("normalize is idempotent", htFemEngine.Sections.Count, count);
		HtFemEngine htFemEngine2 = new HtFemEngine();
		FemMaterialLibrary.JvJNIyWRyrT(htFemEngine2, "Beam", 200.0, 500.0, "B25", "D_200x500");
		htFemEngine2.Beams.Add(new HtBeam
		{
			Id = 1,
			Name = "B1",
			SectionName = "D_200x500",
			Width = 0.22,
			Height = 0.4,
			E = 30000000.0
		});
		LoadAssignmentResult loadAssignmentResult2 = FemMaterialLibrary.SSBNItimGwo(htFemEngine2);
		Near("name/dims conflict keeps stored width", htFemEngine2.Beams[0].Width, 0.22);
		Check("name/dims conflict warns", loadAssignmentResult2.Warnings.Count > 0);
		HtSectionCatalogItem htSectionCatalogItem6 = FemMaterialLibrary.JvJNIyWRyrT(htFemEngine, "Column", 300.0, 500.0, "B30");
		Check("column section reused", htSectionCatalogItem6 == htFemEngine.Columns[0].SectionItem);
		FemSectionProperties femSectionProperties2 = FemMaterialLibrary.s5aNIzVDgmJ(htFemEngine, htSectionCatalogItem6, bool_0: true);
		FemSectionProperties femSectionProperties3 = FemSectionProperties.nAxNSZMl7dp(0.3, 0.5, 32500000.0, 0.2, 25.0);
		Near("column I2 consistent", femSectionProperties2.wMcNSRbV6Mc, femSectionProperties3.wMcNSRbV6Mc, 1E-09);
		Near("column I3 consistent", femSectionProperties2.VAmNSJx4uZF, femSectionProperties3.VAmNSJx4uZF, 1E-09);
		FemSectionProperties femSectionProperties4 = FemMaterialLibrary.s5aNIzVDgmJ(htFemEngine, htSectionCatalogItem5, bool_0: true);
		FemSectionProperties femSectionProperties5 = FemMaterialLibrary.s5aNIzVDgmJ(htFemEngine, htSectionCatalogItem5, bool_0: false);
		Near("non-rect column swaps axes like rect column", femSectionProperties4.wMcNSRbV6Mc, femSectionProperties5.VAmNSJx4uZF, 1E-09);
		FemMaterialLibrary.D6mNIgOuPbF(htFemEngine, htFemEngine.Beams[1], FemMaterialLibrary.qFMNIb6bvUq(htFemEngine, "B30"));
		Check("material change creates variant", htFemEngine.Beams[1].SectionItem.MaterialName == "B30" && htFemEngine.Beams[1].SectionItem.SectionName == "D220x400-B30");
		Near("material change updates E", htFemEngine.Beams[1].E, 32500000.0);
		Check("original section untouched", FemMaterialLibrary.Find(htFemEngine, "D220x400").MaterialName == "B20");
		htSectionCatalogItem6.DepthH = 600.0;
		FemMaterialLibrary.hUBNIofbGs0(htFemEngine, htSectionCatalogItem6);
		Near("edit section propagates", htFemEngine.Columns[0].Height, 0.6);
		Check("used section cannot be removed", !FemMaterialLibrary.TsxNIAtNquo(htFemEngine, htSectionCatalogItem6, out var string_2) && string_2.Length > 0);
		HtFemEngine htFemEngine3 = new HtFemEngine();
		htFemEngine3.WEvN5wLwsl7();
		HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine3);
		Check("bridge assigns sections to all members", htFemEngine3.Beams.Where((HtBeam x) => !x.IsNullSection).All((HtBeam x) => x.SectionItem != null) && htFemEngine3.Columns.All((HtColumn x) => x.SectionItem != null) && htFemEngine3.Slabs.All((HtSlab x) => x.SectionItem != null));
	}

	private static void shklZu2TSo()
	{
		HtFemEngine htFemEngine = new HtFemEngine();
		htFemEngine.Levels.Add(new HtLevel
		{
			Id = 1,
			Name = "T1",
			Elevation = 0.0,
			StoryIndex = 0
		});
		htFemEngine.Levels.Add(new HtLevel
		{
			Id = 2,
			Name = "T2",
			Elevation = 3.6,
			StoryIndex = 1
		});
		htFemEngine.Levels.Add(new HtLevel
		{
			Id = 3,
			Name = "T3",
			Elevation = 7.2,
			StoryIndex = 2
		});
		HtSectionCatalogItem htSectionCatalogItem = FemMaterialLibrary.JvJNIyWRyrT(htFemEngine, "Column", 300.0, 300.0, "B25");
		HtSectionCatalogItem htSectionCatalogItem2 = FemMaterialLibrary.JvJNIyWRyrT(htFemEngine, "Beam", 220.0, 400.0, "B25");
		HtSectionCatalogItem htSectionCatalogItem3 = FemMaterialLibrary.aLmNISU3BSZ(htFemEngine, 120.0, "B25");
		FemModelEditResult femModelEditResult = FemModelEditHelper.mqMNyhOXkpl(htFemEngine, 0.0, 0.0, 1, htSectionCatalogItem, 90.0);
		FemModelEditResult femModelEditResult2 = FemModelEditHelper.mqMNyhOXkpl(htFemEngine, 5.0, 0.0, 1, htSectionCatalogItem);
		Check("column created with section", femModelEditResult.Columns.Count == 1 && femModelEditResult.Columns[0].SectionItem == htSectionCatalogItem && femModelEditResult.Columns[0].Story == 1);
		Near("column length from levels", femModelEditResult.Columns[0].L, 3.6);
		Near("column rotation kept", femModelEditResult.Columns[0].RotationDeg, 90.0);
		Near("column width from section", femModelEditResult.Columns[0].Width, 0.3);
		int count = htFemEngine.Nodes.Count;
		FemModelEditResult femModelEditResult3 = FemModelEditHelper.mqMNyhOXkpl(htFemEngine, 0.0, 0.0, 1, htSectionCatalogItem);
		Check("duplicate column skipped", femModelEditResult3.Columns.Count == 0 && femModelEditResult3.Skipped.Count == 1 && femModelEditResult3.Ok && htFemEngine.Nodes.Count == count && htFemEngine.Columns.Count == 2);
		FemModelEditResult femModelEditResult4 = FemModelEditHelper.EYpNyvtJVBY(htFemEngine, 0.0, 0.0, 5.0, 0.0, 1, htSectionCatalogItem2);
		Check("beam shares column top nodes", femModelEditResult4.Beams.Count == 1 && femModelEditResult4.Beams[0].N1 == femModelEditResult.Columns[0].NTop && femModelEditResult4.Beams[0].N2 == femModelEditResult2.Columns[0].NTop);
		Near("no extra nodes for beam", htFemEngine.Nodes.Count, count);
		Near("beam length", femModelEditResult4.Beams[0].L, 5.0);
		Check("beam found before undo", FemModelEditHelper.LCqNybpXbi8(htFemEngine, 5.0, 0.0, 0.0, 0.0, 1) != null);
		FemModelEditResult femModelEditResult5 = FemModelEditHelper.EYpNyvtJVBY(htFemEngine, 5.0, 0.0, 0.0, 0.0, 1, htSectionCatalogItem2);
		Check("duplicate beam (reversed) skipped", femModelEditResult5.Beams.Count == 0 && femModelEditResult5.Skipped.Count == 1 && htFemEngine.Beams.Count == 1);
		FemModelEditResult femModelEditResult6 = FemModelEditHelper.AddBeam(htFemEngine, 5.004, 0.0, 3.6, 5.0, 4.0, 3.6, htSectionCatalogItem2);
		Check("3D beam snaps to existing node", femModelEditResult6.Beams.Count == 1 && femModelEditResult6.Beams[0].N1 == femModelEditResult2.Columns[0].NTop);
		Near("3D beam story from elevation", femModelEditResult6.Beams[0].Story, 1.0);
		FemModelEditResult femModelEditResult7 = FemModelEditHelper.bP4NyGi2m06(htFemEngine, 5.0, 4.0, 0.0, 3.6, htSectionCatalogItem);
		Check("MCP column joins beam end, story from z", femModelEditResult7.Columns.Count == 1 && femModelEditResult7.Columns[0].NTop == femModelEditResult6.Beams[0].N2 && femModelEditResult7.Columns[0].Story == 1 && femModelEditResult7.Columns[0].NBot.Story == 0);
		FemModelEditResult femModelEditResult8 = FemModelEditHelper.bP4NyGi2m06(htFemEngine, 0.0, 4.0, 3.6, 0.0, htSectionCatalogItem);
		Check("reversed column elevations fixed with warning", femModelEditResult8.Columns.Count == 1 && femModelEditResult8.Warnings.Count == 1 && femModelEditResult8.Columns[0].NTop.Z > femModelEditResult8.Columns[0].NBot.Z);
		FemModelEditResult femModelEditResult9 = FemModelEditHelper.AddBeam(htFemEngine, 0.0, 4.0, 5.0, 5.0, 4.0, 5.0, htSectionCatalogItem2);
		Check("off-level beam warns", femModelEditResult9.Beams.Count == 1 && femModelEditResult9.Warnings.Count == 1);
		int count2 = htFemEngine.Nodes.Count;
		int count3 = htFemEngine.Beams.Count;
		FemModelEditResult femModelEditResult10 = FemModelEditHelper.AddBeam(htFemEngine, 10.0, 10.0, 3.6, 10.05, 10.0, 3.6, htSectionCatalogItem2);
		FemModelEditResult femModelEditResult11 = FemModelEditHelper.EYpNyvtJVBY(htFemEngine, 20.0, 0.0, 25.0, 0.0, 1, htSectionCatalogItem3);
		Check("short beam rejected", !femModelEditResult10.Ok && femModelEditResult10.Beams.Count == 0);
		Check("slab section rejected for beam", !femModelEditResult11.Ok);
		Check("failed builds leave no nodes", htFemEngine.Nodes.Count == count2 && htFemEngine.Beams.Count == count3);
		List<HtVec> ilist_ = new List<HtVec>
		{
			new HtVec(0.0, 0.0),
			new HtVec(5.0, 0.0),
			new HtVec(5.0, 4.0),
			new HtVec(0.0, 4.0)
		};
		FemModelEditResult femModelEditResult12 = FemModelEditHelper.q9YNyQqpJMp(htFemEngine, ilist_, 1, htSectionCatalogItem3, 1.3, 1.5);
		Check("slab created", femModelEditResult12.Slabs.Count == 1 && femModelEditResult12.Slabs[0].SectionItem == htSectionCatalogItem3 && femModelEditResult12.Slabs[0].Boundary.Count == 4);
		Near("slab elevation from story", femModelEditResult12.Slabs[0].Boundary[0].Z, 3.6);
		Near("slab thickness from section", femModelEditResult12.Slabs[0].Thickness, 0.12);
		Near("slab SDL", femModelEditResult12.Slabs[0].CaseLoads["SDL"], 1.3);
		Near("slab bbox", femModelEditResult12.Slabs[0].X2, 5.0);
		Check("duplicate slab skipped", FemModelEditHelper.q9YNyQqpJMp(htFemEngine, ilist_, 1, htSectionCatalogItem3).Skipped.Count == 1 && htFemEngine.Slabs.Count == 1);
		Check("degenerate slab rejected", !FemModelEditHelper.q9YNyQqpJMp(htFemEngine, new List<HtVec>
		{
			new HtVec(0.0, 0.0),
			new HtVec(1.0, 0.0),
			new HtVec(2.0, 0.0)
		}, 2, htSectionCatalogItem3).Ok);
		Check("frame section rejected for slab", !FemModelEditHelper.q9YNyQqpJMp(htFemEngine, ilist_, 2, htSectionCatalogItem2).Ok);
		HtFemEngine htFemEngine2 = new HtFemEngine();
		HtNode item = FemModelEditHelper.R24NyZQWngx(htFemEngine2, 0.0, 0.0, 0.0);
		HtNode htNode = FemModelEditHelper.R24NyZQWngx(htFemEngine2, 1.0, 0.0, 0.0);
		HtNode htNode2 = FemModelEditHelper.R24NyZQWngx(htFemEngine2, 2.0, 0.0, 0.0);
		htFemEngine2.Nodes.Remove(item);
		HtNode htNode3 = FemModelEditHelper.R24NyZQWngx(htFemEngine2, 3.0, 0.0, 0.0);
		Check("node ids stay unique after delete", htFemEngine2.Nodes.Select((HtNode n) => n.Id).Distinct().Count() == htFemEngine2.Nodes.Count && htNode3.Id != htNode.Id && htNode3.Id != htNode2.Id);
		htFemEngine.Slabs.Add(new HtSlab
		{
			Id = 99,
			Name = "OP99",
			Thickness = 0.0,
			HasOpening = true
		});
		FemMaterialLibrary.SSBNItimGwo(htFemEngine);
		Check("standalone opening stays an opening", htFemEngine.Slabs.First((HtSlab x) => x.Id == 99).Thickness == 0.0 && htFemEngine.Slabs.First((HtSlab x) => x.Id == 99).SectionItem == null);
		FemSolverModel femSolverModel2 = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
		Near("fem members = beams + columns", femSolverModel2.Members.Count, htFemEngine.Beams.Count + htFemEngine.Columns.Count);
	}

	private static void yEolPwSf9A()
	{
		HtFemEngine htFemEngine = new HtFemEngine();
		HtSectionCatalogItem w3jTbUKuWrh = FemMaterialLibrary.JvJNIyWRyrT(htFemEngine, "Column", 300.0, 300.0, "B25");
		HtSectionCatalogItem beamSectionX = FemMaterialLibrary.JvJNIyWRyrT(htFemEngine, "Beam", 220.0, 400.0, "B25");
		HtSectionCatalogItem slabSection = FemMaterialLibrary.aLmNISU3BSZ(htFemEngine, 120.0, "B25");
		FemFrameGenerationSpec femFrameGenerationSpec2 = new FemFrameGenerationSpec
		{
			ColumnSection = w3jTbUKuWrh,
			BeamSectionX = beamSectionX,
			SlabSection = slabSection,
			SlabDeadLoad = 1.3,
			SlabLiveLoad = 2.0,
			BeamWallLoad = 6.0
		};
		femFrameGenerationSpec2.GridX.AddRange(new double[3] { 0.0, 5.0, 10.0 });
		femFrameGenerationSpec2.GridY.AddRange(new double[2] { 0.0, 4.0 });
		femFrameGenerationSpec2.LevelElevations.AddRange(new double[3] { 0.0, 3.6, 7.2 });
		FemModelEditResult femModelEditResult = FemGridHelper.ANYNS9jQvsa(htFemEngine, femFrameGenerationSpec2);
		Check("frame built without errors", femModelEditResult.Ok);
		Near("frame columns", htFemEngine.Columns.Count, 12.0);
		Near("frame beams", htFemEngine.Beams.Count, 14.0);
		Near("frame slabs", htFemEngine.Slabs.Count, 4.0);
		Near("frame nodes", htFemEngine.Nodes.Count, 18.0);
		Check("catalog kept after clear", FemMaterialLibrary.Find(htFemEngine, "C300x300") == w3jTbUKuWrh && htFemEngine.Columns.All((HtColumn c) => c.SectionItem == w3jTbUKuWrh));
		Check("wall load on all beams", htFemEngine.Beams.All((HtBeam b) => !(Math.Abs(b.QWall - 6.0) >= 1E-09) && b.CaseLineLoads.ContainsKey("WALL")));
		Check("grid names", string.Join(",", htFemEngine.Grids.Select((HtGridLine g) => g.Name)) == "1,2,3,A,B");
		Check("no validation errors", FemGridHelper.Validate(htFemEngine).All((FemValidationMessage i) => i.Severity != "error"));
		FemSolverModel femSolverModel2 = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
		Near("fem members", femSolverModel2.Members.Count, 26.0);
		Near("fixed base columns", HtFemAnalysisRunner.oQtN5eTGKyn(htFemEngine), 6.0);
		femFrameGenerationSpec2.ClearExisting = false;
		FemModelEditResult femModelEditResult2 = FemGridHelper.ANYNS9jQvsa(htFemEngine, femFrameGenerationSpec2);
		Check("rebuild is idempotent", femModelEditResult2.CreatedCount == 0 && femModelEditResult2.Ok && htFemEngine.Columns.Count == 12 && htFemEngine.Beams.Count == 14 && htFemEngine.Slabs.Count == 4 && htFemEngine.Nodes.Count == 18);
		Check("grid point B-3", FemGridHelper.ep6NSVkt6l9(htFemEngine, "B-3", out var double_, out var double_2, out var string_) && !(Math.Abs(double_ - 10.0) >= 1E-09) && Math.Abs(double_2 - 4.0) < 1E-09);
		Check("grid point 3/B", FemGridHelper.ep6NSVkt6l9(htFemEngine, "3/B", out double_, out double_2, out string_) && Math.Abs(double_ - 10.0) < 1E-09);
		Check("unknown grid lists valid names", !FemGridHelper.ep6NSVkt6l9(htFemEngine, "Z-1", out double_, out double_2, out string_) && string_.Contains("1, 2, 3, A, B"));
		Check("parallel grids rejected", !FemGridHelper.ep6NSVkt6l9(htFemEngine, "A-B", out double_, out double_2, out string_));
		Check("level by name", FemGridHelper.YncNSCI2Lrq(htFemEngine, "tang 2") != null && Math.Abs(FemGridHelper.YncNSCI2Lrq(htFemEngine, "tang 2").Elevation - 3.6) < 1E-09);
		Check("level by elevation", FemGridHelper.YncNSCI2Lrq(htFemEngine, "7.2")?.Name == "Tang 3" && FemGridHelper.YncNSCI2Lrq(htFemEngine, "5") == null);
		HtFemEngine htFemEngine2 = new HtFemEngine();
		FemGridHelper.ilXNSnAwm0j(htFemEngine2, new double[3] { 0.0, 5.0, 10.0 }, new double[2] { 0.0, 4.0 }, new double[3] { 0.0, 3.6, 7.2 });
		HtSectionCatalogItem htSectionCatalogItem_ = FemMaterialLibrary.JvJNIyWRyrT(htFemEngine2, "Column", 300.0, 300.0, "B25");
		HtSectionCatalogItem htSectionCatalogItem_2 = FemMaterialLibrary.JvJNIyWRyrT(htFemEngine2, "Beam", 220.0, 400.0, "B25");
		HtLevel htLevel_ = FemGridHelper.YncNSCI2Lrq(htFemEngine2, "Tang 1");
		HtLevel htLevel = FemGridHelper.YncNSCI2Lrq(htFemEngine2, "Tang 2");
		HtLevel htLevel2 = FemGridHelper.YncNSCI2Lrq(htFemEngine2, "Tang 3");
		Near("column stack 1 storey", FemGridHelper.wSxNSe721MG(htFemEngine2, 0.0, 0.0, htLevel_, htLevel, htSectionCatalogItem_).Columns.Count, 1.0);
		Near("column stack extends to top", FemGridHelper.wSxNSe721MG(htFemEngine2, 0.0, 0.0, htLevel_, htLevel2, htSectionCatalogItem_).Columns.Count, 1.0);
		Near("beam along A split at grids", FemGridHelper.VIiNSlqxhEP(htFemEngine2, "A", null, null, htLevel, htSectionCatalogItem_2).Beams.Count, 2.0);
		FemModelEditResult femModelEditResult3 = FemGridHelper.VIiNSlqxhEP(htFemEngine2, "B", "2", "3", htLevel, htSectionCatalogItem_2);
		Check("beam along B from 2 to 3", femModelEditResult3.Beams.Count == 1 && Math.Abs(femModelEditResult3.Beams[0].L - 5.0) < 1E-09 && Math.Abs(femModelEditResult3.Beams[0].N1.Y - 4.0) < 1E-09);
		FemModelEditResult femModelEditResult4 = FemGridHelper.VIiNSlqxhEP(htFemEngine2, "1", null, null, htLevel2, htSectionCatalogItem_2, bool_0: false);
		Check("unsplit beam along 1", femModelEditResult4.Beams.Count == 1 && Math.Abs(femModelEditResult4.Beams[0].L - 4.0) < 1E-09 && femModelEditResult4.Beams[0].Dir == "Y" && femModelEditResult4.Beams[0].Story == 2);
		Check("unknown crossing grid reported", !FemGridHelper.VIiNSlqxhEP(htFemEngine2, "A", "9", null, htLevel, htSectionCatalogItem_2).Ok);
		HtSectionCatalogItem htSectionCatalogItem_3 = FemMaterialLibrary.aLmNISU3BSZ(htFemEngine2, 100.0, "B20");
		FemModelEditResult femModelEditResult5 = FemGridHelper.uGCNSMh3V61(htFemEngine2, "1", "2", "A", "B", htLevel, htSectionCatalogItem_3, 1.0, 2.0);
		Check("slab bay from 4 grids", femModelEditResult5.Slabs.Count == 1 && Math.Abs(femModelEditResult5.Slabs[0].X2 - 5.0) < 1E-09 && Math.Abs(femModelEditResult5.Slabs[0].Y2 - 4.0) < 1E-09 && Math.Abs(femModelEditResult5.Slabs[0].E - 27500000.0) < 1.0);
		FemModelEditResult bIGTbLKVyTX = FemModelEditHelper.bP4NyGi2m06(htFemEngine, 2.5, 2.0, 3.6, 7.2, w3jTbUKuWrh);
		Check("floating column flagged", bIGTbLKVyTX.Columns.Count == 1 && FemGridHelper.Validate(htFemEngine).Any((FemValidationMessage i) => i.ElementType == "column" && i.Name == bIGTbLKVyTX.Columns[0].Name && i.Severity == "warning"));
		HtBeam htBeam = htFemEngine.Beams[0];
		htFemEngine.Beams.Add(new HtBeam
		{
			Id = 9999,
			Name = "DUP",
			N1 = htBeam.N1,
			N2 = htBeam.N2,
			Story = htBeam.Story,
			Width = 0.22,
			Height = 0.4,
			E = 30000000.0
		});
		Check("duplicate beam flagged", FemGridHelper.Validate(htFemEngine).Any((FemValidationMessage i) => i.Severity == "error" && i.ElementType == "beam" && i.Name.Contains("DUP")));
	}

	internal static void xONlRRVHra()
	{
		FemSolverModel femSolverModel2 = Slab(1.0);
		femSolverModel2.Panels.Add(new FemPanel
		{
			Id = 3,
			Name = "Adjacent",
			E = 30000000.0,
			Nu = 0.2,
			Thickness = 0.1,
			B0yNSI3XRve = 25.0,
			Uq3NS2pXvGq = new List<HtVec>
			{
				new HtVec(4.0, 0.0),
				new HtVec(8.0, 0.0),
				new HtVec(8.0, 4.0),
				new HtVec(4.0, 4.0)
			}
		});
		femSolverModel2.AddNode(new HtVec(3.999985, 2.0));
		femSolverModel2.M8eNWPrEdSO = femSolverModel2.Nodes.Count;
		List<FemElement> source = FemShellMeshBuilder.UkjN8xM3TQo(femSolverModel2);
		Near("adjacent panels are not overlapping", source.Sum((FemElement e) => Math.Abs(FemShellMeshBuilder.Area(e.Points))), 32.0);
		femSolverModel2.matNWcob2df.Add(new FemPanelLoad
		{
			PanelId = 3,
			Case = "L",
			Force = new HtVec(0.0, 0.0, -1.0)
		});
		dMElTE6Ku4(femSolverModel2);
		Near("adjacent slabs loaded reaction", femSolverModel2.jOcNW6uEPre.Z, 32.0, 1E-05);
		if (!femSolverModel2.Nodes.Any((FemNode n) => Math.Abs(n.U[2]) > 1E-08))
		{
			throw new Exception("Adjacent slab load produced no displacement.");
		}
		FYVlJvrZT6++;
		Console.WriteLine("PASS adjacent slabs nonzero response");
		FemSolverModel femSolverModel3 = Slab(1.0);
		femSolverModel3.AddNode(new HtVec(1.000015, 2.0));
		List<FemElement> source2 = FemShellMeshBuilder.UkjN8xM3TQo(femSolverModel3);
		Near("narrow mesh distinct vertices", Enumerable.Count(source2, (FemElement e) => e.Nodes.Distinct().Count() != e.Nodes.Length), 0.0);
		Near("narrow mesh slab area", source2.Where((FemElement e) => e.Panel != null).Sum((FemElement e) => Math.Abs(FemShellMeshBuilder.Area(e.Points))), 16.0);
		FemSolverModel m = Beam();
		m.Loads.Add(new FemFrameLoad
		{
			Case = "L",
			lNJNSK8uVjR = true,
			JndNSqJn3ot = new HtVec(5.0, 0.0),
			Force = new HtVec(0.0, 0.0, -10.0)
		});
		dMElTE6Ku4(m);
		double num = m.Members[0].Section.E * m.Members[0].Section.VAmNSJx4uZF;
		double expected = -1250.0 / (3.0 * num) - 50.0 / (m.Members[0].Section.G * m.Members[0].Section.g3vNSvF7f4u);
		Near("cantilever tip Timoshenko", m.Nodes[1].U[2], expected);
		Near("cantilever Rz", m.Nodes[0].svaNScdluyq[2], 10.0);
		Near("cantilever My", m.Nodes[0].svaNScdluyq[4], -50.0);
		m = Beam(pin: true);
		m.Loads.Add(new FemFrameLoad
		{
			Case = "L",
			PqZNSOVyZdB = 1,
			JndNSqJn3ot = new HtVec(0.0, 0.0),
			End = new HtVec(5.0, 0.0),
			Force = new HtVec(0.0, 0.0, -10.0),
			GGQNSghhbA2 = new HtVec(0.0, 0.0, -10.0)
		});
		dMElTE6Ku4(m);
		Near("simple UDL left", m.Nodes[0].svaNScdluyq[2], 25.0);
		Near("simple UDL right", m.Nodes[1].svaNScdluyq[2], 25.0);
		Near("simple UDL end moment", m.Nodes[0].svaNScdluyq[4], 0.0);
		m = Beam(pin: true);
		m.Loads.Add(new FemFrameLoad
		{
			Case = "L",
			PqZNSOVyZdB = 1,
			JndNSqJn3ot = new HtVec(1.0, 0.0),
			End = new HtVec(3.0, 0.0),
			Force = new HtVec(0.0, 0.0, -10.0),
			GGQNSghhbA2 = new HtVec(0.0, 0.0, -10.0)
		});
		dMElTE6Ku4(m);
		Near("partial UDL left", m.Nodes[0].svaNScdluyq[2], 12.0);
		Near("partial UDL right", m.Nodes[1].svaNScdluyq[2], 8.0);
		m = Beam();
		m.Loads.Add(new FemFrameLoad
		{
			Case = "L",
			lNJNSK8uVjR = true,
			JndNSqJn3ot = new HtVec(5.0, 0.0),
			Force = new HtVec(0.0, 0.0, 10.0)
		});
		dMElTE6Ku4(m);
		Near("uplift preserved", m.Nodes[0].svaNScdluyq[2], -10.0);
		m = Beam();
		dMElTE6Ku4(m);
		Near("zero stays zero", m.Nodes.Sum((FemNode n) => Math.Abs(n.U[2])), 0.0);
		m = new FemSolverModel
		{
			MeshSize = 1.0
		};
		m.QBWNWRMVfiI["L"] = 0.0;
		FemPanel femPanel2 = new FemPanel
		{
			Id = 2,
			Name = "S",
			Thickness = 0.12,
			E = 30000000.0,
			Nu = 0.2,
			B0yNSI3XRve = 25.0,
			Uq3NS2pXvGq = new List<HtVec>
			{
				new HtVec(0.0, 0.0),
				new HtVec(4.0, 0.0),
				new HtVec(4.0, 4.0),
				new HtVec(0.0, 4.0)
			}
		};
		m.Panels.Add(femPanel2);
		foreach (HtVec item in femPanel2.Uq3NS2pXvGq)
		{
			int index = m.AddNode(item);
			m.Nodes[index].Fixed = Enumerable.Repeat(element: true, 6).ToArray();
		}
		m.matNWcob2df.Add(new FemPanelLoad
		{
			Case = "L",
			PanelId = 2,
			Force = new HtVec(0.0, 0.0, -1.0)
		});
		dMElTE6Ku4(m);
		Near("shell total input", m.ydvNWQTuM4l.Z, -16.0);
		Near("shell total reaction", m.jOcNW6uEPre.Z, 16.0);
		Near("shell moment balance", (m.tKwNWrUhEei + m.DlGNWXKOoS4).Length, 0.0, 1E-05);
		m = Slab(1.0);
		dMElTE6Ku4(m);
		double num2 = m.Nodes.First((FemNode n) => (n.P - new HtVec(2.0, 2.0)).Length < 1E-08).U[2];
		m = Slab(0.5);
		List<FemElement> source3 = dMElTE6Ku4(m);
		double num3 = m.Nodes.First((FemNode n) => (n.P - new HtVec(2.0, 2.0)).Length < 1E-08).U[2];
		double num4 = -0.0003993452544;
		Near("plate Navier convergence", num3 / num4, 1.0, 0.04);
		Near("plate coarse-fine", num3 / num2, 1.0, 0.08);
		FemElement femElement2 = source3.First((FemElement e) => e.Panel != null);
		double[] array = new double[24];
		for (int num5 = 0; num5 < 4; num5++)
		{
			HtVec htVec = femElement2.Points[num5];
			array[6 * num5] = (0.0 - htVec.Y) * 0.1;
			array[6 * num5 + 1] = htVec.X * 0.1;
			array[6 * num5 + 5] = 0.1;
		}
		double num6 = 0.0;
		for (int num7 = 0; num7 < 24; num7++)
		{
			for (int num8 = 0; num8 < 24; num8++)
			{
				num6 += array[num7] * femElement2.K[num7, num8] * array[num8];
			}
		}
		Near("shell rigid drilling rotation", num6, 0.0);
		m = Slab(1.0, opening: true);
		dMElTE6Ku4(m);
		Near("opening load area", m.ydvNWQTuM4l.Z, -15.0);
		Near("opening reaction", m.jOcNW6uEPre.Z, 15.0, 1E-05);
		m = Slab(1.0);
		m.matNWcob2df.Clear();
		int num9 = m.AddNode(new HtVec(1.0, 2.0));
		int end = m.AddNode(new HtVec(3.0, 2.0));
		m.Members.Add(new FemMember
		{
			Id = 10,
			p8INSwraEM3 = num9,
			End = end,
			DFFNSQLGvUO = true
		});
		m.Loads.Add(new FemFrameLoad
		{
			Case = "L",
			PqZNSOVyZdB = 10,
			JndNSqJn3ot = new HtVec(1.0, 2.0),
			End = new HtVec(3.0, 2.0),
			Force = new HtVec(0.0, 0.0, -5.0),
			GGQNSghhbA2 = new HtVec(0.0, 0.0, -5.0)
		});
		List<FemElement> source4 = dMElTE6Ku4(m);
		Near("None creates zero frame elements", Enumerable.Count(source4, (FemElement e) => e.Member != null), 0.0);
		Near("None line load", m.ydvNWQTuM4l.Z, -10.0);
		Near("None load reaction", m.jOcNW6uEPre.Z, 10.0, 1E-05);
		int count = m.Nodes.Count;
		double expected2 = m.Nodes[num9].U[2];
		dMElTE6Ku4(m);
		Near("repeat mesh count", m.Nodes.Count, count);
		Near("repeat displacement", m.Nodes[num9].U[2], expected2);
		m = Beam(pin: true);
		bool[] array2 = m.Nodes[0].Fixed;
		bool[] array3 = m.Nodes[0].Fixed;
		bool[] array4 = m.Nodes[1].Fixed;
		m.Nodes[1].Fixed[5] = true;
		array4[4] = true;
		array3[5] = true;
		array2[4] = true;
		bool[] cElNSr6x3uh = m.Members[0].cElNSr6x3uh;
		m.Members[0].cElNSr6x3uh[11] = true;
		cElNSr6x3uh[5] = true;
		m.Loads.Add(new FemFrameLoad
		{
			Case = "L",
			PqZNSOVyZdB = 1,
			JndNSqJn3ot = default,
			End = new HtVec(5.0, 0.0),
			Force = new HtVec(0.0, 0.0, -10.0),
			GGQNSghhbA2 = new HtVec(0.0, 0.0, -10.0)
		});
		dMElTE6Ku4(m);
		Near("released UDL left", m.Nodes[0].svaNScdluyq[2], 25.0);
		Near("released moment zero", m.Nodes[0].svaNScdluyq[4], 0.0);
		m = Beam(pin: true);
		m.Loads.Add(new FemFrameLoad
		{
			Case = "L",
			PqZNSOVyZdB = 1,
			JndNSqJn3ot = default,
			End = new HtVec(5.0, 0.0),
			Force = default,
			GGQNSghhbA2 = new HtVec(0.0, 0.0, -12.0)
		});
		dMElTE6Ku4(m);
		Near("triangular left", m.Nodes[0].svaNScdluyq[2], 10.0);
		Near("triangular right", m.Nodes[1].svaNScdluyq[2], 20.0);
		m = Beam();
		m.Nodes[0].Q3UNSNrVQEQ = new HtVec[3]
		{
			new HtVec(0.0, 1.0),
			new HtVec(-1.0, 0.0),
			new HtVec(0.0, 0.0, 1.0)
		};
		m.Loads.Add(new FemFrameLoad
		{
			Case = "L",
			lNJNSK8uVjR = true,
			JndNSqJn3ot = new HtVec(5.0, 0.0),
			Force = new HtVec(0.0, 0.0, -10.0)
		});
		dMElTE6Ku4(m);
		Near("rotated support", m.Nodes[1].U[2], expected);
		HtRevitLoadCombination htRevitLoadCombination = new HtRevitLoadCombination
		{
			Name = "inner"
		};
		htRevitLoadCombination.Components["L"] = 1.5;
		HtRevitLoadCombination htRevitLoadCombination2 = new HtRevitLoadCombination
		{
			Name = "outer"
		};
		htRevitLoadCombination2.Components["inner"] = -2.0;
		htRevitLoadCombination2.Components["L"] = 0.5;
		m.Combinations[htRevitLoadCombination.Name] = htRevitLoadCombination;
		m.Combinations[htRevitLoadCombination2.Name] = htRevitLoadCombination2;
		Near("nested combo", m.JbBNWj5qtRG("outer")["L"], -2.5);
		HtFemEngine htFemEngine = new HtFemEngine();
		htFemEngine.FemModel = Beam(pin: true);
		m = htFemEngine.FemModel;
		HtBeam htBeam = new HtBeam
		{
			Id = 1,
			L = 5.0,
			N1 = new HtNode(0, 0.0, 0.0, 0.0, 0, 0.0, 0.0),
			N2 = new HtNode(1, 5.0, 0.0, 0.0, 0, 0.0, 0.0)
		};
		htFemEngine.Beams.Add(htBeam);
		m.Members[0].Beam = htBeam;
		m.Loads.Add(new FemFrameLoad
		{
			Case = "L",
			PqZNSOVyZdB = 1,
			JndNSqJn3ot = default,
			End = new HtVec(5.0, 0.0),
			Force = new HtVec(0.0, 0.0, -10.0),
			GGQNSghhbA2 = new HtVec(0.0, 0.0, -10.0)
		});
		HtFemAnalysisRunner.tpmN8YRlftp(htFemEngine, "L");
		Near("recovered peak moment", htBeam.Mmid, 31.25);
		Near("recovered right end", htBeam.Mright, 0.0);
		m = Beam();
		m.Nodes[0].Fixed = new bool[6];
		heGlcOr5kI("free rigid body", () =>
		{
			dMElTE6Ku4(m);
		}, "ràng buộc");
		m = Beam();
		m.Loads.Add(new FemFrameLoad
		{
			Case = "L",
			lNJNSK8uVjR = true,
			JndNSqJn3ot = new HtVec(5.0, 0.0),
			Force = new HtVec(double.NaN, 0.0)
		});
		heGlcOr5kI("nonfinite load", () =>
		{
			dMElTE6Ku4(m);
		}, "hữu hạn");
		m = Beam();
		FemMember femMember = m.Members[0];
		m.Members.Add(new FemMember
		{
			Id = 9,
			p8INSwraEM3 = 0,
			End = 1,
			Section = femMember.Section
		});
		heGlcOr5kI("duplicate frame", () =>
		{
			dMElTE6Ku4(m);
		}, "chồng chiều dài");
		m = Slab(1.0);
		FemPanel femPanel3 = m.Panels[0];
		m.Panels.Add(new FemPanel
		{
			Id = 9,
			Uq3NS2pXvGq = femPanel3.Uq3NS2pXvGq,
			E = femPanel3.E,
			Nu = femPanel3.Nu,
			Thickness = femPanel3.Thickness
		});
		heGlcOr5kI("duplicate shell", () =>
		{
			dMElTE6Ku4(m);
		}, "chồng diện tích");
		m = Slab(1.0);
		m.matNWcob2df.Clear();
		m.Loads.Add(new FemFrameLoad
		{
			Case = "L",
			JndNSqJn3ot = new HtVec(3.0, 2.0),
			End = new HtVec(5.0, 2.0),
			Force = new HtVec(0.0, 0.0, -1.0),
			GGQNSghhbA2 = new HtVec(0.0, 0.0, -1.0)
		});
		heGlcOr5kI("None outside slab", () =>
		{
			dMElTE6Ku4(m);
		}, "không có sàn");
		m = Slab(1.0);
		m.matNWcob2df[0].qQ6NSFoYV1k.AddRange(new HtVec[3]
		{
			default,
			new HtVec(4.0, 0.0),
			new HtVec(0.0, 4.0)
		});
		m.matNWcob2df[0].p6eNSYPPZgd.AddRange(new HtVec[3]
		{
			default,
			new HtVec(0.0, 0.0, -4.0),
			default
		});
		dMElTE6Ku4(m);
		Near("affine slab force", m.ydvNWQTuM4l.Z, -32.0);
		Near("affine slab moment", m.tKwNWrUhEei.Y, 85.33333333333333);
		htFemEngine = new HtFemEngine();
		htFemEngine.WEvN5wLwsl7();
		htFemEngine.FemModel.MeshSize = 1.6;
		HtFemAnalysisRunner.tpmN8YRlftp(htFemEngine, "UCOMBO1");
		Near("demo frame-shell force equilibrium", (htFemEngine.FemModel.ydvNWQTuM4l + htFemEngine.FemModel.jOcNW6uEPre).Length, 0.0, 0.0001);
		Near("demo frame-shell moment equilibrium", (htFemEngine.FemModel.tKwNWrUhEei + htFemEngine.FemModel.DlGNWXKOoS4).Length, 0.0, 0.001);
		htFemEngine.WEvN5wLwsl7(4);
		htFemEngine.FemModel.MeshSize = 1.6;
		HtFemAnalysisRunner.tpmN8YRlftp(htFemEngine, "UCOMBO1");
		Near("four-story force equilibrium", (htFemEngine.FemModel.ydvNWQTuM4l + htFemEngine.FemModel.jOcNW6uEPre).Length, 0.0, 0.0001);
		Near("four-story moment equilibrium", (htFemEngine.FemModel.tKwNWrUhEei + htFemEngine.FemModel.DlGNWXKOoS4).Length, 0.0, 0.001);
		Console.WriteLine($"SUCCESS {FYVlJvrZT6} assertions");
		htFemEngine.WEvN5wLwsl7();
		m = htFemEngine.FemModel;
		m.MeshSize = 1.6;
		foreach (FemNode node in m.Nodes)
		{
			node.Fixed = new bool[6];
		}
		heGlcOr5kI("trace disconnected frame slab group", () =>
		{
			FemStaticSolver.zKmN8X7NgVl(m, m.JbBNWj5qtRG("UCOMBO1"));
		}, "Tìm phần tử");
		Near("trace beams", Enumerable.Count(m.I16NWZjLyMo, (FemModelIssue r) => r.Kind == "Dầm"), Enumerable.Count(m.Members, (FemMember v) => v.Beam != null));
		Near("trace columns", Enumerable.Count(m.I16NWZjLyMo, (FemModelIssue r) => r.Kind == "Cột"), Enumerable.Count(m.Members, (FemMember v) => v.Column != null));
		Near("trace slabs", Enumerable.Count(m.I16NWZjLyMo, (FemModelIssue r) => r.Kind == "Sàn/tấm"), m.Panels.Count);
		foreach (FemModelIssue item2 in m.I16NWZjLyMo)
		{
			if (item2.NodeNumber <= 0 || (m.Nodes[item2.NodeNumber - 1].P - new HtVec(item2.X, item2.Y, item2.Z)).Length > 1E-09)
			{
				throw new Exception("Incorrect diagnostic node coordinates");
			}
		}
		FYVlJvrZT6++;
		Console.WriteLine("PASS trace node coordinates");
		List<double> list = QuickModelGenerator.Tv0N1BWR2Ro("3*6.0");
		Near("parse spans count", list.Count, 3.0);
		Near("parse span len", list[0], 6.0);
		List<double> list2 = QuickModelGenerator.Tv0N1BWR2Ro("4.5, 2*5.0, 3.5");
		Near("parse mixed spans count", list2.Count, 4.0);
		Near("parse mixed span 1", list2[0], 4.5);
		Near("parse mixed span 2", list2[1], 5.0);
		Near("parse mixed span 3", list2[2], 5.0);
		Near("parse mixed span 4", list2[3], 3.5);
		List<double> list3 = QuickModelGenerator.ACRN1GaBLT9("3.6, 2*3.3", 3);
		Near("parse heights count", list3.Count, 3.0);
		Near("parse height 1", list3[0], 3.6);
		Near("parse height 2", list3[1], 3.3);
		Near("parse height 3", list3[2], 3.3);
		QuickModelSettings uyRQ9tNupuiVhqBu17Tg_ = QuickModelSettings.ABxN1HRrI2o(2);
		HtFemEngine htFemEngine2 = new HtFemEngine();
		htFemEngine2.zsWN5rFgs8X(uyRQ9tNupuiVhqBu17Tg_);
		Near("quick model levels", htFemEngine2.Levels.Count, 5.0);
		Near("quick model grids X", Enumerable.Count(htFemEngine2.Grids, (HtGridLine g) => g.Direction == "Y"), 4.0);
		Near("quick model grids Y", Enumerable.Count(htFemEngine2.Grids, (HtGridLine g) => g.Direction == "X"), 3.0);
		Near("quick model nodes", htFemEngine2.Nodes.Count, 60.0);
		Near("quick model columns", htFemEngine2.Columns.Count, 48.0);
		Near("quick model beams", htFemEngine2.Beams.Count, 68.0);
		Near("quick model slabs", htFemEngine2.Slabs.Count, 24.0);
		htFemEngine2.FemModel.MeshSize = 2.0;
		HtFemAnalysisRunner.tpmN8YRlftp(htFemEngine2, "UCOMBO1");
		Near("quick model force equilibrium", (htFemEngine2.FemModel.ydvNWQTuM4l + htFemEngine2.FemModel.jOcNW6uEPre).Length, 0.0, 0.0001);
		Near("quick model moment equilibrium", (htFemEngine2.FemModel.tKwNWrUhEei + htFemEngine2.FemModel.DlGNWXKOoS4).Length, 0.0, 0.001);
		HtBeam htBeam2 = htFemEngine2.Beams.FirstOrDefault((HtBeam b) => b.Story == 2 && b.Dir == "X" && b.SpanIdx == 1);
		if (htBeam2 != null)
		{
			if (!(htBeam2.Mmid > 0.0))
			{
				throw new Exception("Beam midspan moment should be positive");
			}
			FYVlJvrZT6++;
			Console.WriteLine($"PASS quick model beam moment Mmid={htBeam2.Mmid:F2} kNm");
		}
		QuickModelSettings quickModelSettings2 = new QuickModelSettings();
		quickModelSettings2.GridsX.Clear();
		quickModelSettings2.GridsX.Add(new QuickModelGridRow
		{
			Name = "1",
			Spacing = 0.0,
			Ordinate = 0.0
		});
		quickModelSettings2.GridsX.Add(new QuickModelGridRow
		{
			Name = "2",
			Spacing = 4.2,
			Ordinate = 0.0
		});
		quickModelSettings2.GridsX.Add(new QuickModelGridRow
		{
			Name = "3A",
			Spacing = 5.8,
			Ordinate = 0.0
		});
		quickModelSettings2.GridsX.Add(new QuickModelGridRow
		{
			Name = "4",
			Spacing = 6.5,
			Ordinate = 0.0
		});
		quickModelSettings2.WhpN1VPKwej();
		Near("custom grid x count", quickModelSettings2.GridsX.Count, 4.0);
		Near("custom grid x ordinate 3A", quickModelSettings2.GridsX[2].Ordinate, 10.0);
		Near("custom grid x ordinate 4", quickModelSettings2.GridsX[3].Ordinate, 16.5);
		quickModelSettings2.Stories.Clear();
		quickModelSettings2.Stories.Add(new QuickModelStoryRow
		{
			Name = "Base",
			Height = 0.0,
			Elevation = 0.0
		});
		quickModelSettings2.Stories.Add(new QuickModelStoryRow
		{
			Name = "Tầng Hầm",
			Height = 3.8,
			Elevation = 0.0
		});
		quickModelSettings2.Stories.Add(new QuickModelStoryRow
		{
			Name = "Tầng Lửng",
			Height = 2.8,
			Elevation = 0.0
		});
		quickModelSettings2.Stories.Add(new QuickModelStoryRow
		{
			Name = "Mái",
			Height = 3.4,
			Elevation = 0.0
		});
		quickModelSettings2.WhpN1VPKwej();
		Near("custom story count", quickModelSettings2.Stories.Count, 4.0);
		Near("custom story elevation Lung", quickModelSettings2.Stories[2].Elevation, 6.6);
		Near("custom story elevation Mai", quickModelSettings2.Stories[3].Elevation, 10.0);
		HtFemEngine htFemEngine3 = new HtFemEngine();
		htFemEngine3.zsWN5rFgs8X(quickModelSettings2);
		Near("custom engine levels", htFemEngine3.Levels.Count, 4.0);
		Near("custom engine level name 1", (htFemEngine3.Levels[1].Name == "Tầng Hầm") ? 1 : 0, 1.0);
		Near("custom engine level name 2", (htFemEngine3.Levels[2].Name == "Tầng Lửng") ? 1 : 0, 1.0);
		Near("custom engine grid name 3A", htFemEngine3.Grids.Any((HtGridLine g) => g.Name == "3A") ? 1 : 0, 1.0);
		htFemEngine3.FemModel.MeshSize = 2.0;
		HtFemAnalysisRunner.tpmN8YRlftp(htFemEngine3, "UCOMBO1");
		Near("custom model force equilibrium", (htFemEngine3.FemModel.ydvNWQTuM4l + htFemEngine3.FemModel.jOcNW6uEPre).Length, 0.0, 0.0001);
		Near("custom model moment equilibrium", (htFemEngine3.FemModel.tKwNWrUhEei + htFemEngine3.FemModel.DlGNWXKOoS4).Length, 0.0, 0.001);
		string text = EtabsE2kExporter.bNWNEqGAgcN(htFemEngine3);
		Near("e2k has program info", text.Contains("$ PROGRAM INFORMATION") ? 1 : 0, 1.0);
		Near("e2k has units", text.Contains("UNITS  \"KN\"  \"M\"  \"C\"") ? 1 : 0, 1.0);
		Near("e2k has story section", text.Contains("$ STORIES - STORY DATA") ? 1 : 0, 1.0);
		Near("e2k has custom story name", text.Contains("STORY  \"Tầng Hầm\"") ? 1 : 0, 1.0);
		Near("e2k has grid systems", text.Contains("$ GRID SYSTEMS") ? 1 : 0, 1.0);
		Near("e2k has grid line 3A", text.Contains("ID \"3A\"") ? 1 : 0, 1.0);
		Near("e2k has material properties", text.Contains("$ MATERIAL PROPERTIES") ? 1 : 0, 1.0);
		Near("e2k has frame sections", text.Contains("$ FRAME SECTIONS") ? 1 : 0, 1.0);
		Near("e2k has shell properties", text.Contains("$ SHELL PROPERTIES") ? 1 : 0, 1.0);
		Near("e2k has point coordinates", text.Contains("$ POINT COORDINATES") ? 1 : 0, 1.0);
		Near("e2k has point assignments", text.Contains("$ POINT ASSIGNMENTS") ? 1 : 0, 1.0);
		Near("e2k has line connectivities", text.Contains("$ LINE CONNECTIVITIES") ? 1 : 0, 1.0);
		Near("e2k has area connectivities", text.Contains("$ AREA CONNECTIVITIES") ? 1 : 0, 1.0);
		Near("e2k has load patterns", text.Contains("$ LOAD PATTERNS") ? 1 : 0, 1.0);
		Near("e2k has load combos", text.Contains("$ LOAD COMBINATIONS") ? 1 : 0, 1.0);
		Near("e2k has end of file", text.Contains("$ END OF FILE") ? 1 : 0, 1.0);
		JD1l3m7xLg();
		shklZu2TSo();
		yEolPwSf9A();
		Console.WriteLine($"SUCCESS {FYVlJvrZT6} assertions total");
	}

	internal static bool PRa9MmhI5VZMTuZGd58r()
	{
		return SBkGJPhI8D8pHMEYTJqi == null;
	}
}
