using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class SlabPanel3D
{
	private static object V4YcAU6wltvnkgAkPDKm;

	public string Id { get; set; } = Guid.NewGuid().ToString();

	public string Name { get; set; }

	public List<Point3DData> BoundaryPoints { get; set; } = new List<Point3DData>();

	public double Thickness { get; set; }

	public string Material { get; set; } = "B25";

	public string OccupancyPreset { get; set; } = "Sàn Văn phòng";

	public double DeadLoadSdl { get; set; }

	public double DeadLoad
	{
		get
		{
			return DeadLoadSdl;
		}
		set
		{
			DeadLoadSdl = value;
		}
	}

	public double LiveLoad { get; set; }

	public string StoryName { get; set; }

	public bool IsRigidDiaphragm { get; set; } = true;

	public bool IsSelected { get; set; }

	internal static bool fxW2PT6wM1jTg8VmSilG()
	{
		return V4YcAU6wltvnkgAkPDKm == null;
	}
}
