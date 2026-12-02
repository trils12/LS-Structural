using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ExportModelEtabs;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class ImportEtabsViewModel : INotifyPropertyChanged
{
	private readonly UIDocument x5VmtkRXc6G;

	private EtabsImportReader XPqmtAVAHF4;

	private EtabsExportData BVYmtFw4VUg;

	private bool r9PmtYisklV;

	private string OnDmtdBH2YL = "Chua ket noi";

	private string jqlmtpMH8Wq;

	private int yxSmtt0MnEO;

	private int PKnmtzLkyED;

	private int TnhmzVGhDpj;

	private int ucCmznos7sS;

	private int MFOmzsBumau;

	private int Wa1mzH5nHH2;

	private int RpumzU14ilq;

	private bool zxbmzLEpM26 = true;

	private bool MHemzCjnEJ4 = true;

	private bool mVLmzilbiGI = true;

	private bool lLOmzeFyoOb = true;

	private bool s55mzlGmDTg = true;

	private bool mNGmzMp08vH = true;

	private string gejmz9u5Sss = "San sang";

	private bool KQKmzxhO8d7;

	private ObservableCollection<EtabsSectionItem> u4hmzmmthHA = new ObservableCollection<EtabsSectionItem>();

	private ObservableCollection<EtabsSectionItem> Af8mzj196Ul = new ObservableCollection<EtabsSectionItem>();

	private ObservableCollection<EtabsSectionItem> YnSmzNXI4to = new ObservableCollection<EtabsSectionItem>();

	private ObservableCollection<EtabsSectionItem> PsemzcyVFRt = new ObservableCollection<EtabsSectionItem>();

	[CompilerGenerated]
	private List<string> nrsmzT9CAeJ = new List<string>();

	[CompilerGenerated]
	private List<string> ePJmz3k650T = new List<string>();

	[CompilerGenerated]
	private List<string> uxUmzZmGtZF = new List<string>();

	[CompilerGenerated]
	private List<string> wIamzP9A2u1 = new List<string>();

	private string PlfmzRFndme;

	private string BFHmzJPloRG;

	private string w3LmzDdlZIn;

	private string KxrmzbFJtL2;

	private string hKWmzvGmeYh;

	private ObservableCollection<string> F4OmzBu4jQx = new ObservableCollection<string>();

	private string ww5mzGhsERu;

	[CompilerGenerated]
	private Action k3Bmzh2tZcg;

	private bool AtGmzwPaKry = true;

	private bool JQImzQCVRTW = true;

	private bool BHamz6qMrVS = true;

	private bool Madmzrm6pUI = true;

	internal static object E07XtG6rltHckhYq8eKe;

	public bool IsConnected
	{
		get
		{
			return r9PmtYisklV;
		}
		set
		{
			r9PmtYisklV = value;
			BUHmto1mmEM("IsConnected");
			BUHmto1mmEM("CanImport");
		}
	}

	public string ConnectionStatus
	{
		get
		{
			return OnDmtdBH2YL;
		}
		set
		{
			OnDmtdBH2YL = value;
			BUHmto1mmEM("ConnectionStatus");
		}
	}

	public string ModelFileName
	{
		get
		{
			return jqlmtpMH8Wq;
		}
		set
		{
			jqlmtpMH8Wq = value;
			BUHmto1mmEM("ModelFileName");
		}
	}

	public int GridCount
	{
		get
		{
			return yxSmtt0MnEO;
		}
		set
		{
			yxSmtt0MnEO = value;
			BUHmto1mmEM("GridCount");
		}
	}

	public int StoryCount
	{
		get
		{
			return PKnmtzLkyED;
		}
		set
		{
			PKnmtzLkyED = value;
			BUHmto1mmEM("StoryCount");
		}
	}

	public int ColumnCount
	{
		get
		{
			return TnhmzVGhDpj;
		}
		set
		{
			TnhmzVGhDpj = value;
			BUHmto1mmEM("ColumnCount");
		}
	}

	public int BeamCount
	{
		get
		{
			return ucCmznos7sS;
		}
		set
		{
			ucCmznos7sS = value;
			BUHmto1mmEM("BeamCount");
		}
	}

	public int WallCount
	{
		get
		{
			return MFOmzsBumau;
		}
		set
		{
			MFOmzsBumau = value;
			BUHmto1mmEM("WallCount");
		}
	}

	public int FloorCount
	{
		get
		{
			return Wa1mzH5nHH2;
		}
		set
		{
			Wa1mzH5nHH2 = value;
			BUHmto1mmEM("FloorCount");
		}
	}

	public int SectionCount
	{
		get
		{
			return RpumzU14ilq;
		}
		set
		{
			RpumzU14ilq = value;
			BUHmto1mmEM("SectionCount");
		}
	}

	public bool ImportGrids
	{
		get
		{
			return zxbmzLEpM26;
		}
		set
		{
			zxbmzLEpM26 = value;
			BUHmto1mmEM("ImportGrids");
		}
	}

	public bool ImportLevels
	{
		get
		{
			return MHemzCjnEJ4;
		}
		set
		{
			MHemzCjnEJ4 = value;
			BUHmto1mmEM("ImportLevels");
		}
	}

	public bool ImportColumns
	{
		get
		{
			return mVLmzilbiGI;
		}
		set
		{
			mVLmzilbiGI = value;
			BUHmto1mmEM("ImportColumns");
		}
	}

	public bool ImportWalls
	{
		get
		{
			return lLOmzeFyoOb;
		}
		set
		{
			lLOmzeFyoOb = value;
			BUHmto1mmEM("ImportWalls");
		}
	}

	public bool ImportBeams
	{
		get
		{
			return s55mzlGmDTg;
		}
		set
		{
			s55mzlGmDTg = value;
			BUHmto1mmEM("ImportBeams");
		}
	}

	public bool ImportFloors
	{
		get
		{
			return mNGmzMp08vH;
		}
		set
		{
			mNGmzMp08vH = value;
			BUHmto1mmEM("ImportFloors");
		}
	}

	public string StatusMessage
	{
		get
		{
			return gejmz9u5Sss;
		}
		set
		{
			gejmz9u5Sss = value;
			BUHmto1mmEM("StatusMessage");
		}
	}

	public bool IsBusy
	{
		get
		{
			return KQKmzxhO8d7;
		}
		set
		{
			KQKmzxhO8d7 = value;
			BUHmto1mmEM("IsBusy");
			BUHmto1mmEM("CanImport");
		}
	}

	public bool CanImport
	{
		get
		{
			if (!IsConnected)
			{
				return false;
			}
			return !IsBusy;
		}
	}

	public ObservableCollection<EtabsSectionItem> ColumnMappings
	{
		get
		{
			return u4hmzmmthHA;
		}
		set
		{
			u4hmzmmthHA = value;
			BUHmto1mmEM("ColumnMappings");
		}
	}

	public ObservableCollection<EtabsSectionItem> BeamMappings
	{
		get
		{
			return Af8mzj196Ul;
		}
		set
		{
			Af8mzj196Ul = value;
			BUHmto1mmEM("BeamMappings");
		}
	}

	public ObservableCollection<EtabsSectionItem> WallMappings
	{
		get
		{
			return YnSmzNXI4to;
		}
		set
		{
			YnSmzNXI4to = value;
			BUHmto1mmEM("WallMappings");
		}
	}

	public ObservableCollection<EtabsSectionItem> FloorMappings
	{
		get
		{
			return PsemzcyVFRt;
		}
		set
		{
			PsemzcyVFRt = value;
			BUHmto1mmEM("FloorMappings");
		}
	}

	public List<string> RevitColumnFamilies
	{
		[CompilerGenerated]
		get
		{
			return nrsmzT9CAeJ;
		}
		[CompilerGenerated]
		set
		{
			nrsmzT9CAeJ = value;
		}
	}

	public List<string> RevitBeamFamilies
	{
		[CompilerGenerated]
		get
		{
			return ePJmz3k650T;
		}
		[CompilerGenerated]
		set
		{
			ePJmz3k650T = value;
		}
	}

	public List<string> RevitWallTypes
	{
		[CompilerGenerated]
		get
		{
			return uxUmzZmGtZF;
		}
		[CompilerGenerated]
		set
		{
			uxUmzZmGtZF = value;
		}
	}

	public List<string> RevitFloorTypes
	{
		[CompilerGenerated]
		get
		{
			return wIamzP9A2u1;
		}
		[CompilerGenerated]
		set
		{
			wIamzP9A2u1 = value;
		}
	}

	public string SelectedColumnFamily
	{
		get
		{
			return PlfmzRFndme;
		}
		set
		{
			PlfmzRFndme = value;
			BUHmto1mmEM("SelectedColumnFamily");
		}
	}

	public string SelectedBeamFamily
	{
		get
		{
			return BFHmzJPloRG;
		}
		set
		{
			BFHmzJPloRG = value;
			BUHmto1mmEM("SelectedBeamFamily");
		}
	}

	public string SelectedWallBaseType
	{
		get
		{
			return w3LmzDdlZIn;
		}
		set
		{
			w3LmzDdlZIn = value;
			BUHmto1mmEM("SelectedWallBaseType");
		}
	}

	public string SelectedFloorBaseType
	{
		get
		{
			return KxrmzbFJtL2;
		}
		set
		{
			KxrmzbFJtL2 = value;
			BUHmto1mmEM("SelectedFloorBaseType");
		}
	}

	public string PreviewSectionsStatus
	{
		get
		{
			return hKWmzvGmeYh;
		}
		set
		{
			hKWmzvGmeYh = value;
			BUHmto1mmEM("PreviewSectionsStatus");
		}
	}

	public ObservableCollection<string> StoryNames
	{
		get
		{
			return F4OmzBu4jQx;
		}
		set
		{
			F4OmzBu4jQx = value;
			BUHmto1mmEM("StoryNames");
		}
	}

	public string SelectedStory
	{
		get
		{
			return ww5mzGhsERu;
		}
		set
		{
			ww5mzGhsERu = value;
			BUHmto1mmEM("SelectedStory");
			BUHmto1mmEM("SelectedStoryChanged");
		}
	}

	public bool ShowColumns
	{
		get
		{
			return AtGmzwPaKry;
		}
		set
		{
			AtGmzwPaKry = value;
			BUHmto1mmEM("ShowColumns");
			k3Bmzh2tZcg?.Invoke();
		}
	}

	public bool ShowBeams
	{
		get
		{
			return JQImzQCVRTW;
		}
		set
		{
			JQImzQCVRTW = value;
			BUHmto1mmEM("ShowBeams");
			k3Bmzh2tZcg?.Invoke();
		}
	}

	public bool ShowWalls
	{
		get
		{
			return BHamz6qMrVS;
		}
		set
		{
			BHamz6qMrVS = value;
			BUHmto1mmEM("ShowWalls");
			k3Bmzh2tZcg?.Invoke();
		}
	}

	public bool ShowFloors
	{
		get
		{
			return Madmzrm6pUI;
		}
		set
		{
			Madmzrm6pUI = value;
			BUHmto1mmEM("ShowFloors");
			k3Bmzh2tZcg?.Invoke();
		}
	}

	public EtabsExportData ImportData
	{
		get
		{
			return BVYmtFw4VUg;
		}
		set
		{
			BVYmtFw4VUg = value;
			BUHmto1mmEM("ImportData");
		}
	}

	public event Action SelectedStoryChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = k3Bmzh2tZcg;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref k3Bmzh2tZcg, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = k3Bmzh2tZcg;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref k3Bmzh2tZcg, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ImportEtabsViewModel(UIDocument uidocument_1)
	{
		x5VmtkRXc6G = uidocument_1 ?? throw new ArgumentNullException("uiDoc");
		XPqmtAVAHF4 = new EtabsImportReader();
	}

	public (double, double)? TTUmtOL9Kgl()
	{
		if (string.IsNullOrEmpty(ww5mzGhsERu) || ww5mzGhsERu == "Tất cả" || BVYmtFw4VUg?.Stories == null)
		{
			return null;
		}
		List<EtabsStoryInfo> list = BVYmtFw4VUg.Stories.OrderBy((EtabsStoryInfo s) => s.Elevation).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			if (list[num].Name == ww5mzGhsERu)
			{
				double elevation = list[num].Elevation;
				return ((num <= 0) ? 0.0 : list[num - 1].Elevation, elevation);
			}
		}
		return null;
	}

	public void W7ymtq7Mojf()
	{
		try
		{
			IsBusy = true;
			StatusMessage = "Dang ket noi ETABS...";
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			XPqmtAVAHF4 = new EtabsImportReader();
			if (XPqmtAVAHF4.OLymtc8aEYe())
			{
				IsConnected = true;
				ModelFileName = XPqmtAVAHF4.ModelFileName;
				ConnectionStatus = "Da ket noi: " + ModelFileName;
				StatusMessage = "Dang doc du lieu...";
				BVYmtFw4VUg = XPqmtAVAHF4.gfTmtTbhwcZ();
				ImportData = BVYmtFw4VUg;
				GridCount = BVYmtFw4VUg.Grids?.Count ?? 0;
				StoryCount = BVYmtFw4VUg.Stories?.Count ?? 0;
				List<EtabsFrameInfo> frames = BVYmtFw4VUg.Frames;
				ColumnCount = ((frames != null) ? Enumerable.Count(frames, (EtabsFrameInfo f) => f.FrameType == "Column") : 0);
				List<EtabsFrameInfo> frames2 = BVYmtFw4VUg.Frames;
				BeamCount = ((frames2 != null) ? Enumerable.Count(frames2, (EtabsFrameInfo f) => f.FrameType == "Beam") : 0);
				List<EtabsAreaInfo> areas = BVYmtFw4VUg.Areas;
				WallCount = ((areas != null) ? Enumerable.Count(areas, (EtabsAreaInfo a) => a.AreaType == "Wall") : 0);
				List<EtabsAreaInfo> areas2 = BVYmtFw4VUg.Areas;
				FloorCount = ((areas2 != null) ? Enumerable.Count(areas2, (EtabsAreaInfo a) => a.AreaType == "Floor") : 0);
				SectionCount = (BVYmtFw4VUg.FrameSections?.Count ?? 0) + (BVYmtFw4VUg.AreaSections?.Count ?? 0);
				Ki2mtKfYByZ();
				MVmmt4O9EN6();
				StatusMessage = $"Doc xong: {GridCount} Grid, {StoryCount} Level, {ColumnCount} Cot, {BeamCount} Dam, {WallCount} Vach, {FloorCount} San";
			}
			else
			{
				IsConnected = false;
				ConnectionStatus = "Khong tim thay ETABS dang chay!";
				StatusMessage = "Ket noi that bai. Vui long mo ETABS truoc.";
			}
		}
		catch (Exception ex)
		{
			ConnectionStatus = "Loi: " + ex.Message;
			StatusMessage = "Loi: " + ex.Message;
		}
		finally
		{
			IsBusy = false;
		}
	}

	public EtabsImportOptions RM8mtgpuL7L()
	{
		return new EtabsImportOptions
		{
			ImportGrids = ImportGrids,
			ImportLevels = ImportLevels,
			ImportColumns = ImportColumns,
			ImportWalls = ImportWalls,
			ImportBeams = ImportBeams,
			ImportFloors = ImportFloors,
			SelectedColumnFamily = SelectedColumnFamily,
			SelectedBeamFamily = SelectedBeamFamily,
			SelectedWallType = SelectedWallBaseType,
			SelectedFloorType = SelectedFloorBaseType
		};
	}

	public EtabsExportData WcvmtainPyr()
	{
		return BVYmtFw4VUg;
	}

	private void Ki2mtKfYByZ()
	{
		Document document = x5VmtkRXc6G.Document;
		List<string> list = (from n in (from FamilySymbol s in new FilteredElementCollector(document).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralColumns)
				select s.FamilyName).Distinct()
			orderby n
			select n).ToList();
		List<string> list2 = (from n in (from FamilySymbol s in new FilteredElementCollector(document).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralFraming)
				select s.FamilyName).Distinct()
			orderby n
			select n).ToList();
		List<string> list3 = (from WallType wt in new FilteredElementCollector(document).OfClass(typeof(WallType))
			where wt.Kind == WallKind.Basic
			select wt.Name into n
			orderby n
			select n).ToList();
		List<string> list4 = (from FloorType ft in new FilteredElementCollector(document).OfClass(typeof(FloorType))
			select ft.Name into n
			orderby n
			select n).ToList();
		RevitColumnFamilies = list;
		RevitBeamFamilies = list2;
		RevitWallTypes = list3;
		RevitFloorTypes = list4;
		SelectedColumnFamily = list.FirstOrDefault();
		SelectedBeamFamily = list2.FirstOrDefault();
		SelectedWallBaseType = list3.FirstOrDefault();
		SelectedFloorBaseType = list4.FirstOrDefault();
		BUHmto1mmEM("RevitColumnFamilies");
		BUHmto1mmEM("RevitBeamFamilies");
		BUHmto1mmEM("RevitWallTypes");
		BUHmto1mmEM("RevitFloorTypes");
		ObservableCollection<EtabsSectionItem> observableCollection = new ObservableCollection<EtabsSectionItem>();
		ObservableCollection<EtabsSectionItem> observableCollection2 = new ObservableCollection<EtabsSectionItem>();
		if (BVYmtFw4VUg?.FrameSections != null)
		{
			foreach (EtabsSectionInfo frameSection in BVYmtFw4VUg.FrameSections)
			{
				bool flag = HGumtEkjKDY(frameSection.Name);
				EtabsSectionItem item = new EtabsSectionItem
				{
					EtabsName = frameSection.Name,
					Dimensions = frameSection.DimensionDisplay
				};
				if (!flag)
				{
					observableCollection2.Add(item);
				}
				else
				{
					observableCollection.Add(item);
				}
			}
		}
		ColumnMappings = observableCollection;
		BeamMappings = observableCollection2;
		ObservableCollection<EtabsSectionItem> observableCollection3 = new ObservableCollection<EtabsSectionItem>();
		ObservableCollection<EtabsSectionItem> observableCollection4 = new ObservableCollection<EtabsSectionItem>();
		if (BVYmtFw4VUg?.AreaSections != null)
		{
			foreach (EtabsAreaSectionInfo JigvFTs7ad2 in BVYmtFw4VUg.AreaSections)
			{
				bool num = BVYmtFw4VUg.Areas?.Any((EtabsAreaInfo a) => a.SectionName == JigvFTs7ad2.Name && a.AreaType == "Wall") ?? false;
				bool flag2 = BVYmtFw4VUg.Areas?.Any((EtabsAreaInfo a) => a.SectionName == JigvFTs7ad2.Name && a.AreaType == "Floor") ?? false;
				string dimensions = $"{Math.Round(JigvFTs7ad2.Thickness * 1000.0, 0)}mm";
				if (num)
				{
					observableCollection3.Add(new EtabsSectionItem
					{
						EtabsName = JigvFTs7ad2.Name,
						Dimensions = dimensions
					});
				}
				if (flag2)
				{
					observableCollection4.Add(new EtabsSectionItem
					{
						EtabsName = JigvFTs7ad2.Name,
						Dimensions = dimensions
					});
				}
			}
		}
		WallMappings = observableCollection3;
		FloorMappings = observableCollection4;
	}

	private bool HGumtEkjKDY(string string_9)
	{
		if (string.IsNullOrEmpty(string_9))
		{
			return false;
		}
		char c = string_9.TrimStart()[0];
		if (c == 'C')
		{
			return true;
		}
		return c == 'c';
	}

	private void MVmmt4O9EN6()
	{
		ObservableCollection<string> observableCollection = new ObservableCollection<string> { "Tất cả" };
		if (BVYmtFw4VUg?.Stories != null)
		{
			foreach (EtabsStoryInfo item in BVYmtFw4VUg.Stories.OrderByDescending((EtabsStoryInfo s) => s.Elevation))
			{
				observableCollection.Add(item.Name);
			}
		}
		StoryNames = observableCollection;
		SelectedStory = "Tất cả";
	}

	protected void BUHmto1mmEM([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool LgtdH46rMTn3NSFFshMi()
	{
		return E07XtG6rltHckhYq8eKe == null;
	}
}
