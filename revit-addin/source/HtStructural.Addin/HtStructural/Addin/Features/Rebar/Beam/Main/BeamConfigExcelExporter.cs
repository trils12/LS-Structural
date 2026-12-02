using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using HtStructural.Addin.Models;
using HtStructural.Addin.Models.V2;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public static class BeamConfigExcelExporter
{
	private static readonly string[] XbjslsfyymM;

	private static readonly string[] xeXslHnmnlh;

	internal static object BLf7itwLPwJtRslUhqvB;

	public static void GUSsepn93By(BeamDetailingModel beamDetailingModel_0, string string_0)
	{
		List<BeamRebarTableRow> list = new List<BeamRebarTableRow>();
		if (beamDetailingModel_0 == null || beamDetailingModel_0.BeamGroups == null)
		{
			return;
		}
		foreach (BeamGroupModel beamGroup in beamDetailingModel_0.BeamGroups)
		{
			if (beamGroup.Spans == null)
			{
				continue;
			}
			string value;
			string[] array = (value = beamGroup.Name)?.Split(new char[2] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array != null && array.Length != 0)
			{
				string text = array[0];
				int num = text.LastIndexOf('-');
				value = ((num <= 0) ? text : text.Substring(0, num));
			}
			int Clt3C6niRTu;
			for (Clt3C6niRTu = 0; Clt3C6niRTu < beamGroup.Spans.Count; Clt3C6niRTu++)
			{
				BeamSpanModel beamSpanModel = beamGroup.Spans[Clt3C6niRTu];
				string sTT;
				if (string.IsNullOrEmpty(beamSpanModel.Mark))
				{
					sTT = ((array == null || Clt3C6niRTu >= array.Length) ? $"{value}-{Clt3C6niRTu + 1}" : array[Clt3C6niRTu]);
				}
				else
				{
					sTT = beamSpanModel.Mark;
				}
				BeamRebarTableRow beamRebarTableRow = new BeamRebarTableRow
				{
					UniqueId = beamGroup.HostElement?.UniqueId,
					BeamMark = beamGroup.Name,
					STT = sTT,
					SpanName = $"Nhịp {beamSpanModel.Index + 1}",
					Dimension = $"{(int)Math.Round(beamSpanModel.Width)}x{(int)Math.Round(beamSpanModel.Height)}"
				};
				if (Clt3C6niRTu == 0)
				{
					HtStructural.Addin.Models.RebarSetModel rebarSetModel = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.TopMain && x.LayerIndex == 1);
					if (rebarSetModel != null)
					{
						beamRebarTableRow.Main1Top = $"{rebarSetModel.Quantity}{rebarSetModel.Diameter}";
					}
					HtStructural.Addin.Models.RebarSetModel rebarSetModel2 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.TopMain && x.LayerIndex == 2);
					if (rebarSetModel2 != null)
					{
						beamRebarTableRow.Main2Top = $"{rebarSetModel2.Quantity}{rebarSetModel2.Diameter}";
					}
					HtStructural.Addin.Models.RebarSetModel rebarSetModel3 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.TopMain && x.LayerIndex == 3);
					if (rebarSetModel3 != null)
					{
						beamRebarTableRow.Main3Top = $"{rebarSetModel3.Quantity}{rebarSetModel3.Diameter}";
					}
					HtStructural.Addin.Models.RebarSetModel rebarSetModel4 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.BottomMain && x.LayerIndex == 1);
					if (rebarSetModel4 != null)
					{
						beamRebarTableRow.Main1Bot = $"{rebarSetModel4.Quantity}{rebarSetModel4.Diameter}";
					}
					HtStructural.Addin.Models.RebarSetModel rebarSetModel5 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.BottomMain && x.LayerIndex == 2);
					if (rebarSetModel5 != null)
					{
						beamRebarTableRow.Main2Bot = $"{rebarSetModel5.Quantity}{rebarSetModel5.Diameter}";
					}
					HtStructural.Addin.Models.RebarSetModel rebarSetModel6 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.BottomMain && x.LayerIndex == 3);
					if (rebarSetModel6 != null)
					{
						beamRebarTableRow.Main3Bot = $"{rebarSetModel6.Quantity}{rebarSetModel6.Diameter}";
					}
				}
				HtStructural.Addin.Models.RebarSetModel rebarSetModel7 = beamGroup.RebarSets.Where((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.Stirrup && x.StartSupportIndex == Clt3C6niRTu).ToList().FirstOrDefault();
				if (rebarSetModel7 != null)
				{
					string value2 = ((rebarSetModel7.Quantity <= 2) ? "" : $"({rebarSetModel7.Quantity}s)");
					beamRebarTableRow.StirrupLeft = $"{rebarSetModel7.Diameter}a{rebarSetModel7.SpacingSupport}{value2}";
					beamRebarTableRow.StirrupMiddle = $"{rebarSetModel7.Diameter}a{rebarSetModel7.SpacingCenter}{value2}";
				}
				HtStructural.Addin.Models.RebarSetModel rebarSetModel8 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.TopAdd && x.LayerIndex == 1 && x.StartSupportIndex == Clt3C6niRTu);
				if (rebarSetModel8 != null)
				{
					beamRebarTableRow.AddL1LeftTop = $"{rebarSetModel8.Quantity}{rebarSetModel8.Diameter}";
				}
				HtStructural.Addin.Models.RebarSetModel rebarSetModel9 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.TopAdd && x.LayerIndex == 2 && x.StartSupportIndex == Clt3C6niRTu);
				if (rebarSetModel9 != null)
				{
					beamRebarTableRow.AddL2LeftTop = $"{rebarSetModel9.Quantity}{rebarSetModel9.Diameter}";
				}
				HtStructural.Addin.Models.RebarSetModel rebarSetModel10 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.TopAdd && x.LayerIndex == 3 && x.StartSupportIndex == Clt3C6niRTu);
				if (rebarSetModel10 != null)
				{
					beamRebarTableRow.AddL3LeftTop = $"{rebarSetModel10.Quantity}{rebarSetModel10.Diameter}";
				}
				HtStructural.Addin.Models.RebarSetModel rebarSetModel11 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.TopAdd && x.LayerIndex == 1 && x.StartSupportIndex == Clt3C6niRTu + 1);
				if (rebarSetModel11 != null)
				{
					beamRebarTableRow.AddL1RightTop = $"{rebarSetModel11.Quantity}{rebarSetModel11.Diameter}";
				}
				HtStructural.Addin.Models.RebarSetModel rebarSetModel12 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.TopAdd && x.LayerIndex == 2 && x.StartSupportIndex == Clt3C6niRTu + 1);
				if (rebarSetModel12 != null)
				{
					beamRebarTableRow.AddL2RightTop = $"{rebarSetModel12.Quantity}{rebarSetModel12.Diameter}";
				}
				HtStructural.Addin.Models.RebarSetModel rebarSetModel13 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.TopAdd && x.LayerIndex == 3 && x.StartSupportIndex == Clt3C6niRTu + 1);
				if (rebarSetModel13 != null)
				{
					beamRebarTableRow.AddL3RightTop = $"{rebarSetModel13.Quantity}{rebarSetModel13.Diameter}";
				}
				HtStructural.Addin.Models.RebarSetModel rebarSetModel14 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.BottomAdd && x.LayerIndex == 1 && x.StartSupportIndex == Clt3C6niRTu);
				if (rebarSetModel14 != null)
				{
					beamRebarTableRow.AddL1MidBot = $"{rebarSetModel14.Quantity}{rebarSetModel14.Diameter}";
				}
				HtStructural.Addin.Models.RebarSetModel rebarSetModel15 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.BottomAdd && x.LayerIndex == 2 && x.StartSupportIndex == Clt3C6niRTu);
				if (rebarSetModel15 != null)
				{
					beamRebarTableRow.AddL2MidBot = $"{rebarSetModel15.Quantity}{rebarSetModel15.Diameter}";
				}
				HtStructural.Addin.Models.RebarSetModel rebarSetModel16 = beamGroup.RebarSets.FirstOrDefault((HtStructural.Addin.Models.RebarSetModel x) => x.Type == HtStructural.Addin.Models.BeamRebarType.BottomAdd && x.LayerIndex == 3 && x.StartSupportIndex == Clt3C6niRTu);
				if (rebarSetModel16 != null)
				{
					beamRebarTableRow.AddL3MidBot = $"{rebarSetModel16.Quantity}{rebarSetModel16.Diameter}";
				}
				list.Add(beamRebarTableRow);
			}
		}
		IeNsezpqibx(string_0, list);
	}

	public static List<BeamRebarTableRow> E3dsetqqPpX(IEnumerable<BeamDetailingSettingsStorage.BeamConfigData> ienumerable_0)
	{
		List<BeamRebarTableRow> list = new List<BeamRebarTableRow>();
		if (ienumerable_0 != null)
		{
			foreach (BeamDetailingSettingsStorage.BeamConfigData item in ienumerable_0)
			{
				if (item != null && item.Spans != null && item.Spans.Count != 0)
				{
					string text = item.BeamMark ?? "";
					string value = text;
					string[] array = text.Split(new char[2] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length != 0)
					{
						string text2 = array[0];
						int num = text2.LastIndexOf('-');
						value = ((num <= 0) ? text2 : text2.Substring(0, num));
					}
					List<HtStructural.Addin.Models.V2.RebarSetModel> source = item.RebarSets ?? new List<HtStructural.Addin.Models.V2.RebarSetModel>();
					int OVX3CuMsbDv;
					for (OVX3CuMsbDv = 0; OVX3CuMsbDv < item.Spans.Count; OVX3CuMsbDv++)
					{
						BeamDetailingSettingsStorage.SpanConfigData spanConfigData = item.Spans[OVX3CuMsbDv];
						string sTT = ((array.Length <= OVX3CuMsbDv) ? $"{value}-{OVX3CuMsbDv + 1}" : array[OVX3CuMsbDv]);
						double a;
						if (spanConfigData.Width <= 0.0)
						{
							a = ((item.BeamWidth <= 0.0) ? 220.0 : item.BeamWidth);
						}
						else
						{
							a = spanConfigData.Width;
						}
						double a2;
						if (spanConfigData.Height <= 0.0)
						{
							a2 = ((item.BeamHeight <= 0.0) ? 450.0 : item.BeamHeight);
						}
						else
						{
							a2 = spanConfigData.Height;
						}
						BeamRebarTableRow beamRebarTableRow = new BeamRebarTableRow
						{
							UniqueId = (item.UniqueId ?? ""),
							BeamMark = text,
							STT = sTT,
							SpanName = $"Nhịp {OVX3CuMsbDv + 1}",
							Dimension = $"{(int)Math.Round(a)}x{(int)Math.Round(a2)}"
						};
						if (OVX3CuMsbDv == 0)
						{
							HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.TopMain && x.LayerIndex == 1);
							if (rebarSetModel != null && rebarSetModel.Quantity > 0)
							{
								beamRebarTableRow.Main1Top = $"{rebarSetModel.Quantity}{rebarSetModel.Diameter}";
							}
							HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel2 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.TopMain && x.LayerIndex == 2);
							if (rebarSetModel2 != null && rebarSetModel2.Quantity > 0)
							{
								beamRebarTableRow.Main2Top = $"{rebarSetModel2.Quantity}{rebarSetModel2.Diameter}";
							}
							HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel3 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.TopMain && x.LayerIndex == 3);
							if (rebarSetModel3 != null && rebarSetModel3.Quantity > 0)
							{
								beamRebarTableRow.Main3Top = $"{rebarSetModel3.Quantity}{rebarSetModel3.Diameter}";
							}
							HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel4 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.BottomMain && x.LayerIndex == 1);
							if (rebarSetModel4 != null && rebarSetModel4.Quantity > 0)
							{
								beamRebarTableRow.Main1Bot = $"{rebarSetModel4.Quantity}{rebarSetModel4.Diameter}";
							}
							HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel5 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.BottomMain && x.LayerIndex == 2);
							if (rebarSetModel5 != null && rebarSetModel5.Quantity > 0)
							{
								beamRebarTableRow.Main2Bot = $"{rebarSetModel5.Quantity}{rebarSetModel5.Diameter}";
							}
							HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel6 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.BottomMain && x.LayerIndex == 3);
							if (rebarSetModel6 != null && rebarSetModel6.Quantity > 0)
							{
								beamRebarTableRow.Main3Bot = $"{rebarSetModel6.Quantity}{rebarSetModel6.Diameter}";
							}
						}
						HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel7 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.Stirrup && x.StartSupportIndex == OVX3CuMsbDv);
						if (rebarSetModel7 == null)
						{
							if (item.StructuralStirrups != null)
							{
								HtStructural.Addin.Models.V2.BeamStructuralStirrupModel beamStructuralStirrupModel = item.StructuralStirrups.FirstOrDefault((HtStructural.Addin.Models.V2.BeamStructuralStirrupModel x) => x.SpanIndex == OVX3CuMsbDv);
								if (beamStructuralStirrupModel != null)
								{
									beamRebarTableRow.StirrupLeft = $"{beamStructuralStirrupModel.Diameter}a{beamStructuralStirrupModel.SpacingSupport}";
									beamRebarTableRow.StirrupMiddle = $"{beamStructuralStirrupModel.Diameter}a{beamStructuralStirrupModel.SpacingCenter}";
									beamRebarTableRow.StirrupRight = $"{beamStructuralStirrupModel.Diameter}a{beamStructuralStirrupModel.SpacingSupport}";
								}
							}
						}
						else
						{
							string value2 = ((rebarSetModel7.Quantity <= 2) ? "" : $"({rebarSetModel7.Quantity}s)");
							beamRebarTableRow.StirrupLeft = $"{rebarSetModel7.Diameter}a{rebarSetModel7.SpacingSupport}{value2}";
							beamRebarTableRow.StirrupMiddle = $"{rebarSetModel7.Diameter}a{rebarSetModel7.SpacingCenter}{value2}";
							beamRebarTableRow.StirrupRight = $"{rebarSetModel7.Diameter}a{rebarSetModel7.SpacingSupport}{value2}";
						}
						HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel8 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.TopAdd && x.LayerIndex == 1 && x.StartSupportIndex <= OVX3CuMsbDv && x.EndSupportIndex >= OVX3CuMsbDv);
						if (rebarSetModel8 != null && rebarSetModel8.Quantity > 0)
						{
							beamRebarTableRow.AddL1LeftTop = $"{rebarSetModel8.Quantity}{rebarSetModel8.Diameter}";
						}
						HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel9 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.TopAdd && x.LayerIndex == 2 && x.StartSupportIndex <= OVX3CuMsbDv && x.EndSupportIndex >= OVX3CuMsbDv);
						if (rebarSetModel9 != null && rebarSetModel9.Quantity > 0)
						{
							beamRebarTableRow.AddL2LeftTop = $"{rebarSetModel9.Quantity}{rebarSetModel9.Diameter}";
						}
						HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel10 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.TopAdd && x.LayerIndex == 3 && x.StartSupportIndex <= OVX3CuMsbDv && x.EndSupportIndex >= OVX3CuMsbDv);
						if (rebarSetModel10 != null && rebarSetModel10.Quantity > 0)
						{
							beamRebarTableRow.AddL3LeftTop = $"{rebarSetModel10.Quantity}{rebarSetModel10.Diameter}";
						}
						HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel11 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.TopAdd && x.LayerIndex == 1 && x.StartSupportIndex <= OVX3CuMsbDv + 1 && x.EndSupportIndex >= OVX3CuMsbDv + 1);
						if (rebarSetModel11 != null && rebarSetModel11.Quantity > 0)
						{
							beamRebarTableRow.AddL1RightTop = $"{rebarSetModel11.Quantity}{rebarSetModel11.Diameter}";
						}
						HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel12 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.TopAdd && x.LayerIndex == 2 && x.StartSupportIndex <= OVX3CuMsbDv + 1 && x.EndSupportIndex >= OVX3CuMsbDv + 1);
						if (rebarSetModel12 != null && rebarSetModel12.Quantity > 0)
						{
							beamRebarTableRow.AddL2RightTop = $"{rebarSetModel12.Quantity}{rebarSetModel12.Diameter}";
						}
						HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel13 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.TopAdd && x.LayerIndex == 3 && x.StartSupportIndex <= OVX3CuMsbDv + 1 && x.EndSupportIndex >= OVX3CuMsbDv + 1);
						if (rebarSetModel13 != null && rebarSetModel13.Quantity > 0)
						{
							beamRebarTableRow.AddL3RightTop = $"{rebarSetModel13.Quantity}{rebarSetModel13.Diameter}";
						}
						HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel14 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.BottomAdd && x.LayerIndex == 1 && x.StartSupportIndex == OVX3CuMsbDv);
						if (rebarSetModel14 != null && rebarSetModel14.Quantity > 0)
						{
							beamRebarTableRow.AddL1MidBot = $"{rebarSetModel14.Quantity}{rebarSetModel14.Diameter}";
						}
						HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel15 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.BottomAdd && x.LayerIndex == 2 && x.StartSupportIndex == OVX3CuMsbDv);
						if (rebarSetModel15 != null && rebarSetModel15.Quantity > 0)
						{
							beamRebarTableRow.AddL2MidBot = $"{rebarSetModel15.Quantity}{rebarSetModel15.Diameter}";
						}
						HtStructural.Addin.Models.V2.RebarSetModel rebarSetModel16 = source.FirstOrDefault((HtStructural.Addin.Models.V2.RebarSetModel x) => x.Type == HtStructural.Addin.Models.V2.BeamRebarType.BottomAdd && x.LayerIndex == 3 && x.StartSupportIndex == OVX3CuMsbDv);
						if (rebarSetModel16 != null && rebarSetModel16.Quantity > 0)
						{
							beamRebarTableRow.AddL3MidBot = $"{rebarSetModel16.Quantity}{rebarSetModel16.Diameter}";
						}
						list.Add(beamRebarTableRow);
					}
				}
			}
			return list;
		}
		return list;
	}

	public static void IeNsezpqibx(string string_0, List<BeamRebarTableRow> list_0)
	{
		if (!string_0.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) && !string_0.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
		{
			string_0 = Path.ChangeExtension(string_0, ".xlsx");
		}
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				val2 = val.Workbooks.Add();
				dynamic val3 = val2.ActiveSheet;
				BeamConfigExcelExporter.RenderConfigSheet(val3, list_0);
				if (File.Exists(string_0))
				{
					File.Delete(string_0);
				}
				int num = ((!string_0.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) ? 56 : 51);
				val2.SaveAs(string_0, num);
				return;
			}
			throw new InvalidOperationException("Microsoft Excel is not installed.");
		}
		finally
		{
			if (val2 != null)
			{
				val2.Close(false);
				Marshal.FinalReleaseComObject(val2);
			}
			if (val != null)
			{
				val.Quit();
				Marshal.FinalReleaseComObject(val);
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
	}

	public static void RenderConfigSheet(dynamic sheet, List<BeamRebarTableRow> rows)
	{
		if (sheet == null)
		{
			return;
		}
		try
		{
			sheet.Name = "Beam Rebar Config";
		}
		catch
		{
		}
		for (int i = 0; i < XbjslsfyymM.Length; i++)
		{
			dynamic val = sheet.Cells[1, i + 1];
			val.Value2 = XbjslsfyymM[i];
			val.Font.Bold = true;
			val.Font.Color = 16777215;
			val.Interior.Color = 9072187;
			dynamic val2 = sheet.Cells[2, i + 1];
			val2.Value2 = xeXslHnmnlh[i];
			val2.Font.Bold = true;
			val2.Font.Color = 0;
			val2.Interior.Color = 15918032;
		}
		BeamConfigExcelExporter.MergeCells(sheet, 1, 2, 1, 4);
		BeamConfigExcelExporter.MergeCells(sheet, 1, 6, 1, 7);
		BeamConfigExcelExporter.MergeCells(sheet, 1, 8, 1, 9);
		BeamConfigExcelExporter.MergeCells(sheet, 1, 10, 1, 11);
		BeamConfigExcelExporter.MergeCells(sheet, 1, 12, 1, 14);
		BeamConfigExcelExporter.MergeCells(sheet, 1, 15, 1, 17);
		BeamConfigExcelExporter.MergeCells(sheet, 1, 18, 1, 20);
		BeamConfigExcelExporter.MergeCells(sheet, 1, 21, 1, 23);
		BeamConfigExcelExporter.MergeCells(sheet, 1, 24, 1, 25);
		BeamConfigExcelExporter.MergeCells(sheet, 1, 1, 2, 1);
		BeamConfigExcelExporter.MergeCells(sheet, 1, 5, 2, 5);
		if (rows == null)
		{
			rows = new List<BeamRebarTableRow>();
		}
		int num = 16777215;
		int num2 = 16642787;
		string text = null;
		int num3 = 0;
		int num4 = 3;
		for (int j = 0; j < rows.Count; j++)
		{
			BeamRebarTableRow beamRebarTableRow = rows[j];
			int num5 = j + 3;
			string text2 = (string.IsNullOrEmpty(beamRebarTableRow.UniqueId) ? beamRebarTableRow.BeamMark : beamRebarTableRow.UniqueId);
			if (text != null && !string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
			{
				BeamConfigExcelExporter.ApplyGroupBorder(sheet, num4, num5 - 1, XbjslsfyymM.Length);
				BeamConfigExcelExporter.MergeVerticalGroup(sheet, num4, num5 - 1, new int[8] { 1, 2, 6, 7, 8, 9, 10, 11 });
				num3 = 1 - num3;
				num4 = num5;
			}
			text = text2;
			int num6 = ((num3 != 0) ? num2 : num);
			string[] array = x1SslVfCOEN(beamRebarTableRow);
			for (int k = 0; k < array.Length; k++)
			{
				dynamic val3 = sheet.Cells[num5, k + 1];
				val3.Value2 = array[k];
				val3.Interior.Color = num6;
				val3.HorizontalAlignment = -4108;
			}
		}
		if (rows.Count > 0)
		{
			BeamConfigExcelExporter.ApplyGroupBorder(sheet, num4, rows.Count + 2, XbjslsfyymM.Length);
			BeamConfigExcelExporter.MergeVerticalGroup(sheet, num4, rows.Count + 2, new int[8] { 1, 2, 6, 7, 8, 9, 10, 11 });
		}
		dynamic val4 = sheet.Range[sheet.Cells[1, 1], sheet.Cells[Math.Max(3, rows.Count + 2), XbjslsfyymM.Length]];
		dynamic val5 = val4.Borders;
		val5.LineStyle = 1;
		val5.Color = 0;
		sheet.Columns.AutoFit();
		for (int l = 1; l <= 25; l++)
		{
			if (sheet.Columns[l].ColumnWidth < 8)
			{
				sheet.Columns[l].ColumnWidth = 8;
			}
		}
	}

	private static void MergeCells(dynamic sheet, int row1, int col1, int row2, int col2)
	{
		try
		{
			dynamic val = sheet.Range[sheet.Cells[row1, col1], sheet.Cells[row2, col2]];
			val.Merge();
			val.HorizontalAlignment = -4108;
			val.VerticalAlignment = -4108;
		}
		catch
		{
		}
	}

	private static void MergeVerticalGroup(dynamic sheet, int startRow, int endRow, int[] columnsToMerge)
	{
		if (startRow >= endRow)
		{
			return;
		}
		try
		{
			foreach (int num in columnsToMerge)
			{
				dynamic val = sheet.Range[sheet.Cells[startRow, num], sheet.Cells[endRow, num]];
				val.Merge();
				val.VerticalAlignment = -4108;
			}
		}
		catch
		{
		}
	}

	private static void ApplyGroupBorder(dynamic sheet, int startRow, int endRow, int colCount)
	{
		try
		{
			dynamic val = sheet.Range[sheet.Cells[endRow, 1], sheet.Cells[endRow, colCount]];
			dynamic val2 = val.Borders[9];
			val2.LineStyle = 1;
			val2.Weight = -4138;
			val2.Color = 0;
		}
		catch
		{
		}
	}

	private static string[] x1SslVfCOEN(BeamRebarTableRow beamRebarTableRow_0)
	{
		return new string[25]
		{
			beamRebarTableRow_0.UniqueId ?? "",
			beamRebarTableRow_0.BeamMark ?? "",
			beamRebarTableRow_0.STT ?? "",
			beamRebarTableRow_0.SpanName ?? "",
			beamRebarTableRow_0.Dimension ?? "",
			beamRebarTableRow_0.Main1Top ?? "-",
			beamRebarTableRow_0.Main1Bot ?? "-",
			beamRebarTableRow_0.Main2Top ?? "-",
			beamRebarTableRow_0.Main2Bot ?? "-",
			beamRebarTableRow_0.Main3Top ?? "-",
			beamRebarTableRow_0.Main3Bot ?? "-",
			beamRebarTableRow_0.StirrupLeft ?? "-",
			beamRebarTableRow_0.StirrupMiddle ?? "-",
			beamRebarTableRow_0.StirrupRight ?? "-",
			beamRebarTableRow_0.AddL1LeftTop ?? "-",
			beamRebarTableRow_0.AddL1MidBot ?? "-",
			beamRebarTableRow_0.AddL1RightTop ?? "-",
			beamRebarTableRow_0.AddL2LeftTop ?? "-",
			beamRebarTableRow_0.AddL2MidBot ?? "-",
			beamRebarTableRow_0.AddL2RightTop ?? "-",
			beamRebarTableRow_0.AddL3LeftTop ?? "-",
			beamRebarTableRow_0.AddL3MidBot ?? "-",
			beamRebarTableRow_0.AddL3RightTop ?? "-",
			beamRebarTableRow_0.SuspensionStirrup ?? "-",
			beamRebarTableRow_0.SuspensionVShape ?? "-"
		};
	}

	public static List<BeamRebarTableRow> nYKslnkrM46(object object_1)
	{
		List<BeamRebarTableRow> list = new List<BeamRebarTableRow>();
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (typeFromProgID == null)
			{
				return list;
			}
			val = Activator.CreateInstance(typeFromProgID);
			val.Visible = false;
			val.DisplayAlerts = false;
			val2 = val.Workbooks.Open((string)object_1);
			dynamic val3 = null;
			try
			{
				foreach (dynamic item2 in val2.Worksheets)
				{
					dynamic val4 = item2.Name;
					dynamic val5;
					if ((object)val4 != null)
					{
						val5 = val4.ToString();
						if ((object)val5 != null)
						{
							goto IL_0168;
						}
					}
					else
					{
						val5 = null;
					}
					val5 = "";
					goto IL_0168;
					IL_0168:
					if (string.Equals(val5, "Beam Rebar Config", StringComparison.OrdinalIgnoreCase))
					{
						val3 = item2;
						break;
					}
				}
			}
			catch
			{
			}
			if (val3 == null)
			{
				val3 = val2.Worksheets[1];
			}
			dynamic val6 = val3.UsedRange;
			object[,] array = (object[,])val6.Value2;
			if (array == null)
			{
				return list;
			}
			int length = array.GetLength(0);
			array.GetLength(1);
			string text = "";
			string text2 = "";
			string text3 = "";
			string[] array2 = new string[6] { "", "", "", "", "", "" };
			for (int i = 3; i <= length; i++)
			{
				string value = GetValue(array, i, 1);
				string value2 = GetValue(array, i, 2);
				string value3 = GetValue(array, i, 3);
				string value4 = GetValue(array, i, 4);
				string value5 = GetValue(array, i, 5);
				bool flag;
				string text4 = ((!(flag = !string.IsNullOrWhiteSpace(value2) && value2.TrimStart().StartsWith("->"))) ? value2 : value2.TrimStart().Substring(2).Trim());
				if (!string.IsNullOrWhiteSpace(text4) && !flag && (!string.Equals(text4, text2, StringComparison.OrdinalIgnoreCase) || string.Equals(value4, "Nhịp 1", StringComparison.OrdinalIgnoreCase) || string.Equals(value4, "Span 1", StringComparison.OrdinalIgnoreCase)))
				{
					text = "";
					text3 = "";
					for (int j = 0; j < 6; j++)
					{
						array2[j] = "";
					}
				}
				string text5 = (string.IsNullOrWhiteSpace(value) ? text : value);
				text = text5;
				string text6 = (string.IsNullOrWhiteSpace(text4) ? text2 : text4);
				text2 = text6;
				if (string.IsNullOrWhiteSpace(text6) || (string.IsNullOrWhiteSpace(value4) && string.IsNullOrWhiteSpace(value3) && string.IsNullOrWhiteSpace(value5)))
				{
					continue;
				}
				string text7 = (string.IsNullOrWhiteSpace(value5) ? text3 : value5);
				text3 = text7;
				string[] array3 = new string[6];
				for (int k = 0; k < 6; k++)
				{
					string value6 = GetValue(array, i, 6 + k);
					if (!string.IsNullOrWhiteSpace(value6))
					{
						array2[k] = value6;
					}
					array3[k] = array2[k];
				}
				BeamRebarTableRow item = new BeamRebarTableRow
				{
					UniqueId = text5,
					BeamMark = text6,
					STT = value3,
					SpanName = value4,
					Dimension = text7,
					Main1Top = array3[0],
					Main1Bot = array3[1],
					Main2Top = array3[2],
					Main2Bot = array3[3],
					Main3Top = array3[4],
					Main3Bot = array3[5],
					StirrupLeft = GetValue(array, i, 12),
					StirrupMiddle = GetValue(array, i, 13),
					StirrupRight = GetValue(array, i, 14),
					AddL1LeftTop = GetValue(array, i, 15),
					AddL1MidBot = GetValue(array, i, 16),
					AddL1RightTop = GetValue(array, i, 17),
					AddL2LeftTop = GetValue(array, i, 18),
					AddL2MidBot = GetValue(array, i, 19),
					AddL2RightTop = GetValue(array, i, 20),
					AddL3LeftTop = GetValue(array, i, 21),
					AddL3MidBot = GetValue(array, i, 22),
					AddL3RightTop = GetValue(array, i, 23),
					SuspensionStirrup = GetValue(array, i, 24),
					SuspensionVShape = GetValue(array, i, 25)
				};
				list.Add(item);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			if (val2 != null)
			{
				val2.Close(false);
				Marshal.FinalReleaseComObject(val2);
			}
			if (val != null)
			{
				val.Quit();
				Marshal.FinalReleaseComObject(val);
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
		return list;
	}

	private static string GetValue(object values, int r, int c)
	{
		if (c > ((Array)values).GetLength(1))
		{
			return "";
		}
		object obj = ((object[,])values)[r, c];
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			string? text = obj.ToString();
			if (text != null)
			{
				obj2 = text.Trim();
				if (obj2 != null)
				{
					goto IL_003b;
				}
			}
			else
			{
				obj2 = null;
			}
		}
		obj2 = "";
		goto IL_003b;
		IL_003b:
		return (string)obj2;
	}

	static BeamConfigExcelExporter()
	{
		XbjslsfyymM = new string[25]
		{
			"ID", "Beam Name", "Beam Name", "Beam Name", "Dimension", "Main Rebar 1", "Main Rebar 1", "Main Rebar 2", "Main Rebar 2", "Main Rebar 3",
			"Main Rebar 3", "Stirrup", "Stirrup", "Stirrup", "Add Rebar - L1", "Add Rebar - L1", "Add Rebar - L1", "Add Rebar - L2", "Add Rebar - L2", "Add Rebar - L2",
			"Add Rebar - L3", "Add Rebar - L3", "Add Rebar - L3", "Suspension", "Suspension"
		};
		xeXslHnmnlh = new string[25]
		{
			"ID", "Beam", "STT", "Span", "bxh (mm)", "Top", "Bot", "Top", "Bot", "Top",
			"Bot", "Left", "Middle", "Right", "Left - Top", "Middle - Bot", "Right - Top", "Left - Top", "Middle - Bot", "Right - Top",
			"Left - Top", "Middle - Bot", "Right - Top", "Stirrup", "V Shape"
		};
	}

	internal static bool wC2DLvwLRNjCmwZey1p1()
	{
		return BLf7itwLPwJtRslUhqvB == null;
	}
}
