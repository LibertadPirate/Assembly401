using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CCA RID: 7370
	[RequireComponent(typeof(Collider))]
	public abstract class DamageTrigger : MonoBehaviour, IPhysicsTriggerWithStay, IPhysicsTrigger
	{
		// Token: 0x170026D7 RID: 9943
		// (get) Token: 0x0600E167 RID: 57703 RVA: 0x0020DF71 File Offset: 0x0020C171
		public virtual string Description { get; } = "DamageTrigger";

		// Token: 0x170026D8 RID: 9944
		// (get) Token: 0x0600E168 RID: 57704
		public abstract bool IsStatic { get; }

		// Token: 0x0600E169 RID: 57705 RVA: 0x0020DF79 File Offset: 0x0020C179
		public void Awake()
		{
			base.gameObject.layer = LayerMask.NameToLayer("Triggers");
			this.collider_0 = base.GetComponent<Collider>();
		}

		// Token: 0x0600E16A RID: 57706 RVA: 0x0020DF9C File Offset: 0x0020C19C
		public void Start()
		{
			this.method_0();
		}

		// Token: 0x0600E16B RID: 57707 RVA: 0x0020DFA4 File Offset: 0x0020C1A4
		public void method_0()
		{
			this.bounds_0 = GClass842.GetColliderBoundsWithoutRotation(this.collider_0);
		}

		// Token: 0x0600E16C RID: 57708 RVA: 0x0059A400 File Offset: 0x00598600
		public void OnTriggerEnter(Collider col)
		{
			IPlayerOwner alivePlayerBridgeByCollider = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByCollider(col);
			if (alivePlayerBridgeByCollider == null)
			{
				return;
			}
			this.AddPenalty(alivePlayerBridgeByCollider);
			bool useOcclusion = !alivePlayerBridgeByCollider.iPlayer.IsYourPlayer;
			this.PlaySound(useOcclusion);
		}

		// Token: 0x0600E16D RID: 57709 RVA: 0x0059A43C File Offset: 0x0059863C
		public void OnTriggerExit(Collider col)
		{
			IPlayerOwner alivePlayerBridgeByCollider = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByCollider(col);
			if (alivePlayerBridgeByCollider == null)
			{
				return;
			}
			this.RemovePenalty(alivePlayerBridgeByCollider);
		}

		// Token: 0x0600E16E RID: 57710 RVA: 0x0059A460 File Offset: 0x00598660
		public void OnTriggerStay(Collider enteredCollider, Collider triggerCollider)
		{
			IPlayerOwner alivePlayerBridgeByCollider = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByCollider(enteredCollider);
			if (alivePlayerBridgeByCollider != null && alivePlayerBridgeByCollider.iPlayer.HealthController.IsAlive)
			{
				if (!this.IsStatic)
				{
					this.method_0();
				}
				int num = Physics.OverlapBoxNonAlloc(this.bounds_0.center, this.bounds_0.extents, this.collider_1, base.transform.rotation, LayerMaskClass.HitColliderMask, QueryTriggerInteraction.Ignore);
				for (int i = 0; i < num; i++)
				{
					BodyPartCollider component = this.collider_1[i].GetComponent<BodyPartCollider>();
					if (component != null && component.playerBridge.iPlayer == alivePlayerBridgeByCollider.iPlayer)
					{
						this.ProceedDamage(alivePlayerBridgeByCollider, component);
					}
				}
				return;
			}
		}

		// Token: 0x0600E16F RID: 57711
		public abstract void ProceedDamage(IPlayerOwner player, BodyPartCollider bodyPart);

		// Token: 0x0600E170 RID: 57712
		public abstract void AddPenalty(IPlayerOwner player);

		// Token: 0x0600E171 RID: 57713
		public abstract void RemovePenalty(IPlayerOwner player);

		// Token: 0x0600E172 RID: 57714
		public abstract void PlaySound(bool useOcclusion = false);

		// Token: 0x0600E173 RID: 57715 RVA: 0x0020DFB7 File Offset: 0x0020C1B7
		public DamageTrigger()
		{
		}

		// Token: 0x170026D9 RID: 9945
		// (get) Token: 0x0600E174 RID: 57716 RVA: 0x0020DFE2 File Offset: 0x0020C1E2
		// (set) Token: 0x0600E175 RID: 57717 RVA: 0x0020DFEA File Offset: 0x0020C1EA
		public bool enabled
		{
			get
			{
				return base.enabled;
			}
			set
			{
				base.enabled = value;
			}
		}

		// Token: 0x0400AA38 RID: 43576
		private Collider collider_0;

		// Token: 0x0400AA39 RID: 43577
		private Bounds bounds_0;

		// Token: 0x0400AA3A RID: 43578
		private Collider[] collider_1 = new Collider[16];

		// Token: 0x0400AA3B RID: 43579
		private Dictionary<Player, int> dictionary_0 = new Dictionary<Player, int>();

		// Token: 0x0400AA3C RID: 43580
		[CompilerGenerated]
		private readonly string string_0;
	}
}
