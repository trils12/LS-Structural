using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal sealed class VaryingRebarSetCreator
{
	private sealed class USGuWdRFbnsIRNMZLWhM
	{
		[CompilerGenerated]
		private double GllRFvbwPMy;

		[CompilerGenerated]
		private FloorChord AKpRFB9jFsn;

		[CompilerGenerated]
		private ConstraintFaceInfo gIuRFGN8ASJ;

		[CompilerGenerated]
		private ConstraintFaceInfo VElRFhKjw3V;

		[CompilerGenerated]
		private XYZ XmKRFwV0oCm;

		[CompilerGenerated]
		private XYZ DulRFQwaR5P;

		[CompilerGenerated]
		private double OC0RF6AUW0H;

		[CompilerGenerated]
		private double VmPRFrB0pGM;

		[CompilerGenerated]
		private string kVwRFXEfqrR;

		[CompilerGenerated]
		private string a4XRF0G8qJM;

		[CompilerGenerated]
		private double kD4RF2vc14s;

		internal static object NPxeBb20UUs3M6K1qcgI;

		public double Station
		{
			[CompilerGenerated]
			get
			{
				return GllRFvbwPMy;
			}
			[CompilerGenerated]
			set
			{
				GllRFvbwPMy = value;
			}
		}

		public FloorChord Chord
		{
			[CompilerGenerated]
			get
			{
				return AKpRFB9jFsn;
			}
			[CompilerGenerated]
			set
			{
				AKpRFB9jFsn = value;
			}
		}

		public ConstraintFaceInfo StartFace
		{
			[CompilerGenerated]
			get
			{
				return gIuRFGN8ASJ;
			}
			[CompilerGenerated]
			set
			{
				gIuRFGN8ASJ = value;
			}
		}

		public ConstraintFaceInfo EndFace
		{
			[CompilerGenerated]
			get
			{
				return VElRFhKjw3V;
			}
			[CompilerGenerated]
			set
			{
				VElRFhKjw3V = value;
			}
		}

		public XYZ StartTarget
		{
			[CompilerGenerated]
			get
			{
				return XmKRFwV0oCm;
			}
			[CompilerGenerated]
			set
			{
				XmKRFwV0oCm = value;
			}
		}

		public XYZ EndTarget
		{
			[CompilerGenerated]
			get
			{
				return DulRFQwaR5P;
			}
			[CompilerGenerated]
			set
			{
				DulRFQwaR5P = value;
			}
		}

		public double StartCenterlineOffset
		{
			[CompilerGenerated]
			get
			{
				return OC0RF6AUW0H;
			}
			[CompilerGenerated]
			set
			{
				OC0RF6AUW0H = value;
			}
		}

		public double EndCenterlineOffset
		{
			[CompilerGenerated]
			get
			{
				return VmPRFrB0pGM;
			}
			[CompilerGenerated]
			set
			{
				VmPRFrB0pGM = value;
			}
		}

		public string StartFaceKey
		{
			[CompilerGenerated]
			get
			{
				return kVwRFXEfqrR;
			}
			[CompilerGenerated]
			set
			{
				kVwRFXEfqrR = value;
			}
		}

		public string EndFaceKey
		{
			[CompilerGenerated]
			get
			{
				return a4XRF0G8qJM;
			}
			[CompilerGenerated]
			set
			{
				a4XRF0G8qJM = value;
			}
		}

		public double TrimmedLength
		{
			[CompilerGenerated]
			get
			{
				return kD4RF2vc14s;
			}
			[CompilerGenerated]
			set
			{
				kD4RF2vc14s = value;
			}
		}

		internal static bool QmOwTs20L5ZiJBQPBlfq()
		{
			return NPxeBb20UUs3M6K1qcgI == null;
		}
	}

	private sealed class D2tgCmRFfwLEoXaCe7oN
	{
		[CompilerGenerated]
		private readonly List<USGuWdRFbnsIRNMZLWhM> BXuRFI5cfvm = new List<USGuWdRFbnsIRNMZLWhM>();

		[CompilerGenerated]
		private bool LQVRFyye5wn;

		private static object qighPR20iED2cnttYRkw;

		public List<USGuWdRFbnsIRNMZLWhM> Bars
		{
			[CompilerGenerated]
			get
			{
				return BXuRFI5cfvm;
			}
		}

		public bool IsVarying
		{
			[CompilerGenerated]
			get
			{
				return LQVRFyye5wn;
			}
			[CompilerGenerated]
			set
			{
				LQVRFyye5wn = value;
			}
		}

		internal static bool DhuWeQ20e74udTjijVdN()
		{
			return qighPR20iED2cnttYRkw == null;
		}
	}

	private readonly Document X1deHBJSU74;

	private readonly FloorBoundaryAnalyzer o1xeHGjR3Qt = new FloorBoundaryAnalyzer();

	private readonly FloorStationRangeCalculator xZqeHhEYGTN = new FloorStationRangeCalculator();

	private readonly RebarConstraintHelper pn6eHwy7Sc4 = new RebarConstraintHelper();

	internal static object RRu1UyQlTgAPDLohixhp;

	public VaryingRebarSetCreator(Document document_1)
	{
		X1deHBJSU74 = document_1 ?? throw new ArgumentNullException("document");
	}

	public VaryingRebarSetResult Create(VaryingRebarSetRequest request)
	{
		TO9eHvu5W8F(request);
		VaryingRebarHostGeometry varyingRebarHostGeometry = o1xeHGjR3Qt.wDjesN4aADq(request.Floor);
		XYZ xYZ = bYueHbLio9G(request.BarDirection);
		XYZ xYZ2 = XYZ.BasisZ.CrossProduct(xYZ).Normalize();
		double num = request.BarType.BarModelDiameter * 0.5;
		double num2 = num + X1deHBJSU74.Application.ShortCurveTolerance;
		bool flag = request.StartHookLength > num2;
		bool flag2 = request.EndHookLength > num2;
		bool flag3 = request.StartHookType != null;
		bool flag4 = request.EndHookType != null;
		bool flag5 = flag | flag2 | flag3 | flag4;
		XYZ xYZ3 = null;
		if (flag | flag2)
		{
			if (request.HookDirection == null || !(request.HookDirection.GetLength() >= 1E-09))
			{
				throw new InvalidOperationException("Thieu huong be ke cho varying rebar.");
			}
			xYZ3 = request.HookDirection.Normalize();
			if (Math.Abs(xYZ3.DotProduct(xYZ)) > 1E-06)
			{
				throw new InvalidOperationException("Huong be ke phai vuong goc voi doan thanh thay doi.");
			}
		}
		double num3 = request.StartSideCover ?? request.SideCover;
		double num4 = request.EndSideCover ?? request.SideCover;
		double num5 = Math.Max(num3, num4) + num;
		double num6 = ((request.DistributionEdgeOffset <= 0.0) ? num5 : request.DistributionEdgeOffset);
		double num7 = (request.PlaceAtBottom ? (varyingRebarHostGeometry.BottomElevation + request.BottomCover + num + request.LayerOffset) : (varyingRebarHostGeometry.TopElevation - request.TopCover - num - request.LayerOffset));
		xZqeHhEYGTN.E7eeHrquX6h(varyingRebarHostGeometry.OuterBoundary, varyingRebarHostGeometry.PlanCenter, xYZ2, out var double_, out var double_2);
		string value = "Floor";
		if (request.DistributionStartPoint == null || request.DistributionEndPoint == null)
		{
			if (htueHxJK7Iq(varyingRebarHostGeometry, xYZ2, double_, double_2, num7, out var double_3, out var double_4, out var elementId_, out var elementId_2))
			{
				double_ = double_3;
				double_2 = double_4;
				value = $"JoinedBeamInner:{elementId_}/{elementId_2}";
			}
		}
		else
		{
			double val = (request.DistributionStartPoint - varyingRebarHostGeometry.PlanCenter).DotProduct(xYZ2);
			double val2 = (request.DistributionEndPoint - varyingRebarHostGeometry.PlanCenter).DotProduct(xYZ2);
			double_ = Math.Min(val, val2);
			double_2 = Math.Max(val, val2);
			value = "PickedRange";
		}
		double num8 = double_ + num6;
		double num9 = double_2 - num6;
		if (num9 > num8)
		{
			FloorChord floorChord = I6NeHjJ47Aj(varyingRebarHostGeometry, xYZ, xYZ2, num8, num9, request.Spacing, varyingRebarHostGeometry.TopElevation, num5);
			if (floorChord == null)
			{
				throw new InvalidOperationException("Khong tim duoc master chord hop le trong Floor.");
			}
			double num10 = num9 - floorChord.Station;
			int num11 = Math.Max(1, (int)Math.Ceiling(num10 / request.Spacing));
			int num12 = num11 + 1;
			double num13 = num10 / (double)num11;
			int num14 = ((!request.RequireVariableLength) ? 1 : 2);
			if (num12 < num14)
			{
				throw new InvalidOperationException((!request.RequireVariableLength) ? "Khong du cho de tao thanh thep trong Floor." : "Can it nhat 2 thanh de tao varying set.");
			}
			List<USGuWdRFbnsIRNMZLWhM> ilist_ = I0QeHN9cvFW(varyingRebarHostGeometry, xYZ, xYZ2, floorChord.Station, num13, num12, num7, num3, num4, num, request.RequireVariableLength);
			List<D2tgCmRFfwLEoXaCe7oN> list = rEweHcXLKXS(ilist_, num13);
			if (list.Count == 0)
			{
				throw new InvalidOperationException("Khong lap duoc zone rai thep hop le.");
			}
			List<Rebar> list2 = new List<Rebar>();
			List<string> list3 = new List<string>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			int num15 = 0;
			int num16 = 0;
			for (int i = 0; i < list.Count; i++)
			{
				D2tgCmRFfwLEoXaCe7oN d2tgCmRFfwLEoXaCe7oN = list[i];
				Rebar item = QeDeHTr64wh(request, d2tgCmRFfwLEoXaCe7oN, i, xYZ, xYZ2, xYZ3, num7, out var string_, out var string_2);
				list2.Add(item);
				hashSet.Add(string_);
				list3.Add($"zone#{i + 1}: {string_2}");
				if (d2tgCmRFfwLEoXaCe7oN.IsVarying)
				{
					num15++;
				}
				else
				{
					num16++;
				}
			}
			int num17 = list.Sum((D2tgCmRFfwLEoXaCe7oN z) => z.Bars.Count);
			string text = string.Join(" + ", hashSet);
			string validationMessage = string.Join("; ", list3);
			LogHelper.Log($"[CURVED-FLOOR-VARYING] distributionRange=[{floorChord.Station * 304.8:F0},{num9 * 304.8:F0}]mm; edgeOffset={num6 * 304.8:F0}mm; boundary={value}; shape={(flag5 ? "Hooked" : "Straight")}; hooks={request.StartHookLength * 304.8:F0}/{request.EndHookLength * 304.8:F0}mm; nativeHooks={flag3}/{flag4}; requestedSpacing={request.Spacing * 304.8:F0}mm; actualSpacing={num13 * 304.8:F1}mm");
			LogHelper.Log($"[CURVED-FLOOR-VARYING] sets={list2.Count}; bars={num17}; varyingSets={num15}; uniformSets={num16}; joinedBeams={varyingRebarHostGeometry.JoinedBeamCount}; api={text}");
			return new VaryingRebarSetResult
			{
				Rebars = list2,
				BarCount = num17,
				SetCount = list2.Count,
				VaryingSetCount = num15,
				UniformSetCount = num16,
				HasVariableLengthBars = (num15 > 0),
				ApiMode = text,
				ValidationMessage = validationMessage
			};
		}
		throw new InvalidOperationException("Vung rai thep nho hon cover yeu cau.");
	}

	private bool htueHxJK7Iq(VaryingRebarHostGeometry varyingRebarHostGeometry_0, XYZ xyz_0, double double_0, double double_1, double double_2, out double double_3, out double double_4, out ElementId elementId_0, out ElementId elementId_1)
	{
		double_3 = 0.0;
		double_4 = 0.0;
		elementId_0 = ElementId.InvalidElementId;
		elementId_1 = ElementId.InvalidElementId;
		double double_5 = RaUeHDPe8sW(varyingRebarHostGeometry_0);
		double eyxRFg63Va9 = UnitUtils.ConvertToInternalUnits(2.0, UnitTypeId.Millimeters);
		XYZ xyz_1 = new XYZ(varyingRebarHostGeometry_0.PlanCenter.X, varyingRebarHostGeometry_0.PlanCenter.Y, double_2);
		List<Tuple<double, ElementId>> list = new List<Tuple<double, ElementId>>();
		foreach (ConstraintFaceInfo item in varyingRebarHostGeometry_0.ConstraintFaces.Where((ConstraintFaceInfo f) => !f.IsFloorFace))
		{
			if (!ttPeHRrBTwI(item, xyz_1, xyz_0, double_5, out var xyz_2, out var xyz_3))
			{
				continue;
			}
			XYZ xYZ = varyingRebarHostGeometry_0.PlanCenter - xyz_2;
			xYZ = new XYZ(xYZ.X, xYZ.Y, 0.0);
			if (!(xYZ.GetLength() < 1E-09) && !(xyz_3.DotProduct(xYZ.Normalize()) <= 0.02))
			{
				double num = (xyz_2 - varyingRebarHostGeometry_0.PlanCenter).DotProduct(xyz_0);
				double double_6 = ((num >= 0.0) ? double_1 : double_0);
				if (Math.Abs(num) > eyxRFg63Va9 && AWjeHm9L737(item.HostBoundingBox, varyingRebarHostGeometry_0.PlanCenter, xyz_0, double_6))
				{
					list.Add(Tuple.Create(num, item.HostElementId));
				}
			}
		}
		Tuple<double, ElementId> tuple = (from m in list
			where m.Item1 < 0.0 - eyxRFg63Va9
			orderby Math.Abs(m.Item1 - double_0)
			select m).FirstOrDefault();
		Tuple<double, ElementId> tuple2 = (from m in list
			where m.Item1 > eyxRFg63Va9
			orderby Math.Abs(m.Item1 - double_1)
			select m).FirstOrDefault();
		if (tuple != null && tuple2 != null)
		{
			double_3 = tuple.Item1;
			double_4 = tuple2.Item1;
			elementId_0 = tuple.Item2;
			elementId_1 = tuple2.Item2;
			return double_4 > double_3;
		}
		return false;
	}

	private static bool AWjeHm9L737(BoundingBoxXYZ boundingBoxXYZ_0, XYZ xyz_0, XYZ xyz_1, double double_0)
	{
		if (boundingBoxXYZ_0 == null)
		{
			return false;
		}
		double num = double.MaxValue;
		double num2 = double.MinValue;
		for (int i = 0; i <= 1; i++)
		{
			for (int j = 0; j <= 1; j++)
			{
				for (int k = 0; k <= 1; k++)
				{
					double val = (new XYZ((i != 0) ? boundingBoxXYZ_0.Max.X : boundingBoxXYZ_0.Min.X, (j != 0) ? boundingBoxXYZ_0.Max.Y : boundingBoxXYZ_0.Min.Y, (k == 0) ? boundingBoxXYZ_0.Min.Z : boundingBoxXYZ_0.Max.Z) - xyz_0).DotProduct(xyz_1);
					num = Math.Min(num, val);
					num2 = Math.Max(num2, val);
				}
			}
		}
		double num3 = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
		if (double_0 >= num - num3)
		{
			return double_0 <= num2 + num3;
		}
		return false;
	}

	private FloorChord I6NeHjJ47Aj(VaryingRebarHostGeometry varyingRebarHostGeometry_0, XYZ xyz_0, XYZ xyz_1, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		double num = Math.Max(double_2 * 0.25, 25.0 / 762.0);
		double num2 = double_0;
		FloorChord floorChord;
		while (true)
		{
			if (num2 <= double_1)
			{
				floorChord = xZqeHhEYGTN.DsOeHXxZS5m(varyingRebarHostGeometry_0.OuterBoundary, varyingRebarHostGeometry_0.PlanCenter, xyz_0, xyz_1, num2, double_3);
				if (floorChord != null && !(floorChord.Length <= 2.0 * double_4 + X1deHBJSU74.Application.ShortCurveTolerance))
				{
					break;
				}
				num2 += num;
				continue;
			}
			return null;
		}
		return floorChord;
	}

	private List<USGuWdRFbnsIRNMZLWhM> I0QeHN9cvFW(VaryingRebarHostGeometry varyingRebarHostGeometry_0, XYZ xyz_0, XYZ xyz_1, double double_0, double double_1, int int_0, double double_2, double double_3, double double_4, double double_5, bool bool_0)
	{
		List<USGuWdRFbnsIRNMZLWhM> list = new List<USGuWdRFbnsIRNMZLWhM>();
		for (int i = 0; i < int_0; i++)
		{
			double num = double_0 + (double)i * double_1;
			FloorChord floorChord = xZqeHhEYGTN.DsOeHXxZS5m(varyingRebarHostGeometry_0.OuterBoundary, varyingRebarHostGeometry_0.PlanCenter, xyz_0, xyz_1, num, varyingRebarHostGeometry_0.TopElevation);
			if (floorChord != null && !(floorChord.Length <= 2.0 * double_5 + X1deHBJSU74.Application.ShortCurveTolerance))
			{
				ConstraintFaceInfo constraintFaceInfo = PTheHZw6gvv(varyingRebarHostGeometry_0, floorChord.Start, xyz_0, xyz_0, double_2, out var xyz_2);
				ConstraintFaceInfo constraintFaceInfo2 = PTheHZw6gvv(varyingRebarHostGeometry_0, floorChord.End, xyz_0, -xyz_0, double_2, out var xyz_3);
				if (constraintFaceInfo?.Face?.Reference == null || constraintFaceInfo2?.Face?.Reference == null)
				{
					throw new InvalidOperationException($"Khong tim duoc mat Floor/dam bao tai station {num * 304.8:F0}mm.");
				}
				double num2 = TrDeHPqsFSl(constraintFaceInfo, double_3, double_5);
				double num3 = TrDeHPqsFSl(constraintFaceInfo2, double_4, double_5);
				double num4 = (xyz_3 - xyz_2).DotProduct(xyz_0);
				if (!(num4 <= num2 + num3 + X1deHBJSU74.Application.ShortCurveTolerance))
				{
					list.Add(new USGuWdRFbnsIRNMZLWhM
					{
						Station = num,
						Chord = floorChord,
						StartFace = constraintFaceInfo,
						EndFace = constraintFaceInfo2,
						StartTarget = xyz_2,
						EndTarget = xyz_3,
						StartCenterlineOffset = num2,
						EndCenterlineOffset = num3,
						StartFaceKey = ujieH3xVesk(constraintFaceInfo),
						EndFaceKey = ujieH3xVesk(constraintFaceInfo2),
						TrimmedLength = num4 - num2 - num3
					});
				}
			}
		}
		double num5 = 0.0032808398950131233;
		if (list.Count != 0)
		{
			if (bool_0 && (list.Count < 2 || list.Max((USGuWdRFbnsIRNMZLWhM b) => b.TrimmedLength) - list.Min((USGuWdRFbnsIRNMZLWhM b) => b.TrimmedLength) <= num5))
			{
				throw new InvalidOperationException("Huong thanh da chon khong tao ra chieu dai thay doi. Hay chon 2 diem theo huong thanh de mot dau thanh gap bien Arc hoac Line xien.");
			}
			LogHelper.Log($"[CURVED-FLOOR-VARYING] plannedCount={list.Count}; minL={list.Min((USGuWdRFbnsIRNMZLWhM b) => b.TrimmedLength) * 304.8:F0}mm; maxL={list.Max((USGuWdRFbnsIRNMZLWhM b) => b.TrimmedLength) * 304.8:F0}mm");
			return list;
		}
		throw new InvalidOperationException("Khong lap duoc thanh thep hop le trong Floor.");
	}

	private List<D2tgCmRFfwLEoXaCe7oN> rEweHcXLKXS(IList<USGuWdRFbnsIRNMZLWhM> ilist_0, double double_0)
	{
		List<D2tgCmRFfwLEoXaCe7oN> list = new List<D2tgCmRFfwLEoXaCe7oN>();
		D2tgCmRFfwLEoXaCe7oN d2tgCmRFfwLEoXaCe7oN = null;
		USGuWdRFbnsIRNMZLWhM uSGuWdRFbnsIRNMZLWhM = null;
		double num = Math.Max(1E-06, double_0 * 0.0001);
		foreach (USGuWdRFbnsIRNMZLWhM item in ilist_0.OrderBy((USGuWdRFbnsIRNMZLWhM b) => b.Station))
		{
			if (d2tgCmRFfwLEoXaCe7oN == null || uSGuWdRFbnsIRNMZLWhM == null || !string.Equals(uSGuWdRFbnsIRNMZLWhM.StartFaceKey, item.StartFaceKey, StringComparison.Ordinal) || !string.Equals(uSGuWdRFbnsIRNMZLWhM.EndFaceKey, item.EndFaceKey, StringComparison.Ordinal) || Math.Abs(item.Station - uSGuWdRFbnsIRNMZLWhM.Station - double_0) > num)
			{
				d2tgCmRFfwLEoXaCe7oN = new D2tgCmRFfwLEoXaCe7oN();
				list.Add(d2tgCmRFfwLEoXaCe7oN);
			}
			d2tgCmRFfwLEoXaCe7oN.Bars.Add(item);
			uSGuWdRFbnsIRNMZLWhM = item;
		}
		double num2 = 0.0032808398950131233;
		foreach (D2tgCmRFfwLEoXaCe7oN item2 in list)
		{
			item2.IsVarying = item2.Bars.Count > 1 && item2.Bars.Max((USGuWdRFbnsIRNMZLWhM b) => b.TrimmedLength) - item2.Bars.Min((USGuWdRFbnsIRNMZLWhM b) => b.TrimmedLength) > num2;
			USGuWdRFbnsIRNMZLWhM uSGuWdRFbnsIRNMZLWhM2 = item2.Bars.First();
			LogHelper.Log($"[CURVED-FLOOR-VARYING] zone bars={item2.Bars.Count}; varying={item2.IsVarying}; targets={uSGuWdRFbnsIRNMZLWhM2.StartFace.Source}:{uSGuWdRFbnsIRNMZLWhM2.StartFace.HostElementId}/{uSGuWdRFbnsIRNMZLWhM2.EndFace.Source}:{uSGuWdRFbnsIRNMZLWhM2.EndFace.HostElementId}; offsets={uSGuWdRFbnsIRNMZLWhM2.StartCenterlineOffset * 304.8:F0}/{uSGuWdRFbnsIRNMZLWhM2.EndCenterlineOffset * 304.8:F0}mm; sameFace={string.Equals(uSGuWdRFbnsIRNMZLWhM2.StartFaceKey, uSGuWdRFbnsIRNMZLWhM2.EndFaceKey, StringComparison.Ordinal)}; minL={item2.Bars.Min((USGuWdRFbnsIRNMZLWhM b) => b.TrimmedLength) * 304.8:F0}mm; maxL={item2.Bars.Max((USGuWdRFbnsIRNMZLWhM b) => b.TrimmedLength) * 304.8:F0}mm");
		}
		return list;
	}

	private Rebar QeDeHTr64wh(VaryingRebarSetRequest varyingRebarSetRequest_0, D2tgCmRFfwLEoXaCe7oN d2tgCmRFfwLEoXaCe7oN_0, int int_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, out string string_0, out string string_1)
	{
		USGuWdRFbnsIRNMZLWhM uSGuWdRFbnsIRNMZLWhM = d2tgCmRFfwLEoXaCe7oN_0.Bars.First();
		XYZ xYZ = uSGuWdRFbnsIRNMZLWhM.StartTarget + uSGuWdRFbnsIRNMZLWhM.StartCenterlineOffset * xyz_0;
		XYZ xYZ2 = uSGuWdRFbnsIRNMZLWhM.EndTarget - uSGuWdRFbnsIRNMZLWhM.EndCenterlineOffset * xyz_0;
		XYZ xYZ3 = new XYZ(xYZ.X, xYZ.Y, double_0);
		XYZ xYZ4 = new XYZ(xYZ2.X, xYZ2.Y, double_0);
		if (xYZ3.DistanceTo(xYZ4) > X1deHBJSU74.Application.ShortCurveTolerance)
		{
			double num = varyingRebarSetRequest_0.BarType.BarModelDiameter * 0.5;
			double num2 = Math.Max(0.0, varyingRebarSetRequest_0.StartHookLength - num);
			double num3 = Math.Max(0.0, varyingRebarSetRequest_0.EndHookLength - num);
			bool flag = xyz_2 != null && num2 > X1deHBJSU74.Application.ShortCurveTolerance;
			bool flag2 = xyz_2 != null && num3 > X1deHBJSU74.Application.ShortCurveTolerance;
			List<Curve> list = new List<Curve>();
			if (flag)
			{
				XYZ endpoint = xYZ3 + xyz_2 * num2;
				list.Add(Line.CreateBound(endpoint, xYZ3));
			}
			list.Add(Line.CreateBound(xYZ3, xYZ4));
			if (flag2)
			{
				XYZ endpoint2 = xYZ4 + xyz_2 * num3;
				list.Add(Line.CreateBound(xYZ4, endpoint2));
			}
			int? nullable_ = ((!flag) ? ((int?)null) : new int?(0));
			int? nullable_2 = (flag2 ? new int?(list.Count - 1) : ((int?)null));
			Rebar rebar = RebarApiCompat.CreateFromCurves(X1deHBJSU74, RebarStyle.Standard, varyingRebarSetRequest_0.BarType, varyingRebarSetRequest_0.StartHookType, varyingRebarSetRequest_0.EndHookType, varyingRebarSetRequest_0.Floor, xyz_1, list, varyingRebarSetRequest_0.StartHookOrientation, varyingRebarSetRequest_0.EndHookOrientation, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar == null)
			{
				throw new InvalidOperationException($"Rebar.CreateFromCurves tra ve null tai zone {int_0 + 1}.");
			}
			RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
			if (shapeDrivenAccessor != null)
			{
				if (d2tgCmRFfwLEoXaCe7oN_0.Bars.Count != 1)
				{
					double num4 = d2tgCmRFfwLEoXaCe7oN_0.Bars.Last().Station - d2tgCmRFfwLEoXaCe7oN_0.Bars.First().Station;
					if (!(num4 > X1deHBJSU74.Application.ShortCurveTolerance))
					{
						throw new InvalidOperationException($"Vung rai zone {int_0 + 1} ngan hon ShortCurveTolerance.");
					}
					shapeDrivenAccessor.SetLayoutAsMaximumSpacing(varyingRebarSetRequest_0.Spacing, num4, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
				else
				{
					shapeDrivenAccessor.SetLayoutAsSingle();
				}
				X1deHBJSU74.Regenerate();
				if (d2tgCmRFfwLEoXaCe7oN_0.IsVarying)
				{
					if (!(flag | flag2) && varyingRebarSetRequest_0.StartHookType == null && varyingRebarSetRequest_0.EndHookType == null)
					{
						pn6eHwy7Sc4.tJoeHfRg9PV(rebar, uSGuWdRFbnsIRNMZLWhM.StartFace.Face, uSGuWdRFbnsIRNMZLWhM.EndFace.Face, uSGuWdRFbnsIRNMZLWhM.StartCenterlineOffset, uSGuWdRFbnsIRNMZLWhM.EndCenterlineOffset, nullable_, nullable_2);
						string_0 = VaryingRebarValidator.Y5ZeH1atavL(rebar, shapeDrivenAccessor);
					}
					else
					{
						string_0 = VaryingRebarValidator.Y5ZeH1atavL(rebar, shapeDrivenAccessor);
						X1deHBJSU74.Regenerate();
						pn6eHwy7Sc4.tJoeHfRg9PV(rebar, uSGuWdRFbnsIRNMZLWhM.StartFace.Face, uSGuWdRFbnsIRNMZLWhM.EndFace.Face, uSGuWdRFbnsIRNMZLWhM.StartCenterlineOffset, uSGuWdRFbnsIRNMZLWhM.EndCenterlineOffset, nullable_, nullable_2);
						X1deHBJSU74.Regenerate();
					}
					if (VaryingRebarValidator.Validate(X1deHBJSU74, rebar, out string_1))
					{
						return rebar;
					}
					throw new InvalidOperationException($"Zone {int_0 + 1} co {d2tgCmRFfwLEoXaCe7oN_0.Bars.Count} thanh nhung Revit khong tao duoc varying set. " + string_1);
				}
				string_0 = ((d2tgCmRFfwLEoXaCe7oN_0.Bars.Count != 1) ? "Uniform" : "Single");
				string_1 = $"{string_0}; bars={d2tgCmRFfwLEoXaCe7oN_0.Bars.Count}";
				return rebar;
			}
			throw new InvalidOperationException($"Rebar zone {int_0 + 1} khong phai Shape Driven Rebar.");
		}
		throw new InvalidOperationException($"Master rebar zone {int_0 + 1} ngan hon ShortCurveTolerance.");
	}

	private string ujieH3xVesk(ConstraintFaceInfo constraintFaceInfo_0)
	{
		Reference reference = constraintFaceInfo_0.Face.Reference;
		try
		{
			return $"{constraintFaceInfo_0.HostElementId}:{reference.ConvertToStableRepresentation(X1deHBJSU74)}";
		}
		catch
		{
			return $"{constraintFaceInfo_0.HostElementId}:{reference.ElementId}:{reference.ElementReferenceType}:{reference.GetHashCode()}";
		}
	}

	private ConstraintFaceInfo PTheHZw6gvv(VaryingRebarHostGeometry varyingRebarHostGeometry_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, out XYZ xyz_3)
	{
		double num = RaUeHDPe8sW(varyingRebarHostGeometry_0);
		double num2 = UnitUtils.ConvertToInternalUnits(2.0, UnitTypeId.Millimeters);
		XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, double_0);
		List<Tuple<ConstraintFaceInfo, XYZ, double>> list = new List<Tuple<ConstraintFaceInfo, XYZ, double>>();
		foreach (ConstraintFaceInfo constraintFace in varyingRebarHostGeometry_0.ConstraintFaces)
		{
			if ((!constraintFace.IsFloorFace && !UX8eHJ9GcvX(xyz_0, constraintFace.HostBoundingBox)) || !ttPeHRrBTwI(constraintFace, xYZ, xyz_1, num, out var xyz_4, out var xyz_5))
			{
				continue;
			}
			double num3 = (xyz_4 - xYZ).DotProduct(xyz_2);
			if (num3 > num)
			{
				continue;
			}
			if (constraintFace.IsFloorFace)
			{
				if (!(num3 >= 0.0 - num2))
				{
					continue;
				}
			}
			else
			{
				XYZ xYZ2 = varyingRebarHostGeometry_0.PlanCenter - xyz_4;
				xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, 0.0);
				if (xYZ2.GetLength() < 1E-09 || xyz_5.DotProduct(xYZ2.Normalize()) >= -0.02)
				{
					continue;
				}
			}
			list.Add(Tuple.Create(constraintFace, xyz_4, num3));
		}
		Tuple<ConstraintFaceInfo, XYZ, double> tuple = (from m in list
			where !m.Item1.IsFloorFace
			orderby m.Item3
			select m).FirstOrDefault() ?? (from m in list
			where m.Item1.IsFloorFace
			orderby Math.Abs(m.Item3)
			select m).FirstOrDefault();
		if (tuple == null)
		{
			xyz_3 = null;
			return null;
		}
		xyz_3 = tuple.Item2;
		return tuple.Item1;
	}

	private double TrDeHPqsFSl(ConstraintFaceInfo constraintFaceInfo_0, double double_0, double double_1)
	{
		double num = double_0;
		if (!constraintFaceInfo_0.IsFloorFace)
		{
			Parameter parameter = X1deHBJSU74.GetElement(constraintFaceInfo_0.HostElementId)?.get_Parameter(BuiltInParameter.CLEAR_COVER_OTHER);
			if (parameter != null && parameter.StorageType == StorageType.ElementId && X1deHBJSU74.GetElement(parameter.AsElementId()) is RebarCoverType { CoverDistance: >=0.0 } rebarCoverType)
			{
				num = rebarCoverType.CoverDistance;
			}
		}
		return num + double_1;
	}

	private static bool ttPeHRrBTwI(ConstraintFaceInfo constraintFaceInfo_0, XYZ xyz_0, XYZ xyz_1, double double_0, out XYZ xyz_2, out XYZ xyz_3)
	{
		xyz_2 = null;
		xyz_3 = null;
		try
		{
			Transform PA0RF899acL = constraintFaceInfo_0.Transform ?? Transform.Identity;
			Transform inverse = PA0RF899acL.Inverse;
			XYZ xYZ = inverse.OfPoint(xyz_0);
			XYZ xYZ2 = inverse.OfVector(xyz_1).Normalize();
			using Line curve = Line.CreateBound(xYZ - double_0 * xYZ2, xYZ + double_0 * xYZ2);
			constraintFaceInfo_0.Face.Intersect(curve, out var results);
			if (results == null || results.Size == 0)
			{
				return false;
			}
			IntersectionResult intersectionResult = (from IntersectionResult r in results
				orderby PA0RF899acL.OfPoint(r.XYZPoint).DistanceTo(xyz_0)
				select r).FirstOrDefault();
			if (intersectionResult != null)
			{
				xyz_2 = PA0RF899acL.OfPoint(intersectionResult.XYZPoint);
				UV uV = intersectionResult.UVPoint;
				if (uV == null)
				{
					uV = constraintFaceInfo_0.Face.Project(intersectionResult.XYZPoint)?.UVPoint;
				}
				if (uV == null)
				{
					return false;
				}
				xyz_3 = PA0RF899acL.OfVector(constraintFaceInfo_0.Face.ComputeNormal(uV)).Normalize();
				xyz_3 = new XYZ(xyz_3.X, xyz_3.Y, 0.0);
				if (!(xyz_3.GetLength() < 1E-09))
				{
					xyz_3 = xyz_3.Normalize();
					return true;
				}
				return false;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private static bool UX8eHJ9GcvX(XYZ xyz_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		if (boundingBoxXYZ_0 == null)
		{
			return true;
		}
		double num = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
		if (xyz_0.X >= boundingBoxXYZ_0.Min.X - num && xyz_0.X <= boundingBoxXYZ_0.Max.X + num && !(xyz_0.Y < boundingBoxXYZ_0.Min.Y - num))
		{
			return xyz_0.Y <= boundingBoxXYZ_0.Max.Y + num;
		}
		return false;
	}

	private static double RaUeHDPe8sW(VaryingRebarHostGeometry varyingRebarHostGeometry_0)
	{
		double num = (from p in FloorBoundaryAnalyzer.jEaesDY7GQZ(varyingRebarHostGeometry_0.OuterBoundary)
			select p.DistanceTo(varyingRebarHostGeometry_0.PlanCenter)).DefaultIfEmpty(10.0).Max();
		return Math.Max(10.0, num * 3.0);
	}

	private static XYZ bYueHbLio9G(XYZ xyz_0)
	{
		if (xyz_0 == null)
		{
			throw new ArgumentNullException("direction");
		}
		XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
		if (xYZ.GetLength() < 1E-09)
		{
			throw new InvalidOperationException("Huong thanh phai nam trong mat bang XY.");
		}
		return xYZ.Normalize();
	}

	private static void TO9eHvu5W8F(VaryingRebarSetRequest varyingRebarSetRequest_0)
	{
		if (varyingRebarSetRequest_0 != null)
		{
			if (varyingRebarSetRequest_0.Floor != null)
			{
				if (varyingRebarSetRequest_0.BarType != null)
				{
					if (varyingRebarSetRequest_0.Spacing > 0.0)
					{
						if (!(varyingRebarSetRequest_0.TopCover >= 0.0) || varyingRebarSetRequest_0.BottomCover < 0.0 || varyingRebarSetRequest_0.SideCover < 0.0 || !(varyingRebarSetRequest_0.LayerOffset >= 0.0))
						{
							throw new InvalidOperationException("Cover khong duoc am.");
						}
						if ((varyingRebarSetRequest_0.StartSideCover.HasValue && varyingRebarSetRequest_0.StartSideCover.Value < 0.0) || (varyingRebarSetRequest_0.EndSideCover.HasValue && varyingRebarSetRequest_0.EndSideCover.Value < 0.0))
						{
							throw new InvalidOperationException("Cover hai dau thanh khong duoc am.");
						}
						if (!(varyingRebarSetRequest_0.StartHookLength >= 0.0) || varyingRebarSetRequest_0.EndHookLength < 0.0)
						{
							throw new InvalidOperationException("Chieu dai be ke khong duoc am.");
						}
						return;
					}
					throw new InvalidOperationException("Spacing phai lon hon 0.");
				}
				throw new InvalidOperationException("Chua chon RebarBarType.");
			}
			throw new InvalidOperationException("Chua chon Floor.");
		}
		throw new ArgumentNullException("request");
	}

	internal static bool l1exuAQl3hx5MldlSx0G()
	{
		return RRu1UyQlTgAPDLohixhp == null;
	}
}
