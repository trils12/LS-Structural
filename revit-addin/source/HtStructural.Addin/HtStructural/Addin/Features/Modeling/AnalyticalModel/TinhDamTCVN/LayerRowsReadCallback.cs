using System.Data;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public delegate T LayerRowsReadCallback<T>(IDbConnection conn, IDbTransaction tx, string groupGuid, string layer);
