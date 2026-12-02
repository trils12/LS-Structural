using System;
using System.IO;
using System.Reflection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class CsiApiAssemblyResolver
{
	private static bool ewnMasgI2Mr;

	private static readonly object hByMaHk9Xnd;

	private static object eOQC0CQKmGf5UZnvcaFH;

	public static void Dq7MaVQPbYH()
	{
		if (ewnMasgI2Mr)
		{
			return;
		}
		lock (hByMaHk9Xnd)
		{
			if (!ewnMasgI2Mr)
			{
				AppDomain.CurrentDomain.AssemblyResolve += TSYManemm7F;
				ewnMasgI2Mr = true;
			}
		}
	}

	private static Assembly TSYManemm7F(object object_2, ResolveEventArgs resolveEventArgs_0)
	{
		try
		{
			if (!new AssemblyName(resolveEventArgs_0.Name).Name.Equals("CSiAPIv1", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			string[] array = new string[8] { "C:\\Program Files\\Computers and Structures\\ETABS 22\\CSiAPIv1.dll", "C:\\Program Files\\Computers and Structures\\ETABS 21\\CSiAPIv1.dll", "C:\\Program Files\\Computers and Structures\\ETABS 20\\CSiAPIv1.dll", "C:\\Program Files\\Computers and Structures\\ETABS 19\\CSiAPIv1.dll", "C:\\Program Files\\Computers and Structures\\ETABS 18\\CSiAPIv1.dll", "C:\\Program Files\\Computers and Structures\\SAFE 22\\CSiAPIv1.dll", "C:\\Program Files\\Computers and Structures\\SAFE 21\\CSiAPIv1.dll", "C:\\Program Files\\Computers and Structures\\SAFE 20\\CSiAPIv1.dll" };
			foreach (string text in array)
			{
				if (File.Exists(text))
				{
					return Assembly.LoadFrom(text);
				}
			}
		}
		catch
		{
		}
		return null;
	}

	static CsiApiAssemblyResolver()
	{
		ewnMasgI2Mr = false;
		hByMaHk9Xnd = new object();
	}

	internal static bool RSASbKQKjH15jqo2egVF()
	{
		return eOQC0CQKmGf5UZnvcaFH == null;
	}
}
