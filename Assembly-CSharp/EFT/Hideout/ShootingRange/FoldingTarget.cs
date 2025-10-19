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
	// Token: 0x02001499 RID: 5273
	public class FoldingTarget : MonoBehaviour, GInterface262
	{
		// Token: 0x17001948 RID: 6472
		// (get) Token: 0x0600A8FD RID: 43261 RVA: 0x001E8806 File Offset: 0x001E6A06
		public bool Unfolded
		{
			get
			{
				return this.foldingTargetState_0 == FoldingTargetState.Unfold;
			}
		}

		// Token: 0x17001949 RID: 6473
		// (get) Token: 0x0600A8FE RID: 43262 RVA: 0x001E8811 File Offset: 0x001E6A11
		public bool Folded
		{
			get
			{
				return this.foldingTargetState_0 == FoldingTargetState.Fold;
			}
		}

		// Token: 0x0600A8FF RID: 43263 RVA: 0x001E881C File Offset: 0x001E6A1C
		public void Awake()
		{
			this.quaternion_0 = Quaternion.Euler(this._targetUpRotation);
			this.quaternion_1 = Quaternion.Euler(this._targetDownRotation);
			this.float_0 = Quaternion.Angle(this.quaternion_0, this.quaternion_1);
		}

		// Token: 0x0600A900 RID: 43264 RVA: 0x004FAACC File Offset: 0x004F8CCC
		public Task Fold(bool mute, CancellationToken token)
		{
			FoldingTarget.Class2031 @class = new FoldingTarget.Class2031();
			@class.foldingTarget_0 = this;
			@class.percent = this.method_0(this._target.localRotation, this.quaternion_1);
			float duration = this.method_1(@class.percent);
			this.sequence_0.Kill(false);
			this.sequence_0 = DOTween.Sequence();
			this.sequence_0.AppendCallback(new TweenCallback(this.OnStartCommon));
			if (!mute)
			{
				this.sequence_0.AppendCallback(new TweenCallback(@class.method_0));
			}
			this.sequence_0.Append(this._target.DOLocalRotateQuaternion(this.quaternion_1, duration).SetEase(Ease.Linear));
			this.sequence_0.AppendCallback(new TweenCallback(this.OnCompleteFold));
			return this.sequence_0.AsTask(token);
		}

		// Token: 0x0600A901 RID: 43265 RVA: 0x004FABA4 File Offset: 0x004F8DA4
		public Task Unfold(bool mute, CancellationToken token)
		{
			FoldingTarget.Class2032 @class = new FoldingTarget.Class2032();
			@class.foldingTarget_0 = this;
			@class.percent = this.method_0(this._target.localRotation, this.quaternion_0);
			float duration = this.method_1(@class.percent);
			this.sequence_0.Kill(false);
			this.sequence_0 = DOTween.Sequence();
			this.sequence_0.AppendCallback(new TweenCallback(this.OnStartCommon));
			if (!mute)
			{
				this.sequence_0.AppendCallback(new TweenCallback(@class.method_0));
			}
			this.sequence_0.Append(this._target.DOLocalRotateQuaternion(this.quaternion_0, duration).SetEase(Ease.Linear));
			this.sequence_0.AppendCallback(new TweenCallback(this.OnCompleteUnfold));
			return this.sequence_0.AsTask(token);
		}

		// Token: 0x0600A902 RID: 43266 RVA: 0x001E8857 File Offset: 0x001E6A57
		public Task Rocking(CancellationToken token)
		{
			return Task.CompletedTask;
		}

		// Token: 0x0600A903 RID: 43267 RVA: 0x001E885E File Offset: 0x001E6A5E
		public void OnStartCommon()
		{
			this.foldingTargetState_0 = FoldingTargetState.None;
		}

		// Token: 0x0600A904 RID: 43268 RVA: 0x001E8867 File Offset: 0x001E6A67
		public void OnCompleteFold()
		{
			this.foldingTargetState_0 = FoldingTargetState.Fold;
		}

		// Token: 0x0600A905 RID: 43269 RVA: 0x001E8870 File Offset: 0x001E6A70
		public void OnCompleteUnfold()
		{
			this.foldingTargetState_0 = FoldingTargetState.Unfold;
		}

		// Token: 0x0600A906 RID: 43270 RVA: 0x001E8879 File Offset: 0x001E6A79
		public float method_0(Quaternion leftRotation, Quaternion rightRotation)
		{
			return Quaternion.Angle(leftRotation, rightRotation) / this.float_0;
		}

		// Token: 0x0600A907 RID: 43271 RVA: 0x001E8889 File Offset: 0x001E6A89
		public float method_1(float percent)
		{
			return percent * this._duration;
		}

		// Token: 0x0600A908 RID: 43272 RVA: 0x001E8893 File Offset: 0x001E6A93
		public void PlayFoldAudio(float volume)
		{
			this.PlayAudio(this._foldAudio, volume);
		}

		// Token: 0x0600A909 RID: 43273 RVA: 0x001E88A2 File Offset: 0x001E6AA2
		public void PlayUnfoldAudio(float volume)
		{
			this.PlayAudio(this._unfoldAudio, volume);
		}

		// Token: 0x0600A90A RID: 43274 RVA: 0x001E88B1 File Offset: 0x001E6AB1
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

		// Token: 0x04008890 RID: 34960
		[Range(0f, 1f)]
		[SerializeField]
		private float _duration = 1f;

		// Token: 0x04008891 RID: 34961
		[Space]
		[SerializeField]
		private Transform _target;

		// Token: 0x04008892 RID: 34962
		[SerializeField]
		private Vector3 _targetUpRotation;

		// Token: 0x04008893 RID: 34963
		[SerializeField]
		private Vector3 _targetDownRotation;

		// Token: 0x04008894 RID: 34964
		[Space]
		[SerializeField]
		private AudioSource _foldAudio;

		// Token: 0x04008895 RID: 34965
		[SerializeField]
		private AudioSource _unfoldAudio;

		// Token: 0x04008896 RID: 34966
		private Quaternion quaternion_0;

		// Token: 0x04008897 RID: 34967
		private Quaternion quaternion_1;

		// Token: 0x04008898 RID: 34968
		private float float_0;

		// Token: 0x04008899 RID: 34969
		private FoldingTargetState foldingTargetState_0;

		// Token: 0x0400889A RID: 34970
		private AudioSource audioSource_0;

		// Token: 0x0400889B RID: 34971
		private Sequence sequence_0;

		// Token: 0x02002E6F RID: 11887
		[CompilerGenerated]
		public class Class2031
		{
			// Token: 0x06013654 RID: 79444 RVA: 0x0024A9B1 File Offset: 0x00248BB1
			public void method_0()
			{
				this.foldingTarget_0.PlayFoldAudio(this.percent);
			}

			// Token: 0x040101D2 RID: 66002
			public FoldingTarget foldingTarget_0;

			// Token: 0x040101D3 RID: 66003
			public float percent;
		}

		// Token: 0x02002E70 RID: 11888
		[CompilerGenerated]
		public class Class2032
		{
			// Token: 0x06013656 RID: 79446 RVA: 0x0024A9CC File Offset: 0x00248BCC
			public void method_0()
			{
				this.foldingTarget_0.PlayUnfoldAudio(this.percent);
			}

			// Token: 0x040101D4 RID: 66004
			public FoldingTarget foldingTarget_0;

			// Token: 0x040101D5 RID: 66005
			public float percent;
		}
	}
}
