using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI.Controls;

public partial class HtFemCanvasViewport : UserControl, IComponentConnector
{
	[CompilerGenerated]
	private readonly HtFemCanvas p0GcbqJfZqo;

	[CompilerGenerated]
	private readonly HTAnalysisHtFemCanvas wAvcbgyi0ae;

	private bool U4DcbaM37b7;

	internal static object kuHw5b6tza8nURTZ9fud;

	public HtFemCanvas Canvas2D
	{
		[CompilerGenerated]
		get
		{
			return p0GcbqJfZqo;
		}
	}

	public HTAnalysisHtFemCanvas Canvas3D
	{
		[CompilerGenerated]
		get
		{
			return wAvcbgyi0ae;
		}
	}

	public HtFemCanvasViewport()
	{
		p0GcbqJfZqo = new HtFemCanvas();
		wAvcbgyi0ae = new HTAnalysisHtFemCanvas();
		InitializeComponent();
		if (Canvas2DHost != null)
		{
			((Decorator)Canvas2DHost).Child = Canvas2D;
			Canvas2D.SetBinding(HtFemCanvas.lN5cRIgPehf, new Binding());
		}
		if (Canvas3DHost != null)
		{
			((Decorator)Canvas3DHost).Child = Canvas3D;
			Canvas3D.SetBinding(HTAnalysisHtFemCanvas.LN5cDvQBvxj, new Binding());
		}
	}

	private void BcDcbO9Zcao(object sender, RoutedEventArgs e)
	{
		Canvas3D?.BUFcJcqCXXq();
	}

	internal static bool EU9cGw6zVrAdaoCJoRr7()
	{
		return kuHw5b6tza8nURTZ9fud == null;
	}
}
