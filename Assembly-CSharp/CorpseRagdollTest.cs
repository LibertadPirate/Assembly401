using System;
using System.Collections.Generic;
using EFT.AssetsManager;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x020005BF RID: 1471
public class CorpseRagdollTest : MonoBehaviour
{
	// Token: 0x06003025 RID: 12325 RVA: 0x00332D54 File Offset: 0x00330F54
	public void Init()
	{
		Collider[] componentsInChildren = base.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = true;
		}
		IK[] componentsInChildren2 = base.GetComponentsInChildren<IK>();
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].enabled = false;
		}
		int layer = LayerMask.NameToLayer("Deadbody");
		TransformHelperClass.SetLayersRecursively(base.gameObject, layer);
	}

	// Token: 0x06003026 RID: 12326 RVA: 0x00332DB4 File Offset: 0x00330FB4
	public void Drop(Vector3 velocity, float maxDepenetrationVelocity, CollisionDetectionMode collisionDetectionMode, bool keepRigidbody, bool putToSleep)
	{
		CharacterJointSpawner[] componentsInChildren = base.gameObject.GetComponentsInChildren<CharacterJointSpawner>();
		RigidbodySpawner[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<RigidbodySpawner>();
		List<PlayerRigidbodySleepHierarchy> rigidbodySleepHierarchy = PlayerPoolObject.CreatePlayerRigidbodySleepHierarchy(componentsInChildren2);
		this.Ragdoll = new RagdollClass(componentsInChildren2, componentsInChildren, rigidbodySleepHierarchy, velocity, maxDepenetrationVelocity, collisionDetectionMode, this, new Func<bool, float, bool>(this.method_0), null, null, new Action(this.method_1), keepRigidbody, putToSleep);
	}

	// Token: 0x06003027 RID: 12327 RVA: 0x00196862 File Offset: 0x00194A62
	public bool method_0(bool sleeping, float timePass)
	{
		return sleeping || timePass >= 15f;
	}

	// Token: 0x06003028 RID: 12328 RVA: 0x00196874 File Offset: 0x00194A74
	public void method_1()
	{
		GameObject gameObject = base.gameObject;
		gameObject.name += " (still)";
	}

	// Token: 0x0400260A RID: 9738
	public RagdollClass Ragdoll;
}
