using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongDon;

public class MongDonSelectableFoundation : MongDonObservableObject
{
	[CompilerGenerated]
	private MongDonFoundationItem m0eH7xENwpR;

	private bool phkH7m2xAbC = true;

	internal static object LOQYXEwNfxx7NCWiAqx6;

	public MongDonFoundationItem Item
	{
		[CompilerGenerated]
		get
		{
			return m0eH7xENwpR;
		}
		[CompilerGenerated]
		set
		{
			m0eH7xENwpR = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return phkH7m2xAbC;
		}
		set
		{
			phkH7m2xAbC = value;
			CPmCanLAX3m("IsSelected");
		}
	}

	public string DisplayName
	{
		get
		{
			if (Item != null)
			{
				return $"{Item.Mark} ({Item.Width:N0}x{Item.Length:N0}x{Item.Height:N0})";
			}
			return "";
		}
	}

	internal static bool M4uL5CwNIdAM3wAAUXwt()
	{
		return LOQYXEwNfxx7NCWiAqx6 == null;
	}
}
