using System;
using UnityEngine;

// Token: 0x020008AF RID: 2223
public class LaserBeam : MonoBehaviour
{
	// Token: 0x06004868 RID: 18536 RVA: 0x001A7FFD File Offset: 0x001A61FD
	public void SetOwner(bool isYourPlayer)
	{
		this.bool_0 = isYourPlayer;
	}

	// Token: 0x06004869 RID: 18537 RVA: 0x00399814 File Offset: 0x00397A14
	public void Awake()
	{
		this.mesh_0 = new Mesh
		{
			name = "LaserBeam _pointMesh",
			vertices = new Vector3[]
			{
				new Vector3(-1f, -1f),
				new Vector3(1f, -1f),
				new Vector3(-1f, 1f),
				new Vector3(1f, 1f)
			},
			uv = new Vector2[]
			{
				new Vector2(0f, 0f),
				new Vector2(1f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 1f)
			},
			triangles = new int[]
			{
				0,
				1,
				3,
				3,
				2,
				0
			}
		};
		this.mesh_0.RecalculateBounds();
		this.mesh_1 = new Mesh
		{
			name = "LaserBeam _beamMesh",
			vertices = new Vector3[]
			{
				new Vector3(-this.BeamSize, 0f),
				new Vector3(this.BeamSize, 0f),
				new Vector3(-this.BeamSize, 1f),
				new Vector3(this.BeamSize, 1f)
			},
			uv = new Vector2[]
			{
				new Vector2(0f, 0f),
				new Vector2(1f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 1f)
			},
			triangles = new int[]
			{
				0,
				1,
				3,
				3,
				2,
				0
			},
			bounds = new Bounds(new Vector3(this.BeamSize, this.BeamSize, this.MaxDistance * 0.5f), new Vector3(this.BeamSize * 2f, this.BeamSize * 2f, this.MaxDistance))
		};
		this.Mask |= LayerMask.GetMask(new string[]
		{
			"HitCollider"
		});
		this.materialPropertyBlock_0 = new MaterialPropertyBlock();
		this.materialPropertyBlock_1 = new MaterialPropertyBlock();
		this.method_0();
	}

	// Token: 0x0600486A RID: 18538 RVA: 0x001A8006 File Offset: 0x001A6206
	[ContextMenu("Reset")]
	public void Reset()
	{
		this.method_0();
	}

	// Token: 0x0600486B RID: 18539 RVA: 0x00399AB4 File Offset: 0x00397CB4
	public void method_0()
	{
		float @float = this.BeamMaterial.GetFloat(LaserBeam.int_5);
		Color color = this.BeamMaterial.GetColor(LaserBeam.int_4);
		GameObject gameObject = new GameObject("laserBeamLight");
		this.light_0 = gameObject.AddComponent<Light>();
		this.light_0.enabled = this.UsePointLight;
		this.light_0.type = LightType.Spot;
		this.light_0.color = color * @float;
		this.light_0.range = this.LightRange;
		this.light_0.cookie = this.Cookie;
		this.light_0.shadows = LightShadows.None;
		this.light_0.transform.SetParent(base.transform, true);
	}

	// Token: 0x0600486C RID: 18540 RVA: 0x00399B70 File Offset: 0x00397D70
	public void LateUpdate()
	{
		Vector3 forward = base.transform.forward;
		RaycastHit raycastHit;
		if (Physics.Raycast(base.transform.position + forward * this.RayStart, forward, out raycastHit, this.MaxDistance, this.Mask))
		{
			float value = Mathf.Lerp(this.PointSizeClose, this.PointSizeFar, raycastHit.distance / this.MaxDistance);
			float num = (1f - raycastHit.distance / this.MaxDistance) * this.IntensityFactor;
			this.materialPropertyBlock_0.SetFloat(LaserBeam.int_0, raycastHit.distance + this.RayStart);
			this.materialPropertyBlock_0.SetFloat(LaserBeam.int_1, num);
			this.materialPropertyBlock_1.SetFloat(LaserBeam.int_1, num);
			this.materialPropertyBlock_1.SetFloat(LaserBeam.int_2, value);
			this.materialPropertyBlock_1.SetFloat(LaserBeam.int_3, this.MaxDistance);
			Vector3 vector = raycastHit.point + (raycastHit.normal - forward).normalized * this.SurfaceOffsetForLight;
			this.light_0.transform.SetPositionAndRotation(vector, Quaternion.Lerp(Quaternion.LookRotation(raycastHit.point - vector, Vector3.up), base.transform.rotation, 0.25f));
			this.light_0.intensity = num * this.LightIntensity;
			this.light_0.spotAngle = Mathf.Lerp(this.AngleCloseFar.x, this.AngleCloseFar.y, raycastHit.distance / this.MaxDistance);
			Vector3 normal = raycastHit.normal;
			Graphics.DrawMesh(this.mesh_0, raycastHit.point, Quaternion.LookRotation(normal), this.PointMaterial, LayerMask.NameToLayer("Default"), null, 0, this.materialPropertyBlock_1);
		}
		else
		{
			this.light_0.intensity = 0f;
			this.materialPropertyBlock_0.SetFloat(LaserBeam.int_0, this.MaxDistance);
			this.materialPropertyBlock_0.SetFloat(LaserBeam.int_1, this.IntensityFactor);
		}
		Graphics.DrawMesh(this.mesh_1, base.transform.position, base.transform.rotation, this.BeamMaterial, LayerMask.NameToLayer("Default"), null, 0, this.materialPropertyBlock_0);
	}

	// Token: 0x0600486D RID: 18541 RVA: 0x001A800E File Offset: 0x001A620E
	public void OnDestroy()
	{
		UnityEngine.Object.Destroy(this.mesh_0);
		UnityEngine.Object.Destroy(this.mesh_1);
	}

	// Token: 0x04003DD2 RID: 15826
	public float RayStart = 0.1f;

	// Token: 0x04003DD3 RID: 15827
	public float MaxDistance = 100f;

	// Token: 0x04003DD4 RID: 15828
	public bool UsePointLight = true;

	// Token: 0x04003DD5 RID: 15829
	public Material BeamMaterial;

	// Token: 0x04003DD6 RID: 15830
	public Material PointMaterial;

	// Token: 0x04003DD7 RID: 15831
	public LayerMask Mask;

	// Token: 0x04003DD8 RID: 15832
	public float BeamSize;

	// Token: 0x04003DD9 RID: 15833
	public float PointSizeClose;

	// Token: 0x04003DDA RID: 15834
	public float PointSizeFar;

	// Token: 0x04003DDB RID: 15835
	public float SurfaceOffsetForLight;

	// Token: 0x04003DDC RID: 15836
	public float LightRange;

	// Token: 0x04003DDD RID: 15837
	public float LightIntensity;

	// Token: 0x04003DDE RID: 15838
	[SerializeField]
	private float IntensityFactor = 1f;

	// Token: 0x04003DDF RID: 15839
	public Texture Cookie;

	// Token: 0x04003DE0 RID: 15840
	public Vector2 AngleCloseFar = new Vector2(4f, 200f);

	// Token: 0x04003DE1 RID: 15841
	private bool bool_0;

	// Token: 0x04003DE2 RID: 15842
	private Mesh mesh_0;

	// Token: 0x04003DE3 RID: 15843
	private Mesh mesh_1;

	// Token: 0x04003DE4 RID: 15844
	private Light light_0;

	// Token: 0x04003DE5 RID: 15845
	private MaterialPropertyBlock materialPropertyBlock_0;

	// Token: 0x04003DE6 RID: 15846
	private MaterialPropertyBlock materialPropertyBlock_1;

	// Token: 0x04003DE7 RID: 15847
	private static readonly int int_0 = Shader.PropertyToID("_Distance");

	// Token: 0x04003DE8 RID: 15848
	private static readonly int int_1 = Shader.PropertyToID("_Intensity");

	// Token: 0x04003DE9 RID: 15849
	private static readonly int int_2 = Shader.PropertyToID("_Size");

	// Token: 0x04003DEA RID: 15850
	private static readonly int int_3 = Shader.PropertyToID("_MaxDist");

	// Token: 0x04003DEB RID: 15851
	private static readonly int int_4 = Shader.PropertyToID("_Color");

	// Token: 0x04003DEC RID: 15852
	private static readonly int int_5 = Shader.PropertyToID("_Factor");
}
