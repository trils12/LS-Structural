using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Services;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class FemSqliteRepository
{
	private static readonly byte[] iG0NKh1v6Bj;

	private static object IlCtyu6d2OhUoV73dqbM;

	public static IDbConnection hTsNKeu1mkd(string string_0, bool bool_0 = true)
	{
		CsiAssemblyLoader.Initialize();
		string directoryName = Path.GetDirectoryName(string_0);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + string_0 + ";");
		sqliteConnection.Open();
		return sqliteConnection;
	}

	public static bool OlmNKlElMkq(string string_0)
	{
		if (!File.Exists(string_0))
		{
			return false;
		}
		try
		{
			using FileStream fileStream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			if (fileStream.Length >= 16L)
			{
				byte[] array = new byte[16];
				fileStream.Read(array, 0, 16);
				for (int i = 0; i < 16; i++)
				{
					if (array[i] != iG0NKh1v6Bj[i])
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static void DPHNKMEgmq0(IDbConnection idbConnection_0)
	{
		try
		{
			using IDbCommand dbCommand = idbConnection_0.CreateCommand();
			dbCommand.CommandText = "PRAGMA table_info(tbl_CatalogSections);";
			bool flag = false;
			using (IDataReader dataReader = dbCommand.ExecuteReader())
			{
				while (dataReader.Read())
				{
					string text = dataReader.GetString(1);
					int @int = dataReader.GetInt32(5);
					if (text.Equals("SectionName", StringComparison.OrdinalIgnoreCase) && @int == 1)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				using IDbCommand dbCommand2 = idbConnection_0.CreateCommand();
				dbCommand2.CommandText = "\r\n                                DROP TABLE IF EXISTS tbl_CatalogSections;\r\n                                DROP TABLE IF EXISTS tbl_LoadCases;\r\n                                DROP TABLE IF EXISTS tbl_LoadCombinations;\r\n                                DROP TABLE IF EXISTS tbl_PhysicalBeams;\r\n                                DROP TABLE IF EXISTS tbl_PhysicalColumns;\r\n                                DROP TABLE IF EXISTS tbl_Foundation_TieBeams;\r\n                                DROP TABLE IF EXISTS tbl_Foundation_Combos;\r\n                            ";
				dbCommand2.ExecuteNonQuery();
			}
		}
		catch
		{
		}
		using (IDbCommand dbCommand3 = idbConnection_0.CreateCommand())
		{
			dbCommand3.CommandText = "\r\n                    PRAGMA synchronous = NORMAL;\r\n                    PRAGMA journal_mode = WAL;\r\n\r\n                    -- 1. Thong tin du an & Metadata\r\n                    CREATE TABLE IF NOT EXISTS tbl_ProjectInfo (\r\n                        Key TEXT PRIMARY KEY,\r\n                        Value TEXT\r\n                    );\r\n\r\n                    -- 2. Hinh hoc & Ket cau (Levels, Grids, Sections, Nodes, Elements)\r\n                    CREATE TABLE IF NOT EXISTS tbl_Levels (\r\n                        Id INTEGER PRIMARY KEY,\r\n                        Name TEXT,\r\n                        Elevation REAL,\r\n                        StoryIndex INTEGER\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Grids (\r\n                        Id INTEGER PRIMARY KEY,\r\n                        Name TEXT,\r\n                        X1 REAL, Y1 REAL,\r\n                        X2 REAL, Y2 REAL,\r\n                        Direction TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_CatalogSections (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        SectionName TEXT,\r\n                        Type TEXT,\r\n                        ShapeType TEXT,\r\n                        MaterialKind TEXT,\r\n                        MaterialName TEXT,\r\n                        ConcreteMaterial TEXT,\r\n                        WidthB REAL,\r\n                        DepthH REAL,\r\n                        FlangeTf REAL,\r\n                        WebTw REAL,\r\n                        DiameterD REAL,\r\n                        WallThicknessT REAL,\r\n                        SeparationS REAL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Nodes (\r\n                        Id INTEGER PRIMARY KEY,\r\n                        Story INTEGER,\r\n                        X REAL, Y REAL, Z REAL,\r\n                        GridI REAL, GridJ REAL,\r\n                        IsStairNode INTEGER,\r\n                        Ux REAL, Uy REAL, Uz REAL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Columns (\r\n                        Id INTEGER PRIMARY KEY,\r\n                        RevitId INTEGER,\r\n                        PhysicalId INTEGER,\r\n                        PhysicalUniqueId TEXT,\r\n                        PhysicalMark TEXT,\r\n                        Name TEXT,\r\n                        Story INTEGER,\r\n                        GridI REAL, GridJ REAL,\r\n                        NBotId INTEGER,\r\n                        NTopId INTEGER,\r\n                        RotationDeg REAL,\r\n                        Width REAL, Height REAL,\r\n                        L REAL, E REAL,\r\n                        SectionName TEXT,\r\n                        TopBeamH REAL,\r\n                        RebarNx INTEGER,\r\n                        RebarNy INTEGER,\r\n                        RebarDiameter INTEGER,\r\n                        SafetyFactor REAL,\r\n                        AsRequiredCm2 REAL,\r\n                        IsDesigned INTEGER,\r\n                        BotX REAL, BotY REAL, BotZ REAL,\r\n                        TopX REAL, TopY REAL, TopZ REAL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Beams (\r\n                        Id INTEGER PRIMARY KEY,\r\n                        RevitId INTEGER,\r\n                        PhysicalId INTEGER,\r\n                        PhysicalUniqueId TEXT,\r\n                        PhysicalMark TEXT,\r\n                        Name TEXT,\r\n                        Story INTEGER,\r\n                        N1Id INTEGER,\r\n                        N2Id INTEGER,\r\n                        Dir TEXT,\r\n                        AxisName TEXT,\r\n                        SpanIdx INTEGER,\r\n                        AxisIdx INTEGER,\r\n                        L REAL,\r\n                        Width REAL,\r\n                        Height REAL,\r\n                        E REAL,\r\n                        SectionName TEXT,\r\n                        IsStairBeam INTEGER,\r\n                        IsNullSection INTEGER,\r\n                        QSelfWeight REAL,\r\n                        QWall REAL,\r\n                        QSlab REAL,\r\n                        QTotal REAL,\r\n                        ClipStart REAL,\r\n                        ClipEnd REAL,\r\n                        X1 REAL, Y1 REAL, Z1 REAL,\r\n                        X2 REAL, Y2 REAL, Z2 REAL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Slabs (\r\n                        Id INTEGER PRIMARY KEY,\r\n                        RevitId INTEGER,\r\n                        Name TEXT,\r\n                        Story INTEGER,\r\n                        Bay INTEGER,\r\n                        X1 REAL, X2 REAL,\r\n                        Y1 REAL, Y2 REAL,\r\n                        HasOpening INTEGER,\r\n                        Thickness REAL,\r\n                        E REAL,\r\n                        QDead REAL,\r\n                        QLive REAL,\r\n                        BoundaryJson TEXT,\r\n                        HolesJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_PhysicalBeams (\r\n                        RowId INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Id INTEGER,\r\n                        Mark TEXT,\r\n                        SectionName TEXT,\r\n                        X1 REAL, Y1 REAL,\r\n                        X2 REAL, Y2 REAL,\r\n                        LocX1 REAL, LocY1 REAL,\r\n                        LocX2 REAL, LocY2 REAL,\r\n                        YOffset REAL,\r\n                        Width REAL, Height REAL,\r\n                        Story INTEGER,\r\n                        LevelName TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_PhysicalColumns (\r\n                        RowId INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Id INTEGER,\r\n                        Mark TEXT,\r\n                        SectionName TEXT,\r\n                        X REAL, Y REAL,\r\n                        Width REAL, Height REAL,\r\n                        RotationDeg REAL,\r\n                        Story INTEGER,\r\n                        TopStory INTEGER,\r\n                        LevelName TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_StoryMasses (\r\n                        StoryIndex INTEGER PRIMARY KEY,\r\n                        StoryName TEXT,\r\n                        Elevation REAL,\r\n                        StoryHeight REAL,\r\n                        MassDead REAL,\r\n                        MassLive REAL,\r\n                        TotalMass REAL,\r\n                        Xcm REAL, Ycm REAL,\r\n                        Bx REAL, By REAL,\r\n                        Kx REAL, Ky REAL,\r\n                        Fx REAL, Fy REAL,\r\n                        Kze REAL\r\n                    );\r\n\r\n                    -- 3. Tai trong & To hop (Loads & Combos)\r\n                    CREATE TABLE IF NOT EXISTS tbl_LoadCases (\r\n                        RowId INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Id INTEGER,\r\n                        Name TEXT,\r\n                        Nature TEXT,\r\n                        SelfWeightMultiplier REAL,\r\n                        IsSelfWeight INTEGER,\r\n                        LineLoadsCount INTEGER,\r\n                        AreaLoadsCount INTEGER\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_LoadCombinations (\r\n                        RowId INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Id INTEGER,\r\n                        Name TEXT,\r\n                        Type TEXT,\r\n                        State TEXT,\r\n                        IsRun INTEGER,\r\n                        FormulaDisplay TEXT,\r\n                        ComponentsJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_BeamLineLoads (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        BeamId INTEGER,\r\n                        CaseName TEXT,\r\n                        Q REAL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_BeamPartialLoads (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        BeamId INTEGER,\r\n                        CaseName TEXT,\r\n                        Q REAL,\r\n                        StartOffset REAL,\r\n                        Length REAL,\r\n                        Description TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_BeamPointLoads (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        BeamId INTEGER,\r\n                        DistanceFromN1 REAL,\r\n                        P REAL,\r\n                        NodeId INTEGER\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_SlabLoads (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        SlabId INTEGER,\r\n                        CaseName TEXT,\r\n                        Q REAL\r\n                    );\r\n\r\n                    -- 4. Noi luc FEM & Ket qua (Analysis Results)\r\n                    CREATE TABLE IF NOT EXISTS tbl_Results_CaseSnapshots (\r\n                        ComboName TEXT PRIMARY KEY,\r\n                        Residual REAL,\r\n                        TotalForceX REAL, TotalForceY REAL, TotalForceZ REAL,\r\n                        TotalReactionX REAL, TotalReactionY REAL, TotalReactionZ REAL,\r\n                        SnapshotJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Results_BeamSummary (\r\n                        ComboName TEXT,\r\n                        BeamId INTEGER,\r\n                        Mleft REAL, Mright REAL, Mmid REAL,\r\n                        Vleft REAL, Vright REAL,\r\n                        N REAL, Mmax REAL, Vmax REAL,\r\n                        MleftCenter REAL, MrightCenter REAL,\r\n                        PRIMARY KEY (ComboName, BeamId)\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Results_BeamStations (\r\n                        ComboName TEXT,\r\n                        BeamId INTEGER,\r\n                        StationIndex INTEGER,\r\n                        X REAL,\r\n                        M REAL,\r\n                        V REAL,\r\n                        N REAL,\r\n                        M2 REAL,\r\n                        V3 REAL,\r\n                        T REAL,\r\n                        IsMeshNode INTEGER,\r\n                        PRIMARY KEY (ComboName, BeamId, StationIndex)\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Results_ColumnForces (\r\n                        ComboName TEXT,\r\n                        ColumnId INTEGER,\r\n                        N REAL,\r\n                        Mtop REAL, Mbot REAL,\r\n                        V REAL,\r\n                        M3Top REAL, M3Bot REAL,\r\n                        M2Top REAL, M2Bot REAL,\r\n                        PRIMARY KEY (ComboName, ColumnId)\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Results_Displacements (\r\n                        ComboName TEXT,\r\n                        NodeId INTEGER,\r\n                        Ux REAL, Uy REAL, Uz REAL,\r\n                        PRIMARY KEY (ComboName, NodeId)\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Results_Reactions (\r\n                        ComboName TEXT,\r\n                        NodeId INTEGER,\r\n                        Fx REAL, Fy REAL, Fz REAL,\r\n                        Mx REAL, My REAL, Mz REAL,\r\n                        PRIMARY KEY (ComboName, NodeId)\r\n                    );\r\n\r\n                    -- 5. Thiet ke Cot thep (Design Rebar)\r\n                    CREATE TABLE IF NOT EXISTS tbl_Design_BeamRebar (\r\n                        BeamId INTEGER PRIMARY KEY,\r\n                        RebarTopLeft TEXT, RebarTopMid TEXT, RebarTopRight TEXT,\r\n                        RebarBottomLeft TEXT, RebarBottomMid TEXT, RebarBottomRight TEXT,\r\n                        RebarStirrup TEXT, RebarStirrupLeft TEXT, RebarStirrupMid TEXT, RebarStirrupRight TEXT,\r\n                        AsReqLeft REAL, AsReqMid REAL, AsReqRight REAL,\r\n                        Mleft REAL, Mmid REAL, Mright REAL,\r\n                        Vleft REAL, Vright REAL,\r\n                        N REAL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Design_ColumnRebar (\r\n                        ColumnId INTEGER PRIMARY KEY,\r\n                        RebarNx INTEGER,\r\n                        RebarNy INTEGER,\r\n                        RebarDiameter INTEGER,\r\n                        SafetyFactor REAL,\r\n                        AsRequiredCm2 REAL,\r\n                        IsDesigned INTEGER,\r\n                        N REAL,\r\n                        M3_top REAL, M3_bot REAL,\r\n                        M2_top REAL, M2_bot REAL,\r\n                        V REAL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_DesignStrips (\r\n                        Id INTEGER PRIMARY KEY,\r\n                        Name TEXT,\r\n                        Story INTEGER,\r\n                        Layer TEXT,\r\n                        StripType TEXT,\r\n                        StartX REAL, StartY REAL,\r\n                        EndX REAL, EndY REAL,\r\n                        WidthLeft REAL, WidthRight REAL,\r\n                        Thickness REAL,\r\n                        MnegStart REAL, MposMid REAL, MnegEnd REAL,\r\n                        Vmax REAL,\r\n                        AsTopStart REAL, AsBotMid REAL, AsTopEnd REAL,\r\n                        RebarTopStart TEXT, RebarBotMid TEXT, RebarTopEnd TEXT,\r\n                        FsTopStart REAL, FsBotMid REAL, FsTopEnd REAL,\r\n                        CrackShort TEXT, CrackLong TEXT, CrackStatus TEXT,\r\n                        DeflectionVal REAL, DeflectionLimit REAL, DeflectionDisplay TEXT, DeflectionStatus TEXT,\r\n                        SpansJson TEXT,\r\n                        ExtremaJson TEXT,\r\n                        StationsJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Design_SlabConfig (\r\n                        Key TEXT PRIMARY KEY,\r\n                        Value TEXT\r\n                    );\r\n\r\n                    -- 6. Mong & Dia chat (Foundation & Geotech)\r\n                    CREATE TABLE IF NOT EXISTS tbl_Foundation_Settings (\r\n                        Key TEXT PRIMARY KEY,\r\n                        Value TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Foundation_StripFootings (\r\n                        Id INTEGER PRIMARY KEY,\r\n                        Name TEXT,\r\n                        AxisName TEXT,\r\n                        StartColumnId INTEGER,\r\n                        EndColumnId INTEGER,\r\n                        X1 REAL, Y1 REAL,\r\n                        X2 REAL, Y2 REAL,\r\n                        BeamWidth REAL, BeamHeight REAL,\r\n                        FlangeWidth REAL, FlangeThickness REAL,\r\n                        IsCentric INTEGER,\r\n                        BoundarySide TEXT,\r\n                        SoilModulusCz REAL,\r\n                        SoilCapacityRtc REAL,\r\n                        ConcreteGrade TEXT,\r\n                        PMax REAL, PMin REAL, PAvg REAL,\r\n                        MLeft REAL, MMid REAL, MRight REAL,\r\n                        VMax REAL,\r\n                        GoverningCombo TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Foundation_SoilBays (\r\n                        Id TEXT PRIMARY KEY,\r\n                        Label TEXT,\r\n                        X1 REAL, Y1 REAL,\r\n                        X2 REAL, Y2 REAL,\r\n                        HoleX1 REAL, HoleY1 REAL,\r\n                        HoleX2 REAL, HoleY2 REAL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Foundation_OuterPolygon (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        X REAL, Y REAL,\r\n                        Type TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Foundation_TieBeams (\r\n                        RowId INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Id INTEGER,\r\n                        Name TEXT,\r\n                        StartCapId INTEGER, EndCapId INTEGER,\r\n                        X1 REAL, Y1 REAL,\r\n                        X2 REAL, Y2 REAL,\r\n                        Width REAL, Height REAL,\r\n                        ClearX1 REAL, ClearY1 REAL,\r\n                        ClearX2 REAL, ClearY2 REAL,\r\n                        HasClearSpan INTEGER\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Foundation_PileCaps (\r\n                        Id INTEGER PRIMARY KEY,\r\n                        ColumnId INTEGER,\r\n                        ColumnName TEXT,\r\n                        Cx REAL, Cy REAL,\r\n                        Width REAL, Length REAL, Thickness REAL,\r\n                        AngleDeg REAL,\r\n                        ConcreteGrade TEXT,\r\n                        ColumnCenterX REAL, ColumnCenterY REAL,\r\n                        ColumnWidth REAL, ColumnHeight REAL,\r\n                        PresetType TEXT,\r\n                        EccentricityType TEXT,\r\n                        EdgeDistanceC0 REAL,\r\n                        PileShape TEXT,\r\n                        PileDiameter REAL,\r\n                        PileSpacing REAL,\r\n                        CapShapeType TEXT,\r\n                        IsFlippedX INTEGER,\r\n                        IsFlippedY INTEGER\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Foundation_Piles (\r\n                        Id INTEGER PRIMARY KEY,\r\n                        PileCapId INTEGER,\r\n                        X REAL, Y REAL,\r\n                        Diameter REAL,\r\n                        Rallow REAL,\r\n                        Kz REAL,\r\n                        ActualForce REAL,\r\n                        SettlementMm REAL,\r\n                        GoverningCombo TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Foundation_BaseReactions (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        ColumnId INTEGER,\r\n                        ColumnName TEXT,\r\n                        X REAL, Y REAL, Z REAL,\r\n                        Width REAL, Height REAL, RotationDeg REAL,\r\n                        ComboName TEXT,\r\n                        N REAL,\r\n                        Mx REAL, My REAL,\r\n                        Vx REAL, Vy REAL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Foundation_Combos (\r\n                        RowId INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Name TEXT,\r\n                        IsSelected INTEGER,\r\n                        Type TEXT,\r\n                        FormulaDisplay TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Foundation_SingleFootings (\r\n                        ColumnId INTEGER PRIMARY KEY,\r\n                        ColumnName TEXT,\r\n                        X REAL, Y REAL, Z REAL,\r\n                        ColWidth REAL, ColHeight REAL, ColRotationDeg REAL,\r\n                        Lx REAL, Ly REAL,\r\n                        ThicknessH REAL, DepthDf REAL, CoverMm REAL,\r\n                        ConcreteGrade TEXT, SteelGrade TEXT,\r\n                        SoilCapacityRtc REAL, SoilGamma REAL, SoilPhi REAL, SoilC REAL,\r\n                        GoverningCombo TEXT,\r\n                        N_ULS REAL, Mx_ULS REAL, My_ULS REAL,\r\n                        N_SLS REAL, Mx_SLS REAL,\r\n                        Pmax REAL, Pmin REAL, Ptb REAL,\r\n                        SettlementMm REAL,\r\n                        Status TEXT,\r\n                        AsReqX REAL, AsReqY REAL,\r\n                        RebarChosenX TEXT, RebarChosenY TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Foundation_Workspaces (\r\n                        WorkspaceKind TEXT PRIMARY KEY,\r\n                        SettingsJson TEXT,\r\n                        BaseReactionsJson TEXT,\r\n                        CombosJson TEXT,\r\n                        ElementsJson TEXT,\r\n                        MetadataJson TEXT\r\n                    );\r\n\r\n                    -- Indexes de truy van sieu toc < 1ms\r\n                    CREATE INDEX IF NOT EXISTS idx_beams_story ON tbl_Beams(Story);\r\n                    CREATE INDEX IF NOT EXISTS idx_columns_story ON tbl_Columns(Story);\r\n                    CREATE INDEX IF NOT EXISTS idx_slabs_story ON tbl_Slabs(Story);\r\n                    CREATE INDEX IF NOT EXISTS idx_res_beam_combo ON tbl_Results_BeamSummary(ComboName);\r\n                    CREATE INDEX IF NOT EXISTS idx_res_beam_stations ON tbl_Results_BeamStations(ComboName, BeamId);\r\n                    CREATE INDEX IF NOT EXISTS idx_design_strips_story ON tbl_DesignStrips(Story);\r\n                    CREATE INDEX IF NOT EXISTS idx_res_col_combo ON tbl_Results_ColumnForces(ComboName);\r\n                    CREATE INDEX IF NOT EXISTS idx_res_disp_combo ON tbl_Results_Displacements(ComboName);\r\n                    CREATE INDEX IF NOT EXISTS idx_res_react_combo ON tbl_Results_Reactions(ComboName);\r\n                    CREATE INDEX IF NOT EXISTS idx_found_react_col ON tbl_Foundation_BaseReactions(ColumnId);\r\n                    CREATE INDEX IF NOT EXISTS idx_found_piles_cap ON tbl_Foundation_Piles(PileCapId);\r\n                ";
			dbCommand3.ExecuteNonQuery();
		}
		string[] array = new string[16]
		{
			"ALTER TABLE tbl_Columns ADD COLUMN BotX REAL;", "ALTER TABLE tbl_Columns ADD COLUMN BotY REAL;", "ALTER TABLE tbl_Columns ADD COLUMN BotZ REAL;", "ALTER TABLE tbl_Columns ADD COLUMN TopX REAL;", "ALTER TABLE tbl_Columns ADD COLUMN TopY REAL;", "ALTER TABLE tbl_Columns ADD COLUMN TopZ REAL;", "ALTER TABLE tbl_Beams ADD COLUMN X1 REAL;", "ALTER TABLE tbl_Beams ADD COLUMN Y1 REAL;", "ALTER TABLE tbl_Beams ADD COLUMN Z1 REAL;", "ALTER TABLE tbl_Beams ADD COLUMN X2 REAL;",
			"ALTER TABLE tbl_Beams ADD COLUMN Y2 REAL;", "ALTER TABLE tbl_Beams ADD COLUMN Z2 REAL;", "ALTER TABLE tbl_Foundation_BaseReactions ADD COLUMN Z REAL DEFAULT 0;", "ALTER TABLE tbl_Foundation_BaseReactions ADD COLUMN Width REAL DEFAULT 0.22;", "ALTER TABLE tbl_Foundation_BaseReactions ADD COLUMN Height REAL DEFAULT 0.35;", "ALTER TABLE tbl_Foundation_BaseReactions ADD COLUMN RotationDeg REAL DEFAULT 0;"
		};
		foreach (string commandText in array)
		{
			try
			{
				using IDbCommand dbCommand4 = idbConnection_0.CreateCommand();
				dbCommand4.CommandText = commandText;
				dbCommand4.ExecuteNonQuery();
			}
			catch
			{
			}
		}
	}

	public static void XYDNK9lZhpI(string string_0, HTAnalysisViewModel hTAnalysisViewModel_0, HtFemDataPartition htFemDataPartition_0 = HtFemDataPartition.All)
	{
		if (hTAnalysisViewModel_0 != null)
		{
			if (string.IsNullOrWhiteSpace(string_0))
			{
				throw new ArgumentNullException("filePath");
			}
			using IDbConnection dbConnection = hTsNKeu1mkd(string_0);
			DPHNKMEgmq0(dbConnection);
			using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
			try
			{
				if (htFemDataPartition_0.HasFlag(HtFemDataPartition.ProjectInfo))
				{
					a7ENKjRL2ko(dbConnection, dbTransaction, hTAnalysisViewModel_0);
				}
				if (htFemDataPartition_0.HasFlag(HtFemDataPartition.Geometry))
				{
					aXPNKNfqcvt(dbConnection, dbTransaction, hTAnalysisViewModel_0);
				}
				if (htFemDataPartition_0.HasFlag(HtFemDataPartition.Loads))
				{
					U27NKcVIPbc(dbConnection, dbTransaction, hTAnalysisViewModel_0);
				}
				if (htFemDataPartition_0.HasFlag(HtFemDataPartition.AnalysisResults))
				{
					e16NKTZNiMw(dbConnection, dbTransaction, hTAnalysisViewModel_0);
				}
				if (htFemDataPartition_0.HasFlag(HtFemDataPartition.DesignRebar))
				{
					T3DNK3EGcSx(dbConnection, dbTransaction, hTAnalysisViewModel_0);
				}
				if (htFemDataPartition_0.HasFlag(HtFemDataPartition.Foundation))
				{
					htNNKZS5mcZ(dbConnection, dbTransaction, hTAnalysisViewModel_0);
				}
				dbTransaction.Commit();
				return;
			}
			catch
			{
				dbTransaction.Rollback();
				throw;
			}
		}
		throw new ArgumentNullException("vm");
	}

	private static void oLQNKxJ99Q7(IDbCommand idbCommand_0, string string_0, object? value)
	{
		IDbDataParameter dbDataParameter = idbCommand_0.CreateParameter();
		dbDataParameter.ParameterName = string_0;
		dbDataParameter.Value = value ?? DBNull.Value;
		idbCommand_0.Parameters.Add(dbDataParameter);
	}

	private static void fkjNKmxgcdX(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_0, Action<IDbCommand>? bind = null)
	{
		using IDbCommand dbCommand = idbConnection_0.CreateCommand();
		dbCommand.Transaction = idbTransaction_0;
		dbCommand.CommandText = string_0;
		bind?.Invoke(dbCommand);
		dbCommand.ExecuteNonQuery();
	}

	private static void a7ENKjRL2ko(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_ProjectInfo;");
		foreach (KeyValuePair<string, string> NU5G0Vp9m4S in new Dictionary<string, string>
		{
			["SchemaVersion"] = "2",
			["AddinVersion"] = "2026.1",
			["ProjectTitle"] = hTAnalysisViewModel_0.ProjectTitle ?? "HT-Structural Project",
			["SavedTimestamp"] = DateTime.Now.ToString("o"),
			["ActiveModuleIndex"] = hTAnalysisViewModel_0.ActiveModule.ToString(),
			["CurrentStoryIndex"] = hTAnalysisViewModel_0.ActiveStory.ToString(),
			["CurrentComboName"] = hTAnalysisViewModel_0.ActiveCase ?? "UCOMBO1",
			["ActiveCase"] = hTAnalysisViewModel_0.ActiveCase ?? "UCOMBO1",
			["HasValidResults"] = hTAnalysisViewModel_0.HasValidResults.ToString(),
			["MeshSize"] = hTAnalysisViewModel_0.Engine.MeshSize.ToString("F3"),
			["SlabDistributionMode"] = ((int)hTAnalysisViewModel_0.Engine.SlabDistributionMode).ToString(),
			["IsBenchmarkModel"] = hTAnalysisViewModel_0.Engine.IsBenchmarkModel.ToString(),
			["ShowColumns"] = hTAnalysisViewModel_0.IsShowColumns.ToString(),
			["ShowBeams"] = hTAnalysisViewModel_0.IsShowBeams.ToString(),
			["ShowSlabs"] = hTAnalysisViewModel_0.IsShowSlabs.ToString(),
			["ShowGrids"] = hTAnalysisViewModel_0.IsShowGrids.ToString(),
			["ShowValues"] = hTAnalysisViewModel_0.IsShowValues.ToString(),
			["ShowForces"] = hTAnalysisViewModel_0.IsShowForces.ToString(),
			["DisplayMode"] = hTAnalysisViewModel_0.DisplayMode ?? "M3",
			["ActiveViewTab"] = hTAnalysisViewModel_0.ActiveViewTab ?? "3d"
		})
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_ProjectInfo (Key, Value) VALUES (@k, @v);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@k", NU5G0Vp9m4S.Key);
				oLQNKxJ99Q7(cmd, "@v", NU5G0Vp9m4S.Value);
			});
		}
	}

	private static void aXPNKNfqcvt(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		HtFemEngine XlqG0n5Ex1Z = hTAnalysisViewModel_0.Engine;
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Levels;");
		foreach (HtLevel BUDG0H9JFKR in XlqG0n5Ex1Z.Levels)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Levels (Id, Name, Elevation, StoryIndex) VALUES (@id, @name, @elev, @sidx);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", BUDG0H9JFKR.Id);
				oLQNKxJ99Q7(cmd, "@name", BUDG0H9JFKR.Name);
				oLQNKxJ99Q7(cmd, "@elev", BUDG0H9JFKR.Elevation);
				oLQNKxJ99Q7(cmd, "@sidx", BUDG0H9JFKR.StoryIndex);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Grids;");
		foreach (HtGridLine g in XlqG0n5Ex1Z.Grids)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Grids (Id, Name, X1, Y1, X2, Y2, Direction) VALUES (@id, @name, @x1, @y1, @x2, @y2, @dir);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", g.Id);
				oLQNKxJ99Q7(cmd, "@name", g.Name);
				oLQNKxJ99Q7(cmd, "@x1", g.X1);
				oLQNKxJ99Q7(cmd, "@y1", g.Y1);
				oLQNKxJ99Q7(cmd, "@x2", g.X2);
				oLQNKxJ99Q7(cmd, "@y2", g.Y2);
				oLQNKxJ99Q7(cmd, "@dir", g.Direction);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_CatalogSections;");
		foreach (HtSectionCatalogItem c in hTAnalysisViewModel_0.CatalogSections)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_CatalogSections \r\n                    (SectionName, Type, ShapeType, MaterialKind, MaterialName, ConcreteMaterial, WidthB, DepthH, FlangeTf, WebTw, DiameterD, WallThicknessT, SeparationS)\r\n                    VALUES (@sn, @type, @shape, @mkind, @mname, @cm, @wb, @dh, @ft, @wt, @dd, @wtk, @sep);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@sn", c.SectionName);
				oLQNKxJ99Q7(cmd, "@type", c.Type);
				oLQNKxJ99Q7(cmd, "@shape", c.ShapeType);
				oLQNKxJ99Q7(cmd, "@mkind", c.MaterialKind);
				oLQNKxJ99Q7(cmd, "@mname", c.MaterialName);
				oLQNKxJ99Q7(cmd, "@cm", c.ConcreteMaterial);
				oLQNKxJ99Q7(cmd, "@wb", c.WidthB);
				oLQNKxJ99Q7(cmd, "@dh", c.DepthH);
				oLQNKxJ99Q7(cmd, "@ft", c.FlangeTf);
				oLQNKxJ99Q7(cmd, "@wt", c.WebTw);
				oLQNKxJ99Q7(cmd, "@dd", c.DiameterD);
				oLQNKxJ99Q7(cmd, "@wtk", c.WallThicknessT);
				oLQNKxJ99Q7(cmd, "@sep", c.SeparationS);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Nodes;");
		foreach (HtNode n in XlqG0n5Ex1Z.Nodes)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Nodes (Id, Story, X, Y, Z, GridI, GridJ, IsStairNode, Ux, Uy, Uz) VALUES (@id, @s, @x, @y, @z, @gi, @gj, @sn, @ux, @uy, @uz);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", n.Id);
				oLQNKxJ99Q7(cmd, "@s", n.Story);
				oLQNKxJ99Q7(cmd, "@x", n.X);
				oLQNKxJ99Q7(cmd, "@y", n.Y);
				oLQNKxJ99Q7(cmd, "@z", n.Z);
				oLQNKxJ99Q7(cmd, "@gi", n.GridI);
				oLQNKxJ99Q7(cmd, "@gj", n.GridJ);
				oLQNKxJ99Q7(cmd, "@sn", n.IsStairNode ? 1 : 0);
				oLQNKxJ99Q7(cmd, "@ux", n.Ux);
				oLQNKxJ99Q7(cmd, "@uy", n.Uy);
				oLQNKxJ99Q7(cmd, "@uz", n.Uz);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Columns;");
		foreach (HtColumn c2 in XlqG0n5Ex1Z.Columns)
		{
			int RS6G0cpmF05 = c2.NBot?.Id ?? (-1);
			int rytG0TeLDrh = c2.NTop?.Id ?? (-1);
			if (((RS6G0cpmF05 <= 0 && rytG0TeLDrh <= 0) || RS6G0cpmF05 == rytG0TeLDrh) && XlqG0n5Ex1Z.Nodes.Count > 0 && c2.NBot != null && c2.NTop != null)
			{
				HtNode htNode = XlqG0n5Ex1Z.Nodes.OrderBy((HtNode htNode5) => Math.Pow(htNode5.X - c2.NBot.X, 2.0) + Math.Pow(htNode5.Y - c2.NBot.Y, 2.0) + Math.Pow(htNode5.Z - c2.NBot.Z, 2.0)).FirstOrDefault();
				HtNode htNode2 = XlqG0n5Ex1Z.Nodes.OrderBy((HtNode htNode5) => Math.Pow(htNode5.X - c2.NTop.X, 2.0) + Math.Pow(htNode5.Y - c2.NTop.Y, 2.0) + Math.Pow(htNode5.Z - c2.NTop.Z, 2.0)).FirstOrDefault();
				if (htNode != null && htNode2 != null && htNode.Id != htNode2.Id)
				{
					RS6G0cpmF05 = htNode.Id;
					rytG0TeLDrh = htNode2.Id;
					c2.NBot = htNode;
					c2.NTop = htNode2;
				}
			}
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Columns \r\n                    (Id, RevitId, PhysicalId, PhysicalUniqueId, PhysicalMark, Name, Story, GridI, GridJ, NBotId, NTopId, RotationDeg, Width, Height, L, E, SectionName, TopBeamH, RebarNx, RebarNy, RebarDiameter, SafetyFactor, AsRequiredCm2, IsDesigned, BotX, BotY, BotZ, TopX, TopY, TopZ)\r\n                    VALUES (@id, @rid, @pid, @puid, @pmark, @name, @s, @gi, @gj, @nbot, @ntop, @rot, @w, @h, @l, @e, @sec, @tbh, @rnx, @rny, @rdia, @sf, @asreq, @isdes, @bx, @by, @bz, @tx, @ty, @tz);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", c2.Id);
				oLQNKxJ99Q7(cmd, "@rid", c2.RevitId);
				oLQNKxJ99Q7(cmd, "@pid", c2.PhysicalId);
				oLQNKxJ99Q7(cmd, "@puid", c2.PhysicalUniqueId);
				oLQNKxJ99Q7(cmd, "@pmark", c2.PhysicalMark);
				oLQNKxJ99Q7(cmd, "@name", c2.Name);
				oLQNKxJ99Q7(cmd, "@s", c2.Story);
				oLQNKxJ99Q7(cmd, "@gi", c2.GridI);
				oLQNKxJ99Q7(cmd, "@gj", c2.GridJ);
				oLQNKxJ99Q7(cmd, "@nbot", (RS6G0cpmF05 < 0) ? DBNull.Value : ((object)RS6G0cpmF05));
				oLQNKxJ99Q7(cmd, "@ntop", (rytG0TeLDrh < 0) ? DBNull.Value : ((object)rytG0TeLDrh));
				oLQNKxJ99Q7(cmd, "@rot", c2.RotationDeg);
				oLQNKxJ99Q7(cmd, "@w", c2.Width);
				oLQNKxJ99Q7(cmd, "@h", c2.Height);
				oLQNKxJ99Q7(cmd, "@l", c2.L);
				oLQNKxJ99Q7(cmd, "@e", c2.E);
				oLQNKxJ99Q7(cmd, "@sec", c2.SectionName);
				oLQNKxJ99Q7(cmd, "@tbh", c2.TopBeamH);
				oLQNKxJ99Q7(cmd, "@rnx", c2.RebarNx);
				oLQNKxJ99Q7(cmd, "@rny", c2.RebarNy);
				oLQNKxJ99Q7(cmd, "@rdia", c2.RebarDiameter);
				oLQNKxJ99Q7(cmd, "@sf", c2.SafetyFactor);
				oLQNKxJ99Q7(cmd, "@asreq", c2.AsRequiredCm2);
				oLQNKxJ99Q7(cmd, "@isdes", c2.IsDesigned ? 1 : 0);
				double num = c2.NBot?.X ?? 0.0;
				double num2 = c2.NBot?.Y ?? 0.0;
				double num3 = c2.NBot?.Z ?? 0.0;
				double num4 = c2.NTop?.X ?? num;
				double num5 = c2.NTop?.Y ?? num2;
				double num6 = c2.NTop?.Z ?? (num3 + ((c2.L <= 0.1) ? 3.3 : c2.L));
				if (Math.Abs(num - num4) < 0.0001 && Math.Abs(num2 - num5) < 0.0001 && Math.Abs(num3 - num6) < 0.0001)
				{
					num6 = num3 + ((c2.L <= 0.1) ? 3.3 : c2.L);
				}
				oLQNKxJ99Q7(cmd, "@bx", num);
				oLQNKxJ99Q7(cmd, "@by", num2);
				oLQNKxJ99Q7(cmd, "@bz", num3);
				oLQNKxJ99Q7(cmd, "@tx", num4);
				oLQNKxJ99Q7(cmd, "@ty", num5);
				oLQNKxJ99Q7(cmd, "@tz", num6);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Beams;");
		foreach (HtBeam b in XlqG0n5Ex1Z.Beams)
		{
			int suaG0vnmgyw = b.N1?.Id ?? (-1);
			int UFkG0Bbwifd = b.N2?.Id ?? (-1);
			if (((suaG0vnmgyw <= 0 && UFkG0Bbwifd <= 0) || suaG0vnmgyw == UFkG0Bbwifd) && XlqG0n5Ex1Z.Nodes.Count > 0 && b.N1 != null && b.N2 != null)
			{
				HtNode htNode3 = XlqG0n5Ex1Z.Nodes.OrderBy((HtNode htNode5) => Math.Pow(htNode5.X - b.N1.X, 2.0) + Math.Pow(htNode5.Y - b.N1.Y, 2.0) + Math.Pow(htNode5.Z - b.N1.Z, 2.0)).FirstOrDefault();
				HtNode htNode4 = XlqG0n5Ex1Z.Nodes.OrderBy((HtNode htNode5) => Math.Pow(htNode5.X - b.N2.X, 2.0) + Math.Pow(htNode5.Y - b.N2.Y, 2.0) + Math.Pow(htNode5.Z - b.N2.Z, 2.0)).FirstOrDefault();
				if (htNode3 != null && htNode4 != null && htNode3.Id != htNode4.Id)
				{
					suaG0vnmgyw = htNode3.Id;
					UFkG0Bbwifd = htNode4.Id;
					b.N1 = htNode3;
					b.N2 = htNode4;
				}
			}
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Beams \r\n                    (Id, RevitId, PhysicalId, PhysicalUniqueId, PhysicalMark, Name, Story, N1Id, N2Id, Dir, AxisName, SpanIdx, AxisIdx, L, Width, Height, E, SectionName, IsStairBeam, IsNullSection, QSelfWeight, QWall, QSlab, QTotal, ClipStart, ClipEnd, X1, Y1, Z1, X2, Y2, Z2)\r\n                    VALUES (@id, @rid, @pid, @puid, @pmark, @name, @s, @n1, @n2, @dir, @axis, @span, @axidx, @l, @w, @h, @e, @sec, @sb, @nullsec, @qsw, @qw, @qsl, @qtot, @cs, @ce, @x1, @y1, @z1, @x2, @y2, @z2);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", b.Id);
				oLQNKxJ99Q7(cmd, "@rid", b.RevitId);
				oLQNKxJ99Q7(cmd, "@pid", b.PhysicalId);
				oLQNKxJ99Q7(cmd, "@puid", b.PhysicalUniqueId);
				oLQNKxJ99Q7(cmd, "@pmark", b.PhysicalMark);
				oLQNKxJ99Q7(cmd, "@name", b.Name);
				oLQNKxJ99Q7(cmd, "@s", b.Story);
				oLQNKxJ99Q7(cmd, "@n1", (suaG0vnmgyw < 0) ? DBNull.Value : ((object)suaG0vnmgyw));
				oLQNKxJ99Q7(cmd, "@n2", (UFkG0Bbwifd < 0) ? DBNull.Value : ((object)UFkG0Bbwifd));
				oLQNKxJ99Q7(cmd, "@dir", b.Dir);
				oLQNKxJ99Q7(cmd, "@axis", b.AxisName);
				oLQNKxJ99Q7(cmd, "@span", b.SpanIdx);
				oLQNKxJ99Q7(cmd, "@axidx", b.AxisIdx);
				oLQNKxJ99Q7(cmd, "@l", b.L);
				oLQNKxJ99Q7(cmd, "@w", b.Width);
				oLQNKxJ99Q7(cmd, "@h", b.Height);
				oLQNKxJ99Q7(cmd, "@e", b.E);
				oLQNKxJ99Q7(cmd, "@sec", b.SectionName);
				oLQNKxJ99Q7(cmd, "@sb", b.IsStairBeam ? 1 : 0);
				oLQNKxJ99Q7(cmd, "@nullsec", b.IsNullSection ? 1 : 0);
				oLQNKxJ99Q7(cmd, "@qsw", b.QSelfWeight);
				oLQNKxJ99Q7(cmd, "@qw", b.QWall);
				oLQNKxJ99Q7(cmd, "@qsl", b.QSlab);
				oLQNKxJ99Q7(cmd, "@qtot", b.QTotal);
				oLQNKxJ99Q7(cmd, "@cs", b.ClipStart);
				oLQNKxJ99Q7(cmd, "@ce", b.ClipEnd);
				double num = b.N1?.X ?? 0.0;
				double num2 = b.N1?.Y ?? 0.0;
				double num3 = b.N1?.Z ?? 0.0;
				double num4 = b.N2?.X ?? 0.0;
				double num5 = b.N2?.Y ?? 0.0;
				double num6 = b.N2?.Z ?? 0.0;
				if (Math.Abs(num - num4) < 0.0001 && Math.Abs(num2 - num5) < 0.0001 && Math.Abs(num3 - num6) < 0.0001)
				{
					double num7 = ((b.L <= 0.1) ? 4.0 : b.L);
					if (b.Dir == "X")
					{
						num4 = num + num7;
					}
					else if (!(b.Dir == "Y"))
					{
						HtPhysicalBeamDto htPhysicalBeamDto = XlqG0n5Ex1Z.PhysicalBeams.FirstOrDefault((HtPhysicalBeamDto p) =>
						{
							if (p.Id == b.PhysicalId)
							{
								return true;
							}
							return !string.IsNullOrEmpty(b.PhysicalMark) && p.Mark == b.PhysicalMark;
						});
						if (htPhysicalBeamDto == null)
						{
							num4 = num + num7;
						}
						else
						{
							num = htPhysicalBeamDto.X1;
							num2 = htPhysicalBeamDto.Y1;
							num4 = htPhysicalBeamDto.X2;
							num5 = htPhysicalBeamDto.Y2;
						}
					}
					else
					{
						num5 = num2 + num7;
					}
				}
				oLQNKxJ99Q7(cmd, "@x1", num);
				oLQNKxJ99Q7(cmd, "@y1", num2);
				oLQNKxJ99Q7(cmd, "@z1", num3);
				oLQNKxJ99Q7(cmd, "@x2", num4);
				oLQNKxJ99Q7(cmd, "@y2", num5);
				oLQNKxJ99Q7(cmd, "@z2", num6);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Slabs;");
		foreach (HtSlab s in XlqG0n5Ex1Z.Slabs)
		{
			string Lc0G0wAIC8e = JsonConvert.SerializeObject(s.Boundary);
			string hMeG0QDI69l = JsonConvert.SerializeObject(s.Holes);
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Slabs \r\n                    (Id, RevitId, Name, Story, Bay, X1, X2, Y1, Y2, HasOpening, Thickness, E, QDead, QLive, BoundaryJson, HolesJson)\r\n                    VALUES (@id, @rid, @name, @s, @bay, @x1, @x2, @y1, @y2, @ho, @thk, @e, @qd, @ql, @bj, @hj);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", s.Id);
				oLQNKxJ99Q7(cmd, "@rid", s.RevitId);
				oLQNKxJ99Q7(cmd, "@name", s.Name);
				oLQNKxJ99Q7(cmd, "@s", s.Story);
				oLQNKxJ99Q7(cmd, "@bay", s.Bay);
				oLQNKxJ99Q7(cmd, "@x1", s.X1);
				oLQNKxJ99Q7(cmd, "@x2", s.X2);
				oLQNKxJ99Q7(cmd, "@y1", s.Y1);
				oLQNKxJ99Q7(cmd, "@y2", s.Y2);
				oLQNKxJ99Q7(cmd, "@ho", s.HasOpening ? 1 : 0);
				oLQNKxJ99Q7(cmd, "@thk", s.Thickness);
				oLQNKxJ99Q7(cmd, "@e", s.E);
				oLQNKxJ99Q7(cmd, "@qd", s.QDead);
				oLQNKxJ99Q7(cmd, "@ql", s.QLive);
				oLQNKxJ99Q7(cmd, "@bj", Lc0G0wAIC8e);
				oLQNKxJ99Q7(cmd, "@hj", hMeG0QDI69l);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_PhysicalBeams;");
		foreach (HtPhysicalBeamDto OVVG0LKeVtL in XlqG0n5Ex1Z.PhysicalBeams)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_PhysicalBeams \r\n                    (Id, Mark, SectionName, X1, Y1, X2, Y2, LocX1, LocY1, LocX2, LocY2, YOffset, Width, Height, Story, LevelName)\r\n                    VALUES (@id, @mark, @sec, @x1, @y1, @x2, @y2, @lx1, @ly1, @lx2, @ly2, @yoff, @w, @h, @s, @lvl);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", OVVG0LKeVtL.Id);
				oLQNKxJ99Q7(cmd, "@mark", OVVG0LKeVtL.Mark);
				oLQNKxJ99Q7(cmd, "@sec", OVVG0LKeVtL.SectionName);
				oLQNKxJ99Q7(cmd, "@x1", OVVG0LKeVtL.X1);
				oLQNKxJ99Q7(cmd, "@y1", OVVG0LKeVtL.Y1);
				oLQNKxJ99Q7(cmd, "@x2", OVVG0LKeVtL.X2);
				oLQNKxJ99Q7(cmd, "@y2", OVVG0LKeVtL.Y2);
				oLQNKxJ99Q7(cmd, "@lx1", OVVG0LKeVtL.LocX1);
				oLQNKxJ99Q7(cmd, "@ly1", OVVG0LKeVtL.LocY1);
				oLQNKxJ99Q7(cmd, "@lx2", OVVG0LKeVtL.LocX2);
				oLQNKxJ99Q7(cmd, "@ly2", OVVG0LKeVtL.LocY2);
				oLQNKxJ99Q7(cmd, "@yoff", OVVG0LKeVtL.YOffset);
				oLQNKxJ99Q7(cmd, "@w", OVVG0LKeVtL.Width);
				oLQNKxJ99Q7(cmd, "@h", OVVG0LKeVtL.Height);
				oLQNKxJ99Q7(cmd, "@s", OVVG0LKeVtL.Story);
				oLQNKxJ99Q7(cmd, "@lvl", OVVG0LKeVtL.LevelName);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_PhysicalColumns;");
		foreach (HtPhysicalColumnDto XvKG0is1qU7 in XlqG0n5Ex1Z.PhysicalColumns)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_PhysicalColumns \r\n                    (Id, Mark, SectionName, X, Y, Width, Height, RotationDeg, Story, TopStory, LevelName)\r\n                    VALUES (@id, @mark, @sec, @x, @y, @w, @h, @rot, @s, @tops, @lvl);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", XvKG0is1qU7.Id);
				oLQNKxJ99Q7(cmd, "@mark", XvKG0is1qU7.Mark);
				oLQNKxJ99Q7(cmd, "@sec", XvKG0is1qU7.SectionName);
				oLQNKxJ99Q7(cmd, "@x", XvKG0is1qU7.X);
				oLQNKxJ99Q7(cmd, "@y", XvKG0is1qU7.Y);
				oLQNKxJ99Q7(cmd, "@w", XvKG0is1qU7.Width);
				oLQNKxJ99Q7(cmd, "@h", XvKG0is1qU7.Height);
				oLQNKxJ99Q7(cmd, "@rot", XvKG0is1qU7.RotationDeg);
				oLQNKxJ99Q7(cmd, "@s", XvKG0is1qU7.Story);
				oLQNKxJ99Q7(cmd, "@tops", XvKG0is1qU7.TopStory);
				oLQNKxJ99Q7(cmd, "@lvl", XvKG0is1qU7.LevelName);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_StoryMasses;");
		if (XlqG0n5Ex1Z.StoryMasses == null)
		{
			return;
		}
		foreach (HtStoryMass SNDG0laM5Dg in XlqG0n5Ex1Z.StoryMasses)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_StoryMasses \r\n                        (StoryIndex, StoryName, Elevation, StoryHeight, MassDead, MassLive, TotalMass, Xcm, Ycm, Bx, By, Kx, Ky, Fx, Fy, Kze)\r\n                        VALUES (@sidx, @name, @elev, @h, @md, @ml, @tm, @xcm, @ycm, @bx, @by, @kx, @ky, @fx, @fy, @kze);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@sidx", SNDG0laM5Dg.StoryIndex);
				oLQNKxJ99Q7(cmd, "@name", SNDG0laM5Dg.StoryName);
				oLQNKxJ99Q7(cmd, "@elev", SNDG0laM5Dg.Elevation);
				oLQNKxJ99Q7(cmd, "@h", SNDG0laM5Dg.StoryHeight);
				oLQNKxJ99Q7(cmd, "@md", SNDG0laM5Dg.MassDead);
				oLQNKxJ99Q7(cmd, "@ml", SNDG0laM5Dg.MassLive);
				oLQNKxJ99Q7(cmd, "@tm", SNDG0laM5Dg.TotalMass);
				oLQNKxJ99Q7(cmd, "@xcm", SNDG0laM5Dg.Xcm);
				oLQNKxJ99Q7(cmd, "@ycm", SNDG0laM5Dg.Ycm);
				oLQNKxJ99Q7(cmd, "@bx", SNDG0laM5Dg.Bx);
				oLQNKxJ99Q7(cmd, "@by", SNDG0laM5Dg.By);
				oLQNKxJ99Q7(cmd, "@kx", SNDG0laM5Dg.Kx);
				oLQNKxJ99Q7(cmd, "@ky", SNDG0laM5Dg.Ky);
				oLQNKxJ99Q7(cmd, "@fx", SNDG0laM5Dg.Fx);
				oLQNKxJ99Q7(cmd, "@fy", SNDG0laM5Dg.Fy);
				oLQNKxJ99Q7(cmd, "@kze", SNDG0laM5Dg.Kze);
			});
		}
	}

	private static void U27NKcVIPbc(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		HtFemEngine engine = hTAnalysisViewModel_0.Engine;
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_LoadCases;");
		foreach (HtRevitLoadCase gRCG0r4q8Uy in engine.RevitLoadCases)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_LoadCases \r\n                    (Id, Name, Nature, SelfWeightMultiplier, IsSelfWeight, LineLoadsCount, AreaLoadsCount)\r\n                    VALUES (@id, @name, @nat, @swm, @isw, @llc, @alc);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", gRCG0r4q8Uy.Id);
				oLQNKxJ99Q7(cmd, "@name", gRCG0r4q8Uy.Name);
				oLQNKxJ99Q7(cmd, "@nat", gRCG0r4q8Uy.Nature);
				oLQNKxJ99Q7(cmd, "@swm", gRCG0r4q8Uy.SelfWeightMultiplier);
				oLQNKxJ99Q7(cmd, "@isw", gRCG0r4q8Uy.IsSelfWeight ? 1 : 0);
				oLQNKxJ99Q7(cmd, "@llc", gRCG0r4q8Uy.LineLoadsCount);
				oLQNKxJ99Q7(cmd, "@alc", gRCG0r4q8Uy.AreaLoadsCount);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_LoadCombinations;");
		foreach (HtRevitLoadCombination TCoG007N5Ns in engine.RevitCombinations)
		{
			string RgjG02ZB9Gp = JsonConvert.SerializeObject(TCoG007N5Ns.Components);
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_LoadCombinations \r\n                    (Id, Name, Type, State, IsRun, FormulaDisplay, ComponentsJson)\r\n                    VALUES (@id, @name, @type, @state, @isrun, @fdisp, @comp);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", TCoG007N5Ns.Id);
				oLQNKxJ99Q7(cmd, "@name", TCoG007N5Ns.Name);
				oLQNKxJ99Q7(cmd, "@type", TCoG007N5Ns.Type);
				oLQNKxJ99Q7(cmd, "@state", TCoG007N5Ns.State);
				oLQNKxJ99Q7(cmd, "@isrun", TCoG007N5Ns.IsRun ? 1 : 0);
				oLQNKxJ99Q7(cmd, "@fdisp", TCoG007N5Ns.FormulaDisplay);
				oLQNKxJ99Q7(cmd, "@comp", RgjG02ZB9Gp);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_BeamLineLoads;");
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_BeamPartialLoads;");
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_BeamPointLoads;");
		foreach (HtBeam b in engine.Beams)
		{
			foreach (KeyValuePair<string, double> UdbG0IryYTm in b.CaseLineLoads)
			{
				fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_BeamLineLoads (BeamId, CaseName, Q) VALUES (@bid, @cname, @q);", (IDbCommand cmd) =>
				{
					oLQNKxJ99Q7(cmd, "@bid", b.Id);
					oLQNKxJ99Q7(cmd, "@cname", UdbG0IryYTm.Key);
					oLQNKxJ99Q7(cmd, "@q", UdbG0IryYTm.Value);
				});
			}
			foreach (HtBeamPartialLoad sLBG0W1ShbN in b.PartialLoads)
			{
				fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_BeamPartialLoads \r\n                        (BeamId, CaseName, Q, StartOffset, Length, Description)\r\n                        VALUES (@bid, @cname, @q, @start, @len, @desc);", (IDbCommand cmd) =>
				{
					oLQNKxJ99Q7(cmd, "@bid", b.Id);
					oLQNKxJ99Q7(cmd, "@cname", sLBG0W1ShbN.LoadCase);
					oLQNKxJ99Q7(cmd, "@q", sLBG0W1ShbN.Q);
					oLQNKxJ99Q7(cmd, "@start", sLBG0W1ShbN.StartOffset);
					oLQNKxJ99Q7(cmd, "@len", sLBG0W1ShbN.Length);
					oLQNKxJ99Q7(cmd, "@desc", sLBG0W1ShbN.Description);
				});
			}
			if (b.PointLoads == null)
			{
				continue;
			}
			foreach (HtPointLoad E7sG0uAX43I in b.PointLoads)
			{
				fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_BeamPointLoads (BeamId, DistanceFromN1, P, NodeId) VALUES (@bid, @dist, @p, @nid);", (IDbCommand cmd) =>
				{
					oLQNKxJ99Q7(cmd, "@bid", b.Id);
					oLQNKxJ99Q7(cmd, "@dist", E7sG0uAX43I.DistanceFromN1);
					oLQNKxJ99Q7(cmd, "@p", E7sG0uAX43I.P);
					oLQNKxJ99Q7(cmd, "@nid", E7sG0uAX43I.Node?.Id);
				});
			}
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_SlabLoads;");
		foreach (HtSlab s in engine.Slabs)
		{
			foreach (KeyValuePair<string, double> XsMG0OPfg2v in s.CaseLoads)
			{
				fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_SlabLoads (SlabId, CaseName, Q) VALUES (@sid, @cname, @q);", (IDbCommand cmd) =>
				{
					oLQNKxJ99Q7(cmd, "@sid", s.Id);
					oLQNKxJ99Q7(cmd, "@cname", XsMG0OPfg2v.Key);
					oLQNKxJ99Q7(cmd, "@q", XsMG0OPfg2v.Value);
				});
			}
		}
	}

	private static void e16NKTZNiMw(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		HtFemEngine engine = hTAnalysisViewModel_0.Engine;
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Results_CaseSnapshots;");
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Results_BeamSummary;");
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Results_ColumnForces;");
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Results_Displacements;");
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Results_Reactions;");
		if (engine.CaseResultsCache == null || engine.CaseResultsCache.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, HtCaseResultSnapshot> item in engine.CaseResultsCache)
		{
			string MQWGraagubV = item.Key;
			HtCaseResultSnapshot uOeGrK9DAlK = item.Value;
			if (uOeGrK9DAlK == null)
			{
				continue;
			}
			string IoKGrEMf2Da = JsonConvert.SerializeObject(uOeGrK9DAlK);
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Results_CaseSnapshots \r\n                    (ComboName, Residual, TotalForceX, TotalForceY, TotalForceZ, TotalReactionX, TotalReactionY, TotalReactionZ, SnapshotJson)\r\n                    VALUES (@cb, @res, @tfx, @tfy, @tfz, @trx, @try, @trz, @json);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@cb", MQWGraagubV);
				oLQNKxJ99Q7(cmd, "@res", uOeGrK9DAlK.Residual);
				oLQNKxJ99Q7(cmd, "@tfx", uOeGrK9DAlK.TotalForce.X);
				oLQNKxJ99Q7(cmd, "@tfy", uOeGrK9DAlK.TotalForce.Y);
				oLQNKxJ99Q7(cmd, "@tfz", uOeGrK9DAlK.TotalForce.Z);
				oLQNKxJ99Q7(cmd, "@trx", uOeGrK9DAlK.TotalReaction.X);
				oLQNKxJ99Q7(cmd, "@try", uOeGrK9DAlK.TotalReaction.Y);
				oLQNKxJ99Q7(cmd, "@trz", uOeGrK9DAlK.TotalReaction.Z);
				oLQNKxJ99Q7(cmd, "@json", IoKGrEMf2Da);
			});
			if (uOeGrK9DAlK.Beams != null)
			{
				foreach (var b in uOeGrK9DAlK.Beams)
				{
					fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT OR REPLACE INTO tbl_Results_BeamSummary \r\n                            (ComboName, BeamId, Mleft, Mright, Mmid, Vleft, Vright, N, Mmax, Vmax, MleftCenter, MrightCenter)\r\n                            VALUES (@cb, @bid, @ml, @mr, @mm, @vl, @vr, @n, @mmax, @vmax, @mlc, @mrc);", (IDbCommand cmd) =>
					{
						oLQNKxJ99Q7(cmd, "@cb", MQWGraagubV);
						oLQNKxJ99Q7(cmd, "@bid", b.BeamId);
						oLQNKxJ99Q7(cmd, "@ml", b.Mleft);
						oLQNKxJ99Q7(cmd, "@mr", b.Mright);
						oLQNKxJ99Q7(cmd, "@mm", b.Mmid);
						oLQNKxJ99Q7(cmd, "@vl", b.Vleft);
						oLQNKxJ99Q7(cmd, "@vr", b.Vright);
						oLQNKxJ99Q7(cmd, "@n", b.N);
						oLQNKxJ99Q7(cmd, "@mmax", b.Mmax);
						oLQNKxJ99Q7(cmd, "@vmax", b.Vmax);
						oLQNKxJ99Q7(cmd, "@mlc", b.MleftCenter);
						oLQNKxJ99Q7(cmd, "@mrc", b.MrightCenter);
					});
					if (b.Stations == null)
					{
						continue;
					}
					for (int WROGrkWsUtu = 0; WROGrkWsUtu < b.Stations.Count; WROGrkWsUtu++)
					{
						HtStationForce kGmGrYeQGL4 = b.Stations[WROGrkWsUtu];
						fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT OR REPLACE INTO tbl_Results_BeamStations \r\n                                    (ComboName, BeamId, StationIndex, X, M, V, N, M2, V3, T, IsMeshNode)\r\n                                    VALUES (@cb, @bid, @sidx, @x, @m, @v, @n, @m2, @v3, @t, @imn);", (IDbCommand cmd) =>
						{
							oLQNKxJ99Q7(cmd, "@cb", MQWGraagubV);
							oLQNKxJ99Q7(cmd, "@bid", b.BeamId);
							oLQNKxJ99Q7(cmd, "@sidx", WROGrkWsUtu);
							oLQNKxJ99Q7(cmd, "@x", kGmGrYeQGL4.X);
							oLQNKxJ99Q7(cmd, "@m", kGmGrYeQGL4.M);
							oLQNKxJ99Q7(cmd, "@v", kGmGrYeQGL4.V);
							oLQNKxJ99Q7(cmd, "@n", kGmGrYeQGL4.N);
							oLQNKxJ99Q7(cmd, "@m2", kGmGrYeQGL4.M2);
							oLQNKxJ99Q7(cmd, "@v3", kGmGrYeQGL4.V3);
							oLQNKxJ99Q7(cmd, "@t", kGmGrYeQGL4.T);
							oLQNKxJ99Q7(cmd, "@imn", kGmGrYeQGL4.IsMeshNode ? 1 : 0);
						});
					}
				}
			}
			if (uOeGrK9DAlK.Columns != null)
			{
				foreach (var c in uOeGrK9DAlK.Columns)
				{
					fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT OR REPLACE INTO tbl_Results_ColumnForces \r\n                            (ComboName, ColumnId, N, Mtop, Mbot, V, M3Top, M3Bot, M2Top, M2Bot)\r\n                            VALUES (@cb, @cid, @n, @mtop, @mbot, @v, @m3t, @m3b, @m2t, @m2b);", (IDbCommand cmd) =>
					{
						oLQNKxJ99Q7(cmd, "@cb", MQWGraagubV);
						oLQNKxJ99Q7(cmd, "@cid", c.ColId);
						oLQNKxJ99Q7(cmd, "@n", c.N);
						oLQNKxJ99Q7(cmd, "@mtop", c.Mtop);
						oLQNKxJ99Q7(cmd, "@mbot", c.Mbot);
						oLQNKxJ99Q7(cmd, "@v", c.V);
						oLQNKxJ99Q7(cmd, "@m3t", c.M3Top);
						oLQNKxJ99Q7(cmd, "@m3b", c.M3Bot);
						oLQNKxJ99Q7(cmd, "@m2t", c.M2Top);
						oLQNKxJ99Q7(cmd, "@m2b", c.M2Bot);
					});
				}
			}
			if (uOeGrK9DAlK.Nodes == null)
			{
				continue;
			}
			foreach (var n in uOeGrK9DAlK.Nodes)
			{
				double LtwGXnLcvmQ = ((n.U != null && n.U.Length != 0) ? n.U[0] : 0.0);
				double A2pGXs9GP8N = ((n.U != null && n.U.Length > 1) ? n.U[1] : 0.0);
				double pAcGXH8JEIl = ((n.U == null || n.U.Length <= 2) ? 0.0 : n.U[2]);
				double w5IGXUSxFU9 = ((n.Reaction != null && n.Reaction.Length != 0) ? n.Reaction[0] : 0.0);
				double fy = ((n.Reaction != null && n.Reaction.Length > 1) ? n.Reaction[1] : 0.0);
				double KgyGXLWa8QS = ((n.Reaction == null || n.Reaction.Length <= 2) ? 0.0 : n.Reaction[2]);
				double VYAGXCql9vq = ((n.Reaction == null || n.Reaction.Length <= 3) ? 0.0 : n.Reaction[3]);
				double QsjGXiIABTJ = ((n.Reaction == null || n.Reaction.Length <= 4) ? 0.0 : n.Reaction[4]);
				double t8AGXeu7YW0 = ((n.Reaction != null && n.Reaction.Length > 5) ? n.Reaction[5] : 0.0);
				fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT OR REPLACE INTO tbl_Results_Displacements \r\n                            (ComboName, NodeId, Ux, Uy, Uz) VALUES (@cb, @nid, @ux, @uy, @uz);", (IDbCommand cmd) =>
				{
					oLQNKxJ99Q7(cmd, "@cb", MQWGraagubV);
					oLQNKxJ99Q7(cmd, "@nid", n.NodeId);
					oLQNKxJ99Q7(cmd, "@ux", LtwGXnLcvmQ);
					oLQNKxJ99Q7(cmd, "@uy", A2pGXs9GP8N);
					oLQNKxJ99Q7(cmd, "@uz", pAcGXH8JEIl);
				});
				if (!(Math.Abs(w5IGXUSxFU9) <= 0.0001) || Math.Abs(fy) > 0.0001 || Math.Abs(KgyGXLWa8QS) > 0.0001)
				{
					fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT OR REPLACE INTO tbl_Results_Reactions \r\n                                (ComboName, NodeId, Fx, Fy, Fz, Mx, My, Mz) VALUES (@cb, @nid, @fx, @fy, @fz, @mx, @my, @mz);", (IDbCommand cmd) =>
					{
						oLQNKxJ99Q7(cmd, "@cb", MQWGraagubV);
						oLQNKxJ99Q7(cmd, "@nid", n.NodeId);
						oLQNKxJ99Q7(cmd, "@fx", w5IGXUSxFU9);
						oLQNKxJ99Q7(cmd, "@fy", fy);
						oLQNKxJ99Q7(cmd, "@fz", KgyGXLWa8QS);
						oLQNKxJ99Q7(cmd, "@mx", VYAGXCql9vq);
						oLQNKxJ99Q7(cmd, "@my", QsjGXiIABTJ);
						oLQNKxJ99Q7(cmd, "@mz", t8AGXeu7YW0);
					});
				}
			}
		}
	}

	private static void T3DNK3EGcSx(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		HtFemEngine engine = hTAnalysisViewModel_0.Engine;
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Design_BeamRebar;");
		foreach (HtBeam b in engine.Beams)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Design_BeamRebar \r\n                    (BeamId, RebarTopLeft, RebarTopMid, RebarTopRight, RebarBottomLeft, RebarBottomMid, RebarBottomRight, RebarStirrup, RebarStirrupLeft, RebarStirrupMid, RebarStirrupRight, AsReqLeft, AsReqMid, AsReqRight, Mleft, Mmid, Mright, Vleft, Vright, N)\r\n                    VALUES (@id, @tl, @tm, @tr, @bl, @bm, @br, @st, @stl, @stm, @str, @asl, @asm, @asr, @ml, @mm, @mr, @vl, @vr, @n);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", b.Id);
				oLQNKxJ99Q7(cmd, "@tl", b.RebarTopLeft);
				oLQNKxJ99Q7(cmd, "@tm", b.RebarTopMid);
				oLQNKxJ99Q7(cmd, "@tr", b.RebarTopRight);
				oLQNKxJ99Q7(cmd, "@bl", b.RebarBottomLeft);
				oLQNKxJ99Q7(cmd, "@bm", b.RebarBottomMid);
				oLQNKxJ99Q7(cmd, "@br", b.RebarBottomRight);
				oLQNKxJ99Q7(cmd, "@st", b.RebarStirrup);
				oLQNKxJ99Q7(cmd, "@stl", b.RebarStirrupLeft);
				oLQNKxJ99Q7(cmd, "@stm", b.RebarStirrupMid);
				oLQNKxJ99Q7(cmd, "@str", b.RebarStirrupRight);
				oLQNKxJ99Q7(cmd, "@asl", b.AsReqLeft);
				oLQNKxJ99Q7(cmd, "@asm", b.AsReqMid);
				oLQNKxJ99Q7(cmd, "@asr", b.AsReqRight);
				oLQNKxJ99Q7(cmd, "@ml", b.Mleft);
				oLQNKxJ99Q7(cmd, "@mm", b.Mmid);
				oLQNKxJ99Q7(cmd, "@mr", b.Mright);
				oLQNKxJ99Q7(cmd, "@vl", b.Vleft);
				oLQNKxJ99Q7(cmd, "@vr", b.Vright);
				oLQNKxJ99Q7(cmd, "@n", b.N);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Design_ColumnRebar;");
		foreach (HtColumn c in engine.Columns)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Design_ColumnRebar \r\n                    (ColumnId, RebarNx, RebarNy, RebarDiameter, SafetyFactor, AsRequiredCm2, IsDesigned, N, M3_top, M3_bot, M2_top, M2_bot, V)\r\n                    VALUES (@id, @rnx, @rny, @rdia, @sf, @asreq, @isdes, @n, @m3t, @m3b, @m2t, @m2b, @v);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", c.Id);
				oLQNKxJ99Q7(cmd, "@rnx", c.RebarNx);
				oLQNKxJ99Q7(cmd, "@rny", c.RebarNy);
				oLQNKxJ99Q7(cmd, "@rdia", c.RebarDiameter);
				oLQNKxJ99Q7(cmd, "@sf", c.SafetyFactor);
				oLQNKxJ99Q7(cmd, "@asreq", c.AsRequiredCm2);
				oLQNKxJ99Q7(cmd, "@isdes", c.IsDesigned ? 1 : 0);
				oLQNKxJ99Q7(cmd, "@n", c.N);
				oLQNKxJ99Q7(cmd, "@m3t", c.M3_top);
				oLQNKxJ99Q7(cmd, "@m3b", c.M3_bot);
				oLQNKxJ99Q7(cmd, "@m2t", c.M2_top);
				oLQNKxJ99Q7(cmd, "@m2b", c.M2_bot);
				oLQNKxJ99Q7(cmd, "@v", c.V);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_DesignStrips;");
		foreach (SlabDesignStrip Va8GXmMvkE8 in engine.DesignStrips)
		{
			string bFtGXj9op3c = JsonConvert.SerializeObject(Va8GXmMvkE8.Spans);
			string DQhGXNdGE8V = JsonConvert.SerializeObject(Va8GXmMvkE8.Extrema);
			string nNHGXcQkci0 = JsonConvert.SerializeObject(Va8GXmMvkE8.Stations);
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_DesignStrips \r\n                    (Id, Name, Story, Layer, StripType, StartX, StartY, EndX, EndY, WidthLeft, WidthRight, Thickness, MnegStart, MposMid, MnegEnd, Vmax, AsTopStart, AsBotMid, AsTopEnd, RebarTopStart, RebarBotMid, RebarTopEnd, FsTopStart, FsBotMid, FsTopEnd, CrackShort, CrackLong, CrackStatus, DeflectionVal, DeflectionLimit, DeflectionDisplay, DeflectionStatus, SpansJson, ExtremaJson, StationsJson)\r\n                    VALUES (@id, @name, @story, @layer, @type, @sx, @sy, @ex, @ey, @wl, @wr, @thk, @mns, @mpm, @mne, @vmax, @ats, @abm, @ate, @rts, @rbm, @rte, @fts, @fbm, @fte, @cs, @cl, @cstat, @dval, @dlim, @ddisp, @dstat, @spans, @extrema, @stations);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", Va8GXmMvkE8.Id);
				oLQNKxJ99Q7(cmd, "@name", Va8GXmMvkE8.Name);
				oLQNKxJ99Q7(cmd, "@story", Va8GXmMvkE8.Story);
				oLQNKxJ99Q7(cmd, "@layer", Va8GXmMvkE8.Layer);
				oLQNKxJ99Q7(cmd, "@type", Va8GXmMvkE8.StripType);
				oLQNKxJ99Q7(cmd, "@sx", Va8GXmMvkE8.StartX);
				oLQNKxJ99Q7(cmd, "@sy", Va8GXmMvkE8.StartY);
				oLQNKxJ99Q7(cmd, "@ex", Va8GXmMvkE8.EndX);
				oLQNKxJ99Q7(cmd, "@ey", Va8GXmMvkE8.EndY);
				oLQNKxJ99Q7(cmd, "@wl", Va8GXmMvkE8.WidthLeft);
				oLQNKxJ99Q7(cmd, "@wr", Va8GXmMvkE8.WidthRight);
				oLQNKxJ99Q7(cmd, "@thk", Va8GXmMvkE8.Thickness);
				oLQNKxJ99Q7(cmd, "@mns", Va8GXmMvkE8.MnegStart);
				oLQNKxJ99Q7(cmd, "@mpm", Va8GXmMvkE8.MposMid);
				oLQNKxJ99Q7(cmd, "@mne", Va8GXmMvkE8.MnegEnd);
				oLQNKxJ99Q7(cmd, "@vmax", Va8GXmMvkE8.Vmax);
				oLQNKxJ99Q7(cmd, "@ats", Va8GXmMvkE8.AsTopStart);
				oLQNKxJ99Q7(cmd, "@abm", Va8GXmMvkE8.AsBotMid);
				oLQNKxJ99Q7(cmd, "@ate", Va8GXmMvkE8.AsTopEnd);
				oLQNKxJ99Q7(cmd, "@rts", Va8GXmMvkE8.RebarTopStart);
				oLQNKxJ99Q7(cmd, "@rbm", Va8GXmMvkE8.RebarBotMid);
				oLQNKxJ99Q7(cmd, "@rte", Va8GXmMvkE8.RebarTopEnd);
				oLQNKxJ99Q7(cmd, "@fts", Va8GXmMvkE8.FsTopStart);
				oLQNKxJ99Q7(cmd, "@fbm", Va8GXmMvkE8.FsBotMid);
				oLQNKxJ99Q7(cmd, "@fte", Va8GXmMvkE8.FsTopEnd);
				oLQNKxJ99Q7(cmd, "@cs", Va8GXmMvkE8.CrackShort);
				oLQNKxJ99Q7(cmd, "@cl", Va8GXmMvkE8.CrackLong);
				oLQNKxJ99Q7(cmd, "@cstat", Va8GXmMvkE8.CrackStatus);
				oLQNKxJ99Q7(cmd, "@dval", Va8GXmMvkE8.DeflectionVal);
				oLQNKxJ99Q7(cmd, "@dlim", Va8GXmMvkE8.DeflectionLimit);
				oLQNKxJ99Q7(cmd, "@ddisp", Va8GXmMvkE8.DeflectionDisplay);
				oLQNKxJ99Q7(cmd, "@dstat", Va8GXmMvkE8.DeflectionStatus);
				oLQNKxJ99Q7(cmd, "@spans", bFtGXj9op3c);
				oLQNKxJ99Q7(cmd, "@extrema", DQhGXNdGE8V);
				oLQNKxJ99Q7(cmd, "@stations", nNHGXcQkci0);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Design_SlabConfig;");
		if (engine.SlabRebarConfig != null)
		{
			string OyTGX3lec8c = JsonConvert.SerializeObject(engine.SlabRebarConfig);
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Design_SlabConfig (Key, Value) VALUES ('SlabRebarConfig', @v);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@v", OyTGX3lec8c);
			});
		}
	}

	private static void htNNKZS5mcZ(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		FoundationWorkspace pileFoundationEngine = hTAnalysisViewModel_0.PileFoundationEngine;
		FoundationWorkspace stripFoundationEngine = hTAnalysisViewModel_0.StripFoundationEngine;
		FoundationWorkspace singleFootingEngine = hTAnalysisViewModel_0.SingleFootingEngine;
		FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT2 = hTAnalysisViewModel_0.FoundationEngine ?? pileFoundationEngine;
		if (tJ0Ku2NvcgRpSI7lxVT2 == null)
		{
			return;
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "CREATE TABLE IF NOT EXISTS tbl_Foundation_Workspaces (\r\n                WorkspaceKind TEXT PRIMARY KEY,\r\n                SettingsJson TEXT,\r\n                BaseReactionsJson TEXT,\r\n                CombosJson TEXT,\r\n                ElementsJson TEXT,\r\n                MetadataJson TEXT\r\n            );");
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Foundation_Workspaces;");
		(string, FoundationWorkspace)[] array = new (string, FoundationWorkspace)[3]
		{
			("PILE", pileFoundationEngine),
			("STRIP", stripFoundationEngine),
			("SINGLE", singleFootingEngine)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (text, tJ0Ku2NvcgRpSI7lxVT3) = array[i];
			if (tJ0Ku2NvcgRpSI7lxVT3 != null)
			{
				tJ0Ku2NvcgRpSI7lxVT3.WorkspaceKind = text;
				DDxNKJmVhQP(idbConnection_0, idbTransaction_0, text, tJ0Ku2NvcgRpSI7lxVT3);
			}
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Foundation_Settings;");
		foreach (KeyValuePair<string, string> NpGGXPA7gUm in L4SNKPwE5XQ(tJ0Ku2NvcgRpSI7lxVT2))
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Foundation_Settings (Key, Value) VALUES (@k, @v);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@k", NpGGXPA7gUm.Key);
				oLQNKxJ99Q7(cmd, "@v", NpGGXPA7gUm.Value);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Foundation_StripFootings;");
		foreach (HtStripFootingModel JuHGXJfadQM in stripFoundationEngine.StripFootings)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Foundation_StripFootings \r\n                    (Id, Name, AxisName, StartColumnId, EndColumnId, X1, Y1, X2, Y2, BeamWidth, BeamHeight, FlangeWidth, FlangeThickness, IsCentric, BoundarySide, SoilModulusCz, SoilCapacityRtc, ConcreteGrade, PMax, PMin, PAvg, MLeft, MMid, MRight, VMax, GoverningCombo)\r\n                    VALUES (@id, @name, @axis, @scid, @ecid, @x1, @y1, @x2, @y2, @bw, @bh, @fw, @ft, @cent, @bs, @cz, @rtc, @grade, @pmax, @pmin, @pavg, @ml, @mm, @mr, @vmax, @gov);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", JuHGXJfadQM.Id);
				oLQNKxJ99Q7(cmd, "@name", JuHGXJfadQM.Name);
				oLQNKxJ99Q7(cmd, "@axis", JuHGXJfadQM.AxisName);
				oLQNKxJ99Q7(cmd, "@scid", JuHGXJfadQM.StartColumnId);
				oLQNKxJ99Q7(cmd, "@ecid", JuHGXJfadQM.EndColumnId);
				oLQNKxJ99Q7(cmd, "@x1", JuHGXJfadQM.X1);
				oLQNKxJ99Q7(cmd, "@y1", JuHGXJfadQM.Y1);
				oLQNKxJ99Q7(cmd, "@x2", JuHGXJfadQM.X2);
				oLQNKxJ99Q7(cmd, "@y2", JuHGXJfadQM.Y2);
				oLQNKxJ99Q7(cmd, "@bw", JuHGXJfadQM.BeamWidth);
				oLQNKxJ99Q7(cmd, "@bh", JuHGXJfadQM.BeamHeight);
				oLQNKxJ99Q7(cmd, "@fw", JuHGXJfadQM.FlangeWidth);
				oLQNKxJ99Q7(cmd, "@ft", JuHGXJfadQM.FlangeThickness);
				oLQNKxJ99Q7(cmd, "@cent", JuHGXJfadQM.IsCentric ? 1 : 0);
				oLQNKxJ99Q7(cmd, "@bs", JuHGXJfadQM.BoundarySide);
				oLQNKxJ99Q7(cmd, "@cz", JuHGXJfadQM.SoilModulusCz);
				oLQNKxJ99Q7(cmd, "@rtc", JuHGXJfadQM.SoilCapacityRtc);
				oLQNKxJ99Q7(cmd, "@grade", JuHGXJfadQM.ConcreteGrade);
				oLQNKxJ99Q7(cmd, "@pmax", JuHGXJfadQM.PMax);
				oLQNKxJ99Q7(cmd, "@pmin", JuHGXJfadQM.PMin);
				oLQNKxJ99Q7(cmd, "@pavg", JuHGXJfadQM.PAvg);
				oLQNKxJ99Q7(cmd, "@ml", JuHGXJfadQM.MLeft);
				oLQNKxJ99Q7(cmd, "@mm", JuHGXJfadQM.MMid);
				oLQNKxJ99Q7(cmd, "@mr", JuHGXJfadQM.MRight);
				oLQNKxJ99Q7(cmd, "@vmax", JuHGXJfadQM.VMax);
				oLQNKxJ99Q7(cmd, "@gov", JuHGXJfadQM.GoverningCombo);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Foundation_SoilBays;");
		foreach (HtSoilBay wN0GXb23POG in stripFoundationEngine.SoilBays)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Foundation_SoilBays \r\n                    (Id, Label, X1, Y1, X2, Y2, HoleX1, HoleY1, HoleX2, HoleY2)\r\n                    VALUES (@id, @lbl, @x1, @y1, @x2, @y2, @hx1, @hy1, @hx2, @hy2);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", wN0GXb23POG.Id);
				oLQNKxJ99Q7(cmd, "@lbl", wN0GXb23POG.Label);
				oLQNKxJ99Q7(cmd, "@x1", wN0GXb23POG.X1);
				oLQNKxJ99Q7(cmd, "@y1", wN0GXb23POG.Y1);
				oLQNKxJ99Q7(cmd, "@x2", wN0GXb23POG.X2);
				oLQNKxJ99Q7(cmd, "@y2", wN0GXb23POG.Y2);
				oLQNKxJ99Q7(cmd, "@hx1", wN0GXb23POG.HoleX1);
				oLQNKxJ99Q7(cmd, "@hy1", wN0GXb23POG.HoleY1);
				oLQNKxJ99Q7(cmd, "@hx2", wN0GXb23POG.HoleX2);
				oLQNKxJ99Q7(cmd, "@hy2", wN0GXb23POG.HoleY2);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Foundation_OuterPolygon;");
		foreach (HtOuterVertex JnWGXBeTnav in stripFoundationEngine.OuterPolygon)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Foundation_OuterPolygon (X, Y, Type) VALUES (@x, @y, @type);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@x", JnWGXBeTnav.X);
				oLQNKxJ99Q7(cmd, "@y", JnWGXBeTnav.Y);
				oLQNKxJ99Q7(cmd, "@type", JnWGXBeTnav.Type);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Foundation_TieBeams;");
		foreach (HtTieBeamModel MRbGXhTfNhW in pileFoundationEngine.TieBeams)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Foundation_TieBeams \r\n                    (Id, Name, StartCapId, EndCapId, X1, Y1, X2, Y2, Width, Height, ClearX1, ClearY1, ClearX2, ClearY2, HasClearSpan)\r\n                    VALUES (@id, @name, @scid, @ecid, @x1, @y1, @x2, @y2, @w, @h, @cx1, @cy1, @cx2, @cy2, @hcs);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", MRbGXhTfNhW.Id);
				oLQNKxJ99Q7(cmd, "@name", MRbGXhTfNhW.Name);
				oLQNKxJ99Q7(cmd, "@scid", MRbGXhTfNhW.StartCapId);
				oLQNKxJ99Q7(cmd, "@ecid", MRbGXhTfNhW.EndCapId);
				oLQNKxJ99Q7(cmd, "@x1", MRbGXhTfNhW.X1);
				oLQNKxJ99Q7(cmd, "@y1", MRbGXhTfNhW.Y1);
				oLQNKxJ99Q7(cmd, "@x2", MRbGXhTfNhW.X2);
				oLQNKxJ99Q7(cmd, "@y2", MRbGXhTfNhW.Y2);
				oLQNKxJ99Q7(cmd, "@w", MRbGXhTfNhW.Width);
				oLQNKxJ99Q7(cmd, "@h", MRbGXhTfNhW.Height);
				oLQNKxJ99Q7(cmd, "@cx1", MRbGXhTfNhW.ClearX1);
				oLQNKxJ99Q7(cmd, "@cy1", MRbGXhTfNhW.ClearY1);
				oLQNKxJ99Q7(cmd, "@cx2", MRbGXhTfNhW.ClearX2);
				oLQNKxJ99Q7(cmd, "@cy2", MRbGXhTfNhW.ClearY2);
				oLQNKxJ99Q7(cmd, "@hcs", MRbGXhTfNhW.HasClearSpan ? 1 : 0);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Foundation_PileCaps;");
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Foundation_Piles;");
		foreach (HtPileCapModel zC0GXQbVMPv in pileFoundationEngine.PileCaps)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Foundation_PileCaps \r\n                    (Id, ColumnId, ColumnName, Cx, Cy, Width, Length, Thickness, AngleDeg, ConcreteGrade, ColumnCenterX, ColumnCenterY, ColumnWidth, ColumnHeight, PresetType, EccentricityType, EdgeDistanceC0, PileShape, PileDiameter, PileSpacing, CapShapeType, IsFlippedX, IsFlippedY)\r\n                    VALUES (@id, @cid, @cname, @cx, @cy, @w, @l, @thk, @deg, @grade, @ccx, @ccy, @cw, @ch, @pt, @et, @c0, @pshape, @pdia, @psp, @cshape, @fx, @fy);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", zC0GXQbVMPv.Id);
				oLQNKxJ99Q7(cmd, "@cid", zC0GXQbVMPv.ColumnId);
				oLQNKxJ99Q7(cmd, "@cname", zC0GXQbVMPv.ColumnName);
				oLQNKxJ99Q7(cmd, "@cx", zC0GXQbVMPv.Cx);
				oLQNKxJ99Q7(cmd, "@cy", zC0GXQbVMPv.Cy);
				oLQNKxJ99Q7(cmd, "@w", zC0GXQbVMPv.Width);
				oLQNKxJ99Q7(cmd, "@l", zC0GXQbVMPv.Length);
				oLQNKxJ99Q7(cmd, "@thk", zC0GXQbVMPv.Thickness);
				oLQNKxJ99Q7(cmd, "@deg", zC0GXQbVMPv.AngleDeg);
				oLQNKxJ99Q7(cmd, "@grade", zC0GXQbVMPv.ConcreteGrade);
				oLQNKxJ99Q7(cmd, "@ccx", zC0GXQbVMPv.ColumnCenterX);
				oLQNKxJ99Q7(cmd, "@ccy", zC0GXQbVMPv.ColumnCenterY);
				oLQNKxJ99Q7(cmd, "@cw", zC0GXQbVMPv.ColumnWidth);
				oLQNKxJ99Q7(cmd, "@ch", zC0GXQbVMPv.ColumnHeight);
				oLQNKxJ99Q7(cmd, "@pt", zC0GXQbVMPv.PresetType);
				oLQNKxJ99Q7(cmd, "@et", zC0GXQbVMPv.EccentricityType);
				oLQNKxJ99Q7(cmd, "@c0", zC0GXQbVMPv.EdgeDistanceC0);
				oLQNKxJ99Q7(cmd, "@pshape", zC0GXQbVMPv.PileShape);
				oLQNKxJ99Q7(cmd, "@pdia", zC0GXQbVMPv.PileDiameter);
				oLQNKxJ99Q7(cmd, "@psp", zC0GXQbVMPv.PileSpacing);
				oLQNKxJ99Q7(cmd, "@cshape", zC0GXQbVMPv.CapShapeType);
				oLQNKxJ99Q7(cmd, "@fx", zC0GXQbVMPv.IsFlippedX ? 1 : 0);
				oLQNKxJ99Q7(cmd, "@fy", zC0GXQbVMPv.IsFlippedY ? 1 : 0);
			});
		}
		foreach (HtPileModel p in pileFoundationEngine.AllPiles)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Foundation_Piles \r\n                    (Id, PileCapId, X, Y, Diameter, Rallow, Kz, ActualForce, SettlementMm, GoverningCombo)\r\n                    VALUES (@id, @pcid, @x, @y, @dia, @ra, @kz, @af, @sm, @gov);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@id", p.Id);
				oLQNKxJ99Q7(cmd, "@pcid", p.PileCapId);
				oLQNKxJ99Q7(cmd, "@x", p.X);
				oLQNKxJ99Q7(cmd, "@y", p.Y);
				oLQNKxJ99Q7(cmd, "@dia", p.Diameter);
				oLQNKxJ99Q7(cmd, "@ra", p.Rallow);
				oLQNKxJ99Q7(cmd, "@kz", p.Kz);
				oLQNKxJ99Q7(cmd, "@af", p.ActualForce);
				oLQNKxJ99Q7(cmd, "@sm", p.SettlementMm);
				oLQNKxJ99Q7(cmd, "@gov", p.GoverningCombo);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Foundation_BaseReactions;");
		foreach (HtColumnBaseReaction GWEGXXRuqKb in tJ0Ku2NvcgRpSI7lxVT2.AllBaseReactions)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Foundation_BaseReactions \r\n                    (ColumnId, ColumnName, X, Y, Z, Width, Height, RotationDeg, ComboName, N, Mx, My, Vx, Vy)\r\n                    VALUES (@cid, @cname, @x, @y, @z, @w, @h, @rot, @cb, @n, @mx, @my, @vx, @vy);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@cid", GWEGXXRuqKb.ColumnId);
				oLQNKxJ99Q7(cmd, "@cname", GWEGXXRuqKb.ColumnName);
				oLQNKxJ99Q7(cmd, "@x", GWEGXXRuqKb.X);
				oLQNKxJ99Q7(cmd, "@y", GWEGXXRuqKb.Y);
				oLQNKxJ99Q7(cmd, "@z", GWEGXXRuqKb.Z);
				oLQNKxJ99Q7(cmd, "@w", GWEGXXRuqKb.Width);
				oLQNKxJ99Q7(cmd, "@h", GWEGXXRuqKb.Height);
				oLQNKxJ99Q7(cmd, "@rot", GWEGXXRuqKb.RotationDeg);
				oLQNKxJ99Q7(cmd, "@cb", GWEGXXRuqKb.ComboName);
				oLQNKxJ99Q7(cmd, "@n", GWEGXXRuqKb.N);
				oLQNKxJ99Q7(cmd, "@mx", GWEGXXRuqKb.Mx);
				oLQNKxJ99Q7(cmd, "@my", GWEGXXRuqKb.My);
				oLQNKxJ99Q7(cmd, "@vx", GWEGXXRuqKb.Vx);
				oLQNKxJ99Q7(cmd, "@vy", GWEGXXRuqKb.Vy);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Foundation_Combos;");
		foreach (HtFoundationComboItem R99GX2bMFPk in tJ0Ku2NvcgRpSI7lxVT2.FoundationCombos)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Foundation_Combos \r\n                    (Name, IsSelected, Type, FormulaDisplay)\r\n                    VALUES (@name, @sel, @type, @fdisp);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@name", R99GX2bMFPk.Name);
				oLQNKxJ99Q7(cmd, "@sel", R99GX2bMFPk.IsSelected ? 1 : 0);
				oLQNKxJ99Q7(cmd, "@type", R99GX2bMFPk.Type);
				oLQNKxJ99Q7(cmd, "@fdisp", R99GX2bMFPk.FormulaDisplay);
			});
		}
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "DELETE FROM tbl_Foundation_SingleFootings;");
		foreach (IsolatedFootingDesignRow NavGXIbZCjT in singleFootingEngine.SingleFootings)
		{
			fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT INTO tbl_Foundation_SingleFootings \r\n                    (ColumnId, ColumnName, X, Y, Z, ColWidth, ColHeight, ColRotationDeg, Lx, Ly, ThicknessH, DepthDf, CoverMm, ConcreteGrade, SteelGrade, SoilCapacityRtc, SoilGamma, SoilPhi, SoilC, GoverningCombo, N_ULS, Mx_ULS, My_ULS, N_SLS, Mx_SLS, Pmax, Pmin, Ptb, SettlementMm, Status, AsReqX, AsReqY, RebarChosenX, RebarChosenY)\r\n                    VALUES (@cid, @cname, @x, @y, @z, @cw, @ch, @crot, @lx, @ly, @th, @df, @cov, @cgrade, @sgrade, @rtc, @gamma, @phi, @c, @gov, @nuls, @mxuls, @myuls, @nsls, @mxsls, @pmax, @pmin, @ptb, @sm, @status, @asx, @asy, @rebx, @reby);", (IDbCommand cmd) =>
			{
				oLQNKxJ99Q7(cmd, "@cid", NavGXIbZCjT.ColumnId);
				oLQNKxJ99Q7(cmd, "@cname", NavGXIbZCjT.ColumnName);
				oLQNKxJ99Q7(cmd, "@x", NavGXIbZCjT.X);
				oLQNKxJ99Q7(cmd, "@y", NavGXIbZCjT.Y);
				oLQNKxJ99Q7(cmd, "@z", NavGXIbZCjT.Z);
				oLQNKxJ99Q7(cmd, "@cw", NavGXIbZCjT.ColWidth);
				oLQNKxJ99Q7(cmd, "@ch", NavGXIbZCjT.ColHeight);
				oLQNKxJ99Q7(cmd, "@crot", NavGXIbZCjT.ColRotationDeg);
				oLQNKxJ99Q7(cmd, "@lx", NavGXIbZCjT.Lx);
				oLQNKxJ99Q7(cmd, "@ly", NavGXIbZCjT.Ly);
				oLQNKxJ99Q7(cmd, "@th", NavGXIbZCjT.ThicknessH);
				oLQNKxJ99Q7(cmd, "@df", NavGXIbZCjT.DepthDf);
				oLQNKxJ99Q7(cmd, "@cov", NavGXIbZCjT.CoverMm);
				oLQNKxJ99Q7(cmd, "@cgrade", NavGXIbZCjT.ConcreteGrade);
				oLQNKxJ99Q7(cmd, "@sgrade", NavGXIbZCjT.SteelGrade);
				oLQNKxJ99Q7(cmd, "@rtc", NavGXIbZCjT.SoilCapacityRtc);
				oLQNKxJ99Q7(cmd, "@gamma", NavGXIbZCjT.SoilGamma);
				oLQNKxJ99Q7(cmd, "@phi", NavGXIbZCjT.SoilPhi);
				oLQNKxJ99Q7(cmd, "@c", NavGXIbZCjT.SoilC);
				oLQNKxJ99Q7(cmd, "@gov", NavGXIbZCjT.GoverningCombo);
				oLQNKxJ99Q7(cmd, "@nuls", NavGXIbZCjT.N_ULS);
				oLQNKxJ99Q7(cmd, "@mxuls", NavGXIbZCjT.Mx_ULS);
				oLQNKxJ99Q7(cmd, "@myuls", NavGXIbZCjT.My_ULS);
				oLQNKxJ99Q7(cmd, "@nsls", NavGXIbZCjT.N_SLS);
				oLQNKxJ99Q7(cmd, "@mxsls", NavGXIbZCjT.Mx_SLS);
				oLQNKxJ99Q7(cmd, "@pmax", NavGXIbZCjT.Pmax);
				oLQNKxJ99Q7(cmd, "@pmin", NavGXIbZCjT.Pmin);
				oLQNKxJ99Q7(cmd, "@ptb", NavGXIbZCjT.Ptb);
				oLQNKxJ99Q7(cmd, "@sm", NavGXIbZCjT.SettlementMm);
				oLQNKxJ99Q7(cmd, "@status", NavGXIbZCjT.Status);
				oLQNKxJ99Q7(cmd, "@asx", NavGXIbZCjT.AsReqX);
				oLQNKxJ99Q7(cmd, "@asy", NavGXIbZCjT.AsReqY);
				oLQNKxJ99Q7(cmd, "@rebx", NavGXIbZCjT.RebarChosenX);
				oLQNKxJ99Q7(cmd, "@reby", NavGXIbZCjT.RebarChosenY);
			});
		}
	}

	private static Dictionary<string, string> L4SNKPwE5XQ(FoundationWorkspace foundationWorkspace_0)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		return new Dictionary<string, string>
		{
			["DefaultStripBeamWidth"] = foundationWorkspace_0.DefaultStripBeamWidth.ToString("F3", invariantCulture),
			["DefaultStripBeamHeight"] = foundationWorkspace_0.DefaultStripBeamHeight.ToString("F3", invariantCulture),
			["DefaultStripFlangeWidth"] = foundationWorkspace_0.DefaultStripFlangeWidth.ToString("F3", invariantCulture),
			["DefaultStripFlangeThickness"] = foundationWorkspace_0.DefaultStripFlangeThickness.ToString("F3", invariantCulture),
			["DefaultStripRtc"] = foundationWorkspace_0.DefaultStripRtc.ToString("F1", invariantCulture),
			["DefaultSoilCz"] = foundationWorkspace_0.DefaultSoilCz.ToString("F1", invariantCulture),
			["StripDirectionMode"] = foundationWorkspace_0.StripDirectionMode ?? "both",
			["StripOuterWingMode"] = foundationWorkspace_0.StripOuterWingMode.ToString(),
			["ShowStripMiters"] = foundationWorkspace_0.ShowStripMiters.ToString(),
			["ShowStripHatch"] = foundationWorkspace_0.ShowStripHatch.ToString(),
			["ShowStripFlanges"] = foundationWorkspace_0.ShowStripFlanges.ToString(),
			["ShowStripBeamWebs"] = foundationWorkspace_0.ShowStripBeamWebs.ToString(),
			["DefaultCapHeight"] = foundationWorkspace_0.DefaultCapHeight.ToString("F3", invariantCulture),
			["DefaultPileKz"] = foundationWorkspace_0.DefaultPileKz.ToString("F1", invariantCulture),
			["DefaultRallow"] = foundationWorkspace_0.DefaultRallow.ToString("F1", invariantCulture),
			["DefaultPileDiameter"] = foundationWorkspace_0.DefaultPileDiameter.ToString("F3", invariantCulture),
			["DefaultPileShape"] = foundationWorkspace_0.DefaultPileShape ?? "Round",
			["DefaultEdgeDistanceC0"] = foundationWorkspace_0.DefaultEdgeDistanceC0.ToString("F3", invariantCulture),
			["DefaultPileSpacing"] = foundationWorkspace_0.DefaultPileSpacing.ToString("F3", invariantCulture),
			["DefaultBeamWidth"] = foundationWorkspace_0.DefaultBeamWidth.ToString("F3", invariantCulture),
			["DefaultBeamHeight"] = foundationWorkspace_0.DefaultBeamHeight.ToString("F3", invariantCulture),
			["DefaultSingleFootingHeight"] = foundationWorkspace_0.DefaultSingleFootingHeight.ToString("F3", invariantCulture),
			["DefaultSingleFootingDepth"] = foundationWorkspace_0.DefaultSingleFootingDepth.ToString("F3", invariantCulture),
			["DefaultSingleFootingRtc"] = foundationWorkspace_0.DefaultSingleFootingRtc.ToString("F1", invariantCulture),
			["DefaultSingleFootingConcrete"] = foundationWorkspace_0.DefaultSingleFootingConcrete ?? "B20",
			["DefaultSingleFootingSteel"] = foundationWorkspace_0.DefaultSingleFootingSteel ?? "CB300-V",
			["DefaultSingleFootingGamma"] = foundationWorkspace_0.DefaultSingleFootingGamma.ToString("F2", invariantCulture),
			["DefaultSingleFootingPhi"] = foundationWorkspace_0.DefaultSingleFootingPhi.ToString("F2", invariantCulture),
			["DefaultSingleFootingC"] = foundationWorkspace_0.DefaultSingleFootingC.ToString("F2", invariantCulture),
			["AutoUpdateReactionsBeforeFemSolve"] = foundationWorkspace_0.AutoUpdateReactionsBeforeFemSolve.ToString(),
			["SelectedCombo"] = foundationWorkspace_0.SelectedCombo ?? "UCOMBO1",
			["SelectedComboFilter"] = foundationWorkspace_0.SelectedComboFilter ?? "TAT CA",
			["IsSolved"] = foundationWorkspace_0.IsSolved.ToString()
		};
	}

	private static void hsyNKR7PORy(FoundationWorkspace foundationWorkspace_0, Dictionary<string, string> dictionary_0)
	{
		CultureInfo ORJGXSkdVBK = CultureInfo.InvariantCulture;
		if (TcDNKvBtxWf("DefaultStripBeamWidth", out var double_))
		{
			foundationWorkspace_0.DefaultStripBeamWidth = double_;
		}
		if (TcDNKvBtxWf("DefaultStripBeamHeight", out var double_2))
		{
			foundationWorkspace_0.DefaultStripBeamHeight = double_2;
		}
		if (TcDNKvBtxWf("DefaultStripFlangeWidth", out var double_3))
		{
			foundationWorkspace_0.DefaultStripFlangeWidth = double_3;
		}
		if (TcDNKvBtxWf("DefaultStripFlangeThickness", out var double_4))
		{
			foundationWorkspace_0.DefaultStripFlangeThickness = double_4;
		}
		if (TcDNKvBtxWf("DefaultStripRtc", out var double_5))
		{
			foundationWorkspace_0.DefaultStripRtc = double_5;
		}
		if (TcDNKvBtxWf("DefaultSoilCz", out var double_6))
		{
			foundationWorkspace_0.DefaultSoilCz = double_6;
		}
		if (dictionary_0.TryGetValue("StripDirectionMode", out var value) && !string.IsNullOrEmpty(value))
		{
			foundationWorkspace_0.StripDirectionMode = value;
		}
		if (uNANKBQ25Ce("StripOuterWingMode", out var bool_))
		{
			foundationWorkspace_0.StripOuterWingMode = bool_;
		}
		if (uNANKBQ25Ce("ShowStripMiters", out var bool_2))
		{
			foundationWorkspace_0.ShowStripMiters = bool_2;
		}
		if (uNANKBQ25Ce("ShowStripHatch", out var bool_3))
		{
			foundationWorkspace_0.ShowStripHatch = bool_3;
		}
		if (uNANKBQ25Ce("ShowStripFlanges", out var bool_4))
		{
			foundationWorkspace_0.ShowStripFlanges = bool_4;
		}
		if (uNANKBQ25Ce("ShowStripBeamWebs", out var bool_5))
		{
			foundationWorkspace_0.ShowStripBeamWebs = bool_5;
		}
		if (TcDNKvBtxWf("DefaultCapHeight", out var double_7))
		{
			foundationWorkspace_0.DefaultCapHeight = double_7;
		}
		if (TcDNKvBtxWf("DefaultPileKz", out var double_8))
		{
			foundationWorkspace_0.DefaultPileKz = double_8;
		}
		if (TcDNKvBtxWf("DefaultRallow", out var double_9))
		{
			foundationWorkspace_0.DefaultRallow = double_9;
		}
		if (TcDNKvBtxWf("DefaultPileDiameter", out var double_10))
		{
			foundationWorkspace_0.DefaultPileDiameter = double_10;
		}
		if (dictionary_0.TryGetValue("DefaultPileShape", out var value2) && !string.IsNullOrEmpty(value2))
		{
			foundationWorkspace_0.DefaultPileShape = value2;
		}
		if (TcDNKvBtxWf("DefaultEdgeDistanceC0", out var double_11))
		{
			foundationWorkspace_0.DefaultEdgeDistanceC0 = double_11;
		}
		if (TcDNKvBtxWf("DefaultPileSpacing", out var double_12))
		{
			foundationWorkspace_0.DefaultPileSpacing = double_12;
		}
		if (TcDNKvBtxWf("DefaultBeamWidth", out var double_13))
		{
			foundationWorkspace_0.DefaultBeamWidth = double_13;
		}
		if (TcDNKvBtxWf("DefaultBeamHeight", out var double_14))
		{
			foundationWorkspace_0.DefaultBeamHeight = double_14;
		}
		if (TcDNKvBtxWf("DefaultSingleFootingHeight", out var double_15))
		{
			foundationWorkspace_0.DefaultSingleFootingHeight = double_15;
		}
		if (TcDNKvBtxWf("DefaultSingleFootingDepth", out var double_16))
		{
			foundationWorkspace_0.DefaultSingleFootingDepth = double_16;
		}
		if (TcDNKvBtxWf("DefaultSingleFootingRtc", out var double_17))
		{
			foundationWorkspace_0.DefaultSingleFootingRtc = double_17;
		}
		if (dictionary_0.TryGetValue("DefaultSingleFootingConcrete", out var value3) && !string.IsNullOrEmpty(value3))
		{
			foundationWorkspace_0.DefaultSingleFootingConcrete = value3;
		}
		if (dictionary_0.TryGetValue("DefaultSingleFootingSteel", out var value4) && !string.IsNullOrEmpty(value4))
		{
			foundationWorkspace_0.DefaultSingleFootingSteel = value4;
		}
		if (TcDNKvBtxWf("DefaultSingleFootingGamma", out var double_18))
		{
			foundationWorkspace_0.DefaultSingleFootingGamma = double_18;
		}
		if (TcDNKvBtxWf("DefaultSingleFootingPhi", out var double_19))
		{
			foundationWorkspace_0.DefaultSingleFootingPhi = double_19;
		}
		if (TcDNKvBtxWf("DefaultSingleFootingC", out var double_20))
		{
			foundationWorkspace_0.DefaultSingleFootingC = double_20;
		}
		if (uNANKBQ25Ce("AutoUpdateReactionsBeforeFemSolve", out var bool_6))
		{
			foundationWorkspace_0.AutoUpdateReactionsBeforeFemSolve = bool_6;
		}
		if (dictionary_0.TryGetValue("SelectedCombo", out var value5) && !string.IsNullOrEmpty(value5))
		{
			foundationWorkspace_0.SelectedCombo = value5;
		}
		if (dictionary_0.TryGetValue("SelectedComboFilter", out var value6) && !string.IsNullOrEmpty(value6))
		{
			foundationWorkspace_0.SelectedComboFilter = value6;
		}
		if (uNANKBQ25Ce("IsSolved", out var bool_7))
		{
			foundationWorkspace_0.IsSolved = bool_7;
		}
		bool TcDNKvBtxWf(object object_1, out double reference)
		{
			reference = 0.0;
			if (!dictionary_0.TryGetValue((string)object_1, out var value7))
			{
				return false;
			}
			if (!double.TryParse(value7, NumberStyles.Float, ORJGXSkdVBK, out reference))
			{
				return double.TryParse(value7, out reference);
			}
			return true;
		}
		bool uNANKBQ25Ce(object object_1, out bool reference)
		{
			reference = false;
			if (dictionary_0.TryGetValue((string)object_1, out var value7))
			{
				return bool.TryParse(value7, out reference);
			}
			return false;
		}
	}

	private static void DDxNKJmVhQP(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_0, FoundationWorkspace foundationWorkspace_0)
	{
		string iiiGX54CQLa = JsonConvert.SerializeObject(L4SNKPwE5XQ(foundationWorkspace_0));
		JArray D40GXue9Ix0 = new JArray();
		foreach (HtColumnBaseReaction allBaseReaction in foundationWorkspace_0.AllBaseReactions)
		{
			D40GXue9Ix0.Add(new JObject
			{
				["NodeId"] = allBaseReaction.NodeId,
				["ColumnId"] = allBaseReaction.ColumnId,
				["ColumnName"] = allBaseReaction.ColumnName ?? "",
				["ComboName"] = allBaseReaction.ComboName ?? "",
				["IsServiceability"] = allBaseReaction.IsServiceability,
				["IsSelected"] = allBaseReaction.IsSelected,
				["X"] = allBaseReaction.X,
				["Y"] = allBaseReaction.Y,
				["Z"] = allBaseReaction.Z,
				["Width"] = allBaseReaction.Width,
				["Height"] = allBaseReaction.Height,
				["RotationDeg"] = allBaseReaction.RotationDeg,
				["N"] = allBaseReaction.N,
				["Vx"] = allBaseReaction.Vx,
				["Vy"] = allBaseReaction.Vy,
				["Mx"] = allBaseReaction.Mx,
				["My"] = allBaseReaction.My,
				["Mz"] = allBaseReaction.Mz
			});
		}
		JArray oa5GX1CLgOI = new JArray();
		foreach (HtFoundationComboItem foundationCombo in foundationWorkspace_0.FoundationCombos)
		{
			JObject jObject = new JObject();
			foreach (KeyValuePair<string, double> component in foundationCombo.Components)
			{
				jObject[component.Key] = component.Value;
			}
			oa5GX1CLgOI.Add(new JObject
			{
				["Name"] = foundationCombo.Name ?? "",
				["Type"] = foundationCombo.Type ?? "",
				["FormulaDisplay"] = foundationCombo.FormulaDisplay ?? "",
				["IsSelected"] = foundationCombo.IsSelected,
				["IsSelectedULS"] = foundationCombo.IsSelectedULS,
				["IsSelectedSLS"] = foundationCombo.IsSelectedSLS,
				["Components"] = jObject
			});
		}
		JArray jArray = new JArray();
		foreach (HtTieBeamModel tieBeam in foundationWorkspace_0.TieBeams)
		{
			jArray.Add(new JObject
			{
				["Id"] = tieBeam.Id,
				["Name"] = tieBeam.Name ?? "",
				["StartCapId"] = tieBeam.StartCapId,
				["EndCapId"] = tieBeam.EndCapId,
				["X1"] = tieBeam.X1,
				["Y1"] = tieBeam.Y1,
				["X2"] = tieBeam.X2,
				["Y2"] = tieBeam.Y2,
				["Width"] = tieBeam.Width,
				["Height"] = tieBeam.Height,
				["ClearX1"] = tieBeam.ClearX1,
				["ClearY1"] = tieBeam.ClearY1,
				["ClearX2"] = tieBeam.ClearX2,
				["ClearY2"] = tieBeam.ClearY2,
				["HasClearSpan"] = tieBeam.HasClearSpan
			});
		}
		JObject FOgGX7j5aKo = new JObject { ["TieBeams"] = jArray };
		JObject jObject2 = new JObject { ["WorkspaceKind"] = string_0 };
		DateTime? lastReactionSyncTime = foundationWorkspace_0.LastReactionSyncTime;
		object obj;
		if (!lastReactionSyncTime.HasValue)
		{
			obj = null;
		}
		else
		{
			obj = lastReactionSyncTime.GetValueOrDefault().ToString("O", CultureInfo.InvariantCulture);
			if (obj != null)
			{
				goto IL_05a5;
			}
		}
		obj = "";
		goto IL_05a5;
		IL_05a5:
		jObject2["LastReactionSyncTime"] = (string?)obj;
		jObject2["SyncedComboCount"] = foundationWorkspace_0.SyncedComboCount;
		jObject2["SyncedNodeCount"] = foundationWorkspace_0.SyncedNodeCount;
		jObject2["SummaryText"] = foundationWorkspace_0.SummaryText ?? "";
		jObject2["IsSolved"] = foundationWorkspace_0.IsSolved;
		JObject QmsGXOrZmrg = jObject2;
		fkjNKmxgcdX(idbConnection_0, idbTransaction_0, "INSERT OR REPLACE INTO tbl_Foundation_Workspaces \r\n                (WorkspaceKind, SettingsJson, BaseReactionsJson, CombosJson, ElementsJson, MetadataJson)\r\n                VALUES (@wk, @sj, @rj, @cj, @ej, @mj);", (IDbCommand cmd) =>
		{
			oLQNKxJ99Q7(cmd, "@wk", string_0);
			oLQNKxJ99Q7(cmd, "@sj", iiiGX54CQLa);
			oLQNKxJ99Q7(cmd, "@rj", D40GXue9Ix0.ToString(Formatting.None));
			oLQNKxJ99Q7(cmd, "@cj", oa5GX1CLgOI.ToString(Formatting.None));
			oLQNKxJ99Q7(cmd, "@ej", FOgGX7j5aKo.ToString(Formatting.None));
			oLQNKxJ99Q7(cmd, "@mj", QmsGXOrZmrg.ToString(Formatting.None));
		});
	}

	private static void J5PNKDvuLM8(FoundationWorkspace foundationWorkspace_0, string string_0, string string_1, string string_2, string string_3, string string_4)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(string_0);
				if (dictionary != null)
				{
					hsyNKR7PORy(foundationWorkspace_0, dictionary);
				}
			}
		}
		catch
		{
		}
		try
		{
			if (!string.IsNullOrWhiteSpace(string_1))
			{
				JArray source = JArray.Parse(string_1);
				foundationWorkspace_0.AllBaseReactions.Clear();
				foreach (JObject item in source.OfType<JObject>())
				{
					string text = item.Value<string>("ComboName") ?? "";
					HtColumnBaseReaction htColumnBaseReaction = new HtColumnBaseReaction
					{
						NodeId = item.Value<int?>("NodeId").GetValueOrDefault(),
						ColumnId = item.Value<int?>("ColumnId").GetValueOrDefault(),
						ColumnName = (item.Value<string>("ColumnName") ?? ""),
						ComboName = text,
						IsServiceability = (item.Value<bool?>("IsServiceability") == true),
						IsSelected = (item.Value<bool?>("IsSelected") ?? true),
						X = item.Value<double?>("X").GetValueOrDefault(),
						Y = item.Value<double?>("Y").GetValueOrDefault(),
						Z = item.Value<double?>("Z").GetValueOrDefault(),
						Width = (item.Value<double?>("Width") ?? 0.22),
						Height = (item.Value<double?>("Height") ?? 0.35),
						RotationDeg = item.Value<double?>("RotationDeg").GetValueOrDefault(),
						N = item.Value<double?>("N").GetValueOrDefault(),
						Vx = item.Value<double?>("Vx").GetValueOrDefault(),
						Vy = item.Value<double?>("Vy").GetValueOrDefault(),
						Mx = item.Value<double?>("Mx").GetValueOrDefault(),
						My = item.Value<double?>("My").GetValueOrDefault(),
						Mz = item.Value<double?>("Mz").GetValueOrDefault()
					};
					if (!string.IsNullOrEmpty(text))
					{
						htColumnBaseReaction.ComboReactions[text] = (htColumnBaseReaction.N, htColumnBaseReaction.Vx, htColumnBaseReaction.Vy, htColumnBaseReaction.Mx, htColumnBaseReaction.My);
					}
					foundationWorkspace_0.AllBaseReactions.Add(htColumnBaseReaction);
				}
			}
		}
		catch
		{
		}
		try
		{
			if (!string.IsNullOrWhiteSpace(string_2))
			{
				JArray source2 = JArray.Parse(string_2);
				foundationWorkspace_0.FoundationCombos.Clear();
				foreach (JObject item2 in source2.OfType<JObject>())
				{
					HtFoundationComboItem htFoundationComboItem = new HtFoundationComboItem
					{
						Name = (item2.Value<string>("Name") ?? ""),
						Type = (item2.Value<string>("Type") ?? ""),
						FormulaDisplay = (item2.Value<string>("FormulaDisplay") ?? ""),
						IsSelected = (item2.Value<bool?>("IsSelected") == true),
						IsSelectedULS = (item2.Value<bool?>("IsSelectedULS") == true),
						IsSelectedSLS = (item2.Value<bool?>("IsSelectedSLS") == true)
					};
					if (item2["Components"] is JObject jObject)
					{
						foreach (JProperty item3 in jObject.Properties())
						{
							htFoundationComboItem.Components[item3.Name] = jObject.Value<double?>(item3.Name).GetValueOrDefault();
						}
					}
					if (!string.IsNullOrEmpty(htFoundationComboItem.Name))
					{
						foundationWorkspace_0.FoundationCombos.Add(htFoundationComboItem);
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			if (!string.IsNullOrWhiteSpace(string_3) && JObject.Parse(string_3)["TieBeams"] is JArray { Count: >0 } jArray)
			{
				foundationWorkspace_0.TieBeams.Clear();
				foreach (JObject item4 in jArray.OfType<JObject>())
				{
					foundationWorkspace_0.TieBeams.Add(new HtTieBeamModel
					{
						Id = item4.Value<int?>("Id").GetValueOrDefault(),
						Name = (item4.Value<string>("Name") ?? ""),
						StartCapId = item4.Value<int?>("StartCapId").GetValueOrDefault(),
						EndCapId = item4.Value<int?>("EndCapId").GetValueOrDefault(),
						X1 = item4.Value<double?>("X1").GetValueOrDefault(),
						Y1 = item4.Value<double?>("Y1").GetValueOrDefault(),
						X2 = item4.Value<double?>("X2").GetValueOrDefault(),
						Y2 = item4.Value<double?>("Y2").GetValueOrDefault(),
						Width = (item4.Value<double?>("Width") ?? 0.3),
						Height = (item4.Value<double?>("Height") ?? 0.5),
						ClearX1 = item4.Value<double?>("ClearX1").GetValueOrDefault(),
						ClearY1 = item4.Value<double?>("ClearY1").GetValueOrDefault(),
						ClearX2 = item4.Value<double?>("ClearX2").GetValueOrDefault(),
						ClearY2 = item4.Value<double?>("ClearY2").GetValueOrDefault(),
						HasClearSpan = (item4.Value<bool?>("HasClearSpan") == true)
					});
				}
			}
		}
		catch
		{
		}
		try
		{
			if (!string.IsNullOrWhiteSpace(string_4))
			{
				JObject jObject2 = JObject.Parse(string_4);
				string text2 = jObject2.Value<string>("LastReactionSyncTime") ?? "";
				if (!string.IsNullOrEmpty(text2) && DateTime.TryParse(text2, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
				{
					foundationWorkspace_0.LastReactionSyncTime = result;
				}
				foundationWorkspace_0.SyncedComboCount = jObject2.Value<int?>("SyncedComboCount").GetValueOrDefault();
				foundationWorkspace_0.SyncedNodeCount = jObject2.Value<int?>("SyncedNodeCount").GetValueOrDefault();
				string text3 = jObject2.Value<string>("SummaryText") ?? "";
				if (!string.IsNullOrEmpty(text3))
				{
					foundationWorkspace_0.SummaryText = text3;
				}
				foundationWorkspace_0.IsSolved = jObject2.Value<bool?>("IsSolved") ?? foundationWorkspace_0.IsSolved;
			}
		}
		catch
		{
		}
	}

	public static bool mqeNKb2xCI5(string string_0, HTAnalysisViewModel hTAnalysisViewModel_0)
	{
		if (hTAnalysisViewModel_0 == null)
		{
			throw new ArgumentNullException("vm");
		}
		if (!File.Exists(string_0))
		{
			return false;
		}
		if (OlmNKlElMkq(string_0))
		{
			using IDbConnection dbConnection = hTsNKeu1mkd(string_0, bool_0: false);
			HtFemEngine DDYGXq7YUAf = hTAnalysisViewModel_0.Engine;
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			using (IDbCommand dbCommand = dbConnection.CreateCommand())
			{
				dbCommand.CommandText = "SELECT Key, Value FROM tbl_ProjectInfo;";
				using IDataReader dataReader = dbCommand.ExecuteReader();
				while (dataReader.Read())
				{
					dictionary[dataReader.GetString(0)] = (dataReader.IsDBNull(1) ? string.Empty : dataReader.GetString(1));
				}
			}
			if (dictionary.TryGetValue("MeshSize", out var value) && double.TryParse(value, out var result))
			{
				DDYGXq7YUAf.MeshSize = result;
			}
			if (dictionary.TryGetValue("SlabDistributionMode", out var value2) && int.TryParse(value2, out var result2))
			{
				DDYGXq7YUAf.SlabDistributionMode = (HtSlabDistributionMode)result2;
			}
			if (dictionary.TryGetValue("IsBenchmarkModel", out var value3) && bool.TryParse(value3, out var result3))
			{
				DDYGXq7YUAf.IsBenchmarkModel = result3;
			}
			DDYGXq7YUAf.Levels.Clear();
			using (IDbCommand dbCommand2 = dbConnection.CreateCommand())
			{
				dbCommand2.CommandText = "SELECT Id, Name, Elevation, StoryIndex FROM tbl_Levels ORDER BY Elevation;";
				using IDataReader dataReader2 = dbCommand2.ExecuteReader();
				while (dataReader2.Read())
				{
					DDYGXq7YUAf.Levels.Add(new HtLevel
					{
						Id = dataReader2.GetInt32(0),
						Name = (dataReader2.IsDBNull(1) ? "" : dataReader2.GetString(1)),
						Elevation = dataReader2.GetDouble(2),
						StoryIndex = dataReader2.GetInt32(3)
					});
				}
			}
			DDYGXq7YUAf.Grids.Clear();
			using (IDbCommand dbCommand3 = dbConnection.CreateCommand())
			{
				dbCommand3.CommandText = "SELECT Id, Name, X1, Y1, X2, Y2, Direction FROM tbl_Grids;";
				using IDataReader dataReader3 = dbCommand3.ExecuteReader();
				while (dataReader3.Read())
				{
					DDYGXq7YUAf.Grids.Add(new HtGridLine
					{
						Id = dataReader3.GetInt32(0),
						Name = (dataReader3.IsDBNull(1) ? "" : dataReader3.GetString(1)),
						X1 = dataReader3.GetDouble(2),
						Y1 = dataReader3.GetDouble(3),
						X2 = dataReader3.GetDouble(4),
						Y2 = dataReader3.GetDouble(5),
						Direction = (dataReader3.IsDBNull(6) ? "" : dataReader3.GetString(6))
					});
				}
			}
			hTAnalysisViewModel_0.CatalogSections.Clear();
			using (IDbCommand dbCommand4 = dbConnection.CreateCommand())
			{
				dbCommand4.CommandText = "SELECT SectionName, Type, ShapeType, MaterialKind, MaterialName, ConcreteMaterial, WidthB, DepthH, FlangeTf, WebTw, DiameterD, WallThicknessT, SeparationS FROM tbl_CatalogSections;";
				using IDataReader dataReader4 = dbCommand4.ExecuteReader();
				while (dataReader4.Read())
				{
					string value4 = (dataReader4.IsDBNull(2) ? "" : dataReader4.GetString(2));
					string value5 = ((!dataReader4.IsDBNull(3)) ? dataReader4.GetString(3) : "");
					HtSectionShapeType shapeType = (Enum.TryParse<HtSectionShapeType>(value4, out var result4) ? result4 : HtSectionShapeType.ConcreteRect);
					HtMaterialKind materialKind = (Enum.TryParse<HtMaterialKind>(value5, out var result5) ? result5 : HtMaterialKind.Concrete);
					hTAnalysisViewModel_0.CatalogSections.Add(new HtSectionCatalogItem
					{
						SectionName = dataReader4.GetString(0),
						Type = (dataReader4.IsDBNull(1) ? "" : dataReader4.GetString(1)),
						ShapeType = shapeType,
						MaterialKind = materialKind,
						MaterialName = ((!dataReader4.IsDBNull(4)) ? dataReader4.GetString(4) : ""),
						ConcreteMaterial = ((!dataReader4.IsDBNull(5)) ? dataReader4.GetString(5) : ""),
						WidthB = dataReader4.GetDouble(6),
						DepthH = dataReader4.GetDouble(7),
						FlangeTf = dataReader4.GetDouble(8),
						WebTw = dataReader4.GetDouble(9),
						DiameterD = dataReader4.GetDouble(10),
						WallThicknessT = dataReader4.GetDouble(11),
						SeparationS = dataReader4.GetDouble(12)
					});
				}
			}
			FemMaterialLibrary.fhENIIO52Fk(hTAnalysisViewModel_0.Engine, hTAnalysisViewModel_0.CatalogSections.ToList());
			DDYGXq7YUAf.Nodes.Clear();
			Dictionary<int, HtNode> sBjGXaOLgPT = new Dictionary<int, HtNode>();
			using (IDbCommand dbCommand5 = dbConnection.CreateCommand())
			{
				dbCommand5.CommandText = "SELECT Id, Story, X, Y, Z, GridI, GridJ, IsStairNode, Ux, Uy, Uz FROM tbl_Nodes;";
				using IDataReader dataReader5 = dbCommand5.ExecuteReader();
				while (dataReader5.Read())
				{
					HtNode htNode = new HtNode
					{
						Id = dataReader5.GetInt32(0),
						Story = dataReader5.GetInt32(1),
						X = dataReader5.GetDouble(2),
						Y = dataReader5.GetDouble(3),
						Z = dataReader5.GetDouble(4),
						GridI = dataReader5.GetDouble(5),
						GridJ = dataReader5.GetDouble(6),
						IsStairNode = (dataReader5.GetInt32(7) == 1),
						Ux = dataReader5.GetDouble(8),
						Uy = dataReader5.GetDouble(9),
						Uz = dataReader5.GetDouble(10)
					};
					DDYGXq7YUAf.Nodes.Add(htNode);
					sBjGXaOLgPT[htNode.Id] = htNode;
				}
			}
			DDYGXq7YUAf.Columns.Clear();
			Dictionary<int, HtColumn> dictionary2 = new Dictionary<int, HtColumn>();
			Dictionary<int, (double, double, double, double, double, double)> dictionary3 = new Dictionary<int, (double, double, double, double, double, double)>();
			using (IDbCommand dbCommand6 = dbConnection.CreateCommand())
			{
				dbCommand6.CommandText = "SELECT * FROM tbl_Columns;";
				using IDataReader dataReader6 = dbCommand6.ExecuteReader();
				int ordinal = dataReader6.GetOrdinal("Id");
				int num = -1;
				int num2 = -1;
				int num3 = -1;
				int num4 = -1;
				int num5 = -1;
				int num6 = -1;
				int num7 = -1;
				int num8 = -1;
				int num9 = -1;
				int num10 = -1;
				int num11 = -1;
				int num12 = -1;
				int num13 = -1;
				int num14 = -1;
				int num15 = -1;
				int num16 = -1;
				int num17 = -1;
				int num18 = -1;
				int num19 = -1;
				int num20 = -1;
				int num21 = -1;
				int num22 = -1;
				int num23 = -1;
				int num24 = -1;
				int num25 = -1;
				int num26 = -1;
				int num27 = -1;
				int num28 = -1;
				int num29 = -1;
				try
				{
					num = dataReader6.GetOrdinal("RevitId");
				}
				catch
				{
				}
				try
				{
					num2 = dataReader6.GetOrdinal("PhysicalId");
				}
				catch
				{
				}
				try
				{
					num3 = dataReader6.GetOrdinal("PhysicalUniqueId");
				}
				catch
				{
				}
				try
				{
					num4 = dataReader6.GetOrdinal("PhysicalMark");
				}
				catch
				{
				}
				try
				{
					num5 = dataReader6.GetOrdinal("Name");
				}
				catch
				{
				}
				try
				{
					num6 = dataReader6.GetOrdinal("Story");
				}
				catch
				{
				}
				try
				{
					num7 = dataReader6.GetOrdinal("GridI");
				}
				catch
				{
				}
				try
				{
					num8 = dataReader6.GetOrdinal("GridJ");
				}
				catch
				{
				}
				try
				{
					num9 = dataReader6.GetOrdinal("NBotId");
				}
				catch
				{
				}
				try
				{
					num10 = dataReader6.GetOrdinal("NTopId");
				}
				catch
				{
				}
				try
				{
					num11 = dataReader6.GetOrdinal("RotationDeg");
				}
				catch
				{
				}
				try
				{
					num12 = dataReader6.GetOrdinal("Width");
				}
				catch
				{
				}
				try
				{
					num13 = dataReader6.GetOrdinal("Height");
				}
				catch
				{
				}
				try
				{
					num14 = dataReader6.GetOrdinal("L");
				}
				catch
				{
				}
				try
				{
					num15 = dataReader6.GetOrdinal("E");
				}
				catch
				{
				}
				try
				{
					num16 = dataReader6.GetOrdinal("SectionName");
				}
				catch
				{
				}
				try
				{
					num17 = dataReader6.GetOrdinal("TopBeamH");
				}
				catch
				{
				}
				try
				{
					num18 = dataReader6.GetOrdinal("RebarNx");
				}
				catch
				{
				}
				try
				{
					num19 = dataReader6.GetOrdinal("RebarNy");
				}
				catch
				{
				}
				try
				{
					num20 = dataReader6.GetOrdinal("RebarDiameter");
				}
				catch
				{
				}
				try
				{
					num21 = dataReader6.GetOrdinal("SafetyFactor");
				}
				catch
				{
				}
				try
				{
					num22 = dataReader6.GetOrdinal("AsRequiredCm2");
				}
				catch
				{
				}
				try
				{
					num23 = dataReader6.GetOrdinal("IsDesigned");
				}
				catch
				{
				}
				try
				{
					num24 = dataReader6.GetOrdinal("BotX");
				}
				catch
				{
				}
				try
				{
					num25 = dataReader6.GetOrdinal("BotY");
				}
				catch
				{
				}
				try
				{
					num26 = dataReader6.GetOrdinal("BotZ");
				}
				catch
				{
				}
				try
				{
					num27 = dataReader6.GetOrdinal("TopX");
				}
				catch
				{
				}
				try
				{
					num28 = dataReader6.GetOrdinal("TopY");
				}
				catch
				{
				}
				try
				{
					num29 = dataReader6.GetOrdinal("TopZ");
				}
				catch
				{
				}
				while (dataReader6.Read())
				{
					int @int = dataReader6.GetInt32(ordinal);
					int num30 = ((num9 >= 0 && !dataReader6.IsDBNull(num9)) ? dataReader6.GetInt32(num9) : (-1));
					int num31 = ((num10 >= 0 && !dataReader6.IsDBNull(num10)) ? dataReader6.GetInt32(num10) : (-1));
					HtColumn htColumn = new HtColumn
					{
						Id = @int,
						RevitId = ((num >= 0 && !dataReader6.IsDBNull(num)) ? dataReader6.GetInt32(num) : 0),
						PhysicalId = ((num2 >= 0 && !dataReader6.IsDBNull(num2)) ? dataReader6.GetInt32(num2) : 0),
						PhysicalUniqueId = ((num3 >= 0 && !dataReader6.IsDBNull(num3)) ? dataReader6.GetString(num3) : ""),
						PhysicalMark = ((num4 >= 0 && !dataReader6.IsDBNull(num4)) ? dataReader6.GetString(num4) : ""),
						Name = ((num5 >= 0 && !dataReader6.IsDBNull(num5)) ? dataReader6.GetString(num5) : ""),
						Story = ((num6 >= 0 && !dataReader6.IsDBNull(num6)) ? dataReader6.GetInt32(num6) : 0),
						GridI = ((num7 >= 0 && !dataReader6.IsDBNull(num7)) ? ((int)Math.Round(dataReader6.GetDouble(num7))) : 0),
						GridJ = ((num8 >= 0 && !dataReader6.IsDBNull(num8)) ? ((int)Math.Round(dataReader6.GetDouble(num8))) : 0),
						NBot = ((num30 >= 0 && sBjGXaOLgPT.ContainsKey(num30)) ? sBjGXaOLgPT[num30] : null),
						NTop = ((num31 >= 0 && sBjGXaOLgPT.ContainsKey(num31)) ? sBjGXaOLgPT[num31] : null),
						RotationDeg = ((num11 >= 0 && !dataReader6.IsDBNull(num11)) ? dataReader6.GetDouble(num11) : 0.0),
						Width = ((num12 >= 0 && !dataReader6.IsDBNull(num12)) ? dataReader6.GetDouble(num12) : 0.3),
						Height = ((num13 >= 0 && !dataReader6.IsDBNull(num13)) ? dataReader6.GetDouble(num13) : 0.3),
						L = ((num14 >= 0 && !dataReader6.IsDBNull(num14)) ? dataReader6.GetDouble(num14) : 3.3),
						E = ((num15 >= 0 && !dataReader6.IsDBNull(num15)) ? dataReader6.GetDouble(num15) : 30000000.0),
						SectionName = ((num16 >= 0 && !dataReader6.IsDBNull(num16)) ? dataReader6.GetString(num16) : ""),
						TopBeamH = ((num17 >= 0 && !dataReader6.IsDBNull(num17)) ? dataReader6.GetDouble(num17) : 0.0),
						RebarNx = ((num18 >= 0 && !dataReader6.IsDBNull(num18)) ? dataReader6.GetInt32(num18) : 0),
						RebarNy = ((num19 >= 0 && !dataReader6.IsDBNull(num19)) ? dataReader6.GetInt32(num19) : 0),
						RebarDiameter = ((num20 >= 0 && !dataReader6.IsDBNull(num20)) ? dataReader6.GetInt32(num20) : 0),
						SafetyFactor = ((num21 >= 0 && !dataReader6.IsDBNull(num21)) ? dataReader6.GetDouble(num21) : 0.0),
						AsRequiredCm2 = ((num22 >= 0 && !dataReader6.IsDBNull(num22)) ? dataReader6.GetDouble(num22) : 0.0),
						IsDesigned = (num23 >= 0 && !dataReader6.IsDBNull(num23) && dataReader6.GetInt32(num23) == 1)
					};
					if (num24 >= 0 && num25 >= 0 && num26 >= 0 && num27 >= 0 && num28 >= 0 && num29 >= 0 && !dataReader6.IsDBNull(num24) && !dataReader6.IsDBNull(num25) && !dataReader6.IsDBNull(num26) && !dataReader6.IsDBNull(num27) && !dataReader6.IsDBNull(num28) && !dataReader6.IsDBNull(num29))
					{
						dictionary3[htColumn.Id] = (dataReader6.GetDouble(num24), dataReader6.GetDouble(num25), dataReader6.GetDouble(num26), dataReader6.GetDouble(num27), dataReader6.GetDouble(num28), dataReader6.GetDouble(num29));
					}
					DDYGXq7YUAf.Columns.Add(htColumn);
					dictionary2[htColumn.Id] = htColumn;
				}
			}
			DDYGXq7YUAf.Beams.Clear();
			Dictionary<int, HtBeam> dictionary4 = new Dictionary<int, HtBeam>();
			Dictionary<int, (double, double, double, double, double, double)> dictionary5 = new Dictionary<int, (double, double, double, double, double, double)>();
			using (IDbCommand dbCommand7 = dbConnection.CreateCommand())
			{
				dbCommand7.CommandText = "SELECT * FROM tbl_Beams;";
				using IDataReader dataReader7 = dbCommand7.ExecuteReader();
				int ordinal2 = dataReader7.GetOrdinal("Id");
				int num32 = -1;
				int num33 = -1;
				int num34 = -1;
				int num35 = -1;
				int num36 = -1;
				int num37 = -1;
				int num38 = -1;
				int num39 = -1;
				int num40 = -1;
				int num41 = -1;
				int num42 = -1;
				int num43 = -1;
				int num44 = -1;
				int num45 = -1;
				int num46 = -1;
				int num47 = -1;
				int num48 = -1;
				int num49 = -1;
				int num50 = -1;
				int num51 = -1;
				int num52 = -1;
				int num53 = -1;
				int num54 = -1;
				int num55 = -1;
				int num56 = -1;
				int num57 = -1;
				int num58 = -1;
				int num59 = -1;
				int num60 = -1;
				int num61 = -1;
				int num62 = -1;
				try
				{
					num32 = dataReader7.GetOrdinal("RevitId");
				}
				catch
				{
				}
				try
				{
					num33 = dataReader7.GetOrdinal("PhysicalId");
				}
				catch
				{
				}
				try
				{
					num34 = dataReader7.GetOrdinal("PhysicalUniqueId");
				}
				catch
				{
				}
				try
				{
					num35 = dataReader7.GetOrdinal("PhysicalMark");
				}
				catch
				{
				}
				try
				{
					num36 = dataReader7.GetOrdinal("Name");
				}
				catch
				{
				}
				try
				{
					num37 = dataReader7.GetOrdinal("Story");
				}
				catch
				{
				}
				try
				{
					num38 = dataReader7.GetOrdinal("N1Id");
				}
				catch
				{
				}
				try
				{
					num39 = dataReader7.GetOrdinal("N2Id");
				}
				catch
				{
				}
				try
				{
					num40 = dataReader7.GetOrdinal("Dir");
				}
				catch
				{
				}
				try
				{
					num41 = dataReader7.GetOrdinal("AxisName");
				}
				catch
				{
				}
				try
				{
					num42 = dataReader7.GetOrdinal("SpanIdx");
				}
				catch
				{
				}
				try
				{
					num43 = dataReader7.GetOrdinal("AxisIdx");
				}
				catch
				{
				}
				try
				{
					num44 = dataReader7.GetOrdinal("L");
				}
				catch
				{
				}
				try
				{
					num45 = dataReader7.GetOrdinal("Width");
				}
				catch
				{
				}
				try
				{
					num46 = dataReader7.GetOrdinal("Height");
				}
				catch
				{
				}
				try
				{
					num47 = dataReader7.GetOrdinal("E");
				}
				catch
				{
				}
				try
				{
					num48 = dataReader7.GetOrdinal("SectionName");
				}
				catch
				{
				}
				try
				{
					num49 = dataReader7.GetOrdinal("IsStairBeam");
				}
				catch
				{
				}
				try
				{
					num50 = dataReader7.GetOrdinal("IsNullSection");
				}
				catch
				{
				}
				try
				{
					num51 = dataReader7.GetOrdinal("QSelfWeight");
				}
				catch
				{
				}
				try
				{
					num52 = dataReader7.GetOrdinal("QWall");
				}
				catch
				{
				}
				try
				{
					num53 = dataReader7.GetOrdinal("QSlab");
				}
				catch
				{
				}
				try
				{
					num54 = dataReader7.GetOrdinal("QTotal");
				}
				catch
				{
				}
				try
				{
					num55 = dataReader7.GetOrdinal("ClipStart");
				}
				catch
				{
				}
				try
				{
					num56 = dataReader7.GetOrdinal("ClipEnd");
				}
				catch
				{
				}
				try
				{
					num57 = dataReader7.GetOrdinal("X1");
				}
				catch
				{
				}
				try
				{
					num58 = dataReader7.GetOrdinal("Y1");
				}
				catch
				{
				}
				try
				{
					num59 = dataReader7.GetOrdinal("Z1");
				}
				catch
				{
				}
				try
				{
					num60 = dataReader7.GetOrdinal("X2");
				}
				catch
				{
				}
				try
				{
					num61 = dataReader7.GetOrdinal("Y2");
				}
				catch
				{
				}
				try
				{
					num62 = dataReader7.GetOrdinal("Z2");
				}
				catch
				{
				}
				while (dataReader7.Read())
				{
					int int2 = dataReader7.GetInt32(ordinal2);
					int num63 = ((num38 >= 0 && !dataReader7.IsDBNull(num38)) ? dataReader7.GetInt32(num38) : (-1));
					int num64 = ((num39 >= 0 && !dataReader7.IsDBNull(num39)) ? dataReader7.GetInt32(num39) : (-1));
					HtBeam htBeam = new HtBeam
					{
						Id = int2,
						RevitId = ((num32 >= 0 && !dataReader7.IsDBNull(num32)) ? dataReader7.GetInt32(num32) : 0),
						PhysicalId = ((num33 >= 0 && !dataReader7.IsDBNull(num33)) ? dataReader7.GetInt32(num33) : 0),
						PhysicalUniqueId = ((num34 >= 0 && !dataReader7.IsDBNull(num34)) ? dataReader7.GetString(num34) : ""),
						PhysicalMark = ((num35 >= 0 && !dataReader7.IsDBNull(num35)) ? dataReader7.GetString(num35) : ""),
						Name = ((num36 >= 0 && !dataReader7.IsDBNull(num36)) ? dataReader7.GetString(num36) : ""),
						Story = ((num37 >= 0 && !dataReader7.IsDBNull(num37)) ? dataReader7.GetInt32(num37) : 0),
						N1 = ((num63 >= 0 && sBjGXaOLgPT.ContainsKey(num63)) ? sBjGXaOLgPT[num63] : null),
						N2 = ((num64 >= 0 && sBjGXaOLgPT.ContainsKey(num64)) ? sBjGXaOLgPT[num64] : null),
						Dir = ((num40 >= 0 && !dataReader7.IsDBNull(num40)) ? dataReader7.GetString(num40) : ""),
						AxisName = ((num41 >= 0 && !dataReader7.IsDBNull(num41)) ? dataReader7.GetString(num41) : ""),
						SpanIdx = ((num42 >= 0 && !dataReader7.IsDBNull(num42)) ? dataReader7.GetInt32(num42) : 0),
						AxisIdx = ((num43 >= 0 && !dataReader7.IsDBNull(num43)) ? dataReader7.GetInt32(num43) : 0),
						L = ((num44 >= 0 && !dataReader7.IsDBNull(num44)) ? dataReader7.GetDouble(num44) : 4.0),
						Width = ((num45 >= 0 && !dataReader7.IsDBNull(num45)) ? dataReader7.GetDouble(num45) : 0.22),
						Height = ((num46 >= 0 && !dataReader7.IsDBNull(num46)) ? dataReader7.GetDouble(num46) : 0.4),
						E = ((num47 >= 0 && !dataReader7.IsDBNull(num47)) ? dataReader7.GetDouble(num47) : 30000000.0),
						SectionName = ((num48 >= 0 && !dataReader7.IsDBNull(num48)) ? dataReader7.GetString(num48) : ""),
						IsStairBeam = (num49 >= 0 && !dataReader7.IsDBNull(num49) && dataReader7.GetInt32(num49) == 1),
						IsNullSection = (num50 >= 0 && !dataReader7.IsDBNull(num50) && dataReader7.GetInt32(num50) == 1),
						QSelfWeight = ((num51 >= 0 && !dataReader7.IsDBNull(num51)) ? dataReader7.GetDouble(num51) : 0.0),
						QWall = ((num52 >= 0 && !dataReader7.IsDBNull(num52)) ? dataReader7.GetDouble(num52) : 0.0),
						QSlab = ((num53 >= 0 && !dataReader7.IsDBNull(num53)) ? dataReader7.GetDouble(num53) : 0.0),
						QTotal = ((num54 >= 0 && !dataReader7.IsDBNull(num54)) ? dataReader7.GetDouble(num54) : 0.0),
						ClipStart = ((num55 >= 0 && !dataReader7.IsDBNull(num55)) ? dataReader7.GetDouble(num55) : 0.0),
						ClipEnd = ((num56 >= 0 && !dataReader7.IsDBNull(num56)) ? dataReader7.GetDouble(num56) : 0.0)
					};
					if (num57 >= 0 && num58 >= 0 && num59 >= 0 && num60 >= 0 && num61 >= 0 && num62 >= 0 && !dataReader7.IsDBNull(num57) && !dataReader7.IsDBNull(num58) && !dataReader7.IsDBNull(num59) && !dataReader7.IsDBNull(num60) && !dataReader7.IsDBNull(num61) && !dataReader7.IsDBNull(num62))
					{
						dictionary5[htBeam.Id] = (dataReader7.GetDouble(num57), dataReader7.GetDouble(num58), dataReader7.GetDouble(num59), dataReader7.GetDouble(num60), dataReader7.GetDouble(num61), dataReader7.GetDouble(num62));
					}
					DDYGXq7YUAf.Beams.Add(htBeam);
					dictionary4[htBeam.Id] = htBeam;
				}
			}
			DDYGXq7YUAf.Slabs.Clear();
			Dictionary<int, HtSlab> dictionary6 = new Dictionary<int, HtSlab>();
			using (IDbCommand dbCommand8 = dbConnection.CreateCommand())
			{
				dbCommand8.CommandText = "SELECT Id, RevitId, Name, Story, Bay, X1, X2, Y1, Y2, HasOpening, Thickness, E, QDead, QLive, BoundaryJson, HolesJson FROM tbl_Slabs;";
				using IDataReader dataReader8 = dbCommand8.ExecuteReader();
				while (dataReader8.Read())
				{
					HtSlab htSlab = new HtSlab
					{
						Id = dataReader8.GetInt32(0),
						RevitId = ((!dataReader8.IsDBNull(1)) ? dataReader8.GetInt32(1) : 0),
						Name = (dataReader8.IsDBNull(2) ? "" : dataReader8.GetString(2)),
						Story = dataReader8.GetInt32(3),
						Bay = ((!dataReader8.IsDBNull(4)) ? dataReader8.GetInt32(4) : 0),
						X1 = dataReader8.GetDouble(5),
						X2 = dataReader8.GetDouble(6),
						Y1 = dataReader8.GetDouble(7),
						Y2 = dataReader8.GetDouble(8),
						HasOpening = (dataReader8.GetInt32(9) == 1),
						Thickness = dataReader8.GetDouble(10),
						E = dataReader8.GetDouble(11),
						QDead = dataReader8.GetDouble(12),
						QLive = dataReader8.GetDouble(13)
					};
					if (!dataReader8.IsDBNull(14))
					{
						List<HtVec> list = JsonConvert.DeserializeObject<List<HtVec>>(dataReader8.GetString(14));
						if (list != null)
						{
							htSlab.Boundary = list;
						}
					}
					if (!dataReader8.IsDBNull(15))
					{
						List<List<HtVec>> list2 = JsonConvert.DeserializeObject<List<List<HtVec>>>(dataReader8.GetString(15));
						if (list2 != null)
						{
							htSlab.Holes = list2;
						}
					}
					DDYGXq7YUAf.Slabs.Add(htSlab);
					dictionary6[htSlab.Id] = htSlab;
				}
			}
			DDYGXq7YUAf.PhysicalBeams.Clear();
			using (IDbCommand dbCommand9 = dbConnection.CreateCommand())
			{
				dbCommand9.CommandText = "SELECT Id, Mark, SectionName, X1, Y1, X2, Y2, LocX1, LocY1, LocX2, LocY2, YOffset, Width, Height, Story, LevelName FROM tbl_PhysicalBeams;";
				using IDataReader dataReader9 = dbCommand9.ExecuteReader();
				while (dataReader9.Read())
				{
					DDYGXq7YUAf.PhysicalBeams.Add(new HtPhysicalBeamDto
					{
						Id = dataReader9.GetInt32(0),
						Mark = (dataReader9.IsDBNull(1) ? "" : dataReader9.GetString(1)),
						SectionName = (dataReader9.IsDBNull(2) ? "" : dataReader9.GetString(2)),
						X1 = dataReader9.GetDouble(3),
						Y1 = dataReader9.GetDouble(4),
						X2 = dataReader9.GetDouble(5),
						Y2 = dataReader9.GetDouble(6),
						LocX1 = dataReader9.GetDouble(7),
						LocY1 = dataReader9.GetDouble(8),
						LocX2 = dataReader9.GetDouble(9),
						LocY2 = dataReader9.GetDouble(10),
						YOffset = dataReader9.GetDouble(11),
						Width = dataReader9.GetDouble(12),
						Height = dataReader9.GetDouble(13),
						Story = dataReader9.GetInt32(14),
						LevelName = ((!dataReader9.IsDBNull(15)) ? dataReader9.GetString(15) : "")
					});
				}
			}
			DDYGXq7YUAf.PhysicalColumns.Clear();
			using (IDbCommand dbCommand10 = dbConnection.CreateCommand())
			{
				dbCommand10.CommandText = "SELECT Id, Mark, SectionName, X, Y, Width, Height, RotationDeg, Story, TopStory, LevelName FROM tbl_PhysicalColumns;";
				using IDataReader dataReader10 = dbCommand10.ExecuteReader();
				while (dataReader10.Read())
				{
					DDYGXq7YUAf.PhysicalColumns.Add(new HtPhysicalColumnDto
					{
						Id = dataReader10.GetInt32(0),
						Mark = ((!dataReader10.IsDBNull(1)) ? dataReader10.GetString(1) : ""),
						SectionName = ((!dataReader10.IsDBNull(2)) ? dataReader10.GetString(2) : ""),
						X = dataReader10.GetDouble(3),
						Y = dataReader10.GetDouble(4),
						Width = dataReader10.GetDouble(5),
						Height = dataReader10.GetDouble(6),
						RotationDeg = dataReader10.GetDouble(7),
						Story = dataReader10.GetInt32(8),
						TopStory = dataReader10.GetInt32(9),
						LevelName = ((!dataReader10.IsDBNull(10)) ? dataReader10.GetString(10) : "")
					});
				}
			}
			int M4eGXgKrQBX = ((DDYGXq7YUAf.Nodes.Count > 0) ? DDYGXq7YUAf.Nodes.Max((HtNode n) => n.Id) : 0);
			foreach (HtColumn iXrGXo83jwF in DDYGXq7YUAf.Columns)
			{
				if (iXrGXo83jwF.NBot != null && iXrGXo83jwF.NTop != null && iXrGXo83jwF.NBot.Id != iXrGXo83jwF.NTop.Id && (!(Math.Abs(iXrGXo83jwF.NBot.X - iXrGXo83jwF.NTop.X) < 0.0001) || Math.Abs(iXrGXo83jwF.NBot.Y - iXrGXo83jwF.NTop.Y) >= 0.0001 || !(Math.Abs(iXrGXo83jwF.NBot.Z - iXrGXo83jwF.NTop.Z) < 0.0001)))
				{
					continue;
				}
				double num65 = 0.0;
				double num66 = 0.0;
				double num67 = 0.0;
				double num68 = 0.0;
				double num69 = 0.0;
				double num70 = 0.0;
				bool flag = false;
				if (dictionary3.TryGetValue(iXrGXo83jwF.Id, out var value6) && Math.Pow(value6.Item4 - value6.Item1, 2.0) + Math.Pow(value6.Item5 - value6.Item2, 2.0) + Math.Pow(value6.Item6 - value6.Item3, 2.0) > 0.0025000000000000005)
				{
					num65 = value6.Item1;
					num66 = value6.Item2;
					num67 = value6.Item3;
					num68 = value6.Item4;
					num69 = value6.Item5;
					num70 = value6.Item6;
					flag = true;
				}
				if (!flag && DDYGXq7YUAf.PhysicalColumns.Count > 0)
				{
					HtPhysicalColumnDto htPhysicalColumnDto = DDYGXq7YUAf.PhysicalColumns.FirstOrDefault((HtPhysicalColumnDto p) =>
					{
						if (p.Id == iXrGXo83jwF.PhysicalId)
						{
							return true;
						}
						return !string.IsNullOrEmpty(iXrGXo83jwF.PhysicalMark) && p.Mark == iXrGXo83jwF.PhysicalMark;
					});
					if (htPhysicalColumnDto == null && iXrGXo83jwF.NBot != null)
					{
						htPhysicalColumnDto = DDYGXq7YUAf.PhysicalColumns.OrderBy((HtPhysicalColumnDto p) => Math.Pow(p.X - iXrGXo83jwF.NBot.X, 2.0) + Math.Pow(p.Y - iXrGXo83jwF.NBot.Y, 2.0)).FirstOrDefault();
					}
					if (htPhysicalColumnDto != null)
					{
						num65 = htPhysicalColumnDto.X;
						num66 = htPhysicalColumnDto.Y;
						num68 = htPhysicalColumnDto.X;
						num69 = htPhysicalColumnDto.Y;
						double num71 = 0.0;
						double num72 = 0.0;
						HtLevel htLevel = DDYGXq7YUAf.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == iXrGXo83jwF.Story);
						if (htLevel != null)
						{
							num71 = htLevel.Elevation;
							double num73;
							if (iXrGXo83jwF.L <= 0.2)
							{
								num73 = ((!(htPhysicalColumnDto.Height <= 0.2)) ? htPhysicalColumnDto.Height : 3.3);
							}
							else
							{
								num73 = iXrGXo83jwF.L;
							}
							num72 = num71 - num73;
						}
						else if (iXrGXo83jwF.NBot != null)
						{
							num72 = iXrGXo83jwF.NBot.Z;
							double num74 = ((!(iXrGXo83jwF.L <= 0.2)) ? iXrGXo83jwF.L : 3.3);
							num71 = num72 + num74;
						}
						else
						{
							num72 = 0.0;
							num71 = ((!(iXrGXo83jwF.L <= 0.2)) ? iXrGXo83jwF.L : 3.3);
						}
						num67 = num72;
						num70 = num71;
						flag = true;
					}
				}
				if (!flag && iXrGXo83jwF.NBot != null)
				{
					num65 = iXrGXo83jwF.NBot.X;
					num66 = iXrGXo83jwF.NBot.Y;
					num67 = iXrGXo83jwF.NBot.Z;
					num68 = num65;
					num69 = num66;
					num70 = num67 + ((iXrGXo83jwF.L <= 0.2) ? 3.3 : iXrGXo83jwF.L);
					flag = true;
				}
				if (flag)
				{
					iXrGXo83jwF.NBot = JWaNKGpN0Qj(num65, num66, num67, iXrGXo83jwF.Story - 1);
					iXrGXo83jwF.NTop = JWaNKGpN0Qj(num68, num69, num70, iXrGXo83jwF.Story);
					if (iXrGXo83jwF.NBot.Id == iXrGXo83jwF.NTop.Id)
					{
						M4eGXgKrQBX++;
						HtNode htNode2 = new HtNode
						{
							Id = M4eGXgKrQBX,
							Story = iXrGXo83jwF.Story,
							X = Math.Round(num68, 4),
							Y = Math.Round(num69, 4),
							Z = Math.Round(num70, 4)
						};
						DDYGXq7YUAf.Nodes.Add(htNode2);
						sBjGXaOLgPT[htNode2.Id] = htNode2;
						iXrGXo83jwF.NTop = htNode2;
					}
				}
			}
			foreach (HtBeam b in DDYGXq7YUAf.Beams)
			{
				if (b.N1 != null && b.N2 != null && b.N1.Id != b.N2.Id && (!(Math.Abs(b.N1.X - b.N2.X) < 0.0001) || Math.Abs(b.N1.Y - b.N2.Y) >= 0.0001 || !(Math.Abs(b.N1.Z - b.N2.Z) < 0.0001)))
				{
					continue;
				}
				double num75 = 0.0;
				double num76 = 0.0;
				double num77 = 0.0;
				double num78 = 0.0;
				double num79 = 0.0;
				double num80 = 0.0;
				bool flag2 = false;
				if (dictionary5.TryGetValue(b.Id, out var value7) && Math.Pow(value7.Item4 - value7.Item1, 2.0) + Math.Pow(value7.Item5 - value7.Item2, 2.0) + Math.Pow(value7.Item6 - value7.Item3, 2.0) > 0.0025000000000000005)
				{
					num75 = value7.Item1;
					num76 = value7.Item2;
					num77 = value7.Item3;
					num78 = value7.Item4;
					num79 = value7.Item5;
					num80 = value7.Item6;
					flag2 = true;
				}
				if (!flag2 && DDYGXq7YUAf.PhysicalBeams.Count > 0)
				{
					HtPhysicalBeamDto htPhysicalBeamDto = DDYGXq7YUAf.PhysicalBeams.FirstOrDefault((HtPhysicalBeamDto p) =>
					{
						if (p.Id == b.PhysicalId)
						{
							return true;
						}
						return !string.IsNullOrEmpty(b.PhysicalMark) && p.Mark == b.PhysicalMark;
					});
					if (htPhysicalBeamDto == null && b.N1 != null)
					{
						htPhysicalBeamDto = DDYGXq7YUAf.PhysicalBeams.OrderBy((HtPhysicalBeamDto p) => Math.Pow(p.X1 - b.N1.X, 2.0) + Math.Pow(p.Y1 - b.N1.Y, 2.0)).FirstOrDefault();
					}
					if (htPhysicalBeamDto != null)
					{
						num75 = htPhysicalBeamDto.X1;
						num76 = htPhysicalBeamDto.Y1;
						num78 = htPhysicalBeamDto.X2;
						num79 = htPhysicalBeamDto.Y2;
						double num81 = 0.0;
						HtLevel htLevel2 = DDYGXq7YUAf.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == b.Story);
						if (htLevel2 != null)
						{
							num81 = htLevel2.Elevation;
						}
						else if (b.N1 != null)
						{
							num81 = b.N1.Z;
						}
						num77 = num81;
						num80 = num81;
						flag2 = true;
					}
				}
				if (!flag2 && b.N1 != null && b.L > 0.1)
				{
					num75 = b.N1.X;
					num76 = b.N1.Y;
					num77 = b.N1.Z;
					if (b.Dir == "X")
					{
						num78 = num75 + b.L;
						num79 = num76;
						num80 = num77;
					}
					else
					{
						num78 = num75;
						num79 = num76 + b.L;
						num80 = num77;
					}
					flag2 = true;
				}
				if (flag2)
				{
					b.N1 = JWaNKGpN0Qj(num75, num76, num77, b.Story);
					b.N2 = JWaNKGpN0Qj(num78, num79, num80, b.Story);
					if (b.N1.Id == b.N2.Id)
					{
						M4eGXgKrQBX++;
						HtNode htNode3 = new HtNode
						{
							Id = M4eGXgKrQBX,
							Story = b.Story,
							X = Math.Round(num78, 4),
							Y = Math.Round(num79, 4),
							Z = Math.Round(num80, 4)
						};
						DDYGXq7YUAf.Nodes.Add(htNode3);
						sBjGXaOLgPT[htNode3.Id] = htNode3;
						b.N2 = htNode3;
					}
				}
			}
			DDYGXq7YUAf.StoryMasses = new List<HtStoryMass>();
			using (IDbCommand dbCommand11 = dbConnection.CreateCommand())
			{
				dbCommand11.CommandText = "SELECT StoryIndex, StoryName, Elevation, StoryHeight, MassDead, MassLive, TotalMass, Xcm, Ycm, Bx, By, Kx, Ky, Fx, Fy, Kze FROM tbl_StoryMasses ORDER BY Elevation;";
				using IDataReader dataReader11 = dbCommand11.ExecuteReader();
				while (dataReader11.Read())
				{
					DDYGXq7YUAf.StoryMasses.Add(new HtStoryMass
					{
						StoryIndex = dataReader11.GetInt32(0),
						StoryName = ((!dataReader11.IsDBNull(1)) ? dataReader11.GetString(1) : ""),
						Elevation = dataReader11.GetDouble(2),
						StoryHeight = dataReader11.GetDouble(3),
						MassDead = dataReader11.GetDouble(4),
						MassLive = dataReader11.GetDouble(5),
						TotalMass = dataReader11.GetDouble(6),
						Xcm = dataReader11.GetDouble(7),
						Ycm = dataReader11.GetDouble(8),
						Bx = dataReader11.GetDouble(9),
						By = dataReader11.GetDouble(10),
						Kx = dataReader11.GetDouble(11),
						Ky = dataReader11.GetDouble(12),
						Fx = dataReader11.GetDouble(13),
						Fy = dataReader11.GetDouble(14),
						Kze = dataReader11.GetDouble(15)
					});
				}
			}
			DDYGXq7YUAf.RevitLoadCases.Clear();
			using (IDbCommand dbCommand12 = dbConnection.CreateCommand())
			{
				dbCommand12.CommandText = "SELECT Id, Name, Nature, SelfWeightMultiplier, IsSelfWeight, LineLoadsCount, AreaLoadsCount FROM tbl_LoadCases;";
				using IDataReader dataReader12 = dbCommand12.ExecuteReader();
				while (dataReader12.Read())
				{
					DDYGXq7YUAf.RevitLoadCases.Add(new HtRevitLoadCase
					{
						Id = dataReader12.GetInt32(0),
						Name = (dataReader12.IsDBNull(1) ? "" : dataReader12.GetString(1)),
						Nature = ((!dataReader12.IsDBNull(2)) ? dataReader12.GetString(2) : ""),
						SelfWeightMultiplier = dataReader12.GetDouble(3),
						IsSelfWeight = (dataReader12.GetInt32(4) == 1),
						LineLoadsCount = dataReader12.GetInt32(5),
						AreaLoadsCount = dataReader12.GetInt32(6)
					});
				}
			}
			DDYGXq7YUAf.RevitCombinations.Clear();
			using (IDbCommand dbCommand13 = dbConnection.CreateCommand())
			{
				dbCommand13.CommandText = "SELECT Id, Name, Type, State, IsRun, FormulaDisplay, ComponentsJson FROM tbl_LoadCombinations;";
				using IDataReader dataReader13 = dbCommand13.ExecuteReader();
				while (dataReader13.Read())
				{
					HtRevitLoadCombination htRevitLoadCombination = new HtRevitLoadCombination
					{
						Id = dataReader13.GetInt32(0),
						Name = (dataReader13.IsDBNull(1) ? "" : dataReader13.GetString(1)),
						Type = ((!dataReader13.IsDBNull(2)) ? dataReader13.GetString(2) : ""),
						State = ((!dataReader13.IsDBNull(3)) ? dataReader13.GetString(3) : ""),
						IsRun = (dataReader13.GetInt32(4) == 1),
						FormulaDisplay = ((!dataReader13.IsDBNull(5)) ? dataReader13.GetString(5) : "")
					};
					if (!dataReader13.IsDBNull(6))
					{
						Dictionary<string, double> dictionary7 = JsonConvert.DeserializeObject<Dictionary<string, double>>(dataReader13.GetString(6));
						if (dictionary7 != null)
						{
							htRevitLoadCombination.Components.Clear();
							foreach (KeyValuePair<string, double> item3 in dictionary7)
							{
								htRevitLoadCombination.Components[item3.Key] = item3.Value;
							}
						}
					}
					DDYGXq7YUAf.RevitCombinations.Add(htRevitLoadCombination);
				}
			}
			using (IDbCommand dbCommand14 = dbConnection.CreateCommand())
			{
				dbCommand14.CommandText = "SELECT BeamId, CaseName, Q FROM tbl_BeamLineLoads;";
				using IDataReader dataReader14 = dbCommand14.ExecuteReader();
				while (dataReader14.Read())
				{
					int int3 = dataReader14.GetInt32(0);
					string key = dataReader14.GetString(1);
					double value8 = dataReader14.GetDouble(2);
					if (dictionary4.TryGetValue(int3, out var value9))
					{
						value9.CaseLineLoads[key] = value8;
					}
				}
			}
			using (IDbCommand dbCommand15 = dbConnection.CreateCommand())
			{
				dbCommand15.CommandText = "SELECT BeamId, CaseName, Q, StartOffset, Length, Description FROM tbl_BeamPartialLoads;";
				using IDataReader dataReader15 = dbCommand15.ExecuteReader();
				while (dataReader15.Read())
				{
					int int4 = dataReader15.GetInt32(0);
					if (dictionary4.TryGetValue(int4, out var value10))
					{
						value10.PartialLoads.Add(new HtBeamPartialLoad
						{
							LoadCase = dataReader15.GetString(1),
							Q = dataReader15.GetDouble(2),
							StartOffset = dataReader15.GetDouble(3),
							Length = dataReader15.GetDouble(4),
							Description = (dataReader15.IsDBNull(5) ? "" : dataReader15.GetString(5))
						});
					}
				}
			}
			using (IDbCommand dbCommand16 = dbConnection.CreateCommand())
			{
				dbCommand16.CommandText = "SELECT BeamId, DistanceFromN1, P, NodeId FROM tbl_BeamPointLoads;";
				using IDataReader dataReader16 = dbCommand16.ExecuteReader();
				while (dataReader16.Read())
				{
					int int5 = dataReader16.GetInt32(0);
					if (dictionary4.TryGetValue(int5, out var value11))
					{
						int num82 = ((!dataReader16.IsDBNull(3)) ? dataReader16.GetInt32(3) : (-1));
						value11.PointLoads.Add(new HtPointLoad
						{
							DistanceFromN1 = dataReader16.GetDouble(1),
							P = dataReader16.GetDouble(2),
							Node = ((num82 >= 0 && sBjGXaOLgPT.ContainsKey(num82)) ? sBjGXaOLgPT[num82] : null)
						});
					}
				}
			}
			using (IDbCommand dbCommand17 = dbConnection.CreateCommand())
			{
				dbCommand17.CommandText = "SELECT SlabId, CaseName, Q FROM tbl_SlabLoads;";
				using IDataReader dataReader17 = dbCommand17.ExecuteReader();
				while (dataReader17.Read())
				{
					int int6 = dataReader17.GetInt32(0);
					if (dictionary6.TryGetValue(int6, out var value12))
					{
						value12.CaseLoads[dataReader17.GetString(1)] = dataReader17.GetDouble(2);
					}
				}
			}
			using (IDbCommand dbCommand18 = dbConnection.CreateCommand())
			{
				dbCommand18.CommandText = "SELECT BeamId, RebarTopLeft, RebarTopMid, RebarTopRight, RebarBottomLeft, RebarBottomMid, RebarBottomRight, RebarStirrup, RebarStirrupLeft, RebarStirrupMid, RebarStirrupRight, AsReqLeft, AsReqMid, AsReqRight, Mleft, Mmid, Mright, Vleft, Vright, N FROM tbl_Design_BeamRebar;";
				using IDataReader dataReader18 = dbCommand18.ExecuteReader();
				while (dataReader18.Read())
				{
					int int7 = dataReader18.GetInt32(0);
					if (dictionary4.TryGetValue(int7, out var value13))
					{
						value13.RebarTopLeft = (dataReader18.IsDBNull(1) ? "" : dataReader18.GetString(1));
						value13.RebarTopMid = ((!dataReader18.IsDBNull(2)) ? dataReader18.GetString(2) : "");
						value13.RebarTopRight = ((!dataReader18.IsDBNull(3)) ? dataReader18.GetString(3) : "");
						value13.RebarBottomLeft = (dataReader18.IsDBNull(4) ? "" : dataReader18.GetString(4));
						value13.RebarBottomMid = (dataReader18.IsDBNull(5) ? "" : dataReader18.GetString(5));
						value13.RebarBottomRight = ((!dataReader18.IsDBNull(6)) ? dataReader18.GetString(6) : "");
						value13.RebarStirrup = ((!dataReader18.IsDBNull(7)) ? dataReader18.GetString(7) : "");
						value13.RebarStirrupLeft = (dataReader18.IsDBNull(8) ? "" : dataReader18.GetString(8));
						value13.RebarStirrupMid = (dataReader18.IsDBNull(9) ? "" : dataReader18.GetString(9));
						value13.RebarStirrupRight = (dataReader18.IsDBNull(10) ? "" : dataReader18.GetString(10));
						value13.AsReqLeft = dataReader18.GetDouble(11);
						value13.AsReqMid = dataReader18.GetDouble(12);
						value13.AsReqRight = dataReader18.GetDouble(13);
						value13.Mleft = dataReader18.GetDouble(14);
						value13.Mmid = dataReader18.GetDouble(15);
						value13.Mright = dataReader18.GetDouble(16);
						value13.Vleft = dataReader18.GetDouble(17);
						value13.Vright = dataReader18.GetDouble(18);
						value13.N = dataReader18.GetDouble(19);
					}
				}
			}
			using (IDbCommand dbCommand19 = dbConnection.CreateCommand())
			{
				dbCommand19.CommandText = "SELECT ColumnId, RebarNx, RebarNy, RebarDiameter, SafetyFactor, AsRequiredCm2, IsDesigned, N, M3_top, M3_bot, M2_top, M2_bot, V FROM tbl_Design_ColumnRebar;";
				using IDataReader dataReader19 = dbCommand19.ExecuteReader();
				while (dataReader19.Read())
				{
					int int8 = dataReader19.GetInt32(0);
					if (dictionary2.TryGetValue(int8, out var value14))
					{
						value14.RebarNx = dataReader19.GetInt32(1);
						value14.RebarNy = dataReader19.GetInt32(2);
						value14.RebarDiameter = dataReader19.GetInt32(3);
						value14.SafetyFactor = dataReader19.GetDouble(4);
						value14.AsRequiredCm2 = dataReader19.GetDouble(5);
						value14.IsDesigned = dataReader19.GetInt32(6) == 1;
						value14.N = dataReader19.GetDouble(7);
						value14.M3_top = dataReader19.GetDouble(8);
						value14.M3_bot = dataReader19.GetDouble(9);
						value14.M2_top = dataReader19.GetDouble(10);
						value14.M2_bot = dataReader19.GetDouble(11);
						value14.V = dataReader19.GetDouble(12);
					}
				}
			}
			DDYGXq7YUAf.DesignStrips.Clear();
			using (IDbCommand dbCommand20 = dbConnection.CreateCommand())
			{
				dbCommand20.CommandText = "SELECT Id, Name, Story, Layer, StripType, StartX, StartY, EndX, EndY, WidthLeft, WidthRight, Thickness, MnegStart, MposMid, MnegEnd, Vmax, AsTopStart, AsBotMid, AsTopEnd, RebarTopStart, RebarBotMid, RebarTopEnd, FsTopStart, FsBotMid, FsTopEnd, CrackShort, CrackLong, CrackStatus, DeflectionVal, DeflectionLimit, DeflectionDisplay, DeflectionStatus, SpansJson, ExtremaJson, StationsJson FROM tbl_DesignStrips ORDER BY Id;";
				using IDataReader dataReader20 = dbCommand20.ExecuteReader();
				while (dataReader20.Read())
				{
					SlabDesignStrip slabDesignStrip = new SlabDesignStrip
					{
						Id = dataReader20.GetInt32(0),
						Name = (dataReader20.IsDBNull(1) ? "" : dataReader20.GetString(1)),
						Story = dataReader20.GetInt32(2),
						Layer = ((!dataReader20.IsDBNull(3)) ? dataReader20.GetString(3) : "A"),
						StripType = ((!dataReader20.IsDBNull(4)) ? dataReader20.GetString(4) : "ColumnStrip"),
						StartX = dataReader20.GetDouble(5),
						StartY = dataReader20.GetDouble(6),
						EndX = dataReader20.GetDouble(7),
						EndY = dataReader20.GetDouble(8),
						WidthLeft = dataReader20.GetDouble(9),
						WidthRight = dataReader20.GetDouble(10),
						Thickness = dataReader20.GetDouble(11),
						MnegStart = dataReader20.GetDouble(12),
						MposMid = dataReader20.GetDouble(13),
						MnegEnd = dataReader20.GetDouble(14),
						Vmax = dataReader20.GetDouble(15),
						AsTopStart = dataReader20.GetDouble(16),
						AsBotMid = dataReader20.GetDouble(17),
						AsTopEnd = dataReader20.GetDouble(18),
						RebarTopStart = (dataReader20.IsDBNull(19) ? "" : dataReader20.GetString(19)),
						RebarBotMid = (dataReader20.IsDBNull(20) ? "" : dataReader20.GetString(20)),
						RebarTopEnd = (dataReader20.IsDBNull(21) ? "" : dataReader20.GetString(21)),
						FsTopStart = dataReader20.GetDouble(22),
						FsBotMid = dataReader20.GetDouble(23),
						FsTopEnd = dataReader20.GetDouble(24),
						CrackShort = ((!dataReader20.IsDBNull(25)) ? dataReader20.GetString(25) : ""),
						CrackLong = ((!dataReader20.IsDBNull(26)) ? dataReader20.GetString(26) : ""),
						CrackStatus = ((!dataReader20.IsDBNull(27)) ? dataReader20.GetString(27) : ""),
						DeflectionVal = dataReader20.GetDouble(28),
						DeflectionLimit = dataReader20.GetDouble(29),
						DeflectionDisplay = ((!dataReader20.IsDBNull(30)) ? dataReader20.GetString(30) : ""),
						DeflectionStatus = (dataReader20.IsDBNull(31) ? "" : dataReader20.GetString(31))
					};
					if (!dataReader20.IsDBNull(32))
					{
						try
						{
							List<StripSpanResult> list3 = JsonConvert.DeserializeObject<List<StripSpanResult>>(dataReader20.GetString(32));
							if (list3 != null)
							{
								slabDesignStrip.Spans.AddRange(list3);
							}
						}
						catch
						{
						}
					}
					if (!dataReader20.IsDBNull(33))
					{
						try
						{
							List<StripStationResult> list4 = JsonConvert.DeserializeObject<List<StripStationResult>>(dataReader20.GetString(33));
							if (list4 != null)
							{
								slabDesignStrip.Extrema.AddRange(list4);
							}
						}
						catch
						{
						}
					}
					if (!dataReader20.IsDBNull(34))
					{
						try
						{
							List<(double, double, double)> list5 = JsonConvert.DeserializeObject<List<(double, double, double)>>(dataReader20.GetString(34));
							if (list5 != null)
							{
								slabDesignStrip.Stations.AddRange(list5);
							}
						}
						catch
						{
						}
					}
					DDYGXq7YUAf.DesignStrips.Add(slabDesignStrip);
				}
			}
			using (IDbCommand dbCommand21 = dbConnection.CreateCommand())
			{
				dbCommand21.CommandText = "SELECT Value FROM tbl_Design_SlabConfig WHERE Key = 'SlabRebarConfig';";
				object obj64 = dbCommand21.ExecuteScalar();
				if (obj64 != null && obj64 != DBNull.Value)
				{
					try
					{
						HtSlabRebarDesignConfig htSlabRebarDesignConfig = JsonConvert.DeserializeObject<HtSlabRebarDesignConfig>(obj64.ToString());
						if (htSlabRebarDesignConfig != null)
						{
							DDYGXq7YUAf.SlabRebarConfig = htSlabRebarDesignConfig;
						}
					}
					catch
					{
					}
				}
			}
			FoundationWorkspace pileFoundationEngine = hTAnalysisViewModel_0.PileFoundationEngine;
			FoundationWorkspace stripFoundationEngine = hTAnalysisViewModel_0.StripFoundationEngine;
			FoundationWorkspace singleFootingEngine = hTAnalysisViewModel_0.SingleFootingEngine;
			if (pileFoundationEngine != null && stripFoundationEngine != null && singleFootingEngine != null)
			{
				pileFoundationEngine.WorkspaceKind = "PILE";
				stripFoundationEngine.WorkspaceKind = "STRIP";
				singleFootingEngine.WorkspaceKind = "SINGLE";
				FoundationWorkspace[] array = new FoundationWorkspace[3] { pileFoundationEngine, stripFoundationEngine, singleFootingEngine };
				FoundationWorkspace[] array2 = array;
				foreach (FoundationWorkspace obj66 in array2)
				{
					obj66.StripFootings.Clear();
					obj66.SoilBays.Clear();
					obj66.OuterPolygon.Clear();
					obj66.TieBeams.Clear();
					obj66.PileCaps.Clear();
					obj66.AllPiles.Clear();
					obj66.SingleFootings.Clear();
					obj66.AllBaseReactions.Clear();
					obj66.BaseReactions.Clear();
					obj66.FoundationCombos.Clear();
					obj66.ComboFilterOptions.Clear();
					obj66.LastReactionSyncTime = null;
					obj66.SyncedComboCount = 0;
					obj66.SyncedNodeCount = 0;
				}
				using (IDbCommand dbCommand22 = dbConnection.CreateCommand())
				{
					dbCommand22.CommandText = "SELECT Id, Name, AxisName, StartColumnId, EndColumnId, X1, Y1, X2, Y2, BeamWidth, BeamHeight, FlangeWidth, FlangeThickness, IsCentric, BoundarySide, SoilModulusCz, SoilCapacityRtc, ConcreteGrade, PMax, PMin, PAvg, MLeft, MMid, MRight, VMax, GoverningCombo FROM tbl_Foundation_StripFootings;";
					using IDataReader dataReader21 = dbCommand22.ExecuteReader();
					while (dataReader21.Read())
					{
						stripFoundationEngine.StripFootings.Add(new HtStripFootingModel
						{
							Id = dataReader21.GetInt32(0),
							Name = (dataReader21.IsDBNull(1) ? "" : dataReader21.GetString(1)),
							AxisName = ((!dataReader21.IsDBNull(2)) ? dataReader21.GetString(2) : ""),
							StartColumnId = dataReader21.GetInt32(3),
							EndColumnId = dataReader21.GetInt32(4),
							X1 = dataReader21.GetDouble(5),
							Y1 = dataReader21.GetDouble(6),
							X2 = dataReader21.GetDouble(7),
							Y2 = dataReader21.GetDouble(8),
							BeamWidth = dataReader21.GetDouble(9),
							BeamHeight = dataReader21.GetDouble(10),
							FlangeWidth = dataReader21.GetDouble(11),
							FlangeThickness = dataReader21.GetDouble(12),
							IsCentric = (dataReader21.GetInt32(13) == 1),
							BoundarySide = ((!dataReader21.IsDBNull(14)) ? dataReader21.GetString(14) : "both"),
							SoilModulusCz = dataReader21.GetDouble(15),
							SoilCapacityRtc = dataReader21.GetDouble(16),
							ConcreteGrade = (dataReader21.IsDBNull(17) ? "B25" : dataReader21.GetString(17)),
							PMax = dataReader21.GetDouble(18),
							PMin = dataReader21.GetDouble(19),
							PAvg = dataReader21.GetDouble(20),
							MLeft = dataReader21.GetDouble(21),
							MMid = dataReader21.GetDouble(22),
							MRight = dataReader21.GetDouble(23),
							VMax = dataReader21.GetDouble(24),
							GoverningCombo = ((!dataReader21.IsDBNull(25)) ? dataReader21.GetString(25) : "")
						});
					}
				}
				using (IDbCommand dbCommand23 = dbConnection.CreateCommand())
				{
					dbCommand23.CommandText = "SELECT Id, Label, X1, Y1, X2, Y2, HoleX1, HoleY1, HoleX2, HoleY2 FROM tbl_Foundation_SoilBays;";
					using IDataReader dataReader22 = dbCommand23.ExecuteReader();
					while (dataReader22.Read())
					{
						stripFoundationEngine.SoilBays.Add(new HtSoilBay
						{
							Id = (dataReader22.IsDBNull(0) ? "" : dataReader22.GetString(0)),
							Label = (dataReader22.IsDBNull(1) ? "" : dataReader22.GetString(1)),
							X1 = dataReader22.GetDouble(2),
							Y1 = dataReader22.GetDouble(3),
							X2 = dataReader22.GetDouble(4),
							Y2 = dataReader22.GetDouble(5),
							HoleX1 = dataReader22.GetDouble(6),
							HoleY1 = dataReader22.GetDouble(7),
							HoleX2 = dataReader22.GetDouble(8),
							HoleY2 = dataReader22.GetDouble(9)
						});
					}
				}
				using (IDbCommand dbCommand24 = dbConnection.CreateCommand())
				{
					dbCommand24.CommandText = "SELECT X, Y, Type FROM tbl_Foundation_OuterPolygon ORDER BY Id;";
					using IDataReader dataReader23 = dbCommand24.ExecuteReader();
					while (dataReader23.Read())
					{
						stripFoundationEngine.OuterPolygon.Add(new HtOuterVertex
						{
							X = dataReader23.GetDouble(0),
							Y = dataReader23.GetDouble(1),
							Type = (dataReader23.IsDBNull(2) ? "" : dataReader23.GetString(2))
						});
					}
				}
				using (IDbCommand dbCommand25 = dbConnection.CreateCommand())
				{
					dbCommand25.CommandText = "SELECT Id, Name, StartCapId, EndCapId, X1, Y1, X2, Y2, Width, Height, ClearX1, ClearY1, ClearX2, ClearY2, HasClearSpan FROM tbl_Foundation_TieBeams;";
					using IDataReader dataReader24 = dbCommand25.ExecuteReader();
					while (dataReader24.Read())
					{
						pileFoundationEngine.TieBeams.Add(new HtTieBeamModel
						{
							Id = dataReader24.GetInt32(0),
							Name = (dataReader24.IsDBNull(1) ? "" : dataReader24.GetString(1)),
							StartCapId = dataReader24.GetInt32(2),
							EndCapId = dataReader24.GetInt32(3),
							X1 = dataReader24.GetDouble(4),
							Y1 = dataReader24.GetDouble(5),
							X2 = dataReader24.GetDouble(6),
							Y2 = dataReader24.GetDouble(7),
							Width = dataReader24.GetDouble(8),
							Height = dataReader24.GetDouble(9),
							ClearX1 = dataReader24.GetDouble(10),
							ClearY1 = dataReader24.GetDouble(11),
							ClearX2 = dataReader24.GetDouble(12),
							ClearY2 = dataReader24.GetDouble(13),
							HasClearSpan = (dataReader24.GetInt32(14) == 1)
						});
					}
				}
				Dictionary<int, HtPileCapModel> dictionary8 = new Dictionary<int, HtPileCapModel>();
				using (IDbCommand dbCommand26 = dbConnection.CreateCommand())
				{
					dbCommand26.CommandText = "SELECT Id, ColumnId, ColumnName, Cx, Cy, Width, Length, Thickness, AngleDeg, ConcreteGrade, ColumnCenterX, ColumnCenterY, ColumnWidth, ColumnHeight, PresetType, EccentricityType, EdgeDistanceC0, PileShape, PileDiameter, PileSpacing, CapShapeType, IsFlippedX, IsFlippedY FROM tbl_Foundation_PileCaps;";
					using IDataReader dataReader25 = dbCommand26.ExecuteReader();
					while (dataReader25.Read())
					{
						HtPileCapModel htPileCapModel = new HtPileCapModel
						{
							Id = dataReader25.GetInt32(0),
							ColumnId = dataReader25.GetInt32(1),
							ColumnName = (dataReader25.IsDBNull(2) ? "" : dataReader25.GetString(2)),
							Cx = dataReader25.GetDouble(3),
							Cy = dataReader25.GetDouble(4),
							Width = dataReader25.GetDouble(5),
							Length = dataReader25.GetDouble(6),
							Thickness = dataReader25.GetDouble(7),
							AngleDeg = dataReader25.GetDouble(8),
							ConcreteGrade = ((!dataReader25.IsDBNull(9)) ? dataReader25.GetString(9) : "B25"),
							ColumnCenterX = dataReader25.GetDouble(10),
							ColumnCenterY = dataReader25.GetDouble(11),
							ColumnWidth = dataReader25.GetDouble(12),
							ColumnHeight = dataReader25.GetDouble(13),
							PresetType = ((!dataReader25.IsDBNull(14)) ? dataReader25.GetString(14) : ""),
							EccentricityType = ((!dataReader25.IsDBNull(15)) ? dataReader25.GetString(15) : ""),
							EdgeDistanceC0 = dataReader25.GetDouble(16),
							PileShape = (dataReader25.IsDBNull(17) ? "Round" : dataReader25.GetString(17)),
							PileDiameter = dataReader25.GetDouble(18),
							PileSpacing = dataReader25.GetDouble(19),
							CapShapeType = ((!dataReader25.IsDBNull(20)) ? dataReader25.GetString(20) : ""),
							IsFlippedX = (dataReader25.GetInt32(21) == 1),
							IsFlippedY = (dataReader25.GetInt32(22) == 1)
						};
						pileFoundationEngine.PileCaps.Add(htPileCapModel);
						dictionary8[htPileCapModel.Id] = htPileCapModel;
					}
				}
				using (IDbCommand dbCommand27 = dbConnection.CreateCommand())
				{
					dbCommand27.CommandText = "SELECT Id, PileCapId, X, Y, Diameter, Rallow, Kz, ActualForce, SettlementMm, GoverningCombo FROM tbl_Foundation_Piles;";
					using IDataReader dataReader26 = dbCommand27.ExecuteReader();
					while (dataReader26.Read())
					{
						HtPileModel htPileModel = new HtPileModel
						{
							Id = dataReader26.GetInt32(0),
							PileCapId = dataReader26.GetInt32(1),
							X = dataReader26.GetDouble(2),
							Y = dataReader26.GetDouble(3),
							Diameter = dataReader26.GetDouble(4),
							Rallow = dataReader26.GetDouble(5),
							Kz = dataReader26.GetDouble(6),
							ActualForce = dataReader26.GetDouble(7),
							SettlementMm = dataReader26.GetDouble(8),
							GoverningCombo = (dataReader26.IsDBNull(9) ? "" : dataReader26.GetString(9))
						};
						pileFoundationEngine.AllPiles.Add(htPileModel);
						if (dictionary8.TryGetValue(htPileModel.PileCapId, out var value15))
						{
							value15.Piles.Add(htPileModel);
						}
					}
				}
				using (IDbCommand dbCommand28 = dbConnection.CreateCommand())
				{
					dbCommand28.CommandText = "SELECT ColumnId, ColumnName, X, Y, Z, ColWidth, ColHeight, ColRotationDeg, Lx, Ly, ThicknessH, DepthDf, CoverMm, ConcreteGrade, SteelGrade, SoilCapacityRtc, SoilGamma, SoilPhi, SoilC, GoverningCombo, N_ULS, Mx_ULS, My_ULS, N_SLS, Mx_SLS, Pmax, Pmin, Ptb, SettlementMm, Status, AsReqX, AsReqY, RebarChosenX, RebarChosenY FROM tbl_Foundation_SingleFootings;";
					using IDataReader dataReader27 = dbCommand28.ExecuteReader();
					while (dataReader27.Read())
					{
						singleFootingEngine.SingleFootings.Add(new IsolatedFootingDesignRow
						{
							ColumnId = dataReader27.GetInt32(0),
							ColumnName = (dataReader27.IsDBNull(1) ? "" : dataReader27.GetString(1)),
							X = dataReader27.GetDouble(2),
							Y = dataReader27.GetDouble(3),
							Z = dataReader27.GetDouble(4),
							ColWidth = dataReader27.GetDouble(5),
							ColHeight = dataReader27.GetDouble(6),
							ColRotationDeg = dataReader27.GetDouble(7),
							Lx = dataReader27.GetDouble(8),
							Ly = dataReader27.GetDouble(9),
							ThicknessH = dataReader27.GetDouble(10),
							DepthDf = dataReader27.GetDouble(11),
							CoverMm = dataReader27.GetDouble(12),
							ConcreteGrade = (dataReader27.IsDBNull(13) ? "B20" : dataReader27.GetString(13)),
							SteelGrade = ((!dataReader27.IsDBNull(14)) ? dataReader27.GetString(14) : "CB300-V"),
							SoilCapacityRtc = dataReader27.GetDouble(15),
							SoilGamma = dataReader27.GetDouble(16),
							SoilPhi = dataReader27.GetDouble(17),
							SoilC = dataReader27.GetDouble(18),
							GoverningCombo = ((!dataReader27.IsDBNull(19)) ? dataReader27.GetString(19) : "-"),
							N_ULS = dataReader27.GetDouble(20),
							Mx_ULS = dataReader27.GetDouble(21),
							My_ULS = dataReader27.GetDouble(22),
							N_SLS = dataReader27.GetDouble(23),
							Mx_SLS = dataReader27.GetDouble(24),
							Pmax = dataReader27.GetDouble(25),
							Pmin = dataReader27.GetDouble(26),
							Ptb = dataReader27.GetDouble(27),
							SettlementMm = dataReader27.GetDouble(28),
							Status = (dataReader27.IsDBNull(29) ? "CHUA TINH" : dataReader27.GetString(29)),
							AsReqX = dataReader27.GetDouble(30),
							AsReqY = dataReader27.GetDouble(31),
							RebarChosenX = ((!dataReader27.IsDBNull(32)) ? dataReader27.GetString(32) : "-"),
							RebarChosenY = ((!dataReader27.IsDBNull(33)) ? dataReader27.GetString(33) : "-")
						});
					}
				}
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				bool flag3 = false;
				try
				{
					using IDbCommand dbCommand29 = dbConnection.CreateCommand();
					dbCommand29.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='tbl_Foundation_Workspaces';";
					flag3 = dbCommand29.ExecuteScalar() != null;
				}
				catch
				{
				}
				if (flag3)
				{
					using IDbCommand dbCommand30 = dbConnection.CreateCommand();
					dbCommand30.CommandText = "SELECT WorkspaceKind, SettingsJson, BaseReactionsJson, CombosJson, ElementsJson, MetadataJson FROM tbl_Foundation_Workspaces;";
					using IDataReader dataReader28 = dbCommand30.ExecuteReader();
					while (dataReader28.Read())
					{
						string text = ((!dataReader28.IsDBNull(0)) ? dataReader28.GetString(0).Trim().ToUpperInvariant() : "");
						FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT2 = text switch
						{
							"PILE" => pileFoundationEngine, 
							"SINGLE" => singleFootingEngine, 
							"STRIP" => stripFoundationEngine, 
							_ => null, 
						};
						if (tJ0Ku2NvcgRpSI7lxVT2 != null)
						{
							hashSet.Add(text);
							string string_1 = (dataReader28.IsDBNull(1) ? "" : dataReader28.GetString(1));
							string string_2 = ((!dataReader28.IsDBNull(2)) ? dataReader28.GetString(2) : "");
							string string_3 = ((!dataReader28.IsDBNull(3)) ? dataReader28.GetString(3) : "");
							string string_4 = ((!dataReader28.IsDBNull(4)) ? dataReader28.GetString(4) : "");
							string string_5 = (dataReader28.IsDBNull(5) ? "" : dataReader28.GetString(5));
							J5PNKDvuLM8(tJ0Ku2NvcgRpSI7lxVT2, string_1, string_2, string_3, string_4, string_5);
						}
					}
				}
				if (hashSet.Count < 3)
				{
					Dictionary<string, string> dictionary9 = new Dictionary<string, string>();
					using (IDbCommand dbCommand31 = dbConnection.CreateCommand())
					{
						dbCommand31.CommandText = "SELECT Key, Value FROM tbl_Foundation_Settings;";
						using IDataReader dataReader29 = dbCommand31.ExecuteReader();
						while (dataReader29.Read())
						{
							dictionary9[dataReader29.GetString(0)] = (dataReader29.IsDBNull(1) ? "" : dataReader29.GetString(1));
						}
					}
					List<HtColumnBaseReaction> list6 = new List<HtColumnBaseReaction>();
					using (IDbCommand dbCommand32 = dbConnection.CreateCommand())
					{
						bool flag4 = false;
						try
						{
							using IDbCommand dbCommand33 = dbConnection.CreateCommand();
							dbCommand33.CommandText = "SELECT Z FROM tbl_Foundation_BaseReactions LIMIT 1;";
							dbCommand33.ExecuteScalar();
							flag4 = true;
						}
						catch
						{
						}
						dbCommand32.CommandText = (flag4 ? "SELECT ColumnId, ColumnName, X, Y, ComboName, N, Mx, My, Vx, Vy, Z, Width, Height, RotationDeg FROM tbl_Foundation_BaseReactions;" : "SELECT ColumnId, ColumnName, X, Y, ComboName, N, Mx, My, Vx, Vy FROM tbl_Foundation_BaseReactions;");
						using IDataReader dataReader30 = dbCommand32.ExecuteReader();
						while (dataReader30.Read())
						{
							string text2 = (dataReader30.IsDBNull(4) ? "" : dataReader30.GetString(4));
							bool isServiceability = text2.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || text2.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || text2.StartsWith("SERV", StringComparison.OrdinalIgnoreCase) || text2.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0;
							HtColumnBaseReaction htColumnBaseReaction = new HtColumnBaseReaction
							{
								ColumnId = dataReader30.GetInt32(0),
								ColumnName = (dataReader30.IsDBNull(1) ? "" : dataReader30.GetString(1)),
								X = dataReader30.GetDouble(2),
								Y = dataReader30.GetDouble(3),
								ComboName = text2,
								IsServiceability = isServiceability,
								N = dataReader30.GetDouble(5),
								Mx = dataReader30.GetDouble(6),
								My = dataReader30.GetDouble(7),
								Vx = dataReader30.GetDouble(8),
								Vy = dataReader30.GetDouble(9)
							};
							if (flag4 && dataReader30.FieldCount >= 14)
							{
								htColumnBaseReaction.Z = (dataReader30.IsDBNull(10) ? 0.0 : dataReader30.GetDouble(10));
								htColumnBaseReaction.Width = (dataReader30.IsDBNull(11) ? 0.22 : dataReader30.GetDouble(11));
								htColumnBaseReaction.Height = (dataReader30.IsDBNull(12) ? 0.35 : dataReader30.GetDouble(12));
								htColumnBaseReaction.RotationDeg = ((!dataReader30.IsDBNull(13)) ? dataReader30.GetDouble(13) : 0.0);
							}
							if (!string.IsNullOrEmpty(htColumnBaseReaction.ComboName))
							{
								htColumnBaseReaction.ComboReactions[htColumnBaseReaction.ComboName] = (htColumnBaseReaction.N, htColumnBaseReaction.Vx, htColumnBaseReaction.Vy, htColumnBaseReaction.Mx, htColumnBaseReaction.My);
							}
							list6.Add(htColumnBaseReaction);
						}
					}
					List<HtFoundationComboItem> list7 = new List<HtFoundationComboItem>();
					using (IDbCommand dbCommand34 = dbConnection.CreateCommand())
					{
						dbCommand34.CommandText = "SELECT Name, IsSelected, Type, FormulaDisplay FROM tbl_Foundation_Combos;";
						using IDataReader dataReader31 = dbCommand34.ExecuteReader();
						while (dataReader31.Read())
						{
							string text3 = dataReader31.GetString(0);
							bool flag5 = dataReader31.GetInt32(1) == 1;
							string text4 = ((!dataReader31.IsDBNull(2)) ? dataReader31.GetString(2) : "");
							bool flag6 = string.Equals(text4, "SLS", StringComparison.OrdinalIgnoreCase) || text3.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || text3.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || text3.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0;
							list7.Add(new HtFoundationComboItem
							{
								Name = text3,
								IsSelected = flag5,
								Type = ((!string.IsNullOrEmpty(text4)) ? text4 : ((!flag6) ? "ULS" : "SLS")),
								IsSelectedSLS = (flag5 & flag6),
								IsSelectedULS = (flag5 && !flag6),
								FormulaDisplay = (dataReader31.IsDBNull(3) ? "" : dataReader31.GetString(3))
							});
						}
					}
					array2 = array;
					foreach (FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT3 in array2)
					{
						if (hashSet.Contains(tJ0Ku2NvcgRpSI7lxVT3.WorkspaceKind))
						{
							continue;
						}
						hsyNKR7PORy(tJ0Ku2NvcgRpSI7lxVT3, dictionary9);
						foreach (HtColumnBaseReaction item4 in list6)
						{
							HtColumnBaseReaction htColumnBaseReaction2 = new HtColumnBaseReaction
							{
								IsSelected = item4.IsSelected,
								NodeId = item4.NodeId,
								ColumnId = item4.ColumnId,
								ColumnName = item4.ColumnName,
								ComboName = item4.ComboName,
								IsServiceability = item4.IsServiceability,
								X = item4.X,
								Y = item4.Y,
								Z = item4.Z,
								Width = item4.Width,
								Height = item4.Height,
								RotationDeg = item4.RotationDeg,
								N = item4.N,
								Vx = item4.Vx,
								Vy = item4.Vy,
								Mx = item4.Mx,
								My = item4.My,
								Mz = item4.Mz
							};
							if (!string.IsNullOrEmpty(htColumnBaseReaction2.ComboName))
							{
								htColumnBaseReaction2.ComboReactions[htColumnBaseReaction2.ComboName] = (htColumnBaseReaction2.N, htColumnBaseReaction2.Vx, htColumnBaseReaction2.Vy, htColumnBaseReaction2.Mx, htColumnBaseReaction2.My);
							}
							tJ0Ku2NvcgRpSI7lxVT3.AllBaseReactions.Add(htColumnBaseReaction2);
						}
						foreach (HtFoundationComboItem item5 in list7)
						{
							tJ0Ku2NvcgRpSI7lxVT3.FoundationCombos.Add(new HtFoundationComboItem
							{
								Name = item5.Name,
								IsSelected = item5.IsSelected,
								IsSelectedULS = item5.IsSelectedULS,
								IsSelectedSLS = item5.IsSelectedSLS,
								Type = item5.Type,
								FormulaDisplay = item5.FormulaDisplay
							});
						}
					}
				}
				array2 = array;
				foreach (FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT4 in array2)
				{
					tJ0Ku2NvcgRpSI7lxVT4.ComboFilterOptions.Clear();
					tJ0Ku2NvcgRpSI7lxVT4.ComboFilterOptions.Add("TAT CA");
					foreach (HtFoundationComboItem foundationCombo in tJ0Ku2NvcgRpSI7lxVT4.FoundationCombos)
					{
						if (!string.IsNullOrEmpty(foundationCombo.Name))
						{
							tJ0Ku2NvcgRpSI7lxVT4.ComboFilterOptions.Add(foundationCombo.Name);
						}
					}
					if (string.IsNullOrEmpty(tJ0Ku2NvcgRpSI7lxVT4.SelectedComboFilter))
					{
						tJ0Ku2NvcgRpSI7lxVT4.SelectedComboFilter = "TAT CA";
					}
					tJ0Ku2NvcgRpSI7lxVT4.e5YNvhfw7mI();
					if (string.IsNullOrEmpty(tJ0Ku2NvcgRpSI7lxVT4.SummaryText))
					{
						tJ0Ku2NvcgRpSI7lxVT4.SummaryText = ((tJ0Ku2NvcgRpSI7lxVT4.AllBaseReactions.Count <= 0) ? "Chua co du lieu phan luc chan cot." : $"Da nap {tJ0Ku2NvcgRpSI7lxVT4.AllBaseReactions.Count} ban ghi phan luc chan cot tu CSDL.");
					}
					tJ0Ku2NvcgRpSI7lxVT4.znoNvDXXobd();
				}
				foreach (HtStripFootingModel stripFooting in stripFoundationEngine.StripFootings)
				{
					if (stripFooting.SlabBoundary == null || stripFooting.SlabBoundary.Count == 0)
					{
						stripFooting.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(stripFooting, stripFoundationEngine);
					}
				}
				hTAnalysisViewModel_0.g0TNYssnUx6();
			}
			DDYGXq7YUAf.CaseResultsCache.Clear();
			List<string> list8 = new List<string>();
			using (IDbCommand dbCommand35 = dbConnection.CreateCommand())
			{
				dbCommand35.CommandText = "SELECT ComboName, SnapshotJson FROM tbl_Results_CaseSnapshots;";
				using IDataReader dataReader32 = dbCommand35.ExecuteReader();
				while (dataReader32.Read())
				{
					string text5 = dataReader32.GetString(0);
					list8.Add(text5);
					if (dataReader32.IsDBNull(1))
					{
						continue;
					}
					string value16 = dataReader32.GetString(1);
					try
					{
						HtCaseResultSnapshot htCaseResultSnapshot = JsonConvert.DeserializeObject<HtCaseResultSnapshot>(value16);
						if (htCaseResultSnapshot != null)
						{
							DDYGXq7YUAf.CaseResultsCache[text5] = htCaseResultSnapshot;
						}
					}
					catch
					{
					}
				}
			}
			foreach (string item6 in list8)
			{
				if (DDYGXq7YUAf.CaseResultsCache.ContainsKey(item6))
				{
					continue;
				}
				HtCaseResultSnapshot htCaseResultSnapshot2 = new HtCaseResultSnapshot();
				using (IDbCommand dbCommand36 = dbConnection.CreateCommand())
				{
					dbCommand36.CommandText = "SELECT BeamId, Mleft, Mright, Mmid, Vleft, Vright, N, Mmax, Vmax, MleftCenter, MrightCenter FROM tbl_Results_BeamSummary WHERE ComboName = @cb;";
					oLQNKxJ99Q7(dbCommand36, "@cb", item6);
					using IDataReader dataReader33 = dbCommand36.ExecuteReader();
					while (dataReader33.Read())
					{
						int int9 = dataReader33.GetInt32(0);
						htCaseResultSnapshot2.Beams.Add((int9, new List<HtStationForce>(), dataReader33.GetDouble(1), dataReader33.GetDouble(2), dataReader33.GetDouble(3), dataReader33.GetDouble(4), dataReader33.GetDouble(5), dataReader33.GetDouble(6), dataReader33.GetDouble(7), dataReader33.GetDouble(8), dataReader33.GetDouble(9), dataReader33.GetDouble(10)));
					}
				}
				using (IDbCommand dbCommand37 = dbConnection.CreateCommand())
				{
					dbCommand37.CommandText = "SELECT BeamId, X, M, V, N, M2, V3, T, IsMeshNode FROM tbl_Results_BeamStations WHERE ComboName = @cb ORDER BY BeamId, StationIndex;";
					oLQNKxJ99Q7(dbCommand37, "@cb", item6);
					using IDataReader dataReader34 = dbCommand37.ExecuteReader();
					while (dataReader34.Read())
					{
						int l0aGXdJHIja = dataReader34.GetInt32(0);
						int num84 = htCaseResultSnapshot2.Beams.FindIndex(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) x) => x.BeamId == l0aGXdJHIja);
						if (num84 >= 0)
						{
							htCaseResultSnapshot2.Beams[num84].Stations.Add(new HtStationForce
							{
								X = dataReader34.GetDouble(1),
								M = dataReader34.GetDouble(2),
								V = dataReader34.GetDouble(3),
								N = dataReader34.GetDouble(4),
								M2 = dataReader34.GetDouble(5),
								V3 = dataReader34.GetDouble(6),
								T = dataReader34.GetDouble(7),
								IsMeshNode = (dataReader34.GetInt32(8) == 1)
							});
						}
					}
				}
				using (IDbCommand dbCommand38 = dbConnection.CreateCommand())
				{
					dbCommand38.CommandText = "SELECT ColumnId, N, Mtop, Mbot, V, M3Top, M3Bot, M2Top, M2Bot FROM tbl_Results_ColumnForces WHERE ComboName = @cb;";
					oLQNKxJ99Q7(dbCommand38, "@cb", item6);
					using IDataReader dataReader35 = dbCommand38.ExecuteReader();
					while (dataReader35.Read())
					{
						htCaseResultSnapshot2.Columns.Add((dataReader35.GetInt32(0), dataReader35.GetDouble(1), dataReader35.GetDouble(2), dataReader35.GetDouble(3), dataReader35.GetDouble(4), dataReader35.GetDouble(5), dataReader35.GetDouble(6), dataReader35.GetDouble(7), dataReader35.GetDouble(8)));
					}
				}
				Dictionary<int, double[]> dictionary10 = new Dictionary<int, double[]>();
				using (IDbCommand dbCommand39 = dbConnection.CreateCommand())
				{
					dbCommand39.CommandText = "SELECT NodeId, Fx, Fy, Fz, Mx, My, Mz FROM tbl_Results_Reactions WHERE ComboName = @cb;";
					oLQNKxJ99Q7(dbCommand39, "@cb", item6);
					using IDataReader dataReader36 = dbCommand39.ExecuteReader();
					while (dataReader36.Read())
					{
						int int10 = dataReader36.GetInt32(0);
						dictionary10[int10] = new double[6]
						{
							dataReader36.GetDouble(1),
							dataReader36.GetDouble(2),
							dataReader36.GetDouble(3),
							dataReader36.GetDouble(4),
							dataReader36.GetDouble(5),
							dataReader36.GetDouble(6)
						};
					}
				}
				using (IDbCommand dbCommand40 = dbConnection.CreateCommand())
				{
					dbCommand40.CommandText = "SELECT NodeId, Ux, Uy, Uz FROM tbl_Results_Displacements WHERE ComboName = @cb;";
					oLQNKxJ99Q7(dbCommand40, "@cb", item6);
					using IDataReader dataReader37 = dbCommand40.ExecuteReader();
					while (dataReader37.Read())
					{
						int int11 = dataReader37.GetInt32(0);
						double[] item = new double[6]
						{
							dataReader37.GetDouble(1) / 1000.0,
							dataReader37.GetDouble(2) / 1000.0,
							dataReader37.GetDouble(3) / 1000.0,
							0.0,
							0.0,
							0.0
						};
						double[] item2 = (dictionary10.TryGetValue(int11, out var value17) ? value17 : new double[6]);
						htCaseResultSnapshot2.Nodes.Add((int11, item, item2));
					}
				}
				foreach (KeyValuePair<int, double[]> bpeGXtMuh8Q in dictionary10)
				{
					if (!htCaseResultSnapshot2.Nodes.Any(((int NodeId, double[] U, double[] Reaction) n) => n.NodeId == bpeGXtMuh8Q.Key))
					{
						htCaseResultSnapshot2.Nodes.Add((bpeGXtMuh8Q.Key, new double[6], bpeGXtMuh8Q.Value));
					}
				}
				DDYGXq7YUAf.CaseResultsCache[item6] = htCaseResultSnapshot2;
			}
			if (dictionary.TryGetValue("ShowColumns", out var value18) && bool.TryParse(value18, out var result6))
			{
				hTAnalysisViewModel_0.IsShowColumns = result6;
			}
			if (dictionary.TryGetValue("ShowBeams", out var value19) && bool.TryParse(value19, out var result7))
			{
				hTAnalysisViewModel_0.IsShowBeams = result7;
			}
			if (dictionary.TryGetValue("ShowSlabs", out var value20) && bool.TryParse(value20, out var result8))
			{
				hTAnalysisViewModel_0.IsShowSlabs = result8;
			}
			if (dictionary.TryGetValue("ShowGrids", out var value21) && bool.TryParse(value21, out var result9))
			{
				hTAnalysisViewModel_0.IsShowGrids = result9;
			}
			if (dictionary.TryGetValue("ShowValues", out var value22) && bool.TryParse(value22, out var result10))
			{
				hTAnalysisViewModel_0.IsShowValues = result10;
			}
			if (dictionary.TryGetValue("ShowForces", out var value23) && bool.TryParse(value23, out var result11))
			{
				hTAnalysisViewModel_0.IsShowForces = result11;
			}
			if (dictionary.TryGetValue("DisplayMode", out var value24))
			{
				hTAnalysisViewModel_0.DisplayMode = value24;
			}
			if (dictionary.TryGetValue("ActiveViewTab", out var value25))
			{
				hTAnalysisViewModel_0.ActiveViewTab = value25;
			}
			if (dictionary.TryGetValue("ActiveModuleIndex", out var value26) && int.TryParse(value26, out var result12) && result12 >= 1 && result12 <= 9)
			{
				hTAnalysisViewModel_0.ActiveModule = result12;
			}
			if (dictionary.TryGetValue("ActiveCase", out var value27))
			{
				hTAnalysisViewModel_0.ActiveCase = value27;
			}
			try
			{
				DDYGXq7YUAf.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(DDYGXq7YUAf);
			}
			catch
			{
			}
			hTAnalysisViewModel_0.LuQNp6Z308o();
			hTAnalysisViewModel_0.M10NYnhWY27();
			bool result13 = false;
			if (dictionary.TryGetValue("HasValidResults", out var value28))
			{
				bool.TryParse(value28, out result13);
			}
			if (result13 && DDYGXq7YUAf.CaseResultsCache.Count > 0)
			{
				hTAnalysisViewModel_0.HasValidResults = true;
				string key2 = (string.IsNullOrEmpty(hTAnalysisViewModel_0.ActiveCase) ? "UCOMBO1" : hTAnalysisViewModel_0.ActiveCase);
				if (!DDYGXq7YUAf.CaseResultsCache.TryGetValue(key2, out var value29))
				{
					if (DDYGXq7YUAf.CaseResultsCache.Count > 0)
					{
						KeyValuePair<string, HtCaseResultSnapshot> keyValuePair = DDYGXq7YUAf.CaseResultsCache.First();
						hTAnalysisViewModel_0.ActiveCase = keyValuePair.Key;
						FemSolverModel object_ = DDYGXq7YUAf.FemModel ?? HtFemAnalysisRunner.AwFN5nfovyq(DDYGXq7YUAf);
						HtFemAnalysisRunner.ghGN5C1lF6Z(DDYGXq7YUAf, object_, keyValuePair.Value);
					}
				}
				else
				{
					FemSolverModel object_2 = DDYGXq7YUAf.FemModel ?? HtFemAnalysisRunner.AwFN5nfovyq(DDYGXq7YUAf);
					HtFemAnalysisRunner.ghGN5C1lF6Z(DDYGXq7YUAf, object_2, value29);
				}
				hTAnalysisViewModel_0.LN4NdSqkkwx();
				hTAnalysisViewModel_0.xuwNYUXLXOl();
				hTAnalysisViewModel_0.Gg2NpBbOYlk();
			}
			return true;
			HtNode JWaNKGpN0Qj(double double_0, double double_1, double double_2, int int_0)
			{
				double num85 = double.MaxValue;
				HtNode htNode4 = null;
				foreach (HtNode node in DDYGXq7YUAf.Nodes)
				{
					double num86 = (node.X - double_0) * (node.X - double_0) + (node.Y - double_1) * (node.Y - double_1) + (node.Z - double_2) * (node.Z - double_2);
					if (num86 < num85)
					{
						num85 = num86;
						htNode4 = node;
					}
				}
				if (htNode4 == null || !(num85 < 0.0144))
				{
					M4eGXgKrQBX++;
					HtNode htNode5 = new HtNode
					{
						Id = M4eGXgKrQBX,
						Story = int_0,
						X = Math.Round(double_0, 4),
						Y = Math.Round(double_1, 4),
						Z = Math.Round(double_2, 4)
					};
					DDYGXq7YUAf.Nodes.Add(htNode5);
					sBjGXaOLgPT[htNode5.Id] = htNode5;
					return htNode5;
				}
				return htNode4;
			}
		}
		HtFemSessionData htFemSessionData = FemSessionSerializer.Dv9NKLYPj86(string_0);
		if (htFemSessionData == null)
		{
			return false;
		}
		FemSessionSerializer.F3XNKn9rNMN(hTAnalysisViewModel_0, htFemSessionData);
		return true;
	}

	static FemSqliteRepository()
	{
		iG0NKh1v6Bj = Encoding.UTF8.GetBytes("SQLite format 3\0");
	}

	internal static bool f3JHQ46dfpN0LNI7doPA()
	{
		return IlCtyu6d2OhUoV73dqbM == null;
	}
}
