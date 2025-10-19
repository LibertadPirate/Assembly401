using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Game.Spawning;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CD0 RID: 7376
	public class FlareShootDetectorZone : MonoBehaviour
	{
		// Token: 0x0600E1A3 RID: 57763 RVA: 0x0059AF20 File Offset: 0x00599120
		public void Awake()
		{
			this.action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3553>(new Action<GClass3553>(this.method_2));
			foreach (PhysicsTriggerHandler physicsTriggerHandler in this._triggerHandlers)
			{
				physicsTriggerHandler.OnTriggerEnter += this.method_0;
			}
		}

		// Token: 0x0600E1A4 RID: 57764 RVA: 0x0020E1B4 File Offset: 0x0020C3B4
		public void OnDestroy()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
		}

		// Token: 0x0600E1A5 RID: 57765 RVA: 0x0059AF9C File Offset: 0x0059919C
		public void method_0(Collider collider)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(collider);
			if (playerByCollider == null)
			{
				return;
			}
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3552>().Invoke(this.flareTypeForHandle, GClass3552.EZoneEventType.PlayerEnteredZone, playerByCollider.ProfileId, this.zoneID);
		}

		// Token: 0x0600E1A6 RID: 57766 RVA: 0x0059AFE4 File Offset: 0x005991E4
		public void method_1(GClass3553 flareEvent)
		{
			if (!flareEvent.AmmoTemplate.ContainsType(this.flareTypeForHandle))
			{
				return;
			}
			bool flag = false;
			using (List<PhysicsTriggerHandler>.Enumerator enumerator = this._triggerHandlers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.trigger.bounds.Contains(flareEvent.PlayerPosOnFiredFlare))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			this.hashSet_0.Add(flareEvent.FiredPlayer.ProfileId);
			IPlayersCollection instance = Singleton<GameWorld>.Instance;
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3552>().Invoke(this.flareTypeForHandle, GClass3552.EZoneEventType.FiredPlayerAddedInShotList, flareEvent.FiredPlayer.ProfileId, this.zoneID);
			if (!string.IsNullOrEmpty(flareEvent.FiredPlayer.GroupId))
			{
				foreach (IPlayer player in instance.GroupPlayers(flareEvent.FiredPlayer.GroupId, flareEvent.FiredPlayer.TeamId))
				{
					if (!(player.ProfileId == flareEvent.FiredPlayer.ProfileId))
					{
						this.hashSet_0.Add(player.ProfileId);
						GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3552>().Invoke(this.flareTypeForHandle, GClass3552.EZoneEventType.PlayerByPartyAddedInShotList, player.ProfileId, this.zoneID);
					}
				}
			}
		}

		// Token: 0x0600E1A8 RID: 57768 RVA: 0x0020E1EC File Offset: 0x0020C3EC
		[CompilerGenerated]
		public void method_2(GClass3553 flareEvent)
		{
			this.method_1(flareEvent);
		}

		// Token: 0x0400AA50 RID: 43600
		[SerializeField]
		private string zoneID;

		// Token: 0x0400AA51 RID: 43601
		[SerializeField]
		private FlareEventType flareTypeForHandle;

		// Token: 0x0400AA52 RID: 43602
		[SerializeField]
		private List<PhysicsTriggerHandler> _triggerHandlers = new List<PhysicsTriggerHandler>();

		// Token: 0x0400AA53 RID: 43603
		private HashSet<string> hashSet_0 = new HashSet<string>();

		// Token: 0x0400AA54 RID: 43604
		private Action action_0;
	}
}
