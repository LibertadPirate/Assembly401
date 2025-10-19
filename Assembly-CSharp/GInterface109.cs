using System;
using UnityEngine;

// Token: 0x02000B85 RID: 2949
public interface GInterface109
{
	// Token: 0x06005C63 RID: 23651
	void Init(Transform target);

	// Token: 0x06005C64 RID: 23652
	void Tick();

	// Token: 0x06005C65 RID: 23653
	void LateTick(float dt = 1f);
}
