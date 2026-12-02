using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.HtTank.Core;

namespace HtStructural.Addin.Features.Modeling.HtTank;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class TankRevitModeler
{
	internal static object yRHeVTQcGfk4f9u07o4U;

	public static string NP6eftcIShd(Document document_0, TankDesignContext tankDesignContext_0, XYZ xyz_0)
	{
		List<TankPartBox> list = TankPartBuilder.BWaefYgqlen(tankDesignContext_0);
		string code = tankDesignContext_0.Model.Code;
		string text = Guid.NewGuid().ToString("N").Substring(0, 8);
		int num = 0;
		int num2 = 0;
		using (Transaction transaction = new Transaction(document_0, "HT: Dung be " + code))
		{
			transaction.Start();
			foreach (TankPartBox item in list)
			{
				try
				{
					Solid solid = SteefzQ1nnI(item, xyz_0);
					if (!(solid == null))
					{
						DirectShape directShape = DirectShape.CreateElement(document_0, new ElementId(BuiltInCategory.OST_GenericModel));
						directShape.ApplicationId = "HtStructural.HtTank";
						directShape.ApplicationDataId = text + "/" + item.Name;
						directShape.SetShape(new List<GeometryObject> { solid });
						directShape.Name = "HT_BE " + code + " - " + item.Name;
						Parameter parameter = ((Element)directShape).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						if (parameter != null && !parameter.IsReadOnly)
						{
							parameter.Set("HT_TANK|" + code + "|" + text + "|" + item.Name);
						}
						num++;
					}
					else
					{
						num2++;
					}
				}
				catch
				{
					num2++;
				}
			}
			transaction.Commit();
		}
		string text2 = "Da dung be " + code + ": " + num + " khoi DirectShape (ma " + text + ")";
		if (num2 > 0)
		{
			text2 = text2 + ", " + num2 + " khoi loi";
		}
		return text2 + ". Ctrl+Z de hoan tac.";
	}

	private static Solid SteefzQ1nnI(TankPartBox jray59ef1cbEJvoxesG8_0, XYZ xyz_0)
	{
		double num = xyz_0.X + jray59ef1cbEJvoxesG8_0.X0 / 304.8;
		double num2 = xyz_0.X + jray59ef1cbEJvoxesG8_0.X1 / 304.8;
		double num3 = xyz_0.Y + jray59ef1cbEJvoxesG8_0.Y0 / 304.8;
		double num4 = xyz_0.Y + jray59ef1cbEJvoxesG8_0.Y1 / 304.8;
		double z = xyz_0.Z + jray59ef1cbEJvoxesG8_0.Z0 / 304.8;
		double num5 = (jray59ef1cbEJvoxesG8_0.Z1 - jray59ef1cbEJvoxesG8_0.Z0) / 304.8;
		if (!(num5 >= 1E-06) || num2 - num < 1E-06 || !(num4 - num3 >= 1E-06))
		{
			return null;
		}
		CurveLoop curveLoop = new CurveLoop();
		XYZ xYZ = new XYZ(num, num3, z);
		XYZ xYZ2 = new XYZ(num2, num3, z);
		XYZ xYZ3 = new XYZ(num2, num4, z);
		XYZ xYZ4 = new XYZ(num, num4, z);
		curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
		curveLoop.Append(Line.CreateBound(xYZ2, xYZ3));
		curveLoop.Append(Line.CreateBound(xYZ3, xYZ4));
		curveLoop.Append(Line.CreateBound(xYZ4, xYZ));
		return GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { curveLoop }, XYZ.BasisZ, num5);
	}

	internal static bool lkf3jgQchh53rQjE2mjc()
	{
		return yRHeVTQcGfk4f9u07o4U == null;
	}
}
