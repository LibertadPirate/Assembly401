using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DB3 RID: 7603
	public class LoadingIndicator : MonoBehaviour
	{
		// Token: 0x0600E8E2 RID: 59618 RVA: 0x005B45B0 File Offset: 0x005B27B0
		public void OnEnable()
		{
			this.method_0();
			if (this._spinner == null)
			{
				return;
			}
			this._spinner.rotation = Quaternion.identity;
			this._spinner.DORotate(new Vector3(0f, 0f, -360f), 2f, RotateMode.FastBeyond360).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
		}

		// Token: 0x0600E8E3 RID: 59619 RVA: 0x002137E5 File Offset: 0x002119E5
		public void OnDisable()
		{
			if (this._spinner != null)
			{
				this._spinner.DOKill(false);
			}
		}

		// Token: 0x0600E8E4 RID: 59620 RVA: 0x005B4618 File Offset: 0x005B2818
		public void Update()
		{
			if (this._dots == null)
			{
				return;
			}
			int num = EFTDateTimeClass.UtcNowUnixInt % 4;
			if (this.int_0 == num)
			{
				return;
			}
			this.int_0 = num;
			string text = string.Empty;
			for (int i = 0; i < this.int_0; i++)
			{
				text += ".";
			}
			this._dots.text = text;
		}

		// Token: 0x0600E8E5 RID: 59621 RVA: 0x005B467C File Offset: 0x005B287C
		public void method_0()
		{
			if (this._text == null)
			{
				return;
			}
			string text = this._text.text;
			if (text[text.Length - 1] == '.')
			{
				this._text.text = text.TrimEnd('.');
			}
		}

		// Token: 0x0400B07D RID: 45181
		[SerializeField]
		private RectTransform _spinner;

		// Token: 0x0400B07E RID: 45182
		[SerializeField]
		private TMP_Text _text;

		// Token: 0x0400B07F RID: 45183
		[SerializeField]
		private TMP_Text _dots;

		// Token: 0x0400B080 RID: 45184
		private int int_0 = -1;
	}
}
