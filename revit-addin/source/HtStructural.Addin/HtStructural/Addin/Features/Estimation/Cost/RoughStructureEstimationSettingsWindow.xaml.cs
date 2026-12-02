using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Estimation.Cost;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public partial class RoughStructureEstimationSettingsWindow : BaseWindow, IComponentConnector
{
	private readonly string LseFE5QcVX;

	private readonly Document FAOF4U0S7G;

	private List<CostFamilySetting> ox6FoxXgUP = new List<CostFamilySetting>();

	[CompilerGenerated]
	private List<CostCategoryOption> ojfFk7sULx = new List<CostCategoryOption>
	{
		new CostCategoryOption
		{
			Category = "Foundation",
			DisplayName = "Móng"
		},
		new CostCategoryOption
		{
			Category = "Column",
			DisplayName = "Cột BT"
		},
		new CostCategoryOption
		{
			Category = "Beam",
			DisplayName = "Dầm BT"
		},
		new CostCategoryOption
		{
			Category = "Floor",
			DisplayName = "Sàn BT"
		},
		new CostCategoryOption
		{
			Category = "Wall",
			DisplayName = "Vách"
		},
		new CostCategoryOption
		{
			Category = "BrickWall",
			DisplayName = "Tường Gạch"
		},
		new CostCategoryOption
		{
			Category = "StoneMasonry",
			DisplayName = "Đá Hộc"
		},
		new CostCategoryOption
		{
			Category = "Excavation",
			DisplayName = "Đào đất"
		},
		new CostCategoryOption
		{
			Category = "SteelColumn",
			DisplayName = "Cột Thép"
		},
		new CostCategoryOption
		{
			Category = "SteelBeam",
			DisplayName = "Dầm Thép"
		},
		new CostCategoryOption
		{
			Category = "Staircase",
			DisplayName = "Cầu thang"
		},
		new CostCategoryOption
		{
			Category = "Lintel",
			DisplayName = "Lanh tô"
		},
		new CostCategoryOption
		{
			Category = "StiffenerColumn",
			DisplayName = "Bổ trụ"
		},
		new CostCategoryOption
		{
			Category = "LeanConcrete",
			DisplayName = "Bê tông lót"
		},
		new CostCategoryOption
		{
			Category = "Other",
			DisplayName = "Cấu kiện khác"
		},
		new CostCategoryOption
		{
			Category = "Ignore",
			DisplayName = "Bỏ qua"
		}
	};

	[CompilerGenerated]
	private List<string> tGjFA35O5G = new List<string>();

	[CompilerGenerated]
	private List<string> KaxFFI58ee = new List<string>();

	[CompilerGenerated]
	private List<string> DHgFYs5D4B = new List<string> { "1", "2", "3", "4", "5" };

	private bool C5lFdvPplI;

	private static object dw6Mf5hgZMUYvPh7EPnh;

	public List<CostCategoryOption> CategoriesList
	{
		[CompilerGenerated]
		get
		{
			return ojfFk7sULx;
		}
		[CompilerGenerated]
		set
		{
			ojfFk7sULx = value;
		}
	}

	public List<string> RebarParameterNames
	{
		[CompilerGenerated]
		get
		{
			return tGjFA35O5G;
		}
		[CompilerGenerated]
		set
		{
			tGjFA35O5G = value;
		}
	}

	public List<string> HostParameterNames
	{
		[CompilerGenerated]
		get
		{
			return KaxFFI58ee;
		}
		[CompilerGenerated]
		set
		{
			KaxFFI58ee = value;
		}
	}

	public List<string> DefaultValuesList
	{
		[CompilerGenerated]
		get
		{
			return DHgFYs5D4B;
		}
		[CompilerGenerated]
		set
		{
			DHgFYs5D4B = value;
		}
	}

	public RoughStructureEstimationSettingsWindow(string string_1, Document document_1)
	{
		InitializeComponent();
		LseFE5QcVX = string_1;
		FAOF4U0S7G = document_1;
		rZcFqEkGTL();
		DataContext = this;
		mE0FgQXF7N();
	}

	private void rZcFqEkGTL()
	{
		try
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			hashSet.Add("SO_CAU_KIEN");
			hashSet.Add("SO_LUONG_CAU_KIEN");
			hashSet.Add("SoLuong");
			hashSet.Add("Quantity");
			foreach (Element item in new FilteredElementCollector(FAOF4U0S7G).OfClass(typeof(Rebar)).WhereElementIsNotElementType().Take(100)
				.ToList())
			{
				foreach (Parameter parameter5 in item.Parameters)
				{
					if (parameter5.Definition != null && !string.IsNullOrEmpty(parameter5.Definition.Name))
					{
						hashSet.Add(parameter5.Definition.Name);
					}
				}
				ElementId typeId = item.GetTypeId();
				if (!(typeId != ElementId.InvalidElementId))
				{
					continue;
				}
				Element element = FAOF4U0S7G.GetElement(typeId);
				if (element == null)
				{
					continue;
				}
				foreach (Parameter parameter6 in element.Parameters)
				{
					if (parameter6.Definition != null && !string.IsNullOrEmpty(parameter6.Definition.Name))
					{
						hashSet.Add(parameter6.Definition.Name);
					}
				}
			}
			RebarParameterNames = hashSet.OrderBy((string x) => x).ToList();
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			hashSet2.Add("SO_CAU_KIEN");
			hashSet2.Add("SO_LUONG_CAU_KIEN");
			hashSet2.Add("SoLuong");
			hashSet2.Add("Quantity");
			hashSet2.Add("Mark");
			foreach (BuiltInCategory item2 in new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns,
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_StructuralFoundation,
				BuiltInCategory.OST_Floors,
				BuiltInCategory.OST_Walls,
				BuiltInCategory.OST_Stairs,
				BuiltInCategory.OST_GenericModel
			})
			{
				foreach (Element item3 in new FilteredElementCollector(FAOF4U0S7G).OfCategory(item2).WhereElementIsNotElementType().Take(30)
					.ToList())
				{
					foreach (Parameter parameter7 in item3.Parameters)
					{
						if (parameter7.Definition != null && !string.IsNullOrEmpty(parameter7.Definition.Name))
						{
							hashSet2.Add(parameter7.Definition.Name);
						}
					}
					ElementId typeId2 = item3.GetTypeId();
					if (!(typeId2 != ElementId.InvalidElementId))
					{
						continue;
					}
					Element element2 = FAOF4U0S7G.GetElement(typeId2);
					if (element2 == null)
					{
						continue;
					}
					foreach (Parameter parameter8 in element2.Parameters)
					{
						if (parameter8.Definition != null && !string.IsNullOrEmpty(parameter8.Definition.Name))
						{
							hashSet2.Add(parameter8.Definition.Name);
						}
					}
				}
			}
			HostParameterNames = hashSet2.OrderBy((string x) => x).ToList();
		}
		catch (Exception)
		{
			RebarParameterNames = new List<string> { "SO_CAU_KIEN", "SO_LUONG_CAU_KIEN", "SoLuong", "Quantity" };
			HostParameterNames = new List<string> { "SO_CAU_KIEN", "SO_LUONG_CAU_KIEN", "SoLuong", "Quantity", "Mark" };
		}
	}

	private void mE0FgQXF7N()
	{
		try
		{
			Dictionary<string, CostFamilySetting> dictionary = CostEstimationDatabase.hItslPiQ4t1(LseFE5QcVX).ToDictionary((CostFamilySetting x) => x.FamilyName, (CostFamilySetting x) => x, StringComparer.OrdinalIgnoreCase);
			List<CostFamilySetting> list = new List<CostFamilySetting>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns,
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_StructuralFoundation,
				BuiltInCategory.OST_GenericModel,
				BuiltInCategory.OST_Stairs
			});
			foreach (Element item in new FilteredElementCollector(FAOF4U0S7G).WherePasses(filter).WhereElementIsNotElementType().ToList())
			{
				if (!(item is FamilyInstance { Symbol: var symbol }))
				{
					continue;
				}
				Family family = symbol?.Family;
				if (family == null)
				{
					continue;
				}
				string name = family.Name;
				if (string.IsNullOrEmpty(name) || hashSet.Contains(name))
				{
					continue;
				}
				hashSet.Add(name);
				Category familyCategory = family.FamilyCategory;
				object obj;
				if (familyCategory == null)
				{
					obj = null;
				}
				else
				{
					obj = familyCategory.Name;
					if (obj != null)
					{
						goto IL_015c;
					}
				}
				obj = "Unknown";
				goto IL_015c;
				IL_01fe:
				string text;
				string rebarMemberCountMethod;
				string rebarMemberCountValue;
				if (!(text == "Beam") && !(text == "Floor"))
				{
					rebarMemberCountMethod = "Manual";
					rebarMemberCountValue = "1";
				}
				else
				{
					rebarMemberCountMethod = "RebarParameter";
					rebarMemberCountValue = "SO_CAU_KIEN";
				}
				goto IL_0232;
				IL_0232:
				string originalCategory;
				string concreteCode;
				string formworkCode;
				string rebarCode;
				list.Add(new CostFamilySetting
				{
					OriginalCategory = originalCategory,
					FamilyName = name,
					TargetCategory = text,
					ConcreteCode = concreteCode,
					FormworkCode = formworkCode,
					RebarCode = rebarCode,
					RebarMemberCountMethod = rebarMemberCountMethod,
					RebarMemberCountValue = rebarMemberCountValue
				});
				continue;
				IL_0282:
				string text2;
				originalCategory = text2;
				text = string.Empty;
				rebarMemberCountMethod = "Default";
				rebarMemberCountValue = string.Empty;
				concreteCode = string.Empty;
				formworkCode = string.Empty;
				rebarCode = string.Empty;
				int num;
				if (!dictionary.TryGetValue(name, out var value))
				{
					bool flag = false;
					if (family.StructuralMaterialType != StructuralMaterialType.Steel)
					{
						string text3 = name.ToLower();
						if (text3.Contains("steel") || text3.Contains("thep") || text3.Contains("thép") || text3.Contains("h-shape") || text3.Contains("i-section") || text3.Contains("box column") || text3.Contains("l-steel"))
						{
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
					if (flag)
					{
						if (num == -2001330)
						{
							text2 = "SteelColumn";
						}
						else if (num == -2001320)
						{
							text2 = "SteelBeam";
						}
						else
						{
							text2 = ((num == -2000100) ? "SteelColumn" : "Ignore");
						}
						text = text2;
					}
					else
					{
						string text4 = name.ToLower();
						if (!text4.Contains("lot") && !text4.Contains("lót") && !text4.Contains("lean") && !text4.Contains("mud"))
						{
							if (text4.Contains("thang") || text4.Contains("stair"))
							{
								text = "Staircase";
							}
							else if (text4.Contains("lanh to") || text4.Contains("lanhto") || text4.Contains("lintel") || text4.Contains(" lt") || text4.StartsWith("lt"))
							{
								text = "Lintel";
							}
							else
							{
								if (!text4.Contains("bo tru") && !text4.Contains("botru") && !text4.Contains("stiffener") && !text4.Contains("bt ") && !text4.StartsWith("bt"))
								{
									if (num > -2001320)
									{
										if (num == -2001300)
										{
											text2 = "Foundation";
										}
										else if (num == -2000120)
										{
											text2 = "Staircase";
										}
										else
										{
											if (num != -2000100)
											{
												goto IL_05b3;
											}
											text2 = "Column";
										}
									}
									else if (num == -2001330)
									{
										text2 = "Column";
									}
									else
									{
										if (num != -2001320)
										{
											goto IL_05b3;
										}
										text2 = "Beam";
									}
									goto IL_02fd;
								}
								text = "StiffenerColumn";
							}
						}
						else
						{
							text = "LeanConcrete";
						}
					}
					goto IL_01fe;
				}
				text = value.TargetCategory;
				concreteCode = value.ConcreteCode;
				formworkCode = value.FormworkCode;
				rebarCode = value.RebarCode;
				rebarMemberCountMethod = ((!string.IsNullOrEmpty(value.RebarMemberCountMethod)) ? value.RebarMemberCountMethod : "Default");
				rebarMemberCountValue = value.RebarMemberCountValue;
				goto IL_0232;
				IL_015c:
				string text5 = (string)obj;
				num = family.FamilyCategory?.Id.bqynAg4Pog4() ?? 0;
				if (num <= -2001300)
				{
					if (num == -2001330)
					{
						text2 = "Cột Kết Cấu (Structural Columns)";
					}
					else if (num != -2001320)
					{
						if (num != -2001300)
						{
							goto IL_0621;
						}
						text2 = "Móng (Structural Foundations)";
					}
					else
					{
						text2 = "Dầm/Giằng (Structural Framing)";
					}
				}
				else if (num != -2000151)
				{
					if (num != -2000120)
					{
						if (num != -2000100)
						{
							goto IL_0621;
						}
						text2 = "Cột Kiến Trúc (Columns)";
					}
					else
					{
						text2 = "Cầu thang (Stairs)";
					}
				}
				else
				{
					text2 = "Generic Model";
				}
				goto IL_0282;
				IL_02fd:
				text = text2;
				goto IL_01fe;
				IL_05b3:
				text2 = "Ignore";
				goto IL_02fd;
				IL_0621:
				text2 = text5;
				goto IL_0282;
			}
			foreach (Floor item2 in new FilteredElementCollector(FAOF4U0S7G).OfClass(typeof(Floor)).WhereElementIsNotElementType().Cast<Floor>()
				.ToList())
			{
				FloorType floorType = item2.FloorType;
				if (floorType == null)
				{
					continue;
				}
				string name2 = floorType.Name;
				if (string.IsNullOrEmpty(name2) || hashSet.Contains(name2))
				{
					continue;
				}
				hashSet.Add(name2);
				bool flag2 = false;
				if (item2.Category != null && item2.Category.Id.bqynAg4Pog4() == -2001300)
				{
					flag2 = true;
				}
				string empty = string.Empty;
				string text6 = "Default";
				string empty2 = string.Empty;
				string concreteCode2 = string.Empty;
				string formworkCode2 = string.Empty;
				string rebarCode2 = string.Empty;
				if (dictionary.TryGetValue(name2, out var value2))
				{
					empty = value2.TargetCategory;
					concreteCode2 = value2.ConcreteCode;
					formworkCode2 = value2.FormworkCode;
					rebarCode2 = value2.RebarCode;
					text6 = (string.IsNullOrEmpty(value2.RebarMemberCountMethod) ? "Default" : value2.RebarMemberCountMethod);
					empty2 = value2.RebarMemberCountValue;
				}
				else
				{
					string text7 = name2.ToLower();
					if (!text7.Contains("lot") && !text7.Contains("lót") && !text7.Contains("lean") && !text7.Contains("mud"))
					{
						if (!text7.Contains("thang") && !text7.Contains("stair"))
						{
							if (text7.Contains("lanh to") || text7.Contains("lanhto") || text7.Contains("lintel") || text7.Contains(" lt") || text7.StartsWith("lt"))
							{
								empty = "Lintel";
							}
							else if (!text7.Contains("bo tru") && !text7.Contains("botru") && !text7.Contains("stiffener") && !text7.Contains("bt ") && !text7.StartsWith("bt"))
							{
								empty = ((!flag2) ? "Floor" : "Foundation");
							}
							else
							{
								empty = "StiffenerColumn";
							}
						}
						else
						{
							empty = "Staircase";
						}
					}
					else
					{
						empty = "LeanConcrete";
					}
					if (empty == "Beam" || empty == "Floor")
					{
						text6 = "RebarParameter";
						empty2 = "SO_CAU_KIEN";
					}
					else
					{
						text6 = "Manual";
						empty2 = "1";
					}
				}
				list.Add(new CostFamilySetting
				{
					OriginalCategory = (flag2 ? "Móng Bản / Móng Bè (Structural Foundations)" : "Sàn (Floors)"),
					FamilyName = name2,
					TargetCategory = empty,
					ConcreteCode = concreteCode2,
					FormworkCode = formworkCode2,
					RebarCode = rebarCode2,
					RebarMemberCountMethod = text6,
					RebarMemberCountValue = empty2
				});
			}
			foreach (Wall item3 in new FilteredElementCollector(FAOF4U0S7G).OfClass(typeof(Wall)).WhereElementIsNotElementType().Cast<Wall>()
				.ToList())
			{
				WallType wallType = item3.WallType;
				if (wallType == null)
				{
					continue;
				}
				string name3 = wallType.Name;
				if (!string.IsNullOrEmpty(name3) && !hashSet.Contains(name3))
				{
					hashSet.Add(name3);
					string empty3 = string.Empty;
					string text8 = "Default";
					string empty4 = string.Empty;
					string concreteCode3 = string.Empty;
					string formworkCode3 = string.Empty;
					string rebarCode3 = string.Empty;
					if (!dictionary.TryGetValue(name3, out var value3))
					{
						string text9 = name3.ToLower();
						empty3 = ((!text9.Contains("vách") && !text9.Contains("concrete") && !text9.Contains("bê tông") && !text9.Contains("vach")) ? "BrickWall" : "Wall");
						text8 = "Manual";
						empty4 = "1";
					}
					else
					{
						empty3 = value3.TargetCategory;
						concreteCode3 = value3.ConcreteCode;
						formworkCode3 = value3.FormworkCode;
						rebarCode3 = value3.RebarCode;
						text8 = (string.IsNullOrEmpty(value3.RebarMemberCountMethod) ? "Default" : value3.RebarMemberCountMethod);
						empty4 = value3.RebarMemberCountValue;
					}
					list.Add(new CostFamilySetting
					{
						OriginalCategory = "Tường/Vách (Walls)",
						FamilyName = name3,
						TargetCategory = empty3,
						ConcreteCode = concreteCode3,
						FormworkCode = formworkCode3,
						RebarCode = rebarCode3,
						RebarMemberCountMethod = text8,
						RebarMemberCountValue = empty4
					});
				}
			}
			foreach (Element item4 in new FilteredElementCollector(FAOF4U0S7G).OfCategory(BuiltInCategory.OST_Stairs).WhereElementIsNotElementType().ToList())
			{
				ElementId typeId = item4.GetTypeId();
				if (typeId == ElementId.InvalidElementId)
				{
					continue;
				}
				Element element = FAOF4U0S7G.GetElement(typeId);
				if (element == null)
				{
					continue;
				}
				string name4 = element.Name;
				if (!string.IsNullOrEmpty(name4) && !hashSet.Contains(name4))
				{
					hashSet.Add(name4);
					string empty5 = string.Empty;
					string text10 = "Default";
					string empty6 = string.Empty;
					string concreteCode4 = string.Empty;
					string formworkCode4 = string.Empty;
					string rebarCode4 = string.Empty;
					if (!dictionary.TryGetValue(name4, out var value4))
					{
						empty5 = "Staircase";
						text10 = "Manual";
						empty6 = "1";
					}
					else
					{
						empty5 = value4.TargetCategory;
						concreteCode4 = value4.ConcreteCode;
						formworkCode4 = value4.FormworkCode;
						rebarCode4 = value4.RebarCode;
						text10 = (string.IsNullOrEmpty(value4.RebarMemberCountMethod) ? "Default" : value4.RebarMemberCountMethod);
						empty6 = value4.RebarMemberCountValue;
					}
					list.Add(new CostFamilySetting
					{
						OriginalCategory = "Cầu thang (Stairs)",
						FamilyName = name4,
						TargetCategory = empty5,
						ConcreteCode = concreteCode4,
						FormworkCode = formworkCode4,
						RebarCode = rebarCode4,
						RebarMemberCountMethod = text10,
						RebarMemberCountValue = empty6
					});
				}
			}
			ox6FoxXgUP = (from x in list
				orderby x.OriginalCategory, x.FamilyName
				select x).ToList();
			((ItemsControl)dgFamilySettings).ItemsSource = ox6FoxXgUP;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi khi tai thiet lap: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void yhiFaQghM1(object sender, RoutedEventArgs e)
	{
		try
		{
			((DataGrid)dgFamilySettings).CommitEdit(DataGridEditingUnit.Cell, true);
			((DataGrid)dgFamilySettings).CommitEdit(DataGridEditingUnit.Row, true);
			CostEstimationDatabase.IpuslRXmtHd(LseFE5QcVX, ox6FoxXgUP);
			DialogResult = true;
			Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi khi luu thiet lap: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void wtBFKfgA4u(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool z1PgIyhgP0aiCZbAPLN0()
	{
		return dw6Mf5hgZMUYvPh7EPnh == null;
	}
}
