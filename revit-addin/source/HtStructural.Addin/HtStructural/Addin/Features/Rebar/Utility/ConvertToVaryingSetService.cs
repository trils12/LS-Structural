using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Utility;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class ConvertToVaryingSetService
{
	public class D8xyJURAkj8DJOhFoAsv
	{
		[CompilerGenerated]
		private bool ecRRAAeILGl;

		[CompilerGenerated]
		private string AVrRAFvwRwu;

		[CompilerGenerated]
		private ElementId schRAYYEwf2;

		[CompilerGenerated]
		private ElementId dBFRAdlwVUM;

		[CompilerGenerated]
		private ElementId Qb5RApopUnA;

		[CompilerGenerated]
		private ElementId wMNRAtFNkoy;

		[CompilerGenerated]
		private ElementId XAVRAz1YR5y;

		[CompilerGenerated]
		private string HOYRFVDZllV;

		[CompilerGenerated]
		private string ICuRFnk5w4G;

		[CompilerGenerated]
		private XYZ C6URFsADxBo;

		[CompilerGenerated]
		private double ITdRFHb8F5S;

		[CompilerGenerated]
		private double XNFRFUBQXCj;

		[CompilerGenerated]
		private int jKuRFLjxguY;

		[CompilerGenerated]
		private double ExERFCuLFBW;

		[CompilerGenerated]
		private double SwbRFitcdfY;

		[CompilerGenerated]
		private XYZ qcNRFeWU2SL;

		[CompilerGenerated]
		private XYZ W5DRFlu9PKH;

		[CompilerGenerated]
		private XYZ f71RFM0MZ6I;

		[CompilerGenerated]
		private XYZ mFqRF9GgNJy;

		[CompilerGenerated]
		private List<double> EvPRFx2Nh4K = new List<double>();

		internal static object S8Xegu2XS9Jwtg0VET17;

		public bool IsValid
		{
			[CompilerGenerated]
			get
			{
				return ecRRAAeILGl;
			}
			[CompilerGenerated]
			set
			{
				ecRRAAeILGl = value;
			}
		}

		public string ErrorMessage
		{
			[CompilerGenerated]
			get
			{
				return AVrRAFvwRwu;
			}
			[CompilerGenerated]
			set
			{
				AVrRAFvwRwu = value;
			}
		}

		public ElementId HostId
		{
			[CompilerGenerated]
			get
			{
				return schRAYYEwf2;
			}
			[CompilerGenerated]
			set
			{
				schRAYYEwf2 = value;
			}
		}

		public ElementId BarTypeId
		{
			[CompilerGenerated]
			get
			{
				return dBFRAdlwVUM;
			}
			[CompilerGenerated]
			set
			{
				dBFRAdlwVUM = value;
			}
		}

		public ElementId ShortestBarId
		{
			[CompilerGenerated]
			get
			{
				return Qb5RApopUnA;
			}
			[CompilerGenerated]
			set
			{
				Qb5RApopUnA = value;
			}
		}

		public ElementId LongestBarId
		{
			[CompilerGenerated]
			get
			{
				return wMNRAtFNkoy;
			}
			[CompilerGenerated]
			set
			{
				wMNRAtFNkoy = value;
			}
		}

		public ElementId FirstBarId
		{
			[CompilerGenerated]
			get
			{
				return XAVRAz1YR5y;
			}
			[CompilerGenerated]
			set
			{
				XAVRAz1YR5y = value;
			}
		}

		public string HostName
		{
			[CompilerGenerated]
			get
			{
				return HOYRFVDZllV;
			}
			[CompilerGenerated]
			set
			{
				HOYRFVDZllV = value;
			}
		}

		public string BarTypeName
		{
			[CompilerGenerated]
			get
			{
				return ICuRFnk5w4G;
			}
			[CompilerGenerated]
			set
			{
				ICuRFnk5w4G = value;
			}
		}

		public XYZ Direction
		{
			[CompilerGenerated]
			get
			{
				return C6URFsADxBo;
			}
			[CompilerGenerated]
			set
			{
				C6URFsADxBo = value;
			}
		}

		public double MinSpacing
		{
			[CompilerGenerated]
			get
			{
				return ITdRFHb8F5S;
			}
			[CompilerGenerated]
			set
			{
				ITdRFHb8F5S = value;
			}
		}

		public double DistributionLength
		{
			[CompilerGenerated]
			get
			{
				return XNFRFUBQXCj;
			}
			[CompilerGenerated]
			set
			{
				XNFRFUBQXCj = value;
			}
		}

		public int RebarCount
		{
			[CompilerGenerated]
			get
			{
				return jKuRFLjxguY;
			}
			[CompilerGenerated]
			set
			{
				jKuRFLjxguY = value;
			}
		}

		public double ShortestBarLength
		{
			[CompilerGenerated]
			get
			{
				return ExERFCuLFBW;
			}
			[CompilerGenerated]
			set
			{
				ExERFCuLFBW = value;
			}
		}

		public double LongestBarLength
		{
			[CompilerGenerated]
			get
			{
				return SwbRFitcdfY;
			}
			[CompilerGenerated]
			set
			{
				SwbRFitcdfY = value;
			}
		}

		public XYZ Normal
		{
			[CompilerGenerated]
			get
			{
				return qcNRFeWU2SL;
			}
			[CompilerGenerated]
			set
			{
				qcNRFeWU2SL = value;
			}
		}

		public XYZ FirstBarPosition
		{
			[CompilerGenerated]
			get
			{
				return W5DRFlu9PKH;
			}
			[CompilerGenerated]
			set
			{
				W5DRFlu9PKH = value;
			}
		}

		public XYZ ShortestBarPosition
		{
			[CompilerGenerated]
			get
			{
				return f71RFM0MZ6I;
			}
			[CompilerGenerated]
			set
			{
				f71RFM0MZ6I = value;
			}
		}

		public XYZ LongestBarPosition
		{
			[CompilerGenerated]
			get
			{
				return mFqRF9GgNJy;
			}
			[CompilerGenerated]
			set
			{
				mFqRF9GgNJy = value;
			}
		}

		public List<double> AdjacentSpacings
		{
			[CompilerGenerated]
			get
			{
				return EvPRFx2Nh4K;
			}
			[CompilerGenerated]
			set
			{
				EvPRFx2Nh4K = value;
			}
		}

		internal static bool MkDr7Q2XWj4wHS1g0sOV()
		{
			return S8Xegu2XS9Jwtg0VET17 == null;
		}
	}

	private class uD4VIXRFmduQbEyrnNme
	{
		[CompilerGenerated]
		private ElementId uIiRFjUbgjJ;

		[CompilerGenerated]
		private XYZ icqRFNKmgne;

		[CompilerGenerated]
		private XYZ h0ARFcETjuR;

		[CompilerGenerated]
		private double iwRRFTGO4PV;

		private static object uJUlfW2X5GrWJ1WRJyCQ;

		public ElementId RebarId
		{
			[CompilerGenerated]
			get
			{
				return uIiRFjUbgjJ;
			}
			[CompilerGenerated]
			set
			{
				uIiRFjUbgjJ = value;
			}
		}

		public XYZ CenterPoint
		{
			[CompilerGenerated]
			get
			{
				return icqRFNKmgne;
			}
			[CompilerGenerated]
			set
			{
				icqRFNKmgne = value;
			}
		}

		public XYZ Direction
		{
			[CompilerGenerated]
			get
			{
				return h0ARFcETjuR;
			}
			[CompilerGenerated]
			set
			{
				h0ARFcETjuR = value;
			}
		}

		public double TotalLength
		{
			[CompilerGenerated]
			get
			{
				return iwRRFTGO4PV;
			}
			[CompilerGenerated]
			set
			{
				iwRRFTGO4PV = value;
			}
		}

		internal static bool phREdS2XukE0VjhKn8V6()
		{
			return uJUlfW2X5GrWJ1WRJyCQ == null;
		}
	}

	private readonly Document SU8eseorvnM;

	internal static object PyDFg2Qe4CornLcmHFBI;

	public ConvertToVaryingSetService(Document document_1)
	{
		SU8eseorvnM = document_1;
	}

	public D8xyJURAkj8DJOhFoAsv AamesU8CNl2(IList<Rebar> ilist_0)
	{
		D8xyJURAkj8DJOhFoAsv d8xyJURAkj8DJOhFoAsv = new D8xyJURAkj8DJOhFoAsv
		{
			IsValid = false
		};
		try
		{
			LogHelper.Log($"[ConvertToVaryingSet] ValidateSelection started with {ilist_0?.Count ?? 0} rebars");
			if (ilist_0 == null || ilist_0.Count < 2)
			{
				d8xyJURAkj8DJOhFoAsv.ErrorMessage = Strings.Common_Msg_SelectAtLeast2Rebar;
				return d8xyJURAkj8DJOhFoAsv;
			}
			ElementId hostId = ilist_0[0].GetHostId();
			if (hostId == null || hostId == ElementId.InvalidElementId)
			{
				d8xyJURAkj8DJOhFoAsv.ErrorMessage = "Thanh thép đầu tiên không có Host.";
				return d8xyJURAkj8DJOhFoAsv;
			}
			foreach (Rebar item in ilist_0)
			{
				ElementId hostId2 = item.GetHostId();
				if (hostId2 == null || !hostId2.Equals(hostId))
				{
					d8xyJURAkj8DJOhFoAsv.ErrorMessage = "Các thanh thép phải thuộc cùng một Host (sàn).";
					return d8xyJURAkj8DJOhFoAsv;
				}
			}
			d8xyJURAkj8DJOhFoAsv.HostId = hostId;
			Element element = SU8eseorvnM.GetElement(hostId);
			object obj;
			if (element != null)
			{
				obj = element.Name;
				if (obj != null)
				{
					goto IL_0125;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Unknown";
			goto IL_0125;
			IL_0125:
			d8xyJURAkj8DJOhFoAsv.HostName = (string)obj;
			LogHelper.Log("[ConvertToVaryingSet] Host: " + d8xyJURAkj8DJOhFoAsv.HostName);
			ElementId typeId = ilist_0[0].GetTypeId();
			if (typeId == null || typeId == ElementId.InvalidElementId)
			{
				d8xyJURAkj8DJOhFoAsv.ErrorMessage = "Thanh thép đầu tiên không có BarType.";
				return d8xyJURAkj8DJOhFoAsv;
			}
			foreach (Rebar item2 in ilist_0)
			{
				ElementId typeId2 = item2.GetTypeId();
				if (typeId2 == null || !typeId2.Equals(typeId))
				{
					d8xyJURAkj8DJOhFoAsv.ErrorMessage = "Các thanh thép phải cùng loại (BarType).";
					return d8xyJURAkj8DJOhFoAsv;
				}
			}
			d8xyJURAkj8DJOhFoAsv.BarTypeId = typeId;
			RebarBarType rebarBarType = SU8eseorvnM.GetElement(typeId) as RebarBarType;
			object obj2;
			if (rebarBarType != null)
			{
				obj2 = rebarBarType.Name;
				if (obj2 != null)
				{
					goto IL_020e;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "Unknown";
			goto IL_020e;
			IL_020e:
			d8xyJURAkj8DJOhFoAsv.BarTypeName = (string)obj2;
			LogHelper.Log("[ConvertToVaryingSet] BarType: " + d8xyJURAkj8DJOhFoAsv.BarTypeName);
			List<uD4VIXRFmduQbEyrnNme> list = new List<uD4VIXRFmduQbEyrnNme>();
			XYZ xYZ = null;
			foreach (Rebar item3 in ilist_0)
			{
				try
				{
					IList<Curve> centerlineCurves = item3.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
					if (centerlineCurves == null || centerlineCurves.Count == 0)
					{
						continue;
					}
					Curve curve = null;
					double num = 0.0;
					foreach (Curve item4 in centerlineCurves)
					{
						if (item4 != null && item4.Length > num)
						{
							num = item4.Length;
							curve = item4;
						}
					}
					if (curve == null || !(curve.Length >= 0.01))
					{
						continue;
					}
					XYZ endPoint = curve.GetEndPoint(0);
					XYZ endPoint2 = curve.GetEndPoint(1);
					XYZ xYZ2 = (endPoint2 - endPoint).Normalize();
					XYZ centerPoint = new XYZ((endPoint.X + endPoint2.X) / 2.0, (endPoint.Y + endPoint2.Y) / 2.0, (endPoint.Z + endPoint2.Z) / 2.0);
					if (xYZ != null)
					{
						if (!(Math.Abs(xYZ.DotProduct(xYZ2)) >= 0.99))
						{
							d8xyJURAkj8DJOhFoAsv.ErrorMessage = "Các thanh thép phải song song với nhau.";
							return d8xyJURAkj8DJOhFoAsv;
						}
					}
					else
					{
						xYZ = xYZ2;
					}
					double num2 = 0.0;
					foreach (Curve item5 in centerlineCurves)
					{
						if (item5 != null)
						{
							num2 += item5.Length;
						}
					}
					list.Add(new uD4VIXRFmduQbEyrnNme
					{
						RebarId = item3.Id,
						CenterPoint = centerPoint,
						Direction = xYZ2,
						TotalLength = num2
					});
				}
				catch (Exception ex)
				{
					LogHelper.Log($"[ConvertToVaryingSet] Error processing rebar {item3.Id}: {ex.Message}");
				}
			}
			if (list.Count >= 2)
			{
				d8xyJURAkj8DJOhFoAsv.Direction = xYZ;
				d8xyJURAkj8DJOhFoAsv.RebarCount = list.Count;
				LogHelper.Log($"[ConvertToVaryingSet] Analyzed {list.Count} bars, direction: ({xYZ.X:F3}, {xYZ.Y:F3})");
				XYZ cFmRFZEfr5f = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
				if (!(cFmRFZEfr5f.GetLength() >= 0.01))
				{
					cFmRFZEfr5f = new XYZ(1.0, 0.0, 0.0);
				}
				cFmRFZEfr5f = cFmRFZEfr5f.Normalize();
				list.Sort((uD4VIXRFmduQbEyrnNme a, uD4VIXRFmduQbEyrnNme b) => a.CenterPoint.DotProduct(cFmRFZEfr5f).CompareTo(b.CenterPoint.DotProduct(cFmRFZEfr5f)));
				for (int num3 = 0; num3 < list.Count - 1; num3++)
				{
					double num4 = list[num3].CenterPoint.DotProduct(cFmRFZEfr5f);
					double num5 = list[num3 + 1].CenterPoint.DotProduct(cFmRFZEfr5f);
					d8xyJURAkj8DJOhFoAsv.AdjacentSpacings.Add(Math.Abs(num5 - num4));
				}
				uD4VIXRFmduQbEyrnNme uD4VIXRFmduQbEyrnNme2 = list.OrderBy((uD4VIXRFmduQbEyrnNme b) => b.TotalLength).First();
				d8xyJURAkj8DJOhFoAsv.ShortestBarId = uD4VIXRFmduQbEyrnNme2.RebarId;
				d8xyJURAkj8DJOhFoAsv.ShortestBarLength = uD4VIXRFmduQbEyrnNme2.TotalLength;
				d8xyJURAkj8DJOhFoAsv.ShortestBarPosition = uD4VIXRFmduQbEyrnNme2.CenterPoint;
				LogHelper.Log($"[ConvertToVaryingSet] Shortest bar: {uD4VIXRFmduQbEyrnNme2.RebarId}, L={uD4VIXRFmduQbEyrnNme2.TotalLength.swCnd3aqcXu():F0}mm");
				uD4VIXRFmduQbEyrnNme uD4VIXRFmduQbEyrnNme3 = list.OrderByDescending((uD4VIXRFmduQbEyrnNme b) => b.TotalLength).First();
				d8xyJURAkj8DJOhFoAsv.LongestBarId = uD4VIXRFmduQbEyrnNme3.RebarId;
				d8xyJURAkj8DJOhFoAsv.LongestBarLength = uD4VIXRFmduQbEyrnNme3.TotalLength;
				d8xyJURAkj8DJOhFoAsv.LongestBarPosition = uD4VIXRFmduQbEyrnNme3.CenterPoint;
				LogHelper.Log($"[ConvertToVaryingSet] Longest bar: {uD4VIXRFmduQbEyrnNme3.RebarId}, L={uD4VIXRFmduQbEyrnNme3.TotalLength.swCnd3aqcXu():F0}mm");
				d8xyJURAkj8DJOhFoAsv.Normal = cFmRFZEfr5f;
				uD4VIXRFmduQbEyrnNme uD4VIXRFmduQbEyrnNme4 = list.First();
				uD4VIXRFmduQbEyrnNme uD4VIXRFmduQbEyrnNme5 = list.Last();
				d8xyJURAkj8DJOhFoAsv.FirstBarId = uD4VIXRFmduQbEyrnNme4.RebarId;
				d8xyJURAkj8DJOhFoAsv.FirstBarPosition = uD4VIXRFmduQbEyrnNme4.CenterPoint;
				d8xyJURAkj8DJOhFoAsv.DistributionLength = Math.Abs((uD4VIXRFmduQbEyrnNme5.CenterPoint - uD4VIXRFmduQbEyrnNme4.CenterPoint).DotProduct(cFmRFZEfr5f));
				LogHelper.Log($"[ConvertToVaryingSet] Distribution length: {d8xyJURAkj8DJOhFoAsv.DistributionLength.swCnd3aqcXu():F0}mm");
				LogHelper.Log($"[ConvertToVaryingSet] First bar pos: ({uD4VIXRFmduQbEyrnNme4.CenterPoint.X:F3}, {uD4VIXRFmduQbEyrnNme4.CenterPoint.Y:F3})");
				if (list.Count <= 1)
				{
					d8xyJURAkj8DJOhFoAsv.MinSpacing = 0.5;
				}
				else
				{
					d8xyJURAkj8DJOhFoAsv.MinSpacing = d8xyJURAkj8DJOhFoAsv.DistributionLength / (double)(list.Count - 1);
				}
				LogHelper.Log($"[ConvertToVaryingSet] Calculated spacing: {d8xyJURAkj8DJOhFoAsv.MinSpacing.swCnd3aqcXu():F0}mm");
				if (!(d8xyJURAkj8DJOhFoAsv.MinSpacing >= 0.05) || !(d8xyJURAkj8DJOhFoAsv.MinSpacing <= 10.0))
				{
					d8xyJURAkj8DJOhFoAsv.ErrorMessage = $"Khoảng cách tính được không hợp lệ ({d8xyJURAkj8DJOhFoAsv.MinSpacing.swCnd3aqcXu():F0}mm). Kiểm tra lại vị trí các thanh.";
					return d8xyJURAkj8DJOhFoAsv;
				}
				d8xyJURAkj8DJOhFoAsv.IsValid = true;
				return d8xyJURAkj8DJOhFoAsv;
			}
			d8xyJURAkj8DJOhFoAsv.ErrorMessage = "Không thể phân tích geometry của các thanh thép (cần ít nhất 2 thanh hợp lệ).";
			return d8xyJURAkj8DJOhFoAsv;
		}
		catch (Exception ex2)
		{
			LogHelper.Log("[ConvertToVaryingSet] ValidateSelection error: " + ex2.Message + "\n" + ex2.StackTrace);
			d8xyJURAkj8DJOhFoAsv.ErrorMessage = string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message);
			return d8xyJURAkj8DJOhFoAsv;
		}
	}

	public Rebar i04esLBTYib(D8xyJURAkj8DJOhFoAsv d8xyJURAkj8DJOhFoAsv_0, double double_0, bool bool_0 = true)
	{
		try
		{
			LogHelper.Log($"[ConvertToVaryingSet] CreateVaryingSet: spacing={double_0.swCnd3aqcXu():F0}mm, distLen={d8xyJURAkj8DJOhFoAsv_0.DistributionLength.swCnd3aqcXu():F0}mm, useShortestBar={bool_0}");
			if (d8xyJURAkj8DJOhFoAsv_0.HostId == null || d8xyJURAkj8DJOhFoAsv_0.BarTypeId == null)
			{
				LogHelper.Log("[ConvertToVaryingSet] Invalid validation data!");
				return null;
			}
			ElementId elementId = (bool_0 ? d8xyJURAkj8DJOhFoAsv_0.ShortestBarId : d8xyJURAkj8DJOhFoAsv_0.LongestBarId);
			XYZ xYZ = (bool_0 ? d8xyJURAkj8DJOhFoAsv_0.ShortestBarPosition : d8xyJURAkj8DJOhFoAsv_0.LongestBarPosition);
			if (!(elementId == null))
			{
				Element element = SU8eseorvnM.GetElement(d8xyJURAkj8DJOhFoAsv_0.HostId);
				RebarBarType rebarBarType = SU8eseorvnM.GetElement(d8xyJURAkj8DJOhFoAsv_0.BarTypeId) as RebarBarType;
				Rebar rebar = SU8eseorvnM.GetElement(elementId) as Rebar;
				if (element == null || rebarBarType == null || rebar == null)
				{
					LogHelper.Log("[ConvertToVaryingSet] Cannot retrieve elements from IDs");
					return null;
				}
				LogHelper.Log($"[ConvertToVaryingSet] Using template bar: {elementId} ({(bool_0 ? "shortest" : "longest")})");
				IList<Curve> centerlineCurves = rebar.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				if (centerlineCurves == null || centerlineCurves.Count == 0)
				{
					LogHelper.Log("[ConvertToVaryingSet] Cannot get curves from template bar");
					return null;
				}
				XYZ xYZ2 = XYZ.Zero;
				if (d8xyJURAkj8DJOhFoAsv_0.FirstBarPosition != null && xYZ != null)
				{
					xYZ2 = d8xyJURAkj8DJOhFoAsv_0.FirstBarPosition - xYZ;
					LogHelper.Log($"[ConvertToVaryingSet] Offset to first bar: ({xYZ2.X.swCnd3aqcXu():F0}, {xYZ2.Y.swCnd3aqcXu():F0}, {xYZ2.Z.swCnd3aqcXu():F0})mm");
				}
				List<Curve> list = new List<Curve>();
				Transform transform = Transform.CreateTranslation(xYZ2);
				foreach (Curve item2 in centerlineCurves)
				{
					if (item2 != null)
					{
						Curve item = item2.CreateTransformed(transform);
						list.Add(item);
					}
				}
				RebarHookType startHook = null;
				RebarHookType endHook = null;
				try
				{
					ElementId hookTypeId = rebar.GetHookTypeId(0);
					ElementId hookTypeId2 = rebar.GetHookTypeId(1);
					if (hookTypeId != null && hookTypeId != ElementId.InvalidElementId)
					{
						startHook = SU8eseorvnM.GetElement(hookTypeId) as RebarHookType;
					}
					if (hookTypeId2 != null && hookTypeId2 != ElementId.InvalidElementId)
					{
						endHook = SU8eseorvnM.GetElement(hookTypeId2) as RebarHookType;
					}
				}
				catch
				{
				}
				LogHelper.Log($"[ConvertToVaryingSet] Creating rebar with {list.Count} curves at first bar position");
				Rebar rebar2 = RebarApiCompat.CreateFromCurves(SU8eseorvnM, RebarStyle.Standard, rebarBarType, startHook, endHook, element, d8xyJURAkj8DJOhFoAsv_0.Normal, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar2 != null)
				{
					LogHelper.Log($"[ConvertToVaryingSet] Rebar created: {rebar2.Id}");
					RebarShapeDrivenAccessor shapeDrivenAccessor = rebar2.GetShapeDrivenAccessor();
					if (shapeDrivenAccessor != null)
					{
						shapeDrivenAccessor.SetLayoutAsMaximumSpacing(double_0, d8xyJURAkj8DJOhFoAsv_0.DistributionLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						LogHelper.Log("[ConvertToVaryingSet] SetLayoutAsMaximumSpacing applied");
					}
					else
					{
						LogHelper.Log("[ConvertToVaryingSet] GetShapeDrivenAccessor returned null!");
					}
					zj0esiUdyJb(rebar, rebar2);
				}
				else
				{
					LogHelper.Log("[ConvertToVaryingSet] Rebar.CreateFromCurves returned null!");
				}
				return rebar2;
			}
			LogHelper.Log("[ConvertToVaryingSet] Template bar ID is null!");
			return null;
		}
		catch (Exception ex)
		{
			LogHelper.Log("[ConvertToVaryingSet] CreateVaryingSet error: " + ex.Message + "\n" + ex.StackTrace);
			return null;
		}
	}

	public int xdsesC4hVmX(IList<Rebar> ilist_0)
	{
		int num = 0;
		foreach (Rebar item in ilist_0)
		{
			try
			{
				if (item != null && item.IsValidObject)
				{
					SU8eseorvnM.Delete(item.Id);
					num++;
				}
			}
			catch (Exception ex)
			{
				LogHelper.Log($"[ConvertToVaryingSet] Error deleting rebar {item?.Id}: {ex.Message}");
			}
		}
		LogHelper.Log($"[ConvertToVaryingSet] Deleted {num} rebars");
		return num;
	}

	private void zj0esiUdyJb(Rebar rebar_0, Rebar rebar_1)
	{
		if (rebar_0 == null || rebar_1 == null)
		{
			return;
		}
		try
		{
			BuiltInParameter[] array = new BuiltInParameter[3]
			{
				BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS,
				BuiltInParameter.DOOR_NUMBER,
				BuiltInParameter.NUMBER_PARTITION_PARAM
			};
			foreach (BuiltInParameter parameterId in array)
			{
				try
				{
					Parameter parameter = ((Element)rebar_0).get_Parameter(parameterId);
					Parameter parameter2 = ((Element)rebar_1).get_Parameter(parameterId);
					if (parameter == null || parameter2 == null || parameter2.IsReadOnly || !parameter.HasValue)
					{
						continue;
					}
					switch (parameter.StorageType)
					{
					case StorageType.ElementId:
						parameter2.Set(parameter.AsElementId());
						break;
					case StorageType.Integer:
						parameter2.Set(parameter.AsInteger());
						break;
					case StorageType.Double:
						parameter2.Set(parameter.AsDouble());
						break;
					case StorageType.String:
					{
						string value = parameter.AsString();
						if (!string.IsNullOrEmpty(value))
						{
							parameter2.Set(value);
						}
						break;
					}
					}
				}
				catch
				{
				}
			}
			string[] array2 = new string[4] { "Partition", "Zone", "RebarGroup", "Layer" };
			foreach (string name in array2)
			{
				try
				{
					Parameter parameter3 = rebar_0.LookupParameter(name);
					Parameter parameter4 = rebar_1.LookupParameter(name);
					if (parameter3 == null || parameter4 == null || parameter4.IsReadOnly || !parameter3.HasValue)
					{
						continue;
					}
					switch (parameter3.StorageType)
					{
					case StorageType.ElementId:
						parameter4.Set(parameter3.AsElementId());
						break;
					case StorageType.Integer:
						parameter4.Set(parameter3.AsInteger());
						break;
					case StorageType.Double:
						parameter4.Set(parameter3.AsDouble());
						break;
					case StorageType.String:
					{
						string value2 = parameter3.AsString();
						if (!string.IsNullOrEmpty(value2))
						{
							parameter4.Set(value2);
						}
						break;
					}
					}
				}
				catch
				{
				}
			}
			LogHelper.Log("[ConvertToVaryingSet] Parameters copied from source rebar");
		}
		catch (Exception ex)
		{
			LogHelper.Log("[ConvertToVaryingSet] Error copying parameters: " + ex.Message);
		}
	}

	internal static bool JRsgS0QeoaYNcISIGt6f()
	{
		return PyDFg2Qe4CornLcmHFBI == null;
	}
}
