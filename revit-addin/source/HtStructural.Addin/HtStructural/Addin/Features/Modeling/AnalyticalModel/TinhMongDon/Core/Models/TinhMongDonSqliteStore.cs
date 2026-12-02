using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

internal static class TinhMongDonSqliteStore
{
	private static readonly byte[] iyL9uiidI05;

	private static object qYX8lF6VOsG5csPUnsy5;

	public static IDbConnection PSu9unrpZX5(string string_0, bool bool_0 = true)
	{
		string directoryName = Path.GetDirectoryName(string_0);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		SqliteConnection sqliteConnection = new SqliteConnection(new SqliteConnectionStringBuilder
		{
			DataSource = string_0,
			Mode = ((!bool_0) ? SqliteOpenMode.ReadWrite : SqliteOpenMode.ReadWriteCreate)
		}.ConnectionString);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "PRAGMA journal_mode = WAL; PRAGMA synchronous = NORMAL; PRAGMA foreign_keys = ON;";
		sqliteCommand.ExecuteNonQuery();
		return sqliteConnection;
	}

	public static bool Yye9usTlfx5(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0) || !File.Exists(string_0))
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
			if (fileStream.Read(array, 0, 16) >= 16)
			{
				for (int i = 0; i < 16; i++)
				{
					if (array[i] != iyL9uiidI05[i])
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

	public static void vUE9uHVqMAf(IDbConnection idbConnection_0)
	{
		using IDbCommand dbCommand = idbConnection_0.CreateCommand();
		dbCommand.CommandText = "\r\n                    CREATE TABLE IF NOT EXISTS tbl_Footing_Meta (\r\n                        Key TEXT PRIMARY KEY,\r\n                        Value TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Footing_SoilLayers (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        OrderIndex INTEGER,\r\n                        Name TEXT,\r\n                        BottomDepth REAL,\r\n                        Gamma_T REAL,\r\n                        GammaSat_T REAL,\r\n                        Phi REAL,\r\n                        c_kG REAL,\r\n                        E_kG REAL,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Footing_Combos (\r\n                        Name TEXT PRIMARY KEY,\r\n                        IsULS INTEGER,\r\n                        IsSLS INTEGER\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Footing_Forces (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        NodeId TEXT,\r\n                        LoadCase TEXT,\r\n                        Type TEXT,\r\n                        Qx REAL,\r\n                        Qy REAL,\r\n                        Nz REAL,\r\n                        Mx REAL,\r\n                        My REAL,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE INDEX IF NOT EXISTS idx_footing_forces_node ON tbl_Footing_Forces(NodeId);\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Footing_BatchResults (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        TenMong TEXT,\r\n                        Point TEXT,\r\n                        Bx REAL,\r\n                        By REAL,\r\n                        Hr REAL,\r\n                        Df REAL,\r\n                        IsPass INTEGER,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE INDEX IF NOT EXISTS idx_footing_batch_point ON tbl_Footing_BatchResults(Point);\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Footing_NodeCoords (\r\n                        PointName TEXT PRIMARY KEY,\r\n                        X REAL,\r\n                        Y REAL\r\n                    );\r\n                ";
		dbCommand.ExecuteNonQuery();
	}

	public static void bQh9uUVRcZn(string string_0, TinhMongDonProjectData tinhMongDonProjectData_0)
	{
		if (tinhMongDonProjectData_0 == null)
		{
			return;
		}
		using IDbConnection dbConnection = PSu9unrpZX5(string_0);
		vUE9uHVqMAf(dbConnection);
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		using (IDbCommand dbCommand = dbConnection.CreateCommand())
		{
			dbCommand.Transaction = dbTransaction;
			dbCommand.CommandText = "\r\n                            DELETE FROM tbl_Footing_Meta;\r\n                            DELETE FROM tbl_Footing_SoilLayers;\r\n                            DELETE FROM tbl_Footing_Combos;\r\n                            DELETE FROM tbl_Footing_Forces;\r\n                            DELETE FROM tbl_Footing_BatchResults;\r\n                            DELETE FROM tbl_Footing_NodeCoords;\r\n                        ";
			dbCommand.ExecuteNonQuery();
		}
		IDbCommand EPBDSopwrOk = dbConnection.CreateCommand();
		try
		{
			EPBDSopwrOk.Transaction = dbTransaction;
			EPBDSopwrOk.CommandText = "INSERT INTO tbl_Footing_Meta (Key, Value) VALUES (@Key, @Value);";
			IDbDataParameter MY6DSkTDZ06 = EPBDSopwrOk.CreateParameter();
			MY6DSkTDZ06.ParameterName = "@Key";
			EPBDSopwrOk.Parameters.Add(MY6DSkTDZ06);
			IDbDataParameter wK0DSALGg1H = EPBDSopwrOk.CreateParameter();
			wK0DSALGg1H.ParameterName = "@Value";
			EPBDSopwrOk.Parameters.Add(wK0DSALGg1H);
			gMb9uCw46WG("Config", JsonConvert.SerializeObject(tinhMongDonProjectData_0.Config));
			gMb9uCw46WG("SelectedConcreteGrade", tinhMongDonProjectData_0.SelectedConcreteGrade);
			gMb9uCw46WG("SelectedRebarGrade", tinhMongDonProjectData_0.SelectedRebarGrade);
			gMb9uCw46WG("RestrainedPoints", JsonConvert.SerializeObject(tinhMongDonProjectData_0.RestrainedPoints));
			gMb9uCw46WG("GridXs", JsonConvert.SerializeObject(tinhMongDonProjectData_0.GridXs));
			gMb9uCw46WG("GridXNames", JsonConvert.SerializeObject(tinhMongDonProjectData_0.GridXNames));
			gMb9uCw46WG("GridYs", JsonConvert.SerializeObject(tinhMongDonProjectData_0.GridYs));
			gMb9uCw46WG("GridYNames", JsonConvert.SerializeObject(tinhMongDonProjectData_0.GridYNames));
			gMb9uCw46WG("ShowWorstComboOnly", tinhMongDonProjectData_0.ShowWorstComboOnly ? "1" : "0");
			gMb9uCw46WG("ShowFailedOnly", (!tinhMongDonProjectData_0.ShowFailedOnly) ? "0" : "1");
			gMb9uCw46WG("ShowAllFootingsOnPlan", (!tinhMongDonProjectData_0.ShowAllFootingsOnPlan) ? "0" : "1");
			gMb9uCw46WG("ShowFootingNameOnPlan", tinhMongDonProjectData_0.ShowFootingNameOnPlan ? "1" : "0");
			gMb9uCw46WG("ShowFootingDimOnPlan", (!tinhMongDonProjectData_0.ShowFootingDimOnPlan) ? "0" : "1");
			gMb9uCw46WG("ShowFootingStatusOnPlan", (!tinhMongDonProjectData_0.ShowFootingStatusOnPlan) ? "0" : "1");
			gMb9uCw46WG("ShowFootingPressureOnPlan", tinhMongDonProjectData_0.ShowFootingPressureOnPlan ? "1" : "0");
			gMb9uCw46WG("ShowFootingRebarOnPlan", tinhMongDonProjectData_0.ShowFootingRebarOnPlan ? "1" : "0");
			gMb9uCw46WG("SelectedJointName", tinhMongDonProjectData_0.SelectedJointName);
			gMb9uCw46WG("SaveTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			void gMb9uCw46WG(object object_1, object object_2)
			{
				MY6DSkTDZ06.Value = object_1;
				wK0DSALGg1H.Value = object_2 ?? string.Empty;
				EPBDSopwrOk.ExecuteNonQuery();
			}
		}
		finally
		{
			if (EPBDSopwrOk != null)
			{
				EPBDSopwrOk.Dispose();
			}
		}
		if (tinhMongDonProjectData_0.Config?.SoilProfile != null && tinhMongDonProjectData_0.Config.SoilProfile.Count > 0)
		{
			using IDbCommand dbCommand2 = dbConnection.CreateCommand();
			dbCommand2.Transaction = dbTransaction;
			dbCommand2.CommandText = "\r\n                                INSERT INTO tbl_Footing_SoilLayers \r\n                                (OrderIndex, Name, BottomDepth, Gamma_T, GammaSat_T, Phi, c_kG, E_kG, DataJson)\r\n                                VALUES \r\n                                (@OrderIndex, @Name, @BottomDepth, @Gamma_T, @GammaSat_T, @Phi, @c_kG, @E_kG, @DataJson);\r\n                            ";
			IDbDataParameter dbDataParameter = dbCommand2.CreateParameter();
			dbDataParameter.ParameterName = "@OrderIndex";
			dbCommand2.Parameters.Add(dbDataParameter);
			IDbDataParameter dbDataParameter2 = dbCommand2.CreateParameter();
			dbDataParameter2.ParameterName = "@Name";
			dbCommand2.Parameters.Add(dbDataParameter2);
			IDbDataParameter dbDataParameter3 = dbCommand2.CreateParameter();
			dbDataParameter3.ParameterName = "@BottomDepth";
			dbCommand2.Parameters.Add(dbDataParameter3);
			IDbDataParameter dbDataParameter4 = dbCommand2.CreateParameter();
			dbDataParameter4.ParameterName = "@Gamma_T";
			dbCommand2.Parameters.Add(dbDataParameter4);
			IDbDataParameter dbDataParameter5 = dbCommand2.CreateParameter();
			dbDataParameter5.ParameterName = "@GammaSat_T";
			dbCommand2.Parameters.Add(dbDataParameter5);
			IDbDataParameter dbDataParameter6 = dbCommand2.CreateParameter();
			dbDataParameter6.ParameterName = "@Phi";
			dbCommand2.Parameters.Add(dbDataParameter6);
			IDbDataParameter dbDataParameter7 = dbCommand2.CreateParameter();
			dbDataParameter7.ParameterName = "@c_kG";
			dbCommand2.Parameters.Add(dbDataParameter7);
			IDbDataParameter dbDataParameter8 = dbCommand2.CreateParameter();
			dbDataParameter8.ParameterName = "@E_kG";
			dbCommand2.Parameters.Add(dbDataParameter8);
			IDbDataParameter dbDataParameter9 = dbCommand2.CreateParameter();
			dbDataParameter9.ParameterName = "@DataJson";
			dbCommand2.Parameters.Add(dbDataParameter9);
			for (int i = 0; i < tinhMongDonProjectData_0.Config.SoilProfile.Count; i++)
			{
				SoilLayer soilLayer = tinhMongDonProjectData_0.Config.SoilProfile[i];
				if (soilLayer != null)
				{
					dbDataParameter.Value = i;
					dbDataParameter2.Value = soilLayer.Name ?? string.Empty;
					dbDataParameter3.Value = soilLayer.BottomDepth_m;
					dbDataParameter4.Value = soilLayer.Gamma_T_m3;
					dbDataParameter5.Value = soilLayer.GammaSat_T_m3;
					dbDataParameter6.Value = soilLayer.Phi_deg;
					dbDataParameter7.Value = soilLayer.c_kG_cm2;
					dbDataParameter8.Value = soilLayer.E_kG_cm2;
					dbDataParameter9.Value = JsonConvert.SerializeObject(soilLayer);
					dbCommand2.ExecuteNonQuery();
				}
			}
		}
		if (tinhMongDonProjectData_0.LoadCombos != null && tinhMongDonProjectData_0.LoadCombos.Count > 0)
		{
			using IDbCommand dbCommand3 = dbConnection.CreateCommand();
			dbCommand3.Transaction = dbTransaction;
			dbCommand3.CommandText = "INSERT INTO tbl_Footing_Combos (Name, IsULS, IsSLS) VALUES (@Name, @IsULS, @IsSLS);";
			IDbDataParameter dbDataParameter10 = dbCommand3.CreateParameter();
			dbDataParameter10.ParameterName = "@Name";
			dbCommand3.Parameters.Add(dbDataParameter10);
			IDbDataParameter dbDataParameter11 = dbCommand3.CreateParameter();
			dbDataParameter11.ParameterName = "@IsULS";
			dbCommand3.Parameters.Add(dbDataParameter11);
			IDbDataParameter dbDataParameter12 = dbCommand3.CreateParameter();
			dbDataParameter12.ParameterName = "@IsSLS";
			dbCommand3.Parameters.Add(dbDataParameter12);
			foreach (FootingLoadComboItem loadCombo in tinhMongDonProjectData_0.LoadCombos)
			{
				if (loadCombo != null)
				{
					dbDataParameter10.Value = loadCombo.Name ?? string.Empty;
					dbDataParameter11.Value = (loadCombo.IsULS ? 1 : 0);
					dbDataParameter12.Value = (loadCombo.IsSLS ? 1 : 0);
					dbCommand3.ExecuteNonQuery();
				}
			}
		}
		if (tinhMongDonProjectData_0.ForcePreviewItems != null && tinhMongDonProjectData_0.ForcePreviewItems.Count > 0)
		{
			using IDbCommand dbCommand4 = dbConnection.CreateCommand();
			dbCommand4.Transaction = dbTransaction;
			dbCommand4.CommandText = "\r\n                                INSERT INTO tbl_Footing_Forces \r\n                                (NodeId, LoadCase, Type, Qx, Qy, Nz, Mx, My, DataJson)\r\n                                VALUES \r\n                                (@NodeId, @LoadCase, @Type, @Qx, @Qy, @Nz, @Mx, @My, @DataJson);\r\n                            ";
			IDbDataParameter dbDataParameter13 = dbCommand4.CreateParameter();
			dbDataParameter13.ParameterName = "@NodeId";
			dbCommand4.Parameters.Add(dbDataParameter13);
			IDbDataParameter dbDataParameter14 = dbCommand4.CreateParameter();
			dbDataParameter14.ParameterName = "@LoadCase";
			dbCommand4.Parameters.Add(dbDataParameter14);
			IDbDataParameter dbDataParameter15 = dbCommand4.CreateParameter();
			dbDataParameter15.ParameterName = "@Type";
			dbCommand4.Parameters.Add(dbDataParameter15);
			IDbDataParameter dbDataParameter16 = dbCommand4.CreateParameter();
			dbDataParameter16.ParameterName = "@Qx";
			dbCommand4.Parameters.Add(dbDataParameter16);
			IDbDataParameter dbDataParameter17 = dbCommand4.CreateParameter();
			dbDataParameter17.ParameterName = "@Qy";
			dbCommand4.Parameters.Add(dbDataParameter17);
			IDbDataParameter dbDataParameter18 = dbCommand4.CreateParameter();
			dbDataParameter18.ParameterName = "@Nz";
			dbCommand4.Parameters.Add(dbDataParameter18);
			IDbDataParameter dbDataParameter19 = dbCommand4.CreateParameter();
			dbDataParameter19.ParameterName = "@Mx";
			dbCommand4.Parameters.Add(dbDataParameter19);
			IDbDataParameter dbDataParameter20 = dbCommand4.CreateParameter();
			dbDataParameter20.ParameterName = "@My";
			dbCommand4.Parameters.Add(dbDataParameter20);
			IDbDataParameter dbDataParameter21 = dbCommand4.CreateParameter();
			dbDataParameter21.ParameterName = "@DataJson";
			dbCommand4.Parameters.Add(dbDataParameter21);
			foreach (ForceSet forcePreviewItem in tinhMongDonProjectData_0.ForcePreviewItems)
			{
				if (forcePreviewItem != null)
				{
					dbDataParameter13.Value = forcePreviewItem.NodeId ?? string.Empty;
					dbDataParameter14.Value = forcePreviewItem.LoadCase ?? string.Empty;
					dbDataParameter15.Value = forcePreviewItem.Type.ToString();
					dbDataParameter16.Value = forcePreviewItem.Qx;
					dbDataParameter17.Value = forcePreviewItem.Qy;
					dbDataParameter18.Value = forcePreviewItem.Nz;
					dbDataParameter19.Value = forcePreviewItem.Mx;
					dbDataParameter20.Value = forcePreviewItem.My;
					dbDataParameter21.Value = JsonConvert.SerializeObject(forcePreviewItem);
					dbCommand4.ExecuteNonQuery();
				}
			}
		}
		if (tinhMongDonProjectData_0.BatchResults != null && tinhMongDonProjectData_0.BatchResults.Count > 0)
		{
			using IDbCommand dbCommand5 = dbConnection.CreateCommand();
			dbCommand5.Transaction = dbTransaction;
			dbCommand5.CommandText = "\r\n                                INSERT INTO tbl_Footing_BatchResults \r\n                                (TenMong, Point, Bx, By, Hr, Df, IsPass, DataJson)\r\n                                VALUES \r\n                                (@TenMong, @Point, @Bx, @By, @Hr, @Df, @IsPass, @DataJson);\r\n                            ";
			IDbDataParameter dbDataParameter22 = dbCommand5.CreateParameter();
			dbDataParameter22.ParameterName = "@TenMong";
			dbCommand5.Parameters.Add(dbDataParameter22);
			IDbDataParameter dbDataParameter23 = dbCommand5.CreateParameter();
			dbDataParameter23.ParameterName = "@Point";
			dbCommand5.Parameters.Add(dbDataParameter23);
			IDbDataParameter dbDataParameter24 = dbCommand5.CreateParameter();
			dbDataParameter24.ParameterName = "@Bx";
			dbCommand5.Parameters.Add(dbDataParameter24);
			IDbDataParameter dbDataParameter25 = dbCommand5.CreateParameter();
			dbDataParameter25.ParameterName = "@By";
			dbCommand5.Parameters.Add(dbDataParameter25);
			IDbDataParameter dbDataParameter26 = dbCommand5.CreateParameter();
			dbDataParameter26.ParameterName = "@Hr";
			dbCommand5.Parameters.Add(dbDataParameter26);
			IDbDataParameter dbDataParameter27 = dbCommand5.CreateParameter();
			dbDataParameter27.ParameterName = "@Df";
			dbCommand5.Parameters.Add(dbDataParameter27);
			IDbDataParameter dbDataParameter28 = dbCommand5.CreateParameter();
			dbDataParameter28.ParameterName = "@IsPass";
			dbCommand5.Parameters.Add(dbDataParameter28);
			IDbDataParameter dbDataParameter29 = dbCommand5.CreateParameter();
			dbDataParameter29.ParameterName = "@DataJson";
			dbCommand5.Parameters.Add(dbDataParameter29);
			foreach (BatchFootingRow batchResult in tinhMongDonProjectData_0.BatchResults)
			{
				if (batchResult != null)
				{
					dbDataParameter22.Value = batchResult.TenMong ?? string.Empty;
					dbDataParameter23.Value = batchResult.Point ?? string.Empty;
					dbDataParameter24.Value = batchResult.Bx_m;
					dbDataParameter25.Value = batchResult.By_m;
					dbDataParameter26.Value = batchResult.Hr_m;
					dbDataParameter27.Value = batchResult.Df_m;
					dbDataParameter28.Value = (batchResult.IsPass ? 1 : 0);
					dbDataParameter29.Value = JsonConvert.SerializeObject(batchResult);
					dbCommand5.ExecuteNonQuery();
				}
			}
		}
		if (tinhMongDonProjectData_0.NodeCoordinates != null && tinhMongDonProjectData_0.NodeCoordinates.Count > 0)
		{
			using IDbCommand dbCommand6 = dbConnection.CreateCommand();
			dbCommand6.Transaction = dbTransaction;
			dbCommand6.CommandText = "INSERT INTO tbl_Footing_NodeCoords (PointName, X, Y) VALUES (@PointName, @X, @Y);";
			IDbDataParameter dbDataParameter30 = dbCommand6.CreateParameter();
			dbDataParameter30.ParameterName = "@PointName";
			dbCommand6.Parameters.Add(dbDataParameter30);
			IDbDataParameter dbDataParameter31 = dbCommand6.CreateParameter();
			dbDataParameter31.ParameterName = "@X";
			dbCommand6.Parameters.Add(dbDataParameter31);
			IDbDataParameter dbDataParameter32 = dbCommand6.CreateParameter();
			dbDataParameter32.ParameterName = "@Y";
			dbCommand6.Parameters.Add(dbDataParameter32);
			foreach (KeyValuePair<string, Tuple<double, double>> nodeCoordinate in tinhMongDonProjectData_0.NodeCoordinates)
			{
				if (nodeCoordinate.Value != null)
				{
					dbDataParameter30.Value = nodeCoordinate.Key ?? string.Empty;
					dbDataParameter31.Value = nodeCoordinate.Value.Item1;
					dbDataParameter32.Value = nodeCoordinate.Value.Item2;
					dbCommand6.ExecuteNonQuery();
				}
			}
		}
		dbTransaction.Commit();
	}

	public static TinhMongDonProjectData eOw9uL3qnY8(string string_0)
	{
		if (!File.Exists(string_0))
		{
			return null;
		}
		TinhMongDonProjectData tinhMongDonProjectData2 = new TinhMongDonProjectData();
		using IDbConnection dbConnection = PSu9unrpZX5(string_0, bool_0: false);
		vUE9uHVqMAf(dbConnection);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		using (IDbCommand dbCommand = dbConnection.CreateCommand())
		{
			dbCommand.CommandText = "SELECT Key, Value FROM tbl_Footing_Meta;";
			using IDataReader dataReader = dbCommand.ExecuteReader();
			while (dataReader.Read())
			{
				string text = ((!dataReader.IsDBNull(0)) ? dataReader.GetString(0) : string.Empty);
				string value = (dataReader.IsDBNull(1) ? string.Empty : dataReader.GetString(1));
				if (!string.IsNullOrEmpty(text))
				{
					dictionary[text] = value;
				}
			}
		}
		if (dictionary.TryGetValue("Config", out var value2) && !string.IsNullOrEmpty(value2))
		{
			try
			{
				tinhMongDonProjectData2.Config = JsonConvert.DeserializeObject<FootingConfig>(value2) ?? new FootingConfig();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("SelectedConcreteGrade", out var value3))
		{
			tinhMongDonProjectData2.SelectedConcreteGrade = value3;
		}
		if (dictionary.TryGetValue("SelectedRebarGrade", out var value4))
		{
			tinhMongDonProjectData2.SelectedRebarGrade = value4;
		}
		if (dictionary.TryGetValue("RestrainedPoints", out var value5) && !string.IsNullOrEmpty(value5))
		{
			try
			{
				tinhMongDonProjectData2.RestrainedPoints = JsonConvert.DeserializeObject<List<string>>(value5) ?? new List<string>();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("GridXs", out var value6) && !string.IsNullOrEmpty(value6))
		{
			try
			{
				tinhMongDonProjectData2.GridXs = JsonConvert.DeserializeObject<List<double>>(value6) ?? new List<double>();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("GridXNames", out var value7) && !string.IsNullOrEmpty(value7))
		{
			try
			{
				tinhMongDonProjectData2.GridXNames = JsonConvert.DeserializeObject<List<string>>(value7) ?? new List<string>();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("GridYs", out var value8) && !string.IsNullOrEmpty(value8))
		{
			try
			{
				tinhMongDonProjectData2.GridYs = JsonConvert.DeserializeObject<List<double>>(value8) ?? new List<double>();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("GridYNames", out var value9) && !string.IsNullOrEmpty(value9))
		{
			try
			{
				tinhMongDonProjectData2.GridYNames = JsonConvert.DeserializeObject<List<string>>(value9) ?? new List<string>();
			}
			catch
			{
			}
		}
		tinhMongDonProjectData2.ShowWorstComboOnly = dictionary.TryGetValue("ShowWorstComboOnly", out var value10) && value10 == "1";
		tinhMongDonProjectData2.ShowFailedOnly = dictionary.TryGetValue("ShowFailedOnly", out var value11) && value11 == "1";
		tinhMongDonProjectData2.ShowAllFootingsOnPlan = !dictionary.TryGetValue("ShowAllFootingsOnPlan", out var value12) || value12 == "1";
		tinhMongDonProjectData2.ShowFootingNameOnPlan = !dictionary.TryGetValue("ShowFootingNameOnPlan", out var value13) || value13 == "1";
		tinhMongDonProjectData2.ShowFootingDimOnPlan = !dictionary.TryGetValue("ShowFootingDimOnPlan", out var value14) || value14 == "1";
		tinhMongDonProjectData2.ShowFootingStatusOnPlan = !dictionary.TryGetValue("ShowFootingStatusOnPlan", out var value15) || value15 == "1";
		tinhMongDonProjectData2.ShowFootingPressureOnPlan = dictionary.TryGetValue("ShowFootingPressureOnPlan", out var value16) && value16 == "1";
		tinhMongDonProjectData2.ShowFootingRebarOnPlan = dictionary.TryGetValue("ShowFootingRebarOnPlan", out var value17) && value17 == "1";
		if (dictionary.TryGetValue("SelectedJointName", out var value18))
		{
			tinhMongDonProjectData2.SelectedJointName = value18;
		}
		tinhMongDonProjectData2.LoadCombos = new List<FootingLoadComboItem>();
		using (IDbCommand dbCommand2 = dbConnection.CreateCommand())
		{
			dbCommand2.CommandText = "SELECT Name, IsULS, IsSLS FROM tbl_Footing_Combos;";
			using IDataReader dataReader2 = dbCommand2.ExecuteReader();
			while (dataReader2.Read())
			{
				tinhMongDonProjectData2.LoadCombos.Add(new FootingLoadComboItem
				{
					Name = ((!dataReader2.IsDBNull(0)) ? dataReader2.GetString(0) : string.Empty),
					IsULS = (!dataReader2.IsDBNull(1) && dataReader2.GetInt32(1) == 1),
					IsSLS = (!dataReader2.IsDBNull(2) && dataReader2.GetInt32(2) == 1)
				});
			}
		}
		tinhMongDonProjectData2.ForcePreviewItems = new List<ForceSet>();
		using (IDbCommand dbCommand3 = dbConnection.CreateCommand())
		{
			dbCommand3.CommandText = "SELECT DataJson FROM tbl_Footing_Forces ORDER BY Id ASC;";
			using IDataReader dataReader3 = dbCommand3.ExecuteReader();
			while (dataReader3.Read())
			{
				if (dataReader3.IsDBNull(0))
				{
					continue;
				}
				try
				{
					ForceSet forceSet = JsonConvert.DeserializeObject<ForceSet>(dataReader3.GetString(0));
					if (forceSet != null)
					{
						tinhMongDonProjectData2.ForcePreviewItems.Add(forceSet);
					}
				}
				catch
				{
				}
			}
		}
		tinhMongDonProjectData2.BatchResults = new List<BatchFootingRow>();
		using (IDbCommand dbCommand4 = dbConnection.CreateCommand())
		{
			dbCommand4.CommandText = "SELECT DataJson FROM tbl_Footing_BatchResults ORDER BY Id ASC;";
			using IDataReader dataReader4 = dbCommand4.ExecuteReader();
			while (dataReader4.Read())
			{
				if (dataReader4.IsDBNull(0))
				{
					continue;
				}
				try
				{
					BatchFootingRow batchFootingRow = JsonConvert.DeserializeObject<BatchFootingRow>(dataReader4.GetString(0));
					if (batchFootingRow != null)
					{
						tinhMongDonProjectData2.BatchResults.Add(batchFootingRow);
					}
				}
				catch
				{
				}
			}
		}
		tinhMongDonProjectData2.NodeCoordinates = new Dictionary<string, Tuple<double, double>>(StringComparer.OrdinalIgnoreCase);
		using IDbCommand dbCommand5 = dbConnection.CreateCommand();
		dbCommand5.CommandText = "SELECT PointName, X, Y FROM tbl_Footing_NodeCoords;";
		using IDataReader dataReader5 = dbCommand5.ExecuteReader();
		while (dataReader5.Read())
		{
			string text2 = ((!dataReader5.IsDBNull(0)) ? dataReader5.GetString(0) : string.Empty);
			double item = (dataReader5.IsDBNull(1) ? 0.0 : dataReader5.GetDouble(1));
			double item2 = ((!dataReader5.IsDBNull(2)) ? dataReader5.GetDouble(2) : 0.0);
			if (!string.IsNullOrEmpty(text2))
			{
				tinhMongDonProjectData2.NodeCoordinates[text2] = Tuple.Create(item, item2);
			}
		}
		return tinhMongDonProjectData2;
	}

	static TinhMongDonSqliteStore()
	{
		iyL9uiidI05 = Encoding.UTF8.GetBytes("SQLite format 3\0");
	}

	internal static bool N7gwEP6VqOq5pkKpxDfw()
	{
		return qYX8lF6VOsG5csPUnsy5 == null;
	}
}
