using System.IO;
using System.Text;
using HtStructural.Addin.Features.Modeling.HtTank.Core;
using HtStructural.Addin.Features.Modeling.HtTank.Services;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.HtTank;

public static class TankFileStorage
{
	public const string Extension = ".httank";

	internal static object xmtaFoQcN7TUNJPl0krU;

	public static void Save(string path, TankModel model, TankRebarConfig rebar)
	{
		string contents = JsonConvert.SerializeObject(new TankFileData
		{
			Model = model,
			Rebar = rebar
		}, Formatting.Indented);
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	public static TankFileData Load(string path)
	{
		TankFileData tankFileData = JsonConvert.DeserializeObject<TankFileData>(File.ReadAllText(path, Encoding.UTF8));
		if (tankFileData == null || tankFileData.Model == null)
		{
			throw new InvalidDataException("File .httank khong hop le.");
		}
		if (tankFileData.Rebar == null)
		{
			tankFileData.Rebar = TankPresetLibrary.lnveScPxvPu(tankFileData.Model.Code);
		}
		if (tankFileData.Model.CompartmentRatios == null || tankFileData.Model.CompartmentRatios.Length == 0)
		{
			tankFileData.Model.CompartmentRatios = new double[1] { 1.0 };
		}
		return tankFileData;
	}

	internal static bool Otl4NvQcccpuymF9qZVu()
	{
		return xmtaFoQcN7TUNJPl0krU == null;
	}
}
