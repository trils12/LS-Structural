using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Setup.HtMCP.Models;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Annotation.Dimension.Offset;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public static class DrawingWorkflowMcpTools
{
	private class DQxyJVPgHTCyj3qoN543
	{
		public bool pKtPgL0aKqq;

		public string cFlPgCARLBl = "column_layout_plan";

		public List<string> t99PgiCNOte = new List<string>();

		public List<long> IC6Pge3cpw8 = new List<long>();

		public Dictionary<long, long> csgPgltJ3ct = new Dictionary<long, long>();

		public string ViewNamePrefix = "MẶT BẰNG ĐỊNH VỊ CỘT - ";

		public int Scale = 75;

		public string A0rPgMuNhFS = "HT-4-MBKC-Cột Vách";

		public long XbIPg9gLgQ1 = -1L;

		public bool hlNPgxFNxS2 = true;

		public bool z7JPgmOZj7J = true;

		public bool BiqPgjR6CnD = true;

		public string pbCPgNAfHc1 = "columns";

		public bool erSPgcNyjWB;

		public bool UyVPgT9Qo0Z = true;

		public bool VYnPg3LCDyc;

		public bool UsQPgZcK0cy;

		public bool pPLPgPkrM9G;

		public bool nNvPgRKs1ur = true;

		public bool iXsPgJ0f6eZ;

		public bool PlaceMaterialNotes = true;

		public string fv0PgDuCRSe = "auto";

		public long CUHPgbWkjPG = -1L;

		public long XLSPgv56RkU = -1L;

		public string ug4PgB863rC = "";

		public double ya4PgG03Z1Q = 1400.0;

		public double nDKPghBSP7y = 3.0;

		public double WA5PgwsKrS1 = -1.0;

		public double RN7PgQmaoR9 = -1.0;

		public bool dbGPg6mCKxd = true;

		public long cdFPgrnCcVG = -1L;

		public string SheetPrefix = "KC-04";

		public string SheetTitlePrefix = "MẶT BẰNG ĐỊNH VỊ CỘT";

		public int ViewsPerSheet = 1;

		public bool AttachSchedule = true;

		public long n98PgX04n79 = -1L;

		public string vsAPg0sKdHB = "column";

		public string AW4Pg2dTlQF = "4.HT-THỐNG KÊ CỘT";

		public bool AttachSecondarySchedule;

		public long MVmPgf4WdrF = -1L;

		public string WNLPgIJg5IH = "";

		public string NhuPgyOYTAb = "";

		public long v5tPgS1OcJ6 = -1L;

		internal static object Q8GGTt0WyXCPQCptWCis;

		public static DQxyJVPgHTCyj3qoN543 EJ0PgUWMrJo(object object_1)
		{
			DQxyJVPgHTCyj3qoN543 dQxyJVPgHTCyj3qoN = new DQxyJVPgHTCyj3qoN543();
			if (((JObject)object_1)["show_confirm_ui"] != null)
			{
				dQxyJVPgHTCyj3qoN.pKtPgL0aKqq = ((JToken)object_1).Value<bool>((object)"show_confirm_ui");
			}
			string text = (dQxyJVPgHTCyj3qoN.cFlPgCARLBl = (((JToken)object_1).Value<string>((object)"preset") ?? "column_layout_plan").Trim().ToLowerInvariant());
			if (text.Contains("pile") || text.Contains("coc"))
			{
				dQxyJVPgHTCyj3qoN.cFlPgCARLBl = "pile_layout_plan";
				dQxyJVPgHTCyj3qoN.ViewNamePrefix = "MẶT BẰNG ĐỊNH VỊ CỌC";
				dQxyJVPgHTCyj3qoN.Scale = 75;
				dQxyJVPgHTCyj3qoN.A0rPgMuNhFS = "HT-4-MBKC-Móng";
				dQxyJVPgHTCyj3qoN.pbCPgNAfHc1 = "piles";
				dQxyJVPgHTCyj3qoN.erSPgcNyjWB = true;
				dQxyJVPgHTCyj3qoN.UyVPgT9Qo0Z = false;
				dQxyJVPgHTCyj3qoN.VYnPg3LCDyc = false;
				dQxyJVPgHTCyj3qoN.UsQPgZcK0cy = false;
				dQxyJVPgHTCyj3qoN.nNvPgRKs1ur = true;
				dQxyJVPgHTCyj3qoN.PlaceMaterialNotes = true;
				dQxyJVPgHTCyj3qoN.SheetPrefix = "KC-02";
				dQxyJVPgHTCyj3qoN.SheetTitlePrefix = "MẶT BẰNG ĐỊNH VỊ CỌC";
				dQxyJVPgHTCyj3qoN.ViewsPerSheet = 1;
				dQxyJVPgHTCyj3qoN.AttachSchedule = false;
				dQxyJVPgHTCyj3qoN.vsAPg0sKdHB = "pile";
				dQxyJVPgHTCyj3qoN.AW4Pg2dTlQF = "2.HT-BẢNG THỐNG KÊ CỌC";
				dQxyJVPgHTCyj3qoN.AttachSecondarySchedule = false;
			}
			else if (text.Contains("found") || text.Contains("mong"))
			{
				dQxyJVPgHTCyj3qoN.cFlPgCARLBl = "foundation_layout_plan";
				dQxyJVPgHTCyj3qoN.ViewNamePrefix = "MẶT BẰNG ĐỊNH VỊ MÓNG";
				dQxyJVPgHTCyj3qoN.Scale = 75;
				dQxyJVPgHTCyj3qoN.A0rPgMuNhFS = "HT-4-MBKC-Móng";
				dQxyJVPgHTCyj3qoN.pbCPgNAfHc1 = "foundations";
				dQxyJVPgHTCyj3qoN.erSPgcNyjWB = false;
				dQxyJVPgHTCyj3qoN.UyVPgT9Qo0Z = false;
				dQxyJVPgHTCyj3qoN.UsQPgZcK0cy = true;
				dQxyJVPgHTCyj3qoN.VYnPg3LCDyc = true;
				dQxyJVPgHTCyj3qoN.nNvPgRKs1ur = true;
				dQxyJVPgHTCyj3qoN.PlaceMaterialNotes = true;
				dQxyJVPgHTCyj3qoN.SheetPrefix = "KC-03";
				dQxyJVPgHTCyj3qoN.SheetTitlePrefix = "MẶT BẰNG ĐỊNH VỊ MÓNG";
				dQxyJVPgHTCyj3qoN.ViewsPerSheet = 1;
				dQxyJVPgHTCyj3qoN.AttachSchedule = true;
				dQxyJVPgHTCyj3qoN.vsAPg0sKdHB = "foundation";
				dQxyJVPgHTCyj3qoN.AW4Pg2dTlQF = "7.HT-THỐNG KÊ MÓNG";
				dQxyJVPgHTCyj3qoN.AttachSecondarySchedule = true;
				dQxyJVPgHTCyj3qoN.WNLPgIJg5IH = "5.HT-THỐNG KÊ DẦM MÓNG";
			}
			else if (text.Contains("structural") || text.Contains("beam") || text.Contains("dam") || text.Contains("floor"))
			{
				dQxyJVPgHTCyj3qoN.cFlPgCARLBl = "structural_floor_plan";
				dQxyJVPgHTCyj3qoN.ViewNamePrefix = "MẶT BẰNG KẾT CẤU - ";
				dQxyJVPgHTCyj3qoN.Scale = 70;
				dQxyJVPgHTCyj3qoN.A0rPgMuNhFS = "HT-4-MBKC-Dầm Sàn";
				dQxyJVPgHTCyj3qoN.pbCPgNAfHc1 = "secondary_beams";
				dQxyJVPgHTCyj3qoN.UyVPgT9Qo0Z = false;
				dQxyJVPgHTCyj3qoN.VYnPg3LCDyc = true;
				dQxyJVPgHTCyj3qoN.pPLPgPkrM9G = true;
				dQxyJVPgHTCyj3qoN.nNvPgRKs1ur = false;
				dQxyJVPgHTCyj3qoN.iXsPgJ0f6eZ = true;
				dQxyJVPgHTCyj3qoN.PlaceMaterialNotes = true;
				dQxyJVPgHTCyj3qoN.SheetPrefix = "KC-05";
				dQxyJVPgHTCyj3qoN.SheetTitlePrefix = "MẶT BẰNG KẾT CẤU";
				dQxyJVPgHTCyj3qoN.ViewsPerSheet = 1;
				dQxyJVPgHTCyj3qoN.AttachSchedule = true;
				dQxyJVPgHTCyj3qoN.vsAPg0sKdHB = "beam";
				dQxyJVPgHTCyj3qoN.AW4Pg2dTlQF = "8.HT-THỐNG KÊ DẦM";
				dQxyJVPgHTCyj3qoN.AttachSecondarySchedule = false;
			}
			else
			{
				dQxyJVPgHTCyj3qoN.cFlPgCARLBl = "column_layout_plan";
				dQxyJVPgHTCyj3qoN.ViewNamePrefix = "MẶT BẰNG ĐỊNH VỊ CỘT - ";
				dQxyJVPgHTCyj3qoN.Scale = 75;
				dQxyJVPgHTCyj3qoN.A0rPgMuNhFS = "HT-4-MBKC-Cột Vách";
				dQxyJVPgHTCyj3qoN.pbCPgNAfHc1 = "columns";
				dQxyJVPgHTCyj3qoN.UyVPgT9Qo0Z = true;
				dQxyJVPgHTCyj3qoN.nNvPgRKs1ur = true;
				dQxyJVPgHTCyj3qoN.PlaceMaterialNotes = true;
				dQxyJVPgHTCyj3qoN.SheetPrefix = "KC-04";
				dQxyJVPgHTCyj3qoN.SheetTitlePrefix = "MẶT BẰNG ĐỊNH VỊ CỘT";
				dQxyJVPgHTCyj3qoN.ViewsPerSheet = 1;
				dQxyJVPgHTCyj3qoN.AttachSchedule = true;
				dQxyJVPgHTCyj3qoN.vsAPg0sKdHB = "column";
				dQxyJVPgHTCyj3qoN.AW4Pg2dTlQF = "4.HT-THỐNG KÊ CỘT";
				dQxyJVPgHTCyj3qoN.AttachSecondarySchedule = false;
			}
			if (((JObject)object_1)["level_names"] is JArray jArray)
			{
				foreach (JToken item in jArray)
				{
					string text2 = item?.ToString();
					if (!string.IsNullOrWhiteSpace(text2))
					{
						dQxyJVPgHTCyj3qoN.t99PgiCNOte.Add(text2.Trim());
					}
				}
			}
			if (((JObject)object_1)["view_name_prefix"] != null)
			{
				dQxyJVPgHTCyj3qoN.ViewNamePrefix = ((JToken)object_1).Value<string>((object)"view_name_prefix");
			}
			if (((JObject)object_1)["scale"] != null)
			{
				dQxyJVPgHTCyj3qoN.Scale = Math.Max(1, ((JToken)object_1).Value<int>((object)"scale"));
			}
			if (((JObject)object_1)["view_template"] != null)
			{
				dQxyJVPgHTCyj3qoN.A0rPgMuNhFS = ((JToken)object_1).Value<string>((object)"view_template");
			}
			if (((JObject)object_1)["view_template_name"] != null)
			{
				dQxyJVPgHTCyj3qoN.A0rPgMuNhFS = ((JToken)object_1).Value<string>((object)"view_template_name");
			}
			if (((JObject)object_1)["clear_existing_2d"] != null)
			{
				dQxyJVPgHTCyj3qoN.hlNPgxFNxS2 = ((JToken)object_1).Value<bool>((object)"clear_existing_2d");
			}
			if (((JObject)object_1)["auto_mark"] != null)
			{
				dQxyJVPgHTCyj3qoN.z7JPgmOZj7J = ((JToken)object_1).Value<bool>((object)"auto_mark");
			}
			if (((JObject)object_1)["auto_mark_elements"] != null)
			{
				dQxyJVPgHTCyj3qoN.z7JPgmOZj7J = ((JToken)object_1).Value<bool>((object)"auto_mark_elements");
			}
			if (((JObject)object_1)["dim_grids"] != null)
			{
				dQxyJVPgHTCyj3qoN.BiqPgjR6CnD = ((JToken)object_1).Value<bool>((object)"dim_grids");
			}
			if (((JObject)object_1)["dim_columns"] != null)
			{
				dQxyJVPgHTCyj3qoN.pbCPgNAfHc1 = (((JToken)object_1).Value<bool>((object)"dim_columns") ? "columns" : "none");
			}
			if (((JObject)object_1)["dim_beams_slabs"] != null)
			{
				dQxyJVPgHTCyj3qoN.pbCPgNAfHc1 = ((!((JToken)object_1).Value<bool>((object)"dim_beams_slabs")) ? "none" : "secondary_beams");
			}
			if (((JObject)object_1)["dim_elements_mode"] != null)
			{
				dQxyJVPgHTCyj3qoN.pbCPgNAfHc1 = ((JToken)object_1).Value<string>((object)"dim_elements_mode");
			}
			if (((JObject)object_1)["tag_piles"] != null)
			{
				dQxyJVPgHTCyj3qoN.erSPgcNyjWB = ((JToken)object_1).Value<bool>((object)"tag_piles");
			}
			if (((JObject)object_1)["tag_columns"] != null)
			{
				dQxyJVPgHTCyj3qoN.UyVPgT9Qo0Z = ((JToken)object_1).Value<bool>((object)"tag_columns");
			}
			if (((JObject)object_1)["tag_beams"] != null)
			{
				dQxyJVPgHTCyj3qoN.VYnPg3LCDyc = ((JToken)object_1).Value<bool>((object)"tag_beams");
			}
			if (((JObject)object_1)["tag_foundations"] != null)
			{
				dQxyJVPgHTCyj3qoN.UsQPgZcK0cy = ((JToken)object_1).Value<bool>((object)"tag_foundations");
			}
			if (((JObject)object_1)["place_slab_symbols"] != null)
			{
				dQxyJVPgHTCyj3qoN.pPLPgPkrM9G = ((JToken)object_1).Value<bool>((object)"place_slab_symbols");
			}
			if (((JObject)object_1)["draw_property_boundary"] != null)
			{
				dQxyJVPgHTCyj3qoN.nNvPgRKs1ur = ((JToken)object_1).Value<bool>((object)"draw_property_boundary");
			}
			if (((JObject)object_1)["draw_opening_crosses"] != null)
			{
				dQxyJVPgHTCyj3qoN.iXsPgJ0f6eZ = ((JToken)object_1).Value<bool>((object)"draw_opening_crosses");
			}
			if (((JObject)object_1)["place_material_notes"] != null)
			{
				dQxyJVPgHTCyj3qoN.PlaceMaterialNotes = ((JToken)object_1).Value<bool>((object)"place_material_notes");
			}
			if (((JObject)object_1)["slab_symbol_family"] != null)
			{
				dQxyJVPgHTCyj3qoN.ug4PgB863rC = ((JToken)object_1).Value<string>((object)"slab_symbol_family");
			}
			if (((JObject)object_1)["crop_margin_mm"] != null)
			{
				dQxyJVPgHTCyj3qoN.ya4PgG03Z1Q = ((JToken)object_1).Value<double>((object)"crop_margin_mm");
			}
			if (((JObject)object_1)["title_strip_bottom_mm"] != null)
			{
				dQxyJVPgHTCyj3qoN.WA5PgwsKrS1 = ((JToken)object_1).Value<double>((object)"title_strip_bottom_mm");
			}
			if (((JObject)object_1)["title_strip_right_mm"] != null)
			{
				dQxyJVPgHTCyj3qoN.RN7PgQmaoR9 = ((JToken)object_1).Value<double>((object)"title_strip_right_mm");
			}
			if (((JObject)object_1)["annotation_crop_mm"] != null)
			{
				dQxyJVPgHTCyj3qoN.nDKPghBSP7y = ((JToken)object_1).Value<double>((object)"annotation_crop_mm");
			}
			if (((JObject)object_1)["pack_sheets"] != null)
			{
				dQxyJVPgHTCyj3qoN.dbGPg6mCKxd = ((JToken)object_1).Value<bool>((object)"pack_sheets");
			}
			if (((JObject)object_1)["sheet_prefix"] != null)
			{
				dQxyJVPgHTCyj3qoN.SheetPrefix = ((JToken)object_1).Value<string>((object)"sheet_prefix").TrimEnd('-');
			}
			if (((JObject)object_1)["sheet_number_prefix"] != null)
			{
				dQxyJVPgHTCyj3qoN.SheetPrefix = ((JToken)object_1).Value<string>((object)"sheet_number_prefix").TrimEnd('-');
			}
			if (((JObject)object_1)["sheet_number"] != null)
			{
				dQxyJVPgHTCyj3qoN.SheetPrefix = ((JToken)object_1).Value<string>((object)"sheet_number").TrimEnd('-');
			}
			if (((JObject)object_1)["sheet_title_prefix"] != null)
			{
				dQxyJVPgHTCyj3qoN.SheetTitlePrefix = ((JToken)object_1).Value<string>((object)"sheet_title_prefix");
			}
			if (((JObject)object_1)["sheet_name_prefix"] != null)
			{
				dQxyJVPgHTCyj3qoN.SheetTitlePrefix = ((JToken)object_1).Value<string>((object)"sheet_name_prefix");
			}
			if (((JObject)object_1)["sheet_name"] != null)
			{
				dQxyJVPgHTCyj3qoN.SheetTitlePrefix = ((JToken)object_1).Value<string>((object)"sheet_name");
			}
			if (((JObject)object_1)["views_per_sheet"] != null)
			{
				dQxyJVPgHTCyj3qoN.ViewsPerSheet = Math.Max(1, ((JToken)object_1).Value<int>((object)"views_per_sheet"));
			}
			if (((JObject)object_1)["attach_schedule"] != null)
			{
				dQxyJVPgHTCyj3qoN.AttachSchedule = ((JToken)object_1).Value<bool>((object)"attach_schedule");
			}
			if (((JObject)object_1)["attach_foundation_schedules"] != null)
			{
				dQxyJVPgHTCyj3qoN.AttachSchedule = ((JToken)object_1).Value<bool>((object)"attach_foundation_schedules");
				dQxyJVPgHTCyj3qoN.AttachSecondarySchedule = dQxyJVPgHTCyj3qoN.AttachSchedule;
			}
			if (((JObject)object_1)["schedule_category"] != null)
			{
				dQxyJVPgHTCyj3qoN.vsAPg0sKdHB = ((JToken)object_1).Value<string>((object)"schedule_category");
			}
			if (((JObject)object_1)["schedule_name"] != null)
			{
				dQxyJVPgHTCyj3qoN.AW4Pg2dTlQF = ((JToken)object_1).Value<string>((object)"schedule_name");
			}
			if (((JObject)object_1)["attach_legend_contains"] != null)
			{
				dQxyJVPgHTCyj3qoN.NhuPgyOYTAb = ((JToken)object_1).Value<string>((object)"attach_legend_contains");
			}
			return dQxyJVPgHTCyj3qoN;
		}

		internal static bool cDD3Bs0WS15o4Vjk3S0k()
		{
			return Q8GGTt0WyXCPQCptWCis == null;
		}
	}

	private class bxMD53PgW4QCMJAMgep0
	{
		public object Grid;

		public string Name;

		public double xLfPg8sCgr0;

		public XYZ qOBPg5MEC6X;

		public XYZ End;

		internal static object jUE1GF0W8tlrcc3Var09;

		internal static bool aLlfZ60W54mZ16EYOIU8()
		{
			return jUE1GF0W8tlrcc3Var09 == null;
		}
	}

	private class Sx20iwPguZDi1fiPaOdk
	{
		public Document k81Pg1WJ8E5;

		public UIApplication R1EPg7AoO3c;

		public DQxyJVPgHTCyj3qoN543 DeiPgOVlL11;

		public List<Level> pOEPgquV8ZS = new List<Level>();

		public List<ViewPlan> EOpPgghM9tu = new List<ViewPlan>();

		public List<bxMD53PgW4QCMJAMgep0> mFuPga63bWj = new List<bxMD53PgW4QCMJAMgep0>();

		public List<bxMD53PgW4QCMJAMgep0> mwBPgKlXCw1 = new List<bxMD53PgW4QCMJAMgep0>();

		public double tEsPgEPcFq6;

		public double WNOPg4H0CtL;

		public double TQHPgoATk0L;

		public double wZWPgkBVPgO;

		public object l7XPgAkxGyT;

		public List<ViewSchedule> GY2PgF0gNGT = new List<ViewSchedule>();

		public List<ViewSheet> tAtPgY561TJ = new List<ViewSheet>();

		public int RsaPgd6XWeb;

		public int rmHPgpDU5S7;

		public int uyHPgtGpWE9;

		public int UeiPgzFaBha;

		public int oWSPaVRWZWG;

		public JArray p62PanlOOTg = new JArray();

		public JArray HmVPasKbDdd = new JArray();

		public JArray sITPaHZSvs3 = new JArray();

		public JArray Warnings = new JArray();

		internal static object Lbi1X20W1AP0oAunPTcs;

		public Sx20iwPguZDi1fiPaOdk(Document document_1, UIApplication uiapplication_1, DQxyJVPgHTCyj3qoN543 dqxyJVPgHTCyj3qoN543_1)
		{
			k81Pg1WJ8E5 = document_1;
			R1EPg7AoO3c = uiapplication_1;
			DeiPgOVlL11 = dqxyJVPgHTCyj3qoN543_1;
		}

		public void Log(string step, string msg)
		{
			sITPaHZSvs3.Add(new JObject
			{
				["step"] = step,
				["message"] = msg
			});
		}

		public void Warn(string step, string msg)
		{
			Warnings.Add(new JObject
			{
				["step"] = step,
				["message"] = msg
			});
		}

		internal static bool Vf50bd0W7VaYPHIupwMC()
		{
			return Lbi1X20W1AP0oAunPTcs == null;
		}
	}

	private struct uKeZpmPaUcsWq5J71jEw(double double_2, double double_3, double double_4, double double_5)
	{
		public double BNEPalCW7Qu = double_2;

		public double euvPaMBPObe = double_3;

		public double X1 = double_4;

		public double Y1 = double_5;

		internal static object PUdgSx0Wq6jY6UJ6uw7v;

		public double W => X1 - BNEPalCW7Qu;

		public double H => Y1 - euvPaMBPObe;

		public uKeZpmPaUcsWq5J71jEw dlXPaLMLoMW(double double_2, double double_3)
		{
			return new uKeZpmPaUcsWq5J71jEw(BNEPalCW7Qu + double_2, euvPaMBPObe + double_3, X1 + double_2, Y1 + double_3);
		}

		public bool KgMPaCLrFSj(uKeZpmPaUcsWq5J71jEw uKeZpmPaUcsWq5J71jEw_0, double double_2)
		{
			if (BNEPalCW7Qu >= uKeZpmPaUcsWq5J71jEw_0.X1 + double_2 || !(X1 > uKeZpmPaUcsWq5J71jEw_0.BNEPalCW7Qu - double_2) || !(euvPaMBPObe < uKeZpmPaUcsWq5J71jEw_0.Y1 + double_2))
			{
				return false;
			}
			return Y1 > uKeZpmPaUcsWq5J71jEw_0.euvPaMBPObe - double_2;
		}

		public bool gbCPaiRUede(uKeZpmPaUcsWq5J71jEw uKeZpmPaUcsWq5J71jEw_0)
		{
			if (BNEPalCW7Qu < uKeZpmPaUcsWq5J71jEw_0.BNEPalCW7Qu - 0.5 || !(euvPaMBPObe >= uKeZpmPaUcsWq5J71jEw_0.euvPaMBPObe - 0.5) || !(X1 <= uKeZpmPaUcsWq5J71jEw_0.X1 + 0.5))
			{
				return false;
			}
			return Y1 <= uKeZpmPaUcsWq5J71jEw_0.Y1 + 0.5;
		}

		public uKeZpmPaUcsWq5J71jEw OAYPaeLc9Pa(uKeZpmPaUcsWq5J71jEw uKeZpmPaUcsWq5J71jEw_0)
		{
			return new uKeZpmPaUcsWq5J71jEw(Math.Min(BNEPalCW7Qu, uKeZpmPaUcsWq5J71jEw_0.BNEPalCW7Qu), Math.Min(euvPaMBPObe, uKeZpmPaUcsWq5J71jEw_0.euvPaMBPObe), Math.Max(X1, uKeZpmPaUcsWq5J71jEw_0.X1), Math.Max(Y1, uKeZpmPaUcsWq5J71jEw_0.Y1));
		}

		internal static bool wgl5dK0WgUImfbo55POu()
		{
			return PUdgSx0Wq6jY6UJ6uw7v == null;
		}
	}

	private static readonly Dictionary<string, double[]> F9ICeVMwGCQ;

	internal static object aOhtHiwaanIpbwBILA6r;

	[McpToolAttribute("revit_workflow_pile_layout_plans", "Quy trinh 1-click hoan thien Mat bang dinh vi coc (TL 1:75) va dan Sheet (co bang UI CheckBox xac nhan View, Bang thong ke, Ghi chu co san): (1) Tu dong danh so hieu coc P1..Pn theo cot truc tu trai sang phai, duoi len tren; (2) Tao/lay View mat bang dinh vi coc, gan ty le 1:75 va ap View Template; (3) Bat dau truc Bubble 4 phia va Dim he luoi 4 canh (Top, Bottom, Left, Right); (4) Tao 4 chuoi Dim lien tuc ket hop Truc luoi va Tim coc (do do lech tam coc va khoang cach tim coc 150|3500|50... & 450|4100|450); (5) Gan Tag coc P1..Pn goc tren-phai; (6) Ve duong ranh dat + Tai lai hoac dat khung Ghi chu Thong so thiet ke & Luc ep coc Pmin/Pmax va dan Sheet A3 (KC-02).", "{\"type\":\"object\",\"properties\":{\"show_confirm_ui\":{\"type\":\"boolean\",\"description\":\"Hien bang UI CheckBox de nguoi dung chon View, Bang thong ke, Ghi chu, Dim truoc khi chay (mac dinh false)\"},\"level_names\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Ten tang mong (bo trong = tu dong lay tang thap nhat).\"},\"view_name_prefix\":{\"type\":\"string\",\"description\":\"Ten View, mac dinh 'MẶT BẰNG ĐỊNH VỊ CỌC'\"},\"scale\":{\"type\":\"integer\",\"description\":\"Ty le ban ve, mac dinh 75\"},\"view_template\":{\"type\":\"string\",\"description\":\"Ten View Template, mac dinh 'HT-4-MBKC-Móng'\"},\"auto_mark\":{\"type\":\"boolean\",\"description\":\"Tu dong danh so P1..Pn cho coc (mac dinh true)\"},\"draw_property_boundary\":{\"type\":\"boolean\",\"description\":\"Ve duong ranh dat bao quanh (mac dinh true)\"},\"place_material_notes\":{\"type\":\"boolean\",\"description\":\"Dat khung Ghi chu thiet ke va luc ep coc Pmin/Pmax o goc duoi-trai Sheet (mac dinh true)\"},\"sheet_prefix\":{\"type\":\"string\",\"description\":\"So hieu Sheet, mac dinh 'KC-02'\"},\"sheet_title_prefix\":{\"type\":\"string\",\"description\":\"Ten Sheet, mac dinh 'MẶT BẰNG ĐỊNH VỊ CỌC'\"}}}", RequiresTransaction = false)]
	public static void MaGCi3XcVuG(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		object_1 = ((object_1 == null) ? new JObject() : ((JObject)((JToken)object_1).DeepClone()));
		((JObject)object_1)["preset"] = "pile_layout_plan";
		NVdCiJ9dtpE(object_1, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_workflow_foundation_layout_plans", "Quy trinh 1-click hoan thien Mat bang dinh vi mong va giang mong (TL 1:75) va dan Sheet (co bang UI CheckBox xac nhan View, Bang thong ke, Ghi chu co san): (1) Tu dong danh Mark Dai mong (M1, M2...) va Giang mong (GM1..GM4); (2) Tao/lay View mat bang dinh vi mong, gan ty le 1:75 va ap View Template; (3) Dim he luoi 4 canh; (4) Dim lech tam tung dai mong (250|550 x 850) + Chuoi dim ngang noi bo xuyen qua cac giang mong doc (250|1750|350...); (5) Tag dai mong co Leader + Tag giang mong song song tung nhip; (6) Uu tien tai lai 2 bang Thong ke Mong (7.HT-THỐNG KÊ MÓNG) va Thong ke Dam mong (5.HT-THỐNG KÊ DẦM MÓNG) + khung 'VẬT LIỆU SỬ DỤNG' co san trong file len Sheet A3 (KC-03).", "{\"type\":\"object\",\"properties\":{\"show_confirm_ui\":{\"type\":\"boolean\",\"description\":\"Hien bang UI CheckBox de nguoi dung chon View, Bang thong ke, Ghi chu, Dim truoc khi chay (mac dinh false)\"},\"level_names\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Ten tang mong (bo trong = tu dong lay tang thap nhat).\"},\"view_name_prefix\":{\"type\":\"string\",\"description\":\"Ten View, mac dinh 'MẶT BẰNG ĐỊNH VỊ MÓNG'\"},\"scale\":{\"type\":\"integer\",\"description\":\"Ty le ban ve, mac dinh 75\"},\"view_template\":{\"type\":\"string\",\"description\":\"Ten View Template, mac dinh 'HT-4-MBKC-Móng'\"},\"auto_mark\":{\"type\":\"boolean\",\"description\":\"Tu dong gan Mark M1, M2 va GM1..GM4 (mac dinh true)\"},\"attach_schedule\":{\"type\":\"boolean\",\"description\":\"Dat 2 bang Thong ke Mong + Thong ke Dam mong len Sheet (mac dinh true)\"},\"place_material_notes\":{\"type\":\"boolean\",\"description\":\"Dat khung Vat lieu su dung goc duoi-trai Sheet (mac dinh true)\"},\"sheet_prefix\":{\"type\":\"string\",\"description\":\"So hieu Sheet, mac dinh 'KC-03'\"},\"sheet_title_prefix\":{\"type\":\"string\",\"description\":\"Ten Sheet, mac dinh 'MẶT BẰNG ĐỊNH VỊ MÓNG'\"}}}", RequiresTransaction = false)]
	public static void fSQCiZbCFTV(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		object_1 = ((object_1 == null) ? new JObject() : ((JObject)((JToken)object_1).DeepClone()));
		((JObject)object_1)["preset"] = "foundation_layout_plan";
		NVdCiJ9dtpE(object_1, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_workflow_column_layout_plans", "Quy trinh 1-click hoan thien Mat bang dinh vi cot cac tang va dan Sheet (co bang UI CheckBox xac nhan View, Bang thong ke, Ghi chu co san): (1) Tu dong gan Mark cot C1..C5; (2) Tao/lay View mat bang cac tang, gan ty le (mac dinh 1:75 hoac 1:70) va ap View Template; (3) Bat Bubble 4 phia & Dim luoi 4 canh; (4) Dim dinh vi cot thong minh 2 cap (cot lech truc: chuoi a|b + dim tong b_cot; cot trung mep truc: 1 dim b_cot); (5) Tag cot 2 dong (C1 / 200x400) ngay tren dinh cot; (6) Ve duong bien ranh gioi + Uu tien tai lai bang '4.HT-THỐNG KÊ CỘT' / 'CK-THỐNG KÊ CỘT' (goc tren-trai) + khung 'VẬT LIỆU SỬ DỤNG' co san trong file len Sheet A3 (KC-04-01, KC-04-02...).", "{\"type\":\"object\",\"properties\":{\"show_confirm_ui\":{\"type\":\"boolean\",\"description\":\"Hien bang UI CheckBox de nguoi dung chon View, Bang thong ke, Ghi chu, Dim truoc khi chay (mac dinh false)\"},\"level_names\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach ten tang (VD ['TẦNG 1','TẦNG 2','TẦNG 3','TẦNG MÁI']). Bo trong = tu dong lay tat ca tang tren mong.\"},\"view_name_prefix\":{\"type\":\"string\",\"description\":\"Tien to ten View, mac dinh 'MẶT BẰNG ĐỊNH VỊ CỘT - '\"},\"scale\":{\"type\":\"integer\",\"description\":\"Ty le ban ve, mac dinh 75\"},\"view_template\":{\"type\":\"string\",\"description\":\"Ten View Template, mac dinh 'HT-4-MBKC-Cột Vách'\"},\"auto_mark\":{\"type\":\"boolean\",\"description\":\"Tu dong gan Mark C1..C5 cho cot (mac dinh true)\"},\"dim_grids\":{\"type\":\"boolean\",\"description\":\"Tu dong dim he luoi truc 4 phia (mac dinh true)\"},\"dim_columns\":{\"type\":\"boolean\",\"description\":\"Tu dong dim dinh vi cot 2 cap (mac dinh true)\"},\"tag_columns\":{\"type\":\"boolean\",\"description\":\"Tu dong gan Tag cot (mac dinh true)\"},\"draw_property_boundary\":{\"type\":\"boolean\",\"description\":\"Ve duong bien ranh gioi quanh he cot (mac dinh true)\"},\"crop_margin_mm\":{\"type\":\"number\",\"description\":\"Le CropBox quanh he luoi (mm), mac dinh 1350\"},\"annotation_crop_mm\":{\"type\":\"number\",\"description\":\"Le Annotation Crop tren giay (mm), mac dinh 3\"},\"pack_sheets\":{\"type\":\"boolean\",\"description\":\"Tu dong dan cac View vao Sheet (mac dinh true)\"},\"sheet_prefix\":{\"type\":\"string\",\"description\":\"Tien to so hieu Sheet, mac dinh 'KC-04'\"},\"sheet_title_prefix\":{\"type\":\"string\",\"description\":\"Tien to ten Sheet, mac dinh 'MẶT BẰNG ĐỊNH VỊ CỘT'\"},\"views_per_sheet\":{\"type\":\"integer\",\"description\":\"So view tren 1 to Sheet, mac dinh 1 (hoac 2)\"},\"attach_schedule\":{\"type\":\"boolean\",\"description\":\"Dat Bang Thong ke Cot o goc tren-trai Sheet (mac dinh true)\"},\"place_material_notes\":{\"type\":\"boolean\",\"description\":\"Dat khung VẬT LIỆU SỬ DỤNG o goc duoi-trai Sheet (mac dinh true)\"},\"attach_legend_contains\":{\"type\":\"string\",\"description\":\"Ten Legend/Drafting ghi chu can keo vao Sheet (tuy chon)\"}}}", RequiresTransaction = false)]
	public static void qwGCiPPIPIa(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		object_1 = ((object_1 != null) ? ((JObject)((JToken)object_1).DeepClone()) : new JObject());
		((JObject)object_1)["preset"] = "column_layout_plan";
		NVdCiJ9dtpE(object_1, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_workflow_structural_floor_plans", "Quy trinh 1-click hoan thien Mat bang ket cau Dam - San cac tang va dan Sheet (co bang UI CheckBox xac nhan View, Bang thong ke, Ghi chu co san): (1) Tu dong gan Mark dam theo tang (D2-1..D2-10) va san (S1); (2) Tao/lay View mat bang ket cau cac tang, gan ty le 1:70 va ap View Template; (3) Dim he luoi 4 canh; (4) Chuoi dim chi tiet 4 bien (be rong cot/dam + nhip thong thuy + console) + Chuoi dim doc noi bo o san xuyen qua cac dam phu ngang; (5) Ghi nhan Tag dam song song tren TUNG NHIP (D2-5-200x400); (6) Dat ky hieu 2D o san (FL +3.550 / Hs=100) + Ve chu X lo mo cau thang/gieng troi; (7) Uu tien tai lai bang '8.HT-THỐNG KÊ DẦM' / '8.BS-THỐNG KÊ DẦM' (goc tren-trai) + khung 'VẬT LIỆU SỬ DỤNG' co san trong file len Sheet A3 (KC-05-01, KC-05-02...).", "{\"type\":\"object\",\"properties\":{\"show_confirm_ui\":{\"type\":\"boolean\",\"description\":\"Hien bang UI CheckBox de nguoi dung chon View, Bang thong ke, Ghi chu, Dim truoc khi chay (mac dinh false)\"},\"level_names\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach ten tang. Bo trong = tu dong lay tat ca tang tren mong.\"},\"view_name_prefix\":{\"type\":\"string\",\"description\":\"Tien to ten View, mac dinh 'MẶT BẰNG KẾT CẤU - '\"},\"scale\":{\"type\":\"integer\",\"description\":\"Ty le ban ve, mac dinh 70\"},\"view_template\":{\"type\":\"string\",\"description\":\"Ten View Template, mac dinh 'HT-4-MBKC-Dầm Sàn'\"},\"auto_mark\":{\"type\":\"boolean\",\"description\":\"Tu dong gan Mark D{Tang}-{So} cho dam va san (mac dinh true)\"},\"dim_grids\":{\"type\":\"boolean\",\"description\":\"Tu dong dim he luoi truc 4 phia (mac dinh true)\"},\"dim_beams_slabs\":{\"type\":\"boolean\",\"description\":\"Tu dong tao chuoi dim thong thuy 4 bien va chuoi dim doc xuyen dam phu (mac dinh true)\"},\"tag_beams\":{\"type\":\"boolean\",\"description\":\"Tu dong gan Tag dam song song tren tung nhip (mac dinh true)\"},\"place_slab_symbols\":{\"type\":\"boolean\",\"description\":\"Tu dong dat ky hieu 2D o san (FL +3.550 / Hs=100) va ve chu X lo mo (mac dinh true)\"},\"slab_symbol_family\":{\"type\":\"string\",\"description\":\"Ten Family 2D ky hieu o san (tuy chon)\"},\"crop_margin_mm\":{\"type\":\"number\",\"description\":\"Le CropBox quanh he luoi (mm), mac dinh 1350\"},\"annotation_crop_mm\":{\"type\":\"number\",\"description\":\"Le Annotation Crop tren giay (mm), mac dinh 3\"},\"pack_sheets\":{\"type\":\"boolean\",\"description\":\"Tu dong dan cac View vao Sheet (mac dinh true)\"},\"sheet_prefix\":{\"type\":\"string\",\"description\":\"Tien to so hieu Sheet, mac dinh 'KC-05'\"},\"sheet_title_prefix\":{\"type\":\"string\",\"description\":\"Tien to ten Sheet, mac dinh 'MẶT BẰNG KẾT CẤU'\"},\"views_per_sheet\":{\"type\":\"integer\",\"description\":\"So view tren 1 to Sheet, mac dinh 1 (hoac 2)\"},\"attach_schedule\":{\"type\":\"boolean\",\"description\":\"Dat Bang Thong ke Dam o goc tren-trai Sheet (mac dinh true)\"},\"schedule_name\":{\"type\":\"string\",\"description\":\"Ten bang thong ke cau kien, mac dinh '8.HT-THỐNG KÊ DẦM'\"},\"place_material_notes\":{\"type\":\"boolean\",\"description\":\"Dat khung VẬT LIỆU SỬ DỤNG o goc duoi-trai Sheet (mac dinh true)\"},\"attach_legend_contains\":{\"type\":\"string\",\"description\":\"Ten Legend/Drafting ghi chu 2D ky hieu dam san can keo vao Sheet (tuy chon)\"}}}", RequiresTransaction = false)]
	public static void aX0CiRq08GG(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		object_1 = ((object_1 == null) ? new JObject() : ((JObject)((JToken)object_1).DeepClone()));
		((JObject)object_1)["preset"] = "structural_floor_plan";
		NVdCiJ9dtpE(object_1, uiapplication_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_run_drawing_workflow", "Bo dieu phoi Pipeline 7 Khoi Lap Ghep (DrawingWorkflowEngine) thuc thi tron goi 1 cong viec lap ban ve trong 1 TransactionGroup duy nhat. Ho tro preset: 'pile_layout_plan' | 'foundation_layout_plan' | 'column_layout_plan' | 'structural_floor_plan' hoac tuy bien tung khoi (Step1..Step7) kem UI xac nhan.", "{\"type\":\"object\",\"properties\":{\"show_confirm_ui\":{\"type\":\"boolean\",\"description\":\"Hien bang UI CheckBox xac nhan truoc khi chay (mac dinh false)\"},\"preset\":{\"type\":\"string\",\"description\":\"pile_layout_plan | foundation_layout_plan | column_layout_plan | structural_floor_plan\"},\"level_names\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"view_name_prefix\":{\"type\":\"string\"},\"scale\":{\"type\":\"integer\"},\"view_template\":{\"type\":\"string\"},\"clear_existing_2d\":{\"type\":\"boolean\"},\"auto_mark\":{\"type\":\"boolean\"},\"dim_grids\":{\"type\":\"boolean\"},\"dim_elements_mode\":{\"type\":\"string\",\"description\":\"none | piles | foundations | columns | secondary_beams | all\"},\"tag_piles\":{\"type\":\"boolean\"},\"tag_columns\":{\"type\":\"boolean\"},\"tag_beams\":{\"type\":\"boolean\"},\"tag_foundations\":{\"type\":\"boolean\"},\"place_slab_symbols\":{\"type\":\"boolean\"},\"draw_property_boundary\":{\"type\":\"boolean\"},\"draw_opening_crosses\":{\"type\":\"boolean\"},\"place_material_notes\":{\"type\":\"boolean\"},\"slab_symbol_family\":{\"type\":\"string\"},\"crop_margin_mm\":{\"type\":\"number\"},\"annotation_crop_mm\":{\"type\":\"number\"},\"pack_sheets\":{\"type\":\"boolean\"},\"sheet_prefix\":{\"type\":\"string\"},\"sheet_title_prefix\":{\"type\":\"string\"},\"views_per_sheet\":{\"type\":\"integer\"},\"attach_schedule\":{\"type\":\"boolean\"},\"schedule_category\":{\"type\":\"string\"},\"schedule_name\":{\"type\":\"string\"},\"attach_legend_contains\":{\"type\":\"string\"}}}", RequiresTransaction = false)]
	public static void NVdCiJ9dtpE(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			object_1 = object_1 ?? new JObject();
			DQxyJVPgHTCyj3qoN543 dQxyJVPgHTCyj3qoN = DQxyJVPgHTCyj3qoN543.EJ0PgUWMrJo(object_1);
			gUICibl6gH4(document_0, dQxyJVPgHTCyj3qoN, out var bool_);
			if (bool_)
			{
				mcpToolResult_0.Data["cancelled"] = true;
				mcpToolResult_0.Data["message"] = "Nguoi dung da huy thao tac tren bang xac nhan UI.";
				mcpToolResult_0.Error = "Da huy boi nguoi dung.";
				mcpToolResult_0.Success = false;
				return;
			}
			Sx20iwPguZDi1fiPaOdk sx20iwPguZDi1fiPaOdk = new Sx20iwPguZDi1fiPaOdk(document_0, uiapplication_0, dQxyJVPgHTCyj3qoN);
			bjiCi7kcvkq(document_0);
			using (TransactionGroup transactionGroup = new TransactionGroup(document_0, "MCP Workflow: " + dQxyJVPgHTCyj3qoN.cFlPgCARLBl))
			{
				transactionGroup.Start();
				try
				{
					using (Transaction transaction = new Transaction(document_0, "DrawingWorkflowEngine Execute"))
					{
						FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
						failureHandlingOptions.SetFailuresPreprocessor(new McpFailuresPreprocessor());
						transaction.SetFailureHandlingOptions(failureHandlingOptions);
						transaction.Start();
						eGXCiGgsVv7(sx20iwPguZDi1fiPaOdk);
						TTVCihTWPFS(sx20iwPguZDi1fiPaOdk);
						if (dQxyJVPgHTCyj3qoN.BiqPgjR6CnD)
						{
							IpqCiwhJ2jS(sx20iwPguZDi1fiPaOdk);
						}
						if (dQxyJVPgHTCyj3qoN.z7JPgmOZj7J)
						{
							J6BCiQH6kYI(sx20iwPguZDi1fiPaOdk);
						}
						if (!string.Equals(dQxyJVPgHTCyj3qoN.pbCPgNAfHc1, "none", StringComparison.OrdinalIgnoreCase))
						{
							f1ACi6YCpju(sx20iwPguZDi1fiPaOdk);
						}
						NA2CirgXNwQ(sx20iwPguZDi1fiPaOdk);
						if (dQxyJVPgHTCyj3qoN.pPLPgPkrM9G || dQxyJVPgHTCyj3qoN.nNvPgRKs1ur || dQxyJVPgHTCyj3qoN.iXsPgJ0f6eZ || !string.IsNullOrWhiteSpace(dQxyJVPgHTCyj3qoN.NhuPgyOYTAb) || dQxyJVPgHTCyj3qoN.v5tPgS1OcJ6 > 0L)
						{
							zrpCiX31B9k(sx20iwPguZDi1fiPaOdk);
						}
						if (dQxyJVPgHTCyj3qoN.AttachSchedule || dQxyJVPgHTCyj3qoN.AttachSecondarySchedule)
						{
							t4JCi0i42Ry(sx20iwPguZDi1fiPaOdk);
						}
						if (dQxyJVPgHTCyj3qoN.dbGPg6mCKxd)
						{
							yt6CifdHSlJ(sx20iwPguZDi1fiPaOdk);
						}
						document_0.Regenerate();
						transaction.Commit();
					}
					transactionGroup.Assimilate();
				}
				catch (Exception ex)
				{
					transactionGroup.RollBack();
					mcpToolResult_0.Error = "Loi trong DrawingWorkflowEngine: " + ex.Message;
					return;
				}
			}
			mcpToolResult_0.Data["preset"] = dQxyJVPgHTCyj3qoN.cFlPgCARLBl;
			mcpToolResult_0.Data["views_processed"] = sx20iwPguZDi1fiPaOdk.p62PanlOOTg;
			mcpToolResult_0.Data["sheets_processed"] = sx20iwPguZDi1fiPaOdk.HmVPasKbDdd;
			mcpToolResult_0.Data["stats"] = new JObject
			{
				["views_count"] = sx20iwPguZDi1fiPaOdk.EOpPgghM9tu.Count,
				["grid_dims_created"] = sx20iwPguZDi1fiPaOdk.RsaPgd6XWeb,
				["element_dims_created"] = sx20iwPguZDi1fiPaOdk.rmHPgpDU5S7,
				["tags_created"] = sx20iwPguZDi1fiPaOdk.uyHPgtGpWE9,
				["symbols_2d_created"] = sx20iwPguZDi1fiPaOdk.UeiPgzFaBha,
				["marks_assigned"] = sx20iwPguZDi1fiPaOdk.oWSPaVRWZWG,
				["schedules_ready"] = sx20iwPguZDi1fiPaOdk.GY2PgF0gNGT.Count,
				["sheets_composed"] = sx20iwPguZDi1fiPaOdk.tAtPgY561TJ.Count
			};
			mcpToolResult_0.Data["step_logs"] = sx20iwPguZDi1fiPaOdk.sITPaHZSvs3;
			mcpToolResult_0.Data["warnings"] = sx20iwPguZDi1fiPaOdk.Warnings;
			mcpToolResult_0.Data["message"] = $"Hoan tat quy trinh '{dQxyJVPgHTCyj3qoN.cFlPgCARLBl}' trong 1 lenh: {sx20iwPguZDi1fiPaOdk.EOpPgghM9tu.Count} View, {sx20iwPguZDi1fiPaOdk.RsaPgd6XWeb} Dim luoi, {sx20iwPguZDi1fiPaOdk.rmHPgpDU5S7} Dim dinh vi, {sx20iwPguZDi1fiPaOdk.uyHPgtGpWE9} Tag, {sx20iwPguZDi1fiPaOdk.UeiPgzFaBha} Ky hieu 2D, {sx20iwPguZDi1fiPaOdk.tAtPgY561TJ.Count} Sheet.";
			mcpToolResult_0.Success = sx20iwPguZDi1fiPaOdk.EOpPgghM9tu.Count > 0;
			if (!mcpToolResult_0.Success)
			{
				mcpToolResult_0.Error = "Khong tim thay hoac khong tao duoc View nao cho cac tang yeu cau.";
			}
		}
		catch (Exception ex2)
		{
			mcpToolResult_0.Error = "Loi thuc thi revit_run_drawing_workflow: " + ex2.Message;
		}
	}

	[McpToolAttribute("revit_execute_workflow", "Chay mot chuoi nhieu buoc lenh MCP (steps: [{id, action, params}]) trong CUNG 1 IExternalEvent va 1 TransactionGroup duy nhat (1 lan Undo). Ho tro tham chieu ket qua buoc truoc bang cu phap '$stepId.field' trong params.", "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\",\"description\":\"Ten quy trinh (hien trong Undo)\"},\"stop_on_error\":{\"type\":\"boolean\",\"description\":\"Dung ngay neu 1 buoc loi (mac dinh true)\"},\"rollback_on_error\":{\"type\":\"boolean\",\"description\":\"Hoan tac toan bo neu co buoc loi (mac dinh false)\"},\"steps\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"id\":{\"type\":\"string\"},\"action\":{\"type\":\"string\"},\"params\":{\"type\":\"object\"}},\"required\":[\"action\"]}}},\"required\":[\"steps\"]}", RequiresTransaction = false)]
	public static void lAICiDVNHcM(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (((JObject)object_1)?["steps"] is JArray { Count: not 0 } jArray)
			{
				string transGroupName = ((JToken)object_1).Value<string>((object)"name") ?? "MCP Batch Workflow";
				bool flag = ((JToken)object_1).Value<bool?>((object)"stop_on_error") ?? true;
				bool valueOrDefault = ((JToken)object_1).Value<bool?>((object)"rollback_on_error") == true;
				Dictionary<string, JObject> dictionary = new Dictionary<string, JObject>(StringComparer.OrdinalIgnoreCase);
				JArray jArray2 = new JArray();
				int num = 0;
				int num2 = 0;
				using (TransactionGroup transactionGroup = new TransactionGroup(document_0, transGroupName))
				{
					transactionGroup.Start();
					try
					{
						for (int i = 0; i < jArray.Count; i++)
						{
							if (!(jArray[i] is JObject jObject))
							{
								continue;
							}
							string text = jObject.Value<string>("id") ?? ("step_" + (i + 1));
							string text2 = jObject.Value<string>("action");
							if (string.IsNullOrWhiteSpace(text2) || string.Equals(text2, "revit_execute_workflow", StringComparison.OrdinalIgnoreCase))
							{
								continue;
							}
							JObject jObject2 = (B1wCiFHquXe((jObject["params"] as JObject) ?? new JObject(), dictionary) as JObject) ?? new JObject();
							McpToolResult mcpToolResult = McpToolDispatcher.MmYLaqNMBoq(new McpCommand
							{
								RequestId = text,
								Action = text2,
								Params = jObject2
							}, uiapplication_0);
							JObject jObject3 = new JObject
							{
								["id"] = text,
								["action"] = text2,
								["success"] = mcpToolResult.Success
							};
							if (mcpToolResult.Data != null)
							{
								jObject3["data"] = mcpToolResult.Data;
								dictionary[text] = mcpToolResult.Data;
								dictionary["prev"] = mcpToolResult.Data;
							}
							if (!string.IsNullOrEmpty(mcpToolResult.Error))
							{
								jObject3["error"] = mcpToolResult.Error;
							}
							jArray2.Add(jObject3);
							if (!mcpToolResult.Success)
							{
								num2++;
								if (flag)
								{
									break;
								}
							}
							else
							{
								num++;
							}
						}
						if ((num2 > 0) & valueOrDefault)
						{
							transactionGroup.RollBack();
						}
						else
						{
							transactionGroup.Assimilate();
						}
					}
					catch (Exception ex)
					{
						transactionGroup.RollBack();
						mcpToolResult_0.Error = "Loi khi chay chuoi steps: " + ex.Message;
						return;
					}
				}
				mcpToolResult_0.Data["steps_total"] = jArray.Count;
				mcpToolResult_0.Data["steps_succeeded"] = num;
				mcpToolResult_0.Data["steps_failed"] = num2;
				mcpToolResult_0.Data["results"] = jArray2;
				mcpToolResult_0.Data["message"] = $"Da chay {num}/{jArray.Count} buoc thanh cong (loi: {num2}).";
				mcpToolResult_0.Success = num > 0 && !((num2 > 0) & valueOrDefault);
				if (!mcpToolResult_0.Success && string.IsNullOrEmpty(mcpToolResult_0.Error))
				{
					mcpToolResult_0.Error = "Quy trinh that bai hoac da bi rollback.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Thieu danh sach steps[].";
			}
		}
		catch (Exception ex2)
		{
			mcpToolResult_0.Error = "Loi revit_execute_workflow: " + ex2.Message;
		}
	}

	private static void gUICibl6gH4(Document document_0, object object_1, out bool bool_0)
	{
		bool_0 = false;
		List<Level> list = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		List<View> source = new FilteredElementCollector(document_0).OfClass(typeof(View)).Cast<View>().ToList();
		List<ViewPlan> list_ = (from v in source.OfType<ViewPlan>()
			where !v.IsTemplate
			select v).ToList();
		List<View> list2 = (from v in source
			where v.IsTemplate
			orderby v.Name
			select v).ToList();
		List<View> list3 = (from v in source.Where((View v) =>
			{
				if (v.IsTemplate)
				{
					return false;
				}
				return v.ViewType == ViewType.Legend || v.ViewType == ViewType.DraftingView;
			})
			orderby v.Name
			select v).ToList();
		List<ViewSchedule> list4 = (from ViewSchedule s in new FilteredElementCollector(document_0).OfClass(typeof(ViewSchedule))
			where !s.IsTemplate && !s.Name.StartsWith("<", StringComparison.OrdinalIgnoreCase)
			orderby s.Name
			select s).ToList();
		List<ViewSheet> list5 = (from ViewSheet s in new FilteredElementCollector(document_0).OfClass(typeof(ViewSheet))
			orderby s.SheetNumber
			select s).ToList();
		List<FamilySymbol> list6 = (from FamilySymbol s in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol))
			orderby s.Name
			select s).ToList();
		HashSet<long> hashSet = new HashSet<long>();
		if (((DQxyJVPgHTCyj3qoN543)object_1).t99PgiCNOte.Count <= 0)
		{
			if (((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl == "pile_layout_plan" || ((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl == "foundation_layout_plan")
			{
				Level level = list.FirstOrDefault((Level l) => dJHCidnjBaI(l.Name).Contains("mong") || dJHCidnjBaI(l.Name).Contains("found") || dJHCidnjBaI(l.Name).Contains("coc")) ?? list.FirstOrDefault();
				if (level != null)
				{
					hashSet.Add(level.Id.bqynAg4Pog4());
				}
			}
			else
			{
				foreach (Level item3 in list)
				{
					string text = dJHCidnjBaI(item3.Name);
					if (!text.Contains("mong") && !text.Contains("found") && !text.Contains("foot") && !text.Contains("coc"))
					{
						hashSet.Add(item3.Id.bqynAg4Pog4());
					}
				}
				if (hashSet.Count == 0 && list.Count > 0)
				{
					foreach (Level item4 in list)
					{
						hashSet.Add(item4.Id.bqynAg4Pog4());
					}
				}
			}
		}
		else
		{
			foreach (string iBSPa3yJrai in ((DQxyJVPgHTCyj3qoN543)object_1).t99PgiCNOte)
			{
				string qlsPaZXVPuZ = dJHCidnjBaI(iBSPa3yJrai);
				Level level2 = list.FirstOrDefault((Level l) => string.Equals(l.Name, iBSPa3yJrai, StringComparison.OrdinalIgnoreCase) || dJHCidnjBaI(l.Name) == qlsPaZXVPuZ || dJHCidnjBaI(l.Name).Contains(qlsPaZXVPuZ));
				if (level2 != null)
				{
					hashSet.Add(level2.Id.bqynAg4Pog4());
				}
			}
		}
		DrawingWorkflowConfirmViewModel model = new DrawingWorkflowConfirmViewModel
		{
			Preset = ((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl,
			ViewNamePrefix = ((DQxyJVPgHTCyj3qoN543)object_1).ViewNamePrefix,
			Scale = ((DQxyJVPgHTCyj3qoN543)object_1).Scale,
			AutoMarkElements = ((DQxyJVPgHTCyj3qoN543)object_1).z7JPgmOZj7J,
			DimGridLines = ((DQxyJVPgHTCyj3qoN543)object_1).BiqPgjR6CnD,
			DimStructuralDetails = !string.Equals(((DQxyJVPgHTCyj3qoN543)object_1).pbCPgNAfHc1, "none", StringComparison.OrdinalIgnoreCase),
			TagStructuralElements = (((DQxyJVPgHTCyj3qoN543)object_1).erSPgcNyjWB || ((DQxyJVPgHTCyj3qoN543)object_1).UyVPgT9Qo0Z || ((DQxyJVPgHTCyj3qoN543)object_1).VYnPg3LCDyc || ((DQxyJVPgHTCyj3qoN543)object_1).UsQPgZcK0cy),
			Place2DSymbols = (((DQxyJVPgHTCyj3qoN543)object_1).pPLPgPkrM9G || ((DQxyJVPgHTCyj3qoN543)object_1).nNvPgRKs1ur || ((DQxyJVPgHTCyj3qoN543)object_1).iXsPgJ0f6eZ),
			AttachSchedule = ((DQxyJVPgHTCyj3qoN543)object_1).AttachSchedule,
			AttachSecondarySchedule = ((DQxyJVPgHTCyj3qoN543)object_1).AttachSecondarySchedule,
			PlaceMaterialNotes = ((DQxyJVPgHTCyj3qoN543)object_1).PlaceMaterialNotes,
			ComposeSheet = ((DQxyJVPgHTCyj3qoN543)object_1).dbGPg6mCKxd,
			SheetPrefix = ((DQxyJVPgHTCyj3qoN543)object_1).SheetPrefix,
			SheetTitlePrefix = ((DQxyJVPgHTCyj3qoN543)object_1).SheetTitlePrefix,
			ViewsPerSheet = ((DQxyJVPgHTCyj3qoN543)object_1).ViewsPerSheet
		};
		if (!(((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl == "pile_layout_plan"))
		{
			if (!(((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl == "foundation_layout_plan"))
			{
				if (!(((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl == "column_layout_plan"))
				{
					model.PresetTitle = "XÁC NHẬN LẬP MẶT BẰNG KẾT CẤU DẦM - SÀN (TL 1:70)";
					model.PresetSubtitle = "Chọn các tầng, Bảng thống kê Dầm có sẵn (8.HT-THỐNG KÊ DẦM), ký hiệu sàn FL/Hs và Khung Vật liệu.";
					model.DetailDimLabel = "Tạo chuỗi Dim chi tiết 4 biên (Gối cột + Nhịp thông thủy) & chuỗi Dim dọc xuyên qua dầm phụ";
					model.DetailTagLabel = "Gắn Tag dầm song song trên TỪNG NHỊP (D2-5-200x400)";
				}
				else
				{
					model.PresetTitle = "XÁC NHẬN LẬP MẶT BẰNG ĐỊNH VỊ CỘT CÁC TẦNG (TL 1:75)";
					model.PresetSubtitle = "Chọn các tầng, Bảng thống kê Cột có sẵn (4.HT-THỐNG KÊ CỘT) và Khung Vật liệu sử dụng.";
					model.DetailDimLabel = "Tạo Dim định vị cột 2 cấp thông minh (a|b + Tổng bề rộng cột cho cột lệch trục)";
					model.DetailTagLabel = "Gắn Tag cột 2 dòng (C1 / 200x400) ngay phía trên đỉnh mỗi cột";
				}
			}
			else
			{
				model.PresetTitle = "XÁC NHẬN LẬP MẶT BẰNG ĐỊNH VỊ MÓNG & GIẰNG MÓNG (TL 1:75)";
				model.PresetSubtitle = "Chọn tầng móng, Bảng thống kê Móng + Dầm móng có sẵn trong file và Khung Vật liệu sử dụng.";
				model.DetailDimLabel = "Tạo Dim lệch tâm từng đài móng (250|550 x 850) & chuỗi Dim ngang xuyên qua các giằng móng dọc";
				model.DetailTagLabel = "Gắn Tag đài móng (M1, M2 có Leader) và Tag giằng móng (GM1..GM4 song song từng nhịp)";
			}
		}
		else
		{
			model.PresetTitle = "XÁC NHẬN LẬP MẶT BẰNG ĐỊNH VỊ CỌC (TL 1:75)";
			model.PresetSubtitle = "Chọn tầng móng, quy cách Dim/Tag cọc P1..Pn, Bảng thống kê và Khung ghi chú ép cọc.";
			model.DetailDimLabel = "Tạo 4 chuỗi Dim liên tục kết hợp Trục lưới và Tim cọc (đo độ lệch tâm & khoảng cách cọc)";
			model.DetailTagLabel = "Tự động gắn Tag tên cọc (P1..Pn) ở góc trên-phải mỗi tim cọc";
		}
		foreach (Level item5 in list)
		{
			long num = item5.Id.bqynAg4Pog4();
			ViewPlan viewPlan = w4TCivyqKog(list_, item5, ((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl, ((DQxyJVPgHTCyj3qoN543)object_1).ViewNamePrefix, hashSet.Count);
			double num2 = Math.Round(item5.Elevation * 0.3048, 2);
			string arg = ((num2 < 0.0) ? "" : "+");
			WorkflowLevelItem item = new WorkflowLevelItem(() =>
			{
				model.I8RLo58oPf4();
			})
			{
				LevelId = num,
				LevelName = item5.Name,
				ElevationMm = Math.Round(item5.Elevation * 304.8),
				ElevationDisplay = $"({arg}{num2:0.00}m)",
				ExistingViewId = ((viewPlan != null) ? viewPlan.Id.bqynAg4Pog4() : (-1L)),
				ExistingViewName = viewPlan?.Name,
				ViewStatusText = ((viewPlan != null) ? $"[Dùng lại View có sẵn] {viewPlan.Name}" : $"[Tạo View mới] {((DQxyJVPgHTCyj3qoN543)object_1).ViewNamePrefix}{item5.Name}"),
				IsSelected = hashSet.Contains(num)
			};
			model.Levels.Add(item);
		}
		model.ViewTemplates.Add(new WorkflowViewTemplateOption
		{
			Id = -1L,
			Name = "",
			DisplayName = "[Không áp View Template]"
		});
		WorkflowViewTemplateOption selectedViewTemplate = model.ViewTemplates[0];
		string text2 = dJHCidnjBaI(((DQxyJVPgHTCyj3qoN543)object_1).A0rPgMuNhFS ?? "");
		foreach (View item6 in list2)
		{
			WorkflowViewTemplateOption workflowViewTemplateOption2 = new WorkflowViewTemplateOption
			{
				Id = item6.Id.bqynAg4Pog4(),
				Name = item6.Name,
				DisplayName = $"[Template có sẵn] {item6.Name}"
			};
			model.ViewTemplates.Add(workflowViewTemplateOption2);
			if (!string.IsNullOrEmpty(text2) && (string.Equals(item6.Name, ((DQxyJVPgHTCyj3qoN543)object_1).A0rPgMuNhFS, StringComparison.OrdinalIgnoreCase) || dJHCidnjBaI(item6.Name) == text2 || dJHCidnjBaI(item6.Name).Contains(text2)))
			{
				selectedViewTemplate = workflowViewTemplateOption2;
			}
		}
		model.SelectedViewTemplate = selectedViewTemplate;
		string string_;
		if (((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl == "pile_layout_plan")
		{
			string_ = "pile";
		}
		else if (((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl == "foundation_layout_plan")
		{
			string_ = "foundation";
		}
		else
		{
			string_ = ((!(((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl == "column_layout_plan")) ? "beam" : "column");
		}
		string string_2 = ((!(((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl == "foundation_layout_plan")) ? "slab" : "foundation_beam");
		ViewSchedule ekOPajLWQmk = g7NCiBXC2EX(list4, ((DQxyJVPgHTCyj3qoN543)object_1).AW4Pg2dTlQF, string_);
		ViewSchedule XVYPaNiO2aB = g7NCiBXC2EX(list4, ((DQxyJVPgHTCyj3qoN543)object_1).WNLPgIJg5IH, string_2);
		foreach (ViewSchedule item7 in list4)
		{
			long scheduleId = item7.Id.bqynAg4Pog4();
			model.PrimaryScheduleChoices.Add(new ScheduleOption
			{
				ScheduleId = scheduleId,
				RawScheduleName = item7.Name,
				CategoryKey = ((DQxyJVPgHTCyj3qoN543)object_1).vsAPg0sKdHB,
				DisplayName = $"[Có sẵn trong file] {item7.Name}"
			});
			model.SecondaryScheduleChoices.Add(new ScheduleOption
			{
				ScheduleId = scheduleId,
				RawScheduleName = item7.Name,
				CategoryKey = "beam",
				DisplayName = $"[Có sẵn trong file] {item7.Name}"
			});
		}
		ScheduleOption scheduleOption = new ScheduleOption
		{
			ScheduleId = -1L,
			RawScheduleName = ((DQxyJVPgHTCyj3qoN543)object_1).AW4Pg2dTlQF,
			CategoryKey = ((DQxyJVPgHTCyj3qoN543)object_1).vsAPg0sKdHB,
			DisplayName = $"[+ Tạo bảng mới nếu chưa có] {((DQxyJVPgHTCyj3qoN543)object_1).AW4Pg2dTlQF}"
		};
		model.PrimaryScheduleChoices.Add(scheduleOption);
		string text3 = (string.IsNullOrWhiteSpace(((DQxyJVPgHTCyj3qoN543)object_1).WNLPgIJg5IH) ? "5.HT-THỐNG KÊ DẦM MÓNG" : ((DQxyJVPgHTCyj3qoN543)object_1).WNLPgIJg5IH);
		ScheduleOption scheduleOption2 = new ScheduleOption
		{
			ScheduleId = -1L,
			RawScheduleName = text3,
			CategoryKey = "beam",
			DisplayName = $"[+ Tạo bảng mới nếu chưa có] {text3}"
		};
		model.SecondaryScheduleChoices.Add(scheduleOption2);
		model.SelectedPrimarySchedule = ((ekOPajLWQmk == null) ? scheduleOption : model.PrimaryScheduleChoices.FirstOrDefault((ScheduleOption x) => x.ScheduleId == ekOPajLWQmk.Id.bqynAg4Pog4()));
		model.SelectedSecondarySchedule = ((XVYPaNiO2aB == null) ? scheduleOption2 : model.SecondaryScheduleChoices.FirstOrDefault((ScheduleOption x) => x.ScheduleId == XVYPaNiO2aB.Id.bqynAg4Pog4()));
		bool flag = ((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl == "pile_layout_plan";
		foreach (ViewSheet item8 in list5)
		{
			foreach (TextNote item9 in new FilteredElementCollector(document_0, item8.Id).OfClass(typeof(TextNote)).Cast<TextNote>().ToList())
			{
				string text4 = (item9.Text ?? "").Trim();
				string text5 = dJHCidnjBaI(text4);
				if (text5.Contains("vatlieusudung") || text5.Contains("thongsothietke") || text5.Contains("lucep") || text5.Contains("ghichu"))
				{
					string text6 = text4.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "GHI CHÚ";
					if (text6.Length > 38)
					{
						text6 = text6.Substring(0, 38) + "...";
					}
					model.NoteChoices.Add(new WorkflowSheetTarget
					{
						Mode = "existing_sheet_note",
						ElementOrViewId = item9.Id.bqynAg4Pog4(),
						SourceSheetId = item8.Id.bqynAg4Pog4(),
						RawName = text6,
						DisplayName = $"[Có sẵn trên Sheet {item8.SheetNumber}] {text6}"
					});
				}
			}
		}
		foreach (View item10 in list3)
		{
			long elementOrViewId = item10.Id.bqynAg4Pog4();
			WorkflowSheetTarget item2 = new WorkflowSheetTarget
			{
				Mode = "existing_legend",
				ElementOrViewId = elementOrViewId,
				RawName = item10.Name,
				DisplayName = string.Format("[{0} có sẵn] {1}", (item10.ViewType != ViewType.Legend) ? "Drafting" : "Legend", item10.Name)
			};
			model.NoteChoices.Add(item2);
			model.ExtraLegendChoices.Add(item2);
		}
		WorkflowSheetTarget workflowSheetTarget2 = new WorkflowSheetTarget
		{
			Mode = "create_new",
			ElementOrViewId = -1L,
			RawName = ((!flag) ? "VẬT LIỆU SỬ DỤNG" : "GHI CHÚ THÔNG SỐ CỌC"),
			DisplayName = (flag ? "[+ Tạo mới] Khung GHI CHÚ THÔNG SỐ & LỰC ÉP CỌC chuẩn" : "[+ Tạo mới] Khung VẬT LIỆU SỬ DỤNG (B20, CB400-V, abv) chuẩn")
		};
		model.NoteChoices.Add(workflowSheetTarget2);
		WorkflowSheetTarget workflowSheetTarget3 = null;
		workflowSheetTarget3 = ((!flag) ? (model.NoteChoices.FirstOrDefault((WorkflowSheetTarget n) => n.Mode == "existing_sheet_note" && dJHCidnjBaI(n.RawName).Contains("vatlieu")) ?? model.NoteChoices.FirstOrDefault((WorkflowSheetTarget n) => n.Mode == "existing_legend" && dJHCidnjBaI(n.RawName).Contains("vatlieu"))) : (model.NoteChoices.FirstOrDefault((WorkflowSheetTarget n) =>
		{
			if (!(n.Mode == "existing_sheet_note"))
			{
				return false;
			}
			return dJHCidnjBaI(n.RawName).Contains("coc") || dJHCidnjBaI(n.RawName).Contains("ghichu");
		}) ?? model.NoteChoices.FirstOrDefault((WorkflowSheetTarget n) => n.Mode == "existing_legend" && dJHCidnjBaI(n.RawName).Contains("coc"))));
		model.SelectedNoteChoice = workflowSheetTarget3 ?? workflowSheetTarget2;
		if (model.ExtraLegendChoices.Count > 0)
		{
			WorkflowSheetTarget workflowSheetTarget4 = null;
			if (!string.IsNullOrWhiteSpace(((DQxyJVPgHTCyj3qoN543)object_1).NhuPgyOYTAb))
			{
				string BmGPaROAy1v = dJHCidnjBaI(((DQxyJVPgHTCyj3qoN543)object_1).NhuPgyOYTAb);
				workflowSheetTarget4 = model.ExtraLegendChoices.FirstOrDefault((WorkflowSheetTarget x) => dJHCidnjBaI(x.RawName).Contains(BmGPaROAy1v));
				if (workflowSheetTarget4 != null)
				{
					model.AttachExtraLegend = true;
				}
			}
			model.SelectedExtraLegendChoice = workflowSheetTarget4 ?? model.ExtraLegendChoices[0];
		}
		WorkflowViewTemplateOption workflowViewTemplateOption3 = null;
		foreach (FamilySymbol item11 in list6)
		{
			string text7 = ((item11.Family == null) ? "" : item11.Family.Name);
			WorkflowViewTemplateOption workflowViewTemplateOption4 = new WorkflowViewTemplateOption
			{
				Id = item11.Id.bqynAg4Pog4(),
				Name = item11.Name,
				DisplayName = ((!string.IsNullOrEmpty(text7)) ? $"[Khung tên] {text7} : {item11.Name}" : $"[Khung tên] {item11.Name}")
			};
			model.TitleBlocks.Add(workflowViewTemplateOption4);
			if (workflowViewTemplateOption3 == null && dJHCidnjBaI(item11.Name).Contains("a3"))
			{
				workflowViewTemplateOption3 = workflowViewTemplateOption4;
			}
		}
		model.SelectedTitleBlock = workflowViewTemplateOption3 ?? model.TitleBlocks.FirstOrDefault();
		model.I8RLo58oPf4();
		if (((DQxyJVPgHTCyj3qoN543)object_1).pKtPgL0aKqq)
		{
			DrawingWorkflowConfirmWindow drawingWorkflowConfirmWindow = new DrawingWorkflowConfirmWindow(model);
			if (drawingWorkflowConfirmWindow.ShowDialog() != true || !drawingWorkflowConfirmWindow.IsConfirmed)
			{
				bool_0 = true;
				return;
			}
		}
		((DQxyJVPgHTCyj3qoN543)object_1).IC6Pge3cpw8 = (from l in model.Levels
			where l.IsSelected
			select l.LevelId).ToList();
		((DQxyJVPgHTCyj3qoN543)object_1).csgPgltJ3ct.Clear();
		foreach (WorkflowLevelItem item12 in model.Levels.Where((WorkflowLevelItem x) => x.IsSelected && x.ExistingViewId > 0L))
		{
			((DQxyJVPgHTCyj3qoN543)object_1).csgPgltJ3ct[item12.LevelId] = item12.ExistingViewId;
		}
		((DQxyJVPgHTCyj3qoN543)object_1).ViewNamePrefix = model.ViewNamePrefix ?? ((DQxyJVPgHTCyj3qoN543)object_1).ViewNamePrefix;
		((DQxyJVPgHTCyj3qoN543)object_1).Scale = Math.Max(1, model.Scale);
		if (model.SelectedViewTemplate != null)
		{
			((DQxyJVPgHTCyj3qoN543)object_1).XbIPg9gLgQ1 = model.SelectedViewTemplate.Id;
			((DQxyJVPgHTCyj3qoN543)object_1).A0rPgMuNhFS = model.SelectedViewTemplate.Name;
		}
		((DQxyJVPgHTCyj3qoN543)object_1).z7JPgmOZj7J = model.AutoMarkElements;
		((DQxyJVPgHTCyj3qoN543)object_1).BiqPgjR6CnD = model.DimGridLines;
		if (model.DimStructuralDetails)
		{
			if (string.Equals(((DQxyJVPgHTCyj3qoN543)object_1).pbCPgNAfHc1, "none", StringComparison.OrdinalIgnoreCase))
			{
				ref string pbCPgNAfHc = ref ((DQxyJVPgHTCyj3qoN543)object_1).pbCPgNAfHc1;
				string text8;
				if (((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl == "pile_layout_plan")
				{
					text8 = "piles";
				}
				else if (((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl == "foundation_layout_plan")
				{
					text8 = "foundations";
				}
				else
				{
					text8 = ((!(((DQxyJVPgHTCyj3qoN543)object_1).cFlPgCARLBl == "column_layout_plan")) ? "secondary_beams" : "columns");
				}
				pbCPgNAfHc = text8;
			}
		}
		else
		{
			((DQxyJVPgHTCyj3qoN543)object_1).pbCPgNAfHc1 = "none";
		}
		if (!model.TagStructuralElements)
		{
			((DQxyJVPgHTCyj3qoN543)object_1).erSPgcNyjWB = false;
			((DQxyJVPgHTCyj3qoN543)object_1).UyVPgT9Qo0Z = false;
			((DQxyJVPgHTCyj3qoN543)object_1).VYnPg3LCDyc = false;
			((DQxyJVPgHTCyj3qoN543)object_1).UsQPgZcK0cy = false;
		}
		if (!model.Place2DSymbols)
		{
			((DQxyJVPgHTCyj3qoN543)object_1).pPLPgPkrM9G = false;
			((DQxyJVPgHTCyj3qoN543)object_1).nNvPgRKs1ur = false;
			((DQxyJVPgHTCyj3qoN543)object_1).iXsPgJ0f6eZ = false;
		}
		((DQxyJVPgHTCyj3qoN543)object_1).AttachSchedule = model.AttachSchedule;
		if (model.SelectedPrimarySchedule != null)
		{
			((DQxyJVPgHTCyj3qoN543)object_1).n98PgX04n79 = model.SelectedPrimarySchedule.ScheduleId;
			if (!string.IsNullOrWhiteSpace(model.SelectedPrimarySchedule.RawScheduleName))
			{
				((DQxyJVPgHTCyj3qoN543)object_1).AW4Pg2dTlQF = model.SelectedPrimarySchedule.RawScheduleName;
			}
		}
		((DQxyJVPgHTCyj3qoN543)object_1).AttachSecondarySchedule = model.AttachSecondarySchedule;
		if (model.SelectedSecondarySchedule != null)
		{
			((DQxyJVPgHTCyj3qoN543)object_1).MVmPgf4WdrF = model.SelectedSecondarySchedule.ScheduleId;
			if (!string.IsNullOrWhiteSpace(model.SelectedSecondarySchedule.RawScheduleName))
			{
				((DQxyJVPgHTCyj3qoN543)object_1).WNLPgIJg5IH = model.SelectedSecondarySchedule.RawScheduleName;
			}
		}
		((DQxyJVPgHTCyj3qoN543)object_1).PlaceMaterialNotes = model.PlaceMaterialNotes;
		if (model.SelectedNoteChoice != null)
		{
			((DQxyJVPgHTCyj3qoN543)object_1).fv0PgDuCRSe = model.SelectedNoteChoice.Mode;
			((DQxyJVPgHTCyj3qoN543)object_1).CUHPgbWkjPG = model.SelectedNoteChoice.ElementOrViewId;
			((DQxyJVPgHTCyj3qoN543)object_1).XLSPgv56RkU = model.SelectedNoteChoice.SourceSheetId;
		}
		if (!model.AttachExtraLegend || model.SelectedExtraLegendChoice == null)
		{
			((DQxyJVPgHTCyj3qoN543)object_1).v5tPgS1OcJ6 = -1L;
		}
		else
		{
			((DQxyJVPgHTCyj3qoN543)object_1).v5tPgS1OcJ6 = model.SelectedExtraLegendChoice.ElementOrViewId;
		}
		((DQxyJVPgHTCyj3qoN543)object_1).dbGPg6mCKxd = model.ComposeSheet;
		if (model.SelectedTitleBlock != null)
		{
			((DQxyJVPgHTCyj3qoN543)object_1).cdFPgrnCcVG = model.SelectedTitleBlock.Id;
		}
		((DQxyJVPgHTCyj3qoN543)object_1).SheetPrefix = (model.SheetPrefix ?? ((DQxyJVPgHTCyj3qoN543)object_1).SheetPrefix).TrimEnd('-');
		((DQxyJVPgHTCyj3qoN543)object_1).SheetTitlePrefix = model.SheetTitlePrefix ?? ((DQxyJVPgHTCyj3qoN543)object_1).SheetTitlePrefix;
		((DQxyJVPgHTCyj3qoN543)object_1).ViewsPerSheet = Math.Max(1, model.ViewsPerSheet);
	}

	private static ViewPlan w4TCivyqKog(List<ViewPlan> list_0, Level level_0, string string_0, string string_1, int int_0)
	{
		string EebPab2F9oB = (((string_0 == "pile_layout_plan" || string_0 == "foundation_layout_plan") && int_0 <= 1 && !(string_1 ?? "").EndsWith("- ")) ? (string_1 ?? "").Trim() : (string_1 + level_0.Name.ToUpperInvariant()));
		ViewPlan viewPlan = list_0.FirstOrDefault((ViewPlan v) => string.Equals(v.Name, EebPab2F9oB, StringComparison.OrdinalIgnoreCase));
		if (viewPlan == null)
		{
			List<ViewPlan> source = list_0.Where((ViewPlan v) => v.GenLevel != null && v.GenLevel.Id == level_0.Id).ToList();
			return string_0 switch
			{
				"pile_layout_plan" => source.FirstOrDefault((ViewPlan v) => dJHCidnjBaI(v.Name).Contains("dinhvicoc") || dJHCidnjBaI(v.Name).Contains("mbcoc") || dJHCidnjBaI(v.Name).Contains("matbangcoc")), 
				"foundation_layout_plan" => source.FirstOrDefault((ViewPlan v) => (dJHCidnjBaI(v.Name).Contains("dinhvimong") || dJHCidnjBaI(v.Name).Contains("matbangmong") || dJHCidnjBaI(v.Name).Contains("mbmong")) && !dJHCidnjBaI(v.Name).Contains("coc")), 
				"column_layout_plan" => source.FirstOrDefault((ViewPlan v) => dJHCidnjBaI(v.Name).Contains("dinhvicot") || dJHCidnjBaI(v.Name).Contains("mbcot")), 
				_ => source.FirstOrDefault((ViewPlan v) => dJHCidnjBaI(v.Name).Contains("matbangketcau") || dJHCidnjBaI(v.Name).Contains("mbkc")), 
			};
		}
		return viewPlan;
	}

	private static ViewSchedule g7NCiBXC2EX(List<ViewSchedule> list_0, string string_0, string string_1)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		List<ViewSchedule> source = (from s in list_0.Where((ViewSchedule s) =>
			{
				string text = dJHCidnjBaI(s.Name);
				return !text.Contains("thep") && !text.Contains("rebar") && !text.Contains("danhmucbanve");
			}).ToList()
			orderby s.Name.IndexOf("HT-", StringComparison.OrdinalIgnoreCase) >= 0 || char.IsDigit(s.Name.FirstOrDefault()) descending, s.Name
			select s).ToList();
		switch (string_1)
		{
		default:
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				ViewSchedule viewSchedule6 = list_0.FirstOrDefault((ViewSchedule s) => string.Equals(s.Name, string_0, StringComparison.OrdinalIgnoreCase));
				if (viewSchedule6 != null)
				{
					return viewSchedule6;
				}
			}
			return null;
		case "column":
		{
			ViewSchedule viewSchedule7 = source.FirstOrDefault((ViewSchedule s) => dJHCidnjBaI(s.Name).Contains("thongkecot") || dJHCidnjBaI(s.Name).Contains("bangcot"));
			if (viewSchedule7 != null)
			{
				return viewSchedule7;
			}
			goto default;
		}
		case "foundation":
		{
			ViewSchedule viewSchedule4 = source.FirstOrDefault((ViewSchedule s) => dJHCidnjBaI(s.Name).Contains("thongkemong") && !dJHCidnjBaI(s.Name).Contains("dammong"));
			if (viewSchedule4 != null)
			{
				return viewSchedule4;
			}
			goto default;
		}
		case "foundation_beam":
		{
			ViewSchedule viewSchedule3 = source.FirstOrDefault((ViewSchedule s) => dJHCidnjBaI(s.Name).Contains("thongkedammong") || dJHCidnjBaI(s.Name).Contains("giangmong"));
			if (viewSchedule3 != null)
			{
				return viewSchedule3;
			}
			goto default;
		}
		case "beam":
		{
			ViewSchedule viewSchedule2 = source.FirstOrDefault((ViewSchedule s) => dJHCidnjBaI(s.Name).Contains("thongkedam") && !dJHCidnjBaI(s.Name).Contains("dammong"));
			if (viewSchedule2 != null)
			{
				return viewSchedule2;
			}
			goto default;
		}
		case "pile":
		{
			ViewSchedule viewSchedule5 = source.FirstOrDefault((ViewSchedule s) => dJHCidnjBaI(s.Name).Contains("thongkecoc") || dJHCidnjBaI(s.Name).Contains("toadococ"));
			if (viewSchedule5 != null)
			{
				return viewSchedule5;
			}
			goto default;
		}
		case "slab":
		{
			ViewSchedule viewSchedule = source.FirstOrDefault((ViewSchedule s) => dJHCidnjBaI(s.Name).Contains("thongkesan"));
			if (viewSchedule != null)
			{
				return viewSchedule;
			}
			goto default;
		}
		}
	}

	private static void eGXCiGgsVv7(object object_1)
	{
		Document k81Pg1WJ8E = ((Sx20iwPguZDi1fiPaOdk)object_1).k81Pg1WJ8E5;
		List<Level> list = (from Level l in new FilteredElementCollector(k81Pg1WJ8E).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.IC6Pge3cpw8 == null || ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.IC6Pge3cpw8.Count <= 0)
		{
			if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.t99PgiCNOte.Count <= 0)
			{
				if (!(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "pile_layout_plan") && !(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "foundation_layout_plan") && !(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "foundation_plan"))
				{
					foreach (Level item in list)
					{
						string text = dJHCidnjBaI(item.Name);
						if (!text.Contains("mong") && !text.Contains("found") && !text.Contains("foot") && !text.Contains("coc"))
						{
							((Sx20iwPguZDi1fiPaOdk)object_1).pOEPgquV8ZS.Add(item);
						}
					}
					if (((Sx20iwPguZDi1fiPaOdk)object_1).pOEPgquV8ZS.Count == 0 && list.Count > 0)
					{
						((Sx20iwPguZDi1fiPaOdk)object_1).pOEPgquV8ZS.AddRange(list);
					}
				}
				else
				{
					Level level = list.FirstOrDefault((Level l) => dJHCidnjBaI(l.Name).Contains("mong") || dJHCidnjBaI(l.Name).Contains("found") || dJHCidnjBaI(l.Name).Contains("coc")) ?? list.FirstOrDefault();
					if (level != null)
					{
						((Sx20iwPguZDi1fiPaOdk)object_1).pOEPgquV8ZS.Add(level);
					}
				}
			}
			else
			{
				foreach (string wQoPaQF4nAk in ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.t99PgiCNOte)
				{
					string yO9Pa6DHAgT = dJHCidnjBaI(wQoPaQF4nAk);
					Level iqVParvVdil = list.FirstOrDefault((Level l) => string.Equals(l.Name, wQoPaQF4nAk, StringComparison.OrdinalIgnoreCase) || dJHCidnjBaI(l.Name) == yO9Pa6DHAgT || dJHCidnjBaI(l.Name).Contains(yO9Pa6DHAgT));
					if (iqVParvVdil != null && !((Sx20iwPguZDi1fiPaOdk)object_1).pOEPgquV8ZS.Any((Level x) => x.Id == iqVParvVdil.Id))
					{
						((Sx20iwPguZDi1fiPaOdk)object_1).pOEPgquV8ZS.Add(iqVParvVdil);
					}
				}
			}
		}
		else
		{
			HashSet<long> hashSet = new HashSet<long>(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.IC6Pge3cpw8);
			foreach (Level item2 in list)
			{
				if (hashSet.Contains(item2.Id.bqynAg4Pog4()))
				{
					((Sx20iwPguZDi1fiPaOdk)object_1).pOEPgquV8ZS.Add(item2);
				}
			}
		}
		foreach (Grid item3 in (from Grid g in new FilteredElementCollector(k81Pg1WJ8E).OfClass(typeof(Grid))
			where g.Curve is Line
			select g).ToList())
		{
			Line line = item3.Curve as Line;
			if (!(line == null))
			{
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				XYZ xYZ = (endPoint2 - endPoint).Normalize();
				if (Math.Abs(xYZ.Y) <= Math.Abs(xYZ.X))
				{
					((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Add(new bxMD53PgW4QCMJAMgep0
					{
						Grid = item3,
						Name = item3.Name,
						xLfPg8sCgr0 = (endPoint.Y + endPoint2.Y) * 0.5,
						qOBPg5MEC6X = endPoint,
						End = endPoint2
					});
				}
				else
				{
					((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Add(new bxMD53PgW4QCMJAMgep0
					{
						Grid = item3,
						Name = item3.Name,
						xLfPg8sCgr0 = (endPoint.X + endPoint2.X) * 0.5,
						qOBPg5MEC6X = endPoint,
						End = endPoint2
					});
				}
			}
		}
		((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj = ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.OrderBy((bxMD53PgW4QCMJAMgep0 g) => g.xLfPg8sCgr0).ToList();
		((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1 = ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.OrderBy((bxMD53PgW4QCMJAMgep0 g) => g.xLfPg8sCgr0).ToList();
		if (((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Count <= 0 || ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Count <= 0)
		{
			((Sx20iwPguZDi1fiPaOdk)object_1).tEsPgEPcFq6 = -30.0;
			((Sx20iwPguZDi1fiPaOdk)object_1).WNOPg4H0CtL = 30.0;
			((Sx20iwPguZDi1fiPaOdk)object_1).TQHPgoATk0L = -15.0;
			((Sx20iwPguZDi1fiPaOdk)object_1).wZWPgkBVPgO = 15.0;
		}
		else
		{
			((Sx20iwPguZDi1fiPaOdk)object_1).tEsPgEPcFq6 = ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.First().xLfPg8sCgr0;
			((Sx20iwPguZDi1fiPaOdk)object_1).WNOPg4H0CtL = ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Last().xLfPg8sCgr0;
			((Sx20iwPguZDi1fiPaOdk)object_1).TQHPgoATk0L = ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.First().xLfPg8sCgr0;
			((Sx20iwPguZDi1fiPaOdk)object_1).wZWPgkBVPgO = ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Last().xLfPg8sCgr0;
		}
		((Sx20iwPguZDi1fiPaOdk)object_1).Log("Step0", $"Tim thay {((Sx20iwPguZDi1fiPaOdk)object_1).pOEPgquV8ZS.Count} tang, {((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Count} truc X, {((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Count} truc Y.");
	}

	private static void TTVCihTWPFS(Sx20iwPguZDi1fiPaOdk sx20iwPguZDi1fiPaOdk_0)
	{
		Document k81Pg1WJ8E = sx20iwPguZDi1fiPaOdk_0.k81Pg1WJ8E5;
		List<View> source = new FilteredElementCollector(k81Pg1WJ8E).OfClass(typeof(View)).Cast<View>().ToList();
		View view = null;
		if (sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.XbIPg9gLgQ1 > 0L)
		{
			view = k81Pg1WJ8E.GetElement(new ElementId(sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.XbIPg9gLgQ1)) as View;
		}
		if (view == null && !string.IsNullOrWhiteSpace(sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.A0rPgMuNhFS))
		{
			string HqAPa2xxS19 = dJHCidnjBaI(sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.A0rPgMuNhFS);
			view = source.FirstOrDefault((View v) =>
			{
				if (!v.IsTemplate)
				{
					return false;
				}
				return string.Equals(v.Name, sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.A0rPgMuNhFS, StringComparison.OrdinalIgnoreCase) || dJHCidnjBaI(v.Name) == HqAPa2xxS19 || dJHCidnjBaI(v.Name).Contains(HqAPa2xxS19);
			});
			if (view == null)
			{
				sx20iwPguZDi1fiPaOdk_0.Warn("Step1", $"Khong tim thay View Template '{sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.A0rPgMuNhFS}' trong file -> View khong duoc ap Template (co the hien thua cau thang, hatch...).");
			}
		}
		ViewFamilyType viewFamilyType = new FilteredElementCollector(k81Pg1WJ8E).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.StructuralPlan) ?? new FilteredElementCollector(k81Pg1WJ8E).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.FloorPlan);
		double num = sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.ya4PgG03Z1Q / 304.8;
		double num2 = Math.Max(1.0, sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.nDKPghBSP7y) / 304.8;
		foreach (Level d9uPaycxWis in sx20iwPguZDi1fiPaOdk_0.pOEPgquV8ZS)
		{
			string text = sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.ViewNamePrefix ?? "MẶT BẰNG - ";
			string CcBPaWtoguj;
			if ((!(sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.cFlPgCARLBl == "pile_layout_plan") && !(sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.cFlPgCARLBl == "foundation_layout_plan")) || sx20iwPguZDi1fiPaOdk_0.pOEPgquV8ZS.Count != 1 || text.EndsWith("- "))
			{
				CcBPaWtoguj = text + d9uPaycxWis.Name.ToUpperInvariant();
			}
			else
			{
				CcBPaWtoguj = text.Trim();
			}
			ViewPlan viewPlan = null;
			long key = d9uPaycxWis.Id.bqynAg4Pog4();
			if (sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.csgPgltJ3ct != null && sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.csgPgltJ3ct.TryGetValue(key, out var value) && value > 0L)
			{
				viewPlan = k81Pg1WJ8E.GetElement(new ElementId(value)) as ViewPlan;
			}
			if (viewPlan == null)
			{
				viewPlan = source.OfType<ViewPlan>().FirstOrDefault((ViewPlan v) => !v.IsTemplate && string.Equals(v.Name, CcBPaWtoguj, StringComparison.OrdinalIgnoreCase));
			}
			if (viewPlan == null)
			{
				ViewPlan viewPlan2 = source.OfType<ViewPlan>().FirstOrDefault((ViewPlan v) => !v.IsTemplate && v.GenLevel != null && v.GenLevel.Id == d9uPaycxWis.Id && v.ViewType == ViewType.EngineeringPlan) ?? source.OfType<ViewPlan>().FirstOrDefault((ViewPlan v) => !v.IsTemplate && v.GenLevel != null && v.GenLevel.Id == d9uPaycxWis.Id);
				if (viewPlan2 != null)
				{
					ElementId id = viewPlan2.Duplicate(ViewDuplicateOption.Duplicate);
					viewPlan = k81Pg1WJ8E.GetElement(id) as ViewPlan;
				}
				else if (viewFamilyType != null)
				{
					viewPlan = ViewPlan.Create(k81Pg1WJ8E, viewFamilyType.Id, d9uPaycxWis.Id);
				}
				if (viewPlan != null)
				{
					try
					{
						viewPlan.Name = BwvCiY2XkFS(k81Pg1WJ8E, CcBPaWtoguj);
					}
					catch
					{
					}
				}
			}
			if (viewPlan == null)
			{
				continue;
			}
			if (sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.hlNPgxFNxS2)
			{
				nosCiAeGaGP(k81Pg1WJ8E, viewPlan);
			}
			if (view != null)
			{
				xy0CiIxOodJ(view);
				try
				{
					viewPlan.ViewTemplateId = view.Id;
				}
				catch
				{
				}
			}
			try
			{
				viewPlan.Scale = sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.Scale;
			}
			catch
			{
			}
			try
			{
				sx20iwPguZDi1fiPaOdk_0.k81Pg1WJ8E5.Regenerate();
			}
			catch
			{
			}
			if (viewPlan.Scale != sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.Scale)
			{
				sx20iwPguZDi1fiPaOdk_0.Warn("Step1", $"View '{viewPlan.Name}': khong dat duoc ty le 1:{sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.Scale}, ty le thuc te la 1:{viewPlan.Scale} (kiem tra View Template).");
			}
			foreach (bxMD53PgW4QCMJAMgep0 item in sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj)
			{
				try
				{
					((DatumPlane)item.Grid).ShowBubbleInView(DatumEnds.End0, (View)viewPlan);
				}
				catch
				{
				}
				try
				{
					((DatumPlane)item.Grid).ShowBubbleInView(DatumEnds.End1, (View)viewPlan);
				}
				catch
				{
				}
			}
			foreach (bxMD53PgW4QCMJAMgep0 item2 in sx20iwPguZDi1fiPaOdk_0.mwBPgKlXCw1)
			{
				try
				{
					((DatumPlane)item2.Grid).ShowBubbleInView(DatumEnds.End0, (View)viewPlan);
				}
				catch
				{
				}
				try
				{
					((DatumPlane)item2.Grid).ShowBubbleInView(DatumEnds.End1, (View)viewPlan);
				}
				catch
				{
				}
			}
			try
			{
				Parameter parameter = ((Element)viewPlan).get_Parameter(BuiltInParameter.VIEW_DESCRIPTION);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(CcBPaWtoguj);
				}
			}
			catch
			{
			}
			try
			{
				viewPlan.CropBoxActive = true;
				viewPlan.CropBoxVisible = false;
				BoundingBoxXYZ cropBox = viewPlan.CropBox;
				if (cropBox != null)
				{
					cropBox.Min = new XYZ(sx20iwPguZDi1fiPaOdk_0.tEsPgEPcFq6 - num * 1.45, sx20iwPguZDi1fiPaOdk_0.TQHPgoATk0L - num * 1.45, cropBox.Min.Z);
					cropBox.Max = new XYZ(sx20iwPguZDi1fiPaOdk_0.WNOPg4H0CtL + num * 1.45, sx20iwPguZDi1fiPaOdk_0.wZWPgkBVPgO + num * 1.45, cropBox.Max.Z);
					viewPlan.CropBox = cropBox;
				}
				Parameter parameter2 = ((Element)viewPlan).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(1);
				}
				ViewCropRegionShapeManager cropRegionShapeManager = viewPlan.GetCropRegionShapeManager();
				if (cropRegionShapeManager != null && cropRegionShapeManager.CanHaveAnnotationCrop)
				{
					try
					{
						cropRegionShapeManager.LeftAnnotationCropOffset = num2;
					}
					catch
					{
					}
					try
					{
						cropRegionShapeManager.RightAnnotationCropOffset = num2;
					}
					catch
					{
					}
					try
					{
						cropRegionShapeManager.TopAnnotationCropOffset = num2;
					}
					catch
					{
					}
					try
					{
						cropRegionShapeManager.BottomAnnotationCropOffset = num2;
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
			sx20iwPguZDi1fiPaOdk_0.EOpPgghM9tu.Add(viewPlan);
			sx20iwPguZDi1fiPaOdk_0.p62PanlOOTg.Add(new JObject
			{
				["view_id"] = viewPlan.Id.bqynAg4Pog4(),
				["name"] = viewPlan.Name,
				["level"] = d9uPaycxWis.Name,
				["scale"] = viewPlan.Scale,
				["template"] = ((view != null) ? view.Name : "")
			});
		}
		sx20iwPguZDi1fiPaOdk_0.Log("Step1", string.Format("Da thiet lap {0} View (Scale 1:{1}, Template: {2}).", sx20iwPguZDi1fiPaOdk_0.EOpPgghM9tu.Count, sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.Scale, (view != null) ? view.Name : "None"));
	}

	private static void IpqCiwhJ2jS(object object_1)
	{
		Document k81Pg1WJ8E = ((Sx20iwPguZDi1fiPaOdk)object_1).k81Pg1WJ8E5;
		if (((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Count < 2 && ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Count < 2)
		{
			return;
		}
		double num = 4.757217847769029;
		double num2 = 6.397637795275591;
		foreach (ViewPlan item in ((Sx20iwPguZDi1fiPaOdk)object_1).EOpPgghM9tu)
		{
			double cffPa8JjXBn = item.Origin.Z;
			if (((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Count >= 2)
			{
				double v8ePa1p7DZa = ((Sx20iwPguZDi1fiPaOdk)object_1).wZWPgkBVPgO + num;
				List<XYZ> list_ = ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Select((bxMD53PgW4QCMJAMgep0 g) => new XYZ(g.xLfPg8sCgr0, v8ePa1p7DZa, cffPa8JjXBn)).ToList();
				if (NLfCi4HjERG(k81Pg1WJ8E, item, list_, new XYZ(0.0, 1.0, 0.0), 0.0))
				{
					((Sx20iwPguZDi1fiPaOdk)object_1).RsaPgd6XWeb++;
				}
				double nUDPa7kPPt8 = ((Sx20iwPguZDi1fiPaOdk)object_1).TQHPgoATk0L - num;
				List<XYZ> list_2 = ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Select((bxMD53PgW4QCMJAMgep0 g) => new XYZ(g.xLfPg8sCgr0, nUDPa7kPPt8, cffPa8JjXBn)).ToList();
				if (NLfCi4HjERG(k81Pg1WJ8E, item, list_2, new XYZ(0.0, -1.0, 0.0), 0.0))
				{
					((Sx20iwPguZDi1fiPaOdk)object_1).RsaPgd6XWeb++;
				}
				if (((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Count > 2)
				{
					double y = ((Sx20iwPguZDi1fiPaOdk)object_1).wZWPgkBVPgO + num2;
					List<XYZ> list_3 = new List<XYZ>
					{
						new XYZ(((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.First().xLfPg8sCgr0, y, cffPa8JjXBn),
						new XYZ(((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Last().xLfPg8sCgr0, y, cffPa8JjXBn)
					};
					if (NLfCi4HjERG(k81Pg1WJ8E, item, list_3, new XYZ(0.0, 1.0, 0.0), 0.0))
					{
						((Sx20iwPguZDi1fiPaOdk)object_1).RsaPgd6XWeb++;
					}
					double y2 = ((Sx20iwPguZDi1fiPaOdk)object_1).TQHPgoATk0L - num2;
					List<XYZ> list_4 = new List<XYZ>
					{
						new XYZ(((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.First().xLfPg8sCgr0, y2, cffPa8JjXBn),
						new XYZ(((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Last().xLfPg8sCgr0, y2, cffPa8JjXBn)
					};
					if (NLfCi4HjERG(k81Pg1WJ8E, item, list_4, new XYZ(0.0, -1.0, 0.0), 0.0))
					{
						((Sx20iwPguZDi1fiPaOdk)object_1).RsaPgd6XWeb++;
					}
				}
			}
			if (((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Count < 2)
			{
				continue;
			}
			double yyUPaagvTsG = ((Sx20iwPguZDi1fiPaOdk)object_1).tEsPgEPcFq6 - num;
			List<XYZ> list_5 = ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Select((bxMD53PgW4QCMJAMgep0 g) => new XYZ(yyUPaagvTsG, g.xLfPg8sCgr0, cffPa8JjXBn)).ToList();
			if (NLfCi4HjERG(k81Pg1WJ8E, item, list_5, new XYZ(-1.0, 0.0, 0.0), 0.0))
			{
				((Sx20iwPguZDi1fiPaOdk)object_1).RsaPgd6XWeb++;
			}
			double CHoPaKFmScq = ((Sx20iwPguZDi1fiPaOdk)object_1).WNOPg4H0CtL + num;
			List<XYZ> list_6 = ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Select((bxMD53PgW4QCMJAMgep0 g) => new XYZ(CHoPaKFmScq, g.xLfPg8sCgr0, cffPa8JjXBn)).ToList();
			if (NLfCi4HjERG(k81Pg1WJ8E, item, list_6, new XYZ(1.0, 0.0, 0.0), 0.0))
			{
				((Sx20iwPguZDi1fiPaOdk)object_1).RsaPgd6XWeb++;
			}
			if (((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Count > 2)
			{
				double x = ((Sx20iwPguZDi1fiPaOdk)object_1).tEsPgEPcFq6 - num2;
				List<XYZ> list_7 = new List<XYZ>
				{
					new XYZ(x, ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.First().xLfPg8sCgr0, cffPa8JjXBn),
					new XYZ(x, ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Last().xLfPg8sCgr0, cffPa8JjXBn)
				};
				if (NLfCi4HjERG(k81Pg1WJ8E, item, list_7, new XYZ(-1.0, 0.0, 0.0), 0.0))
				{
					((Sx20iwPguZDi1fiPaOdk)object_1).RsaPgd6XWeb++;
				}
				double x2 = ((Sx20iwPguZDi1fiPaOdk)object_1).WNOPg4H0CtL + num2;
				List<XYZ> list_8 = new List<XYZ>
				{
					new XYZ(x2, ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.First().xLfPg8sCgr0, cffPa8JjXBn),
					new XYZ(x2, ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Last().xLfPg8sCgr0, cffPa8JjXBn)
				};
				if (NLfCi4HjERG(k81Pg1WJ8E, item, list_8, new XYZ(1.0, 0.0, 0.0), 0.0))
				{
					((Sx20iwPguZDi1fiPaOdk)object_1).RsaPgd6XWeb++;
				}
			}
		}
		((Sx20iwPguZDi1fiPaOdk)object_1).Log("Step2", $"Da tao {((Sx20iwPguZDi1fiPaOdk)object_1).RsaPgd6XWeb} chuoi Dim he luoi truc 4 phia tren {((Sx20iwPguZDi1fiPaOdk)object_1).EOpPgghM9tu.Count} View.");
	}

	private static void J6BCiQH6kYI(object object_1)
	{
		Document k81Pg1WJ8E = ((Sx20iwPguZDi1fiPaOdk)object_1).k81Pg1WJ8E5;
		if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "pile_layout_plan" || ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "foundation_layout_plan" || ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.erSPgcNyjWB || ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.UsQPgZcK0cy)
		{
			List<Element> list = new FilteredElementCollector(k81Pg1WJ8E).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToList();
			List<Element> list2 = new List<Element>();
			List<Element> list3 = new List<Element>();
			foreach (Element item in list)
			{
				if (ChjCipJYeHb(item))
				{
					list2.Add(item);
				}
				else
				{
					list3.Add(item);
				}
			}
			if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "pile_layout_plan" && list2.Count == 0)
			{
				list2.AddRange(list);
			}
			var list4 = (from x in list2.Select((Element el) =>
				{
					BoundingBoxXYZ boundingBoxXYZ2 = el.get_BoundingBox((View)null);
					double num9 = ((boundingBoxXYZ2 == null) ? 0.0 : ((boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) * 0.5));
					double cY = ((boundingBoxXYZ2 == null) ? 0.0 : ((boundingBoxXYZ2.Min.Y + boundingBoxXYZ2.Max.Y) * 0.5));
					return new
					{
						El = el,
						XBucket = Math.Round(num9 * 304.8 / 600.0),
						CX = num9,
						CY = cY
					};
				})
				orderby x.XBucket, x.CY
				select x).ToList();
			int num = 1;
			foreach (var item2 in list4)
			{
				Parameter parameter = item2.El.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set("P" + num);
					((Sx20iwPguZDi1fiPaOdk)object_1).oWSPaVRWZWG++;
				}
				num++;
			}
			List<IGrouping<string, Element>> list5 = (from g in list3.GroupBy((Element el) =>
				{
					BoundingBoxXYZ boundingBoxXYZ2 = el.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 != null)
					{
						int val = (int)Math.Round((boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X) * 304.8 / 50.0) * 50;
						int val2 = (int)Math.Round((boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y) * 304.8 / 50.0) * 50;
						return Math.Min(val, val2) + "x" + Math.Max(val, val2);
					}
					return "800x800";
				})
				orderby g.Key
				select g).ToList();
			int num2 = 1;
			foreach (IGrouping<string, Element> item3 in list5)
			{
				string value = "M" + num2;
				foreach (Element item4 in item3)
				{
					Parameter parameter2 = item4.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					if (parameter2 != null && !parameter2.IsReadOnly && string.IsNullOrWhiteSpace(parameter2.AsString()))
					{
						parameter2.Set(value);
						((Sx20iwPguZDi1fiPaOdk)object_1).oWSPaVRWZWG++;
					}
				}
				num2++;
			}
		}
		foreach (FamilyInstance item5 in new FilteredElementCollector(k81Pg1WJ8E).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().Cast<FamilyInstance>()
			.ToList())
		{
			Parameter parameter3 = ((Element)item5).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter3 == null || parameter3.IsReadOnly || !string.IsNullOrWhiteSpace(parameter3.AsString()))
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item5).get_BoundingBox((View)null);
			double num3 = ((boundingBoxXYZ == null) ? 0.0 : ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) * 0.5));
			double num4 = ((boundingBoxXYZ != null) ? ((boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) * 0.5) : 0.0);
			double num5 = ((boundingBoxXYZ == null) ? 200.0 : (Math.Round((boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * 304.8 / 10.0) * 10.0));
			double num6 = ((boundingBoxXYZ != null) ? (Math.Round((boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) * 304.8 / 10.0) * 10.0) : 200.0);
			double num7 = Math.Max(num5, num6);
			string value2 = "C1";
			if (Math.Abs(num5 - num6) >= 20.0)
			{
				if (num7 > 310.0)
				{
					if (((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Count < 4 || !(Math.Abs(num3 - ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj[((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Count - 2].xLfPg8sCgr0) * 304.8 < 400.0))
					{
						if (((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Count >= 2 && Math.Abs(num4 - ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Last().xLfPg8sCgr0) < Math.Abs(num4 - ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.First().xLfPg8sCgr0))
						{
							value2 = "C5";
						}
					}
					else
					{
						value2 = "C2";
					}
				}
				else
				{
					value2 = "C4";
				}
			}
			else
			{
				value2 = "C3";
			}
			parameter3.Set(value2);
			((Sx20iwPguZDi1fiPaOdk)object_1).oWSPaVRWZWG++;
		}
		if (!(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "structural_floor_plan") && !(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "foundation_layout_plan") && !((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.VYnPg3LCDyc)
		{
			return;
		}
		foreach (IGrouping<long, FamilyInstance> item6 in new FilteredElementCollector(k81Pg1WJ8E).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().Cast<FamilyInstance>()
			.ToList()
			.GroupBy((FamilyInstance b) =>
			{
				Parameter parameter6 = ((Element)b).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
				ElementId elementId2 = ((parameter6 == null || !(parameter6.AsElementId() != ElementId.InvalidElementId)) ? b.LevelId : parameter6.AsElementId());
				return (!(elementId2 != null)) ? (-1L) : elementId2.bqynAg4Pog4();
			}))
		{
			Element element = item6.First();
			Parameter parameter4 = element.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
			ElementId elementId = ((parameter4 != null && parameter4.AsElementId() != ElementId.InvalidElementId) ? parameter4.AsElementId() : element.LevelId);
			Level level = ((elementId != null) ? (k81Pg1WJ8E.GetElement(elementId) as Level) : null);
			string text = ((level == null) ? "" : dJHCidnjBaI(level.Name));
			bool flag = ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "foundation_layout_plan" || text.Contains("mong") || text.Contains("found");
			List<List<FamilyInstance>> list6 = new List<List<FamilyInstance>>();
			List<List<FamilyInstance>> list7 = new List<List<FamilyInstance>>();
			foreach (FamilyInstance item7 in item6)
			{
				if (!(item7.Location is LocationCurve locationCurve) || locationCurve.Curve == null)
				{
					continue;
				}
				XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
				XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
				XYZ xYZ = (endPoint2 - endPoint).Normalize();
				XYZ tKkPakyGQbD = (endPoint + endPoint2) * 0.5;
				if (Math.Abs(xYZ.X) < Math.Abs(xYZ.Y))
				{
					List<FamilyInstance> list8 = list7.FirstOrDefault((List<FamilyInstance> g) =>
					{
						Curve curve = (g[0].Location as LocationCurve).Curve;
						return Math.Abs((curve.GetEndPoint(0).X + curve.GetEndPoint(1).X) * 0.5 - tKkPakyGQbD.X) * 304.8 < 150.0;
					});
					if (list8 == null)
					{
						list8 = new List<FamilyInstance>();
						list7.Add(list8);
					}
					list8.Add(item7);
				}
				else
				{
					List<FamilyInstance> list9 = list6.FirstOrDefault((List<FamilyInstance> g) =>
					{
						Curve curve = (g[0].Location as LocationCurve).Curve;
						return Math.Abs((curve.GetEndPoint(0).Y + curve.GetEndPoint(1).Y) * 0.5 - tKkPakyGQbD.Y) * 304.8 < 150.0;
					});
					if (list9 == null)
					{
						list9 = new List<FamilyInstance>();
						list6.Add(list9);
					}
					list9.Add(item7);
				}
			}
			list6 = list6.OrderBy((List<FamilyInstance> g) =>
			{
				Curve curve = (g[0].Location as LocationCurve).Curve;
				return (curve.GetEndPoint(0).Y + curve.GetEndPoint(1).Y) * 0.5;
			}).ToList();
			list7 = list7.OrderBy((List<FamilyInstance> g) =>
			{
				Curve curve = (g[0].Location as LocationCurve).Curve;
				return (curve.GetEndPoint(0).X + curve.GetEndPoint(1).X) * 0.5;
			}).ToList();
			string arg = bpNCitrJ0aP((level != null) ? level.Name : "2");
			int num8 = 1;
			foreach (List<FamilyInstance> item8 in list6.Concat(list7))
			{
				string value3 = (flag ? ("GM" + num8) : $"D{arg}-{num8}");
				foreach (FamilyInstance item9 in item8)
				{
					Parameter parameter5 = ((Element)item9).get_Parameter(BuiltInParameter.DOOR_NUMBER);
					if (parameter5 != null && !parameter5.IsReadOnly && string.IsNullOrWhiteSpace(parameter5.AsString()))
					{
						parameter5.Set(value3);
						((Sx20iwPguZDi1fiPaOdk)object_1).oWSPaVRWZWG++;
					}
				}
				num8++;
			}
		}
	}

	private static void f1ACi6YCpju(Sx20iwPguZDi1fiPaOdk sx20iwPguZDi1fiPaOdk_0)
	{
		Document k81Pg1WJ8E = sx20iwPguZDi1fiPaOdk_0.k81Pg1WJ8E5;
		string text = (sx20iwPguZDi1fiPaOdk_0.DeiPgOVlL11.pbCPgNAfHc1 ?? "columns").ToLowerInvariant();
		foreach (ViewPlan item in sx20iwPguZDi1fiPaOdk_0.EOpPgghM9tu)
		{
			double igqPadK5D6E = item.Origin.Z;
			if (text.Contains("pile") || text.Contains("coc"))
			{
				List<Element> list = HreCioPpWxx(k81Pg1WJ8E, item, BuiltInCategory.OST_StructuralFoundation);
				List<XYZ> list2 = new List<XYZ>();
				foreach (Element item2 in list)
				{
					BoundingBoxXYZ boundingBoxXYZ = item2.get_BoundingBox((View)item) ?? item2.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						list2.Add(new XYZ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) * 0.5, (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) * 0.5, igqPadK5D6E));
					}
				}
				if (list2.Count > 0 && sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj.Count >= 2 && sx20iwPguZDi1fiPaOdk_0.mwBPgKlXCw1.Count >= 2)
				{
					double XooPK3L4lmx = (sx20iwPguZDi1fiPaOdk_0.TQHPgoATk0L + sx20iwPguZDi1fiPaOdk_0.wZWPgkBVPgO) * 0.5;
					List<double> list3 = new List<double>();
					list3.AddRange(sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj.Select((bxMD53PgW4QCMJAMgep0 g) => g.xLfPg8sCgr0));
					list3.AddRange(from p in list2
						where p.Y >= XooPK3L4lmx
						select p.X);
					List<double> list4 = jZcCikulnD6(list3.OrderBy((double v) => v).ToList(), 0.049212598425196846);
					if (list4.Count >= 2)
					{
						double OEcPKDeb11H = sx20iwPguZDi1fiPaOdk_0.wZWPgkBVPgO + 1.4763779527559056;
						if (NLfCi4HjERG(k81Pg1WJ8E, item, list4.Select((double x5) => new XYZ(x5, OEcPKDeb11H, igqPadK5D6E)).ToList(), new XYZ(0.0, 1.0, 0.0), 0.0))
						{
							sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
						}
					}
					List<double> list5 = new List<double>();
					list5.AddRange(sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj.Select((bxMD53PgW4QCMJAMgep0 g) => g.xLfPg8sCgr0));
					list5.AddRange(from p in list2
						where p.Y < XooPK3L4lmx
						select p.X);
					List<double> list6 = jZcCikulnD6(list5.OrderBy((double v) => v).ToList(), 0.049212598425196846);
					if (list6.Count >= 2)
					{
						double epIPKBZQTNQ = sx20iwPguZDi1fiPaOdk_0.TQHPgoATk0L - 1.4763779527559056;
						if (NLfCi4HjERG(k81Pg1WJ8E, item, list6.Select((double x5) => new XYZ(x5, epIPKBZQTNQ, igqPadK5D6E)).ToList(), new XYZ(0.0, -1.0, 0.0), 0.0))
						{
							sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
						}
					}
					double wIkPKZ0gRhu = list2.Min((XYZ p) => p.X);
					List<double> list7 = new List<double>();
					list7.AddRange(sx20iwPguZDi1fiPaOdk_0.mwBPgKlXCw1.Select((bxMD53PgW4QCMJAMgep0 g) => g.xLfPg8sCgr0));
					list7.AddRange(from p in list2
						where Math.Abs(p.X - wIkPKZ0gRhu) * 304.8 < 500.0
						select p.Y);
					List<double> list8 = jZcCikulnD6(list7.OrderBy((double v) => v).ToList(), 0.049212598425196846);
					if (list8.Count >= 2)
					{
						double DnUPKwbiMwd = wIkPKZ0gRhu - 1.4763779527559056;
						if (NLfCi4HjERG(k81Pg1WJ8E, item, list8.Select((double y5) => new XYZ(DnUPKwbiMwd, y5, igqPadK5D6E)).ToList(), new XYZ(-1.0, 0.0, 0.0), 0.0))
						{
							sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
						}
					}
					double DbhPKPxbLeH = list2.Max((XYZ p) => p.X);
					List<double> list9 = new List<double>();
					list9.AddRange(sx20iwPguZDi1fiPaOdk_0.mwBPgKlXCw1.Select((bxMD53PgW4QCMJAMgep0 g) => g.xLfPg8sCgr0));
					list9.AddRange(from p in list2
						where Math.Abs(p.X - DbhPKPxbLeH) * 304.8 < 500.0
						select p.Y);
					List<double> list10 = jZcCikulnD6(list9.OrderBy((double v) => v).ToList(), 0.049212598425196846);
					if (list10.Count >= 2)
					{
						double jDiPKrwPGPy = DbhPKPxbLeH + 1.4763779527559056;
						if (NLfCi4HjERG(k81Pg1WJ8E, item, list10.Select((double y5) => new XYZ(jDiPKrwPGPy, y5, igqPadK5D6E)).ToList(), new XYZ(1.0, 0.0, 0.0), 0.0))
						{
							sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
						}
					}
				}
			}
			if (text.Contains("col") || text == "all")
			{
				foreach (Element item3 in HreCioPpWxx(k81Pg1WJ8E, item, BuiltInCategory.OST_StructuralColumns))
				{
					BoundingBoxXYZ boundingBoxXYZ2 = item3.get_BoundingBox((View)item) ?? item3.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 == null)
					{
						continue;
					}
					double x = boundingBoxXYZ2.Min.X;
					double x2 = boundingBoxXYZ2.Max.X;
					double y = boundingBoxXYZ2.Min.Y;
					double y2 = boundingBoxXYZ2.Max.Y;
					double DI0PK2ihRFr = (x + x2) * 0.5;
					if (sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj.Count > 0)
					{
						bxMD53PgW4QCMJAMgep0 bxMD53PgW4QCMJAMgep1 = sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj.OrderBy((bxMD53PgW4QCMJAMgep0 g) => Math.Abs(g.xLfPg8sCgr0 - DI0PK2ihRFr)).First();
						double num = Math.Abs(bxMD53PgW4QCMJAMgep1.xLfPg8sCgr0 - x) * 304.8;
						double num2 = Math.Abs(x2 - bxMD53PgW4QCMJAMgep1.xLfPg8sCgr0) * 304.8;
						bool num3 = !(bxMD53PgW4QCMJAMgep1.xLfPg8sCgr0 <= x) && bxMD53PgW4QCMJAMgep1.xLfPg8sCgr0 < x2 && num > 15.0 && num2 > 15.0;
						double y3 = y - 325.0 / 381.0;
						if (!num3)
						{
							List<XYZ> list_ = new List<XYZ>
							{
								new XYZ(x, y3, igqPadK5D6E),
								new XYZ(x2, y3, igqPadK5D6E)
							};
							if (NLfCi4HjERG(k81Pg1WJ8E, item, list_, new XYZ(0.0, -1.0, 0.0), 0.0))
							{
								sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
							}
						}
						else
						{
							List<XYZ> list_2 = new List<XYZ>
							{
								new XYZ(x, y3, igqPadK5D6E),
								new XYZ(bxMD53PgW4QCMJAMgep1.xLfPg8sCgr0, y3, igqPadK5D6E),
								new XYZ(x2, y3, igqPadK5D6E)
							};
							if (NLfCi4HjERG(k81Pg1WJ8E, item, list_2, new XYZ(0.0, -1.0, 0.0), 0.0))
							{
								sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
							}
							double y4 = y - 1.7060367454068242;
							List<XYZ> list_3 = new List<XYZ>
							{
								new XYZ(x, y4, igqPadK5D6E),
								new XYZ(x2, y4, igqPadK5D6E)
							};
							if (NLfCi4HjERG(k81Pg1WJ8E, item, list_3, new XYZ(0.0, -1.0, 0.0), 0.0))
							{
								sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
							}
						}
					}
					double x3 = x2 + 325.0 / 381.0;
					List<XYZ> list_4 = new List<XYZ>
					{
						new XYZ(x3, y, igqPadK5D6E),
						new XYZ(x3, y2, igqPadK5D6E)
					};
					if (NLfCi4HjERG(k81Pg1WJ8E, item, list_4, new XYZ(1.0, 0.0, 0.0), 0.0))
					{
						sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
					}
				}
			}
			if (text.Contains("beam") || text.Contains("dam") || text.Contains("secondary") || text == "all")
			{
				List<FamilyInstance> list11 = new FilteredElementCollector(k81Pg1WJ8E, item.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().Cast<FamilyInstance>()
					.ToList();
				List<(FamilyInstance, BoundingBoxXYZ, double)> list12 = new List<(FamilyInstance, BoundingBoxXYZ, double)>();
				List<(FamilyInstance, BoundingBoxXYZ, double)> list13 = new List<(FamilyInstance, BoundingBoxXYZ, double)>();
				foreach (FamilyInstance item4 in list11)
				{
					if (!(item4.Location is LocationCurve locationCurve) || locationCurve.Curve == null)
					{
						continue;
					}
					BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item4).get_BoundingBox((View)item) ?? ((Element)item4).get_BoundingBox((View)null);
					if (boundingBoxXYZ3 != null)
					{
						XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
						XYZ xYZ = (locationCurve.Curve.GetEndPoint(1) - endPoint).Normalize();
						if (Math.Abs(xYZ.X) < Math.Abs(xYZ.Y))
						{
							list13.Add((item4, boundingBoxXYZ3, (boundingBoxXYZ3.Min.X + boundingBoxXYZ3.Max.X) * 0.5));
						}
						else
						{
							list12.Add((item4, boundingBoxXYZ3, (boundingBoxXYZ3.Min.Y + boundingBoxXYZ3.Max.Y) * 0.5));
						}
					}
				}
				if (list13.Count > 0 && sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj.Count >= 2)
				{
					List<double> list14 = new List<double>();
					list14.AddRange(sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj.Select((bxMD53PgW4QCMJAMgep0 g) => g.xLfPg8sCgr0));
					foreach (var item5 in list13)
					{
						list14.Add(item5.Item2.Min.X);
						list14.Add(item5.Item2.Max.X);
					}
					List<double> list15 = jZcCikulnD6(list14.OrderBy((double v) => v).ToList(), 0.049212598425196846);
					if (list15.Count >= 3)
					{
						double w1WPKyUCLdl = sx20iwPguZDi1fiPaOdk_0.wZWPgkBVPgO + 2.1325459317585302;
						if (NLfCi4HjERG(k81Pg1WJ8E, item, list15.Select((double x5) => new XYZ(x5, w1WPKyUCLdl, igqPadK5D6E)).ToList(), new XYZ(0.0, 1.0, 0.0), 0.0))
						{
							sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
						}
						double nQFPKS0sxME = sx20iwPguZDi1fiPaOdk_0.TQHPgoATk0L - 2.1325459317585302;
						if (NLfCi4HjERG(k81Pg1WJ8E, item, list15.Select((double x5) => new XYZ(x5, nQFPKS0sxME, igqPadK5D6E)).ToList(), new XYZ(0.0, -1.0, 0.0), 0.0))
						{
							sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
						}
					}
				}
				if (list12.Count > 0 && sx20iwPguZDi1fiPaOdk_0.mwBPgKlXCw1.Count >= 2)
				{
					List<double> list16 = new List<double>();
					list16.AddRange(sx20iwPguZDi1fiPaOdk_0.mwBPgKlXCw1.Select((bxMD53PgW4QCMJAMgep0 g) => g.xLfPg8sCgr0));
					foreach (var item6 in list12)
					{
						if (!(Math.Abs(item6.Item3 - sx20iwPguZDi1fiPaOdk_0.TQHPgoATk0L) * 304.8 >= 250.0) || Math.Abs(item6.Item3 - sx20iwPguZDi1fiPaOdk_0.wZWPgkBVPgO) * 304.8 < 250.0)
						{
							list16.Add(item6.Item2.Min.Y);
							list16.Add(item6.Item2.Max.Y);
						}
					}
					List<double> list17 = jZcCikulnD6(list16.OrderBy((double v) => v).ToList(), 0.049212598425196846);
					if (list17.Count >= 3)
					{
						double kE5PK5EWjFQ = sx20iwPguZDi1fiPaOdk_0.tEsPgEPcFq6 - 2.1325459317585302;
						if (NLfCi4HjERG(k81Pg1WJ8E, item, list17.Select((double y5) => new XYZ(kE5PK5EWjFQ, y5, igqPadK5D6E)).ToList(), new XYZ(-1.0, 0.0, 0.0), 0.0))
						{
							sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
						}
					}
				}
				for (int num4 = 0; num4 < sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj.Count - 1; num4++)
				{
					double w8IPaz7vZhd = sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj[num4].xLfPg8sCgr0;
					double GdCPKVrTImX = sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj[num4 + 1].xLfPg8sCgr0;
					double vm1PKnpvPuj = w8IPaz7vZhd + (GdCPKVrTImX - w8IPaz7vZhd) * 0.32;
					List<(FamilyInstance, BoundingBoxXYZ, double)> list18 = list12.Where(((FamilyInstance bm, BoundingBoxXYZ bb, double midY) hb) => !(hb.bb.Max.X <= w8IPaz7vZhd + 250.0 / 381.0) && hb.bb.Min.X < GdCPKVrTImX - 250.0 / 381.0).ToList();
					if (!list18.Any(((FamilyInstance bm, BoundingBoxXYZ bb, double midY) hb) =>
					{
						(FamilyInstance, BoundingBoxXYZ, double) llxPKUfR2o3 = hb;
						return sx20iwPguZDi1fiPaOdk_0.mwBPgKlXCw1.All((bxMD53PgW4QCMJAMgep0 gy) => Math.Abs(gy.xLfPg8sCgr0 - llxPKUfR2o3.Item3) * 304.8 > 220.0);
					}) || list18.Count < 2)
					{
						continue;
					}
					List<double> list19 = new List<double>();
					foreach (var item7 in list18)
					{
						list19.Add(item7.Item2.Min.Y);
						list19.Add(item7.Item2.Max.Y);
					}
					List<double> list20 = jZcCikulnD6(list19.OrderBy((double v) => v).ToList(), 0.049212598425196846);
					if (list20.Count >= 4)
					{
						List<XYZ> list_5 = list20.Select((double y5) => new XYZ(vm1PKnpvPuj, y5, igqPadK5D6E)).ToList();
						if (NLfCi4HjERG(k81Pg1WJ8E, item, list_5, new XYZ(-1.0, 0.0, 0.0), 0.0))
						{
							sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
						}
					}
				}
			}
			if (!text.Contains("found") && !text.Contains("mong"))
			{
				continue;
			}
			foreach (Element item8 in HreCioPpWxx(k81Pg1WJ8E, item, BuiltInCategory.OST_StructuralFoundation))
			{
				if (ChjCipJYeHb(item8))
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ4 = item8.get_BoundingBox((View)item) ?? item8.get_BoundingBox((View)null);
				if (boundingBoxXYZ4 == null)
				{
					continue;
				}
				double H7jPKCGnA0P = (boundingBoxXYZ4.Min.X + boundingBoxXYZ4.Max.X) * 0.5;
				_ = boundingBoxXYZ4.Min.Y;
				_ = boundingBoxXYZ4.Max.Y;
				if (sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj.Count > 0)
				{
					bxMD53PgW4QCMJAMgep0 bxMD53PgW4QCMJAMgep2 = sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj.OrderBy((bxMD53PgW4QCMJAMgep0 g) => Math.Abs(g.xLfPg8sCgr0 - H7jPKCGnA0P)).First();
					double FGAPKlCrbs4 = boundingBoxXYZ4.Min.Y - 325.0 / 381.0;
					List<double> list21 = new List<double>
					{
						boundingBoxXYZ4.Min.X,
						boundingBoxXYZ4.Max.X
					};
					if (bxMD53PgW4QCMJAMgep2.xLfPg8sCgr0 > boundingBoxXYZ4.Min.X + 0.049212598425196846 && bxMD53PgW4QCMJAMgep2.xLfPg8sCgr0 < boundingBoxXYZ4.Max.X - 0.049212598425196846)
					{
						list21.Add(bxMD53PgW4QCMJAMgep2.xLfPg8sCgr0);
					}
					List<double> list22 = jZcCikulnD6(list21.OrderBy((double v) => v).ToList(), 0.049212598425196846);
					if (list22.Count >= 2)
					{
						List<XYZ> list_6 = list22.Select((double x5) => new XYZ(x5, FGAPKlCrbs4, igqPadK5D6E)).ToList();
						if (NLfCi4HjERG(k81Pg1WJ8E, item, list_6, new XYZ(0.0, -1.0, 0.0), 0.0))
						{
							sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
						}
					}
				}
				double x4 = boundingBoxXYZ4.Min.X - 325.0 / 381.0;
				List<XYZ> list_7 = new List<XYZ>
				{
					new XYZ(x4, boundingBoxXYZ4.Min.Y, igqPadK5D6E),
					new XYZ(x4, boundingBoxXYZ4.Max.Y, igqPadK5D6E)
				};
				if (NLfCi4HjERG(k81Pg1WJ8E, item, list_7, new XYZ(-1.0, 0.0, 0.0), 0.0))
				{
					sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
				}
			}
			List<FamilyInstance> list23 = new FilteredElementCollector(k81Pg1WJ8E, item.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().Cast<FamilyInstance>()
				.ToList();
			List<double> list24 = new List<double>();
			list24.AddRange(sx20iwPguZDi1fiPaOdk_0.mFuPga63bWj.Select((bxMD53PgW4QCMJAMgep0 g) => g.xLfPg8sCgr0));
			foreach (FamilyInstance item9 in list23)
			{
				if (!(item9.Location is LocationCurve locationCurve2) || locationCurve2.Curve == null)
				{
					continue;
				}
				XYZ xYZ2 = (locationCurve2.Curve.GetEndPoint(1) - locationCurve2.Curve.GetEndPoint(0)).Normalize();
				if (Math.Abs(xYZ2.Y) > Math.Abs(xYZ2.X))
				{
					BoundingBoxXYZ boundingBoxXYZ5 = ((Element)item9).get_BoundingBox((View)item) ?? ((Element)item9).get_BoundingBox((View)null);
					if (boundingBoxXYZ5 != null)
					{
						list24.Add(boundingBoxXYZ5.Min.X);
						list24.Add(boundingBoxXYZ5.Max.X);
					}
				}
			}
			List<double> list25 = jZcCikulnD6(list24.OrderBy((double v) => v).ToList(), 0.049212598425196846);
			if (list25.Count >= 4)
			{
				double CY1PKxjCsVI = sx20iwPguZDi1fiPaOdk_0.TQHPgoATk0L + (sx20iwPguZDi1fiPaOdk_0.wZWPgkBVPgO - sx20iwPguZDi1fiPaOdk_0.TQHPgoATk0L) * 0.35;
				List<XYZ> list_8 = list25.Select((double x5) => new XYZ(x5, CY1PKxjCsVI, igqPadK5D6E)).ToList();
				if (NLfCi4HjERG(k81Pg1WJ8E, item, list_8, new XYZ(0.0, 1.0, 0.0), 0.0))
				{
					sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7++;
				}
			}
		}
		int num5 = ndaCiykPSPb(sx20iwPguZDi1fiPaOdk_0);
		sx20iwPguZDi1fiPaOdk_0.Log("Step3", $"Da gan {sx20iwPguZDi1fiPaOdk_0.oWSPaVRWZWG} Mark va tao {sx20iwPguZDi1fiPaOdk_0.rmHPgpDU5S7} chuoi Dim dinh vi cau kien ({text}). Da xu ly chu Dim doan ngan tren {num5} Dim.");
	}

	private static void NA2CirgXNwQ(object object_1)
	{
		Document k81Pg1WJ8E = ((Sx20iwPguZDi1fiPaOdk)object_1).k81Pg1WJ8E5;
		foreach (ViewPlan item2 in ((Sx20iwPguZDi1fiPaOdk)object_1).EOpPgghM9tu)
		{
			double z = item2.Origin.Z;
			if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.erSPgcNyjWB)
			{
				foreach (Element item3 in HreCioPpWxx(k81Pg1WJ8E, item2, BuiltInCategory.OST_StructuralFoundation))
				{
					BoundingBoxXYZ boundingBoxXYZ = item3.get_BoundingBox((View)item2) ?? item3.get_BoundingBox((View)null);
					if (boundingBoxXYZ == null)
					{
						continue;
					}
					double num = (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) * 0.5;
					double num2 = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) * 0.5;
					XYZ pnt = new XYZ(num + 625.0 / 762.0, num2 + 250.0 / 381.0, z);
					try
					{
						if (IndependentTag.Create(k81Pg1WJ8E, item2.Id, new Reference(item3), addLeader: false, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, pnt) != null)
						{
							((Sx20iwPguZDi1fiPaOdk)object_1).uyHPgtGpWE9++;
						}
					}
					catch
					{
					}
				}
			}
			if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.UyVPgT9Qo0Z)
			{
				foreach (Element item4 in HreCioPpWxx(k81Pg1WJ8E, item2, BuiltInCategory.OST_StructuralColumns))
				{
					BoundingBoxXYZ boundingBoxXYZ2 = item4.get_BoundingBox((View)item2) ?? item4.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 == null)
					{
						continue;
					}
					XYZ pnt2 = new XYZ((boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) * 0.5, boundingBoxXYZ2.Max.Y + 0.7874015748031495, z);
					try
					{
						if (IndependentTag.Create(k81Pg1WJ8E, item2.Id, new Reference(item4), addLeader: false, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, pnt2) != null)
						{
							((Sx20iwPguZDi1fiPaOdk)object_1).uyHPgtGpWE9++;
						}
					}
					catch
					{
					}
				}
			}
			if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.VYnPg3LCDyc)
			{
				List<FamilyInstance> list = new FilteredElementCollector(k81Pg1WJ8E, item2.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().Cast<FamilyInstance>()
					.ToList();
				HashSet<string> hashSet = new HashSet<string>();
				foreach (FamilyInstance item5 in list)
				{
					if (!(item5.Location is LocationCurve locationCurve) || locationCurve.Curve == null)
					{
						continue;
					}
					XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
					XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
					XYZ xYZ = (endPoint2 - endPoint).Normalize();
					bool flag = Math.Abs(xYZ.X) >= Math.Abs(xYZ.Y);
					TagOrientation tagOrientation = ((!flag) ? TagOrientation.Vertical : TagOrientation.Horizontal);
					XYZ xYZ2 = (flag ? new XYZ(0.0, 0.6233595800524934, 0.0) : new XYZ(-0.6233595800524934, 0.0, 0.0));
					List<XYZ> list2 = new List<XYZ>();
					double num3 = Math.Min(endPoint.X, endPoint2.X);
					double num4 = Math.Max(endPoint.X, endPoint2.X);
					Math.Min(endPoint.Y, endPoint2.Y);
					Math.Max(endPoint.Y, endPoint2.Y);
					if (flag && ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Count >= 2 && (num4 - num3) * 304.8 > 5500.0)
					{
						double y = (endPoint.Y + endPoint2.Y) * 0.5;
						for (int i = 0; i < ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Count - 1; i++)
						{
							double xLfPg8sCgr = ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj[i].xLfPg8sCgr0;
							double xLfPg8sCgr2 = ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj[i + 1].xLfPg8sCgr0;
							if (!(num4 <= xLfPg8sCgr + 1.3123359580052494) && num3 < xLfPg8sCgr2 - 1.3123359580052494)
							{
								list2.Add(new XYZ((xLfPg8sCgr + xLfPg8sCgr2) * 0.5, y, z));
							}
						}
					}
					if (list2.Count == 0)
					{
						list2.Add((endPoint + endPoint2) * 0.5);
					}
					foreach (XYZ item6 in list2)
					{
						string item = Math.Round(item6.X * 304.8 / 250.0) + "_" + Math.Round(item6.Y * 304.8 / 250.0);
						if (!hashSet.Add(item))
						{
							continue;
						}
						XYZ pnt3 = new XYZ(item6.X + xYZ2.X, item6.Y + xYZ2.Y, z);
						try
						{
							if (IndependentTag.Create(k81Pg1WJ8E, item2.Id, new Reference(item5), addLeader: false, TagMode.TM_ADDBY_CATEGORY, tagOrientation, pnt3) != null)
							{
								((Sx20iwPguZDi1fiPaOdk)object_1).uyHPgtGpWE9++;
							}
						}
						catch
						{
						}
					}
				}
			}
			if (!((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.UsQPgZcK0cy)
			{
				continue;
			}
			foreach (Element item7 in HreCioPpWxx(k81Pg1WJ8E, item2, BuiltInCategory.OST_StructuralFoundation))
			{
				if (ChjCipJYeHb(item7))
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ3 = item7.get_BoundingBox((View)item2) ?? item7.get_BoundingBox((View)null);
				if (boundingBoxXYZ3 == null)
				{
					continue;
				}
				XYZ pnt4 = new XYZ(boundingBoxXYZ3.Max.X + 1.3779527559055118, (boundingBoxXYZ3.Min.Y + boundingBoxXYZ3.Max.Y) * 0.5, z);
				try
				{
					if (IndependentTag.Create(k81Pg1WJ8E, item2.Id, new Reference(item7), addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, pnt4) != null)
					{
						((Sx20iwPguZDi1fiPaOdk)object_1).uyHPgtGpWE9++;
					}
				}
				catch
				{
				}
			}
		}
		((Sx20iwPguZDi1fiPaOdk)object_1).Log("Step4", $"Da gan {((Sx20iwPguZDi1fiPaOdk)object_1).uyHPgtGpWE9} Tag cau kien tren {((Sx20iwPguZDi1fiPaOdk)object_1).EOpPgghM9tu.Count} View.");
	}

	private static void zrpCiX31B9k(object object_1)
	{
		Document k81Pg1WJ8E = ((Sx20iwPguZDi1fiPaOdk)object_1).k81Pg1WJ8E5;
		ElementId defaultElementTypeId = k81Pg1WJ8E.GetDefaultElementTypeId(ElementTypeGroup.TextNoteType);
		foreach (ViewPlan NIgPK1hMhVy in ((Sx20iwPguZDi1fiPaOdk)object_1).EOpPgghM9tu)
		{
			double z = NIgPK1hMhVy.Origin.Z;
			if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.nNvPgRKs1ur && ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Count >= 2 && ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Count >= 2)
			{
				try
				{
					XYZ xYZ = new XYZ(((Sx20iwPguZDi1fiPaOdk)object_1).tEsPgEPcFq6, ((Sx20iwPguZDi1fiPaOdk)object_1).TQHPgoATk0L, z);
					XYZ xYZ2 = new XYZ(((Sx20iwPguZDi1fiPaOdk)object_1).WNOPg4H0CtL, ((Sx20iwPguZDi1fiPaOdk)object_1).TQHPgoATk0L, z);
					XYZ xYZ3 = new XYZ(((Sx20iwPguZDi1fiPaOdk)object_1).WNOPg4H0CtL, ((Sx20iwPguZDi1fiPaOdk)object_1).wZWPgkBVPgO, z);
					XYZ xYZ4 = new XYZ(((Sx20iwPguZDi1fiPaOdk)object_1).tEsPgEPcFq6, ((Sx20iwPguZDi1fiPaOdk)object_1).wZWPgkBVPgO, z);
					k81Pg1WJ8E.Create.NewDetailCurve(NIgPK1hMhVy, Line.CreateBound(xYZ, xYZ2));
					k81Pg1WJ8E.Create.NewDetailCurve(NIgPK1hMhVy, Line.CreateBound(xYZ2, xYZ3));
					k81Pg1WJ8E.Create.NewDetailCurve(NIgPK1hMhVy, Line.CreateBound(xYZ3, xYZ4));
					k81Pg1WJ8E.Create.NewDetailCurve(NIgPK1hMhVy, Line.CreateBound(xYZ4, xYZ));
					((Sx20iwPguZDi1fiPaOdk)object_1).UeiPgzFaBha += 4;
				}
				catch
				{
				}
			}
			if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.pPLPgPkrM9G && ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Count >= 2 && ((Sx20iwPguZDi1fiPaOdk)object_1).mwBPgKlXCw1.Count >= 2)
			{
				FamilySymbol familySymbol = null;
				if (!string.IsNullOrWhiteSpace(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.ug4PgB863rC))
				{
					string D6CPKOEa9Ec = dJHCidnjBaI(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.ug4PgB863rC);
					familySymbol = new FilteredElementCollector(k81Pg1WJ8E).OfCategory(BuiltInCategory.OST_DetailComponents).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
						.FirstOrDefault((FamilySymbol s) => dJHCidnjBaI(s.FamilyName).Contains(D6CPKOEa9Ec) || dJHCidnjBaI(s.Name).Contains(D6CPKOEa9Ec));
					if (familySymbol != null && !familySymbol.IsActive)
					{
						familySymbol.Activate();
					}
				}
				List<Floor> list = new FilteredElementCollector(k81Pg1WJ8E, NIgPK1hMhVy.Id).OfClass(typeof(Floor)).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType()
					.Cast<Floor>()
					.ToList();
				foreach (Floor item in list)
				{
					Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.DOOR_NUMBER);
					if (parameter != null && !parameter.IsReadOnly && string.IsNullOrWhiteSpace(parameter.AsString()))
					{
						parameter.Set("S1");
					}
				}
				double num = ((NIgPK1hMhVy.GenLevel == null) ? 3.55 : (NIgPK1hMhVy.GenLevel.Elevation * 0.3048));
				for (int num2 = 0; num2 < ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj.Count - 1; num2++)
				{
					double elAPKgHx7F0 = ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj[num2].xLfPg8sCgr0;
					double eQCPKaaZrZb = ((Sx20iwPguZDi1fiPaOdk)object_1).mFuPga63bWj[num2 + 1].xLfPg8sCgr0;
					List<double> list2 = new List<double>
					{
						((Sx20iwPguZDi1fiPaOdk)object_1).TQHPgoATk0L,
						((Sx20iwPguZDi1fiPaOdk)object_1).wZWPgkBVPgO
					};
					foreach (FamilyInstance item2 in new FilteredElementCollector(k81Pg1WJ8E, NIgPK1hMhVy.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().Cast<FamilyInstance>()
						.Where((FamilyInstance b) =>
						{
							BoundingBoxXYZ boundingBoxXYZ2 = ((Element)b).get_BoundingBox((View)NIgPK1hMhVy) ?? ((Element)b).get_BoundingBox((View)null);
							return boundingBoxXYZ2 != null && boundingBoxXYZ2.Max.X > elAPKgHx7F0 + 0.9842519685039369 && boundingBoxXYZ2.Min.X < eQCPKaaZrZb - 0.9842519685039369 && boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X > (boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y) * 2.0;
						})
						.ToList())
					{
						BoundingBoxXYZ boundingBoxXYZ = ((Element)item2).get_BoundingBox((View)NIgPK1hMhVy) ?? ((Element)item2).get_BoundingBox((View)null);
						if (boundingBoxXYZ != null)
						{
							list2.Add((boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) * 0.5);
						}
					}
					List<double> list3 = jZcCikulnD6(list2.OrderBy((double v) => v).ToList(), 1.9685039370078738);
					for (int num3 = 0; num3 < list3.Count - 1; num3++)
					{
						double num4 = list3[num3];
						double num5 = list3[num3 + 1];
						double ITRPK4ItgC1 = (elAPKgHx7F0 + eQCPKaaZrZb) * 0.5;
						double YdMPKothMcQ = (num4 + num5) * 0.5;
						XYZ xYZ5 = new XYZ(ITRPK4ItgC1, YdMPKothMcQ, z);
						Floor floor = list.FirstOrDefault((Floor fl) =>
						{
							BoundingBoxXYZ boundingBoxXYZ2 = ((Element)fl).get_BoundingBox((View)NIgPK1hMhVy) ?? ((Element)fl).get_BoundingBox((View)null);
							return boundingBoxXYZ2 != null && ITRPK4ItgC1 >= boundingBoxXYZ2.Min.X && ITRPK4ItgC1 <= boundingBoxXYZ2.Max.X && YdMPKothMcQ >= boundingBoxXYZ2.Min.Y && YdMPKothMcQ <= boundingBoxXYZ2.Max.Y;
						});
						if (floor != null)
						{
							bool flag = false;
							if (familySymbol != null)
							{
								try
								{
									if (k81Pg1WJ8E.Create.NewFamilyInstance(xYZ5, familySymbol, NIgPK1hMhVy) != null)
									{
										((Sx20iwPguZDi1fiPaOdk)object_1).UeiPgzFaBha++;
										flag = true;
									}
								}
								catch
								{
								}
							}
							if (!flag)
							{
								try
								{
									if (IndependentTag.Create(k81Pg1WJ8E, NIgPK1hMhVy.Id, new Reference(floor), addLeader: false, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ5) != null)
									{
										((Sx20iwPguZDi1fiPaOdk)object_1).UeiPgzFaBha++;
										flag = true;
									}
								}
								catch
								{
								}
							}
							if (flag || !(defaultElementTypeId != null) || !(defaultElementTypeId != ElementId.InvalidElementId))
							{
								continue;
							}
							try
							{
								double num6 = 100.0;
								Parameter parameter2 = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
								if (parameter2 != null)
								{
									num6 = Math.Round(parameter2.AsDouble() * 304.8);
								}
								double num7 = 0.0;
								Parameter parameter3 = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM);
								if (parameter3 != null)
								{
									num7 = parameter3.AsDouble() * 0.3048;
								}
								double num8 = num + num7;
								string arg = ((num8 < 0.0) ? "" : "+");
								string text = $"FL {arg}{num8:0.000}\nHs={num6}";
								if (TextNote.Create(k81Pg1WJ8E, NIgPK1hMhVy.Id, xYZ5, text, defaultElementTypeId) != null)
								{
									((Sx20iwPguZDi1fiPaOdk)object_1).UeiPgzFaBha++;
								}
							}
							catch
							{
							}
						}
						else if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.iXsPgJ0f6eZ)
						{
							try
							{
								double num9 = 125.0 / 381.0;
								XYZ endpoint = new XYZ(elAPKgHx7F0 + num9, num4 + num9, z);
								XYZ endpoint2 = new XYZ(eQCPKaaZrZb - num9, num5 - num9, z);
								XYZ endpoint3 = new XYZ(elAPKgHx7F0 + num9, num5 - num9, z);
								XYZ endpoint4 = new XYZ(eQCPKaaZrZb - num9, num4 + num9, z);
								k81Pg1WJ8E.Create.NewDetailCurve(NIgPK1hMhVy, Line.CreateBound(endpoint, endpoint2));
								k81Pg1WJ8E.Create.NewDetailCurve(NIgPK1hMhVy, Line.CreateBound(endpoint3, endpoint4));
								((Sx20iwPguZDi1fiPaOdk)object_1).UeiPgzFaBha += 2;
							}
							catch
							{
							}
						}
					}
				}
			}
			if (!((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.iXsPgJ0f6eZ)
			{
				continue;
			}
			foreach (Element item3 in new FilteredElementCollector(k81Pg1WJ8E, NIgPK1hMhVy.Id).OfCategory(BuiltInCategory.OST_ShaftOpening).WhereElementIsNotElementType().ToList())
			{
				foreach (double[] item4 in ff3CigkZIE9(item3, NIgPK1hMhVy))
				{
					try
					{
						XYZ endpoint5 = new XYZ(item4[0], item4[1], z);
						XYZ endpoint6 = new XYZ(item4[2], item4[3], z);
						XYZ endpoint7 = new XYZ(item4[0], item4[3], z);
						XYZ endpoint8 = new XYZ(item4[2], item4[1], z);
						k81Pg1WJ8E.Create.NewDetailCurve(NIgPK1hMhVy, Line.CreateBound(endpoint5, endpoint6));
						k81Pg1WJ8E.Create.NewDetailCurve(NIgPK1hMhVy, Line.CreateBound(endpoint7, endpoint8));
						((Sx20iwPguZDi1fiPaOdk)object_1).UeiPgzFaBha += 2;
					}
					catch
					{
					}
				}
			}
		}
		if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.v5tPgS1OcJ6 <= 0L)
		{
			if (!string.IsNullOrWhiteSpace(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.NhuPgyOYTAb))
			{
				string C6CPKFnEkik = dJHCidnjBaI(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.NhuPgyOYTAb);
				((Sx20iwPguZDi1fiPaOdk)object_1).l7XPgAkxGyT = new FilteredElementCollector(k81Pg1WJ8E).OfClass(typeof(View)).Cast<View>().FirstOrDefault((View v) => !v.IsTemplate && (v.ViewType == ViewType.Legend || v.ViewType == ViewType.DraftingView) && dJHCidnjBaI(v.Name).Contains(C6CPKFnEkik));
			}
		}
		else
		{
			((Sx20iwPguZDi1fiPaOdk)object_1).l7XPgAkxGyT = k81Pg1WJ8E.GetElement(new ElementId(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.v5tPgS1OcJ6)) as View;
		}
		((Sx20iwPguZDi1fiPaOdk)object_1).Log("Step5", string.Format("Da dat {0} ky hieu 2D o san/ranh/lo mo. Legend keo vao Sheet: {1}.", ((Sx20iwPguZDi1fiPaOdk)object_1).UeiPgzFaBha, (((Sx20iwPguZDi1fiPaOdk)object_1).l7XPgAkxGyT != null) ? ((Element)((Sx20iwPguZDi1fiPaOdk)object_1).l7XPgAkxGyT).Name : "Khong"));
	}

	private static void t4JCi0i42Ry(object object_1)
	{
		if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.AttachSchedule)
		{
			string string_;
			if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "pile_layout_plan")
			{
				string_ = "pile";
			}
			else if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "foundation_layout_plan")
			{
				string_ = "foundation";
			}
			else
			{
				string_ = ((!(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "column_layout_plan")) ? "beam" : "column");
			}
			Rr5Ci2PAHQE(object_1, ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.n98PgX04n79, ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.AW4Pg2dTlQF ?? "BẢNG THỐNG KÊ CẤU KIỆN", ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.vsAPg0sKdHB ?? "beam", string_);
		}
		if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.AttachSecondarySchedule)
		{
			string string_2 = ((!string.IsNullOrWhiteSpace(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.WNLPgIJg5IH)) ? ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.WNLPgIJg5IH : "5.HT-THỐNG KÊ DẦM MÓNG");
			Rr5Ci2PAHQE(object_1, ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.MVmPgf4WdrF, string_2, "beam", "foundation_beam");
		}
		((Sx20iwPguZDi1fiPaOdk)object_1).Log("Step6", "Da chuan bi " + ((Sx20iwPguZDi1fiPaOdk)object_1).GY2PgF0gNGT.Count + " Schedule cau kien (" + string.Join(", ", ((Sx20iwPguZDi1fiPaOdk)object_1).GY2PgF0gNGT.Select((ViewSchedule s) => s.Name)) + ").");
	}

	private static void Rr5Ci2PAHQE(object object_1, long long_0, string string_0, string string_1, string string_2)
	{
		Document k81Pg1WJ8E = ((Sx20iwPguZDi1fiPaOdk)object_1).k81Pg1WJ8E5;
		if (long_0 > 0L)
		{
			ViewSchedule g2WPKt5uVJ2 = k81Pg1WJ8E.GetElement(new ElementId(long_0)) as ViewSchedule;
			if (g2WPKt5uVJ2 != null && !g2WPKt5uVJ2.IsTemplate)
			{
				if (!((Sx20iwPguZDi1fiPaOdk)object_1).GY2PgF0gNGT.Any((ViewSchedule x) => x.Id == g2WPKt5uVJ2.Id))
				{
					((Sx20iwPguZDi1fiPaOdk)object_1).GY2PgF0gNGT.Add(g2WPKt5uVJ2);
				}
				return;
			}
		}
		List<ViewSchedule> list_ = (from ViewSchedule s in new FilteredElementCollector(k81Pg1WJ8E).OfClass(typeof(ViewSchedule))
			where !s.IsTemplate && !s.Name.StartsWith("<", StringComparison.OrdinalIgnoreCase)
			select s).ToList();
		ViewSchedule fBWPKdglwGZ = g7NCiBXC2EX(list_, string_0, string_2);
		if (fBWPKdglwGZ == null)
		{
			bool flag = string_1.IndexOf("col", StringComparison.OrdinalIgnoreCase) >= 0;
			bool flag2 = string_1.IndexOf("found", StringComparison.OrdinalIgnoreCase) >= 0;
			JArray jArray = new JArray
			{
				new JObject
				{
					["name"] = "Mark",
					["header"] = (flag ? "TÊN CỘT" : ((!flag2) ? "TÊN DẦM" : "TÊN MÓNG"))
				},
				new JObject
				{
					["name"] = "Type",
					["header"] = ((!flag2) ? "TIẾT DIỆN (MM)" : "KÍCH THƯỚC (mm)")
				},
				new JObject
				{
					["name"] = "Count",
					["header"] = "SỐ LƯỢNG",
					["total"] = true
				}
			};
			if (flag2 || ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "foundation_layout_plan")
			{
				jArray.Add(new JObject
				{
					["name"] = "Volume",
					["header"] = "KHỐI LƯỢNG (m3)",
					["total"] = true
				});
			}
			JObject object_2 = new JObject
			{
				["name"] = string_0,
				["category"] = string_1,
				["fields"] = jArray,
				["sort"] = new JArray
				{
					new JObject { ["field"] = "Mark" }
				},
				["itemize"] = false,
				["grand_total"] = true
			};
			McpToolResult mcpToolResult = new McpToolResult();
			ViewTitleOnSheetMcpTools.Oo5LpFWB7rM(object_2, ((Sx20iwPguZDi1fiPaOdk)object_1).R1EPg7AoO3c, k81Pg1WJ8E, mcpToolResult);
			if (mcpToolResult.Success && mcpToolResult.Data["schedule_id"] != null)
			{
				long id = mcpToolResult.Data.Value<long>("schedule_id");
				if (k81Pg1WJ8E.GetElement(new ElementId(id)) is ViewSchedule item)
				{
					((Sx20iwPguZDi1fiPaOdk)object_1).GY2PgF0gNGT.Add(item);
				}
			}
		}
		else if (!((Sx20iwPguZDi1fiPaOdk)object_1).GY2PgF0gNGT.Any((ViewSchedule x) => x.Id == fBWPKdglwGZ.Id))
		{
			((Sx20iwPguZDi1fiPaOdk)object_1).GY2PgF0gNGT.Add(fBWPKdglwGZ);
		}
	}

	private static void yt6CifdHSlJ(object object_1)
	{
		Document k81Pg1WJ8E = ((Sx20iwPguZDi1fiPaOdk)object_1).k81Pg1WJ8E5;
		if (((Sx20iwPguZDi1fiPaOdk)object_1).EOpPgghM9tu.Count == 0)
		{
			return;
		}
		k81Pg1WJ8E.Regenerate();
		List<FamilySymbol> source = new FilteredElementCollector(k81Pg1WJ8E).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>()
			.ToList();
		FamilySymbol familySymbol = null;
		if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cdFPgrnCcVG > 0L)
		{
			familySymbol = k81Pg1WJ8E.GetElement(new ElementId(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cdFPgrnCcVG)) as FamilySymbol;
		}
		if (familySymbol == null)
		{
			familySymbol = source.FirstOrDefault((FamilySymbol s) => dJHCidnjBaI(s.Name).Contains("a3")) ?? source.FirstOrDefault();
		}
		List<ViewSheet> list = new FilteredElementCollector(k81Pg1WJ8E).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().ToList();
		List<Viewport> list2 = new FilteredElementCollector(k81Pg1WJ8E).OfClass(typeof(Viewport)).Cast<Viewport>().ToList();
		HashSet<long> hashSet = new HashSet<long>(((IEnumerable<ViewPlan>)((Sx20iwPguZDi1fiPaOdk)object_1).EOpPgghM9tu).Select((Func<ViewPlan, long>)((ViewPlan v) => v.Id.bqynAg4Pog4())));
		foreach (Viewport item in list2)
		{
			if (hashSet.Contains(item.ViewId.bqynAg4Pog4()))
			{
				try
				{
					k81Pg1WJ8E.Delete(item.Id);
				}
				catch
				{
				}
			}
		}
		k81Pg1WJ8E.Regenerate();
		ElementId defaultElementTypeId = k81Pg1WJ8E.GetDefaultElementTypeId(ElementTypeGroup.TextNoteType);
		int num = Math.Max(1, ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.ViewsPerSheet);
		int num2 = 1;
		for (int num3 = 0; num3 < ((Sx20iwPguZDi1fiPaOdk)object_1).EOpPgghM9tu.Count; num3 += num)
		{
			List<ViewPlan> list3 = ((Sx20iwPguZDi1fiPaOdk)object_1).EOpPgghM9tu.Skip(num3).Take(num).ToList();
			string QwdPEVourX4 = ((((Sx20iwPguZDi1fiPaOdk)object_1).EOpPgghM9tu.Count == 1 && !((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.SheetPrefix.EndsWith("-")) ? ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.SheetPrefix : $"{((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.SheetPrefix.TrimEnd('-')}-{num2:D2}");
			List<string> values = list3.Select((ViewPlan v) => ((v.GenLevel != null) ? v.GenLevel.Name : v.Name).Replace("TẦNG ", "").Trim()).ToList();
			string text = ((!(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "pile_layout_plan") && !(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "foundation_layout_plan")) ? string.Format("{0} - TẦNG {1}", ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.SheetTitlePrefix, string.Join(", ", values)) : ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.SheetTitlePrefix);
			ViewSheet viewSheet = list.FirstOrDefault((ViewSheet s) => string.Equals(s.SheetNumber, QwdPEVourX4, StringComparison.OrdinalIgnoreCase));
			if (viewSheet != null && !sLdCiqshD3L(k81Pg1WJ8E, viewSheet, text))
			{
				string text2 = QwdPEVourX4;
				string name = viewSheet.Name;
				string arg = ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.SheetPrefix.TrimEnd('-');
				viewSheet = null;
				for (int num4 = 1; num4 <= 99; num4++)
				{
					string ywrPEs0JRTX = $"{arg}-{num4:D2}";
					ViewSheet viewSheet2 = list.FirstOrDefault((ViewSheet s) => string.Equals(s.SheetNumber, ywrPEs0JRTX, StringComparison.OrdinalIgnoreCase));
					if (viewSheet2 == null)
					{
						QwdPEVourX4 = ywrPEs0JRTX;
						break;
					}
					if (sLdCiqshD3L(k81Pg1WJ8E, viewSheet2, text))
					{
						QwdPEVourX4 = ywrPEs0JRTX;
						viewSheet = viewSheet2;
						break;
					}
				}
				((Sx20iwPguZDi1fiPaOdk)object_1).Warn("Step7", $"So hieu {text2} da thuoc Sheet '{name}' -> khong ghi de, dung so hieu {QwdPEVourX4} cho '{text}'.");
			}
			if (viewSheet == null && familySymbol != null)
			{
				if (!familySymbol.IsActive)
				{
					familySymbol.Activate();
				}
				viewSheet = ViewSheet.Create(k81Pg1WJ8E, familySymbol.Id);
				try
				{
					viewSheet.SheetNumber = QwdPEVourX4;
				}
				catch
				{
				}
				list.Add(viewSheet);
			}
			if (viewSheet == null)
			{
				continue;
			}
			try
			{
				viewSheet.Name = text;
			}
			catch
			{
			}
			foreach (ElementId item2 in viewSheet.GetAllViewports().ToList())
			{
				try
				{
					k81Pg1WJ8E.Delete(item2);
				}
				catch
				{
				}
			}
			k81Pg1WJ8E.Regenerate();
			double num5 = 212.0;
			JArray jArray = new JArray();
			if (list3.Count != 1)
			{
				double[] array = new double[2] { 222.0, 102.0 };
				for (int num6 = 0; num6 < list3.Count; num6++)
				{
					double num7 = ((num6 >= array.Length) ? (222.0 - (double)num6 * 115.0) : array[num6]);
					XYZ point = new XYZ(num5 / 304.8, num7 / 304.8, 0.0);
					if (Viewport.CanAddViewToSheet(k81Pg1WJ8E, viewSheet.Id, list3[num6].Id))
					{
						Viewport viewport = Viewport.Create(k81Pg1WJ8E, viewSheet.Id, list3[num6].Id, point);
						if (viewport != null)
						{
							jArray.Add(viewport.Id.bqynAg4Pog4());
						}
					}
				}
			}
			else
			{
				XYZ point2 = new XYZ(num5 / 304.8, 0.5314960629921259, 0.0);
				if (Viewport.CanAddViewToSheet(k81Pg1WJ8E, viewSheet.Id, list3[0].Id))
				{
					Viewport viewport2 = Viewport.Create(k81Pg1WJ8E, viewSheet.Id, list3[0].Id, point2);
					if (viewport2 != null)
					{
						jArray.Add(viewport2.Id.bqynAg4Pog4());
					}
				}
			}
			JArray jArray2 = new JArray();
			if (((Sx20iwPguZDi1fiPaOdk)object_1).GY2PgF0gNGT.Count > 0)
			{
				HashSet<ElementId> hashSet2 = new HashSet<ElementId>(((Sx20iwPguZDi1fiPaOdk)object_1).GY2PgF0gNGT.Select((ViewSchedule s) => s.Id));
				List<ScheduleSheetInstance> list4 = new FilteredElementCollector(k81Pg1WJ8E, viewSheet.Id).OfClass(typeof(ScheduleSheetInstance)).Cast<ScheduleSheetInstance>().ToList();
				foreach (ScheduleSheetInstance item3 in list4.ToList())
				{
					if (!item3.IsTitleblockRevisionSchedule && !hashSet2.Contains(item3.ScheduleId))
					{
						try
						{
							k81Pg1WJ8E.Delete(item3.Id);
							list4.Remove(item3);
						}
						catch
						{
						}
					}
				}
				if (!(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "foundation_layout_plan") && ((Sx20iwPguZDi1fiPaOdk)object_1).GY2PgF0gNGT.Count < 2)
				{
					ViewSchedule WEfPECWI5wi = uoiCiWGinR6(object_1, ((Sx20iwPguZDi1fiPaOdk)object_1).GY2PgF0gNGT[0], list3);
					if (!nOaCiSZrsXR(WEfPECWI5wi))
					{
						if (list4.Any((ScheduleSheetInstance si) => si.ScheduleId == WEfPECWI5wi.Id))
						{
							jArray2.Add(WEfPECWI5wi.Name);
						}
						else
						{
							try
							{
								if (ScheduleSheetInstance.Create(k81Pg1WJ8E, viewSheet.Id, WEfPECWI5wi.Id, new XYZ(20.0 / 381.0, 475.0 / 508.0, 0.0)) != null)
								{
									jArray2.Add(WEfPECWI5wi.Name);
								}
							}
							catch
							{
							}
						}
					}
					else
					{
						((Sx20iwPguZDi1fiPaOdk)object_1).Warn("Step7", string.Format("Bang '{0}' khong co dong du lieu nao -> khong dat len Sheet {1}. Kiem tra bo loc cua bang.", (WEfPECWI5wi != null) ? WEfPECWI5wi.Name : "?", QwdPEVourX4));
					}
				}
				else
				{
					double[] array2 = new double[2] { 242.0, 330.0 };
					for (int num8 = 0; num8 < ((Sx20iwPguZDi1fiPaOdk)object_1).GY2PgF0gNGT.Count; num8++)
					{
						ViewSchedule haOPEUN6jv5 = ((Sx20iwPguZDi1fiPaOdk)object_1).GY2PgF0gNGT[num8];
						if (nOaCiSZrsXR(haOPEUN6jv5))
						{
							((Sx20iwPguZDi1fiPaOdk)object_1).Warn("Step7", $"Bang '{haOPEUN6jv5.Name}' khong co dong du lieu nao -> khong dat len Sheet {QwdPEVourX4}. Kiem tra bo loc cua bang.");
							continue;
						}
						if (list4.Any((ScheduleSheetInstance si) => si.ScheduleId == haOPEUN6jv5.Id))
						{
							jArray2.Add(haOPEUN6jv5.Name);
							continue;
						}
						double num9 = ((num8 < array2.Length) ? array2[num8] : (242.0 + (double)num8 * 85.0));
						try
						{
							if (ScheduleSheetInstance.Create(k81Pg1WJ8E, viewSheet.Id, haOPEUN6jv5.Id, new XYZ(num9 / 304.8, 65.0 / 254.0, 0.0)) != null)
							{
								jArray2.Add(haOPEUN6jv5.Name);
							}
						}
						catch
						{
						}
					}
				}
			}
			string text3 = null;
			if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.PlaceMaterialNotes)
			{
				bool flag = false;
				if (!(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.fv0PgDuCRSe == "existing_legend") || ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.CUHPgbWkjPG <= 0L)
				{
					if (((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.fv0PgDuCRSe == "existing_sheet_note" && ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.CUHPgbWkjPG > 0L && ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.XLSPgv56RkU > 0L)
					{
						if (viewSheet.Id.bqynAg4Pog4() == ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.XLSPgv56RkU)
						{
							flag = true;
						}
						else
						{
							ViewSheet viewSheet3 = k81Pg1WJ8E.GetElement(new ElementId(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.XLSPgv56RkU)) as ViewSheet;
							Element element = k81Pg1WJ8E.GetElement(new ElementId(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.CUHPgbWkjPG));
							if (viewSheet3 != null && element != null)
							{
								ICollection<ElementId> collection = new FilteredElementCollector(k81Pg1WJ8E, viewSheet.Id).OfClass(typeof(TextNote)).ToElementIds();
								if (collection.Count > 0)
								{
									try
									{
										k81Pg1WJ8E.Delete(collection);
									}
									catch
									{
									}
								}
								try
								{
									ICollection<ElementId> collection2 = ElementTransformUtils.CopyElements(viewSheet3, new List<ElementId> { element.Id }, viewSheet, Transform.Identity, new CopyPasteOptions());
									if (collection2 != null && collection2.Count > 0)
									{
										flag = true;
									}
								}
								catch
								{
								}
							}
						}
					}
				}
				else if (k81Pg1WJ8E.GetElement(new ElementId(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.CUHPgbWkjPG)) is View view && Viewport.CanAddViewToSheet(k81Pg1WJ8E, viewSheet.Id, view.Id))
				{
					try
					{
						if (Viewport.Create(k81Pg1WJ8E, viewSheet.Id, view.Id, new XYZ(0.18044619422572178, 75.0 / 508.0, 0.0)) != null)
						{
							text3 = view.Name;
							flag = true;
						}
					}
					catch
					{
					}
				}
				if (!flag && defaultElementTypeId != null && defaultElementTypeId != ElementId.InvalidElementId && new FilteredElementCollector(k81Pg1WJ8E, viewSheet.Id).OfClass(typeof(TextNote)).GetElementCount() <= 0)
				{
					string text4 = ((((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "pile_layout_plan") ? "GHI CHÚ:\n1. THÔNG SỐ THIẾT KẾ\n- SỬ DỤNG CỌC LY TÂM PC-D300A\n- SỨC CHỊU TẢI TÍNH TOÁN 1 CỌC ĐƠN : Ptk = 60 (TẤN)\n2. SỐ LIỆU THI CÔNG CỌC\n- PHẦN CỌC NGÀM VÀO ĐÀI: 0,1M\n- CỌC ĐẠT CHIỀU SÂU THIẾT KẾ, MŨI CỌC TỰA VÀO LỚP ĐẤT TỐT.\n3. LỰC ÉP TỐI THIỂU Pmin= 100T, LỰC ÉP TỐI ĐA Pmax= 120T\n4. CẦN TIẾN HÀNH KIỂM TRA CHÍNH XÁC TỌA ĐỘ CỦA CÁC CỌC TRƯỚC KHI ÉP." : "VẬT LIỆU SỬ DỤNG\n- BÊ TÔNG MÓNG, CỘT, DẦM, SÀN B20 (MÁC 250)\n- THÉP : Ø>=10 (CB400-V), Rs =350 MPa\n         Ø<10 (CB240-T), Rs =210 MPa\n- LỚP BÊ TÔNG BẢO VỆ MÓNG abv= 50mm\n- LỚP BÊ TÔNG BẢO VỆ DẦM, CỘT abv= 25mm\n- LỚP BÊ TÔNG BẢO VỆ SÀN, CẦU THANG abv= 20mm");
					try
					{
						TextNote.Create(k81Pg1WJ8E, viewSheet.Id, new XYZ(20.0 / 381.0, 145.0 / 762.0, 0.0), text4, defaultElementTypeId);
					}
					catch
					{
					}
				}
			}
			if (((Sx20iwPguZDi1fiPaOdk)object_1).l7XPgAkxGyT != null && Viewport.CanAddViewToSheet(k81Pg1WJ8E, viewSheet.Id, ((Element)((Sx20iwPguZDi1fiPaOdk)object_1).l7XPgAkxGyT).Id))
			{
				try
				{
					if (Viewport.Create(k81Pg1WJ8E, viewSheet.Id, ((Element)((Sx20iwPguZDi1fiPaOdk)object_1).l7XPgAkxGyT).Id, new XYZ(0.18044619422572178, 75.0 / 508.0, 0.0)) != null)
					{
						text3 = ((Element)((Sx20iwPguZDi1fiPaOdk)object_1).l7XPgAkxGyT).Name;
					}
				}
				catch
				{
				}
			}
			k81Pg1WJ8E.Regenerate();
			if (jArray.Count > 0)
			{
				try
				{
					ViewMcpTools.UvNLpu1fL0C(new JObject
					{
						["viewportIds"] = jArray,
						["mode"] = "crop"
					}, mcpToolResult_0: new McpToolResult(), uiapplication_0: ((Sx20iwPguZDi1fiPaOdk)object_1).R1EPg7AoO3c, document_0: k81Pg1WJ8E);
				}
				catch
				{
				}
			}
			VSKCiEgMCuN(object_1, viewSheet, jArray);
			((Sx20iwPguZDi1fiPaOdk)object_1).tAtPgY561TJ.Add(viewSheet);
			((Sx20iwPguZDi1fiPaOdk)object_1).HmVPasKbDdd.Add(new JObject
			{
				["sheet_id"] = viewSheet.Id.bqynAg4Pog4(),
				["sheet_number"] = viewSheet.SheetNumber,
				["sheet_name"] = viewSheet.Name,
				["viewport_ids"] = jArray,
				["schedules"] = jArray2,
				["legend"] = text3 ?? ""
			});
			num2++;
		}
		((Sx20iwPguZDi1fiPaOdk)object_1).Log("Step7", $"Da dan trang hoan chinh {((Sx20iwPguZDi1fiPaOdk)object_1).tAtPgY561TJ.Count} to Sheet.");
	}

	private static void xy0CiIxOodJ(View view_0)
	{
		try
		{
			ICollection<ElementId> nonControlledTemplateParameterIds = view_0.GetNonControlledTemplateParameterIds();
			HashSet<long> hashSet = new HashSet<long>(((IEnumerable<ElementId>)view_0.GetTemplateParameterIds()).Select((Func<ElementId, long>)((ElementId id) => id.bqynAg4Pog4())));
			HashSet<long> hashSet2 = new HashSet<long>(((IEnumerable<ElementId>)nonControlledTemplateParameterIds).Select((Func<ElementId, long>)((ElementId id) => id.bqynAg4Pog4())));
			BuiltInParameter[] array = new BuiltInParameter[3]
			{
				BuiltInParameter.VIEW_SCALE,
				BuiltInParameter.VIEW_SCALE_PULLDOWN_METRIC,
				BuiltInParameter.VIEW_SCALE_PULLDOWN_IMPERIAL
			};
			bool flag = false;
			BuiltInParameter[] array2 = array;
			foreach (BuiltInParameter builtInParameter in array2)
			{
				long item = (int)builtInParameter;
				if (hashSet.Contains(item) && !hashSet2.Contains(item))
				{
					nonControlledTemplateParameterIds.Add(new ElementId(builtInParameter));
					flag = true;
				}
			}
			if (flag)
			{
				view_0.SetNonControlledTemplateParameterIds(nonControlledTemplateParameterIds);
			}
		}
		catch
		{
		}
	}

	private static int ndaCiykPSPb(object object_1)
	{
		Document k81Pg1WJ8E = ((Sx20iwPguZDi1fiPaOdk)object_1).k81Pg1WJ8E5;
		int num = 0;
		try
		{
			k81Pg1WJ8E.Regenerate();
		}
		catch
		{
		}
		foreach (ViewPlan item in ((Sx20iwPguZDi1fiPaOdk)object_1).EOpPgghM9tu)
		{
			List<Dimension> list;
			try
			{
				list = new FilteredElementCollector(k81Pg1WJ8E, item.Id).OfClass(typeof(Dimension)).Cast<Dimension>().ToList();
			}
			catch
			{
				continue;
			}
			foreach (Dimension item2 in list)
			{
				try
				{
					if (item2.DimensionShape == DimensionShape.Linear && new DimensionTextOffsetHelper(item2, 0.5).B1Bsn6xX9ev(1.5))
					{
						num++;
					}
				}
				catch
				{
				}
			}
		}
		return num;
	}

	private static bool nOaCiSZrsXR(ViewSchedule viewSchedule_0)
	{
		try
		{
			if (viewSchedule_0 == null)
			{
				return true;
			}
			TableSectionData sectionData = viewSchedule_0.GetTableData().GetSectionData(SectionType.Body);
			if (sectionData != null)
			{
				int showHeaders = (viewSchedule_0.Definition.ShowHeaders ? 1 : 0);
				return sectionData.NumberOfRows <= showHeaders;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static ViewSchedule uoiCiWGinR6(object object_1, object object_2, List<ViewPlan> list_0)
	{
		if (object_2 == null || list_0 == null || list_0.Count != 1)
		{
			return (ViewSchedule)object_2;
		}
		if (!(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl != "column_layout_plan") || !(((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl != "structural_floor_plan"))
		{
			Level genLevel = list_0[0].GenLevel;
			if (genLevel != null)
			{
				Document k81Pg1WJ8E = ((Sx20iwPguZDi1fiPaOdk)object_1).k81Pg1WJ8E5;
				ViewSchedule viewSchedule = null;
				bool flag = false;
				try
				{
					string E92PEe9jkrI = ((Element)object_2).Name + " - " + genLevel.Name;
					viewSchedule = new FilteredElementCollector(k81Pg1WJ8E).OfClass(typeof(ViewSchedule)).Cast<ViewSchedule>().FirstOrDefault((ViewSchedule s) => !s.IsTemplate && string.Equals(s.Name, E92PEe9jkrI, StringComparison.OrdinalIgnoreCase));
					if (viewSchedule == null)
					{
						ElementId id = ((View)object_2).Duplicate(ViewDuplicateOption.Duplicate);
						viewSchedule = k81Pg1WJ8E.GetElement(id) as ViewSchedule;
						if (viewSchedule == null)
						{
							return (ViewSchedule)object_2;
						}
						flag = true;
						viewSchedule.Name = E92PEe9jkrI;
					}
					if (vrfCi85DG5D(viewSchedule, genLevel))
					{
						try
						{
							k81Pg1WJ8E.Regenerate();
						}
						catch
						{
						}
						return viewSchedule;
					}
					throw new InvalidOperationException("bang khong co truong tang de loc");
				}
				catch (Exception ex)
				{
					if (flag && viewSchedule != null)
					{
						try
						{
							k81Pg1WJ8E.Delete(viewSchedule.Id);
						}
						catch
						{
						}
					}
					((Sx20iwPguZDi1fiPaOdk)object_1).Warn("Step6", $"Khong loc duoc bang '{((Element)object_2).Name}' theo tang {genLevel.Name}: {ex.Message}. Dang dung bang goc (chua loc theo tang).");
					return (ViewSchedule)object_2;
				}
			}
			return (ViewSchedule)object_2;
		}
		return (ViewSchedule)object_2;
	}

	private static bool vrfCi85DG5D(ViewSchedule viewSchedule_0, Element element_0)
	{
		ScheduleDefinition definition = viewSchedule_0.Definition;
		HashSet<long> MnpPEMY5h29 = new HashSet<long> { -1001350L, -1002063L, -1001383L, -1002062L, -1001352L, -1001952L };
		ScheduleField scheduleField = null;
		int fieldCount = definition.GetFieldCount();
		for (int i = 0; i < fieldCount; i++)
		{
			ScheduleField field = definition.GetField(i);
			if (field.ParameterId != null && MnpPEMY5h29.Contains(field.ParameterId.bqynAg4Pog4()))
			{
				scheduleField = field;
				break;
			}
		}
		if (scheduleField == null)
		{
			SchedulableField schedulableField = definition.GetSchedulableFields().FirstOrDefault((SchedulableField x) => x.FieldType == ScheduleFieldType.Instance && x.ParameterId != null && MnpPEMY5h29.Contains(x.ParameterId.bqynAg4Pog4()));
			if (schedulableField == null)
			{
				return false;
			}
			scheduleField = definition.AddField(schedulableField);
			scheduleField.IsHidden = true;
		}
		int integerValue = scheduleField.FieldId.IntegerValue;
		for (int num = definition.GetFilterCount() - 1; num >= 0; num--)
		{
			if (definition.GetFilter(num).FieldId.IntegerValue == integerValue)
			{
				definition.RemoveFilter(num);
			}
		}
		definition.AddFilter(new ScheduleFilter(scheduleField.FieldId, ScheduleFilterType.Equal, element_0.Id));
		return true;
	}

	private static double XMVCi5RWu2k(List<double[]> list_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		bool flag = false;
		foreach (double[] item in list_0.OrderBy((double[] v) => v[0]))
		{
			if (flag)
			{
				if (item[0] > num3 + 1.0)
				{
					num += num3 - num2;
					num2 = item[0];
					num3 = item[1];
				}
				else
				{
					num3 = Math.Max(num3, item[1]);
				}
			}
			else
			{
				num2 = item[0];
				num3 = item[1];
				flag = true;
			}
		}
		if (flag)
		{
			num += num3 - num2;
		}
		return num;
	}

	private static void n18CiuebQHX(List<double[]> list_0, out double double_0, out double double_1)
	{
		double_0 = -1.0;
		double_1 = -1.0;
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MinValue;
		foreach (double[] item in list_0)
		{
			num = Math.Min(num, Math.Min(item[0], item[2]));
			num3 = Math.Max(num3, Math.Max(item[0], item[2]));
			num2 = Math.Min(num2, Math.Min(item[1], item[3]));
			num4 = Math.Max(num4, Math.Max(item[1], item[3]));
		}
		double num5 = num3 - num;
		double num6 = num4 - num2;
		if (!(num5 >= 50.0) || !(num6 >= 50.0))
		{
			return;
		}
		Dictionary<int, List<double[]>> dictionary = new Dictionary<int, List<double[]>>();
		Dictionary<int, List<double[]>> dictionary2 = new Dictionary<int, List<double[]>>();
		foreach (double[] item2 in list_0)
		{
			if (Math.Abs(item2[1] - item2[3]) >= 0.5 || !(Math.Abs(item2[0] - item2[2]) > 1.0))
			{
				if (Math.Abs(item2[0] - item2[2]) < 0.5 && Math.Abs(item2[1] - item2[3]) > 1.0)
				{
					int key = (int)Math.Round(item2[0]);
					if (!dictionary2.TryGetValue(key, out var value))
					{
						value = (dictionary2[key] = new List<double[]>());
					}
					value.Add(new double[2]
					{
						Math.Min(item2[1], item2[3]),
						Math.Max(item2[1], item2[3])
					});
				}
			}
			else
			{
				int key2 = (int)Math.Round(item2[1]);
				if (!dictionary.TryGetValue(key2, out var value2))
				{
					value2 = (dictionary[key2] = new List<double[]>());
				}
				value2.Add(new double[2]
				{
					Math.Min(item2[0], item2[2]),
					Math.Max(item2[0], item2[2])
				});
			}
		}
		double num7 = num2;
		double num8 = num3;
		foreach (KeyValuePair<int, List<double[]>> item3 in dictionary)
		{
			double num9 = item3.Key;
			if (num9 > num2 + 12.0 && num9 < num2 + 0.4 * num6 && num9 > num7 && XMVCi5RWu2k(item3.Value) >= 0.6 * num5)
			{
				num7 = num9;
				double_0 = num9 - num2;
			}
		}
		foreach (KeyValuePair<int, List<double[]>> item4 in dictionary2)
		{
			double num10 = item4.Key;
			if (num10 < num3 - 12.0 && num10 > num3 - 0.4 * num5 && num10 < num8 && XMVCi5RWu2k(item4.Value) >= 0.6 * num6)
			{
				num8 = num10;
				double_1 = num3 - num10;
			}
		}
	}

	private static string lhhCi1pMcdY(Document document_0, Element element_0)
	{
		return (document_0.PathName ?? document_0.Title ?? "") + "|" + ((element_0 != null) ? element_0.Name : "");
	}

	private static void bjiCi7kcvkq(Document document_0)
	{
		try
		{
			if (document_0.IsModifiable)
			{
				return;
			}
			long vaZPExTs72A = -2000280L;
			foreach (Family item in (from Family f in new FilteredElementCollector(document_0).OfClass(typeof(Family))
				where f.FamilyCategory != null && f.FamilyCategory.Id.bqynAg4Pog4() == vaZPExTs72A
				select f).ToList())
			{
				string key = lhhCi1pMcdY(document_0, item);
				if (F9ICeVMwGCQ.ContainsKey(key))
				{
					continue;
				}
				double[] value = new double[3] { -1.0, -1.0, 0.0 };
				Document document = null;
				try
				{
					if (item.IsEditable)
					{
						document = document_0.EditFamily(item);
						List<double[]> list = new List<double[]>();
						foreach (CurveElement item2 in new FilteredElementCollector(document).OfClass(typeof(CurveElement)).Cast<CurveElement>())
						{
							Line line = item2.GeometryCurve as Line;
							if (!(line == null) && line.IsBound)
							{
								XYZ endPoint = line.GetEndPoint(0);
								XYZ endPoint2 = line.GetEndPoint(1);
								list.Add(new double[4]
								{
									endPoint.X * 304.8,
									endPoint.Y * 304.8,
									endPoint2.X * 304.8,
									endPoint2.Y * 304.8
								});
							}
						}
						n18CiuebQHX(list, out var double_, out var double_2);
						value = new double[3] { double_, double_2, list.Count };
					}
				}
				catch
				{
				}
				finally
				{
					if (document != null)
					{
						try
						{
							document.Close(saveModified: false);
						}
						catch
						{
						}
					}
				}
				F9ICeVMwGCQ[key] = value;
			}
		}
		catch
		{
		}
	}

	private static uKeZpmPaUcsWq5J71jEw HhGCiO8ysUs(Document document_0, object object_1, object object_2, out string string_0, out bool bool_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 420.0;
		double num4 = 297.0;
		Element element = new FilteredElementCollector(document_0, ((Element)object_1).Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().FirstElement();
		BoundingBoxXYZ boundingBoxXYZ = element?.get_BoundingBox((View)object_1);
		if (boundingBoxXYZ != null)
		{
			num = boundingBoxXYZ.Min.X * 304.8;
			num2 = boundingBoxXYZ.Min.Y * 304.8;
			num3 = boundingBoxXYZ.Max.X * 304.8;
			num4 = boundingBoxXYZ.Max.Y * 304.8;
		}
		double double_ = num + 12.0;
		double double_2 = num4 - 12.0;
		if (object_2 == null || (((DQxyJVPgHTCyj3qoN543)object_2).WA5PgwsKrS1 < 0.0 && !(((DQxyJVPgHTCyj3qoN543)object_2).RN7PgQmaoR9 >= 0.0)))
		{
			double num5 = -1.0;
			double num6 = -1.0;
			double num7 = 0.0;
			if (element is FamilyInstance { Symbol: not null } familyInstance && F9ICeVMwGCQ.TryGetValue(lhhCi1pMcdY(document_0, familyInstance.Symbol.Family), out var value))
			{
				num5 = value[0];
				num6 = value[1];
				num7 = value[2];
			}
			bool flag = num5 > 0.0;
			bool flag2 = num6 > 0.0;
			double double_3 = ((!flag) ? (num2 + 12.0) : (num2 + num5 + 6.0));
			double double_4;
			if (flag2)
			{
				double_4 = num3 - num6 - 6.0;
			}
			else
			{
				double_4 = ((!flag) ? (num3 - 75.0) : (num3 - 12.0));
			}
			bool_0 = flag | flag2;
			string_0 = default;
			string_0 = default;
			ref string reference = ref string_0;
			string? text;
			if (flag & flag2)
			{
				text = "khung ten duoi + phai";
			}
			else if (flag)
			{
				text = $"khung ten nam duoi {num5:F0}mm";
			}
			else
			{
				text = (flag2 ? $"khung ten ben phai {num6:F0}mm" : "mac dinh, khong nhan dien duoc khung ten");
			}
			reference = text + $", Family khung ten co {num7:F0} net";
			return new uKeZpmPaUcsWq5J71jEw(double_, double_3, double_4, double_2);
		}
		double double_5 = ((((DQxyJVPgHTCyj3qoN543)object_2).WA5PgwsKrS1 <= 0.0) ? (num2 + 12.0) : (num2 + ((DQxyJVPgHTCyj3qoN543)object_2).WA5PgwsKrS1 + 6.0));
		double double_6 = ((!(((DQxyJVPgHTCyj3qoN543)object_2).RN7PgQmaoR9 <= 0.0)) ? (num3 - ((DQxyJVPgHTCyj3qoN543)object_2).RN7PgQmaoR9 - 6.0) : (num3 - 12.0));
		string_0 = "khai bao trong config";
		bool_0 = true;
		return new uKeZpmPaUcsWq5J71jEw(double_, double_5, double_6, double_2);
	}

	private static bool sLdCiqshD3L(object object_1, Element element_0, object object_2)
	{
		try
		{
			return string.Equals((element_0.Name ?? "").Trim(), ((string)(object_2 ?? "")).Trim(), StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	private static List<double[]> ff3CigkZIE9(Element element_0, View view_0)
	{
		List<double[]> list = new List<double[]>();
		try
		{
			CurveArray curveArray = ((element_0 is Opening { IsRectBoundary: false } opening) ? opening.BoundaryCurves : null);
			if (curveArray != null && curveArray.Size > 0)
			{
				List<Curve> list2 = new List<Curve>();
				foreach (Curve item in curveArray)
				{
					if (item != null && item.IsBound)
					{
						list2.Add(item);
					}
				}
				int count = list2.Count;
				int[] array = new int[count];
				for (int i = 0; i < count; i++)
				{
					array[i] = i;
				}
				bool flag = true;
				while (flag)
				{
					flag = false;
					for (int j = 0; j < count; j++)
					{
						for (int k = j + 1; k < count; k++)
						{
							if (array[j] == array[k])
							{
								continue;
							}
							XYZ endPoint = list2[j].GetEndPoint(0);
							XYZ endPoint2 = list2[j].GetEndPoint(1);
							XYZ endPoint3 = list2[k].GetEndPoint(0);
							XYZ endPoint4 = list2[k].GetEndPoint(1);
							if (endPoint.DistanceTo(endPoint3) >= 0.01 && !(endPoint.DistanceTo(endPoint4) < 0.01) && !(endPoint2.DistanceTo(endPoint3) < 0.01) && !(endPoint2.DistanceTo(endPoint4) < 0.01))
							{
								continue;
							}
							int num = array[k];
							int num2 = array[j];
							for (int l = 0; l < count; l++)
							{
								if (array[l] == num)
								{
									array[l] = num2;
								}
							}
							flag = true;
						}
					}
				}
				foreach (int item2 in array.Distinct())
				{
					double num3 = double.MaxValue;
					double num4 = double.MaxValue;
					double num5 = double.MinValue;
					double num6 = double.MinValue;
					for (int m = 0; m < count; m++)
					{
						if (array[m] != item2)
						{
							continue;
						}
						foreach (XYZ item3 in list2[m].Tessellate())
						{
							num3 = Math.Min(num3, item3.X);
							num4 = Math.Min(num4, item3.Y);
							num5 = Math.Max(num5, item3.X);
							num6 = Math.Max(num6, item3.Y);
						}
					}
					if (num5 - num3 > 0.05 && num6 - num4 > 0.05)
					{
						list.Add(new double[4] { num3, num4, num5, num6 });
					}
				}
			}
		}
		catch
		{
			list.Clear();
		}
		if (list.Count == 0)
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0) ?? element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				list.Add(new double[4]
				{
					boundingBoxXYZ.Min.X,
					boundingBoxXYZ.Min.Y,
					boundingBoxXYZ.Max.X,
					boundingBoxXYZ.Max.Y
				});
			}
		}
		return list;
	}

	private static bool jmqCiaGgxxw(Element element_0, View view_0, out uKeZpmPaUcsWq5J71jEw uKeZpmPaUcsWq5J71jEw_0)
	{
		uKeZpmPaUcsWq5J71jEw_0 = new uKeZpmPaUcsWq5J71jEw(0.0, 0.0, 0.0, 0.0);
		try
		{
			if (element_0 is Viewport viewport)
			{
				Outline boxOutline = viewport.GetBoxOutline();
				uKeZpmPaUcsWq5J71jEw_0 = new uKeZpmPaUcsWq5J71jEw(boxOutline.MinimumPoint.X * 304.8, boxOutline.MinimumPoint.Y * 304.8, boxOutline.MaximumPoint.X * 304.8, boxOutline.MaximumPoint.Y * 304.8);
				try
				{
					Outline labelOutline = viewport.GetLabelOutline();
					if (labelOutline != null)
					{
						uKeZpmPaUcsWq5J71jEw_0 = uKeZpmPaUcsWq5J71jEw_0.OAYPaeLc9Pa(new uKeZpmPaUcsWq5J71jEw(labelOutline.MinimumPoint.X * 304.8, labelOutline.MinimumPoint.Y * 304.8, labelOutline.MaximumPoint.X * 304.8, labelOutline.MaximumPoint.Y * 304.8));
					}
				}
				catch
				{
				}
				return !(uKeZpmPaUcsWq5J71jEw_0.W <= 0.0) && uKeZpmPaUcsWq5J71jEw_0.H > 0.0;
			}
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0);
			if (boundingBoxXYZ == null)
			{
				return false;
			}
			uKeZpmPaUcsWq5J71jEw_0 = new uKeZpmPaUcsWq5J71jEw(boundingBoxXYZ.Min.X * 304.8, boundingBoxXYZ.Min.Y * 304.8, boundingBoxXYZ.Max.X * 304.8, boundingBoxXYZ.Max.Y * 304.8);
			return !(uKeZpmPaUcsWq5J71jEw_0.W <= 0.0) && uKeZpmPaUcsWq5J71jEw_0.H > 0.0;
		}
		catch
		{
			return false;
		}
	}

	private static void EEICiKes3ii(Document document_0, Element element_0, double double_0, double double_1)
	{
		if (!(Math.Abs(double_0) >= 0.05) && Math.Abs(double_1) < 0.05)
		{
			return;
		}
		XYZ xYZ = new XYZ(double_0 / 304.8, double_1 / 304.8, 0.0);
		if (!(element_0 is Viewport viewport))
		{
			if (element_0 is ScheduleSheetInstance scheduleSheetInstance)
			{
				scheduleSheetInstance.Point += xYZ;
			}
			else
			{
				ElementTransformUtils.MoveElement(document_0, element_0.Id, xYZ);
			}
		}
		else
		{
			viewport.SetBoxCenter(viewport.GetBoxCenter() + xYZ);
		}
	}

	private static void VSKCiEgMCuN(object object_1, object object_2, object object_3)
	{
		Document k81Pg1WJ8E = ((Sx20iwPguZDi1fiPaOdk)object_1).k81Pg1WJ8E5;
		try
		{
			k81Pg1WJ8E.Regenerate();
			uKeZpmPaUcsWq5J71jEw uKeZpmPaUcsWq5J71jEw_ = HhGCiO8ysUs(k81Pg1WJ8E, object_2, ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11, out var string_, out var bool_);
			if (!bool_)
			{
				((Sx20iwPguZDi1fiPaOdk)object_1).Warn("Step7", $"Sheet {((ViewSheet)object_2).SheetNumber}: khong nhan dien duoc vi tri dai khung ten -> bang / ghi chu co the de len khung ten. Truyen 'title_strip_bottom_mm' hoac 'title_strip_right_mm' de khai bao.");
			}
			if (!(uKeZpmPaUcsWq5J71jEw_.W >= 60.0) || !(uKeZpmPaUcsWq5J71jEw_.H >= 60.0))
			{
				return;
			}
			HashSet<long> hashSet = new HashSet<long>(((IEnumerable<JToken>)object_3).Select((JToken t) => (long)t));
			List<uKeZpmPaUcsWq5J71jEw> list = new List<uKeZpmPaUcsWq5J71jEw>();
			List<KeyValuePair<ScheduleSheetInstance, uKeZpmPaUcsWq5J71jEw>> list2 = new List<KeyValuePair<ScheduleSheetInstance, uKeZpmPaUcsWq5J71jEw>>();
			foreach (ScheduleSheetInstance item4 in new FilteredElementCollector(k81Pg1WJ8E, ((Element)object_2).Id).OfClass(typeof(ScheduleSheetInstance)).Cast<ScheduleSheetInstance>())
			{
				if (!item4.IsTitleblockRevisionSchedule && jmqCiaGgxxw(item4, (View)object_2, out var uKeZpmPaUcsWq5J71jEw_2))
				{
					list2.Add(new KeyValuePair<ScheduleSheetInstance, uKeZpmPaUcsWq5J71jEw>(item4, uKeZpmPaUcsWq5J71jEw_2));
				}
			}
			bool flag;
			if (flag = ((Sx20iwPguZDi1fiPaOdk)object_1).DeiPgOVlL11.cFlPgCARLBl == "foundation_layout_plan" || list2.Count >= 2)
			{
				list2 = list2.OrderByDescending((KeyValuePair<ScheduleSheetInstance, uKeZpmPaUcsWq5J71jEw> x) => x.Value.BNEPalCW7Qu).ToList();
			}
			double num = uKeZpmPaUcsWq5J71jEw_.X1;
			double num2 = uKeZpmPaUcsWq5J71jEw_.Y1;
			foreach (KeyValuePair<ScheduleSheetInstance, uKeZpmPaUcsWq5J71jEw> item5 in list2)
			{
				uKeZpmPaUcsWq5J71jEw value = item5.Value;
				double num3;
				double num4;
				if (!flag)
				{
					num3 = uKeZpmPaUcsWq5J71jEw_.BNEPalCW7Qu - value.BNEPalCW7Qu;
					num4 = num2 - value.Y1;
					num2 -= value.H + 4.0;
				}
				else
				{
					num3 = num - value.X1;
					num4 = uKeZpmPaUcsWq5J71jEw_.euvPaMBPObe - value.euvPaMBPObe;
					num -= value.W + 4.0;
				}
				EEICiKes3ii(k81Pg1WJ8E, item5.Key, num3, num4);
				uKeZpmPaUcsWq5J71jEw item = value.dlXPaLMLoMW(num3, num4);
				list.Add(item);
				if (!item.gbCPaiRUede(uKeZpmPaUcsWq5J71jEw_))
				{
					((Sx20iwPguZDi1fiPaOdk)object_1).Warn("Step7", $"Sheet {((ViewSheet)object_2).SheetNumber}: bang thong ke lon hon vung ve trong, can tach bang hoac giam so dong.");
				}
			}
			List<Element> list3 = new List<Element>();
			foreach (Element item6 in new FilteredElementCollector(k81Pg1WJ8E, ((Element)object_2).Id).OfClass(typeof(TextNote)))
			{
				list3.Add(item6);
			}
			foreach (ElementId allViewport in ((ViewSheet)object_2).GetAllViewports())
			{
				if (!hashSet.Contains(allViewport.bqynAg4Pog4()))
				{
					Element element = k81Pg1WJ8E.GetElement(allViewport);
					if (element != null)
					{
						list3.Add(element);
					}
				}
			}
			bool flag2 = false;
			uKeZpmPaUcsWq5J71jEw item2 = new uKeZpmPaUcsWq5J71jEw(0.0, 0.0, 0.0, 0.0);
			foreach (Element item7 in list3)
			{
				if (jmqCiaGgxxw(item7, (View)object_2, out var uKeZpmPaUcsWq5J71jEw_3))
				{
					item2 = (flag2 ? item2.OAYPaeLc9Pa(uKeZpmPaUcsWq5J71jEw_3) : uKeZpmPaUcsWq5J71jEw_3);
					flag2 = true;
				}
			}
			if (flag2)
			{
				if (!item2.gbCPaiRUede(uKeZpmPaUcsWq5J71jEw_))
				{
					double num5 = uKeZpmPaUcsWq5J71jEw_.BNEPalCW7Qu - item2.BNEPalCW7Qu;
					double num6 = uKeZpmPaUcsWq5J71jEw_.euvPaMBPObe - item2.euvPaMBPObe;
					foreach (Element item8 in list3)
					{
						try
						{
							EEICiKes3ii(k81Pg1WJ8E, item8, num5, num6);
						}
						catch
						{
						}
					}
					item2 = item2.dlXPaLMLoMW(num5, num6);
				}
				list.Add(item2);
			}
			List<Viewport> list4 = new List<Viewport>();
			foreach (ElementId allViewport2 in ((ViewSheet)object_2).GetAllViewports())
			{
				if (hashSet.Contains(allViewport2.bqynAg4Pog4()) && k81Pg1WJ8E.GetElement(allViewport2) is Viewport item3)
				{
					list4.Add(item3);
				}
			}
			if (list4.Count == 0)
			{
				return;
			}
			bool flag3 = false;
			uKeZpmPaUcsWq5J71jEw uKeZpmPaUcsWq5J71jEw2 = new uKeZpmPaUcsWq5J71jEw(0.0, 0.0, 0.0, 0.0);
			foreach (Viewport item9 in list4)
			{
				if (jmqCiaGgxxw(item9, (View)object_2, out var uKeZpmPaUcsWq5J71jEw_4))
				{
					uKeZpmPaUcsWq5J71jEw2 = (flag3 ? uKeZpmPaUcsWq5J71jEw2.OAYPaeLc9Pa(uKeZpmPaUcsWq5J71jEw_4) : uKeZpmPaUcsWq5J71jEw_4);
					flag3 = true;
				}
			}
			if (!flag3)
			{
				return;
			}
			double num7 = (uKeZpmPaUcsWq5J71jEw_.BNEPalCW7Qu + uKeZpmPaUcsWq5J71jEw_.X1) / 2.0 - (uKeZpmPaUcsWq5J71jEw2.BNEPalCW7Qu + uKeZpmPaUcsWq5J71jEw2.X1) / 2.0;
			double num8 = (uKeZpmPaUcsWq5J71jEw_.euvPaMBPObe + uKeZpmPaUcsWq5J71jEw_.Y1) / 2.0 - (uKeZpmPaUcsWq5J71jEw2.euvPaMBPObe + uKeZpmPaUcsWq5J71jEw2.Y1) / 2.0;
			uKeZpmPaUcsWq5J71jEw2 = uKeZpmPaUcsWq5J71jEw2.dlXPaLMLoMW(num7, num8);
			if (!uKeZpmPaUcsWq5J71jEw2.gbCPaiRUede(uKeZpmPaUcsWq5J71jEw_))
			{
				((Sx20iwPguZDi1fiPaOdk)object_1).Warn("Step7", $"Sheet {((ViewSheet)object_2).SheetNumber}: View ({uKeZpmPaUcsWq5J71jEw2.W:F0} x {uKeZpmPaUcsWq5J71jEw2.H:F0} mm) lon hon vung ve trong ({uKeZpmPaUcsWq5J71jEw_.W:F0} x {uKeZpmPaUcsWq5J71jEw_.H:F0} mm) -> tran kho, can giam ty le hoac tach Sheet.");
			}
			else
			{
				bool flag4 = true;
				for (int num9 = 0; num9 < 6; num9++)
				{
					bool flag5 = false;
					uKeZpmPaUcsWq5J71jEw uKeZpmPaUcsWq5J71jEw3 = new uKeZpmPaUcsWq5J71jEw(0.0, 0.0, 0.0, 0.0);
					foreach (uKeZpmPaUcsWq5J71jEw item10 in list)
					{
						if (uKeZpmPaUcsWq5J71jEw2.KgMPaCLrFSj(item10, 4.0))
						{
							uKeZpmPaUcsWq5J71jEw3 = item10;
							flag5 = true;
							break;
						}
					}
					if (!flag5)
					{
						break;
					}
					List<double[]> list5 = new List<double[]>();
					list5.Add(new double[2]
					{
						uKeZpmPaUcsWq5J71jEw3.X1 + 4.0 - uKeZpmPaUcsWq5J71jEw2.BNEPalCW7Qu,
						0.0
					});
					list5.Add(new double[2]
					{
						uKeZpmPaUcsWq5J71jEw3.BNEPalCW7Qu - 4.0 - uKeZpmPaUcsWq5J71jEw2.X1,
						0.0
					});
					list5.Add(new double[2]
					{
						0.0,
						uKeZpmPaUcsWq5J71jEw3.Y1 + 4.0 - uKeZpmPaUcsWq5J71jEw2.euvPaMBPObe
					});
					list5.Add(new double[2]
					{
						0.0,
						uKeZpmPaUcsWq5J71jEw3.euvPaMBPObe - 4.0 - uKeZpmPaUcsWq5J71jEw2.Y1
					});
					bool flag6 = false;
					foreach (double[] item11 in list5.OrderBy((double[] m) => Math.Abs(m[0]) + Math.Abs(m[1])))
					{
						uKeZpmPaUcsWq5J71jEw uKeZpmPaUcsWq5J71jEw4 = uKeZpmPaUcsWq5J71jEw2.dlXPaLMLoMW(item11[0], item11[1]);
						if (!uKeZpmPaUcsWq5J71jEw4.gbCPaiRUede(uKeZpmPaUcsWq5J71jEw_))
						{
							continue;
						}
						bool flag7 = false;
						foreach (uKeZpmPaUcsWq5J71jEw item12 in list)
						{
							if (uKeZpmPaUcsWq5J71jEw4.KgMPaCLrFSj(item12, 3.99))
							{
								flag7 = true;
								break;
							}
						}
						if (!flag7)
						{
							uKeZpmPaUcsWq5J71jEw2 = uKeZpmPaUcsWq5J71jEw4;
							num7 += item11[0];
							num8 += item11[1];
							flag6 = true;
							break;
						}
					}
					if (!flag6)
					{
						flag4 = false;
						break;
					}
				}
				if (!flag4)
				{
					double num10 = 0.0;
					foreach (uKeZpmPaUcsWq5J71jEw item13 in list)
					{
						num10 += (item13.BNEPalCW7Qu + item13.X1) / 2.0;
					}
					num10 /= (double)Math.Max(1, list.Count);
					double num11 = ((num10 >= (uKeZpmPaUcsWq5J71jEw2.BNEPalCW7Qu + uKeZpmPaUcsWq5J71jEw2.X1) / 2.0) ? (uKeZpmPaUcsWq5J71jEw_.BNEPalCW7Qu - uKeZpmPaUcsWq5J71jEw2.BNEPalCW7Qu) : (uKeZpmPaUcsWq5J71jEw_.X1 - uKeZpmPaUcsWq5J71jEw2.X1));
					uKeZpmPaUcsWq5J71jEw uKeZpmPaUcsWq5J71jEw5 = uKeZpmPaUcsWq5J71jEw2.dlXPaLMLoMW(num11, 0.0);
					double num12 = uKeZpmPaUcsWq5J71jEw_.euvPaMBPObe;
					double num13 = uKeZpmPaUcsWq5J71jEw_.Y1;
					double num14 = (uKeZpmPaUcsWq5J71jEw_.euvPaMBPObe + uKeZpmPaUcsWq5J71jEw_.Y1) / 2.0;
					foreach (uKeZpmPaUcsWq5J71jEw item14 in list)
					{
						if (!(uKeZpmPaUcsWq5J71jEw5.BNEPalCW7Qu >= item14.X1 + 4.0) && uKeZpmPaUcsWq5J71jEw5.X1 > item14.BNEPalCW7Qu - 4.0)
						{
							if ((item14.euvPaMBPObe + item14.Y1) / 2.0 <= num14)
							{
								num12 = Math.Max(num12, item14.Y1 + 4.0);
							}
							else
							{
								num13 = Math.Min(num13, item14.euvPaMBPObe - 4.0);
							}
						}
					}
					double val = (num12 + num13) / 2.0 - (uKeZpmPaUcsWq5J71jEw5.euvPaMBPObe + uKeZpmPaUcsWq5J71jEw5.Y1) / 2.0;
					val = Math.Max(uKeZpmPaUcsWq5J71jEw_.euvPaMBPObe - uKeZpmPaUcsWq5J71jEw5.euvPaMBPObe, Math.Min(uKeZpmPaUcsWq5J71jEw_.Y1 - uKeZpmPaUcsWq5J71jEw5.Y1, val));
					uKeZpmPaUcsWq5J71jEw2 = uKeZpmPaUcsWq5J71jEw5.dlXPaLMLoMW(0.0, val);
					num7 += num11;
					num8 += val;
					((Sx20iwPguZDi1fiPaOdk)object_1).Warn("Step7", $"Sheet {((ViewSheet)object_2).SheetNumber}: hop bao View con chong len bang thong ke / khung ghi chu (da day View ra xa het muc) -> xem lai tren Sheet, neu noi dung cham nhau thi giam ty le hoac chuyen bang sang Sheet khac.");
				}
			}
			foreach (Viewport item15 in list4)
			{
				try
				{
					EEICiKes3ii(k81Pg1WJ8E, item15, num7, num8);
				}
				catch
				{
				}
			}
			k81Pg1WJ8E.Regenerate();
			((Sx20iwPguZDi1fiPaOdk)object_1).Log("Step7", $"Sheet {((ViewSheet)object_2).SheetNumber}: vung ve trong {uKeZpmPaUcsWq5J71jEw_.W:F0} x {uKeZpmPaUcsWq5J71jEw_.H:F0} mm ({string_}), da neo {list2.Count} bang va khung ghi chu theo goc vung ve.");
		}
		catch (Exception ex)
		{
			((Sx20iwPguZDi1fiPaOdk)object_1).Warn("Step7", $"Sheet {((ViewSheet)object_2).SheetNumber}: khong bo cuc lai duoc theo vung ve ({ex.Message}).");
		}
	}

	private static bool NLfCi4HjERG(Document document_0, View view_0, List<XYZ> list_0, XYZ xyz_0, double double_0)
	{
		try
		{
			if (list_0 == null || list_0.Count < 2)
			{
				return false;
			}
			ReferenceArray referenceArray = new ReferenceArray();
			GraphicsStyle graphicsStyle = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name.IndexOf("Invisible", StringComparison.OrdinalIgnoreCase) >= 0);
			XYZ xYZ = xyz_0.Normalize();
			double num = 25.0 / 762.0;
			foreach (XYZ item in list_0)
			{
				Line geometryCurve = Line.CreateBound(item - xYZ * num, item + xYZ * num);
				DetailCurve detailCurve = document_0.Create.NewDetailCurve(view_0, geometryCurve);
				if (graphicsStyle != null)
				{
					try
					{
						detailCurve.LineStyle = graphicsStyle;
					}
					catch
					{
					}
				}
				if (detailCurve?.GeometryCurve?.Reference != null)
				{
					referenceArray.Append(detailCurve.GeometryCurve.Reference);
				}
			}
			if (referenceArray.Size >= 2)
			{
				XYZ xYZ2 = list_0.First() + xYZ * double_0;
				XYZ xYZ3 = list_0.Last() + xYZ * double_0;
				if (!xYZ2.IsAlmostEqualTo(xYZ3, 0.0001))
				{
					Line line = Line.CreateBound(xYZ2, xYZ3);
					return document_0.Create.NewDimension(view_0, line, referenceArray) != null;
				}
				return false;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private static List<Element> HreCioPpWxx(Document document_0, object object_1, BuiltInCategory builtInCategory_0)
	{
		List<Element> source = new FilteredElementCollector(document_0, ((Element)object_1).Id).OfCategory(builtInCategory_0).WhereElementIsNotElementType().ToList();
		List<Element> list = new List<Element>();
		HashSet<string> hashSet = new HashSet<string>();
		ElementId uoKPEjY2rjl = ((((View)object_1).GenLevel == null) ? ElementId.InvalidElementId : ((View)object_1).GenLevel.Id);
		foreach (Element item2 in source.OrderByDescending((Element e) => (e.LevelId == uoKPEjY2rjl) ? 1 : 0).ToList())
		{
			BoundingBoxXYZ boundingBoxXYZ = item2.get_BoundingBox((View)object_1) ?? item2.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double num = (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) * 0.5;
				string item = string.Concat(str2: Math.Round((boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) * 0.5 * 304.8 / 100.0).ToString(), str0: Math.Round(num * 304.8 / 100.0).ToString(), str1: "_");
				if (hashSet.Add(item))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	private static List<double> jZcCikulnD6(List<double> list_0, double double_0)
	{
		List<double> list = new List<double>();
		foreach (double item in list_0)
		{
			if (list.Count == 0 || Math.Abs(item - list.Last()) > double_0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static void nosCiAeGaGP(Document document_0, Element element_0)
	{
		try
		{
			List<ElementId> list = new List<ElementId>();
			ICollection<ElementId> collection = new FilteredElementCollector(document_0, element_0.Id).OfClass(typeof(Dimension)).WhereElementIsNotElementType().ToElementIds();
			list.AddRange(collection);
			ICollection<ElementId> collection2 = new FilteredElementCollector(document_0, element_0.Id).OfClass(typeof(IndependentTag)).WhereElementIsNotElementType().ToElementIds();
			list.AddRange(collection2);
			IEnumerable<ElementId> collection3 = from CurveElement c in new FilteredElementCollector(document_0, element_0.Id).OfClass(typeof(CurveElement)).WhereElementIsNotElementType()
				where c is DetailCurve
				select c.Id;
			list.AddRange(collection3);
			if (list.Count > 0)
			{
				document_0.Delete(list);
			}
		}
		catch
		{
		}
	}

	private static JToken B1wCiFHquXe(JToken jtoken_0, Dictionary<string, JObject> dictionary_1)
	{
		if (jtoken_0 != null)
		{
			if (jtoken_0.Type != JTokenType.String)
			{
				if (!(jtoken_0 is JObject jObject))
				{
					if (!(jtoken_0 is JArray jArray))
					{
						return jtoken_0;
					}
					JArray jArray2 = new JArray();
					{
						foreach (JToken item in jArray)
						{
							jArray2.Add(B1wCiFHquXe(item, dictionary_1));
						}
						return jArray2;
					}
				}
				JObject jObject2 = new JObject();
				{
					foreach (JProperty item2 in jObject.Properties())
					{
						jObject2[item2.Name] = B1wCiFHquXe(item2.Value, dictionary_1);
					}
					return jObject2;
				}
			}
			string text = jtoken_0.ToString();
			if (text.StartsWith("$") && text.Length > 2)
			{
				int num = text.IndexOf('.');
				if (num > 1)
				{
					string key = text.Substring(1, num - 1);
					string path = text.Substring(num + 1);
					if (dictionary_1.TryGetValue(key, out var value) && value != null)
					{
						JToken jToken = value.SelectToken(path);
						if (jToken != null)
						{
							return jToken.DeepClone();
						}
					}
				}
			}
			return jtoken_0;
		}
		return null;
	}

	private static string BwvCiY2XkFS(Document document_0, string string_0)
	{
		HashSet<string> hashSet = new HashSet<string>(from View v in new FilteredElementCollector(document_0).OfClass(typeof(View))
			select v.Name, StringComparer.OrdinalIgnoreCase);
		if (hashSet.Contains(string_0))
		{
			int num = 2;
			while (hashSet.Contains(string_0 + " (" + num + ")"))
			{
				num++;
			}
			return string_0 + " (" + num + ")";
		}
		return string_0;
	}

	private static string dJHCidnjBaI(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		string text = string_0.ToLowerInvariant().Replace('đ', 'd').Normalize(NormalizationForm.FormD);
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = text;
		foreach (char c in text2)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private static bool ChjCipJYeHb(Element element_0)
	{
		if (element_0 != null)
		{
			string text = dJHCidnjBaI(element_0.Name);
			if (element_0 is FamilyInstance { Symbol: not null } familyInstance)
			{
				text = text + " " + dJHCidnjBaI(familyInstance.Symbol.FamilyName) + " " + dJHCidnjBaI(familyInstance.Symbol.Name);
			}
			if (text.Contains("pile") || text.Contains("coc") || text.Contains("d300") || text.Contains("d400") || text.Contains("lytam"))
			{
				return true;
			}
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double val = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * 304.8;
				double val2 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) * 304.8;
				if (!(Math.Max(val, val2) >= 520.0))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private static string bpNCitrJ0aP(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "2";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in string_0)
		{
			if (char.IsDigit(c))
			{
				stringBuilder.Append(c);
			}
		}
		if (stringBuilder.Length > 0)
		{
			return stringBuilder.ToString();
		}
		string text = dJHCidnjBaI(string_0);
		if (text.Contains("mai") || text.Contains("roof"))
		{
			return "M";
		}
		return "2";
	}

	static DrawingWorkflowMcpTools()
	{
		F9ICeVMwGCQ = new Dictionary<string, double[]>(StringComparer.OrdinalIgnoreCase);
	}

	internal static bool lO02lRwaKvQHKpZoYylL()
	{
		return aOhtHiwaanIpbwBILA6r == null;
	}
}
