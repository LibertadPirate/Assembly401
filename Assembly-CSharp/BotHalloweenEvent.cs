using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.GlobalEvents;
using UnityEngine;

// Token: 0x02000572 RID: 1394
public class BotHalloweenEvent
{
	// Token: 0x170007A4 RID: 1956
	// (get) Token: 0x06002CF4 RID: 11508 RVA: 0x001949A3 File Offset: 0x00192BA3
	public HashSet<int> PlayersIdsToKill { get; } = new HashSet<int>();

	// Token: 0x170007A5 RID: 1957
	// (get) Token: 0x06002CF5 RID: 11509 RVA: 0x00328FBC File Offset: 0x003271BC
	public AIPlaceInfoHalloweenCircle TargetCircle
	{
		get
		{
			if (this.TargetCircle_1 != null)
			{
				return this.TargetCircle_1;
			}
			List<AIPlaceInfoHalloweenCircle> list = new List<AIPlaceInfoHalloweenCircle>();
			foreach (AIPlaceInfo aiplaceInfo in this.PlacesInfo.Places)
			{
				AIPlaceInfoHalloweenCircle aiplaceInfoHalloweenCircle = aiplaceInfo.InfoLogicAllEnemy as AIPlaceInfoHalloweenCircle;
				if (aiplaceInfoHalloweenCircle != null && aiplaceInfoHalloweenCircle.CastPoints.Count > 0)
				{
					list.Add(aiplaceInfoHalloweenCircle);
				}
			}
			if (list.Count > 0)
			{
				this.TargetCircle_1 = list.RandomElement<AIPlaceInfoHalloweenCircle>();
				this.ToCircle = Mathf.Min(this.ToCircle, this.TargetCircle_1.CastPoints.Count);
				if (this.ToCircle <= 0)
				{
					return null;
				}
			}
			if (this.TargetCircle_1 == null)
			{
				return null;
			}
			return this.TargetCircle_1;
		}
	}

	// Token: 0x06002CF6 RID: 11510 RVA: 0x003290A4 File Offset: 0x003272A4
	public BotHalloweenEvent(BotsEventsController allEvents, BotSpawner spawner, AIPlaceInfoHolder placesInfo)
	{
		this.AllEvents = allEvents;
		this.Spawner = spawner;
		this.PlacesInfo = placesInfo;
		if (Singleton<BackendConfigSettingsClass>.Instantiated)
		{
			this.EventTime = Singleton<BackendConfigSettingsClass>.Instance.EventSettings.EventTime;
		}
		if (this.Spawner != null)
		{
			this.Spawner.BotGame.BotsController.Bots.OnBotRemove += this.method_0;
		}
	}

	// Token: 0x06002CF7 RID: 11511 RVA: 0x001949AB File Offset: 0x00192BAB
	public void method_0(BotOwner obj)
	{
		if (this.IsEventRaised)
		{
			return;
		}
		if (obj.Profile.Info.Settings.Role == WildSpawnType.sectactPriestEvent)
		{
			this.CheckOnSectantsCount();
		}
	}

	// Token: 0x06002CF8 RID: 11512 RVA: 0x00329144 File Offset: 0x00327344
	public void StartRitual()
	{
		if (this.RitualStarted)
		{
			return;
		}
		this.RitualStarted = true;
		this.EndSummon = Time.time + (float)this.EventTime;
		this.Spawner.BotGame.BotsController.AiTaskManager.RegisterDelayedTask((float)this.EventTime, new Action(this.method_2));
		GlobalEventHandlerClass.Instance.CreateCommonEvent<HalloweenSummonStartedEvent>().Invoke(this.TargetCircle.CenterPoint.position);
	}

	// Token: 0x06002CF9 RID: 11513 RVA: 0x001949D5 File Offset: 0x00192BD5
	public void AddToKill(IPlayer player)
	{
		this.PlayersIdsToKill.Add(player.Id);
		this.PlayersProfilesIdsToKill.Add(player.ProfileId);
	}

	// Token: 0x06002CFA RID: 11514 RVA: 0x001949FB File Offset: 0x00192BFB
	public void PeaceZryachiyKilled()
	{
		this.method_1();
	}

	// Token: 0x06002CFB RID: 11515 RVA: 0x00194A03 File Offset: 0x00192C03
	public void method_1()
	{
		Singleton<BotEventHandler>.Instance.AnyEvent("ZryachiyPeaceKill");
		GlobalEventHandlerClass.Instance.CreateCommonEvent<HalloweenSyncStateEvent>().Invoke(EEventState.Started);
	}

	// Token: 0x06002CFC RID: 11516 RVA: 0x003291C4 File Offset: 0x003273C4
	public void RitualCompleted()
	{
		Singleton<BotEventHandler>.Instance.AnyEvent("SummonComplete");
		GlobalEventHandlerClass.Instance.CreateCommonEvent<HalloweenSyncStateEvent>().Invoke(EEventState.SummonSuccess);
		this.Spawner.ActivateBotsWithoutWave(this.Spawner.MaxBots / 2, new BotProfileDataClass(EPlayerSide.Savage, WildSpawnType.assault, BotDifficulty.normal, 0f, null, false)).HandleExceptions();
		this.AllEvents.ForceAttackEvent.ExternalStart();
	}

	// Token: 0x06002CFD RID: 11517 RVA: 0x00194A24 File Offset: 0x00192C24
	public void RitualFail()
	{
		Singleton<BotEventHandler>.Instance.AnyEvent("SummonFail");
		GlobalEventHandlerClass.Instance.CreateCommonEvent<HalloweenSyncStateEvent>().Invoke(EEventState.SummonFailed);
	}

	// Token: 0x06002CFE RID: 11518 RVA: 0x00194A45 File Offset: 0x00192C45
	public void UpdateFromBoss()
	{
		if (!this.RitualStarted)
		{
			return;
		}
		if (!this.IsEventRaised && this.EndSummon < Time.time)
		{
			this.method_2();
		}
	}

	// Token: 0x06002CFF RID: 11519 RVA: 0x0032922C File Offset: 0x0032742C
	public void method_2()
	{
		if (this.IsEventRaised)
		{
			return;
		}
		UnityEngine.Object x = this.Spawner.BotGame.BotsController.Bots.BotOwners.FirstOrDefault(new Func<BotOwner, bool>(BotHalloweenEvent.Class341.class341_0.method_0));
		this.IsEventRaised = true;
		if (x == null)
		{
			this.RitualFail();
			return;
		}
		this.RitualCompleted();
	}

	// Token: 0x06002D00 RID: 11520 RVA: 0x00194A6B File Offset: 0x00192C6B
	public void FirstContact()
	{
		if (this.FirstContact)
		{
			return;
		}
		this.FirstContact = true;
		Singleton<BotEventHandler>.Instance.AnyEvent("HalloweenFirstContact");
	}

	// Token: 0x06002D01 RID: 11521 RVA: 0x00194A8C File Offset: 0x00192C8C
	public void KillFirstSectant()
	{
		if (this.FirstKill)
		{
			return;
		}
		this.FirstKill = true;
		Singleton<BotEventHandler>.Instance.AnyEvent("HalloweenFirstKill");
	}

	// Token: 0x06002D02 RID: 11522 RVA: 0x00194AAD File Offset: 0x00192CAD
	public void SetupGroup(int ownerGroupId)
	{
		if (this.OwnerSectantGroup <= 0)
		{
			this.OwnerSectantGroup = ownerGroupId;
		}
	}

	// Token: 0x06002D03 RID: 11523 RVA: 0x00194ABF File Offset: 0x00192CBF
	public bool IsMyGroup(int ownerGroupId)
	{
		return this.OwnerSectantGroup <= 0 || this.OwnerSectantGroup == ownerGroupId;
	}

	// Token: 0x06002D04 RID: 11524 RVA: 0x0032929C File Offset: 0x0032749C
	public void CheckOnSectantsCount()
	{
		if (!(this.Spawner.BotGame.BotsController.Bots.BotOwners.FirstOrDefault(new Func<BotOwner, bool>(BotHalloweenEvent.Class341.class341_0.method_1)) != null))
		{
			this.IsEventRaised = true;
			this.RitualFail();
		}
	}

	// Token: 0x06002D05 RID: 11525 RVA: 0x00194AD5 File Offset: 0x00192CD5
	public void Dispose()
	{
		this.Spawner.BotGame.BotsController.Bots.OnBotRemove -= this.method_0;
	}

	// Token: 0x04002413 RID: 9235
	public const string ZRYACHIY_PEAACE_KILL = "ZryachiyPeaceKill";

	// Token: 0x04002414 RID: 9236
	public const string ZRYACHIY_SUMMON_COMPLETE = "SummonComplete";

	// Token: 0x04002415 RID: 9237
	public const string ZRYACHIY_SUMMON_FAIL = "SummonFail";

	// Token: 0x04002416 RID: 9238
	public const string FIRST_CONTACT = "HalloweenFirstContact";

	// Token: 0x04002417 RID: 9239
	public const string FIRST_KILL = "HalloweenFirstKill";

	// Token: 0x04002418 RID: 9240
	public const int CULTIST_ANIMATION_LAYER = 17;

	// Token: 0x04002419 RID: 9241
	public int ToCircle = 3;

	// Token: 0x0400241A RID: 9242
	public bool IsEventRaised;

	// Token: 0x0400241B RID: 9243
	[NonSerialized]
	public BotsEventsController AllEvents;

	// Token: 0x0400241C RID: 9244
	[NonSerialized]
	public BotSpawner Spawner;

	// Token: 0x0400241D RID: 9245
	[NonSerialized]
	public AIPlaceInfoHolder PlacesInfo;

	// Token: 0x0400241E RID: 9246
	[NonSerialized]
	public int EventTime = 120;

	// Token: 0x0400241F RID: 9247
	[NonSerialized]
	public AIPlaceInfoHalloweenCircle TargetCircle_1;

	// Token: 0x04002420 RID: 9248
	[NonSerialized]
	public bool RitualStarted;

	// Token: 0x04002421 RID: 9249
	[NonSerialized]
	public float EndSummon;

	// Token: 0x04002422 RID: 9250
	[NonSerialized]
	public bool FirstContact;

	// Token: 0x04002423 RID: 9251
	[NonSerialized]
	public bool FirstKill;

	// Token: 0x04002424 RID: 9252
	[NonSerialized]
	public int OwnerSectantGroup = -1;

	// Token: 0x04002426 RID: 9254
	public HashSet<string> PlayersProfilesIdsToKill = new HashSet<string>();

	// Token: 0x02002359 RID: 9049
	[CompilerGenerated]
	[Serializable]
	public class Class341
	{
		// Token: 0x06011086 RID: 69766 RVA: 0x0023142D File Offset: 0x0022F62D
		public bool method_0(BotOwner x)
		{
			return x.Profile.Info.Settings.Role == WildSpawnType.sectactPriestEvent;
		}

		// Token: 0x06011087 RID: 69767 RVA: 0x00231448 File Offset: 0x0022F648
		public bool method_1(BotOwner x)
		{
			return x.Profile.Info.Settings.Role == WildSpawnType.sectactPriestEvent && x.HealthController.IsAlive;
		}

		// Token: 0x0400D3FF RID: 54271
		public static readonly BotHalloweenEvent.Class341 class341_0 = new BotHalloweenEvent.Class341();

		// Token: 0x0400D400 RID: 54272
		public static Func<BotOwner, bool> func_0;

		// Token: 0x0400D401 RID: 54273
		public static Func<BotOwner, bool> func_1;
	}
}
