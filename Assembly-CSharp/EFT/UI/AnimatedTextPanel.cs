using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DA5 RID: 7589
	[RequireComponent(typeof(BattleUIComponentAnimation))]
	public class AnimatedTextPanel : UIElement
	{
		// Token: 0x0600E864 RID: 59492 RVA: 0x005B2DD4 File Offset: 0x005B0FD4
		public void Show(string message)
		{
			base.ShowGameObject();
			if (this.battleUIComponentAnimation_0 == null)
			{
				this.battleUIComponentAnimation_0 = base.gameObject.GetComponent<BattleUIComponentAnimation>();
			}
			this._currentCrate.text = message;
			this.battleUIComponentAnimation_0.Show(true, 0f).HandleExceptions();
		}

		// Token: 0x0600E865 RID: 59493 RVA: 0x0021309C File Offset: 0x0021129C
		public void Hide()
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Hide(0f).HandleExceptions();
			}
		}

		// Token: 0x0600E866 RID: 59494 RVA: 0x002130C1 File Offset: 0x002112C1
		public override void Close()
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Close();
			}
			base.Close();
		}

		// Token: 0x0400B009 RID: 45065
		[SerializeField]
		private CustomTextMeshProUGUI _currentCrate;

		// Token: 0x0400B00A RID: 45066
		private BattleUIComponentAnimation battleUIComponentAnimation_0;
	}
}
