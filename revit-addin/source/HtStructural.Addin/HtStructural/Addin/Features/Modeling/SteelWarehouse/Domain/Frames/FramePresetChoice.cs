using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

public sealed class FramePresetChoice
{
	[CompilerGenerated]
	private readonly FramePresetType k8uMP3g892G;

	[CompilerGenerated]
	private readonly string aoZMPZbos8f;

	private static object m5mdLCQWfLSHU9lLFjEs;

	internal FramePresetType Value
	{
		[CompilerGenerated]
		get
		{
			return k8uMP3g892G;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return aoZMPZbos8f;
		}
	}

	internal FramePresetChoice(FramePresetType framePresetType_1, string string_1)
	{
		k8uMP3g892G = framePresetType_1;
		aoZMPZbos8f = string_1;
	}

	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool DfaKR8QWI5Ir8rQjtNa9()
	{
		return m5mdLCQWfLSHU9lLFjEs == null;
	}
}
