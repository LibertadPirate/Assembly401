using System;
using System.Collections;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D19 RID: 7449
	public class ObservedCorpse : Corpse
	{
		// Token: 0x1700276C RID: 10092
		// (get) Token: 0x0600E423 RID: 58403 RVA: 0x0020FADE File Offset: 0x0020DCDE
		public bool IsDone
		{
			get
			{
				return this.bool_4;
			}
		}

		// Token: 0x0600E424 RID: 58404 RVA: 0x0020FAE6 File Offset: 0x0020DCE6
		public override bool CheckCorpseIsStill(bool sleeping, float timePass)
		{
			this.bool_5 = (this.bool_6 || (this.bool_4 && sleeping) || timePass >= 30f);
			return this.bool_5;
		}

		// Token: 0x0600E425 RID: 58405 RVA: 0x0020FB14 File Offset: 0x0020DD14
		public void ClearWeaponInHands()
		{
			RagdollClass ragdoll = this.Ragdoll;
			if (ragdoll != null)
			{
				ragdoll.ClearWeapon();
			}
			Action itemInHandsLooted = this._itemInHandsLooted;
			if (itemInHandsLooted != null)
			{
				itemInHandsLooted();
			}
			this._itemInHandsLooted = null;
			this.ItemInHands.Value = null;
		}

		// Token: 0x0600E426 RID: 58406 RVA: 0x0020FB4B File Offset: 0x0020DD4B
		public void SetSpecificSettings(Transform rightPalm)
		{
			this.transform_0 = rightPalm;
		}

		// Token: 0x0600E427 RID: 58407 RVA: 0x005A38F8 File Offset: 0x005A1AF8
		public void ApplyNetPacket(RagdollPacketStruct packet)
		{
			this.bool_4 = packet.Done;
			if (!packet.IsNotValidPosition)
			{
				this.method_21(packet.Position, BackendConfigAbstractClass.Config.CorpseSyncThreshold);
				this.method_24();
				if (this.bool_4 && this.ienumerator_1 == null)
				{
					this.ienumerator_1 = this.method_22(packet.Position, BackendConfigAbstractClass.Config.CorpseSyncThreshold, packet.TransformSyncs);
					base.StartCoroutine(this.ienumerator_1);
					return;
				}
			}
			else if (this.bool_4 && this.ienumerator_1 == null)
			{
				this.ienumerator_1 = this.method_23(packet.TransformSyncs);
				base.StartCoroutine(this.ienumerator_1);
			}
		}

		// Token: 0x0600E428 RID: 58408 RVA: 0x0020FB54 File Offset: 0x0020DD54
		public void ForceStill()
		{
			this.bool_6 = true;
			this.bool_5 = true;
			this.Ragdoll.ForceStopRigidBody();
		}

		// Token: 0x0600E429 RID: 58409 RVA: 0x005A39A8 File Offset: 0x005A1BA8
		public float method_21(Vector3 position, float corpseSyncThreshold)
		{
			Vector3 vector = position - this._pelvis.position;
			float num = vector.magnitude;
			float num2 = num - corpseSyncThreshold;
			if (num2 > 0f)
			{
				this._pelvis.position += vector.normalized * num2;
				num = corpseSyncThreshold;
				this.Ragdoll.WakeUp();
			}
			return num;
		}

		// Token: 0x0600E42A RID: 58410 RVA: 0x0020FB6F File Offset: 0x0020DD6F
		public IEnumerator method_22(Vector3 desiredPosition, float corpseSyncThreshold, GStruct138[] packetTransformSyncs)
		{
			while (this.bool_4 && !this.bool_5)
			{
				yield return null;
				float num = this.method_21(desiredPosition, corpseSyncThreshold);
				if (num < corpseSyncThreshold)
				{
					corpseSyncThreshold = num;
				}
				this.method_24();
			}
			if (!this.bool_7)
			{
				yield return this.method_23(packetTransformSyncs);
			}
			yield break;
		}

		// Token: 0x0600E42B RID: 58411 RVA: 0x0020FB93 File Offset: 0x0020DD93
		public IEnumerator method_23(GStruct138[] packetTransformSyncs)
		{
			ObservedCorpse.Class2716 @class = new ObservedCorpse.Class2716(0);
			@class.observedCorpse_0 = this;
			@class.packetTransformSyncs = packetTransformSyncs;
			return @class;
		}

		// Token: 0x0600E42C RID: 58412 RVA: 0x005A3A0C File Offset: 0x005A1C0C
		public override void ApplyTransformSync(GStruct138[] packetTransformSyncs)
		{
			if (this.bool_6 && this.Ragdoll.WeaponRigidbody != null)
			{
				this.Ragdoll.WeaponRigidbody.transform.SetParent(this.transform_0);
			}
			base.ApplyTransformSync(packetTransformSyncs);
			if (this.bool_6 && this.Ragdoll.WeaponRigidbody != null)
			{
				this.Ragdoll.WeaponRigidbody.transform.localPosition = Vector3.zero;
			}
		}

		// Token: 0x0600E42D RID: 58413 RVA: 0x005A3A8C File Offset: 0x005A1C8C
		public void ForceApplyTransformSync(GStruct138[] packetTransformSyncs)
		{
			this.Ragdoll.ForceStopRigidBody();
			if (this.Ragdoll.WeaponRigidbody != null)
			{
				this.Ragdoll.WeaponRigidbody.transform.SetParent(this.transform_0);
			}
			base.ApplyTransformSync(packetTransformSyncs);
			if (this.Ragdoll.WeaponRigidbody != null)
			{
				this.Ragdoll.WeaponRigidbody.transform.localPosition = Vector3.zero;
			}
		}

		// Token: 0x1700276D RID: 10093
		// (get) Token: 0x0600E42E RID: 58414 RVA: 0x0020FBA9 File Offset: 0x0020DDA9
		public override float PhysicsQuality
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700276E RID: 10094
		// (get) Token: 0x0600E42F RID: 58415 RVA: 0x0020FBB0 File Offset: 0x0020DDB0
		public override CollisionDetectionMode CollisionDetectionMode
		{
			get
			{
				return CollisionDetectionMode.Continuous;
			}
		}

		// Token: 0x0600E430 RID: 58416 RVA: 0x005A3B08 File Offset: 0x005A1D08
		public void method_24()
		{
			if (!this.bool_7 && this.PlayerBody.IsVisible() && !this.bool_6 && CameraClass.Instance.SqrDistance(base.transform.position) < EFTHardSettings.Instance.CorpseApplyHardSyncMinDistanceSqr)
			{
				this.bool_7 = true;
			}
		}

		// Token: 0x0400AC53 RID: 44115
		private Transform transform_0;

		// Token: 0x0400AC54 RID: 44116
		private EDamageType edamageType_0;

		// Token: 0x0400AC55 RID: 44117
		private bool bool_4;

		// Token: 0x0400AC56 RID: 44118
		private bool bool_5;

		// Token: 0x0400AC57 RID: 44119
		private bool bool_6;

		// Token: 0x0400AC58 RID: 44120
		private IEnumerator ienumerator_1;

		// Token: 0x0400AC59 RID: 44121
		private bool bool_7;
	}
}
