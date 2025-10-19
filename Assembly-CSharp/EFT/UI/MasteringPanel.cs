using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EB0 RID: 7856
	public class MasteringPanel : UIElement
	{
		// Token: 0x0600F223 RID: 61987 RVA: 0x005D9930 File Offset: 0x005D7B30
		public void Show(KeyValuePair<string, MasterSkillClass> mastering)
		{
			MasteringPanel.Class3030 @class = new MasteringPanel.Class3030();
			@class.masteringPanel_0 = this;
			@class.mastering = mastering;
			base.ShowGameObject();
			this._name.text = (@class.mastering.Key + " ShortName").Localized(null);
			this._type.text = MasteringScreen.GetItemTemplateText(@class.mastering.Key);
			this._masteringIcon.Show(@class.mastering, null);
			this.UI.AddDisposable<MasteringIcon>(this._masteringIcon);
			this.UI.BindEvent(@class.mastering.Value.SkillLevelChanged, new Action(@class.method_0));
		}

		// Token: 0x0400B8C2 RID: 47298
		[SerializeField]
		private TextMeshProUGUI _level;

		// Token: 0x0400B8C3 RID: 47299
		[SerializeField]
		private TextMeshProUGUI _name;

		// Token: 0x0400B8C4 RID: 47300
		[SerializeField]
		private TextMeshProUGUI _type;

		// Token: 0x0400B8C5 RID: 47301
		[SerializeField]
		private Image _initialProgressFill;

		// Token: 0x0400B8C6 RID: 47302
		[SerializeField]
		private MasteringIcon _masteringIcon;

		// Token: 0x0400B8C7 RID: 47303
		[SerializeField]
		private Sprite _masteringFillSprite;

		// Token: 0x020035A1 RID: 13729
		[CompilerGenerated]
		public class Class3030
		{
			// Token: 0x06014F37 RID: 85815 RVA: 0x00703AA8 File Offset: 0x00701CA8
			public void method_0()
			{
				this.masteringPanel_0._level.text = "Level ".Localized(null) + (this.mastering.Value.Level + 1).ToString();
				this.masteringPanel_0._initialProgressFill.sprite = this.masteringPanel_0._masteringFillSprite;
				this.masteringPanel_0._initialProgressFill.fillAmount = this.mastering.Value.LevelProgress;
				this.masteringPanel_0._masteringIcon.UpdateProgress(this.mastering.Value);
			}

			// Token: 0x04011A9E RID: 72350
			public MasteringPanel masteringPanel_0;

			// Token: 0x04011A9F RID: 72351
			public KeyValuePair<string, MasterSkillClass> mastering;
		}
	}
}
