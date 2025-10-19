using System;
using Bsg.GameSettings;
using EFT.InputSystem;
using UnityEngine;

namespace EFT.UI.Settings
{
	// Token: 0x02001F9B RID: 8091
	public abstract class SettingControl : UIInputNode
	{
		// Token: 0x170029C3 RID: 10691
		// (get) Token: 0x0600F97E RID: 63870
		public abstract Component TargetComponent { get; }

		// Token: 0x0600F97F RID: 63871 RVA: 0x002206B9 File Offset: 0x0021E8B9
		public void InitSetting(IGameSetting setting)
		{
			this.UI.Dispose();
			this.Text.LocalizationKey = setting.Key;
		}

		// Token: 0x0600F980 RID: 63872 RVA: 0x002206D7 File Offset: 0x0021E8D7
		public HoverTooltipArea GetOrCreateTooltip()
		{
			if (this.hoverTooltipArea_0 != null)
			{
				return this.hoverTooltipArea_0;
			}
			this.hoverTooltipArea_0 = this.Text.gameObject.AddComponent<HoverTooltipArea>();
			return this.hoverTooltipArea_0;
		}

		// Token: 0x0600F981 RID: 63873 RVA: 0x0022070A File Offset: 0x0021E90A
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600F982 RID: 63874 RVA: 0x0022070D File Offset: 0x0021E90D
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600F983 RID: 63875 RVA: 0x0022070F File Offset: 0x0021E90F
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600F984 RID: 63876 RVA: 0x00220712 File Offset: 0x0021E912
		public SettingControl()
		{
		}

		// Token: 0x0400BF20 RID: 48928
		[SerializeField]
		private LocalizedText Text;

		// Token: 0x0400BF21 RID: 48929
		private HoverTooltipArea hoverTooltipArea_0;

		// Token: 0x0400BF22 RID: 48930
		private UiElementBlocker uiElementBlocker_0;
	}
}
