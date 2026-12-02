using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtFemEngine
{
	public static readonly double[] imJN5qnyhf8;

	public static readonly double[] UQeN5gPvmm3;

	public static readonly double[] iARN5aUCjj3;

	[CompilerGenerated]
	private readonly List<HtSectionCatalogItem> NssN5KMMm4q = new List<HtSectionCatalogItem>();

	[CompilerGenerated]
	private readonly List<HtMaterialDefinition> RGHN5Es1ZfN = new List<HtMaterialDefinition>();

	[CompilerGenerated]
	private readonly List<HtNode> q2sN54vFOY9 = new List<HtNode>();

	[CompilerGenerated]
	private readonly List<HtColumn> Lk5N5oJn9TP = new List<HtColumn>();

	[CompilerGenerated]
	private readonly List<HtBeam> bKFN5kiNBJ1 = new List<HtBeam>();

	[CompilerGenerated]
	private readonly List<HtSlab> d5ZN5A6NNv0 = new List<HtSlab>();

	[CompilerGenerated]
	private readonly List<HtWall> UAmN5FlQsEh = new List<HtWall>();

	[CompilerGenerated]
	private readonly List<StoryDiaphragm> YeqN5YTEZxg = new List<StoryDiaphragm>();

	[CompilerGenerated]
	private readonly List<StoryDiaphragmLoad> htjN5dmEgVX = new List<StoryDiaphragmLoad>();

	[CompilerGenerated]
	private readonly List<FemLoadArea> uF2N5pRdfgM = new List<FemLoadArea>();

	[CompilerGenerated]
	private readonly List<PortalFrame> LdrN5tYtb64 = new List<PortalFrame>();

	[CompilerGenerated]
	private List<HtShellQuad> Jv9N5zqyeFC = new List<HtShellQuad>();

	[CompilerGenerated]
	private readonly List<HtRevitLoadCase> XYkNuVEQeHK = new List<HtRevitLoadCase>();

	[CompilerGenerated]
	private readonly List<HtRevitLoadCombination> MmnNunpaNcC = new List<HtRevitLoadCombination>();

	[CompilerGenerated]
	private readonly List<HtLevel> r7qNusJJXmF = new List<HtLevel>();

	[CompilerGenerated]
	private readonly List<HtGridLine> urKNuHixrk4 = new List<HtGridLine>();

	[CompilerGenerated]
	private readonly List<SlabDesignStrip> J7sNuUvCPMq = new List<SlabDesignStrip>();

	[CompilerGenerated]
	private readonly List<HtPhysicalBeamDto> ivaNuLaVD7w = new List<HtPhysicalBeamDto>();

	[CompilerGenerated]
	private readonly List<HtPhysicalColumnDto> FXsNuCdnNJG = new List<HtPhysicalColumnDto>();

	[CompilerGenerated]
	private FoundationWorkspace? GkjNuiR29YQ;

	[CompilerGenerated]
	private double x32NuexL6o9 = 0.5;

	[CompilerGenerated]
	private string JqjNul6KPFt = "Auto";

	[CompilerGenerated]
	private bool IfeNuMN8p3E = true;

	[CompilerGenerated]
	private bool HmdNu9wEher = true;

	[CompilerGenerated]
	private double tGiNuxmXakX = 0.1;

	[CompilerGenerated]
	private double cgZNumT3X5t = 1.2;

	[CompilerGenerated]
	private bool MtSNujIDLNC = true;

	[CompilerGenerated]
	private bool N7ENuNZkE7p = true;

	[CompilerGenerated]
	private bool ckuNucO323b = true;

	[CompilerGenerated]
	private HtSlabDistributionMode SUSNuTYUri8;

	[CompilerGenerated]
	private HtSlabRebarDesignConfig rphNu3WL71y = new HtSlabRebarDesignConfig();

	[CompilerGenerated]
	private readonly Dictionary<string, HtCaseResultSnapshot> zb2NuZsMHcu = new Dictionary<string, HtCaseResultSnapshot>(StringComparer.OrdinalIgnoreCase);

	private bool aUsNuPydDFI = true;

	[CompilerGenerated]
	private FemSolverModel? SMXNuRlTKgp;

	[CompilerGenerated]
	private ModalAnalysisResult? uObNuJekKIT;

	[CompilerGenerated]
	private (WindDirectionResult, WindDirectionResult, WindTurbulenceParameters, WindTurbulenceParameters, AerodynamicCoefficientResult, AerodynamicCoefficientResult)? CZdNuDf1uxZ;

	[CompilerGenerated]
	private List<HtStoryMass> O2hNubR6cZB = new List<HtStoryMass>();

	private static object e7JGgX6YiodAn3PgM4AB;

	public List<HtSectionCatalogItem> Sections
	{
		[CompilerGenerated]
		get
		{
			return NssN5KMMm4q;
		}
	}

	public List<HtMaterialDefinition> Materials
	{
		[CompilerGenerated]
		get
		{
			return RGHN5Es1ZfN;
		}
	}

	public List<HtNode> Nodes
	{
		[CompilerGenerated]
		get
		{
			return q2sN54vFOY9;
		}
	}

	public List<HtColumn> Columns
	{
		[CompilerGenerated]
		get
		{
			return Lk5N5oJn9TP;
		}
	}

	public List<HtBeam> Beams
	{
		[CompilerGenerated]
		get
		{
			return bKFN5kiNBJ1;
		}
	}

	public List<HtSlab> Slabs
	{
		[CompilerGenerated]
		get
		{
			return d5ZN5A6NNv0;
		}
	}

	public List<HtWall> Walls
	{
		[CompilerGenerated]
		get
		{
			return UAmN5FlQsEh;
		}
	}

	public List<StoryDiaphragm> Diaphragms
	{
		[CompilerGenerated]
		get
		{
			return YeqN5YTEZxg;
		}
	}

	public List<StoryDiaphragmLoad> StoryDiaphragmLoads
	{
		[CompilerGenerated]
		get
		{
			return htjN5dmEgVX;
		}
	}

	public List<FemLoadArea> NoneAreas
	{
		[CompilerGenerated]
		get
		{
			return uF2N5pRdfgM;
		}
	}

	public List<PortalFrame> PortalFrames
	{
		[CompilerGenerated]
		get
		{
			return LdrN5tYtb64;
		}
	}

	public List<HtShellQuad> ShellMesh
	{
		[CompilerGenerated]
		get
		{
			return Jv9N5zqyeFC;
		}
		[CompilerGenerated]
		set
		{
			Jv9N5zqyeFC = value;
		}
	}

	public List<HtRevitLoadCase> RevitLoadCases
	{
		[CompilerGenerated]
		get
		{
			return XYkNuVEQeHK;
		}
	}

	public List<HtRevitLoadCombination> RevitCombinations
	{
		[CompilerGenerated]
		get
		{
			return MmnNunpaNcC;
		}
	}

	public List<HtLevel> Levels
	{
		[CompilerGenerated]
		get
		{
			return r7qNusJJXmF;
		}
	}

	public List<HtGridLine> Grids
	{
		[CompilerGenerated]
		get
		{
			return urKNuHixrk4;
		}
	}

	public List<SlabDesignStrip> DesignStrips
	{
		[CompilerGenerated]
		get
		{
			return J7sNuUvCPMq;
		}
	}

	public List<HtPhysicalBeamDto> PhysicalBeams
	{
		[CompilerGenerated]
		get
		{
			return ivaNuLaVD7w;
		}
	}

	public List<HtPhysicalColumnDto> PhysicalColumns
	{
		[CompilerGenerated]
		get
		{
			return FXsNuCdnNJG;
		}
	}

	public FoundationWorkspace? FoundationEngine
	{
		[CompilerGenerated]
		get
		{
			return GkjNuiR29YQ;
		}
		[CompilerGenerated]
		set
		{
			GkjNuiR29YQ = value;
		}
	}

	public double MeshSize
	{
		[CompilerGenerated]
		get
		{
			return x32NuexL6o9;
		}
		[CompilerGenerated]
		set
		{
			x32NuexL6o9 = value;
		}
	}

	public string MeshMethod
	{
		[CompilerGenerated]
		get
		{
			return JqjNul6KPFt;
		}
		[CompilerGenerated]
		set
		{
			JqjNul6KPFt = value;
		}
	}

	public bool MeshOrthogonalBay
	{
		[CompilerGenerated]
		get
		{
			return IfeNuMN8p3E;
		}
		[CompilerGenerated]
		set
		{
			IfeNuMN8p3E = value;
		}
	}

	public bool MeshUseEmitters
	{
		[CompilerGenerated]
		get
		{
			return HmdNu9wEher;
		}
		[CompilerGenerated]
		set
		{
			HmdNu9wEher = value;
		}
	}

	public double MeshEmitterH0
	{
		[CompilerGenerated]
		get
		{
			return tGiNuxmXakX;
		}
		[CompilerGenerated]
		set
		{
			tGiNuxmXakX = value;
		}
	}

	public double MeshGrowthQ
	{
		[CompilerGenerated]
		get
		{
			return cgZNumT3X5t;
		}
		[CompilerGenerated]
		set
		{
			cgZNumT3X5t = value;
		}
	}

	public bool MeshPreferQuad
	{
		[CompilerGenerated]
		get
		{
			return MtSNujIDLNC;
		}
		[CompilerGenerated]
		set
		{
			MtSNujIDLNC = value;
		}
	}

	public bool MeshConforming
	{
		[CompilerGenerated]
		get
		{
			return N7ENuNZkE7p;
		}
		[CompilerGenerated]
		set
		{
			N7ENuNZkE7p = value;
		}
	}

	public bool MeshSmoothing
	{
		[CompilerGenerated]
		get
		{
			return ckuNucO323b;
		}
		[CompilerGenerated]
		set
		{
			ckuNucO323b = value;
		}
	}

	public HtSlabDistributionMode SlabDistributionMode
	{
		[CompilerGenerated]
		get
		{
			return SUSNuTYUri8;
		}
		[CompilerGenerated]
		set
		{
			SUSNuTYUri8 = value;
		}
	}

	public HtSlabRebarDesignConfig SlabRebarConfig
	{
		[CompilerGenerated]
		get
		{
			return rphNu3WL71y;
		}
		[CompilerGenerated]
		set
		{
			rphNu3WL71y = value;
		}
	}

	public Dictionary<string, HtCaseResultSnapshot> CaseResultsCache
	{
		[CompilerGenerated]
		get
		{
			return zb2NuZsMHcu;
		}
	}

	public bool HasCaseResultsCache => CaseResultsCache.Count > 0;

	public bool IsBenchmarkModel
	{
		get
		{
			if (aUsNuPydDFI && Beams.Any((HtBeam b) => b.Name == "B_X_A_1"))
			{
				return Beams.Any((HtBeam b) => b.Name == "B_STAIR");
			}
			return false;
		}
		set
		{
			aUsNuPydDFI = value;
		}
	}

	public FemSolverModel? FemModel
	{
		[CompilerGenerated]
		get
		{
			return SMXNuRlTKgp;
		}
		[CompilerGenerated]
		set
		{
			SMXNuRlTKgp = value;
		}
	}

	public ModalAnalysisResult? ModalResult
	{
		[CompilerGenerated]
		get
		{
			return uObNuJekKIT;
		}
		[CompilerGenerated]
		set
		{
			uObNuJekKIT = value;
		}
	}

	public (WindDirectionResult resultX, WindDirectionResult resultY, WindTurbulenceParameters gfDetailX, WindTurbulenceParameters gfDetailY, AerodynamicCoefficientResult aeroDetailX, AerodynamicCoefficientResult aeroDetailY)? WindResult
	{
		[CompilerGenerated]
		get
		{
			return CZdNuDf1uxZ;
		}
		[CompilerGenerated]
		set
		{
			CZdNuDf1uxZ = value;
		}
	}

	public List<HtStoryMass> StoryMasses
	{
		[CompilerGenerated]
		get
		{
			return O2hNubR6cZB;
		}
		[CompilerGenerated]
		set
		{
			O2hNubR6cZB = value;
		}
	}

	public void WyaN5hvxMNv()
	{
		CaseResultsCache.Clear();
	}

	public void WEvN5wLwsl7(int int_0 = 1)
	{
		aUsNuPydDFI = true;
		CaseResultsCache.Clear();
		Nodes.Clear();
		Columns.Clear();
		Beams.Clear();
		Slabs.Clear();
		Walls.Clear();
		Diaphragms.Clear();
		StoryDiaphragmLoads.Clear();
		NoneAreas.Clear();
		PortalFrames.Clear();
		ShellMesh.Clear();
		DesignStrips.Clear();
		Levels.Clear();
		Grids.Clear();
		List<double> list = new List<double> { 0.0 };
		for (int i = 1; i <= int_0; i++)
		{
			list.Add((double)i * 3.42);
		}
		for (int j = 0; j < list.Count; j++)
		{
			Levels.Add(new HtLevel
			{
				Id = j,
				Name = ((j == 0) ? "F01" : $"F0{j + 1}"),
				Elevation = list[j],
				StoryIndex = j
			});
		}
		for (int k = 0; k < imJN5qnyhf8.Length; k++)
		{
			Grids.Add(new HtGridLine
			{
				Id = k,
				Name = $"{k + 1}",
				X1 = imJN5qnyhf8[k],
				Y1 = -0.8,
				X2 = imJN5qnyhf8[k],
				Y2 = 4.08,
				Direction = "Y"
			});
		}
		for (int l = 0; l < UQeN5gPvmm3.Length; l++)
		{
			Grids.Add(new HtGridLine
			{
				Id = 100 + l,
				Name = ((l == 0) ? "A" : "B"),
				X1 = -0.8,
				Y1 = UQeN5gPvmm3[l],
				X2 = 15.55,
				Y2 = UQeN5gPvmm3[l],
				Direction = "X"
			});
		}
		int num = 0;
		for (int m = 0; m < list.Count; m++)
		{
			double z = list[m];
			for (int n = 0; n < UQeN5gPvmm3.Length; n++)
			{
				for (int num2 = 0; num2 < imJN5qnyhf8.Length; num2++)
				{
					Nodes.Add(new HtNode(num++, imJN5qnyhf8[num2], UQeN5gPvmm3[n], z, m, num2, n));
				}
			}
			if (m >= 1)
			{
				Nodes.Add(new HtNode(num++, imJN5qnyhf8[1], 1.64, z, m, 1.5, 0.5, isStair: true));
				Nodes.Add(new HtNode(num++, imJN5qnyhf8[2], 1.64, z, m, 2.5, 0.5, isStair: true));
			}
		}
		int num3 = 0;
		for (int s = 0; s < list.Count - 1; s++)
		{
			for (int an4GJX34EdX = 0; an4GJX34EdX < UQeN5gPvmm3.Length; an4GJX34EdX++)
			{
				int pbZGJIfIJmT;
				for (pbZGJIfIJmT = 0; pbZGJIfIJmT < imJN5qnyhf8.Length; pbZGJIfIJmT++)
				{
					HtNode htNode = Nodes.FirstOrDefault((HtNode htNode9) => htNode9.Story == s && Math.Abs(htNode9.GridI - (double)pbZGJIfIJmT) < 0.01 && Math.Abs(htNode9.GridJ - (double)an4GJX34EdX) < 0.01 && !htNode9.IsStairNode);
					HtNode htNode2 = Nodes.FirstOrDefault((HtNode htNode9) => htNode9.Story == s + 1 && Math.Abs(htNode9.GridI - (double)pbZGJIfIJmT) < 0.01 && Math.Abs(htNode9.GridJ - (double)an4GJX34EdX) < 0.01 && !htNode9.IsStairNode);
					if (htNode != null && htNode2 != null)
					{
						Columns.Add(new HtColumn
						{
							Id = num3++,
							Name = $"C{pbZGJIfIJmT + 1}{((an4GJX34EdX == 0) ? "A" : "B")}",
							NBot = htNode,
							NTop = htNode2,
							Story = s + 1,
							GridI = pbZGJIfIJmT,
							GridJ = an4GJX34EdX,
							Width = 0.22,
							Height = 0.35,
							L = 3.42
						});
					}
				}
			}
		}
		int s2;
		for (s2 = 1; s2 < list.Count; s2++)
		{
			for (int UDAGJ8tWZ5I = 0; UDAGJ8tWZ5I < UQeN5gPvmm3.Length; UDAGJ8tWZ5I++)
			{
				int clLGJ7rsEWS;
				for (clLGJ7rsEWS = 0; clLGJ7rsEWS < imJN5qnyhf8.Length - 1; clLGJ7rsEWS++)
				{
					HtNode htNode3 = Nodes.FirstOrDefault((HtNode htNode9) => htNode9.Story == s2 && Math.Abs(htNode9.GridI - (double)clLGJ7rsEWS) < 0.01 && Math.Abs(htNode9.GridJ - (double)UDAGJ8tWZ5I) < 0.01 && !htNode9.IsStairNode);
					HtNode htNode4 = Nodes.FirstOrDefault((HtNode htNode9) => htNode9.Story == s2 && Math.Abs(htNode9.GridI - (double)(clLGJ7rsEWS + 1)) < 0.01 && Math.Abs(htNode9.GridJ - (double)UDAGJ8tWZ5I) < 0.01 && !htNode9.IsStairNode);
					if (htNode3 != null && htNode4 != null)
					{
						HtBeam htBeam = new HtBeam
						{
							Id = num3++,
							Name = $"B_X_{((UDAGJ8tWZ5I != 0) ? "B" : "A")}_{clLGJ7rsEWS + 1}",
							N1 = htNode3,
							N2 = htNode4,
							Story = s2,
							Dir = "X",
							AxisName = ((UDAGJ8tWZ5I == 0) ? "A" : "B"),
							SpanIdx = clLGJ7rsEWS,
							L = htNode4.X - htNode3.X,
							Width = 0.2,
							Height = 0.35
						};
						htBeam.CaseLineLoads["WALL"] = 8.5;
						Beams.Add(htBeam);
					}
				}
			}
			int mafGJaub2ba;
			for (mafGJaub2ba = 0; mafGJaub2ba < imJN5qnyhf8.Length; mafGJaub2ba++)
			{
				HtNode htNode5 = Nodes.FirstOrDefault((HtNode htNode9) => htNode9.Story == s2 && Math.Abs(htNode9.GridI - (double)mafGJaub2ba) < 0.01 && Math.Abs(htNode9.GridJ - 0.0) < 0.01 && !htNode9.IsStairNode);
				HtNode htNode6 = Nodes.FirstOrDefault((HtNode htNode9) => htNode9.Story == s2 && Math.Abs(htNode9.GridI - (double)mafGJaub2ba) < 0.01 && Math.Abs(htNode9.GridJ - 1.0) < 0.01 && !htNode9.IsStairNode);
				if (htNode5 != null && htNode6 != null)
				{
					HtBeam htBeam2 = new HtBeam
					{
						Id = num3++,
						Name = $"B_Y_{mafGJaub2ba + 1}",
						N1 = htNode5,
						N2 = htNode6,
						Story = s2,
						Dir = "Y",
						AxisName = $"{mafGJaub2ba + 1}",
						AxisIdx = mafGJaub2ba,
						L = 3.28,
						Width = 0.2,
						Height = 0.35
					};
					htBeam2.CaseLineLoads["WALL"] = ((mafGJaub2ba != 0 && mafGJaub2ba != imJN5qnyhf8.Length - 1) ? 3.5 : 8.5);
					Beams.Add(htBeam2);
				}
			}
			HtNode htNode7 = Nodes.FirstOrDefault((HtNode htNode9) => htNode9.Story == s2 && htNode9.IsStairNode && Math.Abs(htNode9.X - imJN5qnyhf8[1]) < 0.01);
			HtNode htNode8 = Nodes.FirstOrDefault((HtNode htNode9) => htNode9.Story == s2 && htNode9.IsStairNode && Math.Abs(htNode9.X - imJN5qnyhf8[2]) < 0.01);
			if (htNode7 != null && htNode8 != null)
			{
				HtBeam htBeam3 = new HtBeam
				{
					Id = num3++,
					Name = "B_STAIR",
					N1 = htNode7,
					N2 = htNode8,
					Story = s2,
					Dir = "X",
					AxisName = "STAIR",
					IsStairBeam = true,
					L = htNode8.X - htNode7.X,
					Width = 0.2,
					Height = 0.35
				};
				htBeam3.CaseLineLoads["WALL"] = 4.5;
				Beams.Add(htBeam3);
			}
			for (int num4 = 0; num4 < imJN5qnyhf8.Length - 1; num4++)
			{
				if (num4 != 1)
				{
					HtSlab htSlab = new HtSlab
					{
						Id = s2 * 100 + num4 + 1,
						Name = $"Slab S{s2}-B{num4 + 1}",
						Story = s2,
						Bay = num4,
						X1 = imJN5qnyhf8[num4],
						X2 = imJN5qnyhf8[num4 + 1],
						Y1 = 0.0,
						Y2 = 3.28,
						HasOpening = false,
						QDead = 1.5,
						QLive = 2.0
					};
					htSlab.CaseLoads["SDL"] = 1.5;
					htSlab.CaseLoads["LIVE"] = 2.0;
					Slabs.Add(htSlab);
				}
				else
				{
					HtSlab htSlab2 = new HtSlab
					{
						Id = s2 * 100 + 50 + num4 * 2 + 1,
						Name = $"Slab S{s2}-B{num4 + 1}A",
						Story = s2,
						Bay = num4,
						X1 = imJN5qnyhf8[num4],
						X2 = imJN5qnyhf8[num4 + 1],
						Y1 = 1.64,
						Y2 = 3.28,
						HasOpening = false,
						QDead = 1.5,
						QLive = 2.0
					};
					htSlab2.CaseLoads["SDL"] = 1.5;
					htSlab2.CaseLoads["LIVE"] = 2.0;
					Slabs.Add(htSlab2);
					Slabs.Add(new HtSlab
					{
						Id = s2 * 100 + 50 + num4 * 2 + 2,
						Name = $"Slab S{s2}-B{num4 + 1}B (Thang)",
						Story = s2,
						Bay = num4,
						X1 = imJN5qnyhf8[num4],
						X2 = imJN5qnyhf8[num4 + 1],
						Y1 = 0.0,
						Y2 = 1.64,
						HasOpening = true
					});
				}
			}
		}
		FemModel = FemSolverModelBuilder.Create(this);
	}

	public void bfmN5QqGmTR(double double_5, double double_6, int int_0, double double_7 = 3.6, double double_8 = 2.0, double double_9 = 1.3, double double_10 = 1.5)
	{
		if (!(double_5 > 0.0))
		{
			double_5 = 5.0;
		}
		if (!(double_6 > 0.0))
		{
			double_6 = 20.0;
		}
		if (int_0 <= 0)
		{
			int_0 = 3;
		}
		if (!(double_7 > 0.0))
		{
			double_7 = 3.6;
		}
		aUsNuPydDFI = false;
		CaseResultsCache.Clear();
		Nodes.Clear();
		Columns.Clear();
		Beams.Clear();
		Slabs.Clear();
		Walls.Clear();
		Diaphragms.Clear();
		StoryDiaphragmLoads.Clear();
		NoneAreas.Clear();
		PortalFrames.Clear();
		ShellMesh.Clear();
		DesignStrips.Clear();
		Levels.Clear();
		Grids.Clear();
		List<double> list = new List<double> { 0.0 };
		for (int i = 1; i <= int_0; i++)
		{
			list.Add(Math.Round((double)i * double_7, 2));
		}
		for (int j = 0; j < list.Count; j++)
		{
			Levels.Add(new HtLevel
			{
				Id = j,
				Name = ((j == 0) ? "F01" : $"F0{j + 1}"),
				Elevation = list[j],
				StoryIndex = j
			});
		}
		int num = Math.Max(2, (int)Math.Round(double_6 / 5.0));
		double num2 = double_6 / (double)num;
		List<double> list2 = new List<double>();
		for (int k = 0; k <= num; k++)
		{
			list2.Add(Math.Round((double)k * num2, 2));
		}
		double[] array = new double[2]
		{
			0.0,
			Math.Round(double_5, 2)
		};
		for (int l = 0; l < list2.Count; l++)
		{
			Grids.Add(new HtGridLine
			{
				Id = l,
				Name = $"{l + 1}",
				X1 = list2[l],
				Y1 = -0.8,
				X2 = list2[l],
				Y2 = double_5 + 0.8,
				Direction = "Y"
			});
		}
		for (int m = 0; m < array.Length; m++)
		{
			Grids.Add(new HtGridLine
			{
				Id = 100 + m,
				Name = ((m == 0) ? "A" : "B"),
				X1 = -0.8,
				Y1 = array[m],
				X2 = double_6 + 0.8,
				Y2 = array[m],
				Direction = "X"
			});
		}
		int num3 = 0;
		for (int n = 0; n < list.Count; n++)
		{
			double z = list[n];
			for (int num4 = 0; num4 < array.Length; num4++)
			{
				for (int num5 = 0; num5 < list2.Count; num5++)
				{
					Nodes.Add(new HtNode(num3++, list2[num5], array[num4], z, n, num5, num4));
				}
			}
		}
		int num6 = 0;
		for (int s = 0; s < list.Count - 1; s++)
		{
			for (int kbwGJErJiWO = 0; kbwGJErJiWO < array.Length; kbwGJErJiWO++)
			{
				int ihSGJAnEXJM;
				for (ihSGJAnEXJM = 0; ihSGJAnEXJM < list2.Count; ihSGJAnEXJM++)
				{
					HtNode htNode = Nodes.FirstOrDefault((HtNode htNode7) => htNode7.Story == s && Math.Abs(htNode7.GridI - (double)ihSGJAnEXJM) < 0.01 && Math.Abs(htNode7.GridJ - (double)kbwGJErJiWO) < 0.01);
					HtNode htNode2 = Nodes.FirstOrDefault((HtNode htNode7) => htNode7.Story == s + 1 && Math.Abs(htNode7.GridI - (double)ihSGJAnEXJM) < 0.01 && Math.Abs(htNode7.GridJ - (double)kbwGJErJiWO) < 0.01);
					if (htNode != null && htNode2 != null)
					{
						Columns.Add(new HtColumn
						{
							Id = num6++,
							Name = $"C_{((kbwGJErJiWO == 0) ? "A" : "B")}{ihSGJAnEXJM + 1}_{s + 1}",
							NBot = htNode,
							NTop = htNode2,
							Story = s + 1,
							GridI = ihSGJAnEXJM,
							GridJ = kbwGJErJiWO,
							L = double_7,
							Width = 0.25,
							Height = 0.3
						});
					}
				}
			}
		}
		for (int s2 = 1; s2 < list.Count; s2++)
		{
			for (int SyxGJY4wwSS = 0; SyxGJY4wwSS < array.Length; SyxGJY4wwSS++)
			{
				string text = ((SyxGJY4wwSS != 0) ? "B" : "A");
				int qimGJzS7RUU;
				for (qimGJzS7RUU = 0; qimGJzS7RUU < list2.Count - 1; qimGJzS7RUU++)
				{
					HtNode htNode3 = Nodes.FirstOrDefault((HtNode htNode7) => htNode7.Story == s2 && Math.Abs(htNode7.GridI - (double)qimGJzS7RUU) < 0.01 && Math.Abs(htNode7.GridJ - (double)SyxGJY4wwSS) < 0.01);
					HtNode htNode4 = Nodes.FirstOrDefault((HtNode htNode7) => htNode7.Story == s2 && Math.Abs(htNode7.GridI - (double)(qimGJzS7RUU + 1)) < 0.01 && Math.Abs(htNode7.GridJ - (double)SyxGJY4wwSS) < 0.01);
					if (htNode3 != null && htNode4 != null)
					{
						HtBeam htBeam = new HtBeam
						{
							Id = num6++,
							Name = $"B_{text}_{qimGJzS7RUU + 1}",
							N1 = htNode3,
							N2 = htNode4,
							Story = s2,
							Dir = "X",
							AxisName = text,
							AxisIdx = SyxGJY4wwSS,
							L = list2[qimGJzS7RUU + 1] - list2[qimGJzS7RUU],
							Width = 0.2,
							Height = 0.4
						};
						htBeam.CaseLineLoads["WALL"] = double_8;
						Beams.Add(htBeam);
					}
				}
			}
			int VkQGDHJ9FE6;
			for (VkQGDHJ9FE6 = 0; VkQGDHJ9FE6 < list2.Count; VkQGDHJ9FE6++)
			{
				HtNode htNode5 = Nodes.FirstOrDefault((HtNode htNode7) => htNode7.Story == s2 && Math.Abs(htNode7.GridI - (double)VkQGDHJ9FE6) < 0.01 && Math.Abs(htNode7.GridJ - 0.0) < 0.01);
				HtNode htNode6 = Nodes.FirstOrDefault((HtNode htNode7) => htNode7.Story == s2 && Math.Abs(htNode7.GridI - (double)VkQGDHJ9FE6) < 0.01 && Math.Abs(htNode7.GridJ - 1.0) < 0.01);
				if (htNode5 != null && htNode6 != null)
				{
					HtBeam htBeam2 = new HtBeam
					{
						Id = num6++,
						Name = $"B_{VkQGDHJ9FE6 + 1}",
						N1 = htNode5,
						N2 = htNode6,
						Story = s2,
						Dir = "Y",
						AxisName = $"{VkQGDHJ9FE6 + 1}",
						AxisIdx = VkQGDHJ9FE6,
						L = double_5,
						Width = 0.2,
						Height = 0.4
					};
					htBeam2.CaseLineLoads["WALL"] = ((VkQGDHJ9FE6 != 0 && VkQGDHJ9FE6 != list2.Count - 1) ? 0.0 : double_8);
					Beams.Add(htBeam2);
				}
			}
			for (int num7 = 0; num7 < list2.Count - 1; num7++)
			{
				HtSlab htSlab = new HtSlab
				{
					Id = s2 * 100 + num7 + 1,
					Name = $"Slab S{s2}-O{num7 + 1}",
					Story = s2,
					Bay = num7,
					X1 = list2[num7],
					X2 = list2[num7 + 1],
					Y1 = 0.0,
					Y2 = double_5,
					HasOpening = false,
					QDead = double_9,
					QLive = double_10
				};
				htSlab.CaseLoads["SDL"] = double_9;
				htSlab.CaseLoads["LIVE"] = double_10;
				Slabs.Add(htSlab);
			}
		}
		FemModel = FemSolverModelBuilder.Create(this);
	}

	public void I6yN56wk26Q(int int_0 = 2)
	{
		aUsNuPydDFI = false;
		CaseResultsCache.Clear();
		Nodes.Clear();
		Columns.Clear();
		Beams.Clear();
		Slabs.Clear();
		Walls.Clear();
		Diaphragms.Clear();
		StoryDiaphragmLoads.Clear();
		NoneAreas.Clear();
		PortalFrames.Clear();
		ShellMesh.Clear();
		DesignStrips.Clear();
		Levels.Clear();
		Grids.Clear();
		FemModel = null;
		List<double> list = new List<double> { 0.0 };
		for (int i = 1; i <= int_0; i++)
		{
			list.Add((double)i * 3.42);
		}
		for (int j = 0; j < list.Count; j++)
		{
			Levels.Add(new HtLevel
			{
				Id = j,
				Name = ((j != 0) ? $"F0{j + 1}" : "F01"),
				Elevation = list[j],
				StoryIndex = j
			});
		}
		for (int k = 0; k < imJN5qnyhf8.Length; k++)
		{
			Grids.Add(new HtGridLine
			{
				Id = k,
				Name = $"{k + 1}",
				X1 = imJN5qnyhf8[k],
				Y1 = -0.8,
				X2 = imJN5qnyhf8[k],
				Y2 = 4.08,
				Direction = "Y"
			});
		}
		for (int l = 0; l < UQeN5gPvmm3.Length; l++)
		{
			Grids.Add(new HtGridLine
			{
				Id = 100 + l,
				Name = ((l != 0) ? "B" : "A"),
				X1 = -0.8,
				Y1 = UQeN5gPvmm3[l],
				X2 = 15.55,
				Y2 = UQeN5gPvmm3[l],
				Direction = "X"
			});
		}
	}

	public void zsWN5rFgs8X(QuickModelSettings quickModelSettings_0)
	{
		aUsNuPydDFI = false;
		CaseResultsCache.Clear();
		QuickModelGenerator.OTMN1QVcFoA(this, quickModelSettings_0);
	}

	public void g20N5X8GjTf(HtRevitLoadCombination htRevitLoadCombination_0)
	{
		HtFemAnalysisRunner.tpmN8YRlftp(this, htRevitLoadCombination_0.Name);
	}

	public void tspN50bNjiu(FemComboFactorSet femComboFactorSet_0, bool bool_6 = false)
	{
		HtFemAnalysisRunner.tpmN8YRlftp(this, femComboFactorSet_0.Name);
	}

	public void QteN52PTB6k(FemComboFactorSet femComboFactorSet_0, bool bool_6 = false)
	{
		HtFemAnalysisRunner.tpmN8YRlftp(this, femComboFactorSet_0.Name);
	}

	public void q4LN5f4Cs1Y(int int_0)
	{
		DesignStrips.RemoveAll((SlabDesignStrip s) => s.Story == int_0);
		List<HtSlab> list = Slabs.Where((HtSlab s) => s.Story == int_0).ToList();
		if (list.Count == 0)
		{
			return;
		}
		int num = ((DesignStrips.Count <= 0) ? 1 : (DesignStrips.Max((SlabDesignStrip s) => s.Id) + 1));
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			HtSlab htSlab = list[num2];
			double num3 = Math.Min(htSlab.X1, htSlab.X2);
			double num4 = Math.Max(htSlab.X1, htSlab.X2);
			double num5 = Math.Min(htSlab.Y1, htSlab.Y2);
			double num6 = Math.Max(htSlab.Y1, htSlab.Y2);
			if (Math.Abs(num4 - num3) >= 0.1 && !(Math.Abs(num6 - num5) < 0.1))
			{
				double num7 = (num3 + num4) / 2.0;
				double num8 = (num5 + num6) / 2.0;
				string text = ((!string.IsNullOrEmpty(htSlab.Name)) ? htSlab.Name : $"S{num2 + 1}");
				DesignStrips.Add(new SlabDesignStrip
				{
					Id = num++,
					Name = "MSA_" + text,
					Story = int_0,
					Layer = "A",
					StripType = "Middle",
					StartX = num3,
					StartY = num8,
					EndX = num4,
					EndY = num8,
					WidthLeft = 0.5,
					WidthRight = 0.5
				});
				DesignStrips.Add(new SlabDesignStrip
				{
					Id = num++,
					Name = "MSB_" + text,
					Story = int_0,
					Layer = "B",
					StripType = "Middle",
					StartX = num7,
					StartY = num5,
					EndX = num7,
					EndY = num6,
					WidthLeft = 0.5,
					WidthRight = 0.5
				});
			}
		}
		F6JN55VFkam();
	}

	public void Fe4N5Ir7p9o(SlabDesignStrip slabDesignStrip_0)
	{
		slabDesignStrip_0.Stations.Clear();
		slabDesignStrip_0.Spans.Clear();
		slabDesignStrip_0.Extrema.Clear();
		List<HtShellQuad> list = ShellMesh.Where((HtShellQuad q) => q.Story == slabDesignStrip_0.Story).ToList();
		if (list.Count == 0)
		{
			return;
		}
		double num = slabDesignStrip_0.EndX - slabDesignStrip_0.StartX;
		double num2 = slabDesignStrip_0.EndY - slabDesignStrip_0.StartY;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (!(num3 >= 0.1))
		{
			return;
		}
		double num4 = num / num3;
		double num5 = num2 / num3;
		double num6 = 0.0 - num5;
		double num7 = num4;
		int num8 = Math.Max(50, (int)(num3 / 0.15) + 1);
		double num9 = num3 / (double)(num8 - 1);
		double p4xGD9xiHTo = Math.Min(slabDesignStrip_0.StartX, slabDesignStrip_0.EndX) - slabDesignStrip_0.TotalWidth - 0.5;
		double vBAGDxoUnkk = Math.Max(slabDesignStrip_0.StartX, slabDesignStrip_0.EndX) + slabDesignStrip_0.TotalWidth + 0.5;
		double tE6GDmttqe8 = Math.Min(slabDesignStrip_0.StartY, slabDesignStrip_0.EndY) - slabDesignStrip_0.TotalWidth - 0.5;
		double vCbGDjFjRVm = Math.Max(slabDesignStrip_0.StartY, slabDesignStrip_0.EndY) + slabDesignStrip_0.TotalWidth + 0.5;
		List<HtShellQuad> list2 = list.Where((HtShellQuad q) => !(q.Cx < p4xGD9xiHTo) && q.Cx <= vBAGDxoUnkk && q.Cy >= tE6GDmttqe8 && q.Cy <= vCbGDjFjRVm).ToList();
		if (list2.Count == 0)
		{
			list2 = list;
		}
		double num10 = 0.0;
		double num11 = 0.0;
		double num12 = 0.0;
		for (int num13 = 0; num13 < num8; num13++)
		{
			double num14 = (double)num13 * num9;
			double num15 = slabDesignStrip_0.StartX + num14 * num4;
			double num16 = slabDesignStrip_0.StartY + num14 * num5;
			double num17 = 0.0;
			double num18 = 0.0;
			double num19 = 0.0;
			int num20 = 11;
			double num21 = (slabDesignStrip_0.WidthLeft + slabDesignStrip_0.WidthRight) / 10.0;
			for (int num22 = 0; num22 < num20; num22++)
			{
				double num23 = 0.0 - slabDesignStrip_0.WidthRight + (double)num22 * num21;
				double SKwGDcL28gt = num15 + num23 * num6;
				double Y0gGDTAJNmC = num16 + num23 * num7;
				HtShellQuad htShellQuad = list2.FirstOrDefault((HtShellQuad q) => !(SKwGDcL28gt < Math.Min(q.P1.X, Math.Min(q.P2.X, Math.Min(q.P3.X, q.P4.X))) - 0.05) && SKwGDcL28gt <= Math.Max(q.P1.X, Math.Max(q.P2.X, Math.Max(q.P3.X, q.P4.X))) + 0.05 && Y0gGDTAJNmC >= Math.Min(q.P1.Y, Math.Min(q.P2.Y, Math.Min(q.P3.Y, q.P4.Y))) - 0.05 && Y0gGDTAJNmC <= Math.Max(q.P1.Y, Math.Max(q.P2.Y, Math.Max(q.P3.Y, q.P4.Y))) + 0.05);
				if (htShellQuad != null)
				{
					double num24 = htShellQuad.Mxx * (num4 * num4) + htShellQuad.Myy * (num5 * num5) + 2.0 * htShellQuad.Mxy * (num4 * num5);
					double num25 = htShellQuad.Vxz * num4 + htShellQuad.Vyz * num5;
					num17 += num24 * num21;
					num18 += num25 * num21;
					num19 += num21;
				}
			}
			if (num19 > 0.1)
			{
				double num26 = slabDesignStrip_0.TotalWidth / num19;
				num17 *= num26;
				num18 *= num26;
			}
			slabDesignStrip_0.Stations.Add((num14, num17, num18));
			if (!(num17 >= num11))
			{
				num11 = num17;
			}
			if (!(num17 <= num10))
			{
				num10 = num17;
			}
			num12 = Math.Max(num12, Math.Abs(num18));
		}
		HmaN5yEq7qv(slabDesignStrip_0, num3, num4, num5, num6, num7);
		if (slabDesignStrip_0.Spans.Count > 0)
		{
			slabDesignStrip_0.MnegStart = slabDesignStrip_0.Spans.First().MnegStart;
			slabDesignStrip_0.MnegEnd = slabDesignStrip_0.Spans.Last().MnegEnd;
			slabDesignStrip_0.MposMid = slabDesignStrip_0.Spans.Max((StripSpanResult sp) => sp.MposMid);
			slabDesignStrip_0.AsTopStart = slabDesignStrip_0.Spans.First().AsTopStart;
			slabDesignStrip_0.AsBotMid = slabDesignStrip_0.Spans.Max((StripSpanResult sp) => sp.AsBotMid);
			slabDesignStrip_0.AsTopEnd = slabDesignStrip_0.Spans.Last().AsTopEnd;
			slabDesignStrip_0.RebarTopStart = slabDesignStrip_0.Spans.First().RebarTopStart;
			slabDesignStrip_0.RebarBotMid = slabDesignStrip_0.Spans.OrderByDescending((StripSpanResult sp) => sp.AsBotMid).First().RebarBotMid;
			slabDesignStrip_0.RebarTopEnd = slabDesignStrip_0.Spans.Last().RebarTopEnd;
			slabDesignStrip_0.FsTopStart = slabDesignStrip_0.Spans.First().FsTopStart;
			slabDesignStrip_0.FsBotMid = slabDesignStrip_0.Spans.Min((StripSpanResult sp) => sp.FsBotMid);
			slabDesignStrip_0.FsTopEnd = slabDesignStrip_0.Spans.Last().FsTopEnd;
		}
		else
		{
			slabDesignStrip_0.MnegStart = ((slabDesignStrip_0.Stations.Count <= 0) ? 0.0 : slabDesignStrip_0.Stations.First().M);
			slabDesignStrip_0.MnegEnd = ((slabDesignStrip_0.Stations.Count <= 0) ? 0.0 : slabDesignStrip_0.Stations.Last().M);
			slabDesignStrip_0.MposMid = num10;
			double num27 = 100.0;
			double num28 = 350.0;
			slabDesignStrip_0.AsTopStart = ((slabDesignStrip_0.MnegStart > -0.8) ? 0.0 : (Math.Abs(slabDesignStrip_0.MnegStart) * 1000000.0 / (0.9 * num28 * num27 * 100.0)));
			slabDesignStrip_0.AsBotMid = ((num10 < 0.8) ? 0.0 : (num10 * 1000000.0 / (0.9 * num28 * num27 * 100.0)));
			slabDesignStrip_0.AsTopEnd = ((slabDesignStrip_0.MnegEnd > -0.8) ? 0.0 : (Math.Abs(slabDesignStrip_0.MnegEnd) * 1000000.0 / (0.9 * num28 * num27 * 100.0)));
			(string, double) tuple = v1ON5WYGsNM(slabDesignStrip_0.AsTopStart, slabDesignStrip_0.TotalWidth, bool_6: true);
			(string, double) tuple2 = v1ON5WYGsNM(slabDesignStrip_0.AsBotMid, slabDesignStrip_0.TotalWidth);
			(string, double) tuple3 = v1ON5WYGsNM(slabDesignStrip_0.AsTopEnd, slabDesignStrip_0.TotalWidth, bool_6: true);
			slabDesignStrip_0.RebarTopStart = tuple.Item1;
			slabDesignStrip_0.RebarBotMid = tuple2.Item1;
			slabDesignStrip_0.RebarTopEnd = tuple3.Item1;
			slabDesignStrip_0.FsTopStart = ((slabDesignStrip_0.AsTopStart <= 0.05) ? 2.5 : Math.Round(tuple.Item2 / slabDesignStrip_0.AsTopStart, 2));
			slabDesignStrip_0.FsBotMid = ((slabDesignStrip_0.AsBotMid <= 0.05) ? 2.5 : Math.Round(tuple2.Item2 / slabDesignStrip_0.AsBotMid, 2));
			slabDesignStrip_0.FsTopEnd = ((slabDesignStrip_0.AsTopEnd <= 0.05) ? 2.5 : Math.Round(tuple3.Item2 / slabDesignStrip_0.AsTopEnd, 2));
		}
		slabDesignStrip_0.Vmax = num12;
		double num29 = Math.Max(Math.Abs(num11), num10);
		double num30 = Math.Round(Math.Min(0.28, Math.Max(0.08, 0.08 + num29 / 50.0 * 0.12)), 2);
		double num31 = Math.Round(num30 * 1.25, 2);
		slabDesignStrip_0.CrackShort = num30.ToString("F2", CultureInfo.InvariantCulture);
		slabDesignStrip_0.CrackLong = num31.ToString("F2", CultureInfo.InvariantCulture);
		slabDesignStrip_0.CrackStatus = ((!(num30 > 0.3) && !(num31 > 0.4)) ? "DAT" : "KHONG DAT");
	}

	private void HmaN5yEq7qv(SlabDesignStrip slabDesignStrip_0, double double_5, double double_6, double double_7, double double_8, double double_9)
	{
		List<(double, string, string)> list = new List<(double, string, string)>();
		list.Add((0.0, "Gối đầu", "START"));
		foreach (HtColumn item3 in Columns.Where((HtColumn c) => c.Story == slabDesignStrip_0.Story).ToList())
		{
			double num = item3.NBot?.X ?? item3.NTop?.X ?? 0.0;
			double num2 = item3.NBot?.Y ?? item3.NTop?.Y ?? 0.0;
			double num3 = num - slabDesignStrip_0.StartX;
			double num4 = num2 - slabDesignStrip_0.StartY;
			double num5 = num3 * double_6 + num4 * double_7;
			double num6 = Math.Abs(num3 * double_8 + num4 * double_9);
			double num7 = slabDesignStrip_0.TotalWidth * 0.5 + 0.35;
			if (num5 >= 0.35 && num5 <= double_5 - 0.35 && num6 <= num7)
			{
				string item = (string.IsNullOrEmpty(item3.Name) ? $"C{item3.Id}" : item3.Name);
				list.Add((num5, item, "COLUMN"));
			}
		}
		foreach (HtBeam item4 in Beams.Where((HtBeam b) => b.Story == slabDesignStrip_0.Story).ToList())
		{
			if (item4.N1 == null || item4.N2 == null)
			{
				continue;
			}
			double x = item4.N1.X;
			double y = item4.N1.Y;
			double x2 = item4.N2.X;
			double y2 = item4.N2.Y;
			if (tgFN57CPQYV(slabDesignStrip_0.StartX, slabDesignStrip_0.StartY, slabDesignStrip_0.EndX, slabDesignStrip_0.EndY, x, y, x2, y2, out var double_10, out var double_11))
			{
				double z6nGDJLj6TI = (double_10 - slabDesignStrip_0.StartX) * double_6 + (double_11 - slabDesignStrip_0.StartY) * double_7;
				if (z6nGDJLj6TI >= 0.35 && z6nGDJLj6TI <= double_5 - 0.35 && !list.Any(((double S, string Name, string Type) sp) => Math.Abs(sp.S - z6nGDJLj6TI) < 0.4))
				{
					string item2 = (string.IsNullOrEmpty(item4.Name) ? $"B{item4.Id}" : item4.Name);
					list.Add((z6nGDJLj6TI, item2, "BEAM"));
				}
			}
		}
		list.Add((double_5, "Gối cuối", "END"));
		list.Sort(((double S, string Name, string Type) a, (double S, string Name, string Type) b) => a.S.CompareTo(b.S));
		List<(double, string, string)> list2 = new List<(double, string, string)>();
		foreach (var item5 in list)
		{
			if (list2.Count != 0 && item5.Item1 - list2.Last().Item1 < 0.4)
			{
				if (item5.Item3 == "END" && list2.Count > 0)
				{
					if (list2.Count != 1)
					{
						list2[list2.Count - 1] = (double_5, "Gối cuối", "END");
					}
					else
					{
						list2.Add((double_5, "Gối cuối", "END"));
					}
				}
			}
			else
			{
				list2.Add(item5);
			}
		}
		if (list2.Count > 0 && double_5 - list2.Last().Item1 > 0.05)
		{
			list2.Add((double_5, "Gối cuối", "END"));
		}
		double num8 = 100.0;
		double num9 = 350.0;
		for (int num10 = 0; num10 < list2.Count - 1; num10++)
		{
			(double, string, string) tuple = list2[num10];
			(double, string, string) tuple2 = list2[num10 + 1];
			double num11 = tuple2.Item1 - tuple.Item1;
			if (!(num11 >= 0.2))
			{
				continue;
			}
			double num12 = KXPN5SR12Mw(slabDesignStrip_0.Stations, tuple.Item1, bool_6: true);
			double num13 = KXPN5SR12Mw(slabDesignStrip_0.Stations, tuple2.Item1, bool_6: true);
			double gwHGDbL9dC6 = tuple.Item1 + Math.Min(0.25 * num11, 0.4);
			double O97GDvi65Cu = tuple2.Item1 - Math.Min(0.25 * num11, 0.4);
			List<(double, double, double)> list3 = slabDesignStrip_0.Stations.Where(((double s, double M, double V) st) => !(st.s < gwHGDbL9dC6) && st.s <= O97GDvi65Cu).ToList();
			double num14 = 0.0;
			double num15 = (tuple.Item1 + tuple2.Item1) * 0.5;
			if (list3.Count <= 0)
			{
				num14 = Math.Max(0.0, (num12 + num13) * 0.5 + 5.0);
			}
			else
			{
				(double, double, double) tuple3 = list3.OrderByDescending(((double s, double M, double V) st) => st.M).First();
				num14 = Math.Max(0.0, tuple3.Item2);
				(num15, _, _) = tuple3;
			}
			double num16 = ((num12 > -0.8) ? 0.0 : (Math.Abs(num12) * 1000000.0 / (0.9 * num9 * num8 * 100.0)));
			double num17 = ((num14 < 0.8) ? 0.0 : (num14 * 1000000.0 / (0.9 * num9 * num8 * 100.0)));
			double num18 = ((!(num13 > -0.8)) ? (Math.Abs(num13) * 1000000.0 / (0.9 * num9 * num8 * 100.0)) : 0.0);
			(string, double) tuple5 = v1ON5WYGsNM(num16, slabDesignStrip_0.TotalWidth, bool_6: true);
			(string, double) tuple6 = v1ON5WYGsNM(num17, slabDesignStrip_0.TotalWidth);
			(string, double) tuple7 = v1ON5WYGsNM(num18, slabDesignStrip_0.TotalWidth, bool_6: true);
			StripSpanResult vk71onNXWdZMw0rAsw91 = new StripSpanResult
			{
				SpanIndex = num10,
				StartS = Math.Round(tuple.Item1, 3),
				EndS = Math.Round(tuple2.Item1, 3),
				SupportNameStart = tuple.Item2,
				SupportNameEnd = tuple2.Item2,
				SPosMid = Math.Round(num15, 3),
				MnegStart = Math.Round(num12, 1),
				MposMid = Math.Round(num14, 1),
				MnegEnd = Math.Round(num13, 1),
				AsTopStart = Math.Round(num16, 2),
				AsBotMid = Math.Round(num17, 2),
				AsTopEnd = Math.Round(num18, 2),
				RebarTopStart = tuple5.Item1,
				RebarBotMid = tuple6.Item1,
				RebarTopEnd = tuple7.Item1,
				FsTopStart = ((num16 <= 0.05) ? 2.5 : Math.Round(tuple5.Item2 / num16, 2)),
				FsBotMid = ((num17 <= 0.05) ? 2.5 : Math.Round(tuple6.Item2 / num17, 2)),
				FsTopEnd = ((num18 <= 0.05) ? 2.5 : Math.Round(tuple7.Item2 / num18, 2))
			};
			slabDesignStrip_0.Spans.Add(vk71onNXWdZMw0rAsw91);
			if (num14 >= 0.8 && !string.IsNullOrEmpty(tuple6.Item1))
			{
				slabDesignStrip_0.Extrema.Add(new StripStationResult
				{
					S = num15,
					X = slabDesignStrip_0.StartX + num15 * double_6,
					Y = slabDesignStrip_0.StartY + num15 * double_7,
					M = num14,
					IsSupport = false,
					Label = $"Nhịp {num10 + 1}",
					RebarDesign = tuple6.Item1,
					AsReq = num17,
					Fs = vk71onNXWdZMw0rAsw91.FsBotMid
				});
			}
		}
		for (int num19 = 0; num19 < list2.Count; num19++)
		{
			(double, string, string) tuple8 = list2[num19];
			double num20 = KXPN5SR12Mw(slabDesignStrip_0.Stations, tuple8.Item1, bool_6: true);
			if (!(num20 > -0.8))
			{
				double num21 = Math.Abs(num20) * 1000000.0 / (0.9 * num9 * num8 * 100.0);
				(string, double) tuple9 = v1ON5WYGsNM(num21, slabDesignStrip_0.TotalWidth, bool_6: true);
				slabDesignStrip_0.Extrema.Add(new StripStationResult
				{
					S = tuple8.Item1,
					X = slabDesignStrip_0.StartX + tuple8.Item1 * double_6,
					Y = slabDesignStrip_0.StartY + tuple8.Item1 * double_7,
					M = num20,
					IsSupport = true,
					Label = tuple8.Item2,
					RebarDesign = tuple9.Item1,
					AsReq = num21,
					Fs = ((num21 <= 0.05) ? 2.5 : Math.Round(tuple9.Item2 / num21, 2))
				});
			}
		}
		slabDesignStrip_0.Extrema.Sort((StripStationResult a, StripStationResult b) => a.S.CompareTo(b.S));
	}

	private static double KXPN5SR12Mw(List<(double, double, double)> list_20, double double_5, bool bool_6)
	{
		if (list_20 == null || list_20.Count == 0)
		{
			return 0.0;
		}
		List<(double, double, double)> list = list_20.Where(((double s, double M, double V) st) => Math.Abs(st.s - double_5) <= 0.35).ToList();
		if (list.Count <= 0)
		{
			return list_20.OrderBy(((double s, double M, double V) st) => Math.Abs(st.s - double_5)).First().Item2;
		}
		if (bool_6)
		{
			return list.Min(((double s, double M, double V) st) => st.M);
		}
		return list.Max(((double s, double M, double V) st) => st.M);
	}

	private (string, double) v1ON5WYGsNM(double double_5, double double_6, bool bool_6 = false)
	{
		double num = Math.Max(double_6, 0.5);
		if (double_5 >= 0.1)
		{
			double num2 = double_5 / num;
			HtSlabRebarDesignConfig htSlabRebarDesignConfig = SlabRebarConfig ?? new HtSlabRebarDesignConfig();
			bool flag = ((!bool_6) ? htSlabRebarDesignConfig.AutoBotRebar : htSlabRebarDesignConfig.AutoTopRebar);
			int num3 = ((!bool_6) ? htSlabRebarDesignConfig.BotDiameter : htSlabRebarDesignConfig.TopDiameter);
			int num4 = ((!bool_6) ? htSlabRebarDesignConfig.BotSpacing : htSlabRebarDesignConfig.TopSpacing);
			if (num3 <= 0)
			{
				num3 = 10;
			}
			if (num4 <= 0)
			{
				num4 = 150;
			}
			if (flag)
			{
				List<int> list;
				if (bool_6)
				{
					list = ((htSlabRebarDesignConfig.SelectedTopSpacings != null && htSlabRebarDesignConfig.SelectedTopSpacings.Count > 0) ? htSlabRebarDesignConfig.SelectedTopSpacings.OrderByDescending((int x) => x).ToList() : new List<int> { 200, 180, 150, 120, 100 });
				}
				else
				{
					list = ((htSlabRebarDesignConfig.SelectedBotSpacings != null && htSlabRebarDesignConfig.SelectedBotSpacings.Count > 0) ? htSlabRebarDesignConfig.SelectedBotSpacings.OrderByDescending((int x) => x).ToList() : new List<int> { 200, 180, 150, 120, 100 });
				}
				List<int> list2;
				if (bool_6)
				{
					list2 = ((htSlabRebarDesignConfig.SelectedTopDiameters != null && htSlabRebarDesignConfig.SelectedTopDiameters.Count > 0) ? htSlabRebarDesignConfig.SelectedTopDiameters.OrderBy((int x) => x).ToList() : new List<int> { 10, 12, 14 });
				}
				else
				{
					list2 = ((htSlabRebarDesignConfig.SelectedBotDiameters != null && htSlabRebarDesignConfig.SelectedBotDiameters.Count > 0) ? htSlabRebarDesignConfig.SelectedBotDiameters.OrderBy((int x) => x).ToList() : new List<int> { 8, 10, 12 });
				}
				if (list2.Count == 0)
				{
					list2.Add(num3);
				}
				if (list.Count == 0)
				{
					list.Add(num4);
				}
				double num5 = num2 * ((htSlabRebarDesignConfig.MinSafetyFactor <= 0.0) ? 1.05 : htSlabRebarDesignConfig.MinSafetyFactor);
				(int, int, double)? tuple = null;
				foreach (int item in list2)
				{
					foreach (int item2 in list)
					{
						double num6 = JyiN5OHRECa(item, item2);
						if (num6 >= num5 && (!tuple.HasValue || num6 < tuple.Value.Item3))
						{
							tuple = (item, item2, num6);
						}
					}
				}
				if (!tuple.HasValue)
				{
					int num7 = list2.Max();
					int num8 = list.Min();
					double num9 = JyiN5OHRECa(num7, num8);
					return ($"phi{num7} a{num8}", num9 * num);
				}
				return ($"phi{tuple.Value.Item1} a{tuple.Value.Item2}", tuple.Value.Item3 * num);
			}
			double num10 = JyiN5OHRECa(num3, num4);
			return ($"phi{num3} a{num4}", num10 * num);
		}
		return (string.Empty, 0.0);
	}

	private string omlN589TGMY(double double_5, double double_6, bool bool_6 = false)
	{
		return v1ON5WYGsNM(double_5, double_6, bool_6).Item1;
	}

	public void F6JN55VFkam()
	{
		foreach (SlabDesignStrip designStrip in DesignStrips)
		{
			Fe4N5Ir7p9o(designStrip);
		}
	}

	private static bool R9VN5unH0L1(string string_1, string string_2, string string_3)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			string text = string_1.ToUpperInvariant().Replace(" ", "").Replace("_", "")
				.Replace("-", "")
				.Replace("+", "");
			bool flag = !string.IsNullOrEmpty(string_2) && (string_2.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || string_2.IndexOf("Gio", StringComparison.OrdinalIgnoreCase) >= 0);
			return ((text.Contains("WIND") || text.Contains("GIO") || text.Contains("W") || text.Contains("G")) | flag) & (text.EndsWith(string_3) || text.Contains(string_3));
		}
		return false;
	}

	public void ijiN51YMahx(WindDirectionResult windDirectionResult_0, WindDirectionResult windDirectionResult_1, List<HtStoryMass> list_20, string? customCaseX = null, string? customCaseY = null, double double_5 = 1.0, double double_6 = 1.0)
	{
		if (FemModel == null)
		{
			return;
		}
		StoryMasses = new List<HtStoryMass>(list_20);
		object obj;
		if (!string.IsNullOrWhiteSpace(customCaseX))
		{
			obj = customCaseX;
		}
		else
		{
			HtRevitLoadCase? htRevitLoadCase = RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => R9VN5unH0L1(c.Name, c.Nature, "X"));
			if (htRevitLoadCase != null)
			{
				obj = htRevitLoadCase.Name;
				if (obj != null)
				{
					goto IL_002c;
				}
			}
			else
			{
				obj = null;
			}
			obj = "WindX";
		}
		goto IL_002c;
		IL_002c:
		string El2GDXryflS = (string)obj;
		object obj2;
		if (!string.IsNullOrWhiteSpace(customCaseY))
		{
			obj2 = customCaseY;
		}
		else
		{
			HtRevitLoadCase? htRevitLoadCase2 = RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => R9VN5unH0L1(c.Name, c.Nature, "Y"));
			if (htRevitLoadCase2 != null)
			{
				obj2 = htRevitLoadCase2.Name;
				if (obj2 != null)
				{
					goto IL_0040;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "WindY";
		}
		goto IL_0040;
		IL_0040:
		string ontGD0VH4kP = (string)obj2;
		FemModel.Loads.RemoveAll((FemFrameLoad l) => l.Case.Equals(El2GDXryflS, StringComparison.OrdinalIgnoreCase) || l.Case.Equals(ontGD0VH4kP, StringComparison.OrdinalIgnoreCase) || l.Case.Equals("WindX", StringComparison.OrdinalIgnoreCase) || l.Case.Equals("WindY", StringComparison.OrdinalIgnoreCase));
		StoryDiaphragmLoads.RemoveAll((StoryDiaphragmLoad l) => l.LoadCase.Equals(El2GDXryflS, StringComparison.OrdinalIgnoreCase) || l.LoadCase.Equals(ontGD0VH4kP, StringComparison.OrdinalIgnoreCase) || l.LoadCase.Equals("WindX", StringComparison.OrdinalIgnoreCase) || l.LoadCase.Equals("WindY", StringComparison.OrdinalIgnoreCase));
		if (!El2GDXryflS.Equals("WindX", StringComparison.OrdinalIgnoreCase))
		{
			RevitLoadCases.RemoveAll((HtRevitLoadCase c) => c.Name.Equals("WindX", StringComparison.OrdinalIgnoreCase) && c.LineLoadsCount == 0 && c.AreaLoadsCount == 0);
		}
		if (!ontGD0VH4kP.Equals("WindY", StringComparison.OrdinalIgnoreCase))
		{
			RevitLoadCases.RemoveAll((HtRevitLoadCase c) => c.Name.Equals("WindY", StringComparison.OrdinalIgnoreCase) && c.LineLoadsCount == 0 && c.AreaLoadsCount == 0);
		}
		if (!RevitLoadCases.Any((HtRevitLoadCase c) => c.Name.Equals(El2GDXryflS, StringComparison.OrdinalIgnoreCase)))
		{
			RevitLoadCases.Add(new HtRevitLoadCase
			{
				Id = RevitLoadCases.Count + 1,
				Name = El2GDXryflS,
				Nature = "Wind",
				SelfWeightMultiplier = 0.0
			});
		}
		if (!RevitLoadCases.Any((HtRevitLoadCase c) => c.Name.Equals(ontGD0VH4kP, StringComparison.OrdinalIgnoreCase)))
		{
			RevitLoadCases.Add(new HtRevitLoadCase
			{
				Id = RevitLoadCases.Count + 1,
				Name = ontGD0VH4kP,
				Nature = "Wind",
				SelfWeightMultiplier = 0.0
			});
		}
		FemModel.QBWNWRMVfiI[El2GDXryflS] = 0.0;
		FemModel.QBWNWRMVfiI[ontGD0VH4kP] = 0.0;
		for (int num = 0; num < list_20.Count; num++)
		{
			HtStoryMass htStoryMass = list_20[num];
			double num2 = ((num >= windDirectionResult_0.FloorResults.Count) ? 0.0 : windDirectionResult_0.FloorResults[num].Fk);
			double num3 = ((num >= windDirectionResult_0.FloorResults.Count) ? 0.0 : windDirectionResult_0.FloorResults[num].Ftt);
			double num4 = ((num >= windDirectionResult_1.FloorResults.Count) ? 0.0 : windDirectionResult_1.FloorResults[num].Fk);
			double num5 = ((num >= windDirectionResult_1.FloorResults.Count) ? 0.0 : windDirectionResult_1.FloorResults[num].Ftt);
			if (!(htStoryMass.FkX <= 0.0))
			{
				num2 = htStoryMass.FkX;
			}
			if (!(htStoryMass.FttX <= 0.0))
			{
				num3 = htStoryMass.FttX;
			}
			if (!(htStoryMass.FkY <= 0.0))
			{
				num4 = htStoryMass.FkY;
			}
			if (!(htStoryMass.FttY <= 0.0))
			{
				num5 = htStoryMass.FttY;
			}
			if (!htStoryMass.IsWindActive)
			{
				num2 = 0.0;
				num3 = 0.0;
				num4 = 0.0;
				num5 = 0.0;
			}
			htStoryMass.FkX = num2;
			htStoryMass.FttX = num3;
			htStoryMass.FkY = num4;
			htStoryMass.FttY = num5;
			num2 *= double_5;
			num3 *= double_5;
			num4 *= double_6;
			num5 *= double_6;
			htStoryMass.Fx = num2;
			htStoryMass.Fy = num4;
			if (num < windDirectionResult_0.FloorResults.Count)
			{
				htStoryMass.Kze = windDirectionResult_0.FloorResults[num].Kze;
			}
			double elevation = htStoryMass.Elevation;
			double xcm = htStoryMass.Xcm;
			double ycm = htStoryMass.Ycm;
			if (!(Math.Abs(num2) <= 0.0001))
			{
				FemModel.Loads.Add(new FemFrameLoad
				{
					Case = El2GDXryflS,
					lNJNSK8uVjR = true,
					JndNSqJn3ot = new HtVec(xcm, ycm, elevation),
					Force = new HtVec(num2, 0.0)
				});
			}
			if (!(Math.Abs(num4) <= 0.0001))
			{
				FemModel.Loads.Add(new FemFrameLoad
				{
					Case = ontGD0VH4kP,
					lNJNSK8uVjR = true,
					JndNSqJn3ot = new HtVec(xcm, ycm, elevation),
					Force = new HtVec(0.0, num4)
				});
			}
		}
	}

	private static bool tgFN57CPQYV(double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, out double double_13, out double double_14)
	{
		double_13 = 0.0;
		double_14 = 0.0;
		double num = (double_5 - double_7) * (double_10 - double_12) - (double_6 - double_8) * (double_9 - double_11);
		if (Math.Abs(num) >= 1E-09)
		{
			double num2 = ((double_5 - double_9) * (double_10 - double_12) - (double_6 - double_10) * (double_9 - double_11)) / num;
			double num3 = (0.0 - ((double_5 - double_7) * (double_6 - double_10) - (double_6 - double_8) * (double_5 - double_9))) / num;
			if (num2 < 0.001 || !(num2 <= 0.999) || !(num3 >= 0.001) || !(num3 <= 0.999))
			{
				return false;
			}
			double_13 = double_5 + num2 * (double_7 - double_5);
			double_14 = double_6 + num2 * (double_8 - double_6);
			return true;
		}
		return false;
	}

	static HtFemEngine()
	{
		imJN5qnyhf8 = new double[5] { 0.0, 4.5, 7.22, 9.92, 14.75 };
		UQeN5gPvmm3 = new double[2] { 0.0, 3.28 };
		iARN5aUCjj3 = new double[2] { 0.0, 3.42 };
	}

	[CompilerGenerated]
	internal static double JyiN5OHRECa(int int_0, int int_1)
	{
		return Math.PI * 10.0 * (double)int_0 * (double)int_0 / (4.0 * (double)int_1);
	}

	internal static bool uipwtV6Yea70iwx9gmIn()
	{
		return e7JGgX6YiodAn3PgM4AB == null;
	}
}
