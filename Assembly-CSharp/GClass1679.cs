using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000F2C RID: 3884
public class GClass1679
{
	// Token: 0x1700116E RID: 4462
	// (get) Token: 0x06007988 RID: 31112 RVA: 0x001C9491 File Offset: 0x001C7691
	// (set) Token: 0x06007989 RID: 31113 RVA: 0x001C9499 File Offset: 0x001C7699
	public Collider CurrentFoliageTrigger { get; set; }

	// Token: 0x1700116F RID: 4463
	// (get) Token: 0x0600798A RID: 31114 RVA: 0x001C94A2 File Offset: 0x001C76A2
	// (set) Token: 0x0600798B RID: 31115 RVA: 0x001C94AA File Offset: 0x001C76AA
	public Transform CurrentFoliageRoot { get; set; }

	// Token: 0x0600798C RID: 31116 RVA: 0x00464EDC File Offset: 0x004630DC
	public GClass1679()
	{
		int num = GClass1679.Vector3Int_0.x * GClass1679.Vector3Int_0.y * GClass1679.Vector3Int_0.z;
		this.HashSet_0 = new HashSet<int>(num);
		this.Vector3_2 = new Vector3[num];
	}

	// Token: 0x0600798D RID: 31117 RVA: 0x001C94B3 File Offset: 0x001C76B3
	public void SetOwnerCollider(CapsuleCollider playerCapsule)
	{
		this.CapsuleCollider_0 = playerCapsule;
	}

	// Token: 0x0600798E RID: 31118 RVA: 0x001C94BC File Offset: 0x001C76BC
	public void StayInTreeUpdate(Collider enteredCollider, Collider triggerCollider, bool isAI)
	{
		if (this.Bool_0)
		{
			this.Bool_0 = false;
			this.method_1(triggerCollider);
			this.CurrentFoliageTrigger = triggerCollider;
			this.CurrentFoliageRoot = ((triggerCollider != null) ? triggerCollider.transform.root : null);
		}
	}

	// Token: 0x0600798F RID: 31119 RVA: 0x00464F28 File Offset: 0x00463128
	public void LateUpdate()
	{
		if (Time.time >= this.Float_1 + 1f)
		{
			this.Float_1 = Time.time;
			this.Bool_0 = true;
			this.HashSet_0.Clear();
		}
		this.FoliageIntersectionPercent = (float)this.HashSet_0.Count * this.Float_2 / this.Float_5;
	}

	// Token: 0x06007990 RID: 31120 RVA: 0x001C94F9 File Offset: 0x001C76F9
	public void RecalculateLocalPoints()
	{
		if (this.CapsuleCollider_0 == null)
		{
			return;
		}
		this.HashSet_0.Clear();
		this.method_0(this.CapsuleCollider_0, out this.Float_2, out this.Vector3_0);
	}

	// Token: 0x06007991 RID: 31121 RVA: 0x001C952D File Offset: 0x001C772D
	public void DrawGizmosFoliageIntersection(bool isAI, Player player)
	{
	}

	// Token: 0x06007992 RID: 31122 RVA: 0x00464F88 File Offset: 0x00463188
	public static bool smethod_0(Vector3 pointToCheckWorld, Vector3 capsuleCenterWorld, float capsuleHeight, float capsuleRadius, Quaternion capsuleRotationWorld, Vector3 worldScale, out Vector3 pointToCheckLocal)
	{
		float num = capsuleHeight * worldScale.y;
		float num2 = capsuleRadius * ((worldScale.x + worldScale.z) * 0.5f);
		float num3 = num2 * num2;
		pointToCheckLocal = Quaternion.Inverse(capsuleRotationWorld) * (pointToCheckWorld - capsuleCenterWorld);
		float num4 = num * 0.5f - num2;
		float y = Mathf.Clamp(pointToCheckLocal.y, -num4, num4);
		Vector3 b = new Vector3(0f, y, 0f);
		return (pointToCheckLocal - b).sqrMagnitude <= num3;
	}

	// Token: 0x06007993 RID: 31123 RVA: 0x0046501C File Offset: 0x0046321C
	public void method_0(CapsuleCollider capsuleCollider, out float stepVolume, out Vector3 stepSize)
	{
		Vector3 min = capsuleCollider.bounds.min;
		Vector3 size = capsuleCollider.bounds.size;
		stepSize = new Vector3(size.x / (float)GClass1679.Vector3Int_0.x, size.y / (float)GClass1679.Vector3Int_0.y, size.z / (float)GClass1679.Vector3Int_0.z);
		stepVolume = stepSize.x * stepSize.y * stepSize.z;
		this.Transform_1 = capsuleCollider.transform;
		this.Vector3_1 = capsuleCollider.bounds.center;
		this.Float_3 = capsuleCollider.radius;
		this.Float_4 = capsuleCollider.height;
		this.Float_5 = 0f;
		ushort num = 0;
		float num2 = min.x + stepSize.x * 0.5f;
		for (float num3 = 0f; num3 < (float)GClass1679.Vector3Int_0.x; num3 += 1f)
		{
			float num4 = min.y + stepSize.y * 0.5f;
			for (float num5 = 0f; num5 < (float)GClass1679.Vector3Int_0.y; num5 += 1f)
			{
				float num6 = min.z + stepSize.z * 0.5f;
				for (float num7 = 0f; num7 < (float)GClass1679.Vector3Int_0.z; num7 += 1f)
				{
					Vector3 vector;
					if (GClass1679.smethod_0(new Vector3(num2, num4, num6), this.Vector3_1, this.Float_4, this.Float_3, this.Transform_1.rotation, this.Transform_1.lossyScale, out vector))
					{
						this.Vector3_2[(int)num] = vector;
						this.Float_5 += stepVolume;
						num += 1;
					}
					num6 += stepSize.z;
				}
				num4 += stepSize.y;
			}
			num2 += stepSize.x;
		}
	}

	// Token: 0x06007994 RID: 31124 RVA: 0x001C952F File Offset: 0x001C772F
	public float method_1(Collider colliderToCheck)
	{
		return Mathf.Clamp01(this.method_2(colliderToCheck) / this.Float_5);
	}

	// Token: 0x06007995 RID: 31125 RVA: 0x00465218 File Offset: 0x00463418
	public float method_2(Collider colliderToCheck)
	{
		Vector3 lossyScale = colliderToCheck.transform.lossyScale;
		Vector3 center = colliderToCheck.bounds.center;
		float num = 0f;
		CapsuleCollider capsuleCollider = colliderToCheck as CapsuleCollider;
		if (capsuleCollider == null)
		{
			SphereCollider sphereCollider = colliderToCheck as SphereCollider;
			if (sphereCollider == null)
			{
				return 0f;
			}
			float num2 = sphereCollider.radius * Mathf.Max(new float[]
			{
				Mathf.Abs(lossyScale.x),
				Mathf.Abs(lossyScale.y),
				Mathf.Abs(lossyScale.z)
			});
			float num3 = num2 * num2;
			Vector3 a = Quaternion.Inverse(this.Transform_1.rotation) * (center - this.CapsuleCollider_0.bounds.center);
			for (int i = 0; i < this.Vector3_2.Length; i++)
			{
				Vector3 b = this.Vector3_2[i];
				if (a.SqrDistance(b) <= num3)
				{
					num += this.Float_2;
					this.HashSet_0.Add(i);
				}
			}
		}
		else
		{
			float radius = capsuleCollider.radius;
			for (int j = 0; j < this.Vector3_2.Length; j++)
			{
				Vector3 vector;
				if (GClass1679.smethod_0(this.Transform_1.rotation * this.Vector3_2[j] + this.CapsuleCollider_0.bounds.center, center, capsuleCollider.height, radius, capsuleCollider.transform.rotation, lossyScale, out vector))
				{
					num += this.Float_2;
					this.HashSet_0.Add(j);
				}
			}
		}
		return num;
	}

	// Token: 0x0400665A RID: 26202
	public float FoliageIntersectionPercent;

	// Token: 0x0400665B RID: 26203
	[CompilerGenerated]
	[NonSerialized]
	public Collider Collider_0;

	// Token: 0x0400665C RID: 26204
	[CompilerGenerated]
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x0400665D RID: 26205
	[NonSerialized]
	public const float Float_0 = 1f;

	// Token: 0x0400665E RID: 26206
	[NonSerialized]
	public static Vector3Int Vector3Int_0 = new Vector3Int(2, 3, 2);

	// Token: 0x0400665F RID: 26207
	[NonSerialized]
	public float Float_1;

	// Token: 0x04006660 RID: 26208
	[NonSerialized]
	public float Float_2;

	// Token: 0x04006661 RID: 26209
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04006662 RID: 26210
	[NonSerialized]
	public CapsuleCollider CapsuleCollider_0;

	// Token: 0x04006663 RID: 26211
	[NonSerialized]
	public Transform Transform_1;

	// Token: 0x04006664 RID: 26212
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04006665 RID: 26213
	[NonSerialized]
	public float Float_3;

	// Token: 0x04006666 RID: 26214
	[NonSerialized]
	public float Float_4;

	// Token: 0x04006667 RID: 26215
	[NonSerialized]
	public float Float_5;

	// Token: 0x04006668 RID: 26216
	[NonSerialized]
	public Vector3[] Vector3_2;

	// Token: 0x04006669 RID: 26217
	[NonSerialized]
	public HashSet<int> HashSet_0;

	// Token: 0x0400666A RID: 26218
	[NonSerialized]
	public bool Bool_0;
}
