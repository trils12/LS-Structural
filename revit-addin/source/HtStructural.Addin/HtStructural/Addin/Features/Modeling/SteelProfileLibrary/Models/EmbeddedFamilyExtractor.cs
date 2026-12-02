using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

public static class EmbeddedFamilyExtractor
{
	private static bool dKSl9Y6egIg;

	internal static object xZLGmWQv330DZ9FHikAv;

	public static string TargetRoot => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Families");

	public static string TargetSteelFolder => Path.Combine(TargetRoot, "Steel");

	public static string TargetSteelColumnFolder => Path.Combine(TargetRoot, "SteelColumns");

	public static string TargetTemplateFolder => Path.Combine(TargetRoot, "Templates");

	public static string TargetGenericFolder => Path.Combine(TargetRoot, "Generic");

	public static string TargetBuLongFolder => Path.Combine(TargetRoot, "BuLong");

	public static void J9Gl9oImXOU(Action<string> action_0 = null)
	{
		if (dKSl9Y6egIg)
		{
			return;
		}
		dKSl9Y6egIg = true;
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			string[] array = manifestResourceNames;
			foreach (string text in array)
			{
				string string_;
				string string_2;
				if (!text.StartsWith("HtFamilies.Steel.", StringComparison.Ordinal))
				{
					if (!text.StartsWith("HtFamilies.SteelColumns.", StringComparison.Ordinal))
					{
						if (!text.StartsWith("HtFamilies.Templates.", StringComparison.Ordinal))
						{
							if (!text.StartsWith("HtFamilies.Generic.", StringComparison.Ordinal))
							{
								if (!text.StartsWith("HtFamilies.BuLong.", StringComparison.Ordinal))
								{
									continue;
								}
								string_ = TargetBuLongFolder;
								string_2 = text.Substring("HtFamilies.BuLong.".Length);
							}
							else
							{
								string_ = TargetGenericFolder;
								string_2 = text.Substring("HtFamilies.Generic.".Length);
							}
						}
						else
						{
							string_ = TargetTemplateFolder;
							string_2 = text.Substring("HtFamilies.Templates.".Length);
						}
					}
					else
					{
						string_ = TargetSteelColumnFolder;
						string_2 = text.Substring("HtFamilies.SteelColumns.".Length);
					}
				}
				else
				{
					string_ = TargetSteelFolder;
					string_2 = text.Substring("HtFamilies.Steel.".Length);
				}
				if (!Frcl9ksM71J(executingAssembly, text, string_, string_2, action_0, out var bool_))
				{
					num3++;
				}
				else if (!bool_)
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
			action_0?.Invoke($"Bo Family dung chung: giai nen {num} tep, bo qua {num2} tep da co, loi {num3} tep. Dich: {TargetRoot}");
		}
		catch (Exception ex)
		{
			action_0?.Invoke("Loi giai nen bo Family dung chung: " + ex.Message);
		}
	}

	private static bool Frcl9ksM71J(Assembly assembly_0, string string_0, string string_1, string string_2, Action<string> action_0, out bool bool_1)
	{
		bool_1 = false;
		try
		{
			Directory.CreateDirectory(string_1);
			string text = Path.Combine(string_1, string_2);
			using (Stream stream = assembly_0.GetManifestResourceStream(string_0))
			{
				if (stream == null)
				{
					action_0?.Invoke("Khong doc duoc resource '" + string_0 + "'.");
					return false;
				}
				if (File.Exists(text) && RkJl9AZRTSI(stream, text))
				{
					bool_1 = true;
					return true;
				}
				if (stream.CanSeek)
				{
					stream.Position = 0L;
				}
				using FileStream destination = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None);
				stream.CopyTo(destination);
			}
			return true;
		}
		catch (Exception ex)
		{
			action_0?.Invoke("Khong giai nen duoc '" + string_2 + "': " + ex.Message);
			return false;
		}
	}

	private static bool RkJl9AZRTSI(Stream stream_0, string string_0)
	{
		if (new FileInfo(string_0).Length == stream_0.Length)
		{
			if (stream_0.CanSeek)
			{
				stream_0.Position = 0L;
			}
			using FileStream fileStream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
			byte[] array = new byte[81920];
			byte[] array2 = new byte[81920];
			while (true)
			{
				int num = stream_0.Read(array, 0, array.Length);
				int num2 = fileStream.Read(array2, 0, array2.Length);
				if (num != num2)
				{
					break;
				}
				if (num == 0)
				{
					return true;
				}
				for (int i = 0; i < num; i++)
				{
					if (array[i] != array2[i])
					{
						return false;
					}
				}
			}
			return false;
		}
		return false;
	}

	public static IEnumerable<string> P7Kl9FQmupR()
	{
		if (Directory.Exists(TargetSteelFolder))
		{
			yield return TargetSteelFolder;
		}
		if (Directory.Exists(TargetSteelColumnFolder))
		{
			yield return TargetSteelColumnFolder;
		}
		if (Directory.Exists(TargetRoot))
		{
			yield return TargetRoot;
		}
	}

	internal static bool CabgXwQvZuAfbWH2ep7e()
	{
		return xZLGmWQv330DZ9FHikAv == null;
	}
}
