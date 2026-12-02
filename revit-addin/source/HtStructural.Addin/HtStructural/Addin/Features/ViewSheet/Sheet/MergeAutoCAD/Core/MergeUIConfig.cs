using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.MergeAutoCAD.Core;

[Serializable]
[DataContract]
public class MergeUIConfig
{
	internal static MergeUIConfig FTpqkRw048C7HHfF4yfh;

	[DataMember]
	public string SourceFolder { get; set; } = "";

	[DataMember]
	public string OutputPath { get; set; } = "";

	[DataMember]
	public bool PrefixWithIndex { get; set; } = true;

	[DataMember]
	public bool OpenFolderWhenDone { get; set; } = true;

	[DataMember]
	public bool DeleteTempFolderWhenDone { get; set; } = true;

	[DataMember]
	public int MergeMode { get; set; }

	[DataMember]
	public int ColumnsPerRow { get; set; } = 5;

	[DataMember]
	public double GapX { get; set; } = 100.0;

	[DataMember]
	public double GapY { get; set; } = 100.0;

	public static string ConfigPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "MergeAutoCAD_UI.json");

	public static MergeUIConfig Load()
	{
		if (File.Exists(ConfigPath))
		{
			try
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(MergeUIConfig));
				using FileStream stream = File.OpenRead(ConfigPath);
				return (MergeUIConfig)dataContractJsonSerializer.ReadObject(stream);
			}
			catch
			{
			}
		}
		return new MergeUIConfig();
	}

	public void Save()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(ConfigPath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(MergeUIConfig));
			using MemoryStream memoryStream = new MemoryStream();
			dataContractJsonSerializer.WriteObject(memoryStream, this);
			File.WriteAllBytes(ConfigPath, memoryStream.ToArray());
		}
		catch
		{
		}
	}

	internal static bool ijFaghw0of1wMo22gRyn()
	{
		return FTpqkRw048C7HHfF4yfh == null;
	}
}
