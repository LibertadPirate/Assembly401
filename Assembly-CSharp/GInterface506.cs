using System;
using System.Collections;
using UnityEngine;

// Token: 0x02002100 RID: 8448
public interface GInterface506
{
	// Token: 0x1400045C RID: 1116
	// (add) Token: 0x06010838 RID: 67640
	// (remove) Token: 0x06010839 RID: 67641
	event Action OnExplosionCompleatedEvent;

	// Token: 0x0601083A RID: 67642
	IEnumerator Explode(Vector3 epicenter);

	// Token: 0x0601083B RID: 67643
	void Dispose();
}
