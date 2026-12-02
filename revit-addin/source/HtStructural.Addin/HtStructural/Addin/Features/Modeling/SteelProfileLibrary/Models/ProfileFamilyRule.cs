using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

internal sealed class ProfileFamilyRule
{
	[CompilerGenerated]
	private string[] MCZlVSn7ZTk;

	[CompilerGenerated]
	private string[] BfwlVW8kWco;

	[CompilerGenerated]
	private string[] eYdlV8wN75N;

	internal static object xNJG6ZQbLSEoE5TFUR34;

	public string[] Keywords
	{
		[CompilerGenerated]
		get
		{
			return MCZlVSn7ZTk;
		}
		[CompilerGenerated]
		set
		{
			MCZlVSn7ZTk = value;
		}
	}

	public string[] Banned
	{
		[CompilerGenerated]
		get
		{
			return BfwlVW8kWco;
		}
		[CompilerGenerated]
		set
		{
			BfwlVW8kWco = value;
		}
	}

	public string[] Files
	{
		[CompilerGenerated]
		get
		{
			return eYdlV8wN75N;
		}
		[CompilerGenerated]
		set
		{
			eYdlV8wN75N = value;
		}
	}

	public bool QAglVfjOvGr(string string_3)
	{
		string e8LJRQHcjpD = string_3 ?? string.Empty;
		if (!Banned.Any((string item) => p9qlVykZwFj(e8LJRQHcjpD, item)))
		{
			return Keywords.Any((string item) => p9qlVykZwFj(e8LJRQHcjpD, item));
		}
		return false;
	}

	public int yUFlVIYSnn5(string string_3)
	{
		if (QAglVfjOvGr(string_3))
		{
			int num = 10;
			for (int i = 0; i < Files.Length; i++)
			{
				if (p9qlVykZwFj(string_3, Path.GetFileNameWithoutExtension(Files[i])))
				{
					num += 100 - i;
					break;
				}
			}
			return num;
		}
		return int.MinValue;
	}

	private static bool p9qlVykZwFj(string string_3, string string_4)
	{
		return string_3.IndexOf(string_4, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	internal static bool D8jc1KQbCBiLOgltsulQ()
	{
		return xNJG6ZQbLSEoE5TFUR34 == null;
	}
}
