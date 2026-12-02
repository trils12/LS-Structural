using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ColumnQuickLayoutViewModel : ObservableObject
{
	private readonly ObservableCollection<string> eosHuTjea5Q;

	[CompilerGenerated]
	private readonly ObservableCollection<ColumnRebarTemplate> mAQHu3ZhTWg = new ObservableCollection<ColumnRebarTemplate>();

	private ColumnRebarTemplate o6oHuZs0cBw;

	private string cvlHuPZq7Ey = "";

	private string CmVHuRAT0Sn = "";

	private string TF7HuJ2CsGg = "";

	[CompilerGenerated]
	private bool i2fHuDdar4i;

	[CompilerGenerated]
	private readonly ICommand vYlHubReGc7;

	[CompilerGenerated]
	private readonly ICommand leYHuvYmSGN;

	[CompilerGenerated]
	private readonly ICommand cbyHuBsUvrY;

	[CompilerGenerated]
	private readonly ICommand rnEHuGTM9tw;

	internal static object CB8D0IwNl7BIYtyWOoEh;

	public ObservableCollection<ColumnRebarTemplate> AllTemplates
	{
		[CompilerGenerated]
		get
		{
			return mAQHu3ZhTWg;
		}
	}

	public ColumnRebarTemplate SelectedTemplate
	{
		get
		{
			return o6oHuZs0cBw;
		}
		set
		{
			o6oHuZs0cBw = value;
			OnPropertyChanged("SelectedTemplate");
		}
	}

	public string CurrentColumnInfo
	{
		get
		{
			return cvlHuPZq7Ey;
		}
		set
		{
			cvlHuPZq7Ey = value;
			OnPropertyChanged("CurrentColumnInfo");
		}
	}

	public string StatusText
	{
		get
		{
			return CmVHuRAT0Sn;
		}
		set
		{
			CmVHuRAT0Sn = value;
			OnPropertyChanged("StatusText");
		}
	}

	public string CsvFilePath
	{
		get
		{
			return TF7HuJ2CsGg;
		}
		set
		{
			TF7HuJ2CsGg = value;
			OnPropertyChanged("CsvFilePath");
		}
	}

	public bool IsConfirmed
	{
		[CompilerGenerated]
		get
		{
			return i2fHuDdar4i;
		}
		[CompilerGenerated]
		set
		{
			i2fHuDdar4i = value;
		}
	}

	public ICommand ImportCsvCommand
	{
		[CompilerGenerated]
		get
		{
			return vYlHubReGc7;
		}
	}

	public ICommand ExportTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return leYHuvYmSGN;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return cbyHuBsUvrY;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return rnEHuGTM9tw;
		}
	}

	public ColumnQuickLayoutViewModel(ObservableCollection<string> observableCollection_2)
	{
		eosHuTjea5Q = observableCollection_2;
		vYlHubReGc7 = new BeamRelayCommand((object object_2) =>
		{
			mFJHulw7JZa();
		});
		leYHuvYmSGN = new BeamRelayCommand((object object_2) =>
		{
			xT5HuMqNoTP();
		});
		cbyHuBsUvrY = new BeamRelayCommand((object object_2) =>
		{
			Apply();
		}, (object object_2) => AllTemplates.Count > 0);
		rnEHuGTM9tw = new BeamRelayCommand((object object_2) =>
		{
			Cancel(object_2);
		});
	}

	public void lkHHuejB8ye(List<ColumnGroupModel> list_0)
	{
		AllTemplates.Clear();
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		foreach (ColumnGroupModel item in list_0)
		{
			if (item.Stories == null || item.Stories.Count == 0)
			{
				continue;
			}
			for (int i = 0; i < item.Stories.Count; i++)
			{
				ColumnStoryModel columnStoryModel = item.Stories[i];
				double sectionB = columnStoryModel.SectionB;
				double sectionH = columnStoryModel.SectionH;
				if (sectionB > 0.0 && !(sectionH <= 0.0))
				{
					ColumnRebarTemplate columnRebarTemplate = new ColumnRebarTemplate
					{
						Name = (item.HostMark ?? ""),
						StoryName = (columnStoryModel.LevelName ?? $"Tang {columnStoryModel.Index + 1}"),
						StoryHeight = columnStoryModel.Height,
						SectionType = ((Math.Abs(sectionB - sectionH) >= 1.0) ? "Chu nhat" : "Vuong"),
						SectionB = sectionB,
						SectionH = sectionH,
						Cover = item.Cover,
						LapLengthMultiplier = item.LapLengthMultiplier,
						CutRebarLapMultiplier = item.CutRebarLapMultiplier,
						CutRebarBendMultiplier = item.CutRebarBendMultiplier,
						StirrupOffset = item.StirrupOffset,
						SupportZoneDivisor = item.SupportZoneDivisor,
						SeparateFoundationDowels = item.SeparateFoundationDowels,
						EnableSoleSplicing = item.EnableSoleSplicing,
						DowelHorizontalBend = item.DowelHorizontalBend,
						FoundationHeight = item.FoundationHeight,
						TopAnchorLength = item.TopAnchorLength
					};
					if (i < item.MainRebarList.Count)
					{
						ColumnMainRebarItem columnMainRebarItem2 = item.MainRebarList[i];
						columnRebarTemplate.MainDiameter = columnMainRebarItem2.Diameter;
						columnRebarTemplate.SideBDiameter = columnMainRebarItem2.SideBDiameter;
						columnRebarTemplate.SideHDiameter = columnMainRebarItem2.SideHDiameter;
						columnRebarTemplate.QuantityB = columnMainRebarItem2.QuantityB;
						columnRebarTemplate.QuantityH = columnMainRebarItem2.QuantityH;
						columnRebarTemplate.IsDowel = columnMainRebarItem2.IsDowel;
						columnRebarTemplate.HasTopAnchor = columnMainRebarItem2.HasTopAnchor;
					}
					if (i < item.StirrupList.Count)
					{
						ColumnStirrupItem columnStirrupItem2 = item.StirrupList[i];
						columnRebarTemplate.StirrupDistType = columnStirrupItem2.DistributionType.ToString();
						columnRebarTemplate.StirrupSupportDia = columnStirrupItem2.Diameter;
						columnRebarTemplate.StirrupSupportSpacing = columnStirrupItem2.SpacingSupport;
						columnRebarTemplate.StirrupCenterDia = columnStirrupItem2.Diameter;
						columnRebarTemplate.StirrupCenterSpacing = columnStirrupItem2.SpacingCenter;
					}
					AllTemplates.Add(columnRebarTemplate);
				}
			}
		}
		IngHu9rllT7();
		CurrentColumnInfo = $"Đã quét {AllTemplates.Count} dòng ({list_0.Count} cột) từ Revit | Xuất CSV để điền thép";
		StatusText = "Nhấn 'Xuất mẫu' → điền thép trong Excel → 'Nhập CSV' lại.";
	}

	private void mFJHulw7JZa()
	{
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Title = "Chọn file bố trí thép cột",
				Filter = "Excel/CSV (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|All files (*.*)|*.*",
				DefaultExt = ".xlsx"
			};
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			CsvFilePath = openFileDialog.FileName;
			List<ColumnRebarTemplate> list = ColumnTemplateExcelIO.ut3n03MKpxL(openFileDialog.FileName);
			AllTemplates.Clear();
			foreach (ColumnRebarTemplate item in list)
			{
				AllTemplates.Add(item);
			}
			IngHu9rllT7();
			CurrentColumnInfo = $"Đã nhập {list.Count} mẫu từ CSV";
			StatusText = $"Đã nhập {list.Count} mẫu. Chọn mẫu rồi nhấn 'Áp dụng'.";
		}
		catch (Exception ex)
		{
			StatusText = "Loi nhap CSV: " + ex.Message;
		}
	}

	private void xT5HuMqNoTP()
	{
		try
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = "Xuất file bố trí cột",
				Filter = "Excel file (*.xlsx)|*.xlsx",
				DefaultExt = ".xlsx",
				FileName = "ColumnQuickLayout_Template.xlsx"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				List<ColumnRebarTemplate> list_ = ((AllTemplates.Count > 0) ? AllTemplates.ToList() : null);
				ColumnTemplateExcelIO.gqKn0cKsqjc(saveFileDialog.FileName, list_);
				CsvFilePath = saveFileDialog.FileName;
				StatusText = "Đã xuất: " + saveFileDialog.FileName + " | Mở Excel điền thép → Nhập file lại";
				try
				{
					Process.Start(new ProcessStartInfo
					{
						FileName = saveFileDialog.FileName,
						UseShellExecute = true
					});
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch (Exception ex)
		{
			StatusText = "Loi xuat file: " + ex.Message;
		}
	}

	private void Apply()
	{
		if (SelectedTemplate != null)
		{
			IsConfirmed = true;
		}
	}

	private void Cancel(object parameter)
	{
		IsConfirmed = false;
		(parameter as Window)?.Close();
	}

	private void IngHu9rllT7()
	{
		string text = null;
		int num = 0;
		foreach (ColumnRebarTemplate allTemplate in AllTemplates)
		{
			if (text != null && !string.Equals(text, allTemplate.Name, StringComparison.OrdinalIgnoreCase))
			{
				num = 1 - num;
			}
			allTemplate.GroupIndex = num;
			text = allTemplate.Name;
		}
	}

	[CompilerGenerated]
	private void hQrHuxIyBWm(object object_2)
	{
		mFJHulw7JZa();
	}

	[CompilerGenerated]
	private void NDHHumCgyAi(object object_2)
	{
		xT5HuMqNoTP();
	}

	[CompilerGenerated]
	private void LcIHuj3u4B0(object object_2)
	{
		Apply();
	}

	[CompilerGenerated]
	private bool AoKHuNO3J3H(object object_2)
	{
		return AllTemplates.Count > 0;
	}

	[CompilerGenerated]
	private void coyHuc9Y6iO(object object_2)
	{
		Cancel(object_2);
	}

	internal static bool dm2u14wNMvsBLANHSVC6()
	{
		return CB8D0IwNl7BIYtyWOoEh == null;
	}
}
