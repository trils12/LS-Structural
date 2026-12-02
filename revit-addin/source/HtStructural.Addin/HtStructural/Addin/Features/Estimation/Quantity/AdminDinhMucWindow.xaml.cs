using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Markup;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public partial class AdminDinhMucWindow : BaseWindow, IComponentConnector
{
	private class KhhPfATp53R1jsgKL8qs
	{
		[CompilerGenerated]
		private string tDfTpu1oRFB;

		[CompilerGenerated]
		private string TawTp1m2MTG;

		[CompilerGenerated]
		private string ENaTp7wY020;

		internal static object USkDdDrfSg3nDqxtv75s;

		public string MaHieu
		{
			[CompilerGenerated]
			get
			{
				return tDfTpu1oRFB;
			}
			[CompilerGenerated]
			set
			{
				tDfTpu1oRFB = value;
			}
		}

		public string TenCongTac
		{
			[CompilerGenerated]
			get
			{
				return TawTp1m2MTG;
			}
			[CompilerGenerated]
			set
			{
				TawTp1m2MTG = value;
			}
		}

		public string DonVi
		{
			[CompilerGenerated]
			get
			{
				return ENaTp7wY020;
			}
			[CompilerGenerated]
			set
			{
				ENaTp7wY020 = value;
			}
		}

		public KhhPfATp53R1jsgKL8qs(DinhMucItem dinhMucItem_0)
		{
			MaHieu = dinhMucItem_0.MaHieu;
			TenCongTac = dinhMucItem_0.TenCongTac;
			DonVi = dinhMucItem_0.DonVi;
		}

		internal static bool SWgiuHrfWaahv05FlBhp()
		{
			return USkDdDrfSg3nDqxtv75s == null;
		}
	}

	private class rhavAZTpOB0ZFXk9THGw
	{
		[CompilerGenerated]
		private string ua2Tpq0DIoL = string.Empty;

		[CompilerGenerated]
		private int hAdTpgcEmxT;

		private static object VEFCCUrf5ZydPh2y95G3;

		public string Prefix
		{
			[CompilerGenerated]
			get
			{
				return ua2Tpq0DIoL;
			}
			[CompilerGenerated]
			set
			{
				ua2Tpq0DIoL = value;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return hAdTpgcEmxT;
			}
			[CompilerGenerated]
			set
			{
				hAdTpgcEmxT = value;
			}
		}

		public override string ToString()
		{
			return $"{Prefix} ({Count})";
		}

		internal static bool jrGn7urfu67L1S70ZcH0()
		{
			return VEFCCUrf5ZydPh2y95G3 == null;
		}
	}

	private class TIOF7UTpa2UAVIMHZe3H
	{
		[CompilerGenerated]
		private string KF8TpKe3WVL = string.Empty;

		[CompilerGenerated]
		private string SX6TpEw5hVr = string.Empty;

		[CompilerGenerated]
		private string BwETp4iqqp7 = string.Empty;

		internal static object MtxUqXrf78cEpWk2RgvI;

		public string MaHieu
		{
			[CompilerGenerated]
			get
			{
				return KF8TpKe3WVL;
			}
			[CompilerGenerated]
			set
			{
				KF8TpKe3WVL = value;
			}
		}

		public string TenCongTac
		{
			[CompilerGenerated]
			get
			{
				return SX6TpEw5hVr;
			}
			[CompilerGenerated]
			set
			{
				SX6TpEw5hVr = value;
			}
		}

		public string DonVi
		{
			[CompilerGenerated]
			get
			{
				return BwETp4iqqp7;
			}
			[CompilerGenerated]
			set
			{
				BwETp4iqqp7 = value;
			}
		}

		internal static bool g2UT5qrfOVM6GDkuLa41()
		{
			return MtxUqXrf78cEpWk2RgvI == null;
		}
	}

	private readonly DinhMucDataService bXNncTkESDD;

	private readonly Dictionary<string, ObservableCollection<KhhPfATp53R1jsgKL8qs>> Jwrnc3Qk5kA = new Dictionary<string, ObservableCollection<KhhPfATp53R1jsgKL8qs>>();

	private string sOhncZenVW6 = string.Empty;

	private string ch9ncPOWgB6 = string.Empty;

	private bool YrkncR1i40s;

	private static object LrV0PrhKXMOh8u1O1t60;

	public AdminDinhMucWindow()
	{
		InitializeComponent();
		bXNncTkESDD = DinhMucDataService.Instance;
		UnknNtjHNQQ();
	}

	private void UnknNtjHNQQ()
	{
		((ItemsControl)PrefixListBox).Items.Clear();
		Jwrnc3Qk5kA.Clear();
		HashSet<string> WLCTpFQqd1A = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "A", "B", "C", "D", "E", "F" };
		foreach (IGrouping<string, DinhMucItem> item in (from item in bXNncTkESDD.AllItems.ToList()
			group item by eFYnNzMIdyd(item.MaHieu) into g
			where !WLCTpFQqd1A.Contains(g.Key)
			orderby g.Key
			select g).ToList())
		{
			rhavAZTpOB0ZFXk9THGw newItem = new rhavAZTpOB0ZFXk9THGw
			{
				Prefix = item.Key,
				Count = item.Count()
			};
			((ItemsControl)PrefixListBox).Items.Add(newItem);
			ObservableCollection<KhhPfATp53R1jsgKL8qs> value = new ObservableCollection<KhhPfATp53R1jsgKL8qs>(item.Select((DinhMucItem item) => new KhhPfATp53R1jsgKL8qs(item)).ToList());
			Jwrnc3Qk5kA[item.Key] = value;
		}
		if (((ItemsControl)PrefixListBox).Items.Count > 0)
		{
			((Selector)PrefixListBox).SelectedIndex = 0;
		}
		odHncn5SA7F();
	}

	private string eFYnNzMIdyd(string string_2)
	{
		if (string.IsNullOrWhiteSpace(string_2))
		{
			return "Khác";
		}
		string[] array = string_2.Split('.');
		if (array.Length != 0 && !string.IsNullOrWhiteSpace(array[0]))
		{
			return array[0].ToUpperInvariant();
		}
		if (string_2.Length >= 2)
		{
			return string_2.Substring(0, 2).ToUpperInvariant();
		}
		if (string_2.Length <= 0)
		{
			return "Khác";
		}
		return string_2.Substring(0, 1).ToUpperInvariant();
	}

	private void bnbncVJqvW4(object sender, TextChangedEventArgs e)
	{
		sOhncZenVW6 = ((TextBox)SearchTextBox).Text ?? string.Empty;
		odHncn5SA7F();
	}

	private void odHncn5SA7F()
	{
		string dtETpdXpedu = sOhncZenVW6.Trim().ToLowerInvariant();
		if (string.IsNullOrEmpty(ch9ncPOWgB6) || !Jwrnc3Qk5kA.TryGetValue(ch9ncPOWgB6, out var value))
		{
			return;
		}
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(value);
		if (defaultView == null)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(dtETpdXpedu))
		{
			defaultView.Filter = (object item) =>
			{
				if (!(item is KhhPfATp53R1jsgKL8qs { MaHieu: var maHieu } khhPfATp53R1jsgKL8qs))
				{
					return false;
				}
				return (maHieu != null && maHieu.ToLowerInvariant().Contains(dtETpdXpedu)) || (khhPfATp53R1jsgKL8qs.TenCongTac?.ToLowerInvariant().Contains(dtETpdXpedu) ?? false);
			};
		}
		else
		{
			defaultView.Filter = null;
		}
		defaultView.Refresh();
	}

	private void HS0ncshmNoQ(object sender, RoutedEventArgs e)
	{
		((TextBox)SearchTextBox).Text = string.Empty;
	}

	private void cZsncHiLkUn(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)PrefixListBox).SelectedItem is rhavAZTpOB0ZFXk9THGw rhavAZTpOB0ZFXk9THGw2)
		{
			ch9ncPOWgB6 = rhavAZTpOB0ZFXk9THGw2.Prefix;
			if (Jwrnc3Qk5kA.TryGetValue(rhavAZTpOB0ZFXk9THGw2.Prefix, out var value))
			{
				((ItemsControl)MainDataGrid).ItemsSource = value;
				odHncn5SA7F();
			}
		}
	}

	private void FYdncU5db2r(object sender, RoutedEventArgs e)
	{
		try
		{
			EditDinhMucDialog editDinhMucDialog = new EditDinhMucDialog();
			if (editDinhMucDialog.ShowDialog() != true)
			{
				return;
			}
			if (!string.IsNullOrWhiteSpace(editDinhMucDialog.MaHieu))
			{
				if (bXNncTkESDD.ItemsByCode.ContainsKey(editDinhMucDialog.MaHieu))
				{
					MessageBox.Show(string.Format(Strings.Common_Msg_MaHieuExists, editDinhMucDialog.MaHieu), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
					return;
				}
				bXNncTkESDD.zbusilXAI5Y(editDinhMucDialog.MaHieu, editDinhMucDialog.TenCongTac, editDinhMucDialog.DonVi);
				string text = eFYnNzMIdyd(editDinhMucDialog.MaHieu);
				UnknNtjHNQQ();
				foreach (rhavAZTpOB0ZFXk9THGw item in (IEnumerable)((ItemsControl)PrefixListBox).Items)
				{
					if (item.Prefix == text)
					{
						((Selector)PrefixListBox).SelectedItem = item;
						break;
					}
				}
				MessageBox.Show(Strings.Common_Msg_AddedDinhMuc, Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_CodeMustNotEmpty, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void D2OncLKVLVa(object sender, RoutedEventArgs e)
	{
		try
		{
			KhhPfATp53R1jsgKL8qs khhPfATp53R1jsgKL8qs = JGNncc7xmyU();
			if (khhPfATp53R1jsgKL8qs == null)
			{
				MessageBox.Show(Strings.Common_Msg_PleaseSelectDinhMucEdit, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			EditDinhMucDialog editDinhMucDialog = new EditDinhMucDialog(khhPfATp53R1jsgKL8qs.MaHieu, khhPfATp53R1jsgKL8qs.TenCongTac, khhPfATp53R1jsgKL8qs.DonVi);
			if (editDinhMucDialog.ShowDialog() != true)
			{
				return;
			}
			if (string.IsNullOrWhiteSpace(editDinhMucDialog.MaHieu))
			{
				MessageBox.Show(Strings.Common_Msg_CodeMustNotEmpty, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			string maHieu = khhPfATp53R1jsgKL8qs.MaHieu;
			if (bXNncTkESDD.gsLsi9lbMAC(maHieu, editDinhMucDialog.MaHieu, editDinhMucDialog.TenCongTac, editDinhMucDialog.DonVi))
			{
				UnknNtjHNQQ();
				MessageBox.Show(Strings.Common_Msg_UpdatedDinhMuc, Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_CannotUpdateDinhMuc, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void AGXncCdpMyI(object sender, RoutedEventArgs e)
	{
		try
		{
			KhhPfATp53R1jsgKL8qs khhPfATp53R1jsgKL8qs = JGNncc7xmyU();
			if (khhPfATp53R1jsgKL8qs == null)
			{
				MessageBox.Show(Strings.Common_Msg_PleaseSelectDinhMucDelete, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else if (MessageBox.Show("Bạn có chắc chắn muốn xóa định mức:\n\nMã hiệu: " + khhPfATp53R1jsgKL8qs.MaHieu + "\nTên: " + khhPfATp53R1jsgKL8qs.TenCongTac, Strings.Common_Msg_ConfirmDelete, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				if (bXNncTkESDD.h0ksixQdLf3(khhPfATp53R1jsgKL8qs.MaHieu))
				{
					UnknNtjHNQQ();
					MessageBox.Show(Strings.Common_Msg_DeletedDinhMuc, Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				else
				{
					MessageBox.Show(Strings.Common_Msg_CannotDeleteDinhMuc, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void Fi8ncinRFIH(object sender, RoutedEventArgs e)
	{
		try
		{
			if (MessageBox.Show("Bạn có chắc chắn muốn KHÔI PHỤC DỮ LIỆU GỐC?\n\n⚠\ufe0f CẢNH BÁO: Hành động này sẽ XÓA TOÀN BỘ dữ liệu định mức hiện tại trong Database và nạp lại dữ liệu mặc định ban đầu.\nDữ liệu đã xóa không thể khôi phục lại được.", "Xác nhận khôi phục", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
			{
				bXNncTkESDD.teHsimZGOr9();
				UnknNtjHNQQ();
				MessageBox.Show(Strings.Common_Msg_RestoredOriginalData, Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void XWLnceYS4DI(object sender, RoutedEventArgs e)
	{
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "SQLite Database (*.db)|*.db|All Files (*.*)|*.*",
				Title = "Chọn file DinhMuc.db",
				FileName = "DinhMuc.db",
				InitialDirectory = folderPath
			};
			string[] array = new string[4]
			{
				Path.Combine(folderPath, "HtStructural", "2026", "Resources", "Dtxd"),
				Path.Combine(folderPath, "HtStructural", "2025", "Resources", "Dtxd"),
				Path.Combine(folderPath, "HtStructural", "2024", "Resources", "Dtxd"),
				Path.Combine(folderPath, "HtStructural", "2023", "Resources", "Dtxd")
			};
			foreach (string text in array)
			{
				if (Directory.Exists(text))
				{
					openFileDialog.InitialDirectory = text;
					break;
				}
			}
			if (openFileDialog.ShowDialog() == true)
			{
				string fileName = openFileDialog.FileName;
				bXNncTkESDD.kaRsicB6FtC(fileName);
				MessageBox.Show($"Đã cài đặt thành công!\n\nNguồn: {fileName}\nĐích: {bXNncTkESDD.DatabasePath}\n\nDữ liệu đã được tải lại.", Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
				UnknNtjHNQQ();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void JYFnclQ28kn(object sender, RoutedEventArgs e)
	{
		try
		{
			if (((Selector)PrefixListBox).SelectedItem is rhavAZTpOB0ZFXk9THGw rhavAZTpOB0ZFXk9THGw2)
			{
				if (MessageBox.Show("Bạn có chắc chắn muốn xóa TOÀN BỘ các mã thuộc nhóm '" + rhavAZTpOB0ZFXk9THGw2.Prefix + "'?\n\nLưu ý: Chỉ các mã do người dùng nhập (User-defined) mới bị xóa. Dữ liệu hệ thống sẽ được giữ lại.", "Xác nhận xóa nhóm", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
				{
					int num = bXNncTkESDD.aEVsiN8wuuH(rhavAZTpOB0ZFXk9THGw2.Prefix);
					if (num > 0)
					{
						UnknNtjHNQQ();
						MessageBox.Show(string.Format(Strings.Common_Msg_DeletedCodeGroup, num, rhavAZTpOB0ZFXk9THGw2.Prefix), Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
					else
					{
						MessageBox.Show("Không có dữ liệu người dùng nào trong nhóm '" + rhavAZTpOB0ZFXk9THGw2.Prefix + "' để xóa (hoặc nhóm này chỉ chứa dữ liệu hệ thống).", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
				}
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_PleaseSelectGroupToDelete, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void Bc2ncM26Ow7(object sender, RoutedEventArgs e)
	{
		try
		{
			if (MessageBox.Show("Bạn có chắc chắn muốn XÓA DỮ LIỆU NHẬP?\n\nHành động này sẽ xóa tất cả các định mức do bạn thêm thủ công hoặc import từ CSV.\nDữ liệu gốc của phần mềm sẽ được GIỮ NGUYÊN.", Strings.Common_Msg_ConfirmDelete, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				bXNncTkESDD.HTesijfmyus();
				UnknNtjHNQQ();
				MessageBox.Show(Strings.Common_Msg_DeletedUserData, Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void scSnc91WYxE(object sender, RoutedEventArgs e)
	{
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
				Title = "Chọn file CSV để import"
			};
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			List<TIOF7UTpa2UAVIMHZe3H> list = t2encxWjwkW(openFileDialog.FileName);
			if (list != null && list.Count != 0)
			{
				List<(string, string, string)> list2 = new List<(string, string, string)>();
				int num = 0;
				int num2 = 0;
				foreach (TIOF7UTpa2UAVIMHZe3H item in list)
				{
					try
					{
						if (string.IsNullOrWhiteSpace(item.MaHieu))
						{
							num2++;
						}
						else if (!bXNncTkESDD.ItemsByCode.ContainsKey(item.MaHieu))
						{
							list2.Add((item.MaHieu, item.TenCongTac, item.DonVi));
						}
						else
						{
							num++;
						}
					}
					catch (Exception)
					{
						num2++;
					}
				}
				if (list2.Count > 0)
				{
					try
					{
						bXNncTkESDD.mOhsiMnhuok(list2);
					}
					catch (Exception ex2)
					{
						MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
						num2 += list2.Count;
						list2.Clear();
					}
				}
				int count = list2.Count;
				string text = $"Hoàn tất import:\n\n✓ Đã thêm: {count} định mức\n";
				if (num > 0)
				{
					text += $"⚠ Bỏ qua (trùng): {num} định mức\n";
				}
				if (num2 > 0)
				{
					text += $"✗ Lỗi: {num2} định mức\n";
				}
				MessageBox.Show(text, Strings.Common_Msg_ImportResult, MessageBoxButton.OK, (count <= 0) ? MessageBoxImage.Exclamation : MessageBoxImage.Asterisk);
				UnknNtjHNQQ();
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_CsvInvalidFormat, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex3)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private List<TIOF7UTpa2UAVIMHZe3H> t2encxWjwkW(string string_2)
	{
		List<TIOF7UTpa2UAVIMHZe3H> list = new List<TIOF7UTpa2UAVIMHZe3H>();
		try
		{
			using StreamReader streamReader = new StreamReader(string_2, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
			int num = 0;
			while (!streamReader.EndOfStream)
			{
				string text = streamReader.ReadLine();
				num++;
				if (num == 1 || string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				string[] array = TQZncmvup0l(text);
				if (array != null && array.Length >= 3)
				{
					string text2 = (array[0] ?? string.Empty).Trim();
					if (!string.IsNullOrEmpty(text2))
					{
						string tenCongTac = (array[1] ?? string.Empty).Trim();
						string donVi = (array[2] ?? string.Empty).Trim();
						list.Add(new TIOF7UTpa2UAVIMHZe3H
						{
							MaHieu = text2,
							TenCongTac = tenCongTac,
							DonVi = donVi
						});
					}
				}
			}
			return list;
		}
		catch (Exception ex)
		{
			throw new Exception(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), ex);
		}
	}

	private string[] TQZncmvup0l(string string_2)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		for (int i = 0; i < string_2.Length; i++)
		{
			char c = string_2[i];
			if (c == '"')
			{
				if (!flag || i + 1 >= string_2.Length || string_2[i + 1] != '"')
				{
					flag = !flag;
					continue;
				}
				stringBuilder.Append('"');
				i++;
			}
			else if (c != ',' || flag)
			{
				stringBuilder.Append(c);
			}
			else
			{
				list.Add(stringBuilder.ToString());
				stringBuilder.Clear();
			}
		}
		list.Add(stringBuilder.ToString());
		return list.ToArray();
	}

	private void r6MncjOWg9o(object sender, RoutedEventArgs e)
	{
		bXNncTkESDD.pg5siedrLcX();
		UnknNtjHNQQ();
		MessageBox.Show(Strings.Common_Msg_RefreshedData, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void AZFncNmsQkS(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private KhhPfATp53R1jsgKL8qs? JGNncc7xmyU()
	{
		return ((Selector)MainDataGrid).SelectedItem as KhhPfATp53R1jsgKL8qs;
	}


	internal static bool WnpWLUhK00sql4mAGV8f()
	{
		return LrV0PrhKXMOh8u1O1t60 == null;
	}
}
