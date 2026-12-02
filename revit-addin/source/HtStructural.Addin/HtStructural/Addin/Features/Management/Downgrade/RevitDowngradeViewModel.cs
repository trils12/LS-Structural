using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Microsoft.Win32;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Management.Downgrade;

using Family = Autodesk.Revit.DB.Family;
using Parameter = Autodesk.Revit.DB.Parameter;

public class RevitDowngradeViewModel : INotifyPropertyChanged
{
	private readonly UIApplication gelLcAuVU0B;

	private readonly Document tCpLcFR89Vw;

	private readonly RevitDowngradeHandler nsYLcYh3oXL;

	private readonly ExternalEvent MsbLcddrf0T;

	private bool MvgLcpWXNZY = true;

	private string tIHLctxx7I8 = "WholeProject";

	private bool zFHLczmCcq3 = true;

	private bool z3uLTVXiinU = true;

	private bool vnRLTneNXti = true;

	private bool C6kLTsswNU4 = true;

	private bool TmLLTH1LS9k = true;

	private string AdDLTU7t3Ra = "";

	private bool beULTL60Epl = true;

	private bool I0SLTC2ab4p = true;

	private bool K8ULTi7K0eu = true;

	private ObservableCollection<DowngradeElementItem> nokLTewwAZV = new ObservableCollection<DowngradeElementItem>();

	private ObservableCollection<DowngradeElementItem> dNtLTlIg3xx = new ObservableCollection<DowngradeElementItem>();

	private ObservableCollection<DowngradeElementItem> WIdLTMRIagb = new ObservableCollection<DowngradeElementItem>();

	private ObservableCollection<DowngradeElementItem> KnwLT9K1yer = new ObservableCollection<DowngradeElementItem>();

	private ObservableCollection<DowngradeElementItem> LiLLTx1Ya4Y = new ObservableCollection<DowngradeElementItem>();

	private ObservableCollection<DowngradeElementItem> l5WLTmFioZE = new ObservableCollection<DowngradeElementItem>();

	private ObservableCollection<CategoryFamilyMapping> onDLTjhDJ0M = new ObservableCollection<CategoryFamilyMapping>();

	private CategoryFamilyMapping A8DLTN7Ss4J;

	private string o7WLTc4Fjb4 = "Sẵn sàng";

	private string GJvLTT2x33r = "";

	[CompilerGenerated]
	private readonly ICommand g2WLT3ukCJE;

	[CompilerGenerated]
	private readonly ICommand EEgLTZsH2T6;

	[CompilerGenerated]
	private readonly ICommand DSxLTPAUvSP;

	[CompilerGenerated]
	private readonly ICommand o0cLTRcqTWi;

	[CompilerGenerated]
	private readonly ICommand ibHLTJR9Fkm;

	[CompilerGenerated]
	private readonly ICommand XajLTDaeVEc;

	[CompilerGenerated]
	private readonly ICommand CUnLTbUSAWI;

	internal static object uGsfjZwIhOaxF5iSKXZ4;

	public bool IsExportSelected
	{
		get
		{
			return MvgLcpWXNZY;
		}
		set
		{
			if (MvgLcpWXNZY != value)
			{
				MvgLcpWXNZY = value;
				k5tLcIDOlZx("IsExportSelected");
				k5tLcIDOlZx("IsImportSelected");
				k5tLcIDOlZx("IsExportMode");
				TmVLcyWCqdK();
			}
		}
	}

	public bool IsImportSelected
	{
		get
		{
			return !MvgLcpWXNZY;
		}
		set
		{
			IsExportSelected = !value;
			k5tLcIDOlZx("IsImportSelected");
		}
	}

	public bool IsExportMode => IsExportSelected;

	public string Scope
	{
		get
		{
			return tIHLctxx7I8;
		}
		set
		{
			tIHLctxx7I8 = value;
			k5tLcIDOlZx("Scope");
		}
	}

	public bool SelectColumns
	{
		get
		{
			return zFHLczmCcq3;
		}
		set
		{
			zFHLczmCcq3 = value;
			k5tLcIDOlZx("SelectColumns");
		}
	}

	public bool SelectBeams
	{
		get
		{
			return z3uLTVXiinU;
		}
		set
		{
			z3uLTVXiinU = value;
			k5tLcIDOlZx("SelectBeams");
		}
	}

	public bool SelectFloors
	{
		get
		{
			return vnRLTneNXti;
		}
		set
		{
			vnRLTneNXti = value;
			k5tLcIDOlZx("SelectFloors");
		}
	}

	public bool SelectWalls
	{
		get
		{
			return C6kLTsswNU4;
		}
		set
		{
			C6kLTsswNU4 = value;
			k5tLcIDOlZx("SelectWalls");
		}
	}

	public bool SelectFoundations
	{
		get
		{
			return TmLLTH1LS9k;
		}
		set
		{
			TmLLTH1LS9k = value;
			k5tLcIDOlZx("SelectFoundations");
		}
	}

	public string JsonFilePath
	{
		get
		{
			return AdDLTU7t3Ra;
		}
		set
		{
			AdDLTU7t3Ra = value;
			k5tLcIDOlZx("JsonFilePath");
		}
	}

	public bool AutoJoin
	{
		get
		{
			return beULTL60Epl;
		}
		set
		{
			beULTL60Epl = value;
			k5tLcIDOlZx("AutoJoin");
		}
	}

	public bool ColorOverride
	{
		get
		{
			return I0SLTC2ab4p;
		}
		set
		{
			I0SLTC2ab4p = value;
			k5tLcIDOlZx("ColorOverride");
		}
	}

	public bool CopyParams
	{
		get
		{
			return K8ULTi7K0eu;
		}
		set
		{
			K8ULTi7K0eu = value;
			k5tLcIDOlZx("CopyParams");
		}
	}

	public ObservableCollection<DowngradeElementItem> ColumnsPreview
	{
		get
		{
			return nokLTewwAZV;
		}
		set
		{
			nokLTewwAZV = value;
			k5tLcIDOlZx("ColumnsPreview");
		}
	}

	public ObservableCollection<DowngradeElementItem> BeamsPreview
	{
		get
		{
			return dNtLTlIg3xx;
		}
		set
		{
			dNtLTlIg3xx = value;
			k5tLcIDOlZx("BeamsPreview");
		}
	}

	public ObservableCollection<DowngradeElementItem> FloorsPreview
	{
		get
		{
			return WIdLTMRIagb;
		}
		set
		{
			WIdLTMRIagb = value;
			k5tLcIDOlZx("FloorsPreview");
		}
	}

	public ObservableCollection<DowngradeElementItem> WallsPreview
	{
		get
		{
			return KnwLT9K1yer;
		}
		set
		{
			KnwLT9K1yer = value;
			k5tLcIDOlZx("WallsPreview");
		}
	}

	public ObservableCollection<DowngradeElementItem> FoundationsPreview
	{
		get
		{
			return LiLLTx1Ya4Y;
		}
		set
		{
			LiLLTx1Ya4Y = value;
			k5tLcIDOlZx("FoundationsPreview");
		}
	}

	public ObservableCollection<DowngradeElementItem> PilesPreview
	{
		get
		{
			return l5WLTmFioZE;
		}
		set
		{
			l5WLTmFioZE = value;
			k5tLcIDOlZx("PilesPreview");
		}
	}

	public ObservableCollection<CategoryFamilyMapping> CategoryMappingGroups
	{
		get
		{
			return onDLTjhDJ0M;
		}
		set
		{
			onDLTjhDJ0M = value;
			k5tLcIDOlZx("CategoryMappingGroups");
		}
	}

	public CategoryFamilyMapping SelectedMappingGroup
	{
		get
		{
			return A8DLTN7Ss4J;
		}
		set
		{
			A8DLTN7Ss4J = value;
			k5tLcIDOlZx("SelectedMappingGroup");
		}
	}

	public string StatusMessage
	{
		get
		{
			return o7WLTc4Fjb4;
		}
		set
		{
			o7WLTc4Fjb4 = value;
			k5tLcIDOlZx("StatusMessage");
		}
	}

	public string LogContent
	{
		get
		{
			return GJvLTT2x33r;
		}
		set
		{
			GJvLTT2x33r = value;
			k5tLcIDOlZx("LogContent");
		}
	}

	public ICommand BrowseFileCommand
	{
		[CompilerGenerated]
		get
		{
			return g2WLT3ukCJE;
		}
	}

	public ICommand ScanPreviewCommand
	{
		[CompilerGenerated]
		get
		{
			return EEgLTZsH2T6;
		}
	}

	public ICommand RunCommand
	{
		[CompilerGenerated]
		get
		{
			return DSxLTPAUvSP;
		}
	}

	public ICommand SaveMappingCommand
	{
		[CompilerGenerated]
		get
		{
			return o0cLTRcqTWi;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return ibHLTJR9Fkm;
		}
	}

	public ICommand SelectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return XajLTDaeVEc;
		}
	}

	public ICommand DeselectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return CUnLTbUSAWI;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void k5tLcIDOlZx([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public RevitDowngradeViewModel(UIApplication uiapplication_1, RevitDowngradeHandler revitDowngradeHandler_1, ExternalEvent externalEvent_1)
	{
		gelLcAuVU0B = uiapplication_1;
		tCpLcFR89Vw = uiapplication_1.ActiveUIDocument.Document;
		nsYLcYh3oXL = revitDowngradeHandler_1;
		MsbLcddrf0T = externalEvent_1;
		g2WLT3ukCJE = new RelayCommand(bIbLc1lC5n9);
		EEgLTZsH2T6 = new RelayCommand(aFPLc7IlBKr);
		DSxLTPAUvSP = new RelayCommand(zSALcgFTBKP);
		o0cLTRcqTWi = new RelayCommand(QpZLcahJJsx);
		ibHLTJR9Fkm = new RelayCommand(RnqLc4aJ1Pn);
		XajLTDaeVEc = new RelayCommand(X5HLcKX5MIb);
		CUnLTbUSAWI = new RelayCommand(bovLcEq2f02);
		if (gelLcAuVU0B.Application.VersionNumber == "2027")
		{
			IsExportSelected = true;
		}
		else
		{
			IsExportSelected = false;
		}
		TmVLcyWCqdK();
		PvVLcSW9QVJ();
	}

	private void TmVLcyWCqdK()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "HtStructural_Downgrade");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		JsonFilePath = Path.Combine(text, "model.json");
	}

	private void PvVLcSW9QVJ()
	{
		CategoryMappingGroups.Add(new CategoryFamilyMapping
		{
			CategoryName = "Columns",
			DisplayName = "Cột kết cấu (Columns)"
		});
		CategoryMappingGroups.Add(new CategoryFamilyMapping
		{
			CategoryName = "Beams",
			DisplayName = "Dầm kết cấu (Beams)"
		});
		CategoryMappingGroups.Add(new CategoryFamilyMapping
		{
			CategoryName = "Floors",
			DisplayName = "Sàn kết cấu (Floors)"
		});
		CategoryMappingGroups.Add(new CategoryFamilyMapping
		{
			CategoryName = "Walls",
			DisplayName = "Tường kết cấu (Walls)"
		});
		CategoryMappingGroups.Add(new CategoryFamilyMapping
		{
			CategoryName = "Foundations",
			DisplayName = "Sàn móng (Foundations)"
		});
		CategoryMappingGroups.Add(new CategoryFamilyMapping
		{
			CategoryName = "Piles",
			DisplayName = "Móng đơn & Cọc (Piles)"
		});
		SelectedMappingGroup = CategoryMappingGroups.FirstOrDefault();
	}

	private string rHYLcWVV4m2(Element element_0)
	{
		if (element_0 != null)
		{
			if (!(element_0.LevelId != null) || !(element_0.LevelId != ElementId.InvalidElementId) || !(tCpLcFR89Vw.GetElement(element_0.LevelId) is Level level))
			{
				Parameter parameter = element_0.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
				if (parameter == null || !(parameter.AsElementId() != ElementId.InvalidElementId) || !(tCpLcFR89Vw.GetElement(parameter.AsElementId()) is Level level2))
				{
					Parameter parameter2 = element_0.LookupParameter("Base Level") ?? element_0.LookupParameter("Reference Level") ?? element_0.LookupParameter("Associated Level") ?? element_0.LookupParameter("Level") ?? element_0.LookupParameter("Tầng");
					if (parameter2 != null)
					{
						if (parameter2.StorageType == StorageType.ElementId && parameter2.AsElementId() != ElementId.InvalidElementId)
						{
							if (tCpLcFR89Vw.GetElement(parameter2.AsElementId()) is Level level3)
							{
								return level3.Name;
							}
						}
						else
						{
							string text = parameter2.AsValueString() ?? parameter2.AsString();
							if (!string.IsNullOrEmpty(text))
							{
								return text;
							}
						}
					}
					return "N/A";
				}
				return level2.Name;
			}
			return level.Name;
		}
		return "N/A";
	}

	private List<string> LJVLc8sVWsb()
	{
		List<string> source = new List<string>();
		try
		{
			source = (from ElementType t in new FilteredElementCollector(tCpLcFR89Vw).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsElementType()
				where t is FloorType
				select t.Name).ToList();
		}
		catch
		{
		}
		return source.OrderBy((string n) => n).Distinct().ToList();
	}

	private List<string> i8wLc5jk38T(string string_4)
	{
		List<string> source = new List<string>();
		try
		{
			switch (string_4)
			{
			case "Foundations":
			case "Piles":
				source = (from Family f in new FilteredElementCollector(tCpLcFR89Vw).OfClass(typeof(Family))
					where f.FamilyCategory != null && f.FamilyCategory.Id.bqynAg4Pog4() == -2001300
					select f.Name).ToList();
				break;
			case "Columns":
				source = (from Family f in new FilteredElementCollector(tCpLcFR89Vw).OfClass(typeof(Family))
					where f.FamilyCategory != null && f.FamilyCategory.Id.bqynAg4Pog4() == -2001330
					select f.Name).ToList();
				break;
			case "Beams":
				source = (from Family f in new FilteredElementCollector(tCpLcFR89Vw).OfClass(typeof(Family))
					where f.FamilyCategory != null && f.FamilyCategory.Id.bqynAg4Pog4() == -2001320
					select f.Name).ToList();
				break;
			case "Walls":
				source = (from ElementType t in new FilteredElementCollector(tCpLcFR89Vw).OfCategory(BuiltInCategory.OST_Walls).WhereElementIsElementType()
					select t.Name).ToList();
				break;
			case "Floors":
				source = (from ElementType t in new FilteredElementCollector(tCpLcFR89Vw).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsElementType()
					select t.Name).ToList();
				break;
			}
		}
		catch
		{
		}
		return source.OrderBy((string n) => n).Distinct().ToList();
	}

	private double rUVLcuBxi7T(string string_4)
	{
		if (string.IsNullOrEmpty(string_4))
		{
			return 0.0;
		}
		if (double.TryParse(Regex.Replace(string_4, "[^0-9.]", ""), out var result))
		{
			return result;
		}
		return 0.0;
	}

	private void bIbLc1lC5n9(object object_1)
	{
		if (IsExportSelected)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "JSON files (*.json)|*.json",
				FileName = "model.json",
				Title = "Chọn nơi lưu file JSON mô hình xuất"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				JsonFilePath = saveFileDialog.FileName;
			}
		}
		else
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "JSON files (*.json)|*.json",
				Title = "Chọn file JSON mô hình nguồn"
			};
			if (openFileDialog.ShowDialog() == true)
			{
				JsonFilePath = openFileDialog.FileName;
			}
		}
	}

	private void aFPLc7IlBKr(object object_1)
	{
		StatusMessage = "Đang quét mô hình...";
		LogContent = "";
		ColumnsPreview.Clear();
		BeamsPreview.Clear();
		FloorsPreview.Clear();
		WallsPreview.Clear();
		FoundationsPreview.Clear();
		PilesPreview.Clear();
		if (!IsExportSelected)
		{
			if (!File.Exists(JsonFilePath))
			{
				StatusMessage = "File JSON không tồn tại.";
				return;
			}
			try
			{
				JObject jObject = JObject.Parse(File.ReadAllText(JsonFilePath, Encoding.UTF8));
				JObject jobject_ = jObject["type_catalog"] as JObject;
				Dictionary<int, string> dictionary = new Dictionary<int, string>();
				if (jObject["levels"] is JArray jArray)
				{
					foreach (JToken item3 in jArray)
					{
						JToken? jToken = item3["id"];
						int num = ((jToken != null) ? jToken.Value<int>() : 0);
						JToken? jToken2 = item3["name"];
						object obj;
						if (jToken2 != null)
						{
							obj = jToken2.Value<string>();
							if (obj != null)
							{
								goto IL_0b1a;
							}
						}
						else
						{
							obj = null;
						}
						obj = "N/A";
						goto IL_0b1a;
						IL_0b1a:
						string value = (string)obj;
						if (num > 0 && !dictionary.ContainsKey(num))
						{
							dictionary[num] = value;
						}
					}
				}
				vNULcOUo1Qp(jObject["columns"] as JArray, "Columns", jobject_, dictionary);
				vNULcOUo1Qp(jObject["beams"] as JArray, "Beams", jobject_, dictionary);
				vNULcOUo1Qp(jObject["floors"] as JArray, "Floors", jobject_, dictionary);
				vNULcOUo1Qp(jObject["walls"] as JArray, "Walls", jobject_, dictionary);
				vNULcOUo1Qp(jObject["foundations"] as JArray, "Foundations", jobject_, dictionary);
				if (jObject["direct_shapes"] is JArray jArray2)
				{
					foreach (JToken item4 in jArray2)
					{
						JToken? jToken3 = item4["category"];
						object obj2;
						if (jToken3 != null)
						{
							obj2 = jToken3.Value<string>();
							if (obj2 != null)
							{
								goto IL_0c5d;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = "";
						goto IL_0c5d;
						IL_0cb4:
						object obj3;
						string material = (string)obj3;
						JToken? jToken4 = item4["level_id"];
						int num2;
						if (jToken4 != null)
						{
							num2 = jToken4.Value<int>();
						}
						else
						{
							JToken? jToken5 = item4["base_level_id"];
							num2 = ((jToken5 != null) ? jToken5.Value<int>() : (-1));
						}
						int num3 = num2;
						string levelName = "N/A";
						if (dictionary != null && num3 != -1 && dictionary.ContainsKey(num3))
						{
							levelName = dictionary[num3];
						}
						DowngradeElementItem downgradeElementItem = new DowngradeElementItem();
						JToken? jToken6 = item4["source_id"];
						downgradeElementItem.SourceId = ((jToken6 != null) ? jToken6.Value<int>() : 0);
						string text;
						downgradeElementItem.Category = text;
						string text2;
						downgradeElementItem.TypeName = "Model In-Place (" + text2.Replace("OST_", "") + ")";
						downgradeElementItem.LevelName = levelName;
						downgradeElementItem.Material = material;
						downgradeElementItem.DimB = 0.0;
						downgradeElementItem.DimH = 0.0;
						downgradeElementItem.Thickness = 0.0;
						downgradeElementItem.Status = "Sẵn sàng nhập (DirectShape)";
						DowngradeElementItem item = downgradeElementItem;
						switch (text)
						{
						case "Columns":
							ColumnsPreview.Add(item);
							break;
						case "Foundations":
							if (!text2.ToLower().Contains("slab"))
							{
								PilesPreview.Add(item);
							}
							else
							{
								FoundationsPreview.Add(item);
							}
							break;
						case "Walls":
							WallsPreview.Add(item);
							break;
						case "Floors":
							FloorsPreview.Add(item);
							break;
						case "Beams":
							BeamsPreview.Add(item);
							break;
						}
						continue;
						IL_0c5d:
						text2 = (string)obj2;
						text = "";
						text = text2 switch
						{
							"OST_StructuralFraming" => "Beams", 
							"OST_StructuralFoundation" => "Foundations", 
							"OST_Walls" => "Walls", 
							"OST_StructuralColumns" => "Columns", 
							"OST_Floors" => "Floors", 
							_ => "Foundations", 
						};
						JToken? jToken7 = item4["material_hint"];
						if (jToken7 != null)
						{
							obj3 = jToken7.Value<string>();
							if (obj3 != null)
							{
								goto IL_0cb4;
							}
						}
						else
						{
							obj3 = null;
						}
						obj3 = "B25";
						goto IL_0cb4;
					}
				}
				zGTLcqvslCe(jobject_);
				int value2 = ColumnsPreview.Count + BeamsPreview.Count + FloorsPreview.Count + WallsPreview.Count + FoundationsPreview.Count + PilesPreview.Count;
				StatusMessage = $"Đọc file xong! Nạp được {value2} cấu kiện xem trước.";
				LogContent = $"Đã đọc thành công mô hình từ file JSON nguồn:\n- Cột: {ColumnsPreview.Count}\n- Dầm: {BeamsPreview.Count}\n- Sàn: {FloorsPreview.Count}\n- Tường: {WallsPreview.Count}\n- Móng (Sàn móng): {FoundationsPreview.Count}\n- Cọc/Móng đơn: {PilesPreview.Count}";
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = "Lỗi khi đọc file JSON.";
				LogContent = "Lỗi: " + ex.Message + "\n" + ex.StackTrace;
				return;
			}
		}
		ICollection<ElementId> collection;
		if (Scope == "Selection")
		{
			collection = gelLcAuVU0B.ActiveUIDocument.Selection.GetElementIds();
		}
		else
		{
			collection = ((!(Scope == "ActiveView")) ? new FilteredElementCollector(tCpLcFR89Vw).WhereElementIsNotElementType().ToElementIds() : new FilteredElementCollector(tCpLcFR89Vw, tCpLcFR89Vw.ActiveView.Id).WhereElementIsNotElementType().ToElementIds());
		}
		int num4 = 0;
		foreach (ElementId item5 in collection)
		{
			Element element = tCpLcFR89Vw.GetElement(item5);
			if (element == null || element.Category == null)
			{
				continue;
			}
			string text3 = element.Category.BuiltInCategory.ToString();
			string text4 = "";
			if (!(text3 == "OST_StructuralColumns") || !SelectColumns)
			{
				if (text3 == "OST_StructuralFraming" && SelectBeams)
				{
					text4 = "Beams";
				}
				else if (!(text3 == "OST_Floors") || !SelectFloors)
				{
					if (text3 == "OST_Walls" && SelectWalls)
					{
						text4 = "Walls";
					}
					else if (text3 == "OST_StructuralFoundation" && SelectFoundations)
					{
						text4 = "Foundations";
					}
				}
				else
				{
					text4 = "Floors";
				}
			}
			else
			{
				text4 = "Columns";
			}
			if (string.IsNullOrEmpty(text4))
			{
				continue;
			}
			string material2 = "B25";
			double num5 = 0.0;
			double num6 = 0.0;
			double thickness = 0.0;
			ElementId typeId = element.GetTypeId();
			ElementType elementType = tCpLcFR89Vw.GetElement(typeId) as ElementType;
			Parameter parameter = element.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM) ?? ((Element)elementType)?.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
			object obj4;
			if (parameter == null || !(parameter.AsElementId() != ElementId.InvalidElementId))
			{
				Parameter parameter2 = element.LookupParameter("Material") ?? element.LookupParameter("Vật liệu") ?? elementType?.LookupParameter("Material");
				if (parameter2 == null || !(parameter2.AsElementId() != ElementId.InvalidElementId))
				{
					goto IL_01aa;
				}
				Element element2 = tCpLcFR89Vw.GetElement(parameter2.AsElementId());
				if (element2 == null)
				{
					obj4 = null;
				}
				else
				{
					obj4 = element2.Name;
					if (obj4 != null)
					{
						goto IL_03ed;
					}
				}
				obj4 = "B25";
				goto IL_03ed;
			}
			Element element3 = tCpLcFR89Vw.GetElement(parameter.AsElementId());
			object obj5;
			if (element3 != null)
			{
				obj5 = element3.Name;
				if (obj5 != null)
				{
					goto IL_05d0;
				}
			}
			else
			{
				obj5 = null;
			}
			obj5 = "B25";
			goto IL_05d0;
			IL_03ed:
			material2 = (string)obj4;
			goto IL_01aa;
			IL_05d0:
			material2 = (string)obj5;
			goto IL_01aa;
			IL_01aa:
			object obj10;
			object obj9;
			object obj6;
			object obj7;
			Parameter parameter3;
			object obj8;
			string text5;
			bool flag;
			object obj11;
			Parameter parameter7;
			object obj12;
			Parameter parameter8;
			Parameter parameter9;
			Parameter parameter13;
			object obj13;
			Parameter parameter14;
			Parameter parameter15;
			switch (text4)
			{
			case "Columns":
			case "Beams":
			{
				if (elementType == null)
				{
					break;
				}
				Parameter parameter4 = elementType.LookupParameter("b");
				if (parameter4 == null)
				{
					obj10 = null;
				}
				else
				{
					obj10 = parameter4.AsValueString();
					if (obj10 != null)
					{
						goto IL_0207;
					}
				}
				Parameter parameter5 = elementType.LookupParameter("Width");
				if (parameter5 == null)
				{
					obj10 = null;
				}
				else
				{
					obj10 = parameter5.AsValueString();
					if (obj10 != null)
					{
						goto IL_0207;
					}
				}
				obj10 = elementType.LookupParameter("Width (mm)")?.AsValueString();
				goto IL_0207;
			}
			case "Floors":
			case "Walls":
			{
				if (elementType == null)
				{
					break;
				}
				Parameter parameter10 = elementType.LookupParameter("Thickness");
				if (parameter10 != null)
				{
					obj9 = parameter10.AsValueString();
					if (obj9 != null)
					{
						goto IL_03ac;
					}
				}
				else
				{
					obj9 = null;
				}
				Parameter parameter11 = elementType.LookupParameter("Default Thickness");
				if (parameter11 != null)
				{
					obj9 = parameter11.AsValueString();
					if (obj9 != null)
					{
						goto IL_03ac;
					}
				}
				else
				{
					obj9 = null;
				}
				Parameter parameter12 = elementType.LookupParameter("Width");
				if (parameter12 == null)
				{
					obj9 = null;
				}
				else
				{
					obj9 = parameter12.AsValueString();
					if (obj9 != null)
					{
						goto IL_03ac;
					}
				}
				obj9 = elementType.LookupParameter("Thickness (mm)")?.AsValueString();
				goto IL_03ac;
			}
			case "Foundations":
				{
					if (elementType != null)
					{
						obj6 = elementType.FamilyName;
						if (obj6 != null)
						{
							goto IL_058b;
						}
					}
					else
					{
						obj6 = null;
					}
					obj6 = "";
					goto IL_058b;
				}
				IL_045c:
				num6 = rUVLcuBxi7T((string)obj7);
				parameter3 = elementType.LookupParameter("Thickness");
				if (parameter3 != null)
				{
					obj8 = parameter3.AsValueString();
					if (obj8 != null)
					{
						goto IL_0482;
					}
				}
				else
				{
					obj8 = null;
				}
				obj8 = elementType.LookupParameter("Height")?.AsValueString();
				goto IL_0482;
				IL_03ac:
				thickness = rUVLcuBxi7T((string)obj9);
				break;
				IL_058b:
				text5 = (string)obj6;
				flag = element is Floor || text5.ToLower().Contains("slab") || text5.ToLower().Contains("đài") || text5.ToLower().Contains("dai");
				if (elementType == null)
				{
					break;
				}
				if (!flag)
				{
					Parameter parameter6 = elementType.LookupParameter("Width");
					if (parameter6 == null)
					{
						obj11 = null;
					}
					else
					{
						obj11 = parameter6.AsValueString();
						if (obj11 != null)
						{
							goto IL_0426;
						}
					}
					obj11 = elementType.LookupParameter("b")?.AsValueString();
					goto IL_0426;
				}
				parameter7 = elementType.LookupParameter("Thickness");
				if (parameter7 == null)
				{
					obj12 = null;
				}
				else
				{
					obj12 = parameter7.AsValueString();
					if (obj12 != null)
					{
						goto IL_072e;
					}
				}
				parameter8 = elementType.LookupParameter("Default Thickness");
				if (parameter8 != null)
				{
					obj12 = parameter8.AsValueString();
					if (obj12 != null)
					{
						goto IL_072e;
					}
				}
				else
				{
					obj12 = null;
				}
				obj12 = elementType.LookupParameter("Width")?.AsValueString();
				goto IL_072e;
				IL_072e:
				thickness = rUVLcuBxi7T((string)obj12);
				break;
				IL_0426:
				num5 = rUVLcuBxi7T((string)obj11);
				parameter9 = elementType.LookupParameter("Length");
				if (parameter9 == null)
				{
					obj7 = null;
				}
				else
				{
					obj7 = parameter9.AsValueString();
					if (obj7 != null)
					{
						goto IL_045c;
					}
				}
				obj7 = elementType.LookupParameter("h")?.AsValueString();
				goto IL_045c;
				IL_0207:
				num5 = rUVLcuBxi7T((string)obj10);
				parameter13 = elementType.LookupParameter("h");
				if (parameter13 != null)
				{
					obj13 = parameter13.AsValueString();
					if (obj13 != null)
					{
						goto IL_022d;
					}
				}
				else
				{
					obj13 = null;
				}
				parameter14 = elementType.LookupParameter("Height");
				if (parameter14 != null)
				{
					obj13 = parameter14.AsValueString();
					if (obj13 != null)
					{
						goto IL_022d;
					}
				}
				else
				{
					obj13 = null;
				}
				parameter15 = elementType.LookupParameter("Depth");
				if (parameter15 == null)
				{
					obj13 = null;
				}
				else
				{
					obj13 = parameter15.AsValueString();
					if (obj13 != null)
					{
						goto IL_022d;
					}
				}
				obj13 = elementType.LookupParameter("Height (mm)")?.AsValueString();
				goto IL_022d;
				IL_022d:
				num6 = rUVLcuBxi7T((string)obj13);
				if (num5 == 0.0 || num6 == 0.0)
				{
					Match match = Regex.Match(elementType.Name, "(\\d+)\\s*[xX*]\\s*(\\d+)");
					if (match.Success)
					{
						num5 = double.Parse(match.Groups[1].Value);
						num6 = double.Parse(match.Groups[2].Value);
					}
				}
				break;
				IL_0482:
				thickness = rUVLcuBxi7T((string)obj8);
				break;
			}
			DowngradeElementItem item2 = new DowngradeElementItem
			{
				SourceId = element.Id.bqynAg4Pog4(),
				Category = text4,
				TypeName = element.Name,
				LevelName = rHYLcWVV4m2(element),
				Material = material2,
				DimB = num5,
				DimH = num6,
				Thickness = thickness,
				Status = "Sẵn sàng xuất"
			};
			object obj14;
			string text6;
			switch (text4)
			{
			case "Walls":
				WallsPreview.Add(item2);
				break;
			case "Columns":
				ColumnsPreview.Add(item2);
				break;
			case "Foundations":
				if (elementType != null)
				{
					obj14 = elementType.FamilyName;
					if (obj14 != null)
					{
						goto IL_0616;
					}
				}
				else
				{
					obj14 = null;
				}
				obj14 = "";
				goto IL_0616;
			case "Beams":
				BeamsPreview.Add(item2);
				break;
			case "Floors":
				{
					FloorsPreview.Add(item2);
					break;
				}
				IL_0616:
				text6 = (string)obj14;
				if (element is Floor || text6.ToLower().Contains("slab") || text6.ToLower().Contains("đài") || text6.ToLower().Contains("dai"))
				{
					FoundationsPreview.Add(item2);
				}
				else
				{
					PilesPreview.Add(item2);
				}
				break;
			}
			num4++;
		}
		StatusMessage = $"Quét xong! Tìm thấy {num4} cấu kiện.";
		LogContent = $"Đã quét và sẵn sàng xuất:\n- Cột: {ColumnsPreview.Count}\n- Dầm: {BeamsPreview.Count}\n- Sàn: {FloorsPreview.Count}\n- Tường: {WallsPreview.Count}\n- Móng (Sàn móng): {FoundationsPreview.Count}\n- Cọc/Móng đơn: {PilesPreview.Count}";
	}

	private void vNULcOUo1Qp(JArray jarray_0, string string_4, JObject jobject_0, Dictionary<int, string> dictionary_0)
	{
		if (jarray_0 == null)
		{
			return;
		}
		foreach (JToken item2 in jarray_0)
		{
			JToken? jToken = item2["type_key"];
			object obj;
			if (jToken != null)
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_003e;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_003e;
			IL_003e:
			string S3uPJR6ZjP1 = (string)obj;
			string material = "B25";
			double dimB = 0.0;
			double dimH = 0.0;
			double thickness = 0.0;
			JToken jToken2 = null;
			string typeName = S3uPJR6ZjP1;
			object obj3;
			if (jobject_0 != null)
			{
				string propertyName = string_4.ToLower();
				JArray obj2 = jobject_0[propertyName] as JArray;
				jToken2 = ((obj2 == null) ? null : obj2.FirstOrDefault((JToken x) => x["key"]?.ToString() == S3uPJR6ZjP1));
				if (jToken2 != null)
				{
					JToken? jToken3 = jToken2["material_hint"];
					if (jToken3 != null)
					{
						obj3 = jToken3.Value<string>();
						if (obj3 != null)
						{
							goto IL_01fc;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "B25";
					goto IL_01fc;
				}
			}
			goto IL_007c;
			IL_0269:
			object obj4;
			typeName = (string)obj4;
			goto IL_007c;
			IL_007c:
			JToken? jToken4 = item2["base_level_id"];
			int num;
			if (jToken4 != null)
			{
				num = jToken4.Value<int>();
			}
			else
			{
				JToken? jToken5 = item2["ref_level_id"];
				if (jToken5 != null)
				{
					num = jToken5.Value<int>();
				}
				else
				{
					JToken? jToken6 = item2["level_id"];
					num = ((jToken6 == null) ? (-1) : jToken6.Value<int>());
				}
			}
			int num2 = num;
			string levelName = "N/A";
			if (dictionary_0 != null && num2 != -1 && dictionary_0.ContainsKey(num2))
			{
				levelName = dictionary_0[num2];
			}
			DowngradeElementItem downgradeElementItem = new DowngradeElementItem();
			JToken? jToken7 = item2["source_id"];
			downgradeElementItem.SourceId = ((jToken7 != null) ? jToken7.Value<int>() : 0);
			downgradeElementItem.Category = string_4;
			downgradeElementItem.TypeName = typeName;
			downgradeElementItem.LevelName = levelName;
			downgradeElementItem.Material = material;
			downgradeElementItem.DimB = dimB;
			downgradeElementItem.DimH = dimH;
			downgradeElementItem.Thickness = thickness;
			downgradeElementItem.Status = "Sẵn sàng nhập";
			DowngradeElementItem item = downgradeElementItem;
			switch (string_4)
			{
			case "Foundations":
			{
				if (jToken2 != null)
				{
					JToken? jToken8 = jToken2["is_slab"];
					if (((jToken8 == null) ? ((bool?)null) : new bool?(jToken8.Value<bool>())) == true)
					{
						goto IL_03e8;
					}
				}
				JToken? jToken9 = item2["is_slab"];
				if (jToken9 == null || !jToken9.Value<bool>())
				{
					PilesPreview.Add(item);
					break;
				}
				goto IL_03e8;
			}
			case "Columns":
				ColumnsPreview.Add(item);
				break;
			case "Beams":
				BeamsPreview.Add(item);
				break;
			case "Floors":
				FloorsPreview.Add(item);
				break;
			case "Walls":
				{
					WallsPreview.Add(item);
					break;
				}
				IL_03e8:
				FoundationsPreview.Add(item);
				break;
			}
			continue;
			IL_01fc:
			material = (string)obj3;
			JToken? jToken10 = jToken2["b"];
			double num3;
			if (jToken10 != null)
			{
				num3 = jToken10.Value<double>();
			}
			else
			{
				JToken? jToken11 = jToken2["width"];
				num3 = ((jToken11 == null) ? 0.0 : jToken11.Value<double>());
			}
			dimB = num3;
			JToken? jToken12 = jToken2["h"];
			double num4;
			if (jToken12 != null)
			{
				num4 = jToken12.Value<double>();
			}
			else
			{
				JToken? jToken13 = jToken2["length"];
				num4 = ((jToken13 == null) ? 0.0 : jToken13.Value<double>());
			}
			dimH = num4;
			JToken? jToken14 = jToken2["thickness"];
			thickness = ((jToken14 == null) ? 0.0 : jToken14.Value<double>());
			JToken? jToken15 = jToken2["source_type"];
			if (jToken15 != null)
			{
				obj4 = jToken15.Value<string>();
				if (obj4 != null)
				{
					goto IL_0269;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = S3uPJR6ZjP1;
			goto IL_0269;
		}
	}

	private void zGTLcqvslCe(JObject jobject_0)
	{
		if (jobject_0 == null)
		{
			return;
		}
		foreach (CategoryFamilyMapping categoryMappingGroup in CategoryMappingGroups)
		{
			categoryMappingGroup.MappingItems.Clear();
			string text = categoryMappingGroup.CategoryName.ToLower();
			if (text == "piles")
			{
				text = "foundations";
			}
			if (!(jobject_0[text] is JArray jArray))
			{
				continue;
			}
			List<string> list = i8wLc5jk38T(categoryMappingGroup.CategoryName);
			List<string> list2 = LJVLc8sVWsb();
			foreach (JToken item in jArray)
			{
				JToken? jToken = item["is_slab"];
				int num;
				if (jToken != null && jToken.Value<bool>())
				{
					num = 1;
				}
				else
				{
					JToken? jToken2 = item["class_name"];
					num = ((((jToken2 != null) ? jToken2.Value<string>() : null) == "FloorType") ? 1 : 0);
				}
				bool flag = (byte)num != 0;
				if ((categoryMappingGroup.CategoryName == "Foundations" && !flag) || ((categoryMappingGroup.CategoryName == "Piles") & flag))
				{
					continue;
				}
				string rMcPJbVs6J0 = "";
				object obj;
				if (categoryMappingGroup.CategoryName == "Foundations" || categoryMappingGroup.CategoryName == "Piles")
				{
					JToken? jToken3 = item["source_type"];
					if (jToken3 != null)
					{
						obj = jToken3.Value<string>();
						if (obj != null)
						{
							goto IL_011a;
						}
					}
					else
					{
						obj = null;
					}
					JToken? jToken4 = item["source_family"];
					if (jToken4 != null)
					{
						obj = jToken4.Value<string>();
						if (obj != null)
						{
							goto IL_011a;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_011a;
				}
				JToken? jToken5 = item["source_family"];
				object obj2;
				if (jToken5 != null)
				{
					obj2 = jToken5.Value<string>();
					if (obj2 != null)
					{
						goto IL_01f1;
					}
				}
				else
				{
					obj2 = null;
				}
				JToken? jToken6 = item["source_type"];
				if (jToken6 != null)
				{
					obj2 = jToken6.Value<string>();
					if (obj2 != null)
					{
						goto IL_01f1;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "";
				goto IL_01f1;
				IL_01f1:
				rMcPJbVs6J0 = (string)obj2;
				goto IL_011f;
				IL_011a:
				rMcPJbVs6J0 = (string)obj;
				goto IL_011f;
				IL_011f:
				if (!string.IsNullOrEmpty(rMcPJbVs6J0) && !categoryMappingGroup.MappingItems.Any((FamilyMappingItem x) => x.SourceFamily == rMcPJbVs6J0))
				{
					List<string> list3 = ((categoryMappingGroup.CategoryName == "Foundations") ? list2 : list);
					string destFamily = list3.FirstOrDefault((string f) => f.Equals(rMcPJbVs6J0, StringComparison.OrdinalIgnoreCase)) ?? list3.FirstOrDefault();
					categoryMappingGroup.MappingItems.Add(new FamilyMappingItem
					{
						SourceFamily = rMcPJbVs6J0,
						DestFamily = destFamily,
						AvailableFamilies = list3
					});
				}
			}
		}
	}

	private void zSALcgFTBKP(object object_1)
	{
		if (IsExportSelected)
		{
			if (!string.IsNullOrEmpty(JsonFilePath))
			{
				StatusMessage = "Đang xuất...";
				List<string> iXwPJBJKHrA = new List<string>();
				if (SelectColumns)
				{
					iXwPJBJKHrA.Add("Columns");
				}
				if (SelectBeams)
				{
					iXwPJBJKHrA.Add("Beams");
				}
				if (SelectFloors)
				{
					iXwPJBJKHrA.Add("Floors");
				}
				if (SelectWalls)
				{
					iXwPJBJKHrA.Add("Walls");
				}
				if (SelectFoundations)
				{
					iXwPJBJKHrA.Add("Foundations");
				}
				nsYLcYh3oXL.Action = () =>
				{
					try
					{
						ModelJsonImporter.hhqLcniDMn3(gelLcAuVU0B, JsonFilePath, iXwPJBJKHrA, Scope, (string string_4) =>
						{
							StatusMessage = string_4;
							LogContent = LogContent + string_4 + "\n";
						});
						StatusMessage = "Xuất dữ liệu thành công!";
					}
					catch (Exception ex)
					{
						StatusMessage = "Có lỗi xảy ra khi xuất.";
						LogContent = LogContent + "Lỗi: " + ex.Message + "\n";
					}
				};
				MsbLcddrf0T.Raise();
			}
			else
			{
				StatusMessage = "Vui lòng chọn đường dẫn tệp JSON đầu ra.";
			}
			return;
		}
		if (!File.Exists(JsonFilePath))
		{
			StatusMessage = "Vui lòng chọn tệp JSON đầu vào hợp lệ.";
			return;
		}
		StatusMessage = "Đang tái dựng hình...";
		JObject mapping = new JObject();
		foreach (CategoryFamilyMapping categoryMappingGroup in CategoryMappingGroups)
		{
			JObject jObject = new JObject();
			foreach (FamilyMappingItem mappingItem in categoryMappingGroup.MappingItems)
			{
				jObject[mappingItem.SourceFamily] = mappingItem.DestFamily;
			}
			mapping[categoryMappingGroup.CategoryName] = jObject;
		}
		nsYLcYh3oXL.Action = () =>
		{
			try
			{
				ModelJsonImporter.GlWLcsmYTex(gelLcAuVU0B, JsonFilePath, mapping, AutoJoin, ColorOverride, CopyParams, (string string_4) =>
				{
					StatusMessage = string_4;
					LogContent = LogContent + string_4 + "\n";
				});
				StatusMessage = "Rebuild hoàn tất!";
			}
			catch (Exception ex)
			{
				StatusMessage = "Có lỗi xảy ra khi Rebuild.";
				LogContent = LogContent + "Lỗi: " + ex.Message + "\n";
			}
		};
		MsbLcddrf0T.Raise();
	}

	private void QpZLcahJJsx(object object_1)
	{
		StatusMessage = "Đã lưu thiết lập ánh xạ Family.";
	}

	private void X5HLcKX5MIb(object object_1)
	{
		foreach (DowngradeElementItem item in ColumnsPreview)
		{
			item.IsSelected = true;
		}
		foreach (DowngradeElementItem item2 in BeamsPreview)
		{
			item2.IsSelected = true;
		}
		foreach (DowngradeElementItem item3 in FloorsPreview)
		{
			item3.IsSelected = true;
		}
		foreach (DowngradeElementItem item4 in WallsPreview)
		{
			item4.IsSelected = true;
		}
		foreach (DowngradeElementItem item5 in FoundationsPreview)
		{
			item5.IsSelected = true;
		}
		foreach (DowngradeElementItem item6 in PilesPreview)
		{
			item6.IsSelected = true;
		}
	}

	private void bovLcEq2f02(object object_1)
	{
		foreach (DowngradeElementItem item in ColumnsPreview)
		{
			item.IsSelected = false;
		}
		foreach (DowngradeElementItem item2 in BeamsPreview)
		{
			item2.IsSelected = false;
		}
		foreach (DowngradeElementItem item3 in FloorsPreview)
		{
			item3.IsSelected = false;
		}
		foreach (DowngradeElementItem item4 in WallsPreview)
		{
			item4.IsSelected = false;
		}
		foreach (DowngradeElementItem item5 in FoundationsPreview)
		{
			item5.IsSelected = false;
		}
		foreach (DowngradeElementItem item6 in PilesPreview)
		{
			item6.IsSelected = false;
		}
	}

	private void RnqLc4aJ1Pn(object object_1)
	{
		if (object_1 is Window window)
		{
			window.Close();
		}
	}

	[CompilerGenerated]
	private void MEwLco1717H(string string_4)
	{
		StatusMessage = string_4;
		LogContent = LogContent + string_4 + "\n";
	}

	[CompilerGenerated]
	private void L1GLckJ7B62(string string_4)
	{
		StatusMessage = string_4;
		LogContent = LogContent + string_4 + "\n";
	}

	internal static bool po9U3uwIw5WGWWjUe6yV()
	{
		return uGsfjZwIhOaxF5iSKXZ4 == null;
	}
}
