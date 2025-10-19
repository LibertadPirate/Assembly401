using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x020018F3 RID: 6387
	public class SideEffectComponent : StimulatorBuffsComponent, GInterface413, IItemComponent, IRelativeComponent
	{
		// Token: 0x17002021 RID: 8225
		// (get) Token: 0x0600C6E1 RID: 50913 RVA: 0x001FB3AC File Offset: 0x001F95AC
		// (set) Token: 0x0600C6E2 RID: 50914 RVA: 0x0054FC20 File Offset: 0x0054DE20
		[GAttribute25]
		public float Value
		{
			get
			{
				return this.Float_0;
			}
			set
			{
				if (value.ApproxEquals(this.Float_0))
				{
					return;
				}
				this.Float_0 = Mathf.Max(0f, value);
				if (value.IsZero() && this.MaxResource.Positive())
				{
					this.Item.Attributes.RemoveAll(new Predicate<ItemAttributeClass>(SideEffectComponent.Class2308.class2308_0.method_0));
				}
			}
		}

		// Token: 0x17002022 RID: 8226
		// (get) Token: 0x0600C6E3 RID: 50915 RVA: 0x001FB3B4 File Offset: 0x001F95B4
		public float MaxResource
		{
			get
			{
				return this.Ginterface403_0.MaxResource;
			}
		}

		// Token: 0x17002023 RID: 8227
		// (get) Token: 0x0600C6E4 RID: 50916 RVA: 0x001FB3C1 File Offset: 0x001F95C1
		public float RelativeValue
		{
			get
			{
				return this.Value / this.MaxResource;
			}
		}

		// Token: 0x0600C6E5 RID: 50917 RVA: 0x0054FC94 File Offset: 0x0054DE94
		public SideEffectComponent(Item item, GInterface403 template) : base(item, template)
		{
			this.Ginterface403_0 = template;
			this.Value = template.MaxResource;
			if (base.BuffSettings.Any(new Func<GClass3019.GClass3044.GClass3045, bool>(SideEffectComponent.Class2308.class2308_0.method_1)))
			{
				List<ItemAttributeClass> attributes = item.Attributes;
				ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.PoisonedWeapon);
				itemAttributeClass.Name = EItemAttributeId.PoisonedWeapon.GetName();
				itemAttributeClass.StringValue = new Func<string>(this.method_0);
				itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(SideEffectComponent.Class2308.class2308_0.method_2);
				attributes.Add(itemAttributeClass);
			}
			if (this.Value.Positive() || template.MaxResource.ZeroOrNegative())
			{
				base.SetupStimulatorBuffsAttributes(this.Item);
			}
		}

		// Token: 0x17002024 RID: 8228
		// (get) Token: 0x0600C6E6 RID: 50918 RVA: 0x001FB3D0 File Offset: 0x001F95D0
		public bool IsEmpty
		{
			get
			{
				return this.MaxResource.Positive() && (this.Value - 1f).Negative();
			}
		}

		// Token: 0x0600C6E7 RID: 50919 RVA: 0x001FB3F2 File Offset: 0x001F95F2
		[CompilerGenerated]
		public string method_0()
		{
			return string.Format("UI/ItemAttribute/UsesLeft_{}".Localized(null), Math.Round((double)this.Value));
		}

		// Token: 0x04009C59 RID: 40025
		[NonSerialized]
		public float Float_0;

		// Token: 0x04009C5A RID: 40026
		[NonSerialized]
		public GInterface403 Ginterface403_0;

		// Token: 0x020030F4 RID: 12532
		[CompilerGenerated]
		[Serializable]
		public class Class2308
		{
			// Token: 0x06013E55 RID: 81493 RVA: 0x00250098 File Offset: 0x0024E298
			public bool method_0(ItemAttributeClass attribute)
			{
				return attribute is GClass3377;
			}

			// Token: 0x06013E56 RID: 81494 RVA: 0x002500A3 File Offset: 0x0024E2A3
			public bool method_1(GClass3019.GClass3044.GClass3045 x)
			{
				return x.BuffType == EStimulatorBuffType.UnknownToxin;
			}

			// Token: 0x06013E57 RID: 81495 RVA: 0x002500AF File Offset: 0x0024E2AF
			public EItemAttributeDisplayType method_2()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0401099A RID: 67994
			public static readonly SideEffectComponent.Class2308 class2308_0 = new SideEffectComponent.Class2308();

			// Token: 0x0401099B RID: 67995
			public static Predicate<ItemAttributeClass> predicate_0;

			// Token: 0x0401099C RID: 67996
			public static Func<GClass3019.GClass3044.GClass3045, bool> func_0;

			// Token: 0x0401099D RID: 67997
			public static Func<EItemAttributeDisplayType> func_1;
		}
	}
}
