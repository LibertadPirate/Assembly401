using System;

// Token: 0x02001879 RID: 6265
public abstract class GClass3066
{
	// Token: 0x0600C43A RID: 50234 RVA: 0x001F9705 File Offset: 0x001F7905
	public GClass3066(bool encryptionEnabled, bool decryptionEnabled)
	{
		this.Bool_0 = encryptionEnabled;
		this.Bool_1 = decryptionEnabled;
	}

	// Token: 0x0600C43B RID: 50235 RVA: 0x001F9738 File Offset: 0x001F7938
	public ArraySegment<byte> Encrypt(ArraySegment<byte> source)
	{
		return this.Encrypt(source.Array, source.Offset, source.Count, this.Byte_0);
	}

	// Token: 0x0600C43C RID: 50236 RVA: 0x001F975B File Offset: 0x001F795B
	public ArraySegment<byte> Decrypt(ArraySegment<byte> source)
	{
		return this.Decrypt(source.Array, source.Offset, source.Count, this.Byte_0);
	}

	// Token: 0x0600C43D RID: 50237 RVA: 0x001F977E File Offset: 0x001F797E
	public ArraySegment<byte> Encrypt(byte[] sourceArray, int sourceIndex, int sourceLength)
	{
		return this.Encrypt(sourceArray, sourceIndex, sourceLength, this.Byte_0);
	}

	// Token: 0x0600C43E RID: 50238 RVA: 0x001F978F File Offset: 0x001F798F
	public ArraySegment<byte> Decrypt(byte[] sourceArray, int sourceIndex, int sourceLength)
	{
		return this.Decrypt(sourceArray, sourceIndex, sourceLength, this.Byte_0);
	}

	// Token: 0x0600C43F RID: 50239 RVA: 0x001F97A0 File Offset: 0x001F79A0
	public ArraySegment<byte> Encrypt(ArraySegment<byte> source, byte[] destinationArray)
	{
		return this.Encrypt(source.Array, source.Offset, source.Count, destinationArray);
	}

	// Token: 0x0600C440 RID: 50240 RVA: 0x001F97BE File Offset: 0x001F79BE
	public ArraySegment<byte> Decrypt(ArraySegment<byte> source, byte[] destinationArray)
	{
		return this.Decrypt(source.Array, source.Offset, source.Count, destinationArray);
	}

	// Token: 0x0600C441 RID: 50241 RVA: 0x005492E4 File Offset: 0x005474E4
	public ArraySegment<byte> Encrypt(byte[] sourceArray, int sourceIndex, int sourceLength, byte[] destinationArray)
	{
		if (sourceLength == 0)
		{
			return new ArraySegment<byte>(sourceArray, 0, sourceLength);
		}
		int count;
		this.Encrypt(sourceArray, sourceIndex, sourceLength, destinationArray, 0, out count);
		return new ArraySegment<byte>(destinationArray, 0, count);
	}

	// Token: 0x0600C442 RID: 50242 RVA: 0x00549314 File Offset: 0x00547514
	public ArraySegment<byte> Decrypt(byte[] sourceArray, int sourceIndex, int sourceLength, byte[] destinationArray)
	{
		if (sourceLength == 0)
		{
			return new ArraySegment<byte>(sourceArray, 0, sourceLength);
		}
		int count;
		this.Decrypt(sourceArray, sourceIndex, sourceLength, destinationArray, 0, out count);
		return new ArraySegment<byte>(destinationArray, 0, count);
	}

	// Token: 0x0600C443 RID: 50243
	public abstract void Encrypt(byte[] sourceArray, int sourceIndex, int sourceLength, byte[] destinationArray, int destinationIndex, out int destinationLength);

	// Token: 0x0600C444 RID: 50244
	public abstract void Decrypt(byte[] sourceArray, int sourceIndex, int sourceLength, byte[] destinationArray, int destinationIndex, out int destinationLength);

	// Token: 0x0600C445 RID: 50245 RVA: 0x00549344 File Offset: 0x00547544
	public void method_0(byte[] sourceArray, int sourceIndex, int sourceLength, byte[] destinationArray, int destinationIndex, out int destinationLength)
	{
		int num = destinationIndex + this.Byte_1.Length;
		Array.Copy(this.Byte_1, 0, destinationArray, destinationIndex, this.Byte_1.Length);
		Array.Copy(sourceArray, sourceIndex, destinationArray, num, sourceLength);
		destinationLength = num + sourceLength;
	}

	// Token: 0x0600C446 RID: 50246 RVA: 0x00549388 File Offset: 0x00547588
	public void method_1(byte[] sourceArray, int sourceIndex, int sourceLength, byte[] destinationArray, int destinationIndex, out int destinationLength)
	{
		int num = sourceLength - this.Byte_1.Length;
		Array.Copy(sourceArray, sourceIndex + this.Byte_1.Length, destinationArray, destinationIndex, num);
		destinationLength = destinationIndex + num;
	}

	// Token: 0x04009ADB RID: 39643
	public const int BUFFER_SIZE = 65535;

	// Token: 0x04009ADC RID: 39644
	public const int BUFFER_OVERHAND_SIZE = 16;

	// Token: 0x04009ADD RID: 39645
	[NonSerialized]
	public byte[] Byte_0 = new byte[65535];

	// Token: 0x04009ADE RID: 39646
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009ADF RID: 39647
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04009AE0 RID: 39648
	[NonSerialized]
	public byte[] Byte_1 = new byte[16];
}
