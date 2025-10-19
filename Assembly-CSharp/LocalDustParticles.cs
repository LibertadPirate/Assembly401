using System;
using UnityEngine;

// Token: 0x02000888 RID: 2184
[ExecuteInEditMode]
public class LocalDustParticles : MonoBehaviour
{
	// Token: 0x060046F7 RID: 18167 RVA: 0x0038D1B4 File Offset: 0x0038B3B4
	public void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Color particlesColor = this.ParticlesColor;
		particlesColor.a *= 0.1f;
		Gizmos.color = particlesColor;
		Gizmos.DrawCube(new Vector3(0f, 0f, 0f), new Vector3(1f, 1f, 1f));
		particlesColor.a = 0.5f;
		Gizmos.color = particlesColor;
		Gizmos.DrawWireCube(new Vector3(0f, 0f, 0f), new Vector3(1f, 1f, 1f));
		if (this.PurticlesParent == null)
		{
			return;
		}
		if (this.matrix4x4_0 != base.transform.localToWorldMatrix || this.int_0 != this.Count || this.float_0 != this.SideSpeed || this.color_0 != this.ParticlesColor || this.float_1 != this.AlphaRandomness || this.float_2 != this.SizeRandomness)
		{
			this.color_0 = this.ParticlesColor;
			this.float_0 = this.SideSpeed;
			this.int_0 = this.Count;
			this.matrix4x4_0 = base.transform.localToWorldMatrix;
			this.float_1 = this.AlphaRandomness;
			this.float_2 = this.SizeRandomness;
			this.PurticlesParent.GenerateMesh();
		}
	}

	// Token: 0x060046F8 RID: 18168 RVA: 0x001A6E14 File Offset: 0x001A5014
	public void OnEnable()
	{
	}

	// Token: 0x04003B64 RID: 15204
	public LocalDustParticlesParent PurticlesParent;

	// Token: 0x04003B65 RID: 15205
	public int Count = 100;

	// Token: 0x04003B66 RID: 15206
	public Color ParticlesColor = Color.white;

	// Token: 0x04003B67 RID: 15207
	public float AlphaRandomness;

	// Token: 0x04003B68 RID: 15208
	public float SizeRandomness;

	// Token: 0x04003B69 RID: 15209
	public float SideSpeed;

	// Token: 0x04003B6A RID: 15210
	private Matrix4x4 matrix4x4_0;

	// Token: 0x04003B6B RID: 15211
	private int int_0;

	// Token: 0x04003B6C RID: 15212
	private float float_0;

	// Token: 0x04003B6D RID: 15213
	private Color color_0;

	// Token: 0x04003B6E RID: 15214
	private float float_1;

	// Token: 0x04003B6F RID: 15215
	private float float_2;
}
