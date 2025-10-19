using System;
using System.Collections.Generic;

// Token: 0x02001158 RID: 4440
public abstract class GClass2174
{
	// Token: 0x06008C63 RID: 35939 RVA: 0x0049FAE8 File Offset: 0x0049DCE8
	public static void Serialize(this Dictionary<EPlayerState, GClass2175.PlayerStateLimits> playerStateLimits, EFTWriterClass writer)
	{
		writer.WriteInt(playerStateLimits.Count);
		foreach (KeyValuePair<EPlayerState, GClass2175.PlayerStateLimits> keyValuePair in playerStateLimits)
		{
			writer.WriteByte((byte)keyValuePair.Key);
			keyValuePair.Value.Serialize(writer);
		}
	}

	// Token: 0x06008C64 RID: 35940 RVA: 0x0049FB5C File Offset: 0x0049DD5C
	public static void Deserialize(this Dictionary<EPlayerState, GClass2175.PlayerStateLimits> playerStateLimits, EFTReaderClass reader)
	{
		playerStateLimits.Clear();
		int num = reader.ReadInt();
		for (int i = 0; i < num; i++)
		{
			EPlayerState key = (EPlayerState)reader.ReadByte();
			GClass2175.PlayerStateLimits value = default(GClass2175.PlayerStateLimits);
			value.Deserialize(reader);
			playerStateLimits[key] = value;
		}
	}
}
