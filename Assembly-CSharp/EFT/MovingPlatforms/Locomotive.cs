using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

namespace EFT.MovingPlatforms
{
	// Token: 0x02001C12 RID: 7186
	public class Locomotive : MovingPlatform
	{
		// Token: 0x17002574 RID: 9588
		// (get) Token: 0x0600D9FB RID: 55803 RVA: 0x0020856D File Offset: 0x0020676D
		public override Vector3[] CachedDirections
		{
			get
			{
				return this._cachedDirections;
			}
		}

		// Token: 0x17002575 RID: 9589
		// (get) Token: 0x0600D9FC RID: 55804 RVA: 0x00208575 File Offset: 0x00206775
		public float TravelSpeed
		{
			get
			{
				return this.float_2 / Time.deltaTime;
			}
		}

		// Token: 0x17002576 RID: 9590
		// (get) Token: 0x0600D9FD RID: 55805 RVA: 0x0057F36C File Offset: 0x0057D56C
		public AudioSource AudioSource_0
		{
			get
			{
				foreach (AudioSource audioSource in this.Sources)
				{
					if (audioSource.isPlaying)
					{
						return audioSource;
					}
				}
				return null;
			}
		}

		// Token: 0x17002577 RID: 9591
		// (get) Token: 0x0600D9FE RID: 55806 RVA: 0x0057F3A0 File Offset: 0x0057D5A0
		public AudioSource AudioSource_1
		{
			get
			{
				foreach (AudioSource audioSource in this.Sources)
				{
					if (!audioSource.isPlaying)
					{
						return audioSource;
					}
				}
				foreach (AudioSource audioSource2 in this.Sources)
				{
					if (!audioSource2.loop)
					{
						return audioSource2;
					}
				}
				return this.Sources[0];
			}
		}

		// Token: 0x0600D9FF RID: 55807 RVA: 0x0057F3FC File Offset: 0x0057D5FC
		public override void Init(DateTime depart)
		{
			base.Init(depart);
			BetterAudio betterAudio;
			if (MonoBehaviourSingleton<BetterAudio>.Exist(out betterAudio))
			{
				foreach (AudioSource audioSource in this.Sources)
				{
					if (audioSource != null)
					{
						audioSource.outputAudioMixerGroup = betterAudio.VehicleOutMixer;
					}
				}
				if (this.HummingSource != null)
				{
					this.HummingSource.maxDistance = (float)this._hummingSourceRolloff;
					this.HummingSource.outputAudioMixerGroup = betterAudio.VehicleOutMixer;
				}
			}
			this.queue_0 = new Queue<Locomotive.SoundEvent>();
			for (int j = 0; j < this.SoundEvents.Length; j++)
			{
				Locomotive.SoundEvent soundEvent = (j + 1 < this.SoundEvents.Length) ? this.SoundEvents[j + 1] : null;
				if (soundEvent != null)
				{
					soundEvent.SetAbsoluteTime(this._travelStateTiming);
				}
				if (soundEvent == null || soundEvent.Time >= base.CurrentRouteTime)
				{
					this.queue_0.Enqueue(this.SoundEvents[j]);
				}
			}
			this.float_1 = this.queue_0.Peek().Time;
			if (base.CurrentRouteTime > 0f)
			{
				this.Move(true);
				this.method_3();
			}
			foreach (Carriage carriage2 in this.Carriage)
			{
				carriage2.Init(depart);
				carriage2.Move(true);
			}
			this.action_0 = this.TravelState.Bind(new Action<Locomotive.ETravelState>(this.method_0));
		}

		// Token: 0x0600DA00 RID: 55808 RVA: 0x0057F568 File Offset: 0x0057D768
		public void method_0(Locomotive.ETravelState state)
		{
			ExfiltrationControllerClass.Instance.LogInfo("Locomotive State: {0}", new object[]
			{
				state
			});
			this.OnRoute = (state == Locomotive.ETravelState.OnRouteBack || state == Locomotive.ETravelState.OnRouteToDestination);
			if (Singleton<BotEventHandler>.Instantiated)
			{
				Singleton<BotEventHandler>.Instance.TrainCome(state);
			}
			if (state == Locomotive.ETravelState.Finished)
			{
				Carriage[] carriage = this.Carriage;
				for (int i = 0; i < carriage.Length; i++)
				{
					carriage[i].OnRouteFinished();
				}
				this.OnRouteFinished();
			}
		}

		// Token: 0x0600DA01 RID: 55809 RVA: 0x00208583 File Offset: 0x00206783
		public override void OnRouteFinished()
		{
			base.OnRouteFinished();
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600DA02 RID: 55810 RVA: 0x0057F5E0 File Offset: 0x0057D7E0
		public Vector3 FindNearestPointOnLine(Vector3 origin, Vector3 end, Vector3 point)
		{
			Vector3 vector = end - origin;
			Vector3 rhs = point - origin;
			Vector3 normalized = vector.normalized;
			float num = Vector3.Dot(normalized, rhs);
			if (num <= 0f)
			{
				return origin;
			}
			return origin + Vector3.ClampMagnitude(normalized * num, vector.magnitude);
		}

		// Token: 0x0600DA03 RID: 55811 RVA: 0x0020859B File Offset: 0x0020679B
		public void LateUpdate()
		{
			this.method_3();
			this.method_2();
			if (this.OnRoute)
			{
				this.method_1();
			}
		}

		// Token: 0x0600DA04 RID: 55812 RVA: 0x0057F630 File Offset: 0x0057D830
		public void method_1()
		{
			Quaternion rhs = Quaternion.Euler(-this.float_2 * 180f / 3.1415927f / this._wheelRadius, 0f, 0f);
			Transform[] wheelTransforms = this.WheelTransforms;
			for (int i = 0; i < wheelTransforms.Length; i++)
			{
				wheelTransforms[i].localRotation *= rhs;
			}
		}

		// Token: 0x0600DA05 RID: 55813 RVA: 0x0057F690 File Offset: 0x0057D890
		public void method_2()
		{
			if (this.OnRoute && this.Carriage.Length != 0 && CameraClass.Instance.Camera != null)
			{
				this.Sources[0].transform.position = this.FindNearestPointOnLine(this.Carriage[this.Carriage.Length - 1].transform.position, this.Transform.position, CameraClass.Instance.Camera.transform.position);
			}
			if (base.CurrentRouteTime < this.float_1)
			{
				return;
			}
			Locomotive.SoundEvent soundEvent = this.queue_0.Dequeue();
			if (soundEvent.InterruptsOther)
			{
				base.StartCoroutine(this.FadeOut(soundEvent.OtherSourceFadeOut));
			}
			base.StartCoroutine(this.FadeIn(soundEvent));
			this.float_1 = ((this.queue_0.Count > 0) ? this.queue_0.Peek().Time : float.PositiveInfinity);
		}

		// Token: 0x0600DA06 RID: 55814 RVA: 0x002085B7 File Offset: 0x002067B7
		public IEnumerator FadeIn(Locomotive.SoundEvent sound)
		{
			Locomotive.Class2608 @class = new Locomotive.Class2608(0);
			@class.locomotive_0 = this;
			@class.sound = sound;
			return @class;
		}

		// Token: 0x0600DA07 RID: 55815 RVA: 0x002085CD File Offset: 0x002067CD
		public IEnumerator FadeOut(float time)
		{
			Locomotive.Class2609 @class = new Locomotive.Class2609(0);
			@class.locomotive_0 = this;
			@class.time = time;
			return @class;
		}

		// Token: 0x0600DA08 RID: 55816 RVA: 0x0057F784 File Offset: 0x0057D984
		public void CacheDirections()
		{
			float currentDistance = 0f;
			float t = 0f;
			List<Vector3> list = new List<Vector3>();
			int num = 0;
			while ((float)num < this.CurveApproxLength)
			{
				float num2 = 0f;
				Vector3 pointForHomogeneousMovement = this.Spline.GetPointForHomogeneousMovement(currentDistance, (float)num, this.Precision, ref t);
				Vector3 pointForHomogeneousMovement2 = this.Spline.GetPointForHomogeneousMovement(0f, (float)num + this._cachePredictionDistance, this.Precision, ref num2);
				currentDistance = (float)num;
				Vector3 vector = pointForHomogeneousMovement2 - pointForHomogeneousMovement;
				list.Add((Vector3.Distance(pointForHomogeneousMovement2, pointForHomogeneousMovement) < this._cachePredictionDistance / 10f) ? this.Spline.GetDirection(t) : vector.normalized);
				num++;
			}
			this._cachedDirections = list.ToArray();
		}

		// Token: 0x0600DA09 RID: 55817 RVA: 0x0057F84C File Offset: 0x0057DA4C
		public override void Move(bool force = false)
		{
			base.Move(force);
			float num = this.MovementCurve.Evaluate(base.CurrentRouteTime);
			this.float_2 = (this.OnRoute ? (num - this._currentDistance) : 0f);
			if (!this.OnRoute && !force)
			{
				return;
			}
			Vector3 vector = this.Spline.GetPointForHomogeneousMovement(this._currentDistance, num, this.Precision, ref this._currentTime);
			this._currentDistance = num;
			vector = this.LinearInterpolator.GetPosition(vector, this._currentDistance, out this.SuspensionBlendFactor);
			Quaternion rotationAtCurrentDistance = base.RotationAtCurrentDistance;
			Vector3 position = vector - rotationAtCurrentDistance * this._contactPoint;
			base.Jitter(ref position, ref rotationAtCurrentDistance);
			this.SetPositionAndRotation(position, rotationAtCurrentDistance);
		}

		// Token: 0x0600DA0A RID: 55818 RVA: 0x0057F908 File Offset: 0x0057DB08
		public void method_3()
		{
			int value = 0;
			for (int i = 0; i < this._travelStateTiming.Length; i++)
			{
				if (base.CurrentRouteTime >= this._travelStateTiming[i])
				{
					value = i;
				}
			}
			this.TravelState.Value = (Locomotive.ETravelState)value;
		}

		// Token: 0x0600DA0B RID: 55819 RVA: 0x0057F948 File Offset: 0x0057DB48
		[ContextMenu("Start_position")]
		public override void PlaceAtStartPosition()
		{
			float num = 0f;
			Vector3 pointForHomogeneousMovement = this.Spline.GetPointForHomogeneousMovement(0f, this.MovementCurve.Evaluate(0f), this.Precision, ref num);
			this._currentDistance = this.MovementCurve.Evaluate(0f);
			Quaternion rotationAtCurrentDistance = base.RotationAtCurrentDistance;
			this._currentDistance = 0f;
			Vector3 position = pointForHomogeneousMovement - rotationAtCurrentDistance * this._contactPoint;
			base.transform.SetPositionAndRotation(position, rotationAtCurrentDistance);
			Carriage[] carriage = this.Carriage;
			for (int i = 0; i < carriage.Length; i++)
			{
				carriage[i].PlaceAtStartPosition();
			}
		}

		// Token: 0x0600DA0C RID: 55820 RVA: 0x002085E3 File Offset: 0x002067E3
		public float GetArrivedTiming()
		{
			return this._travelStateTiming[2];
		}

		// Token: 0x0600DA0D RID: 55821 RVA: 0x0057F9EC File Offset: 0x0057DBEC
		[ContextMenu("End_Position")]
		public override void PlaceAtEndPosition()
		{
			float num = this.MovementCurve.Evaluate(this.GetArrivedTiming());
			float num2 = 0f;
			Vector3 vector = this.Spline.GetPointForHomogeneousMovement(0f, num, this.Precision, ref num2);
			Debug.Log(string.Format("{0} x:{1}, y:{2}, z:{3} ::: {4}", new object[]
			{
				base.gameObject.name,
				vector.x,
				vector.y,
				vector.z,
				num
			}));
			vector = this.LinearInterpolator.GetPosition(vector, num);
			Quaternion rotation = base.RotationAtDistance(num);
			Vector3 position = vector - rotation * this._contactPoint;
			base.transform.SetPositionAndRotation(position, rotation);
			Carriage[] carriage = this.Carriage;
			for (int i = 0; i < carriage.Length; i++)
			{
				carriage[i].PlaceAtEndPosition();
			}
		}

		// Token: 0x0600DA0E RID: 55822 RVA: 0x0057FAE0 File Offset: 0x0057DCE0
		public override void OnDrawGizmosSelected()
		{
			Gizmos.DrawWireSphere(base.transform.TransformPoint(this._contactPoint), 0.2f);
			base.OnDrawGizmosSelected();
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(this.LinearInterpolator.Point1, 0.1f);
			Gizmos.DrawWireSphere(this.LinearInterpolator.Point2, 0.1f);
		}

		// Token: 0x0600DA0F RID: 55823 RVA: 0x0057FB44 File Offset: 0x0057DD44
		public void SetBoardingTime(float time)
		{
			if (time <= 1f)
			{
				return;
			}
			float num = this.MovementCurve.keys[3].time - this.MovementCurve.keys[2].time;
			float num2 = time - num;
			if (num2 > 0f)
			{
				this.method_4(4, num2);
				this.method_4(3, num2);
			}
			else
			{
				this.method_4(3, num2);
				this.method_4(4, num2);
			}
			this.CalculateLength();
		}

		// Token: 0x0600DA10 RID: 55824 RVA: 0x0057FBBC File Offset: 0x0057DDBC
		public void method_4(int index, float dt)
		{
			this.MovementCurve.MoveKey(index, new Keyframe(this.MovementCurve.keys[index].time + dt, this.MovementCurve.keys[index].value, this.MovementCurve.keys[index].inTangent, this.MovementCurve.keys[index].outTangent, this.MovementCurve.keys[index].inWeight, this.MovementCurve.keys[index].outWeight));
		}

		// Token: 0x0600DA11 RID: 55825 RVA: 0x0057FC64 File Offset: 0x0057DE64
		public override void CalculateLength()
		{
			Locomotive.Class2607 @class = new Locomotive.Class2607();
			@class.locomotive_0 = this;
			this._travelStateTiming = new float[Enum.GetNames(typeof(Locomotive.ETravelState)).Length];
			this._travelStateTiming[0] = 0f;
			this._travelStateTiming[1] = float.Epsilon;
			@class.maxDistance = this.MovementCurve.keys.Max(new Func<Keyframe, float>(Locomotive.Class2606.class2606_0.method_0));
			this._travelStateTiming[2] = this.MovementCurve.keys.FirstOrDefault(new Func<Keyframe, bool>(@class.method_0)).time;
			this._travelStateTiming[3] = this.MovementCurve.keys.FirstOrDefault(new Func<Keyframe, bool>(@class.method_1)).time - this.DepartTMinus;
			this._travelStateTiming[4] = this.MovementCurve.keys.FirstOrDefault(new Func<Keyframe, bool>(@class.method_2)).time;
			this._travelStateTiming[5] = this.MovementCurve.GetDuration();
			base.CalculateLength();
		}

		// Token: 0x0400A6CB RID: 42699
		private static float float_0 = 90f;

		// Token: 0x0400A6CC RID: 42700
		[Header("Directions Cache")]
		[SerializeField]
		private Vector3[] _cachedDirections;

		// Token: 0x0400A6CD RID: 42701
		[SerializeField]
		private float _cachePredictionDistance = 12f;

		// Token: 0x0400A6CE RID: 42702
		[Header("Sounds")]
		[SerializeField]
		private AudioSource[] Sources;

		// Token: 0x0400A6CF RID: 42703
		public Locomotive.SoundEvent[] SoundEvents;

		// Token: 0x0400A6D0 RID: 42704
		[SerializeField]
		private AudioSource HummingSource;

		// Token: 0x0400A6D1 RID: 42705
		[SerializeField]
		private int _hummingSourceRolloff = 80;

		// Token: 0x0400A6D2 RID: 42706
		[Header("Wheels")]
		[SerializeField]
		private Transform[] WheelTransforms;

		// Token: 0x0400A6D3 RID: 42707
		[SerializeField]
		private float _wheelRadius;

		// Token: 0x0400A6D4 RID: 42708
		[SerializeField]
		private float[] _travelStateTiming;

		// Token: 0x0400A6D5 RID: 42709
		public readonly BindableStateClass<Locomotive.ETravelState> TravelState = new BindableStateClass<Locomotive.ETravelState>(Locomotive.ETravelState.NotStarted, GClass866<Locomotive.ETravelState>.EqualityComparer);

		// Token: 0x0400A6D6 RID: 42710
		public Carriage[] Carriage;

		// Token: 0x0400A6D7 RID: 42711
		public Action Arrived;

		// Token: 0x0400A6D8 RID: 42712
		public Action Departed;

		// Token: 0x0400A6D9 RID: 42713
		public float DepartTMinus = 3f;

		// Token: 0x0400A6DA RID: 42714
		public bool OnRoute;

		// Token: 0x0400A6DB RID: 42715
		public float SuspensionBlendFactor;

		// Token: 0x0400A6DC RID: 42716
		private float float_1;

		// Token: 0x0400A6DD RID: 42717
		private Queue<Locomotive.SoundEvent> queue_0;

		// Token: 0x0400A6DE RID: 42718
		private float float_2;

		// Token: 0x0400A6DF RID: 42719
		private Action action_0;

		// Token: 0x020032E2 RID: 13026
		[Serializable]
		public class SoundEvent
		{
			// Token: 0x0601463B RID: 83515 RVA: 0x002558A9 File Offset: 0x00253AA9
			public float SetAbsoluteTime(float[] timings)
			{
				this.Time = timings[(int)this.TravelState] + this.RelativeTime;
				return this.Time;
			}

			// Token: 0x0401107B RID: 69755
			public AudioClip Clip;

			// Token: 0x0401107C RID: 69756
			public Locomotive.ETravelState TravelState = Locomotive.ETravelState.OnRouteToDestination;

			// Token: 0x0401107D RID: 69757
			public float RelativeTime;

			// Token: 0x0401107E RID: 69758
			[HideInInspector]
			public float Time;

			// Token: 0x0401107F RID: 69759
			public bool Loop;

			// Token: 0x04011080 RID: 69760
			public float FadeIn = 1f;

			// Token: 0x04011081 RID: 69761
			public bool InterruptsOther;

			// Token: 0x04011082 RID: 69762
			public float OtherSourceFadeOut = 2f;

			// Token: 0x04011083 RID: 69763
			[Range(0f, 1f)]
			public float Volume = 1f;

			// Token: 0x04011084 RID: 69764
			public int Rolloff = 300;
		}

		// Token: 0x020032E3 RID: 13027
		public enum ETravelState
		{
			// Token: 0x04011086 RID: 69766
			NotStarted,
			// Token: 0x04011087 RID: 69767
			OnRouteToDestination,
			// Token: 0x04011088 RID: 69768
			Arrived,
			// Token: 0x04011089 RID: 69769
			Departing,
			// Token: 0x0401108A RID: 69770
			OnRouteBack,
			// Token: 0x0401108B RID: 69771
			Finished
		}

		// Token: 0x020032E4 RID: 13028
		[CompilerGenerated]
		[Serializable]
		public class Class2606
		{
			// Token: 0x0601463F RID: 83519 RVA: 0x00255915 File Offset: 0x00253B15
			public float method_0(Keyframe x)
			{
				return x.value;
			}

			// Token: 0x0401108C RID: 69772
			public static readonly Locomotive.Class2606 class2606_0 = new Locomotive.Class2606();

			// Token: 0x0401108D RID: 69773
			public static Func<Keyframe, float> func_0;
		}

		// Token: 0x020032E5 RID: 13029
		[CompilerGenerated]
		public class Class2607
		{
			// Token: 0x06014641 RID: 83521 RVA: 0x00255926 File Offset: 0x00253B26
			public bool method_0(Keyframe x)
			{
				return x.value == this.maxDistance;
			}

			// Token: 0x06014642 RID: 83522 RVA: 0x00255937 File Offset: 0x00253B37
			public bool method_1(Keyframe x)
			{
				return x.value == this.maxDistance && x.time > this.locomotive_0._travelStateTiming[2];
			}

			// Token: 0x06014643 RID: 83523 RVA: 0x00255960 File Offset: 0x00253B60
			public bool method_2(Keyframe x)
			{
				return x.value == this.maxDistance && x.time > this.locomotive_0._travelStateTiming[2];
			}

			// Token: 0x0401108E RID: 69774
			public float maxDistance;

			// Token: 0x0401108F RID: 69775
			public Locomotive locomotive_0;
		}
	}
}
