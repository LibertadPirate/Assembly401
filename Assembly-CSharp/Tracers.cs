using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020008FC RID: 2300
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class Tracers : MonoBehaviour
{
	// Token: 0x06004A39 RID: 19001 RVA: 0x001A93C8 File Offset: 0x001A75C8
	public void Start()
	{
	}

	// Token: 0x06004A3A RID: 19002 RVA: 0x003A4F88 File Offset: 0x003A3188
	public void OnValidate()
	{
		this.Count = Math.Max(this.Count, 1);
		this.Count = Math.Min(this.Count, 16383);
	}

	// Token: 0x06004A3B RID: 19003 RVA: 0x003A4FC0 File Offset: 0x003A31C0
	public void Awake()
	{
		int num = this.Count * 4;
		int num2 = this.Count * 6;
		this.vector3_0 = new Vector3[num];
		int[] triangles = new int[num2];
		Vector2[] array = new Vector2[num];
		Vector2[] array2 = new Vector2[num];
		this.vector4_0 = new Vector4[num];
		for (int i = 0; i < this.Count; i++)
		{
			this.Fill(i, array, array2, triangles);
		}
		this.bounds_0 = new Bounds(Vector3.zero, Vector3.zero);
		this.mesh_0 = new Mesh
		{
			vertices = this.vector3_0,
			triangles = triangles,
			uv = array,
			uv2 = array2,
			tangents = this.vector4_0,
			name = "Tracers _mesh"
		};
		base.GetComponent<MeshFilter>().mesh = this.mesh_0;
		this.material_0 = base.GetComponent<Renderer>().sharedMaterial;
	}

	// Token: 0x06004A3C RID: 19004 RVA: 0x003A50A4 File Offset: 0x003A32A4
	public void Fill(int pos, Vector2[] uv0, Vector2[] uv1, int[] triangles)
	{
		int num = pos * 4;
		uv0[num] = new Vector2(-1f, 0f);
		uv0[num + 1] = new Vector2(1f, 0f);
		uv0[num + 2] = new Vector2(-1f, 1f);
		uv0[num + 3] = new Vector2(1f, 1f);
		uv1[num] = (uv1[num + 1] = (uv1[num + 2] = (uv1[num + 3] = new Vector2(UnityEngine.Random.value, UnityEngine.Random.value))));
		int num2 = pos * 6;
		for (int i = 0; i < 1; i++)
		{
			int num3 = num + (i << 1);
			int num4 = num3++;
			int num5 = num3++;
			int num6 = num3++;
			triangles[num2++] = num4;
			triangles[num2++] = num6;
			triangles[num2++] = num3;
			triangles[num2++] = num3;
			triangles[num2++] = num5;
			triangles[num2++] = num4;
		}
	}

	// Token: 0x06004A3D RID: 19005 RVA: 0x003A51BC File Offset: 0x003A33BC
	public void EmitSeg(Vector3 start, Vector3 direction, float time)
	{
		int i = this.int_0 * 4;
		Vector3 vector = start + direction;
		Vector4 vector2 = new Vector4(direction.x, direction.y, direction.z, time);
		int num = i + 4;
		int num2 = 0;
		while (i < num)
		{
			this.vector3_0[i] = start;
			this.vector4_0[i] = vector2;
			num2++;
			i++;
		}
		this.int_0++;
		if (this.int_0 >= this.Count)
		{
			this.int_0 = 0;
		}
		this.bounds_0.Encapsulate(start);
		this.bounds_0.Encapsulate(vector);
		Tracers.smethod_0(ref this.bounds_0, start, vector);
		this.bool_0 = true;
	}

	// Token: 0x06004A3E RID: 19006 RVA: 0x003A5278 File Offset: 0x003A3478
	public static void smethod_0(ref Bounds bounds, Vector3 p0, Vector3 p1)
	{
		Tracers.Abs(ref p0);
		Tracers.Abs(ref p1);
		Vector3 vector = new Vector3(Math.Max(p0.x, p1.x) + 50f, Math.Max(p0.y, p1.y) + 50f, Math.Max(p0.z, p1.z) + 50f);
		Vector3 extents = bounds.extents;
		extents.x = ((extents.x > vector.x) ? extents.x : vector.x);
		extents.y = ((extents.y > vector.y) ? extents.y : vector.y);
		extents.z = ((extents.z > vector.z) ? extents.z : vector.z);
		bounds.extents = extents;
	}

	// Token: 0x06004A3F RID: 19007 RVA: 0x003A5358 File Offset: 0x003A3558
	public static void Abs(ref Vector3 vec)
	{
		vec.x = ((vec.x > 0f) ? vec.x : (-vec.x));
		vec.y = ((vec.y > 0f) ? vec.y : (-vec.y));
		vec.z = ((vec.z > 0f) ? vec.z : (-vec.z));
	}

	// Token: 0x06004A40 RID: 19008 RVA: 0x003A53CC File Offset: 0x003A35CC
	public void Update()
	{
		try
		{
			this.method_0();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			Debug.LogError("traces are stoped");
			base.enabled = false;
		}
	}

	// Token: 0x06004A41 RID: 19009 RVA: 0x003A540C File Offset: 0x003A360C
	public void method_0()
	{
		GameWorld gameWorld = null;
		if (Singleton<GameWorld>.Instantiated)
		{
			gameWorld = Singleton<GameWorld>.Instance;
		}
		if (gameWorld == null)
		{
			return;
		}
		if (gameWorld.SharedBallisticsCalculator == null)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		float num = this.MaxDistance / deltaTime;
		ISharedBallisticsCalculator sharedBallisticsCalculator = gameWorld.SharedBallisticsCalculator;
		for (int i = 0; i < sharedBallisticsCalculator.ActiveShotsCount; i++)
		{
			EftBulletClass activeShot = sharedBallisticsCalculator.GetActiveShot(i);
			bool flag = (float)activeShot.PositionHistory.Count * activeShot.Speed > num;
			float sqrMagnitude = (activeShot.PositionHistory[0] - activeShot.PositionHistory[activeShot.PositionHistory.Count - 1]).sqrMagnitude;
			if ((flag || activeShot.BulletState != EftBulletClass.EBulletState.Flying) && sqrMagnitude > Mathf.Epsilon && UnityEngine.Random.value < this.Probobility)
			{
				if (!this.hashSet_0.Contains(activeShot))
				{
					this.method_1(activeShot);
					this.hashSet_0.Add(activeShot);
				}
				else if (activeShot.IsShotFinished)
				{
					this.hashSet_0.Remove(activeShot);
				}
			}
		}
	}

	// Token: 0x06004A42 RID: 19010 RVA: 0x003A552C File Offset: 0x003A372C
	public void LateUpdate()
	{
		this.material_0.SetFloat(Tracers.int_1, Time.time);
		if (!this.bool_0)
		{
			return;
		}
		this.mesh_0.vertices = this.vector3_0;
		this.mesh_0.tangents = this.vector4_0;
		this.mesh_0.bounds = this.bounds_0;
		this.bool_0 = false;
	}

	// Token: 0x06004A43 RID: 19011 RVA: 0x003A5594 File Offset: 0x003A3794
	public void method_1(EftBulletClass shot)
	{
		if (shot.FragmentIndex != 0)
		{
			return;
		}
		List<Vector3> positionHistory = shot.PositionHistory;
		Vector3 vector = positionHistory[0];
		Vector3 vector2 = positionHistory[positionHistory.Count - 1] - vector;
		float magnitude = vector2.magnitude;
		vector2 *= Math.Min(magnitude, this.MaxDistance) / magnitude;
		this.EmitSeg(vector, vector2, Time.time);
	}

	// Token: 0x0400408B RID: 16523
	private readonly HashSet<EftBulletClass> hashSet_0 = new HashSet<EftBulletClass>();

	// Token: 0x0400408C RID: 16524
	public float MaxDistance = 20f;

	// Token: 0x0400408D RID: 16525
	public float Probobility = 1f;

	// Token: 0x0400408E RID: 16526
	public int Count = 250;

	// Token: 0x0400408F RID: 16527
	private Vector3[] vector3_0;

	// Token: 0x04004090 RID: 16528
	private Vector4[] vector4_0;

	// Token: 0x04004091 RID: 16529
	private Mesh mesh_0;

	// Token: 0x04004092 RID: 16530
	private Bounds bounds_0;

	// Token: 0x04004093 RID: 16531
	private Material material_0;

	// Token: 0x04004094 RID: 16532
	private bool bool_0;

	// Token: 0x04004095 RID: 16533
	private int int_0;

	// Token: 0x04004096 RID: 16534
	private float float_0;

	// Token: 0x04004097 RID: 16535
	private static readonly int int_1 = Shader.PropertyToID("_MainTime");
}
