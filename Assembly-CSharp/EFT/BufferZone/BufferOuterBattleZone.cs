using System;
using Comfort.Common;
using UnityEngine;

namespace EFT.BufferZone
{
	// Token: 0x02001C98 RID: 7320
	public class BufferOuterBattleZone : MonoBehaviour, IPhysicsTrigger
	{
		// Token: 0x1700269B RID: 9883
		// (get) Token: 0x0600DDCD RID: 56781 RVA: 0x0020AA8D File Offset: 0x00208C8D
		public string Description
		{
			get
			{
				return "BufferOuterBattleZone";
			}
		}

		// Token: 0x0600DDCE RID: 56782 RVA: 0x00588F08 File Offset: 0x00587108
		public void OnTriggerEnter(Collider col)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			if (this.gclass1628_0.Contains(playerByCollider))
			{
				return;
			}
			this.gclass1628_0.Add(playerByCollider);
			playerByCollider.OnPlayerDeadOrUnspawn += this.method_0;
		}

		// Token: 0x0600DDCF RID: 56783 RVA: 0x00588F58 File Offset: 0x00587158
		public void OnTriggerExit(Collider col)
		{
			if (!base.enabled)
			{
				return;
			}
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			this.method_0(playerByCollider);
		}

		// Token: 0x0600DDD0 RID: 56784 RVA: 0x0020AA94 File Offset: 0x00208C94
		public bool IsPlayerInZone(Player player)
		{
			return this.gclass1628_0.Contains(player);
		}

		// Token: 0x0600DDD1 RID: 56785 RVA: 0x0020AAA2 File Offset: 0x00208CA2
		public bool IsPlayerDyingInZone(Player player)
		{
			return this.gclass1628_1.Contains(player) || this.gclass1628_0.Contains(player);
		}

		// Token: 0x0600DDD2 RID: 56786 RVA: 0x0020AAC0 File Offset: 0x00208CC0
		public void method_0(Player player)
		{
			if (!player.HealthController.IsAlive)
			{
				this.gclass1628_1.Add(player);
			}
			this.gclass1628_0.Remove(player);
			player.OnPlayerDeadOrUnspawn -= this.method_0;
		}

		// Token: 0x1700269C RID: 9884
		// (get) Token: 0x0600DDD4 RID: 56788 RVA: 0x0020AB18 File Offset: 0x00208D18
		// (set) Token: 0x0600DDD5 RID: 56789 RVA: 0x0020AB20 File Offset: 0x00208D20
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

		// Token: 0x0400A91F RID: 43295
		private readonly GClass1628<Player> gclass1628_0 = new GClass1628<Player>();

		// Token: 0x0400A920 RID: 43296
		private readonly GClass1628<Player> gclass1628_1 = new GClass1628<Player>();
	}
}
