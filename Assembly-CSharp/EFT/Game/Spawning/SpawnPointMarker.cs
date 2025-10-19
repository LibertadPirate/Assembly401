using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace EFT.Game.Spawning
{
	// Token: 0x02001BD6 RID: 7126
	[ExecuteInEditMode]
	public class SpawnPointMarker : MonoBehaviour, ISpawnPointCollider, IPositionPoint
	{
		// Token: 0x17002503 RID: 9475
		// (get) Token: 0x0600D82A RID: 55338 RVA: 0x002073A9 File Offset: 0x002055A9
		public Vector3 Position
		{
			get
			{
				return base.transform.position;
			}
		}

		// Token: 0x0600D82B RID: 55339 RVA: 0x005786E8 File Offset: 0x005768E8
		public void Start()
		{
			if (this._spawnPoint != null)
			{
				this._spawnPoint.Name = base.gameObject.name;
				this._spawnPoint.Collider = this;
			}
			if (this._collider == null)
			{
				this._collider = base.GetComponent<Collider>();
			}
			if (this._collider == null)
			{
				Debug.LogError("SpawnPointMarker name:" + base.name + " _collider == null ");
			}
			else if (!this._collider.enabled)
			{
				Debug.LogError(string.Format("SpawnPointMarker name:{0} _collider:{1} disabled", base.name, this._collider.GetType()));
			}
			this.string_0 = this.method_0();
		}

		// Token: 0x0600D82C RID: 55340 RVA: 0x0057879C File Offset: 0x0057699C
		public string method_0()
		{
			string result;
			try
			{
				Collider collider = this._collider;
				SphereCollider sphereCollider = collider as SphereCollider;
				if (sphereCollider == null)
				{
					BoxCollider boxCollider = collider as BoxCollider;
					if (boxCollider == null)
					{
						result = "Not implemented collider";
					}
					else
					{
						result = string.Format("boxCollider.bounds:{0} ", boxCollider.bounds);
					}
				}
				else
				{
					result = string.Format("Position:{0}  sphereCollider.radius:{1}", this.SpawnPoint.Position, sphereCollider.radius);
				}
			}
			catch (Exception)
			{
				result = "Collider info ERROR";
			}
			return result;
		}

		// Token: 0x17002504 RID: 9476
		// (get) Token: 0x0600D82D RID: 55341 RVA: 0x002073B6 File Offset: 0x002055B6
		public ISpawnPoint SpawnPoint
		{
			get
			{
				return this._spawnPoint;
			}
		}

		// Token: 0x17002505 RID: 9477
		// (get) Token: 0x0600D82E RID: 55342 RVA: 0x002073BE File Offset: 0x002055BE
		// (set) Token: 0x0600D82F RID: 55343 RVA: 0x002073CB File Offset: 0x002055CB
		public string Id
		{
			get
			{
				return this._spawnPoint.Id;
			}
			set
			{
				this._spawnPoint.Id = value;
			}
		}

		// Token: 0x17002506 RID: 9478
		// (get) Token: 0x0600D830 RID: 55344 RVA: 0x002073D9 File Offset: 0x002055D9
		// (set) Token: 0x0600D831 RID: 55345 RVA: 0x002073E6 File Offset: 0x002055E6
		public BotZone BotZone
		{
			get
			{
				return this._spawnPoint.BotZone;
			}
			set
			{
				this._spawnPoint.BotZone = value;
			}
		}

		// Token: 0x17002507 RID: 9479
		// (get) Token: 0x0600D832 RID: 55346 RVA: 0x002073F4 File Offset: 0x002055F4
		// (set) Token: 0x0600D833 RID: 55347 RVA: 0x00207401 File Offset: 0x00205601
		public EPlayerSideMask Sides
		{
			get
			{
				return this._spawnPoint.Sides;
			}
			set
			{
				this._spawnPoint.Sides = value;
			}
		}

		// Token: 0x0600D834 RID: 55348 RVA: 0x00578828 File Offset: 0x00576A28
		public bool Contains(Vector3 point)
		{
			if (this._collider == null)
			{
				Debug.LogError("ISpawnPointCollider name:" + base.name + " _collider == null");
				return false;
			}
			if (!this._collider.enabled)
			{
				Debug.LogError("ISpawnPointCollider name:" + base.name + " _collider.enabled == false");
				return false;
			}
			Collider collider = this._collider;
			SphereCollider sphereCollider = collider as SphereCollider;
			if (sphereCollider != null)
			{
				float sqrMagnitude = (point - this.SpawnPoint.Position).sqrMagnitude;
				float radius = sphereCollider.radius;
				float num = radius * radius;
				return sqrMagnitude <= num;
			}
			BoxCollider boxCollider = collider as BoxCollider;
			if (boxCollider == null)
			{
				Debug.LogError("Not implemented");
				return false;
			}
			return boxCollider.bounds.Contains(point);
		}

		// Token: 0x0600D835 RID: 55349 RVA: 0x0020740F File Offset: 0x0020560F
		public string DebugInfo()
		{
			return this.string_0;
		}

		// Token: 0x0600D836 RID: 55350 RVA: 0x005788EC File Offset: 0x00576AEC
		public SpawnPointParams CreateSpawnPointParams()
		{
			return new SpawnPointParams
			{
				Id = this._spawnPoint.Id,
				Position = this._spawnPoint.Position,
				Rotation = this._spawnPoint.Rotation.eulerAngles.y,
				Sides = this._spawnPoint.Sides,
				Categories = this._spawnPoint.Categories,
				CorePointId = this._spawnPoint.CorePointId,
				Infiltration = ((!string.IsNullOrWhiteSpace(this._spawnPoint.Infiltration)) ? this._spawnPoint.Infiltration : null),
				DelayToCanSpawnSec = this._spawnPoint.DelayToCanSpawnSec,
				BotZoneName = this._spawnPoint.BotZoneName,
				ColliderParams = base.gameObject.GetSpawnColliderParams()
			};
		}

		// Token: 0x0600D837 RID: 55351 RVA: 0x005789DC File Offset: 0x00576BDC
		public bool FixParams(in SpawnPointParams @params, LoggerClass logger)
		{
			SpawnPointMarker.Struct948 @struct;
			@struct.logger = logger;
			@struct.spawnPointMarker_0 = this;
			bool flag = false;
			if (@params.Categories != this._spawnPoint.Categories)
			{
				this.method_3(string.Format("Categories marker:{0} params:{1}", this._spawnPoint.Categories, @params.Categories), ref @struct);
				this._spawnPoint.Categories = @params.Categories;
				flag = true;
			}
			if (@params.Sides != this._spawnPoint.Sides)
			{
				this.method_3(string.Format("Sides marker:{0} params:{1}", this._spawnPoint.Sides, @params.Sides), ref @struct);
				this._spawnPoint.Sides = @params.Sides;
				flag = true;
			}
			if (Math.Abs(@params.DelayToCanSpawnSec - this._spawnPoint.DelayToCanSpawnSec) > 0.001f)
			{
				this.method_3(string.Format("DelayToCanSpawnSec marker:{0} params:{1}", this._spawnPoint.DelayToCanSpawnSec, @params.DelayToCanSpawnSec), ref @struct);
				this._spawnPoint.DelayToCanSpawnSec = @params.DelayToCanSpawnSec;
				flag = true;
			}
			string text = (!string.IsNullOrWhiteSpace(@params.Infiltration)) ? @params.Infiltration : null;
			if (text != this._spawnPoint.Infiltration)
			{
				string text2 = "Infiltration marker:" + this._spawnPoint.Infiltration + " params:" + @params.Infiltration;
				if (text == null && string.IsNullOrEmpty(this._spawnPoint.Infiltration))
				{
					@struct.logger.LogInfo("SpawnPointMarker Id:" + this.Id + " fix message:" + text2, Array.Empty<object>());
				}
				else
				{
					this.method_3(text2, ref @struct);
					flag = true;
				}
				this._spawnPoint.Infiltration = text;
			}
			if ((@params.Position.ToUnityVector3() - this._spawnPoint.Position).magnitude > 0.001f)
			{
				this.method_3(string.Format("Position marker:{0} params:{1}", this._spawnPoint.Position, @params.Position.ToUnityVector3()), ref @struct);
				this._spawnPoint.Position = @params.Position;
				flag = true;
			}
			if (Math.Abs(@params.Rotation - this._spawnPoint.Rotation.eulerAngles.y) > 0.001f)
			{
				this.method_3(string.Format("Position marker:{0} params:{1}", this._spawnPoint.Rotation.eulerAngles.y, @params.Rotation), ref @struct);
				this._spawnPoint.Rotation = Quaternion.Euler(0f, @params.Rotation, 0f);
				flag = true;
			}
			if (GClass3587.IsEqual(@params.ColliderParams, base.gameObject.GetSpawnColliderParams()))
			{
				return flag;
			}
			if (@params.ColliderParams != null)
			{
				bool flag2 = this.FixCollider(@params.ColliderParams);
				flag = (flag || flag2);
				this.method_3(flag2 ? "Collider params updated" : "Collider params not updated", ref @struct);
			}
			else
			{
				this.method_3("Invalid spawn collider params:null", ref @struct);
			}
			return flag;
		}

		// Token: 0x0600D838 RID: 55352 RVA: 0x00578CF4 File Offset: 0x00576EF4
		public bool FixCollider(ISpawnColliderParams @params)
		{
			if (@params == null)
			{
				return false;
			}
			if (this._collider == null)
			{
				return base.gameObject.TryAddSpawnCollider(@params) != null;
			}
			if (@params is SpawnBoxParams)
			{
				SpawnBoxParams spawnBoxParams = (SpawnBoxParams)@params;
				BoxCollider boxCollider = this._collider as BoxCollider;
				if (boxCollider != null)
				{
					bool result = false;
					if ((boxCollider.center - spawnBoxParams.Center).magnitude > 0.001f)
					{
						boxCollider.center = spawnBoxParams.Center;
						result = true;
					}
					if ((boxCollider.size - spawnBoxParams.Size).magnitude > 0.001f)
					{
						boxCollider.size = spawnBoxParams.Size;
						result = true;
					}
					if (!this._collider.enabled)
					{
						this._collider.enabled = true;
						result = true;
					}
					return result;
				}
				UnityEngine.Object.Destroy(this._collider);
				return base.gameObject.TryAddSpawnCollider(@params) != null;
			}
			else
			{
				if (!(@params is SpawnSphereParams))
				{
					return false;
				}
				SpawnSphereParams spawnSphereParams = (SpawnSphereParams)@params;
				SphereCollider sphereCollider = this._collider as SphereCollider;
				if (sphereCollider != null)
				{
					bool result2 = false;
					if ((sphereCollider.center - spawnSphereParams.Center).magnitude > 0.001f)
					{
						sphereCollider.center = spawnSphereParams.Center;
						result2 = true;
					}
					if (Math.Abs(sphereCollider.radius - spawnSphereParams.Radius) > 0.001f)
					{
						sphereCollider.radius = spawnSphereParams.Radius;
						result2 = true;
					}
					if (!this._collider.enabled)
					{
						this._collider.enabled = true;
						result2 = true;
					}
					return result2;
				}
				UnityEngine.Object.Destroy(this._collider);
				return base.gameObject.TryAddSpawnCollider(@params) != null;
			}
		}

		// Token: 0x0600D839 RID: 55353 RVA: 0x00578EA4 File Offset: 0x005770A4
		public static void TryCreate(SpawnPointParams[] parameters, Transform parent = null)
		{
			if (parameters == null)
			{
				return;
			}
			string[] source = UnityEngine.Object.FindObjectsOfType<SpawnPointMarker>().Select(new Func<SpawnPointMarker, string>(SpawnPointMarker.Class2540.class2540_0.method_0)).ToArray<string>();
			foreach (SpawnPointParams spawnPointParams in parameters)
			{
				if (!source.Contains(spawnPointParams.Id))
				{
					SpawnPointMarker spawnPointMarker = SpawnPointMarker.Create(spawnPointParams, parent);
					Debug.Log(string.Concat(new string[]
					{
						"Marker id:",
						spawnPointMarker.SpawnPoint.Id,
						" Name:",
						spawnPointMarker.SpawnPoint.Name,
						" created"
					}));
				}
			}
		}

		// Token: 0x0600D83A RID: 55354 RVA: 0x00578F5C File Offset: 0x0057715C
		public static SpawnPointMarker Create(SpawnPointParams @params, Transform parent = null)
		{
			GameObject gameObject = new GameObject(@params.Id);
			if (parent != null)
			{
				gameObject.transform.parent = parent;
			}
			return SpawnPointMarker.Create(@params, gameObject);
		}

		// Token: 0x0600D83B RID: 55355 RVA: 0x00578F94 File Offset: 0x00577194
		public static SpawnPointMarker Create(SpawnPointParams @params, GameObject go)
		{
			SpawnPointMarker.Class2541 @class = new SpawnPointMarker.Class2541();
			@class.@params = @params;
			go.layer = LayerMaskClass.TriggersLayer;
			go.transform.position = @class.@params.Position;
			go.transform.rotation = Quaternion.Euler(0f, @class.@params.Rotation, 0f);
			SpawnPointMarker spawnPointMarker = go.AddComponent<SpawnPointMarker>();
			spawnPointMarker._spawnPoint = new SpawnPoint
			{
				Id = @class.@params.Id,
				Name = go.name,
				Position = go.transform.position,
				Rotation = go.transform.rotation,
				Sides = @class.@params.Sides,
				Categories = @class.@params.Categories,
				CorePointId = @class.@params.CorePointId,
				Infiltration = ((!string.IsNullOrWhiteSpace(@class.@params.Infiltration)) ? @class.@params.Infiltration : null),
				DelayToCanSpawnSec = @class.@params.DelayToCanSpawnSec,
				Collider = spawnPointMarker
			};
			if (!string.IsNullOrEmpty(@class.@params.BotZoneName))
			{
				BotZone botZone = GClass870.FindUnityObjectsOfType<BotZone>().FirstOrDefault(new Func<BotZone, bool>(@class.method_0));
				if (botZone != null)
				{
					botZone.SpawnPointMarkers.Add(spawnPointMarker);
				}
			}
			go.TryAddSpawnCollider(@class.@params.ColliderParams);
			return spawnPointMarker;
		}

		// Token: 0x0600D83C RID: 55356 RVA: 0x00579114 File Offset: 0x00577314
		public void OnDrawGizmos()
		{
			if (GClass806.SpawnCategoryMask == ESpawnCategoryMask.None)
			{
				return;
			}
			bool flag = (this._spawnPoint.Categories & GClass806.SpawnCategoryMask) != ESpawnCategoryMask.None;
			EPlayerSideMask eplayerSideMask = this._spawnPoint.Sides & GClass806.PlayerSideMask;
			if (flag && eplayerSideMask != EPlayerSideMask.None)
			{
				this.method_1();
			}
		}

		// Token: 0x0600D83D RID: 55357 RVA: 0x00579158 File Offset: 0x00577358
		public void OnDrawGizmosSelected()
		{
			if (GClass806.SpawnCategoryMask == ESpawnCategoryMask.None)
			{
				this.method_1();
			}
			RaycastHit raycastHit;
			if (Physics.Raycast(base.transform.position, Vector3.down, out raycastHit, 50f))
			{
				Gizmos.DrawLine(base.transform.position, raycastHit.point);
			}
			this.method_2();
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.DrawLine(Vector3.zero, Vector3.zero + Vector3.forward * 2f * 0.3f);
			Gizmos.DrawLine(Vector3.zero + Vector3.forward * 2f * 0.3f, Vector3.zero + (Vector3.forward * 1.5f * 0.3f + Vector3.left * 0.5f * 0.3f));
			Gizmos.DrawLine(Vector3.zero + Vector3.forward * 2f * 0.3f, Vector3.zero + (Vector3.forward * 1.5f * 0.3f + Vector3.right * 0.5f * 0.3f));
			Gizmos.color = this.Color;
			float d = 0.5f;
			Gizmos.DrawCube(Vector3.zero + Vector3.up * 2f, (Vector3.forward + Vector3.right) * d);
			Gizmos.DrawCube(Vector3.zero, (Vector3.forward + Vector3.right) * d);
			Vector3 a = (Vector3.forward + Vector3.right) * d * 0.5f;
			Vector3 a2 = (Vector3.forward + Vector3.left) * d * 0.5f;
			Vector3 a3 = (Vector3.back + Vector3.right) * d * 0.5f;
			Vector3 a4 = (Vector3.back + Vector3.left) * d * 0.5f;
			Vector3 b = Vector3.up * 2f;
			Vector3 b2 = Vector3.down * 0f;
			Gizmos.DrawLine(a + b, a + b2);
			Gizmos.DrawLine(a2 + b, a2 + b2);
			Gizmos.DrawLine(a3 + b, a3 + b2);
			Gizmos.DrawLine(a4 + b, a4 + b2);
		}

		// Token: 0x0600D83E RID: 55358 RVA: 0x0057941C File Offset: 0x0057761C
		public void method_1()
		{
			if (Application.isPlaying)
			{
				return;
			}
			switch (this.SpawnPoint.Sides)
			{
			case EPlayerSideMask.None:
				Gizmos.color = new Color(0f, 0f, 0f, 0.5f);
				goto IL_DD;
			case EPlayerSideMask.Usec:
				Gizmos.color = new Color(0.2f, 0.4f, 0.9f, 0.5f);
				goto IL_DD;
			case EPlayerSideMask.Bear:
				Gizmos.color = new Color(0.9f, 0.4f, 0.2f, 0.5f);
				goto IL_DD;
			case EPlayerSideMask.Savage:
				Gizmos.color = new Color(0.4f, 0.9f, 0.2f, 0.5f);
				goto IL_DD;
			case EPlayerSideMask.All:
				goto IL_DD;
			}
			Gizmos.color = new Color(0.4f, 0.4f, 0.4f, 0.5f);
			IL_DD:
			GClass850.DrawCube(base.transform.position + Vector3.up * 120f * 0.5f, base.transform.rotation, new Vector3(1f, 120f, 1f));
		}

		// Token: 0x0600D83F RID: 55359 RVA: 0x00579554 File Offset: 0x00577754
		public void method_2()
		{
			if (this._collider == null || !this._collider.enabled)
			{
				return;
			}
			Collider collider = this._collider;
			if (collider is BoxCollider)
			{
				return;
			}
			SphereCollider sphereCollider = collider as SphereCollider;
			if (sphereCollider == null)
			{
				return;
			}
			Gizmos.DrawWireSphere(this.SpawnPoint.Position + sphereCollider.center, sphereCollider.radius);
		}

		// Token: 0x0600D841 RID: 55361 RVA: 0x0020743E File Offset: 0x0020563E
		[CompilerGenerated]
		public void method_3(string message, ref SpawnPointMarker.Struct948 struct948_0)
		{
			struct948_0.logger.LogError("SpawnPointMarker Id:" + this.Id + " fix message:" + message, Array.Empty<object>());
		}

		// Token: 0x0400A5CB RID: 42443
		[SerializeField]
		private SpawnPoint _spawnPoint;

		// Token: 0x0400A5CC RID: 42444
		[SerializeField]
		private Collider _collider;

		// Token: 0x0400A5CD RID: 42445
		private string string_0;

		// Token: 0x0400A5CE RID: 42446
		public Color Color = new Color(0f, 1f, 0f, 1f);

		// Token: 0x02003279 RID: 12921
		[CompilerGenerated]
		[Serializable]
		public class Class2540
		{
			// Token: 0x06014472 RID: 83058 RVA: 0x00254901 File Offset: 0x00252B01
			public string method_0(SpawnPointMarker marker)
			{
				return marker.SpawnPoint.Id;
			}

			// Token: 0x04010F39 RID: 69433
			public static readonly SpawnPointMarker.Class2540 class2540_0 = new SpawnPointMarker.Class2540();

			// Token: 0x04010F3A RID: 69434
			public static Func<SpawnPointMarker, string> func_0;
		}

		// Token: 0x0200327A RID: 12922
		[CompilerGenerated]
		[StructLayout(LayoutKind.Auto)]
		public struct Struct948
		{
			// Token: 0x04010F3B RID: 69435
			public LoggerClass logger;

			// Token: 0x04010F3C RID: 69436
			public SpawnPointMarker spawnPointMarker_0;
		}

		// Token: 0x0200327B RID: 12923
		[CompilerGenerated]
		public class Class2541
		{
			// Token: 0x06014474 RID: 83060 RVA: 0x00254916 File Offset: 0x00252B16
			public bool method_0(BotZone x)
			{
				return x.name == this.@params.BotZoneName;
			}

			// Token: 0x04010F3D RID: 69437
			public SpawnPointParams @params;
		}
	}
}
