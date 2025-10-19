using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using UnityEngine;
using UnityEngine.Internal;
using UnityEngine.SceneManagement;

// Token: 0x020005F1 RID: 1521
public abstract class EFTPhysicsClass
{
	// Token: 0x0600316B RID: 12651 RVA: 0x001979D9 File Offset: 0x00195BD9
	public static void IgnoreCollision(Collider collider1, Collider collider2, bool ignore = true)
	{
		Physics.IgnoreCollision(collider1, collider2, ignore);
		EFTPhysicsClass.smethod_0(collider1, collider2, ignore);
		EFTPhysicsClass.smethod_0(collider2, collider1, ignore);
	}

	// Token: 0x0600316C RID: 12652 RVA: 0x0033677C File Offset: 0x0033497C
	public static void smethod_0(Collider collider1, Collider collider2, bool ignore)
	{
		HashSet<Collider> hashSet = null;
		if (!EFTPhysicsClass.Dictionary_0.TryGetValue(collider1, out hashSet))
		{
			hashSet = new HashSet<Collider>();
			EFTPhysicsClass.Dictionary_0[collider1] = hashSet;
		}
		if (ignore)
		{
			hashSet.Add(collider2);
			return;
		}
		hashSet.Remove(collider2);
		if (hashSet.Count == 0)
		{
			EFTPhysicsClass.Dictionary_0.Remove(collider1);
		}
	}

	// Token: 0x0600316D RID: 12653 RVA: 0x003367D4 File Offset: 0x003349D4
	public static bool GetIgnoreCollision(Collider collider1, Collider collider2)
	{
		HashSet<Collider> hashSet = null;
		return EFTPhysicsClass.Dictionary_0.TryGetValue(collider1, out hashSet) && hashSet.Contains(collider2);
	}

	// Token: 0x0600316E RID: 12654 RVA: 0x001979F3 File Offset: 0x00195BF3
	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask)
	{
		EFTPhysicsClass.Class421.BeginOperation();
		bool result = Physics.Raycast(ray, out hitInfo, maxDistance, layerMask);
		EFTPhysicsClass.Class421.EndOperation();
		return result;
	}

	// Token: 0x0600316F RID: 12655 RVA: 0x00197A08 File Offset: 0x00195C08
	public static bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo, float maxDistance, int layerMask)
	{
		EFTPhysicsClass.Class421.BeginOperation();
		bool result = Physics.SphereCast(ray, radius, out hitInfo, maxDistance, layerMask);
		EFTPhysicsClass.Class421.EndOperation();
		return result;
	}

	// Token: 0x06003170 RID: 12656 RVA: 0x00197A1F File Offset: 0x00195C1F
	public static int OverlapSphereNonAlloc(Vector3 position, float radius, Collider[] results, [DefaultValue("AllLayers")] int layerMask, [DefaultValue("QueryTriggerInteraction.UseGlobal")] QueryTriggerInteraction queryTriggerInteraction)
	{
		EFTPhysicsClass.Class421.BeginOperation();
		int result = Physics.OverlapSphereNonAlloc(position, radius, results, layerMask, queryTriggerInteraction);
		EFTPhysicsClass.Class421.EndOperation();
		return result;
	}

	// Token: 0x06003171 RID: 12657 RVA: 0x00197A36 File Offset: 0x00195C36
	public static int OverlapBoxNonAlloc(Vector3 center, Vector3 halfExtents, Collider[] results, [DefaultValue("Quaternion.identity")] Quaternion orientation, [DefaultValue("AllLayers")] int layerMask, [DefaultValue("QueryTriggerInteraction.UseGlobal")] QueryTriggerInteraction queryTriggerInteraction)
	{
		EFTPhysicsClass.Class421.BeginOperation();
		int result = Physics.OverlapBoxNonAlloc(center, halfExtents, results, orientation, layerMask, queryTriggerInteraction);
		EFTPhysicsClass.Class421.EndOperation();
		return result;
	}

	// Token: 0x17000833 RID: 2099
	// (get) Token: 0x06003172 RID: 12658 RVA: 0x00197A4F File Offset: 0x00195C4F
	public static bool RebuildingStaticCollidersDetected
	{
		get
		{
			return EFTPhysicsClass.Class421.RebuildingStaticCollidersDetected;
		}
	}

	// Token: 0x06003173 RID: 12659 RVA: 0x00197A56 File Offset: 0x00195C56
	public static void FixedUpdate()
	{
		EFTPhysicsClass.SyncTransformsClass.FixedUpdate();
	}

	// Token: 0x06003174 RID: 12660 RVA: 0x00197A5D File Offset: 0x00195C5D
	public static void Update()
	{
		EFTPhysicsClass.SyncTransformsClass.Update();
		EFTPhysicsClass.GClass745.Update();
	}

	// Token: 0x06003175 RID: 12661 RVA: 0x003367FC File Offset: 0x003349FC
	public static bool LinecastInBothSides(Vector3 start, Vector3 end, out RaycastHit bestHit, out bool isForwardHit, LayerMask forwardLayerMask, LayerMask backwardLayerMask, RaycastHit[] raycastHits, Func<RaycastHit, bool> isHitIgnoredTest)
	{
		RaycastHit raycastHit = default(RaycastHit);
		bool flag = false;
		if (forwardLayerMask != 0)
		{
			flag = EFTPhysicsClass.Linecast(start, end, out raycastHit, forwardLayerMask, false, raycastHits, isHitIgnoredTest);
		}
		RaycastHit raycastHit2 = default(RaycastHit);
		bool flag2 = false;
		if (backwardLayerMask != 0)
		{
			flag2 = EFTPhysicsClass.LinecastPrecise(end, start, out raycastHit2, backwardLayerMask, true, raycastHits, isHitIgnoredTest);
		}
		bool result = false;
		isForwardHit = true;
		bestHit = default(RaycastHit);
		if (flag && flag2)
		{
			result = true;
			float distance = raycastHit.distance;
			float magnitude = (raycastHit2.point - start).magnitude;
			if (distance < magnitude)
			{
				isForwardHit = true;
				bestHit = raycastHit;
			}
			else
			{
				isForwardHit = false;
				bestHit = raycastHit2;
			}
		}
		else if (flag)
		{
			result = true;
			isForwardHit = true;
			bestHit = raycastHit;
		}
		else if (flag2)
		{
			result = true;
			isForwardHit = false;
			bestHit = raycastHit2;
		}
		return result;
	}

	// Token: 0x06003176 RID: 12662 RVA: 0x003368C8 File Offset: 0x00334AC8
	public static bool LinecastPrecise(Vector3 start, Vector3 end, out RaycastHit bestHit, LayerMask layerMask, bool reverseCheck, RaycastHit[] raycastHits, Func<RaycastHit, bool> isHitIgnoredTest)
	{
		if (!reverseCheck)
		{
			return EFTPhysicsClass.Linecast(start, end, out bestHit, layerMask, reverseCheck, raycastHits, isHitIgnoredTest);
		}
		bool result = false;
		bestHit = default(RaycastHit);
		Vector3 b = default(Vector3);
		Vector3 start2 = start;
		int num = 0;
		RaycastHit raycastHit;
		bool flag;
		while (num < 8 && (flag = EFTPhysicsClass.Linecast(start2, end, out raycastHit, layerMask, reverseCheck, raycastHits, isHitIgnoredTest)))
		{
			result = flag;
			bestHit = raycastHit;
			if (!(raycastHit.collider is MeshCollider))
			{
				break;
			}
			if (num == 0)
			{
				b = (end - start).normalized * 0.001f;
			}
			start2 = raycastHit.point + b;
			num++;
		}
		return result;
	}

	// Token: 0x06003177 RID: 12663 RVA: 0x00336964 File Offset: 0x00334B64
	public static bool Linecast(Vector3 start, Vector3 end, out RaycastHit bestHit, LayerMask layerMask, bool reverseCheck, RaycastHit[] raycastHits, Func<RaycastHit, bool> isHitIgnoredTest)
	{
		Vector3 direction = end - start;
		float magnitude = direction.magnitude;
		int num = Physics.RaycastNonAlloc(new Ray(start, direction), raycastHits, magnitude, layerMask);
		float num2 = reverseCheck ? float.MinValue : float.MaxValue;
		bestHit = default(RaycastHit);
		bool result = false;
		for (int i = 0; i < num; i++)
		{
			RaycastHit raycastHit = raycastHits[i];
			if ((isHitIgnoredTest == null || !isHitIgnoredTest(raycastHit)) && (reverseCheck ? (raycastHit.distance > num2) : (raycastHit.distance < num2)))
			{
				num2 = raycastHit.distance;
				bestHit = raycastHit;
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06003178 RID: 12664 RVA: 0x00336A10 File Offset: 0x00334C10
	public static bool Linecast(Vector3 start, Vector3 end, LayerMask layerMask, QueryTriggerInteraction queryTriggerInteraction, out RaycastHit hit)
	{
		Vector3 vector = end - start;
		return Physics.Raycast(new Ray(start, vector.normalized), out hit, vector.magnitude, layerMask, queryTriggerInteraction);
	}

	// Token: 0x06003179 RID: 12665 RVA: 0x00197A69 File Offset: 0x00195C69
	public static void SyncTransforms()
	{
		EFTPhysicsClass.SyncTransformsClass.SyncTransforms();
	}

	// Token: 0x0600317A RID: 12666 RVA: 0x00197A70 File Offset: 0x00195C70
	public static void ForceSyncTransforms()
	{
		EFTPhysicsClass.SyncTransformsClass.ForceSyncTransforms();
	}

	// Token: 0x0400271D RID: 10013
	[NonSerialized]
	public static Dictionary<Collider, HashSet<Collider>> Dictionary_0 = new Dictionary<Collider, HashSet<Collider>>();

	// Token: 0x0400271E RID: 10014
	[NonSerialized]
	public const int Int_0 = 8;

	// Token: 0x0400271F RID: 10015
	[NonSerialized]
	public const float Float_0 = 0.001f;

	// Token: 0x020023BE RID: 9150
	public class ColliderSync : MonoBehaviour
	{
		// Token: 0x060111FD RID: 70141 RVA: 0x00232078 File Offset: 0x00230278
		public void Assign(GClass742 searcher, BoxCollider collider)
		{
			this.gclass742_0 = searcher;
			this.boxCollider_0 = collider;
			if (base.gameObject.activeInHierarchy)
			{
				this.OnEnable();
			}
		}

		// Token: 0x060111FE RID: 70142 RVA: 0x00650AEC File Offset: 0x0064ECEC
		public void Sync()
		{
			int? num = this.nullable_0;
			if (num != null)
			{
				int valueOrDefault = num.GetValueOrDefault();
				GClass742 gclass = this.gclass742_0;
				if (gclass == null)
				{
					return;
				}
				gclass.SyncCollider(valueOrDefault, this.boxCollider_0);
			}
		}

		// Token: 0x060111FF RID: 70143 RVA: 0x00650B28 File Offset: 0x0064ED28
		public void OnEnable()
		{
			GClass742 gclass = this.gclass742_0;
			this.nullable_0 = ((gclass != null) ? gclass.RegisterCollider(this.boxCollider_0) : null);
		}

		// Token: 0x06011200 RID: 70144 RVA: 0x0023209B File Offset: 0x0023029B
		public void OnDisable()
		{
			GClass742 gclass = this.gclass742_0;
			if (gclass != null)
			{
				gclass.RemoveCollider(this.boxCollider_0);
			}
			this.nullable_0 = null;
		}

		// Token: 0x0400D53D RID: 54589
		private GClass742 gclass742_0;

		// Token: 0x0400D53E RID: 54590
		private BoxCollider boxCollider_0;

		// Token: 0x0400D53F RID: 54591
		private int? nullable_0;
	}

	// Token: 0x020023BF RID: 9151
	public abstract class Class421
	{
		// Token: 0x17002D01 RID: 11521
		// (get) Token: 0x06011202 RID: 70146 RVA: 0x002320C8 File Offset: 0x002302C8
		// (set) Token: 0x06011203 RID: 70147 RVA: 0x002320CF File Offset: 0x002302CF
		public static bool RebuildingStaticCollidersDetected { get; set; }

		// Token: 0x06011204 RID: 70148 RVA: 0x002320D7 File Offset: 0x002302D7
		static Class421()
		{
			EFTPhysicsClass.Class421.Stopwatch_0.Start();
		}

		// Token: 0x06011205 RID: 70149 RVA: 0x002320ED File Offset: 0x002302ED
		public static void BeginOperation()
		{
			EFTPhysicsClass.Class421.Long_1 = EFTPhysicsClass.Class421.Stopwatch_0.ElapsedTicks;
		}

		// Token: 0x06011206 RID: 70150 RVA: 0x002320FE File Offset: 0x002302FE
		public static void EndOperation()
		{
			if (EFTPhysicsClass.Class421.Stopwatch_0.ElapsedTicks - EFTPhysicsClass.Class421.Long_1 > 30000L)
			{
				EFTPhysicsClass.Class421.Int_1++;
				if (EFTPhysicsClass.Class421.Int_1 >= 100)
				{
					EFTPhysicsClass.Class421.RebuildingStaticCollidersDetected = true;
				}
			}
		}

		// Token: 0x06011207 RID: 70151 RVA: 0x00650B5C File Offset: 0x0064ED5C
		public static void smethod_0(long passed)
		{
			if (Time.time - EFTPhysicsClass.Class421.Float_1 >= 5f)
			{
				UnityEngine.Debug.Log("Possible physx is rebuilding static colliders tree: " + ((float)passed / 10000f).ToString());
				EFTPhysicsClass.Class421.Float_1 = Time.time;
			}
		}

		// Token: 0x0400D540 RID: 54592
		[NonSerialized]
		public const long Long_0 = 30000L;

		// Token: 0x0400D541 RID: 54593
		[NonSerialized]
		public const float Float_0 = 5f;

		// Token: 0x0400D542 RID: 54594
		[NonSerialized]
		public const int Int_0 = 100;

		// Token: 0x0400D543 RID: 54595
		[NonSerialized]
		public static Stopwatch Stopwatch_0 = new Stopwatch();

		// Token: 0x0400D544 RID: 54596
		[NonSerialized]
		public static long Long_1;

		// Token: 0x0400D545 RID: 54597
		[NonSerialized]
		public static float Float_1;

		// Token: 0x0400D546 RID: 54598
		[NonSerialized]
		public static int Int_1;

		// Token: 0x0400D547 RID: 54599
		[CompilerGenerated]
		[NonSerialized]
		public static bool Bool_0;
	}

	// Token: 0x020023C0 RID: 9152
	public abstract class SyncTransformsClass
	{
		// Token: 0x17002D02 RID: 11522
		// (get) Token: 0x06011208 RID: 70152 RVA: 0x00232136 File Offset: 0x00230336
		// (set) Token: 0x06011209 RID: 70153 RVA: 0x00232143 File Offset: 0x00230343
		public static bool UpdateControlledByUnity
		{
			get
			{
				return Physics.simulationMode != SimulationMode.Script;
			}
			set
			{
				Physics.simulationMode = (value ? SimulationMode.FixedUpdate : SimulationMode.Script);
			}
		}

		// Token: 0x17002D03 RID: 11523
		// (get) Token: 0x0601120A RID: 70154 RVA: 0x00232151 File Offset: 0x00230351
		// (set) Token: 0x0601120B RID: 70155 RVA: 0x00232158 File Offset: 0x00230358
		public static bool SyncTransformsControlledByUnity
		{
			get
			{
				return Physics.autoSyncTransforms;
			}
			set
			{
				Physics.autoSyncTransforms = value;
			}
		}

		// Token: 0x17002D04 RID: 11524
		// (get) Token: 0x0601120C RID: 70156 RVA: 0x00232160 File Offset: 0x00230360
		// (set) Token: 0x0601120D RID: 70157 RVA: 0x00232167 File Offset: 0x00230367
		public static bool UpdateEnabled
		{
			get
			{
				return EFTPhysicsClass.SyncTransformsClass.Bool_0;
			}
			set
			{
				EFTPhysicsClass.SyncTransformsClass.Bool_0 = value;
			}
		}

		// Token: 0x17002D05 RID: 11525
		// (get) Token: 0x0601120E RID: 70158 RVA: 0x0023216F File Offset: 0x0023036F
		// (set) Token: 0x0601120F RID: 70159 RVA: 0x00232176 File Offset: 0x00230376
		public static float Quality
		{
			get
			{
				return EFTPhysicsClass.SyncTransformsClass.Float_0;
			}
			set
			{
				EFTPhysicsClass.SyncTransformsClass.Float_0 = value;
			}
		}

		// Token: 0x17002D06 RID: 11526
		// (get) Token: 0x06011210 RID: 70160 RVA: 0x0023217E File Offset: 0x0023037E
		// (set) Token: 0x06011211 RID: 70161 RVA: 0x00232185 File Offset: 0x00230385
		public static int SmoothSimulationSamplesCount
		{
			get
			{
				return EFTPhysicsClass.SyncTransformsClass.Int_0;
			}
			set
			{
				EFTPhysicsClass.SyncTransformsClass.Int_0 = value;
				EFTPhysicsClass.SyncTransformsClass.Gclass828_0 = new GClass828(EFTPhysicsClass.SyncTransformsClass.Int_0);
			}
		}

		// Token: 0x17002D07 RID: 11527
		// (get) Token: 0x06011212 RID: 70162 RVA: 0x0023219C File Offset: 0x0023039C
		public static double SimulationAVGDeltaTime
		{
			get
			{
				return EFTPhysicsClass.SyncTransformsClass.Gclass828_0.Average;
			}
		}

		// Token: 0x17002D08 RID: 11528
		// (get) Token: 0x06011213 RID: 70163 RVA: 0x002321A8 File Offset: 0x002303A8
		public static bool Boolean_0
		{
			get
			{
				return Physics.simulationMode == SimulationMode.Script && EFTPhysicsClass.SyncTransformsClass.Bool_0;
			}
		}

		// Token: 0x06011214 RID: 70164 RVA: 0x002321B9 File Offset: 0x002303B9
		public static void smethod_0(float deltaTime)
		{
			if (EFTPhysicsClass.SyncTransformsClass.Boolean_0)
			{
				Physics.Simulate(deltaTime);
			}
		}

		// Token: 0x06011215 RID: 70165 RVA: 0x00650BA4 File Offset: 0x0064EDA4
		public static void smethod_1(float deltaTime)
		{
			EFTPhysicsClass.SyncTransformsClass.Gclass828_0.AddValue((double)deltaTime);
			if (EFTPhysicsClass.SyncTransformsClass.Boolean_0)
			{
				deltaTime = (float)EFTPhysicsClass.SyncTransformsClass.Gclass828_0.Average;
				if (deltaTime > EFTHardSettings.Instance.MaxSmoothPhysicsDeltaTime)
				{
					deltaTime = EFTHardSettings.Instance.MaxSmoothPhysicsDeltaTime;
				}
				Physics.Simulate(deltaTime);
			}
		}

		// Token: 0x06011216 RID: 70166 RVA: 0x002321C8 File Offset: 0x002303C8
		public static void FixedUpdate()
		{
			if (EFTPhysicsClass.SyncTransformsClass.UpdateMode == EFTPhysicsClass.SyncTransformsClass.UpdateModeType.FixedUpdate)
			{
				EFTPhysicsClass.SyncTransformsClass.smethod_0(Time.fixedDeltaTime);
			}
		}

		// Token: 0x06011217 RID: 70167 RVA: 0x002321DB File Offset: 0x002303DB
		public static void Update()
		{
			if (EFTPhysicsClass.SyncTransformsClass.UpdateMode == EFTPhysicsClass.SyncTransformsClass.UpdateModeType.Update)
			{
				EFTPhysicsClass.SyncTransformsClass.smethod_0(Time.deltaTime);
				return;
			}
			if (EFTPhysicsClass.SyncTransformsClass.UpdateMode == EFTPhysicsClass.SyncTransformsClass.UpdateModeType.QualityControl)
			{
				EFTPhysicsClass.SyncTransformsClass.smethod_2(Time.deltaTime);
				return;
			}
			if (EFTPhysicsClass.SyncTransformsClass.UpdateMode == EFTPhysicsClass.SyncTransformsClass.UpdateModeType.SmoothSimulate)
			{
				EFTPhysicsClass.SyncTransformsClass.smethod_1(Time.deltaTime);
			}
		}

		// Token: 0x06011218 RID: 70168 RVA: 0x00232215 File Offset: 0x00230415
		public static void SyncTransforms()
		{
			if (!Physics.autoSyncTransforms)
			{
				EFTPhysicsClass.SyncTransformsClass.ForceSyncTransforms();
			}
		}

		// Token: 0x06011219 RID: 70169 RVA: 0x00232223 File Offset: 0x00230423
		public static void ForceSyncTransforms()
		{
			Physics.SyncTransforms();
		}

		// Token: 0x0601121A RID: 70170 RVA: 0x0023222A File Offset: 0x0023042A
		public static void SetAVGSimulationDeltaTime(float time)
		{
			EFTPhysicsClass.SyncTransformsClass.Gclass828_0.SetAll((double)time);
		}

		// Token: 0x0601121B RID: 70171 RVA: 0x00650BF4 File Offset: 0x0064EDF4
		public static void smethod_2(float deltaTime)
		{
			float fixedDeltaTime = Time.fixedDeltaTime;
			int num = Mathf.RoundToInt(deltaTime / fixedDeltaTime * EFTPhysicsClass.SyncTransformsClass.Float_0);
			if (num < 1)
			{
				num = 1;
			}
			float deltaTime2 = deltaTime / (float)num;
			for (int i = 0; i < num; i++)
			{
				EFTPhysicsClass.SyncTransformsClass.smethod_0(deltaTime2);
			}
		}

		// Token: 0x0400D548 RID: 54600
		[NonSerialized]
		public static bool Bool_0;

		// Token: 0x0400D549 RID: 54601
		public static EFTPhysicsClass.SyncTransformsClass.UpdateModeType UpdateMode;

		// Token: 0x0400D54A RID: 54602
		[NonSerialized]
		public static float Float_0 = 1f;

		// Token: 0x0400D54B RID: 54603
		[NonSerialized]
		public static int Int_0 = 600;

		// Token: 0x0400D54C RID: 54604
		[NonSerialized]
		public static GClass828 Gclass828_0 = new GClass828(EFTPhysicsClass.SyncTransformsClass.Int_0);

		// Token: 0x02003931 RID: 14641
		public enum UpdateModeType
		{
			// Token: 0x04012688 RID: 75400
			FixedUpdate,
			// Token: 0x04012689 RID: 75401
			Update,
			// Token: 0x0401268A RID: 75402
			QualityControl,
			// Token: 0x0401268B RID: 75403
			SmoothSimulate
		}
	}

	// Token: 0x020023C1 RID: 9153
	public abstract class GClass745
	{
		// Token: 0x17002D09 RID: 11529
		// (get) Token: 0x0601121D RID: 70173 RVA: 0x0023225D File Offset: 0x0023045D
		// (set) Token: 0x0601121E RID: 70174 RVA: 0x00232264 File Offset: 0x00230464
		public static bool Enabled
		{
			get
			{
				return EFTPhysicsClass.GClass745.Bool_0;
			}
			set
			{
				EFTPhysicsClass.GClass745.Bool_0 = value;
				if (EFTPhysicsClass.GClass745.Bool_0)
				{
					EFTPhysicsClass.SyncTransformsClass.UpdateControlledByUnity = false;
					EFTPhysicsClass.SyncTransformsClass.UpdateEnabled = false;
					EFTPhysicsClass.SyncTransformsClass.Quality = 1f;
					EFTPhysicsClass.SyncTransformsClass.SyncTransformsControlledByUnity = false;
					EFTPhysicsClass.SyncTransformsClass.UpdateMode = EFTPhysicsClass.SyncTransformsClass.UpdateModeType.SmoothSimulate;
				}
			}
		}

		// Token: 0x0601121F RID: 70175 RVA: 0x00650C34 File Offset: 0x0064EE34
		public static void SupportRigidbody(Rigidbody rigidbody, float quality = 1f, GClass833 visibilityChecker = null)
		{
			if (!EFTPhysicsClass.GClass745.Bool_0)
			{
				return;
			}
			if (quality > EFTPhysicsClass.SyncTransformsClass.Quality)
			{
				EFTPhysicsClass.SyncTransformsClass.Quality = quality;
			}
			EFTPhysicsClass.GClass745.GStruct35 item = new EFTPhysicsClass.GClass745.GStruct35
			{
				rigidbody = rigidbody,
				visibilityChecker = visibilityChecker
			};
			EFTPhysicsClass.GClass745.List_0.Add(item);
			EFTPhysicsClass.GClass745.smethod_0();
		}

		// Token: 0x06011220 RID: 70176 RVA: 0x00650C84 File Offset: 0x0064EE84
		public static void UnsupportRigidbody(Rigidbody rigidbody)
		{
			if (!EFTPhysicsClass.GClass745.Bool_0)
			{
				return;
			}
			for (int i = 0; i < EFTPhysicsClass.GClass745.List_0.Count; i++)
			{
				if (EFTPhysicsClass.GClass745.List_0[i].rigidbody == rigidbody)
				{
					EFTPhysicsClass.GClass745.List_0.RemoveAt(i);
					IL_42:
					EFTPhysicsClass.GClass745.smethod_0();
					return;
				}
			}
			goto IL_42;
		}

		// Token: 0x06011221 RID: 70177 RVA: 0x00650CD8 File Offset: 0x0064EED8
		public static void smethod_0()
		{
			int num = 0;
			for (int i = EFTPhysicsClass.GClass745.List_0.Count - 1; i >= 0; i--)
			{
				EFTPhysicsClass.GClass745.GStruct35 gstruct = EFTPhysicsClass.GClass745.List_0[i];
				if (!(gstruct.rigidbody == null) && gstruct.rigidbody.gameObject.activeInHierarchy)
				{
					if (gstruct.visibilityChecker == null || gstruct.visibilityChecker.IsVisible)
					{
						num++;
					}
				}
				else
				{
					EFTPhysicsClass.GClass745.List_0.RemoveAt(i);
				}
			}
			EFTPhysicsClass.GClass745.smethod_1(num > 0);
			if (EFTPhysicsClass.GClass745.List_0.Count == 0)
			{
				EFTPhysicsClass.SyncTransformsClass.Quality = 0f;
			}
		}

		// Token: 0x06011222 RID: 70178 RVA: 0x00232295 File Offset: 0x00230495
		public static void smethod_1(bool enabled)
		{
			if (EFTPhysicsClass.SyncTransformsClass.UpdateEnabled != enabled)
			{
				EFTPhysicsClass.SyncTransformsClass.UpdateEnabled = enabled;
			}
		}

		// Token: 0x06011223 RID: 70179 RVA: 0x002322A5 File Offset: 0x002304A5
		public static void Update()
		{
			if (!EFTPhysicsClass.GClass745.Bool_0)
			{
				return;
			}
			EFTPhysicsClass.GClass745.smethod_0();
		}

		// Token: 0x0400D54D RID: 54605
		[NonSerialized]
		public const float Float_0 = 1f;

		// Token: 0x0400D54E RID: 54606
		[NonSerialized]
		public static List<EFTPhysicsClass.GClass745.GStruct35> List_0 = new List<EFTPhysicsClass.GClass745.GStruct35>(16);

		// Token: 0x0400D54F RID: 54607
		[NonSerialized]
		public static bool Bool_0;

		// Token: 0x02003932 RID: 14642
		public abstract class GClass746
		{
			// Token: 0x0401268C RID: 75404
			public const float Low = 0f;

			// Token: 0x0401268D RID: 75405
			public const float High = 1f;
		}

		// Token: 0x02003933 RID: 14643
		public struct GStruct35
		{
			// Token: 0x0401268E RID: 75406
			public Rigidbody rigidbody;

			// Token: 0x0401268F RID: 75407
			public GClass833 visibilityChecker;
		}
	}

	// Token: 0x020023C2 RID: 9154
	public abstract class GClass747
	{
		// Token: 0x06011225 RID: 70181 RVA: 0x002322C2 File Offset: 0x002304C2
		public static int smethod_0(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Collider[] results, Quaternion orientation, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return physicsScene.OverlapBox(center, halfExtents, results, orientation, mask, queryTriggerInteraction);
		}

		// Token: 0x06011226 RID: 70182 RVA: 0x002322D4 File Offset: 0x002304D4
		public static int smethod_1(PhysicsScene physicsScene, Vector3 position, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return physicsScene.OverlapSphere(position, radius, results, layerMask, queryTriggerInteraction);
		}

		// Token: 0x06011227 RID: 70183 RVA: 0x00650D70 File Offset: 0x0064EF70
		[return: TupleElementNames(new string[]
		{
			"scene",
			"physicsScene"
		})]
		public static ValueTuple<Scene, PhysicsScene> smethod_2(string sceneName)
		{
			CreateSceneParameters parameters = new CreateSceneParameters(LocalPhysicsMode.Physics3D);
			Scene scene = SceneManager.CreateScene(sceneName, parameters);
			PhysicsScene physicsScene = scene.GetPhysicsScene();
			return new ValueTuple<Scene, PhysicsScene>(scene, physicsScene);
		}

		// Token: 0x06011228 RID: 70184 RVA: 0x00650D9C File Offset: 0x0064EF9C
		public static void Create()
		{
			foreach (EFTPhysicsClass.GClass747.GClass749 gclass in EFTPhysicsClass.GClass747.List_0)
			{
				gclass.Create();
			}
		}

		// Token: 0x06011229 RID: 70185 RVA: 0x00650DEC File Offset: 0x0064EFEC
		public static EFTPhysicsClass.GClass747.GClass748 OverlapBoxAsync(EFTPhysicsClass.GClass747.EWorldType worldTypeMask, Vector3 center, Vector3 halfExtents, Collider[][] buffers, Quaternion orientation, int mask, QueryTriggerInteraction queryTriggerInteraction, EFTPhysicsClass.GClass747.GClass748 complete)
		{
			if (EFTPhysicsClass.GClass747.List_0.Count == 0)
			{
				return EFTPhysicsClass.GClass747.GClass748.EmptyComplete;
			}
			complete.Reset();
			for (int i = 0; i < EFTPhysicsClass.GClass747.List_0.Count; i++)
			{
				EFTPhysicsClass.GClass747.GClass749 gclass = EFTPhysicsClass.GClass747.List_0[i];
				if (gclass.CanBeUsed(worldTypeMask, mask))
				{
					int totalWorldsCount = complete.TotalWorldsCount;
					complete.TotalWorldsCount++;
					gclass.OverlapBoxNonAllocAsync(totalWorldsCount, center, halfExtents, buffers[totalWorldsCount], orientation, mask, queryTriggerInteraction, complete);
				}
			}
			if (complete.TotalWorldsCount != 0)
			{
				return complete;
			}
			return EFTPhysicsClass.GClass747.GClass748.EmptyComplete;
		}

		// Token: 0x0601122A RID: 70186 RVA: 0x00650E7C File Offset: 0x0064F07C
		public static int OverlapBoxNonAlloc(EFTPhysicsClass.GClass747.EWorldType worldTypeMask, Vector3 center, Vector3 halfExtents, Collider[] results, Collider[] tempBuffer, Quaternion orientation, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			int num = 0;
			int num2 = 0;
			bool flag = worldTypeMask != (EFTPhysicsClass.GClass747.EWorldType)0 && (worldTypeMask & worldTypeMask - 1) == (EFTPhysicsClass.GClass747.EWorldType)0;
			for (int i = 0; i < EFTPhysicsClass.GClass747.List_0.Count; i++)
			{
				EFTPhysicsClass.GClass747.GClass749 gclass = EFTPhysicsClass.GClass747.List_0[i];
				if (gclass.CanBeUsed(worldTypeMask, mask))
				{
					Collider[] results2 = flag ? results : tempBuffer;
					int num3 = gclass.OverlapBoxNonAlloc(center, halfExtents, results2, orientation, mask, queryTriggerInteraction);
					num += num3;
					if (!flag)
					{
						for (int j = 0; j < num3; j++)
						{
							results[num2] = tempBuffer[j];
							num2++;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x0601122B RID: 70187 RVA: 0x00650F10 File Offset: 0x0064F110
		public static int OverlapSphereNonAlloc(EFTPhysicsClass.GClass747.EWorldType worldTypeMask, Vector3 position, float radius, Collider[] results, Collider[] tempBuffer, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			int num = 0;
			int num2 = 0;
			bool flag = worldTypeMask != (EFTPhysicsClass.GClass747.EWorldType)0 && (worldTypeMask & worldTypeMask - 1) == (EFTPhysicsClass.GClass747.EWorldType)0;
			for (int i = 0; i < EFTPhysicsClass.GClass747.List_0.Count; i++)
			{
				EFTPhysicsClass.GClass747.GClass749 gclass = EFTPhysicsClass.GClass747.List_0[i];
				if (gclass.CanBeUsed(worldTypeMask, layerMask))
				{
					Collider[] results2 = flag ? results : tempBuffer;
					int num3 = gclass.OverlapSphereNonAlloc(position, radius, results2, layerMask, queryTriggerInteraction);
					num += num3;
					if (!flag)
					{
						for (int j = 0; j < num3; j++)
						{
							results[num2] = tempBuffer[j];
							num2++;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x0400D550 RID: 54608
		public static EFTPhysicsClass.GClass747.GClass750 Default = new EFTPhysicsClass.GClass747.GClass750();

		// Token: 0x0400D551 RID: 54609
		public static EFTPhysicsClass.GClass747.GClass752 VolumePropagationAndEnvironmentSwitcherTriggers = new EFTPhysicsClass.GClass747.GClass752();

		// Token: 0x0400D552 RID: 54610
		public static EFTPhysicsClass.GClass747.GClass751 DisablerCullingObjectTriggers = new EFTPhysicsClass.GClass747.GClass751();

		// Token: 0x0400D553 RID: 54611
		[NonSerialized]
		public static List<EFTPhysicsClass.GClass747.GClass749> List_0 = new List<EFTPhysicsClass.GClass747.GClass749>
		{
			EFTPhysicsClass.GClass747.Default,
			EFTPhysicsClass.GClass747.VolumePropagationAndEnvironmentSwitcherTriggers,
			EFTPhysicsClass.GClass747.DisablerCullingObjectTriggers
		};

		// Token: 0x02003934 RID: 14644
		[Flags]
		public enum EWorldType
		{
			// Token: 0x04012691 RID: 75409
			Default = 2,
			// Token: 0x04012692 RID: 75410
			VolumePropagationAndEnvironmentSwitcherTriggers = 4,
			// Token: 0x04012693 RID: 75411
			DisablerCullingObjectTriggers = 8
		}

		// Token: 0x02003935 RID: 14645
		public class GClass748
		{
			// Token: 0x060159FD RID: 88573 RVA: 0x00721274 File Offset: 0x0071F474
			public void OneWorldCompleteCallback(int index, int count)
			{
				this.Int_0++;
				if (count > 0)
				{
					Array.Copy(this.Buffers[index], 0, this.Results, this.Count, count);
					this.Count += count;
				}
				if (this.Int_0 == this.TotalWorldsCount)
				{
					this.IsComplete = true;
				}
			}

			// Token: 0x060159FE RID: 88574 RVA: 0x00263742 File Offset: 0x00261942
			public void Reset()
			{
				this.TotalWorldsCount = 0;
				this.Int_0 = 0;
				this.Count = 0;
				this.IsComplete = false;
			}

			// Token: 0x04012694 RID: 75412
			public static readonly EFTPhysicsClass.GClass747.GClass748 EmptyComplete = new EFTPhysicsClass.GClass747.GClass748
			{
				IsComplete = true,
				Count = 0
			};

			// Token: 0x04012695 RID: 75413
			public Collider[] Results;

			// Token: 0x04012696 RID: 75414
			public Collider[][] Buffers;

			// Token: 0x04012697 RID: 75415
			public bool IsComplete;

			// Token: 0x04012698 RID: 75416
			public int TotalWorldsCount;

			// Token: 0x04012699 RID: 75417
			public int Count;

			// Token: 0x0401269A RID: 75418
			[NonSerialized]
			public int Int_0;
		}

		// Token: 0x02003936 RID: 14646
		public class GClass750 : EFTPhysicsClass.GClass747.GClass749
		{
			// Token: 0x06015A01 RID: 88577 RVA: 0x00263782 File Offset: 0x00261982
			public GClass750() : base(EFTPhysicsClass.GClass747.EWorldType.Default)
			{
				base.IsCreated = true;
				this.PhysicsScene_0 = Physics.defaultPhysicsScene;
			}

			// Token: 0x06015A02 RID: 88578 RVA: 0x0026379D File Offset: 0x0026199D
			public override void Create()
			{
			}

			// Token: 0x06015A03 RID: 88579 RVA: 0x0026379F File Offset: 0x0026199F
			public override bool IsSupportingMask(int mask)
			{
				return true;
			}

			// Token: 0x06015A04 RID: 88580 RVA: 0x002637A2 File Offset: 0x002619A2
			public override void ExtractGameObjectsToPhysicsScene()
			{
			}
		}

		// Token: 0x02003937 RID: 14647
		public class GClass751 : EFTPhysicsClass.GClass747.GClass749
		{
			// Token: 0x06015A05 RID: 88581 RVA: 0x002637A4 File Offset: 0x002619A4
			public GClass751() : base(EFTPhysicsClass.GClass747.EWorldType.DisablerCullingObjectTriggers)
			{
			}

			// Token: 0x06015A06 RID: 88582 RVA: 0x002637AD File Offset: 0x002619AD
			public override bool IsSupportingMask(int mask)
			{
				return (mask & LayerMaskClass.DisablerCullingObjectLayerMask) != 0;
			}

			// Token: 0x06015A07 RID: 88583 RVA: 0x007212D4 File Offset: 0x0071F4D4
			public override void ExtractGameObjectsToPhysicsScene()
			{
				ColliderReporter[] array = GClass870.FindUnityObjectsOfType<ColliderReporter>();
				for (int i = 0; i < array.Length; i++)
				{
					GameObject gameObject = array[i].gameObject;
					if (gameObject.layer == LayerMaskClass.DisablerCullingObjectLayer)
					{
						base.method_1(gameObject, false);
					}
				}
				this.Scene_0.name = this.Scene_0.name + " (" + this.Scene_0.rootCount.ToString() + ")";
			}
		}

		// Token: 0x02003938 RID: 14648
		public class GClass752 : EFTPhysicsClass.GClass747.GClass749
		{
			// Token: 0x06015A08 RID: 88584 RVA: 0x002637B9 File Offset: 0x002619B9
			public GClass752() : base(EFTPhysicsClass.GClass747.EWorldType.VolumePropagationAndEnvironmentSwitcherTriggers)
			{
			}

			// Token: 0x06015A09 RID: 88585 RVA: 0x002637C2 File Offset: 0x002619C2
			public override bool IsSupportingMask(int mask)
			{
				return (mask & LayerMaskClass.TriggersMask) != 0;
			}

			// Token: 0x06015A0A RID: 88586 RVA: 0x00721348 File Offset: 0x0071F548
			public override void ExtractGameObjectsToPhysicsScene()
			{
				this.method_2(GClass870.FindUnityObjectsOfType<MoveObjectsToAdditionalPhysSceneMarker>(), false);
				this.method_2(GClass870.FindUnityObjectsOfType<SpatialAudioRoom>(), true);
				this.Scene_0.name = this.Scene_0.name + " (" + this.Scene_0.rootCount.ToString() + ")";
			}

			// Token: 0x06015A0B RID: 88587 RVA: 0x007213A0 File Offset: 0x0071F5A0
			[CompilerGenerated]
			public void method_2(IEnumerable<Component> betterPropagationVolumes1, bool moveWithChild = false)
			{
				foreach (Component component in betterPropagationVolumes1)
				{
					base.method_1(component.gameObject, moveWithChild);
				}
			}
		}

		// Token: 0x02003939 RID: 14649
		public abstract class GClass749
		{
			// Token: 0x17003528 RID: 13608
			// (get) Token: 0x06015A0C RID: 88588 RVA: 0x002637D3 File Offset: 0x002619D3
			// (set) Token: 0x06015A0D RID: 88589 RVA: 0x002637DB File Offset: 0x002619DB
			public bool IsCreated { get; set; }

			// Token: 0x17003529 RID: 13609
			// (get) Token: 0x06015A0E RID: 88590 RVA: 0x002637E4 File Offset: 0x002619E4
			// (set) Token: 0x06015A0F RID: 88591 RVA: 0x002637EC File Offset: 0x002619EC
			public EFTPhysicsClass.GClass747.EWorldType WorldType { get; set; }

			// Token: 0x1700352A RID: 13610
			// (get) Token: 0x06015A10 RID: 88592 RVA: 0x002637F5 File Offset: 0x002619F5
			// (set) Token: 0x06015A11 RID: 88593 RVA: 0x002637FD File Offset: 0x002619FD
			public string Name { get; set; }

			// Token: 0x06015A12 RID: 88594 RVA: 0x007213F0 File Offset: 0x0071F5F0
			public GClass749(EFTPhysicsClass.GClass747.EWorldType worldType)
			{
				this.WorldType = worldType;
				this.Name = this.WorldType.ToString();
			}

			// Token: 0x06015A13 RID: 88595
			public abstract bool IsSupportingMask(int mask);

			// Token: 0x06015A14 RID: 88596 RVA: 0x00263806 File Offset: 0x00261A06
			public bool CanBeUsed(EFTPhysicsClass.GClass747.EWorldType worldTypeMask, int castMask)
			{
				return this.IsCreated && (worldTypeMask & this.WorldType) != (EFTPhysicsClass.GClass747.EWorldType)0 && this.IsSupportingMask(castMask);
			}

			// Token: 0x06015A15 RID: 88597 RVA: 0x00721430 File Offset: 0x0071F630
			public virtual void Create()
			{
				this.List_0.Add(new GClass742());
				ValueTuple<Scene, PhysicsScene> valueTuple = EFTPhysicsClass.GClass747.smethod_2("PhysicsWorld_" + this.Name);
				this.Scene_0 = valueTuple.Item1;
				this.PhysicsScene_0 = valueTuple.Item2;
				this.ExtractGameObjectsToPhysicsScene();
				SceneManager.sceneUnloaded += this.method_0;
				this.IsCreated = true;
			}

			// Token: 0x06015A16 RID: 88598 RVA: 0x0072149C File Offset: 0x0071F69C
			public void method_0(Scene scene)
			{
				if (scene == this.Scene_0)
				{
					this.IsCreated = false;
					foreach (GClass742 gclass in this.List_0)
					{
						gclass.Dispose();
					}
					this.List_0.Clear();
					SceneManager.sceneUnloaded -= this.method_0;
				}
			}

			// Token: 0x06015A17 RID: 88599
			public abstract void ExtractGameObjectsToPhysicsScene();

			// Token: 0x06015A18 RID: 88600 RVA: 0x00721520 File Offset: 0x0071F720
			public void method_1(GameObject target, bool moveWithChild = false)
			{
				Transform parent = target.transform.parent;
				Scene scene = target.scene;
				if (scene == this.Scene_0)
				{
					return;
				}
				string fullPath = target.transform.GetFullPath(true);
				target.transform.SetParent(null);
				SceneManager.MoveGameObjectToScene(target, this.Scene_0);
				GameObject gameObject = new GameObject(target.name + " (moved to " + this.Name + " physics world)");
				gameObject.transform.SetParent(null);
				SceneManager.MoveGameObjectToScene(gameObject, scene);
				gameObject.transform.parent = parent;
				gameObject.transform.SetPositionAndRotation(target.transform.position, target.transform.rotation);
				gameObject.transform.localScale = target.transform.localScale;
				int num = 0;
				while (num < target.transform.childCount && !moveWithChild)
				{
					Transform child = target.transform.GetChild(num);
					child.transform.SetParent(null);
					SceneManager.MoveGameObjectToScene(child.gameObject, scene);
					child.transform.parent = gameObject.transform;
					num++;
				}
				target.name = fullPath;
				MirrorTransformChanges mirrorTransformChanges = null;
				if (target.CompareTag("DynamicCollider"))
				{
					mirrorTransformChanges = target.AddComponent<MirrorTransformChanges>();
					mirrorTransformChanges.RoleModel = gameObject.transform;
				}
				List<EFTPhysicsClass.ColliderSync> list = new List<EFTPhysicsClass.ColliderSync>();
				foreach (BoxCollider boxCollider in target.GetComponentsInChildren<BoxCollider>())
				{
					EFTPhysicsClass.ColliderSync colliderSync = boxCollider.gameObject.AddComponent<EFTPhysicsClass.ColliderSync>();
					if (this.List_0[this.Int_0].HaveCriticalTriggersCount)
					{
						this.List_0.Add(new GClass742());
						this.Int_0++;
					}
					colliderSync.Assign(this.List_0[this.Int_0], boxCollider);
					list.Add(colliderSync);
				}
				if (mirrorTransformChanges != null)
				{
					mirrorTransformChanges.colliderSyncInPhysics = list.ToArray();
				}
			}

			// Token: 0x06015A19 RID: 88601 RVA: 0x00263823 File Offset: 0x00261A23
			public int OverlapBoxNonAlloc(Vector3 center, Vector3 halfExtents, Collider[] results, Quaternion orientation, int mask, QueryTriggerInteraction queryTriggerInteraction)
			{
				if (!this.IsCreated)
				{
					UnityEngine.Debug.LogErrorFormat("World {0} not created", new object[]
					{
						this.Name
					});
					return 0;
				}
				return EFTPhysicsClass.GClass747.smethod_0(this.PhysicsScene_0, center, halfExtents, results, orientation, mask, queryTriggerInteraction);
			}

			// Token: 0x06015A1A RID: 88602 RVA: 0x00721714 File Offset: 0x0071F914
			public void OverlapBoxNonAllocAsync(int index, Vector3 center, Vector3 halfExtents, Collider[] results, Quaternion orientation, int mask, QueryTriggerInteraction queryTriggerInteraction, EFTPhysicsClass.GClass747.GClass748 asyncData)
			{
				if (!this.IsCreated)
				{
					UnityEngine.Debug.LogErrorFormat("World {0} not created", new object[]
					{
						this.Name
					});
					asyncData.OneWorldCompleteCallback(index, 0);
					return;
				}
				if (this.List_0.Count == 0)
				{
					int count = this.OverlapBoxNonAlloc(center, halfExtents, results, orientation, mask, queryTriggerInteraction);
					asyncData.OneWorldCompleteCallback(index, count);
					return;
				}
				foreach (GClass742 gclass in this.List_0)
				{
					gclass.BoxOverlap(index, center, halfExtents, orientation, results, mask, queryTriggerInteraction, asyncData);
				}
			}

			// Token: 0x06015A1B RID: 88603 RVA: 0x0026385C File Offset: 0x00261A5C
			public int OverlapSphereNonAlloc(Vector3 position, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
			{
				if (!this.IsCreated)
				{
					UnityEngine.Debug.LogErrorFormat("World {0} not created", new object[]
					{
						this.Name
					});
					return 0;
				}
				return EFTPhysicsClass.GClass747.smethod_1(this.PhysicsScene_0, position, radius, results, layerMask, queryTriggerInteraction);
			}

			// Token: 0x06015A1C RID: 88604 RVA: 0x00263893 File Offset: 0x00261A93
			public int RaycastNonAlloc(Ray ray, RaycastHit[] results, [DefaultValue("Mathf.Infinity")] float maxDistance, [DefaultValue("DefaultRaycastLayers")] int layerMask, [DefaultValue("QueryTriggerInteraction.UseGlobal")] QueryTriggerInteraction queryTriggerInteraction)
			{
				return this.PhysicsScene_0.Raycast(ray.origin, ray.direction, results, maxDistance, layerMask, queryTriggerInteraction);
			}

			// Token: 0x0401269B RID: 75419
			[NonSerialized]
			public Scene Scene_0;

			// Token: 0x0401269C RID: 75420
			[NonSerialized]
			public PhysicsScene PhysicsScene_0;

			// Token: 0x0401269D RID: 75421
			[NonSerialized]
			public List<GClass742> List_0 = new List<GClass742>();

			// Token: 0x0401269E RID: 75422
			[NonSerialized]
			public int Int_0;

			// Token: 0x0401269F RID: 75423
			[CompilerGenerated]
			[NonSerialized]
			public bool Bool_0;

			// Token: 0x040126A0 RID: 75424
			[CompilerGenerated]
			[NonSerialized]
			public EFTPhysicsClass.GClass747.EWorldType EworldType_0;

			// Token: 0x040126A1 RID: 75425
			[CompilerGenerated]
			[NonSerialized]
			public string String_0;
		}
	}
}
