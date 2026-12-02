using System.IO;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Rebar.Wall.DimTagWall;

public class AutoDimRebarWallSettings
{
	internal static object O44Xp4wF2SpdTTFdbYkt;

	public AutoDimRebarMcnWallSettings McnSettings { get; set; } = new AutoDimRebarMcnWallSettings();

	public AutoDimRebarMcdWallSettings McdSettings { get; set; } = new AutoDimRebarMcdWallSettings();

	public static AutoDimRebarWallSettings Load(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<AutoDimRebarWallSettings>(File.ReadAllText(path)) ?? new AutoDimRebarWallSettings();
			}
		}
		catch
		{
		}
		return new AutoDimRebarWallSettings();
	}

	public void Save(string path)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(path);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(this, Formatting.Indented);
			File.WriteAllText(path, contents);
		}
		catch
		{
		}
	}

	internal static bool Vy56DHwFfoc8TlVlXKSe()
	{
		return O44Xp4wF2SpdTTFdbYkt == null;
	}
}
