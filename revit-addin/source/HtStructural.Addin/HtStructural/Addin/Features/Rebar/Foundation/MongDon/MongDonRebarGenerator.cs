using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongDon;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class MongDonRebarGenerator
{
	private class GdOsxcRjrTbcy6qs0xb8
	{
		[CompilerGenerated]
		private Transform ztDRj2YfIbe;

		[CompilerGenerated]
		private Transform PVpRjfmG7gK;

		[CompilerGenerated]
		private XYZ lXsRjI0iaqC;

		[CompilerGenerated]
		private double wXHRjyjBm9i;

		[CompilerGenerated]
		private double aNBRjSOkMTk;

		[CompilerGenerated]
		private double CyMRjWE2B1I;

		[CompilerGenerated]
		private double TQURj8YieCD;

		internal static object U4wfmr2nzCZB9O9lk72I;

		public Transform ToGlobal
		{
			[CompilerGenerated]
			get
			{
				return ztDRj2YfIbe;
			}
			[CompilerGenerated]
			set
			{
				ztDRj2YfIbe = value;
			}
		}

		public Transform ToLocal
		{
			[CompilerGenerated]
			get
			{
				return PVpRjfmG7gK;
			}
			[CompilerGenerated]
			set
			{
				PVpRjfmG7gK = value;
			}
		}

		public XYZ Center
		{
			[CompilerGenerated]
			get
			{
				return lXsRjI0iaqC;
			}
			[CompilerGenerated]
			set
			{
				lXsRjI0iaqC = value;
			}
		}

		public double Length
		{
			[CompilerGenerated]
			get
			{
				return wXHRjyjBm9i;
			}
			[CompilerGenerated]
			set
			{
				wXHRjyjBm9i = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return aNBRjSOkMTk;
			}
			[CompilerGenerated]
			set
			{
				aNBRjSOkMTk = value;
			}
		}

		public double ZBottom
		{
			[CompilerGenerated]
			get
			{
				return CyMRjWE2B1I;
			}
			[CompilerGenerated]
			set
			{
				CyMRjWE2B1I = value;
			}
		}

		public double ZTop
		{
			[CompilerGenerated]
			get
			{
				return TQURj8YieCD;
			}
			[CompilerGenerated]
			set
			{
				TQURj8YieCD = value;
			}
		}

		public XYZ VDVRjXpbOct(XYZ xyz_1)
		{
			return ToGlobal.OfPoint(xyz_1);
		}

		public XYZ BkLRj0V4ixp(XYZ xyz_1)
		{
			return ToLocal.OfPoint(xyz_1);
		}

		internal static bool gFpafZ2sVpyxKfjVvgIO()
		{
			return U4wfmr2nzCZB9O9lk72I == null;
		}
	}

	private readonly Document TCMCEiAwvmC;

	private readonly MongDonModel tPoCEeou1qe;

	private readonly MongDonFoundationItem TkECElhwOwr;

	private readonly Element c4pCEMkCpkm;

	private RebarBarType SS6CE9qWa1Z;

	private RebarBarType QmjCExjG7Cp;

	private string WLECEmLBvFI;

	private static object L4cLefwdz267xEC0xqUj;

	public MongDonRebarGenerator(Document document_1, Element element_1, MongDonModel mongDonModel_1, MongDonFoundationItem mongDonFoundationItem_1)
	{
		TCMCEiAwvmC = document_1;
		c4pCEMkCpkm = element_1;
		tPoCEeou1qe = mongDonModel_1;
		TkECElhwOwr = mongDonFoundationItem_1;
	}

	public void MJnCEndrcG5()
	{
		LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), "MongDon_Debug.log");
		LogHelper.Log("=== STARTED GenerateRebar (Mong Don) ===");
		try
		{
			SS6CE9qWa1Z = dkRCEC4ALf1(TkECElhwOwr.BottomX.Diameter);
			Solid solid;
			object obj;
			if (SS6CE9qWa1Z != null)
			{
				QmjCExjG7Cp = dkRCEC4ALf1(TkECElhwOwr.BottomY.Diameter);
				if (QmjCExjG7Cp != null)
				{
					Options options = new Options
					{
						DetailLevel = ViewDetailLevel.Fine,
						ComputeReferences = true
					};
					GeometryElement geometryElement_ = c4pCEMkCpkm.get_Geometry(options);
					solid = yD3CELHi9Tm(geometryElement_);
					if (!(solid == null))
					{
						Parameter parameter = c4pCEMkCpkm.get_Parameter(BuiltInParameter.DOOR_NUMBER);
						if (parameter != null)
						{
							obj = parameter.AsString();
							if (obj != null)
							{
								goto IL_00da;
							}
						}
						else
						{
							obj = null;
						}
						obj = "";
						goto IL_00da;
					}
					LogHelper.dJPnYzDI6v1("Could not find Solid geometry.");
					return;
				}
				string text = "Không tìm thấy loại thép: " + TkECElhwOwr.BottomY.Diameter;
				LogHelper.dJPnYzDI6v1(text);
				MessageBox.Show(text);
				return;
			}
			string text2 = "Không tìm thấy loại thép: " + TkECElhwOwr.BottomX.Diameter;
			LogHelper.dJPnYzDI6v1(text2);
			MessageBox.Show(text2);
			return;
			IL_00da:
			WLECEmLBvFI = (string)obj;
			r4ICEsmoPsQ(solid);
			mQgCEHuJDA6(solid);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Fatal Error in GenerateRebar", ex);
			MessageBox.Show("Error: " + ex.Message);
		}
		finally
		{
			LogHelper.Log("=== END GenerateRebar ===");
		}
	}

	private void r4ICEsmoPsQ(Solid solid_0)
	{
		LogHelper.Log("Creating Bottom Rebar Along Length (Geom X)...");
		GdOsxcRjrTbcy6qs0xb8 gdOsxcRjrTbcy6qs0xb = C4PCEUnM7Fv(solid_0);
		MongDonRebarSetting bottomY = TkECElhwOwr.BottomY;
		RebarBarType qmjCExjG7Cp = QmjCExjG7Cp;
		double num = UnitUtils.ConvertToInternalUnits(TkECElhwOwr.Cover, UnitTypeId.Millimeters);
		double barModelDiameter = qmjCExjG7Cp.BarModelDiameter;
		double barModelDiameter2 = SS6CE9qWa1Z.BarModelDiameter;
		double num2 = (TkECElhwOwr.IsLayerSwapped ? (num + barModelDiameter / 2.0) : (num + barModelDiameter2 + barModelDiameter / 2.0));
		double z = gdOsxcRjrTbcy6qs0xb.ZBottom + num2 - gdOsxcRjrTbcy6qs0xb.Center.Z;
		double num3 = (0.0 - gdOsxcRjrTbcy6qs0xb.Length) / 2.0 + num;
		double num4 = gdOsxcRjrTbcy6qs0xb.Length / 2.0 - num;
		if (!(num4 - num3 > 0.0))
		{
			return;
		}
		double y = (0.0 - gdOsxcRjrTbcy6qs0xb.Width) / 2.0 + num;
		XYZ xyz_ = new XYZ(num3, y, z);
		XYZ xyz_2 = new XYZ(num4, y, z);
		XYZ xYZ = gdOsxcRjrTbcy6qs0xb.VDVRjXpbOct(xyz_);
		XYZ xYZ2 = gdOsxcRjrTbcy6qs0xb.VDVRjXpbOct(xyz_2);
		List<Curve> list = new List<Curve>();
		double num5 = UnitUtils.ConvertToInternalUnits(bottomY.LeftHookLength, UnitTypeId.Millimeters);
		double num6 = UnitUtils.ConvertToInternalUnits(bottomY.RightHookLength, UnitTypeId.Millimeters);
		double num7 = num5 - 0.5 * barModelDiameter;
		if (!(num7 >= 0.0))
		{
			num7 = 0.0;
		}
		double num8 = num6 - 0.5 * barModelDiameter;
		if (!(num8 >= 0.0))
		{
			num8 = 0.0;
		}
		XYZ basisZ = XYZ.BasisZ;
		bool hasLeftHook = bottomY.HasLeftHook;
		bool hasRightHook = bottomY.HasRightHook;
		if (hasLeftHook)
		{
			XYZ endpoint = xYZ + basisZ * num7;
			list.Add(Line.CreateBound(endpoint, xYZ));
		}
		list.Add(Line.CreateBound(xYZ, xYZ2));
		if (hasRightHook)
		{
			XYZ endpoint2 = xYZ2 + basisZ * num8;
			list.Add(Line.CreateBound(xYZ2, endpoint2));
		}
		XYZ basisY = gdOsxcRjrTbcy6qs0xb.ToGlobal.BasisY;
		Rebar rebar = RebarApiCompat.CreateFromCurves(TCMCEiAwvmC, RebarStyle.Standard, qmjCExjG7Cp, null, null, c4pCEMkCpkm, basisY, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
		if (rebar == null)
		{
			return;
		}
		((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("Thép lớp dưới PX");
		double spacing = UnitUtils.ConvertToInternalUnits(bottomY.Spacing, UnitTypeId.Millimeters);
		double num9 = gdOsxcRjrTbcy6qs0xb.Width - 2.0 * num;
		if (num9 > 0.0)
		{
			rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num9, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
		}
		if (!string.IsNullOrEmpty(WLECEmLBvFI))
		{
			Parameter parameter = ((Element)rebar).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(WLECEmLBvFI);
			}
		}
	}

	private void mQgCEHuJDA6(Solid solid_0)
	{
		LogHelper.Log("Creating Bottom Rebar Along Width (Geom Y)...");
		GdOsxcRjrTbcy6qs0xb8 gdOsxcRjrTbcy6qs0xb = C4PCEUnM7Fv(solid_0);
		MongDonRebarSetting bottomX = TkECElhwOwr.BottomX;
		RebarBarType sS6CE9qWa1Z = SS6CE9qWa1Z;
		double num = UnitUtils.ConvertToInternalUnits(TkECElhwOwr.Cover, UnitTypeId.Millimeters);
		double barModelDiameter = sS6CE9qWa1Z.BarModelDiameter;
		double barModelDiameter2 = QmjCExjG7Cp.BarModelDiameter;
		double num2 = ((!TkECElhwOwr.IsLayerSwapped) ? (num + barModelDiameter / 2.0) : (num + barModelDiameter2 + barModelDiameter / 2.0));
		double z = gdOsxcRjrTbcy6qs0xb.ZBottom + num2 - gdOsxcRjrTbcy6qs0xb.Center.Z;
		double num3 = (0.0 - gdOsxcRjrTbcy6qs0xb.Width) / 2.0 + num;
		double num4 = gdOsxcRjrTbcy6qs0xb.Width / 2.0 - num;
		if (!(num4 - num3 > 0.0))
		{
			return;
		}
		double x = (0.0 - gdOsxcRjrTbcy6qs0xb.Length) / 2.0 + num;
		XYZ xyz_ = new XYZ(x, num3, z);
		XYZ xyz_2 = new XYZ(x, num4, z);
		XYZ xYZ = gdOsxcRjrTbcy6qs0xb.VDVRjXpbOct(xyz_);
		XYZ xYZ2 = gdOsxcRjrTbcy6qs0xb.VDVRjXpbOct(xyz_2);
		List<Curve> list = new List<Curve>();
		double num5 = UnitUtils.ConvertToInternalUnits(bottomX.LeftHookLength, UnitTypeId.Millimeters);
		double num6 = UnitUtils.ConvertToInternalUnits(bottomX.RightHookLength, UnitTypeId.Millimeters);
		double num7 = num5 - 0.5 * barModelDiameter;
		if (!(num7 >= 0.0))
		{
			num7 = 0.0;
		}
		double num8 = num6 - 0.5 * barModelDiameter;
		if (!(num8 >= 0.0))
		{
			num8 = 0.0;
		}
		XYZ basisZ = XYZ.BasisZ;
		bool hasLeftHook = bottomX.HasLeftHook;
		bool hasRightHook = bottomX.HasRightHook;
		if (hasLeftHook)
		{
			XYZ endpoint = xYZ + basisZ * num7;
			list.Add(Line.CreateBound(endpoint, xYZ));
		}
		list.Add(Line.CreateBound(xYZ, xYZ2));
		if (hasRightHook)
		{
			XYZ endpoint2 = xYZ2 + basisZ * num8;
			list.Add(Line.CreateBound(xYZ2, endpoint2));
		}
		XYZ basisX = gdOsxcRjrTbcy6qs0xb.ToGlobal.BasisX;
		Rebar rebar = RebarApiCompat.CreateFromCurves(TCMCEiAwvmC, RebarStyle.Standard, sS6CE9qWa1Z, null, null, c4pCEMkCpkm, basisX, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
		if (rebar == null)
		{
			return;
		}
		((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("Thép lớp dưới PY");
		double spacing = UnitUtils.ConvertToInternalUnits(bottomX.Spacing, UnitTypeId.Millimeters);
		double num9 = gdOsxcRjrTbcy6qs0xb.Length - 2.0 * num;
		if (num9 > 0.0)
		{
			rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num9, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
		}
		if (!string.IsNullOrEmpty(WLECEmLBvFI))
		{
			Parameter parameter = ((Element)rebar).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(WLECEmLBvFI);
			}
		}
	}

	private GdOsxcRjrTbcy6qs0xb8 C4PCEUnM7Fv(Solid solid_0)
	{
		PlanarFace planarFace = null;
		foreach (Face face in solid_0.Faces)
		{
			if (face is PlanarFace planarFace2 && planarFace2.FaceNormal.IsAlmostEqualTo(-XYZ.BasisZ))
			{
				planarFace = planarFace2;
				break;
			}
		}
		if (planarFace == null)
		{
			BoundingBoxXYZ boundingBox = solid_0.GetBoundingBox();
			XYZ center = (boundingBox.Min + boundingBox.Max) / 2.0;
			return new GdOsxcRjrTbcy6qs0xb8
			{
				ToGlobal = Transform.Identity,
				ToLocal = Transform.Identity,
				Center = center,
				ZBottom = boundingBox.Min.Z,
				ZTop = boundingBox.Max.Z,
				Length = boundingBox.Max.X - boundingBox.Min.X,
				Width = boundingBox.Max.Y - boundingBox.Min.Y
			};
		}
		XYZ xYZ = XYZ.BasisX;
		XYZ basisY = XYZ.BasisY;
		XYZ zero = XYZ.Zero;
		if (!(c4pCEMkCpkm is FamilyInstance familyInstance))
		{
			double num = -1.0;
			foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
			{
				foreach (Edge item in edgeLoop)
				{
					if (item.AsCurve() is Line { Direction: var direction, Length: var length } && length > num)
					{
						num = length;
						xYZ = direction.Normalize();
					}
				}
			}
			basisY = xYZ.CrossProduct(XYZ.BasisZ).Normalize();
		}
		else
		{
			xYZ = familyInstance.FacingOrientation.Normalize();
			basisY = familyInstance.HandOrientation.Normalize();
			xYZ = new XYZ(xYZ.X, xYZ.Y, 0.0).Normalize();
			basisY = new XYZ(basisY.X, basisY.Y, 0.0).Normalize();
		}
		Transform identity = Transform.Identity;
		identity.BasisX = xYZ;
		identity.BasisY = basisY;
		identity.BasisZ = XYZ.BasisZ;
		identity.Origin = zero;
		Transform inverse = identity.Inverse;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MaxValue;
		double num5 = double.MinValue;
		double num6 = double.MaxValue;
		double num7 = double.MinValue;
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
			XYZ xYZ2 = inverse.OfPoint(item3);
			if (!(xYZ2.X >= num2))
			{
				num2 = xYZ2.X;
			}
			if (!(xYZ2.X <= num3))
			{
				num3 = xYZ2.X;
			}
			if (!(xYZ2.Y >= num4))
			{
				num4 = xYZ2.Y;
			}
			if (!(xYZ2.Y <= num5))
			{
				num5 = xYZ2.Y;
			}
			if (!(xYZ2.Z >= num6))
			{
				num6 = xYZ2.Z;
			}
			if (xYZ2.Z > num7)
			{
				num7 = xYZ2.Z;
			}
		}
		XYZ point = new XYZ((num2 + num3) / 2.0, (num4 + num5) / 2.0, (num6 + num7) / 2.0);
		XYZ center2 = (identity.Origin = identity.OfPoint(point));
		inverse = identity.Inverse;
		return new GdOsxcRjrTbcy6qs0xb8
		{
			ToGlobal = identity,
			ToLocal = inverse,
			Center = center2,
			Length = num3 - num2,
			Width = num5 - num4,
			ZBottom = num6,
			ZTop = num7
		};
	}

	private Solid yD3CELHi9Tm(GeometryElement geometryElement_0)
	{
		if (geometryElement_0 == null)
		{
			return null;
		}
		Solid result = null;
		double num = -1.0;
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
					if (item2 is Solid { Volume: >0.0 } solid2 && solid2.Volume > num)
					{
						num = solid2.Volume;
						result = solid2;
					}
				}
			}
			else if (solid.Volume > num)
			{
				num = solid.Volume;
				result = solid;
			}
		}
		return result;
	}

	private RebarBarType dkRCEC4ALf1(string string_1)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return null;
		}
		List<RebarBarType> source = new FilteredElementCollector(TCMCEiAwvmC).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		RebarBarType rebarBarType = source.FirstOrDefault((RebarBarType x) => x.Name.Equals(string_1, StringComparison.OrdinalIgnoreCase));
		if (rebarBarType == null)
		{
			if (double.TryParse(new string(string_1.Where(char.IsDigit).ToArray()), out var d))
			{
				rebarBarType = source.FirstOrDefault((RebarBarType x) => Math.Abs(x.BarModelDiameter - UnitUtils.ConvertToInternalUnits(d, UnitTypeId.Millimeters)) < 0.01);
			}
			return rebarBarType;
		}
		return rebarBarType;
	}

	internal static bool hKixTYwpV36REk6fsXMf()
	{
		return L4cLefwdz267xEC0xqUj == null;
	}
}
