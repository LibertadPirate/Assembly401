using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EB3 RID: 7859
	public class MasteringTooltip : Tooltip
	{
		// Token: 0x0600F22F RID: 61999 RVA: 0x005D9CC0 File Offset: 0x005D7EC0
		public void Show(KeyValuePair<string, MasterSkillClass> mastering)
		{
			MasteringTooltip.Class3036 @class = new MasteringTooltip.Class3036();
			@class.masteringTooltip_0 = this;
			base.Show(new Vector2(25f, -25f), 0f);
			KeyValuePair<string, MasterSkillClass> keyValuePair = mastering;
			string text;
			MasterSkillClass value;
			keyValuePair.Deconstruct(out text, out value);
			string text2 = text;
			@class.value = value;
			this._name.text = (text2 + " Name").Localized(null);
			this._type.text = MasteringScreen.GetItemTemplateText(text2);
			this.UI.BindEvent(@class.value.SkillLevelChanged, new Action(@class.method_0));
		}

		// Token: 0x0400B8D3 RID: 47315
		[SerializeField]
		private CustomTextMeshProUGUI _name;

		// Token: 0x0400B8D4 RID: 47316
		[SerializeField]
		private CustomTextMeshProUGUI _type;

		// Token: 0x0400B8D5 RID: 47317
		[SerializeField]
		private Image _initialProgressFill;

		// Token: 0x0400B8D6 RID: 47318
		[SerializeField]
		private CustomTextMeshProUGUI _level;

		// Token: 0x0400B8D7 RID: 47319
		[SerializeField]
		private CustomTextMeshProUGUI _progress;

		// Token: 0x020035A7 RID: 13735
		[CompilerGenerated]
		public class Class3036
		{
			// Token: 0x06014F49 RID: 85833 RVA: 0x00703B88 File Offset: 0x00701D88
			public void method_0()
			{
				this.masteringTooltip_0._initialProgressFill.fillAmount = this.value.LevelProgress;
				this.masteringTooltip_0._level.text = "Level ".Localized(null) + (this.value.Level + 1).ToString();
				this.masteringTooltip_0._progress.text = string.Format("<color=#c5c3b2><b>{0}</b></color>/{1}", this.value.LevelProgress * (float)this.value.LevelingThreshold, this.value.LevelingThreshold);
			}

			// Token: 0x04011AAA RID: 72362
			public MasteringTooltip masteringTooltip_0;

			// Token: 0x04011AAB RID: 72363
			public MasterSkillClass value;
		}
	}
}
