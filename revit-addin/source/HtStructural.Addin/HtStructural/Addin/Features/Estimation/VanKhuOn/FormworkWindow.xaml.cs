using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Estimation.VanKhuOn;

public partial class FormworkWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private readonly UIApplication krMGoIwXlP;

	private readonly FormworkHandler tmWGk89iZ2;

	private readonly ExternalEvent S9xGAKPSKe;

	private readonly FormworkViewModel NNnGFRpD3l;

	private bool CvBGYhBVko;

	private static object bgKn5Whue7eVrO6AiijJ;

	public FormworkWindow(UIApplication uiapplication_1, FormworkHandler formworkHandler_1, ExternalEvent externalEvent_1)
	{
		krMGoIwXlP = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		tmWGk89iZ2 = formworkHandler_1 ?? throw new ArgumentNullException("handler");
		S9xGAKPSKe = externalEvent_1 ?? throw new ArgumentNullException("externalEvent");
		InitializeComponent();
		NNnGFRpD3l = new FormworkViewModel(krMGoIwXlP, tmWGk89iZ2, S9xGAKPSKe);
		DataContext = NNnGFRpD3l;
		Closed += oGiG48y45b;
	}

	private void X7IGEcNXH8(object sender, MouseButtonEventArgs e)
	{
		if (sender is DataGrid { SelectedItem: FormworkResult selectedItem })
		{
			NNnGFRpD3l.SelectElementInRevitCommand?.Execute(selectedItem);
		}
	}

	private void oGiG48y45b(object sender, EventArgs e)
	{
		if (S9xGAKPSKe != null)
		{
			try
			{
				S9xGAKPSKe.Dispose();
			}
			catch (Exception)
			{
			}
		}
	}


	internal static bool U6TpmFhulHPrLpmE5tnh()
	{
		return bgKn5Whue7eVrO6AiijJ == null;
	}
}
