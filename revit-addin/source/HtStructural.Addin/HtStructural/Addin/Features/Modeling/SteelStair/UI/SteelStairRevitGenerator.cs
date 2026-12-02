using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

public sealed class SteelStairRevitGenerator
{
	private sealed class HSjXosJZ4v6EvAPToY1G
	{
		[CompilerGenerated]
		private FamilyInstance qt3JZo1KrnR;

		[CompilerGenerated]
		private StairMemberLine B0RJZkc2bI7;

		[CompilerGenerated]
		private XYZ PbwJZA2lfNv;

		[CompilerGenerated]
		private XYZ aSxJZFZ4HFS;

		private static object aSxtRU2k7DlGwhN8MNSq;

		public FamilyInstance Instance
		{
			[CompilerGenerated]
			get
			{
				return qt3JZo1KrnR;
			}
			[CompilerGenerated]
			set
			{
				qt3JZo1KrnR = value;
			}
		}

		public StairMemberLine Member
		{
			[CompilerGenerated]
			get
			{
				return B0RJZkc2bI7;
			}
			[CompilerGenerated]
			set
			{
				B0RJZkc2bI7 = value;
			}
		}

		public XYZ Start
		{
			[CompilerGenerated]
			get
			{
				return PbwJZA2lfNv;
			}
			[CompilerGenerated]
			set
			{
				PbwJZA2lfNv = value;
			}
		}

		public XYZ End
		{
			[CompilerGenerated]
			get
			{
				return aSxJZFZ4HFS;
			}
			[CompilerGenerated]
			set
			{
				aSxJZFZ4HFS = value;
			}
		}

		internal static bool PWOOBA2kO5G0A8WvCgeR()
		{
			return aSxtRU2k7DlGwhN8MNSq == null;
		}
	}

	private readonly Document OVKeFudwOqb;

	internal static object tRRlGKQPOat4ulI0yEl0;

	public SteelStairRevitGenerator(Document document_1)
	{
		OVKeFudwOqb = document_1 ?? throw new ArgumentNullException("document");
	}

	public StairGenerationResult Generate(SteelStairDesign design, SteelStairGeometry geometry, double originXInternal, double originYInternal, double rotationRad)
	{
		if (design == null)
		{
			throw new ArgumentNullException("design");
		}
		if (geometry != null)
		{
			string text = design.Validate();
			if (string.IsNullOrWhiteSpace(text))
			{
				FamilySymbol familySymbol = ((!design.CreateColumns) ? null : g9AeFhTU28T(design.ColumnProfile, "cột"));
				FamilySymbol familySymbol2 = g9AeFhTU28T(design.LandingBeamProfile, "dầm chiếu nghỉ");
				FamilySymbol familySymbol3 = g9AeFhTU28T(design.StringerProfile, "xương thang");
				Level level = sH0eFQIwEuX(design.Levels.OrderBy((SteelStairLevel steelStairLevel) => steelStairLevel.ElevationMm).First());
				if (level != null)
				{
					StairGenerationResult alrknIeA4U9osTiec646 = new StairGenerationResult();
					using TransactionGroup transactionGroup = new TransactionGroup(OVKeFudwOqb, "HT Steel Stair - Create or Update");
					transactionGroup.Start();
					try
					{
						using (Transaction transaction = new Transaction(OVKeFudwOqb, "HT Steel Stair - Generate"))
						{
							transaction.Start();
							alrknIeA4U9osTiec646.DeletedCount = dB6eFrKflgi(design.DesignId);
							alrknIeA4U9osTiec646.DeletedCount += new SteelStairSolidExporter(OVKeFudwOqb).nMleYITC1XY(design.DesignId);
							Activate(familySymbol, familySymbol2, familySymbol3);
							OVKeFudwOqb.Regenerate();
							Dictionary<string, List<ElementId>> dictionary = new Dictionary<string, List<ElementId>>();
							Dictionary<string, List<HSjXosJZ4v6EvAPToY1G>> dictionary2 = new Dictionary<string, List<HSjXosJZ4v6EvAPToY1G>>();
							foreach (StairMemberLine structuralMember in geometry.StructuralMembers)
							{
								FamilySymbol familySymbol4 = QnMeFf78Twu(structuralMember.Role, familySymbol, familySymbol2, familySymbol3);
								if (familySymbol4 == null)
								{
									continue;
								}
								FamilyInstance familyInstance = KQ5eFLccpP4(structuralMember, familySymbol4, design, level, originXInternal, originYInternal, rotationRad);
								ORXeFS8WfVB(familyInstance, design.DesignId, structuralMember.Role.ToString(), structuralMember.StoryIndex, structuralMember.FlightIndex);
								if (!string.IsNullOrWhiteSpace(structuralMember.ContinuousPathId))
								{
									keQeFWYyt6d(familyInstance, structuralMember);
									if (!dictionary.TryGetValue(structuralMember.ContinuousPathId, out var value))
									{
										value = new List<ElementId>();
										dictionary.Add(structuralMember.ContinuousPathId, value);
									}
									value.Add(familyInstance.Id);
									if (!dictionary2.TryGetValue(structuralMember.ContinuousPathId, out var value2))
									{
										value2 = new List<HSjXosJZ4v6EvAPToY1G>();
										dictionary2.Add(structuralMember.ContinuousPathId, value2);
									}
									value2.Add(new HSjXosJZ4v6EvAPToY1G
									{
										Instance = familyInstance,
										Member = structuralMember,
										Start = Op8eFGLsK50(structuralMember.Start, design, originXInternal, originYInternal, rotationRad),
										End = Op8eFGLsK50(structuralMember.End, design, originXInternal, originYInternal, rotationRad)
									});
								}
								CsbeFIekxFA(alrknIeA4U9osTiec646, structuralMember.Role);
							}
							Ht7eFxHsDOk(dictionary2, rotationRad);
							alrknIeA4U9osTiec646.ContinuousStringerGroupCount = Jf6eFXti6IB(design.DesignId, dictionary);
							alrknIeA4U9osTiec646.PlateGroupCount = ycSeFRhOilF(design, geometry, originXInternal, originYInternal, rotationRad);
							alrknIeA4U9osTiec646.RailingGroupCount = PkCeFJbGHTd(design, geometry, originXInternal, originYInternal, rotationRad);
							SteelStairDesignStorage.Save(OVKeFudwOqb, design);
							transaction.Commit();
						}
						transactionGroup.Assimilate();
						return alrknIeA4U9osTiec646;
					}
					catch
					{
						transactionGroup.RollBack();
						throw;
					}
				}
				throw new InvalidOperationException("Không tìm thấy Level chân cầu thang trong dự án.");
			}
			throw new InvalidOperationException(text);
		}
		throw new ArgumentNullException("geometry");
	}

	private FamilyInstance KQ5eFLccpP4(StairMemberLine stairMemberLine_0, FamilySymbol familySymbol_0, SteelStairDesign steelStairDesign_0, Level level_0, double double_0, double double_1, double double_2)
	{
		XYZ xYZ = Op8eFGLsK50(stairMemberLine_0.Start, steelStairDesign_0, double_0, double_1, double_2);
		XYZ xYZ2 = Op8eFGLsK50(stairMemberLine_0.End, steelStairDesign_0, double_0, double_1, double_2);
		if (xYZ.DistanceTo(xYZ2) >= UnitUtils.ConvertToInternalUnits(5.0, UnitTypeId.Millimeters))
		{
			Line line = Line.CreateBound(xYZ, xYZ2);
			if (stairMemberLine_0.Role != SteelStairMemberRole.Column)
			{
				Level level = anXeF6tt3YB(xYZ.Z) ?? level_0;
				FamilyInstance familyInstance = OVKeFudwOqb.Create.NewFamilyInstance(line, familySymbol_0, level, StructuralType.Beam);
				BQceFCy988F(familyInstance, stairMemberLine_0, double_2, steelStairDesign_0.StringerProfile);
				if ((stairMemberLine_0.Role == SteelStairMemberRole.Stringer || stairMemberLine_0.Role == SteelStairMemberRole.LandingBeam) && stairMemberLine_0.MirrorSection)
				{
					familyInstance = sNVeF9QhaIx(familyInstance, xYZ, xYZ2, double_2);
				}
				RXjeFyeYPfg(familyInstance);
				return familyInstance;
			}
			return uMHeFPhUYV2(line, familySymbol_0, level_0);
		}
		throw new InvalidOperationException("Phát hiện cấu kiện có chiều dài nhỏ hơn 5 mm.");
	}

	private static void BQceFCy988F(Element element_0, StairMemberLine stairMemberLine_0, double double_0, SteelStairProfileReference steelStairProfileReference_0)
	{
		if (element_0 == null || stairMemberLine_0 == null || stairMemberLine_0.Role != SteelStairMemberRole.Stringer)
		{
			return;
		}
		bool flag = !(Math.Abs(stairMemberLine_0.End.X - stairMemberLine_0.Start.X) >= 1E-06) && Math.Abs(stairMemberLine_0.End.Y - stairMemberLine_0.Start.Y) < 1E-06;
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE);
		if (parameter == null || parameter.IsReadOnly || parameter.StorageType != StorageType.Double)
		{
			return;
		}
		double num = (flag ? double_0 : 0.0);
		num = Math.Atan2(Math.Sin(num), Math.Cos(num));
		parameter.Set(num);
		if (flag)
		{
			element_0.Document.Regenerate();
			if (aAieFiMh2FI(element_0, double_0, steelStairProfileReference_0))
			{
				num += Math.PI / 2.0;
				num = Math.Atan2(Math.Sin(num), Math.Cos(num));
				parameter.Set(num);
				element_0.Document.Regenerate();
			}
			return;
		}
		Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.Z_JUSTIFICATION);
		if (parameter2 != null && !parameter2.IsReadOnly && parameter2.StorageType == StorageType.Integer)
		{
			parameter2.Set(0);
		}
		Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.Z_OFFSET_VALUE);
		if (parameter3 != null && !parameter3.IsReadOnly && parameter3.StorageType == StorageType.Double)
		{
			parameter3.Set(0.0);
		}
	}

	private static bool aAieFiMh2FI(Element element_0, double double_0, SteelStairProfileReference steelStairProfileReference_0)
	{
		double num = UnitUtils.ConvertToInternalUnits(Math.Max(0.0, steelStairProfileReference_0?.SectionHeightMm ?? 0.0), UnitTypeId.Millimeters);
		double num2 = UnitUtils.ConvertToInternalUnits(Math.Max(0.0, steelStairProfileReference_0?.SectionWidthMm ?? 0.0), UnitTypeId.Millimeters);
		if (!(num >= 1E-06) || num2 < 1E-06 || Math.Abs(num - num2) < UnitUtils.ConvertToInternalUnits(2.0, UnitTypeId.Millimeters))
		{
			return false;
		}
		XYZ xyz_ = new XYZ(Math.Cos(double_0), Math.Sin(double_0), 0.0);
		XYZ xyz_2 = new XYZ(0.0 - Math.Sin(double_0), Math.Cos(double_0), 0.0);
		if (uX4eFeLicxW(element_0, xyz_, xyz_2, out var double_1, out var double_2))
		{
			double num3 = Math.Abs(double_1 - num) + Math.Abs(double_2 - num2);
			double num4 = Math.Abs(double_1 - num2) + Math.Abs(double_2 - num);
			double num5 = UnitUtils.ConvertToInternalUnits(1.0, UnitTypeId.Millimeters);
			return num4 + num5 < num3;
		}
		return false;
	}

	private static bool uX4eFeLicxW(Element element_0, XYZ xyz_0, XYZ xyz_1, out double double_0, out double double_1)
	{
		double double_2 = double.PositiveInfinity;
		double double_3 = double.NegativeInfinity;
		double double_4 = double.PositiveInfinity;
		double double_5 = double.NegativeInfinity;
		Options options = new Options
		{
			ComputeReferences = false,
			IncludeNonVisibleObjects = false,
			DetailLevel = ViewDetailLevel.Fine
		};
		TZfeFljAH9Y(element_0.get_Geometry(options), xyz_0, xyz_1, ref double_2, ref double_3, ref double_4, ref double_5);
		double_0 = double_3 - double_2;
		double_1 = double_5 - double_4;
		if (double.IsInfinity(double_2) || !(double_0 > 1E-09))
		{
			return false;
		}
		return double_1 > 1E-09;
	}

	private static void TZfeFljAH9Y(object object_1, XYZ xyz_0, XYZ xyz_1, ref double double_0, ref double double_1, ref double double_2, ref double double_3)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (item is GeometryInstance geometryInstance)
			{
				TZfeFljAH9Y(geometryInstance.GetInstanceGeometry(), xyz_0, xyz_1, ref double_0, ref double_1, ref double_2, ref double_3);
			}
			else if (item is Solid { Volume: not (<=1E-09) } solid)
			{
				foreach (Edge edge in solid.Edges)
				{
					foreach (XYZ item2 in edge.Tessellate())
					{
						bmveFMns4J1(item2, xyz_0, xyz_1, ref double_0, ref double_1, ref double_2, ref double_3);
					}
				}
			}
			else
			{
				if (!(item is Mesh mesh))
				{
					continue;
				}
				foreach (XYZ vertex in mesh.Vertices)
				{
					bmveFMns4J1(vertex, xyz_0, xyz_1, ref double_0, ref double_1, ref double_2, ref double_3);
				}
			}
		}
	}

	private static void bmveFMns4J1(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, ref double double_0, ref double double_1, ref double double_2, ref double double_3)
	{
		double val = xyz_0.DotProduct(xyz_1);
		double val2 = xyz_0.DotProduct(xyz_2);
		double_0 = Math.Min(double_0, val);
		double_1 = Math.Max(double_1, val);
		double_2 = Math.Min(double_2, val2);
		double_3 = Math.Max(double_3, val2);
	}

	private FamilyInstance sNVeF9QhaIx(FamilyInstance familyInstance_0, XYZ xyz_0, XYZ xyz_1, double double_0)
	{
		if (familyInstance_0 != null)
		{
			XYZ xYZ = new XYZ(0.0 - Math.Sin(double_0), Math.Cos(double_0), 0.0);
			if (xYZ.GetLength() >= 1E-09)
			{
				XYZ origin = (xyz_0 + xyz_1) * 0.5;
				Plane plane = Plane.CreateByNormalAndOrigin(xYZ.Normalize(), origin);
				ElementId id = familyInstance_0.Id;
				List<ElementId> list = new List<ElementId> { id };
				if (ElementTransformUtils.CanMirrorElements(OVKeFudwOqb, list))
				{
					try
					{
						ElementTransformUtils.MirrorElements(OVKeFudwOqb, list, plane, mirrorCopies: false);
					}
					catch (Exception innerException)
					{
						throw new InvalidOperationException("Không thể phản chiếu xương thang phía đối diện mà vẫn giữ nguyên tim và cao độ.", innerException);
					}
					return (OVKeFudwOqb.GetElement(id) as FamilyInstance) ?? familyInstance_0;
				}
				throw new InvalidOperationException("Family xương thang đã chọn không hỗ trợ phản chiếu tiết diện qua tim dầm.");
			}
			return familyInstance_0;
		}
		return null;
	}

	private void Ht7eFxHsDOk(IReadOnlyDictionary<string, List<HSjXosJZ4v6EvAPToY1G>> ireadOnlyDictionary_0, double double_0)
	{
		XYZ xyz_ = new XYZ(0.0 - Math.Sin(double_0), Math.Cos(double_0), 0.0);
		foreach (List<HSjXosJZ4v6EvAPToY1G> value in ireadOnlyDictionary_0.Values)
		{
			HSjXosJZ4v6EvAPToY1G hSjXosJZ4v6EvAPToY1G = value.FirstOrDefault((HSjXosJZ4v6EvAPToY1G item) => !(Math.Abs(item.Member.End.X - item.Member.Start.X) >= 1E-06) && Math.Abs(item.Member.End.Y - item.Member.Start.Y) < 1E-06);
			HSjXosJZ4v6EvAPToY1G hSjXosJZ4v6EvAPToY1G2 = value.FirstOrDefault((HSjXosJZ4v6EvAPToY1G item) => !(Math.Abs(item.Member.End.X - item.Member.Start.X) < 1E-06) || Math.Abs(item.Member.End.Y - item.Member.Start.Y) >= 1E-06);
			if (hSjXosJZ4v6EvAPToY1G != null && hSjXosJZ4v6EvAPToY1G2 != null)
			{
				OVKeFudwOqb.Regenerate();
				yfteFm13rt6(hSjXosJZ4v6EvAPToY1G, xyz_);
				OVKeFudwOqb.Regenerate();
				if (CD6eFcOOkT1(hSjXosJZ4v6EvAPToY1G, xyz_, out var double_1) && CD6eFcOOkT1(hSjXosJZ4v6EvAPToY1G2, xyz_, out var double_2) && !(double_1 * double_2 >= 0.0))
				{
					hSjXosJZ4v6EvAPToY1G.Instance = sNVeF9QhaIx(hSjXosJZ4v6EvAPToY1G.Instance, hSjXosJZ4v6EvAPToY1G.Start, hSjXosJZ4v6EvAPToY1G.End, double_0);
				}
			}
		}
	}

	private static void yfteFm13rt6(HSjXosJZ4v6EvAPToY1G hsjXosJZ4v6EvAPToY1G_0, XYZ xyz_0)
	{
		if (hsjXosJZ4v6EvAPToY1G_0?.Instance != null && dpSeFjOi6tV(hsjXosJZ4v6EvAPToY1G_0.Instance, out var xyz_1) && Math.Abs(xyz_1.DotProduct(xyz_0)) < 0.95)
		{
			Parameter parameter = ((Element)hsjXosJZ4v6EvAPToY1G_0.Instance).get_Parameter(BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE);
			if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Double)
			{
				double num = parameter.AsDouble() + Math.PI / 2.0;
				parameter.Set(Math.Atan2(Math.Sin(num), Math.Cos(num)));
			}
		}
	}

	private static bool dpSeFjOi6tV(Element element_0, out XYZ xyz_0)
	{
		xyz_0 = null;
		Options options = new Options
		{
			ComputeReferences = false,
			IncludeNonVisibleObjects = false,
			DetailLevel = ViewDetailLevel.Fine
		};
		PlanarFace planarFace = T4JeFNXQw6C(element_0.get_Geometry(options));
		if (planarFace == null)
		{
			return false;
		}
		XYZ xYZ = new XYZ(planarFace.FaceNormal.X, planarFace.FaceNormal.Y, 0.0);
		if (xYZ.GetLength() >= 1E-09)
		{
			xyz_0 = xYZ.Normalize();
			return true;
		}
		return false;
	}

	private static PlanarFace T4JeFNXQw6C(object object_1)
	{
		PlanarFace result = null;
		double num = 0.0;
		if (!((GeometryObject)object_1 == null))
		{
			foreach (GeometryObject item in (GeometryElement)object_1)
			{
				if (item is GeometryInstance geometryInstance)
				{
					PlanarFace planarFace = T4JeFNXQw6C(geometryInstance.GetInstanceGeometry());
					if (planarFace != null && planarFace.Area > num)
					{
						result = planarFace;
						num = planarFace.Area;
					}
				}
				else if (item is Solid { Volume: not (<=1E-09) } solid)
				{
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace2 && !(Math.Abs(planarFace2.FaceNormal.Z) > 0.05) && !(planarFace2.Area <= num))
						{
							result = planarFace2;
							num = planarFace2.Area;
						}
					}
				}
			}
			return result;
		}
		return null;
	}

	private static bool CD6eFcOOkT1(HSjXosJZ4v6EvAPToY1G hsjXosJZ4v6EvAPToY1G_0, XYZ xyz_0, out double double_0)
	{
		double_0 = 0.0;
		if (hsjXosJZ4v6EvAPToY1G_0?.Instance == null)
		{
			return false;
		}
		Options options = new Options
		{
			ComputeReferences = false,
			IncludeNonVisibleObjects = false,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement object_ = ((Element)hsjXosJZ4v6EvAPToY1G_0.Instance).get_Geometry(options);
		PlanarFace planarFace = vV5eFZUNN7C(object_, xyz_0);
		if (!(planarFace == null) && YOQeFT5Iu4f(object_, out var xyz_1))
		{
			BoundingBoxUV boundingBox = planarFace.GetBoundingBox();
			UV uV = new UV((boundingBox.Min.U + boundingBox.Max.U) / 2.0, (boundingBox.Min.V + boundingBox.Max.V) / 2.0);
			XYZ xYZ = planarFace.Evaluate(uV);
			double_0 = (xyz_1 - xYZ).DotProduct(xyz_0);
			return Math.Abs(double_0) > UnitUtils.ConvertToInternalUnits(0.5, UnitTypeId.Millimeters);
		}
		return false;
	}

	private static bool YOQeFT5Iu4f(object object_1, out XYZ xyz_0)
	{
		xyz_0 = XYZ.Zero;
		double double_ = 0.0;
		t4beF3dMZBV(object_1, ref xyz_0, ref double_);
		if (double_ > 1E-09)
		{
			xyz_0 /= double_;
			return true;
		}
		return false;
	}

	private static void t4beF3dMZBV(object object_1, ref XYZ xyz_0, ref double double_0)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is GeometryInstance geometryInstance))
			{
				if (item is Solid { Volume: not (<=1E-09) } solid)
				{
					xyz_0 += solid.ComputeCentroid() * solid.Volume;
					double_0 += solid.Volume;
				}
			}
			else
			{
				t4beF3dMZBV(geometryInstance.GetInstanceGeometry(), ref xyz_0, ref double_0);
			}
		}
	}

	private static PlanarFace vV5eFZUNN7C(object object_1, XYZ xyz_0)
	{
		PlanarFace result = null;
		double num = 0.0;
		if ((GeometryObject)object_1 == null)
		{
			return null;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (item is GeometryInstance geometryInstance)
			{
				PlanarFace planarFace = vV5eFZUNN7C(geometryInstance.GetInstanceGeometry(), xyz_0);
				if (planarFace != null && planarFace.Area > num)
				{
					result = planarFace;
					num = planarFace.Area;
				}
			}
			else
			{
				if (!(item is Solid { Volume: not (<=1E-09) } solid))
				{
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					if (face is PlanarFace planarFace2 && !(Math.Abs(planarFace2.FaceNormal.DotProduct(xyz_0)) < 0.95) && !(planarFace2.Area <= num))
					{
						result = planarFace2;
						num = planarFace2.Area;
					}
				}
			}
		}
		return result;
	}

	private FamilyInstance uMHeFPhUYV2(Line line_0, FamilySymbol familySymbol_0, Level level_0)
	{
		try
		{
			return OVKeFudwOqb.Create.NewFamilyInstance(line_0, familySymbol_0, level_0, StructuralType.Column);
		}
		catch
		{
			XYZ endPoint = line_0.GetEndPoint(0);
			XYZ endPoint2 = line_0.GetEndPoint(1);
			Level level = anXeF6tt3YB(endPoint.Z) ?? level_0;
			Level level2 = anXeF6tt3YB(endPoint2.Z) ?? level;
			FamilyInstance familyInstance = OVKeFudwOqb.Create.NewFamilyInstance(endPoint, familySymbol_0, level, StructuralType.Column);
			kmaeF8N0WDK(familyInstance, BuiltInParameter.FAMILY_BASE_LEVEL_PARAM, level.Id);
			kmaeF8N0WDK(familyInstance, BuiltInParameter.FAMILY_TOP_LEVEL_PARAM, level2.Id);
			UdqeF5EPnwP(familyInstance, BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM, endPoint.Z - level.Elevation);
			UdqeF5EPnwP(familyInstance, BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM, endPoint2.Z - level2.Elevation);
			return familyInstance;
		}
	}

	private int ycSeFRhOilF(SteelStairDesign steelStairDesign_0, SteelStairGeometry steelStairGeometry_0, double double_0, double double_1, double double_2)
	{
		if (steelStairDesign_0.CreateTreadsAndLandings && steelStairGeometry_0.Plates.Count != 0)
		{
			int num = 0;
			{
				foreach (IGrouping<string, StairPlateGeometry> item in steelStairGeometry_0.Plates.GroupBy(njAeF2Q47eR))
				{
					List<GeometryObject> list = new List<GeometryObject>();
					foreach (StairPlateGeometry item2 in item)
					{
						Solid solid = ((item2.Role == SteelStairPlateRole.Tread && steelStairDesign_0.TreadProfile != null) ? BKVeFbciqNO(item2, steelStairDesign_0, double_0, double_1, double_2) : lipeFDrkaO5(item2, steelStairDesign_0, double_0, double_1, double_2));
						if (solid != null && solid.Volume > 1E-09)
						{
							list.Add(solid);
						}
					}
					if (list.Count != 0)
					{
						DirectShape directShape = DirectShape.CreateElement(OVKeFudwOqb, new ElementId(BuiltInCategory.OST_GenericModel));
						directShape.ApplicationId = "HtStructural.SteelStair";
						directShape.ApplicationDataId = steelStairDesign_0.DesignId + ":" + item.Key;
						directShape.SetShape(list);
						StairPlateGeometry stairPlateGeometry = item.First();
						ORXeFS8WfVB(directShape, steelStairDesign_0.DesignId, stairPlateGeometry.Role.ToString(), stairPlateGeometry.StoryIndex, stairPlateGeometry.FlightIndex);
						num++;
					}
				}
				return num;
			}
		}
		return 0;
	}

	private int PkCeFJbGHTd(SteelStairDesign steelStairDesign_0, SteelStairGeometry steelStairGeometry_0, double double_0, double double_1, double double_2)
	{
		if (!steelStairDesign_0.CreateRailing || steelStairGeometry_0.RailingMembers.Count == 0)
		{
			return 0;
		}
		List<GeometryObject> list = new List<GeometryObject>();
		foreach (StairMemberLine railingMember in steelStairGeometry_0.RailingMembers)
		{
			XYZ xyz_ = Op8eFGLsK50(railingMember.Start, steelStairDesign_0, double_0, double_1, double_2);
			XYZ xyz_2 = Op8eFGLsK50(railingMember.End, steelStairDesign_0, double_0, double_1, double_2);
			ProfileDefinition profileDefinition = ((railingMember.Role != SteelStairMemberRole.RailingPost) ? steelStairDesign_0.HandrailProfile : steelStairDesign_0.RailingPostProfile);
			Solid solid = ((profileDefinition != null) ? I9CeFv3gvsD(xyz_, xyz_2, profileDefinition, double_2, (railingMember.Role != SteelStairMemberRole.RailingPost) ? steelStairDesign_0.HandrailProfileRotationDeg : steelStairDesign_0.RailingPostProfileRotationDeg, (railingMember.Role != SteelStairMemberRole.RailingPost) ? steelStairDesign_0.MirrorHandrailProfile : steelStairDesign_0.MirrorRailingPostProfile) : E5weFB1ft88(xyz_, xyz_2, UnitUtils.ConvertToInternalUnits(steelStairDesign_0.RailingBarSizeMm, UnitTypeId.Millimeters)));
			if (solid != null && solid.Volume > 1E-09)
			{
				list.Add(solid);
			}
		}
		if (list.Count == 0)
		{
			return 0;
		}
		DirectShape directShape = DirectShape.CreateElement(OVKeFudwOqb, new ElementId(BuiltInCategory.OST_GenericModel));
		directShape.ApplicationId = "HtStructural.SteelStair";
		directShape.ApplicationDataId = steelStairDesign_0.DesignId + ":Railing";
		directShape.SetShape(list);
		ORXeFS8WfVB(directShape, steelStairDesign_0.DesignId, "Railing", -1, -1);
		return 1;
	}

	private Solid lipeFDrkaO5(StairPlateGeometry stairPlateGeometry_0, SteelStairDesign steelStairDesign_0, double double_0, double double_1, double double_2)
	{
		double double_3 = stairPlateGeometry_0.TopZ - stairPlateGeometry_0.ThicknessMm;
		XYZ xYZ = Op8eFGLsK50(new SteelStairStairPoint3(stairPlateGeometry_0.MinX, stairPlateGeometry_0.MinY, double_3), steelStairDesign_0, double_0, double_1, double_2);
		XYZ xYZ2 = Op8eFGLsK50(new SteelStairStairPoint3(stairPlateGeometry_0.MaxX, stairPlateGeometry_0.MinY, double_3), steelStairDesign_0, double_0, double_1, double_2);
		XYZ xYZ3 = Op8eFGLsK50(new SteelStairStairPoint3(stairPlateGeometry_0.MaxX, stairPlateGeometry_0.MaxY, double_3), steelStairDesign_0, double_0, double_1, double_2);
		XYZ xYZ4 = Op8eFGLsK50(new SteelStairStairPoint3(stairPlateGeometry_0.MinX, stairPlateGeometry_0.MaxY, double_3), steelStairDesign_0, double_0, double_1, double_2);
		CurveLoop curveLoop = new CurveLoop();
		curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
		curveLoop.Append(Line.CreateBound(xYZ2, xYZ3));
		curveLoop.Append(Line.CreateBound(xYZ3, xYZ4));
		curveLoop.Append(Line.CreateBound(xYZ4, xYZ));
		double extrusionDist = UnitUtils.ConvertToInternalUnits(stairPlateGeometry_0.ThicknessMm, UnitTypeId.Millimeters);
		return GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { curveLoop }, XYZ.BasisZ, extrusionDist);
	}

	private Solid BKVeFbciqNO(StairPlateGeometry stairPlateGeometry_0, SteelStairDesign steelStairDesign_0, double double_0, double double_1, double double_2)
	{
		ProfileDefinition treadProfile = steelStairDesign_0.TreadProfile;
		if (treadProfile?.CurveLoops == null || treadProfile.CurveLoops.Count == 0)
		{
			return null;
		}
		double num = ((stairPlateGeometry_0.FlightIndex % 2 == 0 == steelStairDesign_0.StartOnLeft) ? 1.0 : (-1.0));
		double double_3 = (stairPlateGeometry_0.MinX + stairPlateGeometry_0.MaxX) / 2.0;
		ProfileCurveLoopHelper.qRblnHgW8Vb(treadProfile, steelStairDesign_0.TreadProfileRotationDeg, steelStairDesign_0.MirrorTreadProfile, out var _, out var _, out var _, out var double_7);
		double double_8 = stairPlateGeometry_0.TopZ - double_7;
		XYZ xyz_ = Op8eFGLsK50(new SteelStairStairPoint3(double_3, stairPlateGeometry_0.MinY, double_8), steelStairDesign_0, double_0, double_1, double_2);
		XYZ xyz_2 = new XYZ(Math.Cos(double_2) * num, Math.Sin(double_2) * num, 0.0);
		IList<CurveLoop> list = ProfileCurveLoopHelper.tudlnn9lPCA(treadProfile, xyz_, xyz_2, XYZ.BasisZ, steelStairDesign_0.TreadProfileRotationDeg, steelStairDesign_0.MirrorTreadProfile);
		if (list.Count != 0)
		{
			XYZ extrusionDir = new XYZ(0.0 - Math.Sin(double_2), Math.Cos(double_2), 0.0);
			double extrusionDist = UnitUtils.ConvertToInternalUnits(stairPlateGeometry_0.MaxY - stairPlateGeometry_0.MinY, UnitTypeId.Millimeters);
			return GeometryCreationUtilities.CreateExtrusionGeometry(list, extrusionDir, extrusionDist);
		}
		return null;
	}

	private static Solid I9CeFv3gvsD(XYZ xyz_0, XYZ xyz_1, ProfileDefinition profileDefinition_0, double double_0, double double_1, bool bool_0)
	{
		XYZ xYZ = xyz_1 - xyz_0;
		double length = xYZ.GetLength();
		if (!(length >= 1E-09) || profileDefinition_0?.CurveLoops == null || profileDefinition_0.CurveLoops.Count == 0)
		{
			return null;
		}
		XYZ xYZ2 = xYZ.Normalize();
		XYZ xYZ3;
		XYZ xYZ4;
		if (Math.Abs(xYZ2.DotProduct(XYZ.BasisZ)) <= 0.999)
		{
			xYZ3 = XYZ.BasisZ - xYZ2.DotProduct(XYZ.BasisZ) * xYZ2;
			xYZ3 = xYZ3.Normalize();
			xYZ4 = xYZ3.CrossProduct(xYZ2).Normalize();
		}
		else
		{
			xYZ4 = new XYZ(Math.Cos(double_0), Math.Sin(double_0), 0.0);
			xYZ3 = xYZ2.CrossProduct(xYZ4).Normalize();
		}
		IList<CurveLoop> list = ProfileCurveLoopHelper.tudlnn9lPCA(profileDefinition_0, xyz_0, xYZ4, xYZ3, double_1, bool_0);
		if (list.Count != 0)
		{
			return GeometryCreationUtilities.CreateExtrusionGeometry(list, xYZ2, length);
		}
		return null;
	}

	private static Solid E5weFB1ft88(XYZ xyz_0, XYZ xyz_1, double double_0)
	{
		XYZ xYZ = xyz_1 - xyz_0;
		double length = xYZ.GetLength();
		if (!(length >= 1E-09) || double_0 <= 0.0)
		{
			return null;
		}
		XYZ xYZ2 = xYZ.Normalize();
		XYZ xYZ3 = ((Math.Abs(xYZ2.DotProduct(XYZ.BasisZ)) <= 0.95) ? xYZ2.CrossProduct(XYZ.BasisZ).Normalize() : XYZ.BasisX);
		XYZ xYZ4 = xYZ2.CrossProduct(xYZ3).Normalize();
		double num = double_0 / 2.0;
		XYZ xYZ5 = xyz_0 + xYZ3 * num + xYZ4 * num;
		XYZ xYZ6 = xyz_0 - xYZ3 * num + xYZ4 * num;
		XYZ xYZ7 = xyz_0 - xYZ3 * num - xYZ4 * num;
		XYZ xYZ8 = xyz_0 + xYZ3 * num - xYZ4 * num;
		CurveLoop curveLoop = new CurveLoop();
		curveLoop.Append(Line.CreateBound(xYZ5, xYZ6));
		curveLoop.Append(Line.CreateBound(xYZ6, xYZ7));
		curveLoop.Append(Line.CreateBound(xYZ7, xYZ8));
		curveLoop.Append(Line.CreateBound(xYZ8, xYZ5));
		return GeometryCreationUtilities.CreateExtrusionGeometry(new List<CurveLoop> { curveLoop }, xYZ2, length);
	}

	private XYZ Op8eFGLsK50(SteelStairStairPoint3 steelStairStairPoint3_0, SteelStairDesign steelStairDesign_0, double double_0, double double_1, double double_2)
	{
		double num = UnitUtils.ConvertToInternalUnits(steelStairStairPoint3_0.X, UnitTypeId.Millimeters);
		double num2 = UnitUtils.ConvertToInternalUnits(steelStairStairPoint3_0.Y, UnitTypeId.Millimeters);
		double num3 = UnitUtils.ConvertToInternalUnits(steelStairStairPoint3_0.Z, UnitTypeId.Millimeters);
		double z = UnitUtils.ConvertToInternalUnits(steelStairDesign_0.Levels.Min((SteelStairLevel level) => level.ElevationMm), UnitTypeId.Millimeters);
		XYZ xYZ = new XYZ(Math.Cos(double_2), Math.Sin(double_2), 0.0);
		XYZ xYZ2 = new XYZ(0.0 - Math.Sin(double_2), Math.Cos(double_2), 0.0);
		return new XYZ(double_0, double_1, z) + xYZ * num + xYZ2 * num2 + XYZ.BasisZ * num3;
	}

	private FamilySymbol g9AeFhTU28T(SteelStairProfileReference steelStairProfileReference_0, string string_0)
	{
		FamilySymbol familySymbol = null;
		if (!string.IsNullOrWhiteSpace(steelStairProfileReference_0?.UniqueId))
		{
			try
			{
				familySymbol = OVKeFudwOqb.GetElement(steelStairProfileReference_0.UniqueId) as FamilySymbol;
			}
			catch
			{
				familySymbol = null;
			}
		}
		if (familySymbol == null)
		{
			familySymbol = new FilteredElementCollector(OVKeFudwOqb).OfClass(typeof(FamilySymbol)).WhereElementIsElementType().Cast<FamilySymbol>()
				.FirstOrDefault((FamilySymbol item) => string.Equals(item.FamilyName, steelStairProfileReference_0?.FamilyName, StringComparison.OrdinalIgnoreCase) && string.Equals(item.Name, steelStairProfileReference_0?.TypeName, StringComparison.OrdinalIgnoreCase));
		}
		if (familySymbol == null && StairProfileCatalog.xc1epLkWU7S(steelStairProfileReference_0))
		{
			string qS8JPnCJk0b = LCTeFw16drK(steelStairProfileReference_0.TypeName);
			familySymbol = new FilteredElementCollector(OVKeFudwOqb).OfClass(typeof(FamilySymbol)).WhereElementIsElementType().Cast<FamilySymbol>()
				.FirstOrDefault((FamilySymbol item) => LCTeFw16drK(item.Name) == qS8JPnCJk0b);
		}
		if (familySymbol != null || !StairProfileCatalog.xc1epLkWU7S(steelStairProfileReference_0))
		{
			if (familySymbol == null)
			{
				throw new InvalidOperationException($"Không tìm thấy Family Type cho {string_0}: {steelStairProfileReference_0}.");
			}
			return familySymbol;
		}
		throw new InvalidOperationException($"Tiết diện mẫu {steelStairProfileReference_0.TypeName} ({string_0}) chưa có Family Type cùng tên trong dự án. " + "Hãy nạp Family thép hình có Type này, hoặc dùng Xuất Revit 2D / Xuất CAD (không cần Family).");
	}

	private static string LCTeFw16drK(object object_1)
	{
		return new string(((IEnumerable<char>)(object_1 ?? string.Empty)).Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant).ToArray());
	}

	private Level sH0eFQIwEuX(SteelStairLevel steelStairLevel_0)
	{
		if (!string.IsNullOrWhiteSpace(steelStairLevel_0?.UniqueId))
		{
			try
			{
				if (OVKeFudwOqb.GetElement(steelStairLevel_0.UniqueId) is Level result)
				{
					return result;
				}
			}
			catch
			{
			}
		}
		double double_ = UnitUtils.ConvertToInternalUnits(steelStairLevel_0?.ElevationMm ?? 0.0, UnitTypeId.Millimeters);
		return anXeF6tt3YB(double_);
	}

	private Level anXeF6tt3YB(double double_0)
	{
		return (from Level level in new FilteredElementCollector(OVKeFudwOqb).OfClass(typeof(Level))
			orderby Math.Abs(level.Elevation - double_0)
			select level).FirstOrDefault();
	}

	internal int dB6eFrKflgi(string string_0)
	{
		string VZkJPLnrdus = "HT_STEEL_STAIR|" + string_0 + "|";
		int num = 0;
		List<Group> list = (from Group @group in new FilteredElementCollector(OVKeFudwOqb).OfClass(typeof(Group))
			where QOVeF0vHbVf(@group, VZkJPLnrdus)
			select @group).ToList();
		if (list.Count > 0)
		{
			List<ElementId> elementIds = (from @group in list
				select @group.GetTypeId() into id
				group id by id.bqynAg4Pog4() into @group
				select @group.First()).ToList();
			num += OVKeFudwOqb.Delete(elementIds).Count;
		}
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		BuiltInCategory[] array = new BuiltInCategory[3]
		{
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_GenericModel
		};
		foreach (BuiltInCategory category in array)
		{
			foreach (Element item in new FilteredElementCollector(OVKeFudwOqb).OfCategory(category).WhereElementIsNotElementType())
			{
				if (QOVeF0vHbVf(item, VZkJPLnrdus))
				{
					hashSet.Add(item.Id);
				}
			}
		}
		if (hashSet.Count > 0)
		{
			num += OVKeFudwOqb.Delete(hashSet.ToList()).Count;
		}
		return num;
	}

	private int Jf6eFXti6IB(string string_0, IReadOnlyDictionary<string, List<ElementId>> ireadOnlyDictionary_0)
	{
		int num = 0;
		foreach (KeyValuePair<string, List<ElementId>> item in ireadOnlyDictionary_0)
		{
			if (item.Value.Count < 2)
			{
				continue;
			}
			try
			{
				Group obj = OVKeFudwOqb.Create.NewGroup(item.Value);
				ORXeFS8WfVB(obj, string_0, "ContinuousStringer", -1, -1);
				Parameter parameter = ((Element)obj).get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.String)
				{
					parameter.Set(item.Key);
				}
				num++;
			}
			catch
			{
			}
		}
		return num;
	}

	private static bool QOVeF0vHbVf(Element element_0, string string_0)
	{
		Parameter parameter = element_0?.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
		if (parameter == null || parameter.StorageType != StorageType.String)
		{
			return false;
		}
		return (parameter.AsString() ?? string.Empty).StartsWith(string_0, StringComparison.Ordinal);
	}

	private static string njAeF2Q47eR(StairPlateGeometry stairPlateGeometry_0)
	{
		if (stairPlateGeometry_0.Role == SteelStairPlateRole.Tread)
		{
			return $"Treads_S{stairPlateGeometry_0.StoryIndex}_F{stairPlateGeometry_0.FlightIndex}";
		}
		return $"Landing_S{stairPlateGeometry_0.StoryIndex}_I{stairPlateGeometry_0.StepIndex}";
	}

	private static FamilySymbol QnMeFf78Twu(SteelStairMemberRole steelStairMemberRole_0, object object_1, object object_2, object object_3)
	{
		return steelStairMemberRole_0 switch
		{
			SteelStairMemberRole.Stringer => (FamilySymbol)object_3, 
			SteelStairMemberRole.Column => (FamilySymbol)object_1, 
			SteelStairMemberRole.LandingBeam => (FamilySymbol)object_2, 
			_ => null, 
		};
	}

	private static void CsbeFIekxFA(StairGenerationResult stairGenerationResult_0, SteelStairMemberRole steelStairMemberRole_0)
	{
		switch (steelStairMemberRole_0)
		{
		case SteelStairMemberRole.Stringer:
			stairGenerationResult_0.StringerCount++;
			break;
		case SteelStairMemberRole.LandingBeam:
			stairGenerationResult_0.BeamCount++;
			break;
		case SteelStairMemberRole.Column:
			stairGenerationResult_0.ColumnCount++;
			break;
		}
	}

	private static void Activate(params FamilySymbol[] symbols)
	{
		foreach (FamilySymbol item in symbols.Where((FamilySymbol item) => item != null).Distinct())
		{
			if (!item.IsActive)
			{
				item.Activate();
			}
		}
	}

	private static void RXjeFyeYPfg(FamilyInstance familyInstance_0)
	{
		if (familyInstance_0 != null)
		{
			try
			{
				StructuralFramingUtils.DisallowJoinAtEnd(familyInstance_0, 0);
			}
			catch
			{
			}
			try
			{
				StructuralFramingUtils.DisallowJoinAtEnd(familyInstance_0, 1);
			}
			catch
			{
			}
		}
	}

	private static void ORXeFS8WfVB(Element element_0, string string_0, string string_1, int int_0, int int_1)
	{
		if (element_0 != null)
		{
			string value = $"{"HT_STEEL_STAIR|"}{string_0}|{string_1}|S{int_0}|F{int_1}";
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.String)
			{
				parameter.Set(value);
			}
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter2 != null && !parameter2.IsReadOnly && parameter2.StorageType == StorageType.String)
			{
				parameter2.Set($"SS-{string_1}-S{int_0}-F{int_1}");
			}
		}
	}

	private static void keQeFWYyt6d(Element element_0, StairMemberLine stairMemberLine_0)
	{
		Parameter parameter = element_0?.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.String)
		{
			parameter.Set($"{stairMemberLine_0.ContinuousPathId}-P{stairMemberLine_0.SegmentIndex + 1}");
		}
	}

	private static void kmaeF8N0WDK(Element element_0, BuiltInParameter builtInParameter_0, ElementId elementId_0)
	{
		Parameter parameter = element_0?.get_Parameter(builtInParameter_0);
		if (parameter != null && !parameter.IsReadOnly)
		{
			parameter.Set(elementId_0);
		}
	}

	private static void UdqeF5EPnwP(Element element_0, BuiltInParameter builtInParameter_0, double double_0)
	{
		Parameter parameter = element_0?.get_Parameter(builtInParameter_0);
		if (parameter != null && !parameter.IsReadOnly)
		{
			parameter.Set(double_0);
		}
	}

	internal static bool CPPdhkQPq9XxwYk6geXx()
	{
		return tRRlGKQPOat4ulI0yEl0 == null;
	}
}
