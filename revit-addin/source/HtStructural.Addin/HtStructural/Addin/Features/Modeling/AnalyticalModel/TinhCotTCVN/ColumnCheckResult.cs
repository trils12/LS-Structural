using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class ColumnCheckResult : INotifyPropertyChanged
{
	private int _nx;

	private int _ny;

	private double _barDiameter;

	private string _group;

	private string _label;

	private double _foundationHeight = 700.0;

	private double _dowelHorizontalBend = 400.0;

	private double _topAnchorLength = 300.0;

	private double _spliceGap = 100.0;

	private bool _isMapped;

	private string _revitColumnUniqueId;

	private string _revitColumnMark;

	private bool _isSizeMatched;

	private string _revitSizeDisplay;

	internal static object urRgDH6DHnfB7fb0ih9W;

	public string Story { get; set; }

	public string Group
	{
		get
		{
			return _group;
		}
		set
		{
			if (_group != value)
			{
				OldGroup = _group;
				_group = value;
				OnPropertyChanged("Group");
			}
		}
	}

	public string OldGroup { get; set; }

	public string Label
	{
		get
		{
			return _label;
		}
		set
		{
			if (_label != value)
			{
				_label = value;
				OnPropertyChanged("Label");
			}
		}
	}

	public string OriginalName { get; set; }

	public string UniqueName { get; set; }

	public double FoundationHeight
	{
		get
		{
			return _foundationHeight;
		}
		set
		{
			_foundationHeight = value;
			OnPropertyChanged("FoundationHeight");
		}
	}

	public double DowelHorizontalBend
	{
		get
		{
			return _dowelHorizontalBend;
		}
		set
		{
			_dowelHorizontalBend = value;
			OnPropertyChanged("DowelHorizontalBend");
		}
	}

	public double TopAnchorLength
	{
		get
		{
			return _topAnchorLength;
		}
		set
		{
			_topAnchorLength = value;
			OnPropertyChanged("TopAnchorLength");
		}
	}

	public double SpliceGap
	{
		get
		{
			return _spliceGap;
		}
		set
		{
			_spliceGap = value;
			OnPropertyChanged("SpliceGap");
		}
	}

	public string SectionDisplay { get; set; }

	public double HeightDisplay { get; set; }

	public double X { get; set; }

	public double Y { get; set; }

	public double ZBase { get; set; }

	public double Angle { get; set; }

	public string RebarDisplay { get; set; }

	public string LabelSortValue
	{
		get
		{
			string source = Label ?? "";
			string s = new string(source.Where(char.IsDigit).ToArray());
			string value = new string(source.TakeWhile((char c) => !char.IsDigit(c)).ToArray());
			int result = 0;
			int.TryParse(s, out result);
			double value2 = ZBase + 10000.0;
			return $"{value}_{result:D5}_{value2:00000.000}";
		}
	}

	public int Nx
	{
		get
		{
			return _nx;
		}
		set
		{
			_nx = value;
			OnPropertyChanged("Nx");
			UpdateRebarDisplay();
		}
	}

	public int Ny
	{
		get
		{
			return _ny;
		}
		set
		{
			_ny = value;
			OnPropertyChanged("Ny");
			UpdateRebarDisplay();
		}
	}

	public double BarDiameter
	{
		get
		{
			return _barDiameter;
		}
		set
		{
			_barDiameter = value;
			OnPropertyChanged("BarDiameter");
			UpdateRebarDisplay();
		}
	}

	public int TotalBarsComputed => 2 * (Nx + Ny) - 4;

	public double AsProvided => Math.Round((double)TotalBarsComputed * Math.PI * Math.Pow(BarDiameter, 2.0) / 400.0, 1);

	public string Combo { get; set; }

	public double Station { get; set; }

	public double Nz { get; set; }

	public double Mx_star { get; set; }

	public double My_star { get; set; }

	public double Mxy_star { get; set; }

	public double Eta_y { get; set; }

	public double Eta_x { get; set; }

	public double Theta { get; set; }

	public double FS { get; set; }

	public double RequiredFs { get; set; } = 1.0;

	public string CalculationIssue { get; set; } = "";

	public bool HasCalcSnapshot { get; set; }

	public ConcreteGrade CalcConcreteGrade { get; set; } = ConcreteGrade.B25;

	public RebarGrade CalcRebarGrade { get; set; } = RebarGrade.CB400V;

	public RebarGrade CalcStirrupGrade { get; set; }

	public double CalcGammaB { get; set; } = 0.85;

	public double CalcCover { get; set; } = 30.0;

	public double CalcPsiX { get; set; } = 0.7;

	public double CalcPsiY { get; set; } = 0.7;

	public bool CalcUseCustomPhiL { get; set; }

	public double CalcPhiL_X { get; set; } = 2.0;

	public double CalcPhiL_Y { get; set; } = 2.0;

	public string CalculationInputsSummary { get; set; } = "";

	public string MethodSummary => "Tiết diện: mô hình biến dạng phi tuyến N–Mx–My; giả thiết tiết diện phẳng, tích phân ứng suất bê tông và từng thanh thép để dựng mặt tương tác. Uốn dọc: khuếch đại mô men theo η = 1/(1 − N/Ncr). Đây không phải phân tích phi tuyến toàn khung.";

	public string AssessmentSummary
	{
		get
		{
			if (string.IsNullOrEmpty(CalculationIssue))
			{
				return (IsPass ? "ĐẠT kiểm tra N–Mx–My" : "KHÔNG ĐẠT kiểm tra N–Mx–My") + $" — FS = {FS:F4}; điều kiện FS ≥ 1 xét trước làm tròn.\nFS là hệ số nhân đồng thời (N, Mx*, My*) đến mặt sức chịu lực tiết diện; không phải hệ số tải gây mất ổn định toàn khung.";
			}
			return "KHÔNG ĐẠT: " + CalculationIssue + "\nKhông dùng mô men hiển thị để kết luận sức chịu lực khi phép khuếch đại không hợp lệ.";
		}
	}

	public string StabilitySummary
	{
		get
		{
			if (!string.IsNullOrEmpty(CalculationIssue))
			{
				return "Ổn định/khuếch đại: không áp dụng — xem lý do không đạt.";
			}
			if (Nz > 0.0)
			{
				double value = (HasCalcSnapshot ? CalcPhiL_X : Math.Min(2.0, 1.0 + RatioML_x));
				double value2 = ((!HasCalcSnapshot) ? Math.Min(2.0, 1.0 + RatioML_y) : CalcPhiL_Y);
				return $"N = {Nz:F1} kN; Ncr,x / Ncr,y = {Ncr_x:F1} / {Ncr_y:F1} kN.\nη(Mx) / η(My) = {Eta_y:F4} / {Eta_x:F4}.\nML1/ML (x / y) = {RatioML_x:F3} / {RatioML_y:F3}; φL = {value:F3} / {value2:F3}.";
			}
			return "Không khuếch đại do lực nén (N ≤ 0).";
		}
	}

	public string ScopeSummary => "Đã kiểm toán đồng bộ: ULS N-Mx-My phi tuyến 3D, uốn dọc TCVN, độ mảnh λ ≤ 120, lực cắt dải nén nghiêng Qb,max, lực cắt bê tông & cốt đai vùng gối/nhịp, và hàm lượng cốt thép dọc.";

	public bool IsPass
	{
		get
		{
			if (!string.IsNullOrEmpty(CalculationIssue) || double.IsNaN(FS) || double.IsInfinity(FS) || !(FS >= 1.0) || !PassShear)
			{
				return false;
			}
			return PassSlenderness;
		}
	}

	public double SteelRatio { get; set; }

	public double MaxSteelRatioLimit { get; set; }

	public bool IsOverSteelRatio => SteelRatio > MaxSteelRatioLimit;

	public bool IsWarning
	{
		get
		{
			if (IsPass && !IsOverSteelRatio)
			{
				if (RequiredFs <= 1.0)
				{
					return false;
				}
				return FS < RequiredFs;
			}
			return true;
		}
	}

	public string NoteText
	{
		get
		{
			if (string.IsNullOrEmpty(CalculationIssue))
			{
				bool flag = double.IsNaN(FS) || double.IsInfinity(FS) || FS < 1.0;
				if (!(!PassSlenderness & flag))
				{
					if (!PassSlenderness)
					{
						return "Lambda > 120";
					}
					if (!(!PassShear & flag))
					{
						if (PassShear)
						{
							if (!(IsOverSteelRatio & flag))
							{
								if (IsOverSteelRatio)
								{
									return "Tang tiet dien!";
								}
								if (flag)
								{
									return "FS < 1";
								}
								if (RequiredFs > 1.0 && !(FS >= RequiredFs))
								{
									return $"FS < {RequiredFs:F2}";
								}
								return "";
							}
							return "Tang TD, FS<1";
						}
						return "Khong dat cat";
					}
					return "Khong dat cat, FS<1";
				}
				return "Lambda>120, FS<1";
			}
			return CalculationIssue;
		}
	}

	public double VDemand_kN { get; set; }

	public double QbMax_kN { get; set; }

	public bool PassWebCrush { get; set; } = true;

	public double QbN_kN { get; set; }

	public double VCapSupport_kN { get; set; }

	public bool PassShearSupport { get; set; } = true;

	public double VCapSpan_kN { get; set; }

	public bool PassShearSpan { get; set; } = true;

	public int StirrupBranches { get; set; } = 2;

	public double StirrupDiameter { get; set; } = 8.0;

	public int StirrupSpacingSupport { get; set; } = 100;

	public int StirrupSpacingSpan { get; set; } = 200;

	public string StirrupRecommendation { get; set; } = "";

	public string StirrupAsw { get; set; } = "";

	public bool PassShear
	{
		get
		{
			if (!PassWebCrush || !PassShearSupport)
			{
				return false;
			}
			return PassShearSpan;
		}
	}

	public bool PassSlenderness
	{
		get
		{
			if (Lambda_x > 120.0001)
			{
				return false;
			}
			return Lambda_y <= 120.0001;
		}
	}

	public ObservableCollection<CheckResult> Checklist { get; set; } = new ObservableCollection<CheckResult>();

	public double Mx_orig { get; set; }

	public double My_orig { get; set; }

	public double E1x { get; set; }

	public double E0y_rand { get; set; }

	public double E0x { get; set; }

	public double Lambda_x { get; set; }

	public double Ix_radius { get; set; }

	public double Ncr_x { get; set; }

	public double Dx_val { get; set; }

	public double L0x { get; set; }

	public double Kb_x { get; set; }

	public double RatioML_x { get; set; }

	public double Ib_x { get; set; }

	public double Is_x { get; set; }

	public double E1y { get; set; }

	public double E0x_rand { get; set; }

	public double E0y { get; set; }

	public double Lambda_y { get; set; }

	public double Iy_radius { get; set; }

	public double Ncr_y { get; set; }

	public double Dy_val { get; set; }

	public double L0y { get; set; }

	public double Kb_y { get; set; }

	public double RatioML_y { get; set; }

	public double Ib_y { get; set; }

	public double Is_y { get; set; }

	public bool IsMapped
	{
		get
		{
			return _isMapped;
		}
		set
		{
			_isMapped = value;
			OnPropertyChanged("IsMapped");
			OnPropertyChanged("MappingStatusDisplay");
		}
	}

	public string RevitColumnUniqueId
	{
		get
		{
			return _revitColumnUniqueId;
		}
		set
		{
			_revitColumnUniqueId = value;
			OnPropertyChanged("RevitColumnUniqueId");
		}
	}

	public string RevitColumnMark
	{
		get
		{
			return _revitColumnMark;
		}
		set
		{
			_revitColumnMark = value;
			OnPropertyChanged("RevitColumnMark");
		}
	}

	public bool IsSizeMatched
	{
		get
		{
			return _isSizeMatched;
		}
		set
		{
			_isSizeMatched = value;
			OnPropertyChanged("IsSizeMatched");
			OnPropertyChanged("MappingStatusDisplay");
		}
	}

	public string RevitSizeDisplay
	{
		get
		{
			return _revitSizeDisplay;
		}
		set
		{
			_revitSizeDisplay = value;
			OnPropertyChanged("RevitSizeDisplay");
		}
	}

	public string MappingStatusDisplay
	{
		get
		{
			if (!IsMapped)
			{
				return "Chua map";
			}
			if (IsSizeMatched)
			{
				return "Khop";
			}
			return "Lech TD";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void UpdateRebarDisplay()
	{
		if (_nx > 0 && _ny > 0 && _barDiameter > 0.0)
		{
			RebarDisplay = $"{TotalBarsComputed}d{_barDiameter:F0}";
			OnPropertyChanged("RebarDisplay");
			OnPropertyChanged("TotalBarsComputed");
			OnPropertyChanged("AsProvided");
		}
	}

	public void UpdateCalculation(ColumnCheckResult source)
	{
		Nz = source.Nz;
		Mx_orig = source.Mx_orig;
		My_orig = source.My_orig;
		Mx_star = source.Mx_star;
		My_star = source.My_star;
		Mxy_star = source.Mxy_star;
		Eta_x = source.Eta_x;
		Eta_y = source.Eta_y;
		Theta = source.Theta;
		FS = source.FS;
		RequiredFs = source.RequiredFs;
		CalculationIssue = source.CalculationIssue;
		HasCalcSnapshot = source.HasCalcSnapshot;
		CalcConcreteGrade = source.CalcConcreteGrade;
		CalcRebarGrade = source.CalcRebarGrade;
		CalcStirrupGrade = source.CalcStirrupGrade;
		CalcGammaB = source.CalcGammaB;
		CalcCover = source.CalcCover;
		CalcPsiX = source.CalcPsiX;
		CalcPsiY = source.CalcPsiY;
		CalcUseCustomPhiL = source.CalcUseCustomPhiL;
		CalcPhiL_X = source.CalcPhiL_X;
		CalcPhiL_Y = source.CalcPhiL_Y;
		CalculationInputsSummary = source.CalculationInputsSummary;
		E1x = source.E1x;
		E0y_rand = source.E0y_rand;
		E0x = source.E0x;
		Lambda_x = source.Lambda_x;
		Ix_radius = source.Ix_radius;
		Ncr_x = source.Ncr_x;
		Dx_val = source.Dx_val;
		L0x = source.L0x;
		Kb_x = source.Kb_x;
		RatioML_x = source.RatioML_x;
		Ib_x = source.Ib_x;
		Is_x = source.Is_x;
		E1y = source.E1y;
		E0x_rand = source.E0x_rand;
		E0y = source.E0y;
		Lambda_y = source.Lambda_y;
		Iy_radius = source.Iy_radius;
		Ncr_y = source.Ncr_y;
		Dy_val = source.Dy_val;
		L0y = source.L0y;
		Kb_y = source.Kb_y;
		RatioML_y = source.RatioML_y;
		Ib_y = source.Ib_y;
		Is_y = source.Is_y;
		VDemand_kN = source.VDemand_kN;
		QbMax_kN = source.QbMax_kN;
		PassWebCrush = source.PassWebCrush;
		QbN_kN = source.QbN_kN;
		VCapSupport_kN = source.VCapSupport_kN;
		PassShearSupport = source.PassShearSupport;
		VCapSpan_kN = source.VCapSpan_kN;
		PassShearSpan = source.PassShearSpan;
		StirrupBranches = source.StirrupBranches;
		StirrupDiameter = source.StirrupDiameter;
		StirrupSpacingSupport = source.StirrupSpacingSupport;
		StirrupSpacingSpan = source.StirrupSpacingSpan;
		StirrupRecommendation = source.StirrupRecommendation;
		StirrupAsw = source.StirrupAsw;
		Checklist.Clear();
		if (source.Checklist != null)
		{
			foreach (CheckResult item in source.Checklist)
			{
				Checklist.Add(item);
			}
		}
		OnPropertyChanged(string.Empty);
	}

	protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool qpb9DQ6DUaMecOHIcLGN()
	{
		return urRgDH6DHnfB7fb0ih9W == null;
	}
}
