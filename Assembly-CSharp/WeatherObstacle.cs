using System;
using System.Runtime.CompilerServices;
using EFT.EnvironmentEffect;
using UnityEngine;

// Token: 0x02000934 RID: 2356
[GAttribute8(-100)]
[DisallowMultipleComponent]
public class WeatherObstacle : MonoBehaviour
{
	// Token: 0x17000B31 RID: 2865
	// (get) Token: 0x06004C57 RID: 19543 RVA: 0x001AAB7F File Offset: 0x001A8D7F
	// (set) Token: 0x06004C58 RID: 19544 RVA: 0x001AAB86 File Offset: 0x001A8D86
	public static WeatherObstacle Instance
	{
		get
		{
			return WeatherObstacle.weatherObstacle_0;
		}
		set
		{
			if (WeatherObstacle.weatherObstacle_0 == null)
			{
				WeatherObstacle.weatherObstacle_0 = value;
				return;
			}
			if (WeatherObstacle.weatherObstacle_0 != value)
			{
				Debug.LogError("WeatherObstacle instance already set to " + WeatherObstacle.weatherObstacle_0.GetType().Name);
			}
		}
	}

	// Token: 0x17000B32 RID: 2866
	// (get) Token: 0x06004C59 RID: 19545 RVA: 0x001AABC2 File Offset: 0x001A8DC2
	// (set) Token: 0x06004C5A RID: 19546 RVA: 0x001AABCA File Offset: 0x001A8DCA
	public MeshCollider MeshCollider { get; set; }

	// Token: 0x06004C5B RID: 19547 RVA: 0x001AABD3 File Offset: 0x001A8DD3
	public void Awake()
	{
		this.mesh_0 = this.method_0();
		this.MeshCollider = base.gameObject.GetOrAddComponent<MeshCollider>();
		this.MeshCollider.sharedMesh = this.mesh_0;
		this.method_1();
	}

	// Token: 0x06004C5C RID: 19548 RVA: 0x001AAC09 File Offset: 0x001A8E09
	public void Start()
	{
		WeatherObstacle.Instance = this;
	}

	// Token: 0x06004C5D RID: 19549 RVA: 0x003B1954 File Offset: 0x003AFB54
	public Mesh method_0()
	{
		DryPlane[] componentsInChildren = base.gameObject.GetComponentsInChildren<DryPlane>();
		CombineInstance[] array = new CombineInstance[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			array[i] = new CombineInstance
			{
				mesh = componentsInChildren[i].Mesh,
				transform = componentsInChildren[i].transform.localToWorldMatrix
			};
		}
		Mesh mesh = new Mesh();
		mesh.name = "WeatherObstacle GetMesh";
		mesh.CombineMeshes(array, true, true);
		return mesh;
	}

	// Token: 0x06004C5E RID: 19550 RVA: 0x003B19D0 File Offset: 0x003AFBD0
	public void method_1()
	{
		for (int i = base.transform.childCount - 1; i >= 0; i--)
		{
			UnityEngine.Object.Destroy(base.transform.GetChild(i).gameObject);
		}
	}

	// Token: 0x06004C5F RID: 19551 RVA: 0x001AAC11 File Offset: 0x001A8E11
	[ContextMenu("Combine")]
	public void method_2()
	{
		WeatherObstacle.weatherObstacle_0 = this;
		this.mesh_0 = this.method_0();
		this.MeshCollider = base.gameObject.GetOrAddComponent<MeshCollider>();
		this.MeshCollider.sharedMesh = this.mesh_0;
	}

	// Token: 0x06004C60 RID: 19552 RVA: 0x001AAC47 File Offset: 0x001A8E47
	public void OnDestroy()
	{
		if (this.MeshCollider != null)
		{
			UnityEngine.Object.Destroy(this.MeshCollider);
		}
		if (WeatherObstacle.weatherObstacle_0 == this)
		{
			WeatherObstacle.weatherObstacle_0 = null;
		}
	}

	// Token: 0x040043B4 RID: 17332
	private static WeatherObstacle weatherObstacle_0;

	// Token: 0x040043B5 RID: 17333
	[CompilerGenerated]
	private MeshCollider meshCollider_0;

	// Token: 0x040043B6 RID: 17334
	private Mesh mesh_0;
}
