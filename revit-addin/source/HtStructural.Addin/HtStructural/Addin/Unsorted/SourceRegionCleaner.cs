using System;
using System.IO;

namespace HtStructural.Addin.Unsorted;

internal static class SourceRegionCleaner
{
	private static object pEQYhSwoqMF3SaarIvtb;

	private static void ISRCGUJ1M4p()
	{
		string[] files = Directory.GetFiles("e:\\00_HT Structural\\HtStructural\\src\\HtStructural.Addin\\Features\\Rebar\\Beam\\Main", "BeamDetailingViewModel.*.cs");
		foreach (string path in files)
		{
			string[] array = File.ReadAllLines(path);
			using (StreamWriter streamWriter = new StreamWriter(path))
			{
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (!text.Trim().StartsWith("#region") && !text.Trim().StartsWith("#endregion"))
					{
						streamWriter.WriteLine(text);
					}
				}
			}
			Console.WriteLine("Cleaned regions in: " + Path.GetFileName(path));
		}
	}

	internal static bool Shc4DKwogYSTCclb2pbW()
	{
		return pEQYhSwoqMF3SaarIvtb == null;
	}
}
