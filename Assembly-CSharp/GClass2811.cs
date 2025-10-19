using System;
using EFT;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x02001700 RID: 5888
public class GClass2811 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DA3 RID: 7587
	// (get) Token: 0x0600B996 RID: 47510 RVA: 0x001F2302 File Offset: 0x001F0502
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.FlareShotFirearm;
		}
	}

	// Token: 0x0600B997 RID: 47511 RVA: 0x001F2306 File Offset: 0x001F0506
	public static ICommandMessage CreateInstance()
	{
		return new GClass2811();
	}

	// Token: 0x0600B998 RID: 47512 RVA: 0x001F230D File Offset: 0x001F050D
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteVector3(this.ShotPosition);
		writer.WriteVector3(this.ShotDirection);
		writer.WriteMongoId(this.AmmoTemplate);
	}

	// Token: 0x0600B999 RID: 47513 RVA: 0x001F2333 File Offset: 0x001F0533
	public void Deserialize(EFTReaderClass reader)
	{
		this.ShotPosition = reader.ReadVector3();
		this.ShotDirection = reader.ReadVector3();
		this.AmmoTemplate = reader.ReadMongoId();
	}

	// Token: 0x0600B99A RID: 47514 RVA: 0x001F2359 File Offset: 0x001F0559
	public ICommandMessage CloneCommand()
	{
		GClass2811 command = GClass2902.GetCommand<GClass2811>(this.Type);
		command.ShotPosition = this.ShotPosition;
		command.ShotDirection = this.ShotDirection;
		command.AmmoTemplate = this.AmmoTemplate;
		return command;
	}

	// Token: 0x0600B99B RID: 47515 RVA: 0x001F238A File Offset: 0x001F058A
	public void Dispose()
	{
		this.ShotPosition = default(Vector3);
		this.ShotDirection = default(Vector3);
		this.AmmoTemplate = default(MongoID);
	}

	// Token: 0x04009527 RID: 38183
	public Vector3 ShotPosition;

	// Token: 0x04009528 RID: 38184
	public Vector3 ShotDirection;

	// Token: 0x04009529 RID: 38185
	public MongoID AmmoTemplate;
}
