using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.GlobalEvents.ArtilleryShellingEcents;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x0200059C RID: 1436
public class BotEventHandler : Singleton<BotEventHandler>
{
	// Token: 0x06002EC5 RID: 11973 RVA: 0x0032E5B4 File Offset: 0x0032C7B4
	public BotEventHandler()
	{
		GlobalEventHandlerClass.Instance.SubscribeOnEvent<FirstShellingExplosionZoneEvent>(new Action<FirstShellingExplosionZoneEvent>(this.method_0));
		GlobalEventHandlerClass.Instance.SubscribeOnEvent<LastShellingExplosionZoneEvent>(new Action<LastShellingExplosionZoneEvent>(this.method_1));
	}

	// Token: 0x14000075 RID: 117
	// (add) Token: 0x06002EC6 RID: 11974 RVA: 0x0032E61C File Offset: 0x0032C81C
	// (remove) Token: 0x06002EC7 RID: 11975 RVA: 0x0032E654 File Offset: 0x0032C854
	public event BotEventHandler.GDelegate27 OnSoundPlayed
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate27 gdelegate = this.gdelegate27_0;
			BotEventHandler.GDelegate27 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate27 value2 = (BotEventHandler.GDelegate27)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate27>(ref this.gdelegate27_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate27 gdelegate = this.gdelegate27_0;
			BotEventHandler.GDelegate27 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate27 value2 = (BotEventHandler.GDelegate27)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate27>(ref this.gdelegate27_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000076 RID: 118
	// (add) Token: 0x06002EC8 RID: 11976 RVA: 0x0032E68C File Offset: 0x0032C88C
	// (remove) Token: 0x06002EC9 RID: 11977 RVA: 0x0032E6C4 File Offset: 0x0032C8C4
	public event BotEventHandler.GDelegate20 OnKill
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate20 gdelegate = this.gdelegate20_0;
			BotEventHandler.GDelegate20 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate20 value2 = (BotEventHandler.GDelegate20)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate20>(ref this.gdelegate20_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate20 gdelegate = this.gdelegate20_0;
			BotEventHandler.GDelegate20 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate20 value2 = (BotEventHandler.GDelegate20)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate20>(ref this.gdelegate20_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000077 RID: 119
	// (add) Token: 0x06002ECA RID: 11978 RVA: 0x0032E6FC File Offset: 0x0032C8FC
	// (remove) Token: 0x06002ECB RID: 11979 RVA: 0x0032E734 File Offset: 0x0032C934
	public event BotEventHandler.GDelegate14 OnHardAimDelegate
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate14 gdelegate = this.gdelegate14_0;
			BotEventHandler.GDelegate14 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate14 value2 = (BotEventHandler.GDelegate14)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate14>(ref this.gdelegate14_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate14 gdelegate = this.gdelegate14_0;
			BotEventHandler.GDelegate14 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate14 value2 = (BotEventHandler.GDelegate14)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate14>(ref this.gdelegate14_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000078 RID: 120
	// (add) Token: 0x06002ECC RID: 11980 RVA: 0x0032E76C File Offset: 0x0032C96C
	// (remove) Token: 0x06002ECD RID: 11981 RVA: 0x0032E7A4 File Offset: 0x0032C9A4
	public event BotEventHandler.GDelegate19 OnGrenadeThrow
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate19 gdelegate = this.gdelegate19_0;
			BotEventHandler.GDelegate19 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate19 value2 = (BotEventHandler.GDelegate19)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate19>(ref this.gdelegate19_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate19 gdelegate = this.gdelegate19_0;
			BotEventHandler.GDelegate19 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate19 value2 = (BotEventHandler.GDelegate19)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate19>(ref this.gdelegate19_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000079 RID: 121
	// (add) Token: 0x06002ECE RID: 11982 RVA: 0x0032E7DC File Offset: 0x0032C9DC
	// (remove) Token: 0x06002ECF RID: 11983 RVA: 0x0032E814 File Offset: 0x0032CA14
	public event BotEventHandler.GDelegate13 OnQETilt
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate13 gdelegate = this.gdelegate13_0;
			BotEventHandler.GDelegate13 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate13 value2 = (BotEventHandler.GDelegate13)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate13>(ref this.gdelegate13_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate13 gdelegate = this.gdelegate13_0;
			BotEventHandler.GDelegate13 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate13 value2 = (BotEventHandler.GDelegate13)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate13>(ref this.gdelegate13_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x1400007A RID: 122
	// (add) Token: 0x06002ED0 RID: 11984 RVA: 0x0032E84C File Offset: 0x0032CA4C
	// (remove) Token: 0x06002ED1 RID: 11985 RVA: 0x0032E884 File Offset: 0x0032CA84
	public event BotEventHandler.GDelegate17 OnGrenadeExplosive
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate17 gdelegate = this.gdelegate17_0;
			BotEventHandler.GDelegate17 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate17 value2 = (BotEventHandler.GDelegate17)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate17>(ref this.gdelegate17_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate17 gdelegate = this.gdelegate17_0;
			BotEventHandler.GDelegate17 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate17 value2 = (BotEventHandler.GDelegate17)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate17>(ref this.gdelegate17_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x1400007B RID: 123
	// (add) Token: 0x06002ED2 RID: 11986 RVA: 0x0032E8BC File Offset: 0x0032CABC
	// (remove) Token: 0x06002ED3 RID: 11987 RVA: 0x0032E8F4 File Offset: 0x0032CAF4
	public event BotEventHandler.GDelegate18 OnRocketExplosive
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate18 gdelegate = this.gdelegate18_0;
			BotEventHandler.GDelegate18 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate18 value2 = (BotEventHandler.GDelegate18)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate18>(ref this.gdelegate18_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate18 gdelegate = this.gdelegate18_0;
			BotEventHandler.GDelegate18 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate18 value2 = (BotEventHandler.GDelegate18)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate18>(ref this.gdelegate18_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x1400007C RID: 124
	// (add) Token: 0x06002ED4 RID: 11988 RVA: 0x0032E92C File Offset: 0x0032CB2C
	// (remove) Token: 0x06002ED5 RID: 11989 RVA: 0x0032E964 File Offset: 0x0032CB64
	public event Action<Vector3> OnBodyBotDead
	{
		[CompilerGenerated]
		add
		{
			Action<Vector3> action = this.action_0;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				Action<Vector3> value2 = (Action<Vector3>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Vector3> action = this.action_0;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				Action<Vector3> value2 = (Action<Vector3>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400007D RID: 125
	// (add) Token: 0x06002ED6 RID: 11990 RVA: 0x0032E99C File Offset: 0x0032CB9C
	// (remove) Token: 0x06002ED7 RID: 11991 RVA: 0x0032E9D4 File Offset: 0x0032CBD4
	public event Action<Locomotive.ETravelState> OnTrainCome
	{
		[CompilerGenerated]
		add
		{
			Action<Locomotive.ETravelState> action = this.action_1;
			Action<Locomotive.ETravelState> action2;
			do
			{
				action2 = action;
				Action<Locomotive.ETravelState> value2 = (Action<Locomotive.ETravelState>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Locomotive.ETravelState>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Locomotive.ETravelState> action = this.action_1;
			Action<Locomotive.ETravelState> action2;
			do
			{
				action2 = action;
				Action<Locomotive.ETravelState> value2 = (Action<Locomotive.ETravelState>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Locomotive.ETravelState>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400007E RID: 126
	// (add) Token: 0x06002ED8 RID: 11992 RVA: 0x0032EA0C File Offset: 0x0032CC0C
	// (remove) Token: 0x06002ED9 RID: 11993 RVA: 0x0032EA44 File Offset: 0x0032CC44
	public event BotEventHandler.GDelegate24 OnPhraseSay
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate24 gdelegate = this.gdelegate24_0;
			BotEventHandler.GDelegate24 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate24 value2 = (BotEventHandler.GDelegate24)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate24>(ref this.gdelegate24_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate24 gdelegate = this.gdelegate24_0;
			BotEventHandler.GDelegate24 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate24 value2 = (BotEventHandler.GDelegate24)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate24>(ref this.gdelegate24_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x1400007F RID: 127
	// (add) Token: 0x06002EDA RID: 11994 RVA: 0x0032EA7C File Offset: 0x0032CC7C
	// (remove) Token: 0x06002EDB RID: 11995 RVA: 0x0032EAB4 File Offset: 0x0032CCB4
	public event BotEventHandler.GDelegate29 OnFlareDelegate
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate29 gdelegate = this.gdelegate29_0;
			BotEventHandler.GDelegate29 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate29 value2 = (BotEventHandler.GDelegate29)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate29>(ref this.gdelegate29_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate29 gdelegate = this.gdelegate29_0;
			BotEventHandler.GDelegate29 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate29 value2 = (BotEventHandler.GDelegate29)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate29>(ref this.gdelegate29_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000080 RID: 128
	// (add) Token: 0x06002EDC RID: 11996 RVA: 0x0032EAEC File Offset: 0x0032CCEC
	// (remove) Token: 0x06002EDD RID: 11997 RVA: 0x0032EB24 File Offset: 0x0032CD24
	public event BotEventHandler.GDelegate26 OnPlantTripwire
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate26 gdelegate = this.gdelegate26_0;
			BotEventHandler.GDelegate26 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate26 value2 = (BotEventHandler.GDelegate26)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate26>(ref this.gdelegate26_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate26 gdelegate = this.gdelegate26_0;
			BotEventHandler.GDelegate26 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate26 value2 = (BotEventHandler.GDelegate26)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate26>(ref this.gdelegate26_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000081 RID: 129
	// (add) Token: 0x06002EDE RID: 11998 RVA: 0x0032EB5C File Offset: 0x0032CD5C
	// (remove) Token: 0x06002EDF RID: 11999 RVA: 0x0032EB94 File Offset: 0x0032CD94
	public event BotEventHandler.GDelegate28 OnDeactivateTripwire
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate28 gdelegate = this.gdelegate28_0;
			BotEventHandler.GDelegate28 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate28 value2 = (BotEventHandler.GDelegate28)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate28>(ref this.gdelegate28_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate28 gdelegate = this.gdelegate28_0;
			BotEventHandler.GDelegate28 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate28 value2 = (BotEventHandler.GDelegate28)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate28>(ref this.gdelegate28_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000082 RID: 130
	// (add) Token: 0x06002EE0 RID: 12000 RVA: 0x0032EBCC File Offset: 0x0032CDCC
	// (remove) Token: 0x06002EE1 RID: 12001 RVA: 0x0032EC04 File Offset: 0x0032CE04
	public event BotEventHandler.GDelegate25 OnBeingHit
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate25 gdelegate = this.gdelegate25_0;
			BotEventHandler.GDelegate25 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate25 value2 = (BotEventHandler.GDelegate25)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate25>(ref this.gdelegate25_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate25 gdelegate = this.gdelegate25_0;
			BotEventHandler.GDelegate25 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate25 value2 = (BotEventHandler.GDelegate25)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate25>(ref this.gdelegate25_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000083 RID: 131
	// (add) Token: 0x06002EE2 RID: 12002 RVA: 0x0032EC3C File Offset: 0x0032CE3C
	// (remove) Token: 0x06002EE3 RID: 12003 RVA: 0x0032EC74 File Offset: 0x0032CE74
	public event BotEventHandler.GDelegate12 OnGestusShow
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate12 gdelegate = this.gdelegate12_0;
			BotEventHandler.GDelegate12 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate12 value2 = (BotEventHandler.GDelegate12)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate12>(ref this.gdelegate12_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate12 gdelegate = this.gdelegate12_0;
			BotEventHandler.GDelegate12 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate12 value2 = (BotEventHandler.GDelegate12)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate12>(ref this.gdelegate12_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000084 RID: 132
	// (add) Token: 0x06002EE4 RID: 12004 RVA: 0x0032ECAC File Offset: 0x0032CEAC
	// (remove) Token: 0x06002EE5 RID: 12005 RVA: 0x0032ECE4 File Offset: 0x0032CEE4
	public event BotEventHandler.GDelegate30 OnInteractObject
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate30 gdelegate = this.gdelegate30_0;
			BotEventHandler.GDelegate30 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate30 value2 = (BotEventHandler.GDelegate30)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate30>(ref this.gdelegate30_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate30 gdelegate = this.gdelegate30_0;
			BotEventHandler.GDelegate30 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate30 value2 = (BotEventHandler.GDelegate30)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate30>(ref this.gdelegate30_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000085 RID: 133
	// (add) Token: 0x06002EE6 RID: 12006 RVA: 0x0032ED1C File Offset: 0x0032CF1C
	// (remove) Token: 0x06002EE7 RID: 12007 RVA: 0x0032ED54 File Offset: 0x0032CF54
	public event BotEventHandler.GDelegate10 OnArtilleryStart
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate10 gdelegate = this.gdelegate10_0;
			BotEventHandler.GDelegate10 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate10 value2 = (BotEventHandler.GDelegate10)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate10>(ref this.gdelegate10_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate10 gdelegate = this.gdelegate10_0;
			BotEventHandler.GDelegate10 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate10 value2 = (BotEventHandler.GDelegate10)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate10>(ref this.gdelegate10_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000086 RID: 134
	// (add) Token: 0x06002EE8 RID: 12008 RVA: 0x0032ED8C File Offset: 0x0032CF8C
	// (remove) Token: 0x06002EE9 RID: 12009 RVA: 0x0032EDC4 File Offset: 0x0032CFC4
	public event BotEventHandler.GDelegate10 OnArtilleryEnd
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate10 gdelegate = this.gdelegate10_1;
			BotEventHandler.GDelegate10 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate10 value2 = (BotEventHandler.GDelegate10)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate10>(ref this.gdelegate10_1, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate10 gdelegate = this.gdelegate10_1;
			BotEventHandler.GDelegate10 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate10 value2 = (BotEventHandler.GDelegate10)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate10>(ref this.gdelegate10_1, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000087 RID: 135
	// (add) Token: 0x06002EEA RID: 12010 RVA: 0x0032EDFC File Offset: 0x0032CFFC
	// (remove) Token: 0x06002EEB RID: 12011 RVA: 0x0032EE34 File Offset: 0x0032D034
	public event BotEventHandler.GDelegate11 OnArtilleryStartWithTimer
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate11 gdelegate = this.gdelegate11_0;
			BotEventHandler.GDelegate11 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate11 value2 = (BotEventHandler.GDelegate11)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate11>(ref this.gdelegate11_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate11 gdelegate = this.gdelegate11_0;
			BotEventHandler.GDelegate11 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate11 value2 = (BotEventHandler.GDelegate11)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate11>(ref this.gdelegate11_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000088 RID: 136
	// (add) Token: 0x06002EEC RID: 12012 RVA: 0x0032EE6C File Offset: 0x0032D06C
	// (remove) Token: 0x06002EED RID: 12013 RVA: 0x0032EEA4 File Offset: 0x0032D0A4
	public event BotEventHandler.GDelegate21 OnPoseChanged
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate21 gdelegate = this.gdelegate21_0;
			BotEventHandler.GDelegate21 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate21 value2 = (BotEventHandler.GDelegate21)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate21>(ref this.gdelegate21_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate21 gdelegate = this.gdelegate21_0;
			BotEventHandler.GDelegate21 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate21 value2 = (BotEventHandler.GDelegate21)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate21>(ref this.gdelegate21_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x14000089 RID: 137
	// (add) Token: 0x06002EEE RID: 12014 RVA: 0x0032EEDC File Offset: 0x0032D0DC
	// (remove) Token: 0x06002EEF RID: 12015 RVA: 0x0032EF14 File Offset: 0x0032D114
	public event BotEventHandler.GDelegate22 OnPlayerHealing
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate22 gdelegate = this.gdelegate22_0;
			BotEventHandler.GDelegate22 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate22 value2 = (BotEventHandler.GDelegate22)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate22>(ref this.gdelegate22_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate22 gdelegate = this.gdelegate22_0;
			BotEventHandler.GDelegate22 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate22 value2 = (BotEventHandler.GDelegate22)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate22>(ref this.gdelegate22_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x1400008A RID: 138
	// (add) Token: 0x06002EF0 RID: 12016 RVA: 0x0032EF4C File Offset: 0x0032D14C
	// (remove) Token: 0x06002EF1 RID: 12017 RVA: 0x0032EF84 File Offset: 0x0032D184
	public event BotEventHandler.GDelegate23 OnLootSpawn
	{
		[CompilerGenerated]
		add
		{
			BotEventHandler.GDelegate23 gdelegate = this.gdelegate23_0;
			BotEventHandler.GDelegate23 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate23 value2 = (BotEventHandler.GDelegate23)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate23>(ref this.gdelegate23_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			BotEventHandler.GDelegate23 gdelegate = this.gdelegate23_0;
			BotEventHandler.GDelegate23 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				BotEventHandler.GDelegate23 value2 = (BotEventHandler.GDelegate23)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<BotEventHandler.GDelegate23>(ref this.gdelegate23_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x1400008B RID: 139
	// (add) Token: 0x06002EF2 RID: 12018 RVA: 0x0032EFBC File Offset: 0x0032D1BC
	// (remove) Token: 0x06002EF3 RID: 12019 RVA: 0x0032EFF4 File Offset: 0x0032D1F4
	public event Action<TripwireSynchronizableObject> OnTripwireChangeState
	{
		[CompilerGenerated]
		add
		{
			Action<TripwireSynchronizableObject> action = this.action_2;
			Action<TripwireSynchronizableObject> action2;
			do
			{
				action2 = action;
				Action<TripwireSynchronizableObject> value2 = (Action<TripwireSynchronizableObject>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<TripwireSynchronizableObject>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<TripwireSynchronizableObject> action = this.action_2;
			Action<TripwireSynchronizableObject> action2;
			do
			{
				action2 = action;
				Action<TripwireSynchronizableObject> value2 = (Action<TripwireSynchronizableObject>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<TripwireSynchronizableObject>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400008C RID: 140
	// (add) Token: 0x06002EF4 RID: 12020 RVA: 0x0032F02C File Offset: 0x0032D22C
	// (remove) Token: 0x06002EF5 RID: 12021 RVA: 0x0032F064 File Offset: 0x0032D264
	public event Action<string> OnPlayerComeToPlace
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.action_3;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.action_3;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400008D RID: 141
	// (add) Token: 0x06002EF6 RID: 12022 RVA: 0x0032F09C File Offset: 0x0032D29C
	// (remove) Token: 0x06002EF7 RID: 12023 RVA: 0x0032F0D4 File Offset: 0x0032D2D4
	public event Action<string> OnEvent
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.action_4;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.action_4;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400008E RID: 142
	// (add) Token: 0x06002EF8 RID: 12024 RVA: 0x0032F10C File Offset: 0x0032D30C
	// (remove) Token: 0x06002EF9 RID: 12025 RVA: 0x0032F144 File Offset: 0x0032D344
	public event Action<int> OnExitActivated
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = this.action_5;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = this.action_5;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400008F RID: 143
	// (add) Token: 0x06002EFA RID: 12026 RVA: 0x0032F17C File Offset: 0x0032D37C
	// (remove) Token: 0x06002EFB RID: 12027 RVA: 0x0032F1B4 File Offset: 0x0032D3B4
	public event Action<int, WorldInteractiveObject> OnDoorInteracted
	{
		[CompilerGenerated]
		add
		{
			Action<int, WorldInteractiveObject> action = this.action_6;
			Action<int, WorldInteractiveObject> action2;
			do
			{
				action2 = action;
				Action<int, WorldInteractiveObject> value2 = (Action<int, WorldInteractiveObject>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int, WorldInteractiveObject>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, WorldInteractiveObject> action = this.action_6;
			Action<int, WorldInteractiveObject> action2;
			do
			{
				action2 = action;
				Action<int, WorldInteractiveObject> value2 = (Action<int, WorldInteractiveObject>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int, WorldInteractiveObject>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000090 RID: 144
	// (add) Token: 0x06002EFC RID: 12028 RVA: 0x0032F1EC File Offset: 0x0032D3EC
	// (remove) Token: 0x06002EFD RID: 12029 RVA: 0x0032F224 File Offset: 0x0032D424
	public event Action OnStopBotSpawn
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_7;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_7;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000091 RID: 145
	// (add) Token: 0x06002EFE RID: 12030 RVA: 0x0032F25C File Offset: 0x0032D45C
	// (remove) Token: 0x06002EFF RID: 12031 RVA: 0x0032F294 File Offset: 0x0032D494
	public event Action<Player> OnApplyLighthouseKeeperFriendlyUsecs
	{
		[CompilerGenerated]
		add
		{
			Action<Player> action = this.action_8;
			Action<Player> action2;
			do
			{
				action2 = action;
				Action<Player> value2 = (Action<Player>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Player>>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Player> action = this.action_8;
			Action<Player> action2;
			do
			{
				action2 = action;
				Action<Player> value2 = (Action<Player>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Player>>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000092 RID: 146
	// (add) Token: 0x06002F00 RID: 12032 RVA: 0x0032F2CC File Offset: 0x0032D4CC
	// (remove) Token: 0x06002F01 RID: 12033 RVA: 0x0032F304 File Offset: 0x0032D504
	public event Action<Player> OnApplyLighthouseKeeperFriendlyZryachiy
	{
		[CompilerGenerated]
		add
		{
			Action<Player> action = this.action_9;
			Action<Player> action2;
			do
			{
				action2 = action;
				Action<Player> value2 = (Action<Player>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Player>>(ref this.action_9, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Player> action = this.action_9;
			Action<Player> action2;
			do
			{
				action2 = action;
				Action<Player> value2 = (Action<Player>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Player>>(ref this.action_9, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000093 RID: 147
	// (add) Token: 0x06002F02 RID: 12034 RVA: 0x0032F33C File Offset: 0x0032D53C
	// (remove) Token: 0x06002F03 RID: 12035 RVA: 0x0032F374 File Offset: 0x0032D574
	public event Action<List<Player>> OnApplyTraderServiceBtrSupport
	{
		[CompilerGenerated]
		add
		{
			Action<List<Player>> action = this.action_10;
			Action<List<Player>> action2;
			do
			{
				action2 = action;
				Action<List<Player>> value2 = (Action<List<Player>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<List<Player>>>(ref this.action_10, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<Player>> action = this.action_10;
			Action<List<Player>> action2;
			do
			{
				action2 = action;
				Action<List<Player>> value2 = (Action<List<Player>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<List<Player>>>(ref this.action_10, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000094 RID: 148
	// (add) Token: 0x06002F04 RID: 12036 RVA: 0x0032F3AC File Offset: 0x0032D5AC
	// (remove) Token: 0x06002F05 RID: 12037 RVA: 0x0032F3E4 File Offset: 0x0032D5E4
	public event Action OnStopTraderServiceBtrSupport
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_11;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_11, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_11;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_11, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000095 RID: 149
	// (add) Token: 0x06002F06 RID: 12038 RVA: 0x0032F41C File Offset: 0x0032D61C
	// (remove) Token: 0x06002F07 RID: 12039 RVA: 0x0032F454 File Offset: 0x0032D654
	public event Action<Player> OnInterruptTraderServiceBtrSupportByBetrayer
	{
		[CompilerGenerated]
		add
		{
			Action<Player> action = this.action_12;
			Action<Player> action2;
			do
			{
				action2 = action;
				Action<Player> value2 = (Action<Player>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Player>>(ref this.action_12, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Player> action = this.action_12;
			Action<Player> action2;
			do
			{
				action2 = action;
				Action<Player> value2 = (Action<Player>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Player>>(ref this.action_12, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06002F08 RID: 12040 RVA: 0x00195BD8 File Offset: 0x00193DD8
	public void ApplyLighthouseKeeperFriendlyUsecs(Player player)
	{
		Action<Player> action = this.action_8;
		if (action == null)
		{
			return;
		}
		action(player);
	}

	// Token: 0x06002F09 RID: 12041 RVA: 0x00195BEB File Offset: 0x00193DEB
	public void ApplyLighthouseKeeperFriendlyZryachiy(Player player)
	{
		Action<Player> action = this.action_9;
		if (action == null)
		{
			return;
		}
		action(player);
	}

	// Token: 0x06002F0A RID: 12042 RVA: 0x00195BFE File Offset: 0x00193DFE
	public void ApplyTraderServiceBtrSupport(List<Player> players)
	{
		Action<List<Player>> action = this.action_10;
		if (action == null)
		{
			return;
		}
		action(players);
	}

	// Token: 0x06002F0B RID: 12043 RVA: 0x00195C11 File Offset: 0x00193E11
	public void StopTraderServiceBtrSupport()
	{
		Action action = this.action_11;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06002F0C RID: 12044 RVA: 0x00195C23 File Offset: 0x00193E23
	public void InterruptTraderServiceBtrSupportByBetrayer(Player player)
	{
		Action<Player> action = this.action_12;
		if (action == null)
		{
			return;
		}
		action(player);
	}

	// Token: 0x06002F0D RID: 12045 RVA: 0x00195C36 File Offset: 0x00193E36
	public void StopBotSpawn()
	{
		Action action = this.action_7;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06002F0E RID: 12046 RVA: 0x00195C48 File Offset: 0x00193E48
	public void PlayerComeToPlace(string zone)
	{
		Action<string> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(zone);
	}

	// Token: 0x06002F0F RID: 12047 RVA: 0x00195C5B File Offset: 0x00193E5B
	public void AnyEvent(string eventId)
	{
		Action<string> action = this.action_4;
		if (action == null)
		{
			return;
		}
		action(eventId);
	}

	// Token: 0x06002F10 RID: 12048 RVA: 0x00195C6E File Offset: 0x00193E6E
	public void ExitActivated(int eventId)
	{
		Action<int> action = this.action_5;
		if (action == null)
		{
			return;
		}
		action(eventId);
	}

	// Token: 0x06002F11 RID: 12049 RVA: 0x00195C81 File Offset: 0x00193E81
	public void ArtilleryStart(Vector3 position, float radius, float delay)
	{
		BotEventHandler.GDelegate11 gdelegate = this.gdelegate11_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(position, radius, delay);
	}

	// Token: 0x06002F12 RID: 12050 RVA: 0x00195C96 File Offset: 0x00193E96
	public void PlaySound(IPlayer person, Vector3 position, float power, AISoundType type)
	{
		BotEventHandler.GDelegate27 gdelegate = this.gdelegate27_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(person, position, power, type);
	}

	// Token: 0x06002F13 RID: 12051 RVA: 0x0032F48C File Offset: 0x0032D68C
	public void SayPhrase(IPlayer player, EPhraseTrigger @event)
	{
		if (this.gdelegate24_0 != null)
		{
			BotEventHandler.GClass692 info = new BotEventHandler.GClass692
			{
				phrase = @event,
				PlayerRequester = player
			};
			this.gdelegate24_0(info);
		}
	}

	// Token: 0x06002F14 RID: 12052 RVA: 0x00195CAD File Offset: 0x00193EAD
	public void TrainCome(Locomotive.ETravelState val)
	{
		Action<Locomotive.ETravelState> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(val);
	}

	// Token: 0x06002F15 RID: 12053 RVA: 0x00195CC0 File Offset: 0x00193EC0
	public void DeadBodySound(Vector3 pos)
	{
		Action<Vector3> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(pos);
	}

	// Token: 0x06002F16 RID: 12054 RVA: 0x00195CD3 File Offset: 0x00193ED3
	public void InteractObject(string id, Vector3 pos)
	{
		BotEventHandler.GDelegate30 gdelegate = this.gdelegate30_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(id, pos);
	}

	// Token: 0x06002F17 RID: 12055 RVA: 0x00195CE7 File Offset: 0x00193EE7
	public void GrenadeExplosion(Vector3 position, string playerProfileID, bool isSmoke, float smokeRadius, float smokeLifeTime, int throwableId)
	{
		BotEventHandler.GDelegate17 gdelegate = this.gdelegate17_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(position, playerProfileID, isSmoke, smokeRadius, smokeLifeTime, throwableId);
	}

	// Token: 0x06002F18 RID: 12056 RVA: 0x00195D02 File Offset: 0x00193F02
	public void RocketExplosion(Vector3 position, string playerProfileID)
	{
		BotEventHandler.GDelegate18 gdelegate = this.gdelegate18_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(position, playerProfileID);
	}

	// Token: 0x06002F19 RID: 12057 RVA: 0x00195D16 File Offset: 0x00193F16
	public void Kill(IPlayer killer, IPlayer target)
	{
		BotEventHandler.GDelegate20 gdelegate = this.gdelegate20_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(killer, target);
	}

	// Token: 0x06002F1A RID: 12058 RVA: 0x00195D2A File Offset: 0x00193F2A
	public void ThrowGrenade(Grenade grenade, Vector3 position, Vector3 force, float mass)
	{
		BotEventHandler.GDelegate19 gdelegate = this.gdelegate19_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(grenade, position, force, mass);
	}

	// Token: 0x06002F1B RID: 12059 RVA: 0x0032F4C4 File Offset: 0x0032D6C4
	public void ShowGesture(Player player, EInteraction gesture)
	{
		GClass532 data = new GClass532
		{
			Gesture = gesture,
			Player = player
		};
		BotEventHandler.GDelegate12 gdelegate = this.gdelegate12_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(data);
	}

	// Token: 0x06002F1C RID: 12060 RVA: 0x00195D41 File Offset: 0x00193F41
	public void QETilt(IPlayer player)
	{
		BotEventHandler.GDelegate13 gdelegate = this.gdelegate13_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(player);
	}

	// Token: 0x06002F1D RID: 12061 RVA: 0x00195D54 File Offset: 0x00193F54
	public void HardAim(IPlayer player, bool val)
	{
		BotEventHandler.GDelegate14 gdelegate = this.gdelegate14_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(player, val);
	}

	// Token: 0x06002F1E RID: 12062 RVA: 0x0032F4F8 File Offset: 0x0032D6F8
	public void Stop()
	{
		this.gdelegate27_0 = null;
		this.gdelegate20_0 = null;
		this.gdelegate19_0 = null;
		this.gdelegate12_0 = null;
		this.action_0 = null;
		this.gdelegate24_0 = null;
		this.gdelegate17_0 = null;
		this.gdelegate18_0 = null;
		this.gdelegate30_0 = null;
		this.action_1 = null;
		this.gdelegate10_0 = null;
		this.gdelegate11_0 = null;
		this.gdelegate10_1 = null;
		this.action_3 = null;
		this.action_4 = null;
		this.action_5 = null;
		this.gdelegate13_0 = null;
		this.gdelegate25_0 = null;
		this.action_8 = null;
		this.action_9 = null;
		this.action_10 = null;
		this.action_11 = null;
		this.action_12 = null;
	}

	// Token: 0x06002F1F RID: 12063 RVA: 0x00195D68 File Offset: 0x00193F68
	public void BeingHitAction(DamageInfoStruct damageInfo, Player victim)
	{
		BotEventHandler.GDelegate25 gdelegate = this.gdelegate25_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(damageInfo, victim);
	}

	// Token: 0x06002F20 RID: 12064 RVA: 0x00195D7C File Offset: 0x00193F7C
	public void SuccessFlare(Player player, Vector3 position, AmmoTemplate ammoTemplate)
	{
		BotEventHandler.GDelegate29 gdelegate = this.gdelegate29_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(player, position, ammoTemplate);
	}

	// Token: 0x06002F21 RID: 12065 RVA: 0x00195D91 File Offset: 0x00193F91
	public void PlantTripwire(TripwireSynchronizableObject throwWeap, Vector3 position)
	{
		BotEventHandler.GDelegate26 gdelegate = this.gdelegate26_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(throwWeap, position);
	}

	// Token: 0x06002F22 RID: 12066 RVA: 0x00195DA5 File Offset: 0x00193FA5
	public void DeactivateTripwire(TripwireSynchronizableObject throwWeap)
	{
		BotEventHandler.GDelegate28 gdelegate = this.gdelegate28_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(throwWeap);
	}

	// Token: 0x06002F23 RID: 12067 RVA: 0x00195DB8 File Offset: 0x00193FB8
	public void TripwireChangeState(TripwireSynchronizableObject tripwireSynchronizableObject)
	{
		Action<TripwireSynchronizableObject> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(tripwireSynchronizableObject);
	}

	// Token: 0x06002F24 RID: 12068 RVA: 0x00195DCB File Offset: 0x00193FCB
	public void PoseChanged(Player player, int poseToInt)
	{
		BotEventHandler.GDelegate21 gdelegate = this.gdelegate21_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(player, poseToInt);
	}

	// Token: 0x06002F25 RID: 12069 RVA: 0x00195DDF File Offset: 0x00193FDF
	public void PlayerHealing(IPlayer player)
	{
		BotEventHandler.GDelegate22 gdelegate = this.gdelegate22_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(player);
	}

	// Token: 0x06002F26 RID: 12070 RVA: 0x00195DF2 File Offset: 0x00193FF2
	public void SpawnLoot(List<Vector3> spawnedLootPositions)
	{
		BotEventHandler.GDelegate23 gdelegate = this.gdelegate23_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(spawnedLootPositions);
	}

	// Token: 0x06002F27 RID: 12071 RVA: 0x00195E05 File Offset: 0x00194005
	[CompilerGenerated]
	public void method_0(FirstShellingExplosionZoneEvent eventArgs)
	{
		BotEventHandler.GDelegate10 gdelegate = this.gdelegate10_0;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(eventArgs.ZoneId, eventArgs.Center, eventArgs.Radius);
	}

	// Token: 0x06002F28 RID: 12072 RVA: 0x00195E29 File Offset: 0x00194029
	[CompilerGenerated]
	public void method_1(LastShellingExplosionZoneEvent eventArgs)
	{
		BotEventHandler.GDelegate10 gdelegate = this.gdelegate10_1;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate(eventArgs.ZoneId, eventArgs.Center, eventArgs.Radius);
	}

	// Token: 0x040024F4 RID: 9460
	[CompilerGenerated]
	private BotEventHandler.GDelegate27 gdelegate27_0;

	// Token: 0x040024F5 RID: 9461
	[CompilerGenerated]
	private BotEventHandler.GDelegate20 gdelegate20_0;

	// Token: 0x040024F6 RID: 9462
	[CompilerGenerated]
	private BotEventHandler.GDelegate14 gdelegate14_0;

	// Token: 0x040024F7 RID: 9463
	[CompilerGenerated]
	private BotEventHandler.GDelegate19 gdelegate19_0;

	// Token: 0x040024F8 RID: 9464
	[CompilerGenerated]
	private BotEventHandler.GDelegate13 gdelegate13_0;

	// Token: 0x040024F9 RID: 9465
	[CompilerGenerated]
	private BotEventHandler.GDelegate17 gdelegate17_0;

	// Token: 0x040024FA RID: 9466
	[CompilerGenerated]
	private BotEventHandler.GDelegate18 gdelegate18_0;

	// Token: 0x040024FB RID: 9467
	[CompilerGenerated]
	private Action<Vector3> action_0;

	// Token: 0x040024FC RID: 9468
	[CompilerGenerated]
	private Action<Locomotive.ETravelState> action_1;

	// Token: 0x040024FD RID: 9469
	[CompilerGenerated]
	private BotEventHandler.GDelegate24 gdelegate24_0;

	// Token: 0x040024FE RID: 9470
	[CompilerGenerated]
	private BotEventHandler.GDelegate29 gdelegate29_0;

	// Token: 0x040024FF RID: 9471
	[CompilerGenerated]
	private BotEventHandler.GDelegate26 gdelegate26_0;

	// Token: 0x04002500 RID: 9472
	[CompilerGenerated]
	private BotEventHandler.GDelegate28 gdelegate28_0;

	// Token: 0x04002501 RID: 9473
	[CompilerGenerated]
	private BotEventHandler.GDelegate25 gdelegate25_0;

	// Token: 0x04002502 RID: 9474
	[CompilerGenerated]
	private BotEventHandler.GDelegate12 gdelegate12_0;

	// Token: 0x04002503 RID: 9475
	[CompilerGenerated]
	private BotEventHandler.GDelegate30 gdelegate30_0;

	// Token: 0x04002504 RID: 9476
	[CompilerGenerated]
	private BotEventHandler.GDelegate10 gdelegate10_0;

	// Token: 0x04002505 RID: 9477
	[CompilerGenerated]
	private BotEventHandler.GDelegate10 gdelegate10_1;

	// Token: 0x04002506 RID: 9478
	[CompilerGenerated]
	private BotEventHandler.GDelegate11 gdelegate11_0;

	// Token: 0x04002507 RID: 9479
	[CompilerGenerated]
	private BotEventHandler.GDelegate21 gdelegate21_0;

	// Token: 0x04002508 RID: 9480
	[CompilerGenerated]
	private BotEventHandler.GDelegate22 gdelegate22_0;

	// Token: 0x04002509 RID: 9481
	[CompilerGenerated]
	private BotEventHandler.GDelegate23 gdelegate23_0;

	// Token: 0x0400250A RID: 9482
	[CompilerGenerated]
	private Action<TripwireSynchronizableObject> action_2;

	// Token: 0x0400250B RID: 9483
	[CompilerGenerated]
	private Action<string> action_3;

	// Token: 0x0400250C RID: 9484
	[CompilerGenerated]
	private Action<string> action_4;

	// Token: 0x0400250D RID: 9485
	[CompilerGenerated]
	private Action<int> action_5;

	// Token: 0x0400250E RID: 9486
	[CompilerGenerated]
	private Action<int, WorldInteractiveObject> action_6 = new Action<int, WorldInteractiveObject>(BotEventHandler.Class356.class356_0.method_0);

	// Token: 0x0400250F RID: 9487
	[CompilerGenerated]
	private Action action_7;

	// Token: 0x04002510 RID: 9488
	[CompilerGenerated]
	private Action<Player> action_8;

	// Token: 0x04002511 RID: 9489
	[CompilerGenerated]
	private Action<Player> action_9;

	// Token: 0x04002512 RID: 9490
	[CompilerGenerated]
	private Action<List<Player>> action_10;

	// Token: 0x04002513 RID: 9491
	[CompilerGenerated]
	private Action action_11;

	// Token: 0x04002514 RID: 9492
	[CompilerGenerated]
	private Action<Player> action_12;

	// Token: 0x02002375 RID: 9077
	// (Invoke) Token: 0x060110CE RID: 69838
	public delegate void GDelegate10(string zoneId, Vector3 position, float radius);

	// Token: 0x02002376 RID: 9078
	// (Invoke) Token: 0x060110D2 RID: 69842
	public delegate void GDelegate11(Vector3 position, float radius, float delay);

	// Token: 0x02002377 RID: 9079
	// (Invoke) Token: 0x060110D6 RID: 69846
	public delegate void GDelegate12(GClass532 data);

	// Token: 0x02002378 RID: 9080
	// (Invoke) Token: 0x060110DA RID: 69850
	public delegate void GDelegate13(IPlayer player);

	// Token: 0x02002379 RID: 9081
	// (Invoke) Token: 0x060110DE RID: 69854
	public delegate void GDelegate14(IPlayer player, bool status);

	// Token: 0x0200237A RID: 9082
	// (Invoke) Token: 0x060110E2 RID: 69858
	public delegate void GDelegate15(LootItem item);

	// Token: 0x0200237B RID: 9083
	// (Invoke) Token: 0x060110E6 RID: 69862
	public delegate void GDelegate16(LootItem item);

	// Token: 0x0200237C RID: 9084
	// (Invoke) Token: 0x060110EA RID: 69866
	public delegate void GDelegate17(Vector3 position, string playerProfileID, bool isSmoke, float smokeRadius, float smokeLifeTime, int throwableId);

	// Token: 0x0200237D RID: 9085
	// (Invoke) Token: 0x060110EE RID: 69870
	public delegate void GDelegate18(Vector3 position, string playerProfileID);

	// Token: 0x0200237E RID: 9086
	// (Invoke) Token: 0x060110F2 RID: 69874
	public delegate void GDelegate19(Grenade grenade, Vector3 position, Vector3 force, float mass);

	// Token: 0x0200237F RID: 9087
	// (Invoke) Token: 0x060110F6 RID: 69878
	public delegate void GDelegate20(IPlayer killer, IPlayer target);

	// Token: 0x02002380 RID: 9088
	// (Invoke) Token: 0x060110FA RID: 69882
	public delegate void GDelegate21(IPlayer player, int pose);

	// Token: 0x02002381 RID: 9089
	// (Invoke) Token: 0x060110FE RID: 69886
	public delegate void GDelegate22(IPlayer player);

	// Token: 0x02002382 RID: 9090
	// (Invoke) Token: 0x06011102 RID: 69890
	public delegate void GDelegate23(IList<Vector3> lootPositions);

	// Token: 0x02002383 RID: 9091
	public class GClass692
	{
		// Token: 0x17002CD2 RID: 11474
		// (get) Token: 0x06011105 RID: 69893 RVA: 0x00231750 File Offset: 0x0022F950
		public bool CanUse
		{
			get
			{
				return this.Bool_0;
			}
		}

		// Token: 0x06011106 RID: 69894 RVA: 0x0064F67C File Offset: 0x0064D87C
		public bool CalcChanceByLoyalty()
		{
			if (this.Bool_1)
			{
				return this.Bool_0;
			}
			this.Bool_1 = true;
			EPhraseTrigger ephraseTrigger = this.phrase;
			if (ephraseTrigger <= EPhraseTrigger.Silence)
			{
				if (ephraseTrigger != EPhraseTrigger.FollowMe)
				{
					if (ephraseTrigger != EPhraseTrigger.Stop)
					{
						if (ephraseTrigger == EPhraseTrigger.Silence)
						{
							this.Bool_0 = GClass856.IsTrue100(this.PlayerRequester.Loyalty.ChanceApplySilenceRequest);
						}
					}
					else
					{
						this.Bool_0 = GClass856.IsTrue100(this.PlayerRequester.Loyalty.ChanceApplyStopRequest);
					}
				}
				else
				{
					this.Bool_0 = GClass856.IsTrue100(this.PlayerRequester.Loyalty.ChanceApplyFollowRequest);
				}
			}
			else if (ephraseTrigger != EPhraseTrigger.Spreadout)
			{
				if (ephraseTrigger != EPhraseTrigger.GetInCover)
				{
					if (ephraseTrigger == EPhraseTrigger.NeedHelp)
					{
						this.Bool_0 = GClass856.IsTrue100(this.PlayerRequester.Loyalty.ChanceApplyHelpRequest);
					}
				}
				else
				{
					this.Bool_0 = GClass856.IsTrue100(this.PlayerRequester.Loyalty.ChanceApplyGetInCoverRequest);
				}
			}
			else
			{
				this.Bool_0 = GClass856.IsTrue100(this.PlayerRequester.Loyalty.ChanceApplySpreadoutRequest);
			}
			if (DebugBotData.UseDebugData && DebugBotData.Instance.PhraseRequestAlwaysGood)
			{
				this.Bool_0 = true;
			}
			return this.Bool_0;
		}

		// Token: 0x0400D470 RID: 54384
		public IPlayer PlayerRequester;

		// Token: 0x0400D471 RID: 54385
		public EPhraseTrigger phrase;

		// Token: 0x0400D472 RID: 54386
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400D473 RID: 54387
		[NonSerialized]
		public bool Bool_1;

		// Token: 0x0400D474 RID: 54388
		public int UsedTimes;
	}

	// Token: 0x02002384 RID: 9092
	// (Invoke) Token: 0x06011109 RID: 69897
	public delegate void GDelegate24(BotEventHandler.GClass692 info);

	// Token: 0x02002385 RID: 9093
	// (Invoke) Token: 0x0601110D RID: 69901
	public delegate void GDelegate25(DamageInfoStruct damageInfo, Player victim);

	// Token: 0x02002386 RID: 9094
	// (Invoke) Token: 0x06011111 RID: 69905
	public delegate void GDelegate26(TripwireSynchronizableObject throwWeap, Vector3 position);

	// Token: 0x02002387 RID: 9095
	// (Invoke) Token: 0x06011115 RID: 69909
	public delegate void GDelegate27(IPlayer player, Vector3 position, float power, AISoundType type);

	// Token: 0x02002388 RID: 9096
	// (Invoke) Token: 0x06011119 RID: 69913
	public delegate void GDelegate28(TripwireSynchronizableObject throwWear);

	// Token: 0x02002389 RID: 9097
	// (Invoke) Token: 0x0601111D RID: 69917
	public delegate void GDelegate29(IPlayer player, Vector3 position, AmmoTemplate ammoTemplate);

	// Token: 0x0200238A RID: 9098
	// (Invoke) Token: 0x06011121 RID: 69921
	public delegate void GDelegate30(string doorId, Vector3 position);

	// Token: 0x0200238B RID: 9099
	[CompilerGenerated]
	[Serializable]
	public class Class356
	{
		// Token: 0x06011126 RID: 69926 RVA: 0x00231774 File Offset: 0x0022F974
		public void method_0(int i, WorldInteractiveObject o)
		{
		}

		// Token: 0x0400D475 RID: 54389
		public static readonly BotEventHandler.Class356 class356_0 = new BotEventHandler.Class356();

		// Token: 0x0400D476 RID: 54390
		public static Action<int, WorldInteractiveObject> action_0;
	}
}
