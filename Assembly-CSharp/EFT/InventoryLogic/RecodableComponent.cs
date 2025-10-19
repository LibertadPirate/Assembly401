using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace EFT.InventoryLogic
{
	// Token: 0x020018ED RID: 6381
	public class RecodableComponent : GClass3379
	{
		// Token: 0x1400035C RID: 860
		// (add) Token: 0x0600C6C8 RID: 50888 RVA: 0x0054F6CC File Offset: 0x0054D8CC
		// (remove) Token: 0x0600C6C9 RID: 50889 RVA: 0x0054F704 File Offset: 0x0054D904
		public event Action<bool> OnRecodableStateChanged
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600C6CA RID: 50890 RVA: 0x001FB2E1 File Offset: 0x001F94E1
		public RecodableComponent(Item item, GInterface410 template) : base(item)
		{
			this.Ginterface410_0 = template;
			this.AddRecodableAttribute(item);
		}

		// Token: 0x0600C6CB RID: 50891 RVA: 0x0054F73C File Offset: 0x0054D93C
		public void AddRecodableAttribute(Item item)
		{
			List<ItemAttributeClass> attributes = item.Attributes;
			ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.EncodeState);
			itemAttributeClass.Name = EItemAttributeId.EncodeState.GetName();
			itemAttributeClass.StringValue = new Func<string>(this.method_0);
			itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(RecodableComponent.Class2303.class2303_0.method_0);
			attributes.Add(itemAttributeClass);
		}

		// Token: 0x0600C6CC RID: 50892 RVA: 0x001FB2F8 File Offset: 0x001F94F8
		public virtual string GetAttributeValue()
		{
			if (!this.IsEncoded)
			{
				return "<color=red>" + "RecodableItem/AttributeValues/Decoded".Localized(null) + "</color>";
			}
			return "<color=green>" + "RecodableItem/AttributeValues/Encoded".Localized(null) + "</color>";
		}

		// Token: 0x0600C6CD RID: 50893 RVA: 0x001FB337 File Offset: 0x001F9537
		public virtual void SetEncoded(bool value)
		{
			if (this.IsEncoded != value)
			{
				this.IsEncoded = value;
				this.Item.UpdateAttributes();
				Action<bool> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(value);
			}
		}

		// Token: 0x0600C6CE RID: 50894 RVA: 0x001FB36A File Offset: 0x001F956A
		[CompilerGenerated]
		public string method_0()
		{
			return this.GetAttributeValue();
		}

		// Token: 0x04009C4F RID: 40015
		[NonSerialized]
		public const string ENCODED = "RecodableItem/AttributeValues/Encoded";

		// Token: 0x04009C50 RID: 40016
		[NonSerialized]
		public const string DECODED = "RecodableItem/AttributeValues/Decoded";

		// Token: 0x04009C51 RID: 40017
		[GAttribute25]
		public bool IsEncoded;

		// Token: 0x04009C52 RID: 40018
		[NonSerialized]
		public GInterface410 Ginterface410_0;

		// Token: 0x04009C53 RID: 40019
		[CompilerGenerated]
		private Action<bool> action_0;

		// Token: 0x020030EF RID: 12527
		[CompilerGenerated]
		[Serializable]
		public class Class2303
		{
			// Token: 0x06013E42 RID: 81474 RVA: 0x0024FFDE File Offset: 0x0024E1DE
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0401098B RID: 67979
			public static readonly RecodableComponent.Class2303 class2303_0 = new RecodableComponent.Class2303();

			// Token: 0x0401098C RID: 67980
			public static Func<EItemAttributeDisplayType> func_0;
		}
	}
}
