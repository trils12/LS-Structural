using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Models;
using HtStructural.Addin.Windows;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Slab.Main;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class SlabRebarPresentationHelper
{
	private enum PresentationLayer
	{
		None,
		Bottom,
		Top,
		Hat
	}

	private sealed class GdI51rRkHHwUBQQD5y2i
	{
		[CompilerGenerated]
		private XYZ phERkUVk0ej;

		[CompilerGenerated]
		private XYZ u3VRkLwjNLa;

		[CompilerGenerated]
		private XYZ Vg2RkCnIq8s;

		[CompilerGenerated]
		private XYZ CETRki9C6Dl;

		[CompilerGenerated]
		private XYZ qy4RkekejkL;

		[CompilerGenerated]
		private XYZ uL4Rklr8H0t;

		[CompilerGenerated]
		private double McSRkMJtQrX;

		[CompilerGenerated]
		private double CtwRk9NuQ5r;

		[CompilerGenerated]
		private double DJHRkx6EYdS;

		[CompilerGenerated]
		private double S0YRkmxZSOD;

		[CompilerGenerated]
		private bool W7NRkjTG8dy;

		[CompilerGenerated]
		private bool UqLRkNmsEZT;

		[CompilerGenerated]
		private double Q34Rkcsq6uU;

		[CompilerGenerated]
		private bool MjRRkTBncXo;

		[CompilerGenerated]
		private List<XYZ> uYsRk3a0I69 = new List<XYZ>();

		[CompilerGenerated]
		private List<XYZ> tJcRkZcEaIh = new List<XYZ>();

		internal static object w4584x26W6Ci5KGCKGF7;

		public XYZ Center
		{
			[CompilerGenerated]
			get
			{
				return phERkUVk0ej;
			}
			[CompilerGenerated]
			set
			{
				phERkUVk0ej = value;
			}
		}

		public XYZ SpreadRegionCenter
		{
			[CompilerGenerated]
			get
			{
				return u3VRkLwjNLa;
			}
			[CompilerGenerated]
			set
			{
				u3VRkLwjNLa = value;
			}
		}

		public XYZ StartPoint
		{
			[CompilerGenerated]
			get
			{
				return Vg2RkCnIq8s;
			}
			[CompilerGenerated]
			set
			{
				Vg2RkCnIq8s = value;
			}
		}

		public XYZ EndPoint
		{
			[CompilerGenerated]
			get
			{
				return CETRki9C6Dl;
			}
			[CompilerGenerated]
			set
			{
				CETRki9C6Dl = value;
			}
		}

		public XYZ BarDirection
		{
			[CompilerGenerated]
			get
			{
				return qy4RkekejkL;
			}
			[CompilerGenerated]
			set
			{
				qy4RkekejkL = value;
			}
		}

		public XYZ DistributionDirection
		{
			[CompilerGenerated]
			get
			{
				return uL4Rklr8H0t;
			}
			[CompilerGenerated]
			set
			{
				uL4Rklr8H0t = value;
			}
		}

		public double HalfBarLength
		{
			[CompilerGenerated]
			get
			{
				return McSRkMJtQrX;
			}
			[CompilerGenerated]
			set
			{
				McSRkMJtQrX = value;
			}
		}

		public double LengthToStart
		{
			[CompilerGenerated]
			get
			{
				return CtwRk9NuQ5r;
			}
			[CompilerGenerated]
			set
			{
				CtwRk9NuQ5r = value;
			}
		}

		public double LengthToEnd
		{
			[CompilerGenerated]
			get
			{
				return DJHRkx6EYdS;
			}
			[CompilerGenerated]
			set
			{
				DJHRkx6EYdS = value;
			}
		}

		public double DistributionLength
		{
			[CompilerGenerated]
			get
			{
				return S0YRkmxZSOD;
			}
			[CompilerGenerated]
			set
			{
				S0YRkmxZSOD = value;
			}
		}

		public bool HasDrawnHook
		{
			[CompilerGenerated]
			get
			{
				return W7NRkjTG8dy;
			}
			[CompilerGenerated]
			set
			{
				W7NRkjTG8dy = value;
			}
		}

		public bool HasRebarHook
		{
			[CompilerGenerated]
			get
			{
				return UqLRkNmsEZT;
			}
			[CompilerGenerated]
			set
			{
				UqLRkNmsEZT = value;
			}
		}

		public double HookAngleDeg
		{
			[CompilerGenerated]
			get
			{
				return Q34Rkcsq6uU;
			}
			[CompilerGenerated]
			set
			{
				Q34Rkcsq6uU = value;
			}
		}

		public bool HasEndLeg
		{
			[CompilerGenerated]
			get
			{
				return MjRRkTBncXo;
			}
			[CompilerGenerated]
			set
			{
				MjRRkTBncXo = value;
			}
		}

		public List<XYZ> StartTerminalPoints
		{
			[CompilerGenerated]
			get
			{
				return uYsRk3a0I69;
			}
			[CompilerGenerated]
			set
			{
				uYsRk3a0I69 = value;
			}
		}

		public List<XYZ> EndTerminalPoints
		{
			[CompilerGenerated]
			get
			{
				return tJcRkZcEaIh;
			}
			[CompilerGenerated]
			set
			{
				tJcRkZcEaIh = value;
			}
		}

		internal static bool hHwTbH268VXuLWFoaYgJ()
		{
			return w4584x26W6Ci5KGCKGF7 == null;
		}
	}

	private sealed class Tp9bGARkPPLpSEMLfhsK
	{
		[CompilerGenerated]
		private double UggRkRFRPNv;

		[CompilerGenerated]
		private double E0qRkJnvY19;

		[CompilerGenerated]
		private double irHRkDVsnFY;

		[CompilerGenerated]
		private double TvvRkbnaxey;

		[CompilerGenerated]
		private double uqaRkvSOahK;

		[CompilerGenerated]
		private Reference TIERkBKkduU;

		internal static object VTfbD126uscsGXWAcEis;

		public double NormalU
		{
			[CompilerGenerated]
			get
			{
				return UggRkRFRPNv;
			}
			[CompilerGenerated]
			set
			{
				UggRkRFRPNv = value;
			}
		}

		public double NormalV
		{
			[CompilerGenerated]
			get
			{
				return E0qRkJnvY19;
			}
			[CompilerGenerated]
			set
			{
				E0qRkJnvY19 = value;
			}
		}

		public double PlaneOffset
		{
			[CompilerGenerated]
			get
			{
				return irHRkDVsnFY;
			}
			[CompilerGenerated]
			set
			{
				irHRkDVsnFY = value;
			}
		}

		public double MinAlong
		{
			[CompilerGenerated]
			get
			{
				return TvvRkbnaxey;
			}
			[CompilerGenerated]
			set
			{
				TvvRkbnaxey = value;
			}
		}

		public double MaxAlong
		{
			[CompilerGenerated]
			get
			{
				return uqaRkvSOahK;
			}
			[CompilerGenerated]
			set
			{
				uqaRkvSOahK = value;
			}
		}

		public Reference FaceReference
		{
			[CompilerGenerated]
			get
			{
				return TIERkBKkduU;
			}
			[CompilerGenerated]
			set
			{
				TIERkBKkduU = value;
			}
		}

		internal static bool OD45mR2618FB9YWfJttV()
		{
			return VTfbD126uscsGXWAcEis == null;
		}
	}

	private sealed class IYmudrRkG6UFYeQoFjx6
	{
		[CompilerGenerated]
		private double TfCRkhVHZx9;

		[CompilerGenerated]
		private double PnlRkw67xio;

		[CompilerGenerated]
		private Reference QOWRkQY9gya;

		[CompilerGenerated]
		private ElementId vIWRk6PPJI4;

		internal static object Ra6jSu26OYrtPhlTgpQT;

		public double Distance
		{
			[CompilerGenerated]
			get
			{
				return TfCRkhVHZx9;
			}
			[CompilerGenerated]
			set
			{
				TfCRkhVHZx9 = value;
			}
		}

		public double Perpendicularity
		{
			[CompilerGenerated]
			get
			{
				return PnlRkw67xio;
			}
			[CompilerGenerated]
			set
			{
				PnlRkw67xio = value;
			}
		}

		public Reference FaceReference
		{
			[CompilerGenerated]
			get
			{
				return QOWRkQY9gya;
			}
			[CompilerGenerated]
			set
			{
				QOWRkQY9gya = value;
			}
		}

		public ElementId FramingId
		{
			[CompilerGenerated]
			get
			{
				return vIWRk6PPJI4;
			}
			[CompilerGenerated]
			set
			{
				vIWRk6PPJI4 = value;
			}
		}

		internal static bool pE4XEU26qTFfxpCv2AM5()
		{
			return Ra6jSu26OYrtPhlTgpQT == null;
		}
	}

	private sealed class bBiERWRkrQjIYAIbxvmq : IEqualityComparer<ElementId>
	{
		internal static object KIFBNO26alO2a0bW73QS;

		public bool Equals(ElementId x, ElementId y)
		{
			if ((object)x != y)
			{
				if (x == null || y == null)
				{
					return false;
				}
				return x.bqynAg4Pog4() == y.bqynAg4Pog4();
			}
			return true;
		}

		public int GetHashCode(ElementId obj)
		{
			if (obj == null)
			{
				return 0;
			}
			return obj.bqynAg4Pog4().GetHashCode();
		}

		internal static bool JpqVtJ26KZCrijDGwFrw()
		{
			return KIFBNO26alO2a0bW73QS == null;
		}
	}

	private static readonly Dictionary<long, List<Tp9bGARkPPLpSEMLfhsK>> YgDizEuGbXS;

	private static readonly Dictionary<long, BoundingBoxXYZ> yJGiz4qi8xm;

	private static object OsCtSeQeis3SEtCjrv4A;

	public static IList<Element> oAfitpc4GW9(Document document_0)
	{
		if (document_0 != null)
		{
			Type type = WhNitzt1qRC("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
			if (!(type == null))
			{
				try
				{
					return (from item in new FilteredElementCollector(document_0).OfClass(type).ToElements()
						orderby item.Name
						select item).ToList();
				}
				catch (Exception ex)
				{
					LogHelper.Log("[SLAB-BD] Khong doc duoc Bending Detail Types: " + ex.Message);
					return new List<Element>();
				}
			}
			return new List<Element>();
		}
		return new List<Element>();
	}

	public static SlabPresentationResult Create(Document doc, object targetView, IEnumerable<ElementId> rebarIds, RebarInfoSettings infoSettings, FloorRebarSettings configuredSettings = null, SlabDrawingMode drawingMode = SlabDrawingMode.Bottom, IReadOnlyDictionary<long, SlabLineSegment> nominalHatGeometry = null)
	{
		SlabPresentationResult slabPresentationResult2 = new SlabPresentationResult();
		if (doc == null || targetView == null || rebarIds == null)
		{
			return slabPresentationResult2;
		}
		if (!(targetView is ViewPlan) || ((View)targetView).IsTemplate)
		{
			slabPresentationResult2.Warning = "Trình bày 2D chỉ được đặt trên mặt bằng Revit hiện hành.";
			return slabPresentationResult2;
		}
		if (((Element)targetView).Id.bqynAg4Pog4() == doc.ActiveView.Id.bqynAg4Pog4())
		{
			FloorRebarSettings floorRebarSettings = configuredSettings ?? FloorRebarSettings.Load();
			bool useBendingDetail2D = floorRebarSettings.UseBendingDetail2D;
			List<FamilySymbol> ilist_ = new FilteredElementCollector(doc).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents).Cast<FamilySymbol>()
				.ToList();
			List<FamilySymbol> ilist_2 = new FilteredElementCollector(doc).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags).Cast<FamilySymbol>()
				.ToList();
			FamilySymbol familySymbol = TH0iz83CnVP(ilist_, floorRebarSettings.SlabTopFamilyName, "LopTren");
			FamilySymbol familySymbol2 = TH0iz83CnVP(ilist_, floorRebarSettings.SlabHatFamilyName, "LopTren");
			FamilySymbol familySymbol3 = TH0iz83CnVP(ilist_, floorRebarSettings.Slab2LayerFamilyName, "2Lop");
			FamilySymbol familySymbol4 = GrIiz5OewB5(ilist_2, floorRebarSettings.SlabRebarTagTypeName, floorRebarSettings.SlabRebarTagFamilyName);
			FamilySymbol familySymbol5 = ((!useBendingDetail2D) ? null : TH0iz83CnVP(ilist_, floorRebarSettings.SpreadRegionFamilyName, "HT_ThepSan_RaiThep"));
			Element element = ((!useBendingDetail2D) ? null : akcizVItSvM(doc, floorRebarSettings.BendingDetailTypeName));
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			bool flag7 = false;
			bool flag8 = false;
			bool flag9 = false;
			DimensionType dimensionType_ = UyOizXaS08n(doc, floorRebarSettings.HatDimensionTypeName);
			List<Element> ilist_3 = null;
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.Ordinal);
			if (drawingMode == SlabDrawingMode.HatWithDistribution && floorRebarSettings.IsAutoDimL4Zones)
			{
				GJ9iz2rcAbH(doc, (Element)targetView);
				ilist_3 = odcizNer6gX(doc, (Element)targetView);
			}
			foreach (ElementId item3 in rebarIds.Distinct(new bBiERWRkrQjIYAIbxvmq()))
			{
				if (!(doc.GetElement(item3) is Rebar { IsValidObject: not false } rebar))
				{
					slabPresentationResult2.SkippedRebarCount++;
					continue;
				}
				PresentationLayer presentationLayer = PJDizl51n4j(rebar, infoSettings);
				if (presentationLayer == PresentationLayer.None || !mJgizMiT6o8(presentationLayer, drawingMode))
				{
					slabPresentationResult2.SkippedRebarCount++;
					continue;
				}
				GdI51rRkHHwUBQQD5y2i gdI51rRkHHwUBQQD5y2i;
				FamilyInstance familyInstance;
				Element element2;
				int num;
				string text;
				if (!nlVizeKxNC1(rebar))
				{
					gdI51rRkHHwUBQQD5y2i = C9gizxFrOIo(rebar, (View)targetView);
					if (gdI51rRkHHwUBQQD5y2i != null)
					{
						if (presentationLayer == PresentationLayer.Hat && nominalHatGeometry != null && nominalHatGeometry.TryGetValue(rebar.Id.bqynAg4Pog4(), out var value))
						{
							SYoizjc9yyj(gdI51rRkHHwUBQQD5y2i, value, (View)targetView);
						}
						string item = qPKiz02D7OL(presentationLayer, gdI51rRkHHwUBQQD5y2i);
						if (hashSet.Add(item))
						{
							familyInstance = null;
							if (!useBendingDetail2D)
							{
								FamilySymbol familySymbol6 = null;
								if (drawingMode != SlabDrawingMode.TwoLayers || presentationLayer != PresentationLayer.Bottom)
								{
									if (drawingMode != SlabDrawingMode.TwoLayers || presentationLayer != PresentationLayer.Top)
									{
										if (presentationLayer != PresentationLayer.Bottom)
										{
											if (presentationLayer != PresentationLayer.Top)
											{
												if (presentationLayer == PresentationLayer.Hat)
												{
													familySymbol6 = familySymbol2;
													flag3 |= familySymbol6 == null;
												}
											}
											else
											{
												familySymbol6 = familySymbol;
												flag2 |= familySymbol6 == null;
											}
										}
										else
										{
											familySymbol6 = vUHizSG71Gw(ilist_, floorRebarSettings.SlabBottomFamilyName, gdI51rRkHHwUBQQD5y2i);
											flag |= familySymbol6 == null;
										}
									}
									else
									{
										familySymbol6 = familySymbol3;
										flag4 |= familySymbol6 == null;
									}
								}
								else
								{
									familySymbol6 = null;
								}
								if (familySymbol6 != null)
								{
									try
									{
										familyInstance = FloorRebarCreator.hH8iztCvMFM(doc, familySymbol6, rebar, gdI51rRkHHwUBQQD5y2i.Center, gdI51rRkHHwUBQQD5y2i.BarDirection, gdI51rRkHHwUBQQD5y2i.DistributionDirection, gdI51rRkHHwUBQQD5y2i.HalfBarLength, gdI51rRkHHwUBQQD5y2i.HalfBarLength, gdI51rRkHHwUBQQD5y2i.DistributionLength);
										if (familyInstance != null)
										{
											slabPresentationResult2.DetailItemCount++;
										}
									}
									catch (Exception ex)
									{
										flag6 = true;
										LogHelper.Log("Slab 2D detail item skipped: " + ex.Message);
									}
								}
								goto IL_0297;
							}
							element2 = null;
							if (element != null)
							{
								XYZ xYZ = FcIizCfdhdr((View)targetView, gdI51rRkHHwUBQQD5y2i.BarDirection, drawingMode, presentationLayer, floorRebarSettings.BendingDetailTwoLayerSpacing);
								try
								{
									Element element3 = Rtsizn4h4ei(doc, (Element)targetView, rebar, element, gdI51rRkHHwUBQQD5y2i.Center + xYZ);
									if (element3 == null)
									{
										flag8 = true;
									}
									else
									{
										element2 = element3;
										jTFizH3gCKL(doc, (View)targetView, element3, presentationLayer, floorRebarSettings);
										slabPresentationResult2.BendingDetailCount++;
									}
								}
								catch (Exception ex2)
								{
									flag8 = true;
									LogHelper.Log($"[SLAB-BD] Bo qua Rebar {rebar.Id}: {ex2.Message}");
								}
							}
							else
							{
								flag7 = true;
							}
							if (drawingMode != SlabDrawingMode.TwoLayers)
							{
								num = 1;
							}
							else
							{
								num = ((presentationLayer == PresentationLayer.Top) ? 1 : 0);
								if (num == 0)
								{
									text = string.Empty;
									goto IL_0494;
								}
							}
							text = Fk8izi5uf8b(gdI51rRkHHwUBQQD5y2i);
							goto IL_0494;
						}
						slabPresentationResult2.SkippedRebarCount++;
						continue;
					}
					slabPresentationResult2.SkippedRebarCount++;
					continue;
				}
				slabPresentationResult2.SkippedSingleRebarCount++;
				continue;
				IL_0494:
				string item2 = text;
				if (num != 0 && hashSet2.Add(item2))
				{
					if (familySymbol5 != null)
					{
						try
						{
							XYZ xYZ2 = FcIizCfdhdr((View)targetView, gdI51rRkHHwUBQQD5y2i.BarDirection, drawingMode, presentationLayer, floorRebarSettings.BendingDetailTwoLayerSpacing);
							XYZ xyz_ = gdI51rRkHHwUBQQD5y2i.SpreadRegionCenter + xYZ2;
							double double_ = gdI51rRkHHwUBQQD5y2i.LengthToStart;
							double double_2 = gdI51rRkHHwUBQQD5y2i.LengthToEnd;
							if (element2 != null)
							{
								doc.Regenerate();
								if (t2NizspJQVT(element2, (View)targetView, gdI51rRkHHwUBQQD5y2i.BarDirection, out var xyz_2, out var xyz_3))
								{
									xyz_ = (xyz_2 + xyz_3) * 0.5;
									double num2 = xyz_2.DistanceTo(xyz_3);
									double_ = num2 * 0.5;
									double_2 = num2 * 0.5;
								}
							}
							if (FloorRebarCreator.hH8iztCvMFM(doc, familySymbol5, rebar, xyz_, gdI51rRkHHwUBQQD5y2i.BarDirection, gdI51rRkHHwUBQQD5y2i.DistributionDirection, double_, double_2, gdI51rRkHHwUBQQD5y2i.DistributionLength) == null)
							{
								flag6 = true;
							}
							else
							{
								slabPresentationResult2.SpreadRegionCount++;
							}
						}
						catch (Exception ex3)
						{
							flag6 = true;
							LogHelper.Log($"[SLAB-RAI] Bo qua Rebar {rebar.Id}: {ex3.Message}");
						}
					}
					else
					{
						flag9 = true;
					}
				}
				goto IL_0297;
				IL_0297:
				if (presentationLayer == PresentationLayer.Hat && floorRebarSettings.IsAutoDimL4Zones && (useBendingDetail2D || familyInstance != null))
				{
					doc.Regenerate();
					slabPresentationResult2.DimensionCount += oKOizc5rcim(doc, (View)targetView, familyInstance, gdI51rRkHHwUBQQD5y2i, ilist_3, floorRebarSettings.DraftDimOffset, dimensionType_);
				}
				if (!floorRebarSettings.IsAutoTag)
				{
					continue;
				}
				if (familySymbol4 != null)
				{
					int int_ = ((drawingMode == SlabDrawingMode.TwoLayers) ? 3 : ((presentationLayer != PresentationLayer.Bottom) ? ((presentationLayer == PresentationLayer.Top) ? 1 : 2) : 0));
					double double_3 = dCPiz7n3gno(floorRebarSettings, int_);
					double num3 = qHiizOWC4ta(floorRebarSettings, int_);
					if (drawingMode == SlabDrawingMode.TwoLayers)
					{
						double num4 = floorRebarSettings.TagDistance2Layer_3 ?? floorRebarSettings.TagDistance2Layer;
						num3 += ((presentationLayer != PresentationLayer.Top) ? ((0.0 - num4) / 2.0) : (num4 / 2.0));
					}
					try
					{
						XYZ xyz_4 = pWdittYMpUW((View)targetView, gdI51rRkHHwUBQQD5y2i.BarDirection, gdI51rRkHHwUBQQD5y2i.DistributionDirection);
						if (FloorRebarCreator.RZIizzmMxQv(doc, rebar, gdI51rRkHHwUBQQD5y2i.Center, gdI51rRkHHwUBQQD5y2i.BarDirection, xyz_4, familySymbol4, double_3, num3, bool_0: false) != null)
						{
							slabPresentationResult2.TagCount++;
						}
					}
					catch (Exception ex4)
					{
						flag6 = true;
						LogHelper.Log("Slab 2D rebar tag skipped: " + ex4.Message);
					}
				}
				else
				{
					flag5 = true;
				}
			}
			List<string> list = new List<string>();
			if (flag)
			{
				list.Add("thiếu family Detail Item thép lớp dưới");
			}
			if (flag2)
			{
				list.Add("thiếu family Detail Item thép lớp trên");
			}
			if (flag3)
			{
				list.Add("thiếu family Detail Item thép mũ");
			}
			if (flag4)
			{
				list.Add("thiếu family Detail Item thép 2 lớp");
			}
			if (flag5)
			{
				list.Add("thiếu Rebar Tag Type");
			}
			if (flag7)
			{
				list.Add("thiếu Bending Detail Type");
			}
			if (flag8)
			{
				list.Add("một số Bending Detail không tạo được");
			}
			if (flag9)
			{
				list.Add("thiếu family HT_ThepSan_RaiThep");
			}
			if (flag6)
			{
				list.Add("một số đối tượng không đặt được trong view hiện hành");
			}
			if (list.Count > 0)
			{
				slabPresentationResult2.Warning = "Chưa trình bày đủ 2D vì " + string.Join(", ", list) + ".";
			}
			LogHelper.fNHndsZyglE();
			return slabPresentationResult2;
		}
		slabPresentationResult2.Warning = "Mặt bằng đích phải là view Revit đang hoạt động.";
		return slabPresentationResult2;
	}

	private static XYZ pWdittYMpUW(View view_0, XYZ xyz_0, object object_1)
	{
		if (view_0 == null || xyz_0 == null)
		{
			return (XYZ)object_1;
		}
		XYZ xYZ = view_0.ViewDirection.Normalize();
		XYZ xYZ2 = xyz_0 - xYZ * xyz_0.DotProduct(xYZ);
		if (xYZ2.GetLength() < 1E-06)
		{
			return (XYZ)object_1;
		}
		XYZ xYZ3 = view_0.RightDirection.Normalize();
		XYZ source = view_0.UpDirection.Normalize();
		XYZ xYZ4 = xYZ2.Normalize();
		if (!(Math.Abs(xYZ4.DotProduct(source)) >= Math.Abs(xYZ4.DotProduct(xYZ3))))
		{
			return (XYZ)object_1;
		}
		return -xYZ3;
	}

	private static Type WhNitzt1qRC(string string_0)
	{
		Type type = typeof(Rebar).Assembly.GetType(string_0, throwOnError: false);
		if (!(type != null))
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				try
				{
					type = assembly.GetType(string_0, throwOnError: false);
					if (type != null)
					{
						return type;
					}
				}
				catch
				{
				}
			}
			return null;
		}
		return type;
	}

	private static Element akcizVItSvM(Document document_0, string string_0)
	{
		IList<Element> source = oAfitpc4GW9(document_0);
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Element element = source.FirstOrDefault((Element item) => string.Equals(item.Name, string_0, StringComparison.OrdinalIgnoreCase));
			if (element != null)
			{
				return element;
			}
		}
		return source.FirstOrDefault();
	}

	private static Element Rtsizn4h4ei(object object_1, Element element_0, object object_2, object object_3, XYZ xyz_0)
	{
		if (object_1 == null || element_0 == null || object_2 == null || object_3 == null)
		{
			return null;
		}
		MethodInfo methodInfo = WhNitzt1qRC("Autodesk.Revit.DB.Structure.RebarBendingDetail")?.GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo method) => method.Name == "Create" && method.GetParameters().Length == 7);
		if (!(methodInfo == null))
		{
			int num = 0;
			try
			{
				if (((Rebar)object_2).NumberOfBarPositions > 1)
				{
					num = ((Rebar)object_2).NumberOfBarPositions / 2;
				}
			}
			catch
			{
				num = 0;
			}
			XYZ xYZ = Aw2izLe4eqo(xyz_0, (View)element_0);
			return methodInfo.Invoke(null, new object[7]
			{
				object_1,
				element_0.Id,
				((Element)object_2).Id,
				num,
				object_3,
				xYZ,
				0.0
			}) as Element;
		}
		return null;
	}

	private static bool t2NizspJQVT(Element element_0, View view_0, XYZ xyz_0, out XYZ xyz_1, out XYZ xyz_2)
	{
		xyz_1 = null;
		xyz_2 = null;
		if (element_0 == null || view_0 == null || xyz_0 == null)
		{
			return false;
		}
		try
		{
			Options options = new Options
			{
				View = view_0,
				IncludeNonVisibleObjects = false,
				ComputeReferences = false
			};
			GeometryElement object_ = element_0.get_Geometry(options);
			List<Curve> list = new List<Curve>();
			BoUiz3VCd6o(object_, list);
			XYZ xYZ = view_0.ViewDirection.Normalize();
			XYZ xYZ2 = xyz_0 - xYZ * xyz_0.DotProduct(xYZ);
			if (xYZ2.GetLength() >= 1E-06)
			{
				xYZ2 = xYZ2.Normalize();
				double num = 0.0;
				foreach (Curve item in list)
				{
					XYZ xYZ3 = Aw2izLe4eqo(item.GetEndPoint(0), view_0);
					XYZ xYZ4 = Aw2izLe4eqo(item.GetEndPoint(1), view_0);
					XYZ xYZ5 = xYZ4 - xYZ3;
					double length = xYZ5.GetLength();
					if (!(length < 1E-06) && !(Math.Abs(xYZ5.Normalize().DotProduct(xYZ2)) < 0.985) && !(length <= num))
					{
						if (!(xYZ5.DotProduct(xYZ2) >= 0.0))
						{
							XYZ xYZ6 = xYZ3;
							xYZ3 = xYZ4;
							xYZ4 = xYZ6;
						}
						num = length;
						xyz_1 = xYZ3;
						xyz_2 = xYZ4;
					}
				}
				if (xyz_1 == null || xyz_2 == null)
				{
					return false;
				}
				LogHelper.Log($"[SLAB-RAI-BD] BendingDetail={element_0.Id}, longest={num.swCnd3aqcXu():F0}mm, center=({((xyz_1.X + xyz_2.X) * 0.5).swCnd3aqcXu():F0},{((xyz_1.Y + xyz_2.Y) * 0.5).swCnd3aqcXu():F0}).");
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			LogHelper.Log("[SLAB-RAI-BD] Khong doc duoc geometry Bending Detail: " + ex.Message);
			return false;
		}
	}

	private static void jTFizH3gCKL(Document document_0, View view_0, Element element_0, PresentationLayer presentationLayer_0, FloorRebarSettings floorRebarSettings_0)
	{
		if (document_0 != null && view_0 != null && element_0 != null && floorRebarSettings_0 != null && floorRebarSettings_0.OverrideBendingDetailGraphics)
		{
			string string_;
			if (presentationLayer_0 == PresentationLayer.Top)
			{
				string_ = floorRebarSettings_0.BendingDetailTopColor;
			}
			else
			{
				string_ = ((presentationLayer_0 == PresentationLayer.Hat) ? floorRebarSettings_0.BendingDetailHatColor : floorRebarSettings_0.BendingDetailBottomColor);
			}
			string IkbRAUsS0IR;
			if (presentationLayer_0 == PresentationLayer.Top)
			{
				IkbRAUsS0IR = floorRebarSettings_0.BendingDetailTopLinePattern;
			}
			else
			{
				IkbRAUsS0IR = ((presentationLayer_0 != PresentationLayer.Hat) ? floorRebarSettings_0.BendingDetailBottomLinePattern : floorRebarSettings_0.BendingDetailHatLinePattern);
			}
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			Color color = Em2izUePnAh(string_);
			if (color != null)
			{
				overrideGraphicSettings.SetProjectionLineColor(color);
			}
			LinePatternElement linePatternElement = ((document_0.GetElement(LinePatternElement.GetSolidPatternId()) is LinePatternElement linePatternElement2 && (string.IsNullOrWhiteSpace(IkbRAUsS0IR) || string.Equals(linePatternElement2.Name, IkbRAUsS0IR, StringComparison.OrdinalIgnoreCase))) ? linePatternElement2 : new FilteredElementCollector(document_0).OfClass(typeof(LinePatternElement)).Cast<LinePatternElement>().FirstOrDefault((LinePatternElement item) => string.Equals(item.Name, IkbRAUsS0IR, StringComparison.OrdinalIgnoreCase)));
			if (linePatternElement != null)
			{
				overrideGraphicSettings.SetProjectionLinePatternId(linePatternElement.Id);
			}
			view_0.SetElementOverrides(element_0.Id, overrideGraphicSettings);
		}
	}

	private static Color Em2izUePnAh(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		string text = string_0.Trim().TrimStart('#');
		if (text.Length == 6)
		{
			if (!byte.TryParse(text.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result) || !byte.TryParse(text.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result2) || !byte.TryParse(text.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result3))
			{
				return null;
			}
			return new Color(result, result2, result3);
		}
		return null;
	}

	private static XYZ Aw2izLe4eqo(XYZ xyz_0, View view_0)
	{
		XYZ xYZ = view_0.ViewDirection.Normalize();
		XYZ xYZ2 = view_0.Origin;
		if (view_0 is ViewPlan { GenLevel: not null } viewPlan)
		{
			xYZ2 = new XYZ(0.0, 0.0, viewPlan.GenLevel.ProjectElevation);
		}
		return xyz_0 - xYZ * (xyz_0 - xYZ2).DotProduct(xYZ);
	}

	private static XYZ FcIizCfdhdr(View view_0, XYZ xyz_0, SlabDrawingMode slabDrawingMode_0, PresentationLayer presentationLayer_0, double double_0)
	{
		if (view_0 == null || xyz_0 == null || slabDrawingMode_0 != SlabDrawingMode.TwoLayers)
		{
			return XYZ.Zero;
		}
		double num = ((double.IsNaN(double_0) || double.IsInfinity(double_0)) ? 0.0 : Math.Max(0.0, double_0)).UkxndTOb2wG() / 2.0;
		if (num > 1E-09)
		{
			XYZ xYZ = view_0.ViewDirection.Normalize();
			XYZ xYZ2 = xyz_0 - xYZ * xyz_0.DotProduct(xYZ);
			if (xYZ2.GetLength() >= 1E-06)
			{
				XYZ xYZ3 = view_0.RightDirection.Normalize();
				XYZ xYZ4 = view_0.UpDirection.Normalize();
				XYZ xYZ5 = xYZ2.Normalize();
				XYZ xYZ6 = ((!(Math.Abs(xYZ5.DotProduct(xYZ4)) >= Math.Abs(xYZ5.DotProduct(xYZ3)))) ? xYZ4 : (-xYZ3));
				return presentationLayer_0 switch
				{
					PresentationLayer.Top => xYZ6 * num, 
					PresentationLayer.Bottom => -xYZ6 * num, 
					_ => XYZ.Zero, 
				};
			}
			return XYZ.Zero;
		}
		return XYZ.Zero;
	}

	private static string Fk8izi5uf8b(GdI51rRkHHwUBQQD5y2i gdI51rRkHHwUBQQD5y2i_0)
	{
		XYZ xYZ = gdI51rRkHHwUBQQD5y2i_0.BarDirection;
		if (!(xYZ.X >= -1E-06) || (!(Math.Abs(xYZ.X) > 1E-06) && xYZ.Y < 0.0))
		{
			xYZ = -xYZ;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0:F0}|{1:F0}|{2:F3}|{3:F3}|{4:F0}|{5:F0}", iWmizqY4Ckc(gdI51rRkHHwUBQQD5y2i_0.SpreadRegionCenter.X), iWmizqY4Ckc(gdI51rRkHHwUBQQD5y2i_0.SpreadRegionCenter.Y), xYZ.X, xYZ.Y, iWmizqY4Ckc(gdI51rRkHHwUBQQD5y2i_0.LengthToStart + gdI51rRkHHwUBQQD5y2i_0.LengthToEnd), iWmizqY4Ckc(gdI51rRkHHwUBQQD5y2i_0.DistributionLength));
	}

	private static bool nlVizeKxNC1(Rebar rebar_0)
	{
		try
		{
			if (rebar_0.NumberOfBarPositions <= 1)
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			return rebar_0.LayoutRule == RebarLayoutRule.Single;
		}
		catch
		{
			return false;
		}
	}

	private static PresentationLayer PJDizl51n4j(Element element_0, RebarInfoSettings rebarInfoSettings_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0020;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0020;
		IL_0020:
		string string_ = (string)obj;
		if (tP7iz9JWCyM(string_, rebarInfoSettings_0?.TagDist))
		{
			return PresentationLayer.None;
		}
		if (!tP7iz9JWCyM(string_, rebarInfoSettings_0?.TagHatX) && !tP7iz9JWCyM(string_, rebarInfoSettings_0?.TagHatY))
		{
			if (tP7iz9JWCyM(string_, rebarInfoSettings_0?.TagTopX) || tP7iz9JWCyM(string_, rebarInfoSettings_0?.TagTopY))
			{
				return PresentationLayer.Top;
			}
			if (tP7iz9JWCyM(string_, rebarInfoSettings_0?.TagBottomX) || tP7iz9JWCyM(string_, rebarInfoSettings_0?.TagBottomY))
			{
				return PresentationLayer.Bottom;
			}
			return PresentationLayer.None;
		}
		return PresentationLayer.Hat;
	}

	private static bool mJgizMiT6o8(PresentationLayer presentationLayer_0, SlabDrawingMode slabDrawingMode_0)
	{
		switch (slabDrawingMode_0)
		{
		case SlabDrawingMode.TwoLayers:
			if (presentationLayer_0 == PresentationLayer.Bottom)
			{
				return true;
			}
			return presentationLayer_0 == PresentationLayer.Top;
		case SlabDrawingMode.Bottom:
			return presentationLayer_0 == PresentationLayer.Bottom;
		case SlabDrawingMode.Top:
			return presentationLayer_0 == PresentationLayer.Top;
		default:
			return false;
		case SlabDrawingMode.HatWithDistribution:
			return presentationLayer_0 == PresentationLayer.Hat;
		}
	}

	private static bool tP7iz9JWCyM(string string_0, string string_1)
	{
		if (string.IsNullOrWhiteSpace(string_0) || string.IsNullOrWhiteSpace(string_1))
		{
			return false;
		}
		return string_0.IndexOf(string_1, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private static GdI51rRkHHwUBQQD5y2i C9gizxFrOIo(Rebar rebar_0, View view_0)
	{
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, true, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count == 0)
			{
				return null;
			}
			XYZ qZVRkfofry9 = view_0.ViewDirection.Normalize();
			Curve curve = centerlineCurves.OrderByDescending((Curve c) => VfWizm3tQ2e(c, qZVRkfofry9)).FirstOrDefault();
			if (!(curve == null))
			{
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ xYZ = curve.GetEndPoint(1) - endPoint;
				xYZ -= qZVRkfofry9 * xYZ.DotProduct(qZVRkfofry9);
				if (!(xYZ.GetLength() >= 1E-06))
				{
					return null;
				}
				XYZ xYZ2 = xYZ.Normalize();
				if (xYZ2.X < -1E-06 || (Math.Abs(xYZ2.X) <= 1E-06 && xYZ2.Y < -1E-06))
				{
					xYZ2 = -xYZ2;
				}
				XYZ distributionDirection = qZVRkfofry9.CrossProduct(xYZ2).Normalize();
				double dV2RkIDAh58 = double.MaxValue;
				double fCmRkSaqgmi = double.MinValue;
				List<(XYZ, double)> list = new List<(XYZ, double)>();
				foreach (Curve item in centerlineCurves)
				{
					for (int num = 0; num < 2; num++)
					{
						XYZ endPoint2 = item.GetEndPoint(num);
						XYZ xYZ3 = endPoint2 - endPoint;
						xYZ3 -= qZVRkfofry9 * xYZ3.DotProduct(qZVRkfofry9);
						double num2 = xYZ3.DotProduct(xYZ2);
						dV2RkIDAh58 = Math.Min(dV2RkIDAh58, num2);
						fCmRkSaqgmi = Math.Max(fCmRkSaqgmi, num2);
						list.Add((endPoint2, num2));
					}
				}
				double num3 = fCmRkSaqgmi - dV2RkIDAh58;
				if (num3 >= 1E-06)
				{
					XYZ xYZ4 = endPoint + xYZ2 * dV2RkIDAh58;
					XYZ xYZ5 = endPoint + xYZ2 * fCmRkSaqgmi;
					XYZ xYZ6 = (curve.GetEndPoint(0) + curve.GetEndPoint(1)) * 0.5 - endPoint;
					xYZ6 -= qZVRkfofry9 * xYZ6.DotProduct(qZVRkfofry9);
					double num4 = xYZ6.DotProduct(xYZ2);
					XYZ center = (xYZ4 + xYZ5) * 0.5;
					XYZ spreadRegionCenter = endPoint + xYZ2 * num4;
					double lengthToStart = Math.Max(0.0, num4 - dV2RkIDAh58);
					double lengthToEnd = Math.Max(0.0, fCmRkSaqgmi - num4);
					double VKqRkyYhtWi = 10.0.UkxndTOb2wG();
					List<XYZ> list2 = list.Where(((XYZ Point, double Along) item) => Math.Abs(item.Along - dV2RkIDAh58) <= VKqRkyYhtWi).Select(((XYZ Point, double Along) item) => item.Point).ToList();
					List<XYZ> list3 = list.Where(((XYZ Point, double Along) item) => Math.Abs(item.Along - fCmRkSaqgmi) <= VKqRkyYhtWi).Select(((XYZ Point, double Along) item) => item.Point).ToList();
					double num5 = 0.0;
					if (rebar_0.NumberOfBarPositions > 1)
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
						Transform barPositionTransform = shapeDrivenAccessor.GetBarPositionTransform(0);
						Transform barPositionTransform2 = shapeDrivenAccessor.GetBarPositionTransform(rebar_0.NumberOfBarPositions - 1);
						XYZ origin = barPositionTransform.Origin;
						XYZ origin2 = barPositionTransform2.Origin;
						XYZ xYZ7 = origin2 - origin;
						xYZ7 -= qZVRkfofry9 * xYZ7.DotProduct(qZVRkfofry9);
						num5 = xYZ7.GetLength();
						if (num5 > 1E-06)
						{
							distributionDirection = xYZ7.Normalize();
							XYZ x7wRk51TxDk = (origin + origin2) * 0.5;
							center += x7wRk51TxDk;
							spreadRegionCenter += x7wRk51TxDk;
							xYZ4 += x7wRk51TxDk;
							xYZ5 += x7wRk51TxDk;
							list2 = list2.Select((XYZ point) => point + x7wRk51TxDk).ToList();
							list3 = list3.Select((XYZ point) => point + x7wRk51TxDk).ToList();
						}
					}
					bool hasRebarHook = false;
					try
					{
						hasRebarHook = MuDizf7BPHE(rebar_0.GetHookTypeId(0)) || MuDizf7BPHE(rebar_0.GetHookTypeId(1));
					}
					catch
					{
					}
					return new GdI51rRkHHwUBQQD5y2i
					{
						Center = center,
						SpreadRegionCenter = spreadRegionCenter,
						StartPoint = xYZ4,
						EndPoint = xYZ5,
						BarDirection = xYZ2,
						DistributionDirection = distributionDirection,
						HalfBarLength = num3 / 2.0,
						LengthToStart = lengthToStart,
						LengthToEnd = lengthToEnd,
						DistributionLength = num5,
						HasDrawnHook = (centerlineCurves.Count > 1),
						HasRebarHook = hasRebarHook,
						HookAngleDeg = L1UizIeAhMM(rebar_0),
						HasEndLeg = PK4izyGABPT(centerlineCurves, qZVRkfofry9),
						StartTerminalPoints = list2,
						EndTerminalPoints = list3
					};
				}
				return null;
			}
			return null;
		}
		catch (Exception ex)
		{
			LogHelper.Log("Slab 2D geometry skipped: " + ex.Message);
			return null;
		}
	}

	private static double VfWizm3tQ2e(object object_1, XYZ xyz_0)
	{
		if ((GeometryObject)object_1 == null)
		{
			return 0.0;
		}
		XYZ xYZ = ((Curve)object_1).GetEndPoint(1) - ((Curve)object_1).GetEndPoint(0);
		xYZ -= xyz_0 * xYZ.DotProduct(xyz_0);
		return xYZ.GetLength();
	}

	private static void SYoizjc9yyj(GdI51rRkHHwUBQQD5y2i gdI51rRkHHwUBQQD5y2i_0, SlabLineSegment slabLineSegment_0, View view_0)
	{
		if (gdI51rRkHHwUBQQD5y2i_0 == null || slabLineSegment_0?.StartPoint == null || slabLineSegment_0.EndPoint == null || view_0 == null)
		{
			return;
		}
		XYZ xYZ = view_0.ViewDirection.Normalize();
		XYZ xYZ2 = slabLineSegment_0.StartPoint;
		XYZ xYZ3 = slabLineSegment_0.EndPoint;
		XYZ xYZ4 = xYZ3 - xYZ2;
		xYZ4 -= xYZ * xYZ4.DotProduct(xYZ);
		if (xYZ4.GetLength() >= 1E-06)
		{
			XYZ xYZ5 = xYZ4.Normalize();
			if (!(xYZ5.DotProduct(gdI51rRkHHwUBQQD5y2i_0.BarDirection) >= 0.0))
			{
				XYZ xYZ6 = xYZ2;
				xYZ2 = xYZ3;
				xYZ3 = xYZ6;
				xYZ5 = -xYZ5;
			}
			gdI51rRkHHwUBQQD5y2i_0.StartPoint = xYZ2;
			gdI51rRkHHwUBQQD5y2i_0.EndPoint = xYZ3;
			gdI51rRkHHwUBQQD5y2i_0.Center = (xYZ2 + xYZ3) * 0.5;
			gdI51rRkHHwUBQQD5y2i_0.SpreadRegionCenter = gdI51rRkHHwUBQQD5y2i_0.Center;
			gdI51rRkHHwUBQQD5y2i_0.BarDirection = xYZ5;
			gdI51rRkHHwUBQQD5y2i_0.HalfBarLength = xYZ4.GetLength() * 0.5;
			gdI51rRkHHwUBQQD5y2i_0.LengthToStart = gdI51rRkHHwUBQQD5y2i_0.HalfBarLength;
			gdI51rRkHHwUBQQD5y2i_0.LengthToEnd = gdI51rRkHHwUBQQD5y2i_0.HalfBarLength;
			gdI51rRkHHwUBQQD5y2i_0.StartTerminalPoints = new List<XYZ> { xYZ2 };
			gdI51rRkHHwUBQQD5y2i_0.EndTerminalPoints = new List<XYZ> { xYZ3 };
			LogHelper.Log($"[HAT-DIM-SOURCE] Rebar nominal bends: start=({xYZ2.X.swCnd3aqcXu():F1},{xYZ2.Y.swCnd3aqcXu():F1}), end=({xYZ3.X.swCnd3aqcXu():F1},{xYZ3.Y.swCnd3aqcXu():F1}), length={xYZ4.GetLength().swCnd3aqcXu():F1}mm.");
		}
	}

	private static List<Element> odcizNer6gX(Document document_0, Element element_0)
	{
		YgDizEuGbXS.Clear();
		yJGiz4qi8xm.Clear();
		List<Element> list = new FilteredElementCollector(document_0, element_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements()
			.ToList();
		if (list.Count <= 0)
		{
			List<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements()
				.ToList();
			LogHelper.Log($"[HAT-DIM-FRAMING] View={element_0.Name}: khong co dam hien thi, dung toan model ({list2.Count} dam) - dim co the bat nham tang.");
			return list2;
		}
		LogHelper.Log($"[HAT-DIM-FRAMING] View={element_0.Name}: {list.Count} dam hien thi.");
		return list;
	}

	private static int oKOizc5rcim(Document document_0, View view_0, Element element_0, GdI51rRkHHwUBQQD5y2i gdI51rRkHHwUBQQD5y2i_0, IList<Element> ilist_0, double double_0, DimensionType dimensionType_0)
	{
		int num = 0;
		if (gdI51rRkHHwUBQQD5y2i_0 == null || ilist_0 == null)
		{
			return num;
		}
		XYZ xyz_ = gdI51rRkHHwUBQQD5y2i_0.StartPoint;
		XYZ xyz_2 = gdI51rRkHHwUBQQD5y2i_0.EndPoint;
		XYZ xyz_3 = gdI51rRkHHwUBQQD5y2i_0.BarDirection;
		if (element_0 != null && !LdSizTDJ0IY(element_0, view_0, gdI51rRkHHwUBQQD5y2i_0.Center, gdI51rRkHHwUBQQD5y2i_0.BarDirection, out xyz_, out xyz_2, out xyz_3))
		{
			LogHelper.Log($"[HAT-DIM-2D] Fallback to Rebar geometry. DetailItem={element_0.Id}.");
		}
		num += NdsizZ2kI73(document_0, view_0, xyz_, xyz_3, gdI51rRkHHwUBQQD5y2i_0.StartTerminalPoints, ilist_0, double_0, dimensionType_0);
		return num + NdsizZ2kI73(document_0, view_0, xyz_2, -xyz_3, gdI51rRkHHwUBQQD5y2i_0.EndTerminalPoints, ilist_0, 0.0 - double_0, dimensionType_0);
	}

	private static bool LdSizTDJ0IY(Element element_0, View view_0, XYZ xyz_0, XYZ xyz_1, out XYZ xyz_2, out XYZ xyz_3, out XYZ xyz_4)
	{
		xyz_2 = null;
		xyz_3 = null;
		xyz_4 = null;
		if (element_0 == null || view_0 == null)
		{
			return false;
		}
		XYZ xYZ = view_0.ViewDirection.Normalize();
		XYZ xYZ2 = xyz_1 - xYZ * xyz_1.DotProduct(xYZ);
		if (!(xYZ2.GetLength() < 1E-06))
		{
			xyz_4 = xYZ2.Normalize();
			XYZ xYZ3 = ((!(view_0 is ViewPlan { GenLevel: not null } viewPlan)) ? view_0.Origin : new XYZ(0.0, 0.0, viewPlan.GenLevel.ProjectElevation));
			XYZ xYZ4 = xyz_0 - xYZ * (xyz_0 - xYZ3).DotProduct(xYZ);
			if (element_0.Location is LocationPoint locationPoint)
			{
				xYZ4 = locationPoint.Point - xYZ * (locationPoint.Point - xYZ3).DotProduct(xYZ);
			}
			else if (element_0.Location is LocationCurve locationCurve && locationCurve.Curve != null)
			{
				xYZ4 = (locationCurve.Curve.GetEndPoint(0) + locationCurve.Curve.GetEndPoint(1)) * 0.5;
				xYZ4 -= xYZ * (xYZ4 - xYZ3).DotProduct(xYZ);
			}
			List<Curve> list = new List<Curve>();
			try
			{
				Options options = new Options
				{
					ComputeReferences = false,
					IncludeNonVisibleObjects = false,
					View = view_0
				};
				BoUiz3VCd6o(element_0.get_Geometry(options), list);
			}
			catch (Exception ex)
			{
				LogHelper.Log("[HAT-DIM-2D] Cannot read DetailItem geometry: " + ex.Message);
				return false;
			}
			double num = double.MaxValue;
			double num2 = double.MinValue;
			int num3 = 0;
			foreach (Curve item in list)
			{
				XYZ endPoint = item.GetEndPoint(0);
				XYZ endPoint2 = item.GetEndPoint(1);
				XYZ xYZ5 = endPoint2 - endPoint;
				xYZ5 -= xYZ * xYZ5.DotProduct(xYZ);
				if (!(xYZ5.GetLength() < 1.0.UkxndTOb2wG()) && !(Math.Abs(xYZ5.Normalize().DotProduct(xyz_4)) < 0.98))
				{
					num = Math.Min(num, (endPoint - xYZ4).DotProduct(xyz_4));
					num = Math.Min(num, (endPoint2 - xYZ4).DotProduct(xyz_4));
					num2 = Math.Max(num2, (endPoint - xYZ4).DotProduct(xyz_4));
					num2 = Math.Max(num2, (endPoint2 - xYZ4).DotProduct(xyz_4));
					num3++;
				}
			}
			if (num3 != 0 && num2 - num >= 50.0.UkxndTOb2wG())
			{
				xyz_2 = xYZ4 + xyz_4 * num;
				xyz_3 = xYZ4 + xyz_4 * num2;
				LogHelper.Log($"[HAT-DIM-2D] DetailItem={element_0.Id}, curves={num3}, start=({xyz_2.X.swCnd3aqcXu():F0},{xyz_2.Y.swCnd3aqcXu():F0}), end=({xyz_3.X.swCnd3aqcXu():F0},{xyz_3.Y.swCnd3aqcXu():F0}), length={(num2 - num).swCnd3aqcXu():F0}mm.");
				return true;
			}
			return false;
		}
		return false;
	}

	private static void BoUiz3VCd6o(object object_1, ICollection<Curve> icollection_0)
	{
		if ((GeometryObject)object_1 == null || icollection_0 == null)
		{
			return;
		}
		foreach (GeometryObject item2 in (GeometryElement)object_1)
		{
			if (!(item2 is Curve item))
			{
				if (item2 is GeometryInstance geometryInstance)
				{
					BoUiz3VCd6o(geometryInstance.GetInstanceGeometry(), icollection_0);
				}
			}
			else
			{
				icollection_0.Add(item);
			}
		}
	}

	private static int NdsizZ2kI73(Document document_0, View view_0, XYZ xyz_0, XYZ xyz_1, IList<XYZ> ilist_0, IList<Element> ilist_1, double double_0, DimensionType dimensionType_0)
	{
		bool flag = oD2iz6Nttnj(xyz_0, ilist_1, view_0);
		bool flag2 = ilist_0?.Any((XYZ point) => oD2iz6Nttnj(point, ilist_1, view_0)) ?? false;
		if (!(flag | flag2))
		{
			XYZ xYZ = view_0.ViewDirection.Normalize();
			XYZ xYZ2 = xyz_1 - xYZ * xyz_1.DotProduct(xYZ);
			if (xYZ2.GetLength() >= 1E-06)
			{
				xYZ2 = xYZ2.Normalize();
				IYmudrRkG6UFYeQoFjx6 ymudrRkG6UFYeQoFjx = Es8izR8Rcf7(xyz_0, xYZ2, ilist_1, view_0);
				double num;
				if (ymudrRkG6UFYeQoFjx == null)
				{
					num = uMJizBIEIYj(xyz_0, xYZ2, ilist_1, view_0);
					LogHelper.Log("[HAT-DIM-FACE] Khong bat duoc mat dam vuong goc; dung fallback canh solid/bbox.");
				}
				else
				{
					num = ymudrRkG6UFYeQoFjx.Distance;
					LogHelper.Log($"[HAT-DIM-FACE] framing={ymudrRkG6UFYeQoFjx.FramingId}, distance={ymudrRkG6UFYeQoFjx.Distance.swCnd3aqcXu():F0}mm, perpendicularity={ymudrRkG6UFYeQoFjx.Perpendicularity:F3}, reference={((ymudrRkG6UFYeQoFjx.FaceReference == null) ? "khong" : "co")}.");
				}
				if (double.IsNaN(num) || num < 50.0.UkxndTOb2wG() || !(num <= 3000.0.UkxndTOb2wG()))
				{
					LogHelper.Log($"[HAT-DIM] Skip distance: end=({xyz_0.X.swCnd3aqcXu():F0},{xyz_0.Y.swCnd3aqcXu():F0}), distance={((!double.IsNaN(num)) ? num.swCnd3aqcXu().ToString("F0") : "NaN")}mm.");
					return 0;
				}
				XYZ xYZ3 = ((view_0 is ViewPlan { GenLevel: not null } viewPlan) ? new XYZ(0.0, 0.0, viewPlan.GenLevel.ProjectElevation) : view_0.Origin);
				XYZ xYZ4 = xyz_0 - xYZ * (xyz_0 - xYZ3).DotProduct(xYZ);
				XYZ xYZ5 = xYZ.CrossProduct(xYZ2).Normalize();
				double num2 = Math.Max(1.0.UkxndTOb2wG(), document_0.Application.ShortCurveTolerance * 1.01) / 2.0;
				DetailCurve detailCurve = document_0.Create.NewDetailCurve(view_0, Line.CreateBound(xYZ4 - xYZ5 * num2, xYZ4 + xYZ5 * num2));
				if (detailCurve != null)
				{
					((Element)detailCurve).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_HAT_SLAB_ANCHOR_DIM_REFERENCE");
					document_0.Regenerate();
					Reference reference = kygizrjJJMg(detailCurve, view_0);
					if (reference != null)
					{
						XYZ xYZ6 = xYZ4 + xYZ2 * num;
						XYZ xyz_2 = (xYZ4 + xYZ6) * 0.5 + xYZ5 * double_0.UkxndTOb2wG();
						LogHelper.Log($"[HAT-DIM] Markers: slab=({xYZ4.X.swCnd3aqcXu():F0},{xYZ4.Y.swCnd3aqcXu():F0}), beam=({xYZ6.X.swCnd3aqcXu():F0},{xYZ6.Y.swCnd3aqcXu():F0}), distance={num.swCnd3aqcXu():F0}mm.");
						if (ymudrRkG6UFYeQoFjx?.FaceReference != null && ymudrRkG6UFYeQoFjx.Perpendicularity > 0.98)
						{
							ReferenceArray referenceArray = new ReferenceArray();
							referenceArray.Append(ymudrRkG6UFYeQoFjx.FaceReference);
							referenceArray.Append(reference);
							try
							{
								if (TacizPaQBW4(document_0, view_0, xyz_2, xYZ2, referenceArray, dimensionType_0) != null)
								{
									LogHelper.Log($"[HAT-DIM] Dim bam truc tiep mat dam {ymudrRkG6UFYeQoFjx.FramingId}.");
									return 1;
								}
							}
							catch (Exception ex)
							{
								LogHelper.Log($"[HAT-DIM] Khong dim truc tiep duoc vao mat dam {ymudrRkG6UFYeQoFjx.FramingId}: {ex.Message}. Chuyen sang detail line.");
							}
						}
						DetailCurve detailCurve2 = document_0.Create.NewDetailCurve(view_0, Line.CreateBound(xYZ6 - xYZ5 * num2, xYZ6 + xYZ5 * num2));
						if (detailCurve2 != null)
						{
							((Element)detailCurve2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_HAT_BEAM_EDGE_DIM_REFERENCE");
							document_0.Regenerate();
							Reference reference2 = kygizrjJJMg(detailCurve2, view_0);
							if (reference2 != null)
							{
								ReferenceArray referenceArray2 = new ReferenceArray();
								referenceArray2.Append(reference2);
								referenceArray2.Append(reference);
								try
								{
									return (TacizPaQBW4(document_0, view_0, xyz_2, xYZ2, referenceArray2, dimensionType_0) != null) ? 1 : 0;
								}
								catch (Exception ex2)
								{
									LogHelper.Log("Hat slab anchorage dimension skipped: " + ex2.Message);
									document_0.Delete(detailCurve.Id);
									document_0.Delete(detailCurve2.Id);
									return 0;
								}
							}
							document_0.Delete(detailCurve.Id);
							document_0.Delete(detailCurve2.Id);
							return 0;
						}
						document_0.Delete(detailCurve.Id);
						return 0;
					}
					document_0.Delete(detailCurve.Id);
					return 0;
				}
				return 0;
			}
			return 0;
		}
		LogHelper.Log($"[HAT-DIM] Skip beam anchor: end=({xyz_0.X.swCnd3aqcXu():F0},{xyz_0.Y.swCnd3aqcXu():F0}), endpointInside={flag}, terminalInside={flag2}.");
		return 0;
	}

	private static Dimension TacizPaQBW4(Document document_0, View view_0, XYZ xyz_0, XYZ xyz_1, ReferenceArray referenceArray_0, DimensionType dimensionType_0)
	{
		Line line = Line.CreateUnbound(xyz_0, xyz_1);
		if (dimensionType_0 == null)
		{
			return document_0.Create.NewDimension(view_0, line, referenceArray_0);
		}
		return document_0.Create.NewDimension(view_0, line, referenceArray_0, dimensionType_0);
	}

	private static IYmudrRkG6UFYeQoFjx6 Es8izR8Rcf7(XYZ xyz_0, XYZ xyz_1, IList<Element> ilist_0, View view_0)
	{
		if (ilist_0 == null || view_0 == null)
		{
			return null;
		}
		XYZ xYZ = view_0.RightDirection.Normalize();
		XYZ xYZ2 = view_0.UpDirection.Normalize();
		double num = xyz_1.DotProduct(xYZ);
		double num2 = xyz_1.DotProduct(xYZ2);
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1E-09)
		{
			num /= num3;
			num2 /= num3;
			double num4 = xyz_0.DotProduct(xYZ);
			double num5 = xyz_0.DotProduct(xYZ2);
			IYmudrRkG6UFYeQoFjx6 ymudrRkG6UFYeQoFjx = null;
			{
				foreach (Element item in ilist_0)
				{
					if (!eqBizJTAr89(item, xyz_0))
					{
						continue;
					}
					foreach (Tp9bGARkPPLpSEMLfhsK item2 in ie6izD9L7Bt(item, xYZ, xYZ2))
					{
						double num6 = num * item2.NormalU + num2 * item2.NormalV;
						if (Math.Abs(num6) < 0.35)
						{
							continue;
						}
						double num7 = num4 * item2.NormalU + num5 * item2.NormalV;
						double num8 = (item2.PlaneOffset - num7) / num6;
						if (!(num8 < 1E-06) && (ymudrRkG6UFYeQoFjx == null || !(num8 >= ymudrRkG6UFYeQoFjx.Distance)))
						{
							double num9 = (num4 + num * num8) * (0.0 - item2.NormalV) + (num5 + num2 * num8) * item2.NormalU;
							double num10 = 1.0.UkxndTOb2wG();
							if (!(num9 < item2.MinAlong - num10) && !(num9 > item2.MaxAlong + num10))
							{
								ymudrRkG6UFYeQoFjx = new IYmudrRkG6UFYeQoFjx6
								{
									Distance = num8,
									Perpendicularity = Math.Abs(num6),
									FaceReference = item2.FaceReference,
									FramingId = item.Id
								};
							}
						}
					}
				}
				return ymudrRkG6UFYeQoFjx;
			}
		}
		return null;
	}

	private static bool eqBizJTAr89(Element element_0, XYZ xyz_0)
	{
		if (element_0 != null)
		{
			long key = element_0.Id.bqynAg4Pog4();
			if (!yJGiz4qi8xm.TryGetValue(key, out var value))
			{
				value = element_0.get_BoundingBox((View)null);
				yJGiz4qi8xm[key] = value;
			}
			if (value == null)
			{
				return true;
			}
			double num = 3000.0.UkxndTOb2wG();
			if (!(xyz_0.X >= value.Min.X - num) || !(xyz_0.X <= value.Max.X + num) || !(xyz_0.Y >= value.Min.Y - num))
			{
				return false;
			}
			return xyz_0.Y <= value.Max.Y + num;
		}
		return false;
	}

	private static List<Tp9bGARkPPLpSEMLfhsK> ie6izD9L7Bt(Element element_0, XYZ xyz_0, XYZ xyz_1)
	{
		long key = element_0.Id.bqynAg4Pog4();
		if (!YgDizEuGbXS.TryGetValue(key, out var value))
		{
			List<Tp9bGARkPPLpSEMLfhsK> list = new List<Tp9bGARkPPLpSEMLfhsK>();
			foreach (Solid item in UmsizvAxNOv(EM0izbeFKMK(element_0)))
			{
				foreach (Face face in item.Faces)
				{
					if (!(face is PlanarFace { FaceNormal: var faceNormal } planarFace))
					{
						continue;
					}
					double num = faceNormal.DotProduct(xyz_0);
					double num2 = faceNormal.DotProduct(xyz_1);
					double num3 = Math.Sqrt(num * num + num2 * num2);
					if (num3 < 0.9)
					{
						continue;
					}
					num /= num3;
					num2 /= num3;
					double num4 = 0.0 - num2;
					double num5 = num;
					double num6 = double.MaxValue;
					double num7 = double.MinValue;
					foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
					{
						foreach (Edge item2 in edgeLoop)
						{
							IList<XYZ> list2 = item2.Tessellate();
							if (list2 == null)
							{
								continue;
							}
							foreach (XYZ item3 in list2)
							{
								double num8 = item3.DotProduct(xyz_0) * num4 + item3.DotProduct(xyz_1) * num5;
								if (!(num8 >= num6))
								{
									num6 = num8;
								}
								if (num8 > num7)
								{
									num7 = num8;
								}
							}
						}
					}
					if (!(num6 > num7))
					{
						XYZ origin = planarFace.Origin;
						list.Add(new Tp9bGARkPPLpSEMLfhsK
						{
							NormalU = num,
							NormalV = num2,
							PlaneOffset = origin.DotProduct(xyz_0) * num + origin.DotProduct(xyz_1) * num2,
							MinAlong = num6,
							MaxAlong = num7,
							FaceReference = planarFace.Reference
						});
					}
				}
			}
			YgDizEuGbXS[key] = list;
			return list;
		}
		return value;
	}

	private static GeometryElement EM0izbeFKMK(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				return element_0.get_Geometry(new Options
				{
					ComputeReferences = true,
					IncludeNonVisibleObjects = false,
					DetailLevel = ViewDetailLevel.Fine
				});
			}
			catch (Exception ex)
			{
				LogHelper.Log($"[HAT-DIM-FACE] Khong doc duoc hinh hoc dam {element_0.Id}: {ex.Message}");
				return null;
			}
		}
		return null;
	}

	private static IEnumerable<Solid> UmsizvAxNOv(GeometryElement geometryElement_0)
	{
		if (geometryElement_0 == null)
		{
			yield break;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is GeometryInstance geometryInstance))
			{
				if (item is Solid { Volume: >1E-09 } solid)
				{
					yield return solid;
				}
				continue;
			}
			foreach (Solid item2 in UmsizvAxNOv(geometryInstance.GetInstanceGeometry()))
			{
				yield return item2;
			}
		}
	}

	private static double uMJizBIEIYj(XYZ xyz_0, XYZ xyz_1, IList<Element> ilist_0, View view_0)
	{
		double num = double.PositiveInfinity;
		double num2 = double.PositiveInfinity;
		foreach (Element item in ilist_0)
		{
			double num3 = L0bizh8GmWJ(item, xyz_0, xyz_1, view_0);
			if (!double.IsNaN(num3) && num3 < num)
			{
				num = num3;
			}
			BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox(view_0) ?? item.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			double double_ = double.NegativeInfinity;
			double double_2 = double.PositiveInfinity;
			if (OXVizQkxASN(xyz_0.X, xyz_1.X, boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.X, 1E-09, ref double_, ref double_2) && OXVizQkxASN(xyz_0.Y, xyz_1.Y, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Y, 1E-09, ref double_, ref double_2) && !(double_2 < 0.0))
			{
				double num4 = ((double_ < 0.0) ? double_2 : double_);
				if (num4 >= 0.0 && num4 < num2)
				{
					num2 = num4;
				}
			}
		}
		double num5;
		if (double.IsPositiveInfinity(num))
		{
			num5 = ((!double.IsPositiveInfinity(num2)) ? num2 : double.NaN);
		}
		else
		{
			num5 = num;
		}
		F2uizGJHVAx(xyz_0, xyz_1, num, num2, num5);
		return num5;
	}

	private static void F2uizGJHVAx(XYZ xyz_0, XYZ xyz_1, double double_0, double double_1, double double_2)
	{
		LogHelper.Log($"[HAT-DIM-EDGE] origin=({xyz_0.X.swCnd3aqcXu():F0},{xyz_0.Y.swCnd3aqcXu():F0}) dir=({xyz_1.X:F3},{xyz_1.Y:F3}) solid={tBgizgXpdPl(double_0)} bbox={tBgizgXpdPl(double_1)} selected={tBgizgXpdPl(double_2)}.");
	}

	private static double L0bizh8GmWJ(Element element_0, XYZ xyz_0, XYZ xyz_1, View view_0)
	{
		if (element_0 == null || view_0 == null)
		{
			return double.NaN;
		}
		try
		{
			Options options = new Options
			{
				ComputeReferences = false,
				IncludeNonVisibleObjects = false,
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			XYZ right;
			XYZ UYmRkakBEs9;
			double waORkqkK7O6;
			double MMjRkgwU9s4;
			double W4ARkKqmadG;
			if (!(geometryElement == null))
			{
				right = view_0.RightDirection.Normalize();
				UYmRkakBEs9 = view_0.UpDirection.Normalize();
				waORkqkK7O6 = xyz_1.DotProduct(right);
				MMjRkgwU9s4 = xyz_1.DotProduct(UYmRkakBEs9);
				double num = Math.Sqrt(waORkqkK7O6 * waORkqkK7O6 + MMjRkgwU9s4 * MMjRkgwU9s4);
				if (num >= 1E-09)
				{
					waORkqkK7O6 /= num;
					MMjRkgwU9s4 /= num;
					W4ARkKqmadG = double.PositiveInfinity;
					zpKizaRRaBD(geometryElement);
					return double.IsPositiveInfinity(W4ARkKqmadG) ? double.NaN : W4ARkKqmadG;
				}
				return double.NaN;
			}
			return double.NaN;
			void zpKizaRRaBD(object object_1)
			{
				if ((GeometryObject)object_1 == null)
				{
					return;
				}
				foreach (GeometryObject item in (GeometryElement)object_1)
				{
					if (item is GeometryInstance geometryInstance)
					{
						zpKizaRRaBD(geometryInstance.GetInstanceGeometry());
					}
					else if (item is Solid { Volume: not (<=1E-09) } solid)
					{
						foreach (Edge edge in solid.Edges)
						{
							IList<XYZ> list = edge.Tessellate();
							if (list != null && list.Count >= 2)
							{
								for (int i = 0; i < list.Count - 1; i++)
								{
									double num2 = tMGizwd28o8(xyz_0, waORkqkK7O6, MMjRkgwU9s4, list[i], list[i + 1], right, UYmRkakBEs9);
									if (!double.IsNaN(num2) && num2 < W4ARkKqmadG)
									{
										W4ARkKqmadG = num2;
									}
								}
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("Hat dimension solid edge fallback: " + ex.Message);
			return double.NaN;
		}
	}

	private static double tMGizwd28o8(XYZ xyz_0, double double_0, double double_1, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, XYZ xyz_4)
	{
		XYZ xYZ = xyz_1 - xyz_0;
		XYZ xYZ2 = xyz_2 - xyz_0;
		double num = xYZ.DotProduct(xyz_3);
		double num2 = xYZ.DotProduct(xyz_4);
		double num3 = xYZ2.DotProduct(xyz_3);
		double num4 = xYZ2.DotProduct(xyz_4);
		double num5 = num3 - num;
		double num6 = num4 - num2;
		double num7 = double_0 * num6 - double_1 * num5;
		if (Math.Abs(num7) >= 1E-09)
		{
			double num8 = (num * num6 - num2 * num5) / num7;
			double num9 = (num * double_1 - num2 * double_0) / num7;
			if (!(num8 >= -1E-06) || num9 < -1E-06 || num9 > 1.000001)
			{
				return double.NaN;
			}
			return Math.Max(0.0, num8);
		}
		return double.NaN;
	}

	private static bool OXVizQkxASN(double double_0, double double_1, double double_2, double double_3, double double_4, ref double double_5, ref double double_6)
	{
		if (Math.Abs(double_1) >= double_4)
		{
			double num = (double_2 - double_0) / double_1;
			double num2 = (double_3 - double_0) / double_1;
			if (!(num <= num2))
			{
				double num3 = num2;
				num2 = num;
				num = num3;
			}
			double_5 = Math.Max(double_5, num);
			double_6 = Math.Min(double_6, num2);
			return double_5 <= double_6;
		}
		if (double_0 >= double_2)
		{
			return double_0 <= double_3;
		}
		return false;
	}

	private static bool oD2iz6Nttnj(XYZ xyz_0, IList<Element> ilist_0, View view_0)
	{
		if (ilist_0 != null)
		{
			double num = 10.0.UkxndTOb2wG();
			foreach (Element item in ilist_0)
			{
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox(view_0) ?? item.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null && xyz_0.X >= boundingBoxXYZ.Min.X - num && xyz_0.X <= boundingBoxXYZ.Max.X + num && xyz_0.Y >= boundingBoxXYZ.Min.Y - num && !(xyz_0.Y > boundingBoxXYZ.Max.Y + num))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private static Reference kygizrjJJMg(Element element_0, View view_0)
	{
		Options options = new Options
		{
			ComputeReferences = true,
			View = view_0
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement == null)
		{
			return null;
		}
		foreach (GeometryObject item in geometryElement)
		{
			if (item is Curve { Reference: not null } curve)
			{
				return curve.Reference;
			}
		}
		return null;
	}

	private static DimensionType UyOizXaS08n(Document document_0, string string_0)
	{
		if (document_0 == null)
		{
			return null;
		}
		List<DimensionType> source = (from DimensionType x in new FilteredElementCollector(document_0).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear || x.StyleType == DimensionStyleType.LinearFixed
			select x).ToList();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			DimensionType dimensionType = source.FirstOrDefault((DimensionType item) => string.Equals(item.Name, string_0, StringComparison.OrdinalIgnoreCase));
			if (dimensionType != null)
			{
				return dimensionType;
			}
		}
		return source.FirstOrDefault((DimensionType item) => item.Name.IndexOf("Linear", StringComparison.OrdinalIgnoreCase) >= 0) ?? source.FirstOrDefault();
	}

	private static string qPKiz02D7OL(PresentationLayer presentationLayer_0, GdI51rRkHHwUBQQD5y2i gdI51rRkHHwUBQQD5y2i_0)
	{
		XYZ xYZ = gdI51rRkHHwUBQQD5y2i_0.BarDirection;
		if (!(xYZ.X >= -1E-06) || (Math.Abs(xYZ.X) <= 1E-06 && !(xYZ.Y >= 0.0)))
		{
			xYZ = -xYZ;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1:F0}|{2:F0}|{3:F3}|{4:F3}|{5:F0}|{6:F0}", presentationLayer_0, NqaizKrmIfj(gdI51rRkHHwUBQQD5y2i_0.Center.X), NqaizKrmIfj(gdI51rRkHHwUBQQD5y2i_0.Center.Y), xYZ.X, xYZ.Y, NqaizKrmIfj(gdI51rRkHHwUBQQD5y2i_0.LengthToStart + gdI51rRkHHwUBQQD5y2i_0.LengthToEnd), NqaizKrmIfj(gdI51rRkHHwUBQQD5y2i_0.DistributionLength));
	}

	private static void GJ9iz2rcAbH(Document document_0, Element element_0)
	{
		List<ElementId> list = (from item in new FilteredElementCollector(document_0, element_0.Id).OfClass(typeof(CurveElement)).Cast<CurveElement>().Where((CurveElement item) =>
			{
				string a = ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.AsString();
				return string.Equals(a, "HT_HAT_SLAB_ANCHOR_DIM_REFERENCE", StringComparison.Ordinal) || string.Equals(a, "HT_HAT_BEAM_EDGE_DIM_REFERENCE", StringComparison.Ordinal);
			})
			select item.Id).ToList();
		if (list.Count > 0)
		{
			document_0.Delete(list);
		}
	}

	private static bool MuDizf7BPHE(ElementId elementId_0)
	{
		if (elementId_0 != null)
		{
			return elementId_0.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4();
		}
		return false;
	}

	private static double L1UizIeAhMM(object object_1)
	{
		double num = 0.0;
		for (int i = 0; i < 2; i++)
		{
			try
			{
				ElementId hookTypeId = ((Rebar)object_1).GetHookTypeId(i);
				if (MuDizf7BPHE(hookTypeId) && ((Element)object_1).Document.GetElement(hookTypeId) is RebarHookType rebarHookType)
				{
					double num2 = rebarHookType.HookAngle * 180.0 / Math.PI;
					if (!(num2 <= num))
					{
						num = num2;
					}
				}
			}
			catch
			{
			}
		}
		return num;
	}

	private static bool PK4izyGABPT(IList<Curve> ilist_0, XYZ xyz_0)
	{
		if (ilist_0 == null || ilist_0.Count < 2)
		{
			return false;
		}
		int[] array = new int[2]
		{
			0,
			ilist_0.Count - 1
		};
		foreach (int index in array)
		{
			Curve curve = ilist_0[index];
			if (!(curve == null))
			{
				double length = curve.Length;
				if (!(length < 5.0.UkxndTOb2wG()) && VfWizm3tQ2e(curve, xyz_0) < length * 0.3)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static FamilySymbol vUHizSG71Gw(IList<FamilySymbol> ilist_0, string string_0, GdI51rRkHHwUBQQD5y2i gdI51rRkHHwUBQQD5y2i_0)
	{
		string text;
		if (gdI51rRkHHwUBQQD5y2i_0.HookAngleDeg < 135.0)
		{
			text = ((gdI51rRkHHwUBQQD5y2i_0.HookAngleDeg < 45.0 && !gdI51rRkHHwUBQQD5y2i_0.HasEndLeg) ? "NoHook" : "Hook90");
		}
		else
		{
			text = "Hook180";
		}
		FamilySymbol familySymbol = ThJizuUMdeR(ilist_0, string_0);
		FamilySymbol familySymbol2 = NAOizWG6fwK(ilist_0, familySymbol, text);
		if (familySymbol2 == null)
		{
			if (familySymbol == null)
			{
				return nEtiz1TlynE(ilist_0, "LopDuoi", text) ?? nEtiz1TlynE(ilist_0, "LopDuoi");
			}
			LogHelper.Log($"[2D-LOPDUOI] Khong co bien the {text} cua {familySymbol.FamilyName}; giu nguyen family da cau hinh.");
			return familySymbol;
		}
		if (familySymbol2 == familySymbol)
		{
			goto IL_0081;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 4);
		defaultInterpolatedStringHandler.AppendLiteral("[2D-LOPDUOI] Moc=");
		defaultInterpolatedStringHandler.AppendFormatted(gdI51rRkHHwUBQQD5y2i_0.HookAngleDeg, "F0");
		defaultInterpolatedStringHandler.AppendLiteral(" do, ");
		defaultInterpolatedStringHandler.AppendLiteral("beKe=");
		defaultInterpolatedStringHandler.AppendFormatted(gdI51rRkHHwUBQQD5y2i_0.HasEndLeg);
		defaultInterpolatedStringHandler.AppendLiteral(" -> dung family ");
		defaultInterpolatedStringHandler.AppendFormatted(familySymbol2.FamilyName);
		defaultInterpolatedStringHandler.AppendLiteral(" ");
		defaultInterpolatedStringHandler.AppendLiteral("thay cho ");
		object obj;
		if (familySymbol != null)
		{
			obj = familySymbol.FamilyName;
			if (obj != null)
			{
				goto IL_0116;
			}
		}
		else
		{
			obj = null;
		}
		obj = "(chua cau hinh)";
		goto IL_0116;
		IL_0116:
		defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
		defaultInterpolatedStringHandler.AppendLiteral(".");
		LogHelper.Log(defaultInterpolatedStringHandler.ToStringAndClear());
		goto IL_0081;
		IL_0081:
		return familySymbol2;
	}

	private static FamilySymbol NAOizWG6fwK(IList<FamilySymbol> ilist_0, ElementType elementType_0, string string_0)
	{
		if (elementType_0 != null)
		{
			string text = elementType_0.FamilyName ?? string.Empty;
			string text2 = text;
			string[] array = new string[3] { "_Hook180", "_Hook90", "_NoHook" };
			foreach (string text3 in array)
			{
				if (text2.EndsWith(text3, StringComparison.OrdinalIgnoreCase))
				{
					text2 = text2.Substring(0, text2.Length - text3.Length);
					break;
				}
			}
			if (!string.Equals(text2, text, StringComparison.OrdinalIgnoreCase))
			{
				string z5YRkkRNKpw = text2 + "_" + string_0;
				return ilist_0.FirstOrDefault((FamilySymbol symbol) => string.Equals(symbol.FamilyName, z5YRkkRNKpw, StringComparison.OrdinalIgnoreCase));
			}
			return null;
		}
		return null;
	}

	private static FamilySymbol TH0iz83CnVP(IList<FamilySymbol> ilist_0, string string_0, object object_1)
	{
		return ThJizuUMdeR(ilist_0, string_0) ?? nEtiz1TlynE(ilist_0, (string)object_1);
	}

	private static FamilySymbol GrIiz5OewB5(IList<FamilySymbol> ilist_0, string string_0, string string_1)
	{
		if (!string.IsNullOrWhiteSpace(string_0) && !string.IsNullOrWhiteSpace(string_1))
		{
			FamilySymbol familySymbol = ilist_0.FirstOrDefault((FamilySymbol symbol) => string.Equals(symbol.Name, string_0, StringComparison.OrdinalIgnoreCase) && string.Equals(symbol.FamilyName, string_1, StringComparison.OrdinalIgnoreCase));
			if (familySymbol != null)
			{
				return familySymbol;
			}
		}
		FamilySymbol familySymbol2 = ThJizuUMdeR(ilist_0, string_0);
		if (familySymbol2 == null)
		{
			return nEtiz1TlynE(ilist_0, "ThepSan") ?? nEtiz1TlynE(ilist_0, "RebarTag") ?? ilist_0.FirstOrDefault();
		}
		return familySymbol2;
	}

	private static FamilySymbol ThJizuUMdeR(IList<FamilySymbol> ilist_0, string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			return ilist_0.FirstOrDefault((FamilySymbol x) => string.Equals(x.Name, string_0, StringComparison.OrdinalIgnoreCase) || string.Equals(x.FamilyName, string_0, StringComparison.OrdinalIgnoreCase));
		}
		return null;
	}

	private static FamilySymbol nEtiz1TlynE(IList<FamilySymbol> ilist_0, params string[] parts)
	{
		return ilist_0.FirstOrDefault((FamilySymbol x) => parts.All((string part) => (!string.IsNullOrEmpty(x.Name) && x.Name.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(x.FamilyName) && x.FamilyName.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0)));
	}

	private static double dCPiz7n3gno(FloorRebarSettings floorRebarSettings_0, int int_0)
	{
		return int_0 switch
		{
			0 => floorRebarSettings_0.TagOffsetX_0 ?? floorRebarSettings_0.TagOffsetX, 
			1 => floorRebarSettings_0.TagOffsetX_1 ?? floorRebarSettings_0.TagOffsetX, 
			2 => floorRebarSettings_0.TagOffsetX_2 ?? floorRebarSettings_0.TagOffsetX, 
			3 => floorRebarSettings_0.TagOffsetX_3 ?? floorRebarSettings_0.TagOffsetX, 
			_ => floorRebarSettings_0.TagOffsetX, 
		};
	}

	private static double qHiizOWC4ta(FloorRebarSettings floorRebarSettings_0, int int_0)
	{
		return int_0 switch
		{
			1 => floorRebarSettings_0.TagOffsetY_1 ?? floorRebarSettings_0.TagOffsetY, 
			2 => floorRebarSettings_0.TagOffsetY_2 ?? floorRebarSettings_0.TagOffsetY, 
			3 => floorRebarSettings_0.TagOffsetY_3 ?? floorRebarSettings_0.TagOffsetY, 
			0 => floorRebarSettings_0.TagOffsetY_0 ?? floorRebarSettings_0.TagOffsetY, 
			_ => floorRebarSettings_0.TagOffsetY, 
		};
	}

	static SlabRebarPresentationHelper()
	{
		YgDizEuGbXS = new Dictionary<long, List<Tp9bGARkPPLpSEMLfhsK>>();
		yJGiz4qi8xm = new Dictionary<long, BoundingBoxXYZ>();
	}

	[CompilerGenerated]
	internal static double iWmizqY4Ckc(double double_0)
	{
		return Math.Round(double_0.swCnd3aqcXu() / 5.0) * 5.0;
	}

	[CompilerGenerated]
	internal static string tBgizgXpdPl(double double_0)
	{
		if (!double.IsPositiveInfinity(double_0) && !double.IsNaN(double_0))
		{
			return $"{double_0.swCnd3aqcXu():F0}mm";
		}
		return "none";
	}

	[CompilerGenerated]
	internal static double NqaizKrmIfj(double double_0)
	{
		return Math.Round(double_0.swCnd3aqcXu() / 5.0) * 5.0;
	}

	internal static bool AnMtxbQeewcvjyREhuI6()
	{
		return OsCtSeQeis3SEtCjrv4A == null;
	}
}
