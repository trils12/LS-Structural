using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

internal static class TinhCotProjectSqliteStore
{
	private static readonly byte[] ufym3wnIn3p;

	private static object uNJFvw6D53seZU29WBtR;

	public static IDbConnection gOGm3RmSVvy(string string_0, bool bool_0 = true)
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

	public static bool Ymwm3JB1iQY(string string_0)
	{
		if (!File.Exists(string_0))
		{
			return false;
		}
		try
		{
			using FileStream fileStream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			if (fileStream.Length < 16L)
			{
				return false;
			}
			byte[] array = new byte[16];
			fileStream.Read(array, 0, 16);
			int num = 0;
			while (true)
			{
				if (num >= 16)
				{
					return true;
				}
				if (array[num] != ufym3wnIn3p[num])
				{
					break;
				}
				num++;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static void Eppm3DWDiH1(IDbConnection idbConnection_0)
	{
		using IDbCommand dbCommand = idbConnection_0.CreateCommand();
		dbCommand.CommandText = "\r\n                    CREATE TABLE IF NOT EXISTS tbl_Column_Meta (\r\n                        Key TEXT PRIMARY KEY,\r\n                        Value TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Column_Forces (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Story TEXT,\r\n                        UniqueName TEXT,\r\n                        Label TEXT,\r\n                        GroupName TEXT,\r\n                        Combo TEXT,\r\n                        Station REAL,\r\n                        P REAL,\r\n                        V2 REAL,\r\n                        V3 REAL,\r\n                        M2 REAL,\r\n                        M3 REAL,\r\n                        X REAL,\r\n                        Y REAL,\r\n                        ZBase REAL,\r\n                        Height REAL,\r\n                        Angle REAL\r\n                    );\r\n\r\n                    CREATE INDEX IF NOT EXISTS idx_col_forces_story ON tbl_Column_Forces(Story);\r\n                    CREATE INDEX IF NOT EXISTS idx_col_forces_uname ON tbl_Column_Forces(UniqueName);\r\n                    CREATE INDEX IF NOT EXISTS idx_col_forces_combo ON tbl_Column_Forces(Combo);\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Column_CheckResults (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Story TEXT,\r\n                        UniqueName TEXT,\r\n                        Label TEXT,\r\n                        GroupName TEXT,\r\n                        Combo TEXT,\r\n                        Station REAL,\r\n                        SectionDisplay TEXT,\r\n                        RebarDisplay TEXT,\r\n                        FS REAL,\r\n                        IsPass INTEGER,\r\n                        SteelRatio REAL,\r\n                        IsOverSteelRatio INTEGER,\r\n                        Nx INTEGER,\r\n                        Ny INTEGER,\r\n                        BarDiameter REAL,\r\n                        AsProvided REAL,\r\n                        Nz REAL,\r\n                        Mx_star REAL,\r\n                        My_star REAL,\r\n                        ZBase REAL,\r\n                        HeightDisplay REAL,\r\n                        X REAL,\r\n                        Y REAL,\r\n                        Angle REAL,\r\n                        FoundationHeight REAL,\r\n                        DowelHorizontalBend REAL,\r\n                        TopAnchorLength REAL,\r\n                        SpliceGap REAL,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE INDEX IF NOT EXISTS idx_col_results_story ON tbl_Column_CheckResults(Story);\r\n                    CREATE INDEX IF NOT EXISTS idx_col_results_group ON tbl_Column_CheckResults(GroupName);\r\n                    CREATE INDEX IF NOT EXISTS idx_col_results_uname ON tbl_Column_CheckResults(UniqueName);\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Column_Assignments (\r\n                        UniqueName TEXT PRIMARY KEY,\r\n                        AnalysisSect TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Column_Sections (\r\n                        Name TEXT PRIMARY KEY,\r\n                        Depth_t3 REAL,\r\n                        Width_t2 REAL,\r\n                        RebarConfig TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Column_ManualOverrides (\r\n                        Key TEXT PRIMARY KEY,\r\n                        Nx INTEGER,\r\n                        Ny INTEGER,\r\n                        BarD REAL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Column_Grids (\r\n                        Direction TEXT,\r\n                        Ordinal INTEGER,\r\n                        Coord REAL,\r\n                        Name TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Column_PlanItems (\r\n                        UniqueName TEXT,\r\n                        GroupName TEXT,\r\n                        Label TEXT,\r\n                        OriginalName TEXT,\r\n                        X REAL,\r\n                        Y REAL,\r\n                        Angle REAL,\r\n                        Cx REAL,\r\n                        Cy REAL,\r\n                        SectionDisplay TEXT,\r\n                        RebarDisplay TEXT,\r\n                        SteelRatio REAL,\r\n                        FS REAL,\r\n                        IsPass INTEGER,\r\n                        IsOverSteelRatio INTEGER\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Column_Filters (\r\n                        FilterType TEXT,\r\n                        Name TEXT,\r\n                        IsSelected INTEGER\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Column_StirrupConfigs (\r\n                        StepSupport INTEGER,\r\n                        StepSpan INTEGER,\r\n                        IsSelected INTEGER\r\n                    );\r\n                ";
		dbCommand.ExecuteNonQuery();
	}

	public static void ooom3bwVoFL(string string_0, TinhCotProjectData tinhCotProjectData_0)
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
		using IDbConnection dbConnection = gOGm3RmSVvy(string_0);
		Eppm3DWDiH1(dbConnection);
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		using (IDbCommand dbCommand = dbConnection.CreateCommand())
		{
			dbCommand.Transaction = dbTransaction;
			dbCommand.CommandText = "\r\n                            DELETE FROM tbl_Column_Meta;\r\n                            DELETE FROM tbl_Column_Forces;\r\n                            DELETE FROM tbl_Column_CheckResults;\r\n                            DELETE FROM tbl_Column_Assignments;\r\n                            DELETE FROM tbl_Column_Sections;\r\n                            DELETE FROM tbl_Column_ManualOverrides;\r\n                            DELETE FROM tbl_Column_Grids;\r\n                            DELETE FROM tbl_Column_PlanItems;\r\n                            DELETE FROM tbl_Column_Filters;\r\n                            DELETE FROM tbl_Column_StirrupConfigs;";
			dbCommand.ExecuteNonQuery();
		}
		IDbCommand tulvsOFQvfr = dbConnection.CreateCommand();
		try
		{
			tulvsOFQvfr.Transaction = dbTransaction;
			tulvsOFQvfr.CommandText = "INSERT OR REPLACE INTO tbl_Column_Meta (Key, Value) VALUES (@k, @v)";
			IDbDataParameter C2PvsqOiiqk = tulvsOFQvfr.CreateParameter();
			C2PvsqOiiqk.ParameterName = "@k";
			tulvsOFQvfr.Parameters.Add(C2PvsqOiiqk);
			IDbDataParameter iPUvsgCKaMM = tulvsOFQvfr.CreateParameter();
			iPUvsgCKaMM.ParameterName = "@v";
			tulvsOFQvfr.Parameters.Add(iPUvsgCKaMM);
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			Bwlm3GMFSsY("Version", tinhCotProjectData_0.Version ?? "2.0-SQLITE");
			Bwlm3GMFSsY("SavedAt", tinhCotProjectData_0.SavedAt.ToString("yyyy-MM-dd HH:mm:ss", invariantCulture));
			Bwlm3GMFSsY("Cx", tinhCotProjectData_0.Cx.ToString(invariantCulture));
			Bwlm3GMFSsY("Cy", tinhCotProjectData_0.Cy.ToString(invariantCulture));
			Bwlm3GMFSsY("Cover", tinhCotProjectData_0.Cover.ToString(invariantCulture));
			Bwlm3GMFSsY("BarDiameter", tinhCotProjectData_0.BarDiameter.ToString(invariantCulture));
			Bwlm3GMFSsY("Nx", tinhCotProjectData_0.Nx.ToString(invariantCulture));
			Bwlm3GMFSsY("Ny", tinhCotProjectData_0.Ny.ToString(invariantCulture));
			Bwlm3GMFSsY("ConcreteGrade", tinhCotProjectData_0.ConcreteGrade ?? "");
			Bwlm3GMFSsY("RebarGrade", tinhCotProjectData_0.RebarGrade ?? "");
			Bwlm3GMFSsY("StirrupGrade", tinhCotProjectData_0.StirrupGrade ?? "");
			Bwlm3GMFSsY("GammaB", tinhCotProjectData_0.GammaB.ToString(invariantCulture));
			Bwlm3GMFSsY("UseCustomPhiL", tinhCotProjectData_0.UseCustomPhiL ? "1" : "0");
			Bwlm3GMFSsY("CustomPhiLValue", tinhCotProjectData_0.CustomPhiLValue.ToString(invariantCulture));
			Bwlm3GMFSsY("FsThreshold", tinhCotProjectData_0.FsThreshold.ToString(invariantCulture));
			Bwlm3GMFSsY("ColumnHeight", tinhCotProjectData_0.ColumnHeight.ToString(invariantCulture));
			Bwlm3GMFSsY("PsiX", tinhCotProjectData_0.PsiX.ToString(invariantCulture));
			Bwlm3GMFSsY("PsiY", tinhCotProjectData_0.PsiY.ToString(invariantCulture));
			Bwlm3GMFSsY("MaxSteelRatioLimit", tinhCotProjectData_0.MaxSteelRatioLimit.ToString(invariantCulture));
			Bwlm3GMFSsY("FoundationHeight", tinhCotProjectData_0.FoundationHeight.ToString(invariantCulture));
			Bwlm3GMFSsY("DowelHorizontalBend", tinhCotProjectData_0.DowelHorizontalBend.ToString(invariantCulture));
			Bwlm3GMFSsY("TopAnchorLength", tinhCotProjectData_0.TopAnchorLength.ToString(invariantCulture));
			Bwlm3GMFSsY("SpliceGap", tinhCotProjectData_0.SpliceGap.ToString(invariantCulture));
			Bwlm3GMFSsY("SelectedTextColor", tinhCotProjectData_0.SelectedTextColor ?? "");
			Bwlm3GMFSsY("TextHeightMm", tinhCotProjectData_0.TextHeightMm.ToString(invariantCulture));
			Bwlm3GMFSsY("TextOffsetMm", tinhCotProjectData_0.TextOffsetMm.ToString(invariantCulture));
			Bwlm3GMFSsY("LongTermCombo1", tinhCotProjectData_0.LongTermCombo1 ?? "");
			Bwlm3GMFSsY("LongTermCombo2", tinhCotProjectData_0.LongTermCombo2 ?? "");
			Bwlm3GMFSsY("ShowWorstOnly", tinhCotProjectData_0.ShowWorstOnly ? "1" : "0");
			Bwlm3GMFSsY("ShowFailedFsOnly", (!tinhCotProjectData_0.ShowFailedFsOnly) ? "0" : "1");
			Bwlm3GMFSsY("ShowOverSteelRatioOnly", tinhCotProjectData_0.ShowOverSteelRatioOnly ? "1" : "0");
			Bwlm3GMFSsY("ShowTotalRebar", (!tinhCotProjectData_0.ShowTotalRebar) ? "0" : "1");
			Bwlm3GMFSsY("ShowSteelRatio", tinhCotProjectData_0.ShowSteelRatio ? "1" : "0");
			Bwlm3GMFSsY("ShowSection", tinhCotProjectData_0.ShowSection ? "1" : "0");
			Bwlm3GMFSsY("ShowSafetyFactor", tinhCotProjectData_0.ShowSafetyFactor ? "1" : "0");
			Bwlm3GMFSsY("ShowLabel", (!tinhCotProjectData_0.ShowLabel) ? "0" : "1");
			Bwlm3GMFSsY("ShowUniqueName", tinhCotProjectData_0.ShowUniqueName ? "1" : "0");
			Bwlm3GMFSsY("UseManualPick", tinhCotProjectData_0.UseManualPick ? "1" : "0");
			Bwlm3GMFSsY("RevitPt1X", tinhCotProjectData_0.RevitPt1X.ToString(invariantCulture));
			Bwlm3GMFSsY("RevitPt1Y", tinhCotProjectData_0.RevitPt1Y.ToString(invariantCulture));
			Bwlm3GMFSsY("EtabsPt1X", tinhCotProjectData_0.EtabsPt1X.ToString(invariantCulture));
			Bwlm3GMFSsY("EtabsPt1Y", tinhCotProjectData_0.EtabsPt1Y.ToString(invariantCulture));
			Bwlm3GMFSsY("RotationAngle", tinhCotProjectData_0.RotationAngle.ToString(invariantCulture));
			Bwlm3GMFSsY("ShowPlanLabel", (!tinhCotProjectData_0.ShowPlanLabel) ? "0" : "1");
			Bwlm3GMFSsY("ShowPlanSection", tinhCotProjectData_0.ShowPlanSection ? "1" : "0");
			Bwlm3GMFSsY("ShowPlanRebar", (!tinhCotProjectData_0.ShowPlanRebar) ? "0" : "1");
			Bwlm3GMFSsY("ShowPlanFS", (!tinhCotProjectData_0.ShowPlanFS) ? "0" : "1");
			Bwlm3GMFSsY("ShowPlanSteelRatio", tinhCotProjectData_0.ShowPlanSteelRatio ? "1" : "0");
			Bwlm3GMFSsY("ShowPlanGrid", (!tinhCotProjectData_0.ShowPlanGrid) ? "0" : "1");
			Bwlm3GMFSsY("ShowPlanDim", tinhCotProjectData_0.ShowPlanDim ? "1" : "0");
			Bwlm3GMFSsY("SelectedColorMode", ((int)tinhCotProjectData_0.SelectedColorMode).ToString(invariantCulture));
			Bwlm3GMFSsY("GroupPrefix", tinhCotProjectData_0.GroupPrefix ?? "GC");
			Bwlm3GMFSsY("AssignGroupToMark", tinhCotProjectData_0.AssignGroupToMark ? "1" : "0");
			Bwlm3GMFSsY("SelectedStoryToDraw", tinhCotProjectData_0.SelectedStoryToDraw ?? "");
			Bwlm3GMFSsY("PlanViewStory", tinhCotProjectData_0.PlanViewStory ?? "");
			if (tinhCotProjectData_0.DisplayTheme != null)
			{
				Bwlm3GMFSsY("DisplayThemeJson", JsonConvert.SerializeObject(tinhCotProjectData_0.DisplayTheme));
			}
			if (tinhCotProjectData_0.StoryMapItems != null && tinhCotProjectData_0.StoryMapItems.Count > 0)
			{
				Bwlm3GMFSsY("StoryMapItemsJson", JsonConvert.SerializeObject(tinhCotProjectData_0.StoryMapItems));
			}
			if (tinhCotProjectData_0.Etabs3DModelData != null)
			{
				Bwlm3GMFSsY("Etabs3DModelData", JsonConvert.SerializeObject(tinhCotProjectData_0.Etabs3DModelData));
			}
			void Bwlm3GMFSsY(object object_1, object object_2)
			{
				C2PvsqOiiqk.Value = object_1 ?? string.Empty;
				iPUvsgCKaMM.Value = object_2 ?? string.Empty;
				tulvsOFQvfr.ExecuteNonQuery();
			}
		}
		finally
		{
			if (tulvsOFQvfr != null)
			{
				tulvsOFQvfr.Dispose();
			}
		}
		if (tinhCotProjectData_0.ColumnForces != null && tinhCotProjectData_0.ColumnForces.Count > 0)
		{
			using IDbCommand dbCommand2 = dbConnection.CreateCommand();
			dbCommand2.Transaction = dbTransaction;
			dbCommand2.CommandText = "\r\n                                INSERT INTO tbl_Column_Forces (\r\n                                    Story, UniqueName, Label, GroupName, Combo, Station,\r\n                                    P, V2, V3, M2, M3, X, Y, ZBase, Height, Angle\r\n                                ) VALUES (\r\n                                    @Story, @UniqueName, @Label, @GroupName, @Combo, @Station,\r\n                                    @P, @V2, @V3, @M2, @M3, @X, @Y, @ZBase, @Height, @Angle\r\n                                );";
			IDbDataParameter dbDataParameter = DbKm3Br2MDA(dbCommand2, "@Story");
			IDbDataParameter dbDataParameter2 = DbKm3Br2MDA(dbCommand2, "@UniqueName");
			IDbDataParameter dbDataParameter3 = DbKm3Br2MDA(dbCommand2, "@Label");
			IDbDataParameter dbDataParameter4 = DbKm3Br2MDA(dbCommand2, "@GroupName");
			IDbDataParameter dbDataParameter5 = DbKm3Br2MDA(dbCommand2, "@Combo");
			IDbDataParameter dbDataParameter6 = DbKm3Br2MDA(dbCommand2, "@Station");
			IDbDataParameter dbDataParameter7 = DbKm3Br2MDA(dbCommand2, "@P");
			IDbDataParameter dbDataParameter8 = DbKm3Br2MDA(dbCommand2, "@V2");
			IDbDataParameter dbDataParameter9 = DbKm3Br2MDA(dbCommand2, "@V3");
			IDbDataParameter dbDataParameter10 = DbKm3Br2MDA(dbCommand2, "@M2");
			IDbDataParameter dbDataParameter11 = DbKm3Br2MDA(dbCommand2, "@M3");
			IDbDataParameter dbDataParameter12 = DbKm3Br2MDA(dbCommand2, "@X");
			IDbDataParameter dbDataParameter13 = DbKm3Br2MDA(dbCommand2, "@Y");
			IDbDataParameter dbDataParameter14 = DbKm3Br2MDA(dbCommand2, "@ZBase");
			IDbDataParameter dbDataParameter15 = DbKm3Br2MDA(dbCommand2, "@Height");
			IDbDataParameter dbDataParameter16 = DbKm3Br2MDA(dbCommand2, "@Angle");
			foreach (EtabsColumnForce columnForce in tinhCotProjectData_0.ColumnForces)
			{
				dbDataParameter.Value = ((object)columnForce.Story) ?? ((object)DBNull.Value);
				dbDataParameter2.Value = ((object)columnForce.UniqueName) ?? ((object)DBNull.Value);
				dbDataParameter3.Value = ((object)columnForce.Label) ?? ((object)DBNull.Value);
				dbDataParameter4.Value = ((object)columnForce.Group) ?? ((object)DBNull.Value);
				dbDataParameter5.Value = ((object)columnForce.Combo) ?? ((object)DBNull.Value);
				dbDataParameter6.Value = columnForce.Station;
				dbDataParameter7.Value = columnForce.P;
				dbDataParameter8.Value = columnForce.V2;
				dbDataParameter9.Value = columnForce.V3;
				dbDataParameter10.Value = columnForce.M2;
				dbDataParameter11.Value = columnForce.M3;
				dbDataParameter12.Value = columnForce.X;
				dbDataParameter13.Value = columnForce.Y;
				dbDataParameter14.Value = columnForce.ZBase;
				dbDataParameter15.Value = columnForce.Height;
				dbDataParameter16.Value = columnForce.Angle;
				dbCommand2.ExecuteNonQuery();
			}
		}
		if (tinhCotProjectData_0.FrameAssignments != null && tinhCotProjectData_0.FrameAssignments.Count > 0)
		{
			using IDbCommand dbCommand3 = dbConnection.CreateCommand();
			dbCommand3.Transaction = dbTransaction;
			dbCommand3.CommandText = "INSERT OR REPLACE INTO tbl_Column_Assignments (UniqueName, AnalysisSect) VALUES (@un, @as)";
			IDbDataParameter dbDataParameter17 = DbKm3Br2MDA(dbCommand3, "@un");
			IDbDataParameter dbDataParameter18 = DbKm3Br2MDA(dbCommand3, "@as");
			foreach (FrameSectionAssignment frameAssignment in tinhCotProjectData_0.FrameAssignments)
			{
				dbDataParameter17.Value = ((object)frameAssignment.UniqueName) ?? ((object)DBNull.Value);
				dbDataParameter18.Value = ((object)frameAssignment.AnalysisSect) ?? ((object)DBNull.Value);
				dbCommand3.ExecuteNonQuery();
			}
		}
		if (tinhCotProjectData_0.FrameSections != null && tinhCotProjectData_0.FrameSections.Count > 0)
		{
			using IDbCommand dbCommand4 = dbConnection.CreateCommand();
			dbCommand4.Transaction = dbTransaction;
			dbCommand4.CommandText = "INSERT OR REPLACE INTO tbl_Column_Sections (Name, Depth_t3, Width_t2, RebarConfig) VALUES (@name, @d, @w, @rc)";
			IDbDataParameter dbDataParameter19 = DbKm3Br2MDA(dbCommand4, "@name");
			IDbDataParameter dbDataParameter20 = DbKm3Br2MDA(dbCommand4, "@d");
			IDbDataParameter dbDataParameter21 = DbKm3Br2MDA(dbCommand4, "@w");
			IDbDataParameter dbDataParameter22 = DbKm3Br2MDA(dbCommand4, "@rc");
			foreach (RectFrameSection frameSection in tinhCotProjectData_0.FrameSections)
			{
				dbDataParameter19.Value = ((object)frameSection.Name) ?? ((object)DBNull.Value);
				dbDataParameter20.Value = frameSection.Depth_t3;
				dbDataParameter21.Value = frameSection.Width_t2;
				dbDataParameter22.Value = ((object)frameSection.RebarConfig) ?? ((object)DBNull.Value);
				dbCommand4.ExecuteNonQuery();
			}
		}
		if (tinhCotProjectData_0.CheckResults != null && tinhCotProjectData_0.CheckResults.Count > 0)
		{
			using IDbCommand dbCommand5 = dbConnection.CreateCommand();
			dbCommand5.Transaction = dbTransaction;
			dbCommand5.CommandText = "\r\n                                INSERT INTO tbl_Column_CheckResults (\r\n                                    Story, UniqueName, Label, GroupName, Combo, Station,\r\n                                    SectionDisplay, RebarDisplay, FS, IsPass, SteelRatio, IsOverSteelRatio,\r\n                                    Nx, Ny, BarDiameter, AsProvided, Nz, Mx_star, My_star,\r\n                                    ZBase, HeightDisplay, X, Y, Angle,\r\n                                    FoundationHeight, DowelHorizontalBend, TopAnchorLength, SpliceGap, DataJson\r\n                                ) VALUES (\r\n                                    @Story, @UniqueName, @Label, @GroupName, @Combo, @Station,\r\n                                    @SectionDisplay, @RebarDisplay, @FS, @IsPass, @SteelRatio, @IsOverSteelRatio,\r\n                                    @Nx, @Ny, @BarDiameter, @AsProvided, @Nz, @Mx_star, @My_star,\r\n                                    @ZBase, @HeightDisplay, @X, @Y, @Angle,\r\n                                    @FoundationHeight, @DowelHorizontalBend, @TopAnchorLength, @SpliceGap, @DataJson\r\n                                );";
			IDbDataParameter dbDataParameter23 = DbKm3Br2MDA(dbCommand5, "@Story");
			IDbDataParameter dbDataParameter24 = DbKm3Br2MDA(dbCommand5, "@UniqueName");
			IDbDataParameter dbDataParameter25 = DbKm3Br2MDA(dbCommand5, "@Label");
			IDbDataParameter dbDataParameter26 = DbKm3Br2MDA(dbCommand5, "@GroupName");
			IDbDataParameter dbDataParameter27 = DbKm3Br2MDA(dbCommand5, "@Combo");
			IDbDataParameter dbDataParameter28 = DbKm3Br2MDA(dbCommand5, "@Station");
			IDbDataParameter dbDataParameter29 = DbKm3Br2MDA(dbCommand5, "@SectionDisplay");
			IDbDataParameter dbDataParameter30 = DbKm3Br2MDA(dbCommand5, "@RebarDisplay");
			IDbDataParameter dbDataParameter31 = DbKm3Br2MDA(dbCommand5, "@FS");
			IDbDataParameter dbDataParameter32 = DbKm3Br2MDA(dbCommand5, "@IsPass");
			IDbDataParameter dbDataParameter33 = DbKm3Br2MDA(dbCommand5, "@SteelRatio");
			IDbDataParameter dbDataParameter34 = DbKm3Br2MDA(dbCommand5, "@IsOverSteelRatio");
			IDbDataParameter dbDataParameter35 = DbKm3Br2MDA(dbCommand5, "@Nx");
			IDbDataParameter dbDataParameter36 = DbKm3Br2MDA(dbCommand5, "@Ny");
			IDbDataParameter dbDataParameter37 = DbKm3Br2MDA(dbCommand5, "@BarDiameter");
			IDbDataParameter dbDataParameter38 = DbKm3Br2MDA(dbCommand5, "@AsProvided");
			IDbDataParameter dbDataParameter39 = DbKm3Br2MDA(dbCommand5, "@Nz");
			IDbDataParameter dbDataParameter40 = DbKm3Br2MDA(dbCommand5, "@Mx_star");
			IDbDataParameter dbDataParameter41 = DbKm3Br2MDA(dbCommand5, "@My_star");
			IDbDataParameter dbDataParameter42 = DbKm3Br2MDA(dbCommand5, "@ZBase");
			IDbDataParameter dbDataParameter43 = DbKm3Br2MDA(dbCommand5, "@HeightDisplay");
			IDbDataParameter dbDataParameter44 = DbKm3Br2MDA(dbCommand5, "@X");
			IDbDataParameter dbDataParameter45 = DbKm3Br2MDA(dbCommand5, "@Y");
			IDbDataParameter dbDataParameter46 = DbKm3Br2MDA(dbCommand5, "@Angle");
			IDbDataParameter dbDataParameter47 = DbKm3Br2MDA(dbCommand5, "@FoundationHeight");
			IDbDataParameter dbDataParameter48 = DbKm3Br2MDA(dbCommand5, "@DowelHorizontalBend");
			IDbDataParameter dbDataParameter49 = DbKm3Br2MDA(dbCommand5, "@TopAnchorLength");
			IDbDataParameter dbDataParameter50 = DbKm3Br2MDA(dbCommand5, "@SpliceGap");
			IDbDataParameter dbDataParameter51 = DbKm3Br2MDA(dbCommand5, "@DataJson");
			foreach (ColumnCheckResult checkResult in tinhCotProjectData_0.CheckResults)
			{
				dbDataParameter23.Value = ((object)checkResult.Story) ?? ((object)DBNull.Value);
				dbDataParameter24.Value = ((object)checkResult.UniqueName) ?? ((object)DBNull.Value);
				dbDataParameter25.Value = ((object)checkResult.Label) ?? ((object)DBNull.Value);
				dbDataParameter26.Value = ((object)checkResult.Group) ?? ((object)DBNull.Value);
				dbDataParameter27.Value = ((object)checkResult.Combo) ?? ((object)DBNull.Value);
				dbDataParameter28.Value = checkResult.Station;
				dbDataParameter29.Value = ((object)checkResult.SectionDisplay) ?? ((object)DBNull.Value);
				dbDataParameter30.Value = ((object)checkResult.RebarDisplay) ?? ((object)DBNull.Value);
				dbDataParameter31.Value = checkResult.FS;
				dbDataParameter32.Value = (checkResult.IsPass ? 1 : 0);
				dbDataParameter33.Value = checkResult.SteelRatio;
				dbDataParameter34.Value = (checkResult.IsOverSteelRatio ? 1 : 0);
				dbDataParameter35.Value = checkResult.Nx;
				dbDataParameter36.Value = checkResult.Ny;
				dbDataParameter37.Value = checkResult.BarDiameter;
				dbDataParameter38.Value = checkResult.AsProvided;
				dbDataParameter39.Value = checkResult.Nz;
				dbDataParameter40.Value = checkResult.Mx_star;
				dbDataParameter41.Value = checkResult.My_star;
				dbDataParameter42.Value = checkResult.ZBase;
				dbDataParameter43.Value = checkResult.HeightDisplay;
				dbDataParameter44.Value = checkResult.X;
				dbDataParameter45.Value = checkResult.Y;
				dbDataParameter46.Value = checkResult.Angle;
				dbDataParameter47.Value = checkResult.FoundationHeight;
				dbDataParameter48.Value = checkResult.DowelHorizontalBend;
				dbDataParameter49.Value = checkResult.TopAnchorLength;
				dbDataParameter50.Value = checkResult.SpliceGap;
				dbDataParameter51.Value = JsonConvert.SerializeObject(checkResult);
				dbCommand5.ExecuteNonQuery();
			}
		}
		if (tinhCotProjectData_0.ManualOverrides != null && tinhCotProjectData_0.ManualOverrides.Count > 0)
		{
			using IDbCommand dbCommand6 = dbConnection.CreateCommand();
			dbCommand6.Transaction = dbTransaction;
			dbCommand6.CommandText = "INSERT OR REPLACE INTO tbl_Column_ManualOverrides (Key, Nx, Ny, BarD) VALUES (@k, @nx, @ny, @d)";
			IDbDataParameter dbDataParameter52 = DbKm3Br2MDA(dbCommand6, "@k");
			IDbDataParameter dbDataParameter53 = DbKm3Br2MDA(dbCommand6, "@nx");
			IDbDataParameter dbDataParameter54 = DbKm3Br2MDA(dbCommand6, "@ny");
			IDbDataParameter dbDataParameter55 = DbKm3Br2MDA(dbCommand6, "@d");
			foreach (ColumnRebarLayoutEntry manualOverride in tinhCotProjectData_0.ManualOverrides)
			{
				dbDataParameter52.Value = ((object)manualOverride.Key) ?? ((object)DBNull.Value);
				dbDataParameter53.Value = manualOverride.Nx;
				dbDataParameter54.Value = manualOverride.Ny;
				dbDataParameter55.Value = manualOverride.BarD;
				dbCommand6.ExecuteNonQuery();
			}
		}
		if (tinhCotProjectData_0.GridXs != null || tinhCotProjectData_0.GridYs != null)
		{
			using IDbCommand dbCommand7 = dbConnection.CreateCommand();
			dbCommand7.Transaction = dbTransaction;
			dbCommand7.CommandText = "INSERT INTO tbl_Column_Grids (Direction, Ordinal, Coord, Name) VALUES (@dir, @ord, @coord, @name)";
			IDbDataParameter dbDataParameter56 = DbKm3Br2MDA(dbCommand7, "@dir");
			IDbDataParameter dbDataParameter57 = DbKm3Br2MDA(dbCommand7, "@ord");
			IDbDataParameter dbDataParameter58 = DbKm3Br2MDA(dbCommand7, "@coord");
			IDbDataParameter dbDataParameter59 = DbKm3Br2MDA(dbCommand7, "@name");
			if (tinhCotProjectData_0.GridXs != null)
			{
				for (int i = 0; i < tinhCotProjectData_0.GridXs.Count; i++)
				{
					dbDataParameter56.Value = "X";
					dbDataParameter57.Value = i;
					dbDataParameter58.Value = tinhCotProjectData_0.GridXs[i];
					dbDataParameter59.Value = ((tinhCotProjectData_0.GridXNames != null && i < tinhCotProjectData_0.GridXNames.Count) ? tinhCotProjectData_0.GridXNames[i] : (i + 1).ToString());
					dbCommand7.ExecuteNonQuery();
				}
			}
			if (tinhCotProjectData_0.GridYs != null)
			{
				for (int j = 0; j < tinhCotProjectData_0.GridYs.Count; j++)
				{
					dbDataParameter56.Value = "Y";
					dbDataParameter57.Value = j;
					dbDataParameter58.Value = tinhCotProjectData_0.GridYs[j];
					dbDataParameter59.Value = ((tinhCotProjectData_0.GridYNames != null && j < tinhCotProjectData_0.GridYNames.Count) ? tinhCotProjectData_0.GridYNames[j] : ((char)(65 + j)).ToString());
					dbCommand7.ExecuteNonQuery();
				}
			}
		}
		if (tinhCotProjectData_0.PlanColumnItems != null && tinhCotProjectData_0.PlanColumnItems.Count > 0)
		{
			using IDbCommand dbCommand8 = dbConnection.CreateCommand();
			dbCommand8.Transaction = dbTransaction;
			dbCommand8.CommandText = "INSERT INTO tbl_Column_PlanItems (\r\n                                                    UniqueName, GroupName, Label, OriginalName, X, Y, Angle,\r\n                                                    Cx, Cy, SectionDisplay, RebarDisplay, SteelRatio, FS, IsPass, IsOverSteelRatio\r\n                                                ) VALUES (\r\n                                                    @un, @grp, @lbl, @orig, @x, @y, @ang,\r\n                                                    @cx, @cy, @sect, @rebar, @mu, @fs, @pass, @over\r\n                                                )";
			IDbDataParameter dbDataParameter60 = DbKm3Br2MDA(dbCommand8, "@un");
			IDbDataParameter dbDataParameter61 = DbKm3Br2MDA(dbCommand8, "@grp");
			IDbDataParameter dbDataParameter62 = DbKm3Br2MDA(dbCommand8, "@lbl");
			IDbDataParameter dbDataParameter63 = DbKm3Br2MDA(dbCommand8, "@orig");
			IDbDataParameter dbDataParameter64 = DbKm3Br2MDA(dbCommand8, "@x");
			IDbDataParameter dbDataParameter65 = DbKm3Br2MDA(dbCommand8, "@y");
			IDbDataParameter dbDataParameter66 = DbKm3Br2MDA(dbCommand8, "@ang");
			IDbDataParameter dbDataParameter67 = DbKm3Br2MDA(dbCommand8, "@cx");
			IDbDataParameter dbDataParameter68 = DbKm3Br2MDA(dbCommand8, "@cy");
			IDbDataParameter dbDataParameter69 = DbKm3Br2MDA(dbCommand8, "@sect");
			IDbDataParameter dbDataParameter70 = DbKm3Br2MDA(dbCommand8, "@rebar");
			IDbDataParameter dbDataParameter71 = DbKm3Br2MDA(dbCommand8, "@mu");
			IDbDataParameter dbDataParameter72 = DbKm3Br2MDA(dbCommand8, "@fs");
			IDbDataParameter dbDataParameter73 = DbKm3Br2MDA(dbCommand8, "@pass");
			IDbDataParameter dbDataParameter74 = DbKm3Br2MDA(dbCommand8, "@over");
			foreach (ColumnPlanItem planColumnItem in tinhCotProjectData_0.PlanColumnItems)
			{
				dbDataParameter60.Value = ((object)planColumnItem.UniqueName) ?? ((object)DBNull.Value);
				dbDataParameter61.Value = ((object)planColumnItem.Group) ?? ((object)DBNull.Value);
				dbDataParameter62.Value = ((object)planColumnItem.Label) ?? ((object)DBNull.Value);
				dbDataParameter63.Value = ((object)planColumnItem.OriginalName) ?? ((object)DBNull.Value);
				dbDataParameter64.Value = planColumnItem.X;
				dbDataParameter65.Value = planColumnItem.Y;
				dbDataParameter66.Value = planColumnItem.Angle;
				dbDataParameter67.Value = planColumnItem.Cx;
				dbDataParameter68.Value = planColumnItem.Cy;
				dbDataParameter69.Value = ((object)planColumnItem.SectionDisplay) ?? ((object)DBNull.Value);
				dbDataParameter70.Value = ((object)planColumnItem.RebarDisplay) ?? ((object)DBNull.Value);
				dbDataParameter71.Value = planColumnItem.SteelRatio;
				dbDataParameter72.Value = planColumnItem.FS;
				dbDataParameter73.Value = (planColumnItem.IsPass ? 1 : 0);
				dbDataParameter74.Value = (planColumnItem.IsOverSteelRatio ? 1 : 0);
				dbCommand8.ExecuteNonQuery();
			}
		}
		if (tinhCotProjectData_0.ComboFilters != null || tinhCotProjectData_0.StoryFilters != null || tinhCotProjectData_0.ColumnFilters != null)
		{
			IDbCommand m6YvsaGcPRA = dbConnection.CreateCommand();
			try
			{
				m6YvsaGcPRA.Transaction = dbTransaction;
				m6YvsaGcPRA.CommandText = "INSERT INTO tbl_Column_Filters (FilterType, Name, IsSelected) VALUES (@type, @name, @sel)";
				IDbDataParameter vxHvsKYYxJA = DbKm3Br2MDA(m6YvsaGcPRA, "@type");
				IDbDataParameter G5ovsE81kET = DbKm3Br2MDA(m6YvsaGcPRA, "@name");
				IDbDataParameter vBovs46TQ9M = DbKm3Br2MDA(m6YvsaGcPRA, "@sel");
				sALm3h02odV("Combo", tinhCotProjectData_0.ComboFilters);
				sALm3h02odV("Story", tinhCotProjectData_0.StoryFilters);
				sALm3h02odV("Column", tinhCotProjectData_0.ColumnFilters);
				void sALm3h02odV(object object_1, IEnumerable<FilterOptionItem> ienumerable_0)
				{
					if (ienumerable_0 != null)
					{
						vxHvsKYYxJA.Value = object_1;
						foreach (FilterOptionItem item in ienumerable_0)
						{
							G5ovsE81kET.Value = ((object)item.Name) ?? ((object)DBNull.Value);
							vBovs46TQ9M.Value = (item.IsSelected ? 1 : 0);
							m6YvsaGcPRA.ExecuteNonQuery();
						}
					}
				}
			}
			finally
			{
				if (m6YvsaGcPRA != null)
				{
					m6YvsaGcPRA.Dispose();
				}
			}
		}
		if (tinhCotProjectData_0.StirrupSpacingConfigs != null && tinhCotProjectData_0.StirrupSpacingConfigs.Count > 0)
		{
			using IDbCommand dbCommand9 = dbConnection.CreateCommand();
			dbCommand9.Transaction = dbTransaction;
			dbCommand9.CommandText = "INSERT INTO tbl_Column_StirrupConfigs (StepSupport, StepSpan, IsSelected) VALUES (@ss, @sp, @sel)";
			IDbDataParameter dbDataParameter75 = DbKm3Br2MDA(dbCommand9, "@ss");
			IDbDataParameter dbDataParameter76 = DbKm3Br2MDA(dbCommand9, "@sp");
			IDbDataParameter dbDataParameter77 = DbKm3Br2MDA(dbCommand9, "@sel");
			foreach (StirrupSpacingOption stirrupSpacingConfig in tinhCotProjectData_0.StirrupSpacingConfigs)
			{
				dbDataParameter75.Value = stirrupSpacingConfig.StepSupport;
				dbDataParameter76.Value = stirrupSpacingConfig.StepSpan;
				dbDataParameter77.Value = (stirrupSpacingConfig.IsSelected ? 1 : 0);
				dbCommand9.ExecuteNonQuery();
			}
		}
		dbTransaction.Commit();
	}

	public static TinhCotProjectData mk0m3vclfG3(string string_0)
	{
		TinhCotProjectData tinhCotProjectData = new TinhCotProjectData();
		using IDbConnection dbConnection = gOGm3RmSVvy(string_0, bool_0: false);
		Eppm3DWDiH1(dbConnection);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		using (IDbCommand dbCommand = dbConnection.CreateCommand())
		{
			dbCommand.CommandText = "SELECT Key, Value FROM tbl_Column_Meta";
			using IDataReader dataReader = dbCommand.ExecuteReader();
			while (dataReader.Read())
			{
				string key = dataReader.GetString(0);
				string value = ((!dataReader.IsDBNull(1)) ? dataReader.GetString(1) : string.Empty);
				dictionary[key] = value;
			}
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		if (dictionary.TryGetValue("Version", out var value2))
		{
			tinhCotProjectData.Version = value2;
		}
		if (dictionary.TryGetValue("SavedAt", out var value3) && DateTime.TryParse(value3, invariantCulture, DateTimeStyles.None, out var result))
		{
			tinhCotProjectData.SavedAt = result;
		}
		if (dictionary.TryGetValue("Cx", out var value4) && double.TryParse(value4, NumberStyles.Any, invariantCulture, out var result2))
		{
			tinhCotProjectData.Cx = result2;
		}
		if (dictionary.TryGetValue("Cy", out var value5) && double.TryParse(value5, NumberStyles.Any, invariantCulture, out var result3))
		{
			tinhCotProjectData.Cy = result3;
		}
		if (dictionary.TryGetValue("Cover", out var value6) && double.TryParse(value6, NumberStyles.Any, invariantCulture, out var result4))
		{
			tinhCotProjectData.Cover = result4;
		}
		if (dictionary.TryGetValue("BarDiameter", out var value7) && double.TryParse(value7, NumberStyles.Any, invariantCulture, out var result5))
		{
			tinhCotProjectData.BarDiameter = result5;
		}
		if (dictionary.TryGetValue("Nx", out var value8) && int.TryParse(value8, NumberStyles.Integer, invariantCulture, out var result6))
		{
			tinhCotProjectData.Nx = result6;
		}
		if (dictionary.TryGetValue("Ny", out var value9) && int.TryParse(value9, NumberStyles.Integer, invariantCulture, out var result7))
		{
			tinhCotProjectData.Ny = result7;
		}
		if (dictionary.TryGetValue("ConcreteGrade", out var value10))
		{
			tinhCotProjectData.ConcreteGrade = value10;
		}
		if (dictionary.TryGetValue("RebarGrade", out var value11))
		{
			tinhCotProjectData.RebarGrade = value11;
		}
		if (dictionary.TryGetValue("StirrupGrade", out var value12))
		{
			tinhCotProjectData.StirrupGrade = value12;
		}
		if (dictionary.TryGetValue("GammaB", out var value13) && double.TryParse(value13, NumberStyles.Any, invariantCulture, out var result8))
		{
			tinhCotProjectData.GammaB = result8;
		}
		tinhCotProjectData.UseCustomPhiL = dictionary.TryGetValue("UseCustomPhiL", out var value14) && value14 == "1";
		if (dictionary.TryGetValue("CustomPhiLValue", out var value15) && double.TryParse(value15, NumberStyles.Any, invariantCulture, out var result9))
		{
			tinhCotProjectData.CustomPhiLValue = result9;
		}
		if (dictionary.TryGetValue("FsThreshold", out var value16) && double.TryParse(value16, NumberStyles.Any, invariantCulture, out var result10))
		{
			tinhCotProjectData.FsThreshold = result10;
		}
		if (dictionary.TryGetValue("ColumnHeight", out var value17) && double.TryParse(value17, NumberStyles.Any, invariantCulture, out var result11))
		{
			tinhCotProjectData.ColumnHeight = result11;
		}
		if (dictionary.TryGetValue("PsiX", out var value18) && double.TryParse(value18, NumberStyles.Any, invariantCulture, out var result12))
		{
			tinhCotProjectData.PsiX = result12;
		}
		if (dictionary.TryGetValue("PsiY", out var value19) && double.TryParse(value19, NumberStyles.Any, invariantCulture, out var result13))
		{
			tinhCotProjectData.PsiY = result13;
		}
		if (dictionary.TryGetValue("MaxSteelRatioLimit", out var value20) && double.TryParse(value20, NumberStyles.Any, invariantCulture, out var result14))
		{
			tinhCotProjectData.MaxSteelRatioLimit = result14;
		}
		if (dictionary.TryGetValue("FoundationHeight", out var value21) && double.TryParse(value21, NumberStyles.Any, invariantCulture, out var result15))
		{
			tinhCotProjectData.FoundationHeight = result15;
		}
		if (dictionary.TryGetValue("DowelHorizontalBend", out var value22) && double.TryParse(value22, NumberStyles.Any, invariantCulture, out var result16))
		{
			tinhCotProjectData.DowelHorizontalBend = result16;
		}
		if (dictionary.TryGetValue("TopAnchorLength", out var value23) && double.TryParse(value23, NumberStyles.Any, invariantCulture, out var result17))
		{
			tinhCotProjectData.TopAnchorLength = result17;
		}
		if (dictionary.TryGetValue("SpliceGap", out var value24) && double.TryParse(value24, NumberStyles.Any, invariantCulture, out var result18))
		{
			tinhCotProjectData.SpliceGap = result18;
		}
		if (dictionary.TryGetValue("SelectedTextColor", out var value25))
		{
			tinhCotProjectData.SelectedTextColor = value25;
		}
		if (dictionary.TryGetValue("TextHeightMm", out var value26) && double.TryParse(value26, NumberStyles.Any, invariantCulture, out var result19))
		{
			tinhCotProjectData.TextHeightMm = result19;
		}
		if (dictionary.TryGetValue("TextOffsetMm", out var value27) && double.TryParse(value27, NumberStyles.Any, invariantCulture, out var result20))
		{
			tinhCotProjectData.TextOffsetMm = result20;
		}
		if (dictionary.TryGetValue("LongTermCombo1", out var value28))
		{
			tinhCotProjectData.LongTermCombo1 = value28;
		}
		if (dictionary.TryGetValue("LongTermCombo2", out var value29))
		{
			tinhCotProjectData.LongTermCombo2 = value29;
		}
		tinhCotProjectData.ShowWorstOnly = dictionary.TryGetValue("ShowWorstOnly", out var value30) && value30 == "1";
		tinhCotProjectData.ShowFailedFsOnly = dictionary.TryGetValue("ShowFailedFsOnly", out var value31) && value31 == "1";
		tinhCotProjectData.ShowOverSteelRatioOnly = dictionary.TryGetValue("ShowOverSteelRatioOnly", out var value32) && value32 == "1";
		tinhCotProjectData.ShowTotalRebar = dictionary.TryGetValue("ShowTotalRebar", out var value33) && value33 == "1";
		tinhCotProjectData.ShowSteelRatio = dictionary.TryGetValue("ShowSteelRatio", out var value34) && value34 == "1";
		tinhCotProjectData.ShowSection = dictionary.TryGetValue("ShowSection", out var value35) && value35 == "1";
		tinhCotProjectData.ShowSafetyFactor = dictionary.TryGetValue("ShowSafetyFactor", out var value36) && value36 == "1";
		tinhCotProjectData.ShowLabel = dictionary.TryGetValue("ShowLabel", out var value37) && value37 == "1";
		tinhCotProjectData.ShowUniqueName = dictionary.TryGetValue("ShowUniqueName", out var value38) && value38 == "1";
		tinhCotProjectData.UseManualPick = dictionary.TryGetValue("UseManualPick", out var value39) && value39 == "1";
		if (dictionary.TryGetValue("RevitPt1X", out var value40) && double.TryParse(value40, NumberStyles.Any, invariantCulture, out var result21))
		{
			tinhCotProjectData.RevitPt1X = result21;
		}
		if (dictionary.TryGetValue("RevitPt1Y", out var value41) && double.TryParse(value41, NumberStyles.Any, invariantCulture, out var result22))
		{
			tinhCotProjectData.RevitPt1Y = result22;
		}
		if (dictionary.TryGetValue("EtabsPt1X", out var value42) && double.TryParse(value42, NumberStyles.Any, invariantCulture, out var result23))
		{
			tinhCotProjectData.EtabsPt1X = result23;
		}
		if (dictionary.TryGetValue("EtabsPt1Y", out var value43) && double.TryParse(value43, NumberStyles.Any, invariantCulture, out var result24))
		{
			tinhCotProjectData.EtabsPt1Y = result24;
		}
		if (dictionary.TryGetValue("RotationAngle", out var value44) && double.TryParse(value44, NumberStyles.Any, invariantCulture, out var result25))
		{
			tinhCotProjectData.RotationAngle = result25;
		}
		tinhCotProjectData.ShowPlanLabel = dictionary.TryGetValue("ShowPlanLabel", out var value45) && value45 == "1";
		tinhCotProjectData.ShowPlanSection = dictionary.TryGetValue("ShowPlanSection", out var value46) && value46 == "1";
		tinhCotProjectData.ShowPlanRebar = dictionary.TryGetValue("ShowPlanRebar", out var value47) && value47 == "1";
		tinhCotProjectData.ShowPlanFS = dictionary.TryGetValue("ShowPlanFS", out var value48) && value48 == "1";
		tinhCotProjectData.ShowPlanSteelRatio = dictionary.TryGetValue("ShowPlanSteelRatio", out var value49) && value49 == "1";
		tinhCotProjectData.ShowPlanGrid = dictionary.TryGetValue("ShowPlanGrid", out var value50) && value50 == "1";
		tinhCotProjectData.ShowPlanDim = dictionary.TryGetValue("ShowPlanDim", out var value51) && value51 == "1";
		if (dictionary.TryGetValue("SelectedColorMode", out var value52) && int.TryParse(value52, NumberStyles.Integer, invariantCulture, out var result26))
		{
			tinhCotProjectData.SelectedColorMode = (ColorMode3D)result26;
		}
		if (dictionary.TryGetValue("GroupPrefix", out var value53))
		{
			tinhCotProjectData.GroupPrefix = value53;
		}
		tinhCotProjectData.AssignGroupToMark = dictionary.TryGetValue("AssignGroupToMark", out var value54) && value54 == "1";
		if (dictionary.TryGetValue("SelectedStoryToDraw", out var value55))
		{
			tinhCotProjectData.SelectedStoryToDraw = value55;
		}
		if (dictionary.TryGetValue("PlanViewStory", out var value56))
		{
			tinhCotProjectData.PlanViewStory = value56;
		}
		if (dictionary.TryGetValue("DisplayThemeJson", out var value57) && !string.IsNullOrEmpty(value57))
		{
			try
			{
				tinhCotProjectData.DisplayTheme = JsonConvert.DeserializeObject<ColumnDisplayThemeSettings>(value57);
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("StoryMapItemsJson", out var value58) && !string.IsNullOrEmpty(value58))
		{
			try
			{
				tinhCotProjectData.StoryMapItems = JsonConvert.DeserializeObject<List<StoryMapItem>>(value58) ?? new List<StoryMapItem>();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("Etabs3DModelData", out var value59))
		{
			try
			{
				tinhCotProjectData.Etabs3DModelData = JsonConvert.DeserializeObject<EtabsExportData>(value59);
			}
			catch
			{
			}
		}
		tinhCotProjectData.ColumnForces = new List<EtabsColumnForce>();
		using (IDbCommand dbCommand2 = dbConnection.CreateCommand())
		{
			dbCommand2.CommandText = "SELECT Story, UniqueName, Label, GroupName, Combo, Station, P, V2, V3, M2, M3, X, Y, ZBase, Height, Angle FROM tbl_Column_Forces";
			using IDataReader dataReader2 = dbCommand2.ExecuteReader();
			while (dataReader2.Read())
			{
				tinhCotProjectData.ColumnForces.Add(new EtabsColumnForce
				{
					Story = ((!dataReader2.IsDBNull(0)) ? dataReader2.GetString(0) : ""),
					UniqueName = (dataReader2.IsDBNull(1) ? "" : dataReader2.GetString(1)),
					Label = (dataReader2.IsDBNull(2) ? "" : dataReader2.GetString(2)),
					Group = ((!dataReader2.IsDBNull(3)) ? dataReader2.GetString(3) : ""),
					Combo = ((!dataReader2.IsDBNull(4)) ? dataReader2.GetString(4) : ""),
					Station = ((!dataReader2.IsDBNull(5)) ? dataReader2.GetDouble(5) : 0.0),
					P = (dataReader2.IsDBNull(6) ? 0.0 : dataReader2.GetDouble(6)),
					V2 = (dataReader2.IsDBNull(7) ? 0.0 : dataReader2.GetDouble(7)),
					V3 = ((!dataReader2.IsDBNull(8)) ? dataReader2.GetDouble(8) : 0.0),
					M2 = ((!dataReader2.IsDBNull(9)) ? dataReader2.GetDouble(9) : 0.0),
					M3 = ((!dataReader2.IsDBNull(10)) ? dataReader2.GetDouble(10) : 0.0),
					X = ((!dataReader2.IsDBNull(11)) ? dataReader2.GetDouble(11) : 0.0),
					Y = ((!dataReader2.IsDBNull(12)) ? dataReader2.GetDouble(12) : 0.0),
					ZBase = (dataReader2.IsDBNull(13) ? 0.0 : dataReader2.GetDouble(13)),
					Height = ((!dataReader2.IsDBNull(14)) ? dataReader2.GetDouble(14) : 0.0),
					Angle = ((!dataReader2.IsDBNull(15)) ? dataReader2.GetDouble(15) : 0.0)
				});
			}
		}
		tinhCotProjectData.FrameAssignments = new List<FrameSectionAssignment>();
		using (IDbCommand dbCommand3 = dbConnection.CreateCommand())
		{
			dbCommand3.CommandText = "SELECT UniqueName, AnalysisSect FROM tbl_Column_Assignments";
			using IDataReader dataReader3 = dbCommand3.ExecuteReader();
			while (dataReader3.Read())
			{
				tinhCotProjectData.FrameAssignments.Add(new FrameSectionAssignment
				{
					UniqueName = (dataReader3.IsDBNull(0) ? "" : dataReader3.GetString(0)),
					AnalysisSect = (dataReader3.IsDBNull(1) ? "" : dataReader3.GetString(1))
				});
			}
		}
		tinhCotProjectData.FrameSections = new List<RectFrameSection>();
		using (IDbCommand dbCommand4 = dbConnection.CreateCommand())
		{
			dbCommand4.CommandText = "SELECT Name, Depth_t3, Width_t2, RebarConfig FROM tbl_Column_Sections";
			using IDataReader dataReader4 = dbCommand4.ExecuteReader();
			while (dataReader4.Read())
			{
				tinhCotProjectData.FrameSections.Add(new RectFrameSection
				{
					Name = ((!dataReader4.IsDBNull(0)) ? dataReader4.GetString(0) : ""),
					Depth_t3 = ((!dataReader4.IsDBNull(1)) ? dataReader4.GetDouble(1) : 0.0),
					Width_t2 = (dataReader4.IsDBNull(2) ? 0.0 : dataReader4.GetDouble(2)),
					RebarConfig = ((!dataReader4.IsDBNull(3)) ? dataReader4.GetString(3) : "")
				});
			}
		}
		tinhCotProjectData.CheckResults = new List<ColumnCheckResult>();
		using (IDbCommand dbCommand5 = dbConnection.CreateCommand())
		{
			dbCommand5.CommandText = "SELECT DataJson, Story, UniqueName, Label, GroupName, Combo, Station, SectionDisplay, RebarDisplay, FS, IsPass, SteelRatio, IsOverSteelRatio, Nx, Ny, BarDiameter, AsProvided, Nz, Mx_star, My_star, ZBase, HeightDisplay, X, Y, Angle, FoundationHeight, DowelHorizontalBend, TopAnchorLength, SpliceGap FROM tbl_Column_CheckResults";
			using IDataReader dataReader5 = dbCommand5.ExecuteReader();
			while (dataReader5.Read())
			{
				ColumnCheckResult columnCheckResult = null;
				if (!dataReader5.IsDBNull(0))
				{
					string value60 = dataReader5.GetString(0);
					if (!string.IsNullOrEmpty(value60))
					{
						try
						{
							columnCheckResult = JsonConvert.DeserializeObject<ColumnCheckResult>(value60);
						}
						catch
						{
						}
					}
				}
				if (columnCheckResult == null)
				{
					columnCheckResult = new ColumnCheckResult
					{
						Story = (dataReader5.IsDBNull(1) ? "" : dataReader5.GetString(1)),
						UniqueName = ((!dataReader5.IsDBNull(2)) ? dataReader5.GetString(2) : ""),
						Label = (dataReader5.IsDBNull(3) ? "" : dataReader5.GetString(3)),
						Group = (dataReader5.IsDBNull(4) ? "" : dataReader5.GetString(4)),
						Combo = (dataReader5.IsDBNull(5) ? "" : dataReader5.GetString(5)),
						Station = (dataReader5.IsDBNull(6) ? 0.0 : dataReader5.GetDouble(6)),
						SectionDisplay = (dataReader5.IsDBNull(7) ? "" : dataReader5.GetString(7)),
						RebarDisplay = (dataReader5.IsDBNull(8) ? "" : dataReader5.GetString(8)),
						FS = (dataReader5.IsDBNull(9) ? 0.0 : dataReader5.GetDouble(9)),
						SteelRatio = (dataReader5.IsDBNull(11) ? 0.0 : dataReader5.GetDouble(11)),
						Nx = ((!dataReader5.IsDBNull(13)) ? dataReader5.GetInt32(13) : 0),
						Ny = ((!dataReader5.IsDBNull(14)) ? dataReader5.GetInt32(14) : 0),
						BarDiameter = (dataReader5.IsDBNull(15) ? 0.0 : dataReader5.GetDouble(15)),
						Nz = (dataReader5.IsDBNull(17) ? 0.0 : dataReader5.GetDouble(17)),
						Mx_star = ((!dataReader5.IsDBNull(18)) ? dataReader5.GetDouble(18) : 0.0),
						My_star = ((!dataReader5.IsDBNull(19)) ? dataReader5.GetDouble(19) : 0.0),
						ZBase = (dataReader5.IsDBNull(20) ? 0.0 : dataReader5.GetDouble(20)),
						HeightDisplay = ((!dataReader5.IsDBNull(21)) ? dataReader5.GetDouble(21) : 0.0),
						X = (dataReader5.IsDBNull(22) ? 0.0 : dataReader5.GetDouble(22)),
						Y = (dataReader5.IsDBNull(23) ? 0.0 : dataReader5.GetDouble(23)),
						Angle = ((!dataReader5.IsDBNull(24)) ? dataReader5.GetDouble(24) : 0.0),
						FoundationHeight = (dataReader5.IsDBNull(25) ? 700.0 : dataReader5.GetDouble(25)),
						DowelHorizontalBend = ((!dataReader5.IsDBNull(26)) ? dataReader5.GetDouble(26) : 400.0),
						TopAnchorLength = (dataReader5.IsDBNull(27) ? 300.0 : dataReader5.GetDouble(27)),
						SpliceGap = (dataReader5.IsDBNull(28) ? 100.0 : dataReader5.GetDouble(28))
					};
				}
				tinhCotProjectData.CheckResults.Add(columnCheckResult);
			}
		}
		tinhCotProjectData.ManualOverrides = new List<ColumnRebarLayoutEntry>();
		using (IDbCommand dbCommand6 = dbConnection.CreateCommand())
		{
			dbCommand6.CommandText = "SELECT Key, Nx, Ny, BarD FROM tbl_Column_ManualOverrides";
			using IDataReader dataReader6 = dbCommand6.ExecuteReader();
			while (dataReader6.Read())
			{
				tinhCotProjectData.ManualOverrides.Add(new ColumnRebarLayoutEntry
				{
					Key = (dataReader6.IsDBNull(0) ? "" : dataReader6.GetString(0)),
					Nx = ((!dataReader6.IsDBNull(1)) ? dataReader6.GetInt32(1) : 0),
					Ny = ((!dataReader6.IsDBNull(2)) ? dataReader6.GetInt32(2) : 0),
					BarD = ((!dataReader6.IsDBNull(3)) ? dataReader6.GetDouble(3) : 0.0)
				});
			}
		}
		tinhCotProjectData.GridXs = new List<double>();
		tinhCotProjectData.GridXNames = new List<string>();
		tinhCotProjectData.GridYs = new List<double>();
		tinhCotProjectData.GridYNames = new List<string>();
		using (IDbCommand dbCommand7 = dbConnection.CreateCommand())
		{
			dbCommand7.CommandText = "SELECT Direction, Ordinal, Coord, Name FROM tbl_Column_Grids ORDER BY Direction, Ordinal";
			using IDataReader dataReader7 = dbCommand7.ExecuteReader();
			while (dataReader7.Read())
			{
				string a = dataReader7.GetString(0);
				double item = dataReader7.GetDouble(2);
				string item2 = (dataReader7.IsDBNull(3) ? "" : dataReader7.GetString(3));
				if (!string.Equals(a, "X", StringComparison.OrdinalIgnoreCase))
				{
					tinhCotProjectData.GridYs.Add(item);
					tinhCotProjectData.GridYNames.Add(item2);
				}
				else
				{
					tinhCotProjectData.GridXs.Add(item);
					tinhCotProjectData.GridXNames.Add(item2);
				}
			}
		}
		tinhCotProjectData.PlanColumnItems = new List<ColumnPlanItem>();
		using (IDbCommand dbCommand8 = dbConnection.CreateCommand())
		{
			dbCommand8.CommandText = "SELECT UniqueName, GroupName, Label, OriginalName, X, Y, Angle, Cx, Cy, SectionDisplay, RebarDisplay, SteelRatio, FS, IsPass, IsOverSteelRatio FROM tbl_Column_PlanItems";
			using IDataReader dataReader8 = dbCommand8.ExecuteReader();
			while (dataReader8.Read())
			{
				tinhCotProjectData.PlanColumnItems.Add(new ColumnPlanItem
				{
					UniqueName = ((!dataReader8.IsDBNull(0)) ? dataReader8.GetString(0) : ""),
					Group = ((!dataReader8.IsDBNull(1)) ? dataReader8.GetString(1) : ""),
					Label = (dataReader8.IsDBNull(2) ? "" : dataReader8.GetString(2)),
					OriginalName = ((!dataReader8.IsDBNull(3)) ? dataReader8.GetString(3) : ""),
					X = (dataReader8.IsDBNull(4) ? 0.0 : dataReader8.GetDouble(4)),
					Y = (dataReader8.IsDBNull(5) ? 0.0 : dataReader8.GetDouble(5)),
					Angle = ((!dataReader8.IsDBNull(6)) ? dataReader8.GetDouble(6) : 0.0),
					Cx = (dataReader8.IsDBNull(7) ? 300.0 : dataReader8.GetDouble(7)),
					Cy = ((!dataReader8.IsDBNull(8)) ? dataReader8.GetDouble(8) : 300.0),
					SectionDisplay = (dataReader8.IsDBNull(9) ? "" : dataReader8.GetString(9)),
					RebarDisplay = ((!dataReader8.IsDBNull(10)) ? dataReader8.GetString(10) : ""),
					SteelRatio = ((!dataReader8.IsDBNull(11)) ? dataReader8.GetDouble(11) : 0.0),
					FS = ((!dataReader8.IsDBNull(12)) ? dataReader8.GetDouble(12) : 0.0),
					IsPass = (!dataReader8.IsDBNull(13) && dataReader8.GetInt32(13) == 1),
					IsOverSteelRatio = (!dataReader8.IsDBNull(14) && dataReader8.GetInt32(14) == 1)
				});
			}
		}
		tinhCotProjectData.ComboFilters = new List<FilterOptionItem>();
		tinhCotProjectData.StoryFilters = new List<FilterOptionItem>();
		tinhCotProjectData.ColumnFilters = new List<FilterOptionItem>();
		using (IDbCommand dbCommand9 = dbConnection.CreateCommand())
		{
			dbCommand9.CommandText = "SELECT FilterType, Name, IsSelected FROM tbl_Column_Filters";
			using IDataReader dataReader9 = dbCommand9.ExecuteReader();
			while (dataReader9.Read())
			{
				string a2 = dataReader9.GetString(0);
				FilterOptionItem item3 = new FilterOptionItem
				{
					Name = (dataReader9.IsDBNull(1) ? "" : dataReader9.GetString(1)),
					IsSelected = (!dataReader9.IsDBNull(2) && dataReader9.GetInt32(2) == 1)
				};
				if (string.Equals(a2, "Combo", StringComparison.OrdinalIgnoreCase))
				{
					tinhCotProjectData.ComboFilters.Add(item3);
				}
				else if (!string.Equals(a2, "Story", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(a2, "Column", StringComparison.OrdinalIgnoreCase))
					{
						tinhCotProjectData.ColumnFilters.Add(item3);
					}
				}
				else
				{
					tinhCotProjectData.StoryFilters.Add(item3);
				}
			}
		}
		tinhCotProjectData.StirrupSpacingConfigs = new List<StirrupSpacingOption>();
		using IDbCommand dbCommand10 = dbConnection.CreateCommand();
		dbCommand10.CommandText = "SELECT StepSupport, StepSpan, IsSelected FROM tbl_Column_StirrupConfigs";
		using IDataReader dataReader10 = dbCommand10.ExecuteReader();
		while (dataReader10.Read())
		{
			tinhCotProjectData.StirrupSpacingConfigs.Add(new StirrupSpacingOption
			{
				StepSupport = ((!dataReader10.IsDBNull(0)) ? dataReader10.GetInt32(0) : 100),
				StepSpan = ((!dataReader10.IsDBNull(1)) ? dataReader10.GetInt32(1) : 200),
				IsSelected = (!dataReader10.IsDBNull(2) && dataReader10.GetInt32(2) == 1)
			});
		}
		return tinhCotProjectData;
	}

	private static IDbDataParameter DbKm3Br2MDA(IDbCommand idbCommand_0, string string_0)
	{
		IDbDataParameter dbDataParameter = idbCommand_0.CreateParameter();
		dbDataParameter.ParameterName = string_0;
		idbCommand_0.Parameters.Add(dbDataParameter);
		return dbDataParameter;
	}

	static TinhCotProjectSqliteStore()
	{
		ufym3wnIn3p = Encoding.UTF8.GetBytes("SQLite format 3\0");
	}

	internal static bool O8jTAQ6Du9MkAjgA6tLX()
	{
		return uNJFvw6D53seZU29WBtR == null;
	}
}
