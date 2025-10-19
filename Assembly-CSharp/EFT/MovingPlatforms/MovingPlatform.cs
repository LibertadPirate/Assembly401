using System;
using System.Collections.Generic;
using BezierSplineTools;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.MovingPlatforms
{
	// Token: 0x02001C13 RID: 7187
	public abstract class MovingPlatform : MonoBehaviour, IPhysicsTrigger
	{
		// Token: 0x17002578 RID: 9592
		// (get) Token: 0x0600DA14 RID: 55828 RVA: 0x00208630 File Offset: 0x00206830
		// (set) Token: 0x0600DA15 RID: 55829 RVA: 0x00208638 File Offset: 0x00206838
		public bool Initialized { get; set; }

		// Token: 0x17002579 RID: 9593
		// (get) Token: 0x0600DA16 RID: 55830 RVA: 0x00208641 File Offset: 0x00206841
		// (set) Token: 0x0600DA17 RID: 55831 RVA: 0x00208649 File Offset: 0x00206849
		public virtual Vector3[] CachedDirections { get; set; }

		// Token: 0x1700257A RID: 9594
		// (get) Token: 0x0600DA18 RID: 55832 RVA: 0x0057FD90 File Offset: 0x0057DF90
		public float CurrentRouteTime
		{
			get
			{
				return Mathf.Max(0f, (float)(EFTDateTimeClass.UtcNow - this._depart).TotalSeconds);
			}
		}

		// Token: 0x1700257B RID: 9595
		// (get) Token: 0x0600DA19 RID: 55833 RVA: 0x00208652 File Offset: 0x00206852
		public float NormalCurvePosition
		{
			get
			{
				return this.CurrentRouteTime / this._routeDuration;
			}
		}

		// Token: 0x1700257C RID: 9596
		// (get) Token: 0x0600DA1A RID: 55834 RVA: 0x00208661 File Offset: 0x00206861
		public float Position
		{
			get
			{
				return this._currentDistance;
			}
		}

		// Token: 0x1700257D RID: 9597
		// (get) Token: 0x0600DA1B RID: 55835 RVA: 0x00208669 File Offset: 0x00206869
		public float CTime
		{
			get
			{
				return this._currentTime;
			}
		}

		// Token: 0x1700257E RID: 9598
		// (get) Token: 0x0600DA1C RID: 55836 RVA: 0x00208671 File Offset: 0x00206871
		public virtual float CurveApproxLength
		{
			get
			{
				return this._approxLength;
			}
		}

		// Token: 0x14000395 RID: 917
		// (add) Token: 0x0600DA1D RID: 55837 RVA: 0x0057FDC0 File Offset: 0x0057DFC0
		// (remove) Token: 0x0600DA1E RID: 55838 RVA: 0x0057FDF8 File Offset: 0x0057DFF8
		public event Action OnPlatformMoving;

		// Token: 0x1700257F RID: 9599
		// (get) Token: 0x0600DA1F RID: 55839 RVA: 0x00208679 File Offset: 0x00206879
		public string Description { get; } = "MovingPlatform";

		// Token: 0x17002580 RID: 9600
		// (get) Token: 0x0600DA20 RID: 55840 RVA: 0x00208681 File Offset: 0x00206881
		// (set) Token: 0x0600DA21 RID: 55841 RVA: 0x00208689 File Offset: 0x00206889
		public virtual BezierSpline Spline
		{
			get
			{
				return this._spline;
			}
			set
			{
				this._spline = value;
			}
		}

		// Token: 0x0600DA22 RID: 55842 RVA: 0x00208692 File Offset: 0x00206892
		public virtual void Init(DateTime depart)
		{
			this._depart = depart;
			this.Initialized = true;
			base.enabled = true;
			this.Transform = base.transform;
		}

		// Token: 0x0600DA23 RID: 55843 RVA: 0x002086B5 File Offset: 0x002068B5
		public virtual void CalculateLength()
		{
			this.Spline.CreateCurvesLengthCache(0.01f);
			this._approxLength = this.Spline.GetLengthFromChache();
			this._routeDuration = this.MovementCurve.GetDuration();
		}

		// Token: 0x0600DA24 RID: 55844
		public abstract void PlaceAtStartPosition();

		// Token: 0x0600DA25 RID: 55845
		public abstract void PlaceAtEndPosition();

		// Token: 0x17002581 RID: 9601
		// (get) Token: 0x0600DA26 RID: 55846 RVA: 0x002086E9 File Offset: 0x002068E9
		public Quaternion RotationAtCurrentDistance
		{
			get
			{
				return this.RotationAtDistance(this._currentDistance);
			}
		}

		// Token: 0x0600DA27 RID: 55847 RVA: 0x0057FE30 File Offset: 0x0057E030
		public Quaternion RotationAtDistance(float distance)
		{
			int num = (int)distance;
			Vector3 vector = this.CachedDirections[num];
			Vector3 b = (num + 1 >= this.CachedDirections.Length) ? vector : this.CachedDirections[num + 1];
			float t = (num > 0) ? (distance % (float)num) : distance;
			return Quaternion.LookRotation(Vector3.Lerp(vector, b, t), Vector3.up) * Quaternion.Euler(this._forwardRotation);
		}

		// Token: 0x0600DA28 RID: 55848 RVA: 0x0057FE9C File Offset: 0x0057E09C
		public void Jitter(ref Vector3 position, ref Quaternion rotation)
		{
			float num = position.x * this.JitterPeriod;
			float num2 = 0.5f;
			position += (Mathf.Max(num2, Mathf.Sin(num) + Mathf.Cos(2f * num)) - num2) * this.JitterDirection;
			rotation *= Quaternion.Euler(this.JitterAngle * Mathf.Sin(num));
		}

		// Token: 0x0600DA29 RID: 55849 RVA: 0x002086F7 File Offset: 0x002068F7
		public virtual void Move(bool force = false)
		{
			this.StorePassengers();
		}

		// Token: 0x0600DA2A RID: 55850 RVA: 0x0057FF1C File Offset: 0x0057E11C
		public void StorePassengers()
		{
			for (int i = 0; i < this.Passengers.Count; i++)
			{
				Player player = this.Passengers[i];
				this._passengerPositions.Add(this.Transform.InverseTransformPoint(player.Position));
			}
		}

		// Token: 0x0600DA2B RID: 55851 RVA: 0x0057FF68 File Offset: 0x0057E168
		public virtual void SetPositionAndRotation(Vector3 position, Quaternion rotation)
		{
			this._oldRotation = this.Transform.rotation;
			if (this.Transform.position != position || this.Transform.rotation != rotation)
			{
				Action onPlatformMoving = this.OnPlatformMoving;
				if (onPlatformMoving != null)
				{
					onPlatformMoving();
				}
			}
			this.Transform.SetPositionAndRotation(position, rotation);
			this.UpdatePassengerPositions();
		}

		// Token: 0x0600DA2C RID: 55852 RVA: 0x0057FFD0 File Offset: 0x0057E1D0
		public void UpdatePassengerPositions()
		{
			Quaternion platformRotation = this.Transform.rotation * Quaternion.Inverse(this._oldRotation);
			for (int i = 0; i < this.Passengers.Count; i++)
			{
				Player player = this.Passengers[i];
				player.MovementContext.PlatformRotation = platformRotation;
				Vector3 a = this.Transform.TransformPoint(this._passengerPositions[i]);
				player.MovementContext.PlatformMotion = a - player.Position;
			}
			this._passengerPositions.Clear();
		}

		// Token: 0x0600DA2D RID: 55853 RVA: 0x002086FF File Offset: 0x002068FF
		public virtual void Update()
		{
			this.Move(false);
		}

		// Token: 0x0600DA2E RID: 55854 RVA: 0x00208708 File Offset: 0x00206908
		public virtual void FixedUpdate()
		{
		}

		// Token: 0x0600DA2F RID: 55855 RVA: 0x00580064 File Offset: 0x0057E264
		public virtual void OnDrawGizmosSelected()
		{
			float num = 1f;
			float num2 = this.CurveApproxLength;
			if (this.Spline != null)
			{
				Gizmos.color = Color.green;
				for (int i = this.DebugViewSteps - 1; i >= 0; i--)
				{
					float num3 = this.CurveApproxLength * (float)i / (float)this.DebugViewSteps;
					Vector3 pointForHomogeneousMovement = this.Spline.GetPointForHomogeneousMovement(num2, num3, this.Precision, ref num);
					num2 = num3;
					Debug.DrawRay(pointForHomogeneousMovement, this.CachedDirections[(int)num2] * 3f, Color.green, Time.deltaTime);
					Gizmos.DrawWireCube(pointForHomogeneousMovement, Vector3.one / 5f);
				}
			}
		}

		// Token: 0x0600DA30 RID: 55856 RVA: 0x0020870A File Offset: 0x0020690A
		public void OnTriggerEnter(Collider col)
		{
			MovingPlatform.GInterface459 component = col.GetComponent<MovingPlatform.GInterface459>();
			if (component == null)
			{
				return;
			}
			component.Board(this);
		}

		// Token: 0x0600DA31 RID: 55857 RVA: 0x0020871D File Offset: 0x0020691D
		public void OnTriggerExit(Collider col)
		{
			MovingPlatform.GInterface459 component = col.GetComponent<MovingPlatform.GInterface459>();
			if (component == null)
			{
				return;
			}
			component.GetOff(this);
		}

		// Token: 0x0600DA32 RID: 55858 RVA: 0x00208730 File Offset: 0x00206930
		public virtual void OnRouteFinished()
		{
			base.enabled = false;
		}

		// Token: 0x0600DA33 RID: 55859 RVA: 0x00580110 File Offset: 0x0057E310
		public MovingPlatform()
		{
		}

		// Token: 0x17002582 RID: 9602
		// (get) Token: 0x0600DA34 RID: 55860 RVA: 0x00208739 File Offset: 0x00206939
		// (set) Token: 0x0600DA35 RID: 55861 RVA: 0x00208741 File Offset: 0x00206941
		public bool enabled
		{
			get
			{
				return base.enabled;
			}
			set
			{
				base.enabled = value;
			}
		}

		// Token: 0x0400A6E0 RID: 42720
		[SerializeField]
		[FormerlySerializedAs("Spline")]
		private BezierSpline _spline;

		// Token: 0x0400A6E1 RID: 42721
		[SerializeField]
		private float _approxLength;

		// Token: 0x0400A6E2 RID: 42722
		[SerializeField]
		protected float _routeDuration;

		// Token: 0x0400A6E3 RID: 42723
		[SerializeField]
		private int DebugViewSteps = 50;

		// Token: 0x0400A6E4 RID: 42724
		[SerializeField]
		protected Vector3 _forwardRotation;

		// Token: 0x0400A6E5 RID: 42725
		[SerializeField]
		protected float _currentDistance;

		// Token: 0x0400A6E6 RID: 42726
		[SerializeField]
		protected float _currentTime;

		// Token: 0x0400A6E7 RID: 42727
		[SerializeField]
		protected Vector3 _contactPoint;

		// Token: 0x0400A6E8 RID: 42728
		public AnimationCurve MovementCurve;

		// Token: 0x0400A6E9 RID: 42729
		public GClass1628<Player> Passengers = new GClass1628<Player>();

		// Token: 0x0400A6EA RID: 42730
		public float Precision = 0.01f;

		// Token: 0x0400A6EB RID: 42731
		[HideInInspector]
		protected Transform Transform;

		// Token: 0x0400A6EC RID: 42732
		public MovingPlatform.PreciseInterpolator LinearInterpolator;

		// Token: 0x0400A6ED RID: 42733
		public BoxCollider Area;

		// Token: 0x0400A6F2 RID: 42738
		public Vector3 JitterDirection = new Vector3(0f, 0.01f, 0f);

		// Token: 0x0400A6F3 RID: 42739
		public Vector3 JitterAngle = new Vector3(0f, 1f, 0f);

		// Token: 0x0400A6F4 RID: 42740
		public float JitterPeriod = 0.5f;

		// Token: 0x0400A6F5 RID: 42741
		private Quaternion _oldRotation;

		// Token: 0x0400A6F6 RID: 42742
		private readonly List<Vector3> _passengerPositions = new List<Vector3>(16);

		// Token: 0x0400A6F7 RID: 42743
		private DateTime _depart;

		// Token: 0x020032E8 RID: 13032
		public interface GInterface459
		{
			// Token: 0x06014650 RID: 83536
			void Board(MovingPlatform platform);

			// Token: 0x06014651 RID: 83537
			void GetOff(MovingPlatform platform);
		}

		// Token: 0x020032E9 RID: 13033
		public class GClass3596
		{
			// Token: 0x17003305 RID: 13061
			// (get) Token: 0x06014652 RID: 83538 RVA: 0x002559D9 File Offset: 0x00253BD9
			public bool HasNetPacket
			{
				get
				{
					return this.Platform.enabled && this.Platform.TravelState.Value > Locomotive.ETravelState.NotStarted;
				}
			}

			// Token: 0x06014653 RID: 83539 RVA: 0x006EB9CC File Offset: 0x006E9BCC
			public GStruct173 GetNetPacket()
			{
				return new GStruct173
				{
					Id = this.Id,
					Position = this.Platform.NormalCurvePosition
				};
			}

			// Token: 0x06014654 RID: 83540 RVA: 0x002559FD File Offset: 0x00253BFD
			public void StoreNetPacket(GStruct173 packet)
			{
				if (packet.Position <= this.Gstruct173_0.Position)
				{
					return;
				}
				this.Gstruct173_0 = packet;
				this.Bool_0 = true;
			}

			// Token: 0x06014655 RID: 83541 RVA: 0x006EBA04 File Offset: 0x006E9C04
			public void ApplyStoredPackets()
			{
				if (this.Platform.Initialized && this.Bool_0)
				{
					float target = (float)(EFTDateTimeClass.UtcNow - TimeSpan.FromSeconds((double)(this.Gstruct173_0.Position * this.Platform._routeDuration)) - this.Platform._depart).TotalSeconds;
					float num = Mathf.SmoothDamp(0f, target, ref this.Float_0, 1.5f);
					this.Platform._depart += TimeSpan.FromSeconds((double)num);
					this.Bool_0 = false;
					return;
				}
			}

			// Token: 0x0401109A RID: 69786
			public Locomotive Platform;

			// Token: 0x0401109B RID: 69787
			public byte Id;

			// Token: 0x0401109C RID: 69788
			[NonSerialized]
			public GStruct173 Gstruct173_0;

			// Token: 0x0401109D RID: 69789
			public const float SYNC_SMOOTHNESS = 1.5f;

			// Token: 0x0401109E RID: 69790
			[NonSerialized]
			public float Float_0;

			// Token: 0x0401109F RID: 69791
			[NonSerialized]
			public bool Bool_0;
		}

		// Token: 0x020032EA RID: 13034
		[Serializable]
		public class PreciseInterpolator
		{
			// Token: 0x06014657 RID: 83543 RVA: 0x006EBAA8 File Offset: 0x006E9CA8
			public Vector3 GetPosition(Vector3 initial, float distance, out float blendFactor)
			{
				blendFactor = 0f;
				if (distance < this.Distance1)
				{
					return initial;
				}
				float num = Mathf.InverseLerp(this.Distance1, this.Distance2, distance);
				Vector3 b = Vector3.Lerp(this.Point1, this.Point2, num);
				blendFactor = Mathf.Sqrt(num);
				return Vector3.Lerp(initial, b, blendFactor);
			}

			// Token: 0x06014658 RID: 83544 RVA: 0x006EBB00 File Offset: 0x006E9D00
			public Vector3 GetPosition(Vector3 initial, float distance)
			{
				if (distance < this.Distance1)
				{
					return initial;
				}
				float num = Mathf.InverseLerp(this.Distance1, this.Distance2, distance);
				Vector3 b = Vector3.Lerp(this.Point1, this.Point2, num);
				return Vector3.Lerp(initial, b, Mathf.Sqrt(num));
			}

			// Token: 0x040110A0 RID: 69792
			public float Distance1;

			// Token: 0x040110A1 RID: 69793
			public float Distance2;

			// Token: 0x040110A2 RID: 69794
			public Vector3 Point1;

			// Token: 0x040110A3 RID: 69795
			public Vector3 Point2;
		}
	}
}
