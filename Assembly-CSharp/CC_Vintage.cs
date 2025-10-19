using System;
using UnityEngine;

// Token: 0x02000088 RID: 136
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Vintage")]
public class CC_Vintage : CC_LookupFilter
{
	// Token: 0x06000370 RID: 880 RVA: 0x00275624 File Offset: 0x00273824
	public override void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		if (this.filter != this.m_CurrentFilter)
		{
			this.m_CurrentFilter = this.filter;
			if (this.filter == CC_Vintage.Filter.None)
			{
				this.lookupTexture = null;
			}
			else
			{
				this.lookupTexture = GClass861.Load<Texture2D>("Instagram/" + this.filter.ToString());
			}
		}
		base.OnRenderImage(source, destination);
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x04000287 RID: 647
	public CC_Vintage.Filter filter;

	// Token: 0x04000288 RID: 648
	protected CC_Vintage.Filter m_CurrentFilter;

	// Token: 0x020021F0 RID: 8688
	public enum Filter
	{
		// Token: 0x0400CF27 RID: 53031
		None,
		// Token: 0x0400CF28 RID: 53032
		K506,
		// Token: 0x0400CF29 RID: 53033
		Zabid,
		// Token: 0x0400CF2A RID: 53034
		Cognac,
		// Token: 0x0400CF2B RID: 53035
		Edwards,
		// Token: 0x0400CF2C RID: 53036
		Cheese,
		// Token: 0x0400CF2D RID: 53037
		LateGoose,
		// Token: 0x0400CF2E RID: 53038
		Bread,
		// Token: 0x0400CF2F RID: 53039
		Montreal,
		// Token: 0x0400CF30 RID: 53040
		Feather,
		// Token: 0x0400CF31 RID: 53041
		Jason,
		// Token: 0x0400CF32 RID: 53042
		Fahrenheit,
		// Token: 0x0400CF33 RID: 53043
		Owl,
		// Token: 0x0400CF34 RID: 53044
		Chillwave,
		// Token: 0x0400CF35 RID: 53045
		Albert,
		// Token: 0x0400CF36 RID: 53046
		Bayswater,
		// Token: 0x0400CF37 RID: 53047
		Atlanta,
		// Token: 0x0400CF38 RID: 53048
		Felicity,
		// Token: 0x0400CF39 RID: 53049
		Stefano,
		// Token: 0x0400CF3A RID: 53050
		Boost,
		// Token: 0x0400CF3B RID: 53051
		Emilia,
		// Token: 0x0400CF3C RID: 53052
		Doze,
		// Token: 0x0400CF3D RID: 53053
		Clifden,
		// Token: 0x0400CF3E RID: 53054
		Blender,
		// Token: 0x0400CF3F RID: 53055
		Tokyo,
		// Token: 0x0400CF40 RID: 53056
		Walk,
		// Token: 0x0400CF41 RID: 53057
		Olive,
		// Token: 0x0400CF42 RID: 53058
		Hotshot
	}
}
