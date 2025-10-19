using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;

namespace EFT.InventoryLogic
{
	// Token: 0x020018EC RID: 6380
	public class RadioTransmitterRecodableComponent : RecodableComponent
	{
		// Token: 0x17002015 RID: 8213
		// (get) Token: 0x0600C6BD RID: 50877 RVA: 0x001FB26E File Offset: 0x001F946E
		public RadioTransmitterStatus Status
		{
			get
			{
				return this.RadioTransmitterStatus_0;
			}
		}

		// Token: 0x17002016 RID: 8214
		// (get) Token: 0x0600C6BE RID: 50878 RVA: 0x001FB276 File Offset: 0x001F9476
		public RadioTransmitterHandlerClass Handler
		{
			get
			{
				return this.RadioTransmitterHandlerClass;
			}
		}

		// Token: 0x1400035A RID: 858
		// (add) Token: 0x0600C6BF RID: 50879 RVA: 0x0054F510 File Offset: 0x0054D710
		// (remove) Token: 0x0600C6C0 RID: 50880 RVA: 0x0054F548 File Offset: 0x0054D748
		public event Action<bool> OnRadioTransmitterStateChanged
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_1;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_1;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400035B RID: 859
		// (add) Token: 0x0600C6C1 RID: 50881 RVA: 0x0054F580 File Offset: 0x0054D780
		// (remove) Token: 0x0600C6C2 RID: 50882 RVA: 0x0054F5B8 File Offset: 0x0054D7B8
		public event Action<RadioTransmitterStatus> OnRadioTransmitterStatusChanged
		{
			[CompilerGenerated]
			add
			{
				Action<RadioTransmitterStatus> action = this.action_2;
				Action<RadioTransmitterStatus> action2;
				do
				{
					action2 = action;
					Action<RadioTransmitterStatus> value2 = (Action<RadioTransmitterStatus>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<RadioTransmitterStatus>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<RadioTransmitterStatus> action = this.action_2;
				Action<RadioTransmitterStatus> action2;
				do
				{
					action2 = action;
					Action<RadioTransmitterStatus> value2 = (Action<RadioTransmitterStatus>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<RadioTransmitterStatus>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600C6C3 RID: 50883 RVA: 0x001FB27E File Offset: 0x001F947E
		public RadioTransmitterRecodableComponent(Item item, GInterface410 template) : base(item, template)
		{
			if (this.IsEncoded)
			{
				this.RadioTransmitterStatus_0 = RadioTransmitterStatus.Green;
				return;
			}
			this.RadioTransmitterStatus_0 = RadioTransmitterStatus.Red;
		}

		// Token: 0x0600C6C4 RID: 50884 RVA: 0x001FB29F File Offset: 0x001F949F
		public override void SetEncoded(bool value)
		{
			base.SetEncoded(value);
			if (this.RadioTransmitterHandlerClass == null)
			{
				this.RadioTransmitterStatus_0 = (this.IsEncoded ? RadioTransmitterStatus.Green : RadioTransmitterStatus.Red);
			}
		}

		// Token: 0x0600C6C5 RID: 50885 RVA: 0x001FB2C2 File Offset: 0x001F94C2
		public void SetStatus(RadioTransmitterStatus status)
		{
			this.RadioTransmitterStatus_0 = status;
			Action<RadioTransmitterStatus> action = this.action_2;
			if (action == null)
			{
				return;
			}
			action(this.RadioTransmitterStatus_0);
		}

		// Token: 0x0600C6C6 RID: 50886 RVA: 0x0054F5F0 File Offset: 0x0054D7F0
		public void InitializeHandler(Player player)
		{
			if (this.RadioTransmitterHandlerClass == null)
			{
				this.RadioTransmitterHandlerClass = new RadioTransmitterHandlerClass(this, player);
				return;
			}
			LocalPlayer localPlayer = player as LocalPlayer;
			if (localPlayer != null)
			{
				this.RadioTransmitterHandlerClass.ReInitInOfflineGame(this, localPlayer);
			}
		}

		// Token: 0x0600C6C7 RID: 50887 RVA: 0x0054F62C File Offset: 0x0054D82C
		public override string GetAttributeValue()
		{
			bool flag = Singleton<AbstractGame>.Instance is HideoutGame;
			if (this.RadioTransmitterHandlerClass == null || flag)
			{
				return base.GetAttributeValue();
			}
			RadioTransmitterStatus status = ((RadioTransmitterItemClass)this.Item).RecodableComponent.Status;
			if (status == RadioTransmitterStatus.Green)
			{
				return "<color=green>" + "RecodableItem/AttributeValues/Encoded".Localized(null) + "</color>";
			}
			if (status == RadioTransmitterStatus.Yellow)
			{
				return "<color=yellow>" + "RadioTransmitter/AttributeValues/Blocked".Localized(null) + "</color>";
			}
			return "<color=red>" + "RecodableItem/AttributeValues/Decoded".Localized(null) + "</color>";
		}

		// Token: 0x04009C4A RID: 40010
		[NonSerialized]
		public const string String_0 = "RadioTransmitter/AttributeValues/Blocked";

		// Token: 0x04009C4B RID: 40011
		[NonSerialized]
		public RadioTransmitterStatus RadioTransmitterStatus_0;

		// Token: 0x04009C4C RID: 40012
		[NonSerialized]
		public RadioTransmitterHandlerClass RadioTransmitterHandlerClass;

		// Token: 0x04009C4D RID: 40013
		[CompilerGenerated]
		private Action<bool> action_1;

		// Token: 0x04009C4E RID: 40014
		[CompilerGenerated]
		private Action<RadioTransmitterStatus> action_2;
	}
}
