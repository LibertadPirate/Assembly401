using System;
using System.Runtime.CompilerServices;
using Diz.Skinning;
using EFT;
using EFT.InventoryLogic;
using EFT.Visual;
using UnityEngine;

// Token: 0x0200079E RID: 1950
public class CustomItemSkin : CustomSkin<CustomItemData>
{
	// Token: 0x06004121 RID: 16673 RVA: 0x0036F010 File Offset: 0x0036D210
	public void Init(Skeleton skeleton, PlayerBody playerBody)
	{
		this.playerBody_0 = playerBody;
		CompositeDisposableClass compositeDisposableClass = this.compositeDisposableClass;
		if (compositeDisposableClass != null)
		{
			compositeDisposableClass.Dispose();
		}
		this.compositeDisposableClass = new CompositeDisposableClass();
		this.Skin.Init(skeleton);
		EquipmentSlot[] array;
		if (!CustomItem.InterestSlots.TryGetValue(this._itemType, out array))
		{
			Debug.LogError(string.Format("Unknown custom item type: {0}", this._itemType));
			return;
		}
		foreach (EquipmentSlot equipmentSlot in array)
		{
			CustomItemSkin.Class566 @class = new CustomItemSkin.Class566();
			@class.customItemSkin_0 = this;
			if (playerBody.SlotViews.GetByKey(equipmentSlot).ContainedItem != null)
			{
				@class.currentSlot = playerBody.Equipment.GetSlot(equipmentSlot);
				@class.currentSlot.OnAddOrRemoveItem += this.method_0;
				this.compositeDisposableClass.AddDisposable(new Action(@class.method_0));
				this.compositeDisposableClass.AddDisposable(playerBody.SlotViews.GetByKey(equipmentSlot).ContainedItem.Bind(new Action<Item>(this.method_0)));
			}
		}
	}

	// Token: 0x06004122 RID: 16674 RVA: 0x0036F128 File Offset: 0x0036D328
	public void method_0(Item item)
	{
		if (this.playerBody_0 == null)
		{
			return;
		}
		EClippingCustoms eclippingCustoms = GClass922.CalculateRules(this.playerBody_0.Equipment);
		eclippingCustoms |= this.playerBody_0.CustomizationClipping;
		this.method_2(this.method_1(eclippingCustoms));
	}

	// Token: 0x06004123 RID: 16675 RVA: 0x001A2FA6 File Offset: 0x001A11A6
	public bool method_1(EClippingCustoms customs)
	{
		return customs.HasFlag(this._itemType);
	}

	// Token: 0x06004124 RID: 16676 RVA: 0x0036F170 File Offset: 0x0036D370
	public void method_2(bool isCustom)
	{
		if (this.Data.Base == null)
		{
			return;
		}
		if (this.Data.Custom == null)
		{
			return;
		}
		this.Skin.SkinnedMeshRenderer.sharedMesh = (isCustom ? this.Data.Custom : this.Data.Base);
	}

	// Token: 0x06004125 RID: 16677 RVA: 0x001A2FBE File Offset: 0x001A11BE
	public void OnDestroy()
	{
		CompositeDisposableClass compositeDisposableClass = this.compositeDisposableClass;
		if (compositeDisposableClass != null)
		{
			compositeDisposableClass.Dispose();
		}
		this.compositeDisposableClass = null;
	}

	// Token: 0x06004126 RID: 16678 RVA: 0x001A2FD8 File Offset: 0x001A11D8
	public override void Unskin()
	{
		base.Unsubscribe();
		base.Unskin();
	}

	// Token: 0x040034D0 RID: 13520
	[SerializeField]
	private EClippingCustoms _itemType;

	// Token: 0x040034D1 RID: 13521
	private PlayerBody playerBody_0;

	// Token: 0x040034D2 RID: 13522
	private CompositeDisposableClass compositeDisposableClass;

	// Token: 0x020024D2 RID: 9426
	[CompilerGenerated]
	public class Class566
	{
		// Token: 0x0601157E RID: 71038 RVA: 0x00234440 File Offset: 0x00232640
		public void method_0()
		{
			this.currentSlot.OnAddOrRemoveItem -= this.customItemSkin_0.method_0;
		}

		// Token: 0x0400D9BA RID: 55738
		public Slot currentSlot;

		// Token: 0x0400D9BB RID: 55739
		public CustomItemSkin customItemSkin_0;
	}
}
