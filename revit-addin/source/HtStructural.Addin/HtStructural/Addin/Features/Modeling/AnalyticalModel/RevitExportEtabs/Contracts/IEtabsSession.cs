using System;
using System.Threading;
using System.Threading.Tasks;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public interface IEtabsSession : IDisposable
{
	bool IsConnected { get; }

	int? ProcessId { get; }

	string ModelPath { get; }

	EtabsConnectionState State { get; }

	EtabsApiCapabilities Capabilities { get; }

	Task<bool> FuDhhYjjx3g(CancellationToken cancellationToken_0 = default(CancellationToken));

	Task VMbhhdqwcxP();
}
