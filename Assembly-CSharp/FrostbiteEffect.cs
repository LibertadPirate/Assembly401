using System;
using UnityEngine;

// Token: 0x02000890 RID: 2192
public class FrostbiteEffect : MonoBehaviour
{
	// Token: 0x17000AB7 RID: 2743
	// (get) Token: 0x06004740 RID: 18240 RVA: 0x0038EAFC File Offset: 0x0038CCFC
	public Material Material_0
	{
		get
		{
			if (this._shader == null)
			{
				this._shader = Shader.Find("Hidden/FrostbiteEffect");
			}
			if (this.material_0 == null)
			{
				this.material_0 = new Material(this._shader)
				{
					hideFlags = HideFlags.HideAndDontSave
				};
			}
			return this.material_0;
		}
	}

	// Token: 0x17000AB8 RID: 2744
	// (get) Token: 0x06004741 RID: 18241 RVA: 0x001A71CD File Offset: 0x001A53CD
	// (set) Token: 0x06004742 RID: 18242 RVA: 0x001A71D5 File Offset: 0x001A53D5
	public float Radius
	{
		get
		{
			return this._radius;
		}
		set
		{
			this._radius = value;
		}
	}

	// Token: 0x17000AB9 RID: 2745
	// (get) Token: 0x06004743 RID: 18243 RVA: 0x001A71DE File Offset: 0x001A53DE
	public float Speed
	{
		get
		{
			return this._speed;
		}
	}

	// Token: 0x06004744 RID: 18244 RVA: 0x001A71E6 File Offset: 0x001A53E6
	public void Awake()
	{
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x06004745 RID: 18245 RVA: 0x0038EB54 File Offset: 0x0038CD54
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestination(out source, out destination);
		}
		if (this._opacity > 0f && this._radius < 1f)
		{
			this.Material_0.SetColor(FrostbiteEffect.int_0, this._baseColor);
			this.Material_0.SetTexture(FrostbiteEffect.int_1, this._baseColorMap);
			this.Material_0.SetTexture(FrostbiteEffect.int_2, this._normalMap);
			this.Material_0.SetVector(FrostbiteEffect.int_4, new Vector4(this._opacity, this._distortion, this._radius, this._falloff));
			this.Material_0.SetVector(FrostbiteEffect.int_3, this._tiling);
			this.Material_0.SetVector(FrostbiteEffect.int_5, this._shapeRadius);
			Graphics.Blit(source, destination, this.Material_0);
			if (this.ssaapropagator_0 != null)
			{
				this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
			}
			return;
		}
		GClass860.BlitOrCopy(source, destination);
	}

	// Token: 0x06004746 RID: 18246 RVA: 0x001A71F4 File Offset: 0x001A53F4
	public void OnDestroy()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		if (this.material_0)
		{
			GClass972.SafeDestroy(this.material_0);
		}
	}

	// Token: 0x04003BC1 RID: 15297
	private const string string_0 = "Hidden/FrostbiteEffect";

	// Token: 0x04003BC2 RID: 15298
	private static readonly int int_0 = Shader.PropertyToID("_BaseColor");

	// Token: 0x04003BC3 RID: 15299
	private static readonly int int_1 = Shader.PropertyToID("_BaseColorMap");

	// Token: 0x04003BC4 RID: 15300
	private static readonly int int_2 = Shader.PropertyToID("_NormalMap");

	// Token: 0x04003BC5 RID: 15301
	private static readonly int int_3 = Shader.PropertyToID("_Tiling");

	// Token: 0x04003BC6 RID: 15302
	private static readonly int int_4 = Shader.PropertyToID("_ODRF");

	// Token: 0x04003BC7 RID: 15303
	private static readonly int int_5 = Shader.PropertyToID("_ShapeRadius");

	// Token: 0x04003BC8 RID: 15304
	private SSAAPropagator ssaapropagator_0;

	// Token: 0x04003BC9 RID: 15305
	private Material material_0;

	// Token: 0x04003BCA RID: 15306
	[SerializeField]
	private Shader _shader;

	// Token: 0x04003BCB RID: 15307
	[SerializeField]
	private Color _baseColor = new Color(0.1607843f, 0.282353f, 0.4352941f, 0.6f);

	// Token: 0x04003BCC RID: 15308
	[SerializeField]
	private Texture2D _baseColorMap;

	// Token: 0x04003BCD RID: 15309
	[SerializeField]
	private Texture2D _normalMap;

	// Token: 0x04003BCE RID: 15310
	[SerializeField]
	private Vector2 _tiling = Vector2.one;

	// Token: 0x04003BCF RID: 15311
	[SerializeField]
	[Range(0f, 1f)]
	private float _speed = 0.15f;

	// Token: 0x04003BD0 RID: 15312
	[SerializeField]
	[Range(0f, 1f)]
	private float _opacity = 0.75f;

	// Token: 0x04003BD1 RID: 15313
	[SerializeField]
	[Range(0f, 1f)]
	private float _distortion = 0.25f;

	// Token: 0x04003BD2 RID: 15314
	[SerializeField]
	[Range(0f, 1f)]
	private float _radius = 1f;

	// Token: 0x04003BD3 RID: 15315
	[SerializeField]
	private Vector2 _shapeRadius = new Vector2(0.8f, 1f);

	// Token: 0x04003BD4 RID: 15316
	[SerializeField]
	[Range(0f, 5f)]
	private float _falloff = 1.5f;
}
