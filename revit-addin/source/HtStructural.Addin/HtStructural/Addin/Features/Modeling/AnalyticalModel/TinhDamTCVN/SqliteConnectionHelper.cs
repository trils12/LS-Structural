using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class SqliteConnectionHelper
{
	public static readonly string[] SOesJTYYuN4;

	private static readonly HashSet<string> d3ssJ3QnUvu;

	private static readonly object CD6sJZL26Mo;

	private static object FXPGm2weyfLbOAkS8tqj;

	public static IDbConnection Open(string dbPath)
	{
		if (!string.IsNullOrWhiteSpace(dbPath))
		{
			CsiAssemblyLoader.Initialize();
			if (!File.Exists(dbPath))
			{
				lock (CD6sJZL26Mo)
				{
					d3ssJ3QnUvu.Remove(dbPath);
				}
				SqliteSchemaHelper.eY2sDJAh2bn();
			}
			string directoryName = Path.GetDirectoryName(dbPath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + dbPath + ";Pooling=False;");
			sqliteConnection.Open();
			bool flag = rQusJC4UtC8(dbPath);
			AZusJlqHT5m(sqliteConnection, null, "PRAGMA busy_timeout = 5000;");
			AZusJlqHT5m(sqliteConnection, null, (!flag) ? "PRAGMA journal_mode = WAL;" : "PRAGMA journal_mode = DELETE;");
			LJVsJicA5lH(sqliteConnection, dbPath);
			return sqliteConnection;
		}
		throw new ArgumentNullException("dbPath");
	}

	public static bool rQusJC4UtC8(string string_1)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_1))
			{
				if (string_1.StartsWith("\\\\"))
				{
					return true;
				}
				string pathRoot = Path.GetPathRoot(Path.GetFullPath(string_1));
				if (!string.IsNullOrEmpty(pathRoot))
				{
					return new DriveInfo(pathRoot).DriveType == DriveType.Network;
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

	private static void LJVsJicA5lH(IDbConnection idbConnection_0, object object_2)
	{
		lock (CD6sJZL26Mo)
		{
			if (d3ssJ3QnUvu.Contains((string)object_2))
			{
				return;
			}
		}
		using (IDbTransaction dbTransaction = idbConnection_0.BeginTransaction())
		{
			AZusJlqHT5m(idbConnection_0, dbTransaction, "\r\n                    CREATE TABLE IF NOT EXISTS meta (\r\n                        key   TEXT PRIMARY KEY,\r\n                        value TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS project_setting (\r\n                        key   TEXT PRIMARY KEY,\r\n                        value TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS beam_group (\r\n                        group_guid   TEXT PRIMARY KEY,\r\n                        mark         TEXT,\r\n                        level_name   TEXT,\r\n                        doc_title    TEXT,\r\n                        created_utc  TEXT,\r\n                        updated_utc  TEXT\r\n                    );\r\n                    CREATE INDEX IF NOT EXISTS idx_beam_group_mark ON beam_group(mark);\r\n\r\n                    CREATE TABLE IF NOT EXISTS beam_member (\r\n                        unique_id    TEXT PRIMARY KEY,\r\n                        group_guid   TEXT NOT NULL,\r\n                        order_index  INTEGER,\r\n                        mark         TEXT\r\n                    );\r\n                    CREATE INDEX IF NOT EXISTS idx_beam_member_group ON beam_member(group_guid);\r\n\r\n                    CREATE TABLE IF NOT EXISTS cfg_layer (\r\n                        group_guid           TEXT NOT NULL,\r\n                        layer                TEXT NOT NULL,\r\n                        rev                  INTEGER NOT NULL DEFAULT 0,\r\n                        based_on_design_rev  INTEGER NOT NULL DEFAULT 0,\r\n                        source               TEXT,\r\n                        etabs_group          TEXT,\r\n                        story                TEXT,\r\n                        updated_utc          TEXT,\r\n                        updated_by           TEXT,\r\n                        PRIMARY KEY (group_guid, layer)\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS cfg_header (\r\n                        group_guid TEXT NOT NULL,\r\n                        layer      TEXT NOT NULL,\r\n                        PRIMARY KEY (group_guid, layer)\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS cfg_span (\r\n                        group_guid TEXT NOT NULL,\r\n                        layer      TEXT NOT NULL,\r\n                        ord        INTEGER NOT NULL\r\n                    );\r\n                    CREATE INDEX IF NOT EXISTS idx_cfg_span ON cfg_span(group_guid, layer);\r\n\r\n                    CREATE TABLE IF NOT EXISTS cfg_virtual_support (\r\n                        group_guid TEXT NOT NULL,\r\n                        layer      TEXT NOT NULL,\r\n                        span_ord   INTEGER NOT NULL,\r\n                        ord        INTEGER NOT NULL\r\n                    );\r\n                    CREATE INDEX IF NOT EXISTS idx_cfg_vs ON cfg_virtual_support(group_guid, layer);\r\n\r\n                    CREATE TABLE IF NOT EXISTS cfg_rebar_set (\r\n                        group_guid TEXT NOT NULL,\r\n                        layer      TEXT NOT NULL,\r\n                        ord        INTEGER NOT NULL\r\n                    );\r\n                    CREATE INDEX IF NOT EXISTS idx_cfg_rebar ON cfg_rebar_set(group_guid, layer);\r\n\r\n                    CREATE TABLE IF NOT EXISTS cfg_stirrup (\r\n                        group_guid TEXT NOT NULL,\r\n                        layer      TEXT NOT NULL,\r\n                        ord        INTEGER NOT NULL\r\n                    );\r\n                    CREATE INDEX IF NOT EXISTS idx_cfg_stirrup ON cfg_stirrup(group_guid, layer);\r\n\r\n                    CREATE TABLE IF NOT EXISTS cfg_stirrup_item (\r\n                        group_guid  TEXT NOT NULL,\r\n                        layer       TEXT NOT NULL,\r\n                        stirrup_ord INTEGER NOT NULL,\r\n                        kind        TEXT NOT NULL,\r\n                        ord         INTEGER NOT NULL,\r\n                        item1       INTEGER,\r\n                        item2       INTEGER\r\n                    );\r\n                    CREATE INDEX IF NOT EXISTS idx_cfg_stirrup_item ON cfg_stirrup_item(group_guid, layer);\r\n\r\n                    CREATE TABLE IF NOT EXISTS cfg_secondary_beam (\r\n                        group_guid TEXT NOT NULL,\r\n                        layer      TEXT NOT NULL,\r\n                        ord        INTEGER NOT NULL\r\n                    );\r\n                    CREATE INDEX IF NOT EXISTS idx_cfg_sec ON cfg_secondary_beam(group_guid, layer);\r\n\r\n                    CREATE TABLE IF NOT EXISTS cfg_merged_support (\r\n                        group_guid TEXT NOT NULL,\r\n                        layer      TEXT NOT NULL,\r\n                        ord        INTEGER NOT NULL,\r\n                        param      REAL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS cfg_span_map (\r\n                        group_guid  TEXT NOT NULL,\r\n                        layer       TEXT NOT NULL,\r\n                        design_span INTEGER NOT NULL,\r\n                        revit_span  INTEGER NOT NULL\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS cfg_setting (\r\n                        group_guid TEXT NOT NULL,\r\n                        layer      TEXT NOT NULL,\r\n                        key        TEXT NOT NULL,\r\n                        value      TEXT,\r\n                        PRIMARY KEY (group_guid, layer, key)\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS legacy_migration (\r\n                        legacy_key    TEXT PRIMARY KEY,\r\n                        group_guid    TEXT,\r\n                        migrated_utc  TEXT\r\n                    );\r\n                ");
			AZusJlqHT5m(idbConnection_0, dbTransaction, "INSERT OR IGNORE INTO meta(key, value) VALUES('project_guid', @v);", "@v", Guid.NewGuid().ToString("D"));
			AZusJlqHT5m(idbConnection_0, dbTransaction, "INSERT OR REPLACE INTO meta(key, value) VALUES('schema_version', @v);", "@v", 2.ToString());
			dbTransaction.Commit();
		}
		lock (CD6sJZL26Mo)
		{
			d3ssJ3QnUvu.Add((string)object_2);
		}
	}

	public static IDbCommand CreateCommand(IDbConnection conn, IDbTransaction tx, string sql)
	{
		IDbCommand dbCommand = conn.CreateCommand();
		dbCommand.CommandText = sql;
		if (tx != null)
		{
			dbCommand.Transaction = tx;
		}
		return dbCommand;
	}

	public static void huHsJemLhVN(IDbCommand idbCommand_0, string string_1, object object_2)
	{
		IDbDataParameter dbDataParameter = idbCommand_0.CreateParameter();
		dbDataParameter.ParameterName = string_1;
		dbDataParameter.Value = object_2 ?? DBNull.Value;
		idbCommand_0.Parameters.Add(dbDataParameter);
	}

	public static int AZusJlqHT5m(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_1, params object[] nameValuePairs)
	{
		using IDbCommand dbCommand = CreateCommand(idbConnection_0, idbTransaction_0, string_1);
		uRQsJ9WWbcG(dbCommand, nameValuePairs);
		return dbCommand.ExecuteNonQuery();
	}

	public static object VfCsJMuFDAc(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_1, params object[] nameValuePairs)
	{
		using IDbCommand dbCommand = CreateCommand(idbConnection_0, idbTransaction_0, string_1);
		uRQsJ9WWbcG(dbCommand, nameValuePairs);
		object obj = dbCommand.ExecuteScalar();
		return (obj != DBNull.Value) ? obj : null;
	}

	private static void uRQsJ9WWbcG(IDbCommand idbCommand_0, object object_2)
	{
		if (object_2 != null && ((Array)object_2).Length >= 2)
		{
			for (int i = 0; i + 1 < ((Array)object_2).Length; i += 2)
			{
				huHsJemLhVN(idbCommand_0, ((object[])object_2)[i]?.ToString(), ((object[])object_2)[i + 1]);
			}
		}
	}

	public static string VJpsJx8iDEu(IDataRecord idataRecord_0, int int_0)
	{
		if (idataRecord_0.IsDBNull(int_0))
		{
			return null;
		}
		return Convert.ToString(idataRecord_0.GetValue(int_0), CultureInfo.InvariantCulture);
	}

	public static int FJ0sJmv0cOB(IDataRecord idataRecord_0, int int_0)
	{
		if (idataRecord_0.IsDBNull(int_0))
		{
			return 0;
		}
		return Convert.ToInt32(idataRecord_0.GetValue(int_0));
	}

	public static List<string> pRDsJj0JuJj(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_1)
	{
		List<string> list = new List<string>();
		using IDbCommand dbCommand = CreateCommand(idbConnection_0, idbTransaction_0, "PRAGMA table_info(\"" + string_1 + "\");");
		using IDataReader dataReader = dbCommand.ExecuteReader();
		while (dataReader.Read())
		{
			list.Add(Convert.ToString(dataReader["name"]));
		}
		return list;
	}

	public static void waisJNkTn4H(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_2, object object_3, object object_4)
	{
		string[] sOesJTYYuN = SOesJTYYuN4;
		foreach (string text in sOesJTYYuN)
		{
			List<string> list = pRDsJj0JuJj(idbConnection_0, idbTransaction_0, text);
			if (list.Count != 0)
			{
				string value = string.Join(", ", list.ConvertAll((string c) => "\"" + c + "\""));
				string value2 = string.Join(", ", list.ConvertAll((string c) => (!string.Equals(c, "group_guid", StringComparison.OrdinalIgnoreCase)) ? ("\"" + c + "\"") : "@to"));
				AZusJlqHT5m(idbConnection_0, idbTransaction_0, $"INSERT INTO \"{text}\" ({value}) SELECT {value2} FROM \"{text}\" WHERE group_guid = @from AND layer = @l;", "@to", object_3, "@from", object_2, "@l", object_4);
			}
		}
	}

	public static void FDtsJcgnVqG(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_2, object object_3)
	{
		string[] sOesJTYYuN = SOesJTYYuN4;
		foreach (string text in sOesJTYYuN)
		{
			AZusJlqHT5m(idbConnection_0, idbTransaction_0, "DELETE FROM \"" + text + "\" WHERE group_guid = @g AND layer = @l;", "@g", object_2, "@l", object_3);
		}
	}

	static SqliteConnectionHelper()
	{
		SOesJTYYuN4 = new string[10] { "cfg_header", "cfg_span", "cfg_virtual_support", "cfg_rebar_set", "cfg_stirrup", "cfg_stirrup_item", "cfg_secondary_beam", "cfg_merged_support", "cfg_span_map", "cfg_setting" };
		d3ssJ3QnUvu = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		CD6sJZL26Mo = new object();
	}

	internal static bool damrOfweSKGXkLRXsYAo()
	{
		return FXPGm2weyfLbOAkS8tqj == null;
	}
}
