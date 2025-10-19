using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001A0C RID: 6668
public class SightsItemClass : FunctionalModItemClass
{
	// Token: 0x0600CBB6 RID: 52150 RVA: 0x0055A24C File Offset: 0x0055844C
	public SightsItemClass(string id, SightsTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.Sight = new SightComponent(this, template));
		this.method_28(template);
	}

	// Token: 0x0600CBB7 RID: 52151 RVA: 0x0055A284 File Offset: 0x00558484
	public void method_28(SightsTemplateClass template)
	{
		SightsItemClass.Class2381 @class = new SightsItemClass.Class2381();
		@class.cratesStr = string.Empty;
		bool flag = false;
		for (int i = 0; i < template.Zooms.Length; i++)
		{
			float num = -1f;
			for (int j = 0; j < template.Zooms[i].Length; j++)
			{
				float num2 = template.Zooms[i][j];
				if (num2 > 1f)
				{
					flag = true;
				}
				if (num != num2)
				{
					if (j != 0)
					{
						@class.cratesStr += "-";
					}
					@class.cratesStr = @class.cratesStr + num2.ToString() + "x";
					num = num2;
				}
			}
			if (i != template.Zooms.Length - 1)
			{
				@class.cratesStr += "/";
			}
		}
		if (!flag)
		{
			return;
		}
		List<ItemAttributeClass> attributes = this.Attributes;
		GClass3378 gclass = new GClass3378(EItemAttributeId.OpticCrate);
		gclass.Name = EItemAttributeId.OpticCrate.GetName();
		gclass.Base = new Func<float>(SightsItemClass.Class2380.class2380_0.method_0);
		gclass.StringValue = new Func<string>(@class.method_0);
		gclass.DisplayType = new Func<EItemAttributeDisplayType>(SightsItemClass.Class2380.class2380_0.method_1);
		attributes.Add(gclass);
	}

	// Token: 0x04009EEF RID: 40687
	[GAttribute26]
	public readonly SightComponent Sight;

	// Token: 0x02003157 RID: 12631
	[CompilerGenerated]
	[Serializable]
	public class Class2380
	{
		// Token: 0x06014091 RID: 82065 RVA: 0x00251B56 File Offset: 0x0024FD56
		public float method_0()
		{
			return 0f;
		}

		// Token: 0x06014092 RID: 82066 RVA: 0x00251B5D File Offset: 0x0024FD5D
		public EItemAttributeDisplayType method_1()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x04010AE0 RID: 68320
		public static readonly SightsItemClass.Class2380 class2380_0 = new SightsItemClass.Class2380();

		// Token: 0x04010AE1 RID: 68321
		public static Func<float> func_0;

		// Token: 0x04010AE2 RID: 68322
		public static Func<EItemAttributeDisplayType> func_1;
	}

	// Token: 0x02003158 RID: 12632
	[CompilerGenerated]
	public class Class2381
	{
		// Token: 0x06014094 RID: 82068 RVA: 0x00251B68 File Offset: 0x0024FD68
		public string method_0()
		{
			return this.cratesStr;
		}

		// Token: 0x04010AE3 RID: 68323
		public string cratesStr;
	}
}
