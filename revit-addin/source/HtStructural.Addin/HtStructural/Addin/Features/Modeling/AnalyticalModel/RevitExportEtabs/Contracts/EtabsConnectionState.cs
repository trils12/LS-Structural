namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public enum EtabsConnectionState
{
	Disconnected,
	Scanning,
	Connecting,
	Connected,
	Busy,
	ConnectionLost,
	Reconnecting,
	Faulted
}
