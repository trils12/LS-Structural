using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class WindStoryItem : INotifyPropertyChanged
{
	private string L5XNP8SjF0f;

	private double rVcNP52SDGG;

	private double Jy1NPueDO4K;

	private double AJhNP1UAvPQ;

	private double QnjNP7ll1nM;

	private double b9CNPOQdDpl;

	private double HgKNPqasolk;

	private bool mouNPgZsJmX = true;

	private static object hDE6wF6EaYbS55uNyQmx;

	public string StoryName
	{
		get
		{
			return L5XNP8SjF0f;
		}
		set
		{
			L5XNP8SjF0f = value;
			OyrNPWkUjbg("StoryName");
		}
	}

	public double Elevation
	{
		get
		{
			return rVcNP52SDGG;
		}
		set
		{
			rVcNP52SDGG = value;
			OyrNPWkUjbg("Elevation");
		}
	}

	public double StoryHeight
	{
		get
		{
			return Jy1NPueDO4K;
		}
		set
		{
			Jy1NPueDO4K = value;
			OyrNPWkUjbg("StoryHeight");
		}
	}

	public double Bx
	{
		get
		{
			return AJhNP1UAvPQ;
		}
		set
		{
			AJhNP1UAvPQ = value;
			OyrNPWkUjbg("Bx");
		}
	}

	public double By
	{
		get
		{
			return QnjNP7ll1nM;
		}
		set
		{
			QnjNP7ll1nM = value;
			OyrNPWkUjbg("By");
		}
	}

	public double CenterX
	{
		get
		{
			return b9CNPOQdDpl;
		}
		set
		{
			b9CNPOQdDpl = value;
			OyrNPWkUjbg("CenterX");
		}
	}

	public double CenterY
	{
		get
		{
			return HgKNPqasolk;
		}
		set
		{
			HgKNPqasolk = value;
			OyrNPWkUjbg("CenterY");
		}
	}

	public bool IsIncluded
	{
		get
		{
			return mouNPgZsJmX;
		}
		set
		{
			mouNPgZsJmX = value;
			OyrNPWkUjbg("IsIncluded");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OyrNPWkUjbg(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool BehXPW6EKgqMFW4qWdwE()
	{
		return hDE6wF6EaYbS55uNyQmx == null;
	}
}
