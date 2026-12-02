using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

internal static class TinhDamProjectSqliteStore
{
	private static readonly byte[] rOlj2uS9FxO;

	internal static object tfvccB68Nk8eW6xDt6Yv;

	public static IDbConnection Ob9j2fKJ3Bh(string string_0, bool bool_0 = true)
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

	public static bool uCnj2I9n63N(string string_0)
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
				int num = 0;
				while (true)
				{
					if (num >= 16)
					{
						return true;
					}
					if (array[num] != rOlj2uS9FxO[num])
					{
						break;
					}
					num++;
				}
				return false;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static void KW0j2y5V8sH(IDbConnection idbConnection_0)
	{
		using IDbCommand dbCommand = idbConnection_0.CreateCommand();
		dbCommand.CommandText = "\r\n                    CREATE TABLE IF NOT EXISTS tbl_Beam_Meta (\r\n                        Key TEXT PRIMARY KEY,\r\n                        Value TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Beam_BatchItems (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        EtabsName TEXT,\r\n                        Label TEXT,\r\n                        GroupName TEXT,\r\n                        StoryName TEXT,\r\n                        Location TEXT,\r\n                        b REAL,\r\n                        h REAL,\r\n                        SpanLength REAL,\r\n                        X1 REAL, Y1 REAL, Z1 REAL,\r\n                        X2 REAL, Y2 REAL, Z2 REAL,\r\n                        MomentTop REAL,\r\n                        MomentBot REAL,\r\n                        ShearQ REAL,\r\n                        MomentServiceSTop REAL,\r\n                        MomentServiceLTop REAL,\r\n                        MomentServiceSBot REAL,\r\n                        MomentServiceLBot REAL,\r\n                        AsRequiredTop REAL,\r\n                        AsRequiredBot REAL,\r\n                        RebarProvidedTop TEXT,\r\n                        RebarProvidedBot TEXT,\r\n                        StirrupProvided TEXT,\r\n                        StirrupLegs INTEGER,\r\n                        StirrupDiam INTEGER,\r\n                        StirrupSpacing INTEGER,\r\n                        CrackWidthTop REAL,\r\n                        CrackWidthBot REAL,\r\n                        IsPass INTEGER,\r\n                        IsPassCrackTop INTEGER,\r\n                        IsPassCrackBot INTEGER,\r\n                        Cover REAL,\r\n                        ACalcTop REAL,\r\n                        ACalcBot REAL,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE INDEX IF NOT EXISTS idx_beam_batch_story ON tbl_Beam_BatchItems(StoryName);\r\n                    CREATE INDEX IF NOT EXISTS idx_beam_batch_group ON tbl_Beam_BatchItems(GroupName);\r\n                    CREATE INDEX IF NOT EXISTS idx_beam_batch_name ON tbl_Beam_BatchItems(EtabsName);\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Beam_Grids (\r\n                        Direction TEXT,\r\n                        Ordinal INTEGER,\r\n                        Coord REAL,\r\n                        Name TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Beam_PlanColumns (\r\n                        Name TEXT,\r\n                        Label TEXT,\r\n                        StoryName TEXT,\r\n                        CenterX REAL,\r\n                        CenterY REAL,\r\n                        ZMin REAL,\r\n                        ZMax REAL,\r\n                        Width REAL,\r\n                        Depth REAL,\r\n                        Rotation REAL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Beam_PlanSlabs (\r\n                        Name TEXT,\r\n                        Label TEXT,\r\n                        StoryName TEXT,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Beam_PlanBeams (\r\n                        EtabsGroupName TEXT,\r\n                        StoryName TEXT,\r\n                        X1 REAL,\r\n                        Y1 REAL,\r\n                        X2 REAL,\r\n                        Y2 REAL,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Beam_StoryMappings (\r\n                        EtabsStory TEXT,\r\n                        RevitLevelName TEXT\r\n                    );\r\n                ";
		dbCommand.ExecuteNonQuery();
	}

	public static void WM8j2SAxBZ4(string string_0, TinhDamProjectData tinhDamProjectData_0)
	{
		if (File.Exists(string_0))
		{
			try
			{
				File.Delete(string_0);
			}
			catch
			{
			}
		}
		using IDbConnection dbConnection = Ob9j2fKJ3Bh(string_0);
		KW0j2y5V8sH(dbConnection);
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		IDbCommand geWBZ5RE5ww = dbConnection.CreateCommand();
		try
		{
			geWBZ5RE5ww.Transaction = dbTransaction;
			geWBZ5RE5ww.CommandText = "INSERT OR REPLACE INTO tbl_Beam_Meta (Key, Value) VALUES (@k, @v)";
			IDbDataParameter BI0BZuUwkBP = geWBZ5RE5ww.CreateParameter();
			BI0BZuUwkBP.ParameterName = "@k";
			geWBZ5RE5ww.Parameters.Add(BI0BZuUwkBP);
			IDbDataParameter FVOBZ1kZXLv = geWBZ5RE5ww.CreateParameter();
			FVOBZ1kZXLv.ParameterName = "@v";
			geWBZ5RE5ww.Parameters.Add(FVOBZ1kZXLv);
			Dvmj25Ir3lh("Version", tinhDamProjectData_0.Version ?? "2.0-SQLITE");
			Dvmj25Ir3lh("SavedAt", tinhDamProjectData_0.SavedAt.ToString("yyyy-MM-dd HH:mm:ss"));
			Dvmj25Ir3lh("AnalysisMode", ((int)tinhDamProjectData_0.AnalysisMode).ToString());
			Dvmj25Ir3lh("SelectedConcreteGrade", tinhDamProjectData_0.SelectedConcreteGrade);
			Dvmj25Ir3lh("SelectedRebarGrade", tinhDamProjectData_0.SelectedRebarGrade);
			Dvmj25Ir3lh("FilterStory", tinhDamProjectData_0.FilterStory);
			Dvmj25Ir3lh("FilterGroupName", tinhDamProjectData_0.FilterGroupName);
			Dvmj25Ir3lh("ShowBeamName", (!tinhDamProjectData_0.ShowBeamName) ? "0" : "1");
			Dvmj25Ir3lh("ShowSection", (!tinhDamProjectData_0.ShowSection) ? "0" : "1");
			Dvmj25Ir3lh("ShowTopRebar", (!tinhDamProjectData_0.ShowTopRebar) ? "0" : "1");
			Dvmj25Ir3lh("ShowBotRebar", (!tinhDamProjectData_0.ShowBotRebar) ? "0" : "1");
			Dvmj25Ir3lh("ShowStirrup", (!tinhDamProjectData_0.ShowStirrup) ? "0" : "1");
			Dvmj25Ir3lh("ShowGroupName", (!tinhDamProjectData_0.ShowGroupName) ? "0" : "1");
			Dvmj25Ir3lh("ShowDetailName", tinhDamProjectData_0.ShowDetailName ? "1" : "0");
			Dvmj25Ir3lh("ShowCrackCheck", (!tinhDamProjectData_0.ShowCrackCheck) ? "0" : "1");
			Dvmj25Ir3lh("ShowStirrupCheck", (!tinhDamProjectData_0.ShowStirrupCheck) ? "0" : "1");
			Dvmj25Ir3lh("ShowRebarArea", (!tinhDamProjectData_0.ShowRebarArea) ? "0" : "1");
			Dvmj25Ir3lh("MinBeamLength", tinhDamProjectData_0.MinBeamLength);
			Dvmj25Ir3lh("RebarSafetyFactor", tinhDamProjectData_0.RebarSafetyFactor);
			Dvmj25Ir3lh("TextOffsetTop", tinhDamProjectData_0.TextOffsetTop);
			Dvmj25Ir3lh("TextOffsetBot", tinhDamProjectData_0.TextOffsetBot);
			Dvmj25Ir3lh("PlanFontSize", tinhDamProjectData_0.PlanFontSize);
			Dvmj25Ir3lh("SelectedStory", tinhDamProjectData_0.SelectedStory);
			Dvmj25Ir3lh("PlanStory", tinhDamProjectData_0.PlanStory);
			Dvmj25Ir3lh("StoryList", JsonConvert.SerializeObject(tinhDamProjectData_0.StoryList ?? new List<string>()));
			Dvmj25Ir3lh("PlanStoryList", JsonConvert.SerializeObject(tinhDamProjectData_0.PlanStoryList ?? new List<string>()));
			if (tinhDamProjectData_0.Input != null)
			{
				Dvmj25Ir3lh("BeamDesignInput", JsonConvert.SerializeObject(tinhDamProjectData_0.Input));
			}
			void Dvmj25Ir3lh(object object_1, object object_2)
			{
				BI0BZuUwkBP.Value = object_1 ?? string.Empty;
				FVOBZ1kZXLv.Value = object_2 ?? string.Empty;
				geWBZ5RE5ww.ExecuteNonQuery();
			}
		}
		finally
		{
			if (geWBZ5RE5ww != null)
			{
				geWBZ5RE5ww.Dispose();
			}
		}
		if (tinhDamProjectData_0.BatchItems != null && tinhDamProjectData_0.BatchItems.Count > 0)
		{
			using IDbCommand dbCommand = dbConnection.CreateCommand();
			dbCommand.Transaction = dbTransaction;
			dbCommand.CommandText = "\r\n                                INSERT INTO tbl_Beam_BatchItems (\r\n                                    EtabsName, Label, GroupName, StoryName, Location,\r\n                                    b, h, SpanLength, X1, Y1, Z1, X2, Y2, Z2,\r\n                                    MomentTop, MomentBot, ShearQ,\r\n                                    MomentServiceSTop, MomentServiceLTop, MomentServiceSBot, MomentServiceLBot,\r\n                                    AsRequiredTop, AsRequiredBot, RebarProvidedTop, RebarProvidedBot,\r\n                                    StirrupProvided, StirrupLegs, StirrupDiam, StirrupSpacing,\r\n                                    CrackWidthTop, CrackWidthBot, IsPass, IsPassCrackTop, IsPassCrackBot,\r\n                                    Cover, ACalcTop, ACalcBot, DataJson\r\n                                ) VALUES (\r\n                                    @EtabsName, @Label, @GroupName, @StoryName, @Location,\r\n                                    @b, @h, @SpanLength, @X1, @Y1, @Z1, @X2, @Y2, @Z2,\r\n                                    @MomentTop, @MomentBot, @ShearQ,\r\n                                    @MomentServiceSTop, @MomentServiceLTop, @MomentServiceSBot, @MomentServiceLBot,\r\n                                    @AsRequiredTop, @AsRequiredBot, @RebarProvidedTop, @RebarProvidedBot,\r\n                                    @StirrupProvided, @StirrupLegs, @StirrupDiam, @StirrupSpacing,\r\n                                    @CrackWidthTop, @CrackWidthBot, @IsPass, @IsPassCrackTop, @IsPassCrackBot,\r\n                                    @Cover, @ACalcTop, @ACalcBot, @DataJson\r\n                                );";
			IDbDataParameter dbDataParameter = kGdj28Euqi6(dbCommand, "@EtabsName");
			IDbDataParameter dbDataParameter2 = kGdj28Euqi6(dbCommand, "@Label");
			IDbDataParameter dbDataParameter3 = kGdj28Euqi6(dbCommand, "@GroupName");
			IDbDataParameter dbDataParameter4 = kGdj28Euqi6(dbCommand, "@StoryName");
			IDbDataParameter dbDataParameter5 = kGdj28Euqi6(dbCommand, "@Location");
			IDbDataParameter dbDataParameter6 = kGdj28Euqi6(dbCommand, "@b");
			IDbDataParameter dbDataParameter7 = kGdj28Euqi6(dbCommand, "@h");
			IDbDataParameter dbDataParameter8 = kGdj28Euqi6(dbCommand, "@SpanLength");
			IDbDataParameter dbDataParameter9 = kGdj28Euqi6(dbCommand, "@X1");
			IDbDataParameter dbDataParameter10 = kGdj28Euqi6(dbCommand, "@Y1");
			IDbDataParameter dbDataParameter11 = kGdj28Euqi6(dbCommand, "@Z1");
			IDbDataParameter dbDataParameter12 = kGdj28Euqi6(dbCommand, "@X2");
			IDbDataParameter dbDataParameter13 = kGdj28Euqi6(dbCommand, "@Y2");
			IDbDataParameter dbDataParameter14 = kGdj28Euqi6(dbCommand, "@Z2");
			IDbDataParameter dbDataParameter15 = kGdj28Euqi6(dbCommand, "@MomentTop");
			IDbDataParameter dbDataParameter16 = kGdj28Euqi6(dbCommand, "@MomentBot");
			IDbDataParameter dbDataParameter17 = kGdj28Euqi6(dbCommand, "@ShearQ");
			IDbDataParameter dbDataParameter18 = kGdj28Euqi6(dbCommand, "@MomentServiceSTop");
			IDbDataParameter dbDataParameter19 = kGdj28Euqi6(dbCommand, "@MomentServiceLTop");
			IDbDataParameter dbDataParameter20 = kGdj28Euqi6(dbCommand, "@MomentServiceSBot");
			IDbDataParameter dbDataParameter21 = kGdj28Euqi6(dbCommand, "@MomentServiceLBot");
			IDbDataParameter dbDataParameter22 = kGdj28Euqi6(dbCommand, "@AsRequiredTop");
			IDbDataParameter dbDataParameter23 = kGdj28Euqi6(dbCommand, "@AsRequiredBot");
			IDbDataParameter dbDataParameter24 = kGdj28Euqi6(dbCommand, "@RebarProvidedTop");
			IDbDataParameter dbDataParameter25 = kGdj28Euqi6(dbCommand, "@RebarProvidedBot");
			IDbDataParameter dbDataParameter26 = kGdj28Euqi6(dbCommand, "@StirrupProvided");
			IDbDataParameter dbDataParameter27 = kGdj28Euqi6(dbCommand, "@StirrupLegs");
			IDbDataParameter dbDataParameter28 = kGdj28Euqi6(dbCommand, "@StirrupDiam");
			IDbDataParameter dbDataParameter29 = kGdj28Euqi6(dbCommand, "@StirrupSpacing");
			IDbDataParameter dbDataParameter30 = kGdj28Euqi6(dbCommand, "@CrackWidthTop");
			IDbDataParameter dbDataParameter31 = kGdj28Euqi6(dbCommand, "@CrackWidthBot");
			IDbDataParameter dbDataParameter32 = kGdj28Euqi6(dbCommand, "@IsPass");
			IDbDataParameter dbDataParameter33 = kGdj28Euqi6(dbCommand, "@IsPassCrackTop");
			IDbDataParameter dbDataParameter34 = kGdj28Euqi6(dbCommand, "@IsPassCrackBot");
			IDbDataParameter dbDataParameter35 = kGdj28Euqi6(dbCommand, "@Cover");
			IDbDataParameter dbDataParameter36 = kGdj28Euqi6(dbCommand, "@ACalcTop");
			IDbDataParameter dbDataParameter37 = kGdj28Euqi6(dbCommand, "@ACalcBot");
			IDbDataParameter dbDataParameter38 = kGdj28Euqi6(dbCommand, "@DataJson");
			foreach (BeamBatchItem batchItem in tinhDamProjectData_0.BatchItems)
			{
				dbDataParameter.Value = ((object)batchItem.EtabsName) ?? ((object)DBNull.Value);
				dbDataParameter2.Value = batchItem.RevitBeamName ?? ((object)batchItem.EtabsName) ?? ((object)DBNull.Value);
				dbDataParameter3.Value = ((object)batchItem.GroupName) ?? ((object)DBNull.Value);
				dbDataParameter4.Value = ((object)batchItem.StoryName) ?? ((object)DBNull.Value);
				dbDataParameter5.Value = ((object)batchItem.Location) ?? ((object)DBNull.Value);
				dbDataParameter6.Value = batchItem.b;
				dbDataParameter7.Value = batchItem.h;
				dbDataParameter8.Value = batchItem.SpanLength;
				dbDataParameter9.Value = batchItem.X1;
				dbDataParameter10.Value = batchItem.Y1;
				dbDataParameter11.Value = batchItem.Z1;
				dbDataParameter12.Value = batchItem.X2;
				dbDataParameter13.Value = batchItem.Y2;
				dbDataParameter14.Value = batchItem.Z2;
				dbDataParameter15.Value = batchItem.MomentTop;
				dbDataParameter16.Value = batchItem.MomentBot;
				dbDataParameter17.Value = batchItem.ShearQ;
				dbDataParameter18.Value = batchItem.MomentServiceSTop;
				dbDataParameter19.Value = batchItem.MomentServiceLTop;
				dbDataParameter20.Value = batchItem.MomentServiceSBot;
				dbDataParameter21.Value = batchItem.MomentServiceLBot;
				dbDataParameter22.Value = batchItem.AsRequiredTop;
				dbDataParameter23.Value = batchItem.AsRequiredBot;
				dbDataParameter24.Value = ((object)batchItem.RebarProvidedTop) ?? ((object)DBNull.Value);
				dbDataParameter25.Value = ((object)batchItem.RebarProvidedBot) ?? ((object)DBNull.Value);
				dbDataParameter26.Value = ((object)batchItem.StirrupProvided) ?? ((object)DBNull.Value);
				dbDataParameter27.Value = batchItem.StirrupLegs;
				dbDataParameter28.Value = batchItem.StirrupDiam;
				dbDataParameter29.Value = batchItem.StirrupSpacing;
				dbDataParameter30.Value = batchItem.CrackWidthTop;
				dbDataParameter31.Value = batchItem.CrackWidthBot;
				dbDataParameter32.Value = ((batchItem.IsPassTop && batchItem.IsPassBot && batchItem.IsPassShear && batchItem.IsPassCrack) ? 1 : 0);
				dbDataParameter33.Value = (batchItem.IsPassCrackTop ? 1 : 0);
				dbDataParameter34.Value = (batchItem.IsPassCrackBot ? 1 : 0);
				dbDataParameter35.Value = batchItem.Cover;
				dbDataParameter36.Value = batchItem.ACalcTop;
				dbDataParameter37.Value = batchItem.ACalcBot;
				dbDataParameter38.Value = JsonConvert.SerializeObject(batchItem);
				dbCommand.ExecuteNonQuery();
			}
		}
		if (tinhDamProjectData_0.GridXs != null || tinhDamProjectData_0.GridYs != null)
		{
			using IDbCommand dbCommand2 = dbConnection.CreateCommand();
			dbCommand2.Transaction = dbTransaction;
			dbCommand2.CommandText = "INSERT INTO tbl_Beam_Grids (Direction, Ordinal, Coord, Name) VALUES (@dir, @ord, @coord, @name)";
			IDbDataParameter dbDataParameter39 = kGdj28Euqi6(dbCommand2, "@dir");
			IDbDataParameter dbDataParameter40 = kGdj28Euqi6(dbCommand2, "@ord");
			IDbDataParameter dbDataParameter41 = kGdj28Euqi6(dbCommand2, "@coord");
			IDbDataParameter dbDataParameter42 = kGdj28Euqi6(dbCommand2, "@name");
			if (tinhDamProjectData_0.GridXs != null)
			{
				for (int i = 0; i < tinhDamProjectData_0.GridXs.Count; i++)
				{
					dbDataParameter39.Value = "X";
					dbDataParameter40.Value = i;
					dbDataParameter41.Value = tinhDamProjectData_0.GridXs[i];
					dbDataParameter42.Value = ((tinhDamProjectData_0.GridXNames == null || i >= tinhDamProjectData_0.GridXNames.Count) ? (i + 1).ToString() : tinhDamProjectData_0.GridXNames[i]);
					dbCommand2.ExecuteNonQuery();
				}
			}
			if (tinhDamProjectData_0.GridYs != null)
			{
				for (int j = 0; j < tinhDamProjectData_0.GridYs.Count; j++)
				{
					dbDataParameter39.Value = "Y";
					dbDataParameter40.Value = j;
					dbDataParameter41.Value = tinhDamProjectData_0.GridYs[j];
					dbDataParameter42.Value = ((tinhDamProjectData_0.GridYNames != null && j < tinhDamProjectData_0.GridYNames.Count) ? tinhDamProjectData_0.GridYNames[j] : ((char)(65 + j)).ToString());
					dbCommand2.ExecuteNonQuery();
				}
			}
		}
		if (tinhDamProjectData_0.ColumnPlanItems != null && tinhDamProjectData_0.ColumnPlanItems.Count > 0)
		{
			using IDbCommand dbCommand3 = dbConnection.CreateCommand();
			dbCommand3.Transaction = dbTransaction;
			dbCommand3.CommandText = "INSERT INTO tbl_Beam_PlanColumns (Name, Label, StoryName, CenterX, CenterY, ZMin, ZMax, Width, Depth, Rotation)\r\n                                                VALUES (@name, @label, @story, @cx, @cy, @zmin, @zmax, @w, @d, @rot)";
			IDbDataParameter dbDataParameter43 = kGdj28Euqi6(dbCommand3, "@name");
			IDbDataParameter dbDataParameter44 = kGdj28Euqi6(dbCommand3, "@label");
			IDbDataParameter dbDataParameter45 = kGdj28Euqi6(dbCommand3, "@story");
			IDbDataParameter dbDataParameter46 = kGdj28Euqi6(dbCommand3, "@cx");
			IDbDataParameter dbDataParameter47 = kGdj28Euqi6(dbCommand3, "@cy");
			IDbDataParameter dbDataParameter48 = kGdj28Euqi6(dbCommand3, "@zmin");
			IDbDataParameter dbDataParameter49 = kGdj28Euqi6(dbCommand3, "@zmax");
			IDbDataParameter dbDataParameter50 = kGdj28Euqi6(dbCommand3, "@w");
			IDbDataParameter dbDataParameter51 = kGdj28Euqi6(dbCommand3, "@d");
			IDbDataParameter dbDataParameter52 = kGdj28Euqi6(dbCommand3, "@rot");
			foreach (PlanColumnItem columnPlanItem in tinhDamProjectData_0.ColumnPlanItems)
			{
				dbDataParameter43.Value = ((object)columnPlanItem.Name) ?? ((object)DBNull.Value);
				dbDataParameter44.Value = ((object)columnPlanItem.Label) ?? ((object)DBNull.Value);
				dbDataParameter45.Value = ((object)columnPlanItem.StoryName) ?? ((object)DBNull.Value);
				dbDataParameter46.Value = columnPlanItem.CenterX;
				dbDataParameter47.Value = columnPlanItem.CenterY;
				dbDataParameter48.Value = columnPlanItem.ZMin;
				dbDataParameter49.Value = columnPlanItem.ZMax;
				dbDataParameter50.Value = columnPlanItem.Width;
				dbDataParameter51.Value = columnPlanItem.Depth;
				dbDataParameter52.Value = columnPlanItem.Rotation;
				dbCommand3.ExecuteNonQuery();
			}
		}
		if (tinhDamProjectData_0.PlanSlabs != null && tinhDamProjectData_0.PlanSlabs.Count > 0)
		{
			using IDbCommand dbCommand4 = dbConnection.CreateCommand();
			dbCommand4.Transaction = dbTransaction;
			dbCommand4.CommandText = "INSERT INTO tbl_Beam_PlanSlabs (Name, Label, StoryName, DataJson) VALUES (@name, @label, @story, @djson)";
			IDbDataParameter dbDataParameter53 = kGdj28Euqi6(dbCommand4, "@name");
			IDbDataParameter dbDataParameter54 = kGdj28Euqi6(dbCommand4, "@label");
			IDbDataParameter dbDataParameter55 = kGdj28Euqi6(dbCommand4, "@story");
			IDbDataParameter dbDataParameter56 = kGdj28Euqi6(dbCommand4, "@djson");
			foreach (PlanSlabItem planSlab in tinhDamProjectData_0.PlanSlabs)
			{
				dbDataParameter53.Value = ((object)planSlab.Name) ?? ((object)DBNull.Value);
				dbDataParameter54.Value = ((object)planSlab.Label) ?? ((object)DBNull.Value);
				dbDataParameter55.Value = ((object)planSlab.StoryName) ?? ((object)DBNull.Value);
				dbDataParameter56.Value = JsonConvert.SerializeObject(planSlab);
				dbCommand4.ExecuteNonQuery();
			}
		}
		if (tinhDamProjectData_0.PlanBeams != null && tinhDamProjectData_0.PlanBeams.Count > 0)
		{
			using IDbCommand dbCommand5 = dbConnection.CreateCommand();
			dbCommand5.Transaction = dbTransaction;
			dbCommand5.CommandText = "INSERT INTO tbl_Beam_PlanBeams (EtabsGroupName, StoryName, X1, Y1, X2, Y2, DataJson) VALUES (@grp, @story, @x1, @y1, @x2, @y2, @djson)";
			IDbDataParameter dbDataParameter57 = kGdj28Euqi6(dbCommand5, "@grp");
			IDbDataParameter dbDataParameter58 = kGdj28Euqi6(dbCommand5, "@story");
			IDbDataParameter dbDataParameter59 = kGdj28Euqi6(dbCommand5, "@x1");
			IDbDataParameter dbDataParameter60 = kGdj28Euqi6(dbCommand5, "@y1");
			IDbDataParameter dbDataParameter61 = kGdj28Euqi6(dbCommand5, "@x2");
			IDbDataParameter dbDataParameter62 = kGdj28Euqi6(dbCommand5, "@y2");
			IDbDataParameter dbDataParameter63 = kGdj28Euqi6(dbCommand5, "@djson");
			foreach (PlanBeamItem planBeam in tinhDamProjectData_0.PlanBeams)
			{
				dbDataParameter57.Value = ((object)planBeam.EtabsGroupName) ?? ((object)DBNull.Value);
				dbDataParameter58.Value = ((object)planBeam.StoryName) ?? ((object)DBNull.Value);
				dbDataParameter59.Value = planBeam.X1;
				dbDataParameter60.Value = planBeam.Y1;
				dbDataParameter61.Value = planBeam.X2;
				dbDataParameter62.Value = planBeam.Y2;
				dbDataParameter63.Value = JsonConvert.SerializeObject(planBeam);
				dbCommand5.ExecuteNonQuery();
			}
		}
		if (tinhDamProjectData_0.StoryMappings != null && tinhDamProjectData_0.StoryMappings.Count > 0)
		{
			using IDbCommand dbCommand6 = dbConnection.CreateCommand();
			dbCommand6.Transaction = dbTransaction;
			dbCommand6.CommandText = "INSERT INTO tbl_Beam_StoryMappings (EtabsStory, RevitLevelName) VALUES (@es, @rl)";
			IDbDataParameter dbDataParameter64 = kGdj28Euqi6(dbCommand6, "@es");
			IDbDataParameter dbDataParameter65 = kGdj28Euqi6(dbCommand6, "@rl");
			foreach (StoryMapItem storyMapping in tinhDamProjectData_0.StoryMappings)
			{
				dbDataParameter64.Value = ((object)storyMapping.EtabsStory) ?? ((object)DBNull.Value);
				dbDataParameter65.Value = ((object)storyMapping.RevitLevelName) ?? ((object)DBNull.Value);
				dbCommand6.ExecuteNonQuery();
			}
		}
		dbTransaction.Commit();
	}

	public static TinhDamProjectData hggj2WteI48(string string_0)
	{
		TinhDamProjectData tinhDamProjectData2 = new TinhDamProjectData();
		using IDbConnection dbConnection = Ob9j2fKJ3Bh(string_0, bool_0: false);
		KW0j2y5V8sH(dbConnection);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		using (IDbCommand dbCommand = dbConnection.CreateCommand())
		{
			dbCommand.CommandText = "SELECT Key, Value FROM tbl_Beam_Meta";
			using IDataReader dataReader = dbCommand.ExecuteReader();
			while (dataReader.Read())
			{
				string key = dataReader.GetString(0);
				string value = (dataReader.IsDBNull(1) ? string.Empty : dataReader.GetString(1));
				dictionary[key] = value;
			}
		}
		if (dictionary.TryGetValue("Version", out var value2))
		{
			tinhDamProjectData2.Version = value2;
		}
		if (dictionary.TryGetValue("SavedAt", out var value3) && DateTime.TryParse(value3, out var result))
		{
			tinhDamProjectData2.SavedAt = result;
		}
		if (dictionary.TryGetValue("AnalysisMode", out var value4) && int.TryParse(value4, out var result2))
		{
			tinhDamProjectData2.AnalysisMode = (BeamAnalysisMode)result2;
		}
		if (dictionary.TryGetValue("SelectedConcreteGrade", out var value5))
		{
			tinhDamProjectData2.SelectedConcreteGrade = value5;
		}
		if (dictionary.TryGetValue("SelectedRebarGrade", out var value6))
		{
			tinhDamProjectData2.SelectedRebarGrade = value6;
		}
		if (dictionary.TryGetValue("FilterStory", out var value7))
		{
			tinhDamProjectData2.FilterStory = value7;
		}
		if (dictionary.TryGetValue("FilterGroupName", out var value8))
		{
			tinhDamProjectData2.FilterGroupName = value8;
		}
		tinhDamProjectData2.ShowBeamName = dictionary.TryGetValue("ShowBeamName", out var value9) && value9 == "1";
		tinhDamProjectData2.ShowSection = dictionary.TryGetValue("ShowSection", out var value10) && value10 == "1";
		tinhDamProjectData2.ShowTopRebar = dictionary.TryGetValue("ShowTopRebar", out var value11) && value11 == "1";
		tinhDamProjectData2.ShowBotRebar = dictionary.TryGetValue("ShowBotRebar", out var value12) && value12 == "1";
		tinhDamProjectData2.ShowStirrup = dictionary.TryGetValue("ShowStirrup", out var value13) && value13 == "1";
		tinhDamProjectData2.ShowGroupName = dictionary.TryGetValue("ShowGroupName", out var value14) && value14 == "1";
		tinhDamProjectData2.ShowDetailName = dictionary.TryGetValue("ShowDetailName", out var value15) && value15 == "1";
		tinhDamProjectData2.ShowCrackCheck = dictionary.TryGetValue("ShowCrackCheck", out var value16) && value16 == "1";
		tinhDamProjectData2.ShowStirrupCheck = dictionary.TryGetValue("ShowStirrupCheck", out var value17) && value17 == "1";
		tinhDamProjectData2.ShowRebarArea = dictionary.TryGetValue("ShowRebarArea", out var value18) && value18 == "1";
		if (dictionary.TryGetValue("MinBeamLength", out var value19))
		{
			tinhDamProjectData2.MinBeamLength = value19;
		}
		if (dictionary.TryGetValue("RebarSafetyFactor", out var value20))
		{
			tinhDamProjectData2.RebarSafetyFactor = value20;
		}
		if (dictionary.TryGetValue("TextOffsetTop", out var value21))
		{
			tinhDamProjectData2.TextOffsetTop = value21;
		}
		if (dictionary.TryGetValue("TextOffsetBot", out var value22))
		{
			tinhDamProjectData2.TextOffsetBot = value22;
		}
		if (dictionary.TryGetValue("PlanFontSize", out var value23))
		{
			tinhDamProjectData2.PlanFontSize = value23;
		}
		if (dictionary.TryGetValue("SelectedStory", out var value24))
		{
			tinhDamProjectData2.SelectedStory = value24;
		}
		if (dictionary.TryGetValue("PlanStory", out var value25))
		{
			tinhDamProjectData2.PlanStory = value25;
		}
		if (dictionary.TryGetValue("StoryList", out var value26))
		{
			try
			{
				tinhDamProjectData2.StoryList = JsonConvert.DeserializeObject<List<string>>(value26) ?? new List<string>();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("PlanStoryList", out var value27))
		{
			try
			{
				tinhDamProjectData2.PlanStoryList = JsonConvert.DeserializeObject<List<string>>(value27) ?? new List<string>();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("BeamDesignInput", out var value28))
		{
			try
			{
				tinhDamProjectData2.Input = JsonConvert.DeserializeObject<BeamDesignInput>(value28);
			}
			catch
			{
			}
		}
		tinhDamProjectData2.BatchItems = new List<BeamBatchItem>();
		using (IDbCommand dbCommand2 = dbConnection.CreateCommand())
		{
			dbCommand2.CommandText = "SELECT DataJson, EtabsName, Label, GroupName, StoryName, Location, b, h, SpanLength, X1, Y1, Z1, X2, Y2, Z2, MomentTop, MomentBot, ShearQ, AsRequiredTop, AsRequiredBot, RebarProvidedTop, RebarProvidedBot, StirrupProvided, CrackWidthTop, CrackWidthBot, IsPass FROM tbl_Beam_BatchItems";
			using IDataReader dataReader2 = dbCommand2.ExecuteReader();
			while (dataReader2.Read())
			{
				BeamBatchItem beamBatchItem = null;
				if (!dataReader2.IsDBNull(0))
				{
					string value29 = dataReader2.GetString(0);
					if (!string.IsNullOrEmpty(value29))
					{
						try
						{
							beamBatchItem = JsonConvert.DeserializeObject<BeamBatchItem>(value29);
						}
						catch
						{
						}
					}
				}
				if (beamBatchItem == null)
				{
					beamBatchItem = new BeamBatchItem
					{
						EtabsName = ((!dataReader2.IsDBNull(1)) ? dataReader2.GetString(1) : ""),
						RevitBeamName = ((!dataReader2.IsDBNull(2)) ? dataReader2.GetString(2) : ""),
						GroupName = ((!dataReader2.IsDBNull(3)) ? dataReader2.GetString(3) : ""),
						StoryName = (dataReader2.IsDBNull(4) ? "" : dataReader2.GetString(4)),
						Location = (dataReader2.IsDBNull(5) ? "Mid" : dataReader2.GetString(5)),
						b = ((!dataReader2.IsDBNull(6)) ? dataReader2.GetDouble(6) : 200.0),
						h = (dataReader2.IsDBNull(7) ? 400.0 : dataReader2.GetDouble(7)),
						SpanLength = ((!dataReader2.IsDBNull(8)) ? dataReader2.GetDouble(8) : 4000.0),
						X1 = (dataReader2.IsDBNull(9) ? 0.0 : dataReader2.GetDouble(9)),
						Y1 = (dataReader2.IsDBNull(10) ? 0.0 : dataReader2.GetDouble(10)),
						Z1 = (dataReader2.IsDBNull(11) ? 0.0 : dataReader2.GetDouble(11)),
						X2 = (dataReader2.IsDBNull(12) ? 0.0 : dataReader2.GetDouble(12)),
						Y2 = ((!dataReader2.IsDBNull(13)) ? dataReader2.GetDouble(13) : 0.0),
						Z2 = ((!dataReader2.IsDBNull(14)) ? dataReader2.GetDouble(14) : 0.0),
						MomentTop = (dataReader2.IsDBNull(15) ? 0.0 : dataReader2.GetDouble(15)),
						MomentBot = ((!dataReader2.IsDBNull(16)) ? dataReader2.GetDouble(16) : 0.0),
						ShearQ = (dataReader2.IsDBNull(17) ? 0.0 : dataReader2.GetDouble(17)),
						AsRequiredTop = ((!dataReader2.IsDBNull(18)) ? dataReader2.GetDouble(18) : 0.0),
						AsRequiredBot = ((!dataReader2.IsDBNull(19)) ? dataReader2.GetDouble(19) : 0.0),
						RebarProvidedTop = (dataReader2.IsDBNull(20) ? "" : dataReader2.GetString(20)),
						RebarProvidedBot = (dataReader2.IsDBNull(21) ? "" : dataReader2.GetString(21)),
						StirrupProvided = ((!dataReader2.IsDBNull(22)) ? dataReader2.GetString(22) : ""),
						CrackWidthTop = ((!dataReader2.IsDBNull(23)) ? dataReader2.GetDouble(23) : 0.0),
						CrackWidthBot = (dataReader2.IsDBNull(24) ? 0.0 : dataReader2.GetDouble(24))
					};
					bool isPassCrack = (beamBatchItem.IsPassShear = (beamBatchItem.IsPassBot = (beamBatchItem.IsPassTop = !dataReader2.IsDBNull(25) && dataReader2.GetInt32(25) == 1)));
					beamBatchItem.IsPassCrack = isPassCrack;
				}
				tinhDamProjectData2.BatchItems.Add(beamBatchItem);
			}
		}
		tinhDamProjectData2.GridXs = new List<double>();
		tinhDamProjectData2.GridXNames = new List<string>();
		tinhDamProjectData2.GridYs = new List<double>();
		tinhDamProjectData2.GridYNames = new List<string>();
		using (IDbCommand dbCommand3 = dbConnection.CreateCommand())
		{
			dbCommand3.CommandText = "SELECT Direction, Ordinal, Coord, Name FROM tbl_Beam_Grids ORDER BY Direction, Ordinal";
			using IDataReader dataReader3 = dbCommand3.ExecuteReader();
			while (dataReader3.Read())
			{
				string a = dataReader3.GetString(0);
				double item = dataReader3.GetDouble(2);
				string item2 = ((!dataReader3.IsDBNull(3)) ? dataReader3.GetString(3) : "");
				if (string.Equals(a, "X", StringComparison.OrdinalIgnoreCase))
				{
					tinhDamProjectData2.GridXs.Add(item);
					tinhDamProjectData2.GridXNames.Add(item2);
				}
				else
				{
					tinhDamProjectData2.GridYs.Add(item);
					tinhDamProjectData2.GridYNames.Add(item2);
				}
			}
		}
		tinhDamProjectData2.ColumnPlanItems = new List<PlanColumnItem>();
		using (IDbCommand dbCommand4 = dbConnection.CreateCommand())
		{
			dbCommand4.CommandText = "SELECT Name, Label, StoryName, CenterX, CenterY, ZMin, ZMax, Width, Depth, Rotation FROM tbl_Beam_PlanColumns";
			using IDataReader dataReader4 = dbCommand4.ExecuteReader();
			while (dataReader4.Read())
			{
				tinhDamProjectData2.ColumnPlanItems.Add(new PlanColumnItem
				{
					Name = ((!dataReader4.IsDBNull(0)) ? dataReader4.GetString(0) : ""),
					Label = (dataReader4.IsDBNull(1) ? "" : dataReader4.GetString(1)),
					StoryName = ((!dataReader4.IsDBNull(2)) ? dataReader4.GetString(2) : ""),
					CenterX = dataReader4.GetDouble(3),
					CenterY = dataReader4.GetDouble(4),
					ZMin = dataReader4.GetDouble(5),
					ZMax = dataReader4.GetDouble(6),
					Width = dataReader4.GetDouble(7),
					Depth = dataReader4.GetDouble(8),
					Rotation = dataReader4.GetDouble(9)
				});
			}
		}
		tinhDamProjectData2.PlanSlabs = new List<PlanSlabItem>();
		using (IDbCommand dbCommand5 = dbConnection.CreateCommand())
		{
			dbCommand5.CommandText = "SELECT DataJson FROM tbl_Beam_PlanSlabs";
			using IDataReader dataReader5 = dbCommand5.ExecuteReader();
			while (dataReader5.Read())
			{
				if (dataReader5.IsDBNull(0))
				{
					continue;
				}
				try
				{
					PlanSlabItem planSlabItem = JsonConvert.DeserializeObject<PlanSlabItem>(dataReader5.GetString(0));
					if (planSlabItem != null)
					{
						tinhDamProjectData2.PlanSlabs.Add(planSlabItem);
					}
				}
				catch
				{
				}
			}
		}
		tinhDamProjectData2.PlanBeams = new List<PlanBeamItem>();
		using (IDbCommand dbCommand6 = dbConnection.CreateCommand())
		{
			dbCommand6.CommandText = "SELECT DataJson FROM tbl_Beam_PlanBeams";
			using IDataReader dataReader6 = dbCommand6.ExecuteReader();
			while (dataReader6.Read())
			{
				if (dataReader6.IsDBNull(0))
				{
					continue;
				}
				try
				{
					PlanBeamItem planBeamItem = JsonConvert.DeserializeObject<PlanBeamItem>(dataReader6.GetString(0));
					if (planBeamItem != null)
					{
						tinhDamProjectData2.PlanBeams.Add(planBeamItem);
					}
				}
				catch
				{
				}
			}
		}
		tinhDamProjectData2.StoryMappings = new List<StoryMapItem>();
		using IDbCommand dbCommand7 = dbConnection.CreateCommand();
		dbCommand7.CommandText = "SELECT EtabsStory, RevitLevelName FROM tbl_Beam_StoryMappings";
		using IDataReader dataReader7 = dbCommand7.ExecuteReader();
		while (dataReader7.Read())
		{
			tinhDamProjectData2.StoryMappings.Add(new StoryMapItem
			{
				EtabsStory = ((!dataReader7.IsDBNull(0)) ? dataReader7.GetString(0) : ""),
				RevitLevelName = ((!dataReader7.IsDBNull(1)) ? dataReader7.GetString(1) : "")
			});
		}
		return tinhDamProjectData2;
	}

	private static IDbDataParameter kGdj28Euqi6(IDbCommand idbCommand_0, string string_0)
	{
		IDbDataParameter dbDataParameter = idbCommand_0.CreateParameter();
		dbDataParameter.ParameterName = string_0;
		idbCommand_0.Parameters.Add(dbDataParameter);
		return dbDataParameter;
	}

	static TinhDamProjectSqliteStore()
	{
		rOlj2uS9FxO = Encoding.UTF8.GetBytes("SQLite format 3\0");
	}

	internal static bool TGsrEr68cLrWt2q6QUre()
	{
		return tfvccB68Nk8eW6xDt6Yv == null;
	}
}
