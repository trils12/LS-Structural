using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class StripModelingViewModel : ObservableObject
{
	private readonly Document i7emymS6khk;

	private bool dx9myj1ojU1;

	private string M8FmyNNRJtk;

	[CompilerGenerated]
	private readonly ObservableCollection<string> x6Amycmofow = new ObservableCollection<string> { "ETABS", "SAFE" };

	private string TjAmyT1G9DI = "ETABS";

	[CompilerGenerated]
	private readonly ObservableCollection<EtabsProcessItem> jgHmy37ttbj = new ObservableCollection<EtabsProcessItem>();

	private EtabsProcessItem VAvmyZlvV3v;

	[CompilerGenerated]
	private readonly ObservableCollection<string> BewmyP25ivW = new ObservableCollection<string>();

	private string kxUmyRqYc0v;

	private string vFUmyJGBjTo = "Tributary Gapless (L/2)";

	[CompilerGenerated]
	private readonly List<string> d2JmyDH2ZcR = new List<string> { "Tributary Gapless (L/2)", "Design ACI 318 (L/4)", "Đài Móng Cọc (Pile Cap)", "Manual (Nhập tay)" };

	private double cuvmyb9lT6q = 1000.0;

	private string pojmyvlpxq6 = "A";

	[CompilerGenerated]
	private readonly ObservableCollection<string> xi8myBvWjUk = new ObservableCollection<string> { "A", "B" };

	private bool jjCmyGZvhXO;

	private bool CoGmyhgDosJ = true;

	private double L4ZmywCTOgf;

	private bool uPomyQ2HUlv = true;

	private bool Bfumy6jW6X6 = true;

	private int AiRmyr0wNI8 = 4;

	[CompilerGenerated]
	private readonly List<int> EQVmyXGNLfg = new List<int> { 1, 2, 3, 4 };

	[CompilerGenerated]
	private readonly Dictionary<string, string> MCPmy0ewTj3 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private string aCqmy2Opc76 = "AS";

	private bool QtkmyfmfJLi = true;

	private bool KMJmyIndksa = true;

	private bool NGqmyyc04rn = true;

	private bool xtkmySf6suR = true;

	private bool u0ZmyWwUDo2 = true;

	private bool DtXmy8aYP0N = true;

	private double LtTmy5dZA6i = 1.0;

	private bool cR7myuViWCR = true;

	private bool v8lmy1VuMm6 = true;

	[CompilerGenerated]
	private readonly Dictionary<string, EtabsGeometrySnapshot> AAfmy7ZEfkD = new Dictionary<string, EtabsGeometrySnapshot>();

	[CompilerGenerated]
	private readonly ICommand PdGmyOGaQ4v;

	[CompilerGenerated]
	private readonly ICommand WCtmyqpG3T7;

	[CompilerGenerated]
	private readonly ICommand EMBmygtANiC;

	[CompilerGenerated]
	private readonly ICommand edmmyakDlUS;

	[CompilerGenerated]
	private readonly ICommand rQImyKZWrhQ;

	[CompilerGenerated]
	private readonly ICommand qwxmyEMSaWk;

	[CompilerGenerated]
	private readonly ICommand ULVmy4GSx0q;

	public Action qa2myoAJjsg;

	public Action<System.Windows.Point?, System.Windows.Point?> qnOmykZVB6w;

	internal static object nqgWlo6BkMPLvB1rONk2;

	public bool IsEtabsConnected
	{
		get
		{
			return dx9myj1ojU1;
		}
		private set
		{
			dx9myj1ojU1 = value;
			OnPropertyChanged("IsEtabsConnected");
		}
	}

	public string ConnectedEtabsFile
	{
		get
		{
			return M8FmyNNRJtk;
		}
		set
		{
			M8FmyNNRJtk = value;
			OnPropertyChanged("ConnectedEtabsFile");
		}
	}

	public ObservableCollection<string> SoftwareTypes
	{
		[CompilerGenerated]
		get
		{
			return x6Amycmofow;
		}
	}

	public string SelectedSoftwareType
	{
		get
		{
			return TjAmyT1G9DI;
		}
		set
		{
			TjAmyT1G9DI = value;
			OnPropertyChanged("SelectedSoftwareType");
		}
	}

	public ObservableCollection<EtabsProcessItem> CsiInstances
	{
		[CompilerGenerated]
		get
		{
			return jgHmy37ttbj;
		}
	}

	public EtabsProcessItem SelectedCsiInstance
	{
		get
		{
			return VAvmyZlvV3v;
		}
		set
		{
			VAvmyZlvV3v = value;
			OnPropertyChanged("SelectedCsiInstance");
		}
	}

	public ObservableCollection<string> Stories
	{
		[CompilerGenerated]
		get
		{
			return BewmyP25ivW;
		}
	}

	public string SelectedStory
	{
		get
		{
			return kxUmyRqYc0v;
		}
		set
		{
			kxUmyRqYc0v = value;
			OnPropertyChanged("SelectedStory");
			OnPropertyChanged("SelectedStoryOverrideName");
			OnPropertyChanged("BeamGeometries");
			OnPropertyChanged("ColumnGeometries");
			OnPropertyChanged("SlabGeometries");
			OnPropertyChanged("GridXs");
			OnPropertyChanged("GridXNames");
			OnPropertyChanged("GridYs");
			OnPropertyChanged("GridYNames");
			OnPropertyChanged("DrawnStrips");
			qa2myoAJjsg?.Invoke();
		}
	}

	public List<string> StripAlgorithms
	{
		[CompilerGenerated]
		get
		{
			return d2JmyDH2ZcR;
		}
	}

	public string SelectedAlgorithm
	{
		get
		{
			return vFUmyJGBjTo;
		}
		set
		{
			vFUmyJGBjTo = value;
			OnPropertyChanged("SelectedAlgorithm");
			OnPropertyChanged("IsManualMode");
		}
	}

	public bool IsManualMode => SelectedAlgorithm == "Manual (Nhập tay)";

	public double ManualWidth
	{
		get
		{
			return cuvmyb9lT6q;
		}
		set
		{
			cuvmyb9lT6q = value;
			OnPropertyChanged("ManualWidth");
		}
	}

	public string SelectedLayer
	{
		get
		{
			return pojmyvlpxq6;
		}
		set
		{
			pojmyvlpxq6 = value;
			OnPropertyChanged("SelectedLayer");
		}
	}

	public ObservableCollection<string> Layers
	{
		[CompilerGenerated]
		get
		{
			return xi8myBvWjUk;
		}
	}

	public bool IsMiddleStrip
	{
		get
		{
			return jjCmyGZvhXO;
		}
		set
		{
			jjCmyGZvhXO = value;
			OnPropertyChanged("IsMiddleStrip");
		}
	}

	public bool AvoidBeams
	{
		get
		{
			return CoGmyhgDosJ;
		}
		set
		{
			CoGmyhgDosJ = value;
			OnPropertyChanged("AvoidBeams");
		}
	}

	public double AvoidBeamClearance
	{
		get
		{
			return L4ZmywCTOgf;
		}
		set
		{
			L4ZmywCTOgf = ((value < 0.0) ? 0.0 : value);
			OnPropertyChanged("AvoidBeamClearance");
		}
	}

	public bool SplitAtBeams
	{
		get
		{
			return uPomyQ2HUlv;
		}
		set
		{
			uPomyQ2HUlv = value;
			OnPropertyChanged("SplitAtBeams");
		}
	}

	public bool IncludeStoryName
	{
		get
		{
			return Bfumy6jW6X6;
		}
		set
		{
			Bfumy6jW6X6 = value;
			OnPropertyChanged("IncludeStoryName");
			KtBmyHA23Qh();
		}
	}

	public int SuffixLength
	{
		get
		{
			return AiRmyr0wNI8;
		}
		set
		{
			AiRmyr0wNI8 = value;
			OnPropertyChanged("SuffixLength");
			KtBmyHA23Qh();
		}
	}

	public List<int> SuffixLengthOptions
	{
		[CompilerGenerated]
		get
		{
			return EQVmyXGNLfg;
		}
	}

	public Dictionary<string, string> StoryNameOverrides
	{
		[CompilerGenerated]
		get
		{
			return MCPmy0ewTj3;
		}
	}

	public string SelectedStoryOverrideName
	{
		get
		{
			if (SelectedStory == null)
			{
				return "";
			}
			if (!StoryNameOverrides.ContainsKey(SelectedStory))
			{
				StoryNameOverrides[SelectedStory] = f11myU8Chrv(SelectedStory);
			}
			return StoryNameOverrides[SelectedStory];
		}
		set
		{
			if (SelectedStory != null)
			{
				StoryNameOverrides[SelectedStory] = value;
				OnPropertyChanged("SelectedStoryOverrideName");
				KtBmyHA23Qh();
			}
		}
	}

	public string StripPrefix
	{
		get
		{
			return aCqmy2Opc76;
		}
		set
		{
			aCqmy2Opc76 = value;
			OnPropertyChanged("StripPrefix");
			KtBmyHA23Qh();
		}
	}

	public bool ShowBeams
	{
		get
		{
			return QtkmyfmfJLi;
		}
		set
		{
			QtkmyfmfJLi = value;
			OnPropertyChanged("ShowBeams");
			qa2myoAJjsg?.Invoke();
		}
	}

	public bool ShowColumns
	{
		get
		{
			return KMJmyIndksa;
		}
		set
		{
			KMJmyIndksa = value;
			OnPropertyChanged("ShowColumns");
			qa2myoAJjsg?.Invoke();
		}
	}

	public bool ShowSlabs
	{
		get
		{
			return NGqmyyc04rn;
		}
		set
		{
			NGqmyyc04rn = value;
			OnPropertyChanged("ShowSlabs");
			qa2myoAJjsg?.Invoke();
		}
	}

	public bool ShowGrids
	{
		get
		{
			return xtkmySf6suR;
		}
		set
		{
			xtkmySf6suR = value;
			OnPropertyChanged("ShowGrids");
			qa2myoAJjsg?.Invoke();
		}
	}

	public bool ShowStripA
	{
		get
		{
			return u0ZmyWwUDo2;
		}
		set
		{
			u0ZmyWwUDo2 = value;
			OnPropertyChanged("ShowStripA");
			qa2myoAJjsg?.Invoke();
		}
	}

	public bool ShowStripB
	{
		get
		{
			return DtXmy8aYP0N;
		}
		set
		{
			DtXmy8aYP0N = value;
			OnPropertyChanged("ShowStripB");
			qa2myoAJjsg?.Invoke();
		}
	}

	public double AutoStripStep
	{
		get
		{
			return LtTmy5dZA6i;
		}
		set
		{
			LtTmy5dZA6i = value;
			OnPropertyChanged("AutoStripStep");
		}
	}

	public bool AutoStripDirectionX
	{
		get
		{
			return cR7myuViWCR;
		}
		set
		{
			cR7myuViWCR = value;
			OnPropertyChanged("AutoStripDirectionX");
		}
	}

	public bool AutoStripDirectionY
	{
		get
		{
			return v8lmy1VuMm6;
		}
		set
		{
			v8lmy1VuMm6 = value;
			OnPropertyChanged("AutoStripDirectionY");
		}
	}

	public Dictionary<string, EtabsGeometrySnapshot> Geometries
	{
		[CompilerGenerated]
		get
		{
			return AAfmy7ZEfkD;
		}
	}

	private EtabsGeometrySnapshot CurrentCache
	{
		get
		{
			if (SelectedStory == null || !Geometries.ContainsKey(SelectedStory))
			{
				return new EtabsGeometrySnapshot();
			}
			return Geometries[SelectedStory];
		}
	}

	public List<EtabsBeamGeometry> BeamGeometries => CurrentCache.BeamGeometries;

	public List<EtabsColumnGeometry> ColumnGeometries => CurrentCache.ColumnGeometries;

	public List<EtabsSlabGeometry> SlabGeometries => CurrentCache.SlabGeometries;

	public List<double> GridXs => CurrentCache.GridXs;

	public List<string> GridXNames => CurrentCache.GridXNames;

	public List<double> GridYs => CurrentCache.GridYs;

	public List<string> GridYNames => CurrentCache.GridYNames;

	public ObservableCollection<StripModelingData> DrawnStrips => CurrentCache.DrawnStrips;

	public ICommand ConnectCommand
	{
		[CompilerGenerated]
		get
		{
			return PdGmyOGaQ4v;
		}
	}

	public ICommand ScanInstancesCommand
	{
		[CompilerGenerated]
		get
		{
			return WCtmyqpG3T7;
		}
	}

	public ICommand ImportGeometryCommand
	{
		[CompilerGenerated]
		get
		{
			return EMBmygtANiC;
		}
	}

	public ICommand ModelToEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return edmmyakDlUS;
		}
	}

	public ICommand DeleteEtabsStripsCommand
	{
		[CompilerGenerated]
		get
		{
			return rQImyKZWrhQ;
		}
	}

	public ICommand ClearStripsCommand
	{
		[CompilerGenerated]
		get
		{
			return qwxmyEMSaWk;
		}
	}

	public ICommand AutoGenerateStripsCommand
	{
		[CompilerGenerated]
		get
		{
			return ULVmy4GSx0q;
		}
	}

	public void KtBmyHA23Qh()
	{
		int num = 1;
		int num2 = 1;
		string text = $"D{SuffixLength}";
		foreach (string story in Stories)
		{
			if (!Geometries.TryGetValue(story, out var value))
			{
				continue;
			}
			string text2 = "";
			if (IncludeStoryName)
			{
				if (!StoryNameOverrides.ContainsKey(story))
				{
					StoryNameOverrides[story] = f11myU8Chrv(story);
				}
				text2 = StoryNameOverrides[story].Replace(" ", "") + "_";
			}
			int num3 = 1;
			int num4 = 1;
			foreach (StripModelingData drawnStrip in value.DrawnStrips)
			{
				string text3 = (string.IsNullOrWhiteSpace(StripPrefix) ? "AS" : StripPrefix);
				string text4 = ((drawnStrip.Layer == "B") ? "B" : "A");
				if (IncludeStoryName)
				{
					if (!(text4 == "A"))
					{
						drawnStrip.StripName = text2 + text3 + "B_" + num4.ToString(text);
						num4++;
					}
					else
					{
						drawnStrip.StripName = text2 + text3 + "A_" + num3.ToString(text);
						num3++;
					}
				}
				else if (!(text4 == "A"))
				{
					drawnStrip.StripName = text3 + "B_" + num2.ToString(text);
					num2++;
				}
				else
				{
					drawnStrip.StripName = text3 + "A_" + num.ToString(text);
					num++;
				}
			}
		}
		qa2myoAJjsg?.Invoke();
	}

	private string f11myU8Chrv(string string_5)
	{
		if (!string.IsNullOrWhiteSpace(string_5))
		{
			string text = string_5.ToUpper().Trim();
			if (text == "BASE")
			{
				return "BASE";
			}
			string text2 = new string(text.Where(char.IsDigit).ToArray());
			string text3 = "";
			if (text.Contains("TẦNG") || text.Contains("TANG"))
			{
				text3 = ((!text.Contains("HẦM") && !text.Contains("HAM")) ? "T" : "B");
			}
			else if (text.Contains("LẦU") || text.Contains("LAU"))
			{
				text3 = "L";
			}
			else if (!text.Contains("LEVEL"))
			{
				if (!text.Contains("STORY"))
				{
					if (!text.Contains("BASEMENT") && !text.Contains("HẦM") && !text.Contains("HAM"))
					{
						if (text.Contains("ROOF"))
						{
							return "ROOF";
						}
					}
					else
					{
						text3 = "B";
					}
				}
				else
				{
					text3 = "S";
				}
			}
			else
			{
				text3 = "L";
			}
			if (!string.IsNullOrEmpty(text2))
			{
				if (string.IsNullOrEmpty(text3))
				{
					char c = text.FirstOrDefault((char c2) => char.IsLetter(c2));
					text3 = ((c != '\0') ? c.ToString() : "ST");
				}
				return text3 + text2;
			}
			return SfamyLorAGI(text);
		}
		return "";
	}

	private string SfamyLorAGI(string string_5)
	{
		string text = string_5.Replace(" ", "");
		string[] array = new string[17]
		{
			"À", "Á", "Â", "Ã", "È", "É", "Ê", "Ì", "Í", "Ò",
			"Ó", "Ô", "Õ", "Ù", "Ú", "Ý", "Đ"
		};
		string[] array2 = new string[17]
		{
			"A", "A", "A", "A", "E", "E", "E", "I", "I", "O",
			"O", "O", "O", "U", "U", "Y", "D"
		};
		for (int i = 0; i < array.Length; i++)
		{
			text = text.Replace(array[i], array2[i]);
		}
		return text;
	}

	public StripModelingViewModel(Document document_1)
	{
		i7emymS6khk = document_1;
		PdGmyOGaQ4v = new RelayCommand(pIWmyiC8cvZ);
		WCtmyqpG3T7 = new RelayCommand(xd0myCOensE);
		EMBmygtANiC = new RelayCommand(bO2myebZd3A);
		edmmyakDlUS = new RelayCommand(Qg0mylA3JFT);
		rQImyKZWrhQ = new RelayCommand(E9NmyM9loNx);
		qwxmyEMSaWk = new RelayCommand((object object_2) =>
		{
			DrawnStrips.Clear();
			qa2myoAJjsg?.Invoke();
		});
		ULVmy4GSx0q = new RelayCommand((object object_2) =>
		{
			qnOmykZVB6w?.Invoke(null, null);
		});
	}

	private void xd0myCOensE(object object_2)
	{
		CsiInstances.Clear();
		try
		{
			Process[] processesByName = Process.GetProcessesByName(SelectedSoftwareType);
			foreach (Process process in processesByName)
			{
				try
				{
					string text = process.MainWindowTitle;
					if (string.IsNullOrWhiteSpace(text))
					{
						text = SelectedSoftwareType;
					}
					CsiInstances.Add(new EtabsProcessItem
					{
						Pid = process.Id,
						Title = text
					});
				}
				catch
				{
				}
			}
			if (CsiInstances.Count > 0)
			{
				SelectedCsiInstance = CsiInstances[0];
			}
		}
		catch
		{
		}
	}

	private void pIWmyiC8cvZ(object object_2)
	{
		try
		{
			IsEtabsConnected = false;
			EtabsStripImporter etabsStripImporter = new EtabsStripImporter();
			if (!etabsStripImporter.Connect(SelectedSoftwareType, SelectedCsiInstance?.Pid))
			{
				return;
			}
			ConnectedEtabsFile = "Connected";
			Stories.Clear();
			Geometries.Clear();
			List<string> list = etabsStripImporter.h7ZmIOLNUGD();
			foreach (string item in list)
			{
				Stories.Add(item);
				Geometries[item] = new EtabsGeometrySnapshot();
			}
			if (Stories.Count > 0)
			{
				SelectedStory = Stories[0];
			}
			IsEtabsConnected = true;
			MessageBox.Show($"Đã kết nối {SelectedSoftwareType}!\nCó {list.Count} tầng.\nVui lòng chọn Tầng và tải Hình học.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Lỗi kết nối", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void bO2myebZd3A(object object_2)
	{
		if (IsEtabsConnected)
		{
			try
			{
				EtabsStripImporter etabsStripImporter = new EtabsStripImporter();
				if (etabsStripImporter.Connect(SelectedSoftwareType, SelectedCsiInstance?.Pid))
				{
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					var (list, list2, list3, list4) = etabsStripImporter.PDtmI4X7FUv();
					foreach (string story in Stories)
					{
						var (list5, list6, list7) = etabsStripImporter.daemI73whUj(story);
						if (!Geometries.ContainsKey(story))
						{
							Geometries[story] = new EtabsGeometrySnapshot();
						}
						EtabsGeometrySnapshot etabsGeometrySnapshot = Geometries[story];
						etabsGeometrySnapshot.BeamGeometries = list5;
						etabsGeometrySnapshot.ColumnGeometries = list6;
						etabsGeometrySnapshot.SlabGeometries = list7;
						etabsGeometrySnapshot.GridXs = list;
						etabsGeometrySnapshot.GridXNames = list2;
						etabsGeometrySnapshot.GridYs = list3;
						etabsGeometrySnapshot.GridYNames = list4;
						num += list5.Count;
						num2 += list6.Count;
						num3 += list7.Count;
					}
					OnPropertyChanged("BeamGeometries");
					OnPropertyChanged("ColumnGeometries");
					OnPropertyChanged("SlabGeometries");
					OnPropertyChanged("GridXs");
					OnPropertyChanged("GridXNames");
					OnPropertyChanged("GridYs");
					OnPropertyChanged("GridYNames");
					OnPropertyChanged("DrawnStrips");
					qa2myoAJjsg?.Invoke();
					MessageBox.Show($"Đã tải xong hình học toàn bộ {Stories.Count} tầng.\nTổng khối lượng: {num} dầm, {num2} cột, {num3} sàn\nLưới X ({list.Count}): {string.Join(", ", list2)}\nLưới Y ({list3.Count}): {string.Join(", ", list4)}", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi import hình học: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Vui lòng Kết nối ETABS trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void Qg0mylA3JFT(object object_2)
	{
		List<StripModelingData> list = new List<StripModelingData>();
		foreach (KeyValuePair<string, EtabsGeometrySnapshot> geometry in Geometries)
		{
			list.AddRange(geometry.Value.DrawnStrips);
		}
		if (list.Count != 0)
		{
			try
			{
				EtabsStripImporter etabsStripImporter = new EtabsStripImporter();
				if (etabsStripImporter.Connect(SelectedSoftwareType, SelectedCsiInstance?.Pid))
				{
					etabsStripImporter.cZkmIqioppJ(list);
					MessageBox.Show($"Đã đẩy {list.Count} Strip của tất cả các tầng vào phần mềm thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Lỗi xuất sang phần mềm", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Chưa có dải Strip nào được vẽ trên bất kỳ tầng nào trên Canvas.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void E9NmyM9loNx(object object_2)
	{
		try
		{
			EtabsStripImporter etabsStripImporter = new EtabsStripImporter();
			if (etabsStripImporter.Connect(SelectedSoftwareType, SelectedCsiInstance?.Pid))
			{
				etabsStripImporter.iVgmIgx66VZ();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Lỗi xóa Strip từ phần mềm", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	[CompilerGenerated]
	private void EN3my92Imuo(object object_2)
	{
		DrawnStrips.Clear();
		qa2myoAJjsg?.Invoke();
	}

	[CompilerGenerated]
	private void pkUmyx8O6fy(object object_2)
	{
		qnOmykZVB6w?.Invoke(null, null);
	}

	internal static bool IxgLZO6BAJcwAH0wePb3()
	{
		return nqgWlo6BkMPLvB1rONk2 == null;
	}
}
