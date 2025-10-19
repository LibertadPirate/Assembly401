using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020019B5 RID: 6581
public class LauncherItemClass : GearModItemClass, IWeapon
{
	// Token: 0x17002182 RID: 8578
	// (get) Token: 0x0600CA4C RID: 51788 RVA: 0x001FD897 File Offset: 0x001FBA97
	// (set) Token: 0x0600CA4D RID: 51789 RVA: 0x001FD89F File Offset: 0x001FBA9F
	public Slot[] Chambers { get; set; }

	// Token: 0x17002183 RID: 8579
	// (get) Token: 0x0600CA4E RID: 51790 RVA: 0x001FD8A8 File Offset: 0x001FBAA8
	public WeaponTemplate WeaponTemplate
	{
		get
		{
			return this.LauncherTemplate.GhostWeapon;
		}
	}

	// Token: 0x17002184 RID: 8580
	// (get) Token: 0x0600CA4F RID: 51791 RVA: 0x001FD8B5 File Offset: 0x001FBAB5
	public bool IsUnderbarrelWeapon
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17002185 RID: 8581
	// (get) Token: 0x0600CA50 RID: 51792 RVA: 0x001FD8B8 File Offset: 0x001FBAB8
	public override float Weight
	{
		get
		{
			return this.WeaponTemplate.Weight;
		}
	}

	// Token: 0x17002186 RID: 8582
	// (get) Token: 0x0600CA51 RID: 51793 RVA: 0x001FD8C5 File Offset: 0x001FBAC5
	public float RecoilForceBack
	{
		get
		{
			return this.WeaponTemplate.RecoilForceBack;
		}
	}

	// Token: 0x17002187 RID: 8583
	// (get) Token: 0x0600CA52 RID: 51794 RVA: 0x001FD8D2 File Offset: 0x001FBAD2
	public float RecoilBase
	{
		get
		{
			return this.WeaponTemplate.RecoilForceBack + this.WeaponTemplate.RecoilForceUp;
		}
	}

	// Token: 0x17002188 RID: 8584
	// (get) Token: 0x0600CA53 RID: 51795 RVA: 0x001FD8EB File Offset: 0x001FBAEB
	public Weapon.WeaponMalfunctionStateClass MalfState
	{
		get
		{
			return this.LauncherMalfState;
		}
	}

	// Token: 0x17002189 RID: 8585
	// (get) Token: 0x0600CA54 RID: 51796 RVA: 0x001FD8F3 File Offset: 0x001FBAF3
	public Item Item
	{
		get
		{
			return this;
		}
	}

	// Token: 0x1700218A RID: 8586
	// (get) Token: 0x0600CA55 RID: 51797 RVA: 0x001FD8F6 File Offset: 0x001FBAF6
	// (set) Token: 0x0600CA56 RID: 51798 RVA: 0x001FD8FE File Offset: 0x001FBAFE
	public int RangeIndex
	{
		get
		{
			return this.Int_0;
		}
		set
		{
			this.Int_0 = value;
			this.Int_1 = this.SightingRange[this.Int_0];
		}
	}

	// Token: 0x1700218B RID: 8587
	// (get) Token: 0x0600CA57 RID: 51799 RVA: 0x001FD91A File Offset: 0x001FBB1A
	public int RangeValue
	{
		get
		{
			return this.Int_1;
		}
	}

	// Token: 0x1700218C RID: 8588
	// (get) Token: 0x0600CA58 RID: 51800 RVA: 0x001FD922 File Offset: 0x001FBB22
	public float CenterOfImpact
	{
		get
		{
			return this.WeaponTemplate.CenterOfImpact;
		}
	}

	// Token: 0x1700218D RID: 8589
	// (get) Token: 0x0600CA59 RID: 51801 RVA: 0x001FD92F File Offset: 0x001FBB2F
	public Slot Chamber
	{
		get
		{
			return this.Chambers[0];
		}
	}

	// Token: 0x1700218E RID: 8590
	// (get) Token: 0x0600CA5A RID: 51802 RVA: 0x001FD939 File Offset: 0x001FBB39
	public Mod[] Mods
	{
		get
		{
			return this.AllSlots.Select(new Func<Slot, Item>(LauncherItemClass.Class2363.class2363_0.method_0)).OfType<Mod>().ToArray<Mod>();
		}
	}

	// Token: 0x1700218F RID: 8591
	// (get) Token: 0x0600CA5B RID: 51803 RVA: 0x001FD96F File Offset: 0x001FBB6F
	public float VelocityDelta
	{
		get
		{
			return (this.Mods.Sum(new Func<Mod, float>(LauncherItemClass.Class2363.class2363_0.method_1)) + this.WeaponTemplate.Velocity) / 100f;
		}
	}

	// Token: 0x17002190 RID: 8592
	// (get) Token: 0x0600CA5C RID: 51804 RVA: 0x001FD9AD File Offset: 0x001FBBAD
	public float SpeedFactor
	{
		get
		{
			return 1f + this.VelocityDelta;
		}
	}

	// Token: 0x17002191 RID: 8593
	// (get) Token: 0x0600CA5D RID: 51805 RVA: 0x001FD9BB File Offset: 0x001FBBBB
	// (set) Token: 0x0600CA5E RID: 51806 RVA: 0x001FD9C3 File Offset: 0x001FBBC3
	public AmmoTemplate[] ShellsInChambers
	{
		get
		{
			return this._shellsInChambers;
		}
		set
		{
			this._shellsInChambers = value;
		}
	}

	// Token: 0x17002192 RID: 8594
	// (get) Token: 0x0600CA5F RID: 51807 RVA: 0x005585AC File Offset: 0x005567AC
	public int ShellsInLauncherCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.ShellsInChambers.Length; i++)
			{
				num += ((this.ShellsInChambers[i] != null) ? 1 : 0);
			}
			return num;
		}
	}

	// Token: 0x0600CA60 RID: 51808 RVA: 0x001FD9CC File Offset: 0x001FBBCC
	public int GetCurrentMagazineCount()
	{
		return this.ChamberAmmoCount;
	}

	// Token: 0x17002193 RID: 8595
	// (get) Token: 0x0600CA61 RID: 51809 RVA: 0x005585E0 File Offset: 0x005567E0
	public int ChamberAmmoCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.Chambers.Length; i++)
			{
				int num2 = num;
				AmmoItemClass ammoItemClass = this.Chambers[i].ContainedItem as AmmoItemClass;
				num = num2 + ((ammoItemClass == null || ammoItemClass.IsUsed) ? 0 : 1);
			}
			return num;
		}
	}

	// Token: 0x17002194 RID: 8596
	// (get) Token: 0x0600CA62 RID: 51810 RVA: 0x001FD9D4 File Offset: 0x001FBBD4
	public override IEnumerable<Slot> AllSlots
	{
		get
		{
			return base.AllSlots.Concat(this.Chambers);
		}
	}

	// Token: 0x17002195 RID: 8597
	// (get) Token: 0x0600CA63 RID: 51811 RVA: 0x001FD9E7 File Offset: 0x001FBBE7
	public override IEnumerable<EFT.InventoryLogic.IContainer> Containers
	{
		get
		{
			LauncherItemClass.Class2364 @class = new LauncherItemClass.Class2364(-2);
			@class.LauncherItemClass = this;
			return @class;
		}
	}

	// Token: 0x0600CA64 RID: 51812 RVA: 0x00558628 File Offset: 0x00556828
	public LauncherItemClass(string id, LauncherTemplateClass template) : base(id, template)
	{
		this.Chambers = Array.ConvertAll<Slot, Slot>(template.Chambers, new Converter<Slot, Slot>(this.method_30));
		this.LauncherTemplate = template;
		this.UseAmmoWithoutShell = template.UseAmmoWithoutShell;
		this.RangeIndex = 0;
		this.Int_1 = this.SightingRange[this.RangeIndex];
		this.LastRangeValue = this.Int_1;
		this.ShellsInChambers = new AmmoTemplate[this.Chambers.Length];
	}

	// Token: 0x0600CA65 RID: 51813 RVA: 0x001FD9F7 File Offset: 0x001FBBF7
	public override bool TryFindItem(string itemId, out Item item)
	{
		return base.method_5(itemId, out item) || this.Chambers.TryFindItem(itemId, out item) || base.TryFindItem(itemId, out item);
	}

	// Token: 0x0600CA66 RID: 51814 RVA: 0x005586D0 File Offset: 0x005568D0
	public override EFT.InventoryLogic.IContainer GetContainer(string containerId)
	{
		for (int i = 0; i < this.Chambers.Length; i++)
		{
			if (this.Chambers[i].ID == containerId)
			{
				return this.Chambers[i];
			}
		}
		return base.GetContainer(containerId);
	}

	// Token: 0x0600CA67 RID: 51815 RVA: 0x001FDA1C File Offset: 0x001FBC1C
	public void NextMode()
	{
		if (this.SightModesCount > 1)
		{
			this.SelectedSight = (this.SelectedSight + 1) % this.SightModesCount;
		}
	}

	// Token: 0x0600CA68 RID: 51816 RVA: 0x00558718 File Offset: 0x00556918
	public void SightingRangeUp()
	{
		if (this.RangeIndex >= this.SightingRange.Length - 1)
		{
			return;
		}
		int rangeIndex = this.RangeIndex;
		this.RangeIndex = rangeIndex + 1;
	}

	// Token: 0x0600CA69 RID: 51817 RVA: 0x00558748 File Offset: 0x00556948
	public void SightingRangeDown()
	{
		if (this.RangeIndex <= 0)
		{
			return;
		}
		int rangeIndex = this.RangeIndex;
		this.RangeIndex = rangeIndex - 1;
	}

	// Token: 0x0600CA6A RID: 51818 RVA: 0x001FDA3C File Offset: 0x001FBC3C
	public void ForceSetSightRangeIndex(int rangeIndex)
	{
		this.RangeIndex = rangeIndex;
	}

	// Token: 0x0600CA6B RID: 51819 RVA: 0x00558770 File Offset: 0x00556970
	public float GetCenterOfImpact(bool includeAmmo)
	{
		AmmoItemClass ammoItemClass = this.Chamber.ContainedItem as AmmoItemClass;
		if (ammoItemClass == null)
		{
			return 0.001f;
		}
		float num = this.CenterOfImpact * (1f + this.CenterOfImpactDelta);
		if (!includeAmmo)
		{
			return num;
		}
		float num2 = num;
		AmmoTemplate ammoTemplate = ammoItemClass.AmmoTemplate;
		return num2 * ((ammoTemplate != null) ? ammoTemplate.AmmoFactor : 1f);
	}

	// Token: 0x17002196 RID: 8598
	// (get) Token: 0x0600CA6C RID: 51820 RVA: 0x001FDA45 File Offset: 0x001FBC45
	public float CenterOfImpactDelta
	{
		get
		{
			return (float)(-(float)this.Mods.Sum(new Func<Mod, int>(LauncherItemClass.Class2363.class2363_0.method_2))) / 100f;
		}
	}

	// Token: 0x17002197 RID: 8599
	// (get) Token: 0x0600CA6D RID: 51821 RVA: 0x005587C8 File Offset: 0x005569C8
	public float ShotgunDispersionBase
	{
		get
		{
			BarrelComponent barrelComponent = this.GetItemComponentsInChildren(true).FirstOrDefault<BarrelComponent>();
			if (barrelComponent == null)
			{
				return (float)this.WeaponTemplate.ShotgunDispersion;
			}
			return barrelComponent.Template.ShotgunDispersion;
		}
	}

	// Token: 0x17002198 RID: 8600
	// (get) Token: 0x0600CA6E RID: 51822 RVA: 0x001FDA79 File Offset: 0x001FBC79
	public float TotalShotgunDispersion
	{
		get
		{
			return this.ShotgunDispersionBase * (1f + this.CenterOfImpactDelta);
		}
	}

	// Token: 0x0600CA6F RID: 51823 RVA: 0x001FDA8E File Offset: 0x001FBC8E
	public float GetBarrelDeviation()
	{
		return this.method_28(100f);
	}

	// Token: 0x0600CA70 RID: 51824 RVA: 0x00558800 File Offset: 0x00556A00
	public float method_28(float durability)
	{
		float deviationCurve = this.WeaponTemplate.DeviationCurve;
		float num = 2f * deviationCurve;
		float num2 = (100f - num == 0f) ? (durability / num) : ((-deviationCurve + Mathf.Sqrt((-num + 100f) * durability + deviationCurve * deviationCurve)) / (-num + 100f));
		float num3 = 1f - num2;
		float single_ = this.Single_0;
		return num3 * num3 * single_ + 2f * num2 * num3 * deviationCurve + num2 * num2;
	}

	// Token: 0x17002199 RID: 8601
	// (get) Token: 0x0600CA71 RID: 51825 RVA: 0x0055887C File Offset: 0x00556A7C
	public float Single_0
	{
		get
		{
			BarrelComponent barrelComponent = this.GetItemComponentsInChildren(true).FirstOrDefault<BarrelComponent>();
			float num = (barrelComponent != null) ? barrelComponent.Template.DeviationMax : this.WeaponTemplate.DeviationMax;
			if (num != 0f)
			{
				return num;
			}
			return 100f;
		}
	}

	// Token: 0x1700219A RID: 8602
	// (get) Token: 0x0600CA72 RID: 51826 RVA: 0x001FDA9B File Offset: 0x001FBC9B
	public float RecoilDelta
	{
		get
		{
			return this.Mods.Sum(new Func<Mod, float>(LauncherItemClass.Class2363.class2363_0.method_3)) / 100f;
		}
	}

	// Token: 0x0600CA73 RID: 51827 RVA: 0x001FDACD File Offset: 0x001FBCCD
	public void ResetRangeValueToDefault()
	{
		this.Int_1 = 100;
		this.LastRangeValue = this.Int_1;
	}

	// Token: 0x0600CA74 RID: 51828 RVA: 0x001FDAE3 File Offset: 0x001FBCE3
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EFT.InventoryLogic.IContainer> method_29()
	{
		return base.Containers;
	}

	// Token: 0x0600CA75 RID: 51829 RVA: 0x001FDAEB File Offset: 0x001FBCEB
	[CompilerGenerated]
	public Slot method_30(Slot x)
	{
		return new Slot(x, this);
	}

	// Token: 0x04009E4F RID: 40527
	[NonSerialized]
	public const float Float_0 = 100f;

	// Token: 0x04009E50 RID: 40528
	[NonSerialized]
	public const float Float_1 = 0.001f;

	// Token: 0x04009E51 RID: 40529
	public new int[] SightingRange = new int[]
	{
		100,
		150,
		200,
		250,
		300,
		350,
		400
	};

	// Token: 0x04009E52 RID: 40530
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009E53 RID: 40531
	[NonSerialized]
	public int Int_1;

	// Token: 0x04009E54 RID: 40532
	public AmmoTemplate[] _shellsInChambers;

	// Token: 0x04009E55 RID: 40533
	public int SelectedSight;

	// Token: 0x04009E56 RID: 40534
	public int SightModesCount = 2;

	// Token: 0x04009E57 RID: 40535
	[CompilerGenerated]
	[NonSerialized]
	public Slot[] Slot_0;

	// Token: 0x04009E58 RID: 40536
	public LauncherTemplateClass LauncherTemplate;

	// Token: 0x04009E59 RID: 40537
	public bool UseAmmoWithoutShell;

	// Token: 0x04009E5A RID: 40538
	public int LastRangeValue;

	// Token: 0x04009E5B RID: 40539
	public const int RANGE_UP_SPEED = 400;

	// Token: 0x04009E5C RID: 40540
	[NonSerialized]
	public const int Int_2 = 100;

	// Token: 0x04009E5D RID: 40541
	public Weapon.WeaponMalfunctionStateClass LauncherMalfState = new Weapon.WeaponMalfunctionStateClass();

	// Token: 0x02003143 RID: 12611
	[CompilerGenerated]
	[Serializable]
	public class Class2363
	{
		// Token: 0x06014014 RID: 81940 RVA: 0x002516F0 File Offset: 0x0024F8F0
		public Item method_0(Slot slot)
		{
			return slot.ContainedItem;
		}

		// Token: 0x06014015 RID: 81941 RVA: 0x002516F8 File Offset: 0x0024F8F8
		public float method_1(Mod mod)
		{
			return mod.Template.Velocity;
		}

		// Token: 0x06014016 RID: 81942 RVA: 0x00251705 File Offset: 0x0024F905
		public int method_2(Mod mod)
		{
			return mod.Accuracy;
		}

		// Token: 0x06014017 RID: 81943 RVA: 0x0025170D File Offset: 0x0024F90D
		public float method_3(Mod mod)
		{
			return mod.Template.Recoil;
		}

		// Token: 0x04010A8B RID: 68235
		public static readonly LauncherItemClass.Class2363 class2363_0 = new LauncherItemClass.Class2363();

		// Token: 0x04010A8C RID: 68236
		public static Func<Slot, Item> func_0;

		// Token: 0x04010A8D RID: 68237
		public static Func<Mod, float> func_1;

		// Token: 0x04010A8E RID: 68238
		public static Func<Mod, int> func_2;

		// Token: 0x04010A8F RID: 68239
		public static Func<Mod, float> func_3;
	}
}
