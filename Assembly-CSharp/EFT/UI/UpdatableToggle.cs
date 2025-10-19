using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F56 RID: 8022
	public class UpdatableToggle : Toggle, GInterface490<bool>
	{
		// Token: 0x0600F763 RID: 63331 RVA: 0x0021ED53 File Offset: 0x0021CF53
		public override void Awake()
		{
			base.Awake();
			this.onValueChanged.AddListener(new UnityAction<bool>(this.method_0));
		}

		// Token: 0x0600F764 RID: 63332 RVA: 0x0021ED72 File Offset: 0x0021CF72
		public void UpdateValue(bool value, bool sendCallback = true, bool? min = null, bool? max = null)
		{
			this.Set(value, false);
			if (this.action_0 != null && sendCallback)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuCheckBox);
				this.action_0(value);
				return;
			}
		}

		// Token: 0x0600F765 RID: 63333 RVA: 0x0021EDA0 File Offset: 0x0021CFA0
		public void Bind(Action<bool> valueChanged)
		{
			this.action_0 = valueChanged;
		}

		// Token: 0x0600F766 RID: 63334 RVA: 0x0021EDA9 File Offset: 0x0021CFA9
		public bool CurrentValue()
		{
			return base.isOn;
		}

		// Token: 0x0600F768 RID: 63336 RVA: 0x005ED13C File Offset: 0x005EB33C
		[CompilerGenerated]
		public void method_0(bool arg)
		{
			this.UpdateValue(arg, true, null, null);
		}

		// Token: 0x0400BD74 RID: 48500
		private Action<bool> action_0;
	}
}
