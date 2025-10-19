using System;
using System.Collections;
using UnityEngine;

namespace EFT.UI.SessionEnd
{
	// Token: 0x02001FB5 RID: 8117
	public class SessionExperiencePanel : MonoBehaviour
	{
		// Token: 0x0600FA71 RID: 64113 RVA: 0x00221227 File Offset: 0x0021F427
		public void Set(int baseExperience, int newExperience)
		{
			this.int_0 = baseExperience;
			this.float_2 = (float)this.int_0;
			this.float_1 = (float)newExperience / 4f;
			base.StartCoroutine(this.method_0(baseExperience + newExperience));
		}

		// Token: 0x0600FA72 RID: 64114 RVA: 0x0022125B File Offset: 0x0021F45B
		public IEnumerator method_0(int target)
		{
			SessionExperiencePanel.Class3250 @class = new SessionExperiencePanel.Class3250(0);
			@class.sessionExperiencePanel_0 = this;
			@class.target = target;
			return @class;
		}

		// Token: 0x0400C057 RID: 49239
		private const float float_0 = 4f;

		// Token: 0x0400C058 RID: 49240
		[SerializeField]
		private PlayerExperiencePanel _playerExperiencePanel;

		// Token: 0x0400C059 RID: 49241
		private int int_0;

		// Token: 0x0400C05A RID: 49242
		private float float_1;

		// Token: 0x0400C05B RID: 49243
		private float float_2;
	}
}
