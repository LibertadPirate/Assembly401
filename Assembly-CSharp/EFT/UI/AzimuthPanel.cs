using System;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DAB RID: 7595
	[RequireComponent(typeof(BattleUIComponentAnimation))]
	public class AzimuthPanel : UIElement
	{
		// Token: 0x0600E88F RID: 59535 RVA: 0x005B344C File Offset: 0x005B164C
		public void Show(Func<int> azimuthFunc)
		{
			this.func_0 = azimuthFunc;
			base.ShowGameObject();
			if (this.battleUIComponentAnimation_0 == null)
			{
				this.battleUIComponentAnimation_0 = base.gameObject.GetComponent<BattleUIComponentAnimation>();
			}
			this.battleUIComponentAnimation_0.Show(false, 0f).HandleExceptions();
		}

		// Token: 0x0600E890 RID: 59536 RVA: 0x002132C7 File Offset: 0x002114C7
		public void Hide()
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Hide(0f).HandleExceptions();
			}
		}

		// Token: 0x0600E891 RID: 59537 RVA: 0x005B349C File Offset: 0x005B169C
		public void LateUpdate()
		{
			if (this.func_0 == null)
			{
				return;
			}
			int num = this.func_0();
			if (num < 0)
			{
				num += 360;
			}
			if (num != this.int_0)
			{
				this.int_0 = num;
				this._azimuthField.SetMonospaceText(num.ToString(), true);
			}
		}

		// Token: 0x0600E892 RID: 59538 RVA: 0x002132EC File Offset: 0x002114EC
		public void OnDestroy()
		{
			this.func_0 = null;
		}

		// Token: 0x0600E893 RID: 59539 RVA: 0x002132F5 File Offset: 0x002114F5
		public override void Close()
		{
			if (this.battleUIComponentAnimation_0 != null)
			{
				this.battleUIComponentAnimation_0.Close();
			}
			base.Close();
		}

		// Token: 0x0400B02F RID: 45103
		[SerializeField]
		private TextMeshProUGUI _azimuthField;

		// Token: 0x0400B030 RID: 45104
		private BattleUIComponentAnimation battleUIComponentAnimation_0;

		// Token: 0x0400B031 RID: 45105
		private Func<int> func_0;

		// Token: 0x0400B032 RID: 45106
		private int int_0;
	}
}
