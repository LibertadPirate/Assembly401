using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x02001498 RID: 5272
	public class FoldingPopperTarget : MonoBehaviour, GInterface262
	{
		// Token: 0x17001945 RID: 6469
		// (get) Token: 0x0600A8EC RID: 43244 RVA: 0x001E870D File Offset: 0x001E690D
		public bool Folded
		{
			get
			{
				return this.foldingTargetState_0 == FoldingTargetState.Fold;
			}
		}

		// Token: 0x17001946 RID: 6470
		// (get) Token: 0x0600A8ED RID: 43245 RVA: 0x001E8718 File Offset: 0x001E6918
		public bool Unfolded
		{
			get
			{
				return this.foldingTargetState_0 == FoldingTargetState.Unfold;
			}
		}

		// Token: 0x17001947 RID: 6471
		// (get) Token: 0x0600A8EE RID: 43246 RVA: 0x001E8723 File Offset: 0x001E6923
		public float StateTime
		{
			get
			{
				return Time.time - this.float_2;
			}
		}

		// Token: 0x0600A8EF RID: 43247 RVA: 0x004FA6B8 File Offset: 0x004F88B8
		public void Awake()
		{
			this.quaternion_0 = Quaternion.Euler(this._targetUpRotation);
			this.quaternion_1 = Quaternion.Euler(this._targetDownRotation);
			this.quaternion_2 = Quaternion.Euler(this._rollerUpRotation);
			this.quaternion_3 = Quaternion.Euler(this._rollerDownRotation);
			this.float_0 = Quaternion.Angle(this.quaternion_0, this.quaternion_1);
			this.float_1 = Quaternion.Angle(this.quaternion_2, this.quaternion_3);
		}

		// Token: 0x0600A8F0 RID: 43248 RVA: 0x004FA738 File Offset: 0x004F8938
		public Task Fold(bool mute, CancellationToken token)
		{
			FoldingPopperTarget.Class2029 @class = new FoldingPopperTarget.Class2029();
			@class.foldingPopperTarget_0 = this;
			@class.targetPercent = this.method_0(this._target.localRotation, this.quaternion_1, this.float_0);
			float percent = this.method_0(this._roller.localRotation, this.quaternion_3, this.float_1);
			float duration = this.method_1(@class.targetPercent);
			float duration2 = this.method_1(percent);
			this.sequence_0.Kill(false);
			this.sequence_0 = DOTween.Sequence();
			this.sequence_0.AppendCallback(new TweenCallback(this.OnStartCommon));
			if (!mute)
			{
				this.sequence_0.AppendCallback(new TweenCallback(@class.method_0));
			}
			this.sequence_0.Append(this._target.DOLocalRotateQuaternion(Quaternion.Euler(this._targetDownRotation), duration).SetEase(this._targetDownEase));
			this.sequence_0.Join(this._roller.DOLocalRotateQuaternion(Quaternion.Euler(this._rollerDownRotation), duration2).SetEase(this._rollerDownEase));
			this.sequence_0.AppendCallback(new TweenCallback(this.OnCompleteFold));
			return this.sequence_0.AsTask(token);
		}

		// Token: 0x0600A8F1 RID: 43249 RVA: 0x004FA874 File Offset: 0x004F8A74
		public Task Unfold(bool mute, CancellationToken token)
		{
			FoldingPopperTarget.Class2030 @class = new FoldingPopperTarget.Class2030();
			@class.foldingPopperTarget_0 = this;
			@class.targetPercent = this.method_0(this._target.localRotation, this.quaternion_0, this.float_0);
			float percent = this.method_0(this._roller.localRotation, this.quaternion_2, this.float_1);
			float duration = this.method_1(@class.targetPercent);
			float duration2 = this.method_1(percent);
			this.sequence_0.Kill(false);
			this.sequence_0 = DOTween.Sequence();
			this.sequence_0.AppendCallback(new TweenCallback(this.OnStartCommon));
			if (!mute)
			{
				this.sequence_0.AppendCallback(new TweenCallback(@class.method_0));
			}
			this.sequence_0.Append(this._target.DOLocalRotateQuaternion(Quaternion.Euler(this._targetUpRotation), duration).SetEase(this._targetUpEase));
			this.sequence_0.Join(this._roller.DOLocalRotateQuaternion(Quaternion.Euler(this._rollerUpRotation), duration2).SetEase(this._rollerUpEase));
			this.sequence_0.AppendCallback(new TweenCallback(this.OnCompleteUnfold));
			return this.sequence_0.AsTask(token);
		}

		// Token: 0x0600A8F2 RID: 43250 RVA: 0x004FA9B0 File Offset: 0x004F8BB0
		public Task Rocking(CancellationToken token)
		{
			this.sequence_0.Kill(false);
			this.sequence_0 = DOTween.Sequence();
			this.sequence_0.AppendCallback(new TweenCallback(this.PlayRockingAudio));
			this.sequence_0.Append(this._target.DOLocalRotateQuaternion(this.quaternion_0 * Quaternion.Euler(10f, 0f, 0f), 0.05f).SetEase(Ease.Linear));
			this.sequence_0.Join(this._roller.DOLocalRotateQuaternion(this.quaternion_2 * Quaternion.Euler(10f, 0f, 0f), 0.05f).SetEase(Ease.Linear));
			this.sequence_0.Append(this._target.DOLocalRotateQuaternion(this.quaternion_0, 0.05f).SetEase(Ease.Linear));
			this.sequence_0.Join(this._roller.DOLocalRotateQuaternion(this.quaternion_2, 0.05f).SetEase(Ease.Linear));
			return this.sequence_0.AsTask(token);
		}

		// Token: 0x0600A8F3 RID: 43251 RVA: 0x001E8731 File Offset: 0x001E6931
		public void OnStartCommon()
		{
			this.foldingTargetState_0 = FoldingTargetState.None;
			this.float_2 = Time.time;
		}

		// Token: 0x0600A8F4 RID: 43252 RVA: 0x001E8745 File Offset: 0x001E6945
		public void OnCompleteFold()
		{
			this.foldingTargetState_0 = FoldingTargetState.Fold;
			this.float_2 = Time.time;
		}

		// Token: 0x0600A8F5 RID: 43253 RVA: 0x001E8759 File Offset: 0x001E6959
		public void OnCompleteUnfold()
		{
			this.foldingTargetState_0 = FoldingTargetState.Unfold;
			this.float_2 = Time.time;
		}

		// Token: 0x0600A8F6 RID: 43254 RVA: 0x001E876D File Offset: 0x001E696D
		public float method_0(Quaternion leftRotation, Quaternion rightRotation, float defaultAngle)
		{
			return Quaternion.Angle(leftRotation, rightRotation) / defaultAngle;
		}

		// Token: 0x0600A8F7 RID: 43255 RVA: 0x001E8778 File Offset: 0x001E6978
		public float method_1(float percent)
		{
			return percent * this._duration;
		}

		// Token: 0x0600A8F8 RID: 43256 RVA: 0x001E8782 File Offset: 0x001E6982
		public void PlayFoldAudio(float volume)
		{
			this.PlayAudio(this._foldAudios[UnityEngine.Random.Range(0, 2)], volume);
		}

		// Token: 0x0600A8F9 RID: 43257 RVA: 0x001E8799 File Offset: 0x001E6999
		public void PlayUnfoldAudio(float volume)
		{
			this.PlayAudio(this._unfoldAudio, volume);
		}

		// Token: 0x0600A8FA RID: 43258 RVA: 0x001E87A8 File Offset: 0x001E69A8
		public void PlayRockingAudio()
		{
			this.PlayAudio(this._rockingAudio, 1f);
		}

		// Token: 0x0600A8FB RID: 43259 RVA: 0x001E87BB File Offset: 0x001E69BB
		public void PlayAudio(AudioSource audioSource, float volume)
		{
			AudioSource audioSource2 = this.audioSource_0;
			if (audioSource2 != null)
			{
				audioSource2.Stop();
			}
			this.audioSource_0 = audioSource;
			this.audioSource_0.volume = volume;
			this.audioSource_0.Play();
		}

		// Token: 0x04008878 RID: 34936
		[Range(0f, 1f)]
		[SerializeField]
		private float _duration = 1f;

		// Token: 0x04008879 RID: 34937
		[Space]
		[SerializeField]
		private Transform _target;

		// Token: 0x0400887A RID: 34938
		[SerializeField]
		private AnimationCurve _targetUpEase;

		// Token: 0x0400887B RID: 34939
		[SerializeField]
		private AnimationCurve _targetDownEase;

		// Token: 0x0400887C RID: 34940
		[SerializeField]
		private Vector3 _targetUpRotation;

		// Token: 0x0400887D RID: 34941
		[SerializeField]
		private Vector3 _targetDownRotation;

		// Token: 0x0400887E RID: 34942
		[Space]
		[SerializeField]
		private Transform _roller;

		// Token: 0x0400887F RID: 34943
		[SerializeField]
		private AnimationCurve _rollerUpEase;

		// Token: 0x04008880 RID: 34944
		[SerializeField]
		private AnimationCurve _rollerDownEase;

		// Token: 0x04008881 RID: 34945
		[SerializeField]
		private Vector3 _rollerUpRotation;

		// Token: 0x04008882 RID: 34946
		[SerializeField]
		private Vector3 _rollerDownRotation;

		// Token: 0x04008883 RID: 34947
		[Space]
		[SerializeField]
		private AudioSource[] _foldAudios;

		// Token: 0x04008884 RID: 34948
		[SerializeField]
		private AudioSource _unfoldAudio;

		// Token: 0x04008885 RID: 34949
		[SerializeField]
		private AudioSource _rockingAudio;

		// Token: 0x04008886 RID: 34950
		private Quaternion quaternion_0;

		// Token: 0x04008887 RID: 34951
		private Quaternion quaternion_1;

		// Token: 0x04008888 RID: 34952
		private Quaternion quaternion_2;

		// Token: 0x04008889 RID: 34953
		private Quaternion quaternion_3;

		// Token: 0x0400888A RID: 34954
		private float float_0;

		// Token: 0x0400888B RID: 34955
		private float float_1;

		// Token: 0x0400888C RID: 34956
		private FoldingTargetState foldingTargetState_0 = FoldingTargetState.Unfold;

		// Token: 0x0400888D RID: 34957
		private float float_2;

		// Token: 0x0400888E RID: 34958
		private AudioSource audioSource_0;

		// Token: 0x0400888F RID: 34959
		private Sequence sequence_0;

		// Token: 0x02002E6D RID: 11885
		[CompilerGenerated]
		public class Class2029
		{
			// Token: 0x06013650 RID: 79440 RVA: 0x0024A97B File Offset: 0x00248B7B
			public void method_0()
			{
				this.foldingPopperTarget_0.PlayFoldAudio(this.targetPercent);
			}

			// Token: 0x040101CE RID: 65998
			public FoldingPopperTarget foldingPopperTarget_0;

			// Token: 0x040101CF RID: 65999
			public float targetPercent;
		}

		// Token: 0x02002E6E RID: 11886
		[CompilerGenerated]
		public class Class2030
		{
			// Token: 0x06013652 RID: 79442 RVA: 0x0024A996 File Offset: 0x00248B96
			public void method_0()
			{
				this.foldingPopperTarget_0.PlayUnfoldAudio(this.targetPercent);
			}

			// Token: 0x040101D0 RID: 66000
			public FoldingPopperTarget foldingPopperTarget_0;

			// Token: 0x040101D1 RID: 66001
			public float targetPercent;
		}
	}
}
