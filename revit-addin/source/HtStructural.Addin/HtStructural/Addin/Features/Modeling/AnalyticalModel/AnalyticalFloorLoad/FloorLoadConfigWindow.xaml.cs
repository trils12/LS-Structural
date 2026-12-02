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
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Threading;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

public partial class FloorLoadConfigWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private ObservableCollection<DeadLoadConfig> Jf1jThZWJiN;

	[CompilerGenerated]
	private ObservableCollection<Material> NLyjTw3Cctt;

	[CompilerGenerated]
	private ObservableCollection<LiveLoadConfig> u9kjTQQWJf9;

	private object nMvjT6CfLMq;

	private bool anijTr8AXZ4;

	internal static object Aw0bWS62XxKS3CWRM7Ji;

	public ObservableCollection<DeadLoadConfig> ListConfigs
	{
		[CompilerGenerated]
		get
		{
			return Jf1jThZWJiN;
		}
		[CompilerGenerated]
		set
		{
			Jf1jThZWJiN = value;
		}
	}

	public ObservableCollection<Material> ListMaterials
	{
		[CompilerGenerated]
		get
		{
			return NLyjTw3Cctt;
		}
		[CompilerGenerated]
		set
		{
			NLyjTw3Cctt = value;
		}
	}

	public ObservableCollection<LiveLoadConfig> ListLiveConfigs
	{
		[CompilerGenerated]
		get
		{
			return u9kjTQQWJf9;
		}
		[CompilerGenerated]
		set
		{
			u9kjTQQWJf9 = value;
		}
	}

	public FloorLoadConfigWindow()
	{
		InitializeComponent();
		DataContext = this;
		EQTjTHaQVGq();
		ListLiveConfigs = new ObservableCollection<LiveLoadConfig>(LiveLoadConfig.AJvjNrVfdBw());
		((ItemsControl)CboLiveLoad).ItemsSource = ListLiveConfigs;
		List<DeadLoadConfig> list = DeadLoadConfig.cHojNRlnJLg();
		ListConfigs = new ObservableCollection<DeadLoadConfig>(list);
		((ItemsControl)ListFloorPresets).ItemsSource = ListConfigs;
		if (ListConfigs.Count > 0)
		{
			((Selector)ListFloorPresets).SelectedIndex = 0;
		}
		rpojTnCNphC();
	}

	private void rpojTnCNphC()
	{
		try
		{
			TxtConfigPath.Text = LoadDatabasePathSettings.HX7nAcmY3XO("FloorDeadLoad");
		}
		catch (Exception ex)
		{
			TxtConfigPath.Text = "Lỗi lấy thư mục: " + ex.Message;
		}
	}

	private string EfmjTsb6meh()
	{
		string text = LoadDatabasePathSettings.dX4nAN4ovsl("FloorDeadLoad");
		if (string.IsNullOrEmpty(text))
		{
			string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructuralSettings");
			if (!Directory.Exists(text2))
			{
				Directory.CreateDirectory(text2);
			}
			return Path.Combine(text2, "analytical_floor_materials.json");
		}
		return Path.Combine(text, "analytical_floor_materials.json");
	}

	private void EQTjTHaQVGq()
	{
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		ListMaterials = new ObservableCollection<Material>();
		string path = EfmjTsb6meh();
		bool flag = false;
		try
		{
			if (File.Exists(path))
			{
				List<Material> list = JsonConvert.DeserializeObject<List<Material>>(File.ReadAllText(path, Encoding.UTF8));
				if (list != null && list.Count > 0)
				{
					foreach (Material item in list)
					{
						ListMaterials.Add(item);
					}
					flag = true;
				}
			}
		}
		catch
		{
		}
		FloorLoadDatabase floorLoadDatabase2 = FloorLoadDefaultDatabase.XONnZ93XhUq();
		if (flag && ListMaterials.Count != 0)
		{
			foreach (Material c3TBj7a8IYj in floorLoadDatabase2.Materials)
			{
				if (!ListMaterials.Any((Material m) => string.Equals(m.Name?.Trim(), c3TBj7a8IYj.Name?.Trim(), StringComparison.OrdinalIgnoreCase)))
				{
					ListMaterials.Add(c3TBj7a8IYj);
				}
			}
		}
		else
		{
			foreach (Material material2 in floorLoadDatabase2.Materials)
			{
				ListMaterials.Add(material2);
			}
		}
		bool flag2 = false;
		foreach (Material uhlBjqjd1WM in ListMaterials)
		{
			if (string.IsNullOrWhiteSpace(uhlBjqjd1WM.Category))
			{
				Material material = floorLoadDatabase2.Materials.FirstOrDefault((Material d) => string.Equals(d.Name?.Trim(), uhlBjqjd1WM.Name?.Trim(), StringComparison.OrdinalIgnoreCase));
				if (material == null || string.IsNullOrWhiteSpace(material.Category))
				{
					uhlBjqjd1WM.Category = WRBjTUXw5gM(uhlBjqjd1WM.Name);
				}
				else
				{
					uhlBjqjd1WM.Category = material.Category;
				}
				flag2 = true;
			}
		}
		if (flag2)
		{
			nvfjTeG3VAr();
		}
		nMvjT6CfLMq = CollectionViewSource.GetDefaultView(ListMaterials);
		((Collection<SortDescription>)(object)((ICollectionView)nMvjT6CfLMq).SortDescriptions).Clear();
		((Collection<SortDescription>)(object)((ICollectionView)nMvjT6CfLMq).SortDescriptions).Add(new SortDescription("Category", ListSortDirection.Ascending));
		((Collection<SortDescription>)(object)((ICollectionView)nMvjT6CfLMq).SortDescriptions).Add(new SortDescription("Name", ListSortDirection.Ascending));
		((ICollectionView)nMvjT6CfLMq).Filter = vSLjTLiNOvD;
		((ItemsControl)GridMaterials).ItemsSource = (IEnumerable)nMvjT6CfLMq;
		IW0jTi7biHE();
	}

	private string WRBjTUXw5gM(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "Khác";
		}
		string text = string_0.ToLowerInvariant();
		if (text.Contains("gạch") || text.Contains("đá") || text.Contains("marble") || text.Contains("granite") || text.Contains("ceramic") || text.Contains("ngói") || text.Contains("terrazzo") || text.Contains("porcelain") || text.Contains("gốm"))
		{
			return "Gạch & Đá ốp lát";
		}
		if (text.Contains("gỗ") || text.Contains("nhựa") || text.Contains("vinyl") || text.Contains("foam") || text.Contains("spc") || text.Contains("laminate"))
		{
			return "Sàn gỗ & Nhựa";
		}
		if (text.Contains("vữa") || text.Contains("chống thấm") || text.Contains("sika") || text.Contains("epoxy") || text.Contains("latex") || text.Contains("bitum"))
		{
			return "Vữa & Chống thấm";
		}
		if (text.Contains("bê tông") || text.Contains("btct") || text.Contains("aac") || text.Contains("asphalt") || text.Contains("át-phan"))
		{
			return "Bê tông";
		}
		if (!text.Contains("cát") && !text.Contains("đất") && !text.Contains("xỉ") && !text.Contains("sỏi") && !text.Contains("mái vườn") && !text.Contains("tôn nền") && !text.Contains("vải địa") && !text.Contains("thoát nước") && !text.Contains("drainage"))
		{
			if (!text.Contains("bậc") && !text.Contains("tuynel") && !text.Contains("block") && !text.Contains("khối xây") && !text.Contains("tường"))
			{
				if (!text.Contains("trần") && !text.Contains("thạch cao") && !text.Contains("m&e") && !text.Contains("cơ điện") && !text.Contains("pccc") && !text.Contains("ống gió") && !text.Contains("deck") && !text.Contains("sandwich") && !text.Contains("tôn sàn") && !text.Contains("tôn lợp") && !text.Contains("kỹ thuật"))
				{
					return "Khác";
				}
				return "Trần & M&E";
			}
			return "Khối xây";
		}
		return "Tôn nền & Mái vườn";
	}

	private bool vSLjTLiNOvD(object object_3)
	{
		if (object_3 is Material material)
		{
			string value = ((TextBox)TxtSearchMaterial)?.Text?.Trim();
			if (!string.IsNullOrEmpty(value))
			{
				if (string.IsNullOrEmpty(material.Name) || material.Name.IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (string.IsNullOrEmpty(material.Category) || material.Category.IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0)
					{
						return false;
					}
					return true;
				}
				return true;
			}
			return true;
		}
		return false;
	}

	private void dagjTCC7AqE(object sender, TextChangedEventArgs e)
	{
		object obj = nMvjT6CfLMq;
		if (obj != null)
		{
			((ICollectionView)obj).Refresh();
		}
		IW0jTi7biHE();
	}

	private void IW0jTi7biHE()
	{
		if (TxtMaterialCount != null && ListMaterials != null)
		{
			int num = ((nMvjT6CfLMq == null) ? ListMaterials.Count : ((IEnumerable)nMvjT6CfLMq).Cast<object>().Count());
			if (num != ListMaterials.Count)
			{
				TxtMaterialCount.Text = $"Hiển thị: {num} / {ListMaterials.Count} vật liệu";
			}
			else
			{
				TxtMaterialCount.Text = $"Tổng số: {ListMaterials.Count} vật liệu";
			}
		}
	}

	private void nvfjTeG3VAr()
	{
		try
		{
			string path = EfmjTsb6meh();
			string contents = JsonConvert.SerializeObject(ListMaterials.ToList(), Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		catch
		{
		}
	}

	private void LpMjTlHIWPD(object sender, RoutedEventArgs e)
	{
		if (!LoadDatabasePathSettings.WCXnATYyJxm("FloorDeadLoad"))
		{
			return;
		}
		rpojTnCNphC();
		EQTjTHaQVGq();
		List<DeadLoadConfig> list = DeadLoadConfig.cHojNRlnJLg();
		ListConfigs.Clear();
		foreach (DeadLoadConfig item in list)
		{
			ListConfigs.Add(item);
		}
		if (ListConfigs.Count > 0)
		{
			((Selector)ListFloorPresets).SelectedIndex = 0;
		}
	}

	private void awyjTMIXa7V(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)ListFloorPresets).SelectedItem is DeadLoadConfig deadLoadConfig2)
		{
			((TextBox)TxtPresetName).Text = deadLoadConfig2.TenCauTao;
			((Selector)CboLiveLoad).SelectedValue = deadLoadConfig2.AssociatedLiveLoadName;
			((ItemsControl)GridLayers).ItemsSource = deadLoadConfig2.Layers;
		}
		else
		{
			((TextBox)TxtPresetName).Text = string.Empty;
			((Selector)CboLiveLoad).SelectedIndex = -1;
			((ItemsControl)GridLayers).ItemsSource = null;
		}
	}

	private void UkhjT9ehWP1(object sender, RoutedEventArgs e)
	{
		Material material = ListMaterials.FirstOrDefault();
		DeadLoadConfig deadLoadConfig2 = new DeadLoadConfig
		{
			TenCauTao = "Sàn Mới"
		};
		ObservableCollection<FloorLoadLayer> observableCollection = new ObservableCollection<FloorLoadLayer>();
		FloorLoadLayer floorLoadLayer = new FloorLoadLayer();
		object obj;
		if (material != null)
		{
			obj = material.Name;
			if (obj != null)
			{
				goto IL_0036;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Bê tông cốt thép";
		goto IL_0036;
		IL_00b3:
		object obj2;
		deadLoadConfig2.AssociatedLiveLoadName = (string)obj2;
		DeadLoadConfig deadLoadConfig3 = deadLoadConfig2;
		ListConfigs.Add(deadLoadConfig3);
		((Selector)ListFloorPresets).SelectedItem = deadLoadConfig3;
		((UIElement)TxtPresetName).Focus();
		((TextBoxBase)TxtPresetName).SelectAll();
		return;
		IL_0036:
		floorLoadLayer.Name = (string)obj;
		floorLoadLayer.Thickness = 120.0;
		floorLoadLayer.UnitWeight = material?.UnitWeight ?? 25.0;
		floorLoadLayer.LoadFactor = material?.LoadFactor ?? 1.1;
		observableCollection.Add(floorLoadLayer);
		deadLoadConfig2.Layers = observableCollection;
		LiveLoadConfig? liveLoadConfig2 = ListLiveConfigs.FirstOrDefault();
		if (liveLoadConfig2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = liveLoadConfig2.TenCongNang;
			if (obj2 != null)
			{
				goto IL_00b3;
			}
		}
		obj2 = "";
		goto IL_00b3;
	}

	private void mMtjTxBbw52(object sender, RoutedEventArgs e)
	{
		if (((Selector)ListFloorPresets).SelectedItem is DeadLoadConfig deadLoadConfig2)
		{
			string gRUBjaOi6A7;
			string value = (gRUBjaOi6A7 = deadLoadConfig2.TenCauTao + " - Copy");
			int num = 1;
			while (ListConfigs.Any((DeadLoadConfig c) => string.Equals(c.TenCauTao?.Trim(), gRUBjaOi6A7.Trim(), StringComparison.OrdinalIgnoreCase)))
			{
				gRUBjaOi6A7 = $"{value} ({num++})";
			}
			DeadLoadConfig deadLoadConfig3 = new DeadLoadConfig
			{
				TenCauTao = gRUBjaOi6A7,
				AssociatedLiveLoadName = deadLoadConfig2.AssociatedLiveLoadName,
				Layers = new ObservableCollection<FloorLoadLayer>()
			};
			if (deadLoadConfig2.Layers != null)
			{
				foreach (FloorLoadLayer layer in deadLoadConfig2.Layers)
				{
					deadLoadConfig3.Layers.Add(new FloorLoadLayer
					{
						Name = layer.Name,
						Thickness = layer.Thickness,
						UnitWeight = layer.UnitWeight,
						LoadFactor = layer.LoadFactor
					});
				}
			}
			ListConfigs.Add(deadLoadConfig3);
			((Selector)ListFloorPresets).SelectedItem = deadLoadConfig3;
			((UIElement)TxtPresetName).Focus();
			((TextBoxBase)TxtPresetName).SelectAll();
		}
		else
		{
			MessageBox.Show("Vui lòng chọn một Preset sàn để sao chép.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void ccxjTmNwtkd(object sender, RoutedEventArgs e)
	{
		if (((Selector)ListFloorPresets).SelectedItem is DeadLoadConfig deadLoadConfig2)
		{
			if (MessageBox.Show("Bạn có chắc chắn muốn xóa preset '" + deadLoadConfig2.TenCauTao + "' không?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				ListConfigs.Remove(deadLoadConfig2);
				if (ListConfigs.Count > 0)
				{
					((Selector)ListFloorPresets).SelectedIndex = 0;
				}
			}
		}
		else
		{
			MessageBox.Show("Vui lòng chọn preset để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void lcKjTjMqRcY(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)ListFloorPresets).SelectedItem is DeadLoadConfig deadLoadConfig2))
		{
			return;
		}
		Material material = ListMaterials.FirstOrDefault();
		ObservableCollection<FloorLoadLayer> layers = deadLoadConfig2.Layers;
		FloorLoadLayer floorLoadLayer = new FloorLoadLayer();
		object obj;
		if (material == null)
		{
			obj = null;
		}
		else
		{
			obj = material.Name;
			if (obj != null)
			{
				goto IL_003a;
			}
		}
		obj = "Vữa lót";
		goto IL_003a;
		IL_003a:
		floorLoadLayer.Name = (string)obj;
		floorLoadLayer.Thickness = 30.0;
		floorLoadLayer.UnitWeight = material?.UnitWeight ?? 18.0;
		floorLoadLayer.LoadFactor = material?.LoadFactor ?? 1.3;
		layers.Add(floorLoadLayer);
	}

	private void FD5jTNPqSH6(object sender, RoutedEventArgs e)
	{
		if (((Selector)ListFloorPresets).SelectedItem is DeadLoadConfig deadLoadConfig2)
		{
			if (!(((Selector)GridLayers).SelectedItem is FloorLoadLayer item))
			{
				MessageBox.Show("Vui lòng chọn một lớp vật liệu để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				deadLoadConfig2.Layers.Remove(item);
			}
		}
	}

	private void KCvjTcPuwCt(object sender, RoutedEventArgs e)
	{
		((Selector)MainTabControl).SelectedIndex = 1;
	}

	private void AGbjTTiKohK(object sender, RoutedEventArgs e)
	{
		Material material = new Material
		{
			Name = "Vật liệu mới",
			Category = "Khác",
			UnitWeight = 18.0,
			LoadFactor = 1.1
		};
		ListMaterials.Add(material);
		object obj = nMvjT6CfLMq;
		if (obj != null)
		{
			((ICollectionView)obj).Refresh();
		}
		((Selector)GridMaterials).SelectedItem = material;
		((DataGrid)GridMaterials).ScrollIntoView((object)material);
		IW0jTi7biHE();
	}

	private void vSKjT3VYaUg(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)GridMaterials).SelectedItem is Material material))
		{
			MessageBox.Show("Vui lòng chọn một vật liệu trong bảng để sao chép.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		string KE3BjEbUtM0;
		string value = (KE3BjEbUtM0 = material.Name + " - Copy");
		int num = 1;
		while (ListMaterials.Any((Material m) => string.Equals(m.Name?.Trim(), KE3BjEbUtM0.Trim(), StringComparison.OrdinalIgnoreCase)))
		{
			KE3BjEbUtM0 = $"{value} ({num++})";
		}
		Material material2 = new Material
		{
			Name = KE3BjEbUtM0,
			Category = material.Category,
			UnitWeight = material.UnitWeight,
			LoadFactor = material.LoadFactor
		};
		ListMaterials.Add(material2);
		object obj = nMvjT6CfLMq;
		if (obj != null)
		{
			((ICollectionView)obj).Refresh();
		}
		((Selector)GridMaterials).SelectedItem = material2;
		((DataGrid)GridMaterials).ScrollIntoView((object)material2);
		IW0jTi7biHE();
	}

	private void HxujTZalaAv(object sender, RoutedEventArgs e)
	{
		if (((Selector)GridMaterials).SelectedItem is Material material)
		{
			if (MessageBox.Show("Bạn có chắc chắn muốn xóa vật liệu '" + material.Name + "' khỏi CSDL không?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				ListMaterials.Remove(material);
				object obj = nMvjT6CfLMq;
				if (obj != null)
				{
					((ICollectionView)obj).Refresh();
				}
				IW0jTi7biHE();
			}
		}
		else
		{
			MessageBox.Show("Vui lòng chọn vật liệu trong bảng để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void IeqjTPBBcAb(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show("Bạn có chắc chắn muốn khôi phục toàn bộ Cơ sở dữ liệu Vật liệu về danh mục mặc định chuẩn TCVN không?", "Xác nhận khôi phục", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		ListMaterials.Clear();
		foreach (Material material in FloorLoadDefaultDatabase.XONnZ93XhUq().Materials)
		{
			ListMaterials.Add(material);
		}
		object obj = nMvjT6CfLMq;
		if (obj != null)
		{
			((ICollectionView)obj).Refresh();
		}
		IW0jTi7biHE();
		MessageBox.Show("Đã khôi phục CSDL Vật liệu về chuẩn TCVN thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void h6ijTR16K4x(object sender, RoutedEventArgs e)
	{
		if (((Selector)ListFloorPresets).SelectedItem is DeadLoadConfig deadLoadConfig2)
		{
			deadLoadConfig2.TenCauTao = ((TextBox)TxtPresetName).Text;
		}
	}

	private void xJGjTJks4l9(object sender, SelectionChangedEventArgs e)
	{
		if (!(((Selector)ListFloorPresets).SelectedItem is DeadLoadConfig deadLoadConfig2))
		{
			return;
		}
		object selectedValue = ((Selector)CboLiveLoad).SelectedValue;
		object obj;
		if (selectedValue == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedValue.ToString();
			if (obj != null)
			{
				goto IL_002b;
			}
		}
		obj = string.Empty;
		goto IL_002b;
		IL_002b:
		deadLoadConfig2.AssociatedLiveLoadName = (string)obj;
	}

	private void nPJjTDOsoyd(object sender, RoutedEventArgs e)
	{
		LiveLoadLookupWindow liveLoadLookupWindow = new LiveLoadLookupWindow();
		WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
		new WindowInteropHelper(liveLoadLookupWindow).Owner = windowInteropHelper.Handle;
		if (liveLoadLookupWindow.ShowDialog() != true)
		{
			return;
		}
		LiveLoadConfig selectedLiveLoad = liveLoadLookupWindow.SelectedLiveLoad;
		if (selectedLiveLoad != null)
		{
			((Selector)CboLiveLoad).SelectedValue = selectedLiveLoad.TenCongNang;
			if (((Selector)ListFloorPresets).SelectedItem is DeadLoadConfig deadLoadConfig2)
			{
				deadLoadConfig2.AssociatedLiveLoadName = selectedLiveLoad.TenCongNang;
			}
		}
	}

	private void ICujTb4yKLV(object sender, DataGridCellEditEndingEventArgs e)
	{
		if (e.EditAction != DataGridEditAction.Commit)
		{
			return;
		}
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			FloorLoadLayer jpmBjFEqWTV = e.Row.Item as FloorLoadLayer;
			if (jpmBjFEqWTV != null)
			{
				Material material = ListMaterials.FirstOrDefault((Material m) => m.Name == jpmBjFEqWTV.Name);
				if (material != null)
				{
					jpmBjFEqWTV.UnitWeight = material.UnitWeight;
					jpmBjFEqWTV.LoadFactor = material.LoadFactor;
				}
			}
		}), (DispatcherPriority)4, Array.Empty<object>());
	}

	private void OwCjTvvFMYS(object sender, RoutedEventArgs e)
	{
		if (((Selector)ListFloorPresets).SelectedItem is DeadLoadConfig deadLoadConfig2)
		{
			deadLoadConfig2.TenCauTao = ((TextBox)TxtPresetName).Text;
			if (((Selector)CboLiveLoad).SelectedValue != null)
			{
				deadLoadConfig2.AssociatedLiveLoadName = ((Selector)CboLiveLoad).SelectedValue.ToString();
			}
		}
		foreach (IGrouping<string, DeadLoadConfig> item in ListConfigs.GroupBy((DeadLoadConfig c) =>
		{
			string tenCauTao = c.TenCauTao;
			object obj;
			if (tenCauTao == null)
			{
				obj = null;
			}
			else
			{
				obj = tenCauTao.Trim();
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = string.Empty;
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}))
		{
			if (!string.IsNullOrWhiteSpace(item.Key))
			{
				if (item.Count() > 1)
				{
					MessageBox.Show("Tên preset '" + item.Key + "' bị trùng lặp. Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
					return;
				}
				continue;
			}
			MessageBox.Show("Tên preset không được để trống.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			return;
		}
		try
		{
			nvfjTeG3VAr();
			DeadLoadConfig.kKojNJa57Hv(ListConfigs.ToList());
			DialogResult = true;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi lưu cấu hình: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void pPJjTBUJ3YT(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}

	private void BCUjTGLvGpZ(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show("Bạn có chắc chắn muốn reset toàn bộ cấu hình Preset sàn về mặc định (TCVN 2737:2023)? Hành động này sẽ ghi đè các preset hiện tại.", "Xác nhận Reset", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			ListConfigs.Clear();
			DeadLoadConfig[] array = DeadLoadConfig.yIIjNZVpomk();
			foreach (DeadLoadConfig item in array)
			{
				ListConfigs.Add(item);
			}
			if (ListConfigs.Count > 0)
			{
				((Selector)ListFloorPresets).SelectedIndex = 0;
			}
			MessageBox.Show("Đã reset các preset về mặc định. Vui lòng click 'Lưu & Đồng bộ' để lưu thay đổi.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}


	internal static bool DQGGgB6209mVVYN0fQBP()
	{
		return Aw0bWS62XxKS3CWRM7Ji == null;
	}
}
