using System;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020003D2 RID: 978
public class BotMedecine : GClass429
{
	// Token: 0x1700053A RID: 1338
	// (get) Token: 0x06001F98 RID: 8088 RVA: 0x0018BDBA File Offset: 0x00189FBA
	// (set) Token: 0x06001F99 RID: 8089 RVA: 0x0018BDC2 File Offset: 0x00189FC2
	public bool Using { get; set; }

	// Token: 0x06001F9A RID: 8090 RVA: 0x002F46E0 File Offset: 0x002F28E0
	public BotMedecine(BotOwner owner) : base(owner)
	{
		this.Stimulators = new GClass491(owner, new Action<bool>(this.method_0));
		WildSpawnType role = owner.Profile.Info.Settings.Role;
		if (role - WildSpawnType.followerSanitar <= 1)
		{
			this.FirstAid = new GClass487(owner, new Action<bool>(this.method_0));
			this.SurgicalKit = new GClass490(owner, new Action<bool>(this.method_0));
			return;
		}
		if (role - WildSpawnType.bossZryachiy <= 1)
		{
			this.FirstAid = new GClass488(owner, new Action<bool>(this.method_0));
			this.SurgicalKit = new GClass489(owner, new Action<bool>(this.method_0));
			return;
		}
		this.FirstAid = new BotFirstAidClass(owner, new Action<bool>(this.method_0));
		this.SurgicalKit = new GClass489(owner, new Action<bool>(this.method_0));
	}

	// Token: 0x06001F9B RID: 8091 RVA: 0x0018BDCB File Offset: 0x00189FCB
	public void Activate()
	{
		this.FirstAid.Activate();
		this.Stimulators.Activate();
		this.SurgicalKit.Activate();
	}

	// Token: 0x06001F9C RID: 8092 RVA: 0x002F47C4 File Offset: 0x002F29C4
	public void ManualUpdate()
	{
		if (this.RecheckPeriod > Time.time)
		{
			return;
		}
		this.RecheckPeriod = Time.time + 20f;
		this.FirstAid.Refresh();
		this.FirstAid.CheckParts();
		this.SurgicalKit.Refresh();
		this.SurgicalKit.FindDamagedPart();
	}

	// Token: 0x06001F9D RID: 8093 RVA: 0x0018BDEE File Offset: 0x00189FEE
	public void RefreshCurMeds()
	{
		this.FirstAid.Refresh();
		this.Stimulators.Refresh();
		this.SurgicalKit.Refresh();
	}

	// Token: 0x06001F9E RID: 8094 RVA: 0x0018BE11 File Offset: 0x0018A011
	public void GetDamaged()
	{
		this.FirstAid.GetDamaged();
		this.SurgicalKit.GetDamage();
	}

	// Token: 0x06001F9F RID: 8095 RVA: 0x0018BE29 File Offset: 0x0018A029
	public void method_0(bool obj)
	{
		this.Using = obj;
	}

	// Token: 0x06001FA0 RID: 8096 RVA: 0x0018BE32 File Offset: 0x0018A032
	public void Dispose()
	{
		this.FirstAid.Dispose();
		this.Stimulators.Dispose();
		this.SurgicalKit.Dispose();
	}

	// Token: 0x040016BD RID: 5821
	public static readonly EquipmentSlot[] secureSlots = new EquipmentSlot[]
	{
		EquipmentSlot.SecuredContainer
	};

	// Token: 0x040016BE RID: 5822
	public static readonly EquipmentSlot[] anySlots = new EquipmentSlot[]
	{
		EquipmentSlot.Pockets,
		EquipmentSlot.TacticalVest,
		EquipmentSlot.Backpack,
		EquipmentSlot.SecuredContainer,
		EquipmentSlot.FirstPrimaryWeapon,
		EquipmentSlot.SecondPrimaryWeapon,
		EquipmentSlot.Holster
	};

	// Token: 0x040016BF RID: 5823
	public static readonly EquipmentSlot[] pockets = new EquipmentSlot[]
	{
		EquipmentSlot.Pockets
	};

	// Token: 0x040016C0 RID: 5824
	public static readonly EquipmentSlot[] allVisible = new EquipmentSlot[]
	{
		EquipmentSlot.Pockets,
		EquipmentSlot.TacticalVest,
		EquipmentSlot.Backpack
	};

	// Token: 0x040016C1 RID: 5825
	public BotFirstAidClass FirstAid;

	// Token: 0x040016C2 RID: 5826
	public GClass491 Stimulators;

	// Token: 0x040016C3 RID: 5827
	public GClass489 SurgicalKit;

	// Token: 0x040016C4 RID: 5828
	[NonSerialized]
	public float RecheckPeriod;
}
