using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x020019F9 RID: 6649
	public class ResourceComponent : GClass3379, GInterface413, IItemComponent, IRelativeComponent
	{
		// Token: 0x170021F9 RID: 8697
		// (get) Token: 0x0600CB64 RID: 52068 RVA: 0x001FE3CF File Offset: 0x001FC5CF
		// (set) Token: 0x0600CB65 RID: 52069 RVA: 0x001FE3D7 File Offset: 0x001FC5D7
		[GAttribute25]
		public float Value { get; set; }

		// Token: 0x170021FA RID: 8698
		// (get) Token: 0x0600CB66 RID: 52070 RVA: 0x001FE3E0 File Offset: 0x001FC5E0
		public float MaxResource
		{
			get
			{
				return this.Ginterface414_0.MaxResource;
			}
		}

		// Token: 0x170021FB RID: 8699
		// (get) Token: 0x0600CB67 RID: 52071 RVA: 0x001FE3ED File Offset: 0x001FC5ED
		public float RelativeValue
		{
			get
			{
				return this.Value / this.MaxResource;
			}
		}

		// Token: 0x0600CB68 RID: 52072 RVA: 0x00559F04 File Offset: 0x00558104
		public ResourceComponent(Item item, GInterface414 template) : base(item)
		{
			this.Ginterface414_0 = template;
			this.Value = template.MaxResource;
			GClass3378 gclass = new GClass3378(EItemAttributeId.Resource);
			gclass.Name = EItemAttributeId.Resource.GetName();
			gclass.Base = new Func<float>(this.method_0);
			gclass.StringValue = new Func<string>(this.method_1);
			gclass.DisplayType = new Func<EItemAttributeDisplayType>(ResourceComponent.Class2377.class2377_0.method_0);
			gclass.Range = new Vector2(0f, this.MaxResource);
			item.SafelyAddAttributeToList(gclass);
		}

		// Token: 0x0600CB69 RID: 52073 RVA: 0x001FE3FC File Offset: 0x001FC5FC
		[CompilerGenerated]
		public float method_0()
		{
			return this.Value;
		}

		// Token: 0x0600CB6A RID: 52074 RVA: 0x00559FA4 File Offset: 0x005581A4
		[CompilerGenerated]
		public string method_1()
		{
			return this.Value.ToString("0.00");
		}

		// Token: 0x04009EC0 RID: 40640
		[CompilerGenerated]
		[NonSerialized]
		public float Float_0;

		// Token: 0x04009EC1 RID: 40641
		[NonSerialized]
		public GInterface414 Ginterface414_0;

		// Token: 0x02003154 RID: 12628
		[CompilerGenerated]
		[Serializable]
		public class Class2377
		{
			// Token: 0x06014082 RID: 82050 RVA: 0x00251AC3 File Offset: 0x0024FCC3
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x04010AD7 RID: 68311
			public static readonly ResourceComponent.Class2377 class2377_0 = new ResourceComponent.Class2377();

			// Token: 0x04010AD8 RID: 68312
			public static Func<EItemAttributeDisplayType> func_0;
		}
	}
}
