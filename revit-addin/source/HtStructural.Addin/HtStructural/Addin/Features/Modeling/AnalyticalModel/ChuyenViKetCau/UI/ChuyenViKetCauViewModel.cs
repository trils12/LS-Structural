using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.Truss.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ChuyenViKetCau.UI;

public class ChuyenViKetCauViewModel : INotifyPropertyChanged, IDisposable
{
	private object RvLjMIljlBY;

	private object f6TjMyiXuMN;

	private List<StoryInfo> t6ZjMSELepw;

	[CompilerGenerated]
	private DisplacementCheckConfig UqtjMWBf5P3;

	private bool vbVjM83GggM;

	private string smujM5J1PS1;

	[CompilerGenerated]
	private readonly bool PTcjMuN80xG;

	[CompilerGenerated]
	private ObservableCollection<TrussEtabsProcessInfo> DqhjM1wWo57 = new ObservableCollection<TrussEtabsProcessInfo>();

	private TrussEtabsProcessInfo gU6jM7W5FS3;

	[CompilerGenerated]
	private ObservableCollection<StoryInfo> PSFjMObVdEf = new ObservableCollection<StoryInfo>();

	[CompilerGenerated]
	private ObservableCollection<string> Wf1jMql2Qts = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<ChuyenViKetCauLoadComboItem> VWhjMgjOe90 = new ObservableCollection<ChuyenViKetCauLoadComboItem>();

	[CompilerGenerated]
	private ObservableCollection<TopDisplacementResult> WhnjMaUHP2R = new ObservableCollection<TopDisplacementResult>();

	[CompilerGenerated]
	private ObservableCollection<DriftCheckResult> LGkjMKEc2j1 = new ObservableCollection<DriftCheckResult>();

	[CompilerGenerated]
	private ObservableCollection<StoryDriftRow> MaujMEufMtl = new ObservableCollection<StoryDriftRow>();

	[CompilerGenerated]
	private int UrFjM4aIhOe = 500;

	[CompilerGenerated]
	private string Y0FjMojm2G1;

	[CompilerGenerated]
	private string OfOjMkrZqKd;

	[CompilerGenerated]
	private double e00jMAIyUdZ;

	[CompilerGenerated]
	private double SbujMFisW8b;

	[CompilerGenerated]
	private string riDjMYA2yYo;

	[CompilerGenerated]
	private string QTTjMdoO1l2;

	[CompilerGenerated]
	private double en3jMpiXwPy;

	[CompilerGenerated]
	private double LO6jMtaJEWF;

	[CompilerGenerated]
	private bool PxSjMzjI7ag;

	[CompilerGenerated]
	private int lNRj9V4YHFj = 500;

	[CompilerGenerated]
	private double SKlj9nfBbNm = 0.005;

	[CompilerGenerated]
	private string Eu1j9sOUJtd;

	[CompilerGenerated]
	private string sfhj9HAAIZx;

	[CompilerGenerated]
	private double OVwj9UpJlmh;

	[CompilerGenerated]
	private string yBBj9LqPS42;

	[CompilerGenerated]
	private string bGBj9CQK8De;

	[CompilerGenerated]
	private double kJfj9it0E0R;

	[CompilerGenerated]
	private bool FW8j9e6Z7Qy;

	[CompilerGenerated]
	private readonly ICommand Mpqj9lhVCKn;

	[CompilerGenerated]
	private readonly ICommand CMrj9MA3ypc;

	[CompilerGenerated]
	private readonly ICommand iMPj99DW0fD;

	[CompilerGenerated]
	private readonly ICommand nsRj9xv1Iti;

	[CompilerGenerated]
	private Action FyVj9m6CGRU;

	private static object KiLsgt6XOAJUMSidpqSx;

	public DisplacementCheckConfig Config
	{
		[CompilerGenerated]
		get
		{
			return UqtjMWBf5P3;
		}
		[CompilerGenerated]
		set
		{
			UqtjMWBf5P3 = value;
		}
	}

	public bool IsConnected
	{
		get
		{
			return vbVjM83GggM;
		}
		set
		{
			vbVjM83GggM = value;
			vFljM0T1w4b("IsConnected");
			vFljM0T1w4b("ConnectionStatus");
		}
	}

	public string ConnectedFileName
	{
		get
		{
			return smujM5J1PS1;
		}
		set
		{
			smujM5J1PS1 = value;
			vFljM0T1w4b("ConnectedFileName");
			vFljM0T1w4b("ConnectionStatus");
		}
	}

	public string ConnectionStatus
	{
		get
		{
			if (IsConnected)
			{
				return ConnectedFileName;
			}
			return "Chua ket noi";
		}
	}

	public bool IsEtabsMode
	{
		[CompilerGenerated]
		get
		{
			return PTcjMuN80xG;
		}
	}

	public bool ShowInstances => IsEtabsMode;

	public ObservableCollection<TrussEtabsProcessInfo> EtabsInstances
	{
		[CompilerGenerated]
		get
		{
			return DqhjM1wWo57;
		}
		[CompilerGenerated]
		set
		{
			DqhjM1wWo57 = value;
		}
	}

	public TrussEtabsProcessInfo SelectedInstance
	{
		get
		{
			return gU6jM7W5FS3;
		}
		set
		{
			gU6jM7W5FS3 = value;
			vFljM0T1w4b("SelectedInstance");
		}
	}

	public ObservableCollection<StoryInfo> Stories
	{
		[CompilerGenerated]
		get
		{
			return PSFjMObVdEf;
		}
		[CompilerGenerated]
		set
		{
			PSFjMObVdEf = value;
		}
	}

	public ObservableCollection<string> StoryNames
	{
		[CompilerGenerated]
		get
		{
			return Wf1jMql2Qts;
		}
		[CompilerGenerated]
		set
		{
			Wf1jMql2Qts = value;
		}
	}

	public ObservableCollection<ChuyenViKetCauLoadComboItem> Combos
	{
		[CompilerGenerated]
		get
		{
			return VWhjMgjOe90;
		}
		[CompilerGenerated]
		set
		{
			VWhjMgjOe90 = value;
		}
	}

	public ObservableCollection<TopDisplacementResult> TopDispResults
	{
		[CompilerGenerated]
		get
		{
			return WhnjMaUHP2R;
		}
		[CompilerGenerated]
		set
		{
			WhnjMaUHP2R = value;
		}
	}

	public ObservableCollection<DriftCheckResult> DriftResults
	{
		[CompilerGenerated]
		get
		{
			return LGkjMKEc2j1;
		}
		[CompilerGenerated]
		set
		{
			LGkjMKEc2j1 = value;
		}
	}

	public ObservableCollection<StoryDriftRow> DriftTableResults
	{
		[CompilerGenerated]
		get
		{
			return MaujMEufMtl;
		}
		[CompilerGenerated]
		set
		{
			MaujMEufMtl = value;
		}
	}

	public int TopDispDenominator
	{
		[CompilerGenerated]
		get
		{
			return UrFjM4aIhOe;
		}
		[CompilerGenerated]
		set
		{
			UrFjM4aIhOe = value;
		}
	}

	public string MaxUxStory
	{
		[CompilerGenerated]
		get
		{
			return Y0FjMojm2G1;
		}
		[CompilerGenerated]
		set
		{
			Y0FjMojm2G1 = value;
		}
	}

	public string MaxUxCombo
	{
		[CompilerGenerated]
		get
		{
			return OfOjMkrZqKd;
		}
		[CompilerGenerated]
		set
		{
			OfOjMkrZqKd = value;
		}
	}

	public double MaxUxActual
	{
		[CompilerGenerated]
		get
		{
			return e00jMAIyUdZ;
		}
		[CompilerGenerated]
		set
		{
			e00jMAIyUdZ = value;
		}
	}

	public double MaxUxLimit
	{
		[CompilerGenerated]
		get
		{
			return SbujMFisW8b;
		}
		[CompilerGenerated]
		set
		{
			SbujMFisW8b = value;
		}
	}

	public string MaxUyStory
	{
		[CompilerGenerated]
		get
		{
			return riDjMYA2yYo;
		}
		[CompilerGenerated]
		set
		{
			riDjMYA2yYo = value;
		}
	}

	public string MaxUyCombo
	{
		[CompilerGenerated]
		get
		{
			return QTTjMdoO1l2;
		}
		[CompilerGenerated]
		set
		{
			QTTjMdoO1l2 = value;
		}
	}

	public double MaxUyActual
	{
		[CompilerGenerated]
		get
		{
			return en3jMpiXwPy;
		}
		[CompilerGenerated]
		set
		{
			en3jMpiXwPy = value;
		}
	}

	public double MaxUyLimit
	{
		[CompilerGenerated]
		get
		{
			return LO6jMtaJEWF;
		}
		[CompilerGenerated]
		set
		{
			LO6jMtaJEWF = value;
		}
	}

	public bool IsTopDispOk
	{
		[CompilerGenerated]
		get
		{
			return PxSjMzjI7ag;
		}
		[CompilerGenerated]
		set
		{
			PxSjMzjI7ag = value;
		}
	}

	public string TopDispStatusText
	{
		get
		{
			if (!IsTopDispOk)
			{
				return "KHÔNG ĐẢM BẢO";
			}
			return "ĐẢM BẢO";
		}
	}

	public string TopDispStatusColor
	{
		get
		{
			if (!IsTopDispOk)
			{
				return "#F44336";
			}
			return "#4CAF50";
		}
	}

	public string TopDispSummaryInfo => $"- Chuyển vị đỉnh cho phép [Ui]: H/{TopDispDenominator}\n- Chuyển vị X lớn nhất ({MaxUxStory} - Tổ hợp: {MaxUxCombo}): Ui = {MaxUxActual:F1} mm ≤ [U] = {MaxUxLimit:F1} mm\n- Chuyển vị Y lớn nhất ({MaxUyStory} - Tổ hợp: {MaxUyCombo}): Ui = {MaxUyActual:F1} mm ≤ [U] = {MaxUyLimit:F1} mm";

	public int DriftWindDenominator
	{
		[CompilerGenerated]
		get
		{
			return lNRj9V4YHFj;
		}
		[CompilerGenerated]
		set
		{
			lNRj9V4YHFj = value;
		}
	}

	public double DriftSeismicLimit
	{
		[CompilerGenerated]
		get
		{
			return SKlj9nfBbNm;
		}
		[CompilerGenerated]
		set
		{
			SKlj9nfBbNm = value;
		}
	}

	public string MaxDriftXStory
	{
		[CompilerGenerated]
		get
		{
			return Eu1j9sOUJtd;
		}
		[CompilerGenerated]
		set
		{
			Eu1j9sOUJtd = value;
		}
	}

	public string MaxDriftXCombo
	{
		[CompilerGenerated]
		get
		{
			return sfhj9HAAIZx;
		}
		[CompilerGenerated]
		set
		{
			sfhj9HAAIZx = value;
		}
	}

	public double MaxDriftXActual
	{
		[CompilerGenerated]
		get
		{
			return OVwj9UpJlmh;
		}
		[CompilerGenerated]
		set
		{
			OVwj9UpJlmh = value;
		}
	}

	public string MaxDriftYStory
	{
		[CompilerGenerated]
		get
		{
			return yBBj9LqPS42;
		}
		[CompilerGenerated]
		set
		{
			yBBj9LqPS42 = value;
		}
	}

	public string MaxDriftYCombo
	{
		[CompilerGenerated]
		get
		{
			return bGBj9CQK8De;
		}
		[CompilerGenerated]
		set
		{
			bGBj9CQK8De = value;
		}
	}

	public double MaxDriftYActual
	{
		[CompilerGenerated]
		get
		{
			return kJfj9it0E0R;
		}
		[CompilerGenerated]
		set
		{
			kJfj9it0E0R = value;
		}
	}

	public bool IsDriftOk
	{
		[CompilerGenerated]
		get
		{
			return FW8j9e6Z7Qy;
		}
		[CompilerGenerated]
		set
		{
			FW8j9e6Z7Qy = value;
		}
	}

	public string DriftStatusText
	{
		get
		{
			if (IsDriftOk)
			{
				return "ĐẢM BẢO";
			}
			return "KHÔNG ĐẢM BẢO";
		}
	}

	public string DriftStatusColor
	{
		get
		{
			if (IsDriftOk)
			{
				return "#4CAF50";
			}
			return "#F44336";
		}
	}

	public string DriftSummaryInfo => $"- Chuyển vị lệch tầng Gió cho phép [di/hi_W] = 1 / {DriftWindDenominator} = {1.0 / (double)DriftWindDenominator:F4}\n- Chuyển vị lệch tầng Động đất cho phép [di/hi_E] = {DriftSeismicLimit:F4}\n- Lệch tầng MAX th.phương X (T.hợp {MaxDriftXCombo} - {MaxDriftXStory}): (di/hi)max_X = {MaxDriftXActual:F4} ≤ [di/hi]\n- Lệch tầng MAX th.phương Y (T.hợp {MaxDriftYCombo} - {MaxDriftYStory}): (di/hi)max_Y = {MaxDriftYActual:F4} ≤ [di/hi]";

	public ICommand ConnectCommand
	{
		[CompilerGenerated]
		get
		{
			return Mpqj9lhVCKn;
		}
	}

	public ICommand RunCheckCommand
	{
		[CompilerGenerated]
		get
		{
			return CMrj9MA3ypc;
		}
	}

	public ICommand DefaultCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return iMPj99DW0fD;
		}
	}

	public ICommand RefreshInstancesCommand
	{
		[CompilerGenerated]
		get
		{
			return nsRj9xv1Iti;
		}
	}

	public event Action OnCheckCompleted
	{
		[CompilerGenerated]
		add
		{
			Action action = FyVj9m6CGRU;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref FyVj9m6CGRU, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = FyVj9m6CGRU;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref FyVj9m6CGRU, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ChuyenViKetCauViewModel(DisplacementCheckConfig displacementCheckConfig_1, bool bool_4)
	{
		Config = displacementCheckConfig_1;
		PTcjMuN80xG = bool_4;
		Mpqj9lhVCKn = new RelayCommand(qtkjMhBSo2Q);
		CMrj9MA3ypc = new RelayCommand(aGDjM6DrkVL);
		iMPj99DW0fD = new RelayCommand(yR4jMQFn1eB);
		nsRj9xv1Iti = new RelayCommand(XKWjMGilmgv);
		if (!IsEtabsMode)
		{
			EtabsInstances.Add(new TrussEtabsProcessInfo
			{
				Title = "Robot Structural Analysis",
				Pid = 0
			});
			SelectedInstance = EtabsInstances[0];
		}
		else
		{
			XKWjMGilmgv(null);
		}
	}

	private void XKWjMGilmgv(object object_3)
	{
		if (!IsEtabsMode)
		{
			return;
		}
		List<TrussEtabsProcessInfo> list = EtabsConnector.b7Yj9vas9Kh();
		EtabsInstances.Clear();
		foreach (TrussEtabsProcessInfo item in list)
		{
			EtabsInstances.Add(item);
		}
		if (EtabsInstances.Count > 0 && SelectedInstance == null)
		{
			SelectedInstance = EtabsInstances[0];
		}
	}

	private void qtkjMhBSo2Q(object object_3)
	{
		try
		{
			NbfjMwcBbVr();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi kết nối ETABS:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			IsConnected = false;
			ConnectedFileName = null;
		}
	}

	private void NbfjMwcBbVr()
	{
		if (RvLjMIljlBY is IDisposable disposable)
		{
			disposable.Dispose();
		}
		bool flag = false;
		string string_ = "";
		if (IsEtabsMode)
		{
			EtabsConnector etabsConnector2 = (EtabsConnector)(RvLjMIljlBY = new EtabsConnector());
			flag = ((gU6jM7W5FS3 != null && gU6jM7W5FS3.Pid > 0) ? etabsConnector2.ulEj9BvJUPW(gU6jM7W5FS3.Pid, out string_) : etabsConnector2.JDAj9GADoon(out string_));
			if (flag)
			{
				f6TjMyiXuMN = new EtabsDisplacementDataProvider(etabsConnector2.Model);
				string filePath = etabsConnector2.FilePath;
				ConnectedFileName = ((!string.IsNullOrEmpty(filePath)) ? Path.GetFileName(filePath) : "ETABS");
			}
		}
		else
		{
			RobotApplicationConnector robotApplicationConnector2 = (RobotApplicationConnector)(RvLjMIljlBY = new RobotApplicationConnector());
			if (!(flag = robotApplicationConnector2.Connect()))
			{
				string_ = "Không tìm thấy phiên bản Robot Structural Analysis nào đang mở. Vui lòng mở Robot và load dự án trước.";
			}
			else
			{
				f6TjMyiXuMN = new RobotDisplacementDataProvider(robotApplicationConnector2);
				try
				{
					object object_ = robotApplicationConnector2.JqKmsn4Fmp7(robotApplicationConnector2.RobotApplication, "Project");
					string text = (string)robotApplicationConnector2.JqKmsn4Fmp7(object_, "Name");
					ConnectedFileName = (string.IsNullOrEmpty(text) ? "Robot Structural" : text);
				}
				catch
				{
					ConnectedFileName = "Robot Structural";
				}
			}
		}
		if (!flag)
		{
			MessageBox.Show(string_, "Lỗi Kết Nối", MessageBoxButton.OK, MessageBoxImage.Hand);
			IsConnected = false;
			ConnectedFileName = null;
			return;
		}
		IDisplacementDataProvider iDisplacementDataProvider2 = (IDisplacementDataProvider)f6TjMyiXuMN;
		t6ZjMSELepw = iDisplacementDataProvider2.KV4hh1m67Qc();
		List<string> list = iDisplacementDataProvider2.Mu5hhqRRbs0();
		if (t6ZjMSELepw.Count != 0)
		{
			IsConnected = true;
			if (t6ZjMSELepw.Count > 0)
			{
				Config.BaseStory = t6ZjMSELepw[t6ZjMSELepw.Count - 1].Name;
			}
			Stories.Clear();
			StoryNames.Clear();
			foreach (StoryInfo item in t6ZjMSELepw)
			{
				Stories.Add(item);
				StoryNames.Add(item.Name);
			}
			Combos.Clear();
			{
				foreach (string item2 in list)
				{
					Combos.Add(new ChuyenViKetCauLoadComboItem
					{
						Name = item2,
						IsWind = false,
						IsSeismic = false
					});
				}
				return;
			}
		}
		MessageBox.Show("Không thể lấy danh sách Tầng (Story Geometry) từ mô hình.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		IsConnected = false;
	}

	private void yR4jMQFn1eB(object object_3)
	{
		foreach (ChuyenViKetCauLoadComboItem combo in Combos)
		{
			if (combo.Name.IndexOf("GIO", StringComparison.OrdinalIgnoreCase) >= 0 || combo.Name.IndexOf("WIND", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				combo.IsWind = true;
			}
			if (combo.Name.IndexOf("DONGDAT", StringComparison.OrdinalIgnoreCase) >= 0 || combo.Name.IndexOf("EQ", StringComparison.OrdinalIgnoreCase) >= 0 || combo.Name.IndexOf("RS", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				combo.IsSeismic = true;
			}
		}
	}

	private void aGDjM6DrkVL(object object_3)
	{
		if (!IsConnected || f6TjMyiXuMN == null)
		{
			MessageBox.Show("Vui lòng kết nối ETABS trước khi kiểm tra.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else
		{
			JWhjMr3u2U3();
		}
	}

	private void JWhjMr3u2U3()
	{
		IDisplacementDataProvider iDisplacementDataProvider2 = (IDisplacementDataProvider)f6TjMyiXuMN;
		Config.WindCombos = (from c in Combos
			where c.IsWind
			select c.Name).ToList();
		Config.SeismicCombos = (from c in Combos
			where c.IsSeismic
			select c.Name).ToList();
		List<string> ienumerable_ = Config.WindCombos.Concat(Config.SeismicCombos).Distinct().ToList();
		List<StoryDriftData> drifts = iDisplacementDataProvider2.bpIhh7POeHM(ienumerable_);
		List<StoryDisplacementData> disps = iDisplacementDataProvider2.vPuhhODKeNp(Config.WindCombos);
		List<TopDisplacementResult> source = new TopDisplacementChecker(Config).Check(disps, t6ZjMSELepw);
		List<DriftCheckResult> first = new SeismicDriftChecker(Config).Check(drifts, t6ZjMSELepw);
		List<DriftCheckResult> second = new WindDriftChecker(Config).Check(drifts, t6ZjMSELepw);
		List<TopDisplacementResult> list = source.OrderByDescending((TopDisplacementResult topDisplacementResult_0) => t6ZjMSELepw.FirstOrDefault((StoryInfo x) => string.Equals(x.Name?.Trim(), topDisplacementResult_0.Story?.Trim(), StringComparison.OrdinalIgnoreCase))?.Elevation ?? 0.0).ThenBy((TopDisplacementResult r) => r.LoadCase).ToList();
		TopDispResults.Clear();
		foreach (TopDisplacementResult item in list)
		{
			TopDispResults.Add(item);
		}
		DriftResults.Clear();
		foreach (DriftCheckResult item2 in first.Concat(second))
		{
			DriftResults.Add(item2);
		}
		var list2 = (from r in DriftResults
			group r by new { r.Story, r.LoadCase } into igrouping_0
			orderby t6ZjMSELepw.FirstOrDefault((StoryInfo x) => string.Equals(x.Name?.Trim(), igrouping_0.Key.Story?.Trim(), StringComparison.OrdinalIgnoreCase))?.Elevation ?? 0.0 descending
			select igrouping_0).ThenBy(g => g.Key.LoadCase).ToList();
		DriftTableResults.Clear();
		foreach (var item3 in list2)
		{
			DriftCheckResult driftCheckResult = (from x in item3
				where string.Equals(x.Direction, "X", StringComparison.OrdinalIgnoreCase)
				orderby x.Actual descending
				select x).FirstOrDefault();
			DriftCheckResult driftCheckResult2 = (from x in item3
				where string.Equals(x.Direction, "Y", StringComparison.OrdinalIgnoreCase)
				orderby x.Actual descending
				select x).FirstOrDefault();
			DriftTableResults.Add(new StoryDriftRow
			{
				Story = item3.Key.Story,
				LoadCase = item3.Key.LoadCase,
				DriftX = driftCheckResult?.Actual,
				DriftY = driftCheckResult2?.Actual
			});
		}
		V3qjMXqCn1i();
		FyVj9m6CGRU?.Invoke();
	}

	private void V3qjMXqCn1i()
	{
		TopDispDenominator = ((Config.TopDispLimitRatio <= 0.0) ? 500 : ((int)(1.0 / Config.TopDispLimitRatio)));
		if (TopDispResults.Any())
		{
			TopDisplacementResult topDisplacementResult = TopDispResults.OrderByDescending((TopDisplacementResult r) => r.UxRatio).FirstOrDefault();
			if (topDisplacementResult != null)
			{
				MaxUxStory = topDisplacementResult.Story;
				MaxUxCombo = topDisplacementResult.LoadCase;
				MaxUxActual = topDisplacementResult.UX;
				MaxUxLimit = topDisplacementResult.H * 1000.0 * Config.TopDispLimitRatio;
			}
			TopDisplacementResult topDisplacementResult2 = TopDispResults.OrderByDescending((TopDisplacementResult r) => r.UyRatio).FirstOrDefault();
			if (topDisplacementResult2 != null)
			{
				MaxUyStory = topDisplacementResult2.Story;
				MaxUyCombo = topDisplacementResult2.LoadCase;
				MaxUyActual = topDisplacementResult2.UY;
				MaxUyLimit = topDisplacementResult2.H * 1000.0 * Config.TopDispLimitRatio;
			}
			IsTopDispOk = TopDispResults.All((TopDisplacementResult r) => r.IsOk);
		}
		DriftWindDenominator = ((Config.DriftWindLimitRatio <= 0.0) ? 500 : ((int)(1.0 / Config.DriftWindLimitRatio)));
		DriftSeismicLimit = Config.SeismicDriftLimit;
		if (DriftResults.Any())
		{
			DriftCheckResult driftCheckResult = (from r in DriftResults
				where r.Direction == "X"
				orderby r.Ratio descending
				select r).FirstOrDefault();
			if (driftCheckResult != null)
			{
				MaxDriftXStory = driftCheckResult.Story;
				MaxDriftXCombo = driftCheckResult.LoadCase;
				MaxDriftXActual = driftCheckResult.Actual;
			}
			DriftCheckResult driftCheckResult2 = (from r in DriftResults
				where r.Direction == "Y"
				orderby r.Ratio descending
				select r).FirstOrDefault();
			if (driftCheckResult2 != null)
			{
				MaxDriftYStory = driftCheckResult2.Story;
				MaxDriftYCombo = driftCheckResult2.LoadCase;
				MaxDriftYActual = driftCheckResult2.Actual;
			}
			IsDriftOk = DriftResults.All((DriftCheckResult r) => r.IsOk);
		}
		vFljM0T1w4b("TopDispDenominator");
		vFljM0T1w4b("MaxUxStory");
		vFljM0T1w4b("MaxUxCombo");
		vFljM0T1w4b("MaxUxActual");
		vFljM0T1w4b("MaxUxLimit");
		vFljM0T1w4b("MaxUyStory");
		vFljM0T1w4b("MaxUyCombo");
		vFljM0T1w4b("MaxUyActual");
		vFljM0T1w4b("MaxUyLimit");
		vFljM0T1w4b("IsTopDispOk");
		vFljM0T1w4b("TopDispStatusText");
		vFljM0T1w4b("TopDispStatusColor");
		vFljM0T1w4b("TopDispSummaryInfo");
		vFljM0T1w4b("DriftWindDenominator");
		vFljM0T1w4b("DriftSeismicLimit");
		vFljM0T1w4b("MaxDriftXStory");
		vFljM0T1w4b("MaxDriftXCombo");
		vFljM0T1w4b("MaxDriftXActual");
		vFljM0T1w4b("MaxDriftYStory");
		vFljM0T1w4b("MaxDriftYCombo");
		vFljM0T1w4b("MaxDriftYActual");
		vFljM0T1w4b("IsDriftOk");
		vFljM0T1w4b("DriftStatusText");
		vFljM0T1w4b("DriftStatusColor");
		vFljM0T1w4b("DriftSummaryInfo");
	}

	public void Dispose()
	{
		if (RvLjMIljlBY is IDisposable disposable)
		{
			disposable.Dispose();
		}
	}

	protected void vFljM0T1w4b(string string_8)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_8));
	}

	[CompilerGenerated]
	private double j4cjM2h8qjr(TopDisplacementResult topDisplacementResult_0)
	{
		return t6ZjMSELepw.FirstOrDefault((StoryInfo x) => string.Equals(x.Name?.Trim(), topDisplacementResult_0.Story?.Trim(), StringComparison.OrdinalIgnoreCase))?.Elevation ?? 0.0;
	}

	[CompilerGenerated]
	private double nd8jMfokkX5(IGrouping<dynamic, DriftCheckResult> igrouping_0)
	{
		return t6ZjMSELepw.FirstOrDefault((StoryInfo x) => string.Equals(x.Name?.Trim(), igrouping_0.Key.Story?.Trim(), StringComparison.OrdinalIgnoreCase))?.Elevation ?? 0.0;
	}

	internal static bool lOUwLm6XqUMwG5RYnH9r()
	{
		return KiLsgt6XOAJUMSidpqSx == null;
	}
}
