using System;
using EFT.HealthSystem;

// Token: 0x0200186F RID: 6255
public struct PausedEffectsStruct
{
	// Token: 0x0600C3F6 RID: 50166 RVA: 0x00547D08 File Offset: 0x00545F08
	public void SaveInfo(int id, IHealthController hController, Type type, EBodyPart bodyPart, float strength, float currentStrength, float delayTime, float stateTime, float workStateTime, float buildUpTime, float residueStateTime, EEffectState state)
	{
		this.ID = id;
		this.HealthController = hController;
		this.Type = type;
		this.BodyPart = bodyPart;
		this.Strength = strength;
		this.CurrentStrength = currentStrength;
		this.DelayTime = delayTime;
		this.StateTime = stateTime;
		this.WorkStateTime = workStateTime;
		this.BuildUpTime = buildUpTime;
		this.ResidueStateTime = residueStateTime;
		this.State = state;
	}

	// Token: 0x04009AB4 RID: 39604
	public int ID;

	// Token: 0x04009AB5 RID: 39605
	public IHealthController HealthController;

	// Token: 0x04009AB6 RID: 39606
	public Type Type;

	// Token: 0x04009AB7 RID: 39607
	public EBodyPart BodyPart;

	// Token: 0x04009AB8 RID: 39608
	public float Strength;

	// Token: 0x04009AB9 RID: 39609
	public float CurrentStrength;

	// Token: 0x04009ABA RID: 39610
	public float DelayTime;

	// Token: 0x04009ABB RID: 39611
	public float StateTime;

	// Token: 0x04009ABC RID: 39612
	public float WorkStateTime;

	// Token: 0x04009ABD RID: 39613
	public float BuildUpTime;

	// Token: 0x04009ABE RID: 39614
	public float ResidueStateTime;

	// Token: 0x04009ABF RID: 39615
	public int UpdateTime;

	// Token: 0x04009AC0 RID: 39616
	public EEffectState State;
}
