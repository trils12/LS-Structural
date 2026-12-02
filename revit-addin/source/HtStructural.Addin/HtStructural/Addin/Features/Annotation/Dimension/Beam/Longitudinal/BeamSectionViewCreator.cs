using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class BeamSectionViewCreator
{
	private static object P7QrunwGE3d5wTcvvog6;

	public List<ElementId> CnMUyfFP984(Document document_0, LongitudinalBeamSectionViewModel longitudinalBeamSectionViewModel_0)
	{
		List<ElementId> list = new List<ElementId>();
		if (document_0 == null || longitudinalBeamSectionViewModel_0 == null || longitudinalBeamSectionViewModel_0.BeamGroups == null)
		{
			return list;
		}
		HashSet<string> hashSet = BeamSectionHelper.IsdUSCJnus7(document_0);
		Dictionary<long, CachedBeamInfo> dictionary = new Dictionary<long, CachedBeamInfo>();
		if (longitudinalBeamSectionViewModel_0.CachedBeams != null)
		{
			foreach (CachedBeamInfo cachedBeam in longitudinalBeamSectionViewModel_0.CachedBeams)
			{
				if (cachedBeam != null && cachedBeam.Id != null)
				{
					dictionary[cachedBeam.Id.bqynAg4Pog4()] = cachedBeam;
				}
			}
		}
		ObservableCollection<ViewFamilyType> viewTypes = longitudinalBeamSectionViewModel_0.ViewTypes;
		object obj;
		if (viewTypes != null)
		{
			obj = viewTypes.FirstOrDefault();
			if (obj != null)
			{
				goto IL_0045;
			}
		}
		else
		{
			obj = null;
		}
		obj = longitudinalBeamSectionViewModel_0.DetailTypes?.FirstOrDefault();
		goto IL_0045;
		IL_0045:
		ViewFamilyType viewFamilyType = (ViewFamilyType)obj;
		ObservableCollection<ViewFamilyType> detailTypes = longitudinalBeamSectionViewModel_0.DetailTypes;
		object obj2;
		if (detailTypes != null)
		{
			obj2 = detailTypes.FirstOrDefault();
			if (obj2 != null)
			{
				goto IL_005d;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = longitudinalBeamSectionViewModel_0.ViewTypes?.FirstOrDefault();
		goto IL_005d;
		IL_005d:
		ViewFamilyType viewFamilyType_ = (ViewFamilyType)obj2;
		int num = 0;
		int num2 = 0;
		using (Transaction transaction = new Transaction(document_0, "Tạo Mặt Cắt Dầm"))
		{
			transaction.Start();
			foreach (BeamGroupItem beamGroup in longitudinalBeamSectionViewModel_0.BeamGroups)
			{
				if (beamGroup == null || beamGroup.BeamIds == null || beamGroup.BeamIds.Count == 0)
				{
					continue;
				}
				if (beamGroup.IsCreateCrossSection)
				{
					List<ElementId> list2 = fM9UyIjZOUH(beamGroup.BeamIds, dictionary, longitudinalBeamSectionViewModel_0.DeduplicateMcnBySection);
					int count = list2.Count;
					for (int i = 0; i < count; i++)
					{
						try
						{
							ElementId elementId = list2[i];
							if (document_0.GetElement(elementId) is FamilyInstance { IsValidObject: not false } familyInstance)
							{
								dictionary.TryGetValue(elementId.bqynAg4Pog4(), out var value);
								int int_ = ((count > 1) ? (i + 1) : 0);
								ElementId elementId2 = hfGUyWLbFHY(document_0, familyInstance, longitudinalBeamSectionViewModel_0, value, beamGroup.EffectiveMarkForNaming, int_, hashSet, viewFamilyType_);
								if (elementId2 != ElementId.InvalidElementId)
								{
									list.Add(elementId2);
									num2++;
								}
							}
						}
						catch
						{
						}
					}
				}
				if (!beamGroup.IsCreateLongitudinal)
				{
					continue;
				}
				try
				{
					dictionary.TryGetValue(beamGroup.BeamIds[0].bqynAg4Pog4(), out var value2);
					BeamShopViewOptions iqbqu5UyqBgfZyrupEeg_ = new BeamShopViewOptions
					{
						McdOffsetTop = longitudinalBeamSectionViewModel_0.McdOffsetTop,
						McdOffsetBottom = longitudinalBeamSectionViewModel_0.McdOffsetBottom,
						McdOffsetSide = longitudinalBeamSectionViewModel_0.McdOffsetSide,
						McdFarClipOffset = longitudinalBeamSectionViewModel_0.McdFarClipOffset,
						ScaleMCD = longitudinalBeamSectionViewModel_0.ScaleMCD,
						NamingRule = longitudinalBeamSectionViewModel_0.NamingRule,
						GroupMarkOverride = beamGroup.EffectiveMarkForNaming,
						BeamWidthOverride = ((value2 != null && !(value2.Width <= 0.0)) ? new double?(value2.Width) : ((double?)null)),
						ExistingViewNames = hashSet,
						ReverseMcdX = longitudinalBeamSectionViewModel_0.ReverseMcdX,
						ReverseMcdY = longitudinalBeamSectionViewModel_0.ReverseMcdY,
						SelectedViewTypeX = (longitudinalBeamSectionViewModel_0.SelectedViewTypeX ?? viewFamilyType),
						SelectedViewTypeY = (longitudinalBeamSectionViewModel_0.SelectedViewTypeY ?? viewFamilyType),
						ApplyViewTemplate = false
					};
					ElementId elementId3 = BeamSectionHelper.JKLUS3CRSSJ(document_0, beamGroup.BeamIds, iqbqu5UyqBgfZyrupEeg_);
					if (elementId3 != ElementId.InvalidElementId)
					{
						list.Add(elementId3);
						num++;
					}
				}
				catch
				{
				}
			}
			transaction.Commit();
		}
		longitudinalBeamSectionViewModel_0.LastCreatedMcdCount = num;
		longitudinalBeamSectionViewModel_0.LastCreatedMcnCount = num2;
		return list;
	}

	private static List<ElementId> fM9UyIjZOUH(List<ElementId> list_0, Dictionary<long, CachedBeamInfo> dictionary_0, bool bool_0)
	{
		if (!bool_0 || list_0.Count <= 1)
		{
			return list_0;
		}
		List<ElementId> list = new List<ElementId>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (ElementId item2 in list_0)
		{
			if (dictionary_0 == null || !dictionary_0.TryGetValue(item2.bqynAg4Pog4(), out var value))
			{
				list.Add(item2);
				continue;
			}
			string item = $"{Math.Round(value.Width * 304.8)}x{Math.Round(value.Height * 304.8)}";
			if (hashSet.Add(item))
			{
				list.Add(item2);
			}
		}
		if (list.Count > 0)
		{
			return list;
		}
		return new List<ElementId> { list_0[0] };
	}

	public double uWGUyy1Iqad(FamilyInstance familyInstance_0)
	{
		return BeamSectionHelper.HdhUSxK1Fqb(familyInstance_0);
	}

	public double GetBeamHeight(Element e)
	{
		return BeamSectionHelper.GetBeamHeight(e);
	}

	public double GetBeamWidth(Element e)
	{
		return BeamSectionHelper.GetBeamWidth(e);
	}

	public List<List<CachedBeamInfo>> yQTUySxuGEs(List<CachedBeamInfo> list_0, bool bool_0, bool bool_1 = false, int int_0 = 500)
	{
		return BeamSectionHelper.dWOUSmSuvPp(list_0, bool_0, bool_1, int_0);
	}

	private ElementId hfGUyWLbFHY(Document document_0, FamilyInstance familyInstance_0, LongitudinalBeamSectionViewModel longitudinalBeamSectionViewModel_0, CachedBeamInfo cachedBeamInfo_0, string string_0, int int_0, HashSet<string> hashSet_0, ViewFamilyType viewFamilyType_0)
	{
		if (familyInstance_0.Location is LocationCurve locationCurve)
		{
			if (locationCurve.Curve is Line line)
			{
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				XYZ xYZ = endPoint2 - endPoint;
				if (!xYZ.IsZeroLength())
				{
					XYZ xYZ2 = (endPoint + endPoint2) / 2.0;
					XYZ xYZ3 = xYZ.Normalize();
					bool flag;
					ViewFamilyType viewFamilyType = ((!(flag = Math.Abs(xYZ3.X) > Math.Abs(xYZ3.Y))) ? longitudinalBeamSectionViewModel_0.SelectedDetailTypeY : longitudinalBeamSectionViewModel_0.SelectedDetailTypeX);
					if (viewFamilyType == null)
					{
						viewFamilyType = viewFamilyType_0;
					}
					if (viewFamilyType != null)
					{
						XYZ xYZ4 = xYZ3;
						if (flag && xYZ4.X < 0.0)
						{
							xYZ4 = xYZ4.Negate();
						}
						if (!flag && xYZ4.Y < 0.0)
						{
							xYZ4 = xYZ4.Negate();
						}
						if ((flag && longitudinalBeamSectionViewModel_0.ReverseMcnX) || (!flag && longitudinalBeamSectionViewModel_0.ReverseMcnY))
						{
							xYZ4 = xYZ4.Negate();
						}
						XYZ basisZ = XYZ.BasisZ;
						XYZ xYZ5 = basisZ.CrossProduct(xYZ4);
						if (xYZ5.IsZeroLength())
						{
							xYZ5 = XYZ.BasisX;
						}
						xYZ5 = xYZ5.Normalize();
						BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
						XYZ origin = xYZ2;
						if (boundingBoxXYZ != null)
						{
							XYZ xYZ6 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
							double z = xYZ6.Z;
							double num = xYZ5.DotProduct(xYZ6 - xYZ2);
							origin = new XYZ(xYZ2.X + xYZ5.X * num, xYZ2.Y + xYZ5.Y * num, z);
						}
						Transform identity = Transform.Identity;
						identity.Origin = origin;
						identity.BasisZ = xYZ4;
						identity.BasisY = basisZ;
						identity.BasisX = xYZ5;
						double num2 = ((cachedBeamInfo_0 != null && !(cachedBeamInfo_0.Width <= 0.0)) ? cachedBeamInfo_0.Width : BeamSectionHelper.GetBeamWidth(familyInstance_0));
						double num3 = ((cachedBeamInfo_0 != null && !(cachedBeamInfo_0.Height <= 0.0)) ? cachedBeamInfo_0.Height : BeamSectionHelper.GetBeamHeight(familyInstance_0));
						double num4 = longitudinalBeamSectionViewModel_0.McnOffsetSide / 304.8;
						double num5 = longitudinalBeamSectionViewModel_0.McnOffsetTop / 304.8;
						double num6 = longitudinalBeamSectionViewModel_0.McnOffsetBottom / 304.8;
						double num7 = num2 / 2.0 + num4;
						double num8 = num3 / 2.0;
						double num9 = longitudinalBeamSectionViewModel_0.McnFarClipOffset / 304.8;
						double num10 = 0.0032808398950131233;
						if (!(num7 * 2.0 >= num10) || num3 + num5 + num6 < num10 || !(num9 >= num10))
						{
							return ElementId.InvalidElementId;
						}
						BoundingBoxXYZ boundingBoxXYZ2 = new BoundingBoxXYZ();
						boundingBoxXYZ2.Transform = identity;
						boundingBoxXYZ2.Min = new XYZ(0.0 - num7, 0.0 - (num8 + num6), 0.0);
						boundingBoxXYZ2.Max = new XYZ(num7, num8 + num5, num9);
						ViewSection viewSection = ((viewFamilyType.ViewFamily != ViewFamily.Detail) ? ViewSection.CreateSection(document_0, viewFamilyType.Id, boundingBoxXYZ2) : ViewSection.CreateDetail(document_0, viewFamilyType.Id, boundingBoxXYZ2));
						if (viewSection == null)
						{
							return ElementId.InvalidElementId;
						}
						string text;
						if (string.IsNullOrWhiteSpace(cachedBeamInfo_0?.DoorNumber))
						{
							text = (string.IsNullOrWhiteSpace(string_0) ? familyInstance_0.Name : string_0);
						}
						else
						{
							text = cachedBeamInfo_0.DoorNumber;
						}
						string text2 = (string.IsNullOrWhiteSpace(longitudinalBeamSectionViewModel_0.McnNamingRule) ? "MCN DẦM {Mark}" : longitudinalBeamSectionViewModel_0.McnNamingRule);
						string text3 = ((!text2.Contains("{Mark}")) ? (text2.Trim() + " " + text) : text2.Replace("{Mark}", text));
						if (int_0 > 0)
						{
							text3 = $"{text3} - {int_0}";
						}
						string text4 = BeamSectionHelper.IaKUSeWILFt(text3, hashSet_0);
						try
						{
							viewSection.Name = text4;
						}
						catch
						{
							try
							{
								viewSection.Name = BeamSectionHelper.IaKUSeWILFt(text4 + "_2", hashSet_0);
							}
							catch
							{
							}
						}
						try
						{
							viewSection.CropBoxVisible = false;
						}
						catch
						{
						}
						if (longitudinalBeamSectionViewModel_0.ScaleMCN > 0)
						{
							BeamSectionHelper.lBwUSZsvVk8(document_0, viewSection, longitudinalBeamSectionViewModel_0.ScaleMCN);
						}
						return viewSection.Id;
					}
					return ElementId.InvalidElementId;
				}
				return ElementId.InvalidElementId;
			}
			return ElementId.InvalidElementId;
		}
		return ElementId.InvalidElementId;
	}

	public void w8XUy83ZQNB(Document document_0, List<ElementId> list_0, double double_0, ViewSheet viewSheet_0 = null)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		string text = null;
		string text2 = null;
		bool flag = false;
		using (Transaction transaction = new Transaction(document_0, "Đặt View lên Bản vẽ"))
		{
			transaction.Start();
			try
			{
				ViewSheet viewSheet = viewSheet_0;
				Element element = null;
				if (viewSheet != null)
				{
					element = new FilteredElementCollector(document_0, viewSheet.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().FirstElement();
				}
				else
				{
					element = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().FirstElement();
					if (element != null)
					{
						viewSheet = ViewSheet.Create(document_0, element.Id);
						viewSheet.Name = "Chi tiết Dầm - Auto";
						viewSheet.SheetNumber = "D-" + DateTime.Now.ToString("HHmmss");
					}
					else
					{
						transaction.RollBack();
						flag = true;
					}
				}
				if (!flag)
				{
					double num = 0.25;
					double num2 = 2.8;
					BoundingBoxXYZ boundingBoxXYZ = element?.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						num2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y - 0.2;
					}
					double num3 = num2;
					double num4 = 1.8;
					double num5 = double_0 / 304.8;
					int num6 = 10;
					int num7 = 0;
					int num8 = 0;
					foreach (ElementId item in list_0)
					{
						if (item == ElementId.InvalidElementId)
						{
							continue;
						}
						if (num7 >= num6)
						{
							num7 = 0;
							num8++;
							num3 = num2;
						}
						double num9 = num + (double)(num8 + 1) * num4;
						XYZ point = new XYZ(num9 - 0.5, num3 - 0.2, 0.0);
						if (Viewport.CanAddViewToSheet(document_0, viewSheet.Id, item))
						{
							Viewport viewport = Viewport.Create(document_0, viewSheet.Id, item, point);
							Outline boxOutline = viewport.GetBoxOutline();
							if (boxOutline == null)
							{
								num3 -= 0.5;
							}
							else
							{
								double num10 = boxOutline.MaximumPoint.Y - boxOutline.MinimumPoint.Y;
								double x = boxOutline.MaximumPoint.X;
								double num11 = num9 - x;
								XYZ boxCenter = viewport.GetBoxCenter();
								XYZ boxCenter2 = new XYZ(boxCenter.X + num11, boxCenter.Y, 0.0);
								viewport.SetBoxCenter(boxCenter2);
								num3 -= num10 + num5;
							}
						}
						num7++;
					}
					transaction.Commit();
					text = viewSheet.SheetNumber;
				}
			}
			catch (Exception ex)
			{
				transaction.RollBack();
				text2 = ex.Message;
			}
		}
		if (!flag)
		{
			if (text == null)
			{
				if (text2 != null)
				{
					TaskDialog.Show("Lỗi", string.Format(Strings.Common_Msg_ErrorPrefix, text2));
				}
			}
			else
			{
				TaskDialog.Show("Thành công", string.Format(Strings.Common_Msg_CreatedSheetWithViews, text, list_0.Count));
			}
		}
		else
		{
			TaskDialog.Show("Lỗi", Strings.Common_Msg_NoTitleBlock);
		}
	}

	internal static bool QbrYEbwG4gy5VhqkYblb()
	{
		return P7QrunwGE3d5wTcvvog6 == null;
	}
}
