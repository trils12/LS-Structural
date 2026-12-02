using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.UI;

public static class CadJsonRpcClient
{
	private static readonly UTF8Encoding wHpeGFLSNF3;

	internal static object x8bkIwQjI8s3pKoQvkhW;

	public static CadServiceStatus sVFeGaSf4bv(int int_0 = 9877, int int_1 = 15, int int_2 = 450)
	{
		int num = Math.Max(1, int_1);
		int ArLJsjHRuOS = Math.Max(100, int_2);
		CadServiceStatus cadServiceStatus2 = mEGeGK1OtqN(int_0, ArLJsjHRuOS);
		if (!cadServiceStatus2.IsOnline && num != 1)
		{
			int num2 = num - 1;
			Task<CadServiceStatus>[] array = new Task<CadServiceStatus>[num2];
			for (int i = 0; i < num2; i++)
			{
				int MgiJscrRYSi = int_0 + 1 + i;
				array[i] = Task.Run(() => mEGeGK1OtqN(MgiJscrRYSi, ArLJsjHRuOS));
			}
			try
			{
				Task[] tasks = array;
				Task.WaitAll(tasks, ArLJsjHRuOS + 500);
			}
			catch
			{
			}
			int num3 = 0;
			while (true)
			{
				if (num3 >= num2)
				{
					return new CadServiceStatus
					{
						IsOnline = false,
						Port = int_0,
						Error = ((!string.IsNullOrWhiteSpace(cadServiceStatus2.Error)) ? cadServiceStatus2.Error : "Khong tim thay phien AutoCAD/ZWCAD dang mo cong Ht.Structural.Cad.")
					};
				}
				if (array[num3].Status != TaskStatus.RanToCompletion || array[num3].Result == null || !array[num3].Result.IsOnline)
				{
					num3++;
					continue;
				}
				break;
			}
			return array[num3].Result;
		}
		return cadServiceStatus2;
	}

	private static CadServiceStatus mEGeGK1OtqN(int int_0, int int_1)
	{
		CadServiceStatus cadServiceStatus2 = new CadServiceStatus
		{
			IsOnline = false,
			Port = int_0
		};
		try
		{
			using TcpClient tcpClient = new TcpClient();
			IAsyncResult asyncResult = tcpClient.BeginConnect(IPAddress.Loopback, int_0, null, null);
			if (asyncResult.AsyncWaitHandle.WaitOne(int_1) && tcpClient.Connected)
			{
				tcpClient.EndConnect(asyncResult);
				tcpClient.NoDelay = true;
				tcpClient.SendTimeout = int_1;
				tcpClient.ReceiveTimeout = int_1;
				using NetworkStream stream = tcpClient.GetStream();
				using StreamWriter streamWriter = new StreamWriter(stream, wHpeGFLSNF3, 1024, leaveOpen: true)
				{
					AutoFlush = true,
					NewLine = "\n"
				};
				using StreamReader streamReader = new StreamReader(stream, wHpeGFLSNF3, detectEncodingFromByteOrderMarks: false, 4096, leaveOpen: true);
				streamWriter.WriteLine("{\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"ping\",\"params\":{}}");
				string text = streamReader.ReadLine();
				if (string.IsNullOrWhiteSpace(text))
				{
					cadServiceStatus2.Error = "Cong " + int_0.ToString(CultureInfo.InvariantCulture) + " khong tra ve du lieu.";
					return cadServiceStatus2;
				}
				JObject jObject = JObject.Parse(text);
				JToken jToken = jObject["error"];
				if (jToken == null || jToken.Type == JTokenType.Null)
				{
					if (jObject["result"] is JObject jObject2)
					{
						string text2 = jObject2.Value<string>("status") ?? string.Empty;
						if (!string.Equals(text2, "online", StringComparison.OrdinalIgnoreCase))
						{
							cadServiceStatus2.Error = "Trang thai dich vu khong san sang: " + text2;
							return cadServiceStatus2;
						}
						cadServiceStatus2.IsOnline = true;
						cadServiceStatus2.Port = jObject2.Value<int?>("port") ?? int_0;
						cadServiceStatus2.Platform = jObject2.Value<string>("platform") ?? "AutoCAD";
						cadServiceStatus2.DrawingName = jObject2.Value<string>("drawing_name") ?? string.Empty;
						cadServiceStatus2.DrawingPath = jObject2.Value<string>("drawing_path") ?? string.Empty;
						cadServiceStatus2.Error = string.Empty;
						return cadServiceStatus2;
					}
					cadServiceStatus2.Error = "Phan hoi ping khong dung dinh dang Ht.Structural.Cad.";
					return cadServiceStatus2;
				}
				cadServiceStatus2.Error = uq7eGku3Xc7(jToken);
				return cadServiceStatus2;
			}
			cadServiceStatus2.Error = "Het thoi gian ket noi cong " + int_0.ToString(CultureInfo.InvariantCulture) + ".";
			return cadServiceStatus2;
		}
		catch (Exception ex)
		{
			cadServiceStatus2.Error = ex.Message;
			return cadServiceStatus2;
		}
	}

	public static Dictionary<string, object> UxseGEp7LCW(int int_0, string string_0, Dictionary<string, object> dictionary_0, int int_1 = 120000)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			int num = Math.Max(1000, int_1);
			int millisecondsTimeout = Math.Min(num, 4000);
			string value = JsonConvert.SerializeObject(new Dictionary<string, object>
			{
				["jsonrpc"] = "2.0",
				["id"] = 1,
				["method"] = "execute_action",
				["params"] = new Dictionary<string, object>
				{
					["action"] = string_0,
					["parameters"] = dictionary_0 ?? new Dictionary<string, object>()
				}
			}, Formatting.None);
			string text;
			using (TcpClient tcpClient = new TcpClient())
			{
				IAsyncResult asyncResult = tcpClient.BeginConnect(IPAddress.Loopback, int_0, null, null);
				if (!asyncResult.AsyncWaitHandle.WaitOne(millisecondsTimeout) || !tcpClient.Connected)
				{
					throw new InvalidOperationException("Khong the ket noi den AutoCAD/ZWCAD tai 127.0.0.1:" + int_0.ToString(CultureInfo.InvariantCulture) + ". Hay dam bao AutoCAD/ZWCAD dang mo ban ve va nap plugin Ht.Structural.Cad.");
				}
				tcpClient.EndConnect(asyncResult);
				tcpClient.NoDelay = true;
				tcpClient.SendTimeout = num;
				tcpClient.ReceiveTimeout = num;
				using NetworkStream stream = tcpClient.GetStream();
				using StreamWriter streamWriter = new StreamWriter(stream, wHpeGFLSNF3, 8192, leaveOpen: true)
				{
					AutoFlush = true,
					NewLine = "\n"
				};
				using StreamReader streamReader = new StreamReader(stream, wHpeGFLSNF3, detectEncodingFromByteOrderMarks: false, 8192, leaveOpen: true);
				streamWriter.WriteLine(value);
				text = streamReader.ReadLine();
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				JObject jObject;
				try
				{
					jObject = JObject.Parse(text);
				}
				catch (Exception ex)
				{
					throw new InvalidOperationException("Phan hoi JSON tu AutoCAD/ZWCAD khong hop le: " + ex.Message, ex);
				}
				JToken jToken = jObject["error"];
				if (jToken == null || jToken.Type == JTokenType.Null)
				{
					JToken jToken2 = jObject["result"];
					if (jToken2 == null || jToken2.Type == JTokenType.Null)
					{
						return new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
					}
					if (!(TlFeGACbEfZ(jToken2) is Dictionary<string, object> result))
					{
						return new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase) { ["value"] = TlFeGACbEfZ(jToken2) };
					}
					return result;
				}
				string text2 = uq7eGku3Xc7(jToken);
				throw new InvalidOperationException("Loi tu AutoCAD/ZWCAD (" + string_0 + "): " + text2);
			}
			throw new InvalidOperationException("AutoCAD/ZWCAD dong ket noi ma khong phan hoi khi thuc thi '" + string_0 + "'.");
		}
		throw new ArgumentException("Ten action khong duoc rong.", "action");
	}

	public static Dictionary<string, object> jWUeG4MYvfS(int int_0, Dictionary<string, object> dictionary_0, int int_1 = 120000)
	{
		if (dictionary_0 == null)
		{
			throw new ArgumentNullException("bundle");
		}
		Dictionary<string, object> dictionary_1 = new Dictionary<string, object> { ["bundle"] = dictionary_0 };
		return UxseGEp7LCW(int_0, "import_revit_bundle", dictionary_1, int_1);
	}

	public static void G2keGoCSBwd(string string_0, Dictionary<string, object> dictionary_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			if (dictionary_0 != null)
			{
				string directoryName = Path.GetDirectoryName(string_0);
				if (!string.IsNullOrWhiteSpace(directoryName) && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				string contents = JsonConvert.SerializeObject(dictionary_0, Formatting.Indented);
				File.WriteAllText(string_0, contents, wHpeGFLSNF3);
				return;
			}
			throw new ArgumentNullException("bundle");
		}
		throw new ArgumentException("Duong dan file JSON khong hop le.", "filePath");
	}

	private static string uq7eGku3Xc7(JToken jtoken_0)
	{
		if (jtoken_0 != null && jtoken_0.Type != JTokenType.Null)
		{
			if (jtoken_0.Type != JTokenType.String)
			{
				if (jtoken_0 is JObject jObject)
				{
					string text = jObject.Value<string>("message") ?? jObject.Value<string>("error");
					if (!string.IsNullOrWhiteSpace(text))
					{
						return text;
					}
				}
				return jtoken_0.ToString(Formatting.None);
			}
			return jtoken_0.ToString();
		}
		return string.Empty;
	}

	private static object TlFeGACbEfZ(JToken jtoken_0)
	{
		if (jtoken_0 == null || jtoken_0.Type == JTokenType.Null || jtoken_0.Type == JTokenType.Undefined)
		{
			return null;
		}
		if (!(jtoken_0 is JObject jObject))
		{
			if (jtoken_0 is JArray jArray)
			{
				List<object> list = new List<object>(jArray.Count);
				for (int i = 0; i < jArray.Count; i++)
				{
					list.Add(TlFeGACbEfZ(jArray[i]));
				}
				return list;
			}
			if (!(jtoken_0 is JValue jValue))
			{
				return jtoken_0.ToString();
			}
			return jValue.Value;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
		foreach (JProperty item in jObject.Properties())
		{
			dictionary[item.Name] = TlFeGACbEfZ(item.Value);
		}
		return dictionary;
	}

	static CadJsonRpcClient()
	{
		wHpeGFLSNF3 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
	}

	internal static bool EX10xXQjyFOjF490G4pN()
	{
		return x8bkIwQjI8s3pKoQvkhW == null;
	}
}
