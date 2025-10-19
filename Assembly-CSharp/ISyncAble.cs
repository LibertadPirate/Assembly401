using System;
using UnityEngine;

// Token: 0x020005A7 RID: 1447
public abstract class ISyncAble : MonoBehaviour
{
	// Token: 0x06002F71 RID: 12145 RVA: 0x00196186 File Offset: 0x00194386
	public void RegenerateRandom()
	{
		this._random = this.method_0();
	}

	// Token: 0x06002F72 RID: 12146 RVA: 0x00196194 File Offset: 0x00194394
	public void Awake()
	{
		this.uint_0 = (uint)base.transform.GetFullPath(false).GetStableHashCode();
	}

	// Token: 0x06002F73 RID: 12147 RVA: 0x001961AD File Offset: 0x001943AD
	public void OnValidate()
	{
		if (!this._random.Equals(0U))
		{
			return;
		}
		this._random = this.method_0();
	}

	// Token: 0x06002F74 RID: 12148 RVA: 0x001961CA File Offset: 0x001943CA
	public uint GetScenePathHash()
	{
		if (this.uint_0.Equals(0U))
		{
			this.uint_0 = (uint)base.transform.GetFullPath(false).GetStableHashCode();
		}
		return this.uint_0;
	}

	// Token: 0x06002F75 RID: 12149 RVA: 0x00330320 File Offset: 0x0032E520
	public uint method_0()
	{
		ISyncAble.int_0++;
		System.Random random = new System.Random(DateTime.Now.Millisecond + ISyncAble.int_0);
		byte[] array = new byte[4];
		random.NextBytes(array);
		return BitConverter.ToUInt32(array, 0);
	}

	// Token: 0x06002F76 RID: 12150 RVA: 0x001961F7 File Offset: 0x001943F7
	public ulong GetSceneId()
	{
		return (ulong)this.GetScenePathHash() | (ulong)this._random;
	}

	// Token: 0x06002F77 RID: 12151
	public abstract void Serialize(GInterface131 writerStream);

	// Token: 0x06002F78 RID: 12152
	public abstract void Deserialize(IDataReader readerStream);

	// Token: 0x06002F79 RID: 12153 RVA: 0x00196208 File Offset: 0x00194408
	public ISyncAble()
	{
	}

	// Token: 0x04002544 RID: 9540
	[SerializeField]
	protected uint _random;

	// Token: 0x04002545 RID: 9541
	private static int int_0;

	// Token: 0x04002546 RID: 9542
	private uint uint_0;
}
