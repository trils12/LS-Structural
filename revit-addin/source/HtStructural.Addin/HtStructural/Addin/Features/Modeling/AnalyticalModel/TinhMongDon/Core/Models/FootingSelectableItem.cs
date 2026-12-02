using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

public class FootingSelectableItem : INotifyPropertyChanged
{
	private string lvd9Wv8EbYN;

	private bool dnX9WBnYy8x;

	private static object mRHs5J6VvETVM1xi1RJB;

	public string Name
	{
		get
		{
			return lvd9Wv8EbYN;
		}
		set
		{
			lvd9Wv8EbYN = value;
			rlF9WbC8JAb("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return dnX9WBnYy8x;
		}
		set
		{
			dnX9WBnYy8x = value;
			rlF9WbC8JAb("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void rlF9WbC8JAb([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool i272Nt6VB0mqyURuuEsP()
	{
		return mRHs5J6VvETVM1xi1RJB == null;
	}
}
