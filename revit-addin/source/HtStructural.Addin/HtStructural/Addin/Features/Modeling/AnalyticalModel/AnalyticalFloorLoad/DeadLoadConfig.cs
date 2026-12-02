using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Autodesk.Revit.UI;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

public class DeadLoadConfig : ObservableObject
{
	private string bt3jNGtB7eb;

	private string mQ9jNhFVPvw;

	private ObservableCollection<FloorLoadLayer> NQLjNwaSxdG;

	internal static object LN5r5S62VDLd84brde8k;

	public string TenCauTao
	{
		get
		{
			return bt3jNGtB7eb;
		}
		set
		{
			bt3jNGtB7eb = value;
			OnPropertyChanged("TenCauTao");
		}
	}

	public ObservableCollection<FloorLoadLayer> Layers
	{
		get
		{
			return NQLjNwaSxdG;
		}
		set
		{
			NQLjNwaSxdG = value;
			if (NQLjNwaSxdG != null)
			{
				NQLjNwaSxdG.CollectionChanged += rTAjNTncCRh;
				foreach (FloorLoadLayer item in NQLjNwaSxdG)
				{
					item.PropertyChanged += PXIjN3TKHXK;
				}
			}
			OnPropertyChanged("Layers");
			OnPropertyChanged("TongTinhTaiTC");
			OnPropertyChanged("TongTinhTaiTT");
			OnPropertyChanged("TongTaiTC");
			OnPropertyChanged("TongTaiTT");
		}
	}

	public string AssociatedLiveLoadName
	{
		get
		{
			return mQ9jNhFVPvw;
		}
		set
		{
			mQ9jNhFVPvw = value;
			OnPropertyChanged("AssociatedLiveLoadName");
			OnPropertyChanged("TongHoatTaiTC");
			OnPropertyChanged("TongHoatTaiTT");
			OnPropertyChanged("TongTaiTC");
			OnPropertyChanged("TongTaiTT");
		}
	}

	[JsonIgnore]
	public double TongTinhTaiTC
	{
		get
		{
			if (NQLjNwaSxdG == null)
			{
				return 0.0;
			}
			return NQLjNwaSxdG.Sum((FloorLoadLayer l) => l.Load);
		}
	}

	[JsonIgnore]
	public double TongTinhTaiTT
	{
		get
		{
			if (NQLjNwaSxdG != null)
			{
				return NQLjNwaSxdG.Sum((FloorLoadLayer l) => l.DesignLoad);
			}
			return 0.0;
		}
	}

	[JsonIgnore]
	public double TongHoatTaiTC
	{
		get
		{
			if (string.IsNullOrEmpty(AssociatedLiveLoadName))
			{
				return 0.0;
			}
			return LiveLoadConfig.AJvjNrVfdBw().FirstOrDefault((LiveLoadConfig liveLoadConfig_0) => liveLoadConfig_0.TenCongNang == AssociatedLiveLoadName)?.GiaTriTieuChuan ?? 0.0;
		}
	}

	[JsonIgnore]
	public double TongHoatTaiTT
	{
		get
		{
			if (string.IsNullOrEmpty(AssociatedLiveLoadName))
			{
				return 0.0;
			}
			LiveLoadConfig liveLoadConfig2 = LiveLoadConfig.AJvjNrVfdBw().FirstOrDefault((LiveLoadConfig liveLoadConfig_0) => liveLoadConfig_0.TenCongNang == AssociatedLiveLoadName);
			if (liveLoadConfig2 == null)
			{
				return 0.0;
			}
			return liveLoadConfig2.GiaTriTieuChuan * liveLoadConfig2.HeSoVuotTai;
		}
	}

	[JsonIgnore]
	public double TongTaiTC => TongTinhTaiTC + TongHoatTaiTC;

	[JsonIgnore]
	public double TongTaiTT => TongTinhTaiTT + TongHoatTaiTT;

	public DeadLoadConfig()
	{
		NQLjNwaSxdG = new ObservableCollection<FloorLoadLayer>();
		NQLjNwaSxdG.CollectionChanged += rTAjNTncCRh;
	}

	private void rTAjNTncCRh(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (FloorLoadLayer newItem in e.NewItems)
			{
				newItem.PropertyChanged += PXIjN3TKHXK;
			}
		}
		if (e.OldItems != null)
		{
			foreach (FloorLoadLayer oldItem in e.OldItems)
			{
				oldItem.PropertyChanged -= PXIjN3TKHXK;
			}
		}
		OnPropertyChanged("Layers");
		OnPropertyChanged("TongTinhTaiTC");
		OnPropertyChanged("TongTinhTaiTT");
		OnPropertyChanged("TongTaiTC");
		OnPropertyChanged("TongTaiTT");
	}

	private void PXIjN3TKHXK(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Thickness" || e.PropertyName == "UnitWeight" || e.PropertyName == "LoadFactor" || e.PropertyName == "Load" || e.PropertyName == "DesignLoad")
		{
			OnPropertyChanged("Layers");
			OnPropertyChanged("TongTinhTaiTC");
			OnPropertyChanged("TongTinhTaiTT");
			OnPropertyChanged("TongTaiTC");
			OnPropertyChanged("TongTaiTT");
		}
	}

	public static DeadLoadConfig[] yIIjNZVpomk()
	{
		return new DeadLoadConfig[3]
		{
			new DeadLoadConfig
			{
				TenCauTao = "Sàn Căn Hộ / Hành Lang 120",
				Layers = new ObservableCollection<FloorLoadLayer>
				{
					new FloorLoadLayer
					{
						Name = "Gạch lát ceramic",
						Thickness = 10.0,
						UnitWeight = 20.0,
						LoadFactor = 1.1
					},
					new FloorLoadLayer
					{
						Name = "Vữa lót",
						Thickness = 30.0,
						UnitWeight = 18.0,
						LoadFactor = 1.3
					},
					new FloorLoadLayer
					{
						Name = "BTCT",
						Thickness = 120.0,
						UnitWeight = 25.0,
						LoadFactor = 1.1
					},
					new FloorLoadLayer
					{
						Name = "Trần thạch cao / M&E",
						Thickness = 0.0,
						UnitWeight = 0.3,
						LoadFactor = 1.1
					}
				},
				AssociatedLiveLoadName = "A2 Sảnh, phòng chờ, hành lang, cầu thang"
			},
			new DeadLoadConfig
			{
				TenCauTao = "Sàn Vệ Sinh / Ban Công 120",
				Layers = new ObservableCollection<FloorLoadLayer>
				{
					new FloorLoadLayer
					{
						Name = "Gạch lát ceramic",
						Thickness = 15.0,
						UnitWeight = 20.0,
						LoadFactor = 1.1
					},
					new FloorLoadLayer
					{
						Name = "Vữa lót",
						Thickness = 50.0,
						UnitWeight = 18.0,
						LoadFactor = 1.3
					},
					new FloorLoadLayer
					{
						Name = "BTCT",
						Thickness = 120.0,
						UnitWeight = 25.0,
						LoadFactor = 1.1
					},
					new FloorLoadLayer
					{
						Name = "Trần thạch cao / M&E",
						Thickness = 0.0,
						UnitWeight = 0.3,
						LoadFactor = 1.1
					}
				},
				AssociatedLiveLoadName = "A1.1 Sàn: Căn hộ nhà ở; phòng ngủ của nhà trẻ, nhà nghỉ, ký túc xá, bệnh viện; bếp và vệ sinh"
			},
			new DeadLoadConfig
			{
				TenCauTao = "Sàn Mái 150",
				Layers = new ObservableCollection<FloorLoadLayer>
				{
					new FloorLoadLayer
					{
						Name = "Gạch chống nóng",
						Thickness = 20.0,
						UnitWeight = 20.0,
						LoadFactor = 1.1
					},
					new FloorLoadLayer
					{
						Name = "Vữa lót bảo vệ",
						Thickness = 50.0,
						UnitWeight = 18.0,
						LoadFactor = 1.3
					},
					new FloorLoadLayer
					{
						Name = "BTCT",
						Thickness = 150.0,
						UnitWeight = 25.0,
						LoadFactor = 1.1
					}
				},
				AssociatedLiveLoadName = "I1.2 Những chỗ nghỉ ngơi"
			}
		};
	}

	private static string xVkjNPwCsgF()
	{
		try
		{
			return LoadDatabasePathSettings.HX7nAcmY3XO("FloorDeadLoad");
		}
		catch
		{
			return null;
		}
	}

	public static List<DeadLoadConfig> cHojNRlnJLg()
	{
		List<DeadLoadConfig> list = new List<DeadLoadConfig>();
		string text = xVkjNPwCsgF();
		if (!string.IsNullOrEmpty(text))
		{
			string path = Path.Combine(text, "floor_load_configs.json");
			if (File.Exists(path))
			{
				try
				{
					List<DeadLoadConfig> list2 = JsonConvert.DeserializeObject<List<DeadLoadConfig>>(File.ReadAllText(path, Encoding.UTF8));
					if (list2 != null)
					{
						list.AddRange(list2);
					}
				}
				catch
				{
					list.AddRange(yIIjNZVpomk());
				}
				return list;
			}
			list.AddRange(yIIjNZVpomk());
			kKojNJa57Hv(list);
			return list;
		}
		return list;
	}

	public static void kKojNJa57Hv(List<DeadLoadConfig> list_0)
	{
		string text = xVkjNPwCsgF();
		if (!string.IsNullOrEmpty(text))
		{
			string path = Path.Combine(text, "floor_load_configs.json");
			try
			{
				string contents = JsonConvert.SerializeObject(list_0, Formatting.Indented);
				File.WriteAllText(path, contents, Encoding.UTF8);
			}
			catch (Exception ex)
			{
				TaskDialog.Show("Loi Luu", "Khong the luu file floor_load_configs.json:\n" + ex.Message);
			}
		}
	}

	public void Save()
	{
		if (!string.IsNullOrWhiteSpace(TenCauTao))
		{
			List<DeadLoadConfig> list = cHojNRlnJLg();
			DeadLoadConfig deadLoadConfig2 = list.FirstOrDefault((DeadLoadConfig deadLoadConfig_0) => deadLoadConfig_0.TenCauTao == TenCauTao);
			if (deadLoadConfig2 != null)
			{
				list.Remove(deadLoadConfig2);
			}
			list.Add(this);
			kKojNJa57Hv(list);
		}
	}

	public void Delete()
	{
		if (!string.IsNullOrWhiteSpace(TenCauTao))
		{
			List<DeadLoadConfig> list = cHojNRlnJLg();
			DeadLoadConfig deadLoadConfig2 = list.FirstOrDefault((DeadLoadConfig deadLoadConfig_0) => deadLoadConfig_0.TenCauTao == TenCauTao);
			if (deadLoadConfig2 != null)
			{
				list.Remove(deadLoadConfig2);
				kKojNJa57Hv(list);
			}
		}
	}

	[CompilerGenerated]
	private bool wY5jNDJKkAj(LiveLoadConfig liveLoadConfig_0)
	{
		return liveLoadConfig_0.TenCongNang == AssociatedLiveLoadName;
	}

	[CompilerGenerated]
	private bool SKfjNbokuQo(LiveLoadConfig liveLoadConfig_0)
	{
		return liveLoadConfig_0.TenCongNang == AssociatedLiveLoadName;
	}

	[CompilerGenerated]
	private bool bOGjNv2Gyo6(DeadLoadConfig deadLoadConfig_0)
	{
		return deadLoadConfig_0.TenCauTao == TenCauTao;
	}

	[CompilerGenerated]
	private bool PffjNBUcF80(DeadLoadConfig deadLoadConfig_0)
	{
		return deadLoadConfig_0.TenCauTao == TenCauTao;
	}

	internal static bool yNck4u62nlWhKF5WWJ68()
	{
		return LN5r5S62VDLd84brde8k == null;
	}
}
