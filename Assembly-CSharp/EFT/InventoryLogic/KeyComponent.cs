using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace EFT.InventoryLogic
{
	// Token: 0x020018D8 RID: 6360
	public class KeyComponent : GClass3379, IRelativeComponent, IItemComponent
	{
		// Token: 0x17001FE2 RID: 8162
		// (get) Token: 0x0600C667 RID: 50791 RVA: 0x001FB01C File Offset: 0x001F921C
		public float RelativeValue
		{
			get
			{
				return 1f - (float)this.NumberOfUsages / (float)this.Template.MaximumNumberOfUsage;
			}
		}

		// Token: 0x0600C668 RID: 50792 RVA: 0x0054ED4C File Offset: 0x0054CF4C
		public KeyComponent(Item item, GInterface394 template)
		{
			KeyComponent.Class2299 @class = new KeyComponent.Class2299();
			@class.template = template;
			base..ctor(item);
			@class.keyComponent_0 = this;
			this.Template = @class.template;
			@class.maximumUsages = @class.template.MaximumNumberOfUsage;
			List<ItemAttributeClass> attributes = item.Attributes;
			ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.Keys);
			itemAttributeClass.Name = EItemAttributeId.Keys.GetName();
			itemAttributeClass.StringValue = new Func<string>(@class.method_0);
			itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(KeyComponent.Class2298.class2298_0.method_0);
			attributes.Add(itemAttributeClass);
			if (@class.template.MaximumNumberOfUsage > 0)
			{
				List<ItemAttributeClass> attributes2 = item.Attributes;
				ItemAttributeClass itemAttributeClass2 = new ItemAttributeClass(EItemAttributeId.KeyUses);
				itemAttributeClass2.Name = EItemAttributeId.KeyUses.GetName();
				itemAttributeClass2.StringValue = new Func<string>(@class.method_1);
				itemAttributeClass2.DisplayType = new Func<EItemAttributeDisplayType>(KeyComponent.Class2298.class2298_0.method_1);
				attributes2.Add(itemAttributeClass2);
			}
		}

		// Token: 0x0600C669 RID: 50793 RVA: 0x0054EE58 File Offset: 0x0054D058
		public string method_0(int usage)
		{
			if (usage == 1)
			{
				return string.Format(KeyComponent.RedColorFormat, "keycard_single".Localized(null));
			}
			if (usage <= 1)
			{
				return string.Format(KeyComponent.CyanColorFormat, "keycard_unlimited".Localized(null));
			}
			return "keycard_reusable".Localized(null);
		}

		// Token: 0x04009C24 RID: 39972
		[NonSerialized]
		public const string String_0 = "keycard_single";

		// Token: 0x04009C25 RID: 39973
		[NonSerialized]
		public const string String_1 = "keycard_reusable";

		// Token: 0x04009C26 RID: 39974
		[NonSerialized]
		public const string String_2 = "keycard_unlimited";

		// Token: 0x04009C27 RID: 39975
		[GAttribute25]
		public int NumberOfUsages;

		// Token: 0x04009C28 RID: 39976
		public readonly GInterface394 Template;

		// Token: 0x04009C29 RID: 39977
		public static readonly string RedColorFormat = "<color=#C40000FF>{0}</color>";

		// Token: 0x04009C2A RID: 39978
		public static readonly string WhiteColorFormat = "<color=#FFFFFFFF>{0}</color>";

		// Token: 0x04009C2B RID: 39979
		public static readonly string CyanColorFormat = "<color=#54C1FFFF>{0}</color>";

		// Token: 0x020030E9 RID: 12521
		[CompilerGenerated]
		[Serializable]
		public class Class2298
		{
			// Token: 0x06013E30 RID: 81456 RVA: 0x0024FF52 File Offset: 0x0024E152
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013E31 RID: 81457 RVA: 0x0024FF55 File Offset: 0x0024E155
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x04010977 RID: 67959
			public static readonly KeyComponent.Class2298 class2298_0 = new KeyComponent.Class2298();

			// Token: 0x04010978 RID: 67960
			public static Func<EItemAttributeDisplayType> func_0;

			// Token: 0x04010979 RID: 67961
			public static Func<EItemAttributeDisplayType> func_1;
		}

		// Token: 0x020030EA RID: 12522
		[CompilerGenerated]
		public class Class2299
		{
			// Token: 0x06013E33 RID: 81459 RVA: 0x0024FF60 File Offset: 0x0024E160
			public string method_0()
			{
				return this.keyComponent_0.method_0(this.maximumUsages);
			}

			// Token: 0x06013E34 RID: 81460 RVA: 0x006DE210 File Offset: 0x006DC410
			public string method_1()
			{
				int num = this.template.MaximumNumberOfUsage - this.keyComponent_0.NumberOfUsages;
				bool flag = this.maximumUsages > 1 && num == 1;
				return string.Format("{0}/{1}", flag ? string.Format(KeyComponent.RedColorFormat, num) : num.ToString(), this.template.MaximumNumberOfUsage);
			}

			// Token: 0x0401097A RID: 67962
			public KeyComponent keyComponent_0;

			// Token: 0x0401097B RID: 67963
			public GInterface394 template;

			// Token: 0x0401097C RID: 67964
			public int maximumUsages;
		}
	}
}
