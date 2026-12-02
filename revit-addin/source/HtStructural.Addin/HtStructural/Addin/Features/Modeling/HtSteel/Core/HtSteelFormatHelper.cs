using System.Globalization;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.HtSteel.Core;

internal static class HtSteelFormatHelper
{
	internal static object sJ3oSmQ524rLLV4nqlMv;

	public static string Number(double value)
	{
		return value.ToString("0.###", CultureInfo.InvariantCulture);
	}

	public static string PjsMG1T9Ouw(object object_1)
	{
		ulong num = 14695981039346656037uL;
		byte[] bytes = Encoding.UTF8.GetBytes((string)(object_1 ?? string.Empty));
		for (int i = 0; i < bytes.Length; i++)
		{
			num ^= bytes[i];
			num *= 1099511628211L;
		}
		return num.ToString("x16", CultureInfo.InvariantCulture);
	}

	internal static bool pNPmfSQ5fHxIPOJ7aXVT()
	{
		return sJ3oSmQ524rLLV4nqlMv == null;
	}
}
