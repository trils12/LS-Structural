using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Slab.SectionDetailing;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class SlabSectionRebarProcessor
{
	private readonly Document bGoiKzNxAcm;

	private readonly object DvciEVpN0xm;

	private static object Pv7vRTQL4NxVI19gyThw;

	public SlabSectionRebarProcessor(Document document_0, ViewSection viewSection_0)
	{
		bGoiKzNxAcm = document_0;
		DvciEVpN0xm = viewSection_0;
	}

	public List<Rebar> kyTiKkn2P3k()
	{
		try
		{
			List<Rebar> list = new FilteredElementCollector(bGoiKzNxAcm, ((Element)DvciEVpN0xm).Id).OfClass(typeof(Rebar)).WhereElementIsNotElementType().Cast<Rebar>()
				.ToList();
			if (((View)DvciEVpN0xm).CropBoxActive)
			{
				BoundingBoxXYZ cropBox = ((View)DvciEVpN0xm).CropBox;
				if (cropBox != null)
				{
					Transform transform = cropBox.Transform;
					XYZ xyz_ = transform.OfPoint(cropBox.Min);
					XYZ xyz_2 = transform.OfPoint(cropBox.Max);
					double num = ujniKAPqTBr(xyz_);
					double num2 = ujniKAPqTBr(xyz_2);
					double num3 = GfNiKFDKcMV(xyz_);
					double num4 = GfNiKFDKcMV(xyz_2);
					double num5 = vlXiKY91uZw(xyz_);
					double num6 = vlXiKY91uZw(xyz_2);
					List<Rebar> list2 = new List<Rebar>();
					foreach (Rebar item in list)
					{
						BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)DvciEVpN0xm);
						if (boundingBoxXYZ != null)
						{
							double val = ujniKAPqTBr(boundingBoxXYZ.Min);
							double val2 = ujniKAPqTBr(boundingBoxXYZ.Max);
							double val3 = GfNiKFDKcMV(boundingBoxXYZ.Min);
							double val4 = GfNiKFDKcMV(boundingBoxXYZ.Max);
							double val5 = vlXiKY91uZw(boundingBoxXYZ.Min);
							double val6 = vlXiKY91uZw(boundingBoxXYZ.Max);
							double num7 = Math.Min(val, val2);
							double num8 = Math.Max(val, val2);
							double num9 = Math.Min(val3, val4);
							double num10 = Math.Max(val3, val4);
							double num11 = Math.Min(val5, val6);
							double num12 = Math.Max(val5, val6);
							double num13 = 0.01;
							if (num7 <= num2 + num13 && num8 >= num - num13 && num9 <= num4 + num13 && num10 >= num3 - num13 && !(num11 > num6 + num13) && num12 >= num5 - num13)
							{
								list2.Add(item);
							}
						}
					}
					LogHelper.Log($"[Processor] Da loc CropBox: tu {list.Count} con {list2.Count} thanh rebar");
					return list2;
				}
			}
			return list;
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[Processor] Loi khi thu thap Rebar trong View: " + ex.Message);
			return new List<Rebar>();
		}
	}

	private double ujniKAPqTBr(XYZ xyz_0)
	{
		return (xyz_0 - ((View)DvciEVpN0xm).Origin).DotProduct(((View)DvciEVpN0xm).RightDirection);
	}

	private double GfNiKFDKcMV(XYZ xyz_0)
	{
		return (xyz_0 - ((View)DvciEVpN0xm).Origin).DotProduct(((View)DvciEVpN0xm).UpDirection);
	}

	private double vlXiKY91uZw(XYZ xyz_0)
	{
		return (xyz_0 - ((View)DvciEVpN0xm).Origin).DotProduct(((View)DvciEVpN0xm).ViewDirection);
	}

	public SlabSectionRebarGroups Hg2iKdlE2IM(List<Rebar> list_0, SlabSectionSettings slabSectionSettings_0)
	{
		SlabSectionRebarGroups slabSectionRebarGroups = new SlabSectionRebarGroups();
		if (list_0 == null || list_0.Count == 0)
		{
			return slabSectionRebarGroups;
		}
		double num = 0.0;
		bool flag = false;
		try
		{
			List<Floor> list = new FilteredElementCollector(bGoiKzNxAcm, ((Element)DvciEVpN0xm).Id).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().Cast<Floor>()
				.ToList();
			if (list.Count > 0)
			{
				double num2 = 0.0;
				if (((View)DvciEVpN0xm).CropBoxActive)
				{
					BoundingBoxXYZ cropBox = ((View)DvciEVpN0xm).CropBox;
					if (cropBox != null)
					{
						num2 = (cropBox.Min.Y + cropBox.Max.Y) / 2.0;
					}
				}
				double num3 = double.MaxValue;
				foreach (Floor item in list)
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)DvciEVpN0xm);
					if (boundingBoxXYZ != null)
					{
						double num4 = GfNiKFDKcMV(boundingBoxXYZ.Min);
						double num5 = GfNiKFDKcMV(boundingBoxXYZ.Max);
						double num6 = (num4 + num5) / 2.0;
						double num7 = Math.Abs(num6 - num2);
						if (num7 < num3)
						{
							num3 = num7;
							num = num6;
							flag = true;
						}
					}
				}
			}
		}
		catch
		{
		}
		if (!flag)
		{
			foreach (Rebar item2 in list_0)
			{
				try
				{
					Element element = bGoiKzNxAcm.GetElement(item2.GetHostId());
					if (element != null && element.Category != null && element.Category.Id.bqynAg4Pog4() == -2000032)
					{
						BoundingBoxXYZ boundingBoxXYZ2 = element.get_BoundingBox((View)DvciEVpN0xm);
						if (boundingBoxXYZ2 != null)
						{
							num = (GfNiKFDKcMV(boundingBoxXYZ2.Min) + GfNiKFDKcMV(boundingBoxXYZ2.Max)) / 2.0;
							flag = true;
							break;
						}
					}
				}
				catch
				{
				}
			}
		}
		if (!flag)
		{
			double num8 = double.MaxValue;
			double num9 = double.MinValue;
			bool flag2 = false;
			foreach (Rebar item3 in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item3).get_BoundingBox((View)DvciEVpN0xm);
				if (boundingBoxXYZ3 != null)
				{
					double val = GfNiKFDKcMV(boundingBoxXYZ3.Min);
					double val2 = GfNiKFDKcMV(boundingBoxXYZ3.Max);
					num8 = Math.Min(num8, Math.Min(val, val2));
					num9 = Math.Max(num9, Math.Max(val, val2));
					flag2 = true;
				}
			}
			num = (flag2 ? ((num8 + num9) / 2.0) : 0.0);
		}
		LogHelper.Log($"[Processor] Slab Center V: {num:F3} (Using Floor Host: {flag})");
		foreach (Rebar item4 in list_0)
		{
			try
			{
				XYZ xYZ = atoiKtKmBwN(item4);
				double num10 = Math.Abs(xYZ.DotProduct(((View)DvciEVpN0xm).RightDirection));
				double num11 = Math.Abs(xYZ.DotProduct(((View)DvciEVpN0xm).ViewDirection));
				bool num12 = !(num10 <= num11) && num10 > 0.5;
				bool flag3 = !(num11 < num10) && num11 > 0.5;
				bool flag4 = IEMiKp9XS3U(item4) > num;
				Parameter parameter = ((Element)item4).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				object obj3;
				if (parameter != null)
				{
					obj3 = parameter.AsString();
					if (obj3 != null)
					{
						goto IL_023b;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "";
				goto IL_023b;
				IL_023b:
				string text = ((string)obj3).ToLower();
				bool flag5 = text.Contains("lớp dưới") || text.Contains("lop duoi") || (!string.IsNullOrEmpty(slabSectionSettings_0.TagBottomX) && text.Contains(slabSectionSettings_0.TagBottomX.ToLower())) || (!string.IsNullOrEmpty(slabSectionSettings_0.TagBottomY) && text.Contains(slabSectionSettings_0.TagBottomY.ToLower()));
				bool flag6 = text.Contains("lớp trên") || text.Contains("lop tren") || (!string.IsNullOrEmpty(slabSectionSettings_0.TagTopX) && text.Contains(slabSectionSettings_0.TagTopX.ToLower())) || (!string.IsNullOrEmpty(slabSectionSettings_0.TagTopY) && text.Contains(slabSectionSettings_0.TagTopY.ToLower()));
				bool flag7 = text.Contains("mũ") || text.Contains("mu") || (!string.IsNullOrEmpty(slabSectionSettings_0.TagHatX) && text.Contains(slabSectionSettings_0.TagHatX.ToLower())) || (!string.IsNullOrEmpty(slabSectionSettings_0.TagHatY) && text.Contains(slabSectionSettings_0.TagHatY.ToLower()));
				if (!num12)
				{
					if (!flag3)
					{
						continue;
					}
					slabSectionRebarGroups.DistributionRebars.Add(item4);
					if (!flag5)
					{
						if (!flag6)
						{
							if (!flag7)
							{
								if (!flag4)
								{
									slabSectionRebarGroups.BottomDistRebars.Add(item4);
								}
								else if (!slabSectionSettings_0.IsDoubleLayerMode)
								{
									slabSectionRebarGroups.HatDistRebars.Add(item4);
								}
								else
								{
									slabSectionRebarGroups.TopDistRebars.Add(item4);
								}
							}
							else
							{
								slabSectionRebarGroups.HatDistRebars.Add(item4);
							}
						}
						else
						{
							slabSectionRebarGroups.TopDistRebars.Add(item4);
						}
					}
					else
					{
						slabSectionRebarGroups.BottomDistRebars.Add(item4);
					}
					continue;
				}
				if (!flag5)
				{
					if (!flag6)
					{
						if (!flag7)
						{
							if (!flag4)
							{
								slabSectionRebarGroups.BottomMainRebars.Add(item4);
							}
							else if (!slabSectionSettings_0.IsDoubleLayerMode)
							{
								slabSectionRebarGroups.TopHatRebars.Add(item4);
							}
							else
							{
								slabSectionRebarGroups.TopMainRebars.Add(item4);
							}
						}
						else
						{
							slabSectionRebarGroups.TopHatRebars.Add(item4);
						}
					}
					else
					{
						slabSectionRebarGroups.TopMainRebars.Add(item4);
					}
				}
				else
				{
					slabSectionRebarGroups.BottomMainRebars.Add(item4);
				}
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k($"[Processor] Loi khi phan loai Rebar Id={item4.Id.bqynAg4Pog4()}: {ex.Message}");
			}
		}
		LogHelper.Log($"[Processor] Da phan loai: {slabSectionRebarGroups.BottomMainRebars.Count} thep chu duoi, {slabSectionRebarGroups.TopMainRebars.Count} thep chu tren chay suot, {slabSectionRebarGroups.TopHatRebars.Count} thep mu, {slabSectionRebarGroups.BottomDistRebars.Count} thep phan bo duoi, {slabSectionRebarGroups.TopDistRebars.Count} thep phan bo tren, {slabSectionRebarGroups.HatDistRebars.Count} thep phan bo mu");
		return slabSectionRebarGroups;
	}

	private double IEMiKp9XS3U(Rebar rebar_0)
	{
		try
		{
			RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
			IList<Curve> list = shapeDrivenAccessor?.ComputeDrivingCurves();
			if (list != null && list.Count > 0)
			{
				Curve curve = list[0];
				double length = list[0].Length;
				foreach (Curve item in list)
				{
					if (item.Length > length)
					{
						length = item.Length;
						curve = item;
					}
				}
				XYZ xYZ = curve.Evaluate(0.5, normalized: true);
				if (rebar_0.NumberOfBarPositions <= 1)
				{
					return GfNiKFDKcMV(xYZ);
				}
				double num = 0.0;
				int num2 = 0;
				for (int i = 0; i < rebar_0.NumberOfBarPositions; i++)
				{
					Transform barPositionTransform = shapeDrivenAccessor.GetBarPositionTransform(i);
					if (barPositionTransform != null)
					{
						XYZ xyz_ = barPositionTransform.OfPoint(xYZ);
						num += GfNiKFDKcMV(xyz_);
						num2++;
					}
				}
				if (num2 > 0)
				{
					return num / (double)num2;
				}
			}
		}
		catch
		{
		}
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)DvciEVpN0xm);
		if (boundingBoxXYZ == null)
		{
			return 0.0;
		}
		return (GfNiKFDKcMV(boundingBoxXYZ.Min) + GfNiKFDKcMV(boundingBoxXYZ.Max)) / 2.0;
	}

	private XYZ atoiKtKmBwN(Rebar rebar_0)
	{
		XYZ result = XYZ.BasisX;
		try
		{
			IList<Curve> list = rebar_0.GetShapeDrivenAccessor().ComputeDrivingCurves();
			if (list != null && list.Count > 0)
			{
				Curve curve = null;
				double num = 0.0;
				foreach (Curve item in list)
				{
					if (item.Length > num)
					{
						num = item.Length;
						curve = item;
					}
				}
				if (curve != null)
				{
					result = ((!(curve is Line line)) ? (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize() : line.Direction.Normalize());
				}
			}
		}
		catch
		{
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)DvciEVpN0xm);
				if (boundingBoxXYZ != null)
				{
					XYZ vec = boundingBoxXYZ.Max - boundingBoxXYZ.Min;
					result = boundingBoxXYZ.Transform.OfVector(vec).Normalize();
				}
			}
			catch
			{
			}
		}
		return result;
	}

	internal static bool k4uZsYQLo8Fk2BLcPyJx()
	{
		return Pv7vRTQL4NxVI19gyThw == null;
	}
}
