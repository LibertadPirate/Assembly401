using System;
using UnityEngine;

// Token: 0x020008A7 RID: 2215
[ExecuteInEditMode]
public class AnalyticSource : MonoBehaviour
{
	// Token: 0x17000ACC RID: 2764
	// (get) Token: 0x0600483A RID: 18490 RVA: 0x001A7DA1 File Offset: 0x001A5FA1
	public int ActualDrawPriority
	{
		get
		{
			return this._drawPriority;
		}
	}

	// Token: 0x0600483B RID: 18491 RVA: 0x001A7DA9 File Offset: 0x001A5FA9
	public void Awake()
	{
		this.IsAutocullVisible = true;
		AmbientLight.AddAnalyticSource(this);
	}

	// Token: 0x0600483C RID: 18492 RVA: 0x001A7DB8 File Offset: 0x001A5FB8
	public virtual void Start()
	{
		this.UpdateSettings();
	}

	// Token: 0x0600483D RID: 18493 RVA: 0x001A7DC0 File Offset: 0x001A5FC0
	public virtual void OnEnable()
	{
		AmbientLight.AddAnalyticSource(this);
		this.UpdateSettings();
	}

	// Token: 0x0600483E RID: 18494 RVA: 0x001A7DCE File Offset: 0x001A5FCE
	public virtual void OnDisable()
	{
		AmbientLight.RemoveAnalyticSource(this);
	}

	// Token: 0x0600483F RID: 18495 RVA: 0x00398DC4 File Offset: 0x00396FC4
	public void UpdateSettings()
	{
		if (this.CubeControlHelper != null)
		{
			this.CubeScale = this.CubeControlHelper.localScale * 0.5f;
			this.CubeShift = this.CubeControlHelper.localPosition;
			this.CubeControlHelper.localRotation = Quaternion.identity;
		}
		if (this.MaterialPropertyBlock == null)
		{
			this.MaterialPropertyBlock = new MaterialPropertyBlock();
		}
		this.MaterialPropertyBlock.SetVector(AnalyticSource.int_0, this.CubeScale);
		this.MaterialPropertyBlock.SetVector(AnalyticSource.int_1, this.CubeShift);
		this.MaterialPropertyBlock.SetVector(AnalyticSource.int_2, this.DoorSize);
		this.MaterialPropertyBlock.SetVector(AnalyticSource.int_3, new Vector4(1f / this.FadeOut.x, 1f / this.FadeOut.y, 1f / this.FadeOut.z));
		this.MaterialPropertyBlock.SetFloat(AnalyticSource.int_4, 1f / this.FadeNormals);
		this.MaterialPropertyBlock.SetFloat(AnalyticSource.int_5, this.LightIntensity);
		this.MaterialPropertyBlock.SetFloat(AnalyticSource.int_6, this.LightIntensityMultiplicator);
		this.MaterialPropertyBlock.SetFloat(AnalyticSource.int_7, this.AddAmbient);
		this.MaterialPropertyBlock.SetFloat(AnalyticSource.int_8, this.CubeShift.z - this.CubeScale.z);
		Vector3 vector = this.CubeScale * 2f + this.CubeShift;
		float num = Mathf.Max(vector.x, Mathf.Max(vector.y, vector.z)) * 0.5f;
		num += 0.2f;
		num = Mathf.Sqrt(num * num * 3f) * 2f;
		this.Bounds = new Bounds(base.transform.position, new Vector3(num, num, num));
		this.LocalToWorldMatrix = base.transform.localToWorldMatrix;
		if (this.Culling != null)
		{
			this.Culling.Update();
		}
	}

	// Token: 0x04003D8D RID: 15757
	[GAttribute11("If you want to update settings or transform wile plaing, you should call UpdateSettins manually")]
	public bool IsAdditional;

	// Token: 0x04003D8E RID: 15758
	public float LightIntensity = 7f;

	// Token: 0x04003D8F RID: 15759
	[Range(0f, 8f)]
	public float LightIntensityMultiplicator = 1f;

	// Token: 0x04003D90 RID: 15760
	public float FadeNormals;

	// Token: 0x04003D91 RID: 15761
	public float AddAmbient;

	// Token: 0x04003D92 RID: 15762
	public Vector2 DoorSize = new Vector2(0.25f, 0.25f);

	// Token: 0x04003D93 RID: 15763
	public Vector3 CubeScale = new Vector4(1f, 1f, 1f);

	// Token: 0x04003D94 RID: 15764
	public Vector3 CubeShift = new Vector4(0f, 0f, 0f);

	// Token: 0x04003D95 RID: 15765
	public Vector3 FadeOut = new Vector3(0.25f, 0.25f, 0.25f);

	// Token: 0x04003D96 RID: 15766
	public Transform CubeControlHelper;

	// Token: 0x04003D97 RID: 15767
	public AmbientLight.CullingSettings Culling;

	// Token: 0x04003D98 RID: 15768
	public StencilShadow LinkedStencilShadow;

	// Token: 0x04003D99 RID: 15769
	[HideInInspector]
	public Bounds Bounds;

	// Token: 0x04003D9A RID: 15770
	[HideInInspector]
	public MaterialPropertyBlock MaterialPropertyBlock;

	// Token: 0x04003D9B RID: 15771
	[HideInInspector]
	public Matrix4x4 LocalToWorldMatrix;

	// Token: 0x04003D9C RID: 15772
	[HideInInspector]
	public int ShaderPath;

	// Token: 0x04003D9D RID: 15773
	public int DesiredDrawPriority = -1;

	// Token: 0x04003D9E RID: 15774
	[SerializeField]
	[HideInInspector]
	private int _drawPriority = -1;

	// Token: 0x04003D9F RID: 15775
	private static readonly int int_0 = Shader.PropertyToID("_CubeScale");

	// Token: 0x04003DA0 RID: 15776
	private static readonly int int_1 = Shader.PropertyToID("_CubeShift");

	// Token: 0x04003DA1 RID: 15777
	private static readonly int int_2 = Shader.PropertyToID("_DoorSize");

	// Token: 0x04003DA2 RID: 15778
	private static readonly int int_3 = Shader.PropertyToID("_FadeOut");

	// Token: 0x04003DA3 RID: 15779
	private static readonly int int_4 = Shader.PropertyToID("_FadeNormals");

	// Token: 0x04003DA4 RID: 15780
	private static readonly int int_5 = Shader.PropertyToID("_LightIntensity");

	// Token: 0x04003DA5 RID: 15781
	private static readonly int int_6 = Shader.PropertyToID("_LightIntensityMultiplicator");

	// Token: 0x04003DA6 RID: 15782
	private static readonly int int_7 = Shader.PropertyToID("_AddAmbient");

	// Token: 0x04003DA7 RID: 15783
	private static readonly int int_8 = Shader.PropertyToID("_CubeLightMinZ");

	// Token: 0x04003DA8 RID: 15784
	[NonSerialized]
	public bool IsAutocullVisible;

	// Token: 0x04003DA9 RID: 15785
	public static bool EnableAutoculling = true;

	// Token: 0x04003DAA RID: 15786
	public static bool EnableDraw = true;
}
