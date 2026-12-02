using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public partial class TinhDamDetachedTableWindow : BaseWindow, IComponentConnector
{
	private readonly TinhDamTCVNViewModel hpmjg0WBOlW;

	private bool QG9jg2FOshA;

	[CompilerGenerated]
	private Action oqdjgfpRN75;

	private bool x1fjgItBrS2;

	internal static object r03Kwu6ujEqYNjO4gfjj;

	public event Action RequestDockBack
	{
		[CompilerGenerated]
		add
		{
			Action action = oqdjgfpRN75;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref oqdjgfpRN75, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = oqdjgfpRN75;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref oqdjgfpRN75, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public TinhDamDetachedTableWindow(TinhDamTCVNViewModel tinhDamTCVNViewModel_1)
	{
		InitializeComponent();
		hpmjg0WBOlW = tinhDamTCVNViewModel_1 ?? throw new ArgumentNullException("viewModel");
		DataContext = hpmjg0WBOlW;
		Closed += FkPjgXxY7So;
	}

	private void iy3jgrWpf1S(object sender, RoutedEventArgs e)
	{
		QG9jg2FOshA = true;
		oqdjgfpRN75?.Invoke();
		Close();
	}

	private void FkPjgXxY7So(object sender, EventArgs e)
	{
		if (!QG9jg2FOshA)
		{
			oqdjgfpRN75?.Invoke();
		}
	}


	internal static bool EQ0oAJ6uNCXQ5u9h3dLD()
	{
		return r03Kwu6ujEqYNjO4gfjj == null;
	}
}
