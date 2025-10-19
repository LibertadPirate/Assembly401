using System;
using UnityEngine;

// Token: 0x02000D1A RID: 3354
public interface IDataReader : ISerializer
{
	// Token: 0x17000EB4 RID: 3764
	// (get) Token: 0x06006846 RID: 26694
	int BitsRead { get; }

	// Token: 0x17000EB5 RID: 3765
	// (get) Token: 0x06006847 RID: 26695
	int BytesRead { get; }

	// Token: 0x06006848 RID: 26696
	int ReadLimitedInt32(int min, int max);

	// Token: 0x06006849 RID: 26697
	uint ReadUInt32UsingBitRange(int[] rangeBits);

	// Token: 0x0600684A RID: 26698
	float ReadLimitedFloat(float min, float max, float res);

	// Token: 0x0600684B RID: 26699
	string ReadLimitedString(char min, char max, uint? maxSize = 1600);

	// Token: 0x0600684C RID: 26700
	uint ReadBits(int bits);

	// Token: 0x0600684D RID: 26701
	void ReadBytes(byte[] destinationBytes, int destinationStartIndex, int length);

	// Token: 0x0600684E RID: 26702
	byte[] ReadBytesAlloc(uint? maxSize = 1600);

	// Token: 0x0600684F RID: 26703
	char ReadChar();

	// Token: 0x06006850 RID: 26704
	byte ReadByte();

	// Token: 0x06006851 RID: 26705
	short ReadInt16();

	// Token: 0x06006852 RID: 26706
	ushort ReadUInt16();

	// Token: 0x06006853 RID: 26707
	int ReadInt32();

	// Token: 0x06006854 RID: 26708
	uint ReadUInt32();

	// Token: 0x06006855 RID: 26709
	long ReadInt64();

	// Token: 0x06006856 RID: 26710
	ulong ReadUInt64();

	// Token: 0x06006857 RID: 26711
	float ReadFloat();

	// Token: 0x06006858 RID: 26712
	double ReadDouble();

	// Token: 0x06006859 RID: 26713
	string ReadString(uint? maxSize = 1600);

	// Token: 0x0600685A RID: 26714
	Vector3 ReadVector3();

	// Token: 0x0600685B RID: 26715
	Vector2 ReadVector2();

	// Token: 0x0600685C RID: 26716
	Quaternion ReadQuaternion();

	// Token: 0x0600685D RID: 26717
	bool ReadBool();

	// Token: 0x0600685E RID: 26718
	TEnum ReadEnum<[Attribute1] TEnum>() where TEnum : struct, ValueType, Enum, IConvertible;

	// Token: 0x0600685F RID: 26719
	bool ReadCheck(uint magic, string message = null);

	// Token: 0x06006860 RID: 26720
	void ReadAlign();
}
