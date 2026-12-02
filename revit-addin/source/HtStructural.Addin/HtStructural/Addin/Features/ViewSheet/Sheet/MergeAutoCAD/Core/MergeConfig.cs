using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.MergeAutoCAD.Core;

[Serializable]
[DataContract]
public class MergeConfig
{
	internal static MergeConfig wBH1Emw0aAjmqv0YrPmQ;

	[DataMember]
	public List<string> SourceFiles { get; set; } = new List<string>();

	[DataMember]
	public string OutputPath { get; set; }

	[DataMember]
	public bool PrefixWithIndex { get; set; } = true;

	[DataMember]
	public int MergeMode { get; set; }

	[DataMember]
	public int ColumnsPerRow { get; set; } = 5;

	[DataMember]
	public double GapX { get; set; } = 100.0;

	[DataMember]
	public double GapY { get; set; } = 100.0;

	[DataMember]
	public List<string> LayoutNames { get; set; } = new List<string>();

	public static string ConfigPath => Path.Combine(Path.GetTempPath(), "dwg_merge_config.json");

	public static string LogPath => Path.Combine(Path.GetTempPath(), "dwg_merge_log.txt");

	public static string BlankDwgPath => Path.Combine(Path.GetTempPath(), "_blank_merge.dwg");

	public static string FlatFolder => Path.Combine(Path.GetTempPath(), "_dwg_flat");

	public static string ScriptPath => Path.Combine(Path.GetTempPath(), "_merge_script.scr");

	public void Save()
	{
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(MergeConfig));
		using MemoryStream memoryStream = new MemoryStream();
		dataContractJsonSerializer.WriteObject(memoryStream, this);
		File.WriteAllBytes(ConfigPath, memoryStream.ToArray());
	}

	public static MergeConfig Load()
	{
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(MergeConfig));
		using FileStream stream = File.OpenRead(ConfigPath);
		return (MergeConfig)dataContractJsonSerializer.ReadObject(stream);
	}

	internal static bool PHVa8mw0KoHZXxFxTlRk()
	{
		return wBH1Emw0aAjmqv0YrPmQ == null;
	}
}
