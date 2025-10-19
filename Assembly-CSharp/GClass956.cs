using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000865 RID: 2149
public class GClass956
{
	// Token: 0x17000A8A RID: 2698
	// (get) Token: 0x06004582 RID: 17794 RVA: 0x001A5E23 File Offset: 0x001A4023
	// (set) Token: 0x06004583 RID: 17795 RVA: 0x001A5E2B File Offset: 0x001A402B
	public int DropNumber { get; set; }

	// Token: 0x06004584 RID: 17796 RVA: 0x001A5E34 File Offset: 0x001A4034
	public GClass956(Material material, float aspect)
	{
		this.Material_0 = new Material(material);
		this.Float_0 = aspect;
	}

	// Token: 0x06004585 RID: 17797 RVA: 0x001A5E4F File Offset: 0x001A404F
	public void Setup(Vector2 position, Vector3 scale, int dropNumber)
	{
		this.DropNumber = dropNumber;
		this.Vector2_0 = position;
		this.Vector3_0 = scale;
	}

	// Token: 0x06004586 RID: 17798 RVA: 0x001A5E66 File Offset: 0x001A4066
	public void SetLifetime(float lifetime)
	{
		this.Material_0.SetFloat(GClass956.Int_0, lifetime);
	}

	// Token: 0x06004587 RID: 17799 RVA: 0x00384054 File Offset: 0x00382254
	public void Draw()
	{
		float x = -this.Vector3_0.x;
		float x2 = this.Vector3_0.x;
		float y = -this.Vector3_0.y;
		float y2 = this.Vector3_0.y;
		Vector2 vector = new Vector2(x, y);
		Vector2 vector2 = new Vector2(x2, y);
		Vector2 vector3 = new Vector2(x2, y2);
		Vector2 vector4 = new Vector2(x, y2);
		this.Vector2_0.y = this.Vector2_0.y * -1f;
		vector += this.Vector2_0;
		vector2 += this.Vector2_0;
		vector3 += this.Vector2_0;
		vector4 += this.Vector2_0;
		vector.y *= this.Float_0;
		vector2.y *= this.Float_0;
		vector3.y *= this.Float_0;
		vector4.y *= this.Float_0;
		this.Material_0.SetPass(0);
		GL.Begin(7);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(vector.x, vector.y, 0f);
		GL.TexCoord2(1f, 0f);
		GL.Vertex3(vector2.x, vector2.y, 0f);
		GL.TexCoord2(1f, 1f);
		GL.Vertex3(vector3.x, vector3.y, 0f);
		GL.TexCoord2(0f, 1f);
		GL.Vertex3(vector4.x, vector4.y, 0f);
		GL.End();
	}

	// Token: 0x04003994 RID: 14740
	[NonSerialized]
	public Material Material_0;

	// Token: 0x04003995 RID: 14741
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x04003996 RID: 14742
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04003997 RID: 14743
	[NonSerialized]
	public static int Int_0 = Shader.PropertyToID("_Lifetime");

	// Token: 0x04003998 RID: 14744
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x04003999 RID: 14745
	[NonSerialized]
	public float Float_0;
}
