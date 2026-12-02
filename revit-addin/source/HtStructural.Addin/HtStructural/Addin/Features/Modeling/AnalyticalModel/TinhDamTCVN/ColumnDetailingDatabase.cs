using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using Autodesk.Revit.DB;
using HtStructural.Addin.Services;
using Microsoft.Data.Sqlite;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class ColumnDetailingDatabase
{
	public static readonly string[] GiIsnUt6JN3;

	private static readonly HashSet<string> EN3snLu3ulf;

	private static readonly object VyesnCOmVbC;

	private static readonly Dictionary<string, int> yCtsniAWRy1;

	private static readonly object w3Xsneix0yl;

	private static string WTOsnloyLIo;

	private static DateTime ej6snMKy2QJ;

	private static object FC12ZywsqhQaKxicJNDQ;

	public static string CurrentUser => Environment.UserName + "@" + Environment.MachineName;

	public static IDbConnection Open(string dbPath)
	{
		if (string.IsNullOrWhiteSpace(dbPath))
		{
			throw new ArgumentNullException("dbPath");
		}
		CsiAssemblyLoader.Initialize();
		if (!File.Exists(dbPath))
		{
			lock (VyesnCOmVbC)
			{
				EN3snLu3ulf.Remove(dbPath);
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
		bool flag = MnhsVj9W6U7(dbPath);
		k1KsnVBky9r(sqliteConnection, null, "PRAGMA busy_timeout = 5000;");
		k1KsnVBky9r(sqliteConnection, null, flag ? "PRAGMA journal_mode = DELETE;" : "PRAGMA journal_mode = WAL;");
		f3KsVNcer7t(sqliteConnection, dbPath);
		return sqliteConnection;
	}

	public static bool MnhsVj9W6U7(string string_2)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_2))
			{
				if (!string_2.StartsWith("\\\\"))
				{
					string pathRoot = Path.GetPathRoot(Path.GetFullPath(string_2));
					if (!string.IsNullOrEmpty(pathRoot))
					{
						return new DriveInfo(pathRoot).DriveType == DriveType.Network;
					}
					return false;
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

	private static void f3KsVNcer7t(IDbConnection idbConnection_0, object object_3)
	{
		lock (VyesnCOmVbC)
		{
			if (EN3snLu3ulf.Contains((string)object_3))
			{
				return;
			}
		}
		using (IDbTransaction dbTransaction = idbConnection_0.BeginTransaction())
		{
			k1KsnVBky9r(idbConnection_0, dbTransaction, "\r\n                    CREATE TABLE IF NOT EXISTS meta (\r\n                        key   TEXT PRIMARY KEY,\r\n                        value TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS project_setting (\r\n                        key   TEXT PRIMARY KEY,\r\n                        value TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS col_group (\r\n                        group_guid   TEXT PRIMARY KEY,\r\n                        mark         TEXT,\r\n                        level_name   TEXT,\r\n                        doc_title    TEXT,\r\n                        created_utc  TEXT,\r\n                        updated_utc  TEXT\r\n                    );\r\n                    CREATE INDEX IF NOT EXISTS idx_col_group_mark ON col_group(mark);\r\n\r\n                    CREATE TABLE IF NOT EXISTS col_member (\r\n                        unique_id    TEXT PRIMARY KEY,\r\n                        group_guid   TEXT NOT NULL,\r\n                        order_index  INTEGER,\r\n                        mark         TEXT\r\n                    );\r\n                    CREATE INDEX IF NOT EXISTS idx_col_member_group ON col_member(group_guid);\r\n\r\n                    CREATE TABLE IF NOT EXISTS col_layer (\r\n                        group_guid           TEXT NOT NULL,\r\n                        layer                TEXT NOT NULL,\r\n                        rev                  INTEGER NOT NULL DEFAULT 0,\r\n                        based_on_design_rev  INTEGER NOT NULL DEFAULT 0,\r\n                        source               TEXT,\r\n                        updated_utc          TEXT,\r\n                        updated_by           TEXT,\r\n                        PRIMARY KEY (group_guid, layer)\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS legacy_migration (\r\n                        legacy_key    TEXT PRIMARY KEY,\r\n                        group_guid    TEXT,\r\n                        migrated_utc  TEXT\r\n                    );\r\n\r\n                    -- Cot chu nhat\r\n                    CREATE TABLE IF NOT EXISTS col_header (\r\n                        group_guid TEXT NOT NULL, layer TEXT NOT NULL, PRIMARY KEY (group_guid, layer));\r\n                    CREATE TABLE IF NOT EXISTS col_main_rebar (\r\n                        group_guid TEXT NOT NULL, layer TEXT NOT NULL, ord INTEGER NOT NULL);\r\n                    CREATE TABLE IF NOT EXISTS col_stirrup (\r\n                        group_guid TEXT NOT NULL, layer TEXT NOT NULL, ord INTEGER NOT NULL);\r\n                    CREATE TABLE IF NOT EXISTS col_struct_stirrup (\r\n                        group_guid TEXT NOT NULL, layer TEXT NOT NULL, ord INTEGER NOT NULL);\r\n                    CREATE TABLE IF NOT EXISTS col_struct_stirrup_item (\r\n                        group_guid TEXT NOT NULL, layer TEXT NOT NULL, stirrup_ord INTEGER NOT NULL,\r\n                        pair_ord INTEGER NOT NULL, idx INTEGER NOT NULL, value INTEGER);\r\n                    CREATE TABLE IF NOT EXISTS col_level_boundary (\r\n                        group_guid TEXT NOT NULL, layer TEXT NOT NULL, ord INTEGER NOT NULL);\r\n                    CREATE TABLE IF NOT EXISTS col_dowel_angle (\r\n                        group_guid TEXT NOT NULL, layer TEXT NOT NULL, ord INTEGER NOT NULL, angle REAL);\r\n                    CREATE INDEX IF NOT EXISTS idx_col_main ON col_main_rebar(group_guid, layer);\r\n                    CREATE INDEX IF NOT EXISTS idx_col_stirrup ON col_stirrup(group_guid, layer);\r\n\r\n                    -- Thiet ke ETABS/TCVN theo tung cot Revit\r\n                    CREATE TABLE IF NOT EXISTS col_design (\r\n                        unique_id   TEXT PRIMARY KEY,\r\n                        design_seq  INTEGER NOT NULL DEFAULT 0,\r\n                        updated_utc TEXT,\r\n                        updated_by  TEXT);\r\n\r\n                    -- Danh sach thep da tao\r\n                    CREATE TABLE IF NOT EXISTS col_rebar_id (\r\n                        group_guid TEXT NOT NULL, ord INTEGER NOT NULL, rebar_id INTEGER NOT NULL);\r\n                    CREATE INDEX IF NOT EXISTS idx_col_rebar_id ON col_rebar_id(group_guid);\r\n\r\n                    -- Cot tron\r\n                    CREATE TABLE IF NOT EXISTS ccol_header (\r\n                        group_guid TEXT NOT NULL, layer TEXT NOT NULL, PRIMARY KEY (group_guid, layer));\r\n                    CREATE TABLE IF NOT EXISTS ccol_main_rebar (\r\n                        group_guid TEXT NOT NULL, layer TEXT NOT NULL, ord INTEGER NOT NULL);\r\n                    CREATE TABLE IF NOT EXISTS ccol_stirrup (\r\n                        group_guid TEXT NOT NULL, layer TEXT NOT NULL, ord INTEGER NOT NULL);\r\n                    CREATE TABLE IF NOT EXISTS ccol_struct_stirrup (\r\n                        group_guid TEXT NOT NULL, layer TEXT NOT NULL, ord INTEGER NOT NULL);\r\n                    CREATE TABLE IF NOT EXISTS ccol_struct_stirrup_item (\r\n                        group_guid TEXT NOT NULL, layer TEXT NOT NULL, stirrup_ord INTEGER NOT NULL,\r\n                        pair_ord INTEGER NOT NULL, idx INTEGER NOT NULL, value INTEGER);\r\n                ");
			k1KsnVBky9r(idbConnection_0, dbTransaction, "INSERT OR IGNORE INTO meta(key, value) VALUES('project_guid', @v);", "@v", Guid.NewGuid().ToString("D"));
			k1KsnVBky9r(idbConnection_0, dbTransaction, "INSERT OR REPLACE INTO meta(key, value) VALUES('schema_version', @v);", "@v", 1.ToString());
			dbTransaction.Commit();
		}
		lock (VyesnCOmVbC)
		{
			EN3snLu3ulf.Add((string)object_3);
		}
	}

	public static void YkBsVcyrAWH(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_3, object object_4)
	{
		string[] giIsnUt6JN = GiIsnUt6JN3;
		foreach (string text in giIsnUt6JN)
		{
			k1KsnVBky9r(idbConnection_0, idbTransaction_0, "DELETE FROM " + text + " WHERE group_guid = @g AND layer = @l;", "@g", object_3, "@l", object_4);
		}
	}

	public static string JbmsVTKSJ0G(string string_2)
	{
		if (string.IsNullOrWhiteSpace(string_2) || !Directory.Exists(string_2))
		{
			return null;
		}
		try
		{
			return Path.Combine(Path.GetFullPath(string_2).TrimEnd('\\', '/'), "HtColumnRebar.htrebar");
		}
		catch
		{
			return null;
		}
	}

	public static string iaBsV3BuCcQ(string string_2 = null)
	{
		string text = JbmsVTKSJ0G(string_2);
		if (text != null)
		{
			return text;
		}
		text = JbmsVTKSJ0G(ColumnConfigRepository.IcvsLhCqYKD()?.ConfigFolderPath);
		if (text != null)
		{
			return text;
		}
		return JbmsVTKSJ0G(CircularColumnConfigRepository.o9DsLjlWcfw()?.ConfigFolderPath);
	}

	public static List<string> fTRsVZWTYfG(IEnumerable<Element> ienumerable_0)
	{
		List<string> list = new List<string>();
		if (ienumerable_0 != null)
		{
			foreach (Element item in ienumerable_0)
			{
				try
				{
					string text = ((item != null && item.IsValidObject) ? item.UniqueId : null);
					if (!string.IsNullOrEmpty(text) && !list.Contains(text, StringComparer.OrdinalIgnoreCase))
					{
						list.Add(text);
					}
				}
				catch
				{
				}
			}
			return list;
		}
		return list;
	}

	public static List<string> YALsVPtn5JM(string string_2, string string_3, IEnumerable<Element> ienumerable_0)
	{
		List<string> list = fTRsVZWTYfG(ienumerable_0);
		if (!string.IsNullOrWhiteSpace(string_3))
		{
			string text = string_2 + ":" + RIGsVR1d5N3(string_3);
			if (!list.Contains(text, StringComparer.OrdinalIgnoreCase))
			{
				list.Add(text);
			}
		}
		return list;
	}

	public static string RIGsVR1d5N3(string string_2)
	{
		if (string.IsNullOrWhiteSpace(string_2))
		{
			return "Column";
		}
		string text = string_2.Trim();
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			text = text.Replace(oldChar, '_');
		}
		return text;
	}

	private static string u4JsVJK5PjC(string string_2, string string_3)
	{
		return string_2 + "|" + string_3;
	}

	public static void RnRsVDja2nT(string string_2, ColumnDetailingRecord columnDetailingRecord_0)
	{
		if (columnDetailingRecord_0 == null || string.IsNullOrEmpty(columnDetailingRecord_0.GroupGuid))
		{
			return;
		}
		lock (w3Xsneix0yl)
		{
			if (columnDetailingRecord_0.Detailing != null)
			{
				yCtsniAWRy1[u4JsVJK5PjC(string_2, columnDetailingRecord_0.GroupGuid)] = columnDetailingRecord_0.Detailing.Rev;
			}
		}
	}

	public static int? TljsVb7tp2k(string string_2, string string_3)
	{
		if (!string.IsNullOrEmpty(string_3))
		{
			lock (w3Xsneix0yl)
			{
				int value;
				return (!yCtsniAWRy1.TryGetValue(u4JsVJK5PjC(string_2, string_3), out value)) ? ((int?)null) : new int?(value);
			}
		}
		return null;
	}

	public static void KmIsVvETgBO(string string_2, string string_3)
	{
		if (string.IsNullOrEmpty(string_3))
		{
			return;
		}
		lock (w3Xsneix0yl)
		{
			yCtsniAWRy1.Remove(u4JsVJK5PjC(string_2, string_3));
		}
	}

	public static ColumnDetailingRecord JPUsVBx2eFW(string string_2, IReadOnlyList<string> ireadOnlyList_0)
	{
		if (string.IsNullOrEmpty(string_2) || ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			return null;
		}
		using IDbConnection idbConnection_ = Open(string_2);
		string text = Y1hsV4UlpZt(idbConnection_, null, ireadOnlyList_0);
		if (!string.IsNullOrEmpty(text))
		{
			return m6ysVow0UGX(idbConnection_, null, text);
		}
		return null;
	}

	public static T karsVGvqPqV<T>(string string_2, string string_3, object object_3, Func<IDbConnection, IDbTransaction, string, string, T> func_0) where T : class
	{
		if (string.IsNullOrEmpty(string_2) || string.IsNullOrEmpty(string_3) || func_0 == null)
		{
			return null;
		}
		using IDbConnection arg = Open(string_2);
		return func_0(arg, null, string_3, (string)object_3);
	}

	public static ColumnDetailingSaveResult apnsVwNiSoo(string string_2, IReadOnlyList<string> ireadOnlyList_0, object object_3, object object_4, object object_5, Action<IDbConnection, IDbTransaction, string, string> action_0, int? nullable_0 = null, int? nullable_1 = null, bool bool_0 = false)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			throw new ArgumentException("Can it nhat 1 UniqueId", "uniqueIds");
		}
		if (action_0 != null)
		{
			using (IDbConnection dbConnection = Open(string_2))
			{
				using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
				string text = DateTime.UtcNow.ToString("o");
				string currentUser = CurrentUser;
				string text2 = sWisVELlxC2(dbConnection, dbTransaction, ireadOnlyList_0, object_3, object_4, object_5, text);
				ColumnLayerHeader columnLayerHeader2 = oissVkymwyJ(dbConnection, dbTransaction, text2, "detailing");
				int num = columnLayerHeader2?.Rev ?? 0;
				if (bool_0 || !nullable_0.HasValue || columnLayerHeader2 == null || num == nullable_0.Value)
				{
					int num2 = num + 1;
					int num3 = nullable_1 ?? columnLayerHeader2?.BasedOnDesignRev ?? 0;
					k1KsnVBky9r(dbConnection, dbTransaction, "\r\n                    INSERT INTO col_layer(group_guid, layer, rev, based_on_design_rev, source, updated_utc, updated_by)\r\n                    VALUES(@g, 'detailing', @rev, @baseRev, 'UserUI', @now, @by)\r\n                    ON CONFLICT(group_guid, layer) DO UPDATE SET\r\n                        rev = excluded.rev,\r\n                        based_on_design_rev = excluded.based_on_design_rev,\r\n                        source = excluded.source,\r\n                        updated_utc = excluded.updated_utc,\r\n                        updated_by = excluded.updated_by;", "@g", text2, "@rev", num2, "@baseRev", num3, "@now", text, "@by", currentUser);
					YkBsVcyrAWH(dbConnection, dbTransaction, text2, "detailing");
					action_0(dbConnection, dbTransaction, text2, "detailing");
					dbTransaction.Commit();
					lock (w3Xsneix0yl)
					{
						yCtsniAWRy1[u4JsVJK5PjC(string_2, text2)] = num2;
					}
					return new ColumnDetailingSaveResult
					{
						Status = ColumnDetailingSaveStatus.Saved,
						GroupGuid = text2,
						NewRev = num2,
						CurrentRev = num2,
						CurrentUpdatedBy = currentUser,
						CurrentUpdatedUtc = text
					};
				}
				dbTransaction.Rollback();
				return new ColumnDetailingSaveResult
				{
					Status = ColumnDetailingSaveStatus.Conflict,
					GroupGuid = text2,
					CurrentRev = num,
					CurrentUpdatedBy = columnLayerHeader2.UpdatedBy,
					CurrentUpdatedUtc = columnLayerHeader2.UpdatedUtc
				};
			}
		}
		throw new ArgumentNullException("writeData");
	}

	public static void fxAsVQ1gxHd(string string_2, string string_3, int int_0)
	{
		if (string.IsNullOrEmpty(string_2) || string.IsNullOrEmpty(string_3))
		{
			return;
		}
		using IDbConnection dbConnection = Open(string_2);
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		k1KsnVBky9r(dbConnection, dbTransaction, "UPDATE col_layer SET based_on_design_rev = @r WHERE group_guid = @g AND layer = 'detailing';", "@r", int_0, "@g", string_3);
		dbTransaction.Commit();
	}

	public static int uLisV6BAJua(string string_2, IReadOnlyList<string> ireadOnlyList_0)
	{
		if (string.IsNullOrEmpty(string_2) || ireadOnlyList_0 == null || ireadOnlyList_0.Count == 0)
		{
			return 0;
		}
		using IDbConnection idbConnection_ = Open(string_2);
		string text = Y1hsV4UlpZt(idbConnection_, null, ireadOnlyList_0);
		if (!string.IsNullOrEmpty(text))
		{
			return lFWsVXI7Q1d(idbConnection_, string_2, text);
		}
		return 0;
	}

	public static int H1msVruAOxB(string string_2, string string_3)
	{
		if (string.IsNullOrEmpty(string_2) || string.IsNullOrEmpty(string_3))
		{
			return 0;
		}
		using IDbConnection idbConnection_ = Open(string_2);
		return lFWsVXI7Q1d(idbConnection_, string_2, string_3);
	}

	private static int lFWsVXI7Q1d(IDbConnection idbConnection_0, string string_2, string string_3)
	{
		using IDbTransaction dbTransaction = idbConnection_0.BeginTransaction();
		YkBsVcyrAWH(idbConnection_0, dbTransaction, string_3, "detailing");
		k1KsnVBky9r(idbConnection_0, dbTransaction, "DELETE FROM col_rebar_id WHERE group_guid = @g;", "@g", string_3);
		int num = k1KsnVBky9r(idbConnection_0, dbTransaction, "DELETE FROM col_layer WHERE group_guid = @g;", "@g", string_3);
		k1KsnVBky9r(idbConnection_0, dbTransaction, "DELETE FROM col_member WHERE group_guid = @g;", "@g", string_3);
		k1KsnVBky9r(idbConnection_0, dbTransaction, "DELETE FROM col_group WHERE group_guid = @g;", "@g", string_3);
		dbTransaction.Commit();
		KmIsVvETgBO(string_2, string_3);
		return (num > 0) ? 1 : 0;
	}

	public static void AtUsV01IWQN(string string_2, IDictionary<string, string> idictionary_0)
	{
		if (string.IsNullOrEmpty(string_2) || idictionary_0 == null)
		{
			return;
		}
		using IDbConnection dbConnection = Open(string_2);
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		foreach (KeyValuePair<string, string> item in idictionary_0)
		{
			if (!string.IsNullOrEmpty(item.Key))
			{
				k1KsnVBky9r(dbConnection, dbTransaction, "INSERT OR REPLACE INTO project_setting(key, value) VALUES(@k, @v);", "@k", item.Key, "@v", item.Value ?? "");
			}
		}
		dbTransaction.Commit();
	}

	public static Dictionary<string, string> ic4sV2PPPtW(string string_2)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (!string.IsNullOrEmpty(string_2))
		{
			using (IDbConnection conn = Open(string_2))
			{
				using IDbCommand dbCommand = CreateCommand(conn, null, "SELECT key, value FROM project_setting;");
				using IDataReader dataReader = dbCommand.ExecuteReader();
				while (dataReader.Read())
				{
					string text = U5JsnsS2lFQ(dataReader, 0);
					string value = U5JsnsS2lFQ(dataReader, 1);
					if (!string.IsNullOrEmpty(text))
					{
						dictionary[text] = value;
					}
				}
				return dictionary;
			}
		}
		return dictionary;
	}

	public static bool slZsVf4727t(string string_2, IEnumerable<string> ienumerable_0)
	{
		if (string.IsNullOrEmpty(string_2) || ienumerable_0 == null)
		{
			return false;
		}
		using (IDbConnection idbConnection_ = Open(string_2))
		{
			foreach (string item in ienumerable_0)
			{
				if (!string.IsNullOrEmpty(item) && NPNsnnAl4sS(idbConnection_, null, "SELECT 1 FROM legacy_migration WHERE legacy_key = @k LIMIT 1;", "@k", item) != null)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void Cc7sVIO8yUg(string string_2, IEnumerable<string> ienumerable_0, object object_3)
	{
		if (string.IsNullOrEmpty(string_2) || ienumerable_0 == null)
		{
			return;
		}
		string text = DateTime.UtcNow.ToString("o");
		using IDbConnection dbConnection = Open(string_2);
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		foreach (string item in ienumerable_0)
		{
			if (!string.IsNullOrEmpty(item))
			{
				k1KsnVBky9r(dbConnection, dbTransaction, "INSERT OR REPLACE INTO legacy_migration(legacy_key, group_guid, migrated_utc) VALUES(@k, @g, @t);", "@k", item, "@g", object_3 ?? "", "@t", text);
			}
		}
		dbTransaction.Commit();
	}

	public static string cFEsVykKQF4(string string_2, string string_3, string string_4)
	{
		if (string.IsNullOrWhiteSpace(string_3))
		{
			return null;
		}
		using IDbConnection idbConnection_ = Open(string_2);
		object obj = NPNsnnAl4sS(idbConnection_, null, "SELECT g.group_guid FROM col_group g\r\n                       JOIN col_layer l ON l.group_guid = g.group_guid AND l.layer = @l\r\n                       JOIN " + string_4 + " h ON h.group_guid = g.group_guid AND h.layer = @l\r\n                       WHERE g.mark = @m ORDER BY l.updated_utc DESC LIMIT 1;", "@l", "detailing", "@m", string_3.Trim());
		return (obj != null) ? Convert.ToString(obj) : null;
	}

	public static List<string> YGvsVSOBVij(string string_2, string string_3)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(string_2))
		{
			using (IDbConnection conn = Open(string_2))
			{
				using IDbCommand dbCommand = CreateCommand(conn, null, "SELECT DISTINCT group_guid FROM " + string_3 + ";");
				using IDataReader dataReader = dbCommand.ExecuteReader();
				while (dataReader.Read())
				{
					string text = U5JsnsS2lFQ(dataReader, 0);
					if (!string.IsNullOrEmpty(text))
					{
						list.Add(text);
					}
				}
				return list;
			}
		}
		return list;
	}

	public static List<ColumnConfigRepository.ColumnConfigData> tQ7sVWxx3Ei(string string_2)
	{
		List<ColumnConfigRepository.ColumnConfigData> list = new List<ColumnConfigRepository.ColumnConfigData>();
		if (!string.IsNullOrEmpty(string_2))
		{
			List<string> list2 = YGvsVSOBVij(string_2, "col_header");
			using IDbConnection idbConnection_ = Open(string_2);
			foreach (string item in list2)
			{
				ColumnConfigRepository.ColumnConfigData columnConfigData = YxysVq2atO9(idbConnection_, null, item, "detailing");
				if (columnConfigData != null)
				{
					list.Add(columnConfigData);
				}
			}
			return list;
		}
		return list;
	}

	public static void LLmsV8Z2NmA(string string_2, string string_3, object object_3)
	{
		if (string.IsNullOrEmpty(string_2) || string.IsNullOrEmpty(string_3) || object_3 == null)
		{
			return;
		}
		using IDbConnection dbConnection = Open(string_2);
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		SqliteSchemaHelper.oPpsDBuPRoC(dbConnection, dbTransaction, "col_design", typeof(HtStorageService.SKWoba3hhk9OdlQQaYOD));
		object obj = NPNsnnAl4sS(dbConnection, dbTransaction, "SELECT value FROM meta WHERE key = 'col_design_seq';");
		long num = ((obj != null && long.TryParse(Convert.ToString(obj), out var result)) ? result : 0L) + 1L;
		k1KsnVBky9r(dbConnection, dbTransaction, "INSERT OR REPLACE INTO meta(key, value) VALUES('col_design_seq', @v);", "@v", num.ToString());
		k1KsnVBky9r(dbConnection, dbTransaction, "DELETE FROM col_design WHERE unique_id = @u;", "@u", string_3);
		SqliteSchemaHelper.Insert(dbConnection, dbTransaction, "col_design", new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
		{
			["unique_id"] = string_3,
			["design_seq"] = num,
			["updated_utc"] = DateTime.UtcNow.ToString("o"),
			["updated_by"] = CurrentUser
		}, object_3);
		dbTransaction.Commit();
	}

	public static HtStorageService.SKWoba3hhk9OdlQQaYOD inTsV556ZsU(string string_2, string string_3)
	{
		if (string.IsNullOrEmpty(string_2) || string.IsNullOrEmpty(string_3))
		{
			return null;
		}
		using IDbConnection idbConnection_ = Open(string_2);
		List<(HtStorageService.SKWoba3hhk9OdlQQaYOD, Dictionary<string, object>)> list = SqliteSchemaHelper.o62sDGroFUV<HtStorageService.SKWoba3hhk9OdlQQaYOD>(idbConnection_, null, "col_design", "unique_id = @u", null, new object[2] { "@u", string_3 });
		return (list.Count <= 0) ? null : list[0].Item1;
	}

	public static int TlesVuDtXEq(string string_2, IEnumerable<string> ienumerable_0)
	{
		object obj;
		if (ienumerable_0 != null)
		{
			obj = ienumerable_0.Where((string u) => !string.IsNullOrEmpty(u)).ToList();
			if (obj != null)
			{
				goto IL_0019;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<string>();
		goto IL_0019;
		IL_0019:
		List<string> list = (List<string>)obj;
		if (string.IsNullOrEmpty(string_2) || list.Count == 0)
		{
			return 0;
		}
		int num = 0;
		using IDbConnection idbConnection_ = Open(string_2);
		foreach (string item in list)
		{
			object obj2 = NPNsnnAl4sS(idbConnection_, null, "SELECT design_seq FROM col_design WHERE unique_id = @u;", "@u", item);
			if (obj2 != null)
			{
				num = Math.Max(num, Convert.ToInt32(obj2));
			}
		}
		return num;
	}

	public static void kG1sV1HfNGc(string string_2, string string_3, IEnumerable<ElementId> ienumerable_0)
	{
		if (string.IsNullOrEmpty(string_2) || string.IsNullOrEmpty(string_3) || ienumerable_0 == null)
		{
			return;
		}
		using IDbConnection dbConnection = Open(string_2);
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		k1KsnVBky9r(dbConnection, dbTransaction, "DELETE FROM col_rebar_id WHERE group_guid = @g;", "@g", string_3);
		int num = 0;
		foreach (ElementId item in ienumerable_0)
		{
			if (!(item == null))
			{
				k1KsnVBky9r(dbConnection, dbTransaction, "INSERT INTO col_rebar_id(group_guid, ord, rebar_id) VALUES(@g, @o, @r);", "@g", string_3, "@o", num++, "@r", (long)item.bqynAg4Pog4());
			}
		}
		dbTransaction.Commit();
	}

	public static Action<IDbConnection, IDbTransaction, string, string> q0DsV77YE3J(ColumnConfigRepository.ColumnConfigData columnConfigData_0)
	{
		return (IDbConnection conn, IDbTransaction tx, string g, string layer) =>
		{
			cZ3sVO9OtuK(conn, tx, g, layer, columnConfigData_0);
		};
	}

	public static void cZ3sVO9OtuK(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_3, object object_4, ColumnConfigRepository.ColumnConfigData columnConfigData_0)
	{
		if (columnConfigData_0 == null)
		{
			return;
		}
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "col_header", typeof(ColumnConfigRepository.ColumnConfigData));
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "col_main_rebar", typeof(ColumnConfigRepository.MainRebarConfig));
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "col_stirrup", typeof(ColumnConfigRepository.StirrupConfig));
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "col_struct_stirrup", typeof(ColumnConfigRepository.StructuralStirrupConfig));
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "col_level_boundary", typeof(ColumnConfigRepository.LevelBoundaryConfig));
		SqliteSchemaHelper.Insert(idbConnection_0, idbTransaction_0, "col_header", yNXsVFJ1wIk(object_3, object_4), columnConfigData_0);
		H5esVYLFqQw(idbConnection_0, idbTransaction_0, "col_main_rebar", object_3, object_4, columnConfigData_0.MainRebars);
		H5esVYLFqQw(idbConnection_0, idbTransaction_0, "col_stirrup", object_3, object_4, columnConfigData_0.Stirrups);
		H5esVYLFqQw(idbConnection_0, idbTransaction_0, "col_level_boundary", object_3, object_4, columnConfigData_0.LevelBoundaries);
		List<ColumnConfigRepository.StructuralStirrupConfig> list = columnConfigData_0.StructuralStirrups ?? new List<ColumnConfigRepository.StructuralStirrupConfig>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != null)
			{
				SqliteSchemaHelper.Insert(idbConnection_0, idbTransaction_0, "col_struct_stirrup", yNXsVFJ1wIk(object_3, object_4, ("ord", i)), list[i]);
				IoUsVpFYZaf(idbConnection_0, idbTransaction_0, "col_struct_stirrup_item", object_3, object_4, i, list[i].DefinedPairs);
			}
		}
		List<double> list2 = columnConfigData_0.DowelHookAngles ?? new List<double>();
		for (int j = 0; j < list2.Count; j++)
		{
			k1KsnVBky9r(idbConnection_0, idbTransaction_0, "INSERT INTO col_dowel_angle(group_guid, layer, ord, angle) VALUES(@g, @l, @o, @a);", "@g", object_3, "@l", object_4, "@o", j, "@a", list2[j]);
		}
	}

	public static ColumnConfigRepository.ColumnConfigData YxysVq2atO9(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_3, object object_4)
	{
		List<(ColumnConfigRepository.ColumnConfigData, Dictionary<string, object>)> list = SqliteSchemaHelper.o62sDGroFUV<ColumnConfigRepository.ColumnConfigData>(idbConnection_0, idbTransaction_0, "col_header", "group_guid = @g AND layer = @l", null, new object[4] { "@g", object_3, "@l", object_4 });
		if (list.Count != 0)
		{
			ColumnConfigRepository.ColumnConfigData item = list[0].Item1;
			item.MainRebars = SqliteSchemaHelper.o62sDGroFUV<ColumnConfigRepository.MainRebarConfig>(idbConnection_0, idbTransaction_0, "col_main_rebar", "group_guid = @g AND layer = @l", "ord", new object[4] { "@g", object_3, "@l", object_4 }).Select(((ColumnConfigRepository.MainRebarConfig Item, Dictionary<string, object> Keys) x) => x.Item).ToList();
			item.Stirrups = SqliteSchemaHelper.o62sDGroFUV<ColumnConfigRepository.StirrupConfig>(idbConnection_0, idbTransaction_0, "col_stirrup", "group_guid = @g AND layer = @l", "ord", new object[4] { "@g", object_3, "@l", object_4 }).Select(((ColumnConfigRepository.StirrupConfig Item, Dictionary<string, object> Keys) x) => x.Item).ToList();
			item.LevelBoundaries = SqliteSchemaHelper.o62sDGroFUV<ColumnConfigRepository.LevelBoundaryConfig>(idbConnection_0, idbTransaction_0, "col_level_boundary", "group_guid = @g AND layer = @l", "ord", new object[4] { "@g", object_3, "@l", object_4 }).Select(((ColumnConfigRepository.LevelBoundaryConfig Item, Dictionary<string, object> Keys) x) => x.Item).ToList();
			Dictionary<int, List<int[]>> dictionary = WLPsVtyRqOQ(idbConnection_0, idbTransaction_0, "col_struct_stirrup_item", object_3, object_4);
			item.StructuralStirrups = new List<ColumnConfigRepository.StructuralStirrupConfig>();
			foreach (var item4 in SqliteSchemaHelper.o62sDGroFUV<ColumnConfigRepository.StructuralStirrupConfig>(idbConnection_0, idbTransaction_0, "col_struct_stirrup", "group_guid = @g AND layer = @l", "ord", new object[4] { "@g", object_3, "@l", object_4 }))
			{
				ColumnConfigRepository.StructuralStirrupConfig item2 = item4.Item1;
				Dictionary<string, object> item3 = item4.Item2;
				item2.DefinedPairs = (dictionary.TryGetValue(Convert.ToInt32(item3["ord"]), out var value) ? value : new List<int[]>());
				item.StructuralStirrups.Add(item2);
			}
			item.DowelHookAngles = new List<double>();
			using IDbCommand dbCommand = CreateCommand(idbConnection_0, idbTransaction_0, "SELECT angle FROM col_dowel_angle WHERE group_guid = @g AND layer = @l ORDER BY ord;");
			YGWsVzVoSM5(dbCommand, "@g", object_3);
			YGWsVzVoSM5(dbCommand, "@l", object_4);
			using IDataReader dataReader = dbCommand.ExecuteReader();
			while (dataReader.Read())
			{
				if (!dataReader.IsDBNull(0))
				{
					item.DowelHookAngles.Add(Convert.ToDouble(dataReader.GetValue(0)));
				}
			}
			return item;
		}
		return null;
	}

	public static Action<IDbConnection, IDbTransaction, string, string> ShQsVgTleiS(CircularColumnConfigData circularColumnConfigData_0)
	{
		return (IDbConnection conn, IDbTransaction tx, string g, string layer) =>
		{
			EIksVawLVs7(conn, tx, g, layer, circularColumnConfigData_0);
		};
	}

	public static void EIksVawLVs7(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_3, object object_4, CircularColumnConfigData circularColumnConfigData_0)
	{
		if (circularColumnConfigData_0 == null)
		{
			return;
		}
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "ccol_header", typeof(CircularColumnConfigData));
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "ccol_main_rebar", typeof(CircularMainRebarConfig));
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "ccol_stirrup", typeof(CircularStirrupConfig));
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "ccol_struct_stirrup", typeof(CircularStructuralStirrupConfig));
		SqliteSchemaHelper.Insert(idbConnection_0, idbTransaction_0, "ccol_header", yNXsVFJ1wIk(object_3, object_4), circularColumnConfigData_0);
		H5esVYLFqQw(idbConnection_0, idbTransaction_0, "ccol_main_rebar", object_3, object_4, circularColumnConfigData_0.MainRebars);
		H5esVYLFqQw(idbConnection_0, idbTransaction_0, "ccol_stirrup", object_3, object_4, circularColumnConfigData_0.Stirrups);
		List<CircularStructuralStirrupConfig> list = circularColumnConfigData_0.StructuralStirrups ?? new List<CircularStructuralStirrupConfig>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != null)
			{
				SqliteSchemaHelper.Insert(idbConnection_0, idbTransaction_0, "ccol_struct_stirrup", yNXsVFJ1wIk(object_3, object_4, ("ord", i)), list[i]);
				IoUsVpFYZaf(idbConnection_0, idbTransaction_0, "ccol_struct_stirrup_item", object_3, object_4, i, list[i].DefinedPairs);
			}
		}
	}

	public static CircularColumnConfigData WDTsVK43oN2(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_3, object object_4)
	{
		List<(CircularColumnConfigData, Dictionary<string, object>)> list = SqliteSchemaHelper.o62sDGroFUV<CircularColumnConfigData>(idbConnection_0, idbTransaction_0, "ccol_header", "group_guid = @g AND layer = @l", null, new object[4] { "@g", object_3, "@l", object_4 });
		if (list.Count == 0)
		{
			return null;
		}
		CircularColumnConfigData item = list[0].Item1;
		item.MainRebars = SqliteSchemaHelper.o62sDGroFUV<CircularMainRebarConfig>(idbConnection_0, idbTransaction_0, "ccol_main_rebar", "group_guid = @g AND layer = @l", "ord", new object[4] { "@g", object_3, "@l", object_4 }).Select(((CircularMainRebarConfig Item, Dictionary<string, object> Keys) x) => x.Item).ToList();
		item.Stirrups = SqliteSchemaHelper.o62sDGroFUV<CircularStirrupConfig>(idbConnection_0, idbTransaction_0, "ccol_stirrup", "group_guid = @g AND layer = @l", "ord", new object[4] { "@g", object_3, "@l", object_4 }).Select(((CircularStirrupConfig Item, Dictionary<string, object> Keys) x) => x.Item).ToList();
		Dictionary<int, List<int[]>> dictionary = WLPsVtyRqOQ(idbConnection_0, idbTransaction_0, "ccol_struct_stirrup_item", object_3, object_4);
		item.StructuralStirrups = new List<CircularStructuralStirrupConfig>();
		foreach (var item4 in SqliteSchemaHelper.o62sDGroFUV<CircularStructuralStirrupConfig>(idbConnection_0, idbTransaction_0, "ccol_struct_stirrup", "group_guid = @g AND layer = @l", "ord", new object[4] { "@g", object_3, "@l", object_4 }))
		{
			CircularStructuralStirrupConfig item2 = item4.Item1;
			Dictionary<string, object> item3 = item4.Item2;
			item2.DefinedPairs = (dictionary.TryGetValue(Convert.ToInt32(item3["ord"]), out var value) ? value : new List<int[]>());
			item.StructuralStirrups.Add(item2);
		}
		return item;
	}

	private static string sWisVELlxC2(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, IReadOnlyList<string> ireadOnlyList_0, object object_3, object object_4, object object_5, object object_6)
	{
		string text = Y1hsV4UlpZt(idbConnection_0, idbTransaction_0, ireadOnlyList_0);
		if (!string.IsNullOrEmpty(text))
		{
			k1KsnVBky9r(idbConnection_0, idbTransaction_0, "\r\n                    UPDATE col_group SET\r\n                        mark = CASE WHEN @m <> '' THEN @m ELSE mark END,\r\n                        level_name = CASE WHEN @lv <> '' THEN @lv ELSE level_name END,\r\n                        doc_title = CASE WHEN @doc <> '' THEN @doc ELSE doc_title END,\r\n                        updated_utc = @now\r\n                    WHERE group_guid = @g;", "@g", text, "@m", object_3 ?? "", "@lv", object_4 ?? "", "@doc", object_5 ?? "", "@now", object_6);
		}
		else
		{
			text = Guid.NewGuid().ToString("D");
			k1KsnVBky9r(idbConnection_0, idbTransaction_0, "\r\n                    INSERT INTO col_group(group_guid, mark, level_name, doc_title, created_utc, updated_utc)\r\n                    VALUES(@g, @m, @lv, @doc, @now, @now);", "@g", text, "@m", object_3 ?? "", "@lv", object_4 ?? "", "@doc", object_5 ?? "", "@now", object_6);
		}
		k1KsnVBky9r(idbConnection_0, idbTransaction_0, "DELETE FROM col_member WHERE group_guid = @g;", "@g", text);
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			string text2 = ireadOnlyList_0[i];
			if (!string.IsNullOrWhiteSpace(text2))
			{
				k1KsnVBky9r(idbConnection_0, idbTransaction_0, "\r\n                    INSERT OR REPLACE INTO col_member(unique_id, group_guid, order_index, mark)\r\n                    VALUES(@u, @g, @ord, @m);", "@u", text2, "@g", text, "@ord", i, "@m", object_3 ?? "");
			}
		}
		return text;
	}

	private static string Y1hsV4UlpZt(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, IReadOnlyList<string> ireadOnlyList_0)
	{
		foreach (string item in ireadOnlyList_0)
		{
			if (!string.IsNullOrWhiteSpace(item))
			{
				object obj = NPNsnnAl4sS(idbConnection_0, idbTransaction_0, "SELECT group_guid FROM col_member WHERE unique_id = @u LIMIT 1;", "@u", item);
				if (obj != null)
				{
					return Convert.ToString(obj);
				}
			}
		}
		return null;
	}

	private static ColumnDetailingRecord m6ysVow0UGX(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_2)
	{
		string mark = Convert.ToString(NPNsnnAl4sS(idbConnection_0, idbTransaction_0, "SELECT mark FROM col_group WHERE group_guid = @g;", "@g", string_2)) ?? "";
		ColumnLayerHeader columnLayerHeader2 = oissVkymwyJ(idbConnection_0, idbTransaction_0, string_2, "detailing");
		if (columnLayerHeader2 != null)
		{
			return new ColumnDetailingRecord
			{
				GroupGuid = string_2,
				Mark = mark,
				Detailing = columnLayerHeader2
			};
		}
		return null;
	}

	private static ColumnLayerHeader oissVkymwyJ(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_2, string string_3)
	{
		using IDbCommand dbCommand = CreateCommand(idbConnection_0, idbTransaction_0, "\r\n                SELECT rev, based_on_design_rev, source, updated_utc, updated_by\r\n                FROM col_layer WHERE group_guid = @g AND layer = @l;");
		YGWsVzVoSM5(dbCommand, "@g", string_2);
		YGWsVzVoSM5(dbCommand, "@l", string_3);
		using IDataReader dataReader = dbCommand.ExecuteReader();
		if (!dataReader.Read())
		{
			return null;
		}
		return new ColumnLayerHeader
		{
			GroupGuid = string_2,
			Layer = string_3,
			Rev = h4ZsnHPsNq7(dataReader, 0),
			BasedOnDesignRev = h4ZsnHPsNq7(dataReader, 1),
			Source = U5JsnsS2lFQ(dataReader, 2),
			UpdatedUtc = U5JsnsS2lFQ(dataReader, 3),
			UpdatedBy = U5JsnsS2lFQ(dataReader, 4)
		};
	}

	public static void R4BsVAJtqYb(string string_2)
	{
		if (!(string_2 == WTOsnloyLIo) || (DateTime.Now - ej6snMKy2QJ).TotalSeconds >= 60.0)
		{
			WTOsnloyLIo = string_2;
			ej6snMKy2QJ = DateTime.Now;
			try
			{
				MessageBox.Show(string_2, "Luu cau hinh cot", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			catch
			{
			}
		}
	}

	private static Dictionary<string, object> yNXsVFJ1wIk(object object_3, object object_4, params (string, object)[] extra)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
		{
			["group_guid"] = object_3,
			["layer"] = object_4
		};
		for (int i = 0; i < extra.Length; i++)
		{
			(string, object) tuple = extra[i];
			string item = tuple.Item1;
			object item2 = tuple.Item2;
			dictionary[item] = item2;
		}
		return dictionary;
	}

	private static void H5esVYLFqQw<T>(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_2, object object_3, object object_4, List<T> list_0)
	{
		if (list_0 == null)
		{
			return;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list_0[i] != null)
			{
				SqliteSchemaHelper.Insert(idbConnection_0, idbTransaction_0, string_2, yNXsVFJ1wIk(object_3, object_4, ("ord", i)), list_0[i]);
			}
		}
	}

	private static void IoUsVpFYZaf(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_2, object object_3, object object_4, int int_0, List<int[]> list_0)
	{
		if (list_0 == null)
		{
			return;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			int[] array = list_0[i];
			if (array != null)
			{
				for (int j = 0; j < array.Length; j++)
				{
					k1KsnVBky9r(idbConnection_0, idbTransaction_0, "INSERT INTO " + string_2 + "(group_guid, layer, stirrup_ord, pair_ord, idx, value) VALUES(@g, @l, @s, @p, @k, @v);", "@g", object_3, "@l", object_4, "@s", int_0, "@p", i, "@k", j, "@v", array[j]);
				}
			}
		}
	}

	private static Dictionary<int, List<int[]>> WLPsVtyRqOQ(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_2, object object_3, object object_4)
	{
		List<(int, int, int, int)> list = new List<(int, int, int, int)>();
		using (IDbCommand dbCommand = CreateCommand(idbConnection_0, idbTransaction_0, "SELECT stirrup_ord, pair_ord, idx, value FROM " + string_2 + " WHERE group_guid = @g AND layer = @l;"))
		{
			YGWsVzVoSM5(dbCommand, "@g", object_3);
			YGWsVzVoSM5(dbCommand, "@l", object_4);
			using IDataReader dataReader = dbCommand.ExecuteReader();
			while (dataReader.Read())
			{
				list.Add((h4ZsnHPsNq7(dataReader, 0), h4ZsnHPsNq7(dataReader, 1), h4ZsnHPsNq7(dataReader, 2), h4ZsnHPsNq7(dataReader, 3)));
			}
		}
		return list.GroupBy(((int S, int P, int K, int V) x) => x.S).ToDictionary((IGrouping<int, (int S, int P, int K, int V)> gs) => gs.Key, (IGrouping<int, (int S, int P, int K, int V)> gs) => (from x in gs
			group x by x.P into gp
			orderby gp.Key
			select (from x in gp
				orderby x.K
				select x.V).ToArray()).ToList());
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

	public static void YGWsVzVoSM5(IDbCommand idbCommand_0, string string_2, object object_3)
	{
		IDbDataParameter dbDataParameter = idbCommand_0.CreateParameter();
		dbDataParameter.ParameterName = string_2;
		dbDataParameter.Value = object_3 ?? DBNull.Value;
		idbCommand_0.Parameters.Add(dbDataParameter);
	}

	public static int k1KsnVBky9r(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_2, params object[] nameValuePairs)
	{
		using IDbCommand dbCommand = CreateCommand(idbConnection_0, idbTransaction_0, string_2);
		for (int i = 0; i + 1 < nameValuePairs.Length; i += 2)
		{
			YGWsVzVoSM5(dbCommand, (string)nameValuePairs[i], nameValuePairs[i + 1]);
		}
		return dbCommand.ExecuteNonQuery();
	}

	public static object NPNsnnAl4sS(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_2, params object[] nameValuePairs)
	{
		using IDbCommand dbCommand = CreateCommand(idbConnection_0, idbTransaction_0, string_2);
		for (int i = 0; i + 1 < nameValuePairs.Length; i += 2)
		{
			YGWsVzVoSM5(dbCommand, (string)nameValuePairs[i], nameValuePairs[i + 1]);
		}
		object obj = dbCommand.ExecuteScalar();
		return (obj != DBNull.Value) ? obj : null;
	}

	public static string U5JsnsS2lFQ(IDataRecord idataRecord_0, int int_0)
	{
		if (idataRecord_0.IsDBNull(int_0))
		{
			return null;
		}
		return Convert.ToString(idataRecord_0.GetValue(int_0));
	}

	public static int h4ZsnHPsNq7(IDataRecord idataRecord_0, int int_0)
	{
		if (!idataRecord_0.IsDBNull(int_0))
		{
			return Convert.ToInt32(idataRecord_0.GetValue(int_0));
		}
		return 0;
	}

	static ColumnDetailingDatabase()
	{
		GiIsnUt6JN3 = new string[12]
		{
			"col_header", "col_main_rebar", "col_stirrup", "col_struct_stirrup", "col_struct_stirrup_item", "col_level_boundary", "col_dowel_angle", "ccol_header", "ccol_main_rebar", "ccol_stirrup",
			"ccol_struct_stirrup", "ccol_struct_stirrup_item"
		};
		EN3snLu3ulf = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		VyesnCOmVbC = new object();
		yCtsniAWRy1 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		w3Xsneix0yl = new object();
		ej6snMKy2QJ = DateTime.MinValue;
	}

	internal static bool M4Rcq1wsgNGyrApjZfmX()
	{
		return FC12ZywsqhQaKxicJNDQ == null;
	}
}
