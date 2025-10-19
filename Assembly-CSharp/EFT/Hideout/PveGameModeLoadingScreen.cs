using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EFT.InputSystem;
using EFT.UI.Screens;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001474 RID: 5236
	public class PveGameModeLoadingScreen : UIScreen
	{
		// Token: 0x0600A7E9 RID: 42985 RVA: 0x004F7E40 File Offset: 0x004F6040
		public void Show()
		{
			this.ShowGameObject(false);
			Sequence sequence = this.sequence_0;
			if (sequence != null)
			{
				sequence.Kill(false);
			}
			this.sequence_0 = DOTween.Sequence();
			this.sequence_0.Append(base.CanvasGroup.DOFade(1f, this._fadeDuration).From(0f, true)).Append(this._logoGroup.DOFade(1f, this._fadeDuration).From(0f, true).OnComplete(new TweenCallback(this.method_2)));
		}

		// Token: 0x0600A7EA RID: 42986 RVA: 0x004F7ED8 File Offset: 0x004F60D8
		public void LoadComplete()
		{
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			Sequence sequence = this.sequence_0;
			if (sequence != null)
			{
				sequence.Kill(false);
			}
			this.sequence_0 = DOTween.Sequence();
			this.sequence_0.Append(this._logoGroup.DOFade(0f, this._fadeDuration).From(1f, true)).Append(base.CanvasGroup.DOFade(0f, this._fadeDuration).From(1f, true)).OnComplete(new TweenCallback(this.method_3));
		}

		// Token: 0x0600A7EB RID: 42987 RVA: 0x001E7A5A File Offset: 0x001E5C5A
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600A7ED RID: 42989 RVA: 0x001E7A75 File Offset: 0x001E5C75
		[CompilerGenerated]
		public void method_2()
		{
			this._screenAnimator.Play("LoadingState");
		}

		// Token: 0x0600A7EE RID: 42990 RVA: 0x001E7A87 File Offset: 0x001E5C87
		[CompilerGenerated]
		public void method_3()
		{
			this._screenAnimator.Play("EmptyState");
			this.Close();
		}

		// Token: 0x040087B4 RID: 34740
		private const string string_0 = "LoadingState";

		// Token: 0x040087B5 RID: 34741
		private const string string_1 = "EmptyState";

		// Token: 0x040087B6 RID: 34742
		[SerializeField]
		private float _fadeDuration = 1f;

		// Token: 0x040087B7 RID: 34743
		[SerializeField]
		private CanvasGroup _logoGroup;

		// Token: 0x040087B8 RID: 34744
		[SerializeField]
		private Animator _screenAnimator;

		// Token: 0x040087B9 RID: 34745
		private Sequence sequence_0;
	}
}
