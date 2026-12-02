namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtLevel
{
	private static object iMVgUb6kihP99KNSMSfL;

	public int Id { get; set; }

	public int RevitId { get; set; }

	public string Name { get; set; } = string.Empty;

	public double Elevation { get; set; }

	public double DisplayElevation { get; set; }

	public int StoryIndex { get; set; }

	public string DisplayName
	{
		get
		{
			if (StoryIndex != -1)
			{
				return $"{Name} ({DisplayElevation:+0.00;-0.00;0.00}m)";
			}
			return "Tất cả các tầng";
		}
	}

	internal static bool ryYxBe6ke1s2VdMLYgcH()
	{
		return iMVgUb6kihP99KNSMSfL == null;
	}
}
