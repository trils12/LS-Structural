
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

internal static class FootingForceTransformer
{
	public static (double, double, double) dlP9uapEoJF(ForceSet forceSet_0, FootingConfig footingConfig_0)
	{
		double nz = forceSet_0.Nz;
		double item = forceSet_0.Mx - forceSet_0.Qy * footingConfig_0.Hr_m + forceSet_0.Nz * footingConfig_0.ey_m;
		double item2 = forceSet_0.My + forceSet_0.Qx * footingConfig_0.Hr_m + forceSet_0.Nz * footingConfig_0.ex_m;
		return (nz, item, item2);
	}
}
