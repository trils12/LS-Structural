using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Forms;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Rebar.Foundation.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Services;
using Microsoft.Win32;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

namespace HtStructural.Addin.Features.Rebar.Utility.Config;

public class ConfigManagerViewModel : ObservableObject
{
	private readonly UIApplication OineilQh2jQ;

	private readonly ConfigManagerHandler SXQeiMBr4oC;

	private readonly ExternalEvent Qx6ei9xeSiw;

	private string ecAeixnsqxH;

	private int ajDeimfDJ3E;

	private string BO4eijKLCBO;

	private string JxBeiNq4f0E;

	private BeamConfigItem oVLeicBfjTd;

	private ColumnConfigFileItem To3eiTRyiv4;

	private FoundationSlabConfigItem IW4ei30S2rB;

	private string g7NeiZTL4Jl;

	[CompilerGenerated]
	private ObservableCollection<BeamConfigItem> Vl1eiPjEKLN = new ObservableCollection<BeamConfigItem>();

	[CompilerGenerated]
	private ObservableCollection<ColumnConfigFileItem> vUTeiRf1hMb = new ObservableCollection<ColumnConfigFileItem>();

	[CompilerGenerated]
	private ObservableCollection<FoundationSlabConfigItem> vFGeiJuuANW = new ObservableCollection<FoundationSlabConfigItem>();

	[CompilerGenerated]
	private readonly RelayCommand pwaeiDFEUT1;

	[CompilerGenerated]
	private readonly RelayCommand bJjeibQd8q1;

	[CompilerGenerated]
	private readonly RelayCommand W7IeivLudsg;

	[CompilerGenerated]
	private readonly RelayCommand JqNeiBHcR9m;

	[CompilerGenerated]
	private readonly RelayCommand iQ3eiG3Ud6d;

	private static object vdeMn6QM7iO6KpNKvWDO;

	public ObservableCollection<BeamConfigItem> BeamConfigs
	{
		[CompilerGenerated]
		get
		{
			return Vl1eiPjEKLN;
		}
		[CompilerGenerated]
		set
		{
			Vl1eiPjEKLN = value;
		}
	}

	public ObservableCollection<ColumnConfigFileItem> ColumnConfigs
	{
		[CompilerGenerated]
		get
		{
			return vUTeiRf1hMb;
		}
		[CompilerGenerated]
		set
		{
			vUTeiRf1hMb = value;
		}
	}

	public ObservableCollection<FoundationSlabConfigItem> FoundationConfigs
	{
		[CompilerGenerated]
		get
		{
			return vFGeiJuuANW;
		}
		[CompilerGenerated]
		set
		{
			vFGeiJuuANW = value;
		}
	}

	public BeamConfigItem SelectedBeam
	{
		get
		{
			return oVLeicBfjTd;
		}
		set
		{
			oVLeicBfjTd = value;
			OnPropertyChanged("SelectedBeam");
		}
	}

	public ColumnConfigFileItem SelectedColumn
	{
		get
		{
			return To3eiTRyiv4;
		}
		set
		{
			To3eiTRyiv4 = value;
			OnPropertyChanged("SelectedColumn");
		}
	}

	public FoundationSlabConfigItem SelectedFoundation
	{
		get
		{
			return IW4ei30S2rB;
		}
		set
		{
			IW4ei30S2rB = value;
			OnPropertyChanged("SelectedFoundation");
		}
	}

	public string FoundationConfigPath
	{
		get
		{
			return g7NeiZTL4Jl;
		}
		set
		{
			if (g7NeiZTL4Jl != value)
			{
				g7NeiZTL4Jl = value;
				OnPropertyChanged("FoundationConfigPath");
				VtJeCdCMNls();
			}
		}
	}

	public RelayCommand LoadCommand
	{
		[CompilerGenerated]
		get
		{
			return pwaeiDFEUT1;
		}
	}

	public RelayCommand SaveCommand
	{
		[CompilerGenerated]
		get
		{
			return bJjeibQd8q1;
		}
	}

	public RelayCommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return W7IeivLudsg;
		}
	}

	public RelayCommand ImportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return JqNeiBHcR9m;
		}
	}

	public RelayCommand BrowseFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return iQ3eiG3Ud6d;
		}
	}

	public string StatusMessage
	{
		get
		{
			return ecAeixnsqxH;
		}
		set
		{
			ecAeixnsqxH = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public int SelectedTabIndex
	{
		get
		{
			return ajDeimfDJ3E;
		}
		set
		{
			if (ajDeimfDJ3E != value)
			{
				ajDeimfDJ3E = value;
				OnPropertyChanged("SelectedTabIndex");
				VtJeCdCMNls();
			}
		}
	}

	public string BeamConfigPath
	{
		get
		{
			return BO4eijKLCBO;
		}
		set
		{
			if (BO4eijKLCBO != value)
			{
				BO4eijKLCBO = value;
				OnPropertyChanged("BeamConfigPath");
				VtJeCdCMNls();
			}
		}
	}

	public string ColumnConfigPath
	{
		get
		{
			return JxBeiNq4f0E;
		}
		set
		{
			if (JxBeiNq4f0E != value)
			{
				JxBeiNq4f0E = value;
				OnPropertyChanged("ColumnConfigPath");
				VtJeCdCMNls();
			}
		}
	}

	public ConfigManagerViewModel(UIApplication uiapplication_1, ConfigManagerHandler configManagerHandler_1, ExternalEvent externalEvent_1)
	{
		OineilQh2jQ = uiapplication_1;
		SXQeiMBr4oC = configManagerHandler_1;
		Qx6ei9xeSiw = externalEvent_1;
		pwaeiDFEUT1 = new RelayCommand((object object_2) =>
		{
			VtJeCdCMNls();
		});
		bJjeibQd8q1 = new RelayCommand((object object_2) =>
		{
			iU6eCzcpiVB();
		});
		W7IeivLudsg = new RelayCommand((object object_2) =>
		{
			fwNeisNkWrG();
		});
		JqNeiBHcR9m = new RelayCommand((object object_2) =>
		{
			YcjeiHHnOlU();
		});
		iQ3eiG3Ud6d = new RelayCommand((object object_2) =>
		{
			oD6einvKnaF();
		});
		BO4eijKLCBO = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "BeamDetailing", "Configs");
		ColumnDetailingSettings columnDetailingSettings = ColumnConfigRepository.IcvsLhCqYKD();
		JxBeiNq4f0E = (string.IsNullOrEmpty(columnDetailingSettings.ConfigFolderPath) ? "Chưa thiết lập" : columnDetailingSettings.ConfigFolderPath);
		FoundationSlabGlobalSettings foundationSlabGlobalSettings = FoundationSlabConfigStorage.p4fijKL2ywl();
		g7NeiZTL4Jl = ((!string.IsNullOrEmpty(foundationSlabGlobalSettings.ConfigFolderPath)) ? foundationSlabGlobalSettings.ConfigFolderPath : FoundationSlabConfigStorage.RR8ij4GSjuL());
	}

	public void yYLeCYgCfA8(Action<UIApplication> action_0)
	{
		if (SXQeiMBr4oC == null || Qx6ei9xeSiw == null)
		{
			System.Windows.MessageBox.Show(Strings.Common_Msg_ExternalEventNotInit, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		SXQeiMBr4oC.FuPeCo6tCu2(action_0);
		ExternalEventRequest externalEventRequest = Qx6ei9xeSiw.Raise();
		if (externalEventRequest != ExternalEventRequest.Accepted)
		{
			StatusMessage = $"Không thể thực thi: {externalEventRequest}";
		}
	}

	public void VtJeCdCMNls()
	{
		if (SelectedTabIndex == 0)
		{
			AgAeCpMt6sp();
		}
		else if (SelectedTabIndex != 1)
		{
			if (SelectedTabIndex == 2)
			{
				DWOeiVoPqB6();
			}
		}
		else
		{
			TvaeCtfUFgb();
		}
	}

	private void AgAeCpMt6sp()
	{
		try
		{
			StatusMessage = "Đang tải cấu hình Dầm...";
			BeamConfigs.Clear();
			if (Directory.Exists(BeamConfigPath))
			{
				foreach (string item in Directory.GetFiles(BeamConfigPath, "*.json").Concat(Directory.GetFiles(BeamConfigPath, "*.beamcfg")))
				{
					try
					{
						BeamConfigRepository.BeamConfigData beamConfigData = JsonSerializerHelper.cGBnYC0I6N9<BeamConfigRepository.BeamConfigData>(File.ReadAllText(item));
						if (beamConfigData != null)
						{
							BeamConfigs.Add(new BeamConfigItem(beamConfigData, item));
						}
					}
					catch (Exception ex)
					{
						StatusMessage = string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message);
					}
				}
			}
			if (!BeamConfigs.Any())
			{
				StatusMessage += " (Không tìm thấy dòng cấu hình hợp lệ nào)";
				return;
			}
			StatusMessage = $"Đã tải {BeamConfigs.Count} cấu hình dầm.";
		}
		catch (Exception ex2)
		{
			StatusMessage = string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message);
		}
	}

	private void TvaeCtfUFgb()
	{
		try
		{
			StatusMessage = "Đang tải cấu hình Cột...";
			ColumnConfigs.Clear();
			if (Directory.Exists(ColumnConfigPath))
			{
				foreach (ColumnConfigRepository.ColumnConfigData item in ColumnConfigRepository.zgDsLyZOYyu(ColumnConfigPath))
				{
					if (item != null)
					{
						string string_ = Path.Combine(ColumnConfigPath, item.HostMark + ".columncfg");
						ColumnConfigs.Add(new ColumnConfigFileItem(item, string_));
					}
				}
			}
			StatusMessage = $"Đã tải {ColumnConfigs.Count} cấu hình cột.";
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message);
		}
	}

	private void iU6eCzcpiVB()
	{
		try
		{
			if (SelectedTabIndex != 0)
			{
				if (SelectedTabIndex != 1)
				{
					if (SelectedTabIndex == 2)
					{
						int num = 0;
						foreach (FoundationSlabConfigItem foundationConfig in FoundationConfigs)
						{
							foundationConfig.LastSaved = DateTime.Now;
							File.WriteAllText(foundationConfig.FullPath, JsonSerializerHelper.McUnYeWLV6q(foundationConfig.OriginalData));
							num++;
						}
						StatusMessage = $"Đã lưu {num} móng.";
					}
				}
				else
				{
					int num2 = 0;
					foreach (ColumnConfigFileItem columnConfig in ColumnConfigs)
					{
						columnConfig.LastSaved = DateTime.Now;
						ColumnConfigRepository.BB9sL6QgMkS(ColumnConfigPath, columnConfig.OriginalData.HostMark, columnConfig.OriginalData);
						num2++;
					}
					StatusMessage = $"Đã lưu {num2} cột.";
				}
			}
			else
			{
				int num3 = 0;
				foreach (BeamConfigItem beamConfig in BeamConfigs)
				{
					beamConfig.LastSaved = DateTime.Now;
					File.WriteAllText(beamConfig.FullPath, JsonSerializerHelper.McUnYeWLV6q(beamConfig.OriginalData));
					num3++;
				}
				StatusMessage = $"Đã lưu {num3} dầm.";
			}
			System.Windows.MessageBox.Show("Lưu thành công!");
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(Strings.Common_Msg_ErrorPrefix + ": " + ex.Message);
		}
	}

	private void DWOeiVoPqB6()
	{
		try
		{
			StatusMessage = "Đang tải cấu hình Móng...";
			FoundationConfigs.Clear();
			if (Directory.Exists(FoundationConfigPath))
			{
				string[] files = Directory.GetFiles(FoundationConfigPath, "*.mbcfg");
				foreach (string text in files)
				{
					try
					{
						FoundationSlabConfigData foundationSlabConfigData = JsonSerializerHelper.cGBnYC0I6N9<FoundationSlabConfigData>(File.ReadAllText(text));
						if (foundationSlabConfigData != null)
						{
							FoundationConfigs.Add(new FoundationSlabConfigItem(foundationSlabConfigData, text));
						}
					}
					catch
					{
					}
				}
			}
			StatusMessage = $"Đã tải {FoundationConfigs.Count} cấu hình móng.";
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message);
		}
	}

	private void oD6einvKnaF()
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		if (folderBrowserDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		if (SelectedTabIndex == 0)
		{
			BeamConfigPath = folderBrowserDialog.SelectedPath;
		}
		else if (SelectedTabIndex != 1)
		{
			if (SelectedTabIndex == 2)
			{
				FoundationConfigPath = folderBrowserDialog.SelectedPath;
			}
		}
		else
		{
			ColumnConfigPath = folderBrowserDialog.SelectedPath;
		}
		VtJeCdCMNls();
	}

	private void fwNeisNkWrG()
	{
		try
		{
			Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
			{
				Filter = "Excel Files (*.xlsx)|*.xlsx",
				FileName = $"{((SelectedTabIndex != 0) ? "Column" : "Beam")}_Configs_{DateTime.Now:yyyyMMdd}.xlsx"
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			if (SelectedTabIndex != 0)
			{
				if (SelectedTabIndex == 1)
				{
					ConfigExcelHelper.OJQeiSHSM2b(ColumnConfigs.ToList(), saveFileDialog.FileName);
				}
			}
			else
			{
				ConfigExcelHelper.KDWeiy3gj83(BeamConfigs.ToList(), saveFileDialog.FileName);
			}
			StatusMessage = "Đã xuất Excel: " + saveFileDialog.FileName;
			Process.Start(saveFileDialog.FileName);
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message);
			System.Windows.MessageBox.Show(ex.Message);
		}
	}

	private void YcjeiHHnOlU()
	{
		if (SelectedTabIndex != 1)
		{
			try
			{
				Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
				{
					Filter = "Excel Files (*.xlsx)|*.xlsx"
				};
				if (openFileDialog.ShowDialog() != true)
				{
					return;
				}
				List<BeamConfigItem> list = ConfigExcelHelper.ImportBeams(openFileDialog.FileName);
				int num = 0;
				foreach (BeamConfigItem XttRYa9BSt7 in list)
				{
					BeamConfigItem beamConfigItem = BeamConfigs.FirstOrDefault((BeamConfigItem b) => b.BeamMark == XttRYa9BSt7.BeamMark);
					if (beamConfigItem != null)
					{
						beamConfigItem.BeamWidth = XttRYa9BSt7.BeamWidth;
						beamConfigItem.BeamHeight = XttRYa9BSt7.BeamHeight;
						beamConfigItem.Cover = XttRYa9BSt7.Cover;
						beamConfigItem.SpanCount = XttRYa9BSt7.SpanCount;
						num++;
					}
				}
				if (num <= 0)
				{
					System.Windows.MessageBox.Show("Không tìm thấy cấu hình nào khớp (theo Tên Dầm) để cập nhật.", "Import");
					return;
				}
				System.Windows.MessageBox.Show($"Đã cập nhật {num} cấu hình từ Excel. Bấm 'Lưu' để ghi đè file gốc.", "Import Thành Công");
				StatusMessage = $"Đã import {num} dòng. Chờ lưu.";
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message);
				System.Windows.MessageBox.Show(ex.Message);
				return;
			}
		}
		System.Windows.MessageBox.Show(Strings.Common_Msg_FeatureImportExcelInDev, Strings.Common_Dialog_Notice);
	}

	[CompilerGenerated]
	private void sTdeiUQm6OS(object object_2)
	{
		VtJeCdCMNls();
	}

	[CompilerGenerated]
	private void FdoeiLKSCF3(object object_2)
	{
		iU6eCzcpiVB();
	}

	[CompilerGenerated]
	private void WR4eiCZwhnn(object object_2)
	{
		fwNeisNkWrG();
	}

	[CompilerGenerated]
	private void Rd9eiiPWEAC(object object_2)
	{
		YcjeiHHnOlU();
	}

	[CompilerGenerated]
	private void VXHeiel1pjB(object object_2)
	{
		oD6einvKnaF();
	}

	internal static bool mDaGIrQMOiPkcGrn4209()
	{
		return vdeMn6QM7iO6KpNKvWDO == null;
	}
}
