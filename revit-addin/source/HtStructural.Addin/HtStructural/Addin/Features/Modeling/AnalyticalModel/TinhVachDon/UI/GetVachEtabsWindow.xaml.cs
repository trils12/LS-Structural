using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using CSiAPIv1;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public partial class GetVachEtabsWindow : BaseWindow, INotifyPropertyChanged, IComponentConnector
{
	private cOAPI lGRNHZ69kyR;

	private cSapModel F71NHPEP4Ci;

	private bool e3KNHRM1bHX;

	private string EE7NHJFNW8K = "chưa kết nối";

	[CompilerGenerated]
	private ObservableCollection<PierSelectionItem> sJ0NHD5bFVL = new ObservableCollection<PierSelectionItem>();

	[CompilerGenerated]
	private ObservableCollection<PierSelectionItem> R3ENHbiNbDa = new ObservableCollection<PierSelectionItem>();

	[CompilerGenerated]
	private ObservableCollection<ComboSelectionItem> jnHNHvdRKMi = new ObservableCollection<ComboSelectionItem>();

	[CompilerGenerated]
	private ObservableCollection<ComboSelectionItem> mgZNHBjo03d = new ObservableCollection<ComboSelectionItem>();

	private readonly TinhVachDonWindow B62NHGklJUA;

	private bool MmLNHhCTOQe;

	internal static object r75i496OTW9XXtAhRLV1;

	public ObservableCollection<PierSelectionItem> AvailablePiers
	{
		[CompilerGenerated]
		get
		{
			return sJ0NHD5bFVL;
		}
		[CompilerGenerated]
		set
		{
			sJ0NHD5bFVL = value;
		}
	}

	public ObservableCollection<PierSelectionItem> SelectedPiers
	{
		[CompilerGenerated]
		get
		{
			return R3ENHbiNbDa;
		}
		[CompilerGenerated]
		set
		{
			R3ENHbiNbDa = value;
		}
	}

	public ObservableCollection<ComboSelectionItem> AvailableCombos
	{
		[CompilerGenerated]
		get
		{
			return jnHNHvdRKMi;
		}
		[CompilerGenerated]
		set
		{
			jnHNHvdRKMi = value;
		}
	}

	public ObservableCollection<ComboSelectionItem> SelectedCombos
	{
		[CompilerGenerated]
		get
		{
			return mgZNHBjo03d;
		}
		[CompilerGenerated]
		set
		{
			mgZNHBjo03d = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public GetVachEtabsWindow(TinhVachDonWindow tinhVachDonWindow_1)
	{
		B62NHGklJUA = tinhVachDonWindow_1;
		DataContext = this;
		InitializeComponent();
		((Run)StatusConnectionRun).Text = EE7NHJFNW8K;
	}

	private void oEyNsAmlE2m([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private void eXWNsFZ3oPt(object sender, RoutedEventArgs e)
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			object activeObject = EtabsCircularColumnConnector.GetActiveObject("CSI.ETABS.API.ETABSObject");
			if (activeObject == null)
			{
				MessageBox.Show("Không tìm thấy phiên bản ETABS đang hoạt động. Vui lòng mở ETABS.", "Lỗi kết nối", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			lGRNHZ69kyR = (cOAPI)activeObject;
			F71NHPEP4Ci = lGRNHZ69kyR.SapModel;
			F71NHPEP4Ci.SetPresentUnits(eUnits.N_mm_C);
			string modelFilename = F71NHPEP4Ci.GetModelFilename();
			if (string.IsNullOrEmpty(modelFilename))
			{
				EE7NHJFNW8K = "đã kết nối (mô hình chưa lưu)";
			}
			else
			{
				EE7NHJFNW8K = Path.GetFileName(modelFilename);
			}
			((Run)StatusConnectionRun).Text = EE7NHJFNW8K;
			((TextElement)StatusConnectionRun).Foreground = Brushes.Green;
			e3KNHRM1bHX = true;
			iGyNsYpr953();
			oQlNH9LfNKU();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Có lỗi khi kết nối ETABS: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			e3KNHRM1bHX = false;
			((Run)StatusConnectionRun).Text = "lỗi kết nối";
			((TextElement)StatusConnectionRun).Foreground = Brushes.Red;
		}
	}

	private void iGyNsYpr953()
	{
		if (!e3KNHRM1bHX || F71NHPEP4Ci == null)
		{
			return;
		}
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			F71NHPEP4Ci.PierLabel.GetNameList(ref NumberNames, ref MyName);
			AvailablePiers.Clear();
			SelectedPiers.Clear();
			if (MyName != null)
			{
				foreach (string item in MyName.OrderBy((string x) => x))
				{
					AvailablePiers.Add(new PierSelectionItem
					{
						Name = item,
						IsSelected = false
					});
				}
			}
			int NumberNames2 = 0;
			string[] MyName2 = null;
			F71NHPEP4Ci.RespCombo.GetNameList(ref NumberNames2, ref MyName2);
			AvailableCombos.Clear();
			SelectedCombos.Clear();
			if (MyName2 != null)
			{
				foreach (string item2 in MyName2.OrderBy((string x) => x))
				{
					AvailableCombos.Add(new ComboSelectionItem
					{
						Name = item2,
						IsSelected = false
					});
				}
			}
			qXgNsd2VWya();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi nạp danh sách vách/tổ hợp từ ETABS: " + ex.Message, "Lỗi nạp dữ liệu", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void qXgNsd2VWya()
	{
		int count = SelectedPiers.Count;
		int value = AvailablePiers.Count + SelectedPiers.Count;
		int count2 = SelectedCombos.Count;
		int value2 = AvailableCombos.Count + SelectedCombos.Count;
		SummaryTxt.Text = $"{count}/{value} pier, {count2}/{value2} tổ hợp được chọn.";
	}

	private void pfuNsppVJol(object sender, RoutedEventArgs e)
	{
		foreach (PierSelectionItem item in ((ListBox)AvailablePiersListBox).SelectedItems.Cast<PierSelectionItem>().ToList())
		{
			AvailablePiers.Remove(item);
			item.IsSelected = true;
			SelectedPiers.Add(item);
		}
		qXgNsd2VWya();
	}

	private void ICYNstNckCD(object sender, RoutedEventArgs e)
	{
		foreach (PierSelectionItem item in ((ListBox)SelectedPiersListBox).SelectedItems.Cast<PierSelectionItem>().ToList())
		{
			SelectedPiers.Remove(item);
			item.IsSelected = false;
			AvailablePiers.Add(item);
		}
		qXgNsd2VWya();
	}

	private void I0GNsz1Rfbj(object sender, RoutedEventArgs e)
	{
		foreach (PierSelectionItem item in AvailablePiers.ToList())
		{
			AvailablePiers.Remove(item);
			item.IsSelected = true;
			SelectedPiers.Add(item);
		}
		qXgNsd2VWya();
	}

	private void UqONHVaQCvW(object sender, RoutedEventArgs e)
	{
		foreach (PierSelectionItem item in SelectedPiers.ToList())
		{
			SelectedPiers.Remove(item);
			item.IsSelected = false;
			AvailablePiers.Add(item);
		}
		qXgNsd2VWya();
	}

	private void CKENHnP1cSB(object sender, MouseButtonEventArgs e)
	{
		if (((Selector)AvailablePiersListBox).SelectedItem is PierSelectionItem pierSelectionItem)
		{
			AvailablePiers.Remove(pierSelectionItem);
			pierSelectionItem.IsSelected = true;
			SelectedPiers.Add(pierSelectionItem);
			qXgNsd2VWya();
		}
	}

	private void S1ONHsObv2A(object sender, MouseButtonEventArgs e)
	{
		if (((Selector)SelectedPiersListBox).SelectedItem is PierSelectionItem pierSelectionItem)
		{
			SelectedPiers.Remove(pierSelectionItem);
			pierSelectionItem.IsSelected = false;
			AvailablePiers.Add(pierSelectionItem);
			qXgNsd2VWya();
		}
	}

	private void pQlNHHpw0Rq(object sender, RoutedEventArgs e)
	{
		foreach (ComboSelectionItem item in ((ListBox)AvailableCombosListBox).SelectedItems.Cast<ComboSelectionItem>().ToList())
		{
			AvailableCombos.Remove(item);
			item.IsSelected = true;
			SelectedCombos.Add(item);
		}
		qXgNsd2VWya();
	}

	private void EC5NHUDJoMS(object sender, RoutedEventArgs e)
	{
		foreach (ComboSelectionItem item in ((ListBox)SelectedCombosListBox).SelectedItems.Cast<ComboSelectionItem>().ToList())
		{
			SelectedCombos.Remove(item);
			item.IsSelected = false;
			AvailableCombos.Add(item);
		}
		qXgNsd2VWya();
	}

	private void tjeNHLk4dJL(object sender, RoutedEventArgs e)
	{
		foreach (ComboSelectionItem item in AvailableCombos.ToList())
		{
			AvailableCombos.Remove(item);
			item.IsSelected = true;
			SelectedCombos.Add(item);
		}
		qXgNsd2VWya();
	}

	private void TrdNHCNqP8s(object sender, RoutedEventArgs e)
	{
		foreach (ComboSelectionItem item in SelectedCombos.ToList())
		{
			SelectedCombos.Remove(item);
			item.IsSelected = false;
			AvailableCombos.Add(item);
		}
		qXgNsd2VWya();
	}

	private void DKQNHiaN97F(object sender, MouseButtonEventArgs e)
	{
		if (((Selector)AvailableCombosListBox).SelectedItem is ComboSelectionItem comboSelectionItem2)
		{
			AvailableCombos.Remove(comboSelectionItem2);
			comboSelectionItem2.IsSelected = true;
			SelectedCombos.Add(comboSelectionItem2);
			qXgNsd2VWya();
		}
	}

	private void CwWNHeyJDXE(object sender, MouseButtonEventArgs e)
	{
		if (((Selector)SelectedCombosListBox).SelectedItem is ComboSelectionItem comboSelectionItem2)
		{
			SelectedCombos.Remove(comboSelectionItem2);
			comboSelectionItem2.IsSelected = false;
			AvailableCombos.Add(comboSelectionItem2);
			qXgNsd2VWya();
		}
	}

	private void iHINHlSxcOv(object sender, RoutedEventArgs e)
	{
		if (ManualPanel != null)
		{
			((UIElement)ManualPanel).IsEnabled = ((ToggleButton)ManualMappingChk).IsChecked == true;
		}
	}

	private void mqdNHMnMBLY(object sender, RoutedEventArgs e)
	{
		oQlNH9LfNKU(bool_3: true);
	}

	private void oQlNH9LfNKU(bool bool_3 = false)
	{
		if (!e3KNHRM1bHX || F71NHPEP4Ci == null)
		{
			return;
		}
		try
		{
			F71NHPEP4Ci.SetPresentUnits(eUnits.N_mm_C);
			Dictionary<string, (double, double, double)> dictionary_ = wJsNHxJZQvG(out var _, out var _);
			b2bNHmv9Jpm(dictionary_, out var list_3, out var list_4, out var list_5);
			string text = "M3";
			double num = 1.0;
			string string_ = "";
			if (list_3.Count <= 0 || list_4.Count <= 0)
			{
				string_ = "Không tìm đủ các trường hợp tải ngang để tự động dò hướng vách. Dùng mặc định M3 -> Mx.";
			}
			else
			{
				string string_2 = list_3[0];
				string string_3 = list_4[0];
				string text2 = NuVNHjTLEq2(string_2, string_3, out string_);
				if (text2 == "M2" || text2 == "M3")
				{
					text = text2;
					if (text == "M3")
					{
					}
				}
			}
			if (list_5.Count <= 0)
			{
				string_ += "\nKhông có trường hợp tải đứng để kiểm tra dấu lực dọc. Giữ nguyên dấu.";
			}
			else
			{
				string string_4 = list_5[0];
				num = U00NHN1woUN(string_4, out var string_5);
				string_ = string_ + "\n" + string_5;
			}
			if (MxFromCb != null)
			{
				((Selector)MxFromCb).SelectedIndex = ((text == "M2") ? 1 : 0);
			}
			if (InvertNChk != null)
			{
				((ToggleButton)InvertNChk).IsChecked = num < 0.0;
			}
			if (bool_3)
			{
				MessageBox.Show($"Kết quả tự động nhận diện hệ trục:\n\n• Momen trong mặt phẳng: {text} -> Mx\n• Quy ước lực dọc nén: {((num >= 0.0) ? "Giữ nguyên dấu N" : "Đảo dấu N")}\n\nChi tiết:\n{string_}", "Nhận diện thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			if (bool_3)
			{
				MessageBox.Show("Có lỗi khi tự động dò hệ trục: " + ex.Message, "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
	}

	private Dictionary<string, (double, double, double)> wJsNHxJZQvG(out List<string> list_0, out List<string> list_1)
	{
		list_0 = new List<string>();
		list_1 = new List<string>();
		Dictionary<string, (double, double, double)> dictionary = new Dictionary<string, (double, double, double)>();
		int NumberNames = 0;
		string[] MyName = null;
		F71NHPEP4Ci.LoadCases.GetNameList(ref NumberNames, ref MyName);
		if (MyName != null)
		{
			list_0.AddRange(MyName);
		}
		int NumberNames2 = 0;
		string[] MyName2 = null;
		F71NHPEP4Ci.RespCombo.GetNameList(ref NumberNames2, ref MyName2);
		if (MyName2 != null)
		{
			list_1.AddRange(MyName2);
		}
		F71NHPEP4Ci.Results.Setup.DeselectAllCasesAndCombosForOutput();
		foreach (string item2 in list_0)
		{
			F71NHPEP4Ci.Results.Setup.SetCaseSelectedForOutput(item2);
		}
		foreach (string item3 in list_1)
		{
			F71NHPEP4Ci.Results.Setup.SetComboSelectedForOutput(item3);
		}
		int NumberResults = 0;
		string[] LoadCase = null;
		string[] StepType = null;
		double[] StepNum = null;
		double[] FX = null;
		double[] FY = null;
		double[] FZ = null;
		double[] MX = null;
		double[] ParamMy = null;
		double[] MZ = null;
		double GX = 0.0;
		double GY = 0.0;
		double GZ = 0.0;
		if (F71NHPEP4Ci.Results.BaseReact(ref NumberResults, ref LoadCase, ref StepType, ref StepNum, ref FX, ref FY, ref FZ, ref MX, ref ParamMy, ref MZ, ref GX, ref GY, ref GZ) == 0 && NumberResults > 0 && LoadCase != null)
		{
			for (int i = 0; i < NumberResults; i++)
			{
				string text = LoadCase[i];
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				double num = FX[i];
				double num2 = FY[i];
				double item = FZ[i];
				if (dictionary.ContainsKey(text))
				{
					(double, double, double) tuple = dictionary[text];
					if (Math.Abs(num) + Math.Abs(num2) > Math.Abs(tuple.Item1) + Math.Abs(tuple.Item2))
					{
						dictionary[text] = (num, num2, item);
					}
				}
				else
				{
					dictionary[text] = (num, num2, item);
				}
			}
		}
		return dictionary;
	}

	private void b2bNHmv9Jpm(Dictionary<string, (double, double, double)> dictionary_0, out List<string> list_0, out List<string> list_1, out List<string> list_2, double double_0 = 5.0)
	{
		List<(double, string)> list = new List<(double, string)>();
		List<(double, string)> list2 = new List<(double, string)>();
		List<(double, string)> list3 = new List<(double, string)>();
		foreach (KeyValuePair<string, (double, double, double)> item4 in dictionary_0)
		{
			string key = item4.Key;
			double item = item4.Value.Item1;
			double item2 = item4.Value.Item2;
			double item3 = item4.Value.Item3;
			double val = Math.Max(Math.Abs(item), Math.Abs(item2));
			if (!(Math.Abs(item) <= double_0 * Math.Max(Math.Abs(item2), 1E-09)))
			{
				list.Add((Math.Abs(item), key));
			}
			if (!(Math.Abs(item2) <= double_0 * Math.Max(Math.Abs(item), 1E-09)))
			{
				list2.Add((Math.Abs(item2), key));
			}
			if (Math.Abs(item3) > double_0 * Math.Max(val, 1E-09))
			{
				list3.Add((Math.Abs(item3), key));
			}
		}
		list_0 = list.OrderByDescending(((double Val, string Name) t) => t.Val).Select(((double Val, string Name) t) => t.Name).ToList();
		list_1 = list2.OrderByDescending(((double Val, string Name) t) => t.Val).Select(((double Val, string Name) t) => t.Name).ToList();
		list_2 = list3.OrderByDescending(((double Val, string Name) t) => t.Val).Select(((double Val, string Name) t) => t.Name).ToList();
	}

	private string NuVNHjTLEq2(string string_1, string string_2, out string string_3)
	{
		string_3 = "";
		int num = 0;
		int num2 = 0;
		int NumberNames = 0;
		string[] MyName = null;
		F71NHPEP4Ci.PierLabel.GetNameList(ref NumberNames, ref MyName);
		if (MyName == null || MyName.Length == 0)
		{
			return "M3";
		}
		int num3 = 0;
		foreach (string item in MyName.Take(5))
		{
			int NumberStories = 0;
			string[] StoryName = null;
			double[] AxisAngle = null;
			int[] NumAreaObjs = null;
			int[] NumLineObjs = null;
			double[] WidthBot = null;
			double[] ThicknessBot = null;
			double[] WidthTop = null;
			double[] ThicknessTop = null;
			string[] MatProp = null;
			double[] CGBotX = null;
			double[] CGBotY = null;
			double[] CGBotZ = null;
			double[] CGTopX = null;
			double[] CGTopY = null;
			double[] CGTopZ = null;
			if (F71NHPEP4Ci.PierLabel.GetSectionProperties(item, ref NumberStories, ref StoryName, ref AxisAngle, ref NumAreaObjs, ref NumLineObjs, ref WidthBot, ref ThicknessBot, ref WidthTop, ref ThicknessTop, ref MatProp, ref CGBotX, ref CGBotY, ref CGBotZ, ref CGTopX, ref CGTopY, ref CGTopZ) != 0 || AxisAngle == null || AxisAngle.Length == 0)
			{
				continue;
			}
			double num4 = AxisAngle[0] % 180.0;
			bool flag = Math.Min(num4, 180.0 - num4) <= 20.0;
			bool flag2 = Math.Abs(num4 - 90.0) <= 20.0;
			if (!flag && !flag2)
			{
				continue;
			}
			F71NHPEP4Ci.Results.Setup.DeselectAllCasesAndCombosForOutput();
			F71NHPEP4Ci.Results.Setup.SetCaseSelectedForOutput(string_1);
			F71NHPEP4Ci.Results.Setup.SetCaseSelectedForOutput(string_2);
			int NumberResults = 0;
			string[] StoryName2 = null;
			string[] PierName = null;
			string[] LoadCase = null;
			string[] Location = null;
			double[] P = null;
			double[] V = null;
			double[] V2 = null;
			double[] T = null;
			double[] M = null;
			double[] M2 = null;
			if (F71NHPEP4Ci.Results.PierForce(ref NumberResults, ref StoryName2, ref PierName, ref LoadCase, ref Location, ref P, ref V, ref V2, ref T, ref M, ref M2) != 0 || NumberResults == 0 || M == null)
			{
				continue;
			}
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			for (int i = 0; i < NumberResults; i++)
			{
				if (!(PierName[i] != item))
				{
					if (LoadCase[i] == string_1)
					{
						num5 = Math.Max(num5, Math.Abs(M[i]));
						num6 = Math.Max(num6, Math.Abs(M2[i]));
					}
					else if (LoadCase[i] == string_2)
					{
						num7 = Math.Max(num7, Math.Abs(M[i]));
						num8 = Math.Max(num8, Math.Abs(M2[i]));
					}
				}
			}
			double num9 = ((!flag) ? num7 : num5);
			double num10 = (flag ? num6 : num8);
			double num11 = (flag ? num7 : num5);
			double num12 = (flag ? num8 : num6);
			if (num11 > 0.0 && num12 > 0.0)
			{
				double num13 = num9 / num11;
				if (!(num10 / num12 > num13))
				{
					num++;
				}
				else
				{
					num2++;
				}
				num3++;
			}
		}
		if (num3 == 0)
		{
			string_3 = "Không có dữ liệu lực uốn hợp lệ. Dùng mặc định M3 -> Mx.";
			return "M3";
		}
		string text = ((num2 >= num) ? "M3" : "M2");
		string_3 = $"Tự dò thành công trên {num3} vách: {text} tăng mạnh hơn khi uốn trong mặt phẳng (M3: {num2} phiếu, M2: {num} phiếu).";
		return text;
	}

	private double U00NHN1woUN(string string_1, out string string_2)
	{
		string_2 = "";
		try
		{
			F71NHPEP4Ci.Results.Setup.DeselectAllCasesAndCombosForOutput();
			F71NHPEP4Ci.Results.Setup.SetCaseSelectedForOutput(string_1);
			int NumberResults = 0;
			string[] StoryName = null;
			string[] PierName = null;
			string[] LoadCase = null;
			string[] Location = null;
			double[] P = null;
			double[] V = null;
			double[] V2 = null;
			double[] T = null;
			double[] M = null;
			double[] M2 = null;
			if (F71NHPEP4Ci.Results.PierForce(ref NumberResults, ref StoryName, ref PierName, ref LoadCase, ref Location, ref P, ref V, ref V2, ref T, ref M, ref M2) == 0 && NumberResults > 0 && P != null)
			{
				List<double> list = P.Take(NumberResults).ToList();
				list.Sort();
				double num = list[NumberResults / 2];
				if (num >= 0.0)
				{
					string_2 = $"Tải đứng '{string_1}' cho P trung vị = {num / 1000.0:F1} kN (dương) -> ETABS quy ước nén dương, đảo dấu lực dọc (-1.0).";
					return -1.0;
				}
				string_2 = $"Tải đứng '{string_1}' cho P trung vị = {num / 1000.0:F1} kN (âm) -> ETABS quy ước nén âm (trùng engine), giữ nguyên dấu.";
				return 1.0;
			}
		}
		catch (Exception ex)
		{
			string_2 = "Lỗi khi dò dấu lực dọc: " + ex.Message;
		}
		return 1.0;
	}

	private void U3QNHcXLCmZ(object sender, RoutedEventArgs e)
	{
		if (e3KNHRM1bHX && F71NHPEP4Ci != null)
		{
			List<string> list = SelectedPiers.Select((PierSelectionItem p) => p.Name).ToList();
			if (list.Count != 0)
			{
				List<string> list2 = SelectedCombos.Select((ComboSelectionItem c) => c.Name).ToList();
				if (list2.Count != 0)
				{
					eUnits? eUnits2 = null;
					try
					{
						eUnits2 = F71NHPEP4Ci.GetPresentUnits();
						if (F71NHPEP4Ci.SetPresentUnits(eUnits.N_mm_C) != 0)
						{
							throw new InvalidOperationException("Không đổi được đơn vị ETABS sang N–mm; dừng nhập để tránh sai đơn vị.");
						}
						Dictionary<string, double> dictionary = kV5NH3jhhp6();
						F71NHPEP4Ci.Results.Setup.DeselectAllCasesAndCombosForOutput();
						foreach (string item in list2)
						{
							F71NHPEP4Ci.Results.Setup.SetComboSelectedForOutput(item);
						}
						int n = 0;
						string[] StoryName = null;
						string[] PierName = null;
						string[] LoadCase = null;
						string[] Location = null;
						double[] P = null;
						double[] V = null;
						double[] V2 = null;
						double[] T = null;
						double[] M = null;
						double[] M2 = null;
						if (F71NHPEP4Ci.Results.PierForce(ref n, ref StoryName, ref PierName, ref LoadCase, ref Location, ref P, ref V, ref V2, ref T, ref M, ref M2) == 0 && n != 0 && P != null)
						{
							if (new Array[10] { StoryName, PierName, LoadCase, Location, P, V, V2, T, M, M2 }.Any((Array a) => a == null || a.Length < n))
							{
								throw new InvalidOperationException("ETABS trả về các mảng nội lực không đồng bộ; chưa nhập dữ liệu.");
							}
							string text = "M3";
							string text2 = "M2";
							double num = 1.0;
							double num2 = 1.0;
							double num3 = 1.0;
							if (((ToggleButton)ManualMappingChk).IsChecked != true)
							{
								Dictionary<string, (double, double, double)> dictionary_ = wJsNHxJZQvG(out var _, out var _);
								b2bNHmv9Jpm(dictionary_, out var list_3, out var list_4, out var list_5);
								string string_;
								if (list_3.Count > 0 && list_4.Count > 0)
								{
									string text3 = NuVNHjTLEq2(list_3[0], list_4[0], out string_);
									if (text3 == "M2" || text3 == "M3")
									{
										text = text3;
										text2 = ((text == "M3") ? "M2" : "M3");
									}
								}
								if (list_5.Count > 0)
								{
									num3 = U00NHN1woUN(list_5[0], out string_);
								}
							}
							else
							{
								text = ((((Selector)MxFromCb).SelectedIndex != 1) ? "M3" : "M2");
								text2 = ((text == "M3") ? "M2" : "M3");
								num = ((((ToggleButton)InvertMxChk).IsChecked == true) ? (-1.0) : 1.0);
								num2 = ((((ToggleButton)InvertMyChk).IsChecked == true) ? (-1.0) : 1.0);
								num3 = ((((ToggleButton)InvertNChk).IsChecked != true) ? 1.0 : (-1.0));
							}
							EtabsMomentAxisMapping etabsMomentAxisMapping = new EtabsMomentAxisMapping(text, text2, num, num2, num3);
							string text4 = null;
							if (((Selector)LocFilterCb).SelectedIndex != 1)
							{
								if (((Selector)LocFilterCb).SelectedIndex == 2)
								{
									text4 = "Bottom";
								}
							}
							else
							{
								text4 = "Top";
							}
							ObservableCollection<PierForceInputItem> observableCollection = new ObservableCollection<PierForceInputItem>();
							HashSet<string> hashSet = new HashSet<string>();
							Dictionary<string, HashSet<string>> dictionary2 = new Dictionary<string, HashSet<string>>();
							for (int num4 = 0; num4 < n; num4++)
							{
								if (!string.IsNullOrEmpty(PierName[num4]) && list.Contains(PierName[num4]) && (text4 == null || Location[num4].Equals(text4, StringComparison.OrdinalIgnoreCase)))
								{
									EtabsPierForceRow row = new EtabsPierForceRow
									{
										Story = StoryName[num4],
										Pier = PierName[num4],
										Combo = LoadCase[num4],
										Loc = Location[num4],
										P = P[num4],
										V2 = V[num4],
										V3 = V2[num4],
										T = T[num4],
										M2 = M[num4],
										M3 = M2[num4]
									};
									double[] array = etabsMomentAxisMapping.Apply(row);
									observableCollection.Add(new PierForceInputItem
									{
										IsChecked = true,
										PierName = PierName[num4],
										Story = StoryName[num4],
										LoadCombo = LoadCase[num4] + " (" + Location[num4] + ")",
										Location = Location[num4],
										SourceConvention = $"ETABS: N = {num3:+0;-0}·P; Mx = {num:+0;-0}·{text}; My = {num2:+0;-0}·{text2}; API N–mm → kN, kN·m. Vị trí {Location[num4]}. Kiểm tra mapping theo trục pier thực.",
										P = array[0] / 1000.0,
										M3 = array[1] / 1000000.0,
										M2 = array[2] / 1000000.0,
										V2 = V[num4] / 1000.0,
										V3 = V2[num4] / 1000.0,
										VInPlane = ((!(text == "M3")) ? V2[num4] : V[num4]) / 1000.0,
										VOutPlane = ((!(text == "M3")) ? V[num4] : V2[num4]) / 1000.0,
										T = T[num4] / 1000000.0
									});
									hashSet.Add(PierName[num4]);
									if (!dictionary2.ContainsKey(PierName[num4]))
									{
										dictionary2[PierName[num4]] = new HashSet<string>();
									}
									dictionary2[PierName[num4]].Add(StoryName[num4]);
								}
							}
							List<PierSectionItem> list3 = new List<PierSectionItem>();
							bool valueOrDefault = ((ToggleButton)AutoGetSectionChk).IsChecked == true;
							foreach (string w8eBKaKm2op in hashSet)
							{
								List<string> list4 = dictionary2[w8eBKaKm2op].OrderBy((string x) => x).ToList();
								int NumberStories = 0;
								string[] StoryName2 = null;
								double[] AxisAngle = null;
								int[] NumAreaObjs = null;
								int[] NumLineObjs = null;
								double[] WidthBot = null;
								double[] ThicknessBot = null;
								double[] WidthTop = null;
								double[] ThicknessTop = null;
								string[] MatProp = null;
								double[] CGBotX = null;
								double[] CGBotY = null;
								double[] CGBotZ = null;
								double[] CGTopX = null;
								double[] CGTopY = null;
								double[] CGTopZ = null;
								bool flag = false;
								if (valueOrDefault && F71NHPEP4Ci.PierLabel.GetSectionProperties(w8eBKaKm2op, ref NumberStories, ref StoryName2, ref AxisAngle, ref NumAreaObjs, ref NumLineObjs, ref WidthBot, ref ThicknessBot, ref WidthTop, ref ThicknessTop, ref MatProp, ref CGBotX, ref CGBotY, ref CGBotZ, ref CGTopX, ref CGTopY, ref CGTopZ) == 0 && NumberStories > 0 && StoryName2 != null)
								{
									flag = true;
								}
								foreach (string IuDBKETBn3G in list4)
								{
									if (((((ToggleButton)ReplaceExistingChk).IsChecked == true) ? null : B62NHGklJUA.ViewModel.Walls.FirstOrDefault((PierSectionItem w) => w.PierName == w8eBKaKm2op && w.Story == IuDBKETBn3G)) != null)
									{
										continue;
									}
									double length = 0.0;
									double thickness = 0.0;
									string concreteGrade = "";
									string importNote = "Chưa đọc được hình học/vật liệu; phải khai báo trước khi tính.";
									if (flag)
									{
										int num5 = -1;
										for (int num6 = 0; num6 < NumberStories; num6++)
										{
											if (StoryName2[num6].Equals(IuDBKETBn3G, StringComparison.OrdinalIgnoreCase))
											{
												num5 = num6;
												break;
											}
										}
										if (num5 >= 0)
										{
											if (text4 == null && (!(Math.Abs(WidthBot[num5] - WidthTop[num5]) <= 0.001) || Math.Abs(ThicknessBot[num5] - ThicknessTop[num5]) > 0.001))
											{
												throw new InvalidOperationException($"Pier {w8eBKaKm2op}, tầng {IuDBKETBn3G} có tiết diện Top/Bottom khác nhau. Chọn riêng Top hoặc Bottom và tính thành hai lượt; chưa nhập dữ liệu để tránh dùng chung sai tiết diện.");
											}
											length = Math.Round((!(text4 == "Top")) ? WidthBot[num5] : WidthTop[num5]);
											thickness = Math.Round((!(text4 == "Top")) ? ThicknessBot[num5] : ThicknessTop[num5]);
											importNote = $"ETABS báo đáy {WidthBot[num5]:0}×{ThicknessBot[num5]:0}, đỉnh {WidthTop[num5]:0}×{ThicknessTop[num5]:0} mm; trục {AxisAngle[num5]:F1}°. Xác nhận dạng tiết diện thật và số liệu cho Top/Bottom; không coi tiết diện tương đương là chữ nhật thực.";
											string text5 = MatProp[num5];
											if (!string.IsNullOrEmpty(text5))
											{
												Match match = Regex.Match(text5, "B\\s*(\\d{2,3})");
												if (match.Success)
												{
													concreteGrade = $"B{int.Parse(match.Groups[1].Value)}";
												}
												else if (text5.ToUpper().Contains("B20"))
												{
													concreteGrade = "B20";
												}
												else if (text5.ToUpper().Contains("B25"))
												{
													concreteGrade = "B25";
												}
												else if (text5.ToUpper().Contains("B35"))
												{
													concreteGrade = "B35";
												}
												else if (text5.ToUpper().Contains("B40"))
												{
													concreteGrade = "B40";
												}
											}
										}
									}
									list3.Add(new PierSectionItem
									{
										PierName = w8eBKaKm2op,
										Story = IuDBKETBn3G,
										Length = length,
										Thickness = thickness,
										Cover = 30.0,
										ConcreteGrade = concreteGrade,
										SectionConfirmed = false,
										ImportNote = importNote,
										SteelGrade = "CB400-V",
										RebarArrangementType = "Đều theo chu vi",
										RebarDiaPerimeter = 20.0,
										RebarCountLong = 8.0,
										RebarCountShort = 2.0,
										StoryHeight = ((!dictionary.TryGetValue(IuDBKETBn3G, out var value)) ? 0.0 : value),
										ConsiderSlenderness = true
									});
								}
							}
							if (((ToggleButton)ReplaceExistingChk).IsChecked == true)
							{
								B62NHGklJUA.ViewModel.Walls.Clear();
							}
							foreach (PierSectionItem item2 in list3)
							{
								B62NHGklJUA.ViewModel.Walls.Add(item2);
							}
							if (((ToggleButton)ReplaceExistingChk).IsChecked != true)
							{
								foreach (PierForceInputItem item3 in observableCollection)
								{
									B62NHGklJUA.ViewModel.Forces.Add(item3);
								}
							}
							else
							{
								B62NHGklJUA.ViewModel.Forces = observableCollection;
							}
							B62NHGklJUA.YBwNsuSj0Sy();
							B62NHGklJUA.B6CNs17Ivpg();
							B62NHGklJUA.HP5Ns7clDcb();
							B62NHGklJUA.bMnNsOZvbP8();
							MessageBox.Show($"Nạp thành công {observableCollection.Count} dòng nội lực của {hashSet.Count} vách từ ETABS!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
							Close();
						}
						else
						{
							MessageBox.Show("Không thể lấy nội lực Pier từ ETABS. Hãy chắc chắn rằng mô hình đã được giải (Run Analysis).", "Lỗi dữ liệu", MessageBoxButton.OK, MessageBoxImage.Hand);
						}
						return;
					}
					catch (Exception ex)
					{
						MessageBox.Show("Có lỗi khi lấy nội lực từ ETABS: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
						return;
					}
					finally
					{
						if (eUnits2.HasValue)
						{
							try
							{
								if (F71NHPEP4Ci.SetPresentUnits(eUnits2.Value) != 0)
								{
									MessageBox.Show("Chưa khôi phục được đơn vị hiển thị ETABS; kiểm tra đơn vị trong ETABS.", "Đơn vị ETABS");
								}
							}
							catch (Exception)
							{
							}
						}
					}
				}
				MessageBox.Show("Vui lòng chuyển ít nhất một tổ hợp vào danh sách 'Tổ hợp được chọn' bên phải.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				MessageBox.Show("Vui lòng chuyển ít nhất một Pier vào danh sách 'Vách được chọn' bên phải.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			MessageBox.Show("Vui lòng kết nối với ETABS trước.", "Chưa kết nối", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void PyINHTjs7Di(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private Dictionary<string, double> kV5NH3jhhp6()
	{
		Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		if (F71NHPEP4Ci != null)
		{
			try
			{
				double BaseElevation = 0.0;
				int NumberStories = 0;
				string[] StoryNames = null;
				double[] StoryElevations = null;
				double[] StoryHeights = null;
				bool[] IsMasterStory = null;
				string[] SimilarToStory = null;
				bool[] SpliceAbove = null;
				double[] SpliceHeight = null;
				int[] color = null;
				if (F71NHPEP4Ci.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) != 0 || StoryNames == null || StoryHeights == null)
				{
					return dictionary;
				}
				int num = Math.Min(StoryNames.Length, StoryHeights.Length);
				for (int i = 0; i < num; i++)
				{
					if (!string.IsNullOrWhiteSpace(StoryNames[i]) && !StoryNames[i].Equals("Base", StringComparison.OrdinalIgnoreCase) && StoryHeights[i] > 0.0)
					{
						dictionary[StoryNames[i]] = Math.Round(StoryHeights[i], 0);
					}
				}
			}
			catch (Exception)
			{
			}
			return dictionary;
		}
		return dictionary;
	}


	internal static bool JNcD6I6O3cyESnwPjDkI()
	{
		return r75i496OTW9XXtAhRLV1 == null;
	}
}
