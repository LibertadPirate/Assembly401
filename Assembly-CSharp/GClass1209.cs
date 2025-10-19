using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000BB0 RID: 2992
public class GClass1209<T> : IEnumerable<!0>, IEnumerable
{
	// Token: 0x17000D5F RID: 3423
	// (get) Token: 0x06005D5E RID: 23902 RVA: 0x001B672C File Offset: 0x001B492C
	public int Length
	{
		get
		{
			return this.numIndices;
		}
	}

	// Token: 0x17000D60 RID: 3424
	// (get) Token: 0x06005D5F RID: 23903 RVA: 0x003F5894 File Offset: 0x003F3A94
	public T[] BufferCopy
	{
		get
		{
			T[] array = new T[this.numIndices];
			Array.Copy(this.buffer, array, this.numIndices);
			return array;
		}
	}

	// Token: 0x17000D61 RID: 3425
	public T this[int i]
	{
		get
		{
			return this.buffer[i];
		}
		set
		{
			this.buffer[i] = value;
		}
	}

	// Token: 0x06005D62 RID: 23906 RVA: 0x001B6751 File Offset: 0x001B4951
	public GClass1209(int cap)
	{
		if (cap > 0)
		{
			this.buffer = new T[cap];
			this.numIndices = 0;
		}
	}

	// Token: 0x06005D63 RID: 23907 RVA: 0x001B6770 File Offset: 0x001B4970
	public void Reset()
	{
		this.numIndices = 0;
	}

	// Token: 0x06005D64 RID: 23908 RVA: 0x001B6779 File Offset: 0x001B4979
	public IEnumerator<T> GetEnumerator()
	{
		return new GClass1209<T>.Class824(this.buffer, this.numIndices);
	}

	// Token: 0x06005D65 RID: 23909 RVA: 0x001B678C File Offset: 0x001B498C
	public IEnumerator GetEnumerator_1()
	{
		return new GClass1209<T>.Class824(this.buffer, this.numIndices);
	}

	// Token: 0x040052E5 RID: 21221
	public T[] buffer;

	// Token: 0x040052E6 RID: 21222
	public int numIndices;

	// Token: 0x020026DD RID: 9949
	public class Class824 : IEnumerator, IEnumerator<!0>, IDisposable
	{
		// Token: 0x06011ACC RID: 72396 RVA: 0x00237E06 File Offset: 0x00236006
		public Class824(T[] buffer, int validNum)
		{
			this.Gparam_0 = buffer;
			this.Int_0 = validNum;
			this.Int_1 = 0;
		}

		// Token: 0x17002E31 RID: 11825
		// (get) Token: 0x06011ACD RID: 72397 RVA: 0x00237E23 File Offset: 0x00236023
		public object Current
		{
			get
			{
				return this.Gparam_0[this.Int_1];
			}
		}

		// Token: 0x17002E32 RID: 11826
		// (get) Token: 0x06011ACE RID: 72398 RVA: 0x00237E3B File Offset: 0x0023603B
		public T Current
		{
			get
			{
				return this.Gparam_0[this.Int_1];
			}
		}

		// Token: 0x06011ACF RID: 72399 RVA: 0x00237E4E File Offset: 0x0023604E
		public void Dispose()
		{
		}

		// Token: 0x06011AD0 RID: 72400 RVA: 0x00237E50 File Offset: 0x00236050
		public bool MoveNext()
		{
			this.Int_1++;
			return this.Int_1 < this.Int_0;
		}

		// Token: 0x06011AD1 RID: 72401 RVA: 0x00237E6E File Offset: 0x0023606E
		public void Reset()
		{
			this.Int_1 = 0;
		}

		// Token: 0x0400E25A RID: 57946
		[NonSerialized]
		public T[] Gparam_0;

		// Token: 0x0400E25B RID: 57947
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400E25C RID: 57948
		[NonSerialized]
		public int Int_1;
	}
}
