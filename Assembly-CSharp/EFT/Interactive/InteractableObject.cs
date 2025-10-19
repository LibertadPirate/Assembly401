using System;
using EFT.AssetsManager;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CD3 RID: 7379
	public abstract class InteractableObject : PoolSafeMonoBehaviour, IKillableLootItem, GInterface177
	{
		// Token: 0x170026E4 RID: 9956
		// (get) Token: 0x0600E1B5 RID: 57781 RVA: 0x0020E221 File Offset: 0x0020C421
		public virtual Transform TrackableTransform
		{
			get
			{
				return base.transform;
			}
		}

		// Token: 0x0600E1B6 RID: 57782 RVA: 0x0020E229 File Offset: 0x0020C429
		public void SetStateUpdateTime()
		{
			this._stateUpdateTime = Time.time;
		}

		// Token: 0x170026E5 RID: 9957
		// (get) Token: 0x0600E1B7 RID: 57783 RVA: 0x0020E236 File Offset: 0x0020C436
		public float StateUpdateTime
		{
			get
			{
				return this._stateUpdateTime;
			}
		}

		// Token: 0x170026E6 RID: 9958
		// (get) Token: 0x0600E1B8 RID: 57784 RVA: 0x0020E23E File Offset: 0x0020C43E
		public Vector3 WorldInteractionDirection
		{
			get
			{
				return -base.transform.TransformDirection(this.InteractionDirection);
			}
		}

		// Token: 0x0600E1B9 RID: 57785 RVA: 0x0020E256 File Offset: 0x0020C456
		public bool InteractsFromAppropriateDirection(Vector3 playerForward)
		{
			return this.InteractionDirection.sqrMagnitude < 0.001f || Vector3.Dot(playerForward, this.WorldInteractionDirection) > this.InteractionDot;
		}

		// Token: 0x0600E1BA RID: 57786 RVA: 0x0020E280 File Offset: 0x0020C480
		public virtual void Kill()
		{
		}

		// Token: 0x0600E1BB RID: 57787 RVA: 0x0059B164 File Offset: 0x00599364
		public virtual void OnDrawGizmosSelected()
		{
			if (this.InteractionDirection.sqrMagnitude > 0f)
			{
				Vector3 worldInteractionDirection = this.WorldInteractionDirection;
				Debug.DrawLine(base.transform.position - worldInteractionDirection, base.transform.position, Color.magenta, Time.deltaTime);
			}
		}

		// Token: 0x0600E1BC RID: 57788 RVA: 0x0020E282 File Offset: 0x0020C482
		public InteractableObject()
		{
		}

		// Token: 0x0400AA56 RID: 43606
		public ESpecificInteractionContext specificInteractionContext;

		// Token: 0x0400AA57 RID: 43607
		private float _stateUpdateTime;

		// Token: 0x0400AA58 RID: 43608
		public float InteractionDot;

		// Token: 0x0400AA59 RID: 43609
		public Vector3 InteractionDirection;

		// Token: 0x0400AA5A RID: 43610
		private BetterSource _source;
	}
}
