using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x0200087A RID: 2170
[ExecuteInEditMode]
public class StaticDeferredDecal : MonoBehaviour
{
	// Token: 0x17000A9D RID: 2717
	// (get) Token: 0x0600461E RID: 17950 RVA: 0x001A654C File Offset: 0x001A474C
	public int DecalQueue
	{
		get
		{
			return this._decalQueue;
		}
	}

	// Token: 0x17000A9E RID: 2718
	// (get) Token: 0x0600461F RID: 17951 RVA: 0x001A6554 File Offset: 0x001A4754
	// (set) Token: 0x06004620 RID: 17952 RVA: 0x001A655C File Offset: 0x001A475C
	public Material DecalMaterial
	{
		get
		{
			return this._material;
		}
		set
		{
			this._material = value;
		}
	}

	// Token: 0x140000E3 RID: 227
	// (add) Token: 0x06004621 RID: 17953 RVA: 0x00387B68 File Offset: 0x00385D68
	// (remove) Token: 0x06004622 RID: 17954 RVA: 0x00387B9C File Offset: 0x00385D9C
	public static event Action<StaticDeferredDecal, bool> OnDecalRegister
	{
		[CompilerGenerated]
		add
		{
			Action<StaticDeferredDecal, bool> action = StaticDeferredDecal.action_2;
			Action<StaticDeferredDecal, bool> action2;
			do
			{
				action2 = action;
				Action<StaticDeferredDecal, bool> value2 = (Action<StaticDeferredDecal, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<StaticDeferredDecal, bool>>(ref StaticDeferredDecal.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<StaticDeferredDecal, bool> action = StaticDeferredDecal.action_2;
			Action<StaticDeferredDecal, bool> action2;
			do
			{
				action2 = action;
				Action<StaticDeferredDecal, bool> value2 = (Action<StaticDeferredDecal, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<StaticDeferredDecal, bool>>(ref StaticDeferredDecal.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000E4 RID: 228
	// (add) Token: 0x06004623 RID: 17955 RVA: 0x00387BD0 File Offset: 0x00385DD0
	// (remove) Token: 0x06004624 RID: 17956 RVA: 0x00387C04 File Offset: 0x00385E04
	public static event Action<StaticDeferredDecal, bool> OnDecalUnregister
	{
		[CompilerGenerated]
		add
		{
			Action<StaticDeferredDecal, bool> action = StaticDeferredDecal.action_3;
			Action<StaticDeferredDecal, bool> action2;
			do
			{
				action2 = action;
				Action<StaticDeferredDecal, bool> value2 = (Action<StaticDeferredDecal, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<StaticDeferredDecal, bool>>(ref StaticDeferredDecal.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<StaticDeferredDecal, bool> action = StaticDeferredDecal.action_3;
			Action<StaticDeferredDecal, bool> action2;
			do
			{
				action2 = action;
				Action<StaticDeferredDecal, bool> value2 = (Action<StaticDeferredDecal, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<StaticDeferredDecal, bool>>(ref StaticDeferredDecal.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000A9F RID: 2719
	// (get) Token: 0x06004625 RID: 17957 RVA: 0x001A6565 File Offset: 0x001A4765
	// (set) Token: 0x06004626 RID: 17958 RVA: 0x001A656D File Offset: 0x001A476D
	public Texture2D Tex { get; set; }

	// Token: 0x17000AA0 RID: 2720
	// (get) Token: 0x06004627 RID: 17959 RVA: 0x001A6576 File Offset: 0x001A4776
	public Color Tint
	{
		get
		{
			return this._tint;
		}
	}

	// Token: 0x06004628 RID: 17960 RVA: 0x00387C38 File Offset: 0x00385E38
	public void Awake()
	{
		if (this._material == null)
		{
			base.enabled = false;
			return;
		}
		this.method_0();
		if ((double)(this.UpperRightPixel - this.LowerLeftPixel).sqrMagnitude < 0.0001)
		{
			this.UpperRightPixel = new Vector2((float)(this.Tex.width - 1), (float)(this.Tex.height - 1));
			this.LowerLeftPixel = Vector2.zero;
		}
	}

	// Token: 0x06004629 RID: 17961 RVA: 0x001A657E File Offset: 0x001A477E
	public void method_0()
	{
		this.Tex = (this._material.GetTexture(StaticDeferredDecal.int_0) as Texture2D);
	}

	// Token: 0x0600462A RID: 17962 RVA: 0x00387CB8 File Offset: 0x00385EB8
	public Vector4 GetUVStartEnd()
	{
		if (this.Tex == null)
		{
			this.method_0();
		}
		if (this.Tex == null)
		{
			return Vector4.zero;
		}
		int width = this.Tex.width;
		int height = this.Tex.height;
		return new Vector4(this.LowerLeftPixel.x / (float)width, this.LowerLeftPixel.y / (float)height, this.UpperRightPixel.x / (float)width, this.UpperRightPixel.y / (float)height);
	}

	// Token: 0x0600462B RID: 17963 RVA: 0x001A659B File Offset: 0x001A479B
	public Vector4 GetNormalEdgeClipAndFadeoff()
	{
		return new Vector4(this._normalClip, this._normalAlphaFadeoff, this._edgeClip * 0.5f, this._edgeAlphaFadeoff);
	}

	// Token: 0x0600462C RID: 17964 RVA: 0x001A65C0 File Offset: 0x001A47C0
	public void OnEnable()
	{
		Action<StaticDeferredDecal, bool> action = StaticDeferredDecal.action_2;
		if (action == null)
		{
			return;
		}
		action(this, true);
	}

	// Token: 0x0600462D RID: 17965 RVA: 0x001A65D3 File Offset: 0x001A47D3
	public void OnDisable()
	{
		Action<StaticDeferredDecal, bool> action = StaticDeferredDecal.action_3;
		if (action == null)
		{
			return;
		}
		action(this, true);
	}

	// Token: 0x0600462E RID: 17966 RVA: 0x001A65E6 File Offset: 0x001A47E6
	public void Refresh()
	{
		this.Awake();
	}

	// Token: 0x04003A8C RID: 14988
	[HideInInspector]
	public Vector2 LowerLeftPixel = Vector2.zero;

	// Token: 0x04003A8D RID: 14989
	[HideInInspector]
	public Vector2 UpperRightPixel = Vector2.zero;

	// Token: 0x04003A8E RID: 14990
	[SerializeField]
	public Material _material;

	// Token: 0x04003A8F RID: 14991
	[SerializeField]
	[Range(0f, 9f)]
	private int _decalQueue;

	// Token: 0x04003A90 RID: 14992
	[SerializeField]
	[Range(-1f, 1f)]
	private float _normalClip = 0.8f;

	// Token: 0x04003A91 RID: 14993
	[SerializeField]
	private float _normalAlphaFadeoff = 10f;

	// Token: 0x04003A92 RID: 14994
	[SerializeField]
	[Range(0f, 1f)]
	private float _edgeClip;

	// Token: 0x04003A93 RID: 14995
	[SerializeField]
	private float _edgeAlphaFadeoff = 1f;

	// Token: 0x04003A94 RID: 14996
	[SerializeField]
	private Color _tint = Color.white;

	// Token: 0x04003A95 RID: 14997
	private Action action_0;

	// Token: 0x04003A96 RID: 14998
	private Action action_1;

	// Token: 0x04003A97 RID: 14999
	private Vector3 vector3_0;

	// Token: 0x04003A98 RID: 15000
	private Quaternion quaternion_0;

	// Token: 0x04003A99 RID: 15001
	private Vector3 vector3_1;

	// Token: 0x04003A9A RID: 15002
	[CompilerGenerated]
	private static Action<StaticDeferredDecal, bool> action_2;

	// Token: 0x04003A9B RID: 15003
	[CompilerGenerated]
	private static Action<StaticDeferredDecal, bool> action_3;

	// Token: 0x04003A9C RID: 15004
	private static readonly int int_0 = Shader.PropertyToID("_MainTex");

	// Token: 0x04003A9D RID: 15005
	private static readonly int int_1 = Shader.PropertyToID("uvStartEnd");

	// Token: 0x04003A9E RID: 15006
	private static readonly int int_2 = Shader.PropertyToID("tint");

	// Token: 0x04003A9F RID: 15007
	[CompilerGenerated]
	private Texture2D texture2D_0;

	// Token: 0x04003AA0 RID: 15008
	[HideInInspector]
	public Vector2 LastTexSize = Vector2.zero;
}
