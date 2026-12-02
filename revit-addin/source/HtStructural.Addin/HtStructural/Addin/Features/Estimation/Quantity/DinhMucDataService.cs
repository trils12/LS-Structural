using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Microsoft.Data.Sqlite;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public class DinhMucDataService
{
	private static readonly Lazy<DinhMucDataService> rdSsiw7xa3i;

	private readonly ObservableCollection<DinhMucItem> RUasiQw5J93 = new ObservableCollection<DinhMucItem>();

	private readonly Dictionary<string, DinhMucItem> afisi6F9ik2 = new Dictionary<string, DinhMucItem>(StringComparer.OrdinalIgnoreCase);

	private readonly List<string> KVxsireNejL = new List<string>();

	private readonly string NS2siX1fuBR;

	private readonly string rtAsi0PqOkr;

	private readonly string xyqsi2vmbjM;

	private readonly string METsifF6OBm;

	private readonly string[] gPSsiI3Nqh1;

	private readonly string LAlsiyAK9AX;

	[CompilerGenerated]
	private string zqjsiSRlxkK = "Chưa tải";

	private static object oj6FSxwLseb7t6dAmA0n;

	public static DinhMucDataService Instance => rdSsiw7xa3i.Value;

	public IEnumerable<DinhMucItem> AllItems => RUasiQw5J93;

	public IReadOnlyDictionary<string, DinhMucItem> ItemsByCode => afisi6F9ik2;

	public IEnumerable<string> LoadedCsvFiles => KVxsireNejL;

	public string Status
	{
		[CompilerGenerated]
		get
		{
			return zqjsiSRlxkK;
		}
		[CompilerGenerated]
		private set
		{
			zqjsiSRlxkK = value;
		}
	}

	public string DatabasePath => xyqsi2vmbjM;

	private DinhMucDataService()
	{
		NS2siX1fuBR = Path.Combine(Path.GetTempPath(), "HtStructural_DinhMucDataService.log");
		rtAsi0PqOkr = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HT-Structural", "ConstructionCodes");
		xyqsi2vmbjM = Path.Combine(rtAsi0PqOkr, "DinhMuc.db");
		Directory.CreateDirectory(rtAsi0PqOkr);
		if (!File.Exists(xyqsi2vmbjM))
		{
			try
			{
				string directoryName = Path.GetDirectoryName(typeof(DinhMucDataService).Assembly.Location);
				Log("[DEBUG] Assembly location: " + typeof(DinhMucDataService).Assembly.Location);
				Log("[DEBUG] Assembly directory: " + directoryName);
				Log("[DEBUG] Target database path: " + xyqsi2vmbjM);
				List<string> list = new List<string>();
				if (!string.IsNullOrEmpty(directoryName))
				{
					list.Add(Path.Combine(directoryName, "DinhMuc.db"));
					list.Add(Path.Combine(directoryName, "Resources", "Dtxd", "DinhMuc.db"));
					list.Add(Path.Combine(directoryName, "Resources", "DinhMuc.db"));
					list.Add(Path.Combine(directoryName, "Data", "DinhMuc.db"));
					list.Add(Path.Combine(directoryName, "Dtxd", "DinhMuc.db"));
				}
				string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
				string[] array = new string[8] { "2019", "2020", "2021", "2022", "2023", "2024", "2025", "2026" };
				foreach (string path in array)
				{
					string path2 = Path.Combine(folderPath, "HtStructural", path);
					list.Add(Path.Combine(path2, "DinhMuc.db"));
					list.Add(Path.Combine(path2, "Resources", "Dtxd", "DinhMuc.db"));
					list.Add(Path.Combine(path2, "Resources", "DinhMuc.db"));
				}
				if (list.Count > 0)
				{
					string text = null;
					foreach (string item in list)
					{
						Log($"[DEBUG] Checking: {item} - Exists: {File.Exists(item)}");
						if (File.Exists(item))
						{
							text = item;
							break;
						}
					}
					if (string.IsNullOrEmpty(text))
					{
						Log("[WARNING] DinhMuc.db not found in any expected location. Will seed from CSV resources.");
						if (!string.IsNullOrEmpty(directoryName))
						{
							try
							{
								string[] files = Directory.GetFiles(directoryName, "*.db", SearchOption.AllDirectories);
								Log("[DEBUG] Found .db files in assembly dir: " + string.Join(", ", files));
							}
							catch
							{
							}
						}
					}
					else
					{
						File.Copy(text, xyqsi2vmbjM);
						Log("Deployed initial database from: " + text);
					}
				}
			}
			catch (Exception value)
			{
				Log($"Error deploying initial database: {value}");
			}
		}
		SqliteConnectionStringBuilder sqliteConnectionStringBuilder = new SqliteConnectionStringBuilder
		{
			DataSource = xyqsi2vmbjM,
			Mode = SqliteOpenMode.ReadWriteCreate,
			Cache = SqliteCacheMode.Shared
		};
		METsifF6OBm = sqliteConnectionStringBuilder.ToString();
		LAlsiyAK9AX = UDnsiB6Niox();
		gPSsiI3Nqh1 = fyKsiGtC8Xa();
		YqHsi3CCky4();
		lQYsibfdIx3();
	}

	public void pg5siedrLcX()
	{
		lQYsibfdIx3();
	}

	public void zbusilXAI5Y(string string_7, string string_8, string string_9)
	{
		if (string.IsNullOrWhiteSpace(string_7))
		{
			throw new ArgumentException("Mã hiệu không được để trống.", "maHieu");
		}
		string_7 = string_7.Trim();
		if (afisi6F9ik2.ContainsKey(string_7))
		{
			throw new InvalidOperationException("Mã hiệu " + string_7 + " đã tồn tại.");
		}
		string string_10 = string_7;
		object obj;
		if (string_8 == null)
		{
			obj = null;
		}
		else
		{
			obj = string_8.Trim();
			if (obj != null)
			{
				goto IL_0056;
			}
		}
		obj = string.Empty;
		goto IL_0056;
		IL_0063:
		object obj2;
		DinhMucItem dinhMucItem = new DinhMucItem(string_10, (string)obj, (string)obj2);
		string value = aX3siDclKUo(string_7);
		using (SqliteConnection sqliteConnection = JO1siTnhvlJ())
		{
			using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
			sqliteCommand.CommandText = "INSERT INTO DinhMuc (MaHieu, TenCongTac, DonVi, Prefix, IsSystem) VALUES (@ma, @ten, @dv, @prefix, 0)";
			sqliteCommand.Parameters.AddWithValue("@ma", dinhMucItem.MaHieu);
			sqliteCommand.Parameters.AddWithValue("@ten", dinhMucItem.TenCongTac);
			sqliteCommand.Parameters.AddWithValue("@dv", dinhMucItem.DonVi);
			sqliteCommand.Parameters.AddWithValue("@prefix", value);
			sqliteCommand.ExecuteNonQuery();
			RUasiQw5J93.Add(dinhMucItem);
			afisi6F9ik2[dinhMucItem.MaHieu] = dinhMucItem;
			N0SsivMTvsd(RUasiQw5J93.Count);
			Log("Đã thêm định mức " + dinhMucItem.MaHieu + " vào SQLite DB");
			return;
		}
		IL_0056:
		if (string_9 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = string_9.Trim();
			if (obj2 != null)
			{
				goto IL_0063;
			}
		}
		obj2 = string.Empty;
		goto IL_0063;
	}

	public void mOhsiMnhuok(IEnumerable<(string, string, string)> ienumerable_0, bool bool_0 = true)
	{
		if (ienumerable_0 == null)
		{
			return;
		}
		List<DinhMucItem> list = (from dinhMucItem_0 in ienumerable_0.Where(((string MaHieu, string TenCongTac, string DonVi) tuple) => !string.IsNullOrWhiteSpace(tuple.MaHieu)).Select(((string MaHieu, string TenCongTac, string DonVi) tuple) =>
			{
				string string_ = tuple.MaHieu.Trim();
				string item = tuple.TenCongTac;
				object obj;
				if (item != null)
				{
					obj = item.Trim();
					if (obj != null)
					{
						goto IL_001c;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
				goto IL_001c;
				IL_0041:
				object obj2;
				return new DinhMucItem(string_, (string)obj, (string)obj2);
				IL_001c:
				string item2 = tuple.DonVi;
				if (item2 != null)
				{
					obj2 = item2.Trim();
					if (obj2 != null)
					{
						goto IL_0041;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = string.Empty;
				goto IL_0041;
			})
			where !afisi6F9ik2.ContainsKey(dinhMucItem_0.MaHieu)
			select dinhMucItem_0).ToList();
		if (list.Count == 0)
		{
			return;
		}
		using SqliteConnection sqliteConnection = JO1siTnhvlJ();
		using SqliteTransaction sqliteTransaction = sqliteConnection.BeginTransaction();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.Transaction = sqliteTransaction;
		sqliteCommand.CommandText = "INSERT INTO DinhMuc (MaHieu, TenCongTac, DonVi, Prefix, IsSystem) VALUES (@ma, @ten, @dv, @prefix, 0)";
		SqliteParameter sqliteParameter = sqliteCommand.Parameters.Add("@ma", SqliteType.Text);
		SqliteParameter sqliteParameter2 = sqliteCommand.Parameters.Add("@ten", SqliteType.Text);
		SqliteParameter sqliteParameter3 = sqliteCommand.Parameters.Add("@dv", SqliteType.Text);
		SqliteParameter sqliteParameter4 = sqliteCommand.Parameters.Add("@prefix", SqliteType.Text);
		foreach (DinhMucItem item3 in list)
		{
			sqliteParameter.Value = item3.MaHieu;
			sqliteParameter2.Value = item3.TenCongTac;
			sqliteParameter3.Value = item3.DonVi;
			sqliteParameter4.Value = aX3siDclKUo(item3.MaHieu);
			sqliteCommand.ExecuteNonQuery();
			RUasiQw5J93.Add(item3);
			afisi6F9ik2[item3.MaHieu] = item3;
		}
		sqliteTransaction.Commit();
		N0SsivMTvsd(RUasiQw5J93.Count);
		Log($"Đã thêm {list.Count} định mức (batch import) vào SQLite DB");
	}

	public bool gsLsi9lbMAC(string string_7, string string_8, string string_9, string string_10)
	{
		if (string.IsNullOrWhiteSpace(string_7) || string.IsNullOrWhiteSpace(string_8))
		{
			return false;
		}
		if (!afisi6F9ik2.ContainsKey(string_7))
		{
			return false;
		}
		string_8 = string_8.Trim();
		if (string.Equals(string_7, string_8, StringComparison.OrdinalIgnoreCase) || !afisi6F9ik2.ContainsKey(string_8))
		{
			DinhMucItem dinhMucItem = afisi6F9ik2[string_7];
			using SqliteConnection sqliteConnection = JO1siTnhvlJ();
			using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
			sqliteCommand.CommandText = "UPDATE DinhMuc \r\n                                SET MaHieu = @newMa, TenCongTac = @ten, DonVi = @dv, Prefix = @prefix\r\n                                WHERE MaHieu = @oldMa";
			sqliteCommand.Parameters.AddWithValue("@newMa", string_8);
			SqliteParameterCollection parameters = sqliteCommand.Parameters;
			object obj;
			if (string_9 == null)
			{
				obj = null;
			}
			else
			{
				obj = string_9.Trim();
				if (obj != null)
				{
					goto IL_008a;
				}
			}
			obj = string.Empty;
			goto IL_008a;
			IL_00aa:
			SqliteParameterCollection parameters2;
			object obj2;
			parameters2.AddWithValue("@dv", obj2);
			sqliteCommand.Parameters.AddWithValue("@prefix", aX3siDclKUo(string_8));
			sqliteCommand.Parameters.AddWithValue("@oldMa", string_7);
			if (sqliteCommand.ExecuteNonQuery() != 0)
			{
				if (!string.Equals(string_7, string_8, StringComparison.OrdinalIgnoreCase))
				{
					afisi6F9ik2.Remove(string_7);
					dinhMucItem.MaHieu = string_8;
					afisi6F9ik2[string_8] = dinhMucItem;
				}
				dinhMucItem.TenCongTac = string_9 ?? string.Empty;
				dinhMucItem.DonVi = string_10 ?? string.Empty;
				Log("Đã cập nhật định mức " + string_7 + " -> " + string_8);
				return true;
			}
			return false;
			IL_008a:
			parameters.AddWithValue("@ten", obj);
			parameters2 = sqliteCommand.Parameters;
			if (string_10 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = string_10.Trim();
				if (obj2 != null)
				{
					goto IL_00aa;
				}
			}
			obj2 = string.Empty;
			goto IL_00aa;
		}
		return false;
	}

	public bool h0ksixQdLf3(string string_7)
	{
		if (string.IsNullOrWhiteSpace(string_7))
		{
			return false;
		}
		if (afisi6F9ik2.ContainsKey(string_7))
		{
			using (SqliteConnection sqliteConnection = JO1siTnhvlJ())
			{
				using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
				sqliteCommand.CommandText = "DELETE FROM DinhMuc WHERE MaHieu = @ma";
				sqliteCommand.Parameters.AddWithValue("@ma", string_7);
				if (sqliteCommand.ExecuteNonQuery() == 0)
				{
					return false;
				}
				if (afisi6F9ik2.TryGetValue(string_7, out var value))
				{
					RUasiQw5J93.Remove(value);
					afisi6F9ik2.Remove(string_7);
				}
				N0SsivMTvsd(RUasiQw5J93.Count);
				Log("Đã xóa định mức " + string_7);
				return true;
			}
		}
		return false;
	}

	public void teHsimZGOr9()
	{
		using SqliteConnection sqliteConnection = JO1siTnhvlJ();
		using SqliteTransaction sqliteTransaction = sqliteConnection.BeginTransaction();
		try
		{
			using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
			sqliteCommand.Transaction = sqliteTransaction;
			sqliteCommand.CommandText = "DELETE FROM DinhMuc";
			sqliteCommand.ExecuteNonQuery();
			RUasiQw5J93.Clear();
			afisi6F9ik2.Clear();
			HE1siPWv79x(sqliteConnection, sqliteTransaction);
			sqliteTransaction.Commit();
			lQYsibfdIx3();
			Log("Đã khôi phục dữ liệu gốc thành công.");
		}
		catch (Exception value)
		{
			sqliteTransaction.Rollback();
			Log($"Lỗi khi khôi phục dữ liệu gốc: {value}");
			throw;
		}
	}

	public void HTesijfmyus()
	{
		using SqliteConnection sqliteConnection = JO1siTnhvlJ();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "DELETE FROM DinhMuc WHERE IsSystem = 0";
		int value = sqliteCommand.ExecuteNonQuery();
		lQYsibfdIx3();
		Log($"Đã xóa {value} định mức người dùng nhập.");
	}

	public int aEVsiN8wuuH(string string_7)
	{
		if (string.IsNullOrWhiteSpace(string_7))
		{
			return 0;
		}
		using SqliteConnection sqliteConnection = JO1siTnhvlJ();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "DELETE FROM DinhMuc WHERE Prefix = @prefix AND IsSystem = 0";
		sqliteCommand.Parameters.AddWithValue("@prefix", string_7);
		int num = sqliteCommand.ExecuteNonQuery();
		if (num > 0)
		{
			lQYsibfdIx3();
			Log($"Đã xóa {num} định mức thuộc nhóm {string_7}");
		}
		return num;
	}

	public void kaRsicB6FtC(string string_7)
	{
		if (string.IsNullOrWhiteSpace(string_7))
		{
			throw new ArgumentException("Đường dẫn file nguồn không hợp lệ.", "sourceFilePath");
		}
		if (File.Exists(string_7))
		{
			if (new FileInfo(string_7).Length >= 1024L)
			{
				Log("Đang thay thế database từ: " + string_7);
				RUasiQw5J93.Clear();
				afisi6F9ik2.Clear();
				SqliteConnection.ClearAllPools();
				Thread.Sleep(100);
				try
				{
					if (File.Exists(xyqsi2vmbjM))
					{
						string text = xyqsi2vmbjM + ".backup";
						try
						{
							File.Delete(text);
						}
						catch
						{
						}
						for (int i = 0; i < 3; i++)
						{
							try
							{
								File.Move(xyqsi2vmbjM, text);
							}
							catch (IOException) when (i < 2)
							{
								SqliteConnection.ClearAllPools();
								GC.Collect();
								GC.WaitForPendingFinalizers();
								Thread.Sleep(200);
								continue;
							}
							break;
						}
					}
					File.Copy(string_7, xyqsi2vmbjM, overwrite: true);
					Log("Đã copy database từ " + string_7 + " đến " + xyqsi2vmbjM);
					lQYsibfdIx3();
					Log($"Đã thay thế database thành công. Tổng cộng {RUasiQw5J93.Count} định mức.");
					return;
				}
				catch (Exception value)
				{
					Log($"Lỗi khi thay thế database: {value}");
					throw;
				}
			}
			throw new InvalidOperationException("File quá nhỏ, có thể không phải database hợp lệ.");
		}
		throw new FileNotFoundException("File nguồn không tồn tại.", string_7);
	}

	private SqliteConnection JO1siTnhvlJ()
	{
		SqliteConnection sqliteConnection = new SqliteConnection(METsifF6OBm);
		sqliteConnection.Open();
		return sqliteConnection;
	}

	private void YqHsi3CCky4()
	{
		using SqliteConnection sqliteConnection = JO1siTnhvlJ();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "\r\n                CREATE TABLE IF NOT EXISTS DinhMuc (\r\n                    MaHieu TEXT PRIMARY KEY,\r\n                    TenCongTac TEXT NOT NULL,\r\n                    DonVi TEXT NOT NULL,\r\n                    Prefix TEXT NOT NULL,\r\n                    IsSystem INTEGER DEFAULT 0\r\n                );\r\n                CREATE INDEX IF NOT EXISTS IX_DinhMuc_Prefix ON DinhMuc(Prefix);\r\n            ";
		sqliteCommand.ExecuteNonQuery();
		try
		{
			using SqliteCommand sqliteCommand2 = sqliteConnection.CreateCommand();
			sqliteCommand2.CommandText = "SELECT IsSystem FROM DinhMuc LIMIT 1";
			sqliteCommand2.ExecuteNonQuery();
		}
		catch
		{
			using SqliteCommand sqliteCommand3 = sqliteConnection.CreateCommand();
			sqliteCommand3.CommandText = "ALTER TABLE DinhMuc ADD COLUMN IsSystem INTEGER DEFAULT 0";
			sqliteCommand3.ExecuteNonQuery();
			yiKsiZ45oeJ(sqliteConnection);
		}
		using SqliteCommand sqliteCommand4 = sqliteConnection.CreateCommand();
		sqliteCommand4.CommandText = "SELECT COUNT(1) FROM DinhMuc";
		Convert.ToInt32(sqliteCommand4.ExecuteScalar());
		HE1siPWv79x(sqliteConnection, null);
	}

	private void yiKsiZ45oeJ(SqliteConnection sqliteConnection_0)
	{
		Log("Đang migrate cột IsSystem...");
		HashSet<string> hashSet = (from i in hvZsiRxo3wZ()
			select i.MaHieu).ToHashSet(StringComparer.OrdinalIgnoreCase);
		if (hashSet.Count == 0)
		{
			return;
		}
		using SqliteTransaction sqliteTransaction = sqliteConnection_0.BeginTransaction();
		try
		{
			using SqliteCommand sqliteCommand = sqliteConnection_0.CreateCommand();
			sqliteCommand.Transaction = sqliteTransaction;
			foreach (string item in hashSet)
			{
				sqliteCommand.CommandText = "UPDATE DinhMuc SET IsSystem = 1 WHERE MaHieu = @ma";
				sqliteCommand.Parameters.Clear();
				sqliteCommand.Parameters.AddWithValue("@ma", item);
				sqliteCommand.ExecuteNonQuery();
			}
			sqliteTransaction.Commit();
			Log("Migrate IsSystem hoàn tất.");
		}
		catch (Exception value)
		{
			sqliteTransaction.Rollback();
			Log($"Lỗi migrate IsSystem: {value}");
		}
	}

	private void HE1siPWv79x(SqliteConnection sqliteConnection_0, SqliteTransaction? externalTransaction)
	{
		Log("Đang kiểm tra và nạp dữ liệu gốc...");
		List<DinhMucItem> list = hvZsiRxo3wZ().ToList();
		if (list.Count == 0)
		{
			Log("Không tìm thấy dữ liệu seed.");
			return;
		}
		List<DinhMucItem> list2 = (from g in list.GroupBy((DinhMucItem i) => i.MaHieu, StringComparer.OrdinalIgnoreCase)
			select g.First()).ToList();
		SqliteTransaction sqliteTransaction = externalTransaction ?? sqliteConnection_0.BeginTransaction();
		try
		{
			using SqliteCommand sqliteCommand = sqliteConnection_0.CreateCommand();
			sqliteCommand.Transaction = sqliteTransaction;
			sqliteCommand.CommandText = "INSERT OR IGNORE INTO DinhMuc (MaHieu, TenCongTac, DonVi, Prefix, IsSystem) VALUES (@ma, @ten, @dv, @prefix, 1)";
			SqliteParameter sqliteParameter = sqliteCommand.Parameters.Add("@ma", SqliteType.Text);
			SqliteParameter sqliteParameter2 = sqliteCommand.Parameters.Add("@ten", SqliteType.Text);
			SqliteParameter sqliteParameter3 = sqliteCommand.Parameters.Add("@dv", SqliteType.Text);
			SqliteParameter sqliteParameter4 = sqliteCommand.Parameters.Add("@prefix", SqliteType.Text);
			foreach (DinhMucItem item in list2)
			{
				sqliteParameter.Value = item.MaHieu;
				sqliteParameter2.Value = item.TenCongTac;
				sqliteParameter3.Value = item.DonVi;
				sqliteParameter4.Value = aX3siDclKUo(item.MaHieu);
				sqliteCommand.ExecuteNonQuery();
			}
			if (externalTransaction == null)
			{
				sqliteTransaction.Commit();
			}
			Log($"Đã nạp (merge) {list2.Count} định mức gốc vào SQLite.");
		}
		catch
		{
			if (externalTransaction == null)
			{
				sqliteTransaction.Rollback();
			}
			throw;
		}
		finally
		{
			if (externalTransaction == null)
			{
				sqliteTransaction.Dispose();
			}
		}
	}

	private IEnumerable<DinhMucItem> hvZsiRxo3wZ()
	{
		if (string.IsNullOrEmpty(LAlsiyAK9AX) || !Directory.Exists(LAlsiyAK9AX))
		{
			Assembly assembly = typeof(DinhMucDataService).Assembly;
			string[] array = gPSsiI3Nqh1;
			foreach (string name in array)
			{
				using Stream stream = assembly.GetManifestResourceStream(name);
				if (stream == null)
				{
					continue;
				}
				foreach (DinhMucItem item in TmusiJkmbks(CsvReader.Rg0nARlKRpD(stream)))
				{
					yield return item;
				}
			}
			yield break;
		}
		foreach (string item2 in Directory.EnumerateFiles(LAlsiyAK9AX, "*.csv", SearchOption.TopDirectoryOnly).OrderBy((string f) => f, StringComparer.OrdinalIgnoreCase))
		{
			foreach (DinhMucItem item3 in TmusiJkmbks(CsvReader.WwgnAPgfRPN(item2)))
			{
				yield return item3;
			}
		}
	}

	private static IEnumerable<DinhMucItem> TmusiJkmbks(IEnumerable<string[]> ienumerable_0)
	{
		int lineNumber = 0;
		foreach (string[] item in ienumerable_0)
		{
			lineNumber++;
			if (lineNumber != 1 && item != null && item.Length >= 3)
			{
				string text = (item[0] ?? string.Empty).Trim();
				if (!string.IsNullOrEmpty(text))
				{
					string string_ = (item[1] ?? string.Empty).Trim();
					string string_2 = (item[2] ?? string.Empty).Trim();
					yield return new DinhMucItem(text, string_, string_2, bool_1: true);
				}
			}
		}
	}

	private static string aX3siDclKUo(string string_7)
	{
		if (string.IsNullOrWhiteSpace(string_7))
		{
			return string.Empty;
		}
		if (string_7.IndexOf('.') >= 2)
		{
			return string_7.Substring(0, 2).ToUpperInvariant();
		}
		if (string_7.Length < 2)
		{
			return string_7.ToUpperInvariant();
		}
		return string_7.Substring(0, 2).ToUpperInvariant();
	}

	private void lQYsibfdIx3()
	{
		try
		{
			using SqliteConnection sqliteConnection = JO1siTnhvlJ();
			using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
			sqliteCommand.CommandText = "SELECT MaHieu, TenCongTac, DonVi, IsSystem FROM DinhMuc ORDER BY MaHieu";
			using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
			RUasiQw5J93.Clear();
			afisi6F9ik2.Clear();
			while (sqliteDataReader.Read())
			{
				bool bool_ = !sqliteDataReader.IsDBNull(3) && sqliteDataReader.GetInt32(3) == 1;
				DinhMucItem dinhMucItem = new DinhMucItem(sqliteDataReader.GetString(0), sqliteDataReader.GetString(1), sqliteDataReader.GetString(2), bool_);
				RUasiQw5J93.Add(dinhMucItem);
				afisi6F9ik2[dinhMucItem.MaHieu] = dinhMucItem;
			}
			KVxsireNejL.Clear();
			KVxsireNejL.Add("SQLite::" + Path.GetFileName(xyqsi2vmbjM));
			N0SsivMTvsd(RUasiQw5J93.Count);
			Log($"Đã tải {RUasiQw5J93.Count} định mức từ SQLite.");
		}
		catch (Exception value)
		{
			Status = "Lỗi khi tải dữ liệu";
			Log($"Lỗi LoadAllData: {value}");
		}
	}

	private void N0SsivMTvsd(int int_0)
	{
		Status = $"SQLite DB ({int_0} mục)";
	}

	private static string UDnsiB6Niox()
	{
		try
		{
			string text = Path.Combine(Path.GetDirectoryName(typeof(DinhMucDataService).Assembly.Location) ?? string.Empty, "Resources", "Dtxd");
			return Directory.Exists(text) ? text : string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	private string[] fyKsiGtC8Xa()
	{
		try
		{
			return (from name in typeof(DinhMucDataService).Assembly.GetManifestResourceNames()
				where name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) && name.IndexOf(".Resources.Dtxd.", StringComparison.OrdinalIgnoreCase) >= 0
				select name).OrderBy((string name) => name, StringComparer.OrdinalIgnoreCase).ToArray();
		}
		catch (Exception value)
		{
			Log($"Lỗi khi truy vấn resource CSV: {value}");
			return Array.Empty<string>();
		}
	}

	private void Log(string message)
	{
		try
		{
			File.AppendAllText(NS2siX1fuBR, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}", Encoding.UTF8);
		}
		catch
		{
		}
	}

	static DinhMucDataService()
	{
		rdSsiw7xa3i = new Lazy<DinhMucDataService>(() => new DinhMucDataService());
	}

	[CompilerGenerated]
	private bool QYAsihkFQtx(DinhMucItem dinhMucItem_0)
	{
		return !afisi6F9ik2.ContainsKey(dinhMucItem_0.MaHieu);
	}

	internal static bool iTqLLkwLHmN0nsOmxNhK()
	{
		return oj6FSxwLseb7t6dAmA0n == null;
	}
}
