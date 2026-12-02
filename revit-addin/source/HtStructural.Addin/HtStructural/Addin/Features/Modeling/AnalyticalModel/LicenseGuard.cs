#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Setup.Management;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class LicenseGuard
{
	internal sealed class pUUB3n3nsrQkF5kBHIJR
	{
		[CompilerGenerated]
		private string tpJ3nHP2nWa = string.Empty;

		[CompilerGenerated]
		private string FFx3nUkBPGh = string.Empty;

		[CompilerGenerated]
		private string YA73nLJqqGE = string.Empty;

		[CompilerGenerated]
		private DateTime GeJ3nCiEsrL;

		[CompilerGenerated]
		private DateTime? BBa3nikR0ap;

		[CompilerGenerated]
		private DateTime Nnx3neoODwB;

		[CompilerGenerated]
		private string pdE3nlR1taZ = "active";

		[CompilerGenerated]
		private string EWw3nMojxU6 = "online";

		[CompilerGenerated]
		private string SCu3n9PNM4W = string.Empty;

		private static object At9rW9rWhJsOWuLx5Lxb;

		public string Email
		{
			[CompilerGenerated]
			get
			{
				return tpJ3nHP2nWa;
			}
			[CompilerGenerated]
			set
			{
				tpJ3nHP2nWa = value;
			}
		}

		public string MachineId
		{
			[CompilerGenerated]
			get
			{
				return FFx3nUkBPGh;
			}
			[CompilerGenerated]
			set
			{
				FFx3nUkBPGh = value;
			}
		}

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return YA73nLJqqGE;
			}
			[CompilerGenerated]
			set
			{
				YA73nLJqqGE = value;
			}
		}

		public DateTime ActivatedOn
		{
			[CompilerGenerated]
			get
			{
				return GeJ3nCiEsrL;
			}
			[CompilerGenerated]
			set
			{
				GeJ3nCiEsrL = value;
			}
		}

		public DateTime? Expiry
		{
			[CompilerGenerated]
			get
			{
				return BBa3nikR0ap;
			}
			[CompilerGenerated]
			set
			{
				BBa3nikR0ap = value;
			}
		}

		public DateTime LoadedOn
		{
			[CompilerGenerated]
			get
			{
				return Nnx3neoODwB;
			}
			[CompilerGenerated]
			set
			{
				Nnx3neoODwB = value;
			}
		}

		public string Status
		{
			[CompilerGenerated]
			get
			{
				return pdE3nlR1taZ;
			}
			[CompilerGenerated]
			set
			{
				pdE3nlR1taZ = value;
			}
		}

		public string LicenseType
		{
			[CompilerGenerated]
			get
			{
				return EWw3nMojxU6;
			}
			[CompilerGenerated]
			set
			{
				EWw3nMojxU6 = value;
			}
		}

		public string LicensePackage
		{
			[CompilerGenerated]
			get
			{
				return SCu3n9PNM4W;
			}
			[CompilerGenerated]
			set
			{
				SCu3n9PNM4W = value;
			}
		}

		internal static bool z1dZRSrWwNqbyEM2nd0g()
		{
			return At9rW9rWhJsOWuLx5Lxb == null;
		}
	}

	private static string? yOqnYqlF8x1;

	private static readonly object dUMnYgPnI6m;

	private static pUUB3n3nsrQkF5kBHIJR? MvbnYa1Diwv;

	private static DateTime? H8inYKZunUd;

	private static double yJQnYEBhpZP;

	private static int kL2nY4WCMM7;

	private static bool Y5rnYoBrKD1;

	private static Timer? RxYnYkQIZoO;

	private static readonly object Dt7nYAnf5dC;

	private static object PTknYFhG8GW;

	internal static object aF0ojuwVfx9A5HKpngYS;

	private static TimeSpan OnlineCheckCacheDuration => TimeSpan.FromMinutes(3.0);

	private static TimeSpan ForcedCommandReuseWindow => TimeSpan.FromSeconds(60.0);

	private static TimeSpan SmartOnlineInterval => TimeSpan.FromMinutes(5.0);

	private static TimeSpan MaxInMemorySessionLifetime => TimeSpan.FromHours(12.0);

	private static void V94nYN45fDb(string string_1)
	{
		try
		{
			Trace.WriteLine(string_1);
		}
		catch
		{
		}
	}

	private static void TsUnYcItkdE()
	{
		if (Y5rnYoBrKD1)
		{
			return;
		}
		Y5rnYoBrKD1 = true;
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
			string path2 = Path.Combine(path, "hts_bin");
			string[] array = new string[7] { "hts_s.bin", "hts_c.bin", "hts_g.bin", "license_status.json", "license_cache.json", "google_sheet_config.json", "tutorial_google_sheet_config.json" };
			foreach (string path3 in array)
			{
				DTMnYTlcFpL(Path.Combine(path, path3));
				DTMnYTlcFpL(Path.Combine(path2, path3));
			}
		}
		catch
		{
		}
	}

	private static void DTMnYTlcFpL(string string_1)
	{
		try
		{
			if (File.Exists(string_1))
			{
				try
				{
					File.SetAttributes(string_1, FileAttributes.Normal);
				}
				catch
				{
				}
				File.Delete(string_1);
			}
		}
		catch
		{
		}
	}

	internal static void nWenY3fRfYw()
	{
		TsUnYcItkdE();
		try
		{
			ThreadPool.QueueUserWorkItem((object? _) =>
			{
				try
				{
					bool value = BjWnYDo19to(bool_1: true, bool_2: false, out var string_);
					V94nYN45fDb($"[LicenseService] Initial online check completed. Valid: {value}, Message: {string_}");
					LicenseCommandAvailability.zQcn3fGe0is();
					wWenYX7ermo();
				}
				catch (Exception ex2)
				{
					V94nYN45fDb("[LicenseService] Error during initial online check: " + ex2.Message);
				}
			});
		}
		catch (Exception ex)
		{
			V94nYN45fDb("[LicenseService] Error scheduling initial online check: " + ex.Message);
		}
	}

	public static void U28nYZbHEE1()
	{
		//IL_0008: Expected Obj, but got I4
		PTknYFhG8GW = 1;
		lock (Dt7nYAnf5dC)
		{
			if (RxYnYkQIZoO != null)
			{
				RxYnYkQIZoO.Dispose();
				RxYnYkQIZoO = null;
			}
		}
	}

	public static void tmhnYPxmOnP()
	{
		//IL_0008: Expected Obj, but got I4
		PTknYFhG8GW = 0;
		lock (Dt7nYAnf5dC)
		{
			if (RxYnYkQIZoO == null)
			{
				RxYnYkQIZoO = new Timer(U1MnY21vNE6, null, TimeSpan.FromSeconds(10.0), OnlineCheckCacheDuration);
			}
		}
	}

	public static bool aTfnYRevXDY(out string string_1)
	{
		return BjWnYDo19to(bool_1: false, bool_2: false, out string_1);
	}

	public static bool Ge3nYJXUn7L(bool bool_1, out string string_1)
	{
		return BjWnYDo19to(bool_1, bool_2: false, out string_1);
	}

	public static bool BjWnYDo19to(bool bool_1, bool bool_2, out string string_1)
	{
#if DEBUG
		// Debug build: treat the license as always valid so every tool runs without activation.
		string_1 = "DEBUG: license bypass";
		return true;
#endif
		TsUnYcItkdE();
		try
		{
			string text = QJNnYQcOUw1();
			DateTime utcNow = DateTime.UtcNow;
			if (bool_2)
			{
				lock (dUMnYgPnI6m)
				{
					if (MvbnYa1Diwv == null || !gAdnYhnjUpu(MvbnYa1Diwv.LicensePackage))
					{
						string_1 = "Phần mềm chưa được kích hoạt trực tuyến.";
						return false;
					}
					if (!string.Equals(MvbnYa1Diwv.MachineId, text, StringComparison.OrdinalIgnoreCase))
					{
						string_1 = "Thông tin kích hoạt không khớp với máy hiện tại.";
						return false;
					}
					if (!string.Equals(MvbnYa1Diwv.Status, "active", StringComparison.OrdinalIgnoreCase))
					{
						string_1 = "License có trạng thái '" + MvbnYa1Diwv.Status + "'.";
						return false;
					}
					if (!H8inYKZunUd.HasValue || !(utcNow > H8inYKZunUd.Value) || !(utcNow - H8inYKZunUd.Value > MaxInMemorySessionLifetime))
					{
						string_1 = "Đã kích hoạt cho " + MvbnYa1Diwv.Email + ".";
						return true;
					}
					string_1 = "Phiên đăng nhập đã quá thời gian chờ. Vui lòng xác thực lại trực tuyến.";
					return false;
				}
			}
			bool flag = false;
			pUUB3n3nsrQkF5kBHIJR mvbnYa1Diwv;
			lock (dUMnYgPnI6m)
			{
				mvbnYa1Diwv = MvbnYa1Diwv;
				if (mvbnYa1Diwv == null || !string.Equals(mvbnYa1Diwv.Status, "active", StringComparison.OrdinalIgnoreCase) || !string.Equals(mvbnYa1Diwv.MachineId, text, StringComparison.OrdinalIgnoreCase) || !gAdnYhnjUpu(mvbnYa1Diwv.LicensePackage) || !H8inYKZunUd.HasValue)
				{
					flag = true;
				}
				else
				{
					TimeSpan timeSpan = ((utcNow >= H8inYKZunUd.Value) ? (utcNow - H8inYKZunUd.Value) : TimeSpan.Zero);
					TimeSpan timeSpan2 = ((!bool_1) ? OnlineCheckCacheDuration : ForcedCommandReuseWindow);
					if (timeSpan >= timeSpan2)
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				lock (dUMnYgPnI6m)
				{
					if (MvbnYa1Diwv == null || !string.Equals(MvbnYa1Diwv.Status, "active", StringComparison.OrdinalIgnoreCase) || !gAdnYhnjUpu(MvbnYa1Diwv.LicensePackage))
					{
						string_1 = "Phần mềm chưa được kích hoạt.";
						return false;
					}
					string_1 = "Đã kích hoạt cho " + MvbnYa1Diwv.Email + ".";
					return true;
				}
			}
			try
			{
				if (mvbnYa1Diwv != null && gAdnYhnjUpu(mvbnYa1Diwv.LicensePackage))
				{
					LicenseApiClient.ApiResponse apiResponse = LicenseApiClient.uBksnTfchsg(new LicenseApiClient.HeartbeatRequestDto
					{
						HardwareId = text
					}, mvbnYa1Diwv.LicensePackage);
					if (!apiResponse.success)
					{
						if (!jYsnYbg8CB9(text, mvbnYa1Diwv.Email, out string_1))
						{
							J49nYBwWipa();
							return false;
						}
						return true;
					}
					string text2 = ((string.IsNullOrWhiteSpace(apiResponse.token) || !gAdnYhnjUpu(apiResponse.token)) ? mvbnYa1Diwv.LicensePackage : apiResponse.token);
					DateTime? nullable_ = qgqnYfnyefm(apiResponse.expiry, text2) ?? mvbnYa1Diwv.Expiry;
					FvdnYvA004G(mvbnYa1Diwv.Email, mvbnYa1Diwv.Key, text2, nullable_);
					string_1 = "Đã kích hoạt cho " + mvbnYa1Diwv.Email + ".";
					return true;
				}
				if (!jYsnYbg8CB9(text, string.Empty, out string_1))
				{
					J49nYBwWipa();
					return false;
				}
				return true;
			}
			catch (Exception ex)
			{
				V94nYN45fDb("[LicenseService] Online verification failed: " + ex.Message);
				lock (dUMnYgPnI6m)
				{
					if (MvbnYa1Diwv != null && string.Equals(MvbnYa1Diwv.Status, "active", StringComparison.OrdinalIgnoreCase) && gAdnYhnjUpu(MvbnYa1Diwv.LicensePackage) && kL2nY4WCMM7 < 2)
					{
						kL2nY4WCMM7++;
						H8inYKZunUd = DateTime.UtcNow;
						string_1 = "Đã kích hoạt cho " + MvbnYa1Diwv.Email + ".";
						return true;
					}
				}
				J49nYBwWipa();
				string_1 = "Không thể kết nối tới Server để xác minh bản quyền. Vui lòng kiểm tra kết nối internet.";
				return false;
			}
		}
		catch (Exception ex2)
		{
			J49nYBwWipa();
			string_1 = "Không xác minh được trạng thái kích hoạt: " + ex2.Message;
			return false;
		}
	}

	private static bool jYsnYbg8CB9(string string_1, string string_2, out string string_3)
	{
		LicenseApiClient.ApiResponse apiResponse = LicenseApiClient.iNKsnNDkpCX(new LicenseApiClient.LoginRequestDto
		{
			HardwareId = string_1,
			MachineName = Environment.MachineName,
			RevitVersion = qV8nYWaTXO0()
		});
		if (!apiResponse.success || !gAdnYhnjUpu(apiResponse.token))
		{
			string_3 = (string.IsNullOrWhiteSpace(apiResponse.message) ? "Phần mềm chưa được kích hoạt trên Server." : apiResponse.message);
			return false;
		}
		m6SnYy2Ec5s(apiResponse.token, out var string_4, out var string_5, out var nullable_);
		if (string.IsNullOrWhiteSpace(string_4))
		{
			string_4 = (string.IsNullOrWhiteSpace(string_2) ? zGQnYSiKBws(string_1) : string_2);
		}
		DateTime? nullable_2 = qgqnYfnyefm(apiResponse.expiry, apiResponse.token) ?? nullable_;
		FvdnYvA004G(string_4, string_5, apiResponse.token, nullable_2);
		string_3 = (string.IsNullOrWhiteSpace(string_4) ? "Đã kích hoạt bản quyền trực tuyến." : ("Đã kích hoạt cho " + string_4 + "."));
		return true;
	}

	internal static void FvdnYvA004G(string string_1, string string_2, string string_3, DateTime? nullable_1)
	{
		string machineId = QJNnYQcOUw1();
		DateTime now = DateTime.Now;
		DateTime utcNow = DateTime.UtcNow;
		lock (dUMnYgPnI6m)
		{
			MvbnYa1Diwv = new pUUB3n3nsrQkF5kBHIJR
			{
				Email = (string_1 ?? string.Empty),
				MachineId = machineId,
				Key = (string_2 ?? string.Empty),
				ActivatedOn = now,
				LoadedOn = now,
				Expiry = nullable_1,
				Status = "active",
				LicenseType = "online",
				LicensePackage = (string_3 ?? string.Empty)
			};
			H8inYKZunUd = utcNow;
			kL2nY4WCMM7 = 0;
			yJQnYEBhpZP = ((!gAdnYhnjUpu(string_3)) ? 0.0 : 1.0);
		}
	}

	internal static void J49nYBwWipa()
	{
		lock (dUMnYgPnI6m)
		{
			MvbnYa1Diwv = null;
			H8inYKZunUd = null;
			kL2nY4WCMM7 = 0;
			yJQnYEBhpZP = 0.0;
		}
	}

	internal static double jK3nYGp4aqf()
	{
		lock (dUMnYgPnI6m)
		{
			if (MvbnYa1Diwv == null)
			{
				return 0.0;
			}
			if (string.Equals(MvbnYa1Diwv.Status, "active", StringComparison.OrdinalIgnoreCase))
			{
				if (gAdnYhnjUpu(MvbnYa1Diwv.LicensePackage))
				{
					return yJQnYEBhpZP;
				}
				return 0.0;
			}
			return 0.0;
		}
	}

	private static bool gAdnYhnjUpu(string? string_1)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			if (!string_1.StartsWith("eyJ", StringComparison.Ordinal))
			{
				return false;
			}
			return string_1.Split('.').Length == 3;
		}
		return false;
	}

	internal static pUUB3n3nsrQkF5kBHIJR? GmYnYwyckaw()
	{
		lock (dUMnYgPnI6m)
		{
			return MvbnYa1Diwv;
		}
	}

	public static string QJNnYQcOUw1()
	{
		if (!string.IsNullOrEmpty(yOqnYqlF8x1))
		{
			return yOqnYqlF8x1;
		}
		lock (dUMnYgPnI6m)
		{
			if (string.IsNullOrEmpty(yOqnYqlF8x1))
			{
				yOqnYqlF8x1 = MfYnY8Qj4lB();
			}
			return yOqnYqlF8x1;
		}
	}

	public static bool tOJnY6IkaNh(bool bool_1 = true)
	{
		TsUnYcItkdE();
		bool flag = false;
		DateTime utcNow = DateTime.UtcNow;
		lock (dUMnYgPnI6m)
		{
			if (MvbnYa1Diwv == null || !H8inYKZunUd.HasValue || (utcNow >= H8inYKZunUd.Value && utcNow - H8inYKZunUd.Value >= SmartOnlineInterval))
			{
				flag = true;
			}
		}
		bool flag2 = ((!flag) ? BjWnYDo19to(bool_1: false, bool_2: true, out var string_) : BjWnYDo19to(bool_1: true, bool_2: false, out string_));
		if (!flag2 & bool_1)
		{
			MessageBox.Show(string_ + "\n\nVui lòng kết nối mạng và đăng nhập tài khoản trực tuyến để sử dụng.", "License không hợp lệ", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		return flag2;
	}

	public static void FBTnYrx18Zu()
	{
		lock (dUMnYgPnI6m)
		{
			H8inYKZunUd = null;
		}
		LicenseCommandAvailability.zQcn3fGe0is();
	}

	public static void wWenYX7ermo()
	{
		lock (Dt7nYAnf5dC)
		{
			if (RxYnYkQIZoO == null)
			{
				RxYnYkQIZoO = new Timer(U1MnY21vNE6, null, OnlineCheckCacheDuration, OnlineCheckCacheDuration);
			}
		}
	}

	public static void K1qnY0M4eef()
	{
		lock (Dt7nYAnf5dC)
		{
			if (RxYnYkQIZoO != null)
			{
				RxYnYkQIZoO.Dispose();
				RxYnYkQIZoO = null;
			}
		}
	}

	private static void U1MnY21vNE6(object? object_4)
	{
		try
		{
			if (PTknYFhG8GW != null)
			{
				return;
			}
			lock (dUMnYgPnI6m)
			{
				if (MvbnYa1Diwv == null)
				{
					return;
				}
			}
			BjWnYDo19to(bool_1: true, bool_2: false, out var _);
			LicenseCommandAvailability.zQcn3fGe0is();
		}
		catch (Exception ex)
		{
			V94nYN45fDb("[LicenseService] Error in background check: " + ex.Message);
		}
	}

	private static DateTime? qgqnYfnyefm(string? string_1, string? string_2)
	{
		if (string.IsNullOrWhiteSpace(string_1) || !DateTime.TryParseExact(string_1.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return srRnYIPWy0S(string_2 ?? string.Empty);
		}
		return result;
	}

	public static DateTime? srRnYIPWy0S(string string_1)
	{
		m6SnYy2Ec5s(string_1, out var _, out var _, out var nullable_);
		return nullable_;
	}

	internal static void m6SnYy2Ec5s(string string_1, out string string_2, out string string_3, out DateTime? nullable_1)
	{
		string_2 = string.Empty;
		string_3 = string.Empty;
		nullable_1 = null;
		if (string.IsNullOrWhiteSpace(string_1))
		{
			return;
		}
		try
		{
			string[] array = string_1.Split('.');
			if (array.Length < 2)
			{
				return;
			}
			string text = array[1].Replace('-', '+').Replace('_', '/');
			int num = text.Length % 4;
			if (num == 2)
			{
				text += "==";
			}
			else if (num == 3)
			{
				text += "=";
			}
			byte[] bytes = Convert.FromBase64String(text);
			string input = Encoding.UTF8.GetString(bytes);
			Match match = Regex.Match(input, "\"license_key\"\\s*:\\s*\"([^\"]+)\"");
			if (match.Success)
			{
				string_3 = match.Groups[1].Value;
			}
			Match match2 = Regex.Match(input, "\"(?:email|Email)\"\\s*:\\s*\"([^\"]+)\"");
			object obj;
			if (match2.Success)
			{
				string value = match2.Groups[1].Value;
				if (value == null)
				{
					obj = null;
				}
				else
				{
					obj = value.Trim();
					if (obj != null)
					{
						goto IL_009a;
					}
				}
				obj = string.Empty;
				goto IL_009a;
			}
			goto IL_00be;
			IL_009a:
			string text2 = (string)obj;
			if (text2.Contains("@") && !string.Equals(text2, QJNnYQcOUw1(), StringComparison.OrdinalIgnoreCase))
			{
				string_2 = text2;
			}
			goto IL_00be;
			IL_00be:
			Match match3 = Regex.Match(input, "\"Expiry\"\\s*:\\s*\"([^\"]+)\"");
			if (match3.Success && DateTime.TryParseExact(match3.Groups[1].Value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
			{
				nullable_1 = result;
			}
		}
		catch
		{
		}
	}

	private static string zGQnYSiKBws(string string_1)
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "hts_bin", "hts_p.bin");
			if (!File.Exists(path))
			{
				return string.Empty;
			}
			Match match = Regex.Match(File.ReadAllText(path, Encoding.UTF8), "\"Email\"\\s*:\\s*\"([^\"]+)\"");
			object obj;
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				if (value == null)
				{
					obj = null;
				}
				else
				{
					obj = value.Trim();
					if (obj != null)
					{
						goto IL_006b;
					}
				}
				obj = string.Empty;
				goto IL_006b;
			}
			goto end_IL_0001;
			IL_006b:
			string text = (string)obj;
			if (!string.IsNullOrWhiteSpace(text) && !string.Equals(text, string_1, StringComparison.OrdinalIgnoreCase))
			{
				return text;
			}
			end_IL_0001:;
		}
		catch
		{
		}
		return string.Empty;
	}

	private static string qV8nYWaTXO0()
	{
		try
		{
			Version? version = typeof(Document).Assembly.GetName().Version;
			object obj;
			if ((object)version == null)
			{
				obj = null;
			}
			else
			{
				obj = version.Major.ToString();
				if (obj != null)
				{
					goto IL_0038;
				}
			}
			obj = "Unknown";
			goto IL_0038;
			IL_0038:
			return (string)obj;
		}
		catch
		{
			return "Unknown";
		}
	}

	private static string MfYnY8Qj4lB()
	{
		string text = U6PnY58HWeM();
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			string text2 = PbInY72OW4b("Win32_ComputerSystemProduct", "UUID");
			if (!string.IsNullOrWhiteSpace(text2))
			{
				text2 = text2.Replace(" ", string.Empty).Replace("-", string.Empty);
				stringBuilder.Append(text2);
				stringBuilder.Append("|");
			}
			string value = PbInY72OW4b("Win32_BaseBoard", "SerialNumber");
			if (!string.IsNullOrWhiteSpace(value))
			{
				stringBuilder.Append(value);
				stringBuilder.Append("|");
			}
			string value2 = PbInY72OW4b("Win32_BIOS", "SerialNumber");
			if (!string.IsNullOrWhiteSpace(value2))
			{
				stringBuilder.Append(value2);
				stringBuilder.Append("|");
			}
			List<string> list = b0KnYOainIf("Win32_Processor", "ProcessorId");
			if (list.Count > 0)
			{
				foreach (string item in list)
				{
					stringBuilder.Append(item);
					stringBuilder.Append("|");
				}
			}
		}
		catch
		{
		}
		if (stringBuilder.Length == 0)
		{
			stringBuilder.Append(Environment.MachineName);
			stringBuilder.Append("|");
			stringBuilder.Append(Environment.UserDomainName);
			stringBuilder.Append("|");
		}
		string input = stringBuilder.ToString().ToUpperInvariant();
		input = Regex.Replace(input, "\\s+", string.Empty);
		using SHA256 sHA = SHA256.Create();
		byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(input));
		string VMa3njF1Cb3 = BitConverter.ToString(array).Replace("-", string.Empty).ToUpperInvariant();
		return string.Join("-", from i in Enumerable.Range(0, 4)
			select VMa3njF1Cb3.Substring(i * 8, 8));
	}

	private static string U6PnY58HWeM()
	{
		string text = vw5nYul6QUJ(RegistryView.Registry64);
		if (string.IsNullOrWhiteSpace(text))
		{
			return vw5nYul6QUJ(RegistryView.Registry32);
		}
		return text;
	}

	private static string vw5nYul6QUJ(RegistryView registryView_0)
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, registryView_0);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\SQMClient");
			string text = YHynY1VAgOP(registryKey2?.GetValue("MachineId") as string);
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private static string YHynY1VAgOP(string? value)
	{
		string text = NormalizeString(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		text = text.Trim();
		text = text.Trim('{', '}');
		text = text.ToUpperInvariant();
		return Regex.Replace(text, "\\s+", string.Empty);
	}

	private static string PbInY72OW4b(string string_1, string string_2)
	{
		List<string> list = b0KnYOainIf(string_1, string_2);
		if (list.Count <= 0)
		{
			return string.Empty;
		}
		return list[0];
	}

	private static List<string> b0KnYOainIf(string string_1, string string_2)
	{
		List<string> list = new List<string>();
		try
		{
			dynamic val = new ManagementObjectSearcher("SELECT " + string_2 + " FROM " + string_1);
			dynamic val2 = val.Get();
			foreach (dynamic item in val2)
			{
				dynamic val3 = item[string_2];
				if (!((val3 == null) ? true : false))
				{
					dynamic val4 = LicenseGuard.NormalizeString(val3.ToString());
					if (!string.IsNullOrWhiteSpace(val4) && !string.Equals(val4, "To Be Filled By O.E.M.", StringComparison.OrdinalIgnoreCase) && !string.Equals(val4, "Default string", StringComparison.OrdinalIgnoreCase) && !string.Equals(val4, "Not Specified", StringComparison.OrdinalIgnoreCase))
					{
						val4 = val4.ToUpperInvariant().Trim();
						list.Add(val4);
					}
				}
			}
			list.Sort(StringComparer.Ordinal);
		}
		catch
		{
		}
		return list;
	}

	private static string NormalizeString(string? value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in value)
		{
			if (c != '\0')
			{
				stringBuilder.Append(c);
			}
		}
		string input = stringBuilder.ToString().Trim();
		input = Regex.Replace(input, "\\s+", " ");
		if (input.Length > 30 && input.Contains('-'))
		{
			input = input.ToUpperInvariant();
			input = Regex.Replace(input, "\\s+", string.Empty);
		}
		return input;
	}

	static LicenseGuard()
	{
		//IL_0036: Expected Obj, but got I4
		dUMnYgPnI6m = new object();
		yJQnYEBhpZP = 0.0;
		kL2nY4WCMM7 = 0;
		Y5rnYoBrKD1 = false;
		Dt7nYAnf5dC = new object();
		PTknYFhG8GW = 0;
	}

	internal static bool HD4INvwVISFKbnd84PTV()
	{
		return aF0ojuwVfx9A5HKpngYS == null;
	}
}
