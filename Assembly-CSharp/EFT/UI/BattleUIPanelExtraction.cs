using System;
using System.Collections;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D89 RID: 7561
	public class BattleUIPanelExtraction : BattleUIPanel
	{
		// Token: 0x0600E783 RID: 59267 RVA: 0x005B0AE4 File Offset: 0x005AECE4
		public void Show(string text)
		{
			base.ShowGameObject();
			this.string_0 = text;
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
			this.coroutine_0 = base.StartCoroutine(base.Co_ShowInfoPanel(0f, 1f));
			this._extractionLabel.text = this.string_0;
		}

		// Token: 0x0600E784 RID: 59268 RVA: 0x005B0B48 File Offset: 0x005AED48
		public void Show(string text, float duration)
		{
			base.ShowGameObject();
			this.string_0 = text;
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
			if (this.coroutine_1 != null)
			{
				base.StopCoroutine(this.coroutine_1);
				this.coroutine_1 = null;
			}
			this.coroutine_0 = base.StartCoroutine(base.Co_ShowInfoPanel(0f, 1f));
			this.coroutine_1 = base.StartCoroutine(this.method_0(duration));
		}

		// Token: 0x0600E785 RID: 59269 RVA: 0x002123A7 File Offset: 0x002105A7
		public IEnumerator method_0(float duration)
		{
			BattleUIPanelExtraction.Class2765 @class = new BattleUIPanelExtraction.Class2765(0);
			@class.battleUIPanelExtraction_0 = this;
			@class.duration = duration;
			return @class;
		}

		// Token: 0x0400AF60 RID: 44896
		[SerializeField]
		private CustomTextMeshProUGUI _extractionLabel;

		// Token: 0x0400AF61 RID: 44897
		private Coroutine coroutine_0;

		// Token: 0x0400AF62 RID: 44898
		private Coroutine coroutine_1;

		// Token: 0x0400AF63 RID: 44899
		private string string_0;
	}
}
