using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020000A0 RID: 160
[ExecuteInEditMode]
public class TOD_Components : MonoBehaviour
{
	// Token: 0x17000132 RID: 306
	// (get) Token: 0x060003D0 RID: 976 RVA: 0x001780E0 File Offset: 0x001762E0
	// (set) Token: 0x060003D1 RID: 977 RVA: 0x001780E8 File Offset: 0x001762E8
	public Transform DomeTransform { get; set; }

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x060003D2 RID: 978 RVA: 0x001780F1 File Offset: 0x001762F1
	// (set) Token: 0x060003D3 RID: 979 RVA: 0x001780F9 File Offset: 0x001762F9
	public Transform SunTransform { get; set; }

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x060003D4 RID: 980 RVA: 0x00178102 File Offset: 0x00176302
	// (set) Token: 0x060003D5 RID: 981 RVA: 0x0017810A File Offset: 0x0017630A
	public Transform MoonTransform { get; set; }

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x060003D6 RID: 982 RVA: 0x00178113 File Offset: 0x00176313
	// (set) Token: 0x060003D7 RID: 983 RVA: 0x0017811B File Offset: 0x0017631B
	public Transform LightTransform { get; set; }

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x060003D8 RID: 984 RVA: 0x00178124 File Offset: 0x00176324
	// (set) Token: 0x060003D9 RID: 985 RVA: 0x0017812C File Offset: 0x0017632C
	public Transform SpaceTransform { get; set; }

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x060003DA RID: 986 RVA: 0x00178135 File Offset: 0x00176335
	// (set) Token: 0x060003DB RID: 987 RVA: 0x0017813D File Offset: 0x0017633D
	public Renderer SpaceRenderer { get; set; }

	// Token: 0x17000138 RID: 312
	// (get) Token: 0x060003DC RID: 988 RVA: 0x00178146 File Offset: 0x00176346
	// (set) Token: 0x060003DD RID: 989 RVA: 0x0017814E File Offset: 0x0017634E
	public Renderer AtmosphereRenderer { get; set; }

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x060003DE RID: 990 RVA: 0x00178157 File Offset: 0x00176357
	// (set) Token: 0x060003DF RID: 991 RVA: 0x0017815F File Offset: 0x0017635F
	public Renderer ClearRenderer { get; set; }

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x060003E0 RID: 992 RVA: 0x00178168 File Offset: 0x00176368
	// (set) Token: 0x060003E1 RID: 993 RVA: 0x00178170 File Offset: 0x00176370
	public Renderer CloudRenderer { get; set; }

	// Token: 0x1700013B RID: 315
	// (get) Token: 0x060003E2 RID: 994 RVA: 0x00178179 File Offset: 0x00176379
	// (set) Token: 0x060003E3 RID: 995 RVA: 0x00178181 File Offset: 0x00176381
	public Renderer SunRenderer { get; set; }

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x060003E4 RID: 996 RVA: 0x0017818A File Offset: 0x0017638A
	// (set) Token: 0x060003E5 RID: 997 RVA: 0x00178192 File Offset: 0x00176392
	public Renderer MoonRenderer { get; set; }

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x060003E6 RID: 998 RVA: 0x0017819B File Offset: 0x0017639B
	// (set) Token: 0x060003E7 RID: 999 RVA: 0x001781A3 File Offset: 0x001763A3
	public MeshFilter SpaceMeshFilter { get; set; }

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x060003E8 RID: 1000 RVA: 0x001781AC File Offset: 0x001763AC
	// (set) Token: 0x060003E9 RID: 1001 RVA: 0x001781B4 File Offset: 0x001763B4
	public MeshFilter AtmosphereMeshFilter { get; set; }

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x060003EA RID: 1002 RVA: 0x001781BD File Offset: 0x001763BD
	// (set) Token: 0x060003EB RID: 1003 RVA: 0x001781C5 File Offset: 0x001763C5
	public MeshFilter ClearMeshFilter { get; set; }

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x060003EC RID: 1004 RVA: 0x001781CE File Offset: 0x001763CE
	// (set) Token: 0x060003ED RID: 1005 RVA: 0x001781D6 File Offset: 0x001763D6
	public MeshFilter CloudMeshFilter { get; set; }

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x060003EE RID: 1006 RVA: 0x001781DF File Offset: 0x001763DF
	// (set) Token: 0x060003EF RID: 1007 RVA: 0x001781E7 File Offset: 0x001763E7
	public MeshFilter SunMeshFilter { get; set; }

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x060003F0 RID: 1008 RVA: 0x001781F0 File Offset: 0x001763F0
	// (set) Token: 0x060003F1 RID: 1009 RVA: 0x001781F8 File Offset: 0x001763F8
	public MeshFilter MoonMeshFilter { get; set; }

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00178201 File Offset: 0x00176401
	// (set) Token: 0x060003F3 RID: 1011 RVA: 0x00178209 File Offset: 0x00176409
	public Material SpaceMaterial { get; set; }

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00178212 File Offset: 0x00176412
	// (set) Token: 0x060003F5 RID: 1013 RVA: 0x0017821A File Offset: 0x0017641A
	public Material AtmosphereMaterial { get; set; }

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00178223 File Offset: 0x00176423
	// (set) Token: 0x060003F7 RID: 1015 RVA: 0x0017822B File Offset: 0x0017642B
	public Material ClearMaterial { get; set; }

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00178234 File Offset: 0x00176434
	// (set) Token: 0x060003F9 RID: 1017 RVA: 0x0017823C File Offset: 0x0017643C
	public Material CloudMaterial { get; set; }

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x060003FA RID: 1018 RVA: 0x00178245 File Offset: 0x00176445
	// (set) Token: 0x060003FB RID: 1019 RVA: 0x0017824D File Offset: 0x0017644D
	public Material SunMaterial { get; set; }

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x060003FC RID: 1020 RVA: 0x00178256 File Offset: 0x00176456
	// (set) Token: 0x060003FD RID: 1021 RVA: 0x0017825E File Offset: 0x0017645E
	public Material MoonMaterial { get; set; }

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x060003FE RID: 1022 RVA: 0x00178267 File Offset: 0x00176467
	// (set) Token: 0x060003FF RID: 1023 RVA: 0x0017826F File Offset: 0x0017646F
	public Light LightSource { get; set; }

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x06000400 RID: 1024 RVA: 0x00178278 File Offset: 0x00176478
	// (set) Token: 0x06000401 RID: 1025 RVA: 0x00178280 File Offset: 0x00176480
	public TOD_Sky Sky { get; set; }

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x06000402 RID: 1026 RVA: 0x00178289 File Offset: 0x00176489
	// (set) Token: 0x06000403 RID: 1027 RVA: 0x00178291 File Offset: 0x00176491
	public TOD_Time Time { get; set; }

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x06000404 RID: 1028 RVA: 0x0017829A File Offset: 0x0017649A
	// (set) Token: 0x06000405 RID: 1029 RVA: 0x001782A2 File Offset: 0x001764A2
	public TOD_Camera Camera { get; set; }

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x06000406 RID: 1030 RVA: 0x001782AB File Offset: 0x001764AB
	// (set) Token: 0x06000407 RID: 1031 RVA: 0x001782B3 File Offset: 0x001764B3
	public TOD_Rays Rays { get; set; }

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x06000408 RID: 1032 RVA: 0x001782BC File Offset: 0x001764BC
	// (set) Token: 0x06000409 RID: 1033 RVA: 0x001782C4 File Offset: 0x001764C4
	public TOD_Scattering Scattering { get; set; }

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x0600040A RID: 1034 RVA: 0x001782CD File Offset: 0x001764CD
	// (set) Token: 0x0600040B RID: 1035 RVA: 0x001782D5 File Offset: 0x001764D5
	public MBOIT_Scattering MBOITScattering { get; set; }

	// Token: 0x0600040C RID: 1036 RVA: 0x00276E2C File Offset: 0x0027502C
	public void Initialize()
	{
		this.DomeTransform = base.GetComponent<Transform>();
		this.Sky = base.GetComponent<TOD_Sky>();
		this.Time = base.GetComponent<TOD_Time>();
		if (this.Space)
		{
			this.SpaceTransform = this.Space.GetComponent<Transform>();
			this.SpaceRenderer = this.Space.GetComponent<Renderer>();
			this.SpaceMaterial = this.SpaceRenderer.sharedMaterial;
			this.SpaceMeshFilter = this.Space.GetComponent<MeshFilter>();
		}
		else
		{
			Debug.LogError("Space reference not set.");
		}
		if (this.Atmosphere)
		{
			this.AtmosphereRenderer = this.Atmosphere.GetComponent<Renderer>();
			this.AtmosphereMaterial = this.AtmosphereRenderer.sharedMaterial;
			this.AtmosphereMeshFilter = this.Atmosphere.GetComponent<MeshFilter>();
			if (this.AtmosphereMeshFilter != null && this.AtmosphereMeshFilter.sharedMesh != null)
			{
				this.AtmosphereMeshFilter.sharedMesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100000f);
			}
		}
		else
		{
			Debug.LogError("Atmosphere reference not set.");
		}
		if (this.Clear)
		{
			this.ClearRenderer = this.Clear.GetComponent<Renderer>();
			this.ClearMaterial = this.ClearRenderer.sharedMaterial;
			this.ClearMeshFilter = this.Clear.GetComponent<MeshFilter>();
		}
		else
		{
			Debug.LogError("Clear reference not set.");
		}
		if (this.Light)
		{
			this.LightTransform = this.Light.GetComponent<Transform>();
			this.LightSource = this.Light.GetComponent<Light>();
		}
		else
		{
			Debug.LogError("Light reference not set.");
		}
		if (this.Sun)
		{
			this.SunTransform = this.Sun.GetComponent<Transform>();
			this.SunRenderer = this.Sun.GetComponent<Renderer>();
			this.SunMaterial = this.SunRenderer.sharedMaterial;
			this.SunMeshFilter = this.Sun.GetComponent<MeshFilter>();
		}
		else
		{
			Debug.LogError("Sun reference not set.");
		}
		if (this.Moon)
		{
			this.MoonTransform = this.Moon.GetComponent<Transform>();
			this.MoonRenderer = this.Moon.GetComponent<Renderer>();
			this.MoonMaterial = this.MoonRenderer.sharedMaterial;
			this.MoonMeshFilter = this.Moon.GetComponent<MeshFilter>();
			if (Application.isPlaying)
			{
				this.MoonMeshFilter.sharedMesh.bounds = new Bounds(Vector3.zero, Vector3.one * 10000f);
				return;
			}
		}
		else
		{
			Debug.LogError("Moon reference not set.");
		}
	}

	// Token: 0x0400032B RID: 811
	public GameObject Sun;

	// Token: 0x0400032C RID: 812
	public GameObject Moon;

	// Token: 0x0400032D RID: 813
	public GameObject Atmosphere;

	// Token: 0x0400032E RID: 814
	public GameObject Clear;

	// Token: 0x0400032F RID: 815
	public GameObject Space;

	// Token: 0x04000330 RID: 816
	public GameObject Light;

	// Token: 0x04000331 RID: 817
	[CompilerGenerated]
	private Transform transform_0;

	// Token: 0x04000332 RID: 818
	[CompilerGenerated]
	private Transform transform_1;

	// Token: 0x04000333 RID: 819
	[CompilerGenerated]
	private Transform transform_2;

	// Token: 0x04000334 RID: 820
	[CompilerGenerated]
	private Transform transform_3;

	// Token: 0x04000335 RID: 821
	[CompilerGenerated]
	private Transform transform_4;

	// Token: 0x04000336 RID: 822
	[CompilerGenerated]
	private Renderer renderer_0;

	// Token: 0x04000337 RID: 823
	[CompilerGenerated]
	private Renderer renderer_1;

	// Token: 0x04000338 RID: 824
	[CompilerGenerated]
	private Renderer renderer_2;

	// Token: 0x04000339 RID: 825
	[CompilerGenerated]
	private Renderer renderer_3;

	// Token: 0x0400033A RID: 826
	[CompilerGenerated]
	private Renderer renderer_4;

	// Token: 0x0400033B RID: 827
	[CompilerGenerated]
	private Renderer renderer_5;

	// Token: 0x0400033C RID: 828
	[CompilerGenerated]
	private MeshFilter meshFilter_0;

	// Token: 0x0400033D RID: 829
	[CompilerGenerated]
	private MeshFilter meshFilter_1;

	// Token: 0x0400033E RID: 830
	[CompilerGenerated]
	private MeshFilter meshFilter_2;

	// Token: 0x0400033F RID: 831
	[CompilerGenerated]
	private MeshFilter meshFilter_3;

	// Token: 0x04000340 RID: 832
	[CompilerGenerated]
	private MeshFilter meshFilter_4;

	// Token: 0x04000341 RID: 833
	[CompilerGenerated]
	private MeshFilter meshFilter_5;

	// Token: 0x04000342 RID: 834
	[CompilerGenerated]
	private Material material_0;

	// Token: 0x04000343 RID: 835
	[CompilerGenerated]
	private Material material_1;

	// Token: 0x04000344 RID: 836
	[CompilerGenerated]
	private Material material_2;

	// Token: 0x04000345 RID: 837
	[CompilerGenerated]
	private Material material_3;

	// Token: 0x04000346 RID: 838
	[CompilerGenerated]
	private Material material_4;

	// Token: 0x04000347 RID: 839
	[CompilerGenerated]
	private Material material_5;

	// Token: 0x04000348 RID: 840
	[CompilerGenerated]
	private Light light_0;

	// Token: 0x04000349 RID: 841
	[CompilerGenerated]
	private TOD_Sky tod_Sky_0;

	// Token: 0x0400034A RID: 842
	[CompilerGenerated]
	private TOD_Time tod_Time_0;

	// Token: 0x0400034B RID: 843
	[CompilerGenerated]
	private TOD_Camera tod_Camera_0;

	// Token: 0x0400034C RID: 844
	[CompilerGenerated]
	private TOD_Rays tod_Rays_0;

	// Token: 0x0400034D RID: 845
	[CompilerGenerated]
	private TOD_Scattering tod_Scattering_0;

	// Token: 0x0400034E RID: 846
	[CompilerGenerated]
	private MBOIT_Scattering mboit_Scattering_0;
}
