using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.UI;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001016 RID: 4118
public class LocalGameTransitControllerClass : TransitInteractionControllerAbstractClass
{
	// Token: 0x06007F91 RID: 32657 RVA: 0x00474D2C File Offset: 0x00472F2C
	public LocalGameTransitControllerClass(BackendConfigSettingsClass.TransitSettingsClass settings, LocationSettingsClass.Location.TransitParameters[] parameters, Profile profile, LocalRaidSettings localRaidSettings)
	{
		LocalGameTransitControllerClass.Class1182 @class = new LocalGameTransitControllerClass.Class1182();
		base..ctor(settings, parameters);
		@class.LocalGameTransitControllerClass = this;
		this.LocalRaidSettings_0 = localRaidSettings;
		this.OnPlayerEnter = (Action<TransitPoint, Player>)Delegate.Combine(this.OnPlayerEnter, new Action<TransitPoint, Player>(this.method_20));
		this.OnPlayerExit = (Action<TransitPoint, Player>)Delegate.Combine(this.OnPlayerExit, new Action<TransitPoint, Player>(this.method_21));
		string[] array = localRaidSettings.transition.visitedLocations.EmptyIfNull<string>().Append(localRaidSettings.location).ToArray<string>();
		string text = string.Empty;
		text = array.Aggregate(text, new Func<string, string, string>(LocalGameTransitControllerClass.Class1181.class1181_0.method_0));
		Debug.LogError(string.Concat(new string[]
		{
			"[Transit] ",
			string.Format("Flag:{0}, ", localRaidSettings.transition.transitionType),
			"RaidId:",
			localRaidSettings.transition.transitionRaidId,
			", ",
			string.Format("Count:{0}, ", localRaidSettings.transition.transitionCount),
			"Locations:",
			text
		}));
		this.summonedTransits[profile.Id] = new TransitDataClass(localRaidSettings.transition.transitionRaidId, localRaidSettings.transition.transitionCount, array, localRaidSettings.transition.transitionType.HasFlagNoBox(ELocationTransition.Event));
		base.TransferItemsController.InitItemControllerServer("656f0f98d80a697f855d34b1", "BTR");
		@class.player = GamePlayerOwner.MyPlayer;
		if (@class.player == null)
		{
			return;
		}
		@class.player.InventoryController.AddItemEvent += this.method_19;
		this.CompositeDisposableClass.AddDisposable(new Action(@class.method_0));
	}

	// Token: 0x06007F92 RID: 32658 RVA: 0x00474F14 File Offset: 0x00473114
	public void method_19(GEventArgs2 addItemEventArgs)
	{
		Player myPlayer = GamePlayerOwner.MyPlayer;
		if (myPlayer == null)
		{
			return;
		}
		this.List_0.Clear();
		foreach (TransitPoint transitPoint in this.HashSet_0)
		{
			string text;
			if (base.method_11(myPlayer, transitPoint.parameters.id, out text))
			{
				this.List_0.Add(transitPoint);
			}
		}
		foreach (TransitPoint item in this.List_0)
		{
			this.HashSet_0.Remove(item);
		}
		if (this.List_0.Count <= 0)
		{
			return;
		}
		base.method_8(this.List_0, myPlayer, false);
	}

	// Token: 0x06007F93 RID: 32659 RVA: 0x00475008 File Offset: 0x00473208
	public void UpdateTimers()
	{
		List<TransitPoint> list = new List<TransitPoint>();
		foreach (TransitPoint transitPoint in this.Dictionary_0.Values)
		{
			if (!base.method_7(transitPoint))
			{
				this.HashSet_0.Add(transitPoint);
			}
			else
			{
				list.Add(transitPoint);
			}
		}
		base.method_8(list, GamePlayerOwner.MyPlayer, false);
	}

	// Token: 0x06007F94 RID: 32660 RVA: 0x001CCF91 File Offset: 0x001CB191
	public void HandleExits()
	{
		base.method_2(this.Dictionary_0.Values, GamePlayerOwner.MyPlayer);
	}

	// Token: 0x06007F95 RID: 32661 RVA: 0x0047508C File Offset: 0x0047328C
	public override void Transit(TransitPoint point, int playersCount, string hash, Dictionary<string, ProfileKey> keys, Player player)
	{
		string location = point.parameters.location;
		ERaidMode eraidMode = ERaidMode.Local;
		TarkovApplication tarkovApplication;
		if (TarkovApplication.Exist(out tarkovApplication))
		{
			LocationSettingsClass.Location location2;
			eraidMode = ((!tarkovApplication.TryGetLocationById(location, out location2) || !location2.ForceOnlineRaidInPVE) ? ERaidMode.Local : ERaidMode.Online);
			tarkovApplication.transitionStatus = new TransitionStatusStruct(location, this.LocalRaidSettings_0.mode == ELocalMode.TRAINING, this.LocalRaidSettings_0.playerSide, eraidMode, this.LocalRaidSettings_0.timeVariant);
		}
		string value;
		if (base.method_11(player, point.parameters.id, out value))
		{
			foreach (Item item in player.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment))
			{
				if (item.Id.Equals(value))
				{
					InteractionsHandlerClass.Remove(item, player.InventoryController, false);
					break;
				}
			}
		}
		string profileId = player.ProfileId;
		AlreadyTransitDataClass value2 = new AlreadyTransitDataClass
		{
			hash = hash,
			playersCount = playersCount,
			ip = "",
			location = location,
			profiles = keys,
			transitionRaidId = this.summonedTransits[profileId].raidId,
			raidMode = eraidMode,
			side = ((player.Side == EPlayerSide.Savage) ? ESideType.Savage : ESideType.Pmc),
			dayTime = this.LocalRaidSettings_0.timeVariant
		};
		this.alreadyTransits.Add(profileId, value2);
		LocalGame localGame = Singleton<AbstractGame>.Instance as LocalGame;
		if (localGame != null)
		{
			localGame.Stop(profileId, ExitStatus.Transit, point.parameters.name, 0f);
		}
	}

	// Token: 0x06007F96 RID: 32662 RVA: 0x00475234 File Offset: 0x00473434
	public override void InteractWithTransit(Player player, TransitInteractionPacketStruct packet)
	{
		base.method_18(player);
		this.transitPlayers.Add(player.ProfileId, player.Id);
		this.profileKeys[player.ProfileId] = packet.keyId;
		this.Dictionary_0[packet.pointId].GroupEnter(player);
		ExfiltrationControllerClass.Instance.BannedPlayers.Add(player.Id);
		ExfiltrationControllerClass.Instance.CancelExtractionForPlayer(player);
		ExfiltrationControllerClass.Instance.DisableExitsInteraction();
	}

	// Token: 0x06007F97 RID: 32663 RVA: 0x004752B8 File Offset: 0x004734B8
	public override void Sizes(Dictionary<int, byte> sizes)
	{
		foreach (KeyValuePair<int, byte> keyValuePair in sizes)
		{
			int num;
			byte b;
			keyValuePair.Deconstruct(out num, out b);
			byte size = b;
			MonoBehaviourSingleton<GameUI>.Instance.LocationTransitGroupSize.Display();
			MonoBehaviourSingleton<GameUI>.Instance.LocationTransitGroupSize.Show((int)size);
		}
	}

	// Token: 0x06007F98 RID: 32664 RVA: 0x00475330 File Offset: 0x00473530
	public override void Timers(int pointId, Dictionary<int, ushort> timers)
	{
		foreach (KeyValuePair<int, ushort> keyValuePair in timers)
		{
			int num;
			ushort num2;
			keyValuePair.Deconstruct(out num, out num2);
			ushort num3 = num2;
			base.method_12(pointId);
			MonoBehaviourSingleton<GameUI>.Instance.LocationTransitTimerPanel.Display();
			MonoBehaviourSingleton<GameUI>.Instance.LocationTransitTimerPanel.Show((float)num3, null);
		}
	}

	// Token: 0x06007F99 RID: 32665 RVA: 0x004753B0 File Offset: 0x004735B0
	public void method_20([NotNull] TransitPoint point, [NotNull] Player player)
	{
		string text;
		if (!base.method_11(player, point.parameters.id, out text))
		{
			base.method_13();
			return;
		}
		if (!this.transitPlayers.ContainsKey(player.ProfileId))
		{
			base.TransferItemsController.InitPlayerStash(player);
			LocalPlayer localPlayer = player as LocalPlayer;
			if (localPlayer != null)
			{
				localPlayer.UpdateBtrTraderServiceData().HandleExceptions();
			}
			base.method_14(point.parameters.id, player, base.method_17());
			return;
		}
		this.Dictionary_0[point.parameters.id].GroupEnter(player);
	}

	// Token: 0x06007F9A RID: 32666 RVA: 0x001CCFA9 File Offset: 0x001CB1A9
	public void method_21([NotNull] TransitPoint point, [NotNull] Player player)
	{
		if (this.transitPlayers.ContainsKey(player.ProfileId))
		{
			point.GroupExit(player);
		}
		base.method_18(player);
	}

	// Token: 0x06007F9B RID: 32667 RVA: 0x00475444 File Offset: 0x00473644
	public override void Dispose()
	{
		base.Dispose();
		this.OnPlayerEnter = (Action<TransitPoint, Player>)Delegate.Remove(this.OnPlayerEnter, new Action<TransitPoint, Player>(this.method_20));
		this.OnPlayerExit = (Action<TransitPoint, Player>)Delegate.Remove(this.OnPlayerExit, new Action<TransitPoint, Player>(this.method_21));
	}

	// Token: 0x04006BE2 RID: 27618
	[NonSerialized]
	public LocalRaidSettings LocalRaidSettings_0;

	// Token: 0x02002964 RID: 10596
	[CompilerGenerated]
	[Serializable]
	public class Class1181
	{
		// Token: 0x060122A8 RID: 74408 RVA: 0x0023D9C0 File Offset: 0x0023BBC0
		public string method_0(string current, string location)
		{
			return current + location + " -> ";
		}

		// Token: 0x0400ECFF RID: 60671
		public static readonly LocalGameTransitControllerClass.Class1181 class1181_0 = new LocalGameTransitControllerClass.Class1181();

		// Token: 0x0400ED00 RID: 60672
		public static Func<string, string, string> func_0;
	}

	// Token: 0x02002965 RID: 10597
	[CompilerGenerated]
	public class Class1182
	{
		// Token: 0x060122AA RID: 74410 RVA: 0x0023D9D6 File Offset: 0x0023BBD6
		public void method_0()
		{
			this.player.InventoryController.AddItemEvent -= this.LocalGameTransitControllerClass.method_19;
		}

		// Token: 0x0400ED01 RID: 60673
		public LocalGameTransitControllerClass LocalGameTransitControllerClass;

		// Token: 0x0400ED02 RID: 60674
		public Player player;
	}
}
