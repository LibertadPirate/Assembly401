using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D88 RID: 7560
	public class BattleUIPanelExitTrigger : BattleUIPanel
	{
		// Token: 0x0600E77D RID: 59261 RVA: 0x005B0A10 File Offset: 0x005AEC10
		public void Show(float duration)
		{
			base.ShowGameObject();
			this.method_0();
			this.coroutine_0 = base.StartCoroutine(base.Co_ShowInfoPanel(0.5f, 1f));
			this._background.color = (this._glow.color = this._countdownColor);
			this.coroutine_1 = base.StartCoroutine(this.method_1(duration));
		}

		// Token: 0x0600E77E RID: 59262 RVA: 0x005B0A78 File Offset: 0x005AEC78
		public void ShowRequirements(string tip)
		{
			base.ShowGameObject();
			this.method_0();
			this._background.color = (this._glow.color = this._requirementsColor);
			this._extractionLabel.SetMonospaceText(string.Format(tip, Array.Empty<object>()), true);
			this.coroutine_0 = base.StartCoroutine(base.Co_ShowInfoPanel(0.5f, 1f));
		}

		// Token: 0x0600E77F RID: 59263 RVA: 0x00212342 File Offset: 0x00210542
		public override void Close()
		{
			this.method_0();
			base.Close();
		}

		// Token: 0x0600E780 RID: 59264 RVA: 0x00212350 File Offset: 0x00210550
		public void method_0()
		{
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
			if (this.coroutine_1 == null)
			{
				return;
			}
			base.StopCoroutine(this.coroutine_1);
			this.coroutine_1 = null;
		}

		// Token: 0x0600E781 RID: 59265 RVA: 0x00212389 File Offset: 0x00210589
		public IEnumerator method_1(float time)
		{
			BattleUIPanelExitTrigger.Class2764 @class = new BattleUIPanelExitTrigger.Class2764(0);
			@class.battleUIPanelExitTrigger_0 = this;
			@class.time = time;
			return @class;
		}

		// Token: 0x0400AF58 RID: 44888
		private const string string_0 = "Extraction in {0:F1}";

		// Token: 0x0400AF59 RID: 44889
		[SerializeField]
		private TextMeshProUGUI _extractionLabel;

		// Token: 0x0400AF5A RID: 44890
		[SerializeField]
		private Color _countdownColor;

		// Token: 0x0400AF5B RID: 44891
		[SerializeField]
		private Color _requirementsColor;

		// Token: 0x0400AF5C RID: 44892
		[SerializeField]
		private Image _background;

		// Token: 0x0400AF5D RID: 44893
		[SerializeField]
		private Image _glow;

		// Token: 0x0400AF5E RID: 44894
		private Coroutine coroutine_0;

		// Token: 0x0400AF5F RID: 44895
		private Coroutine coroutine_1;
	}
}
