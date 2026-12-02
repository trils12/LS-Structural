using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.MergeAutoCAD.UI;

public partial class MergerWindow : BaseWindow, IComponentConnector
{
	private readonly MergerViewModel _vm;

	internal static object vFmGJ1w00lCSCnMnpQnX;

	public MergerWindow()
	{
		InitializeComponent();
		_vm = new MergerViewModel();
		DataContext = _vm;
		_vm.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "LogText")
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					((TextBoxBase)TxtLog).ScrollToEnd();
				}));
			}
		};
	}


	internal static bool SwuK06w02tFrX9kwN4S6()
	{
		return vFmGJ1w00lCSCnMnpQnX == null;
	}
}
