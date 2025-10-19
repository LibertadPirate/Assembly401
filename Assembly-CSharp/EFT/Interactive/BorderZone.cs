using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CC4 RID: 7364
	public abstract class BorderZone : MonoBehaviour, IPhysicsTrigger
	{
		// Token: 0x170026C7 RID: 9927
		// (get) Token: 0x0600E116 RID: 57622 RVA: 0x0020DC10 File Offset: 0x0020BE10
		// (set) Token: 0x0600E117 RID: 57623 RVA: 0x0020DC18 File Offset: 0x0020BE18
		public int Id { get; set; }

		// Token: 0x170026C8 RID: 9928
		// (get) Token: 0x0600E118 RID: 57624 RVA: 0x0020DC21 File Offset: 0x0020BE21
		public virtual float Delay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x170026C9 RID: 9929
		// (get) Token: 0x0600E119 RID: 57625 RVA: 0x0020DC28 File Offset: 0x0020BE28
		public string Description { get; } = "BorderZone";

		// Token: 0x140003B0 RID: 944
		// (add) Token: 0x0600E11A RID: 57626 RVA: 0x00599310 File Offset: 0x00597510
		// (remove) Token: 0x0600E11B RID: 57627 RVA: 0x00599348 File Offset: 0x00597548
		public event Action<IPlayerOwner, BorderZone, float, bool> PlayerShotEvent
		{
			[CompilerGenerated]
			add
			{
				Action<IPlayerOwner, BorderZone, float, bool> action = this.action_0;
				Action<IPlayerOwner, BorderZone, float, bool> action2;
				do
				{
					action2 = action;
					Action<IPlayerOwner, BorderZone, float, bool> value2 = (Action<IPlayerOwner, BorderZone, float, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<IPlayerOwner, BorderZone, float, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<IPlayerOwner, BorderZone, float, bool> action = this.action_0;
				Action<IPlayerOwner, BorderZone, float, bool> action2;
				do
				{
					action2 = action;
					Action<IPlayerOwner, BorderZone, float, bool> value2 = (Action<IPlayerOwner, BorderZone, float, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<IPlayerOwner, BorderZone, float, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600E11C RID: 57628 RVA: 0x00599380 File Offset: 0x00597580
		public virtual void Update()
		{
			if (Time.time < this.float_0)
			{
				return;
			}
			for (int i = this.NotTargetedPlayers.Count - 1; i >= 0; i--)
			{
				IPlayer player = this.NotTargetedPlayers[i];
				if (this.IsInTriggerZone(player.Position))
				{
					this.NotTargetedPlayers.RemoveAt(i);
					this.TargetedPlayers.Add(player);
					base.StartCoroutine(this.FireCoroutine(player));
				}
			}
			this.float_0 = Time.time + 1f;
		}

		// Token: 0x0600E11D RID: 57629 RVA: 0x0020DC30 File Offset: 0x0020BE30
		public virtual IEnumerator FireCoroutine(IPlayer player)
		{
			yield break;
		}

		// Token: 0x0600E11E RID: 57630 RVA: 0x0020DC38 File Offset: 0x0020BE38
		public void RemoveAuthority()
		{
			base.enabled = false;
		}

		// Token: 0x0600E11F RID: 57631 RVA: 0x0020DC41 File Offset: 0x0020BE41
		public virtual void ProcessIncomingPacket(IPlayerOwner player, bool willHit = true)
		{
			Action<IPlayerOwner, BorderZone, float, bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(player, this, this.Delay, willHit);
		}

		// Token: 0x0600E120 RID: 57632 RVA: 0x00599408 File Offset: 0x00597608
		public void OnTriggerEnter(Collider col)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			this.NotTargetedPlayers.Add(playerByCollider);
			playerByCollider.OnPlayerDeadOrUnspawn += this.method_0;
		}

		// Token: 0x0600E121 RID: 57633 RVA: 0x0020DC5C File Offset: 0x0020BE5C
		public void method_0(Player player)
		{
			this.method_1(player);
		}

		// Token: 0x0600E122 RID: 57634 RVA: 0x0020DC65 File Offset: 0x0020BE65
		public void method_1(Player player)
		{
			player.OnPlayerDeadOrUnspawn -= this.method_0;
			this.TargetedPlayers.Remove(player);
			this.NotTargetedPlayers.Remove(player);
		}

		// Token: 0x0600E123 RID: 57635 RVA: 0x0059944C File Offset: 0x0059764C
		public void OnTriggerExit(Collider col)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			this.method_1(playerByCollider);
		}

		// Token: 0x0600E124 RID: 57636 RVA: 0x0020DC93 File Offset: 0x0020BE93
		public void InvokePlayerShotEvent(IPlayerOwner player, float delay, bool willHit = true)
		{
			Action<IPlayerOwner, BorderZone, float, bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(player, this, delay, willHit);
		}

		// Token: 0x0600E125 RID: 57637 RVA: 0x0020DCA9 File Offset: 0x0020BEA9
		public void OnValidate()
		{
			if (this.Collider != null)
			{
				this._extents = this.Collider.size / 2f;
			}
		}

		// Token: 0x0600E126 RID: 57638 RVA: 0x00599478 File Offset: 0x00597678
		public virtual bool IsInTriggerZone(Vector3 global)
		{
			Vector3 vector = base.transform.InverseTransformPoint(global);
			Vector3 lossyScale = base.transform.lossyScale;
			return (this._extents.x + vector.x) * lossyScale.x >= this._triggerZoneSettings.x && (this._extents.x - vector.x) * lossyScale.x >= this._triggerZoneSettings.y && (vector.z + this._extents.z) * lossyScale.z >= this._triggerZoneSettings.z && (this._extents.z - vector.z) * lossyScale.z >= this._triggerZoneSettings.w;
		}

		// Token: 0x170026CA RID: 9930
		// (get) Token: 0x0600E127 RID: 57639 RVA: 0x0020DCD4 File Offset: 0x0020BED4
		public IPlayer[] GetAllPlayersInArea
		{
			get
			{
				return this.TargetedPlayers.Concat(this.NotTargetedPlayers).ToArray<IPlayer>();
			}
		}

		// Token: 0x0600E128 RID: 57640 RVA: 0x00599540 File Offset: 0x00597740
		public BorderZone()
		{
		}

		// Token: 0x170026CB RID: 9931
		// (get) Token: 0x0600E129 RID: 57641 RVA: 0x0020DCEC File Offset: 0x0020BEEC
		// (set) Token: 0x0600E12A RID: 57642 RVA: 0x0020DCF4 File Offset: 0x0020BEF4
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

		// Token: 0x0400AA02 RID: 43522
		protected const float DEEPENING_UPDATE_FREQUENCY = 1f;

		// Token: 0x0400AA03 RID: 43523
		[SerializeField]
		private BoxCollider Collider;

		// Token: 0x0400AA04 RID: 43524
		[SerializeField]
		protected Vector3 _extents;

		// Token: 0x0400AA05 RID: 43525
		[SerializeField]
		protected Vector4 _triggerZoneSettings = new Vector4(1f, 1f, 1f, 1f);

		// Token: 0x0400AA06 RID: 43526
		private float float_0;

		// Token: 0x0400AA07 RID: 43527
		protected List<IPlayer> TargetedPlayers = new List<IPlayer>();

		// Token: 0x0400AA08 RID: 43528
		protected List<IPlayer> NotTargetedPlayers = new List<IPlayer>();

		// Token: 0x0400AA09 RID: 43529
		[CompilerGenerated]
		private int int_0;

		// Token: 0x0400AA0A RID: 43530
		[CompilerGenerated]
		private readonly string string_0;

		// Token: 0x0400AA0B RID: 43531
		[CompilerGenerated]
		private Action<IPlayerOwner, BorderZone, float, bool> action_0;
	}
}
