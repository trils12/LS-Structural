using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Annotation.Dimension.Common;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "DeleteZeroDimension", Text = "Xóa Dim 0", Tooltip = "Sửa dimension có giá trị 0 bằng cách loại bỏ reference trùng lặp và tạo lại dimension", Panel = "Dimension", Order = 15)]
public class DeleteZeroDimensionCommand : IExternalCommand
{
	private static DeleteZeroDimensionWindow? LDDUc2i4A79;

	internal static object ceQea8wTKDBlCteTE9cF;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		try
		{
			UIApplication application = externalCommandData_0.Application;
			if (application == null || application.ActiveUIDocument == null)
			{
				string_0 = Strings.Common_Msg_NoDocOpen;
				return Result.Cancelled;
			}
			if (LDDUc2i4A79 == null || !LDDUc2i4A79.IsLoaded)
			{
				DeleteZeroDimensionHandler deleteZeroDimensionHandler = new DeleteZeroDimensionHandler();
				ExternalEvent E83ZkjGmBR7 = ExternalEvent.Create(deleteZeroDimensionHandler);
				LDDUc2i4A79 = new DeleteZeroDimensionWindow(application, deleteZeroDimensionHandler, E83ZkjGmBR7)
				{
					WindowStartupLocation = WindowStartupLocation.CenterScreen
				};
				nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
				new WindowInteropHelper(LDDUc2i4A79).Owner = mainWindowHandle;
				LDDUc2i4A79.Closed += (object? sender, EventArgs e) =>
				{
					LDDUc2i4A79 = null;
					E83ZkjGmBR7?.Dispose();
				};
				LDDUc2i4A79.Show();
				return Result.Succeeded;
			}
			LDDUc2i4A79.Activate();
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.Message;
			return Result.Failed;
		}
	}

	private bool BtnUcQJCY9r(Dimension dimension_0)
	{
		if (dimension_0 != null)
		{
			if (dimension_0 is SpotDimension)
			{
				return false;
			}
			try
			{
				if (dimension_0.Segments.Size <= 0)
				{
					if (!dimension_0.Value.HasValue || !dimension_0.Value.HasValue)
					{
						try
						{
							string valueString = dimension_0.ValueString;
							if (valueString != null)
							{
								switch (valueString.Trim())
								{
								case "0":
								case "0.0":
								case "0,0":
								case "0.00":
								case "0,00":
								case "0'":
									return true;
								}
							}
						}
						catch
						{
						}
					}
					else if (Math.Abs(dimension_0.Value.Value) < 0.01)
					{
						return true;
					}
				}
				else
				{
					foreach (DimensionSegment segment in dimension_0.Segments)
					{
						if (!segment.Value.HasValue || !segment.Value.HasValue)
						{
							try
							{
								string valueString2 = segment.ValueString;
								if (valueString2 != null)
								{
									switch (valueString2.Trim())
									{
									case "0":
									case "0.0":
									case "0,0":
									case "0.00":
									case "0,00":
									case "0'":
										return true;
									}
								}
							}
							catch
							{
							}
						}
						else if (Math.Abs(segment.Value.Value) < 0.01)
						{
							return true;
						}
					}
				}
			}
			catch
			{
				return false;
			}
			return false;
		}
		return false;
	}

	private bool tfvUc6wqne6(Document document_0, View view_0, Dimension dimension_0)
	{
		if (dimension_0 == null || view_0 == null)
		{
			return false;
		}
		try
		{
			ReferenceArray references = dimension_0.References;
			if (references != null && references.Size >= 2)
			{
				Line line = dimension_0.Curve as Line;
				if (line == null)
				{
					return false;
				}
				DimensionType dimensionType = dimension_0.DimensionType;
				HashSet<int> hashSet = new HashSet<int>();
				if (dimension_0.Segments.Size > 0)
				{
					List<int> list = new List<int>();
					for (int i = 0; i < dimension_0.Segments.Size; i++)
					{
						DimensionSegment dimensionSegment = dimension_0.Segments.get_Item(i);
						if (dimensionSegment == null)
						{
							continue;
						}
						bool flag = false;
						if (!dimensionSegment.Value.HasValue || !dimensionSegment.Value.HasValue)
						{
							try
							{
								string valueString = dimensionSegment.ValueString;
								if (valueString != null)
								{
									switch (valueString.Trim())
									{
									case "0":
									case "0.0":
									case "0,0":
									case "0.00":
									case "0,00":
									case "0'":
										flag = true;
										break;
									}
								}
							}
							catch
							{
							}
						}
						else if (Math.Abs(dimensionSegment.Value.Value) < 0.01)
						{
							flag = true;
						}
						if (flag)
						{
							list.Add(i);
						}
					}
					if (list.Count > 0)
					{
						List<List<int>> list2 = new List<List<int>>();
						List<int> list3 = new List<int> { list[0] };
						for (int j = 1; j < list.Count; j++)
						{
							if (list[j] != list[j - 1] + 1)
							{
								list2.Add(list3);
								list3 = new List<int> { list[j] };
							}
							else
							{
								list3.Add(list[j]);
							}
						}
						list2.Add(list3);
						foreach (List<int> item in list2)
						{
							int num = item[0] + 1;
							if (num >= references.Size)
							{
								if (item[0] < references.Size)
								{
									hashSet.Add(item[0]);
								}
							}
							else
							{
								hashSet.Add(num);
							}
						}
					}
				}
				else if (BtnUcQJCY9r(dimension_0) && references.Size > 1)
				{
					hashSet.Add(references.Size - 1);
				}
				if (hashSet.Count != 0)
				{
					ReferenceArray referenceArray = new ReferenceArray();
					for (int k = 0; k < references.Size; k++)
					{
						if (!hashSet.Contains(k))
						{
							Reference reference = references.get_Item(k);
							if (reference != null)
							{
								referenceArray.Append(reference);
							}
						}
					}
					if (referenceArray.Size < 2)
					{
						return false;
					}
					try
					{
						Dimension dimension = document_0.Create.NewDimension(view_0, line, referenceArray);
						if (dimension != null && dimension.IsValidObject && dimensionType != null)
						{
							dimension.DimensionType = dimensionType;
						}
						document_0.Delete(dimension_0.Id);
						return true;
					}
					catch
					{
						return false;
					}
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

	private XYZ LR2UcrIpuCk(Document document_0, View view_0, Reference reference_0)
	{
		if (reference_0 == null)
		{
			return null;
		}
		try
		{
			Element element = document_0.GetElement(reference_0);
			if (element == null)
			{
				return null;
			}
			if (element is Grid { Curve: var curve })
			{
				if (curve != null)
				{
					XYZ endPoint = curve.GetEndPoint(0);
					return sRRUcXfjCU1(view_0, endPoint);
				}
			}
			else
			{
				if (element is Level level)
				{
					return new XYZ(0.0, 0.0, level.Elevation);
				}
				if (!(element is ReferencePlane referencePlane))
				{
					GeometryElement geometryElement = element.get_Geometry(new Options
					{
						View = view_0
					});
					if (geometryElement != null)
					{
						foreach (GeometryObject item in geometryElement)
						{
							if (!(item is GeometryInstance { Transform: var transform, SymbolGeometry: var symbolGeometry }))
							{
								if (item is Edge edge)
								{
									Curve curve2 = edge.AsCurve();
									if (curve2 != null)
									{
										return curve2.Evaluate(0.5, normalized: true);
									}
								}
							}
							else
							{
								if (!(symbolGeometry != null))
								{
									continue;
								}
								foreach (GeometryObject item2 in symbolGeometry)
								{
									if (item2 is Edge edge2)
									{
										Curve curve3 = edge2.AsCurve();
										if (curve3 != null)
										{
											XYZ point = curve3.Evaluate(0.5, normalized: true);
											return transform.OfPoint(point);
										}
									}
								}
							}
						}
					}
					BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox(view_0);
					if (boundingBoxXYZ != null)
					{
						XYZ xyz_ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
						return sRRUcXfjCU1(view_0, xyz_);
					}
				}
				else
				{
					IList<Curve> curvesInView = referencePlane.GetCurvesInView(DatumExtentType.ViewSpecific, view_0);
					if (curvesInView != null && curvesInView.Count > 0)
					{
						XYZ endPoint2 = curvesInView[0].GetEndPoint(0);
						return sRRUcXfjCU1(view_0, endPoint2);
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private XYZ sRRUcXfjCU1(View view_0, XYZ xyz_0)
	{
		if (xyz_0 == null || view_0 == null)
		{
			return null;
		}
		try
		{
			Plane plane = view_0.SketchPlane?.GetPlane();
			if (plane == null)
			{
				XYZ origin = view_0.Origin;
				XYZ viewDirection = view_0.ViewDirection;
				double num = (xyz_0 - origin).DotProduct(viewDirection);
				return xyz_0 - viewDirection * num;
			}
			XYZ normal = plane.Normal;
			XYZ origin2 = plane.Origin;
			double num2 = (xyz_0 - origin2).DotProduct(normal);
			return xyz_0 - normal * num2;
		}
		catch
		{
			return xyz_0;
		}
	}

	private (double, double) LlqUc0I2G8Q(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		if (xyz_0 != null)
		{
			double item = xyz_0.DotProduct(xyz_1);
			double item2 = xyz_0.DotProduct(xyz_2);
			return (item, item2);
		}
		return (0.0, 0.0);
	}

	internal static bool mIJeeowTEnNDrrkPyWNc()
	{
		return ceQea8wTKDBlCteTE9cF == null;
	}
}
