using System;
using System.Collections;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D86 RID: 7558
	public class BattleUIPanel : UIElement
	{
		// Token: 0x0600E777 RID: 59255 RVA: 0x002122F1 File Offset: 0x002104F1
		public IEnumerator Co_ShowInfoPanel(float delay, float speed)
		{
			BattleUIPanel.Class2763 @class = new BattleUIPanel.Class2763(0);
			@class.battleUIPanel_0 = this;
			@class.delay = delay;
			@class.speed = speed;
			return @class;
		}

		// Token: 0x0400AF4E RID: 44878
		[SerializeField]
		public CanvasGroup _infoPanel;
	}
}
