using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

// Token: 0x02001E1D RID: 7709
public class GClass3780 : ItemInfoInteractionsAbstractClass<GClass3780.EMagPresetInteraction>
{
	// Token: 0x17002877 RID: 10359
	// (get) Token: 0x0600ECB5 RID: 60597 RVA: 0x00216734 File Offset: 0x00214934
	public override bool HasIcons
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600ECB6 RID: 60598 RVA: 0x005C27FC File Offset: 0x005C09FC
	public GClass3780(GClass3458 itemContext, MagazineBuildClass storage, ItemUiContext uiContext)
	{
		GClass3780.Class2876 @class = new GClass3780.Class2876();
		base..ctor(uiContext);
		@class.gclass3780_0 = this;
		this.Gclass3458_0 = itemContext;
		this.ItemFactoryClass = Singleton<ItemFactoryClass>.Instance;
		this.ItemUiContext_1 = uiContext;
		GStruct156<Item> gstruct = MagazineBuildClass.TryFindPresetSource(itemContext.Item);
		if (gstruct.Failed)
		{
			Debug.LogError(gstruct.Error);
			return;
		}
		Item value = gstruct.Value;
		@class.magazine = (value as MagazineItemClass);
		if (@class.magazine == null)
		{
			return;
		}
		using (IEnumerator<MagazineBuildPresetClass> enumerator = storage.Presets.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass3780.Class2877 class2 = new GClass3780.Class2877();
				class2.class2876_0 = @class;
				class2.preset = enumerator.Current;
				if (this.method_7(class2.preset, class2.class2876_0.magazine))
				{
					string key = "<b><color=#C6C4B2>" + class2.preset.Name + "</color></b>";
					base.method_2(class2.preset.Id, key, new Action(class2.method_0), null);
				}
			}
		}
	}

	// Token: 0x0600ECB7 RID: 60599 RVA: 0x005C2928 File Offset: 0x005C0B28
	public void method_6(MagazineBuildPresetClass preset, MagazineItemClass magazine)
	{
		if (!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl))
		{
			this.ItemUiContext_1.ApplyMagPreset(preset, new List<MagazineItemClass>
			{
				magazine
			}).HandleExceptions();
			return;
		}
		this.ItemUiContext_1.ShowMagPresetsWindow(this.Gclass3458_0, new MongoID?(preset.Id));
	}

	// Token: 0x0600ECB8 RID: 60600 RVA: 0x005C29A0 File Offset: 0x005C0BA0
	public override void ExecuteInteractionInternal(GClass3780.EMagPresetInteraction interaction)
	{
		if (interaction != GClass3780.EMagPresetInteraction.PresetManager)
		{
			throw new InvalidEnumArgumentException(interaction.ToString());
		}
		this.ItemUiContext_1.ShowMagPresetsWindow(this.Gclass3458_0, null);
	}

	// Token: 0x0600ECB9 RID: 60601 RVA: 0x00216737 File Offset: 0x00214937
	public override bool IsActive(GClass3780.EMagPresetInteraction button)
	{
		return true;
	}

	// Token: 0x0600ECBA RID: 60602 RVA: 0x0021673A File Offset: 0x0021493A
	public override IResult IsInteractive(GClass3780.EMagPresetInteraction button)
	{
		return SuccessfulResult.New;
	}

	// Token: 0x0600ECBB RID: 60603 RVA: 0x005C29E0 File Offset: 0x005C0BE0
	public bool method_7(MagazineBuildPresetClass preset, MagazineItemClass magazine)
	{
		foreach (MagazineBuildPresetClass.GClass2578 gclass in preset.Items)
		{
			if (gclass != null)
			{
				MongoID templateId = gclass.TemplateId;
				Item item;
				if (!GClass3780.Dictionary_1.TryGetValue(templateId, out item))
				{
					item = this.ItemFactoryClass.CreateItem(templateId, templateId, null);
					GClass3780.Dictionary_1[templateId] = item;
				}
				if (!magazine.Cartridges.Filters.CheckItemFilter(item))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0400B3D4 RID: 46036
	[NonSerialized]
	public GClass3458 Gclass3458_0;

	// Token: 0x0400B3D5 RID: 46037
	[NonSerialized]
	public ItemFactoryClass ItemFactoryClass;

	// Token: 0x0400B3D6 RID: 46038
	[NonSerialized]
	public ItemUiContext ItemUiContext_1;

	// Token: 0x0400B3D7 RID: 46039
	[NonSerialized]
	public static Dictionary<string, Item> Dictionary_1 = new Dictionary<string, Item>();

	// Token: 0x020034AD RID: 13485
	public enum EMagPresetInteraction
	{
		// Token: 0x0401175B RID: 71515
		PresetManager
	}

	// Token: 0x020034AE RID: 13486
	[CompilerGenerated]
	public class Class2876
	{
		// Token: 0x0401175C RID: 71516
		public GClass3780 gclass3780_0;

		// Token: 0x0401175D RID: 71517
		public MagazineItemClass magazine;
	}

	// Token: 0x020034AF RID: 13487
	[CompilerGenerated]
	public class Class2877
	{
		// Token: 0x06014C47 RID: 85063 RVA: 0x00259661 File Offset: 0x00257861
		public void method_0()
		{
			this.class2876_0.gclass3780_0.method_6(this.preset, this.class2876_0.magazine);
		}

		// Token: 0x0401175E RID: 71518
		public MagazineBuildPresetClass preset;

		// Token: 0x0401175F RID: 71519
		public GClass3780.Class2876 class2876_0;
	}
}
