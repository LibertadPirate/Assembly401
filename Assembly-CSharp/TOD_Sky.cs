using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Serialization;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020000BE RID: 190
[ExecuteInEditMode]
[RequireComponent(typeof(TOD_Resources))]
[RequireComponent(typeof(TOD_Components))]
public class TOD_Sky : MonoBehaviourSingleton<TOD_Sky>, GInterface0
{
	// Token: 0x1700017E RID: 382
	// (get) Token: 0x06000492 RID: 1170 RVA: 0x00178836 File Offset: 0x00176A36
	// (set) Token: 0x06000493 RID: 1171 RVA: 0x0017883E File Offset: 0x00176A3E
	public TOD_CycleParameters Cycle { get; set; }

	// Token: 0x1700017F RID: 383
	// (get) Token: 0x06000494 RID: 1172 RVA: 0x00178847 File Offset: 0x00176A47
	// (set) Token: 0x06000495 RID: 1173 RVA: 0x0017884F File Offset: 0x00176A4F
	public TOD_AtmosphereParameters Atmosphere { get; set; }

	// Token: 0x17000180 RID: 384
	// (get) Token: 0x06000496 RID: 1174 RVA: 0x00178858 File Offset: 0x00176A58
	// (set) Token: 0x06000497 RID: 1175 RVA: 0x00178860 File Offset: 0x00176A60
	public bool Initialized { get; set; }

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x06000498 RID: 1176 RVA: 0x00178869 File Offset: 0x00176A69
	public bool Headless
	{
		get
		{
			return Camera.allCamerasCount == 0;
		}
	}

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x06000499 RID: 1177 RVA: 0x00178873 File Offset: 0x00176A73
	// (set) Token: 0x0600049A RID: 1178 RVA: 0x0017887B File Offset: 0x00176A7B
	public TOD_Components Components { get; set; }

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x0600049B RID: 1179 RVA: 0x00178884 File Offset: 0x00176A84
	public Light LightObject
	{
		get
		{
			return this.Components.LightSource;
		}
	}

	// Token: 0x17000184 RID: 388
	// (get) Token: 0x0600049C RID: 1180 RVA: 0x00178891 File Offset: 0x00176A91
	public TOD_Time CurrentTime
	{
		get
		{
			return this.Components.Time;
		}
	}

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x0600049D RID: 1181 RVA: 0x0017889E File Offset: 0x00176A9E
	// (set) Token: 0x0600049E RID: 1182 RVA: 0x001788AB File Offset: 0x00176AAB
	public float UpdateInterval
	{
		get
		{
			return this.Light.UpdateInterval;
		}
		set
		{
			this.Light.UpdateInterval = value;
		}
	}

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x0600049F RID: 1183 RVA: 0x001788B9 File Offset: 0x00176AB9
	public float ForceIndoor
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x060004A0 RID: 1184 RVA: 0x001788C0 File Offset: 0x00176AC0
	// (set) Token: 0x060004A1 RID: 1185 RVA: 0x001788C8 File Offset: 0x00176AC8
	public float SunVisibility { get; set; }

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x060004A2 RID: 1186 RVA: 0x001788D1 File Offset: 0x00176AD1
	// (set) Token: 0x060004A3 RID: 1187 RVA: 0x001788D9 File Offset: 0x00176AD9
	public float ClearSky { get; set; }

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x060004A4 RID: 1188 RVA: 0x001788E2 File Offset: 0x00176AE2
	// (set) Token: 0x060004A5 RID: 1189 RVA: 0x001788EA File Offset: 0x00176AEA
	public TOD_Resources Resources { get; set; }

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x060004A6 RID: 1190 RVA: 0x001788F3 File Offset: 0x00176AF3
	// (set) Token: 0x060004A7 RID: 1191 RVA: 0x001788FB File Offset: 0x00176AFB
	public bool IsDay { get; set; }

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00178904 File Offset: 0x00176B04
	// (set) Token: 0x060004A9 RID: 1193 RVA: 0x0017890C File Offset: 0x00176B0C
	public bool IsNight { get; set; }

	// Token: 0x1700018C RID: 396
	// (get) Token: 0x060004AA RID: 1194 RVA: 0x00178915 File Offset: 0x00176B15
	public float Radius
	{
		get
		{
			return this.Components.DomeTransform.lossyScale.y;
		}
	}

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x060004AB RID: 1195 RVA: 0x0017892C File Offset: 0x00176B2C
	public float Diameter
	{
		get
		{
			return this.Components.DomeTransform.lossyScale.y * 2f;
		}
	}

	// Token: 0x1700018E RID: 398
	// (get) Token: 0x060004AC RID: 1196 RVA: 0x00178949 File Offset: 0x00176B49
	// (set) Token: 0x060004AD RID: 1197 RVA: 0x00178951 File Offset: 0x00176B51
	public float LerpValue { get; set; }

	// Token: 0x1700018F RID: 399
	// (get) Token: 0x060004AE RID: 1198 RVA: 0x0017895A File Offset: 0x00176B5A
	// (set) Token: 0x060004AF RID: 1199 RVA: 0x00178962 File Offset: 0x00176B62
	public float SunZenith { get; set; }

	// Token: 0x17000190 RID: 400
	// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0017896B File Offset: 0x00176B6B
	// (set) Token: 0x060004B1 RID: 1201 RVA: 0x00178973 File Offset: 0x00176B73
	public float MoonZenith { get; set; }

	// Token: 0x17000191 RID: 401
	// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0017897C File Offset: 0x00176B7C
	public float LightZenith
	{
		get
		{
			return Mathf.Min(this.SunZenith, this.MoonZenith);
		}
	}

	// Token: 0x17000192 RID: 402
	// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0017898F File Offset: 0x00176B8F
	public float LightIntensity
	{
		get
		{
			return this.Components.LightSource.intensity;
		}
	}

	// Token: 0x17000193 RID: 403
	// (get) Token: 0x060004B4 RID: 1204 RVA: 0x001789A1 File Offset: 0x00176BA1
	// (set) Token: 0x060004B5 RID: 1205 RVA: 0x001789A9 File Offset: 0x00176BA9
	public Vector3 SunDirection { get; set; }

	// Token: 0x17000194 RID: 404
	// (get) Token: 0x060004B6 RID: 1206 RVA: 0x001789B2 File Offset: 0x00176BB2
	// (set) Token: 0x060004B7 RID: 1207 RVA: 0x001789BA File Offset: 0x00176BBA
	public Vector3 MoonDirection { get; set; }

	// Token: 0x17000195 RID: 405
	// (get) Token: 0x060004B8 RID: 1208 RVA: 0x001789C3 File Offset: 0x00176BC3
	// (set) Token: 0x060004B9 RID: 1209 RVA: 0x001789CB File Offset: 0x00176BCB
	public Vector3 LightDirection { get; set; }

	// Token: 0x17000196 RID: 406
	// (get) Token: 0x060004BA RID: 1210 RVA: 0x001789D4 File Offset: 0x00176BD4
	// (set) Token: 0x060004BB RID: 1211 RVA: 0x001789DC File Offset: 0x00176BDC
	public Vector3 LocalSunDirection { get; set; }

	// Token: 0x17000197 RID: 407
	// (get) Token: 0x060004BC RID: 1212 RVA: 0x001789E5 File Offset: 0x00176BE5
	// (set) Token: 0x060004BD RID: 1213 RVA: 0x001789ED File Offset: 0x00176BED
	public Vector3 LocalMoonDirection { get; set; }

	// Token: 0x17000198 RID: 408
	// (get) Token: 0x060004BE RID: 1214 RVA: 0x001789F6 File Offset: 0x00176BF6
	// (set) Token: 0x060004BF RID: 1215 RVA: 0x001789FE File Offset: 0x00176BFE
	public Vector3 LocalLightDirection { get; set; }

	// Token: 0x17000199 RID: 409
	// (get) Token: 0x060004C0 RID: 1216 RVA: 0x00178A07 File Offset: 0x00176C07
	// (set) Token: 0x060004C1 RID: 1217 RVA: 0x00178A0F File Offset: 0x00176C0F
	public Color SunLightColor { get; set; }

	// Token: 0x1700019A RID: 410
	// (get) Token: 0x060004C2 RID: 1218 RVA: 0x00178A18 File Offset: 0x00176C18
	// (set) Token: 0x060004C3 RID: 1219 RVA: 0x00178A20 File Offset: 0x00176C20
	public Color MoonLightColor { get; set; }

	// Token: 0x1700019B RID: 411
	// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00178A29 File Offset: 0x00176C29
	public Color LightColor
	{
		get
		{
			return this.Components.LightSource.color;
		}
	}

	// Token: 0x1700019C RID: 412
	// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00178A3B File Offset: 0x00176C3B
	// (set) Token: 0x060004C6 RID: 1222 RVA: 0x00178A43 File Offset: 0x00176C43
	public Color SunRayColor { get; set; }

	// Token: 0x1700019D RID: 413
	// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00178A4C File Offset: 0x00176C4C
	// (set) Token: 0x060004C8 RID: 1224 RVA: 0x00178A54 File Offset: 0x00176C54
	public Color MoonRayColor { get; set; }

	// Token: 0x1700019E RID: 414
	// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00178A5D File Offset: 0x00176C5D
	// (set) Token: 0x060004CA RID: 1226 RVA: 0x00178A65 File Offset: 0x00176C65
	public Color RayColor { get; set; }

	// Token: 0x1700019F RID: 415
	// (get) Token: 0x060004CB RID: 1227 RVA: 0x00178A6E File Offset: 0x00176C6E
	// (set) Token: 0x060004CC RID: 1228 RVA: 0x00178A76 File Offset: 0x00176C76
	public Color SunSkyColor { get; set; }

	// Token: 0x170001A0 RID: 416
	// (get) Token: 0x060004CD RID: 1229 RVA: 0x00178A7F File Offset: 0x00176C7F
	// (set) Token: 0x060004CE RID: 1230 RVA: 0x00178A87 File Offset: 0x00176C87
	public Color MoonSkyColor { get; set; }

	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x060004CF RID: 1231 RVA: 0x00178A90 File Offset: 0x00176C90
	// (set) Token: 0x060004D0 RID: 1232 RVA: 0x00178A98 File Offset: 0x00176C98
	public Color SunMeshColor { get; set; }

	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x060004D1 RID: 1233 RVA: 0x00178AA1 File Offset: 0x00176CA1
	// (set) Token: 0x060004D2 RID: 1234 RVA: 0x00178AA9 File Offset: 0x00176CA9
	public Color MoonMeshColor { get; set; }

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x060004D3 RID: 1235 RVA: 0x00178AB2 File Offset: 0x00176CB2
	// (set) Token: 0x060004D4 RID: 1236 RVA: 0x00178ABA File Offset: 0x00176CBA
	public Color GroundColor { get; set; }

	// Token: 0x170001A4 RID: 420
	// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00178AC3 File Offset: 0x00176CC3
	// (set) Token: 0x060004D6 RID: 1238 RVA: 0x00178ACB File Offset: 0x00176CCB
	public Color AmbientColor { get; set; }

	// Token: 0x170001A5 RID: 421
	// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00178AD4 File Offset: 0x00176CD4
	// (set) Token: 0x060004D8 RID: 1240 RVA: 0x00178ADC File Offset: 0x00176CDC
	public Color MoonHaloColor { get; set; }

	// Token: 0x170001A6 RID: 422
	// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00178AE5 File Offset: 0x00176CE5
	// (set) Token: 0x060004DA RID: 1242 RVA: 0x00178AED File Offset: 0x00176CED
	public ReflectionProbe Probe { get; set; }

	// Token: 0x060004DB RID: 1243 RVA: 0x00278F84 File Offset: 0x00277184
	public Vector3 OrbitalToUnity(float radius, float theta, float phi)
	{
		float num = Mathf.Sin(theta);
		float num2 = Mathf.Cos(theta);
		float num3 = Mathf.Sin(phi);
		float num4 = Mathf.Cos(phi);
		Vector3 result;
		result.z = radius * num * num4;
		result.y = radius * num2;
		result.x = radius * num * num3;
		return result;
	}

	// Token: 0x060004DC RID: 1244 RVA: 0x00278FD4 File Offset: 0x002771D4
	public Vector3 OrbitalToLocal(float theta, float phi)
	{
		float num = Mathf.Sin(theta);
		float y = Mathf.Cos(theta);
		float num2 = Mathf.Sin(phi);
		float num3 = Mathf.Cos(phi);
		Vector3 result;
		result.z = num * num3;
		result.y = y;
		result.x = num * num2;
		return result;
	}

	// Token: 0x060004DD RID: 1245 RVA: 0x0027901C File Offset: 0x0027721C
	public Color SampleAtmosphere(Vector3 direction, bool directLight = true)
	{
		Vector3 dir = this.Components.DomeTransform.InverseTransformDirection(direction);
		Color color = this.method_16(dir, directLight);
		color = this.method_12(color);
		return this.method_15(color);
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x00279058 File Offset: 0x00277258
	public Color SampleAtmosphereRawMT(Quaternion rotation, Vector3 direction, bool directLight = true)
	{
		Vector3 dir = TOD_Sky.InverseDirection(rotation, direction);
		Color color = this.method_16(dir, directLight);
		color = this.method_12(color);
		return this.method_15(color);
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x00279088 File Offset: 0x00277288
	public Color SampleAtmosphereRaw(Vector3 direction, bool directLight = true)
	{
		Vector3 dir = this.Components.DomeTransform.InverseTransformDirection(direction);
		Color color = this.method_16(dir, directLight);
		color = this.method_12(color);
		return this.method_15(color);
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x00178AF6 File Offset: 0x00176CF6
	public static Vector3 InverseDirection(Quaternion rotation, Vector3 direction)
	{
		return Quaternion.Inverse(rotation) * direction;
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x002790C4 File Offset: 0x002772C4
	public SphericalHarmonicsL2 RenderToSphericalHarmonics()
	{
		SphericalHarmonicsL2 result = default(SphericalHarmonicsL2);
		Color color = this.AmbientColor.linear;
		color *= 0f;
		Vector3 vector = new Vector3(0.61237246f, 0.5f, 0.61237246f);
		Vector3 up = Vector3.up;
		Color linear = this.SampleAtmosphere(up, true).linear;
		result.AddDirectionalLight(up, linear, 0.42857143f);
		Vector3 direction = new Vector3(-vector.x, vector.y, -vector.z);
		Color linear2 = this.SampleAtmosphere(direction, true).linear;
		result.AddDirectionalLight(direction, linear2, 0.2857143f);
		Vector3 direction2 = new Vector3(vector.x, vector.y, -vector.z);
		Color linear3 = this.SampleAtmosphere(direction2, true).linear;
		result.AddDirectionalLight(direction2, linear3, 0.2857143f);
		Vector3 direction3 = new Vector3(-vector.x, vector.y, vector.z);
		Color linear4 = this.SampleAtmosphere(direction3, true).linear;
		result.AddDirectionalLight(direction3, linear4, 0.2857143f);
		Vector3 direction4 = new Vector3(vector.x, vector.y, vector.z);
		Color linear5 = this.SampleAtmosphere(direction4, true).linear;
		result.AddDirectionalLight(direction4, linear5, 0.2857143f);
		Vector3 left = Vector3.left;
		Color linear6 = this.SampleAtmosphere(left, true).linear;
		result.AddDirectionalLight(left, linear6, 0.14285715f);
		Vector3 right = Vector3.right;
		Color linear7 = this.SampleAtmosphere(right, true).linear;
		result.AddDirectionalLight(right, linear7, 0.14285715f);
		Vector3 back = Vector3.back;
		Color linear8 = this.SampleAtmosphere(back, true).linear;
		result.AddDirectionalLight(back, linear8, 0.14285715f);
		Vector3 forward = Vector3.forward;
		Color linear9 = this.SampleAtmosphere(forward, true).linear;
		result.AddDirectionalLight(forward, linear9, 0.14285715f);
		Vector3 direction5 = new Vector3(-vector.x, -vector.y, -vector.z);
		result.AddDirectionalLight(direction5, color, 0.2857143f);
		Vector3 direction6 = new Vector3(vector.x, -vector.y, -vector.z);
		result.AddDirectionalLight(direction6, color, 0.2857143f);
		Vector3 direction7 = new Vector3(-vector.x, -vector.y, vector.z);
		result.AddDirectionalLight(direction7, color, 0.2857143f);
		Vector3 direction8 = new Vector3(vector.x, -vector.y, vector.z);
		result.AddDirectionalLight(direction8, color, 0.2857143f);
		Vector3 down = Vector3.down;
		result.AddDirectionalLight(down, color, 0.42857143f);
		return result;
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x0027939C File Offset: 0x0027759C
	public void RenderToCubemap(RenderTexture targetTexture = null)
	{
		if (!this.Probe)
		{
			this.Probe = new GameObject().AddComponent<ReflectionProbe>();
			this.Probe.name = base.gameObject.name + " Reflection Probe";
			this.Probe.mode = ReflectionProbeMode.Realtime;
		}
		if (this.int_0 < 0 || this.Probe.IsFinishedRendering(this.int_0))
		{
			float maxValue = float.MaxValue;
			this.Probe.transform.position = this.Components.DomeTransform.position;
			this.Probe.size = new Vector3(maxValue, maxValue, maxValue);
			this.Probe.intensity = RenderSettings.reflectionIntensity;
			this.Probe.clearFlags = this.Reflection.ClearFlags;
			this.Probe.backgroundColor = Color.black;
			this.Probe.cullingMask = this.Reflection.CullingMask;
			this.Probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
			this.Probe.timeSlicingMode = this.Reflection.TimeSlicing;
			this.int_0 = this.Probe.RenderProbe(targetTexture);
		}
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x002794D0 File Offset: 0x002776D0
	public Color SampleFogColor(bool directLight = true)
	{
		Vector3 vector = Vector3.forward;
		if (this.Components.Camera != null)
		{
			vector = Quaternion.Euler(0f, this.Components.Camera.transform.rotation.eulerAngles.y, 0f) * vector;
		}
		Color color = this.SampleAtmosphere(Vector3.Lerp(vector, Vector3.up, this.Fog.HeightBias).normalized, directLight);
		return new Color(color.r, color.g, color.b, 1f);
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x00279570 File Offset: 0x00277770
	public Color SampleSkyColor()
	{
		Vector3 sunDirection = this.SunDirection;
		sunDirection.y = Mathf.Abs(sunDirection.y);
		Color color = this.SampleAtmosphere(sunDirection.normalized, false);
		return new Color(color.r, color.g, color.b, 1f);
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x002795C4 File Offset: 0x002777C4
	public Color SampleEquatorColor()
	{
		Vector3 sunDirection = this.SunDirection;
		sunDirection.y = 0f;
		Color color = this.SampleAtmosphere(sunDirection.normalized, false);
		return new Color(color.r, color.g, color.b, 1f);
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x00279610 File Offset: 0x00277810
	public void UpdateFog()
	{
		switch (this.Fog.Mode)
		{
		case TOD_FogType.None:
			break;
		case TOD_FogType.Color:
			RenderSettings.fogColor = this.SampleFogColor(false);
			return;
		case TOD_FogType.Directional:
			RenderSettings.fogColor = this.SampleFogColor(true);
			break;
		default:
			return;
		}
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x00178B04 File Offset: 0x00176D04
	public void UpdateAmbient()
	{
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x00178B06 File Offset: 0x00176D06
	public void UpdateReflection()
	{
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x00279658 File Offset: 0x00277858
	public void LoadParameters(string xml)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(TOD_Parameters));
		XmlTextReader xmlReader = new XmlTextReader(new StringReader(xml));
		(xmlSerializer.Deserialize(xmlReader) as TOD_Parameters).ToSky(this);
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x00279694 File Offset: 0x00277894
	public void method_0()
	{
		if (this.Headless)
		{
			return;
		}
		Mesh mesh = null;
		Mesh mesh2 = null;
		Mesh mesh3 = null;
		Mesh mesh4 = null;
		Mesh mesh5 = null;
		Mesh mesh6 = null;
		switch (this.MeshQuality)
		{
		case TOD_MeshQualityType.Low:
			mesh = this.Resources.IcosphereLow;
			mesh2 = this.Resources.IcosphereLow;
			mesh3 = this.Resources.IcosphereLow;
			mesh4 = this.Resources.HalfIcosphereLow;
			mesh5 = this.Resources.Quad;
			mesh6 = this.Resources.SphereLow;
			break;
		case TOD_MeshQualityType.Medium:
			mesh = this.Resources.IcosphereMedium;
			mesh2 = this.Resources.IcosphereMedium;
			mesh3 = this.Resources.IcosphereLow;
			mesh4 = this.Resources.HalfIcosphereMedium;
			mesh5 = this.Resources.Quad;
			mesh6 = this.Resources.SphereMedium;
			break;
		case TOD_MeshQualityType.High:
			mesh = this.Resources.IcosphereHigh;
			mesh2 = this.Resources.IcosphereHigh;
			mesh3 = this.Resources.IcosphereLow;
			mesh4 = this.Resources.HalfIcosphereHigh;
			mesh5 = this.Resources.Quad;
			mesh6 = this.Resources.SphereHigh;
			break;
		}
		mesh5.bounds = new Bounds(Vector3.zero, Vector3.one * 1000000f);
		if (this.Components.SpaceRenderer && this.Components.SpaceMaterial != this.Resources.SpaceMaterial)
		{
			this.Components.SpaceMaterial = (this.Components.SpaceRenderer.sharedMaterial = this.Resources.SpaceMaterial);
		}
		if (this.Components.AtmosphereRenderer && this.Components.AtmosphereMaterial != this.Resources.AtmosphereMaterial)
		{
			this.Components.AtmosphereMaterial = (this.Components.AtmosphereRenderer.sharedMaterial = this.Resources.AtmosphereMaterial);
		}
		if (this.Components.ClearRenderer && this.Components.ClearMaterial != this.Resources.ClearMaterial)
		{
			this.Components.ClearMaterial = (this.Components.ClearRenderer.sharedMaterial = this.Resources.ClearMaterial);
		}
		if (this.Components.SunRenderer && this.Components.SunMaterial != this.Resources.SunMaterial)
		{
			this.Components.SunMaterial = (this.Components.SunRenderer.sharedMaterial = this.Resources.SunMaterial);
		}
		if (this.Components.MoonRenderer && this.Components.MoonMaterial != this.Resources.MoonMaterial)
		{
			this.Components.MoonMaterial = (this.Components.MoonRenderer.sharedMaterial = this.Resources.MoonMaterial);
		}
		if (this.Components.SpaceMeshFilter && this.Components.SpaceMeshFilter.sharedMesh != mesh)
		{
			this.Components.SpaceMeshFilter.mesh = mesh;
		}
		if (this.Components.AtmosphereMeshFilter && this.Components.AtmosphereMeshFilter.sharedMesh != mesh2)
		{
			this.Components.AtmosphereMeshFilter.mesh = mesh2;
		}
		if (this.Components.ClearMeshFilter && this.Components.ClearMeshFilter.sharedMesh != mesh3)
		{
			this.Components.ClearMeshFilter.mesh = mesh3;
		}
		if (this.Components.CloudMeshFilter && this.Components.CloudMeshFilter.sharedMesh != mesh4)
		{
			this.Components.CloudMeshFilter.mesh = mesh4;
		}
		if (this.Components.SunMeshFilter && this.Components.SunMeshFilter.sharedMesh != mesh5)
		{
			this.Components.SunMeshFilter.mesh = mesh5;
		}
		if (this.Components.MoonMeshFilter && this.Components.MoonMeshFilter.sharedMesh != mesh6)
		{
			this.Components.MoonMeshFilter.mesh = mesh6;
		}
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x00279B08 File Offset: 0x00277D08
	public void method_1()
	{
		if (this.Headless)
		{
			return;
		}
		this.UpdateFog();
		if (Application.isPlaying && this.float_6 < this.Ambient.UpdateInterval)
		{
			this.float_6 += Time.deltaTime;
		}
		else
		{
			this.float_6 = 0f;
			this.UpdateAmbient();
		}
		if (Application.isPlaying && this.float_7 < this.Reflection.UpdateInterval)
		{
			this.float_7 += Time.deltaTime;
			return;
		}
		this.float_7 = 0f;
		this.UpdateReflection();
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x00279BA4 File Offset: 0x00277DA4
	public void method_2()
	{
		if (this.Headless)
		{
			return;
		}
		if (this.Resources.AtmosphereMaterial)
		{
			this.method_6(this.Resources.AtmosphereMaterial);
			this.method_4(this.Resources.AtmosphereMaterial);
			this.method_5(this.Resources.AtmosphereMaterial);
		}
		if (this.Resources.SkyboxMaterial)
		{
			this.method_4(this.Resources.SkyboxMaterial);
			this.method_5(this.Resources.SkyboxMaterial);
		}
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x00279C34 File Offset: 0x00277E34
	public void method_3()
	{
		if (this.Headless)
		{
			return;
		}
		Shader.SetGlobalColor(this.Resources.ID_SunSkyColor, this.SunSkyColor);
		Shader.SetGlobalColor(this.Resources.ID_MoonSkyColor, this.MoonSkyColor);
		Shader.SetGlobalColor(this.Resources.ID_SunLightColor, this.SunLightColor);
		Shader.SetGlobalColor(this.Resources.ID_MoonLightColor, this.MoonLightColor);
		Shader.SetGlobalColor(this.Resources.ID_SunMeshColor, this.SunMeshColor);
		Shader.SetGlobalColor(this.Resources.ID_MoonMeshColor, this.MoonMeshColor);
		Shader.SetGlobalColor(this.Resources.ID_GroundColor, this.GroundColor);
		Shader.SetGlobalColor(this.Resources.ID_AmbientColor, this.AmbientColor);
		Shader.SetGlobalColor(this.Resources.ID_MoonHaloColor, this.MoonHaloColor);
		Shader.SetGlobalVector(this.Resources.ID_SunDirection, this.SunDirection);
		Shader.SetGlobalVector(this.Resources.ID_MoonDirection, this.MoonDirection);
		Shader.SetGlobalVector(this.Resources.ID_LightDirection, this.LightDirection);
		Shader.SetGlobalVector(this.Resources.ID_LocalSunDirection, this.LocalSunDirection);
		Shader.SetGlobalVector(this.Resources.ID_LocalMoonDirection, this.LocalMoonDirection);
		Shader.SetGlobalVector(this.Resources.ID_LocalLightDirection, this.LocalLightDirection);
		Shader.SetGlobalFloat(this.Resources.ID_Contrast, this.Atmosphere.Contrast);
		Shader.SetGlobalFloat(this.Resources.ID_Brightness, this.Atmosphere.Brightness);
		Shader.SetGlobalFloat(this.Resources.ID_ScatteringBrightness, this.Atmosphere.ScatteringBrightness);
		Shader.SetGlobalFloat(this.Resources.ID_Fogginess, this.Atmosphere.Fogginess);
		Shader.SetGlobalFloat(this.Resources.ID_Directionality, this.Atmosphere.Directionality);
		Shader.SetGlobalFloat(this.Resources.ID_MoonHaloPower, 1f / this.Moon.HaloSize);
		Shader.SetGlobalFloat(this.Resources.ID_SpaceTiling, this.Stars.Tiling);
		Shader.SetGlobalFloat(this.Resources.ID_SpaceBrightness, this.Stars.Brightness * (1f - this.Atmosphere.Fogginess) * (1f - this.LerpValue));
		Shader.SetGlobalFloat(this.Resources.ID_SunMeshContrast, 1f / Mathf.Max(0.001f, this.Sun.MeshContrast));
		Shader.SetGlobalFloat(this.Resources.ID_SunMeshBrightness, this.Sun.MeshBrightness * (1f - this.Atmosphere.Fogginess));
		Shader.SetGlobalFloat(this.Resources.ID_MoonMeshContrast, 1f / Mathf.Max(0.001f, this.Moon.MeshContrast));
		Shader.SetGlobalFloat(this.Resources.ID_MoonMeshBrightness, this.Moon.MeshBrightness * (1f - this.Atmosphere.Fogginess));
		Shader.SetGlobalVector(this.Resources.ID_kBetaMie, this.vector3_6);
		Shader.SetGlobalVector(this.Resources.ID_kSun, this.vector4_0);
		Shader.SetGlobalVector(this.Resources.ID_k4PI, this.vector4_1);
		Shader.SetGlobalVector(this.Resources.ID_kRadius, this.vector4_2);
		Shader.SetGlobalVector(this.Resources.ID_kScale, this.vector4_3);
		Shader.SetGlobalMatrix(this.Resources.ID_World2Sky, this.Components.DomeTransform.worldToLocalMatrix);
		Shader.SetGlobalMatrix(this.Resources.ID_Sky2World, this.Components.DomeTransform.localToWorldMatrix);
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x0027A014 File Offset: 0x00278214
	public void method_4(Material material)
	{
		switch (this.ColorSpace)
		{
		case TOD_ColorSpaceType.Auto:
			if (QualitySettings.activeColorSpace == UnityEngine.ColorSpace.Linear)
			{
				material.EnableKeyword("LINEAR");
				material.DisableKeyword("GAMMA");
				return;
			}
			material.DisableKeyword("LINEAR");
			material.EnableKeyword("GAMMA");
			return;
		case TOD_ColorSpaceType.Linear:
			material.EnableKeyword("LINEAR");
			material.DisableKeyword("GAMMA");
			return;
		case TOD_ColorSpaceType.Gamma:
			material.DisableKeyword("LINEAR");
			material.EnableKeyword("GAMMA");
			return;
		default:
			return;
		}
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x0027A0A0 File Offset: 0x002782A0
	public void method_5(Material material)
	{
		switch (this.ColorRange)
		{
		case TOD_ColorRangeType.Auto:
			if (this.Components.Camera && this.Components.Camera.HDR)
			{
				material.EnableKeyword("HDR");
				material.DisableKeyword("LDR");
				return;
			}
			material.DisableKeyword("HDR");
			material.EnableKeyword("LDR");
			return;
		case TOD_ColorRangeType.HDR:
			material.EnableKeyword("HDR");
			material.DisableKeyword("LDR");
			return;
		case TOD_ColorRangeType.LDR:
			material.DisableKeyword("HDR");
			material.EnableKeyword("LDR");
			return;
		default:
			return;
		}
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x0027A148 File Offset: 0x00278348
	public void method_6(Material material)
	{
		TOD_SkyQualityType skyQuality = this.SkyQuality;
		if (skyQuality == TOD_SkyQualityType.PerVertex)
		{
			material.EnableKeyword("PER_VERTEX");
			material.DisableKeyword("PER_PIXEL");
			return;
		}
		if (skyQuality != TOD_SkyQualityType.PerPixel)
		{
			return;
		}
		material.DisableKeyword("PER_VERTEX");
		material.EnableKeyword("PER_PIXEL");
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x0027A194 File Offset: 0x00278394
	public float method_7(float inCos)
	{
		float num = 1f - inCos;
		return 0.25f * Mathf.Exp(-0.00287f + num * (0.459f + num * (3.83f + num * (-6.8f + num * 5.25f))));
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x00178B08 File Offset: 0x00176D08
	public float method_8(float eyeCos, float eyeCos2)
	{
		return this.vector3_6.x * (1f + eyeCos2) / Mathf.Pow(this.vector3_6.y + this.vector3_6.z * eyeCos, 1.5f);
	}

	// Token: 0x060004F3 RID: 1267 RVA: 0x00178B41 File Offset: 0x00176D41
	public float method_9(float eyeCos2)
	{
		return 0.75f + 0.75f * eyeCos2;
	}

	// Token: 0x060004F4 RID: 1268 RVA: 0x00178B50 File Offset: 0x00176D50
	public Color method_10(Vector3 dir)
	{
		return Color.Lerp(this.MoonSkyColor, Color.black, dir.y);
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x00178B68 File Offset: 0x00176D68
	public Color method_11(Vector3 dir)
	{
		return this.MoonHaloColor * Mathf.Pow(Mathf.Max(0f, Vector3.Dot(dir, this.LocalMoonDirection)), 1f / this.Moon.HaloSize);
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x0027A1DC File Offset: 0x002783DC
	public Color method_12(Color color)
	{
		return new Color(1f - Mathf.Pow(2f, -this.Atmosphere.Brightness * color.r), 1f - Mathf.Pow(2f, -this.Atmosphere.Brightness * color.g), 1f - Mathf.Pow(2f, -this.Atmosphere.Brightness * color.b), color.a);
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x0027A260 File Offset: 0x00278460
	public Color method_13(Color color, float brightness)
	{
		return new Color(1f - Mathf.Pow(2f, -brightness * color.r), 1f - Mathf.Pow(2f, -brightness * color.g), 1f - Mathf.Pow(2f, -brightness * color.b), color.a);
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x00178BA1 File Offset: 0x00176DA1
	public Color method_14(Color color)
	{
		return new Color(color.r * color.r, color.g * color.g, color.b * color.b, color.a);
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x00178BD5 File Offset: 0x00176DD5
	public Color method_15(Color color)
	{
		return new Color(Mathf.Sqrt(color.r), Mathf.Sqrt(color.g), Mathf.Sqrt(color.b), color.a);
	}

	// Token: 0x060004FA RID: 1274 RVA: 0x0027A2C4 File Offset: 0x002784C4
	public Color method_16(Vector3 dir, bool directLight = true)
	{
		dir.y = Mathf.Clamp01(dir.y);
		float x = this.vector4_2.x;
		float y = this.vector4_2.y;
		float w = this.vector4_2.w;
		float x2 = this.vector4_3.x;
		float z = this.vector4_3.z;
		float w2 = this.vector4_3.w;
		float x3 = this.vector4_1.x;
		float y2 = this.vector4_1.y;
		float z2 = this.vector4_1.z;
		float w3 = this.vector4_1.w;
		float x4 = this.vector4_0.x;
		float y3 = this.vector4_0.y;
		float z3 = this.vector4_0.z;
		float w4 = this.vector4_0.w;
		Vector3 vector = new Vector3(0f, x + w2, 0f);
		float num = Mathf.Sqrt(w + y * dir.y * dir.y - y) - x * dir.y;
		float num2 = Mathf.Exp(z * -w2);
		float inCos = Vector3.Dot(dir, vector) / (x + w2);
		float num3 = num2 * this.method_7(inCos);
		float num4 = num / 2f;
		float num5 = num4 * x2;
		Vector3 vector2 = dir * num4;
		Vector3 rhs = new Vector3(vector.x + vector2.x * 0.5f, vector.y + vector2.y * 0.5f, vector.z + vector2.z * 0.5f);
		float num6 = 0f;
		float num7 = 0f;
		float num8 = 0f;
		for (int i = 0; i < 2; i++)
		{
			float magnitude = rhs.magnitude;
			float num9 = 1f / magnitude;
			float num10 = Mathf.Exp(z * (x - magnitude));
			float num11 = num10 * num5;
			float inCos2 = Vector3.Dot(dir, rhs) * num9;
			float inCos3 = Vector3.Dot(this.LocalSunDirection, rhs) * num9;
			float num12 = num3 + num10 * (this.method_7(inCos3) - this.method_7(inCos2));
			float num13 = Mathf.Exp(-num12 * (x3 + w3));
			float num14 = Mathf.Exp(-num12 * (y2 + w3));
			float num15 = Mathf.Exp(-num12 * (z2 + w3));
			num6 += num13 * num11;
			num7 += num14 * num11;
			num8 += num15 * num11;
			rhs.x += vector2.x;
			rhs.y += vector2.y;
			rhs.z += vector2.z;
		}
		float num16 = this.SunSkyColor.r * num6 * x4;
		float num17 = this.SunSkyColor.g * num7 * y3;
		float num18 = this.SunSkyColor.b * num8 * z3;
		float num19 = this.SunSkyColor.r * num6 * w4;
		float num20 = this.SunSkyColor.g * num7 * w4;
		float num21 = this.SunSkyColor.b * num8 * w4;
		float num22 = 0f;
		float num23 = 0f;
		float num24 = 0f;
		float num25 = Vector3.Dot(this.LocalSunDirection, dir);
		float eyeCos = num25 * num25;
		float num26 = this.method_9(eyeCos);
		num22 += num26 * num16;
		num23 += num26 * num17;
		num24 += num26 * num18;
		if (directLight)
		{
			float num27 = this.method_8(num25, eyeCos);
			num22 += num27 * num19;
			num23 += num27 * num20;
			num24 += num27 * num21;
		}
		Color color = this.method_10(dir);
		num22 += color.r;
		num23 += color.g;
		num24 += color.b;
		if (directLight)
		{
			Color color2 = this.method_11(dir);
			num22 += color2.r;
			num23 += color2.g;
			num24 += color2.b;
		}
		num22 = Mathf.Lerp(num22, this.AmbientColor.r, 0.5f);
		num23 = Mathf.Lerp(num23, this.AmbientColor.g, 0.5f);
		num24 = Mathf.Lerp(num24, this.AmbientColor.b, 0.5f);
		num22 = Mathf.Pow(num22 * this.Atmosphere.Brightness, this.Atmosphere.Contrast);
		num23 = Mathf.Pow(num23 * this.Atmosphere.Brightness, this.Atmosphere.Contrast);
		num24 = Mathf.Pow(num24 * this.Atmosphere.Brightness, this.Atmosphere.Contrast);
		return new Color(num22, num23, num24, 1f);
	}

	// Token: 0x060004FB RID: 1275 RVA: 0x00178C03 File Offset: 0x00176E03
	public override void Awake()
	{
		base.Awake();
		this.Initialize();
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x0027A75C File Offset: 0x0027895C
	public void Initialize()
	{
		this.Components = base.GetComponent<TOD_Components>();
		this.Components.Initialize();
		this.Resources = base.GetComponent<TOD_Resources>();
		this.Resources.Initialize();
		this.LateUpdate();
		this.Initialized = true;
		GClass4.RegisterInstance(MonoBehaviourSingleton<TOD_Sky>.Instance);
		Shader.DisableKeyword("USE_SIMPLE_REFLECTION_PROBE");
	}

	// Token: 0x060004FD RID: 1277 RVA: 0x00178C11 File Offset: 0x00176E11
	public override void OnDestroy()
	{
		base.OnDestroy();
		if (this.Probe)
		{
			UnityEngine.Object.Destroy(this.Probe.gameObject);
		}
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x00178C36 File Offset: 0x00176E36
	public void LateUpdate()
	{
		this.method_17();
		this.method_18();
		this.method_0();
		this.method_1();
		this.method_2();
		this.method_3();
	}

	// Token: 0x060004FF RID: 1279 RVA: 0x0027A7B8 File Offset: 0x002789B8
	public void method_17()
	{
		float num = -this.Atmosphere.Directionality;
		float num2 = num * num;
		this.vector3_6.x = 1.5f * ((1f - num2) / (2f + num2));
		this.vector3_6.y = 1f + num2;
		this.vector3_6.z = 2f * num;
		float num3 = 0.002f * this.Atmosphere.MieMultiplier;
		float num4 = 0.002f * this.Atmosphere.RayleighMultiplier;
		float x = num4 * 40f * 5.2701645f;
		float y = num4 * 40f * 9.473284f;
		float z = num4 * 40f * 19.643803f;
		float w = num3 * 40f;
		this.vector4_0.x = x;
		this.vector4_0.y = y;
		this.vector4_0.z = z;
		this.vector4_0.w = w;
		float x2 = num4 * 4f * 3.1415927f * 5.2701645f;
		float y2 = num4 * 4f * 3.1415927f * 9.473284f;
		float z2 = num4 * 4f * 3.1415927f * 19.643803f;
		float w2 = num3 * 4f * 3.1415927f;
		this.vector4_1.x = x2;
		this.vector4_1.y = y2;
		this.vector4_1.z = z2;
		this.vector4_1.w = w2;
		this.vector4_2.x = 1f;
		this.vector4_2.y = 1f;
		this.vector4_2.z = 1.025f;
		this.vector4_2.w = 1.050625f;
		this.vector4_3.x = 40.00004f;
		this.vector4_3.y = 0.25f;
		this.vector4_3.z = 160.00015f;
		this.vector4_3.w = 0.0001f;
	}

	// Token: 0x06000500 RID: 1280 RVA: 0x0027A9A8 File Offset: 0x00278BA8
	public Vector3 LightDirectionExtrapolated(float addTime)
	{
		Vector3 vector = -this.Components.LightTransform.forward;
		float num = this.float_5 * this.rotationSpeed;
		float t = num + addTime * this.rotationSpeed;
		if (!Singleton<SharedGameSettingsClass>.Instantiated || Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.ShadowsQuality < 3)
		{
			num = (Time.time - this.float_9) / (this.float_8 + 0.0001f);
			t = num + addTime / (this.float_8 + 0.0001f);
		}
		if ((double)num > 1.3)
		{
			return vector;
		}
		Quaternion rotation = Quaternion.Slerp(this.quaternion_0, this.quaternion_1, num);
		return Quaternion.SlerpUnclamped(this.quaternion_0, this.quaternion_1, t) * Quaternion.Inverse(rotation) * vector;
	}

	// Token: 0x06000501 RID: 1281 RVA: 0x0027AA7C File Offset: 0x00278C7C
	public void method_18()
	{
		this.float_5 += Time.deltaTime;
		if (!Singleton<SharedGameSettingsClass>.Instantiated || Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.ShadowsQuality > 2)
		{
			this.Components.LightTransform.rotation = Quaternion.Slerp(this.quaternion_0, this.quaternion_1, this.float_5 * this.rotationSpeed);
		}
		if (this.float_5 < this.Light.UpdateInterval && Application.isPlaying)
		{
			return;
		}
		float f = 0.017453292f * this.World.Latitude;
		float num = Mathf.Sin(f);
		float num2 = Mathf.Cos(f);
		float longitude = this.World.Longitude;
		float num3 = 1.5707964f;
		int year = this.Cycle.Year;
		int month = this.Cycle.Month;
		int day = this.Cycle.Day;
		float num4 = this.Cycle.Hour - this.World.UTC;
		float num5 = (float)(367 * year - 7 * (year + (month + 9) / 12) / 4 + 275 * month / 9 + day - 730530) + num4 / 24f;
		float num6 = 23.4393f - 3.563E-07f * num5;
		float f2 = 0.017453292f * num6;
		float num7 = Mathf.Sin(f2);
		float num8 = Mathf.Cos(f2);
		float num9 = Singleton<LevelSettings>.Instantiated ? Singleton<LevelSettings>.Instance.NorthDirection : 180f;
		float num10 = 282.9404f + 4.70935E-05f * num5;
		float num11 = 0.016709f - 1.151E-09f * num5;
		float num12 = 356.047f + 0.98560023f * num5;
		float num13 = 0.017453292f * num12;
		float num14 = Mathf.Sin(num13);
		float num15 = Mathf.Cos(num13);
		float f3 = num13 + num11 * num14 * (1f + num11 * num15);
		float num16 = Mathf.Sin(f3);
		float num17 = Mathf.Cos(f3) - num11;
		float num18 = Mathf.Sqrt(1f - num11 * num11) * num16;
		float num19 = 57.29578f * Mathf.Atan2(num18, num17);
		float num20 = Mathf.Sqrt(num17 * num17 + num18 * num18);
		float num21 = num19 + num10;
		float f4 = 0.017453292f * num21;
		float num22 = Mathf.Sin(f4);
		float num23 = Mathf.Cos(f4);
		float num24 = num20 * num23;
		float num25 = num20 * num22;
		float num26 = num24;
		float num27 = num25 * num8;
		float y = num25 * num7;
		float num28 = Mathf.Atan2(num27, num26);
		float f5 = Mathf.Atan2(y, Mathf.Sqrt(num26 * num26 + num27 * num27));
		float num29 = Mathf.Sin(f5);
		float num30 = Mathf.Cos(f5);
		float num31 = num19 + num10 + 180f + 15f * num4;
		float num32 = 0.017453292f * (num31 + longitude);
		float f6 = num32 - num28;
		float num33 = Mathf.Sin(f6);
		float num34 = Mathf.Cos(f6) * num30;
		float num35 = num33 * num30;
		float num36 = num29;
		float num37 = num34 * num - num36 * num2;
		float num38 = num35;
		float y2 = num34 * num2 + num36 * num;
		float num39 = Mathf.Atan2(num38, num37) + 0.017453292f * num9;
		float num40 = Mathf.Atan2(y2, Mathf.Sqrt(num37 * num37 + num38 * num38));
		float num41 = num3 - num40;
		float num42 = -num39;
		float num83;
		float num84;
		if (this.Moon.Position == TOD_MoonPositionType.Realistic)
		{
			float num43 = 125.1228f - 0.05295381f * num5;
			float num44 = 318.0634f + 0.16435732f * num5;
			float num45 = 60.2666f;
			float num46 = 0.0549f;
			float num47 = 115.3654f + 13.064993f * num5;
			float f7 = 0.017453292f * num43;
			float num48 = Mathf.Sin(f7);
			float num49 = Mathf.Cos(f7);
			float f8 = (float)0.08980417146204012;
			float num50 = Mathf.Sin((float)0.08980417146204012);
			float num51 = Mathf.Cos(f8);
			float num52 = 0.017453292f * num47;
			float num53 = Mathf.Sin(num52);
			float num54 = Mathf.Cos(num52);
			float f9 = num52 + num46 * num53 * (1f + num46 * num54);
			float num55 = Mathf.Sin(f9);
			float num56 = Mathf.Cos(f9);
			float num57 = 60.2666f * (num56 - num46);
			float num58 = num45 * (Mathf.Sqrt((float)0.9969859898095524) * num55);
			float num59 = 57.29578f * Mathf.Atan2(num58, num57);
			float num60 = Mathf.Sqrt(num57 * num57 + num58 * num58);
			float num61 = num59 + num44;
			float f10 = 0.017453292f * num61;
			float num62 = Mathf.Sin(f10);
			float num63 = Mathf.Cos(f10);
			float num64 = num60 * (num49 * num63 - num48 * num62 * num51);
			float num65 = num60 * (num48 * num63 + num49 * num62 * num51);
			float num66 = num60 * (num62 * num50);
			float num67 = num64;
			float num68 = num65;
			float num69 = num66;
			float num70 = num67;
			float num71 = num68 * num8 - num69 * num7;
			float y3 = num68 * num7 + num69 * num8;
			float num72 = Mathf.Atan2(num71, num70);
			float f11 = Mathf.Atan2(y3, Mathf.Sqrt(num70 * num70 + num71 * num71));
			float num73 = Mathf.Sin(f11);
			float num74 = Mathf.Cos(f11);
			float f12 = num32 - num72;
			float num75 = Mathf.Sin(f12);
			float num76 = Mathf.Cos(f12) * num74;
			float num77 = num75 * num74;
			float num78 = num73;
			float num79 = num76 * num - num78 * num2;
			float num80 = num77;
			float y4 = num76 * num2 + num78 * num;
			float num81 = Mathf.Atan2(num80, num79) + 0.017453292f * num9;
			float num82 = Mathf.Atan2(y4, Mathf.Sqrt(num79 * num79 + num80 * num80));
			num83 = num3 - num82;
			num84 = -num81;
		}
		else
		{
			num83 = num41 - 3.1415927f;
			num84 = num42;
		}
		this.SunZenith = 57.29578f * num41;
		this.MoonZenith = 57.29578f * num83;
		Quaternion quaternion = Quaternion.Euler(90f - this.World.Latitude, 0f, 0f) * Quaternion.Euler(0f, this.World.Longitude, 0f) * Quaternion.Euler(0f, num32 * 57.29578f, 0f);
		if (this.Stars.Position == TOD_StarsPositionType.Rotating)
		{
			this.Components.SpaceTransform.localRotation = quaternion;
		}
		else
		{
			this.Components.SpaceTransform.localRotation = Quaternion.identity;
		}
		Vector3 localPosition = this.OrbitalToLocal(num41, num42);
		this.Components.SunTransform.localPosition = localPosition;
		this.Components.SunTransform.LookAt(this.Components.DomeTransform.position, this.Components.SunTransform.up);
		Vector3 localPosition2 = this.OrbitalToLocal(num83, num84);
		Vector3 worldUp = quaternion * -Vector3.right;
		this.Components.MoonTransform.localPosition = localPosition2;
		this.Components.MoonTransform.LookAt(this.Components.DomeTransform.position, worldUp);
		float num85 = 2f * Mathf.Tan(0.034906585f * this.Sun.MeshSize);
		Vector3 localScale = new Vector3(num85, num85, num85);
		this.Components.SunTransform.localScale = localScale;
		float num86 = 2f * Mathf.Tan(0.017453292f * this.Moon.MeshSize);
		Vector3 localScale2 = new Vector3(num86, num86, num86);
		this.Components.MoonTransform.localScale = localScale2;
		bool enabled = this.Components.SunTransform.localPosition.y > -num85;
		this.Components.SunRenderer.enabled = enabled;
		bool enabled2 = this.Components.MoonTransform.localPosition.y > -num86;
		this.Components.MoonRenderer.enabled = enabled2;
		this.Components.SpaceRenderer.enabled = true;
		this.Components.AtmosphereRenderer.enabled = true;
		bool enabled3 = this.Components.Rays != null;
		this.Components.ClearRenderer.enabled = enabled3;
		this.LerpValue = Mathf.InverseLerp(110f, 80f, this.SunZenith);
		float time = 1f - this.LerpValue;
		float num87 = 1f - this.Atmosphere.Fogginess;
		float num88 = (this.Moon.Position == TOD_MoonPositionType.Realistic) ? Mathf.Clamp01((90f - num83 * 57.29578f) / 5f) : Mathf.Clamp01((90f + num83 * 57.29578f) / 5f);
		this.ClearSky = num87;
		this.SunVisibility = Mathf.Clamp01((this.LerpValue - 0.1f) / 0.9f);
		float num89 = Mathf.Clamp01(num87 * (this.LerpValue - 0.1f) / 0.9f);
		float num90 = Mathf.Clamp01(num87 * num88 * (0.1f - this.LerpValue) / 0.1f);
		num90 = Mathf.Clamp01(num87 * num88);
		float multiplier = this.Day.ColorMultiplier * num89;
		this.SunLightColor = GClass5.MulRGB(this.Day.LightColor.Evaluate(time), multiplier);
		float multiplier2 = this.Night.ColorMultiplier * num90;
		this.MoonLightColor = GClass5.MulRGB(this.Night.LightColor.Evaluate(time), multiplier2);
		float multiplier3 = this.Day.ColorMultiplier * num89;
		this.SunRayColor = GClass5.MulRGB(this.Day.RayColor.Evaluate(time), multiplier3);
		float multiplier4 = 0.25f * this.Night.ColorMultiplier * num90;
		this.MoonRayColor = GClass5.MulRGB(this.Night.RayColor.Evaluate(time), multiplier4);
		float colorMultiplier = this.Day.ColorMultiplier;
		this.SunSkyColor = GClass5.MulRGB(this.Day.SkyColor.Evaluate(time), colorMultiplier);
		float multiplier5 = 0.25f * this.Night.ColorMultiplier;
		this.MoonSkyColor = GClass5.MulRGB(this.Night.SkyColor.Evaluate(time), multiplier5);
		float colorMultiplier2 = this.Day.ColorMultiplier;
		this.SunMeshColor = GClass5.MulRGB(this.Sun.MeshColor.Evaluate(time), colorMultiplier2);
		float colorMultiplier3 = this.Night.ColorMultiplier;
		this.MoonMeshColor = GClass5.MulRGB(this.Moon.MeshColor.Evaluate(time), colorMultiplier3);
		float colorMultiplier4 = this.Day.ColorMultiplier;
		Color b = GClass5.MulRGB(this.Day.AmbientColor.Evaluate(time), colorMultiplier4);
		float multiplier6 = 0.25f * this.Night.ColorMultiplier;
		Color a = GClass5.MulRGB(this.Night.AmbientColor.Evaluate(time), multiplier6);
		this.GroundColor = Color.Lerp(a, b, this.LerpValue);
		float colorMultiplier5 = this.Day.ColorMultiplier;
		Color b2 = GClass5.MulRGB(this.Day.AmbientColor.Evaluate(time), colorMultiplier5);
		float multiplier7 = 0.5f * this.Night.ColorMultiplier;
		Color a2 = GClass5.MulRGB(this.Night.AmbientColor.Evaluate(time), multiplier7);
		this.AmbientColor = Color.Lerp(a2, b2, this.LerpValue);
		float multiplier8 = 0.25f * this.Night.ColorMultiplier * num88;
		this.MoonHaloColor = GClass5.MulRGB(this.Moon.HaloColor.Evaluate(time), multiplier8);
		float shadowStrength;
		float intensity;
		if (this.LerpValue > 0.1f)
		{
			this.IsDay = true;
			this.IsNight = false;
			shadowStrength = this.Day.ShadowStrength;
			intensity = Mathf.Lerp(0f, this.Day.LightIntensity, num89);
			Color sunLightColor = this.SunLightColor;
			this.RayColor = this.SunRayColor;
		}
		else
		{
			this.IsDay = false;
			this.IsNight = true;
			shadowStrength = this.Night.ShadowStrength;
			intensity = Mathf.Lerp(0f, this.Night.LightIntensity, num90);
			Color moonLightColor = this.MoonLightColor;
			this.RayColor = this.MoonRayColor;
		}
		this.Components.LightSource.intensity = intensity;
		this.Components.LightSource.shadowStrength = shadowStrength;
		if (Singleton<SharedGameSettingsClass>.Instantiated && Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.ShadowsQuality >= 3)
		{
			Vector3 b3 = this.IsNight ? this.OrbitalToLocal(Mathf.Min(num83, (1f - this.Light.MinimumHeight) * 3.1415927f / 2f), num84) : this.OrbitalToLocal(Mathf.Min(num41, (1f - this.Light.MinimumHeight) * 3.1415927f / 2f), num42);
			Vector3 b4 = this.IsNight ? this.OrbitalToLocal(Mathf.Min(this.float_14, (1f - this.Light.MinimumHeight) * 3.1415927f / 2f), this.float_15) : this.OrbitalToLocal(Mathf.Min(this.float_12, (1f - this.Light.MinimumHeight) * 3.1415927f / 2f), this.float_13);
			if (this.float_12 != num41 || this.float_13 != num42 || this.float_14 != num83 || this.float_15 != num84)
			{
				this.float_12 = num41;
				this.float_13 = num42;
				this.float_14 = num83;
				this.float_15 = num84;
				this.quaternion_1 = Quaternion.LookRotation(this.Components.DomeTransform.position - b3);
				this.quaternion_0 = Quaternion.LookRotation(this.Components.DomeTransform.position - b4);
				this.rotationSpeed = 1f / Mathf.Max(this.float_5, 0.001f);
				this.float_5 = 0f;
			}
		}
		else
		{
			this.float_5 = 0f;
			Vector3 b5 = this.IsNight ? this.OrbitalToLocal(Mathf.Min(num83, (1f - this.Light.MinimumHeight) * 3.1415927f / 2f), num84) : this.OrbitalToLocal(Mathf.Min(num41, (1f - this.Light.MinimumHeight) * 3.1415927f / 2f), num42);
			this.Components.LightTransform.rotation = Quaternion.LookRotation(this.Components.DomeTransform.position - b5);
			if (Quaternion.Angle(this.quaternion_1, this.Components.LightTransform.rotation) > 1f)
			{
				this.quaternion_0 = this.quaternion_1;
				this.quaternion_1 = this.Components.LightTransform.rotation;
				this.float_8 = Time.time - this.float_9;
				this.float_9 = Time.time;
			}
		}
		this.SunDirection = -this.Components.SunTransform.forward;
		this.LocalSunDirection = this.Components.DomeTransform.InverseTransformDirection(this.SunDirection);
		this.MoonDirection = -this.Components.MoonTransform.forward;
		this.LocalMoonDirection = this.Components.DomeTransform.InverseTransformDirection(this.MoonDirection);
		this.LightDirection = Vector3.Lerp(this.MoonDirection, this.SunDirection, this.LerpValue * this.LerpValue);
		this.LocalLightDirection = this.Components.DomeTransform.InverseTransformDirection(this.LightDirection);
	}

	// Token: 0x0400042D RID: 1069
	private int int_0 = -1;

	// Token: 0x0400042E RID: 1070
	public TOD_ColorSpaceType ColorSpace;

	// Token: 0x0400042F RID: 1071
	public TOD_ColorRangeType ColorRange;

	// Token: 0x04000430 RID: 1072
	public TOD_SkyQualityType SkyQuality;

	// Token: 0x04000431 RID: 1073
	public TOD_CloudQualityType CloudQuality = TOD_CloudQualityType.Bumped;

	// Token: 0x04000432 RID: 1074
	public TOD_MeshQualityType MeshQuality = TOD_MeshQualityType.High;

	// Token: 0x04000434 RID: 1076
	public TOD_WorldParameters World;

	// Token: 0x04000436 RID: 1078
	public TOD_DayParameters Day;

	// Token: 0x04000437 RID: 1079
	public TOD_NightParameters Night;

	// Token: 0x04000438 RID: 1080
	public TOD_SunParameters Sun;

	// Token: 0x04000439 RID: 1081
	public TOD_MoonParameters Moon;

	// Token: 0x0400043A RID: 1082
	public TOD_StarParameters Stars;

	// Token: 0x0400043B RID: 1083
	public TOD_LightParameters Light;

	// Token: 0x0400043C RID: 1084
	public TOD_FogParameters Fog;

	// Token: 0x0400043D RID: 1085
	public TOD_AmbientParameters Ambient;

	// Token: 0x0400043E RID: 1086
	public TOD_ReflectionParameters Reflection;

	// Token: 0x0400043F RID: 1087
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x04000440 RID: 1088
	[CompilerGenerated]
	private TOD_Components tod_Components_0;

	// Token: 0x04000441 RID: 1089
	[CompilerGenerated]
	private float float_0;

	// Token: 0x04000442 RID: 1090
	[CompilerGenerated]
	private float float_1;

	// Token: 0x04000443 RID: 1091
	[CompilerGenerated]
	private TOD_Resources tod_Resources_0;

	// Token: 0x04000444 RID: 1092
	[CompilerGenerated]
	private bool bool_1;

	// Token: 0x04000445 RID: 1093
	[CompilerGenerated]
	private bool bool_2;

	// Token: 0x04000446 RID: 1094
	[CompilerGenerated]
	private float float_2;

	// Token: 0x04000447 RID: 1095
	[CompilerGenerated]
	private float float_3;

	// Token: 0x04000448 RID: 1096
	[CompilerGenerated]
	private float float_4;

	// Token: 0x04000449 RID: 1097
	[CompilerGenerated]
	private Vector3 vector3_0;

	// Token: 0x0400044A RID: 1098
	[CompilerGenerated]
	private Vector3 vector3_1;

	// Token: 0x0400044B RID: 1099
	[CompilerGenerated]
	private Vector3 vector3_2;

	// Token: 0x0400044C RID: 1100
	[CompilerGenerated]
	private Vector3 vector3_3;

	// Token: 0x0400044D RID: 1101
	[CompilerGenerated]
	private Vector3 vector3_4;

	// Token: 0x0400044E RID: 1102
	[CompilerGenerated]
	private Vector3 vector3_5;

	// Token: 0x0400044F RID: 1103
	[CompilerGenerated]
	private Color color_0;

	// Token: 0x04000450 RID: 1104
	[CompilerGenerated]
	private Color color_1;

	// Token: 0x04000451 RID: 1105
	[CompilerGenerated]
	private Color color_2;

	// Token: 0x04000452 RID: 1106
	[CompilerGenerated]
	private Color color_3;

	// Token: 0x04000453 RID: 1107
	[CompilerGenerated]
	private Color color_4;

	// Token: 0x04000454 RID: 1108
	[CompilerGenerated]
	private Color color_5;

	// Token: 0x04000455 RID: 1109
	[CompilerGenerated]
	private Color color_6;

	// Token: 0x04000456 RID: 1110
	[CompilerGenerated]
	private Color color_7;

	// Token: 0x04000457 RID: 1111
	[CompilerGenerated]
	private Color color_8;

	// Token: 0x04000458 RID: 1112
	[CompilerGenerated]
	private Color color_9;

	// Token: 0x04000459 RID: 1113
	[CompilerGenerated]
	private Color color_10;

	// Token: 0x0400045A RID: 1114
	[CompilerGenerated]
	private Color color_11;

	// Token: 0x0400045B RID: 1115
	[CompilerGenerated]
	private ReflectionProbe reflectionProbe_0;

	// Token: 0x0400045C RID: 1116
	private float float_5 = float.MaxValue;

	// Token: 0x0400045D RID: 1117
	private float float_6 = float.MaxValue;

	// Token: 0x0400045E RID: 1118
	private float float_7 = float.MaxValue;

	// Token: 0x0400045F RID: 1119
	private float float_8;

	// Token: 0x04000460 RID: 1120
	private float float_9;

	// Token: 0x04000461 RID: 1121
	private const int int_1 = 2;

	// Token: 0x04000462 RID: 1122
	private Vector3 vector3_6;

	// Token: 0x04000463 RID: 1123
	private Vector4 vector4_0;

	// Token: 0x04000464 RID: 1124
	private Vector4 vector4_1;

	// Token: 0x04000465 RID: 1125
	private Vector4 vector4_2;

	// Token: 0x04000466 RID: 1126
	private Vector4 vector4_3;

	// Token: 0x04000467 RID: 1127
	private const string string_0 = "USE_SIMPLE_REFLECTION_PROBE";

	// Token: 0x04000468 RID: 1128
	[Tooltip("sLerp debug rotation speed")]
	public float rotationSpeed = 1f;

	// Token: 0x04000469 RID: 1129
	private const float float_10 = 3.1415927f;

	// Token: 0x0400046A RID: 1130
	private const float float_11 = 6.2831855f;

	// Token: 0x0400046B RID: 1131
	private float float_12;

	// Token: 0x0400046C RID: 1132
	private float float_13;

	// Token: 0x0400046D RID: 1133
	private float float_14;

	// Token: 0x0400046E RID: 1134
	private float float_15;

	// Token: 0x0400046F RID: 1135
	private Quaternion quaternion_0;

	// Token: 0x04000470 RID: 1136
	private Quaternion quaternion_1;
}
