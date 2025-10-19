using System;
using UnityEngine;

namespace MultiFlare
{
	// Token: 0x020009A4 RID: 2468
	[Serializable]
	public class FlareSettings
	{
		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x060050EB RID: 20715 RVA: 0x001ADDF4 File Offset: 0x001ABFF4
		public BatchSettings NormalBatch
		{
			get
			{
				return this._normalBatch;
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x060050EC RID: 20716 RVA: 0x001ADDFC File Offset: 0x001ABFFC
		public BatchSettings ShitBatch
		{
			get
			{
				return this._shitBatch;
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x060050ED RID: 20717 RVA: 0x001ADE04 File Offset: 0x001AC004
		public FlareOverlapSettings FlareOverlapSettings
		{
			get
			{
				return this._flareOverlapSettings;
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x060050EE RID: 20718 RVA: 0x001ADE0C File Offset: 0x001AC00C
		public ProFlareAtlas Atlas
		{
			get
			{
				return this._atlas;
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x060050EF RID: 20719 RVA: 0x003CA820 File Offset: 0x003C8A20
		public bool IsPopulated
		{
			get
			{
				return this._atlas && this._normalBatch.Material && this._shitBatch.Material && this._flareOverlapSettings.Material;
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (set) Token: 0x060050F0 RID: 20720 RVA: 0x001ADE14 File Offset: 0x001AC014
		public bool IsNvEnabled
		{
			set
			{
				this._normalBatch.IsNvEnabled = value;
				this._shitBatch.IsNvEnabled = value;
				this._flareOverlapSettings.IsNvEnabled = value;
			}
		}

		// Token: 0x060050F1 RID: 20721 RVA: 0x001ADE3A File Offset: 0x001AC03A
		public void SetBlindnessProtectionFactor(float value)
		{
			this._normalBatch.SetBlindnessProtectionFactor(value);
			this._shitBatch.SetBlindnessProtectionFactor(value);
			this._flareOverlapSettings.SetBlindnessProtectionFactor(value);
		}

		// Token: 0x0400479E RID: 18334
		[SerializeField]
		[GAttribute27]
		public ProFlareAtlas _atlas;

		// Token: 0x0400479F RID: 18335
		[SerializeField]
		public BatchSettings _normalBatch;

		// Token: 0x040047A0 RID: 18336
		[SerializeField]
		public BatchSettings _shitBatch;

		// Token: 0x040047A1 RID: 18337
		[SerializeField]
		public FlareOverlapSettings _flareOverlapSettings;
	}
}
