using System;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Profiling;

// Token: 0x02000932 RID: 2354
public class DepthPhotograper : MonoBehaviour
{
	// Token: 0x17000B2F RID: 2863
	// (get) Token: 0x06004C48 RID: 19528 RVA: 0x001AAAAD File Offset: 0x001A8CAD
	public static DepthPhotograper Instance
	{
		get
		{
			return DepthPhotograper.depthPhotograper_0;
		}
	}

	// Token: 0x17000B30 RID: 2864
	// (get) Token: 0x06004C49 RID: 19529 RVA: 0x001AAAB4 File Offset: 0x001A8CB4
	public float Single_0
	{
		get
		{
			return Math.Max(this.bounds_0.size.x, this.bounds_0.size.z);
		}
	}

	// Token: 0x06004C4A RID: 19530 RVA: 0x001AAADB File Offset: 0x001A8CDB
	public void Start()
	{
		DepthPhotograper.depthPhotograper_0 = this;
	}

	// Token: 0x06004C4B RID: 19531 RVA: 0x003B1414 File Offset: 0x003AF614
	[ContextMenu("Render")]
	public void Render()
	{
		if (Singleton<LevelSettings>.Instance != null)
		{
			this.bounds_0 = Singleton<LevelSettings>.Instance.RainBounds;
		}
		else
		{
			Debug.LogError("---- There is no instance of LevelSettings!------");
		}
		this.int_3 = LayerMask.NameToLayer("Terrain");
		this.material_0 = new Material(GClass872.Find("Hidden/Black"));
		this.method_0();
		this.renderTexture_0 = new RenderTexture((int)this._depthTextureDimension, (int)this._depthTextureDimension, 16)
		{
			name = "Depth Camera Render Texture",
			format = RenderTextureFormat.Depth,
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Bilinear
		};
		this.method_1();
		this.method_2();
		this.method_3();
		UnityEngine.Object.DestroyImmediate(this.material_0);
		UnityEngine.Object.DestroyImmediate(this.camera_0.gameObject);
		UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
	}

	// Token: 0x06004C4C RID: 19532 RVA: 0x003B14E8 File Offset: 0x003AF6E8
	public void method_0()
	{
		int depthTextureDimension = (int)this._depthTextureDimension;
		if (this._depthRT)
		{
			if (this._depthRT.width == depthTextureDimension && this._depthRT.height == depthTextureDimension)
			{
				return;
			}
			this._depthRT.Release();
			GClass972.SafeDestroy(this._depthRT);
			this._depthRT = null;
		}
		this._depthRT = new RenderTexture(depthTextureDimension, depthTextureDimension, 0, RenderTextureFormat.RFloat)
		{
			name = "Depth Render Texture",
			wrapMode = TextureWrapMode.Clamp
		};
	}

	// Token: 0x06004C4D RID: 19533 RVA: 0x003B1568 File Offset: 0x003AF768
	public bool CheckIfCameraUnderRain(Transform cameraTransform)
	{
		WeatherObstacle instance = WeatherObstacle.Instance;
		if (!(cameraTransform == null) && !(instance == null) && !(instance.MeshCollider == null))
		{
			Vector3 position = cameraTransform.position;
			Vector3 origin = new Vector3(position.x, position.y + 100f, position.z);
			Ray ray = new Ray(origin, Vector3.down);
			RaycastHit raycastHit;
			return !instance.MeshCollider.Raycast(ray, out raycastHit, 100f);
		}
		return false;
	}

	// Token: 0x06004C4E RID: 19534 RVA: 0x003B15E8 File Offset: 0x003AF7E8
	public void method_1()
	{
		GameObject gameObject = new GameObject("DepthCamera");
		gameObject.transform.SetParent(base.transform);
		this.camera_0 = gameObject.AddComponent<Camera>();
		this.camera_0.enabled = false;
		this.camera_0.aspect = 1f;
		this.camera_0.orthographic = true;
		this.camera_0.orthographicSize = 0.5f * this.Single_0;
		this.camera_0.cullingMask = 1 << this.int_3;
		this.camera_0.nearClipPlane = 0.1f;
		this.camera_0.farClipPlane = this.bounds_0.size.y;
		this.camera_0.useOcclusionCulling = false;
		this.camera_0.clearFlags = CameraClearFlags.Color;
		this.camera_0.renderingPath = RenderingPath.Forward;
		this.camera_0.depthTextureMode = DepthTextureMode.Depth;
		this.camera_0.targetTexture = this.renderTexture_0;
		this.camera_0.transform.position = new Vector3(this.bounds_0.center.x, this.bounds_0.max.y, this.bounds_0.center.z);
		this.camera_0.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
	}

	// Token: 0x06004C4F RID: 19535 RVA: 0x003B1748 File Offset: 0x003AF948
	public void method_2()
	{
		Terrain[] array = GClass870.FindUnityObjectsOfType<Terrain>();
		bool[] array2 = new bool[array.Length];
		DisablerTerrainCullingObject[] array3 = new DisablerTerrainCullingObject[array.Length];
		float d = -1000f;
		for (int i = 0; i < array.Length; i++)
		{
			Terrain terrain = array[i];
			array2[i] = terrain.drawHeightmap;
			array3[i] = terrain.GetComponent<DisablerTerrainCullingObject>();
			terrain.drawHeightmap = (array3[i] != null || array2[i]);
			terrain.transform.position += Vector3.up * d;
		}
		WeatherObstacle instance = WeatherObstacle.Instance;
		if (instance != null)
		{
			Graphics.DrawMesh(instance.MeshCollider.sharedMesh, Matrix4x4.identity, this.material_0, LayerMask.NameToLayer("Terrain"));
		}
		else
		{
			Debug.LogError("WeatherObstacle.Instance is null");
		}
		this.camera_0.Render();
		this.camera_0.targetTexture = null;
		for (int j = 0; j < array.Length; j++)
		{
			Terrain terrain2 = array[j];
			terrain2.drawHeightmap = array2[j];
			terrain2.transform.position -= Vector3.up * d;
		}
		RenderTexture active = RenderTexture.active;
		Graphics.Blit(this.renderTexture_0, this._depthRT);
		RenderTexture.active = active;
	}

	// Token: 0x06004C50 RID: 19536 RVA: 0x003B1894 File Offset: 0x003AFA94
	public void method_3()
	{
		float single_ = this.Single_0;
		Vector3 v = new Vector3(this.bounds_0.center.x - 0.5f * single_, this.bounds_0.min.y + this._yBias, this.bounds_0.center.z - 0.5f * single_);
		Vector3 v2 = new Vector3(1f / single_, 1f / this.bounds_0.size.y, 1f / single_);
		Shader.SetGlobalVector(DepthPhotograper.int_0, v);
		Shader.SetGlobalVector(DepthPhotograper.int_1, v2);
		Shader.SetGlobalTexture(DepthPhotograper.int_2, this._depthRT);
	}

	// Token: 0x06004C51 RID: 19537 RVA: 0x001AAAE3 File Offset: 0x001A8CE3
	public void OnDestroy()
	{
		DepthPhotograper.depthPhotograper_0 = null;
		UnityEngine.Object.Destroy(this._depthRT);
	}

	// Token: 0x040043A2 RID: 17314
	private static DepthPhotograper depthPhotograper_0;

	// Token: 0x040043A3 RID: 17315
	[SerializeField]
	private PowOfTwoDimensions _depthTextureDimension = PowOfTwoDimensions._4096;

	// Token: 0x040043A4 RID: 17316
	[SerializeField]
	private float _yBias;

	// Token: 0x040043A5 RID: 17317
	private float float_0;

	// Token: 0x040043A6 RID: 17318
	private float float_1;

	// Token: 0x040043A7 RID: 17319
	private Vector3 vector3_0;

	// Token: 0x040043A8 RID: 17320
	private Camera camera_0;

	// Token: 0x040043A9 RID: 17321
	private Material material_0;

	// Token: 0x040043AA RID: 17322
	[SerializeField]
	private RenderTexture _depthRT;

	// Token: 0x040043AB RID: 17323
	private RenderTexture renderTexture_0;

	// Token: 0x040043AC RID: 17324
	private static readonly int int_0 = Shader.PropertyToID("_MapStart");

	// Token: 0x040043AD RID: 17325
	private static readonly int int_1 = Shader.PropertyToID("_MapScale");

	// Token: 0x040043AE RID: 17326
	private static readonly int int_2 = Shader.PropertyToID("_WeatherDepthMap");

	// Token: 0x040043AF RID: 17327
	private const float float_2 = 100f;

	// Token: 0x040043B0 RID: 17328
	private int int_3 = 11;

	// Token: 0x040043B1 RID: 17329
	private CustomSampler customSampler_0 = CustomSampler.Create("CheckIfCameraUnderRain", false);

	// Token: 0x040043B2 RID: 17330
	private Bounds bounds_0;
}
