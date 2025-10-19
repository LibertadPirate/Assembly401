using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EFT.InputSystem;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x0200146E RID: 5230
	public class HideoutLoadingScreen : UIScreen
	{
		// Token: 0x0600A794 RID: 42900 RVA: 0x004F6B10 File Offset: 0x004F4D10
		public void Show()
		{
			this.ShowGameObject(false);
			this._hideoutImage.SetNativeSize();
			this._background.enabled = true;
			this._background.color = new Color(0f, 0f, 0f, 255f);
			this._hideoutIcon.rotation = Quaternion.Euler(0f, 0f, 240f);
			this._centerLogo.gameObject.SetActive(true);
			this._centerLogo.SetUnlockStatus(true, true);
			this._topLeftLogo.SetUnlockStatus(false, true);
			this._hideoutIcon.DORotate(new Vector3(0f, 0f, this._rotationAngle), this._rotationSpeed, RotateMode.Fast).SetLoops(-1, LoopType.Incremental).SetUpdate(true).SetUpdate(UpdateType.Late);
		}

		// Token: 0x0600A795 RID: 42901 RVA: 0x001E75A9 File Offset: 0x001E57A9
		public void LoadComplete()
		{
			this._hideoutLogoAnimation.Play();
		}

		// Token: 0x0600A796 RID: 42902 RVA: 0x001E75B7 File Offset: 0x001E57B7
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600A797 RID: 42903 RVA: 0x001E75BF File Offset: 0x001E57BF
		public override void Close()
		{
			base.SoftHide(this._centerLogo, new Action(this.method_2));
		}

		// Token: 0x0600A799 RID: 42905 RVA: 0x001E75F7 File Offset: 0x001E57F7
		[CompilerGenerated]
		public void method_2()
		{
			base.Close();
		}

		// Token: 0x04008771 RID: 34673
		[SerializeField]
		private float _rotationAngle = 60f;

		// Token: 0x04008772 RID: 34674
		[SerializeField]
		private float _rotationSpeed = 1f;

		// Token: 0x04008773 RID: 34675
		[SerializeField]
		private Image _hideoutImage;

		// Token: 0x04008774 RID: 34676
		[SerializeField]
		private RectTransform _hideoutIcon;

		// Token: 0x04008775 RID: 34677
		[SerializeField]
		private Image _background;

		// Token: 0x04008776 RID: 34678
		[SerializeField]
		private Animation _hideoutLogoAnimation;

		// Token: 0x04008777 RID: 34679
		[SerializeField]
		private CanvasGroup _centerLogo;

		// Token: 0x04008778 RID: 34680
		[SerializeField]
		private CanvasGroup _topLeftLogo;
	}
}
