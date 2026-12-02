using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class AutosavePathProvider
{
	private readonly string OvBld0MQTEI;

	private static object RB0FutQf27EXx2S4ktOT;

	public AutosavePathProvider(string? string_1 = null)
	{
		OvBld0MQTEI = (string.IsNullOrWhiteSpace(string_1) ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "TownhouseFastModel", "Autosave") : Path.GetFullPath(string_1));
	}

	public string XiyldrEZwIY(DraftProjectId draftProjectId_0, string string_1)
	{
		if (draftProjectId_0.IsEmpty)
		{
			throw new ArgumentException("Project ID khong duoc rong.", "projectId");
		}
		if (string.IsNullOrWhiteSpace(string_1))
		{
			throw new ArgumentException("Document fingerprint khong duoc rong.", "documentFingerprint");
		}
		return Path.Combine(OvBld0MQTEI, $"{draftProjectId_0}-{m8uldXBQJpK(string_1)}.thdraft.autosave");
	}

	private static string m8uldXBQJpK(string string_1)
	{
		using SHA256 sHA = SHA256.Create();
		byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(string_1));
		StringBuilder stringBuilder = new StringBuilder(24);
		for (int i = 0; i < 12; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	internal static bool NQBfiRQffKR6f6G8ORLB()
	{
		return RB0FutQf27EXx2S4ktOT == null;
	}
}
