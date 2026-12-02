using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.ModelFromIFCLink;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;

public class ModelFromIfcLinkViewModel : ObservableObject
{
	private readonly UIDocument K21lGpgrMhs;

	private RevitLinkInstance g6MlGt6REq7;

	private string WghlGzlV8m4 = "Chua chon file Link IFC.";

	private bool uLvlhV7nQxu;

	[CompilerGenerated]
	private readonly ObservableCollection<RevitLinkInstance> R6vlhnG3dhl = new ObservableCollection<RevitLinkInstance>();

	[CompilerGenerated]
	private readonly ObservableCollection<IfcTypeMappingGroup> bJdlhseqrdI = new ObservableCollection<IfcTypeMappingGroup>();

	[CompilerGenerated]
	private readonly ICommand J2SlhHa5LPL;

	[CompilerGenerated]
	private readonly ICommand QFdlhUCSTd7;

	private static object hMg9FyQQeI3CKZ1X1lUO;

	public ObservableCollection<RevitLinkInstance> AvailableLinks
	{
		[CompilerGenerated]
		get
		{
			return R6vlhnG3dhl;
		}
	}

	public ObservableCollection<IfcTypeMappingGroup> MappingGroups
	{
		[CompilerGenerated]
		get
		{
			return bJdlhseqrdI;
		}
	}

	public RevitLinkInstance SelectedLink
	{
		get
		{
			return g6MlGt6REq7;
		}
		set
		{
			if (g6MlGt6REq7 != value)
			{
				g6MlGt6REq7 = value;
				OnPropertyChanged("SelectedLink");
				wArlGqlS1kx();
			}
		}
	}

	public string StatusMessage
	{
		get
		{
			return WghlGzlV8m4;
		}
		set
		{
			WghlGzlV8m4 = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public bool IsProcessing
	{
		get
		{
			return uLvlhV7nQxu;
		}
		set
		{
			uLvlhV7nQxu = value;
			OnPropertyChanged("IsProcessing");
		}
	}

	public ICommand ScanCommand
	{
		[CompilerGenerated]
		get
		{
			return J2SlhHa5LPL;
		}
	}

	public ICommand ReconstructCommand
	{
		[CompilerGenerated]
		get
		{
			return QFdlhUCSTd7;
		}
	}

	public ModelFromIfcLinkViewModel(UIDocument uidocument_1)
	{
		K21lGpgrMhs = uidocument_1;
		J2SlhHa5LPL = new RelayCommand((object object_2) =>
		{
			wArlGqlS1kx();
		}, (object object_2) => SelectedLink != null && !IsProcessing);
		QFdlhUCSTd7 = new RelayCommand((object object_2) =>
		{
			DpElGEEhjuu();
		}, (object object_2) => MappingGroups.Any((IfcTypeMappingGroup g) => g.IsMapped) && !IsProcessing);
		PVxlGOGWBmi();
	}

	private void PVxlGOGWBmi()
	{
		AvailableLinks.Clear();
		foreach (RevitLinkInstance item in new FilteredElementCollector(K21lGpgrMhs.Document).OfClass(typeof(RevitLinkInstance)).Cast<RevitLinkInstance>().ToList())
		{
			AvailableLinks.Add(item);
		}
		if (AvailableLinks.Count > 0)
		{
			SelectedLink = AvailableLinks[0];
		}
	}

	private void wArlGqlS1kx()
	{
		if (SelectedLink == null)
		{
			return;
		}
		IsProcessing = true;
		StatusMessage = "Dang quet hinh hoc file Link IFC...";
		MappingGroups.Clear();
		try
		{
			List<BuiltInCategory> list_ = new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns,
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_Floors
			};
			List<IfcElementData> list = IfcGeometryExtractor.FEblGr1shwf(SelectedLink, list_);
			if (list.Count != 0)
			{
				List<IfcTypeMappingGroup> list2 = e6FlGgVJG8U(list);
				List<NamedFamilyOption> list3 = DQDlGaeIZcU(BuiltInCategory.OST_StructuralColumns);
				List<NamedFamilyOption> list4 = DQDlGaeIZcU(BuiltInCategory.OST_StructuralFraming);
				List<NamedFamilyOption> list5 = DQDlGaeIZcU(BuiltInCategory.OST_Floors);
				foreach (IfcTypeMappingGroup item in list2)
				{
					if (item.Category == BuiltInCategory.OST_StructuralColumns || item.Category == BuiltInCategory.OST_Columns)
					{
						foreach (NamedFamilyOption item2 in list3)
						{
							item.AvailableFamilies.Add(item2);
						}
					}
					else if (item.Category != BuiltInCategory.OST_StructuralFraming)
					{
						if (item.Category == BuiltInCategory.OST_Floors)
						{
							foreach (NamedFamilyOption item3 in list5)
							{
								item.AvailableFamilies.Add(item3);
							}
						}
					}
					else
					{
						foreach (NamedFamilyOption item4 in list4)
						{
							item.AvailableFamilies.Add(item4);
						}
					}
					WqllGKDhH25(item);
					MappingGroups.Add(item);
				}
				StatusMessage = $"Quet hoan tat. Phat hien {list.Count} cau kien ({MappingGroups.Count} nhom tiet dien).";
			}
			else
			{
				StatusMessage = "Khong tim thay cau kien Cot, Dam, San nao trong file Link.";
				IsProcessing = false;
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi khi quet: " + ex.Message;
		}
		finally
		{
			IsProcessing = false;
		}
	}

	private List<IfcTypeMappingGroup> e6FlGgVJG8U(List<IfcElementData> list_0)
	{
		List<IfcTypeMappingGroup> list = new List<IfcTypeMappingGroup>();
		foreach (IfcElementData item in list_0)
		{
			BuiltInCategory pHgJGMj21X2 = ((item.Element.Category.Id.bqynAg4Pog4() != -2000100) ? ((BuiltInCategory)item.Element.Category.Id.bqynAg4Pog4()) : BuiltInCategory.OST_StructuralColumns);
			string oCBJG9hi9yx = "";
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			bool isRound = false;
			if (!(item is IfcColumnData ifcColumnData2))
			{
				if (!(item is IfcBeamData ifcBeamData2))
				{
					if (item is IfcSlabData ifcSlabData)
					{
						num3 = ifcSlabData.Thickness;
						int value = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(num3, UnitTypeId.Millimeters));
						oCBJG9hi9yx = $"Day {value}mm";
					}
				}
				else
				{
					num = ifcBeamData2.Width;
					num2 = ifcBeamData2.Height;
					int value2 = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(num, UnitTypeId.Millimeters));
					int value3 = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(num2, UnitTypeId.Millimeters));
					oCBJG9hi9yx = $"{value2}x{value3}";
				}
			}
			else
			{
				num = ifcColumnData2.Width;
				num2 = ifcColumnData2.Height;
				num4 = ifcColumnData2.Diameter;
				if (!(isRound = ifcColumnData2.IsRound))
				{
					int value4 = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(num, UnitTypeId.Millimeters));
					int value5 = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(num2, UnitTypeId.Millimeters));
					oCBJG9hi9yx = $"Chu nhat {value4}x{value5}";
				}
				else
				{
					int value6 = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(num4, UnitTypeId.Millimeters));
					oCBJG9hi9yx = $"Tron D{value6}";
				}
			}
			IfcTypeMappingGroup ifcTypeMappingGroup = list.FirstOrDefault((IfcTypeMappingGroup g) => g.Category == pHgJGMj21X2 && g.DimensionsString == oCBJG9hi9yx);
			if (ifcTypeMappingGroup == null)
			{
				ifcTypeMappingGroup = new IfcTypeMappingGroup
				{
					Category = pHgJGMj21X2,
					DimensionsString = oCBJG9hi9yx,
					Width = num,
					Height = num2,
					Thickness = num3,
					Diameter = num4,
					IsRound = isRound,
					Count = 0
				};
				list.Add(ifcTypeMappingGroup);
			}
			ifcTypeMappingGroup.Elements.Add(item);
			ifcTypeMappingGroup.Count++;
		}
		return (from g in list
			orderby g.CategoryName, g.DimensionsString
			select g).ToList();
	}

	private List<NamedFamilyOption> DQDlGaeIZcU(BuiltInCategory builtInCategory_0)
	{
		List<NamedFamilyOption> list = new List<NamedFamilyOption>();
		Document document = K21lGpgrMhs.Document;
		if (builtInCategory_0 != BuiltInCategory.OST_Floors)
		{
			foreach (Family item in (from Family f in new FilteredElementCollector(document).OfClass(typeof(Family))
				where f.FamilyCategory != null && f.FamilyCategory.Id.bqynAg4Pog4() == (int)builtInCategory_0
				select f).ToList())
			{
				list.Add(new NamedFamilyOption
				{
					Name = item.Name,
					SourceObject = item
				});
			}
		}
		else
		{
			List<FloorType> list2 = new FilteredElementCollector(document).OfClass(typeof(FloorType)).Cast<FloorType>().ToList();
			if (list2.Count > 0)
			{
				list.Add(new NamedFamilyOption
				{
					Name = "San he thong (Floor)",
					SourceObject = list2[0]
				});
			}
		}
		return list;
	}

	private void WqllGKDhH25(IfcTypeMappingGroup ifcTypeMappingGroup_0)
	{
		if (ifcTypeMappingGroup_0.AvailableFamilies.Count == 0)
		{
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		if (ifcTypeMappingGroup_0.Category != BuiltInCategory.OST_Floors)
		{
			if (!ifcTypeMappingGroup_0.IsRound)
			{
				num = Math.Round(UnitUtils.ConvertFromInternalUnits(ifcTypeMappingGroup_0.Width, UnitTypeId.Millimeters));
				num2 = Math.Round(UnitUtils.ConvertFromInternalUnits(ifcTypeMappingGroup_0.Height, UnitTypeId.Millimeters));
			}
			else
			{
				num = Math.Round(UnitUtils.ConvertFromInternalUnits(ifcTypeMappingGroup_0.Diameter, UnitTypeId.Millimeters));
			}
		}
		else
		{
			num = Math.Round(UnitUtils.ConvertFromInternalUnits(ifcTypeMappingGroup_0.Thickness, UnitTypeId.Millimeters));
		}
		foreach (NamedFamilyOption availableFamily in ifcTypeMappingGroup_0.AvailableFamilies)
		{
			ifcTypeMappingGroup_0.SelectedFamily = availableFamily;
			foreach (ElementTypeOption availableSymbol in ifcTypeMappingGroup_0.AvailableSymbols)
			{
				string text = availableSymbol.Name.ToLower();
				if (ifcTypeMappingGroup_0.Category != BuiltInCategory.OST_Floors)
				{
					if (!ifcTypeMappingGroup_0.IsRound)
					{
						if ((text.Contains(num.ToString()) && text.Contains(num2.ToString())) || (text.Contains(num2.ToString()) && text.Contains(num.ToString())))
						{
							ifcTypeMappingGroup_0.SelectedSymbol = availableSymbol;
							return;
						}
					}
					else if (text.Contains(num.ToString()))
					{
						ifcTypeMappingGroup_0.SelectedSymbol = availableSymbol;
						return;
					}
				}
				else if (text.Contains(num.ToString()))
				{
					ifcTypeMappingGroup_0.SelectedSymbol = availableSymbol;
					return;
				}
			}
		}
		if (ifcTypeMappingGroup_0.AvailableFamilies.Count > 0)
		{
			ifcTypeMappingGroup_0.SelectedFamily = ifcTypeMappingGroup_0.AvailableFamilies[0];
		}
	}

	private void DpElGEEhjuu()
	{
		IsProcessing = true;
		StatusMessage = "Dang thuc hien dung lai cau kien...";
		Document document = K21lGpgrMhs.Document;
		int num = 0;
		try
		{
			using (Transaction transaction = new Transaction(document, "Dung element tu IFC"))
			{
				transaction.Start();
				foreach (IfcTypeMappingGroup mappingGroup in MappingGroups)
				{
					if (!mappingGroup.IsMapped)
					{
						continue;
					}
					ElementType elementType = zYWlG4I3SyF(document, mappingGroup);
					if (elementType == null)
					{
						continue;
					}
					foreach (IfcElementData element in mappingGroup.Elements)
					{
						if (!(element is IfcColumnData ifcColumnData2))
						{
							if (element is IfcBeamData ifcBeamData2)
							{
								Level level = IfcGeometryExtractor.xKPlGWBZhhj(document, ifcBeamData2.ElevationGlobal, out var double_);
								if (level != null && elementType is FamilySymbol familySymbol)
								{
									if (!familySymbol.IsActive)
									{
										familySymbol.Activate();
									}
									FamilyInstance familyInstance = document.Create.NewFamilyInstance(ifcBeamData2.LocationCurveGlobal, familySymbol, level, StructuralType.Beam);
									((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION)?.Set(double_);
									((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION)?.Set(double_);
									((Element)familyInstance).get_Parameter(BuiltInParameter.Y_JUSTIFICATION)?.Set(2);
									((Element)familyInstance).get_Parameter(BuiltInParameter.Z_JUSTIFICATION)?.Set(0);
									num++;
								}
							}
							else
							{
								if (!(element is IfcSlabData ifcSlabData))
								{
									continue;
								}
								Level level2 = IfcGeometryExtractor.xKPlGWBZhhj(document, ifcSlabData.ElevationGlobal, out var double_2);
								if (level2 != null && elementType is FloorType floorType)
								{
									Floor floor = Floor.Create(document, ifcSlabData.ProfileGlobal, floorType.Id, level2.Id);
									if (floor != null)
									{
										((Element)floor).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM)?.Set(double_2);
										num++;
									}
								}
							}
							continue;
						}
						Level level3 = IfcGeometryExtractor.xKPlGWBZhhj(document, ifcColumnData2.BaseElevationGlobal, out var double_3);
						if (level3 == null || !(elementType is FamilySymbol familySymbol2))
						{
							continue;
						}
						if (!familySymbol2.IsActive)
						{
							familySymbol2.Activate();
						}
						FamilyInstance familyInstance2 = document.Create.NewFamilyInstance(ifcColumnData2.LocationGlobal, familySymbol2, level3, StructuralType.Column);
						((Element)familyInstance2).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.Set(double_3);
						Level level4 = IfcGeometryExtractor.xKPlGWBZhhj(document, ifcColumnData2.TopElevationGlobal, out var double_4);
						if (level4 != null)
						{
							if (level4.Id == level3.Id && !(Math.Abs(double_4 - double_3) >= 0.05))
							{
								double_4 = double_3 + 3.0;
							}
							((Element)familyInstance2).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM)?.Set(level4.Id);
							((Element)familyInstance2).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM)?.Set(double_4);
						}
						if (!(Math.Abs(ifcColumnData2.RotationAngle) <= 0.001))
						{
							Line axis = Line.CreateBound(ifcColumnData2.LocationGlobal, ifcColumnData2.LocationGlobal + XYZ.BasisZ);
							ElementTransformUtils.RotateElement(document, familyInstance2.Id, axis, ifcColumnData2.RotationAngle);
						}
						num++;
					}
				}
				transaction.Commit();
			}
			StatusMessage = $"Hoan tat! Da dung lai thanh cong {num} cau kien.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi khi thuc thi: " + ex.Message;
		}
		finally
		{
			IsProcessing = false;
		}
	}

	private ElementType zYWlG4I3SyF(Document document_0, IfcTypeMappingGroup ifcTypeMappingGroup_0)
	{
		if (ifcTypeMappingGroup_0.SelectedSymbol == null)
		{
			if (ifcTypeMappingGroup_0.SelectedFamily == null)
			{
				return null;
			}
			object sourceObject = ifcTypeMappingGroup_0.SelectedFamily.SourceObject;
			string i75JGNbxeIN = "";
			if (ifcTypeMappingGroup_0.Category == BuiltInCategory.OST_Floors)
			{
				int value = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(ifcTypeMappingGroup_0.Thickness, UnitTypeId.Millimeters));
				i75JGNbxeIN = $"S{value}";
			}
			else if (!ifcTypeMappingGroup_0.IsRound)
			{
				int value2 = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(ifcTypeMappingGroup_0.Width, UnitTypeId.Millimeters));
				int value3 = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(ifcTypeMappingGroup_0.Height, UnitTypeId.Millimeters));
				i75JGNbxeIN = ((ifcTypeMappingGroup_0.Category != BuiltInCategory.OST_StructuralFraming) ? $"C{value2}x{value3}" : $"B{value2}x{value3}");
			}
			else
			{
				int value4 = (int)Math.Round(UnitUtils.ConvertFromInternalUnits(ifcTypeMappingGroup_0.Diameter, UnitTypeId.Millimeters));
				i75JGNbxeIN = $"D{value4}";
			}
			if (sourceObject is Family family)
			{
				foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
				{
					if (document_0.GetElement(familySymbolId) is FamilySymbol familySymbol && familySymbol.Name.Equals(i75JGNbxeIN, StringComparison.OrdinalIgnoreCase))
					{
						return familySymbol;
					}
				}
				ElementId elementId = family.GetFamilySymbolIds().FirstOrDefault();
				if (elementId == ElementId.InvalidElementId)
				{
					return null;
				}
				if (!(document_0.GetElement(elementId) is FamilySymbol familySymbol2))
				{
					return null;
				}
				if (familySymbol2.Duplicate(i75JGNbxeIN) is FamilySymbol familySymbol3)
				{
					GLmlGo5a8tT(familySymbol3, ifcTypeMappingGroup_0);
					return familySymbol3;
				}
			}
			else if (sourceObject is ElementType elementType)
			{
				ElementType elementType2 = new FilteredElementCollector(document_0).OfClass(elementType.GetType()).Cast<ElementType>().FirstOrDefault((ElementType t) => t.Name.Equals(i75JGNbxeIN, StringComparison.OrdinalIgnoreCase));
				if (elementType2 != null)
				{
					return elementType2;
				}
				ElementType elementType3 = elementType.Duplicate(i75JGNbxeIN);
				if (elementType3 != null)
				{
					GLmlGo5a8tT(elementType3, ifcTypeMappingGroup_0);
					return elementType3;
				}
			}
			return null;
		}
		return ifcTypeMappingGroup_0.SelectedSymbol.SourceType;
	}

	private void GLmlGo5a8tT(ElementType elementType_0, IfcTypeMappingGroup ifcTypeMappingGroup_0)
	{
		if (ifcTypeMappingGroup_0.Category != BuiltInCategory.OST_Floors)
		{
			if (ifcTypeMappingGroup_0.IsRound)
			{
				qAwlGdUTotX(new string[4] { "Diameter", "d", "Kính", "b" }, ifcTypeMappingGroup_0.Diameter);
				return;
			}
			qAwlGdUTotX(new string[5] { "b", "Width", "Base", "Rộng", "B" }, ifcTypeMappingGroup_0.Width);
			qAwlGdUTotX(new string[5] { "h", "Height", "Depth", "Cao", "H" }, ifcTypeMappingGroup_0.Height);
		}
		else
		{
			if (!(elementType_0 is FloorType floorType))
			{
				return;
			}
			CompoundStructure compoundStructure = floorType.GetCompoundStructure();
			if (compoundStructure != null)
			{
				int firstCoreLayerIndex = compoundStructure.GetFirstCoreLayerIndex();
				if (firstCoreLayerIndex != -1)
				{
					compoundStructure.SetLayerWidth(firstCoreLayerIndex, ifcTypeMappingGroup_0.Thickness);
					floorType.SetCompoundStructure(compoundStructure);
				}
			}
		}
		void qAwlGdUTotX(string[] string_1, double double_0)
		{
			int num = 0;
			Parameter parameter;
			while (true)
			{
				if (num >= string_1.Length)
				{
					return;
				}
				string name = string_1[num];
				parameter = elementType_0.LookupParameter(name);
				if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Double)
				{
					break;
				}
				num++;
			}
			parameter.Set(double_0);
		}
	}

	[CompilerGenerated]
	private void KPclGk78sXN(object object_2)
	{
		wArlGqlS1kx();
	}

	[CompilerGenerated]
	private bool J03lGAixM5u(object object_2)
	{
		if (SelectedLink == null)
		{
			return false;
		}
		return !IsProcessing;
	}

	[CompilerGenerated]
	private void AK8lGF7gFey(object object_2)
	{
		DpElGEEhjuu();
	}

	[CompilerGenerated]
	private bool ub2lGY00Nyg(object object_2)
	{
		if (MappingGroups.Any((IfcTypeMappingGroup g) => g.IsMapped))
		{
			return !IsProcessing;
		}
		return false;
	}

	internal static bool F1IfUHQQlm4x7klSOx9o()
	{
		return hMg9FyQQeI3CKZ1X1lUO == null;
	}
}
