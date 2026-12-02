using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Windows;

namespace HtStructural.Addin.Features.Annotation.Text;

public class TextSourceCategory : INotifyPropertyChanged
{
	private bool KOLbSfiyrT;

	private readonly Action MmabWcQp4W;

	[CompilerGenerated]
	private readonly string Xwyb84FcaH;

	[CompilerGenerated]
	private readonly Type fDOb5QFdGo;

	[CompilerGenerated]
	private readonly BuiltInCategory? kEGbuSIqqT;

	[CompilerGenerated]
	private readonly Func<Element, string> o6Tb1AKUsS;

	[CompilerGenerated]
	private readonly Action<Element, string> uq9b7A8F1t;

	[CompilerGenerated]
	private readonly Func<Document, SearchScope, UIDocument, IEnumerable<Element>> JLPbOfebyp;

	internal static object vpaIUAh5awyWa6NQ90Pm;

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return Xwyb84FcaH;
		}
	}

	public Type Type
	{
		[CompilerGenerated]
		get
		{
			return fDOb5QFdGo;
		}
	}

	public BuiltInCategory? BuiltInCategory
	{
		[CompilerGenerated]
		get
		{
			return kEGbuSIqqT;
		}
	}

	public Func<Element, string> Getter
	{
		[CompilerGenerated]
		get
		{
			return o6Tb1AKUsS;
		}
	}

	public Action<Element, string> Setter
	{
		[CompilerGenerated]
		get
		{
			return uq9b7A8F1t;
		}
	}

	public Func<Document, SearchScope, UIDocument, IEnumerable<Element>> CustomCollector
	{
		[CompilerGenerated]
		get
		{
			return JLPbOfebyp;
		}
	}

	public bool IsSelected
	{
		get
		{
			return KOLbSfiyrT;
		}
		set
		{
			if (KOLbSfiyrT != value)
			{
				KOLbSfiyrT = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
				MmabWcQp4W?.Invoke();
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public TextSourceCategory(string string_1, Type type_1, Func<Element, string> func_2, Action<Element, string> action_2, Action action_3)
	{
		Xwyb84FcaH = string_1;
		fDOb5QFdGo = type_1;
		o6Tb1AKUsS = func_2;
		uq9b7A8F1t = action_2;
		MmabWcQp4W = action_3;
	}

	public TextSourceCategory(string string_1, Type type_1, Func<Element, string> func_2, Action<Element, string> action_2, Action action_3, Func<Document, SearchScope, UIDocument, IEnumerable<Element>> func_3)
	{
		Xwyb84FcaH = string_1;
		fDOb5QFdGo = type_1;
		o6Tb1AKUsS = func_2;
		uq9b7A8F1t = action_2;
		MmabWcQp4W = action_3;
		JLPbOfebyp = func_3;
	}

	public TextSourceCategory(string string_1, Type type_1, BuiltInCategory builtInCategory_0, Action action_2)
	{
		Xwyb84FcaH = string_1;
		fDOb5QFdGo = type_1;
		kEGbuSIqqT = builtInCategory_0;
		MmabWcQp4W = action_2;
		o6Tb1AKUsS = (Element e) => e.Name;
		uq9b7A8F1t = (Element e, string v) =>
		{
			e.Name = v;
		};
	}

	internal static bool pM6viXh5KAjyFDUndypC()
	{
		return vpaIUAh5awyWa6NQ90Pm == null;
	}
}
