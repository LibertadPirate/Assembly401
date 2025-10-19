using System;
using UnityEngine;

// Token: 0x020005E7 RID: 1511
public interface IPhysicsTrigger
{
	// Token: 0x06003130 RID: 12592
	void OnTriggerEnter(Collider collider);

	// Token: 0x06003131 RID: 12593
	void OnTriggerExit(Collider collider);

	// Token: 0x1700082C RID: 2092
	// (get) Token: 0x06003132 RID: 12594
	// (set) Token: 0x06003133 RID: 12595
	bool enabled { get; set; }

	// Token: 0x1700082D RID: 2093
	// (get) Token: 0x06003134 RID: 12596
	string Description { get; }
}
