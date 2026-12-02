
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public static class PadFootingForceTransformer
{
	public static (double, double, double) Bml9SFeWp5G(RobotPadForceSet robotPadForceSet_0, RobotPadFootingConfig robotPadFootingConfig_0)
	{
		double nz = robotPadForceSet_0.Nz;
		double item = robotPadForceSet_0.Mx - robotPadForceSet_0.Qy * robotPadFootingConfig_0.Hr_m + robotPadForceSet_0.Nz * robotPadFootingConfig_0.ey_m;
		double item2 = robotPadForceSet_0.My + robotPadForceSet_0.Qx * robotPadFootingConfig_0.Hr_m + robotPadForceSet_0.Nz * robotPadFootingConfig_0.ex_m;
		return (nz, item, item2);
	}
}
