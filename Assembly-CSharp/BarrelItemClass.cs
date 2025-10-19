using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001956 RID: 6486
public class BarrelItemClass : MasterModItemClass
{
	// Token: 0x170020F1 RID: 8433
	// (get) Token: 0x0600C915 RID: 51477 RVA: 0x001FCBA9 File Offset: 0x001FADA9
	public override float DurabilityBurnModificator
	{
		get
		{
			return base.GetTemplate<BarrelTemplateClass>().DurabilityBurnModificator;
		}
	}

	// Token: 0x170020F2 RID: 8434
	// (get) Token: 0x0600C916 RID: 51478 RVA: 0x001FCBB6 File Offset: 0x001FADB6
	public override float HeatFactor
	{
		get
		{
			return base.GetTemplate<BarrelTemplateClass>().HeatFactor;
		}
	}

	// Token: 0x170020F3 RID: 8435
	// (get) Token: 0x0600C917 RID: 51479 RVA: 0x001FCBC3 File Offset: 0x001FADC3
	public override float CoolFactor
	{
		get
		{
			return base.GetTemplate<BarrelTemplateClass>().CoolFactor;
		}
	}

	// Token: 0x170020F4 RID: 8436
	// (get) Token: 0x0600C918 RID: 51480 RVA: 0x0055437C File Offset: 0x0055257C
	public float CenterOfImpactMOA
	{
		get
		{
			BarrelComponent itemComponent = base.GetItemComponent<BarrelComponent>();
			if (itemComponent == null)
			{
				return 0f;
			}
			return (float)Math.Round((double)(100f * itemComponent.Template.CenterOfImpact / 2.9089f), 2);
		}
	}

	// Token: 0x0600C919 RID: 51481 RVA: 0x005543B8 File Offset: 0x005525B8
	public BarrelItemClass(string id, BarrelTemplateClass template)
	{
		BarrelItemClass.Class2339 @class = new BarrelItemClass.Class2339();
		@class.template = template;
		base..ctor(id, @class.template);
		@class.BarrelItemClass = this;
		this.Components.Add(new BarrelComponent(this, @class.template));
		if (@class.template.IsSilencer)
		{
			this.Components.Add(new SilencerComponent(this));
		}
		List<ItemAttributeClass> attributes = this.Attributes;
		GClass3378 gclass = new GClass3378(EItemAttributeId.CenterOfImpact);
		gclass.Name = EItemAttributeId.CenterOfImpact.GetName();
		gclass.Base = new Func<float>(@class.method_0);
		gclass.StringValue = new Func<string>(@class.method_1);
		gclass.DisplayType = new Func<EItemAttributeDisplayType>(BarrelItemClass.Class2338.class2338_0.method_0);
		gclass.LessIsGood = true;
		attributes.Add(gclass);
	}

	// Token: 0x02003129 RID: 12585
	[CompilerGenerated]
	[Serializable]
	public class Class2338
	{
		// Token: 0x06013F0A RID: 81674 RVA: 0x00250A4D File Offset: 0x0024EC4D
		public EItemAttributeDisplayType method_0()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x04010A28 RID: 68136
		public static readonly BarrelItemClass.Class2338 class2338_0 = new BarrelItemClass.Class2338();

		// Token: 0x04010A29 RID: 68137
		public static Func<EItemAttributeDisplayType> func_0;
	}

	// Token: 0x0200312A RID: 12586
	[CompilerGenerated]
	public class Class2339
	{
		// Token: 0x06013F0C RID: 81676 RVA: 0x00250A58 File Offset: 0x0024EC58
		public float method_0()
		{
			return this.template.CenterOfImpact;
		}

		// Token: 0x06013F0D RID: 81677 RVA: 0x006DF308 File Offset: 0x006DD508
		public string method_1()
		{
			return this.BarrelItemClass.CenterOfImpactMOA.ToString() + " " + "moa".Localized(null);
		}

		// Token: 0x04010A2A RID: 68138
		public BarrelTemplateClass template;

		// Token: 0x04010A2B RID: 68139
		public BarrelItemClass BarrelItemClass;
	}
}
