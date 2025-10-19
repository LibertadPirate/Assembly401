using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x020019F0 RID: 6640
public class RadioTransmitterItemClass : SpecItemItemClass, GInterface412, GInterface411<RadioTransmitterRecodableComponent>
{
	// Token: 0x170021EC RID: 8684
	// (get) Token: 0x0600CB46 RID: 52038 RVA: 0x001FE286 File Offset: 0x001FC486
	public RecodableComponent RecodableComponent
	{
		get
		{
			return this.RecodableComponent;
		}
	}

	// Token: 0x0600CB47 RID: 52039 RVA: 0x00559CE0 File Offset: 0x00557EE0
	public RadioTransmitterItemClass(string id, RadioTransmitterTemplateClass template) : base(id, template)
	{
		this.RadioTransmitterTemplateClass = template;
		this.Components.Add(this.RecodableComponent = new RadioTransmitterRecodableComponent(this, this.RadioTransmitterTemplateClass));
		List<ItemAttributeClass> attributes = this.Attributes;
		ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.CannotDroppedInRaid);
		itemAttributeClass.Name = EItemAttributeId.CannotDroppedInRaid.GetName();
		itemAttributeClass.StringValue = new Func<string>(RadioTransmitterItemClass.Class2376.class2376_0.method_0);
		itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(RadioTransmitterItemClass.Class2376.class2376_0.method_1);
		attributes.Add(itemAttributeClass);
	}

	// Token: 0x0600CB48 RID: 52040 RVA: 0x001FE28E File Offset: 0x001FC48E
	public bool IsEncoded()
	{
		return this.RecodableComponent.IsEncoded;
	}

	// Token: 0x0600CB49 RID: 52041 RVA: 0x001FE29B File Offset: 0x001FC49B
	public bool IsInitializedHandler()
	{
		return this.RecodableComponent.Handler != null;
	}

	// Token: 0x0600CB4A RID: 52042 RVA: 0x001FE2AB File Offset: 0x001FC4AB
	public RadioTransmitterRecodableComponent GetRecodableComponent()
	{
		return this.RecodableComponent;
	}

	// Token: 0x0600CB4B RID: 52043 RVA: 0x001FE2B3 File Offset: 0x001FC4B3
	public void InitializeHandler(Player player)
	{
		this.RecodableComponent.InitializeHandler(player);
	}

	// Token: 0x0600CB4C RID: 52044 RVA: 0x001FE2C1 File Offset: 0x001FC4C1
	public void OnAddRecodableItem(Player player)
	{
		RadioTransmitterHandlerClass handler = this.RecodableComponent.Handler;
		if (handler == null)
		{
			return;
		}
		handler.OnPlayerAddRecodableHandler(player);
	}

	// Token: 0x0600CB4D RID: 52045 RVA: 0x001FE2D9 File Offset: 0x001FC4D9
	public void OnRemoveRecodableItem()
	{
		RadioTransmitterHandlerClass handler = this.RecodableComponent.Handler;
		if (handler == null)
		{
			return;
		}
		handler.OnPlayerRemoveRecodableHandler();
	}

	// Token: 0x04009EB5 RID: 40629
	[NonSerialized]
	public RadioTransmitterTemplateClass RadioTransmitterTemplateClass;

	// Token: 0x04009EB6 RID: 40630
	[JsonProperty("RecodableComponent")]
	[GAttribute26]
	public readonly RadioTransmitterRecodableComponent RecodableComponent;

	// Token: 0x02003153 RID: 12627
	[CompilerGenerated]
	[Serializable]
	public class Class2376
	{
		// Token: 0x0601407E RID: 82046 RVA: 0x00251AA5 File Offset: 0x0024FCA5
		public string method_0()
		{
			return string.Empty;
		}

		// Token: 0x0601407F RID: 82047 RVA: 0x00251AAC File Offset: 0x0024FCAC
		public EItemAttributeDisplayType method_1()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x04010AD4 RID: 68308
		public static readonly RadioTransmitterItemClass.Class2376 class2376_0 = new RadioTransmitterItemClass.Class2376();

		// Token: 0x04010AD5 RID: 68309
		public static Func<string> func_0;

		// Token: 0x04010AD6 RID: 68310
		public static Func<EItemAttributeDisplayType> func_1;
	}
}
