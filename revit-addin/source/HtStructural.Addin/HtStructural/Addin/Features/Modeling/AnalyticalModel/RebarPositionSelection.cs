using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class RebarPositionSelection : ObservableObject
{
	private readonly Action SEVcNdygveb;

	private bool f6qcNpofSdD;

	[CompilerGenerated]
	private readonly string c0CcNtaokEf;

	[CompilerGenerated]
	private readonly string V87cNzQlu92;

	private double JxqccVpcgv1;

	[CompilerGenerated]
	private readonly ObservableCollection<RebarLayoutOption> BfJccnv7fJ4 = new ObservableCollection<RebarLayoutOption>();

	private RebarLayoutOption? jLeccscTXyY;

	private int AedccHrvfrp = 2;

	private int GcTccUH0Ar6 = 18;

	private int mVUccLS9vCt;

	private int UMcccCuE46A = 18;

	private int e70ccixiIqf;

	private int ieZcceVV5no = 18;

	private int jb2cclDIWA6;

	private int UpuccMgCCqu = 18;

	[CompilerGenerated]
	private readonly List<int> rGjcc96gbtM = new List<int> { 0, 1, 2, 3, 4, 5, 6 };

	[CompilerGenerated]
	private readonly List<int> PTwccxegZDp = new List<int> { 2, 3, 4 };

	[CompilerGenerated]
	private readonly ObservableCollection<int> C96ccmmAeSl = new ObservableCollection<int> { 14, 16, 18, 20, 22, 25 };

	private double J84ccjLIB25;

	private string Gh9ccNXFThh = "--";

	private string VhDcccULXkl = "ĐẠT";

	private SolidColorBrush yS1ccT2Clru = new SolidColorBrush(Color.FromRgb(22, 163, 74));

	private string Yc3cc37Hibg = "2d18";

	private double NG1ccZvDoEF = 200.0;

	private string ufwccPWecsf = "";

	private string oDAccREeTwu = "";

	private SolidColorBrush ux0ccJed1xi = new SolidColorBrush(Color.FromRgb(156, 163, 175));

	private static object DxhQGr6tcXbB3G0QjadK;

	public string PositionKey
	{
		[CompilerGenerated]
		get
		{
			return c0CcNtaokEf;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return V87cNzQlu92;
		}
	}

	public double AsReq
	{
		get
		{
			return JxqccVpcgv1;
		}
		set
		{
			if (Math.Abs(JxqccVpcgv1 - value) > 0.0001)
			{
				JxqccVpcgv1 = value;
				OnPropertyChanged("AsReq");
				OnPropertyChanged("AsReqText");
				LgHcNYRdfPE();
			}
		}
	}

	public string AsReqText => $"{AsReq:F2} cm²";

	public ObservableCollection<RebarLayoutOption> Options
	{
		[CompilerGenerated]
		get
		{
			return BfJccnv7fJ4;
		}
	}

	public RebarLayoutOption? SelectedOption
	{
		get
		{
			return jLeccscTXyY;
		}
		set
		{
			if (jLeccscTXyY != value)
			{
				jLeccscTXyY = value;
				OnPropertyChanged("SelectedOption");
				if (!f6qcNpofSdD && value != null)
				{
					riucNAadItd(value);
				}
			}
		}
	}

	public int CsCount
	{
		get
		{
			return AedccHrvfrp;
		}
		set
		{
			if (AedccHrvfrp != value)
			{
				AedccHrvfrp = value;
				OnPropertyChanged("CsCount");
				sGScNoQQ6DR();
			}
		}
	}

	public int CsDiam
	{
		get
		{
			return GcTccUH0Ar6;
		}
		set
		{
			if (GcTccUH0Ar6 != value)
			{
				GcTccUH0Ar6 = value;
				f4dcN46fn08(GcTccUH0Ar6);
				OnPropertyChanged("CsDiam");
				sGScNoQQ6DR();
			}
		}
	}

	public int L1Count
	{
		get
		{
			return mVUccLS9vCt;
		}
		set
		{
			if (mVUccLS9vCt != value)
			{
				mVUccLS9vCt = value;
				OnPropertyChanged("L1Count");
				sGScNoQQ6DR();
			}
		}
	}

	public int L1Diam
	{
		get
		{
			return UMcccCuE46A;
		}
		set
		{
			if (UMcccCuE46A != value)
			{
				UMcccCuE46A = value;
				f4dcN46fn08(UMcccCuE46A);
				OnPropertyChanged("L1Diam");
				sGScNoQQ6DR();
			}
		}
	}

	public int L2Count
	{
		get
		{
			return e70ccixiIqf;
		}
		set
		{
			if (e70ccixiIqf != value)
			{
				e70ccixiIqf = value;
				OnPropertyChanged("L2Count");
				sGScNoQQ6DR();
			}
		}
	}

	public int L2Diam
	{
		get
		{
			return ieZcceVV5no;
		}
		set
		{
			if (ieZcceVV5no != value)
			{
				ieZcceVV5no = value;
				f4dcN46fn08(ieZcceVV5no);
				OnPropertyChanged("L2Diam");
				sGScNoQQ6DR();
			}
		}
	}

	public int L3Count
	{
		get
		{
			return jb2cclDIWA6;
		}
		set
		{
			if (jb2cclDIWA6 != value)
			{
				jb2cclDIWA6 = value;
				OnPropertyChanged("L3Count");
				sGScNoQQ6DR();
			}
		}
	}

	public int L3Diam
	{
		get
		{
			return UpuccMgCCqu;
		}
		set
		{
			if (UpuccMgCCqu != value)
			{
				UpuccMgCCqu = value;
				f4dcN46fn08(UpuccMgCCqu);
				OnPropertyChanged("L3Diam");
				sGScNoQQ6DR();
			}
		}
	}

	public List<int> AvailableCounts
	{
		[CompilerGenerated]
		get
		{
			return rGjcc96gbtM;
		}
	}

	public List<int> AvailableCsCounts
	{
		[CompilerGenerated]
		get
		{
			return PTwccxegZDp;
		}
	}

	public ObservableCollection<int> AvailableDiams
	{
		[CompilerGenerated]
		get
		{
			return C96ccmmAeSl;
		}
	}

	public double AsProv
	{
		get
		{
			return J84ccjLIB25;
		}
		private set
		{
			J84ccjLIB25 = value;
			OnPropertyChanged("AsProv");
			OnPropertyChanged("AsProvText");
		}
	}

	public string AsProvText => $"{AsProv:F2} cm²";

	public string RatioText
	{
		get
		{
			return Gh9ccNXFThh;
		}
		private set
		{
			Gh9ccNXFThh = value;
			OnPropertyChanged("RatioText");
		}
	}

	public string BadgeText
	{
		get
		{
			return VhDcccULXkl;
		}
		private set
		{
			VhDcccULXkl = value;
			OnPropertyChanged("BadgeText");
		}
	}

	public Brush BadgeBackground
	{
		get
		{
			return yS1ccT2Clru;
		}
		private set
		{
			yS1ccT2Clru = (SolidColorBrush)value;
			OnPropertyChanged("BadgeBackground");
		}
	}

	public string FullPattern
	{
		get
		{
			return Yc3cc37Hibg;
		}
		private set
		{
			Yc3cc37Hibg = value;
			OnPropertyChanged("FullPattern");
		}
	}

	public double BeamWidthMm
	{
		get
		{
			return NG1ccZvDoEF;
		}
		set
		{
			if (Math.Abs(NG1ccZvDoEF - value) > 0.001)
			{
				NG1ccZvDoEF = value;
				OnPropertyChanged("BeamWidthMm");
				LgHcNYRdfPE();
			}
		}
	}

	public string LayerSummaryText
	{
		get
		{
			return ufwccPWecsf;
		}
		private set
		{
			ufwccPWecsf = value;
			OnPropertyChanged("LayerSummaryText");
		}
	}

	public string SpacingText
	{
		get
		{
			return oDAccREeTwu;
		}
		private set
		{
			oDAccREeTwu = value;
			OnPropertyChanged("SpacingText");
		}
	}

	public Brush SpacingColor
	{
		get
		{
			return ux0ccJed1xi;
		}
		private set
		{
			ux0ccJed1xi = (SolidColorBrush)value;
			OnPropertyChanged("SpacingColor");
		}
	}

	public void vWmcNE6G1Uo(IEnumerable<int>? diams, params int[] ensureDiams)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (diams != null)
		{
			foreach (int diam in diams)
			{
				if (diam > 0)
				{
					hashSet.Add(diam);
				}
			}
		}
		if (hashSet.Count == 0)
		{
			int[] array = new int[6] { 14, 16, 18, 20, 22, 25 };
			foreach (int item in array)
			{
				hashSet.Add(item);
			}
		}
		if (ensureDiams != null)
		{
			int[] array = ensureDiams;
			foreach (int num in array)
			{
				if (num > 0)
				{
					hashSet.Add(num);
				}
			}
		}
		List<int> list = hashSet.OrderBy((int x) => x).ToList();
		if (list.SequenceEqual(AvailableDiams))
		{
			return;
		}
		AvailableDiams.Clear();
		foreach (int item2 in list)
		{
			AvailableDiams.Add(item2);
		}
	}

	private void f4dcN46fn08(int int_7)
	{
		if (int_7 <= 0 || AvailableDiams.Contains(int_7))
		{
			return;
		}
		List<int> list = (from x in AvailableDiams.Concat(new int[1] { int_7 }).Distinct()
			orderby x
			select x).ToList();
		AvailableDiams.Clear();
		foreach (int item in list)
		{
			AvailableDiams.Add(item);
		}
	}

	public RebarPositionSelection(string string_7, string string_8, Action action_1)
	{
		c0CcNtaokEf = string_7;
		V87cNzQlu92 = string_8;
		SEVcNdygveb = action_1;
	}

	private void sGScNoQQ6DR()
	{
		if (!f6qcNpofSdD)
		{
			LgHcNYRdfPE();
			SEVcNdygveb?.Invoke();
		}
	}

	public void qk2cNkaQeQt(List<RebarLayoutOption> list_2, string string_7)
	{
		f6qcNpofSdD = true;
		try
		{
			Options.Clear();
			foreach (RebarLayoutOption item in list_2)
			{
				Options.Add(item);
			}
			dKccNFt94RZ(string_7);
			string vZ4GuctBAwY = BeamManualRebarViewModel.QcBccBQrmRa(string_7);
			RebarLayoutOption rebarLayoutOption = Options.FirstOrDefault((RebarLayoutOption o) => o.RebarPattern.Equals(vZ4GuctBAwY, StringComparison.OrdinalIgnoreCase));
			if (rebarLayoutOption == null)
			{
				jLeccscTXyY = null;
				OnPropertyChanged("SelectedOption");
			}
			else
			{
				jLeccscTXyY = rebarLayoutOption;
				OnPropertyChanged("SelectedOption");
			}
		}
		finally
		{
			f6qcNpofSdD = false;
		}
		LgHcNYRdfPE();
	}

	private void riucNAadItd(RebarLayoutOption rebarLayoutOption_1)
	{
		f6qcNpofSdD = true;
		try
		{
			if (rebarLayoutOption_1.CsCount > 0)
			{
				CsCount = rebarLayoutOption_1.CsCount;
				CsDiam = ((rebarLayoutOption_1.CsDiam > 0) ? rebarLayoutOption_1.CsDiam : 18);
				L1Count = rebarLayoutOption_1.L1Count;
				L1Diam = ((rebarLayoutOption_1.L1Diam <= 0) ? CsDiam : rebarLayoutOption_1.L1Diam);
				L2Count = rebarLayoutOption_1.L2Count;
				L2Diam = ((rebarLayoutOption_1.L2Diam > 0) ? rebarLayoutOption_1.L2Diam : CsDiam);
				L3Count = rebarLayoutOption_1.L3Count;
				L3Diam = ((rebarLayoutOption_1.L3Diam > 0) ? rebarLayoutOption_1.L3Diam : CsDiam);
			}
			else
			{
				dKccNFt94RZ(rebarLayoutOption_1.RebarPattern);
			}
		}
		finally
		{
			f6qcNpofSdD = false;
		}
		LgHcNYRdfPE();
		SEVcNdygveb?.Invoke();
	}

	public void dKccNFt94RZ(string? string_7)
	{
		string text = BeamManualRebarViewModel.QcBccBQrmRa(string_7);
		if (string.IsNullOrWhiteSpace(text))
		{
			CsCount = 2;
			CsDiam = 18;
			L1Count = 0;
			L1Diam = 18;
			L2Count = 0;
			L2Diam = 18;
			L3Count = 0;
			L3Diam = 18;
			return;
		}
		try
		{
			string[] array = text.Split(new char[1] { '+' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 1)
			{
				if (array.Length != 2)
				{
					if (array.Length != 3)
					{
						if (array.Length >= 4)
						{
							Match match = Regex.Match(array[0], "(\\d+)[dD](\\d+)");
							Match match2 = Regex.Match(array[1], "(\\d+)[dD](\\d+)");
							Match match3 = Regex.Match(array[2], "(\\d+)[dD](\\d+)");
							Match match4 = Regex.Match(array[3], "(\\d+)[dD](\\d+)");
							if (match.Success && match2.Success && match3.Success && match4.Success)
							{
								CsCount = int.Parse(match.Groups[1].Value);
								CsDiam = int.Parse(match.Groups[2].Value);
								L1Count = int.Parse(match2.Groups[1].Value);
								L1Diam = int.Parse(match2.Groups[2].Value);
								L2Count = int.Parse(match3.Groups[1].Value);
								L2Diam = int.Parse(match3.Groups[2].Value);
								L3Count = int.Parse(match4.Groups[1].Value);
								L3Diam = int.Parse(match4.Groups[2].Value);
							}
						}
					}
					else
					{
						Match match5 = Regex.Match(array[0], "(\\d+)[dD](\\d+)");
						Match match6 = Regex.Match(array[1], "(\\d+)[dD](\\d+)");
						Match match7 = Regex.Match(array[2], "(\\d+)[dD](\\d+)");
						if (match5.Success && match6.Success && match7.Success)
						{
							CsCount = int.Parse(match5.Groups[1].Value);
							CsDiam = int.Parse(match5.Groups[2].Value);
							L1Count = int.Parse(match6.Groups[1].Value);
							L1Diam = int.Parse(match6.Groups[2].Value);
							L2Count = int.Parse(match7.Groups[1].Value);
							L2Diam = int.Parse(match7.Groups[2].Value);
							L3Count = 0;
							L3Diam = L2Diam;
						}
					}
					return;
				}
				Match match8 = Regex.Match(array[0], "(\\d+)[dD](\\d+)");
				Match match9 = Regex.Match(array[1], "(\\d+)[dD](\\d+)");
				if (!match8.Success || !match9.Success)
				{
					return;
				}
				int num = int.Parse(match8.Groups[1].Value);
				int num2 = int.Parse(match8.Groups[2].Value);
				int num3 = int.Parse(match9.Groups[1].Value);
				int num4 = int.Parse(match9.Groups[2].Value);
				if (num > 2)
				{
					CsCount = 2;
					CsDiam = num2;
					L1Count = num - 2;
					L1Diam = num2;
					L2Count = num3;
					L2Diam = num4;
				}
				else
				{
					CsCount = num;
					CsDiam = num2;
					if (num3 != 1)
					{
						L1Count = 0;
						L1Diam = num2;
						L2Count = num3;
						L2Diam = num4;
					}
					else
					{
						L1Count = 1;
						L1Diam = num4;
						L2Count = 0;
						L2Diam = num4;
					}
				}
				L3Count = 0;
				L3Diam = num4;
				return;
			}
			Match match10 = Regex.Match(array[0], "(\\d+)[dD](\\d+)");
			if (match10.Success)
			{
				int num5 = int.Parse(match10.Groups[1].Value);
				int num6 = int.Parse(match10.Groups[2].Value);
				if (num5 <= 2)
				{
					CsCount = num5;
					CsDiam = num6;
					L1Count = 0;
					L1Diam = num6;
					L2Count = 0;
					L2Diam = num6;
					L3Count = 0;
					L3Diam = num6;
				}
				else
				{
					CsCount = 2;
					CsDiam = num6;
					L1Count = num5 - 2;
					L1Diam = num6;
					L2Count = 0;
					L2Diam = num6;
					L3Count = 0;
					L3Diam = num6;
				}
			}
		}
		catch
		{
			CsCount = 2;
			CsDiam = 18;
			L1Count = 0;
			L1Diam = 18;
			L2Count = 0;
			L2Diam = 18;
			L3Count = 0;
			L3Diam = 18;
		}
	}

	public void LgHcNYRdfPE()
	{
		double num = ((CsCount > 0 && CsDiam > 0) ? ((double)CsCount * Math.PI * (double)CsDiam * (double)CsDiam / 400.0) : 0.0);
		double num2 = ((L1Count > 0 && L1Diam > 0) ? ((double)L1Count * Math.PI * (double)L1Diam * (double)L1Diam / 400.0) : 0.0);
		double num3 = ((L2Count > 0 && L2Diam > 0) ? ((double)L2Count * Math.PI * (double)L2Diam * (double)L2Diam / 400.0) : 0.0);
		double num4 = ((L3Count > 0 && L3Diam > 0) ? ((double)L3Count * Math.PI * (double)L3Diam * (double)L3Diam / 400.0) : 0.0);
		AsProv = Math.Round(num + num2 + num3 + num4, 2);
		List<string> list = new List<string>();
		if (CsCount > 0 && CsDiam > 0)
		{
			list.Add($"{CsCount}d{CsDiam}");
		}
		if (L1Count > 0 && L1Diam > 0)
		{
			list.Add($"{L1Count}d{L1Diam}");
		}
		if (L2Count > 0 && L2Diam > 0)
		{
			list.Add($"{L2Count}d{L2Diam}");
		}
		if (L3Count > 0 && L3Diam > 0)
		{
			list.Add($"{L3Count}d{L3Diam}");
		}
		FullPattern = ((list.Count <= 0) ? $"{CsCount}d{CsDiam}" : string.Join("+", list));
		int num5 = CsCount + L1Count;
		double num6 = ((BeamWidthMm <= 50.0) ? 200.0 : BeamWidthMm);
		double num7 = 66.0;
		if (num5 <= 1)
		{
			SpacingText = "Hở L1: Rộng rãi (Đạt)";
			SpacingColor = new SolidColorBrush(Color.FromRgb(34, 197, 94));
		}
		else
		{
			double num8 = CsCount * CsDiam + L1Count * L1Diam;
			double num9 = (num6 - num7 - num8) / (double)(num5 - 1);
			if (num9 >= 30.0)
			{
				SpacingText = $"Hở L1: {num9:F0}mm (≥ 30mm Đạt)";
				SpacingColor = new SolidColorBrush(Color.FromRgb(34, 197, 94));
			}
			else
			{
				SpacingText = $"Hở L1: {num9:F0}mm (< 30mm TCVN!)";
				SpacingColor = new SolidColorBrush(Color.FromRgb(239, 68, 68));
			}
		}
		string text;
		if (CsCount == 2 && L1Count == 1)
		{
			text = "L1: 2 góc suốt + 1 kẹp giữa (3 cây)";
		}
		else if (CsCount == 2 && L1Count == 2)
		{
			text = "L1: 2 góc suốt + 2 kẹp giữa (4 cây)";
		}
		else if (CsCount == 2 && L1Count == 0)
		{
			text = "L1: 2 góc suốt (2 cây)";
		}
		else
		{
			text = ((CsCount > 2 && L1Count > 0) ? $"L1: Đan xen ({CsCount} suốt + {L1Count} gia cường = {num5} cây)" : $"L1: {CsCount} cây suốt");
		}
		string text2 = ((L2Count > 0 && L2Diam > 0) ? $", L2: {L2Count}d{L2Diam}" : "");
		string text3 = ((L3Count > 0 && L3Diam > 0) ? $", L3: {L3Count}d{L3Diam}" : "");
		LayerSummaryText = text + text2 + text3;
		bool flag = !(AsReq > 0.0) || AsProv >= AsReq * 0.98;
		double value = ((AsReq <= 0.0) ? 100.0 : (AsProv / AsReq * 100.0));
		RatioText = $"{AsProv:F2} cm² ({value:F0}%)";
		BadgeText = (flag ? "ĐẠT" : "THIẾU THÉP");
		BadgeBackground = (flag ? new SolidColorBrush(Color.FromRgb(22, 163, 74)) : new SolidColorBrush(Color.FromRgb(220, 38, 38)));
	}

	internal static bool dlJCCA6tTJA3eKHPdoua()
	{
		return DxhQGr6tcXbB3G0QjadK == null;
	}
}
