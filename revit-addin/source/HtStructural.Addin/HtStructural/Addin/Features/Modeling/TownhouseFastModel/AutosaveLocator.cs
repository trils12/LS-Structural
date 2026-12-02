using System;
using System.IO;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class AutosaveLocator
{
	private readonly AutosavePathProvider Snflpi3ZKPB;

	private static object CA7Ay9QfK9xgCeKRVO7J;

	public AutosaveLocator(AutosavePathProvider? autosavePathProvider_1 = null)
	{
		Snflpi3ZKPB = autosavePathProvider_1 ?? new AutosavePathProvider();
	}

	public string Ak2lpUdJmWw(DraftProjectId draftProjectId_0, string string_0)
	{
		return Snflpi3ZKPB.XiyldrEZwIY(draftProjectId_0, string_0);
	}

	public AutosaveFileInfo? sBflpL0PW6T(DraftProjectId draftProjectId_0, string documentFingerprint, string? string_0)
	{
		string text = Ak2lpUdJmWw(draftProjectId_0, documentFingerprint);
		if (File.Exists(text))
		{
			DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(text);
			if (!string.IsNullOrWhiteSpace(string_0) && File.Exists(string_0))
			{
				DateTime lastWriteTimeUtc2 = File.GetLastWriteTimeUtc(string_0);
				if (lastWriteTimeUtc <= lastWriteTimeUtc2)
				{
					return null;
				}
			}
			return new AutosaveFileInfo(text, lastWriteTimeUtc);
		}
		return null;
	}

	public void Fw3lpCClBXV(DraftProjectId draftProjectId_0, string string_0)
	{
		string path = Ak2lpUdJmWw(draftProjectId_0, string_0);
		if (File.Exists(path))
		{
			File.Delete(path);
		}
	}

	internal static bool ATP37bQfE2mpxtw2h0DW()
	{
		return CA7Ay9QfK9xgCeKRVO7J == null;
	}
}
