using System;
using UnityEngine;

// Token: 0x0200071D RID: 1821
public class GClass895
{
	// Token: 0x1700097E RID: 2430
	// (get) Token: 0x06003C15 RID: 15381 RVA: 0x0019F568 File Offset: 0x0019D768
	public bool IsActive
	{
		get
		{
			return AudioSettings.dspTime < this.EndTime;
		}
	}

	// Token: 0x1700097F RID: 2431
	// (get) Token: 0x06003C16 RID: 15382 RVA: 0x0019F577 File Offset: 0x0019D777
	// (set) Token: 0x06003C17 RID: 15383 RVA: 0x0019F57F File Offset: 0x0019D77F
	public Vector2 Radius
	{
		get
		{
			return this.Vector2_0;
		}
		set
		{
			this.Vector2_0 = value;
			this.Vector2_1 = this.Vector2_0 * this.Vector2_0;
		}
	}

	// Token: 0x17000980 RID: 2432
	// (get) Token: 0x06003C18 RID: 15384 RVA: 0x0019F59F File Offset: 0x0019D79F
	// (set) Token: 0x06003C19 RID: 15385 RVA: 0x0019F5A7 File Offset: 0x0019D7A7
	public float Rolloff
	{
		get
		{
			return this.Float_2;
		}
		set
		{
			this.Float_2 = value;
			this.Float_3 = this.Float_2 * this.Float_2;
		}
	}

	// Token: 0x06003C1A RID: 15386 RVA: 0x00361184 File Offset: 0x0035F384
	public bool IsChoked(Vector3 newPosition, Vector3 listener, float sqrDistance)
	{
		Vector3 normalized = (this.Position - listener).normalized;
		float t = Mathf.InverseLerp(25f, this.Float_3, sqrDistance);
		float num = Mathf.Lerp(this.Vector2_1.x, this.Vector2_1.y, t);
		return Vector3.SqrMagnitude(this.Position + normalized * (num - 0.2f) - newPosition) < num;
	}

	// Token: 0x04003191 RID: 12689
	[NonSerialized]
	public const float Float_0 = 25f;

	// Token: 0x04003192 RID: 12690
	[NonSerialized]
	public const float Float_1 = 0.2f;

	// Token: 0x04003193 RID: 12691
	public Vector3 Position;

	// Token: 0x04003194 RID: 12692
	public double EndTime;

	// Token: 0x04003195 RID: 12693
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x04003196 RID: 12694
	[NonSerialized]
	public Vector2 Vector2_1;

	// Token: 0x04003197 RID: 12695
	[NonSerialized]
	public float Float_2;

	// Token: 0x04003198 RID: 12696
	[NonSerialized]
	public float Float_3;
}
