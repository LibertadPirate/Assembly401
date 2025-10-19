using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000295 RID: 661
public class BotGrenadeController : GClass429
{
	// Token: 0x17000426 RID: 1062
	// (get) Token: 0x060011DA RID: 4570 RVA: 0x00181935 File Offset: 0x0017FB35
	// (set) Token: 0x060011DB RID: 4571 RVA: 0x0018193D File Offset: 0x0017FB3D
	public AIGreanageThrowData AIGreanageThrowData { get; set; }

	// Token: 0x17000427 RID: 1063
	// (get) Token: 0x060011DC RID: 4572 RVA: 0x00181946 File Offset: 0x0017FB46
	public Vector3 PrecisionOffset
	{
		get
		{
			return this.PrecisionOffset_1;
		}
	}

	// Token: 0x1400002E RID: 46
	// (add) Token: 0x060011DD RID: 4573 RVA: 0x002AFA74 File Offset: 0x002ADC74
	// (remove) Token: 0x060011DE RID: 4574 RVA: 0x002AFAAC File Offset: 0x002ADCAC
	public event Action<ThrowWeapItemClass> OnGrenadeThrowComplete;

	// Token: 0x1400002F RID: 47
	// (add) Token: 0x060011DF RID: 4575 RVA: 0x002AFAE4 File Offset: 0x002ADCE4
	// (remove) Token: 0x060011E0 RID: 4576 RVA: 0x002AFB1C File Offset: 0x002ADD1C
	public event Action OnGrenadeThrowStart;

	// Token: 0x17000428 RID: 1064
	// (get) Token: 0x060011E1 RID: 4577 RVA: 0x0018194E File Offset: 0x0017FB4E
	// (set) Token: 0x060011E2 RID: 4578 RVA: 0x00181956 File Offset: 0x0017FB56
	public bool ThrowindNow { get; set; }

	// Token: 0x17000429 RID: 1065
	// (get) Token: 0x060011E3 RID: 4579 RVA: 0x0018195F File Offset: 0x0017FB5F
	// (set) Token: 0x060011E4 RID: 4580 RVA: 0x00181967 File Offset: 0x0017FB67
	public float Mass { get; set; }

	// Token: 0x1700042A RID: 1066
	// (get) Token: 0x060011E5 RID: 4581 RVA: 0x00181970 File Offset: 0x0017FB70
	public bool HaveGrenade
	{
		get
		{
			return this.Grenade != null;
		}
	}

	// Token: 0x1700042B RID: 1067
	// (get) Token: 0x060011E6 RID: 4582 RVA: 0x0018197B File Offset: 0x0017FB7B
	public bool ReadyToThrow
	{
		get
		{
			return this.AIGreanageThrowData != null && this.HaveGrenade && !this.AIGreanageThrowData.ThrowComplete;
		}
	}

	// Token: 0x1700042C RID: 1068
	// (get) Token: 0x060011E7 RID: 4583 RVA: 0x0018199D File Offset: 0x0017FB9D
	public Vector3 StartThrow
	{
		get
		{
			return this.BotOwner_0.GetPlayer.WeaponRoot.position;
		}
	}

	// Token: 0x1700042D RID: 1069
	// (get) Token: 0x060011E8 RID: 4584 RVA: 0x001819B4 File Offset: 0x0017FBB4
	public float MaxPower
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Grenade.MAX_THROW_POWER / this.Mass;
		}
	}

	// Token: 0x1700042E RID: 1070
	// (get) Token: 0x060011E9 RID: 4585 RVA: 0x001819D7 File Offset: 0x0017FBD7
	public bool NearLastThrow
	{
		get
		{
			return Time.time - this.LastThrowTime < this.BotOwner_0.Settings.FileSettings.Grenade.NEAR_DELTA_THROW_TIME_SEC;
		}
	}

	// Token: 0x1700042F RID: 1071
	// (get) Token: 0x060011EA RID: 4586 RVA: 0x00181A01 File Offset: 0x0017FC01
	public Vector3 ToThrowDirection
	{
		get
		{
			return this.AIGreanageThrowData.Direction + this.PrecisionOffset_1;
		}
	}

	// Token: 0x060011EB RID: 4587 RVA: 0x00181A19 File Offset: 0x0017FC19
	public BotGrenadeController(BotOwner owner) : base(owner)
	{
		this.BotOwner_0 = owner;
		LocalBotSettingsProviderClass.Core.G = Mathf.Abs(Physics.gravity.y);
		this.method_0();
	}

	// Token: 0x060011EC RID: 4588 RVA: 0x00181A53 File Offset: 0x0017FC53
	public void Activate()
	{
		this.method_2();
	}

	// Token: 0x060011ED RID: 4589 RVA: 0x002AFB54 File Offset: 0x002ADD54
	public bool HaveGrenadeOfType(ThrowWeapType grenadeType)
	{
		using (IEnumerator<Item> enumerator = this.BotOwner_0.GetPlayer.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment).Where(new Func<Item, bool>(BotGrenadeController.Class185.class185_0.method_0)).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if ((enumerator.Current as ThrowWeapItemClass).ThrowType == grenadeType)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060011EE RID: 4590 RVA: 0x002AFBEC File Offset: 0x002ADDEC
	public int GetGrenadeCount()
	{
		int num = 0;
		List<Item> list = this.BotOwner_0.GetPlayer.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment).ToList<Item>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] is ThrowWeapItemClass)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x060011EF RID: 4591 RVA: 0x00181A5B File Offset: 0x0017FC5B
	public bool CheckPeriodTime()
	{
		if (this.CheckStop && this.ClearTime > 0f && this.ClearTime < Time.time)
		{
			this.method_6(null);
			return true;
		}
		return false;
	}

	// Token: 0x060011F0 RID: 4592 RVA: 0x002AFC40 File Offset: 0x002ADE40
	public bool DoThrow()
	{
		if (this.BotOwner_0.WeaponManager != null && this.BotOwner_0.WeaponManager.Selector.IsChanging)
		{
			return false;
		}
		if (this.BotOwner_0.WeaponManager != null && this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			return false;
		}
		if (this.BotOwner_0.Medecine.Using)
		{
			return false;
		}
		if (this.AIGreanageThrowData == null)
		{
			return false;
		}
		if (this.CheckPeriodTime())
		{
			return false;
		}
		if (!this.BotOwner_0.GetPlayer.HealthController.IsAlive)
		{
			return false;
		}
		if (this.BotOwner_0.Settings.FileSettings.Grenade.SHALL_GETUP)
		{
			this.BotOwner_0.BotLay.GetUp(false);
		}
		this.BotOwner_0.Mover.SetPose(0f);
		if (this.BotOwner_0.Mover.HasPathAndNoComplete)
		{
			this.BotOwner_0.SetTargetMoveSpeed(0.2f);
		}
		else
		{
			this.BotOwner_0.SetTargetMoveSpeed(0f);
		}
		this.method_5();
		if (this.ThrowindNow)
		{
			return false;
		}
		switch (this.GrenadeActionType)
		{
		case GrenadeActionType.ready:
		{
			this.CheckStop = true;
			this.ClearTime = Time.time + 5f;
			this.GrenadeActionType = GrenadeActionType.change2grenade;
			if (this.Grenade == null)
			{
				this.method_6(null);
				return false;
			}
			if (this.AIGreanageThrowData.GrenadeType != null)
			{
				this.method_1(this.AIGreanageThrowData.GrenadeType.Value);
			}
			BotPersonalStats botPersonalStats = this.BotOwner_0.BotPersonalStats;
			if (botPersonalStats != null)
			{
				botPersonalStats.GrendateThrow(null);
			}
			this.ThrowindNow = true;
			Action onGrenadeThrowStart = this.OnGrenadeThrowStart;
			if (onGrenadeThrowStart != null)
			{
				onGrenadeThrowStart();
			}
			this.BotOwner_0.BotTalk.Say(EPhraseTrigger.OnGrenade, true, null);
			this.BotOwner_0.GetPlayer.SetInHands(this.Grenade, new Callback<IHandsThrowController>(this.method_9));
			break;
		}
		}
		return true;
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x00181A89 File Offset: 0x0017FC89
	public bool CanThrowGrenade(Vector3 trg)
	{
		return this.CanThrowGrenade(this.StartThrow, trg);
	}

	// Token: 0x060011F2 RID: 4594 RVA: 0x002AFE50 File Offset: 0x002AE050
	public bool CanThrowGrenade(Vector3 from, Vector3 trg)
	{
		if (!this.BotOwner_0.Settings.FileSettings.Grenade.CAN_LAY && this.BotOwner_0.BotLay.IsLay)
		{
			return false;
		}
		if (!this.BotOwner_0.BotsGroup.GroupGrenade.CanThrow())
		{
			return false;
		}
		if (this.BotOwner_0.AIData.PlaceInfo != null && this.BotOwner_0.AIData.PlaceInfo.BlockGrenade)
		{
			return false;
		}
		if (!this.BotOwner_0.Settings.FileSettings.Core.CanGrenade)
		{
			return false;
		}
		if (this.NextPosibleAttempt > Time.time)
		{
			return false;
		}
		this.method_7();
		if (!this.method_8(trg))
		{
			return false;
		}
		AIGreandeAng greandeAng;
		switch (this.BotOwner_0.Settings.FileSettings.Grenade.ANG_TYPE)
		{
		case 2:
			greandeAng = AIGreandeAng.ang25;
			break;
		case 3:
			greandeAng = AIGreandeAng.ang65;
			break;
		case 4:
			greandeAng = AIGreandeAng.ang15;
			break;
		case 5:
			greandeAng = AIGreandeAng.ang35;
			break;
		case 6:
			greandeAng = AIGreandeAng.ang55;
			break;
		default:
			greandeAng = AIGreandeAng.ang45;
			break;
		}
		AIGreanageThrowData aigreanageThrowData = GClass577.CanThrowGrenade2(from, trg, this.MaxPower, greandeAng, this.BotOwner_0.Settings.FileSettings.Grenade.MIN_THROW_GRENADE_DIST_SQRT, this.BotOwner_0.Settings.FileSettings.Grenade.MIN_THROW_DIST_PERCENT_0_1);
		if (aigreanageThrowData.CanThrow)
		{
			this.SetThrowData(aigreanageThrowData);
			return true;
		}
		return false;
	}

	// Token: 0x060011F3 RID: 4595 RVA: 0x00181A98 File Offset: 0x0017FC98
	public bool SetThrowData(AIGreanageThrowData data)
	{
		this.AIGreanageThrowData = data;
		this.BotOwner_0.BotsGroup.GroupGrenade.ThrowGrenade(this.BotOwner_0);
		if (!data.CanThrow)
		{
			Debug.LogError("wrong throw data");
			return false;
		}
		return true;
	}

	// Token: 0x060011F4 RID: 4596 RVA: 0x00181AD1 File Offset: 0x0017FCD1
	public void UpdateCheck()
	{
		if (this.InventoryUpdateDirty)
		{
			this.InventoryUpdateDirty = false;
			this.method_2();
		}
	}

	// Token: 0x060011F5 RID: 4597 RVA: 0x00181AE8 File Offset: 0x0017FCE8
	public void SetDirty()
	{
		this.InventoryUpdateDirty = true;
	}

	// Token: 0x060011F6 RID: 4598 RVA: 0x00181AF1 File Offset: 0x0017FCF1
	public void NextThrowOffset(Vector3 nextOffset)
	{
		if (DebugBotData.UseDebugData && DebugBotData.Instance.NoGrenadeOffset)
		{
			this.PrecisionOffset_1 = Vector3.zero;
			return;
		}
		this.PrecisionOffset_1 = nextOffset;
	}

	// Token: 0x060011F7 RID: 4599 RVA: 0x00181B19 File Offset: 0x0017FD19
	public void NextThrowNoOffset()
	{
		this.PrecisionOffset_1 = Vector3.zero;
	}

	// Token: 0x060011F8 RID: 4600 RVA: 0x002AFFB8 File Offset: 0x002AE1B8
	public void method_0()
	{
		float grenadePrecision = this.BotOwner_0.Settings.FileSettings.Grenade.GrenadePrecision;
		if (DebugBotData.UseDebugData && DebugBotData.Instance.NoGrenadeOffset)
		{
			this.PrecisionOffset_1 = Vector3.zero;
			return;
		}
		if (grenadePrecision > 0f)
		{
			float x = GClass856.Random(-grenadePrecision, grenadePrecision);
			float y = GClass856.Random(-grenadePrecision, grenadePrecision);
			float z = GClass856.Random(-grenadePrecision, grenadePrecision);
			this.PrecisionOffset_1 = new Vector3(x, y, z);
			return;
		}
		this.PrecisionOffset_1 = Vector3.zero;
	}

	// Token: 0x060011F9 RID: 4601 RVA: 0x002B003C File Offset: 0x002AE23C
	public void method_1(ThrowWeapType grenadeType)
	{
		foreach (Item item in this.BotOwner_0.GetPlayer.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment).Where(new Func<Item, bool>(BotGrenadeController.Class185.class185_0.method_1)))
		{
			ThrowWeapItemClass throwWeapItemClass = item as ThrowWeapItemClass;
			if (throwWeapItemClass != null && throwWeapItemClass.ThrowType == grenadeType)
			{
				this.method_3(throwWeapItemClass);
				break;
			}
		}
	}

	// Token: 0x060011FA RID: 4602 RVA: 0x002B00D8 File Offset: 0x002AE2D8
	public void method_2()
	{
		List<ThrowWeapItemClass> list = this.BotOwner_0.GetPlayer.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment).OfType<ThrowWeapItemClass>().ToList<ThrowWeapItemClass>();
		foreach (ThrowWeapItemClass throwWeapItemClass in list)
		{
			if (throwWeapItemClass.ThrowType == ThrowWeapType.frag_grenade)
			{
				this.method_3(throwWeapItemClass);
				return;
			}
		}
		foreach (ThrowWeapItemClass throwWeapItemClass2 in list)
		{
			if (throwWeapItemClass2.ThrowType == ThrowWeapType.flash_grenade)
			{
				this.method_3(throwWeapItemClass2);
				return;
			}
		}
		if (list.Count > 0)
		{
			this.method_3(list.RandomElement<ThrowWeapItemClass>());
			return;
		}
		this.Grenade = null;
	}

	// Token: 0x060011FB RID: 4603 RVA: 0x00181B26 File Offset: 0x0017FD26
	public void method_3(ThrowWeapItemClass potentialGrenade)
	{
		this.Grenade = potentialGrenade;
		this.Mass = this.Grenade.TotalWeight;
		this.Mass = 0.5f;
	}

	// Token: 0x060011FC RID: 4604 RVA: 0x002B01C0 File Offset: 0x002AE3C0
	public bool method_4()
	{
		if (this.AIGreanageThrowData != null)
		{
			if (this.AIGreanageThrowData.Force < 0.01f)
			{
				return true;
			}
			this.LastThrowDirection = this.AIGreanageThrowData.Direction + this.PrecisionOffset_1;
			this.BotOwner_0.Steering.LookToDirection(this.LastThrowDirection, 500f);
			this.LastThrowDirection.Normalize();
			Vector3 vector = GClass855.NormalizeFastSelf(this.BotOwner_0.LookDirection);
			Vector3 vector2 = this.LastThrowDirection;
			float y = 0f;
			float y2 = 0f;
			vector2.y = y;
			vector.y = y2;
			vector = GClass855.NormalizeFastSelf(vector);
			vector2 = GClass855.NormalizeFastSelf(vector2);
			if (Mathf.Abs(vector.x - vector2.x) < 0.1f && Mathf.Abs(vector.z - vector2.z) < 0.1f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060011FD RID: 4605 RVA: 0x00181B4B File Offset: 0x0017FD4B
	public bool method_5()
	{
		return this.method_4();
	}

	// Token: 0x060011FE RID: 4606 RVA: 0x002B02A8 File Offset: 0x002AE4A8
	public void method_6(ThrowWeapItemClass grenade = null)
	{
		if (this.BotOwner_0.BotState != EBotState.Active)
		{
			return;
		}
		this.ThrowindNow = false;
		this.method_0();
		this.ClearTime = 0f;
		this.CheckStop = false;
		this.GrenadeActionType = GrenadeActionType.ready;
		this.AIGreanageThrowData.ThrowComplete = true;
		this.method_2();
		this.method_7();
		if (!this.BotOwner_0.WeaponManager.Selector.TakePrevWeapon())
		{
			this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 2f, new Action(this.method_12));
		}
		this.BotOwner_0.Steering.SetYAngle(0f);
		if (this.OnGrenadeThrowComplete != null && grenade != null)
		{
			this.OnGrenadeThrowComplete(grenade);
		}
		grenade = null;
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x00181B53 File Offset: 0x0017FD53
	public void method_7()
	{
		this.NextPosibleAttempt = this.BotOwner_0.Settings.FileSettings.Grenade.DELTA_NEXT_ATTEMPT + Time.time;
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x002B0374 File Offset: 0x002AE574
	public bool method_8(Vector3 trg)
	{
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			if ((this.BotOwner_0.BotsGroup.Member(i).Transform.position - trg).sqrMagnitude < this.BotOwner_0.Settings.FileSettings.Grenade.MIN_DIST_NOT_TO_THROW_SQR)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001201 RID: 4609 RVA: 0x00181B7B File Offset: 0x0017FD7B
	public void Dispose()
	{
	}

	// Token: 0x06001202 RID: 4610 RVA: 0x002B03E4 File Offset: 0x002AE5E4
	[CompilerGenerated]
	public void method_9(Result<IHandsThrowController> setInHandsResult)
	{
		this.ClearTime = Time.time + 5f;
		if (setInHandsResult.Value == null)
		{
			this.method_6(null);
			return;
		}
		Player.GrenadeHandsController grenadeHandsController = this.BotOwner_0.GetPlayer.HandsController as Player.GrenadeHandsController;
		if (grenadeHandsController == null)
		{
			this.method_6(null);
			return;
		}
		this.GrenadeActionType = GrenadeActionType.grenadeReady;
		this.BotOwner_0.AITaskManager.RegisterDelayedTask(0.4f, new Action(this.method_10));
		grenadeHandsController.HandleFireInput();
	}

	// Token: 0x06001203 RID: 4611 RVA: 0x002B046C File Offset: 0x002AE66C
	[CompilerGenerated]
	public void method_10()
	{
		Player.GrenadeHandsController grenadeHandsController = this.BotOwner_0.GetPlayer.HandsController as Player.GrenadeHandsController;
		if (grenadeHandsController == null)
		{
			this.method_6(null);
			return;
		}
		grenadeHandsController.SetOnUsedCallback(new Callback<IHandsThrowController>(this.method_11));
		grenadeHandsController.HandleFireInput();
		this.GrenadeActionType = GrenadeActionType.grenadeReady;
	}

	// Token: 0x06001204 RID: 4612 RVA: 0x00181B7D File Offset: 0x0017FD7D
	[CompilerGenerated]
	public void method_11(Result<IHandsThrowController> throwResult)
	{
		this.method_6(null);
	}

	// Token: 0x06001205 RID: 4613 RVA: 0x00181B86 File Offset: 0x0017FD86
	[CompilerGenerated]
	public void method_12()
	{
		if (this.BotOwner_0.GetPlayer.HandsController is IHandsThrowController)
		{
			this.BotOwner_0.WeaponManager.Selector.TakePrevWeapon();
		}
	}

	// Token: 0x04000E1E RID: 3614
	public Vector3 LastThrowDirection;

	// Token: 0x04000E1F RID: 3615
	public float MaxThrowForce = 20f;

	// Token: 0x04000E20 RID: 3616
	public const float DEFAULT_GRENADE_WIEGHT = 0.5f;

	// Token: 0x04000E21 RID: 3617
	[NonSerialized]
	public const float WAIT_FOR_THROW_TIME = 0.4f;

	// Token: 0x04000E22 RID: 3618
	[NonSerialized]
	public ThrowWeapItemClass Grenade;

	// Token: 0x04000E23 RID: 3619
	[NonSerialized]
	public GrenadeActionType GrenadeActionType;

	// Token: 0x04000E24 RID: 3620
	[NonSerialized]
	public float ClearTime;

	// Token: 0x04000E25 RID: 3621
	[NonSerialized]
	public bool CheckStop;

	// Token: 0x04000E26 RID: 3622
	[NonSerialized]
	public float NextPosibleAttempt;

	// Token: 0x04000E27 RID: 3623
	[NonSerialized]
	public float LastThrowTime;

	// Token: 0x04000E28 RID: 3624
	[NonSerialized]
	public Vector3 PrecisionOffset_1;

	// Token: 0x04000E29 RID: 3625
	[NonSerialized]
	public bool InventoryUpdateDirty;

	// Token: 0x0200226E RID: 8814
	[CompilerGenerated]
	[Serializable]
	public class Class185
	{
		// Token: 0x06010E46 RID: 69190 RVA: 0x0022FAE0 File Offset: 0x0022DCE0
		public bool method_0(Item x)
		{
			return x is ThrowWeapItemClass;
		}

		// Token: 0x06010E47 RID: 69191 RVA: 0x0022FAEB File Offset: 0x0022DCEB
		public bool method_1(Item x)
		{
			return x is ThrowWeapItemClass;
		}

		// Token: 0x0400D0BF RID: 53439
		public static readonly BotGrenadeController.Class185 class185_0 = new BotGrenadeController.Class185();

		// Token: 0x0400D0C0 RID: 53440
		public static Func<Item, bool> func_0;

		// Token: 0x0400D0C1 RID: 53441
		public static Func<Item, bool> func_1;
	}
}
