using System;

// Token: 0x02000131 RID: 305
[Serializable]
public class GroupPointPath : IComparable<GroupPointPath>
{
	// Token: 0x0600082C RID: 2092 RVA: 0x0017AC21 File Offset: 0x00178E21
	public GroupPointPath(float dist, int idPath, GroupPointWay wayA, GroupPointWay wayB)
	{
		this.IdPath = idPath;
		this.Dist = dist;
		this.IdB = wayA.Id;
		this.IdA = wayB.Id;
		this.WayB = wayA;
		this.WayA = wayB;
	}

	// Token: 0x0600082D RID: 2093 RVA: 0x0017AC5F File Offset: 0x00178E5F
	public int CompareTo(GroupPointPath other)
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

	// Token: 0x0400073C RID: 1852
	public float Dist;

	// Token: 0x0400073D RID: 1853
	public int IdPath;

	// Token: 0x0400073E RID: 1854
	public int IdB;

	// Token: 0x0400073F RID: 1855
	public int IdA;

	// Token: 0x04000740 RID: 1856
	public GroupPointWay WayA;

	// Token: 0x04000741 RID: 1857
	public GroupPointWay WayB;
}
