using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001A30 RID: 6704
public class VisorsItemClass : ArmoredEquipmentItemClass
{
	// Token: 0x0600CC35 RID: 52277 RVA: 0x0055A9F0 File Offset: 0x00558BF0
	public VisorsItemClass(string id, VisorsTemplateClass template) : base(id, template)
	{
		this.VisorsTemplateClass = template;
		GClass3378 gclass = new GClass3378(EItemAttributeId.BlindnessProtection);
		gclass.Name = EItemAttributeId.BlindnessProtection.GetName();
		gclass.Base = new Func<float>(this.method_13);
		gclass.StringValue = new Func<string>(this.method_14);
		gclass.DisplayType = new Func<EItemAttributeDisplayType>(VisorsItemClass.Class2390.class2390_0.method_0);
		base.AddOrReplaceAttribute(gclass, true);
	}

	// Token: 0x0600CC36 RID: 52278 RVA: 0x001FEBCE File Offset: 0x001FCDCE
	[CompilerGenerated]
	public float method_13()
	{
		return this.VisorsTemplateClass.BlindnessProtection;
	}

	// Token: 0x0600CC37 RID: 52279 RVA: 0x001FEBDB File Offset: 0x001FCDDB
	[CompilerGenerated]
	public string method_14()
	{
		return string.Format("{0:P0}", this.VisorsTemplateClass.BlindnessProtection);
	}

	// Token: 0x04009F3B RID: 40763
	[NonSerialized]
	public VisorsTemplateClass VisorsTemplateClass;

	// Token: 0x02003161 RID: 12641
	[CompilerGenerated]
	[Serializable]
	public class Class2390
	{
		// Token: 0x060140CB RID: 82123 RVA: 0x00251D57 File Offset: 0x0024FF57
		public EItemAttributeDisplayType method_0()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x04010B05 RID: 68357
		public static readonly VisorsItemClass.Class2390 class2390_0 = new VisorsItemClass.Class2390();

		// Token: 0x04010B06 RID: 68358
		public static Func<EItemAttributeDisplayType> func_0;
	}
}
