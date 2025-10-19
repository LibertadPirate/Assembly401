using System;
using UnityEngine;

// Token: 0x02000908 RID: 2312
public class GClass982
{
	// Token: 0x17000AF0 RID: 2800
	// (get) Token: 0x06004AD2 RID: 19154 RVA: 0x003AB1E8 File Offset: 0x003A93E8
	public Vector3 Centroid
	{
		get
		{
			Vector3 vector = GClass982.Points[this.I0];
			Vector3 vector2 = GClass982.Points[this.I1];
			Vector3 vector3 = GClass982.Points[this.I2];
			return new Vector3(vector.x + vector2.x + vector3.x, vector.y + vector2.y + vector3.y, vector.z + vector2.z + vector3.z) / 3f;
		}
	}

	// Token: 0x06004AD3 RID: 19155 RVA: 0x001A9850 File Offset: 0x001A7A50
	public GClass982(int i0, int i1, int i2)
	{
		this.I0 = i0;
		this.I1 = i1;
		this.I2 = i2;
		this.method_0();
	}

	// Token: 0x06004AD4 RID: 19156 RVA: 0x003AB274 File Offset: 0x003A9474
	public void method_0()
	{
		Vector3 vector = GClass982.Points[this.I0];
		Vector3 vector2 = GClass982.Points[this.I1];
		Vector3 vector3 = GClass982.Points[this.I2];
		this.A = vector.y * (vector2.z - vector3.z) + vector2.y * (vector3.z - vector.z) + vector3.y * (vector.z - vector2.z);
		this.B = vector.z * (vector2.x - vector3.x) + vector2.z * (vector3.x - vector.x) + vector3.z * (vector.x - vector2.x);
		this.C = vector.x * (vector2.y - vector3.y) + vector2.x * (vector3.y - vector.y) + vector3.x * (vector.y - vector2.y);
		this.D = -(vector.x * (vector2.y * vector3.z - vector3.y * vector2.z) + vector2.x * (vector3.y * vector.z - vector.y * vector3.z) + vector3.x * (vector.y * vector2.z - vector2.y * vector.z));
	}

	// Token: 0x06004AD5 RID: 19157 RVA: 0x003AB3F0 File Offset: 0x003A95F0
	public bool IsVisible(Vector3 p)
	{
		return (double)this.A * (double)p.x + (double)this.B * (double)p.y + (double)this.C * (double)p.z + (double)this.D >= 0.0;
	}

	// Token: 0x06004AD6 RID: 19158 RVA: 0x003AB444 File Offset: 0x003A9644
	public void Flip()
	{
		int i = this.I0;
		this.I0 = this.I1;
		this.I1 = i;
		this.method_0();
	}

	// Token: 0x0400416A RID: 16746
	public static Vector3[] Points;

	// Token: 0x0400416B RID: 16747
	public int I0;

	// Token: 0x0400416C RID: 16748
	public int I1;

	// Token: 0x0400416D RID: 16749
	public int I2;

	// Token: 0x0400416E RID: 16750
	public float A;

	// Token: 0x0400416F RID: 16751
	public float B;

	// Token: 0x04004170 RID: 16752
	public float C;

	// Token: 0x04004171 RID: 16753
	public float D;
}
