using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Setup.HtMCP.UI;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class AiChatClient
{
	private sealed class iF1GPfPBhKENiNrkSXkw
	{
		[CompilerGenerated]
		private bool A23PBQhd83W;

		[CompilerGenerated]
		private bool kgtPB6k88hW;

		[CompilerGenerated]
		private bool J3dPBrrOlyI;

		[CompilerGenerated]
		private bool qTnPBXAgrNW;

		[CompilerGenerated]
		private bool M1ePB0jOy80;

		[CompilerGenerated]
		private bool o80PB2IKwJt;

		[CompilerGenerated]
		private JArray? STMPBfq18X8;

		[CompilerGenerated]
		private string? B59PBI4S6Mb;

		[CompilerGenerated]
		private bool ofsPBygDMyF;

		[CompilerGenerated]
		private int P29PBSUnSY7;

		private static object? E7qSuQ0DC4O47tfOpBRw;

		public bool DisableTools
		{
			[CompilerGenerated]
			get
			{
				return A23PBQhd83W;
			}
			[CompilerGenerated]
			set
			{
				A23PBQhd83W = value;
			}
		}

		public bool StripImages
		{
			[CompilerGenerated]
			get
			{
				return kgtPB6k88hW;
			}
			[CompilerGenerated]
			set
			{
				kgtPB6k88hW = value;
			}
		}

		public bool UseMaxCompletionTokens
		{
			[CompilerGenerated]
			get
			{
				return J3dPBrrOlyI;
			}
			[CompilerGenerated]
			set
			{
				J3dPBrrOlyI = value;
			}
		}

		public bool OmitTemperature
		{
			[CompilerGenerated]
			get
			{
				return qTnPBXAgrNW;
			}
			[CompilerGenerated]
			set
			{
				qTnPBXAgrNW = value;
			}
		}

		public bool StepDownOutputLimit8192
		{
			[CompilerGenerated]
			get
			{
				return M1ePB0jOy80;
			}
			[CompilerGenerated]
			set
			{
				M1ePB0jOy80 = value;
			}
		}

		public bool FallbackDefaultToolsTried
		{
			[CompilerGenerated]
			get
			{
				return o80PB2IKwJt;
			}
			[CompilerGenerated]
			set
			{
				o80PB2IKwJt = value;
			}
		}

		public JArray? CustomToolsPayload
		{
			[CompilerGenerated]
			get
			{
				return STMPBfq18X8;
			}
			[CompilerGenerated]
			set
			{
				STMPBfq18X8 = value;
			}
		}

		public string? ModelOverride
		{
			[CompilerGenerated]
			get
			{
				return B59PBI4S6Mb;
			}
			[CompilerGenerated]
			set
			{
				B59PBI4S6Mb = value;
			}
		}

		public bool ModelFallbackTried
		{
			[CompilerGenerated]
			get
			{
				return ofsPBygDMyF;
			}
			[CompilerGenerated]
			set
			{
				ofsPBygDMyF = value;
			}
		}

		public int EmptyResponseRetryCount
		{
			[CompilerGenerated]
			get
			{
				return P29PBSUnSY7;
			}
			[CompilerGenerated]
			set
			{
				P29PBSUnSY7 = value;
			}
		}

		public iF1GPfPBhKENiNrkSXkw a2VPBweb8jL(Action<iF1GPfPBhKENiNrkSXkw> action_0)
		{
			iF1GPfPBhKENiNrkSXkw iF1GPfPBhKENiNrkSXkw2 = (iF1GPfPBhKENiNrkSXkw)MemberwiseClone();
			action_0(iF1GPfPBhKENiNrkSXkw2);
			return iF1GPfPBhKENiNrkSXkw2;
		}

		internal static bool v31nhT0DiDrssRP7AIsb()
		{
			return E7qSuQ0DC4O47tfOpBRw == null;
		}
	}

	private static readonly HttpClient dlvL1FgRVX4;

	[CompilerGenerated]
	private string wfDL1Y6pvYf = "https://openrouter.ai/api/v1";

	[CompilerGenerated]
	private string JP4L1dEL6XV = "google/gemini-2.5-flash";

	[CompilerGenerated]
	private string euPL1pKckXk = string.Empty;

	[CompilerGenerated]
	private int yHxL1tDUDMt = 16384;

	[CompilerGenerated]
	private bool ExfL1zosJkY = true;

	[CompilerGenerated]
	private int ea8L7VqPTTP = 180;

	internal static object bQbBcLw1DJsaOayAvjns;

	public string BaseUrl
	{
		[CompilerGenerated]
		get
		{
			return wfDL1Y6pvYf;
		}
		[CompilerGenerated]
		set
		{
			wfDL1Y6pvYf = value;
		}
	}

	public string ModelName
	{
		[CompilerGenerated]
		get
		{
			return JP4L1dEL6XV;
		}
		[CompilerGenerated]
		set
		{
			JP4L1dEL6XV = value;
		}
	}

	public string ApiKey
	{
		[CompilerGenerated]
		get
		{
			return euPL1pKckXk;
		}
		[CompilerGenerated]
		set
		{
			euPL1pKckXk = value;
		}
	}

	public int MaxTokens
	{
		[CompilerGenerated]
		get
		{
			return yHxL1tDUDMt;
		}
		[CompilerGenerated]
		set
		{
			yHxL1tDUDMt = value;
		}
	}

	public bool EnableTools
	{
		[CompilerGenerated]
		get
		{
			return ExfL1zosJkY;
		}
		[CompilerGenerated]
		set
		{
			ExfL1zosJkY = value;
		}
	}

	public int CloudTimeoutSeconds
	{
		[CompilerGenerated]
		get
		{
			return ea8L7VqPTTP;
		}
		[CompilerGenerated]
		set
		{
			ea8L7VqPTTP = value;
		}
	}

	public static List<object> f73L1Xhrvmc()
	{
		List<object> list = new List<object>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			JArray jArray = McpToolDispatcher.sZXLaOTBkIt((string name) =>
			{
				if (string.IsNullOrWhiteSpace(name))
				{
					return false;
				}
				string text5 = name.Trim();
				return string.Equals(text5, "mcp_search_tools", StringComparison.OrdinalIgnoreCase) || string.Equals(text5, "mcp_call_tool", StringComparison.OrdinalIgnoreCase) || text5.StartsWith("fem_", StringComparison.OrdinalIgnoreCase);
			});
			if (jArray != null)
			{
				for (int num = 0; num < 2; num++)
				{
					for (int num2 = 0; num2 < jArray.Count; num2++)
					{
						if (!(jArray[num2] is JObject jObject))
						{
							continue;
						}
						JToken? jToken = jObject["function"];
						object obj;
						if (jToken != null)
						{
							JToken? jToken2 = jToken["name"];
							if (jToken2 != null)
							{
								obj = jToken2.ToString();
								if (obj != null)
								{
									goto IL_00a0;
								}
							}
							else
							{
								obj = null;
							}
						}
						else
						{
							obj = null;
						}
						obj = string.Empty;
						goto IL_00a0;
						IL_00a0:
						string text = ((string)obj).Trim();
						if (!string.IsNullOrEmpty(text))
						{
							bool flag = text.StartsWith("mcp_", StringComparison.OrdinalIgnoreCase);
							if ((num != 0 || flag) && !((num == 1) & flag) && hashSet.Add(text))
							{
								list.Add(jObject);
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		if (list.Count == 0)
		{
			foreach (object item in ijaL12Wgf5N())
			{
				string text2 = uW4L10EDXhv(item);
				if (!string.IsNullOrEmpty(text2) && hashSet.Add(text2))
				{
					list.Add(item);
				}
			}
		}
		List<object> list2 = lZbL1fZ5dSa();
		Dictionary<string, JObject> dictionary = null;
		try
		{
			JArray jArray2 = McpToolDispatcher.sZXLaOTBkIt((string name) => !string.IsNullOrWhiteSpace(name) && !name.Trim().StartsWith("fem_", StringComparison.OrdinalIgnoreCase));
			if (jArray2 != null && jArray2.Count > 0)
			{
				dictionary = new Dictionary<string, JObject>(StringComparer.OrdinalIgnoreCase);
				for (int num3 = 0; num3 < jArray2.Count; num3++)
				{
					if (!(jArray2[num3] is JObject jObject2))
					{
						continue;
					}
					JToken? jToken3 = jObject2["function"];
					object obj3;
					if (jToken3 != null)
					{
						JToken? jToken4 = jToken3["name"];
						if (jToken4 != null)
						{
							obj3 = jToken4.ToString();
							if (obj3 != null)
							{
								goto IL_01b5;
							}
						}
						else
						{
							obj3 = null;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = string.Empty;
					goto IL_01b5;
					IL_01b5:
					string text3 = ((string)obj3).Trim();
					if (!string.IsNullOrEmpty(text3) && !dictionary.ContainsKey(text3))
					{
						dictionary[text3] = jObject2;
					}
				}
			}
		}
		catch
		{
			dictionary = null;
		}
		for (int num4 = 0; num4 < list2.Count; num4++)
		{
			object obj5 = list2[num4];
			string text4 = uW4L10EDXhv(obj5);
			if (string.IsNullOrEmpty(text4) || !hashSet.Add(text4))
			{
				continue;
			}
			if (dictionary == null || !dictionary.TryGetValue(text4, out var value) || value == null)
			{
				try
				{
					JObject jObject3 = (obj5 as JObject) ?? JObject.FromObject(obj5);
					if (jObject3["function"] is JObject jObject4 && jObject4["parameters"] is JObject jobject_)
					{
						jObject4["parameters"] = McpToolDispatcher.YsBLa7BuVxT(jobject_);
					}
					list.Add(jObject3);
				}
				catch
				{
					list.Add(obj5);
				}
			}
			else
			{
				list.Add(value);
			}
		}
		return list;
	}

	private static string uW4L10EDXhv(object? toolItem)
	{
		object obj;
		if (toolItem != null)
		{
			if (toolItem is JObject jObject)
			{
				JToken? jToken = jObject["function"];
				if (jToken != null)
				{
					JToken? jToken2 = jToken["name"];
					if (jToken2 != null)
					{
						obj = jToken2.ToString();
						if (obj != null)
						{
							goto IL_0038;
						}
					}
					else
					{
						obj = null;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
				goto IL_0038;
			}
			try
			{
				JToken? jToken3 = JObject.FromObject(toolItem)["function"];
				object obj2;
				if (jToken3 != null)
				{
					JToken? jToken4 = jToken3["name"];
					if (jToken4 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = jToken4.ToString();
						if (obj2 != null)
						{
							goto IL_007d;
						}
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = string.Empty;
				goto IL_007d;
				IL_007d:
				return ((string)obj2).Trim();
			}
			catch
			{
				return string.Empty;
			}
		}
		return string.Empty;
		IL_0038:
		return ((string)obj).Trim();
	}

	private static List<object> ijaL12Wgf5N()
	{
		return new List<object>
		{
			new
			{
				type = "function",
				function = new
				{
					name = "fem_calculate_rebar",
					description = "CHI DUNG CHO MODULE 3D FEM HT-ANALYSIS (sau khi da giai FEM bang fem_run_analysis): Tinh toan dien tich cot thep yeu cau As tu noi luc 3D FEM theo TCVN 5574:2018.",
					parameters = new
					{
						type = "object",
						properties = new Dictionary<string, object>
						{
							["standard"] = new
							{
								type = "string",
								description = "Tieu chuan: 'TCVN 5574:2018', mac dinh 'TCVN 5574:2018'"
							},
							["concrete_grade"] = new
							{
								type = "string",
								description = "Mac be tong: 'B20', 'B25', 'B30', mac dinh 'B25'"
							},
							["rebar_grade"] = new
							{
								type = "string",
								description = "Mac thep: 'CB300V', 'CB400V', 'CB500V', mac dinh 'CB400V'"
							},
							["auto_generate_strips"] = new
							{
								type = "boolean",
								description = "Tu dong chia dai Strip 1m va tinh thep san luon, mac dinh true"
							}
						}
					}
				}
			},
			new
			{
				type = "function",
				function = new
				{
					name = "fem_push_rebar_to_revit",
					description = "Day ket qua thiet ke thep tu FEM 3D vao truc tiep cac cau kien Revit 3D thuc te theo member_type.",
					parameters = new
					{
						type = "object",
						properties = new Dictionary<string, object> { ["member_type"] = new
						{
							type = "string",
							description = "'beam', 'column', 'slab', 'foundation', hoac 'all'"
						} }
					}
				}
			}
		};
	}

	private static List<object> lZbL1fZ5dSa()
	{
		List<object> list = new List<object>();
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_get_document_info",
				description = "Kiem tra thong tin mo hinh Revit dang mo (ten file, view hien hanh, so luong cau kien).",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>()
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_get_concrete_volume",
				description = "Thong ke chi tiet the tich khoi luong be tong (m3), so luong va phan loai tiet dien/tang cua cac cau kien trong mo hinh Revit (Cot, Dam, San, Vach, Mong hoac toan bo mo hinh).",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object> { ["category"] = new
					{
						type = "string",
						description = "Loai cau kien can tinh khoi luong: 'column' (cot), 'beam' (dam), 'floor' (san), 'wall' (vach), 'foundation' (mong), hoac 'all' (toan bo)"
					} }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_get_elements_detail",
				description = "Xem chi tiet thong tin hinh hoc (tiet dien b x h, chieu dai, kich thuoc, tang phan bo) cua cac cau kien Dam, Cot, San hoac cau kien dang chon tren man hinh Revit.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object> { ["category"] = new
					{
						type = "string",
						description = "Loai cau kien can xem: 'beam' (dam), 'column' (cot), 'floor' (san), hoac 'selected' (cau kien dang chon)"
					} }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "rebar_design_beam",
				description = "Thiet ke va bo tri thep dam (thep chu, thep dai, neo uon) theo TCVN 5574:2018.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["b"] = new
						{
							type = "number",
							description = "Chieu rong tiet dien dam (mm), vi du 200, 250, 300"
						},
						["h"] = new
						{
							type = "number",
							description = "Chieu cao tiet dien dam (mm), vi du 400, 500, 600"
						},
						["span"] = new
						{
							type = "number",
							description = "Chieu dai nhip dam (m), vi du 4.5, 6.0"
						},
						["moment_support"] = new
						{
							type = "number",
							description = "Momen uon tai goi (kNm)"
						},
						["moment_span"] = new
						{
							type = "number",
							description = "Momen uon tai nhip (kNm)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_open_tool",
				description = "Mo nhanh mot cong cu tren giao dien Revit Add-in HtStructural.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object> { ["tool_name"] = new
					{
						type = "string",
						description = "Ten cong cu can mo: 'fem', 'beam_rebar', 'column_rebar', 'slab_rebar', 'wind_load', 'etabs_export'"
					} },
					required = new string[1] { "tool_name" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_change_beam_section",
				description = "Doi tiet dien (FamilySymbol) cho Dam ket cau (Framing) trong Revit va dong bo sang FEM 3D. Dung khi nguoi dung bao: 'doi dam 200x400 sang 200x450', 'doi tiet dien dam', 'toan bo dam 200x400 doi thanh 200x500'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["source_filter"] = new
						{
							type = "string",
							description = "Loc tiet dien nguon can doi (vi du: '200x400' hoac 'all')"
						},
						["new_width"] = new
						{
							type = "number",
							description = "Be rong moi b (mm), vi du: 200"
						},
						["new_height"] = new
						{
							type = "number",
							description = "Chieu cao moi h (mm), vi du: 450, 500"
						},
						["new_type_name"] = new
						{
							type = "string",
							description = "Ten type moi (tuy chon, mac dinh '200x450')"
						},
						["scope"] = new
						{
							type = "string",
							description = "Pham vi: 'all' (toan bo mo hinh), 'active_view' (view hien tai), 'selected' (cac dam dang chon)"
						}
					},
					required = new string[2] { "new_width", "new_height" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_change_column_section",
				description = "Doi tiet dien (FamilySymbol) cho Cot ket cau (Columns) trong Revit va dong bo sang FEM 3D. Dung khi nguoi dung bao: 'doi cot 200x200 sang 300x300', 'doi tiet dien cot'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["source_filter"] = new
						{
							type = "string",
							description = "Loc tiet dien nguon can doi (vi du: '200x200' hoac 'all')"
						},
						["new_width"] = new
						{
							type = "number",
							description = "Be rong moi b (mm), vi du: 300"
						},
						["new_height"] = new
						{
							type = "number",
							description = "Chieu cao moi h (mm), vi du: 400"
						},
						["new_type_name"] = new
						{
							type = "string",
							description = "Ten type moi (tuy chon, mac dinh '300x400')"
						},
						["scope"] = new
						{
							type = "string",
							description = "Pham vi: 'all', 'active_view', 'selected'"
						}
					},
					required = new string[2] { "new_width", "new_height" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_level",
				description = "Tao moi mot Level (cao trinh tang) trong Revit. Dung khi nguoi dung bao: 'tao tang 2 cao do 3.6m', 'tao level moi'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["name"] = new
						{
							type = "string",
							description = "Ten cao trinh (vi du: 'Tang 2', 'Level 2')"
						},
						["elevation_m"] = new
						{
							type = "number",
							description = "Cao do tinh bang met (m), vi du: 3.6 hoac 7.2"
						}
					},
					required = new string[2] { "name", "elevation_m" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_grid",
				description = "Tao moi mot Luoi truc (Grid Line) trong Revit giua 2 diem toa do.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["name"] = new
						{
							type = "string",
							description = "Ten luoi truc (vi du: 'A', 'B', '1', '2')"
						},
						["start_x"] = new
						{
							type = "number",
							description = "Toa do X diem bat dau (mm)"
						},
						["start_y"] = new
						{
							type = "number",
							description = "Toa do Y diem bat dau (mm)"
						},
						["end_x"] = new
						{
							type = "number",
							description = "Toa do X diem ket thuc (mm)"
						},
						["end_y"] = new
						{
							type = "number",
							description = "Toa do Y diem ket thuc (mm)"
						}
					},
					required = new string[5] { "name", "start_x", "start_y", "end_x", "end_y" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_grids",
				description = "Tao NHANH CA HE LUOI TRUC trong Revit theo 2 phuong (truc doc danh so 1,2,3... va truc ngang danh chu A,B,C...). UU TIEN dung tool nay khi nguoi dung yeu cau dung he luoi / nhieu truc. Don vi mm.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["x_count"] = new
						{
							type = "integer",
							description = "So truc doc (danh so 1,2,3...) phan bo theo phuong X"
						},
						["x_spacing_mm"] = new
						{
							type = "number",
							description = "Nhip deu giua cac truc doc (mm)"
						},
						["x_spacings_mm"] = new
						{
							type = "array",
							items = new
							{
								type = "number"
							},
							description = "Danh sach nhip le theo phuong X (mm), vi du [5000, 6000, 5000]"
						},
						["y_count"] = new
						{
							type = "integer",
							description = "So truc ngang (danh chu A,B,C...) phan bo theo phuong Y"
						},
						["y_spacing_mm"] = new
						{
							type = "number",
							description = "Nhip deu giua cac truc ngang (mm)"
						},
						["y_spacings_mm"] = new
						{
							type = "array",
							items = new
							{
								type = "number"
							},
							description = "Danh sach nhip le theo phuong Y (mm)"
						},
						["origin_x_mm"] = new
						{
							type = "number",
							description = "Toa do X goc (mm), mac dinh 0"
						},
						["origin_y_mm"] = new
						{
							type = "number",
							description = "Toa do Y goc (mm), mac dinh 0"
						},
						["extent_mm"] = new
						{
							type = "number",
							description = "Doan thua dau truc (mm), mac dinh 2000"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_levels",
				description = "Tao NHANH NHIEU cao trinh Level trong Revit trong 1 lan goi. UU TIEN dung tool nay khi nguoi dung yeu cau tao tu 2 level/tang tro len (vi du 'tao level T1, T2, T3, T4 chieu cao moi tang 3.4m', 'tao 5 tang cao 3.6m'). Cao do CONG DON, don vi mm; tang dau = cao do goc + 1 chieu cao tang (T1=3400, T2=6800...).",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["levels"] = new
						{
							type = "array",
							description = "Danh sach cao trinh tuong minh [{name, elevation_mm}], vi du [{name:'T1', elevation_mm:3400}, {name:'T2', elevation_mm:6800}]",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["name"] = new
									{
										type = "string",
										description = "Ten level, vi du 'T1'"
									},
									["elevation_mm"] = new
									{
										type = "number",
										description = "Cao do tuyet doi (mm), cong don"
									}
								}
							}
						},
						["count"] = new
						{
							type = "integer",
							description = "So tang can tao deu"
						},
						["story_height_mm"] = new
						{
							type = "number",
							description = "Chieu cao moi tang (mm), vi du 3400"
						},
						["base_elevation_mm"] = new
						{
							type = "number",
							description = "Cao do tang dau tien (mm), vi du 3400"
						},
						["prefix"] = new
						{
							type = "string",
							description = "Tien to ten tang, mac dinh 'T'"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_column",
				description = "Dung 1 hoac HANG LOAT Cot ket cau (Structural Column) trong Revit. UU TIEN truyen mang 'columns' de dung tat ca cac cot tren mat bang trong 1 lan goi duy nhat.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["level_name"] = new
						{
							type = "string",
							description = "Ten Level dat cot (tuy chon, neu de trong se lay Level cua View hien tai)"
						},
						["top_level_name"] = new
						{
							type = "string",
							description = "Ten Level dinh cot (tuy chon)"
						},
						["width"] = new
						{
							type = "number",
							description = "Be rong cot b mac dinh (mm), vi du: 200"
						},
						["height"] = new
						{
							type = "number",
							description = "Chieu cao tiet dien cot h mac dinh (mm), vi du: 200"
						},
						["x"] = new
						{
							type = "number",
							description = "Toa do X tam cot (mm) - dung khi tao 1 cot le"
						},
						["y"] = new
						{
							type = "number",
							description = "Toa do Y tam cot (mm) - dung khi tao 1 cot le"
						},
						["mark"] = new
						{
							type = "string",
							description = "Ten ky hieu cot (Mark), vi du: 'C1', 'C2'"
						},
						["columns"] = new
						{
							type = "array",
							description = "Danh sach cac cot can dung hang loat [{x, y, width, height, mark}] (don vi mm)",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["x"] = new
									{
										type = "number",
										description = "Toa do X tam cot (mm)"
									},
									["y"] = new
									{
										type = "number",
										description = "Toa do Y tam cot (mm)"
									},
									["width"] = new
									{
										type = "number",
										description = "Be rong cot b (mm), vi du: 200"
									},
									["height"] = new
									{
										type = "number",
										description = "Chieu cao tiet dien cot h (mm), vi du: 200"
									},
									["mark"] = new
									{
										type = "string",
										description = "Ky hieu cot (Mark), vi du: 'C1'"
									}
								}
							}
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_beam",
				description = "Dung 1 hoac HANG LOAT Dam / Da kieng ket cau (Structural Framing) trong Revit. UU TIEN truyen mang 'beams' de dung toan bo dam/da kieng (vi du DK-1..DK-16) trong 1 lan goi duy nhat.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["level_name"] = new
						{
							type = "string",
							description = "Ten Level dat dam (tuy chon, neu de trong se lay Level cua View hien tai)"
						},
						["start_x"] = new
						{
							type = "number",
							description = "Toa do X diem dau dam (mm) - khi tao 1 dam le"
						},
						["start_y"] = new
						{
							type = "number",
							description = "Toa do Y diem dau dam (mm) - khi tao 1 dam le"
						},
						["end_x"] = new
						{
							type = "number",
							description = "Toa do X diem cuoi dam (mm) - khi tao 1 dam le"
						},
						["end_y"] = new
						{
							type = "number",
							description = "Toa do Y diem cuoi dam (mm) - khi tao 1 dam le"
						},
						["width"] = new
						{
							type = "number",
							description = "Be rong dam b (mm), vi du: 200"
						},
						["height"] = new
						{
							type = "number",
							description = "Chieu cao dam h (mm), vi du: 300 hoac 150"
						},
						["mark"] = new
						{
							type = "string",
							description = "Ten / Ky hieu dam (Mark), vi du: 'DK-1', 'DK-2'"
						},
						["z_offset"] = new
						{
							type = "number",
							description = "Cao do ha/nang dinh dam so voi Level (mm), mac dinh 0"
						},
						["beams"] = new
						{
							type = "array",
							description = "Danh sach cac dam/da kieng can dung hang loat [{start_x, start_y, end_x, end_y, width, height, mark, z_offset}] (don vi mm)",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["start_x"] = new
									{
										type = "number",
										description = "Toa do X diem dau dam (mm)"
									},
									["start_y"] = new
									{
										type = "number",
										description = "Toa do Y diem dau dam (mm)"
									},
									["end_x"] = new
									{
										type = "number",
										description = "Toa do X diem cuoi dam (mm)"
									},
									["end_y"] = new
									{
										type = "number",
										description = "Toa do Y diem cuoi dam (mm)"
									},
									["width"] = new
									{
										type = "number",
										description = "Be rong dam b (mm), vi du: 200, 100"
									},
									["height"] = new
									{
										type = "number",
										description = "Chieu cao dam h (mm), vi du: 300, 150, 250"
									},
									["mark"] = new
									{
										type = "string",
										description = "Ten dam (Mark), vi du: 'DK-1'"
									},
									["z_offset"] = new
									{
										type = "number",
										description = "Cao do offset Z (mm), mac dinh 0"
									}
								}
							}
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_floor",
				description = "Dung 1 hoac HANG LOAT ban San ket cau (Floor) trong Revit theo hinh chu nhat (min_x, min_y, max_x, max_y) hoac da giac (points). UU TIEN truyen mang 'floors' de dung toan bo cac o san trong 1 lan goi.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["level_name"] = new
						{
							type = "string",
							description = "Ten Level dat san (tuy chon)"
						},
						["thickness_mm"] = new
						{
							type = "number",
							description = "Chieu day san Hs (mm), vi du: 100, 120"
						},
						["height_offset_mm"] = new
						{
							type = "number",
							description = "Cao do san so voi Level (mm), vi du: -100 (FL -0.100), -50 (FL -0.050), -200 (FL -0.200)"
						},
						["min_x"] = new
						{
							type = "number",
							description = "Toa do X goc trai duoi (mm)"
						},
						["min_y"] = new
						{
							type = "number",
							description = "Toa do Y goc trai duoi (mm)"
						},
						["max_x"] = new
						{
							type = "number",
							description = "Toa do X goc phai tren (mm)"
						},
						["max_y"] = new
						{
							type = "number",
							description = "Toa do Y goc phai tren (mm)"
						},
						["points"] = new
						{
							type = "array",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["x"] = new
									{
										type = "number"
									},
									["y"] = new
									{
										type = "number"
									}
								}
							},
							description = "Danh sach cac diem da giac [{x, y}] (mm)"
						},
						["floors"] = new
						{
							type = "array",
							description = "Danh sach cac o san can dung hang loat [{min_x, min_y, max_x, max_y, points, thickness_mm, height_offset_mm, mark}]",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["min_x"] = new
									{
										type = "number",
										description = "Toa do X min (mm)"
									},
									["min_y"] = new
									{
										type = "number",
										description = "Toa do Y min (mm)"
									},
									["max_x"] = new
									{
										type = "number",
										description = "Toa do X max (mm)"
									},
									["max_y"] = new
									{
										type = "number",
										description = "Toa do Y max (mm)"
									},
									["thickness_mm"] = new
									{
										type = "number",
										description = "Chieu day san Hs (mm), vi du: 100"
									},
									["height_offset_mm"] = new
									{
										type = "number",
										description = "Cao do ha san FL (mm), vi du: -100, -50, -200"
									},
									["mark"] = new
									{
										type = "string",
										description = "Ky hieu o san, vi du: 'S1', 'S2'"
									},
									["points"] = new
									{
										type = "array",
										items = new
										{
											type = "object",
											properties = new Dictionary<string, object>
											{
												["x"] = new
												{
													type = "number"
												},
												["y"] = new
												{
													type = "number"
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_shaft_opening",
				description = "Tao lo mo thong tang (Shaft Opening) xuyen qua cac tang cho hop ky thuat, thang may, gieng troi.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["points"] = new
						{
							type = "array",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["x"] = new
									{
										type = "number"
									},
									["y"] = new
									{
										type = "number"
									}
								}
							},
							description = "Danh sach cac diem dinh lo mo (don vi mm)"
						},
						["base_level_name"] = new
						{
							type = "string",
							description = "Ten Level day cua lo mo"
						},
						["top_level_name"] = new
						{
							type = "string",
							description = "Ten Level dinh cua lo mo"
						}
					},
					required = new string[1] { "points" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_auto_dim_elements",
				description = "Tu dong ghi kich thuoc (Auto Dim) lien tuc va tong the cho Cot ket cau (Columns), Mong (Structural Foundations), hoac Luoi truc (Grids) trong Active View theo phuong X, Y hoac ca hai phuong. Dung khi nguoi dung bao: 'dim toan bo cot', 'dim tat ca mong', 'dim luoi truc mat bang'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["category"] = new
						{
							type = "string",
							description = "Chung loai can dim: 'Columns' (Cot), 'Structural Foundations' (Mong), 'Grids' (Luoi truc). Mac dinh: 'Columns'."
						},
						["direction"] = new
						{
							type = "string",
							description = "Huong duong dim: 'Both' (ca 2 phuong X va Y), 'X' (ngang), 'Y' (doc). Mac dinh: 'Both'."
						},
						["offset_mm"] = new
						{
							type = "number",
							description = "Khoang cach tu doi tuong den duong dim (mm), mac dinh: 1500"
						},
						["scope"] = new
						{
							type = "string",
							description = "Pham vi: 'active_view' (cac doi tuong trong view hien tai) hoac 'selected' (cac doi tuong dang chon). Mac dinh: 'active_view'."
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_split_dimension",
				description = "Tach chuoi Dim (Dimension) thanh nhieu doan con theo phan tu duoc chon. Dung khi muon tach duong dim tong thanh cac doan chi tiet.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["dimension_id"] = new
						{
							type = "integer",
							description = "ElementId cua chuoi Dim can tach"
						},
						["target_element_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Danh sach ElementId cua cac phan tu can tach dim qua"
						}
					},
					required = new string[1] { "dimension_id" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_detail_beam_rebar",
				description = "Bo tri thep dam tren Tool Ve Thep Dam V1 chinh thong (alias nhanh sang revit_beam_v1_quick_layout). Uu tien dung bo 6 tool revit_beam_v1_* ben duoi de dieu khien day du 4 Tab cua Tool V1.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["top_bars"] = new
						{
							type = "string",
							description = "Thep chu tren (1..3 lop), vi du: '2T16', '3D20+2D18'."
						},
						["bot_bars"] = new
						{
							type = "string",
							description = "Thep chu duoi (1..3 lop), vi du: '2T16', '3D20+2D18'."
						},
						["top_add_bars"] = new
						{
							type = "string",
							description = "Thep gia cuong goi tren, vi du: '2T16', '3D20'."
						},
						["bot_add_bars"] = new
						{
							type = "string",
							description = "Thep gia cuong bung duoi, vi du: '2T16', '2D18'."
						},
						["stirrup_spec"] = new
						{
							type = "string",
							description = "Quy cach thep dai, vi du: 'D8a100/200', 'D6a100/200'."
						},
						["cover_mm"] = new
						{
							type = "number",
							description = "Lop be tong bao ve (mm), mac dinh: 25"
						},
						["beam_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach Mark dam, vi du ['D2-8']"
						},
						["beam_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Danh sach ElementId cua dam."
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_beam_v1_inspect",
				description = "Module 1 (Tool Ve Thep Dam V1): Mo hoac ket noi cua so 'HT Structural - Bo tri Thep Dam Chi Tiet' (V1), kiem tra chi tiet nhip (Ln, bxh), goi do (Cot/Vach/Dam G1..Gn), dam phu (DP), che do MCD+MCN/Chi MCN va bo thep hien tai.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["scope"] = new
						{
							type = "string",
							description = "'selected' (mac dinh), 'level', 'active_view', 'all'"
						},
						["beam_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Danh sach ElementId dam (tuy chon)"
						},
						["beam_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach Mark dam, vi du ['D2-8']"
						},
						["level_name"] = new
						{
							type = "string",
							description = "Ten tang, vi du 'T2'"
						},
						["select_mark"] = new
						{
							type = "string",
							description = "Chon ngay dam co Mark nay tren cua so V1"
						},
						["tab_index"] = new
						{
							type = "integer",
							description = "0=Mat Bang, 1=Chi Tiet 3D/Mat Dung, 2=Shop Drawing, 3=Thong Ke"
						},
						["capture_preview"] = new
						{
							type = "boolean",
							description = "Chup anh PNG giao dien V1 gui vao Chat, mac dinh false"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_beam_v1_modify_supports",
				description = "Module 2 (Tool Ve Thep Dam V1): Dieu khien Tab 1 & ket cau goi/nhip: chuyen goi dam thanh Dam Phu (DP) de thep chay suot + dai treo, chuyen DP ve Goi, chuyen Goi Ao, xoa goi gop nhip, tach chuoi dam dong truc tai nhip N, hoac dat che do MCD+MCN / Chi MCN / AutoClassify.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["action"] = new
						{
							type = "string",
							description = "'convert_to_dp', 'convert_dp_to_support', 'convert_to_virtual_support', 'delete_support', 'restore_original_spans', 'split_collinear_group', 'set_detail_mode'"
						},
						["beam_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Mark dam muc tieu, vi du ['D2-2']"
						},
						["beam_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["level_name"] = new
						{
							type = "string"
						},
						["apply_all_in_level"] = new
						{
							type = "boolean",
							description = "Ap dung cho tat ca dam trong tang"
						},
						["support_indices"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Chi so Goi (1-based: 2=G2, 3=G3...)"
						},
						["all_beam_supports"] = new
						{
							type = "boolean",
							description = "Tu dong chuyen toan bo goi la Dam giao nhau thanh Dam phu DP"
						},
						["dp_indices"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Chi so DP (1-based: 1=DP1...)"
						},
						["split_at_span"] = new
						{
							type = "integer",
							description = "Nhip can tach (1-based >= 2) khi action='split_collinear_group'"
						},
						["detail_mode"] = new
						{
							type = "string",
							description = "'McdAndMcn', 'McnOnly', 'None', hoac 'AutoClassify'"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					},
					required = new string[1] { "action" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_beam_v1_quick_layout",
				description = "Module 3 (Tool Ve Thep Dam V1): Bo tri thep nhanh da lop (L1/L2/L3) chuan Tool Dam V1 cho 1 dam, nhieu dam, ca tang hoac toan du an — ho tro tach rieng cau hinh DAM CHINH (top_bars, bot_bars, top_add_bars, bot_add_bars, top_add_layer, bot_add_layer, stirrups) va DAM PHU (secondary_top_bars, secondary_bot_bars, secondary_top_add_bars, secondary_bot_add_bars, secondary_top_add_layer, secondary_bot_add_layer, secondary_stirrups), chon lop 1/2/3 cho thep gia cuong goi/nhip (vi du top_add_layer=2, bot_add_layer=2 hoac 'L2:2D18'), kieu rai cot MCN (BunchedSides/EvenColumns/CustomPick), dai cau tao MCN, thep gia SideBar, dai treo + vai bo DP + tao ngay thep 3D Revit + chup anh Canvas.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["apply_scope"] = new
						{
							type = "string",
							description = "'selected_or_current' (mac dinh), 'level' (ca tang), 'primary_beams' (chi Dam chinh goi Cot/Vach), 'secondary_beams' (chi Dam phu 100% goi Dam), 'all', 'mcd_mcn_only', 'mcn_only'"
						},
						["beam_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach Mark dam, vi du ['Dm-5'] hoac ['D2-8']"
						},
						["beam_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["level_name"] = new
						{
							type = "string",
							description = "Ten tang, vi du 'T2', 'T3', 'T1', 'MÁI'"
						},
						["top_bars"] = new
						{
							type = "string",
							description = "Thep chu tren (Dam chinh hoac chung, 1..3 lop cach nhau '+'), vi du '2D18', '3D20+2D18', 'L1:3D20+L2:2D18'"
						},
						["bot_bars"] = new
						{
							type = "string",
							description = "Thep chu duoi (Dam chinh hoac chung, 1..3 lop), vi du '2D18', '3D20+2D18'"
						},
						["top_add_bars"] = new
						{
							type = "string",
							description = "Thep gia cuong goi tren (Dam chinh), vi du '2D18', 'L2:2D18', '3D20+2D18', hoac 'none'"
						},
						["bot_add_bars"] = new
						{
							type = "string",
							description = "Thep gia cuong bung duoi (Dam chinh), vi du '2D18', 'L2:2D18', '2D18+2D16', hoac 'none'"
						},
						["top_add_layer"] = new
						{
							type = "integer",
							description = "Lop dat thep gia cuong goi tren: 1 (Lop 1 nam cung hang thep chu), 2 (Lop 2 nam hang duoi thep chu tren), hoac 3 (Lop 3). Mac dinh 1"
						},
						["bot_add_layer"] = new
						{
							type = "integer",
							description = "Lop dat thep gia cuong bung nhip duoi: 1 (Lop 1 nam cung hang thep chu), 2 (Lop 2 nam hang tren thep chu duoi), hoac 3 (Lop 3). Mac dinh 1"
						},
						["stirrups"] = new
						{
							type = "string",
							description = "Thep dai chinh (Dam chinh), vi du 'D6a100/200', 'D8a100/200'"
						},
						["secondary_top_bars"] = new
						{
							type = "string",
							description = "Thep chu tren cho DAM PHU (100% goi Dam) khi rai ca tang, vi du '2D16'"
						},
						["secondary_bot_bars"] = new
						{
							type = "string",
							description = "Thep chu duoi cho DAM PHU khi rai ca tang, vi du '2D16'"
						},
						["secondary_top_add_bars"] = new
						{
							type = "string",
							description = "Thep gia cuong goi cho DAM PHU (mac dinh 'none' neu khong gia cuong)"
						},
						["secondary_bot_add_bars"] = new
						{
							type = "string",
							description = "Thep gia cuong nhip cho DAM PHU (mac dinh 'none' neu khong gia cuong)"
						},
						["secondary_top_add_layer"] = new
						{
							type = "integer",
							description = "Lop dat thep gia cuong goi cho DAM PHU (1, 2 hoac 3)"
						},
						["secondary_bot_add_layer"] = new
						{
							type = "integer",
							description = "Lop dat thep gia cuong nhip cho DAM PHU (1, 2 hoac 3)"
						},
						["secondary_stirrups"] = new
						{
							type = "string",
							description = "Thep dai cho DAM PHU khi rai ca tang, vi du 'D6a150', 'D8a150'"
						},
						["top_layer2_mode"] = new
						{
							type = "string",
							description = "'BunchedSides' (2 ben), 'EvenColumns' (Chia deu), 'CustomPick'"
						},
						["bot_layer2_mode"] = new
						{
							type = "string",
							description = "'BunchedSides', 'EvenColumns', 'CustomPick'"
						},
						["top_layer2_custom_cols"] = new
						{
							type = "string",
							description = "Chi so cot 1-based cho thanh Lop 2/3 tren khi CustomPick, vi du '1,4'"
						},
						["bot_layer2_custom_cols"] = new
						{
							type = "string",
							description = "Chi so cot 1-based cho thanh Lop 2/3 duoi khi CustomPick, vi du '1,4'"
						},
						["support_divisor"] = new
						{
							type = "number",
							description = "He so vuon thep gia cuong goi Ln/n (mac dinh 4)"
						},
						["midspan_divisor"] = new
						{
							type = "number",
							description = "He so cat thep gia cuong nhip Ln/n (mac dinh 6)"
						},
						["min_span_for_add_mm"] = new
						{
							type = "number",
							description = "Chieu dai nhip toi thieu (mm) de bo tri thep gia cuong (nhip < gia tri nay se tu dong khong bo tri gia cuong, vi du 2000)"
						},
						["limit_add_rebar_span_mm"] = new
						{
							type = "number",
							description = "Chi dat thep gia cuong khi nhip >= gia tri nay (mm), vi du 2000"
						},
						["auto_section_stirrup"] = new
						{
							type = "string",
							description = "'none', 'auto_c' (Dai C MCN), 'auto_closed' (Dai long kin MCN)"
						},
						["vertical_stirrup_indices"] = new
						{
							type = "string",
							description = "Chi so cot dai phu MCN (1-based), vi du '2,3' (Dai C) hoac '2-3' (Dai long kin)"
						},
						["horizontal_stirrup_indices"] = new
						{
							type = "string",
							description = "Chi so hang dai ngang cau tao MCN (1-based), vi du '1' hoac '1,2'"
						},
						["horizontal_stirrup_dia"] = new
						{
							type = "string",
							description = "Duong kinh dai ngang MCN, vi du 'D8'"
						},
						["horizontal_stirrup_spacing_mm"] = new
						{
							type = "number",
							description = "Buoc dai ngang MCN (mm), mac dinh 300"
						},
						["sidebar_layers"] = new
						{
							type = "integer",
							description = "So lop thep gia ben hong (0..5)"
						},
						["sidebar_dia"] = new
						{
							type = "string",
							description = "Duong kinh thep gia, vi du 'D12'"
						},
						["sidebar_min_height_mm"] = new
						{
							type = "number",
							description = "Chieu cao dam toi thieu dat thep gia (mm), mac dinh 450"
						},
						["cover_mm"] = new
						{
							type = "number",
							description = "Lop bao ve (mm), mac dinh 25"
						},
						["convert_beam_supports_to_dp"] = new
						{
							type = "boolean",
							description = "Tu dong chuyen goi dam giao nhau thanh Dam phu DP truoc khi rai thep"
						},
						["enable_hanger_stirrups"] = new
						{
							type = "boolean",
							description = "Bat/tat dai treo tai Dam phu DP"
						},
						["enable_diagonal_bars"] = new
						{
							type = "boolean",
							description = "Bat/tat thep vai bo nghiêng tai Dam phu DP"
						},
						["create_3d_rebar"] = new
						{
							type = "boolean",
							description = "Tao ngay thep 3D Revit (mac dinh true)"
						},
						["capture_preview"] = new
						{
							type = "boolean",
							description = "Chup anh PNG Canvas V1 gui vao Chat (mac dinh true)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_beam_v1_detail_spans",
				description = "Module 4 (Tool Ve Thep Dam V1 - Tab 2 Chi Tiet Sau & Chinh Sua Van Nang): Chinh sua moi thuoc tinh cot thep cua 1 dam, nhieu dam hoac ca tang — bao gom chuyen nhanh Lop thep (L1/L2/L3) cho thep gia cuong goi/nhip (top_add_layer=2, bot_add_layer=2) hoac Them/Sua/Xoa bat ky thanh RebarSetModel nao qua rebar_ops[], kieu phan bo cot MCN (BunchedSides/EvenColumns/CustomPick + custom_cols + section_index), tinh chinh rieng TUNG GOI (G1..Gn), TUNG NHIP (N1..Nn), neo thu cong, Dai cau tao MCN (Auto Dai C / Auto Long kin / Dai ngang / DefinedPairs) va Thep gia SideBar.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["apply_scope"] = new
						{
							type = "string",
							description = "'selected_or_current' (mac dinh), 'level', 'primary_beams', 'secondary_beams', 'all'"
						},
						["beam_mark"] = new
						{
							type = "string",
							description = "Mark dam can tinh chinh, vi du 'Dm-5' hoac 'D2-8'"
						},
						["beam_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach nhieu Mark dam can chinh sua"
						},
						["beam_id"] = new
						{
							type = "integer"
						},
						["level_name"] = new
						{
							type = "string",
							description = "Ten tang, vi du 'T2', 'T3', 'MÁI'"
						},
						["clear_existing_add_bars"] = new
						{
							type = "boolean"
						},
						["min_span_for_add_mm"] = new
						{
							type = "number",
							description = "Chieu dai nhip toi thieu (mm) de giu/bo tri thep gia cuong (cac nhip < gia tri nay se tu dong xoa/bo qua thep gia cuong, vi du 2000)"
						},
						["top_add_layer"] = new
						{
							type = "integer",
							description = "Chuyen tat ca thep gia cuong goi tren (TopAdd) hien co sang Lop nay (1, 2 hoac 3)"
						},
						["bot_add_layer"] = new
						{
							type = "integer",
							description = "Chuyen tat ca thep gia cuong nhip duoi (BottomAdd) hien co sang Lop nay (1, 2 hoac 3)"
						},
						["top_layer2_mode"] = new
						{
							type = "string",
							description = "'BunchedSides', 'EvenColumns', 'CustomPick'"
						},
						["bot_layer2_mode"] = new
						{
							type = "string",
							description = "'BunchedSides', 'EvenColumns', 'CustomPick'"
						},
						["top_layer2_custom_cols"] = new
						{
							type = "string",
							description = "Chi so cot 1-based cho thanh Lop 2/3 tren khi CustomPick, vi du '1,4'"
						},
						["bot_layer2_custom_cols"] = new
						{
							type = "string",
							description = "Chi so cot 1-based cho thanh Lop 2/3 duoi khi CustomPick, vi du '1,4'"
						},
						["rebar_ops"] = new
						{
							type = "array",
							description = "Cong cu van nang (Universal CRUD) de Them ('add') / Sua ('update') / Xoa ('delete') bat ky thanh thep nao theo rebar_index, type ('TopMain','BottomMain','TopAdd','BottomAdd','Stirrup','SideBar'), from_layer, support_index, span_index",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["op"] = new
									{
										type = "string",
										description = "'update' (mac dinh), 'add', 'delete'"
									},
									["rebar_index"] = new
									{
										type = "integer",
										description = "Chi so 0-based tu rebar_sets"
									},
									["rebar_number"] = new
									{
										type = "integer",
										description = "Chi so 1-based (1..N)"
									},
									["type"] = new
									{
										type = "string",
										description = "'TopMain', 'BottomMain', 'TopAdd', 'BottomAdd', 'Stirrup', 'SideBar'"
									},
									["from_layer"] = new
									{
										type = "integer",
										description = "Loc thanh dang o lop nay (1, 2, 3)"
									},
									["layer_index"] = new
									{
										type = "integer",
										description = "Lop thep moi can dat (1, 2 hoac 3)"
									},
									["quantity"] = new
									{
										type = "integer"
									},
									["diameter"] = new
									{
										type = "string",
										description = "Vi du 'D18'"
									},
									["spec"] = new
									{
										type = "string",
										description = "Vi du '2D18' hoac 'L2:2D18'"
									},
									["placement_mode"] = new
									{
										type = "string",
										description = "'BySupport' hoac 'BySpan'"
									},
									["support_index"] = new
									{
										type = "integer",
										description = "Goi (1-based: 1=G1...)"
									},
									["start_support"] = new
									{
										type = "integer"
									},
									["end_support"] = new
									{
										type = "integer"
									},
									["span_index"] = new
									{
										type = "integer",
										description = "Nhip bat dau (1-based: 1=N1...)"
									},
									["end_span_index"] = new
									{
										type = "integer"
									},
									["layer2_mode"] = new
									{
										type = "string",
										description = "'BunchedSides', 'EvenColumns', 'CustomPick'"
									},
									["custom_cols"] = new
									{
										type = "string",
										description = "Vi tri cot 1-based tren MCN, vi du '1,4'"
									},
									["section_index"] = new
									{
										type = "string",
										description = "Vi tri cot 0-based tren MCN, vi du '0,1,2'"
									},
									["is_auto_anchor"] = new
									{
										type = "boolean"
									},
									["anchor_left_mm"] = new
									{
										type = "number"
									},
									["anchor_right_mm"] = new
									{
										type = "number"
									},
									["hook_left_mm"] = new
									{
										type = "number"
									},
									["hook_right_mm"] = new
									{
										type = "number"
									},
									["spacing_support_mm"] = new
									{
										type = "number"
									},
									["spacing_center_mm"] = new
									{
										type = "number"
									},
									["stirrup_dist"] = new
									{
										type = "string",
										description = "'Files3Zone', 'Uniform', 'TwoZone', 'ThreeZone', 'LapZone'"
									},
									["split_side"] = new
									{
										type = "string",
										description = "'None', 'Left', 'Right'"
									}
								}
							}
						},
						["main_bars"] = new
						{
							type = "array",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["position"] = new
									{
										type = "string"
									},
									["spec"] = new
									{
										type = "string"
									},
									["layer"] = new
									{
										type = "integer"
									},
									["start_support"] = new
									{
										type = "integer"
									},
									["end_support"] = new
									{
										type = "integer"
									},
									["layer2_mode"] = new
									{
										type = "string"
									},
									["custom_cols"] = new
									{
										type = "string"
									},
									["section_index"] = new
									{
										type = "string"
									},
									["anchor_left_mm"] = new
									{
										type = "number"
									},
									["hook_left_mm"] = new
									{
										type = "number"
									},
									["anchor_right_mm"] = new
									{
										type = "number"
									},
									["hook_right_mm"] = new
									{
										type = "number"
									}
								}
							}
						},
						["support_top_adds"] = new
						{
							type = "array",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["support_index"] = new
									{
										type = "integer"
									},
									["spec"] = new
									{
										type = "string"
									},
									["layer"] = new
									{
										type = "integer",
										description = "Lop thep (1, 2 hoac 3)"
									},
									["layer2_mode"] = new
									{
										type = "string"
									},
									["custom_cols"] = new
									{
										type = "string"
									},
									["section_index"] = new
									{
										type = "string"
									},
									["extend_left_mm"] = new
									{
										type = "number"
									},
									["extend_right_mm"] = new
									{
										type = "number"
									},
									["hook_left_mm"] = new
									{
										type = "number"
									},
									["hook_right_mm"] = new
									{
										type = "number"
									}
								}
							}
						},
						["span_bottom_adds"] = new
						{
							type = "array",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["span_index"] = new
									{
										type = "integer"
									},
									["end_span_index"] = new
									{
										type = "integer"
									},
									["spec"] = new
									{
										type = "string"
									},
									["layer"] = new
									{
										type = "integer",
										description = "Lop thep (1, 2 hoac 3)"
									},
									["layer2_mode"] = new
									{
										type = "string"
									},
									["custom_cols"] = new
									{
										type = "string"
									},
									["section_index"] = new
									{
										type = "string"
									},
									["half_length_mm"] = new
									{
										type = "number"
									},
									["hook_left_mm"] = new
									{
										type = "number"
									},
									["hook_right_mm"] = new
									{
										type = "number"
									}
								}
							}
						},
						["span_stirrups"] = new
						{
							type = "array",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["span_index"] = new
									{
										type = "integer"
									},
									["spec"] = new
									{
										type = "string"
									},
									["stirrup_dist"] = new
									{
										type = "string"
									}
								}
							}
						},
						["section_stirrup"] = new
						{
							type = "object",
							properties = new Dictionary<string, object>
							{
								["mode"] = new
								{
									type = "string",
									description = "'auto_c', 'auto_closed', 'custom', 'clear'"
								},
								["span_index"] = new
								{
									type = "integer"
								},
								["vertical_indices"] = new
								{
									type = "string"
								},
								["horizontal_indices"] = new
								{
									type = "string"
								},
								["defined_pairs"] = new
								{
									type = "string"
								},
								["dia"] = new
								{
									type = "string"
								},
								["h_dia"] = new
								{
									type = "string"
								},
								["h_spacing_mm"] = new
								{
									type = "number"
								},
								["sync_all_spans"] = new
								{
									type = "boolean"
								}
							}
						},
						["sidebars"] = new
						{
							type = "object",
							properties = new Dictionary<string, object>
							{
								["layers"] = new
								{
									type = "integer"
								},
								["dia_mm"] = new
								{
									type = "integer"
								},
								["min_height_mm"] = new
								{
									type = "number"
								},
								["continuous"] = new
								{
									type = "boolean"
								},
								["anchor_mm"] = new
								{
									type = "number"
								},
								["tie_dia"] = new
								{
									type = "string"
								},
								["tie_spacing_mm"] = new
								{
									type = "number"
								}
							}
						},
						["create_3d_rebar"] = new
						{
							type = "boolean",
							description = "Mac dinh true"
						},
						["capture_preview"] = new
						{
							type = "boolean",
							description = "Mac dinh true"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_beam_v1_config_and_preview",
				description = "Module 5 (Tool Ve Thep Dam V1): Chinh 100% Cai Dat Chung & Ma Tran Neo 12 O (Cover, LayerSpacing, he so neo Top/Bottom 40d/25d, be ke thep duoi, he so cat gia cuong goi Ln/4 & nhip Ln/6, buoc dai & vung goi, dai treo DP & thep vai bo Fx, gom nhom Rebar, Preset TCVN hoac anchor_matrix 12 o), nap cau hinh .htrebar/.beamcfg, doi Tab (floor_plan, elevation_3d, section, shop_drawing, schedule) va chup anh PNG Canvas.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["select_mark"] = new
						{
							type = "string"
						},
						["level_name"] = new
						{
							type = "string"
						},
						["tab"] = new
						{
							type = "string",
							description = "'floor_plan', 'elevation_3d', 'section', 'shop_drawing', 'schedule', 'window'"
						},
						["section_span_index"] = new
						{
							type = "integer"
						},
						["cover_mm"] = new
						{
							type = "number"
						},
						["layer_spacing_mm"] = new
						{
							type = "number"
						},
						["top_anchor_mult"] = new
						{
							type = "number"
						},
						["bot_anchor_mult"] = new
						{
							type = "number"
						},
						["min_bend_length_mm"] = new
						{
							type = "number"
						},
						["bottom_bend_length_mm"] = new
						{
							type = "number"
						},
						["top_add_edge_offset_mm"] = new
						{
							type = "number"
						},
						["support_divisor"] = new
						{
							type = "number"
						},
						["midspan_divisor"] = new
						{
							type = "number"
						},
						["extend_top_add_at_consol"] = new
						{
							type = "boolean"
						},
						["anchor_at_beam_height"] = new
						{
							type = "boolean"
						},
						["force_bottom_hook"] = new
						{
							type = "boolean"
						},
						["stirrup_offset_mm"] = new
						{
							type = "number"
						},
						["support_zone_divisor"] = new
						{
							type = "number"
						},
						["support_rounding_mm"] = new
						{
							type = "number"
						},
						["enable_hanger_stirrups"] = new
						{
							type = "boolean"
						},
						["hanger_count"] = new
						{
							type = "integer"
						},
						["hanger_spacing_mm"] = new
						{
							type = "number"
						},
						["hanger_offset_mm"] = new
						{
							type = "number"
						},
						["enable_diagonal_bars"] = new
						{
							type = "boolean"
						},
						["diagonal_angle_deg"] = new
						{
							type = "number"
						},
						["diagonal_bot_mult"] = new
						{
							type = "number"
						},
						["diagonal_top_mult"] = new
						{
							type = "number"
						},
						["group_rebar"] = new
						{
							type = "boolean"
						},
						["group_rebar_prefix"] = new
						{
							type = "string"
						},
						["group_rebar_pattern"] = new
						{
							type = "string"
						},
						["anchor_preset"] = new
						{
							type = "string",
							description = "'TCVN_Seismic' hoac 'Wall_Straight_40d'"
						},
						["anchor_matrix"] = new
						{
							type = "object",
							description = "Ma tran neo 12 o (Gia tri moi o: 'Straight', 'Hook', hoac 'Extend')",
							properties = new Dictionary<string, object>
							{
								["top_col"] = new
								{
									type = "string"
								},
								["bot_col"] = new
								{
									type = "string"
								},
								["add_col"] = new
								{
									type = "string"
								},
								["top_wall"] = new
								{
									type = "string"
								},
								["bot_wall"] = new
								{
									type = "string"
								},
								["add_wall"] = new
								{
									type = "string"
								},
								["top_beam"] = new
								{
									type = "string"
								},
								["bot_beam"] = new
								{
									type = "string"
								},
								["add_beam"] = new
								{
									type = "string"
								},
								["top_found"] = new
								{
									type = "string"
								},
								["bot_found"] = new
								{
									type = "string"
								},
								["add_found"] = new
								{
									type = "string"
								}
							}
						},
						["apply_settings_to_all_groups"] = new
						{
							type = "boolean"
						},
						["create_3d_rebar"] = new
						{
							type = "boolean"
						},
						["config_folder_path"] = new
						{
							type = "string"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_beam_v1_generate_and_export",
				description = "Module 6 (Tool Ve Thep Dam V1): Thuc thi dau ra cua Tool Dam V1: 'create_3d_rebar' (Tao thep 3D Revit), 'export_drafting_sheet' (Xuat ban ve Shop 2D + Bang thong ke sang Drafting View & dan Sheet Revit), 'create_revit_mcd_mcn' (Tao Section MCD+MCN kem Auto Dim/Tag), 'export_autocad_dwg' (Xuat ban ve AutoCAD Iso_HT.dwg), 'export_excel_schedule' (Xuat Excel .xlsx thong ke thep dam vao Chat).",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["mode"] = new
						{
							type = "string",
							description = "'create_3d_rebar', 'export_drafting_sheet', 'create_revit_mcd_mcn', 'export_autocad_dwg', 'export_excel_schedule'"
						},
						["apply_scope"] = new
						{
							type = "string",
							description = "'selected_or_current', 'checked_shop', 'level', 'all'"
						},
						["beam_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["beam_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["level_name"] = new
						{
							type = "string"
						},
						["sheet_scale"] = new
						{
							type = "string"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					},
					required = new string[1] { "mode" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_detail_column_rebar",
				description = "Bo tri thep cot tren Tool Ve Thep Cot V1 chinh thong (alias nhanh sang revit_column_v1_quick_layout). Uu tien dung bo 6 tool revit_column_v1_* ben duoi (dac biet revit_column_v1_inspect va revit_column_v1_quick_layout voi column_configs[]) de suy luan da nhom tiet dien va dieu khien day du Ve Thep Cot & Ban ve Shop 2D.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["apply_scope"] = new
						{
							type = "string",
							description = "'selected_or_current', 'same_section', 'by_section', 'level', 'all'"
						},
						["apply_to_all"] = new
						{
							type = "boolean",
							description = "True = Ap dung cho tat ca cac nhom cot trong mo hinh"
						},
						["target_section"] = new
						{
							type = "string",
							description = "Loc nhom cot theo kich thuoc tiet dien (mm), vi du '200x300', '200x400'"
						},
						["main_bar_spec"] = new
						{
							type = "string",
							description = "Quy cach thep chu cot, vi du: '6D16', '8D18', '4D20+4D16'."
						},
						["prefer_axis"] = new
						{
							type = "string",
							description = "'long_side' (mac dinh: uu tien dat nhieu thanh hon tren canh dai max(B,H)), 'short_side' (uu tien canh ngan min(B,H)), hoac 'exact_bh'"
						},
						["corner_bars"] = new
						{
							type = "string",
							description = "Thep 4 goc, vi du '4D20'"
						},
						["side_bars"] = new
						{
							type = "string",
							description = "Thep giua canh, vi du '4D16'"
						},
						["stirrup_spec"] = new
						{
							type = "string",
							description = "Quy cach thep dai cot, vi du: 'D8a100/200', 'D8a150'."
						},
						["cover_mm"] = new
						{
							type = "number",
							description = "Lop be tong bao ve (mm), mac dinh: 30"
						},
						["column_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach Mark cot, vi du ['C1', 'C2']"
						},
						["column_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Danh sach ElementId cua cac cot can bo tri thep."
						},
						["draw_representative_only"] = new
						{
							type = "boolean",
							description = "Tuy chon: True = Chi ve thep 3D cho 1 cot dai dien moi nhom; False = Ve thep 3D cho tat ca cac cot. Bo qua (khong truyen) de giu nguyen tuy chon tren cua so UI."
						},
						["create_3d_rebar"] = new
						{
							type = "boolean",
							description = "Tao thep 3D Revit (mac dinh true)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_column_v1_inspect",
				description = "Module 1 (Tool Ve Thep Cot V1): Mo hoac ket noi cua so 'HT Structural - Bo tri Thep Cot' (ColumnDetailingWindow), quet toan bo he cot trong du an (bao gom ca cot chua danh Mark), kich thuoc tiet dien B x H theo tung tang (Stories), nut giao dam-san (LevelBoundaries), cau hinh thep hien tai va ham luong mu% TCVN 5574:2018. LUON goi dau tien voi scope='all' va reload_model=true khi Ky su yeu cau khao sat hoac bo tri thep he cot.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["scope"] = new
						{
							type = "string",
							description = "'all' (khuyen nghi de doc day du toan bo nhom cot du an), 'selected', 'by_level' (alias 'level'), 'by_mark', 'active_view'"
						},
						["reload_model"] = new
						{
							type = "boolean",
							description = "True = Quet lai toan bo cot tu Revit Document hien tai (bat buoc bat true khi scope='all' de tranh dinh cache 1 cot dang chon cu)"
						},
						["column_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Danh sach ElementId cot (tuy chon)"
						},
						["column_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach Mark cot, vi du ['C1', 'C2']"
						},
						["level_name"] = new
						{
							type = "string",
							description = "Ten tang khi loc theo tang, vi du 'T1', 'T2'"
						},
						["select_mark"] = new
						{
							type = "string",
							description = "Chon ngay cot co Mark nay tren cua so V1"
						},
						["mode"] = new
						{
							type = "string",
							description = "'General', 'Detail', 'Shop', 'Summary'"
						},
						["tab_index"] = new
						{
							type = "integer",
							description = "Chuyen Tab tren cua so V1: 0 = Thong so chung, 1 = Chi tiet tung tang, 2 = Ban ve Shop 2D"
						},
						["open_window"] = new
						{
							type = "boolean",
							description = "Mo hien thi cua so Tool Cot V1 (mac dinh true)"
						},
						["capture_preview"] = new
						{
							type = "boolean",
							description = "Chup anh PNG giao dien Cot V1 gui vao Chat, mac dinh false"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_column_v1_modify_boundaries",
				description = "Module 2 (Tool Ve Thep Cot V1): Dieu khien 3 tuy chon xu ly nut giao dam-san (LevelBoundaries) tren cot: 'is_ignored' (Bo qua san gop nhip tang), 'is_direct_rebar' (Di thang thep khong nhan co chai), 'is_no_stagger' (Khong noi so le tai tang), hoac 'reset_all' (Khoi phuc tat ca tang).",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["apply_scope"] = new
						{
							type = "string",
							description = "'selected_or_current' (mac dinh), 'same_section', 'by_section', 'level', 'all'"
						},
						["apply_to_all"] = new
						{
							type = "boolean",
							description = "True = Ap dung cho tat ca cac nhom cot"
						},
						["target_section"] = new
						{
							type = "string",
							description = "Loc theo kich thuoc tiet dien (mm), vi du '200x300'"
						},
						["column_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach Mark cot muc tieu, vi du ['C1']"
						},
						["column_mark"] = new
						{
							type = "string",
							description = "Mark cot don le, vi du 'C1'"
						},
						["column_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["column_id"] = new
						{
							type = "integer"
						},
						["level_names"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach ten tang can dieu chinh nut san, vi du ['T2', 'T3'] hoac ['all']"
						},
						["level_name"] = new
						{
							type = "string",
							description = "Ten tang don le can dieu chinh, vi du 'T2'"
						},
						["boundary_indices"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Danh sach chi so nut san (0-based)"
						},
						["boundary_index"] = new
						{
							type = "integer",
							description = "Chi so nut san don le (0-based)"
						},
						["action"] = new
						{
							type = "string",
							description = "'ignore_floor', 'direct_rebar', 'no_stagger', hoac 'reset_all'"
						},
						["is_ignored"] = new
						{
							type = "boolean",
							description = "True = Bo qua san nay (gop nhip tang tren va duoi)"
						},
						["is_direct_rebar"] = new
						{
							type = "boolean",
							description = "True = Di thang thep qua nut san (khong nhan co chai khi giat cap)"
						},
						["is_no_stagger"] = new
						{
							type = "boolean",
							description = "True = Khong noi so le 50% tai tang nay"
						},
						["reset_all"] = new
						{
							type = "boolean",
							description = "True = Khoi phuc mac dinh tat ca nut san"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_column_v1_quick_layout",
				description = "Module 3 (Tool Ve Thep Cot V1): Bo tri thep cot toan dien cho 1 hoac NHIEU NHOM TIET DIEN CUNG LUC qua mang `column_configs[]` (alias `section_rules[]`) — ho tro uu tien canh dai/ngan (`prefer_axis: 'long_side'|'short_side'`), pha tron duong kinh goc & canh (`corner_bars` + `side_bars` hoac `4D20+4D16`), thep dai 3 vung (`s1_mm`/`s2_mm`), dai phu MCN (`auto_c` / `auto_closed`), vi tri noi chong (`Chan cot` / `Giua tang`, so le 50%, `40d`), thep cho mong Dowel, kiem toan mu% TCVN 5574:2018 va tao thep 3D Revit.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["column_configs"] = new
						{
							type = "array",
							description = "Danh sach quy cach bo tri thep cho nhieu nhom tiet dien / nhom cot / tang trong 1 lan goi (uu tien dung khi co >=2 loai tiet dien nhu 200x300, 200x400, 200x200). Alias tuong duong: section_rules.",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["target_section"] = new
									{
										type = "string",
										description = "Tiet dien muc tieu (mm), vi du '200x300', '200x400', '200x200' (tu khop ca cot xoay 90 do 300x200 khi match_rotated_section != false)"
									},
									["match_rotated_section"] = new
									{
										type = "boolean",
										description = "True (mac dinh) = khop ca cot xoay truc B va H (vd 200x300 va 300x200)"
									},
									["column_marks"] = new
									{
										type = "array",
										items = new
										{
											type = "string"
										},
										description = "Danh sach Mark cot cu the cua nhom nay (tuy chon)"
									},
									["column_ids"] = new
									{
										type = "array",
										items = new
										{
											type = "integer"
										},
										description = "Danh sach ElementId cot cu the (tuy chon)"
									},
									["story_levels"] = new
									{
										type = "array",
										items = new
										{
											type = "string"
										},
										description = "Danh sach tang ap dung quy cach nay (tuy chon, de trong = tat ca cac tang cua nhom)"
									},
									["main_bar_spec"] = new
									{
										type = "string",
										description = "Quy cach thep chu, vi du '6D16', '8D18', '4D16', '4D20+4D16'"
									},
									["prefer_axis"] = new
									{
										type = "string",
										description = "'long_side' (mac dinh: uu tien dat nhieu thanh hon doc theo canh dai max(B,H)), 'short_side' (uu tien canh ngan min(B,H)), hoac 'exact_bh' (giu nguyen nb, nh)"
									},
									["nb"] = new
									{
										type = "integer",
										description = "So thanh theo canh B (>=2, tuy chon)"
									},
									["nh"] = new
									{
										type = "integer",
										description = "So thanh theo canh H (>=2, tuy chon)"
									},
									["corner_bars"] = new
									{
										type = "string",
										description = "Thep 4 goc, vi du '4D20'"
									},
									["side_bars"] = new
									{
										type = "string",
										description = "Thep giua canh, vi du '4D16'"
									},
									["corner_dia"] = new
									{
										type = "string",
										description = "Duong kinh thep goc, vi du 'D20'"
									},
									["side_b_dia"] = new
									{
										type = "string",
										description = "Duong kinh thep canh B, vi du 'D16'"
									},
									["side_h_dia"] = new
									{
										type = "string",
										description = "Duong kinh thep canh H, vi du 'D16'"
									},
									["stirrup_spec"] = new
									{
										type = "string",
										description = "Quy cach thep dai, vi du 'D8a100/200'"
									},
									["s1_mm"] = new
									{
										type = "number",
										description = "Buoc dai vung dau/chan cot S1 (mm)"
									},
									["s2_mm"] = new
									{
										type = "number",
										description = "Buoc dai vung giua cot S2 (mm)"
									},
									["auto_section_stirrup"] = new
									{
										type = "string",
										description = "'none', 'auto_c' (Dai C), 'auto_closed' (Dai long kin)"
									},
									["structural_stirrup_dia"] = new
									{
										type = "string",
										description = "Duong kinh dai phu MCN, vi du 'D8'"
									},
									["splice_position"] = new
									{
										type = "string",
										description = "'Chan cot' hoac 'Giua tang'"
									},
									["staggered_splice"] = new
									{
										type = "boolean",
										description = "Noi chong so le 50%"
									}
								}
							}
						},
						["apply_scope"] = new
						{
							type = "string",
							description = "'all' (khuyen nghi khi dung column_configs hoac ap dung toan bo), 'by_section', 'same_section', 'level', 'selected_or_current'"
						},
						["apply_to_all"] = new
						{
							type = "boolean",
							description = "True = Ap dung cho tat ca cac nhom cot trong mo hinh"
						},
						["target_section"] = new
						{
							type = "string",
							description = "Loc theo kich thuoc tiet dien don le (mm), vi du '200x300'"
						},
						["match_rotated_section"] = new
						{
							type = "boolean",
							description = "True (mac dinh) = khop ca cot xoay 90 do"
						},
						["column_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach Mark cot, vi du ['C1', 'C2']"
						},
						["column_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["level_name"] = new
						{
							type = "string"
						},
						["story_levels"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach ten tang ap dung (tuy chon)"
						},
						["layout_source"] = new
						{
							type = "string",
							description = "'custom' (mac dinh), 'side_rules' (Ap dung bang quy tac canh), 'revit_design' (Nap tu ket qua tinh thep FEM 3D / ETABS / Shared Parameter)"
						},
						["main_bar_spec"] = new
						{
							type = "string",
							description = "Quy cach thep chu cot, vi du '6D16', '8D18', '10D22', '4D20+4D18'"
						},
						["prefer_axis"] = new
						{
							type = "string",
							description = "'long_side' (mac dinh: uu tien dat nhieu thanh hon doc theo canh dai max(B,H)), 'short_side' (uu tien canh ngan min(B,H)), hoac 'exact_bh'"
						},
						["prefer_long_side"] = new
						{
							type = "boolean",
							description = "True = Uu tien dat so thanh lon hon tren canh dai max(B,H)"
						},
						["corner_bars"] = new
						{
							type = "string",
							description = "Thep 4 goc, vi du '4D20'"
						},
						["side_bars"] = new
						{
							type = "string",
							description = "Thep giua canh, vi du '4D18'"
						},
						["nb"] = new
						{
							type = "integer",
							description = "So thanh theo canh B (>=2)"
						},
						["nh"] = new
						{
							type = "integer",
							description = "So thanh theo canh H (>=2)"
						},
						["corner_dia"] = new
						{
							type = "string",
							description = "Duong kinh thep goc, vi du 'D20'"
						},
						["side_b_dia"] = new
						{
							type = "string",
							description = "Duong kinh thep canh B, vi du 'D18'"
						},
						["side_h_dia"] = new
						{
							type = "string",
							description = "Duong kinh thep canh H, vi du 'D18'"
						},
						["stirrup_spec"] = new
						{
							type = "string",
							description = "Quy cach thep dai, vi du 'D8a100/200', 'D10a100/150'"
						},
						["stirrup_dia"] = new
						{
							type = "string",
							description = "Duong kinh dai, vi du 'D8'"
						},
						["s1_mm"] = new
						{
							type = "number",
							description = "Buoc dai vung toi han dau/chan cot S1 (mm), mac dinh 100"
						},
						["s2_mm"] = new
						{
							type = "number",
							description = "Buoc dai vung giua cot S2 (mm), mac dinh 200"
						},
						["auto_section_stirrup"] = new
						{
							type = "string",
							description = "'none', 'auto_c' (Tu dong Dai C MCN), 'auto_closed' (Tu dong Dai long kin MCN)"
						},
						["structural_stirrup_dia"] = new
						{
							type = "string",
							description = "Duong kinh dai phu MCN, vi du 'D8'"
						},
						["splice_position"] = new
						{
							type = "string",
							description = "'Chan cot' (mac dinh) hoac 'Giua tang'"
						},
						["staggered_splice"] = new
						{
							type = "boolean",
							description = "Noi chong so le 50% (mac dinh true)"
						},
						["lap_length_factor"] = new
						{
							type = "string",
							description = "He so chieu dai noi chong, vi du '40d', '35d'"
						},
						["crank_slope"] = new
						{
							type = "string",
							description = "Do doc nhan co chai, vi du '1:6'"
						},
						["top_anchor_mode"] = new
						{
							type = "string",
							description = "'BendDown' (Be neo dinh cot) hoac 'Straight' (Neo thang)"
						},
						["top_anchor_factor"] = new
						{
							type = "string",
							description = "Chieu dai be neo dinh cot, vi du '30d', '200'"
						},
						["include_dowels"] = new
						{
							type = "boolean",
							description = "Tao thep cho mong Dowel (mac dinh true)"
						},
						["dowel_type"] = new
						{
							type = "string",
							description = "'Be chan L' hoac 'Thang'"
						},
						["dowel_bend_mm"] = new
						{
							type = "number",
							description = "Chieu dai doan be chan L trong mong (mm), vi du 250"
						},
						["foundation_depth_mm"] = new
						{
							type = "number",
							description = "Chieu cao dai mong chon thep cho (mm), vi du 800"
						},
						["cover_mm"] = new
						{
							type = "number",
							description = "Lop be tong bao ve (mm), mac dinh 30"
						},
						["draw_representative_only"] = new
						{
							type = "boolean",
							description = "Tuy chon: True = Chi ve thep 3D cho cot dai dien cua moi nhom; False = Ve thep 3D cho 100% tat ca cot. Bo qua (khong truyen) de ton trong trang thai tick 'Chi ve dai dien' hien tai tren cua so Tool Cot V1."
						},
						["create_3d_rebar"] = new
						{
							type = "boolean",
							description = "Tao thep 3D Revit sau khi Ky su duyet The Ke Hoach (mac dinh true)"
						},
						["capture_preview"] = new
						{
							type = "boolean",
							description = "Chup anh PNG Canvas Cot V1 gui vao Chat (mac dinh true)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_column_v1_detail_stories",
				description = "Module 4 (Tool Ve Thep Cot V1 - Tab Chi Tiet Tung Tang): Tinh chinh chi tiet thep chu (Nb, Nh, prefer_axis, duong kinh goc/canh B/canh H, vi tri noi, so le, neo dinh), thep dai (L1/S1/S2/L2, buoc dai nut dam) va dai cau tao MCN (Dai C / Dai long kin / Cap thanh custom_pairs) cho TUNG TANG cu the cua nhom cot, hoac sao chep sang cac cot cung tiet dien.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["apply_scope"] = new
						{
							type = "string",
							description = "'selected_or_current', 'by_section', 'same_section', 'all'"
						},
						["target_section"] = new
						{
							type = "string",
							description = "Loc nhom cot theo kich thuoc tiet dien (mm), vi du '200x400'"
						},
						["column_mark"] = new
						{
							type = "string",
							description = "Mark cot can tinh chinh, vi du 'C1'"
						},
						["column_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["column_id"] = new
						{
							type = "integer"
						},
						["column_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["story_levels"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach ten tang can sua (vi du ['T1', 'T2'] hoac ['all'])"
						},
						["main_bar_spec"] = new
						{
							type = "string",
							description = "Quy cach thep chu cho cac tang nay, vi du '8D20', '4D22+4D20'"
						},
						["prefer_axis"] = new
						{
							type = "string",
							description = "'long_side', 'short_side', hoac 'exact_bh'"
						},
						["corner_bars"] = new
						{
							type = "string",
							description = "Thep 4 goc, vi du '4D20'"
						},
						["side_bars"] = new
						{
							type = "string",
							description = "Thep giua canh, vi du '4D16'"
						},
						["nb"] = new
						{
							type = "integer",
							description = "So thanh theo canh B (>=2)"
						},
						["nh"] = new
						{
							type = "integer",
							description = "So thanh theo canh H (>=2)"
						},
						["corner_dia"] = new
						{
							type = "string",
							description = "Duong kinh thep 4 goc, vi du 'D20'"
						},
						["side_b_dia"] = new
						{
							type = "string",
							description = "Duong kinh thep canh B, vi du 'D18'"
						},
						["side_h_dia"] = new
						{
							type = "string",
							description = "Duong kinh thep canh H, vi du 'D18'"
						},
						["splice_position"] = new
						{
							type = "string",
							description = "'Chan cot' hoac 'Giua tang'"
						},
						["is_staggered"] = new
						{
							type = "boolean",
							description = "Noi chong so le 50%"
						},
						["lap_factor"] = new
						{
							type = "string",
							description = "Chieu dai noi chong, vi du '40d'"
						},
						["top_anchor_mode"] = new
						{
							type = "string",
							description = "'BendDown' hoac 'Straight'"
						},
						["top_anchor_length"] = new
						{
							type = "string",
							description = "Chieu dai be neo dinh, vi du '30d'"
						},
						["stirrup_spec"] = new
						{
							type = "string",
							description = "Quy cach thep dai tang nay, vi du 'D8a100/200'"
						},
						["stirrup_dia"] = new
						{
							type = "string",
							description = "Duong kinh dai, vi du 'D8'"
						},
						["l1_mm"] = new
						{
							type = "number",
							description = "Chieu dai vung dai day chan cot L1 (mm)"
						},
						["s1_mm"] = new
						{
							type = "number",
							description = "Buoc dai vung dau/chan cot S1 (mm)"
						},
						["s2_mm"] = new
						{
							type = "number",
							description = "Buoc dai vung giua cot S2 (mm)"
						},
						["l2_mm"] = new
						{
							type = "number",
							description = "Chieu dai vung dai day dinh cot L2 (mm)"
						},
						["joint_spacing_mm"] = new
						{
							type = "number",
							description = "Buoc dai trong nut giao dam-cot (mm)"
						},
						["auto_section_stirrup"] = new
						{
							type = "string",
							description = "'none', 'clear', 'auto_c' (Tu dong Dai C), 'auto_closed' (Tu dong Dai long kin)"
						},
						["structural_stirrup_dia"] = new
						{
							type = "string",
							description = "Duong kinh dai phu MCN, vi du 'D8'"
						},
						["custom_pairs"] = new
						{
							type = "array",
							description = "Danh sach cap thanh thep chu (0-based bar1, bar2) de tao Dai C hoac Dai long kin thu cong",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["bar1"] = new
									{
										type = "integer"
									},
									["bar2"] = new
									{
										type = "integer"
									},
									["type"] = new
									{
										type = "string",
										description = "'C' hoac 'Closed'"
									},
									["dia"] = new
									{
										type = "string"
									}
								}
							}
						},
						["copy_to_same_section"] = new
						{
							type = "boolean",
							description = "Sao chep cau hinh sang tat ca cac cot khac cung tiet dien trong du an"
						},
						["copy_to_all_columns"] = new
						{
							type = "boolean",
							description = "Sao chep sang toan bo cac cot"
						},
						["draw_representative_only"] = new
						{
							type = "boolean",
							description = "Tuy chon: Bo qua de ton trong tuy chon 'Chi ve dai dien' tren cua so UI; False = ve thep 3D cho tat ca cac cot."
						},
						["create_3d_rebar"] = new
						{
							type = "boolean",
							description = "Cap nhat thep 3D Revit"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_column_v1_manage_3d_rebar",
				description = "Module 5 (Tool Ve Thep Cot V1): Quan ly Thep 3D Revit va Ho so Cau hinh JSON cua Tool Ve Thep Cot V1 — bao gom 'create_3d' (Ve/Cap nhat thep 3D cho cot dang chon, theo tiet dien hoac toan bo), 'delete_3d' (Xoa thep 3D cot trong Revit), 'save_config' (Luu cau hinh JSON), 'load_config' (Nap cau hinh JSON), 'delete_config'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["action"] = new
						{
							type = "string",
							description = "'create_3d' (mac dinh), 'delete_3d', 'save_config', 'load_config', 'delete_config'"
						},
						["apply_scope"] = new
						{
							type = "string",
							description = "'selected_or_current', 'by_section', 'same_section', 'level', 'all' (mac dinh)"
						},
						["apply_to_all"] = new
						{
							type = "boolean"
						},
						["target_section"] = new
						{
							type = "string",
							description = "Loc theo kich thuoc tiet dien (mm), vi du '200x300'"
						},
						["column_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["column_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["level_name"] = new
						{
							type = "string"
						},
						["draw_representative_only"] = new
						{
							type = "boolean",
							description = "Tuy chon: Bo qua de giu nguyen tuy chon tren cua so UI; False = ve thep 3D cho tat ca cac cot."
						},
						["config_folder_path"] = new
						{
							type = "string",
							description = "Duong dan thu muc luu/nap file cau hinh JSON (tuy chon)"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					},
					required = new string[1] { "action" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_column_v1_export_shop_drawing",
				description = "Module 6 (Tool Ve Thep Cot V1 - Tab Ban Ve Trien Khai Shop Drawing 2D): Dieu khien toan bo dau ra Ban ve 2D Thep Cot — ho tro 2 kieu trinh bay ('SingleColumnDetailed': MCD + MCN chi tiet tung cot; 'MultiColumnMatrix': Bang Ma Tran MCN Cot x Tang), 'preview_canvas' (Ve & chup anh ban ve Shop 2D gui vao Chat), 'export_autocad_dwg' (Xuat AutoCAD .dwg chuan Iso_HT.dwg), 'export_drafting_sheet' (Xuat sang Revit Drafting View & dan Sheet kem Bang Thong Ke Thep), 'create_revit_mcd_mcn' (Tao Section View MCD + MCN 3D kem Auto Dim/Tag trong Revit), va 'export_excel_schedule' (Xuat Excel .xlsx thong ke thep cot vao Chat).",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["mode"] = new
						{
							type = "string",
							description = "'preview_canvas', 'export_autocad_dwg', 'export_drafting_sheet', 'create_revit_mcd_mcn', 'export_excel_schedule'"
						},
						["apply_scope"] = new
						{
							type = "string",
							description = "'selected_or_current', 'checked_shop', 'by_section', 'level', 'all'"
						},
						["target_section"] = new
						{
							type = "string",
							description = "Loc theo kich thuoc tiet dien (mm), vi du '200x300'"
						},
						["column_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["column_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["level_name"] = new
						{
							type = "string"
						},
						["shop_layout_mode"] = new
						{
							type = "string",
							description = "'SingleColumnDetailed' (Chi tiet MCD+MCN tung cot) hoac 'MultiColumnMatrix' (Bang Ma Tran MCN Cot x Tang)"
						},
						["sheet_scale"] = new
						{
							type = "string",
							description = "Ty le ban ve Shop / Sheet, vi du '1/25', '1/50' hoac '25', '50'"
						},
						["mcd_scale"] = new
						{
							type = "string",
							description = "Ty le mat cat doc MCD, vi du '1/50' hoac '50'"
						},
						["mcn_scale"] = new
						{
							type = "string",
							description = "Ty le mat cat ngang MCN, vi du '1/25' hoac '25'"
						},
						["output_file_path"] = new
						{
							type = "string",
							description = "Duong dan file .dwg hoac .xlsx (tuy chon, neu de trong se tu dong tao va gui vao Chat)"
						},
						["capture_preview"] = new
						{
							type = "boolean",
							description = "Chup anh PNG ban ve Shop 2D gui vao Chat (mac dinh true)"
						}
					},
					required = new string[1] { "mode" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_detail_foundation_rebar",
				description = "Tu dong bo tri thep dai mong coc / mong don / mong be tren Tool Ve Thep Mong Coc V1 chinh thong (alias nhanh sang revit_foundation_v1_quick_layout). Uu tien dung bo tool kep revit_foundation_v1_* ben duoi de khao sat, tinh chinh, kiem toan TCVN, nap tu .htpile/HT-Analysis va xuat ban ve Revit 3D / AutoCAD.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["apply_scope"] = new
						{
							type = "string",
							description = "'selected_or_current', 'checked', 'all'"
						},
						["apply_to_all"] = new
						{
							type = "boolean"
						},
						["foundation_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Danh sach ElementId cua cac mong can bo tri thep."
						},
						["marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach Mark dai mong, vi du ['M1', 'M2']"
						},
						["bot_x"] = new
						{
							type = "string",
							description = "Thep lop duoi phuong X, vi du 'D16a150'"
						},
						["bot_y"] = new
						{
							type = "string",
							description = "Thep lop duoi phuong Y, vi du 'D16a150'"
						},
						["x_bars"] = new
						{
							type = "string",
							description = "Alias cua bot_x, vi du: 'D16a150', 'D14a150'."
						},
						["y_bars"] = new
						{
							type = "string",
							description = "Alias cua bot_y, vi du: 'D16a150', 'D14a150'."
						},
						["top_x"] = new
						{
							type = "string",
							description = "Thep lop tren phuong X, vi du 'D12a200' hoac 'none'"
						},
						["top_y"] = new
						{
							type = "string",
							description = "Thep lop tren phuong Y, vi du 'D12a200'"
						},
						["reinforce"] = new
						{
							type = "string",
							description = "Thep gia cuong, vi du 'D16a100'"
						},
						["auto_pile_reinforce"] = new
						{
							type = "boolean"
						},
						["side_h"] = new
						{
							type = "string",
							description = "Dai bo hong ngang, vi du '3D12'"
						},
						["side_v"] = new
						{
							type = "string",
							description = "Thep hong dung, vi du 'D12a200'"
						},
						["construction"] = new
						{
							type = "string",
							description = "Thep chan cho, vi du 'D12a1000'"
						},
						["cover"] = new
						{
							type = "number",
							description = "Lop be tong bao ve (mm), mac dinh 70"
						},
						["cover_bottom_mm"] = new
						{
							type = "number",
							description = "Lop be tong bao ve day mong (mm), mac dinh: 70"
						},
						["cover_top_mm"] = new
						{
							type = "number",
							description = "Lop be tong bao ve mat tren mong (mm), mac dinh: 50"
						},
						["cover_side_mm"] = new
						{
							type = "number",
							description = "Lop be tong bao ve thanh ben mong (mm), mac dinh: 50"
						},
						["create_3d_rebar"] = new
						{
							type = "boolean",
							description = "Tao thep 3D Revit (mac dinh true)"
						},
						["capture_preview"] = new
						{
							type = "boolean",
							description = "Chup anh PNG Canvas gui vao Chat (mac dinh true)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_foundation_v1_introspect",
				description = "Tang 2 (Tool Ve Thep Mong Coc V1 - Unconstrained): Doc Lossless JSON khong cat bot trang thai dai mong, coc, co cot, giang mong, 7 lop thep, CoreRebarSettings, bang thong ke, Reflection Schema va Catalogs Revit.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["mode"] = new
						{
							type = "string",
							description = "'state' (mac dinh), 'schema', 'catalogs', 'db_layers', 'all'"
						},
						["marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["summary_only"] = new
						{
							type = "boolean"
						},
						["open_window"] = new
						{
							type = "boolean",
							description = "Mac dinh false"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_foundation_v1_mutate",
				description = "Tang 2 (Tool Ve Thep Mong Coc V1 - Unconstrained Mutator): Bien doi bat ky thuoc tinh hoac danh sach con nao tren VM., Model., Settings., Group., Foundation., Schedule., TitleBlock. qua duong dan va predicate (0% clamp).",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["foundation_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["mutations"] = new
						{
							type = "array",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["op"] = new
									{
										type = "string",
										description = "'set', 'update', 'add', 'insert', 'remove', 'delete', 'clear', 'clone'"
									},
									["path"] = new
									{
										type = "string",
										description = "Duong dan, vi du 'Group.BottomRebarList[Direction==X].Diameter'"
									},
									["value"] = new
									{
										type = "string",
										description = "Gia tri moi (chuoi, so hoac JSON)"
									}
								}
							}
						},
						["create_3d_rebar"] = new
						{
							type = "boolean"
						},
						["save_config"] = new
						{
							type = "boolean"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					},
					required = new string[1] { "mutations" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_foundation_v1_execute",
				description = "Tang 2 (Tool Ve Thep Mong Coc V1 - Unconstrained Executor): Thuc thi cac action phi hop thoai ('open_or_rescan', 'quick_layout_unconstrained', 'auto_reinforce_pile_zones', 'smart_lap_splice', 'import_design', 'clear_rebar', 'spreadsheet_and_persistence', 'generate_3d_and_export').",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["action"] = new
						{
							type = "string",
							description = "'open_or_rescan' | 'quick_layout_unconstrained' | 'auto_reinforce_pile_zones' | 'smart_lap_splice' | 'import_design' | 'clear_rebar' | 'spreadsheet_and_persistence' | 'generate_3d_and_export'"
						},
						["marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["foundation_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["design_source"] = new
						{
							type = "string",
							description = "'htpile' hoac 'ht_analysis'"
						},
						["htpile_path"] = new
						{
							type = "string"
						},
						["create_3d_rebar"] = new
						{
							type = "boolean"
						},
						["delete_3d_revit_rebars"] = new
						{
							type = "boolean"
						},
						["open_window"] = new
						{
							type = "boolean"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					},
					required = new string[1] { "action" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_foundation_v1_inspect",
				description = "Module 1 (Tool Ve Thep Mong Coc V1): Mo hoac ket noi cua so Mong Dai Coc, doc hinh hoc dai mong, coc, co cot, giang mong, 7 lop thep va kiem toan TCVN 5574:2018.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["scope"] = new
						{
							type = "string",
							description = "'selected', 'by_mark', 'active_view', 'all'"
						},
						["apply_to_all"] = new
						{
							type = "boolean"
						},
						["foundation_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["select_mark"] = new
						{
							type = "string"
						},
						["step"] = new
						{
							type = "integer",
							description = "1=Bo tri thep, 2=Ban ve 2D, 3=Thong ke"
						},
						["capture_target"] = new
						{
							type = "string",
							description = "'plan', 'section_x', 'section_y', '3d', 'window'"
						},
						["reload_model"] = new
						{
							type = "boolean"
						},
						["open_window"] = new
						{
							type = "boolean"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_foundation_v1_modify_geometry",
				description = "Module 2 (Tool Ve Thep Mong Coc V1): Chinh lop bao ve (CoverTop/Bottom/Side), doi huong rai thep (DirectionX/Y), dao lop X/Y, be tong lot, chieu sau coc ngam va quet lai coc/co cot/giang.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["apply_scope"] = new
						{
							type = "string",
							description = "'selected_or_current', 'checked', 'all'"
						},
						["apply_to_all"] = new
						{
							type = "boolean"
						},
						["foundation_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["cover_top_mm"] = new
						{
							type = "number"
						},
						["cover_bottom_mm"] = new
						{
							type = "number"
						},
						["cover_side_mm"] = new
						{
							type = "number"
						},
						["direction_mode"] = new
						{
							type = "string",
							description = "'auto_longest' | 'edge_index' | 'global_xy' | 'angle_deg'"
						},
						["edge_index"] = new
						{
							type = "integer"
						},
						["is_perpendicular"] = new
						{
							type = "boolean"
						},
						["angle_deg"] = new
						{
							type = "number"
						},
						["is_top_swap"] = new
						{
							type = "boolean"
						},
						["is_bottom_swap"] = new
						{
							type = "boolean"
						},
						["embedment_mm"] = new
						{
							type = "number"
						},
						["rescan_context"] = new
						{
							type = "boolean"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_foundation_v1_quick_layout",
				description = "Module 3 (Tool Ve Thep Mong Coc V1): Bo tri nhanh toan bo lop thep dai mong (bot_x/y, top_x/y, gia cuong dau coc, dai hong, chan cho, lop giua, thep loi giat cap) hoac nap tu '.htpile' / 'HT-Analysis'. Mac dinh create_3d_rebar=false de xem Canvas Preview va kiem toan TCVN truoc khi ghi 3D.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["apply_scope"] = new
						{
							type = "string",
							description = "'selected_or_current', 'checked', 'all'"
						},
						["apply_to_all"] = new
						{
							type = "boolean"
						},
						["foundation_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["design_source"] = new
						{
							type = "string",
							description = "'htpile' | 'ht_analysis'"
						},
						["htpile_path"] = new
						{
							type = "string"
						},
						["bot_x"] = new
						{
							type = "string",
							description = "Vi du 'D16a150'"
						},
						["bot_y"] = new
						{
							type = "string",
							description = "Vi du 'D16a150'"
						},
						["top_x"] = new
						{
							type = "string",
							description = "Vi du 'D12a200' hoac 'none'"
						},
						["top_y"] = new
						{
							type = "string",
							description = "Vi du 'D12a200'"
						},
						["bot_bend_mm"] = new
						{
							type = "number"
						},
						["top_bend_mm"] = new
						{
							type = "number"
						},
						["cover_top_mm"] = new
						{
							type = "number"
						},
						["cover_bottom_mm"] = new
						{
							type = "number"
						},
						["cover_side_mm"] = new
						{
							type = "number"
						},
						["reinforce"] = new
						{
							type = "string"
						},
						["auto_pile_reinforce"] = new
						{
							type = "boolean"
						},
						["side_h"] = new
						{
							type = "string",
							description = "Vi du '3D12' hoac 'none'"
						},
						["side_v"] = new
						{
							type = "string"
						},
						["construction"] = new
						{
							type = "string",
							description = "Thep chan cho, vi du 'D12a1000'"
						},
						["other_construction"] = new
						{
							type = "string"
						},
						["create_3d_rebar"] = new
						{
							type = "boolean",
							description = "Mac dinh false"
						},
						["save_config"] = new
						{
							type = "boolean"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_foundation_v1_detail_layers",
				description = "Module 4 (Tool Ve Thep Mong Coc V1): Tinh chinh chi tiet tung lop thep (moc/ke trong-ngoai, phan vung vat day Wing/Deep, SpacingZ, thep cho co cot, copy tu Mark khac).",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["foundation_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["copy_from_mark"] = new
						{
							type = "string"
						},
						["target_marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["layer"] = new
						{
							type = "string",
							description = "'Top'|'Bottom'|'BottomReinforce'|'SideHorizontal'|'SideVertical'|'Construction'|'OtherConstruction'|'Core'"
						},
						["direction"] = new
						{
							type = "string",
							description = "'X'|'Y'|'All'"
						},
						["is_enabled"] = new
						{
							type = "boolean"
						},
						["diameter"] = new
						{
							type = "string"
						},
						["spacing_mm"] = new
						{
							type = "number"
						},
						["bend_enabled"] = new
						{
							type = "boolean"
						},
						["bend_length_mm"] = new
						{
							type = "number"
						},
						["bend_length_inner_mm"] = new
						{
							type = "number"
						},
						["create_3d_rebar"] = new
						{
							type = "boolean"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_foundation_v1_manage_3d_rebar",
				description = "Module 5 (Tool Ve Thep Mong Coc V1): Tao hoac xoa thep 3D Revit ('create_3d'|'delete_3d'), luu/nap .mbcfg, quan ly mau .mbtpl va chup anh Canvas 2D/3D.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["action"] = new
						{
							type = "string",
							description = "'create_3d' | 'delete_3d' | 'save_config' | 'load_config' | 'apply_template' | 'save_template' | 'list_templates' | 'capture_preview'"
						},
						["apply_scope"] = new
						{
							type = "string"
						},
						["apply_to_all"] = new
						{
							type = "boolean"
						},
						["foundation_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["save_config"] = new
						{
							type = "boolean",
							description = "Mac dinh false"
						},
						["template_name"] = new
						{
							type = "string"
						},
						["capture_target"] = new
						{
							type = "string",
							description = "'plan'|'section_x'|'section_y'|'3d'|'window'"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					},
					required = new string[1] { "action" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_foundation_v1_export_shop_drawing",
				description = "Module 6 (Tool Ve Thep Mong Coc V1): Xuat ho so ban ve mong: 'revit_3d_sheets' (mac dinh: tao 3D + MBCT + MCN + Sheet), 'drafting_view', 'revit_sheet', 'autocad_dwg' (Iso_HT.dwg), 'excel' (.xlsx gui Chat), 'hybrid'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["mode"] = new
						{
							type = "string",
							description = "'revit_3d_sheets' | 'drafting_view' | 'revit_sheet' | 'autocad_dwg' | 'excel' | 'hybrid' | 'preview_canvas'"
						},
						["apply_to_all"] = new
						{
							type = "boolean"
						},
						["export_all"] = new
						{
							type = "boolean"
						},
						["foundation_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							}
						},
						["marks"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							}
						},
						["drawing_scale"] = new
						{
							type = "integer"
						},
						["include_schedule"] = new
						{
							type = "boolean"
						},
						["output_file_path"] = new
						{
							type = "string"
						},
						["capture_preview"] = new
						{
							type = "boolean"
						}
					},
					required = new string[1] { "mode" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_detail_slab_rebar",
				description = "Tu dong ve va rai thep ban san ket cau gom lop duoi phuong X va Y. Dung khi nguoi dung bao: 've thep san', 'rai thep san lop duoi d10a150'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["bottom_x_spec"] = new
						{
							type = "string",
							description = "Thep lop duoi phuong X, vi du: 'D10a150'. Mac dinh: 'D10a150'."
						},
						["bottom_y_spec"] = new
						{
							type = "string",
							description = "Thep lop duoi phuong Y, vi du: 'D10a150'. Mac dinh: 'D10a150'."
						},
						["top_spec"] = new
						{
							type = "string",
							description = "Thep lop tren mu san (tuy chon), vi du: 'D10a150'."
						},
						["cover_mm"] = new
						{
							type = "number",
							description = "Lop be tong bao ve (mm), mac dinh: 20"
						},
						["slab_id"] = new
						{
							type = "integer",
							description = "ElementId cua ban san can bo tri thep. Neu 0 se lay san dang chon hoac dau tien trong view."
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_get_view_elements_spatial",
				description = "Doc toan bo toa do khong gian 2D/3D (BoundingBox, Tam Center, Huong Vector, Chieu dai/rong/cao) cua cac doi tuong trong View hien tai. Giup AI hieu bo cuc khong gian de tu dong dim, danh so hoac bo tri khong bi chong de.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object> { ["category"] = new
					{
						type = "string",
						description = "Chung loai can loc: 'Columns', 'Structural Framing', 'Structural Foundations', 'Floors', 'Walls', 'Grids', hoac 'all'. Mac dinh: 'all'."
					} }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_delete_elements",
				description = "Xoa cac phan tu trong mo hinh Revit theo danh sach ID hoac theo Category va pham vi Scope.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["element_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Danh sach ElementId can xoa"
						},
						["category"] = new
						{
							type = "string",
							description = "Ten category can xoa neu khong truyen IDs (vi du: 'Rebar', 'Dimensions', 'Columns')"
						},
						["scope"] = new
						{
							type = "string",
							description = "Pham vi neu dung category: 'active_view' hoac 'selected'"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_get_element_parameters",
				description = "Doc toan bo danh sach cac Tham so (Parameters) va gia tri cua mot phan tu Revit.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object> { ["element_id"] = new
					{
						type = "integer",
						description = "ElementId cua phan tu can xem tham so"
					} },
					required = new string[1] { "element_id" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_set_element_parameter",
				description = "Gan gia tri cho mot Tham so (Parameter) cua phan tu Revit (theo ten tham so hoac BuiltInParameter).",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["element_id"] = new
						{
							type = "integer",
							description = "ElementId cua phan tu"
						},
						["parameter_name"] = new
						{
							type = "string",
							description = "Ten tham so can gan (vi du: 'Comments', 'Mark', 'Structural')"
						},
						["value"] = new
						{
							type = "string",
							description = "Gia tri can gan (dang chuoi hoac so)"
						}
					},
					required = new string[3] { "element_id", "parameter_name", "value" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_move_element",
				description = "Dich chuyen cau kien (Dam, Cot, San, Mong, Vach) theo vector dx, dy, dz (mm). Dung khi nguoi dung bao: 'dich cot sang phai 200mm', 'dich dam len tren 300mm', 'di chuyen cau kien'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["dx"] = new
						{
							type = "number",
							description = "Khoang cach dich theo phuong X (mm), vi du: 200, -150"
						},
						["dy"] = new
						{
							type = "number",
							description = "Khoang cach dich theo phuong Y (mm), vi du: 300, -200"
						},
						["dz"] = new
						{
							type = "number",
							description = "Khoang cach dich theo phuong Z (mm), mac dinh: 0"
						},
						["element_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Danh sach ElementId can dich (tuy chon, neu trong se lay doi tuong dang chon)"
						}
					},
					required = new string[2] { "dx", "dy" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_rotate_element",
				description = "Xoay cau kien quanh truc tam mot goc theta (do). Dung khi nguoi dung bao: 'xoay cot 90 do', 'xoay dam 45 do', 'quay doi tuong 180 do'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["angle_deg"] = new
						{
							type = "number",
							description = "Goc xoay tinh bang do (deg), vi du: 90, 45, 180"
						},
						["element_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Danh sach ElementId can xoay (neu trong se lay doi tuong dang chon)"
						}
					},
					required = new string[1] { "angle_deg" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_copy_element",
				description = "Sao chep cau kien theo khoang cach dx, dy, dz hoac copy len cac tang (target_level_names). Dung khi nguoi dung bao: 'copy cot len tang 2, tang 3', 'sao chep dam sang 3m'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["dx"] = new
						{
							type = "number",
							description = "Khoang cach copy theo X (mm)"
						},
						["dy"] = new
						{
							type = "number",
							description = "Khoang cach copy theo Y (mm)"
						},
						["dz"] = new
						{
							type = "number",
							description = "Khoang cach copy theo Z (mm)"
						},
						["target_level_names"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach ten cac tang can copy len, vi du: ['Tang 2', 'Tang 3', 'Mai']"
						},
						["element_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Danh sach ElementId can copy (neu trong se lay doi tuong dang chon)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_mirror_element",
				description = "Lay doi xung cau kien qua truc luoi (Grid) hoac qua 2 diem. Dung khi nguoi dung bao: 'lay doi xung cot qua truc A', 'mirror dam qua truc 1'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["grid_name"] = new
						{
							type = "string",
							description = "Ten luoi truc lam truc doi xung, vi du: 'A', '1'"
						},
						["copy"] = new
						{
							type = "boolean",
							description = "Giu lai ban goc hay khong (mac dinh: true)"
						},
						["element_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Danh sach ElementId can lay doi xung (neu trong se lay doi tuong dang chon)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_join_geometry",
				description = "Noi hinh hoc (Join Geometry) giua cac cau kien Dam - Cot - San de tru be tong chinh xac. Dung khi nguoi dung bao: 'join dam voi cot', 'join san voi dam', 'tu dong join toan bo mat bang'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["scope"] = new
						{
							type = "string",
							description = "Pham vi: 'active_view' (tu dong join trong view), 'selected' (cac doi tuong dang chon), 'specified' (2 phan tu cu the)"
						},
						["element1_id"] = new
						{
							type = "integer",
							description = "ElementId cau kien 1 (neu scope='specified')"
						},
						["element2_id"] = new
						{
							type = "integer",
							description = "ElementId cau kien 2 (neu scope='specified')"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_unjoin_geometry",
				description = "Tach lien ket hinh hoc (Unjoin Geometry) giua cac cau kien bi dinh giao cat. Dung khi nguoi dung bao: 'unjoin dam voi san', 'tach lien ket giao cat'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["element1_id"] = new
						{
							type = "integer",
							description = "ElementId cau kien 1"
						},
						["element2_id"] = new
						{
							type = "integer",
							description = "ElementId cau kien 2"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_align_elements",
				description = "Can chinh vi tri (Align) mep hoac tim giua 2 cau kien. Dung khi nguoi dung bao: 'can mep dam bang mep cot', 'can tim cot voi dam'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["reference_element_id"] = new
						{
							type = "integer",
							description = "ElementId cau kien moc lam chuan"
						},
						["target_element_id"] = new
						{
							type = "integer",
							description = "ElementId cau kien can dich chuyen theo"
						},
						["alignment_type"] = new
						{
							type = "string",
							description = "Kieu can: 'center_x', 'center_y', 'min_x', 'max_x', 'min_y', 'max_y', 'top_z', 'bottom_z'"
						}
					},
					required = new string[2] { "reference_element_id", "target_element_id" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_text_note",
				description = "Tao ghi chu chu (TextNote) truc tiep vao ban ve View hien tai. Dung khi nguoi dung bao: 'ghi chu text Vi tri cot C1', 'dat chu thich tren ban ve'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["text"] = new
						{
							type = "string",
							description = "Noi dung chu can ghi"
						},
						["x"] = new
						{
							type = "number",
							description = "Toa do X (mm)"
						},
						["y"] = new
						{
							type = "number",
							description = "Toa do Y (mm)"
						},
						["element_id"] = new
						{
							type = "integer",
							description = "ElementId cau kien can dat ghi chu ben canh (tuy chon)"
						}
					},
					required = new string[1] { "text" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_tag",
				description = "Tu dong gan the nhan (Tag) cho cac cau kien trong Active View (Cot, Dam, Mong, San, Thep). Dung khi nguoi dung bao: 'tag tat ca cot', 'gan tag dam', 'tag thep trong view'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["category"] = new
						{
							type = "string",
							description = "'columns' (cot), 'framing' (dam), 'foundations' (mong), 'floors' (san), 'rebar' (thep)"
						},
						["has_leader"] = new
						{
							type = "boolean",
							description = "Co duong dan leader khong (mac dinh false)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_isolate_elements",
				description = "Tam thoi co lap (Isolate), an (Hide) hoac Reset hien thi cac cau kien trong Active View. Dung khi nguoi dung bao: 'co lap toan bo cot', 'an tat ca dam', 'khoi phuc hien thi binh thuong'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["action"] = new
						{
							type = "string",
							description = "'isolate' (co lap), 'hide' (an), 'reset' (khoi phuc hien thi binh thuong)"
						},
						["category"] = new
						{
							type = "string",
							description = "'column', 'beam', 'floor', 'wall', 'rebar', 'foundation' (neu muon thao tac ca category)"
						},
						["element_ids"] = new
						{
							type = "array",
							items = new
							{
								type = "integer"
							},
							description = "Danh sach ElementId can co lap hoac an"
						}
					},
					required = new string[1] { "action" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_get_selected_elements",
				description = "Lay danh sach toan bo cac cau kien dang duoc chon tren man hinh Revit (Category, Name, Type, Level, BoundingBox).",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>()
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_query_elements",
				description = "Truy van tim kiem cau kien trong du an theo category, level, type hoac mark.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["category"] = new
						{
							type = "string",
							description = "'columns' (cot), 'framing' (dam), 'floors' (san), 'walls' (vach), 'foundations' (mong), 'rebar' (thep), 'all'"
						},
						["level_name"] = new
						{
							type = "string",
							description = "Ten tang / level can loc"
						},
						["type_name"] = new
						{
							type = "string",
							description = "Ten tiet dien / type can loc"
						},
						["mark"] = new
						{
							type = "string",
							description = "Gia tri Mark can loc"
						},
						["limit"] = new
						{
							type = "integer",
							description = "So luong toi da can lay (mac dinh: 50)"
						}
					},
					required = new string[1] { "category" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_get_rebar_quantities",
				description = "Thong ke khoi luong thep (Rebar) chi tiet theo duong kinh phi (D6-D32), tong chieu dai va khoi luong (kg, tan) theo TCVN.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object> { ["scope"] = new
					{
						type = "string",
						description = "'all' (toan bo du an) hoac 'active_view' (view hien tai)"
					} }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_get_beam_supports",
				description = "Nhan dien cac goi do (Cot hoac Dam do) o 2 dau cua mot Dam va tinh nhip thong thuy L0.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object> { ["beam_id"] = new
					{
						type = "integer",
						description = "ElementId cua Dam can phan tich goi"
					} },
					required = new string[1] { "beam_id" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_get_schedule_table",
				description = "Doc toan bo du lieu bang thong ke (Schedule) trong Revit thanh Markdown table va JSON.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["schedule_name"] = new
						{
							type = "string",
							description = "Ten bang thong ke can doc (de trong neu muon xem danh sach tat ca schedule)"
						},
						["schedule_id"] = new
						{
							type = "integer",
							description = "ElementId cua bang thong ke"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_get_levels_and_grids",
				description = "Lay toan bo he Level (cao do tang) va Grid (luoi truc toa do, huong truc) trong du an.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>()
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_get_model_warnings",
				description = "Kiem tra va liet ke tat ca cac canh bao (Warnings) trong mo hinh Revit, phan loai kiem soat chat luong BIM.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>()
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_capture_view_to_chat",
				description = "Chup hinh anh View Revit hien tai (Mat bang, Mat cat, 3D) hoac theo ten View va gui TRUC TIEP hinh anh PNG vao khung Chat cho nguoi dung xem. Dung khi nguoi dung bao: 'chup anh view', 'gui anh mo hinh', 'cho xem anh 3D/mat bang'.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["view_name"] = new
						{
							type = "string",
							description = "Ten View can chup (bo trong de chup Active View hien tai)"
						},
						["pixel_size"] = new
						{
							type = "integer",
							description = "Do phan giai chieu ngang anh PNG (mac dinh: 1600)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_export_data_to_excel",
				description = "Xuat bang thong ke khoi luong be tong, danh sach cau kien (Cot, Dam, San, Tuong, Mong) tu mo hinh Revit HOAC bang du lieu tuy chinh (headers + rows) ra file Excel (.xlsx) va gui the File truc tiep vao khung Chat cho nguoi dung mo.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["file_name"] = new
						{
							type = "string",
							description = "Ten file Excel (vi du: 'ThongKe_KetCau.xlsx')"
						},
						["sheet_name"] = new
						{
							type = "string",
							description = "Ten Sheet (vi du: 'ThongKe')"
						},
						["report_type"] = new
						{
							type = "string",
							description = "Loai bao cao tu dong tu mo hinh Revit: 'model_summary' (mac dinh), 'columns', 'beams', 'floors', 'custom'"
						},
						["headers"] = new
						{
							type = "array",
							items = new
							{
								type = "string"
							},
							description = "Danh sach tieu de cot neu xuat bang tuy chinh (vi du: ['STT', 'Ten Dam', 'Tiet Dien', 'So Luong'])"
						},
						["rows"] = new
						{
							type = "array",
							items = new
							{
								type = "array",
								items = new
								{
									type = "string"
								}
							},
							description = "Danh sach cac dong du lieu [[c1, c2, ...], ...] neu xuat bang tuy chinh"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_export_report_file",
				description = "Tao va xuat tep bao cao / thuyet minh / tai lieu (.html, .doc, .csv, .txt, .md, .json) va gui the File truc tiep vao khung Chat cho nguoi dung mo hoac tai ve.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["file_name"] = new
						{
							type = "string",
							description = "Ten file can xuat (vi du: 'ThuyetMinh_KetCau.html', 'BaoCao_Dam.doc', 'BangThongKe.csv')"
						},
						["title"] = new
						{
							type = "string",
							description = "Tieu de chinh cua bao cao"
						},
						["content"] = new
						{
							type = "string",
							description = "Noi dung chi tiet cua bao cao (HTML, Markdown, CSV hoac Van ban)"
						},
						["format"] = new
						{
							type = "string",
							description = "Dinh dang file: 'html', 'doc', 'csv', 'txt', 'md', 'json' (mac dinh: 'html')"
						}
					},
					required = new string[1] { "content" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_dimension_linear",
				description = "Tao mot duong kich thuoc (Dimension) 2D do khoang cach giua 2 diem toa do mm tren View hien hanh.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["start_x"] = new
						{
							type = "number",
							description = "Toa do X diem dau (mm)"
						},
						["start_y"] = new
						{
							type = "number",
							description = "Toa do Y diem dau (mm)"
						},
						["end_x"] = new
						{
							type = "number",
							description = "Toa do X diem cuoi (mm)"
						},
						["end_y"] = new
						{
							type = "number",
							description = "Toa do Y diem cuoi (mm)"
						},
						["offset"] = new
						{
							type = "number",
							description = "Khoang cach dat duong Dim ra ngoai (mm), mac dinh: 500"
						},
						["direction"] = new
						{
							type = "string",
							description = "'aligned', 'horizontal', 'vertical' (mac dinh: aligned)"
						}
					},
					required = new string[4] { "start_x", "start_y", "end_x", "end_y" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_continuous_dimension",
				description = "Tao chuoi duong kich thuoc (Dimension Chain) lien tuc qua mot danh sach cac diem toa do mm tren View.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["points"] = new
						{
							type = "array",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["x"] = new
									{
										type = "number"
									},
									["y"] = new
									{
										type = "number"
									}
								}
							},
							description = "Danh sach cac diem [{'x': ..., 'y': ...}] tinh bang mm"
						},
						["offset"] = new
						{
							type = "number",
							description = "Khoang cach dat duong Dim (mm), mac dinh: 600"
						},
						["direction"] = new
						{
							type = "string",
							description = "'aligned', 'horizontal', 'vertical'"
						}
					},
					required = new string[1] { "points" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_revision_cloud",
				description = "Tao dam may sua doi (Revision Cloud) tren Active View tu danh sach diem hoac toa do hinh chu nhat.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["min_x"] = new
						{
							type = "number",
							description = "Toa do X goc trai duoi (mm)"
						},
						["min_y"] = new
						{
							type = "number",
							description = "Toa do Y goc trai duoi (mm)"
						},
						["max_x"] = new
						{
							type = "number",
							description = "Toa do X goc phai tren (mm)"
						},
						["max_y"] = new
						{
							type = "number",
							description = "Toa do Y goc phai tren (mm)"
						},
						["points"] = new
						{
							type = "array",
							items = new
							{
								type = "object",
								properties = new Dictionary<string, object>
								{
									["x"] = new
									{
										type = "number"
									},
									["y"] = new
									{
										type = "number"
									}
								}
							},
							description = "Hoac danh sach cac diem da giac [{'x': ..., 'y': ...}] (mm)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_place_detail_symbol",
				description = "Dat mot ky hieu 2D Detail Component (Break Line, mui ten, ky hieu mat cat) vao View tai toa do x, y.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["family_name"] = new
						{
							type = "string",
							description = "Ten Family 2D (vi du: 'Break Line', 'Section Mark')"
						},
						["type_name"] = new
						{
							type = "string",
							description = "Ten Type cu the (tuy chon)"
						},
						["x"] = new
						{
							type = "number",
							description = "Toa do X (mm)"
						},
						["y"] = new
						{
							type = "number",
							description = "Toa do Y (mm)"
						},
						["rotation_deg"] = new
						{
							type = "number",
							description = "Goc xoay (do), vi du 90"
						}
					},
					required = new string[3] { "family_name", "x", "y" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_batch_tag_elements",
				description = "Gan the Tag hang loat cho cac cau kien trong View voi tuy chon huong (Ngang/Doc), Leader va toa do Offset.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["category"] = new
						{
							type = "string",
							description = "'columns', 'framing', 'foundations', 'floors', 'rebar', 'all'"
						},
						["orientation"] = new
						{
							type = "string",
							description = "'horizontal' hoac 'vertical'"
						},
						["has_leader"] = new
						{
							type = "boolean",
							description = "Co duong dan leader khong"
						},
						["offset_x"] = new
						{
							type = "number",
							description = "Do lech X cua tag so voi tam (mm)"
						},
						["offset_y"] = new
						{
							type = "number",
							description = "Do lech Y cua tag so voi tam (mm)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_section_view",
				description = "Tao mot mat cat (Section View) cat qua 2 diem toa do mm voi chieu cao va chieu sau nhin chi dinh.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["start_x"] = new
						{
							type = "number",
							description = "Toa do X diem dau mat cat (mm)"
						},
						["start_y"] = new
						{
							type = "number",
							description = "Toa do Y diem dau mat cat (mm)"
						},
						["end_x"] = new
						{
							type = "number",
							description = "Toa do X diem cuoi mat cat (mm)"
						},
						["end_y"] = new
						{
							type = "number",
							description = "Toa do Y diem cuoi mat cat (mm)"
						},
						["height"] = new
						{
							type = "number",
							description = "Chieu cao tam nhin Section (mm), mac dinh: 3000"
						},
						["depth"] = new
						{
							type = "number",
							description = "Chieu sau tam nhin Section (mm), mac dinh: 1500"
						},
						["name"] = new
						{
							type = "string",
							description = "Ten cua Section View moi"
						}
					},
					required = new string[4] { "start_x", "start_y", "end_x", "end_y" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_create_drafting_view",
				description = "Tao mot 2D Drafting View moi voi ten va ti le scale chi dinh.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["name"] = new
						{
							type = "string",
							description = "Ten Drafting View"
						},
						["scale"] = new
						{
							type = "integer",
							description = "Ti le ban ve (vi du 20, 50, 100), mac dinh: 50"
						}
					},
					required = new string[1] { "name" }
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_duplicate_view",
				description = "Nhan ban (Duplicate) mot View hien co (simple, with_detailing, dependent).",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["view_id"] = new
						{
							type = "integer",
							description = "ElementId cua View can nhan ban (de trong neu dung View hien tai)"
						},
						["new_name"] = new
						{
							type = "string",
							description = "Ten moi cho View sau khi nhan ban"
						},
						["duplicate_option"] = new
						{
							type = "string",
							description = "'simple', 'with_detailing', 'dependent' (mac dinh: with_detailing)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_set_view_crop",
				description = "Bat/tat va thiet lap kich thuoc khung nhin CropBox cua View.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["crop_active"] = new
						{
							type = "boolean",
							description = "Bat hoac tat Crop Region"
						},
						["crop_visible"] = new
						{
							type = "boolean",
							description = "Hien hoac an duong vien Crop"
						},
						["min_x"] = new
						{
							type = "number",
							description = "Toa do X min (mm)"
						},
						["min_y"] = new
						{
							type = "number",
							description = "Toa do Y min (mm)"
						},
						["max_x"] = new
						{
							type = "number",
							description = "Toa do X max (mm)"
						},
						["max_y"] = new
						{
							type = "number",
							description = "Toa do Y max (mm)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_export_view_image",
				description = "Xuat anh chup View hoac Sheet ra file hinh anh PNG/JPG chat luong cao.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["view_id"] = new
						{
							type = "integer",
							description = "ElementId cua View can xuat (de trong neu xuat View hien tai)"
						},
						["output_path"] = new
						{
							type = "string",
							description = "Duong dan file anh ket xuat (tuy chon)"
						},
						["pixel_size"] = new
						{
							type = "integer",
							description = "Do phan giai chieu rong pixel (mac dinh: 1920)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_workflow_pile_layout_plans",
				description = "Quy trinh 1-click lap Mat Bang Dinh Vi Coc (TL 1:75): tu dong danh Mark P1..Pn, bat bong bong luoi 4 phia, dim he luoi 4 bien, 4 chuoi dim lien tuc tim coc toi truc luoi, tag coc P1..Pn, ve ranh dat va dan Sheet A3 KC-02 kem GHI CHU ep coc.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["scale"] = new
						{
							type = "integer",
							description = "Ty le mat bang (mac dinh: 75)"
						},
						["view_template_name"] = new
						{
							type = "string",
							description = "Ten View Template (mac dinh: 'HT-4-MBKC-Định Vị Cọc')"
						},
						["sheet_number"] = new
						{
							type = "string",
							description = "Ma hieu Sheet (mac dinh: 'KC-02')"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_workflow_foundation_layout_plans",
				description = "Quy trinh 1-click lap Mat Bang Dinh Vi Mong va Giang Mong (TL 1:75): tu dong danh Mark M1..Mn va GM1..GMn, dim luoi 4 bien, dim lech tam dai mong, chuoi dim ngang noi bo giang mong doc, tag dai mong M1/M2 va giang mong, tao 2 bang 7.BS-THỐNG KÊ MÓNG + CK-THỐNG KÊ DẦM MÓNG va dan Sheet A3 KC-03.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["scale"] = new
						{
							type = "integer",
							description = "Ty le mat bang (mac dinh: 75)"
						},
						["view_template_name"] = new
						{
							type = "string",
							description = "Ten View Template (mac dinh: 'HT-4-MBKC-Định Vị Móng')"
						},
						["sheet_number"] = new
						{
							type = "string",
							description = "Ma hieu Sheet (mac dinh: 'KC-03')"
						},
						["attach_schedule"] = new
						{
							type = "boolean",
							description = "Co tao va dat 2 Bang thong ke Mong + Dam mong len Sheet khong (mac dinh: true)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_workflow_column_layout_plans",
				description = "Quy trinh 1-click lap Mat Bang Dinh Vi Cot cac tang (TL 1:75): tu dong danh Mark C1..C5, ap View Template, dim he luoi 4 bien, dim dinh vi cot 2 cap (a|b + Tong), tag cot dinh cot, tao Bang CK-THỐNG KÊ CỘT va dan Sheet A3.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["scale"] = new
						{
							type = "integer",
							description = "Ty le mat bang (mac dinh: 75)"
						},
						["view_template_name"] = new
						{
							type = "string",
							description = "Ten View Template (mac dinh: 'HT-4-MBKC-Định Vị Cột')"
						},
						["sheet_number_prefix"] = new
						{
							type = "string",
							description = "Tien to ma hieu Sheet (mac dinh: 'KC-04-')"
						},
						["views_per_sheet"] = new
						{
							type = "integer",
							description = "So mat bang tren 1 to A3 (mac dinh: 1)"
						},
						["attach_schedule"] = new
						{
							type = "boolean",
							description = "Co tao va dat Bang CK-THỐNG KÊ CỘT len Sheet khong (mac dinh: true)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_workflow_structural_floor_plans",
				description = "Quy trinh 1-click lap Mat Bang Ket Cau Dam San cac tang (TL 1:70): tu dong danh Mark D{Tang}-{1..N}, ap View Template, dim luoi 4 bien, chuoi dim doc noi bo o san qua dam phu ngang, tag dam song song tung nhip, dat ky hieu san 2D (FL/Hs) & chu X lo mo, tao Bang 8.BS-THỐNG KÊ DẦM va dan Sheet A3.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object>
					{
						["scale"] = new
						{
							type = "integer",
							description = "Ty le mat bang (mac dinh: 70)"
						},
						["view_template_name"] = new
						{
							type = "string",
							description = "Ten View Template (mac dinh: 'HT-4-MBKC-Dầm Sàn')"
						},
						["sheet_number_prefix"] = new
						{
							type = "string",
							description = "Tien to ma hieu Sheet (mac dinh: 'KC-05-')"
						},
						["views_per_sheet"] = new
						{
							type = "integer",
							description = "So mat bang tren 1 to A3 (mac dinh: 1)"
						},
						["attach_schedule"] = new
						{
							type = "boolean",
							description = "Co tao va dat Bang thong ke dam len Sheet khong (mac dinh: true)"
						}
					}
				}
			}
		});
		list.Add(new
		{
			type = "function",
			function = new
			{
				name = "revit_auto_connect_analytical_nodes_internal",
				description = "Tu dong bat dinh va ket noi cac nut So do tinh (Analytical Nodes) cua Cot, Dam, San bi ho trong Revit.",
				parameters = new
				{
					type = "object",
					properties = new Dictionary<string, object> { ["tolerance_mm"] = new
					{
						type = "number",
						description = "Ban kinh bat dinh (mm), mac dinh 300"
					} }
				}
			}
		});
		return list;
	}

	public string LjWL1IH7pq1(string string_3)
	{
		string text = (BaseUrl ?? string.Empty).Trim().TrimEnd('/');
		if ((ApiKey ?? string.Empty).Trim().StartsWith("sk-or-v1-", StringComparison.OrdinalIgnoreCase) && text.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) < 0)
		{
			text = "https://openrouter.ai/api/v1";
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "https://openrouter.ai/api/v1";
		}
		string text2 = (string_3 ?? string.Empty).Trim().TrimStart('/');
		if (!text.EndsWith("/v1", StringComparison.OrdinalIgnoreCase) && !text.EndsWith("/openai", StringComparison.OrdinalIgnoreCase))
		{
			if (text2.StartsWith("v1/", StringComparison.OrdinalIgnoreCase))
			{
				return text + "/" + text2;
			}
			return text + "/v1/" + text2;
		}
		return text + "/" + text2;
	}

	private static void e6IL1ywwVgQ(HttpRequestMessage httpRequestMessage_0, string string_3, string string_4)
	{
		if (!string.IsNullOrWhiteSpace(string_3))
		{
			httpRequestMessage_0.Headers.TryAddWithoutValidation("Authorization", "Bearer " + string_3);
		}
		if (!string.IsNullOrEmpty(string_4) && string_4.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			httpRequestMessage_0.Headers.TryAddWithoutValidation("HTTP-Referer", "https://htstructural.com");
			httpRequestMessage_0.Headers.TryAddWithoutValidation("X-Title", "HT-Structural AI Copilot");
		}
	}

	public async Task<AiModelListResult> R4oL1ScVXY0(CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken_0);
		cts.CancelAfter(TimeSpan.FromSeconds(10.0));
		string cleanKey = (ApiKey ?? string.Empty).Trim();
		string modelsEndpoint = LjWL1IH7pq1("models");
		try
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, modelsEndpoint);
			e6IL1ywwVgQ(request, cleanKey, modelsEndpoint);
			using HttpResponseMessage response = await dlvL1FgRVX4.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cts.Token);
			int statusCode = (int)response.StatusCode;
			if (response.IsSuccessStatusCode)
			{
				List<string> foundModels = new List<string>();
				try
				{
					if (JObject.Parse(await response.Content.ReadAsStringAsync())["data"] is JArray jArray)
					{
						foreach (JToken item in jArray)
						{
							string text = item["id"]?.ToString();
							if (!string.IsNullOrEmpty(text))
							{
								foundModels.Add(text);
							}
						}
					}
				}
				catch
				{
				}
				string message = ((foundModels.Count <= 0) ? "Ket noi thanh cong! (HTTP 200 OK - Server san sang)" : $"Ket noi thanh cong! (HTTP 200 - Tim thay {foundModels.Count} model tren Server)");
				return new AiModelListResult
				{
					Success = true,
					StatusCode = 200,
					Message = message,
					Models = foundModels
				};
			}
			switch (statusCode)
			{
			default:
				return new AiModelListResult
				{
					Success = false,
					StatusCode = statusCode,
					Message = $"Loi HTTP {statusCode} ({response.ReasonPhrase}) tu Server: {modelsEndpoint}"
				};
			case 429:
				return new AiModelListResult
				{
					Success = false,
					StatusCode = 429,
					Message = "Loi 429 Too Many Requests: Tai khoan het han muc (Quota Exceeded) hoac bi Rate Limit!"
				};
			case 403:
				return new AiModelListResult
				{
					Success = false,
					StatusCode = 403,
					Message = "Loi 403 Forbidden: API Key khong co quyen truy cap endpoint hoac tai khoan bi han che."
				};
			case 401:
				return new AiModelListResult
				{
					Success = false,
					StatusCode = 401,
					Message = "Loi 401 Unauthorized: API Key khong hop le hoac bi tu choi. Vui long kiem tra lai API Key!"
				};
			case 404:
			{
				string text2 = LjWL1IH7pq1("chat/completions");
				try
				{
					using HttpRequestMessage pingReq = new HttpRequestMessage(HttpMethod.Post, text2);
					e6IL1ywwVgQ(pingReq, cleanKey, text2);
					string text3 = zSvL1uOL9kW(ModelName, text2);
					var value = new
					{
						model = ((!string.IsNullOrWhiteSpace(text3)) ? text3 : "gemini-2.0-flash"),
						messages = new[]
						{
							new
							{
								role = "user",
								content = "hi"
							}
						},
						max_tokens = 1
					};
					pingReq.Content = new StringContent(JsonConvert.SerializeObject(value), Encoding.UTF8, "application/json");
					using HttpResponseMessage httpResponseMessage = await dlvL1FgRVX4.SendAsync(pingReq, HttpCompletionOption.ResponseHeadersRead, cts.Token);
					if (httpResponseMessage.IsSuccessStatusCode)
					{
						return new AiModelListResult
						{
							Success = true,
							StatusCode = 200,
							Message = "Ket noi thanh cong qua Chat API (HTTP 200)! Server san sang."
						};
					}
					switch ((int)httpResponseMessage.StatusCode)
					{
					case 429:
						return new AiModelListResult
						{
							Success = false,
							StatusCode = 429,
							Message = "Loi 429 Too Many Requests: Tai khoan het han muc (Quota Exceeded)!"
						};
					case 401:
						return new AiModelListResult
						{
							Success = false,
							StatusCode = 401,
							Message = "Loi 401 Unauthorized: API Key khong hop le hoac bi tu choi. Vui long kiem tra lai API Key!"
						};
					}
				}
				catch
				{
				}
				return new AiModelListResult
				{
					Success = false,
					StatusCode = 404,
					Message = "Loi 404 Not Found: Khong tim thay endpoint tai " + modelsEndpoint + ". Vui long kiem tra lai Server URL!"
				};
			}
			case 499:
				return new AiModelListResult
				{
					Success = false,
					StatusCode = 499,
					Message = rafL11wwH1U(499, string.Empty)
				};
			}
		}
		catch (OperationCanceledException)
		{
			return new AiModelListResult
			{
				Success = false,
				StatusCode = 408,
				Message = "Loi Timeout (10 giay): Khong the phan hoi tu server. Vui long kiem tra server da bat chua hoac kiem tra mang!"
			};
		}
		catch (HttpRequestException ex2)
		{
			return new AiModelListResult
			{
				Success = false,
				StatusCode = 0,
				Message = "Loi ket noi mang toi " + modelsEndpoint + ": " + ex2.Message
			};
		}
		catch (Exception ex3)
		{
			return new AiModelListResult
			{
				Success = false,
				StatusCode = 0,
				Message = "Loi ket noi: " + ex3.Message
			};
		}
	}

	public async Task<bool> yd9L1WaYX9T(CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		return (await R4oL1ScVXY0(cancellationToken_0)).Success;
	}

	public async Task<List<string>> n5UL18I9cHV(CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		List<string> list = new List<string>();
		string string_ = (ApiKey ?? string.Empty).Trim();
		string endpoint = LjWL1IH7pq1("models");
		try
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, endpoint);
			e6IL1ywwVgQ(request, string_, endpoint);
			using HttpResponseMessage response = await dlvL1FgRVX4.SendAsync(request, cancellationToken_0);
			if (response.IsSuccessStatusCode && JObject.Parse(await response.Content.ReadAsStringAsync())["data"] is JArray jArray)
			{
				foreach (JToken item in jArray)
				{
					string text = item["id"]?.ToString();
					if (!string.IsNullOrEmpty(text))
					{
						list.Add(text);
					}
				}
			}
		}
		catch
		{
		}
		if (list.Count == 0)
		{
			if (!string.IsNullOrEmpty(endpoint) && endpoint.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				list.Add("google/gemini-2.5-flash");
				list.Add("google/gemini-2.5-pro");
				list.Add("anthropic/claude-sonnet-4");
				list.Add("anthropic/claude-3.7-sonnet");
				list.Add("openai/gpt-4.1");
				list.Add("openai/gpt-4o");
				list.Add("openai/o4-mini");
				list.Add("deepseek/deepseek-chat");
				list.Add("deepseek/deepseek-r1");
			}
			else if (string.IsNullOrEmpty(endpoint) || endpoint.IndexOf("googleapis.com", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (string.IsNullOrEmpty(endpoint) || endpoint.IndexOf("api.deepseek.com", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (string.IsNullOrEmpty(endpoint) || endpoint.IndexOf("api.meta.ai", StringComparison.OrdinalIgnoreCase) < 0)
					{
						list.Add("gpt-4.1");
						list.Add("gpt-4o");
						list.Add("gpt-4o-mini");
						list.Add("o4-mini");
						list.Add("o3");
					}
					else
					{
						list.Add("muse-spark-1.3");
						list.Add("muse-spark-1.1");
					}
				}
				else
				{
					list.Add("deepseek-chat");
					list.Add("deepseek-reasoner");
				}
			}
			else
			{
				list.Add("gemini-2.5-flash");
				list.Add("gemini-2.5-pro");
				list.Add("gemini-2.0-flash");
				list.Add("gemini-1.5-pro");
			}
		}
		return list;
	}

	public async Task<string> qZuL15fjcKh(string string_3, IEnumerable<AiChatMessage> ienumerable_0, CancellationToken cancellationToken_0 = default(CancellationToken))
	{
		AiChatResponse aiChatResponse2 = await pPFL1k8Zcs5(string_3, ienumerable_0, cancellationToken_0);
		if (!aiChatResponse2.Success)
		{
			return aiChatResponse2.ErrorMessage ?? "Loi khong xac dinh tu AI Server.";
		}
		return aiChatResponse2.Content;
	}

	public static string zSvL1uOL9kW(string? string_3, string? string_4)
	{
		if (string.IsNullOrWhiteSpace(string_3))
		{
			string_3 = string.Empty;
		}
		string text = string_3.Trim();
		if (text.StartsWith("models/", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring("models/".Length).Trim();
		}
		bool flag = text.Equals("gemma-4-e4b", StringComparison.OrdinalIgnoreCase) || text.Equals("llama3.2", StringComparison.OrdinalIgnoreCase) || text.Equals("qwen2.5-coder", StringComparison.OrdinalIgnoreCase);
		if (!string.IsNullOrEmpty(string_4) && string_4.IndexOf("googleapis.com", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			if (string.IsNullOrEmpty(text) | flag)
			{
				return "gemini-2.5-flash";
			}
			return text;
		}
		if (!string.IsNullOrEmpty(string_4) && string_4.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			if ((string.IsNullOrEmpty(text) | flag) || text.StartsWith("muse-spark", StringComparison.OrdinalIgnoreCase))
			{
				return "google/gemini-2.5-flash";
			}
			if (text.IndexOf('/') < 0)
			{
				if (text.StartsWith("gpt-", StringComparison.OrdinalIgnoreCase) || text.StartsWith("o1", StringComparison.OrdinalIgnoreCase) || text.StartsWith("o3", StringComparison.OrdinalIgnoreCase) || text.StartsWith("o4", StringComparison.OrdinalIgnoreCase))
				{
					return "openai/" + text;
				}
				if (text.StartsWith("gemini-", StringComparison.OrdinalIgnoreCase))
				{
					if (!text.Equals("gemini-2.0-flash", StringComparison.OrdinalIgnoreCase))
					{
						return "google/" + text;
					}
					return "google/gemini-2.0-flash-001";
				}
				if (text.StartsWith("claude-", StringComparison.OrdinalIgnoreCase))
				{
					return "anthropic/" + text;
				}
				if (text.StartsWith("deepseek-", StringComparison.OrdinalIgnoreCase))
				{
					return "deepseek/" + text;
				}
			}
			return text;
		}
		if (string.IsNullOrEmpty(text) | flag)
		{
			if (!string.IsNullOrEmpty(string_4) && string_4.IndexOf("api.deepseek.com", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return "deepseek-chat";
			}
			if (!string.IsNullOrEmpty(string_4) && string_4.IndexOf("api.meta.ai", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return "muse-spark-1.3";
			}
			return "gpt-4o";
		}
		return text;
	}

	public static string rafL11wwH1U(int int_2, string string_3)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(string_3) && (string_3.TrimStart().StartsWith("{") || string_3.TrimStart().StartsWith("[")))
			{
				JToken jToken = JToken.Parse(string_3);
				JToken jToken2 = jToken["error"];
				if (jToken2 == null && jToken is JArray { Count: >0 } jArray)
				{
					jToken2 = jArray[0]?["error"];
				}
				if (jToken2 != null)
				{
					string value = jToken2["message"]?.ToString();
					string text = jToken2["status"]?.ToString();
					if (int_2 == 503 || text == "UNAVAILABLE")
					{
						return "May chu AI Cloud dang qua tai tam thoi (HTTP 503 - High Demand), da thu lai tu dong nhung chua thanh cong. Vui long thu lai sau vai giay!";
					}
					if (int_2 == 404 || text == "NOT_FOUND")
					{
						return "Model AI nay khong ton tai hoac da bi khai tu (HTTP 404). Vui long bam nut quet lai danh sach Model va chon model khac!";
					}
					switch (int_2)
					{
					default:
						if (!string.IsNullOrEmpty(value))
						{
							return $"Loi tu AI Server ({int_2}): {value}";
						}
						break;
					case 429:
						return "Loi 429: Tai khoan het han muc (Quota Exceeded) hoac bi Rate Limit (da thu lai tu dong).";
					case 401:
						return "Loi 401 Unauthorized: API Key khong hop le hoac bi tu choi. Vui long kiem tra lai API Key!";
					}
				}
			}
		}
		catch
		{
		}
		switch (int_2)
		{
		default:
		{
			string text2 = string_3 ?? string.Empty;
			if (text2.Length > 500)
			{
				text2 = text2.Substring(0, 500) + "...";
			}
			return $"Loi tu AI Server ({int_2}): {text2}";
		}
		case 499:
			return "Loi 499: Phan mem diet virus (vi du Kaspersky) dang chan ket noi toi AI Server. Vui long them dia chi API vao danh sach tin cay (Trusted addresses)!";
		case 401:
			return "Loi 401: API Key khong hop le hoac bi tu choi.";
		case 404:
			return "Khong tim thay endpoint hoac model tren AI Server (HTTP 404).";
		case 403:
			return "Loi 403 Forbidden: API Key khong co quyen truy cap model nay hoac khu vuc bi han che.";
		case 429:
			return "Loi 429: Tai khoan het han muc (Quota Exceeded).";
		case 503:
			return "May chu AI dang qua tai tam thoi (HTTP 503). Vui long thu lai!";
		}
	}

	private static string HF9L172VZJE(string? model)
	{
		string text = (model ?? string.Empty).Trim().ToLowerInvariant();
		int num = text.LastIndexOf('/');
		if (num >= 0 && num < text.Length - 1)
		{
			text = text.Substring(num + 1);
		}
		return text;
	}

	private static bool NLbL1OHrIIA(string? string_3)
	{
		string text = HF9L172VZJE(string_3);
		if (text.StartsWith("o1-preview"))
		{
			return true;
		}
		return text.StartsWith("o1-mini");
	}

	private static bool sJIL1qVMBnK(string string_3)
	{
		if (string.IsNullOrEmpty(string_3))
		{
			return false;
		}
		if (string_3.Contains("tool use is not supported") || string_3.Contains("tools is not supported") || string_3.Contains("tools are not supported") || string_3.Contains("does not support tool") || string_3.Contains("does not support function") || string_3.Contains("function calling is not supported") || string_3.Contains("function calling is not enabled") || string_3.Contains("no endpoints found that support tool"))
		{
			return true;
		}
		return string_3.Contains("tool_choice is not supported");
	}

	private static bool g9aL1gIv2BG(string? string_3, string? string_4 = null)
	{
		string text = (string_4 ?? string.Empty).Trim();
		if (text.IndexOf("api.openai.com", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return false;
		}
		string text2 = HF9L172VZJE(string_3);
		if (text2.StartsWith("o1") || text2.StartsWith("o3") || text2.StartsWith("o4"))
		{
			return true;
		}
		if (text2 == "gpt-5" || (text2.StartsWith("gpt-5-") && text2.IndexOf("luna", StringComparison.OrdinalIgnoreCase) < 0))
		{
			return true;
		}
		return false;
	}

	private static List<object> QV7L1aZXqFp(JArray? failedCustomTools, string string_3, string string_4, bool bool_1)
	{
		bool flag = bool_1 || string_3.IndexOf("api.openai.com", StringComparison.OrdinalIgnoreCase) >= 0 || string_4.StartsWith("openai/", StringComparison.OrdinalIgnoreCase) || string_4.StartsWith("gpt-", StringComparison.OrdinalIgnoreCase);
		List<object> list = f73L1Xhrvmc();
		if (failedCustomTools != null && failedCustomTools.Count > 0)
		{
			List<object> list2 = new List<object>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < failedCustomTools.Count; i++)
			{
				if (!(failedCustomTools[i] is JObject jObject))
				{
					continue;
				}
				JObject jObject2 = (JObject)jObject.DeepClone();
				JToken? jToken = jObject2["function"];
				object obj;
				if (jToken != null)
				{
					JToken? jToken2 = jToken["name"];
					if (jToken2 != null)
					{
						obj = jToken2.ToString();
						if (obj != null)
						{
							goto IL_00bd;
						}
					}
					else
					{
						obj = null;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
				goto IL_00bd;
				IL_00bd:
				string text = ((string)obj).Trim();
				if (!string.IsNullOrEmpty(text) && hashSet.Add(text))
				{
					if (jObject2["function"] is JObject jObject3 && jObject3["parameters"] is JObject jobject_)
					{
						jObject3["parameters"] = McpToolDispatcher.YsBLa7BuVxT(jobject_);
					}
					list2.Add(jObject2);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				string text2 = uW4L10EDXhv(list[j]);
				if (!string.IsNullOrEmpty(text2) && hashSet.Add(text2) && (text2.StartsWith("mcp_", StringComparison.OrdinalIgnoreCase) || text2.StartsWith("fem_", StringComparison.OrdinalIgnoreCase)))
				{
					list2.Insert(Math.Min(list2.Count, 2), list[j]);
				}
			}
			if (list2.Count > 0)
			{
				list = list2;
			}
		}
		if (!flag || list.Count <= 124)
		{
			return list;
		}
		List<object> list3 = new List<object>();
		List<object> list4 = new List<object>();
		for (int k = 0; k < list.Count; k++)
		{
			string text3 = uW4L10EDXhv(list[k]);
			if (text3.StartsWith("mcp_", StringComparison.OrdinalIgnoreCase) || text3.StartsWith("fem_", StringComparison.OrdinalIgnoreCase))
			{
				list3.Add(list[k]);
			}
			else
			{
				list4.Add(list[k]);
			}
		}
		List<object> list5 = new List<object>(124);
		for (int l = 0; l < list3.Count; l++)
		{
			if (list5.Count >= 124)
			{
				break;
			}
			list5.Add(list3[l]);
		}
		for (int m = 0; m < list4.Count; m++)
		{
			if (list5.Count >= 124)
			{
				break;
			}
			list5.Add(list4[m]);
		}
		return list5;
	}

	private static bool QhIL1KIBHWA(string string_3)
	{
		return string_3.IndexOf("api.meta.ai", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private static bool ukHL1ENulpv(int int_2)
	{
		if (int_2 == 408 || int_2 == 409 || int_2 == 425 || int_2 == 429 || int_2 == 500 || int_2 == 502 || int_2 == 503 || int_2 == 504)
		{
			return true;
		}
		return int_2 == 529;
	}

	private static TimeSpan YunL14goLVJ(HttpResponseMessage? httpResponseMessage_0, int int_2)
	{
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(1500.0 * Math.Pow(2.0, int_2));
		RetryConditionHeaderValue retryConditionHeaderValue = httpResponseMessage_0?.Headers?.RetryAfter;
		if (retryConditionHeaderValue != null)
		{
			if (!retryConditionHeaderValue.Delta.HasValue)
			{
				if (retryConditionHeaderValue.Date.HasValue)
				{
					TimeSpan timeSpan2 = retryConditionHeaderValue.Date.Value - DateTimeOffset.UtcNow;
					if (timeSpan2 > TimeSpan.Zero)
					{
						timeSpan = timeSpan2;
					}
				}
			}
			else
			{
				timeSpan = retryConditionHeaderValue.Delta.Value;
			}
		}
		if (timeSpan > TimeSpan.FromSeconds(10.0))
		{
			timeSpan = TimeSpan.FromSeconds(10.0);
		}
		if (timeSpan < TimeSpan.Zero)
		{
			timeSpan = TimeSpan.Zero;
		}
		return timeSpan;
	}

	private static string? etbL1oPusJA(string string_3, string string_4)
	{
		if (string_3.IndexOf("googleapis.com", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			if (string_4.Equals("gemini-2.5-pro", StringComparison.OrdinalIgnoreCase))
			{
				return "gemini-2.5-flash";
			}
			if (string_4.Equals("gemini-2.5-flash", StringComparison.OrdinalIgnoreCase))
			{
				return "gemini-2.0-flash";
			}
			return "gemini-2.5-flash";
		}
		if (string_3.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (QhIL1KIBHWA(string_3))
			{
				if (string_4.StartsWith("muse-spark-1.3", StringComparison.OrdinalIgnoreCase))
				{
					return "muse-spark-1.1";
				}
				return "muse-spark-1.3";
			}
			return null;
		}
		if (!string_4.Equals("google/gemini-2.5-flash", StringComparison.OrdinalIgnoreCase))
		{
			return "google/gemini-2.5-flash";
		}
		return "openai/gpt-4o";
	}

	public Task<AiChatResponse> pPFL1k8Zcs5(string string_3, IEnumerable<AiChatMessage> ienumerable_0, CancellationToken cancellationToken_0 = default(CancellationToken), bool bool_1 = false, JArray? customToolsPayload = null)
	{
		List<AiChatMessage> list_ = (ienumerable_0 ?? Enumerable.Empty<AiChatMessage>()).ToList();
		return bn2L1AEjG4C(string_3, list_, cancellationToken_0, new iF1GPfPBhKENiNrkSXkw
		{
			DisableTools = bool_1,
			CustomToolsPayload = customToolsPayload
		});
	}

	private async Task<AiChatResponse> bn2L1AEjG4C(string string_3, List<AiChatMessage> list_0, CancellationToken cancellationToken_0, iF1GPfPBhKENiNrkSXkw iF1GPfPBhKENiNrkSXkw_0)
	{
		string endpoint = LjWL1IH7pq1("chat/completions");
		int timeoutSec = ((CloudTimeoutSeconds <= 0) ? 180 : CloudTimeoutSeconds);
		try
		{
			string cleanKey = (ApiKey ?? string.Empty).Trim();
			string targetModel = zSvL1uOL9kW(iF1GPfPBhKENiNrkSXkw_0.ModelOverride ?? ModelName, endpoint);
			string text = HF9L172VZJE(targetModel);
			bool flag = iF1GPfPBhKENiNrkSXkw_0.DisableTools || NLbL1OHrIIA(targetModel);
			bool isOpenAiReasoning = g9aL1gIv2BG(targetModel, endpoint);
			if (!text.Contains("reasoner"))
			{
				text.Contains("r1");
			}
			bool flag2 = QhIL1KIBHWA(endpoint) || text.StartsWith("muse");
			bool hasImages = !iF1GPfPBhKENiNrkSXkw_0.StripImages && list_0.Any((AiChatMessage m) =>
			{
				if (m == null || (string.IsNullOrEmpty(m.ImageBase64) && (m.ImagesBase64 == null || !m.ImagesBase64.Any((string img) => !string.IsNullOrWhiteSpace(img)))))
				{
					return false;
				}
				return string.IsNullOrWhiteSpace(m.Role) || string.Equals(m.Role, "user", StringComparison.OrdinalIgnoreCase);
			});
			List<object> list = new List<object>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			if (!string.IsNullOrWhiteSpace(string_3))
			{
				list.Add(new
				{
					role = "system",
					content = string_3
				});
			}
			foreach (AiChatMessage item in list_0)
			{
				string text2 = (string.IsNullOrWhiteSpace(item.Role) ? "user" : item.Role.Trim().ToLowerInvariant());
				string text3 = item.Content ?? string.Empty;
				if (!(text2 == "assistant") || item.ToolCalls == null || item.ToolCalls.Count <= 0)
				{
					if (text2 == "tool")
					{
						string text4 = ((!string.IsNullOrWhiteSpace(text3)) ? text3 : "{}");
						if (flag || string.IsNullOrWhiteSpace(item.ToolCallId) || !hashSet.Contains(item.ToolCallId))
						{
							string text5 = ((!string.IsNullOrWhiteSpace(item.ToolName)) ? item.ToolName : "tool");
							list.Add(new
							{
								role = "user",
								content = "[TOOL_RESULT " + text5 + "]:\n" + text4
							});
							continue;
						}
						Dictionary<string, object> dictionary = new Dictionary<string, object>
						{
							["role"] = "tool",
							["tool_call_id"] = item.ToolCallId,
							["content"] = text4
						};
						if (!string.IsNullOrWhiteSpace(item.ToolName))
						{
							dictionary["name"] = item.ToolName;
						}
						list.Add(dictionary);
						continue;
					}
					bool flag3;
					List<string> list2 = ((flag3 = text2 == "user") ? item.qpxL1sPs8bs() : new List<string>());
					if (list2.Count == 0 || !flag3)
					{
						list.Add(new
						{
							role = text2,
							content = text3
						});
					}
					else if (!iF1GPfPBhKENiNrkSXkw_0.StripImages)
					{
						List<object> list3 = new List<object>(list2.Count + 1)
						{
							new
							{
								type = "text",
								text = text3
							}
						};
						for (int num = 0; num < list2.Count; num++)
						{
							list3.Add(new
							{
								type = "image_url",
								image_url = new
								{
									url = "data:image/png;base64," + list2[num]
								}
							});
						}
						list.Add(new
						{
							role = text2,
							content = list3
						});
					}
					else
					{
						list.Add(new
						{
							role = text2,
							content = text3 + $"\n[Ghi chu: Da dinh kem {list2.Count} hinh anh chup man hinh / ban ve]"
						});
					}
					continue;
				}
				if (flag)
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (!string.IsNullOrWhiteSpace(text3))
					{
						stringBuilder.AppendLine(text3);
					}
					foreach (AiToolCall toolCall in item.ToolCalls)
					{
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(14, 2, stringBuilder2);
						handler.AppendLiteral("[TOOL_CALL ");
						handler.AppendFormatted(toolCall.FunctionName);
						handler.AppendLiteral("]: ");
						handler.AppendFormatted(toolCall.ArgumentsJson);
						stringBuilder2.AppendLine(ref handler);
					}
					list.Add(new
					{
						role = "assistant",
						content = stringBuilder.ToString().Trim()
					});
					continue;
				}
				List<object> list4 = new List<object>(item.ToolCalls.Count);
				foreach (AiToolCall toolCall2 in item.ToolCalls)
				{
					string text6 = ((!string.IsNullOrWhiteSpace(toolCall2.Id)) ? toolCall2.Id : ("call_" + Guid.NewGuid().ToString("N").Substring(0, 12)));
					hashSet.Add(text6);
					list4.Add(new
					{
						id = text6,
						type = "function",
						function = new
						{
							name = toolCall2.FunctionName,
							arguments = (string.IsNullOrWhiteSpace(toolCall2.ArgumentsJson) ? "{}" : toolCall2.ArgumentsJson)
						}
					});
				}
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>
				{
					["role"] = "assistant",
					["content"] = text3,
					["tool_calls"] = list4
				};
				if (text.Contains("reasoner"))
				{
					dictionary2["reasoning_content"] = item.ReasoningContent ?? string.Empty;
				}
				list.Add(dictionary2);
			}
			Dictionary<string, object> requestDict = new Dictionary<string, object>
			{
				["model"] = targetModel,
				["messages"] = list,
				["stream"] = false
			};
			if (!iF1GPfPBhKENiNrkSXkw_0.OmitTemperature && !isOpenAiReasoning && !flag2 && !text.Contains("reasoner"))
			{
				requestDict["temperature"] = 0.2;
			}
			int maxTokens = ((MaxTokens < 16384) ? 16384 : Math.Min(65536, MaxTokens));
			if (!iF1GPfPBhKENiNrkSXkw_0.StepDownOutputLimit8192 || maxTokens <= 8192)
			{
				if (endpoint.IndexOf("api.openai.com", StringComparison.OrdinalIgnoreCase) >= 0 && text.StartsWith("gpt-4o") && maxTokens > 16384)
				{
					maxTokens = 16384;
				}
			}
			else
			{
				maxTokens = 8192;
			}
			if (iF1GPfPBhKENiNrkSXkw_0.UseMaxCompletionTokens | isOpenAiReasoning)
			{
				requestDict["max_completion_tokens"] = maxTokens;
			}
			else
			{
				requestDict["max_tokens"] = maxTokens;
			}
			if (flag2)
			{
				requestDict["reasoning_effort"] = "medium";
			}
			if (endpoint.IndexOf("openrouter.ai", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				requestDict["include_reasoning"] = true;
			}
			bool toolsSent = false;
			if (EnableTools && !flag)
			{
				if (!iF1GPfPBhKENiNrkSXkw_0.FallbackDefaultToolsTried && iF1GPfPBhKENiNrkSXkw_0.CustomToolsPayload != null && iF1GPfPBhKENiNrkSXkw_0.CustomToolsPayload.Count > 0)
				{
					requestDict["tools"] = iF1GPfPBhKENiNrkSXkw_0.CustomToolsPayload;
					requestDict["tool_choice"] = "auto";
					toolsSent = true;
				}
				else
				{
					List<object> list5 = QV7L1aZXqFp(iF1GPfPBhKENiNrkSXkw_0.CustomToolsPayload, endpoint, targetModel, iF1GPfPBhKENiNrkSXkw_0.FallbackDefaultToolsTried);
					if (list5.Count > 0)
					{
						requestDict["tools"] = list5;
						requestDict["tool_choice"] = "auto";
						toolsSent = true;
					}
				}
			}
			string jsonBody = JsonConvert.SerializeObject(requestDict);
			string responseJson = string.Empty;
			int statusCode = 0;
			int attempt = 0;
			while (true)
			{
				HttpResponseMessage response = null;
				try
				{
					using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, endpoint);
					request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
					e6IL1ywwVgQ(request, cleanKey, endpoint);
					using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken_0);
					cts.CancelAfter(TimeSpan.FromSeconds(timeoutSec));
					try
					{
						response = await dlvL1FgRVX4.SendAsync(request, cts.Token);
					}
					catch (OperationCanceledException) when (!cancellationToken_0.IsCancellationRequested && attempt + 1 < 3)
					{
						await Task.Delay(YunL14goLVJ(null, attempt), cancellationToken_0);
						goto end_IL_088c;
					}
					catch (System.Exception obj) when (obj is HttpRequestException && attempt + 1 < 3)
					{
						await Task.Delay(YunL14goLVJ(null, attempt), cancellationToken_0);
						goto end_IL_088c;
					}
					responseJson = await response.Content.ReadAsStringAsync();
					statusCode = (int)response.StatusCode;
					if (response.IsSuccessStatusCode || !ukHL1ENulpv(statusCode) || attempt + 1 >= 3)
					{
						break;
					}
					await Task.Delay(YunL14goLVJ(response, attempt), cancellationToken_0);
					end_IL_088c:;
				}
				finally
				{
					response?.Dispose();
				}
				attempt++;
			}
			if (statusCode < 200 || statusCode > 299)
			{
				string text7 = (responseJson ?? string.Empty).ToLowerInvariant();
				if (!hasImages || (statusCode != 400 && statusCode != 413 && statusCode != 415 && statusCode != 422))
				{
					if (statusCode == 400 || statusCode == 422)
					{
						if (!iF1GPfPBhKENiNrkSXkw_0.UseMaxCompletionTokens && !isOpenAiReasoning && text7.Contains("max_completion_tokens"))
						{
							return await bn2L1AEjG4C(string_3, list_0, cancellationToken_0, iF1GPfPBhKENiNrkSXkw_0.a2VPBweb8jL((iF1GPfPBhKENiNrkSXkw o) =>
							{
								o.UseMaxCompletionTokens = true;
							}));
						}
						if (!iF1GPfPBhKENiNrkSXkw_0.OmitTemperature && requestDict.ContainsKey("temperature") && text7.Contains("temperature"))
						{
							return await bn2L1AEjG4C(string_3, list_0, cancellationToken_0, iF1GPfPBhKENiNrkSXkw_0.a2VPBweb8jL((iF1GPfPBhKENiNrkSXkw o) =>
							{
								o.OmitTemperature = true;
							}));
						}
						if (!iF1GPfPBhKENiNrkSXkw_0.StepDownOutputLimit8192 && maxTokens > 8192 && (text7.Contains("max_tokens") || text7.Contains("max_completion_tokens")) && text7.Contains("8192"))
						{
							return await bn2L1AEjG4C(string_3, list_0, cancellationToken_0, iF1GPfPBhKENiNrkSXkw_0.a2VPBweb8jL((iF1GPfPBhKENiNrkSXkw o) =>
							{
								o.StepDownOutputLimit8192 = true;
							}));
						}
						if (toolsSent && iF1GPfPBhKENiNrkSXkw_0.CustomToolsPayload != null && !iF1GPfPBhKENiNrkSXkw_0.FallbackDefaultToolsTried && (text7.Contains("function_declarations") || text7.Contains("parameters") || text7.Contains("schema") || text7.Contains("array too long") || text7.Contains("maximum length 128")))
						{
							return await bn2L1AEjG4C(string_3, list_0, cancellationToken_0, iF1GPfPBhKENiNrkSXkw_0.a2VPBweb8jL((iF1GPfPBhKENiNrkSXkw o) =>
							{
								o.FallbackDefaultToolsTried = true;
							}));
						}
						if (toolsSent && !iF1GPfPBhKENiNrkSXkw_0.DisableTools && sJIL1qVMBnK(text7))
						{
							return await bn2L1AEjG4C(string_3, list_0, cancellationToken_0, iF1GPfPBhKENiNrkSXkw_0.a2VPBweb8jL((iF1GPfPBhKENiNrkSXkw o) =>
							{
								o.DisableTools = true;
							}));
						}
					}
					if (!iF1GPfPBhKENiNrkSXkw_0.ModelFallbackTried && (statusCode == 404 || statusCode == 429 || statusCode == 500 || statusCode == 502 || statusCode == 503 || statusCode == 504))
					{
						string phuPB1RnUKm = etbL1oPusJA(endpoint, targetModel);
						if (!string.IsNullOrEmpty(phuPB1RnUKm) && !targetModel.Equals(phuPB1RnUKm, StringComparison.OrdinalIgnoreCase))
						{
							AiChatResponse aiChatResponse2 = await bn2L1AEjG4C(string_3, list_0, cancellationToken_0, iF1GPfPBhKENiNrkSXkw_0.a2VPBweb8jL((iF1GPfPBhKENiNrkSXkw o) =>
							{
								o.ModelOverride = phuPB1RnUKm;
								o.ModelFallbackTried = true;
							}));
							if (aiChatResponse2.Success)
							{
								return aiChatResponse2;
							}
						}
					}
					return new AiChatResponse
					{
						Success = false,
						ErrorMessage = rafL11wwH1U(statusCode, responseJson ?? string.Empty)
					};
				}
				return await bn2L1AEjG4C(string_3, list_0, cancellationToken_0, iF1GPfPBhKENiNrkSXkw_0.a2VPBweb8jL((iF1GPfPBhKENiNrkSXkw o) =>
				{
					o.StripImages = true;
				}));
			}
			JObject jObject = JObject.Parse(responseJson);
			string text8;
			if (jObject["error"] != null && jObject["choices"] == null)
			{
				JToken? jToken = jObject["error"];
				if (jToken != null)
				{
					text8 = jToken.ToString();
					if (text8 != null)
					{
						goto IL_0f71;
					}
				}
				text8 = string.Empty;
				goto IL_0f71;
			}
			string actualModel = jObject["model"]?.ToString();
			JToken jToken2 = jObject["choices"]?[0]?["message"];
			string text9;
			if (jToken2 != null)
			{
				JToken? jToken3 = jToken2["content"];
				if (jToken3 != null)
				{
					text9 = jToken3.ToString();
					if (text9 != null)
					{
						goto IL_1207;
					}
				}
			}
			text9 = string.Empty;
			goto IL_1207;
			IL_121a:
			string text11;
			string text10 = (string)text11;
			List<AiToolCall> list6 = new List<AiToolCall>();
			if (jToken2?["tool_calls"] is JArray jArray)
			{
				foreach (JToken item2 in jArray)
				{
					string text12 = item2["id"]?.ToString();
					string text13 = item2["function"]?["name"]?.ToString();
					string text14 = item2["function"]?["arguments"]?.ToString();
					if (!string.IsNullOrEmpty(text13))
					{
						list6.Add(new AiToolCall
						{
							Id = ((!string.IsNullOrWhiteSpace(text12)) ? text12 : ("call_" + Guid.NewGuid().ToString("N").Substring(0, 12))),
							FunctionName = text13,
							ArgumentsJson = (string.IsNullOrWhiteSpace(text14) ? "{}" : text14)
						});
					}
				}
			}
			string text15;
			if (!string.IsNullOrEmpty(text15))
			{
				int num2 = text15.IndexOf("<think>", StringComparison.OrdinalIgnoreCase);
				int num3 = text15.IndexOf("</think>", StringComparison.OrdinalIgnoreCase);
				if (num2 < 0 || num3 <= num2)
				{
					if (num2 >= 0 && num3 < 0)
					{
						string text16 = text15.Substring(num2 + 7).Trim();
						if (string.IsNullOrEmpty(text10))
						{
							text10 = text16;
						}
						text15 = text15.Substring(0, num2).Trim();
					}
				}
				else
				{
					string text17 = text15.Substring(num2 + 7, num3 - (num2 + 7)).Trim();
					if (string.IsNullOrEmpty(text10))
					{
						text10 = text17;
					}
					text15 = (text15.Substring(0, num2) + text15.Substring(num3 + 8)).Trim();
				}
			}
			if (string.IsNullOrWhiteSpace(text15) && list6.Count == 0)
			{
				if (!string.IsNullOrWhiteSpace(text10))
				{
					int num4 = text10.LastIndexOf("Final Polish:", StringComparison.OrdinalIgnoreCase);
					if (num4 < 0)
					{
						num4 = text10.LastIndexOf("*Final Polish:*", StringComparison.OrdinalIgnoreCase);
					}
					if (num4 < 0)
					{
						num4 = text10.LastIndexOf("*Draft:*", StringComparison.OrdinalIgnoreCase);
					}
					if (num4 < 0)
					{
						num4 = text10.LastIndexOf("Draft:", StringComparison.OrdinalIgnoreCase);
					}
					if (num4 < 0)
					{
						text15 = "Đã hoàn tất phân tích kỹ thuật (xem chi tiết tại khung Tiến trình suy nghĩ bên trên).";
					}
					else
					{
						string text18 = text10.Substring(num4).Trim();
						int num5 = text18.IndexOf('\n');
						text15 = ((num5 >= 0 && num5 < text18.Length - 1) ? text18.Substring(num5 + 1).Trim() : text18);
					}
				}
				else
				{
					if (iF1GPfPBhKENiNrkSXkw_0.EmptyResponseRetryCount < 1)
					{
						await Task.Delay(600, cancellationToken_0);
						return await bn2L1AEjG4C(string_3, list_0, cancellationToken_0, iF1GPfPBhKENiNrkSXkw_0.a2VPBweb8jL((iF1GPfPBhKENiNrkSXkw o) =>
						{
							o.EmptyResponseRetryCount = iF1GPfPBhKENiNrkSXkw_0.EmptyResponseRetryCount + 1;
						}));
					}
					if (hasImages && !iF1GPfPBhKENiNrkSXkw_0.StripImages)
					{
						return await bn2L1AEjG4C(string_3, list_0, cancellationToken_0, iF1GPfPBhKENiNrkSXkw_0.a2VPBweb8jL((iF1GPfPBhKENiNrkSXkw o) =>
						{
							o.StripImages = true;
						}));
					}
					text15 = "Model AI Cloud trả về phản hồi rỗng (không có nội dung văn bản và không tạo lệnh công cụ). Vui lòng gửi lại yêu cầu hoặc đổi sang model khác.";
				}
			}
			return new AiChatResponse
			{
				Success = true,
				Content = text15,
				ActualModel = actualModel,
				ReasoningContent = text10,
				ToolCalls = list6
			};
			IL_0f71:
			string string_4 = text8.ToLowerInvariant();
			if (iF1GPfPBhKENiNrkSXkw_0.EmptyResponseRetryCount >= 1)
			{
				if (!hasImages || iF1GPfPBhKENiNrkSXkw_0.StripImages)
				{
					if (!toolsSent || iF1GPfPBhKENiNrkSXkw_0.DisableTools || !sJIL1qVMBnK(string_4))
					{
						JToken? jToken4 = jObject["error"];
						int? num6;
						if (jToken4 != null)
						{
							JToken? jToken5 = jToken4["code"];
							num6 = ((jToken5 != null) ? jToken5.Value<int?>() : ((int?)null));
						}
						else
						{
							num6 = null;
						}
						int int_ = num6 ?? 400;
						return new AiChatResponse
						{
							Success = false,
							ErrorMessage = rafL11wwH1U(int_, responseJson ?? string.Empty)
						};
					}
					return await bn2L1AEjG4C(string_3, list_0, cancellationToken_0, iF1GPfPBhKENiNrkSXkw_0.a2VPBweb8jL((iF1GPfPBhKENiNrkSXkw o) =>
					{
						o.DisableTools = true;
					}));
				}
				return await bn2L1AEjG4C(string_3, list_0, cancellationToken_0, iF1GPfPBhKENiNrkSXkw_0.a2VPBweb8jL((iF1GPfPBhKENiNrkSXkw o) =>
				{
					o.StripImages = true;
				}));
			}
			await Task.Delay(750, cancellationToken_0);
			return await bn2L1AEjG4C(string_3, list_0, cancellationToken_0, iF1GPfPBhKENiNrkSXkw_0.a2VPBweb8jL((iF1GPfPBhKENiNrkSXkw o) =>
			{
				o.EmptyResponseRetryCount = iF1GPfPBhKENiNrkSXkw_0.EmptyResponseRetryCount + 1;
			}));
			IL_1207:
			text15 = text9;
			if (jToken2 != null)
			{
				JToken? jToken6 = jToken2["reasoning_content"];
				if (jToken6 != null)
				{
					text11 = jToken6.ToString();
					if (text11 != null)
					{
						goto IL_121a;
					}
				}
			}
			text11 = jToken2?["reasoning"]?.ToString();
			goto IL_121a;
		}
		catch (OperationCanceledException)
		{
			if (cancellationToken_0.IsCancellationRequested)
			{
				return new AiChatResponse
				{
					Success = false,
					ErrorMessage = "Da huy yeu cau gui toi AI Cloud Server."
				};
			}
			return new AiChatResponse
			{
				Success = false,
				ErrorMessage = $"Yeu cau toi AI Cloud Server da bi het thoi gian cho (Timeout {timeoutSec}s, da thu lai tu dong). Vui long thu lai hoac kiem tra mang!"
			};
		}
		catch (Exception ex3)
		{
			string text19 = (((BaseUrl ?? string.Empty).IndexOf("googleapis.com", StringComparison.OrdinalIgnoreCase) < 0) ? ("Vui long kiem tra ket noi mang va API Key toi Cloud Server (" + BaseUrl + ").") : "Vui long kiem tra ket noi mang toi Google Gemini Cloud.");
			AiChatResponse aiChatResponse3 = new AiChatResponse();
			aiChatResponse3.Success = false;
			aiChatResponse3.ErrorMessage = "Khong the ket noi toi AI Cloud Server (" + BaseUrl + "): " + ex3.Message + "\n" + text19;
			return aiChatResponse3;
		}
	}

	static AiChatClient()
	{
		dlvL1FgRVX4 = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(240.0)
		};
	}

	internal static bool oli8xww1bxUnRNuQxNMu()
	{
		return bQbBcLw1DJsaOayAvjns == null;
	}
}
