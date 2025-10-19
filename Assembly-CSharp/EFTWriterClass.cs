using System;
using System.Runtime.CompilerServices;
using System.Text;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

// Token: 0x02000C9E RID: 3230
public class EFTWriterClass
{
	// Token: 0x17000E1F RID: 3615
	// (get) Token: 0x06006421 RID: 25633 RVA: 0x001BA9C0 File Offset: 0x001B8BC0
	public int Capacity
	{
		get
		{
			return this.Byte_0.Length;
		}
	}

	// Token: 0x06006422 RID: 25634 RVA: 0x001BA9CA File Offset: 0x001B8BCA
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Reset()
	{
		this.Position = 0;
	}

	// Token: 0x06006423 RID: 25635 RVA: 0x0041ED58 File Offset: 0x0041CF58
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void method_0(int value)
	{
		if (this.Byte_0.Length < value)
		{
			int newSize = Math.Max(value, this.Byte_0.Length * 2);
			Array.Resize<byte>(ref this.Byte_0, newSize);
		}
	}

	// Token: 0x06006424 RID: 25636 RVA: 0x0041ED90 File Offset: 0x0041CF90
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public byte[] ToArray()
	{
		byte[] array = new byte[this.Position];
		Array.ConstrainedCopy(this.Byte_0, 0, array, 0, this.Position);
		return array;
	}

	// Token: 0x06006425 RID: 25637 RVA: 0x001BA9D3 File Offset: 0x001B8BD3
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ArraySegment<byte> ToArraySegment()
	{
		return new ArraySegment<byte>(this.Byte_0, 0, this.Position);
	}

	// Token: 0x06006426 RID: 25638 RVA: 0x001BA9E7 File Offset: 0x001B8BE7
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator ArraySegment<byte>(EFTWriterClass w)
	{
		return w.ToArraySegment();
	}

	// Token: 0x06006427 RID: 25639 RVA: 0x0041EDC0 File Offset: 0x0041CFC0
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe void method_1<[Attribute1] T>(T value) where T : struct, ValueType
	{
		int num = sizeof(T);
		this.method_0(this.Position + num);
		fixed (byte* ptr = &this.Byte_0[this.Position])
		{
			*(T*)ptr = value;
		}
		this.Position += num;
	}

	// Token: 0x06006428 RID: 25640 RVA: 0x001BA9EF File Offset: 0x001B8BEF
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void method_2<[Attribute1] T>(T? value) where T : struct, ValueType
	{
		this.WriteByte((value != null) ? 1 : 0);
		if (value != null)
		{
			this.method_1<T>(value.Value);
		}
	}

	// Token: 0x06006429 RID: 25641 RVA: 0x001BAA1B File Offset: 0x001B8C1B
	public void WriteByte(byte value)
	{
		this.method_1<byte>(value);
	}

	// Token: 0x0600642A RID: 25642 RVA: 0x001BAA24 File Offset: 0x001B8C24
	public void WriteBytes(byte[] array, int offset, int count)
	{
		this.method_0(this.Position + count);
		Array.ConstrainedCopy(array, offset, this.Byte_0, this.Position, count);
		this.Position += count;
	}

	// Token: 0x0600642B RID: 25643 RVA: 0x0041EE10 File Offset: 0x0041D010
	public unsafe bool WriteBytes(byte* ptr, int offset, int size)
	{
		this.method_0(this.Position + size);
		fixed (byte* ptr2 = &this.Byte_0[this.Position])
		{
			UnsafeUtility.MemCpy((void*)ptr2, (void*)(ptr + offset), (long)size);
		}
		this.Position += size;
		return true;
	}

	// Token: 0x0600642C RID: 25644 RVA: 0x0041EE5C File Offset: 0x0041D05C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Write<T>(T value)
	{
		Action<EFTWriterClass, T> write = GClass1289<T>.write;
		if (write == null)
		{
			Debug.LogError(string.Format("No writer found for {0}. This happens either if you are missing a NetworkWriter extension for your custom type, or if weaving failed. Try to reimport a script to weave again.", typeof(T)));
			return;
		}
		write(this, value);
	}

	// Token: 0x0600642D RID: 25645 RVA: 0x001BAA56 File Offset: 0x001B8C56
	public override string ToString()
	{
		return string.Format("[{0} @ {1}/{2}]", this.ToArraySegment().ToHexString(), this.Position, this.Capacity);
	}

	// Token: 0x04005907 RID: 22791
	public const int MaxStringLength = 32768;

	// Token: 0x04005908 RID: 22792
	public const int DefaultCapacity = 1500;

	// Token: 0x04005909 RID: 22793
	[NonSerialized]
	public byte[] Byte_0 = new byte[1500];

	// Token: 0x0400590A RID: 22794
	public int Position;

	// Token: 0x0400590B RID: 22795
	[NonSerialized]
	public UTF8Encoding Utf8Encoding_0 = new UTF8Encoding(false, true);
}
