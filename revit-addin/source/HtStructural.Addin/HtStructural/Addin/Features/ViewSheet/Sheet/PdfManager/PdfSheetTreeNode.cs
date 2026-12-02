using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.PdfManager;

public class PdfSheetTreeNode : INotifyPropertyChanged
{
	private string CPmLivO9vQ9 = string.Empty;

	private string jNVLiBuscTm = string.Empty;

	private bool? s9ELiG3MBPB = false;

	private PdfSheetTreeNode mx4Liha8kS9;

	private ObservableCollection<PdfSheetTreeNode> m7JLiwhvKqA = new ObservableCollection<PdfSheetTreeNode>();

	[CompilerGenerated]
	private static bool XycLiQgBlVC;

	[CompilerGenerated]
	private static EventHandler KeoLi6fLH6j;

	[CompilerGenerated]
	private bool qKVLirL6tx6;

	[CompilerGenerated]
	private ElementId SUoLiXLEkak;

	[CompilerGenerated]
	private EventHandler W2wLi0a4J6m;

	private static object JqcnMyw0ZSt9JPOZJM73;

	public static bool IsBatchUpdating
	{
		[CompilerGenerated]
		get
		{
			return XycLiQgBlVC;
		}
		[CompilerGenerated]
		set
		{
			XycLiQgBlVC = value;
		}
	}

	public string Name
	{
		get
		{
			return CPmLivO9vQ9;
		}
		set
		{
			CPmLivO9vQ9 = value;
			lgfLiRG98en("Name");
		}
	}

	public string Number
	{
		get
		{
			return jNVLiBuscTm;
		}
		set
		{
			jNVLiBuscTm = value;
			lgfLiRG98en("Number");
		}
	}

	public bool? IsChecked
	{
		get
		{
			return s9ELiG3MBPB;
		}
		set
		{
			tmYLiDTyu8S(value, bool_2: true, bool_3: true);
		}
	}

	public bool IsSheet
	{
		[CompilerGenerated]
		get
		{
			return qKVLirL6tx6;
		}
		[CompilerGenerated]
		set
		{
			qKVLirL6tx6 = value;
		}
	}

	public ElementId SheetId
	{
		[CompilerGenerated]
		get
		{
			return SUoLiXLEkak;
		}
		[CompilerGenerated]
		set
		{
			SUoLiXLEkak = value;
		}
	}

	public PdfSheetTreeNode Parent
	{
		get
		{
			return mx4Liha8kS9;
		}
		set
		{
			mx4Liha8kS9 = value;
		}
	}

	public ObservableCollection<PdfSheetTreeNode> Children
	{
		get
		{
			return m7JLiwhvKqA;
		}
		set
		{
			m7JLiwhvKqA = value;
		}
	}

	public static event EventHandler BatchUpdateCompleted
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = KeoLi6fLH6j;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref KeoLi6fLH6j, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = KeoLi6fLH6j;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref KeoLi6fLH6j, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler CheckedChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = W2wLi0a4J6m;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref W2wLi0a4J6m, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = W2wLi0a4J6m;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref W2wLi0a4J6m, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void lgfLiRG98en(string string_2)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_2));
	}

	public void TMMLiJL7BwG(bool? nullable_1)
	{
		s9ELiG3MBPB = nullable_1;
		lgfLiRG98en("IsChecked");
	}

	private void tmYLiDTyu8S(bool? nullable_1, bool bool_2, bool bool_3)
	{
		if (nullable_1 == s9ELiG3MBPB)
		{
			return;
		}
		bool flag = false;
		if (bool_2 && Children.Count > 0 && !XycLiQgBlVC)
		{
			IsBatchUpdating = true;
			flag = true;
		}
		try
		{
			s9ELiG3MBPB = nullable_1;
			lgfLiRG98en("IsChecked");
			W2wLi0a4J6m?.Invoke(this, EventArgs.Empty);
			if (bool_2 && s9ELiG3MBPB.HasValue)
			{
				foreach (PdfSheetTreeNode child in Children)
				{
					child.tmYLiDTyu8S(s9ELiG3MBPB.Value, bool_2: true, bool_3: false);
				}
			}
			if (bool_3 && Parent != null)
			{
				Parent.NDwLibTyE6a();
			}
		}
		finally
		{
			if (flag)
			{
				IsBatchUpdating = false;
				KeoLi6fLH6j?.Invoke(null, EventArgs.Empty);
			}
		}
	}

	public void NDwLibTyE6a()
	{
		if (Children.Count == 0)
		{
			return;
		}
		bool flag = true;
		bool flag2 = true;
		foreach (PdfSheetTreeNode child in Children)
		{
			if (child.IsChecked == true)
			{
				flag2 = false;
			}
			else if (child.IsChecked != false)
			{
				flag = false;
				flag2 = false;
			}
			else
			{
				flag = false;
			}
		}
		if (flag)
		{
			tmYLiDTyu8S(true, bool_2: false, bool_3: true);
		}
		else if (flag2)
		{
			tmYLiDTyu8S(false, bool_2: false, bool_3: true);
		}
		else
		{
			tmYLiDTyu8S(null, bool_2: false, bool_3: true);
		}
	}

	internal static bool UsxRp9w0PKgseDG5f7Ir()
	{
		return JqcnMyw0ZSt9JPOZJM73 == null;
	}
}
