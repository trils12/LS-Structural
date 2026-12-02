using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

internal static class SlabSessionSqliteStorage
{
	private static readonly byte[] qPG9waw7eMk;

	private static object dws8gJQtLbRhy3cNj0hU;

	public static IDbConnection PYi9wuOM9RX(string string_0, bool bool_0 = true)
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

	public static bool NPg9w1yFcbQ(string string_0)
	{
		if (File.Exists(string_0))
		{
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
					if (array[num] != qPG9waw7eMk[num])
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
		return false;
	}

	public static void Sc99w7jSZAS(IDbConnection idbConnection_0)
	{
		using IDbCommand dbCommand = idbConnection_0.CreateCommand();
		dbCommand.CommandText = "\r\n                    CREATE TABLE IF NOT EXISTS tbl_Slab_Meta (\r\n                        Key TEXT PRIMARY KEY,\r\n                        Value TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Slab_Forces (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Story TEXT,\r\n                        StripName TEXT,\r\n                        Direction TEXT,\r\n                        Station REAL,\r\n                        NegativeMoment REAL,\r\n                        PositiveMoment REAL,\r\n                        ComboName TEXT,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE INDEX IF NOT EXISTS idx_slab_forces_story_strip ON tbl_Slab_Forces(Story, StripName);\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Slab_Beams (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Story TEXT,\r\n                        Name TEXT,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Slab_Columns (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Story TEXT,\r\n                        Name TEXT,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Slab_Slabs (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Story TEXT,\r\n                        Name TEXT,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Slab_Grids (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        Direction TEXT,\r\n                        Name TEXT,\r\n                        Coord REAL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Slab_DesignResults (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        StripName TEXT,\r\n                        Story TEXT,\r\n                        Station REAL,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Slab_OptResults (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        StripName TEXT,\r\n                        Story TEXT,\r\n                        Station REAL,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Slab_CheckResults (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        StripName TEXT,\r\n                        Story TEXT,\r\n                        Station REAL,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_Slab_SummaryRows (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        RowType TEXT,\r\n                        StripName TEXT,\r\n                        Story TEXT,\r\n                        DataJson TEXT\r\n                    );\r\n                ";
		dbCommand.ExecuteNonQuery();
	}

	public static void QlP9wOc4jFb(string string_0, SlabSessionData rjjs3p9hYlbKVfaaWpZ8_0)
	{
		if (rjjs3p9hYlbKVfaaWpZ8_0 == null)
		{
			return;
		}
		using IDbConnection dbConnection = PYi9wuOM9RX(string_0);
		Sc99w7jSZAS(dbConnection);
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		using (IDbCommand dbCommand = dbConnection.CreateCommand())
		{
			dbCommand.Transaction = dbTransaction;
			dbCommand.CommandText = "\r\n                            DELETE FROM tbl_Slab_Meta;\r\n                            DELETE FROM tbl_Slab_Forces;\r\n                            DELETE FROM tbl_Slab_Beams;\r\n                            DELETE FROM tbl_Slab_Columns;\r\n                            DELETE FROM tbl_Slab_Slabs;\r\n                            DELETE FROM tbl_Slab_Grids;\r\n                            DELETE FROM tbl_Slab_DesignResults;\r\n                            DELETE FROM tbl_Slab_OptResults;\r\n                            DELETE FROM tbl_Slab_CheckResults;\r\n                            DELETE FROM tbl_Slab_SummaryRows;\r\n                        ";
			dbCommand.ExecuteNonQuery();
		}
		IDbCommand WjbDB13Psbp = dbConnection.CreateCommand();
		try
		{
			WjbDB13Psbp.Transaction = dbTransaction;
			WjbDB13Psbp.CommandText = "INSERT INTO tbl_Slab_Meta (Key, Value) VALUES (@Key, @Value);";
			IDbDataParameter jDNDB7UkePc = WjbDB13Psbp.CreateParameter();
			jDNDB7UkePc.ParameterName = "@Key";
			WjbDB13Psbp.Parameters.Add(jDNDB7UkePc);
			IDbDataParameter ocaDBOfG9PV = WjbDB13Psbp.CreateParameter();
			ocaDBOfG9PV.ParameterName = "@Value";
			WjbDB13Psbp.Parameters.Add(ocaDBOfG9PV);
			JPI9wgqpJnV("Material", JsonConvert.SerializeObject(rjjs3p9hYlbKVfaaWpZ8_0.Material));
			JPI9wgqpJnV("Config", JsonConvert.SerializeObject(rjjs3p9hYlbKVfaaWpZ8_0.Config));
			JPI9wgqpJnV("Combos", JsonConvert.SerializeObject(rjjs3p9hYlbKVfaaWpZ8_0.Combos));
			JPI9wgqpJnV("RebarConfig", JsonConvert.SerializeObject(rjjs3p9hYlbKVfaaWpZ8_0.RebarConfig));
			JPI9wgqpJnV("StripDef", JsonConvert.SerializeObject(rjjs3p9hYlbKVfaaWpZ8_0.StripDef));
			JPI9wgqpJnV("AvailableUlsCombos", JsonConvert.SerializeObject(rjjs3p9hYlbKVfaaWpZ8_0.AvailableUlsCombos));
			JPI9wgqpJnV("ShowStripName", rjjs3p9hYlbKVfaaWpZ8_0.ShowStripName.ToString());
			JPI9wgqpJnV("ShowTopRebar", rjjs3p9hYlbKVfaaWpZ8_0.ShowTopRebar.ToString());
			JPI9wgqpJnV("ShowBotRebar", rjjs3p9hYlbKVfaaWpZ8_0.ShowBotRebar.ToString());
			JPI9wgqpJnV("ShowAddRebar", rjjs3p9hYlbKVfaaWpZ8_0.ShowAddRebar.ToString());
			JPI9wgqpJnV("ShowPX", rjjs3p9hYlbKVfaaWpZ8_0.ShowPX.ToString());
			JPI9wgqpJnV("ShowPY", rjjs3p9hYlbKVfaaWpZ8_0.ShowPY.ToString());
			JPI9wgqpJnV("SelectedTextColor", rjjs3p9hYlbKVfaaWpZ8_0.SelectedTextColor);
			JPI9wgqpJnV("SelectedTopTextColor", rjjs3p9hYlbKVfaaWpZ8_0.SelectedTopTextColor);
			JPI9wgqpJnV("SelectedBotTextColor", rjjs3p9hYlbKVfaaWpZ8_0.SelectedBotTextColor);
			JPI9wgqpJnV("SelectedAddTextColor", rjjs3p9hYlbKVfaaWpZ8_0.SelectedAddTextColor);
			JPI9wgqpJnV("TextHeightMm", rjjs3p9hYlbKVfaaWpZ8_0.TextHeightMm.ToString());
			JPI9wgqpJnV("SelectedPlanStory", rjjs3p9hYlbKVfaaWpZ8_0.SelectedPlanStory);
			JPI9wgqpJnV("PlanFontSize", rjjs3p9hYlbKVfaaWpZ8_0.PlanFontSize);
			JPI9wgqpJnV("TextOffsetTop", rjjs3p9hYlbKVfaaWpZ8_0.TextOffsetTop);
			JPI9wgqpJnV("TextOffsetBot", rjjs3p9hYlbKVfaaWpZ8_0.TextOffsetBot);
			JPI9wgqpJnV("ShowFsRatio", rjjs3p9hYlbKVfaaWpZ8_0.ShowFsRatio.ToString());
			JPI9wgqpJnV("ShowBeams", rjjs3p9hYlbKVfaaWpZ8_0.ShowBeams.ToString());
			JPI9wgqpJnV("ShowColumns", rjjs3p9hYlbKVfaaWpZ8_0.ShowColumns.ToString());
			JPI9wgqpJnV("ShowSlabs", rjjs3p9hYlbKVfaaWpZ8_0.ShowSlabs.ToString());
			JPI9wgqpJnV("ShowAllStations", rjjs3p9hYlbKVfaaWpZ8_0.ShowAllStations.ToString());
			JPI9wgqpJnV("ShowCrackInfo", rjjs3p9hYlbKVfaaWpZ8_0.ShowCrackInfo.ToString());
			JPI9wgqpJnV("ManualThickness", rjjs3p9hYlbKVfaaWpZ8_0.ManualThickness.ToString());
			JPI9wgqpJnV("UseManualPick", rjjs3p9hYlbKVfaaWpZ8_0.UseManualPick.ToString());
			JPI9wgqpJnV("SelectedStory", rjjs3p9hYlbKVfaaWpZ8_0.SelectedStory);
			JPI9wgqpJnV("ConnectedEtabsFile", rjjs3p9hYlbKVfaaWpZ8_0.ConnectedEtabsFile);
			JPI9wgqpJnV("SaveTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			void JPI9wgqpJnV(object object_1, object object_2)
			{
				jDNDB7UkePc.Value = object_1 ?? string.Empty;
				ocaDBOfG9PV.Value = object_2 ?? string.Empty;
				WjbDB13Psbp.ExecuteNonQuery();
			}
		}
		finally
		{
			if (WjbDB13Psbp != null)
			{
				WjbDB13Psbp.Dispose();
			}
		}
		if (rjjs3p9hYlbKVfaaWpZ8_0.AllExtractedResults != null && rjjs3p9hYlbKVfaaWpZ8_0.AllExtractedResults.Count > 0)
		{
			using IDbCommand dbCommand2 = dbConnection.CreateCommand();
			dbCommand2.Transaction = dbTransaction;
			dbCommand2.CommandText = "\r\n                                INSERT INTO tbl_Slab_Forces \r\n                                (Story, StripName, Direction, Station, NegativeMoment, PositiveMoment, ComboName, DataJson)\r\n                                VALUES \r\n                                (@Story, @StripName, @Direction, @Station, @NegativeMoment, @PositiveMoment, @ComboName, @DataJson);\r\n                            ";
			IDbDataParameter dbDataParameter = dbCommand2.CreateParameter();
			dbDataParameter.ParameterName = "@Story";
			dbCommand2.Parameters.Add(dbDataParameter);
			IDbDataParameter dbDataParameter2 = dbCommand2.CreateParameter();
			dbDataParameter2.ParameterName = "@StripName";
			dbCommand2.Parameters.Add(dbDataParameter2);
			IDbDataParameter dbDataParameter3 = dbCommand2.CreateParameter();
			dbDataParameter3.ParameterName = "@Direction";
			dbCommand2.Parameters.Add(dbDataParameter3);
			IDbDataParameter dbDataParameter4 = dbCommand2.CreateParameter();
			dbDataParameter4.ParameterName = "@Station";
			dbCommand2.Parameters.Add(dbDataParameter4);
			IDbDataParameter dbDataParameter5 = dbCommand2.CreateParameter();
			dbDataParameter5.ParameterName = "@NegativeMoment";
			dbCommand2.Parameters.Add(dbDataParameter5);
			IDbDataParameter dbDataParameter6 = dbCommand2.CreateParameter();
			dbDataParameter6.ParameterName = "@PositiveMoment";
			dbCommand2.Parameters.Add(dbDataParameter6);
			IDbDataParameter dbDataParameter7 = dbCommand2.CreateParameter();
			dbDataParameter7.ParameterName = "@ComboName";
			dbCommand2.Parameters.Add(dbDataParameter7);
			IDbDataParameter dbDataParameter8 = dbCommand2.CreateParameter();
			dbDataParameter8.ParameterName = "@DataJson";
			dbCommand2.Parameters.Add(dbDataParameter8);
			foreach (EtabsForceResult allExtractedResult in rjjs3p9hYlbKVfaaWpZ8_0.AllExtractedResults)
			{
				if (allExtractedResult != null)
				{
					dbDataParameter.Value = allExtractedResult.Story ?? string.Empty;
					dbDataParameter2.Value = allExtractedResult.StripName ?? string.Empty;
					dbDataParameter3.Value = allExtractedResult.Direction ?? string.Empty;
					dbDataParameter4.Value = allExtractedResult.Station;
					dbDataParameter5.Value = allExtractedResult.NegativeMoment;
					dbDataParameter6.Value = allExtractedResult.PositiveMoment;
					dbDataParameter7.Value = allExtractedResult.ComboName ?? string.Empty;
					dbDataParameter8.Value = JsonConvert.SerializeObject(allExtractedResult);
					dbCommand2.ExecuteNonQuery();
				}
			}
		}
		if (rjjs3p9hYlbKVfaaWpZ8_0.BeamGeometries != null && rjjs3p9hYlbKVfaaWpZ8_0.BeamGeometries.Count > 0)
		{
			using IDbCommand dbCommand3 = dbConnection.CreateCommand();
			dbCommand3.Transaction = dbTransaction;
			dbCommand3.CommandText = "INSERT INTO tbl_Slab_Beams (Story, Name, DataJson) VALUES (@Story, @Name, @DataJson);";
			IDbDataParameter dbDataParameter9 = dbCommand3.CreateParameter();
			dbDataParameter9.ParameterName = "@Story";
			dbCommand3.Parameters.Add(dbDataParameter9);
			IDbDataParameter dbDataParameter10 = dbCommand3.CreateParameter();
			dbDataParameter10.ParameterName = "@Name";
			dbCommand3.Parameters.Add(dbDataParameter10);
			IDbDataParameter dbDataParameter11 = dbCommand3.CreateParameter();
			dbDataParameter11.ParameterName = "@DataJson";
			dbCommand3.Parameters.Add(dbDataParameter11);
			foreach (EtabsBeamGeometry beamGeometry in rjjs3p9hYlbKVfaaWpZ8_0.BeamGeometries)
			{
				if (beamGeometry != null)
				{
					dbDataParameter9.Value = beamGeometry.Story ?? string.Empty;
					dbDataParameter10.Value = beamGeometry.Name ?? string.Empty;
					dbDataParameter11.Value = JsonConvert.SerializeObject(beamGeometry);
					dbCommand3.ExecuteNonQuery();
				}
			}
		}
		if (rjjs3p9hYlbKVfaaWpZ8_0.ColumnGeometries != null && rjjs3p9hYlbKVfaaWpZ8_0.ColumnGeometries.Count > 0)
		{
			using IDbCommand dbCommand4 = dbConnection.CreateCommand();
			dbCommand4.Transaction = dbTransaction;
			dbCommand4.CommandText = "INSERT INTO tbl_Slab_Columns (Story, Name, DataJson) VALUES (@Story, @Name, @DataJson);";
			IDbDataParameter dbDataParameter12 = dbCommand4.CreateParameter();
			dbDataParameter12.ParameterName = "@Story";
			dbCommand4.Parameters.Add(dbDataParameter12);
			IDbDataParameter dbDataParameter13 = dbCommand4.CreateParameter();
			dbDataParameter13.ParameterName = "@Name";
			dbCommand4.Parameters.Add(dbDataParameter13);
			IDbDataParameter dbDataParameter14 = dbCommand4.CreateParameter();
			dbDataParameter14.ParameterName = "@DataJson";
			dbCommand4.Parameters.Add(dbDataParameter14);
			foreach (EtabsColumnGeometry columnGeometry in rjjs3p9hYlbKVfaaWpZ8_0.ColumnGeometries)
			{
				if (columnGeometry != null)
				{
					dbDataParameter12.Value = columnGeometry.Story ?? string.Empty;
					dbDataParameter13.Value = columnGeometry.Name ?? string.Empty;
					dbDataParameter14.Value = JsonConvert.SerializeObject(columnGeometry);
					dbCommand4.ExecuteNonQuery();
				}
			}
		}
		if (rjjs3p9hYlbKVfaaWpZ8_0.SlabGeometries != null && rjjs3p9hYlbKVfaaWpZ8_0.SlabGeometries.Count > 0)
		{
			using IDbCommand dbCommand5 = dbConnection.CreateCommand();
			dbCommand5.Transaction = dbTransaction;
			dbCommand5.CommandText = "INSERT INTO tbl_Slab_Slabs (Story, Name, DataJson) VALUES (@Story, @Name, @DataJson);";
			IDbDataParameter dbDataParameter15 = dbCommand5.CreateParameter();
			dbDataParameter15.ParameterName = "@Story";
			dbCommand5.Parameters.Add(dbDataParameter15);
			IDbDataParameter dbDataParameter16 = dbCommand5.CreateParameter();
			dbDataParameter16.ParameterName = "@Name";
			dbCommand5.Parameters.Add(dbDataParameter16);
			IDbDataParameter dbDataParameter17 = dbCommand5.CreateParameter();
			dbDataParameter17.ParameterName = "@DataJson";
			dbCommand5.Parameters.Add(dbDataParameter17);
			foreach (EtabsSlabGeometry slabGeometry in rjjs3p9hYlbKVfaaWpZ8_0.SlabGeometries)
			{
				if (slabGeometry != null)
				{
					dbDataParameter15.Value = slabGeometry.Story ?? string.Empty;
					dbDataParameter16.Value = slabGeometry.Name ?? string.Empty;
					dbDataParameter17.Value = JsonConvert.SerializeObject(slabGeometry);
					dbCommand5.ExecuteNonQuery();
				}
			}
		}
		using (IDbCommand dbCommand6 = dbConnection.CreateCommand())
		{
			dbCommand6.Transaction = dbTransaction;
			dbCommand6.CommandText = "INSERT INTO tbl_Slab_Grids (Direction, Name, Coord) VALUES (@Direction, @Name, @Coord);";
			IDbDataParameter dbDataParameter18 = dbCommand6.CreateParameter();
			dbDataParameter18.ParameterName = "@Direction";
			dbCommand6.Parameters.Add(dbDataParameter18);
			IDbDataParameter dbDataParameter19 = dbCommand6.CreateParameter();
			dbDataParameter19.ParameterName = "@Name";
			dbCommand6.Parameters.Add(dbDataParameter19);
			IDbDataParameter dbDataParameter20 = dbCommand6.CreateParameter();
			dbDataParameter20.ParameterName = "@Coord";
			dbCommand6.Parameters.Add(dbDataParameter20);
			if (rjjs3p9hYlbKVfaaWpZ8_0.GridXs != null)
			{
				for (int i = 0; i < rjjs3p9hYlbKVfaaWpZ8_0.GridXs.Count; i++)
				{
					dbDataParameter18.Value = "X";
					dbDataParameter19.Value = ((rjjs3p9hYlbKVfaaWpZ8_0.GridXNames == null || i >= rjjs3p9hYlbKVfaaWpZ8_0.GridXNames.Count) ? $"X{i + 1}" : rjjs3p9hYlbKVfaaWpZ8_0.GridXNames[i]);
					dbDataParameter20.Value = rjjs3p9hYlbKVfaaWpZ8_0.GridXs[i];
					dbCommand6.ExecuteNonQuery();
				}
			}
			if (rjjs3p9hYlbKVfaaWpZ8_0.GridYs != null)
			{
				for (int j = 0; j < rjjs3p9hYlbKVfaaWpZ8_0.GridYs.Count; j++)
				{
					dbDataParameter18.Value = "Y";
					dbDataParameter19.Value = ((rjjs3p9hYlbKVfaaWpZ8_0.GridYNames == null || j >= rjjs3p9hYlbKVfaaWpZ8_0.GridYNames.Count) ? $"Y{j + 1}" : rjjs3p9hYlbKVfaaWpZ8_0.GridYNames[j]);
					dbDataParameter20.Value = rjjs3p9hYlbKVfaaWpZ8_0.GridYs[j];
					dbCommand6.ExecuteNonQuery();
				}
			}
		}
		if (rjjs3p9hYlbKVfaaWpZ8_0.DesignResults != null && rjjs3p9hYlbKVfaaWpZ8_0.DesignResults.Count > 0)
		{
			using IDbCommand dbCommand7 = dbConnection.CreateCommand();
			dbCommand7.Transaction = dbTransaction;
			dbCommand7.CommandText = "INSERT INTO tbl_Slab_DesignResults (StripName, Story, Station, DataJson) VALUES (@StripName, @Story, @Station, @DataJson);";
			IDbDataParameter dbDataParameter21 = dbCommand7.CreateParameter();
			dbDataParameter21.ParameterName = "@StripName";
			dbCommand7.Parameters.Add(dbDataParameter21);
			IDbDataParameter dbDataParameter22 = dbCommand7.CreateParameter();
			dbDataParameter22.ParameterName = "@Story";
			dbCommand7.Parameters.Add(dbDataParameter22);
			IDbDataParameter dbDataParameter23 = dbCommand7.CreateParameter();
			dbDataParameter23.ParameterName = "@Station";
			dbCommand7.Parameters.Add(dbDataParameter23);
			IDbDataParameter dbDataParameter24 = dbCommand7.CreateParameter();
			dbDataParameter24.ParameterName = "@DataJson";
			dbCommand7.Parameters.Add(dbDataParameter24);
			foreach (SlabDesignResult designResult in rjjs3p9hYlbKVfaaWpZ8_0.DesignResults)
			{
				if (designResult == null)
				{
					continue;
				}
				EtabsForceResult stripData = designResult.StripData;
				object obj;
				if (stripData == null)
				{
					obj = null;
				}
				else
				{
					obj = stripData.StripName;
					if (obj != null)
					{
						goto IL_0c6d;
					}
				}
				obj = string.Empty;
				goto IL_0c6d;
				IL_0c6d:
				dbDataParameter21.Value = obj;
				EtabsForceResult stripData2 = designResult.StripData;
				object obj2;
				if (stripData2 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = stripData2.Story;
					if (obj2 != null)
					{
						goto IL_0c86;
					}
				}
				obj2 = string.Empty;
				goto IL_0c86;
				IL_0c86:
				dbDataParameter22.Value = obj2;
				dbDataParameter23.Value = designResult.StripData?.Station ?? 0.0;
				dbDataParameter24.Value = JsonConvert.SerializeObject(designResult);
				dbCommand7.ExecuteNonQuery();
			}
		}
		if (rjjs3p9hYlbKVfaaWpZ8_0.OptResults != null && rjjs3p9hYlbKVfaaWpZ8_0.OptResults.Count > 0)
		{
			using IDbCommand dbCommand8 = dbConnection.CreateCommand();
			dbCommand8.Transaction = dbTransaction;
			dbCommand8.CommandText = "INSERT INTO tbl_Slab_OptResults (StripName, Story, Station, DataJson) VALUES (@StripName, @Story, @Station, @DataJson);";
			IDbDataParameter dbDataParameter25 = dbCommand8.CreateParameter();
			dbDataParameter25.ParameterName = "@StripName";
			dbCommand8.Parameters.Add(dbDataParameter25);
			IDbDataParameter dbDataParameter26 = dbCommand8.CreateParameter();
			dbDataParameter26.ParameterName = "@Story";
			dbCommand8.Parameters.Add(dbDataParameter26);
			IDbDataParameter dbDataParameter27 = dbCommand8.CreateParameter();
			dbDataParameter27.ParameterName = "@Station";
			dbCommand8.Parameters.Add(dbDataParameter27);
			IDbDataParameter dbDataParameter28 = dbCommand8.CreateParameter();
			dbDataParameter28.ParameterName = "@DataJson";
			dbCommand8.Parameters.Add(dbDataParameter28);
			foreach (SlabOptimizationResult optResult in rjjs3p9hYlbKVfaaWpZ8_0.OptResults)
			{
				if (optResult == null)
				{
					continue;
				}
				SlabDesignResult design = optResult.Design;
				object obj3;
				if (design != null)
				{
					EtabsForceResult stripData3 = design.StripData;
					if (stripData3 == null)
					{
						obj3 = null;
					}
					else
					{
						obj3 = stripData3.StripName;
						if (obj3 != null)
						{
							goto IL_09b3;
						}
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = string.Empty;
				goto IL_09b3;
				IL_09cc:
				object obj4;
				dbDataParameter26.Value = obj4;
				dbDataParameter27.Value = (optResult.Design?.StripData?.Station).GetValueOrDefault();
				dbDataParameter28.Value = JsonConvert.SerializeObject(optResult);
				dbCommand8.ExecuteNonQuery();
				continue;
				IL_09b3:
				dbDataParameter25.Value = obj3;
				SlabDesignResult design2 = optResult.Design;
				if (design2 == null)
				{
					obj4 = null;
				}
				else
				{
					EtabsForceResult stripData4 = design2.StripData;
					if (stripData4 == null)
					{
						obj4 = null;
					}
					else
					{
						obj4 = stripData4.Story;
						if (obj4 != null)
						{
							goto IL_09cc;
						}
					}
				}
				obj4 = string.Empty;
				goto IL_09cc;
			}
		}
		if (rjjs3p9hYlbKVfaaWpZ8_0.CheckResults != null && rjjs3p9hYlbKVfaaWpZ8_0.CheckResults.Count > 0)
		{
			using IDbCommand dbCommand9 = dbConnection.CreateCommand();
			dbCommand9.Transaction = dbTransaction;
			dbCommand9.CommandText = "INSERT INTO tbl_Slab_CheckResults (StripName, Story, Station, DataJson) VALUES (@StripName, @Story, @Station, @DataJson);";
			IDbDataParameter dbDataParameter29 = dbCommand9.CreateParameter();
			dbDataParameter29.ParameterName = "@StripName";
			dbCommand9.Parameters.Add(dbDataParameter29);
			IDbDataParameter dbDataParameter30 = dbCommand9.CreateParameter();
			dbDataParameter30.ParameterName = "@Story";
			dbCommand9.Parameters.Add(dbDataParameter30);
			IDbDataParameter dbDataParameter31 = dbCommand9.CreateParameter();
			dbDataParameter31.ParameterName = "@Station";
			dbCommand9.Parameters.Add(dbDataParameter31);
			IDbDataParameter dbDataParameter32 = dbCommand9.CreateParameter();
			dbDataParameter32.ParameterName = "@DataJson";
			dbCommand9.Parameters.Add(dbDataParameter32);
			foreach (SlabCheckResult checkResult in rjjs3p9hYlbKVfaaWpZ8_0.CheckResults)
			{
				if (checkResult == null)
				{
					continue;
				}
				EtabsForceResult stripData5 = checkResult.StripData;
				object obj5;
				if (stripData5 != null)
				{
					obj5 = stripData5.StripName;
					if (obj5 != null)
					{
						goto IL_0de8;
					}
				}
				else
				{
					obj5 = null;
				}
				obj5 = string.Empty;
				goto IL_0de8;
				IL_0de8:
				dbDataParameter29.Value = obj5;
				EtabsForceResult stripData6 = checkResult.StripData;
				object obj6;
				if (stripData6 == null)
				{
					obj6 = null;
				}
				else
				{
					obj6 = stripData6.Story;
					if (obj6 != null)
					{
						goto IL_0e01;
					}
				}
				obj6 = string.Empty;
				goto IL_0e01;
				IL_0e01:
				dbDataParameter30.Value = obj6;
				dbDataParameter31.Value = checkResult.StripData?.Station ?? 0.0;
				dbDataParameter32.Value = JsonConvert.SerializeObject(checkResult);
				dbCommand9.ExecuteNonQuery();
			}
		}
		using (IDbCommand dbCommand10 = dbConnection.CreateCommand())
		{
			dbCommand10.Transaction = dbTransaction;
			dbCommand10.CommandText = "INSERT INTO tbl_Slab_SummaryRows (RowType, StripName, Story, DataJson) VALUES (@RowType, @StripName, @Story, @DataJson);";
			IDbDataParameter dbDataParameter33 = dbCommand10.CreateParameter();
			dbDataParameter33.ParameterName = "@RowType";
			dbCommand10.Parameters.Add(dbDataParameter33);
			IDbDataParameter dbDataParameter34 = dbCommand10.CreateParameter();
			dbDataParameter34.ParameterName = "@StripName";
			dbCommand10.Parameters.Add(dbDataParameter34);
			IDbDataParameter dbDataParameter35 = dbCommand10.CreateParameter();
			dbDataParameter35.ParameterName = "@Story";
			dbCommand10.Parameters.Add(dbDataParameter35);
			IDbDataParameter dbDataParameter36 = dbCommand10.CreateParameter();
			dbDataParameter36.ParameterName = "@DataJson";
			dbCommand10.Parameters.Add(dbDataParameter36);
			if (rjjs3p9hYlbKVfaaWpZ8_0.SummaryResults != null)
			{
				dbDataParameter33.Value = "Summary";
				foreach (SlabSummaryRow summaryResult in rjjs3p9hYlbKVfaaWpZ8_0.SummaryResults)
				{
					if (summaryResult != null)
					{
						dbDataParameter34.Value = summaryResult.StripName ?? string.Empty;
						dbDataParameter35.Value = summaryResult.StoryName ?? string.Empty;
						dbDataParameter36.Value = JsonConvert.SerializeObject(summaryResult);
						dbCommand10.ExecuteNonQuery();
					}
				}
			}
			if (rjjs3p9hYlbKVfaaWpZ8_0.ReportResults != null)
			{
				dbDataParameter33.Value = "Report";
				foreach (SlabSummaryRow reportResult in rjjs3p9hYlbKVfaaWpZ8_0.ReportResults)
				{
					if (reportResult != null)
					{
						dbDataParameter34.Value = reportResult.StripName ?? string.Empty;
						dbDataParameter35.Value = reportResult.StoryName ?? string.Empty;
						dbDataParameter36.Value = JsonConvert.SerializeObject(reportResult);
						dbCommand10.ExecuteNonQuery();
					}
				}
			}
		}
		dbTransaction.Commit();
	}

	public static SlabSessionData HP99wqW404q(string string_0)
	{
		if (!File.Exists(string_0))
		{
			return null;
		}
		SlabSessionData slabSessionData = new SlabSessionData();
		using IDbConnection dbConnection = PYi9wuOM9RX(string_0, bool_0: false);
		Sc99w7jSZAS(dbConnection);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		using (IDbCommand dbCommand = dbConnection.CreateCommand())
		{
			dbCommand.CommandText = "SELECT Key, Value FROM tbl_Slab_Meta;";
			using IDataReader dataReader = dbCommand.ExecuteReader();
			while (dataReader.Read())
			{
				string text = (dataReader.IsDBNull(0) ? string.Empty : dataReader.GetString(0));
				string value = ((!dataReader.IsDBNull(1)) ? dataReader.GetString(1) : string.Empty);
				if (!string.IsNullOrEmpty(text))
				{
					dictionary[text] = value;
				}
			}
		}
		if (dictionary.TryGetValue("Material", out var value2) && !string.IsNullOrEmpty(value2))
		{
			slabSessionData.Material = JsonConvert.DeserializeObject<SlabMaterial>(value2) ?? new SlabMaterial();
		}
		if (dictionary.TryGetValue("Config", out var value3) && !string.IsNullOrEmpty(value3))
		{
			slabSessionData.Config = JsonConvert.DeserializeObject<SlabDetailingConfig>(value3) ?? new SlabDetailingConfig();
		}
		if (dictionary.TryGetValue("Combos", out var value4) && !string.IsNullOrEmpty(value4))
		{
			slabSessionData.Combos = JsonConvert.DeserializeObject<SlabComboConfig>(value4) ?? new SlabComboConfig();
		}
		if (dictionary.TryGetValue("RebarConfig", out var value5) && !string.IsNullOrEmpty(value5))
		{
			slabSessionData.RebarConfig = JsonConvert.DeserializeObject<SlabRebarConfig>(value5) ?? new SlabRebarConfig();
		}
		if (dictionary.TryGetValue("StripDef", out var value6) && !string.IsNullOrEmpty(value6))
		{
			slabSessionData.StripDef = JsonConvert.DeserializeObject<StripDefinition>(value6) ?? new StripDefinition();
		}
		if (dictionary.TryGetValue("AvailableUlsCombos", out var value7) && !string.IsNullOrEmpty(value7))
		{
			slabSessionData.AvailableUlsCombos = JsonConvert.DeserializeObject<List<SlabComboSelectionItem>>(value7) ?? new List<SlabComboSelectionItem>();
		}
		if (dictionary.TryGetValue("ShowStripName", out var value8) && bool.TryParse(value8, out var result))
		{
			slabSessionData.ShowStripName = result;
		}
		if (dictionary.TryGetValue("ShowTopRebar", out var value9) && bool.TryParse(value9, out var result2))
		{
			slabSessionData.ShowTopRebar = result2;
		}
		if (dictionary.TryGetValue("ShowBotRebar", out var value10) && bool.TryParse(value10, out var result3))
		{
			slabSessionData.ShowBotRebar = result3;
		}
		if (dictionary.TryGetValue("ShowAddRebar", out var value11) && bool.TryParse(value11, out var result4))
		{
			slabSessionData.ShowAddRebar = result4;
		}
		if (dictionary.TryGetValue("ShowPX", out var value12) && bool.TryParse(value12, out var result5))
		{
			slabSessionData.ShowPX = result5;
		}
		if (dictionary.TryGetValue("ShowPY", out var value13) && bool.TryParse(value13, out var result6))
		{
			slabSessionData.ShowPY = result6;
		}
		if (dictionary.TryGetValue("SelectedTextColor", out var value14))
		{
			slabSessionData.SelectedTextColor = value14;
		}
		if (dictionary.TryGetValue("SelectedTopTextColor", out var value15))
		{
			slabSessionData.SelectedTopTextColor = value15;
		}
		if (dictionary.TryGetValue("SelectedBotTextColor", out var value16))
		{
			slabSessionData.SelectedBotTextColor = value16;
		}
		if (dictionary.TryGetValue("SelectedAddTextColor", out var value17))
		{
			slabSessionData.SelectedAddTextColor = value17;
		}
		if (dictionary.TryGetValue("TextHeightMm", out var value18) && double.TryParse(value18, out var result7))
		{
			slabSessionData.TextHeightMm = result7;
		}
		if (dictionary.TryGetValue("SelectedPlanStory", out var value19))
		{
			slabSessionData.SelectedPlanStory = value19;
		}
		if (dictionary.TryGetValue("PlanFontSize", out var value20))
		{
			slabSessionData.PlanFontSize = value20;
		}
		if (dictionary.TryGetValue("TextOffsetTop", out var value21))
		{
			slabSessionData.TextOffsetTop = value21;
		}
		if (dictionary.TryGetValue("TextOffsetBot", out var value22))
		{
			slabSessionData.TextOffsetBot = value22;
		}
		if (dictionary.TryGetValue("ShowFsRatio", out var value23) && bool.TryParse(value23, out var result8))
		{
			slabSessionData.ShowFsRatio = result8;
		}
		if (dictionary.TryGetValue("ShowBeams", out var value24) && bool.TryParse(value24, out var result9))
		{
			slabSessionData.ShowBeams = result9;
		}
		if (dictionary.TryGetValue("ShowColumns", out var value25) && bool.TryParse(value25, out var result10))
		{
			slabSessionData.ShowColumns = result10;
		}
		if (dictionary.TryGetValue("ShowSlabs", out var value26) && bool.TryParse(value26, out var result11))
		{
			slabSessionData.ShowSlabs = result11;
		}
		if (dictionary.TryGetValue("ShowAllStations", out var value27) && bool.TryParse(value27, out var result12))
		{
			slabSessionData.ShowAllStations = result12;
		}
		if (dictionary.TryGetValue("ShowCrackInfo", out var value28) && bool.TryParse(value28, out var result13))
		{
			slabSessionData.ShowCrackInfo = result13;
		}
		if (dictionary.TryGetValue("ManualThickness", out var value29) && double.TryParse(value29, out var result14))
		{
			slabSessionData.ManualThickness = result14;
		}
		if (dictionary.TryGetValue("UseManualPick", out var value30) && bool.TryParse(value30, out var result15))
		{
			slabSessionData.UseManualPick = result15;
		}
		if (dictionary.TryGetValue("SelectedStory", out var value31))
		{
			slabSessionData.SelectedStory = value31;
		}
		if (dictionary.TryGetValue("ConnectedEtabsFile", out var value32))
		{
			slabSessionData.ConnectedEtabsFile = value32;
		}
		slabSessionData.AllExtractedResults = new List<EtabsForceResult>();
		using (IDbCommand dbCommand2 = dbConnection.CreateCommand())
		{
			dbCommand2.CommandText = "SELECT DataJson FROM tbl_Slab_Forces ORDER BY Id ASC;";
			using IDataReader dataReader2 = dbCommand2.ExecuteReader();
			while (dataReader2.Read())
			{
				if (!dataReader2.IsDBNull(0))
				{
					EtabsForceResult etabsForceResult = JsonConvert.DeserializeObject<EtabsForceResult>(dataReader2.GetString(0));
					if (etabsForceResult != null)
					{
						slabSessionData.AllExtractedResults.Add(etabsForceResult);
					}
				}
			}
		}
		slabSessionData.BeamGeometries = new List<EtabsBeamGeometry>();
		using (IDbCommand dbCommand3 = dbConnection.CreateCommand())
		{
			dbCommand3.CommandText = "SELECT DataJson FROM tbl_Slab_Beams ORDER BY Id ASC;";
			using IDataReader dataReader3 = dbCommand3.ExecuteReader();
			while (dataReader3.Read())
			{
				if (!dataReader3.IsDBNull(0))
				{
					EtabsBeamGeometry etabsBeamGeometry = JsonConvert.DeserializeObject<EtabsBeamGeometry>(dataReader3.GetString(0));
					if (etabsBeamGeometry != null)
					{
						slabSessionData.BeamGeometries.Add(etabsBeamGeometry);
					}
				}
			}
		}
		slabSessionData.ColumnGeometries = new List<EtabsColumnGeometry>();
		using (IDbCommand dbCommand4 = dbConnection.CreateCommand())
		{
			dbCommand4.CommandText = "SELECT DataJson FROM tbl_Slab_Columns ORDER BY Id ASC;";
			using IDataReader dataReader4 = dbCommand4.ExecuteReader();
			while (dataReader4.Read())
			{
				if (!dataReader4.IsDBNull(0))
				{
					EtabsColumnGeometry etabsColumnGeometry = JsonConvert.DeserializeObject<EtabsColumnGeometry>(dataReader4.GetString(0));
					if (etabsColumnGeometry != null)
					{
						slabSessionData.ColumnGeometries.Add(etabsColumnGeometry);
					}
				}
			}
		}
		slabSessionData.SlabGeometries = new List<EtabsSlabGeometry>();
		using (IDbCommand dbCommand5 = dbConnection.CreateCommand())
		{
			dbCommand5.CommandText = "SELECT DataJson FROM tbl_Slab_Slabs ORDER BY Id ASC;";
			using IDataReader dataReader5 = dbCommand5.ExecuteReader();
			while (dataReader5.Read())
			{
				if (!dataReader5.IsDBNull(0))
				{
					EtabsSlabGeometry etabsSlabGeometry = JsonConvert.DeserializeObject<EtabsSlabGeometry>(dataReader5.GetString(0));
					if (etabsSlabGeometry != null)
					{
						slabSessionData.SlabGeometries.Add(etabsSlabGeometry);
					}
				}
			}
		}
		slabSessionData.GridXs = new List<double>();
		slabSessionData.GridXNames = new List<string>();
		slabSessionData.GridYs = new List<double>();
		slabSessionData.GridYNames = new List<string>();
		using (IDbCommand dbCommand6 = dbConnection.CreateCommand())
		{
			dbCommand6.CommandText = "SELECT Direction, Name, Coord FROM tbl_Slab_Grids ORDER BY Id ASC;";
			using IDataReader dataReader6 = dbCommand6.ExecuteReader();
			while (dataReader6.Read())
			{
				string obj = (dataReader6.IsDBNull(0) ? "X" : dataReader6.GetString(0));
				string item = ((!dataReader6.IsDBNull(1)) ? dataReader6.GetString(1) : string.Empty);
				double item2 = ((!dataReader6.IsDBNull(2)) ? dataReader6.GetDouble(2) : 0.0);
				if (!(obj == "X"))
				{
					slabSessionData.GridYs.Add(item2);
					slabSessionData.GridYNames.Add(item);
				}
				else
				{
					slabSessionData.GridXs.Add(item2);
					slabSessionData.GridXNames.Add(item);
				}
			}
		}
		slabSessionData.DesignResults = new List<SlabDesignResult>();
		using (IDbCommand dbCommand7 = dbConnection.CreateCommand())
		{
			dbCommand7.CommandText = "SELECT DataJson FROM tbl_Slab_DesignResults ORDER BY Id ASC;";
			using IDataReader dataReader7 = dbCommand7.ExecuteReader();
			while (dataReader7.Read())
			{
				if (!dataReader7.IsDBNull(0))
				{
					SlabDesignResult slabDesignResult = JsonConvert.DeserializeObject<SlabDesignResult>(dataReader7.GetString(0));
					if (slabDesignResult != null)
					{
						slabSessionData.DesignResults.Add(slabDesignResult);
					}
				}
			}
		}
		slabSessionData.OptResults = new List<SlabOptimizationResult>();
		using (IDbCommand dbCommand8 = dbConnection.CreateCommand())
		{
			dbCommand8.CommandText = "SELECT DataJson FROM tbl_Slab_OptResults ORDER BY Id ASC;";
			using IDataReader dataReader8 = dbCommand8.ExecuteReader();
			while (dataReader8.Read())
			{
				if (!dataReader8.IsDBNull(0))
				{
					SlabOptimizationResult slabOptimizationResult = JsonConvert.DeserializeObject<SlabOptimizationResult>(dataReader8.GetString(0));
					if (slabOptimizationResult != null)
					{
						slabSessionData.OptResults.Add(slabOptimizationResult);
					}
				}
			}
		}
		slabSessionData.CheckResults = new List<SlabCheckResult>();
		using (IDbCommand dbCommand9 = dbConnection.CreateCommand())
		{
			dbCommand9.CommandText = "SELECT DataJson FROM tbl_Slab_CheckResults ORDER BY Id ASC;";
			using IDataReader dataReader9 = dbCommand9.ExecuteReader();
			while (dataReader9.Read())
			{
				if (!dataReader9.IsDBNull(0))
				{
					SlabCheckResult slabCheckResult = JsonConvert.DeserializeObject<SlabCheckResult>(dataReader9.GetString(0));
					if (slabCheckResult != null)
					{
						slabSessionData.CheckResults.Add(slabCheckResult);
					}
				}
			}
		}
		slabSessionData.SummaryResults = new List<SlabSummaryRow>();
		slabSessionData.ReportResults = new List<SlabSummaryRow>();
		using IDbCommand dbCommand10 = dbConnection.CreateCommand();
		dbCommand10.CommandText = "SELECT RowType, DataJson FROM tbl_Slab_SummaryRows ORDER BY Id ASC;";
		using IDataReader dataReader10 = dbCommand10.ExecuteReader();
		while (dataReader10.Read())
		{
			string text2 = ((!dataReader10.IsDBNull(0)) ? dataReader10.GetString(0) : "Summary");
			if (dataReader10.IsDBNull(1))
			{
				continue;
			}
			SlabSummaryRow slabSummaryRow = JsonConvert.DeserializeObject<SlabSummaryRow>(dataReader10.GetString(1));
			if (slabSummaryRow != null)
			{
				if (text2 == "Report")
				{
					slabSessionData.ReportResults.Add(slabSummaryRow);
				}
				else
				{
					slabSessionData.SummaryResults.Add(slabSummaryRow);
				}
			}
		}
		return slabSessionData;
	}

	static SlabSessionSqliteStorage()
	{
		qPG9waw7eMk = Encoding.UTF8.GetBytes("SQLite format 3\0");
	}

	internal static bool txckwuQtCsFf15ErEQ5g()
	{
		return dws8gJQtLbRhy3cNj0hU == null;
	}
}
