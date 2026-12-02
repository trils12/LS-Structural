using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public partial class AddConstructionCodeDialog : BaseWindow, IComponentConnector
{
	private bool kXnGyi1bo9 = true;

	private readonly List<ConstructionCodeEntry> JdVGSVFVD2 = new List<ConstructionCodeEntry>();

	[CompilerGenerated]
	private string ze3GWfI0S7 = string.Empty;

	[CompilerGenerated]
	private string cntG8N6EvR = string.Empty;

	[CompilerGenerated]
	private string tfSG5j2qRp = string.Empty;

	private bool UaOGuwJBld;

	internal static object zNGpAvhusyU6q87y8wkR;

	public string MaHieu
	{
		[CompilerGenerated]
		get
		{
			return ze3GWfI0S7;
		}
		[CompilerGenerated]
		private set
		{
			ze3GWfI0S7 = value;
		}
	}

	public string TenCongTac
	{
		[CompilerGenerated]
		get
		{
			return cntG8N6EvR;
		}
		[CompilerGenerated]
		private set
		{
			cntG8N6EvR = value;
		}
	}

	public string DonVi
	{
		[CompilerGenerated]
		get
		{
			return tfSG5j2qRp;
		}
		[CompilerGenerated]
		private set
		{
			tfSG5j2qRp = value;
		}
	}

	public List<ConstructionCodeEntry> ImportedCodes => JdVGSVFVD2;

	public bool IsManualMode => kXnGyi1bo9;

	public AddConstructionCodeDialog()
	{
		InitializeComponent();
		Loaded += IfIGwnawWt;
	}

	private void IfIGwnawWt(object sender, RoutedEventArgs e)
	{
		((UIElement)MaHieuTextBox).Focus();
		((ToggleButton)ManualModeRadio).Checked += qVcGQKxyak;
		((ToggleButton)CsvModeRadio).Checked += qVcGQKxyak;
	}

	private void qVcGQKxyak(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)ManualModeRadio).IsChecked != true)
		{
			if (((ToggleButton)CsvModeRadio).IsChecked == true)
			{
				kXnGyi1bo9 = false;
				((UIElement)ManualPanel).Visibility = Visibility.Collapsed;
				((UIElement)CsvPanel).Visibility = Visibility.Visible;
				((ContentControl)OkButton).Content = "Import CSV";
			}
		}
		else
		{
			kXnGyi1bo9 = true;
			((UIElement)ManualPanel).Visibility = Visibility.Visible;
			((UIElement)CsvPanel).Visibility = Visibility.Collapsed;
			((ContentControl)OkButton).Content = "Thêm Mới";
		}
	}

	private void A0dG67xtm1(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
			Title = "Chọn file CSV"
		};
		if (openFileDialog.ShowDialog(this) != true)
		{
			return;
		}
		try
		{
			CsvFilePathTextBox.Text = openFileDialog.FileName;
			jrfGrOwUgS(openFileDialog.FileName);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			CsvFilePathTextBox.Text = "Chưa chọn file...";
			CsvPreviewTextBox.Text = "Chọn file CSV để xem trước...";
		}
	}

	private void jrfGrOwUgS(string string_3)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		using (StreamReader streamReader = new StreamReader(string_3, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
		{
			while (!streamReader.EndOfStream && num < 5)
			{
				string value = streamReader.ReadLine();
				stringBuilder.AppendLine(value);
				num++;
			}
		}
		CsvPreviewTextBox.Text = stringBuilder.ToString();
	}

	private void PCrGXM3IJU(object sender, RoutedEventArgs e)
	{
		if (!kXnGyi1bo9)
		{
			yw6G2F3dYG();
		}
		else
		{
			m92G0TynB5();
		}
	}

	private void m92G0TynB5()
	{
		string text = ((TextBox)MaHieuTextBox).Text;
		object obj;
		if (text != null)
		{
			obj = text.Trim();
			if (obj != null)
			{
				goto IL_001f;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_001f;
		IL_0039:
		object obj2;
		string text2 = (string)obj2;
		string text3 = ((ComboBox)DonViComboBox).Text;
		object obj3;
		if (text3 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = text3.Trim();
			if (obj3 != null)
			{
				goto IL_0053;
			}
		}
		obj3 = string.Empty;
		goto IL_0053;
		IL_0053:
		string text4 = (string)obj3;
		string text5;
		if (!string.IsNullOrWhiteSpace(text5))
		{
			if (!string.IsNullOrWhiteSpace(text2))
			{
				if (!string.IsNullOrWhiteSpace(text4))
				{
					MaHieu = text5;
					TenCongTac = text2;
					DonVi = text4;
					DialogResult = true;
					Close();
				}
				else
				{
					MessageBox.Show("Vui lòng nhập Đơn Vị.", Strings.Common_Msg_MissingInfo, MessageBoxButton.OK, MessageBoxImage.Exclamation);
					((UIElement)DonViComboBox).Focus();
				}
			}
			else
			{
				MessageBox.Show("Vui lòng nhập Tên Công Tác.", Strings.Common_Msg_MissingInfo, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				((UIElement)TenCongTacTextBox).Focus();
			}
		}
		else
		{
			MessageBox.Show("Vui lòng nhập Mã Hiệu.", Strings.Common_Msg_MissingInfo, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			((UIElement)MaHieuTextBox).Focus();
		}
		return;
		IL_001f:
		text5 = (string)obj;
		string text6 = ((TextBox)TenCongTacTextBox).Text;
		if (text6 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = text6.Trim();
			if (obj2 != null)
			{
				goto IL_0039;
			}
		}
		obj2 = string.Empty;
		goto IL_0039;
	}

	private void yw6G2F3dYG()
	{
		string text = CsvFilePathTextBox.Text;
		if (string.IsNullOrWhiteSpace(text) || text == "Chưa chọn file...")
		{
			MessageBox.Show("Vui lòng chọn file CSV.", "Chưa chọn file", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		if (!File.Exists(text))
		{
			MessageBox.Show("File không tồn tại.", Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		try
		{
			JdVGSVFVD2.Clear();
			int num = 0;
			List<string> list = new List<string>();
			using (StreamReader streamReader = new StreamReader(text, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
			{
				while (!streamReader.EndOfStream)
				{
					num++;
					string text2 = streamReader.ReadLine();
					if (num == 1 || string.IsNullOrWhiteSpace(text2))
					{
						continue;
					}
					string[] array = Re5Gfgh8dy(text2);
					object obj2;
					if (array.Length >= 3)
					{
						string obj = array[0];
						if (obj == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = obj.Trim();
							if (obj2 != null)
							{
								goto IL_00c0;
							}
						}
						obj2 = string.Empty;
						goto IL_00c0;
					}
					list.Add($"Dòng {num}: Thiếu cột");
					continue;
					IL_00ee:
					object obj3;
					string donVi = (string)obj3;
					string text3;
					string tenCongTac;
					if (string.IsNullOrWhiteSpace(text3))
					{
						list.Add($"Dòng {num}: Mã hiệu trống");
					}
					else
					{
						JdVGSVFVD2.Add(new ConstructionCodeEntry
						{
							MaHieu = text3,
							TenCongTac = tenCongTac,
							DonVi = donVi
						});
					}
					continue;
					IL_00c0:
					text3 = (string)obj2;
					string obj4 = array[1];
					object obj5;
					if (obj4 == null)
					{
						obj5 = null;
					}
					else
					{
						obj5 = obj4.Trim();
						if (obj5 != null)
						{
							goto IL_00d4;
						}
					}
					obj5 = string.Empty;
					goto IL_00d4;
					IL_00d4:
					tenCongTac = (string)obj5;
					string obj6 = array[2];
					if (obj6 != null)
					{
						obj3 = obj6.Trim();
						if (obj3 != null)
						{
							goto IL_00ee;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = string.Empty;
					goto IL_00ee;
				}
			}
			if (JdVGSVFVD2.Count != 0)
			{
				string text4 = string.Format(Strings.Common_Msg_ReadDinhMucFromCSV, JdVGSVFVD2.Count);
				if (list.Count > 0)
				{
					text4 += $"\n\nCó {list.Count} dòng bị lỗi (đã bỏ qua).";
				}
				if (MessageBox.Show(text4 + "\n\nBạn có muốn import không?", "Xác nhận Import", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
				{
					DialogResult = true;
					Close();
				}
				return;
			}
			string text5 = "Không tìm thấy dữ liệu hợp lệ trong file CSV.";
			if (list.Count > 0)
			{
				text5 = text5 + "\n\nLỗi:\n" + string.Join("\n", list.Take(10));
				if (list.Count > 10)
				{
					text5 += $"\n... và {list.Count - 10} lỗi khác";
				}
			}
			MessageBox.Show(text5, "Không có dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private static string[] Re5Gfgh8dy(string string_3)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		for (int i = 0; i < string_3.Length; i++)
		{
			char c = string_3[i];
			if (c == '"')
			{
				if (!flag || i + 1 >= string_3.Length || string_3[i + 1] != '"')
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

	private void JZrGIYKLa0(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool ertJJThuHl6VQrua2oSo()
	{
		return zNGpAvhusyU6q87y8wkR == null;
	}
}
