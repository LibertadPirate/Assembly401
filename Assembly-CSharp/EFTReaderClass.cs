using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x02000C99 RID: 3225
public class EFTReaderClass
{
	// Token: 0x17000E1D RID: 3613
	// (get) Token: 0x060063D1 RID: 25553 RVA: 0x001BA735 File Offset: 0x001B8935
	public int Remaining
	{
		get
		{
			return this.ArraySegment_0.Count - this.Position;
		}
	}

	// Token: 0x17000E1E RID: 3614
	// (get) Token: 0x060063D2 RID: 25554 RVA: 0x001BA749 File Offset: 0x001B8949
	public int Capacity
	{
		get
		{
			return this.ArraySegment_0.Count;
		}
	}

	// Token: 0x060063D3 RID: 25555 RVA: 0x001BA756 File Offset: 0x001B8956
	public EFTReaderClass(ArraySegment<byte> segment)
	{
		this.ArraySegment_0 = segment;
	}

	// Token: 0x060063D4 RID: 25556 RVA: 0x001BA772 File Offset: 0x001B8972
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetBuffer(ArraySegment<byte> segment)
	{
		this.ArraySegment_0 = segment;
		this.Position = 0;
	}

	// Token: 0x060063D5 RID: 25557 RVA: 0x0041E84C File Offset: 0x0041CA4C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe T method_0<[Attribute1] T>() where T : struct, ValueType
	{
		int num = sizeof(T);
		if (this.Remaining < num)
		{
			throw new EndOfStreamException(string.Format("ReadBlittable<{0}> not enough data in buffer to read {1} bytes: {2}", typeof(T), num, this.ToString()));
		}
		T result;
		fixed (byte* ptr = &this.ArraySegment_0.Array[this.ArraySegment_0.Offset + this.Position])
		{
			result = *(T*)ptr;
		}
		this.Position += num;
		return result;
	}

	// Token: 0x060063D6 RID: 25558 RVA: 0x0041E8CC File Offset: 0x0041CACC
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T? method_1<[Attribute1] T>() where T : struct, ValueType
	{
		if (this.ReadByte() == 0)
		{
			return null;
		}
		return new T?(this.method_0<T>());
	}

	// Token: 0x060063D7 RID: 25559 RVA: 0x001BA782 File Offset: 0x001B8982
	public byte ReadByte()
	{
		return this.method_0<byte>();
	}

	// Token: 0x060063D8 RID: 25560 RVA: 0x0041E8F8 File Offset: 0x0041CAF8
	public byte[] ReadBytes(byte[] bytes, int count)
	{
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("ReadBytes requires count >= 0");
		}
		if (count > bytes.Length)
		{
			throw new EndOfStreamException(string.Format("ReadBytes can't read {0} + bytes because the passed byte[] only has length {1}", count, bytes.Length));
		}
		if (this.Remaining < count)
		{
			throw new EndOfStreamException(string.Format("ReadBytesSegment can't read {0} bytes because it would read past the end of the stream. {1}", count, this.ToString()));
		}
		Array.Copy(this.ArraySegment_0.Array, this.ArraySegment_0.Offset + this.Position, bytes, 0, count);
		this.Position += count;
		return bytes;
	}

	// Token: 0x060063D9 RID: 25561 RVA: 0x0041E994 File Offset: 0x0041CB94
	public ArraySegment<byte> ReadBytesSegment(int count)
	{
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("ReadBytesSegment requires count >= 0");
		}
		if (this.Remaining < count)
		{
			throw new EndOfStreamException(string.Format("ReadBytesSegment can't read {0} bytes because it would read past the end of the stream. {1}", count, this.ToString()));
		}
		ArraySegment<byte> result = new ArraySegment<byte>(this.ArraySegment_0.Array, this.ArraySegment_0.Offset + this.Position, count);
		this.Position += count;
		return result;
	}

	// Token: 0x060063DA RID: 25562 RVA: 0x0041EA08 File Offset: 0x0041CC08
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T Read<T>()
	{
		Func<EFTReaderClass, T> read = GClass1284<T>.read;
		if (read == null)
		{
			Debug.LogError(string.Format("No reader found for {0}. Use a type supported by Mirror or define a custom reader extension for {1}.", typeof(T), typeof(T)));
			return default(T);
		}
		return read(this);
	}

	// Token: 0x060063DB RID: 25563 RVA: 0x001BA78A File Offset: 0x001B898A
	public override string ToString()
	{
		return string.Format("[{0} @ {1}/{2}]", this.ArraySegment_0.ToHexString(), this.Position, this.Capacity);
	}

	// Token: 0x04005902 RID: 22786
	[NonSerialized]
	public ArraySegment<byte> ArraySegment_0;

	// Token: 0x04005903 RID: 22787
	public int Position;

	// Token: 0x04005904 RID: 22788
	[NonSerialized]
	public UTF8Encoding Utf8Encoding_0 = new UTF8Encoding(false, true);
}
