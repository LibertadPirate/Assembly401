using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace EFT.InventoryLogic
{
	// Token: 0x020018F0 RID: 6384
	public class RepairKitComponent : GClass3379
	{
		// Token: 0x0600C6DC RID: 50908 RVA: 0x0054F9A8 File Offset: 0x0054DBA8
		public RepairKitComponent(Item item, RepairKitsTemplateClass template) : base(item)
		{
			this.RepairKitsTemplateClass = template;
			this.Resource = (float)template.MaxRepairResource;
			List<ItemAttributeClass> attributes = this.Item.Attributes;
			ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.RaidModdable);
			itemAttributeClass.Name = EItemAttributeId.CanBeUsedInRaid.GetName();
			itemAttributeClass.Base = new Func<float>(RepairKitComponent.Class2306.class2306_0.method_0);
			itemAttributeClass.StringValue = new Func<string>(RepairKitComponent.Class2306.class2306_0.method_1);
			itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(RepairKitComponent.Class2306.class2306_0.method_2);
			attributes.Add(itemAttributeClass);
			List<ItemAttributeClass> attributes2 = this.Item.Attributes;
			ItemAttributeClass itemAttributeClass2 = new ItemAttributeClass(EItemAttributeId.RepairResource);
			itemAttributeClass2.Name = EItemAttributeId.RepairResource.GetName();
			itemAttributeClass2.Base = new Func<float>(this.method_0);
			itemAttributeClass2.StringValue = new Func<string>(this.method_1);
			itemAttributeClass2.FullStringValue = new Func<string>(this.method_2);
			itemAttributeClass2.DisplayType = new Func<EItemAttributeDisplayType>(RepairKitComponent.Class2306.class2306_0.method_3);
			attributes2.Add(itemAttributeClass2);
		}

		// Token: 0x0600C6DD RID: 50909 RVA: 0x001FB39E File Offset: 0x001F959E
		[CompilerGenerated]
		public float method_0()
		{
			return (float)this.RepairKitsTemplateClass.MaxRepairResource;
		}

		// Token: 0x0600C6DE RID: 50910 RVA: 0x0054FAEC File Offset: 0x0054DCEC
		[CompilerGenerated]
		public string method_1()
		{
			return string.Concat(new string[]
			{
				this.Resource.ToString(),
				"/",
				this.RepairKitsTemplateClass.MaxRepairResource.ToString(),
				" ",
				"RP".Localized(null)
			});
		}

		// Token: 0x0600C6DF RID: 50911 RVA: 0x0054FB44 File Offset: 0x0054DD44
		[CompilerGenerated]
		public string method_2()
		{
			return string.Concat(new string[]
			{
				this.Resource.ToString(),
				"/",
				this.RepairKitsTemplateClass.MaxRepairResource.ToString(),
				" ",
				"RP".Localized(null)
			});
		}

		// Token: 0x04009C57 RID: 40023
		[GAttribute25]
		public float Resource;

		// Token: 0x04009C58 RID: 40024
		[NonSerialized]
		public RepairKitsTemplateClass RepairKitsTemplateClass;

		// Token: 0x020030F2 RID: 12530
		[CompilerGenerated]
		[Serializable]
		public class Class2306
		{
			// Token: 0x06013E4B RID: 81483 RVA: 0x00250035 File Offset: 0x0024E235
			public float method_0()
			{
				return 0f;
			}

			// Token: 0x06013E4C RID: 81484 RVA: 0x0025003C File Offset: 0x0024E23C
			public string method_1()
			{
				return "No".Localized(null).ToUpper();
			}

			// Token: 0x06013E4D RID: 81485 RVA: 0x0025004E File Offset: 0x0024E24E
			public EItemAttributeDisplayType method_2()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E4E RID: 81486 RVA: 0x00250051 File Offset: 0x0024E251
			public EItemAttributeDisplayType method_3()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x04010992 RID: 67986
			public static readonly RepairKitComponent.Class2306 class2306_0 = new RepairKitComponent.Class2306();

			// Token: 0x04010993 RID: 67987
			public static Func<float> func_0;

			// Token: 0x04010994 RID: 67988
			public static Func<string> func_1;

			// Token: 0x04010995 RID: 67989
			public static Func<EItemAttributeDisplayType> func_2;

			// Token: 0x04010996 RID: 67990
			public static Func<EItemAttributeDisplayType> func_3;
		}
	}
}
