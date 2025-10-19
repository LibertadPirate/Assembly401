using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020000BC RID: 188
public class TOD_Resources : MonoBehaviour
{
	// Token: 0x17000153 RID: 339
	// (get) Token: 0x06000430 RID: 1072 RVA: 0x001784CA File Offset: 0x001766CA
	// (set) Token: 0x06000431 RID: 1073 RVA: 0x001784D2 File Offset: 0x001766D2
	public int ID_SunSkyColor { get; set; }

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x06000432 RID: 1074 RVA: 0x001784DB File Offset: 0x001766DB
	// (set) Token: 0x06000433 RID: 1075 RVA: 0x001784E3 File Offset: 0x001766E3
	public int ID_MoonSkyColor { get; set; }

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x06000434 RID: 1076 RVA: 0x001784EC File Offset: 0x001766EC
	// (set) Token: 0x06000435 RID: 1077 RVA: 0x001784F4 File Offset: 0x001766F4
	public int ID_SunCloudColor { get; set; }

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x06000436 RID: 1078 RVA: 0x001784FD File Offset: 0x001766FD
	// (set) Token: 0x06000437 RID: 1079 RVA: 0x00178505 File Offset: 0x00176705
	public int ID_MoonCloudColor { get; set; }

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x06000438 RID: 1080 RVA: 0x0017850E File Offset: 0x0017670E
	// (set) Token: 0x06000439 RID: 1081 RVA: 0x00178516 File Offset: 0x00176716
	public int ID_SunLightColor { get; set; }

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x0600043A RID: 1082 RVA: 0x0017851F File Offset: 0x0017671F
	// (set) Token: 0x0600043B RID: 1083 RVA: 0x00178527 File Offset: 0x00176727
	public int ID_MoonLightColor { get; set; }

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x0600043C RID: 1084 RVA: 0x00178530 File Offset: 0x00176730
	// (set) Token: 0x0600043D RID: 1085 RVA: 0x00178538 File Offset: 0x00176738
	public int ID_SunMeshColor { get; set; }

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x0600043E RID: 1086 RVA: 0x00178541 File Offset: 0x00176741
	// (set) Token: 0x0600043F RID: 1087 RVA: 0x00178549 File Offset: 0x00176749
	public int ID_MoonMeshColor { get; set; }

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x06000440 RID: 1088 RVA: 0x00178552 File Offset: 0x00176752
	// (set) Token: 0x06000441 RID: 1089 RVA: 0x0017855A File Offset: 0x0017675A
	public int ID_CloudColor { get; set; }

	// Token: 0x1700015C RID: 348
	// (get) Token: 0x06000442 RID: 1090 RVA: 0x00178563 File Offset: 0x00176763
	// (set) Token: 0x06000443 RID: 1091 RVA: 0x0017856B File Offset: 0x0017676B
	public int ID_GroundColor { get; set; }

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x06000444 RID: 1092 RVA: 0x00178574 File Offset: 0x00176774
	// (set) Token: 0x06000445 RID: 1093 RVA: 0x0017857C File Offset: 0x0017677C
	public int ID_AmbientColor { get; set; }

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x06000446 RID: 1094 RVA: 0x00178585 File Offset: 0x00176785
	// (set) Token: 0x06000447 RID: 1095 RVA: 0x0017858D File Offset: 0x0017678D
	public int ID_MoonHaloColor { get; set; }

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x06000448 RID: 1096 RVA: 0x00178596 File Offset: 0x00176796
	// (set) Token: 0x06000449 RID: 1097 RVA: 0x0017859E File Offset: 0x0017679E
	public int ID_SunDirection { get; set; }

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x0600044A RID: 1098 RVA: 0x001785A7 File Offset: 0x001767A7
	// (set) Token: 0x0600044B RID: 1099 RVA: 0x001785AF File Offset: 0x001767AF
	public int ID_MoonDirection { get; set; }

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x0600044C RID: 1100 RVA: 0x001785B8 File Offset: 0x001767B8
	// (set) Token: 0x0600044D RID: 1101 RVA: 0x001785C0 File Offset: 0x001767C0
	public int ID_LightDirection { get; set; }

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x0600044E RID: 1102 RVA: 0x001785C9 File Offset: 0x001767C9
	// (set) Token: 0x0600044F RID: 1103 RVA: 0x001785D1 File Offset: 0x001767D1
	public int ID_LocalSunDirection { get; set; }

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x06000450 RID: 1104 RVA: 0x001785DA File Offset: 0x001767DA
	// (set) Token: 0x06000451 RID: 1105 RVA: 0x001785E2 File Offset: 0x001767E2
	public int ID_LocalMoonDirection { get; set; }

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x06000452 RID: 1106 RVA: 0x001785EB File Offset: 0x001767EB
	// (set) Token: 0x06000453 RID: 1107 RVA: 0x001785F3 File Offset: 0x001767F3
	public int ID_LocalLightDirection { get; set; }

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x06000454 RID: 1108 RVA: 0x001785FC File Offset: 0x001767FC
	// (set) Token: 0x06000455 RID: 1109 RVA: 0x00178604 File Offset: 0x00176804
	public int ID_Contrast { get; set; }

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x06000456 RID: 1110 RVA: 0x0017860D File Offset: 0x0017680D
	// (set) Token: 0x06000457 RID: 1111 RVA: 0x00178615 File Offset: 0x00176815
	public int ID_Brightness { get; set; }

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x06000458 RID: 1112 RVA: 0x0017861E File Offset: 0x0017681E
	// (set) Token: 0x06000459 RID: 1113 RVA: 0x00178626 File Offset: 0x00176826
	public int ID_ScatteringBrightness { get; set; }

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x0600045A RID: 1114 RVA: 0x0017862F File Offset: 0x0017682F
	// (set) Token: 0x0600045B RID: 1115 RVA: 0x00178637 File Offset: 0x00176837
	public int ID_Fogginess { get; set; }

	// Token: 0x17000169 RID: 361
	// (get) Token: 0x0600045C RID: 1116 RVA: 0x00178640 File Offset: 0x00176840
	// (set) Token: 0x0600045D RID: 1117 RVA: 0x00178648 File Offset: 0x00176848
	public int ID_Directionality { get; set; }

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x0600045E RID: 1118 RVA: 0x00178651 File Offset: 0x00176851
	// (set) Token: 0x0600045F RID: 1119 RVA: 0x00178659 File Offset: 0x00176859
	public int ID_MoonHaloPower { get; set; }

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x06000460 RID: 1120 RVA: 0x00178662 File Offset: 0x00176862
	// (set) Token: 0x06000461 RID: 1121 RVA: 0x0017866A File Offset: 0x0017686A
	public int ID_CloudDensity { get; set; }

	// Token: 0x1700016C RID: 364
	// (get) Token: 0x06000462 RID: 1122 RVA: 0x00178673 File Offset: 0x00176873
	// (set) Token: 0x06000463 RID: 1123 RVA: 0x0017867B File Offset: 0x0017687B
	public int ID_CloudSharpness { get; set; }

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x06000464 RID: 1124 RVA: 0x00178684 File Offset: 0x00176884
	// (set) Token: 0x06000465 RID: 1125 RVA: 0x0017868C File Offset: 0x0017688C
	public int ID_CloudShadow { get; set; }

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x06000466 RID: 1126 RVA: 0x00178695 File Offset: 0x00176895
	// (set) Token: 0x06000467 RID: 1127 RVA: 0x0017869D File Offset: 0x0017689D
	public int ID_CloudScale { get; set; }

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x06000468 RID: 1128 RVA: 0x001786A6 File Offset: 0x001768A6
	// (set) Token: 0x06000469 RID: 1129 RVA: 0x001786AE File Offset: 0x001768AE
	public int ID_CloudUV { get; set; }

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x0600046A RID: 1130 RVA: 0x001786B7 File Offset: 0x001768B7
	// (set) Token: 0x0600046B RID: 1131 RVA: 0x001786BF File Offset: 0x001768BF
	public int ID_SpaceTiling { get; set; }

	// Token: 0x17000171 RID: 369
	// (get) Token: 0x0600046C RID: 1132 RVA: 0x001786C8 File Offset: 0x001768C8
	// (set) Token: 0x0600046D RID: 1133 RVA: 0x001786D0 File Offset: 0x001768D0
	public int ID_SpaceBrightness { get; set; }

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x0600046E RID: 1134 RVA: 0x001786D9 File Offset: 0x001768D9
	// (set) Token: 0x0600046F RID: 1135 RVA: 0x001786E1 File Offset: 0x001768E1
	public int ID_SunMeshContrast { get; set; }

	// Token: 0x17000173 RID: 371
	// (get) Token: 0x06000470 RID: 1136 RVA: 0x001786EA File Offset: 0x001768EA
	// (set) Token: 0x06000471 RID: 1137 RVA: 0x001786F2 File Offset: 0x001768F2
	public int ID_SunMeshBrightness { get; set; }

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x06000472 RID: 1138 RVA: 0x001786FB File Offset: 0x001768FB
	// (set) Token: 0x06000473 RID: 1139 RVA: 0x00178703 File Offset: 0x00176903
	public int ID_MoonMeshContrast { get; set; }

	// Token: 0x17000175 RID: 373
	// (get) Token: 0x06000474 RID: 1140 RVA: 0x0017870C File Offset: 0x0017690C
	// (set) Token: 0x06000475 RID: 1141 RVA: 0x00178714 File Offset: 0x00176914
	public int ID_MoonMeshBrightness { get; set; }

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x06000476 RID: 1142 RVA: 0x0017871D File Offset: 0x0017691D
	// (set) Token: 0x06000477 RID: 1143 RVA: 0x00178725 File Offset: 0x00176925
	public int ID_kBetaMie { get; set; }

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x06000478 RID: 1144 RVA: 0x0017872E File Offset: 0x0017692E
	// (set) Token: 0x06000479 RID: 1145 RVA: 0x00178736 File Offset: 0x00176936
	public int ID_kSun { get; set; }

	// Token: 0x17000178 RID: 376
	// (get) Token: 0x0600047A RID: 1146 RVA: 0x0017873F File Offset: 0x0017693F
	// (set) Token: 0x0600047B RID: 1147 RVA: 0x00178747 File Offset: 0x00176947
	public int ID_k4PI { get; set; }

	// Token: 0x17000179 RID: 377
	// (get) Token: 0x0600047C RID: 1148 RVA: 0x00178750 File Offset: 0x00176950
	// (set) Token: 0x0600047D RID: 1149 RVA: 0x00178758 File Offset: 0x00176958
	public int ID_kRadius { get; set; }

	// Token: 0x1700017A RID: 378
	// (get) Token: 0x0600047E RID: 1150 RVA: 0x00178761 File Offset: 0x00176961
	// (set) Token: 0x0600047F RID: 1151 RVA: 0x00178769 File Offset: 0x00176969
	public int ID_kScale { get; set; }

	// Token: 0x1700017B RID: 379
	// (get) Token: 0x06000480 RID: 1152 RVA: 0x00178772 File Offset: 0x00176972
	// (set) Token: 0x06000481 RID: 1153 RVA: 0x0017877A File Offset: 0x0017697A
	public int ID_World2Sky { get; set; }

	// Token: 0x1700017C RID: 380
	// (get) Token: 0x06000482 RID: 1154 RVA: 0x00178783 File Offset: 0x00176983
	// (set) Token: 0x06000483 RID: 1155 RVA: 0x0017878B File Offset: 0x0017698B
	public int ID_Sky2World { get; set; }

	// Token: 0x06000484 RID: 1156 RVA: 0x00278580 File Offset: 0x00276780
	public void Initialize()
	{
		this.ID_SunSkyColor = Shader.PropertyToID("TOD_SunSkyColor");
		this.ID_MoonSkyColor = Shader.PropertyToID("TOD_MoonSkyColor");
		this.ID_SunCloudColor = Shader.PropertyToID("TOD_SunCloudColor");
		this.ID_MoonCloudColor = Shader.PropertyToID("TOD_MoonCloudColor");
		this.ID_SunLightColor = Shader.PropertyToID("TOD_SunLightColor");
		this.ID_MoonLightColor = Shader.PropertyToID("TOD_MoonLightColor");
		this.ID_SunMeshColor = Shader.PropertyToID("TOD_SunMeshColor");
		this.ID_MoonMeshColor = Shader.PropertyToID("TOD_MoonMeshColor");
		this.ID_CloudColor = Shader.PropertyToID("TOD_CloudColor");
		this.ID_GroundColor = Shader.PropertyToID("TOD_GroundColor");
		this.ID_AmbientColor = Shader.PropertyToID("TOD_AmbientColor");
		this.ID_MoonHaloColor = Shader.PropertyToID("TOD_MoonHaloColor");
		this.ID_SunDirection = Shader.PropertyToID("TOD_SunDirection");
		this.ID_MoonDirection = Shader.PropertyToID("TOD_MoonDirection");
		this.ID_LightDirection = Shader.PropertyToID("TOD_LightDirection");
		this.ID_LocalSunDirection = Shader.PropertyToID("TOD_LocalSunDirection");
		this.ID_LocalMoonDirection = Shader.PropertyToID("TOD_LocalMoonDirection");
		this.ID_LocalLightDirection = Shader.PropertyToID("TOD_LocalLightDirection");
		this.ID_Contrast = Shader.PropertyToID("TOD_Contrast");
		this.ID_Brightness = Shader.PropertyToID("TOD_Brightness");
		this.ID_ScatteringBrightness = Shader.PropertyToID("TOD_ScatteringBrightness");
		this.ID_Fogginess = Shader.PropertyToID("TOD_Fogginess");
		this.ID_Directionality = Shader.PropertyToID("TOD_Directionality");
		this.ID_MoonHaloPower = Shader.PropertyToID("TOD_MoonHaloPower");
		this.ID_CloudDensity = Shader.PropertyToID("TOD_CloudDensity");
		this.ID_CloudSharpness = Shader.PropertyToID("TOD_CloudSharpness");
		this.ID_CloudShadow = Shader.PropertyToID("TOD_CloudShadow");
		this.ID_CloudScale = Shader.PropertyToID("TOD_CloudScale");
		this.ID_CloudUV = Shader.PropertyToID("TOD_CloudUV");
		this.ID_SpaceTiling = Shader.PropertyToID("TOD_SpaceTiling");
		this.ID_SpaceBrightness = Shader.PropertyToID("TOD_SpaceBrightness");
		this.ID_SunMeshContrast = Shader.PropertyToID("TOD_SunMeshContrast");
		this.ID_SunMeshBrightness = Shader.PropertyToID("TOD_SunMeshBrightness");
		this.ID_MoonMeshContrast = Shader.PropertyToID("TOD_MoonMeshContrast");
		this.ID_MoonMeshBrightness = Shader.PropertyToID("TOD_MoonMeshBrightness");
		this.ID_kBetaMie = Shader.PropertyToID("TOD_kBetaMie");
		this.ID_kSun = Shader.PropertyToID("TOD_kSun");
		this.ID_k4PI = Shader.PropertyToID("TOD_k4PI");
		this.ID_kRadius = Shader.PropertyToID("TOD_kRadius");
		this.ID_kScale = Shader.PropertyToID("TOD_kScale");
		this.ID_World2Sky = Shader.PropertyToID("TOD_World2Sky");
		this.ID_Sky2World = Shader.PropertyToID("TOD_Sky2World");
	}

	// Token: 0x06000485 RID: 1157 RVA: 0x00278830 File Offset: 0x00276A30
	public static Mesh CreateQuad(Vector2 minUV, Vector2 maxUV)
	{
		Mesh mesh = new Mesh();
		UnityEngine.Object @object = mesh;
		string str = "Quad ";
		Vector2 vector = minUV;
		string str2 = vector.ToString();
		string str3 = " ";
		vector = maxUV;
		@object.name = str + str2 + str3 + vector.ToString();
		mesh.vertices = new Vector3[]
		{
			new Vector3(-1f, -1f, 0f),
			new Vector3(-1f, 1f, 0f),
			new Vector3(1f, 1f, 0f),
			new Vector3(1f, -1f, 0f)
		};
		mesh.uv = new Vector2[]
		{
			new Vector2(minUV.x, minUV.y),
			new Vector2(minUV.x, maxUV.y),
			new Vector2(maxUV.x, maxUV.y),
			new Vector2(maxUV.x, minUV.y)
		};
		mesh.triangles = new int[]
		{
			0,
			3,
			2,
			0,
			2,
			1
		};
		mesh.normals = new Vector3[]
		{
			new Vector3(0f, 0f, 1f),
			new Vector3(0f, 0f, 1f),
			new Vector3(0f, 0f, 1f),
			new Vector3(0f, 0f, 1f)
		};
		mesh.tangents = new Vector4[]
		{
			new Vector4(1f, 0f, 0f, 1f),
			new Vector4(1f, 0f, 0f, 1f),
			new Vector4(1f, 0f, 0f, 1f),
			new Vector4(1f, 0f, 0f, 1f)
		};
		return mesh;
	}

	// Token: 0x040003E1 RID: 993
	public Mesh Quad;

	// Token: 0x040003E2 RID: 994
	public Mesh SphereHigh;

	// Token: 0x040003E3 RID: 995
	public Mesh SphereMedium;

	// Token: 0x040003E4 RID: 996
	public Mesh SphereLow;

	// Token: 0x040003E5 RID: 997
	public Mesh IcosphereHigh;

	// Token: 0x040003E6 RID: 998
	public Mesh IcosphereMedium;

	// Token: 0x040003E7 RID: 999
	public Mesh IcosphereLow;

	// Token: 0x040003E8 RID: 1000
	public Mesh HalfIcosphereHigh;

	// Token: 0x040003E9 RID: 1001
	public Mesh HalfIcosphereMedium;

	// Token: 0x040003EA RID: 1002
	public Mesh HalfIcosphereLow;

	// Token: 0x040003EB RID: 1003
	public Material SpaceMaterial;

	// Token: 0x040003EC RID: 1004
	public Material AtmosphereMaterial;

	// Token: 0x040003ED RID: 1005
	public Material SunMaterial;

	// Token: 0x040003EE RID: 1006
	public Material MoonMaterial;

	// Token: 0x040003EF RID: 1007
	public Material ClearMaterial;

	// Token: 0x040003F0 RID: 1008
	public Material SkyboxMaterial;

	// Token: 0x040003F1 RID: 1009
	[CompilerGenerated]
	private int int_0;

	// Token: 0x040003F2 RID: 1010
	[CompilerGenerated]
	private int int_1;

	// Token: 0x040003F3 RID: 1011
	[CompilerGenerated]
	private int int_2;

	// Token: 0x040003F4 RID: 1012
	[CompilerGenerated]
	private int int_3;

	// Token: 0x040003F5 RID: 1013
	[CompilerGenerated]
	private int int_4;

	// Token: 0x040003F6 RID: 1014
	[CompilerGenerated]
	private int int_5;

	// Token: 0x040003F7 RID: 1015
	[CompilerGenerated]
	private int int_6;

	// Token: 0x040003F8 RID: 1016
	[CompilerGenerated]
	private int int_7;

	// Token: 0x040003F9 RID: 1017
	[CompilerGenerated]
	private int int_8;

	// Token: 0x040003FA RID: 1018
	[CompilerGenerated]
	private int int_9;

	// Token: 0x040003FB RID: 1019
	[CompilerGenerated]
	private int int_10;

	// Token: 0x040003FC RID: 1020
	[CompilerGenerated]
	private int int_11;

	// Token: 0x040003FD RID: 1021
	[CompilerGenerated]
	private int int_12;

	// Token: 0x040003FE RID: 1022
	[CompilerGenerated]
	private int int_13;

	// Token: 0x040003FF RID: 1023
	[CompilerGenerated]
	private int int_14;

	// Token: 0x04000400 RID: 1024
	[CompilerGenerated]
	private int int_15;

	// Token: 0x04000401 RID: 1025
	[CompilerGenerated]
	private int int_16;

	// Token: 0x04000402 RID: 1026
	[CompilerGenerated]
	private int int_17;

	// Token: 0x04000403 RID: 1027
	[CompilerGenerated]
	private int int_18;

	// Token: 0x04000404 RID: 1028
	[CompilerGenerated]
	private int int_19;

	// Token: 0x04000405 RID: 1029
	[CompilerGenerated]
	private int int_20;

	// Token: 0x04000406 RID: 1030
	[CompilerGenerated]
	private int int_21;

	// Token: 0x04000407 RID: 1031
	[CompilerGenerated]
	private int int_22;

	// Token: 0x04000408 RID: 1032
	[CompilerGenerated]
	private int int_23;

	// Token: 0x04000409 RID: 1033
	[CompilerGenerated]
	private int int_24;

	// Token: 0x0400040A RID: 1034
	[CompilerGenerated]
	private int int_25;

	// Token: 0x0400040B RID: 1035
	[CompilerGenerated]
	private int int_26;

	// Token: 0x0400040C RID: 1036
	[CompilerGenerated]
	private int int_27;

	// Token: 0x0400040D RID: 1037
	[CompilerGenerated]
	private int int_28;

	// Token: 0x0400040E RID: 1038
	[CompilerGenerated]
	private int int_29;

	// Token: 0x0400040F RID: 1039
	[CompilerGenerated]
	private int int_30;

	// Token: 0x04000410 RID: 1040
	[CompilerGenerated]
	private int int_31;

	// Token: 0x04000411 RID: 1041
	[CompilerGenerated]
	private int int_32;

	// Token: 0x04000412 RID: 1042
	[CompilerGenerated]
	private int int_33;

	// Token: 0x04000413 RID: 1043
	[CompilerGenerated]
	private int int_34;

	// Token: 0x04000414 RID: 1044
	[CompilerGenerated]
	private int int_35;

	// Token: 0x04000415 RID: 1045
	[CompilerGenerated]
	private int int_36;

	// Token: 0x04000416 RID: 1046
	[CompilerGenerated]
	private int int_37;

	// Token: 0x04000417 RID: 1047
	[CompilerGenerated]
	private int int_38;

	// Token: 0x04000418 RID: 1048
	[CompilerGenerated]
	private int int_39;

	// Token: 0x04000419 RID: 1049
	[CompilerGenerated]
	private int int_40;

	// Token: 0x0400041A RID: 1050
	[CompilerGenerated]
	private int int_41;
}
