using System;
using UnityEngine;

// Token: 0x0200010F RID: 271
[Serializable]
public class CoverPointDefenceInfo
{
	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x06000749 RID: 1865 RVA: 0x0017A44D File Offset: 0x0017864D
	public float DefenceLevel
	{
		get
		{
			return this._defenceLevel;
		}
	}

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x0600074A RID: 1866 RVA: 0x0017A455 File Offset: 0x00178655
	public int DangerCoeff
	{
		get
		{
			return this.distanceCheckSum;
		}
	}

	// Token: 0x0600074B RID: 1867 RVA: 0x0017A45D File Offset: 0x0017865D
	public CoverPointDefenceInfo(int defLevel)
	{
		this._defenceLevel = (float)defLevel;
		this.distanceCheckSum = 999;
	}

	// Token: 0x0600074C RID: 1868 RVA: 0x00284094 File Offset: 0x00282294
	public CoverPointDefenceInfo(Vector3 position)
	{
		float num = (float)GClass369.AllBaseSides.Count * 8f;
		float num2 = 0f;
		float d = 1.26f;
		Vector3 headPos = position + Vector3.up * d;
		this.distanceCheckSum = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		for (int i = 0; i < GClass369.AllBaseSides.Count; i++)
		{
			Vector3 dir = GClass369.AllBaseSides[i];
			Vector3? vector;
			if (!GClass369.TestDir(headPos, dir, 8f, out vector) && vector != null)
			{
				float magnitude = (vector.Value - position).magnitude;
				num2 += magnitude;
				if (magnitude <= 2f)
				{
					num3++;
				}
				else if (magnitude <= 6f)
				{
					this.distanceCheckSum++;
					num4++;
				}
				else
				{
					this.distanceCheckSum += 2;
					num5++;
				}
			}
			else
			{
				num2 += 8f;
				this.distanceCheckSum += 4;
				num6++;
			}
		}
		this._defenceLevel = num - num2;
	}

	// Token: 0x0600074D RID: 1869 RVA: 0x0017A478 File Offset: 0x00178678
	public void OverrideData(float defenceLevel, int dangerCoeff)
	{
		this._defenceLevel = defenceLevel;
		this.distanceCheckSum = dangerCoeff;
	}

	// Token: 0x0600074E RID: 1870 RVA: 0x0017A488 File Offset: 0x00178688
	public bool IsSafe()
	{
		return this.distanceCheckSum < 8;
	}

	// Token: 0x0600074F RID: 1871 RVA: 0x0017A493 File Offset: 0x00178693
	public void SetDefenceLevel(float deffCoeff)
	{
		this._defenceLevel = deffCoeff;
	}

	// Token: 0x0400067F RID: 1663
	[SerializeField]
	public float _defenceLevel;

	// Token: 0x04000680 RID: 1664
	[SerializeField]
	public int distanceCheckSum;
}
