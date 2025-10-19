using System;
using UnityEngine;

// Token: 0x02000202 RID: 514
public interface GInterface5
{
	// Token: 0x17000316 RID: 790
	// (get) Token: 0x06000BF1 RID: 3057
	Vector3 Position { get; }

	// Token: 0x17000317 RID: 791
	// (get) Token: 0x06000BF2 RID: 3058
	int Id { get; }

	// Token: 0x06000BF3 RID: 3059
	void AddWay(int id, GInterface5 wayTo);

	// Token: 0x06000BF4 RID: 3060
	void ClearConnections();
}
