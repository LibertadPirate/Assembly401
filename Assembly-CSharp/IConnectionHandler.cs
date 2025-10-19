using System;
using System.Collections.Generic;

// Token: 0x020014AC RID: 5292
public interface IConnectionHandler
{
	// Token: 0x17001959 RID: 6489
	// (get) Token: 0x0600A9BA RID: 43450
	ENotificationTransportType TransportType { get; }

	// Token: 0x1700195A RID: 6490
	// (get) Token: 0x0600A9BB RID: 43451
	IReadOnlyDictionary<string, string> UriParams { get; }

	// Token: 0x1700195B RID: 6491
	// (get) Token: 0x0600A9BC RID: 43452
	IReadOnlyDictionary<string, string> RequestHeaders { get; }

	// Token: 0x0600A9BD RID: 43453
	void SetUri(string uri);

	// Token: 0x0600A9BE RID: 43454
	void SetUriParam(string key, string value);

	// Token: 0x0600A9BF RID: 43455
	void SetRequestHeader(string key, string value);

	// Token: 0x0600A9C0 RID: 43456
	void Open(Action<long, byte[]> onMessage, Action<long, string> onError);

	// Token: 0x0600A9C1 RID: 43457
	void Close();

	// Token: 0x1700195C RID: 6492
	// (get) Token: 0x0600A9C2 RID: 43458
	bool Closed { get; }
}
