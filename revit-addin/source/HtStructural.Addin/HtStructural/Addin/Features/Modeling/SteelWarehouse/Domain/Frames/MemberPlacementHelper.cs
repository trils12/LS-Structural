using System;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class MemberPlacementHelper
{
	internal static object FiFUflQ1JJL4sIKI1Zs1;

	public static MemberPlacementFrame Create(FramePoint3 start, FramePoint3 end, SectionAnchor anchor, double startDepthMm, double endDepthMm, double rotationDegrees, bool mirrorSection)
	{
		XYZ xYZ = Xv2MIiLNcVr(start);
		XYZ xYZ2 = Xv2MIiLNcVr(end);
		XYZ xYZ3 = xYZ2 - xYZ;
		if (xYZ3.GetLength() > UnitUtils.ConvertToInternalUnits(0.001, UnitTypeId.Millimeters))
		{
			XYZ xYZ4 = xYZ3.Normalize();
			XYZ xYZ5 = ((Math.Abs(xYZ4.DotProduct(XYZ.BasisZ)) >= 0.98) ? XYZ.BasisY : XYZ.BasisZ).CrossProduct(xYZ4).Normalize();
			XYZ xYZ6 = xYZ4.CrossProduct(xYZ5).Normalize();
			double num = rotationDegrees * Math.PI / 180.0;
			XYZ xYZ7 = xYZ5 * Math.Cos(num) + xYZ6 * Math.Sin(num);
			XYZ xYZ8 = xYZ6 * Math.Cos(num) - xYZ5 * Math.Sin(num);
			if (mirrorSection)
			{
				xYZ7 = -xYZ7;
			}
			double value = QRCMICxeN6a(anchor, startDepthMm);
			double value2 = QRCMICxeN6a(anchor, endDepthMm);
			XYZ xyz_ = xYZ + xYZ8 * UnitUtils.ConvertToInternalUnits(value, UnitTypeId.Millimeters);
			XYZ xyz_2 = xYZ2 + xYZ8 * UnitUtils.ConvertToInternalUnits(value2, UnitTypeId.Millimeters);
			return new MemberPlacementFrame(xyz_, xyz_2, xYZ4, xYZ7, xYZ8);
		}
		throw new ArgumentException("Member phai co chieu dai lon hon khong.", "end");
	}

	private static double QRCMICxeN6a(SectionAnchor sectionAnchor_0, double double_0)
	{
		return sectionAnchor_0 switch
		{
			SectionAnchor.TopCenter => (0.0 - double_0) * 0.5, 
			SectionAnchor.BottomCenter => double_0 * 0.5, 
			_ => 0.0, 
		};
	}

	private static XYZ Xv2MIiLNcVr(FramePoint3 framePoint3_0)
	{
		return new XYZ(UnitUtils.ConvertToInternalUnits(framePoint3_0.X, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(framePoint3_0.Y, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(framePoint3_0.Z, UnitTypeId.Millimeters));
	}

	internal static bool SEl0QSQ1D3CS15R1H0Av()
	{
		return FiFUflQ1JJL4sIKI1Zs1 == null;
	}
}
