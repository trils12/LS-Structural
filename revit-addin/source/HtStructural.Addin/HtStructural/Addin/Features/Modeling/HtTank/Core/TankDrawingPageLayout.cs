using System;
using System.Collections.Generic;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public static class TankDrawingPageLayout
{
	public const double MarginLeft = 25.0;

	public const double MarginRight = 10.0;

	public const double MarginTop = 10.0;

	public const double MarginBottom = 40.0;

	public static List<TankDrawingPage> zw1eyEC9Evy(TankModel tankModel_0, TankRebarConfig tankRebarConfig_0, double double_0 = 420.0, double double_1 = 297.0)
	{
		TankDesignContext rbuCCHeIrTEnuiFUtB3Q_ = new TankDesignContext(tankModel_0, tankRebarConfig_0);
		double[] array = new double[7] { 20.0, 25.0, 30.0, 40.0, 50.0, 75.0, 100.0 };
		List<TankDrawingPage> result = null;
		double[] array2 = array;
		foreach (double double_2 in array2)
		{
			List<TankDrawingPage> list = DjSeyopOGRe(tgpey47e6Ii(rbuCCHeIrTEnuiFUtB3Q_, double_2), double_2, double_0, double_1, out var bool_);
			result = list;
			if (bool_ && list.Count <= 2)
			{
				break;
			}
		}
		return result;
	}

	public static List<SceneViewBlock> tgpey47e6Ii(TankDesignContext tankDesignContext_0, double double_0)
	{
		List<SceneViewBlock> list = new List<SceneViewBlock>();
		Add(list, "Mat bang", TankPlanDrawer.UoNeIErKw2u(tankDesignContext_0, double_0), double_0);
		Add(list, "Mat cat 1-1", TankSectionDrawer.u8ceIYw6dqN(tankDesignContext_0, double_0), double_0);
		Add(list, "Mat cat 2-2", TankSectionDrawer.HDCeIddqem8(tankDesignContext_0, double_0), double_0);
		Add(list, (!tankDesignContext_0.Model.IsPrecast()) ? "MB thep nap" : "MB tam dan", TankRebarPlanDrawer.Gjxeycsu587(tankDesignContext_0, double_0), double_0);
		Add(list, "MB thep day", TankRebarPlanDrawer.gm7eyNw6b2f(tankDesignContext_0, double_0), double_0);
		foreach (TankDrawingView item in TankRebarPlanDrawer.qC3eyZHwttG(tankDesignContext_0))
		{
			Add(list, item.Name, item.Scene, item.Scale);
		}
		Add(list, "Ghi chu", TankRebarTableDrawer.Hxyey6K5wwP(tankDesignContext_0, double_0), double_0);
		Add(list, "Bang thong ke thep", TankRebarTableDrawer.Nf8eyG5qXSU(tankDesignContext_0, double_0), double_0);
		Add(list, "Bang khoi luong", TankRebarTableDrawer.L0JeyQND6Qt(tankDesignContext_0, double_0), double_0);
		return list;
	}

	private static void Add(List<SceneViewBlock> list, string name, DrawingScene scene, double scale)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = SceneComposer.HWWeIPXpxwo(scene);
		if (!bounds.IsEmpty)
		{
			list.Add(new SceneViewBlock
			{
				Name = name,
				Scene = scene,
				Bounds = bounds,
				Scale = Math.Max(1.0, scale)
			});
		}
	}

	private static List<TankDrawingPage> DjSeyopOGRe(List<SceneViewBlock> list_0, double double_0, double double_1, double double_2, out bool bool_0)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		bool_0 = true;
		double num = 29.0;
		double num2 = double_1 - 10.0 - 4.0;
		double num3 = double_2 - 10.0 - 4.0;
		double num4 = 44.0;
		List<TankDrawingPage> list = new List<TankDrawingPage>();
		TankDrawingPage rh0It0eyXuS0hQnVuqo2 = cSMeykvEsjY(list, double_0, double_1, double_2);
		double num5 = num;
		double num6 = num3;
		double num7 = 0.0;
		foreach (SceneViewBlock item in list_0)
		{
			Rect bounds = item.Bounds;
			double num8 = bounds.Width / item.Scale;
			bounds = item.Bounds;
			double num9 = bounds.Height / item.Scale;
			if (!(num8 <= num2 - num) || num9 > num3 - num4)
			{
				bool_0 = false;
			}
			if (num5 + num8 > num2 + 1E-06 && num5 > num + 1E-06)
			{
				num5 = num;
				num6 -= num7 + 8.0;
				num7 = 0.0;
			}
			if (num6 - num9 < num4 - 1E-06 && rh0It0eyXuS0hQnVuqo2.Blocks.Count > 0)
			{
				rh0It0eyXuS0hQnVuqo2 = cSMeykvEsjY(list, double_0, double_1, double_2);
				num5 = num;
				num6 = num3;
				num7 = 0.0;
			}
			double num10 = double_0 / item.Scale;
			double num11 = num5 * double_0;
			bounds = item.Bounds;
			double double_3 = num11 - bounds.X * num10;
			double num12 = (num6 - num9) * double_0;
			bounds = item.Bounds;
			double double_4 = num12 - bounds.Y * num10;
			SceneComposer.VGMeIJXtlca(item.Scene, rh0It0eyXuS0hQnVuqo2.Scene, num10, double_3, double_4);
			rh0It0eyXuS0hQnVuqo2.Blocks.Add(item.Name);
			num5 += num8 + 8.0;
			num7 = Math.Max(num7, num9);
		}
		list.RemoveAll((TankDrawingPage p) => p.Blocks.Count == 0);
		for (int num13 = 0; num13 < list.Count; num13++)
		{
			list[num13].Index = num13 + 1;
			list[num13].Count = list.Count;
			list[num13].Title = string.Join(", ", list[num13].Blocks);
		}
		return list;
	}

	private static TankDrawingPage cSMeykvEsjY(List<TankDrawingPage> list_0, double double_0, double double_1, double double_2)
	{
		TankDrawingPage rh0It0eyXuS0hQnVuqo2 = new TankDrawingPage
		{
			FrameScale = (int)Math.Round(double_0),
			PaperWidthMm = double_1,
			PaperHeightMm = double_2
		};
		list_0.Add(rh0It0eyXuS0hQnVuqo2);
		return rh0It0eyXuS0hQnVuqo2;
	}
}
