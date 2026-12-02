using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class EtabsNamingViewModel : INotifyPropertyChanged
{
	private EtabsNamingConnector CMjjfpKvBGV;

	private string RiqjftCEwfx = "Nhan nut 'Ket Noi' de bat dau...";

	private bool LJNjfz5TaZY;

	private string NrFjIViHAry = "C1";

	[CompilerGenerated]
	private ObservableCollection<EtabsFrameRenameItem> p4FjIny62oR = new ObservableCollection<EtabsFrameRenameItem>();

	[CompilerGenerated]
	private ObservableCollection<string> sJMjIsMwuRG = new ObservableCollection<string>();

	private bool P5QjIHdYCaH;

	private string EiWjIUf5MNq;

	private string WVKjILWdZcR = "";

	[CompilerGenerated]
	private ObservableCollection<EtabsFrameRenameItem> l2ZjICceX4S = new ObservableCollection<EtabsFrameRenameItem>();

	private string gDVjIiG5mVi = "{T}-D{P}{N}-{S}";

	[CompilerGenerated]
	private readonly ICommand b5ujIekh6Aq;

	[CompilerGenerated]
	private readonly ICommand W89jIlH4Ofe;

	[CompilerGenerated]
	private readonly ICommand rDhjIMsSeuD;

	[CompilerGenerated]
	private readonly ICommand HY7jI9DCa3S;

	[CompilerGenerated]
	private readonly ICommand iywjIxCI01Q;

	private static object n1xoWr68XRgr4o4TAaNb;

	public string StatusMessage
	{
		get
		{
			return RiqjftCEwfx;
		}
		set
		{
			RiqjftCEwfx = value;
			SCxjfYFkiUH("StatusMessage");
		}
	}

	public bool IsConnected
	{
		get
		{
			return LJNjfz5TaZY;
		}
		set
		{
			LJNjfz5TaZY = value;
			SCxjfYFkiUH("IsConnected");
		}
	}

	public string ColumnBaseName
	{
		get
		{
			return NrFjIViHAry;
		}
		set
		{
			NrFjIViHAry = value;
			SCxjfYFkiUH("ColumnBaseName");
			o8hjfo781br();
		}
	}

	public ObservableCollection<EtabsFrameRenameItem> ColumnItems
	{
		[CompilerGenerated]
		get
		{
			return p4FjIny62oR;
		}
		[CompilerGenerated]
		set
		{
			p4FjIny62oR = value;
		}
	}

	public ObservableCollection<string> StoryList
	{
		[CompilerGenerated]
		get
		{
			return sJMjIsMwuRG;
		}
		[CompilerGenerated]
		set
		{
			sJMjIsMwuRG = value;
		}
	}

	public bool OnlySelectedBeams
	{
		get
		{
			return P5QjIHdYCaH;
		}
		set
		{
			P5QjIHdYCaH = value;
			SCxjfYFkiUH("OnlySelectedBeams");
		}
	}

	public string SelectedStory
	{
		get
		{
			return EiWjIUf5MNq;
		}
		set
		{
			EiWjIUf5MNq = value;
			SCxjfYFkiUH("SelectedStory");
			int num = EtabsNamingConnector.lRqjfO5angh(value);
			StoryPrefix = ((num > 0) ? num.ToString() : value);
		}
	}

	public string StoryPrefix
	{
		get
		{
			return WVKjILWdZcR;
		}
		set
		{
			WVKjILWdZcR = value;
			SCxjfYFkiUH("StoryPrefix");
		}
	}

	public ObservableCollection<EtabsFrameRenameItem> BeamItems
	{
		[CompilerGenerated]
		get
		{
			return l2ZjICceX4S;
		}
		[CompilerGenerated]
		set
		{
			l2ZjICceX4S = value;
		}
	}

	public string BeamNameFormat
	{
		get
		{
			return gDVjIiG5mVi;
		}
		set
		{
			gDVjIiG5mVi = value;
			SCxjfYFkiUH("BeamNameFormat");
		}
	}

	public ICommand ConnectCommand
	{
		[CompilerGenerated]
		get
		{
			return b5ujIekh6Aq;
		}
	}

	public ICommand ScanColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return W89jIlH4Ofe;
		}
	}

	public ICommand ApplyColumnNamesCommand
	{
		[CompilerGenerated]
		get
		{
			return rDhjIMsSeuD;
		}
	}

	public ICommand ScanBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return HY7jI9DCa3S;
		}
	}

	public ICommand ApplyBeamNamesCommand
	{
		[CompilerGenerated]
		get
		{
			return iywjIxCI01Q;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public EtabsNamingViewModel()
	{
		b5ujIekh6Aq = new RelayCommand(AfbjfEpHNff);
		W89jIlH4Ofe = new RelayCommand(NALjf4OaosU);
		rDhjIMsSeuD = new RelayCommand(Ry2jfkcDm6B);
		HY7jI9DCa3S = new RelayCommand(Y0njfAn4wCs);
		iywjIxCI01Q = new RelayCommand(nXXjfFPykg6);
	}

	private void AfbjfEpHNff(object object_1)
	{
		try
		{
			StatusMessage = "Dang ket noi ETABS...";
			CMjjfpKvBGV = new EtabsNamingConnector();
			CMjjfpKvBGV.Connect();
			if (!CMjjfpKvBGV.IsConnected)
			{
				return;
			}
			IsConnected = true;
			StatusMessage = "Da ket noi ETABS thanh cong!";
			StoryList.Clear();
			foreach (string item in CMjjfpKvBGV.u10jf2QTfla())
			{
				StoryList.Add(item);
			}
			if (StoryList.Count > 0)
			{
				SelectedStory = StoryList[0];
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi ket noi!";
			MessageBox.Show(ex.Message, "Loi Ket Noi ETABS", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void NALjf4OaosU(object object_1)
	{
		if (CMjjfpKvBGV == null || !CMjjfpKvBGV.IsConnected)
		{
			MessageBox.Show("Chua ket noi ETABS!", "Thong Bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		try
		{
			StatusMessage = "Dang quet cot da chon tren ETABS...";
			List<string> list = CMjjfpKvBGV.KZEjf0yeVbx();
			if (list.Count == 0)
			{
				MessageBox.Show("Khong co Frame nao duoc chon tren ETABS!\nVui long sang ETABS chon cac cot can danh so truoc.", "Chua Chon Cot", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				StatusMessage = "Chua chon cot tren ETABS.";
				return;
			}
			List<EtabsFrameRenameItem> list2 = CMjjfpKvBGV.VwejfWnw5fh(list, "Column");
			if (list2.Count != 0)
			{
				list2 = (from c in list2
					orderby c.StoryNumber, c.OriginalName
					select c).ToList();
				ColumnItems.Clear();
				foreach (EtabsFrameRenameItem item in list2)
				{
					ColumnItems.Add(item);
				}
				o8hjfo781br();
				StatusMessage = $"Da quet {list2.Count} cot.";
			}
			else
			{
				MessageBox.Show("Khong tim thay cot nao trong cac Frame da chon.\n(Chi nhan dien cau kien co chenh lech Z > 0.1m la Cot)", "Khong Co Cot", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				StatusMessage = "Khong tim thay cot.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi quet cot!";
			MessageBox.Show(ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void o8hjfo781br()
	{
		foreach (EtabsFrameRenameItem columnItem in ColumnItems)
		{
			columnItem.NewName = $"T{columnItem.StoryNumber}-{ColumnBaseName}";
		}
	}

	private void Ry2jfkcDm6B(object object_1)
	{
		if (CMjjfpKvBGV == null || !CMjjfpKvBGV.IsConnected)
		{
			MessageBox.Show("Chua ket noi ETABS!", "Thong Bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		if (ColumnItems.Count != 0)
		{
			try
			{
				StatusMessage = "Dang doi ten cot...";
				int num = CMjjfpKvBGV.hKajf7HZJ01(ColumnItems.ToList());
				StatusMessage = $"Da doi ten {num}/{ColumnItems.Count} cot thanh cong.";
				if (num < ColumnItems.Count)
				{
					IEnumerable<string> values = from c in ColumnItems
						where !c.IsRenamed
						select c.OriginalName;
					MessageBox.Show($"Co {ColumnItems.Count - num} cot khong doi ten duoc:\n{string.Join(", ", values)}", "Canh Bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				else
				{
					MessageBox.Show($"Da doi ten thanh cong tat ca {num} cot!", "Thanh Cong", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = "Loi doi ten cot!";
				MessageBox.Show(ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Chua co cot nao trong danh sach!", "Thong Bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void Y0njfAn4wCs(object object_1)
	{
		if (CMjjfpKvBGV == null || !CMjjfpKvBGV.IsConnected)
		{
			MessageBox.Show("Chua ket noi ETABS!", "Thong Bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		if (string.IsNullOrEmpty(SelectedStory))
		{
			MessageBox.Show("Vui long chon Tang (Story) truoc!", "Thong Bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		try
		{
			StatusMessage = "Dang quet dam tang " + SelectedStory + "...";
			List<string> list;
			if (OnlySelectedBeams)
			{
				list = CMjjfpKvBGV.KZEjf0yeVbx();
				if (list.Count == 0)
				{
					MessageBox.Show("Khong co dam nao duoc chon tren ETABS!\nVui long sang ETABS chon cac dam truoc.", "Chua Chon Dam", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					StatusMessage = "Vui long chon dam tren ETABS.";
					return;
				}
			}
			else
			{
				list = CMjjfpKvBGV.YNtjfX7Ff58();
			}
			List<EtabsFrameRenameItem> list2 = (from xgpwRYjf9VPS5cuWNYs0_0 in CMjjfpKvBGV.VwejfWnw5fh(list, "Beam")
				where xgpwRYjf9VPS5cuWNYs0_0.StoryName == SelectedStory
				select xgpwRYjf9VPS5cuWNYs0_0).ToList();
			if (list2.Count == 0)
			{
				MessageBox.Show("Khong tim thay dam nao tren tang '" + SelectedStory + "'.", "Khong Co Dam", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				StatusMessage = "Khong tim thay dam.";
				return;
			}
			string string_ = ((!string.IsNullOrWhiteSpace(StoryPrefix)) ? StoryPrefix.Trim() : "0");
			CMjjfpKvBGV.zKJjf8KAskP(list2, string_, BeamNameFormat);
			BeamItems.Clear();
			foreach (EtabsFrameRenameItem item in list2)
			{
				BeamItems.Add(item);
			}
			StatusMessage = $"Da quet {list2.Count} dam tren tang {SelectedStory}.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi quet dam!";
			MessageBox.Show(ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void nXXjfFPykg6(object object_1)
	{
		if (CMjjfpKvBGV == null || !CMjjfpKvBGV.IsConnected)
		{
			MessageBox.Show("Chua ket noi ETABS!", "Thong Bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		if (BeamItems.Count != 0)
		{
			try
			{
				StatusMessage = "Dang doi ten dam...";
				int num = CMjjfpKvBGV.hKajf7HZJ01(BeamItems.ToList());
				StatusMessage = $"Da doi ten {num}/{BeamItems.Count} dam thanh cong.";
				if (num < BeamItems.Count)
				{
					IEnumerable<string> values = from b in BeamItems
						where !b.IsRenamed
						select b.OriginalName;
					MessageBox.Show($"Co {BeamItems.Count - num} dam khong doi ten duoc:\n{string.Join(", ", values)}", "Canh Bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				else
				{
					MessageBox.Show($"Da doi ten thanh cong tat ca {num} dam!", "Thanh Cong", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = "Loi doi ten dam!";
				MessageBox.Show(ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Chua co dam nao trong danh sach!", "Thong Bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	protected void SCxjfYFkiUH([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	[CompilerGenerated]
	private bool Pdejfdm4JbG(EtabsFrameRenameItem xgpwRYjf9VPS5cuWNYs0_0)
	{
		return xgpwRYjf9VPS5cuWNYs0_0.StoryName == SelectedStory;
	}

	internal static bool iDYnYT68071xug1Vf5vJ()
	{
		return n1xoWr68XRgr4o4TAaNb == null;
	}
}
