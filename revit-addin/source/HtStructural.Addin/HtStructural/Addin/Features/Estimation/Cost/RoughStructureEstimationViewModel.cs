using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Estimation.VanKhuOn;
using Microsoft.Win32;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Estimation.Quantity;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Estimation.Cost;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RoughStructureEstimationViewModel : INotifyPropertyChanged
{
	private readonly UIApplication AxgUCykm1Zs;

	private readonly Document HAyUCS564U6;

	private readonly RoughStructureEstimationHandler Sk9UCWiGpL8;

	private readonly ExternalEvent BbwUC8iVEU6;

	private string YdsUC5fRQf8 = "DefaultProject";

	private string qN0UCuTfq4y = "Sẵn sàng";

	private WbsNode? N4FUC1E4EAe;

	private bool RiWUC79KKfe;

	private string gysUCOPUP9f = string.Empty;

	private string Lt0UCqp7M5U = "All";

	private string zL0UCgkUQwI = "None";

	private int yJnUCaSt8BF;

	private double iwiUCKkjIsH;

	private double V5YUCE5PfwN;

	private double YtyUC49iEXV;

	private double sMjUCo0jpAQ = 6.5;

	private double w3vUCkYusq2 = 5.5;

	private double HEnUCADyH6I = 10.0;

	[CompilerGenerated]
	private readonly ObservableCollection<WbsNode> LttUCFPh0RJ = new ObservableCollection<WbsNode>();

	[CompilerGenerated]
	private readonly ObservableCollection<CostEstimationElement> GCBUCYkyNMW = new ObservableCollection<CostEstimationElement>();

	[CompilerGenerated]
	private readonly ObservableCollection<CostEstimationElement> Vx7UCdG233U = new ObservableCollection<CostEstimationElement>();

	[CompilerGenerated]
	private readonly ObservableCollection<CostWorkItem> PNlUCpBf7aW = new ObservableCollection<CostWorkItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LevelCostSummary> rwYUCt7XkLK = new ObservableCollection<LevelCostSummary>();

	[CompilerGenerated]
	private readonly ICommand G6ZUCzT9DSq;

	[CompilerGenerated]
	private readonly ICommand bgNUiVIVgAs;

	[CompilerGenerated]
	private readonly ICommand UEwUinxNaEI;

	[CompilerGenerated]
	private readonly ICommand rhZUisbpACX;

	[CompilerGenerated]
	private readonly ICommand g6HUiHAVFJ0;

	[CompilerGenerated]
	private readonly ICommand tKVUiUlgSBC;

	[CompilerGenerated]
	private readonly ICommand YoVUiL9iqLf;

	[CompilerGenerated]
	private readonly ICommand jObUiCwu4fj;

	[CompilerGenerated]
	private readonly ICommand E6dUiit4NF1;

	[CompilerGenerated]
	private readonly ICommand z0eUiernEAn;

	[CompilerGenerated]
	private readonly List<CostCategoryOption> TcTUilH10vy = new List<CostCategoryOption>
	{
		new CostCategoryOption
		{
			Category = "Foundation",
			DisplayName = "Móng"
		},
		new CostCategoryOption
		{
			Category = "Column",
			DisplayName = "Cột BT"
		},
		new CostCategoryOption
		{
			Category = "Beam",
			DisplayName = "Dầm BT"
		},
		new CostCategoryOption
		{
			Category = "Floor",
			DisplayName = "Sàn BT"
		},
		new CostCategoryOption
		{
			Category = "Wall",
			DisplayName = "Vách"
		},
		new CostCategoryOption
		{
			Category = "BrickWall",
			DisplayName = "Tường Gạch"
		},
		new CostCategoryOption
		{
			Category = "StoneMasonry",
			DisplayName = "Đá Hộc"
		},
		new CostCategoryOption
		{
			Category = "Excavation",
			DisplayName = "Đào đất"
		},
		new CostCategoryOption
		{
			Category = "SteelColumn",
			DisplayName = "Cột Thép"
		},
		new CostCategoryOption
		{
			Category = "SteelBeam",
			DisplayName = "Dầm Thép"
		},
		new CostCategoryOption
		{
			Category = "Staircase",
			DisplayName = "Cầu thang"
		},
		new CostCategoryOption
		{
			Category = "Lintel",
			DisplayName = "Lanh tô"
		},
		new CostCategoryOption
		{
			Category = "StiffenerColumn",
			DisplayName = "Bổ trụ"
		},
		new CostCategoryOption
		{
			Category = "LeanConcrete",
			DisplayName = "Bê tông lót"
		},
		new CostCategoryOption
		{
			Category = "Rebar",
			DisplayName = "Cốt thép"
		},
		new CostCategoryOption
		{
			Category = "Formwork",
			DisplayName = "Ván khuôn"
		},
		new CostCategoryOption
		{
			Category = "Other",
			DisplayName = "Cấu kiện khác"
		}
	};

	internal static object zboinowTLuHQji0lqPKk;

	public ObservableCollection<WbsNode> WbsNodes
	{
		[CompilerGenerated]
		get
		{
			return LttUCFPh0RJ;
		}
	}

	public ObservableCollection<CostEstimationElement> AllElements
	{
		[CompilerGenerated]
		get
		{
			return GCBUCYkyNMW;
		}
	}

	public ObservableCollection<CostEstimationElement> FilteredElements
	{
		[CompilerGenerated]
		get
		{
			return Vx7UCdG233U;
		}
	}

	public ObservableCollection<CostWorkItem> Prices
	{
		[CompilerGenerated]
		get
		{
			return PNlUCpBf7aW;
		}
	}

	public ObservableCollection<LevelCostSummary> Summaries
	{
		[CompilerGenerated]
		get
		{
			return rwYUCt7XkLK;
		}
	}

	public ICommand ScanCommand
	{
		[CompilerGenerated]
		get
		{
			return G6ZUCzT9DSq;
		}
	}

	public ICommand AutoAssignCodesCommand
	{
		[CompilerGenerated]
		get
		{
			return bgNUiVIVgAs;
		}
	}

	public ICommand SavePricesCommand
	{
		[CompilerGenerated]
		get
		{
			return UEwUinxNaEI;
		}
	}

	public ICommand ImportPricesExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return rhZUisbpACX;
		}
	}

	public ICommand ImportDinhMucExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return g6HUiHAVFJ0;
		}
	}

	public ICommand SavePricesTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return tKVUiUlgSBC;
		}
	}

	public ICommand LoadPricesTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return YoVUiL9iqLf;
		}
	}

	public ICommand ExportExcelReportCommand
	{
		[CompilerGenerated]
		get
		{
			return jObUiCwu4fj;
		}
	}

	public ICommand AddPriceCodeCommand
	{
		[CompilerGenerated]
		get
		{
			return E6dUiit4NF1;
		}
	}

	public ICommand OpenSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return z0eUiernEAn;
		}
	}

	public string ProjectName
	{
		get
		{
			return YdsUC5fRQf8;
		}
		set
		{
			jn9UCRPOCUs(ref YdsUC5fRQf8, value, "ProjectName");
		}
	}

	public string StatusText
	{
		get
		{
			return qN0UCuTfq4y;
		}
		set
		{
			jn9UCRPOCUs(ref qN0UCuTfq4y, value, "StatusText");
		}
	}

	public WbsNode? SelectedWbsNode
	{
		get
		{
			return N4FUC1E4EAe;
		}
		set
		{
			if (!RiWUC79KKfe && jn9UCRPOCUs(ref N4FUC1E4EAe, value, "SelectedWbsNode"))
			{
				ol4UCsyC3Xc();
			}
		}
	}

	public string SearchText
	{
		get
		{
			return gysUCOPUP9f;
		}
		set
		{
			if (jn9UCRPOCUs(ref gysUCOPUP9f, value, "SearchText"))
			{
				ol4UCsyC3Xc();
			}
		}
	}

	public string SelectedCategoryFilter
	{
		get
		{
			return Lt0UCqp7M5U;
		}
		set
		{
			if (jn9UCRPOCUs(ref Lt0UCqp7M5U, value, "SelectedCategoryFilter"))
			{
				ol4UCsyC3Xc();
			}
		}
	}

	public string SelectedGroupOption
	{
		get
		{
			return zL0UCgkUQwI;
		}
		set
		{
			if (jn9UCRPOCUs(ref zL0UCgkUQwI, value, "SelectedGroupOption"))
			{
				jPXUCHsZt3B();
			}
		}
	}

	public int FilteredCount
	{
		get
		{
			return yJnUCaSt8BF;
		}
		set
		{
			jn9UCRPOCUs(ref yJnUCaSt8BF, value, "FilteredCount");
		}
	}

	public double FilteredConcreteVolume
	{
		get
		{
			return iwiUCKkjIsH;
		}
		set
		{
			jn9UCRPOCUs(ref iwiUCKkjIsH, value, "FilteredConcreteVolume");
		}
	}

	public double FilteredFormworkArea
	{
		get
		{
			return V5YUCE5PfwN;
		}
		set
		{
			jn9UCRPOCUs(ref V5YUCE5PfwN, value, "FilteredFormworkArea");
		}
	}

	public double FilteredRebarWeight
	{
		get
		{
			return YtyUC49iEXV;
		}
		set
		{
			jn9UCRPOCUs(ref YtyUC49iEXV, value, "FilteredRebarWeight");
		}
	}

	public double ChiPhiChungPercent
	{
		get
		{
			return sMjUCo0jpAQ;
		}
		set
		{
			if (jn9UCRPOCUs(ref sMjUCo0jpAQ, value, "ChiPhiChungPercent"))
			{
				cLoULF4qvlE();
			}
		}
	}

	public double TnctttPercent
	{
		get
		{
			return w3vUCkYusq2;
		}
		set
		{
			if (jn9UCRPOCUs(ref w3vUCkYusq2, value, "TnctttPercent"))
			{
				cLoULF4qvlE();
			}
		}
	}

	public double VatPercent
	{
		get
		{
			return HEnUCADyH6I;
		}
		set
		{
			if (jn9UCRPOCUs(ref HEnUCADyH6I, value, "VatPercent"))
			{
				cLoULF4qvlE();
			}
		}
	}

	public double TotalDirectCost => Summaries.Sum((LevelCostSummary s) => s.TotalCost);

	public double ChiPhiChungCost => TotalDirectCost * (ChiPhiChungPercent / 100.0);

	public double TnctttCost => (TotalDirectCost + ChiPhiChungCost) * (TnctttPercent / 100.0);

	public double ConstructionCostBeforeVat => TotalDirectCost + ChiPhiChungCost + TnctttCost;

	public double VatCost => ConstructionCostBeforeVat * (VatPercent / 100.0);

	public double TotalEstimatedCost => ConstructionCostBeforeVat + VatCost;

	public double TotalConcreteCost => Summaries.Sum((LevelCostSummary s) => s.ConcreteCost);

	public double TotalFormworkCost => Summaries.Sum((LevelCostSummary s) => s.FormworkCost);

	public double TotalRebarCost => Summaries.Sum((LevelCostSummary s) => s.RebarCost);

	public double ConcretePercentage
	{
		get
		{
			if (!(TotalDirectCost <= 0.0))
			{
				return TotalConcreteCost / TotalDirectCost * 100.0;
			}
			return 0.0;
		}
	}

	public double FormworkPercentage
	{
		get
		{
			if (!(TotalDirectCost <= 0.0))
			{
				return TotalFormworkCost / TotalDirectCost * 100.0;
			}
			return 0.0;
		}
	}

	public double RebarPercentage
	{
		get
		{
			if (!(TotalDirectCost <= 0.0))
			{
				return TotalRebarCost / TotalDirectCost * 100.0;
			}
			return 0.0;
		}
	}

	public GridLength ConcreteGridWidth
	{
		get
		{
			if (!(TotalDirectCost <= 0.0))
			{
				return new GridLength(TotalConcreteCost);
			}
			return new GridLength(1.0, GridUnitType.Star);
		}
	}

	public GridLength FormworkGridWidth
	{
		get
		{
			if (!(TotalDirectCost <= 0.0))
			{
				return new GridLength(TotalFormworkCost);
			}
			return new GridLength(1.0, GridUnitType.Star);
		}
	}

	public GridLength RebarGridWidth
	{
		get
		{
			if (!(TotalDirectCost <= 0.0))
			{
				return new GridLength(TotalRebarCost);
			}
			return new GridLength(1.0, GridUnitType.Star);
		}
	}

	public List<CostCategoryOption> CategoriesList
	{
		[CompilerGenerated]
		get
		{
			return TcTUilH10vy;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public void cLoULF4qvlE()
	{
		GsNUCbECX4w("TotalDirectCost");
		GsNUCbECX4w("ChiPhiChungCost");
		GsNUCbECX4w("TnctttCost");
		GsNUCbECX4w("ConstructionCostBeforeVat");
		GsNUCbECX4w("VatCost");
		GsNUCbECX4w("TotalEstimatedCost");
		GsNUCbECX4w("TotalConcreteCost");
		GsNUCbECX4w("TotalFormworkCost");
		GsNUCbECX4w("TotalRebarCost");
		GsNUCbECX4w("ConcretePercentage");
		GsNUCbECX4w("FormworkPercentage");
		GsNUCbECX4w("RebarPercentage");
		GsNUCbECX4w("ConcreteGridWidth");
		GsNUCbECX4w("FormworkGridWidth");
		GsNUCbECX4w("RebarGridWidth");
	}

	public RoughStructureEstimationViewModel(UIApplication uiapplication_1, RoughStructureEstimationHandler roughStructureEstimationHandler_1, ExternalEvent externalEvent_1)
	{
		AxgUCykm1Zs = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		Sk9UCWiGpL8 = roughStructureEstimationHandler_1 ?? throw new ArgumentNullException("handler");
		BbwUC8iVEU6 = externalEvent_1 ?? throw new ArgumentNullException("externalEvent");
		HAyUCS564U6 = AxgUCykm1Zs.ActiveUIDocument.Document;
		YdsUC5fRQf8 = HAyUCS564U6.Title ?? "DefaultProject";
		CostEstimationDatabase.VtMsl9iGvn1(YdsUC5fRQf8);
		G6ZUCzT9DSq = new BeamRelayCommand((object object_1) =>
		{
			KdcUCCGwaV4();
		});
		bgNUiVIVgAs = new BeamRelayCommand((object object_1) =>
		{
			EZLUClNHfte();
		});
		UEwUinxNaEI = new BeamRelayCommand((object object_1) =>
		{
			crsUCx025rt();
		});
		rhZUisbpACX = new BeamRelayCommand((object object_1) =>
		{
			KKuUC3saGJi();
		});
		g6HUiHAVFJ0 = new BeamRelayCommand((object object_1) =>
		{
			ORAUCTf2KuJ();
		});
		tKVUiUlgSBC = new BeamRelayCommand((object object_1) =>
		{
			GjCUCNnwgg3();
		});
		YoVUiL9iqLf = new BeamRelayCommand((object object_1) =>
		{
			MDYUCc48JD4();
		});
		jObUiCwu4fj = new BeamRelayCommand((object object_1) =>
		{
			TEWUCZw9MyK();
		});
		E6dUiit4NF1 = new BeamRelayCommand((object object_1) =>
		{
			WIRUCmQW67S();
		});
		z0eUiernEAn = new BeamRelayCommand((object object_1) =>
		{
			FdXUCjmVjHR();
		});
		sLNULYDa0st();
	}

	public void sLNULYDa0st()
	{
		try
		{
			StatusText = "Đang tải dữ liệu từ cơ sở dữ liệu...";
			List<CostWorkItem> list = CostEstimationDatabase.UbYsljRbEah(YdsUC5fRQf8);
			Prices.Clear();
			foreach (CostWorkItem item in list)
			{
				item.PropertyChanged += jMjULdNJuX5;
				Prices.Add(item);
			}
			List<CostEstimationElement> list2 = CostEstimationDatabase.vnBslc6SJY6(YdsUC5fRQf8);
			AllElements.Clear();
			foreach (CostEstimationElement item2 in list2)
			{
				item2.PropertyChanged += EtOULpqLY3K;
				AllElements.Add(item2);
			}
			dk0ULz8j1VX();
			ol4UCsyC3Xc();
			StatusText = $"Đã tải {AllElements.Count} cấu kiện và {Prices.Count} mã đơn giá.";
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khi tải dữ liệu: " + ex.Message;
		}
	}

	private void jMjULdNJuX5(object? sender, PropertyChangedEventArgs e)
	{
		if (sender is CostWorkItem yTrOrCnEWuXrhpqJ6lHY_)
		{
			CostEstimationDatabase.H4lslNKSTPT(YdsUC5fRQf8, yTrOrCnEWuXrhpqJ6lHY_);
			ABfUCL3ylMp();
		}
	}

	private void EtOULpqLY3K(object? sender, PropertyChangedEventArgs e)
	{
		if (!(sender is CostEstimationElement costEstimationElement))
		{
			return;
		}
		if (e.PropertyName == "Category")
		{
			costEstimationElement.PropertyChanged -= EtOULpqLY3K;
			try
			{
				(costEstimationElement.ConcreteCode, costEstimationElement.FormworkCode, costEstimationElement.RebarCode) = eNoUCMlktUo(costEstimationElement.Category);
				CostEstimationDatabase.O2ZslTSOOhd(YdsUC5fRQf8, AllElements.ToList());
				ABfUCL3ylMp();
				mNMUCnOCEdL();
				jPXUCHsZt3B();
				return;
			}
			finally
			{
				costEstimationElement.PropertyChanged += EtOULpqLY3K;
			}
		}
		if (e.PropertyName == "ConcreteCode" || e.PropertyName == "FormworkCode" || e.PropertyName == "RebarCode")
		{
			CostEstimationDatabase.O2ZslTSOOhd(YdsUC5fRQf8, AllElements.ToList());
			ABfUCL3ylMp();
		}
	}

	public void hmtULtYtmWZ(List<CostEstimationElement> list_1, string string_5)
	{
		if (list_1 == null || list_1.Count == 0)
		{
			return;
		}
		foreach (CostEstimationElement item in list_1)
		{
			item.PropertyChanged -= EtOULpqLY3K;
		}
		try
		{
			(string, string, string) tuple = eNoUCMlktUo(string_5);
			foreach (CostEstimationElement item2 in list_1)
			{
				item2.Category = string_5;
				(item2.ConcreteCode, item2.FormworkCode, item2.RebarCode) = tuple;
			}
			CostEstimationDatabase.O2ZslTSOOhd(YdsUC5fRQf8, AllElements.ToList());
			ABfUCL3ylMp();
			mNMUCnOCEdL();
			jPXUCHsZt3B();
			StatusText = $"Đã đổi phân loại của {list_1.Count} cấu kiện sang '{string_5}'.";
		}
		finally
		{
			foreach (CostEstimationElement item3 in list_1)
			{
				item3.PropertyChanged += EtOULpqLY3K;
			}
		}
	}

	private void dk0ULz8j1VX()
	{
		WbsNodes.Clear();
		if (AllElements.Count == 0)
		{
			return;
		}
		var list = (from e in AllElements
			group e by new { e.LevelId, e.LevelName, e.LevelElevation } into g
			orderby g.Key.LevelElevation
			select g).ToList();
		WbsNode wbsNode2 = new WbsNode
		{
			Name = "Du An: " + ProjectName,
			Id = "ROOT",
			IsLevelNode = true
		};
		foreach (var item in list)
		{
			WbsNode wbsNode3 = new WbsNode
			{
				Name = (string.IsNullOrEmpty(item.Key.LevelName) ? "Phần Ngầm" : item.Key.LevelName),
				Id = item.Key.LevelId,
				IsLevelNode = true,
				Elevation = item.Key.LevelElevation
			};
			foreach (IGrouping<string, CostEstimationElement> item2 in from e in item
				group e by e.Category into g
				orderby g.Key
				select g)
			{
				string name = item2.Key switch
				{
					"StiffenerColumn" => "Bổ trụ", 
					"Lintel" => "Lanh tô", 
					"LeanConcrete" => "Bê tông lót", 
					"Beam" => "Dầm", 
					"Formwork" => "Ván khuôn", 
					"BrickWall" => "Tường Gạch", 
					"Floor" => "Sàn", 
					"Staircase" => "Cầu thang", 
					"Other" => "Cấu kiện khác", 
					"SteelBeam" => "Dầm Thép", 
					"Column" => "Cột", 
					"Wall" => "Vách", 
					"Rebar" => "Cốt thép", 
					"StoneMasonry" => "Đá Hộc", 
					"Excavation" => "Đào đất", 
					"SteelStructure" => "Kết Cấu Thép", 
					"Foundation" => "Móng", 
					"SteelColumn" => "Cột Thép", 
					_ => item2.Key, 
				};
				wbsNode3.Children.Add(new WbsNode
				{
					Name = name,
					Id = item.Key.LevelId + "_" + item2.Key,
					IsLevelNode = false
				});
			}
			wbsNode2.Children.Add(wbsNode3);
		}
		WbsNodes.Add(wbsNode2);
	}

	private WbsNode? kJNUCVosb3Z(IEnumerable<WbsNode> ienumerable_0, string string_5)
	{
		foreach (WbsNode item in ienumerable_0)
		{
			if (!(item.Id == string_5))
			{
				WbsNode wbsNode2 = kJNUCVosb3Z(item.Children, string_5);
				if (wbsNode2 != null)
				{
					return wbsNode2;
				}
				continue;
			}
			return item;
		}
		return null;
	}

	private void mNMUCnOCEdL()
	{
		string text = SelectedWbsNode?.Id;
		RiWUC79KKfe = true;
		try
		{
			dk0ULz8j1VX();
			if (!string.IsNullOrEmpty(text))
			{
				WbsNode wbsNode2 = kJNUCVosb3Z(WbsNodes, text);
				if (wbsNode2 == null)
				{
					string[] array = text.Split('_');
					if (array.Length == 2)
					{
						WbsNode wbsNode3 = kJNUCVosb3Z(WbsNodes, array[0]);
						if (wbsNode3 != null)
						{
							wbsNode3.IsSelected = true;
							N4FUC1E4EAe = wbsNode3;
						}
					}
				}
				else
				{
					wbsNode2.IsSelected = true;
					N4FUC1E4EAe = wbsNode2;
				}
			}
		}
		finally
		{
			RiWUC79KKfe = false;
		}
		ol4UCsyC3Xc();
	}

	private void ol4UCsyC3Xc()
	{
		try
		{
			IEnumerable<CostEstimationElement> source = AllElements;
			if (SelectedWbsNode != null && SelectedWbsNode.Id != "ROOT")
			{
				if (!SelectedWbsNode.IsLevelNode)
				{
					string[] array = SelectedWbsNode.Id.Split('_');
					if (array.Length == 2)
					{
						string TfJZ8McytPr = array[0];
						string WZYZ89Ydc2P = array[1];
						source = source.Where((CostEstimationElement e) => e.LevelId == TfJZ8McytPr && e.Category == WZYZ89Ydc2P);
					}
				}
				else
				{
					source = source.Where((CostEstimationElement costEstimationElement_0) => costEstimationElement_0.LevelId == SelectedWbsNode.Id);
				}
			}
			if (!string.IsNullOrEmpty(SelectedCategoryFilter) && SelectedCategoryFilter != "All")
			{
				source = source.Where((CostEstimationElement costEstimationElement_0) => string.Equals(costEstimationElement_0.Category, SelectedCategoryFilter, StringComparison.OrdinalIgnoreCase));
			}
			if (!string.IsNullOrEmpty(SearchText))
			{
				string effZ8mWP0gA = SearchText.Trim().ToLower();
				source = source.Where((CostEstimationElement e) => e.ElementId.ToString().Contains(effZ8mWP0gA) || (!string.IsNullOrEmpty(e.Mark) && e.Mark.ToLower().Contains(effZ8mWP0gA)));
			}
			NaturalStringComparer comparer = new NaturalStringComparer();
			List<CostEstimationElement> list = source.OrderBy((CostEstimationElement e) => e.Mark ?? string.Empty, comparer).ThenBy((CostEstimationElement e) => e.ElementId).ToList();
			FilteredElements.Clear();
			foreach (CostEstimationElement item in list)
			{
				FilteredElements.Add(item);
			}
			FilteredCount = FilteredElements.Count;
			FilteredConcreteVolume = FilteredElements.Sum((CostEstimationElement e) => e.ConcreteVolume);
			FilteredFormworkArea = FilteredElements.Sum((CostEstimationElement e) => e.FormworkArea);
			FilteredRebarWeight = FilteredElements.Sum((CostEstimationElement e) => e.RebarWeight);
			jPXUCHsZt3B();
			ABfUCL3ylMp();
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khi lọc dữ liệu: " + ex.Message;
		}
	}

	private void jPXUCHsZt3B()
	{
		try
		{
			ICollectionView defaultView = CollectionViewSource.GetDefaultView(FilteredElements);
			if (defaultView == null)
			{
				return;
			}
			defaultView.GroupDescriptions.Clear();
			if (!(SelectedGroupOption == "Category"))
			{
				if (SelectedGroupOption == "Level")
				{
					defaultView.GroupDescriptions.Add((GroupDescription)(object)new PropertyGroupDescription("LevelName"));
				}
			}
			else
			{
				defaultView.GroupDescriptions.Add((GroupDescription)(object)new PropertyGroupDescription("CategoryVietnamese"));
			}
			defaultView.Refresh();
		}
		catch (Exception ex)
		{
			StatusText = "Lỗi khi phân nhóm: " + ex.Message;
		}
	}

	public static (string, string, string) qXxUCUxYydv(string string_5, string string_6)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		if (string_5 != null)
		{
			switch (string_5.Length)
			{
			case 10:
				if (string_5 == "Foundation")
				{
					text = "AF.61110";
					text2 = "AF.61111";
					text3 = "AF.61112";
				}
				break;
			case 15:
				if (string_5 == "StiffenerColumn")
				{
					text = "AF.61710";
					text2 = "AF.61711";
					text3 = "AF.61712";
				}
				break;
			case 6:
			{
				char c = string_5[0];
				if (c == 'C')
				{
					if (string_5 == "Column")
					{
						text = "AF.61210";
						text2 = "AF.61211";
						text3 = "AF.61212";
					}
				}
				else if (c == 'L' && string_5 == "Lintel")
				{
					text = "AF.61610";
					text2 = "AF.61611";
					text3 = "AF.61612";
				}
				break;
			}
			case 4:
			{
				char c = string_5[0];
				if (c == 'B')
				{
					if (string_5 == "Beam")
					{
						text = "AF.61310";
						text2 = "AF.61311";
						text3 = "AF.61312";
					}
				}
				else if (c == 'W' && string_5 == "Wall")
				{
					text = "AF.61220";
					text2 = "AF.61221";
					text3 = "AF.61222";
				}
				break;
			}
			case 5:
			{
				char c = string_5[0];
				if (c == 'F')
				{
					if (string_5 == "Floor")
					{
						text = "AF.61410";
						text2 = "AF.61411";
						text3 = "AF.61412";
					}
				}
				else if (c == 'O' && string_5 == "Other")
				{
					text = "AF.61810";
					text2 = "AF.61811";
					text3 = "AF.61812";
				}
				break;
			}
			case 9:
				if (string_5 == "Staircase")
				{
					text = "AF.61510";
					text2 = "AF.61511";
					text3 = "AF.61512";
				}
				break;
			}
		}
		if (!string.IsNullOrEmpty(string_6))
		{
			if (!string_6.StartsWith("AF.61") || string_6.Length != 8)
			{
				return ((!string.IsNullOrEmpty(text)) ? text : string_6, (!string.IsNullOrEmpty(text2)) ? text2 : string_6, (!string.IsNullOrEmpty(text3)) ? text3 : string_6);
			}
			string text4 = string_6.Substring(0, 7);
			return (text4 + "0", text4 + "1", text4 + "2");
		}
		return (text, text2, text3);
	}

	private void ABfUCL3ylMp()
	{
		Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		foreach (CostEstimationElement filteredElement in FilteredElements)
		{
			if (!string.IsNullOrEmpty(filteredElement.ConcreteCode))
			{
				if (!dictionary.ContainsKey(filteredElement.ConcreteCode))
				{
					dictionary[filteredElement.ConcreteCode] = 0.0;
				}
				dictionary[filteredElement.ConcreteCode] += filteredElement.ConcreteVolume;
			}
			if (!string.IsNullOrEmpty(filteredElement.FormworkCode))
			{
				if (!dictionary.ContainsKey(filteredElement.FormworkCode))
				{
					dictionary[filteredElement.FormworkCode] = 0.0;
				}
				dictionary[filteredElement.FormworkCode] += filteredElement.FormworkArea;
			}
			if (string.IsNullOrEmpty(filteredElement.RebarCode))
			{
				continue;
			}
			if (filteredElement.Category == "SteelColumn" || filteredElement.Category == "SteelBeam" || filteredElement.Category == "SteelStructure")
			{
				if (!dictionary.ContainsKey(filteredElement.RebarCode))
				{
					dictionary[filteredElement.RebarCode] = 0.0;
				}
				dictionary[filteredElement.RebarCode] += filteredElement.RebarWeight;
				continue;
			}
			(string, string, string) tuple = qXxUCUxYydv(filteredElement.Category, filteredElement.RebarCode);
			if (!(filteredElement.RebarWeightD10 <= 0.0) && !string.IsNullOrEmpty(tuple.Item1))
			{
				if (!dictionary.ContainsKey(tuple.Item1))
				{
					dictionary[tuple.Item1] = 0.0;
				}
				dictionary[tuple.Item1] += filteredElement.RebarWeightD10;
			}
			if (filteredElement.RebarWeightD18 > 0.0 && !string.IsNullOrEmpty(tuple.Item2))
			{
				if (!dictionary.ContainsKey(tuple.Item2))
				{
					dictionary[tuple.Item2] = 0.0;
				}
				dictionary[tuple.Item2] += filteredElement.RebarWeightD18;
			}
			if (filteredElement.RebarWeightD18Plus > 0.0 && !string.IsNullOrEmpty(tuple.Item3))
			{
				if (!dictionary.ContainsKey(tuple.Item3))
				{
					dictionary[tuple.Item3] = 0.0;
				}
				dictionary[tuple.Item3] += filteredElement.RebarWeightD18Plus;
			}
		}
		foreach (CostWorkItem price in Prices)
		{
			if (!dictionary.TryGetValue(price.WorkCode, out var value))
			{
				price.TotalVolume = 0.0;
			}
			else
			{
				price.TotalVolume = value;
			}
		}
		Summaries.Clear();
		IOrderedEnumerable<IGrouping<string, CostEstimationElement>> orderedEnumerable = from e in FilteredElements
			group e by e.LevelName into g
			orderby g.FirstOrDefault()?.LevelElevation ?? 0.0
			select g;
		double num = 0.0;
		List<LevelCostSummary> list = new List<LevelCostSummary>();
		foreach (IGrouping<string, CostEstimationElement> item in orderedEnumerable)
		{
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			foreach (CostEstimationElement Wy0Z8TeK6fG in item)
			{
				if (!string.IsNullOrEmpty(Wy0Z8TeK6fG.ConcreteCode))
				{
					CostWorkItem costWorkItem2 = Prices.FirstOrDefault((CostWorkItem p) => p.WorkCode == Wy0Z8TeK6fG.ConcreteCode);
					if (costWorkItem2 != null)
					{
						num2 += Wy0Z8TeK6fG.ConcreteVolume * costWorkItem2.TotalPrice;
					}
				}
				if (!string.IsNullOrEmpty(Wy0Z8TeK6fG.FormworkCode))
				{
					CostWorkItem costWorkItem3 = Prices.FirstOrDefault((CostWorkItem p) => p.WorkCode == Wy0Z8TeK6fG.FormworkCode);
					if (costWorkItem3 != null)
					{
						num3 += Wy0Z8TeK6fG.FormworkArea * costWorkItem3.TotalPrice;
					}
				}
				if (string.IsNullOrEmpty(Wy0Z8TeK6fG.RebarCode))
				{
					continue;
				}
				if (!(Wy0Z8TeK6fG.Category == "SteelColumn") && !(Wy0Z8TeK6fG.Category == "SteelBeam") && !(Wy0Z8TeK6fG.Category == "SteelStructure"))
				{
					(string, string, string) QypZ8RTOC5C = qXxUCUxYydv(Wy0Z8TeK6fG.Category, Wy0Z8TeK6fG.RebarCode);
					CostWorkItem costWorkItem4 = Prices.FirstOrDefault((CostWorkItem p) => p.WorkCode == QypZ8RTOC5C.Item1);
					if (costWorkItem4 != null)
					{
						num4 += Wy0Z8TeK6fG.RebarWeightD10 * costWorkItem4.TotalPrice;
					}
					CostWorkItem costWorkItem5 = Prices.FirstOrDefault((CostWorkItem p) => p.WorkCode == QypZ8RTOC5C.Item2);
					if (costWorkItem5 != null)
					{
						num4 += Wy0Z8TeK6fG.RebarWeightD18 * costWorkItem5.TotalPrice;
					}
					CostWorkItem costWorkItem6 = Prices.FirstOrDefault((CostWorkItem p) => p.WorkCode == QypZ8RTOC5C.Item3);
					if (costWorkItem6 != null)
					{
						num4 += Wy0Z8TeK6fG.RebarWeightD18Plus * costWorkItem6.TotalPrice;
					}
				}
				else
				{
					CostWorkItem costWorkItem7 = Prices.FirstOrDefault((CostWorkItem p) => p.WorkCode == Wy0Z8TeK6fG.RebarCode);
					if (costWorkItem7 != null)
					{
						num4 += Wy0Z8TeK6fG.RebarWeight * costWorkItem7.TotalPrice;
					}
				}
			}
			LevelCostSummary levelCostSummary = new LevelCostSummary
			{
				LevelName = (string.IsNullOrEmpty(item.Key) ? "Phần Ngầm" : item.Key),
				ConcreteCost = num2,
				FormworkCost = num3,
				RebarCost = num4
			};
			num += levelCostSummary.TotalCost;
			list.Add(levelCostSummary);
		}
		double num5 = ((list.Count <= 0) ? 0.0 : list.Max((LevelCostSummary x) => x.TotalCost));
		foreach (LevelCostSummary item2 in list)
		{
			if (!(num <= 0.0))
			{
				item2.Ratio = item2.TotalCost / num * 100.0;
			}
			if (num5 <= 0.0)
			{
				item2.CostHeight = 0.0;
			}
			else
			{
				item2.CostHeight = item2.TotalCost / num5 * 120.0;
				if (item2.CostHeight < 5.0 && item2.TotalCost > 0.0)
				{
					item2.CostHeight = 5.0;
				}
			}
			Summaries.Add(item2);
		}
		cLoULF4qvlE();
		try
		{
			ICollectionView defaultView = CollectionViewSource.GetDefaultView(Prices);
			if (defaultView != null)
			{
				defaultView.Filter = (object item) => item is CostWorkItem costWorkItem8 && costWorkItem8.TotalVolume > 0.0;
				defaultView.Refresh();
			}
		}
		catch (Exception ex)
		{
			StatusText = "Loi khi loc don gia: " + ex.Message;
		}
	}

	private void KdcUCCGwaV4()
	{
		StatusText = "Đang chạy External Event để đọc hình học Revit...";
		Sk9UCWiGpL8.H4Ecq0B10m((UIApplication uiapplication_1) =>
		{
			Document document = uiapplication_1.ActiveUIDocument.Document;
			Dictionary<string, CostFamilySetting> dictionary = CostEstimationDatabase.hItslPiQ4t1(YdsUC5fRQf8).ToDictionary((CostFamilySetting x) => x.FamilyName, (CostFamilySetting x) => x, StringComparer.OrdinalIgnoreCase);
			bool flag = string.Equals(CostEstimationDatabase.Gtdsl3Zs4c3(YdsUC5fRQf8, "AutoDetectSteelMaterial", "True"), "True", StringComparison.OrdinalIgnoreCase);
			List<string> source = (from k in CostEstimationDatabase.Gtdsl3Zs4c3(YdsUC5fRQf8, "SteelKeywords", "H-Shape,I-Section,L-Steel,Box Column,Dầm thép").Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
				select k.Trim() into k
				where !string.IsNullOrEmpty(k)
				select k).ToList();
			List<string> source2 = (from k in CostEstimationDatabase.Gtdsl3Zs4c3(YdsUC5fRQf8, "FloorToFoundationKeywords", "móng,foundation,mat,slab on grade").Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
				select k.Trim() into k
				where !string.IsNullOrEmpty(k)
				select k).ToList();
			List<string> source3 = (from k in CostEstimationDatabase.Gtdsl3Zs4c3(YdsUC5fRQf8, "FramingToFoundationKeywords", "giằng móng,dầm móng,grade beam,tie beam").Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
				select k.Trim() into k
				where !string.IsNullOrEmpty(k)
				select k).ToList();
			ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns,
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_Floors,
				BuiltInCategory.OST_StructuralFoundation,
				BuiltInCategory.OST_Walls,
				BuiltInCategory.OST_GenericModel,
				BuiltInCategory.OST_Stairs
			});
			IList<Element> list = new FilteredElementCollector(document).WherePasses(filter).WhereElementIsNotElementType().ToElements();
			List<CostEstimationElement> l8NZ8Dn0hcI = new List<CostEstimationElement>();
			Dictionary<int, CostEstimationElement> dictionary2 = new Dictionary<int, CostEstimationElement>();
			foreach (Element item in list)
			{
				if (item == null)
				{
					continue;
				}
				string SsTZ8hYbmup = item.Name ?? string.Empty;
				string HR5Z8wTWjn4 = string.Empty;
				if (!(item is FamilyInstance { Symbol: not null } familyInstance))
				{
					ElementId typeId = item.GetTypeId();
					if (typeId != ElementId.InvalidElementId)
					{
						Element element = document.GetElement(typeId);
						if (element != null)
						{
							HR5Z8wTWjn4 = element.Name ?? string.Empty;
						}
					}
				}
				else
				{
					HR5Z8wTWjn4 = familyInstance.Symbol.FamilyName ?? string.Empty;
				}
				string text = "Unknown";
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				CostFamilySetting value = null;
				if (!string.IsNullOrEmpty(HR5Z8wTWjn4) && dictionary.TryGetValue(HR5Z8wTWjn4, out value))
				{
					flag4 = true;
					if (value.TargetCategory == "Ignore")
					{
						flag2 = true;
					}
					else if (!(value.TargetCategory == "SteelColumn") && !(value.TargetCategory == "SteelBeam") && !(value.TargetCategory == "SteelStructure"))
					{
						if (!string.IsNullOrEmpty(value.TargetCategory))
						{
							text = value.TargetCategory;
						}
					}
					else
					{
						flag3 = true;
						if (!(value.TargetCategory == "SteelStructure"))
						{
							text = value.TargetCategory;
						}
						else
						{
							int num = item.Category?.Id.bqynAg4Pog4() ?? 0;
							text = ((num == -2001330 || num == -2000100) ? "SteelColumn" : "SteelBeam");
						}
					}
				}
				if (flag2)
				{
					continue;
				}
				int num2;
				string text2;
				if (!flag4 || text == "Unknown")
				{
					num2 = item.Category?.Id.bqynAg4Pog4() ?? 0;
					if (num2 > -2001300)
					{
						if (num2 == -2000120)
						{
							text2 = "Staircase";
						}
						else if (num2 == -2000100)
						{
							text2 = "Column";
						}
						else
						{
							if (num2 != -2000032)
							{
								goto IL_0aa6;
							}
							text2 = "Floor";
						}
					}
					else if (num2 == -2001330)
					{
						text2 = "Column";
					}
					else if (num2 == -2001320)
					{
						text2 = "Beam";
					}
					else
					{
						if (num2 != -2001300)
						{
							goto IL_0aa6;
						}
						text2 = "Foundation";
					}
					goto IL_0319;
				}
				goto IL_0398;
				IL_0aa6:
				text2 = "Unknown";
				goto IL_0319;
				IL_03c2:
				object obj;
				string levelName = (string)obj;
				Level? level;
				double levelElevation = level?.Elevation ?? (-9999.0);
				double concreteVolume = 0.0;
				double formworkArea = 0.0;
				double rebarWeight = 0.0;
				string dimensions = ElementDimensionHelper.xfqse9vYrgu(item);
				if (!flag3)
				{
					concreteVolume = ElementDimensionHelper.tgcseLGj8pb(item);
					formworkArea = FormworkCalculator.i4jssjO6SQM(document, item, 5.0).TotalArea;
				}
				else
				{
					rebarWeight = ElementDimensionHelper.tgcseLGj8pb(item) * 7850.0;
				}
				Parameter parameter = item.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				string mark = ((parameter != null && parameter.HasValue) ? parameter.AsString() : string.Empty);
				string text3 = string.Empty;
				string text4 = string.Empty;
				string text5 = string.Empty;
				if (flag4 && value != null)
				{
					text3 = value.ConcreteCode;
					text4 = value.FormworkCode;
					text5 = value.RebarCode;
				}
				(string, string, string) tuple = eNoUCMlktUo(text);
				if (string.IsNullOrEmpty(text3))
				{
					(text3, _, _) = tuple;
				}
				if (string.IsNullOrEmpty(text4))
				{
					text4 = tuple.Item2;
				}
				if (string.IsNullOrEmpty(text5))
				{
					text5 = tuple.Item3;
				}
				string levelId;
				CostEstimationElement costEstimationElement = new CostEstimationElement
				{
					ElementId = item.Id.bqynAg4Pog4(),
					FamilyName = HR5Z8wTWjn4,
					Category = text,
					Mark = mark,
					Dimensions = dimensions,
					ConcreteVolume = concreteVolume,
					FormworkArea = formworkArea,
					RebarWeight = rebarWeight,
					RebarWeightD10 = 0.0,
					RebarWeightD18 = 0.0,
					RebarWeightD18Plus = 0.0,
					LevelId = levelId,
					LevelName = levelName,
					LevelElevation = levelElevation,
					ConcreteCode = text3,
					FormworkCode = text4,
					RebarCode = text5
				};
				l8NZ8Dn0hcI.Add(costEstimationElement);
				dictionary2[costEstimationElement.ElementId] = costEstimationElement;
				continue;
				IL_0398:
				level = dyLUCe3Jg8I(item);
				object obj2;
				if (level == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = level.Id.bqynAg4Pog4().ToString();
					if (obj2 != null)
					{
						goto IL_03b0;
					}
				}
				obj2 = "0";
				goto IL_03b0;
				IL_03b0:
				levelId = (string)obj2;
				if (level == null)
				{
					obj = null;
				}
				else
				{
					obj = level.Name;
					if (obj != null)
					{
						goto IL_03c2;
					}
				}
				obj = "Phần Ngầm";
				goto IL_03c2;
				IL_0319:
				text = text2;
				if (num2 == -2000011 && item is Wall wall)
				{
					bool flag5 = wall.StructuralUsage != StructuralWallUsage.NonBearing;
					string text6 = SsTZ8hYbmup.ToLower();
					text = (((text6.Contains("vách") || text6.Contains("bê tông") || text6.Contains("concrete")) | flag5) ? "Wall" : "BrickWall");
				}
				if (text == "Unknown")
				{
					string text7 = SsTZ8hYbmup.ToLower();
					string text8 = HR5Z8wTWjn4.ToLower();
					if (!text7.Contains("thang") && !text8.Contains("thang") && !text7.Contains("stair") && !text8.Contains("stair"))
					{
						if (text7.Contains("sàn") || text8.Contains("sàn") || text7.Contains("slab") || text8.Contains("slab") || text7.Contains("floor") || text8.Contains("floor"))
						{
							text = "Floor";
						}
						else if (text7.Contains("lanh tô") || text8.Contains("lanh tô") || text7.Contains("lintel") || text8.Contains("lintel") || text7.Contains("lanhto") || text8.Contains("lanhto"))
						{
							text = "Lintel";
						}
						else if (!text7.Contains("bổ trụ") && !text8.Contains("bổ trụ") && !text7.Contains("stiffener") && !text8.Contains("stiffener") && !text7.Contains("botru") && !text8.Contains("botru"))
						{
							if (text7.Contains("lót") || text8.Contains("lót") || text7.Contains("lean") || text8.Contains("lean") || text7.Contains("lot") || text8.Contains("lot"))
							{
								text = "LeanConcrete";
							}
							else if (!text7.Contains("đá hộc") && !text8.Contains("đá hộc") && !text7.Contains("stone") && !text8.Contains("stone") && !text7.Contains("dahoc") && !text8.Contains("dahoc"))
							{
								if (text7.Contains("đào đất") || text8.Contains("đào đất") || text7.Contains("excavation") || text8.Contains("excavation") || text7.Contains("đào móng") || text8.Contains("đào móng") || text7.Contains("daodat") || text8.Contains("daodat"))
								{
									text = "Excavation";
								}
								else if (!text7.Contains("tường gạch") && !text8.Contains("tường gạch") && !text7.Contains("brick") && !text8.Contains("brick") && !text7.Contains("tuonggach") && !text8.Contains("tuonggach"))
								{
									if (text7.Contains("vách") || text8.Contains("vách") || text7.Contains("shear wall") || text8.Contains("shear wall") || text7.Contains("vach") || text8.Contains("vach"))
									{
										text = "Wall";
									}
								}
								else
								{
									text = "BrickWall";
								}
							}
							else
							{
								text = "StoneMasonry";
							}
						}
						else
						{
							text = "StiffenerColumn";
						}
					}
					else
					{
						text = "Staircase";
					}
				}
				if (text == "Unknown")
				{
					continue;
				}
				if (!flag3)
				{
					if (flag && item is FamilyInstance { Symbol: { Family: { StructuralMaterialType: StructuralMaterialType.Steel } } })
					{
						flag3 = true;
					}
					if (!flag3 && source.Any((string kw) => SsTZ8hYbmup.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0 || HR5Z8wTWjn4.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0))
					{
						flag3 = true;
					}
				}
				if (flag3)
				{
					text = ((text == "Column") ? "SteelColumn" : "SteelBeam");
				}
				else if (text == "Floor")
				{
					if (source2.Any((string kw) => SsTZ8hYbmup.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0))
					{
						text = "Foundation";
					}
				}
				else if (text == "Beam" && source3.Any((string kw) => SsTZ8hYbmup.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0))
				{
					text = "Foundation";
				}
				goto IL_0398;
			}
			foreach (Rebar item2 in new FilteredElementCollector(document).OfClass(typeof(Rebar)).WhereElementIsNotElementType().Cast<Rebar>()
				.ToList())
			{
				ElementId hostId = item2.GetHostId();
				if (hostId == ElementId.InvalidElementId)
				{
					continue;
				}
				int key = hostId.bqynAg4Pog4();
				if (!dictionary2.TryGetValue(key, out var value2))
				{
					continue;
				}
				Element element2 = document.GetElement(hostId);
				CostFamilySetting value3 = null;
				string text9;
				object obj3;
				object obj4;
				if (element2 != null)
				{
					text9 = string.Empty;
					if (!(element2 is FamilyInstance { Symbol: not null } familyInstance3))
					{
						if (element2 is Floor { FloorType: var floorType })
						{
							if (floorType == null)
							{
								obj3 = null;
							}
							else
							{
								obj3 = floorType.Name;
								if (obj3 != null)
								{
									goto IL_0fdf;
								}
							}
							obj3 = string.Empty;
							goto IL_0fdf;
						}
						if (element2 is Wall { WallType: var wallType })
						{
							if (wallType != null)
							{
								obj4 = wallType.Name;
								if (obj4 != null)
								{
									goto IL_0ed5;
								}
							}
							else
							{
								obj4 = null;
							}
							obj4 = string.Empty;
							goto IL_0ed5;
						}
					}
					else
					{
						text9 = familyInstance3.Symbol.FamilyName ?? string.Empty;
					}
					goto IL_0ed7;
				}
				goto IL_0eec;
				IL_0fdf:
				text9 = (string)obj3;
				goto IL_0ed7;
				IL_0eec:
				double num3 = Am3UCiJ2jYu(item2, value3, element2);
				value2.RebarWeight += num3;
				double num4 = 0.0;
				Parameter parameter2 = ((Element)item2).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
				if (parameter2 != null && parameter2.HasValue)
				{
					num4 = parameter2.AsDouble() * 304.8;
				}
				if (num4 >= 10.0)
				{
					if (num4 > 18.0)
					{
						value2.RebarWeightD18Plus += num3;
					}
					else
					{
						value2.RebarWeightD18 += num3;
					}
				}
				else
				{
					value2.RebarWeightD10 += num3;
				}
				continue;
				IL_0ed7:
				if (!string.IsNullOrEmpty(text9))
				{
					dictionary.TryGetValue(text9, out value3);
				}
				goto IL_0eec;
				IL_0ed5:
				text9 = (string)obj4;
				goto IL_0ed7;
			}
			CostEstimationDatabase.O2ZslTSOOhd(YdsUC5fRQf8, l8NZ8Dn0hcI);
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				sLNULYDa0st();
				StatusText = $"Đã quét thành công {l8NZ8Dn0hcI.Count} cấu kiện.";
			}));
		});
		BbwUC8iVEU6.Raise();
	}

	private double Am3UCiJ2jYu(Rebar rebar_0, CostFamilySetting costFamilySetting_0, Element element_0)
	{
		try
		{
			double num = 0.0;
			Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
			if (parameter != null && parameter.HasValue)
			{
				num = parameter.AsDouble() * 304.8;
			}
			double num2 = 0.0;
			Parameter parameter2 = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH);
			if (parameter2 != null && parameter2.HasValue)
			{
				num2 = parameter2.AsDouble() * 304.8;
			}
			int num3 = rebar_0.Quantity;
			if (num3 <= 0)
			{
				num3 = 1;
			}
			double result = 1.0;
			if (costFamilySetting_0 != null)
			{
				string text = costFamilySetting_0.RebarMemberCountMethod ?? "Default";
				string text2 = costFamilySetting_0.RebarMemberCountValue ?? string.Empty;
				if (text == "RebarParameter" && !string.IsNullOrEmpty(text2))
				{
					Parameter parameter3 = rebar_0.LookupParameter(text2);
					if (parameter3 != null && parameter3.HasValue)
					{
						if (parameter3.StorageType != StorageType.Integer)
						{
							if (parameter3.StorageType != StorageType.Double)
							{
								if (parameter3.StorageType == StorageType.String)
								{
									double.TryParse(parameter3.AsString(), out result);
								}
							}
							else
							{
								result = parameter3.AsDouble();
							}
						}
						else
						{
							result = parameter3.AsInteger();
						}
					}
				}
				else if (!(text == "HostParameter") || string.IsNullOrEmpty(text2) || element_0 == null)
				{
					if (text == "Manual" && !string.IsNullOrEmpty(text2))
					{
						double.TryParse(text2, out result);
					}
				}
				else
				{
					Parameter parameter4 = element_0.LookupParameter(text2);
					if (parameter4 != null && parameter4.HasValue)
					{
						if (parameter4.StorageType != StorageType.Integer)
						{
							if (parameter4.StorageType != StorageType.Double)
							{
								if (parameter4.StorageType == StorageType.String)
								{
									double.TryParse(parameter4.AsString(), out result);
								}
							}
							else
							{
								result = parameter4.AsDouble();
							}
						}
						else
						{
							result = parameter4.AsInteger();
						}
					}
				}
			}
			if (result <= 0.0)
			{
				result = 1.0;
			}
			double num4 = num / 2000.0;
			double num5 = num2 / 1000.0;
			return Math.PI * num4 * num4 * num5 * 7850.0 * (double)num3 * result;
		}
		catch
		{
			return 0.0;
		}
	}

	private Level? dyLUCe3Jg8I(Element element_0)
	{
		Document document = element_0.Document;
		ElementId elementId = ElementId.InvalidElementId;
		if (element_0.LevelId != ElementId.InvalidElementId)
		{
			elementId = element_0.LevelId;
		}
		else
		{
			Parameter parameter = null;
			if (element_0.Category != null)
			{
				int num = element_0.Category.Id.bqynAg4Pog4();
				if (num != -2001330)
				{
					if (num == -2001320)
					{
						parameter = element_0.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
					}
				}
				else
				{
					parameter = element_0.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
				}
			}
			if (parameter == null || !parameter.HasValue)
			{
				parameter = element_0.get_Parameter(BuiltInParameter.LEVEL_PARAM);
			}
			if (parameter != null && parameter.HasValue)
			{
				elementId = parameter.AsElementId();
			}
		}
		if (elementId == ElementId.InvalidElementId)
		{
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.STAIRS_BASE_LEVEL);
			if (parameter2 != null && parameter2.HasValue)
			{
				elementId = parameter2.AsElementId();
			}
		}
		if (elementId == ElementId.InvalidElementId)
		{
			Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);
			if (parameter3 != null && parameter3.HasValue)
			{
				elementId = parameter3.AsElementId();
			}
		}
		if (elementId == ElementId.InvalidElementId)
		{
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
				double num2 = 0.0;
				bool flag = false;
				if (boundingBoxXYZ != null)
				{
					num2 = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0;
					flag = true;
				}
				else if (!(element_0.Location is LocationPoint locationPoint))
				{
					if (element_0.Location is LocationCurve locationCurve)
					{
						num2 = (locationCurve.Curve.GetEndPoint(0).Z + locationCurve.Curve.GetEndPoint(1).Z) / 2.0;
						flag = true;
					}
				}
				else
				{
					num2 = locationPoint.Point.Z;
					flag = true;
				}
				if (flag)
				{
					List<Level> list = new FilteredElementCollector(document).OfClass(typeof(Level)).Cast<Level>().ToList();
					if (list.Count > 0)
					{
						Level level = null;
						double num3 = double.MaxValue;
						foreach (Level item in list)
						{
							double num4 = Math.Abs(item.Elevation - num2);
							if (num4 < num3)
							{
								num3 = num4;
								level = item;
							}
						}
						if (level != null)
						{
							elementId = level.Id;
						}
					}
				}
			}
			catch
			{
			}
		}
		if (elementId != ElementId.InvalidElementId)
		{
			return document.GetElement(elementId) as Level;
		}
		return null;
	}

	private void EZLUClNHfte()
	{
		if (AllElements.Count != 0)
		{
			Dictionary<string, CostFamilySetting> dictionary = CostEstimationDatabase.hItslPiQ4t1(YdsUC5fRQf8).ToDictionary((CostFamilySetting x) => x.FamilyName, (CostFamilySetting x) => x, StringComparer.OrdinalIgnoreCase);
			foreach (CostEstimationElement allElement in AllElements)
			{
				string text = string.Empty;
				string text2 = string.Empty;
				string text3 = string.Empty;
				if (!string.IsNullOrEmpty(allElement.FamilyName) && dictionary.TryGetValue(allElement.FamilyName, out var value))
				{
					text = value.ConcreteCode;
					text2 = value.FormworkCode;
					text3 = value.RebarCode;
				}
				(string, string, string) tuple = eNoUCMlktUo(allElement.Category);
				if (string.IsNullOrEmpty(text))
				{
					(text, _, _) = tuple;
				}
				if (string.IsNullOrEmpty(text2))
				{
					text2 = tuple.Item2;
				}
				if (string.IsNullOrEmpty(text3))
				{
					text3 = tuple.Item3;
				}
				allElement.ConcreteCode = text;
				allElement.FormworkCode = text2;
				allElement.RebarCode = text3;
			}
			CostEstimationDatabase.O2ZslTSOOhd(YdsUC5fRQf8, AllElements.ToList());
			ABfUCL3ylMp();
			StatusText = "Đã tự động áp mã định danh phần thô cho tất cả cấu kiện dựa trên cấu hình.";
		}
		else
		{
			MessageBox.Show("Vui lòng thực hiện Quét cấu kiện trước khi áp mã.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private static (string, string, string) eNoUCMlktUo(string string_5)
	{
		if (string_5 != null)
		{
			switch (string_5.Length)
			{
			case 15:
				if (string_5 == "StiffenerColumn")
				{
					return ("AF.11711", "AF.87111", "AF.61711");
				}
				break;
			case 10:
			{
				char c = string_5[0];
				if (c == 'E')
				{
					if (string_5 == "Excavation")
					{
						return ("AB.11000", string.Empty, string.Empty);
					}
				}
				else if (c == 'F' && string_5 == "Foundation")
				{
					return ("AF.11111", "AF.81111", "AF.61111");
				}
				break;
			}
			case 6:
			{
				char c = string_5[0];
				if (c == 'C')
				{
					if (string_5 == "Column")
					{
						return ("AF.11211", "AF.82111", "AF.61212");
					}
				}
				else if (c == 'L' && string_5 == "Lintel")
				{
					return ("AF.11611", "AF.86111", "AF.61611");
				}
				break;
			}
			case 4:
			{
				char c = string_5[0];
				if (c == 'B')
				{
					if (string_5 == "Beam")
					{
						return ("AF.11311", "AF.83111", "AF.61311");
					}
				}
				else if (c == 'W' && string_5 == "Wall")
				{
					return ("AF.11221", "AF.82211", "AF.61221");
				}
				break;
			}
			case 5:
			{
				char c = string_5[0];
				if (c == 'F')
				{
					if (string_5 == "Floor")
					{
						return ("AF.11411", "AF.84111", "AF.61410");
					}
				}
				else if (c == 'O')
				{
					if (string_5 == "Other")
					{
						return ("AF.11811", "AF.88111", "AF.61811");
					}
				}
				else if (c == 'R' && string_5 == "Rebar")
				{
					return (string.Empty, string.Empty, "AF.61811");
				}
				break;
			}
			case 9:
			{
				char c = string_5[2];
				if (c == 'a')
				{
					if (string_5 == "Staircase")
					{
						return ("AF.11511", "AF.85111", "AF.61511");
					}
				}
				else if (c == 'e')
				{
					if (string_5 == "SteelBeam")
					{
						return (string.Empty, string.Empty, "AI.11211");
					}
				}
				else if (c == 'i' && string_5 == "BrickWall")
				{
					return ("AE.11000", string.Empty, string.Empty);
				}
				break;
			}
			case 12:
			{
				char c = string_5[0];
				if (c == 'L')
				{
					if (string_5 == "LeanConcrete")
					{
						return ("AF.11911", "AF.89111", string.Empty);
					}
				}
				else if (c == 'S' && string_5 == "StoneMasonry")
				{
					return ("AL.11000", string.Empty, string.Empty);
				}
				break;
			}
			case 11:
				if (string_5 == "SteelColumn")
				{
					return (string.Empty, string.Empty, "AI.11111");
				}
				break;
			case 8:
				if (string_5 == "Formwork")
				{
					return (string.Empty, "AF.88111", string.Empty);
				}
				break;
			}
		}
		return (string.Empty, string.Empty, string.Empty);
	}

	private static string l8HUC9NXPsS(string string_5)
	{
		if (string.IsNullOrEmpty(string_5))
		{
			return string.Empty;
		}
		Match match = Regex.Match(string_5, "mác\\s*\\d+", RegexOptions.IgnoreCase);
		if (!match.Success)
		{
			return string.Empty;
		}
		return match.Value.ToLower();
	}

	private void crsUCx025rt()
	{
		IEnumerable<IGrouping<string, CostWorkItem>> enumerable = from p in Prices.Where((CostWorkItem p) => p.WorkCode.StartsWith("AF.11") && p.MaterialPrice > 0.0).ToList()
			group p by l8HUC9NXPsS(p.WorkName) into g
			where !string.IsNullOrEmpty(g.Key) && g.Count() > 1
			select g;
		List<string> list = new List<string>();
		foreach (IGrouping<string, CostWorkItem> item in enumerable)
		{
			double num = item.Average((CostWorkItem p) => p.MaterialPrice);
			foreach (CostWorkItem item2 in item)
			{
				double num2 = Math.Abs(item2.MaterialPrice - num) / num;
				if (num2 > 0.4)
				{
					list.Add($"- Mã {item2.WorkCode} ({item2.WorkName}): ĐG VL {item2.MaterialPrice:N0} đ/m³ lệch {num2 * 100.0:F0}% so với trung bình cùng {item.Key} ({num:N0} đ/m³).");
				}
			}
		}
		if (list.Count > 0 && MessageBox.Show("Phát hiện đơn giá vật liệu bê tông lệch bất thường (> 40%):\n\n" + string.Join("\n", list) + "\n\nBạn có chắc chắn muốn lưu lại không?", "Cảnh báo đơn giá", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.No)
		{
			return;
		}
		foreach (CostWorkItem price in Prices)
		{
			CostEstimationDatabase.H4lslNKSTPT(YdsUC5fRQf8, price);
		}
		ABfUCL3ylMp();
		StatusText = "Đã lưu toàn bộ đơn giá.";
	}

	private void WIRUCmQW67S()
	{
		CostWorkItem costWorkItem2 = new CostWorkItem
		{
			WorkCode = "NEW." + DateTime.Now.ToString("HHmmss"),
			WorkName = "Công tác mới tạo",
			Unit = "m3",
			MaterialPrice = 0.0,
			LaborPrice = 0.0,
			MachinePrice = 0.0
		};
		costWorkItem2.PropertyChanged += jMjULdNJuX5;
		Prices.Add(costWorkItem2);
		CostEstimationDatabase.H4lslNKSTPT(YdsUC5fRQf8, costWorkItem2);
		StatusText = "Đã thêm mã công tác " + costWorkItem2.WorkCode + ".";
	}

	private void FdXUCjmVjHR()
	{
		RoughStructureEstimationSettingsWindow roughStructureEstimationSettingsWindow2 = new RoughStructureEstimationSettingsWindow(YdsUC5fRQf8, HAyUCS564U6);
		RoughStructureEstimationWindow roughStructureEstimationWindow = Application.Current.Windows.OfType<RoughStructureEstimationWindow>().FirstOrDefault();
		if (roughStructureEstimationWindow != null)
		{
			roughStructureEstimationSettingsWindow2.Owner = roughStructureEstimationWindow;
		}
		if (roughStructureEstimationSettingsWindow2.ShowDialog() == true)
		{
			StatusText = "Đã cập nhật cấu hình quét mới. Đang tự động quét lại khối lượng...";
			KdcUCCGwaV4();
		}
	}

	private void GjCUCNnwgg3()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "JSON Files (*.json)|*.json",
			FileName = "DonGiaMau_" + ProjectName + ".json"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			string contents = JsonConvert.SerializeObject(Prices.Select((CostWorkItem p) => new { p.WorkCode, p.WorkName, p.Unit, p.MaterialPrice, p.LaborPrice, p.MachinePrice }).ToList(), Formatting.Indented);
			File.WriteAllText(saveFileDialog.FileName, contents);
			StatusText = "Đã xuất template đơn giá ra file: " + Path.GetFileName(saveFileDialog.FileName);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi xuất template: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void MDYUCc48JD4()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "JSON Files (*.json)|*.json"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			List<CostWorkItem> list = JsonConvert.DeserializeObject<List<CostWorkItem>>(File.ReadAllText(openFileDialog.FileName));
			if (list == null)
			{
				return;
			}
			foreach (CostWorkItem XJOZ866A50F in list)
			{
				CostWorkItem costWorkItem2 = Prices.FirstOrDefault((CostWorkItem p) => p.WorkCode.Equals(XJOZ866A50F.WorkCode, StringComparison.OrdinalIgnoreCase));
				if (costWorkItem2 != null)
				{
					costWorkItem2.MaterialPrice = XJOZ866A50F.MaterialPrice;
					costWorkItem2.LaborPrice = XJOZ866A50F.LaborPrice;
					costWorkItem2.MachinePrice = XJOZ866A50F.MachinePrice;
					if (string.IsNullOrEmpty(costWorkItem2.WorkName) || costWorkItem2.WorkName == "Công tác mới tạo" || costWorkItem2.WorkName == "Cong tac moi tao")
					{
						costWorkItem2.WorkName = XJOZ866A50F.WorkName;
					}
				}
				else
				{
					XJOZ866A50F.PropertyChanged += jMjULdNJuX5;
					Prices.Add(XJOZ866A50F);
				}
				CostEstimationDatabase.H4lslNKSTPT(YdsUC5fRQf8, XJOZ866A50F);
			}
			ABfUCL3ylMp();
			StatusText = "Đã nạp template đơn giá từ file: " + Path.GetFileName(openFileDialog.FileName);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi nạp template: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void ORAUCTf2KuJ()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Excel Files (*.xlsx;*.xls)|*.xlsx;*.xls"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val2 = val.Workbooks.Open(openFileDialog.FileName);
				dynamic val3 = val2.Sheets[1];
				int num = 2;
				int num2 = 0;
				while (true)
				{
					string Ab3Z8X0IAnp = val3.Cells[num, 1].Value?.ToString();
					if (string.IsNullOrEmpty(Ab3Z8X0IAnp))
					{
						break;
					}
					dynamic val4 = val3.Cells[num, 2].Value;
					dynamic val5;
					if ((object)val4 != null)
					{
						val5 = val4.ToString();
						if ((object)val5 != null)
						{
							goto IL_02f5;
						}
					}
					else
					{
						val5 = null;
					}
					val5 = "Tên công tác";
					goto IL_02f5;
					IL_02f5:
					string workName = val5;
					val4 = val3.Cells[num, 3].Value;
					dynamic val6;
					if ((object)val4 == null)
					{
						val6 = null;
					}
					else
					{
						val6 = val4.ToString();
						if ((object)val6 != null)
						{
							goto IL_03a6;
						}
					}
					val6 = "m3";
					goto IL_03a6;
					IL_03a6:
					string unit = val6;
					if (Prices.FirstOrDefault((CostWorkItem p) => p.WorkCode.Equals(Ab3Z8X0IAnp, StringComparison.OrdinalIgnoreCase)) == null)
					{
						CostWorkItem costWorkItem2 = new CostWorkItem
						{
							WorkCode = Ab3Z8X0IAnp,
							WorkName = workName,
							Unit = unit
						};
						costWorkItem2.PropertyChanged += jMjULdNJuX5;
						Prices.Add(costWorkItem2);
						CostEstimationDatabase.H4lslNKSTPT(YdsUC5fRQf8, costWorkItem2);
						num2++;
					}
					num++;
				}
				val2.Close(false);
				StatusText = $"Đã nhập thành công {num2} mã định mức mới.";
				return;
			}
			throw new Exception("Excel is not installed.");
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi nhập định mức: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			if (val != null)
			{
				val.Quit();
			}
		}
	}

	private void KKuUC3saGJi()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Excel Files (*.xlsx;*.xls)|*.xlsx;*.xls"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val2 = val.Workbooks.Open(openFileDialog.FileName);
				dynamic val3 = val2.Sheets[1];
				int num = 2;
				int num2 = 0;
				double materialPrice = default;
				double laborPrice = default;
				double machinePrice = default;
				while (true)
				{
					string VU2Z82e7p28 = val3.Cells[num, 1].Value?.ToString();
					if (string.IsNullOrEmpty(VU2Z82e7p28))
					{
						break;
					}
					double.TryParse(val3.Cells[num, 2].Value?.ToString(), out materialPrice);
					double.TryParse(val3.Cells[num, 3].Value?.ToString(), out laborPrice);
					double.TryParse(val3.Cells[num, 4].Value?.ToString(), out machinePrice);
					CostWorkItem costWorkItem2 = Prices.FirstOrDefault((CostWorkItem p) => p.WorkCode.Equals(VU2Z82e7p28, StringComparison.OrdinalIgnoreCase));
					if (costWorkItem2 != null)
					{
						costWorkItem2.MaterialPrice = materialPrice;
						costWorkItem2.LaborPrice = laborPrice;
						costWorkItem2.MachinePrice = machinePrice;
						CostEstimationDatabase.H4lslNKSTPT(YdsUC5fRQf8, costWorkItem2);
						num2++;
					}
					num++;
				}
				val2.Close(false);
				ABfUCL3ylMp();
				StatusText = $"Đã cập nhật đơn giá cho {num2} mã hiệu từ Excel.";
				return;
			}
			throw new Exception("Excel is not installed.");
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi nhập đơn giá: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			if (val != null)
			{
				val.Quit();
			}
		}
	}

	private void TEWUCZw9MyK()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Excel Files (*.xlsx)|*.xlsx",
			FileName = "BaoCaoDuToanPhanTho_" + ProjectName + ".xlsx"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		StatusText = "Đang xuất báo cáo Excel...";
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				val2 = val.Workbooks.Add();
				dynamic val3 = val2.Worksheets[1];
				val3.Name = "TongHopChiPhi";
				val3.Cells[1, 1] = "BÁO CÁO TỔNG HỢP CHI PHÍ PHẦN THÔ";
				val3.Cells[1, 1].Font.Bold = true;
				val3.Cells[1, 1].Font.Size = 14;
				string[] array = new string[7] { "STT", "Tên Hạng Mục / Tầng", "Bê Tông (đ)", "Ván Khuôn (đ)", "Cốt Thép (đ)", "Tổng Cộng (đ)", "Tỷ Lệ (%)" };
				for (int i = 0; i < array.Length; i++)
				{
					val3.Cells[3, i + 1] = array[i];
				}
				dynamic val4 = val3.Range(val3.Cells[3, 1], val3.Cells[3, array.Length]);
				val4.Font.Bold = true;
				val4.Interior.Color = 14277081;
				val4.Borders.LineStyle = 1;
				int num = 4;
				int num2 = 1;
				foreach (LevelCostSummary summary in Summaries)
				{
					val3.Cells[num, 1] = num2++;
					val3.Cells[num, 2] = summary.LevelName;
					val3.Cells[num, 3] = summary.ConcreteCost;
					val3.Cells[num, 4] = summary.FormworkCost;
					val3.Cells[num, 5] = summary.RebarCost;
					val3.Cells[num, 6] = summary.TotalCost;
					val3.Cells[num, 7] = summary.Ratio / 100.0;
					val3.Cells[num, 3].NumberFormat = "#,##0";
					val3.Cells[num, 4].NumberFormat = "#,##0";
					val3.Cells[num, 5].NumberFormat = "#,##0";
					val3.Cells[num, 6].NumberFormat = "#,##0";
					val3.Cells[num, 7].NumberFormat = "0.0%";
					val3.Range(val3.Cells[num, 1], val3.Cells[num, array.Length]).Borders.LineStyle = 1;
					num++;
				}
				val3.Cells[num, 2] = "TỔNG CỘNG";
				val3.Cells[num, 2].Font.Bold = true;
				val3.Cells[num, 3] = $"=SUM(C4:C{num - 1})";
				val3.Cells[num, 4] = $"=SUM(D4:D{num - 1})";
				val3.Cells[num, 5] = $"=SUM(E4:E{num - 1})";
				val3.Cells[num, 6] = $"=SUM(F4:F{num - 1})";
				val3.Cells[num, 7] = "=SUM(G4:G" + (num - 1) + ")";
				val3.Cells[num, 7].NumberFormat = "0.0%";
				dynamic val5 = val3.Range(val3.Cells[num, 1], val3.Cells[num, array.Length]);
				val5.Font.Bold = true;
				val5.Borders.LineStyle = 1;
				val3.Cells[num, 3].NumberFormat = "#,##0";
				val3.Cells[num, 4].NumberFormat = "#,##0";
				val3.Cells[num, 5].NumberFormat = "#,##0";
				val3.Cells[num, 6].NumberFormat = "#,##0";
				int num3 = num + 2;
				val3.Cells[num3, 2] = "CẤU HÌNH HỆ SỐ DỰ TOÁN";
				val3.Cells[num3, 2].Font.Bold = true;
				val3.Cells[num3, 3] = "Hệ Số (%)";
				val3.Cells[num3, 3].Font.Bold = true;
				val3.Cells[num3, 6] = "Giá Trị Tính Toán (đ)";
				val3.Cells[num3, 6].Font.Bold = true;
				val3.Cells[num3 + 1, 2] = "Chi phí trực tiếp (T)";
				val3.Cells[num3 + 1, 6] = $"=F{num}";
				val3.Cells[num3 + 1, 6].NumberFormat = "#,##0";
				val3.Cells[num3 + 2, 2] = "Chi phí chung (C = T * %)";
				val3.Cells[num3 + 2, 3] = ChiPhiChungPercent / 100.0;
				val3.Cells[num3 + 2, 3].NumberFormat = "0.0%";
				val3.Cells[num3 + 2, 6] = $"=F{num3 + 1} * C{num3 + 2}";
				val3.Cells[num3 + 2, 6].NumberFormat = "#,##0";
				val3.Cells[num3 + 3, 2] = "Thu nhập chịu thuế tính trước (TL = (T + C) * %)";
				val3.Cells[num3 + 3, 3] = TnctttPercent / 100.0;
				val3.Cells[num3 + 3, 3].NumberFormat = "0.0%";
				val3.Cells[num3 + 3, 6] = $"=(F{num3 + 1} + F{num3 + 2}) * C{num3 + 3}";
				val3.Cells[num3 + 3, 6].NumberFormat = "#,##0";
				val3.Cells[num3 + 4, 2] = "Chi phí xây dựng trước thuế (G = T + C + TL)";
				val3.Cells[num3 + 4, 6] = $"=F{num3 + 1} + F{num3 + 2} + F{num3 + 3}";
				val3.Cells[num3 + 4, 6].Font.Bold = true;
				val3.Cells[num3 + 4, 6].NumberFormat = "#,##0";
				val3.Cells[num3 + 5, 2] = "Thuế giá trị gia tăng (VAT = G * %)";
				val3.Cells[num3 + 5, 3] = VatPercent / 100.0;
				val3.Cells[num3 + 5, 3].NumberFormat = "0.0%";
				val3.Cells[num3 + 5, 6] = $"=F{num3 + 4} * C{num3 + 5}";
				val3.Cells[num3 + 5, 6].NumberFormat = "#,##0";
				val3.Cells[num3 + 6, 2] = "TỔNG CỘNG GIÁ TRỊ DỰ TOÁN (SAU THUẾ)";
				val3.Cells[num3 + 6, 2].Font.Bold = true;
				val3.Cells[num3 + 6, 6] = $"=F{num3 + 4} + F{num3 + 5}";
				val3.Cells[num3 + 6, 6].Font.Bold = true;
				val3.Cells[num3 + 6, 6].Font.Size = 12;
				val3.Cells[num3 + 6, 6].NumberFormat = "#,##0";
				dynamic val6 = val3.Range(val3.Cells[num3, 2], val3.Cells[num3 + 6, 6]);
				val6.Borders.LineStyle = 1;
				val3.Columns[1].ColumnWidth = 5;
				val3.Columns[2].ColumnWidth = 45;
				val3.Columns[3].ColumnWidth = 18;
				val3.Columns[4].ColumnWidth = 18;
				val3.Columns[5].ColumnWidth = 18;
				val3.Columns[6].ColumnWidth = 22;
				val3.Columns[7].ColumnWidth = 12;
				try
				{
					dynamic val7 = val3.ChartObjects();
					dynamic val8 = val7.Add(480, 50, 420, 260);
					dynamic val9 = val8.Chart;
					val9.ChartType = 51;
					dynamic val10 = val3.Range[$"B3:B{num - 1},F3:F{num - 1}"];
					val9.SetSourceData(val10);
					val9.HasTitle = true;
					val9.ChartTitle.Text = "BIỂU ĐỒ SO SÁNH CHI PHÍ THEO TẦNG";
				}
				catch (Exception)
				{
				}
				dynamic val11 = val2.Worksheets.Add(Type.Missing, val3);
				val11.Name = "DonGiaCongTac";
				val11.Cells[1, 1] = "BẢNG TỔNG HỢP ĐƠN GIÁ VÀ THÀNH TIỀN";
				val11.Cells[1, 1].Font.Bold = true;
				val11.Cells[1, 1].Font.Size = 14;
				string[] array2 = new string[11]
				{
					"Mã Hiệu", "Tên Công Tác", "Đơn Vị", "Khối Lượng", "ĐG Vật Liệu", "ĐG Nhân Công", "ĐG Máy", "TT Vật Liệu", "TT Nhân Công", "TT Máy",
					"Tổng Cộng"
				};
				for (int j = 0; j < array2.Length; j++)
				{
					val11.Cells[3, j + 1] = array2[j];
				}
				dynamic val12 = val11.Range(val11.Cells[3, 1], val11.Cells[3, array2.Length]);
				val12.Font.Bold = true;
				val12.Interior.Color = 14277081;
				val12.Borders.LineStyle = 1;
				int num4 = 4;
				foreach (CostWorkItem price in Prices)
				{
					if (price.TotalVolume != 0.0)
					{
						val11.Cells[num4, 1] = price.WorkCode;
						val11.Cells[num4, 2] = price.WorkName;
						val11.Cells[num4, 3] = price.Unit;
						val11.Cells[num4, 4] = price.TotalVolume;
						val11.Cells[num4, 5] = price.MaterialPrice;
						val11.Cells[num4, 6] = price.LaborPrice;
						val11.Cells[num4, 7] = price.MachinePrice;
						val11.Cells[num4, 8] = $"=D{num4}*E{num4}";
						val11.Cells[num4, 9] = $"=D{num4}*F{num4}";
						val11.Cells[num4, 10] = $"=D{num4}*G{num4}";
						val11.Cells[num4, 11] = $"=H{num4}+I{num4}+J{num4}";
						val11.Cells[num4, 4].NumberFormat = "#,##0.00";
						val11.Cells[num4, 5].NumberFormat = "#,##0";
						val11.Cells[num4, 6].NumberFormat = "#,##0";
						val11.Cells[num4, 7].NumberFormat = "#,##0";
						val11.Cells[num4, 8].NumberFormat = "#,##0";
						val11.Cells[num4, 9].NumberFormat = "#,##0";
						val11.Cells[num4, 10].NumberFormat = "#,##0";
						val11.Cells[num4, 11].NumberFormat = "#,##0";
						val11.Range(val11.Cells[num4, 1], val11.Cells[num4, array2.Length]).Borders.LineStyle = 1;
						num4++;
					}
				}
				val11.Columns[1].ColumnWidth = 12;
				val11.Columns[2].ColumnWidth = 35;
				val11.Columns[3].ColumnWidth = 8;
				val11.Columns[4].ColumnWidth = 15;
				val11.Columns[5].ColumnWidth = 15;
				val11.Columns[6].ColumnWidth = 15;
				val11.Columns[7].ColumnWidth = 15;
				val11.Columns[8].ColumnWidth = 15;
				val11.Columns[9].ColumnWidth = 15;
				val11.Columns[10].ColumnWidth = 15;
				val11.Columns[11].ColumnWidth = 18;
				dynamic val13 = val2.Worksheets.Add(Type.Missing, val11);
				val13.Name = "KhoiLuongChiTiet";
				val13.Cells[1, 1] = "BẢNG THỐNG KÊ KHỐI LƯỢNG CHI TIET TỪ MÔ HÌNH";
				val13.Cells[1, 1].Font.Bold = true;
				val13.Cells[1, 1].Font.Size = 14;
				string[] array3 = new string[12]
				{
					"STT", "ID Revit", "Phân Loại", "Tầng (Level)", "Mark", "Kích Thước", "Bê Tông (m3)", "Ván Khuôn (m2)", "Thép d < 10 (kg)", "Thép d <= 18 (kg)",
					"Thép d > 18 (kg)", "Tổng Thép (kg)"
				};
				for (int k = 0; k < array3.Length; k++)
				{
					val13.Cells[3, k + 1] = array3[k];
				}
				dynamic val14 = val13.Range(val13.Cells[3, 1], val13.Cells[3, array3.Length]);
				val14.Font.Bold = true;
				val14.Interior.Color = 14277081;
				val14.Borders.LineStyle = 1;
				int num5 = 4;
				int num6 = 1;
				foreach (CostEstimationElement allElement in AllElements)
				{
					val13.Cells[num5, 1] = num6++;
					val13.Cells[num5, 2] = allElement.ElementId;
					val13.Cells[num5, 3] = allElement.CategoryVietnamese;
					val13.Cells[num5, 4] = allElement.LevelName;
					val13.Cells[num5, 5] = allElement.Mark;
					val13.Cells[num5, 6] = allElement.Dimensions;
					val13.Cells[num5, 7] = allElement.ConcreteVolume;
					val13.Cells[num5, 8] = allElement.FormworkArea;
					val13.Cells[num5, 9] = allElement.RebarWeightD10;
					val13.Cells[num5, 10] = allElement.RebarWeightD18;
					val13.Cells[num5, 11] = allElement.RebarWeightD18Plus;
					val13.Cells[num5, 12] = allElement.RebarWeight;
					val13.Cells[num5, 7].NumberFormat = "#,##0.000";
					val13.Cells[num5, 8].NumberFormat = "#,##0.00";
					val13.Cells[num5, 9].NumberFormat = "#,##0.00";
					val13.Cells[num5, 10].NumberFormat = "#,##0.00";
					val13.Cells[num5, 11].NumberFormat = "#,##0.00";
					val13.Cells[num5, 12].NumberFormat = "#,##0.00";
					val13.Range(val13.Cells[num5, 1], val13.Cells[num5, array3.Length]).Borders.LineStyle = 1;
					num5++;
				}
				val13.Columns[1].ColumnWidth = 5;
				val13.Columns[2].ColumnWidth = 12;
				val13.Columns[3].ColumnWidth = 12;
				val13.Columns[4].ColumnWidth = 15;
				val13.Columns[5].ColumnWidth = 12;
				val13.Columns[6].ColumnWidth = 20;
				val13.Columns[7].ColumnWidth = 15;
				val13.Columns[8].ColumnWidth = 15;
				val13.Columns[9].ColumnWidth = 15;
				val13.Columns[10].ColumnWidth = 15;
				val13.Columns[11].ColumnWidth = 15;
				val13.Columns[12].ColumnWidth = 15;
				val2.SaveAs(saveFileDialog.FileName);
				val2.Close(true);
				StatusText = "Đã xuất báo cáo Excel thành công: " + Path.GetFileName(saveFileDialog.FileName);
				MessageBox.Show("Xuất báo cáo Excel thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			throw new Exception("Microsoft Excel is not installed.");
		}
		catch (Exception ex2)
		{
			StatusText = "Lỗi khi xuất Excel: " + ex2.Message;
			MessageBox.Show("Lỗi khi xuất Excel: " + ex2.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			if (val != null)
			{
				val.Quit();
			}
		}
	}

	public void aMVUCPyMXaq(int int_1)
	{
		StatusText = $"Đang hiển thị cấu kiện ID: {int_1}...";
		Sk9UCWiGpL8.H4Ecq0B10m((UIApplication app) =>
		{
			UIDocument activeUIDocument = app.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			ElementId elementId = new ElementId(int_1);
			if (document.GetElement(elementId) != null)
			{
				activeUIDocument.Selection.SetElementIds(new List<ElementId> { elementId });
				activeUIDocument.ShowElements(elementId);
			}
		});
		BbwUC8iVEU6.Raise();
	}

	protected bool jn9UCRPOCUs<T>(ref T gparam_0, T gparam_1, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(gparam_0, gparam_1))
		{
			gparam_0 = gparam_1;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			return true;
		}
		return false;
	}

	protected void GsNUCbECX4w([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void zthUCvVGo3x(object object_1)
	{
		KdcUCCGwaV4();
	}

	[CompilerGenerated]
	private void QJyUCBlbjKR(object object_1)
	{
		EZLUClNHfte();
	}

	[CompilerGenerated]
	private void mNKUCGMARB5(object object_1)
	{
		crsUCx025rt();
	}

	[CompilerGenerated]
	private void O7IUCh6W0fS(object object_1)
	{
		KKuUC3saGJi();
	}

	[CompilerGenerated]
	private void XCQUCwKLYjO(object object_1)
	{
		ORAUCTf2KuJ();
	}

	[CompilerGenerated]
	private void NojUCQqAp0m(object object_1)
	{
		GjCUCNnwgg3();
	}

	[CompilerGenerated]
	private void NH8UC6RJb04(object object_1)
	{
		MDYUCc48JD4();
	}

	[CompilerGenerated]
	private void YoyUCrr01tE(object object_1)
	{
		TEWUCZw9MyK();
	}

	[CompilerGenerated]
	private void clkUCXDZCCk(object object_1)
	{
		WIRUCmQW67S();
	}

	[CompilerGenerated]
	private void NvGUC0t9HRY(object object_1)
	{
		FdXUCjmVjHR();
	}

	[CompilerGenerated]
	private bool VMMUC24dfHw(CostEstimationElement costEstimationElement_0)
	{
		return costEstimationElement_0.LevelId == SelectedWbsNode.Id;
	}

	[CompilerGenerated]
	private bool r2wUCfLwK9Z(CostEstimationElement costEstimationElement_0)
	{
		return string.Equals(costEstimationElement_0.Category, SelectedCategoryFilter, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private void Yk1UCI1E6ch(UIApplication uiapplication_1)
	{
		Document document = uiapplication_1.ActiveUIDocument.Document;
		Dictionary<string, CostFamilySetting> dictionary = CostEstimationDatabase.hItslPiQ4t1(YdsUC5fRQf8).ToDictionary((CostFamilySetting x) => x.FamilyName, (CostFamilySetting x) => x, StringComparer.OrdinalIgnoreCase);
		bool flag = string.Equals(CostEstimationDatabase.Gtdsl3Zs4c3(YdsUC5fRQf8, "AutoDetectSteelMaterial", "True"), "True", StringComparison.OrdinalIgnoreCase);
		List<string> source = (from k in CostEstimationDatabase.Gtdsl3Zs4c3(YdsUC5fRQf8, "SteelKeywords", "H-Shape,I-Section,L-Steel,Box Column,Dầm thép").Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
			select k.Trim() into k
			where !string.IsNullOrEmpty(k)
			select k).ToList();
		List<string> source2 = (from k in CostEstimationDatabase.Gtdsl3Zs4c3(YdsUC5fRQf8, "FloorToFoundationKeywords", "móng,foundation,mat,slab on grade").Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
			select k.Trim() into k
			where !string.IsNullOrEmpty(k)
			select k).ToList();
		List<string> source3 = (from k in CostEstimationDatabase.Gtdsl3Zs4c3(YdsUC5fRQf8, "FramingToFoundationKeywords", "giằng móng,dầm móng,grade beam,tie beam").Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
			select k.Trim() into k
			where !string.IsNullOrEmpty(k)
			select k).ToList();
		ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
		{
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_Columns,
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_Floors,
			BuiltInCategory.OST_StructuralFoundation,
			BuiltInCategory.OST_Walls,
			BuiltInCategory.OST_GenericModel,
			BuiltInCategory.OST_Stairs
		});
		IList<Element> list = new FilteredElementCollector(document).WherePasses(filter).WhereElementIsNotElementType().ToElements();
		List<CostEstimationElement> l8NZ8Dn0hcI = new List<CostEstimationElement>();
		Dictionary<int, CostEstimationElement> dictionary2 = new Dictionary<int, CostEstimationElement>();
		foreach (Element item in list)
		{
			if (item == null)
			{
				continue;
			}
			string SsTZ8hYbmup = item.Name ?? string.Empty;
			string HR5Z8wTWjn4 = string.Empty;
			if (!(item is FamilyInstance { Symbol: not null } familyInstance))
			{
				ElementId typeId = item.GetTypeId();
				if (typeId != ElementId.InvalidElementId)
				{
					Element element = document.GetElement(typeId);
					if (element != null)
					{
						HR5Z8wTWjn4 = element.Name ?? string.Empty;
					}
				}
			}
			else
			{
				HR5Z8wTWjn4 = familyInstance.Symbol.FamilyName ?? string.Empty;
			}
			string text = "Unknown";
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			CostFamilySetting value = null;
			if (!string.IsNullOrEmpty(HR5Z8wTWjn4) && dictionary.TryGetValue(HR5Z8wTWjn4, out value))
			{
				flag4 = true;
				if (value.TargetCategory == "Ignore")
				{
					flag2 = true;
				}
				else if (!(value.TargetCategory == "SteelColumn") && !(value.TargetCategory == "SteelBeam") && !(value.TargetCategory == "SteelStructure"))
				{
					if (!string.IsNullOrEmpty(value.TargetCategory))
					{
						text = value.TargetCategory;
					}
				}
				else
				{
					flag3 = true;
					if (!(value.TargetCategory == "SteelStructure"))
					{
						text = value.TargetCategory;
					}
					else
					{
						int num = item.Category?.Id.bqynAg4Pog4() ?? 0;
						text = ((num == -2001330 || num == -2000100) ? "SteelColumn" : "SteelBeam");
					}
				}
			}
			if (flag2)
			{
				continue;
			}
			int num2;
			string text2;
			if (!flag4 || text == "Unknown")
			{
				num2 = item.Category?.Id.bqynAg4Pog4() ?? 0;
				if (num2 > -2001300)
				{
					if (num2 == -2000120)
					{
						text2 = "Staircase";
					}
					else if (num2 == -2000100)
					{
						text2 = "Column";
					}
					else
					{
						if (num2 != -2000032)
						{
							goto IL_0aa6;
						}
						text2 = "Floor";
					}
				}
				else if (num2 == -2001330)
				{
					text2 = "Column";
				}
				else if (num2 == -2001320)
				{
					text2 = "Beam";
				}
				else
				{
					if (num2 != -2001300)
					{
						goto IL_0aa6;
					}
					text2 = "Foundation";
				}
				goto IL_0319;
			}
			goto IL_0398;
			IL_0aa6:
			text2 = "Unknown";
			goto IL_0319;
			IL_03c2:
			object obj;
			string levelName = (string)obj;
			Level? level;
			double levelElevation = level?.Elevation ?? (-9999.0);
			double concreteVolume = 0.0;
			double formworkArea = 0.0;
			double rebarWeight = 0.0;
			string dimensions = ElementDimensionHelper.xfqse9vYrgu(item);
			if (!flag3)
			{
				concreteVolume = ElementDimensionHelper.tgcseLGj8pb(item);
				formworkArea = FormworkCalculator.i4jssjO6SQM(document, item, 5.0).TotalArea;
			}
			else
			{
				rebarWeight = ElementDimensionHelper.tgcseLGj8pb(item) * 7850.0;
			}
			Parameter parameter = item.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			string mark = ((parameter != null && parameter.HasValue) ? parameter.AsString() : string.Empty);
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = string.Empty;
			if (flag4 && value != null)
			{
				text3 = value.ConcreteCode;
				text4 = value.FormworkCode;
				text5 = value.RebarCode;
			}
			(string, string, string) tuple = eNoUCMlktUo(text);
			if (string.IsNullOrEmpty(text3))
			{
				(text3, _, _) = tuple;
			}
			if (string.IsNullOrEmpty(text4))
			{
				text4 = tuple.Item2;
			}
			if (string.IsNullOrEmpty(text5))
			{
				text5 = tuple.Item3;
			}
			string levelId;
			CostEstimationElement costEstimationElement = new CostEstimationElement
			{
				ElementId = item.Id.bqynAg4Pog4(),
				FamilyName = HR5Z8wTWjn4,
				Category = text,
				Mark = mark,
				Dimensions = dimensions,
				ConcreteVolume = concreteVolume,
				FormworkArea = formworkArea,
				RebarWeight = rebarWeight,
				RebarWeightD10 = 0.0,
				RebarWeightD18 = 0.0,
				RebarWeightD18Plus = 0.0,
				LevelId = levelId,
				LevelName = levelName,
				LevelElevation = levelElevation,
				ConcreteCode = text3,
				FormworkCode = text4,
				RebarCode = text5
			};
			l8NZ8Dn0hcI.Add(costEstimationElement);
			dictionary2[costEstimationElement.ElementId] = costEstimationElement;
			continue;
			IL_0398:
			level = dyLUCe3Jg8I(item);
			object obj2;
			if (level == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = level.Id.bqynAg4Pog4().ToString();
				if (obj2 != null)
				{
					goto IL_03b0;
				}
			}
			obj2 = "0";
			goto IL_03b0;
			IL_03b0:
			levelId = (string)obj2;
			if (level == null)
			{
				obj = null;
			}
			else
			{
				obj = level.Name;
				if (obj != null)
				{
					goto IL_03c2;
				}
			}
			obj = "Phần Ngầm";
			goto IL_03c2;
			IL_0319:
			text = text2;
			if (num2 == -2000011 && item is Wall wall)
			{
				bool flag5 = wall.StructuralUsage != StructuralWallUsage.NonBearing;
				string text6 = SsTZ8hYbmup.ToLower();
				text = (((text6.Contains("vách") || text6.Contains("bê tông") || text6.Contains("concrete")) | flag5) ? "Wall" : "BrickWall");
			}
			if (text == "Unknown")
			{
				string text7 = SsTZ8hYbmup.ToLower();
				string text8 = HR5Z8wTWjn4.ToLower();
				if (!text7.Contains("thang") && !text8.Contains("thang") && !text7.Contains("stair") && !text8.Contains("stair"))
				{
					if (text7.Contains("sàn") || text8.Contains("sàn") || text7.Contains("slab") || text8.Contains("slab") || text7.Contains("floor") || text8.Contains("floor"))
					{
						text = "Floor";
					}
					else if (text7.Contains("lanh tô") || text8.Contains("lanh tô") || text7.Contains("lintel") || text8.Contains("lintel") || text7.Contains("lanhto") || text8.Contains("lanhto"))
					{
						text = "Lintel";
					}
					else if (!text7.Contains("bổ trụ") && !text8.Contains("bổ trụ") && !text7.Contains("stiffener") && !text8.Contains("stiffener") && !text7.Contains("botru") && !text8.Contains("botru"))
					{
						if (text7.Contains("lót") || text8.Contains("lót") || text7.Contains("lean") || text8.Contains("lean") || text7.Contains("lot") || text8.Contains("lot"))
						{
							text = "LeanConcrete";
						}
						else if (!text7.Contains("đá hộc") && !text8.Contains("đá hộc") && !text7.Contains("stone") && !text8.Contains("stone") && !text7.Contains("dahoc") && !text8.Contains("dahoc"))
						{
							if (text7.Contains("đào đất") || text8.Contains("đào đất") || text7.Contains("excavation") || text8.Contains("excavation") || text7.Contains("đào móng") || text8.Contains("đào móng") || text7.Contains("daodat") || text8.Contains("daodat"))
							{
								text = "Excavation";
							}
							else if (!text7.Contains("tường gạch") && !text8.Contains("tường gạch") && !text7.Contains("brick") && !text8.Contains("brick") && !text7.Contains("tuonggach") && !text8.Contains("tuonggach"))
							{
								if (text7.Contains("vách") || text8.Contains("vách") || text7.Contains("shear wall") || text8.Contains("shear wall") || text7.Contains("vach") || text8.Contains("vach"))
								{
									text = "Wall";
								}
							}
							else
							{
								text = "BrickWall";
							}
						}
						else
						{
							text = "StoneMasonry";
						}
					}
					else
					{
						text = "StiffenerColumn";
					}
				}
				else
				{
					text = "Staircase";
				}
			}
			if (text == "Unknown")
			{
				continue;
			}
			if (!flag3)
			{
				if (flag && item is FamilyInstance { Symbol: { Family: { StructuralMaterialType: StructuralMaterialType.Steel } } })
				{
					flag3 = true;
				}
				if (!flag3 && source.Any((string kw) => SsTZ8hYbmup.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0 || HR5Z8wTWjn4.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0))
				{
					flag3 = true;
				}
			}
			if (flag3)
			{
				text = ((text == "Column") ? "SteelColumn" : "SteelBeam");
			}
			else if (text == "Floor")
			{
				if (source2.Any((string kw) => SsTZ8hYbmup.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0))
				{
					text = "Foundation";
				}
			}
			else if (text == "Beam" && source3.Any((string kw) => SsTZ8hYbmup.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				text = "Foundation";
			}
			goto IL_0398;
		}
		foreach (Rebar item2 in new FilteredElementCollector(document).OfClass(typeof(Rebar)).WhereElementIsNotElementType().Cast<Rebar>()
			.ToList())
		{
			ElementId hostId = item2.GetHostId();
			if (hostId == ElementId.InvalidElementId)
			{
				continue;
			}
			int key = hostId.bqynAg4Pog4();
			if (!dictionary2.TryGetValue(key, out var value2))
			{
				continue;
			}
			Element element2 = document.GetElement(hostId);
			CostFamilySetting value3 = null;
			string text9;
			object obj3;
			object obj4;
			if (element2 != null)
			{
				text9 = string.Empty;
				if (!(element2 is FamilyInstance { Symbol: not null } familyInstance3))
				{
					if (element2 is Floor { FloorType: var floorType })
					{
						if (floorType == null)
						{
							obj3 = null;
						}
						else
						{
							obj3 = floorType.Name;
							if (obj3 != null)
							{
								goto IL_0fdf;
							}
						}
						obj3 = string.Empty;
						goto IL_0fdf;
					}
					if (element2 is Wall { WallType: var wallType })
					{
						if (wallType != null)
						{
							obj4 = wallType.Name;
							if (obj4 != null)
							{
								goto IL_0ed5;
							}
						}
						else
						{
							obj4 = null;
						}
						obj4 = string.Empty;
						goto IL_0ed5;
					}
				}
				else
				{
					text9 = familyInstance3.Symbol.FamilyName ?? string.Empty;
				}
				goto IL_0ed7;
			}
			goto IL_0eec;
			IL_0fdf:
			text9 = (string)obj3;
			goto IL_0ed7;
			IL_0eec:
			double num3 = Am3UCiJ2jYu(item2, value3, element2);
			value2.RebarWeight += num3;
			double num4 = 0.0;
			Parameter parameter2 = ((Element)item2).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
			if (parameter2 != null && parameter2.HasValue)
			{
				num4 = parameter2.AsDouble() * 304.8;
			}
			if (num4 >= 10.0)
			{
				if (num4 > 18.0)
				{
					value2.RebarWeightD18Plus += num3;
				}
				else
				{
					value2.RebarWeightD18 += num3;
				}
			}
			else
			{
				value2.RebarWeightD10 += num3;
			}
			continue;
			IL_0ed7:
			if (!string.IsNullOrEmpty(text9))
			{
				dictionary.TryGetValue(text9, out value3);
			}
			goto IL_0eec;
			IL_0ed5:
			text9 = (string)obj4;
			goto IL_0ed7;
		}
		CostEstimationDatabase.O2ZslTSOOhd(YdsUC5fRQf8, l8NZ8Dn0hcI);
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			sLNULYDa0st();
			StatusText = $"Đã quét thành công {l8NZ8Dn0hcI.Count} cấu kiện.";
		}));
	}

	internal static bool WTIWchwTC5w5vvNXsnlP()
	{
		return zboinowTLuHQji0lqPKk == null;
	}
}
