using System;
using BitPacking;
using UnityEngine;

// Token: 0x02000D1C RID: 3356
public interface ISerializer
{
	// Token: 0x17000EB6 RID: 3766
	// (get) Token: 0x06006861 RID: 26721
	byte[] Buffer { get; }

	// Token: 0x17000EB7 RID: 3767
	// (get) Token: 0x06006862 RID: 26722
	int BitsCount { get; }

	// Token: 0x17000EB8 RID: 3768
	// (get) Token: 0x06006863 RID: 26723
	int BitsRemain { get; }

	// Token: 0x17000EB9 RID: 3769
	// (get) Token: 0x06006864 RID: 26724
	bool IsOverflow { get; }

	// Token: 0x17000EBA RID: 3770
	// (get) Token: 0x06006865 RID: 26725
	EBitStreamMode StreamMode { get; }

	// Token: 0x06006866 RID: 26726
	void SerializeLimitedInt32(ref int value, int min, int max, BitPackingTag tag);

	// Token: 0x06006867 RID: 26727
	void SerializeUInt32UsingBitRange(ref uint value, int[] rangeBits, BitPackingTag tag);

	// Token: 0x06006868 RID: 26728
	void SerializeLimitedFloat(ref float value, float min, float max, float res, BitPackingTag tag);

	// Token: 0x06006869 RID: 26729
	void SerializeLimitedString(ref string value, char min, char max, BitPackingTag tag, uint? maxSize = 1600);

	// Token: 0x0600686A RID: 26730
	void SerializeBits(ref uint value, int bits);

	// Token: 0x0600686B RID: 26731
	void SerializeBytes(ref byte[] data, int startIndex, int length);

	// Token: 0x0600686C RID: 26732
	void SerializeBytesAndSize(ref byte[] data, uint? maxSize = 1600);

	// Token: 0x0600686D RID: 26733
	void Serialize(ref char value);

	// Token: 0x0600686E RID: 26734
	void Serialize(ref byte value);

	// Token: 0x0600686F RID: 26735
	void Serialize(ref short value);

	// Token: 0x06006870 RID: 26736
	void Serialize(ref ushort value);

	// Token: 0x06006871 RID: 26737
	void Serialize(ref int value);

	// Token: 0x06006872 RID: 26738
	void Serialize(ref uint value);

	// Token: 0x06006873 RID: 26739
	void Serialize(ref long value);

	// Token: 0x06006874 RID: 26740
	void Serialize(ref ulong value);

	// Token: 0x06006875 RID: 26741
	void Serialize(ref float value);

	// Token: 0x06006876 RID: 26742
	void Serialize(ref double value);

	// Token: 0x06006877 RID: 26743
	void Serialize(ref string value, uint? maxSize = 1600);

	// Token: 0x06006878 RID: 26744
	void Serialize(ref Vector3 value);

	// Token: 0x06006879 RID: 26745
	void Serialize(ref Vector2 value);

	// Token: 0x0600687A RID: 26746
	void Serialize(ref Quaternion value);

	// Token: 0x0600687B RID: 26747
	void Serialize(ref bool value);

	// Token: 0x0600687C RID: 26748
	void Serialize<[Attribute1] TEnum>(ref TEnum value) where TEnum : struct, ValueType, Enum, IConvertible;

	// Token: 0x0600687D RID: 26749
	bool SerializeCheck(uint checkNumber, string message = null);

	// Token: 0x0600687E RID: 26750
	void SerializeAlign();

	// Token: 0x0600687F RID: 26751
	void Reset();
}
