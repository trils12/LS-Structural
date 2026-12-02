using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class DesignSettingsDatabase
{
	private static readonly byte[] e419Y9TMdqj;

	private static object vR0dIG6UoJ1kwOWZA1pS;

	public static IDbConnection RUq9YL1SO2L(string string_0, bool bool_0 = true)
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

	public static bool OYS9YChnLCK(string string_0)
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
				if (array[num] != e419Y9TMdqj[num])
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

	public static void ALV9YidLmO7(IDbConnection idbConnection_0)
	{
		using IDbCommand dbCommand = idbConnection_0.CreateCommand();
		dbCommand.CommandText = "\r\n                    CREATE TABLE IF NOT EXISTS tbl_Pile_Meta (\r\n                        Key TEXT PRIMARY KEY,\r\n                        Value TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Pile_SoilLayers (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        OrderIndex INTEGER,\r\n                        Name TEXT,\r\n                        Depth REAL,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Pile_SptPoints (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Depth REAL,\r\n                        N_SPT REAL,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Pile_Reactions (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Type TEXT,\r\n                        ColumnId TEXT,\r\n                        Story TEXT,\r\n                        Combo TEXT,\r\n                        P REAL,\r\n                        Vx REAL,\r\n                        Vy REAL,\r\n                        Mx REAL,\r\n                        My REAL,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE INDEX IF NOT EXISTS idx_pile_reactions_type_col_combo ON tbl_Pile_Reactions(Type, ColumnId, Combo);\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Pile_Foundations (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        FootingId TEXT,\r\n                        Story TEXT,\r\n                        ColumnId TEXT,\r\n                        PileCount INTEGER,\r\n                        IsPass INTEGER,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Pile_SegmentResults (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        OrderIndex INTEGER,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Pile_Grids (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Direction TEXT,\r\n                        Name TEXT,\r\n                        Value REAL,\r\n                        DataJson TEXT\r\n                    );\r\n                ";
		dbCommand.ExecuteNonQuery();
	}

	public static void Oaa9YeJUjul(string string_0, PileSessionData pileSessionData_0)
	{
		if (pileSessionData_0 == null)
		{
			return;
		}
		using IDbConnection dbConnection = RUq9YL1SO2L(string_0);
		ALV9YidLmO7(dbConnection);
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		using (IDbCommand dbCommand = dbConnection.CreateCommand())
		{
			dbCommand.Transaction = dbTransaction;
			dbCommand.CommandText = "\r\n                            DELETE FROM tbl_Pile_Meta;\r\n                            DELETE FROM tbl_Pile_SoilLayers;\r\n                            DELETE FROM tbl_Pile_SptPoints;\r\n                            DELETE FROM tbl_Pile_Reactions;\r\n                            DELETE FROM tbl_Pile_Foundations;\r\n                            DELETE FROM tbl_Pile_SegmentResults;\r\n                            DELETE FROM tbl_Pile_Grids;\r\n                        ";
			dbCommand.ExecuteNonQuery();
		}
		IDbCommand qJmDFrEgdy9 = dbConnection.CreateCommand();
		try
		{
			qJmDFrEgdy9.Transaction = dbTransaction;
			qJmDFrEgdy9.CommandText = "INSERT INTO tbl_Pile_Meta (Key, Value) VALUES (@Key, @Value);";
			IDbDataParameter jUKDFX69ngn = qJmDFrEgdy9.CreateParameter();
			jUKDFX69ngn.ParameterName = "@Key";
			qJmDFrEgdy9.Parameters.Add(jUKDFX69ngn);
			IDbDataParameter uueDF0cGPIm = qJmDFrEgdy9.CreateParameter();
			uueDF0cGPIm.ParameterName = "@Value";
			qJmDFrEgdy9.Parameters.Add(uueDF0cGPIm);
			rar9YMHj6FH("Pile", JsonConvert.SerializeObject(pileSessionData_0.Pile));
			rar9YMHj6FH("DesignParams", JsonConvert.SerializeObject(pileSessionData_0.DesignParams));
			rar9YMHj6FH("BearingCapacity", JsonConvert.SerializeObject(pileSessionData_0.BearingCapacity));
			rar9YMHj6FH("ComboFilters", JsonConvert.SerializeObject(pileSessionData_0.ComboFilters));
			rar9YMHj6FH("StoryFilters", JsonConvert.SerializeObject(pileSessionData_0.StoryFilters));
			rar9YMHj6FH("AllowedRebarDiameters", JsonConvert.SerializeObject(pileSessionData_0.AllowedRebarDiameters));
			rar9YMHj6FH("BeamUlsComboFilters", JsonConvert.SerializeObject(pileSessionData_0.BeamUlsComboFilters));
			rar9YMHj6FH("BeamSlsComboFilters", JsonConvert.SerializeObject(pileSessionData_0.BeamSlsComboFilters));
			rar9YMHj6FH("BeamSlsLongComboFilters", JsonConvert.SerializeObject(pileSessionData_0.BeamSlsLongComboFilters));
			rar9YMHj6FH("BoreholeId", pileSessionData_0.BoreholeId);
			rar9YMHj6FH("CustomRk", pileSessionData_0.CustomRk.ToString());
			rar9YMHj6FH("SelectedPileSection", pileSessionData_0.SelectedPileSection);
			rar9YMHj6FH("SelectedSpringProperty", pileSessionData_0.SelectedSpringProperty);
			rar9YMHj6FH("SelectedSlabSection", pileSessionData_0.SelectedSlabSection);
			rar9YMHj6FH("SelectedConcreteMat", pileSessionData_0.SelectedConcreteMat);
			rar9YMHj6FH("SelectedBeamMat", pileSessionData_0.SelectedBeamMat);
			rar9YMHj6FH("SelectedModelStory", pileSessionData_0.SelectedModelStory);
			rar9YMHj6FH("SelectedCheckStory", pileSessionData_0.SelectedCheckStory);
			rar9YMHj6FH("IsEtabsConnected", pileSessionData_0.IsEtabsConnected.ToString());
			rar9YMHj6FH("SaveTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			void rar9YMHj6FH(object object_1, object object_2)
			{
				jUKDFX69ngn.Value = object_1 ?? string.Empty;
				uueDF0cGPIm.Value = object_2 ?? string.Empty;
				qJmDFrEgdy9.ExecuteNonQuery();
			}
		}
		finally
		{
			if (qJmDFrEgdy9 != null)
			{
				qJmDFrEgdy9.Dispose();
			}
		}
		if (pileSessionData_0.SoilLayers != null && pileSessionData_0.SoilLayers.Count > 0)
		{
			using IDbCommand dbCommand2 = dbConnection.CreateCommand();
			dbCommand2.Transaction = dbTransaction;
			dbCommand2.CommandText = "INSERT INTO tbl_Pile_SoilLayers (OrderIndex, Name, Depth, DataJson) VALUES (@OrderIndex, @Name, @Depth, @DataJson);";
			IDbDataParameter dbDataParameter = dbCommand2.CreateParameter();
			dbDataParameter.ParameterName = "@OrderIndex";
			dbCommand2.Parameters.Add(dbDataParameter);
			IDbDataParameter dbDataParameter2 = dbCommand2.CreateParameter();
			dbDataParameter2.ParameterName = "@Name";
			dbCommand2.Parameters.Add(dbDataParameter2);
			IDbDataParameter dbDataParameter3 = dbCommand2.CreateParameter();
			dbDataParameter3.ParameterName = "@Depth";
			dbCommand2.Parameters.Add(dbDataParameter3);
			IDbDataParameter dbDataParameter4 = dbCommand2.CreateParameter();
			dbDataParameter4.ParameterName = "@DataJson";
			dbCommand2.Parameters.Add(dbDataParameter4);
			for (int i = 0; i < pileSessionData_0.SoilLayers.Count; i++)
			{
				SoilLayer soilLayer = pileSessionData_0.SoilLayers[i];
				if (soilLayer != null)
				{
					dbDataParameter.Value = i;
					dbDataParameter2.Value = soilLayer.Name ?? string.Empty;
					dbDataParameter3.Value = soilLayer.AverageDepth;
					dbDataParameter4.Value = JsonConvert.SerializeObject(soilLayer);
					dbCommand2.ExecuteNonQuery();
				}
			}
		}
		if (pileSessionData_0.SptDataPoints != null && pileSessionData_0.SptDataPoints.Count > 0)
		{
			using IDbCommand dbCommand3 = dbConnection.CreateCommand();
			dbCommand3.Transaction = dbTransaction;
			dbCommand3.CommandText = "INSERT INTO tbl_Pile_SptPoints (Depth, N_SPT, DataJson) VALUES (@Depth, @N_SPT, @DataJson);";
			IDbDataParameter dbDataParameter5 = dbCommand3.CreateParameter();
			dbDataParameter5.ParameterName = "@Depth";
			dbCommand3.Parameters.Add(dbDataParameter5);
			IDbDataParameter dbDataParameter6 = dbCommand3.CreateParameter();
			dbDataParameter6.ParameterName = "@N_SPT";
			dbCommand3.Parameters.Add(dbDataParameter6);
			IDbDataParameter dbDataParameter7 = dbCommand3.CreateParameter();
			dbDataParameter7.ParameterName = "@DataJson";
			dbCommand3.Parameters.Add(dbDataParameter7);
			foreach (SptDataPoint sptDataPoint in pileSessionData_0.SptDataPoints)
			{
				if (sptDataPoint != null)
				{
					dbDataParameter5.Value = sptDataPoint.Depth;
					dbDataParameter6.Value = sptDataPoint.SptValue;
					dbDataParameter7.Value = JsonConvert.SerializeObject(sptDataPoint);
					dbCommand3.ExecuteNonQuery();
				}
			}
		}
		using (IDbCommand dbCommand4 = dbConnection.CreateCommand())
		{
			dbCommand4.Transaction = dbTransaction;
			dbCommand4.CommandText = "\r\n                            INSERT INTO tbl_Pile_Reactions \r\n                            (Type, ColumnId, Story, Combo, P, Vx, Vy, Mx, My, DataJson)\r\n                            VALUES \r\n                            (@Type, @ColumnId, @Story, @Combo, @P, @Vx, @Vy, @Mx, @My, @DataJson);\r\n                        ";
			IDbDataParameter dbDataParameter8 = dbCommand4.CreateParameter();
			dbDataParameter8.ParameterName = "@Type";
			dbCommand4.Parameters.Add(dbDataParameter8);
			IDbDataParameter dbDataParameter9 = dbCommand4.CreateParameter();
			dbDataParameter9.ParameterName = "@ColumnId";
			dbCommand4.Parameters.Add(dbDataParameter9);
			IDbDataParameter dbDataParameter10 = dbCommand4.CreateParameter();
			dbDataParameter10.ParameterName = "@Story";
			dbCommand4.Parameters.Add(dbDataParameter10);
			IDbDataParameter dbDataParameter11 = dbCommand4.CreateParameter();
			dbDataParameter11.ParameterName = "@Combo";
			dbCommand4.Parameters.Add(dbDataParameter11);
			IDbDataParameter dbDataParameter12 = dbCommand4.CreateParameter();
			dbDataParameter12.ParameterName = "@P";
			dbCommand4.Parameters.Add(dbDataParameter12);
			IDbDataParameter dbDataParameter13 = dbCommand4.CreateParameter();
			dbDataParameter13.ParameterName = "@Vx";
			dbCommand4.Parameters.Add(dbDataParameter13);
			IDbDataParameter dbDataParameter14 = dbCommand4.CreateParameter();
			dbDataParameter14.ParameterName = "@Vy";
			dbCommand4.Parameters.Add(dbDataParameter14);
			IDbDataParameter dbDataParameter15 = dbCommand4.CreateParameter();
			dbDataParameter15.ParameterName = "@Mx";
			dbCommand4.Parameters.Add(dbDataParameter15);
			IDbDataParameter dbDataParameter16 = dbCommand4.CreateParameter();
			dbDataParameter16.ParameterName = "@My";
			dbCommand4.Parameters.Add(dbDataParameter16);
			IDbDataParameter dbDataParameter17 = dbCommand4.CreateParameter();
			dbDataParameter17.ParameterName = "@DataJson";
			dbCommand4.Parameters.Add(dbDataParameter17);
			if (pileSessionData_0.EtabsReactions != null)
			{
				dbDataParameter8.Value = "All";
				foreach (EtabsColumnReaction etabsReaction in pileSessionData_0.EtabsReactions)
				{
					if (etabsReaction != null)
					{
						dbDataParameter9.Value = etabsReaction.Label ?? string.Empty;
						dbDataParameter10.Value = etabsReaction.Story ?? string.Empty;
						dbDataParameter11.Value = etabsReaction.Combo ?? string.Empty;
						dbDataParameter12.Value = etabsReaction.P;
						dbDataParameter13.Value = etabsReaction.V2;
						dbDataParameter14.Value = etabsReaction.V3;
						dbDataParameter15.Value = etabsReaction.M2;
						dbDataParameter16.Value = etabsReaction.M3;
						dbDataParameter17.Value = JsonConvert.SerializeObject(etabsReaction);
						dbCommand4.ExecuteNonQuery();
					}
				}
			}
			if (pileSessionData_0.FilteredReactions != null)
			{
				dbDataParameter8.Value = "Filtered";
				foreach (EtabsColumnReaction filteredReaction in pileSessionData_0.FilteredReactions)
				{
					if (filteredReaction != null)
					{
						dbDataParameter9.Value = filteredReaction.Label ?? string.Empty;
						dbDataParameter10.Value = filteredReaction.Story ?? string.Empty;
						dbDataParameter11.Value = filteredReaction.Combo ?? string.Empty;
						dbDataParameter12.Value = filteredReaction.P;
						dbDataParameter13.Value = filteredReaction.V2;
						dbDataParameter14.Value = filteredReaction.V3;
						dbDataParameter15.Value = filteredReaction.M2;
						dbDataParameter16.Value = filteredReaction.M3;
						dbDataParameter17.Value = JsonConvert.SerializeObject(filteredReaction);
						dbCommand4.ExecuteNonQuery();
					}
				}
			}
		}
		if (pileSessionData_0.ModelFoundations != null && pileSessionData_0.ModelFoundations.Count > 0)
		{
			using IDbCommand dbCommand5 = dbConnection.CreateCommand();
			dbCommand5.Transaction = dbTransaction;
			dbCommand5.CommandText = "\r\n                                INSERT INTO tbl_Pile_Foundations \r\n                                (FootingId, Story, ColumnId, PileCount, IsPass, DataJson)\r\n                                VALUES \r\n                                (@FootingId, @Story, @ColumnId, @PileCount, @IsPass, @DataJson);\r\n                            ";
			IDbDataParameter dbDataParameter18 = dbCommand5.CreateParameter();
			dbDataParameter18.ParameterName = "@FootingId";
			dbCommand5.Parameters.Add(dbDataParameter18);
			IDbDataParameter dbDataParameter19 = dbCommand5.CreateParameter();
			dbDataParameter19.ParameterName = "@Story";
			dbCommand5.Parameters.Add(dbDataParameter19);
			IDbDataParameter dbDataParameter20 = dbCommand5.CreateParameter();
			dbDataParameter20.ParameterName = "@ColumnId";
			dbCommand5.Parameters.Add(dbDataParameter20);
			IDbDataParameter dbDataParameter21 = dbCommand5.CreateParameter();
			dbDataParameter21.ParameterName = "@PileCount";
			dbCommand5.Parameters.Add(dbDataParameter21);
			IDbDataParameter dbDataParameter22 = dbCommand5.CreateParameter();
			dbDataParameter22.ParameterName = "@IsPass";
			dbCommand5.Parameters.Add(dbDataParameter22);
			IDbDataParameter dbDataParameter23 = dbCommand5.CreateParameter();
			dbDataParameter23.ParameterName = "@DataJson";
			dbCommand5.Parameters.Add(dbDataParameter23);
			foreach (FoundationCheckResult modelFoundation in pileSessionData_0.ModelFoundations)
			{
				if (modelFoundation != null)
				{
					dbDataParameter18.Value = modelFoundation.Label ?? string.Empty;
					dbDataParameter19.Value = string.Empty;
					dbDataParameter20.Value = modelFoundation.EtabsLabel ?? string.Empty;
					dbDataParameter21.Value = modelFoundation.PileCount;
					dbDataParameter22.Value = (modelFoundation.IsPass ? 1 : 0);
					dbDataParameter23.Value = JsonConvert.SerializeObject(modelFoundation);
					dbCommand5.ExecuteNonQuery();
				}
			}
		}
		if (pileSessionData_0.SegmentResults != null && pileSessionData_0.SegmentResults.Count > 0)
		{
			using IDbCommand dbCommand6 = dbConnection.CreateCommand();
			dbCommand6.Transaction = dbTransaction;
			dbCommand6.CommandText = "INSERT INTO tbl_Pile_SegmentResults (OrderIndex, DataJson) VALUES (@OrderIndex, @DataJson);";
			IDbDataParameter dbDataParameter24 = dbCommand6.CreateParameter();
			dbDataParameter24.ParameterName = "@OrderIndex";
			dbCommand6.Parameters.Add(dbDataParameter24);
			IDbDataParameter dbDataParameter25 = dbCommand6.CreateParameter();
			dbDataParameter25.ParameterName = "@DataJson";
			dbCommand6.Parameters.Add(dbDataParameter25);
			for (int j = 0; j < pileSessionData_0.SegmentResults.Count; j++)
			{
				PileSegmentResult pileSegmentResult = pileSessionData_0.SegmentResults[j];
				if (pileSegmentResult != null)
				{
					dbDataParameter24.Value = j;
					dbDataParameter25.Value = JsonConvert.SerializeObject(pileSegmentResult);
					dbCommand6.ExecuteNonQuery();
				}
			}
		}
		using (IDbCommand dbCommand7 = dbConnection.CreateCommand())
		{
			dbCommand7.Transaction = dbTransaction;
			dbCommand7.CommandText = "INSERT INTO tbl_Pile_Grids (Direction, Name, Value, DataJson) VALUES (@Direction, @Name, @Value, @DataJson);";
			IDbDataParameter dbDataParameter26 = dbCommand7.CreateParameter();
			dbDataParameter26.ParameterName = "@Direction";
			dbCommand7.Parameters.Add(dbDataParameter26);
			IDbDataParameter dbDataParameter27 = dbCommand7.CreateParameter();
			dbDataParameter27.ParameterName = "@Name";
			dbCommand7.Parameters.Add(dbDataParameter27);
			IDbDataParameter dbDataParameter28 = dbCommand7.CreateParameter();
			dbDataParameter28.ParameterName = "@Value";
			dbCommand7.Parameters.Add(dbDataParameter28);
			IDbDataParameter dbDataParameter29 = dbCommand7.CreateParameter();
			dbDataParameter29.ParameterName = "@DataJson";
			dbCommand7.Parameters.Add(dbDataParameter29);
			if (pileSessionData_0.GridLinesX != null)
			{
				dbDataParameter26.Value = "X";
				foreach (AutoCadGridLineDto item in pileSessionData_0.GridLinesX)
				{
					if (item != null)
					{
						dbDataParameter27.Value = item.Name ?? string.Empty;
						dbDataParameter28.Value = item.Value;
						dbDataParameter29.Value = JsonConvert.SerializeObject(item);
						dbCommand7.ExecuteNonQuery();
					}
				}
			}
			if (pileSessionData_0.GridLinesY != null)
			{
				dbDataParameter26.Value = "Y";
				foreach (AutoCadGridLineDto item2 in pileSessionData_0.GridLinesY)
				{
					if (item2 != null)
					{
						dbDataParameter27.Value = item2.Name ?? string.Empty;
						dbDataParameter28.Value = item2.Value;
						dbDataParameter29.Value = JsonConvert.SerializeObject(item2);
						dbCommand7.ExecuteNonQuery();
					}
				}
			}
		}
		dbTransaction.Commit();
	}

	public static PileSessionData d109Yld8Cy5(string string_0)
	{
		if (File.Exists(string_0))
		{
			PileSessionData iSAuGO9FfmR9ujnAgRp2 = new PileSessionData();
			using IDbConnection dbConnection = RUq9YL1SO2L(string_0, bool_0: false);
			ALV9YidLmO7(dbConnection);
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			using (IDbCommand dbCommand = dbConnection.CreateCommand())
			{
				dbCommand.CommandText = "SELECT Key, Value FROM tbl_Pile_Meta;";
				using IDataReader dataReader = dbCommand.ExecuteReader();
				while (dataReader.Read())
				{
					string text = (dataReader.IsDBNull(0) ? string.Empty : dataReader.GetString(0));
					string value = (dataReader.IsDBNull(1) ? string.Empty : dataReader.GetString(1));
					if (!string.IsNullOrEmpty(text))
					{
						dictionary[text] = value;
					}
				}
			}
			if (dictionary.TryGetValue("Pile", out var value2) && !string.IsNullOrEmpty(value2))
			{
				iSAuGO9FfmR9ujnAgRp2.Pile = JsonConvert.DeserializeObject<PileInfo>(value2) ?? new PileInfo();
			}
			if (dictionary.TryGetValue("DesignParams", out var value3) && !string.IsNullOrEmpty(value3))
			{
				iSAuGO9FfmR9ujnAgRp2.DesignParams = JsonConvert.DeserializeObject<DesignParameters>(value3) ?? new DesignParameters();
			}
			if (dictionary.TryGetValue("BearingCapacity", out var value4) && !string.IsNullOrEmpty(value4))
			{
				iSAuGO9FfmR9ujnAgRp2.BearingCapacity = JsonConvert.DeserializeObject<PileBearingCapacity>(value4) ?? new PileBearingCapacity();
			}
			if (dictionary.TryGetValue("ComboFilters", out var value5) && !string.IsNullOrEmpty(value5))
			{
				iSAuGO9FfmR9ujnAgRp2.ComboFilters = JsonConvert.DeserializeObject<List<WindComboFilterItem>>(value5) ?? new List<WindComboFilterItem>();
			}
			if (dictionary.TryGetValue("StoryFilters", out var value6) && !string.IsNullOrEmpty(value6))
			{
				iSAuGO9FfmR9ujnAgRp2.StoryFilters = JsonConvert.DeserializeObject<List<FilterItem>>(value6) ?? new List<FilterItem>();
			}
			if (dictionary.TryGetValue("AllowedRebarDiameters", out var value7) && !string.IsNullOrEmpty(value7))
			{
				iSAuGO9FfmR9ujnAgRp2.AllowedRebarDiameters = JsonConvert.DeserializeObject<List<FilterItem>>(value7) ?? new List<FilterItem>();
			}
			if (dictionary.TryGetValue("BeamUlsComboFilters", out var value8) && !string.IsNullOrEmpty(value8))
			{
				iSAuGO9FfmR9ujnAgRp2.BeamUlsComboFilters = JsonConvert.DeserializeObject<List<WindComboFilterItem>>(value8) ?? new List<WindComboFilterItem>();
			}
			if (dictionary.TryGetValue("BeamSlsComboFilters", out var value9) && !string.IsNullOrEmpty(value9))
			{
				iSAuGO9FfmR9ujnAgRp2.BeamSlsComboFilters = JsonConvert.DeserializeObject<List<WindComboFilterItem>>(value9) ?? new List<WindComboFilterItem>();
			}
			if (dictionary.TryGetValue("BeamSlsLongComboFilters", out var value10) && !string.IsNullOrEmpty(value10))
			{
				iSAuGO9FfmR9ujnAgRp2.BeamSlsLongComboFilters = JsonConvert.DeserializeObject<List<WindComboFilterItem>>(value10) ?? new List<WindComboFilterItem>();
			}
			if (dictionary.TryGetValue("BoreholeId", out var value11))
			{
				iSAuGO9FfmR9ujnAgRp2.BoreholeId = value11;
			}
			if (dictionary.TryGetValue("CustomRk", out var value12) && double.TryParse(value12, out var result))
			{
				iSAuGO9FfmR9ujnAgRp2.CustomRk = result;
			}
			if (dictionary.TryGetValue("SelectedPileSection", out var value13))
			{
				iSAuGO9FfmR9ujnAgRp2.SelectedPileSection = value13;
			}
			if (dictionary.TryGetValue("SelectedSpringProperty", out var value14))
			{
				iSAuGO9FfmR9ujnAgRp2.SelectedSpringProperty = value14;
			}
			if (dictionary.TryGetValue("SelectedSlabSection", out var value15))
			{
				iSAuGO9FfmR9ujnAgRp2.SelectedSlabSection = value15;
			}
			if (dictionary.TryGetValue("SelectedConcreteMat", out var value16))
			{
				iSAuGO9FfmR9ujnAgRp2.SelectedConcreteMat = value16;
			}
			if (dictionary.TryGetValue("SelectedBeamMat", out var value17))
			{
				iSAuGO9FfmR9ujnAgRp2.SelectedBeamMat = value17;
			}
			if (dictionary.TryGetValue("SelectedModelStory", out var value18))
			{
				iSAuGO9FfmR9ujnAgRp2.SelectedModelStory = value18;
			}
			if (dictionary.TryGetValue("SelectedCheckStory", out var value19))
			{
				iSAuGO9FfmR9ujnAgRp2.SelectedCheckStory = value19;
			}
			if (dictionary.TryGetValue("IsEtabsConnected", out var value20) && bool.TryParse(value20, out var result2))
			{
				iSAuGO9FfmR9ujnAgRp2.IsEtabsConnected = result2;
			}
			iSAuGO9FfmR9ujnAgRp2.SoilLayers = new List<SoilLayer>();
			using (IDbCommand dbCommand2 = dbConnection.CreateCommand())
			{
				dbCommand2.CommandText = "SELECT DataJson FROM tbl_Pile_SoilLayers ORDER BY OrderIndex ASC;";
				using IDataReader dataReader2 = dbCommand2.ExecuteReader();
				while (dataReader2.Read())
				{
					if (!dataReader2.IsDBNull(0))
					{
						SoilLayer soilLayer = JsonConvert.DeserializeObject<SoilLayer>(dataReader2.GetString(0));
						if (soilLayer != null)
						{
							iSAuGO9FfmR9ujnAgRp2.SoilLayers.Add(soilLayer);
						}
					}
				}
			}
			iSAuGO9FfmR9ujnAgRp2.SptDataPoints = new List<SptDataPoint>();
			using (IDbCommand dbCommand3 = dbConnection.CreateCommand())
			{
				dbCommand3.CommandText = "SELECT DataJson FROM tbl_Pile_SptPoints ORDER BY Id ASC;";
				using IDataReader dataReader3 = dbCommand3.ExecuteReader();
				while (dataReader3.Read())
				{
					if (!dataReader3.IsDBNull(0))
					{
						SptDataPoint sptDataPoint = JsonConvert.DeserializeObject<SptDataPoint>(dataReader3.GetString(0));
						if (sptDataPoint != null)
						{
							iSAuGO9FfmR9ujnAgRp2.SptDataPoints.Add(sptDataPoint);
						}
					}
				}
			}
			iSAuGO9FfmR9ujnAgRp2.EtabsReactions = new List<EtabsColumnReaction>();
			iSAuGO9FfmR9ujnAgRp2.FilteredReactions = new List<EtabsColumnReaction>();
			using (IDbCommand dbCommand4 = dbConnection.CreateCommand())
			{
				dbCommand4.CommandText = "SELECT Type, DataJson FROM tbl_Pile_Reactions ORDER BY Id ASC;";
				using IDataReader dataReader4 = dbCommand4.ExecuteReader();
				while (dataReader4.Read())
				{
					string text2 = (dataReader4.IsDBNull(0) ? "All" : dataReader4.GetString(0));
					if (dataReader4.IsDBNull(1))
					{
						continue;
					}
					EtabsColumnReaction etabsColumnReaction = JsonConvert.DeserializeObject<EtabsColumnReaction>(dataReader4.GetString(1));
					if (etabsColumnReaction != null)
					{
						if (text2 == "Filtered")
						{
							iSAuGO9FfmR9ujnAgRp2.FilteredReactions.Add(etabsColumnReaction);
						}
						else
						{
							iSAuGO9FfmR9ujnAgRp2.EtabsReactions.Add(etabsColumnReaction);
						}
					}
				}
			}
			iSAuGO9FfmR9ujnAgRp2.ModelFoundations = new List<FoundationCheckResult>();
			using (IDbCommand dbCommand5 = dbConnection.CreateCommand())
			{
				dbCommand5.CommandText = "SELECT DataJson FROM tbl_Pile_Foundations ORDER BY Id ASC;";
				using IDataReader dataReader5 = dbCommand5.ExecuteReader();
				while (dataReader5.Read())
				{
					if (!dataReader5.IsDBNull(0))
					{
						FoundationCheckResult foundationCheckResult = JsonConvert.DeserializeObject<FoundationCheckResult>(dataReader5.GetString(0));
						if (foundationCheckResult != null)
						{
							iSAuGO9FfmR9ujnAgRp2.ModelFoundations.Add(foundationCheckResult);
						}
					}
				}
			}
			iSAuGO9FfmR9ujnAgRp2.SegmentResults = new List<PileSegmentResult>();
			using (IDbCommand dbCommand6 = dbConnection.CreateCommand())
			{
				dbCommand6.CommandText = "SELECT DataJson FROM tbl_Pile_SegmentResults ORDER BY OrderIndex ASC;";
				using IDataReader dataReader6 = dbCommand6.ExecuteReader();
				while (dataReader6.Read())
				{
					if (!dataReader6.IsDBNull(0))
					{
						PileSegmentResult pileSegmentResult = JsonConvert.DeserializeObject<PileSegmentResult>(dataReader6.GetString(0));
						if (pileSegmentResult != null)
						{
							iSAuGO9FfmR9ujnAgRp2.SegmentResults.Add(pileSegmentResult);
						}
					}
				}
			}
			iSAuGO9FfmR9ujnAgRp2.GridLinesX = new List<AutoCadGridLineDto>();
			iSAuGO9FfmR9ujnAgRp2.GridLinesY = new List<AutoCadGridLineDto>();
			using IDbCommand dbCommand7 = dbConnection.CreateCommand();
			dbCommand7.CommandText = "SELECT Direction, DataJson FROM tbl_Pile_Grids ORDER BY Id ASC;";
			using IDataReader dataReader7 = dbCommand7.ExecuteReader();
			while (dataReader7.Read())
			{
				string text3 = (dataReader7.IsDBNull(0) ? "X" : dataReader7.GetString(0));
				if (dataReader7.IsDBNull(1))
				{
					continue;
				}
				AutoCadGridLineDto autoCadGridLineDto = JsonConvert.DeserializeObject<AutoCadGridLineDto>(dataReader7.GetString(1));
				if (autoCadGridLineDto != null)
				{
					if (text3 == "X")
					{
						iSAuGO9FfmR9ujnAgRp2.GridLinesX.Add(autoCadGridLineDto);
					}
					else
					{
						iSAuGO9FfmR9ujnAgRp2.GridLinesY.Add(autoCadGridLineDto);
					}
				}
			}
			return iSAuGO9FfmR9ujnAgRp2;
		}
		return null;
	}

	static DesignSettingsDatabase()
	{
		e419Y9TMdqj = Encoding.UTF8.GetBytes("SQLite format 3\0");
	}

	internal static bool X4uInn6Uklpt9jUF4l6v()
	{
		return vR0dIG6UoJ1kwOWZA1pS == null;
	}
}
