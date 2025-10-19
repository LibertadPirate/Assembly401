using System;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x02001359 RID: 4953
	public class EmissionFlicker : Flicker
	{
		// Token: 0x1700176C RID: 5996
		// (get) Token: 0x06009E96 RID: 40598 RVA: 0x001E161A File Offset: 0x001DF81A
		// (set) Token: 0x06009E97 RID: 40599 RVA: 0x004DD9EC File Offset: 0x004DBBEC
		public float Single_0
		{
			get
			{
				return this.float_0;
			}
			set
			{
				if (Mathf.Approximately(this.float_0, value))
				{
					return;
				}
				this.float_0 = value;
				if (this.materialPropertyBlock_0 == null)
				{
					this.method_0();
				}
				this.materialPropertyBlock_0.SetFloat(EmissionFlicker.int_0, this.float_0);
				this._meshRenderer.SetPropertyBlock(this.materialPropertyBlock_0);
			}
		}

		// Token: 0x06009E98 RID: 40600 RVA: 0x001E1622 File Offset: 0x001DF822
		public override void Awake()
		{
			base.Awake();
			this.method_0();
		}

		// Token: 0x06009E99 RID: 40601 RVA: 0x001E1630 File Offset: 0x001DF830
		public void method_0()
		{
			this.materialPropertyBlock_0 = new MaterialPropertyBlock();
		}

		// Token: 0x06009E9A RID: 40602 RVA: 0x001E163D File Offset: 0x001DF83D
		public override void OnDestroy()
		{
			this._meshRenderer = null;
			base.OnDestroy();
		}

		// Token: 0x06009E9B RID: 40603 RVA: 0x004DDA44 File Offset: 0x004DBC44
		public override void ManualUpdate()
		{
			float num = this.TimeShift + Time.time * this.Frequency;
			this.Single_0 = (this.FullRandomCurve ? ((this.IntensityShift + Mathf.PerlinNoise(num, this.RandomSeed) * this.Intensity) * this.CullingCoef) : ((this.IntensityShift + this.Curve.Evaluate(num) * this.Intensity) * this.CullingCoef));
		}

		// Token: 0x040080D0 RID: 32976
		private static readonly int int_0 = Shader.PropertyToID("_EmissionVisibility");

		// Token: 0x040080D1 RID: 32977
		[SerializeField]
		private MeshRenderer _meshRenderer;

		// Token: 0x040080D2 RID: 32978
		private float float_0 = float.MaxValue;

		// Token: 0x040080D3 RID: 32979
		private MaterialPropertyBlock materialPropertyBlock_0;
	}
}
