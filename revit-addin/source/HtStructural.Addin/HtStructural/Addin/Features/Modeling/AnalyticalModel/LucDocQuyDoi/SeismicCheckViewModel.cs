using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public class SeismicCheckViewModel : SeismicObservableBase, IDisposable
{
	private object tYtN3cd330a;

	private string EDjN3T0rucJ = "ETABS";

	private string yoON33NlbrR = "TCVN 9386:2025";

	private string EBWN3ZlQcLw = "DCM";

	private string mIoN3PtaXBT = "Chưa kết nối.";

	private string nSiN3Rsx2qB = "";

	private bool qukN3J0DWVf;

	private bool bNIN3DiYo0T;

	private bool AtEN3b1Hd64;

	private double sTpN3v4ZaeK = 3.12;

	private SeismicLoadCaseItem EvAN3BeHpnh;

	private SeismicLoadCaseItem omON3GpeXhO;

	private object F1TN3heS7wT;

	private ObservableCollection<PDeltaCheckResult> PSgN3wBZqQ0 = new ObservableCollection<PDeltaCheckResult>();

	private object uLBN3Q74qZ9;

	private object zYZN36pQAdx;

	[CompilerGenerated]
	private readonly ProjectInfo GZNN3rGoEnE = new ProjectInfo();

	[CompilerGenerated]
	private readonly ObservableCollection<SeismicComboItem> y0MN3XsbyiT = new ObservableCollection<SeismicComboItem>();

	[CompilerGenerated]
	private readonly SeismicMemberGroup X71N30oVi1b = new SeismicMemberGroup
	{
		Kind = "Cột"
	};

	[CompilerGenerated]
	private readonly SeismicMemberGroup O5BN32eJlfE = new SeismicMemberGroup
	{
		Kind = "Vách"
	};

	[CompilerGenerated]
	private readonly ObservableCollection<SeismicLoadCaseItem> nhWN3fiNkn8 = new ObservableCollection<SeismicLoadCaseItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<SeismicMaterialItem> l1wN3I2fG0o = new ObservableCollection<SeismicMaterialItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<StoryDeltaInput> wbdN3yfYMQW = new ObservableCollection<StoryDeltaInput>();

	[CompilerGenerated]
	private string gRvN3SJdeUq = "";

	[CompilerGenerated]
	private string yTiN3WrpQ63 = "";

	internal static object dshRUS6KtyB8M2GBi19I;

	public SeismicComboItem SelectedCombo
	{
		get
		{
			return (SeismicComboItem)zYZN36pQAdx;
		}
		set
		{
			Set(ref Unsafe.As<object, SeismicComboItem>(ref zYZN36pQAdx), value, "SelectedCombo");
		}
	}

	public ProjectInfo Project
	{
		[CompilerGenerated]
		get
		{
			return GZNN3rGoEnE;
		}
	}

	public ObservableCollection<SeismicComboItem> Combos
	{
		[CompilerGenerated]
		get
		{
			return y0MN3XsbyiT;
		}
	}

	public SeismicMemberGroup Columns
	{
		[CompilerGenerated]
		get
		{
			return X71N30oVi1b;
		}
	}

	public SeismicMemberGroup Walls
	{
		[CompilerGenerated]
		get
		{
			return O5BN32eJlfE;
		}
	}

	public ObservableCollection<SeismicLoadCaseItem> Cases
	{
		[CompilerGenerated]
		get
		{
			return nhWN3fiNkn8;
		}
	}

	public ObservableCollection<SeismicMaterialItem> Materials
	{
		[CompilerGenerated]
		get
		{
			return l1wN3I2fG0o;
		}
	}

	public ObservableCollection<StoryDeltaInput> DeltaInputs
	{
		[CompilerGenerated]
		get
		{
			return wbdN3yfYMQW;
		}
	}

	public string[] Sources => new string[2] { "ETABS", "Robot" };

	public string[] Standards => new string[1] { "TCVN 9386:2025" };

	public string[] Ductilities => new string[3] { "DCM", "DCH", "DCL" };

	public string[] MaterialModes => new string[3] { "EN 1992", "TCVN 5574 (Rb)", "fcd trực tiếp" };

	public string SourceName
	{
		get
		{
			return EDjN3T0rucJ;
		}
		set
		{
			if (Set(ref EDjN3T0rucJ, value, "SourceName"))
			{
				V5HNTz17q2C();
				Columns.CompressionPositive = value == "Robot";
				Walls.CompressionPositive = value == "Robot";
			}
		}
	}

	public string Standard
	{
		get
		{
			return yoON33NlbrR;
		}
		set
		{
			if (Set(ref yoON33NlbrR, value, "Standard"))
			{
				n6YNTF3uEww();
			}
		}
	}

	public string Ductility
	{
		get
		{
			return EBWN3ZlQcLw;
		}
		set
		{
			if (Set(ref EBWN3ZlQcLw, value, "Ductility"))
			{
				n6YNTF3uEww();
			}
		}
	}

	public bool Confirmed
	{
		get
		{
			return qukN3J0DWVf;
		}
		set
		{
			if (Set(ref qukN3J0DWVf, value, "Confirmed"))
			{
				n6YNTF3uEww();
			}
		}
	}

	public bool DeltaConfirmed
	{
		get
		{
			return bNIN3DiYo0T;
		}
		set
		{
			if (Set(ref bNIN3DiYo0T, value, "DeltaConfirmed"))
			{
				fU5NTYBNT8T();
			}
		}
	}

	public bool AlreadyDesign
	{
		get
		{
			return AtEN3b1Hd64;
		}
		set
		{
			if (Set(ref AtEN3b1Hd64, value, "AlreadyDesign"))
			{
				fU5NTYBNT8T();
			}
		}
	}

	public double Qd
	{
		get
		{
			return sTpN3v4ZaeK;
		}
		set
		{
			if (Set(ref sTpN3v4ZaeK, value, "Qd"))
			{
				fU5NTYBNT8T();
			}
		}
	}

	public SeismicLoadCaseItem Gravity
	{
		get
		{
			return EvAN3BeHpnh;
		}
		set
		{
			if (Set(ref EvAN3BeHpnh, value, "Gravity"))
			{
				Lb9NTdFGkVG();
			}
		}
	}

	public SeismicLoadCaseItem XCase
	{
		get
		{
			return omON3GpeXhO;
		}
		set
		{
			if (Set(ref omON3GpeXhO, value, "XCase"))
			{
				Lb9NTdFGkVG();
			}
		}
	}

	public SeismicLoadCaseItem YCase
	{
		get
		{
			return (SeismicLoadCaseItem)F1TN3heS7wT;
		}
		set
		{
			if (Set(ref Unsafe.As<object, SeismicLoadCaseItem>(ref F1TN3heS7wT), value, "YCase"))
			{
				Lb9NTdFGkVG();
			}
		}
	}

	public string Status
	{
		get
		{
			return mIoN3PtaXBT;
		}
		set
		{
			Set(ref mIoN3PtaXBT, value, "Status");
		}
	}

	public string Model
	{
		get
		{
			return nSiN3Rsx2qB;
		}
		private set
		{
			Set(ref nSiN3Rsx2qB, value, "Model");
		}
	}

	public ObservableCollection<PDeltaCheckResult> DeltaResults
	{
		get
		{
			return PSgN3wBZqQ0;
		}
		private set
		{
			PSgN3wBZqQ0 = value;
			N2ANjgoa0ni("DeltaResults");
		}
	}

	public PDeltaCheckResult SelectedDelta
	{
		get
		{
			return (PDeltaCheckResult)uLBN3Q74qZ9;
		}
		set
		{
			Set(ref Unsafe.As<object, PDeltaCheckResult>(ref uLBN3Q74qZ9), value, "SelectedDelta");
		}
	}

	public string Snapshot
	{
		[CompilerGenerated]
		get
		{
			return gRvN3SJdeUq;
		}
		[CompilerGenerated]
		private set
		{
			gRvN3SJdeUq = value;
		}
	}

	public string DeltaStamp
	{
		[CompilerGenerated]
		get
		{
			return yTiN3WrpQ63;
		}
		[CompilerGenerated]
		private set
		{
			yTiN3WrpQ63 = value;
		}
	}

	public SeismicCheckViewModel()
	{
		Columns.PropertyChanged += CekNTAcbPrV;
		Walls.PropertyChanged += CekNTAcbPrV;
	}

	private void CekNTAcbPrV(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "CompressionPositive")
		{
			((SeismicMemberGroup)sender).Clear();
			Snapshot = "";
		}
	}

	public void n6YNTF3uEww()
	{
		Columns.Clear();
		Walls.Clear();
		fU5NTYBNT8T();
		Snapshot = "";
	}

	private void fU5NTYBNT8T()
	{
		DeltaResults = new ObservableCollection<PDeltaCheckResult>();
		SelectedDelta = null;
		Snapshot = "";
	}

	private void Lb9NTdFGkVG()
	{
		foreach (StoryDeltaInput deltaInput in DeltaInputs)
		{
			deltaInput.PropertyChanged -= tmSNTpHZCBT;
		}
		DeltaInputs.Clear();
		fU5NTYBNT8T();
	}

	private void tmSNTpHZCBT(object sender, PropertyChangedEventArgs e)
	{
		fU5NTYBNT8T();
		Status = "Đầu vào P-Delta đã chỉnh sửa; cần xác nhận và tính lại.";
		DeltaConfirmed = false;
		((StoryDeltaInput)sender).Provenance += " | Có chỉnh sửa thủ công.";
	}

	private void bJVNTtehNcf(object sender, PropertyChangedEventArgs e)
	{
		n6YNTF3uEww();
	}

	private void V5HNTz17q2C()
	{
		((IDisposable)tYtN3cd330a)?.Dispose();
		tYtN3cd330a = null;
		foreach (SeismicLoadCaseItem @case in Cases)
		{
			@case.PropertyChanged -= bJVNTtehNcf;
		}
		foreach (SeismicMaterialItem material in Materials)
		{
			material.PropertyChanged -= bJVNTtehNcf;
		}
		foreach (SeismicMemberItem item in Columns.Members.Concat(Walls.Members))
		{
			item.PropertyChanged -= bJVNTtehNcf;
		}
		Cases.Clear();
		Materials.Clear();
		Columns.Members.Clear();
		Walls.Members.Clear();
		Columns.Cases.Clear();
		Walls.Cases.Clear();
		Combos.Clear();
		SelectedCombo = null;
		Columns.pGVNT8bRNyH();
		Walls.pGVNT8bRNyH();
		Lb9NTdFGkVG();
		n6YNTF3uEww();
		EvAN3BeHpnh = (omON3GpeXhO = (SeismicLoadCaseItem)(F1TN3heS7wT = null));
		N2ANjgoa0ni("Gravity");
		N2ANjgoa0ni("XCase");
		N2ANjgoa0ni("YCase");
		DeltaConfirmed = false;
		Confirmed = false;
		Model = "";
		Status = "Chưa kết nối.";
	}

	private static ISeismicDataSource iOQN3VtD6lD()
	{
		return new EtabsSeismicDataSource();
	}

	public void Connect()
	{
		V5HNTz17q2C();
		if (SourceName == "ETABS")
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
		}
		ISeismicDataSource iSeismicDataSource;
		if (SourceName == "ETABS")
		{
			iSeismicDataSource = iOQN3VtD6lD();
		}
		else
		{
			ISeismicDataSource iSeismicDataSource2 = new RobotSeismicDataSource();
			iSeismicDataSource = iSeismicDataSource2;
		}
		ISeismicDataSource iSeismicDataSource3 = iSeismicDataSource;
		try
		{
			iSeismicDataSource3.Connect();
			tYtN3cd330a = iSeismicDataSource3;
			Model = iSeismicDataSource3.ModelName;
			foreach (SeismicLoadCaseItem @case in iSeismicDataSource3.Cases)
			{
				@case.PropertyChanged += bJVNTtehNcf;
				Cases.Add(@case);
				SeismicLoadCaseItem seismicLoadCaseItem = new SeismicLoadCaseItem
				{
					Key = @case.Key,
					Name = @case.Name,
					IsCombo = @case.IsCombo,
					Selected = @case.Selected
				};
				seismicLoadCaseItem.OnSelectionChanged = () =>
				{
					Columns.esWNTyoulDL();
				};
				seismicLoadCaseItem.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					Columns.esWNTyoulDL();
				};
				Columns.Cases.Add(seismicLoadCaseItem);
				SeismicLoadCaseItem seismicLoadCaseItem2 = new SeismicLoadCaseItem
				{
					Key = @case.Key,
					Name = @case.Name,
					IsCombo = @case.IsCombo,
					Selected = @case.Selected
				};
				seismicLoadCaseItem2.OnSelectionChanged = () =>
				{
					Walls.esWNTyoulDL();
				};
				seismicLoadCaseItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					Walls.esWNTyoulDL();
				};
				Walls.Cases.Add(seismicLoadCaseItem2);
			}
			foreach (SeismicMemberItem member in iSeismicDataSource3.Members)
			{
				member.PropertyChanged += bJVNTtehNcf;
				((!(member.Kind == "Vách")) ? Columns.Members : Walls.Members).Add(member);
			}
			using (IEnumerator<string> enumerator3 = (from m in iSeismicDataSource3.Members
				select m.Material into s
				where !string.IsNullOrWhiteSpace(s)
				select s).Distinct().GetEnumerator())
			{
				SeismicMaterialItem seismicMaterialItem2;
				object obj2;
				for (; enumerator3.MoveNext(); seismicMaterialItem2 = (SeismicMaterialItem)obj2, seismicMaterialItem2.PropertyChanged += bJVNTtehNcf, Materials.Add(seismicMaterialItem2))
				{
					string current3 = enumerator3.Current;
					IMaterialStrengthSource obj = iSeismicDataSource3 as IMaterialStrengthSource;
					if (obj == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = obj.u1qhwC00Ed8(current3);
						if (obj2 != null)
						{
							continue;
						}
					}
					obj2 = new SeismicMaterialItem
					{
						Material = current3
					};
				}
			}
			foreach (SeismicComboItem item in iSeismicDataSource3.kjvhwmncZmu())
			{
				Combos.Add(item);
			}
			if (Combos.Count > 0)
			{
				SelectedCombo = Combos[0];
			}
			Columns.CompressionPositive = SourceName == "Robot";
			Walls.CompressionPositive = SourceName == "Robot";
			Columns.qFfNTWTE18R();
			Walls.qFfNTWTE18R();
			Columns.pGVNT8bRNyH();
			Walls.pGVNT8bRNyH();
			Status = $"Đã kết nối {SourceName}: {Columns.Members.Count} cột, {Walls.Members.Count} vách, {Combos.Count} tổ hợp. Chọn tổ hợp, cấu kiện và ánh xạ vật liệu.";
		}
		catch
		{
			iSeismicDataSource3.Dispose();
			tYtN3cd330a = null;
			throw;
		}
	}

	public void ajPN3nT91pJ()
	{
		int num = 0;
		foreach (SeismicComboItem combo in Combos)
		{
			if (combo.IsSeismicCandidate)
			{
				SeismicLoadCaseItem seismicLoadCaseItem = Cases.FirstOrDefault((SeismicLoadCaseItem c) => string.Equals(c.Name, combo.Name, StringComparison.OrdinalIgnoreCase));
				if (seismicLoadCaseItem != null)
				{
					seismicLoadCaseItem.Selected = true;
					num++;
				}
				SeismicLoadCaseItem seismicLoadCaseItem2 = Columns.Cases.FirstOrDefault((SeismicLoadCaseItem c) => string.Equals(c.Name, combo.Name, StringComparison.OrdinalIgnoreCase));
				if (seismicLoadCaseItem2 != null)
				{
					seismicLoadCaseItem2.Selected = true;
				}
				SeismicLoadCaseItem seismicLoadCaseItem3 = Walls.Cases.FirstOrDefault((SeismicLoadCaseItem c) => string.Equals(c.Name, combo.Name, StringComparison.OrdinalIgnoreCase));
				if (seismicLoadCaseItem3 != null)
				{
					seismicLoadCaseItem3.Selected = true;
				}
			}
		}
		Columns.esWNTyoulDL();
		Walls.esWNTyoulDL();
		Status = $"Đã chọn {num} tổ hợp kháng chấn hợp lệ vào danh sách kiểm tra.";
	}

	public void sUjN3sTRFG3()
	{
		if (SelectedCombo == null)
		{
			throw new InvalidOperationException("Hãy chọn một tổ hợp trong bảng trước.");
		}
		SeismicLoadCaseItem seismicLoadCaseItem = Cases.FirstOrDefault((SeismicLoadCaseItem seismicLoadCaseItem_2) => string.Equals(seismicLoadCaseItem_2.Name, SelectedCombo.Name, StringComparison.OrdinalIgnoreCase));
		if (seismicLoadCaseItem == null)
		{
			throw new InvalidOperationException("Không tìm thấy tổ hợp: " + SelectedCombo.Name);
		}
		Gravity = seismicLoadCaseItem;
		Status = "Đã gán Ptot = " + seismicLoadCaseItem.Name;
	}

	public void V6lN3HQKPGP()
	{
		if (SelectedCombo == null)
		{
			throw new InvalidOperationException("Hãy chọn một tổ hợp trong bảng trước.");
		}
		SeismicLoadCaseItem seismicLoadCaseItem = Cases.FirstOrDefault((SeismicLoadCaseItem seismicLoadCaseItem_2) => string.Equals(seismicLoadCaseItem_2.Name, SelectedCombo.Name, StringComparison.OrdinalIgnoreCase));
		if (seismicLoadCaseItem == null)
		{
			throw new InvalidOperationException("Không tìm thấy case: " + SelectedCombo.Name);
		}
		XCase = seismicLoadCaseItem;
		Status = "Đã gán EX = " + seismicLoadCaseItem.Name;
	}

	public void baDN3U9iS6g()
	{
		if (SelectedCombo != null)
		{
			SeismicLoadCaseItem seismicLoadCaseItem = Cases.FirstOrDefault((SeismicLoadCaseItem seismicLoadCaseItem_2) => string.Equals(seismicLoadCaseItem_2.Name, SelectedCombo.Name, StringComparison.OrdinalIgnoreCase));
			if (seismicLoadCaseItem == null)
			{
				throw new InvalidOperationException("Không tìm thấy case: " + SelectedCombo.Name);
			}
			YCase = seismicLoadCaseItem;
			Status = "Đã gán EY = " + seismicLoadCaseItem.Name;
			return;
		}
		throw new InvalidOperationException("Hãy chọn một tổ hợp trong bảng trước.");
	}

	private void XtbN3LTpO8Q()
	{
		if (tYtN3cd330a == null)
		{
			throw new InvalidOperationException("Hãy kết nối ETABS hoặc Robot trước.");
		}
		((ISeismicDataSource)tYtN3cd330a).a85hwMPG0eA();
	}

	public void Calculate(SeismicMemberGroup pane)
	{
		pane.CompressionPositive = SourceName == "Robot";
		pane.Clear();
		Snapshot = "";
		XtbN3LTpO8Q();
		if (!Confirmed)
		{
			throw new InvalidOperationException("Cần xác nhận cơ sở, dấu lực, cấu kiện và tổ hợp động đất ở tab Cơ sở tính.");
		}
		List<SeismicLoadCaseItem> list = ((pane.Cases.Count > 0 && pane.Cases.Any((SeismicLoadCaseItem c) => c.Selected)) ? pane.Cases.Where((SeismicLoadCaseItem c) => c.Selected).ToList() : Cases.Where((SeismicLoadCaseItem c) => c.Selected).ToList());
		List<SeismicMemberItem> DseBod1QFFD = pane.Members.Where((SeismicMemberItem m) => m.Selected).ToList();
		if (list.Count != 0 && DseBod1QFFD.Count != 0)
		{
			if (tYtN3cd330a is IMaterialStrengthSource iMaterialStrengthSource2)
			{
				foreach (SeismicMaterialItem item in Materials.Where((SeismicMaterialItem b) => b.UseSource && DseBod1QFFD.Any((SeismicMemberItem m) => m.Material == b.Material)))
				{
					SeismicMaterialItem seismicMaterialItem2 = iMaterialStrengthSource2.u1qhwC00Ed8(item.Material);
					if (string.IsNullOrEmpty(seismicMaterialItem2.SourceError))
					{
						if (seismicMaterialItem2.SourceFc != item.SourceFc)
						{
							throw new InvalidOperationException("Cường độ ETABS đã thay đổi: " + item.Material + ". Hãy kết nối / đọc lại mô hình.");
						}
						continue;
					}
					throw new InvalidOperationException(seismicMaterialItem2.SourceError);
				}
			}
			List<MemberAxialForceRecord> pg2Bop4hoYW = ((ISeismicDataSource)tYtN3cd330a).DI5hw9GkRXJ(DseBod1QFFD, list);
			pane.Results = new ObservableCollection<NormalizedAxialForceResult>(DseBod1QFFD.Select((SeismicMemberItem m) => SeismicCheckCalculator.Axial(m, pg2Bop4hoYW.Where((MemberAxialForceRecord s) => s.Member == m), Materials.FirstOrDefault((SeismicMaterialItem b) => b.Material == m.Material), Ductility, pane.CompressionPositive)));
			pane.Selected = pane.Results.OrderByDescending((NormalizedAxialForceResult r) => r.Utilization).FirstOrDefault();
			pane.pGVNT8bRNyH();
			Snapshot = SourceName + " | " + Model + " | " + Standard + " | " + Ductility + " | " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			pane.Stamp = Snapshot + " | Tổ hợp: " + string.Join(", ", list.Select((SeismicLoadCaseItem c) => c.Name));
			Status = pane.Summary;
			return;
		}
		throw new InvalidOperationException("Chọn ít nhất một tổ hợp và một cấu kiện.");
	}

	public void W8XN3CphSYf()
	{
		Lb9NTdFGkVG();
		XtbN3LTpO8Q();
		if (Gravity == null || XCase == null || YCase == null)
		{
			throw new InvalidOperationException("Chọn Ptot, EX và EY riêng trước khi đọc.");
		}
		List<StoryDeltaInput> list = ((ISeismicDataSource)tYtN3cd330a).B7QhwxWSg7d(Gravity, XCase, YCase);
		foreach (StoryDeltaInput item in list)
		{
			item.PropertyChanged += tmSNTpHZCBT;
			DeltaInputs.Add(item);
		}
		DeltaConfirmed = false;
		Status = $"Đã đọc {list.Count} tầng. Kiểm tra Ptot, đơn vị chuyển vị và hệ số qd trước khi tính.";
	}

	public void Y8qN3itv7OJ()
	{
		fU5NTYBNT8T();
		XtbN3LTpO8Q();
		if (DeltaConfirmed)
		{
			if (DeltaInputs.Count == 0)
			{
				throw new InvalidOperationException("Chưa có dữ liệu tầng.");
			}
			DeltaResults = new ObservableCollection<PDeltaCheckResult>(DeltaInputs.SelectMany((StoryDeltaInput storyDeltaInput_0) => new PDeltaCheckResult[2]
			{
				SeismicCheckCalculator.Delta(storyDeltaInput_0, "X", Qd, AlreadyDesign),
				SeismicCheckCalculator.Delta(storyDeltaInput_0, "Y", Qd, AlreadyDesign)
			}));
			SelectedDelta = DeltaResults.OrderByDescending((PDeltaCheckResult r) => r.Theta).FirstOrDefault();
			Snapshot = SourceName + " | " + Model + " | " + Standard + " | " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			DeltaStamp = Snapshot;
			Status = $"P-Delta: {DeltaInputs.Count} tầng; θmax = {DeltaResults.Max((PDeltaCheckResult r) => r.Theta):0.00000}; thiếu dữ liệu: {Enumerable.Count(DeltaResults, (PDeltaCheckResult r) => !r.Theta.HasValue)}.";
			return;
		}
		throw new InvalidOperationException("Cần xác nhận cơ sở Ptot và chuyển vị P-Delta.");
	}

	public void Dispose()
	{
		V5HNTz17q2C();
		Columns.PropertyChanged -= CekNTAcbPrV;
		Walls.PropertyChanged -= CekNTAcbPrV;
	}

	[CompilerGenerated]
	private void qkCN3eHPI4k()
	{
		Columns.esWNTyoulDL();
	}

	[CompilerGenerated]
	private void TPjN3l8eclw(object? sender, PropertyChangedEventArgs e)
	{
		Columns.esWNTyoulDL();
	}

	[CompilerGenerated]
	private void zPrN3MSPBGU()
	{
		Walls.esWNTyoulDL();
	}

	[CompilerGenerated]
	private void vhWN39RxmAP(object? sender, PropertyChangedEventArgs e)
	{
		Walls.esWNTyoulDL();
	}

	[CompilerGenerated]
	private bool OMxN3xF2JEs(SeismicLoadCaseItem seismicLoadCaseItem_2)
	{
		return string.Equals(seismicLoadCaseItem_2.Name, SelectedCombo.Name, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool OraN3m6o2RA(SeismicLoadCaseItem seismicLoadCaseItem_2)
	{
		return string.Equals(seismicLoadCaseItem_2.Name, SelectedCombo.Name, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool GBVN3j7Psiv(SeismicLoadCaseItem seismicLoadCaseItem_2)
	{
		return string.Equals(seismicLoadCaseItem_2.Name, SelectedCombo.Name, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private IEnumerable<PDeltaCheckResult> VlLN3Ngfu4U(StoryDeltaInput storyDeltaInput_0)
	{
		return new PDeltaCheckResult[2]
		{
			SeismicCheckCalculator.Delta(storyDeltaInput_0, "X", Qd, AlreadyDesign),
			SeismicCheckCalculator.Delta(storyDeltaInput_0, "Y", Qd, AlreadyDesign)
		};
	}

	internal static bool LTJUdr6KzfIRynVTKW0H()
	{
		return dshRUS6KtyB8M2GBi19I == null;
	}
}
