using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DBE RID: 3518
	[Serializable]
	public class Grounding
	{
		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06006C2A RID: 27690 RVA: 0x001C035C File Offset: 0x001BE55C
		// (set) Token: 0x06006C2B RID: 27691 RVA: 0x001C0364 File Offset: 0x001BE564
		public Grounding.Leg[] legs { get; set; }

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06006C2C RID: 27692 RVA: 0x001C036D File Offset: 0x001BE56D
		// (set) Token: 0x06006C2D RID: 27693 RVA: 0x001C0375 File Offset: 0x001BE575
		public Grounding.Pelvis pelvis { get; set; }

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06006C2E RID: 27694 RVA: 0x001C037E File Offset: 0x001BE57E
		// (set) Token: 0x06006C2F RID: 27695 RVA: 0x001C0386 File Offset: 0x001BE586
		public bool isGrounded { get; set; }

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06006C30 RID: 27696 RVA: 0x001C038F File Offset: 0x001BE58F
		// (set) Token: 0x06006C31 RID: 27697 RVA: 0x001C0397 File Offset: 0x001BE597
		public Transform root { get; set; }

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06006C32 RID: 27698 RVA: 0x001C03A0 File Offset: 0x001BE5A0
		// (set) Token: 0x06006C33 RID: 27699 RVA: 0x001C03A8 File Offset: 0x001BE5A8
		public RaycastHit rootHit { get; set; }

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06006C34 RID: 27700 RVA: 0x00435A54 File Offset: 0x00433C54
		public bool rootGrounded
		{
			get
			{
				return this.rootHit.distance < this.maxStep * 2f;
			}
		}

		// Token: 0x06006C35 RID: 27701 RVA: 0x00435A80 File Offset: 0x00433C80
		public RaycastHit GetRootHit(float maxDistanceMlp = 10f)
		{
			RaycastHit result = default(RaycastHit);
			Vector3 up = this.up;
			Vector3 a = Vector3.zero;
			foreach (Grounding.Leg leg in this.legs)
			{
				a += leg.transform.position;
			}
			a /= (float)this.legs.Length;
			result.point = a - up * this.maxStep * 10f;
			float num = maxDistanceMlp + 1f;
			result.distance = this.maxStep * num;
			if (this.maxStep <= 0f)
			{
				return result;
			}
			if (this.quality != Grounding.Quality.Best)
			{
				Physics.Raycast(a + up * this.maxStep, -up, out result, this.maxStep * num, this.layers);
			}
			else
			{
				Physics.SphereCast(a + up * this.maxStep, this.rootSphereCastRadius, -this.up, out result, this.maxStep * num, this.layers);
			}
			return result;
		}

		// Token: 0x06006C36 RID: 27702 RVA: 0x00435BB0 File Offset: 0x00433DB0
		public bool IsValid(ref string errorMessage)
		{
			if (this.root == null)
			{
				errorMessage = "Root transform is null. Can't initiate Grounding.";
				return false;
			}
			if (this.legs == null)
			{
				errorMessage = "Grounding legs is null. Can't initiate Grounding.";
				return false;
			}
			if (this.pelvis == null)
			{
				errorMessage = "Grounding pelvis is null. Can't initiate Grounding.";
				return false;
			}
			if (this.legs.Length == 0)
			{
				errorMessage = "Grounding has 0 legs. Can't initiate Grounding.";
				return false;
			}
			return true;
		}

		// Token: 0x06006C37 RID: 27703 RVA: 0x00435C0C File Offset: 0x00433E0C
		public void Initiate(Transform root, Transform[] feet)
		{
			this.root = root;
			this.Initiated = false;
			this.rootHit = default(RaycastHit);
			if (this.legs == null)
			{
				this.legs = new Grounding.Leg[feet.Length];
			}
			if (this.legs.Length != feet.Length)
			{
				this.legs = new Grounding.Leg[feet.Length];
			}
			for (int i = 0; i < feet.Length; i++)
			{
				if (this.legs[i] == null)
				{
					this.legs[i] = new Grounding.Leg();
				}
			}
			if (this.pelvis == null)
			{
				this.pelvis = new Grounding.Pelvis();
			}
			string empty = string.Empty;
			if (!this.IsValid(ref empty))
			{
				GClass1465.Log(empty, root, false);
				return;
			}
			if (Application.isPlaying)
			{
				for (int j = 0; j < feet.Length; j++)
				{
					this.legs[j].Initiate(this, feet[j]);
				}
				this.pelvis.Initiate(this);
				this.Initiated = true;
			}
		}

		// Token: 0x06006C38 RID: 27704 RVA: 0x00435CF4 File Offset: 0x00433EF4
		public void Update()
		{
			if (!this.Initiated)
			{
				return;
			}
			if (this.layers == 0)
			{
				this.LogWarning("Grounding layers are set to nothing. Please add a ground layer.");
			}
			this.maxStep = Mathf.Clamp(this.maxStep, 0f, this.maxStep);
			this.footRadius = Mathf.Clamp(this.footRadius, 0.0001f, this.maxStep);
			this.pelvisDamper = Mathf.Clamp(this.pelvisDamper, 0f, 1f);
			this.rootSphereCastRadius = Mathf.Clamp(this.rootSphereCastRadius, 0.0001f, this.rootSphereCastRadius);
			this.maxFootRotationAngle = Mathf.Clamp(this.maxFootRotationAngle, 0f, 90f);
			this.prediction = Mathf.Clamp(this.prediction, 0f, this.prediction);
			this.footSpeed = Mathf.Clamp(this.footSpeed, 0f, this.footSpeed);
			this.rootHit = this.GetRootHit(10f);
			float num = float.NegativeInfinity;
			float num2 = float.PositiveInfinity;
			this.isGrounded = false;
			foreach (Grounding.Leg leg in this.legs)
			{
				leg.Process();
				if (leg.IKOffset > num)
				{
					num = leg.IKOffset;
				}
				if (leg.IKOffset < num2)
				{
					num2 = leg.IKOffset;
				}
				if (leg.isGrounded)
				{
					this.isGrounded = true;
				}
			}
			this.pelvis.Process(-num * this.lowerPelvisWeight, -num2 * this.liftPelvisWeight, this.isGrounded);
		}

		// Token: 0x06006C39 RID: 27705 RVA: 0x00435E80 File Offset: 0x00434080
		public Vector3 GetLegsPlaneNormal()
		{
			if (!this.Initiated)
			{
				return Vector3.up;
			}
			Vector3 up = this.up;
			Vector3 vector = up;
			for (int i = 0; i < this.legs.Length; i++)
			{
				Vector3 vector2 = this.legs[i].IKPosition - this.root.position;
				Vector3 vector3 = up;
				Vector3 fromDirection = vector2;
				Vector3.OrthoNormalize(ref vector3, ref fromDirection);
				vector = Quaternion.FromToRotation(fromDirection, vector2) * vector;
			}
			return vector;
		}

		// Token: 0x06006C3A RID: 27706 RVA: 0x00435EF4 File Offset: 0x004340F4
		public void Reset()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			this.pelvis.Reset();
			Grounding.Leg[] legs = this.legs;
			for (int i = 0; i < legs.Length; i++)
			{
				legs[i].Reset();
			}
		}

		// Token: 0x06006C3B RID: 27707 RVA: 0x001C03B1 File Offset: 0x001BE5B1
		public void LogWarning(string message)
		{
			GClass1465.Log(message, this.root, false);
		}

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06006C3C RID: 27708 RVA: 0x001C03C0 File Offset: 0x001BE5C0
		public Vector3 up
		{
			get
			{
				if (!this.Boolean_0)
				{
					return Vector3.up;
				}
				return this.root.up;
			}
		}

		// Token: 0x06006C3D RID: 27709 RVA: 0x001C03DB File Offset: 0x001BE5DB
		public float GetVerticalOffset(Vector3 p1, Vector3 p2)
		{
			if (this.Boolean_0)
			{
				return (Quaternion.Inverse(this.root.rotation) * (p1 - p2)).y;
			}
			return p1.y - p2.y;
		}

		// Token: 0x06006C3E RID: 27710 RVA: 0x00435F34 File Offset: 0x00434134
		public Vector3 Flatten(Vector3 v)
		{
			if (this.Boolean_0)
			{
				Vector3 onNormal = v;
				Vector3 up = this.root.up;
				Vector3.OrthoNormalize(ref up, ref onNormal);
				return Vector3.Project(v, onNormal);
			}
			v.y = 0f;
			return v;
		}

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06006C3F RID: 27711 RVA: 0x001C0414 File Offset: 0x001BE614
		public bool Boolean_0
		{
			get
			{
				return this.rotateSolver && !(this.root.up == Vector3.up);
			}
		}

		// Token: 0x04005EEB RID: 24299
		[Tooltip("Layers to ground the character to. Make sure to exclude the layer of the character controller.")]
		public LayerMask layers;

		// Token: 0x04005EEC RID: 24300
		[Tooltip("Max step height. Maximum vertical distance of Grounding from the root of the character.")]
		public float maxStep = 0.5f;

		// Token: 0x04005EED RID: 24301
		[Tooltip("The height offset of the root.")]
		public float heightOffset;

		// Token: 0x04005EEE RID: 24302
		[Tooltip("The speed of moving the feet up/down.")]
		public float footSpeed = 2.5f;

		// Token: 0x04005EEF RID: 24303
		[Tooltip("CapsuleCast radius. Should match approximately with the size of the feet.")]
		public float footRadius = 0.15f;

		// Token: 0x04005EF0 RID: 24304
		[Tooltip("Amount of velocity based prediction of the foot positions.")]
		public float prediction = 0.05f;

		// Token: 0x04005EF1 RID: 24305
		[Tooltip("Weight of rotating the feet to the ground normal offset.")]
		[Range(0f, 1f)]
		public float footRotationWeight = 1f;

		// Token: 0x04005EF2 RID: 24306
		[Tooltip("Speed of slerping the feet to their grounded rotations.")]
		public float footRotationSpeed = 7f;

		// Token: 0x04005EF3 RID: 24307
		[Tooltip("Max Foot Rotation Angle. Max angular offset from the foot's rotation.")]
		[Range(0f, 90f)]
		public float maxFootRotationAngle = 45f;

		// Token: 0x04005EF4 RID: 24308
		[Tooltip("If true, solver will rotate with the character root so the character can be grounded for example to spherical planets. For performance reasons leave this off unless needed.")]
		public bool rotateSolver;

		// Token: 0x04005EF5 RID: 24309
		[Tooltip("The speed of moving the character up/down.")]
		public float pelvisSpeed = 5f;

		// Token: 0x04005EF6 RID: 24310
		[Tooltip("Used for smoothing out vertical pelvis movement (range 0 - 1).")]
		[Range(0f, 1f)]
		public float pelvisDamper;

		// Token: 0x04005EF7 RID: 24311
		[Tooltip("The weight of lowering the pelvis to the lowest foot.")]
		public float lowerPelvisWeight = 1f;

		// Token: 0x04005EF8 RID: 24312
		[Tooltip("The weight of lifting the pelvis to the highest foot. This is useful when you don't want the feet to go too high relative to the body when crouching.")]
		public float liftPelvisWeight;

		// Token: 0x04005EF9 RID: 24313
		[Tooltip("The radius of the spherecast from the root that determines whether the character root is grounded.")]
		public float rootSphereCastRadius = 0.1f;

		// Token: 0x04005EFA RID: 24314
		[Tooltip("The raycasting quality. Fastest is a single raycast per foot, Simple is three raycasts, Best is one raycast and a capsule cast per foot.")]
		public Grounding.Quality quality = Grounding.Quality.Best;

		// Token: 0x04005F00 RID: 24320
		[NonSerialized]
		public bool Initiated;

		// Token: 0x020027A4 RID: 10148
		[Serializable]
		public enum Quality
		{
			// Token: 0x0400E5EA RID: 58858
			Fastest,
			// Token: 0x0400E5EB RID: 58859
			Simple,
			// Token: 0x0400E5EC RID: 58860
			Best
		}

		// Token: 0x020027A5 RID: 10149
		public class Leg
		{
			// Token: 0x17002E88 RID: 11912
			// (get) Token: 0x06011D06 RID: 72966 RVA: 0x0023977D File Offset: 0x0023797D
			// (set) Token: 0x06011D07 RID: 72967 RVA: 0x00239785 File Offset: 0x00237985
			public bool isGrounded { get; set; }

			// Token: 0x17002E89 RID: 11913
			// (get) Token: 0x06011D08 RID: 72968 RVA: 0x0023978E File Offset: 0x0023798E
			// (set) Token: 0x06011D09 RID: 72969 RVA: 0x00239796 File Offset: 0x00237996
			public Vector3 IKPosition { get; set; }

			// Token: 0x17002E8A RID: 11914
			// (get) Token: 0x06011D0A RID: 72970 RVA: 0x0023979F File Offset: 0x0023799F
			// (set) Token: 0x06011D0B RID: 72971 RVA: 0x002397A7 File Offset: 0x002379A7
			public Quaternion rotationOffset { get; set; }

			// Token: 0x17002E8B RID: 11915
			// (get) Token: 0x06011D0C RID: 72972 RVA: 0x002397B0 File Offset: 0x002379B0
			// (set) Token: 0x06011D0D RID: 72973 RVA: 0x002397B8 File Offset: 0x002379B8
			public bool initiated { get; set; }

			// Token: 0x17002E8C RID: 11916
			// (get) Token: 0x06011D0E RID: 72974 RVA: 0x002397C1 File Offset: 0x002379C1
			// (set) Token: 0x06011D0F RID: 72975 RVA: 0x002397C9 File Offset: 0x002379C9
			public float heightFromGround { get; set; }

			// Token: 0x17002E8D RID: 11917
			// (get) Token: 0x06011D10 RID: 72976 RVA: 0x002397D2 File Offset: 0x002379D2
			// (set) Token: 0x06011D11 RID: 72977 RVA: 0x002397DA File Offset: 0x002379DA
			public Vector3 velocity { get; set; }

			// Token: 0x17002E8E RID: 11918
			// (get) Token: 0x06011D12 RID: 72978 RVA: 0x002397E3 File Offset: 0x002379E3
			// (set) Token: 0x06011D13 RID: 72979 RVA: 0x002397EB File Offset: 0x002379EB
			public Transform transform { get; set; }

			// Token: 0x17002E8F RID: 11919
			// (get) Token: 0x06011D14 RID: 72980 RVA: 0x002397F4 File Offset: 0x002379F4
			// (set) Token: 0x06011D15 RID: 72981 RVA: 0x002397FC File Offset: 0x002379FC
			public float IKOffset { get; set; }

			// Token: 0x06011D16 RID: 72982 RVA: 0x00239805 File Offset: 0x00237A05
			public void Initiate(Grounding grounding, Transform transform)
			{
				this.initiated = false;
				this.Grounding = grounding;
				this.transform = transform;
				this.up = Vector3.up;
				this.IKPosition = transform.position;
				this.initiated = true;
				this.OnEnable();
			}

			// Token: 0x06011D17 RID: 72983 RVA: 0x00239840 File Offset: 0x00237A40
			public void OnEnable()
			{
				if (!this.initiated)
				{
					return;
				}
				this.LastPosition = this.transform.position;
				this.LastTime = Time.deltaTime;
			}

			// Token: 0x06011D18 RID: 72984 RVA: 0x00673F3C File Offset: 0x0067213C
			public void Reset()
			{
				this.LastPosition = this.transform.position;
				this.LastTime = Time.deltaTime;
				this.IKOffset = 0f;
				this.IKPosition = this.transform.position;
				this.rotationOffset = Quaternion.identity;
			}

			// Token: 0x06011D19 RID: 72985 RVA: 0x00673F8C File Offset: 0x0067218C
			public void Process()
			{
				if (!this.initiated)
				{
					return;
				}
				if (this.Grounding.maxStep <= 0f)
				{
					return;
				}
				this.DeltaTime = Time.time - this.LastTime;
				this.LastTime = Time.time;
				if (this.DeltaTime == 0f)
				{
					return;
				}
				this.up = this.Grounding.up;
				this.heightFromGround = float.PositiveInfinity;
				this.velocity = (this.transform.position - this.LastPosition) / this.DeltaTime;
				this.velocity = this.Grounding.Flatten(this.velocity);
				this.LastPosition = this.transform.position;
				Vector3 vector = this.velocity * this.Grounding.prediction;
				if (this.Grounding.footRadius <= 0f)
				{
					this.Grounding.quality = Grounding.Quality.Fastest;
				}
				switch (this.Grounding.quality)
				{
				case Grounding.Quality.Fastest:
				{
					RaycastHit raycastHit = this.method_1(vector);
					this.method_3(raycastHit.normal, raycastHit.point);
					break;
				}
				case Grounding.Quality.Simple:
				{
					this.HeelHit = this.method_1(Vector3.zero);
					RaycastHit raycastHit2 = this.method_1(this.Grounding.root.forward * this.Grounding.footRadius + vector);
					RaycastHit raycastHit3 = this.method_1(this.Grounding.root.right * this.Grounding.footRadius * 0.5f);
					Vector3 vector2 = Vector3.Cross(raycastHit2.point - this.HeelHit.point, raycastHit3.point - this.HeelHit.point).normalized;
					if (Vector3.Dot(vector2, this.up) < 0f)
					{
						vector2 = -vector2;
					}
					this.method_4(vector2, this.HeelHit.point, this.HeelHit.point);
					break;
				}
				case Grounding.Quality.Best:
				{
					this.HeelHit = this.method_1(Vector3.zero);
					RaycastHit raycastHit4 = this.method_0(vector);
					this.method_4(raycastHit4.normal, raycastHit4.point, this.HeelHit.point);
					break;
				}
				}
				this.isGrounded = (this.heightFromGround < this.Grounding.maxStep);
				float num = this.stepHeightFromGround;
				if (!this.Grounding.rootGrounded)
				{
					num = 0f;
				}
				this.IKOffset = GClass1462.LerpValue(this.IKOffset, num, this.Grounding.footSpeed, this.Grounding.footSpeed);
				this.IKOffset = Mathf.Lerp(this.IKOffset, num, this.DeltaTime * this.Grounding.footSpeed);
				float verticalOffset = this.Grounding.GetVerticalOffset(this.transform.position, this.Grounding.root.position);
				float num2 = Mathf.Clamp(this.Grounding.maxStep - verticalOffset, 0f, this.Grounding.maxStep);
				this.IKOffset = Mathf.Clamp(this.IKOffset, -num2, this.IKOffset);
				this.method_6();
				this.IKPosition = this.transform.position - this.up * this.IKOffset;
				float footRotationWeight = this.Grounding.footRotationWeight;
				this.rotationOffset = ((footRotationWeight >= 1f) ? this.r : Quaternion.Slerp(Quaternion.identity, this.r, footRotationWeight));
			}

			// Token: 0x17002E90 RID: 11920
			// (get) Token: 0x06011D1A RID: 72986 RVA: 0x00239867 File Offset: 0x00237A67
			public float stepHeightFromGround
			{
				get
				{
					return Mathf.Clamp(this.heightFromGround, -this.Grounding.maxStep, this.Grounding.maxStep);
				}
			}

			// Token: 0x06011D1B RID: 72987 RVA: 0x00674334 File Offset: 0x00672534
			public RaycastHit method_0(Vector3 offsetFromHeel)
			{
				RaycastHit result = default(RaycastHit);
				Vector3 a = this.transform.position + this.Grounding.root.forward * this.Grounding.footRadius;
				result.point = a - this.up * this.Grounding.maxStep * 2f;
				result.normal = this.up;
				Vector3 vector = a + this.Grounding.maxStep * this.up;
				Vector3 point = vector + offsetFromHeel;
				Physics.CapsuleCast(vector, point, this.Grounding.footRadius, -this.up, out result, this.Grounding.maxStep * 3f, this.Grounding.layers);
				return result;
			}

			// Token: 0x06011D1C RID: 72988 RVA: 0x0067441C File Offset: 0x0067261C
			public RaycastHit method_1(Vector3 offsetFromHeel)
			{
				RaycastHit result = default(RaycastHit);
				Vector3 a = this.transform.position + offsetFromHeel;
				result.point = a - this.up * this.Grounding.maxStep * 2f;
				result.normal = this.up;
				if (this.Grounding.maxStep <= 0f)
				{
					return result;
				}
				Physics.Raycast(a + this.Grounding.maxStep * this.up, -this.up, out result, this.Grounding.maxStep * 3f, this.Grounding.layers);
				return result;
			}

			// Token: 0x06011D1D RID: 72989 RVA: 0x0023988B File Offset: 0x00237A8B
			public Vector3 method_2(Vector3 normal)
			{
				if (this.Grounding.quality == Grounding.Quality.Best)
				{
					return normal;
				}
				return Vector3.RotateTowards(this.up, normal, this.Grounding.maxFootRotationAngle * 0.017453292f, this.DeltaTime);
			}

			// Token: 0x06011D1E RID: 72990 RVA: 0x002398C0 File Offset: 0x00237AC0
			public void method_3(Vector3 normal, Vector3 point)
			{
				this.ToHitNormal = Quaternion.FromToRotation(this.up, this.method_2(normal));
				this.heightFromGround = this.method_5(point);
			}

			// Token: 0x06011D1F RID: 72991 RVA: 0x006744E4 File Offset: 0x006726E4
			public void method_4(Vector3 planeNormal, Vector3 planePoint, Vector3 heelHitPoint)
			{
				planeNormal = this.method_2(planeNormal);
				this.ToHitNormal = Quaternion.FromToRotation(this.up, planeNormal);
				Vector3 hitPoint = GClass1464.LineToPlane(this.transform.position + this.up * this.Grounding.maxStep, -this.up, planeNormal, planePoint);
				this.heightFromGround = this.method_5(hitPoint);
				float max = this.method_5(heelHitPoint);
				this.heightFromGround = Mathf.Clamp(this.heightFromGround, float.NegativeInfinity, max);
			}

			// Token: 0x06011D20 RID: 72992 RVA: 0x002398E7 File Offset: 0x00237AE7
			public float method_5(Vector3 hitPoint)
			{
				return this.Grounding.GetVerticalOffset(this.transform.position, hitPoint) - this.Single_0;
			}

			// Token: 0x06011D21 RID: 72993 RVA: 0x00674574 File Offset: 0x00672774
			public void method_6()
			{
				Quaternion b = this.method_7();
				this.r = Quaternion.Slerp(this.r, b, this.DeltaTime * this.Grounding.footRotationSpeed);
			}

			// Token: 0x06011D22 RID: 72994 RVA: 0x006745AC File Offset: 0x006727AC
			public Quaternion method_7()
			{
				if (this.Grounding.maxFootRotationAngle <= 0f)
				{
					return Quaternion.identity;
				}
				if (this.Grounding.maxFootRotationAngle >= 180f)
				{
					return this.ToHitNormal;
				}
				return Quaternion.RotateTowards(Quaternion.identity, this.ToHitNormal, this.Grounding.maxFootRotationAngle);
			}

			// Token: 0x17002E91 RID: 11921
			// (get) Token: 0x06011D23 RID: 72995 RVA: 0x00674608 File Offset: 0x00672808
			public float Single_0
			{
				get
				{
					return this.Grounding.GetVerticalOffset(this.transform.position, this.Grounding.root.position - this.up * this.Grounding.heightOffset);
				}
			}

			// Token: 0x0400E5F5 RID: 58869
			[NonSerialized]
			public Grounding Grounding;

			// Token: 0x0400E5F6 RID: 58870
			[NonSerialized]
			public float LastTime;

			// Token: 0x0400E5F7 RID: 58871
			[NonSerialized]
			public float DeltaTime;

			// Token: 0x0400E5F8 RID: 58872
			[NonSerialized]
			public Vector3 LastPosition;

			// Token: 0x0400E5F9 RID: 58873
			[NonSerialized]
			public Quaternion ToHitNormal;

			// Token: 0x0400E5FA RID: 58874
			[NonSerialized]
			public Quaternion r;

			// Token: 0x0400E5FB RID: 58875
			[NonSerialized]
			public RaycastHit HeelHit;

			// Token: 0x0400E5FC RID: 58876
			[NonSerialized]
			public Vector3 up = Vector3.up;
		}

		// Token: 0x020027A6 RID: 10150
		public class Pelvis
		{
			// Token: 0x17002E92 RID: 11922
			// (get) Token: 0x06011D25 RID: 72997 RVA: 0x0023991A File Offset: 0x00237B1A
			// (set) Token: 0x06011D26 RID: 72998 RVA: 0x00239922 File Offset: 0x00237B22
			public Vector3 IKOffset { get; set; }

			// Token: 0x17002E93 RID: 11923
			// (get) Token: 0x06011D27 RID: 72999 RVA: 0x0023992B File Offset: 0x00237B2B
			// (set) Token: 0x06011D28 RID: 73000 RVA: 0x00239933 File Offset: 0x00237B33
			public float heightOffset { get; set; }

			// Token: 0x06011D29 RID: 73001 RVA: 0x0023993C File Offset: 0x00237B3C
			public void Initiate(Grounding grounding)
			{
				this.Grounding = grounding;
				this.Initiated = true;
				this.OnEnable();
			}

			// Token: 0x06011D2A RID: 73002 RVA: 0x00239952 File Offset: 0x00237B52
			public void Reset()
			{
				this.LastRootPosition = this.Grounding.root.transform.position;
				this.LastTime = Time.deltaTime;
				this.IKOffset = Vector3.zero;
				this.heightOffset = 0f;
			}

			// Token: 0x06011D2B RID: 73003 RVA: 0x00239990 File Offset: 0x00237B90
			public void OnEnable()
			{
				if (!this.Initiated)
				{
					return;
				}
				this.LastRootPosition = this.Grounding.root.transform.position;
				this.LastTime = Time.time;
			}

			// Token: 0x06011D2C RID: 73004 RVA: 0x00674658 File Offset: 0x00672858
			public void Process(float lowestOffset, float highestOffset, bool isGrounded)
			{
				if (!this.Initiated)
				{
					return;
				}
				float num = Time.time - this.LastTime;
				this.LastTime = Time.time;
				if (num <= 0f)
				{
					return;
				}
				float b = lowestOffset + highestOffset;
				if (!this.Grounding.rootGrounded)
				{
					b = 0f;
				}
				this.heightOffset = Mathf.Lerp(this.heightOffset, b, num * this.Grounding.pelvisSpeed);
				Vector3 p = this.Grounding.root.position - this.LastRootPosition;
				this.LastRootPosition = this.Grounding.root.position;
				this.DamperF = GClass1462.LerpValue(this.DamperF, isGrounded ? 1f : 0f, 1f, 10f);
				this.heightOffset -= this.Grounding.GetVerticalOffset(p, Vector3.zero) * this.Grounding.pelvisDamper * this.DamperF;
				this.IKOffset = this.Grounding.up * this.heightOffset;
			}

			// Token: 0x0400E5FF RID: 58879
			[NonSerialized]
			public Grounding Grounding;

			// Token: 0x0400E600 RID: 58880
			[NonSerialized]
			public Vector3 LastRootPosition;

			// Token: 0x0400E601 RID: 58881
			[NonSerialized]
			public float DamperF;

			// Token: 0x0400E602 RID: 58882
			[NonSerialized]
			public bool Initiated;

			// Token: 0x0400E603 RID: 58883
			[NonSerialized]
			public float LastTime;
		}
	}
}
