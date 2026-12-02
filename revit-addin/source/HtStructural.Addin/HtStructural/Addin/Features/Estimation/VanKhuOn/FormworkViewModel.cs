using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Estimation.VanKhuOn;

using Parameter = Autodesk.Revit.DB.Parameter;

public class FormworkViewModel : INotifyPropertyChanged
{
	private readonly UIApplication yZXssd28OUa;

	private readonly FormworkHandler hHnsspychyJ;

	private readonly ExternalEvent tt2sst0QCgY;

	private string R4Sssz0M9SY = "Selection";

	private bool XQpsHVkBrDr = true;

	private bool KjKsHnVeMo9 = true;

	private bool jLCsHsbC5ph = true;

	private bool rfdsHHZnCJd = true;

	private bool zw0sHUFhcsO = true;

	private bool H4xsHLRArwy = true;

	private bool L5nsHCHZWtY = true;

	private bool RFMsHiNsFNp = true;

	private bool RavsHeRYCp6 = true;

	private int y6VsHlhiGXe = 30;

	private double maRsHMs79HE = 15.0;

	private double tl0sH9ZqQUD = 30.0;

	private int AexsHx91iy2 = 3;

	private string ksSsHmuD0SV = "";

	private ObservableCollection<FormworkResult> qRmsHjrxW5r = new ObservableCollection<FormworkResult>();

	private ObservableCollection<FormworkCategoryGroup> zBFsHNyaBVp = new ObservableCollection<FormworkCategoryGroup>();

	private double LXPsHcWSBV7;

	private double H7GsHTtuhRq;

	private double zdCsH3I2XTV;

	private string AW8sHZ61eup = "Sẵn sàng (Nhấp đúp chuột vào hàng để Zoom cấu kiện trong Revit)";

	private string fmIsHPwEva3;

	private FormworkCategoryGroup AZ4sHRpf6Bh;

	[CompilerGenerated]
	private readonly ObservableCollection<FormworkColorItem> F7tsHJDWDev = new ObservableCollection<FormworkColorItem>();

	[CompilerGenerated]
	private readonly ICommand GUPsHDco9kj;

	[CompilerGenerated]
	private readonly ICommand LbjsHbMut3V;

	[CompilerGenerated]
	private readonly ICommand jH8sHvExFiv;

	[CompilerGenerated]
	private readonly ICommand hkfsHBTSo17;

	[CompilerGenerated]
	private readonly ICommand U89sHGOboXy;

	[CompilerGenerated]
	private readonly ICommand V19sHhFBJNk;

	[CompilerGenerated]
	private readonly ICommand acqsHworx9x;

	[CompilerGenerated]
	private readonly ICommand B9BsHQEy5NJ;

	[CompilerGenerated]
	private readonly ICommand kFdsH6t93YW;

	[CompilerGenerated]
	private readonly ICommand EggsHruHVRR;

	internal static object wOxoT1wHCbPnLUpkdiYc;

	public string ScanMode
	{
		get
		{
			return R4Sssz0M9SY;
		}
		set
		{
			R4Sssz0M9SY = value;
			OnPropertyChanged("ScanMode");
			OnPropertyChanged("IsSelectionMode");
			OnPropertyChanged("IsActiveViewMode");
			OnPropertyChanged("IsEntireProjectMode");
		}
	}

	public bool IsSelectionMode
	{
		get
		{
			return R4Sssz0M9SY == "Selection";
		}
		set
		{
			if (value)
			{
				ScanMode = "Selection";
			}
		}
	}

	public bool IsActiveViewMode
	{
		get
		{
			return R4Sssz0M9SY == "ActiveView";
		}
		set
		{
			if (value)
			{
				ScanMode = "ActiveView";
			}
		}
	}

	public bool IsEntireProjectMode
	{
		get
		{
			return R4Sssz0M9SY == "EntireProject";
		}
		set
		{
			if (value)
			{
				ScanMode = "EntireProject";
			}
		}
	}

	public bool ScanFooting
	{
		get
		{
			return XQpsHVkBrDr;
		}
		set
		{
			XQpsHVkBrDr = value;
			OnPropertyChanged("ScanFooting");
		}
	}

	public bool ScanColumn
	{
		get
		{
			return KjKsHnVeMo9;
		}
		set
		{
			KjKsHnVeMo9 = value;
			OnPropertyChanged("ScanColumn");
		}
	}

	public bool ScanWall
	{
		get
		{
			return jLCsHsbC5ph;
		}
		set
		{
			jLCsHsbC5ph = value;
			OnPropertyChanged("ScanWall");
		}
	}

	public bool ScanBeam
	{
		get
		{
			return rfdsHHZnCJd;
		}
		set
		{
			rfdsHHZnCJd = value;
			OnPropertyChanged("ScanBeam");
		}
	}

	public bool ScanFloor
	{
		get
		{
			return zw0sHUFhcsO;
		}
		set
		{
			zw0sHUFhcsO = value;
			OnPropertyChanged("ScanFloor");
		}
	}

	public bool ScanStair
	{
		get
		{
			return H4xsHLRArwy;
		}
		set
		{
			H4xsHLRArwy = value;
			OnPropertyChanged("ScanStair");
		}
	}

	public bool ScanGeneric
	{
		get
		{
			return L5nsHCHZWtY;
		}
		set
		{
			L5nsHCHZWtY = value;
			OnPropertyChanged("ScanGeneric");
		}
	}

	public bool Create3DVisual
	{
		get
		{
			return RFMsHiNsFNp;
		}
		set
		{
			RFMsHiNsFNp = value;
			OnPropertyChanged("Create3DVisual");
		}
	}

	public bool ColorizeByFormworkType
	{
		get
		{
			return RavsHeRYCp6;
		}
		set
		{
			RavsHeRYCp6 = value;
			OnPropertyChanged("ColorizeByFormworkType");
		}
	}

	public int FormworkTransparency
	{
		get
		{
			return y6VsHlhiGXe;
		}
		set
		{
			int num = value;
			if (num < 0)
			{
				num = 0;
			}
			if (num > 100)
			{
				num = 100;
			}
			y6VsHlhiGXe = num;
			OnPropertyChanged("FormworkTransparency");
		}
	}

	public string SearchText
	{
		get
		{
			return ksSsHmuD0SV;
		}
		set
		{
			ksSsHmuD0SV = value;
			OnPropertyChanged("SearchText");
			foreach (FormworkCategoryGroup groupedResult in GroupedResults)
			{
				groupedResult.LZHsHfG6URQ(value);
			}
			lJ0ss46XtEk();
		}
	}

	public double FormworkThicknessMm
	{
		get
		{
			return maRsHMs79HE;
		}
		set
		{
			maRsHMs79HE = value;
			OnPropertyChanged("FormworkThicknessMm");
		}
	}

	public double ContactToleranceMm
	{
		get
		{
			return tl0sH9ZqQUD;
		}
		set
		{
			tl0sH9ZqQUD = value;
			OnPropertyChanged("ContactToleranceMm");
		}
	}

	public int RoundingPlaces
	{
		get
		{
			return AexsHx91iy2;
		}
		set
		{
			int num = value;
			if (num < 0)
			{
				num = 0;
			}
			if (num > 15)
			{
				num = 15;
			}
			AexsHx91iy2 = num;
			OnPropertyChanged("RoundingPlaces");
		}
	}

	public ObservableCollection<FormworkResult> Results
	{
		get
		{
			return qRmsHjrxW5r;
		}
		set
		{
			qRmsHjrxW5r = value;
			OnPropertyChanged("Results");
		}
	}

	public ObservableCollection<FormworkCategoryGroup> GroupedResults
	{
		get
		{
			return zBFsHNyaBVp;
		}
		set
		{
			zBFsHNyaBVp = value;
			OnPropertyChanged("GroupedResults");
		}
	}

	public FormworkCategoryGroup SelectedCategoryGroup
	{
		get
		{
			return AZ4sHRpf6Bh;
		}
		set
		{
			if (AZ4sHRpf6Bh != value)
			{
				AZ4sHRpf6Bh = value;
				OnPropertyChanged("SelectedCategoryGroup");
				lJ0ss46XtEk();
			}
		}
	}

	public double TotalBottomArea
	{
		get
		{
			return LXPsHcWSBV7;
		}
		set
		{
			LXPsHcWSBV7 = value;
			OnPropertyChanged("TotalBottomArea");
		}
	}

	public double TotalSideArea
	{
		get
		{
			return H7GsHTtuhRq;
		}
		set
		{
			H7GsHTtuhRq = value;
			OnPropertyChanged("TotalSideArea");
		}
	}

	public double TotalArea
	{
		get
		{
			return zdCsH3I2XTV;
		}
		set
		{
			zdCsH3I2XTV = value;
			OnPropertyChanged("TotalArea");
		}
	}

	public int TotalCount => Results?.Count ?? 0;

	public double ActiveBottomArea
	{
		get
		{
			if (AZ4sHRpf6Bh == null)
			{
				return TotalBottomArea;
			}
			return AZ4sHRpf6Bh.FilteredBottomArea;
		}
	}

	public double ActiveSideArea
	{
		get
		{
			if (AZ4sHRpf6Bh == null)
			{
				return TotalSideArea;
			}
			return AZ4sHRpf6Bh.FilteredSideArea;
		}
	}

	public double ActiveTotalArea
	{
		get
		{
			if (AZ4sHRpf6Bh != null)
			{
				return AZ4sHRpf6Bh.FilteredTotalArea;
			}
			return TotalArea;
		}
	}

	public int ActiveCount
	{
		get
		{
			if (AZ4sHRpf6Bh == null)
			{
				return TotalCount;
			}
			return AZ4sHRpf6Bh.FilteredCount;
		}
	}

	public string ActiveGroupName
	{
		get
		{
			if (AZ4sHRpf6Bh != null)
			{
				return AZ4sHRpf6Bh.CategoryDisplayName;
			}
			return "Tất cả";
		}
	}

	public ObservableCollection<FormworkColorItem> ColorSettings
	{
		[CompilerGenerated]
		get
		{
			return F7tsHJDWDev;
		}
	}

	public string StatusText
	{
		get
		{
			return AW8sHZ61eup;
		}
		set
		{
			AW8sHZ61eup = value;
			OnPropertyChanged("StatusText");
		}
	}

	public ICommand CalculateCommand
	{
		[CompilerGenerated]
		get
		{
			return GUPsHDco9kj;
		}
	}

	public ICommand ApplyParametersCommand
	{
		[CompilerGenerated]
		get
		{
			return LbjsHbMut3V;
		}
	}

	public ICommand DeleteVisualsCommand
	{
		[CompilerGenerated]
		get
		{
			return jH8sHvExFiv;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return hkfsHBTSo17;
		}
	}

	public ICommand SelectAllCategoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return U89sHGOboXy;
		}
	}

	public ICommand UnselectAllCategoriesCommand
	{
		[CompilerGenerated]
		get
		{
			return V19sHhFBJNk;
		}
	}

	public ICommand ReapplyColorsCommand
	{
		[CompilerGenerated]
		get
		{
			return acqsHworx9x;
		}
	}

	public ICommand SelectElementInRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return B9BsHQEy5NJ;
		}
	}

	public ICommand PickColorCommand
	{
		[CompilerGenerated]
		get
		{
			return kFdsH6t93YW;
		}
	}

	public ICommand ResetDefaultColorsCommand
	{
		[CompilerGenerated]
		get
		{
			return EggsHruHVRR;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public FormworkViewModel(UIApplication uiapplication_1, FormworkHandler formworkHandler_0, ExternalEvent externalEvent_1)
	{
		yZXssd28OUa = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		hHnsspychyJ = formworkHandler_0 ?? throw new ArgumentNullException("handler");
		tt2sst0QCgY = externalEvent_1 ?? throw new ArgumentNullException("externalEvent");
		GUPsHDco9kj = new RelayCommand(ho4ssyM70nN);
		LbjsHbMut3V = new RelayCommand(fd9ssW5a88e, MqEssSIPf43);
		jH8sHvExFiv = new RelayCommand(DLrss8iILAF);
		hkfsHBTSo17 = new RelayCommand(z58ssuuTHrj, GNjss5nEncg);
		acqsHworx9x = new RelayCommand(nLsss7WNGZ8);
		B9BsHQEy5NJ = new RelayCommand(AnMssOivRuo);
		kFdsH6t93YW = new RelayCommand(uirssK0khrB);
		EggsHruHVRR = new RelayCommand(rUTssE7y2Wh);
		U89sHGOboXy = new RelayCommand((object object_1) =>
		{
			ScanFooting = true;
			ScanColumn = true;
			ScanWall = true;
			ScanBeam = true;
			ScanFloor = true;
			ScanStair = true;
			ScanGeneric = true;
		});
		V19sHhFBJNk = new RelayCommand((object object_1) =>
		{
			ScanFooting = false;
			ScanColumn = false;
			ScanWall = false;
			ScanBeam = false;
			ScanFloor = false;
			ScanStair = false;
			ScanGeneric = false;
		});
		AUvssg2pCWA();
		FormworkCategoryGroup formworkCategoryGroup2 = new FormworkCategoryGroup
		{
			CategoryName = "All",
			CategoryDisplayName = "Tất cả",
			ColorHex = "#147D87"
		};
		formworkCategoryGroup2.LCysH2JNR7e();
		GroupedResults.Add(formworkCategoryGroup2);
		SelectedCategoryGroup = formworkCategoryGroup2;
		lJ0ss46XtEk();
	}

	private void ho4ssyM70nN(object object_1)
	{
		LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "HtStructural_Logs"), $"FormworkCalc_{DateTime.Now:yyyyMMdd_HHmmss}.log");
		LogHelper.Log("[FormworkViewModel] ===== BAT DAU TINH TOAN VAN KHUON =====");
		fmIsHPwEva3 = LogHelper.SFNndHM4qyH();
		StatusText = "Dang quet va tinh toan...";
		Results.Clear();
		GroupedResults.Clear();
		string bo13HsevMBk = ScanMode;
		List<BuiltInCategory> Hsb3HHpb5oI = new List<BuiltInCategory>();
		if (ScanFooting)
		{
			Hsb3HHpb5oI.Add(BuiltInCategory.OST_StructuralFoundation);
		}
		if (ScanColumn)
		{
			Hsb3HHpb5oI.Add(BuiltInCategory.OST_StructuralColumns);
		}
		if (ScanWall)
		{
			Hsb3HHpb5oI.Add(BuiltInCategory.OST_Walls);
		}
		if (ScanBeam)
		{
			Hsb3HHpb5oI.Add(BuiltInCategory.OST_StructuralFraming);
		}
		if (ScanFloor)
		{
			Hsb3HHpb5oI.Add(BuiltInCategory.OST_Floors);
		}
		if (ScanStair)
		{
			Hsb3HHpb5oI.Add(BuiltInCategory.OST_Stairs);
		}
		if (ScanGeneric)
		{
			Hsb3HHpb5oI.Add(BuiltInCategory.OST_GenericModel);
		}
		bool evS3HL6LPq6 = Create3DVisual;
		double mi03HeGTFpq = FormworkThicknessMm;
		double kY63HCMoq3O = ContactToleranceMm;
		int kZo3HiLTaLv = RoundingPlaces;
		hHnsspychyJ.P9SsHkLMfOT((UIApplication uiApp) =>
		{
			Document document = uiApp.ActiveUIDocument?.Document;
			if (document != null)
			{
				List<Element> list = new List<Element>();
				if (!(bo13HsevMBk == "Selection"))
				{
					FilteredElementCollector filteredElementCollector = ((bo13HsevMBk == "ActiveView") ? new FilteredElementCollector(document, document.ActiveView.Id) : new FilteredElementCollector(document));
					ElementMulticategoryFilter filter = new ElementMulticategoryFilter(Hsb3HHpb5oI);
					IList<Element> collection = filteredElementCollector.WherePasses(filter).WhereElementIsNotElementType().ToElements();
					list.AddRange(collection);
				}
				else
				{
					foreach (ElementId elementId in uiApp.ActiveUIDocument.Selection.GetElementIds())
					{
						Element element = document.GetElement(elementId);
						if (element != null && element.Category != null)
						{
							BuiltInCategory builtInCategory = BuiltInCategory.INVALID;
							builtInCategory = (BuiltInCategory)element.Category.Id.bqynAg4Pog4();
							if (Hsb3HHpb5oI.Contains(builtInCategory))
							{
								list.Add(element);
							}
						}
					}
				}
				LogHelper.Log($"[FormworkViewModel] Tim thay {list.Count} cau kien de quet (ScanMode={bo13HsevMBk})");
				if (list.Count == 0)
				{
					Dispatcher.CurrentDispatcher.Invoke((Action)(() =>
					{
						StatusText = "Khong tim thay cau kien phu hop de quet.";
						TotalBottomArea = 0.0;
						TotalSideArea = 0.0;
						TotalArea = 0.0;
					}));
				}
				else
				{
					List<FormworkResult> n3n3H963G2x = new List<FormworkResult>();
					DqMssaqbU2q();
					using (TransactionGroup transactionGroup = new TransactionGroup(document, "HT Formwork Calculation"))
					{
						transactionGroup.Start();
						using (Transaction transaction = new Transaction(document, "HT Formwork Visualizing"))
						{
							transaction.Start();
							if (evS3HL6LPq6)
							{
								Autodesk.Revit.DB.View activeView = document.ActiveView;
								if (activeView != null)
								{
									try
									{
										Category category = document.Settings.Categories.get_Item(BuiltInCategory.OST_SpecialityEquipment);
										if (category != null && !activeView.IsTemplate && activeView.GetCategoryHidden(category.Id))
										{
											activeView.SetCategoryHidden(category.Id, hide: false);
										}
									}
									catch
									{
									}
								}
							}
							int num = 0;
							foreach (Element item in list)
							{
								num++;
								LogHelper.Log($"[FormworkViewModel] --- Cau kien {num}/{list.Count} Id={item.Id} Category={item.Category?.Name} truoc CalculateFormwork ---");
								FormworkResult formworkResult = FormworkCalculator.i4jssjO6SQM(document, item, kY63HCMoq3O, kZo3HiLTaLv);
								LogHelper.Log($"[FormworkViewModel] Cau kien {num}/{list.Count} Id={item.Id} sau CalculateFormwork - OK (Total={formworkResult?.TotalArea})");
								if (formworkResult != null)
								{
									n3n3H963G2x.Add(formworkResult);
									if (evS3HL6LPq6)
									{
										BuiltInCategory builtInCategory_ = BuiltInCategory.INVALID;
										if (item.Category != null)
										{
											builtInCategory_ = (BuiltInCategory)item.Category.Id.bqynAg4Pog4();
										}
										LogHelper.Log($"[FormworkViewModel] Cau kien {num}/{list.Count} Id={item.Id} truoc CreateFormworkModel (3D Visual)");
										FormworkVisualizer.fOHsshD4bTX(document, formworkResult, mi03HeGTFpq, builtInCategory_, document.ActiveView, ColorizeByFormworkType, FormworkTransparency);
										LogHelper.Log($"[FormworkViewModel] Cau kien {num}/{list.Count} Id={item.Id} sau CreateFormworkModel - OK");
									}
								}
							}
							LogHelper.Log("[FormworkViewModel] Tat ca cau kien da tinh xong, truoc t.Commit()");
							transaction.Commit();
							LogHelper.Log("[FormworkViewModel] sau t.Commit() - OK");
						}
						LogHelper.Log("[FormworkViewModel] truoc tg.Assimilate()");
						transactionGroup.Assimilate();
						LogHelper.Log("[FormworkViewModel] sau tg.Assimilate() - OK");
					}
					LogHelper.Log("[FormworkViewModel] truoc vong lap Dispose geometry cua tat ca ket qua");
					foreach (FormworkResult item2 in n3n3H963G2x)
					{
						foreach (GeometryObject bottomGeometry in item2.BottomGeometries)
						{
							((IDisposable)bottomGeometry)?.Dispose();
						}
						foreach (GeometryObject sideGeometry in item2.SideGeometries)
						{
							((IDisposable)sideGeometry)?.Dispose();
						}
						item2.BottomGeometries.Clear();
						item2.SideGeometries.Clear();
					}
					LogHelper.Log($"[FormworkViewModel] sau Dispose geometry - OK. Tong {n3n3H963G2x.Count} ket qua, truoc Dispatcher.Invoke nap vao UI");
					Dispatcher.CurrentDispatcher.Invoke((Action)(() =>
					{
						GroupedResults.Clear();
						FormworkCategoryGroup formworkCategoryGroup2 = new FormworkCategoryGroup
						{
							CategoryName = "All",
							CategoryDisplayName = "Tất cả",
							ColorHex = "#147D87",
							RoundingPlaces = kZo3HiLTaLv
						};
						foreach (FormworkResult item3 in n3n3H963G2x)
						{
							formworkCategoryGroup2.Results.Add(item3);
							Results.Add(item3);
						}
						formworkCategoryGroup2.LCysH2JNR7e();
						formworkCategoryGroup2.y1rsHygP0mX();
						GroupedResults.Add(formworkCategoryGroup2);
						foreach (IGrouping<string, FormworkResult> item4 in from r in n3n3H963G2x
							group r by string.IsNullOrEmpty(r.CategoryNameVi) ? r.CategoryName : r.CategoryNameVi into g
							orderby g.Key
							select g)
						{
							string colorHex = rL5ssqSV5B8(item4.Key);
							FormworkCategoryGroup formworkCategoryGroup3 = new FormworkCategoryGroup
							{
								CategoryName = item4.Key,
								CategoryDisplayName = item4.Key,
								ColorHex = colorHex,
								RoundingPlaces = kZo3HiLTaLv
							};
							foreach (FormworkResult item5 in item4)
							{
								formworkCategoryGroup3.Results.Add(item5);
							}
							formworkCategoryGroup3.LCysH2JNR7e();
							formworkCategoryGroup3.y1rsHygP0mX();
							GroupedResults.Add(formworkCategoryGroup3);
						}
						TotalBottomArea = JLQss1nZvwv(Results.Sum((FormworkResult r) => r.BottomArea), kZo3HiLTaLv);
						TotalSideArea = JLQss1nZvwv(Results.Sum((FormworkResult r) => r.SideArea), kZo3HiLTaLv);
						TotalArea = JLQss1nZvwv(Results.Sum((FormworkResult r) => r.TotalArea), kZo3HiLTaLv);
						SelectedCategoryGroup = GroupedResults.FirstOrDefault();
						lJ0ss46XtEk();
						StatusText = $"Đã tính toán hoàn tất cho {Results.Count} cấu kiện. Log: {fmIsHPwEva3}";
					}));
					LogHelper.Log("[FormworkViewModel] sau Dispatcher.Invoke nap UI - OK. ===== KET THUC TINH TOAN =====");
				}
			}
		});
		tt2sst0QCgY.Raise();
	}

	private bool MqEssSIPf43(object object_1)
	{
		return Results.Count > 0;
	}

	private void fd9ssW5a88e(object object_1)
	{
		StatusText = "Dang ghi Parameter vao Revit...";
		hHnsspychyJ.P9SsHkLMfOT((UIApplication uiapplication_1) =>
		{
			Document document = uiapplication_1.ActiveUIDocument?.Document;
			if (document == null)
			{
				return;
			}
			using Transaction transaction = new Transaction(document, "HT Assign Formwork Parameters");
			transaction.Start();
			List<BuiltInCategory> list = new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_Floors,
				BuiltInCategory.OST_Walls,
				BuiltInCategory.OST_StructuralFoundation,
				BuiltInCategory.OST_Stairs,
				BuiltInCategory.OST_GenericModel,
				BuiltInCategory.OST_SpecialityEquipment
			};
			ForgeTypeId area = SpecTypeId.Area;
			ForgeTypeId text = SpecTypeId.String.Text;
			IEnumerable<BuiltInCategory> ienumerable_ = list;
			SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Total_Area", ienumerable_, area);
			SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Bottom_Area", ienumerable_, area);
			SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Side_Area", ienumerable_, area);
			SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Description", ienumerable_, text);
			SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Host_Name", ienumerable_, text);
			SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Host_Id", ienumerable_, text);
			SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Type", ienumerable_, text);
			int Qpv3Hj1TC8O = 0;
			foreach (FormworkResult result in Results)
			{
				Element element = document.GetElement(result.ElementId);
				if (element != null)
				{
					Parameter parameter = element.LookupParameter("HT_Formwork_Total_Area");
					Parameter parameter2 = element.LookupParameter("HT_Formwork_Bottom_Area");
					Parameter parameter3 = element.LookupParameter("HT_Formwork_Side_Area");
					Parameter parameter4 = element.LookupParameter("HT_Formwork_Description");
					Parameter parameter5 = element.LookupParameter("HT_Formwork_Host_Name");
					Parameter parameter6 = element.LookupParameter("HT_Formwork_Host_Id");
					Parameter parameter7 = element.LookupParameter("HT_Formwork_Type");
					double value = result.TotalArea / 0.09290304;
					double value2 = result.BottomArea / 0.09290304;
					double value3 = result.SideArea / 0.09290304;
					if (parameter != null && !parameter.IsReadOnly)
					{
						parameter.Set(value);
					}
					if (parameter2 != null && !parameter2.IsReadOnly)
					{
						parameter2.Set(value2);
					}
					if (parameter3 != null && !parameter3.IsReadOnly)
					{
						parameter3.Set(value3);
					}
					if (parameter4 != null && !parameter4.IsReadOnly)
					{
						parameter4.Set(result.Description);
					}
					if (parameter5 != null && !parameter5.IsReadOnly)
					{
						parameter5.Set(result.Name);
					}
					if (parameter6 != null && !parameter6.IsReadOnly)
					{
						parameter6.Set(result.ElementIdString);
					}
					if (parameter7 != null && !parameter7.IsReadOnly)
					{
						parameter7.Set(result.CategoryNameVi ?? result.CategoryName);
					}
					foreach (DirectShape item in FormworkVisualizer.JGJssrwAtlQ(document, result.ElementId))
					{
						Parameter parameter8 = item.LookupParameter("HT_Formwork_Total_Area");
						Parameter parameter9 = item.LookupParameter("HT_Formwork_Bottom_Area");
						Parameter parameter10 = item.LookupParameter("HT_Formwork_Side_Area");
						Parameter parameter11 = item.LookupParameter("HT_Formwork_Description");
						Parameter parameter12 = item.LookupParameter("HT_Formwork_Host_Name");
						Parameter parameter13 = item.LookupParameter("HT_Formwork_Host_Id");
						Parameter parameter14 = item.LookupParameter("HT_Formwork_Type");
						if (parameter12 != null && !parameter12.IsReadOnly)
						{
							parameter12.Set(result.Name);
						}
						if (parameter13 != null && !parameter13.IsReadOnly)
						{
							parameter13.Set(result.ElementIdString);
						}
						bool flag;
						if (flag = item.Name != null && (item.Name.Contains("Day") || item.Name.Contains("Bottom")))
						{
							if (parameter8 != null && !parameter8.IsReadOnly)
							{
								parameter8.Set(value2);
							}
							if (parameter9 != null && !parameter9.IsReadOnly)
							{
								parameter9.Set(value2);
							}
							if (parameter10 != null && !parameter10.IsReadOnly)
							{
								parameter10.Set(0.0);
							}
							if (parameter14 != null && !parameter14.IsReadOnly)
							{
								parameter14.Set("Ván khuôn đáy");
							}
						}
						else
						{
							if (parameter8 != null && !parameter8.IsReadOnly)
							{
								parameter8.Set(value3);
							}
							if (parameter9 != null && !parameter9.IsReadOnly)
							{
								parameter9.Set(0.0);
							}
							if (parameter10 != null && !parameter10.IsReadOnly)
							{
								parameter10.Set(value3);
							}
							if (parameter14 != null && !parameter14.IsReadOnly)
							{
								parameter14.Set("Ván khuôn thành");
							}
						}
						if (parameter11 != null && !parameter11.IsReadOnly)
						{
							parameter11.Set(result.Description);
						}
						Parameter parameter15 = ((Element)item).get_Parameter(BuiltInParameter.DOOR_NUMBER);
						if (parameter15 != null && !parameter15.IsReadOnly)
						{
							parameter15.Set(result.HostMark ?? string.Empty);
						}
						Parameter parameter16 = ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						if (parameter16 != null && !parameter16.IsReadOnly)
						{
							parameter16.Set((!flag) ? "Ván khuôn thành" : "Ván khuôn đáy");
						}
					}
					Qpv3Hj1TC8O++;
				}
			}
			transaction.Commit();
			Dispatcher.CurrentDispatcher.Invoke((Action)(() =>
			{
				StatusText = $"Hoàn tất ghi parameters cho {Qpv3Hj1TC8O} cấu kiện.";
				System.Windows.MessageBox.Show($"Đã ghi thông số ván khuôn vào {Qpv3Hj1TC8O} cấu kiện trong Revit.", "Hoàn tất", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}));
		});
		tt2sst0QCgY.Raise();
	}

	private void DLrss8iILAF(object object_1)
	{
		StatusText = "Dang xoa mo hinh vÃ¡n khuÃ\u00b4n...";
		hHnsspychyJ.P9SsHkLMfOT((UIApplication uiapplication_1) =>
		{
			Document document = uiapplication_1.ActiveUIDocument?.Document;
			if (document == null)
			{
				return;
			}
			using Transaction transaction = new Transaction(document, "HT Delete Formwork Visuals");
			transaction.Start();
			FormworkVisualizer.axess6f2oF8(document);
			transaction.Commit();
			Dispatcher.CurrentDispatcher.Invoke((Action)(() =>
			{
				StatusText = "Da xoa toan bo mo hinh vÃ¡n khuÃ\u00b4n 3D.";
			}));
		});
		tt2sst0QCgY.Raise();
	}

	private bool GNjss5nEncg(object object_1)
	{
		return Results.Count > 0;
	}

	private void z58ssuuTHrj(object object_1)
	{
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
		{
			Title = "LÆ°u file BÃ¡o cÃ¡o Khá»‘i lÆ°á»£ng VÃ¡n khuÃ\u00b4n",
			Filter = "Excel Workbook (*.xlsx)|*.xlsx",
			FileName = "HT_BaoCao_VanKhuon.xlsx"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		StatusText = "Dang xuat bao cao Excel...";
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (typeFromProgID == null)
			{
				System.Windows.MessageBox.Show("Microsoft Excel chua duoc cai dat tren may tinh nay.", "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			val = Activator.CreateInstance(typeFromProgID);
			val.Visible = false;
			val.DisplayAlerts = false;
			val2 = val.Workbooks.Add();
			dynamic val3 = val2.Worksheets[1];
			val3.Name = "Bao Cao Van Khuon";
			string[] array = new string[8] { "STT", "ID Cau Kien", "Ten Cau Kien", "Phan Loai", "VK Day (m2)", "VK Thanh/Ben (m2)", "Tong VK (m2)", "Dien Giai Tinh Toan" };
			for (int i = 0; i < array.Length; i++)
			{
				val3.Cells[1, i + 1].Value2 = array[i];
			}
			int num = 2;
			foreach (FormworkResult result in Results)
			{
				val3.Cells[num, 1].Value2 = num - 1;
				val3.Cells[num, 2].Value2 = result.ElementId.ToString();
				val3.Cells[num, 3].Value2 = result.Name;
				val3.Cells[num, 4].Value2 = result.CategoryName;
				val3.Cells[num, 5].Value2 = result.BottomArea;
				val3.Cells[num, 6].Value2 = result.SideArea;
				val3.Cells[num, 7].Value2 = result.TotalArea;
				val3.Cells[num, 8].Value2 = result.Description;
				num++;
			}
			dynamic val4 = val3.Range[val3.Cells[1, 1], val3.Cells[num - 1, array.Length]];
			dynamic val5 = val3.Range[val3.Cells[1, 1], val3.Cells[1, array.Length]];
			val5.Font.Bold = true;
			val5.Interior.Color = 13882323;
			val4.Borders.LineStyle = 1;
			val4.Borders.Weight = 2;
			val4.Columns.AutoFit();
			val2.SaveAs(saveFileDialog.FileName);
			StatusText = "Xuat file Excel thanh cong!";
			System.Windows.MessageBox.Show("Da xuat bao cao khoi luong vÃ¡n khuÃ\u00b4n ra Excel thanh cong.", "Hoan tat", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			StatusText = "Xuat file Excel that bai!";
			System.Windows.MessageBox.Show("Loi khi xuat file Excel: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			if (val2 != null)
			{
				try
				{
					val2.Close(false);
					Marshal.FinalReleaseComObject(val2);
				}
				catch
				{
				}
			}
			if (val != null)
			{
				try
				{
					val.Quit();
					Marshal.FinalReleaseComObject(val);
				}
				catch
				{
				}
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
	}

	public static double JLQss1nZvwv(double double_5, int int_2)
	{
		if (double.IsNaN(double_5) || double.IsInfinity(double_5))
		{
			return 0.0;
		}
		return Math.Round(double_5, int_2);
	}

	private void nLsss7WNGZ8(object object_1)
	{
		StatusText = "Đang tô lại màu ván khuôn trên View 3D...";
		DqMssaqbU2q();
		int Yeg3HTP4rfh = FormworkTransparency;
		hHnsspychyJ.P9SsHkLMfOT((UIApplication uiApp) =>
		{
			Document document = uiApp.ActiveUIDocument?.Document;
			Autodesk.Revit.DB.View w2X3HP7NZ8E = document?.ActiveView;
			if (document == null || w2X3HP7NZ8E == null)
			{
				return;
			}
			using Transaction transaction = new Transaction(document, "HT Reapply Formwork Colors");
			transaction.Start();
			int r8c3HRg9v2I = FormworkVisualizer.zpEssXF0tyi(document, w2X3HP7NZ8E, Yeg3HTP4rfh);
			transaction.Commit();
			Dispatcher.CurrentDispatcher.Invoke((Action)(() =>
			{
				StatusText = $"Đã tô lại màu sắc cho {r8c3HRg9v2I} đối tượng ván khuôn trong View '{w2X3HP7NZ8E.Name}'.";
			}));
		});
		tt2sst0QCgY.Raise();
	}

	private void AnMssOivRuo(object object_1)
	{
		FormworkResult kkQ3HbZuf4a = object_1 as FormworkResult;
		if (kkQ3HbZuf4a == null || !(kkQ3HbZuf4a.ElementId != null) || !(kkQ3HbZuf4a.ElementId != ElementId.InvalidElementId))
		{
			return;
		}
		hHnsspychyJ.P9SsHkLMfOT((UIApplication uiApp) =>
		{
			UIDocument activeUIDocument = uiApp.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				try
				{
					activeUIDocument.Selection.SetElementIds(new List<ElementId> { kkQ3HbZuf4a.ElementId });
					activeUIDocument.ShowElements(kkQ3HbZuf4a.ElementId);
				}
				catch
				{
				}
			}
		});
		tt2sst0QCgY.Raise();
	}

	public static string rL5ssqSV5B8(string string_4)
	{
		if (string.IsNullOrEmpty(string_4))
		{
			return "#788291";
		}
		if (string_4.Contains("Foundation") || string_4.Contains("Móng"))
		{
			return "#00994C";
		}
		if (string_4.Contains("Column") || string_4.Contains("Cột"))
		{
			return "#FFCC00";
		}
		if (string_4.Contains("Wall") || string_4.Contains("Vách"))
		{
			return "#1E90FF";
		}
		if (string_4.Contains("Framing") || string_4.Contains("Dầm"))
		{
			return "#FF8C00";
		}
		if (!string_4.Contains("Floor") && !string_4.Contains("Sàn"))
		{
			if (string_4.Contains("Stair") || string_4.Contains("Thang"))
			{
				return "#994C00";
			}
			return "#788291";
		}
		return "#E61E82";
	}

	private void AUvssg2pCWA()
	{
		ColorSettings.Clear();
		ColorSettings.Add(new FormworkColorItem
		{
			Key = "HT_Formwork_Footing",
			DisplayNameVi = "Móng",
			DefaultColorHex = "#00994C",
			ColorHex = "#00994C"
		});
		ColorSettings.Add(new FormworkColorItem
		{
			Key = "HT_Formwork_Column",
			DisplayNameVi = "Cột",
			DefaultColorHex = "#FFCC00",
			ColorHex = "#FFCC00"
		});
		ColorSettings.Add(new FormworkColorItem
		{
			Key = "HT_Formwork_Wall",
			DisplayNameVi = "Vách",
			DefaultColorHex = "#1E90FF",
			ColorHex = "#1E90FF"
		});
		ColorSettings.Add(new FormworkColorItem
		{
			Key = "HT_Formwork_BeamBottom",
			DisplayNameVi = "Dầm (Đáy)",
			DefaultColorHex = "#B45A1E",
			ColorHex = "#B45A1E"
		});
		ColorSettings.Add(new FormworkColorItem
		{
			Key = "HT_Formwork_BeamSide",
			DisplayNameVi = "Dầm (Thành)",
			DefaultColorHex = "#FF8C00",
			ColorHex = "#FF8C00"
		});
		ColorSettings.Add(new FormworkColorItem
		{
			Key = "HT_Formwork_FloorBottom",
			DisplayNameVi = "Sàn (Đáy)",
			DefaultColorHex = "#E61E82",
			ColorHex = "#E61E82"
		});
		ColorSettings.Add(new FormworkColorItem
		{
			Key = "HT_Formwork_FloorSide",
			DisplayNameVi = "Sàn (Thành)",
			DefaultColorHex = "#DC2626",
			ColorHex = "#DC2626"
		});
		ColorSettings.Add(new FormworkColorItem
		{
			Key = "HT_Formwork_Stair",
			DisplayNameVi = "Cầu Thang",
			DefaultColorHex = "#994C00",
			ColorHex = "#994C00"
		});
		ColorSettings.Add(new FormworkColorItem
		{
			Key = "HT_Formwork_Generic",
			DisplayNameVi = "Generic Model",
			DefaultColorHex = "#788291",
			ColorHex = "#788291"
		});
		DqMssaqbU2q();
	}

	public void DqMssaqbU2q()
	{
		Dictionary<string, Autodesk.Revit.DB.Color> dictionary = new Dictionary<string, Autodesk.Revit.DB.Color>();
		foreach (FormworkColorItem colorSetting in ColorSettings)
		{
			dictionary[colorSetting.Key] = colorSetting.RevitColor;
		}
		FormworkVisualizer.Lp1ssvtV7yg(dictionary);
	}

	private void uirssK0khrB(object object_1)
	{
		if (!(object_1 is FormworkColorItem formworkColorItem))
		{
			return;
		}
		using ColorDialog colorDialog = new ColorDialog();
		colorDialog.FullOpen = true;
		try
		{
			Autodesk.Revit.DB.Color revitColor = formworkColorItem.RevitColor;
			colorDialog.Color = System.Drawing.Color.FromArgb(revitColor.Red, revitColor.Green, revitColor.Blue);
		}
		catch
		{
		}
		if (colorDialog.ShowDialog() == DialogResult.OK)
		{
			formworkColorItem.ColorHex = $"#{colorDialog.Color.R:X2}{colorDialog.Color.G:X2}{colorDialog.Color.B:X2}";
			DqMssaqbU2q();
		}
	}

	private void rUTssE7y2Wh(object object_1)
	{
		foreach (FormworkColorItem colorSetting in ColorSettings)
		{
			colorSetting.ColorHex = colorSetting.DefaultColorHex;
		}
		DqMssaqbU2q();
	}

	public void lJ0ss46XtEk()
	{
		OnPropertyChanged("ActiveBottomArea");
		OnPropertyChanged("ActiveSideArea");
		OnPropertyChanged("ActiveTotalArea");
		OnPropertyChanged("ActiveCount");
		OnPropertyChanged("ActiveGroupName");
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void R2issoXA8QS(object object_1)
	{
		ScanFooting = true;
		ScanColumn = true;
		ScanWall = true;
		ScanBeam = true;
		ScanFloor = true;
		ScanStair = true;
		ScanGeneric = true;
	}

	[CompilerGenerated]
	private void FZ3sskDceEU(object object_1)
	{
		ScanFooting = false;
		ScanColumn = false;
		ScanWall = false;
		ScanBeam = false;
		ScanFloor = false;
		ScanStair = false;
		ScanGeneric = false;
	}

	[CompilerGenerated]
	private void tpvssAIWqxe(UIApplication uiapplication_1)
	{
		Document document = uiapplication_1.ActiveUIDocument?.Document;
		if (document == null)
		{
			return;
		}
		using Transaction transaction = new Transaction(document, "HT Assign Formwork Parameters");
		transaction.Start();
		List<BuiltInCategory> list = new List<BuiltInCategory>
		{
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_Floors,
			BuiltInCategory.OST_Walls,
			BuiltInCategory.OST_StructuralFoundation,
			BuiltInCategory.OST_Stairs,
			BuiltInCategory.OST_GenericModel,
			BuiltInCategory.OST_SpecialityEquipment
		};
		ForgeTypeId area = SpecTypeId.Area;
		ForgeTypeId text = SpecTypeId.String.Text;
		IEnumerable<BuiltInCategory> ienumerable_ = list;
		SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Total_Area", ienumerable_, area);
		SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Bottom_Area", ienumerable_, area);
		SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Side_Area", ienumerable_, area);
		SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Description", ienumerable_, text);
		SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Host_Name", ienumerable_, text);
		SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Host_Id", ienumerable_, text);
		SharedParameterHelper.stMntVMF4T7(document, "HT_Formwork_Type", ienumerable_, text);
		int Qpv3Hj1TC8O = 0;
		foreach (FormworkResult result in Results)
		{
			Element element = document.GetElement(result.ElementId);
			if (element == null)
			{
				continue;
			}
			Parameter parameter = element.LookupParameter("HT_Formwork_Total_Area");
			Parameter parameter2 = element.LookupParameter("HT_Formwork_Bottom_Area");
			Parameter parameter3 = element.LookupParameter("HT_Formwork_Side_Area");
			Parameter parameter4 = element.LookupParameter("HT_Formwork_Description");
			Parameter parameter5 = element.LookupParameter("HT_Formwork_Host_Name");
			Parameter parameter6 = element.LookupParameter("HT_Formwork_Host_Id");
			Parameter parameter7 = element.LookupParameter("HT_Formwork_Type");
			double value = result.TotalArea / 0.09290304;
			double value2 = result.BottomArea / 0.09290304;
			double value3 = result.SideArea / 0.09290304;
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(value);
			}
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				parameter2.Set(value2);
			}
			if (parameter3 != null && !parameter3.IsReadOnly)
			{
				parameter3.Set(value3);
			}
			if (parameter4 != null && !parameter4.IsReadOnly)
			{
				parameter4.Set(result.Description);
			}
			if (parameter5 != null && !parameter5.IsReadOnly)
			{
				parameter5.Set(result.Name);
			}
			if (parameter6 != null && !parameter6.IsReadOnly)
			{
				parameter6.Set(result.ElementIdString);
			}
			if (parameter7 != null && !parameter7.IsReadOnly)
			{
				parameter7.Set(result.CategoryNameVi ?? result.CategoryName);
			}
			foreach (DirectShape item in FormworkVisualizer.JGJssrwAtlQ(document, result.ElementId))
			{
				Parameter parameter8 = item.LookupParameter("HT_Formwork_Total_Area");
				Parameter parameter9 = item.LookupParameter("HT_Formwork_Bottom_Area");
				Parameter parameter10 = item.LookupParameter("HT_Formwork_Side_Area");
				Parameter parameter11 = item.LookupParameter("HT_Formwork_Description");
				Parameter parameter12 = item.LookupParameter("HT_Formwork_Host_Name");
				Parameter parameter13 = item.LookupParameter("HT_Formwork_Host_Id");
				Parameter parameter14 = item.LookupParameter("HT_Formwork_Type");
				if (parameter12 != null && !parameter12.IsReadOnly)
				{
					parameter12.Set(result.Name);
				}
				if (parameter13 != null && !parameter13.IsReadOnly)
				{
					parameter13.Set(result.ElementIdString);
				}
				bool flag;
				if (flag = item.Name != null && (item.Name.Contains("Day") || item.Name.Contains("Bottom")))
				{
					if (parameter8 != null && !parameter8.IsReadOnly)
					{
						parameter8.Set(value2);
					}
					if (parameter9 != null && !parameter9.IsReadOnly)
					{
						parameter9.Set(value2);
					}
					if (parameter10 != null && !parameter10.IsReadOnly)
					{
						parameter10.Set(0.0);
					}
					if (parameter14 != null && !parameter14.IsReadOnly)
					{
						parameter14.Set("Ván khuôn đáy");
					}
				}
				else
				{
					if (parameter8 != null && !parameter8.IsReadOnly)
					{
						parameter8.Set(value3);
					}
					if (parameter9 != null && !parameter9.IsReadOnly)
					{
						parameter9.Set(0.0);
					}
					if (parameter10 != null && !parameter10.IsReadOnly)
					{
						parameter10.Set(value3);
					}
					if (parameter14 != null && !parameter14.IsReadOnly)
					{
						parameter14.Set("Ván khuôn thành");
					}
				}
				if (parameter11 != null && !parameter11.IsReadOnly)
				{
					parameter11.Set(result.Description);
				}
				Parameter parameter15 = ((Element)item).get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter15 != null && !parameter15.IsReadOnly)
				{
					parameter15.Set(result.HostMark ?? string.Empty);
				}
				Parameter parameter16 = ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				if (parameter16 != null && !parameter16.IsReadOnly)
				{
					parameter16.Set((!flag) ? "Ván khuôn thành" : "Ván khuôn đáy");
				}
			}
			Qpv3Hj1TC8O++;
		}
		transaction.Commit();
		Dispatcher.CurrentDispatcher.Invoke((Action)(() =>
		{
			StatusText = $"Hoàn tất ghi parameters cho {Qpv3Hj1TC8O} cấu kiện.";
			System.Windows.MessageBox.Show($"Đã ghi thông số ván khuôn vào {Qpv3Hj1TC8O} cấu kiện trong Revit.", "Hoàn tất", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}));
	}

	[CompilerGenerated]
	private void s31ssFSLGdU(UIApplication uiapplication_1)
	{
		Document document = uiapplication_1.ActiveUIDocument?.Document;
		if (document == null)
		{
			return;
		}
		using Transaction transaction = new Transaction(document, "HT Delete Formwork Visuals");
		transaction.Start();
		FormworkVisualizer.axess6f2oF8(document);
		transaction.Commit();
		Dispatcher.CurrentDispatcher.Invoke((Action)(() =>
		{
			StatusText = "Da xoa toan bo mo hinh vÃ¡n khuÃ\u00b4n 3D.";
		}));
	}

	[CompilerGenerated]
	private void GeFssY2L2CE()
	{
		StatusText = "Da xoa toan bo mo hinh vÃ¡n khuÃ\u00b4n 3D.";
	}

	internal static bool Liqc0DwHib19dE04NCuT()
	{
		return wOxoT1wHCbPnLUpkdiYc == null;
	}
}
