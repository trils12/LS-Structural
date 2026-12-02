using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public static class TankQuantityCalculator
{
	internal static object zFsFhbQ3srq9jD0mRGWM;

	public static TankQuantitySummary BU2eWtBrxUv(TankModel tankModel_0, TankGeometry tankGeometry_0, IList<TankRebarItem> ilist_0)
	{
		TankQuantitySummary tankQuantitySummary = new TankQuantitySummary();
		string concreteGrade = tankModel_0.ConcreteGrade;
		Line(tankQuantitySummary, "Be tong", "BT lot " + tankModel_0.LeanGrade, "m3", tankGeometry_0.VolLean);
		Line(tankQuantitySummary, "Be tong", "Ban day " + concreteGrade, "m3", tankGeometry_0.VolBase);
		Line(tankQuantitySummary, "Be tong", "Thanh " + concreteGrade, "m3", tankGeometry_0.VolWall);
		Line(tankQuantitySummary, "Be tong", "Nach " + concreteGrade, "m3", tankGeometry_0.VolHaunch);
		Line(tankQuantitySummary, "Be tong", "Vach ngan " + concreteGrade, "m3", tankGeometry_0.VolDivider);
		if (!(tankGeometry_0.VolBeam <= 0.0))
		{
			Line(tankQuantitySummary, "Be tong", "Giang dinh + chan tuong " + concreteGrade, "m3", tankGeometry_0.VolBeam);
		}
		if (!(tankGeometry_0.VolBrick <= 0.0))
		{
			Line(tankQuantitySummary, "Xay", "Xay gach thanh + vach ngan", "m3", tankGeometry_0.VolBrick);
		}
		if (!tankModel_0.IsPrecast())
		{
			Line(tankQuantitySummary, "Be tong", "Nap + go lo tham " + concreteGrade, "m3", tankGeometry_0.VolRoof);
		}
		else
		{
			Line(tankQuantitySummary, "Be tong", "Tam dan nap (" + tankGeometry_0.SlabCount + " tam) " + concreteGrade, "m3", tankGeometry_0.VolRoof);
		}
		tankQuantitySummary.ConcreteVolume = tankGeometry_0.VolConcrete;
		Line(tankQuantitySummary, "Be tong", "Tong BT " + concreteGrade, "m3", tankQuantitySummary.ConcreteVolume);
		double num = 0.0;
		foreach (TankRebarItem item in ilist_0)
		{
			double weight = item.Weight;
			num += weight;
			tankQuantitySummary.RebarByDia.TryGetValue(item.Dia, out var value);
			tankQuantitySummary.RebarByDia[item.Dia] = value + weight;
		}
		foreach (KeyValuePair<int, double> rebarByDium in tankQuantitySummary.RebarByDia)
		{
			Line(tankQuantitySummary, "Thep", "Thep D" + rebarByDium.Key, "kg", rebarByDium.Value);
		}
		tankQuantitySummary.RebarWeight = num;
		Line(tankQuantitySummary, "Thep", "Tong thep", "kg", num);
		tankQuantitySummary.SteelRatio = ((tankQuantitySummary.ConcreteVolume <= 0.0) ? 0.0 : (num / tankQuantitySummary.ConcreteVolume));
		Line(tankQuantitySummary, "Thep", "Ham luong thep", "kg/m3", tankQuantitySummary.SteelRatio);
		Line(tankQuantitySummary, "Khac", "Van khuon", "m2", tankGeometry_0.FormworkArea);
		Line(tankQuantitySummary, "Khac", "Trat M75 (2 lop 15+10)", "m2", tankGeometry_0.PlasterArea);
		Line(tankQuantitySummary, "Khac", "Chong tham " + tankModel_0.WaterproofGrade, "m2", tankGeometry_0.WaterproofArea);
		Line(tankQuantitySummary, "Khac", "Dao dat ho", "m3", tankGeometry_0.ExcavationVolume);
		Line(tankQuantitySummary, "Khac", "Dung tich huu ich", "m3", tankGeometry_0.UsefulVolume);
		return tankQuantitySummary;
	}

	private static void Line(TankQuantitySummary q, string cat, string name, string unit, double value)
	{
		q.Lines.Add(new TankQuantityLine
		{
			Category = cat,
			Name = name,
			Unit = unit,
			Quantity = value
		});
	}

	internal static bool FNgDPDQ3H0qxWYSDMdol()
	{
		return zFsFhbQ3srq9jD0mRGWM == null;
	}
}
