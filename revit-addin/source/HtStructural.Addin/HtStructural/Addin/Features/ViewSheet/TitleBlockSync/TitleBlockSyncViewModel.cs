using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.ViewSheet.TitleBlockSync;

public class TitleBlockSyncViewModel : INotifyPropertyChanged
{
	private readonly Document WxULCnd1PG2;

	private ObservableCollection<TitleBlockSheetItem> JeLLCsPnWha;

	private TitleBlockSheetItem KXTLCHgSWjM;

	[CompilerGenerated]
	private readonly ICommand GEpLCUuaZil;

	[CompilerGenerated]
	private readonly ICommand p3ELCLtAidf;

	internal static object igmtgRwXYs6UpJOh3r1u;

	public ObservableCollection<TitleBlockSheetItem> TitleBlocks
	{
		get
		{
			return JeLLCsPnWha;
		}
		set
		{
			JeLLCsPnWha = value;
			ycSLCVlRyoa("TitleBlocks");
		}
	}

	public TitleBlockSheetItem SelectedTitleBlock
	{
		get
		{
			return KXTLCHgSWjM;
		}
		set
		{
			KXTLCHgSWjM = value;
			ycSLCVlRyoa("SelectedTitleBlock");
			ycSLCVlRyoa("CanApply");
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return GEpLCUuaZil;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return p3ELCLtAidf;
		}
	}

	public bool CanApply => SelectedTitleBlock != null;

	public event PropertyChangedEventHandler PropertyChanged;

	public TitleBlockSyncViewModel(Document document_1, Action action_0)
	{
		TitleBlockSyncViewModel RxUPZqDwMNU = this;
		WxULCnd1PG2 = document_1;
		TitleBlocks = new ObservableCollection<TitleBlockSheetItem>(TitleBlockSyncService.LJCLLY8PV32(document_1));
		SelectedTitleBlock = TitleBlocks.FirstOrDefault();
		GEpLCUuaZil = new RelayCommand((object _) =>
		{
			if (RxUPZqDwMNU.SelectedTitleBlock != null)
			{
				TitleBlockSyncService.ajNLLdGZ88W(RxUPZqDwMNU.WxULCnd1PG2, RxUPZqDwMNU.SelectedTitleBlock.Id);
				action_0?.Invoke();
			}
		});
		p3ELCLtAidf = new RelayCommand((object _) =>
		{
			action_0?.Invoke();
		});
	}

	protected void ycSLCVlRyoa([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool D7cHnPwXdeLZBZpC1TQ1()
	{
		return igmtgRwXYs6UpJOh3r1u == null;
	}
}
