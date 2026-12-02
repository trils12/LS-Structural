using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal static class BomCsvExporter
{
	internal static object sfHD0uQa5Ii7syVxZpah;

	public static void Export(string filePath, WarehouseBom bom)
	{
		if (!string.IsNullOrWhiteSpace(filePath))
		{
			if (bom == null)
			{
				throw new ArgumentNullException("bom");
			}
			File.WriteAllText(filePath, INRMqo5sYsW(bom), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			return;
		}
		throw new ArgumentException("Duong dan export khong duoc rong.", "filePath");
	}

	public static string INRMqo5sYsW(WarehouseBom warehouseBom_0)
	{
		if (warehouseBom_0 == null)
		{
			throw new ArgumentNullException("bom");
		}
		StringBuilder stringBuilder = new StringBuilder();
		Row(stringBuilder, "MEMBER BOM");
		Row(stringBuilder, "System", "Mark", "Profile", "CutLengthMm", "Quantity", "NetWeightKg", "WasteWeightKg", "GrossWeightKg", "PaintAreaM2");
		foreach (MemberBomItem member in warehouseBom_0.Members)
		{
			Row(stringBuilder, member.System, member.Mark, member.Profile, Number(member.CutLengthMm), member.Quantity.ToString(CultureInfo.InvariantCulture), Number(member.NetWeightKg), Number(member.WasteWeightKg), Number(member.GrossWeightKg), Number(member.PaintAreaM2));
		}
		Row(stringBuilder);
		Row(stringBuilder, "CONNECTION BOM");
		Row(stringBuilder, "ConnectionType", "ItemType", "Specification", "Quantity", "NetWeightKg", "WasteWeightKg", "WeldLengthMm");
		foreach (ConnectionBomItem connection in warehouseBom_0.Connections)
		{
			Row(stringBuilder, connection.ConnectionType, connection.ItemType, connection.Specification, connection.Quantity.ToString(CultureInfo.InvariantCulture), Number(connection.NetWeightKg), Number(connection.WasteWeightKg), Number(connection.WeldLengthMm));
		}
		Row(stringBuilder);
		Row(stringBuilder, "SYSTEM SUMMARY");
		Row(stringBuilder, "System", "ItemCount", "NetWeightKg", "WasteWeightKg", "PaintAreaM2");
		foreach (BomSystemSummary summary in warehouseBom_0.Summaries)
		{
			Row(stringBuilder, summary.System, summary.ItemCount.ToString(CultureInfo.InvariantCulture), Number(summary.NetWeightKg), Number(summary.WasteWeightKg), Number(summary.PaintAreaM2));
		}
		Row(stringBuilder, "TOTAL", string.Empty, Number(warehouseBom_0.TotalNetWeightKg), Number(warehouseBom_0.TotalWasteWeightKg), Number(warehouseBom_0.TotalPaintAreaM2));
		return stringBuilder.ToString();
	}

	private static string Number(double value)
	{
		return value.ToString("0.###", CultureInfo.InvariantCulture);
	}

	private static void Row(StringBuilder text, params string[] values)
	{
		text.AppendLine(string.Join(",", (values ?? Array.Empty<string>()).Select(Escape)));
	}

	private static string Escape(string value)
	{
		string text = value ?? string.Empty;
		if (text.IndexOfAny(new char[4] { ',', '"', '\r', '\n' }) < 0)
		{
			return text;
		}
		return "\"" + text.Replace("\"", "\"\"") + "\"";
	}

	internal static bool WUPDDOQaushCNcXgksMD()
	{
		return sfHD0uQa5Ii7syVxZpah == null;
	}
}
