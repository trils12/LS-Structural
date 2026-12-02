using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

public static class Cad2dNamingHelper
{
	private static object yU23OCrsjcQbBycZTcGX;

	public static string Text(string value)
	{
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-", "");
	}

	public static string NExcfG1jN9S(string string_0)
	{
		using FileStream inputStream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", "");
	}

	public static string L2XcfhDY7d7(CadFrame cadFrame_0)
	{
		return Text(string.Join("\n", new string[7]
		{
			cadFrame_0.ViewId,
			cadFrame_0.ViewName,
			cadFrame_0.SheetNumber,
			cadFrame_0.SheetName,
			cadFrame_0.Revision,
			cadFrame_0.Order,
			cadFrame_0.RequestedScale.ToString(CultureInfo.InvariantCulture)
		}.Select((string s) => (s ?? "").Length + ":" + s)));
	}

	public static string mXtcfwosd6d(string string_0)
	{
		string text = new string((string_0 ?? "").Select((char c) => (char.IsLetterOrDigit(c) || c == '-' || c == '_') ? c : '_').Take(60).ToArray());
		return "CAD_" + text + "_" + Text(string_0 ?? "").Substring(0, 16) + ".dwg";
	}

	internal static bool ffKoofrsN3sWUoZNrbnK()
	{
		return yU23OCrsjcQbBycZTcGX == null;
	}
}
