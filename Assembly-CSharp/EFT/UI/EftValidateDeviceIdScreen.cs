using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.UI.Screens;

namespace EFT.UI
{
	// Token: 0x02001DE4 RID: 7652
	public class EftValidateDeviceIdScreen : ValidateDeviceIdScreen<EftValidateDeviceIdScreen.GClass3869, EEftScreenType>
	{
		// Token: 0x0200344F RID: 13391
		public class GClass3869 : CurrentScreenSingletonClass.GClass3861<EftValidateDeviceIdScreen.GClass3869, ValidateDeviceIdScreen<EftValidateDeviceIdScreen.GClass3869, EEftScreenType>>, GInterface491
		{
			// Token: 0x170033ED RID: 13293
			// (get) Token: 0x06014B3D RID: 84797 RVA: 0x00258A6F File Offset: 0x00256C6F
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.ValidateDeviceId;
				}
			}

			// Token: 0x140004A4 RID: 1188
			// (add) Token: 0x06014B3E RID: 84798 RVA: 0x006F98AC File Offset: 0x006F7AAC
			// (remove) Token: 0x06014B3F RID: 84799 RVA: 0x006F98E4 File Offset: 0x006F7AE4
			public event Action<string> OnValidateDeviceId
			{
				[CompilerGenerated]
				add
				{
					Action<string> action = this.action_2;
					Action<string> action2;
					do
					{
						action2 = action;
						Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<string>>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action<string> action = this.action_2;
					Action<string> action2;
					do
					{
						action2 = action;
						Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<string>>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x170033EE RID: 13294
			// (get) Token: 0x06014B40 RID: 84800 RVA: 0x00258A72 File Offset: 0x00256C72
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x06014B41 RID: 84801 RVA: 0x00258A75 File Offset: 0x00256C75
			public void ValidateDeviceId(string deviceId)
			{
				Action<string> action = this.action_2;
				if (action == null)
				{
					return;
				}
				action(deviceId);
			}

			// Token: 0x06014B42 RID: 84802 RVA: 0x00258A88 File Offset: 0x00256C88
			public void ErrorShow(string err)
			{
				if (!base.Closed)
				{
					this.Gparam_0.ErrorShow(err);
				}
			}

			// Token: 0x0401162F RID: 71215
			[CompilerGenerated]
			private Action<string> action_2;
		}
	}
}
