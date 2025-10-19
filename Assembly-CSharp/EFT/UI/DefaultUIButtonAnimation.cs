using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DA6 RID: 7590
	public class DefaultUIButtonAnimation : SerializedMonoBehaviour, GInterface473, GInterface474<EButtonAnimationState>
	{
		// Token: 0x0600E868 RID: 59496 RVA: 0x002130EA File Offset: 0x002112EA
		public void TransitionToState(EButtonAnimationState state)
		{
			this.method_0(state, true);
		}

		// Token: 0x0600E869 RID: 59497 RVA: 0x002130F4 File Offset: 0x002112F4
		public void SetState(EButtonAnimationState state)
		{
			this.method_0(state, false);
		}

		// Token: 0x0600E86A RID: 59498 RVA: 0x005B2E28 File Offset: 0x005B1028
		public void method_0(EButtonAnimationState state, bool animated)
		{
			switch (state)
			{
			case EButtonAnimationState.Normal:
				this.method_1(animated);
				break;
			case EButtonAnimationState.Highlighted:
				this.method_2(animated).HandleExceptions();
				break;
			case EButtonAnimationState.Pressed:
				this.method_3(animated);
				break;
			case EButtonAnimationState.Disabled:
				this.SetDisabledState(animated);
				break;
			default:
				throw new ArgumentOutOfRangeException("TransitionToState", state.ToString());
			}
			foreach (KeyValuePair<EButtonAnimationState, GameObject> keyValuePair in this._stateAttachments)
			{
				EButtonAnimationState ebuttonAnimationState;
				GameObject gameObject;
				keyValuePair.Deconstruct(out ebuttonAnimationState, out gameObject);
				EButtonAnimationState ebuttonAnimationState2 = ebuttonAnimationState;
				GameObject gameObject2 = gameObject;
				if (ebuttonAnimationState2 != state && gameObject2 != null)
				{
					gameObject2.SetActive(false);
				}
			}
			GameObject gameObject3;
			if (this._stateAttachments.TryGetValue(state, out gameObject3) && gameObject3 != null)
			{
				gameObject3.SetActive(true);
			}
		}

		// Token: 0x0600E86B RID: 59499 RVA: 0x005B2F10 File Offset: 0x005B1110
		public void Stop()
		{
			foreach (Tween t in this.list_0)
			{
				t.Kill(false);
			}
			this.list_0.Clear();
		}

		// Token: 0x0600E86C RID: 59500 RVA: 0x005B2F70 File Offset: 0x005B1170
		public void method_1(bool animated)
		{
			this.Stop();
			if (!animated)
			{
				this.Label.color = this._normalLabelColor;
				this.Background.anchoredPosition = new Vector2(0f, this.Background.anchoredPosition.y);
				this.Image.color = this._normalImageColor.SetAlpha(this._backgorundNormalStateAplha);
				if (this.Icon != null)
				{
					this.Icon.color = this._normalIconColor.SetAlpha(0f);
				}
				return;
			}
			if (this.Icon != null)
			{
				this.ProcessTween(this.Icon.DOColor(this._normalIconColor.SetAlpha(0f), 0.15f), Ease.OutQuad).HandleExceptions();
			}
			this.ProcessMultipleTweens(new Tween[]
			{
				this.Background.DOAnchorPosX(0f, 0.15f, false),
				this.Label.DOColor(this._normalLabelColor, 0.15f),
				this.Image.DOColor(this._normalImageColor.SetAlpha(this._backgorundNormalStateAplha), 0.15f)
			}).HandleExceptions();
		}

		// Token: 0x0600E86D RID: 59501 RVA: 0x005B30A4 File Offset: 0x005B12A4
		public Task method_2(bool animated)
		{
			DefaultUIButtonAnimation.Struct1007 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.defaultUIButtonAnimation_0 = this;
			@struct.animated = animated;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<DefaultUIButtonAnimation.Struct1007>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E86E RID: 59502 RVA: 0x002130FE File Offset: 0x002112FE
		public void method_3(bool animated)
		{
		}

		// Token: 0x0600E86F RID: 59503 RVA: 0x00213100 File Offset: 0x00211300
		public virtual void SetDisabledState(bool animated)
		{
			this.method_1(animated);
		}

		// Token: 0x0600E870 RID: 59504 RVA: 0x005B30F0 File Offset: 0x005B12F0
		public Task<bool> ProcessMultipleTweens(params Tween[] tweens)
		{
			DefaultUIButtonAnimation.Struct1005 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.defaultUIButtonAnimation_0 = this;
			@struct.tweens = tweens;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<DefaultUIButtonAnimation.Struct1005>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E871 RID: 59505 RVA: 0x005B313C File Offset: 0x005B133C
		public Task<bool> ProcessTween(Tween tween, Ease ease = Ease.OutQuad)
		{
			DefaultUIButtonAnimation.Struct1006 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.defaultUIButtonAnimation_0 = this;
			@struct.tween = tween;
			@struct.ease = ease;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<DefaultUIButtonAnimation.Struct1006>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400B00B RID: 45067
		protected const float NORMAL_DURATION = 0.15f;

		// Token: 0x0400B00C RID: 45068
		protected const float HIGHLIGHTED_DURATION = 0.3f;

		// Token: 0x0400B00D RID: 45069
		[SerializeField]
		public RectTransform Background;

		// Token: 0x0400B00E RID: 45070
		[SerializeField]
		public Image Image;

		// Token: 0x0400B00F RID: 45071
		[SerializeField]
		public Image Icon;

		// Token: 0x0400B010 RID: 45072
		[SerializeField]
		public TMP_Text Label;

		// Token: 0x0400B011 RID: 45073
		[SerializeField]
		private Dictionary<EButtonAnimationState, GameObject> _stateAttachments = new Dictionary<EButtonAnimationState, GameObject>();

		// Token: 0x0400B012 RID: 45074
		private readonly List<Tween> list_0 = new List<Tween>();

		// Token: 0x0400B013 RID: 45075
		[SerializeField]
		private bool _changeColors;

		// Token: 0x0400B014 RID: 45076
		[SerializeField]
		protected Color _normalLabelColor = new Color32(231, 229, 212, byte.MaxValue);

		// Token: 0x0400B015 RID: 45077
		[SerializeField]
		protected Color _highlightedLabelColor = Color.black;

		// Token: 0x0400B016 RID: 45078
		[SerializeField]
		[Range(0f, 1f)]
		protected float _backgorundNormalStateAplha;

		// Token: 0x0400B017 RID: 45079
		protected Color _normalImageColor = Color.white;

		// Token: 0x0400B018 RID: 45080
		protected Color _highlightedImageColor = Color.white;

		// Token: 0x0400B019 RID: 45081
		protected Color _normalIconColor = Color.white;

		// Token: 0x0400B01A RID: 45082
		protected Color _highlightedIconColor = Color.white;

		// Token: 0x020033EE RID: 13294
		[CompilerGenerated]
		[Serializable]
		public class Class2780
		{
			// Token: 0x06014A1D RID: 84509 RVA: 0x002580A1 File Offset: 0x002562A1
			public bool method_0(bool result)
			{
				return result;
			}

			// Token: 0x040114A7 RID: 70823
			public static readonly DefaultUIButtonAnimation.Class2780 class2780_0 = new DefaultUIButtonAnimation.Class2780();

			// Token: 0x040114A8 RID: 70824
			public static Func<bool, bool> func_0;
		}
	}
}
