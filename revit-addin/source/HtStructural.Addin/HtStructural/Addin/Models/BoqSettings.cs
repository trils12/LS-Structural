using System;
using System.IO;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Models;

public class BoqSettings
{
	internal static object FglJVwh4FW3vCpXsxyp5;

	public string MaCongTacParameter { get; set; } = "Ma_Cong_Tac";

	public string TenCongTacParameter { get; set; } = "Ten_Cong_Tac";

	public string HangMucParameter { get; set; } = "Hang_Muc";

	public string MarkParameter { get; set; } = "Mark";

	public string WidthParameter { get; set; } = "b";

	public string HeightParameter { get; set; } = "h";

	private static string SettingsFilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "BoqReportSettings.json");

	public static BoqSettings Load()
	{
		try
		{
			if (File.Exists(SettingsFilePath))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<BoqSettings>(File.ReadAllText(SettingsFilePath)) ?? new BoqSettings();
			}
		}
		catch
		{
		}
		return new BoqSettings();
	}

	public void Save()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(SettingsFilePath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(this);
			File.WriteAllText(SettingsFilePath, contents);
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), ex);
		}
	}

	public void ResetToDefault()
	{
		MaCongTacParameter = "Ma_Cong_Tac";
		TenCongTacParameter = "Ten_Cong_Tac";
		HangMucParameter = "Hang_Muc";
		MarkParameter = "Mark";
		WidthParameter = "b";
		HeightParameter = "h";
	}

	internal static bool GbPFL6h4Yfa23ap9wN2Z()
	{
		return FglJVwh4FW3vCpXsxyp5 == null;
	}
}
