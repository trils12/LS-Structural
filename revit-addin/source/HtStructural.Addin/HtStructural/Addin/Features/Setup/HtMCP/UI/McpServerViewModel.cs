using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

public class McpServerViewModel : ObservableObject
{
	public static Action<string> YbfLANahvdm;

	private ObservableCollection<McpToolItem> swALAcVD7QF;

	private string DQkLAToxJhA;

	private string W4vLA3367ZK;

	private bool kUSLAZilCHc = true;

	private bool rwpLAP5H454 = true;

	private bool X8vLARelZYO = true;

	private bool LyuLAJZhGqm = true;

	private bool wbtLADNBaZ3 = true;

	private bool CUQLAbHgLUj = true;

	private static object umQuiDwO4hewVh3QvhqN;

	public ObservableCollection<McpToolItem> Commands
	{
		get
		{
			return swALAcVD7QF;
		}
		set
		{
			swALAcVD7QF = value;
			OnPropertyChanged("Commands");
		}
	}

	public string SearchText
	{
		get
		{
			return DQkLAToxJhA;
		}
		set
		{
			DQkLAToxJhA = value;
			OnPropertyChanged("SearchText");
			e4QLAipBJmF();
		}
	}

	public string OfflineFolderPath
	{
		get
		{
			return W4vLA3367ZK;
		}
		set
		{
			W4vLA3367ZK = value;
			OnPropertyChanged("OfflineFolderPath");
		}
	}

	public bool IsRevitMcpEnabled
	{
		get
		{
			return kUSLAZilCHc;
		}
		set
		{
			kUSLAZilCHc = value;
			OnPropertyChanged("IsRevitMcpEnabled");
			McpWebSocketServer.Instance.IsRevitMcpEnabled = value;
		}
	}

	public bool IsFemMcpEnabled
	{
		get
		{
			return rwpLAP5H454;
		}
		set
		{
			rwpLAP5H454 = value;
			OnPropertyChanged("IsFemMcpEnabled");
			McpWebSocketServer.Instance.IsFemMcpEnabled = value;
		}
	}

	public bool IsEtabsMcpEnabled
	{
		get
		{
			return X8vLARelZYO;
		}
		set
		{
			X8vLARelZYO = value;
			OnPropertyChanged("IsEtabsMcpEnabled");
			McpWebSocketServer.Instance.IsEtabsMcpEnabled = value;
		}
	}

	public bool IsSafeMcpEnabled
	{
		get
		{
			return LyuLAJZhGqm;
		}
		set
		{
			LyuLAJZhGqm = value;
			OnPropertyChanged("IsSafeMcpEnabled");
			McpWebSocketServer.Instance.IsSafeMcpEnabled = value;
		}
	}

	public bool IsRobotMcpEnabled
	{
		get
		{
			return wbtLADNBaZ3;
		}
		set
		{
			wbtLADNBaZ3 = value;
			OnPropertyChanged("IsRobotMcpEnabled");
			McpWebSocketServer.Instance.IsRobotMcpEnabled = value;
		}
	}

	public bool IsAutocadMcpEnabled
	{
		get
		{
			return CUQLAbHgLUj;
		}
		set
		{
			CUQLAbHgLUj = value;
			OnPropertyChanged("IsAutocadMcpEnabled");
			McpWebSocketServer.Instance.IsAutocadMcpEnabled = value;
		}
	}

	public ICommand SelectFolderCommand => new RelayCommand((object object_2) =>
	{
		yuDLAeyjyhX();
	});

	private void e4QLAipBJmF()
	{
		if (Commands == null)
		{
			return;
		}
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(Commands);
		if (defaultView == null)
		{
			return;
		}
		defaultView.Filter = (object object_2) =>
		{
			if (string.IsNullOrWhiteSpace(SearchText))
			{
				return true;
			}
			if (object_2 is McpToolItem { Name: var name } mcpToolItem2)
			{
				if (name == null || name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) < 0)
				{
					string jsFileName = mcpToolItem2.JsFileName;
					if (jsFileName == null || jsFileName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) < 0)
					{
						string groupName = mcpToolItem2.GroupName;
						if (groupName == null)
						{
							return false;
						}
						return groupName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
					}
				}
				return true;
			}
			return false;
		};
		defaultView.Refresh();
	}

	public McpServerViewModel()
	{
		kUSLAZilCHc = McpWebSocketServer.Instance.IsRevitMcpEnabled;
		X8vLARelZYO = McpWebSocketServer.Instance.IsEtabsMcpEnabled;
		LyuLAJZhGqm = McpWebSocketServer.Instance.IsSafeMcpEnabled;
		wbtLADNBaZ3 = McpWebSocketServer.Instance.IsRobotMcpEnabled;
		CUQLAbHgLUj = McpWebSocketServer.Instance.IsAutocadMcpEnabled;
		OfflineFolderPath = aFtLAMAjcIp();
		TKWLA96ulbq();
	}

	private void yuDLAeyjyhX()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chọn thư mục chứa file JS Offline";
		folderBrowserDialog.ShowNewFolderButton = true;
		if (!string.IsNullOrEmpty(OfflineFolderPath) && Directory.Exists(OfflineFolderPath))
		{
			folderBrowserDialog.SelectedPath = OfflineFolderPath;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			OfflineFolderPath = folderBrowserDialog.SelectedPath;
			EhhLAlPvNGy(OfflineFolderPath);
			TKWLA96ulbq();
		}
	}

	private void EhhLAlPvNGy(string string_2)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McpConfigs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllText(Path.Combine(text, "offline_path.txt"), string_2, Encoding.UTF8);
		}
		catch
		{
		}
	}

	private string aFtLAMAjcIp()
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McpConfigs", "offline_path.txt");
			if (File.Exists(path))
			{
				return File.ReadAllText(path).Trim();
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private void TKWLA96ulbq()
	{
		Commands = new ObservableCollection<McpToolItem>();
		vlWLAxKbU09();
		string groupName = "Cốt Thép (Rebar Detailing)";
		Commands.Add(new McpToolItem
		{
			GroupName = groupName,
			Name = "Vẽ Thép Cột (Column Rebar)",
			JsFileName = "draw_column_rebar.js",
			Description = "Chạy kịch bản vẽ thép tự động cho các Cột đang được chọn trên mô hình.",
			JsonConfigFileName = "column_config.json",
			PromptTemplate = "Thực thi kịch bản vẽ thép cột bằng file proxy-server/draw_column_rebar.js",
			HasJsonConfig = true,
			DefaultJsonContent = "{\n  \"mainBarType\": \"D20\",\n  \"mainBarDia\": \"20\",\n  \"stirrupType\": \"D8\",\n  \"stirrupDia\": \"8\",\n  \"cover\": 25,\n  \"lapSpliceMultiplier\": 40,\n  \"staggerSplice\": true,\n  \"staggerLen\": 800,\n  \"splitByLevels\": true,\n  \"spacing\": 150,\n  \"spacingSupport\": 100,\n  \"spacingCenter\": 200,\n  \"foundationHeight\": 800,\n  \"a_baove_mong\": 100,\n  \"dowelHorizontalBend\": 200,\n  \"maxCrankOffset\": 75,\n  \"edgeRules\": {\n    \"200\": 2,\n    \"220\": 2,\n    \"250\": 2,\n    \"300\": 3,\n    \"350\": 3,\n    \"400\": 4,\n    \"450\": 4,\n    \"500\": 5,\n    \"550\": 5,\n    \"600\": 6,\n    \"650\": 6,\n    \"700\": 7,\n    \"750\": 7,\n    \"800\": 8\n  }\n}"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName,
			Name = "Vẽ Thép Dầm (Beam Rebar)",
			JsFileName = "draw_beam_chain_rebar.js",
			Description = "Chạy tool vẽ thép tự động cho các Dầm tôi đang chọn trên mô hình.",
			JsonConfigFileName = "beam_config.json",
			PromptTemplate = "Chạy tool vẽ thép tự động cho các Dầm tôi đang chọn trên mô hình bằng file proxy-server/draw_beam_chain_rebar.js",
			HasJsonConfig = true,
			DefaultJsonContent = "{\n  \"cover\": 25.0,\n  \"dStirrup\": 6.0,\n  \"barTypeNameStirrup\": \"D6\",\n  \"stirrupSpacing\": 150.0,\n  \"dMain\": 16.0,\n  \"barTypeNameMain\": \"D16\",\n  \"ancMainTop\": 40.0,\n  \"ancMainBot\": 20.0,\n  \"dSupp\": 18.0,\n  \"barTypeNameSupp\": \"D18\",\n  \"ancSuppTop\": 40.0,\n  \"numTopMain\": 2,\n  \"numBotMain\": 2,\n  \"numTopExtra\": 2,\n  \"numBotExtra\": 2,\n  \"stirrupSpacingSecondary\": 150.0,\n  \"stirrupSpacingSupport\": 100.0,\n  \"stirrupSpacingSpan\": 200.0,\n  \"topExtraSpanRatio\": 4.0,\n  \"bottomExtraSpanRatio\": 6.0\n}"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName,
			Name = "Vẽ Thép Dầm Nhiều Nhịp",
			JsFileName = "draw_multispan_beam_rebar.js",
			Description = "Khởi chạy quy trình vẽ thép liên tục cho dầm nhiều nhịp đang được chọn.",
			JsonConfigFileName = "beam_config.json",
			PromptTemplate = "Khởi chạy quy trình vẽ thép liên tục cho dầm nhiều nhịp đang được chọn bằng file proxy-server/draw_multispan_beam_rebar.js",
			HasJsonConfig = true,
			DefaultJsonContent = "{\n  \"cover\": 25.0,\n  \"dStirrup\": 6.0,\n  \"barTypeNameStirrup\": \"D6\",\n  \"stirrupSpacing\": 150.0,\n  \"dMain\": 16.0,\n  \"barTypeNameMain\": \"D16\",\n  \"ancMainTop\": 40.0,\n  \"ancMainBot\": 20.0,\n  \"dSupp\": 18.0,\n  \"barTypeNameSupp\": \"D18\",\n  \"ancSuppTop\": 40.0,\n  \"numTopMain\": 2,\n  \"numBotMain\": 2,\n  \"numTopExtra\": 2,\n  \"numBotExtra\": 2,\n  \"stirrupSpacingSecondary\": 150.0,\n  \"stirrupSpacingSupport\": 100.0,\n  \"stirrupSpacingSpan\": 200.0,\n  \"topExtraSpanRatio\": 4.0,\n  \"bottomExtraSpanRatio\": 6.0\n}"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName,
			Name = "Vẽ Thép Mũ Sàn",
			JsFileName = "draw_slab_hat.js",
			Description = "Thực thi kịch bản vẽ thép mũ tự động cho các Ô Sàn (Floor) đang được chọn.",
			JsonConfigFileName = "slab_config.json",
			PromptTemplate = "Thực thi kịch bản vẽ thép mũ tự động cho các Ô Sàn (Floor) đang được chọn trong mô hình bằng file proxy-server/draw_slab_hat.js",
			HasJsonConfig = true,
			DefaultJsonContent = "{\n  \"drawBottom\": true,\n  \"drawTop\": false,\n  \"drawHat\": true,\n  \"cover\": 25.0,\n  \"barDiaBot\": 10.0,\n  \"spacingBot\": 200.0,\n  \"botHook\": 100.0,\n  \"botHookType\": 1,\n  \"barDiaTop\": 10.0,\n  \"spacingTop\": 200.0,\n  \"topHook\": 100.0,\n  \"barDiaHat\": 10.0,\n  \"spacingHat\": 200.0,\n  \"barDiaDist\": 6.0,\n  \"spacingDist\": 300.0,\n  \"slabHook\": 80.0,\n  \"beamHook\": 150.0,\n  \"edgeAnchorage\": 150.0\n}"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName,
			Name = "Vẽ Thép Sàn Master (Tất Cả Các Lớp)",
			JsFileName = "draw_slab_master.js",
			Description = "Chạy kịch bản tổng hợp vẽ tất cả các lớp thép sàn (lớp trên, dưới, mũ) dựa trên config cho các Ô Sàn (Floor) đang được chọn.",
			JsonConfigFileName = "slab_config.json",
			PromptTemplate = "Thực thi kịch bản tổng hợp vẽ thép sàn (Master) cho các Ô Sàn đang được chọn bằng file proxy-server/draw_slab_master.js",
			HasJsonConfig = true,
			DefaultJsonContent = "{\n  \"drawBottom\": true,\n  \"drawTop\": false,\n  \"drawHat\": true,\n  \"cover\": 25.0,\n  \"barDiaBot\": 10.0,\n  \"spacingBot\": 200.0,\n  \"botHook\": 100.0,\n  \"botHookType\": 1,\n  \"barDiaTop\": 10.0,\n  \"spacingTop\": 200.0,\n  \"topHook\": 100.0,\n  \"barDiaHat\": 10.0,\n  \"spacingHat\": 200.0,\n  \"barDiaDist\": 6.0,\n  \"spacingDist\": 300.0,\n  \"slabHook\": 80.0,\n  \"beamHook\": 150.0,\n  \"edgeAnchorage\": 150.0\n}"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName,
			Name = "Vẽ Thép Lớp Dưới Sàn",
			JsFileName = "draw_slab_bottom.js",
			Description = "Chạy kịch bản rải thép lớp dưới cho các Ô Sàn (Floor) đang được chọn.",
			JsonConfigFileName = "slab_config.json",
			PromptTemplate = "Chạy kịch bản rải thép lớp dưới cho các Ô Sàn (Floor) đang được chọn bằng file proxy-server/draw_slab_bottom.js",
			HasJsonConfig = true,
			DefaultJsonContent = "{\n  \"drawBottom\": true,\n  \"drawTop\": false,\n  \"drawHat\": true,\n  \"cover\": 25.0,\n  \"barDiaBot\": 10.0,\n  \"spacingBot\": 200.0,\n  \"botHook\": 100.0,\n  \"botHookType\": 1,\n  \"barDiaTop\": 10.0,\n  \"spacingTop\": 200.0,\n  \"topHook\": 100.0,\n  \"barDiaHat\": 10.0,\n  \"spacingHat\": 200.0,\n  \"barDiaDist\": 6.0,\n  \"spacingDist\": 300.0,\n  \"slabHook\": 80.0,\n  \"beamHook\": 150.0,\n  \"edgeAnchorage\": 150.0\n}"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName,
			Name = "Vẽ Thép Lớp Trên Sàn",
			JsFileName = "draw_slab_top.js",
			Description = "Chạy kịch bản rải thép lớp trên cho các Ô Sàn (Floor) đang được chọn.",
			JsonConfigFileName = "slab_config.json",
			PromptTemplate = "Chạy kịch bản rải thép lớp trên cho các Ô Sàn (Floor) đang được chọn bằng file proxy-server/draw_slab_top.js",
			HasJsonConfig = true,
			DefaultJsonContent = "{\n  \"drawBottom\": true,\n  \"drawTop\": false,\n  \"drawHat\": true,\n  \"cover\": 25.0,\n  \"barDiaBot\": 10.0,\n  \"spacingBot\": 200.0,\n  \"botHook\": 100.0,\n  \"botHookType\": 1,\n  \"barDiaTop\": 10.0,\n  \"spacingTop\": 200.0,\n  \"topHook\": 100.0,\n  \"barDiaHat\": 10.0,\n  \"spacingHat\": 200.0,\n  \"barDiaDist\": 6.0,\n  \"spacingDist\": 300.0,\n  \"slabHook\": 80.0,\n  \"beamHook\": 150.0,\n  \"edgeAnchorage\": 150.0\n}"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName,
			Name = "Vẽ Thép Móng",
			JsFileName = "draw_foundation_rebar.js",
			Description = "Chạy kịch bản rải thép móng (lớp trên, lớp dưới, đai) cho các Móng đang được chọn.",
			JsonConfigFileName = "foundation_rebar_config.json",
			PromptTemplate = "Chạy kịch bản rải thép móng (lớp trên, lớp dưới, đai) cho các Móng đang được chọn bằng file proxy-server/draw_foundation_rebar.js",
			HasJsonConfig = true,
			DefaultJsonContent = "{\n  \"cover\": 50,\n  \"barDiaMain\": 12,\n  \"spacingMain\": 150,\n  \"hookLen\": 300,\n  \"barDiaStirrup\": 10,\n  \"spacingStirrup\": 300\n}"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName,
			Name = "Auto Đánh Số Hiệu Thép",
			JsFileName = "apply_rebar_numbers.js",
			Description = "Tự động đánh lại số hiệu cốt thép trên toàn bộ mô hình hoặc theo một phân vùng cụ thể dựa trên luật ưu tiên mặc định.",
			JsonConfigFileName = "rebar_number_config.json",
			PromptTemplate = "Chạy công cụ đánh số hiệu thép tự động bằng file proxy-server/Scripts/Rebar/apply_rebar_numbers.js",
			HasJsonConfig = true,
			DefaultJsonContent = "{\n  \"startNumber\": 1,\n  \"categoryFilter\": \"Tất cả\",\n  \"partitionFilter\": \"\"\n}"
		});
		string groupName2 = "Trình Bày (Documentation)";
		Commands.Add(new McpToolItem
		{
			GroupName = groupName2,
			Name = "Auto Dim Móng",
			JsFileName = "dim_all_foundations.js",
			Description = "Chạy lệnh tự động Dim và Tag mặt cắt móng cọc cho các Móng tôi đang chọn trên Active View.",
			PromptTemplate = "Chạy lệnh tự động Dim và Tag mặt cắt móng cọc cho các Móng tôi đang chọn trên Active View bằng file proxy-server/dim_all_foundations.js"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName2,
			Name = "Auto Dim Cột",
			JsFileName = "dim_all_columns.js",
			Description = "Khởi chạy quy trình Auto Dim và Tag mặt cắt ngang cho các Cột đang được lựa chọn trong mô hình.",
			PromptTemplate = "Khởi chạy quy trình Auto Dim và Tag mặt cắt ngang cho các Cột đang được lựa chọn trong mô hình bằng file proxy-server/dim_all_columns.js"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName2,
			Name = "Tiện Ích Dimension (Flip/Fixed)",
			JsFileName = "flip_dim.js / set_fixed_dim.js",
			Description = "Thao tác với Dimension: Đảo chiều hoặc cố định đường dóng.",
			PromptTemplate = "Chạy kịch bản đảo chiều Dimension bằng file proxy-server/flip_dim.js hoặc cố định đường dóng bằng proxy-server/set_fixed_dim.js"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName2,
			Name = "Tách Nhóm Dimension",
			JsFileName = "split_dim_by_selection.js",
			Description = "Tách đường Dimension liên tục thành các nhóm nhỏ hơn dựa trên các đối tượng được chọn cùng.",
			PromptTemplate = "Tách đường Dimension liên tục thành các nhóm nhỏ bằng file proxy-server/split_dim_by_selection.js"
		});
		string groupName3 = "Mô Hình Phân Tích (Analytical)";
		Commands.Add(new McpToolItem
		{
			GroupName = groupName3,
			Name = "Auto Mesh Sàn",
			JsFileName = "auto_divide_analytical_panels.js",
			Description = "Chạy thuật toán Đồ thị phẳng (Planar Graph) để tự động băm nhỏ các Sàn phân tích.",
			PromptTemplate = "Chạy thuật toán Đồ thị phẳng (Planar Graph) để tự động băm nhỏ các Sàn phân tích (Analytical Panel) đang được chọn dựa trên lưới Dầm giao cắt bằng file proxy-server/auto_divide_analytical_panels.js"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName3,
			Name = "Extend/Trim Dầm Phân Tích",
			JsFileName = "auto_extend_trim_analytical_members.js",
			Description = "Tự động Extend hoặc Trim các điểm mút của Dầm phân tích vào các nút giao cắt gần nhất.",
			PromptTemplate = "Tự động Extend hoặc Trim các điểm mút của Dầm phân tích (Analytical Member) vào các nút giao cắt gần nhất bằng file proxy-server/auto_extend_trim_analytical_members.js"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName3,
			Name = "Nối Nút Phân Tích Tự Động",
			JsFileName = "auto_connect_analytical_nodes.js",
			Description = "Quét và tự động nối các Node phân tích rời rạc trong phạm vi dung sai cho phép.",
			PromptTemplate = "Quét và tự động nối các Node phân tích (Analytical Nodes) rời rạc trong phạm vi dung sai cho phép bằng file proxy-server/auto_connect_analytical_nodes.js"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName3,
			Name = "Xóa Mô Hình Phân Tích Trùng Lặp",
			JsFileName = "cleanup_duplicate_analytical_models.js",
			Description = "Dọn dẹp và xóa các đối tượng Analytical Model bị tạo đè hoặc trùng lặp vị trí.",
			PromptTemplate = "Dọn dẹp và xóa các đối tượng Analytical Model bị tạo đè hoặc trùng lặp vị trí bằng file proxy-server/cleanup_duplicate_analytical_models.js"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName3,
			Name = "Căn chỉnh cao độ Sàn Phân Tích",
			JsFileName = "align_analytical_panel.js",
			Description = "Căn chỉnh cao độ của các Sàn phân tích (Analytical Panel) về cùng cao độ (Elevation) với sàn kết cấu.",
			PromptTemplate = "Căn chỉnh cao độ Sàn Phân Tích bằng file proxy-server/align_analytical_panel.js"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName3,
			Name = "Tạo Sàn Phân Tích từ Nodes",
			JsFileName = "create_panel_from_nodes.js",
			Description = "Dựng Sàn phân tích mới đi qua các Analytical Nodes đang được chọn (ví dụ: tạo sàn phẳng, dốc).",
			PromptTemplate = "Tạo Sàn Phân Tích từ Nodes bằng file proxy-server/create_panel_from_nodes.js"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName3,
			Name = "Đơn giản hóa Sàn Phân Tích",
			JsFileName = "simplify_analytical_panel_contour.js",
			Description = "Gộp các đường thẳng nối tiếp trên đường bao của Sàn phân tích đang chọn thành 1 đường liên tục.",
			PromptTemplate = "Đơn giản hóa Sàn Phân Tích bằng file proxy-server/simplify_analytical_panel_contour.js"
		});
		string groupName4 = "Mô Hình Giải Tích FEM 3D (HT-Analysis)";
		Commands.Add(new McpToolItem
		{
			GroupName = groupName4,
			Name = "Dựng Khung Nhà Phố 3D FEM",
			JsFileName = "fem_batch_build_geometry",
			Description = "Khởi tạo hệ tầng, lưới trục, và dựng đồng loạt hệ cột, dầm, sàn trong cửa sổ FEM 3D (HT-Analysis).",
			PromptTemplate = "Dựng khung nhà 3D vào công cụ FEM 3D (HT-Analysis) bằng Action 'fem_batch_build_geometry' tại cổng ws://127.0.0.1:7777"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName4,
			Name = "Gán Tải Trọng & Gió TCVN 2737:2023",
			JsFileName = "fem_add_story_wind_loads",
			Description = "Gán tĩnh tải SDL, hoạt tải LIVE, tải tường xây dầm biên, và áp lực gió tầng chuẩn TCVN vào tâm khối lượng.",
			PromptTemplate = "Gán tải trọng hoàn thiện, hoạt tải và lực gió tầng chuẩn TCVN 2737:2023 vào mô hình FEM 3D tại cổng ws://127.0.0.1:7777"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName4,
			Name = "Giải Matrix Stiffness & Xuất ETABS e2k",
			JsFileName = "fem_run_analysis",
			Description = "Tự động sinh tổ hợp TCVN 5574:2018, giải phần tử hữu hạn 3D trích xuất chuyển vị, và xuất file e2k đồng bộ.",
			PromptTemplate = "Sinh tổ hợp TCVN 5574:2018, giải FEM 3D và xuất file ETABS .e2k bằng action 'fem_run_analysis' và 'fem_export_to_etabs_e2k'"
		});
		string groupName5 = "AutoCAD (COM Automation)";
		Commands.Add(new McpToolItem
		{
			GroupName = groupName5,
			Name = "Kết nối AutoCAD",
			JsFileName = "autocad_connect",
			Description = "Kết nối với phần mềm AutoCAD đang mở qua COM và trả về thông tin bản vẽ.",
			PromptTemplate = "Chạy lệnh kết nối AutoCAD"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName5,
			Name = "Lấy các Layer AutoCAD",
			JsFileName = "autocad_get_layers",
			Description = "Lấy danh sách tất cả các Layer trong bản vẽ AutoCAD hiện hành.",
			PromptTemplate = "Chạy lệnh lấy các layer trong bản vẽ AutoCAD"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName5,
			Name = "Lấy đối tượng đang chọn",
			JsFileName = "autocad_get_selection",
			Description = "Lấy thông tin hình học và layer của các đối tượng đang quét chọn trong AutoCAD.",
			PromptTemplate = "Chạy lệnh lấy đối tượng đang chọn trong AutoCAD"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName5,
			Name = "Lấy các Text Styles",
			JsFileName = "autocad_get_text_styles",
			Description = "Lấy danh sách các Text Styles cùng phông chữ trong bản vẽ.",
			PromptTemplate = "Lấy danh sách Text Styles trong AutoCAD"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName5,
			Name = "Lấy các Dim Styles",
			JsFileName = "autocad_get_dim_styles",
			Description = "Lấy danh sách các Dim Styles có trong bản vẽ.",
			PromptTemplate = "Lấy danh sách Dim Styles trong AutoCAD"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName5,
			Name = "Vẽ Đường Tròn AutoCAD",
			JsFileName = "autocad_draw_circle",
			Description = "Vẽ đường tròn mới trong AutoCAD tại tọa độ tâm và bán kính.",
			PromptTemplate = "Vẽ đường tròn AutoCAD tại 0,0 bán kính 500"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName5,
			Name = "Vẽ Cột AutoCAD",
			JsFileName = "autocad_draw_column",
			Description = "Vẽ cột dạng hình chữ nhật và hatch solid tự động.",
			PromptTemplate = "Vẽ cột AutoCAD tại tâm 0,0 kích thước 220x400"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName5,
			Name = "Vẽ Dầm AutoCAD (2 nét biên)",
			JsFileName = "autocad_draw_beam",
			Description = "Vẽ dầm gồm 2 đường nét biên song song offset từ trục dầm.",
			PromptTemplate = "Vẽ dầm AutoCAD từ 0,0 đến 5000,0 bề rộng 220"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName5,
			Name = "Vẽ Bảng AutoCAD",
			JsFileName = "autocad_draw_table",
			Description = "Tạo bảng thống kê cốt thép/cấu kiện mới trong AutoCAD.",
			PromptTemplate = "Tạo bảng AutoCAD tại 0,0 gồm 5 dòng 4 cột"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName5,
			Name = "Lấy hộp bao đối tượng",
			JsFileName = "autocad_get_bounding_box",
			Description = "Lấy tọa độ điểm min/max giới hạn đối tượng bằng Handle.",
			PromptTemplate = "Lấy bounding box đối tượng trong AutoCAD"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName5,
			Name = "Xuất bản vẽ ra PDF",
			JsFileName = "autocad_export_pdf",
			Description = "In bản vẽ hoặc layout hiện tại ra file PDF.",
			PromptTemplate = "Xuất bản vẽ AutoCAD ra PDF"
		});
		Commands.Add(new McpToolItem
		{
			GroupName = groupName5,
			Name = "Gửi lệnh AutoCAD trực tiếp",
			JsFileName = "autocad_send_command",
			Description = "Gửi chuỗi lệnh thô (SendCommand) xuống AutoCAD để thực thi.",
			PromptTemplate = "Gửi lệnh REGEN xuống AutoCAD"
		});
	}

	private void vlWLAxKbU09()
	{
		if (string.IsNullOrEmpty(OfflineFolderPath) || !Directory.Exists(OfflineFolderPath))
		{
			return;
		}
		string groupName = "Thư Mục Offline (Admin Scripts)";
		try
		{
			string[] array = (from f in Directory.GetFiles(OfflineFolderPath, "*.*", SearchOption.AllDirectories)
				where f.EndsWith(".js", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".py", StringComparison.OrdinalIgnoreCase)
				select f).ToArray();
			foreach (string text in array)
			{
				string directoryName = Path.GetDirectoryName(text.Substring(OfflineFolderPath.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
				string groupName2 = ((!string.IsNullOrEmpty(directoryName)) ? ("Thư Mục Offline - " + directoryName.Replace(Path.DirectorySeparatorChar, ' ').Replace(Path.AltDirectorySeparatorChar, ' ')) : "Thư Mục Offline (Admin Scripts)");
				string fileName = Path.GetFileName(text);
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
				string text2 = Path.GetExtension(text).ToLower();
				string description = ((text2 == ".py") ? "Kịch bản Python Offline từ thư mục Admin." : "Kịch bản Offline từ thư mục Admin.");
				try
				{
					List<string> list = File.ReadLines(text).Take(20).ToList();
					bool flag = false;
					foreach (string item in list)
					{
						string text3 = item.Trim();
						if (text3.Contains("@description") || text3.Contains("Description:"))
						{
							int num2 = text3.IndexOf("@description");
							if (num2 == -1)
							{
								num2 = text3.IndexOf("Description:");
							}
							string text4 = text3.Substring(num2 + (text3.Contains("@description") ? 12 : 12)).Trim();
							if (text4.EndsWith("*/"))
							{
								text4 = text4.Substring(0, text4.Length - 2).Trim();
							}
							if (!string.IsNullOrEmpty(text4))
							{
								description = text4;
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						string text5 = list.FirstOrDefault((string l) => l.Trim().StartsWith("//") || l.Trim().StartsWith("#"));
						if (text5 != null)
						{
							description = ((!text5.Trim().StartsWith("//")) ? text5.Trim().Substring(1).Trim() : text5.Trim().Substring(2).Trim());
						}
					}
				}
				catch
				{
				}
				Commands.Add(new McpToolItem
				{
					GroupName = groupName2,
					Name = fileNameWithoutExtension,
					JsFileName = fileName,
					Description = description,
					JsonConfigFileName = fileNameWithoutExtension + "_config.json",
					PromptTemplate = ((!(text2 == ".py")) ? ("Thực thi kịch bản bằng file tuyệt đối tại: " + text) : ("Thực thi kịch bản Python bằng file tuyệt đối tại: " + text)),
					HasJsonConfig = true,
					DefaultJsonContent = "{}",
					FilePath = text
				});
			}
		}
		catch (Exception ex)
		{
			Commands.Add(new McpToolItem
			{
				GroupName = groupName,
				Name = "Lỗi Đọc Thư Mục",
				JsFileName = "error.js",
				Description = "Lỗi khi quét thư mục: " + ex.Message,
				HasJsonConfig = false,
				PromptTemplate = ""
			});
		}
	}

	[CompilerGenerated]
	private bool CkPLAmVdobA(object object_2)
	{
		if (string.IsNullOrWhiteSpace(SearchText))
		{
			return true;
		}
		if (object_2 is McpToolItem { Name: var name } mcpToolItem2)
		{
			if (name == null || name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) < 0)
			{
				string jsFileName = mcpToolItem2.JsFileName;
				if (jsFileName == null || jsFileName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) < 0)
				{
					string groupName = mcpToolItem2.GroupName;
					if (groupName == null)
					{
						return false;
					}
					return groupName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
				}
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private void g3gLAjM0SWJ(object object_2)
	{
		yuDLAeyjyhX();
	}

	internal static bool n43T5OwOoe5Y3HiHhXmD()
	{
		return umQuiDwO4hewVh3QvhqN == null;
	}
}
