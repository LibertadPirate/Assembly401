using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using EFT.InventoryLogic;

// Token: 0x02001945 RID: 6469
public class ArmoredEquipmentItemClass : EquipmentItemClass
{
	// Token: 0x170020E1 RID: 8417
	// (get) Token: 0x0600C8EA RID: 51434 RVA: 0x001FC983 File Offset: 0x001FAB83
	public float BlindnessProtection
	{
		get
		{
			return this.ArmoredEquipmentTemplateClass.BlindnessProtection;
		}
	}

	// Token: 0x0600C8EB RID: 51435 RVA: 0x00553FD8 File Offset: 0x005521D8
	public ArmoredEquipmentItemClass(string id, ArmoredEquipmentTemplateClass template) : base(id, template)
	{
		this.ArmoredEquipmentTemplateClass = template;
		if (template.HasHinge)
		{
			this.Components.Add(this.Togglable = new TogglableComponent(this));
		}
		if (template.FaceShieldComponent)
		{
			this.Components.Add(this.FaceShield = new FaceShieldComponent(this, this.Togglable, template));
		}
		if (template.MaxDurability > 0 && template.armorClass > 0)
		{
			this.Components.Add(this.Repairable = new RepairableComponent(this, template));
			this.Components.Add(this.Buff = new BuffComponent(this));
			this.Components.Add(this.Armor = new CompositeArmorComponent(this, template, this.Repairable, this.Togglable, this.Buff));
		}
		bool flag = template.Slots.Any(new Func<Slot, bool>(ArmoredEquipmentItemClass.Class2334.class2334_0.method_0));
		if (template.speedPenaltyPercent != 0f || template.mousePenalty != 0f || template.weaponErgonomicPenalty != 0f || flag)
		{
			this.Components.Add(new EquipmentPenaltyComponent(this, template, flag));
		}
		GClass3378 gclass = new GClass3378(EItemAttributeId.BlindnessProtection);
		gclass.Name = EItemAttributeId.BlindnessProtection.GetName();
		gclass.Base = new Func<float>(this.method_11);
		gclass.StringValue = new Func<string>(this.method_12);
		gclass.DisplayType = new Func<EItemAttributeDisplayType>(ArmoredEquipmentItemClass.Class2334.class2334_0.method_1);
		base.AddOrReplaceAttribute(gclass, true);
	}

	// Token: 0x0600C8EC RID: 51436 RVA: 0x001FC990 File Offset: 0x001FAB90
	[OnDeserializing]
	public void method_10(StreamingContext context)
	{
		this.Buff.DisableComponent();
	}

	// Token: 0x0600C8ED RID: 51437 RVA: 0x001FC99D File Offset: 0x001FAB9D
	[CompilerGenerated]
	public float method_11()
	{
		return this.ArmoredEquipmentTemplateClass.BlindnessProtection;
	}

	// Token: 0x0600C8EE RID: 51438 RVA: 0x001FC9AA File Offset: 0x001FABAA
	[CompilerGenerated]
	public string method_12()
	{
		return string.Format("{0:P0}", this.ArmoredEquipmentTemplateClass.BlindnessProtection);
	}

	// Token: 0x04009D70 RID: 40304
	[GAttribute26]
	public readonly RepairableComponent Repairable;

	// Token: 0x04009D71 RID: 40305
	[GAttribute26]
	public readonly ArmorComponent Armor;

	// Token: 0x04009D72 RID: 40306
	[GAttribute26]
	public readonly TogglableComponent Togglable;

	// Token: 0x04009D73 RID: 40307
	[GAttribute26]
	public readonly FaceShieldComponent FaceShield;

	// Token: 0x04009D74 RID: 40308
	[GAttribute26]
	public BuffComponent Buff;

	// Token: 0x04009D75 RID: 40309
	[NonSerialized]
	public ArmoredEquipmentTemplateClass ArmoredEquipmentTemplateClass;

	// Token: 0x02003125 RID: 12581
	[CompilerGenerated]
	[Serializable]
	public class Class2334
	{
		// Token: 0x06013EEB RID: 81643 RVA: 0x00250929 File Offset: 0x0024EB29
		public bool method_0(Slot slot)
		{
			return slot is GClass3125;
		}

		// Token: 0x06013EEC RID: 81644 RVA: 0x00250934 File Offset: 0x0024EB34
		public EItemAttributeDisplayType method_1()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x04010A14 RID: 68116
		public static readonly ArmoredEquipmentItemClass.Class2334 class2334_0 = new ArmoredEquipmentItemClass.Class2334();

		// Token: 0x04010A15 RID: 68117
		public static Func<Slot, bool> func_0;

		// Token: 0x04010A16 RID: 68118
		public static Func<EItemAttributeDisplayType> func_1;
	}
}
