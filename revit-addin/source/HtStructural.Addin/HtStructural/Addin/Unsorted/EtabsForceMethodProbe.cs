using System;
using System.Reflection;
using CSiAPIv1;

namespace HtStructural.Addin.Unsorted;

internal class EtabsForceMethodProbe
{
	private static object bj5E25hIrvCo7bKFjHgK;

	private static void Main()
	{
		try
		{
			MethodInfo[] methods = typeof(cAnalysisResults).GetMethods();
			foreach (MethodInfo methodInfo in methods)
			{
				if (methodInfo.Name.Contains("Force"))
				{
					Console.WriteLine(methodInfo.Name);
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	internal static bool XFiQYqhIX5cSLq2GRYZ9()
	{
		return bj5E25hIrvCo7bKFjHgK == null;
	}
}
