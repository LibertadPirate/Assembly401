using System;

// Token: 0x020005A6 RID: 1446
public class GameObjectStateSync : ISyncAble
{
	// Token: 0x06002F6E RID: 12142 RVA: 0x003302D4 File Offset: 0x0032E4D4
	public override void Serialize(GInterface131 writerStream)
	{
		byte value = base.gameObject.activeSelf ? 1 : 0;
		writerStream.Write(value);
	}

	// Token: 0x06002F6F RID: 12143 RVA: 0x003302FC File Offset: 0x0032E4FC
	public override void Deserialize(IDataReader readerStream)
	{
		byte b = readerStream.ReadByte();
		base.gameObject.SetActive(b == 1);
	}
}
