using System;
using System.IO;
using System.Text;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

internal static class BoredPileConfigStorage
{
	private static readonly UTF8Encoding Uw8CgfAi2PQ;

	private static readonly string BmKCgIT8APu;

	internal static object TlbRNMwdhxLrqiRjchtv;

	public static string l8ACg0AV2Je(string string_1)
	{
		return Path.Combine(BmKCgIT8APu, iuICg2ZXarM(string_1) + ".boredpilecfg");
	}

	public static void Save(BoredPileDetailModel model)
	{
		if (model != null)
		{
			Directory.CreateDirectory(BmKCgIT8APu);
			File.WriteAllText(l8ACg0AV2Je(model.HostMark), JsonSerializerHelper.McUnYeWLV6q(model), Uw8CgfAi2PQ);
		}
	}

	public static BoredPileDetailModel Load(string hostMark)
	{
		try
		{
			string path = l8ACg0AV2Je(hostMark);
			if (!File.Exists(path))
			{
				return null;
			}
			return JsonSerializerHelper.cGBnYC0I6N9<BoredPileDetailModel>(File.ReadAllText(path, Uw8CgfAi2PQ));
		}
		catch
		{
			return null;
		}
	}

	private static string iuICg2ZXarM(string string_1)
	{
		string text = (string.IsNullOrWhiteSpace(string_1) ? "BoredPile" : string_1.Trim());
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			text = text.Replace(oldChar, '_');
		}
		return text;
	}

	static BoredPileConfigStorage()
	{
		Uw8CgfAi2PQ = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
		BmKCgIT8APu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "BoredPileDetailing");
	}

	internal static bool fSsgEIwdwVPV2cj6rJEE()
	{
		return TlbRNMwdhxLrqiRjchtv == null;
	}
}
