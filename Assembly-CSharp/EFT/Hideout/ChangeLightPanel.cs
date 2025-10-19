using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.UI;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001465 RID: 5221
	public class ChangeLightPanel : UIElement
	{
		// Token: 0x14000280 RID: 640
		// (add) Token: 0x0600A73F RID: 42815 RVA: 0x004F5DF0 File Offset: 0x004F3FF0
		// (remove) Token: 0x0600A740 RID: 42816 RVA: 0x004F5E28 File Offset: 0x004F4028
		public event Action<Sprite> OnButtonSelected
		{
			[CompilerGenerated]
			add
			{
				Action<Sprite> action = this.action_0;
				Action<Sprite> action2;
				do
				{
					action2 = action;
					Action<Sprite> value2 = (Action<Sprite>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Sprite>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Sprite> action = this.action_0;
				Action<Sprite> action2;
				do
				{
					action2 = action;
					Action<Sprite> value2 = (Action<Sprite>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Sprite>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000281 RID: 641
		// (add) Token: 0x0600A741 RID: 42817 RVA: 0x004F5E60 File Offset: 0x004F4060
		// (remove) Token: 0x0600A742 RID: 42818 RVA: 0x004F5E98 File Offset: 0x004F4098
		public event Action<ELightingLevel> OnLightningSelected
		{
			[CompilerGenerated]
			add
			{
				Action<ELightingLevel> action = this.action_1;
				Action<ELightingLevel> action2;
				do
				{
					action2 = action;
					Action<ELightingLevel> value2 = (Action<ELightingLevel>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<ELightingLevel>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<ELightingLevel> action = this.action_1;
				Action<ELightingLevel> action2;
				do
				{
					action2 = action;
					Action<ELightingLevel> value2 = (Action<ELightingLevel>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<ELightingLevel>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600A743 RID: 42819 RVA: 0x004F5ED0 File Offset: 0x004F40D0
		public void Show()
		{
			using (Dictionary<ELightingLevel, ComplementaryButton>.Enumerator enumerator = this._lightButtons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ChangeLightPanel.Class2011 @class = new ChangeLightPanel.Class2011();
					@class.changeLightPanel_0 = this;
					KeyValuePair<ELightingLevel, ComplementaryButton> keyValuePair = enumerator.Current;
					ELightingLevel level;
					ComplementaryButton button;
					keyValuePair.Deconstruct(out level, out button);
					@class.level = level;
					@class.button = button;
					this.UI.AddDisposable<ComplementaryButton>(@class.button);
					@class.button.Show(new Action<bool>(@class.method_0), null, null, false, 0);
					@class.button.SetUnlockStatus(this.hashSet_0.Contains(@class.level));
					@class.button.SetTooltipMessages(new Func<string>(@class.method_1), null);
					if (@class.level == this.elightingLevel_0)
					{
						Action<Sprite> action = this.action_0;
						if (action != null)
						{
							action(@class.button.Icon);
						}
					}
				}
			}
		}

		// Token: 0x0600A744 RID: 42820 RVA: 0x001E718F File Offset: 0x001E538F
		public void Hide()
		{
			base.HideGameObject();
		}

		// Token: 0x0600A745 RID: 42821 RVA: 0x004F5FD8 File Offset: 0x004F41D8
		public string method_0(ELightingLevel level, ComplementaryButton button)
		{
			if (!button.IsUnlocked)
			{
				return "This light level has not been unlocked yet";
			}
			switch (level)
			{
			case ELightingLevel.Off:
				return "hideout/Disable all light";
			case ELightingLevel.Candles:
				return "hideout/Enable candles";
			case ELightingLevel.LightBulbs:
				return "hideout/Enable light bulbs";
			case ELightingLevel.FluorescentLamps:
				return "hideout/Enable gas lamps";
			default:
				if (level == ELightingLevel.ChristmasLights)
				{
					return "hideout/Enable christmas lights";
				}
				if (level != ELightingLevel.HalloweenLights)
				{
					return string.Empty;
				}
				return "hideout/Enable halloween lights";
			}
		}

		// Token: 0x0600A746 RID: 42822 RVA: 0x004F603C File Offset: 0x004F423C
		public void method_1(ELightingLevel level)
		{
			this.Hide();
			this.SetCurrentLightingLevel(level);
			Action<ELightingLevel> action = this.action_1;
			if (action != null)
			{
				action(level);
			}
			AudioClip clip;
			if (this._sounds.TryGetValue(level, out clip))
			{
				Singleton<GUISounds>.Instance.PlaySound(clip, true, false, 1f);
			}
		}

		// Token: 0x0600A747 RID: 42823 RVA: 0x004F608C File Offset: 0x004F428C
		public void SetCurrentLightingLevel(ELightingLevel level)
		{
			this.elightingLevel_0 = level;
			foreach (KeyValuePair<ELightingLevel, ComplementaryButton> keyValuePair in this._lightButtons)
			{
				ELightingLevel elightingLevel;
				ComplementaryButton complementaryButton;
				keyValuePair.Deconstruct(out elightingLevel, out complementaryButton);
				ELightingLevel elightingLevel2 = elightingLevel;
				ComplementaryButton complementaryButton2 = complementaryButton;
				bool flag = elightingLevel2 == this.elightingLevel_0;
				complementaryButton2.SetSelectedStatus(flag);
				if (flag)
				{
					Action<Sprite> action = this.action_0;
					if (action != null)
					{
						action(complementaryButton2.Icon);
					}
				}
			}
		}

		// Token: 0x0600A748 RID: 42824 RVA: 0x004F611C File Offset: 0x004F431C
		public void AddLightingLevel(ELightingLevel level, bool switchToNewLevel)
		{
			ComplementaryButton complementaryButton;
			if (!this._lightButtons.TryGetValue(level, out complementaryButton))
			{
				return;
			}
			this.hashSet_0.Add(level);
			complementaryButton.SetUnlockStatus(true);
			if (switchToNewLevel)
			{
				this.method_1(level);
			}
		}

		// Token: 0x0600A749 RID: 42825 RVA: 0x004F6158 File Offset: 0x004F4358
		public void ClearLightLevels()
		{
			this.hashSet_0.Clear();
			foreach (KeyValuePair<ELightingLevel, ComplementaryButton> keyValuePair in this._lightButtons)
			{
				ELightingLevel elightingLevel;
				ComplementaryButton complementaryButton;
				keyValuePair.Deconstruct(out elightingLevel, out complementaryButton);
				complementaryButton.SetUnlockStatus(false);
			}
			this.SetCurrentLightingLevel(ELightingLevel.Off);
		}

		// Token: 0x0400872A RID: 34602
		private const string string_0 = "hideout/Disable all light";

		// Token: 0x0400872B RID: 34603
		private const string string_1 = "hideout/Enable candles";

		// Token: 0x0400872C RID: 34604
		private const string string_2 = "hideout/Enable light bulbs";

		// Token: 0x0400872D RID: 34605
		private const string string_3 = "hideout/Enable gas lamps";

		// Token: 0x0400872E RID: 34606
		private const string string_4 = "hideout/Enable christmas lights";

		// Token: 0x0400872F RID: 34607
		private const string string_5 = "hideout/Enable halloween lights";

		// Token: 0x04008730 RID: 34608
		private const string string_6 = "This light level has not been unlocked yet";

		// Token: 0x04008731 RID: 34609
		[SerializeField]
		private Dictionary<ELightingLevel, ComplementaryButton> _lightButtons;

		// Token: 0x04008732 RID: 34610
		[SerializeField]
		private Dictionary<ELightingLevel, AudioClip> _sounds;

		// Token: 0x04008733 RID: 34611
		[CompilerGenerated]
		private Action<Sprite> action_0;

		// Token: 0x04008734 RID: 34612
		[CompilerGenerated]
		private Action<ELightingLevel> action_1;

		// Token: 0x04008735 RID: 34613
		private HashSet<ELightingLevel> hashSet_0 = new HashSet<ELightingLevel>();

		// Token: 0x04008736 RID: 34614
		private ELightingLevel elightingLevel_0;

		// Token: 0x02002E16 RID: 11798
		[CompilerGenerated]
		public class Class2011
		{
			// Token: 0x06013583 RID: 79235 RVA: 0x0024A22B File Offset: 0x0024842B
			public void method_0(bool arg)
			{
				this.changeLightPanel_0.method_1(this.level);
				this.button.CloseTooltip();
			}

			// Token: 0x06013584 RID: 79236 RVA: 0x0024A249 File Offset: 0x00248449
			public string method_1()
			{
				return this.changeLightPanel_0.method_0(this.level, this.button);
			}

			// Token: 0x04010038 RID: 65592
			public ELightingLevel level;

			// Token: 0x04010039 RID: 65593
			public ComplementaryButton button;

			// Token: 0x0401003A RID: 65594
			public ChangeLightPanel changeLightPanel_0;
		}
	}
}
