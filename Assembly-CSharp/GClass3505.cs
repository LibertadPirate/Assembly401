using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001B35 RID: 6965
public class GClass3505 : GClass3475<GClass3408>, GInterface443, GInterface438
{
	// Token: 0x17002430 RID: 9264
	// (get) Token: 0x0600D371 RID: 54129 RVA: 0x00203D87 File Offset: 0x00201F87
	public Item Item1
	{
		get
		{
			return this.AmmoInChamber;
		}
	}

	// Token: 0x17002431 RID: 9265
	// (get) Token: 0x0600D372 RID: 54130 RVA: 0x00203D8F File Offset: 0x00201F8F
	public ItemAddress From1
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x17002432 RID: 9266
	// (get) Token: 0x0600D373 RID: 54131 RVA: 0x00203D97 File Offset: 0x00201F97
	public ItemAddress To1
	{
		get
		{
			return null;
		}
	}

	// Token: 0x0600D374 RID: 54132 RVA: 0x0056E870 File Offset: 0x0056CA70
	public GClass3505(ushort id, TraderControllerClass controller, Weapon weapon, GClass3408 discardResult) : base(id, controller, discardResult)
	{
		this.Weapon_0 = weapon;
		this.ItemAddress_0 = discardResult.From;
		this.AmmoInChamber = (discardResult.Item as AmmoItemClass);
		this.MagazineItemClass = weapon.GetCurrentMagazine();
		MagazineItemClass magazineItemClass = this.MagazineItemClass;
		this.Item_0 = ((magazineItemClass != null) ? magazineItemClass.Cartridges.Last : null);
	}

	// Token: 0x0600D375 RID: 54133 RVA: 0x0056E8D8 File Offset: 0x0056CAD8
	public override Task<IResult> ExecuteInternal()
	{
		GClass3505.Struct923 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.gclass3505_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3505.Struct923>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D376 RID: 54134 RVA: 0x00203D9A File Offset: 0x00201F9A
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1989
		{
			Operation = this,
			WeaponId = this.Weapon_0.Id
		};
	}

	// Token: 0x0600D377 RID: 54135 RVA: 0x0056E91C File Offset: 0x0056CB1C
	public override string ToString()
	{
		string str = string.Format("{0} \r\nthrow item {1} \r\nfrom {2} \r\nin weapon {3}, \r\ntop mag ammo ", new object[]
		{
			base.ToString(),
			this.AmmoInChamber.ToFullString(),
			this.ItemAddress_0,
			this.Weapon_0.ToFullString()
		});
		if (this.Item_0 != null)
		{
			return str + this.Item_0.ToFullString();
		}
		return str + "Empty";
	}

	// Token: 0x0600D378 RID: 54136 RVA: 0x00203DB9 File Offset: 0x00201FB9
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException23(this);
	}

	// Token: 0x0400A35F RID: 41823
	public readonly AmmoItemClass AmmoInChamber;

	// Token: 0x0400A360 RID: 41824
	[NonSerialized]
	public Weapon Weapon_0;

	// Token: 0x0400A361 RID: 41825
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A362 RID: 41826
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A363 RID: 41827
	[CanBeNull]
	[NonSerialized]
	public MagazineItemClass MagazineItemClass;
}
