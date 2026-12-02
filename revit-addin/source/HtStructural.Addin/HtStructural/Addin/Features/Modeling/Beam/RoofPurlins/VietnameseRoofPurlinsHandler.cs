using System.Collections.Generic;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.Beam.RoofPurlins;

public class VietnameseRoofPurlinsHandler : IExternalEventHandler
{
	private readonly VietnameseRoofPurlinsWindow wqmnCnZIdTW;

	private List<VietnameseRoofPurlinsWindow.wIqjR5TYU5CnTWMlBQiC> bDxnCsuiA7g;

	private double tjPnCHy0ma4;

	private List<VietnameseRoofPurlinsWindow.rn9dqfTFtf6eUpvdonGL> LjLnCUWC8A0;

	private static object OcW0nXhaTalwb0NHqWRB;

	public VietnameseRoofPurlinsHandler(VietnameseRoofPurlinsWindow vietnameseRoofPurlinsWindow_1)
	{
		wqmnCnZIdTW = vietnameseRoofPurlinsWindow_1;
	}

	public void u7enCVyqWd1(List<VietnameseRoofPurlinsWindow.wIqjR5TYU5CnTWMlBQiC> list_2, double double_1, List<VietnameseRoofPurlinsWindow.rn9dqfTFtf6eUpvdonGL> list_3)
	{
		bDxnCsuiA7g = list_2;
		tjPnCHy0ma4 = double_1;
		LjLnCUWC8A0 = list_3;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		wqmnCnZIdTW.GAunLwl2GcQ(bDxnCsuiA7g, tjPnCHy0ma4, LjLnCUWC8A0);
	}

	public string GetName()
	{
		return "Dung Xa Go Mai Viet Nam";
	}

	internal static bool SmtmGfha3yZf90sTBert()
	{
		return OcW0nXhaTalwb0NHqWRB == null;
	}
}
