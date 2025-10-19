using System;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x0200149F RID: 5279
	[RequireComponent(typeof(FoldingTarget))]
	public class RailTarget : MonoBehaviour, GInterface262
	{
		// Token: 0x17001951 RID: 6481
		// (get) Token: 0x0600A93A RID: 43322 RVA: 0x001E8A98 File Offset: 0x001E6C98
		public int Row
		{
			get
			{
				return this._row;
			}
		}

		// Token: 0x17001952 RID: 6482
		// (get) Token: 0x0600A93B RID: 43323 RVA: 0x001E8AA0 File Offset: 0x001E6CA0
		public bool Unfolded
		{
			get
			{
				return this._foldingTarget.Unfolded;
			}
		}

		// Token: 0x17001953 RID: 6483
		// (get) Token: 0x0600A93C RID: 43324 RVA: 0x001E8AAD File Offset: 0x001E6CAD
		public bool Folded
		{
			get
			{
				return this._foldingTarget.Folded;
			}
		}

		// Token: 0x17001954 RID: 6484
		// (get) Token: 0x0600A93D RID: 43325 RVA: 0x001E8ABA File Offset: 0x001E6CBA
		public bool Ready
		{
			get
			{
				return this._foldingTarget.Unfolded;
			}
		}

		// Token: 0x0600A93E RID: 43326 RVA: 0x001E8AC7 File Offset: 0x001E6CC7
		public void Awake()
		{
			this._foldingTarget = base.GetComponent<FoldingTarget>();
			this._movementSpeeds = new float[]
			{
				this._lowMovementSpeed,
				this._mediumMovementSpeed,
				this._highMovementSpeed
			};
		}

		// Token: 0x0600A93F RID: 43327 RVA: 0x001E8AFC File Offset: 0x001E6CFC
		public void Start()
		{
			this._defaultTargetPosition = this._target.position;
			this._defaultRailPosition = this._rail.position;
		}

		// Token: 0x1400028A RID: 650
		// (add) Token: 0x0600A940 RID: 43328 RVA: 0x004FB0AC File Offset: 0x004F92AC
		// (remove) Token: 0x0600A941 RID: 43329 RVA: 0x004FB0E4 File Offset: 0x004F92E4
		public event Action<RailTarget, TargetColliderType, int> OnHitTarget;

		// Token: 0x0600A942 RID: 43330 RVA: 0x001E8B20 File Offset: 0x001E6D20
		public void OnEnable()
		{
			if (this._paperTarget == null)
			{
				return;
			}
			this._paperTarget.OnHitTarget += this.method_0;
		}

		// Token: 0x0600A943 RID: 43331 RVA: 0x001E8B48 File Offset: 0x001E6D48
		public void OnDisable()
		{
			if (this._paperTarget == null)
			{
				return;
			}
			this._paperTarget.OnHitTarget -= this.method_0;
		}

		// Token: 0x0600A944 RID: 43332 RVA: 0x001E8B70 File Offset: 0x001E6D70
		public void method_0(TargetColliderType targetColliderType, int segmentTarget)
		{
			Action<RailTarget, TargetColliderType, int> onHitTarget = this.OnHitTarget;
			if (onHitTarget == null)
			{
				return;
			}
			onHitTarget(this, targetColliderType, segmentTarget);
		}

		// Token: 0x0600A945 RID: 43333 RVA: 0x001E8B85 File Offset: 0x001E6D85
		public void SetMovementSpeed(int currentMovementSpeed)
		{
			this.CurrentIndexMovementSpeed = currentMovementSpeed;
		}

		// Token: 0x0600A946 RID: 43334 RVA: 0x001E8B8E File Offset: 0x001E6D8E
		public Task Fold(bool mute, CancellationToken token)
		{
			return this._foldingTarget.Fold(mute, token);
		}

		// Token: 0x0600A947 RID: 43335 RVA: 0x001E8B9D File Offset: 0x001E6D9D
		public Task Unfold(bool mute, CancellationToken token)
		{
			return this._foldingTarget.Unfold(mute, token);
		}

		// Token: 0x0600A948 RID: 43336 RVA: 0x001E8BAC File Offset: 0x001E6DAC
		public Task Rocking(CancellationToken token)
		{
			return this._foldingTarget.Rocking(token);
		}

		// Token: 0x0600A949 RID: 43337 RVA: 0x004FB11C File Offset: 0x004F931C
		public Task method_1(CancellationToken token)
		{
			this._currentSequence.Kill(false);
			this._currentSequence = DOTween.Sequence();
			Sequence sequence = DOTween.Sequence();
			sequence.Append(this.method_4());
			sequence.Append(this.method_5());
			sequence.OnStart(new TweenCallback(this.method_2));
			sequence.OnKill(new TweenCallback(this.method_3));
			this._currentSequence.Append(sequence);
			return this._currentSequence.AsTask(token);
		}

		// Token: 0x0600A94A RID: 43338 RVA: 0x001E8BBA File Offset: 0x001E6DBA
		public void method_2()
		{
			this._currentMovement = RailTarget.MovementType.Horizontal;
			this.ShootingStart(this.CurrentIndexMovementSpeed);
		}

		// Token: 0x0600A94B RID: 43339 RVA: 0x001E8BCF File Offset: 0x001E6DCF
		public void method_3()
		{
			this.ShootingStop();
		}

		// Token: 0x0600A94C RID: 43340 RVA: 0x001E8BD7 File Offset: 0x001E6DD7
		public bool TryShooting(CancellationToken token, out Task task)
		{
			if (this._currentMovement == RailTarget.MovementType.Vertical)
			{
				task = null;
				return false;
			}
			task = this.method_1(token);
			return true;
		}

		// Token: 0x0600A94D RID: 43341 RVA: 0x004FB1A0 File Offset: 0x004F93A0
		public Tween method_4()
		{
			Sequence sequence = DOTween.Sequence();
			Vector3 a = (this._currentMovement == RailTarget.MovementType.Horizontal) ? this._target.position : this._defaultTargetPosition;
			Vector3 b = (this._targetDirection == RailTarget.HorizontalDirection.Right) ? this._rightPoint.position : this._leftPoint.position;
			float num = this._movementSpeeds[this.CurrentIndexMovementSpeed];
			float duration = Vector3.Distance(a, b) * (1f / num);
			if (this._targetDirection == RailTarget.HorizontalDirection.Right)
			{
				sequence.AppendCallback(new TweenCallback(this.method_7));
				sequence.Append(this.method_6(duration));
			}
			else
			{
				sequence.AppendCallback(new TweenCallback(this.method_9));
				sequence.Append(this.method_8(duration));
			}
			return sequence;
		}

		// Token: 0x0600A94E RID: 43342 RVA: 0x004FB25C File Offset: 0x004F945C
		public Tween method_5()
		{
			Sequence sequence = DOTween.Sequence();
			float num = this._movementSpeeds[this.CurrentIndexMovementSpeed];
			float duration = Vector3.Distance(this._rightPoint.position, this._leftPoint.position) * (1f / num);
			Tween t = this.method_6(duration);
			Tween t2 = this.method_8(duration);
			if (this._targetDirection == RailTarget.HorizontalDirection.Right)
			{
				sequence.AppendCallback(new TweenCallback(this.method_9));
				sequence.Append(t2);
				sequence.AppendCallback(new TweenCallback(this.method_7));
				sequence.Append(t);
			}
			else
			{
				sequence.AppendCallback(new TweenCallback(this.method_7));
				sequence.Append(t);
				sequence.AppendCallback(new TweenCallback(this.method_9));
				sequence.Append(t2);
			}
			sequence.SetLoops(int.MaxValue);
			return sequence;
		}

		// Token: 0x0600A94F RID: 43343 RVA: 0x001E8BF1 File Offset: 0x001E6DF1
		public Tween method_6(float duration)
		{
			return this._target.DOMove(this._rightPoint.position, duration, false).SetEase(Ease.Linear);
		}

		// Token: 0x0600A950 RID: 43344 RVA: 0x001E8C11 File Offset: 0x001E6E11
		public void method_7()
		{
			this._targetDirection = RailTarget.HorizontalDirection.Right;
		}

		// Token: 0x0600A951 RID: 43345 RVA: 0x001E8C1A File Offset: 0x001E6E1A
		public Tween method_8(float duration)
		{
			return this._target.DOMove(this._leftPoint.position, duration, false).SetEase(Ease.Linear);
		}

		// Token: 0x0600A952 RID: 43346 RVA: 0x001E8C3A File Offset: 0x001E6E3A
		public void method_9()
		{
			this._targetDirection = RailTarget.HorizontalDirection.Left;
		}

		// Token: 0x0600A953 RID: 43347 RVA: 0x004FB338 File Offset: 0x004F9538
		public Task method_10(CancellationToken token)
		{
			this._currentSequence.Kill(false);
			float num = this._movementSpeeds[this.CurrentIndexMovementSpeed];
			float duration = Vector3.Distance(this._target.position, this._defaultTargetPosition) * (1f / num);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(this._target.DOMove(this._defaultTargetPosition, duration, false).SetEase(Ease.Linear).OnStart(new TweenCallback(this.method_11)).OnComplete(new TweenCallback(this.method_12)).OnKill(new TweenCallback(this.method_13)));
			this._currentSequence = sequence;
			return this._currentSequence.AsTask(token);
		}

		// Token: 0x0600A954 RID: 43348 RVA: 0x001E8C43 File Offset: 0x001E6E43
		public void method_11()
		{
			this.ShootingStart(this.CurrentIndexMovementSpeed);
		}

		// Token: 0x0600A955 RID: 43349 RVA: 0x001E8C51 File Offset: 0x001E6E51
		public void method_12()
		{
			this._targetDirection = RailTarget.HorizontalDirection.Right;
			this._currentMovement = RailTarget.MovementType.Default;
			this.ShootingStop();
		}

		// Token: 0x0600A956 RID: 43350 RVA: 0x001E8C67 File Offset: 0x001E6E67
		public void method_13()
		{
			this.ShootingStop();
		}

		// Token: 0x0600A957 RID: 43351 RVA: 0x001E8C6F File Offset: 0x001E6E6F
		public bool TryResetShooting(CancellationToken token, out Task tween)
		{
			if (this._currentMovement == RailTarget.MovementType.Horizontal)
			{
				tween = this.method_10(token);
				return true;
			}
			tween = null;
			return false;
		}

		// Token: 0x0600A958 RID: 43352 RVA: 0x004FB3EC File Offset: 0x004F95EC
		public Task method_14(CancellationToken token)
		{
			this._currentSequence.Kill(false);
			float duration = Vector3.Distance(this._rail.position, this._frontPoint.position) * (1f / this._inspectMovementSpeed);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(this._rail.DOMove(this._frontPoint.position, duration, false).SetEase(Ease.Linear).OnStart(new TweenCallback(this.method_15)).OnComplete(new TweenCallback(this.method_16)).OnKill(new TweenCallback(this.method_17)));
			this._currentSequence = sequence;
			return this._currentSequence.AsTask(token);
		}

		// Token: 0x0600A959 RID: 43353 RVA: 0x001E8C89 File Offset: 0x001E6E89
		public void method_15()
		{
			this._railDirection = RailTarget.VerticalDirection.Backward;
			this._currentMovement = RailTarget.MovementType.Vertical;
			this.InspectStart();
		}

		// Token: 0x0600A95A RID: 43354 RVA: 0x001E8C9F File Offset: 0x001E6E9F
		public void method_16()
		{
			this.InspectStop();
		}

		// Token: 0x0600A95B RID: 43355 RVA: 0x001E8CA7 File Offset: 0x001E6EA7
		public void method_17()
		{
			this.InspectStop();
		}

		// Token: 0x0600A95C RID: 43356 RVA: 0x001E8CAF File Offset: 0x001E6EAF
		public bool TryInspect(CancellationToken token, out Task task)
		{
			if (this._currentMovement == RailTarget.MovementType.Horizontal)
			{
				task = null;
				return false;
			}
			task = this.method_14(token);
			return true;
		}

		// Token: 0x0600A95D RID: 43357 RVA: 0x004FB4A0 File Offset: 0x004F96A0
		public Task method_18(CancellationToken token)
		{
			this._currentSequence.Kill(false);
			float duration = Vector3.Distance(this._rail.position, this._defaultRailPosition) * (1f / this._inspectMovementSpeed);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(this._rail.DOMove(this._defaultRailPosition, duration, false).SetEase(Ease.Linear).OnStart(new TweenCallback(this.method_19)).OnComplete(new TweenCallback(this.method_20)).OnKill(new TweenCallback(this.method_21)));
			this._currentSequence = sequence;
			return this._currentSequence.AsTask(token);
		}

		// Token: 0x0600A95E RID: 43358 RVA: 0x001E8CC9 File Offset: 0x001E6EC9
		public void method_19()
		{
			this._railDirection = RailTarget.VerticalDirection.Forward;
			this.InspectStart();
		}

		// Token: 0x0600A95F RID: 43359 RVA: 0x001E8CD8 File Offset: 0x001E6ED8
		public void method_20()
		{
			this._currentMovement = RailTarget.MovementType.Default;
			this.InspectStop();
		}

		// Token: 0x0600A960 RID: 43360 RVA: 0x001E8CE7 File Offset: 0x001E6EE7
		public void method_21()
		{
			this.InspectStop();
		}

		// Token: 0x0600A961 RID: 43361 RVA: 0x001E8CEF File Offset: 0x001E6EEF
		public bool TryResetInspect(CancellationToken token, out Task tween)
		{
			if (this._currentMovement == RailTarget.MovementType.Vertical)
			{
				tween = this.method_18(token);
				return true;
			}
			tween = null;
			return false;
		}

		// Token: 0x0600A962 RID: 43362 RVA: 0x001E8D09 File Offset: 0x001E6F09
		public Task RestoreInspect(CancellationToken token)
		{
			if (this._railDirection == RailTarget.VerticalDirection.Forward)
			{
				return this.method_18(token);
			}
			return this.method_14(token);
		}

		// Token: 0x0600A963 RID: 43363 RVA: 0x001E8D22 File Offset: 0x001E6F22
		public bool TryRestoreInspect(CancellationToken token, out Task tween)
		{
			if (this._currentMovement == RailTarget.MovementType.Vertical)
			{
				tween = this.RestoreInspect(token);
				return true;
			}
			tween = null;
			return false;
		}

		// Token: 0x0600A964 RID: 43364 RVA: 0x001E8D3C File Offset: 0x001E6F3C
		public void ShootingStart(int speed)
		{
			this._shootingLoopAudio.pitch = this._defaultShootingLoopPitch + this._shootingLoopPitchIncrease * (float)speed;
			this._shootingStartAudio.Play();
			this._shootingLoopAudio.Play();
		}

		// Token: 0x0600A965 RID: 43365 RVA: 0x001E8D6F File Offset: 0x001E6F6F
		public void ShootingStop()
		{
			this._shootingLoopAudio.Stop();
			this._shootingStopAudio.Play();
		}

		// Token: 0x0600A966 RID: 43366 RVA: 0x004FB54C File Offset: 0x004F974C
		public void InspectStart()
		{
			this._shootingStartAudio.Play();
			AudioSource[] inspectLoopAudios = this._inspectLoopAudios;
			for (int i = 0; i < inspectLoopAudios.Length; i++)
			{
				inspectLoopAudios[i].Play();
			}
		}

		// Token: 0x0600A967 RID: 43367 RVA: 0x004FB584 File Offset: 0x004F9784
		public void InspectStop()
		{
			AudioSource[] inspectLoopAudios = this._inspectLoopAudios;
			for (int i = 0; i < inspectLoopAudios.Length; i++)
			{
				inspectLoopAudios[i].Stop();
			}
			this._shootingStopAudio.Play();
		}

		// Token: 0x040088AF RID: 34991
		[Space]
		[SerializeField]
		private int _row;

		// Token: 0x040088B0 RID: 34992
		[Space]
		[SerializeField]
		private Transform _leftPoint;

		// Token: 0x040088B1 RID: 34993
		[SerializeField]
		private Transform _rightPoint;

		// Token: 0x040088B2 RID: 34994
		[SerializeField]
		private Transform _frontPoint;

		// Token: 0x040088B3 RID: 34995
		[Space]
		[SerializeField]
		private float _lowMovementSpeed = 1f;

		// Token: 0x040088B4 RID: 34996
		[SerializeField]
		private float _mediumMovementSpeed = 2f;

		// Token: 0x040088B5 RID: 34997
		[SerializeField]
		private float _highMovementSpeed = 3f;

		// Token: 0x040088B6 RID: 34998
		[SerializeField]
		private float _inspectMovementSpeed = 4f;

		// Token: 0x040088B7 RID: 34999
		[SerializeField]
		private PaperTarget _paperTarget;

		// Token: 0x040088B8 RID: 35000
		[Space]
		[SerializeField]
		private Transform _target;

		// Token: 0x040088B9 RID: 35001
		[SerializeField]
		private Transform _rail;

		// Token: 0x040088BA RID: 35002
		[Space]
		[SerializeField]
		private AudioSource _shootingStartAudio;

		// Token: 0x040088BB RID: 35003
		[SerializeField]
		private AudioSource _shootingStopAudio;

		// Token: 0x040088BC RID: 35004
		[SerializeField]
		private AudioSource _shootingLoopAudio;

		// Token: 0x040088BD RID: 35005
		[SerializeField]
		private AudioSource[] _inspectLoopAudios;

		// Token: 0x040088BE RID: 35006
		private Vector3 _defaultTargetPosition;

		// Token: 0x040088BF RID: 35007
		private Vector3 _defaultRailPosition;

		// Token: 0x040088C0 RID: 35008
		private RailTarget.HorizontalDirection _targetDirection;

		// Token: 0x040088C1 RID: 35009
		private RailTarget.VerticalDirection _railDirection;

		// Token: 0x040088C2 RID: 35010
		private int CurrentIndexMovementSpeed;

		// Token: 0x040088C3 RID: 35011
		private float[] _movementSpeeds;

		// Token: 0x040088C4 RID: 35012
		private RailTarget.MovementType _currentMovement;

		// Token: 0x040088C5 RID: 35013
		private Sequence _currentSequence;

		// Token: 0x040088C6 RID: 35014
		private FoldingTarget _foldingTarget;

		// Token: 0x040088C8 RID: 35016
		private readonly float _defaultShootingLoopPitch = 0.8f;

		// Token: 0x040088C9 RID: 35017
		private readonly float _shootingLoopPitchIncrease = 0.1f;

		// Token: 0x02002E79 RID: 11897
		public enum MovementSpeed
		{
			// Token: 0x040101F2 RID: 66034
			Low,
			// Token: 0x040101F3 RID: 66035
			Medium,
			// Token: 0x040101F4 RID: 66036
			High
		}

		// Token: 0x02002E7A RID: 11898
		public enum HorizontalDirection
		{
			// Token: 0x040101F6 RID: 66038
			Right,
			// Token: 0x040101F7 RID: 66039
			Left
		}

		// Token: 0x02002E7B RID: 11899
		public enum VerticalDirection
		{
			// Token: 0x040101F9 RID: 66041
			Forward,
			// Token: 0x040101FA RID: 66042
			Backward
		}

		// Token: 0x02002E7C RID: 11900
		public enum MovementType
		{
			// Token: 0x040101FC RID: 66044
			Default,
			// Token: 0x040101FD RID: 66045
			Horizontal,
			// Token: 0x040101FE RID: 66046
			Vertical
		}
	}
}
