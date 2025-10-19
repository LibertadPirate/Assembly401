using System;
using System.Runtime.CompilerServices;

namespace EFT.InventoryLogic
{
	// Token: 0x020018E5 RID: 6373
	public class MedKitComponent : GClass3379, IRelativeComponent, IItemComponent
	{
		// Token: 0x17002007 RID: 8199
		// (get) Token: 0x0600C6A7 RID: 50855 RVA: 0x001FB1EE File Offset: 0x001F93EE
		public int MaxHpResource
		{
			get
			{
				return this.IMedkitResource.MaxHpResource;
			}
		}

		// Token: 0x17002008 RID: 8200
		// (get) Token: 0x0600C6A8 RID: 50856 RVA: 0x001FB1FB File Offset: 0x001F93FB
		public float HpResourceRate
		{
			get
			{
				return this.IMedkitResource.HpResourceRate;
			}
		}

		// Token: 0x17002009 RID: 8201
		// (get) Token: 0x0600C6A9 RID: 50857 RVA: 0x001FB208 File Offset: 0x001F9408
		public EBodyPart[] BodyPartPriority
		{
			get
			{
				return this.IMedkitResource.BodyPartPriority;
			}
		}

		// Token: 0x1700200A RID: 8202
		// (get) Token: 0x0600C6AA RID: 50858 RVA: 0x001FB215 File Offset: 0x001F9415
		public float RelativeValue
		{
			get
			{
				return this.HpResource / (float)this.MaxHpResource;
			}
		}

		// Token: 0x0600C6AB RID: 50859 RVA: 0x0054F388 File Offset: 0x0054D588
		public MedKitComponent(Item item, IMedkitResource template) : base(item)
		{
			this.IMedkitResource = template;
			this.HpResource = (float)template.MaxHpResource;
			Item item2 = this.Item;
			ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.HpResource);
			itemAttributeClass.Name = EItemAttributeId.HpResource.GetName();
			itemAttributeClass.Base = new Func<float>(this.method_0);
			itemAttributeClass.StringValue = new Func<string>(this.method_1);
			itemAttributeClass.FullStringValue = new Func<string>(this.method_2);
			itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(MedKitComponent.Class2302.class2302_0.method_0);
			item2.SafelyAddAttributeToList(itemAttributeClass);
		}

		// Token: 0x0600C6AC RID: 50860 RVA: 0x001FB225 File Offset: 0x001F9425
		[CompilerGenerated]
		public float method_0()
		{
			return (float)this.MaxHpResource;
		}

		// Token: 0x0600C6AD RID: 50861 RVA: 0x0054F430 File Offset: 0x0054D630
		[CompilerGenerated]
		public string method_1()
		{
			return string.Concat(new string[]
			{
				((int)this.HpResource).ToString(),
				"/",
				this.MaxHpResource.ToString(),
				" ",
				"HP".Localized(null)
			});
		}

		// Token: 0x0600C6AE RID: 50862 RVA: 0x0054F48C File Offset: 0x0054D68C
		[CompilerGenerated]
		public string method_2()
		{
			return string.Concat(new string[]
			{
				((int)this.HpResource).ToString(),
				"/",
				this.MaxHpResource.ToString(),
				" ",
				"HP".Localized(null)
			});
		}

		// Token: 0x04009C3F RID: 39999
		[GAttribute25]
		public float HpResource;

		// Token: 0x04009C40 RID: 40000
		[NonSerialized]
		public IMedkitResource IMedkitResource;

		// Token: 0x020030ED RID: 12525
		[CompilerGenerated]
		[Serializable]
		public class Class2302
		{
			// Token: 0x06013E3F RID: 81471 RVA: 0x0024FFC7 File Offset: 0x0024E1C7
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x04010983 RID: 67971
			public static readonly MedKitComponent.Class2302 class2302_0 = new MedKitComponent.Class2302();

			// Token: 0x04010984 RID: 67972
			public static Func<EItemAttributeDisplayType> func_0;
		}
	}
}
