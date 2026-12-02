using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class AiChatHistoryStore
{
	private static readonly Lazy<AiChatHistoryStore> JBKLODeRksw;

	private readonly string pekLObmfXoU;

	private readonly string F1yLOvm7W5A;

	private readonly string LtRLOBVbd4C;

	internal static object ERlhvew1o4TRpf96giwr;

	public static AiChatHistoryStore Instance => JBKLODeRksw.Value;

	private AiChatHistoryStore()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
		pekLObmfXoU = Path.Combine(folderPath, "HtStructural", "AiData");
		if (!Directory.Exists(pekLObmfXoU))
		{
			Directory.CreateDirectory(pekLObmfXoU);
		}
		F1yLOvm7W5A = Path.Combine(pekLObmfXoU, "chat_sessions.json");
		LtRLOBVbd4C = Path.Combine(pekLObmfXoU, "saved_prompts.json");
	}

	public List<AiChatSession> mQ3LOjOHGuV()
	{
		try
		{
			if (File.Exists(F1yLOvm7W5A))
			{
				List<AiChatSession> list = JsonConvert.DeserializeObject<List<AiChatSession>>(File.ReadAllText(F1yLOvm7W5A, Encoding.UTF8));
				if (list != null)
				{
					return list.OrderByDescending((AiChatSession s) => s.UpdatedAt).ToList();
				}
			}
		}
		catch
		{
		}
		return new List<AiChatSession>();
	}

	public void GT9LONYKHrF(AiChatSession aiChatSession_0)
	{
		if (aiChatSession_0 != null && !string.IsNullOrWhiteSpace(aiChatSession_0.Id))
		{
			List<AiChatSession> list = mQ3LOjOHGuV();
			int num = list.FindIndex((AiChatSession s) => s.Id == aiChatSession_0.Id);
			aiChatSession_0.UpdatedAt = DateTime.Now;
			if (num >= 0)
			{
				list[num] = aiChatSession_0;
			}
			else
			{
				list.Insert(0, aiChatSession_0);
			}
			Q28LO3dMbHr(list);
		}
	}

	public void HY2LOcA9iTb(string string_3)
	{
		if (!string.IsNullOrWhiteSpace(string_3))
		{
			List<AiChatSession> list = mQ3LOjOHGuV();
			list.RemoveAll((AiChatSession s) => s.Id == string_3);
			Q28LO3dMbHr(list);
		}
	}

	public void ANyLOT65OBl()
	{
		try
		{
			if (File.Exists(F1yLOvm7W5A))
			{
				File.Delete(F1yLOvm7W5A);
			}
		}
		catch
		{
			Q28LO3dMbHr(new List<AiChatSession>());
		}
	}

	private void Q28LO3dMbHr(List<AiChatSession> list_0)
	{
		try
		{
			string contents = JsonConvert.SerializeObject(list_0.OrderByDescending((AiChatSession s) => s.UpdatedAt).Take(50).ToList(), Formatting.Indented);
			File.WriteAllText(F1yLOvm7W5A, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	public List<AiSavedPrompt> Xn2LOZxZ2JZ()
	{
		try
		{
			if (File.Exists(LtRLOBVbd4C))
			{
				List<AiSavedPrompt> list = JsonConvert.DeserializeObject<List<AiSavedPrompt>>(File.ReadAllText(LtRLOBVbd4C, Encoding.UTF8));
				if (list != null && list.Count > 0)
				{
					return list;
				}
			}
		}
		catch
		{
		}
		return new List<AiSavedPrompt>();
	}

	public void Y7LLOPC2o1H(string string_3, string string_4, string string_5 = "Ket cau")
	{
		if (!string.IsNullOrWhiteSpace(string_4))
		{
			List<AiSavedPrompt> list = Xn2LOZxZ2JZ();
			list.Insert(0, new AiSavedPrompt
			{
				Title = ((!string.IsNullOrWhiteSpace(string_3)) ? string_3 : ((string_4.Length <= 40) ? string_4 : (string_4.Substring(0, 40) + "..."))),
				PromptText = string_4,
				Category = string_5,
				CreatedAt = DateTime.Now,
				IsCustom = true
			});
			try
			{
				string contents = JsonConvert.SerializeObject(list, Formatting.Indented);
				File.WriteAllText(LtRLOBVbd4C, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			catch
			{
			}
		}
	}

	public void d6eLORZQRwa(string string_3)
	{
		if (!string.IsNullOrWhiteSpace(string_3))
		{
			List<AiSavedPrompt> list = Xn2LOZxZ2JZ();
			list.RemoveAll((AiSavedPrompt p) => p.Id == string_3);
			try
			{
				string contents = JsonConvert.SerializeObject(list, Formatting.Indented);
				File.WriteAllText(LtRLOBVbd4C, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			catch
			{
			}
		}
	}

	public List<AiSavedPrompt> UY7LOJIqhsk()
	{
		return new List<AiSavedPrompt>
		{
			new AiSavedPrompt
			{
				Id = "revit_count",
				Title = "Xem số lượng cấu kiện Revit",
				PromptText = "Xem mô hình Revit hiện tại có bao nhiêu cột, dầm kết cấu, sàn, tường và cao trình",
				Category = "Mô hình Revit",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "revit_info",
				Title = "Thông tin dự án Revit",
				PromptText = "Kiểm tra thông tin dự án Revit đang mở: Tên file, đường dẫn và View hiện tại",
				Category = "Mô hình Revit",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "revit_pick",
				Title = "Kiểm tra cấu kiện đã chọn",
				PromptText = "Kiểm tra thông tin chi tiết các cấu kiện đang được chọn trên bản vẽ",
				Category = "Mô hình Revit",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "fem_frame_3d",
				Title = "Khởi tạo khung không gian FEM 3D",
				PromptText = "Dựng mô hình khung không gian 3 tầng nhịp 5x20m, chiều cao tầng 3.6m trong FEM 3D",
				Category = "FEM 3D",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "fem_sync_revit",
				Title = "Đồng bộ Revit sang FEM 3D",
				PromptText = "Đồng bộ toàn bộ dầm, cột, sàn từ mô hình Revit hiện hành sang FEM 3D",
				Category = "FEM 3D",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "fem_slab_load",
				Title = "Gán tải trọng sàn FEM 3D",
				PromptText = "Gán tĩnh tải hoàn thiện 1.3 kN/m2 và hoạt tải sử dụng 1.5 kN/m2 lên sàn",
				Category = "Tải Trọng",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "fem_beam_load",
				Title = "Gán tải tường biên dầm",
				PromptText = "Gán tải trọng tường xây 2.0 kN/m2 dọc theo các biên dầm",
				Category = "Tải Trọng",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "fem_export_e2k",
				Title = "Xuất sơ đồ tính sang ETABS e2k",
				PromptText = "Xuất toàn bộ mô hình sơ đồ tính hiện hành sang tệp ETABS .e2k",
				Category = "ETABS / FEM",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "fem_summary",
				Title = "Trích xuất tổng quan FEM 3D",
				PromptText = "Kiểm tra tổng quan số lượng nút, phần tử thanh và tải trọng trong mô hình FEM 3D",
				Category = "FEM 3D",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "rebar_beam_cont",
				Title = "Bố trí thép dầm liên tục",
				PromptText = "Bố trí thép dầm liên tục trục 2: Thép gối 2D20+2D22, thép nhịp 3D20, đai D8a100/200",
				Category = "Thép Dầm",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "rebar_col_splice",
				Title = "Bố trí thép cột nối so le",
				PromptText = "Bố trí thép cột C1 tiết diện 400x400 nối so le, 8D20 đai D8a100/200",
				Category = "Thép Cột",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "rebar_pile_cap",
				Title = "Bố trí thép đài móng cọc",
				PromptText = "Bố trí thép đài móng cọc 5 tim cọc D400: Thép đáy D16a150 2 phương kèm thép giằng móng",
				Category = "Thép Móng",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "rebar_slab_2layers",
				Title = "Bố trí thép sàn 2 lớp",
				PromptText = "Bố trí thép sàn 2 lớp: Lớp dưới D10a150 2 phương, lớp trên D10a150 mũ gối",
				Category = "Thép Sàn",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "view_rename_mark",
				Title = "Đổi tên View Dầm theo Mark",
				PromptText = "Tự động đổi tên các View Dầm trên bản vẽ theo Mark của dầm chính triệt tiêu hậu tố _1",
				Category = "Bản Vẽ",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "view_dim_mcd",
				Title = "Auto Dim & Tag MCD Dầm",
				PromptText = "Tự động đo kích thước chuỗi dầm (Auto Dim) và đặt Tag thép mặt cắt dọc dầm",
				Category = "Bản Vẽ",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "view_dim_mcn",
				Title = "Auto Dim & Tag MCN Dầm",
				PromptText = "Tự động Dim và Tag thép mặt cắt ngang dầm (Cross-Section)",
				Category = "Bản Vẽ",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "tcvn_crack_width",
				Title = "Kiểm toán bề rộng vết nứt",
				PromptText = "Kiểm toán bề rộng vết nứt dầm BTCT acrc theo Mục 8.2.2 TCVN 5574:2018",
				Category = "TCVN 5574",
				IsCustom = false
			},
			new AiSavedPrompt
			{
				Id = "tcvn_wind_load",
				Title = "Tính toán tải trọng gió TCVN 2737",
				PromptText = "Tính toán tải trọng gió theo TCVN 2737:2023 vùng gió II-B địa hình B",
				Category = "TCVN 2737",
				IsCustom = false
			}
		};
	}

	static AiChatHistoryStore()
	{
		JBKLODeRksw = new Lazy<AiChatHistoryStore>(() => new AiChatHistoryStore());
	}

	internal static bool dN6FiGw1kYIYlqCEpTUH()
	{
		return ERlhvew1o4TRpf96giwr == null;
	}
}
