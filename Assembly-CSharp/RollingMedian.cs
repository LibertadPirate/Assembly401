using System;
using System.Linq;

// Token: 0x020006A3 RID: 1699
public class RollingMedian
{
	// Token: 0x1700093E RID: 2366
	// (get) Token: 0x0600382C RID: 14380 RVA: 0x0034C634 File Offset: 0x0034A834
	public float Median
	{
		get
		{
			Array.Copy(this.Buffer, this.SortedBuffer, this.Buffer.Length);
			Array.Sort<float>(this.SortedBuffer);
			float result;
			if (this.BufferSize % 2 == 1)
			{
				result = this.SortedBuffer[this.BufferSize / 2];
			}
			else
			{
				result = (this.SortedBuffer[this.BufferSize / 2 - 1] + this.SortedBuffer[this.BufferSize / 2]) * 0.5f;
			}
			return result;
		}
	}

	// Token: 0x1700093F RID: 2367
	// (get) Token: 0x0600382D RID: 14381 RVA: 0x0034C6AC File Offset: 0x0034A8AC
	public float Avarage
	{
		get
		{
			if (this.BufferCount == 0)
			{
				return 0f;
			}
			if (this.Dirty)
			{
				this.Dirty = false;
				this.CachedAvarage = this.Buffer.Sum() / (float)this.BufferCount;
				return this.CachedAvarage;
			}
			return this.CachedAvarage;
		}
	}

	// Token: 0x0600382E RID: 14382 RVA: 0x0019C400 File Offset: 0x0019A600
	public RollingMedian(int bufferSize)
	{
		this.BufferSize = bufferSize;
		this.Buffer = new float[bufferSize];
		this.SortedBuffer = new float[bufferSize];
	}

	// Token: 0x0600382F RID: 14383 RVA: 0x0034C6FC File Offset: 0x0034A8FC
	public void AddValue(float value)
	{
		this.Dirty = true;
		if (this.BufferCount < this.BufferSize)
		{
			this.BufferCount++;
		}
		this.Counter = (this.Counter + 1) % this.BufferSize;
		this.Buffer[this.Counter] = value;
	}

	// Token: 0x04002C54 RID: 11348
	[NonSerialized]
	public int BufferSize;

	// Token: 0x04002C55 RID: 11349
	[NonSerialized]
	public int BufferCount;

	// Token: 0x04002C56 RID: 11350
	[NonSerialized]
	public int Counter;

	// Token: 0x04002C57 RID: 11351
	[NonSerialized]
	public float[] Buffer;

	// Token: 0x04002C58 RID: 11352
	[NonSerialized]
	public float[] SortedBuffer;

	// Token: 0x04002C59 RID: 11353
	[NonSerialized]
	public bool Dirty = true;

	// Token: 0x04002C5A RID: 11354
	[NonSerialized]
	public float CachedAvarage;
}
