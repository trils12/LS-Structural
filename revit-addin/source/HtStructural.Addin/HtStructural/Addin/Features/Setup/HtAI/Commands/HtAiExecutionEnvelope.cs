using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Setup.HtAI.Commands;

public sealed class HtAiExecutionEnvelope
{
	public const string Prefix = "\u001eHTAI_ENV:";

	internal static object rlD329wu6msgmDOVXQHG;

	public string ActionKey { get; set; } = string.Empty;

	public bool Success { get; set; } = true;

	public string DisplayMessage { get; set; } = string.Empty;

	public string FullJsonForLlm { get; set; } = string.Empty;

	public string? PreviewImagePath { get; set; }

	public static string Pack(object actionKey, bool success, object displayMessage, object fullJsonForLlm, string? previewImagePath = null)
	{
		string text = (string)(actionKey ?? string.Empty);
		string text2 = (string)(displayMessage ?? string.Empty);
		string text3 = ((!string.IsNullOrWhiteSpace(previewImagePath)) ? previewImagePath.Trim() : null);
		string text4 = (string)(fullJsonForLlm ?? string.Empty);
		if (string.IsNullOrWhiteSpace(text4))
		{
			JObject jObject = new JObject
			{
				["success"] = success,
				["tool"] = text,
				["message"] = text2
			};
			if (text3 != null)
			{
				jObject["preview_image_path"] = text3;
			}
			text4 = JsonConvert.SerializeObject(jObject, Formatting.None);
		}
		HtAiExecutionEnvelope value = new HtAiExecutionEnvelope
		{
			ActionKey = text,
			Success = success,
			DisplayMessage = text2,
			FullJsonForLlm = text4,
			PreviewImagePath = text3
		};
		return "\u001eHTAI_ENV:\n" + JsonConvert.SerializeObject(value, Formatting.None);
	}

	public static HtAiExecutionEnvelope Unpack(string rawResult)
	{
		string text = rawResult ?? string.Empty;
		if (!string.IsNullOrEmpty(text) && text.StartsWith("\u001eHTAI_ENV:", StringComparison.Ordinal))
		{
			string value = text.Substring("\u001eHTAI_ENV:".Length).Trim();
			try
			{
				HtAiExecutionEnvelope htAiExecutionEnvelope = JsonConvert.DeserializeObject<HtAiExecutionEnvelope>(value);
				if (htAiExecutionEnvelope != null)
				{
					htAiExecutionEnvelope.ActionKey = htAiExecutionEnvelope.ActionKey ?? string.Empty;
					htAiExecutionEnvelope.DisplayMessage = htAiExecutionEnvelope.DisplayMessage ?? string.Empty;
					if (string.IsNullOrWhiteSpace(htAiExecutionEnvelope.PreviewImagePath))
					{
						htAiExecutionEnvelope.PreviewImagePath = ExtractOutputImageTagPath(htAiExecutionEnvelope.DisplayMessage);
					}
					if (string.IsNullOrWhiteSpace(htAiExecutionEnvelope.FullJsonForLlm))
					{
						JObject value2 = new JObject
						{
							["success"] = htAiExecutionEnvelope.Success,
							["tool"] = htAiExecutionEnvelope.ActionKey,
							["message"] = htAiExecutionEnvelope.DisplayMessage
						};
						htAiExecutionEnvelope.FullJsonForLlm = JsonConvert.SerializeObject(value2, Formatting.None);
					}
					return htAiExecutionEnvelope;
				}
			}
			catch
			{
			}
		}
		bool flag = !LooksLikePlainError(text);
		string text2 = ExtractOutputImageTagPath(text);
		JObject jObject = new JObject
		{
			["success"] = flag,
			["message"] = text
		};
		if (!string.IsNullOrEmpty(text2))
		{
			jObject["preview_image_path"] = text2;
		}
		if (!flag)
		{
			jObject["error"] = text;
		}
		return new HtAiExecutionEnvelope
		{
			ActionKey = string.Empty,
			Success = flag,
			DisplayMessage = text,
			FullJsonForLlm = JsonConvert.SerializeObject(jObject, Formatting.None),
			PreviewImagePath = text2
		};
	}

	internal static bool LooksLikePlainError(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string text2 = text.TrimStart();
		if (text2.StartsWith("Loi", StringComparison.OrdinalIgnoreCase) || text2.StartsWith("Lỗi", StringComparison.OrdinalIgnoreCase) || text2.StartsWith("That bai", StringComparison.OrdinalIgnoreCase) || text2.StartsWith("Thất bại", StringComparison.OrdinalIgnoreCase) || text2.StartsWith("Error", StringComparison.OrdinalIgnoreCase) || text2.StartsWith("Khong tim thay", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return text2.StartsWith("Không tìm thấy", StringComparison.OrdinalIgnoreCase);
	}

	internal static string? ExtractOutputImageTagPath(string? text)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			int num = text.IndexOf("[OUTPUT_IMAGE]:", StringComparison.OrdinalIgnoreCase);
			if (num < 0)
			{
				return null;
			}
			string text2 = text.Substring(num + "[OUTPUT_IMAGE]:".Length);
			int num2 = text2.IndexOfAny(new char[2] { '\r', '\n' });
			string text3 = ((num2 >= 0) ? text2.Substring(0, num2) : text2).Trim().Trim('"');
			if (string.IsNullOrWhiteSpace(text3))
			{
				return null;
			}
			return text3;
		}
		return null;
	}

	internal static bool KjmlmfwurEv6lvgvXO1i()
	{
		return rlD329wu6msgmDOVXQHG == null;
	}
}
