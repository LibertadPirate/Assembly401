using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D8A RID: 7562
	public class BattleUIPmcCount : BattleUIPanel
	{
		// Token: 0x0600E787 RID: 59271 RVA: 0x005B0BC8 File Offset: 0x005AEDC8
		public void Show(int maxCount, int current)
		{
			base.ShowGameObject();
			this.method_0();
			this.int_0 = 0;
			for (int i = 0; i < maxCount; i++)
			{
				Image image = UnityEngine.Object.Instantiate<Image>(this._template, this._container);
				image.sprite = this._offSprite;
				image.gameObject.SetActive(true);
				this.list_0.Add(image);
			}
			for (int j = 0; j < current; j++)
			{
				this.Enter();
			}
			this._backgroundImage.enabled = (maxCount > 0);
		}

		// Token: 0x0600E788 RID: 59272 RVA: 0x005B0C4C File Offset: 0x005AEE4C
		public void Enter()
		{
			this.list_0[this.int_0].gameObject.SetActive(true);
			this.list_0[this.int_0].sprite = this._onSprite;
			this.int_0++;
		}

		// Token: 0x0600E789 RID: 59273 RVA: 0x005B0CA0 File Offset: 0x005AEEA0
		public void Exit()
		{
			this.int_0--;
			this.list_0[this.int_0].gameObject.SetActive(false);
			this.list_0[this.int_0].sprite = this._offSprite;
		}

		// Token: 0x0600E78A RID: 59274 RVA: 0x005B0CF4 File Offset: 0x005AEEF4
		public void method_0()
		{
			foreach (Image image in this.list_0)
			{
				UnityEngine.Object.Destroy(image.gameObject);
			}
			this.list_0.Clear();
		}

		// Token: 0x0600E78B RID: 59275 RVA: 0x002123C5 File Offset: 0x002105C5
		public override void Close()
		{
			this.method_0();
			this._backgroundImage.enabled = false;
			base.Close();
		}

		// Token: 0x0400AF64 RID: 44900
		[SerializeField]
		private Image _backgroundImage;

		// Token: 0x0400AF65 RID: 44901
		[SerializeField]
		private Image _template;

		// Token: 0x0400AF66 RID: 44902
		[SerializeField]
		private RectTransform _container;

		// Token: 0x0400AF67 RID: 44903
		[SerializeField]
		private Sprite _onSprite;

		// Token: 0x0400AF68 RID: 44904
		[SerializeField]
		private Sprite _offSprite;

		// Token: 0x0400AF69 RID: 44905
		private readonly List<Image> list_0 = new List<Image>();

		// Token: 0x0400AF6A RID: 44906
		private int int_0;
	}
}
