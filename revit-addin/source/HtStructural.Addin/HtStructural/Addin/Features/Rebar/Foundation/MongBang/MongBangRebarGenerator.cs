using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class MongBangRebarGenerator
{
	private class EnMVteRcMyU8uLsW8kFY
	{
		[CompilerGenerated]
		private Transform jrVRcmCAdUv;

		[CompilerGenerated]
		private Transform m7wRcjpF20Q;

		[CompilerGenerated]
		private XYZ MnbRcNaDdyX;

		[CompilerGenerated]
		private double LFHRcchKPOo;

		[CompilerGenerated]
		private double qXeRcTxESlV;

		[CompilerGenerated]
		private double sp8Rc30ggYd;

		[CompilerGenerated]
		private double kb3RcZmXQx4;

		[CompilerGenerated]
		private double jvMRcP7nTUP;

		[CompilerGenerated]
		private double LHMRcRG17gU;

		[CompilerGenerated]
		private double MttRcJMkrLa;

		[CompilerGenerated]
		private double lJmRcDLYnfu;

		[CompilerGenerated]
		private double rWVRcbYjIyb;

		[CompilerGenerated]
		private double NpYRcvAu0Ve;

		internal static object KDqgdG2HYsixfaSOdwRH;

		public Transform ToGlobal
		{
			[CompilerGenerated]
			get
			{
				return jrVRcmCAdUv;
			}
			[CompilerGenerated]
			set
			{
				jrVRcmCAdUv = value;
			}
		}

		public Transform ToLocal
		{
			[CompilerGenerated]
			get
			{
				return m7wRcjpF20Q;
			}
			[CompilerGenerated]
			set
			{
				m7wRcjpF20Q = value;
			}
		}

		public XYZ Center
		{
			[CompilerGenerated]
			get
			{
				return MnbRcNaDdyX;
			}
			[CompilerGenerated]
			set
			{
				MnbRcNaDdyX = value;
			}
		}

		public double Length
		{
			[CompilerGenerated]
			get
			{
				return LFHRcchKPOo;
			}
			[CompilerGenerated]
			set
			{
				LFHRcchKPOo = value;
			}
		}

		public double SolidLength
		{
			[CompilerGenerated]
			get
			{
				return qXeRcTxESlV;
			}
			[CompilerGenerated]
			set
			{
				qXeRcTxESlV = value;
			}
		}

		public double ClipLength
		{
			[CompilerGenerated]
			get
			{
				return sp8Rc30ggYd;
			}
			[CompilerGenerated]
			set
			{
				sp8Rc30ggYd = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return kb3RcZmXQx4;
			}
			[CompilerGenerated]
			set
			{
				kb3RcZmXQx4 = value;
			}
		}

		public double ZBottom
		{
			[CompilerGenerated]
			get
			{
				return jvMRcP7nTUP;
			}
			[CompilerGenerated]
			set
			{
				jvMRcP7nTUP = value;
			}
		}

		public double ZTop
		{
			[CompilerGenerated]
			get
			{
				return LHMRcRG17gU;
			}
			[CompilerGenerated]
			set
			{
				LHMRcRG17gU = value;
			}
		}

		public double BeamMinX
		{
			[CompilerGenerated]
			get
			{
				return MttRcJMkrLa;
			}
			[CompilerGenerated]
			set
			{
				MttRcJMkrLa = value;
			}
		}

		public double BeamMaxX
		{
			[CompilerGenerated]
			get
			{
				return lJmRcDLYnfu;
			}
			[CompilerGenerated]
			set
			{
				lJmRcDLYnfu = value;
			}
		}

		public double BeamMinY
		{
			[CompilerGenerated]
			get
			{
				return rWVRcbYjIyb;
			}
			[CompilerGenerated]
			set
			{
				rWVRcbYjIyb = value;
			}
		}

		public double BeamMaxY
		{
			[CompilerGenerated]
			get
			{
				return NpYRcvAu0Ve;
			}
			[CompilerGenerated]
			set
			{
				NpYRcvAu0Ve = value;
			}
		}

		public XYZ nMbRc9pu0tb(XYZ xyz_0)
		{
			return ToGlobal.OfPoint(xyz_0);
		}

		public XYZ yxpRcxUOmQd(XYZ xyz_0)
		{
			return ToLocal.OfPoint(xyz_0);
		}

		internal static bool G9oGZX2HdFT19Po5yjFQ()
		{
			return KDqgdG2HYsixfaSOdwRH == null;
		}
	}

	private readonly Document pSoinGvVe1d;

	private readonly MongBangStripModel f09inhqcBId;

	private readonly Element jhXinwjvZ3V;

	private object gKwinQ6BQvn;

	private object MpUin6as75A;

	private string DylinrglFu0 = string.Empty;

	private static object qLRn0jwtCSQqfHC3E9OO;

	public MongBangRebarGenerator(Document document_1, Element element_1, MongBangStripModel akwrFHC4PUYRcdoe76H6_1)
	{
		pSoinGvVe1d = document_1;
		jhXinwjvZ3V = element_1;
		f09inhqcBId = akwrFHC4PUYRcdoe76H6_1;
	}

	private EnMVteRcMyU8uLsW8kFY oV9iVFXSvM0(Solid solid_0)
	{
		PlanarFace planarFace = null;
		double num = double.MaxValue;
		foreach (Face face in solid_0.Faces)
		{
			if (face is PlanarFace planarFace2 && planarFace2.FaceNormal.Z < -0.95 && (planarFace == null || planarFace2.Origin.Z < num))
			{
				num = planarFace2.Origin.Z;
				planarFace = planarFace2;
			}
		}
		XYZ xYZ = XYZ.BasisX;
		XYZ basisY = XYZ.BasisY;
		XYZ zero = XYZ.Zero;
		bool flag = false;
		if (!f09inhqcBId.HasManualAxis || f09inhqcBId.ManualAxisStart == null || f09inhqcBId.ManualAxisEnd == null)
		{
			double num2 = -1.0;
			if (planarFace != null)
			{
				foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
				{
					foreach (Edge item in edgeLoop)
					{
						if (item.AsCurve() is Line { Direction: var direction, Length: var length } && length > num2)
						{
							num2 = length;
							xYZ = direction.Normalize();
						}
					}
				}
			}
			if (!(num2 > 0.0))
			{
				BoundingBoxXYZ boundingBox = solid_0.GetBoundingBox();
				if (boundingBox != null)
				{
					xYZ = ((boundingBox.Max.X - boundingBox.Min.X < boundingBox.Max.Y - boundingBox.Min.Y) ? XYZ.BasisY : XYZ.BasisX);
				}
			}
			basisY = xYZ.CrossProduct(XYZ.BasisZ).Normalize();
		}
		else
		{
			flag = true;
			XYZ manualAxisStart = f09inhqcBId.ManualAxisStart;
			XYZ xYZ2 = f09inhqcBId.ManualAxisEnd - manualAxisStart;
			XYZ xYZ3 = new XYZ(xYZ2.X, xYZ2.Y, 0.0);
			if (xYZ3.IsZeroLength())
			{
				xYZ3 = XYZ.BasisX;
			}
			xYZ = xYZ3.Normalize();
			basisY = xYZ.CrossProduct(XYZ.BasisZ).Normalize();
		}
		Transform identity = Transform.Identity;
		identity.BasisX = xYZ;
		identity.BasisY = basisY;
		identity.BasisZ = XYZ.BasisZ;
		identity.Origin = zero;
		Transform inverse = identity.Inverse;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MaxValue;
		double num6 = double.MinValue;
		double num7 = double.MaxValue;
		double num8 = double.MinValue;
		double num9 = double.MaxValue;
		double num10 = double.MinValue;
		double num11 = double.MaxValue;
		double num12 = double.MinValue;
		List<XYZ> list = new List<XYZ>();
		foreach (Face face2 in solid_0.Faces)
		{
			foreach (EdgeArray edgeLoop2 in face2.EdgeLoops)
			{
				foreach (Edge item2 in edgeLoop2)
				{
					list.AddRange(item2.Tessellate());
				}
			}
		}
		foreach (XYZ item3 in list)
		{
			XYZ xYZ4 = inverse.OfPoint(item3);
			if (!(xYZ4.X >= num3))
			{
				num3 = xYZ4.X;
			}
			if (!(xYZ4.X <= num4))
			{
				num4 = xYZ4.X;
			}
			if (!(xYZ4.Y >= num5))
			{
				num5 = xYZ4.Y;
			}
			if (!(xYZ4.Y <= num6))
			{
				num6 = xYZ4.Y;
			}
			if (!(xYZ4.Z >= num7))
			{
				num7 = xYZ4.Z;
			}
			if (xYZ4.Z > num8)
			{
				num8 = xYZ4.Z;
			}
		}
		double num13 = (num7 + num8) / 2.0;
		foreach (Face face3 in solid_0.Faces)
		{
			if (!(face3 is PlanarFace planarFace3) || !(planarFace3.FaceNormal.Z > 0.95))
			{
				continue;
			}
			foreach (EdgeArray edgeLoop3 in planarFace3.EdgeLoops)
			{
				foreach (Edge item4 in edgeLoop3)
				{
					foreach (XYZ item5 in item4.Tessellate())
					{
						XYZ xYZ5 = inverse.OfPoint(item5);
						if (xYZ5.Z > num13)
						{
							if (!(xYZ5.X >= num9))
							{
								num9 = xYZ5.X;
							}
							if (!(xYZ5.X <= num10))
							{
								num10 = xYZ5.X;
							}
							if (!(xYZ5.Y >= num11))
							{
								num11 = xYZ5.Y;
							}
							if (xYZ5.Y > num12)
							{
								num12 = xYZ5.Y;
							}
						}
					}
				}
			}
		}
		if (!(num9 <= num10))
		{
			num9 = num3;
			num10 = num4;
		}
		if (!(num11 <= num12))
		{
			num11 = num5;
			num12 = num6;
		}
		XYZ xYZ6 = new XYZ((num3 + num4) / 2.0, (num5 + num6) / 2.0, (num7 + num8) / 2.0);
		XYZ xYZ7 = identity.OfPoint(xYZ6);
		double num14 = num4 - num3;
		double beamMinX = num9 - (num3 + num4) / 2.0;
		double beamMaxX = num10 - (num3 + num4) / 2.0;
		if (flag)
		{
			XYZ manualAxisStart2 = f09inhqcBId.ManualAxisStart;
			XYZ manualAxisEnd = f09inhqcBId.ManualAxisEnd;
			double num15 = manualAxisStart2.DistanceTo(manualAxisEnd);
			if (!(f09inhqcBId.Length <= 0.0))
			{
				num15 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Length, UnitTypeId.Millimeters);
			}
			num14 = num15;
			beamMinX = (0.0 - num15) / 2.0;
			beamMaxX = num15 / 2.0;
			XYZ point = (manualAxisStart2 + manualAxisEnd) / 2.0;
			XYZ point2 = new XYZ(inverse.OfPoint(point).X, xYZ6.Y, xYZ6.Z);
			xYZ7 = identity.OfPoint(point2);
		}
		identity.Origin = xYZ7;
		inverse = identity.Inverse;
		DylinrglFu0 = N22inRLEKYA(identity.BasisX);
		return new EnMVteRcMyU8uLsW8kFY
		{
			ToGlobal = identity,
			ToLocal = inverse,
			Center = xYZ7,
			Length = num14,
			SolidLength = num4 - num3,
			ClipLength = (flag ? num14 : Math.Min(num14, num4 - num3)),
			Width = num6 - num5,
			ZBottom = num7,
			ZTop = num8,
			BeamMinX = beamMinX,
			BeamMaxX = beamMaxX,
			BeamMinY = num11 - (num5 + num6) / 2.0,
			BeamMaxY = num12 - (num5 + num6) / 2.0
		};
	}

	public void rO8iVYjpm1V()
	{
		LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), "MongBang_Debug.log");
		LogHelper.Log("=== STARTED GenerateRebar ===");
		LogHelper.Log($"Foundation ID: {jhXinwjvZ3V.Id}");
		LogHelper.Log($"User Input - Spreading Low: {f09inhqcBId.SpreadingLow.Diameter}, Enabled: {f09inhqcBId.SpreadingLow.IsEnabled}");
		LogHelper.Log($"User Input - Spreading High: {f09inhqcBId.SpreadingHigh.Diameter}, Enabled: {f09inhqcBId.SpreadingHigh.IsEnabled}");
		gKwinQ6BQvn = RhdiVz89eQF(f09inhqcBId.SpreadingLow.Diameter);
		LogHelper.Log("Lookup Rebar Type Low: " + ((gKwinQ6BQvn == null) ? "NULL" : ((Element)gKwinQ6BQvn).Name));
		if (gKwinQ6BQvn != null || !f09inhqcBId.SpreadingLow.IsEnabled)
		{
			MpUin6as75A = RhdiVz89eQF(f09inhqcBId.SpreadingHigh.Diameter);
			LogHelper.Log("Lookup Rebar Type High: " + ((MpUin6as75A == null) ? "NULL" : ((Element)MpUin6as75A).Name));
			if (MpUin6as75A != null || !f09inhqcBId.SpreadingHigh.IsEnabled)
			{
				Options options = new Options();
				options.DetailLevel = ViewDetailLevel.Fine;
				options.ComputeReferences = true;
				GeometryElement geometryElement_ = jhXinwjvZ3V.get_Geometry(options);
				Solid solid = hjGinVcKR5v(geometryElement_);
				if (solid == null)
				{
					LogHelper.dJPnYzDI6v1("Không tìm thấy khối Geometry (Solid) của móng.");
					MessageBox.Show("Không tìm thấy khối Geometry (Solid) của móng.");
					return;
				}
				LogHelper.Log($"Geometry Selected. Solid Volume: {solid.Volume}");
				try
				{
					if (f09inhqcBId.SpreadingLow.IsEnabled)
					{
						LogHelper.Log("Creating Spreading Rebar LOW...");
						Ng3iVdJrp74(solid);
					}
					if (f09inhqcBId.SpreadingHigh.IsEnabled)
					{
						LogHelper.Log("Creating Spreading Rebar HIGH...");
						rw0iVpCP7us(solid);
					}
					if (f09inhqcBId.MainStirrup.IsEnabled)
					{
						JZQinHEiH8w(solid);
					}
					if (f09inhqcBId.MainTop.IsEnabled)
					{
						LogHelper.Log("Creating Main Top Bars...");
						CVwinxC3CV5(solid);
					}
					if (f09inhqcBId.MainTopLayer2.IsEnabled)
					{
						LogHelper.Log("Creating Main Top Bars Layer 2...");
						icPinmeHwil(solid);
					}
					if (f09inhqcBId.IsMainTopExtraEnabled)
					{
						LogHelper.Log("Creating Main Top Extra Bars...");
						KK8inNhh5Hd(solid);
					}
					if (f09inhqcBId.MainBottom.IsEnabled)
					{
						LogHelper.Log("Creating Main Bottom Bars...");
						Wkdinjk3fxY(solid);
					}
					if (f09inhqcBId.MainBottomLayer2.IsEnabled)
					{
						LogHelper.Log("Creating Main Bottom Bars Layer 2...");
						MS5inc8uIO8(solid);
					}
					if (f09inhqcBId.IsMainBottomExtraEnabled)
					{
						LogHelper.Log("Creating Main Bottom Extra Bars...");
						LTEinTrjpfp(solid);
					}
					if (f09inhqcBId.HasSideConstruction)
					{
						LogHelper.Log("Creating Side Bars...");
						CreateSideBars(solid);
						LogHelper.Log("Creating Side Ties...");
						KFDin3O1A4k(solid);
					}
					if (f09inhqcBId.HasSingleLegStirrup && f09inhqcBId.SingleStirrupPairs.Count > 0)
					{
						LogHelper.Log("Creating Single Leg Stirrups...");
						BYqinLfN20g(solid);
					}
					LogHelper.Log("Creating Layer 2 and Extra C-Ties...");
					CNWinZfWXut(solid);
				}
				catch (Exception ex)
				{
					LogHelper.dJPnYzDI6v1("Fatal Error in GenerateRebar", ex);
					MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
				}
				LogHelper.Log("=== END GenerateRebar ===");
			}
			else
			{
				string text = "Không tìm thấy loại thép: " + f09inhqcBId.SpreadingHigh.Diameter;
				LogHelper.dJPnYzDI6v1(text);
				MessageBox.Show(text);
			}
		}
		else
		{
			string text2 = "Không tìm thấy loại thép: " + f09inhqcBId.SpreadingLow.Diameter + ". Vui lòng kiểm tra lại Family Rebar Bar Type.";
			LogHelper.dJPnYzDI6v1(text2);
			MessageBox.Show(text2);
		}
	}

	private void Ng3iVdJrp74(Solid solid_0)
	{
		if (gKwinQ6BQvn == null)
		{
			return;
		}
		EnMVteRcMyU8uLsW8kFY enMVteRcMyU8uLsW8kFY = oV9iVFXSvM0(solid_0);
		LogHelper.Log($"Local Geometry: Center={enMVteRcMyU8uLsW8kFY.Center}, L={enMVteRcMyU8uLsW8kFY.Length}, W={enMVteRcMyU8uLsW8kFY.Width}, Rot={enMVteRcMyU8uLsW8kFY.ToGlobal.BasisX}");
		double num = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Cover, UnitTypeId.Millimeters);
		double num2 = lofin9yqaB9((RebarBarType)gKwinQ6BQvn);
		double z = enMVteRcMyU8uLsW8kFY.ZBottom + num + num2 / 2.0 - enMVteRcMyU8uLsW8kFY.Center.Z;
		double x = (0.0 - enMVteRcMyU8uLsW8kFY.Length) / 2.0 + num;
		XYZ xyz_ = new XYZ(x, (0.0 - enMVteRcMyU8uLsW8kFY.Width) / 2.0 + num, z);
		XYZ xyz_2 = new XYZ(x, enMVteRcMyU8uLsW8kFY.Width / 2.0 - num, z);
		XYZ xYZ = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_);
		XYZ xYZ2 = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_2);
		LogHelper.Log($"Curve Points: P1({xYZ}), P2({xYZ2})");
		Curve item = Line.CreateBound(xYZ, xYZ2);
		List<Curve> list = new List<Curve>();
		double num3 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.SpreadingLowHookLength, UnitTypeId.Millimeters) - 0.5 * num2;
		XYZ basisZ = XYZ.BasisZ;
		if (f09inhqcBId.SpreadingLowHasLeftHook)
		{
			XYZ endpoint = xYZ + basisZ * num3;
			list.Add(Line.CreateBound(endpoint, xYZ));
		}
		list.Add(item);
		if (f09inhqcBId.SpreadingLowHasRightHook)
		{
			XYZ endpoint2 = xYZ2 + basisZ * num3;
			list.Add(Line.CreateBound(xYZ2, endpoint2));
		}
		try
		{
			XYZ basisX = enMVteRcMyU8uLsW8kFY.ToGlobal.BasisX;
			Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.Standard, gKwinQ6BQvn, null, null, jhXinwjvZ3V, basisX, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				double spacing = f09inhqcBId.SpreadingLow.Spacing;
				double spacing2 = UnitUtils.ConvertToInternalUnits(spacing, UnitTypeId.Millimeters);
				double num4 = enMVteRcMyU8uLsW8kFY.Length - 2.0 * num;
				rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing2, num4, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				x0qinPpAbh2(rebar, f09inhqcBId.SpreadingLow.Diameter, f09inhqcBId.TagSpreadingLow);
				LogHelper.Log($"Created Spreading Low. Spacing={spacing}, DistLen={num4}");
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Exception in CreateSpreadingRebarLow", ex);
		}
	}

	private void rw0iVpCP7us(Solid solid_0)
	{
		EnMVteRcMyU8uLsW8kFY AEbRcQeyoRK;
		XYZ RBuRcrQjrmv;
		double qLORcGFg1Ps;
		double VEERcwTkvp3;
		double pwRRchEMUlv;
		if (f09inhqcBId.SpreadingHigh.IsEnabled && MpUin6as75A != null)
		{
			LogHelper.Log("Creating Spreading Rebar HIGH (Longitudinal Distribution)...");
			AEbRcQeyoRK = oV9iVFXSvM0(solid_0);
			_ = AEbRcQeyoRK.ToGlobal.BasisX;
			RBuRcrQjrmv = AEbRcQeyoRK.ToGlobal.BasisY;
			qLORcGFg1Ps = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Cover, UnitTypeId.Millimeters);
			double num = lofin9yqaB9((RebarBarType)gKwinQ6BQvn);
			double num2 = lofin9yqaB9((RebarBarType)MpUin6as75A);
			double num3 = AEbRcQeyoRK.ZBottom + qLORcGFg1Ps + num + num2 / 2.0;
			VEERcwTkvp3 = num3 - AEbRcQeyoRK.Center.Z;
			pwRRchEMUlv = Math.Min(AEbRcQeyoRK.Length - 2.0 * qLORcGFg1Ps, AEbRcQeyoRK.ClipLength - 2.0 * qLORcGFg1Ps);
			double num4 = (0.0 - AEbRcQeyoRK.Width) / 2.0;
			double num5 = AEbRcQeyoRK.Width / 2.0;
			double num6 = AEbRcQeyoRK.BeamMinY;
			double num7 = AEbRcQeyoRK.BeamMaxY;
			if (num6 < num4)
			{
				num6 = num4;
			}
			if (!(num7 <= num5))
			{
				num7 = num5;
			}
			double num8 = num6 - num4;
			double num9 = num5 - num7;
			LogHelper.Log($"Local Wing Analysis: Left W={num8}, Right W={num9}");
			double num10 = UnitUtils.ConvertToInternalUnits(20.0, UnitTypeId.Millimeters);
			if (num8 > 2.0 * qLORcGFg1Ps + num10)
			{
				MYYinbxKY3W("Left Wing", num4, num6);
			}
			if (num9 > 2.0 * qLORcGFg1Ps + num10)
			{
				MYYinbxKY3W("Right Wing", num7, num5);
			}
		}
		void MYYinbxKY3W(string string_0, double double_0, double double_1)
		{
			double num11 = double_1 - double_0 - 2.0 * qLORcGFg1Ps;
			if (num11 > 0.0)
			{
				double y = double_0 + qLORcGFg1Ps;
				XYZ xyz_ = new XYZ((0.0 - pwRRchEMUlv) / 2.0, y, VEERcwTkvp3);
				XYZ xyz_2 = new XYZ(pwRRchEMUlv / 2.0, y, VEERcwTkvp3);
				XYZ endpoint = AEbRcQeyoRK.nMbRc9pu0tb(xyz_);
				XYZ endpoint2 = AEbRcQeyoRK.nMbRc9pu0tb(xyz_2);
				List<Curve> curves = new List<Curve> { Line.CreateBound(endpoint, endpoint2) };
				try
				{
					Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.Standard, MpUin6as75A, null, null, jhXinwjvZ3V, RBuRcrQjrmv, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar != null)
					{
						double spacing = UnitUtils.ConvertToInternalUnits(f09inhqcBId.SpreadingHigh.Spacing, UnitTypeId.Millimeters);
						rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num11, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						x0qinPpAbh2(rebar, f09inhqcBId.SpreadingHigh.Diameter, f09inhqcBId.TagSpreadingHigh);
						LogHelper.Log($"{string_0} Created. StartY={double_0}, DistLen={num11}");
					}
				}
				catch (Exception ex)
				{
					LogHelper.dJPnYzDI6v1("Error in " + string_0, ex);
				}
			}
		}
	}

	private double oJPiVt4td0B(double double_0)
	{
		double num = ((f09inhqcBId.RoundingStepMM <= 0.0) ? 50.0 : f09inhqcBId.RoundingStepMM);
		return Math.Round(double_0 / num) * num;
	}

	private RebarBarType RhdiVz89eQF(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return null;
		}
		List<RebarBarType> source = new FilteredElementCollector(pSoinGvVe1d).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		RebarBarType rebarBarType = source.FirstOrDefault((RebarBarType x) => x.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
		if (rebarBarType == null)
		{
			string text = new string(string_0.Where(char.IsDigit).ToArray());
			if (!string.IsNullOrEmpty(text) && double.TryParse(text, out var hNBRcfR9FEG))
			{
				rebarBarType = source.FirstOrDefault((RebarBarType x) => Math.Abs(x.BarModelDiameter - UnitUtils.ConvertToInternalUnits(hNBRcfR9FEG, UnitTypeId.Millimeters)) < 0.01);
				if (rebarBarType != null)
				{
					return rebarBarType;
				}
			}
			return null;
		}
		return rebarBarType;
	}

	private Solid hjGinVcKR5v(GeometryElement geometryElement_0)
	{
		if (geometryElement_0 == null)
		{
			return null;
		}
		XYZ xYZ = XYZ.Zero;
		if (!(jhXinwjvZ3V.Location is LocationPoint locationPoint))
		{
			if (jhXinwjvZ3V.Location is LocationCurve locationCurve)
			{
				xYZ = locationCurve.Curve.GetEndPoint(0);
			}
		}
		else
		{
			xYZ = locationPoint.Point;
		}
		LogHelper.Log($"Element Location: {xYZ}");
		List<(Solid, double, string, double)> list = new List<(Solid, double, string, double)>();
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
				{
					if (item2 is Solid { Volume: >0.0 } solid2)
					{
						list.Add(rsoinsNnOX4(solid2, xYZ));
					}
				}
			}
			else
			{
				list.Add(rsoinsNnOX4(solid, xYZ));
			}
		}
		if (list.Count != 0)
		{
			LogHelper.Log($"Found {list.Count} solids.");
			foreach (var item3 in list)
			{
				LogHelper.Log($"{item3.Item3}, Dist={Math.Round(item3.Item4, 3)}");
			}
			List<(Solid, double, string, double)> list2 = list.Where(((Solid Solid, double MinZ, string Info, double Dist) c) => c.Info.Contains("SubCat=MongBang")).ToList();
			if (list2.Count <= 0)
			{
				LogHelper.Log("No SubCategory 'MongBang' found. Falling back to heuristic filter...");
				double MZRRcWRr8vb = UnitUtils.ConvertToInternalUnits(10000.0, UnitTypeId.Millimeters);
				List<(Solid, double, string, double)> list3 = list.Where(((Solid Solid, double MinZ, string Info, double Dist) c) => !QtlinMBmgH1(c.Info)).ToList();
				List<(Solid, double, string, double)> list4 = list3.Where(((Solid Solid, double MinZ, string Info, double Dist) c) => c.Dist < MZRRcWRr8vb).ToList();
				List<(Solid, double, string, double)> list5;
				if (list4.Count > 0)
				{
					list5 = list4;
					LogHelper.Log($"Filtered to {list5.Count} close structural solids.");
				}
				else if (list3.Count <= 0)
				{
					list5 = list;
					LogHelper.Log("No structural solids found (blinding filtered all). Using all candidates.");
				}
				else
				{
					list5 = list3;
					LogHelper.Log("No close structural solids found. Using all structural solids.");
				}
				list5.Sort(((Solid Solid, double MinZ, string Info, double Dist) a, (Solid Solid, double MinZ, string Info, double Dist) b) => b.Solid.Volume.CompareTo(a.Solid.Volume));
				LogHelper.Log("Selected Solid: " + list5[0].Item3);
				return list5[0].Item1;
			}
			LogHelper.Log($"Found {list2.Count} solids with SubCategory 'MongBang'. Using SubCategory filter.");
			list2.Sort(((Solid Solid, double MinZ, string Info, double Dist) a, (Solid Solid, double MinZ, string Info, double Dist) b) => b.Solid.Volume.CompareTo(a.Solid.Volume));
			LogHelper.Log("Selected MongBang Solid: " + list2[0].Item3);
			return list2[0].Item1;
		}
		return null;
	}

	private Solid AnyinnTldbK()
	{
		if (jhXinwjvZ3V is FamilyInstance familyInstance)
		{
			Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Fine,
				ComputeReferences = false
			};
			GeometryElement geometryElement = ((Element)familyInstance).get_Geometry(options);
			if (!(geometryElement == null))
			{
				Solid solid = null;
				double num = 0.0;
				foreach (GeometryObject item in geometryElement)
				{
					if (!(item is GeometryInstance geometryInstance))
					{
						continue;
					}
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					Transform transform = geometryInstance.Transform;
					foreach (GeometryObject item2 in symbolGeometry)
					{
						if (!(item2 is Solid { Volume: >0.0 } solid2))
						{
							continue;
						}
						Solid solid3 = SolidUtils.CreateTransformed(solid2, transform);
						string text = "";
						if (solid2.GraphicsStyleId != ElementId.InvalidElementId && pSoinGvVe1d.GetElement(solid2.GraphicsStyleId) is GraphicsStyle { Name: var text2 })
						{
							if (text2 == null)
							{
								text2 = "";
							}
							text = text2;
						}
						if (!text.Contains("MongBang") || solid3.Volume <= num)
						{
							if (solid == null && solid3.Volume > num)
							{
								solid = solid3;
								num = solid3.Volume;
							}
						}
						else
						{
							solid = solid3;
							num = solid3.Volume;
						}
					}
				}
				if (solid != null)
				{
					LogHelper.Log($"GetUnjoinedSolid: Found symbol solid. Volume={solid.Volume:F4}");
				}
				else
				{
					LogHelper.Log("GetUnjoinedSolid: No GeometryInstance/SymbolGeometry found.");
				}
				return solid;
			}
			return null;
		}
		return null;
	}

	private (Solid, double, string, double) rsoinsNnOX4(Solid solid_0, XYZ xyz_0)
	{
		BoundingBoxXYZ boundingBox = solid_0.GetBoundingBox();
		double z = boundingBox.Min.Z;
		double item = ((boundingBox.Min + boundingBox.Max) / 2.0).DistanceTo(xyz_0);
		string value = "None";
		if (solid_0.GraphicsStyleId != ElementId.InvalidElementId && pSoinGvVe1d.GetElement(solid_0.GraphicsStyleId) is GraphicsStyle graphicsStyle)
		{
			value = graphicsStyle.GraphicsStyleCategory.Name;
		}
		string value2 = "None";
		foreach (Face face in solid_0.Faces)
		{
			if (face.MaterialElementId != ElementId.InvalidElementId && pSoinGvVe1d.GetElement(face.MaterialElementId) is Material material)
			{
				value2 = material.Name;
				break;
			}
		}
		string item2 = $"Vol={Math.Round(solid_0.Volume, 3)}, MinZ={Math.Round(z, 3)}, SubCat={value}, Mat={value2}";
		return (solid_0, z, item2, item);
	}

	private void JZQinHEiH8w(Solid solid_0)
	{
		if (!f09inhqcBId.MainStirrup.IsEnabled)
		{
			return;
		}
		LogHelper.Log("=== Creating Main Stirrups (Local Coords) ===");
		EnMVteRcMyU8uLsW8kFY st1Rc7eGxUg = oV9iVFXSvM0(solid_0);
		double num = jhXinwjvZ3V.LookupParameter("Bd_RongDam")?.AsDouble() ?? 0.0;
		double num2 = ((num <= 0.001) ? UnitUtils.ConvertToInternalUnits(f09inhqcBId.BeamWidth, UnitTypeId.Millimeters) : num);
		double num3 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Cover, UnitTypeId.Millimeters);
		double num4 = st1Rc7eGxUg.ZBottom + num3;
		double num5 = jhXinwjvZ3V.LookupParameter("H1")?.AsDouble() ?? 0.0;
		double num6 = jhXinwjvZ3V.LookupParameter("H2")?.AsDouble() ?? 0.0;
		double num7 = jhXinwjvZ3V.LookupParameter("H3")?.AsDouble() ?? 0.0;
		double num8 = num5 + num6 + num7;
		double num9 = ((num8 <= 0.001) ? (st1Rc7eGxUg.ZTop - num3) : (st1Rc7eGxUg.ZBottom + num8 - num3));
		double qPwRcuAwn5a = num4 - st1Rc7eGxUg.Center.Z;
		double IabRc5VQOg0 = num9 - st1Rc7eGxUg.Center.Z;
		double num10 = (st1Rc7eGxUg.BeamMinY + st1Rc7eGxUg.BeamMaxY) / 2.0;
		double num11 = (num2 - 2.0 * num3) / 2.0;
		double XJlRc814FdF = num10 - num11;
		double M28Rc1M5q83 = num10 + num11;
		List<(double, double, string, string, double, double)> list = new List<(double, double, string, string, double, double)>();
		_ = (0.0 - st1Rc7eGxUg.Length) / 2.0;
		double num12 = UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters);
		double beamMinX = st1Rc7eGxUg.BeamMinX;
		double beamMaxX = st1Rc7eGxUg.BeamMaxX;
		double num13 = st1Rc7eGxUg.Length / 2.0;
		if (!f09inhqcBId.HasManualAxis || f09inhqcBId.ManualAxisStart == null || f09inhqcBId.ManualAxisEnd == null)
		{
			Line line = F3UinlNdihE(jhXinwjvZ3V);
			if (line != null)
			{
				XYZ xYZ = st1Rc7eGxUg.nMbRc9pu0tb(new XYZ(0.0, 0.0, 0.0));
				XYZ endPoint = line.GetEndPoint(0);
				XYZ source = (line.GetEndPoint(1) - endPoint).Normalize();
				num13 = (xYZ - endPoint).DotProduct(source);
			}
		}
		else
		{
			XYZ xYZ2 = st1Rc7eGxUg.nMbRc9pu0tb(new XYZ(0.0, 0.0, 0.0));
			XYZ manualAxisStart = f09inhqcBId.ManualAxisStart;
			XYZ xYZ3 = f09inhqcBId.ManualAxisEnd - f09inhqcBId.ManualAxisStart;
			if (!xYZ3.IsZeroLength())
			{
				XYZ source2 = xYZ3.Normalize();
				num13 = (xYZ2 - manualAxisStart).DotProduct(source2);
			}
		}
		if (f09inhqcBId.Spans == null || f09inhqcBId.Spans.Count <= 0)
		{
			List<(double, double)> list2 = PDRinUttf4E(solid_0, st1Rc7eGxUg);
			double num14 = beamMinX;
			double num15 = beamMaxX;
			List<(double, double)> list3 = new List<(double, double)>();
			if (list2.Count != 0)
			{
				double num16 = list2[0].Item1 - list2[0].Item2 / 2.0;
				if (!(num16 <= num14 + num12))
				{
					list3.Add((num14 + num12, num16 - num12));
				}
				for (int i = 0; i < list2.Count - 1; i++)
				{
					double num17 = list2[i].Item1 + list2[i].Item2 / 2.0;
					double num18 = list2[i + 1].Item1 - list2[i + 1].Item2 / 2.0;
					if (num18 > num17 + 2.0 * num12)
					{
						list3.Add((num17 + num12, num18 - num12));
					}
				}
				double num19 = list2[list2.Count - 1].Item1 + list2[list2.Count - 1].Item2 / 2.0;
				if (num15 > num19 + num12)
				{
					list3.Add((num19 + num12, num15 - num12));
				}
			}
			else
			{
				list3.Add((num14 + num12, num15 - num12));
			}
			foreach (var item in list3)
			{
				list.Add((item.Item1, item.Item2, f09inhqcBId.MainStirrup.Diameter, "Rải đều", f09inhqcBId.MainStirrup.Spacing, 0.0));
			}
		}
		else
		{
			foreach (MongBangStirrupSpan s in f09inhqcBId.Spans)
			{
				double num20 = UnitUtils.ConvertToInternalUnits(s.StartStation, UnitTypeId.Millimeters);
				double num21 = UnitUtils.ConvertToInternalUnits(s.EndStation, UnitTypeId.Millimeters);
				double num22 = num20 - num13;
				double num23 = num21 - num13;
				MongBangSupport mongBangSupport = f09inhqcBId.Supports.FirstOrDefault((MongBangSupport x) => Math.Abs(x.Station - s.StartStation) <= x.Width / 2.0 + 10.0);
				if (mongBangSupport != null)
				{
					double num24 = UnitUtils.ConvertToInternalUnits(mongBangSupport.Station, UnitTypeId.Millimeters);
					double num25 = UnitUtils.ConvertToInternalUnits(mongBangSupport.Width, UnitTypeId.Millimeters);
					num22 = num24 + num25 / 2.0 - num13;
				}
				MongBangSupport mongBangSupport2 = f09inhqcBId.Supports.FirstOrDefault((MongBangSupport x) => Math.Abs(x.Station - s.EndStation) <= x.Width / 2.0 + 10.0);
				if (mongBangSupport2 != null)
				{
					double num26 = UnitUtils.ConvertToInternalUnits(mongBangSupport2.Station, UnitTypeId.Millimeters);
					double num27 = UnitUtils.ConvertToInternalUnits(mongBangSupport2.Width, UnitTypeId.Millimeters);
					num23 = num26 - num27 / 2.0 - num13;
				}
				num22 += num12;
				num23 -= num12;
				if (!(num22 >= beamMinX + num12))
				{
					num22 = beamMinX + num12;
				}
				if (!(num23 <= beamMaxX - num12))
				{
					num23 = beamMaxX - num12;
				}
				if (num23 > num22)
				{
					list.Add((num22, num23, s.Diameter, s.LayoutType, s.Spacing, s.SpacingDense));
				}
			}
		}
		RebarHookType ujqRcqdGZdS = vlfineTpooG(f09inhqcBId.MainStirrupHook, RebarStyle.StirrupTie);
		foreach (var item2 in list)
		{
			RebarBarType rebarBarType = RhdiVz89eQF(item2.Item3);
			if (rebarBarType == null)
			{
				continue;
			}
			double num28 = item2.Item2 - item2.Item1;
			if (num28 <= 0.0)
			{
				continue;
			}
			if (item2.Item4.IndexOf("Zone", StringComparison.OrdinalIgnoreCase) < 0)
			{
				lSvinvY8jqq(item2.Item1, item2.Item2, item2.Item5, rebarBarType, f09inhqcBId.TagMainStirrup);
				continue;
			}
			double num29 = ((!(f09inhqcBId.BottomZoneRatio <= 0.0)) ? f09inhqcBId.BottomZoneRatio : 4.0);
			double num30 = UnitUtils.ConvertFromInternalUnits(num28, UnitTypeId.Millimeters);
			double num31 = oJPiVt4td0B(num30 / num29);
			if (!(2.0 * num31 < num30))
			{
				num31 = num30 / 3.0;
			}
			double num32 = UnitUtils.ConvertToInternalUnits(num31, UnitTypeId.Millimeters);
			double num33 = num28 - 2.0 * num32;
			lSvinvY8jqq(item2.Item1, item2.Item1 + num32, item2.Item6, rebarBarType, f09inhqcBId.TagMainStirrupDense);
			double num34 = UnitUtils.ConvertToInternalUnits(item2.Item5, UnitTypeId.Millimeters);
			double num35 = item2.Item1 + num32 + num34;
			double num36 = item2.Item1 + num32 + num33 - num34;
			if (num36 >= num35)
			{
				lSvinvY8jqq(num35, num36, item2.Item5, rebarBarType, f09inhqcBId.TagMainStirrupSpan);
			}
			lSvinvY8jqq(item2.Item1 + num32 + num33, item2.Item2, item2.Item6, rebarBarType, f09inhqcBId.TagMainStirrupDense);
		}
		void lSvinvY8jqq(double double_0, double double_1, double double_2, RebarBarType rebarBarType_0, string string_0, bool bool_0 = true, bool bool_1 = true)
		{
			double num37 = double_1 - double_0;
			if (num37 >= 0.05)
			{
				XYZ xyz_ = new XYZ(double_0, XJlRc814FdF, IabRc5VQOg0);
				XYZ xyz_2 = new XYZ(double_0, XJlRc814FdF, qPwRcuAwn5a);
				XYZ xyz_3 = new XYZ(double_0, M28Rc1M5q83, qPwRcuAwn5a);
				XYZ xyz_4 = new XYZ(double_0, M28Rc1M5q83, IabRc5VQOg0);
				xyz_ = st1Rc7eGxUg.nMbRc9pu0tb(xyz_);
				xyz_2 = st1Rc7eGxUg.nMbRc9pu0tb(xyz_2);
				xyz_3 = st1Rc7eGxUg.nMbRc9pu0tb(xyz_3);
				xyz_4 = st1Rc7eGxUg.nMbRc9pu0tb(xyz_4);
				List<Curve> curves = new List<Curve>
				{
					Line.CreateBound(xyz_, xyz_2),
					Line.CreateBound(xyz_2, xyz_3),
					Line.CreateBound(xyz_3, xyz_4),
					Line.CreateBound(xyz_4, xyz_)
				};
				try
				{
					XYZ basisX = st1Rc7eGxUg.ToGlobal.BasisX;
					Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.StirrupTie, rebarBarType_0, ujqRcqdGZdS, ujqRcqdGZdS, jhXinwjvZ3V, basisX, curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar != null)
					{
						double spacing = UnitUtils.ConvertToInternalUnits(double_2, UnitTypeId.Millimeters);
						rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num37, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						try
						{
							if (!bool_0)
							{
								rebar.IncludeFirstBar = false;
								LogHelper.Log("[Post-Create] Set IncludeFirstBar = false");
							}
							if (!bool_1)
							{
								rebar.IncludeLastBar = false;
								LogHelper.Log("[Post-Create] Set IncludeLastBar = false");
							}
						}
						catch (Exception ex)
						{
							LogHelper.Log("[Post-Create Error] Could not set IncludeFirst/Last: " + ex.Message);
						}
						x0qinPpAbh2(rebar, f09inhqcBId.MainStirrup.Diameter, string_0);
						LogHelper.Log($"Created StirrupSet: Len={num37 * 304.8:F0}, Spc={double_2}, ReqFirst={bool_0}, ReqLast={bool_1}");
					}
				}
				catch (Exception ex2)
				{
					LogHelper.dJPnYzDI6v1($"Error stirrup set {double_0}", ex2);
				}
			}
		}
	}

	private List<(double, double)> PDRinUttf4E(Solid solid_0, EnMVteRcMyU8uLsW8kFY enMVteRcMyU8uLsW8kFY_0)
	{
		List<(double, double)> list = new List<(double, double)>();
		try
		{
			BoundingBoxXYZ boundingBox = solid_0.GetBoundingBox();
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBox.Min, boundingBox.Max));
			foreach (Element item2 in new FilteredElementCollector(pSoinGvVe1d).OfCategory(BuiltInCategory.OST_StructuralColumns).WherePasses(filter).ToElements())
			{
				if (item2 is FamilyInstance)
				{
					BoundingBoxXYZ boundingBoxXYZ = item2.get_BoundingBox((View)null);
					XYZ point = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					XYZ xYZ = enMVteRcMyU8uLsW8kFY_0.ToLocal.OfPoint(point);
					_ = boundingBoxXYZ.Max.X;
					_ = boundingBoxXYZ.Min.X;
					double item = Math.Abs(enMVteRcMyU8uLsW8kFY_0.ToLocal.OfPoint(boundingBoxXYZ.Max).X - enMVteRcMyU8uLsW8kFY_0.ToLocal.OfPoint(boundingBoxXYZ.Min).X);
					list.Add((xYZ.X, item));
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Error finding columns", ex);
		}
		list.Sort(((double, double) a, (double, double) b) => a.Item1.CompareTo(b.Item1));
		return list;
	}

	private void BYqinLfN20g(Solid solid_0)
	{
		if (!f09inhqcBId.HasSingleLegStirrup || f09inhqcBId.SingleStirrupPairs.Count == 0)
		{
			return;
		}
		EnMVteRcMyU8uLsW8kFY KxERcKVPwqB = oV9iVFXSvM0(solid_0);
		RebarBarType r6CRckuXpia = RhdiVz89eQF(f09inhqcBId.SingleLegStirrup.Diameter);
		if (r6CRckuXpia == null)
		{
			LogHelper.dJPnYzDI6v1("Single Stirrup Bar Type not found: " + f09inhqcBId.SingleLegStirrup.Diameter);
			return;
		}
		RebarHookType g1WRcFQ8qb2 = vlfineTpooG(f09inhqcBId.SingleStirrupHook, RebarStyle.Standard) ?? vlfineTpooG(null, RebarStyle.Standard);
		double num = jhXinwjvZ3V.LookupParameter("Bd_RongDam")?.AsDouble() ?? 0.0;
		double num2 = ((!(num <= 0.001)) ? num : UnitUtils.ConvertToInternalUnits(f09inhqcBId.BeamWidth, UnitTypeId.Millimeters));
		double num3 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Cover, UnitTypeId.Millimeters);
		double num4 = UnitUtils.ConvertToInternalUnits(e7kinCAIoCn(f09inhqcBId.MainStirrup.Diameter), UnitTypeId.Millimeters);
		double num5 = UnitUtils.ConvertToInternalUnits(e7kinCAIoCn(f09inhqcBId.MainTop.Diameter), UnitTypeId.Millimeters);
		double num6 = UnitUtils.ConvertToInternalUnits(e7kinCAIoCn(f09inhqcBId.MainBottom.Diameter), UnitTypeId.Millimeters);
		double num7 = num2 - 2.0 * num3;
		List<double> list = new List<double>();
		int quantity = f09inhqcBId.MainTop.Quantity;
		if (quantity > 0)
		{
			double num8 = num7 - num4 - num5;
			if (!(num8 <= 0.0))
			{
				double num9 = (0.0 - num8) / 2.0;
				double num10 = ((quantity > 1) ? (num8 / (double)(quantity - 1)) : 0.0);
				for (int i = 0; i < quantity; i++)
				{
					list.Add(num9 + (double)i * num10);
				}
			}
		}
		List<double> list2 = new List<double>();
		int quantity2 = f09inhqcBId.MainBottom.Quantity;
		if (quantity2 > 0)
		{
			double num11 = num7 - num4 - num6;
			if (num11 > 0.0)
			{
				double num12 = (0.0 - num11) / 2.0;
				double num13 = ((quantity2 <= 1) ? 0.0 : (num11 / (double)(quantity2 - 1)));
				for (int j = 0; j < quantity2; j++)
				{
					list2.Add(num12 + (double)j * num13);
				}
			}
		}
		LogHelper.Log($"[CreateSingleStirrups] Pairs: {f09inhqcBId.SingleStirrupPairs.Count}, TopY: {list.Count}, BotY: {list2.Count}");
		double num14 = jhXinwjvZ3V.LookupParameter("H1")?.AsDouble() ?? 0.0;
		double num15 = jhXinwjvZ3V.LookupParameter("H2")?.AsDouble() ?? 0.0;
		double num16 = jhXinwjvZ3V.LookupParameter("H3")?.AsDouble() ?? 0.0;
		double num17 = num14 + num15 + num16;
		double num18 = KxERcKVPwqB.ZBottom + num3;
		double num19 = ((num17 <= 0.001) ? (KxERcKVPwqB.ZTop - num3) : (KxERcKVPwqB.ZBottom + num17 - num3));
		double bCfRc45fDxa = num18 - KxERcKVPwqB.Center.Z;
		double LXeRcEJUeLq = num19 - KxERcKVPwqB.Center.Z;
		List<(double, double, string, double, double)> list3 = new List<(double, double, string, double, double)>();
		double num20 = KxERcKVPwqB.Length / 2.0;
		if (!f09inhqcBId.HasManualAxis || f09inhqcBId.ManualAxisStart == null || f09inhqcBId.ManualAxisEnd == null)
		{
			Line line = F3UinlNdihE(jhXinwjvZ3V);
			if (line != null)
			{
				XYZ xYZ = KxERcKVPwqB.nMbRc9pu0tb(new XYZ(0.0, 0.0, 0.0));
				XYZ endPoint = line.GetEndPoint(0);
				XYZ source = (line.GetEndPoint(1) - endPoint).Normalize();
				num20 = (xYZ - endPoint).DotProduct(source);
			}
		}
		else
		{
			XYZ xYZ2 = KxERcKVPwqB.nMbRc9pu0tb(new XYZ(0.0, 0.0, 0.0));
			XYZ manualAxisStart = f09inhqcBId.ManualAxisStart;
			XYZ xYZ3 = f09inhqcBId.ManualAxisEnd - f09inhqcBId.ManualAxisStart;
			if (!xYZ3.IsZeroLength())
			{
				XYZ source2 = xYZ3.Normalize();
				num20 = (xYZ2 - manualAxisStart).DotProduct(source2);
			}
		}
		double num21 = UnitUtils.ConvertToInternalUnits(50.0, UnitTypeId.Millimeters);
		double beamMinX = KxERcKVPwqB.BeamMinX;
		double beamMaxX = KxERcKVPwqB.BeamMaxX;
		if (f09inhqcBId.Spans == null || f09inhqcBId.Spans.Count <= 0)
		{
			List<(double, double)> list4 = PDRinUttf4E(solid_0, KxERcKVPwqB);
			double num22 = beamMinX;
			double num23 = beamMaxX;
			List<(double, double)> list5 = new List<(double, double)>();
			if (list4.Count != 0)
			{
				double num24 = list4[0].Item1 - list4[0].Item2 / 2.0;
				if (!(num24 <= num22 + num21))
				{
					list5.Add((num22 + num21, num24 - num21));
				}
				for (int k = 0; k < list4.Count - 1; k++)
				{
					double num25 = list4[k].Item1 + list4[k].Item2 / 2.0;
					double num26 = list4[k + 1].Item1 - list4[k + 1].Item2 / 2.0;
					if (!(num26 <= num25 + 2.0 * num21))
					{
						list5.Add((num25 + num21, num26 - num21));
					}
				}
				double num27 = list4[list4.Count - 1].Item1 + list4[list4.Count - 1].Item2 / 2.0;
				if (num23 > num27 + num21)
				{
					list5.Add((num27 + num21, num23 - num21));
				}
			}
			else
			{
				list5.Add((num22 + num21, num23 - num21));
			}
			foreach (var item in list5)
			{
				list3.Add((item.Item1, item.Item2, "Rải đều", f09inhqcBId.MainStirrup.Spacing, 0.0));
			}
		}
		else
		{
			foreach (MongBangStirrupSpan s in f09inhqcBId.Spans)
			{
				double num28 = UnitUtils.ConvertToInternalUnits(s.StartStation, UnitTypeId.Millimeters);
				double num29 = UnitUtils.ConvertToInternalUnits(s.EndStation, UnitTypeId.Millimeters);
				double rXHRczWK05N = num28 - num20;
				double eA1RTVClArN = num29 - num20;
				MongBangSupport mongBangSupport = f09inhqcBId.Supports.FirstOrDefault((MongBangSupport x) => Math.Abs(x.Station - s.StartStation) <= x.Width / 2.0 + 10.0);
				if (mongBangSupport == null)
				{
					(double, double) tuple = PDRinUttf4E(solid_0, KxERcKVPwqB).FirstOrDefault(((double Station, double Width) x) => Math.Abs(x.Station - rXHRczWK05N) <= x.Width / 2.0 + UnitUtils.ConvertToInternalUnits(10.0, UnitTypeId.Millimeters));
					if (tuple.Item2 > 0.0)
					{
						rXHRczWK05N = tuple.Item1 + tuple.Item2 / 2.0;
					}
				}
				else
				{
					double num30 = UnitUtils.ConvertToInternalUnits(mongBangSupport.Station, UnitTypeId.Millimeters);
					double num31 = UnitUtils.ConvertToInternalUnits(mongBangSupport.Width, UnitTypeId.Millimeters);
					rXHRczWK05N = num30 + num31 / 2.0 - num20;
				}
				MongBangSupport mongBangSupport2 = f09inhqcBId.Supports.FirstOrDefault((MongBangSupport x) => Math.Abs(x.Station - s.EndStation) <= x.Width / 2.0 + 10.0);
				if (mongBangSupport2 != null)
				{
					double num32 = UnitUtils.ConvertToInternalUnits(mongBangSupport2.Station, UnitTypeId.Millimeters);
					double num33 = UnitUtils.ConvertToInternalUnits(mongBangSupport2.Width, UnitTypeId.Millimeters);
					eA1RTVClArN = num32 - num33 / 2.0 - num20;
				}
				else
				{
					(double, double) tuple2 = PDRinUttf4E(solid_0, KxERcKVPwqB).FirstOrDefault(((double Station, double Width) x) => Math.Abs(x.Station - eA1RTVClArN) <= x.Width / 2.0 + UnitUtils.ConvertToInternalUnits(10.0, UnitTypeId.Millimeters));
					if (tuple2.Item2 > 0.0)
					{
						eA1RTVClArN = tuple2.Item1 - tuple2.Item2 / 2.0;
					}
				}
				rXHRczWK05N += num21;
				eA1RTVClArN -= num21;
				if (!(rXHRczWK05N >= beamMinX + num21))
				{
					rXHRczWK05N = beamMinX + num21;
				}
				if (!(eA1RTVClArN <= beamMaxX - num21))
				{
					eA1RTVClArN = beamMaxX - num21;
				}
				if (eA1RTVClArN > rXHRczWK05N)
				{
					list3.Add((rXHRczWK05N, eA1RTVClArN, s.LayoutType, s.Spacing, s.SpacingDense));
				}
			}
		}
		XYZ XoORcA9ewmE = KxERcKVPwqB.ToGlobal.BasisX;
		List<int[]> list6 = f09inhqcBId.SingleStirrupPairs.Where((int[] p) => p[0] != p[1]).ToList();
		List<int[]> list7 = f09inhqcBId.SingleStirrupPairs.Where((int[] p) => p[0] == p[1]).ToList();
		if (list6.Count > 0)
		{
			RebarHookType FQBRTsGUgPQ = vlfineTpooG(f09inhqcBId.SingleStirrupHook, RebarStyle.StirrupTie) ?? vlfineTpooG(f09inhqcBId.MainStirrupHook, RebarStyle.StirrupTie) ?? vlfineTpooG(null, RebarStyle.StirrupTie);
			double X7oRTnUIJ3t = (KxERcKVPwqB.BeamMinY + KxERcKVPwqB.BeamMaxY) / 2.0;
			double num34 = num5 / 2.0 + r6CRckuXpia.BarNominalDiameter / 2.0;
			double num35 = num6 / 2.0 + r6CRckuXpia.BarNominalDiameter / 2.0;
			double num36 = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
			foreach (int[] item2 in list6)
			{
				int num37 = Math.Min(item2[0], item2[1]);
				int num38 = Math.Max(item2[0], item2[1]);
				if (num37 >= list.Count || num38 >= list.Count || num37 >= list2.Count || num38 >= list2.Count)
				{
					continue;
				}
				double lTaRTLPqUlT = Math.Min(list[num37] - num34, list2[num37] - num35);
				double q6aRTCtEuU3 = Math.Max(list[num38] + num34, list2[num38] + num35);
				if (!(q6aRTCtEuU3 - lTaRTLPqUlT >= num36))
				{
					double num39 = (lTaRTLPqUlT + q6aRTCtEuU3) / 2.0;
					lTaRTLPqUlT = num39 - num36 / 2.0;
					q6aRTCtEuU3 = num39 + num36 / 2.0;
				}
				foreach (var item3 in list3)
				{
					Action<double, double, double, string, bool, bool> action = (double zA, double zB, double zSpc, string tagVal, bool incF, bool incL) =>
					{
						double spacing = UnitUtils.ConvertToInternalUnits(zSpc, UnitTypeId.Millimeters);
						double num58 = zB - zA;
						if (num58 > 0.0)
						{
							XYZ xYZ4 = KxERcKVPwqB.nMbRc9pu0tb(new XYZ(zA, X7oRTnUIJ3t + lTaRTLPqUlT, LXeRcEJUeLq));
							XYZ xYZ5 = KxERcKVPwqB.nMbRc9pu0tb(new XYZ(zA, X7oRTnUIJ3t + lTaRTLPqUlT, bCfRc45fDxa));
							XYZ xYZ6 = KxERcKVPwqB.nMbRc9pu0tb(new XYZ(zA, X7oRTnUIJ3t + q6aRTCtEuU3, bCfRc45fDxa));
							XYZ xYZ7 = KxERcKVPwqB.nMbRc9pu0tb(new XYZ(zA, X7oRTnUIJ3t + q6aRTCtEuU3, LXeRcEJUeLq));
							List<Curve> curves = new List<Curve>
							{
								Line.CreateBound(xYZ4, xYZ5),
								Line.CreateBound(xYZ5, xYZ6),
								Line.CreateBound(xYZ6, xYZ7),
								Line.CreateBound(xYZ7, xYZ4)
							};
							try
							{
								Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.StirrupTie, r6CRckuXpia, FQBRTsGUgPQ, FQBRTsGUgPQ, jhXinwjvZ3V, XoORcA9ewmE, curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar != null)
								{
									rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num58, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									if (!incF)
									{
										rebar.IncludeFirstBar = false;
									}
									if (!incL)
									{
										rebar.IncludeLastBar = false;
									}
									string string_ = ((!string.IsNullOrEmpty(f09inhqcBId.TagClosedStirrup)) ? f09inhqcBId.TagClosedStirrup : tagVal);
									x0qinPpAbh2(rebar, f09inhqcBId.SingleLegStirrup.Diameter, string_);
								}
							}
							catch (Exception ex)
							{
								LogHelper.dJPnYzDI6v1("Error Closed Stirrup", ex);
							}
						}
					};
					if (item3.Item3.IndexOf("Zone", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						double num40 = ((f09inhqcBId.BottomZoneRatio <= 0.0) ? 4.0 : f09inhqcBId.BottomZoneRatio);
						double num41 = item3.Item2 - item3.Item1;
						double num42 = UnitUtils.ConvertFromInternalUnits(num41, UnitTypeId.Millimeters);
						double num43 = oJPiVt4td0B(num42 / num40);
						if (!(2.0 * num43 < num42))
						{
							num43 = num42 / 3.0;
						}
						double num44 = UnitUtils.ConvertToInternalUnits(num43, UnitTypeId.Millimeters);
						double num45 = num41 - 2.0 * num44;
						action(item3.Item1, item3.Item1 + num44, item3.Item5, f09inhqcBId.TagSingleLegStirrupDense, arg5: true, arg6: true);
						double num46 = UnitUtils.ConvertToInternalUnits(item3.Item4, UnitTypeId.Millimeters);
						double num47 = item3.Item1 + num44 + num46;
						double num48 = item3.Item1 + num44 + num45 - num46;
						if (!(num48 < num47))
						{
							action(num47, num48, item3.Item4, f09inhqcBId.TagSingleLegStirrupSpan, arg5: true, arg6: true);
						}
						action(item3.Item1 + num44 + num45, item3.Item2, item3.Item5, f09inhqcBId.TagSingleLegStirrupDense, arg5: true, arg6: true);
					}
					else
					{
						action(item3.Item1, item3.Item2, item3.Item4, f09inhqcBId.TagSingleLegStirrup, arg5: true, arg6: true);
					}
				}
			}
		}
		if (list7.Count <= 0)
		{
			return;
		}
		foreach (int[] item4 in list7)
		{
			int VQXRTNnsnZZ = item4[0];
			int GfXRTc3jhlU = item4[1];
			if (VQXRTNnsnZZ >= list.Count || GfXRTc3jhlU >= list2.Count)
			{
				continue;
			}
			double d8aRTmjGe7N = list[VQXRTNnsnZZ];
			double fNbRT9RAckL = list2[GfXRTc3jhlU];
			double WFWRTj0K5gV = num5 / 2.0 + r6CRckuXpia.BarNominalDiameter / 2.0;
			double H4BRTxMky8H = num6 / 2.0 + r6CRckuXpia.BarNominalDiameter / 2.0;
			double jjCRTMDFa8C = (KxERcKVPwqB.BeamMinY + KxERcKVPwqB.BeamMaxY) / 2.0;
			foreach (var item5 in list3)
			{
				Action<double, double, double, string, bool, bool> action2 = (double zA, double zB, double zSpc, string tagVal, bool incF, bool incL) =>
				{
					double spacing = UnitUtils.ConvertToInternalUnits(zSpc, UnitTypeId.Millimeters);
					double num58 = zB - zA;
					if (num58 > 0.0)
					{
						XYZ endpoint = KxERcKVPwqB.nMbRc9pu0tb(new XYZ(zA, jjCRTMDFa8C + fNbRT9RAckL + H4BRTxMky8H, bCfRc45fDxa));
						XYZ endpoint2 = KxERcKVPwqB.nMbRc9pu0tb(new XYZ(zA, jjCRTMDFa8C + d8aRTmjGe7N + WFWRTj0K5gV, LXeRcEJUeLq));
						HTRebarHookOrientation hTRebarHookOrientation = HTRebarHookOrientation.Right;
						try
						{
							Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.Standard, r6CRckuXpia, g1WRcFQ8qb2, g1WRcFQ8qb2, jhXinwjvZ3V, XoORcA9ewmE, new List<Curve> { Line.CreateBound(endpoint, endpoint2) }, hTRebarHookOrientation, hTRebarHookOrientation, useExistingShapeIfPossible: true, createNewShape: true);
							if (rebar != null)
							{
								rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num58, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
								if (!incF)
								{
									rebar.IncludeFirstBar = false;
								}
								if (!incL)
								{
									rebar.IncludeLastBar = false;
								}
								x0qinPpAbh2(rebar, f09inhqcBId.SingleLegStirrup.Diameter, tagVal);
							}
						}
						catch (Exception ex)
						{
							LogHelper.dJPnYzDI6v1($"Error Single Stirrup {VQXRTNnsnZZ}-{GfXRTc3jhlU}", ex);
						}
					}
				};
				if (item5.Item3.IndexOf("Zone", StringComparison.OrdinalIgnoreCase) < 0)
				{
					action2(item5.Item1, item5.Item2, item5.Item4, f09inhqcBId.TagSingleLegStirrup, arg5: true, arg6: true);
					continue;
				}
				double num49 = ((!(f09inhqcBId.BottomZoneRatio <= 0.0)) ? f09inhqcBId.BottomZoneRatio : 4.0);
				double num50 = item5.Item2 - item5.Item1;
				double num51 = UnitUtils.ConvertFromInternalUnits(num50, UnitTypeId.Millimeters);
				double num52 = oJPiVt4td0B(num51 / num49);
				if (!(2.0 * num52 < num51))
				{
					num52 = num51 / 3.0;
				}
				double num53 = UnitUtils.ConvertToInternalUnits(num52, UnitTypeId.Millimeters);
				double num54 = num50 - 2.0 * num53;
				action2(item5.Item1, item5.Item1 + num53, item5.Item5, f09inhqcBId.TagSingleLegStirrupDense, arg5: true, arg6: true);
				double num55 = UnitUtils.ConvertToInternalUnits(item5.Item4, UnitTypeId.Millimeters);
				double num56 = item5.Item1 + num53 + num55;
				double num57 = item5.Item1 + num53 + num54 - num55;
				if (num57 >= num56)
				{
					action2(num56, num57, item5.Item4, f09inhqcBId.TagSingleLegStirrupSpan, arg5: true, arg6: true);
				}
				action2(item5.Item1 + num53 + num54, item5.Item2, item5.Item5, f09inhqcBId.TagSingleLegStirrupDense, arg5: true, arg6: true);
			}
		}
	}

	private double e7kinCAIoCn(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return 0.0;
		}
		if (!double.TryParse(new string(string_0.Where((char c) => char.IsDigit(c) || c == '.').ToArray()), out var result))
		{
			return 0.0;
		}
		return result;
	}

	private List<(double, double)> ErxiniCJUyu(Solid solid_0, bool bool_0, XYZ xyz_0, XYZ xyz_1)
	{
		List<(double, double)> list = new List<(double, double)>();
		try
		{
			BoundingBoxXYZ boundingBox = solid_0.GetBoundingBox();
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBox.Min, boundingBox.Max));
			foreach (Element item3 in new FilteredElementCollector(pSoinGvVe1d).OfCategory(BuiltInCategory.OST_StructuralColumns).WherePasses(filter).ToElements())
			{
				if (!(item3.get_Geometry(new Options()) == null))
				{
					BoundingBoxXYZ boundingBoxXYZ = item3.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
						double item = ((!bool_0) ? (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) : (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X));
						double item2 = ((!bool_0) ? xYZ.Y : xYZ.X);
						list.Add((item2, item));
					}
				}
			}
			list.Sort(((double, double) a, (double, double) b) => a.Item1.CompareTo(b.Item1));
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Error finding columns", ex);
		}
		return list;
	}

	private RebarHookType vlfineTpooG(string string_0 = null, RebarStyle? nullable_0 = null)
	{
		List<RebarHookType> list = new FilteredElementCollector(pSoinGvVe1d).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList();
		if (list.Count != 0)
		{
			if (!string.IsNullOrEmpty(string_0) && !string_0.Equals("None", StringComparison.OrdinalIgnoreCase))
			{
				RebarHookType rebarHookType = list.FirstOrDefault((RebarHookType h) => h.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
				if (rebarHookType != null && (!nullable_0.HasValue || rebarHookType.Style == nullable_0.Value))
				{
					return rebarHookType;
				}
			}
			List<RebarHookType> list2 = ((!nullable_0.HasValue) ? list : list.Where((RebarHookType h) => h.Style == nullable_0.Value).ToList());
			if (list2.Count != 0)
			{
				if (nullable_0 != RebarStyle.Standard)
				{
					double q71RTBK5n2p = Math.PI * 3.0 / 4.0;
					List<RebarHookType> list3 = list2.Where((RebarHookType h) => Math.Abs(h.HookAngle - q71RTBK5n2p) < 0.15).ToList();
					RebarHookType rebarHookType2 = list3.FirstOrDefault((RebarHookType h) => h.Name.IndexOf("Seismic", StringComparison.OrdinalIgnoreCase) >= 0 || h.Name.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || h.Name.IndexOf("Tie", StringComparison.OrdinalIgnoreCase) >= 0);
					if (rebarHookType2 != null)
					{
						return rebarHookType2;
					}
					if (list3.Count > 0)
					{
						return list3.First();
					}
					RebarHookType rebarHookType3 = list2.FirstOrDefault((RebarHookType h) => h.Name.IndexOf("Stirrup", StringComparison.OrdinalIgnoreCase) >= 0 || h.Name.IndexOf("Tie", StringComparison.OrdinalIgnoreCase) >= 0);
					if (rebarHookType3 != null)
					{
						return rebarHookType3;
					}
				}
				else
				{
					double xFYRTbGWUhc = Math.PI;
					List<RebarHookType> list4 = list2.Where((RebarHookType h) => Math.Abs(h.HookAngle - xFYRTbGWUhc) < 0.15).ToList();
					if (list4.Count > 0)
					{
						return list4.First();
					}
					RebarHookType rebarHookType4 = list2.FirstOrDefault((RebarHookType h) => h.Name.IndexOf("180", StringComparison.OrdinalIgnoreCase) >= 0 || h.Name.IndexOf("Standard", StringComparison.OrdinalIgnoreCase) >= 0);
					if (rebarHookType4 != null)
					{
						return rebarHookType4;
					}
				}
				return list2.FirstOrDefault();
			}
			return null;
		}
		return null;
	}

	private Line F3UinlNdihE(Element element_1)
	{
		if (!(element_1.Location is LocationCurve { Curve: Line curve }))
		{
			BoundingBoxXYZ boundingBoxXYZ = element_1.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double num = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
				double num2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
				XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				if (num <= num2)
				{
					return Line.CreateBound(new XYZ(xYZ.X, boundingBoxXYZ.Min.Y, xYZ.Z), new XYZ(xYZ.X, boundingBoxXYZ.Max.Y, xYZ.Z));
				}
				return Line.CreateBound(new XYZ(boundingBoxXYZ.Min.X, xYZ.Y, xYZ.Z), new XYZ(boundingBoxXYZ.Max.X, xYZ.Y, xYZ.Z));
			}
			return null;
		}
		return curve;
	}

	private bool QtlinMBmgH1(string string_0)
	{
		string_0 = string_0.ToLower();
		if (string_0.Contains("lót") || string_0.Contains("blinding") || string_0.Contains("betonglot"))
		{
			return true;
		}
		return string_0.Contains("btl");
	}

	private double lofin9yqaB9(RebarBarType rebarBarType_0)
	{
		return rebarBarType_0?.BarModelDiameter ?? 0.0;
	}

	private void CVwinxC3CV5(Solid solid_0)
	{
		if (!f09inhqcBId.MainTop.IsEnabled)
		{
			return;
		}
		LogHelper.Log("=== Creating Main Top Bars (Local Coords) ===");
		EnMVteRcMyU8uLsW8kFY enMVteRcMyU8uLsW8kFY = oV9iVFXSvM0(solid_0);
		double num = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Cover, UnitTypeId.Millimeters);
		RebarBarType rebarBarType_ = RhdiVz89eQF(f09inhqcBId.MainStirrup.Diameter);
		double num2 = lofin9yqaB9(rebarBarType_);
		RebarBarType rebarBarType = RhdiVz89eQF(f09inhqcBId.MainTop.Diameter);
		if (rebarBarType == null)
		{
			return;
		}
		double num3 = lofin9yqaB9(rebarBarType);
		double z = enMVteRcMyU8uLsW8kFY.ZTop - num - num2 - num3 / 2.0 - enMVteRcMyU8uLsW8kFY.Center.Z;
		double num4 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.BeamWidth, UnitTypeId.Millimeters);
		double num5 = jhXinwjvZ3V.LookupParameter("Bd_RongDam")?.AsDouble() ?? 0.0;
		if (num5 > 0.001)
		{
			num4 = num5;
		}
		if (!(num4 > 0.001))
		{
			num4 = enMVteRcMyU8uLsW8kFY.BeamMaxY - enMVteRcMyU8uLsW8kFY.BeamMinY;
		}
		double num6 = num4 - 2.0 * num - 2.0 * num2 - num3;
		if (num6 <= 0.0)
		{
			num6 = 0.01;
		}
		double num7 = enMVteRcMyU8uLsW8kFY.BeamMaxX - enMVteRcMyU8uLsW8kFY.BeamMinX;
		double val = enMVteRcMyU8uLsW8kFY.ClipLength - 2.0 * num;
		double num8 = Math.Min(num7 - 2.0 * num, val);
		double y = (enMVteRcMyU8uLsW8kFY.BeamMinY + enMVteRcMyU8uLsW8kFY.BeamMaxY) / 2.0 - num6 / 2.0;
		XYZ xYZ = new XYZ((enMVteRcMyU8uLsW8kFY.BeamMinX + enMVteRcMyU8uLsW8kFY.BeamMaxX) / 2.0, y, z);
		XYZ xyz_ = xYZ - XYZ.BasisX * (num8 / 2.0);
		XYZ xyz_2 = xYZ + XYZ.BasisX * (num8 / 2.0);
		XYZ xYZ2 = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_);
		XYZ xYZ3 = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_2);
		List<Curve> list = new List<Curve>();
		double num9 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.AnchorageTopLength, UnitTypeId.Millimeters);
		XYZ xYZ4 = -XYZ.BasisZ;
		if (num9 <= 0.001)
		{
			list.Add(Line.CreateBound(xYZ2, xYZ3));
		}
		else
		{
			XYZ endpoint = xYZ2 + xYZ4 * num9;
			XYZ endpoint2 = xYZ3 + xYZ4 * num9;
			list.Add(Line.CreateBound(endpoint, xYZ2));
			list.Add(Line.CreateBound(xYZ2, xYZ3));
			list.Add(Line.CreateBound(xYZ3, endpoint2));
		}
		try
		{
			XYZ basisY = enMVteRcMyU8uLsW8kFY.ToGlobal.BasisY;
			Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.Standard, rebarBarType, null, null, jhXinwjvZ3V, basisY, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				int num10 = f09inhqcBId.MainTop.Quantity;
				if (num10 < 2)
				{
					num10 = 2;
				}
				rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num10, num6, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				x0qinPpAbh2(rebar, f09inhqcBId.MainTop.Diameter, f09inhqcBId.TagMainTop);
				LogHelper.Log($"Created Main Top Bars: Qty={num10}, ArrayLen={num6}");
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Error creating Main Top Bars", ex);
		}
	}

	private void icPinmeHwil(Solid solid_0)
	{
		if (!f09inhqcBId.MainTopLayer2.IsEnabled)
		{
			return;
		}
		EnMVteRcMyU8uLsW8kFY enMVteRcMyU8uLsW8kFY = oV9iVFXSvM0(solid_0);
		double num = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Cover, UnitTypeId.Millimeters);
		double num2 = lofin9yqaB9(RhdiVz89eQF(f09inhqcBId.MainStirrup.Diameter));
		double num3 = lofin9yqaB9(RhdiVz89eQF(f09inhqcBId.MainTop.Diameter));
		RebarBarType rebarBarType = RhdiVz89eQF(f09inhqcBId.MainTopLayer2.Diameter);
		if (rebarBarType == null)
		{
			return;
		}
		double num4 = lofin9yqaB9(rebarBarType);
		double num5 = UnitUtils.ConvertToInternalUnits(30.0, UnitTypeId.Millimeters);
		if (num3 > num5)
		{
			num5 = num3;
		}
		double z = enMVteRcMyU8uLsW8kFY.ZTop - num - num2 - num3 / 2.0 - num3 / 2.0 - num5 - num4 / 2.0 - enMVteRcMyU8uLsW8kFY.Center.Z;
		double num6 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.BeamWidth, UnitTypeId.Millimeters);
		double num7 = jhXinwjvZ3V.LookupParameter("Bd_RongDam")?.AsDouble() ?? 0.0;
		if (!(num7 <= 0.001))
		{
			num6 = num7;
		}
		if (!(num6 > 0.001))
		{
			num6 = enMVteRcMyU8uLsW8kFY.BeamMaxY - enMVteRcMyU8uLsW8kFY.BeamMinY;
		}
		double num8 = num6 - 2.0 * num - 2.0 * num2 - num4;
		if (!(num8 > 0.0))
		{
			num8 = 0.01;
		}
		double num9 = enMVteRcMyU8uLsW8kFY.BeamMaxX - enMVteRcMyU8uLsW8kFY.BeamMinX;
		double val = enMVteRcMyU8uLsW8kFY.ClipLength - 2.0 * num;
		double num10 = Math.Min(num9 - 2.0 * num, val);
		double y = (enMVteRcMyU8uLsW8kFY.BeamMinY + enMVteRcMyU8uLsW8kFY.BeamMaxY) / 2.0 - num8 / 2.0;
		XYZ xYZ = new XYZ((enMVteRcMyU8uLsW8kFY.BeamMinX + enMVteRcMyU8uLsW8kFY.BeamMaxX) / 2.0, y, z);
		XYZ xyz_ = xYZ - XYZ.BasisX * (num10 / 2.0);
		XYZ xyz_2 = xYZ + XYZ.BasisX * (num10 / 2.0);
		XYZ endpoint = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_);
		XYZ endpoint2 = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_2);
		List<Curve> list = new List<Curve>();
		list.Add(Line.CreateBound(endpoint, endpoint2));
		try
		{
			XYZ basisY = enMVteRcMyU8uLsW8kFY.ToGlobal.BasisY;
			Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.Standard, rebarBarType, null, null, jhXinwjvZ3V, basisY, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				int num11 = f09inhqcBId.MainTopLayer2.Quantity;
				if (num11 < 2)
				{
					num11 = 2;
				}
				rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num11, num8, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				x0qinPpAbh2(rebar, f09inhqcBId.MainTopLayer2.Diameter, f09inhqcBId.TagMainTop);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Error creating Main Top Bars Layer 2", ex);
		}
	}

	private void Wkdinjk3fxY(Solid solid_0)
	{
		EnMVteRcMyU8uLsW8kFY enMVteRcMyU8uLsW8kFY = oV9iVFXSvM0(solid_0);
		double num = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Cover, UnitTypeId.Millimeters);
		RebarBarType rebarBarType_ = RhdiVz89eQF(f09inhqcBId.MainStirrup.Diameter);
		double num2 = lofin9yqaB9(rebarBarType_);
		RebarBarType rebarBarType = RhdiVz89eQF(f09inhqcBId.MainBottom.Diameter);
		if (rebarBarType == null)
		{
			return;
		}
		double num3 = lofin9yqaB9(rebarBarType);
		double z = enMVteRcMyU8uLsW8kFY.ZBottom + num + num2 + num3 / 2.0 - enMVteRcMyU8uLsW8kFY.Center.Z;
		double num4 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.BeamWidth, UnitTypeId.Millimeters);
		double num5 = jhXinwjvZ3V.LookupParameter("Bd_RongDam")?.AsDouble() ?? 0.0;
		if (num5 > 0.001)
		{
			num4 = num5;
		}
		if (!(num4 > 0.001))
		{
			num4 = enMVteRcMyU8uLsW8kFY.BeamMaxY - enMVteRcMyU8uLsW8kFY.BeamMinY;
		}
		double num6 = num4 - 2.0 * num - 2.0 * num2 - num3;
		if (!(num6 > 0.0))
		{
			num6 = 0.01;
		}
		double num7 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.MainBottomOffsetMM, UnitTypeId.Millimeters);
		double num8 = enMVteRcMyU8uLsW8kFY.BeamMaxX - enMVteRcMyU8uLsW8kFY.BeamMinX;
		double val = enMVteRcMyU8uLsW8kFY.ClipLength - 2.0 * (num + num7);
		double num9 = Math.Min(num8 - 2.0 * (num + num7), val);
		double num10 = (enMVteRcMyU8uLsW8kFY.BeamMinY + enMVteRcMyU8uLsW8kFY.BeamMaxY) / 2.0;
		double x = (enMVteRcMyU8uLsW8kFY.BeamMinX + enMVteRcMyU8uLsW8kFY.BeamMaxX) / 2.0;
		double y = num10 - num6 / 2.0;
		XYZ xYZ = new XYZ(x, y, z);
		XYZ xyz_ = xYZ - XYZ.BasisX * (num9 / 2.0);
		XYZ xyz_2 = xYZ + XYZ.BasisX * (num9 / 2.0);
		XYZ xYZ2 = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_);
		XYZ xYZ3 = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_2);
		List<Curve> list = new List<Curve>();
		double num11 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.AnchorageBottomLength, UnitTypeId.Millimeters);
		if (!(num11 <= 0.001))
		{
			XYZ endpoint = xYZ2 + XYZ.BasisZ * num11;
			XYZ endpoint2 = xYZ3 + XYZ.BasisZ * num11;
			list.Add(Line.CreateBound(endpoint, xYZ2));
			list.Add(Line.CreateBound(xYZ2, xYZ3));
			list.Add(Line.CreateBound(xYZ3, endpoint2));
		}
		else
		{
			list.Add(Line.CreateBound(xYZ2, xYZ3));
		}
		try
		{
			XYZ basisY = enMVteRcMyU8uLsW8kFY.ToGlobal.BasisY;
			Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.Standard, rebarBarType, null, null, jhXinwjvZ3V, basisY, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				int num12 = f09inhqcBId.MainBottom.Quantity;
				if (num12 < 2)
				{
					num12 = 2;
				}
				rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num12, num6, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				x0qinPpAbh2(rebar, f09inhqcBId.MainBottom.Diameter, f09inhqcBId.TagMainBottom);
				LogHelper.Log($"Created Main Bottom Bars: Qty={num12}, ArrayLen={num6}");
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Error creating Main Bottom Bars", ex);
		}
	}

	private void KK8inNhh5Hd(Solid solid_0)
	{
		if (!f09inhqcBId.IsMainTopExtraEnabled)
		{
			return;
		}
		try
		{
			EnMVteRcMyU8uLsW8kFY enMVteRcMyU8uLsW8kFY = oV9iVFXSvM0(solid_0);
			double num = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Cover, UnitTypeId.Millimeters);
			RebarBarType rebarBarType_ = RhdiVz89eQF(f09inhqcBId.MainStirrup.Diameter);
			double num2 = lofin9yqaB9(rebarBarType_);
			RebarBarType rebarBarType_2 = RhdiVz89eQF(f09inhqcBId.MainTop.Diameter);
			double num3 = lofin9yqaB9(rebarBarType_2);
			foreach (MongBangExtraRebar mainTopExtra in f09inhqcBId.MainTopExtraList)
			{
				if (!mainTopExtra.IsValid)
				{
					continue;
				}
				RebarBarType rebarBarType = RhdiVz89eQF(mainTopExtra.Diameter);
				if (rebarBarType == null)
				{
					continue;
				}
				double num4 = lofin9yqaB9(rebarBarType);
				int num5 = -1;
				Match match = Regex.Match(mainTopExtra.LocationName ?? "", "\\d+");
				if (match.Success)
				{
					num5 = int.Parse(match.Value) - 1;
				}
				if (num5 < 0 || num5 >= f09inhqcBId.Spans.Count)
				{
					continue;
				}
				MongBangStirrupSpan a9VRTwwa0CL = f09inhqcBId.Spans[num5];
				if (a9VRTwwa0CL.Length < 500.0)
				{
					continue;
				}
				double num6 = f09inhqcBId.Supports.FirstOrDefault((MongBangSupport s) => Math.Abs(s.Station - a9VRTwwa0CL.StartStation) < 1.0)?.Width ?? 300.0;
				double num7 = f09inhqcBId.Supports.FirstOrDefault((MongBangSupport s) => Math.Abs(s.Station - a9VRTwwa0CL.EndStation) < 1.0)?.Width ?? 300.0;
				double num8 = a9VRTwwa0CL.Length - num6 / 2.0 - num7 / 2.0;
				double num9 = num8 - 100.0;
				if (!(num9 >= 0.0))
				{
					num9 = num8;
				}
				double num10 = ((f09inhqcBId.TopZoneRatio <= 0.0) ? 4.0 : f09inhqcBId.TopZoneRatio);
				double num11 = oJPiVt4td0B(num9 / num10);
				if (!(2.0 * num11 < num9))
				{
					num11 = num9 / 3.0;
				}
				double num12 = mainTopExtra.LeftOffset ?? (num11 + 50.0);
				double num13 = mainTopExtra.RightOffset ?? (num11 + 50.0);
				double num14 = num6 / 2.0 + num12;
				double num15 = num7 / 2.0 + num13;
				double num16 = a9VRTwwa0CL.Length - num14 - num15;
				if (!(num16 >= 50.0))
				{
					num16 = 50.0;
				}
				double num17 = num16;
				num16 = oJPiVt4td0B(num16);
				double num18 = UnitUtils.ConvertToInternalUnits(num16, UnitTypeId.Millimeters);
				double value = a9VRTwwa0CL.StartStation + num14 + num17 / 2.0;
				double x = (0.0 - enMVteRcMyU8uLsW8kFY.Length) / 2.0 + UnitUtils.ConvertToInternalUnits(value, UnitTypeId.Millimeters);
				double num19 = num3;
				double z = enMVteRcMyU8uLsW8kFY.ZTop - num - num2 - num3 - num19 - num4 / 2.0 - enMVteRcMyU8uLsW8kFY.Center.Z;
				double num20 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.BeamWidth, UnitTypeId.Millimeters);
				double num21 = jhXinwjvZ3V.LookupParameter("Bd_RongDam")?.AsDouble() ?? 0.0;
				if (!(num21 <= 0.001))
				{
					num20 = num21;
				}
				if (!(num20 > 0.001))
				{
					num20 = enMVteRcMyU8uLsW8kFY.BeamMaxY - enMVteRcMyU8uLsW8kFY.BeamMinY;
				}
				double num22 = (enMVteRcMyU8uLsW8kFY.BeamMinY + enMVteRcMyU8uLsW8kFY.BeamMaxY) / 2.0;
				double num23 = num20 - 2.0 * num - 2.0 * num2 - num4;
				if (!(num23 > 0.0))
				{
					num23 = 0.01;
				}
				double y = num22 - num23 / 2.0;
				XYZ xYZ = new XYZ(x, y, z);
				XYZ xyz_ = xYZ - XYZ.BasisX * (num18 / 2.0);
				XYZ xyz_2 = xYZ + XYZ.BasisX * (num18 / 2.0);
				XYZ endpoint = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_);
				XYZ endpoint2 = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_2);
				List<Curve> list = new List<Curve> { Line.CreateBound(endpoint, endpoint2) };
				XYZ basisY = enMVteRcMyU8uLsW8kFY.ToGlobal.BasisY;
				if (list.Count > 0)
				{
					Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.Standard, rebarBarType, null, null, jhXinwjvZ3V, basisY, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					int num24 = mainTopExtra.Quantity;
					if (num24 < 1)
					{
						num24 = 2;
					}
					rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num24, num23, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					x0qinPpAbh2(rebar, mainTopExtra.Diameter, f09inhqcBId.TagMainTopExtra);
					LogHelper.Log($"Created Top Extra Span {num5 + 1}: {mainTopExtra.Diameter} x {num24}");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Error extra top", ex);
		}
	}

	private void MS5inc8uIO8(Solid solid_0)
	{
		if (!f09inhqcBId.MainBottomLayer2.IsEnabled)
		{
			return;
		}
		EnMVteRcMyU8uLsW8kFY enMVteRcMyU8uLsW8kFY = oV9iVFXSvM0(solid_0);
		double num = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Cover, UnitTypeId.Millimeters);
		double num2 = lofin9yqaB9(RhdiVz89eQF(f09inhqcBId.MainStirrup.Diameter));
		double num3 = lofin9yqaB9(RhdiVz89eQF(f09inhqcBId.MainBottom.Diameter));
		RebarBarType rebarBarType = RhdiVz89eQF(f09inhqcBId.MainBottomLayer2.Diameter);
		if (rebarBarType == null)
		{
			return;
		}
		double num4 = lofin9yqaB9(rebarBarType);
		double num5 = UnitUtils.ConvertToInternalUnits(30.0, UnitTypeId.Millimeters);
		if (!(num3 <= num5))
		{
			num5 = num3;
		}
		double z = enMVteRcMyU8uLsW8kFY.ZBottom + num + num2 + num3 / 2.0 + num3 / 2.0 + num5 + num4 / 2.0 - enMVteRcMyU8uLsW8kFY.Center.Z;
		double num6 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.BeamWidth, UnitTypeId.Millimeters);
		double num7 = jhXinwjvZ3V.LookupParameter("Bd_RongDam")?.AsDouble() ?? 0.0;
		if (!(num7 <= 0.001))
		{
			num6 = num7;
		}
		if (!(num6 > 0.001))
		{
			num6 = enMVteRcMyU8uLsW8kFY.BeamMaxY - enMVteRcMyU8uLsW8kFY.BeamMinY;
		}
		double num8 = num6 - 2.0 * num - 2.0 * num2 - num4;
		if (!(num8 > 0.0))
		{
			num8 = 0.01;
		}
		double num9 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.MainBottomOffsetMM, UnitTypeId.Millimeters);
		double num10 = enMVteRcMyU8uLsW8kFY.BeamMaxX - enMVteRcMyU8uLsW8kFY.BeamMinX;
		double val = enMVteRcMyU8uLsW8kFY.ClipLength - 2.0 * (num + num9);
		double num11 = Math.Min(num10 - 2.0 * (num + num9), val);
		double y = (enMVteRcMyU8uLsW8kFY.BeamMinY + enMVteRcMyU8uLsW8kFY.BeamMaxY) / 2.0 - num8 / 2.0;
		XYZ xYZ = new XYZ((enMVteRcMyU8uLsW8kFY.BeamMinX + enMVteRcMyU8uLsW8kFY.BeamMaxX) / 2.0, y, z);
		XYZ xyz_ = xYZ - XYZ.BasisX * (num11 / 2.0);
		XYZ xyz_2 = xYZ + XYZ.BasisX * (num11 / 2.0);
		XYZ endpoint = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_);
		XYZ endpoint2 = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_2);
		List<Curve> list = new List<Curve>();
		list.Add(Line.CreateBound(endpoint, endpoint2));
		try
		{
			XYZ basisY = enMVteRcMyU8uLsW8kFY.ToGlobal.BasisY;
			Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.Standard, rebarBarType, null, null, jhXinwjvZ3V, basisY, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				int num12 = f09inhqcBId.MainBottomLayer2.Quantity;
				if (num12 < 2)
				{
					num12 = 2;
				}
				rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num12, num8, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				x0qinPpAbh2(rebar, f09inhqcBId.MainBottomLayer2.Diameter, f09inhqcBId.TagMainBottom);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Error creating Main Bottom Bars Layer 2", ex);
		}
	}

	private void LTEinTrjpfp(Solid solid_0)
	{
		if (!f09inhqcBId.IsMainBottomExtraEnabled)
		{
			return;
		}
		try
		{
			EnMVteRcMyU8uLsW8kFY enMVteRcMyU8uLsW8kFY = oV9iVFXSvM0(solid_0);
			double num = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Cover, UnitTypeId.Millimeters);
			RebarBarType rebarBarType_ = RhdiVz89eQF(f09inhqcBId.MainStirrup.Diameter);
			double num2 = lofin9yqaB9(rebarBarType_);
			RebarBarType rebarBarType_2 = RhdiVz89eQF(f09inhqcBId.MainBottom.Diameter);
			double num3 = lofin9yqaB9(rebarBarType_2);
			foreach (MongBangExtraRebar mainBottomExtra in f09inhqcBId.MainBottomExtraList)
			{
				if (!mainBottomExtra.IsValid)
				{
					continue;
				}
				RebarBarType rebarBarType = RhdiVz89eQF(mainBottomExtra.Diameter);
				if (rebarBarType == null)
				{
					continue;
				}
				double num4 = lofin9yqaB9(rebarBarType);
				int num5 = -1;
				Match match = Regex.Match(mainBottomExtra.LocationName ?? "", "\\d+");
				if (match.Success)
				{
					num5 = int.Parse(match.Value) - 1;
				}
				if (num5 < 0 || num5 >= f09inhqcBId.Supports.Count)
				{
					continue;
				}
				MongBangSupport support = f09inhqcBId.Supports[num5];
				double num6 = num3;
				double z = enMVteRcMyU8uLsW8kFY.ZBottom + num + num2 + num3 + num6 + num4 / 2.0 - enMVteRcMyU8uLsW8kFY.Center.Z;
				double num7 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.BeamWidth, UnitTypeId.Millimeters);
				double num8 = jhXinwjvZ3V.LookupParameter("Bd_RongDam")?.AsDouble() ?? 0.0;
				if (!(num8 <= 0.001))
				{
					num7 = num8;
				}
				if (!(num7 > 0.001))
				{
					num7 = enMVteRcMyU8uLsW8kFY.BeamMaxY - enMVteRcMyU8uLsW8kFY.BeamMinY;
				}
				double num9 = (enMVteRcMyU8uLsW8kFY.BeamMinY + enMVteRcMyU8uLsW8kFY.BeamMaxY) / 2.0;
				double num10 = num7 - 2.0 * num - 2.0 * num2 - num4;
				if (!(num10 > 0.0))
				{
					num10 = 0.01;
				}
				double y = num9 - num10 / 2.0;
				MongBangStirrupSpan jcORT0gENA6 = f09inhqcBId.Spans.FirstOrDefault((MongBangStirrupSpan s) => Math.Abs(s.EndStation - support.Station) < 1.0);
				MongBangStirrupSpan mtZRT2uQQ6j = f09inhqcBId.Spans.FirstOrDefault((MongBangStirrupSpan s) => Math.Abs(s.StartStation - support.Station) < 1.0);
				double num11 = 0.0;
				double num12 = 0.0;
				double num13 = ((f09inhqcBId.BottomZoneRatio <= 0.0) ? 4.0 : f09inhqcBId.BottomZoneRatio);
				double num14 = ((support.Width <= 0.0) ? 300.0 : support.Width);
				if (!(f09inhqcBId.RoundingStepMM <= 0.0))
				{
					_ = f09inhqcBId.RoundingStepMM;
				}
				if (jcORT0gENA6 == null)
				{
					num11 = mainBottomExtra.LeftOffset.GetValueOrDefault();
				}
				else
				{
					double num15 = f09inhqcBId.Supports.FirstOrDefault((MongBangSupport s) => Math.Abs(s.Station - jcORT0gENA6.StartStation) < 1.0)?.Width ?? 300.0;
					double num16 = jcORT0gENA6.Length - num14 / 2.0 - num15 / 2.0;
					double num17 = num16 - 100.0;
					if (num17 < 0.0)
					{
						num17 = num16;
					}
					double num18 = oJPiVt4td0B(num17 / num13);
					if (!(2.0 * num18 < num17))
					{
						num18 = num17 / 3.0;
					}
					num11 = mainBottomExtra.LeftOffset ?? (num18 + 50.0);
				}
				if (mtZRT2uQQ6j != null)
				{
					double num19 = f09inhqcBId.Supports.FirstOrDefault((MongBangSupport s) => Math.Abs(s.Station - mtZRT2uQQ6j.EndStation) < 1.0)?.Width ?? 300.0;
					double num20 = mtZRT2uQQ6j.Length - num14 / 2.0 - num19 / 2.0;
					double num21 = num20 - 100.0;
					if (!(num21 >= 0.0))
					{
						num21 = num20;
					}
					double num22 = oJPiVt4td0B(num21 / num13);
					if (!(2.0 * num22 < num21))
					{
						num22 = num21 / 3.0;
					}
					num12 = mainBottomExtra.RightOffset ?? (num22 + 50.0);
				}
				else
				{
					num12 = mainBottomExtra.RightOffset.GetValueOrDefault();
				}
				double num23 = (0.0 - enMVteRcMyU8uLsW8kFY.Length) / 2.0 + UnitUtils.ConvertToInternalUnits(support.Station, UnitTypeId.Millimeters);
				double num24 = UnitUtils.ConvertToInternalUnits(num11 + num14 / 2.0, UnitTypeId.Millimeters);
				double num25 = UnitUtils.ConvertToInternalUnits(num12 + num14 / 2.0, UnitTypeId.Millimeters);
				double num26 = num23 - num24;
				double num27 = num23 + num25;
				double num28 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.ExtraBottomOffsetMM, UnitTypeId.Millimeters);
				double num29 = (0.0 - enMVteRcMyU8uLsW8kFY.ClipLength) / 2.0 + num + num28;
				double num30 = enMVteRcMyU8uLsW8kFY.ClipLength / 2.0 - num - num28;
				bool flag = false;
				bool flag2 = false;
				if (!(num26 > num29 + 0.001))
				{
					num26 = num29;
					flag = true;
				}
				if (!(num27 < num30 - 0.001))
				{
					num27 = num30;
					flag2 = true;
				}
				XYZ xyz_ = new XYZ(num26, y, z);
				XYZ xyz_2 = new XYZ(num27, y, z);
				XYZ xYZ = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_);
				XYZ xYZ2 = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_2);
				List<Curve> list = new List<Curve>();
				double num31 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.AnchorageBottomLength, UnitTypeId.Millimeters);
				if (num31 <= 0.001 || !(flag | flag2))
				{
					list.Add(Line.CreateBound(xYZ, xYZ2));
				}
				else
				{
					XYZ endpoint = xYZ + XYZ.BasisZ * num31;
					XYZ endpoint2 = xYZ2 + XYZ.BasisZ * num31;
					if (flag)
					{
						list.Add(Line.CreateBound(endpoint, xYZ));
					}
					list.Add(Line.CreateBound(xYZ, xYZ2));
					if (flag2)
					{
						list.Add(Line.CreateBound(xYZ2, endpoint2));
					}
				}
				XYZ basisY = enMVteRcMyU8uLsW8kFY.ToGlobal.BasisY;
				if (list.Count > 0)
				{
					Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.Standard, rebarBarType, null, null, jhXinwjvZ3V, basisY, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					int num32 = mainBottomExtra.Quantity;
					if (num32 < 1)
					{
						num32 = 2;
					}
					rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num32, num10, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					x0qinPpAbh2(rebar, mainBottomExtra.Diameter, f09inhqcBId.TagMainBottomExtra);
					LogHelper.Log($"Created Bottom Extra Support {num5 + 1}: {mainBottomExtra.Diameter} x {num32}");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Error extra bottom", ex);
		}
	}

	private void CreateSideBars(Solid solid)
	{
		if (!f09inhqcBId.HasSideConstruction || !f09inhqcBId.SideBar.IsEnabled)
		{
			return;
		}
		EnMVteRcMyU8uLsW8kFY enMVteRcMyU8uLsW8kFY = oV9iVFXSvM0(solid);
		double num = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Cover, UnitTypeId.Millimeters);
		RebarBarType rebarBarType_ = RhdiVz89eQF(f09inhqcBId.MainStirrup.Diameter);
		double num2 = lofin9yqaB9(rebarBarType_);
		RebarBarType rebarBarType_2 = RhdiVz89eQF(f09inhqcBId.MainTop.Diameter);
		double num3 = lofin9yqaB9(rebarBarType_2);
		RebarBarType rebarBarType_3 = RhdiVz89eQF(f09inhqcBId.MainBottom.Diameter);
		double num4 = lofin9yqaB9(rebarBarType_3);
		RebarBarType rebarBarType = RhdiVz89eQF(f09inhqcBId.SideBar.Diameter);
		if (rebarBarType == null)
		{
			return;
		}
		double num5 = lofin9yqaB9(rebarBarType);
		double num6 = (jhXinwjvZ3V.LookupParameter("H1")?.AsDouble() ?? 0.0) + (jhXinwjvZ3V.LookupParameter("H2")?.AsDouble() ?? 0.0) + (jhXinwjvZ3V.LookupParameter("H3")?.AsDouble() ?? 0.0);
		double num7 = enMVteRcMyU8uLsW8kFY.ZBottom + num;
		double num8 = ((!(num6 <= 0.001)) ? (enMVteRcMyU8uLsW8kFY.ZBottom + num6 - num) : (enMVteRcMyU8uLsW8kFY.ZTop - num)) - num2 / 2.0 - num3 / 2.0;
		double num9 = num7 + num2 / 2.0 + num4 / 2.0;
		double num10 = num8 - num9;
		if (!(num10 > 0.0))
		{
			return;
		}
		int quantity = f09inhqcBId.SideBar.Quantity;
		if (quantity <= 0)
		{
			return;
		}
		double num11 = num10 / ((double)quantity + 1.0);
		double num12 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.BeamWidth, UnitTypeId.Millimeters);
		double num13 = jhXinwjvZ3V.LookupParameter("Bd_RongDam")?.AsDouble() ?? 0.0;
		if (!(num13 <= 0.001))
		{
			num12 = num13;
		}
		if (!(num12 > 0.001))
		{
			num12 = enMVteRcMyU8uLsW8kFY.BeamMaxY - enMVteRcMyU8uLsW8kFY.BeamMinY;
		}
		double num14 = (num12 - 2.0 * num) / 2.0 - num2 - num5 / 2.0;
		double num15 = (enMVteRcMyU8uLsW8kFY.BeamMinY + enMVteRcMyU8uLsW8kFY.BeamMaxY) / 2.0;
		double num16 = enMVteRcMyU8uLsW8kFY.BeamMaxX - enMVteRcMyU8uLsW8kFY.BeamMinX;
		double val = enMVteRcMyU8uLsW8kFY.ClipLength - 2.0 * num;
		double num17 = Math.Min(num16 - 2.0 * num, val);
		double x = (enMVteRcMyU8uLsW8kFY.BeamMinX + enMVteRcMyU8uLsW8kFY.BeamMaxX) / 2.0;
		double num18 = 2.0 * num14;
		for (int i = 0; i < quantity; i++)
		{
			double num19 = num9 + num11 * (double)(i + 1);
			double z = num19 - enMVteRcMyU8uLsW8kFY.Center.Z;
			XYZ xYZ = new XYZ(x, num15 - num14, z);
			XYZ xyz_ = xYZ - XYZ.BasisX * (num17 / 2.0);
			XYZ xyz_2 = xYZ + XYZ.BasisX * (num17 / 2.0);
			XYZ endpoint = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_);
			XYZ endpoint2 = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_2);
			List<Curve> curves = new List<Curve> { Line.CreateBound(endpoint, endpoint2) };
			try
			{
				XYZ basisY = enMVteRcMyU8uLsW8kFY.ToGlobal.BasisY;
				Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.Standard, rebarBarType, null, null, jhXinwjvZ3V, basisY, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(2, num18, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					x0qinPpAbh2(rebar, f09inhqcBId.SideBar.Diameter, f09inhqcBId.TagSideBar);
					LogHelper.Log($"Created SideBar Layer{i + 1}: Z={num19:F4}, YSpan={num18:F4}, FixedNum=2");
				}
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1($"Error SideBar Layer{i + 1}", ex);
			}
		}
	}

	private void KFDin3O1A4k(Solid solid_0)
	{
		int quantity = f09inhqcBId.SideBar.Quantity;
		if (quantity <= 0)
		{
			return;
		}
		EnMVteRcMyU8uLsW8kFY enMVteRcMyU8uLsW8kFY = oV9iVFXSvM0(solid_0);
		double num = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Cover, UnitTypeId.Millimeters);
		double num2 = lofin9yqaB9(RhdiVz89eQF(f09inhqcBId.MainStirrup.Diameter));
		double num3 = lofin9yqaB9(RhdiVz89eQF(f09inhqcBId.MainTop.Diameter));
		double num4 = lofin9yqaB9(RhdiVz89eQF(f09inhqcBId.MainBottom.Diameter));
		double num5 = lofin9yqaB9(RhdiVz89eQF(f09inhqcBId.SideBar.Diameter));
		RebarBarType rebarBarType = RhdiVz89eQF(f09inhqcBId.SideTie.Diameter);
		if (rebarBarType == null)
		{
			return;
		}
		RebarHookType rebarHookType = vlfineTpooG(f09inhqcBId.SideTieHook, RebarStyle.Standard);
		if (rebarHookType == null)
		{
			LogHelper.Log("Hook not found for SideTie: " + f09inhqcBId.SideTieHook);
		}
		else
		{
			LogHelper.Log("Found Hook for SideTie: " + rebarHookType.Name);
		}
		double num6 = (jhXinwjvZ3V.LookupParameter("H1")?.AsDouble() ?? 0.0) + (jhXinwjvZ3V.LookupParameter("H2")?.AsDouble() ?? 0.0) + (jhXinwjvZ3V.LookupParameter("H3")?.AsDouble() ?? 0.0);
		double num7 = enMVteRcMyU8uLsW8kFY.ZBottom + num;
		double num8 = ((num6 <= 0.001) ? (enMVteRcMyU8uLsW8kFY.ZTop - num) : (enMVteRcMyU8uLsW8kFY.ZBottom + num6 - num)) - num2 / 2.0 - num3 / 2.0;
		double num9 = num7 + num2 / 2.0 + num4 / 2.0;
		double num10 = num8 - num9;
		if (num10 <= 0.0)
		{
			return;
		}
		double num11 = num10 / ((double)quantity + 1.0);
		double num12 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.BeamWidth, UnitTypeId.Millimeters);
		double num13 = jhXinwjvZ3V.LookupParameter("Bd_RongDam")?.AsDouble() ?? 0.0;
		if (!(num13 <= 0.001))
		{
			num12 = num13;
		}
		if (!(num12 > 0.001))
		{
			num12 = enMVteRcMyU8uLsW8kFY.BeamMaxY - enMVteRcMyU8uLsW8kFY.BeamMinY;
		}
		double num14 = (num12 - 2.0 * num) / 2.0;
		double num15 = (enMVteRcMyU8uLsW8kFY.BeamMinY + enMVteRcMyU8uLsW8kFY.BeamMaxY) / 2.0;
		_ = enMVteRcMyU8uLsW8kFY.BeamMaxX;
		_ = enMVteRcMyU8uLsW8kFY.BeamMinX;
		double num16 = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
		double val = (0.0 - enMVteRcMyU8uLsW8kFY.ClipLength) / 2.0 + num;
		double val2 = enMVteRcMyU8uLsW8kFY.ClipLength / 2.0 - num;
		double num17 = Math.Max(enMVteRcMyU8uLsW8kFY.BeamMinX + num16, val);
		double num18 = Math.Min(enMVteRcMyU8uLsW8kFY.BeamMaxX - num16, val2) - num17;
		if (num18 <= 0.0)
		{
			return;
		}
		double spacing = UnitUtils.ConvertToInternalUnits(f09inhqcBId.SideTie.Spacing, UnitTypeId.Millimeters);
		for (int i = 1; i <= quantity; i++)
		{
			double z = num9 + (double)i * num11 - num5 - enMVteRcMyU8uLsW8kFY.Center.Z;
			XYZ xyz_ = new XYZ(num17, num15 - num14, z);
			XYZ xyz_2 = new XYZ(num17, num15 + num14, z);
			XYZ endpoint = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_);
			XYZ endpoint2 = enMVteRcMyU8uLsW8kFY.nMbRc9pu0tb(xyz_2);
			List<Curve> curves = new List<Curve> { Line.CreateBound(endpoint, endpoint2) };
			try
			{
				XYZ basisX = enMVteRcMyU8uLsW8kFY.ToGlobal.BasisX;
				Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.Standard, rebarBarType, rebarHookType, rebarHookType, jhXinwjvZ3V, basisX, curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num18, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					x0qinPpAbh2(rebar, f09inhqcBId.SideTie.Diameter, f09inhqcBId.TagSideTie);
					LogHelper.Log($"Created SideTie Layer {i}");
				}
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Error SideTie", ex);
			}
		}
	}

	private void CNWinZfWXut(Solid solid_0)
	{
		bool flag = f09inhqcBId.MainTopLayer2.IsEnabled && f09inhqcBId.MainTopLayer2.Quantity > 0;
		bool flag2 = f09inhqcBId.MainBottomLayer2.IsEnabled && f09inhqcBId.MainBottomLayer2.Quantity > 0;
		bool flag3 = f09inhqcBId.IsMainTopExtraEnabled && f09inhqcBId.MainTopExtraList.Any((MongBangExtraRebar x) => x.IsValid && x.Quantity > 2);
		bool flag4 = f09inhqcBId.IsMainBottomExtraEnabled && f09inhqcBId.MainBottomExtraList.Any((MongBangExtraRebar x) => x.IsValid && x.Quantity > 2);
		if (!flag && !flag2 && !flag3 && !flag4)
		{
			return;
		}
		EnMVteRcMyU8uLsW8kFY KHXRTyKJ78N = oV9iVFXSvM0(solid_0);
		double num = UnitUtils.ConvertToInternalUnits(f09inhqcBId.Cover, UnitTypeId.Millimeters);
		RebarBarType rebarBarType = RhdiVz89eQF(f09inhqcBId.MainStirrup.Diameter);
		double num2 = lofin9yqaB9(rebarBarType);
		RebarBarType rebarBarType_ = RhdiVz89eQF(f09inhqcBId.MainTop.Diameter);
		double num3 = lofin9yqaB9(rebarBarType_);
		RebarBarType rebarBarType_2 = RhdiVz89eQF(f09inhqcBId.MainBottom.Diameter);
		double num4 = lofin9yqaB9(rebarBarType_2);
		string eAORTuvSu6N = ((!string.IsNullOrEmpty(f09inhqcBId.SideTie.Diameter)) ? f09inhqcBId.SideTie.Diameter : "D8");
		RebarBarType DuFRTW5t3kq = RhdiVz89eQF(eAORTuvSu6N);
		if (DuFRTW5t3kq == null)
		{
			DuFRTW5t3kq = rebarBarType;
		}
		if (DuFRTW5t3kq == null)
		{
			return;
		}
		RebarHookType NnuRT8cudAd = vlfineTpooG(f09inhqcBId.SideTieHook, RebarStyle.Standard);
		double value = ((f09inhqcBId.SideTie.Spacing <= 0.0) ? 500.0 : f09inhqcBId.SideTie.Spacing);
		double sABRT5uYXxP = UnitUtils.ConvertToInternalUnits(value, UnitTypeId.Millimeters);
		double num5 = UnitUtils.ConvertToInternalUnits(f09inhqcBId.BeamWidth, UnitTypeId.Millimeters);
		double num6 = jhXinwjvZ3V.LookupParameter("Bd_RongDam")?.AsDouble() ?? 0.0;
		if (!(num6 <= 0.001))
		{
			num5 = num6;
		}
		if (!(num5 > 0.001))
		{
			num5 = KHXRTyKJ78N.BeamMaxY - KHXRTyKJ78N.BeamMinY;
		}
		double eihRTIi0Lcb = (num5 - 2.0 * num) / 2.0;
		double paNRTfpbr9M = (KHXRTyKJ78N.BeamMinY + KHXRTyKJ78N.BeamMaxY) / 2.0;
		double num7 = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
		double val = (0.0 - KHXRTyKJ78N.ClipLength) / 2.0 + num;
		double val2 = KHXRTyKJ78N.ClipLength / 2.0 - num;
		double num8 = lofin9yqaB9(DuFRTW5t3kq);
		if (flag)
		{
			double num9 = lofin9yqaB9(RhdiVz89eQF(f09inhqcBId.MainTopLayer2.Diameter));
			double num10 = Math.Max(UnitUtils.ConvertToInternalUnits(30.0, UnitTypeId.Millimeters), num3);
			double double_ = KHXRTyKJ78N.ZTop - num - num2 - num3 / 2.0 - num3 / 2.0 - num10 - num9 / 2.0 - num9 / 2.0 - num8 / 2.0 - KHXRTyKJ78N.Center.Z;
			double num11 = Math.Max(KHXRTyKJ78N.BeamMinX + num7, val);
			double double_2 = Math.Min(KHXRTyKJ78N.BeamMaxX - num7, val2) - num11;
			k7HinBAok2x("Top Layer 2 Ties", num11, double_2, double_);
		}
		if (flag2)
		{
			double num12 = lofin9yqaB9(RhdiVz89eQF(f09inhqcBId.MainBottomLayer2.Diameter));
			double num13 = Math.Max(UnitUtils.ConvertToInternalUnits(30.0, UnitTypeId.Millimeters), num4);
			double double_3 = KHXRTyKJ78N.ZBottom + num + num2 + num4 / 2.0 + num4 / 2.0 + num13 + num12 / 2.0 + num12 / 2.0 + num8 / 2.0 - KHXRTyKJ78N.Center.Z;
			double num14 = Math.Max(KHXRTyKJ78N.BeamMinX + num7, val);
			double double_4 = Math.Min(KHXRTyKJ78N.BeamMaxX - num7, val2) - num14;
			k7HinBAok2x("Bottom Layer 2 Ties", num14, double_4, double_3, HTRebarHookOrientation.Left);
		}
		if (f09inhqcBId.IsMainTopExtraEnabled)
		{
			foreach (MongBangExtraRebar mainTopExtra in f09inhqcBId.MainTopExtraList)
			{
				if (!mainTopExtra.IsValid || mainTopExtra.Quantity <= 2)
				{
					continue;
				}
				int num15 = -1;
				Match match = Regex.Match(mainTopExtra.LocationName ?? "", "\\d+");
				if (match.Success)
				{
					num15 = int.Parse(match.Value) - 1;
				}
				if (num15 < 0 || num15 >= f09inhqcBId.Spans.Count)
				{
					continue;
				}
				MongBangStirrupSpan ncTRTOYbMUE = f09inhqcBId.Spans[num15];
				if (!(ncTRTOYbMUE.Length < 500.0))
				{
					double num16 = f09inhqcBId.Supports.FirstOrDefault((MongBangSupport s) => Math.Abs(s.Station - ncTRTOYbMUE.StartStation) < 1.0)?.Width ?? 300.0;
					double num17 = f09inhqcBId.Supports.FirstOrDefault((MongBangSupport s) => Math.Abs(s.Station - ncTRTOYbMUE.EndStation) < 1.0)?.Width ?? 300.0;
					double num18 = ncTRTOYbMUE.Length - num16 / 2.0 - num17 / 2.0;
					double num19 = num18 - 100.0;
					if (!(num19 >= 0.0))
					{
						num19 = num18;
					}
					double num20 = ((f09inhqcBId.TopZoneRatio <= 0.0) ? 4.0 : f09inhqcBId.TopZoneRatio);
					double num21 = oJPiVt4td0B(num19 / num20);
					if (!(2.0 * num21 < num19))
					{
						num21 = num19 / 3.0;
					}
					double num22 = mainTopExtra.LeftOffset ?? (num21 + 50.0);
					double num23 = mainTopExtra.RightOffset ?? (num21 + 50.0);
					double num24 = num16 / 2.0 + num22;
					double num25 = num17 / 2.0 + num23;
					double num26 = ncTRTOYbMUE.Length - num24 - num25;
					if (!(num26 >= 50.0))
					{
						num26 = 50.0;
					}
					double num27 = UnitUtils.ConvertToInternalUnits(oJPiVt4td0B(num26), UnitTypeId.Millimeters);
					double value2 = ncTRTOYbMUE.StartStation + num24 + num26 / 2.0;
					double num28 = (0.0 - KHXRTyKJ78N.Length) / 2.0 + UnitUtils.ConvertToInternalUnits(value2, UnitTypeId.Millimeters);
					double num29 = lofin9yqaB9(RhdiVz89eQF(mainTopExtra.Diameter));
					double num30 = num3;
					double double_5 = KHXRTyKJ78N.ZTop - num - num2 - num3 - num30 - num29 / 2.0 - num29 / 2.0 - num8 / 2.0 - KHXRTyKJ78N.Center.Z;
					double double_6 = num28 - num27 / 2.0;
					k7HinBAok2x("Top Extra Ties (" + mainTopExtra.LocationName + ")", double_6, num27, double_5);
				}
			}
		}
		if (!f09inhqcBId.IsMainBottomExtraEnabled)
		{
			return;
		}
		foreach (MongBangExtraRebar AjTRTgL35ow in f09inhqcBId.MainBottomExtraList)
		{
			if (!AjTRTgL35ow.IsValid || AjTRTgL35ow.Quantity <= 2)
			{
				continue;
			}
			MongBangSupport hNYRTEBdei3 = null;
			Match match2 = Regex.Match(AjTRTgL35ow.LocationName ?? "", "\\d+");
			if (match2.Success)
			{
				int num31 = int.Parse(match2.Value) - 1;
				if (num31 >= 0 && num31 < f09inhqcBId.Supports.Count)
				{
					hNYRTEBdei3 = f09inhqcBId.Supports[num31];
				}
			}
			if (hNYRTEBdei3 == null)
			{
				hNYRTEBdei3 = f09inhqcBId.Supports.FirstOrDefault((MongBangSupport s) => s.ElementName == AjTRTgL35ow.LocationName);
			}
			if (hNYRTEBdei3 != null)
			{
				double num32 = ((f09inhqcBId.BottomZoneRatio <= 0.0) ? 4.0 : f09inhqcBId.BottomZoneRatio);
				double val3 = 0.0;
				double val4 = 0.0;
				MongBangStirrupSpan mongBangStirrupSpan = f09inhqcBId.Spans.FirstOrDefault((MongBangStirrupSpan sp) => Math.Abs(sp.EndStation - hNYRTEBdei3.Station) <= hNYRTEBdei3.Width / 2.0 + 10.0);
				if (mongBangStirrupSpan != null)
				{
					val3 = mongBangStirrupSpan.Length;
				}
				MongBangStirrupSpan mongBangStirrupSpan2 = f09inhqcBId.Spans.FirstOrDefault((MongBangStirrupSpan sp) => Math.Abs(sp.StartStation - hNYRTEBdei3.Station) <= hNYRTEBdei3.Width / 2.0 + 10.0);
				if (mongBangStirrupSpan2 != null)
				{
					val4 = mongBangStirrupSpan2.Length;
				}
				double num33 = Math.Max(val3, val4);
				if (!(num33 > 0.0))
				{
					num33 = 3000.0;
				}
				double num34 = oJPiVt4td0B(num33 / num32);
				double num35 = AjTRTgL35ow.LeftOffset ?? num34;
				double num36 = AjTRTgL35ow.RightOffset ?? num34;
				double num37 = hNYRTEBdei3.Width + num35 + num36;
				double num38 = UnitUtils.ConvertToInternalUnits(oJPiVt4td0B(num37), UnitTypeId.Millimeters);
				double value3 = hNYRTEBdei3.Station - hNYRTEBdei3.Width / 2.0 - num35 + num37 / 2.0;
				double num39 = (0.0 - KHXRTyKJ78N.Length) / 2.0 + UnitUtils.ConvertToInternalUnits(value3, UnitTypeId.Millimeters);
				double num40 = lofin9yqaB9(RhdiVz89eQF(AjTRTgL35ow.Diameter));
				double num41 = num4;
				double double_7 = KHXRTyKJ78N.ZBottom + num + num2 + num4 + num41 + num40 / 2.0 + num40 / 2.0 + num8 / 2.0 - KHXRTyKJ78N.Center.Z;
				double double_8 = num39 - num38 / 2.0;
				k7HinBAok2x("Bottom Extra Ties (" + AjTRTgL35ow.LocationName + ")", double_8, num38, double_7, HTRebarHookOrientation.Left);
			}
		}
		void k7HinBAok2x(string string_0, double num43, double num42, double num44, HTRebarHookOrientation htrebarHookOrientation_0 = HTRebarHookOrientation.Right)
		{
			if (num42 > 0.0)
			{
				XYZ xyz_ = new XYZ(num43, paNRTfpbr9M - eihRTIi0Lcb, num44);
				XYZ xyz_2 = new XYZ(num43, paNRTfpbr9M + eihRTIi0Lcb, num44);
				XYZ endpoint = KHXRTyKJ78N.nMbRc9pu0tb(xyz_);
				XYZ endpoint2 = KHXRTyKJ78N.nMbRc9pu0tb(xyz_2);
				List<Curve> curves = new List<Curve> { Line.CreateBound(endpoint, endpoint2) };
				try
				{
					XYZ basisX = KHXRTyKJ78N.ToGlobal.BasisX;
					Rebar rebar = RebarApiCompat.CreateFromCurves(pSoinGvVe1d, RebarStyle.Standard, DuFRTW5t3kq, NnuRT8cudAd, NnuRT8cudAd, jhXinwjvZ3V, basisX, curves, htrebarHookOrientation_0, htrebarHookOrientation_0, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar != null)
					{
						rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(sABRT5uYXxP, num42, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						string string_1 = ((!string.IsNullOrEmpty(f09inhqcBId.TagSideTie)) ? f09inhqcBId.TagSideTie : "Dai C thep lop 2");
						x0qinPpAbh2(rebar, eAORTuvSu6N, string_1);
						LogHelper.Log($"Created {string_0}: startX={num43}, len={num42}, Z={num44}");
					}
				}
				catch (Exception ex)
				{
					LogHelper.dJPnYzDI6v1("Error in " + string_0, ex);
				}
			}
		}
	}

	private void x0qinPpAbh2(Rebar rebar_0, string string_0 = "", string string_1 = "")
	{
		if (rebar_0 == null)
		{
			return;
		}
		try
		{
			Parameter parameter = jhXinwjvZ3V.LookupParameter("Mark");
			Parameter parameter2 = rebar_0.LookupParameter("Partition");
			if (parameter != null && parameter.HasValue && parameter2 != null && !parameter2.IsReadOnly)
			{
				string value = parameter.AsString();
				if (!string.IsNullOrEmpty(value))
				{
					parameter2.Set(value);
				}
			}
			if (!string.IsNullOrEmpty(f09inhqcBId.TagParamName) && !string.IsNullOrEmpty(string_1))
			{
				Parameter parameter3 = rebar_0.LookupParameter(f09inhqcBId.TagParamName);
				if (parameter3 != null && !parameter3.IsReadOnly)
				{
					parameter3.Set(string_1);
				}
			}
			YbVinJDqM9h(rebar_0);
			View activeView = pSoinGvVe1d.ActiveView;
			if (activeView == null)
			{
				return;
			}
			if (!rebar_0.IsUnobscuredInView(activeView))
			{
				rebar_0.SetUnobscuredInView(activeView, unobscured: true);
			}
			if (!(activeView is View3D view3D))
			{
				return;
			}
			try
			{
				MethodInfo method = rebar_0.GetType().GetMethod("SetSolidInView", new Type[2]
				{
					typeof(View3D),
					typeof(bool)
				});
				if (method != null)
				{
					method.Invoke(rebar_0, new object[2] { view3D, true });
				}
			}
			catch
			{
			}
			Lc6inDaGX0Z(rebar_0, activeView, string_0);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1($"Error in PostProcessRebar for {rebar_0.Id}", ex);
		}
	}

	private string N22inRLEKYA(XYZ xyz_0)
	{
		string result = (string.IsNullOrEmpty(f09inhqcBId.DirectionOtherText) ? "Other" : f09inhqcBId.DirectionOtherText);
		if (xyz_0 != null && !xyz_0.IsZeroLength())
		{
			XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
			if (!xYZ.IsZeroLength())
			{
				xYZ = xYZ.Normalize();
				if (Math.Abs(xYZ.DotProduct(XYZ.BasisX)) <= 0.9)
				{
					if (Math.Abs(xYZ.DotProduct(XYZ.BasisY)) <= 0.9)
					{
						return result;
					}
					if (string.IsNullOrEmpty(f09inhqcBId.DirectionYText))
					{
						return "Y";
					}
					return f09inhqcBId.DirectionYText;
				}
				if (string.IsNullOrEmpty(f09inhqcBId.DirectionXText))
				{
					return "X";
				}
				return f09inhqcBId.DirectionXText;
			}
			return result;
		}
		return result;
	}

	private void YbVinJDqM9h(Rebar rebar_0)
	{
		if (rebar_0 == null)
		{
			return;
		}
		string dylinrglFu = DylinrglFu0;
		if (string.IsNullOrEmpty(dylinrglFu))
		{
			return;
		}
		try
		{
			bool flag = false;
			Parameter parameter = rebar_0.LookupParameter("HT_REBAR_DIRECTION");
			if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.String)
			{
				parameter.Set(dylinrglFu);
				flag = true;
			}
			string selectedDirectionParameter = f09inhqcBId.SelectedDirectionParameter;
			if (string.IsNullOrEmpty(selectedDirectionParameter) || !(selectedDirectionParameter != "HT_REBAR_DIRECTION"))
			{
				if (flag || !(selectedDirectionParameter == "HT_REBAR_DIRECTION"))
				{
					return;
				}
				Parameter parameter2 = ((Element)rebar_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					string text = parameter2.AsString();
					if (string.IsNullOrEmpty(text))
					{
						parameter2.Set(dylinrglFu);
					}
					else if (!text.Contains(dylinrglFu))
					{
						parameter2.Set(text + " - " + dylinrglFu);
					}
				}
				return;
			}
			Parameter parameter3 = null;
			parameter3 = selectedDirectionParameter switch
			{
				"Partition" => ((Element)rebar_0).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM), 
				"Comments" => ((Element)rebar_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS), 
				"Mark" => ((Element)rebar_0).get_Parameter(BuiltInParameter.DOOR_NUMBER), 
				_ => rebar_0.LookupParameter(selectedDirectionParameter), 
			};
			if (parameter3 != null && !parameter3.IsReadOnly && parameter3.StorageType == StorageType.String)
			{
				string text2 = parameter3.AsString();
				if (!(selectedDirectionParameter == "Comments") || string.IsNullOrEmpty(text2))
				{
					parameter3.Set(dylinrglFu);
				}
				else if (!text2.Contains(dylinrglFu))
				{
					parameter3.Set(text2 + " - " + dylinrglFu);
				}
			}
		}
		catch
		{
		}
	}

	private void Lc6inDaGX0Z(Rebar rebar_0, View view_0, string string_0)
	{
		if (string.IsNullOrEmpty(string_0) && pSoinGvVe1d.GetElement(rebar_0.GetTypeId()) is RebarBarType rebarBarType)
		{
			string_0 = rebarBarType.Name;
		}
		if (!string.IsNullOrEmpty(string_0))
		{
			Random random = new Random(string_0.GetHashCode());
			byte red = (byte)random.Next(50, 200);
			byte green = (byte)random.Next(50, 200);
			byte blue = (byte)random.Next(50, 200);
			Color color = new Color(red, green, blue);
			OverrideGraphicSettings elementOverrides = view_0.GetElementOverrides(rebar_0.Id);
			elementOverrides.SetProjectionLineColor(color);
			LinePatternElement linePatternElement = new FilteredElementCollector(pSoinGvVe1d).OfClass(typeof(LinePatternElement)).Cast<LinePatternElement>().FirstOrDefault((LinePatternElement x) => x.Name == "Solid");
			if (linePatternElement != null)
			{
				elementOverrides.SetProjectionLinePatternId(linePatternElement.Id);
			}
			elementOverrides.SetSurfaceForegroundPatternColor(color);
			FillPatternElement fillPatternElement = new FilteredElementCollector(pSoinGvVe1d).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement x) => x.GetFillPattern().IsSolidFill);
			if (fillPatternElement != null)
			{
				elementOverrides.SetSurfaceForegroundPatternId(fillPatternElement.Id);
			}
			view_0.SetElementOverrides(rebar_0.Id, elementOverrides);
		}
	}

	internal static bool fsc0JjwtiGtTEBUExdJH()
	{
		return qLRn0jwtCSQqfHC3E9OO == null;
	}
}
