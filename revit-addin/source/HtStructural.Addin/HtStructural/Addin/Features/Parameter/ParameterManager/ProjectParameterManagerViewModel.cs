using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.ParamManager;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Parameter.ParameterManager;

using Parameter = Autodesk.Revit.DB.Parameter;

public class ProjectParameterManagerViewModel : INotifyPropertyChanged
{
	private readonly Document iYJUBVHXF5m;

	private readonly UIApplication UhQUBnIqKit;

	private string OjDUBsD9RX7;

	private string yW9UBHhkGDi;

	private string t2DUBUCpXJJ = "San sang";

	private ProjectParameterItem TcsUBLKnHN9;

	private SharedParameterGroupItem KiWUBCFCLM1;

	private bool e1IUBi5tuad;

	[CompilerGenerated]
	private readonly ObservableCollection<ProjectParameterItem> qvmUBe8OUXQ = new ObservableCollection<ProjectParameterItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<ProjectParameterItem> oK5UBlyXVW7 = new ObservableCollection<ProjectParameterItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<SharedParameterGroupItem> RQLUBM1bFkN = new ObservableCollection<SharedParameterGroupItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<ProjectParameterItem> MrEUB9xjZwy = new ObservableCollection<ProjectParameterItem>();

	internal static object FyT2xCwbfQOE6mrsSmCM;

	public ObservableCollection<ProjectParameterItem> ProjectParameters
	{
		[CompilerGenerated]
		get
		{
			return qvmUBe8OUXQ;
		}
	}

	public ObservableCollection<ProjectParameterItem> FilteredProjectParameters
	{
		[CompilerGenerated]
		get
		{
			return oK5UBlyXVW7;
		}
	}

	public ObservableCollection<SharedParameterGroupItem> SharedParamGroups
	{
		[CompilerGenerated]
		get
		{
			return RQLUBM1bFkN;
		}
	}

	public ObservableCollection<ProjectParameterItem> AuditReportItems
	{
		[CompilerGenerated]
		get
		{
			return MrEUB9xjZwy;
		}
	}

	public string SharedParamFilePath
	{
		get
		{
			return OjDUBsD9RX7;
		}
		set
		{
			OjDUBsD9RX7 = value;
			S2xUvpglZ2H("SharedParamFilePath");
		}
	}

	public string SearchFilter
	{
		get
		{
			return yW9UBHhkGDi;
		}
		set
		{
			yW9UBHhkGDi = value;
			S2xUvpglZ2H("SearchFilter");
			WcfUvKKDAwe();
		}
	}

	public string StatusText
	{
		get
		{
			return t2DUBUCpXJJ;
		}
		set
		{
			t2DUBUCpXJJ = value;
			S2xUvpglZ2H("StatusText");
		}
	}

	public ProjectParameterItem SelectedProjectParam
	{
		get
		{
			return TcsUBLKnHN9;
		}
		set
		{
			TcsUBLKnHN9 = value;
			S2xUvpglZ2H("SelectedProjectParam");
		}
	}

	public SharedParameterGroupItem SelectedGroup
	{
		get
		{
			return KiWUBCFCLM1;
		}
		set
		{
			KiWUBCFCLM1 = value;
			S2xUvpglZ2H("SelectedGroup");
		}
	}

	public bool SelectAllProjectParams
	{
		get
		{
			return e1IUBi5tuad;
		}
		set
		{
			e1IUBi5tuad = value;
			S2xUvpglZ2H("SelectAllProjectParams");
			foreach (ProjectParameterItem filteredProjectParameter in FilteredProjectParameters)
			{
				filteredProjectParameter.IsSelected = value;
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ProjectParameterManagerViewModel(UIApplication uiapplication_1)
	{
		UhQUBnIqKit = uiapplication_1;
		iYJUBVHXF5m = uiapplication_1.ActiveUIDocument.Document;
		XSRUv81TeqQ();
		XH9UvOh0uQv();
	}

	public void XSRUv81TeqQ()
	{
		try
		{
			string text = iYJUBVHXF5m.Application.SharedParametersFilename;
			string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "HT_Params.txt");
			if (string.IsNullOrEmpty(text) || !File.Exists(text))
			{
				text = text2;
				try
				{
					iYJUBVHXF5m.Application.SharedParametersFilename = text;
				}
				catch
				{
				}
			}
			U1IUv5yovbA(text2);
			if (!File.Exists(text))
			{
				text = text2;
				try
				{
					iYJUBVHXF5m.Application.SharedParametersFilename = text;
				}
				catch
				{
				}
			}
			SharedParamFilePath = text;
			SharedParamGroups.Clear();
			DefinitionFile definitionFile = iYJUBVHXF5m.Application.OpenSharedParameterFile();
			if (definitionFile == null)
			{
				return;
			}
			foreach (DefinitionGroup group in definitionFile.Groups)
			{
				SharedParameterGroupItem sharedParameterGroupItem2 = new SharedParameterGroupItem
				{
					GroupName = group.Name
				};
				foreach (Definition definition in group.Definitions)
				{
					ProjectParameterItem projectParameterItem = new ProjectParameterItem
					{
						Name = definition.Name,
						IsShared = true,
						GroupName = group.Name
					};
					if (definition is ExternalDefinition externalDefinition)
					{
						projectParameterItem.Guid = externalDefinition.GUID.ToString();
						projectParameterItem.Description = externalDefinition.Description;
					}
					sharedParameterGroupItem2.Definitions.Add(projectParameterItem);
				}
				SharedParamGroups.Add(sharedParameterGroupItem2);
			}
			if (SharedParamGroups.Count > 0)
			{
				SelectedGroup = SharedParamGroups[0];
			}
			StatusText = $"Da nap {SharedParamGroups.Count} groups tu Shared Parameter File.";
		}
		catch (Exception ex)
		{
			StatusText = "Loi khi nap Shared Parameter File: " + ex.Message;
		}
	}

	private void U1IUv5yovbA(string string_3)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(string_3);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			if (!File.Exists(string_3) || new FileInfo(string_3).Length == 0L)
			{
				string contents = "# This is a Revit shared parameter file created by HT_Structural.\r\n# Do not edit manually.\r\n*META\tVERSION\tMINVERSION\r\nMETA\t2\t1\r\n*GROUP\tID\tNAME\r\nGROUP\t1\tHT_Structural_Params\r\n*PARAM\tGUID\tNAME\tDATATYPE\tDATACATEGORY\tGROUP\tVISIBLE\tDESCRIPTION\tUSERMODIFIABLE\tHIDEWHENNOVALUE\r\nPARAM\t4f8a12bc-9a10-4c22-8610-123456789001\tHT_BAR_LEVEL\tTEXT\t\t1\t1\tCao do / Level thanh thep\t1\t0\r\nPARAM\te21c78aa-1109-4d88-8812-123456789002\tHT_COMMENTS\tTEXT\t\t1\t1\tGhi chu cau kien HT\t1\t0\r\nPARAM\t98bd1122-4410-4100-9903-123456789003\tHT_LOCATION\tTEXT\t\t1\t1\tVi tri cau kien HT\t1\t0\r\nPARAM\t11ab34cd-5501-4ee2-aa04-123456789004\tHT_QUANTITY\tINTEGER\t\t1\t1\tSo luong cau kien HT\t1\t0\r\nPARAM\t22bc45de-6602-5ff3-bb05-123456789005\tHT_HESONOITHEP\tNUMBER\t\t1\t1\tHe so noi thep HT\t1\t0\r\nPARAM\t33cd56ef-7703-6aa4-cc06-123456789006\tHT_PROJECT_POINT_X\tLENGTH\t\t1\t1\tToa do Project Point X\t1\t0\r\nPARAM\t44de67fa-8804-7bb5-dd07-123456789007\tHT_PROJECT_POINT_Y\tLENGTH\t\t1\t1\tToa do Project Point Y\t1\t0\r\nPARAM\t55ef78ab-9905-8cc6-ee08-123456789008\tHT_PROJECT_POINT_Z\tLENGTH\t\t1\t1\tToa do Project Point Z\t1\t0\r\nPARAM\t66fa89bc-0006-9dd7-ff09-123456789009\tHT_REBAR_DIRECTION\tTEXT\t\t1\t1\tHuong dat thep HT\t1\t0\r\nPARAM\t77ab90cd-1107-0ee8-aa10-123456789010\tHT_REBAR_FILTER\tTEXT\t\t1\t1\tBo loc cot thep HT\t1\t0\r\nPARAM\t88bc01de-2208-1ff9-bb11-123456789011\tHT_REBAR_LAYER\tTEXT\t\t1\t1\tLop cot thep HT\t1\t0\r\nPARAM\t99cd12ef-3309-2aa0-cc12-123456789012\tHT_REBAR_QUANTITY_IN_GROUP\tINTEGER\t\t1\t1\tSo thanh thep trong nhom\t1\t0\r\nPARAM\t00de23fa-4410-3bb1-dd13-123456789013\tHT_SECTION_FILTER\tTEXT\t\t1\t1\tBo loc mat cat HT\t1\t0\r\nPARAM\t11ef34ab-5511-4cc2-ee14-123456789014\tHT_SURVEY_POINT_X\tLENGTH\t\t1\t1\tToa do Survey Point X\t1\t0\r\nPARAM\t22fa45bc-6612-5dd3-ff15-123456789015\tHT_SURVEY_POINT_Y\tLENGTH\t\t1\t1\tToa do Survey Point Y\t1\t0\r\nPARAM\t33ab56cd-7713-6ee4-aa16-123456789016\tHT_SURVEY_POINT_Z\tLENGTH\t\t1\t1\tToa do Survey Point Z\t1\t0\r\nPARAM\t44bc67de-8814-7ff5-bb17-123456789017\tHT_VIEW_SHEET_LEVEL1\tTEXT\t\t1\t1\tSheet Level 1\t1\t0\r\nPARAM\t55cd78ef-9915-8aa6-cc18-123456789018\tHT_VIEW_SHEET_LEVEL2\tTEXT\t\t1\t1\tSheet Level 2\t1\t0\r\nPARAM\t66de89fa-0016-9bb7-dd19-123456789019\tHT_VIEW_SHEET_LEVEL3\tTEXT\t\t1\t1\tSheet Level 3\t1\t0\r\nPARAM\t77ef90ab-1117-0cc8-ee20-123456789020\tHT_SourceId\tTEXT\t\t1\t1\tMa dinh danh nguon HT\t1\t0\r\n";
				File.WriteAllText(string_3, contents, Encoding.UTF8);
			}
		}
		catch
		{
		}
	}

	public void KGYUvuZVrTw(List<BuiltInCategory> list_0)
	{
		if (SelectedGroup == null || SelectedGroup.Definitions.Count == 0)
		{
			TaskDialog.Show("Thong bao", "Khong co tham so nao trong Shared Parameter File de nap.");
		}
		else
		{
			if (list_0 == null || list_0.Count == 0)
			{
				return;
			}
			List<ProjectParameterItem> list = SelectedGroup.Definitions.Where((ProjectParameterItem d) => d.IsSelected).ToList();
			if (list.Count == 0)
			{
				list = SelectedGroup.Definitions.ToList();
			}
			int num = 0;
			using (Transaction transaction = new Transaction(iYJUBVHXF5m, "Import Shared Parameters to Project"))
			{
				transaction.Start();
				foreach (ProjectParameterItem item in list)
				{
					foreach (BuiltInCategory item2 in list_0)
					{
						SharedParameterHelper.yxWnptTeJ3m(iYJUBVHXF5m, item.Name, item2);
					}
					num++;
				}
				transaction.Commit();
			}
			StatusText = $"Da nap thanh cong {num} Shared Parameters tu file vao project.";
			TaskDialog.Show("Thanh cong", $"Da nap va bind thanh cong {num} tham so tu Shared Parameter File vao du an.");
			XH9UvOh0uQv();
		}
	}

	private string ApaUv1MYq7B(string string_3)
	{
		if (!string.IsNullOrEmpty(string_3))
		{
			string text = string_3.ToLowerInvariant();
			if (text.Contains("string") || text.Contains("text"))
			{
				return "Text";
			}
			if (!text.Contains("length"))
			{
				if (!text.Contains("area"))
				{
					if (text.Contains("volume"))
					{
						return "Volume (Thể tích)";
					}
					if (!text.Contains("int"))
					{
						if (!text.Contains("number"))
						{
							if (!text.Contains("boolean") && !text.Contains("yesno"))
							{
								if (!text.Contains("angle"))
								{
									if (!text.Contains("mass"))
									{
										int num = string_3.LastIndexOf(':');
										if (num < 0 || num >= string_3.Length - 1)
										{
											return string_3;
										}
										string text2 = string_3.Substring(num + 1);
										int num2 = text2.IndexOf('-');
										if (num2 <= 0)
										{
											return text2;
										}
										return text2.Substring(0, num2);
									}
									return "Mass (Khối lượng)";
								}
								return "Angle (Góc)";
							}
							return "Yes/No";
						}
						return "Number (Số thực)";
					}
					return "Integer (Số nguyên)";
				}
				return "Area (Diện tích)";
			}
			return "Length (Chiều dài)";
		}
		return "Text";
	}

	private string kHvUv7AEO3x(string string_3)
	{
		if (!string.IsNullOrEmpty(string_3))
		{
			string text = string_3.ToLowerInvariant();
			if (!text.Contains("data"))
			{
				if (!text.Contains("text"))
				{
					if (text.Contains("construction"))
					{
						return "Construction (Thi công)";
					}
					if (text.Contains("identity"))
					{
						return "Identity Data (Định danh)";
					}
					if (text.Contains("structural") || text.Contains("structure"))
					{
						return "Structural (Kết cấu)";
					}
					if (!text.Contains("graphics") && !text.Contains("model"))
					{
						if (!text.Contains("dimensions"))
						{
							if (!text.Contains("rebar"))
							{
								int num = string_3.LastIndexOf(':');
								if (num < 0 || num >= string_3.Length - 1)
								{
									return string_3;
								}
								string text2 = string_3.Substring(num + 1);
								int num2 = text2.IndexOf('-');
								if (num2 > 0)
								{
									return text2.Substring(0, num2);
								}
								return text2;
							}
							return "Rebar (Cốt thép)";
						}
						return "Dimensions (Kích thước)";
					}
					return "Graphics (Hiển thị)";
				}
				return "Text (Văn bản)";
			}
			return "Data (Dữ liệu)";
		}
		return "Data";
	}

	public void XH9UvOh0uQv()
	{
		try
		{
			ProjectParameters.Clear();
			DefinitionBindingMapIterator definitionBindingMapIterator = iYJUBVHXF5m.ParameterBindings.ForwardIterator();
			while (definitionBindingMapIterator.MoveNext())
			{
				Definition cnHPV12CHhf = definitionBindingMapIterator.Key;
				ElementBinding elementBinding = definitionBindingMapIterator.Current as ElementBinding;
				if (cnHPV12CHhf == null || elementBinding == null)
				{
					continue;
				}
				ProjectParameterItem projectParameterItem = new ProjectParameterItem
				{
					Name = cnHPV12CHhf.Name,
					IsInstance = (elementBinding is InstanceBinding),
					GroupUnder = kHvUv7AEO3x(cnHPV12CHhf.GetGroupTypeId().TypeId)
				};
				if (cnHPV12CHhf is InternalDefinition internalDefinition)
				{
					projectParameterItem.DataType = ApaUv1MYq7B(internalDefinition.GetDataType().TypeId);
					projectParameterItem.ParameterElementId = internalDefinition.Id;
				}
				List<string> list = new List<string>();
				if (elementBinding.Categories != null)
				{
					foreach (Category category in elementBinding.Categories)
					{
						if (category != null)
						{
							list.Add(category.Name);
							projectParameterItem.CategoryIds.Add(category.Id);
						}
					}
				}
				projectParameterItem.CategoriesString = string.Join(", ", list.OrderBy((string c) => c));
				SharedParameterElement sharedParameterElement = new FilteredElementCollector(iYJUBVHXF5m).OfClass(typeof(SharedParameterElement)).Cast<SharedParameterElement>().FirstOrDefault((SharedParameterElement e) => e.Name == cnHPV12CHhf.Name);
				if (sharedParameterElement != null)
				{
					projectParameterItem.IsShared = true;
					projectParameterItem.Guid = sharedParameterElement.GuidValue.ToString();
				}
				ProjectParameters.Add(projectParameterItem);
			}
			WcfUvKKDAwe();
			StatusText = $"Da nap {ProjectParameters.Count} Project Parameters trong mo hinh.";
		}
		catch (Exception ex)
		{
			StatusText = "Loi khi nap Project Parameters: " + ex.Message;
		}
	}

	public void K3HUvqq39ka(List<BuiltInCategory> list_0)
	{
		List<ProjectParameterItem> list = ProjectParameters.Where((ProjectParameterItem p) => p.IsSelected).ToList();
		if (list.Count != 0)
		{
			if (list_0 == null || list_0.Count == 0)
			{
				return;
			}
			int num = 0;
			using (Transaction transaction = new Transaction(iYJUBVHXF5m, "Update Categories for Project Parameters"))
			{
				transaction.Start();
				CategorySet categorySet = iYJUBVHXF5m.Application.Create.NewCategorySet();
				foreach (BuiltInCategory item3 in list_0)
				{
					Category category = iYJUBVHXF5m.Settings.Categories.get_Item(item3);
					if (category != null && category.AllowsBoundParameters)
					{
						categorySet.Insert(category);
					}
				}
				BindingMap parameterBindings = iYJUBVHXF5m.ParameterBindings;
				DefinitionBindingMapIterator definitionBindingMapIterator = parameterBindings.ForwardIterator();
				List<Tuple<Definition, ElementBinding, ProjectParameterItem>> list2 = new List<Tuple<Definition, ElementBinding, ProjectParameterItem>>();
				while (definitionBindingMapIterator.MoveNext())
				{
					Definition yBZPVOEaSab = definitionBindingMapIterator.Key;
					ElementBinding elementBinding = definitionBindingMapIterator.Current as ElementBinding;
					if (yBZPVOEaSab != null && elementBinding != null)
					{
						ProjectParameterItem projectParameterItem = list.FirstOrDefault((ProjectParameterItem s) => s.Name == yBZPVOEaSab.Name);
						if (projectParameterItem != null)
						{
							list2.Add(Tuple.Create(yBZPVOEaSab, elementBinding, projectParameterItem));
						}
					}
				}
				foreach (Tuple<Definition, ElementBinding, ProjectParameterItem> item4 in list2)
				{
					Definition item = item4.Item1;
					_ = item4.Item2;
					ProjectParameterItem item2 = item4.Item3;
					ElementBinding elementBinding2 = null;
					elementBinding2 = (item2.IsInstance ? ((ElementBinding)iYJUBVHXF5m.Application.Create.NewInstanceBinding(categorySet)) : ((ElementBinding)iYJUBVHXF5m.Application.Create.NewTypeBinding(categorySet)));
					if (!parameterBindings.ReInsert(item, elementBinding2, item.GetGroupTypeId()))
					{
						parameterBindings.Remove(item);
						parameterBindings.Insert(item, elementBinding2, item.GetGroupTypeId());
					}
					num++;
				}
				transaction.Commit();
			}
			StatusText = $"Da cap nhat thanh cong Categories cho {num} parameters.";
			TaskDialog.Show("Thanh cong", $"Da cap nhat va gan lai thanh cong Categories cho {num} Project Parameters!");
			XH9UvOh0uQv();
		}
		else
		{
			TaskDialog.Show("Thong bao", "Vui loong tick chon [x] it nhat 1 Parameter trong danh sach de cap nhat Category.");
		}
	}

	public void QquUvgArow5(ForgeTypeId forgeTypeId_0)
	{
		List<ProjectParameterItem> list = ProjectParameters.Where((ProjectParameterItem p) => p.IsSelected).ToList();
		if (list.Count == 0)
		{
			TaskDialog.Show("Thong bao", "Vui loong tick chon [x] it nhat 1 Parameter trong danh sach de doi Nhom Palette.");
		}
		else
		{
			if (forgeTypeId_0 == null)
			{
				return;
			}
			int num = 0;
			using (Transaction transaction = new Transaction(iYJUBVHXF5m, "Update Palette Group for Project Parameters"))
			{
				transaction.Start();
				BindingMap parameterBindings = iYJUBVHXF5m.ParameterBindings;
				DefinitionBindingMapIterator definitionBindingMapIterator = parameterBindings.ForwardIterator();
				List<Tuple<Definition, ElementBinding, ProjectParameterItem>> list2 = new List<Tuple<Definition, ElementBinding, ProjectParameterItem>>();
				while (definitionBindingMapIterator.MoveNext())
				{
					Definition NZpPVgp6I1r = definitionBindingMapIterator.Key;
					ElementBinding elementBinding = definitionBindingMapIterator.Current as ElementBinding;
					if (NZpPVgp6I1r != null && elementBinding != null)
					{
						ProjectParameterItem projectParameterItem = list.FirstOrDefault((ProjectParameterItem s) => s.Name == NZpPVgp6I1r.Name);
						if (projectParameterItem != null)
						{
							list2.Add(Tuple.Create(NZpPVgp6I1r, elementBinding, projectParameterItem));
						}
					}
				}
				foreach (Tuple<Definition, ElementBinding, ProjectParameterItem> item3 in list2)
				{
					Definition item = item3.Item1;
					ElementBinding item2 = item3.Item2;
					if (!parameterBindings.ReInsert(item, item2, forgeTypeId_0))
					{
						parameterBindings.Remove(item);
						parameterBindings.Insert(item, item2, forgeTypeId_0);
					}
					num++;
				}
				transaction.Commit();
			}
			StatusText = $"Da doi Nhom Palette thanh cong cho {num} parameters.";
			TaskDialog.Show("Thanh cong", $"Da doi Nhom Display Palette thanh cong cho {num} Project Parameters!");
			XH9UvOh0uQv();
		}
	}

	public void Ew9UvawjXXU()
	{
		List<ProjectParameterItem> list = ProjectParameters.Where((ProjectParameterItem p) => p.IsSelected).ToList();
		if (list.Count == 0)
		{
			TaskDialog.Show("Thong bao", "Vui loong tick chon [x] it nhat 1 Parameter trong danh sach de xoa.");
		}
		else
		{
			if (TaskDialog.Show("Xac nhan xoa", $"Ban co chac chan muon XOA VINH VIEN {list.Count} Parameter duoc chon khoi file Revit?\n\n" + "Luu y: Du lieu cua cac Parameter nay tren cac phan tu se bi xoa hoan toan va khong the khoi phuc!", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) != TaskDialogResult.Yes)
			{
				return;
			}
			int num = 0;
			using (Transaction transaction = new Transaction(iYJUBVHXF5m, "Delete Selected Project Parameters"))
			{
				transaction.Start();
				HashSet<string> mZCPVK5nHka = new HashSet<string>(list.Select((ProjectParameterItem s) => s.Name), StringComparer.OrdinalIgnoreCase);
				List<ElementId> list2 = (from ParameterElement e in new FilteredElementCollector(iYJUBVHXF5m).OfClass(typeof(ParameterElement))
					where e != null && e.IsValidObject && mZCPVK5nHka.Contains(e.Name)
					select e.Id).ToList();
				foreach (ProjectParameterItem item in list)
				{
					if (item.ParameterElementId != null && item.ParameterElementId != ElementId.InvalidElementId)
					{
						list2.Add(item.ParameterElementId);
					}
				}
				List<ElementId> list3 = list2.Where((ElementId elementId_0) => elementId_0 != null && elementId_0 != ElementId.InvalidElementId && iYJUBVHXF5m.GetElement(elementId_0) != null).Distinct().ToList();
				if (list3.Count > 0)
				{
					try
					{
						iYJUBVHXF5m.Delete(list3);
						num = list3.Count;
					}
					catch (Exception)
					{
					}
				}
				BindingMap parameterBindings = iYJUBVHXF5m.ParameterBindings;
				DefinitionBindingMapIterator definitionBindingMapIterator = parameterBindings.ForwardIterator();
				List<Definition> list4 = new List<Definition>();
				while (definitionBindingMapIterator.MoveNext())
				{
					Definition key = definitionBindingMapIterator.Key;
					if (key != null && mZCPVK5nHka.Contains(key.Name))
					{
						list4.Add(key);
					}
				}
				foreach (Definition item2 in list4)
				{
					try
					{
						parameterBindings.Remove(item2);
						num++;
					}
					catch
					{
					}
				}
				transaction.Commit();
			}
			StatusText = $"Da xoa thanh cong {num} parameters khoi project.";
			TaskDialog.Show("Thanh cong", "Da xoa vinh vien cac Project Parameters duoc chon khoi mo hinh Revit.");
			XH9UvOh0uQv();
			WcfUvKKDAwe();
		}
	}

	private void WcfUvKKDAwe()
	{
		FilteredProjectParameters.Clear();
		IEnumerable<ProjectParameterItem> enumerable = ProjectParameters.AsEnumerable();
		if (!string.IsNullOrWhiteSpace(SearchFilter))
		{
			string OXfPV4Wg81k = SearchFilter.Trim().ToLower();
			enumerable = enumerable.Where((ProjectParameterItem p) =>
			{
				if ((p.Name != null && p.Name.ToLower().Contains(OXfPV4Wg81k)) || (p.CategoriesString != null && p.CategoriesString.ToLower().Contains(OXfPV4Wg81k)))
				{
					return true;
				}
				return p.GroupUnder != null && p.GroupUnder.ToLower().Contains(OXfPV4Wg81k);
			});
		}
		foreach (ProjectParameterItem item in enumerable)
		{
			FilteredProjectParameters.Add(item);
		}
	}

	public void eTBUvEIblly(bool bool_1, bool bool_2)
	{
		List<ProjectParameterItem> list = ProjectParameters.Where((ProjectParameterItem p) => p.IsSelected).ToList();
		if (list.Count == 0)
		{
			list = ProjectParameters.Where((ProjectParameterItem p) => p.Name.StartsWith("BS_") || p.Name.StartsWith("FW_")).ToList();
		}
		if (list.Count != 0)
		{
			int num = 0;
			using (Transaction transaction = new Transaction(iYJUBVHXF5m, "Convert Parameters to HT_"))
			{
				transaction.Start();
				try
				{
					foreach (ProjectParameterItem aYtPVktSt5s in list)
					{
						string PdFPVFMVkvl = aYtPVktSt5s.Name;
						if (aYtPVktSt5s.Name.StartsWith("BS_") || aYtPVktSt5s.Name.StartsWith("FW_"))
						{
							PdFPVFMVkvl = "HT_" + aYtPVktSt5s.Name.Substring(3);
						}
						BindingMap parameterBindings = iYJUBVHXF5m.ParameterBindings;
						DefinitionBindingMapIterator definitionBindingMapIterator = parameterBindings.ForwardIterator();
						Definition definition = null;
						ElementBinding elementBinding = null;
						while (definitionBindingMapIterator.MoveNext())
						{
							if (definitionBindingMapIterator.Key != null && definitionBindingMapIterator.Key.Name == aYtPVktSt5s.Name)
							{
								definition = definitionBindingMapIterator.Key;
								elementBinding = definitionBindingMapIterator.Current as ElementBinding;
								break;
							}
						}
						object obj;
						if (definition != null)
						{
							obj = definition.GetDataType();
							if (obj != null)
							{
								goto IL_0124;
							}
						}
						else
						{
							obj = null;
						}
						obj = SpecTypeId.String.Text;
						goto IL_0124;
						IL_0124:
						ForgeTypeId forgeTypeId_ = (ForgeTypeId)obj;
						kD1Uv46Qx4p(PdFPVFMVkvl, forgeTypeId_);
						if (!(PdFPVFMVkvl == aYtPVktSt5s.Name))
						{
							if (!ProjectParameters.Any((ProjectParameterItem p) => p.Name == PdFPVFMVkvl) && elementBinding != null && elementBinding.Categories != null)
							{
								CategorySet categorySet = iYJUBVHXF5m.Application.Create.NewCategorySet();
								foreach (Category category in elementBinding.Categories)
								{
									if (category != null && category.AllowsBoundParameters)
									{
										categorySet.Insert(category);
									}
								}
								SharedParameterHelper.yxWnptTeJ3m(iYJUBVHXF5m, PdFPVFMVkvl, BuiltInCategory.OST_StructuralColumns, forgeTypeId_);
								DefinitionBindingMapIterator definitionBindingMapIterator2 = parameterBindings.ForwardIterator();
								while (definitionBindingMapIterator2.MoveNext())
								{
									if (definitionBindingMapIterator2.Key != null && definitionBindingMapIterator2.Key.Name == PdFPVFMVkvl)
									{
										ElementBinding item = (aYtPVktSt5s.IsInstance ? ((ElementBinding)iYJUBVHXF5m.Application.Create.NewInstanceBinding(categorySet)) : ((ElementBinding)iYJUBVHXF5m.Application.Create.NewTypeBinding(categorySet)));
										parameterBindings.ReInsert(definitionBindingMapIterator2.Key, item, definition.GetGroupTypeId());
										break;
									}
								}
							}
							if (bool_1)
							{
								YFCUvA3iYTN(aYtPVktSt5s.Name, PdFPVFMVkvl);
							}
							Ie4UvkTG5ui(aYtPVktSt5s.Name, PdFPVFMVkvl, bool_2);
							if (bool_2)
							{
								try
								{
									ParameterElement parameterElement = new FilteredElementCollector(iYJUBVHXF5m).OfClass(typeof(ParameterElement)).Cast<ParameterElement>().FirstOrDefault((ParameterElement e) => e != null && e.IsValidObject && e.Name == aYtPVktSt5s.Name);
									if (parameterElement == null || iYJUBVHXF5m.GetElement(parameterElement.Id) == null)
									{
										if (definition != null)
										{
											parameterBindings.Remove(definition);
										}
									}
									else
									{
										iYJUBVHXF5m.Delete(parameterElement.Id);
									}
								}
								catch (Exception)
								{
								}
							}
							num++;
						}
						else
						{
							num++;
						}
					}
					transaction.Commit();
					StatusText = $"Da chuyen doi va luu tap trung {num} tham so vao file Shared Parameter HT_Params.txt!";
					TaskDialog.Show("Thanh Cong", $"Da chuyen doi va luu tap trung {num} tham so vao file Shared Parameter!\n\n" + "• Du Lieu: 100% du lieu phan tu, Views, Sheets da duoc chuyen giao an toan.\n• File Shared Parameter: Tat ca cac tham so (bao gom ca cac bien giu nguyen ten goc) da duoc tu dong luu va quan ly tap trung tai tuc muc:\n%AppData%\\HtStructural\\HT_Params.txt");
				}
				catch (Exception ex2)
				{
					transaction.RollBack();
					StatusText = "Loi khi chuyen doi tham so: " + ex2.Message;
					TaskDialog.Show("Loi", "Loi khi chuyen doi tham so: " + ex2.Message);
				}
			}
			XH9UvOh0uQv();
			WcfUvKKDAwe();
		}
		else
		{
			TaskDialog.Show("Thong bao", "Vui long tick chon [x] it nhat 1 Parameter trong danh sach de chuyen doi sang HT_.");
		}
	}

	private void kD1Uv46Qx4p(string string_3, ForgeTypeId forgeTypeId_0)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "HT_Params.txt");
			string directoryName = Path.GetDirectoryName(text);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string text2 = vGdUvoZtrH9(forgeTypeId_0);
			if (!File.Exists(text))
			{
				using StreamWriter streamWriter = new StreamWriter(text, append: false, Encoding.UTF8);
				streamWriter.WriteLine("# This is a Revit shared parameter file.");
				streamWriter.WriteLine("# Do not edit manually.");
				streamWriter.WriteLine("*META\tVERSION\tMINVERSION");
				streamWriter.WriteLine("META\t2.0\t1");
				streamWriter.WriteLine("*GROUP\tID\tNAME");
				streamWriter.WriteLine("GROUP\t1\tHT_STRUCTURAL");
				streamWriter.WriteLine("*PARAM\tGUID\tNAME\tDATATYPE\tDATACATEGORY\tGROUP\tVISIBLE\tDESCRIPTION\tUSERMODIFIABLE\tHIDEWHENNOVALUE");
			}
			if (File.Exists(text))
			{
				string[] array = File.ReadAllLines(text, Encoding.UTF8);
				bool flag = false;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].StartsWith("PARAM\t") && array[i].Contains("\t" + string_3 + "\t"))
					{
						string[] array2 = array[i].Split('\t');
						if (array2.Length >= 4 && array2[3] != text2)
						{
							array2[3] = text2;
							array[i] = string.Join("\t", array2);
							flag = true;
						}
					}
				}
				if (flag)
				{
					File.WriteAllLines(text, array, Encoding.UTF8);
				}
			}
			iYJUBVHXF5m.Application.SharedParametersFilename = text;
			DefinitionFile definitionFile = iYJUBVHXF5m.Application.OpenSharedParameterFile();
			if (definitionFile != null)
			{
				DefinitionGroup definitionGroup = definitionFile.Groups.get_Item("HT_STRUCTURAL");
				if (definitionGroup == null)
				{
					definitionGroup = definitionFile.Groups.Create("HT_STRUCTURAL");
				}
				if (definitionGroup != null && definitionGroup.Definitions.get_Item(string_3) == null)
				{
					ExternalDefinitionCreationOptions option = new ExternalDefinitionCreationOptions(string_3, forgeTypeId_0 ?? SpecTypeId.String.Text);
					definitionGroup.Definitions.Create(option);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static string vGdUvoZtrH9(ForgeTypeId forgeTypeId_0)
	{
		if (forgeTypeId_0 == null)
		{
			return "TEXT";
		}
		if (!(forgeTypeId_0 == SpecTypeId.Int.Integer))
		{
			if (!(forgeTypeId_0 == SpecTypeId.Number))
			{
				if (!(forgeTypeId_0 == SpecTypeId.Length))
				{
					if (!(forgeTypeId_0 == SpecTypeId.Area))
					{
						if (forgeTypeId_0 == SpecTypeId.Volume)
						{
							return "VOLUME";
						}
						if (!(forgeTypeId_0 == SpecTypeId.Boolean.YesNo))
						{
							return "TEXT";
						}
						return "YESNO";
					}
					return "AREA";
				}
				return "LENGTH";
			}
			return "NUMBER";
		}
		return "INTEGER";
	}

	private void Ie4UvkTG5ui(string string_3, string string_4, bool bool_1)
	{
		try
		{
			iYJUBVHXF5m.Regenerate();
			ElementId elementId = new FilteredElementCollector(iYJUBVHXF5m).OfClass(typeof(ParameterElement)).Cast<ParameterElement>().FirstOrDefault((ParameterElement e) => e.Name == string_4)?.Id;
			foreach (ViewSchedule item in new FilteredElementCollector(iYJUBVHXF5m).OfClass(typeof(ViewSchedule)).Cast<ViewSchedule>().ToList())
			{
				if (item == null || !item.IsValidObject)
				{
					continue;
				}
				ScheduleDefinition definition = item.Definition;
				if (definition == null)
				{
					continue;
				}
				int fieldCount = definition.GetFieldCount();
				ScheduleField scheduleField = null;
				int num = -1;
				for (int num2 = 0; num2 < fieldCount; num2++)
				{
					ScheduleField field = definition.GetField(num2);
					if (field != null && field.GetName() == string_3)
					{
						scheduleField = field;
						num = num2;
						break;
					}
				}
				if (scheduleField == null || num < 0)
				{
					continue;
				}
				SchedulableField schedulableField = null;
				foreach (SchedulableField schedulableField2 in definition.GetSchedulableFields())
				{
					if (!(schedulableField2 == null) && ((elementId != null && schedulableField2.ParameterId == elementId) || schedulableField2.GetName(iYJUBVHXF5m) == string_4))
					{
						schedulableField = schedulableField2;
						break;
					}
				}
				if (!(schedulableField != null))
				{
					continue;
				}
				string columnHeading = scheduleField.ColumnHeading;
				bool isHidden = scheduleField.IsHidden;
				bool flag = false;
				for (int num3 = 0; num3 < fieldCount; num3++)
				{
					ScheduleField field2 = definition.GetField(num3);
					if (field2 != null && field2.GetName() == string_4)
					{
						flag = true;
						break;
					}
				}
				ScheduleField scheduleField2 = null;
				if (!flag)
				{
					scheduleField2 = definition.InsertField(schedulableField, num + 1);
				}
				if (scheduleField2 != null)
				{
					scheduleField2.ColumnHeading = columnHeading;
					scheduleField2.IsHidden = isHidden;
				}
				if (bool_1)
				{
					try
					{
						definition.RemoveField(scheduleField.FieldId);
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void YFCUvA3iYTN(string string_3, string string_4)
	{
		try
		{
			IList<Element> first = new FilteredElementCollector(iYJUBVHXF5m).WhereElementIsNotElementType().ToElements();
			IList<Element> second = new FilteredElementCollector(iYJUBVHXF5m).OfClass(typeof(View)).ToElements();
			List<Element> list = (from e in first.Concat(second)
				group e by e.Id into g
				select g.First()).ToList();
			int num = 0;
			foreach (Element item in list)
			{
				if (item == null || !item.IsValidObject)
				{
					continue;
				}
				Parameter parameter = item.LookupParameter(string_3);
				Parameter parameter2 = item.LookupParameter(string_4);
				if (parameter == null || parameter2 == null || parameter2.IsReadOnly)
				{
					continue;
				}
				string value = parameter.AsString();
				if (string.IsNullOrEmpty(value))
				{
					value = parameter.AsValueString();
				}
				if (string.IsNullOrEmpty(value))
				{
					switch (parameter.StorageType)
					{
					case StorageType.ElementId:
					{
						ElementId elementId = parameter.AsElementId();
						if (elementId != ElementId.InvalidElementId)
						{
							parameter2.Set(elementId);
							num++;
						}
						break;
					}
					case StorageType.String:
					{
						string value4 = parameter.AsString();
						if (!string.IsNullOrEmpty(value4))
						{
							parameter2.Set(value4);
							num++;
						}
						break;
					}
					case StorageType.Double:
					{
						double value3 = parameter.AsDouble();
						parameter2.Set(value3);
						num++;
						break;
					}
					case StorageType.Integer:
					{
						int value2 = parameter.AsInteger();
						parameter2.Set(value2);
						num++;
						break;
					}
					}
				}
				else
				{
					parameter2.Set(value);
					num++;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void kVIUvFlfr0u()
	{
		List<ProjectParameterItem> list = ProjectParameters.Where((ProjectParameterItem p) => p.IsUnused || p.IsSelected).ToList();
		if (list.Count == 0)
		{
			TaskDialog.Show("Thong bao", "Khong tim thay tham so rac (0% su dung) nao de xoa.");
			return;
		}
		int num = 0;
		using (Transaction transaction = new Transaction(iYJUBVHXF5m, "Purge Unused Parameters"))
		{
			transaction.Start();
			HashSet<string> r3DPVtVQ4U8 = new HashSet<string>(list.Select((ProjectParameterItem s) => s.Name), StringComparer.OrdinalIgnoreCase);
			List<ElementId> list2 = (from ParameterElement e in new FilteredElementCollector(iYJUBVHXF5m).OfClass(typeof(ParameterElement))
				where e != null && e.IsValidObject && r3DPVtVQ4U8.Contains(e.Name)
				select e.Id).ToList();
			foreach (ProjectParameterItem item in list)
			{
				if (item.ParameterElementId != null && item.ParameterElementId != ElementId.InvalidElementId)
				{
					list2.Add(item.ParameterElementId);
				}
			}
			List<ElementId> list3 = list2.Where((ElementId elementId_0) => elementId_0 != null && elementId_0 != ElementId.InvalidElementId && iYJUBVHXF5m.GetElement(elementId_0) != null).Distinct().ToList();
			if (list3.Count > 0)
			{
				try
				{
					iYJUBVHXF5m.Delete(list3);
					num = list3.Count;
				}
				catch (Exception)
				{
				}
			}
			BindingMap parameterBindings = iYJUBVHXF5m.ParameterBindings;
			DefinitionBindingMapIterator definitionBindingMapIterator = parameterBindings.ForwardIterator();
			List<Definition> list4 = new List<Definition>();
			while (definitionBindingMapIterator.MoveNext())
			{
				Definition key = definitionBindingMapIterator.Key;
				if (key != null && r3DPVtVQ4U8.Contains(key.Name))
				{
					list4.Add(key);
				}
			}
			foreach (Definition item2 in list4)
			{
				try
				{
					parameterBindings.Remove(item2);
					num++;
				}
				catch
				{
				}
			}
			transaction.Commit();
		}
		StatusText = $"Da xoa {num} tham so rac khong su dung.";
		TaskDialog.Show("Thanh cong", $"Da xoa thanh cong {num} tham so khoi du an.");
		XH9UvOh0uQv();
	}

	public void Xr8UvYLySqw(string string_3 = null)
	{
		AuditReportItems.Clear();
		foreach (string oI4PnVZ51vQ in new List<string>
		{
			"HT_BAR_LEVEL", "HT_COMMENTS", "HT_HESONOITHEP", "HT_LOCATION", "HT_PROJECT_POINT_X", "HT_PROJECT_POINT_Y", "HT_PROJECT_POINT_Z", "HT_QUANTITY", "HT_REBAR_DIRECTION", "HT_REBAR_FILTER",
			"HT_REBAR_LAYER", "HT_REBAR_QUANTITY_IN_GROUP", "HT_SECTION_FILTER", "HT_SURVEY_POINT_X", "HT_SURVEY_POINT_Y", "HT_SURVEY_POINT_Z", "HT_VIEW_SHEET_LEVEL1", "HT_VIEW_SHEET_LEVEL2", "HT_VIEW_SHEET_LEVEL3"
		})
		{
			ProjectParameterItem projectParameterItem = ProjectParameters.FirstOrDefault((ProjectParameterItem p) => p.Name == oI4PnVZ51vQ);
			if (projectParameterItem != null)
			{
				projectParameterItem.AuditStatus = AuditItemStatus.Normal;
				projectParameterItem.AuditMessage = "Hop le theo tieu chuan HT";
				AuditReportItems.Add(projectParameterItem);
			}
			else
			{
				AuditReportItems.Add(new ProjectParameterItem
				{
					Name = oI4PnVZ51vQ,
					AuditStatus = AuditItemStatus.Missing,
					AuditMessage = "Chua duoc tao trong project"
				});
			}
		}
		StatusText = $"Kiem toan hoan tat: {Enumerable.Count(AuditReportItems, (ProjectParameterItem i) => i.AuditStatus == AuditItemStatus.Missing)} tham so thieu.";
	}

	public void PwqUvdaYJdW()
	{
		List<ProjectParameterItem> list = AuditReportItems.Where((ProjectParameterItem i) => i.AuditStatus == AuditItemStatus.Missing).ToList();
		if (list.Count != 0)
		{
			using (Transaction transaction = new Transaction(iYJUBVHXF5m, "Auto Fix Audit Parameters"))
			{
				transaction.Start();
				List<BuiltInCategory> list2 = new List<BuiltInCategory>
				{
					BuiltInCategory.OST_StructuralColumns,
					BuiltInCategory.OST_StructuralFraming,
					BuiltInCategory.OST_StructuralFoundation,
					BuiltInCategory.OST_Floors,
					BuiltInCategory.OST_Walls,
					BuiltInCategory.OST_Rebar
				};
				foreach (ProjectParameterItem item in list)
				{
					foreach (BuiltInCategory item2 in list2)
					{
						SharedParameterHelper.yxWnptTeJ3m(iYJUBVHXF5m, item.Name, item2);
					}
				}
				transaction.Commit();
			}
			StatusText = $"Da tu dong khac phuc {list.Count} tham so thieu.";
			TaskDialog.Show("Thanh cong", $"Da tu dong tao va bind {list.Count} tham so chuan vao du an.");
			XH9UvOh0uQv();
			Xr8UvYLySqw();
		}
		else
		{
			TaskDialog.Show("Thong bao", "Tat ca cac tham so da hop le, khong co loi de khac phục.");
		}
	}

	protected void S2xUvpglZ2H([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private bool IrAUvtmy4xW(ElementId elementId_0)
	{
		if (!(elementId_0 != null) || !(elementId_0 != ElementId.InvalidElementId))
		{
			return false;
		}
		return iYJUBVHXF5m.GetElement(elementId_0) != null;
	}

	[CompilerGenerated]
	private bool A3lUvzy1pky(ElementId elementId_0)
	{
		if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
		{
			return iYJUBVHXF5m.GetElement(elementId_0) != null;
		}
		return false;
	}

	internal static bool tHDKI4wbIC65jRpBKrxu()
	{
		return FyT2xCwbfQOE6mrsSmCM == null;
	}
}
