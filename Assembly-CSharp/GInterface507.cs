using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02002106 RID: 8454
public interface GInterface507
{
	// Token: 0x14000461 RID: 1121
	// (add) Token: 0x06010877 RID: 67703
	// (remove) Token: 0x06010878 RID: 67704
	event GInterface507.GDelegate89 OnColliderDetectedEvent;

	// Token: 0x06010879 RID: 67705
	IEnumerator StartPropagation(Vector3 epicenter);

	// Token: 0x17002BA6 RID: 11174
	// (get) Token: 0x0601087A RID: 67706
	IEnumerable<GStruct455> RandomInnerGrid { get; }

	// Token: 0x0200387F RID: 14463
	// (Invoke) Token: 0x0601582E RID: 88110
	public delegate bool GDelegate89(Collider collider, GStruct455 unit);
}
