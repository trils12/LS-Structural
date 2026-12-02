using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HtStructural.Addin.Features.Setup.Management;

internal static class LicenseApiClient
{
	internal sealed class DeviceRequestDto
	{
		private static object rwdm2Br5f4moFVyK2yNH;

		[JsonPropertyName("HardwareId")]
		public string HardwareId { get; set; } = string.Empty;

		[JsonPropertyName("MachineName")]
		public string MachineName { get; set; } = string.Empty;

		[JsonPropertyName("RevitVersion")]
		public string RevitVersion { get; set; } = string.Empty;

		[JsonPropertyName("Email")]
		public string Email { get; set; } = string.Empty;

		[JsonPropertyName("FullName")]
		public string FullName { get; set; } = string.Empty;

		[JsonPropertyName("Phone")]
		public string Phone { get; set; } = string.Empty;

		internal static bool VJATDCr5IbOuIu3wrh5M()
		{
			return rwdm2Br5f4moFVyK2yNH == null;
		}
	}

	internal sealed class LoginRequestDto
	{
		internal static object Vg1aHtr5SCX7uj0704qF;

		[JsonPropertyName("HardwareId")]
		public string HardwareId { get; set; } = string.Empty;

		[JsonPropertyName("MachineName")]
		public string MachineName { get; set; } = string.Empty;

		[JsonPropertyName("RevitVersion")]
		public string RevitVersion { get; set; } = string.Empty;

		internal static bool Byf7Fur5WdqPDbi7EaQX()
		{
			return Vg1aHtr5SCX7uj0704qF == null;
		}
	}

	internal sealed class ActivationRequestDto
	{
		internal static object bowjyBr55WNLQMWG3LUN;

		[JsonPropertyName("LicenseKey")]
		public string LicenseKey { get; set; } = string.Empty;

		[JsonPropertyName("HardwareId")]
		public string HardwareId { get; set; } = string.Empty;

		[JsonPropertyName("MachineName")]
		public string MachineName { get; set; } = string.Empty;

		[JsonPropertyName("RevitVersion")]
		public string RevitVersion { get; set; } = string.Empty;

		[JsonPropertyName("Email")]
		public string? Email { get; set; }

		[JsonPropertyName("FullName")]
		public string? FullName { get; set; }

		[JsonPropertyName("Phone")]
		public string? Phone { get; set; }

		internal static bool auDf2Cr5uluk0StyocAi()
		{
			return bowjyBr55WNLQMWG3LUN == null;
		}
	}

	internal sealed class HeartbeatRequestDto
	{
		private static object vmtCPPr57TZrrVWgG3g9;

		[JsonPropertyName("HardwareId")]
		public string HardwareId { get; set; } = string.Empty;

		internal static bool O2vZqtr5OT7RkrcsnCCL()
		{
			return vmtCPPr57TZrrVWgG3g9 == null;
		}
	}

	internal sealed class ApiResponse
	{
		internal static object dieZvWr5gX4yHI347uHr;

		[JsonPropertyName("success")]
		public bool success { get; set; }

		[JsonPropertyName("message")]
		public string message { get; set; } = string.Empty;

		[JsonPropertyName("token")]
		public string token { get; set; } = string.Empty;

		[JsonPropertyName("expiry")]
		public string expiry { get; set; } = string.Empty;

		internal static bool SZ3Yobr5aIYcxQCp8WKu()
		{
			return dieZvWr5gX4yHI347uHr == null;
		}
	}

	private static HttpClient? R5nsnBRbJ2p;

	internal static object hqfIAvwsKBmGuDdsyF0N;

	private static HttpClient IcAsnmtTiCN()
	{
		if (R5nsnBRbJ2p == null)
		{
			R5nsnBRbJ2p = new HttpClient
			{
				BaseAddress = new Uri("https://api.revitaddin.com/"),
				Timeout = TimeSpan.FromSeconds(10.0)
			};
		}
		return R5nsnBRbJ2p;
	}

	internal static ApiResponse FMlsnjfNRom(object object_1)
	{
		return xXxsn33sflb("api/Auth/request", (DeviceRequestDto)object_1, null);
	}

	internal static ApiResponse iNKsnNDkpCX(object object_1)
	{
		return xXxsn33sflb("api/Auth/login", (LoginRequestDto)object_1, null);
	}

	internal static ApiResponse fl1snc1HK07(object object_1)
	{
		return xXxsn33sflb("api/Auth/activate", (ActivationRequestDto)object_1, null);
	}

	internal static ApiResponse uBksnTfchsg(object object_1, string string_0)
	{
		return xXxsn33sflb("api/Auth/heartbeat", (HeartbeatRequestDto)object_1, string_0);
	}

	private static ApiResponse xXxsn33sflb<T>(string string_0, T gparam_0, string? bearerToken)
	{
		using StringContent content = new StringContent(BHxsnRVSNjl(gparam_0), Encoding.UTF8, "application/json");
		using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, string_0)
		{
			Content = content
		};
		if (!string.IsNullOrWhiteSpace(bearerToken))
		{
			httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
		}
		using HttpResponseMessage httpResponseMessage = IcAsnmtTiCN().SendAsync(httpRequestMessage).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult();
		return wNLsnbKY04s<ApiResponse>(httpResponseMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult()) ?? new ApiResponse
		{
			success = false,
			message = "Unknown error"
		};
	}

	private static string BHxsnRVSNjl<T>(T gparam_0)
	{
		return JsonSerializer.Serialize(gparam_0);
	}

	private static T? wNLsnbKY04s<T>(string string_0)
	{
		try
		{
			return JsonSerializer.Deserialize<T>(string_0, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
		}
		catch
		{
			return default;
		}
	}

	internal static bool EqjAoGwsEcNcVyte37yo()
	{
		return hqfIAvwsKBmGuDdsyF0N == null;
	}
}
