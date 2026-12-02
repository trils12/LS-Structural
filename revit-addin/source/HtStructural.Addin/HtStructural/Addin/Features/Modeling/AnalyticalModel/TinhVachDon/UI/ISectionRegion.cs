using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public interface ISectionRegion
{
	bool IsHole { get; set; }

	List<(double X, double Y)> Polygon();

	RegionFiberGrid Grid(double? dx, double? dy, bool bool_0 = false);
}
