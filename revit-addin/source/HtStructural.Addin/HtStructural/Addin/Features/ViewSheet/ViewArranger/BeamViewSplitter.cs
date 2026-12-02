using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.ViewSheet.ViewArranger;

using Parameter = Autodesk.Revit.DB.Parameter;

using View = Autodesk.Revit.DB.View;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class BeamViewSplitter
{
	public class pBrtsAPZV3U7uFZbpEI5
	{
		[CompilerGenerated]
		private double QyTPZnVuhXs;

		[CompilerGenerated]
		private double noWPZsdh0Sp;

		[CompilerGenerated]
		private double hfDPZHvQaDZ;

		[CompilerGenerated]
		private double AFvPZUA7r8m;

		[CompilerGenerated]
		private double oMrPZLbbQRQ;

		[CompilerGenerated]
		private double TZ2PZCgyOc3;

		[CompilerGenerated]
		private bool CPpPZidHxhE;

		[CompilerGenerated]
		private bool bvoPZew4D6T;

		[CompilerGenerated]
		private string EFlPZl0bSl9;

		[CompilerGenerated]
		private string WBhPZMr5rMD;

		[CompilerGenerated]
		private List<FamilyInstance> bJ6PZ9aRRZW = new List<FamilyInstance>();

		private static object yZtShK0xnNVZrFica5uG;

		public double StartX
		{
			[CompilerGenerated]
			get
			{
				return QyTPZnVuhXs;
			}
			[CompilerGenerated]
			set
			{
				QyTPZnVuhXs = value;
			}
		}

		public double EndX
		{
			[CompilerGenerated]
			get
			{
				return noWPZsdh0Sp;
			}
			[CompilerGenerated]
			set
			{
				noWPZsdh0Sp = value;
			}
		}

		public double LeftFaceX
		{
			[CompilerGenerated]
			get
			{
				return hfDPZHvQaDZ;
			}
			[CompilerGenerated]
			set
			{
				hfDPZHvQaDZ = value;
			}
		}

		public double RightFaceX
		{
			[CompilerGenerated]
			get
			{
				return AFvPZUA7r8m;
			}
			[CompilerGenerated]
			set
			{
				AFvPZUA7r8m = value;
			}
		}

		public double BreakLeftX
		{
			[CompilerGenerated]
			get
			{
				return oMrPZLbbQRQ;
			}
			[CompilerGenerated]
			set
			{
				oMrPZLbbQRQ = value;
			}
		}

		public double BreakRightX
		{
			[CompilerGenerated]
			get
			{
				return TZ2PZCgyOc3;
			}
			[CompilerGenerated]
			set
			{
				TZ2PZCgyOc3 = value;
			}
		}

		public bool HasLeftBreak
		{
			[CompilerGenerated]
			get
			{
				return CPpPZidHxhE;
			}
			[CompilerGenerated]
			set
			{
				CPpPZidHxhE = value;
			}
		}

		public bool HasRightBreak
		{
			[CompilerGenerated]
			get
			{
				return bvoPZew4D6T;
			}
			[CompilerGenerated]
			set
			{
				bvoPZew4D6T = value;
			}
		}

		public string ViewName
		{
			[CompilerGenerated]
			get
			{
				return EFlPZl0bSl9;
			}
			[CompilerGenerated]
			set
			{
				EFlPZl0bSl9 = value;
			}
		}

		public string TitleOnSheet
		{
			[CompilerGenerated]
			get
			{
				return WBhPZMr5rMD;
			}
			[CompilerGenerated]
			set
			{
				WBhPZMr5rMD = value;
			}
		}

		public List<FamilyInstance> SegmentBeams
		{
			[CompilerGenerated]
			get
			{
				return bJ6PZ9aRRZW;
			}
			[CompilerGenerated]
			set
			{
				bJ6PZ9aRRZW = value;
			}
		}

		internal static bool vdmmwl0xstkfqmDCA5FD()
		{
			return yZtShK0xnNVZrFica5uG == null;
		}
	}

	public class MbrNI9PZx6hdUZtyICgk
	{
		[CompilerGenerated]
		private double zksPZmB8FGT;

		[CompilerGenerated]
		private double MQQPZjIbyRn;

		[CompilerGenerated]
		private double nTlPZNywnyg;

		[CompilerGenerated]
		private double alLPZcYSBEh;

		internal static object FJ4Yfv0xUqxY79DTUVlP;

		public double StartX
		{
			[CompilerGenerated]
			get
			{
				return zksPZmB8FGT;
			}
			[CompilerGenerated]
			set
			{
				zksPZmB8FGT = value;
			}
		}

		public double EndX
		{
			[CompilerGenerated]
			get
			{
				return MQQPZjIbyRn;
			}
			[CompilerGenerated]
			set
			{
				MQQPZjIbyRn = value;
			}
		}

		public double NextStartX
		{
			[CompilerGenerated]
			get
			{
				return nTlPZNywnyg;
			}
			[CompilerGenerated]
			set
			{
				nTlPZNywnyg = value;
			}
		}

		public double WidthOnSheet
		{
			[CompilerGenerated]
			get
			{
				return alLPZcYSBEh;
			}
			[CompilerGenerated]
			set
			{
				alLPZcYSBEh = value;
			}
		}

		internal static bool wAq0Qo0xLevX9sqYuDoS()
		{
			return FJ4Yfv0xUqxY79DTUVlP == null;
		}
	}

	private readonly Document a3oLLi4yQ8H;

	private string YwRLLemI4kk = "c:\\Temp\\HtRebarLog.txt";

	private static object dpNqIVwXXyUWj9Equ0MQ;

	public BeamViewSplitter(Document document_1)
	{
		a3oLLi4yQ8H = document_1;
	}

	private void Log(string message)
	{
		try
		{
			File.AppendAllText(YwRLLemI4kk, $"{DateTime.Now:HH:mm:ss} {message}\n");
		}
		catch
		{
		}
	}

	public List<ElementId> rE1LUd0SZ64(View view_0, double double_0, double double_1, double double_2, FamilySymbol familySymbol_0, string string_1, bool bool_0 = false)
	{
		if (!bool_0)
		{
			List<ElementId> list = new List<ElementId>();
			using Transaction transaction = new Transaction(a3oLLi4yQ8H, "Split View");
			transaction.Start();
			try
			{
				double num = UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
				double num2 = UnitUtils.ConvertToInternalUnits(double_1, UnitTypeId.Millimeters);
				view_0.GetCropRegionShapeManager();
				if (!view_0.CropBoxActive || !view_0.CropBoxVisible)
				{
					view_0.CropBoxActive = true;
					view_0.CropBoxVisible = true;
				}
				double double_3 = 0.0;
				double kJePZv9AnYs = 0.0;
				double double_4 = 0.0;
				double double_5 = 0.0;
				if (!VmyLLClRmgY(view_0, out double_3, out kJePZv9AnYs, out double_4, out double_5))
				{
					BoundingBoxXYZ cropBox = view_0.CropBox;
					double_3 = cropBox.Min.X;
					kJePZv9AnYs = cropBox.Max.X;
					double_4 = cropBox.Min.Y;
					double_5 = cropBox.Max.Y;
				}
				if (kJePZv9AnYs - double_3 > num)
				{
					List<Grid> list2 = new FilteredElementCollector(a3oLLi4yQ8H, view_0.Id).OfCategory(BuiltInCategory.OST_Grids).WhereElementIsNotElementType().Cast<Grid>()
						.ToList();
					List<FamilyInstance> list3 = new FilteredElementCollector(a3oLLi4yQ8H, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().Cast<FamilyInstance>()
						.ToList();
					List<(double, ElementId, string)> list4 = new List<(double, ElementId, string)>();
					_ = view_0.CropBox.Transform;
					Transform inverse = view_0.CropBox.Transform.Inverse;
					foreach (Grid item3 in list2)
					{
						if (item3.Curve is Line line)
						{
							XYZ xYZ = inverse.OfPoint(line.GetEndPoint(0));
							XYZ xYZ2 = inverse.OfPoint(line.GetEndPoint(1));
							if (Math.Abs(xYZ.X - xYZ2.X) < 0.01)
							{
								list4.Add((xYZ.X, item3.Id, "Grid"));
							}
						}
					}
					foreach (FamilyInstance item4 in list3)
					{
						if (item4.Location is LocationPoint locationPoint)
						{
							XYZ xYZ3 = inverse.OfPoint(locationPoint.Point);
							list4.Add((xYZ3.X, item4.Id, "Column"));
						}
					}
					list4 = list4.OrderBy(((double X, ElementId Id, string Type) r) => r.X).ToList();
					double num3 = double_5;
					double num4 = double_4;
					List<(double, double)> list5 = new List<(double, double)>();
					double zI8PZbpKu9Y = double_3;
					double num5 = UnitUtils.ConvertToInternalUnits(1500.0, UnitTypeId.Millimeters);
					while (!(zI8PZbpKu9Y >= kJePZv9AnYs))
					{
						double pL9PZG5xvfj = zI8PZbpKu9Y + num;
						if (!(pL9PZG5xvfj < kJePZv9AnYs) || !(kJePZv9AnYs - pL9PZG5xvfj > num5))
						{
							list5.Add((kJePZv9AnYs, kJePZv9AnYs));
							break;
						}
						List<(double, ElementId, string)> source = list4.Where(((double X, ElementId Id, string Type) r) => !(r.X <= zI8PZbpKu9Y) && r.X <= pL9PZG5xvfj && r.X < kJePZv9AnYs).ToList();
						double num6 = pL9PZG5xvfj;
						double num7 = pL9PZG5xvfj;
						if (source.Any())
						{
							(double, ElementId, string) tuple = source.Where(((double X, ElementId Id, string Type) r) => r.Type == "Grid").OrderByDescending(((double X, ElementId Id, string Type) r) => r.X).FirstOrDefault();
							(double, ElementId, string) tuple2 = tuple;
							if (tuple2.Item1 != 0.0 || tuple2.Item2 != null || tuple2.Item3 != null)
							{
								num6 = tuple.Item1 + num2;
								num7 = tuple.Item1 - num2;
							}
							else
							{
								(double, ElementId, string) tuple3 = source.OrderByDescending(((double X, ElementId Id, string Type) r) => r.X).FirstOrDefault();
								tuple2 = tuple3;
								if (tuple2.Item1 != 0.0 || tuple2.Item2 != null || tuple2.Item3 != null)
								{
									num6 = tuple3.Item1 + num2;
									num7 = tuple3.Item1 - num2;
								}
							}
						}
						if (num6 > zI8PZbpKu9Y + 0.1)
						{
							if (!(num7 > zI8PZbpKu9Y + 0.1))
							{
								num7 = zI8PZbpKu9Y + 0.1;
							}
						}
						else
						{
							num6 = pL9PZG5xvfj;
							num7 = pL9PZG5xvfj;
						}
						if (num6 < kJePZv9AnYs)
						{
							list5.Add((num6, num7));
							zI8PZbpKu9Y = num7;
							continue;
						}
						list5.Add((kJePZv9AnYs, kJePZv9AnYs));
						break;
					}
					int count = list5.Count;
					if (count > 1)
					{
						double num8 = double_3;
						double num9 = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
						double num10 = UnitUtils.ConvertToInternalUnits(double_2, UnitTypeId.Millimeters);
						Dictionary<ElementId, List<ElementId>> dictionary = new Dictionary<ElementId, List<ElementId>>();
						for (int num11 = 0; num11 < count; num11++)
						{
							(double, double) tuple4 = list5[num11];
							double item = tuple4.Item1;
							double item2 = tuple4.Item2;
							ElementId elementId = view_0.Duplicate(ViewDuplicateOption.AsDependent);
							a3oLLi4yQ8H.Regenerate();
							View view = a3oLLi4yQ8H.GetElement(elementId) as View;
							Parameter parameter = ((Element)view).get_Parameter(BuiltInParameter.VIEWER_VOLUME_OF_INTEREST_CROP);
							if (parameter != null && parameter.AsElementId() != ElementId.InvalidElementId)
							{
								parameter.Set(ElementId.InvalidElementId);
							}
							view.CropBoxActive = true;
							view.CropBoxVisible = true;
							dictionary[elementId] = new List<ElementId>();
							string newValue = $"Part {num11 + 1}";
							string text = "";
							try
							{
								text = string_1.Replace("{OriginalName}", view_0.Name).Replace("{Index}", (num11 + 1).ToString()).Replace("{Total}", count.ToString())
									.Replace("{PartName}", newValue);
								text = text.Replace("/", "-").Replace("\\", "-").Replace(":", "-")
									.Replace("{", "")
									.Replace("}", "")
									.Replace("[", "")
									.Replace("]", "")
									.Replace("|", "-")
									.Replace(";", "-")
									.Replace("<", "")
									.Replace(">", "")
									.Replace("?", "")
									.Replace("~", "")
									.Replace("\"", "")
									.Replace("'", "");
								try
								{
									view.Name = text;
								}
								catch (Autodesk.Revit.Exceptions.ArgumentException)
								{
									view.Name = text + "_Copy" + elementId.ToString();
								}
								Parameter parameter2 = ((Element)view).get_Parameter(BuiltInParameter.VIEW_DESCRIPTION);
								if (parameter2 != null && !parameter2.IsReadOnly)
								{
									parameter2.Set(text);
								}
							}
							catch
							{
							}
							list.Add(elementId);
							Log($"Creating View {num11 + 1}: Start={num8}, End={item}");
							try
							{
								double z = 0.0;
								XYZ point = new XYZ(num8, double_4, z);
								XYZ point2 = new XYZ(item, double_4, z);
								XYZ point3 = new XYZ(item, double_5, z);
								XYZ point4 = new XYZ(num8, double_5, z);
								Transform transform = view.CropBox.Transform;
								XYZ xYZ4 = transform.OfPoint(point);
								XYZ xYZ5 = transform.OfPoint(point2);
								XYZ xYZ6 = transform.OfPoint(point3);
								XYZ xYZ7 = transform.OfPoint(point4);
								CurveLoop cropShape = CurveLoop.Create(new List<Curve>
								{
									Line.CreateBound(xYZ4, xYZ5),
									Line.CreateBound(xYZ5, xYZ6),
									Line.CreateBound(xYZ6, xYZ7),
									Line.CreateBound(xYZ7, xYZ4)
								});
								view.GetCropRegionShapeManager().SetCropShape(cropShape);
							}
							catch (Exception ex2)
							{
								Log($"Failed to SetCropShape for {num11 + 1}: {ex2.Message}");
								BoundingBoxXYZ cropBox2 = view.CropBox;
								cropBox2.Min = new XYZ(num8, double_4, cropBox2.Min.Z);
								cropBox2.Max = new XYZ(item, double_5, cropBox2.Max.Z);
								view.CropBox = cropBox2;
							}
							if (num11 < count - 1 && familySymbol_0 != null)
							{
								if (!familySymbol_0.IsActive)
								{
									familySymbol_0.Activate();
								}
								double x = item - num9;
								XYZ xyz_ = view_0.CropBox.Transform.OfPoint(new XYZ(x, num3 + num10, 0.0));
								XYZ xyz_2 = view_0.CropBox.Transform.OfPoint(new XYZ(x, num4 - num10, 0.0));
								ElementId elementId2 = s4DLLsDwDN1(view, familySymbol_0, xyz_2, xyz_);
								if (elementId2 != ElementId.InvalidElementId)
								{
									dictionary[elementId].Add(elementId2);
								}
							}
							if (num11 > 0 && familySymbol_0 != null)
							{
								if (!familySymbol_0.IsActive)
								{
									familySymbol_0.Activate();
								}
								double x2 = num8 + num9;
								XYZ xyz_3 = view_0.CropBox.Transform.OfPoint(new XYZ(x2, num3 + num10, 0.0));
								XYZ xyz_4 = view_0.CropBox.Transform.OfPoint(new XYZ(x2, num4 - num10, 0.0));
								ElementId elementId3 = s4DLLsDwDN1(view, familySymbol_0, xyz_3, xyz_4);
								if (elementId3 != ElementId.InvalidElementId)
								{
									dictionary[elementId].Add(elementId3);
								}
							}
							num8 = item2;
						}
						List<ElementId> first = dictionary.Values.SelectMany((List<ElementId> result) => result).ToList();
						foreach (KeyValuePair<ElementId, List<ElementId>> item5 in dictionary)
						{
							ElementId key = item5.Key;
							List<ElementId> value = item5.Value;
							List<ElementId> list6 = first.Except(value).ToList();
							if (list6.Any() && a3oLLi4yQ8H.GetElement(key) is View view2)
							{
								try
								{
									view2.HideElements(list6);
								}
								catch (Exception ex3)
								{
									Log("Failed to hide elements in view " + view2.Name + ": " + ex3.Message);
								}
							}
						}
						transaction.Commit();
						return list;
					}
					return list;
				}
				return list;
			}
			catch (Exception ex4)
			{
				transaction.RollBack();
				throw ex4;
			}
		}
		return OY8LLUL7mtI(view_0, double_0, double_1, double_2, familySymbol_0, string_1);
	}

	public List<ElementId> gtFLUpUEoyk(View view_0, IList<pBrtsAPZV3U7uFZbpEI5> ilist_0, double double_0, FamilySymbol familySymbol_0)
	{
		List<ElementId> list = new List<ElementId>();
		if (view_0 == null || ilist_0 == null || ilist_0.Count <= 1)
		{
			return list;
		}
		using (Transaction transaction = new Transaction(a3oLLi4yQ8H, "Split Beam View Exact Segments"))
		{
			transaction.Start();
			try
			{
				if (!view_0.CropBoxActive)
				{
					view_0.CropBoxActive = true;
				}
				double double_1 = 0.0;
				double double_2 = 0.0;
				double double_3 = 0.0;
				double double_4 = 0.0;
				if (!VmyLLClRmgY(view_0, out double_1, out double_2, out double_3, out double_4))
				{
					BoundingBoxXYZ cropBox = view_0.CropBox;
					double_1 = cropBox.Min.X;
					double_2 = cropBox.Max.X;
					double_3 = cropBox.Min.Y;
					double_4 = cropBox.Max.Y;
				}
				for (int i = 0; i < ilist_0.Count; i++)
				{
					pBrtsAPZV3U7uFZbpEI5 pBrtsAPZV3U7uFZbpEI6 = ilist_0[i];
					double num = ((!pBrtsAPZV3U7uFZbpEI6.HasLeftBreak) ? Math.Min(double_1, pBrtsAPZV3U7uFZbpEI6.StartX) : pBrtsAPZV3U7uFZbpEI6.StartX);
					double num2 = ((!pBrtsAPZV3U7uFZbpEI6.HasRightBreak) ? Math.Max(double_2, pBrtsAPZV3U7uFZbpEI6.EndX) : pBrtsAPZV3U7uFZbpEI6.EndX);
					if (!(num2 > num + 0.2))
					{
						num = pBrtsAPZV3U7uFZbpEI6.StartX;
						num2 = pBrtsAPZV3U7uFZbpEI6.EndX;
					}
					ElementId elementId = view_0.Duplicate(ViewDuplicateOption.Duplicate);
					a3oLLi4yQ8H.Regenerate();
					if (!(a3oLLi4yQ8H.GetElement(elementId) is View view))
					{
						continue;
					}
					Parameter parameter = ((Element)view).get_Parameter(BuiltInParameter.VIEWER_VOLUME_OF_INTEREST_CROP);
					if (parameter != null && parameter.AsElementId() != ElementId.InvalidElementId)
					{
						parameter.Set(ElementId.InvalidElementId);
					}
					Parameter parameter2 = ((Element)view).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
					if (parameter2 != null && !parameter2.IsReadOnly)
					{
						parameter2.Set(1);
					}
					view.CropBoxActive = true;
					view.CropBoxVisible = false;
					try
					{
						ViewCropRegionShapeManager cropRegionShapeManager = view.GetCropRegionShapeManager();
						if (cropRegionShapeManager != null && cropRegionShapeManager.ShapeSet)
						{
							cropRegionShapeManager.RemoveCropRegionShape();
						}
					}
					catch
					{
					}
					try
					{
						BoundingBoxXYZ cropBox2 = view.CropBox;
						cropBox2.Min = new XYZ(num, double_3, cropBox2.Min.Z);
						cropBox2.Max = new XYZ(num2, double_4, cropBox2.Max.Z);
						view.CropBox = cropBox2;
					}
					catch
					{
					}
					try
					{
						ViewCropRegionShapeManager cropRegionShapeManager2 = view.GetCropRegionShapeManager();
						if (cropRegionShapeManager2 != null)
						{
							cropRegionShapeManager2.LeftAnnotationCropOffset = ((!pBrtsAPZV3U7uFZbpEI6.HasLeftBreak) ? (75.0 / 508.0) : 0.011482939632545932);
							cropRegionShapeManager2.RightAnnotationCropOffset = ((!pBrtsAPZV3U7uFZbpEI6.HasRightBreak) ? (75.0 / 508.0) : 0.011482939632545932);
							cropRegionShapeManager2.TopAnnotationCropOffset = 0.18044619422572178;
							cropRegionShapeManager2.BottomAnnotationCropOffset = 0.18044619422572178;
						}
					}
					catch
					{
					}
					try
					{
						string text = (pBrtsAPZV3U7uFZbpEI6.ViewName ?? $"{view_0.Name} - Doan {i + 1}").Replace("/", "-").Replace("\\", "-").Replace(":", "-")
							.Replace("{", "")
							.Replace("}", "")
							.Replace("[", "")
							.Replace("]", "")
							.Replace("|", "-")
							.Replace(";", "-")
							.Replace("<", "")
							.Replace(">", "")
							.Replace("?", "")
							.Replace("~", "")
							.Replace("\"", "")
							.Replace("'", "");
						try
						{
							view.Name = text;
						}
						catch
						{
							view.Name = text + $"_{elementId.bqynAg4Pog4()}";
						}
						Parameter parameter3 = ((Element)view).get_Parameter(BuiltInParameter.VIEW_DESCRIPTION);
						if (parameter3 != null && !parameter3.IsReadOnly)
						{
							parameter3.Set(string.IsNullOrWhiteSpace(pBrtsAPZV3U7uFZbpEI6.TitleOnSheet) ? text : pBrtsAPZV3U7uFZbpEI6.TitleOnSheet);
						}
					}
					catch
					{
					}
					list.Add(elementId);
				}
				view_0.CropBoxVisible = false;
				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.RollBack();
				Log("SplitViewByExactSegments error: " + ex.Message);
			}
		}
		return list;
	}

	public void CpmLUthG6Ty(View view_0, pBrtsAPZV3U7uFZbpEI5 pBrtsAPZV3U7uFZbpEI5_0, double double_0, FamilySymbol familySymbol_0)
	{
		if (view_0 == null || pBrtsAPZV3U7uFZbpEI5_0 == null)
		{
			return;
		}
		using Transaction transaction = new Transaction(a3oLLi4yQ8H, "Place Segment BreakLines And Cleanup");
		transaction.Start();
		try
		{
			Transform inverse = view_0.CropBox.Transform.Inverse;
			Transform transform = view_0.CropBox.Transform;
			double num = view_0.CropBox.Max.Y;
			double num2 = view_0.CropBox.Min.Y;
			try
			{
				List<Element> list = ((pBrtsAPZV3U7uFZbpEI5_0.SegmentBeams == null || pBrtsAPZV3U7uFZbpEI5_0.SegmentBeams.Count <= 0) ? new FilteredElementCollector(a3oLLi4yQ8H, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements()
					.ToList() : pBrtsAPZV3U7uFZbpEI5_0.SegmentBeams.Cast<Element>().ToList());
				double num3 = double.MaxValue;
				double num4 = double.MinValue;
				foreach (Element item in list)
				{
					BoundingBoxXYZ boundingBoxXYZ = item?.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						XYZ xYZ = inverse.OfPoint(boundingBoxXYZ.Min);
						XYZ xYZ2 = inverse.OfPoint(boundingBoxXYZ.Max);
						num3 = Math.Min(num3, Math.Min(xYZ.Y, xYZ2.Y));
						num4 = Math.Max(num4, Math.Max(xYZ.Y, xYZ2.Y));
					}
				}
				if (num4 > num3 + 0.1)
				{
					num2 = num3;
					num = num4;
				}
			}
			catch
			{
			}
			double num5 = UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
			HashSet<ElementId> hashSet = new HashSet<ElementId>();
			if (pBrtsAPZV3U7uFZbpEI5_0.HasRightBreak && familySymbol_0 != null)
			{
				if (!familySymbol_0.IsActive)
				{
					familySymbol_0.Activate();
				}
				double x = ((Math.Abs(pBrtsAPZV3U7uFZbpEI5_0.BreakRightX) <= 1E-06) ? (pBrtsAPZV3U7uFZbpEI5_0.EndX - 0.19685039370078738) : pBrtsAPZV3U7uFZbpEI5_0.BreakRightX);
				XYZ xyz_ = transform.OfPoint(new XYZ(x, num + num5, 0.0));
				XYZ xyz_2 = transform.OfPoint(new XYZ(x, num2 - num5, 0.0));
				ElementId elementId = s4DLLsDwDN1(view_0, familySymbol_0, xyz_2, xyz_);
				if (elementId != ElementId.InvalidElementId)
				{
					hashSet.Add(elementId);
				}
			}
			if (pBrtsAPZV3U7uFZbpEI5_0.HasLeftBreak && familySymbol_0 != null)
			{
				if (!familySymbol_0.IsActive)
				{
					familySymbol_0.Activate();
				}
				double x2 = ((Math.Abs(pBrtsAPZV3U7uFZbpEI5_0.BreakLeftX) <= 1E-06) ? (pBrtsAPZV3U7uFZbpEI5_0.StartX + 0.19685039370078738) : pBrtsAPZV3U7uFZbpEI5_0.BreakLeftX);
				XYZ xyz_3 = transform.OfPoint(new XYZ(x2, num + num5, 0.0));
				XYZ xyz_4 = transform.OfPoint(new XYZ(x2, num2 - num5, 0.0));
				ElementId elementId2 = s4DLLsDwDN1(view_0, familySymbol_0, xyz_3, xyz_4);
				if (elementId2 != ElementId.InvalidElementId)
				{
					hashSet.Add(elementId2);
				}
			}
			double num6;
			if (pBrtsAPZV3U7uFZbpEI5_0.HasLeftBreak)
			{
				num6 = ((!(Math.Abs(pBrtsAPZV3U7uFZbpEI5_0.LeftFaceX) <= 1E-06)) ? (pBrtsAPZV3U7uFZbpEI5_0.LeftFaceX - 0.15) : (pBrtsAPZV3U7uFZbpEI5_0.StartX - 0.05));
			}
			else
			{
				num6 = pBrtsAPZV3U7uFZbpEI5_0.StartX - 1.5;
			}
			double num7;
			if (pBrtsAPZV3U7uFZbpEI5_0.HasRightBreak)
			{
				num7 = ((Math.Abs(pBrtsAPZV3U7uFZbpEI5_0.RightFaceX) <= 1E-06) ? (pBrtsAPZV3U7uFZbpEI5_0.EndX + 0.05) : (pBrtsAPZV3U7uFZbpEI5_0.RightFaceX + 0.15));
			}
			else
			{
				num7 = pBrtsAPZV3U7uFZbpEI5_0.EndX + 1.0;
			}
			double num8 = ((Math.Abs(pBrtsAPZV3U7uFZbpEI5_0.LeftFaceX) <= 1E-06) ? (pBrtsAPZV3U7uFZbpEI5_0.StartX + 0.05) : (pBrtsAPZV3U7uFZbpEI5_0.LeftFaceX - 0.05));
			double num9 = ((Math.Abs(pBrtsAPZV3U7uFZbpEI5_0.RightFaceX) <= 1E-06) ? (pBrtsAPZV3U7uFZbpEI5_0.EndX - 0.05) : (pBrtsAPZV3U7uFZbpEI5_0.RightFaceX + 0.05));
			List<ElementId> list2 = new List<ElementId>();
			foreach (Element item2 in new FilteredElementCollector(a3oLLi4yQ8H, view_0.Id).WhereElementIsNotElementType().ToElements())
			{
				if (item2 == null || !item2.IsValidObject || hashSet.Contains(item2.Id))
				{
					continue;
				}
				bool flag = item2.Category != null && item2.Category.Id.bqynAg4Pog4() == -2000278L;
				bool flag2 = item2 is IndependentTag || item2 is MultiReferenceAnnotation || item2 is SpotDimension || item2 is Dimension;
				if (!(flag | flag2))
				{
					continue;
				}
				try
				{
					BoundingBoxXYZ boundingBoxXYZ2 = item2.get_BoundingBox(view_0) ?? item2.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 != null)
					{
						XYZ xYZ3 = inverse.OfPoint(0.5 * (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max));
						double num10 = (flag ? num8 : num6);
						double num11 = (flag ? num9 : num7);
						if ((!(xYZ3.X >= num10) || !(xYZ3.X <= num11)) && item2.CanBeHidden(view_0))
						{
							list2.Add(item2.Id);
						}
					}
				}
				catch
				{
				}
			}
			if (list2.Count > 0)
			{
				try
				{
					view_0.HideElements(list2);
				}
				catch
				{
				}
			}
			Parameter parameter = ((Element)view_0).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(1);
			}
			try
			{
				ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
				if (cropRegionShapeManager != null)
				{
					cropRegionShapeManager.LeftAnnotationCropOffset = (pBrtsAPZV3U7uFZbpEI5_0.HasLeftBreak ? 0.011482939632545932 : (75.0 / 508.0));
					cropRegionShapeManager.RightAnnotationCropOffset = ((!pBrtsAPZV3U7uFZbpEI5_0.HasRightBreak) ? (75.0 / 508.0) : 0.011482939632545932);
					cropRegionShapeManager.TopAnnotationCropOffset = 0.18044619422572178;
					cropRegionShapeManager.BottomAnnotationCropOffset = 0.18044619422572178;
				}
			}
			catch
			{
			}
			view_0.CropBoxVisible = false;
			transaction.Commit();
		}
		catch (Exception ex)
		{
			transaction.RollBack();
			Log("PlaceBreakLinesAndCleanupSegmentView error: " + ex.Message);
		}
	}

	public List<MbrNI9PZx6hdUZtyICgk> RKqLUzDI6Fx(View view_0, double double_0, double double_1)
	{
		List<MbrNI9PZx6hdUZtyICgk> list = new List<MbrNI9PZx6hdUZtyICgk>();
		if (view_0 != null)
		{
			try
			{
				double num = UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
				double num2 = UnitUtils.ConvertToInternalUnits(double_1, UnitTypeId.Millimeters);
				double double_2 = 0.0;
				double tBTPZQYu73G = 0.0;
				double double_3 = 0.0;
				double double_4 = 0.0;
				if (!VmyLLClRmgY(view_0, out double_2, out tBTPZQYu73G, out double_3, out double_4))
				{
					BoundingBoxXYZ cropBox = view_0.CropBox;
					if (cropBox != null)
					{
						double_2 = cropBox.Min.X;
						tBTPZQYu73G = cropBox.Max.X;
						double_3 = cropBox.Min.Y;
						double_4 = cropBox.Max.Y;
					}
				}
				double num3 = tBTPZQYu73G - double_2;
				if (!(num3 > num))
				{
					double widthOnSheet = num3 / (double)view_0.Scale + 25.0 / 381.0;
					list.Add(new MbrNI9PZx6hdUZtyICgk
					{
						StartX = double_2,
						EndX = tBTPZQYu73G,
						NextStartX = tBTPZQYu73G,
						WidthOnSheet = widthOnSheet
					});
					return list;
				}
				List<Grid> list2 = new FilteredElementCollector(a3oLLi4yQ8H, view_0.Id).OfCategory(BuiltInCategory.OST_Grids).WhereElementIsNotElementType().Cast<Grid>()
					.ToList();
				List<FamilyInstance> list3 = new FilteredElementCollector(a3oLLi4yQ8H, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().Cast<FamilyInstance>()
					.ToList();
				List<(double, ElementId, string)> list4 = new List<(double, ElementId, string)>();
				Transform inverse = view_0.CropBox.Transform.Inverse;
				foreach (Grid item3 in list2)
				{
					if (item3.Curve is Line line)
					{
						XYZ xYZ = inverse.OfPoint(line.GetEndPoint(0));
						XYZ xYZ2 = inverse.OfPoint(line.GetEndPoint(1));
						if (Math.Abs(xYZ.X - xYZ2.X) < 0.01)
						{
							list4.Add((xYZ.X, item3.Id, "Grid"));
						}
					}
				}
				foreach (FamilyInstance item4 in list3)
				{
					if (item4.Location is LocationPoint locationPoint)
					{
						XYZ xYZ3 = inverse.OfPoint(locationPoint.Point);
						list4.Add((xYZ3.X, item4.Id, "Column"));
					}
				}
				list4 = list4.OrderBy(((double X, ElementId Id, string Type) r) => r.X).ToList();
				List<(double, double)> list5 = new List<(double, double)>();
				double kMiPZwNLCGs = double_2;
				double num4 = UnitUtils.ConvertToInternalUnits(1500.0, UnitTypeId.Millimeters);
				while (!(kMiPZwNLCGs >= tBTPZQYu73G))
				{
					double ouqPZrmlKA3 = kMiPZwNLCGs + num;
					if (!(ouqPZrmlKA3 < tBTPZQYu73G) || !(tBTPZQYu73G - ouqPZrmlKA3 > num4))
					{
						list5.Add((tBTPZQYu73G, tBTPZQYu73G));
						break;
					}
					List<(double, ElementId, string)> source = list4.Where(((double X, ElementId Id, string Type) r) => !(r.X <= kMiPZwNLCGs) && r.X <= ouqPZrmlKA3 && r.X < tBTPZQYu73G).ToList();
					double num5 = ouqPZrmlKA3;
					double num6 = ouqPZrmlKA3;
					if (source.Any())
					{
						(double, ElementId, string) tuple = source.Where(((double X, ElementId Id, string Type) r) => r.Type == "Grid").OrderByDescending(((double X, ElementId Id, string Type) r) => r.X).FirstOrDefault();
						(double, ElementId, string) tuple2 = tuple;
						if (tuple2.Item1 != 0.0 || tuple2.Item2 != null || tuple2.Item3 != null)
						{
							num5 = tuple.Item1 + num2;
							num6 = tuple.Item1 - num2;
						}
						else
						{
							(double, ElementId, string) tuple3 = source.OrderByDescending(((double X, ElementId Id, string Type) r) => r.X).FirstOrDefault();
							tuple2 = tuple3;
							if (tuple2.Item1 != 0.0 || tuple2.Item2 != null || tuple2.Item3 != null)
							{
								num5 = tuple3.Item1 + num2;
								num6 = tuple3.Item1 - num2;
							}
						}
					}
					if (num5 > kMiPZwNLCGs + 0.1)
					{
						if (!(num6 > kMiPZwNLCGs + 0.1))
						{
							num6 = kMiPZwNLCGs + 0.1;
						}
					}
					else
					{
						num5 = ouqPZrmlKA3;
						num6 = ouqPZrmlKA3;
					}
					if (num5 < tBTPZQYu73G)
					{
						list5.Add((num5, num6));
						kMiPZwNLCGs = num6;
						continue;
					}
					list5.Add((tBTPZQYu73G, tBTPZQYu73G));
					break;
				}
				double num7 = double_2;
				for (int num8 = 0; num8 < list5.Count; num8++)
				{
					(double, double) tuple4 = list5[num8];
					double item = tuple4.Item1;
					double item2 = tuple4.Item2;
					double widthOnSheet2 = (item - num7) / (double)view_0.Scale + 25.0 / 381.0;
					list.Add(new MbrNI9PZx6hdUZtyICgk
					{
						StartX = num7,
						EndX = item,
						NextStartX = item2,
						WidthOnSheet = widthOnSheet2
					});
					num7 = item2;
				}
			}
			catch (Exception ex)
			{
				Log("GetSplitSegments error: " + ex.Message);
				double num9 = ((view_0.CropBox == null) ? 1.0 : (view_0.CropBox.Max.X - view_0.CropBox.Min.X));
				double widthOnSheet3 = num9 / (double)view_0.Scale + 25.0 / 381.0;
				list.Add(new MbrNI9PZx6hdUZtyICgk
				{
					StartX = 0.0,
					EndX = num9,
					NextStartX = num9,
					WidthOnSheet = widthOnSheet3
				});
			}
			return list;
		}
		return list;
	}

	public List<double> s5MLLVAgSPU(View view_0, double double_0, double double_1)
	{
		return (from s in RKqLUzDI6Fx(view_0, double_0, double_1)
			select s.WidthOnSheet).ToList();
	}

	public static Dictionary<int, List<ElementId>> XbxLLnlnf50(View view_0, List<MbrNI9PZx6hdUZtyICgk> list_0, List<View> list_1)
	{
		Dictionary<int, List<ElementId>> dictionary = new Dictionary<int, List<ElementId>>();
		for (int i = 0; i < list_0.Count; i++)
		{
			dictionary[i] = new List<ElementId>();
		}
		if (view_0 == null || list_0.Count == 0 || list_1.Count == 0)
		{
			return dictionary;
		}
		try
		{
			Transform inverse = view_0.CropBox.Transform.Inverse;
			foreach (View item in list_1)
			{
				if (item.Origin == null)
				{
					continue;
				}
				double x = inverse.OfPoint(item.Origin).X;
				int num = -1;
				double num2 = double.MaxValue;
				for (int j = 0; j < list_0.Count; j++)
				{
					double startX = list_0[j].StartX;
					double endX = list_0[j].EndX;
					if (x < startX - 0.01 || !(x <= endX + 0.01))
					{
						double num3 = 0.0;
						if (x >= startX)
						{
							if (x > endX)
							{
								num3 = x - endX;
							}
						}
						else
						{
							num3 = startX - x;
						}
						if (num3 < num2)
						{
							num2 = num3;
							num = j;
						}
						continue;
					}
					num = j;
					break;
				}
				if (num != -1)
				{
					dictionary[num].Add(item.Id);
				}
			}
		}
		catch
		{
			int count = list_1.Count;
			int count2 = list_0.Count;
			for (int k = 0; k < count; k++)
			{
				int key = Math.Min(k * count2 / count, count2 - 1);
				dictionary[key].Add(list_1[k].Id);
			}
		}
		return dictionary;
	}

	private ElementId s4DLLsDwDN1(View view_0, FamilySymbol familySymbol_0, XYZ xyz_0, XYZ xyz_1)
	{
		FamilyPlacementType familyPlacementType = FamilyPlacementType.Invalid;
		ElementId result = ElementId.InvalidElementId;
		try
		{
			familyPlacementType = familySymbol_0.Family.FamilyPlacementType;
			XYZ xYZ = (xyz_0 + xyz_1) / 2.0;
			switch (familyPlacementType)
			{
			default:
				result = a3oLLi4yQ8H.Create.NewFamilyInstance(xYZ, familySymbol_0, view_0).Id;
				Log($"Placed Generic/Other BreakLine at {xYZ}");
				break;
			case FamilyPlacementType.ViewBased:
				result = a3oLLi4yQ8H.Create.NewFamilyInstance(xYZ, familySymbol_0, view_0).Id;
				Log($"Placed ViewBased BreakLine at {xYZ}");
				break;
			case FamilyPlacementType.CurveBasedDetail:
			{
				Line line = Line.CreateBound(xyz_0, xyz_1);
				result = a3oLLi4yQ8H.Create.NewFamilyInstance(line, familySymbol_0, view_0).Id;
				Log($"Placed CurveBasedDetail BreakLine from {xyz_0} to {xyz_1}");
				break;
			}
			}
		}
		catch (Exception ex)
		{
			Log($"Failed PlaceBreakLine: {familyPlacementType} | {ex.Message}");
		}
		return result;
	}

	public void rhuLLHGchoZ(View view_0, ViewSheet viewSheet_0, List<ElementId> list_0, bool bool_0 = false)
	{
		if (viewSheet_0 == null || list_0 == null || !list_0.Any())
		{
			return;
		}
		using Transaction transaction = new Transaction(a3oLLi4yQ8H, "Place Split Views");
		transaction.Start();
		try
		{
			XYZ xYZ = new XYZ(0.0, 0.0, 0.0);
			bool flag = false;
			Viewport viewport = null;
			viewport = new FilteredElementCollector(a3oLLi4yQ8H, viewSheet_0.Id).OfClass(typeof(Viewport)).Cast<Viewport>().ToList()
				.FirstOrDefault((Viewport vp) => vp.ViewId == view_0.Id);
			if (viewport == null)
			{
				xYZ = new XYZ(0.5, 1.5, 0.0);
			}
			else
			{
				xYZ = viewport.GetBoxCenter();
				flag = true;
			}
			double num = 0.15;
			if (bool_0)
			{
				double num2 = xYZ.X;
				double num3 = xYZ.Y;
				if (flag && viewport != null)
				{
					Outline boxOutline = viewport.GetBoxOutline();
					double x = boxOutline.MaximumPoint.X;
					double y = boxOutline.MaximumPoint.Y;
					num2 = x + num;
					num3 = y;
				}
				foreach (ElementId item in list_0)
				{
					if (Viewport.CanAddViewToSheet(a3oLLi4yQ8H, viewSheet_0.Id, item))
					{
						Viewport viewport2 = Viewport.Create(a3oLLi4yQ8H, viewSheet_0.Id, item, new XYZ(num2 + 1.0, num3, 0.0));
						Outline boxOutline2 = viewport2.GetBoxOutline();
						double x2 = boxOutline2.MinimumPoint.X;
						double y2 = boxOutline2.MaximumPoint.Y;
						double num4 = boxOutline2.MaximumPoint.X - boxOutline2.MinimumPoint.X;
						double num5 = num2 - x2;
						double num6 = num3 - y2;
						XYZ boxCenter = viewport2.GetBoxCenter();
						viewport2.SetBoxCenter(new XYZ(boxCenter.X + num5, boxCenter.Y + num6, 0.0));
						num2 += num4 + num;
					}
				}
			}
			else
			{
				double num7 = xYZ.Y;
				double x3 = xYZ.X;
				if (flag && viewport != null)
				{
					Outline boxOutline3 = viewport.GetBoxOutline();
					double y3 = boxOutline3.MinimumPoint.Y;
					x3 = boxOutline3.MinimumPoint.X;
					num7 = y3 - num;
				}
				foreach (ElementId item2 in list_0)
				{
					if (Viewport.CanAddViewToSheet(a3oLLi4yQ8H, viewSheet_0.Id, item2))
					{
						Viewport viewport3 = Viewport.Create(a3oLLi4yQ8H, viewSheet_0.Id, item2, new XYZ(x3 + 1.0, num7, 0.0));
						Outline boxOutline4 = viewport3.GetBoxOutline();
						double x4 = boxOutline4.MinimumPoint.X;
						double y4 = boxOutline4.MaximumPoint.Y;
						double num8 = boxOutline4.MaximumPoint.Y - boxOutline4.MinimumPoint.Y;
						double num9 = x3 - x4;
						double num10 = num7 - y4;
						XYZ boxCenter2 = viewport3.GetBoxCenter();
						viewport3.SetBoxCenter(new XYZ(boxCenter2.X + num9, boxCenter2.Y + num10, 0.0));
						num7 -= num8 + num;
					}
				}
			}
			transaction.Commit();
		}
		catch
		{
			transaction.RollBack();
		}
	}

	private List<ElementId> OY8LLUL7mtI(View view_0, double double_0, double double_1, double double_2, FamilySymbol familySymbol_0, string string_1)
	{
		List<ElementId> list = new List<ElementId>();
		using Transaction transaction = new Transaction(a3oLLi4yQ8H, "Split Column View");
		transaction.Start();
		try
		{
			double num = UnitUtils.ConvertToInternalUnits(double_1, UnitTypeId.Millimeters);
			double num2 = UnitUtils.ConvertToInternalUnits(double_2, UnitTypeId.Millimeters);
			double num3 = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
			double num4 = UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
			if (!view_0.CropBoxActive)
			{
				view_0.CropBoxActive = true;
				view_0.CropBoxVisible = true;
				a3oLLi4yQ8H.Regenerate();
			}
			double double_3 = 0.0;
			double double_4 = 0.0;
			double double_5 = 0.0;
			double qSEPZPCBWGj = 0.0;
			if (!VmyLLClRmgY(view_0, out double_3, out double_4, out double_5, out qSEPZPCBWGj))
			{
				BoundingBoxXYZ cropBox = view_0.CropBox;
				double_5 = cropBox.Min.Y;
				qSEPZPCBWGj = cropBox.Max.Y;
				double_3 = cropBox.Min.X;
				double_4 = cropBox.Max.X;
			}
			if (qSEPZPCBWGj - double_5 > num4)
			{
				List<Level> list2 = (from Level l in new FilteredElementCollector(a3oLLi4yQ8H).OfClass(typeof(Level))
					orderby l.Elevation
					select l).ToList();
				Transform transform = view_0.CropBox.Transform;
				List<(double, Level)> list3 = new List<(double, Level)>();
				foreach (Level item3 in list2)
				{
					XYZ point = new XYZ(0.0, 0.0, item3.Elevation);
					XYZ xYZ = transform.Inverse.OfPoint(point);
					if (xYZ.Y > double_5 + 0.1 && xYZ.Y < qSEPZPCBWGj - 0.1)
					{
						list3.Add((xYZ.Y, item3));
					}
				}
				List<(double, double)> list4 = new List<(double, double)>();
				double UhjPZZB3F78 = double_5;
				double num5 = UnitUtils.ConvertToInternalUnits(1500.0, UnitTypeId.Millimeters);
				while (!(UhjPZZB3F78 >= qSEPZPCBWGj))
				{
					double E7VPZJuw6os = UhjPZZB3F78 + num4;
					if (!(E7VPZJuw6os < qSEPZPCBWGj) || !(qSEPZPCBWGj - E7VPZJuw6os > num5))
					{
						list4.Add((qSEPZPCBWGj, qSEPZPCBWGj));
						break;
					}
					List<(double, Level)> source = list3.Where(((double Y, Level Lvl) l) => !(l.Y <= UhjPZZB3F78) && l.Y <= E7VPZJuw6os && l.Y < qSEPZPCBWGj).OrderByDescending(((double Y, Level Lvl) l) => l.Y).ToList();
					double num6 = E7VPZJuw6os;
					double num7 = E7VPZJuw6os;
					if (source.Any())
					{
						(double, Level) tuple = source.First();
						num6 = tuple.Item1 + num;
						num7 = tuple.Item1 - num;
					}
					if (num6 > UhjPZZB3F78 + 0.1)
					{
						if (!(num7 > UhjPZZB3F78 + 0.1))
						{
							num7 = UhjPZZB3F78 + 0.1;
						}
					}
					else
					{
						num6 = E7VPZJuw6os;
						num7 = E7VPZJuw6os;
					}
					if (num6 < qSEPZPCBWGj)
					{
						list4.Add((num6, num7));
						UhjPZZB3F78 = num7;
						continue;
					}
					list4.Add((qSEPZPCBWGj, qSEPZPCBWGj));
					break;
				}
				int count = list4.Count;
				if (count > 1)
				{
					double num8 = double_5;
					Dictionary<ElementId, List<ElementId>> dictionary = new Dictionary<ElementId, List<ElementId>>();
					for (int num9 = 0; num9 < count; num9++)
					{
						(double, double) tuple2 = list4[num9];
						double item = tuple2.Item1;
						double item2 = tuple2.Item2;
						double num10 = num8;
						ElementId elementId = view_0.Duplicate(ViewDuplicateOption.AsDependent);
						a3oLLi4yQ8H.Regenerate();
						View view = a3oLLi4yQ8H.GetElement(elementId) as View;
						Parameter parameter = ((Element)view).get_Parameter(BuiltInParameter.VIEWER_VOLUME_OF_INTEREST_CROP);
						if (parameter != null && parameter.AsElementId() != ElementId.InvalidElementId)
						{
							parameter.Set(ElementId.InvalidElementId);
						}
						view.CropBoxActive = true;
						view.CropBoxVisible = true;
						dictionary[elementId] = new List<ElementId>();
						string newValue = $"Part {num9 + 1}";
						try
						{
							string newValue2 = "";
							if (string_1.Contains("{Mark}"))
							{
								newValue2 = JLaLLLCdGwW(view_0, bool_0: true);
							}
							string text = string_1.Replace("{OriginalName}", view_0.Name).Replace("{Index}", (num9 + 1).ToString()).Replace("{Total}", count.ToString())
								.Replace("{PartName}", newValue)
								.Replace("{Mark}", newValue2);
							text = text.Replace("/", "-").Replace("\\", "-").Replace(":", "-")
								.Replace("{", "")
								.Replace("}", "")
								.Replace("[", "")
								.Replace("]", "")
								.Replace("|", "-")
								.Replace(";", "-")
								.Replace("<", "")
								.Replace(">", "")
								.Replace("?", "")
								.Replace("~", "")
								.Replace("\"", "")
								.Replace("'", "");
							try
							{
								view.Name = text;
							}
							catch
							{
								view.Name = text + $"_Copy{elementId}";
							}
						}
						catch
						{
						}
						list.Add(elementId);
						try
						{
							BoundingBoxXYZ cropBox2 = view.CropBox;
							cropBox2.Min = new XYZ(double_3, num10, cropBox2.Min.Z);
							cropBox2.Max = new XYZ(double_4, item, cropBox2.Max.Z);
							view.CropBox = cropBox2;
						}
						catch (Exception ex)
						{
							Log($"Failed Box Property for Column {num9 + 1}: {ex.Message}. Trying SetCropShape...");
							try
							{
								double z = 0.0;
								XYZ point2 = new XYZ(double_3, num10, z);
								XYZ point3 = new XYZ(double_4, num10, z);
								XYZ point4 = new XYZ(double_4, item, z);
								XYZ point5 = new XYZ(double_3, item, z);
								Transform transform2 = view.CropBox.Transform;
								XYZ xYZ2 = transform2.OfPoint(point2);
								XYZ xYZ3 = transform2.OfPoint(point3);
								XYZ xYZ4 = transform2.OfPoint(point4);
								XYZ xYZ5 = transform2.OfPoint(point5);
								List<Curve> curves = new List<Curve>
								{
									Line.CreateBound(xYZ2, xYZ3),
									Line.CreateBound(xYZ3, xYZ4),
									Line.CreateBound(xYZ4, xYZ5),
									Line.CreateBound(xYZ5, xYZ2)
								};
								view.GetCropRegionShapeManager().SetCropShape(CurveLoop.Create(curves));
							}
							catch (Exception ex2)
							{
								Log($"Failed SetCropShape Column {num9 + 1}: {ex2.Message}");
							}
						}
						if (num9 < count - 1 && familySymbol_0 != null)
						{
							if (!familySymbol_0.IsActive)
							{
								familySymbol_0.Activate();
							}
							double y = item - num3;
							double x = double_3 - num2;
							double x2 = double_4 + num2;
							XYZ xyz_ = view_0.CropBox.Transform.OfPoint(new XYZ(x, y, 0.0));
							XYZ xyz_2 = view_0.CropBox.Transform.OfPoint(new XYZ(x2, y, 0.0));
							ElementId elementId2 = s4DLLsDwDN1(view, familySymbol_0, xyz_2, xyz_);
							if (elementId2 != ElementId.InvalidElementId)
							{
								dictionary[elementId].Add(elementId2);
							}
						}
						if (num9 > 0 && familySymbol_0 != null)
						{
							if (!familySymbol_0.IsActive)
							{
								familySymbol_0.Activate();
							}
							double y2 = num10 + num3;
							double x3 = double_3 - num2;
							double x4 = double_4 + num2;
							XYZ xyz_3 = view_0.CropBox.Transform.OfPoint(new XYZ(x3, y2, 0.0));
							XYZ xyz_4 = view_0.CropBox.Transform.OfPoint(new XYZ(x4, y2, 0.0));
							ElementId elementId3 = s4DLLsDwDN1(view, familySymbol_0, xyz_3, xyz_4);
							if (elementId3 != ElementId.InvalidElementId)
							{
								dictionary[elementId].Add(elementId3);
							}
						}
						num8 = item2;
					}
					List<ElementId> first = dictionary.Values.SelectMany((List<ElementId> result) => result).ToList();
					foreach (KeyValuePair<ElementId, List<ElementId>> item4 in dictionary)
					{
						View view2 = a3oLLi4yQ8H.GetElement(item4.Key) as View;
						List<ElementId> list5 = first.Except(item4.Value).ToList();
						if (view2 != null && list5.Any())
						{
							view2.HideElements(list5);
						}
					}
					transaction.Commit();
					return list;
				}
				return list;
			}
			return list;
		}
		catch (Exception ex3)
		{
			transaction.RollBack();
			Log("Error SplitColumnView: " + ex3.Message);
			throw ex3;
		}
	}

	private string JLaLLLCdGwW(View view_0, bool bool_0)
	{
		try
		{
			BuiltInCategory category = ((!bool_0) ? BuiltInCategory.OST_StructuralFraming : BuiltInCategory.OST_StructuralColumns);
			IList<Element> list = new FilteredElementCollector(a3oLLi4yQ8H, view_0.Id).OfCategory(category).WhereElementIsNotElementType().ToElements();
			if (!list.Any())
			{
				return "";
			}
			Element element = null;
			double num = -1.0;
			foreach (Element item in list)
			{
				double num2 = 0.0;
				if (!bool_0)
				{
					if (item.Location is LocationCurve locationCurve)
					{
						num2 = locationCurve.Curve.Length;
					}
				}
				else
				{
					BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox(view_0);
					if (boundingBoxXYZ != null)
					{
						num2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
					}
				}
				if (num2 > num)
				{
					num = num2;
					element = item;
				}
			}
			if (element == null)
			{
				element = list.First();
			}
			Parameter parameter = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			return (parameter != null) ? parameter.AsString() : "";
		}
		catch (Exception ex)
		{
			Log("Error GetViewMark: " + ex.Message);
			return "";
		}
	}

	private static bool VmyLLClRmgY(View view_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		double_2 = 0.0;
		double_3 = 0.0;
		if (view_0 != null)
		{
			if (view_0.CropBoxActive)
			{
				try
				{
					ViewCropRegionShapeManager cropRegionShapeManager = view_0.GetCropRegionShapeManager();
					if (cropRegionShapeManager != null)
					{
						IList<CurveLoop> cropShape = cropRegionShapeManager.GetCropShape();
						if (cropShape != null && cropShape.Count > 0)
						{
							Transform inverse = view_0.CropBox.Transform.Inverse;
							double num = double.MaxValue;
							double num2 = double.MinValue;
							double num3 = double.MaxValue;
							double num4 = double.MinValue;
							bool flag = false;
							foreach (CurveLoop item in cropShape)
							{
								foreach (Curve item2 in item)
								{
									for (int i = 0; i < 2; i++)
									{
										XYZ endPoint = item2.GetEndPoint(i);
										XYZ xYZ = inverse.OfPoint(endPoint);
										if (!(xYZ.X >= num))
										{
											num = xYZ.X;
										}
										if (!(xYZ.X <= num2))
										{
											num2 = xYZ.X;
										}
										if (!(xYZ.Y >= num3))
										{
											num3 = xYZ.Y;
										}
										if (!(xYZ.Y <= num4))
										{
											num4 = xYZ.Y;
										}
										flag = true;
									}
								}
							}
							if (flag)
							{
								double_0 = num;
								double_1 = num2;
								double_2 = num3;
								double_3 = num4;
								return true;
							}
						}
					}
				}
				catch
				{
				}
				BoundingBoxXYZ cropBox = view_0.CropBox;
				if (cropBox == null)
				{
					return false;
				}
				double_0 = cropBox.Min.X;
				double_1 = cropBox.Max.X;
				double_2 = cropBox.Min.Y;
				double_3 = cropBox.Max.Y;
				return true;
			}
			return false;
		}
		return false;
	}

	internal static bool h1bREWwX0mU9NbgRL7CE()
	{
		return dpNqIVwXXyUWj9Equ0MQ == null;
	}
}
