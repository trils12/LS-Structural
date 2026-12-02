using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class ElementClickedEventArgs : EventArgs
{
	[CompilerGenerated]
	private readonly DraftEntityId ULkl42R0DgR;

	[CompilerGenerated]
	private readonly bool DDxl4fnYDc1;

	private static object fZAHTTQ0gSc2jLKrnot1;

	public DraftEntityId ElementId
	{
		[CompilerGenerated]
		get
		{
			return ULkl42R0DgR;
		}
	}

	public bool IsExtended
	{
		[CompilerGenerated]
		get
		{
			return DDxl4fnYDc1;
		}
	}

	public ElementClickedEventArgs(DraftEntityId draftEntityId_1, bool bool_1)
	{
		ULkl42R0DgR = draftEntityId_1;
		DDxl4fnYDc1 = bool_1;
	}

	internal static bool sXSR4YQ0aeGhbeJXPwoV()
	{
		return fZAHTTQ0gSc2jLKrnot1 == null;
	}
}
