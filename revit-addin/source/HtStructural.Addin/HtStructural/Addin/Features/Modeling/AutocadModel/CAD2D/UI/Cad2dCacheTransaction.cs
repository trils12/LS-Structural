using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

public sealed class Cad2dCacheTransaction : IDisposable
{
	private readonly string dXIcfkVVtt4;

	private readonly string iXkcfApSxJI;

	private readonly string JfrcfFGHIUH;

	private readonly bool Lg1cfYDbnyT;

	private bool pgOcfdBWky7;

	private bool eIscfpRJZv1;

	private static object OAv6osrs2Knl6o17LgaC;

	public Cad2dCacheTransaction(string string_3, string string_4)
	{
		dXIcfkVVtt4 = Path.GetFullPath(string_4);
		Directory.CreateDirectory(Path.GetDirectoryName(dXIcfkVVtt4));
		JfrcfFGHIUH = dXIcfkVVtt4 + ".cad2d-recovery.json";
		if (File.Exists(JfrcfFGHIUH))
		{
			throw new IOException("Can kiem tra journal phuc hoi truoc: " + JfrcfFGHIUH);
		}
		iXkcfApSxJI = dXIcfkVVtt4 + "." + Guid.NewGuid().ToString("N") + ".bak";
		Lg1cfYDbnyT = File.Exists(dXIcfkVVtt4);
		if (!File.Exists(string_3) || new FileInfo(string_3).Length < 64L)
		{
			throw new InvalidDataException("DWG staging khong hop le.");
		}
		byte[] array = new byte[6];
		using (FileStream fileStream = File.OpenRead(string_3))
		{
			fileStream.Read(array, 0, array.Length);
		}
		if (!Encoding.ASCII.GetString(array).StartsWith("AC10", StringComparison.Ordinal))
		{
			throw new InvalidDataException("File cache khong phai DWG.");
		}
		string text = dXIcfkVVtt4 + "." + Guid.NewGuid().ToString("N") + ".tmp";
		File.Copy(string_3, text);
		try
		{
			File.WriteAllText(JfrcfFGHIUH, JsonConvert.SerializeObject(new
			{
				Target = dXIcfkVVtt4,
				Backup = iXkcfApSxJI,
				Existed = Lg1cfYDbnyT,
				Incoming = text,
				Utc = DateTime.UtcNow
			}), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			if (!Lg1cfYDbnyT)
			{
				File.Move(text, dXIcfkVVtt4);
			}
			else
			{
				File.Replace(text, dXIcfkVVtt4, iXkcfApSxJI);
			}
			pgOcfdBWky7 = true;
		}
		catch
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			if (File.Exists(JfrcfFGHIUH))
			{
				File.Delete(JfrcfFGHIUH);
			}
			throw;
		}
	}

	public void lWncfoT8bDL()
	{
		eIscfpRJZv1 = true;
		try
		{
			if (File.Exists(iXkcfApSxJI))
			{
				File.Delete(iXkcfApSxJI);
			}
			File.Delete(JfrcfFGHIUH);
		}
		catch (IOException ex)
		{
			Cad2dLogger.wD7cIVSCmgl("Cache committed; cleanup pending: " + ex.Message);
		}
		catch (UnauthorizedAccessException ex2)
		{
			Cad2dLogger.wD7cIVSCmgl("Cache committed; cleanup pending: " + ex2.Message);
		}
	}

	public void Dispose()
	{
		if (!pgOcfdBWky7 || eIscfpRJZv1)
		{
			return;
		}
		if (!Lg1cfYDbnyT)
		{
			if (File.Exists(dXIcfkVVtt4))
			{
				File.Delete(dXIcfkVVtt4);
			}
		}
		else
		{
			File.Copy(iXkcfApSxJI, dXIcfkVVtt4, overwrite: true);
		}
		if (File.Exists(iXkcfApSxJI))
		{
			File.Delete(iXkcfApSxJI);
		}
		File.Delete(JfrcfFGHIUH);
	}

	internal static bool xFJD0OrsfTfBx7ZwweQO()
	{
		return OAv6osrs2Knl6o17LgaC == null;
	}
}
