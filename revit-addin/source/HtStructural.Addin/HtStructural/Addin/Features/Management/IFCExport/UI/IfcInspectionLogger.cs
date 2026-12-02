using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public static class IfcInspectionLogger
{
	internal static object P3KnLYw82hFmuJwohJ4B;

	public static void Save(object snapshot, string path)
	{
		File.WriteAllText(path, JsonConvert.SerializeObject(snapshot, Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	public static void Log(IfcInspectionSnapshot snapshot)
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HT-Structural", "Logs", "IFC");
		Directory.CreateDirectory(text);
		snapshot.LogPath = Path.Combine(text, "Inspector_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".json");
		Save(snapshot, snapshot.LogPath);
		LogHelper.Initialize();
		LogHelper.Log($"[IFC] Host={snapshot.Host}; Links={snapshot.Links.Count}; Revit={snapshot.RevitVersion}; Report={snapshot.LogPath}; Seconds={snapshot.DurationSeconds:F3}");
		LogHelper.fNHndsZyglE();
	}

	internal static bool C0sMBxw8fINcM5FbTYPg()
	{
		return P3KnLYw82hFmuJwohJ4B == null;
	}
}
