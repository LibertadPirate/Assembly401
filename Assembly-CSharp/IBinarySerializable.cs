using System;
using System.IO;

// Token: 0x020006F3 RID: 1779
public interface IBinarySerializable
{
	// Token: 0x06003AA0 RID: 15008
	void Write(BinaryWriter writer);

	// Token: 0x06003AA1 RID: 15009
	void Read(BinaryReader reader);
}
