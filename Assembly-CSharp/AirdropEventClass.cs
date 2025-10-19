using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.SynchronizableObjects;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020015BF RID: 5567
public class AirdropEventClass : AirdropManagerAbstractClass
{
	// Token: 0x17001AF1 RID: 6897
	// (get) Token: 0x0600AFFE RID: 45054 RVA: 0x001ED145 File Offset: 0x001EB345
	public float Single_0
	{
		get
		{
			return (float)UnityEngine.Random.Range(this.Gclass1423_0.PlaneAirdropCooldownMin, this.Gclass1423_0.PlaneAirdropCooldownMax);
		}
	}

	// Token: 0x17001AF2 RID: 6898
	// (get) Token: 0x0600AFFF RID: 45055 RVA: 0x001ED163 File Offset: 0x001EB363
	public float Single_1
	{
		get
		{
			return (float)this.Gclass1423_0.PlaneAirdropEnd;
		}
	}

	// Token: 0x17001AF3 RID: 6899
	// (get) Token: 0x0600B000 RID: 45056 RVA: 0x001ED171 File Offset: 0x001EB371
	public float Single_2
	{
		get
		{
			return this.Gclass1423_0.PlaneAirdropChance;
		}
	}

	// Token: 0x17001AF4 RID: 6900
	// (get) Token: 0x0600B001 RID: 45057 RVA: 0x001ED17E File Offset: 0x001EB37E
	public int Int32_0
	{
		get
		{
			return this.Gclass1423_0.MinPlayersCountToSpawnAirdrop;
		}
	}

	// Token: 0x17001AF5 RID: 6901
	// (get) Token: 0x0600B002 RID: 45058 RVA: 0x001ED18B File Offset: 0x001EB38B
	public int Int32_1
	{
		get
		{
			return this.Gclass1423_0.UnsuccessfulTryPenalty;
		}
	}

	// Token: 0x17001AF6 RID: 6902
	// (get) Token: 0x0600B003 RID: 45059 RVA: 0x001ED198 File Offset: 0x001EB398
	public int Int32_2
	{
		get
		{
			return Singleton<BackendConfigSettingsClass>.Instance.Airdrop.PlaneAirdropFlareWait;
		}
	}

	// Token: 0x17001AF7 RID: 6903
	// (get) Token: 0x0600B004 RID: 45060 RVA: 0x001ED1A9 File Offset: 0x001EB3A9
	public bool Boolean_0
	{
		get
		{
			return this.Bool_1 && this.List_1.Count > 0 && this.Bool_0;
		}
	}

	// Token: 0x0600B005 RID: 45061 RVA: 0x00512554 File Offset: 0x00510754
	public override void Init(bool enabledAirdrops)
	{
		base.Init(enabledAirdrops);
		for (int i = 0; i < this.AirdropParameters.Length - 1; i++)
		{
			for (int j = i + 1; j < this.AirdropParameters.Length; j++)
			{
				if (this.AirdropParameters[i].PlaneAirdropEnd > this.AirdropParameters[j].PlaneAirdropEnd)
				{
					LocationSettingsClass.Location.GClass1423[] airdropParameters = this.AirdropParameters;
					int num = i;
					LocationSettingsClass.Location.GClass1423[] airdropParameters2 = this.AirdropParameters;
					int num2 = j;
					LocationSettingsClass.Location.GClass1423 gclass = this.AirdropParameters[j];
					LocationSettingsClass.Location.GClass1423 gclass2 = this.AirdropParameters[i];
					airdropParameters[num] = gclass;
					airdropParameters2[num2] = gclass2;
				}
			}
		}
		this.Gclass1423_0 = this.AirdropParameters[0];
		this.Float_5 = (float)this.Gclass1423_0.PlaneAirdropMax;
		this.Float_3 = 0f;
		this.Long_0 = 0L;
		this.Float_2 = 0f;
		this.TimerClass.Start(0f);
		this.Float_4 = (float)UnityEngine.Random.Range(this.Gclass1423_0.PlaneAirdropStartMin, this.Gclass1423_0.PlaneAirdropStartMax);
		this.Float_1 = this.Float_4;
		this.Bool_1 = enabledAirdrops;
	}

	// Token: 0x0600B006 RID: 45062 RVA: 0x00512668 File Offset: 0x00510868
	public void method_2()
	{
		this.Float_5 = (float)this.Gclass1423_0.PlaneAirdropMax;
		this.Float_4 = (float)UnityEngine.Random.Range(this.Gclass1423_0.PlaneAirdropStartMin, this.Gclass1423_0.PlaneAirdropStartMax);
		this.Float_1 = this.Float_4;
		this.Float_3 = 0f;
	}

	// Token: 0x0600B007 RID: 45063 RVA: 0x005126C0 File Offset: 0x005108C0
	public override void AirdropEvent(long buttonClickLastTime)
	{
		if (!this.Boolean_0)
		{
			return;
		}
		if ((float)((long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds - buttonClickLastTime) <= 120f && (float)(buttonClickLastTime - this.Long_0) > 120f)
		{
			Singleton<GameWorld>.Instance.InitAirdrop(null, false, default(Vector3));
			this.Long_0 = buttonClickLastTime;
		}
	}

	// Token: 0x0600B008 RID: 45064 RVA: 0x0051272C File Offset: 0x0051092C
	public bool method_3(int count)
	{
		Dictionary<string, Player>.ValueCollection values = Singleton<GameWorld>.Instance.allAlivePlayersByID.Values;
		int num = 0;
		using (Dictionary<string, Player>.ValueCollection.Enumerator enumerator = values.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.IsAI)
				{
					num++;
				}
			}
		}
		return num >= count;
	}

	// Token: 0x0600B009 RID: 45065 RVA: 0x00512798 File Offset: 0x00510998
	public override void ManualUpdate(float deltaTime)
	{
		if (!this.Boolean_0)
		{
			return;
		}
		base.ManualUpdate(deltaTime);
		this.method_4();
		if (this.TimerClass.Time < this.Float_2)
		{
			return;
		}
		if (this.List_2.Count > 0)
		{
			this.Float_3 += 1f;
			this.method_5(this.Single_0);
			Singleton<GameWorld>.Instance.InitAirdrop(this.String_0, true, this.method_6());
			this.String_0 = null;
			this.List_2.Clear();
			return;
		}
		if (!this.method_3(this.Int32_0))
		{
			return;
		}
		if (this.Single_2 <= 0f || this.Float_5 <= 0f || this.Float_3 >= this.Float_5 || this.TimerClass.Time >= this.Single_1 || this.TimerClass.Time < this.Float_1)
		{
			return;
		}
		if (UnityEngine.Random.Range(0f, 1f) < this.Single_2)
		{
			this.Float_3 += 1f;
			this.method_5(this.Single_0);
			Singleton<GameWorld>.Instance.InitAirdrop(null, false, default(Vector3));
			return;
		}
		this.method_5((float)this.Int32_1);
	}

	// Token: 0x0600B00A RID: 45066 RVA: 0x005128E4 File Offset: 0x00510AE4
	public void method_4()
	{
		int i = 0;
		while (i < this.AirdropParameters.Length)
		{
			if ((float)this.AirdropParameters[i].PlaneAirdropEnd < this.TimerClass.Time)
			{
				i++;
			}
			else
			{
				if (this.Gclass1423_0 != this.AirdropParameters[i])
				{
					this.Gclass1423_0 = this.AirdropParameters[i];
					this.method_2();
					return;
				}
				return;
			}
		}
	}

	// Token: 0x0600B00B RID: 45067 RVA: 0x001ED1C9 File Offset: 0x001EB3C9
	public void method_5(float airdropDeltaTime)
	{
		this.Float_2 = this.TimerClass.Time + airdropDeltaTime;
		this.Float_1 = this.TimerClass.Time + airdropDeltaTime;
	}

	// Token: 0x0600B00C RID: 45068 RVA: 0x00512948 File Offset: 0x00510B48
	public Vector3 method_6()
	{
		if (this.List_2.Count == 0)
		{
			Debug.LogError("There are no success projectile positions. Airdrop will drop near zero coordinates");
			return Vector3.zero;
		}
		int num = 2;
		Vector3 vector = this.List_2[0];
		int num2 = 0;
		while (this.List_2.Count >= num && num2 < 10000)
		{
			Vector3 vector2 = this.List_2[num - 1] - vector;
			vector += vector2.normalized * vector2.magnitude / (float)num;
			num++;
			num2++;
		}
		if (num2 == 10000)
		{
			Debug.LogError("Exit by sanity counter");
		}
		return vector;
	}

	// Token: 0x0600B00D RID: 45069 RVA: 0x005129EC File Offset: 0x00510BEC
	public void FlareSuccessEventHandler(string profileId, Vector3 position, string lootTemplateId)
	{
		if (this.TimerClass.Time + (float)this.Int32_2 > this.Float_2 && this.List_2.Count == 0)
		{
			this.Float_2 = this.TimerClass.Time + (float)this.Int32_2;
		}
		this.List_2.Add(position);
		this.String_0 = lootTemplateId;
		GInterface279 ginterface279_ = Singleton<GameWorld>.Instance.SynchronizableObjectLogicProcessor.Ginterface279_0;
		if (ginterface279_ != null)
		{
			ginterface279_.SendFlareSuccessEvent(profileId, this.TimerClass.Time + (float)this.Int32_2 >= this.Float_2);
		}
		if (GamePlayerOwner.MyPlayer.ProfileId == profileId && Singleton<AbstractGame>.Instance.GameType == EGameType.Offline)
		{
			(Singleton<GameWorld>.Instance as ClientGameWorld).ClientSynchronizableObjectLogicProcessor.AirdropManager.OnFlareSuccessEvent(this.TimerClass.Time + (float)this.Int32_2 >= this.Float_2);
		}
	}

	// Token: 0x0600B00E RID: 45070 RVA: 0x00512ADC File Offset: 0x00510CDC
	public override Task<bool> InitContainerLoot(AirdropSynchronizableObject container, string lootTemplateId)
	{
		AirdropEventClass.Struct813 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.container = container;
		@struct.lootTemplateId = lootTemplateId;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<AirdropEventClass.Struct813>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600B00F RID: 45071 RVA: 0x00512B28 File Offset: 0x00510D28
	public override void Dispose()
	{
		base.Dispose();
		this.Float_1 = -1f;
		this.Float_2 = -1f;
		this.Float_3 = 0f;
		this.TimerClass.Stop();
		this.Long_0 = 0L;
		this.List_2.Clear();
	}

	// Token: 0x04008E93 RID: 36499
	[NonSerialized]
	public const float Float_0 = 120f;

	// Token: 0x04008E94 RID: 36500
	[NonSerialized]
	public long Long_0;

	// Token: 0x04008E95 RID: 36501
	[NonSerialized]
	public float Float_1;

	// Token: 0x04008E96 RID: 36502
	[NonSerialized]
	public float Float_2;

	// Token: 0x04008E97 RID: 36503
	[NonSerialized]
	public float Float_3;

	// Token: 0x04008E98 RID: 36504
	[NonSerialized]
	public List<Vector3> List_2 = new List<Vector3>();

	// Token: 0x04008E99 RID: 36505
	[CanBeNull]
	[NonSerialized]
	public string String_0;

	// Token: 0x04008E9A RID: 36506
	[NonSerialized]
	public float Float_4;

	// Token: 0x04008E9B RID: 36507
	[NonSerialized]
	public float Float_5;

	// Token: 0x04008E9C RID: 36508
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x02002F1A RID: 12058
	[CompilerGenerated]
	[Serializable]
	public class Class2130
	{
		// Token: 0x06013813 RID: 79891 RVA: 0x0024BC98 File Offset: 0x00249E98
		public IEnumerable<ResourceKey> method_0(Item x)
		{
			return x.Template.AllResources;
		}

		// Token: 0x04010443 RID: 66627
		public static readonly AirdropEventClass.Class2130 class2130_0 = new AirdropEventClass.Class2130();

		// Token: 0x04010444 RID: 66628
		public static Func<Item, IEnumerable<ResourceKey>> func_0;
	}
}
