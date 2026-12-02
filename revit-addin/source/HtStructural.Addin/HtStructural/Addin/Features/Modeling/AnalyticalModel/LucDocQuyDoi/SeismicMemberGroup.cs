using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public class SeismicMemberGroup : SeismicObservableBase
{
	[CompilerGenerated]
	private string xbMNT1Q77JZ;

	[CompilerGenerated]
	private string cOMNT7qV38d = "";

	[CompilerGenerated]
	private readonly ObservableCollection<SeismicMemberItem> ydoNTOZBGZX = new ObservableCollection<SeismicMemberItem>();

	private ObservableCollection<NormalizedAxialForceResult> hiONTqhVsHF = new ObservableCollection<NormalizedAxialForceResult>();

	private object mpnNTgiY7Rj;

	private string jw7NTa8JMtY = "";

	private bool QJpNTKaWqaA;

	[CompilerGenerated]
	private readonly ObservableCollection<SeismicLoadCaseItem> lTANTEEVPFv = new ObservableCollection<SeismicLoadCaseItem>();

	private string aOvNT43orKf = "";

	internal static object mldqw36KYSOPrtUVDDrj;

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return xbMNT1Q77JZ;
		}
		[CompilerGenerated]
		set
		{
			xbMNT1Q77JZ = value;
		}
	}

	public string Stamp
	{
		[CompilerGenerated]
		get
		{
			return cOMNT7qV38d;
		}
		[CompilerGenerated]
		set
		{
			cOMNT7qV38d = value;
		}
	}

	public ObservableCollection<SeismicMemberItem> Members
	{
		[CompilerGenerated]
		get
		{
			return ydoNTOZBGZX;
		}
	}

	public ObservableCollection<NormalizedAxialForceResult> Results
	{
		get
		{
			return hiONTqhVsHF;
		}
		set
		{
			hiONTqhVsHF = value;
			N2ANjgoa0ni("Results");
			N2ANjgoa0ni("Summary");
			N2ANjgoa0ni("MaxNu");
			N2ANjgoa0ni("MaxUtilization");
			N2ANjgoa0ni("IsAllPassed");
			N2ANjgoa0ni("WorstMember");
			N2ANjgoa0ni("WorstMemberSummary");
		}
	}

	public NormalizedAxialForceResult Selected
	{
		get
		{
			return (NormalizedAxialForceResult)mpnNTgiY7Rj;
		}
		set
		{
			Set(ref Unsafe.As<object, NormalizedAxialForceResult>(ref mpnNTgiY7Rj), value, "Selected");
		}
	}

	public string Filter
	{
		get
		{
			return jw7NTa8JMtY;
		}
		set
		{
			if (Set(ref jw7NTa8JMtY, value, "Filter"))
			{
				N2ANjgoa0ni("VisibleMembers");
			}
		}
	}

	public IEnumerable<SeismicMemberItem> VisibleMembers => Members.Where((SeismicMemberItem i4uM3KNjFixIn7oZAwt8_0) => string.IsNullOrWhiteSpace(Filter) || (i4uM3KNjFixIn7oZAwt8_0.Id + " " + i4uM3KNjFixIn7oZAwt8_0.Label + " " + i4uM3KNjFixIn7oZAwt8_0.Story + " " + i4uM3KNjFixIn7oZAwt8_0.Material).IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0);

	public ObservableCollection<SeismicLoadCaseItem> Cases
	{
		[CompilerGenerated]
		get
		{
			return lTANTEEVPFv;
		}
	}

	public string CaseFilter
	{
		get
		{
			return aOvNT43orKf;
		}
		set
		{
			if (Set(ref aOvNT43orKf, value, "CaseFilter"))
			{
				N2ANjgoa0ni("VisibleCases");
			}
		}
	}

	public IEnumerable<SeismicLoadCaseItem> VisibleCases => Cases.Where((SeismicLoadCaseItem seismicLoadCaseItem_0) => string.IsNullOrWhiteSpace(CaseFilter) || (seismicLoadCaseItem_0.Name ?? "").IndexOf(CaseFilter, StringComparison.OrdinalIgnoreCase) >= 0);

	public string CasesSummary
	{
		get
		{
			int num = Enumerable.Count(Cases, (SeismicLoadCaseItem c) => c.Selected);
			if (num == 0)
			{
				return "Chua chon to hop nao";
			}
			if (num != Cases.Count || Cases.Count <= 0)
			{
				if (num <= 2)
				{
					return string.Join(", ", from c in Cases
						where c.Selected
						select c.Name);
				}
				return $"{num} to hop da chon";
			}
			return $"Tat ca ({num} to hop)";
		}
	}

	public double MaxNu
	{
		get
		{
			if (Results.Count > 0)
			{
				return Results.Max((NormalizedAxialForceResult r) => r.Nu.GetValueOrDefault());
			}
			return 0.0;
		}
	}

	public double MaxUtilization
	{
		get
		{
			if (Results.Count > 0)
			{
				return Results.Max((NormalizedAxialForceResult r) => r.Utilization.GetValueOrDefault());
			}
			return 0.0;
		}
	}

	public bool IsAllPassed
	{
		get
		{
			if (Results.Count > 0)
			{
				return Results.All((NormalizedAxialForceResult r) => r.Status == "ĐẠT");
			}
			return false;
		}
	}

	public NormalizedAxialForceResult WorstMember => Results.OrderByDescending((NormalizedAxialForceResult r) => r.Utilization.GetValueOrDefault()).FirstOrDefault();

	public string WorstMemberSummary
	{
		get
		{
			NormalizedAxialForceResult worstMember = WorstMember;
			if (worstMember == null)
			{
				return "Chưa có kết quả kiểm tra.";
			}
			return $"{worstMember.Story} / {worstMember.Label} [ID: {worstMember.Id}] • Tổ hợp: {worstMember.Case} • NEd = {worstMember.Compression:0.###} kN (νd = {worstMember.Nu:0.000} / {worstMember.Limit:0.000} • U = {worstMember.Utilization * 100.0:0.0}%)";
		}
	}

	public bool CompressionPositive
	{
		get
		{
			return QJpNTKaWqaA;
		}
		set
		{
			if (Set(ref QJpNTKaWqaA, value, "CompressionPositive"))
			{
				N2ANjgoa0ni("SignDescription");
				N2ANjgoa0ni("SignTooltip");
			}
		}
	}

	public string SignDescription
	{
		get
		{
			if (!CompressionPositive)
			{
				return "Quy ước: ETABS [Nén mang dấu (-)]";
			}
			return "Quy ước: Robot [Nén mang dấu (+)]";
		}
	}

	public string SignTooltip
	{
		get
		{
			if (CompressionPositive)
			{
				return "Nguồn đang quy ước Lực Nén mang dấu DƯƠNG (+) như Robot Structural. Lực âm (-) sẽ coi là kéo (NEd = 0).";
			}
			return "Mặc định ETABS/SAP2000: Lực Nén mang dấu ÂM (-). Lực dương (+) sẽ coi là kéo (NEd = 0).";
		}
	}

	public string Summary
	{
		get
		{
			if (Results.Count != 0)
			{
				return $"{Results.Count} cấu kiện | Đạt: {Enumerable.Count(Results, (NormalizedAxialForceResult x) => x.Status == "ĐẠT")} | Không đạt: {Enumerable.Count(Results, (NormalizedAxialForceResult x) => x.Status == "KHÔNG ĐẠT")} | Chưa đủ/không áp dụng: {Enumerable.Count(Results, (NormalizedAxialForceResult x) => !x.Nu.HasValue)} | Umax: {Results.Max((NormalizedAxialForceResult x) => x.Utilization):0.000}";
			}
			return "Chưa tính. Chọn các cấu kiện kháng chấn chính cần kiểm tra.";
		}
	}

	public void esWNTyoulDL()
	{
		N2ANjgoa0ni("CasesSummary");
		N2ANjgoa0ni("VisibleCases");
	}

	public void K4YNTSCS9SL(bool bool_1)
	{
		foreach (SeismicLoadCaseItem @case in Cases)
		{
			@case.Selected = bool_1;
		}
		esWNTyoulDL();
	}

	public void qFfNTWTE18R()
	{
		foreach (SeismicLoadCaseItem @case in Cases)
		{
			string text = (@case.Name ?? "").ToUpperInvariant();
			@case.Selected = text.Contains("EX") || text.Contains("EY") || text.Contains("DD") || text.Contains("ĐĐ") || text.Contains("SEISMIC") || text.Contains("QUAKE");
		}
		esWNTyoulDL();
	}

	public void pGVNT8bRNyH()
	{
		N2ANjgoa0ni("VisibleMembers");
	}

	public void Clear()
	{
		Results = new ObservableCollection<NormalizedAxialForceResult>();
		Selected = null;
		N2ANjgoa0ni("MaxNu");
		N2ANjgoa0ni("MaxUtilization");
		N2ANjgoa0ni("IsAllPassed");
		N2ANjgoa0ni("WorstMember");
		N2ANjgoa0ni("WorstMemberSummary");
	}

	[CompilerGenerated]
	private bool k6qNT5ZGAUn(SeismicMemberItem i4uM3KNjFixIn7oZAwt8_0)
	{
		if (!string.IsNullOrWhiteSpace(Filter))
		{
			return (i4uM3KNjFixIn7oZAwt8_0.Id + " " + i4uM3KNjFixIn7oZAwt8_0.Label + " " + i4uM3KNjFixIn7oZAwt8_0.Story + " " + i4uM3KNjFixIn7oZAwt8_0.Material).IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	[CompilerGenerated]
	private bool vlrNTuUwgkt(SeismicLoadCaseItem seismicLoadCaseItem_0)
	{
		if (!string.IsNullOrWhiteSpace(CaseFilter))
		{
			return (seismicLoadCaseItem_0.Name ?? "").IndexOf(CaseFilter, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	internal static bool aM3hKq6KdQ8664GnPw6I()
	{
		return mldqw36KYSOPrtUVDDrj == null;
	}
}
