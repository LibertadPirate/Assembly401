using System;
using BitPacking;
using UnityEngine;

// Token: 0x02000D1F RID: 3359
public interface GInterface131 : ISerializer
{
	// Token: 0x17000EC1 RID: 3777
	// (get) Token: 0x0600688D RID: 26765
	int BitsWritten { get; }

	// Token: 0x17000EC2 RID: 3778
	// (get) Token: 0x0600688E RID: 26766
	int BytesWritten { get; }

	// Token: 0x0600688F RID: 26767
	void WriteLimitedInt32(int value, int min, int max, BitPackingTag tag);

	// Token: 0x06006890 RID: 26768
	void WriteUInt32UsingBitRange(uint value, int[] rangeBits, BitPackingTag tag);

	// Token: 0x06006891 RID: 26769
	void WriteLimitedFloat(float value, float min, float max, float res, BitPackingTag tag);

	// Token: 0x06006892 RID: 26770
	void WriteLimitedString(string value, char min, char max, BitPackingTag tag, uint? maxSize);

	// Token: 0x06006893 RID: 26771
	void WriteBits(uint value, int bits);

	// Token: 0x06006894 RID: 26772
	void WriteBytes(byte[] data, int startIndex, int length);

	// Token: 0x06006895 RID: 26773
	void WriteBytesAndSize(byte[] data);

	// Token: 0x06006896 RID: 26774
	void Write(char value);

	// Token: 0x06006897 RID: 26775
	void Write(byte value);

	// Token: 0x06006898 RID: 26776
	void Write(short value);

	// Token: 0x06006899 RID: 26777
	void Write(ushort value);

	// Token: 0x0600689A RID: 26778
	void Write(int value);

	// Token: 0x0600689B RID: 26779
	void Write(uint value);

	// Token: 0x0600689C RID: 26780
	void Write(long value);

	// Token: 0x0600689D RID: 26781
	void Write(ulong value);

	// Token: 0x0600689E RID: 26782
	void Write(float value);

	// Token: 0x0600689F RID: 26783
	void Write(double value);

	// Token: 0x060068A0 RID: 26784
	void Write(string value);

	// Token: 0x060068A1 RID: 26785
	void Write(Vector3 value);

	// Token: 0x060068A2 RID: 26786
	void Write(Vector2 value);

	// Token: 0x060068A3 RID: 26787
	void Write(Quaternion value);

	// Token: 0x060068A4 RID: 26788
	void Write(bool value);

	// Token: 0x060068A5 RID: 26789
	void Write<[Attribute1] TEnum>(TEnum value) where TEnum : struct, ValueType, Enum, IConvertible;

	// Token: 0x060068A6 RID: 26790
	void Write(GInterface131 value);

	// Token: 0x060068A7 RID: 26791
	void WriteCheck(uint checkNumber);

	// Token: 0x060068A8 RID: 26792
	void WriteAlign();

	// Token: 0x060068A9 RID: 26793
	void Flush();
}
