using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E0F RID: 7695
public abstract class GClass3757 : ContextInteractionsAbstractClass
{
	// Token: 0x1700284C RID: 10316
	// (get) Token: 0x0600EC12 RID: 60434 RVA: 0x00215F52 File Offset: 0x00214152
	public override IEnumerable<EItemInfoButton> AvailableInteractions
	{
		get
		{
			return GClass3757.IreadOnlyList_0;
		}
	}

	// Token: 0x1700284D RID: 10317
	// (get) Token: 0x0600EC13 RID: 60435 RVA: 0x00215F59 File Offset: 0x00214159
	public override IEnumerable<EItemInfoButton> SubInteractions
	{
		get
		{
			return base.SubInteractions.Append(EItemInfoButton.LoadAmmo).Append(EItemInfoButton.ApplyMagPreset).Append(EItemInfoButton.AddToWishlist);
		}
	}

	// Token: 0x0600EC14 RID: 60436 RVA: 0x00215F76 File Offset: 0x00214176
	public GClass3757(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, CompoundItem[] collections, Action closeAction) : base(itemContext, itemUiContext, closeAction)
	{
		this.CompoundItem_0 = collections;
	}

	// Token: 0x0600EC15 RID: 60437 RVA: 0x00215F89 File Offset: 0x00214189
	public override void ExecuteInteractionInternal(EItemInfoButton interaction)
	{
		if (interaction == EItemInfoButton.Reload)
		{
			this.method_46();
			return;
		}
		if (interaction == EItemInfoButton.Load)
		{
			this.method_47().HandleExceptions();
			return;
		}
		if (interaction != EItemInfoButton.Install)
		{
			base.ExecuteInteractionInternal(interaction);
			return;
		}
		this.method_48().HandleExceptions();
	}

	// Token: 0x0600EC16 RID: 60438 RVA: 0x005C08C8 File Offset: 0x005BEAC8
	public override void CreateSubInteractions(EItemInfoButton parentInteraction, ISubInteractions subInteractionsWrapper)
	{
		if (parentInteraction != EItemInfoButton.ApplyMagPreset)
		{
			if (parentInteraction != EItemInfoButton.LoadAmmo)
			{
				if (parentInteraction == EItemInfoButton.AddToWishlist)
				{
					GClass3782 subInteractions = new GClass3782(this.ItemContextAbstractClass, this.ItemUiContext_1);
					subInteractionsWrapper.SetSubInteractions<GClass3782.EWishlistInteractions>(subInteractions);
					return;
				}
				base.CreateSubInteractions(parentInteraction, subInteractionsWrapper);
			}
			else
			{
				MagazineItemClass magazineItemClass = this.ItemContextAbstractClass.Item as MagazineItemClass;
				if (magazineItemClass != null)
				{
					GClass3779 subInteractions2 = new GClass3779(magazineItemClass, this.ItemContextAbstractClass, this.ItemUiContext_1);
					subInteractionsWrapper.SetSubInteractions<GClass3779.EMagInteraction>(subInteractions2);
					return;
				}
			}
			return;
		}
		GClass3458 itemContext = (GClass3458)this.ItemContextAbstractClass;
		ISession session = this.ItemUiContext_1.Session;
		GClass3780 subInteractions3 = new GClass3780(itemContext, (session != null) ? session.MagBuildsStorage : null, this.ItemUiContext_1);
		subInteractionsWrapper.SetSubInteractions<GClass3780.EMagPresetInteraction>(subInteractions3);
	}

	// Token: 0x0600EC17 RID: 60439 RVA: 0x005C0970 File Offset: 0x005BEB70
	public void method_46()
	{
		Weapon weapon = this.Item_0 as Weapon;
		if (weapon != null)
		{
			this.ItemUiContext_1.ReloadWeapon(weapon, this.CompoundItem_0);
		}
	}

	// Token: 0x0600EC18 RID: 60440 RVA: 0x005C09A0 File Offset: 0x005BEBA0
	public Task method_47()
	{
		GClass3757.Struct1049 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3757_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3757.Struct1049>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600EC19 RID: 60441 RVA: 0x005C09E4 File Offset: 0x005BEBE4
	public Task method_48()
	{
		GClass3757.Struct1048 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3757_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3757.Struct1048>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0400B3AE RID: 45998
	public const string HIDEOUT_WEAPON_MODIFICATION_REQUIRED = "bonus/UnlockWeaponModification_required";

	// Token: 0x0400B3AF RID: 45999
	[NonSerialized]
	public static IReadOnlyList<EItemInfoButton> IreadOnlyList_0 = new List<EItemInfoButton>
	{
		EItemInfoButton.Inspect,
		EItemInfoButton.TopUp,
		EItemInfoButton.Reload,
		EItemInfoButton.Load,
		EItemInfoButton.Unload,
		EItemInfoButton.Equip,
		EItemInfoButton.Unequip,
		EItemInfoButton.Modding,
		EItemInfoButton.Use,
		EItemInfoButton.UseAll,
		EItemInfoButton.HealAll,
		EItemInfoButton.Install,
		EItemInfoButton.Uninstall,
		EItemInfoButton.Open,
		EItemInfoButton.Unpack,
		EItemInfoButton.UnloadAmmo,
		EItemInfoButton.LoadAmmo,
		EItemInfoButton.ApplyMagPreset,
		EItemInfoButton.Examine,
		EItemInfoButton.CheckMagazine,
		EItemInfoButton.TurnOn,
		EItemInfoButton.TurnOff,
		EItemInfoButton.Fold,
		EItemInfoButton.Unfold,
		EItemInfoButton.Disassemble,
		EItemInfoButton.Discard
	};

	// Token: 0x0400B3B0 RID: 46000
	[NonSerialized]
	public CompoundItem[] CompoundItem_0;
}
