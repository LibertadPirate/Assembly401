using System;
using System.Collections;
using System.Runtime.CompilerServices;
using EFT.WeaponMounting;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x020015DE RID: 5598
public class GClass2666 : IDisposable
{
	// Token: 0x0600B156 RID: 45398 RVA: 0x005158C0 File Offset: 0x00513AC0
	public GClass2666(IMountingPointDetectionSettings pointDetectionSettings, WeaponMountingView view)
	{
		this.ImountingPointDetectionSettings_0 = pointDetectionSettings;
		this.WeaponMountingView_0 = view;
		this.Transform_0 = view.GridRoot;
		this.LayerMask_0 = (LayerMaskClass.HighPolyWithTerrainMask | LayerMaskClass.TransparentLayerMask);
		this.LayerMask_1 = (LayerMaskClass.TerrainLowPoly | 1 << LayerMaskClass.DoorLayer);
		int num = Mathf.Max(this.ImountingPointDetectionSettings_0.SecondCheckVerticalGridSizeStepsAmount, Mathf.Max(this.ImountingPointDetectionSettings_0.HorizontalGridStepsAmount, this.ImountingPointDetectionSettings_0.VerticalGridStepsAmount));
		this.NativeArray_0 = new NativeArray<RaycastHit>(num + 1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.NativeArray_1 = new NativeArray<RaycastCommand>(num + 1, Allocator.Persistent, NativeArrayOptions.ClearMemory);
	}

	// Token: 0x0600B157 RID: 45399 RVA: 0x001EDCBD File Offset: 0x001EBEBD
	public void CancelFindingPoint()
	{
		this.WeaponMountingView_0.StopAllCoroutines();
		this.JobHandle_0.Complete();
	}

	// Token: 0x0600B158 RID: 45400 RVA: 0x0051597C File Offset: 0x00513B7C
	public void FindMountingPointProne(float yaw, float distance, float bipodHeight, float currentPitch)
	{
		this.CancelFindingPoint();
		this.Transform_0.eulerAngles = Vector3.up * yaw + Vector3.right * currentPitch;
		this.Vector3_1 = this.Transform_0.forward;
		float maxDistance = Mathf.Min(0.4f, bipodHeight * 2f);
		RaycastHit raycastHit;
		if (Physics.CheckSphere(this.Transform_0.position + this.Vector3_1 * distance, 0.2f, this.LayerMask_1) || !Physics.Raycast(this.Transform_0.position + this.Vector3_1 * distance, -this.Transform_0.up, out raycastHit, maxDistance, this.LayerMask_1))
		{
			this.method_2();
			return;
		}
		if (raycastHit.distance != 0f && Vector3.Dot(raycastHit.normal, this.Transform_0.up) >= this.ImountingPointDetectionSettings_0.MaxProneMountAngleDotDelta)
		{
			this.method_0(new MountPointData(raycastHit.point + raycastHit.normal * this.ImountingPointDetectionSettings_0.PointHorizontalMountOffset, this.Vector3_1, EMountSideDirection.Forward));
			return;
		}
		this.method_2();
	}

	// Token: 0x0600B159 RID: 45401 RVA: 0x00515AC8 File Offset: 0x00513CC8
	public void FindMountingPoint(float yaw, float baseHeight, float horizontalHeightOffset, float verticalHeightOffset, bool canMountVertically)
	{
		this.CancelFindingPoint();
		this.Bool_0 = canMountVertically;
		this.Float_0 = baseHeight;
		this.Float_1 = horizontalHeightOffset;
		this.Float_2 = verticalHeightOffset;
		this.Transform_0.rotation = this.WeaponMountingView_0.transform.rotation;
		this.Transform_0.eulerAngles = Vector3.up * yaw;
		this.Vector3_0 = this.Transform_0.position;
		this.Vector3_1 = this.Transform_0.forward;
		this.Vector3_2 = this.Transform_0.right;
		this.WeaponMountingView_0.StartCoroutine(this.method_3());
	}

	// Token: 0x0600B15A RID: 45402 RVA: 0x001EDCD5 File Offset: 0x001EBED5
	public void method_0(MountPointData pointData)
	{
		this.CancelFindingPoint();
		Action<MountPointData> onMountingPointFound = this.OnMountingPointFound;
		if (onMountingPointFound == null)
		{
			return;
		}
		onMountingPointFound(pointData);
	}

	// Token: 0x0600B15B RID: 45403 RVA: 0x001EDCEE File Offset: 0x001EBEEE
	public void method_1(MountPointData pointData)
	{
		this.CancelFindingPoint();
		Action<MountPointData> onMountingPointFound = this.OnMountingPointFound;
		if (onMountingPointFound == null)
		{
			return;
		}
		onMountingPointFound(pointData);
	}

	// Token: 0x0600B15C RID: 45404 RVA: 0x001EDD07 File Offset: 0x001EBF07
	public void method_2()
	{
		this.CancelFindingPoint();
		Action onNoPointFound = this.OnNoPointFound;
		if (onNoPointFound == null)
		{
			return;
		}
		onNoPointFound();
	}

	// Token: 0x0600B15D RID: 45405 RVA: 0x001EDD1F File Offset: 0x001EBF1F
	public IEnumerator method_3()
	{
		Vector3 a = Vector3.negativeInfinity;
		RaycastHit raycastHit = default(RaycastHit);
		Vector3 vector3_ = this.Vector3_0;
		vector3_.y -= this.Float_0;
		float num = Mathf.Clamp(vector3_.y + this.ImountingPointDetectionSettings_0.VerticalGridSize / 2f, this.ImountingPointDetectionSettings_0.GridMinHeight + this.Float_1, this.ImountingPointDetectionSettings_0.GridMaxHeight + this.Float_1);
		float num2 = Mathf.Clamp(vector3_.y - this.ImountingPointDetectionSettings_0.VerticalGridSize / 2f, this.ImountingPointDetectionSettings_0.GridMinHeight + this.Float_1, this.ImountingPointDetectionSettings_0.GridMaxHeight + this.Float_1);
		float gridSize = Mathf.Abs(num - num2) + Mathf.Abs(this.Float_1 / 2f);
		vector3_.y = this.Float_0 + num;
		yield return this.WeaponMountingView_0.StartCoroutine(this.method_6(Vector3.down, this.Vector3_1, vector3_, gridSize, this.ImountingPointDetectionSettings_0.VerticalGridStepsAmount, this.ImountingPointDetectionSettings_0.RaycastDistance, this.ImountingPointDetectionSettings_0.MaxFramesForRaycast, this.LayerMask_0));
		float num3 = float.MaxValue;
		int num4 = 0;
		for (int i = 0; i < this.ImountingPointDetectionSettings_0.VerticalGridStepsAmount; i++)
		{
			RaycastHit raycastHit2 = this.NativeArray_0[i];
			bool flag = i == 0 || (i > 0 && (!this.NativeArray_0[i - 1].collider || this.NativeArray_0[i - 1].distance > this.ImountingPointDetectionSettings_0.EdgeDetectionDistance));
			float num5 = raycastHit2.collider ? Mathf.Abs(raycastHit2.point.y - this.Vector3_0.y) : float.MaxValue;
			if (raycastHit2.collider != null && raycastHit2.distance <= this.ImountingPointDetectionSettings_0.EdgeDetectionDistance && ((flag && num3 > num5) || (raycastHit.distance - raycastHit2.distance > this.ImountingPointDetectionSettings_0.EdgeDetectionDistance * 0.2f && num4 == i - 1)))
			{
				a = raycastHit2.point;
				raycastHit = raycastHit2;
				num3 = num5;
				num4 = i;
			}
		}
		Vector3 vector3_2 = this.Vector3_1;
		if (!a.Equals(Vector3.negativeInfinity) && !Physics.Raycast(a + Vector3.up * this.ImountingPointDetectionSettings_0.SecondCheckVerticalGridOffset, vector3_2, this.ImountingPointDetectionSettings_0.SecondCheckVerticalGridSize, this.LayerMask_0))
		{
			Vector3 startPos = a + Vector3.up * this.ImountingPointDetectionSettings_0.SecondCheckVerticalGridOffset;
			yield return this.WeaponMountingView_0.StartCoroutine(this.method_6(vector3_2, Vector3.down, startPos, this.ImountingPointDetectionSettings_0.SecondCheckVerticalGridSize, this.ImountingPointDetectionSettings_0.SecondCheckVerticalGridSizeStepsAmount, this.ImountingPointDetectionSettings_0.SecondCheckVerticalDistance, this.ImountingPointDetectionSettings_0.MaxFramesForRaycast, this.LayerMask_0));
			a = Vector3.negativeInfinity;
			for (int j = 0; j < this.ImountingPointDetectionSettings_0.SecondCheckVerticalGridSizeStepsAmount; j++)
			{
				RaycastHit raycastHit3 = this.NativeArray_0[j];
				if (!(raycastHit3.point == Vector3.zero))
				{
					if (raycastHit3.distance == 0f)
					{
						a = Vector3.negativeInfinity;
						IL_477:
						if (!a.Equals(Vector3.negativeInfinity))
						{
							this.method_0(new MountPointData(a + Vector3.up * this.ImountingPointDetectionSettings_0.PointHorizontalMountOffset, -raycastHit.normal, EMountSideDirection.Forward));
						}
						else if (this.Bool_0)
						{
							this.WeaponMountingView_0.StartCoroutine(this.method_4());
						}
						yield break;
					}
					if (raycastHit3.point.y > raycastHit.point.y && raycastHit3.point.y > a.y && Vector3.Dot(raycastHit3.normal, Vector3.up) >= this.ImountingPointDetectionSettings_0.MaxHorizontalMountAngleDotDelta)
					{
						a = raycastHit3.point;
					}
				}
			}
			goto IL_477;
		}
		if (this.Bool_0)
		{
			this.WeaponMountingView_0.StartCoroutine(this.method_4());
		}
		yield break;
	}

	// Token: 0x0600B15E RID: 45406 RVA: 0x001EDD2E File Offset: 0x001EBF2E
	public IEnumerator method_4()
	{
		LayerMask mask = this.LayerMask_0;
		this.Bool_1 = false;
		float num = Mathf.Clamp(this.Vector3_0.y - this.Float_0, this.ImountingPointDetectionSettings_0.GridMinHeight + this.Float_2, this.ImountingPointDetectionSettings_0.GridMaxHeight + this.Float_2 - this.ImountingPointDetectionSettings_0.HorizontalGridFromTopOffset);
		this.Vector3_0.y = this.Float_0 + num;
		Vector3 horizontalGridStartPos = this.Vector3_0 + this.Vector3_2 * this.ImountingPointDetectionSettings_0.HorizontalGridSize / 2f;
		GClass2666.Class2141 @class = new GClass2666.Class2141(this.WeaponMountingView_0, this.method_5(horizontalGridStartPos, mask, this.ImountingPointDetectionSettings_0.MaxFramesForRaycast / 2));
		yield return @class.Coroutine;
		if (this.Bool_1)
		{
			yield break;
		}
		mask = this.LayerMask_1;
		GClass2666.Class2141 class2 = new GClass2666.Class2141(this.WeaponMountingView_0, this.method_5(horizontalGridStartPos, mask, this.ImountingPointDetectionSettings_0.MaxFramesForRaycast / 2 + 1));
		yield return class2.Coroutine;
		if (!this.Bool_1)
		{
			this.method_2();
		}
		yield break;
	}

	// Token: 0x0600B15F RID: 45407 RVA: 0x001EDD3D File Offset: 0x001EBF3D
	public IEnumerator method_5(Vector3 horizontalGridStartPos, int detectionLayer, int framesForRaycast)
	{
		GClass2666.Class2143 @class = new GClass2666.Class2143(0);
		@class.gclass2666_0 = this;
		@class.horizontalGridStartPos = horizontalGridStartPos;
		@class.detectionLayer = detectionLayer;
		@class.framesForRaycast = framesForRaycast;
		return @class;
	}

	// Token: 0x0600B160 RID: 45408 RVA: 0x00515B70 File Offset: 0x00513D70
	public IEnumerator method_6(Vector3 gridExpansionDirection, Vector3 raycastDirection, Vector3 startPos, float gridSize, int gridStepsAmount, float raycastDistance, int framesForCast, int detectionLayer)
	{
		this.method_7();
		int num = 0;
		float num2 = gridSize / (float)gridStepsAmount;
		for (float num3 = 0f; num3 < gridSize; num3 += num2)
		{
			this.NativeArray_1[num++] = new RaycastCommand(startPos + num3 * gridExpansionDirection, raycastDirection, raycastDistance, detectionLayer, 1);
		}
		this.JobHandle_0 = RaycastCommand.ScheduleBatch(this.NativeArray_1, this.NativeArray_0, 1, default(JobHandle));
		int num4 = 0;
		while (num4 < framesForCast && !this.JobHandle_0.IsCompleted)
		{
			int num5 = num4;
			num4 = num5 + 1;
			yield return null;
		}
		if (!this.JobHandle_0.IsCompleted)
		{
			this.JobHandle_0.Complete();
		}
		yield break;
	}

	// Token: 0x0600B161 RID: 45409 RVA: 0x00515BC8 File Offset: 0x00513DC8
	public void method_7()
	{
		for (int i = 0; i < this.NativeArray_1.Length; i++)
		{
			this.NativeArray_1[i] = default(RaycastCommand);
		}
		for (int j = 0; j < this.NativeArray_0.Length; j++)
		{
			this.NativeArray_0[j] = default(RaycastHit);
		}
	}

	// Token: 0x0600B162 RID: 45410 RVA: 0x001EDD61 File Offset: 0x001EBF61
	public void Dispose()
	{
		this.JobHandle_0.Complete();
		this.NativeArray_1.Dispose();
		this.NativeArray_0.Dispose();
	}

	// Token: 0x04008F50 RID: 36688
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04008F51 RID: 36689
	[NonSerialized]
	public IMountingPointDetectionSettings ImountingPointDetectionSettings_0;

	// Token: 0x04008F52 RID: 36690
	[NonSerialized]
	public WeaponMountingView WeaponMountingView_0;

	// Token: 0x04008F53 RID: 36691
	[NonSerialized]
	public LayerMask LayerMask_0;

	// Token: 0x04008F54 RID: 36692
	[NonSerialized]
	public LayerMask LayerMask_1;

	// Token: 0x04008F55 RID: 36693
	[NonSerialized]
	public float Float_0;

	// Token: 0x04008F56 RID: 36694
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04008F57 RID: 36695
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04008F58 RID: 36696
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x04008F59 RID: 36697
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008F5A RID: 36698
	[NonSerialized]
	public float Float_1;

	// Token: 0x04008F5B RID: 36699
	[NonSerialized]
	public float Float_2;

	// Token: 0x04008F5C RID: 36700
	[NonSerialized]
	public NativeArray<RaycastHit> NativeArray_0;

	// Token: 0x04008F5D RID: 36701
	[NonSerialized]
	public NativeArray<RaycastCommand> NativeArray_1;

	// Token: 0x04008F5E RID: 36702
	[NonSerialized]
	public JobHandle JobHandle_0;

	// Token: 0x04008F5F RID: 36703
	[NonSerialized]
	public const float Float_3 = 0.4f;

	// Token: 0x04008F60 RID: 36704
	public Action<MountPointData> OnMountingPointFound;

	// Token: 0x04008F61 RID: 36705
	public Action OnNoPointFound;

	// Token: 0x04008F62 RID: 36706
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x02002F2C RID: 12076
	public struct Struct818
	{
		// Token: 0x04010488 RID: 66696
		public RaycastHit Hit;

		// Token: 0x04010489 RID: 66697
		public bool BlockedByDotDiff;

		// Token: 0x0401048A RID: 66698
		public bool HasBothNeighbours;
	}

	// Token: 0x02002F2D RID: 12077
	public class Class2141
	{
		// Token: 0x170030E6 RID: 12518
		// (get) Token: 0x06013845 RID: 79941 RVA: 0x0024BE88 File Offset: 0x0024A088
		// (set) Token: 0x06013846 RID: 79942 RVA: 0x0024BE90 File Offset: 0x0024A090
		public Coroutine Coroutine { get; set; }

		// Token: 0x06013847 RID: 79943 RVA: 0x0024BE99 File Offset: 0x0024A099
		public Class2141(MonoBehaviour owner, IEnumerator target)
		{
			this.Ienumerator_0 = target;
			this.Coroutine = owner.StartCoroutine(this.method_0());
		}

		// Token: 0x06013848 RID: 79944 RVA: 0x0024BEBA File Offset: 0x0024A0BA
		public IEnumerator method_0()
		{
			GClass2666.Class2141.Class2142 @class = new GClass2666.Class2141.Class2142(0);
			@class.class2141_0 = this;
			return @class;
		}

		// Token: 0x0401048B RID: 66699
		[CompilerGenerated]
		[NonSerialized]
		public Coroutine Coroutine_0;

		// Token: 0x0401048C RID: 66700
		public object Result;

		// Token: 0x0401048D RID: 66701
		[NonSerialized]
		public IEnumerator Ienumerator_0;
	}
}
