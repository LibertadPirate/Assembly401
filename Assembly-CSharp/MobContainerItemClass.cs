using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x020019CF RID: 6607
public class MobContainerItemClass : SearchableItemItemClass
{
	// Token: 0x170021C3 RID: 8643
	// (get) Token: 0x0600CADB RID: 51931 RVA: 0x001FDEC7 File Offset: 0x001FC0C7
	public bool isSecured
	{
		get
		{
			return base.GetTemplate<MobContainerTemplateClass>().isSecured;
		}
	}

	// Token: 0x170021C4 RID: 8644
	// (get) Token: 0x0600CADC RID: 51932 RVA: 0x001FDED4 File Offset: 0x001FC0D4
	public int sizeWidth
	{
		get
		{
			return base.GetTemplate<MobContainerTemplateClass>().sizeWidth;
		}
	}

	// Token: 0x170021C5 RID: 8645
	// (get) Token: 0x0600CADD RID: 51933 RVA: 0x001FDEE1 File Offset: 0x001FC0E1
	public int sizeHeight
	{
		get
		{
			return base.GetTemplate<MobContainerTemplateClass>().sizeHeight;
		}
	}

	// Token: 0x0600CADE RID: 51934 RVA: 0x005593CC File Offset: 0x005575CC
	public MobContainerItemClass(string id, MobContainerTemplateClass template) : base(id, template)
	{
		this.Attributes = new List<ItemAttributeClass>();
		List<ItemAttributeClass> attributes = this.Attributes;
		GClass3378 gclass = new GClass3378(EItemAttributeId.ContainerSize);
		gclass.Name = "CONTAINER TYPE";
		gclass.StringValue = new Func<string>(this.method_12);
		gclass.DisplayType = new Func<EItemAttributeDisplayType>(MobContainerItemClass.Class2371.class2371_0.method_0);
		attributes.Add(gclass);
		List<ItemAttributeClass> attributes2 = this.Attributes;
		GClass3378 gclass2 = new GClass3378(EItemAttributeId.ContainerSize);
		gclass2.Name = "SIZE";
		gclass2.StringValue = new Func<string>(this.method_13);
		gclass2.DisplayType = new Func<EItemAttributeDisplayType>(MobContainerItemClass.Class2371.class2371_0.method_1);
		attributes2.Add(gclass2);
	}

	// Token: 0x170021C6 RID: 8646
	// (get) Token: 0x0600CADF RID: 51935 RVA: 0x001FDEEE File Offset: 0x001FC0EE
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = this.method_14().GetEnumerator();
			for (;;)
			{
				try
				{
					IL_59:
					if (!enumerator.MoveNext())
					{
						break;
					}
					goto IL_85;
					IL_51:
					goto IL_59;
				}
				finally
				{
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				break;
				IL_85:
				EItemInfoButton eitemInfoButton = enumerator.Current;
				yield return eitemInfoButton;
				goto IL_51;
			}
			enumerator = null;
			yield return EItemInfoButton.Equip;
			yield return EItemInfoButton.Unequip;
			yield return EItemInfoButton.Open;
			yield break;
			yield break;
		}
	}

	// Token: 0x0600CAE0 RID: 51936 RVA: 0x001FDEFE File Offset: 0x001FC0FE
	[CompilerGenerated]
	public string method_12()
	{
		if (!this.isSecured)
		{
			return "NOT SECURED".Localized(null);
		}
		return "SECURED".Localized(null);
	}

	// Token: 0x0600CAE1 RID: 51937 RVA: 0x00559494 File Offset: 0x00557694
	[CompilerGenerated]
	public string method_13()
	{
		return this.sizeWidth.ToString() + "x" + this.sizeHeight.ToString();
	}

	// Token: 0x0600CAE2 RID: 51938 RVA: 0x001FDF1F File Offset: 0x001FC11F
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_14()
	{
		return base.ItemInteractionButtons;
	}

	// Token: 0x0200314E RID: 12622
	[CompilerGenerated]
	[Serializable]
	public class Class2371
	{
		// Token: 0x06014058 RID: 82008 RVA: 0x0025198B File Offset: 0x0024FB8B
		public EItemAttributeDisplayType method_0()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x06014059 RID: 82009 RVA: 0x0025198E File Offset: 0x0024FB8E
		public EItemAttributeDisplayType method_1()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x04010AB9 RID: 68281
		public static readonly MobContainerItemClass.Class2371 class2371_0 = new MobContainerItemClass.Class2371();

		// Token: 0x04010ABA RID: 68282
		public static Func<EItemAttributeDisplayType> func_0;

		// Token: 0x04010ABB RID: 68283
		public static Func<EItemAttributeDisplayType> func_1;
	}
}
