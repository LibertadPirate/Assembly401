using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT.Ballistics;
using EFT.NetworkPackets;
using Systems.Effects;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Interactive
{
	// Token: 0x02001CA4 RID: 7332
	[GAttribute8(22001)]
	[ExecuteInEditMode]
	public class WindowBreaker : MonoBehaviour, GInterface468, WindowBreakerManager.GInterface469
	{
		// Token: 0x170026A6 RID: 9894
		// (get) Token: 0x0600E016 RID: 57366 RVA: 0x0020D2A4 File Offset: 0x0020B4A4
		// (set) Token: 0x0600E017 RID: 57367 RVA: 0x0020D2AC File Offset: 0x0020B4AC
		public Vector3? FirstHitPosition { get; set; }

		// Token: 0x170026A7 RID: 9895
		// (get) Token: 0x0600E018 RID: 57368 RVA: 0x00594C38 File Offset: 0x00592E38
		public bool IsDamaged
		{
			get
			{
				return this.FirstHitPosition != null;
			}
		}

		// Token: 0x170026A8 RID: 9896
		// (get) Token: 0x0600E019 RID: 57369 RVA: 0x0020D2B5 File Offset: 0x0020B4B5
		public int NetId
		{
			get
			{
				if (string.IsNullOrWhiteSpace(this.Id))
				{
					return 0;
				}
				return this.Id.GetHashCode();
			}
		}

		// Token: 0x170026A9 RID: 9897
		// (get) Token: 0x0600E01A RID: 57370 RVA: 0x0020D2D1 File Offset: 0x0020B4D1
		public bool AvailableToSync
		{
			get
			{
				return this.NetId != 0;
			}
		}

		// Token: 0x170026AA RID: 9898
		// (get) Token: 0x0600E01B RID: 57371 RVA: 0x0020D2DC File Offset: 0x0020B4DC
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x170026AB RID: 9899
		// (get) Token: 0x0600E01C RID: 57372 RVA: 0x0020D2E4 File Offset: 0x0020B4E4
		public string TypeKey
		{
			get
			{
				return "window";
			}
		}

		// Token: 0x170026AC RID: 9900
		// (get) Token: 0x0600E01D RID: 57373 RVA: 0x0020D2EB File Offset: 0x0020B4EB
		// (set) Token: 0x0600E01E RID: 57374 RVA: 0x0020D2F3 File Offset: 0x0020B4F3
		public string IdEditable
		{
			get
			{
				return this.Id;
			}
			set
			{
				this.Id = value;
			}
		}

		// Token: 0x170026AD RID: 9901
		// (get) Token: 0x0600E01F RID: 57375 RVA: 0x0020D2FC File Offset: 0x0020B4FC
		public int Int32_0
		{
			get
			{
				return Math.Abs(this.NetId);
			}
		}

		// Token: 0x0600E020 RID: 57376 RVA: 0x0020D309 File Offset: 0x0020B509
		public void OnValidate()
		{
			GClass3713.ValidateOnDuplicateOrPaste<WindowBreaker>(this);
		}

		// Token: 0x0600E021 RID: 57377 RVA: 0x00594C54 File Offset: 0x00592E54
		public void Awake()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			this.int_0 = this.Int32_0;
			this.method_3();
			this.method_6();
			this.FirstHitPosition = null;
			if (this.BrakeByDefault)
			{
				this.FirstHitPosition = new Vector3?(Vector3.zero);
				this.method_8();
				return;
			}
			if (this.GlassBallisticCollider != null)
			{
				this.GlassBallisticCollider.HitType = EHitType.Window;
				this.GlassBallisticCollider.NetId = this.NetId;
				this.GlassBallisticCollider.OnHitAction += this.method_0;
			}
			else
			{
				Debug.LogError("No GlassBallisticCollider for WindowBreaker, really?", this);
			}
			if (this.AvailableToSync && Singleton<GameWorld>.Instantiated)
			{
				Singleton<GameWorld>.Instance.RegisterWindow(this);
			}
		}

		// Token: 0x0600E022 RID: 57378 RVA: 0x0020D311 File Offset: 0x0020B511
		public void method_0(DamageInfoStruct hitInfo)
		{
			this.MakeHit(hitInfo, false);
		}

		// Token: 0x0600E023 RID: 57379 RVA: 0x0020D31C File Offset: 0x0020B51C
		public void MakeHit(in DamageInfoStruct hitInfo, bool instantFall = false)
		{
			if (this.IsDamaged)
			{
				return;
			}
			this.FirstHitPosition = new Vector3?(hitInfo.HitPoint);
			this.method_15(hitInfo, instantFall);
			this.method_2();
		}

		// Token: 0x0600E024 RID: 57380 RVA: 0x00594D18 File Offset: 0x00592F18
		public void TryToBlowUp(IExplosiveItem grenadeItem, in Vector3 grenadePosition)
		{
			Vector3 vector = grenadePosition - base.transform.position;
			float magnitude = vector.magnitude;
			if (!this.method_1(grenadeItem, magnitude))
			{
				return;
			}
			if (!this.IsDamaged)
			{
				this.FirstHitPosition = new Vector3?(grenadePosition);
			}
			int piecesToDestroy = (int)Mathf.Lerp(1f, 10f, (grenadeItem.MaxExplosionDistance - magnitude) / grenadeItem.MaxExplosionDistance);
			Vector3 vector2 = vector.normalized * (grenadeItem.MaxExplosionDistance - magnitude);
			this.method_18(vector2, piecesToDestroy);
			this.method_2();
		}

		// Token: 0x0600E025 RID: 57381 RVA: 0x00594DAC File Offset: 0x00592FAC
		public bool method_1(IExplosiveItem item, float distance)
		{
			if (distance <= item.MinExplosionDistance * 1.5f)
			{
				return true;
			}
			if (distance > item.MaxExplosionDistance * 1.5f)
			{
				return false;
			}
			float num = 1f - (distance - item.MinExplosionDistance) / (item.MaxExplosionDistance - item.MinExplosionDistance);
			return num > 0f && GClass2608.Float(this.int_0) <= num;
		}

		// Token: 0x0600E026 RID: 57382 RVA: 0x0020D346 File Offset: 0x0020B546
		public void method_2()
		{
			if (this.GlassBallisticCollider != null)
			{
				this.GlassBallisticCollider.UnsubscribeHitAction();
			}
		}

		// Token: 0x0600E027 RID: 57383 RVA: 0x00594E14 File Offset: 0x00593014
		public void method_3()
		{
			if (this.GlassBallisticCollider == null)
			{
				this.GlassBallisticCollider = base.GetComponent<BallisticCollider>();
				if (this.GlassBallisticCollider == null)
				{
					Debug.LogError("Can't get BallisticCollider", this);
				}
			}
			if (this.Renderer == null)
			{
				this.Renderer = base.GetComponent<Renderer>();
				if (this.Renderer == null)
				{
					Debug.LogError("Can't get Renderer", this);
				}
			}
			if (this.Material == null)
			{
				if (this.Renderer != null)
				{
					this.Material = this.Renderer.sharedMaterial;
					return;
				}
				Debug.LogError("Can't get Material", this);
			}
		}

		// Token: 0x0600E028 RID: 57384 RVA: 0x00594EC0 File Offset: 0x005930C0
		public void method_4()
		{
			if (this.Renderer == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"WindowBreaker error: No Renderer set on ",
					base.name,
					" in scene \"",
					base.gameObject.scene.name,
					"\""
				}), this);
				return;
			}
			if (this.Renderer.GetComponent<MeshFilter>() == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"WindowBreaker error: No MeshFilter found on ",
					base.name,
					" in scene \"",
					base.gameObject.scene.name,
					"\""
				}), this);
				return;
			}
			if (this.Renderer.GetComponent<MeshFilter>().sharedMesh == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"WindowBreaker error: No mesh found on ",
					base.name,
					" in scene \"",
					base.gameObject.scene.name,
					"\""
				}), this);
				return;
			}
		}

		// Token: 0x0600E029 RID: 57385 RVA: 0x00594FE4 File Offset: 0x005931E4
		public void method_5()
		{
			MeshFilter component = this.Renderer.GetComponent<MeshFilter>();
			Vector3[] vertices = component.sharedMesh.vertices;
			Vector2[] uv = component.sharedMesh.uv;
			if (vertices.Length == 0)
			{
				Debug.LogError("Shared mesh vertices size on (" + base.gameObject.name + ") is 0.");
				return;
			}
			Bounds bounds = new Bounds(vertices[0], Vector3.zero);
			foreach (Vector3 point in vertices)
			{
				bounds.Encapsulate(point);
			}
			WindowBreakingConfig.DetectPlane(bounds.size, out this.AxisX, out this.AxisY, out this.AxisZ);
			float num = (bounds.min[this.AxisZ] + bounds.max[this.AxisZ]) * 0.5f;
			float num2 = (bounds.max[this.AxisZ] - num) * this.ThicknessMultyplier;
			num2 = Mathf.Max(num2, this.MinThickness);
			this.ZSurfs = new Vector2(num - num2, num + num2);
			float num3 = vertices[0][this.AxisX] + vertices[0][this.AxisY];
			int num4 = 0;
			float num5 = num3;
			int num6 = 0;
			float num7 = vertices[0][this.AxisX] - vertices[0][this.AxisY];
			int num8 = 0;
			for (int j = 0; j < vertices.Length; j++)
			{
				Vector3 vector = vertices[j];
				if (vector[this.AxisZ] <= num)
				{
					float num9 = vector[this.AxisX] + vector[this.AxisY];
					float num10 = vector[this.AxisX] - vector[this.AxisY];
					if (num9 > num5)
					{
						num6 = j;
						num5 = num9;
					}
					if (num9 < num3)
					{
						num4 = j;
						num3 = num9;
					}
					if (num10 > num7)
					{
						num8 = j;
						num7 = num10;
					}
				}
			}
			Vector2 vector2 = new Vector2(vertices[num4][this.AxisX], vertices[num4][this.AxisY]);
			Vector2 vector3 = new Vector2(vertices[num6][this.AxisX], vertices[num6][this.AxisY]);
			Vector2 v = new Vector2(vertices[num8][this.AxisX], vertices[num8][this.AxisY]);
			Vector2 vector4 = uv[num4];
			Vector2 a = uv[num6];
			Vector2 uv2 = uv[num8];
			this.NeedToSwap = WindowBreaker.smethod_0(vector2, v, vector4, uv2);
			if (this.NeedToSwap)
			{
				int i = this.AxisY;
				int axisX = this.AxisX;
				this.AxisX = i;
				this.AxisY = axisX;
			}
			vector2 = new Vector2(vertices[num4][this.AxisX], vertices[num4][this.AxisY]);
			vector3 = new Vector2(vertices[num6][this.AxisX], vertices[num6][this.AxisY]);
			Vector2 vector5 = vector2;
			Vector2 vector6 = vector3 - vector2;
			Vector2 a2 = vector4;
			Vector2 vector7 = a - vector4;
			Vector3 zero = Vector3.zero;
			zero[this.AxisX] = 1f;
			Vector3 zero2 = Vector3.zero;
			zero2[this.AxisY] = 1f;
			this.Rotation = Quaternion.LookRotation(Vector3.Cross(zero, zero2), zero2);
			this.UvMult = new Vector2(vector7.x / vector6.x, vector7.y / vector6.y);
			this.UvAdd = a2 - Vector2.Scale(vector5, this.UvMult);
			vector5 = Vector2.Min(vector2, vector3);
			Vector2 vector8 = Vector2.Max(vector2, vector3);
			this.Box = new Vector4(vector5.x, vector5.y, vector8.x, vector8.y);
		}

		// Token: 0x170026AE RID: 9902
		// (get) Token: 0x0600E02A RID: 57386 RVA: 0x0020D361 File Offset: 0x0020B561
		public bool Boolean_0
		{
			get
			{
				return this.class2645_0 != null && this.class2645_0.Length != 0;
			}
		}

		// Token: 0x140003AD RID: 941
		// (add) Token: 0x0600E02B RID: 57387 RVA: 0x0059541C File Offset: 0x0059361C
		// (remove) Token: 0x0600E02C RID: 57388 RVA: 0x00595450 File Offset: 0x00593650
		public static event Action<WindowBreaker, DamageInfoStruct, WindowBreakingConfig.Crack, float> OnWindowHitAction
		{
			[CompilerGenerated]
			add
			{
				Action<WindowBreaker, DamageInfoStruct, WindowBreakingConfig.Crack, float> action = WindowBreaker.action_0;
				Action<WindowBreaker, DamageInfoStruct, WindowBreakingConfig.Crack, float> action2;
				do
				{
					action2 = action;
					Action<WindowBreaker, DamageInfoStruct, WindowBreakingConfig.Crack, float> value2 = (Action<WindowBreaker, DamageInfoStruct, WindowBreakingConfig.Crack, float>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<WindowBreaker, DamageInfoStruct, WindowBreakingConfig.Crack, float>>(ref WindowBreaker.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<WindowBreaker, DamageInfoStruct, WindowBreakingConfig.Crack, float> action = WindowBreaker.action_0;
				Action<WindowBreaker, DamageInfoStruct, WindowBreakingConfig.Crack, float> action2;
				do
				{
					action2 = action;
					Action<WindowBreaker, DamageInfoStruct, WindowBreakingConfig.Crack, float> value2 = (Action<WindowBreaker, DamageInfoStruct, WindowBreakingConfig.Crack, float>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<WindowBreaker, DamageInfoStruct, WindowBreakingConfig.Crack, float>>(ref WindowBreaker.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600E02D RID: 57389 RVA: 0x00595484 File Offset: 0x00593684
		public void method_6()
		{
			this.method_4();
			this.meshFilter_0 = this.Renderer.GetComponent<MeshFilter>();
			this.meshCollider_0 = base.GetComponent<MeshCollider>();
			if (MonoBehaviourSingleton<BetterAudio>.Instance != null)
			{
				MonoBehaviourSingleton<BetterAudio>.Instance.PrecacheGag("window");
			}
		}

		// Token: 0x0600E02E RID: 57390 RVA: 0x005954D0 File Offset: 0x005936D0
		public static bool smethod_0(Vector2 v0, Vector2 v1, Vector2 uv0, Vector2 uv1)
		{
			Vector2 vector = v1 - v0;
			Vector2 vector2 = uv1 - uv0;
			return Mathf.Abs(vector.x) > Mathf.Abs(vector.y) != Mathf.Abs(vector2.x) > Mathf.Abs(vector2.y);
		}

		// Token: 0x0600E02F RID: 57391 RVA: 0x00595524 File Offset: 0x00593724
		public void method_7(WindowBreakingConfig.Crack crack, in Vector3 position, in Vector3 force, float angle, bool isStatic = false, bool instantFall = false)
		{
			this.method_21();
			if (this.ObstructiveCollider != null)
			{
				this.ObstructiveCollider.gameObject.SetActive(false);
			}
			Vector3 vector = base.transform.InverseTransformPoint(position);
			Vector2 vector2 = new Vector2(vector[this.AxisX], vector[this.AxisY]);
			Vector2 vector3 = new Vector2(Vector3.zero[this.AxisX], Vector3.zero[this.AxisY]);
			float scale = GClass2608.Range(this.int_0, this.CracksScale, this.CracksScale + 1f);
			if (this.AngleMode != WindowBreaker.RotationAngle.Random)
			{
				Vector2 vector4 = vector3;
				Vector2 vector5 = vector2;
				vector2 = vector4;
				vector3 = vector5;
			}
			this.vector2_0 = vector2;
			this.class2645_0 = this.method_14(crack, vector2, vector3, angle, scale);
			for (int i = 0; i < this.class2645_0.Length; i++)
			{
				WindowBreaker.Class2645 @class = this.class2645_0[i];
				if (!isStatic || @class.Stuck)
				{
					@class.Description = this.method_9(@class, vector2);
					if (WindowsManager.InstanceIsActive())
					{
						WindowsManager.Instance.AddPiece(this.Id, @class.Id, @class.Description.MeshRenderer, @class.MeshPiece.GetMesh(@class.Center), this.Material);
					}
				}
				if (@class.Stuck)
				{
					this.method_10(@class.Description, i);
				}
				else if (!isStatic)
				{
					this.method_11(@class, false, position, force, instantFall);
				}
			}
			this.method_13();
			this.meshCollider_0.enabled = false;
			if (WindowsManager.InstanceIsActive())
			{
				WindowsManager.Instance.BreakWindow(this.Id);
			}
		}

		// Token: 0x0600E030 RID: 57392 RVA: 0x005956DC File Offset: 0x005938DC
		public void method_8()
		{
			Bounds bounds = this.meshFilter_0.sharedMesh.bounds;
			Vector3 position = bounds.center + Vector3.Scale(WindowBreaker.smethod_3(this.int_0, -1f, 1f), bounds.extents);
			float angle = (float)(this.int_0 % 512) / 512f;
			WindowBreakingConfig.Crack crack = this.method_20();
			Vector3 vector = base.transform.TransformPoint(position);
			Vector3 zero = Vector3.zero;
			this.method_7(crack, vector, zero, angle, true, true);
		}

		// Token: 0x0600E031 RID: 57393 RVA: 0x00595764 File Offset: 0x00593964
		public GStruct438 method_9(WindowBreaker.Class2645 piece, Vector2 add)
		{
			object obj = (WindowBreakerManager.Instance != null) ? WindowBreakerManager.Instance.GetBrokenWindowPiece() : WindowBreakerManager.CreateBrokenWindowPiece();
			this.mesh_0 = piece.MeshPiece.GetMesh(piece.Center);
			object obj2 = obj;
			GameObject gameObject = obj2.GameObject;
			obj2.MeshFilter.sharedMesh = this.mesh_0;
			obj2.ChildFragileCollider.enabled = true;
			gameObject.transform.parent = base.transform;
			Vector3 point = piece.Center + add;
			point.z = -(this.ZSurfs.x + this.ZSurfs.y) * 1f;
			gameObject.transform.localPosition = this.Rotation * point;
			gameObject.transform.localRotation = this.Rotation;
			gameObject.transform.localScale = Vector3.one;
			gameObject.SetActive(true);
			return obj2;
		}

		// Token: 0x0600E032 RID: 57394 RVA: 0x00595854 File Offset: 0x00593A54
		public void method_10(GStruct438 piece, int id)
		{
			WindowBreaker.Class2647 @class = new WindowBreaker.Class2647();
			@class.windowBreaker_0 = this;
			@class.id = id;
			@class.piece = piece;
			@class.piece.MeshCollider.sharedMesh = this.mesh_0;
			@class.piece.ChildBoxCollider.enabled = true;
			@class.piece.ChildBoxCollider.size = @class.piece.MeshCollider.bounds.size * 0.8f;
			@class.piece.BallisticCollider.enabled = true;
			@class.piece.BallisticCollider.TakeSettingsFrom(this.GlassBallisticCollider);
			@class.piece.BallisticCollider.OnHitAction += @class.method_0;
			@class.piece.ChildTransform.position = @class.piece.MeshCollider.bounds.center;
			@class.piece.ChildTransform.rotation = Quaternion.identity;
			@class.piece.ChildFragileCollider.OnPlayerCollision += @class.method_1;
			@class.piece.GameObject.layer = base.gameObject.layer;
		}

		// Token: 0x0600E033 RID: 57395 RVA: 0x0059598C File Offset: 0x00593B8C
		public void method_11(WindowBreaker.Class2645 piece, bool wasStuck, in Vector3 position, in Vector3 force, bool instantFall = false)
		{
			if (wasStuck)
			{
				piece.Description.MeshCollider.enabled = false;
				piece.Description.BallisticCollider.UnsubscribeHitAction();
				piece.Description.BallisticCollider.enabled = false;
			}
			piece.Description.MeshRenderer.enabled = !WindowsManager.InstanceIsActive();
			piece.Description.MeshRenderer.sharedMaterial = this.Material;
			if (instantFall)
			{
				WindowBreaker.smethod_1(piece);
				return;
			}
			float num = UnityEngine.Random.Range(this.TimeUntilPartDie * 0.5f, this.TimeUntilPartDie * 1.5f);
			float destroyTime = num;
			Vector3 position2 = position;
			Vector3 vector = force;
			this.method_12(piece, destroyTime, position2, vector.normalized).HandleExceptions();
		}

		// Token: 0x0600E034 RID: 57396 RVA: 0x00595A48 File Offset: 0x00593C48
		public Task method_12(WindowBreaker.Class2645 stuckPiece, float destroyTime, Vector3 position, Vector3 force)
		{
			WindowBreaker.Struct968 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.windowBreaker_0 = this;
			@struct.stuckPiece = stuckPiece;
			@struct.destroyTime = destroyTime;
			@struct.position = position;
			@struct.force = force;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<WindowBreaker.Struct968>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E035 RID: 57397 RVA: 0x00595AAC File Offset: 0x00593CAC
		public void method_13()
		{
			if (!WindowsManager.InstanceIsActive())
			{
				this.meshFilter_0.sharedMesh = WindowBreaker.smethod_2(this.class2645_0, this.vector2_0, this.AxisX, this.AxisY, this.AxisZ, this.ZSurfs);
				this.Renderer.enabled = this.class2645_0.Any(new Func<WindowBreaker.Class2645, bool>(WindowBreaker.Class2646.class2646_0.method_0));
			}
		}

		// Token: 0x0600E036 RID: 57398 RVA: 0x00595B2C File Offset: 0x00593D2C
		public static void smethod_1(WindowBreaker.Class2645 piece)
		{
			piece.Description.ChildFragileCollider.UnsubscibeAction();
			if (WindowsManager.InstanceIsActive())
			{
				WindowsManager.Instance.RemovePiece(piece.Id);
			}
			if (WindowBreakerManager.Instance == null)
			{
				UnityEngine.Object.DestroyImmediate(piece.Description.GameObject);
				return;
			}
			WindowBreakerManager.Instance.ReturnToPool(piece.Description);
		}

		// Token: 0x0600E037 RID: 57399 RVA: 0x00595B90 File Offset: 0x00593D90
		public WindowBreaker.Class2645[] method_14(WindowBreakingConfig.Crack crack, Vector2 add, Vector2 shift, float angle, float scale)
		{
			Vector4 box = this.Box;
			box.x -= add.x;
			box.z -= add.x;
			box.y -= add.y;
			box.w -= add.y;
			float num = UnityEngine.Random.Range(this.FirstShotRadius * 0.9f, this.FirstShotRadius * 1.1f);
			Vector2 xAxis = WindowBreakingConfig.GetXAxis(angle) * scale;
			for (int i = 0; i < crack.Polygons.Length; i++)
			{
				WindowBreakingConfig.Polygon polygon = crack.Polygons[i].CutPolygon(box, xAxis);
				if (polygon.Points != null && polygon.Points.Length >= 3)
				{
					Vector2 vector = Vector3.zero;
					foreach (Vector2 b in polygon.Points)
					{
						vector += b;
					}
					vector /= (float)polygon.Points.Length;
					WindowBreakingConfig.GClass3720 meshPiece = WindowBreakingConfig.GenerateMeshPice(polygon.Points, this.NeedToSwap, this.UvMult, this.UvAdd + Vector2.Scale(add, this.UvMult), this.ZSurfs, this.EdgesWidth);
					WindowBreaker.Class2645 item = new WindowBreaker.Class2645
					{
						Id = this.Id + "_piece" + this.int_1.ToString(),
						MeshPiece = meshPiece,
						Center = vector,
						Stuck = ((shift - vector).magnitude > num),
						Edge = polygon.Intersects,
						Mass = polygon.Mass * this.MassMultyplier
					};
					this.int_1++;
					WindowBreaker.list_0.Add(item);
				}
			}
			WindowBreaker.Class2645[] result = WindowBreaker.list_0.ToArray();
			WindowBreaker.list_0.Clear();
			return result;
		}

		// Token: 0x0600E038 RID: 57400 RVA: 0x00595D8C File Offset: 0x00593F8C
		public static Mesh smethod_2(WindowBreaker.Class2645[] pieces, Vector2 add, int axisX, int axisY, int axisZ, Vector2 zSurfs)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < pieces.Length; i++)
			{
				if (pieces[i].Stuck)
				{
					WindowBreakingConfig.GClass3720 meshPiece = pieces[i].MeshPiece;
					num += meshPiece.Vertices.Length;
					num2 += meshPiece.Triangles.Length;
				}
			}
			if (num == 0)
			{
				return null;
			}
			int[] array = new int[num2];
			Vector3[] array2 = new Vector3[num];
			Vector3[] array3 = new Vector3[num];
			Vector2[] array4 = new Vector2[num];
			int num3 = 0;
			int num4 = 0;
			for (int j = 0; j < pieces.Length; j++)
			{
				if (pieces[j].Stuck)
				{
					WindowBreakingConfig.GClass3720 meshPiece2 = pieces[j].MeshPiece;
					meshPiece2.Vertices.CopyTo(array2, num3);
					meshPiece2.Normals.CopyTo(array3, num3);
					meshPiece2.Uv.CopyTo(array4, num3);
					for (int k = 0; k < meshPiece2.Triangles.Length; k++)
					{
						array[num4++] = meshPiece2.Triangles[k] + num3;
					}
					num3 += meshPiece2.Vertices.Length;
				}
			}
			for (int l = 0; l < array2.Length; l++)
			{
				Vector3[] array5 = array2;
				int num5 = l;
				array5[num5].x = array5[num5].x + add.x;
				Vector3[] array6 = array2;
				int num6 = l;
				array6[num6].y = array6[num6].y + add.y;
			}
			float num7 = zSurfs.x + zSurfs.y;
			for (int m = 0; m < array2.Length; m++)
			{
				array2[m].z = num7 - array2[m].z;
			}
			for (int n = 0; n < array2.Length; n++)
			{
				WindowBreaker.float_2[axisX] = array2[n].x;
				WindowBreaker.float_2[axisY] = array2[n].y;
				WindowBreaker.float_2[axisZ] = array2[n].z;
				array2[n].x = WindowBreaker.float_2[0];
				array2[n].y = WindowBreaker.float_2[1];
				array2[n].z = WindowBreaker.float_2[2];
			}
			for (int num8 = 0; num8 < array3.Length; num8++)
			{
				WindowBreaker.float_2[axisX] = array3[num8].x;
				WindowBreaker.float_2[axisY] = array3[num8].y;
				WindowBreaker.float_2[axisZ] = -array3[num8].z;
				array3[num8].x = WindowBreaker.float_2[0];
				array3[num8].y = WindowBreaker.float_2[1];
				array3[num8].z = WindowBreaker.float_2[2];
			}
			return new Mesh
			{
				vertices = array2,
				triangles = array,
				normals = array3,
				uv = array4,
				name = "WindowBreaker CombineStuckPieces"
			};
		}

		// Token: 0x0600E039 RID: 57401 RVA: 0x00596074 File Offset: 0x00594274
		public void method_15(in DamageInfoStruct info, bool instantFall)
		{
			WindowBreakingConfig.Crack crack = this.method_20();
			float num = this.method_19();
			if (!instantFall && WindowBreakerManager.Instance != null)
			{
				Action<WindowBreaker, DamageInfoStruct, WindowBreakingConfig.Crack, float> action = WindowBreaker.action_0;
				if (action != null)
				{
					action(this, info, crack, num);
				}
			}
			else
			{
				this.method_7(crack, info.HitPoint, info.Direction, num, instantFall, false);
			}
			if (!instantFall)
			{
				this.method_22(info.HitPoint);
			}
		}

		// Token: 0x0600E03A RID: 57402 RVA: 0x005960E0 File Offset: 0x005942E0
		public void method_16(Vector3 hitpoint, Vector3 direction, int id)
		{
			Vector2 center = this.class2645_0[id].Center;
			float num = UnityEngine.Random.Range(this.ShotRadius * 0.6f, this.ShotRadius * 0.8f);
			foreach (WindowBreaker.Class2645 @class in this.class2645_0)
			{
				if (@class.Stuck)
				{
					float num2 = (@class.Center - center).magnitude;
					if (@class.Edge)
					{
						num2 *= 1.5f;
					}
					if (num2 < num)
					{
						this.method_11(@class, true, hitpoint, direction, false);
						@class.Stuck = false;
					}
				}
			}
			this.method_23(hitpoint);
			this.method_13();
		}

		// Token: 0x0600E03B RID: 57403 RVA: 0x00596190 File Offset: 0x00594390
		public void method_17(in DamageInfoStruct info, int id)
		{
			Vector2 center = this.class2645_0[id].Center;
			float num = GClass2608.Range(this.int_0 + id, this.ShotRadius * 0.9f, this.ShotRadius * 1.1f);
			foreach (WindowBreaker.Class2645 @class in this.class2645_0)
			{
				if (@class.Stuck)
				{
					float num2 = (@class.Center - center).magnitude;
					if (@class.Edge)
					{
						num2 *= 1.5f;
					}
					if (num2 < num)
					{
						this.method_11(@class, true, info.HitPoint, info.Direction, false);
						@class.Stuck = false;
					}
				}
			}
			this.method_23(info.HitPoint);
		}

		// Token: 0x0600E03C RID: 57404 RVA: 0x00596250 File Offset: 0x00594450
		public void method_18(in Vector3 force, int piecesToDestroy)
		{
			if (this.meshFilter_0.sharedMesh == null)
			{
				return;
			}
			Bounds bounds = this.meshFilter_0.sharedMesh.bounds;
			Vector3 position = bounds.center + Vector3.Scale(WindowBreaker.smethod_3(this.int_0, -0.5f, 0.5f), bounds.extents);
			DamageInfoStruct damageInfoStruct = new DamageInfoStruct
			{
				DamageType = EDamageType.Blunt,
				HitPoint = base.transform.TransformPoint(position),
				Direction = force
			};
			if (!this.Boolean_0)
			{
				this.method_15(damageInfoStruct, false);
				return;
			}
			int num = this.class2645_0.Length;
			int num2 = 0;
			while (num2 < piecesToDestroy && num2 < num)
			{
				this.method_17(damageInfoStruct, GClass2608.Int(this.int_0 + num2 + piecesToDestroy, 0, num));
				num2++;
			}
			this.method_13();
		}

		// Token: 0x0600E03D RID: 57405 RVA: 0x00596338 File Offset: 0x00594538
		public float method_19()
		{
			switch (this.AngleMode)
			{
			case WindowBreaker.RotationAngle.Random:
				return GClass2608.Float(this.int_0);
			case WindowBreaker.RotationAngle.Square90:
				return (float)GClass2608.Int(this.int_0, 0, 3) / 4f;
			case WindowBreaker.RotationAngle.HorizontalRectangle180:
				return ((float)GClass2608.Int(this.int_0, 0, 1) + 1f) / 2f;
			case WindowBreaker.RotationAngle.VerticalRectangle180:
				return (float)GClass2608.Int(this.int_0, 0, 1) / 2f;
			default:
				return 0f;
			}
		}

		// Token: 0x0600E03E RID: 57406 RVA: 0x0020D377 File Offset: 0x0020B577
		public static Vector3 smethod_3(int seed, float min, float max)
		{
			return new Vector3(GClass2608.Range(seed, min, max), GClass2608.Range(seed + 1, min, max), GClass2608.Range(seed + 2, min, max));
		}

		// Token: 0x0600E03F RID: 57407 RVA: 0x0020D39A File Offset: 0x0020B59A
		public WindowBreakingConfig.Crack method_20()
		{
			return this.BrokenWindow.Cracks[this.int_0 % this.BrokenWindow.Cracks.Length];
		}

		// Token: 0x0600E040 RID: 57408 RVA: 0x005963B8 File Offset: 0x005945B8
		public void method_21()
		{
			if (!this.Boolean_0)
			{
				return;
			}
			WindowBreaker.Class2645[] array = this.class2645_0;
			for (int i = 0; i < array.Length; i++)
			{
				WindowBreaker.smethod_1(array[i]);
			}
			this.class2645_0 = null;
		}

		// Token: 0x0600E041 RID: 57409 RVA: 0x005963F4 File Offset: 0x005945F4
		public void method_22(in Vector3 hitPoint)
		{
			SoundBank soundBank = Singleton<Effects>.Instance.AdditionalSoundEffects[1];
			if (soundBank == null)
			{
				return;
			}
			float distance = CameraClass.Instance.Distance(hitPoint);
			BetterSource source;
			if (MonoBehaviourSingleton<BetterAudio>.Instance.LimitedPlay(out source, hitPoint, soundBank, distance, this.vector2_1, 1f, this.FirstShotSoundVolume, -1f, EnvironmentType.Outdoor, EOcclusionTest.None, "window", true, true))
			{
				MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessInteractiveObjectOcclusion(this.Id, source, hitPoint, EOcclusionTest.OneShotPropagation);
			}
		}

		// Token: 0x0600E042 RID: 57410 RVA: 0x00596478 File Offset: 0x00594678
		public void method_23(in Vector3 hitPoint)
		{
			SoundBank soundBank = Singleton<Effects>.Instance.AdditionalSoundEffects[2];
			if (soundBank != null && Time.time > this.float_1)
			{
				float distance = CameraClass.Instance.Distance(hitPoint);
				BetterSource source;
				if (MonoBehaviourSingleton<BetterAudio>.Instance.LimitedPlay(out source, hitPoint, soundBank, distance, this.vector2_1, 0.5f, 1f, -1f, EnvironmentType.Outdoor, EOcclusionTest.None, "window", true, true))
				{
					MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessInteractiveObjectOcclusion(this.Id, source, hitPoint, EOcclusionTest.OneShotPropagation);
				}
				this.float_1 = Time.time + soundBank.ClipLength / 2f;
			}
		}

		// Token: 0x0600E043 RID: 57411 RVA: 0x0020D3BC File Offset: 0x0020B5BC
		public void Break(WindowBreakingConfig.Crack crack, in Vector3 position, in Vector3 force, float angle)
		{
			this.method_7(crack, position, force, angle, false, false);
		}

		// Token: 0x0400A941 RID: 43329
		public string Id;

		// Token: 0x0400A942 RID: 43330
		public bool BrakeByDefault;

		// Token: 0x0400A943 RID: 43331
		public Collider ObstructiveCollider;

		// Token: 0x0400A944 RID: 43332
		public BallisticCollider GlassBallisticCollider;

		// Token: 0x0400A945 RID: 43333
		[CompilerGenerated]
		private Vector3? nullable_0;

		// Token: 0x0400A946 RID: 43334
		private int int_0;

		// Token: 0x0400A947 RID: 43335
		private const string string_0 = "window";

		// Token: 0x0400A948 RID: 43336
		private const float float_0 = 9.81f;

		// Token: 0x0400A949 RID: 43337
		public WindowBreakingConfig BrokenWindow;

		// Token: 0x0400A94A RID: 43338
		public Material Material;

		// Token: 0x0400A94B RID: 43339
		public Renderer Renderer;

		// Token: 0x0400A94C RID: 43340
		[Header("Window")]
		[FormerlySerializedAs("RotationAngle")]
		public WindowBreaker.RotationAngle AngleMode;

		// Token: 0x0400A94D RID: 43341
		public float MinThickness = 0.002f;

		// Token: 0x0400A94E RID: 43342
		public float ThicknessMultyplier = 1f;

		// Token: 0x0400A94F RID: 43343
		public float EdgesWidth = 0.005f;

		// Token: 0x0400A950 RID: 43344
		public float CracksScale = 1f;

		// Token: 0x0400A951 RID: 43345
		[Header("Part")]
		public float MassMultyplier = 1f;

		// Token: 0x0400A952 RID: 43346
		public float AirDrag = 2f;

		// Token: 0x0400A953 RID: 43347
		public float TimeUntilPartDie = 1f;

		// Token: 0x0400A954 RID: 43348
		[Header("Shots")]
		public float FirstShotRadius = 0.4f;

		// Token: 0x0400A955 RID: 43349
		public float ShotRadius = 0.6f;

		// Token: 0x0400A956 RID: 43350
		public float FirstShotSoundVolume = 1f;

		// Token: 0x0400A957 RID: 43351
		public Vector2 TorqueRandomMinMaxCoefs = new Vector2(2f, 6f);

		// Token: 0x0400A958 RID: 43352
		public float InstantExplosionCoef = 15f;

		// Token: 0x0400A959 RID: 43353
		public float ShotDirectionCoef = 1.5f;

		// Token: 0x0400A95A RID: 43354
		[Space(32f)]
		[HideInInspector]
		[SerializeField]
		private int AxisX;

		// Token: 0x0400A95B RID: 43355
		[Space(32f)]
		[HideInInspector]
		[SerializeField]
		private int AxisY;

		// Token: 0x0400A95C RID: 43356
		[Space(32f)]
		[HideInInspector]
		[SerializeField]
		private int AxisZ;

		// Token: 0x0400A95D RID: 43357
		[HideInInspector]
		[SerializeField]
		private Vector2 UvMult;

		// Token: 0x0400A95E RID: 43358
		[HideInInspector]
		[SerializeField]
		private Vector2 UvAdd;

		// Token: 0x0400A95F RID: 43359
		[HideInInspector]
		[SerializeField]
		private Vector2 ZSurfs;

		// Token: 0x0400A960 RID: 43360
		[HideInInspector]
		[SerializeField]
		private Vector4 Box;

		// Token: 0x0400A961 RID: 43361
		[HideInInspector]
		[SerializeField]
		private Quaternion Rotation;

		// Token: 0x0400A962 RID: 43362
		[HideInInspector]
		[SerializeField]
		private bool NeedToSwap;

		// Token: 0x0400A963 RID: 43363
		private int int_1;

		// Token: 0x0400A964 RID: 43364
		private float float_1;

		// Token: 0x0400A965 RID: 43365
		private WindowBreaker.Class2645[] class2645_0;

		// Token: 0x0400A966 RID: 43366
		private MeshFilter meshFilter_0;

		// Token: 0x0400A967 RID: 43367
		private Vector2 vector2_0;

		// Token: 0x0400A968 RID: 43368
		private Vector2 vector2_1 = new Vector2(1.5f, 6f);

		// Token: 0x0400A969 RID: 43369
		private Mesh mesh_0;

		// Token: 0x0400A96A RID: 43370
		private MeshCollider meshCollider_0;

		// Token: 0x0400A96B RID: 43371
		[CompilerGenerated]
		private static Action<WindowBreaker, DamageInfoStruct, WindowBreakingConfig.Crack, float> action_0;

		// Token: 0x0400A96C RID: 43372
		private static readonly List<WindowBreaker.Class2645> list_0 = new List<WindowBreaker.Class2645>(128);

		// Token: 0x0400A96D RID: 43373
		private static readonly float[] float_2 = new float[3];

		// Token: 0x0200332A RID: 13098
		public enum RotationAngle
		{
			// Token: 0x040111BD RID: 70077
			Random,
			// Token: 0x040111BE RID: 70078
			Square90,
			// Token: 0x040111BF RID: 70079
			HorizontalRectangle180,
			// Token: 0x040111C0 RID: 70080
			VerticalRectangle180
		}

		// Token: 0x0200332B RID: 13099
		public class Class2645
		{
			// Token: 0x040111C1 RID: 70081
			public string Id;

			// Token: 0x040111C2 RID: 70082
			public GStruct438 Description;

			// Token: 0x040111C3 RID: 70083
			public Vector2 Center;

			// Token: 0x040111C4 RID: 70084
			public WindowBreakingConfig.GClass3720 MeshPiece;

			// Token: 0x040111C5 RID: 70085
			public bool Stuck;

			// Token: 0x040111C6 RID: 70086
			public bool Edge;

			// Token: 0x040111C7 RID: 70087
			public float Mass;
		}

		// Token: 0x0200332C RID: 13100
		[CompilerGenerated]
		[Serializable]
		public class Class2646
		{
			// Token: 0x06014742 RID: 83778 RVA: 0x002562C9 File Offset: 0x002544C9
			public bool method_0(WindowBreaker.Class2645 x)
			{
				return x.Stuck;
			}

			// Token: 0x040111C8 RID: 70088
			public static readonly WindowBreaker.Class2646 class2646_0 = new WindowBreaker.Class2646();

			// Token: 0x040111C9 RID: 70089
			public static Func<WindowBreaker.Class2645, bool> func_0;
		}

		// Token: 0x0200332D RID: 13101
		[CompilerGenerated]
		public class Class2647
		{
			// Token: 0x06014744 RID: 83780 RVA: 0x002562D9 File Offset: 0x002544D9
			public void method_0(DamageInfoStruct info)
			{
				this.windowBreaker_0.method_17(info, this.id);
				this.windowBreaker_0.method_13();
			}

			// Token: 0x06014745 RID: 83781 RVA: 0x002562F9 File Offset: 0x002544F9
			public void method_1(Vector3 p, Vector3 d)
			{
				this.piece.ChildBoxCollider.enabled = false;
				this.windowBreaker_0.method_16(p, d, this.id);
			}

			// Token: 0x040111CA RID: 70090
			public WindowBreaker windowBreaker_0;

			// Token: 0x040111CB RID: 70091
			public int id;

			// Token: 0x040111CC RID: 70092
			public GStruct438 piece;
		}
	}
}
