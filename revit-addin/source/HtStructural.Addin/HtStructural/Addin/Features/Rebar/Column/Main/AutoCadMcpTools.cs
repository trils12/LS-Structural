using System;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class AutoCadMcpTools
{
	private static object Lpcpk4wgRTRs3U7S5PE1;

	[McpToolAttribute("autocad_connect", "Ket noi voi phan mem AutoCAD dang hoat dong va lay thong tin tap tin dang mo.", "{\"type\":\"object\",\"properties\":{}}")]
	private void ndECnCA30g2(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (!columnAutoCadConnector.Connect(out var errorMsg))
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = errorMsg;
			return;
		}
		mcpToolResult_0.Data["connected"] = true;
		mcpToolResult_0.Data["documentName"] = columnAutoCadConnector.DocumentName;
		mcpToolResult_0.Data["documentPath"] = columnAutoCadConnector.DocumentPath;
		mcpToolResult_0.Success = true;
	}

	[McpToolAttribute("autocad_zoom_extents", "Zoom toan bo ban ve trong AutoCAD de AI hoac nguoi dung co goc nhin tong quan.", "{\"type\":\"object\",\"properties\":{}}")]
	private void vdlCniAq6dq(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				dynamic val = columnAutoCadConnector.CrrCVtIbYX1();
				val.ZoomExtents();
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_zoom_window", "Zoom vao mot cua so chi dinh bang toa do min/max trong AutoCAD.", "{\"type\":\"object\",\"properties\":{\"minX\":{\"type\":\"number\"},\"minY\":{\"type\":\"number\"},\"maxX\":{\"type\":\"number\"},\"maxY\":{\"type\":\"number\"}},\"required\":[\"minX\",\"minY\",\"maxX\",\"maxY\"]}")]
	private void fSOCne16owV(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				double[] array = new double[3]
				{
					jobject_0["minX"].Value<double>(),
					jobject_0["minY"].Value<double>(),
					0.0
				};
				double[] array2 = new double[3]
				{
					jobject_0["maxX"].Value<double>(),
					jobject_0["maxY"].Value<double>(),
					0.0
				};
				dynamic val = columnAutoCadConnector.CrrCVtIbYX1();
				val.ZoomWindow(array, array2);
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_layers", "Lay danh sach tat ca cac Layer co trong ban ve.", "{\"type\":\"object\",\"properties\":{}}")]
	private void BLtCnlYJ40C(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.Layers;
				JArray jArray = new JArray();
				foreach (dynamic item in val2)
				{
					jArray.Add((string)item.Name);
				}
				mcpToolResult_0.Data["layers"] = jArray;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_create_layer", "Tao Layer moi voi ten va mau sac chi dinh (Aci Color).", "{\"type\":\"object\",\"properties\":{\"layerName\":{\"type\":\"string\"},\"colorIndex\":{\"type\":\"integer\",\"description\":\"Mau sac tu 1 den 255 (tuy chon)\"}},\"required\":[\"layerName\"]}")]
	private void wyfCnMmS7iK(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["layerName"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.Layers;
				dynamic val3 = val2.Add(text);
				if (jobject_0["colorIndex"] != null)
				{
					val3.Color = jobject_0["colorIndex"].Value<int>();
				}
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_set_active_layer", "Thiet lap Layer hien hanh cho ban ve.", "{\"type\":\"object\",\"properties\":{\"layerName\":{\"type\":\"string\"}},\"required\":[\"layerName\"]}")]
	private void G5SCn9cd2Ul(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["layerName"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.Layers.Item(text);
				val.ActiveLayer = val2;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_linetypes", "Lay tat ca cac kieu net (Linetypes) da duoc nap trong ban ve.", "{\"type\":\"object\",\"properties\":{}}")]
	private void AhcCnxdLGGd(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.Linetypes;
				JArray jArray = new JArray();
				foreach (dynamic item in val2)
				{
					jArray.Add((string)item.Name);
				}
				mcpToolResult_0.Data["linetypes"] = jArray;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_load_linetype", "Nap mot kieu net tu tap tin acad.lin hoac acadiso.lin vao ban ve.", "{\"type\":\"object\",\"properties\":{\"linetypename\":{\"type\":\"string\"},\"filename\":{\"type\":\"string\",\"description\":\"acad.lin hoac acadiso.lin (tuy chon)\"}},\"required\":[\"linetypename\"]}")]
	private void DwjCnm5dsl2(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["linetypename"].ToString();
				JToken? jToken = jobject_0["filename"];
				object obj;
				if (jToken == null)
				{
					obj = null;
				}
				else
				{
					obj = jToken.ToString();
					if (obj != null)
					{
						goto IL_0041;
					}
				}
				obj = "acadiso.lin";
				goto IL_0041;
				IL_0041:
				string text2 = (string)obj;
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				val.Linetypes.Load(text, text2);
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_text_styles", "Lay danh sach tat ca cac Text Styles trong ban ve.", "{\"type\":\"object\",\"properties\":{}}")]
	private void gScCnjAoBPM(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.TextStyles;
				JArray jArray = new JArray();
				foreach (dynamic item2 in val2)
				{
					JObject jObject = new JObject();
					jObject["name"] = (string)item2.Name;
					jObject["fontFile"] = (string)item2.fontFile;
					jObject["bigFontFile"] = (string)item2.BigFontFile;
					jObject["width"] = (double)item2.Width;
					jObject["height"] = (double)item2.Height;
					jObject["obliqueAngle"] = (double)item2.ObliqueAngle;
					JObject item = jObject;
					jArray.Add(item);
				}
				mcpToolResult_0.Data["textStyles"] = jArray;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_create_text_style", "Tao moi hoac cap nhat Text Style voi font chu va cac thuoc tinh chi dinh.", "{\"type\":\"object\",\"properties\":{\"styleName\":{\"type\":\"string\"},\"fontFile\":{\"type\":\"string\",\"description\":\"Vi du: romans.shx hoac Arial.ttf\"},\"widthFactor\":{\"type\":\"number\",\"description\":\"He so co gian chu, vi du 0.8\"},\"height\":{\"type\":\"number\",\"description\":\"Chieu cao chu (0 neu muon co dinh bang doc/dim)\"},\"obliqueAngle\":{\"type\":\"number\",\"description\":\"Goc nghieng (do)\"}},\"required\":[\"styleName\",\"fontFile\"]}")]
	private void vY1CnNdluPj(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["styleName"].ToString();
				string text2 = jobject_0["fontFile"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.TextStyles.Add(text);
				val2.fontFile = text2;
				if (jobject_0["widthFactor"] != null)
				{
					val2.Width = jobject_0["widthFactor"].Value<double>();
				}
				if (jobject_0["height"] != null)
				{
					val2.Height = jobject_0["height"].Value<double>();
				}
				if (jobject_0["obliqueAngle"] != null)
				{
					double num = jobject_0["obliqueAngle"].Value<double>();
					val2.ObliqueAngle = num * Math.PI / 180.0;
				}
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_set_active_text_style", "Thiet lap Text Style hien hanh cho ban ve.", "{\"type\":\"object\",\"properties\":{\"styleName\":{\"type\":\"string\"}},\"required\":[\"styleName\"]}")]
	private void FpZCncd9KfI(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["styleName"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.TextStyles.Item(text);
				val.ActiveTextStyle = val2;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_dim_styles", "Lay danh sach tat ca cac Dim Styles co trong ban ve.", "{\"type\":\"object\",\"properties\":{}}")]
	private void QHxCnTSnBEb(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.DimStyles;
				JArray jArray = new JArray();
				foreach (dynamic item in val2)
				{
					jArray.Add((string)item.Name);
				}
				mcpToolResult_0.Data["dimStyles"] = jArray;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_create_dim_style", "Tao Dim Style moi voi ten chi dinh (copy thong so tu DimStyle dang hien hanh).", "{\"type\":\"object\",\"properties\":{\"styleName\":{\"type\":\"string\"}},\"required\":[\"styleName\"]}")]
	private void mC7Cn3WdgVU(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["styleName"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.DimStyles.Add(text);
				val2.CopyFrom(val.ActiveDimStyle);
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_set_active_dim_style", "Thiet lap Dim Style hien hanh cho ban ve.", "{\"type\":\"object\",\"properties\":{\"styleName\":{\"type\":\"string\"}},\"required\":[\"styleName\"]}")]
	private void OevCnZVV8cq(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["styleName"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.DimStyles.Item(text);
				val.ActiveDimStyle = val2;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_selection", "Lay danh sach cac doi tuong dang duoc chon trong AutoCAD (Line, Polyline, Text, Block...).", "{\"type\":\"object\",\"properties\":{}}")]
	private void VeTCnPiL4Zk(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = null;
				try
				{
					val2 = val.ActiveSelectionSet;
				}
				catch
				{
				}
				JArray jArray = new JArray();
				if (val2 != null)
				{
					int num = val2.Count;
					for (int i = 0; i < num; i++)
					{
						dynamic val3 = val2.Item(i);
						dynamic val4 = ParseEntity(val3);
						if (val4 != null)
						{
							jArray.Add(val4);
						}
					}
				}
				mcpToolResult_0.Data["selection"] = jArray;
				mcpToolResult_0.Data["count"] = jArray.Count;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_select_by_filter", "Loc va chon cac doi tuong tu dong trong ModelSpace thoa man dieu kien (Layer, ObjectName, text chua tu khoa). Tra ve mang Handles.", "{\"type\":\"object\",\"properties\":{\"layer\":{\"type\":\"string\"},\"objectName\":{\"type\":\"string\",\"description\":\"Vi du: AcDbLine, AcDbText, AcDbBlockReference\"},\"textKeyword\":{\"type\":\"string\",\"description\":\"Tu khoa chua trong Text/MText\"}}}")]
	private void PRwCnRYLgir(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["layer"]?.ToString();
				string text2 = jobject_0["objectName"]?.ToString();
				string text3 = jobject_0["textKeyword"]?.ToString();
				dynamic val = columnAutoCadConnector.KNJCVFrmWQ1();
				JArray jArray = new JArray();
				int num = val.Count;
				for (int i = 0; i < num; i++)
				{
					dynamic val2 = val.Item(i);
					string text4 = val2.Layer;
					string text5 = val2.ObjectName;
					if ((text == null || text4.Equals(text, StringComparison.OrdinalIgnoreCase)) && (text2 == null || text5.Equals(text2, StringComparison.OrdinalIgnoreCase)))
					{
						if (text3 != null)
						{
							if (!(text5 == "AcDbText") && !(text5 == "AcDbMText"))
							{
								continue;
							}
							string text6 = (string)val2.TextString;
							if (text6 == null || text6.IndexOf(text3, StringComparison.OrdinalIgnoreCase) < 0)
							{
								continue;
							}
						}
						jArray.Add((string)val2.Handle);
					}
				}
				mcpToolResult_0.Data["handles"] = jArray;
				mcpToolResult_0.Data["count"] = jArray.Count;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_blocks", "Quet va lay danh sach Block References trong ban ve AutoCAD, kem toa do va cac thuoc tinh Attributes.", "{\"type\":\"object\",\"properties\":{\"layer\":{\"type\":\"string\",\"description\":\"Loc theo layer (tuy chon)\"},\"blockName\":{\"type\":\"string\",\"description\":\"Loc theo ten block (tuy chon)\"}}}")]
	private void YblCnJKLtup(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["layer"]?.ToString();
				string text2 = jobject_0["blockName"]?.ToString();
				dynamic val = columnAutoCadConnector.KNJCVFrmWQ1();
				JArray jArray = new JArray();
				int num = val.Count;
				for (int i = 0; i < num; i++)
				{
					dynamic val2 = val.Item(i);
					if (val2.ObjectName == "AcDbBlockReference")
					{
						string text3 = val2.Layer;
						string text4 = val2.Name;
						if ((text == null || text3.Equals(text, StringComparison.OrdinalIgnoreCase)) && (text2 == null || text4.Equals(text2, StringComparison.OrdinalIgnoreCase)))
						{
							double[] array = (double[])val2.InsertionPoint;
							double[] array2 = new double[3] { val2.XScaleFactor, val2.YScaleFactor, val2.ZScaleFactor };
							JObject jObject = new JObject();
							jObject["handle"] = (string)val2.Handle;
							jObject["blockName"] = text4;
							jObject["layer"] = text3;
							jObject["x"] = array[0];
							jObject["y"] = array[1];
							jObject["z"] = array[2];
							jObject["scaleX"] = array2[0];
							jObject["scaleY"] = array2[1];
							jObject["rotation"] = (double)val2.Rotation;
							JObject jObject2 = jObject;
							if (val2.HasAttributes)
							{
								JObject jObject3 = new JObject();
								dynamic attributes = val2.GetAttributes();
								foreach (dynamic item in attributes)
								{
									string propertyName = item.TagString;
									string text5 = item.TextString;
									jObject3[propertyName] = text5;
								}
								jObject2["attributes"] = jObject3;
							}
							jArray.Add(jObject2);
						}
					}
				}
				mcpToolResult_0.Data["blocks"] = jArray;
				mcpToolResult_0.Data["count"] = jArray.Count;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_texts", "Doc tat ca cac thuc the kieu Text hoac MText trong ModelSpace.", "{\"type\":\"object\",\"properties\":{\"layer\":{\"type\":\"string\",\"description\":\"Loc theo layer (tuy chon)\"}}}")]
	private void LBnCnDP1fTc(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["layer"]?.ToString();
				dynamic val = columnAutoCadConnector.KNJCVFrmWQ1();
				JArray jArray = new JArray();
				int num = val.Count;
				for (int i = 0; i < num; i++)
				{
					dynamic val2 = val.Item(i);
					string text2 = val2.ObjectName;
					if (text2 == "AcDbText" || text2 == "AcDbMText")
					{
						string text3 = val2.Layer;
						if (text == null || text3.Equals(text, StringComparison.OrdinalIgnoreCase))
						{
							double[] array = (double[])val2.InsertionPoint;
							int num2 = 1;
							double num3 = 0.0;
							if (text2 == "AcDbMText")
							{
								try
								{
									num2 = val2.AttachmentPoint;
									num3 = val2.Width;
								}
								catch
								{
								}
							}
							double num4 = array[0];
							double num5 = array[1];
							double num6 = array[2];
							try
							{
								object obj2 = null;
								object obj3 = null;
								val2.GetBoundingBox(out obj2, out obj3);
								double[] array2 = (double[])obj2;
								double[] array3 = (double[])obj3;
								num4 = (array2[0] + array3[0]) / 2.0;
								num5 = (array2[1] + array3[1]) / 2.0;
								num6 = (array2[2] + array3[2]) / 2.0;
							}
							catch
							{
							}
							JObject jObject = new JObject();
							jObject["handle"] = (string)val2.Handle;
							jObject["objectName"] = text2;
							jObject["layer"] = text3;
							jObject["text"] = (string)val2.TextString;
							jObject["x"] = array[0];
							jObject["y"] = array[1];
							jObject["z"] = array[2];
							jObject["centerX"] = num4;
							jObject["centerY"] = num5;
							jObject["centerZ"] = num6;
							jObject["height"] = (double)val2.Height;
							jObject["styleName"] = (string)val2.StyleName;
							jObject["attachmentPoint"] = num2;
							jObject["width"] = num3;
							JObject item = jObject;
							jArray.Add(item);
						}
					}
				}
				mcpToolResult_0.Data["texts"] = jArray;
				mcpToolResult_0.Data["count"] = jArray.Count;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_entities", "Lay thong tin co ban cua tat ca cac thuc the co trong ban ve AutoCAD.", "{\"type\":\"object\",\"properties\":{\"layer\":{\"type\":\"string\",\"description\":\"Loc theo layer\"}}}")]
	private void TxpCnbDO7v1(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["layer"]?.ToString();
				dynamic val = columnAutoCadConnector.KNJCVFrmWQ1();
				JArray jArray = new JArray();
				int num = val.Count;
				int num2 = Math.Min(num, 1000);
				for (int i = 0; i < num2; i++)
				{
					dynamic val2 = val.Item(i);
					string text2 = val2.Layer;
					if (text == null || text2.Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						JObject jObject = new JObject();
						jObject["handle"] = (string)val2.Handle;
						jObject["objectName"] = (string)val2.ObjectName;
						jObject["layer"] = text2;
						JObject item = jObject;
						jArray.Add(item);
					}
				}
				mcpToolResult_0.Data["entities"] = jArray;
				mcpToolResult_0.Data["totalCount"] = num;
				mcpToolResult_0.Data["returnedCount"] = jArray.Count;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_all_lines", "Lay tat ca cac doi tuong Line/Polyline trong ModelSpace (co the loc theo Layer).", "{\"type\":\"object\",\"properties\":{\"layer\":{\"type\":\"string\",\"description\":\"Ten layer de loc (tuy chon)\"}}}")]
	private void OIBCnvZf3IS(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["layer"]?.ToString();
				dynamic val = columnAutoCadConnector.KNJCVFrmWQ1();
				JArray jArray = new JArray();
				int num = val.Count;
				for (int i = 0; i < num; i++)
				{
					dynamic val2 = val.Item(i);
					switch ((string)(object)val2.ObjectName)
					{
					default:
						continue;
					case "AcDbLine":
					case "AcDbPolyline":
					case "AcDb2dPolyline":
					case "AcDb3dPolyline":
					{
						string text2 = val2.Layer;
						if (text != null && !text2.Equals(text, StringComparison.OrdinalIgnoreCase))
						{
							continue;
						}
						dynamic val3 = ParseEntity(val2);
						if (val3 != null)
						{
							jArray.Add(val3);
						}
						if (jArray.Count < 500)
						{
							continue;
						}
						break;
					}
					}
					break;
				}
				mcpToolResult_0.Data["lines"] = jArray;
				mcpToolResult_0.Data["count"] = jArray.Count;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	private JObject ParseEntity(dynamic ent)
	{
		string text = ent.ObjectName;
		string text2 = ent.Handle;
		string text3 = ent.Layer;
		JObject jObject = new JObject
		{
			["handle"] = text2,
			["objectName"] = text,
			["layer"] = text3
		};
		switch (text)
		{
		case "AcDbPolyline":
		{
			double[] array4 = (double[])ent.Coordinates;
			JArray jArray = new JArray();
			double[] array5 = array4;
			foreach (double num in array5)
			{
				jArray.Add(num);
			}
			jObject["coordinates"] = jArray;
			jObject["closed"] = ent.Closed;
			break;
		}
		case "AcDbArc":
		{
			double[] array7 = (double[])ent.Center;
			jObject["x"] = array7[0];
			jObject["y"] = array7[1];
			jObject["z"] = array7[2];
			jObject["radius"] = (double)ent.Radius;
			jObject["startAngle"] = (double)ent.StartAngle;
			jObject["endAngle"] = (double)ent.EndAngle;
			break;
		}
		case "AcDbText":
		case "AcDbMText":
		{
			jObject["text"] = (string)ent.TextString;
			double[] array6 = (double[])ent.InsertionPoint;
			jObject["x"] = array6[0];
			jObject["y"] = array6[1];
			jObject["z"] = array6[2];
			break;
		}
		case "AcDbCircle":
		{
			double[] array3 = (double[])ent.Center;
			jObject["x"] = array3[0];
			jObject["y"] = array3[1];
			jObject["z"] = array3[2];
			jObject["radius"] = (double)ent.Radius;
			break;
		}
		case "AcDbLine":
		{
			double[] array = (double[])ent.StartPoint;
			double[] array2 = (double[])ent.EndPoint;
			jObject["startX"] = array[0];
			jObject["startY"] = array[1];
			jObject["startZ"] = array[2];
			jObject["endX"] = array2[0];
			jObject["endY"] = array2[1];
			jObject["endZ"] = array2[2];
			break;
		}
		}
		return jObject;
	}

	[McpToolAttribute("autocad_draw_circle", "Ve mot duong tron Circle moi.", "{\"type\":\"object\",\"properties\":{\"centerX\":{\"type\":\"number\"},\"centerY\":{\"type\":\"number\"},\"centerZ\":{\"type\":\"number\"},\"radius\":{\"type\":\"number\"},\"layer\":{\"type\":\"string\"},\"space\":{\"type\":\"string\"}},\"required\":[\"centerX\",\"centerY\",\"centerZ\",\"radius\"]}")]
	private void ODBCnBqfEpS(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				double[] array = new double[3]
				{
					jobject_0["centerX"].Value<double>(),
					jobject_0["centerY"].Value<double>(),
					jobject_0["centerZ"].Value<double>()
				};
				double num = jobject_0["radius"].Value<double>();
				JToken? jToken = jobject_0["space"];
				object obj;
				if (jToken == null)
				{
					obj = null;
				}
				else
				{
					obj = jToken.ToString();
					if (obj != null)
					{
						goto IL_0084;
					}
				}
				obj = "model";
				goto IL_0084;
				IL_0084:
				string string_ = (string)obj;
				dynamic val = columnAutoCadConnector.grhCVd3ewQy(string_);
				dynamic val2 = val.AddCircle(array, num);
				if (jobject_0["layer"] != null)
				{
					string text = jobject_0["layer"].ToString();
					EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text);
					val2.Layer = text;
				}
				mcpToolResult_0.Data["handle"] = val2.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_draw_line", "Ve mot duong thang Line moi.", "{\"type\":\"object\",\"properties\":{\"startX\":{\"type\":\"number\"},\"startY\":{\"type\":\"number\"},\"startZ\":{\"type\":\"number\"},\"endX\":{\"type\":\"number\"},\"endY\":{\"type\":\"number\"},\"endZ\":{\"type\":\"number\"},\"layer\":{\"type\":\"string\"},\"space\":{\"type\":\"string\",\"description\":\"model hoac paper\"}},\"required\":[\"startX\",\"startY\",\"startZ\",\"endX\",\"endY\",\"endZ\"]}")]
	private void XNBCnG4fgPy(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				double[] array = new double[3]
				{
					jobject_0["startX"].Value<double>(),
					jobject_0["startY"].Value<double>(),
					jobject_0["startZ"].Value<double>()
				};
				double[] array2 = new double[3]
				{
					jobject_0["endX"].Value<double>(),
					jobject_0["endY"].Value<double>(),
					jobject_0["endZ"].Value<double>()
				};
				JToken? jToken = jobject_0["space"];
				object obj;
				if (jToken != null)
				{
					obj = jToken.ToString();
					if (obj != null)
					{
						goto IL_00b7;
					}
				}
				else
				{
					obj = null;
				}
				obj = "model";
				goto IL_00b7;
				IL_00b7:
				string string_ = (string)obj;
				dynamic val = columnAutoCadConnector.grhCVd3ewQy(string_);
				dynamic val2 = val.AddLine(array, array2);
				if (jobject_0["layer"] != null)
				{
					string text = jobject_0["layer"].ToString();
					EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text);
					val2.Layer = text;
				}
				mcpToolResult_0.Data["handle"] = val2.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_draw_polyline", "Ve mot polyline kieu LightWeightPolyline.", "{\"type\":\"object\",\"properties\":{\"coordinates\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"Mang toa do dang flat [x1, y1, x2, y2, ...]\"},\"layer\":{\"type\":\"string\"},\"closed\":{\"type\":\"boolean\"},\"space\":{\"type\":\"string\"}},\"required\":[\"coordinates\"]}")]
	private void UQACnh9VxgC(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				JArray jArray = (JArray)jobject_0["coordinates"];
				double[] array = new double[jArray.Count];
				for (int i = 0; i < jArray.Count; i++)
				{
					array[i] = jArray[i].Value<double>();
				}
				JToken? jToken = jobject_0["space"];
				object obj;
				if (jToken != null)
				{
					obj = jToken.ToString();
					if (obj != null)
					{
						goto IL_01b4;
					}
				}
				else
				{
					obj = null;
				}
				obj = "model";
				goto IL_01b4;
				IL_01b4:
				string string_ = (string)obj;
				dynamic val = columnAutoCadConnector.grhCVd3ewQy(string_);
				dynamic val2 = val.AddLightWeightPolyline(array);
				if (jobject_0["closed"] != null && jobject_0["closed"].Value<bool>())
				{
					val2.Closed = true;
				}
				if (jobject_0["layer"] != null)
				{
					string text = jobject_0["layer"].ToString();
					EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text);
					val2.Layer = text;
				}
				mcpToolResult_0.Data["handle"] = val2.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_draw_arc", "Ve mot cung tron (Arc) qua cac thong so center, radius, startAngle, endAngle.", "{\"type\":\"object\",\"properties\":{\"centerX\":{\"type\":\"number\"},\"centerY\":{\"type\":\"number\"},\"centerZ\":{\"type\":\"number\"},\"radius\":{\"type\":\"number\"},\"startAngle\":{\"type\":\"number\",\"description\":\"Goc bat dau (do)\"},\"endAngle\":{\"type\":\"number\",\"description\":\"Goc ket thuc (do)\"},\"layer\":{\"type\":\"string\"},\"space\":{\"type\":\"string\"}},\"required\":[\"centerX\",\"centerY\",\"centerZ\",\"radius\",\"startAngle\",\"endAngle\"]}")]
	private void iaWCnwAOJCd(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				double[] array = new double[3]
				{
					jobject_0["centerX"].Value<double>(),
					jobject_0["centerY"].Value<double>(),
					jobject_0["centerZ"].Value<double>()
				};
				double num = jobject_0["radius"].Value<double>();
				double num2 = jobject_0["startAngle"].Value<double>() * Math.PI / 180.0;
				double num3 = jobject_0["endAngle"].Value<double>() * Math.PI / 180.0;
				JToken? jToken = jobject_0["space"];
				object obj;
				if (jToken != null)
				{
					obj = jToken.ToString();
					if (obj != null)
					{
						goto IL_00d4;
					}
				}
				else
				{
					obj = null;
				}
				obj = "model";
				goto IL_00d4;
				IL_00d4:
				string string_ = (string)obj;
				dynamic val = columnAutoCadConnector.grhCVd3ewQy(string_);
				dynamic val2 = val.AddArc(array, num, num2, num3);
				if (jobject_0["layer"] != null)
				{
					string text = jobject_0["layer"].ToString();
					EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text);
					val2.Layer = text;
				}
				mcpToolResult_0.Data["handle"] = val2.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_draw_xline", "Ve mot duong thang vo han (XLine) qua 2 diem dau va cuoi.", "{\"type\":\"object\",\"properties\":{\"point1X\":{\"type\":\"number\"},\"point1Y\":{\"type\":\"number\"},\"point1Z\":{\"type\":\"number\"},\"point2X\":{\"type\":\"number\"},\"point2Y\":{\"type\":\"number\"},\"point2Z\":{\"type\":\"number\"},\"layer\":{\"type\":\"string\"}},\"required\":[\"point1X\",\"point1Y\",\"point1Z\",\"point2X\",\"point2Y\",\"point2Z\"]}")]
	private void MbWCnQa63C5(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				double[] array = new double[3]
				{
					jobject_0["point1X"].Value<double>(),
					jobject_0["point1Y"].Value<double>(),
					jobject_0["point1Z"].Value<double>()
				};
				double[] array2 = new double[3]
				{
					jobject_0["point2X"].Value<double>(),
					jobject_0["point2Y"].Value<double>(),
					jobject_0["point2Z"].Value<double>()
				};
				dynamic val = columnAutoCadConnector.KNJCVFrmWQ1();
				dynamic val2 = val.AddXline(array, array2);
				if (jobject_0["layer"] != null)
				{
					string text = jobject_0["layer"].ToString();
					EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text);
					val2.Layer = text;
				}
				mcpToolResult_0.Data["handle"] = val2.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_draw_text", "Viet van ban (MText) vao ban ve.", "{\"type\":\"object\",\"properties\":{\"text\":{\"type\":\"string\"},\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"},\"height\":{\"type\":\"number\"},\"layer\":{\"type\":\"string\"},\"space\":{\"type\":\"string\"}},\"required\":[\"text\",\"x\",\"y\",\"z\",\"height\"]}")]
	private void XeGCn6wcirQ(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["text"].ToString();
				double[] array = new double[3]
				{
					jobject_0["x"].Value<double>(),
					jobject_0["y"].Value<double>(),
					jobject_0["z"].Value<double>()
				};
				double num = jobject_0["height"].Value<double>();
				JToken? jToken = jobject_0["space"];
				object obj;
				if (jToken != null)
				{
					obj = jToken.ToString();
					if (obj != null)
					{
						goto IL_009d;
					}
				}
				else
				{
					obj = null;
				}
				obj = "model";
				goto IL_009d;
				IL_009d:
				string string_ = (string)obj;
				dynamic val = columnAutoCadConnector.grhCVd3ewQy(string_);
				dynamic val2 = val.AddMText(array, num * 5.0, text);
				val2.Height = num;
				val2.AttachmentPoint = 5;
				val2.InsertionPoint = array;
				if (jobject_0["layer"] != null)
				{
					string text2 = jobject_0["layer"].ToString();
					EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text2);
					val2.Layer = text2;
				}
				mcpToolResult_0.Data["handle"] = val2.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_draw_single_text", "Ve mot thuc the Single Line Text (AcDbText) moi trong AutoCAD.", "{\"type\":\"object\",\"properties\":{\"text\":{\"type\":\"string\"},\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"},\"height\":{\"type\":\"number\"},\"alignment\":{\"type\":\"integer\"},\"layer\":{\"type\":\"string\"},\"styleName\":{\"type\":\"string\"},\"colorIndex\":{\"type\":\"integer\"},\"space\":{\"type\":\"string\"}},\"required\":[\"text\",\"x\",\"y\",\"z\",\"height\"]}")]
	private void aXNCnrNYUqB(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["text"].ToString();
				double[] array = new double[3]
				{
					jobject_0["x"].Value<double>(),
					jobject_0["y"].Value<double>(),
					jobject_0["z"].Value<double>()
				};
				double num = jobject_0["height"].Value<double>();
				JToken? jToken = jobject_0["space"];
				object obj;
				if (jToken == null)
				{
					obj = null;
				}
				else
				{
					obj = jToken.ToString();
					if (obj != null)
					{
						goto IL_0097;
					}
				}
				obj = "model";
				goto IL_0097;
				IL_0097:
				string string_ = (string)obj;
				dynamic val = columnAutoCadConnector.grhCVd3ewQy(string_);
				dynamic val2 = val.AddText(text, array, num);
				if (jobject_0["alignment"] != null)
				{
					int num2 = jobject_0["alignment"].Value<int>();
					val2.Alignment = num2;
					if (num2 != 0)
					{
						val2.TextAlignmentPoint = array;
						val2.InsertionPoint = array;
					}
				}
				if (jobject_0["styleName"] != null)
				{
					val2.StyleName = jobject_0["styleName"].ToString();
				}
				if (jobject_0["colorIndex"] != null)
				{
					val2.Color = jobject_0["colorIndex"].Value<int>();
				}
				val2.Update();
				if (jobject_0["layer"] != null)
				{
					string text2 = jobject_0["layer"].ToString();
					EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text2);
					val2.Layer = text2;
				}
				mcpToolResult_0.Data["handle"] = val2.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_draw_column", "Ve thuc the Cot dang chu nhat (Closed Polyline, tuy chon tô SOLID Hatch).", "{\"type\":\"object\",\"properties\":{\"centerX\":{\"type\":\"number\"},\"centerY\":{\"type\":\"number\"},\"width\":{\"type\":\"number\",\"description\":\"Be rong cot (mm)\"},\"height\":{\"type\":\"number\",\"description\":\"Chieu cao cot (mm)\"},\"angle\":{\"type\":\"number\",\"description\":\"Goc xoay cot (do)\"},\"layer\":{\"type\":\"string\"},\"fillHatch\":{\"type\":\"boolean\"}},\"required\":[\"centerX\",\"centerY\",\"width\",\"height\"]}")]
	private void i4BCnXZIonJ(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				double num = jobject_0["centerX"].Value<double>();
				double num2 = jobject_0["centerY"].Value<double>();
				double num3 = jobject_0["width"].Value<double>();
				double num4 = jobject_0["height"].Value<double>();
				JToken? jToken = jobject_0["angle"];
				double num5 = ((jToken != null) ? jToken.Value<double>() : 0.0) * Math.PI / 180.0;
				JToken? jToken2 = jobject_0["fillHatch"];
				bool flag = jToken2 != null && jToken2.Value<bool>();
				double num6 = (0.0 - num3) / 2.0;
				double num7 = (0.0 - num4) / 2.0;
				double num8 = num3 / 2.0;
				double num9 = (0.0 - num4) / 2.0;
				double num10 = num3 / 2.0;
				double num11 = num4 / 2.0;
				double num12 = (0.0 - num3) / 2.0;
				double num13 = num4 / 2.0;
				double num14 = Math.Cos(num5);
				double num15 = Math.Sin(num5);
				double[] array = new double[10];
				array[0] = num + (num6 * num14 - num7 * num15);
				array[1] = num2 + (num6 * num15 + num7 * num14);
				array[2] = num + (num8 * num14 - num9 * num15);
				array[3] = num2 + (num8 * num15 + num9 * num14);
				array[4] = num + (num10 * num14 - num11 * num15);
				array[5] = num2 + (num10 * num15 + num11 * num14);
				array[6] = num + (num12 * num14 - num13 * num15);
				array[7] = num2 + (num12 * num15 + num13 * num14);
				array[8] = array[0];
				array[9] = array[1];
				dynamic val = columnAutoCadConnector.KNJCVFrmWQ1();
				dynamic val2 = val.AddLightWeightPolyline(array);
				val2.Closed = true;
				if (jobject_0["layer"] != null)
				{
					string text = jobject_0["layer"].ToString();
					EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text);
					val2.Layer = text;
				}
				if (flag)
				{
					try
					{
						dynamic val3 = val.AddHatch(0, "SOLID", true);
						object[] array2 = new object[1] { val2 };
						val3.AppendOuterLoop(array2);
						val3.Evaluate();
						if (jobject_0["layer"] != null)
						{
							val3.Layer = jobject_0["layer"].ToString();
						}
					}
					catch
					{
					}
				}
				mcpToolResult_0.Data["handle"] = val2.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_draw_beam", "Ve nét dam gồm 2 duong song song offset tu truc dam qua be rong width.", "{\"type\":\"object\",\"properties\":{\"startX\":{\"type\":\"number\"},\"startY\":{\"type\":\"number\"},\"endX\":{\"type\":\"number\"},\"endY\":{\"type\":\"number\"},\"width\":{\"type\":\"number\",\"description\":\"Be rong dam (mm)\"},\"layer\":{\"type\":\"string\"}},\"required\":[\"startX\",\"startY\",\"endX\",\"endY\",\"width\"]}")]
	private void bp6Cn0nbKLm(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				double num = jobject_0["startX"].Value<double>();
				double num2 = jobject_0["startY"].Value<double>();
				double num3 = jobject_0["endX"].Value<double>();
				double num4 = jobject_0["endY"].Value<double>();
				double num5 = jobject_0["width"].Value<double>();
				double num6 = num3 - num;
				double num7 = num4 - num2;
				double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
				if (num8 >= 0.0001)
				{
					double num9 = num6 / num8;
					double num10 = 0.0 - num7 / num8;
					double num11 = num9;
					double num12 = num5 / 2.0;
					double[] array = new double[3]
					{
						num + num10 * num12,
						num2 + num11 * num12,
						0.0
					};
					double[] array2 = new double[3]
					{
						num3 + num10 * num12,
						num4 + num11 * num12,
						0.0
					};
					double[] array3 = new double[3]
					{
						num - num10 * num12,
						num2 - num11 * num12,
						0.0
					};
					double[] array4 = new double[3]
					{
						num3 - num10 * num12,
						num4 - num11 * num12,
						0.0
					};
					dynamic val = columnAutoCadConnector.KNJCVFrmWQ1();
					dynamic val2 = val.AddLine(array, array2);
					dynamic val3 = val.AddLine(array3, array4);
					if (jobject_0["layer"] != null)
					{
						string text = jobject_0["layer"].ToString();
						EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text);
						val2.Layer = text;
						val3.Layer = text;
					}
					mcpToolResult_0.Data["handleLine1"] = val2.Handle;
					mcpToolResult_0.Data["handleLine2"] = val3.Handle;
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Hai diem dau cuoi trung nhau.";
				}
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_draw_foundation", "Ve Dai Mong va ve cac Coc tron ben trong dai mong.", "{\"type\":\"object\",\"properties\":{\"boundaryCoords\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"Mang toa do flat bao quanh dai mong [x1, y1, x2, y2, ...]\"},\"piles\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"}},\"required\":[\"x\",\"y\"]},\"description\":\"Danh sach tam toa do cua cac coc\"},\"pileRadius\":{\"type\":\"number\",\"description\":\"Ban kinh coc\"},\"layer\":{\"type\":\"string\"}},\"required\":[\"boundaryCoords\",\"piles\",\"pileRadius\"]}")]
	private void hDWCn27Zc8y(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				JArray jArray = (JArray)jobject_0["boundaryCoords"];
				double[] array = new double[jArray.Count];
				for (int i = 0; i < jArray.Count; i++)
				{
					array[i] = jArray[i].Value<double>();
				}
				dynamic val = columnAutoCadConnector.KNJCVFrmWQ1();
				dynamic val2 = val.AddLightWeightPolyline(array);
				val2.Closed = true;
				if (jobject_0["layer"] != null)
				{
					string text = jobject_0["layer"].ToString();
					EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text);
					val2.Layer = text;
				}
				JArray jArray2 = (JArray)jobject_0["piles"];
				double num = jobject_0["pileRadius"].Value<double>();
				JArray jArray3 = new JArray();
				foreach (JObject item in jArray2)
				{
					double num2 = item["x"].Value<double>();
					double num3 = item["y"].Value<double>();
					double[] array2 = new double[3] { num2, num3, 0.0 };
					dynamic val3 = val.AddCircle(array2, num);
					if (jobject_0["layer"] != null)
					{
						val3.Layer = jobject_0["layer"].ToString();
					}
					jArray3.Add((string)val3.Handle);
				}
				mcpToolResult_0.Data["foundationHandle"] = val2.Handle;
				mcpToolResult_0.Data["pileHandles"] = jArray3;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_draw_table", "Tao mot Table moi trong AutoCAD.", "{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"},\"numRows\":{\"type\":\"integer\"},\"numCols\":{\"type\":\"integer\"},\"rowHeight\":{\"type\":\"number\"},\"colWidth\":{\"type\":\"number\"},\"data\":{\"type\":\"array\",\"items\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"description\":\"Ma tran du lieu 2D truyen vao cac o (tuy chon)\"},\"layer\":{\"type\":\"string\"},\"space\":{\"type\":\"string\"}},\"required\":[\"x\",\"y\",\"z\",\"numRows\",\"numCols\",\"rowHeight\",\"colWidth\"]}")]
	private void S8oCnfCQxXe(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				double[] array = new double[3]
				{
					jobject_0["x"].Value<double>(),
					jobject_0["y"].Value<double>(),
					jobject_0["z"].Value<double>()
				};
				int num = jobject_0["numRows"].Value<int>();
				int num2 = jobject_0["numCols"].Value<int>();
				double num3 = jobject_0["rowHeight"].Value<double>();
				double num4 = jobject_0["colWidth"].Value<double>();
				JToken? jToken = jobject_0["space"];
				object obj;
				if (jToken != null)
				{
					obj = jToken.ToString();
					if (obj != null)
					{
						goto IL_00c3;
					}
				}
				else
				{
					obj = null;
				}
				obj = "model";
				goto IL_00c3;
				IL_00c3:
				string string_ = (string)obj;
				dynamic val = columnAutoCadConnector.grhCVd3ewQy(string_);
				dynamic val2 = val.AddTable(array, num, num2, num3, num4);
				if (jobject_0["layer"] != null)
				{
					string text = jobject_0["layer"].ToString();
					EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text);
					val2.Layer = text;
				}
				if (jobject_0["data"] != null)
				{
					JArray jArray = (JArray)jobject_0["data"];
					for (int i = 0; i < Math.Min(jArray.Count, num); i++)
					{
						JArray jArray2 = (JArray)jArray[i];
						for (int num5 = 0; num5 < Math.Min(jArray2.Count, num2); num5++)
						{
							JToken jToken2 = jArray2[num5];
							object obj2;
							if (jToken2 != null)
							{
								obj2 = jToken2.ToString();
								if (obj2 != null)
								{
									goto IL_0231;
								}
							}
							else
							{
								obj2 = null;
							}
							obj2 = "";
							goto IL_0231;
							IL_0231:
							string text2 = (string)obj2;
							val2.SetText(i, num5, text2);
						}
					}
				}
				mcpToolResult_0.Data["handle"] = val2.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_table_data", "Doc ma tran du lieu chu trong cac o cua Table trong AutoCAD.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"}},\"required\":[\"handle\"]}")]
	private void JIGCnIZwR9L(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				if (!((val2.ObjectName != "AcDbTable") ? true : false))
				{
					int num = val2.Rows;
					int num2 = val2.Columns;
					JArray jArray = new JArray();
					for (int i = 0; i < num; i++)
					{
						JArray jArray2 = new JArray();
						for (int j = 0; j < num2; j++)
						{
							string text2 = (string)val2.GetText(i, j);
							jArray2.Add(text2 ?? "");
						}
						jArray.Add(jArray2);
					}
					mcpToolResult_0.Data["data"] = jArray;
					mcpToolResult_0.Data["rows"] = num;
					mcpToolResult_0.Data["cols"] = num2;
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Doi tuong khong phai la Table.";
				}
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_update_table_cell", "Cap nhat noi dung text cua mot o (row, col) trong Table trong AutoCAD.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"row\":{\"type\":\"integer\"},\"col\":{\"type\":\"integer\"},\"text\":{\"type\":\"string\"}},\"required\":[\"handle\",\"row\",\"col\",\"text\"]}")]
	private void MeQCnyOG1bN(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				int num = jobject_0["row"].Value<int>();
				int num2 = jobject_0["col"].Value<int>();
				string text2 = jobject_0["text"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				if (val2.ObjectName != "AcDbTable")
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Doi tuong khong phai la Table.";
				}
				else
				{
					val2.SetText(num, num2, text2);
					mcpToolResult_0.Success = true;
				}
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_draw_dimension", "Ve duong kich thuoc (Aligned Dimension) trong AutoCAD.", "{\"type\":\"object\",\"properties\":{\"pt1X\":{\"type\":\"number\"},\"pt1Y\":{\"type\":\"number\"},\"pt1Z\":{\"type\":\"number\"},\"pt2X\":{\"type\":\"number\"},\"pt2Y\":{\"type\":\"number\"},\"pt2Z\":{\"type\":\"number\"},\"textX\":{\"type\":\"number\",\"description\":\"Toa do X de dat duong dim\"},\"textY\":{\"type\":\"number\",\"description\":\"Toa do Y de dat duong dim\"},\"textZ\":{\"type\":\"number\",\"description\":\"Toa do Z de dat duong dim\"},\"layer\":{\"type\":\"string\"},\"space\":{\"type\":\"string\"}},\"required\":[\"pt1X\",\"pt1Y\",\"pt1Z\",\"pt2X\",\"pt2Y\",\"pt2Z\",\"textX\",\"textY\",\"textZ\"]}")]
	private void XejCnSxOKFv(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				double[] array = new double[3]
				{
					jobject_0["pt1X"].Value<double>(),
					jobject_0["pt1Y"].Value<double>(),
					jobject_0["pt1Z"].Value<double>()
				};
				double[] array2 = new double[3]
				{
					jobject_0["pt2X"].Value<double>(),
					jobject_0["pt2Y"].Value<double>(),
					jobject_0["pt2Z"].Value<double>()
				};
				double[] array3 = new double[3]
				{
					jobject_0["textX"].Value<double>(),
					jobject_0["textY"].Value<double>(),
					jobject_0["textZ"].Value<double>()
				};
				JToken? jToken = jobject_0["space"];
				object obj;
				if (jToken == null)
				{
					obj = null;
				}
				else
				{
					obj = jToken.ToString();
					if (obj != null)
					{
						goto IL_00f9;
					}
				}
				obj = "model";
				goto IL_00f9;
				IL_00f9:
				string string_ = (string)obj;
				dynamic val = columnAutoCadConnector.grhCVd3ewQy(string_);
				dynamic val2 = val.AddDimAligned(array, array2, array3);
				if (jobject_0["layer"] != null)
				{
					string text = jobject_0["layer"].ToString();
					EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text);
					val2.Layer = text;
				}
				mcpToolResult_0.Data["handle"] = val2.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_draw_leader", "Ve duong chi dan (Leader) kem ghi chu.", "{\"type\":\"object\",\"properties\":{\"points\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"Toa do cac diem cua duong chi dan, flat: [x1,y1,z1,x2,y2,z2...]\"},\"text\":{\"type\":\"string\",\"description\":\"Noi dung ghi chu o cuoi duong leader\"},\"textHeight\":{\"type\":\"number\"},\"layer\":{\"type\":\"string\"}},\"required\":[\"points\",\"text\",\"textHeight\"]}")]
	private void ISwCnWhYaBx(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				JArray jArray = (JArray)jobject_0["points"];
				double[] array = new double[jArray.Count];
				for (int i = 0; i < jArray.Count; i++)
				{
					array[i] = jArray[i].Value<double>();
				}
				dynamic val = columnAutoCadConnector.KNJCVFrmWQ1();
				double[] array2 = new double[3]
				{
					array[^3],
					array[^2],
					array[^1]
				};
				double num = jobject_0["textHeight"].Value<double>();
				dynamic val2 = val.AddMText(array2, num * 10.0, jobject_0["text"].ToString());
				val2.Height = num;
				dynamic val3 = val.AddLeader(array, val2, 0);
				if (jobject_0["layer"] != null)
				{
					string text = jobject_0["layer"].ToString();
					EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text);
					val2.Layer = text;
					val3.Layer = text;
				}
				mcpToolResult_0.Data["leaderHandle"] = val3.Handle;
				mcpToolResult_0.Data["textHandle"] = val2.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_add_hatch", "To Hatch SOLID hoac Pattern cho Polyline khep kin bang Handle.", "{\"type\":\"object\",\"properties\":{\"polylineHandle\":{\"type\":\"string\"},\"patternName\":{\"type\":\"string\",\"description\":\"SOLID hoac ANSI31...\"},\"layer\":{\"type\":\"string\"}},\"required\":[\"polylineHandle\",\"patternName\"]}")]
	private void x9GCn8tjsqw(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["polylineHandle"].ToString();
				string text2 = jobject_0["patternName"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				object obj = val.HandleToObject(text);
				dynamic val2 = columnAutoCadConnector.KNJCVFrmWQ1();
				dynamic val3 = val2.AddHatch(0, text2, true);
				object[] array = new object[1] { obj };
				val3.AppendOuterLoop(array);
				val3.Evaluate();
				if (jobject_0["layer"] != null)
				{
					string text3 = jobject_0["layer"].ToString();
					EnsureLayerExists(val, text3);
					val3.Layer = text3;
				}
				mcpToolResult_0.Data["handle"] = val3.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_update_text", "Cap nhat noi dung chu cua thuc the Text hoac MText bang Handle.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"newText\":{\"type\":\"string\"},\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"},\"attachmentPoint\":{\"type\":\"integer\"},\"width\":{\"type\":\"number\"}},\"required\":[\"handle\",\"newText\"]}")]
	private void LqcCn5dyLN2(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				string text2 = jobject_0["newText"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				val2.TextString = text2;
				if (jobject_0["x"] != null && jobject_0["y"] != null && jobject_0["z"] != null)
				{
					double[] array = new double[3]
					{
						jobject_0["x"].Value<double>(),
						jobject_0["y"].Value<double>(),
						jobject_0["z"].Value<double>()
					};
					val2.InsertionPoint = array;
				}
				bool flag;
				if ((!(flag = jobject_0["attachmentPoint"] != null)) ? ((object)flag) : (flag & (val2.ObjectName == "AcDbMText")))
				{
					val2.AttachmentPoint = jobject_0["attachmentPoint"].Value<int>();
				}
				if ((flag = jobject_0["width"] != null) ? (flag & (val2.ObjectName == "AcDbMText")) : ((object)flag))
				{
					val2.Width = jobject_0["width"].Value<double>();
				}
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_update_entity_properties", "Thay doi cac thuoc tinh nhu Layer, Mau sac (ColorIndex), Kieu net (Linetype), va LinetypeScale cho thuc the bang Handle.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"layer\":{\"type\":\"string\"},\"colorIndex\":{\"type\":\"integer\"},\"linetype\":{\"type\":\"string\"},\"linetypeScale\":{\"type\":\"number\"}},\"required\":[\"handle\"]}")]
	private void enlCnunwUTI(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				if (jobject_0["layer"] != null)
				{
					string text2 = jobject_0["layer"].ToString();
					EnsureLayerExists(val, text2);
					val2.Layer = text2;
				}
				if (jobject_0["colorIndex"] != null)
				{
					val2.Color = jobject_0["colorIndex"].Value<int>();
				}
				if (jobject_0["linetype"] != null)
				{
					val2.Linetype = jobject_0["linetype"].ToString();
				}
				if (jobject_0["linetypeScale"] != null)
				{
					val2.LinetypeScale = jobject_0["linetypeScale"].Value<double>();
				}
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_update_entity_text_style", "Thay doi Text Style cho Text/MText/Table bang Handle.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"styleName\":{\"type\":\"string\"}},\"required\":[\"handle\",\"styleName\"]}")]
	private void wqrCn1QrTVf(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				string text2 = jobject_0["styleName"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				if (!(val2.ObjectName == "AcDbTable"))
				{
					val2.StyleName = text2;
				}
				else
				{
					int num = val2.Rows;
					int num2 = val2.Columns;
					for (int i = 0; i < num; i++)
					{
						for (int j = 0; j < num2; j++)
						{
							val2.SetTextStyle(i, j, text2);
						}
					}
				}
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_update_entity_dim_style", "Thay doi Dim Style cho Dimension bang Handle.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"styleName\":{\"type\":\"string\"}},\"required\":[\"handle\",\"styleName\"]}")]
	private void fy8Cn75dKXG(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				string text2 = jobject_0["styleName"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				val.DimStyles.Item(text2);
				val2.StyleName = text2;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_move_entity", "Di chuyen thuc the theo vector dich chuyen tu Diem A den Diem B.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"fromX\":{\"type\":\"number\"},\"fromY\":{\"type\":\"number\"},\"fromZ\":{\"type\":\"number\"},\"toX\":{\"type\":\"number\"},\"toY\":{\"type\":\"number\"},\"toZ\":{\"type\":\"number\"}},\"required\":[\"handle\",\"fromX\",\"fromY\",\"fromZ\",\"toX\",\"toY\",\"toZ\"]}")]
	private void xLSCnO4wQYx(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				double[] array = new double[3]
				{
					jobject_0["fromX"].Value<double>(),
					jobject_0["fromY"].Value<double>(),
					jobject_0["fromZ"].Value<double>()
				};
				double[] array2 = new double[3]
				{
					jobject_0["toX"].Value<double>(),
					jobject_0["toY"].Value<double>(),
					jobject_0["toZ"].Value<double>()
				};
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				val2.Move(array, array2);
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_rotate_entity", "Xoay thuc the quanh mot diem goc voi mot goc xoay (Radian).", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"baseX\":{\"type\":\"number\"},\"baseY\":{\"type\":\"number\"},\"baseZ\":{\"type\":\"number\"},\"angle\":{\"type\":\"number\",\"description\":\"Goc xoay bang Radian\"}},\"required\":[\"handle\",\"baseX\",\"baseY\",\"baseZ\",\"angle\"]}")]
	private void KWLCnqLXeFY(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				double[] array = new double[3]
				{
					jobject_0["baseX"].Value<double>(),
					jobject_0["baseY"].Value<double>(),
					jobject_0["baseZ"].Value<double>()
				};
				double num = jobject_0["angle"].Value<double>();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				val2.Rotate(array, num);
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_scale_entity", "Co gian thuc the quanh mot diem goc voi ti le scale factor.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"baseX\":{\"type\":\"number\"},\"baseY\":{\"type\":\"number\"},\"baseZ\":{\"type\":\"number\"},\"scaleFactor\":{\"type\":\"number\"}},\"required\":[\"handle\",\"baseX\",\"baseY\",\"baseZ\",\"scaleFactor\"]}")]
	private void bl3Cng1VnD0(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				double[] array = new double[3]
				{
					jobject_0["baseX"].Value<double>(),
					jobject_0["baseY"].Value<double>(),
					jobject_0["baseZ"].Value<double>()
				};
				double num = jobject_0["scaleFactor"].Value<double>();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				val2.ScaleEntity(array, num);
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_copy_entity", "Sao chep thuc the theo vector dich chuyen tu Diem A den Diem B, tra va handle cua ban sao moi.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"fromX\":{\"type\":\"number\"},\"fromY\":{\"type\":\"number\"},\"fromZ\":{\"type\":\"number\"},\"toX\":{\"type\":\"number\"},\"toY\":{\"type\":\"number\"},\"toZ\":{\"type\":\"number\"}},\"required\":[\"handle\",\"fromX\",\"fromY\",\"fromZ\",\"toX\",\"toY\",\"toZ\"]}")]
	private void Y74CnaCFZfT(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				double[] array = new double[3]
				{
					jobject_0["fromX"].Value<double>(),
					jobject_0["fromY"].Value<double>(),
					jobject_0["fromZ"].Value<double>()
				};
				double[] array2 = new double[3]
				{
					jobject_0["toX"].Value<double>(),
					jobject_0["toY"].Value<double>(),
					jobject_0["toZ"].Value<double>()
				};
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				dynamic val3 = val2.Copy();
				val3.Move(array, array2);
				mcpToolResult_0.Data["handle"] = val3.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_mirror_entity", "Doi xung thuc the qua mot truc di qua 2 diem.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"point1X\":{\"type\":\"number\"},\"point1Y\":{\"type\":\"number\"},\"point1Z\":{\"type\":\"number\"},\"point2X\":{\"type\":\"number\"},\"point2Y\":{\"type\":\"number\"},\"point2Z\":{\"type\":\"number\"}},\"required\":[\"handle\",\"point1X\",\"point1Y\",\"point1Z\",\"point2X\",\"point2Y\",\"point2Z\"]}")]
	private void hwGCnKKVjdk(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				double[] array = new double[3]
				{
					jobject_0["point1X"].Value<double>(),
					jobject_0["point1Y"].Value<double>(),
					jobject_0["point1Z"].Value<double>()
				};
				double[] array2 = new double[3]
				{
					jobject_0["point2X"].Value<double>(),
					jobject_0["point2Y"].Value<double>(),
					jobject_0["point2Z"].Value<double>()
				};
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				dynamic val3 = val2.Mirror(array, array2);
				mcpToolResult_0.Data["handle"] = val3.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_offset_entity", "Tao thuc the song song (Offset) tu mot thuc the hien co bang Handle.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"distance\":{\"type\":\"number\",\"description\":\"Khoang cach offset\"}},\"required\":[\"handle\",\"distance\"]}")]
	private void dInCnE66TZr(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				double num = jobject_0["distance"].Value<double>();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				object obj = val2.Offset(num);
				JArray jArray = new JArray();
				if (obj is Array array)
				{
					foreach (object item in array)
					{
						if (item != null)
						{
							dynamic val3 = item;
							jArray.Add((string)val3.Handle);
						}
					}
				}
				else if (obj != null)
				{
					dynamic val4 = obj;
					jArray.Add((string)val4.Handle);
				}
				mcpToolResult_0.Data["handles"] = jArray;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_explode_entity", "Pha ra (Explode) mot thuc the phuc tap (Block Reference, Polyline...) va tra ve mang Handles cac thuc the con.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"}},\"required\":[\"handle\"]}")]
	private void nsMCn4cPa3i(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				dynamic val3 = val2.Explode();
				JArray jArray = new JArray();
				if (val3 is Array array)
				{
					foreach (object item in array)
					{
						if (item != null)
						{
							dynamic val4 = item;
							jArray.Add((string)val4.Handle);
						}
					}
				}
				mcpToolResult_0.Data["handles"] = jArray;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_delete_entity", "Xoa thuc the ra khoi ban ve bang Handle.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"}},\"required\":[\"handle\"]}")]
	private void H90CnoDSfU8(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				val2.Delete();
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_bounding_box", "Lay toa do hop bao cua thuc the AutoCAD bang Handle.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"}},\"required\":[\"handle\"]}")]
	private void o8sCnkq7b7u(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				object obj = null;
				object obj2 = null;
				val2.GetBoundingBox(out obj, out obj2);
				double[] array = (double[])obj;
				double[] array2 = (double[])obj2;
				mcpToolResult_0.Data["minX"] = array[0];
				mcpToolResult_0.Data["minY"] = array[1];
				mcpToolResult_0.Data["minZ"] = array[2];
				mcpToolResult_0.Data["maxX"] = array2[0];
				mcpToolResult_0.Data["maxY"] = array2[1];
				mcpToolResult_0.Data["maxZ"] = array2[2];
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_intersection_points", "Lay toa do giao diem giua 2 thuc the bat ky qua Handles cua chung.", "{\"type\":\"object\",\"properties\":{\"handle1\":{\"type\":\"string\"},\"handle2\":{\"type\":\"string\"}},\"required\":[\"handle1\",\"handle2\"]}")]
	private void YrsCnA32VKp(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle1"].ToString();
				string text2 = jobject_0["handle2"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				dynamic val3 = val.HandleToObject(text2);
				double[] array = (double[])val2.IntersectWith(val3, 0);
				JArray jArray = new JArray();
				if (array != null && array.Length != 0)
				{
					for (int i = 0; i < array.Length; i += 3)
					{
						JObject item = new JObject
						{
							["x"] = array[i],
							["y"] = array[i + 1],
							["z"] = array[i + 2]
						};
						jArray.Add(item);
					}
				}
				mcpToolResult_0.Data["points"] = jArray;
				mcpToolResult_0.Data["count"] = jArray.Count;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_block_attributes", "Lay tat ca cac the tag va gia tri Attribute cua Block Reference theo Handle.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"}},\"required\":[\"handle\"]}")]
	private void Ld9CnFoTvvN(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				if (!((val2.ObjectName != "AcDbBlockReference") ? true : false))
				{
					JObject jObject = new JObject();
					if (val2.HasAttributes)
					{
						dynamic attributes = val2.GetAttributes();
						foreach (dynamic item in attributes)
						{
							string propertyName = item.TagString;
							string text2 = item.TextString;
							jObject[propertyName] = text2;
						}
					}
					mcpToolResult_0.Data["attributes"] = jObject;
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Doi tuong khong phai la Block Reference.";
				}
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_update_block_attributes", "Cap nhat gia tri attributes theo Tag trong Block Reference bang Handle.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"attributes\":{\"type\":\"object\",\"description\":\"Cap key-value cac cap Tag va Value moi\"}},\"required\":[\"handle\",\"attributes\"]}")]
	private void hVACnYxc5jF(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				JObject jObject = (JObject)jobject_0["attributes"];
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				if (!((val2.ObjectName != "AcDbBlockReference") ? true : false))
				{
					if (val2.HasAttributes)
					{
						dynamic attributes = val2.GetAttributes();
						foreach (dynamic item in attributes)
						{
							string propertyName = item.TagString;
							if (jObject[propertyName] != null)
							{
								item.TextString = jObject[propertyName].ToString();
							}
						}
					}
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Doi tuong khong phai la Block Reference.";
				}
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_dynamic_block_properties", "Lay tat ca cac thuoc tinh dynamic (Visibility, Length, Angle...) cua Dynamic Block theo Handle.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"}},\"required\":[\"handle\"]}")]
	private void GaiCnd8WL9e(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				if (val2.ObjectName != "AcDbBlockReference")
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Doi tuong khong phai la Block Reference.";
				}
				else
				{
					JArray jArray = new JArray();
					if (val2.IsDynamicBlock)
					{
						dynamic dynamicBlockProperties = val2.GetDynamicBlockProperties();
						foreach (dynamic item2 in dynamicBlockProperties)
						{
							JObject jObject = new JObject();
							jObject["name"] = (string)item2.PropertyName;
							jObject["value"] = JToken.FromObject(item2.Value);
							jObject["readOnly"] = (bool)item2.ReadOnly;
							JObject item = jObject;
							jArray.Add(item);
						}
					}
					mcpToolResult_0.Data["properties"] = jArray;
					mcpToolResult_0.Data["isDynamic"] = val2.IsDynamicBlock;
					mcpToolResult_0.Success = true;
				}
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_update_dynamic_block_property", "Thay doi gia tri cua mot thuoc tinh dong (Dynamic Property) trong Dynamic Block bang Handle.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"propertyName\":{\"type\":\"string\"},\"value\":{\"type\":\"object\"}},\"required\":[\"handle\",\"propertyName\",\"value\"]}")]
	private void fSMCnpErtw5(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				string text2 = jobject_0["propertyName"].ToString();
				JToken jToken = jobject_0["value"];
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				if (!((!val2.IsDynamicBlock) ? true : false))
				{
					bool flag = false;
					dynamic dynamicBlockProperties = val2.GetDynamicBlockProperties();
					foreach (dynamic item in dynamicBlockProperties)
					{
						if (string.Equals(item.PropertyName, text2, StringComparison.OrdinalIgnoreCase))
						{
							object obj = jToken.ToObject<object>();
							if (jToken.Type != JTokenType.Float)
							{
								if (jToken.Type == JTokenType.Integer)
								{
									obj = jToken.Value<int>();
								}
							}
							else
							{
								obj = jToken.Value<double>();
							}
							item.Value = obj;
							flag = true;
							break;
						}
					}
					mcpToolResult_0.Success = flag;
					if (!flag)
					{
						mcpToolResult_0.Error = "Khong tim thay thuoc tinh dynamic: " + text2;
					}
				}
				else
				{
					mcpToolResult_0.Success = false;
					mcpToolResult_0.Error = "Doi tuong khong phai la Dynamic Block.";
				}
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_insert_block", "Chen Block Reference moi vao ban ve (kem dien cac attributes).", "{\"type\":\"object\",\"properties\":{\"blockName\":{\"type\":\"string\"},\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"},\"scaleX\":{\"type\":\"number\"},\"scaleY\":{\"type\":\"number\"},\"rotation\":{\"type\":\"number\",\"description\":\"Goc xoay bang do\"},\"attributes\":{\"type\":\"object\",\"description\":\"Cap tag-value attributes de dien ngay (tuy chon)\"},\"layer\":{\"type\":\"string\"},\"space\":{\"type\":\"string\"}},\"required\":[\"blockName\",\"x\",\"y\",\"z\"]}")]
	private void md2CntyEYQl(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["blockName"].ToString();
				double[] array = new double[3]
				{
					jobject_0["x"].Value<double>(),
					jobject_0["y"].Value<double>(),
					jobject_0["z"].Value<double>()
				};
				JToken? jToken = jobject_0["scaleX"];
				double num = ((jToken == null) ? 1.0 : jToken.Value<double>());
				JToken? jToken2 = jobject_0["scaleY"];
				double num2 = ((jToken2 != null) ? jToken2.Value<double>() : 1.0);
				JToken? jToken3 = jobject_0["rotation"];
				double num3 = ((jToken3 == null) ? 0.0 : jToken3.Value<double>()) * Math.PI / 180.0;
				JToken? jToken4 = jobject_0["space"];
				object obj;
				if (jToken4 == null)
				{
					obj = null;
				}
				else
				{
					obj = jToken4.ToString();
					if (obj != null)
					{
						goto IL_00e8;
					}
				}
				obj = "model";
				goto IL_00e8;
				IL_00e8:
				string string_ = (string)obj;
				dynamic val = columnAutoCadConnector.grhCVd3ewQy(string_);
				dynamic val2 = val.InsertBlock(array, text, num, num2, 1.0, num3);
				if (jobject_0["layer"] != null)
				{
					string text2 = jobject_0["layer"].ToString();
					EnsureLayerExists(columnAutoCadConnector.ourCVpkUHCT(), text2);
					val2.Layer = text2;
				}
				bool flag;
				if ((!(flag = jobject_0["attributes"] != null)) ? ((object)flag) : (flag & val2.HasAttributes))
				{
					JObject jObject = (JObject)jobject_0["attributes"];
					dynamic attributes = val2.GetAttributes();
					foreach (dynamic item in attributes)
					{
						string propertyName = item.TagString;
						if (jObject[propertyName] != null)
						{
							item.TextString = jObject[propertyName].ToString();
						}
					}
				}
				mcpToolResult_0.Data["handle"] = val2.Handle;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_xdata", "Doc du lieu mo rong (XData) cua thuc the bang Handle va ten AppName.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"appName\":{\"type\":\"string\"}},\"required\":[\"handle\",\"appName\"]}")]
	private void oxmCnzwuLaC(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				string text2 = jobject_0["appName"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				object obj = null;
				object obj2 = null;
				val2.GetXData(text2, out obj, out obj2);
				JArray jArray = new JArray();
				if (obj is short[] array && obj2 is object[] array2)
				{
					JObject jObject;
					object obj4;
					JObject item;
					for (int i = 0; i < array.Length; jObject["value"] = (string?)obj4, item = jObject, jArray.Add(item), i++)
					{
						jObject = new JObject { ["typeCode"] = array[i] };
						object obj3 = array2[i];
						if (obj3 == null)
						{
							obj4 = null;
						}
						else
						{
							obj4 = obj3.ToString();
							if (obj4 != null)
							{
								continue;
							}
						}
						obj4 = "";
					}
				}
				mcpToolResult_0.Data["xdata"] = jArray;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_set_xdata", "Ghi du lieu mo rong (XData) cho thuc the AutoCAD de luu thong tin logic.", "{\"type\":\"object\",\"properties\":{\"handle\":{\"type\":\"string\"},\"appName\":{\"type\":\"string\"},\"typeCodes\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"values\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}}},\"required\":[\"handle\",\"appName\",\"typeCodes\",\"values\"]}")]
	private void HJyCsVPyyZK(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["handle"].ToString();
				string text2 = jobject_0["appName"].ToString();
				JArray jArray = (JArray)jobject_0["typeCodes"];
				short[] array = new short[jArray.Count];
				for (int i = 0; i < jArray.Count; i++)
				{
					array[i] = jArray[i].Value<short>();
				}
				JArray jArray2 = (JArray)jobject_0["values"];
				object[] array2 = new object[jArray2.Count];
				for (int j = 0; j < jArray2.Count; j++)
				{
					array2[j] = jArray2[j].ToString();
				}
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.HandleToObject(text);
				try
				{
					val.RegisteredApplications.Add(text2);
				}
				catch
				{
				}
				val2.SetXData(array, array2);
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_sysvar", "Lay gia tri bien he thong (System Variable) cua AutoCAD.", "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"}},\"required\":[\"name\"]}")]
	private void DLjCsnhQsNq(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["name"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				object variable = val.GetVariable(text);
				mcpToolResult_0.Data["value"] = JToken.FromObject(variable);
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_set_sysvar", "Thiet lap gia tri bien he thong (System Variable) cua AutoCAD.", "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"},\"value\":{\"type\":\"object\"}},\"required\":[\"name\",\"value\"]}")]
	private void tL7CssNvWkX(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["name"].ToString();
				JToken jToken = jobject_0["value"];
				object obj = jToken.ToObject<object>();
				if (jToken.Type != JTokenType.Float)
				{
					if (jToken.Type == JTokenType.Integer)
					{
						obj = jToken.Value<int>();
					}
				}
				else
				{
					obj = jToken.Value<double>();
				}
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				val.SetVariable(text, obj);
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_layouts", "Lay danh sach tat ca cac Layout trong ban ve.", "{\"type\":\"object\",\"properties\":{}}")]
	private void Lg9CsHXeB6g(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.Layouts;
				JArray jArray = new JArray();
				foreach (dynamic item in val2)
				{
					jArray.Add((string)item.Name);
				}
				mcpToolResult_0.Data["layouts"] = jArray;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_set_active_layout", "Chuyen sang Layout chi dinh.", "{\"type\":\"object\",\"properties\":{\"layoutName\":{\"type\":\"string\"}},\"required\":[\"layoutName\"]}")]
	private void qanCsU34SOn(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["layoutName"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.Layouts.Item(text);
				val.ActiveLayout = val2;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_get_xrefs", "Lay danh sach cac file lien ket ngoai (XRefs) trong ban ve AutoCAD.", "{\"type\":\"object\",\"properties\":{}}")]
	private void kXHCsLtEMY3(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				dynamic val2 = val.Blocks;
				JArray jArray = new JArray();
				foreach (dynamic item2 in val2)
				{
					if (item2.IsXRef)
					{
						JObject jObject = new JObject();
						jObject["name"] = (string)item2.Name;
						jObject["path"] = (string)item2.Path;
						jObject["isUnloaded"] = (bool)item2.IsUnloaded;
						JObject item = jObject;
						jArray.Add(item);
					}
				}
				mcpToolResult_0.Data["xrefs"] = jArray;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_export_pdf", "In ban ve hoac layout hien tai ra file PDF.", "{\"type\":\"object\",\"properties\":{\"pdfPath\":{\"type\":\"string\",\"description\":\"Duong dan file pdf muon luu\"}},\"required\":[\"pdfPath\"]}")]
	private void Nw7CsCsa9We(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["pdfPath"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				string text2 = "-plot\ny\n\nDWG To PDF.pc3\nISO_full_bleed_A3_(297.00_x_420.00_MM)\nm\nl\nn\nd\nf\nfit\n0,0\ny\nmonochrome.ctb\ny\nn\nn\nn\n" + text + "\ny\ny\n";
				val.SendCommand(text2);
				mcpToolResult_0.Data["pdfPath"] = text;
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	[McpToolAttribute("autocad_send_command", "Gui chuoi lenh truc tiep den cua so lenh AutoCAD (SendCommand).", "{\"type\":\"object\",\"properties\":{\"commandString\":{\"type\":\"string\"}},\"required\":[\"commandString\"]}")]
	private void I82CsilsQAR(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		using ColumnAutoCadConnector columnAutoCadConnector = new ColumnAutoCadConnector();
		if (columnAutoCadConnector.Connect(out var errorMsg))
		{
			try
			{
				string text = jobject_0["commandString"].ToString();
				dynamic val = columnAutoCadConnector.ourCVpkUHCT();
				if (!text.EndsWith("\n") && !text.EndsWith(" "))
				{
					text += "\n";
				}
				val.SendCommand(text);
				mcpToolResult_0.Success = true;
				return;
			}
			catch (Exception ex)
			{
				mcpToolResult_0.Success = false;
				mcpToolResult_0.Error = ex.Message;
				return;
			}
		}
		mcpToolResult_0.Success = false;
		mcpToolResult_0.Error = errorMsg;
	}

	private void EnsureLayerExists(dynamic activeDoc, string layerName)
	{
		try
		{
			dynamic val = activeDoc.Layers;
			bool flag = false;
			foreach (dynamic item in val)
			{
				if (((string)item.Name).Equals(layerName, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				val.Add(layerName);
			}
		}
		catch
		{
		}
	}

	internal static bool jeST6vwgJbvOdNLftQEi()
	{
		return Lpcpk4wgRTRs3U7S5PE1 == null;
	}
}
