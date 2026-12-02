using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class SqliteSchemaHelper
{
	private static readonly ConcurrentDictionary<Type, List<PropertyInfo>> GcBsD2IZtwf;

	private static readonly ConcurrentDictionary<string, bool> XXpsDfk3JZb;

	internal static object RJTiCAweF7Isc3GX5hFL;

	public static void eY2sDJAh2bn()
	{
		XXpsDfk3JZb.Clear();
	}

	public static List<PropertyInfo> sRTsDDHS8dE(Type type_0)
	{
		return GcBsD2IZtwf.GetOrAdd(type_0, (Type t) => (from p in t.GetProperties(BindingFlags.Instance | BindingFlags.Public)
			where p.CanRead && p.CanWrite && p.GetSetMethod() != null && p.GetIndexParameters().Length == 0
			where JJMsDbWbdrE(p.PropertyType)
			where !p.GetCustomAttributes(inherit: true).Any((object a) => a.GetType().Name == "JsonIgnoreAttribute")
			orderby p.MetadataToken
			select p).ToList());
	}

	private static bool JJMsDbWbdrE(Type type_0)
	{
		Type type = Nullable.GetUnderlyingType(type_0) ?? type_0;
		if (type == typeof(string) || type == typeof(bool) || type == typeof(int) || type == typeof(long) || type == typeof(short) || type == typeof(double) || type == typeof(float) || type == typeof(decimal) || type == typeof(DateTime))
		{
			return true;
		}
		return type.IsEnum;
	}

	private static string BATsDvwAghg(Type type_0)
	{
		Type type = Nullable.GetUnderlyingType(type_0) ?? type_0;
		if (type == typeof(bool) || type == typeof(int) || type == typeof(long) || type == typeof(short))
		{
			return "INTEGER";
		}
		if (type == typeof(double) || type == typeof(float) || type == typeof(decimal))
		{
			return "REAL";
		}
		return "TEXT";
	}

	public static void oPpsDBuPRoC(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_0, Type type_0)
	{
		string key = idbConnection_0.ConnectionString + "|" + string_0 + "|" + type_0.FullName;
		if (XXpsDfk3JZb.ContainsKey(key))
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>(SqliteConnectionHelper.pRDsJj0JuJj(idbConnection_0, idbTransaction_0, string_0), StringComparer.OrdinalIgnoreCase);
		foreach (PropertyInfo item in sRTsDDHS8dE(type_0))
		{
			if (!hashSet.Contains(item.Name))
			{
				SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, $"ALTER TABLE \"{string_0}\" ADD COLUMN \"{item.Name}\" {BATsDvwAghg(item.PropertyType)};");
			}
		}
		XXpsDfk3JZb[key] = true;
	}

	public static void Insert(IDbConnection conn, IDbTransaction tx, string table, IDictionary<string, object> keyColumns, object obj)
	{
		List<PropertyInfo> list = ((obj == null) ? new List<PropertyInfo>() : sRTsDDHS8dE(obj.GetType()));
		List<string> list2 = new List<string>();
		List<object> list3 = new List<object>();
		foreach (KeyValuePair<string, object> keyColumn in keyColumns)
		{
			list2.Add(keyColumn.Key);
			list3.Add(keyColumn.Value);
		}
		foreach (PropertyInfo item in list)
		{
			if (!keyColumns.ContainsKey(item.Name))
			{
				list2.Add(item.Name);
				list3.Add(qvysD6oAAX9(item.GetValue(obj)));
			}
		}
		string value = string.Join(", ", list2.Select((string n) => "\"" + n + "\""));
		string value2 = string.Join(", ", list2.Select((string n, int i) => "@p" + i));
		using IDbCommand dbCommand = SqliteConnectionHelper.CreateCommand(conn, tx, $"INSERT INTO \"{table}\" ({value}) VALUES ({value2});");
		for (int num = 0; num < list3.Count; num++)
		{
			SqliteConnectionHelper.huHsJemLhVN(dbCommand, "@p" + num, list3[num]);
		}
		dbCommand.ExecuteNonQuery();
	}

	public static List<(T, Dictionary<string, object>)> o62sDGroFUV<T>(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_1, object object_2, string string_0, params object[] nameValuePairs) where T : new()
	{
		List<(T, Dictionary<string, object>)> list = new List<(T, Dictionary<string, object>)>();
		Dictionary<string, PropertyInfo> dictionary = sRTsDDHS8dE(typeof(T)).ToDictionary((PropertyInfo p) => p.Name, StringComparer.OrdinalIgnoreCase);
		using IDbCommand dbCommand = SqliteConnectionHelper.CreateCommand(idbConnection_0, idbTransaction_0, "SELECT * FROM \"" + (string)object_1 + "\" WHERE " + (string)object_2 + ((!string.IsNullOrEmpty(string_0)) ? (" ORDER BY " + string_0) : "") + ";");
		for (int num = 0; num + 1 < nameValuePairs.Length; num += 2)
		{
			SqliteConnectionHelper.huHsJemLhVN(dbCommand, nameValuePairs[num]?.ToString(), nameValuePairs[num + 1]);
		}
		using IDataReader dataReader = dbCommand.ExecuteReader();
		while (dataReader.Read())
		{
			T val = new T();
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			for (int num2 = 0; num2 < dataReader.FieldCount; num2++)
			{
				string name = dataReader.GetName(num2);
				object obj = ((!dataReader.IsDBNull(num2)) ? dataReader.GetValue(num2) : null);
				if (!dictionary.TryGetValue(name, out var value))
				{
					dictionary2[name] = obj;
				}
				else if (obj != null)
				{
					try
					{
						value.SetValue(val, jg8sDrEKWhx(obj, value.PropertyType));
					}
					catch (Exception)
					{
					}
				}
			}
			list.Add((val, dictionary2));
		}
		return list;
	}

	public static Dictionary<string, string> RYPsDwTCwXi(object object_1)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (object_1 != null)
		{
			foreach (PropertyInfo item in sRTsDDHS8dE(object_1.GetType()))
			{
				dictionary[item.Name] = IUWsDXlXfya(item.GetValue(object_1));
			}
			return dictionary;
		}
		return dictionary;
	}

	public static void dcCsDQwsyxA(object object_1, IDictionary<string, string> idictionary_0)
	{
		if (object_1 == null || idictionary_0 == null)
		{
			return;
		}
		foreach (PropertyInfo item in sRTsDDHS8dE(object_1.GetType()))
		{
			if (idictionary_0.TryGetValue(item.Name, out var value) && value != null)
			{
				try
				{
					item.SetValue(object_1, jossD0G46UG(value, item.PropertyType));
				}
				catch (Exception)
				{
				}
			}
		}
	}

	public static object qvysD6oAAX9(object object_1)
	{
		if (object_1 == null)
		{
			return null;
		}
		if (object_1 is bool)
		{
			return ((bool)object_1) ? 1 : 0;
		}
		if (!(object_1 is Enum obj))
		{
			if (object_1 is DateTime dateTime)
			{
				return dateTime.ToString("o", CultureInfo.InvariantCulture);
			}
			if (!(object_1 is float num))
			{
				if (!(object_1 is decimal num2))
				{
					return object_1;
				}
				return (double)num2;
			}
			return (double)num;
		}
		return obj.ToString();
	}

	public static object jg8sDrEKWhx(object object_1, Type type_0)
	{
		Type type = Nullable.GetUnderlyingType(type_0) ?? type_0;
		if (type == typeof(string))
		{
			return Convert.ToString(object_1, CultureInfo.InvariantCulture);
		}
		if (type == typeof(bool))
		{
			return (ulong)Convert.ToInt64(object_1, CultureInfo.InvariantCulture) > 0uL;
		}
		if (type.IsEnum)
		{
			string text = Convert.ToString(object_1, CultureInfo.InvariantCulture);
			if (long.TryParse(text, out var result))
			{
				return Enum.ToObject(type, result);
			}
			return Enum.Parse(type, text, ignoreCase: true);
		}
		if (!(type == typeof(DateTime)))
		{
			return Convert.ChangeType(object_1, type, CultureInfo.InvariantCulture);
		}
		return DateTime.Parse(Convert.ToString(object_1, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
	}

	private static string IUWsDXlXfya(object object_1)
	{
		object obj = qvysD6oAAX9(object_1);
		if (obj == null)
		{
			return null;
		}
		return Convert.ToString(obj, CultureInfo.InvariantCulture);
	}

	private static object jossD0G46UG(string string_0, Type type_0)
	{
		Type type = Nullable.GetUnderlyingType(type_0) ?? type_0;
		if (!(type == typeof(string)))
		{
			if (type == typeof(bool))
			{
				return string_0 == "1" || string.Equals(string_0, "true", StringComparison.OrdinalIgnoreCase);
			}
			return jg8sDrEKWhx(string_0, type_0);
		}
		return string_0;
	}

	static SqliteSchemaHelper()
	{
		GcBsD2IZtwf = new ConcurrentDictionary<Type, List<PropertyInfo>>();
		XXpsDfk3JZb = new ConcurrentDictionary<string, bool>();
	}

	internal static bool cbG5wfweYZgefjIAf5XJ()
	{
		return RJTiCAweF7Isc3GX5hFL == null;
	}
}
