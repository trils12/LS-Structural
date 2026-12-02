using System;
using System.IO;
using System.Text;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

public static class Cad2dLogger
{
	private static object GthGBorsySixhg74Wla1;

	public static string Folder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HT-Structural", "Logs", "CAD2D");

	public static void wD7cIVSCmgl(string string_0)
	{
		LogHelper.Log("[CAD2D] " + string_0);
		try
		{
			Directory.CreateDirectory(Folder);
			File.AppendAllText(Path.Combine(Folder, DateTime.Now.ToString("yyyy-MM-dd") + ".log"), DateTime.UtcNow.ToString("O") + " " + string_0 + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	internal static bool Dq2x8jrsSjwMOs6ify6c()
	{
		return GthGBorsySixhg74Wla1 == null;
	}
}
