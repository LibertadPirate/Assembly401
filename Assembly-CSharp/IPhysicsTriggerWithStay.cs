using System;
using UnityEngine;

// Token: 0x020005E8 RID: 1512
public interface IPhysicsTriggerWithStay : IPhysicsTrigger
{
	// Token: 0x06003135 RID: 12597
	void OnTriggerStay(Collider enteredCollider, Collider triggerCollider);
}
