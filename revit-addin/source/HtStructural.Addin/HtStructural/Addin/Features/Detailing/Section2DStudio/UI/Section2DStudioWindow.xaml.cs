using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.Features.Detailing.Section2DStudio.Models;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.UI;

public partial class Section2DStudioWindow : BaseWindow, IComponentConnector
{
	private readonly Section2DStudioViewModel gCVCJJgumOv;

	private bool KpZCJD6fVYw;

	internal static object XKLl2awEkDLTUenC2hsj;

	protected override bool UseNonLayeredCustomChrome => true;

	public Section2DStudioWindow(Section2DStudioViewModel section2DStudioViewModel_1)
	{
		InitializeComponent();
		gCVCJJgumOv = section2DStudioViewModel_1;
		DataContext = gCVCJJgumOv;
		gCVCJJgumOv.CloseAction = Close;
		gCVCJJgumOv.SetWindowVisibilityAction = (bool bool_2) =>
		{
			if (bool_2)
			{
				Show();
				Activate();
			}
			else
			{
				Hide();
			}
		};
		gCVCJJgumOv.SceneChanged += PfoCJjxRQQB;
		PreviewCanvas.StirrupBarsPicked += MGsCJNkUlMl;
		PreviewCanvas.RightClickRemoveStirrupAtWorld += Cw0CJcqii1K;
		Loaded += k6JCJx0fQv4;
		Closed += mB6CJmxZUJj;
	}

	private void k6JCJx0fQv4(object sender, RoutedEventArgs e)
	{
		if (gCVCJJgumOv != null)
		{
			PreviewCanvas.Scene = gCVCJJgumOv.CurrentScene;
			PreviewCanvas.rDDCZLDrnhM();
		}
	}

	private void mB6CJmxZUJj(object sender, EventArgs e)
	{
		if (gCVCJJgumOv != null)
		{
			gCVCJJgumOv.SceneChanged -= PfoCJjxRQQB;
		}
		if (PreviewCanvas != null)
		{
			PreviewCanvas.StirrupBarsPicked -= MGsCJNkUlMl;
			PreviewCanvas.RightClickRemoveStirrupAtWorld -= Cw0CJcqii1K;
		}
	}

	private void PfoCJjxRQQB()
	{
		if (PreviewCanvas != null && gCVCJJgumOv != null)
		{
			PreviewCanvas.Scene = gCVCJJgumOv.CurrentScene;
		}
	}

	private void MGsCJNkUlMl(Section2DBarPoint section2DBarPoint_0, Section2DBarPoint section2DBarPoint_1, StirrupPickToolMode stirrupPickToolMode_0)
	{
		gCVCJJgumOv?.LLbCPW9ysbS(section2DBarPoint_0, section2DBarPoint_1, stirrupPickToolMode_0);
	}

	private void Cw0CJcqii1K(Point point_0)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		gCVCJJgumOv?.nxLCP8DvrTH(point_0);
	}

	private void pv5CJTFb84m(object sender, RoutedEventArgs e)
	{
		if (PreviewCanvas != null)
		{
			PreviewCanvas.PickToolMode = ((PreviewCanvas.PickToolMode != StirrupPickToolMode.AddBoxTie) ? StirrupPickToolMode.AddBoxTie : StirrupPickToolMode.None);
			if (gCVCJJgumOv != null)
			{
				gCVCJJgumOv.StatusMessage = ((PreviewCanvas.PickToolMode != StirrupPickToolMode.AddBoxTie) ? "Đã tắt chế độ Pick Đai Kín." : "Chế độ [+ Đai Kín]: Hãy click chọn thanh thép chủ thứ 1 rồi click thanh thứ 2 trên Canvas (Click phải để hủy/xóa).");
			}
		}
	}

	private void LEOCJ3BkV95(object sender, RoutedEventArgs e)
	{
		if (PreviewCanvas != null)
		{
			PreviewCanvas.PickToolMode = ((PreviewCanvas.PickToolMode != StirrupPickToolMode.AddCTie) ? StirrupPickToolMode.AddCTie : StirrupPickToolMode.None);
			if (gCVCJJgumOv != null)
			{
				gCVCJJgumOv.StatusMessage = ((PreviewCanvas.PickToolMode != StirrupPickToolMode.AddCTie) ? "Đã tắt chế độ Pick Đai C." : "Chế độ [+ Đai C]: Hãy click chọn thanh thép chủ trên Canvas để móc Đai C (Click phải để hủy/xóa).");
			}
		}
	}

	private void BgCCJZAcXvd(object sender, RoutedEventArgs e)
	{
		if (PreviewCanvas != null)
		{
			PreviewCanvas.PickToolMode = StirrupPickToolMode.None;
		}
		gCVCJJgumOv?.u18CP52JIj9();
	}

	private void IJ9CJP7biB3(object sender, RoutedEventArgs e)
	{
		PreviewCanvas?.rDDCZLDrnhM();
	}


	[CompilerGenerated]
	private void BidCJR4Ywq3(bool bool_2)
	{
		if (bool_2)
		{
			Show();
			Activate();
		}
		else
		{
			Hide();
		}
	}

	internal static bool zxixmMwEAdXvlgeritZM()
	{
		return XKLl2awEkDLTUenC2hsj == null;
	}
}
