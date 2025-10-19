using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F58 RID: 3928
	public class CorpseRagdollTestApplication : AbstractApplication
	{
		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x06007AF7 RID: 31479 RVA: 0x001CA539 File Offset: 0x001C8739
		public override EUpdateQueue PlayerUpdateQueue
		{
			get
			{
				return EUpdateQueue.Update;
			}
		}

		// Token: 0x06007AF8 RID: 31480 RVA: 0x001CA53C File Offset: 0x001C873C
		public override LogConfiguratorAbstractClass CreateLogConfigurator()
		{
			return GClass733.Create(false);
		}

		// Token: 0x06007AF9 RID: 31481 RVA: 0x00466530 File Offset: 0x00464730
		public void SpawnCorpse(int count = 1)
		{
			for (int i = 0; i < count; i++)
			{
				CorpseRagdollTest corpseRagdollTest = UnityEngine.Object.Instantiate<GameObject>(this._corpsePrefab, base.transform.position, base.transform.rotation).AddComponent<CorpseRagdollTest>();
				corpseRagdollTest.Init();
				this.list_0.Add(corpseRagdollTest);
			}
		}

		// Token: 0x06007AFA RID: 31482 RVA: 0x00466584 File Offset: 0x00464784
		public void DropAll()
		{
			foreach (CorpseRagdollTest corpseRagdollTest in this.list_0)
			{
				corpseRagdollTest.Drop(corpseRagdollTest.transform.TransformVector(this._velocity), this._maxDepenetrationVelocity, this._collisionDetectionMode, this._keepRigidbody, this._putToSleep);
				if (this._dropWeapon && this._weaponPrefab != null)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this._weaponPrefab);
					Rigidbody weaponRigidbody = gameObject.AddComponent<Rigidbody>();
					Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						componentsInChildren[i].enabled = true;
					}
					int layer = LayerMask.NameToLayer("Deadbody");
					TransformHelperClass.SetLayersRecursively(gameObject, layer);
					corpseRagdollTest.Ragdoll.AttachWeapon(weaponRigidbody, corpseRagdollTest.gameObject, corpseRagdollTest.gameObject.GetComponentInChildren<PlayerBones>(), gameObject.GetComponentInChildren<TransformLinks>(), this._weaponFixedHinge, this._velocity);
				}
			}
			this.list_0.Clear();
		}

		// Token: 0x06007AFB RID: 31483 RVA: 0x001CA544 File Offset: 0x001C8744
		public void ResetAVGSimulationDeltaTime()
		{
			EFTPhysicsClass.SyncTransformsClass.SetAVGSimulationDeltaTime(Time.deltaTime);
		}

		// Token: 0x06007AFC RID: 31484 RVA: 0x001CA550 File Offset: 0x001C8750
		public void LateUpdate()
		{
			EFTPhysicsClass.SyncTransforms();
		}

		// Token: 0x04006766 RID: 26470
		[SerializeField]
		private GameObject _corpsePrefab;

		// Token: 0x04006767 RID: 26471
		[SerializeField]
		private GameObject _weaponPrefab;

		// Token: 0x04006768 RID: 26472
		private List<CorpseRagdollTest> list_0 = new List<CorpseRagdollTest>();

		// Token: 0x04006769 RID: 26473
		[SerializeField]
		private Vector3 _velocity;

		// Token: 0x0400676A RID: 26474
		[SerializeField]
		private float _maxDepenetrationVelocity = 2f;

		// Token: 0x0400676B RID: 26475
		[SerializeField]
		private CollisionDetectionMode _collisionDetectionMode = CollisionDetectionMode.Continuous;

		// Token: 0x0400676C RID: 26476
		[SerializeField]
		private bool _keepRigidbody;

		// Token: 0x0400676D RID: 26477
		[SerializeField]
		private bool _putToSleep;

		// Token: 0x0400676E RID: 26478
		[SerializeField]
		private bool _dropWeapon = true;

		// Token: 0x0400676F RID: 26479
		[SerializeField]
		private bool _weaponFixedHinge;
	}
}
