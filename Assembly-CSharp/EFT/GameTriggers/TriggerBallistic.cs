using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Ballistics;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001C01 RID: 7169
	public class TriggerBallistic : MonoBehaviour, GInterface457
	{
		// Token: 0x0600D96A RID: 55658 RVA: 0x0057D19C File Offset: 0x0057B39C
		public void Start()
		{
			if (this._targetCollider == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(this._triggerId))
			{
				return;
			}
			this._targetCollider.OnHitAction += this.method_3;
			GClass2085.OnExplosion += this.method_1;
		}

		// Token: 0x0600D96B RID: 55659 RVA: 0x00207FED File Offset: 0x002061ED
		public void OnDestroy()
		{
			GClass2085.OnExplosion -= this.method_1;
		}

		// Token: 0x0600D96C RID: 55660 RVA: 0x00208000 File Offset: 0x00206200
		public bool method_0()
		{
			return (!this._once || !this.bool_0) && !string.IsNullOrEmpty(this._triggerId) && !(this._targetCollider == null);
		}

		// Token: 0x0600D96D RID: 55661 RVA: 0x0057D1F0 File Offset: 0x0057B3F0
		public void method_1(Vector3 explosionPos, float maxDist)
		{
			if (!this.method_0())
			{
				return;
			}
			Vector3 position = this._targetCollider.transform.position;
			if (position.SqrDistance(explosionPos) > maxDist * maxDist)
			{
				return;
			}
			Vector3 direction = position - explosionPos;
			LayerMask highPolyWithTerrainMask = LayerMaskClass.HighPolyWithTerrainMask;
			RaycastHit raycastHit;
			if (!Physics.Raycast(explosionPos, direction, out raycastHit, maxDist, highPolyWithTerrainMask, QueryTriggerInteraction.UseGlobal))
			{
				return;
			}
			if (raycastHit.collider == null)
			{
				return;
			}
			if (raycastHit.collider.gameObject != this._targetCollider.gameObject)
			{
				return;
			}
			this.method_2();
		}

		// Token: 0x0600D96E RID: 55662 RVA: 0x0057D27C File Offset: 0x0057B47C
		public void method_2()
		{
			if (!this.method_0())
			{
				return;
			}
			if (this._once)
			{
				this.bool_0 = true;
			}
			ClientGameWorld clientGameWorld = Singleton<GameWorld>.Instance as ClientGameWorld;
			if (clientGameWorld == null)
			{
				return;
			}
			Singleton<GameWorld>.Instance.TriggersEmitter.Emit(this._triggerId, clientGameWorld.MainPlayer.ProfileId);
		}

		// Token: 0x17002557 RID: 9559
		// (get) Token: 0x0600D96F RID: 55663 RVA: 0x00208034 File Offset: 0x00206234
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x17002558 RID: 9560
		// (get) Token: 0x0600D970 RID: 55664 RVA: 0x0020803D File Offset: 0x0020623D
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				TriggerBallistic.Class2595 @class = new TriggerBallistic.Class2595(-2);
				@class.triggerBallistic_0 = this;
				return @class;
			}
		}

		// Token: 0x0600D971 RID: 55665 RVA: 0x0020804D File Offset: 0x0020624D
		public bool TryRenameId(string oldId, string newId)
		{
			if (string.IsNullOrEmpty(oldId))
			{
				return false;
			}
			if (string.IsNullOrEmpty(newId))
			{
				return false;
			}
			if (!oldId.Equals(this._triggerId))
			{
				return false;
			}
			this._triggerId = newId;
			return true;
		}

		// Token: 0x17002559 RID: 9561
		// (get) Token: 0x0600D972 RID: 55666 RVA: 0x0020807B File Offset: 0x0020627B
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x1700255A RID: 9562
		// (get) Token: 0x0600D973 RID: 55667 RVA: 0x00208083 File Offset: 0x00206283
		public bool IsClientAuthority
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600D975 RID: 55669 RVA: 0x0020808E File Offset: 0x0020628E
		[CompilerGenerated]
		public void method_3(DamageInfoStruct _)
		{
			this.method_2();
		}

		// Token: 0x0400A675 RID: 42613
		[SerializeField]
		private string _triggerId;

		// Token: 0x0400A676 RID: 42614
		[SerializeField]
		private BallisticCollider _targetCollider;

		// Token: 0x0400A677 RID: 42615
		[SerializeField]
		private bool _once;

		// Token: 0x0400A678 RID: 42616
		private bool bool_0;
	}
}
