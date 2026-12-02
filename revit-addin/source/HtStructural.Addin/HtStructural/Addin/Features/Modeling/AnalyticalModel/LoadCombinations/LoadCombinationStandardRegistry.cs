using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public static class LoadCombinationStandardRegistry
{
	private static readonly List<ILoadCombinationStandard> sjAmtHDmPs5;

	private static readonly Dictionary<string, ILoadCombinationStandard> nFSmtU65ElI;

	private static object IhYI0a66pOkwwx6QvG8G;

	static LoadCombinationStandardRegistry()
	{
		sjAmtHDmPs5 = new List<ILoadCombinationStandard>();
		nFSmtU65ElI = new Dictionary<string, ILoadCombinationStandard>(StringComparer.OrdinalIgnoreCase);
		dixmtsE6Jhr(new TcvnLoadCombinationStandard());
		dixmtsE6Jhr(new EurocodeLoadCombinationStandard());
		dixmtsE6Jhr(new AsceLoadCombinationStandard());
	}

	public static void dixmtsE6Jhr(ILoadCombinationStandard iLoadCombinationStandard_0)
	{
		if (iLoadCombinationStandard_0 == null)
		{
			throw new ArgumentNullException("standard");
		}
		nFSmtU65ElI[iLoadCombinationStandard_0.Code] = iLoadCombinationStandard_0;
		int num = sjAmtHDmPs5.FindIndex((ILoadCombinationStandard s) => s.Code == iLoadCombinationStandard_0.Code);
		if (num >= 0)
		{
			sjAmtHDmPs5[num] = iLoadCombinationStandard_0;
		}
		else
		{
			sjAmtHDmPs5.Add(iLoadCombinationStandard_0);
		}
	}

	public static ILoadCombinationStandard Get(object code)
	{
		if (nFSmtU65ElI.TryGetValue((string)code, out var value))
		{
			return value;
		}
		return null;
	}

	public static IReadOnlyList<ILoadCombinationStandard> GetAll()
	{
		return sjAmtHDmPs5.AsReadOnly();
	}

	internal static bool R5vGu066tuNAUC4WXOW1()
	{
		return IhYI0a66pOkwwx6QvG8G == null;
	}
}
