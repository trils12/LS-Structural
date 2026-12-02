using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;

public static class CadScaleFitter
{
	private static object yOS1hNrsDugIXo3sHaEv;

	public static int AutoFit(double widthMm, double heightMm, CadSettings settings)
	{
		if (widthMm <= 0.0 || !(heightMm > 0.0) || !(settings.SlotWidthMm > 0.0) || settings.SlotHeightMm <= 0.0)
		{
			throw new InvalidDataException("Kich thuoc drawing / vung giay phai duong.");
		}
		double YKdhVn29p9F = Math.Max(widthMm / settings.SlotWidthMm, heightMm / settings.SlotHeightMm);
		int num = (from s in (from s in settings.AllowedScales.Split(',')
				select int.Parse(s.Trim(), CultureInfo.InvariantCulture) into s
				where s > 0 && s <= 24000
				select s).Distinct()
			orderby s
			select s).ToArray().FirstOrDefault((int s) => (double)s >= YKdhVn29p9F);
		if (num == 0)
		{
			throw new InvalidDataException("Drawing khong vua vung giay voi danh sach scale cho phep.");
		}
		return num;
	}

	internal static bool KDECB5rsb9IrkTLl6m39()
	{
		return yOS1hNrsDugIXo3sHaEv == null;
	}
}
