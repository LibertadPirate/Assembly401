using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000867 RID: 2151
public class GClass957
{
	// Token: 0x06004589 RID: 17801 RVA: 0x00384200 File Offset: 0x00382400
	public GClass957()
	{
		this.Float_1 = (new Vector2(0.5f, 1f) - new Vector2(0.5f, 0.5f)).magnitude;
	}

	// Token: 0x0600458A RID: 17802 RVA: 0x00384314 File Offset: 0x00382514
	public void Setup(Vector2 startScaleDimension, Vector2 endScaleDimension, Vector2 dropCountRange, Vector2 maxRayLength, Vector2 startXdistribution, Vector2 startYdistribution, Vector2 endXdistribution, Vector2 endYdistribution, float offGlassScaleMultiplier)
	{
		this.Vector2_0 = startScaleDimension;
		this.Vector2_1 = endScaleDimension;
		this.Vector2_2 = dropCountRange;
		this.Vector2_3 = maxRayLength;
		this.Vector2_4 = startXdistribution;
		this.Vector2_5 = startYdistribution;
		this.Vector2_6 = endXdistribution;
		this.Vector2_7 = endYdistribution;
		this.Float_2 = offGlassScaleMultiplier;
	}

	// Token: 0x0600458B RID: 17803 RVA: 0x00384368 File Offset: 0x00382568
	public Queue<GClass956> GetDropsPositions(Vector3 direction, Queue<GClass956> freeDrops)
	{
		if (direction.sqrMagnitude < Mathf.Epsilon)
		{
			direction = new Vector3(0f, 0f, -1f);
		}
		Queue<GClass956> queue = new Queue<GClass956>();
		float num;
		Vector2 a = this.method_1(direction, out num);
		num *= UnityEngine.Random.Range(this.Vector2_3.x, this.Vector2_3.y);
		int num2 = 1;
		Vector2 a2 = new Vector2(-direction.x, -direction.z);
		for (int i = 0; i < num2; i++)
		{
			float d = num / (float)num2 * ((float)i + 1f);
			float percent = ((float)i + 1f) / (float)num2;
			float x = this.method_0(this.Vector2_4, this.Vector2_6, percent, true);
			float y = this.method_0(this.Vector2_5, this.Vector2_7, percent, true);
			float num3 = this.method_0(this.Vector2_0, this.Vector2_1, percent, false);
			Vector2 vector = a + a2 * d + new Vector2(x, y);
			vector.x = Mathf.Clamp01(vector.x) * 2f - 1f;
			vector.y = Mathf.Clamp01(vector.y) * 2f - 1f;
			num3 *= 0.05f;
			num3 *= this.Float_3;
			num3 = Mathf.Max(num3, 0.15f);
			if (freeDrops.Count == 0)
			{
				return queue;
			}
			GClass956 gclass = freeDrops.Dequeue();
			gclass.Setup(vector, new Vector3(num3, num3, num3), i);
			queue.Enqueue(gclass);
		}
		return queue;
	}

	// Token: 0x0600458C RID: 17804 RVA: 0x00384508 File Offset: 0x00382708
	public Queue<GClass956> GetDropsPositionsBleeding(Vector3 direction, Queue<GClass956> freeDrops, bool isArterial)
	{
		if (direction.sqrMagnitude < Mathf.Epsilon)
		{
			direction = new Vector3(0f, 0f, -1f);
		}
		Queue<GClass956> queue = new Queue<GClass956>();
		float num;
		Vector2 a = this.method_1(direction, out num);
		num *= UnityEngine.Random.Range(this.Vector2_3.x, this.Vector2_3.y);
		float num2 = isArterial ? 2f : 1f;
		int num3 = UnityEngine.Random.Range(Mathf.FloorToInt(num2 * this.Vector2_2.x), Mathf.CeilToInt(num2 * this.Vector2_2.y));
		Vector2 a2 = new Vector2(-direction.x, -direction.z);
		for (int i = 0; i < num3; i++)
		{
			float d = num / (float)num3 * ((float)i + 1f);
			float percent = ((float)i + 1f) / (float)num3;
			float x = this.method_0(this.Vector2_4, this.Vector2_6, percent, true);
			float y = this.method_0(this.Vector2_5, this.Vector2_7, percent, true);
			float num4 = this.method_0(this.Vector2_0, this.Vector2_1, percent, false);
			Vector2 vector = a + a2 * d + new Vector2(x, y);
			vector.x = Mathf.Clamp01(vector.x) * 2f - 1f;
			vector.y = Mathf.Clamp01(vector.y) * 2f - 1f;
			num4 *= 0.05f;
			num4 *= this.Float_3;
			num4 = Mathf.Max(num4, 0.15f);
			if (freeDrops.Count == 0)
			{
				return queue;
			}
			GClass956 gclass = freeDrops.Dequeue();
			gclass.Setup(vector, new Vector3(num4, num4, num4), i);
			queue.Enqueue(gclass);
		}
		return queue;
	}

	// Token: 0x0600458D RID: 17805 RVA: 0x003846E4 File Offset: 0x003828E4
	public float method_0(Vector2 startDistribution, Vector2 endDistribution, float percent, bool signed = true)
	{
		Vector2 vector = percent * (endDistribution - startDistribution) + startDistribution;
		if (signed)
		{
			vector *= Mathf.Sign(UnityEngine.Random.Range(-1f, 1f));
		}
		return UnityEngine.Random.Range(vector.x, vector.y);
	}

	// Token: 0x0600458E RID: 17806 RVA: 0x00384738 File Offset: 0x00382938
	public Vector2 method_1(Vector3 direction, out float hypotenuse)
	{
		Vector2 rhs = new Vector2(Mathf.Abs(direction.x), Mathf.Abs(direction.z));
		rhs.Normalize();
		float num = Vector2.Dot(new Vector2(0f, 1f), rhs);
		if (num < this.Float_0)
		{
			num = Vector2.Dot(new Vector2(1f, 0f), rhs);
		}
		hypotenuse = this.Float_1 / num;
		return new Vector2(0.5f, 0.5f) + hypotenuse * new Vector2(direction.x, direction.z);
	}

	// Token: 0x0600458F RID: 17807 RVA: 0x001A5E8A File Offset: 0x001A408A
	public void ChangeGlassState(bool hasGlasses)
	{
		this.Float_3 = (hasGlasses ? 1f : this.Float_2);
	}

	// Token: 0x0400399E RID: 14750
	[NonSerialized]
	public Vector2 Vector2_0 = new Vector2(1.5f, 2.2f);

	// Token: 0x0400399F RID: 14751
	[NonSerialized]
	public Vector2 Vector2_1 = new Vector2(0.3f, 0.7f);

	// Token: 0x040039A0 RID: 14752
	[NonSerialized]
	public Vector2 Vector2_2 = new Vector2(5f, 10f);

	// Token: 0x040039A1 RID: 14753
	[NonSerialized]
	public Vector2 Vector2_3 = new Vector2(0.15f, 0.4f);

	// Token: 0x040039A2 RID: 14754
	[NonSerialized]
	public Vector2 Vector2_4 = new Vector2(0f, 0.075f);

	// Token: 0x040039A3 RID: 14755
	[NonSerialized]
	public Vector2 Vector2_5 = new Vector2(0f, 0.075f);

	// Token: 0x040039A4 RID: 14756
	[NonSerialized]
	public Vector2 Vector2_6 = new Vector2(0.05f, 0.3f);

	// Token: 0x040039A5 RID: 14757
	[NonSerialized]
	public Vector2 Vector2_7 = new Vector2(0.05f, 0.3f);

	// Token: 0x040039A6 RID: 14758
	[NonSerialized]
	public float Float_0 = Mathf.Cos(45f);

	// Token: 0x040039A7 RID: 14759
	[NonSerialized]
	public float Float_1;

	// Token: 0x040039A8 RID: 14760
	[NonSerialized]
	public float Float_2 = 1f;

	// Token: 0x040039A9 RID: 14761
	[NonSerialized]
	public float Float_3 = 1f;

	// Token: 0x040039AA RID: 14762
	[NonSerialized]
	public const float Float_4 = 2f;
}
