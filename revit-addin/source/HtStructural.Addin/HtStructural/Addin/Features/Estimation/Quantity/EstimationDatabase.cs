#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Autodesk.Revit.DB;
using Microsoft.Data.Sqlite;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public static class EstimationDatabase
{
	private static object C5rsYXwLLfnpcshTQGDM;

	private static string PBKsi5vesoo(string string_0)
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Estimation");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string text2 = string.Join("_", string_0.Split(Path.GetInvalidFileNameChars()));
		return Path.Combine(text, text2 + ".db");
	}

	private static string BYosiuDw4hL()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Estimation");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "WorkItemCodes.db");
	}

	public static void tHqsi1rXP9j(string string_0)
	{
		string text = PBKsi5vesoo(string_0);
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		rSesiOCVtF0(sqliteConnection);
		CeusiqmkkuN(sqliteConnection);
	}

	public static void yDjsi7QTSel()
	{
		string text = BYosiuDw4hL();
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		YkwsigrAaLv(sqliteConnection);
	}

	private static void rSesiOCVtF0(SqliteConnection sqliteConnection_0)
	{
		string[] array = new string[4] { "CREATE TABLE IF NOT EXISTS categories (\r\n                    id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                    name TEXT NOT NULL,\r\n                    [order] INTEGER NOT NULL DEFAULT 0\r\n                )", "CREATE TABLE IF NOT EXISTS work_items (\r\n                    id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                    category_id INTEGER NOT NULL,\r\n                    work_code_id INTEGER,\r\n                    name TEXT NOT NULL,\r\n                    unit TEXT,\r\n                    FOREIGN KEY (category_id) REFERENCES categories(id)\r\n                )", "CREATE TABLE IF NOT EXISTS components (\r\n                    id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                    work_item_id INTEGER NOT NULL,\r\n                    work_code_id INTEGER,\r\n                    element_id INTEGER NOT NULL,\r\n                    quantity INTEGER NOT NULL DEFAULT 1,\r\n                    dimensions TEXT,\r\n                    per_part REAL NOT NULL DEFAULT 0,\r\n                    volume REAL NOT NULL DEFAULT 0,\r\n                    mark TEXT,\r\n                    FOREIGN KEY (work_item_id) REFERENCES work_items(id)\r\n                )", "CREATE TABLE IF NOT EXISTS projects (\r\n                    id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                    name TEXT NOT NULL,\r\n                    revit_file_path TEXT,\r\n                    created_date TEXT NOT NULL,\r\n                    last_modified_date TEXT\r\n                )" };
		for (int i = 0; i < array.Length; i++)
		{
			using SqliteCommand sqliteCommand = new SqliteCommand(array[i], sqliteConnection_0);
			sqliteCommand.ExecuteNonQuery();
		}
		try
		{
			using SqliteCommand sqliteCommand2 = new SqliteCommand("PRAGMA table_info(components)", sqliteConnection_0);
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			using (SqliteDataReader sqliteDataReader = sqliteCommand2.ExecuteReader())
			{
				while (sqliteDataReader.Read())
				{
					string item = sqliteDataReader.GetString(1);
					hashSet.Add(item);
				}
			}
			if (!hashSet.Contains("mark"))
			{
				using SqliteCommand sqliteCommand3 = new SqliteCommand("ALTER TABLE components ADD COLUMN mark TEXT", sqliteConnection_0);
				sqliteCommand3.ExecuteNonQuery();
			}
			if (!hashSet.Contains("work_code_id"))
			{
				using (SqliteCommand sqliteCommand4 = new SqliteCommand("ALTER TABLE components ADD COLUMN work_code_id INTEGER", sqliteConnection_0))
				{
					sqliteCommand4.ExecuteNonQuery();
					return;
				}
			}
		}
		catch
		{
		}
	}

	private static void CeusiqmkkuN(SqliteConnection sqliteConnection_0)
	{
		try
		{
			bool flag = false;
			using (SqliteCommand sqliteCommand = new SqliteCommand("PRAGMA foreign_key_list(work_items)", sqliteConnection_0))
			{
				using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
				while (sqliteDataReader.Read())
				{
					if (sqliteDataReader["table"].ToString() == "work_item_codes")
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			Trace.WriteLine("[Estimation] Migrating database to remove cross-database foreign keys...");
			using (SqliteCommand sqliteCommand2 = new SqliteCommand("PRAGMA foreign_keys = OFF", sqliteConnection_0))
			{
				sqliteCommand2.ExecuteNonQuery();
			}
			string[] array = new string[4] { "CREATE TABLE work_items_new (id INTEGER PRIMARY KEY AUTOINCREMENT, category_id INTEGER NOT NULL, work_code_id INTEGER, name TEXT NOT NULL, unit TEXT, FOREIGN KEY (category_id) REFERENCES categories(id))", "INSERT INTO work_items_new SELECT id, category_id, work_code_id, name, unit FROM work_items", "DROP TABLE work_items", "ALTER TABLE work_items_new RENAME TO work_items" };
			for (int i = 0; i < array.Length; i++)
			{
				using SqliteCommand sqliteCommand3 = new SqliteCommand(array[i], sqliteConnection_0);
				sqliteCommand3.ExecuteNonQuery();
			}
			array = new string[4] { "CREATE TABLE components_new (id INTEGER PRIMARY KEY AUTOINCREMENT, work_item_id INTEGER NOT NULL, work_code_id INTEGER, element_id INTEGER NOT NULL, quantity INTEGER NOT NULL DEFAULT 1, dimensions TEXT, per_part REAL NOT NULL DEFAULT 0, volume REAL NOT NULL DEFAULT 0, mark TEXT, FOREIGN KEY (work_item_id) REFERENCES work_items(id))", "INSERT INTO components_new SELECT id, work_item_id, work_code_id, element_id, quantity, dimensions, per_part, volume, mark FROM components", "DROP TABLE components", "ALTER TABLE components_new RENAME TO components" };
			for (int i = 0; i < array.Length; i++)
			{
				using SqliteCommand sqliteCommand4 = new SqliteCommand(array[i], sqliteConnection_0);
				sqliteCommand4.ExecuteNonQuery();
			}
			using (SqliteCommand sqliteCommand5 = new SqliteCommand("PRAGMA foreign_keys = ON", sqliteConnection_0))
			{
				sqliteCommand5.ExecuteNonQuery();
			}
			Trace.WriteLine("[Estimation] Database migration completed successfully.");
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[Estimation] Database migration failed: " + ex.Message);
		}
	}

	private static void YkwsigrAaLv(SqliteConnection sqliteConnection_0)
	{
		using SqliteCommand sqliteCommand = new SqliteCommand("CREATE TABLE IF NOT EXISTS work_item_codes (\r\n                id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                code TEXT NOT NULL UNIQUE,\r\n                name TEXT NOT NULL,\r\n                unit TEXT NOT NULL,\r\n                description TEXT\r\n            )", sqliteConnection_0);
		sqliteCommand.ExecuteNonQuery();
	}

	public static List<EstimationCategory> mkMsia3UIOe(string string_0)
	{
		string text = PBKsi5vesoo(string_0);
		List<EstimationCategory> list = new List<EstimationCategory>();
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("SELECT id, name, [order] FROM categories ORDER BY [order], name", sqliteConnection);
		using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
		while (sqliteDataReader.Read())
		{
			list.Add(new EstimationCategory
			{
				Id = sqliteDataReader.GetInt32(0),
				Name = sqliteDataReader.GetString(1),
				Order = sqliteDataReader.GetInt32(2)
			});
		}
		return list;
	}

	public static int iBvsiK60n2a(string string_0, EstimationCategory estimationCategory_0)
	{
		string text = PBKsi5vesoo(string_0);
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("INSERT INTO categories (name, [order]) VALUES (@name, @order); SELECT last_insert_rowid();", sqliteConnection);
		sqliteCommand.Parameters.AddWithValue("@name", estimationCategory_0.Name);
		sqliteCommand.Parameters.AddWithValue("@order", estimationCategory_0.Order);
		return Convert.ToInt32(sqliteCommand.ExecuteScalar());
	}

	public static void wbqsiEqppLy(string string_0, EstimationCategory estimationCategory_0)
	{
		string text = PBKsi5vesoo(string_0);
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("UPDATE categories SET name = @name, [order] = @order WHERE id = @id", sqliteConnection);
		sqliteCommand.Parameters.AddWithValue("@id", estimationCategory_0.Id);
		sqliteCommand.Parameters.AddWithValue("@name", estimationCategory_0.Name);
		sqliteCommand.Parameters.AddWithValue("@order", estimationCategory_0.Order);
		sqliteCommand.ExecuteNonQuery();
	}

	public static void gbTsi4L7FdF(string string_0, int int_0)
	{
		string text = PBKsi5vesoo(string_0);
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using (SqliteCommand sqliteCommand = new SqliteCommand("DELETE FROM components \r\n                            WHERE work_item_id IN (SELECT id FROM work_items WHERE category_id = @categoryId)", sqliteConnection))
		{
			sqliteCommand.Parameters.AddWithValue("@categoryId", int_0);
			sqliteCommand.ExecuteNonQuery();
		}
		using (SqliteCommand sqliteCommand2 = new SqliteCommand("DELETE FROM work_items WHERE category_id = @categoryId", sqliteConnection))
		{
			sqliteCommand2.Parameters.AddWithValue("@categoryId", int_0);
			sqliteCommand2.ExecuteNonQuery();
		}
		using SqliteCommand sqliteCommand3 = new SqliteCommand("DELETE FROM categories WHERE id = @id", sqliteConnection);
		sqliteCommand3.Parameters.AddWithValue("@id", int_0);
		sqliteCommand3.ExecuteNonQuery();
	}

	public static List<EstimationWorkItem> QvZsiouqGfm(string string_0, int? nullable_0 = null)
	{
		string text = PBKsi5vesoo(string_0);
		List<EstimationWorkItem> list = new List<EstimationWorkItem>();
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand((!nullable_0.HasValue) ? "SELECT id, category_id, work_code_id, name, unit FROM work_items" : "SELECT id, category_id, work_code_id, name, unit FROM work_items WHERE category_id = @categoryId", sqliteConnection);
		if (nullable_0.HasValue)
		{
			sqliteCommand.Parameters.AddWithValue("@categoryId", nullable_0.Value);
		}
		using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
		while (sqliteDataReader.Read())
		{
			EstimationWorkItem estimationWorkItem2 = new EstimationWorkItem
			{
				Id = sqliteDataReader.GetInt32(0),
				CategoryId = sqliteDataReader.GetInt32(1),
				WorkCodeId = ((!sqliteDataReader.IsDBNull(2)) ? new int?(sqliteDataReader.GetInt32(2)) : ((int?)null)),
				Name = sqliteDataReader.GetString(3),
				Unit = ((!sqliteDataReader.IsDBNull(4)) ? sqliteDataReader.GetString(4) : string.Empty)
			};
			if (estimationWorkItem2.WorkCodeId.HasValue)
			{
				WorkCode workCode = lPtseVaEfPW(estimationWorkItem2.WorkCodeId.Value);
				if (workCode != null)
				{
					estimationWorkItem2.WorkCode = workCode.Code;
					estimationWorkItem2.WorkCodeName = workCode.Name;
				}
			}
			list.Add(estimationWorkItem2);
		}
		return list;
	}

	public static int yf9sikB8WmU(string string_0, EstimationWorkItem estimationWorkItem_0)
	{
		string text = PBKsi5vesoo(string_0);
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("INSERT INTO work_items (category_id, work_code_id, name, unit) VALUES (@categoryId, @workCodeId, @name, @unit); SELECT last_insert_rowid();", sqliteConnection);
		sqliteCommand.Parameters.AddWithValue("@categoryId", estimationWorkItem_0.CategoryId);
		sqliteCommand.Parameters.AddWithValue("@workCodeId", estimationWorkItem_0.WorkCodeId.HasValue ? ((object)estimationWorkItem_0.WorkCodeId.Value) : DBNull.Value);
		sqliteCommand.Parameters.AddWithValue("@name", estimationWorkItem_0.Name);
		sqliteCommand.Parameters.AddWithValue("@unit", estimationWorkItem_0.Unit ?? string.Empty);
		return Convert.ToInt32(sqliteCommand.ExecuteScalar());
	}

	public static void ekAsiAdnTFJ(string string_0, EstimationWorkItem estimationWorkItem_0)
	{
		string text = PBKsi5vesoo(string_0);
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("UPDATE work_items SET category_id = @categoryId, work_code_id = @workCodeId, name = @name, unit = @unit WHERE id = @id", sqliteConnection);
		sqliteCommand.Parameters.AddWithValue("@id", estimationWorkItem_0.Id);
		sqliteCommand.Parameters.AddWithValue("@categoryId", estimationWorkItem_0.CategoryId);
		sqliteCommand.Parameters.AddWithValue("@workCodeId", (!estimationWorkItem_0.WorkCodeId.HasValue) ? DBNull.Value : ((object)estimationWorkItem_0.WorkCodeId.Value));
		sqliteCommand.Parameters.AddWithValue("@name", estimationWorkItem_0.Name);
		sqliteCommand.Parameters.AddWithValue("@unit", estimationWorkItem_0.Unit ?? string.Empty);
		sqliteCommand.ExecuteNonQuery();
	}

	public static void IrksiFtveT6(string string_0, int int_0)
	{
		string text = PBKsi5vesoo(string_0);
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using (SqliteCommand sqliteCommand = new SqliteCommand("DELETE FROM components WHERE work_item_id = @workItemId", sqliteConnection))
		{
			sqliteCommand.Parameters.AddWithValue("@workItemId", int_0);
			sqliteCommand.ExecuteNonQuery();
		}
		using SqliteCommand sqliteCommand2 = new SqliteCommand("DELETE FROM work_items WHERE id = @id", sqliteConnection);
		sqliteCommand2.Parameters.AddWithValue("@id", int_0);
		sqliteCommand2.ExecuteNonQuery();
	}

	public static List<EstimationComponent> mI0siYuSifw(string string_0, int int_0)
	{
		string text = PBKsi5vesoo(string_0);
		List<EstimationComponent> list = new List<EstimationComponent>();
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("SELECT id, work_item_id, work_code_id, element_id, quantity, dimensions, per_part, volume, mark FROM components WHERE work_item_id = @workItemId", sqliteConnection);
		sqliteCommand.Parameters.AddWithValue("@workItemId", int_0);
		using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
		while (sqliteDataReader.Read())
		{
			list.Add(new EstimationComponent
			{
				Id = sqliteDataReader.GetInt32(0),
				WorkItemId = sqliteDataReader.GetInt32(1),
				WorkCodeId = ((!sqliteDataReader.IsDBNull(2)) ? new int?(sqliteDataReader.GetInt32(2)) : ((int?)null)),
				ElementId = new ElementId(sqliteDataReader.GetInt32(3)),
				Quantity = sqliteDataReader.GetInt32(4),
				Dimensions = ((!sqliteDataReader.IsDBNull(5)) ? sqliteDataReader.GetString(5) : string.Empty),
				PerPart = sqliteDataReader.GetDouble(6),
				Volume = sqliteDataReader.GetDouble(7),
				Mark = ((!sqliteDataReader.IsDBNull(8)) ? sqliteDataReader.GetString(8) : string.Empty)
			});
		}
		return list;
	}

	public static int TPKsidK2drr(string string_0, EstimationComponent estimationComponent_0)
	{
		string text = PBKsi5vesoo(string_0);
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("INSERT INTO components (work_item_id, work_code_id, element_id, quantity, dimensions, per_part, volume, mark) VALUES (@workItemId, @workCodeId, @elementId, @quantity, @dimensions, @perPart, @volume, @mark); SELECT last_insert_rowid();", sqliteConnection);
		sqliteCommand.Parameters.AddWithValue("@workItemId", estimationComponent_0.WorkItemId);
		sqliteCommand.Parameters.AddWithValue("@workCodeId", (!estimationComponent_0.WorkCodeId.HasValue) ? DBNull.Value : ((object)estimationComponent_0.WorkCodeId.Value));
		sqliteCommand.Parameters.AddWithValue("@elementId", estimationComponent_0.ElementId.bqynAg4Pog4());
		sqliteCommand.Parameters.AddWithValue("@quantity", estimationComponent_0.Quantity);
		sqliteCommand.Parameters.AddWithValue("@dimensions", estimationComponent_0.Dimensions ?? string.Empty);
		sqliteCommand.Parameters.AddWithValue("@perPart", estimationComponent_0.PerPart);
		sqliteCommand.Parameters.AddWithValue("@volume", estimationComponent_0.Volume);
		sqliteCommand.Parameters.AddWithValue("@mark", estimationComponent_0.Mark ?? string.Empty);
		return Convert.ToInt32(sqliteCommand.ExecuteScalar());
	}

	public static void fLosipxnigM(string string_0, EstimationComponent estimationComponent_0)
	{
		string text = PBKsi5vesoo(string_0);
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("UPDATE components SET work_code_id = @workCodeId, quantity = @quantity, dimensions = @dimensions, per_part = @perPart, volume = @volume, mark = @mark WHERE id = @id", sqliteConnection);
		sqliteCommand.Parameters.AddWithValue("@id", estimationComponent_0.Id);
		sqliteCommand.Parameters.AddWithValue("@workCodeId", estimationComponent_0.WorkCodeId.HasValue ? ((object)estimationComponent_0.WorkCodeId.Value) : DBNull.Value);
		sqliteCommand.Parameters.AddWithValue("@quantity", estimationComponent_0.Quantity);
		sqliteCommand.Parameters.AddWithValue("@dimensions", estimationComponent_0.Dimensions ?? string.Empty);
		sqliteCommand.Parameters.AddWithValue("@perPart", estimationComponent_0.PerPart);
		sqliteCommand.Parameters.AddWithValue("@volume", estimationComponent_0.Volume);
		sqliteCommand.Parameters.AddWithValue("@mark", estimationComponent_0.Mark ?? string.Empty);
		sqliteCommand.ExecuteNonQuery();
	}

	public static void HRKsitd4YQR(string string_0, int int_0)
	{
		string text = PBKsi5vesoo(string_0);
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("DELETE FROM components WHERE id = @id", sqliteConnection);
		sqliteCommand.Parameters.AddWithValue("@id", int_0);
		sqliteCommand.ExecuteNonQuery();
	}

	public static List<WorkCode> YbWsizflX9V()
	{
		string text = BYosiuDw4hL();
		List<WorkCode> list = new List<WorkCode>();
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("SELECT id, code, name, unit, description FROM work_item_codes ORDER BY code", sqliteConnection);
		using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
		while (sqliteDataReader.Read())
		{
			list.Add(new WorkCode
			{
				Id = sqliteDataReader.GetInt32(0),
				Code = sqliteDataReader.GetString(1),
				Name = sqliteDataReader.GetString(2),
				Unit = sqliteDataReader.GetString(3),
				Description = ((!sqliteDataReader.IsDBNull(4)) ? sqliteDataReader.GetString(4) : string.Empty)
			});
		}
		return list;
	}

	public static WorkCode lPtseVaEfPW(int int_0)
	{
		string text = BYosiuDw4hL();
		using (SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text))
		{
			sqliteConnection.Open();
			using SqliteCommand sqliteCommand = new SqliteCommand("SELECT id, code, name, unit, description FROM work_item_codes WHERE id = @id", sqliteConnection);
			sqliteCommand.Parameters.AddWithValue("@id", int_0);
			using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
			if (sqliteDataReader.Read())
			{
				return new WorkCode
				{
					Id = sqliteDataReader.GetInt32(0),
					Code = sqliteDataReader.GetString(1),
					Name = sqliteDataReader.GetString(2),
					Unit = sqliteDataReader.GetString(3),
					Description = (sqliteDataReader.IsDBNull(4) ? string.Empty : sqliteDataReader.GetString(4))
				};
			}
		}
		return null;
	}

	public static int? GKpsenYwlfT(object object_1, object object_2, object object_3)
	{
		string text = BYosiuDw4hL();
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using (SqliteCommand sqliteCommand = new SqliteCommand("SELECT id FROM work_item_codes WHERE code = @code", sqliteConnection))
		{
			sqliteCommand.Parameters.AddWithValue("@code", object_1);
			object obj = sqliteCommand.ExecuteScalar();
			if (obj != null && obj != DBNull.Value)
			{
				return Convert.ToInt32(obj);
			}
		}
		using SqliteCommand sqliteCommand2 = new SqliteCommand("INSERT INTO work_item_codes (code, name, unit, description) VALUES (@code, @name, @unit, @description); SELECT last_insert_rowid();", sqliteConnection);
		sqliteCommand2.Parameters.AddWithValue("@code", object_1);
		sqliteCommand2.Parameters.AddWithValue("@name", object_2);
		sqliteCommand2.Parameters.AddWithValue("@unit", object_3 ?? string.Empty);
		sqliteCommand2.Parameters.AddWithValue("@description", string.Empty);
		return Convert.ToInt32(sqliteCommand2.ExecuteScalar());
	}

	public static int TuVsesyAre4(WorkCode workCode_0)
	{
		string text = BYosiuDw4hL();
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("INSERT INTO work_item_codes (code, name, unit, description) VALUES (@code, @name, @unit, @description); SELECT last_insert_rowid();", sqliteConnection);
		sqliteCommand.Parameters.AddWithValue("@code", workCode_0.Code);
		sqliteCommand.Parameters.AddWithValue("@name", workCode_0.Name);
		sqliteCommand.Parameters.AddWithValue("@unit", workCode_0.Unit);
		sqliteCommand.Parameters.AddWithValue("@description", workCode_0.Description ?? string.Empty);
		return Convert.ToInt32(sqliteCommand.ExecuteScalar());
	}

	internal static bool fabuRuwLCWvPwXCtXg8V()
	{
		return C5rsYXwLLfnpcshTQGDM == null;
	}
}
