using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
#if !NETFRAMEWORK
using System.Runtime.Loader;
#endif

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class CsiAssemblyLoader
{
	private static bool tgsnpX7aZNG;

	private static readonly object JqUnp0nq5w4;

	internal static object xwosXAwnA2npqO9TvlRO;

	public static void Initialize()
	{
		if (tgsnpX7aZNG)
		{
			return;
		}
		lock (JqUnp0nq5w4)
		{
			if (tgsnpX7aZNG)
			{
				return;
			}
			AppDomain.CurrentDomain.AssemblyResolve += l2unpQDM68A;
#if !NETFRAMEWORK
			try
			{
				AssemblyLoadContext.Default.Resolving += UgGnphBqq7j;
				AssemblyLoadContext loadContext = AssemblyLoadContext.GetLoadContext(Assembly.GetExecutingAssembly());
				if (loadContext != null && loadContext != AssemblyLoadContext.Default)
				{
					loadContext.Resolving += UgGnphBqq7j;
					loadContext.ResolvingUnmanagedDll += oMhnpwTd9oF;
					loadContext.Unloading += (AssemblyLoadContext alc) =>
					{
						try
						{
							AppDomain.CurrentDomain.AssemblyResolve -= l2unpQDM68A;
							AssemblyLoadContext.Default.Resolving -= UgGnphBqq7j;
						}
						catch
						{
						}
					};
				}
			}
			catch
			{
			}
#endif
			tgsnpX7aZNG = true;
		}
	}

#if !NETFRAMEWORK
	private static Assembly UgGnphBqq7j(AssemblyLoadContext assemblyLoadContext_0, AssemblyName assemblyName_0)
	{
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			if (string.Equals(assemblyName_0.Name, executingAssembly.GetName().Name, StringComparison.OrdinalIgnoreCase) && (assemblyName_0.Version == null || assemblyName_0.Version == executingAssembly.GetName().Version))
			{
				return executingAssembly;
			}
			string text = pwTnp6lcyv6(assemblyName_0.Name);
			if (!string.IsNullOrEmpty(text) && File.Exists(text))
			{
				return assemblyLoadContext_0.LoadFromAssemblyPath(text);
			}
		}
		catch
		{
		}
		return null;
	}
#endif

#if !NETFRAMEWORK
	private static nint oMhnpwTd9oF(object object_2, string string_0)
	{
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			if (!string.IsNullOrEmpty(location))
			{
				string directoryName = Path.GetDirectoryName(location);
				if (!string.IsNullOrEmpty(directoryName))
				{
					string text = Path.Combine(directoryName, string_0 + ".dll");
					if (File.Exists(text))
					{
						return NativeLibrary.Load(text);
					}
					string text2 = Path.Combine(directoryName, "runtimes", "win-x64", "native", string_0 + ".dll");
					if (File.Exists(text2))
					{
						return NativeLibrary.Load(text2);
					}
				}
			}
		}
		catch
		{
		}
		return IntPtr.Zero;
	}
#endif

	private static Assembly l2unpQDM68A(object object_2, ResolveEventArgs resolveEventArgs_0)
	{
		try
		{
			AssemblyName assemblyName = new AssemblyName(resolveEventArgs_0.Name);
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			if (string.Equals(assemblyName.Name, executingAssembly.GetName().Name, StringComparison.OrdinalIgnoreCase) && (assemblyName.Version == null || assemblyName.Version == executingAssembly.GetName().Version))
			{
				return executingAssembly;
			}
			string text = pwTnp6lcyv6(assemblyName.Name);
			if (!string.IsNullOrEmpty(text) && File.Exists(text))
			{
				return Assembly.LoadFrom(text);
			}
		}
		catch
		{
		}
		return null;
	}

	private static string pwTnp6lcyv6(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return null;
		}
		string name = Assembly.GetExecutingAssembly().GetName().Name;
		if (!string.Equals(string_0, name, StringComparison.OrdinalIgnoreCase))
		{
			string location = Assembly.GetExecutingAssembly().Location;
			if (!string.IsNullOrEmpty(location))
			{
				string directoryName = Path.GetDirectoryName(location);
				if (!string.IsNullOrEmpty(directoryName))
				{
					string text = Path.Combine(directoryName, string_0 + ".dll");
					if (File.Exists(text))
					{
						return text;
					}
				}
			}
			if (string_0.Equals("CSiAPIv1", StringComparison.OrdinalIgnoreCase))
			{
				string[] array = new string[3] { "C", "D", "E" };
				string[] array2 = new string[8] { "ETABS 22", "ETABS 21", "ETABS 20", "ETABS 19", "ETABS 18", "SAFE 22", "SAFE 21", "SAFE 20" };
				string[] array3 = array;
				foreach (string text2 in array3)
				{
					string[] array4 = array2;
					foreach (string text3 in array4)
					{
						string text4 = text2 + ":\\Program Files\\Computers and Structures\\" + text3 + "\\CSiAPIv1.dll";
						if (File.Exists(text4))
						{
							return text4;
						}
					}
				}
			}
			if (string_0.StartsWith("AS", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("Autodesk.SteelConnections", StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					string text5 = Process.GetCurrentProcess().MainModule?.FileName;
					if (!string.IsNullOrEmpty(text5))
					{
						string directoryName2 = Path.GetDirectoryName(text5);
						if (!string.IsNullOrEmpty(directoryName2))
						{
							string text6 = Path.Combine(directoryName2, "AddIns", "SteelConnections", string_0 + ".dll");
							if (File.Exists(text6))
							{
								return text6;
							}
							string text7 = Path.Combine(directoryName2, string_0 + ".dll");
							if (File.Exists(text7))
							{
								return text7;
							}
						}
					}
				}
				catch
				{
				}
			}
			return null;
		}
		return null;
	}

	public static IEnumerable<Type> kRmnprdjHeS(this Assembly assembly_0)
	{
		if (assembly_0 == null)
		{
			yield break;
		}
		Type[] types;
		try
		{
			types = assembly_0.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			types = ex.Types;
		}
		catch
		{
			yield break;
		}
		if (types == null)
		{
			yield break;
		}
		Type[] array = types;
		foreach (Type type in array)
		{
			if (!(type == null))
			{
				bool flag;
				try
				{
					_ = type.FullName;
					flag = true;
				}
				catch
				{
					flag = false;
				}
				if (flag)
				{
					yield return type;
				}
			}
		}
	}

	static CsiAssemblyLoader()
	{
		tgsnpX7aZNG = false;
		JqUnp0nq5w4 = new object();
	}

	internal static bool JmyTXqwnFhpKhwNALO6c()
	{
		return xwosXAwnA2npqO9TvlRO == null;
	}
}
