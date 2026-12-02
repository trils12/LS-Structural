using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public static class PointInPolygonHelper
{
	public static bool VmnNU708KaI(double double_0, double double_1, List<(double, double)> list_0)
	{
		bool flag = false;
		int count = list_0.Count;
		for (int i = 0; i < count; i++)
		{
			double item = list_0[i].Item1;
			double item2 = list_0[i].Item2;
			double item3 = list_0[(i + 1) % count].Item1;
			double item4 = list_0[(i + 1) % count].Item2;
			if (item2 > double_1 != item4 > double_1)
			{
				double num = (item3 - item) * (double_1 - item2) / (item4 - item2) + item;
				if (double_0 < num)
				{
					flag = !flag;
				}
			}
		}
		return flag;
	}
}
