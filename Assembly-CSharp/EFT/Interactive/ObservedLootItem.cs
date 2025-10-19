using System;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D1A RID: 7450
	public class ObservedLootItem : LootItem
	{
		// Token: 0x0600E432 RID: 58418 RVA: 0x005A3B5C File Offset: 0x005A1D5C
		public static ObservedLootItem CreateLootWithRigidbody(GameObject gameObject, Item item, string name, GameWorld gameWorld, bool randomRotation, [CanBeNull] MongoID[] validProfiles, out BoxCollider collider, bool performPickUpValidation = true, float makeVisibleAfterDelay = 0f)
		{
			ObservedLootItem observedLootItem = LootItem.CreateLootWithRigidbody<ObservedLootItem>(gameObject, item, name, gameWorld, randomRotation, validProfiles, out collider, performPickUpValidation, makeVisibleAfterDelay);
			observedLootItem.bool_3 = (gameWorld is ClientNetworkGameWorld);
			return observedLootItem;
		}

		// Token: 0x0600E433 RID: 58419 RVA: 0x005A3B8C File Offset: 0x005A1D8C
		public override GClass833 GetVisibilityChecker()
		{
			if (CameraClass.Instance.Camera != null && this.bool_3)
			{
				return new GClass833(CameraClass.Instance.Camera, base.gameObject, BackendConfigAbstractClass.Config.Physics.CullingForLoot);
			}
			return null;
		}

		// Token: 0x0600E434 RID: 58420 RVA: 0x005A3BDC File Offset: 0x005A1DDC
		public override bool IsRigidbodyDone()
		{
			if (!this.bool_3)
			{
				return base.IsRigidbodyDone();
			}
			if (this._rigidBody.collisionDetectionMode == CollisionDetectionMode.Continuous && this._rigidBody.velocity.sqrMagnitude <= 0.008f)
			{
				return this._currentPhysicsTime >= 15f;
			}
			return this._currentPhysicsTime >= 30f;
		}

		// Token: 0x0600E435 RID: 58421 RVA: 0x005A3C44 File Offset: 0x005A1E44
		public void ApplyNetPacket(LootSyncStruct packet)
		{
			base.transform.SetPositionAndRotation(packet.Position, packet.Rotation);
			if (this._rigidBody != null)
			{
				this._rigidBody.velocity = packet.Velocity;
				this._rigidBody.angularVelocity = packet.AngularVelocity;
			}
			if (packet.Done)
			{
				if (base.Platform == null)
				{
					Singleton<GameWorld>.Instance.BoardIfOnPlatform(this, base.transform.position);
				}
				base.PlayDropSound();
				base.StopPhysics();
			}
		}

		// Token: 0x1700276F RID: 10095
		// (get) Token: 0x0600E436 RID: 58422 RVA: 0x0020FBBB File Offset: 0x0020DDBB
		public override float PhysicsQuality
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x0400AC5A RID: 44122
		private bool bool_3;
	}
}
