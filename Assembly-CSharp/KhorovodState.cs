using System;

// Token: 0x02000505 RID: 1285
[Serializable]
public class KhorovodState
{
	// Token: 0x040021E8 RID: 8680
	public float RotationVelocity = 16f;

	// Token: 0x040021E9 RID: 8681
	public float BotsVelocity = 1f;

	// Token: 0x040021EA RID: 8682
	public float Radius = 5f;

	// Token: 0x040021EB RID: 8683
	public EInteraction Gesture;

	// Token: 0x040021EC RID: 8684
	public EPhraseTrigger Phrase;

	// Token: 0x040021ED RID: 8685
	public int speakersLimit = 999;

	// Token: 0x040021EE RID: 8686
	public bool HaveGesture;

	// Token: 0x040021EF RID: 8687
	public bool RandomGesture;

	// Token: 0x040021F0 RID: 8688
	public bool HavePhrase;

	// Token: 0x040021F1 RID: 8689
	public bool RandomPhrase;

	// Token: 0x040021F2 RID: 8690
	public bool ForcedAutomaticFireMode;

	// Token: 0x040021F3 RID: 8691
	public bool Shooting;

	// Token: 0x040021F4 RID: 8692
	public float LookHeight = 5f;

	// Token: 0x040021F5 RID: 8693
	public bool skip;

	// Token: 0x040021F6 RID: 8694
	public float StateDuration = 5f;
}
