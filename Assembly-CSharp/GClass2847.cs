using System;
using EFT;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x02001725 RID: 5925
public class GClass2847 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DCA RID: 7626
	// (get) Token: 0x0600BA99 RID: 47769 RVA: 0x001F3384 File Offset: 0x001F1584
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.UnderbarrelShot;
		}
	}

	// Token: 0x0600BA9A RID: 47770 RVA: 0x001F3388 File Offset: 0x001F1588
	public static ICommandMessage CreateInstance()
	{
		return new GClass2847();
	}

	// Token: 0x0600BA9B RID: 47771 RVA: 0x001F338F File Offset: 0x001F158F
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteVector3(this.ShotPosition);
		writer.WriteVector3(this.ShotDirection);
		writer.WriteMongoId(this.AmmoTemplate);
	}

	// Token: 0x0600BA9C RID: 47772 RVA: 0x001F33B5 File Offset: 0x001F15B5
	public void Deserialize(EFTReaderClass reader)
	{
		this.ShotPosition = reader.ReadVector3();
		this.ShotDirection = reader.ReadVector3();
		this.AmmoTemplate = reader.ReadMongoId();
	}

	// Token: 0x0600BA9D RID: 47773 RVA: 0x001F33DB File Offset: 0x001F15DB
	public ICommandMessage CloneCommand()
	{
		GClass2847 command = GClass2902.GetCommand<GClass2847>(this.Type);
		command.ShotPosition = this.ShotPosition;
		command.ShotDirection = this.ShotDirection;
		command.AmmoTemplate = this.AmmoTemplate;
		return command;
	}

	// Token: 0x0600BA9E RID: 47774 RVA: 0x001F340C File Offset: 0x001F160C
	public void Dispose()
	{
		this.ShotPosition = default(Vector3);
		this.ShotDirection = default(Vector3);
		this.AmmoTemplate = default(MongoID);
	}

	// Token: 0x04009597 RID: 38295
	public Vector3 ShotPosition;

	// Token: 0x04009598 RID: 38296
	public Vector3 ShotDirection;

	// Token: 0x04009599 RID: 38297
	public MongoID AmmoTemplate;
}
