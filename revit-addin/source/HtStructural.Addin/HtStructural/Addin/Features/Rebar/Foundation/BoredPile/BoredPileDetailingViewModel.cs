using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

public sealed class BoredPileDetailingViewModel : ObservableObject
{
	private readonly Document GcDCqOa2obM;

	private BoredPileDetailModel mG1Cqq00nvG;

	private BoredPileMainBarLayer R18CqgGonGD;

	private BoredPileSpiralZone VYUCqau9L5U;

	private BoredPileCageSegment sfWCqKZR2U5;

	private BoredPilePreviewScene OXWCqEoxGps;

	private BoredPilePreviewScene E8CCq4yATdx;

	private string aoJCqoHPKHS = "Zones";

	private string bWqCqkdcZIh = "Canvas sẵn sàng · chưa tạo Rebar";

	private bool FT9CqAgbYTj;

	[CompilerGenerated]
	private readonly ObservableCollection<BoredPileDetailModel> gJsCqF66wit;

	[CompilerGenerated]
	private readonly ObservableCollection<BoredPileCageSegment> bqrCqYCoS1s;

	[CompilerGenerated]
	private readonly ObservableCollection<BoredPileValidationItem> TjGCqdWT0g9;

	[CompilerGenerated]
	private readonly ObservableCollection<double> qF4CqpOHBlH;

	[CompilerGenerated]
	private readonly ObservableCollection<string> Wi1Cqtw4T3I = new ObservableCollection<string> { "Xen giữa thép cơ sở", "Chia đều toàn vòng", "Cùng vị trí thép cơ sở" };

	[CompilerGenerated]
	private readonly ICommand mb7CqzMpdjl;

	[CompilerGenerated]
	private readonly ICommand HGlCgVC1Po9;

	[CompilerGenerated]
	private readonly ICommand HUpCgnJ2VsF;

	[CompilerGenerated]
	private readonly ICommand vXnCgs8L2yG;

	[CompilerGenerated]
	private readonly ICommand F85CgHoeoYe;

	[CompilerGenerated]
	private readonly ICommand JmqCgUlUO7W;

	[CompilerGenerated]
	private readonly ICommand RZPCgLML3FC;

	[CompilerGenerated]
	private readonly ICommand wrKCgCKsvY1;

	[CompilerGenerated]
	private readonly ICommand zHvCgi9OcKL;

	[CompilerGenerated]
	private readonly ICommand OrKCgefRtkl;

	[CompilerGenerated]
	private readonly ICommand kMlCglJchlZ;

	[CompilerGenerated]
	private readonly ICommand RKDCgMPuoLn;

	internal static object YlnVilwdJoMCoqkGJn6b;

	public ObservableCollection<BoredPileDetailModel> Piles
	{
		[CompilerGenerated]
		get
		{
			return gJsCqF66wit;
		}
	}

	public ObservableCollection<BoredPileCageSegment> CageSegments
	{
		[CompilerGenerated]
		get
		{
			return bqrCqYCoS1s;
		}
	}

	public ObservableCollection<BoredPileValidationItem> ValidationItems
	{
		[CompilerGenerated]
		get
		{
			return TjGCqdWT0g9;
		}
	}

	public ObservableCollection<double> DiameterOptions
	{
		[CompilerGenerated]
		get
		{
			return qF4CqpOHBlH;
		}
	}

	public ObservableCollection<string> ArrangementOptions
	{
		[CompilerGenerated]
		get
		{
			return Wi1Cqtw4T3I;
		}
	}

	public ICommand SelectModeCommand
	{
		[CompilerGenerated]
		get
		{
			return mb7CqzMpdjl;
		}
	}

	public ICommand SetStationPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return HGlCgVC1Po9;
		}
	}

	public ICommand AddMainLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return HUpCgnJ2VsF;
		}
	}

	public ICommand RemoveMainLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return vXnCgs8L2yG;
		}
	}

	public ICommand AddSpiralZoneCommand
	{
		[CompilerGenerated]
		get
		{
			return F85CgHoeoYe;
		}
	}

	public ICommand RemoveSpiralZoneCommand
	{
		[CompilerGenerated]
		get
		{
			return JmqCgUlUO7W;
		}
	}

	public ICommand SyncSpiralWithSegmentsCommand
	{
		[CompilerGenerated]
		get
		{
			return RZPCgLML3FC;
		}
	}

	public ICommand SaveSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return wrKCgCKsvY1;
		}
	}

	public ICommand LoadSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return zHvCgi9OcKL;
		}
	}

	public ICommand ApproveCanvasCommand
	{
		[CompilerGenerated]
		get
		{
			return OrKCgefRtkl;
		}
	}

	public ICommand CreateRebarsCommand
	{
		[CompilerGenerated]
		get
		{
			return kMlCglJchlZ;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return RKDCgMPuoLn;
		}
	}

	public BoredPileDetailModel SelectedPile
	{
		get
		{
			return mG1Cqq00nvG;
		}
		set
		{
			if (mG1Cqq00nvG == value)
			{
				return;
			}
			GmCCqDrMEkG(mG1Cqq00nvG);
			mG1Cqq00nvG = value;
			lv3CqJ5Nuo4(mG1Cqq00nvG);
			OnPropertyChanged("SelectedPile");
			OnPropertyChanged("Model");
			BoredPileDetailModel boredPileDetailModel = mG1Cqq00nvG;
			object obj;
			if (boredPileDetailModel == null)
			{
				obj = null;
			}
			else
			{
				obj = boredPileDetailModel.MainBarLayers.FirstOrDefault((BoredPileMainBarLayer x) => !x.IsBase);
				if (obj != null)
				{
					goto IL_005d;
				}
			}
			obj = mG1Cqq00nvG?.MainBarLayers.FirstOrDefault();
			goto IL_005d;
			IL_005d:
			SelectedMainBarLayer = (BoredPileMainBarLayer)obj;
			SelectedSpiralZone = mG1Cqq00nvG?.SpiralZones.FirstOrDefault();
			xpgCqwb1ccn();
		}
	}

	public BoredPileDetailModel Model => SelectedPile;

	public BoredPileMainBarLayer SelectedMainBarLayer
	{
		get
		{
			return R18CqgGonGD;
		}
		set
		{
			if (R18CqgGonGD == value)
			{
				return;
			}
			R18CqgGonGD = value;
			OnPropertyChanged("SelectedMainBarLayer");
			object obj;
			if (value == null)
			{
				obj = null;
			}
			else
			{
				obj = value.Id;
				if (obj != null)
				{
					goto IL_0029;
				}
			}
			obj = "";
			goto IL_0029;
			IL_0029:
			gtaCqrDED3a((string)obj);
		}
	}

	public BoredPileSpiralZone SelectedSpiralZone
	{
		get
		{
			return VYUCqau9L5U;
		}
		set
		{
			if (VYUCqau9L5U == value)
			{
				return;
			}
			VYUCqau9L5U = value;
			OnPropertyChanged("SelectedSpiralZone");
			if (!(CurrentMode == "Spiral"))
			{
				return;
			}
			object obj;
			if (value != null)
			{
				obj = value.Id;
				if (obj != null)
				{
					goto IL_0045;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0045;
			IL_0045:
			gtaCqrDED3a((string)obj);
		}
	}

	public BoredPileCageSegment SelectedCageSegment
	{
		get
		{
			return sfWCqKZR2U5;
		}
		set
		{
			if (sfWCqKZR2U5 != value)
			{
				sfWCqKZR2U5 = value;
				OnPropertyChanged("SelectedCageSegment");
				if (value != null)
				{
					gtaCqrDED3a((value.Number > 1) ? $"JOINT_{value.Number - 1}" : value.LayerId);
				}
			}
		}
	}

	public BoredPilePreviewScene ElevationScene
	{
		get
		{
			return OXWCqEoxGps;
		}
		private set
		{
			OXWCqEoxGps = value;
			OnPropertyChanged("ElevationScene");
		}
	}

	public BoredPilePreviewScene SectionScene
	{
		get
		{
			return E8CCq4yATdx;
		}
		private set
		{
			E8CCq4yATdx = value;
			OnPropertyChanged("SectionScene");
		}
	}

	public string CurrentMode
	{
		get
		{
			return aoJCqoHPKHS;
		}
		set
		{
			string text = ((!string.IsNullOrWhiteSpace(value)) ? value : "General");
			if (!(aoJCqoHPKHS == text))
			{
				aoJCqoHPKHS = text;
				OnPropertyChanged("CurrentMode");
				OnPropertyChanged("IsGeneralMode");
				OnPropertyChanged("IsMainMode");
				OnPropertyChanged("IsDowelMode");
				OnPropertyChanged("IsZonesMode");
				OnPropertyChanged("IsSpiralMode");
				OnPropertyChanged("IsAccessoriesMode");
				OnPropertyChanged("IsCutMode");
				uygCq6Zu2os();
			}
		}
	}

	public bool IsGeneralMode => CurrentMode == "General";

	public bool IsMainMode => CurrentMode == "Main";

	public bool IsDowelMode => CurrentMode == "Dowel";

	public bool IsZonesMode => CurrentMode == "Zones";

	public bool IsSpiralMode => CurrentMode == "Spiral";

	public bool IsAccessoriesMode => CurrentMode == "Accessories";

	public bool IsCutMode => CurrentMode == "Cut";

	public string StatusMessage
	{
		get
		{
			return bWqCqkdcZIh;
		}
		private set
		{
			bWqCqkdcZIh = value ?? "";
			OnPropertyChanged("StatusMessage");
		}
	}

	public string ConfigPath
	{
		get
		{
			if (Model != null)
			{
				return BoredPileConfigStorage.l8ACg0AV2Je(Model.HostMark);
			}
			return "";
		}
	}

	public BoredPileDetailingViewModel(IEnumerable<BoredPileDetailModel> ienumerable_0, IEnumerable<double> ienumerable_1 = null, Document document_1 = null)
	{
		GcDCqOa2obM = document_1;
		gJsCqF66wit = new ObservableCollection<BoredPileDetailModel>(ienumerable_0 ?? Enumerable.Empty<BoredPileDetailModel>());
		if (Piles.Count == 0)
		{
			Piles.Add(BoredPileDetailModel.CreateDefault());
		}
		bqrCqYCoS1s = new ObservableCollection<BoredPileCageSegment>();
		TjGCqdWT0g9 = new ObservableCollection<BoredPileValidationItem>();
		double[] source = new double[14]
		{
			6.0, 8.0, 10.0, 12.0, 14.0, 16.0, 18.0, 20.0, 22.0, 25.0,
			28.0, 32.0, 36.0, 40.0
		};
		qF4CqpOHBlH = new ObservableCollection<double>((ienumerable_1 != null && ienumerable_1.Any()) ? ienumerable_1.OrderBy((double d) => d).ToList() : source.ToList());
		mb7CqzMpdjl = new RelayCommand((object object_2) =>
		{
			CurrentMode = Convert.ToString(object_2) ?? "General";
		});
		HGlCgVC1Po9 = new RelayCommand((object object_2) =>
		{
			if (Model != null)
			{
				switch (Convert.ToString(object_2))
				{
				case "Mid":
					Model.SectionStationMm = Math.Round(Model.LengthMm / 2.0 / 100.0) * 100.0;
					break;
				case "Bottom":
					Model.SectionStationMm = Math.Max(0.0, Model.LengthMm - Model.CageBottomClearanceMm);
					break;
				case "Top":
					Model.SectionStationMm = 0.0;
					break;
				}
			}
		});
		HUpCgnJ2VsF = new RelayCommand((object object_2) =>
		{
			PNlCqjvOTHv();
		});
		vXnCgs8L2yG = new RelayCommand((object object_2) =>
		{
			dSyCqNGEXqC();
		}, (object object_2) => SelectedMainBarLayer != null && !SelectedMainBarLayer.IsBase);
		F85CgHoeoYe = new RelayCommand((object object_2) =>
		{
			VvxCqcBWTc8();
		});
		JmqCgUlUO7W = new RelayCommand((object object_2) =>
		{
			kpDCqTpCakK();
		}, (object object_2) => SelectedSpiralZone != null);
		RZPCgLML3FC = new RelayCommand((object object_2) =>
		{
			HlCCq34Wwo0();
		});
		wrKCgCKsvY1 = new RelayCommand((object object_2) =>
		{
			bgYCqZ0xsRs();
		});
		zHvCgi9OcKL = new RelayCommand((object object_2) =>
		{
			BZaCqP4f4a8();
		});
		OrKCgefRtkl = new RelayCommand((object object_2) =>
		{
			koICqRktWgi();
		});
		kMlCglJchlZ = new RelayCommand((object object_2) =>
		{
			koICqRktWgi();
		});
		RKDCgMPuoLn = new RelayCommand((object p) =>
		{
			(p as Window)?.Close();
		});
		SelectedPile = Piles[0];
	}

	public void tAJCqxOM2hs(double double_0, double double_1, double double_2)
	{
		BoredPilePreviewScene elevationScene = ElevationScene;
		object obj;
		if (elevationScene != null)
		{
			obj = elevationScene.vVDCOKbCESH(double_0, double_1, 20.0, double_2);
			if (obj != null)
			{
				goto IL_002a;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_002a;
		IL_002a:
		string oTfRjHTbXWS = (string)obj;
		if (string.IsNullOrEmpty(oTfRjHTbXWS))
		{
			return;
		}
		BoredPileMainBarLayer boredPileMainBarLayer = Model?.MainBarLayers.FirstOrDefault((BoredPileMainBarLayer item) => item.Id == oTfRjHTbXWS);
		if (boredPileMainBarLayer != null)
		{
			SelectedMainBarLayer = boredPileMainBarLayer;
			CurrentMode = (boredPileMainBarLayer.IsBase ? "Main" : "Zones");
			return;
		}
		BoredPileSpiralZone boredPileSpiralZone = Model?.SpiralZones.FirstOrDefault((BoredPileSpiralZone item) => item.Id == oTfRjHTbXWS);
		if (boredPileSpiralZone == null)
		{
			if (oTfRjHTbXWS == "DOWEL" || oTfRjHTbXWS == "CAP" || oTfRjHTbXWS == "ACCESSORIES")
			{
				CurrentMode = "General";
			}
			gtaCqrDED3a(oTfRjHTbXWS);
		}
		else
		{
			SelectedSpiralZone = boredPileSpiralZone;
			CurrentMode = "Spiral";
		}
	}

	public void VdFCqmtmQaF(double double_0)
	{
		if (Model != null)
		{
			double val = (double_0 - 75.0) / 780.0;
			val = Math.Max(0.0, Math.Min(1.0, val));
			Model.SectionStationMm = Math.Round(val * Model.LengthMm / 50.0) * 50.0;
		}
	}

	private void PNlCqjvOTHv()
	{
		if (Model != null)
		{
			BoredPileMainBarLayer boredPileMainBarLayer = Model.MainBarLayers.FirstOrDefault((BoredPileMainBarLayer x) => x.IsBase);
			int num = boredPileMainBarLayer?.Quantity ?? 9;
			double angleOffsetDeg = 360.0 / (2.0 * (double)Math.Max(1, num));
			BoredPileMainBarLayer boredPileMainBarLayer2 = new BoredPileMainBarLayer
			{
				Name = $"Tăng cường TC{Enumerable.Count(Model.MainBarLayers, (BoredPileMainBarLayer x) => !x.IsBase) + 1}",
				Kind = BoredPileLayerKind.Additional,
				Quantity = num,
				DiameterMm = (boredPileMainBarLayer?.DiameterMm ?? 16.0),
				StartMm = 0.0,
				EndMm = Math.Min(Model.LengthMm, 10000.0),
				Arrangement = "Xen giữa thép cơ sở",
				AngleOffsetDeg = angleOffsetDeg
			};
			Model.MainBarLayers.Add(boredPileMainBarLayer2);
			SelectedMainBarLayer = boredPileMainBarLayer2;
			jlvCqhZOskC();
		}
	}

	private void dSyCqNGEXqC()
	{
		if (Model != null && SelectedMainBarLayer != null && !SelectedMainBarLayer.IsBase)
		{
			Model.MainBarLayers.Remove(SelectedMainBarLayer);
			SelectedMainBarLayer = Model.MainBarLayers.FirstOrDefault((BoredPileMainBarLayer x) => !x.IsBase) ?? Model.MainBarLayers.FirstOrDefault();
		}
	}

	private void VvxCqcBWTc8()
	{
		if (Model != null)
		{
			double val = ((Model.SpiralZones.Count != 0) ? Model.SpiralZones.Max((BoredPileSpiralZone x) => x.EndMm) : 0.0);
			BoredPileSpiralZone boredPileSpiralZone = new BoredPileSpiralZone
			{
				Name = $"Đai Đ{Model.SpiralZones.Count + 1}",
				StartMm = Math.Min(val, Model.LengthMm),
				EndMm = Model.LengthMm,
				DiameterMm = 10.0,
				SpacingMm = 300.0
			};
			Model.SpiralZones.Add(boredPileSpiralZone);
			SelectedSpiralZone = boredPileSpiralZone;
		}
	}

	private void kpDCqTpCakK()
	{
		if (Model != null && SelectedSpiralZone != null)
		{
			Model.SpiralZones.Remove(SelectedSpiralZone);
			SelectedSpiralZone = Model.SpiralZones.FirstOrDefault();
		}
	}

	public void HlCCq34Wwo0()
	{
		if (Model == null)
		{
			return;
		}
		IReadOnlyList<BoredPileCageSegment> readOnlyList = BoredPileCageCalculator.KrEC7Ij4fn9(Model);
		if (readOnlyList.Count != 0)
		{
			Model.SpiralZones.Clear();
			double a = 0.0;
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				double num = ((i == readOnlyList.Count - 1) ? Math.Max(0.0, Model.LengthMm - Model.CageBottomClearanceMm) : readOnlyList[i].EndMm);
				double spacingMm = ((i >= 2) ? ((i >= 4) ? 300 : 200) : 150);
				Model.SpiralZones.Add(new BoredPileSpiralZone
				{
					Id = $"D{i + 1}",
					Name = $"Đai Đ{i + 1}",
					StartMm = Math.Round(a),
					EndMm = Math.Round(num),
					DiameterMm = 10.0,
					SpacingMm = spacingMm
				});
				a = num;
			}
			SelectedSpiralZone = Model.SpiralZones.FirstOrDefault();
			StatusMessage = "Đã đồng bộ phân vùng đai khớp với các đoạn lồng.";
		}
	}

	private void bgYCqZ0xsRs()
	{
		if (Model == null)
		{
			return;
		}
		try
		{
			BoredPileConfigStorage.Save(Model);
			StatusMessage = "Đã lưu cấu hình Canvas.";
			OnPropertyChanged("ConfigPath");
		}
		catch (Exception ex)
		{
			StatusMessage = "Không lưu được cấu hình: " + ex.Message;
		}
	}

	private void BZaCqP4f4a8()
	{
		if (Model == null)
		{
			return;
		}
		BoredPileDetailModel boredPileDetailModel = BoredPileConfigStorage.Load(Model.HostMark);
		if (boredPileDetailModel != null)
		{
			int num = Piles.IndexOf(Model);
			if (num < 0)
			{
				num = 0;
			}
			Piles[num] = boredPileDetailModel;
			SelectedPile = boredPileDetailModel;
			StatusMessage = "Đã nạp cấu hình Canvas.";
		}
		else
		{
			StatusMessage = "Chưa có cấu hình đã lưu cho cọc này.";
		}
	}

	private void koICqRktWgi()
	{
		if (Model == null)
		{
			return;
		}
		BoredPileValidationItem eRksZsCqCAOOUOD03VF8 = ValidationItems.FirstOrDefault((BoredPileValidationItem x) => !x.IsValid);
		if (eRksZsCqCAOOUOD03VF8 == null)
		{
			if (GcDCqOa2obM == null)
			{
				StatusMessage = "Không tìm thấy phiên làm việc Revit Document.";
				return;
			}
			Element element = GcDCqOa2obM.GetElement(new ElementId(Model.HostElementId));
			if (element != null)
			{
				try
				{
					using Transaction transaction = new Transaction(GcDCqOa2obM, "Bố trí thép cọc " + Model.HostMark);
					transaction.Start();
					(int, int, int, int, int, int, int) tuple = BoredPileRebarCreator.qauCgmx2Hqw(GcDCqOa2obM, Model, element);
					transaction.Commit();
					if (tuple.Item1 != 0 || tuple.Item2 != 0 || (tuple.Item5 <= 0 && tuple.Item6 <= 0))
					{
						string value = ((tuple.Item7 <= 0) ? "" : $", {tuple.Item7} thanh giữ ống");
						StatusMessage = $"Đã tạo thành công {tuple.Item1} thanh thép chủ, {tuple.Item2} vùng đai, {tuple.Item3} vành thép giá, {tuple.Item4} thanh treo{value}, {tuple.Item5} ống siêu âm và {tuple.Item6} con kê bê tông!";
					}
					else
					{
						StatusMessage = $"Đã tạo {tuple.Item5} ống siêu âm và {tuple.Item6} con kê. Chưa tạo được Rebar do Family cọc chưa bật 'Can Host Rebar' hoặc thiếu RebarBarType.";
					}
					return;
				}
				catch (Exception ex)
				{
					StatusMessage = "Lỗi khi tạo cốt thép: " + ex.Message;
					return;
				}
			}
			StatusMessage = $"Không tìm thấy cọc Host Id: {Model.HostElementId}.";
		}
		else
		{
			StatusMessage = "Chưa thể tạo thép: " + eRksZsCqCAOOUOD03VF8.Message;
		}
	}

	private void lv3CqJ5Nuo4(BoredPileDetailModel boredPileDetailModel_1)
	{
		if (boredPileDetailModel_1 == null)
		{
			return;
		}
		boredPileDetailModel_1.PropertyChanged += wrnCqBuvMrc;
		boredPileDetailModel_1.MainBarLayers.CollectionChanged += xMaCqbNPLCE;
		boredPileDetailModel_1.SpiralZones.CollectionChanged += KPNCqv6f5P5;
		foreach (BoredPileMainBarLayer mainBarLayer in boredPileDetailModel_1.MainBarLayers)
		{
			mainBarLayer.PropertyChanged += DhLCqGgXS9r;
		}
		foreach (BoredPileSpiralZone spiralZone in boredPileDetailModel_1.SpiralZones)
		{
			spiralZone.PropertyChanged += DhLCqGgXS9r;
		}
	}

	private void GmCCqDrMEkG(BoredPileDetailModel boredPileDetailModel_1)
	{
		if (boredPileDetailModel_1 == null)
		{
			return;
		}
		boredPileDetailModel_1.PropertyChanged -= wrnCqBuvMrc;
		boredPileDetailModel_1.MainBarLayers.CollectionChanged -= xMaCqbNPLCE;
		boredPileDetailModel_1.SpiralZones.CollectionChanged -= KPNCqv6f5P5;
		foreach (BoredPileMainBarLayer mainBarLayer in boredPileDetailModel_1.MainBarLayers)
		{
			mainBarLayer.PropertyChanged -= DhLCqGgXS9r;
		}
		foreach (BoredPileSpiralZone spiralZone in boredPileDetailModel_1.SpiralZones)
		{
			spiralZone.PropertyChanged -= DhLCqGgXS9r;
		}
	}

	private void xMaCqbNPLCE(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			foreach (BoredPileMainBarLayer oldItem in e.OldItems)
			{
				oldItem.PropertyChanged -= DhLCqGgXS9r;
			}
		}
		if (e.NewItems != null)
		{
			foreach (BoredPileMainBarLayer newItem in e.NewItems)
			{
				newItem.PropertyChanged += DhLCqGgXS9r;
			}
		}
		xpgCqwb1ccn();
	}

	private void KPNCqv6f5P5(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			foreach (BoredPileSpiralZone oldItem in e.OldItems)
			{
				oldItem.PropertyChanged -= DhLCqGgXS9r;
			}
		}
		if (e.NewItems != null)
		{
			foreach (BoredPileSpiralZone newItem in e.NewItems)
			{
				newItem.PropertyChanged += DhLCqGgXS9r;
			}
		}
		xpgCqwb1ccn();
	}

	private void wrnCqBuvMrc(object sender, PropertyChangedEventArgs e)
	{
		xpgCqwb1ccn();
	}

	private void DhLCqGgXS9r(object sender, PropertyChangedEventArgs e)
	{
		xpgCqwb1ccn();
	}

	private void jlvCqhZOskC()
	{
		if (Model == null)
		{
			return;
		}
		int val = Model.MainBarLayers.FirstOrDefault((BoredPileMainBarLayer x) => x.IsBase)?.Quantity ?? 9;
		double num = 360.0 / (double)Math.Max(1, val);
		int num2 = 0;
		foreach (BoredPileMainBarLayer item in Model.MainBarLayers.Where((BoredPileMainBarLayer x) => !x.IsBase))
		{
			if (string.IsNullOrEmpty(item.Arrangement) || item.Arrangement == "Xen giữa thép cơ sở" || item.Arrangement.Contains("Xen giữa"))
			{
				double value = num / 2.0 + (double)num2 * (num / 4.0);
				item.AngleOffsetDeg = Math.Round(value, 1);
				num2++;
			}
			else if (item.Arrangement == "Chia đều toàn vòng" || item.Arrangement == "Cùng vị trí thép cơ sở")
			{
				item.AngleOffsetDeg = 0.0;
			}
		}
	}

	private void xpgCqwb1ccn()
	{
		if (FT9CqAgbYTj || Model == null)
		{
			return;
		}
		FT9CqAgbYTj = true;
		try
		{
			jlvCqhZOskC();
			BoredPileMainBarLayer boredPileMainBarLayer = Model.MainBarLayers.FirstOrDefault((BoredPileMainBarLayer x) => x.IsBase);
			if (boredPileMainBarLayer != null && Math.Abs(boredPileMainBarLayer.EndMm - Model.LengthMm) > 0.5)
			{
				boredPileMainBarLayer.EndMm = Model.LengthMm;
			}
			foreach (BoredPileMainBarLayer mainBarLayer in Model.MainBarLayers)
			{
				if (mainBarLayer.IsBase)
				{
					mainBarLayer.EndMm = Model.LengthMm;
				}
				else if (mainBarLayer.EndMm > Model.LengthMm)
				{
					mainBarLayer.EndMm = Model.LengthMm;
				}
				if (mainBarLayer.StartMm >= mainBarLayer.EndMm)
				{
					mainBarLayer.StartMm = 0.0;
				}
			}
			if (!(Model.SectionStationMm <= Model.LengthMm))
			{
				Model.SectionStationMm = Model.LengthMm;
			}
			BoredPileCageCalculator.eAXC7y2ipSL(Model);
			string string_ = eH5CqQy4yNu();
			ElevationScene = BoredPilePreviewBuilder.cU8C75Eo7kZ(Model, string_);
			SectionScene = BoredPilePreviewBuilder.BpiC7uIZw0k(Model, string_);
			CageSegments.Clear();
			foreach (BoredPileCageSegment item in BoredPileCageCalculator.KrEC7Ij4fn9(Model))
			{
				CageSegments.Add(item);
			}
			ValidationItems.Clear();
			foreach (BoredPileValidationItem item2 in BoredPileCageCalculator.Validate(Model))
			{
				ValidationItems.Add(item2);
			}
			BoredPileValidationItem eRksZsCqCAOOUOD03VF8 = ValidationItems.FirstOrDefault((BoredPileValidationItem x) => !x.IsValid);
			StatusMessage = ((eRksZsCqCAOOUOD03VF8 != null) ? ("Dữ liệu cần kiểm tra: " + eRksZsCqCAOOUOD03VF8.Message) : "Canvas hợp lệ · chưa tạo Rebar");
			OnPropertyChanged("ConfigPath");
		}
		catch (Exception ex)
		{
			StatusMessage = "Không dựng được Canvas: " + ex.Message;
		}
		finally
		{
			FT9CqAgbYTj = false;
		}
	}

	private string eH5CqQy4yNu()
	{
		if (IsDowelMode)
		{
			return "DOWEL";
		}
		object obj;
		if (IsSpiralMode)
		{
			BoredPileSpiralZone selectedSpiralZone = SelectedSpiralZone;
			if (selectedSpiralZone == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedSpiralZone.Id;
				if (obj != null)
				{
					goto IL_003a;
				}
			}
			obj = "";
			goto IL_003a;
		}
		if (IsCutMode && SelectedCageSegment != null)
		{
			if (SelectedCageSegment.Number <= 1)
			{
				return SelectedCageSegment.LayerId;
			}
			return $"JOINT_{SelectedCageSegment.Number - 1}";
		}
		BoredPileMainBarLayer selectedMainBarLayer = SelectedMainBarLayer;
		object obj2;
		if (selectedMainBarLayer == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedMainBarLayer.Id;
			if (obj2 != null)
			{
				goto IL_005c;
			}
		}
		obj2 = "";
		goto IL_005c;
		IL_005c:
		return (string)obj2;
		IL_003a:
		return (string)obj;
	}

	private void uygCq6Zu2os()
	{
		gtaCqrDED3a(eH5CqQy4yNu());
	}

	private void gtaCqrDED3a(string string_2)
	{
		ElevationScene?.YvWCOgIkSlq(string_2);
		SectionScene?.YvWCOgIkSlq(string_2);
	}

	[CompilerGenerated]
	private void LCHCqXZ47le(object object_2)
	{
		CurrentMode = Convert.ToString(object_2) ?? "General";
	}

	[CompilerGenerated]
	private void EX6Cq0EZR01(object object_2)
	{
		if (Model != null)
		{
			switch (Convert.ToString(object_2))
			{
			case "Mid":
				Model.SectionStationMm = Math.Round(Model.LengthMm / 2.0 / 100.0) * 100.0;
				break;
			case "Bottom":
				Model.SectionStationMm = Math.Max(0.0, Model.LengthMm - Model.CageBottomClearanceMm);
				break;
			case "Top":
				Model.SectionStationMm = 0.0;
				break;
			}
		}
	}

	[CompilerGenerated]
	private void a8oCq2kZ7BS(object object_2)
	{
		PNlCqjvOTHv();
	}

	[CompilerGenerated]
	private void wohCqffwfak(object object_2)
	{
		dSyCqNGEXqC();
	}

	[CompilerGenerated]
	private bool Lj2CqIOeANh(object object_2)
	{
		if (SelectedMainBarLayer != null)
		{
			return !SelectedMainBarLayer.IsBase;
		}
		return false;
	}

	[CompilerGenerated]
	private void c9OCqyc31f6(object object_2)
	{
		VvxCqcBWTc8();
	}

	[CompilerGenerated]
	private void pGZCqS1Bcy5(object object_2)
	{
		kpDCqTpCakK();
	}

	[CompilerGenerated]
	private bool hKQCqWFXWdd(object object_2)
	{
		return SelectedSpiralZone != null;
	}

	[CompilerGenerated]
	private void rPwCq8huxTr(object object_2)
	{
		HlCCq34Wwo0();
	}

	[CompilerGenerated]
	private void QlvCq5K4BnX(object object_2)
	{
		bgYCqZ0xsRs();
	}

	[CompilerGenerated]
	private void rTpCqukX1je(object object_2)
	{
		BZaCqP4f4a8();
	}

	[CompilerGenerated]
	private void e3DCq1FyI19(object object_2)
	{
		koICqRktWgi();
	}

	[CompilerGenerated]
	private void dmVCq74umff(object object_2)
	{
		koICqRktWgi();
	}

	internal static bool WVCVPxwdDZ0jlXX2sd68()
	{
		return YlnVilwdJoMCoqkGJn6b == null;
	}
}
