using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;

namespace HtStructural.Addin.Features.Rebar.Column.SectionDetail;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class ColumnSectionDetailViewModel : ObservableObject
{
	private readonly Document qQDCGkr4Wbc;

	private readonly UIDocument Bd1CGAxX0IS;

	private ColumnSectionDetailSettings uEECGF9maXI;

	private string BOHCGYSfTnP;

	[CompilerGenerated]
	private Action frSCGdBwDir;

	[CompilerGenerated]
	private readonly ICommand fOnCGp0DByc;

	[CompilerGenerated]
	private readonly ICommand gUTCGtaOr9R;

	[CompilerGenerated]
	private readonly ObservableCollection<ElementDisplayItem<ColumnLongitudinalDirection>> aBVCGzDfJWj = new ObservableCollection<ElementDisplayItem<ColumnLongitudinalDirection>>
	{
		new ElementDisplayItem<ColumnLongitudinalDirection>("Cạnh chính (MainSide)", ColumnLongitudinalDirection.MainSide),
		new ElementDisplayItem<ColumnLongitudinalDirection>("Cạnh phụ (SubSide)", ColumnLongitudinalDirection.SubSide)
	};

	private ElementDisplayItem<ColumnLongitudinalDirection> n6UChVngxbK;

	private ElementDisplayItem<ViewFamilyType> hcGChn4vEbS;

	private ElementDisplayItem<View> iGNChs9QhvG;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ViewFamilyType>> rlgChHFstB8;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ViewFamilyType>> URaChUU0eOP;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<View>> EaeChLBSPAj;

	private ElementDisplayItem<ViewFamilyType> pbkChCTTjh4;

	private ElementDisplayItem<View> J77ChiVu5kZ;

	private ObservableCollection<ElementType> xRxChea1UbL;

	private ElementType I1FChlKgBhN;

	private string snjChMdMCDs;

	[CompilerGenerated]
	private ObservableCollection<string> snaCh9EHoar = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<ColumnChainItem> uoBChxDlpK3 = new ObservableCollection<ColumnChainItem>();

	private List<List<FamilyInstance>> eL7Chmn5Vob;

	internal static object XH2SD1wkVGumaALguroR;

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return frSCGdBwDir;
		}
		[CompilerGenerated]
		set
		{
			frSCGdBwDir = value;
		}
	}

	public ICommand RunCommand
	{
		[CompilerGenerated]
		get
		{
			return fOnCGp0DByc;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return gUTCGtaOr9R;
		}
	}

	public int LongitudinalViewScale
	{
		get
		{
			return uEECGF9maXI.LongitudinalViewScale;
		}
		set
		{
			uEECGF9maXI.LongitudinalViewScale = value;
			OnPropertyChanged("LongitudinalViewScale");
		}
	}

	public int CrossSectionViewScale
	{
		get
		{
			return uEECGF9maXI.CrossSectionViewScale;
		}
		set
		{
			uEECGF9maXI.CrossSectionViewScale = value;
			OnPropertyChanged("CrossSectionViewScale");
		}
	}

	public double LongitudinalViewDepth
	{
		get
		{
			return uEECGF9maXI.LongitudinalViewDepth;
		}
		set
		{
			uEECGF9maXI.LongitudinalViewDepth = value;
			OnPropertyChanged("LongitudinalViewDepth");
		}
	}

	public double CrossSectionViewDepth
	{
		get
		{
			return uEECGF9maXI.CrossSectionViewDepth;
		}
		set
		{
			uEECGF9maXI.CrossSectionViewDepth = value;
			OnPropertyChanged("CrossSectionViewDepth");
		}
	}

	public double CoverDepth
	{
		get
		{
			return uEECGF9maXI.CoverDepth;
		}
		set
		{
			uEECGF9maXI.CoverDepth = value;
			OnPropertyChanged("CoverDepth");
		}
	}

	public bool IsCreateLongitudinal
	{
		get
		{
			return uEECGF9maXI.IsCreateLongitudinal;
		}
		set
		{
			uEECGF9maXI.IsCreateLongitudinal = value;
			OnPropertyChanged("IsCreateLongitudinal");
		}
	}

	public ObservableCollection<ElementDisplayItem<ColumnLongitudinalDirection>> LongitudinalDirections
	{
		[CompilerGenerated]
		get
		{
			return aBVCGzDfJWj;
		}
	}

	public ElementDisplayItem<ColumnLongitudinalDirection> SelectedLongitudinalDirection
	{
		get
		{
			return n6UChVngxbK;
		}
		set
		{
			n6UChVngxbK = value;
			uEECGF9maXI.LongitudinalDirection = value?.Element ?? ColumnLongitudinalDirection.MainSide;
			OnPropertyChanged("SelectedLongitudinalDirection");
		}
	}

	public ElementDisplayItem<ViewFamilyType> SelectedLongitudinalType
	{
		get
		{
			return hcGChn4vEbS;
		}
		set
		{
			hcGChn4vEbS = value;
			uEECGF9maXI.SelectedLongitudinalViewTypeName = value?.Element?.Name;
			OnPropertyChanged("SelectedLongitudinalType");
		}
	}

	public ElementDisplayItem<View> SelectedLongitudinalTemplate
	{
		get
		{
			return iGNChs9QhvG;
		}
		set
		{
			iGNChs9QhvG = value;
			uEECGF9maXI.SelectedLongitudinalTemplateName = value?.Element?.Name;
			OnPropertyChanged("SelectedLongitudinalTemplate");
		}
	}

	public string LongitudinalViewNameRule
	{
		get
		{
			return uEECGF9maXI.LongitudinalViewNameRule;
		}
		set
		{
			uEECGF9maXI.LongitudinalViewNameRule = value;
			OnPropertyChanged("LongitudinalViewNameRule");
		}
	}

	public double LongitudinalTopOffset
	{
		get
		{
			return uEECGF9maXI.LongitudinalTopOffset;
		}
		set
		{
			uEECGF9maXI.LongitudinalTopOffset = value;
			OnPropertyChanged("LongitudinalTopOffset");
		}
	}

	public double LongitudinalBottomOffset
	{
		get
		{
			return uEECGF9maXI.LongitudinalBottomOffset;
		}
		set
		{
			uEECGF9maXI.LongitudinalBottomOffset = value;
			OnPropertyChanged("LongitudinalBottomOffset");
		}
	}

	public double LongitudinalLeftOffset
	{
		get
		{
			return uEECGF9maXI.LongitudinalLeftOffset;
		}
		set
		{
			uEECGF9maXI.LongitudinalLeftOffset = value;
			OnPropertyChanged("LongitudinalLeftOffset");
		}
	}

	public double LongitudinalRightOffset
	{
		get
		{
			return uEECGF9maXI.LongitudinalRightOffset;
		}
		set
		{
			uEECGF9maXI.LongitudinalRightOffset = value;
			OnPropertyChanged("LongitudinalRightOffset");
		}
	}

	public ObservableCollection<ElementDisplayItem<ViewFamilyType>> SectionTypes
	{
		[CompilerGenerated]
		get
		{
			return rlgChHFstB8;
		}
		[CompilerGenerated]
		set
		{
			rlgChHFstB8 = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<ViewFamilyType>> DetailTypes
	{
		[CompilerGenerated]
		get
		{
			return URaChUU0eOP;
		}
		[CompilerGenerated]
		set
		{
			URaChUU0eOP = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<View>> Templates
	{
		[CompilerGenerated]
		get
		{
			return EaeChLBSPAj;
		}
		[CompilerGenerated]
		set
		{
			EaeChLBSPAj = value;
		}
	}

	public bool IsCreateCrossSection
	{
		get
		{
			return uEECGF9maXI.IsCreateCrossSection;
		}
		set
		{
			uEECGF9maXI.IsCreateCrossSection = value;
			OnPropertyChanged("IsCreateCrossSection");
		}
	}

	public ElementDisplayItem<ViewFamilyType> SelectedCrossSectionType
	{
		get
		{
			return pbkChCTTjh4;
		}
		set
		{
			pbkChCTTjh4 = value;
			uEECGF9maXI.SelectedCrossSectionViewTypeName = value?.Element?.Name;
			OnPropertyChanged("SelectedCrossSectionType");
		}
	}

	public ElementDisplayItem<View> SelectedCrossSectionTemplate
	{
		get
		{
			return J77ChiVu5kZ;
		}
		set
		{
			J77ChiVu5kZ = value;
			uEECGF9maXI.SelectedCrossSectionTemplateName = value?.Element?.Name;
			OnPropertyChanged("SelectedCrossSectionTemplate");
		}
	}

	public ObservableCollection<ElementType> ViewportTypes
	{
		get
		{
			return xRxChea1UbL;
		}
		set
		{
			xRxChea1UbL = value;
			OnPropertyChanged("ViewportTypes");
		}
	}

	public ElementType SelectedMcnViewportType
	{
		get
		{
			return I1FChlKgBhN;
		}
		set
		{
			I1FChlKgBhN = value;
			uEECGF9maXI.SelectedMcnViewportTypeName = value?.Name;
			OnPropertyChanged("SelectedMcnViewportType");
		}
	}

	public string CrossSectionViewNameRule
	{
		get
		{
			return uEECGF9maXI.CrossSectionViewNameRule;
		}
		set
		{
			uEECGF9maXI.CrossSectionViewNameRule = value;
			OnPropertyChanged("CrossSectionViewNameRule");
		}
	}

	public double CrossSectionTopOffset
	{
		get
		{
			return uEECGF9maXI.CrossSectionTopOffset;
		}
		set
		{
			uEECGF9maXI.CrossSectionTopOffset = value;
			OnPropertyChanged("CrossSectionTopOffset");
		}
	}

	public double CrossSectionBottomOffset
	{
		get
		{
			return uEECGF9maXI.CrossSectionBottomOffset;
		}
		set
		{
			uEECGF9maXI.CrossSectionBottomOffset = value;
			OnPropertyChanged("CrossSectionBottomOffset");
		}
	}

	public double CrossSectionLeftOffset
	{
		get
		{
			return uEECGF9maXI.CrossSectionLeftOffset;
		}
		set
		{
			uEECGF9maXI.CrossSectionLeftOffset = value;
			OnPropertyChanged("CrossSectionLeftOffset");
		}
	}

	public double CrossSectionRightOffset
	{
		get
		{
			return uEECGF9maXI.CrossSectionRightOffset;
		}
		set
		{
			uEECGF9maXI.CrossSectionRightOffset = value;
			OnPropertyChanged("CrossSectionRightOffset");
		}
	}

	public double CrossSectionCutOffset
	{
		get
		{
			return uEECGF9maXI.CrossSectionCutOffset;
		}
		set
		{
			uEECGF9maXI.CrossSectionCutOffset = value;
			OnPropertyChanged("CrossSectionCutOffset");
		}
	}

	public bool PlaceOnSheet
	{
		get
		{
			return uEECGF9maXI.PlaceOnSheet;
		}
		set
		{
			uEECGF9maXI.PlaceOnSheet = value;
			OnPropertyChanged("PlaceOnSheet");
		}
	}

	public string SelectedSheetName
	{
		get
		{
			return snjChMdMCDs;
		}
		set
		{
			snjChMdMCDs = value;
			uEECGF9maXI.SelectedSheetName = value;
			OnPropertyChanged("SelectedSheetName");
		}
	}

	public ObservableCollection<string> SheetNames
	{
		[CompilerGenerated]
		get
		{
			return snaCh9EHoar;
		}
		[CompilerGenerated]
		set
		{
			snaCh9EHoar = value;
		}
	}

	public double ViewSpacing
	{
		get
		{
			return uEECGF9maXI.ViewSpacing;
		}
		set
		{
			uEECGF9maXI.ViewSpacing = value;
			OnPropertyChanged("ViewSpacing");
		}
	}

	public double McnSpacing
	{
		get
		{
			return uEECGF9maXI.McnSpacing;
		}
		set
		{
			uEECGF9maXI.McnSpacing = value;
			OnPropertyChanged("McnSpacing");
		}
	}

	public bool GroupIdenticalColumns
	{
		get
		{
			return uEECGF9maXI.GroupIdenticalColumns;
		}
		set
		{
			uEECGF9maXI.GroupIdenticalColumns = value;
			OnPropertyChanged("GroupIdenticalColumns");
			xHQCGXFn0cm();
		}
	}

	public bool OnlyColumnsWithRebar
	{
		get
		{
			return uEECGF9maXI.OnlyColumnsWithRebar;
		}
		set
		{
			uEECGF9maXI.OnlyColumnsWithRebar = value;
			OnPropertyChanged("OnlyColumnsWithRebar");
			xHQCGXFn0cm();
		}
	}

	public ObservableCollection<ColumnChainItem> PreviewGroups
	{
		[CompilerGenerated]
		get
		{
			return uoBChxDlpK3;
		}
		[CompilerGenerated]
		set
		{
			uoBChxDlpK3 = value;
		}
	}

	public ColumnSectionDetailViewModel(UIDocument uidocument_1)
	{
		Bd1CGAxX0IS = uidocument_1;
		qQDCGkr4Wbc = uidocument_1.Document;
		BOHCGYSfTnP = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "ColumnSectionDetail", "settings.json");
		F4cCGyTGNgB();
		EtBCGfoaqKB();
		wUkCGIYFqRr();
		fOnCGp0DByc = new RelayCommand(wj5CGWW5E6a);
		gUTCGtaOr9R = new RelayCommand((object object_2) =>
		{
			(object_2 as Window)?.Close();
			CloseAction?.Invoke();
		});
	}

	private void xHQCGXFn0cm()
	{
		if (eL7Chmn5Vob == null)
		{
			return;
		}
		ColumnSectionDetailCreator rIeGj1CGeeN414bYGaB7 = new ColumnSectionDetailCreator(Bd1CGAxX0IS, uEECGF9maXI);
		List<List<FamilyInstance>> list = ((!uEECGF9maXI.GroupIdenticalColumns) ? eL7Chmn5Vob : rIeGj1CGeeN414bYGaB7.RBrCGjJvSk9(eL7Chmn5Vob));
		if (OnlyColumnsWithRebar)
		{
			list = list.Where((List<FamilyInstance> list_1) => list_1.Any((FamilyInstance familyInstance_0) => vL7CG0i8onv(familyInstance_0))).ToList();
		}
		PreviewGroups.Clear();
		foreach (List<FamilyInstance> item in list)
		{
			PreviewGroups.Add(new ColumnChainItem(item, qQDCGkr4Wbc));
		}
	}

	private bool vL7CG0i8onv(FamilyInstance familyInstance_0)
	{
		return new FilteredElementCollector(qQDCGkr4Wbc).OfClass(typeof(Rebar)).Cast<Rebar>().Any((Rebar r) => r.GetHostId() == familyInstance_0.Id);
	}

	public void CdHCG2LZYUE(List<List<FamilyInstance>> list_1)
	{
		eL7Chmn5Vob = list_1;
		xHQCGXFn0cm();
	}

	private void EtBCGfoaqKB()
	{
		List<ViewFamilyType> source = new FilteredElementCollector(qQDCGkr4Wbc).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().ToList();
		IOrderedEnumerable<ViewFamilyType> source2 = from x in source
			where x.ViewFamily == ViewFamily.Section
			orderby x.Name
			select x;
		SectionTypes = new ObservableCollection<ElementDisplayItem<ViewFamilyType>>(source2.Select((ViewFamilyType x) => new ElementDisplayItem<ViewFamilyType>(x.Name, x)));
		IOrderedEnumerable<ViewFamilyType> source3 = from x in source
			where x.ViewFamily == ViewFamily.Detail
			orderby x.Name
			select x;
		DetailTypes = new ObservableCollection<ElementDisplayItem<ViewFamilyType>>(source3.Select((ViewFamilyType x) => new ElementDisplayItem<ViewFamilyType>(x.Name, x)));
		if (!DetailTypes.Any())
		{
			foreach (ElementDisplayItem<ViewFamilyType> sectionType in SectionTypes)
			{
				DetailTypes.Add(sectionType);
			}
		}
		IOrderedEnumerable<View> source4 = from View x in new FilteredElementCollector(qQDCGkr4Wbc).OfClass(typeof(View))
			where x.IsTemplate
			orderby x.Name
			select x;
		Templates = new ObservableCollection<ElementDisplayItem<View>>(source4.Select((View x) => new ElementDisplayItem<View>(x.Name, x)));
		try
		{
			List<ElementType> list = (from ElementType x in new FilteredElementCollector(qQDCGkr4Wbc).OfClass(typeof(ElementType))
				where x.FamilyName == "Viewport" || x.FamilyName == "Viewport 1" || x.FamilyName.Contains("Viewport")
				orderby x.Name
				select x).ToList();
			ViewportTypes = new ObservableCollection<ElementType>(list);
			if (ViewportTypes.Count > 0)
			{
				ViewportTypes.FirstOrDefault();
			}
			else
			{
				TaskDialog.Show("Debug Warning", "No Viewport Types found by FamilyName!");
			}
			if (!string.IsNullOrEmpty(uEECGF9maXI.SelectedMcnViewportTypeName))
			{
				SelectedMcnViewportType = ViewportTypes.FirstOrDefault((ElementType elementType_1) => elementType_1.Name == uEECGF9maXI.SelectedMcnViewportTypeName);
			}
			if (SelectedMcnViewportType == null && ViewportTypes.Any())
			{
				ElementType elementType = ViewportTypes.FirstOrDefault((ElementType x) => x.Name.Contains("No Title") || x.Name.Contains("Không tiêu đề"));
				SelectedMcnViewportType = elementType ?? ViewportTypes[0];
			}
		}
		catch (Exception ex)
		{
			ViewportTypes = new ObservableCollection<ElementType>();
			TaskDialog.Show("Error", "Error loading Viewport Types: " + ex.Message);
		}
		if (!string.IsNullOrEmpty(uEECGF9maXI.SelectedLongitudinalViewTypeName))
		{
			SelectedLongitudinalType = SectionTypes.FirstOrDefault((ElementDisplayItem<ViewFamilyType> elementDisplayItem_5) => elementDisplayItem_5.Element.Name == uEECGF9maXI.SelectedLongitudinalViewTypeName);
		}
		if (SelectedLongitudinalType == null && SectionTypes.Any())
		{
			SelectedLongitudinalType = SectionTypes[0];
		}
		if (!string.IsNullOrEmpty(uEECGF9maXI.SelectedLongitudinalTemplateName))
		{
			SelectedLongitudinalTemplate = Templates.FirstOrDefault((ElementDisplayItem<View> elementDisplayItem_5) => elementDisplayItem_5.Element.Name == uEECGF9maXI.SelectedLongitudinalTemplateName);
		}
		if (SelectedLongitudinalTemplate == null && Templates.Any())
		{
			SelectedLongitudinalTemplate = Templates[0];
		}
		SelectedLongitudinalDirection = LongitudinalDirections.FirstOrDefault((ElementDisplayItem<ColumnLongitudinalDirection> elementDisplayItem_5) => elementDisplayItem_5.Element == uEECGF9maXI.LongitudinalDirection) ?? LongitudinalDirections[0];
		if (!string.IsNullOrEmpty(uEECGF9maXI.SelectedCrossSectionViewTypeName))
		{
			SelectedCrossSectionType = DetailTypes.FirstOrDefault((ElementDisplayItem<ViewFamilyType> elementDisplayItem_5) => elementDisplayItem_5.Element.Name == uEECGF9maXI.SelectedCrossSectionViewTypeName);
		}
		if (SelectedCrossSectionType == null && DetailTypes.Any())
		{
			SelectedCrossSectionType = DetailTypes[0];
		}
		if (!string.IsNullOrEmpty(uEECGF9maXI.SelectedCrossSectionTemplateName))
		{
			SelectedCrossSectionTemplate = Templates.FirstOrDefault((ElementDisplayItem<View> elementDisplayItem_5) => elementDisplayItem_5.Element.Name == uEECGF9maXI.SelectedCrossSectionTemplateName);
		}
		if (SelectedCrossSectionTemplate == null && Templates.Any())
		{
			SelectedCrossSectionTemplate = Templates[0];
		}
		if (!string.IsNullOrEmpty(uEECGF9maXI.SelectedMcnViewportTypeName))
		{
			SelectedMcnViewportType = ViewportTypes.FirstOrDefault((ElementType elementType_1) => elementType_1.Name == uEECGF9maXI.SelectedMcnViewportTypeName);
		}
		if (SelectedMcnViewportType == null && ViewportTypes.Any())
		{
			ElementType elementType2 = ViewportTypes.FirstOrDefault((ElementType x) => x.Name.Contains("No Title") || x.Name.Contains("Không tiêu đề"));
			SelectedMcnViewportType = elementType2 ?? ViewportTypes[0];
		}
	}

	private void wUkCGIYFqRr()
	{
		try
		{
			List<string> list = (from ViewSheet s in new FilteredElementCollector(qQDCGkr4Wbc).OfClass(typeof(ViewSheet))
				where s != null && !s.IsPlaceholder
				orderby s.SheetNumber
				select s.SheetNumber + " - " + s.Name).ToList();
			SheetNames = new ObservableCollection<string>(list);
			if (!string.IsNullOrEmpty(uEECGF9maXI.SelectedSheetName))
			{
				SelectedSheetName = SheetNames.FirstOrDefault((string string_2) => string_2 == uEECGF9maXI.SelectedSheetName);
			}
		}
		catch
		{
			SheetNames = new ObservableCollection<string>();
		}
	}

	private void F4cCGyTGNgB()
	{
		try
		{
			if (File.Exists(BOHCGYSfTnP))
			{
				string value = File.ReadAllText(BOHCGYSfTnP);
				uEECGF9maXI = JsonConvert.DeserializeObject<ColumnSectionDetailSettings>(value);
			}
		}
		catch
		{
		}
		if (uEECGF9maXI == null)
		{
			uEECGF9maXI = new ColumnSectionDetailSettings();
		}
	}

	private void xK5CGSjU2Wf()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(BOHCGYSfTnP);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(uEECGF9maXI, Formatting.Indented);
			File.WriteAllText(BOHCGYSfTnP, contents);
		}
		catch
		{
		}
	}

	private static void Log(string msg)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), "ColumnSectionDetail_Debug.log"), $"[{DateTime.Now:HH:mm:ss.fff}] {msg}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private void wj5CGWW5E6a(object object_2)
	{
		try
		{
			Log("VM.Run START");
			xK5CGSjU2Wf();
			Log("VM.Run SaveSettings OK");
			ColumnSectionDetailCreator rIeGj1CGeeN414bYGaB7 = new ColumnSectionDetailCreator(Bd1CGAxX0IS, uEECGF9maXI);
			List<ColumnChainItem> list = PreviewGroups.ToList();
			Log($"VM.Run chainsToProcess: {list.Count}");
			Dictionary<int, (ElementId, List<ElementId>)> dictionary = rIeGj1CGeeN414bYGaB7.grtCG9med6D(list);
			Log($"VM.Run service.Run OK, results: {dictionary.Count}");
			ElementId elementId = ElementId.InvalidElementId;
			if (PlaceOnSheet && !string.IsNullOrEmpty(SelectedSheetName) && dictionary.Any())
			{
				Log("VM.Run PlaceViewsOnSheet START");
				elementId = Ax5CG8C6vEv(dictionary);
				Log("VM.Run PlaceViewsOnSheet OK");
			}
			Log("VM.Run END SUCCESS");
			try
			{
				(object_2 as Window)?.Close();
				CloseAction?.Invoke();
			}
			catch
			{
			}
			if (elementId != ElementId.InvalidElementId)
			{
				if (TaskDialog.Show(Strings.Common_Dialog_Completed, "Đã tạo xong chi tiết và đặt lên Sheet.\nBạn có muốn mở Sheet ngay không?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes && qQDCGkr4Wbc.GetElement(elementId) is View activeView)
				{
					Bd1CGAxX0IS.ActiveView = activeView;
				}
			}
			else if (dictionary.Any())
			{
				TaskDialog.Show(Strings.Common_Dialog_Completed, "Đã hoàn tất tạo chi tiết cột.");
			}
		}
		catch (Exception ex)
		{
			Log($"VM.Run EXCEPTION: {ex}");
			try
			{
				(object_2 as Window)?.Close();
				CloseAction?.Invoke();
			}
			catch
			{
			}
			TaskDialog.Show("LỖI TẠO MẶT CẮT", ex.GetType().FullName + "\n" + ex.Message + "\n\nXem log: HtStructural\\Logs\\ColumnSectionDetail_Debug.log");
		}
	}

	private ElementId Ax5CG8C6vEv(Dictionary<int, (ElementId, List<ElementId>)> dictionary_0)
	{
		try
		{
			ViewSheet viewSheet = new FilteredElementCollector(qQDCGkr4Wbc).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().FirstOrDefault((ViewSheet viewSheet_0) => viewSheet_0.SheetNumber + " - " + viewSheet_0.Name == SelectedSheetName);
			if (viewSheet != null)
			{
				using (Transaction transaction = new Transaction(qQDCGkr4Wbc, "Đặt Views lên Sheet"))
				{
					transaction.Start();
					double num = ViewSpacing / 304.8;
					double num2 = McnSpacing / 304.8;
					double num3 = 1.0;
					double y = 1.5;
					List<Viewport> list = new List<Viewport>();
					Dictionary<int, (double, List<Viewport>)> dictionary = new Dictionary<int, (double, List<Viewport>)>();
					int num4 = 0;
					foreach (KeyValuePair<int, (ElementId, List<ElementId>)> item4 in dictionary_0.OrderBy((KeyValuePair<int, (ElementId mcd, List<ElementId> mcns)> x) => x.Key))
					{
						(ElementId, List<ElementId>) value = item4.Value;
						ElementId item = value.Item1;
						List<ElementId> item2 = value.Item2;
						double num5 = num3;
						if (item != ElementId.InvalidElementId && Viewport.CanAddViewToSheet(qQDCGkr4Wbc, viewSheet.Id, item))
						{
							Viewport viewport = Viewport.Create(qQDCGkr4Wbc, viewSheet.Id, item, new XYZ(num3, y, 0.0));
							list.Add(viewport);
							Outline boxOutline = viewport.GetBoxOutline();
							if (boxOutline != null)
							{
								double num6 = boxOutline.MaximumPoint.X - boxOutline.MinimumPoint.X;
								num5 = num3 + num6 / 2.0;
								num3 += num6 + num;
							}
						}
						if (item2 != null && item2.Any())
						{
							double num7 = num5 + num / 2.0;
							List<Viewport> list2 = new List<Viewport>();
							foreach (ElementId item5 in item2)
							{
								if (!(item5 == ElementId.InvalidElementId) && Viewport.CanAddViewToSheet(qQDCGkr4Wbc, viewSheet.Id, item5))
								{
									try
									{
										Viewport viewport2 = Viewport.Create(qQDCGkr4Wbc, viewSheet.Id, item5, new XYZ(num7, y, 0.0));
										if (SelectedMcnViewportType != null)
										{
											ElementId id = SelectedMcnViewportType.Id;
											if (id != ElementId.InvalidElementId && viewport2.GetTypeId() != id)
											{
												try
												{
													viewport2.ChangeTypeId(id);
												}
												catch
												{
												}
											}
										}
										list2.Add(viewport2);
										Outline boxOutline2 = viewport2.GetBoxOutline();
										if (boxOutline2 != null)
										{
											double num8 = num7 + (boxOutline2.MaximumPoint.X - boxOutline2.MinimumPoint.X) / 2.0;
											if (num8 + num > num3)
											{
												num3 = num8 + num;
											}
										}
									}
									catch
									{
									}
								}
							}
							dictionary[num4] = (num7, list2);
						}
						num4++;
					}
					double num9 = double.MaxValue;
					foreach (Viewport item6 in list)
					{
						Outline boxOutline3 = item6.GetBoxOutline();
						if (boxOutline3 != null)
						{
							double y2 = boxOutline3.MinimumPoint.Y;
							if (y2 < num9)
							{
								num9 = y2;
							}
						}
					}
					foreach (Viewport item7 in list)
					{
						Outline boxOutline4 = item7.GetBoxOutline();
						if (boxOutline4 != null)
						{
							double num10 = boxOutline4.MinimumPoint.Y - num9;
							if (Math.Abs(num10) > 1E-06)
							{
								XYZ boxCenter = item7.GetBoxCenter();
								item7.SetBoxCenter(new XYZ(boxCenter.X, boxCenter.Y - num10, 0.0));
							}
						}
					}
					foreach (KeyValuePair<int, (double, List<Viewport>)> item8 in dictionary)
					{
						List<Viewport> item3 = item8.Value.Item2;
						double num11 = num9;
						foreach (Viewport item9 in item3)
						{
							Outline boxOutline5 = item9.GetBoxOutline();
							if (boxOutline5 != null)
							{
								double num12 = boxOutline5.MaximumPoint.Y - boxOutline5.MinimumPoint.Y;
								double y3 = num11 + num12 / 2.0;
								XYZ boxCenter2 = item9.GetBoxCenter();
								item9.SetBoxCenter(new XYZ(boxCenter2.X, y3, 0.0));
								num11 += num12 + num2;
							}
						}
					}
					transaction.Commit();
					return viewSheet.Id;
				}
			}
			return ElementId.InvalidElementId;
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
		return ElementId.InvalidElementId;
	}

	[CompilerGenerated]
	private void cxECG5aIYWn(object object_2)
	{
		(object_2 as Window)?.Close();
		CloseAction?.Invoke();
	}

	[CompilerGenerated]
	private bool QcdCGuYH9bP(List<FamilyInstance> list_1)
	{
		return list_1.Any((FamilyInstance familyInstance_0) => vL7CG0i8onv(familyInstance_0));
	}

	[CompilerGenerated]
	private bool ULcCG1BYH7w(FamilyInstance familyInstance_0)
	{
		return vL7CG0i8onv(familyInstance_0);
	}

	[CompilerGenerated]
	private bool yJyCG7kJvmv(ElementType elementType_1)
	{
		return elementType_1.Name == uEECGF9maXI.SelectedMcnViewportTypeName;
	}

	[CompilerGenerated]
	private bool YTsCGO3la93(ElementDisplayItem<ViewFamilyType> elementDisplayItem_5)
	{
		return elementDisplayItem_5.Element.Name == uEECGF9maXI.SelectedLongitudinalViewTypeName;
	}

	[CompilerGenerated]
	private bool bp3CGq1apT6(ElementDisplayItem<View> elementDisplayItem_5)
	{
		return elementDisplayItem_5.Element.Name == uEECGF9maXI.SelectedLongitudinalTemplateName;
	}

	[CompilerGenerated]
	private bool wgcCGgKMe2R(ElementDisplayItem<ColumnLongitudinalDirection> elementDisplayItem_5)
	{
		return elementDisplayItem_5.Element == uEECGF9maXI.LongitudinalDirection;
	}

	[CompilerGenerated]
	private bool qtZCGaqbUCp(ElementDisplayItem<ViewFamilyType> elementDisplayItem_5)
	{
		return elementDisplayItem_5.Element.Name == uEECGF9maXI.SelectedCrossSectionViewTypeName;
	}

	[CompilerGenerated]
	private bool qWeCGKiq6Eu(ElementDisplayItem<View> elementDisplayItem_5)
	{
		return elementDisplayItem_5.Element.Name == uEECGF9maXI.SelectedCrossSectionTemplateName;
	}

	[CompilerGenerated]
	private bool yF5CGEBjeNF(ElementType elementType_1)
	{
		return elementType_1.Name == uEECGF9maXI.SelectedMcnViewportTypeName;
	}

	[CompilerGenerated]
	private bool L4DCG48BitE(string string_2)
	{
		return string_2 == uEECGF9maXI.SelectedSheetName;
	}

	[CompilerGenerated]
	private bool OCUCGohRsuG(ViewSheet viewSheet_0)
	{
		return viewSheet_0.SheetNumber + " - " + viewSheet_0.Name == SelectedSheetName;
	}

	internal static bool k8lSLpwknHlkFFXiFi2s()
	{
		return XH2SD1wkVGumaALguroR == null;
	}
}
