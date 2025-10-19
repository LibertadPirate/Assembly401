using System;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;

// Token: 0x020003D5 RID: 981
public class GClass487 : BotFirstAidClass
{
	// Token: 0x06001FBB RID: 8123 RVA: 0x002F4D20 File Offset: 0x002F2F20
	public static void LogToAllPArts(string info, ActiveHealthController hc)
	{
		string str = "";
		foreach (EBodyPart bodyPart in (EBodyPart[])Enum.GetValues(typeof(EBodyPart)))
		{
			ValueStruct bodyPartHealth = hc.GetBodyPartHealth(bodyPart, false);
			str += string.Format(" {0}:({1})", bodyPart.ToString(), bodyPartHealth.Current);
		}
	}

	// Token: 0x17000540 RID: 1344
	// (get) Token: 0x06001FBC RID: 8124 RVA: 0x0018BF89 File Offset: 0x0018A189
	public override float min_percent
	{
		get
		{
			return -1f;
		}
	}

	// Token: 0x06001FBD RID: 8125 RVA: 0x0018BF90 File Offset: 0x0018A190
	public GClass487(BotOwner owner, Action<bool> callback) : base(owner, callback)
	{
	}

	// Token: 0x06001FBE RID: 8126 RVA: 0x002F4D90 File Offset: 0x002F2F90
	public override void SetRandomPartToHeal()
	{
		this.method_5("590c657e86f77412b013051d");
		if (base.CurUsingMeds == null)
		{
			this.method_5("5e99711486f7744bfc4af328");
		}
		if (base.CurUsingMeds == null)
		{
			return;
		}
		if (this.Nullable_0 == null)
		{
			this.Nullable_0 = new EBodyPart?(EBodyPart.LeftArm);
			ActiveHealthController activeHealthController = (ActiveHealthController)this.BotOwner_0.HealthController;
			if (activeHealthController == null)
			{
				return;
			}
			activeHealthController.ApplyDamage(this.Nullable_0.Value, 1f, default(DamageInfoStruct));
		}
	}

	// Token: 0x06001FBF RID: 8127 RVA: 0x0018BF9A File Offset: 0x0018A19A
	public override void RefreshMeds()
	{
		this.method_5("5e99711486f7744bfc4af328");
	}

	// Token: 0x06001FC0 RID: 8128 RVA: 0x0018BFA7 File Offset: 0x0018A1A7
	public override void FirstAidApplied()
	{
		this.BotOwner_0.GetPlayer.ActiveHealthController.RestoreFullHealth();
	}

	// Token: 0x06001FC1 RID: 8129 RVA: 0x002F4E14 File Offset: 0x002F3014
	public void method_5(string id)
	{
		Player getPlayer = this.BotOwner_0.GetPlayer;
		EquipmentSlot[] secureSlots = BotMedecine.secureSlots;
		this.List_0.Clear();
		getPlayer.InventoryController.GetAcceptableItemsNonAlloc<MedsItemClass>(secureSlots, this.List_0, null, null);
		foreach (MedsItemClass medsItemClass in this.List_0)
		{
			if (medsItemClass.TemplateId == id)
			{
				base.CurUsingMeds = medsItemClass;
				return;
			}
		}
		base.CurUsingMeds = null;
	}

	// Token: 0x040016CD RID: 5837
	[NonSerialized]
	public const string String_0 = "590c657e86f77412b013051d";

	// Token: 0x040016CE RID: 5838
	[NonSerialized]
	public const string String_1 = "5e99711486f7744bfc4af328";
}
