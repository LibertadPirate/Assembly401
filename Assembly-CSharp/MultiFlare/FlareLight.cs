using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace MultiFlare
{
	// Token: 0x020009B9 RID: 2489
	[ExecuteInEditMode]
	[HelpURL("https://eodproject.atlassian.net/wiki/spaces/FRONT/pages/1254981646/Unity.#Flare")]
	public class FlareLight : MonoBehaviour
	{
		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x06005166 RID: 20838 RVA: 0x001AE5BE File Offset: 0x001AC7BE
		public static string ScalePropertyName
		{
			get
			{
				return "_totalScale";
			}
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06005167 RID: 20839 RVA: 0x001AE5C5 File Offset: 0x001AC7C5
		public static string AlphaPropertyName
		{
			get
			{
				return "_totalAlpha";
			}
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06005168 RID: 20840 RVA: 0x001AE5CC File Offset: 0x001AC7CC
		public static string FlaresPropertyName
		{
			get
			{
				return "_flares";
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06005169 RID: 20841 RVA: 0x001AE5D3 File Offset: 0x001AC7D3
		public IReadOnlyList<Flare> Flares
		{
			get
			{
				return this._flares;
			}
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x0600516A RID: 20842 RVA: 0x001AE5DB File Offset: 0x001AC7DB
		public float Alpha
		{
			get
			{
				return this._totalAlpha;
			}
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x0600516B RID: 20843 RVA: 0x001AE5E3 File Offset: 0x001AC7E3
		public float Scale
		{
			get
			{
				return this._totalScale;
			}
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x0600516C RID: 20844 RVA: 0x001AE5EB File Offset: 0x001AC7EB
		public bool Enabled
		{
			get
			{
				return base.isActiveAndEnabled;
			}
		}

		// Token: 0x0600516D RID: 20845 RVA: 0x001AE5F3 File Offset: 0x001AC7F3
		public void OnDestroy()
		{
			if (!GClass1023.Instance.IsInitialized)
			{
				return;
			}
			GClass1023.Instance.RemoveLight(this);
			this.bool_0 = true;
		}

		// Token: 0x0600516E RID: 20846 RVA: 0x001AE614 File Offset: 0x001AC814
		public void SetAlpha(float value)
		{
			if (!GClass1023.Instance.IsInitialized)
			{
				return;
			}
			this._totalAlpha = value;
			GClass1023.Instance.AccessLightData(this).Alpha = this._totalAlpha;
		}

		// Token: 0x0600516F RID: 20847 RVA: 0x001AE640 File Offset: 0x001AC840
		public void SetScale(float value)
		{
			if (!GClass1023.Instance.IsInitialized)
			{
				return;
			}
			this._totalScale = value;
			GClass1023.Instance.AccessLightData(this).Scale = this._totalScale;
		}

		// Token: 0x06005170 RID: 20848 RVA: 0x001AE66C File Offset: 0x001AC86C
		public void OnEnable()
		{
			if (!GClass1023.Instance.IsInitialized)
			{
				return;
			}
			GClass1023.Instance.AddLight(this);
			GClass1023.Instance.AccessLightData(this).Enabled = true;
		}

		// Token: 0x06005171 RID: 20849 RVA: 0x001AE697 File Offset: 0x001AC897
		public void OnDisable()
		{
			if (GClass1023.Instance.IsInitialized && !this.bool_0)
			{
				GClass1023.Instance.AccessLightData(this).Enabled = false;
				return;
			}
		}

		// Token: 0x06005172 RID: 20850 RVA: 0x001AE6BF File Offset: 0x001AC8BF
		public void OnDrawGizmos()
		{
			Gizmos.DrawIcon(base.transform.position, "LensFlare Gizmo");
		}

		// Token: 0x040047F4 RID: 18420
		private bool bool_0;

		// Token: 0x040047F5 RID: 18421
		[Tooltip("Общий множитель размера всех флар для этого FlareLight")]
		[FormerlySerializedAs("_scale")]
		[FormerlySerializedAs("Scale")]
		[SerializeField]
		private float _totalScale = 1f;

		// Token: 0x040047F6 RID: 18422
		[Tooltip("Общий множитель прозрачности всех флар для этого FlareLight")]
		[FormerlySerializedAs("_alpha")]
		[FormerlySerializedAs("Alpha")]
		[SerializeField]
		[Range(0f, 1f)]
		private float _totalAlpha = 1f;

		// Token: 0x040047F7 RID: 18423
		[SerializeField]
		[FormerlySerializedAs("Flares")]
		private Flare[] _flares;
	}
}
