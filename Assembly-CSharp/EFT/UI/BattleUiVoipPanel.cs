using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D8C RID: 7564
	public class BattleUiVoipPanel : UIElement
	{
		// Token: 0x0600E7B4 RID: 59316 RVA: 0x002125B6 File Offset: 0x002107B6
		public void Show(IPlayerVoipController controller)
		{
			if (controller == null)
			{
				base.HideGameObject();
				return;
			}
			this.iplayerVoipController_0 = controller;
			this.UI.BindState<EVoipControllerStatus>(this.iplayerVoipController_0.Status, new Action<EVoipControllerStatus>(this.method_0));
			base.ShowGameObject();
		}

		// Token: 0x0600E7B5 RID: 59317 RVA: 0x005B15F4 File Offset: 0x005AF7F4
		public void Update()
		{
			if (this.iplayerVoipController_0 == null)
			{
				return;
			}
			EVoipControllerStatus value = this.iplayerVoipController_0.Status.Value;
			if (value - EVoipControllerStatus.Talking <= 3)
			{
				this.method_1(false);
			}
		}

		// Token: 0x0600E7B6 RID: 59318 RVA: 0x002125F1 File Offset: 0x002107F1
		public override void Close()
		{
			base.Close();
			this._status.Clear();
			this.iplayerVoipController_0 = null;
		}

		// Token: 0x0600E7B7 RID: 59319 RVA: 0x005B1628 File Offset: 0x005AF828
		public void method_0(EVoipControllerStatus status)
		{
			if (status == EVoipControllerStatus.Off)
			{
				base.HideGameObject();
				return;
			}
			base.ShowGameObject();
			this._status.Group.DOKill(false);
			this.int_0 = -1;
			switch (status)
			{
			case EVoipControllerStatus.Ready:
				this._status.Hide(this.ShowHideDuration);
				this._ban.Hide();
				return;
			case EVoipControllerStatus.Talking:
				this.method_1(true);
				this._status.StartTalkingAnimation(this.ShowHideDuration);
				this._ban.Hide();
				return;
			case EVoipControllerStatus.Limited:
			case EVoipControllerStatus.Blocked:
				this.method_1(true);
				this._status.ShowBlock(this.ShowHideDuration);
				this._ban.Hide();
				return;
			case EVoipControllerStatus.Banned:
				this.method_1(true);
				this._status.ShowBan();
				this._ban.Show();
				return;
			case EVoipControllerStatus.MicrophoneFail:
				this._status.StartTalkDetection(this.iplayerVoipController_0);
				this._ban.Hide();
				return;
			default:
				throw new ArgumentOutOfRangeException("status", status, null);
			}
		}

		// Token: 0x0600E7B8 RID: 59320 RVA: 0x005B1730 File Offset: 0x005AF930
		public void method_1(bool force)
		{
			TimeSpan timeToNextStatus = this.iplayerVoipController_0.TimeToNextStatus;
			if (!force && this.int_0 == timeToNextStatus.Seconds)
			{
				return;
			}
			if (this.iplayerVoipController_0.Status.Value == EVoipControllerStatus.Banned)
			{
				this._ban.LeftTimeText.text = timeToNextStatus.TimeLeftShortFormat(' ');
			}
			else
			{
				this._status.LeftTimeText.text = timeToNextStatus.TotalSeconds.ToString("00");
			}
			this.int_0 = timeToNextStatus.Seconds;
		}

		// Token: 0x0400AF79 RID: 44921
		[SerializeField]
		private BattleUiVoipPanel.StatusContainer _status;

		// Token: 0x0400AF7A RID: 44922
		[SerializeField]
		private BattleUiVoipPanel.BanContainer _ban;

		// Token: 0x0400AF7B RID: 44923
		public float ShowHideDuration = 0.5f;

		// Token: 0x0400AF7C RID: 44924
		private IPlayerVoipController iplayerVoipController_0;

		// Token: 0x0400AF7D RID: 44925
		private int int_0;

		// Token: 0x020033DA RID: 13274
		[Serializable]
		public class BanContainer
		{
			// Token: 0x0601499A RID: 84378 RVA: 0x00257A34 File Offset: 0x00255C34
			public void Show()
			{
				this.Group.alpha = 1f;
			}

			// Token: 0x0601499B RID: 84379 RVA: 0x00257A46 File Offset: 0x00255C46
			public void Hide()
			{
				this.Group.alpha = 0f;
			}

			// Token: 0x04011457 RID: 70743
			public CanvasGroup Group;

			// Token: 0x04011458 RID: 70744
			public CustomTextMeshProUGUI LeftTimeText;
		}

		// Token: 0x020033DB RID: 13275
		[Serializable]
		public class StatusContainer
		{
			// Token: 0x0601499D RID: 84381 RVA: 0x006F4478 File Offset: 0x006F2678
			public void StartTalkDetection(IPlayerVoipController controller)
			{
				this.method_0(this.TalkDetectedSprite, -1f);
				this.LeftTimeText.gameObject.SetActive(false);
				Action talkDetectionBinding = this.TalkDetectionBinding;
				if (talkDetectionBinding != null)
				{
					talkDetectionBinding();
				}
				this.TalkDetectionBinding = controller.TalkDetected.Bind(new Action<bool>(this.method_1));
			}

			// Token: 0x0601499E RID: 84382 RVA: 0x006F44D8 File Offset: 0x006F26D8
			public void StartTalkingAnimation(float duration)
			{
				this.StaticImage.ChangeImageAlpha(0f);
				this.LeftTimeText.gameObject.SetActive(true);
				this.Group.DOFade(1f, duration);
				this.method_2().Restart(true, -1f);
			}

			// Token: 0x0601499F RID: 84383 RVA: 0x00257A60 File Offset: 0x00255C60
			public void ShowBlock(float duration)
			{
				this.LeftTimeText.gameObject.SetActive(true);
				this.method_0(this.BlockedSprite, duration);
			}

			// Token: 0x060149A0 RID: 84384 RVA: 0x00257A80 File Offset: 0x00255C80
			public void ShowBan()
			{
				this.LeftTimeText.gameObject.SetActive(false);
				this.method_0(this.BannedSprite, -1f);
			}

			// Token: 0x060149A1 RID: 84385 RVA: 0x006F452C File Offset: 0x006F272C
			public void Hide(float duration = -1f)
			{
				if (duration <= 0f)
				{
					this.Group.alpha = 0f;
					Sequence talkingAnimation = this.TalkingAnimation;
					if (talkingAnimation == null)
					{
						return;
					}
					talkingAnimation.Rewind(true);
					return;
				}
				else
				{
					this.Group.DOFade(0f, duration);
					Sequence talkingAnimation2 = this.TalkingAnimation;
					if (talkingAnimation2 == null)
					{
						return;
					}
					talkingAnimation2.SmoothRewind();
					return;
				}
			}

			// Token: 0x060149A2 RID: 84386 RVA: 0x00257AA4 File Offset: 0x00255CA4
			public void method_0(Sprite sprite, float duration = -1f)
			{
				this.method_3();
				this.StaticImage.sprite = sprite;
				this.StaticImage.ChangeImageAlpha(1f);
				this.Group.DOFade(1f, duration);
			}

			// Token: 0x060149A3 RID: 84387 RVA: 0x006F4588 File Offset: 0x006F2788
			public void method_1(bool detected)
			{
				this.Group.DOKill(false);
				float duration = this.TweenDuration * 2f;
				if (detected)
				{
					this.Group.alpha = 0f;
					this.Group.DOFade(1f, duration).SetEase(this.TweenEase).SetLoops(-1, LoopType.Yoyo);
					return;
				}
				this.Group.DOFade(0f, duration).SetEase(this.TweenEase);
			}

			// Token: 0x060149A4 RID: 84388 RVA: 0x006F4604 File Offset: 0x006F2804
			public Sequence method_2()
			{
				this.TalkingStates[0].ChangeImageAlpha(1f);
				if (this.TalkingAnimation != null)
				{
					return this.TalkingAnimation;
				}
				this.TalkingAnimation = DOTween.Sequence();
				for (int i = 1; i < this.TalkingStates.Length; i++)
				{
					Image image = this.TalkingStates[i];
					image.ChangeImageAlpha(0f);
					this.TalkingAnimation.Append((i > 0) ? image.DOFade(1f, this.TweenDuration).SetEase(this.TweenEase) : image.DOFade(1f, 0.1f));
				}
				this.TalkingAnimation.SetLoops(-1, LoopType.Yoyo);
				return this.TalkingAnimation;
			}

			// Token: 0x060149A5 RID: 84389 RVA: 0x006F46B8 File Offset: 0x006F28B8
			public void method_3()
			{
				if (this.TalkingAnimation == null)
				{
					Image[] talkingStates = this.TalkingStates;
					for (int i = 0; i < talkingStates.Length; i++)
					{
						talkingStates[i].ChangeImageAlpha(0f);
					}
					return;
				}
				this.TalkingStates[0].ChangeImageAlpha(0f);
				Sequence talkingAnimation = this.TalkingAnimation;
				if (talkingAnimation == null)
				{
					return;
				}
				talkingAnimation.Rewind(true);
			}

			// Token: 0x060149A6 RID: 84390 RVA: 0x00257ADA File Offset: 0x00255CDA
			public void Clear()
			{
				Sequence talkingAnimation = this.TalkingAnimation;
				if (talkingAnimation != null)
				{
					talkingAnimation.Kill(false);
				}
				this.TalkingAnimation = null;
				this.Group.DOKill(false);
				Action talkDetectionBinding = this.TalkDetectionBinding;
				if (talkDetectionBinding != null)
				{
					talkDetectionBinding();
				}
				this.TalkDetectionBinding = null;
			}

			// Token: 0x04011459 RID: 70745
			public CanvasGroup Group;

			// Token: 0x0401145A RID: 70746
			public CustomTextMeshProUGUI LeftTimeText;

			// Token: 0x0401145B RID: 70747
			public Image StaticImage;

			// Token: 0x0401145C RID: 70748
			public Sprite BlockedSprite;

			// Token: 0x0401145D RID: 70749
			public Sprite BannedSprite;

			// Token: 0x0401145E RID: 70750
			public Sprite TalkDetectedSprite;

			// Token: 0x0401145F RID: 70751
			public Image[] TalkingStates;

			// Token: 0x04011460 RID: 70752
			public float TweenDuration = 0.5f;

			// Token: 0x04011461 RID: 70753
			public Ease TweenEase = Ease.Linear;

			// Token: 0x04011462 RID: 70754
			[NonSerialized]
			public Sequence TalkingAnimation;

			// Token: 0x04011463 RID: 70755
			[NonSerialized]
			public Action TalkDetectionBinding;
		}
	}
}
