using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace EFT.InventoryLogic
{
	// Token: 0x020018F1 RID: 6385
	public class SecretExitRequirementComponent : GClass3379
	{
		// Token: 0x0600C6E0 RID: 50912 RVA: 0x0054FB9C File Offset: 0x0054DD9C
		public SecretExitRequirementComponent(Item item) : base(item)
		{
			List<ItemAttributeClass> attributes = item.Attributes;
			ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.SecretExitRequirementComponent);
			itemAttributeClass.Name = EItemAttributeId.SecretExitRequirementComponent.GetName();
			itemAttributeClass.FullStringValue = new Func<string>(SecretExitRequirementComponent.Class2307.class2307_0.method_0);
			itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(SecretExitRequirementComponent.Class2307.class2307_0.method_1);
			attributes.Add(itemAttributeClass);
		}

		// Token: 0x020030F3 RID: 12531
		[CompilerGenerated]
		[Serializable]
		public class Class2307
		{
			// Token: 0x06013E51 RID: 81489 RVA: 0x00250068 File Offset: 0x0024E268
			public string method_0()
			{
				return (EItemAttributeId.SecretExitRequirementComponent.GetName() + "/Tooltip").Localized(null);
			}

			// Token: 0x06013E52 RID: 81490 RVA: 0x00250081 File Offset: 0x0024E281
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x04010997 RID: 67991
			public static readonly SecretExitRequirementComponent.Class2307 class2307_0 = new SecretExitRequirementComponent.Class2307();

			// Token: 0x04010998 RID: 67992
			public static Func<string> func_0;

			// Token: 0x04010999 RID: 67993
			public static Func<EItemAttributeDisplayType> func_1;
		}
	}
}
