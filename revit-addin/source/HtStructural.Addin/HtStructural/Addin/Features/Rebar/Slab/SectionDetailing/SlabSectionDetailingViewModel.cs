using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Microsoft.Win32;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Slab.SectionDetailing;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class SlabSectionDetailingViewModel : ObservableObject
{
	private readonly UIDocument YL6iau6vbxV;

	private readonly Document e8Cia1augeW;

	private readonly View aKFia7Q0uS4;

	private readonly object oLSiaOyXCLM;

	private readonly string pvdiaqM7eYX;

	[CompilerGenerated]
	private SlabSectionSettings jZQiag9IPZh = new SlabSectionSettings();

	[CompilerGenerated]
	private readonly ObservableCollection<string> glQiaa5w8Pn = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> FI4iaKbxlhE = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> VT7iaEJhYOm = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> hQEia4dIWbA = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<SlabSectionSheetItem> TreiaoyKlkZ = new ObservableCollection<SlabSectionSheetItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<int> RTAiak63ttR = new ObservableCollection<int> { 10, 20, 25, 50, 100, 150, 200 };

	private int lSkiaAG0N0E;

	private SlabSectionSheetItem Ub3iaFxyWBq;

	[CompilerGenerated]
	private ICommand vyXiaYJPd1m;

	[CompilerGenerated]
	private ICommand etxiadLg5fh;

	[CompilerGenerated]
	private ICommand uA6iap4nrTm;

	[CompilerGenerated]
	private ICommand eSViatSKEpN;

	[CompilerGenerated]
	private ICommand V3KiazEwBMR;

	private string euGiKViRX2u;

	public Action zjKiKnZbPVT;

	[CompilerGenerated]
	private bool DYNiKsmrn8M;

	private static object i4GHIsQLhtxTIQtvXMNR;

	public SlabSectionSettings Settings
	{
		[CompilerGenerated]
		get
		{
			return jZQiag9IPZh;
		}
		[CompilerGenerated]
		set
		{
			jZQiag9IPZh = value;
		}
	}

	public ObservableCollection<string> AvailableDimTypes
	{
		[CompilerGenerated]
		get
		{
			return glQiaa5w8Pn;
		}
	}

	public ObservableCollection<string> AvailableTagTypes
	{
		[CompilerGenerated]
		get
		{
			return FI4iaKbxlhE;
		}
	}

	public ObservableCollection<string> AvailableSectionTypes
	{
		[CompilerGenerated]
		get
		{
			return VT7iaEJhYOm;
		}
	}

	public ObservableCollection<string> AvailableViewTemplates
	{
		[CompilerGenerated]
		get
		{
			return hQEia4dIWbA;
		}
	}

	public ObservableCollection<SlabSectionSheetItem> AvailableSheets
	{
		[CompilerGenerated]
		get
		{
			return TreiaoyKlkZ;
		}
	}

	public ObservableCollection<int> AvailableScales
	{
		[CompilerGenerated]
		get
		{
			return RTAiak63ttR;
		}
	}

	public bool IsPlanView => aKFia7Q0uS4 is ViewPlan;

	public bool IsSectionView => aKFia7Q0uS4 is ViewSection;

	public int SelectedTabIndex
	{
		get
		{
			return lSkiaAG0N0E;
		}
		set
		{
			lSkiaAG0N0E = value;
			OnPropertyChanged("SelectedTabIndex");
			OnPropertyChanged("IsApplyButtonVisible");
		}
	}

	public bool IsApplyButtonVisible => SelectedTabIndex == 0;

	public string SelectedSectionType
	{
		get
		{
			return Settings.SelectedCreateSectionTypeName;
		}
		set
		{
			Settings.SelectedCreateSectionTypeName = value;
			OnPropertyChanged("SelectedSectionType");
		}
	}

	public string SelectedViewTemplate
	{
		get
		{
			return Settings.SelectedCreateViewTemplateName;
		}
		set
		{
			Settings.SelectedCreateViewTemplateName = value;
			OnPropertyChanged("SelectedViewTemplate");
		}
	}

	public int SelectedScale
	{
		get
		{
			return Settings.SelectedCreateScale;
		}
		set
		{
			Settings.SelectedCreateScale = value;
			OnPropertyChanged("SelectedScale");
		}
	}

	public SlabSectionSheetItem SelectedSheet
	{
		get
		{
			return Ub3iaFxyWBq;
		}
		set
		{
			Ub3iaFxyWBq = value;
			SlabSectionSettings settings = Settings;
			object obj;
			if (value != null)
			{
				obj = value.SheetNumber;
				if (obj != null)
				{
					goto IL_0022;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0022;
			IL_0022:
			settings.SelectedCreateSheetNumber = (string)obj;
			OnPropertyChanged("SelectedSheet");
		}
	}

	public bool IsPlaceOnSheet
	{
		get
		{
			return Settings.IsPlaceOnSheet;
		}
		set
		{
			Settings.IsPlaceOnSheet = value;
			OnPropertyChanged("IsPlaceOnSheet");
			OnPropertyChanged("IsSheetSelectionEnabled");
		}
	}

	public bool IsSheetSelectionEnabled => IsPlaceOnSheet;

	public bool IsDoubleLayerMode
	{
		get
		{
			return Settings.IsDoubleLayerMode;
		}
		set
		{
			Settings.IsDoubleLayerMode = value;
			OnPropertyChanged("IsDoubleLayerMode");
			OnPropertyChanged("IsMomentMode");
		}
	}

	public bool IsMomentMode
	{
		get
		{
			return !Settings.IsDoubleLayerMode;
		}
		set
		{
			Settings.IsDoubleLayerMode = !value;
			OnPropertyChanged("IsDoubleLayerMode");
			OnPropertyChanged("IsMomentMode");
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return vyXiaYJPd1m;
		}
		[CompilerGenerated]
		set
		{
			vyXiaYJPd1m = value;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return etxiadLg5fh;
		}
		[CompilerGenerated]
		set
		{
			etxiadLg5fh = value;
		}
	}

	public ICommand PickPointsCommand
	{
		[CompilerGenerated]
		get
		{
			return uA6iap4nrTm;
		}
		[CompilerGenerated]
		set
		{
			uA6iap4nrTm = value;
		}
	}

	public ICommand SaveConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return eSViatSKEpN;
		}
		[CompilerGenerated]
		set
		{
			eSViatSKEpN = value;
		}
	}

	public ICommand LoadConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return V3KiazEwBMR;
		}
		[CompilerGenerated]
		set
		{
			V3KiazEwBMR = value;
		}
	}

	public bool IsSuccess
	{
		[CompilerGenerated]
		get
		{
			return DYNiKsmrn8M;
		}
		[CompilerGenerated]
		private set
		{
			DYNiKsmrn8M = value;
		}
	}

	public SlabSectionDetailingViewModel(UIDocument uidocument_1, View view_1)
	{
		YL6iau6vbxV = uidocument_1;
		e8Cia1augeW = uidocument_1.Document;
		aKFia7Q0uS4 = view_1;
		oLSiaOyXCLM = view_1 as ViewSection;
		pvdiaqM7eYX = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "SlabSectionDetailing", "settings.json");
		c5AiaGNjceL();
		ApplyCommand = new RelayCommand(Apply);
		CancelCommand = new RelayCommand(Cancel);
		PickPointsCommand = new RelayCommand(jV8ia0gngfL);
		SaveConfigCommand = new RelayCommand(R5ViawXT8qo);
		LoadConfigCommand = new RelayCommand(bxmiaQHP2Qm);
		if (!IsSectionView)
		{
			if (IsPlanView)
			{
				SelectedTabIndex = 1;
			}
		}
		else
		{
			SelectedTabIndex = 0;
		}
		rKtiaX3dWyT();
	}

	private void c5AiaGNjceL()
	{
		try
		{
			if (File.Exists(pvdiaqM7eYX))
			{
				SlabSectionSettings slabSectionSettings = JsonConvert.DeserializeObject<SlabSectionSettings>(File.ReadAllText(pvdiaqM7eYX, Encoding.UTF8));
				if (slabSectionSettings != null)
				{
					Settings.CopyFrom(slabSectionSettings);
				}
			}
		}
		catch
		{
		}
		if (Settings == null)
		{
			Settings = new SlabSectionSettings();
		}
	}

	private void HG3iahOUEFg()
	{
		try
		{
			FFSiarVjwlK();
			string directoryName = Path.GetDirectoryName(pvdiaqM7eYX);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(Settings, Formatting.Indented);
			File.WriteAllText(pvdiaqM7eYX, contents, Encoding.UTF8);
		}
		catch
		{
		}
	}

	private void R5ViawXT8qo(object object_3)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "SlabSectionDetailing", "Configs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = "Lưu cấu hình thiết lập Mặt cắt Sàn",
				Filter = "Cấu hình JSON (*.json)|*.json|Tất cả tệp (*.*)|*.*",
				InitialDirectory = ((!Directory.Exists(euGiKViRX2u)) ? text : euGiKViRX2u),
				FileName = "CauHinh_MatCatSan.json",
				DefaultExt = ".json",
				AddExtension = true
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				euGiKViRX2u = Path.GetDirectoryName(saveFileDialog.FileName);
				FFSiarVjwlK();
				string contents = JsonConvert.SerializeObject(Settings, Formatting.Indented);
				File.WriteAllText(saveFileDialog.FileName, contents, Encoding.UTF8);
				HG3iahOUEFg();
				TaskDialog.Show("Thông báo", "Đã lưu cấu hình thành công:\n" + saveFileDialog.FileName);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[VM] Loi khi luu cau hinh ra file: " + ex.Message);
			TaskDialog.Show("Lỗi", "Không thể lưu file cấu hình: " + ex.Message);
		}
	}

	private void bxmiaQHP2Qm(object object_3)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "SlabSectionDetailing", "Configs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Title = "Tải cấu hình thiết lập Mặt cắt Sàn",
				Filter = "Cấu hình JSON (*.json)|*.json|Tất cả tệp (*.*)|*.*",
				InitialDirectory = ((!Directory.Exists(euGiKViRX2u)) ? text : euGiKViRX2u),
				DefaultExt = ".json"
			};
			if (openFileDialog.ShowDialog() == true && File.Exists(openFileDialog.FileName))
			{
				euGiKViRX2u = Path.GetDirectoryName(openFileDialog.FileName);
				SlabSectionSettings slabSectionSettings = JsonConvert.DeserializeObject<SlabSectionSettings>(File.ReadAllText(openFileDialog.FileName, Encoding.UTF8));
				if (slabSectionSettings != null)
				{
					mPmia6N6huu(slabSectionSettings);
					HG3iahOUEFg();
					TaskDialog.Show("Thông báo", "Đã tải cấu hình thành công từ:\n" + Path.GetFileName(openFileDialog.FileName));
				}
				else
				{
					TaskDialog.Show("Cảnh báo", "Nội dung file cấu hình không hợp lệ.");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("[VM] Loi khi tai cau hinh tu file: " + ex.Message);
			TaskDialog.Show("Lỗi", "Không thể tải file cấu hình: " + ex.Message);
		}
	}

	private void mPmia6N6huu(SlabSectionSettings slabSectionSettings_1)
	{
		Settings.CopyFrom(slabSectionSettings_1);
		if ((AvailableDimTypes.Count <= 0 || string.IsNullOrEmpty(Settings.SelectedDimTypeName) || !AvailableDimTypes.Contains(Settings.SelectedDimTypeName)) && AvailableDimTypes.Count > 0 && string.IsNullOrEmpty(Settings.SelectedDimTypeName))
		{
			Settings.SelectedDimTypeName = AvailableDimTypes[0];
		}
		if (AvailableTagTypes.Count > 0)
		{
			if (string.IsNullOrEmpty(Settings.SelectedLeftTagTypeName) || !AvailableTagTypes.Contains(Settings.SelectedLeftTagTypeName))
			{
				Settings.SelectedLeftTagTypeName = AvailableTagTypes[0];
			}
			if (string.IsNullOrEmpty(Settings.SelectedRightTagTypeName) || !AvailableTagTypes.Contains(Settings.SelectedRightTagTypeName))
			{
				Settings.SelectedRightTagTypeName = ((AvailableTagTypes.Count <= 1) ? AvailableTagTypes[0] : AvailableTagTypes[1]);
			}
		}
		if ((AvailableSectionTypes.Count <= 0 || string.IsNullOrEmpty(Settings.SelectedCreateSectionTypeName) || !AvailableSectionTypes.Contains(Settings.SelectedCreateSectionTypeName)) && AvailableSectionTypes.Count > 0)
		{
			Settings.SelectedCreateSectionTypeName = AvailableSectionTypes[0];
		}
		if (AvailableViewTemplates.Count > 0 && (string.IsNullOrEmpty(Settings.SelectedCreateViewTemplateName) || !AvailableViewTemplates.Contains(Settings.SelectedCreateViewTemplateName)))
		{
			Settings.SelectedCreateViewTemplateName = "<Không áp dụng>";
		}
		if (AvailableSheets.Count > 0 && !string.IsNullOrEmpty(Settings.SelectedCreateSheetNumber))
		{
			SelectedSheet = AvailableSheets.FirstOrDefault((SlabSectionSheetItem slabSectionSheetItem_1) => slabSectionSheetItem_1.SheetNumber == Settings.SelectedCreateSheetNumber);
		}
		else
		{
			SelectedSheet = null;
		}
		OnPropertyChanged("Settings");
		OnPropertyChanged("SelectedSectionType");
		OnPropertyChanged("SelectedViewTemplate");
		OnPropertyChanged("SelectedScale");
		OnPropertyChanged("SelectedSheet");
		OnPropertyChanged("IsPlaceOnSheet");
		OnPropertyChanged("IsSheetSelectionEnabled");
		OnPropertyChanged("IsDoubleLayerMode");
		OnPropertyChanged("IsMomentMode");
	}

	private void FFSiarVjwlK()
	{
		if (SelectedSheet != null)
		{
			Settings.SelectedCreateSheetNumber = SelectedSheet.SheetNumber;
		}
	}

	private void rKtiaX3dWyT()
	{
		try
		{
			List<string> list = (from DimensionType x in new FilteredElementCollector(e8Cia1augeW).OfClass(typeof(DimensionType))
				where x.StyleType == DimensionStyleType.Linear || x.StyleType == DimensionStyleType.LinearFixed
				select x.Name into name
				orderby name
				select name).ToList();
			AvailableDimTypes.Clear();
			foreach (string item in list)
			{
				AvailableDimTypes.Add(item);
			}
			if (AvailableDimTypes.Count > 0 && (string.IsNullOrEmpty(Settings.SelectedDimTypeName) || !AvailableDimTypes.Contains(Settings.SelectedDimTypeName)))
			{
				string selectedDimTypeName = AvailableDimTypes.FirstOrDefault((string x) => x.ToLower().Contains("dim") || x.ToLower().Contains("linear")) ?? AvailableDimTypes[0];
				Settings.SelectedDimTypeName = selectedDimTypeName;
			}
			List<string> list2 = (from FamilySymbol x in new FilteredElementCollector(e8Cia1augeW).OfClass(typeof(FamilySymbol))
				where x.Category != null && x.Category.Id.bqynAg4Pog4() == -2009020
				select x.Name into name
				orderby name
				select name).ToList();
			AvailableTagTypes.Clear();
			foreach (string item2 in list2)
			{
				AvailableTagTypes.Add(item2);
			}
			if (AvailableTagTypes.Count > 0)
			{
				if (string.IsNullOrEmpty(Settings.SelectedLeftTagTypeName) || !AvailableTagTypes.Contains(Settings.SelectedLeftTagTypeName))
				{
					Settings.SelectedLeftTagTypeName = AvailableTagTypes.FirstOrDefault((string x) => x.ToLower().Contains("trái") || x.ToLower().Contains("trai") || x.ToLower().Contains("left")) ?? AvailableTagTypes[0];
				}
				if (string.IsNullOrEmpty(Settings.SelectedRightTagTypeName) || !AvailableTagTypes.Contains(Settings.SelectedRightTagTypeName))
				{
					Settings.SelectedRightTagTypeName = AvailableTagTypes.FirstOrDefault((string x) => x.ToLower().Contains("phải") || x.ToLower().Contains("phai") || x.ToLower().Contains("right")) ?? ((AvailableTagTypes.Count > 1) ? AvailableTagTypes[1] : AvailableTagTypes[0]);
				}
			}
			List<string> list3 = (from ViewFamilyType x in new FilteredElementCollector(e8Cia1augeW).OfClass(typeof(ViewFamilyType))
				where x.ViewFamily == ViewFamily.Section || x.ViewFamily == ViewFamily.Detail
				select x.Name into name
				orderby name
				select name).ToList();
			AvailableSectionTypes.Clear();
			foreach (string item3 in list3)
			{
				AvailableSectionTypes.Add(item3);
			}
			if (AvailableSectionTypes.Count > 0 && (string.IsNullOrEmpty(Settings.SelectedCreateSectionTypeName) || !AvailableSectionTypes.Contains(Settings.SelectedCreateSectionTypeName)))
			{
				Settings.SelectedCreateSectionTypeName = AvailableSectionTypes[0];
			}
			List<string> list4 = (from v in new FilteredElementCollector(e8Cia1augeW).OfClass(typeof(View)).Cast<View>().Where((View v) =>
				{
					if (!v.IsTemplate)
					{
						return false;
					}
					return v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail || v.ViewType == ViewType.Elevation;
				})
				select v.Name into name
				orderby name
				select name).ToList();
			AvailableViewTemplates.Clear();
			AvailableViewTemplates.Add("<Không áp dụng>");
			foreach (string item4 in list4)
			{
				AvailableViewTemplates.Add(item4);
			}
			if (string.IsNullOrEmpty(Settings.SelectedCreateViewTemplateName) || !AvailableViewTemplates.Contains(Settings.SelectedCreateViewTemplateName))
			{
				Settings.SelectedCreateViewTemplateName = "<Không áp dụng>";
			}
			List<ViewSheet> list5 = (from ViewSheet s in new FilteredElementCollector(e8Cia1augeW).OfClass(typeof(ViewSheet))
				orderby s.SheetNumber
				select s).ToList();
			AvailableSheets.Clear();
			foreach (ViewSheet item5 in list5)
			{
				AvailableSheets.Add(new SlabSectionSheetItem
				{
					SheetNumber = item5.SheetNumber,
					SheetName = item5.Name
				});
			}
			if (AvailableSheets.Count > 0 && !string.IsNullOrEmpty(Settings.SelectedCreateSheetNumber))
			{
				SelectedSheet = AvailableSheets.FirstOrDefault((SlabSectionSheetItem slabSectionSheetItem_1) => slabSectionSheetItem_1.SheetNumber == Settings.SelectedCreateSheetNumber);
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("[VM] Loi khi load du lieu Revit: " + ex.Message);
		}
	}

	private void Apply(object obj)
	{
		if (oLSiaOyXCLM == null)
		{
			MessageBox.Show("Chức năng Dim/Tag yêu cầu chạy trên mặt cắt sàn!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (string.IsNullOrEmpty(Settings.SelectedDimTypeName))
		{
			MessageBox.Show("Vui lòng chọn Kiểu Đường Dim!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (!string.IsNullOrEmpty(Settings.SelectedLeftTagTypeName) && !string.IsNullOrEmpty(Settings.SelectedRightTagTypeName))
		{
			HG3iahOUEFg();
			using (Transaction transaction = new Transaction(e8Cia1augeW, "Tu dong Dim/Tag Mat cat San"))
			{
				transaction.Start();
				try
				{
					SsUiaI4ckRf(e8Cia1augeW, (View)oLSiaOyXCLM);
					SlabSectionAnalyzer slabSectionAnalyzer2 = new SlabSectionAnalyzer(e8Cia1augeW, (ViewSection)oLSiaOyXCLM);
					SlabSectionRebarProcessor slabSectionRebarProcessor = new SlabSectionRebarProcessor(e8Cia1augeW, (ViewSection)oLSiaOyXCLM);
					SlabSectionDimensioner wOOJ0IiKCu4AQHgnyWP2 = new SlabSectionDimensioner(e8Cia1augeW, (ViewSection)oLSiaOyXCLM);
					SlabSectionTagger slabSectionTagger = new SlabSectionTagger(e8Cia1augeW, (ViewSection)oLSiaOyXCLM);
					List<SlabSectionSupport> list_ = slabSectionAnalyzer2.dZpiKS61gDr();
					List<SlabSectionGridRef> list_2 = slabSectionAnalyzer2.M0NiKW4GiFb();
					List<Rebar> list_3 = slabSectionRebarProcessor.kyTiKkn2P3k();
					SlabSectionRebarGroups h45jCDiKu7nYvpGejUTi_ = slabSectionRebarProcessor.Hg2iKdlE2IM(list_3, Settings);
					wOOJ0IiKCu4AQHgnyWP2.dSJiKeZlLD9(list_, list_2, Settings);
					wOOJ0IiKCu4AQHgnyWP2.NuViKlc8jW8(list_, h45jCDiKu7nYvpGejUTi_, Settings);
					wOOJ0IiKCu4AQHgnyWP2.EfViKM0owMD(Settings);
					slabSectionTagger.jRYiEH5oehi(list_, h45jCDiKu7nYvpGejUTi_, Settings);
					transaction.Commit();
					IsSuccess = true;
				}
				catch (Exception ex)
				{
					transaction.RollBack();
					LogHelper.dJPnYzDI6v1("[VM] Loi nghiem trong khi thuc hien Dim/Tag: " + ex.Message);
					MessageBox.Show("Lỗi thực hiện: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
			}
			if (IsSuccess)
			{
				zjKiKnZbPVT?.Invoke();
			}
		}
		else
		{
			MessageBox.Show("Vui lòng chọn Kiểu Tag Thép!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void jV8ia0gngfL(object object_3)
	{
		Window window = object_3 as Window;
		window?.Hide();
		try
		{
			SelectionPromptBanner.Show("TAO MAT CAT SAN", "Click chon 2 diem tren mat bang de tao mat cat (Nhan ESC de hoan tat)", "Nhấn ESC để hoàn tất");
			HG3iahOUEFg();
			double z = Settings.CreateFarClipOffsetMM / 304.8;
			double y = Settings.CreateCropAboveMM / 304.8;
			double num = Settings.CreateCropBelowMM / 304.8;
			ViewFamilyType viewFamilyType = new FilteredElementCollector(e8Cia1augeW).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType viewFamilyType_0) => viewFamilyType_0.Name == Settings.SelectedCreateSectionTypeName);
			if (viewFamilyType == null)
			{
				viewFamilyType = new FilteredElementCollector(e8Cia1augeW).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Section);
			}
			if (viewFamilyType != null)
			{
				View view = null;
				if (!string.IsNullOrEmpty(Settings.SelectedCreateViewTemplateName) && Settings.SelectedCreateViewTemplateName != "<Không áp dụng>")
				{
					view = new FilteredElementCollector(e8Cia1augeW).OfClass(typeof(View)).Cast<View>().FirstOrDefault((View view_1) => view_1.IsTemplate && view_1.Name == Settings.SelectedCreateViewTemplateName);
				}
				ViewSheet viewSheet = null;
				if (Settings.IsPlaceOnSheet && !string.IsNullOrEmpty(Settings.SelectedCreateSheetNumber))
				{
					viewSheet = new FilteredElementCollector(e8Cia1augeW).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().FirstOrDefault((ViewSheet viewSheet_0) => viewSheet_0.SheetNumber == Settings.SelectedCreateSheetNumber);
				}
				while (true)
				{
					XYZ xYZ = null;
					XYZ xYZ2 = null;
					try
					{
						xYZ = YL6iau6vbxV.Selection.PickPoint("Chọn điểm đầu của mặt cắt sàn (Nhấn ESC để dừng)");
						xYZ2 = YL6iau6vbxV.Selection.PickPoint("Chọn điểm thứ hai của mặt cắt sàn (Nhấn ESC để dừng)");
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						break;
					}
					if (xYZ == null || xYZ2 == null)
					{
						break;
					}
					double value = xYZ2.X - xYZ.X;
					double value2 = xYZ2.Y - xYZ.Y;
					xYZ2 = ((Math.Abs(value) >= Math.Abs(value2)) ? new XYZ(xYZ2.X, xYZ.Y, xYZ2.Z) : new XYZ(xYZ.X, xYZ2.Y, xYZ2.Z));
					double num2 = xYZ.DistanceTo(xYZ2);
					if (num2 < 125.0 / 381.0)
					{
						MessageBox.Show("Khoảng cách giữa 2 điểm quá nhỏ (tối thiểu 100mm)!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
						continue;
					}
					using Transaction transaction = new Transaction(e8Cia1augeW, "Tao nhanh mat cat san");
					transaction.Start();
					try
					{
						XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
						XYZ basisZ = XYZ.BasisZ;
						XYZ basisZ2 = xYZ3.CrossProduct(basisZ).Normalize();
						double num3 = 0.0;
						string text = "LEVEL";
						if (!(aKFia7Q0uS4 is ViewPlan { GenLevel: not null } viewPlan))
						{
							num3 = aKFia7Q0uS4.Origin.Z;
						}
						else
						{
							num3 = viewPlan.GenLevel.Elevation;
							text = viewPlan.GenLevel.Name;
						}
						XYZ xYZ4 = (xYZ + xYZ2) / 2.0;
						xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, num3);
						Transform identity = Transform.Identity;
						identity.Origin = xYZ4;
						identity.BasisX = xYZ3;
						identity.BasisY = basisZ;
						identity.BasisZ = basisZ2;
						double num4 = num2 / 2.0;
						BoundingBoxXYZ boundingBoxXYZ = new BoundingBoxXYZ();
						boundingBoxXYZ.Transform = identity;
						boundingBoxXYZ.Min = new XYZ(0.0 - num4, 0.0 - num, 0.0);
						boundingBoxXYZ.Max = new XYZ(num4, y, z);
						ViewSection viewSection = null;
						viewSection = ((viewFamilyType.ViewFamily == ViewFamily.Detail) ? ViewSection.CreateDetail(e8Cia1augeW, viewFamilyType.Id, boundingBoxXYZ) : ViewSection.CreateSection(e8Cia1augeW, viewFamilyType.Id, boundingBoxXYZ));
						if (viewSection != null)
						{
							if (view != null)
							{
								viewSection.ViewTemplateId = view.Id;
							}
							try
							{
								viewSection.Scale = Settings.SelectedCreateScale;
							}
							catch (Exception ex2)
							{
								LogHelper.WjZndVAcK3k("[CreateSection] Khong the set ty le view: " + ex2.Message);
							}
							string value3 = text + "_McSan_";
							int num5 = 1;
							string text2 = "";
							string text3;
							while (true)
							{
								text3 = $"{value3}{num5:D2}";
								if (ilTiafCT292(e8Cia1augeW, text3))
								{
									num5++;
									continue;
								}
								break;
							}
							text2 = text3;
							viewSection.Name = text2;
							if (viewSheet != null)
							{
								try
								{
									Viewport viewport = Viewport.Create(e8Cia1augeW, viewSheet.Id, viewSection.Id, XYZ.Zero);
									XYZ boxCenter = Yktia2Ky8eh(e8Cia1augeW, viewSheet, viewport);
									viewport.SetBoxCenter(boxCenter);
								}
								catch (Exception ex3)
								{
									LogHelper.WjZndVAcK3k("[CreateSection] Khong the chen Viewport vao Sheet: " + ex3.Message);
								}
							}
							transaction.Commit();
							continue;
						}
						throw new Exception("Không thể khởi tạo Section View bằng Revit API.");
					}
					catch (Exception ex4)
					{
						transaction.RollBack();
						MessageBox.Show("Lỗi khi tạo mặt cắt: " + ex4.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
					}
				}
			}
			else
			{
				MessageBox.Show("Không tìm thấy kiểu mặt cắt hợp lệ trong dự án!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
		catch (Exception ex5)
		{
			MessageBox.Show("Lỗi hệ thống: " + ex5.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			window?.Show();
		}
	}

	private XYZ Yktia2Ky8eh(Document document_1, ViewSheet viewSheet_0, Viewport viewport_0)
	{
		List<Viewport> list = (from Viewport vp in new FilteredElementCollector(document_1).OfClass(typeof(Viewport))
			where vp.SheetId == viewSheet_0.Id && vp.Id != viewport_0.Id
			select vp).ToList();
		double num = 0.4;
		try
		{
			Outline boxOutline = viewport_0.GetBoxOutline();
			if (boxOutline != null)
			{
				num = boxOutline.MaximumPoint.Y - boxOutline.MinimumPoint.Y;
				_ = boxOutline.MaximumPoint.X;
				_ = boxOutline.MinimumPoint.X;
			}
		}
		catch
		{
		}
		double num2 = 0.15;
		if (list.Count == 0)
		{
			List<FamilyInstance> list2 = (from FamilyInstance tb in new FilteredElementCollector(document_1).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance))
				where tb.OwnerViewId == viewSheet_0.Id
				select tb).ToList();
			double x = 1.5;
			double num3 = 2.0;
			if (list2.Count > 0)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)list2[0]).get_BoundingBox((View)viewSheet_0);
				if (boundingBoxXYZ != null)
				{
					double num4 = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
					double num5 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
					x = num4 / 2.0;
					num3 = num5 - num / 2.0 - 0.2;
					if (num3 < num / 2.0)
					{
						num3 = num5 / 2.0;
					}
				}
			}
			return new XYZ(x, num3, 0.0);
		}
		Viewport viewport = null;
		double num6 = double.MaxValue;
		foreach (Viewport item in list)
		{
			XYZ boxCenter = item.GetBoxCenter();
			double num7 = 0.2;
			try
			{
				Outline boxOutline2 = item.GetBoxOutline();
				if (boxOutline2 != null)
				{
					num7 = (boxOutline2.MaximumPoint.Y - boxOutline2.MinimumPoint.Y) / 2.0;
				}
			}
			catch
			{
			}
			double num8 = boxCenter.Y - num7;
			if (num8 < num6)
			{
				num6 = num8;
				viewport = item;
			}
		}
		if (viewport == null)
		{
			viewport = list[0];
		}
		double x2 = viewport.GetBoxCenter().X;
		double y = num6 - num / 2.0 - num2;
		return new XYZ(x2, y, 0.0);
	}

	private bool ilTiafCT292(Document document_1, string string_2)
	{
		return new FilteredElementCollector(document_1).OfClass(typeof(View)).Cast<View>().Any((View v) => v.Name.Equals(string_2, StringComparison.OrdinalIgnoreCase));
	}

	private void SsUiaI4ckRf(Document document_1, View view_1)
	{
		try
		{
			List<ElementId> list = (from d in new FilteredElementCollector(document_1, view_1.Id).OfClass(typeof(Dimension)).WhereElementIsNotElementType()
				select d.Id).ToList();
			List<ElementId> list2 = (from IndependentTag t in new FilteredElementCollector(document_1, view_1.Id).OfClass(typeof(IndependentTag)).WhereElementIsNotElementType()
				where t.Category != null && t.Category.Id.bqynAg4Pog4() == -2009020
				select t.Id).ToList();
			List<ElementId> list3 = (from c in new FilteredElementCollector(document_1, view_1.Id).OfCategory(BuiltInCategory.OST_Lines).WhereElementIsNotElementType().Cast<CurveElement>()
					.Where((CurveElement c) =>
					{
						try
						{
							if (c.LineStyle != null)
							{
								string name = c.LineStyle.Name;
								return name.Equals("<Invisible lines>", StringComparison.OrdinalIgnoreCase) || name.IndexOf("Invisible", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("An", StringComparison.OrdinalIgnoreCase) >= 0;
							}
						}
						catch
						{
						}
						return false;
					})
				select c.Id).ToList();
			List<ElementId> list4 = list.Concat(list2).Concat(list3).ToList();
			if (list4.Count > 0)
			{
				document_1.Delete(list4);
				LogHelper.Log($"[Cleanup] Da xoa {list.Count} dim cu, {list2.Count} tag cu va {list3.Count} line an cu.");
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("[Cleanup] Loi khi xoa 2D cu: " + ex.Message);
		}
	}

	private void Cancel(object obj)
	{
		zjKiKnZbPVT?.Invoke();
	}

	[CompilerGenerated]
	private bool MWdiayOpHnt(SlabSectionSheetItem slabSectionSheetItem_1)
	{
		return slabSectionSheetItem_1.SheetNumber == Settings.SelectedCreateSheetNumber;
	}

	[CompilerGenerated]
	private bool RCwiaSC4BQF(SlabSectionSheetItem slabSectionSheetItem_1)
	{
		return slabSectionSheetItem_1.SheetNumber == Settings.SelectedCreateSheetNumber;
	}

	[CompilerGenerated]
	private bool nxhiaW16AXO(ViewFamilyType viewFamilyType_0)
	{
		return viewFamilyType_0.Name == Settings.SelectedCreateSectionTypeName;
	}

	[CompilerGenerated]
	private bool JqOia8DO3eD(View view_1)
	{
		if (!view_1.IsTemplate)
		{
			return false;
		}
		return view_1.Name == Settings.SelectedCreateViewTemplateName;
	}

	[CompilerGenerated]
	private bool dhZia5MXOPb(ViewSheet viewSheet_0)
	{
		return viewSheet_0.SheetNumber == Settings.SelectedCreateSheetNumber;
	}

	internal static bool g51BVRQLwcuahfdGxbT7()
	{
		return i4GHIsQLhtxTIQtvXMNR == null;
	}
}
