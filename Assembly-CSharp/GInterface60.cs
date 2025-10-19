using System;
using MultiFlare;

// Token: 0x020009B7 RID: 2487
public interface GInterface60
{
	// Token: 0x17000BE1 RID: 3041
	// (get) Token: 0x0600515E RID: 20830
	int Count { get; }

	// Token: 0x17000BE2 RID: 3042
	// (get) Token: 0x0600515F RID: 20831
	int Capacity { get; }

	// Token: 0x06005160 RID: 20832
	bool Contains(FlareLight light);
}
