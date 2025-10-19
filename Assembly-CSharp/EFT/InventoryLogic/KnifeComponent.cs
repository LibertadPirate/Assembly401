using System;
using System.Runtime.CompilerServices;

namespace EFT.InventoryLogic
{
	// Token: 0x020018DA RID: 6362
	public class KnifeComponent : GClass3379
	{
		// Token: 0x0600C67E RID: 50814 RVA: 0x0054EEA4 File Offset: 0x0054D0A4
		public KnifeComponent(Item item, GInterface395 template) : base(item)
		{
			this.Template = template;
			Item item2 = this.Item;
			ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.KnifeHitRadius);
			itemAttributeClass.Name = EItemAttributeId.KnifeHitRadius.GetName();
			itemAttributeClass.Base = new Func<float>(this.method_0);
			itemAttributeClass.StringValue = new Func<string>(this.method_1);
			itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(KnifeComponent.Class2300.class2300_0.method_0);
			item2.SafelyAddAttributeToList(itemAttributeClass);
			Item item3 = this.Item;
			ItemAttributeClass itemAttributeClass2 = new ItemAttributeClass(EItemAttributeId.KnifeHitSlashDam);
			itemAttributeClass2.Name = EItemAttributeId.KnifeHitSlashDam.GetName();
			itemAttributeClass2.Base = new Func<float>(this.method_2);
			itemAttributeClass2.StringValue = new Func<string>(this.method_3);
			itemAttributeClass2.DisplayType = new Func<EItemAttributeDisplayType>(KnifeComponent.Class2300.class2300_0.method_1);
			item3.SafelyAddAttributeToList(itemAttributeClass2);
			Item item4 = this.Item;
			ItemAttributeClass itemAttributeClass3 = new ItemAttributeClass(EItemAttributeId.KnifeHitStabDam);
			itemAttributeClass3.Name = EItemAttributeId.KnifeHitStabDam.GetName();
			itemAttributeClass3.Base = new Func<float>(this.method_4);
			itemAttributeClass3.StringValue = new Func<string>(this.method_5);
			itemAttributeClass3.DisplayType = new Func<EItemAttributeDisplayType>(KnifeComponent.Class2300.class2300_0.method_2);
			item4.SafelyAddAttributeToList(itemAttributeClass3);
		}

		// Token: 0x0600C67F RID: 50815 RVA: 0x001FB058 File Offset: 0x001F9258
		[CompilerGenerated]
		public float method_0()
		{
			return this.Template.KnifeHitRadius;
		}

		// Token: 0x0600C680 RID: 50816 RVA: 0x0054F008 File Offset: 0x0054D208
		[CompilerGenerated]
		public string method_1()
		{
			return this.Template.KnifeHitRadius.ToString() + " " + "meters".Localized(null);
		}

		// Token: 0x0600C681 RID: 50817 RVA: 0x001FB065 File Offset: 0x001F9265
		[CompilerGenerated]
		public float method_2()
		{
			return (float)this.Template.KnifeHitSlashDam;
		}

		// Token: 0x0600C682 RID: 50818 RVA: 0x0054F040 File Offset: 0x0054D240
		[CompilerGenerated]
		public string method_3()
		{
			return this.Template.KnifeHitSlashDam.ToString();
		}

		// Token: 0x0600C683 RID: 50819 RVA: 0x001FB073 File Offset: 0x001F9273
		[CompilerGenerated]
		public float method_4()
		{
			return (float)this.Template.KnifeHitStabDam;
		}

		// Token: 0x0600C684 RID: 50820 RVA: 0x0054F060 File Offset: 0x0054D260
		[CompilerGenerated]
		public string method_5()
		{
			return this.Template.KnifeHitStabDam.ToString();
		}

		// Token: 0x04009C2C RID: 39980
		public readonly GInterface395 Template;

		// Token: 0x020030EB RID: 12523
		[CompilerGenerated]
		[Serializable]
		public class Class2300
		{
			// Token: 0x06013E37 RID: 81463 RVA: 0x0024FF87 File Offset: 0x0024E187
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E38 RID: 81464 RVA: 0x0024FF8A File Offset: 0x0024E18A
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E39 RID: 81465 RVA: 0x0024FF8D File Offset: 0x0024E18D
			public EItemAttributeDisplayType method_2()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0401097D RID: 67965
			public static readonly KnifeComponent.Class2300 class2300_0 = new KnifeComponent.Class2300();

			// Token: 0x0401097E RID: 67966
			public static Func<EItemAttributeDisplayType> func_0;

			// Token: 0x0401097F RID: 67967
			public static Func<EItemAttributeDisplayType> func_1;

			// Token: 0x04010980 RID: 67968
			public static Func<EItemAttributeDisplayType> func_2;
		}
	}
}
