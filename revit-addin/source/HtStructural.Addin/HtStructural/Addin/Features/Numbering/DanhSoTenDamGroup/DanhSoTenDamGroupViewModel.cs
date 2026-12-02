using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.DanhSoTenDamGroup;

using Parameter = Autodesk.Revit.DB.Parameter;

public class DanhSoTenDamGroupViewModel : ObservableObject
{
	[CompilerGenerated]
	private Action hM2UXOM1P3Y;

	[CompilerGenerated]
	private Action y8TUXqvQXiM;

	[CompilerGenerated]
	private readonly ObservableCollection<DamMarkPreviewItem> C4PUXgMx9MR = new ObservableCollection<DamMarkPreviewItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> Gw0UXaPEwV2 = new ObservableCollection<string>();

	private string OOxUXK0qpPa = "Mark";

	private string UNYUXE1JoVn = "{T}-D{P}{N}-{S}";

	private string dYkUX44K900 = "";

	private bool QgYUXoKvPlY = true;

	private bool bvtUXk3mJfb = true;

	private bool uRPUXAyUsE4 = true;

	private bool Ul8UXFB0kEf = true;

	private bool DrxUXYfIrU8 = true;

	private int eWiUXdRteUQ = 1;

	private string yboUXp4UJow = "Sẵn sàng";

	private string dZOUXt5plJQ = "";

	private string qkeUXzOVj7C = "";

	private string SJMU0Vv2H19 = "Default";

	[CompilerGenerated]
	private readonly ObservableCollection<string> w0aU0n4CWgM = new ObservableCollection<string>();

	[CompilerGenerated]
	private bool YcpU0smO3dL;

	[CompilerGenerated]
	private readonly ICommand zw8U0HBQkW9;

	[CompilerGenerated]
	private readonly ICommand FjSU0UbAsrw;

	[CompilerGenerated]
	private readonly ICommand CnjU0LZtRfJ;

	[CompilerGenerated]
	private readonly ICommand MXxU0CYkeRo;

	[CompilerGenerated]
	private readonly ICommand k1qU0ii1f4D;

	private bool swOU0egUhIs;

	internal static object t9xCYNwBFXrq1O0apB7N;

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return hM2UXOM1P3Y;
		}
		[CompilerGenerated]
		set
		{
			hM2UXOM1P3Y = value;
		}
	}

	public Action UpdatePreviewAction
	{
		[CompilerGenerated]
		get
		{
			return y8TUXqvQXiM;
		}
		[CompilerGenerated]
		set
		{
			y8TUXqvQXiM = value;
		}
	}

	public ObservableCollection<DamMarkPreviewItem> PreviewBeams
	{
		[CompilerGenerated]
		get
		{
			return C4PUXgMx9MR;
		}
	}

	public ObservableCollection<string> AvailableParameters
	{
		[CompilerGenerated]
		get
		{
			return Gw0UXaPEwV2;
		}
	}

	public string SelectedParameter
	{
		get
		{
			return OOxUXK0qpPa;
		}
		set
		{
			if (OOxUXK0qpPa != value)
			{
				OOxUXK0qpPa = value;
				OnPropertyChanged("SelectedParameter");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public string NameFormat
	{
		get
		{
			return UNYUXE1JoVn;
		}
		set
		{
			if (UNYUXE1JoVn != value)
			{
				UNYUXE1JoVn = value;
				OnPropertyChanged("NameFormat");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public string LevelPrefix
	{
		get
		{
			return dYkUX44K900;
		}
		set
		{
			if (dYkUX44K900 != value)
			{
				dYkUX44K900 = value;
				OnPropertyChanged("LevelPrefix");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool SeparateByDirection
	{
		get
		{
			return QgYUXoKvPlY;
		}
		set
		{
			if (QgYUXoKvPlY != value)
			{
				QgYUXoKvPlY = value;
				OnPropertyChanged("SeparateByDirection");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool GroupContinuousBeams
	{
		get
		{
			return bvtUXk3mJfb;
		}
		set
		{
			if (bvtUXk3mJfb != value)
			{
				bvtUXk3mJfb = value;
				OnPropertyChanged("GroupContinuousBeams");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool UniqueNamePerBeam
	{
		get
		{
			return uRPUXAyUsE4;
		}
		set
		{
			if (uRPUXAyUsE4 != value)
			{
				uRPUXAyUsE4 = value;
				OnPropertyChanged("UniqueNamePerBeam");
				OnPropertyChanged("OnlyIndexIfMultiSpan");
				OnPropertyChanged("GroupSegmentsByOldMark");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool OnlyIndexIfMultiSpan
	{
		get
		{
			return Ul8UXFB0kEf;
		}
		set
		{
			if (Ul8UXFB0kEf != value)
			{
				Ul8UXFB0kEf = value;
				OnPropertyChanged("OnlyIndexIfMultiSpan");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool GroupSegmentsByOldMark
	{
		get
		{
			return DrxUXYfIrU8;
		}
		set
		{
			if (DrxUXYfIrU8 != value)
			{
				DrxUXYfIrU8 = value;
				OnPropertyChanged("GroupSegmentsByOldMark");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public int StartNumber
	{
		get
		{
			return eWiUXdRteUQ;
		}
		set
		{
			if (eWiUXdRteUQ != value)
			{
				eWiUXdRteUQ = value;
				OnPropertyChanged("StartNumber");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public string StatusText
	{
		get
		{
			return yboUXp4UJow;
		}
		set
		{
			yboUXp4UJow = value;
			OnPropertyChanged("StatusText");
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return dZOUXt5plJQ;
		}
		set
		{
			if (dZOUXt5plJQ != value)
			{
				dZOUXt5plJQ = value;
				OnPropertyChanged("ConfigFolderPath");
				pSUUXfUOjGP();
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return qkeUXzOVj7C;
		}
		set
		{
			if (qkeUXzOVj7C != value)
			{
				qkeUXzOVj7C = value;
				OnPropertyChanged("SelectedConfigName");
			}
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return SJMU0Vv2H19;
		}
		set
		{
			if (SJMU0Vv2H19 != value)
			{
				SJMU0Vv2H19 = value;
				OnPropertyChanged("SelectedConfigItem");
				if (!swOU0egUhIs)
				{
					si4UXW2TSr7();
				}
			}
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return w0aU0n4CWgM;
		}
	}

	public bool IsApplied
	{
		[CompilerGenerated]
		get
		{
			return YcpU0smO3dL;
		}
		[CompilerGenerated]
		private set
		{
			YcpU0smO3dL = value;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return zw8U0HBQkW9;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return FjSU0UbAsrw;
		}
	}

	public ICommand BrowseConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return CnjU0LZtRfJ;
		}
	}

	public ICommand SaveConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return MXxU0CYkeRo;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return k1qU0ii1f4D;
		}
	}

	public void LlDUXQXqIq5(List<FamilyInstance> list_0)
	{
		HashSet<string> hashSet = new HashSet<string>();
		hashSet.Add("Mark");
		if (list_0 != null && list_0.Count > 0)
		{
			foreach (Parameter parameter in list_0[0].Parameters)
			{
				if (parameter.StorageType == StorageType.String && !parameter.IsReadOnly)
				{
					hashSet.Add(parameter.Definition.Name);
				}
			}
		}
		AvailableParameters.Clear();
		foreach (string item in hashSet.OrderBy((string s) => s))
		{
			AvailableParameters.Add(item);
		}
		if (!AvailableParameters.Contains(SelectedParameter))
		{
			SelectedParameter = "Mark";
		}
	}

	public DanhSoTenDamGroupViewModel()
	{
		zw8U0HBQkW9 = new DanhSoTenDamRelayCommand((object object_2) =>
		{
			Apply();
		});
		FjSU0UbAsrw = new DanhSoTenDamRelayCommand((object object_2) =>
		{
			Cancel();
		});
		CnjU0LZtRfJ = new DanhSoTenDamRelayCommand((object object_2) =>
		{
			d8KUXIqJv16();
		});
		MXxU0CYkeRo = new DanhSoTenDamRelayCommand((object object_2) =>
		{
			QZSUXyafyW2();
		});
		k1qU0ii1f4D = new DanhSoTenDamRelayCommand((object object_2) =>
		{
			NknUXSBvVeF();
		});
		iLuUXruSxFG();
		pSUUXfUOjGP();
		si4UXW2TSr7();
	}

	private void Apply()
	{
		IsApplied = true;
		CloseAction?.Invoke();
	}

	private void Cancel()
	{
		IsApplied = false;
		CloseAction?.Invoke();
	}

	private string rKyUX6gbD0H()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "DanhSoTenDamGroup");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "global.json");
	}

	private void iLuUXruSxFG()
	{
		try
		{
			string path = rKyUX6gbD0H();
			if (File.Exists(path))
			{
				GlobalConfig globalConfig = JsonConvert.DeserializeObject<GlobalConfig>(File.ReadAllText(path));
				if (globalConfig != null && !string.IsNullOrEmpty(globalConfig.ConfigFolderPath) && Directory.Exists(globalConfig.ConfigFolderPath))
				{
					dZOUXt5plJQ = globalConfig.ConfigFolderPath;
					return;
				}
			}
		}
		catch
		{
		}
		ConfigFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "DanhSoTenDamGroup");
	}

	private void yuAUXX7YOQ9()
	{
		try
		{
			string contents = JsonConvert.SerializeObject(new GlobalConfig
			{
				ConfigFolderPath = ConfigFolderPath
			}, Formatting.Indented);
			File.WriteAllText(rKyUX6gbD0H(), contents);
		}
		catch
		{
		}
	}

	private string XGwUX09oXCH()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "DanhSoTenDamGroup");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
		return ConfigFolderPath;
	}

	private string VAwUX2uXkbZ(string string_7)
	{
		if (string.IsNullOrEmpty(string_7))
		{
			string_7 = "Default";
		}
		return Path.Combine(XGwUX09oXCH(), string_7 + ".json");
	}

	private void pSUUXfUOjGP()
	{
		swOU0egUhIs = true;
		try
		{
			string selectedConfigItem = SelectedConfigItem;
			SavedConfigs.Clear();
			string path = XGwUX09oXCH();
			if (Directory.Exists(path))
			{
				string[] files = Directory.GetFiles(path, "*.json");
				for (int i = 0; i < files.Length; i++)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(files[i]);
					if (fileNameWithoutExtension != "global")
					{
						SavedConfigs.Add(fileNameWithoutExtension);
					}
				}
			}
			if (!SavedConfigs.Contains("Default"))
			{
				SavedConfigs.Insert(0, "Default");
			}
			if (string.IsNullOrEmpty(selectedConfigItem) || !SavedConfigs.Contains(selectedConfigItem))
			{
				SelectedConfigItem = "Default";
			}
			else
			{
				SelectedConfigItem = selectedConfigItem;
			}
		}
		finally
		{
			swOU0egUhIs = false;
		}
	}

	private void d8KUXIqJv16()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.SelectedPath = ConfigFolderPath;
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
			yuAUXX7YOQ9();
		}
	}

	private void QZSUXyafyW2()
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			if (!SelectedConfigName.Equals("global", StringComparison.OrdinalIgnoreCase))
			{
				DanhSoTenDamGroupSettings value = new DanhSoTenDamGroupSettings
				{
					NameFormat = NameFormat,
					LevelPrefix = LevelPrefix,
					SeparateByDirection = SeparateByDirection,
					GroupContinuousBeams = GroupContinuousBeams,
					UniqueNamePerBeam = UniqueNamePerBeam,
					OnlyIndexIfMultiSpan = OnlyIndexIfMultiSpan,
					GroupSegmentsByOldMark = GroupSegmentsByOldMark,
					SelectedParameter = SelectedParameter,
					StartNumber = StartNumber
				};
				try
				{
					string path = VAwUX2uXkbZ(SelectedConfigName);
					string contents = JsonConvert.SerializeObject(value, Formatting.Indented);
					File.WriteAllText(path, contents, Encoding.UTF8);
					if (!SavedConfigs.Contains(SelectedConfigName))
					{
						SavedConfigs.Add(SelectedConfigName);
					}
					swOU0egUhIs = true;
					SelectedConfigItem = SelectedConfigName;
					swOU0egUhIs = false;
					Autodesk.Revit.UI.TaskDialog.Show("Hoàn tất", "Đã lưu cấu hình '" + SelectedConfigName + "' thành công!");
					return;
				}
				catch (Exception ex)
				{
					Autodesk.Revit.UI.TaskDialog.Show("Lỗi", "Không thể lưu cấu hình: " + ex.Message);
					return;
				}
			}
			Autodesk.Revit.UI.TaskDialog.Show("Thông báo", "Không thể lưu tên cấu hình là 'global'!");
		}
		else
		{
			Autodesk.Revit.UI.TaskDialog.Show("Thông báo", "Vui lòng nhập tên cấu hình để lưu!");
		}
	}

	private void NknUXSBvVeF()
	{
		if (!string.IsNullOrEmpty(SelectedConfigItem) && !(SelectedConfigItem == "Default"))
		{
			string path = VAwUX2uXkbZ(SelectedConfigItem);
			if (File.Exists(path) && Autodesk.Revit.UI.TaskDialog.Show("Xác nhận", "Bạn có chắc chắn muốn xóa cấu hình '" + SelectedConfigItem + "' không?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
			{
				try
				{
					File.Delete(path);
					string selectedConfigItem = SelectedConfigItem;
					pSUUXfUOjGP();
					SelectedConfigName = "";
					Autodesk.Revit.UI.TaskDialog.Show("Hoàn tất", "Đã xóa cấu hình '" + selectedConfigItem + "'!");
				}
				catch (Exception ex)
				{
					Autodesk.Revit.UI.TaskDialog.Show("Lỗi", "Không thể xóa file cấu hình: " + ex.Message);
				}
			}
		}
		else
		{
			Autodesk.Revit.UI.TaskDialog.Show("Cảnh báo", "Không thể xóa cấu hình mặc định (Default)!");
		}
	}

	private void si4UXW2TSr7()
	{
		try
		{
			string path = VAwUX2uXkbZ(SelectedConfigItem);
			if (!File.Exists(path))
			{
				if (SelectedConfigItem == "Default")
				{
					UNYUXE1JoVn = "{T}-D{P}{N}-{S}";
					dYkUX44K900 = "";
					QgYUXoKvPlY = true;
					bvtUXk3mJfb = true;
					uRPUXAyUsE4 = true;
					Ul8UXFB0kEf = true;
					DrxUXYfIrU8 = true;
					OOxUXK0qpPa = "Mark";
					eWiUXdRteUQ = 1;
					OnPropertyChanged("NameFormat");
					OnPropertyChanged("LevelPrefix");
					OnPropertyChanged("SeparateByDirection");
					OnPropertyChanged("GroupContinuousBeams");
					OnPropertyChanged("UniqueNamePerBeam");
					OnPropertyChanged("OnlyIndexIfMultiSpan");
					OnPropertyChanged("GroupSegmentsByOldMark");
					OnPropertyChanged("SelectedParameter");
					OnPropertyChanged("StartNumber");
					UpdatePreviewAction?.Invoke();
				}
				return;
			}
			DanhSoTenDamGroupSettings danhSoTenDamGroupSettings = JsonConvert.DeserializeObject<DanhSoTenDamGroupSettings>(File.ReadAllText(path, Encoding.UTF8));
			if (danhSoTenDamGroupSettings != null)
			{
				UNYUXE1JoVn = danhSoTenDamGroupSettings.NameFormat;
				dYkUX44K900 = danhSoTenDamGroupSettings.LevelPrefix;
				QgYUXoKvPlY = danhSoTenDamGroupSettings.SeparateByDirection;
				bvtUXk3mJfb = danhSoTenDamGroupSettings.GroupContinuousBeams;
				uRPUXAyUsE4 = danhSoTenDamGroupSettings.UniqueNamePerBeam;
				Ul8UXFB0kEf = danhSoTenDamGroupSettings.OnlyIndexIfMultiSpan;
				DrxUXYfIrU8 = danhSoTenDamGroupSettings.GroupSegmentsByOldMark;
				OOxUXK0qpPa = danhSoTenDamGroupSettings.SelectedParameter ?? "Mark";
				eWiUXdRteUQ = danhSoTenDamGroupSettings.StartNumber;
				OnPropertyChanged("NameFormat");
				OnPropertyChanged("LevelPrefix");
				OnPropertyChanged("SeparateByDirection");
				OnPropertyChanged("GroupContinuousBeams");
				OnPropertyChanged("UniqueNamePerBeam");
				OnPropertyChanged("OnlyIndexIfMultiSpan");
				OnPropertyChanged("GroupSegmentsByOldMark");
				OnPropertyChanged("SelectedParameter");
				OnPropertyChanged("StartNumber");
				UpdatePreviewAction?.Invoke();
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Lỗi", "Không thể load cấu hình: " + ex.Message);
		}
	}

	[CompilerGenerated]
	private void tDaUX81igWo(object object_2)
	{
		Apply();
	}

	[CompilerGenerated]
	private void cA1UX51gL4r(object object_2)
	{
		Cancel();
	}

	[CompilerGenerated]
	private void HBbUXuDImbD(object object_2)
	{
		d8KUXIqJv16();
	}

	[CompilerGenerated]
	private void m3NUX1LJTbc(object object_2)
	{
		QZSUXyafyW2();
	}

	[CompilerGenerated]
	private void JPHUX7j3DJQ(object object_2)
	{
		NknUXSBvVeF();
	}

	internal static bool JVoXSBwBYHV64VJGpN1B()
	{
		return t9xCYNwBFXrq1O0apB7N == null;
	}
}
