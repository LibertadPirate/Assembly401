using System;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x020015AE RID: 5550
public interface ISynchronizableObject
{
	// Token: 0x0600AF64 RID: 44900
	void Init(int objectId, Vector3 position, Vector3 rotation);

	// Token: 0x0600AF65 RID: 44901
	void InitStaticObject();

	// Token: 0x0600AF66 RID: 44902
	void SetSyncObject(SynchronizableObject syncObject);

	// Token: 0x0600AF67 RID: 44903
	void ManualUpdate(float deltaTime);

	// Token: 0x0600AF68 RID: 44904
	void UpdateSyncObjectData(ref AirplaneDataPacketStruct packet);

	// Token: 0x0600AF69 RID: 44905
	void TakeFromPool();

	// Token: 0x0600AF6A RID: 44906
	void ReturnToPool();

	// Token: 0x0600AF6B RID: 44907
	void CollisionEnter(Collider colliderComponent);
}
