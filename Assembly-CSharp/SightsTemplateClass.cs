using System;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001A0B RID: 6667
public class SightsTemplateClass : FunctionalModTemplateClass, GInterface404, IAdjustableOpticData
{
	// Token: 0x17002222 RID: 8738
	// (get) Token: 0x0600CBAA RID: 52138 RVA: 0x001FE64E File Offset: 0x001FC84E
	public int ScopesCount
	{
		get
		{
			return this.ScopesCount;
		}
	}

	// Token: 0x17002223 RID: 8739
	// (get) Token: 0x0600CBAB RID: 52139 RVA: 0x001FE656 File Offset: 0x001FC856
	public int[] ModesCount
	{
		get
		{
			return this.ModesCount;
		}
	}

	// Token: 0x17002224 RID: 8740
	// (get) Token: 0x0600CBAC RID: 52140 RVA: 0x001FE65E File Offset: 0x001FC85E
	public float[][] Zooms
	{
		get
		{
			return this.Zooms;
		}
	}

	// Token: 0x17002225 RID: 8741
	// (get) Token: 0x0600CBAD RID: 52141 RVA: 0x001FE666 File Offset: 0x001FC866
	public float[][] AimSensitivity
	{
		get
		{
			return this.AimSensitivity;
		}
	}

	// Token: 0x17002226 RID: 8742
	// (get) Token: 0x0600CBAE RID: 52142 RVA: 0x001FE66E File Offset: 0x001FC86E
	public int[][] CalibrationDistances
	{
		get
		{
			return this.CalibrationDistances;
		}
	}

	// Token: 0x17002227 RID: 8743
	// (get) Token: 0x0600CBAF RID: 52143 RVA: 0x001FE676 File Offset: 0x001FC876
	public string CustomAimPlane
	{
		get
		{
			return this.CustomAimPlane;
		}
	}

	// Token: 0x17002228 RID: 8744
	// (get) Token: 0x0600CBB0 RID: 52144 RVA: 0x001FE67E File Offset: 0x001FC87E
	public bool IsAdjustableOptic
	{
		get
		{
			return this.IsAdjustableOptic;
		}
	}

	// Token: 0x17002229 RID: 8745
	// (get) Token: 0x0600CBB1 RID: 52145 RVA: 0x001FE686 File Offset: 0x001FC886
	public Vector3 MinMaxFov
	{
		get
		{
			return this.MinMaxFov;
		}
	}

	// Token: 0x1700222A RID: 8746
	// (get) Token: 0x0600CBB2 RID: 52146 RVA: 0x001FE68E File Offset: 0x001FC88E
	public float ZoomSensitivity
	{
		get
		{
			return this.ZoomSensitivity;
		}
	}

	// Token: 0x1700222B RID: 8747
	// (get) Token: 0x0600CBB3 RID: 52147 RVA: 0x001FE696 File Offset: 0x001FC896
	public float AdjustableOpticSensitivity
	{
		get
		{
			return this.AdjustableOpticSensitivity;
		}
	}

	// Token: 0x1700222C RID: 8748
	// (get) Token: 0x0600CBB4 RID: 52148 RVA: 0x001FE69E File Offset: 0x001FC89E
	public float AdjustableOpticSensitivityMax
	{
		get
		{
			return this.AdjustableOpticSensitivityMax;
		}
	}

	// Token: 0x04009EE4 RID: 40676
	public int ScopesCount;

	// Token: 0x04009EE5 RID: 40677
	public float[][] AimSensitivity;

	// Token: 0x04009EE6 RID: 40678
	public int[] ModesCount;

	// Token: 0x04009EE7 RID: 40679
	public float[][] Zooms;

	// Token: 0x04009EE8 RID: 40680
	public int[][] CalibrationDistances;

	// Token: 0x04009EE9 RID: 40681
	public string CustomAimPlane;

	// Token: 0x04009EEA RID: 40682
	public bool IsAdjustableOptic;

	// Token: 0x04009EEB RID: 40683
	public Vector3 MinMaxFov;

	// Token: 0x04009EEC RID: 40684
	public float ZoomSensitivity;

	// Token: 0x04009EED RID: 40685
	public float AdjustableOpticSensitivity;

	// Token: 0x04009EEE RID: 40686
	public float AdjustableOpticSensitivityMax;
}
