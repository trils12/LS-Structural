using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using System.Xml;
using System.Xml.Serialization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class BeamRebarConfigViewModel : INotifyPropertyChanged
{
	private readonly string obmjSH8RwY4;

	private BeamRebarConfig QjSjSUPXp6l;

	[CompilerGenerated]
	private ObservableCollection<LongitudinalRebarRule> EHBjSL90Knx = new ObservableCollection<LongitudinalRebarRule>();

	[CompilerGenerated]
	private ObservableCollection<StirrupRebarRule> whkjSCbf0KL = new ObservableCollection<StirrupRebarRule>();

	[CompilerGenerated]
	private ObservableCollection<RebarDiameterOption> zhCjSiGF89M;

	[CompilerGenerated]
	private ObservableCollection<RebarDiameterOption> iOvjSeGj7o5;

	[CompilerGenerated]
	private ObservableCollection<StirrupSpacingChoice> AaXjSlbtOZr;

	[CompilerGenerated]
	private ObservableCollection<StirrupSpacingChoice> IEMjSMIblR3;

	private string ziPjS99Zb0K = "Cấu hình sẵn sàng.";

	[CompilerGenerated]
	private List<double> vBRjSxGLlWk = new List<double>();

	[CompilerGenerated]
	private readonly ICommand FDGjSmR2BJk;

	[CompilerGenerated]
	private readonly ICommand bh7jSjqTHeZ;

	[CompilerGenerated]
	private readonly ICommand exYjSNNXjba;

	[CompilerGenerated]
	private Action nO1jScoNdQo;

	private static object uWphFe656u096Z2b5LWF;

	public BeamRebarConfig Config => QjSjSUPXp6l;

	public ObservableCollection<LongitudinalRebarRule> LongitudinalRules
	{
		[CompilerGenerated]
		get
		{
			return EHBjSL90Knx;
		}
		[CompilerGenerated]
		set
		{
			EHBjSL90Knx = value;
		}
	}

	public ObservableCollection<StirrupRebarRule> StirrupRules
	{
		[CompilerGenerated]
		get
		{
			return whkjSCbf0KL;
		}
		[CompilerGenerated]
		set
		{
			whkjSCbf0KL = value;
		}
	}

	public ObservableCollection<RebarDiameterOption> AvailableLongRebars
	{
		[CompilerGenerated]
		get
		{
			return zhCjSiGF89M;
		}
		[CompilerGenerated]
		set
		{
			zhCjSiGF89M = value;
		}
	}

	public ObservableCollection<RebarDiameterOption> AvailableStirrupRebars
	{
		[CompilerGenerated]
		get
		{
			return iOvjSeGj7o5;
		}
		[CompilerGenerated]
		set
		{
			iOvjSeGj7o5 = value;
		}
	}

	public ObservableCollection<StirrupSpacingChoice> AvailableStirrupSupportSpacings
	{
		[CompilerGenerated]
		get
		{
			return AaXjSlbtOZr;
		}
		[CompilerGenerated]
		set
		{
			AaXjSlbtOZr = value;
		}
	}

	public ObservableCollection<StirrupSpacingChoice> AvailableStirrupSpacings
	{
		[CompilerGenerated]
		get
		{
			return IEMjSMIblR3;
		}
		[CompilerGenerated]
		set
		{
			IEMjSMIblR3 = value;
		}
	}

	public bool IsSeismicDetailing
	{
		get
		{
			return QjSjSUPXp6l?.IsSeismicDetailing ?? false;
		}
		set
		{
			if (QjSjSUPXp6l != null)
			{
				QjSjSUPXp6l.IsSeismicDetailing = value;
				OnPropertyChanged("IsSeismicDetailing");
			}
		}
	}

	public int StirrupSpacingSupport
	{
		get
		{
			return QjSjSUPXp6l?.StirrupSpacingSupport ?? 100;
		}
		set
		{
			if (QjSjSUPXp6l != null)
			{
				QjSjSUPXp6l.StirrupSpacingSupport = value;
				OnPropertyChanged("StirrupSpacingSupport");
			}
		}
	}

	public bool AutoCheckCrack
	{
		get
		{
			return QjSjSUPXp6l?.AutoCheckCrack ?? true;
		}
		set
		{
			if (QjSjSUPXp6l != null)
			{
				QjSjSUPXp6l.AutoCheckCrack = value;
				OnPropertyChanged("AutoCheckCrack");
			}
		}
	}

	public bool FillL1BeforeL2
	{
		get
		{
			return QjSjSUPXp6l?.FillL1BeforeL2 ?? true;
		}
		set
		{
			if (QjSjSUPXp6l != null)
			{
				QjSjSUPXp6l.FillL1BeforeL2 = value;
				OnPropertyChanged("FillL1BeforeL2");
			}
		}
	}

	public double StirrupRsw
	{
		get
		{
			return QjSjSUPXp6l?.StirrupRsw ?? 170.0;
		}
		set
		{
			if (QjSjSUPXp6l != null)
			{
				QjSjSUPXp6l.StirrupRsw = value;
				OnPropertyChanged("StirrupRsw");
				OnPropertyChanged("StirrupGradeDisplay");
			}
		}
	}

	public string StirrupGradeDisplay
	{
		get
		{
			if (Math.Abs(StirrupRsw - 210.0) >= 5.0)
			{
				if (Math.Abs(StirrupRsw - 280.0) >= 5.0)
				{
					if (Math.Abs(StirrupRsw - 300.0) >= 5.0)
					{
						return "CB240T (170 MPa)";
					}
					return "CB500V (300 MPa)";
				}
				return "CB400V (280 MPa)";
			}
			return "CB300T (210 MPa)";
		}
	}

	public string StatusMessage
	{
		get
		{
			return ziPjS99Zb0K;
		}
		set
		{
			ziPjS99Zb0K = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public List<double> ModelBeamWidths
	{
		[CompilerGenerated]
		get
		{
			return vBRjSxGLlWk;
		}
		[CompilerGenerated]
		set
		{
			vBRjSxGLlWk = value;
		}
	}

	public bool EqualSupportReinforcement
	{
		get
		{
			return QjSjSUPXp6l?.EqualSupportReinforcement ?? true;
		}
		set
		{
			if (QjSjSUPXp6l != null)
			{
				QjSjSUPXp6l.EqualSupportReinforcement = value;
				OnPropertyChanged("EqualSupportReinforcement");
			}
		}
	}

	public bool PreferTwoLayers
	{
		get
		{
			return QjSjSUPXp6l?.PreferTwoLayers ?? false;
		}
		set
		{
			if (QjSjSUPXp6l != null)
			{
				QjSjSUPXp6l.PreferTwoLayers = value;
				OnPropertyChanged("PreferTwoLayers");
			}
		}
	}

	public int MaxDiameterDiffInLayer
	{
		get
		{
			return QjSjSUPXp6l?.MaxDiameterDiffInLayer ?? 4;
		}
		set
		{
			if (QjSjSUPXp6l != null)
			{
				QjSjSUPXp6l.MaxDiameterDiffInLayer = value;
				OnPropertyChanged("MaxDiameterDiffInLayer");
			}
		}
	}

	public int MaxDiameterDiffBetweenLayers
	{
		get
		{
			return QjSjSUPXp6l?.MaxDiameterDiffBetweenLayers ?? 8;
		}
		set
		{
			if (QjSjSUPXp6l != null)
			{
				QjSjSUPXp6l.MaxDiameterDiffBetweenLayers = value;
				OnPropertyChanged("MaxDiameterDiffBetweenLayers");
			}
		}
	}

	public bool AllowBiggerAddRebar
	{
		get
		{
			return QjSjSUPXp6l?.AllowBiggerAddRebar ?? false;
		}
		set
		{
			if (QjSjSUPXp6l != null)
			{
				QjSjSUPXp6l.AllowBiggerAddRebar = value;
				OnPropertyChanged("AllowBiggerAddRebar");
				OnPropertyChanged("NotAllowBiggerAddRebar");
			}
		}
	}

	public bool NotAllowBiggerAddRebar
	{
		get
		{
			return !AllowBiggerAddRebar;
		}
		set
		{
			AllowBiggerAddRebar = !value;
		}
	}

	public ICommand SaveCommand
	{
		[CompilerGenerated]
		get
		{
			return FDGjSmR2BJk;
		}
	}

	public ICommand ResetDefaultCommand
	{
		[CompilerGenerated]
		get
		{
			return bh7jSjqTHeZ;
		}
	}

	public ICommand ScanModelBeamWidthsCommand
	{
		[CompilerGenerated]
		get
		{
			return exYjSNNXjba;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return nO1jScoNdQo;
		}
		[CompilerGenerated]
		set
		{
			nO1jScoNdQo = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public BeamRebarConfigViewModel(IEnumerable<double> ienumerable_0 = null)
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Revit", "Config");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		obmjSH8RwY4 = Path.Combine(text, "beam_rebar_layout_v1.xml");
		if (ienumerable_0 != null)
		{
			ModelBeamWidths = (from b in ienumerable_0.Where((double b) => b > 50.0).Distinct()
				orderby b
				select b).ToList();
		}
		FDGjSmR2BJk = new RelayCommand(xqgjytTFL5C);
		bh7jSjqTHeZ = new RelayCommand(oOfjyz9fuVJ);
		exYjSNNXjba = new RelayCommand(WLljyAZ2YQq);
		fgQjyY2WbTY();
	}

	private void WLljyAZ2YQq(object object_1)
	{
		lIhjyFeTrJG(ModelBeamWidths);
	}

	public void lIhjyFeTrJG(IEnumerable<double> ienumerable_0)
	{
		List<double> list = ((ienumerable_0 == null) ? new List<double>() : (from b in (from b in ienumerable_0
				where b > 50.0
				select Math.Round(b)).Distinct()
			orderby b
			select b).ToList());
		if (list.Count != 0)
		{
			LongitudinalRules.Clear();
			StirrupRules.Clear();
			foreach (double item in list)
			{
				string text = "2";
				int num = 1;
				int num2 = 2;
				int num3 = 0;
				string text2 = "";
				if (item >= 150.0)
				{
					if (item >= 200.0)
					{
						if (item >= 300.0)
						{
							if (item >= 400.0)
							{
								if (item >= 500.0)
								{
									if (item >= 600.0)
									{
										if (item >= 700.0)
										{
											if (item >= 900.0)
											{
												text = "6, 9";
												num = 5;
												num2 = 8;
												num3 = 0;
												text2 = "Dầm chuyển bản lớn (b ≥ 900mm)";
											}
											else
											{
												text = "4, 7";
												num = 4;
												num2 = 7;
												num3 = 0;
												text2 = "CS 4 hoặc 7 cây, L1 4 cây kẹp giữa";
											}
										}
										else
										{
											text = "4, 6";
											num = 4;
											num2 = 6;
											num3 = 0;
											text2 = "CS 4 hoặc 6 cây, L1 4 cây kẹp giữa";
										}
									}
									else
									{
										text = "4, 5";
										num = 3;
										num2 = 5;
										num3 = 0;
										text2 = "CS 4 hoặc 5 cây, L1 3 cây kẹp giữa";
									}
								}
								else
								{
									text = "3, 4";
									num = 2;
									num2 = 4;
									num3 = 0;
									text2 = "CS 3 hoặc 4 cây, L1 2 cây kẹp giữa";
								}
							}
							else
							{
								text = "2, 3";
								num = 1;
								num2 = 3;
								num3 = 0;
								text2 = "CS 2 hoặc 3 cây, L1 1 cây kẹp giữa";
							}
						}
						else
						{
							text = "2, 3";
							num = 1;
							num2 = 2;
							num3 = 0;
							text2 = "Lớp 1 tối đa 3 cây, Lớp 2 2 cây";
						}
					}
					else
					{
						text = "2";
						num = 0;
						num2 = 2;
						num3 = 0;
						text2 = "Lớp 1 tối đa 2 cây góc";
					}
				}
				else
				{
					text = "1";
					num = 0;
					num2 = 1;
					num3 = 1;
					text2 = "Dầm cực hẹp, 1 cây/lớp";
				}
				LongitudinalRules.Add(new LongitudinalRebarRule($"b = {item} (Model)", item, item, text, num, num2, num3, text2));
				string text3 = "2";
				string text4 = "d6, d8";
				string text5 = "100, 120, 150";
				string text6 = "150, 200";
				string text7 = "Đai 2 nhánh d6/d8";
				if (!(item < 150.0))
				{
					if (item >= 300.0)
					{
						if (item >= 500.0)
						{
							if (item >= 700.0)
							{
								if (item >= 900.0)
								{
									text3 = "6";
									text4 = "d10, d12";
									text5 = "100, 150";
									text6 = "150, 200";
									text7 = "Bắt buộc 6 nhánh đai theo TCVN";
								}
								else
								{
									text3 = "4, 6";
									text4 = "d10, d12";
									text5 = "100, 150";
									text6 = "150, 200";
									text7 = "Đai 4 đến 6 nhánh";
								}
							}
							else
							{
								text3 = "4";
								text4 = "d8, d10";
								text5 = "100, 150";
								text6 = "150, 200";
								text7 = "Đai 4 nhánh (2 đai lồng)";
							}
						}
						else
						{
							text3 = "2, 4";
							text4 = "d8, d10";
							text5 = "100, 150";
							text6 = "150, 200";
							text7 = "Thử 2 nhánh -> 4 nhánh khi V lớn";
						}
					}
					else
					{
						text3 = "2";
						text4 = "d6, d8";
						text5 = "100, 120, 150";
						text6 = "150, 200";
						text7 = "Đai 2 nhánh d6/d8";
					}
				}
				else
				{
					text3 = "2";
					text4 = "d6";
					text5 = "100";
					text6 = "150, 200";
					text7 = "Đai 2 nhánh d6";
				}
				StirrupRules.Add(new StirrupRebarRule($"b = {item} (Model)", item, item, text3, text4, text5, text6, text7));
			}
			StatusMessage = $"✓ Đã quét mô hình thành công: Nhận diện {list.Count} loại bề rộng dầm thực tế ({string.Join(", ", list)} mm).";
		}
		else
		{
			StatusMessage = "Khong tim thay be rong dam trong mo hinh, da nap dai chuan TCVN.";
			QjSjSUPXp6l = M3cjSs89Ujv();
			pHajydtMgXf();
		}
	}

	private void fgQjyY2WbTY()
	{
		bool flag = false;
		if (!File.Exists(obmjSH8RwY4))
		{
			QjSjSUPXp6l = M3cjSs89Ujv();
		}
		else
		{
			try
			{
				bool flag2 = false;
				XmlReaderSettings settings = new XmlReaderSettings
				{
					DtdProcessing = DtdProcessing.Prohibit
				};
				using (XmlReader xmlReader = XmlReader.Create(obmjSH8RwY4, settings))
				{
					if (xmlReader.MoveToContent() == XmlNodeType.Element)
					{
						flag2 = string.Equals(xmlReader.Name, "BeamRebarConfig", StringComparison.Ordinal);
					}
				}
				if (flag2)
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(BeamRebarConfig));
					using (StreamReader textReader = new StreamReader(obmjSH8RwY4, Encoding.UTF8))
					{
						QjSjSUPXp6l = xmlSerializer.Deserialize(textReader) as BeamRebarConfig;
					}
					if (QjSjSUPXp6l == null)
					{
						QjSjSUPXp6l = M3cjSs89Ujv();
						flag = true;
					}
				}
				else
				{
					QjSjSUPXp6l = M3cjSs89Ujv();
					flag = true;
				}
			}
			catch (Exception)
			{
				QjSjSUPXp6l = M3cjSs89Ujv();
				flag = true;
			}
		}
		if (QjSjSUPXp6l.LongitudinalRules == null)
		{
			QjSjSUPXp6l.LongitudinalRules = new List<LongitudinalRebarRule>();
		}
		if (QjSjSUPXp6l.StirrupRules == null)
		{
			QjSjSUPXp6l.StirrupRules = new List<StirrupRebarRule>();
		}
		if (QjSjSUPXp6l.AvailableLongRebars == null)
		{
			QjSjSUPXp6l.AvailableLongRebars = new List<int> { 16, 20, 25 };
		}
		if (QjSjSUPXp6l.AvailableStirrupRebars == null)
		{
			QjSjSUPXp6l.AvailableStirrupRebars = new List<int> { 10 };
		}
		if (QjSjSUPXp6l.AvailableStirrupSupportSpacings == null)
		{
			QjSjSUPXp6l.AvailableStirrupSupportSpacings = new List<int> { 50, 60, 70, 80, 90, 100 };
		}
		if (QjSjSUPXp6l.AvailableStirrupSpacings == null)
		{
			QjSjSUPXp6l.AvailableStirrupSpacings = new List<int>
			{
				50, 60, 70, 80, 90, 100, 120, 130, 140, 150,
				160, 170, 180, 190, 200
			};
		}
		if (!QjSjSUPXp6l.HasMigratedSmallSpacings)
		{
			int[] array = new int[6] { 50, 60, 70, 80, 90, 100 };
			foreach (int item in array)
			{
				if (!QjSjSUPXp6l.AvailableStirrupSupportSpacings.Contains(item))
				{
					QjSjSUPXp6l.AvailableStirrupSupportSpacings.Add(item);
				}
			}
			QjSjSUPXp6l.AvailableStirrupSupportSpacings.Sort();
			array = new int[5] { 50, 60, 70, 80, 90 };
			foreach (int item2 in array)
			{
				if (!QjSjSUPXp6l.AvailableStirrupSpacings.Contains(item2))
				{
					QjSjSUPXp6l.AvailableStirrupSpacings.Add(item2);
				}
			}
			QjSjSUPXp6l.AvailableStirrupSpacings.Sort();
			QjSjSUPXp6l.HasMigratedSmallSpacings = true;
			flag = true;
		}
		if (flag)
		{
			try
			{
				JgfjypMYRTe();
			}
			catch (Exception)
			{
			}
		}
		pHajydtMgXf();
	}

	private void pHajydtMgXf()
	{
		LongitudinalRules.Clear();
		foreach (LongitudinalRebarRule longitudinalRule in QjSjSUPXp6l.LongitudinalRules)
		{
			LongitudinalRules.Add(longitudinalRule);
		}
		StirrupRules.Clear();
		foreach (StirrupRebarRule stirrupRule in QjSjSUPXp6l.StirrupRules)
		{
			StirrupRules.Add(stirrupRule);
		}
		if (AvailableLongRebars != null)
		{
			AvailableLongRebars.Clear();
		}
		else
		{
			AvailableLongRebars = new ObservableCollection<RebarDiameterOption>();
		}
		if (AvailableStirrupRebars != null)
		{
			AvailableStirrupRebars.Clear();
		}
		else
		{
			AvailableStirrupRebars = new ObservableCollection<RebarDiameterOption>();
		}
		if (AvailableStirrupSupportSpacings != null)
		{
			AvailableStirrupSupportSpacings.Clear();
		}
		else
		{
			AvailableStirrupSupportSpacings = new ObservableCollection<StirrupSpacingChoice>();
		}
		if (AvailableStirrupSpacings == null)
		{
			AvailableStirrupSpacings = new ObservableCollection<StirrupSpacingChoice>();
		}
		else
		{
			AvailableStirrupSpacings.Clear();
		}
		int[] array = new int[10] { 10, 12, 14, 16, 18, 20, 22, 25, 28, 32 };
		int[] array2 = new int[4] { 6, 8, 10, 12 };
		int[] array3 = new int[6] { 50, 60, 70, 80, 90, 100 };
		int[] array4 = new int[17]
		{
			50, 60, 70, 80, 90, 100, 120, 130, 140, 150,
			160, 170, 180, 190, 200, 250, 300
		};
		int[] array5 = array;
		foreach (int num in array5)
		{
			AvailableLongRebars.Add(new RebarDiameterOption
			{
				Diameter = num,
				IsSelected = QjSjSUPXp6l.AvailableLongRebars.Contains(num)
			});
		}
		array5 = array2;
		foreach (int num2 in array5)
		{
			AvailableStirrupRebars.Add(new RebarDiameterOption
			{
				Diameter = num2,
				IsSelected = QjSjSUPXp6l.AvailableStirrupRebars.Contains(num2)
			});
		}
		if (QjSjSUPXp6l.AvailableStirrupSupportSpacings == null || QjSjSUPXp6l.AvailableStirrupSupportSpacings.Count == 0)
		{
			QjSjSUPXp6l.AvailableStirrupSupportSpacings = new List<int> { 50, 60, 70, 80, 90, 100 };
		}
		array5 = array3;
		foreach (int num3 in array5)
		{
			AvailableStirrupSupportSpacings.Add(new StirrupSpacingChoice
			{
				Spacing = num3,
				IsSelected = QjSjSUPXp6l.AvailableStirrupSupportSpacings.Contains(num3)
			});
		}
		if (QjSjSUPXp6l.AvailableStirrupSpacings == null || QjSjSUPXp6l.AvailableStirrupSpacings.Count == 0)
		{
			QjSjSUPXp6l.AvailableStirrupSpacings = new List<int>
			{
				50, 60, 70, 80, 90, 100, 120, 130, 140, 150,
				160, 170, 180, 190, 200
			};
		}
		array5 = array4;
		foreach (int num4 in array5)
		{
			AvailableStirrupSpacings.Add(new StirrupSpacingChoice
			{
				Spacing = num4,
				IsSelected = QjSjSUPXp6l.AvailableStirrupSpacings.Contains(num4)
			});
		}
		OnPropertyChanged("AvailableLongRebars");
		OnPropertyChanged("AvailableStirrupRebars");
		OnPropertyChanged("AvailableStirrupSupportSpacings");
		OnPropertyChanged("AvailableStirrupSpacings");
		OnPropertyChanged("IsSeismicDetailing");
		OnPropertyChanged("StirrupSpacingSupport");
		OnPropertyChanged("EqualSupportReinforcement");
		OnPropertyChanged("PreferTwoLayers");
		OnPropertyChanged("MaxDiameterDiffInLayer");
		OnPropertyChanged("MaxDiameterDiffBetweenLayers");
		OnPropertyChanged("AllowBiggerAddRebar");
		OnPropertyChanged("NotAllowBiggerAddRebar");
		OnPropertyChanged("AutoCheckCrack");
		OnPropertyChanged("FillL1BeforeL2");
		OnPropertyChanged("StirrupRsw");
		OnPropertyChanged("StirrupGradeDisplay");
		OnPropertyChanged("StatusMessage");
	}

	private void JgfjypMYRTe()
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(BeamRebarConfig));
		using StreamWriter textWriter = new StreamWriter(obmjSH8RwY4, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		xmlSerializer.Serialize(textWriter, QjSjSUPXp6l);
	}

	private void xqgjytTFL5C(object object_1)
	{
		try
		{
			QjSjSUPXp6l.LongitudinalRules.Clear();
			foreach (LongitudinalRebarRule longitudinalRule in LongitudinalRules)
			{
				if (longitudinalRule != null && longitudinalRule.MaxB > 0.0)
				{
					QjSjSUPXp6l.LongitudinalRules.Add(longitudinalRule);
				}
			}
			QjSjSUPXp6l.StirrupRules.Clear();
			foreach (StirrupRebarRule stirrupRule in StirrupRules)
			{
				if (stirrupRule != null && stirrupRule.MaxB > 0.0)
				{
					QjSjSUPXp6l.StirrupRules.Add(stirrupRule);
				}
			}
			QjSjSUPXp6l.AvailableLongRebars = (from x in AvailableLongRebars
				where x.IsSelected
				select x.Diameter).ToList();
			QjSjSUPXp6l.AvailableStirrupRebars = (from x in AvailableStirrupRebars
				where x.IsSelected
				select x.Diameter).ToList();
			QjSjSUPXp6l.AvailableStirrupSupportSpacings = (from x in AvailableStirrupSupportSpacings
				where x.IsSelected
				select x.Spacing).ToList();
			QjSjSUPXp6l.AvailableStirrupSpacings = (from x in AvailableStirrupSpacings
				where x.IsSelected
				select x.Spacing).ToList();
			QjSjSUPXp6l.HasMigratedSmallSpacings = true;
			JgfjypMYRTe();
			StatusMessage = $"Da luu cau hinh thanh cong ({QjSjSUPXp6l.LongitudinalRules.Count} quy tac doc, {QjSjSUPXp6l.StirrupRules.Count} quy tac dai).";
			CloseAction?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi khi luu cau hinh: " + ex.Message;
		}
	}

	private void oOfjyz9fuVJ(object object_1)
	{
		QjSjSUPXp6l = M3cjSs89Ujv();
		StatusMessage = "Da khoi phuc cau hinh mac dinh.";
		pHajydtMgXf();
	}

	public BeamRebarConfig sPTjSV0FQX7()
	{
		return QjSjSUPXp6l;
	}

	public void yURjSngouoR(IEnumerable<int>? ienumerable_0, IEnumerable<int>? ienumerable_1, IEnumerable<int>? ienumerable_2)
	{
		if (QjSjSUPXp6l == null)
		{
			QjSjSUPXp6l = M3cjSs89Ujv();
		}
		if (ienumerable_0 != null)
		{
			List<int> list = (from d in ienumerable_0.Where((int d) => d > 0).Distinct()
				orderby d
				select d).ToList();
			if (list.Count > 0)
			{
				QjSjSUPXp6l.AvailableLongRebars = list;
			}
		}
		if (ienumerable_1 != null)
		{
			List<int> list2 = (from d in ienumerable_1.Where((int d) => d > 0).Distinct()
				orderby d
				select d).ToList();
			if (list2.Count > 0)
			{
				QjSjSUPXp6l.AvailableStirrupRebars = list2;
			}
		}
		if (ienumerable_2 != null)
		{
			List<int> list3 = (from s in ienumerable_2.Where((int s) => s > 0).Distinct()
				orderby s
				select s).ToList();
			if (list3.Count > 0)
			{
				QjSjSUPXp6l.AvailableStirrupSpacings = list3;
				List<int> list4 = list3.Where((int s) => s <= 150).ToList();
				if (list4.Count > 0)
				{
					QjSjSUPXp6l.AvailableStirrupSupportSpacings = list4;
				}
			}
		}
		QjSjSUPXp6l.HasMigratedSmallSpacings = true;
		try
		{
			JgfjypMYRTe();
		}
		catch (Exception)
		{
		}
		pHajydtMgXf();
	}

	public static BeamRebarConfig M3cjSs89Ujv()
	{
		return new BeamRebarConfig
		{
			LongitudinalRules = new List<LongitudinalRebarRule>
			{
				new LongitudinalRebarRule("< 150", 0.0, 149.9, "1", 0, 1, 1, "Dầm cực hẹp, 1 cây/lớp"),
				new LongitudinalRebarRule("150 ~ 190", 150.0, 190.0, "2", 0, 2, 0, "Lớp 1 tối đa 2 cây góc"),
				new LongitudinalRebarRule("200 ~ 290", 200.0, 290.0, "2, 3", 1, 2, 0, "Lớp 1 tối đa 3 cây, Lớp 2 2 cây"),
				new LongitudinalRebarRule("300 ~ 390", 300.0, 390.0, "2, 3", 1, 3, 0, "CS 2 hoặc 3 cây, L1 1 cây kẹp giữa"),
				new LongitudinalRebarRule("400 ~ 490", 400.0, 490.0, "3, 4", 2, 4, 0, "CS 3 hoặc 4 cây, L1 2 cây kẹp giữa"),
				new LongitudinalRebarRule("500 ~ 590", 500.0, 590.0, "4, 5", 3, 5, 0, "CS 4 hoặc 5 cây, L1 3 cây kẹp giữa"),
				new LongitudinalRebarRule("600 ~ 690", 600.0, 690.0, "4, 6", 4, 6, 0, "CS 4 hoặc 6 cây, L1 4 cây kẹp giữa"),
				new LongitudinalRebarRule("700 ~ 790", 700.0, 790.0, "4, 7", 4, 7, 0, "CS 4 hoặc 7 cây, L1 4 cây kẹp giữa"),
				new LongitudinalRebarRule("800 ~ 890", 800.0, 890.0, "4, 7", 4, 7, 0, "CS 4 hoặc 7 cây, L1 4 cây kẹp giữa"),
				new LongitudinalRebarRule("900 ~ 990", 900.0, 990.0, "6, 9", 4, 8, 0, "Dầm chuyển bản lớn"),
				new LongitudinalRebarRule("≥ 1000", 1000.0, 5000.0, "6, 9", 5, 8, 0, "Dầm đặc biệt rộng (b ≥ 1000mm)")
			},
			StirrupRules = new List<StirrupRebarRule>
			{
				new StirrupRebarRule("< 150", 0.0, 149.9, "2", "d6", "100", "150, 200", "Đai 2 nhánh d6"),
				new StirrupRebarRule("150 ~ 190", 150.0, 190.0, "2", "d6, d8", "100, 120", "150, 200", "Đai 2 nhánh d6/d8"),
				new StirrupRebarRule("200 ~ 290", 200.0, 290.0, "2", "d6, d8", "100, 120, 150", "150, 200", "Đai 2 nhánh d6/d8"),
				new StirrupRebarRule("300 ~ 390", 300.0, 390.0, "2, 4", "d8, d10", "100, 150", "150, 200", "Thử 2 nhánh -> 4 nhánh khi V lớn"),
				new StirrupRebarRule("400 ~ 490", 400.0, 490.0, "2, 4", "d8, d10", "100, 150", "150, 200", "Thử 2 nhánh -> 4 nhánh khi V lớn"),
				new StirrupRebarRule("500 ~ 590", 500.0, 590.0, "4", "d8, d10", "100, 150", "150, 200", "Đai 4 nhánh (2 đai lồng)"),
				new StirrupRebarRule("600 ~ 690", 600.0, 690.0, "4", "d10, d12", "100, 150", "150, 200", "Đai 4 nhánh d10/d12"),
				new StirrupRebarRule("700 ~ 790", 700.0, 790.0, "4, 6", "d10, d12", "100, 150", "150, 200", "Đai 4 đến 6 nhánh"),
				new StirrupRebarRule("800 ~ 890", 800.0, 890.0, "4, 6", "d10, d12", "100, 150", "150, 200", "Đai 4 đến 6 nhánh"),
				new StirrupRebarRule("900 ~ 990", 900.0, 990.0, "6", "d10, d12", "100, 150", "150, 200", "Đai 6 nhánh d10/d12"),
				new StirrupRebarRule("≥ 1000", 1000.0, 5000.0, "6", "d10, d12", "100, 150", "150, 200", "Bắt buộc 6 nhánh đai theo TCVN")
			}
		};
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool sseXlT65rEKihWe3BbBB()
	{
		return uWphFe656u096Z2b5LWF == null;
	}
}
