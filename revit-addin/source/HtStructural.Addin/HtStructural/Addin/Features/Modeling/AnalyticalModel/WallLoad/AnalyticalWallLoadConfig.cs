using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.UI;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

public class AnalyticalWallLoadConfig : ObservableObject
{
	private string _tenCauTao = "Tuong 200 trat 2 mat";

	private string _loaiCauTao = "TuongXay";

	private double _manualAreaLoad;

	private double _dayGachMem = 200.0;

	private double _trongLuongRiengGach = 18.0;

	private double _heSoVuotTaiGach = 1.3;

	private double _dayVuaTrat = 30.0;

	private double _trongLuongRiengVua = 18.0;

	private double _heSoVuotTaiVua = 1.1;

	internal static object z6q72nQYyG5If0veJXQt;

	public string TenCauTao
	{
		get
		{
			return _tenCauTao;
		}
		set
		{
			_tenCauTao = value;
			OnPropertyChanged("TenCauTao");
		}
	}

	public string LoaiCauTao
	{
		get
		{
			return _loaiCauTao;
		}
		set
		{
			_loaiCauTao = value;
			OnPropertyChanged("LoaiCauTao");
			OnPropertyChanged("CalculatedLoad");
		}
	}

	public double ManualAreaLoad
	{
		get
		{
			return _manualAreaLoad;
		}
		set
		{
			_manualAreaLoad = value;
			OnPropertyChanged("ManualAreaLoad");
			OnPropertyChanged("CalculatedLoad");
		}
	}

	public double DayGachMem
	{
		get
		{
			return _dayGachMem;
		}
		set
		{
			_dayGachMem = value;
			OnPropertyChanged("DayGachMem");
			OnPropertyChanged("CalculatedLoad");
		}
	}

	public double TrongLuongRiengGach
	{
		get
		{
			return _trongLuongRiengGach;
		}
		set
		{
			_trongLuongRiengGach = value;
			OnPropertyChanged("TrongLuongRiengGach");
			OnPropertyChanged("CalculatedLoad");
		}
	}

	public double HeSoVuotTaiGach
	{
		get
		{
			return _heSoVuotTaiGach;
		}
		set
		{
			_heSoVuotTaiGach = value;
			OnPropertyChanged("HeSoVuotTaiGach");
			OnPropertyChanged("CalculatedLoad");
		}
	}

	public double DayVuaTrat
	{
		get
		{
			return _dayVuaTrat;
		}
		set
		{
			_dayVuaTrat = value;
			OnPropertyChanged("DayVuaTrat");
			OnPropertyChanged("CalculatedLoad");
		}
	}

	public double TrongLuongRiengVua
	{
		get
		{
			return _trongLuongRiengVua;
		}
		set
		{
			_trongLuongRiengVua = value;
			OnPropertyChanged("TrongLuongRiengVua");
			OnPropertyChanged("CalculatedLoad");
		}
	}

	public double HeSoVuotTaiVua
	{
		get
		{
			return _heSoVuotTaiVua;
		}
		set
		{
			_heSoVuotTaiVua = value;
			OnPropertyChanged("HeSoVuotTaiVua");
			OnPropertyChanged("CalculatedLoad");
		}
	}

	[JsonIgnore]
	public double CalculatedLoad => GetAreaLoad();

	public double GetAreaLoad()
	{
		if ((!(LoaiCauTao == "TuNhap") && !(LoaiCauTao == "VachKinh") && !(LoaiCauTao == "LanCan")) || ManualAreaLoad <= 0.0)
		{
			double num = DayGachMem / 1000.0 * TrongLuongRiengGach * HeSoVuotTaiGach;
			double num2 = DayVuaTrat / 1000.0 * TrongLuongRiengVua * HeSoVuotTaiVua;
			return Math.Round(num + num2, 2);
		}
		return Math.Round(ManualAreaLoad, 2);
	}

	public double GetAreaLoadTC()
	{
		if ((!(LoaiCauTao == "TuNhap") && !(LoaiCauTao == "VachKinh") && !(LoaiCauTao == "LanCan")) || !(ManualAreaLoad > 0.0))
		{
			double num = DayGachMem / 1000.0 * TrongLuongRiengGach;
			double num2 = DayVuaTrat / 1000.0 * TrongLuongRiengVua;
			return Math.Round(num + num2, 2);
		}
		double num3 = ((!(HeSoVuotTaiGach <= 0.0)) ? HeSoVuotTaiGach : 1.2);
		return Math.Round(ManualAreaLoad / num3, 2);
	}

	public override string ToString()
	{
		return TenCauTao;
	}

	public static AnalyticalWallLoadConfig[] GetDefaultConfigs()
	{
		return new AnalyticalWallLoadConfig[5]
		{
			new AnalyticalWallLoadConfig
			{
				TenCauTao = "Tuong xay 220",
				LoaiCauTao = "TuongXay",
				DayGachMem = 220.0,
				DayVuaTrat = 30.0,
				TrongLuongRiengGach = 18.0,
				TrongLuongRiengVua = 18.0,
				HeSoVuotTaiGach = 1.3,
				HeSoVuotTaiVua = 1.1
			},
			new AnalyticalWallLoadConfig
			{
				TenCauTao = "Tuong xay 200",
				LoaiCauTao = "TuongXay",
				DayGachMem = 200.0,
				DayVuaTrat = 30.0,
				TrongLuongRiengGach = 18.0,
				TrongLuongRiengVua = 18.0,
				HeSoVuotTaiGach = 1.3,
				HeSoVuotTaiVua = 1.1
			},
			new AnalyticalWallLoadConfig
			{
				TenCauTao = "Tuong xay 110",
				LoaiCauTao = "TuongXay",
				DayGachMem = 110.0,
				DayVuaTrat = 30.0,
				TrongLuongRiengGach = 18.0,
				TrongLuongRiengVua = 18.0,
				HeSoVuotTaiGach = 1.3,
				HeSoVuotTaiVua = 1.1
			},
			new AnalyticalWallLoadConfig
			{
				TenCauTao = "Lan Can",
				LoaiCauTao = "LanCan",
				ManualAreaLoad = 0.5,
				DayGachMem = 0.0,
				DayVuaTrat = 0.0,
				TrongLuongRiengGach = 0.0,
				TrongLuongRiengVua = 0.0,
				HeSoVuotTaiGach = 1.0,
				HeSoVuotTaiVua = 1.0
			},
			new AnalyticalWallLoadConfig
			{
				TenCauTao = "Vach Kinh",
				LoaiCauTao = "VachKinh",
				ManualAreaLoad = 0.5,
				DayGachMem = 0.0,
				DayVuaTrat = 0.0,
				TrongLuongRiengGach = 0.0,
				TrongLuongRiengVua = 0.0,
				HeSoVuotTaiGach = 1.0,
				HeSoVuotTaiVua = 1.0
			}
		};
	}

	private static string GetConfigFolder()
	{
		try
		{
			return LoadDatabasePathSettings.HX7nAcmY3XO("WallLoad");
		}
		catch
		{
			return null;
		}
	}

	public static List<AnalyticalWallLoadConfig> LoadAllConfigs()
	{
		List<AnalyticalWallLoadConfig> list = new List<AnalyticalWallLoadConfig>();
		string configFolder = GetConfigFolder();
		if (!string.IsNullOrEmpty(configFolder))
		{
			string path = Path.Combine(configFolder, "wall_load_configs.json");
			if (File.Exists(path))
			{
				try
				{
					List<AnalyticalWallLoadConfig> list2 = JsonConvert.DeserializeObject<List<AnalyticalWallLoadConfig>>(File.ReadAllText(path, Encoding.UTF8));
					if (list2 != null)
					{
						list.AddRange(list2);
					}
				}
				catch
				{
					try
					{
						string[] files = Directory.GetFiles(configFolder, "*.json");
						foreach (string path2 in files)
						{
							if (Path.GetFileName(path2).Equals("wall_load_configs.json", StringComparison.OrdinalIgnoreCase))
							{
								continue;
							}
							try
							{
								string value = File.ReadAllText(path2, Encoding.UTF8);
								AnalyticalWallLoadConfig RywDLR48rsB = JsonConvert.DeserializeObject<AnalyticalWallLoadConfig>(value);
								if (RywDLR48rsB != null && !string.IsNullOrWhiteSpace(RywDLR48rsB.TenCauTao) && !list.Any((AnalyticalWallLoadConfig c) => c.TenCauTao == RywDLR48rsB.TenCauTao))
								{
									list.Add(RywDLR48rsB);
								}
							}
							catch
							{
							}
						}
					}
					catch
					{
					}
					if (list.Count == 0)
					{
						list.AddRange(GetDefaultConfigs());
					}
				}
				if (!list.Any((AnalyticalWallLoadConfig c) =>
				{
					if (c.DayGachMem == 220.0)
					{
						return true;
					}
					return c.TenCauTao != null && c.TenCauTao.IndexOf("220", StringComparison.OrdinalIgnoreCase) >= 0;
				}))
				{
					int num = list.FindIndex((AnalyticalWallLoadConfig c) => c.TenCauTao != null && c.TenCauTao.IndexOf("200", StringComparison.OrdinalIgnoreCase) >= 0);
					AnalyticalWallLoadConfig item = new AnalyticalWallLoadConfig
					{
						TenCauTao = "Tuong xay 220",
						LoaiCauTao = "TuongXay",
						DayGachMem = 220.0,
						DayVuaTrat = 30.0,
						TrongLuongRiengGach = 18.0,
						TrongLuongRiengVua = 18.0,
						HeSoVuotTaiGach = 1.3,
						HeSoVuotTaiVua = 1.1
					};
					if (num < 0)
					{
						list.Insert(0, item);
					}
					else
					{
						list.Insert(num + 1, item);
					}
				}
				return list;
			}
			try
			{
				string[] files = Directory.GetFiles(configFolder, "*.json");
				foreach (string path3 in files)
				{
					if (Path.GetFileName(path3).Equals("wall_load_configs.json", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					try
					{
						string value2 = File.ReadAllText(path3, Encoding.UTF8);
						AnalyticalWallLoadConfig bdyDLZRuJPB = JsonConvert.DeserializeObject<AnalyticalWallLoadConfig>(value2);
						if (bdyDLZRuJPB != null && !string.IsNullOrWhiteSpace(bdyDLZRuJPB.TenCauTao) && !list.Any((AnalyticalWallLoadConfig c) => c.TenCauTao == bdyDLZRuJPB.TenCauTao))
						{
							list.Add(bdyDLZRuJPB);
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
			if (list.Count <= 0)
			{
				list.AddRange(GetDefaultConfigs());
				SaveAllConfigs(list);
				return list;
			}
			SaveAllConfigs(list);
			return list;
		}
		return list;
	}

	public static void SaveAllConfigs(List<AnalyticalWallLoadConfig> configs)
	{
		string configFolder = GetConfigFolder();
		if (!string.IsNullOrEmpty(configFolder))
		{
			string path = Path.Combine(configFolder, "wall_load_configs.json");
			try
			{
				string contents = JsonConvert.SerializeObject(configs, Formatting.Indented);
				File.WriteAllText(path, contents, Encoding.UTF8);
			}
			catch (Exception ex)
			{
				TaskDialog.Show("Loi Luu", "Khong the luu file wall_load_configs.json:\n" + ex.Message);
			}
		}
	}

	public void Save()
	{
		if (!string.IsNullOrWhiteSpace(TenCauTao))
		{
			List<AnalyticalWallLoadConfig> list = LoadAllConfigs();
			AnalyticalWallLoadConfig analyticalWallLoadConfig = list.FirstOrDefault((AnalyticalWallLoadConfig c) => c.TenCauTao == TenCauTao);
			if (analyticalWallLoadConfig != null)
			{
				list.Remove(analyticalWallLoadConfig);
			}
			list.Add(this);
			SaveAllConfigs(list);
		}
	}

	public void Delete()
	{
		if (!string.IsNullOrWhiteSpace(TenCauTao))
		{
			List<AnalyticalWallLoadConfig> list = LoadAllConfigs();
			AnalyticalWallLoadConfig analyticalWallLoadConfig = list.FirstOrDefault((AnalyticalWallLoadConfig c) => c.TenCauTao == TenCauTao);
			if (analyticalWallLoadConfig != null)
			{
				list.Remove(analyticalWallLoadConfig);
				SaveAllConfigs(list);
			}
		}
	}

	internal static bool sMg63tQYS1RLyvxugvNU()
	{
		return z6q72nQYyG5If0veJXQt == null;
	}
}
