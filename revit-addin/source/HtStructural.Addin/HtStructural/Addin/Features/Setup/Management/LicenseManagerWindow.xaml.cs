using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.Management;

public partial class LicenseManagerWindow : BaseWindow, IComponentConnector
{
	private sealed class UserProfile
	{
		internal static object UvtO9trBef8ri1L2Eo7G;

		[JsonProperty("Name")]
		public string Name { get; set; } = string.Empty;

		[JsonProperty("UserName")]
		public string UserName { get; set; } = string.Empty;

		[JsonProperty("Email")]
		public string Email { get; set; } = string.Empty;

		[JsonProperty("Phone")]
		public string Phone { get; set; } = string.Empty;

		[JsonProperty("Key")]
		public string Key { get; set; } = string.Empty;

		internal static bool z5iB3arBlFl5bEuvuPP0()
		{
			return UvtO9trBef8ri1L2Eo7G == null;
		}
	}

	private readonly UIApplication? TMw7zS59eG;

	private readonly string FLrOV0BsiN;

	private readonly string JBkOnOnqZ5;

	private bool wHcOshGh76;

	[CompilerGenerated]
	private bool kl1OH9YL9X;

	private bool fjQOU7xxBr;

	internal static object K0qWSqhODXo3JJG5dvmq;

	public bool IsActivated
	{
		[CompilerGenerated]
		get
		{
			return kl1OH9YL9X;
		}
		[CompilerGenerated]
		private set
		{
			kl1OH9YL9X = value;
		}
	}

	public LicenseManagerWindow(UIApplication? uiapplication_1 = null)
	{
		TMw7zS59eG = uiapplication_1;
		InitializeComponent();
		InputMethod.SetIsInputMethodEnabled((DependencyObject)(object)this, value: true);
		if (TxtF2 != null)
		{
			InputMethod.SetIsInputMethodEnabled((DependencyObject)TxtF2, value: true);
		}
		if (TxtF1 != null)
		{
			InputMethod.SetIsInputMethodEnabled((DependencyObject)TxtF1, value: true);
		}
		if (TxtF3 != null)
		{
			InputMethod.SetIsInputMethodEnabled((DependencyObject)TxtF3, value: true);
		}
		FLrOV0BsiN = LicenseGuard.QJNnYQcOUw1();
		TxtF4.Text = FLrOV0BsiN;
		if (LblS1 != null)
		{
			LblS1.Text = "1. Nhập đầy đủ Họ tên, Email và Số điện thoại.\n2. Nhấn 'Gửi yêu cầu đăng ký' để gửi thông tin thiết bị lên hệ thống Server.\n3. Sau khi Quản trị viên phê duyệt, nhấn 'Đăng nhập' để kích hoạt bản quyền.";
		}
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "hts_bin");
		JBkOnOnqZ5 = Path.Combine(path, "hts_p.bin");
		KFG7qdXJdn();
		toN7gNlGf6();
		DkJ7YrdF5u();
		PZW7kx7o4M();
	}

	private static void KFG7qdXJdn()
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "hts_p.bin");
			if (File.Exists(path))
			{
				try
				{
					File.Delete(path);
				}
				catch
				{
				}
			}
			string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
			if (string.IsNullOrEmpty(directoryName))
			{
				return;
			}
			string[] array = new string[6] { "hts_s.bin", "hts_c.bin", "hts_p.bin", "license_status.json", "license_cache.json", "user_profile.json" };
			foreach (string path2 in array)
			{
				string path3 = Path.Combine(directoryName, path2);
				if (File.Exists(path3))
				{
					try
					{
						File.Delete(path3);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}

	private void toN7gNlGf6()
	{
		try
		{
			Assembly assembly = typeof(LicenseManagerWindow).Assembly;
			string text = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
			if (!string.IsNullOrEmpty(text))
			{
				int num = text.IndexOf('+');
				if (num > 0)
				{
					text = text.Substring(0, num);
				}
			}
			Version version = assembly.GetName().Version;
			string text2;
			if (string.IsNullOrWhiteSpace(text))
			{
				text2 = ((!(version != null)) ? "v1.0.0" : $"v{version.Major}.{version.Minor}.{version.Build}");
			}
			else
			{
				text2 = "v" + text;
			}
			DateTime? dateTime = null;
			try
			{
				if (!string.IsNullOrEmpty(assembly.Location) && File.Exists(assembly.Location))
				{
					dateTime = File.GetLastWriteTime(assembly.Location);
				}
			}
			catch
			{
			}
			if (AppVersionTextBlock != null)
			{
				AppVersionTextBlock.Text = (dateTime.HasValue ? $"{text2}  (build {dateTime.Value:dd/MM/yyyy HH:mm})" : text2);
			}
			if (PlatformInfoTextBlock != null)
			{
				string frameworkDescription = RuntimeInformation.FrameworkDescription;
				PlatformInfoTextBlock.Text = "Revit 2024 · .NET Framework 4.8 (" + frameworkDescription + ")";
			}
		}
		catch
		{
		}
	}

	private void G8d7awgwY1(object sender, TextChangedEventArgs e)
	{
		if (TxtF5 != null && TxtF1 != null)
		{
			TxtF5.Text = ((System.Windows.Controls.TextBox)TxtF1).Text;
		}
	}

	private void xt67Kh9kHC(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(FLrOV0BsiN))
			{
				Clipboard.SetText(FLrOV0BsiN);
				UPk7tbxnLn("Đã sao chép mã máy vào Clipboard.", Brushes.DarkGreen);
			}
		}
		catch (Exception ex)
		{
			UPk7tbxnLn("Không thể sao chép mã máy: " + ex.Message, Brushes.DarkRed);
		}
	}

	private void h0y7EgW7Se(object sender, RoutedEventArgs e)
	{
		if (wHcOshGh76)
		{
			return;
		}
		string text = ((System.Windows.Controls.TextBox)TxtF2).Text;
		object obj;
		if (text == null)
		{
			obj = null;
		}
		else
		{
			obj = text.Trim();
			if (obj != null)
			{
				goto IL_0102;
			}
		}
		obj = string.Empty;
		goto IL_0102;
		IL_0102:
		string aI7Tg2XCG8B = (string)obj;
		string text2 = ((System.Windows.Controls.TextBox)TxtF1).Text;
		object obj2;
		if (text2 != null)
		{
			obj2 = text2.Trim();
			if (obj2 != null)
			{
				goto IL_0124;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = string.Empty;
		goto IL_0124;
		IL_0124:
		string MsRTg0EkQsm = (string)obj2;
		string text3 = ((System.Windows.Controls.TextBox)TxtF3).Text;
		object obj3;
		if (text3 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = text3.Trim();
			if (obj3 != null)
			{
				goto IL_0140;
			}
		}
		obj3 = string.Empty;
		goto IL_0140;
		IL_0087:
		string string_;
		string string_2;
		string string_3;
		object obj4;
		PAo7FqPhOJ(string_, string_2, string_3, (string?)obj4);
		TxtF5.Text = MsRTg0EkQsm;
		wHcOshGh76 = true;
		((UIElement)BtnA2).IsEnabled = false;
		UPk7tbxnLn("Đang gửi yêu cầu đăng ký lên hệ thống Server...", Brushes.DarkBlue);
		string VTITgrmJsof = FLrOV0BsiN;
		string U4lTgXs0hXt = Environment.MachineName;
		string kf2TgfYCjEv;
		Task.Run(() =>
		{
			LicenseApiClient.DeviceRequestDto object_ = new LicenseApiClient.DeviceRequestDto
			{
				HardwareId = VTITgrmJsof,
				MachineName = U4lTgXs0hXt,
				Email = MsRTg0EkQsm,
				FullName = aI7Tg2XCG8B,
				Phone = kf2TgfYCjEv,
				RevitVersion = "2024+"
			};
			LicenseApiClient.ApiResponse SmUTgSifukK = LicenseApiClient.FMlsnjfNRom(object_);
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				wHcOshGh76 = false;
				((UIElement)BtnA2).IsEnabled = true;
				if (!SmUTgSifukK.success)
				{
					UPk7tbxnLn("Gửi yêu cầu thất bại: " + SmUTgSifukK.message, Brushes.DarkRed);
				}
				else
				{
					UPk7tbxnLn(SmUTgSifukK.message + "\nVui lòng chờ Admin phê duyệt và bấm Đăng nhập!", Brushes.DarkGreen);
					MessageBox.Show(SmUTgSifukK.message + "\n\nVui lòng thông báo cho Quản trị viên để được phê duyệt tài khoản.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
			}), Array.Empty<object>());
		});
		return;
		IL_0140:
		kf2TgfYCjEv = (string)obj3;
		if (string.IsNullOrWhiteSpace(MsRTg0EkQsm))
		{
			UPk7tbxnLn("Vui lòng nhập Email trước khi gửi yêu cầu.", Brushes.DarkRed);
			((UIElement)TxtF1).Focus();
			return;
		}
		if (string.IsNullOrWhiteSpace(aI7Tg2XCG8B))
		{
			UPk7tbxnLn("Vui lòng nhập Họ tên trước khi gửi yêu cầu.", Brushes.DarkRed);
			((UIElement)TxtF2).Focus();
			return;
		}
		if (!string.IsNullOrWhiteSpace(kf2TgfYCjEv))
		{
			string_ = aI7Tg2XCG8B;
			string_2 = MsRTg0EkQsm;
			string_3 = kf2TgfYCjEv;
			string text4 = TxtF6.Text;
			if (text4 != null)
			{
				obj4 = text4.Trim();
				if (obj4 != null)
				{
					goto IL_0087;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = string.Empty;
			goto IL_0087;
		}
		UPk7tbxnLn("Vui lòng nhập Số điện thoại trước khi gửi yêu cầu.", Brushes.DarkRed);
		((UIElement)TxtF3).Focus();
	}

	private void yIh74AsiV2(object sender, RoutedEventArgs e)
	{
		if (wHcOshGh76)
		{
			return;
		}
		string text = ((System.Windows.Controls.TextBox)TxtF1).Text;
		object obj;
		if (text == null)
		{
			obj = null;
		}
		else
		{
			obj = text.Trim();
			if (obj != null)
			{
				goto IL_0024;
			}
		}
		obj = string.Empty;
		goto IL_0024;
		IL_005b:
		object obj2;
		string text2 = (string)obj2;
		string text3;
		if (string.IsNullOrWhiteSpace(text3))
		{
			UPk7tbxnLn("Vui lòng nhập Email trong phần thông tin người dùng.", Brushes.DarkRed);
			((UIElement)TxtF1).Focus();
			return;
		}
		string text4;
		if (string.IsNullOrWhiteSpace(text4) && string.IsNullOrWhiteSpace(text3) && string.IsNullOrWhiteSpace(text2))
		{
			goto IL_0082;
		}
		string text5 = TxtF6.Text;
		object obj3;
		if (text5 != null)
		{
			obj3 = text5.Trim();
			if (obj3 != null)
			{
				goto IL_00ba;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = string.Empty;
		goto IL_00ba;
		IL_0041:
		object obj4;
		text4 = (string)obj4;
		string text6 = ((System.Windows.Controls.TextBox)TxtF3).Text;
		if (text6 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = text6.Trim();
			if (obj2 != null)
			{
				goto IL_005b;
			}
		}
		obj2 = string.Empty;
		goto IL_005b;
		IL_0082:
		TxtF5.Text = text3;
		yhI7oBcLrr(text3, text4, text2);
		return;
		IL_00ba:
		PAo7FqPhOJ(text4, text3, text2, (string?)obj3);
		goto IL_0082;
		IL_0024:
		text3 = (string)obj;
		string text7 = ((System.Windows.Controls.TextBox)TxtF2).Text;
		if (text7 != null)
		{
			obj4 = text7.Trim();
			if (obj4 != null)
			{
				goto IL_0041;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = string.Empty;
		goto IL_0041;
	}

	private void yhI7oBcLrr(string string_2, string string_3, string string_4)
	{
		wHcOshGh76 = true;
		((UIElement)BtnA3).IsEnabled = false;
		UPk7tbxnLn("Đang kết nối đến máy chủ bản quyền...", Brushes.DarkBlue);
		string XjfTg54HmWj = FLrOV0BsiN;
		string tFnTguWEaya = Environment.MachineName;
		Task.Run(() =>
		{
			LicenseApiClient.LoginRequestDto object_ = new LicenseApiClient.LoginRequestDto
			{
				HardwareId = XjfTg54HmWj,
				MachineName = tFnTguWEaya,
				RevitVersion = "2024+"
			};
			LicenseApiClient.ApiResponse n3CTgamt2pL = LicenseApiClient.iNKsnNDkpCX(object_);
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				wHcOshGh76 = false;
				((UIElement)BtnA3).IsEnabled = true;
				if (!n3CTgamt2pL.success)
				{
					LicenseGuard.J49nYBwWipa();
					LicenseCommandAvailability.zQcn3fGe0is();
					IsActivated = false;
					TxtF6.Text = string.Empty;
					UPk7tbxnLn("Đăng nhập thất bại: " + n3CTgamt2pL.message, Brushes.DarkRed);
					if (LblS3 != null)
					{
						LblS3.Text = "Hạn sử dụng: Chưa thiết lập";
						LblS3.Foreground = Brushes.Gray;
					}
					return;
				}
				LicenseGuard.m6SnYy2Ec5s(n3CTgamt2pL.token, out var string_5, out var string_6, out var nullable_);
				DateTime? dateTime = null;
				dateTime = ((string.IsNullOrWhiteSpace(n3CTgamt2pL.expiry) || !DateTime.TryParseExact(n3CTgamt2pL.expiry.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result)) ? nullable_ : new DateTime?(result));
				string text = ((string.IsNullOrWhiteSpace(string_5) || string_5.IndexOf('@') <= 0 || string.Equals(string_5, FLrOV0BsiN, StringComparison.OrdinalIgnoreCase)) ? string_2 : string_5);
				object obj;
				if (!string.IsNullOrWhiteSpace(string_3))
				{
					obj = string_3;
				}
				else
				{
					string text2 = ((System.Windows.Controls.TextBox)TxtF2).Text;
					if (text2 == null)
					{
						obj = null;
					}
					else
					{
						obj = text2.Trim();
						if (obj != null)
						{
							goto IL_0243;
						}
					}
					obj = string.Empty;
				}
				goto IL_0243;
				IL_0243:
				string text3 = (string)obj;
				object obj2;
				if (string.IsNullOrWhiteSpace(string_4))
				{
					string text4 = ((System.Windows.Controls.TextBox)TxtF3).Text;
					if (text4 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = text4.Trim();
						if (obj2 != null)
						{
							goto IL_0104;
						}
					}
					obj2 = string.Empty;
				}
				else
				{
					obj2 = string_4;
				}
				goto IL_0104;
				IL_0104:
				string text5 = (string)obj2;
				if (!string.IsNullOrWhiteSpace(text) && !string.Equals(text, FLrOV0BsiN, StringComparison.OrdinalIgnoreCase))
				{
					((System.Windows.Controls.TextBox)TxtF1).Text = text;
					TxtF5.Text = text;
				}
				if (!string.IsNullOrWhiteSpace(string_6))
				{
					TxtF6.Text = string_6;
				}
				PAo7FqPhOJ(text3, text, text5, string_6);
				LicenseGuard.FvdnYvA004G(text, string_6, n3CTgamt2pL.token ?? string.Empty, dateTime);
				LicenseCommandAvailability.zQcn3fGe0is();
				IsActivated = true;
				string text6 = "Đăng nhập và kích hoạt Trực tuyến (Online) thành công!\n";
				if (!string.IsNullOrWhiteSpace(text3))
				{
					text6 = text6 + "Người dùng: " + text3 + "\n";
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					text6 = text6 + "Email: " + text + "\n";
				}
				if (!string.IsNullOrWhiteSpace(text5))
				{
					text6 = text6 + "Số điện thoại: " + text5 + "\n";
				}
				text6 = ((!dateTime.HasValue) ? (text6 + "Hạn sử dụng: Vĩnh viễn") : (text6 + $"Hạn sử dụng: {dateTime.Value:dd/MM/yyyy}"));
				UPk7tbxnLn(text6, Brushes.DarkGreen);
				lBY7AwKSLD(dateTime);
			}), Array.Empty<object>());
		});
	}

	private void PZW7kx7o4M()
	{
		LicenseGuard.pUUB3n3nsrQkF5kBHIJR pUUB3n3nsrQkF5kBHIJR = LicenseGuard.GmYnYwyckaw();
		if (pUUB3n3nsrQkF5kBHIJR == null || !string.Equals(pUUB3n3nsrQkF5kBHIJR.Status, "active", StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(pUUB3n3nsrQkF5kBHIJR.LicensePackage))
		{
			IsActivated = false;
			UPk7tbxnLn("Trạng thái: Chưa đăng nhập phiên trực tuyến. Vui lòng bấm Đăng nhập để xác thực với máy chủ.", Brushes.DarkOrange);
			if (LblS3 != null)
			{
				LblS3.Text = "Hạn sử dụng: Chưa thiết lập";
				LblS3.Foreground = Brushes.Gray;
			}
			return;
		}
		IsActivated = true;
		object obj;
		if (string.IsNullOrWhiteSpace(pUUB3n3nsrQkF5kBHIJR.Email) || pUUB3n3nsrQkF5kBHIJR.Email.IndexOf('@') <= 0 || string.Equals(pUUB3n3nsrQkF5kBHIJR.Email, FLrOV0BsiN, StringComparison.OrdinalIgnoreCase))
		{
			string text = ((System.Windows.Controls.TextBox)TxtF1).Text;
			if (text != null)
			{
				obj = text.Trim();
				if (obj != null)
				{
					goto IL_0089;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_0089;
		}
		string text2 = pUUB3n3nsrQkF5kBHIJR.Email;
		((System.Windows.Controls.TextBox)TxtF1).Text = text2;
		TxtF5.Text = text2;
		goto IL_009b;
		IL_0089:
		text2 = (string)obj;
		if (string.IsNullOrWhiteSpace(text2) || string.Equals(text2, FLrOV0BsiN, StringComparison.OrdinalIgnoreCase))
		{
			text2 = string.Empty;
		}
		else
		{
			TxtF5.Text = text2;
			pUUB3n3nsrQkF5kBHIJR.Email = text2;
		}
		goto IL_009b;
		IL_00d2:
		object obj2;
		string text3 = (string)obj2;
		string text4 = ((System.Windows.Controls.TextBox)TxtF3).Text;
		object obj3;
		if (text4 != null)
		{
			obj3 = text4.Trim();
			if (obj3 != null)
			{
				goto IL_00f0;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = string.Empty;
		goto IL_00f0;
		IL_009b:
		if (!string.IsNullOrWhiteSpace(pUUB3n3nsrQkF5kBHIJR.Key))
		{
			TxtF6.Text = pUUB3n3nsrQkF5kBHIJR.Key;
		}
		string text5 = ((System.Windows.Controls.TextBox)TxtF2).Text;
		if (text5 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = text5.Trim();
			if (obj2 != null)
			{
				goto IL_00d2;
			}
		}
		obj2 = string.Empty;
		goto IL_00d2;
		IL_00f0:
		string text6 = (string)obj3;
		string text7 = "Trạng thái: Đã kích hoạt bản quyền trực tuyến.\n";
		if (!string.IsNullOrWhiteSpace(text3))
		{
			text7 = text7 + "Người dùng: " + text3 + "\n";
		}
		if (!string.IsNullOrWhiteSpace(text2))
		{
			text7 = text7 + "Email: " + text2 + "\n";
		}
		if (!string.IsNullOrWhiteSpace(text6))
		{
			text7 = text7 + "Số điện thoại: " + text6 + "\n";
		}
		text7 = (pUUB3n3nsrQkF5kBHIJR.Expiry.HasValue ? (text7 + $"Hạn sử dụng: {pUUB3n3nsrQkF5kBHIJR.Expiry.Value:dd/MM/yyyy}") : (text7 + "Hạn sử dụng: Không giới hạn"));
		UPk7tbxnLn(text7, Brushes.DarkGreen);
		lBY7AwKSLD(pUUB3n3nsrQkF5kBHIJR.Expiry);
	}

	private void lBY7AwKSLD(DateTime? nullable_0)
	{
		if (LblS3 != null)
		{
			if (!nullable_0.HasValue)
			{
				LblS3.Text = "Hạn sử dụng: Không giới hạn";
				LblS3.Foreground = Brushes.DarkGreen;
				return;
			}
			DateTime date = nullable_0.Value.Date;
			int num = (int)(date - DateTime.Now.Date).TotalDays;
			LblS3.Text = ((num < 0) ? $"Hạn sử dụng: {date:dd/MM/yyyy} (Đã xác thực Server)" : $"Hạn sử dụng: {date:dd/MM/yyyy} (Còn {num} ngày)");
			LblS3.Foreground = Brushes.DarkGreen;
		}
	}

	private void PAo7FqPhOJ(string string_2, string string_3, string string_4, string? key = null)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(JBkOnOnqZ5);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string text = (string_3 ?? string.Empty).Trim();
			if (string.Equals(text, FLrOV0BsiN, StringComparison.OrdinalIgnoreCase))
			{
				text = string.Empty;
			}
			string contents = JsonConvert.SerializeObject(new UserProfile
			{
				Name = (string_2 ?? string.Empty).Trim(),
				UserName = (string_2 ?? string.Empty).Trim(),
				Email = text,
				Phone = (string_4 ?? string.Empty).Trim(),
				Key = (key ?? TxtF6.Text ?? string.Empty).Trim()
			}, Formatting.Indented);
			File.WriteAllText(JBkOnOnqZ5, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	private void DkJ7YrdF5u()
	{
		try
		{
			if (!File.Exists(JBkOnOnqZ5))
			{
				return;
			}
			byte[] array = File.ReadAllBytes(JBkOnOnqZ5);
			if (array.Length == 0)
			{
				return;
			}
			string text = Encoding.UTF8.GetString(array).Trim();
			if (!text.StartsWith("{", StringComparison.Ordinal))
			{
				text = dIO7paGOxB(array);
			}
			UserProfile userProfile = JsonConvert.DeserializeObject<UserProfile>(text);
			if (userProfile == null)
			{
				return;
			}
			object obj;
			if (string.IsNullOrWhiteSpace(userProfile.Name))
			{
				string userName = userProfile.UserName;
				if (userName != null)
				{
					obj = userName.Trim();
					if (obj != null)
					{
						goto IL_00d1;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
			}
			else
			{
				obj = userProfile.Name.Trim();
			}
			goto IL_00d1;
			IL_00d1:
			string text2 = (string)obj;
			if (!string.IsNullOrWhiteSpace(text2))
			{
				((System.Windows.Controls.TextBox)TxtF2).Text = text2;
			}
			string email = userProfile.Email;
			object obj2;
			if (email != null)
			{
				obj2 = email.Trim();
				if (obj2 != null)
				{
					goto IL_006f;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = string.Empty;
			goto IL_006f;
			IL_006f:
			string text3 = (string)obj2;
			if (!string.IsNullOrWhiteSpace(text3) && !string.Equals(text3, FLrOV0BsiN, StringComparison.OrdinalIgnoreCase))
			{
				((System.Windows.Controls.TextBox)TxtF1).Text = text3;
				TxtF5.Text = text3;
			}
			if (!string.IsNullOrWhiteSpace(userProfile.Phone))
			{
				((System.Windows.Controls.TextBox)TxtF3).Text = userProfile.Phone.Trim();
			}
			if (!string.IsNullOrWhiteSpace(userProfile.Key) && string.IsNullOrWhiteSpace(TxtF6.Text))
			{
				TxtF6.Text = userProfile.Key.Trim();
			}
		}
		catch
		{
		}
	}

	private static byte[] q9a7dvkj8w(string string_2)
	{
		using Aes aes = Aes.Create();
		byte[] array = new byte[32];
		byte[] bytes = Encoding.UTF8.GetBytes("HtStruct_SecretKey_2025_Security!");
		Array.Copy(bytes, array, Math.Min(bytes.Length, 32));
		aes.Key = array;
		aes.IV = new byte[16]
		{
			72, 116, 83, 116, 114, 117, 99, 116, 95, 73,
			86, 95, 50, 48, 50, 53
		};
		using ICryptoTransform transform = aes.CreateEncryptor(aes.Key, aes.IV);
		using MemoryStream memoryStream = new MemoryStream();
		using (CryptoStream stream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
		{
			using StreamWriter streamWriter = new StreamWriter(stream, Encoding.UTF8);
			streamWriter.Write(string_2);
		}
		return memoryStream.ToArray();
	}

	private static string dIO7paGOxB(byte[] byte_0)
	{
		using Aes aes = Aes.Create();
		byte[] array = new byte[32];
		byte[] bytes = Encoding.UTF8.GetBytes("HtStruct_SecretKey_2025_Security!");
		Array.Copy(bytes, array, Math.Min(bytes.Length, 32));
		aes.Key = array;
		aes.IV = new byte[16]
		{
			72, 116, 83, 116, 114, 117, 99, 116, 95, 73,
			86, 95, 50, 48, 50, 53
		};
		using ICryptoTransform transform = aes.CreateDecryptor(aes.Key, aes.IV);
		using MemoryStream stream = new MemoryStream(byte_0);
		using CryptoStream stream2 = new CryptoStream(stream, transform, CryptoStreamMode.Read);
		using StreamReader streamReader = new StreamReader(stream2, Encoding.UTF8);
		return streamReader.ReadToEnd();
	}

	private void UPk7tbxnLn(string string_2, Brush brush_0)
	{
		if (LblS2 != null)
		{
			LblS2.Text = string_2;
			LblS2.Foreground = brush_0;
		}
	}


	internal static bool BPcjephObWFYwOvVWlCy()
	{
		return K0qWSqhODXo3JJG5dvmq == null;
	}
}
