using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000432 RID: 1074
public class BotFriendChecker : GClass429
{
	// Token: 0x060022EF RID: 8943 RVA: 0x0030408C File Offset: 0x0030228C
	public BotFriendChecker(BotOwner owner, GClass412 botsConnections) : base(owner)
	{
		this.BotsConnections = botsConnections;
		this.ChancesNoEat = new GClass1881<EBotFriendAction>(new KeyValuePair<EBotFriendAction, float>[]
		{
			new KeyValuePair<EBotFriendAction, float>(EBotFriendAction.Tilt, 1f),
			new KeyValuePair<EBotFriendAction, float>(EBotFriendAction.Aiming, 1f),
			new KeyValuePair<EBotFriendAction, float>(EBotFriendAction.Sign, 1f),
			new KeyValuePair<EBotFriendAction, float>(EBotFriendAction.Look, 1f),
			new KeyValuePair<EBotFriendAction, float>(EBotFriendAction.WatchSecondWeapon, 1f),
			new KeyValuePair<EBotFriendAction, float>(EBotFriendAction.DoNothing, 1f)
		});
		this.ChancesTotal = new GClass1881<EBotFriendAction>(new KeyValuePair<EBotFriendAction, float>[]
		{
			new KeyValuePair<EBotFriendAction, float>(EBotFriendAction.Eat, 1f),
			new KeyValuePair<EBotFriendAction, float>(EBotFriendAction.Aiming, 1f),
			new KeyValuePair<EBotFriendAction, float>(EBotFriendAction.Tilt, 1f),
			new KeyValuePair<EBotFriendAction, float>(EBotFriendAction.Sign, 1f),
			new KeyValuePair<EBotFriendAction, float>(EBotFriendAction.Look, 1f),
			new KeyValuePair<EBotFriendAction, float>(EBotFriendAction.WatchSecondWeapon, 1f),
			new KeyValuePair<EBotFriendAction, float>(EBotFriendAction.DoNothing, 1f)
		});
	}

	// Token: 0x060022F0 RID: 8944 RVA: 0x003041D0 File Offset: 0x003023D0
	public void ManualUpdate()
	{
		if (this.NextTimeCheck < Time.time)
		{
			this.NextTimeCheck = Time.time + 1f;
			GClass413 closest = this.BotsConnections.GetClosest(this.BotOwner_0);
			if (closest != null && closest.Dist < this.DistToBeClose && closest.CanDoSign())
			{
				Vector3 b = Vector3.up * 1.5f;
				Vector3 start = closest.Person1.Position + b;
				Vector3 end = closest.Person2.Position + b;
				if (!Physics.Linecast(start, end, LayerMaskClass.HighPolyWithTerrainMaskAI))
				{
					EBotFriendAction ebotFriendAction = (this.BotOwner_0.EatDrinkData.HaveEat() ? this.ChancesTotal : this.ChancesNoEat).Random();
					if (closest.Dist > 1f)
					{
						switch (ebotFriendAction)
						{
						case EBotFriendAction.Tilt:
							if (closest.Dist < 50f)
							{
								this.BotOwner_0.FriendlyTilt.StartTilt(closest);
							}
							break;
						case EBotFriendAction.Sign:
							if (closest.Dist < 20f)
							{
								this.BotOwner_0.PeacefulActions.StartDo(closest);
							}
							break;
						case EBotFriendAction.Eat:
							if (closest.Dist < 50f)
							{
								this.BotOwner_0.EatDrinkData.StartDo(closest);
							}
							break;
						case EBotFriendAction.Aiming:
							if (closest.Dist < 50f)
							{
								this.BotOwner_0.PeaceHardAim.StartAim(closest);
							}
							break;
						case EBotFriendAction.Look:
							if (closest.Dist < 50f)
							{
								this.BotOwner_0.PeaceLook.StartLook(closest);
							}
							break;
						case EBotFriendAction.WatchSecondWeapon:
							if (closest.Dist < 50f)
							{
								this.BotOwner_0.SecondWeaponData.StartDo(closest);
							}
							break;
						}
					}
					this.NextTimeCheck = Time.time + LocalBotSettingsProviderClass.Core.PERIOD_NEXT_HELLO_ACTION_SEC;
				}
			}
		}
	}

	// Token: 0x040018DE RID: 6366
	[NonSerialized]
	public const float DIST_TO_AIM = 50f;

	// Token: 0x040018DF RID: 6367
	[NonSerialized]
	public const float DIST_TO_LOOK = 50f;

	// Token: 0x040018E0 RID: 6368
	[NonSerialized]
	public const float DIST_TO_EAT = 50f;

	// Token: 0x040018E1 RID: 6369
	[NonSerialized]
	public const float DIST_TO_GESTUS = 20f;

	// Token: 0x040018E2 RID: 6370
	[NonSerialized]
	public const float DIST_TO_TILT = 50f;

	// Token: 0x040018E3 RID: 6371
	[NonSerialized]
	public const float DIST_TO_WATCH_WEAPON = 50f;

	// Token: 0x040018E4 RID: 6372
	[NonSerialized]
	public float DistToBeClose = Mathf.Max(new float[]
	{
		20f,
		50f,
		50f,
		50f
	});

	// Token: 0x040018E5 RID: 6373
	[NonSerialized]
	public GClass412 BotsConnections;

	// Token: 0x040018E6 RID: 6374
	[NonSerialized]
	public float NextTimeCheck;

	// Token: 0x040018E7 RID: 6375
	[NonSerialized]
	public GClass1881<EBotFriendAction> ChancesNoEat;

	// Token: 0x040018E8 RID: 6376
	[NonSerialized]
	public GClass1881<EBotFriendAction> ChancesTotal;
}
