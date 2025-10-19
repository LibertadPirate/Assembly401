using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200079C RID: 1948
public class CustomItem : MonoBehaviour
{
	// Token: 0x06004118 RID: 16664 RVA: 0x0036EDE0 File Offset: 0x0036CFE0
	public void Init(PlayerBody playerBody)
	{
		this.playerBody_0 = playerBody;
		CompositeDisposableClass compositeDisposableClass = this.compositeDisposableClass;
		if (compositeDisposableClass != null)
		{
			compositeDisposableClass.Dispose();
		}
		this.compositeDisposableClass = new CompositeDisposableClass();
		EquipmentSlot[] array;
		if (!CustomItem.InterestSlots.TryGetValue(this._itemType, out array))
		{
			Debug.LogError(string.Format("Unknown custom item type: {0}", this._itemType));
			return;
		}
		foreach (EquipmentSlot equipmentSlot in array)
		{
			CustomItem.Class565 @class = new CustomItem.Class565();
			@class.customItem_0 = this;
			if (playerBody.SlotViews.GetByKey(equipmentSlot).ContainedItem != null)
			{
				@class.currentSlot = playerBody.Equipment.GetSlot(equipmentSlot);
				@class.currentSlot.OnAddOrRemoveItem += this.method_0;
				this.compositeDisposableClass.AddDisposable(new Action(@class.method_0));
				this.compositeDisposableClass.AddDisposable(playerBody.SlotViews.GetByKey(equipmentSlot).ContainedItem.Bind(new Action<Item>(this.method_0)));
			}
		}
	}

	// Token: 0x06004119 RID: 16665 RVA: 0x0036EEEC File Offset: 0x0036D0EC
	public void method_0(Item item)
	{
		if (this.playerBody_0 == null)
		{
			return;
		}
		EClippingCustoms eclippingCustoms = GClass922.CalculateRules(this.playerBody_0.Equipment);
		eclippingCustoms |= this.playerBody_0.CustomizationClipping;
		this.method_3(this.method_2(eclippingCustoms));
	}

	// Token: 0x0600411A RID: 16666 RVA: 0x001A2F48 File Offset: 0x001A1148
	public void OnDestroy()
	{
		this.method_1();
	}

	// Token: 0x0600411B RID: 16667 RVA: 0x001A2F50 File Offset: 0x001A1150
	public void method_1()
	{
		CompositeDisposableClass compositeDisposableClass = this.compositeDisposableClass;
		if (compositeDisposableClass != null)
		{
			compositeDisposableClass.Dispose();
		}
		this.compositeDisposableClass = null;
	}

	// Token: 0x0600411C RID: 16668 RVA: 0x001A2F6A File Offset: 0x001A116A
	public void OnValidate()
	{
		if (this._meshFilter == null)
		{
			this._meshFilter = base.GetComponent<MeshFilter>();
		}
	}

	// Token: 0x0600411D RID: 16669 RVA: 0x001A2F86 File Offset: 0x001A1186
	public bool method_2(EClippingCustoms customs)
	{
		return customs.HasFlag(this._itemType);
	}

	// Token: 0x0600411E RID: 16670 RVA: 0x0036EF34 File Offset: 0x0036D134
	public void method_3(bool isCustom)
	{
		if (this._data.Base == null)
		{
			return;
		}
		if (this._data.Custom == null)
		{
			return;
		}
		this._meshFilter.sharedMesh = (isCustom ? this._data.Custom : this._data.Base);
	}

	// Token: 0x040034C8 RID: 13512
	[SerializeField]
	private MeshFilter _meshFilter;

	// Token: 0x040034C9 RID: 13513
	[SerializeField]
	private CustomItemData _data;

	// Token: 0x040034CA RID: 13514
	[SerializeField]
	private EClippingCustoms _itemType;

	// Token: 0x040034CB RID: 13515
	private CompositeDisposableClass compositeDisposableClass;

	// Token: 0x040034CC RID: 13516
	public static Dictionary<EClippingCustoms, EquipmentSlot[]> InterestSlots = new Dictionary<EClippingCustoms, EquipmentSlot[]>
	{
		{
			EClippingCustoms.Helmet,
			new EquipmentSlot[]
			{
				EquipmentSlot.FaceCover
			}
		},
		{
			EClippingCustoms.Hat,
			new EquipmentSlot[]
			{
				EquipmentSlot.FaceCover,
				EquipmentSlot.Earpiece,
				EquipmentSlot.Eyewear
			}
		},
		{
			EClippingCustoms.Visor,
			new EquipmentSlot[]
			{
				EquipmentSlot.FaceCover
			}
		},
		{
			EClippingCustoms.FaceCover,
			new EquipmentSlot[]
			{
				EquipmentSlot.Headwear,
				EquipmentSlot.Eyewear
			}
		},
		{
			EClippingCustoms.Headphones,
			new EquipmentSlot[]
			{
				EquipmentSlot.Headwear
			}
		}
	};

	// Token: 0x040034CD RID: 13517
	private PlayerBody playerBody_0;

	// Token: 0x020024D1 RID: 9425
	[CompilerGenerated]
	public class Class565
	{
		// Token: 0x0601157C RID: 71036 RVA: 0x0023441A File Offset: 0x0023261A
		public void method_0()
		{
			this.currentSlot.OnAddOrRemoveItem -= this.customItem_0.method_0;
		}

		// Token: 0x0400D9B8 RID: 55736
		public Slot currentSlot;

		// Token: 0x0400D9B9 RID: 55737
		public CustomItem customItem_0;
	}
}
