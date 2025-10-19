using System;

// Token: 0x02000132 RID: 306
[Serializable]
public class GroupPointWay : IComparable<GroupPointWay>
{
	// Token: 0x0600082E RID: 2094 RVA: 0x0017AC82 File Offset: 0x00178E82
	public GroupPointWay(int id, GroupPoint target, float dist)
	{
		this.Id = id;
		this.Target = target;
		this.Dist = dist;
		this.IdTarget = target.Id;
	}

	// Token: 0x0600082F RID: 2095 RVA: 0x0017ACAB File Offset: 0x00178EAB
	public void Restore(GroupPoint target)
	{
		this.Target = target;
	}

	// Token: 0x06000830 RID: 2096 RVA: 0x0017ACB4 File Offset: 0x00178EB4
	public int CompareTo(GroupPointWay other)
	{
		if (other.Dist > this.Dist)
		{
			return 1;
		}
		if (other.Dist < this.Dist)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x04000742 RID: 1858
	[NonSerialized]
	public GroupPoint Target;

	// Token: 0x04000743 RID: 1859
	public float Dist;

	// Token: 0x04000744 RID: 1860
	public int IdTarget;

	// Token: 0x04000745 RID: 1861
	public int Id;
}
