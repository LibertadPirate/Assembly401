using System;

// Token: 0x02000234 RID: 564
[Serializable]
public class NavGraphEditorPointWay : IComparable<NavGraphEditorPointWay>
{
	// Token: 0x17000373 RID: 883
	// (get) Token: 0x06000DBB RID: 3515 RVA: 0x0017EB53 File Offset: 0x0017CD53
	public float Value
	{
		get
		{
			return this.Path.Value;
		}
	}

	// Token: 0x06000DBC RID: 3516 RVA: 0x0017EB60 File Offset: 0x0017CD60
	public NavGraphEditorPointWay(NavGraphEditorPoint targetPoint, NavGraphEditorPoint startPoint, NavGraphEditorPath path, int id)
	{
		this.Id = id;
		this.StartPoint = startPoint;
		this.StartPointId = this.StartPoint.Id;
		this.TargetPointId = targetPoint.Id;
		this.PathId = path.Id;
	}

	// Token: 0x06000DBD RID: 3517 RVA: 0x0017EBA0 File Offset: 0x0017CDA0
	public int CompareTo(NavGraphEditorPointWay other)
	{
		if (other.Path.Dist == this.Path.Dist)
		{
			return 0;
		}
		if (other.Path.Dist < this.Path.Dist)
		{
			return 1;
		}
		return -1;
	}

	// Token: 0x04000BCB RID: 3019
	public int TargetPointId;

	// Token: 0x04000BCC RID: 3020
	public int StartPointId;

	// Token: 0x04000BCD RID: 3021
	public int PathId;

	// Token: 0x04000BCE RID: 3022
	public int Id;

	// Token: 0x04000BCF RID: 3023
	public int ReverseId;

	// Token: 0x04000BD0 RID: 3024
	[NonSerialized]
	public NavGraphEditorPoint StartPoint;

	// Token: 0x04000BD1 RID: 3025
	[NonSerialized]
	public NavGraphEditorPoint TargetPoint;

	// Token: 0x04000BD2 RID: 3026
	[NonSerialized]
	public NavGraphEditorPath Path;

	// Token: 0x04000BD3 RID: 3027
	[NonSerialized]
	public NavGraphEditorPointWay Reverse;
}
