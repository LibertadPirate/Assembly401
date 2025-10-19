using System;

// Token: 0x02001D41 RID: 7489
public struct ShotIdStruct
{
	// Token: 0x0600E52E RID: 58670 RVA: 0x00210644 File Offset: 0x0020E844
	public ShotIdStruct(string ammoId, int fragmentIndex)
	{
		this.String_0 = ammoId;
		this.Int_0 = fragmentIndex;
	}

	// Token: 0x0600E52F RID: 58671 RVA: 0x00210654 File Offset: 0x0020E854
	public bool Equals(ShotIdStruct other)
	{
		return string.Equals(this.String_0, other.String_0) && this.Int_0 == other.Int_0;
	}

	// Token: 0x0600E530 RID: 58672 RVA: 0x00210679 File Offset: 0x0020E879
	public override bool Equals(object obj)
	{
		return obj != null && obj is ShotIdStruct && this.Equals((ShotIdStruct)obj);
	}

	// Token: 0x0600E531 RID: 58673 RVA: 0x00210696 File Offset: 0x0020E896
	public override int GetHashCode()
	{
		return ((this.String_0 != null) ? this.String_0.GetHashCode() : 0) * 397 ^ this.Int_0;
	}

	// Token: 0x0600E532 RID: 58674 RVA: 0x002106BB File Offset: 0x0020E8BB
	public override string ToString()
	{
		return string.Format("AmmoID:{0} Fragment_index:{1}", this.String_0, this.Int_0);
	}

	// Token: 0x0400AD33 RID: 44339
	public static readonly ShotIdStruct EMPTY_SHOT_ID = new ShotIdStruct(string.Empty, int.MinValue);

	// Token: 0x0400AD34 RID: 44340
	[NonSerialized]
	public string String_0;

	// Token: 0x0400AD35 RID: 44341
	[NonSerialized]
	public int Int_0;
}
