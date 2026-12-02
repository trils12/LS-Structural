using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Application.Commit;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;
using HtStructural.Addin.Features.Modeling.SteelWarehouse;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

using Parameter = Autodesk.Revit.DB.Parameter;

internal sealed class WarehouseFrameCommitService
{
	private static object yuPnk8Q1W19sR8UelBS8;

	public WarehouseCommitResult p6kMIko2JV1(Document document_0, WarehouseRevitPayload warehouseRevitPayload_0)
	{
		if (document_0 == null)
		{
			throw new ArgumentNullException("document");
		}
		if (warehouseRevitPayload_0 == null)
		{
			throw new ArgumentNullException("payload");
		}
		WarehousePreflightResult warehousePreflightResult2 = new WarehousePreflightService().VMOMyxPDj0M(document_0, warehouseRevitPayload_0);
		if (warehousePreflightResult2.CanCommit)
		{
			List<string> list = warehousePreflightResult2.Warnings.ToList();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			TransactionGroup transactionGroup = new TransactionGroup(document_0, "HT - Dựng khung thép nhà xưởng");
			transactionGroup.Start();
			try
			{
				using (Transaction transaction = new Transaction(document_0, "HT - Chuẩn bị tham số và trục tầng"))
				{
					transaction.Start();
					WarehouseSharedParameters.tSjMyThM3xY(document_0);
					xo9MIYTERib(document_0, warehouseRevitPayload_0, list);
					transaction.Commit();
				}
				Dictionary<string, Element> dictionary = NTOMIF35aSi(document_0, warehouseRevitPayload_0.ProjectId);
				IReadOnlyList<CommitAction> readOnlyList = CommitActionPlanner.Plan(warehouseRevitPayload_0, dictionary.Select((KeyValuePair<string, Element> pair) =>
				{
					string key = pair.Key;
					WarehouseOwnershipData? warehouseOwnershipData2 = WarehouseOwnershipStorage.OLWMIao6HxO(pair.Value);
					object obj;
					if (warehouseOwnershipData2 != null)
					{
						obj = warehouseOwnershipData2.Signature;
						if (obj != null)
						{
							goto IL_0028;
						}
					}
					else
					{
						obj = null;
					}
					obj = string.Empty;
					goto IL_0028;
					IL_0028:
					return new ExistingOwnedElement(key, (string)obj);
				}));
				using (Transaction transaction2 = new Transaction(document_0, "HT - Create Update khung thép"))
				{
					transaction2.Start();
					Level level_ = WarehousePreflightService.FjfMyjwp706(document_0) ?? throw new InvalidOperationException("Không tìm thấy Level cơ sở sau bước chuẩn bị.");
					WeldedFamilyManifestService noaTOiMyBK8iktwKiQbR_ = WeldedFamilyManifestService.puGMyh6I5Ak();
					WeldedFamilyTypeResolver rodKVvMy5AjGHhwU4eyI_ = new WeldedFamilyTypeResolver(document_0, noaTOiMyBK8iktwKiQbR_);
					DirectShapeFallbackBuilder qflJ6DMfkU6wOd56Su4r_ = new DirectShapeFallbackBuilder(document_0);
					foreach (CommitAction item in readOnlyList)
					{
						if (item.Kind != SteelWarehouseCommitActionKind.Skip)
						{
							Element value2;
							if (item.Kind != SteelWarehouseCommitActionKind.DeleteManaged)
							{
								if (item.Desired == null)
								{
									throw new InvalidOperationException("Commit action thiếu desired item.");
								}
								if (item.Kind == SteelWarehouseCommitActionKind.Update && dictionary.TryGetValue(item.ElementKey, out var value))
								{
									document_0.Delete(value.Id);
								}
								Element element_ = G92MIAVbMrg(document_0, level_, warehouseRevitPayload_0, item.Desired, rodKVvMy5AjGHhwU4eyI_, qflJ6DMfkU6wOd56Su4r_, list);
								COBMIpTSx73(element_, item.Desired);
								WarehouseOwnershipStorage.CoqMIgp9gBX(element_, warehouseRevitPayload_0.ProjectId, item.Desired.ElementKey, item.Desired.Signature, "Member");
								WarehouseSharedParameters.GcoMy3cHdox(element_, warehouseRevitPayload_0, item.Desired);
								if (item.Kind == SteelWarehouseCommitActionKind.Create)
								{
									num++;
								}
								else
								{
									num2++;
								}
							}
							else if (dictionary.TryGetValue(item.ElementKey, out value2))
							{
								document_0.Delete(value2.Id);
								num3++;
							}
						}
						else
						{
							num4++;
						}
					}
					transaction2.Commit();
				}
				transactionGroup.Assimilate();
				return new WarehouseCommitResult(bool_1: true, num, num2, num3, num4, list.Distinct().ToList(), null);
			}
			catch (Exception ex)
			{
				if (transactionGroup.GetStatus() == TransactionStatus.Started)
				{
					transactionGroup.RollBack();
				}
				return new WarehouseCommitResult(bool_1: false, 0, 0, 0, 0, list, ex.Message);
			}
			finally
			{
				transactionGroup.Dispose();
			}
		}
		return new WarehouseCommitResult(bool_1: false, 0, 0, 0, 0, warehousePreflightResult2.Warnings, string.Join(Environment.NewLine, warehousePreflightResult2.Errors));
	}

	private static Element G92MIAVbMrg(Document document_0, Level level_0, WarehouseRevitPayload warehouseRevitPayload_0, WarehouseMemberPayload warehouseMemberPayload_0, WeldedFamilyTypeResolver weldedFamilyTypeResolver_0, DirectShapeFallbackBuilder directShapeFallbackBuilder_0, ICollection<string> icollection_0)
	{
		SubTransaction subTransaction = new SubTransaction(document_0);
		subTransaction.Start();
		try
		{
			FamilySymbol symbol = weldedFamilyTypeResolver_0.wqHMy7nNelC(warehouseMemberPayload_0.Section, warehouseMemberPayload_0.Role);
			MemberPlacementFrame memberPlacementFrame2 = MemberPlacementHelper.Create(warehouseMemberPayload_0.Start, warehouseMemberPayload_0.End, warehouseMemberPayload_0.Anchor, warehouseMemberPayload_0.Section.Start.DepthMm, warehouseMemberPayload_0.Section.End.DepthMm, warehouseMemberPayload_0.RotationDegrees, warehouseMemberPayload_0.MirrorSection);
			Line line = Line.CreateBound(memberPlacementFrame2.StartCenter, memberPlacementFrame2.EndCenter);
			StructuralType structuralType = ((!IsColumn(warehouseMemberPayload_0.Role)) ? StructuralType.Beam : StructuralType.Column);
			FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(line, symbol, level_0, structuralType);
			double num = warehouseMemberPayload_0.RotationDegrees * Math.PI / 180.0;
			if (!(Math.Abs(num) <= 1E-09))
			{
				ElementTransformUtils.RotateElement(document_0, familyInstance.Id, line, num);
			}
			if (warehouseMemberPayload_0.MirrorSection && familyInstance.CanFlipHand)
			{
				familyInstance.flipHand();
			}
			subTransaction.Commit();
			return familyInstance;
		}
		catch (Exception ex)
		{
			if (subTransaction.GetStatus() == TransactionStatus.Started)
			{
				subTransaction.RollBack();
			}
			string mark;
			FrameMemberRole role;
			WeldedSectionDefinition section;
			FramePoint3 start;
			FramePoint3 end;
			SectionAnchor anchor;
			double rotationDegrees;
			bool mirrorSection;
			object obj;
			if (warehouseRevitPayload_0.AllowDirectShapeFallback)
			{
				Material material = GhgMIzWBbwC(document_0, warehouseMemberPayload_0.Section.MaterialName);
				mark = warehouseMemberPayload_0.Mark;
				role = warehouseMemberPayload_0.Role;
				section = warehouseMemberPayload_0.Section;
				start = warehouseMemberPayload_0.Start;
				end = warehouseMemberPayload_0.End;
				anchor = warehouseMemberPayload_0.Anchor;
				rotationDegrees = warehouseMemberPayload_0.RotationDegrees;
				mirrorSection = warehouseMemberPayload_0.MirrorSection;
				if (material != null)
				{
					obj = material.Id;
					if (obj != null)
					{
						goto IL_018c;
					}
				}
				else
				{
					obj = null;
				}
				obj = ElementId.InvalidElementId;
				goto IL_018c;
			}
			throw;
			IL_018c:
			DirectShapeFallbackResult directShapeFallbackResult2 = directShapeFallbackBuilder_0.Create(mark, role, section, start, end, anchor, rotationDegrees, mirrorSection, (ElementId)obj);
			icollection_0.Add(directShapeFallbackResult2.Warning + " Native error: " + ex.Message);
			return directShapeFallbackResult2.Element;
		}
		finally
		{
			subTransaction.Dispose();
		}
	}

	private static Dictionary<string, Element> NTOMIF35aSi(Document document_0, string string_0)
	{
		ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new BuiltInCategory[2]
		{
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_StructuralColumns
		});
		Dictionary<string, Element> dictionary = new Dictionary<string, Element>(StringComparer.Ordinal);
		foreach (Element item in new FilteredElementCollector(document_0).WherePasses(filter).WhereElementIsNotElementType())
		{
			WarehouseOwnershipData warehouseOwnershipData2 = WarehouseOwnershipStorage.OLWMIao6HxO(item);
			if (warehouseOwnershipData2 != null && string.Equals(warehouseOwnershipData2.Kind, "Member", StringComparison.Ordinal) && string.Equals(warehouseOwnershipData2.ProjectId, string_0, StringComparison.Ordinal))
			{
				if (dictionary.ContainsKey(warehouseOwnershipData2.ElementKey))
				{
					throw new InvalidOperationException("Ownership ElementKey bị trùng trong model: " + warehouseOwnershipData2.ElementKey);
				}
				dictionary.Add(warehouseOwnershipData2.ElementKey, item);
			}
		}
		return dictionary;
	}

	private static void xo9MIYTERib(Document document_0, WarehouseRevitPayload warehouseRevitPayload_0, ICollection<string> icollection_0)
	{
		Level level = WarehousePreflightService.FjfMyjwp706(document_0);
		if (level == null)
		{
			if (!warehouseRevitPayload_0.CreateReferenceGeometry)
			{
				throw new InvalidOperationException("Thiếu Level cơ sở.");
			}
			level = Level.Create(document_0, 0.0);
			level.Name = MUoMId6ITgk(document_0, warehouseRevitPayload_0.BaseLevelName, level.Id);
			WarehouseOwnershipStorage.CoqMIgp9gBX(level, warehouseRevitPayload_0.ProjectId, "LEVEL:BASE", "0", "Level");
		}
		if (!warehouseRevitPayload_0.CreateReferenceGeometry)
		{
			return;
		}
		Dictionary<string, Grid> dictionary = new FilteredElementCollector(document_0).OfClass(typeof(Grid)).Cast<Grid>().GroupBy((Grid item) => item.Name, StringComparer.OrdinalIgnoreCase)
			.ToDictionary((IGrouping<string, Grid> group) => group.Key, (IGrouping<string, Grid> group) => group.First(), StringComparer.OrdinalIgnoreCase);
		foreach (WarehouseGridLine grid2 in warehouseRevitPayload_0.Grids)
		{
			if (!dictionary.ContainsKey(grid2.Name))
			{
				Grid grid = Grid.Create(document_0, Line.CreateBound(v13MyVfjhHT(grid2.Start), v13MyVfjhHT(grid2.End)));
				grid.Name = grid2.Name;
				WarehouseOwnershipStorage.CoqMIgp9gBX(grid, warehouseRevitPayload_0.ProjectId, grid2.Key, grid2.Key, "Grid");
				dictionary.Add(grid2.Name, grid);
			}
			else
			{
				icollection_0.Add("Giữ nguyên Grid có sẵn: " + grid2.Name);
			}
		}
	}

	private static string MUoMId6ITgk(Document document_0, string string_0, ElementId elementId_0)
	{
		HashSet<string> hashSet = new HashSet<string>(from Level item in new FilteredElementCollector(document_0).OfClass(typeof(Level))
			where item.Id.bqynAg4Pog4() != elementId_0.bqynAg4Pog4()
			select item.Name, StringComparer.OrdinalIgnoreCase);
		if (!hashSet.Contains(string_0))
		{
			return string_0;
		}
		int num = 2;
		while (hashSet.Contains(string_0 + "-" + num))
		{
			num++;
		}
		return string_0 + "-" + num;
	}

	private static void COBMIpTSx73(Element element_0, WarehouseMemberPayload warehouseMemberPayload_0)
	{
		FA2MItmbhjK(element_0, BuiltInParameter.DOOR_NUMBER, warehouseMemberPayload_0.Mark);
		FA2MItmbhjK(element_0, BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS, "HtStructural SteelWarehouse · " + warehouseMemberPayload_0.FrameKey);
	}

	private static void FA2MItmbhjK(Element element_0, BuiltInParameter builtInParameter_0, string string_0)
	{
		Parameter parameter = element_0.get_Parameter(builtInParameter_0);
		if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.String)
		{
			parameter.Set(string_0);
		}
	}

	private static Material? GhgMIzWBbwC(Document document_0, string string_0)
	{
		return new FilteredElementCollector(document_0).OfClass(typeof(Material)).Cast<Material>().FirstOrDefault((Material item) => string.Equals(item.Name, string_0, StringComparison.OrdinalIgnoreCase));
	}

	private static bool IsColumn(FrameMemberRole role)
	{
		if (role == FrameMemberRole.Column)
		{
			return true;
		}
		return role == FrameMemberRole.MezzanineColumn;
	}

	private static XYZ v13MyVfjhHT(FramePoint3 framePoint3_0)
	{
		return new XYZ(UnitUtils.ConvertToInternalUnits(framePoint3_0.X, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(framePoint3_0.Y, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(framePoint3_0.Z, UnitTypeId.Millimeters));
	}

	internal static bool KhxJJpQ18G4EAYOa0ehe()
	{
		return yuPnk8Q1W19sR8UelBS8 == null;
	}
}
