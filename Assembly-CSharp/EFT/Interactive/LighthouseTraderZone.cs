using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CF1 RID: 7409
	public class LighthouseTraderZone : BaseRestrictableZone, GInterface177
	{
		// Token: 0x140003B2 RID: 946
		// (add) Token: 0x0600E288 RID: 57992 RVA: 0x0059E594 File Offset: 0x0059C794
		// (remove) Token: 0x0600E289 RID: 57993 RVA: 0x0059E5C8 File Offset: 0x0059C7C8
		public static event Action<string, bool> OnPlayerAllowStatusChanged
		{
			[CompilerGenerated]
			add
			{
				Action<string, bool> action = LighthouseTraderZone.action_0;
				Action<string, bool> action2;
				do
				{
					action2 = action;
					Action<string, bool> value2 = (Action<string, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<string, bool>>(ref LighthouseTraderZone.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string, bool> action = LighthouseTraderZone.action_0;
				Action<string, bool> action2;
				do
				{
					action2 = action;
					Action<string, bool> value2 = (Action<string, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<string, bool>>(ref LighthouseTraderZone.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170026FF RID: 9983
		// (get) Token: 0x0600E28A RID: 57994 RVA: 0x0020EB1A File Offset: 0x0020CD1A
		public string Description { get; } = "LighthouseTraderZone";

		// Token: 0x0600E28B RID: 57995 RVA: 0x0059E5FC File Offset: 0x0059C7FC
		public void method_0(Collider col)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			this.AddPlayer(playerByCollider);
		}

		// Token: 0x0600E28C RID: 57996 RVA: 0x0059E628 File Offset: 0x0059C828
		public void method_1(Collider col)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			this.RemovePlayer(playerByCollider);
		}

		// Token: 0x0600E28D RID: 57997 RVA: 0x0020EB22 File Offset: 0x0020CD22
		public void method_2(EGameType gameType)
		{
			AbstractGame.OnGameTypeSetted -= this.method_2;
			if (gameType == EGameType.Offline)
			{
				return;
			}
			UnityEngine.Object.Destroy(this);
		}

		// Token: 0x0600E28E RID: 57998 RVA: 0x0059E654 File Offset: 0x0059C854
		public void Awake()
		{
			if (Singleton<AbstractGame>.Instance != null)
			{
				this.method_2(Singleton<AbstractGame>.Instance.GameType);
			}
			else
			{
				AbstractGame.OnGameTypeSetted += this.method_2;
			}
			this.physicsTriggerHandler_0 = base.GetComponent<PhysicsTriggerHandler>();
			if (this.physicsTriggerHandler_0 == null)
			{
				return;
			}
			this.physicsTriggerHandler_0.OnTriggerEnter += this.method_0;
			this.physicsTriggerHandler_0.OnTriggerExit += this.method_1;
		}

		// Token: 0x0600E28F RID: 57999 RVA: 0x0059E6DC File Offset: 0x0059C8DC
		public void OnDestroy()
		{
			AbstractGame.OnGameTypeSetted -= this.method_2;
			if (this.physicsTriggerHandler_0 == null)
			{
				return;
			}
			this.physicsTriggerHandler_0.OnTriggerEnter -= this.method_0;
			this.physicsTriggerHandler_0.OnTriggerExit -= this.method_1;
		}

		// Token: 0x0600E290 RID: 58000 RVA: 0x0020EB3F File Offset: 0x0020CD3F
		public override bool IsAllowedPlayer(Player player)
		{
			return this.allowedPlayers.Contains(player);
		}

		// Token: 0x0600E291 RID: 58001 RVA: 0x0059E738 File Offset: 0x0059C938
		public bool method_3(Player player)
		{
			WildSpawnType role = player.AIData.BotOwner.Profile.Info.Settings.Role;
			foreach (WildSpawnType wildSpawnType in this.wildSpawnType_0)
			{
				if (role == wildSpawnType)
				{
					return true;
				}
			}
			this.unallowedPlayers.Add(player);
			return false;
		}

		// Token: 0x0600E292 RID: 58002 RVA: 0x0059E794 File Offset: 0x0059C994
		public bool method_4(RadioTransmitterHandlerClass handler)
		{
			bool flag = handler.Status == RadioTransmitterStatus.Yellow;
			bool flag2 = handler.Status == RadioTransmitterStatus.Red;
			return !flag && !flag2;
		}

		// Token: 0x0600E293 RID: 58003 RVA: 0x0059E7BC File Offset: 0x0059C9BC
		public override void AddPlayer(Player player)
		{
			player.OnPlayerDead += this.method_7;
			RadioTransmitterRecodableComponent radioTransmitterRecodableComponent;
			bool flag = player.RecodableItemsHandler.TryToGetRecodableComponent<RadioTransmitterRecodableComponent>(out radioTransmitterRecodableComponent);
			if (player.IsAI && this.method_3(player))
			{
				this.allowedPlayers.Add(player);
				this.allPlayersInZone.Add(player);
				(player.HealthController as ActiveHealthController).OnApplyDamageByPlayer += this.method_6;
				return;
			}
			if (!flag)
			{
				this.unallowedPlayers.Add(player);
				this.allPlayersInZone.Add(player);
				return;
			}
			if (!this.method_4(radioTransmitterRecodableComponent.Handler))
			{
				this.unallowedPlayers.Add(player);
				Action<string, bool> action = LighthouseTraderZone.action_0;
				if (action != null)
				{
					action(player.ProfileId, false);
				}
			}
			else
			{
				this.allowedPlayers.Add(player);
				radioTransmitterRecodableComponent.OnRadioTransmitterStatusChanged += this.method_9;
				(player.HealthController as ActiveHealthController).OnApplyDamageByPlayer += this.method_6;
				Action<string, bool> action2 = LighthouseTraderZone.action_0;
				if (action2 != null)
				{
					action2(player.ProfileId, true);
				}
			}
			this.allPlayersInZone.Add(player);
		}

		// Token: 0x0600E294 RID: 58004 RVA: 0x0059E8DC File Offset: 0x0059CADC
		public override void RemovePlayer(Player player)
		{
			player.OnPlayerDead -= this.method_7;
			RadioTransmitterRecodableComponent radioTransmitterRecodableComponent;
			player.RecodableItemsHandler.TryToGetRecodableComponent<RadioTransmitterRecodableComponent>(out radioTransmitterRecodableComponent);
			if (this.allowedPlayers.Contains(player))
			{
				this.allowedPlayers.Remove(player);
				if (radioTransmitterRecodableComponent != null)
				{
					radioTransmitterRecodableComponent.OnRadioTransmitterStatusChanged -= this.method_9;
				}
				(player.HealthController as ActiveHealthController).OnApplyDamageByPlayer -= this.method_6;
			}
			else
			{
				this.unallowedPlayers.Remove(player);
			}
			this.allPlayersInZone.Remove(player);
		}

		// Token: 0x0600E295 RID: 58005 RVA: 0x0059E974 File Offset: 0x0059CB74
		public bool method_5(Player player)
		{
			if (player.IsAI)
			{
				WildSpawnType[] array = this.wildSpawnType_0;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == player.AIData.BotOwner.Profile.Info.Settings.Role)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600E296 RID: 58006 RVA: 0x0059E9CC File Offset: 0x0059CBCC
		public void method_6(Player victim, IPlayer agressor)
		{
			if (victim == null || agressor == null)
			{
				return;
			}
			if (agressor.IsAI && this.method_5((Player)agressor))
			{
				return;
			}
			if (victim.IsAgressorInLighthouseTraderZone)
			{
				return;
			}
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(agressor.ProfileId);
			RadioTransmitterRecodableComponent radioTransmitterRecodableComponent;
			if (!alivePlayerByProfileID.RecodableItemsHandler.TryToGetRecodableComponent<RadioTransmitterRecodableComponent>(out radioTransmitterRecodableComponent))
			{
				return;
			}
			alivePlayerByProfileID.IsAgressorInLighthouseTraderZone = true;
			radioTransmitterRecodableComponent.Handler.OnGetRadioTransmitterStatusFromClient();
		}

		// Token: 0x0600E297 RID: 58007 RVA: 0x0059EA3C File Offset: 0x0059CC3C
		public void method_7(Player player, IPlayer lastAgressor, DamageInfoStruct damage, EBodyPart part)
		{
			if (lastAgressor != null)
			{
				if (player == lastAgressor)
				{
					return;
				}
				if (lastAgressor.IsAI)
				{
					return;
				}
				RadioTransmitterRecodableComponent radioTransmitterRecodableComponent;
				bool flag = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(lastAgressor.ProfileId).RecodableItemsHandler.TryToGetRecodableComponent<RadioTransmitterRecodableComponent>(out radioTransmitterRecodableComponent);
				RadioTransmitterRecodableComponent radioTransmitterRecodableComponent2;
				if (!player.RecodableItemsHandler.TryToGetRecodableComponent<RadioTransmitterRecodableComponent>(out radioTransmitterRecodableComponent2) || player.IsAgressorInLighthouseTraderZone)
				{
					if (this.method_5(player) && radioTransmitterRecodableComponent != null)
					{
						radioTransmitterRecodableComponent.Handler.SetEncoded(false);
					}
					this.RemovePlayer(player);
					return;
				}
				if (flag)
				{
					RadioTransmitterHandlerClass handler = radioTransmitterRecodableComponent.Handler;
					RadioTransmitterHandlerClass handler2 = radioTransmitterRecodableComponent2.Handler;
					bool flag2 = handler2.Status == RadioTransmitterStatus.Green;
					if (player.GroupId == lastAgressor.GroupId)
					{
						flag2 |= (handler2.Status == RadioTransmitterStatus.Yellow);
					}
					if (flag2)
					{
						handler.SetEncoded(false);
					}
				}
			}
			this.RemovePlayer(player);
		}

		// Token: 0x0600E298 RID: 58008 RVA: 0x0020EB4D File Offset: 0x0020CD4D
		public void method_8()
		{
			this.method_11();
		}

		// Token: 0x0600E299 RID: 58009 RVA: 0x0020EB55 File Offset: 0x0020CD55
		public void method_9(RadioTransmitterStatus newStatus)
		{
			this.method_11();
		}

		// Token: 0x0600E29A RID: 58010 RVA: 0x0059EB08 File Offset: 0x0059CD08
		public void method_10()
		{
			this.allowedPlayers.Clear();
			this.unallowedPlayers.Clear();
			foreach (Player player in this.allPlayersInZone)
			{
				if (player.HealthController.IsAlive)
				{
					RadioTransmitterRecodableComponent radioTransmitterRecodableComponent;
					if (this.method_5(player))
					{
						this.allowedPlayers.Add(player);
					}
					else if (player.RecodableItemsHandler.TryToGetRecodableComponent<RadioTransmitterRecodableComponent>(out radioTransmitterRecodableComponent) && radioTransmitterRecodableComponent.Handler.Status == RadioTransmitterStatus.Green)
					{
						this.allowedPlayers.Add(player);
						Action<string, bool> action = LighthouseTraderZone.action_0;
						if (action != null)
						{
							action(player.ProfileId, true);
						}
					}
					else
					{
						this.unallowedPlayers.Add(player);
						Action<string, bool> action2 = LighthouseTraderZone.action_0;
						if (action2 != null)
						{
							action2(player.ProfileId, false);
						}
					}
				}
			}
		}

		// Token: 0x0600E29B RID: 58011 RVA: 0x0020EB5D File Offset: 0x0020CD5D
		public void method_11()
		{
			this.method_10();
		}

		// Token: 0x0400AB2E RID: 43822
		private PhysicsTriggerHandler physicsTriggerHandler_0;

		// Token: 0x0400AB2F RID: 43823
		[CompilerGenerated]
		private static Action<string, bool> action_0;

		// Token: 0x0400AB30 RID: 43824
		private EquipmentSlot[] equipmentSlot_0 = new EquipmentSlot[]
		{
			EquipmentSlot.Pockets
		};

		// Token: 0x0400AB31 RID: 43825
		private WildSpawnType[] wildSpawnType_0 = new WildSpawnType[]
		{
			WildSpawnType.bossZryachiy,
			WildSpawnType.followerZryachiy
		};

		// Token: 0x0400AB32 RID: 43826
		[CompilerGenerated]
		private readonly string string_0;
	}
}
