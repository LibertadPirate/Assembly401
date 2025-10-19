using System;
using EFT.NetworkPackets;
using UnityEngine;

// Token: 0x020011C9 RID: 4553
public class GClass2244
{
	// Token: 0x06008F06 RID: 36614 RVA: 0x004A6810 File Offset: 0x004A4A10
	public override string ToString()
	{
		return string.Format("{0}: {1}\n", "SyncPositionPacket", this.SyncPositionPacket) + string.Format("{0}: {1}\n", "SwitchRenderersPacket", this.SwitchRenderersPacket) + string.Format("{0}: {1}\n", "ChangeSkillLevelPacket", this.ChangeSkillLevelPacket) + string.Format("{0}: {1}", "ChangeMasteringLevelPacket", this.ChangeMasteringLevelPacket);
	}

	// Token: 0x06008F07 RID: 36615 RVA: 0x001D7CF5 File Offset: 0x001D5EF5
	public static GClass2244 Deserialize(IDataReader reader)
	{
		return new GClass2244
		{
			SyncPositionPacket = reader.DeserializeSyncPositionPacket(),
			SwitchRenderersPacket = reader.DeserializeSwitchRenderersPacket(),
			ChangeSkillLevelPacket = reader.DeserializeChangeSkillExperiencePacket(),
			ChangeMasteringLevelPacket = reader.DeserializeChangeMasteringLevelPacket()
		};
	}

	// Token: 0x06008F08 RID: 36616 RVA: 0x004A688C File Offset: 0x004A4A8C
	public void AddChangeSkillLevelPacket(byte skillId, float value, float effectiveness, float pointsEarned)
	{
		GStruct261 gstruct = new GStruct261
		{
			SkillId = skillId,
			Value = value,
			Effectiveness = effectiveness,
			PointsEarned = pointsEarned
		};
		ref gstruct.AttachToOrUpdate(ref this.ChangeSkillLevelPacket);
	}

	// Token: 0x06008F09 RID: 36617 RVA: 0x004A68D4 File Offset: 0x004A4AD4
	public void AddChangeMasteringLevelPacket(string groupName, float value)
	{
		GStruct262 gstruct = new GStruct262
		{
			GroupName = groupName,
			Value = value
		};
		ref gstruct.AttachToOrUpdate(ref this.ChangeMasteringLevelPacket);
	}

	// Token: 0x06008F0A RID: 36618 RVA: 0x004A6908 File Offset: 0x004A4B08
	public void AddSyncPositionPacket(byte iteration, Vector3 position, SyncPositionReason reason)
	{
		this.SyncPositionPacket = new GStruct387?(new GStruct387
		{
			Iteration = iteration,
			Position = position,
			Reason = reason
		});
	}

	// Token: 0x06008F0B RID: 36619 RVA: 0x004A6944 File Offset: 0x004A4B44
	public void AddSwitchRenderersPacket(bool value)
	{
		this.SwitchRenderersPacket = new GStruct263?(new GStruct263
		{
			Value = value
		});
	}

	// Token: 0x040076B1 RID: 30385
	public GStruct387? SyncPositionPacket;

	// Token: 0x040076B2 RID: 30386
	public GStruct263? SwitchRenderersPacket;

	// Token: 0x040076B3 RID: 30387
	public GStruct261? ChangeSkillLevelPacket;

	// Token: 0x040076B4 RID: 30388
	public GStruct262? ChangeMasteringLevelPacket;
}
